using Engine2D.Core;
using Engine2D.Graphics;
using Engine2D.Runtime;
using System.Numerics;
using System.Text.Json;

namespace Workshop;

public sealed partial class EditorSession
{
    public Engine2DWorkspace Workspace { get; private set; }

    internal void UpdateSettings(Engine2DWorkspace updated)
    {
        if (!string.Equals(updated.GetScenePath(CurrentSceneId), CurrentScenePath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Reload the scene catalog after relocating the open scene.");
        Workspace = updated;
    }
    public string CurrentSceneId { get; }
    public string CurrentScenePath => Workspace.GetScenePath(CurrentSceneId);
    public Scene2D Scene { get; }
    public string? SelectedId { get; set; }
    public bool Dirty { get; private set; }
    public bool CanUndo => undo.Count > 0;
    public bool CanRedo => redo.Count > 0;
    private abstract record Change;
    private sealed record EntityChange(string Id, Pose From, Pose To, string? PreviousCamera, string? NextCamera) : Change;
    private sealed record RoomChange(RoomSettings From, RoomSettings To) : Change;
    private sealed record InsertChange(Entity2D Item, string? PreviousId) : Change;
    private sealed record ScriptChange(string? OwnerId, ScriptComponent? From, ScriptComponent? To) : Change;
    internal readonly record struct Pose(Entity2D? Parent, Vector2 Position, float Angle, float Scale,
        string Name, Vector2 Size, ComponentState Components)
    {
        public static Pose Read(Entity2D item) =>
            new(item.Parent, item.LocalPosition, item.LocalRotationRadians, item.LocalScale,
                item.Name, item.Size, ComponentState.Read(item));

        public void Restore(Entity2D item)
        {
            item.LocalPosition = Position;
            item.LocalRotationRadians = Angle;
            item.LocalScale = Scale;
            item.Name = Name;
            item.Size = Size;
            if (Components != ComponentState.Read(item)) Components.Restore(item);
        }
    }
    private readonly Stack<Change> undo = new();
    private readonly Stack<Change> redo = new();

    public Entity2D? Selected => Scene.Entities.FirstOrDefault(entity => entity.Id == SelectedId);
    internal ScriptComponent? SelectedScript => SelectedId is null ? Scene.Script : Selected?.Script;

    internal void SetScript(ScriptEntry? entry)
    {
        if (SelectedId != null && Selected is null)
            throw new InvalidOperationException("Select a scene or an existing entity.");
        if (entry != null && entry.IsScene != (SelectedId is null))
            throw new InvalidOperationException("The script does not match the selected target.");
        var previous = SelectedScript;
        if (previous?.TypeId == entry?.TypeId) return;
        var next = entry is null ? null : new ScriptComponent { TypeId = entry.TypeId };
        ChangeScript(previous, next);
    }

    internal void SetScriptProperties(Dictionary<string, JsonElement> properties)
    {
        var previous = SelectedScript ?? throw new InvalidOperationException("Attach a script first.");
        var next = new ScriptComponent
        {
            TypeId = previous.TypeId,
            Properties = properties.ToDictionary(p => p.Key, p => p.Value.Clone(), StringComparer.Ordinal)
        };
        ChangeScript(previous, next);
    }

    private void ChangeScript(ScriptComponent? previous, ScriptComponent? next)
    {
        undo.Push(new ScriptChange(SelectedId, previous, next));
        RestoreScript(SelectedId, next);
        redo.Clear();
        Dirty = true;
    }

    private void RestoreScript(string? ownerId, ScriptComponent? script)
    {
        SelectedId = ownerId;
        if (ownerId is null) Scene.Script = script;
        else Selected!.Script = script;
    }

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
        => FinishEdit(e, start, Scene.ActiveCameraEntityId);

    private void FinishEdit(Entity2D e, Pose start, string? previousCamera)
    {
        var end = Pose.Read(e);
        if (start == end && previousCamera == Scene.ActiveCameraEntityId) return;
        undo.Push(new EntityChange(e.Id, start, end, previousCamera, Scene.ActiveCameraEntityId));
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
        var parts = ComponentState.Read(e);
        if (parts.Shape is { Radius: not null } circle)
            parts = parts with { Shape = circle with { Radius = radius } };
        if (parts.Camera is { } lens && zoom.HasValue)
            parts = parts with { Camera = lens with { Zoom = zoom.Value } };
        Apply(name, pos, size, angle, scale, local, parts, Scene.ActiveCameraEntityId);
    }

    internal void Apply(string name, Vector2 position, Vector2 size, float? angle, float? scale,
        bool local, ComponentState parts, string? activeCamera)
    {
        if (Selected is not { } item) return;
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var start = Pose.Read(item);
        string? previous = Scene.ActiveCameraEntityId;
        // Validate the whole draft before changing the selected object or its history.
        var candidate = Scene.DeepClone();
        var draft = candidate.Entities.Single(e => e.Id == item.Id);
        parts.Restore(draft);
        draft.Name = name.Trim();
        draft.Size = size;
        if (angle.HasValue)
        {
            if (local) draft.LocalRotationRadians = angle.Value;
            else draft.RotationRadians = angle.Value;
        }
        if (scale.HasValue)
            draft.LocalScale = local ? scale.Value : scale.Value / (draft.Parent?.WorldScale ?? 1);
        if (local && draft.Parent is { } parent)
            position = position == parent.InverseTransformPoint(Center(item)) ? Center(item) : parent.TransformPoint(position);
        if (Target(draft) is { } target)
        {
            var lens = draft.Camera!;
            if (item.Camera is { } old && lens.FollowEntityId == old.FollowEntityId &&
                lens.FollowOffset == old.FollowOffset && position != Center(item))
                lens.FollowOffset = position - target.Position;
            draft.Position = target.Position + lens.FollowOffset;
        }
        else if (position != Center(item) || Target(item) != null) draft.Position = position;
        candidate.ActiveCameraEntityId = activeCamera;
        if (candidate.Validate().FirstOrDefault() is { } error) throw new ArgumentException(error);
        if (parts.Sprite is { Path.Length: > 0 } sprite && sprite.Path != item.Sprite?.AssetPath)
            PngTextureLoader.Load(Workspace.ResolveAssetPath(sprite.Path));

        Pose.Read(draft).Restore(item);
        Scene.ActiveCameraEntityId = activeCamera;
        FinishEdit(item, start, previous);
    }

    public void Save()
    {
        Scene.Save(CurrentScenePath);
        Dirty = false;
    }

    public void Add(bool copy, string? id = null)
    {
        id = id?.Trim();
        Entity2D item;
        if (copy)
        {
            if (Selected is not { } source) return;
            item = source.DeepClone();
            item.Id = Guid.NewGuid().ToString("N");
            item.Name += " Copy";
            item.Position += new Vector2(24, 24);
        }
        else
        {
            item = new Entity2D { Sprite = new(), Position = Scene.Size / 2 };
        }

        if (!string.IsNullOrEmpty(id)) item.Id = id;
        Insert(item);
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

    internal void Insert(Entity2D item)
    {
        if (string.IsNullOrWhiteSpace(item.Id) || item.Id.Any(char.IsControl))
            throw new ArgumentException("Enter a valid entity ID.");
        if (Scene.Entities.Any(e => e.Id == item.Id))
            throw new ArgumentException($"ID '{item.Id}' is already in use.");
        undo.Push(new InsertChange(item, SelectedId));
        Scene.Entities.Add(item);
        SelectedId = item.Id;
        redo.Clear();
        Dirty = true;
    }

    internal void SetGravity(Vector2 value) => ApplyRoom(RoomSettings.Read(Scene) with { Gravity = value });

    internal void ApplyRoom(RoomSettings next)
    {
        var before = RoomSettings.Read(Scene);
        if (next == before) return;
        next.Validate();
        undo.Push(new RoomChange(before, next));
        next.Apply(Scene);
        redo.Clear();
        Dirty = true;
    }

    public void History(bool forward)
    {
        var source = forward ? redo : undo;
        if (!source.TryPeek(out var change)) return;
        if (change is ScriptChange script)
            RestoreScript(script.OwnerId, forward ? script.To : script.From);
        else if (change is RenameChange rename)
            ApplyRename(rename, forward);
        else if (change is GroupsChange groups)
        {
            groups.Item.Groups = [.. (forward ? groups.To : groups.From)];
            SelectedId = groups.Item.Id;
        }
        else if (change is InsertChange insert)
        {
            if (forward) Scene.Entities.Add(insert.Item);
            else Scene.Entities.Remove(insert.Item);
            SelectedId = forward ? insert.Item.Id : insert.PreviousId;
        }
        else if (change is RoomChange room)
        {
            (forward ? room.To : room.From).Apply(Scene);
            SelectedId = null;
        }
        else if (change is EntityChange edit)
        {
            var item = Scene.Entities.Single(entity => entity.Id == edit.Id);
            var pose = forward ? edit.To : edit.From;
            Scene.Reparent(item, pose.Parent);
            pose.Restore(item);
            Scene.ActiveCameraEntityId = forward ? edit.NextCamera : edit.PreviousCamera;
            SelectedId = item.Id;
        }
        source.Pop();
        (forward ? undo : redo).Push(change);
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

        var start = Pose.Read(Selected);
        sprite.AssetPath = Path.GetRelativePath(Workspace.RootDirectory, dest).Replace('\\', '/');

        FinishEdit(Selected, start);
        return texture;
    }
}
