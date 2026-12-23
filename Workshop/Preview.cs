using System.Numerics;
using Engine2D.Core;
using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

internal static class Preview
{
    public const float MinZoom = 0.25f;
    public const float MaxZoom = 4f;

    public static float ZoomStep(float zoom, bool zoomIn) =>
        Math.Clamp(zoom * (zoomIn ? 1.25f : 0.8f), MinZoom, MaxZoom);

    public static Engine2D.Graphics.Camera2D Fit(Scene2D scene, int width, int height, float zoom = 1)
    {
        float scale = MathF.Min(width / scene.Size.X, height / scene.Size.Y);
        return new(scene.Size / 2, scale * zoom);
    }

    public static Entity2D? Pick(Scene2D scene, Vector2 world) =>
        SceneSprites.InDrawOrder(scene).LastOrDefault(item =>
        {
            // Undo the sprite rotation before comparing with its local rectangle.
            var local = Vector2.Transform(world - item.Position, Matrix3x2.CreateRotation(-item.RotationRadians));
            return MathF.Abs(local.X) <= item.Size.X / 2 && MathF.Abs(local.Y) <= item.Size.Y / 2;
        });

    public static SpriteDraw[] Outline(Entity2D item, TextureHandle white, float scale)
    {
        float stroke = 2 / scale;
        var rotation = Matrix3x2.CreateRotation(item.RotationRadians);
        SpriteDraw Edge(Vector2 offset, Vector2 size) =>
            new(white, item.Position + Vector2.Transform(offset, rotation), size, item.RotationRadians,
                new(1, 0.84f, 0, 1), new(0, 0, 1, 1));
        var horizontal = new Vector2(item.Size.X + stroke, stroke);
        var vertical = new Vector2(stroke, item.Size.Y + stroke);
        var x = new Vector2(item.Size.X / 2, 0);
        var y = new Vector2(0, item.Size.Y / 2);
        return [Edge(-y, horizontal), Edge(y, horizontal), Edge(-x, vertical), Edge(x, vertical)];
    }
}
