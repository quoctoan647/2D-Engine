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
    private record Change(string Id, Vector2 From, Vector2 To);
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

    public void FinishMove(Vector2 start)
    {
        if (Selected is not { } e || e.Position == start) return;
        undo.Push(new(e.Id, start, e.Position));
        redo.Clear();
        Dirty = true;
    }

    public void Move(Vector2 point)
    {
        if (Selected is not { } item || item.Position == point) return;
        var start = item.Position;
        item.Position = point;
        FinishMove(start);
    }

    public void Edit(string name, Vector2 pos, Vector2 size, float radius)
    {
        if (Selected is not { } e) return;

        if (string.IsNullOrWhiteSpace(name) || size.X <= 0 || size.Y <= 0 || radius <= 0)
            throw new ArgumentException("Check name and size");

        e.Name = name.Trim();
        e.Size = size;

        if (e.CircleCollider != null)
            e.CircleCollider.Radius = radius;

        if (e.BoxCollider != null)
            e.BoxCollider.Size = size;

        Move(pos);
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
        item.Position = forward ? edit.To : edit.From;
        SelectedId = item.Id;
        (forward ? undo : redo).Push(edit);
        Dirty = true;
    }

    public void ImportPng(string file)
    {
        if (Selected?.Sprite == null) return;
        var sprite = Selected.Sprite;

        if (!Path.GetExtension(file).Equals(".png", StringComparison.OrdinalIgnoreCase)) return;

        string dest = Path.Combine(Workspace.AssetRootPath, Guid.NewGuid().ToString("N") + ".png");
        Directory.CreateDirectory(Workspace.AssetRootPath);
        File.Copy(file, dest);

        sprite.AssetPath = Path.GetRelativePath(Workspace.RootDirectory, dest).Replace('\\', '/');

        Dirty = true;
    }

}
