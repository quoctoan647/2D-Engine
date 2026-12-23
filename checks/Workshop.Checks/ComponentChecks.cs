using System.Numerics;
using Engine2D.Core;
using Workshop;

internal static class ComponentChecks
{
    private static void Require(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    public static void Run(string sample, string scratch)
    {
        string root = Path.Combine(scratch, "Components");
        Directory.CreateDirectory(Path.Combine(root, "Scenes"));
        File.Copy(Path.Combine(sample, "project.engine2d.json"), Path.Combine(root, "project.engine2d.json"));
        string scene = Path.Combine(root, "Scenes", "Main.scene.json");
        new Scene2D { Physics = new() { Gravity = Vector2.Zero } }.Save(scene);
        var doc = new EditorSession(root);
        doc.SetGravity(new(0, 900));
        doc.History(false);
        Require(doc.Scene.Physics.Gravity == Vector2.Zero, "Gravity Undo failed.");
        doc.History(true);

        void Apply(ComponentState state, string? active = null)
        {
            var item = doc.Selected!;
            doc.Apply(item.Name, item.Position, item.Size, null, null, false, state,
                active ?? doc.Scene.ActiveCameraEntityId);
        }

        void Reject(ComponentState state)
        {
            var before = EditorSession.Pose.Read(doc.Selected!);
            var flags = (doc.Dirty, doc.CanUndo, doc.CanRedo, doc.Scene.ActiveCameraEntityId);
            try { Apply(state); throw new Exception("Invalid components accepted."); }
            catch (ArgumentException) { }
            Require(before == EditorSession.Pose.Read(doc.Selected!) &&
                flags == (doc.Dirty, doc.CanUndo, doc.CanRedo, doc.Scene.ActiveCameraEntityId),
                "Invalid edit changed the scene or history.");
        }

        var solid = new SpriteValues("", Vector4.One, 0);
        var body = new BodyValues(BodyType2D.Static, Vector2.Zero, 1, 0, false);
        var box = new ColliderValues(null, null, Vector2.Zero, false, 1, .3f, 0);
        var block = new ComponentState(true, solid, body, box, null);
        doc.Add(false, "floor");
        doc.Apply("Floor", new(400, 500), new(800, 40), null, null, false, block, null);
        doc.Add(false, "ball");
        var dynamicBall = block with
        {
            Body = body with { Type = BodyType2D.Dynamic },
            Shape = box with { Radius = 20 }
        };
        doc.Apply("Ball", new(400, 100), new(40), null, null, false, dynamicBall, null);
        Reject(dynamicBall with { Shape = null });
        Reject(dynamicBall with { Body = null });
        Reject(dynamicBall with { Shape = box with { Radius = -1 } });
        try { doc.Add(false, "ball"); throw new Exception("Duplicate ID accepted."); }
        catch (ArgumentException) { }

        doc.Add(false, "goal");
        var goal = block with
        {
            Sprite = new("", new(.1f, .8f, .4f, .65f), 1),
            Shape = box with { Trigger = true }
        };
        doc.Apply("Goal", new(400, 300), new(100, 88), null, null, false, goal, null);
        var edited = goal with
        {
            Enabled = false,
            Sprite = solid with { Layer = 5 },
            Shape = box with { Size = new(60, 50), Offset = new(1, 2) }
        };
        Apply(edited);
        doc.History(false);
        Require(ComponentState.Read(doc.Selected!) == goal, "One Undo must restore all fields.");
        doc.History(true);
        doc.Edit("Resized", new(400, 300), new(250), 1);
        Require(ComponentState.Read(doc.Selected!) == edited, "Resize replaced the explicit hitbox.");
        doc.Save();
        doc = new EditorSession(root) { SelectedId = "goal" };
        Require(ComponentState.Read(doc.Selected!) == edited, "Component values lost after reopen.");
        Apply(goal);

        doc.Add(false, "camera");
        var camera = new ComponentState(true, null, null, null, new(1.5f, "ball", new(0, -25)));
        Apply(camera, "camera");
        doc.History(false);
        Require(doc.Scene.ActiveCameraEntityId == null && doc.Selected!.Camera == null, "Camera Undo failed.");
        doc.History(true);
        Require(doc.Scene.ActiveCameraEntityId == "camera", "Camera Redo failed.");
        Reject(camera with { Camera = null });
        Reject(camera with { Enabled = false });
        Reject(camera with { Camera = new(1, "missing", default) });
        doc.SelectedId = "ball";
        Reject(dynamicBall with { Camera = new(1, "camera", default) });
        var ballPose = doc.Selected!;
        doc.Add(false, "parent");
        doc.Edit("Rig", new(480, 250), new(2), 1, angle: .5f, scale: 1.2f);
        var rig = doc.Selected;
        doc.SelectedId = "ball";
        doc.Reparent(rig);
        var local = ballPose.LocalPosition;
        Apply(dynamicBall with { Sprite = null });
        doc.History(false);
        Require(ballPose.Parent == rig && ballPose.LocalPosition == local && ballPose.Sprite != null,
            "Component Undo changed the rotated parent or local pose.");
        doc.Reparent(null);
        doc.Save();

        var saved = Scene2D.Load(scene);
        var probe = new Probe();
        foreach (var e in saved.Entities.Where(e => e.Id is "goal" or "ball"))
            e.Script = new() { TypeId = e.Id };
        using var game = new GameSession2D(saved, new Dictionary<string, Func<IGameScript>>
        {
            ["goal"] = () => probe,
            ["ball"] = () => new ContactProbe(probe)
        });
        for (int i = 0; i < 150; ++i) game.StepOnce(new InputSnapshot());
        var ball = game.RuntimeScene.Entities.Single(e => e.Id == "ball");
        var lens = game.RuntimeScene.Entities.Single(e => e.Id == "camera");
        Require(probe.Entered && probe.Landed && ball.Position.Y > 400 &&
            lens.Position == ball.Position + new Vector2(0, -25), "Trigger, gravity, contact or follow failed.");
        Console.WriteLine("PASS T24: components, atomic history, camera guards, trigger, gravity and contact.");
    }

    private sealed class Probe : IGameScript
    {
        public bool Entered, Landed;
        public void OnUpdate(GameContext context, float deltaTime) =>
            Entered |= context.GetTriggerOverlaps().Contains("ball");
    }

    private sealed class ContactProbe(Probe result) : IGameScript
    {
        public void OnUpdate(GameContext context, float deltaTime) =>
            result.Landed |= context.GetContacts().Count > 0;
    }
}
