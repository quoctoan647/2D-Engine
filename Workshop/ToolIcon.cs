using System.Drawing.Drawing2D;

namespace Workshop;

// The toolbar uses a 24-unit drawing space, scaled to the actual WinForms button.
internal static class ToolIcon
{
    public static void Draw(Graphics graphics, Size size, SceneTool tool, Color color)
    {
        var state = graphics.Save();
        try
        {
            float scale = Math.Min(size.Width, size.Height) / 28f;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TranslateTransform(size.Width / 2f, size.Height / 2f);
            graphics.ScaleTransform(scale, scale);
            using var pen = new Pen(color, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            switch (tool)
            {
                case SceneTool.Select:
                    using (var brush = new SolidBrush(color))
                        graphics.FillPolygon(brush, new Point[] { new(-7, -10), new(9, 1), new(2, 2),
                            new(6, 9), new(2, 11), new(-2, 3), new(-7, 8) });
                    break;
                case SceneTool.Move:
                    for (int i = 0; i < 4; i++)
                    {
                        graphics.DrawLine(pen, 0, 0, 0, -9);
                        graphics.DrawLines(pen, new Point[] { new(-3, -6), new(0, -9), new(3, -6) });
                        graphics.RotateTransform(90);
                    }
                    break;
                case SceneTool.Rotate:
                    graphics.DrawArc(pen, -8, -8, 16, 16, 15, 302);
                    graphics.DrawLines(pen, new Point[] { new(1, -5), new(7, -5), new(7, -11) });
                    break;
                case SceneTool.Resize:
                    graphics.DrawLine(pen, -8, 8, 8, -8);
                    graphics.DrawLines(pen, new Point[] { new(1, -8), new(8, -8), new(8, -1) });
                    graphics.DrawLines(pen, new Point[] { new(-1, 8), new(-8, 8), new(-8, 1) });
                    break;
            }
        }
        finally { graphics.Restore(state); }
    }
}
