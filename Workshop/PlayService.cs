using System.Diagnostics;

namespace Workshop;

internal static class PlayService
{
    public static void ConfigurePlayback(ProcessStartInfo start, IntPtr host)
    {
        if (host != IntPtr.Zero)
            start.Environment["ENGINE2D_HOST"] = $"{Environment.ProcessId}:{host.ToInt64()}";
        start.Environment["ENGINE2D_PLAYBACK"] = "1";
        start.RedirectStandardInput = true;
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        start.CreateNoWindow = true;
    }

    public static async Task<(ProcessStartInfo StartInfo, string Log)> BuildForPlay(
        string cli, EditorSession session, bool currentScene = false)
    {
        if (session.Dirty) session.Save();

        // Deleted source assets can still exist in the incremental build directory.
        var validation = session.Workspace.Validate();
        if (!validation.IsValid) throw new InvalidDataException(string.Join(Environment.NewLine, validation.Errors));

        string root = session.Workspace.RootDirectory;
        string log = await RunCli(cli, root, "prepare-play");
        string directory = Path.Combine(root, "bin", "Debug", "net10.0-windows");
        string executable = Path.Combine(directory, "MyGame.exe");
        if (!File.Exists(executable))
            throw new FileNotFoundException($"{log}\r\nMissing game executable: {executable}");

        var start = new ProcessStartInfo(executable)
        {
            WorkingDirectory = directory,
            UseShellExecute = false
        };
        if (currentScene)
        {
            start.ArgumentList.Add("--scene");
            start.ArgumentList.Add(session.CurrentSceneId);
        }
        return (start, log);
    }

    public static async Task<string> RunCli(string cli, string folder, string command)
    {
        string project = Path.GetFullPath(cli);
        string workspace = Path.GetFullPath(folder);
        if (!File.Exists(project))
            throw new FileNotFoundException($"CLI project not found: {project}");
        if (!Directory.Exists(workspace))
            throw new DirectoryNotFoundException($"Game folder not found: {workspace}");

        var info = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = Path.GetDirectoryName(project)!,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (string arg in new[] { "run", "--project", project, "--", command, workspace })
            info.ArgumentList.Add(arg);

        using var process = Process.Start(info)
            ?? throw new InvalidOperationException("Cannot start the CLI.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        string log = (await stdout + Environment.NewLine + await stderr).Trim();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"{workspace}\r\nExit {process.ExitCode}\r\n{log}");
        return log;
    }
}
