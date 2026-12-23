using Engine2D.Core;
using Engine2D.Runtime;
using Workshop;

public static class SceneCatalogChecks
{
    public static void Run(string sampleRoot)
    {
        string root = Path.Combine(Path.GetTempPath(), "scene-catalog-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "Scenes"));
        Directory.CreateDirectory(Path.Combine(root, "Assets", "Textures"));
        File.Copy(Path.Combine(sampleRoot, "project.engine2d.json"), Path.Combine(root, "project.engine2d.json"));
        File.Copy(Path.Combine(sampleRoot, "Scenes", "Main.scene.json"), Path.Combine(root, "Scenes", "Main.scene.json"));
        File.Copy(Path.Combine(sampleRoot, "Assets", "Textures", "ball.png"), Path.Combine(root, "Assets", "Textures", "ball.png"));

        try
        {
            Engine2DWorkspace original = Engine2DWorkspace.Load(root);
            Engine2DWorkspace renamed = SceneCatalog.Rename(original, "main", "Court");
            Require(original.Settings.Scenes.Single().Name == "Main", "Rename mutated the previously loaded workspace.");
            Require(renamed.Settings.Scenes.Single().Name == "Court", "Rename did not persist to the candidate manifest.");
            Require(Engine2DWorkspace.Load(root).Settings.Scenes.Single().Name == "Court", "Rename did not persist to disk.");

            Engine2DWorkspace created = SceneCatalog.Create(renamed, "bonus", "Bonus Room");
            string createdPath = Path.Combine(root, "Scenes", "bonus.scene.json");
            Scene2D newScene = Scene2D.Load(createdPath);
            Require(newScene.Name == "Bonus Room" && newScene.ActiveCameraEntityId == "main-camera" &&
                newScene.Entities.Single().Camera is not null, "New scene did not use the valid Engine2D scene format with its default camera.");

            string unregistered = Path.Combine(root, "Scenes", "Found.json");
            Scene2D existingScene = Scene2D.Load(Path.Combine(root, "Scenes", "Main.scene.json"));
            existingScene.Name = "Found Scene";
            existingScene.Save(unregistered);
            Engine2DWorkspace registered = SceneCatalog.RegisterExisting(created, "found", "Found", "Scenes/Found.json");
            Require(registered.Settings.Scenes.Any(scene => scene.Id == "found") &&
                Scene2D.Load(registered.GetScenePath("found")).Name == "Found Scene",
                "Register Existing did not add and open an existing scene.");

            Engine2DWorkspace copied = SceneCatalog.Duplicate(registered, "main", "archive-copy", "Archive Copy");
            string copyPath = Path.Combine(root, "Scenes", "archive-copy.scene.json");
            Scene2D duplicate = Scene2D.Load(copyPath);
            Require(duplicate.Name == "Archive Copy" && duplicate.Entities.Count == Scene2D.Load(Path.Combine(root, "Scenes", "Main.scene.json")).Entities.Count,
                "Duplicate scene was not written in the Engine2D scene format.");

            Engine2DWorkspace moved = SceneCatalog.Relocate(copied, "archive-copy", "Scenes/Archive/Level.scene.json");
            string movedPath = Path.Combine(root, "Scenes", "Archive", "Level.scene.json");
            Require(moved.Settings.Scenes.Single(scene => scene.Id == "archive-copy").Path == "Scenes/Archive/Level.scene.json",
                "Relocation did not update the manifest.");
            Require(File.Exists(movedPath) && !File.Exists(copyPath), "Relocation did not move the registered scene file.");
            Require(Scene2D.Load(movedPath).Name == "Archive Copy", "Relocation changed scene content.");

            Reject(() => SceneCatalog.Create(moved, "BONUS", "Duplicate ID"), "case-insensitive scene ID collision");
            Reject(() => SceneCatalog.Relocate(moved, "bonus", "../outside.json"), "scene path traversal");
            Reject(() => SceneCatalog.Relocate(moved, "bonus", "Scenes/Archive/Level.scene.json"), "destination collision");
            Engine2DWorkspace bonusStartup = SceneCatalog.SetStartup(moved, "bonus");
            Reject(() => SceneCatalog.Remove(bonusStartup, "bonus"), "remove startup scene");

            Engine2DWorkspace changedStartup = SceneCatalog.SetStartup(bonusStartup, "main");
            Engine2DWorkspace removed = SceneCatalog.Remove(changedStartup, "archive-copy");
            Require(!removed.Settings.Scenes.Any(scene => scene.Id == "archive-copy") && File.Exists(movedPath),
                "Removing a registration deleted or retained its manifest entry unexpectedly.");
            Require(Engine2DWorkspace.Load(root).Settings.Scenes.All(scene => scene.Id != "archive-copy"),
                "Remove did not persist the catalog.");
            Console.WriteLine("PASS T23: new, register-safe, duplicate, rename, relocate, startup and remove scene catalog operations.");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }

    private static void Reject(Action action, string name)
    {
        try { action(); }
        catch (Exception error) when (error is ArgumentException or InvalidOperationException or IOException)
        {
            return;
        }
        throw new InvalidOperationException($"Scene catalog did not reject {name}.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
