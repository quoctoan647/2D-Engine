using Engine2D.Core;

namespace Workshop;

public partial class MainForm : Form
{
    private EditorSession? doc;

    public MainForm()
    {
        InitializeComponent();
        btnOpen.Click += OpenProject;
        listEntities.SelectedIndexChanged += SelectItem;
        ConnectPreview();
        ConnectPlay();
    }

    private void OpenProject(object? sender, EventArgs e)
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
            doc = next;
            Text = $"Workshop — {next.Workspace.Settings.Name}";
            listEntities.DataSource = null;
            listEntities.DisplayMember = nameof(Entity2D.Name);
            listEntities.DataSource = next.Scene.Entities;
            btnValidate.Enabled = true;
            SelectItem(null, EventArgs.Empty);
            output.Text = $"Opened {next.Workspace.RootDirectory}\r\n{next.Scene.Entities.Count} entities";
        }
        catch (Exception ex)
        {
            output.Text = $"Cannot open {dialog.SelectedPath}\r\n{ex.Message}";
        }
    }

    private void SelectItem(object? sender, EventArgs args)
    {
        if (doc is null) return;

        doc.SelectedId = (listEntities.SelectedItem as Entity2D)?.Id;
        var item = doc.Selected;

        txtName.ReadOnly = item == null;
        numX.Enabled = item != null;
        numY.Enabled = item != null;
        numW.Enabled = item != null;
        numH.Enabled = item != null;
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
}
