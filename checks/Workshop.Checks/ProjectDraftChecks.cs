using System.Text.Json;
using Engine2D.Core;
using Engine2D.Runtime;
using Workshop;

internal static class ProjectDraftChecks
{
    public static void Run(string sampleRoot)
    {
        string root = Path.Combine(Path.GetTempPath(), "project-draft-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(Path.Combine(root, "Scenes"));
        Directory.CreateDirectory(Path.Combine(root, "Assets", "Textures"));
        File.Copy(Path.Combine(sampleRoot, "project.engine2d.json"), Path.Combine(root, "project.engine2d.json"));
        File.Copy(Path.Combine(sampleRoot, "Scenes", "Main.scene.json"), Path.Combine(root, "Scenes", "Main.scene.json"));
        File.Copy(Path.Combine(sampleRoot, "Assets", "Textures", "ball.png"), Path.Combine(root, "Assets", "Textures", "ball.png"));

        try
        {
            Engine2DWorkspace workspace = Engine2DWorkspace.Load(root);
            ProjectDraft settings = new(workspace);
            settings.Settings.Window.Title = "Draft title";
            settings.Settings.InputActions["draft"] = new() { Keys = [GameKey2D.F1] };
            Engine2DWorkspace saved = settings.Save();
            Require(saved.Settings.Window.Title == "Draft title" && saved.Settings.InputActions["draft"].Keys.Contains(GameKey2D.F1),
                "Save did not persist the edited settings.");
            Require(saved.Settings.Scenes.Single().Path == workspace.Settings.Scenes.Single().Path,
                "Save changed an unrelated scene reference.");

            ProjectDraft stale = new(saved);
            File.AppendAllText(saved.ManifestPath, " ");
            stale.Settings.Window.Title = "Must not win";
            Reject(() => stale.Save(), "external manifest edit");
            Engine2DWorkspace.Load(root);

            ProjectDraft multi = new(saved);
            Scene2D scene = new() { Name = "Second", Size = new(640, 360) };
            string stagedScene = Path.Combine(root, "Scenes", "Second.scene.json");
            scene.Save(stagedScene);
            byte[] validScene = File.ReadAllBytes(stagedScene);
            File.Delete(stagedScene);
            multi.Settings.Scenes.Add(new Engine2DSceneEntry { Id = "second", Name = "Second", Path = "Scenes/Second.scene.json" });
            Engine2DWorkspace expanded = multi.Save(new Dictionary<string, byte[]> { ["Scenes/Second.scene.json"] = validScene });
            Require(expanded.Settings.Scenes.Count == 2 && File.Exists(Path.Combine(root, "Scenes", "Second.scene.json")),
                "Scene and catalog did not commit together.");

            ProjectDraft invalid = new(expanded);
            Scene2D broken = new() { Name = "Broken", Size = new(640, 360) };
            broken.Entities.Add(new Entity2D
            {
                Id = "missing", Name = "Missing texture", Position = new(10, 10), Size = new(16, 16),
                Sprite = new Sprite2D { AssetPath = "Assets/Textures/missing.png" }
            });
            string invalidPath = Path.Combine(root, "Scenes", "Broken.scene.json");
            broken.Save(invalidPath);
            byte[] invalidBytes = File.ReadAllBytes(invalidPath);
            File.Delete(invalidPath);
            invalid.Settings.Scenes.Add(new Engine2DSceneEntry { Id = "broken", Name = "Broken", Path = "Scenes/Broken.scene.json" });
            Reject(() => invalid.Save(new Dictionary<string, byte[]> { ["Scenes/Broken.scene.json"] = invalidBytes }), "invalid transaction");
            Require(!File.Exists(invalidPath) && !File.Exists(Path.Combine(root, ".project.engine2d.lock")),
                "Failed validation left staged content or a lock file behind.");

            ProjectDraft conflict = new(expanded);
            Reject(() => conflict.Save(new Dictionary<string, byte[]> { ["Scenes/Main.scene.json"] = validScene }), "overwrite");
            Reject(() => conflict.Save(new Dictionary<string, byte[]> { ["../outside.png"] = validScene }), "traversal");
            Console.WriteLine("PASS T21.1: manifest drafts, external edit guard, safe atomic scene creation and rollback.");
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static void Reject(Action action, string label)
    {
        try { action(); }
        catch (Exception exception) when (exception is IOException or InvalidDataException or InvalidOperationException)
        { return; }
        throw new InvalidOperationException($"Expected {label} to be rejected.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
