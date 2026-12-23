using Engine2D.Core;
using Engine2D.Runtime;
using System.Numerics;

namespace Workshop;

public sealed class EditorSession
{
    public Engine2DWorkspace Workspace { get; }
    public string CurrentSceneId { get; }
    public string CurrentScenePath => Workspace.GetScenePath(CurrentSceneId);
    public Scene2D Scene { get; }
    public string? SelectedId { get; set; }
    public bool Dirty { get; private set; }
    public bool CanUndo => undo.Count > 0;
    public bool CanRedo => redo.Count > 0;
    private record Change(string Id, Pose From, Pose To);
    internal readonly record struct Pose(Vector2 Position, float Zoom, Vector2 Offset)
    {
        public static Pose Read(Entity2D item) =>
            new(item.Position, item.Camera?.Zoom ?? 1, item.Camera?.FollowOffset ?? default);

        public void Restore(Entity2D item)
        {
            item.Position = Position;
            if (item.Camera is not { } camera) return;
            camera.Zoom = Zoom;
            camera.FollowOffset = Offset;
        }
    }
    private readonly Stack<Change> undo = new();
    private readonly Stack<Change> redo = new();

    public Entity2D? Selected => Scene.Entities.FirstOrDefault(entity => entity.Id == SelectedId);

    public EditorSession(string folder) : this(Engine2DWorkspace.Load(folder), null) { }

    private EditorSession(Engine2DWorkspace workspace, string? sceneId)
    {
        Workspace = workspace;
        CurrentSceneId = sceneId ?? workspace.Settings.StartupScene;
        Scene = Scene2D.Load(CurrentScenePath);
    }

    // Keep selection, undo and unsaved edits on the old document until the form accepts the switch.
    public EditorSession OpenScene(string sceneId) => new(Workspace, sceneId);

    public Vector2 GameSize => new(Workspace.Settings.Window.Width, Workspace.Settings.Window.Height);

    private Entity2D? Target(Entity2D item) => item.Camera?.FollowEntityId is { Length: > 0 } id
        ? Scene.Entities.FirstOrDefault(e => e.Id == id) : null;

    public Vector2 Center(Entity2D item) =>
        Target(item) is { } target ? target.Position + item.Camera!.FollowOffset : item.Position;

    internal void SetCenter(Entity2D item, Vector2 point)
    {
        if (Target(item) is { } target) item.Camera!.FollowOffset = point - target.Position;
        item.Position = point;
    }

    public void FinishMove(Vector2 start)
    {
        if (Selected is { } e) FinishEdit(e, Pose.Read(e) with { Position = start });
    }

    internal void FinishEdit(Entity2D e, Pose start)
    {
        var end = Pose.Read(e);
        if (start == end) return;
        undo.Push(new(e.Id, start, end));
        redo.Clear();
        Dirty = true;
    }

    internal void SetCameraView(Entity2D item, SceneView next)
    {
        if (item.Camera is null || !Scene.Entities.Contains(item) ||
            !float.IsFinite(next.Zoom) || next.Zoom <= 0 ||
            !float.IsFinite(next.Center.X) || !float.IsFinite(next.Center.Y))
            throw new ArgumentException("Choose a valid scene camera and a positive zoom.");
        var start = Pose.Read(item);
        if (Center(item) != next.Center) SetCenter(item, next.Center);
        item.Camera.Zoom = next.Zoom;
        FinishEdit(item, start);
    }

    public void Move(Vector2 point)
    {
        if (Selected is not { } item || Center(item) == point) return;
        var start = Pose.Read(item);
        SetCenter(item, point);
        FinishEdit(item, start);
    }

    public void Edit(string name, Vector2 pos, Vector2 size, float radius, float? zoom = null)
    {
        if (Selected is not { } e) return;

        if (string.IsNullOrWhiteSpace(name) || size.X <= 0 || size.Y <= 0 || radius <= 0)
            throw new ArgumentException("Check name and size");

        if (zoom.HasValue && (!float.IsFinite(zoom.Value) || zoom.Value <= 0))
            throw new ArgumentException("Camera zoom must be positive.");
        var start = Pose.Read(e);
        e.Name = name.Trim();
        e.Size = size;

        if (e.CircleCollider != null)
            e.CircleCollider.Radius = radius;

        if (e.BoxCollider != null)
            e.BoxCollider.Size = size;

        if (Center(e) != pos) SetCenter(e, pos);
        if (e.Camera is not null && zoom.HasValue) e.Camera.Zoom = zoom.Value;
        FinishEdit(e, start);
        Dirty = true;
    }

    public void Save()
    {
        Scene.Save(CurrentScenePath);
        Dirty = false;
    }

    public void Add(bool copy)
    {
        Entity2D item;
        if (copy)
        {
            if (Selected is not { } source) return;
            item = source.DeepClone();
            item.Id = Guid.NewGuid().ToString("N");
            item.Name += " Copy";
            item.Position += new Vector2(24, 24);
            item.Script = null;
        }
        else
        {
            item = new Entity2D { Sprite = new(), Position = Scene.Size / 2 };
        }

        Scene.Entities.Add(item);
        SelectedId = item.Id;
        Dirty = true;
    }

    public void Delete()
    {
        if (Selected is not { } e) return;
        if (Scene.ActiveCameraEntityId == e.Id)
            throw new InvalidOperationException($"Cannot delete the active camera '{e.Name}'.");
        var follower = Scene.Entities.FirstOrDefault(item => item.Camera?.FollowEntityId == e.Id);
        if (follower != null)
            throw new InvalidOperationException($"Cannot delete '{e.Name}' while camera '{follower.Name}' follows it.");

        Scene.Entities.Remove(e);
        SelectedId = null;
        undo.Clear();
        redo.Clear();
        Dirty = true;
    }

    public void History(bool forward)
    {
        var source = forward ? redo : undo;
        if (!source.TryPop(out var edit)) return;
        var item = Scene.Entities.FirstOrDefault(entity => entity.Id == edit.Id);
        if (item is null) return;
        (forward ? edit.To : edit.From).Restore(item);
        SelectedId = item.Id;
        (forward ? undo : redo).Push(edit);
        Dirty = true;
    }
}
