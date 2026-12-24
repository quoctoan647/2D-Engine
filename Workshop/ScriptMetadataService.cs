using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Engine2D.Core;

namespace Workshop;

internal sealed record ScriptMetadataEntry(string TypeId, string ClassName, string RelativePath,
    bool IsScene, IReadOnlyList<ScenePropertyDescriptor> Properties);

internal sealed record ScriptMetadataResult(IReadOnlyList<ScriptMetadataEntry> Scripts,
    IReadOnlyList<string> Diagnostics);

internal sealed record ScriptMetadataPropertyData(string Name, string DisplayName, string? Description, string PropertyType,
    double? Min, double? Max, ScenePropertyReferenceKind ReferenceKind, IReadOnlyList<string>? EnumValues, bool IsNullable, JsonElement? DefaultValue);
internal sealed record ScriptMetadataScriptData(string TypeId, string ClassName, string RelativePath, bool IsScene,
    IReadOnlyList<ScriptMetadataPropertyData> Properties);
internal sealed record ScriptMetadataWireResult(IReadOnlyList<ScriptMetadataScriptData> Scripts, IReadOnlyList<string> Diagnostics);
internal sealed record ScriptMetadataValidateRequest(string TypeId, bool IsScene, Dictionary<string, JsonElement> Values);

internal static class ScriptMetadataProbe
{
    internal static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    // Called only from a separate Workshop process so loading a game assembly cannot crash or
    // change the editor process. Game constructors and getters may run here to inspect default property values.
    public static int Run(string assemblyPath)
    {
        try
        {
            string fullPath = Path.GetFullPath(assemblyPath);
            Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(fullPath);
            var scripts = new List<ScriptMetadataScriptData>();
            var diagnostics = new List<string>();
            var candidates = assembly.GetTypes().Concat(typeof(IGameScript).Assembly.GetTypes())
                .OrderBy(type => type.FullName, StringComparer.Ordinal);
            foreach (Type type in candidates)
            {
                GameScriptAttribute? attribute = type.GetCustomAttribute<GameScriptAttribute>();
                if (attribute is null) continue;
                bool game = typeof(IGameScript).IsAssignableFrom(type);
                bool scene = typeof(ISceneScript).IsAssignableFrom(type);
                if (game == scene || type.IsAbstract || type.ContainsGenericParameters ||
                    (!type.IsPublic && !type.IsNestedPublic) || type.GetConstructor(Type.EmptyTypes) is null)
                {
                    diagnostics.Add($"{type.FullName}: script must be public, concrete, implement one script interface and have a public parameterless constructor.");
                    continue;
                }

                IReadOnlyList<ScenePropertyDescriptor> properties;
                try { properties = ScriptPropertyBinder.GetProperties(type); }
                catch (InvalidOperationException error) { diagnostics.Add(error.Message); continue; }
                // Read defaults only in the trusted child process, never inside the editor.
                object? instance;
                try { instance = properties.Count == 0 ? null : Activator.CreateInstance(type); }
                catch (TargetInvocationException) { instance = null; }
                bool builtIn = type.Assembly == typeof(IGameScript).Assembly;
                string relativePath = builtIn ? $"Engine2D built-in: {type.Name}" : FindSourcePath(Path.GetDirectoryName(fullPath)!, type.Name);
                scripts.Add(new(attribute.Id, type.Name, relativePath, scene, properties.Select(property =>
                    new ScriptMetadataPropertyData(property.Name, property.DisplayName, property.Description,
                        property.PropertyType.AssemblyQualifiedName!, property.Min, property.Max,
                        property.ReferenceKind, property.EnumValues, property.IsNullable, ReadDefault(instance, property))).ToArray()));
            }
            foreach (IGrouping<string, ScriptMetadataScriptData> group in scripts.GroupBy(script => script.TypeId, StringComparer.Ordinal)
                         .Where(group => group.Count() > 1).ToArray())
            {
                diagnostics.Add($"Duplicate script ID '{group.Key}' in {string.Join(", ", group.Select(script => script.ClassName))}.");
                scripts.RemoveAll(script => script.TypeId == group.Key);
            }
            Console.Out.Write(JsonSerializer.Serialize(new ScriptMetadataWireResult(scripts, diagnostics), JsonOptions));
            return 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
            BadImageFormatException or ReflectionTypeLoadException or ArgumentException or InvalidOperationException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }

    private static JsonElement? ReadDefault(object? instance, ScenePropertyDescriptor property)
    {
        if (instance == null) return null;
        try
        {
            var member = instance.GetType().GetProperties().First(p =>
                p.IsDefined(typeof(ScenePropertyAttribute)) && JsonNamingPolicy.CamelCase.ConvertName(p.Name) == property.Name);
            return ScriptPropertyBinder.SerializeValue(member.GetValue(instance), member.PropertyType);
        }
        catch (Exception) { return null; } // A getter can require an active scene.
    }

    public static int Validate(string assemblyPath, string typeId, string valuesPath)
    {
        try
        {
            Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(assemblyPath));
            ScriptMetadataValidateRequest request = JsonSerializer.Deserialize<ScriptMetadataValidateRequest>(File.ReadAllText(valuesPath), JsonOptions)
                ?? throw new InvalidDataException("Script property request is empty.");
            Type? type = assembly.GetTypes().Concat(typeof(IGameScript).Assembly.GetTypes()).FirstOrDefault(candidate =>
                candidate.GetCustomAttribute<GameScriptAttribute>()?.Id == typeId &&
                (request.IsScene ? typeof(ISceneScript).IsAssignableFrom(candidate) : typeof(IGameScript).IsAssignableFrom(candidate)));
            IReadOnlyList<string> errors = type is null
                ? [$"Script '{typeId}' was not found in the built game assembly."]
                : ScriptPropertyBinder.Validate(type, request.Values);
            Console.Out.Write(JsonSerializer.Serialize(errors, JsonOptions));
            return 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
            BadImageFormatException or ReflectionTypeLoadException or ArgumentException or InvalidOperationException or JsonException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }

    private static string FindSourcePath(string root, string className)
    {
        string scripts = Path.Combine(root, "Scripts");
        if (!Directory.Exists(scripts)) return string.Empty;
        string? file = Directory.EnumerateFiles(scripts, "*.cs", SearchOption.AllDirectories)
            .Where(path => string.Equals(Path.GetFileNameWithoutExtension(path), className, StringComparison.Ordinal))
            .OrderBy(path => path, StringComparer.Ordinal).FirstOrDefault();
        return file is null ? string.Empty : Path.GetRelativePath(root, file).Replace('\\', '/');
    }
}

internal sealed class ScriptMetadataService
{
    private sealed record CacheEntry(string Key, ScriptMetadataResult Result);
    private readonly ConcurrentDictionary<string, CacheEntry> cache = new(StringComparer.OrdinalIgnoreCase);

    public async Task<ScriptMetadataResult> GetAsync(string projectRoot, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectRoot);
        string root = Path.GetFullPath(projectRoot);
        string project = Path.Combine(root, "MyGame.csproj");
        if (!File.Exists(project)) return new([], [$"Game project not found: {project}"]);
        string key = Fingerprint(root, project);
        if (cache.TryGetValue(root, out CacheEntry? prior) && prior.Key == key) return prior.Result;

        (int exitCode, string buildOutput) = await RunAsync("dotnet", root,
            ["build", project, "-c", "Debug", "-m:1", "-v:q"], cancellationToken);
        if (exitCode != 0) return new([], [buildOutput]);

        string assembly = Path.Combine(root, "bin", "Debug", "net10.0-windows", "MyGame.dll");
        if (!File.Exists(assembly)) return new([], [$"Build did not produce the game assembly: {assembly}"]);
        string workshop = Assembly.GetExecutingAssembly().Location;
        (exitCode, string output) = await RunAsync("dotnet", root,
            ["exec", workshop, "--script-metadata", assembly], cancellationToken);
        if (exitCode != 0) return new([], [output]);
        ScriptMetadataResult result;
        try
        {
            ScriptMetadataWireResult data = JsonSerializer.Deserialize<ScriptMetadataWireResult>(output, ScriptMetadataProbe.JsonOptions) ?? new([], ["Metadata probe returned no data."]);
            IReadOnlyList<ScriptEntry> sourceEntries = ScriptCatalog.Scan(root).Scripts;
            result = new(data.Scripts.Select(script => new ScriptMetadataEntry(script.TypeId, script.ClassName,
                script.RelativePath.StartsWith("Engine2D built-in:", StringComparison.Ordinal) ? script.RelativePath :
                    sourceEntries.FirstOrDefault(entry => entry.TypeId == script.TypeId && entry.ClassName == script.ClassName)?.RelativePath ?? script.RelativePath,
                script.IsScene, script.Properties.Select(property => new ScenePropertyDescriptor(
                    property.Name, property.DisplayName, property.Description,
                    KnownType(property),
                    property.Min, property.Max, property.ReferenceKind, property.EnumValues, property.IsNullable, property.DefaultValue)).ToArray())).ToArray(), data.Diagnostics);
        }
        catch (JsonException error) { return new([], [$"Could not read script metadata: {error.Message}", output]); }
        if (result.Diagnostics.Count == 0 && key == Fingerprint(root, project)) cache[root] = new(key, result);
        return result;
    }

    public async Task<IReadOnlyList<string>> ValidateAsync(string projectRoot, string typeId, bool isScene,
        IReadOnlyDictionary<string, JsonElement> values, CancellationToken cancellationToken = default)
    {
        ScriptMetadataResult metadata = await GetAsync(projectRoot, cancellationToken);
        if (metadata.Diagnostics.Count != 0) return metadata.Diagnostics;
        if (!metadata.Scripts.Any(script => script.TypeId == typeId && script.IsScene == isScene))
            return [$"Script '{typeId}' is missing or has the wrong kind. Refresh the script list and try again."];
        string root = Path.GetFullPath(projectRoot);
        string assembly = Path.Combine(root, "bin", "Debug", "net10.0-windows", "MyGame.dll");
        string requestPath = Path.Combine(Path.GetTempPath(), "engine2d-script-values-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            var request = new ScriptMetadataValidateRequest(typeId, isScene, values.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal));
            await File.WriteAllTextAsync(requestPath, JsonSerializer.Serialize(request, ScriptMetadataProbe.JsonOptions), cancellationToken);
            (int exitCode, string output) = await RunAsync("dotnet", root,
                ["exec", Assembly.GetExecutingAssembly().Location, "--script-validate", assembly, typeId, requestPath], cancellationToken);
            if (exitCode != 0) return [output];
            return JsonSerializer.Deserialize<string[]>(output, ScriptMetadataProbe.JsonOptions) ?? ["Property validation returned no result."];
        }
        finally { try { File.Delete(requestPath); } catch (IOException) { } }
    }

    public void Invalidate(string projectRoot)
    {
        if (!string.IsNullOrWhiteSpace(projectRoot)) cache.TryRemove(Path.GetFullPath(projectRoot), out _);
    }

    private static Type KnownType(ScriptMetadataPropertyData property)
    {
        if (property.EnumValues != null) return typeof(string);
        Type[] allowed = [typeof(bool), typeof(int), typeof(float), typeof(double), typeof(string),
            typeof(System.Numerics.Vector2), typeof(System.Numerics.Vector4)];
        foreach (var type in allowed)
        {
            if (type.AssemblyQualifiedName == property.PropertyType) return type;
            if (type.IsValueType && typeof(Nullable<>).MakeGenericType(type).AssemblyQualifiedName == property.PropertyType)
                return type;
        }
        throw new InvalidDataException($"Unsupported field type for '{property.DisplayName}'.");
    }

    private static string Fingerprint(string root, string project)
    {
        var text = new StringBuilder();
        foreach (string path in new[] { project, Path.Combine(root, "Program.cs") }.Where(File.Exists).Concat(Directory.Exists(Path.Combine(root, "Scripts"))
                     ? Directory.EnumerateFiles(Path.Combine(root, "Scripts"), "*.cs", SearchOption.AllDirectories)
                     : [] ).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            FileInfo file = new(path);
            text.Append(Path.GetRelativePath(root, path)).Append('|').Append(file.Length).Append('|')
                .Append(file.LastWriteTimeUtc.Ticks).Append('\n');
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }

    private static async Task<(int ExitCode, string Output)> RunAsync(string executable, string root,
        IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        var start = new ProcessStartInfo(executable)
        {
            WorkingDirectory = root,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (string argument in arguments) start.ArgumentList.Add(argument);
        using Process process = Process.Start(start) ?? throw new InvalidOperationException("Could not start the script metadata process.");
        Task<string> stdout = process.StandardOutput.ReadToEndAsync(cancellationToken);
        Task<string> stderr = process.StandardError.ReadToEndAsync(cancellationToken);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException)
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            throw;
        }
        string output = (await stdout + Environment.NewLine + await stderr).Trim();
        return (process.ExitCode, output);
    }
}
