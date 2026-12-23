using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

public partial class MainForm
{
    private GraphicsViewport? view;
    private readonly Dictionary<string, TextureHandle> textures = new(StringComparer.OrdinalIgnoreCase);
    private bool previewFailed;

    private void RefreshPreview()
    {
        var size = pnlScene.ClientSize;
        if (doc is null || previewFailed || !pnlScene.IsHandleCreated || !pnlScene.Visible ||
            size.Width < 1 || size.Height < 1 || Disposing || IsDisposed) return;

        try
        {
            if (view is null)
            {
                view = new GraphicsViewport(pnlScene.Handle, RendererBackend.Direct3D11, size.Width, size.Height);
                var color = doc.Workspace.Settings.Graphics.ClearColor!;
                view.ClearColor = new(color[0], color[1], color[2], color[3]);
                view.PointerButtonChanged += ViewPointerButtonChanged;
                view.EnablePointerCapture();
                lblSceneStatus.Visible = false;
                output.AppendText($"\r\nScene · {view.DeviceDescription}");
            }
            else if (view.Width != size.Width || view.Height != size.Height)
                view.Resize(size.Width, size.Height);

            var camera = Preview.Fit(doc.Scene, view.Width, view.Height);
            var sprites = SceneSprites.BuildDrawList(doc.Workspace, doc.Scene, textures, view);
            if (doc.Selected is { Enabled: true, Sprite: not null } item)
                sprites = [.. sprites, .. Preview.Outline(item, view.WhiteTexture, camera.Zoom)];
            view.Render(camera, sprites);
        }
        catch (Exception ex)
        {
            previewFailed = true;
            DisposePreview();
            lblSceneStatus.Text = "Scene preview failed. Check Output and reopen the project to retry.";
            lblSceneStatus.Visible = true;
            output.AppendText($"\r\nDirect3D 11 scene preview failed. {ex.Message}");
        }
    }

    private void ViewPointerButtonChanged(object? sender, ViewportPointerButtonEventArgs e)
    {
        if (!e.IsDown || e.Button != 1 || busy || doc is null || view is null ||
            sender != view || !pnlScene.Visible || !pnlScene.Enabled) return;

        // The native child already reports client pixels. Let the list update the Inspector.
        var camera = Preview.Fit(doc.Scene, view.Width, view.Height);
        var world = camera.ScreenToWorld(new(e.X, e.Y), view.Width, view.Height);
        var item = Preview.Pick(doc.Scene, world);
        if (item is null) listEntities.ClearSelected();
        else listEntities.SelectedItem = item;
    }

    private void DisposePreview()
    {
        if (view is null) return;
        var previous = view;
        view = null;
        previous.PointerButtonChanged -= ViewPointerButtonChanged;
        textures.Clear();
        previous.Dispose();
    }
}
