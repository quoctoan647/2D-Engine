using System.Numerics;
using Camera = Engine2D.Graphics.Camera2D;

namespace Engine2D.Runtime;

public static class CameraProjection
{
    // The game window defines the visible world rectangle even if the host has another size.
    public static float FitScale(Vector2 window, Vector2 viewport) =>
        MathF.Min(viewport.X / window.X, viewport.Y / window.Y);

    public static Camera Fit(Camera camera, Vector2 window, Vector2 viewport) =>
        camera with { Zoom = camera.Zoom * FitScale(window, viewport) };
}
