using System.Numerics;
using Engine2D.Graphics;
using Engine2D.Runtime;
using Entity = Engine2D.Core.Entity2D;

namespace Workshop;

public partial class MainForm
{
    private Entity? boundCamera;
    private SceneView? panPreview;
    private bool CanNavigate => boundCamera is null || chkLockCamera.Checked;
    private SceneView CurrentView => panPreview ?? (boundCamera is { Camera: { } lens } item
        ? new SceneView(doc!.Center(item), lens.Zoom) : freeView);

    private sealed record CameraChoice(Entity? Item, string Label)
    {
        public override string ToString() => Label;
    }

    private void RefreshCameraChoices()
    {
        if (doc is null) return;
        cmbView.Items.Clear();
        cmbView.Items.Add(new CameraChoice(null, "Free View"));
        int index = 0;
        foreach (var item in doc.Scene.Entities.Where(e => e.Enabled && e.Camera is not null))
        {
            string suffix = item.Id == doc.Scene.ActiveCameraEntityId ? " (active)" : "";
            int row = cmbView.Items.Add(new CameraChoice(item, item.Name + suffix));
            if (boundCamera == item) index = row;
        }
        cmbView.SelectedIndex = index;
        if (index != 0) return;
        boundCamera = null;
        chkLockCamera.Checked = false;
    }

    private void BindCamera()
    {
        if (busy || doc is null || cmbView.SelectedItem is not CameraChoice choice) return;
        CancelDrag();
        boundCamera = choice.Item;
        chkLockCamera.Checked = false;
        if (boundCamera is not null) SelectNode(boundCamera);
        UpdateZoomButtons();
        RefreshPreview();
        pnlScene.Focus();
    }

    private void AlignCamera()
    {
        if (busy || Navigating || view is null || boundCamera is not null ||
            doc?.Selected is not { Camera: not null } item) return;
        var aligned = freeView.Align(doc.Scene.Size, doc.GameSize, Pixels);
        Change(session => session.SetCameraView(item, aligned));
    }

    private void ApplyNavigation(SceneView next)
    {
        if (boundCamera is { } item)
        {
            if (!chkLockCamera.Checked || doc is null) return;
            doc.SetCameraView(item, next);
            if (doc.Selected == item)
            {
                ShowCenter();
                ShowFollowOffset();
                ShowValue(numCameraZoom, item.Camera!.Zoom);
            }
            btnUndo.Enabled = doc.CanUndo;
            btnRedo.Enabled = doc.CanRedo;
        }
        else freeView = next;
        UpdateZoomButtons();
        RefreshPreview();
    }

    // Texture handles belong to the viewport that uploaded them.
    private GraphicsViewport? cameraPreview;
    private bool cameraPreviewFailed;
    private readonly Dictionary<string, TextureHandle> cameraTextures = new(StringComparer.OrdinalIgnoreCase);

    private void RenderCameraPreview()
    {
        if (doc is null) return;
        var item = doc.Selected;
        bool show = item?.Camera is not null && item.Enabled && pnlScene.Visible && tabsInspector.SelectedTab == tabCamera;
        lblCameraPreview.Visible = show;
        if (cameraPreviewFailed) return;
        lblCameraPreview.Text = "Camera Preview";
        pnlCameraPreview.Visible = show;
        var size = pnlCameraPreview.ClientSize;
        if (!show || item?.Camera is null || size.Width < 1 || size.Height < 1) return;
        cameraPreview ??= new GraphicsViewport(pnlCameraPreview.Handle, view!.Backend, size.Width, size.Height);
        if (cameraPreview.Width != size.Width || cameraPreview.Height != size.Height)
            cameraPreview.Resize(size.Width, size.Height);
        cameraPreview.ClearColor = view!.ClearColor;
        Vector2 pixels = new(size.Width, size.Height);
        var pose = item == boundCamera ? CurrentView : new SceneView(doc.Center(item), item.Camera.Zoom);
        var camera = pose.Project(doc.GameSize, pixels);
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
