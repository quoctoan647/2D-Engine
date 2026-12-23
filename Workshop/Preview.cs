using Engine2D.Core;
using Engine2D.Graphics;
using System.Drawing;  

namespace Workshop;

internal static class Preview
{
    public static Engine2D.Graphics.Camera2D Fit(Scene2D scene, int width, int height, float zoom = 1)
    {
        float scale = MathF.Min(width / scene.Size.X, height / scene.Size.Y);
        return new(scene.Size / 2, scale * zoom);
    }

    public static TextureData Decode(string file)
    {
        using var bmp = new Bitmap(file);
        int w = bmp.Width;
        int h = bmp.Height;

        if (w > 8192 || h > 8192)
            throw new InvalidDataException();

        byte[] bytes = new byte[checked(w * h * 4)];
        int i = 0;

        for(int y=0; y<h;y++)
        {
            for(int x=0;x<w;x++)
            {
                Color c = bmp.GetPixel(x, y);
                bytes[i++] = c.R;
                bytes[i++] = c.G;
                bytes[i++] = c.B;
                bytes[i++] = c.A;
            }
        }
        return new TextureData(w, h, bytes);
    }
}
