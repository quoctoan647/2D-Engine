using System.Numerics;
using Engine2D.Core;

namespace Workshop;

internal enum SceneTool { Select, Move, Rotate, Resize }

internal enum DragHandle { None, Body, X, Y, Ring, NW, N, NE, E, SE, S, SW, W }

/// <summary>World-space gizmo geometry. The scale argument is viewport pixels per world unit.</summary>
internal static class Gizmo
{
    public const float GridStep = 16;
    public const float MinimumSize = 1;
    public const float HandlePixels = 9;
    public const float ArrowPixels = 42;
    public const float RingPixels = 22;

    public static readonly IReadOnlyList<DragHandle> ResizeHandles =
        [DragHandle.NW, DragHandle.N, DragHandle.NE, DragHandle.E,
         DragHandle.SE, DragHandle.S, DragHandle.SW, DragHandle.W];

    public static float RingRadius(Entity2D item, float scale) =>
        item.WorldSize.Length() / 2 + RingPixels / SafeScale(scale);

    public static Vector2 HandlePoint(Entity2D item, DragHandle handle, float scale)
    {
        float arrow = ArrowPixels / SafeScale(scale);
        return item.Position + (handle switch
        {
            DragHandle.X => new Vector2(arrow, 0),
            DragHandle.Y => new Vector2(0, arrow),
            DragHandle.Ring => new Vector2(0, -RingRadius(item, scale)),
            _ => Rotate(Direction(handle) * item.WorldSize / 2, item.RotationRadians)
        });
    }

    /// <summary>Tests gizmo handles only. Sprite bodies remain owned by Preview.Pick.</summary>
    public static DragHandle Hit(Entity2D item, SceneTool tool, Vector2 world, float scale)
    {
        if (scale <= 0 || !float.IsFinite(scale) || !float.IsFinite(world.X) || !float.IsFinite(world.Y))
            return DragHandle.None;
        float tolerance = HandlePixels / SafeScale(scale);
        if (tool == SceneTool.Move)
        {
            var delta = (world - item.Position) * scale;
            if (delta.LengthSquared() <= HandlePixels * HandlePixels) return DragHandle.Body;
            if (delta.X > HandlePixels && delta.X <= ArrowPixels + 4 && Math.Abs(delta.Y) <= 5) return DragHandle.X;
            if (delta.Y > HandlePixels && delta.Y <= ArrowPixels + 4 && Math.Abs(delta.X) <= 5) return DragHandle.Y;
            return DragHandle.None;
        }
        if (tool == SceneTool.Rotate)
        {
            float radius = Vector2.Distance(world, item.Position);
            return MathF.Abs(radius - RingRadius(item, scale)) <= tolerance ? DragHandle.Ring : DragHandle.None;
        }
        if (tool == SceneTool.Resize)
        {
            var nearest = DragHandle.None;
            float limit = tolerance * tolerance;
            foreach (var handle in ResizeHandles)
            {
                float distance = Vector2.DistanceSquared(world, HandlePoint(item, handle, scale));
                if (distance > limit) continue;
                nearest = handle;
                limit = distance;
            }
            return nearest;
        }
        return DragHandle.None;
    }

    public static Vector2 Direction(DragHandle handle) => handle switch
    {
        DragHandle.X => Vector2.UnitX,
        DragHandle.N => -Vector2.UnitY,
        DragHandle.Y or DragHandle.S => Vector2.UnitY,
        DragHandle.W => -Vector2.UnitX,
        DragHandle.E => Vector2.UnitX,
        DragHandle.NW => new(-1, -1),
        DragHandle.NE => new(1, -1),
        DragHandle.SE => Vector2.One,
        DragHandle.SW => new(-1, 1),
        _ => Vector2.Zero
    };

    private static float SafeScale(float scale) => float.IsFinite(scale) && scale > 0 ? scale : 1;
    private static Vector2 Rotate(Vector2 point, float angle) =>
        Vector2.Transform(point, Matrix3x2.CreateRotation(angle));
}
