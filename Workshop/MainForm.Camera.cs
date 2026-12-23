using System.Numerics;
using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

public partial class MainForm
{
    // Texture handles belong to the viewport that uploaded them.
    private GraphicsViewport? cameraPreview;
    private readonly Dictionary<string, TextureHandle> cameraTextures = new(StringComparer.OrdinalIgnoreCase);

    private void RenderCameraPreview()
    {
        var item = doc?.Selected;
        bool show = item?.Camera is not null && item.Enabled && pnlScene.Visible;
        lblCameraPreview.Visible = pnlCameraPreview.Visible = show;
        var size = pnlCameraPreview.ClientSize;
        if (!show || doc is null || item?.Camera is null || size.Width < 1 || size.Height < 1) return;
        cameraPreview ??= new GraphicsViewport(pnlCameraPreview.Handle, view!.Backend, size.Width, size.Height);
        if (cameraPreview.Width != size.Width || cameraPreview.Height != size.Height)
            cameraPreview.Resize(size.Width, size.Height);
        cameraPreview.ClearColor = view!.ClearColor;
        Vector2 pixels = new(size.Width, size.Height);
        var camera = CameraProjection.Fit(new(doc.Center(item), item.Camera.Zoom), doc.GameSize, pixels);
        var sprites = SceneSprites.BuildDrawList(doc.Workspace, doc.Scene, cameraTextures, cameraPreview);
        cameraPreview.Render(camera, CameraGuides.WithBars(sprites, cameraPreview.WhiteTexture, camera, doc.GameSize, pixels));
    }

    private void DisposeCameraPreview()
    {
        cameraTextures.Clear();
        cameraPreview?.Dispose();
        cameraPreview = null;
    }
}
