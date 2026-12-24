using System.Text.Json;

namespace Workshop;

/// <summary>Read-only JSON repair for scenes/assets that prevent a project from opening.</summary>
internal sealed class RepairDialog : Form
{
    private readonly string root;
    private readonly ListView problems = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false };
    private readonly Label summary = new() { Dock = DockStyle.Top, Height = 48, AutoEllipsis = true };
    private readonly Button repair = new() { Text = "Relink selected...", AutoSize = true };

    private RepairDialog(string projectRoot, Exception openError)
    {
        root = Path.GetFullPath(projectRoot);
        Text = "Repair project references";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 400);
        Size = new Size(860, 520);
        summary.Text = "Workshop could not open the project because a scene or sprite file is missing. " +
                       "This repair reads the manifest and scene JSON without loading game code. " + openError.Message;
        problems.Columns.Add("Issue", 130);
        problems.Columns.Add("Scene", 150);
        problems.Columns.Add("Object", 145);
        problems.Columns.Add("Missing file", 360);
        problems.SelectedIndexChanged += (_, _) => repair.Enabled = problems.SelectedItems.Count == 1;
        problems.DoubleClick += (_, _) => RepairSelected();
        repair.Enabled = false;
        repair.Click += (_, _) => RepairSelected();
        var close = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.Cancel };
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft };
        bottom.Controls.Add(close); bottom.Controls.Add(repair);
        Controls.Add(problems); Controls.Add(bottom); Controls.Add(summary);
        CancelButton = close;
        RefreshProblems();
    }

    public static bool TryRepair(IWin32Window owner, string projectRoot, Exception error)
    {
        try
        {
            using var dialog = new RepairDialog(projectRoot, error);
            dialog.ShowDialog(owner);
            return AssetLibrary.InspectRepair(projectRoot).Count == 0;
        }
        catch (Exception failure) when (failure is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        {
            MessageBox.Show(owner, $"Workshop could not inspect the project files.{Environment.NewLine}{failure.Message}",
                "Project repair", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void RefreshProblems()
    {
        problems.BeginUpdate();
        problems.Items.Clear();
        try
        {
            foreach (ProjectRepair item in AssetLibrary.InspectRepair(root))
            {
                var row = new ListViewItem(item.Kind == RepairKind.MissingAsset ? "Missing PNG" : "Missing scene")
                    { Tag = item };
                row.SubItems.Add(item.SceneId);
                row.SubItems.Add(item.EntityId ?? "Scene");
                row.SubItems.Add(item.MissingPath);
                problems.Items.Add(row);
            }
        }
        finally { problems.EndUpdate(); }
        summary.Text = problems.Items.Count == 0
            ? "All registered scenes and sprite paths are present. Close this window and open the project again."
            : $"{problems.Items.Count} missing file reference(s). Select an issue and relink it from a file inside the project.";
        repair.Enabled = problems.SelectedItems.Count == 1;
    }

    private void RepairSelected()
    {
        if (problems.SelectedItems.Count != 1 || problems.SelectedItems[0].Tag is not ProjectRepair issue) return;
        string title = issue.Kind == RepairKind.MissingAsset ? "Choose a replacement PNG" : "Choose a replacement scene";
        string filter = issue.Kind == RepairKind.MissingAsset
            ? "PNG images (*.png)|*.png" : "Scene files (*.scene.json)|*.scene.json";
        string directory = issue.Kind == RepairKind.MissingAsset
            ? Path.GetDirectoryName(Path.Combine(root, issue.MissingPath.Replace('/', Path.DirectorySeparatorChar)))!
            : Path.Combine(root, "Scenes");
        using var picker = new OpenFileDialog { Title = title, Filter = filter, InitialDirectory = Directory.Exists(directory) ? directory : root };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        string chosen = Path.GetFullPath(picker.FileName);
        string expectedRoot = issue.Kind == RepairKind.MissingAsset
            ? ResolveAssetRoot(root)
            : Path.Combine(root, "Scenes");
        string prefix = Path.GetFullPath(expectedRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!chosen.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Choose a replacement file inside the project's configured Assets or Scenes folder.",
                "File outside project", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string relative = Path.GetRelativePath(root, chosen).Replace('\\', '/');
        try
        {
            if (issue.Kind == RepairKind.MissingAsset)
                AssetLibrary.RelinkBrokenAsset(root, issue.MissingPath, relative);
            else
                AssetLibrary.RelinkMissingScene(root, issue.SceneId, relative);
            RefreshProblems();
        }
        catch (Exception failure) when (failure is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        {
            MessageBox.Show(this, failure.Message, "Repair failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string ResolveAssetRoot(string projectRoot)
    {
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(
            Path.Combine(projectRoot, Engine2D.Runtime.Engine2DWorkspace.ManifestName)));
        string relative = manifest.RootElement.GetProperty("assetRoot").GetString()
            ?? throw new InvalidDataException("The project assetRoot is missing.");
        return Path.GetFullPath(Path.Combine(projectRoot, relative));
    }
}
