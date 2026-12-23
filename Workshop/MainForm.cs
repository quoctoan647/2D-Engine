using System.Numerics;
using Engine2D.Core;

namespace Workshop;

public partial class MainForm : Form
{
    private EditorSession? doc;

    public MainForm()
    {
        InitializeComponent();
        UpdateButtons();
    }

    private async void btnValidate_Click(object? sender, EventArgs e)
    {
        await ValidateProjectAsync();
    }

    private void btnApply_Click(object? sender, EventArgs e) => Change(Apply);
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e) => CheckClosing(e);
    private void pnlScene_Resize(object? sender, EventArgs e) => pnlScene.Invalidate();
    private void pnlScene_Paint(object? sender, PaintEventArgs e) => DrawBounds(e);
    private void listEntities_SelectedIndexChanged(object? sender, EventArgs e) => SelectItem();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (busy || doc is null) return;
        TryEdit(() =>
        {
            doc.Save();
            output.Text = $"Saved {doc.Workspace.StartupScenePath}";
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
            doc = next;
            Text = $"Workshop — {next.Workspace.Settings.Name}";
            BindList();
            btnSave.Enabled = btnValidate.Enabled = true;
            output.Text = $"Opened {next.Workspace.RootDirectory}\r\n{next.Scene.Entities.Count} entities";
        }
        catch (Exception ex)
        {
            output.Text = $"Cannot open {dialog.SelectedPath}\r\n{ex.Message}";
        }
    }

    private void SelectItem()
    {
        if (doc is null) return;

        doc.SelectedId = (listEntities.SelectedItem as Entity2D)?.Id;
        var item = doc.Selected;

        txtName.ReadOnly = item == null;
        numX.Enabled = item != null;
        numY.Enabled = item != null;
        numW.Enabled = item != null;
        numH.Enabled = item != null;
        btnApply.Enabled = item != null && !busy;
        numRadius.Enabled = item?.CircleCollider != null;

        txtName.Text = item?.Name ?? "";
        ShowValue(numX, item?.Position.X);
        ShowValue(numY, item?.Position.Y);
        ShowValue(numW, item?.Size.X);
        ShowValue(numH, item?.Size.Y);
        ShowValue(numRadius, item?.CircleCollider?.Radius);

        UpdateButtons();
        pnlScene.Invalidate();
    }

    private static void ShowValue(NumericUpDown box, float? value)
    {
        if (value is null)
        {
            box.Text = "";
            return;
        }
        box.Value = (decimal)Math.Clamp(value.Value, (float)box.Minimum, (float)box.Maximum);
        box.Text = box.Value.ToString("F2");
    }

    private void Apply()
    {
        if (doc?.Selected is null) return;

        var position = new Vector2((float)numX.Value, (float)numY.Value);
        var size = new Vector2((float)numW.Value, (float)numH.Value);
        float radius = doc.Selected.CircleCollider is null ? 1f : (float)numRadius.Value;
        doc.Edit(txtName.Text, position, size, radius);
    }

    private void AddEntity()
    {
        if (doc == null) return;
        doc.Add(false);
    }

    private void CopyEntity()
    {
        if (doc == null) return;
        doc.Add(true);
    }

    private void DeleteEntity()
    {
        if (doc == null) return;
        doc.Delete();
    }

    private void UndoMove()
    {
        if (doc == null) return;
        doc.History(false);
    }

    private void RedoMove()
    {
        if (doc == null) return;
        doc.History(true);
    }

    private void Import()
    {
        if (doc?.Selected?.Sprite == null) return;

        using var file = new OpenFileDialog();
        file.Filter = "PNG|*.png";

        if (file.ShowDialog(this) != DialogResult.OK) return;
        _ = Preview.Decode(file.FileName);
        doc.ImportPng(file.FileName);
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

    private void BindList()
    {
        if (doc is null) return;

        string? selectedId = doc.SelectedId;
        listEntities.DataSource = null;
        listEntities.DisplayMember = nameof(Entity2D.Name);
        listEntities.DataSource = doc.Scene.Entities;
        if (selectedId is not null)
            listEntities.SelectedIndex = doc.Scene.Entities.FindIndex(item => item.Id == selectedId);
        SelectItem();
    }

    private void Change(Action action)
    {
        if (doc is null || busy) return;
        TryEdit(() =>
        {
            action();
            BindList();
        });
    }

    private bool CanDiscard()
    {
        if (doc?.Dirty != true) return true;
        return MessageBox.Show(this, "Discard unsaved changes to the current scene?",
            "Unsaved changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private void UpdateButtons()
    {
        btnAdd.Enabled = (doc != null) && !busy;
        btnCopy.Enabled = !busy && doc?.Selected != null;
        btnDelete.Enabled = !busy && doc?.Selected != null;
        btnUndo.Enabled = !busy && doc?.CanUndo == true;
        btnRedo.Enabled = !busy && doc?.CanRedo == true;
        btnImport.Enabled = !busy && doc?.Selected?.Sprite != null;
    }



    private void btnAdd_Click(object sender, EventArgs e)
    {
        Change(AddEntity);
    }

    private void btnCopy_Click(object sender, EventArgs e)
    {
        Change(CopyEntity);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        Change(DeleteEntity);
    }

    private void btnUndo_Click(object sender, EventArgs e)
    {
        Change(UndoMove);
    }

    private void btnRedo_Click(object sender, EventArgs e)
    {
        Change(RedoMove);
    }

    private void btnImport_Click_1(object sender, EventArgs e)
    {
        Change(Import);
    }
}
