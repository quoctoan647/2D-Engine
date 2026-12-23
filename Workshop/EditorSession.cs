using Engine2D.Core;
using Engine2D.Graphics;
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
    internal readonly record struct Pose(Entity2D? Parent, Vector2 Position, float Angle, float Scale,
        string Name, Vector2 Size, Vector2? BoxSize, float Radius, float Zoom, Vector2 Offset)
    {
        public static Pose Read(Entity2D item) =>
            new(item.Parent, item.LocalPosition, item.LocalRotationRadians, item.LocalScale,
                item.Name, item.Size, item.BoxCollider?.Size, item.CircleCollider?.Radius ?? 0,
                item.Camera?.Zoom ?? 1, item.Camera?.FollowOffset ?? default);

        public void Restore(Entity2D item)
        {
            item.LocalPosition = Position;
            item.LocalRotationRadians = Angle;
            item.LocalScale = Scale;
            item.Name = Name;
            item.Size = Size;
            if (item.BoxCollider is { } box) box.Size = BoxSize;
            if (item.CircleCollider is { } circle) circle.Radius = Radius;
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
        if (Selected is { } e)
            FinishEdit(e, Pose.Read(e) with { Position = e.Parent?.InverseTransformPoint(start) ?? start });
    }

    public void Reparent(Entity2D? parent)
    {
        if (Selected is not { } item) return;
        var start = Pose.Read(item);
        Scene.Reparent(item, parent);
        FinishEdit(item, start);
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

    public void Edit(string name, Vector2 pos, Vector2 size, float radius, float? zoom = null,
        float? angle = null, float? scale = null, bool local = false)
    {
        if (Selected is not { } e) return;

        if (string.IsNullOrWhiteSpace(name) || size.X <= 0 || size.Y <= 0 || radius <= 0)
            throw new ArgumentException("Check name and size");

        if (zoom.HasValue && (!float.IsFinite(zoom.Value) || zoom.Value <= 0))
            throw new ArgumentException("Camera zoom must be positive.");
        if (scale is float s && (!float.IsFinite(s) || s <= 0))
            throw new ArgumentException("Scale must be positive.");
        var start = Pose.Read(e);
        e.Name = name.Trim();
        if (e.Size != size && e.BoxCollider is { } box) box.Size = size;
        e.Size = size;

        if (e.CircleCollider != null)
            e.CircleCollider.Radius = radius;

        if (local && e.Parent is { } parent) pos = parent.TransformPoint(pos);
        if (Center(e) != pos) SetCenter(e, pos);
        if (angle.HasValue)
        {
            if (local) e.LocalRotationRadians = angle.Value;
            else e.RotationRadians = angle.Value;
        }
        if (scale.HasValue) e.LocalScale = local ? scale.Value : scale.Value / (e.Parent?.WorldScale ?? 1);
        if (e.Camera is not null && zoom.HasValue) e.Camera.Zoom = zoom.Value;
        if (Scene.Validate().FirstOrDefault() is { } error)
        {
            start.Restore(e);
            throw new ArgumentException(error);
        }
        FinishEdit(e, start);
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
        redo.Clear();
        SelectedId = item.Id;
        Dirty = true;
    }

    public void Delete()
    {
        if (Selected is not { } e) return;
        if (Scene.ActiveCameraEntityId == e.Id)
            throw new InvalidOperationException($"Cannot delete the active camera '{e.Name}'.");
        if (Scene.Entities.Any(item => item.Parent == e))
            throw new InvalidOperationException($"Move the children of '{e.Name}' before deleting it.");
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
        if (!source.TryPeek(out var edit)) return;
        var item = Scene.Entities.FirstOrDefault(entity => entity.Id == edit.Id);
        if (item is null) return;
        var pose = forward ? edit.To : edit.From;
        Scene.Reparent(item, pose.Parent);
        pose.Restore(item);
        source.Pop();
        SelectedId = item.Id;
        (forward ? undo : redo).Push(edit);
        Dirty = true;
    }

    public TextureData ImportPng(string file)
    {
        if (Selected?.Sprite is not { } sprite)
            throw new InvalidOperationException("Select an entity with a sprite.");
        if (!string.Equals(Path.GetExtension(file), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Choose a PNG file.");

        // Decode and copy the same open file. An invalid image must leave the scene untouched.
        using var source = File.OpenRead(file);
        TextureData texture;
        try { texture = PngTextureLoader.Load(source); }
        catch (ArgumentException error)
        {
            throw new InvalidDataException($"Cannot decode '{Path.GetFileName(file)}' as PNG.", error);
        }
        source.Position = 0;

        string dest = Path.Combine(Workspace.AssetRootPath, Guid.NewGuid().ToString("N") + ".png");
        Directory.CreateDirectory(Workspace.AssetRootPath);
        using (var output = new FileStream(dest, FileMode.CreateNew, FileAccess.Write))
        {
            try { source.CopyTo(output); }
            catch
            {
                output.Dispose();
                File.Delete(dest);
                throw;
            }
        }

        sprite.AssetPath = Path.GetRelativePath(Workspace.RootDirectory, dest).Replace('\\', '/');

        Dirty = true;
        return texture;
    }
}
