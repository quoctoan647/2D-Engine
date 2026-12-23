using System.Numerics;
using Engine2D.Core;
using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

internal static class CameraGuides
{
    // Keep the handle above the camera center so a centered player remains pickable.
    private static readonly Vector2 IconOffset = new(0, -22);

    public static Entity2D? Pick(EditorSession doc, Vector2 world, float scale) =>
        doc.Scene.Entities.LastOrDefault(item =>
        {
            if (!item.Enabled || item.Camera is null) return false;
            var delta = Vector2.Abs((world - doc.Center(item)) * scale - IconOffset);
            return delta.X <= 14 && delta.Y <= 11;
        });

    public static IEnumerable<SpriteDraw> Draw(EditorSession doc, TextureHandle white, float scale)
    {
        foreach (var item in doc.Scene.Entities)
        {
            if (!item.Enabled || item.Camera is not { } lens) continue;
            var center = doc.Center(item);
            bool selected = item == doc.Selected;
            var tint = selected ? new Vector4(1, .84f, 0, 1) : new Vector4(.35f, .83f, 1, 1);
            SpriteDraw Box(Vector2 offset, Vector2 size, Vector4 color) =>
                SpriteDraw.Rectangle(white, center + offset / scale, size / scale, color);

            if (selected || doc.Scene.ActiveCameraEntityId == item.Id)
            {
                var frame = doc.GameSize * (scale / lens.Zoom);
                for (int side = -1; side <= 1; side += 2)
                {
                    yield return Box(new(0, side * (frame.Y - 2) / 2), new(frame.X, 2), tint);
                    yield return Box(new(side * (frame.X - 2) / 2, 0), new(2, frame.Y), tint);
                }
            }
            yield return Box(IconOffset, new(24, 16), tint);
            yield return Box(IconOffset + new Vector2(-5, -9), new(9, 3), tint);
            yield return Box(IconOffset, new(12, 12), new(.05f, .09f, .14f, 1));
            yield return Box(IconOffset, new(6, 6), tint);
            yield return Box(Vector2.Zero, new(9, 1), tint);
            yield return Box(Vector2.Zero, new(1, 9), tint);
        }
    }

    public static SpriteDraw[] WithBars(SpriteDraw[] sprites, TextureHandle white,
        Engine2D.Graphics.Camera2D camera, Vector2 game, Vector2 pixels)
    {
        float scale = CameraProjection.FitScale(game, pixels);
        var margin = Vector2.Max(Vector2.Zero, (pixels - game * scale) / 2);
        var bars = new List<SpriteDraw>(2);
        void Bar(Vector2 offset, Vector2 size) => bars.Add(SpriteDraw.Rectangle(white,
            camera.Position + offset / camera.Zoom, size / camera.Zoom, new(0, 0, 0, 1)));
        foreach (int side in new[] { -1, 1 })
        {
            if (margin.X >= .5f) Bar(new(side * (pixels.X - margin.X) / 2, 0), new(margin.X, pixels.Y));
            if (margin.Y >= .5f) Bar(new(0, side * (pixels.Y - margin.Y) / 2), new(pixels.X, margin.Y));
        }
        return [.. sprites, .. bars];
    }
}
