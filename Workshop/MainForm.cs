using Engine2D.Core;
using System.Numerics;

namespace Workshop;


public partial class MainForm : Form
{
    private EditorSession? doc;

    public MainForm()
    {
        InitializeComponent();
    }

    private async void btnValidate_Click(object? sender, EventArgs e)
    {
        await ValidateProjectAsync();
    }

   
    private void pnlScene_Resize(object? sender, EventArgs e) => pnlScene.Invalidate();
    private void pnlScene_Paint(object? sender, PaintEventArgs e) => DrawBounds(e);
    
    private void OpenProject()
    {
        if (!CanDiscard()) return;
        using var dialog = new FolderBrowserDialog
        {
            Description = "Select a game folder containing project.engine2d.json",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var next = new EditorSession(dialog.SelectedPath);
            doc = next;
            Text = $"Workshop — {next.Workspace.Settings.Name}";
            listEntities.DataSource = null;
            listEntities.DisplayMember = nameof(Entity2D.Name);
            listEntities.DataSource = next.Scene.Entities;
            btnValidate.Enabled = true;
            btnSave.Enabled = doc != null && !busy;
            SelectItem();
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
        if (doc == null || doc.Selected == null)
            return;

        string name = txtName.Text;

        Vector2 pos = new Vector2(
            (float)numX.Value,
            (float)numY.Value
        );

        Vector2 size = new Vector2(
            (float)numW.Value,
            (float)numH.Value
        );

        float radius = doc.Selected.CircleCollider != null ? (float)numRadius.Value : 1f;
        doc.Edit(name, pos, size, radius);
    }

    private void TryEdit(Action action)
    {
        try
        {
            action.Invoke();
        }
        catch (Exception ex)
        {
            output.Text = ex.Message;
        }
    }

    private void BindList()
    {
        if (doc == null)
            return;
        Entity2D? selected = doc.Selected;
        listEntities.DataSource = null;
        listEntities.DisplayMember = nameof(Entity2D.Name);
        listEntities.DataSource = doc.Scene.Entities;
        listEntities.SelectedIndex = selected != null ? doc.Scene.Entities.IndexOf(selected) : -1;

        SelectItem();
    }

    private void Change(Action action)
    {
        void ExecuteChange()
        {
            if (doc == null || busy) return;
            action.Invoke();
            BindList();
        }

        TryEdit(ExecuteChange);
    }

    private bool CanDiscard()
    {
        if (doc?.Dirty != true) return true;
        return MessageBox.Show(this, "Discard changes", "Unsaved changes", MessageBoxButtons.YesNo) == DialogResult.Yes;
    }

    private void SaveProject()
    {
        doc?.Save();
    }

    private void btnApply_Click(object sender, EventArgs e)
    {
        Change(Apply);
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        TryEdit(SaveProject);
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        CheckClosing(e);
        e.Cancel = e.Cancel || !CanDiscard();
    }

    private void btnOpen_Click(object sender, EventArgs e)
    {
        OpenProject();
    }

    private void listEntities_SelectedIndexChanged(object sender, EventArgs e)
    {
        SelectItem();
    }
}
