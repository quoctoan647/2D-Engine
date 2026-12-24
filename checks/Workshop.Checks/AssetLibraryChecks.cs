using System.Text.Json.Nodes;
using Engine2D.Runtime;
using Workshop;

internal static class AssetLibraryChecks
{
    public static void Run(string sampleRoot)
    {
        string source = Directory.Exists(Path.Combine(sampleRoot, "BallLab"))
            ? Path.Combine(sampleRoot, "BallLab") : sampleRoot;
        if (!File.Exists(Path.Combine(source, "MyGame.csproj")))
            throw new DirectoryNotFoundException("Asset Library checks require the Samples directory or a Ball Lab folder.");
        string root = Path.Combine(Path.GetTempPath(), "asset-library-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            CopyProject(source, root);
            AddSecondScene(root);
            var workspace = Engine2DWorkspace.Load(root);
            var session = new EditorSession(root);
            var library = new AssetLibrary(session);
            Require(library.ListAssets().Any(item => item.RelativePath == "Assets/Textures/ball.png"), "Root asset listing.");
            Require(library.FindReferences("Assets/Textures/ball.png").Count == 2, "Cross-scene reference search.");

            library.AssignAsset("goal", "Assets/Textures/ball.png");
            Require(session.Dirty, "Assignment must mark the scene dirty.");
            Require(library.FindReferences("Assets/Textures/ball.png").Count == 3, "Dirty current scene reference.");
            Reject(() => library.Delete("Assets/Textures/ball.png"), "Referenced asset deletion");
            Reject(() => library.Move("Assets/Textures/ball.png", "Assets/Textures/moved.png"), "Dirty scene move");
            session.Save();

            workspace = Engine2DWorkspace.Load(root);
            session = new EditorSession(root);
            library = new AssetLibrary(session);
            Reject(() => library.Delete("Assets/Textures/ball.png"), "Saved referenced asset deletion");
            AssetOperationPreview preview = library.PreviewMove("Assets/Textures/ball.png", "Assets/Textures/moved.png");
            Require(preview.References.Count == 3 && preview.AffectedScenes.Count == 2, "Affected scene preview.");

            string lockedScene = workspace.GetScenePath(workspace.Settings.Scenes[1].Id);
            string before = File.ReadAllText(lockedScene);
            using (new FileStream(lockedScene, FileMode.Open, FileAccess.Read, FileShare.Read))
                Reject(() => library.Move("Assets/Textures/ball.png", "Assets/Textures/moved.png"), "Locked-scene move");
            Require(File.Exists(Path.Combine(root, "Assets/Textures/ball.png")) &&
                !File.Exists(Path.Combine(root, "Assets/Textures/moved.png")) && File.ReadAllText(lockedScene) == before,
                "Failed move must roll back its asset and scene writes.");

            library.Move("Assets/Textures/ball.png", "Assets/Textures/moved.png");
            workspace = Engine2DWorkspace.Load(root);
            Require(workspace.Settings.Scenes.All(entry => SceneReferences(workspace.GetScenePath(entry.Id), "Assets/Textures/moved.png")),
                "Move must update scene references.");

            library = new AssetLibrary(new EditorSession(root));
            AssetRootPreview rootPreview = library.PreviewAssetRoot("Assets/Custom");
            Require(rootPreview.References.Count == 3 && rootPreview.FileCount > 0,
                "Asset-root preview must show files and all scene references.");
            library.ChangeAssetRoot("Assets/Custom");
            workspace = Engine2DWorkspace.Load(root);
            library = new AssetLibrary(new EditorSession(root));
            Require(library.AssetRoot == Path.Combine(root, "Assets", "Custom") &&
                library.ListAssets().Single().RelativePath == "Assets/Custom/Textures/moved.png", "Custom asset root listing.");
            Require(!File.Exists(Path.Combine(root, "Assets/Textures/moved.png")),
                "Changing asset root must move assets without leaving a duplicate.");

            string invalid = Path.Combine(root, "Assets/Custom/invalid.png");
            File.WriteAllText(invalid, "not a PNG");
            Reject(() => library.AssignAsset("goal", "Assets/Custom/invalid.png"), "Invalid PNG assignment");

            File.Delete(Path.Combine(root, "Assets/Custom/Textures/moved.png"));
            IReadOnlyList<ProjectRepair> repairs = AssetLibrary.InspectRepair(root);
            Require(repairs.Count(item => item.Kind == RepairKind.MissingAsset) == 3, "Broken-asset inspection.");
            File.Copy(Path.Combine(source, "Assets/Textures/ball.png"), Path.Combine(root, "Assets/Custom/replacement.png"));
            AssetLibrary.RelinkBrokenAsset(root, "Assets/Custom/Textures/moved.png", "Assets/Custom/replacement.png");
            Require(AssetLibrary.InspectRepair(root).Count == 0, "Broken asset repair.");

            string manifestPath = Path.Combine(root, Engine2DWorkspace.ManifestName);
            JsonObject manifest = JsonNode.Parse(File.ReadAllBytes(manifestPath))!.AsObject();
            manifest["scenes"]!.AsArray()[1]!["path"] = "Scenes/Missing.scene.json";
            File.WriteAllText(manifestPath, manifest.ToJsonString(new() { WriteIndented = true }));
            Require(AssetLibrary.InspectRepair(root).Single().Kind == RepairKind.MissingScene, "Missing scene inspection.");
            AssetLibrary.RelinkMissingScene(root, "second", "Scenes/Second.scene.json");
            Require(AssetLibrary.InspectRepair(root).Count == 0, "Missing scene repair.");

            Reject(() => library.PreviewMove("Assets/Custom/replacement.png", "Assets/Custom/../escape.png"), "Traversal");
            Console.WriteLine("PASS T26 asset indexing, cross-scene and dirty references, history, delete guard, move rollback, custom roots and repair.");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }

    private static bool SceneReferences(string path, string expected) =>
        Engine2D.Core.Scene2D.Load(path).Entities.Any(entity => entity.Sprite?.AssetPath == expected);

    private static void AddSecondScene(string root)
    {
        string first = Path.Combine(root, "Scenes", "Main.scene.json");
        File.Copy(first, Path.Combine(root, "Scenes", "Second.scene.json"));
        string path = Path.Combine(root, Engine2DWorkspace.ManifestName);
        JsonObject json = JsonNode.Parse(File.ReadAllBytes(path))!.AsObject();
        json["scenes"]!.AsArray().Add(new JsonObject { ["id"] = "second", ["name"] = "Second room", ["path"] = "Scenes/Second.scene.json" });
        File.WriteAllText(path, json.ToJsonString(new() { WriteIndented = true }));
    }

    private static void CopyProject(string source, string destination)
    {
        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(source, file);
            if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj" or "Build")) continue;
            string target = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
    }

    private static void Reject(Action action, string description)
    {
        try { action(); }
        catch (Exception error) when (error is IOException or InvalidOperationException or InvalidDataException or UnauthorizedAccessException)
        { return; }
        throw new InvalidOperationException("Expected failure: " + description);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
