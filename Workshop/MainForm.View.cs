namespace Workshop;

public partial class MainForm
{
    private void ConnectPreview()
    {
        pnlScene.Resize += (_, _) => pnlScene.Invalidate();
        pnlScene.Paint += DrawBounds;
    }

    // TV3 can replace this inspection aid with GraphicsViewport in T03.
    private void DrawBounds(object? sender, PaintEventArgs e)
    {
        var size = pnlScene.ClientSize;
        if (size.Width < 1 || size.Height < 1) return;
        if (doc is null)
        {
            TextRenderer.DrawText(e.Graphics, "Open a project to inspect sprite bounds.",
                Font, pnlScene.ClientRectangle, Color.LightGray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        var camera = Preview.Fit(doc.Scene, size.Width, size.Height);
        using var outline = new Pen(Color.LightSlateGray);
        using var highlight = new Pen(Color.Gold, 2);
        foreach (var item in doc.Scene.Entities.Where(x => x.Enabled && x.Sprite != null)
                     .OrderBy(x => x.Sprite!.Layer))
        {
            var center = camera.WorldToScreen(item.Position, size.Width, size.Height);
            var box = item.Size * camera.Zoom;
            var state = e.Graphics.Save();
            e.Graphics.TranslateTransform(center.X, center.Y);
            e.Graphics.RotateTransform(item.RotationRadians * 180 / MathF.PI);
            e.Graphics.DrawRectangle(item.Id == doc.SelectedId ? highlight : outline,
                -box.X / 2, -box.Y / 2, box.X, box.Y);
            e.Graphics.Restore(state);
        }
    }
}
