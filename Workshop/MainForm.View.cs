using System.Numerics;
using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

public partial class MainForm
{
    private GraphicsViewport? view;
    private readonly Dictionary<string, TextureHandle> textures = new(StringComparer.OrdinalIgnoreCase);
    private bool previewFailed;
    private float zoom = 1;
    private SceneDrag? drag;

    private void SetZoom(float value)
    {
        if (busy || doc is null || drag is not null || zoom == value) return;
        zoom = value;
        UpdateZoomButtons();
        RefreshPreview();
    }

    private void UpdateZoomButtons()
    {
        bool enabled = !busy && view is not null && pnlScene.Visible;
        btnMinus.Enabled = enabled && zoom > Preview.MinZoom;
        btnPlus.Enabled = enabled && zoom < Preview.MaxZoom;
        btnZoom.Enabled = enabled && zoom != 1;
        btnZoom.Text = $"{zoom * 100:0}%";
    }

    private void UpdateViewport()
    {
        CancelDrag();
        RefreshPreview();
        UpdateZoomButtons();
    }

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
                view.PointerDragged += ViewPointerDragged;
                view.EnablePointerCapture();
                UpdateZoomButtons();
                lblSceneStatus.Visible = false;
                output.AppendText($"\r\nScene · {view.DeviceDescription}");
            }
            else if (view.Width != size.Width || view.Height != size.Height)
                view.Resize(size.Width, size.Height);

            var camera = Preview.Fit(doc.Scene, view.Width, view.Height, zoom);
            var sprites = SceneSprites.BuildDrawList(doc.Workspace, doc.Scene, textures, view);
            if (doc.Selected is { Enabled: true, Sprite: not null } item)
                sprites = [.. sprites, .. Preview.Outline(item, view.WhiteTexture, camera.Zoom)];
            view.Render(camera, sprites);
        }
        catch (Exception ex)
        {
            previewFailed = true;
            DisposePreview();
            UpdateZoomButtons();
            lblSceneStatus.Text = "Scene preview failed. Check Output and reopen the project to retry.";
            lblSceneStatus.Visible = true;
            output.AppendText($"\r\nDirect3D 11 scene preview failed. {ex.Message}");
        }
    }

    private void ViewPointerButtonChanged(object? sender, ViewportPointerButtonEventArgs e)
    {
        if (e.Button != 1 || sender != view || view is null || doc is null) return;
        if (e.IsCanceled || busy || !pnlScene.Visible || !pnlScene.Enabled)
        {
            CancelDrag();
            return;
        }

        var camera = Preview.Fit(doc.Scene, view.Width, view.Height, zoom);
        var world = camera.ScreenToWorld(new(e.X, e.Y), view.Width, view.Height);
        if (!e.IsDown)
        {
            // The last real release can arrive after the last mouse move.
            if (drag is null) return;
            bool moved = drag.Move(world);
            drag.End(commit: true);
            drag = null;
            btnUndo.Enabled = doc.CanUndo;
            btnRedo.Enabled = doc.CanRedo;
            if (moved) RefreshPosition();
            return;
        }

        var item = Preview.Pick(doc.Scene, world);
        if (item is null) listEntities.ClearSelected();
        else
        {
            listEntities.SelectedItem = item;
            if (sender == view && doc.Selected == item)
                drag = new SceneDrag(doc, item, world);
        }
    }

    private void ViewPointerDragged(object? sender, Vector2 pixel)
    {
        if (drag is null || doc is null || view is null || sender != view || busy) return;
        var camera = Preview.Fit(doc.Scene, view.Width, view.Height, zoom);
        if (drag.Move(camera.ScreenToWorld(pixel, view.Width, view.Height)))
            RefreshPosition();
    }

    private void RefreshPosition()
    {
        ShowValue(numX, doc?.Selected?.Position.X);
        ShowValue(numY, doc?.Selected?.Position.Y);
        RefreshPreview();
    }

    private void CancelDrag()
    {
        if (drag is null) return;
        drag.End(commit: false);
        drag = null;
        // Releasing capture can synchronously raise a canceled button event.
        view?.ReleasePointerCapture();
        RefreshPosition();
    }

    private void DisposePreview()
    {
        if (view is null) return;
        var previous = view;
        view = null;
        drag?.End(commit: false);
        drag = null;
        previous.PointerButtonChanged -= ViewPointerButtonChanged;
        previous.PointerDragged -= ViewPointerDragged;
        textures.Clear();
        previous.Dispose();
    }
}
