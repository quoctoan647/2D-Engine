using System.Text.Json;
using Engine2D.Runtime;

namespace Workshop;

/// <summary>Stages validated project settings and related new project files.</summary>
internal sealed class ProjectDraft
{
    private readonly string root;
    private readonly Engine2DWorkspace original;
    private byte[] originalManifest;

    public Engine2DProjectSettings Settings { get; }

    public ProjectDraft(Engine2DWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        original = workspace;
        root = workspace.RootDirectory;
        originalManifest = File.ReadAllBytes(workspace.ResolveProjectPath(Engine2DWorkspace.ManifestName));
        Settings = JsonSerializer.Deserialize<Engine2DProjectSettings>(originalManifest,
            Engine2DWorkspace.JsonOptions)
            ?? throw new InvalidDataException("The project manifest is empty.");
        if (!JsonSerializer.SerializeToUtf8Bytes(Settings, Engine2DWorkspace.JsonOptions).AsSpan()
                .SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(workspace.Settings, Engine2DWorkspace.JsonOptions)))
            throw new IOException("The manifest has changed. Reopen the project before editing its settings.");
    }

    public Engine2DWorkspace Save() => Save(new Dictionary<string, byte[]>());

    /// <summary>Creates new Scenes or Assets files and updates the project manifest as one rollback-capable operation.</summary>
    public Engine2DWorkspace Save(IReadOnlyDictionary<string, byte[]> files)
    {
        ArgumentNullException.ThrowIfNull(files);
        string manifestPath = Path.Combine(root, Engine2DWorkspace.ManifestName);
        using var gate = new FileStream(Path.Combine(root, ".project.engine2d.lock"), FileMode.OpenOrCreate,
            FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);

        byte[] current = File.ReadAllBytes(manifestPath);
        if (!current.AsSpan().SequenceEqual(originalManifest))
            throw new IOException("Project settings changed outside Workshop. Reopen the project before applying this draft.");

        string manifestTemporary = Path.Combine(root, $".{Engine2DWorkspace.ManifestName}.{Guid.NewGuid():N}.tmp");
        List<(string Temporary, string Destination)> staged = [];
        List<string> published = [];
        List<string> createdDirectories = [];

        try
        {
            Dictionary<string, byte[]> additions = NormalizeFiles(files);
            foreach ((string relative, byte[] content) in additions)
            {
                string destination = ResolveNewFile(relative);
                if (File.Exists(destination) || Directory.Exists(destination))
                    throw new IOException($"Project file already exists: {relative}");

                string parent = Path.GetDirectoryName(destination)!;
                CreateDirectories(parent, createdDirectories);
                string temporary = Path.Combine(parent, $".{Path.GetFileName(destination)}.{Guid.NewGuid():N}.tmp");
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    stream.Write(content);
                staged.Add((temporary, destination));
            }

            byte[] nextManifest = JsonSerializer.SerializeToUtf8Bytes(Settings, Engine2DWorkspace.JsonOptions);
            File.WriteAllBytes(manifestTemporary, nextManifest);
            // Recheck immediately before publication. File.Move without overwrite protects new paths.
            current = File.ReadAllBytes(manifestPath);
            if (!current.AsSpan().SequenceEqual(originalManifest))
                throw new IOException("Project settings changed outside Workshop. Reopen the project before applying this draft.");
            foreach ((_, string destination) in staged)
                if (File.Exists(destination) || Directory.Exists(destination))
                    throw new IOException($"Project file already exists: {Path.GetRelativePath(root, destination)}");

            foreach ((string temporary, string destination) in staged)
            {
                File.Move(temporary, destination);
                published.Add(destination);
            }

            Engine2DProjectSettings detached = JsonSerializer.Deserialize<Engine2DProjectSettings>(nextManifest,
                Engine2DWorkspace.JsonOptions) ?? throw new InvalidDataException("The project manifest is empty.");
            Engine2DWorkspace candidate = Engine2DWorkspace.CreateValidated(root, detached);
            current = File.ReadAllBytes(manifestPath);
            if (!current.AsSpan().SequenceEqual(originalManifest))
                throw new IOException("Project settings changed outside Workshop. Reopen the project before applying this draft.");
            File.Move(manifestTemporary, manifestPath, overwrite: true);
            originalManifest = nextManifest;
            return candidate;
        }
        catch
        {
            foreach (string path in published)
                if (File.Exists(path)) File.Delete(path);
            throw;
        }
        finally
        {
            if (File.Exists(manifestTemporary)) File.Delete(manifestTemporary);
            foreach ((string temporary, _) in staged)
                if (File.Exists(temporary)) File.Delete(temporary);
            foreach (string directory in createdDirectories.OrderByDescending(path => path.Length))
                if (Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
                    Directory.Delete(directory);
        }
    }

    private Dictionary<string, byte[]> NormalizeFiles(IReadOnlyDictionary<string, byte[]> files)
    {
        Dictionary<string, byte[]> result = new(StringComparer.OrdinalIgnoreCase);
        foreach ((string relative, byte[]? content) in files)
        {
            string destination = ResolveNewFile(relative);
            string normalized = Path.GetRelativePath(root, destination).Replace('\\', '/');
            ArgumentNullException.ThrowIfNull(content);
            if (!result.TryAdd(normalized, content))
                throw new InvalidDataException($"Duplicate project file path: {relative}");
        }
        return result;
    }

    private string ResolveNewFile(string relative)
    {
        string destination = original.ResolveProjectPath(relative);
        string normalized = Path.GetRelativePath(root, destination).Replace('\\', '/');
        if (!normalized.StartsWith("Scenes/", StringComparison.OrdinalIgnoreCase) &&
            !normalized.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Project transactions can only add files to Scenes/ or Assets/.");
        return destination;
    }

    private static void CreateDirectories(string path, List<string> created)
    {
        Stack<string> missing = new();
        for (DirectoryInfo? directory = new(path); directory is not null && !directory.Exists; directory = directory.Parent)
            missing.Push(directory.FullName);
        while (missing.TryPop(out string? directory))
        {
            Directory.CreateDirectory(directory);
            created.Add(directory);
        }
    }
}
