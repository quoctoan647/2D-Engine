using Engine2D.Core;
using Engine2D.Runtime;
using System.Numerics;

namespace Workshop;

// TV1 owns the shared scene. Add edit tracking and save here.
public sealed class EditorSession
{
    public Engine2DWorkspace Workspace { get; }
    public Scene2D Scene { get; }
    public string? SelectedId { get; set; }
    public bool Dirty { get; private set; }
    public bool CanUndo
    {
        get { return undo.Count > 0; }
    }
    public bool CanRedo
    {
        get { return redo.Count > 0; }
    }
    private record Change(string Id, Vector2 From, Vector2 To);
    private readonly Stack<Change> undo = new();
    private readonly Stack<Change> redo = new();

    public Entity2D? Selected => Scene.Entities.FirstOrDefault(entity => entity.Id == SelectedId);

    public EditorSession(string folder)
    {
        Workspace = Engine2DWorkspace.Load(folder);
        Scene = Scene2D.Load(Workspace.StartupScenePath);
    }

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
        Scene.Save(Workspace.StartupScenePath);
        Dirty = false;
    }

    public void Add(bool copy)
    {
        if (copy && Selected == null) return;
        Entity2D item = copy ?
            Scene.DeepClone().Entities.Single(e => e.Id == SelectedId) : new Entity2D
            {
                Sprite = new(),
                Position = Scene.Size / 2
            };

        item.Id = Guid.NewGuid().ToString("N");

        if (copy)
        {
            item.Name += " Copy";
            item.Position += new Vector2(24, 24);
            item.Script = null;
        }

        Scene.Entities.Add(item);
        SelectedId = item.Id;
        Dirty = true;
    }

    public void Delete()
    {
        if (Selected == null) return;

        Entity2D e = Selected;

        if (Scene.ActiveCameraEntityId == e.Id)
            throw new InvalidOperationException("Camera needs this item");

        foreach (Entity2D item in Scene.Entities)
        {
            if (item.Camera?.FollowEntityId == e.Id)
                throw new InvalidOperationException("Camera needs this item");
        }

        Scene.Entities.Remove(e);
        SelectedId = null;
        undo.Clear();
        redo.Clear();
        Dirty = true;
    }

    public void History(bool forward)
    {
        Stack<Change> source;

        if (forward)
            source = redo;
        else
            source = undo;

        if (source.Count == 0) return;

        Change edit = source.Pop();

        foreach (Entity2D item in Scene.Entities)
        {
            if (item.Id == edit.Id)
            {
                if (forward)
                    item.Position = edit.To;
                else
                    item.Position = edit.From;

                SelectedId = item.Id;

                if (forward)
                    undo.Push(edit);
                else
                    redo.Push(edit);

                Dirty = true;
                break;

            }
        }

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
