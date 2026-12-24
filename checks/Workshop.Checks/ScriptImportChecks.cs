using Workshop;

internal static class ScriptImportChecks
{
    public static void Run(string sampleRoot)
    {
        string sourceProject = Path.Combine(sampleRoot, "BallLab");
        string root = Path.Combine(Path.GetTempPath(), "script-import-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            foreach (string relative in new[]
                     {
                         "project.engine2d.json", "Scenes/Main.scene.json",
                         "Assets/Textures/ball.png", "Assets/Textures/ASSET-LICENSE.txt"
                     })
            {
                string target = Path.Combine(root, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(Path.Combine(sourceProject, relative), target);
            }

            string source = Path.Combine(sourceProject, "Scripts/BallController.cs");
            string importedPath = ScriptImporter.Import(root, source);
            string imported = Path.Combine(root, importedPath.Replace('/', Path.DirectorySeparatorChar));
            Require(importedPath == "Scripts/BallController.cs", "The imported path must be project-relative.");
            Require(File.ReadAllBytes(source).AsSpan().SequenceEqual(File.ReadAllBytes(imported)),
                "Import must preserve the original C# bytes.");
            Require(ScriptCatalog.Scan(root).Scripts.Any(item => item.TypeId == "lab.ball"),
                "Workshop could not discover the imported gameplay script.");

            Reject(() => ScriptImporter.Import(root, source), "existing destination");
            string duplicateId = Path.Combine(Path.GetTempPath(), "script-import-duplicate-" + Guid.NewGuid().ToString("N") + ".cs");
            try
            {
                File.WriteAllText(duplicateId, """
                    using Engine2D.Core;
                    [GameScript("lab.ball")]
                    public sealed class OtherBall : IGameScript { }
                    """);
                string before = File.ReadAllText(imported);
                Reject(() => ScriptImporter.Import(root, duplicateId), "duplicate script ID");
                Require(File.ReadAllText(imported) == before &&
                    !File.Exists(Path.Combine(root, "Scripts", Path.GetFileName(duplicateId))),
                    "A rejected duplicate must preserve every existing script.");
            }
            finally
            {
                if (File.Exists(duplicateId)) File.Delete(duplicateId);
            }

            string invalid = Path.Combine(Path.GetTempPath(), "script-import-invalid-" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                File.WriteAllText(invalid, "untrusted and invalid");
                Reject(() => ScriptImporter.Import(root, invalid), "non-C# source");
            }
            finally
            {
                if (File.Exists(invalid)) File.Delete(invalid);
            }

            Require(!Directory.EnumerateFiles(Path.Combine(root, "Scripts"), ".import-*.cs").Any(),
                "A failed import must clean up its temporary file.");
            Console.WriteLine("PASS script import: source bytes, discovery, path collision, duplicate IDs and cleanup.");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void Reject(Action action, string description)
    {
        try { action(); }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or ArgumentException or UnauthorizedAccessException)
        {
            return;
        }
        throw new InvalidOperationException($"Expected script import to reject {description}.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
