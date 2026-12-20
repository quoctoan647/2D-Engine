using Engine2D.Core;

namespace Workshop;

internal static class Preview
{
    public static Engine2D.Graphics.Camera2D Fit(Scene2D scene, int width, int height, float zoom = 1)
    {
        float scale = MathF.Min(width / scene.Size.X, height / scene.Size.Y);
        return new(scene.Size / 2, scale * zoom);
    }
}
