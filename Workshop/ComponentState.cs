using Engine2D.Core;
using System.Numerics;

namespace Workshop;

// Immutable values keep history independent of the mutable runtime components.
// Scripts, parent references and entity IDs are outside the component editor.
internal sealed record ComponentState(bool Enabled, SpriteValues? Sprite, BodyValues? Body,
    ColliderValues? Shape, CameraValues? Camera)
{
    public static ComponentState Read(Entity2D item) => new(item.Enabled,
        item.Sprite is { } s ? new(s.AssetPath, s.Tint, s.Layer) : null,
        item.Rigidbody is { } b ? new(b.BodyType, b.LinearVelocity, b.GravityScale, b.LinearDamping, b.FixedRotation) : null,
        item.BoxCollider is { } box
            ? new(box.Size, null, box.Offset, box.IsTrigger, box.Density, box.Friction, box.Restitution)
            : item.CircleCollider is { } circle
                ? new(null, circle.Radius, circle.Offset, circle.IsTrigger, circle.Density, circle.Friction, circle.Restitution)
                : null,
        item.Camera is { } c ? new(c.Zoom, c.FollowEntityId, c.FollowOffset) : null);

    public void Restore(Entity2D item)
    {
        item.Enabled = Enabled;
        item.Sprite = Sprite is { } s ? new() { AssetPath = s.Path, Tint = s.Tint, Layer = s.Layer } : null;
        item.Rigidbody = Body is { } body ? new()
        {
            BodyType = body.Type, LinearVelocity = body.Velocity, GravityScale = body.Gravity,
            LinearDamping = body.Damping, FixedRotation = body.FixedRotation
        } : null;
        item.CircleCollider = Shape is { Radius: { } radius } circle ? new()
        {
            Radius = radius, Offset = circle.Offset, IsTrigger = circle.Trigger,
            Density = circle.Density, Friction = circle.Friction, Restitution = circle.Restitution
        } : null;
        item.BoxCollider = Shape is { Radius: null } box ? new()
        {
            Size = box.Size, Offset = box.Offset, IsTrigger = box.Trigger,
            Density = box.Density, Friction = box.Friction, Restitution = box.Restitution
        } : null;
        item.Camera = Camera is { } c ? new()
        {
            Zoom = c.Zoom, FollowEntityId = c.Target, FollowOffset = c.Offset
        } : null;
    }
}

internal sealed record SpriteValues(string Path, Vector4 Tint, int Layer);
internal sealed record BodyValues(BodyType2D Type, Vector2 Velocity, float Gravity, float Damping, bool FixedRotation);
internal sealed record ColliderValues(Vector2? Size, float? Radius, Vector2 Offset, bool Trigger,
    float Density, float Friction, float Restitution);
internal sealed record CameraValues(float Zoom, string? Target, Vector2 Offset);
