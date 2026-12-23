using System.Numerics;
using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

// Zoom is relative to fitting the whole reference rectangle in the panel.
internal readonly record struct SceneView(Vector2 Center, float Zoom)
{
    public static SceneView Fit(Vector2 size) => new(size / 2, 1);

    public Camera2D Project(Vector2 reference, Vector2 pixels) =>
        CameraProjection.Fit(new(Center, Zoom), reference, pixels);

    public SceneView Pan(Vector2 delta, float scale) => this with { Center = Center - delta / scale };

    public SceneView Align(Vector2 room, Vector2 window, Vector2 pixels) =>
        new(Center, Project(room, pixels).Zoom / CameraProjection.FitScale(window, pixels));

    public SceneView ZoomAt(float value, Vector2 offset, float scale)
    {
        // Keep the same room point under the cursor before and after zooming.
        return new(Center + offset / scale * (1 - Zoom / value), value);
    }

    public static SceneView Frame(Vector2 center, Vector2 size, Vector2 room, Vector2 pixels)
    {
        float scale = Fit(room).Project(room, pixels).Zoom;
        float fit = MathF.Min(pixels.X / size.X, pixels.Y / size.Y);
        return new(center, Math.Clamp(0.8f * fit / scale, Preview.MinZoom, Preview.MaxZoom));
    }
}
