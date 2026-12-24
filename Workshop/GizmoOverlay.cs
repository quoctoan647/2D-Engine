using System.Numerics;
using Engine2D.Core;
using Engine2D.Graphics;
using System.Windows.Forms;

namespace Workshop;

/// <summary>Editor-only GPU overlays for the active 2D transform tool.</summary>
internal static class GizmoOverlay
{
    private static readonly Vector4 Backing = new(0.035f, 0.055f, 0.08f, 1);
    private static readonly Vector4 White = new(0.95f, 0.98f, 1, 1);
    private static readonly Vector4 XAxis = new(0.98f, 0.32f, 0.29f, 1);
    private static readonly Vector4 YAxis = new(0.29f, 0.9f, 0.62f, 1);
    private static readonly Vector4 Accent = new(1, 0.78f, 0.22f, 1);
    private static readonly Vector4 Rotation = new(0.35f, 0.78f, 1, 1);

    /// <summary>Creates room-unit grid lines for a temporary Ctrl snap preview.</summary>
    public static IEnumerable<SpriteDraw> Grid(Engine2D.Graphics.Camera2D camera, Vector2 pixels, TextureHandle white)
    {
        if (!float.IsFinite(camera.Zoom) || camera.Zoom <= 0 ||
            !float.IsFinite(pixels.X) || !float.IsFinite(pixels.Y) ||
            pixels.X <= 0 || pixels.Y <= 0) yield break;

        float zoom = MathF.Max(camera.Zoom, 0.001f);
        Vector2 half = pixels / (2 * zoom);
        float left = camera.Position.X - half.X;
        float right = camera.Position.X + half.X;
        float top = camera.Position.Y - half.Y;
        float bottom = camera.Position.Y + half.Y;
        float step = Gizmo.GridStep;
        // At sub-pixel spacing draw major lines only. Snapping always uses the same step.
        if (step * zoom < 1) step *= MathF.Ceiling(1 / (step * zoom));
        float thickness = 1.15f / zoom;
        float startX = MathF.Ceiling(left / step) * step;
        float startY = MathF.Ceiling(top / step) * step;

        for (int i = 0; i <= pixels.X / (zoom * step) + 1; i++)
        {
            float x = startX + i * step;
            if (x > right) break;
            bool axis = MathF.Abs(x) < step / 100;
            yield return SpriteDraw.Rectangle(white, new(x, camera.Position.Y),
                new(thickness * (axis ? 1.8f : 1), pixels.Y / zoom + step),
                axis ? new Vector4(XAxis.X, XAxis.Y, XAxis.Z, 0.42f) : new(0.28f, 0.57f, 0.76f, 0.2f));
        }

        for (int i = 0; i <= pixels.Y / (zoom * step) + 1; i++)
        {
            float y = startY + i * step;
            if (y > bottom) break;
            bool axis = MathF.Abs(y) < step / 100;
            yield return SpriteDraw.Rectangle(white, new(camera.Position.X, y),
                new(pixels.X / zoom + step, thickness * (axis ? 1.8f : 1)),
                axis ? new Vector4(YAxis.X, YAxis.Y, YAxis.Z, 0.42f) : new(0.28f, 0.57f, 0.76f, 0.2f));
        }
    }

    /// <summary>Builds overlays in painter order after scene sprites and selection outlines.</summary>
    public static IEnumerable<SpriteDraw> Draw(
        Entity2D item, SceneTool tool, DragHandle active, TextureHandle white, float scale)
    {
        if (!float.IsFinite(scale) || scale <= 0) yield break;
        if (tool == SceneTool.Move)
        {
            foreach (SpriteDraw draw in Axis(item, DragHandle.X, XAxis, active, white, scale))
                yield return draw;
            foreach (SpriteDraw draw in Axis(item, DragHandle.Y, YAxis, active, white, scale))
                yield return draw;
            yield return CenterHandle(item.Position, white, scale, active == DragHandle.Body);
        }
        else if (tool == SceneTool.Rotate)
        {
            float radius = Gizmo.RingRadius(item, scale);
            int steps = Math.Clamp((int)(radius * scale), 64, 256);
            // Draw the complete backing before the inner stroke to keep the ring continuous.
            for (int pass = 0; pass < 2; pass++)
            {
                float halfStep = MathF.PI / steps;
                float width = (active == DragHandle.Ring ? 3 : 2) + (pass == 0 ? 2 : 0);
                var size = new Vector2(2 * radius * MathF.Sin(halfStep) + 1 / scale, width / scale);
                for (int i = 0; i < steps; i++)
                {
                    float angle = (2 * i + 1) * halfStep;
                    var center = item.Position + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * (radius * MathF.Cos(halfStep));
                    yield return new SpriteDraw(white, center, size, angle + MathF.PI / 2,
                        pass == 0 ? Backing : Rotation, new(0, 0, 1, 1));
                }
            }
            var direction = new Vector2(MathF.Cos(item.RotationRadians), MathF.Sin(item.RotationRadians));
            var marker = item.Position + radius * direction;
            foreach (var draw in Stroke(white, marker - direction * (8 / scale),
                marker + direction * (5 / scale), Accent, scale, true))
                yield return draw;
        }
        else if (tool == SceneTool.Resize)
        {
            foreach (DragHandle handle in Gizmo.ResizeHandles)
            {
                Vector2 point = Gizmo.HandlePoint(item, handle, scale);
                Vector4 color = handle == active ? Accent : White;
                float size = (handle == active ? 10 : 8) / scale;
                yield return SpriteDraw.Rectangle(white, point, new Vector2(size + 3 / scale), Backing);
                yield return SpriteDraw.Rectangle(white, point, new Vector2(size), color);
            }
        }
    }

    public static Cursor CursorFor(Entity2D item, DragHandle handle)
    {
        if (handle == DragHandle.Body) return Cursors.SizeAll;
        if (handle == DragHandle.Ring) return Cursors.Cross;
        if (handle == DragHandle.None) return Cursors.Default;
        if (handle == DragHandle.X) return Cursors.SizeWE;
        if (handle == DragHandle.Y) return Cursors.SizeNS;

        Vector2 local = Gizmo.Direction(handle);
        Vector2 world = Vector2.TransformNormal(local, Matrix3x2.CreateRotation(item.RotationRadians));
        float degrees = (MathF.Atan2(world.Y, world.X) * 180 / MathF.PI + 360) % 180;
        if (degrees < 22.5f || degrees >= 157.5f) return Cursors.SizeWE;
        if (degrees < 67.5f) return Cursors.SizeNWSE;
        if (degrees < 112.5f) return Cursors.SizeNS;
        return Cursors.SizeNESW;
    }

    private static IEnumerable<SpriteDraw> Axis(Entity2D item, DragHandle handle, Vector4 tint,
        DragHandle active, TextureHandle white, float scale)
    {
        Vector2 end = Gizmo.HandlePoint(item, handle, scale);
        Vector2 vector = end - item.Position;
        if (vector.LengthSquared() < 0.0001f) yield break;
        Vector2 direction = Vector2.Normalize(vector);
        bool selected = active == handle;
        Vector4 color = selected ? Accent : tint;
        float head = (selected ? 11 : 9) / scale;
        Vector2 tip = end;
        Vector2 from = item.Position + direction * 5 / scale;
        foreach (SpriteDraw draw in Stroke(white, from, tip,
                     color, scale, selected))
            yield return draw;
        foreach (float angle in new[] { 2.55f, -2.55f })
        {
            Vector2 wing = Rotate(direction, angle) * head;
            foreach (SpriteDraw draw in Stroke(white, tip + wing, tip, color, scale, selected))
                yield return draw;
        }
    }

    private static SpriteDraw CenterHandle(Vector2 center, TextureHandle white, float scale, bool active)
    {
        float size = (active ? 9 : 7) / scale;
        return SpriteDraw.Rectangle(white, center, new(size), active ? Accent : White)
            with { Rotation = MathF.PI / 4 };
    }

    private static IEnumerable<SpriteDraw> Stroke(TextureHandle white, Vector2 from, Vector2 to,
        Vector4 color, float scale, bool active)
    {
        Vector2 delta = to - from;
        float length = delta.Length();
        if (!float.IsFinite(length) || length <= 0.001f) yield break;
        float angle = MathF.Atan2(delta.Y, delta.X);
        float width = (active ? 3.5f : 2.5f) / scale;
        Vector2 midpoint = (from + to) * 0.5f;
        Vector2 size = new(length, width);
        yield return new SpriteDraw(white, midpoint, size + new Vector2(1, 2) / scale, angle, Backing, new(0, 0, 1, 1));
        yield return new SpriteDraw(white, midpoint, size, angle, color, new(0, 0, 1, 1));
    }

    private static Vector2 Rotate(Vector2 vector, float radians)
    {
        float cosine = MathF.Cos(radians), sine = MathF.Sin(radians);
        return new(vector.X * cosine - vector.Y * sine, vector.X * sine + vector.Y * cosine);
    }
}
