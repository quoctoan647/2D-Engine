using System.Numerics;
using System.Text.Json;
using Engine2D.Core;
using Workshop;

internal static class ProjectWorkflowChecks
{
    public static void Run(string sampleRoot)
    {
        var doc = new EditorSession(sampleRoot) { SelectedId = "ball" };
        var old = doc.SelectedScript!;
        doc.SetScriptProperties(new() { ["moveSpeed"] = JsonSerializer.SerializeToElement(75f) });
        doc.History(false);
        Require(doc.SelectedScript == old, "Script history did not recover the previous binding.");
        doc.History(true);
        Require(doc.SelectedScript!.Properties["moveSpeed"].GetInt32() == 75, "Redo lost the speed override.");
        var room = RoomSettings.Read(doc.Scene);
        doc.ApplyRoom(room with { Size = new(750, 500), Substeps = 8 });
        doc.History(false);
        Require(RoomSettings.Read(doc.Scene) == room, "Room history lost settings.");
        var draft = new ProjectDraft(doc.Workspace);
        draft.Settings.Name = "Unsaved";
        Require(doc.Workspace.Settings.Name != draft.Settings.Name, "Project draft mutated the open document.");

        var button = Button("startButton", "other", 2);
        doc.AddSceneButton(button);
        doc.History(false);
        Require(!doc.Scene.Entities.Contains(button), "Undo left the created button in the scene.");
        doc.History(true);
        doc.Add(true, "copyButton");
        Require(doc.Selected?.Script?.Properties["targetSceneId"].GetString() == "other", "Button copy lost the route.");
        doc.History(false);
        Require(doc.Selected == button && !ReferenceEquals(doc.SelectedScript, old), "Undo did not select the original button.");
        var parent = new Entity2D { Id = "parent", Position = new(120, 140), LocalScale = 1.5f };
        var scene = new Scene2D { Entities = [parent, button] };
        scene.Reparent(button, parent);
        button.LocalScale = 1;
        button.LocalPosition = new(45, 0);
        button.LocalRotationRadians = MathF.PI / 2;
        var point = button.Position + new Vector2(0, 40);
        var lower = Button("lower", "wrong", 0);
        var disabled = Button("disabled", "wrong", 4);
        lower.Position = disabled.Position = point;
        disabled.Enabled = false;
        scene.Entities.Insert(1, lower);
        scene.Entities.Add(disabled);
        using var session = new GameSession2D(scene, new Dictionary<string, Func<IGameScript>>
        {
            ["engine2d.scene-button"] = () => new SceneButton()
        }) { SceneLoader = id => new Scene2D { Name = id } };
        session.Advance(session.FixedStepSeconds, new InputSnapshot(new PointerSnapshot2D(WorldPosition: point,
            ButtonsDown: PointerButton2D.Left)));
        Require(session.RuntimeScene.Name == "other", "Rotated, parented button did not win the pointer hit.");
        Console.WriteLine("PASS T23/T25/T27: scene and script history, button copy, rotation, parent scale, layer and disabled hit test.");
    }

    private static Entity2D Button(string id, string target, int layer) => new()
    {
        Id = id, Sprite = new() { Layer = layer }, Size = new(100, 16),
        Script = new() { TypeId = "engine2d.scene-button", Properties = new()
        {
            ["targetSceneId"] = JsonSerializer.SerializeToElement(target)
        } }
    };

    private static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }
}
