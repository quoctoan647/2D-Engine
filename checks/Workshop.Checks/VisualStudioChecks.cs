using Workshop;

namespace Workshop.Checks;

public static class VisualStudioChecks
{
    public static void Run(string sample)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sample);
        string parent = Path.Combine(Path.GetTempPath(), $"Workshop script check {Guid.NewGuid():N}");
        string root = Path.Combine(parent, "Ball Lab");
        string scripts = Path.Combine(root, "Scripts");
        string source = Path.Combine(scripts, "Enemies", "Drone Brain.cs");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(source)!);
            File.WriteAllText(Path.Combine(root, "MyGame.csproj"), "<Project />");
            File.WriteAllText(source, "class DroneBrain { }");
            File.WriteAllText(Path.Combine(root, "Program.cs"), "class Program { }");
            string project = Path.Combine(root, "MyGame.csproj");
            string relative = "Scripts/Enemies/Drone Brain.cs";

            var target = VisualStudioLauncher.ResolveTarget(root, relative);
            Require(target.ProjectPath == project && target.SourcePath == source,
                "Open target should resolve the game project and nested C# script with spaces.");
            Require(VisualStudioLauncher.ResolveTarget(root, relative.Replace('/', (char)92)) == target,
                "Windows relative paths should resolve.");
            RejectTarget("../escape.cs");
            Require(VisualStudioLauncher.ResolveTarget(root, "Program.cs").SourcePath ==
                Path.Combine(root, "Program.cs"), "Project bootstrap source should open in game context.");
            RejectTarget("Scripts/Enemies/Missing.cs");
            RejectTarget("Scripts");

            string compiler = $"{source}(18,7): error CS1029: #error: 'Check script failure' [{project}]";
            Require(VisualStudioLauncher.TryParseDiagnostic(root, compiler, out string file, out int line, out int column) &&
                file == relative && line == 18 && column == 7,
                "Absolute C# diagnostics with project paths should resolve.");
            string relativeDiagnostic = @"Scripts\Enemies\Drone Brain.cs(3,11): warning CS0168: The variable is declared but never used";
            Require(VisualStudioLauncher.TryParseDiagnostic(root, relativeDiagnostic, out file, out line, out column) &&
                file == relative && line == 3 && column == 11,
                "Relative C# diagnostics should resolve.");
            Require(VisualStudioLauncher.TryParseDiagnostic(root,
                    $"{Path.Combine(root, "Program.cs")}(2,4): error CS0103: The name is unknown",
                    out file, out line, out column) && file == "Program.cs" && line == 2 && column == 4,
                "Project source diagnostics should be navigable.");
            RejectDiagnostic(root, $"{Path.Combine(parent, "outside.cs")}(2,4): error CS0103: The name is unknown");
            RejectDiagnostic(root, $"{Path.Combine(root, "Scripts", "missing.cs")}(2,4): error CS0103: The name is unknown");
            RejectDiagnostic(root, "Build failed with 1 error.");
            RejectDiagnostic(root, $"{source}(0,4): error CS0103: The name is unknown");

            string sampleRoot = Path.GetFullPath(sample);
            var sampleTarget = VisualStudioLauncher.ResolveTarget(sampleRoot, "Scripts/BallController.cs");
            Require(File.Exists(sampleTarget.ProjectPath) && File.Exists(sampleTarget.SourcePath),
                "A real sample project and source should resolve.");
            Console.WriteLine("PASS T18 VS: project-aware paths, space and nested paths, C# diagnostic parsing and workspace guards.");
        }
        finally
        {
            if (Directory.Exists(parent)) Directory.Delete(parent, recursive: true);
        }

        void RejectTarget(string path)
        {
            try { VisualStudioLauncher.ResolveTarget(root, path); }
            catch (Exception ex) when (ex is ArgumentException or FileNotFoundException) { return; }
            throw new InvalidOperationException($"Unsafe or missing source was accepted: {path}");
        }
    }

    private static void RejectDiagnostic(string root, string text)
    {
        Require(!VisualStudioLauncher.TryParseDiagnostic(root, text, out string file, out int line, out int column) &&
            file.Length == 0 && line == 0 && column == 0,
            $"Non-script or invalid diagnostic was accepted: {text}");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
