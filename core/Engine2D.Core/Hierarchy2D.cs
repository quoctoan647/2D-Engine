using System.Numerics;
using System.Text.Json.Serialization;

namespace Engine2D.Core;

public sealed partial class Entity2D
{
    [JsonInclude, JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentId { get; private set; }
    [JsonIgnore] public Entity2D? Parent { get; private set; }

    // Root entities retain the original JSON coordinates. Scripts read world coordinates.
    [JsonPropertyName("position")] public Vector2 LocalPosition { get; set; }
    [JsonPropertyName("rotationRadians")] public float LocalRotationRadians { get; set; }
    public float LocalScale { get; set; } = 1;

    [JsonIgnore]
    public Vector2 Position
    {
        get => Parent?.TransformPoint(LocalPosition) ?? LocalPosition;
        set => LocalPosition = Parent?.InverseTransformPoint(value) ?? value;
    }

    [JsonIgnore]
    public float RotationRadians
    {
        get => (Parent?.RotationRadians ?? 0) + LocalRotationRadians;
        set => LocalRotationRadians = value - (Parent?.RotationRadians ?? 0);
    }

    [JsonIgnore] public float WorldScale => (Parent?.WorldScale ?? 1) * LocalScale;
    [JsonIgnore] public Vector2 WorldSize => Size * WorldScale;
    internal int Depth => Parent is null ? 0 : Parent.Depth + 1;
    internal Vector2 BoxSize => (BoxCollider?.Size ?? Size) * WorldScale;
    internal float CircleRadius => (CircleCollider?.Radius ?? 0) * WorldScale;
    internal Vector2 ColliderOffset => (BoxCollider?.Offset ?? CircleCollider?.Offset ?? default) * WorldScale;

    public Vector2 TransformPoint(Vector2 local) =>
        Position + Vector2.Transform(local * WorldScale, Matrix3x2.CreateRotation(RotationRadians));

    public Vector2 InverseTransformPoint(Vector2 world) =>
        Vector2.Transform(world - Position, Matrix3x2.CreateRotation(-RotationRadians)) / WorldScale;

    internal void Attach(Entity2D? parent)
    {
        Parent = parent;
        ParentId = parent?.Id;
    }
}

public sealed partial class Scene2D
{
    // Validate the complete ID graph before connecting any references, including forward references.
    private string? HierarchyError()
    {
        var index = new Dictionary<string, Entity2D>(StringComparer.Ordinal);
        foreach (var item in Entities)
            if (item is not null && !string.IsNullOrWhiteSpace(item.Id) && !index.TryAdd(item.Id, item))
                return $"Duplicate entity ID '{item.Id}' in hierarchy.";

        foreach (var item in index.Values)
        {
            if (item.Camera?.FollowEntityId == item.Id)
                return $"{item.Name}: a camera cannot follow itself.";
            var current = item;
            int depth = 0;
            while (current.ParentId is { } id)
            {
                if (!index.TryGetValue(id, out current))
                    return $"{item.Name}: parent '{id}' does not exist.";
                if (current == item || ++depth > index.Count) return $"{item.Name}: hierarchy cycle.";
                if (depth > 128) return $"{item.Name}: hierarchy exceeds 128 levels.";
                if (current.Camera?.FollowEntityId == item.Id)
                    return $"{current.Name}: a camera cannot follow its own descendant.";
            }
        }
        // A camera may depend on another camera through a mix of follow and parent links.
        // Remove independent nodes first so long follow chains cannot overflow the stack.
        if (index.Values.Any(e => e.Camera?.FollowEntityId is { Length: > 0 }))
        {
            var remaining = new Dictionary<Entity2D, int>();
            var dependents = new Dictionary<Entity2D, List<Entity2D>>();
            var ready = new Queue<Entity2D>();
            foreach (var item in index.Values)
            {
                int count = 0;
                foreach (var id in new[] { item.ParentId, item.Camera?.FollowEntityId })
                {
                    if (string.IsNullOrEmpty(id) || !index.TryGetValue(id, out var target)) continue;
                    if (!dependents.TryGetValue(target, out var list)) dependents[target] = list = [];
                    list.Add(item);
                    count++;
                }
                remaining[item] = count;
                if (count == 0) ready.Enqueue(item);
            }
            while (ready.TryDequeue(out var next))
                if (dependents.TryGetValue(next, out var children))
                    foreach (var child in children)
                        if (--remaining[child] == 0) ready.Enqueue(child);
            if (remaining.Values.Any(n => n > 0)) return "Camera follow cycle. Choose another target.";
        }
        foreach (var item in index.Values)
            item.Attach(item.ParentId is { } id ? index[id] : null);
        return null;
    }

    /// <summary>Rename within an authored scene. Runtime sessions index entities by their original IDs.</summary>
    public void RenameEntity(Entity2D item, string newId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newId);
        if (newId.Trim() != newId || newId.Any(char.IsControl))
            throw new ArgumentException("Use an ID without control characters or surrounding whitespace.");
        if (!Entities.Contains(item)) throw new ArgumentException("Select an entity in this scene.");
        string oldId = item.Id;
        if (oldId == newId) return;
        if (Entities.Any(other => other.Id == newId))
            throw new ArgumentException($"ID '{newId}' is already in use.");
        if (HierarchyError() is { } error) throw new InvalidOperationException(error);

        item.Id = newId;
        if (ActiveCameraEntityId == oldId) ActiveCameraEntityId = newId;
        foreach (var other in Entities)
        {
            if (other.Parent == item) other.Attach(item);
            if (other.Camera?.FollowEntityId == oldId) other.Camera.FollowEntityId = newId;
        }
    }

    public void Reparent(Entity2D child, Entity2D? parent)
    {
        if (!Entities.Contains(child) || (parent != null && !Entities.Contains(parent)))
            throw new InvalidOperationException("Both entities must belong to this scene.");
        if (child.Parent == parent) return;

        var position = parent?.InverseTransformPoint(child.Position) ?? child.Position;
        float angle = child.RotationRadians - (parent?.RotationRadians ?? 0);
        float scale = child.WorldScale / (parent?.WorldScale ?? 1);
        if (!SceneMath.IsFinite(position) || !float.IsFinite(angle) || !float.IsFinite(scale) || scale <= 0)
            throw new InvalidOperationException("The new parent cannot represent this transform.");
        var previous = child.Parent;
        child.Attach(parent);
        if (HierarchyError() is { } error)
        {
            child.Attach(previous);
            throw new InvalidOperationException(error);
        }
        child.LocalPosition = position;
        child.LocalRotationRadians = angle;
        child.LocalScale = scale;
    }
}
