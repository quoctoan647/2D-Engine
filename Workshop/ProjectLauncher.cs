using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;
using Engine2D.Runtime;

namespace Workshop;

internal sealed record ReferenceRepair(string ProjectPath, string CurrentReference, string CandidateReference);

internal static class ProjectLauncher
{
    private const string Company = "UIT";
    private const string Product = "Engine2D.Workshop";
    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Company, Product, "launcher.json");

    private sealed class LauncherSettings
    {
        public string? CliPath { get; set; }
        public List<string> RecentProjects { get; set; } = [];
    }

    public static IReadOnlyList<string> GetRecentProjects()
    {
        LauncherSettings settings = Load();
        return settings.RecentProjects.ToArray();
    }

    public static void AddRecentProject(string path)
    {
        string fullPath = Path.GetFullPath(path);
        LauncherSettings settings = Load();
        settings.RecentProjects.RemoveAll(item => string.Equals(item, fullPath, StringComparison.OrdinalIgnoreCase));
        settings.RecentProjects.Insert(0, fullPath);
        settings.RecentProjects = settings.RecentProjects.Take(12).ToList();
        Save(settings);
    }

    public static string GetCliPath(string repositoryRoot)
    {
        LauncherSettings settings = Load();
        if (!string.IsNullOrWhiteSpace(settings.CliPath) && File.Exists(settings.CliPath))
            return Path.GetFullPath(settings.CliPath);
        return FindCli(repositoryRoot);
    }

    public static string FindCli(string repositoryRoot)
    {
        string root = Path.GetFullPath(repositoryRoot);
        return Path.Combine(root, "tools", "Engine2D.Cli", "Engine2D.Cli.csproj");
    }

    public static void SetCliPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string fullPath = Path.GetFullPath(path);
        if (!File.Exists(fullPath) || !string.Equals(Path.GetFileName(fullPath), "Engine2D.Cli.csproj", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Select Engine2D.Cli.csproj from the trusted engine checkout.");
        LauncherSettings settings = Load();
        settings.CliPath = fullPath;
        Save(settings);
    }

    public static async Task<string> CreateProjectAsync(string parent, string name, string preset, string repositoryRoot)
    {
        if (string.IsNullOrWhiteSpace(parent) || !Path.IsPathFullyQualified(parent))
            throw new ArgumentException("Choose an absolute parent folder.");
        if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            name is "." or ".." || name.EndsWith('.') || name.EndsWith(' '))
            throw new ArgumentException("Enter a valid project folder name.", nameof(name));
        string root = Path.GetFullPath(Path.Combine(parent, name));
        if (Directory.Exists(root) && Directory.EnumerateFileSystemEntries(root).Any() || File.Exists(root))
            throw new IOException("Choose a destination that does not already contain files.");
        string cli = GetCliPath(repositoryRoot);
        if (!File.Exists(cli)) throw new FileNotFoundException("Engine2D CLI was not found. Set its location in Workshop settings.", cli);
        string working = Path.GetDirectoryName(cli)!;
        var start = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = working,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        start.ArgumentList.Add("run"); start.ArgumentList.Add("--project"); start.ArgumentList.Add(cli);
        start.ArgumentList.Add("-c"); start.ArgumentList.Add("Release"); start.ArgumentList.Add("--");
        start.ArgumentList.Add("init"); start.ArgumentList.Add(root); start.ArgumentList.Add(preset);
        using Process process = Process.Start(start) ?? throw new InvalidOperationException("Could not start Engine2D CLI.");
        Task<string> stdoutTask = process.StandardOutput.ReadToEndAsync();
        Task<string> stderrTask = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        try { await process.WaitForExitAsync(timeout.Token).ConfigureAwait(true); }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("Project creation exceeded two minutes.");
        }
        string stdout = await stdoutTask.ConfigureAwait(true);
        string stderr = await stderrTask.ConfigureAwait(true);
        if (process.ExitCode != 0)
            throw new InvalidOperationException(string.Join(Environment.NewLine, new[] { stdout, stderr }.Where(s => !string.IsNullOrWhiteSpace(s))));
        Engine2DWorkspace workspace = Engine2DWorkspace.Load(root);
        var draft = new ProjectDraft(workspace);
        draft.Settings.Name = name;
        draft.Save();
        Directory.CreateDirectory(Path.Combine(root, "Scripts"));
        return root;
    }

    public static ReferenceRepair? GetReferenceRepair(Engine2DWorkspace workspace, string repositoryRoot)
    {
        string[] projects = Directory.GetFiles(workspace.RootDirectory, "*.csproj", SearchOption.TopDirectoryOnly);
        if (projects.Length == 0) return null;
        if (projects.Length != 1) throw new InvalidDataException("Several game projects were found. Cannot determine which Runtime reference to repair.");
        string path = projects[0];
        XDocument xml = XDocument.Load(path);
        XElement[] references = xml.Descendants("ProjectReference")
            .Where(element => string.Equals(Path.GetFileName((string?)element.Attribute("Include")), "Engine2D.Runtime.csproj", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (references.Length > 1)
            throw new InvalidDataException("The project has several Runtime references. Resolve the ambiguity in Visual Studio.");
        if (references.Length == 0)
        {
            if (xml.Descendants("PackageReference").Any(x =>
                string.Equals((string?)x.Attribute("Include"), "Engine2D.Runtime", StringComparison.OrdinalIgnoreCase))) return null;
            throw new InvalidDataException("No Runtime project reference found. Verify the game dependencies in Visual Studio.");
        }
        XElement reference = references[0];
        string current = (string?)reference.Attribute("Include") ?? "";
        string runtime = RuntimePath(repositoryRoot);
        if (!File.Exists(runtime)) return null;
        string candidate = Path.GetRelativePath(workspace.RootDirectory, runtime).Replace('\\', '/');
        if (string.IsNullOrWhiteSpace(current)) return null;
        string referenced = Path.GetFullPath(Path.Combine(workspace.RootDirectory, current.Replace('/', Path.DirectorySeparatorChar)));
        if (File.Exists(referenced) || !string.Equals(Path.GetFileName(referenced), "Engine2D.Runtime.csproj", StringComparison.OrdinalIgnoreCase)) return null;
        return new(path, current, candidate);
    }

    internal static string RuntimePath(string repositoryRoot) =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(GetCliPath(repositoryRoot))!,
            "..", "..", "core", "Engine2D.Runtime", "Engine2D.Runtime.csproj"));

    public static void RepairRuntimeReference(Engine2DWorkspace workspace, string repositoryRoot)
    {
        ReferenceRepair repair = GetReferenceRepair(workspace, repositoryRoot)
            ?? throw new InvalidOperationException("The game project already references the selected runtime.");
        XDocument xml = XDocument.Load(repair.ProjectPath, LoadOptions.PreserveWhitespace);
        XElement reference = xml.Descendants("ProjectReference")
            .Single(element => (string?)element.Attribute("Include") == repair.CurrentReference);
        reference.SetAttributeValue("Include", repair.CandidateReference);
        AtomicWrite(repair.ProjectPath, xml.ToString(SaveOptions.DisableFormatting));
    }

    private static LauncherSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
                return JsonSerializer.Deserialize<LauncherSettings>(File.ReadAllText(SettingsPath)) ?? new();
        }
        catch (JsonException) { }
        catch (IOException) { }
        return new();
    }

    private static void Save(LauncherSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        AtomicWrite(SettingsPath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static void AtomicWrite(string path, string contents)
    {
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, contents);
            File.Move(temp, path, overwrite: true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
