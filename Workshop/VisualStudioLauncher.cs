using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Workshop;

internal static class VisualStudioLauncher
{
    private const string TextEditorView = "{7651a700-06e5-11d1-8ebd-00a0c90f26ea}";
    private static readonly Regex Diagnostic = new(
        @"^(?<file>.+\.cs)\((?<line>[1-9][0-9]*),(?<column>[1-9][0-9]*)\):\s*(?:error|warning)\s+CS[0-9]+\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal readonly record struct Target(string ProjectPath, string SourcePath);

    public static Task OpenAsync(string root, string relativePath, int line = 1, int column = 1) =>
        Task.Run(() => OpenCoreAsync(ResolveTarget(root, relativePath), line, column));

    internal static Target ResolveTarget(string root, string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        string workspace = Path.GetFullPath(root);
        if (!Directory.Exists(workspace))
            throw new DirectoryNotFoundException($"Game project folder not found: {workspace}");

        string project = ResolveInside(workspace, Path.Combine(workspace, "MyGame.csproj"));
        if (!File.Exists(project))
            throw new FileNotFoundException($"Game project file not found: {project}");
        string source = ResolveInside(workspace, Path.GetFullPath(Path.Combine(workspace, relativePath)));
        if (!IsCSharpFile(source) || !File.Exists(source))
            throw new FileNotFoundException($"C# source file not found: {source}");

        return new Target(project, source);
    }

    public static bool TryParseDiagnostic(string root, string text,
        out string relativePath, out int line, out int column)
    {
        relativePath = "";
        line = column = 0;
        if (string.IsNullOrWhiteSpace(root) || string.IsNullOrWhiteSpace(text)) return false;

        Match match = Diagnostic.Match(text.Trim());
        if (!match.Success ||
            !int.TryParse(match.Groups["line"].Value, out int parsedLine) ||
            !int.TryParse(match.Groups["column"].Value, out int parsedColumn))
            return false;

        try
        {
            string workspace = Path.GetFullPath(root);
            string file = match.Groups["file"].Value.Trim();
            string fullPath = ResolveInside(workspace,
                Path.GetFullPath(Path.IsPathRooted(file) ? file : Path.Combine(workspace, file)));
            if (!IsCSharpFile(fullPath) || !File.Exists(fullPath)) return false;

            relativePath = Path.GetRelativePath(workspace, fullPath).Replace(Path.DirectorySeparatorChar, '/');
            line = parsedLine;
            column = parsedColumn;
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or
                                   NotSupportedException or System.Security.SecurityException)
        {
            relativePath = "";
            line = column = 0;
            return false;
        }
    }

    private static async Task OpenCoreAsync(Target target, int line, int column)
    {
        if (line < 1) throw new ArgumentOutOfRangeException(nameof(line));
        if (column < 1) throw new ArgumentOutOfRangeException(nameof(column));
        object? dte = await WhenReady(() => FindOpenProject(target.ProjectPath));
        if (dte is null)
        {
            string[] installations = FindCommunityInstallations();
            if (installations.Length == 0)
                throw new FileNotFoundException($"Visual Studio Community was not found. Install the .NET desktop workload or open {target.ProjectPath} and {target.SourcePath} manually.");
            string devenv = Path.Combine(installations[0], "Common7", "IDE", "devenv.exe");
            var start = new ProcessStartInfo(devenv)
            {
                WorkingDirectory = Path.GetDirectoryName(target.ProjectPath)!,
                UseShellExecute = false
            };
            start.ArgumentList.Add(target.ProjectPath);
            using Process process = Process.Start(start)
                ?? throw new InvalidOperationException($"Could not start Visual Studio: {devenv}");

            DateTime deadline = DateTime.UtcNow.AddSeconds(60);
            while (dte is null && DateTime.UtcNow < deadline)
            {
                await Task.Delay(300).ConfigureAwait(false);
                dte = await WhenReady(() => FindOpenProject(target.ProjectPath));
            }
            if (dte is null)
                throw new InvalidOperationException(
                    $"Visual Studio opened but did not report the game project in its automation table: {target.ProjectPath}");
        }

        await WhenReady(() =>
        {
            dynamic automation = dte;
            dynamic window = automation.ItemOperations.OpenFile(target.SourcePath, TextEditorView);
            window.Activate();
            if (line != 1 || column != 1)
                window.Document.Selection.MoveToLineAndOffset(line, column, false);
            automation.MainWindow.Activate();
            return true;
        });
    }

    // VS can register in the ROT before its project system and text editor are ready.
    private static async Task<T> WhenReady<T>(Func<T> operation)
    {
        var elapsed = Stopwatch.StartNew();
        while (true)
        {
            try { return operation(); }
            // The dynamic COM binder can wrap a rejected dispatch lookup as MissingMemberException.
            catch (Exception error) when (elapsed.Elapsed.TotalSeconds < 45 && (error is MissingMemberException ||
                error is COMException com && IsBusy(com)))
            {
                await Task.Delay(250);
            }
        }
    }

    private static bool IsBusy(COMException error) =>
        error.HResult is unchecked((int)0x8001010A) or unchecked((int)0x80010001);

    private static object? FindOpenProject(string projectPath)
    {
        string target = Path.GetFullPath(projectPath);
        Marshal.ThrowExceptionForHR(GetRunningObjectTable(0, out IRunningObjectTable table));
        Marshal.ThrowExceptionForHR(CreateBindCtx(0, out IBindCtx context));
        try
        {
            table.EnumRunning(out IEnumMoniker monikers);
            try
            {
                var items = new IMoniker[1];
                while (monikers.Next(1, items, IntPtr.Zero) == 0)
                {
                    IMoniker moniker = items[0];
                    try
                    {
                        moniker.GetDisplayName(context, null, out string displayName);
                        if (!displayName.StartsWith("!VisualStudio.DTE.", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (table.GetObject(moniker, out object instance) == 0 && ContainsProject(instance, target))
                            return instance;
                    }
                    catch (COMException error) when (!IsBusy(error))
                    {
                        // Visual Studio can revoke an instance while the running-object table is enumerated.
                    }
                    finally { Marshal.ReleaseComObject(moniker); }
                }
            }
            finally { Marshal.ReleaseComObject(monikers); }
        }
        finally
        {
            Marshal.ReleaseComObject(context);
            Marshal.ReleaseComObject(table);
        }
        return null;
    }

    private static bool ContainsProject(object instance, string target)
    {
        try
        {
            dynamic automation = instance;
            dynamic solution = automation.Solution;
            if (!(bool)solution.IsOpen) return false;
            dynamic projects = solution.Projects;
            for (int i = 1; i <= (int)projects.Count; i++)
            {
                dynamic project = projects.Item(i);
                string path = (string)project.FullName;
                if (PathEquals(path, target)) return true;
            }
        }
        catch (COMException error) when (!IsBusy(error)) { return false; }
        catch (Exception ex) when (ex is InvalidOperationException or
                                   Microsoft.CSharp.RuntimeBinder.RuntimeBinderException or
                                   ArgumentException or NotSupportedException)
        {
            return false;
        }
        return false;
    }

    private static bool PathEquals(string left, string right)
    {
        try { return string.Equals(Path.GetFullPath(left), right, StringComparison.OrdinalIgnoreCase); }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException) { return false; }
    }

    private static string[] FindCommunityInstallations()
    {
        string vswhere = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Microsoft Visual Studio", "Installer", "vswhere.exe");
        if (!File.Exists(vswhere)) return [];
        var start = new ProcessStartInfo(vswhere)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true
        };
        foreach (string argument in new[]
                 {
                     "-all", "-products", "Microsoft.VisualStudio.Product.Community",
                     "-format", "json", "-utf8"
                 })
            start.ArgumentList.Add(argument);

        using Process? process = Process.Start(start);
        if (process is null) return [];
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(output)) return [];

        using JsonDocument json = JsonDocument.Parse(output);
        return json.RootElement.EnumerateArray()
            .Where(item => item.TryGetProperty("productId", out JsonElement product) &&
                           product.GetString() == "Microsoft.VisualStudio.Product.Community" &&
                           item.TryGetProperty("installationPath", out JsonElement path))
            .Select(item => item.GetProperty("installationPath").GetString()!)
            .Where(path => File.Exists(Path.Combine(path, "Common7", "IDE", "devenv.exe")))
            .ToArray();
    }

    private static bool IsCSharpFile(string path) => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);

    private static string ResolveInside(string root, string path)
    {
        string full = Path.GetFullPath(path);
        string relative = Path.GetRelativePath(root, full);
        if (relative == "." || Path.IsPathRooted(relative) || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new ArgumentException("The requested source must be inside the game project.");

        string current = root;
        foreach (string part in relative.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            current = Path.Combine(current, part);
            if ((!File.Exists(current) && !Directory.Exists(current)) ||
                (File.GetAttributes(current) & FileAttributes.ReparsePoint) == 0) continue;
            throw new ArgumentException("Symbolic links and junctions are not accepted for game source paths.");
        }
        return full;
    }

    [DllImport("ole32.dll")]
    private static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable table);

    [DllImport("ole32.dll")]
    private static extern int CreateBindCtx(int reserved, out IBindCtx context);
}
