using System.Text.Json;
using Engine2D.Core;
using Workshop;

internal static class EntityIdentityChecks
{
    public static void Run(string sample)
    {
        var doc = new EditorSession(sample);
        var scene = doc.Scene;
        var camera = scene.Entities.Single(e => e.Id == scene.ActiveCameraEntityId);
        var parent = scene.Entities.Single(e => e.Id == "floor");
        var child = scene.Entities.Single(e => e.Id == "goal");
        var ball = scene.Entities.Single(e => e.Id == "ball");
        camera.Camera!.FollowEntityId = parent.Id;
        scene.Reparent(child, parent);
        var start = child.Position;
        scene.Script = new() { TypeId = "test.scene", Properties = new()
        {
            ["focus"] = JsonSerializer.SerializeToElement(parent.Id),
            ["title"] = JsonSerializer.SerializeToElement(parent.Id)
        } };
        child.Script = new() { TypeId = "test.entity" };
        ball.Script = null;
        var target = new ScenePropertyDescriptor("focus", "Focus", null, typeof(string), null, null,
            ScenePropertyReferenceKind.Entity, DefaultValue: JsonSerializer.SerializeToElement("floor"));
        ScriptMetadataEntry[] meta = [
            new("test.scene", "Scene", "", true, [target, target with { Name = "title", ReferenceKind = ScenePropertyReferenceKind.None }]),
            new("test.entity", "Entity", "", false, [target])
        ];
        doc.SelectedId = "floor";
        foreach (var invalid in new[] { "", " ", "ball" })
        {
            try { doc.RenameSelected(invalid, meta); throw new Exception("Invalid ID accepted."); }
            catch (ArgumentException) { }
        }
        try { doc.RenameSelected("pad", []); throw new Exception("Missing script metadata accepted."); }
        catch (InvalidOperationException) { }
        Require(!doc.Dirty && !doc.CanUndo && parent.Id == "floor", "Rejected rename mutated the scene.");
        doc.RenameSelected("pad", meta);
        Require(doc.Selected == parent && child.ParentId == "pad" && child.Position == start &&
            camera.Camera.FollowEntityId == "pad" && scene.Script.Properties["focus"].GetString() == "pad" &&
            scene.Script.Properties["title"].GetString() == "floor" && child.Script.Properties["focus"].GetString() == "pad",
            "Rename lost the hierarchy or rewrote a plain string.");
        doc.History(false);
        Require(parent.Id == "floor" && child.ParentId == "floor" && camera.Camera.FollowEntityId == "floor" &&
            !child.Script.Properties.ContainsKey("focus"), "Undo did not restore the original implicit default.");
        doc.History(true);
        doc.SelectedId = camera.Id;
        doc.RenameSelected("lens", meta);
        Require(scene.ActiveCameraEntityId == "lens", "Active camera ID lost.");
        doc.SelectedId = child.Id;
        doc.SetGroups(["drones", " enemies ", "DRONES"]);
        doc.Add(true, "copy");
        var copy = doc.Selected!;
        Require(copy.Parent == parent && copy.Groups.Count == 2 && scene.InGroup("Drones").Count() == 2 &&
            copy.Script?.Properties["focus"].GetString() == "pad", "Copy lost groups, parent or script.");
        doc.History(false);
        doc.History(false);
        Require(child.Groups.Count == 0 && doc.Selected == child, "Undo failed for groups or copy.");
        doc.History(true);
        doc.History(true);
        copy.Groups.Clear();
        copy.Script!.Properties.Clear();
        Require(child.Groups.Count == 2 && child.Script.Properties.Count == 1, "Copied values share mutable state.");
        string path = Path.Combine(Path.GetTempPath(), $"identity-{Guid.NewGuid():N}.scene.json");
        try
        {
            scene.Save(path);
            var restored = Scene2D.Load(path);
            Require(restored.InGroup("drones").Single().Parent?.Id == "pad" &&
                restored.ActiveCameraEntityId == "lens", "Reopening lost groups or IDs.");
        }
        finally { File.Delete(path); }
        Console.WriteLine("PASS T29: guarded rename, explicit and default references, groups, duplicate, undo/redo and reopen.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
