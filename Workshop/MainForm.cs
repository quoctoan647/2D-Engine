using System.Numerics;
using Engine2D.Core;

namespace Workshop;

public partial class MainForm : Form
{
    private EditorSession? doc;

    public MainForm()
    {
        InitializeComponent();
        cmbSpace.SelectedIndex = 0;
        treeEntities.ImageList = HierarchyIcons();
    }

    private async void btnValidate_Click(object? sender, EventArgs e)
    {
        await RunProjectCommandAsync(export: false);
    }

    private async void btnBuild_Click(object? sender, EventArgs e) => await RunProjectCommandAsync(export: true);
    private void btnApply_Click(object? sender, EventArgs e) => Change(Apply);
    private void btnAdd_Click(object? sender, EventArgs e) => Change(session => session.Add(copy: false));
    private void btnCopy_Click(object? sender, EventArgs e) => Change(session => session.Add(copy: true));
    private void btnDelete_Click(object? sender, EventArgs e) => Change(session => session.Delete());
    private void btnUndo_Click(object? sender, EventArgs e) => Change(session => session.History(forward: false));
    private void btnRedo_Click(object? sender, EventArgs e) => Change(session => session.History(forward: true));
    private void btnMinus_Click(object? sender, EventArgs e) => SetZoom(ZoomStep(zoomIn: false));
    private void btnZoom_Click(object? sender, EventArgs e) => FrameScene(selected: false);
    private void btnPlus_Click(object? sender, EventArgs e) => SetZoom(ZoomStep(zoomIn: true));
    private void cmbView_SelectionChangeCommitted(object? sender, EventArgs e) => BindCamera();
    private void chkLockCamera_CheckedChanged(object? sender, EventArgs e) => UpdateZoomButtons();
    private void btnAlignCamera_Click(object? sender, EventArgs e) => AlignCamera();
    private async void btnPlay_Click(object? sender, EventArgs e) => await PlayAsync(currentScene: true);
    private async void btnPlayProject_Click(object? sender, EventArgs e) => await PlayAsync(currentScene: false);
    private void btnStop_Click(object? sender, EventArgs e) => StopGame();
    private void btnPause_Click(object? sender, EventArgs e) => SendPlayback(paused ? "resume" : "pause");
    private void btnStep_Click(object? sender, EventArgs e) => SendPlayback("step");
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        CancelDrag();
        CheckClosing(e);
    }
    private void MainForm_Deactivate(object? sender, EventArgs e) => CancelDrag();
    private void pnlScene_LostFocus(object? sender, EventArgs e) => CancelDrag();
    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e) => DisposePreview();
    private void pnlScene_HandleCreated(object? sender, EventArgs e) => RefreshPreview();
    private void pnlScene_HandleDestroyed(object? sender, EventArgs e) => DisposePreview();
    private void pnlCameraPreview_HandleDestroyed(object? sender, EventArgs e) => DisposeCameraPreview();
    private void pnlCameraPreview_Resize(object? sender, EventArgs e) => RefreshPreview();
    private void pnlScene_Resize(object? sender, EventArgs e) => UpdateViewport();
    private void pnlScene_MouseWheel(object? sender, MouseEventArgs e) => ZoomAtPointer(e);
    private void pnlScene_VisibleChanged(object? sender, EventArgs e) => UpdateViewport();
    private void treeEntities_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        if (!bindingTree) SelectItem();
    }

    private void treeEntities_ItemDrag(object? sender, ItemDragEventArgs e)
    {
        if (busy || e.Button != MouseButtons.Left || e.Item is not TreeNode { Tag: Entity2D } node) return;
        treeEntities.SelectedNode = node;
        treeEntities.DoDragDrop(node, DragDropEffects.Move);
    }

    private void treeEntities_DragOver(object? sender, DragEventArgs e) =>
        e.Effect = DropTarget(e) != null ? DragDropEffects.Move : DragDropEffects.None;

    private void treeEntities_DragDrop(object? sender, DragEventArgs e)
    {
        if (DropTarget(e) is { } target) SetParent(target.Tag as Entity2D);
    }

    private void cmbParent_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        if (cmbParent.SelectedItem is ParentChoice choice) SetParent(choice.Item);
    }

    private void cmbSpace_SelectionChangeCommitted(object? sender, EventArgs e) => ShowTransform();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (busy || doc is null) return;
        TryEdit(() =>
        {
            doc.Save();
            output.Text = $"Saved {doc.CurrentScenePath}";
        });
    }

    private void btnOpen_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Select a game folder containing project.engine2d.json",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var next = new EditorSession(dialog.SelectedPath);
            if (!CanDiscard()) return;
            cmbScene.Items.Clear();
            foreach (var scene in next.Workspace.Settings.Scenes)
                cmbScene.Items.Add($"{scene.Name} ({scene.Id})");
            Text = $"Workshop — {next.Workspace.Settings.Name}";
            OpenDocument(next);
            SelectCurrentScene();
            cmbScene.Enabled = cmbScene.Items.Count > 1;
            btnSave.Enabled = btnValidate.Enabled = btnBuild.Enabled = btnPlay.Enabled = btnPlayProject.Enabled = true;
        }
        catch (Exception ex)
        {
            output.Text = $"Cannot open {dialog.SelectedPath}\r\n{ex.Message}";
        }
    }

    private void btnImport_Click(object? sender, EventArgs e)
    {
        if (busy || doc?.Selected?.Sprite is not { } sprite) return;
        using var file = new OpenFileDialog { Filter = "PNG images (*.png)|*.png" };
        if (file.ShowDialog(this) != DialogResult.OK) return;

        TryEdit(() =>
        {
            var texture = doc.ImportPng(file.FileName);
            output.Text = $"Imported {Path.GetFileName(file.FileName)} into {sprite.AssetPath}";
            if (view != null) textures.Add(sprite.AssetPath, view.CreateTexture(texture));
            RefreshPreview();
        });
    }

    private void OpenDocument(EditorSession next)
    {
        DisposePreview();
        doc = next;
        boundCamera = null;
        chkLockCamera.Checked = false;
        freeView = SceneView.Fit(next.Scene.Size);
        previewFailed = false;
        output.Text = $"Opened {next.CurrentScenePath}\r\n{next.Scene.Entities.Count} entities";
        BindTree(opening: true);
    }

    private void SelectCurrentScene()
    {
        if (doc is null) return;
        cmbScene.SelectedIndex = doc.Workspace.Settings.Scenes.FindIndex(entry =>
            string.Equals(entry.Id, doc.CurrentSceneId, StringComparison.OrdinalIgnoreCase));
    }

    private void cmbScene_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        if (busy || doc is null || cmbScene.SelectedIndex < 0) return;
        string id = doc.Workspace.Settings.Scenes[cmbScene.SelectedIndex].Id;
        if (string.Equals(doc.CurrentSceneId, id, StringComparison.OrdinalIgnoreCase)) return;
        try
        {
            var next = doc.OpenScene(id);
            if (doc.Dirty)
            {
                var choice = MessageBox.Show(this, $"Save changes to {doc.Scene.Name} before switching scenes?",
                    "Unsaved changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (choice == DialogResult.Cancel) return;
                if (choice == DialogResult.Yes) doc.Save();
            }
            OpenDocument(next);
        }
        catch (Exception error)
        {
            output.Text = $"Cannot open {id}\r\n{error.Message}";
        }
        finally
        {
            SelectCurrentScene();
        }
    }

    private void SelectItem()
    {
        if (doc is null) return;

        CancelDrag();
        doc.SelectedId = (treeEntities.SelectedNode?.Tag as Entity2D)?.Id;
        var item = doc.Selected;
        ShowParents(item);

        txtName.ReadOnly = item == null;
        numX.Enabled = item != null;
        numY.Enabled = item != null;
        numW.Enabled = item != null;
        numH.Enabled = item != null;
        btnApply.Enabled = item != null && !busy;
        btnAdd.Enabled = !busy;
        btnCopy.Enabled = btnDelete.Enabled = item != null && !busy;
        btnUndo.Enabled = doc.CanUndo && !busy;
        btnRedo.Enabled = doc.CanRedo && !busy;
        btnImport.Enabled = item?.Sprite != null && !busy;
        numRadius.Enabled = item?.CircleCollider != null;

        txtName.Text = item?.Name ?? "";
        ShowTransform();
        bool camera = item?.Camera is not null;
        lblCameraZoom.Visible = numCameraZoom.Visible = camera;
        btnImport.Visible = !camera;
        if (camera) ShowValue(numCameraZoom, item!.Camera!.Zoom);
        ShowValue(numW, item?.Size.X);
        ShowValue(numH, item?.Size.Y);
        ShowValue(numRadius, item?.CircleCollider?.Radius);
        UpdateZoomButtons();
        RefreshPreview();
    }

    private static void ShowValue(NumericUpDown box, float? value)
    {
        if (value is null)
        {
            box.Text = "";
            return;
        }
        box.Value = (decimal)Math.Clamp(value.Value, (float)box.Minimum, (float)box.Maximum);
        box.Text = box.Value.ToString($"F{box.DecimalPlaces}");
    }

    private void Apply(EditorSession session)
    {
        if (session.Selected is null) return;

        var position = new Vector2((float)numX.Value, (float)numY.Value);
        var size = new Vector2((float)numW.Value, (float)numH.Value);
        float radius = session.Selected.CircleCollider is null ? 1f : (float)numRadius.Value;
        var e = session.Selected;
        var angle = LocalSpace ? e.LocalRotationRadians : e.RotationRadians;
        var scale = LocalSpace ? e.LocalScale : e.WorldScale;
        session.Edit(txtName.Text, position, size, radius,
            e.Camera is null ? null : (float)numCameraZoom.Value,
            (float)numAngle.Value == float.RadiansToDegrees(angle) ? null : float.DegreesToRadians((float)numAngle.Value),
            (float)numScale.Value == scale ? null : (float)numScale.Value, LocalSpace);
    }

    private void TryEdit(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            output.Text = ex.Message;
        }
    }

    private void Change(Action<EditorSession> action)
    {
        if (doc is null || busy) return;
        TryEdit(() =>
        {
            action(doc);
            BindTree();
        });
    }

    private bool CanDiscard()
    {
        if (doc?.Dirty != true) return true;
        return MessageBox.Show(this, "Discard unsaved changes to the current scene?",
            "Unsaved changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }
}
