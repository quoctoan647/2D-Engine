using Engine2D.Runtime;

namespace Workshop;

internal sealed class SceneManagerDialog : Form
{
    private Engine2DWorkspace workspace;
    private readonly ListBox scenes = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly Label selected = new() { AutoSize = true, Padding = new Padding(5) };

    public string? SelectedSceneId { get; private set; }
    public Engine2DWorkspace UpdatedWorkspace => workspace;

    public SceneManagerDialog(EditorSession session)
    {
        workspace = session.Workspace;
        SelectedSceneId = session.CurrentSceneId;
        Text = "Manage Scenes";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        MinimumSize = new Size(650, 430);
        ClientSize = new Size(770, 500);

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new(SizeType.Percent, 54));
        split.ColumnStyles.Add(new(SizeType.Percent, 46));
        split.RowStyles.Add(new(SizeType.Percent, 100));
        scenes.SelectedIndexChanged += (_, _) => UpdateSelection();
        split.Controls.Add(scenes, 0, 0);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
        Add(buttons, "New", (_, _) => NewScene());
        Add(buttons, "Add Existing", (_, _) => AddExisting());
        Add(buttons, "Duplicate", (_, _) => DuplicateScene());
        Add(buttons, "Rename", (_, _) => RenameScene());
        Add(buttons, "Move File", (_, _) => MoveScene());
        Add(buttons, "Set Startup", (_, _) => SetStartup());
        Add(buttons, "Remove", (_, _) => RemoveScene());

        var details = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };
        details.Controls.Add(new Label { Text = "Scene ID and display name are independent.", AutoSize = true, Padding = new Padding(0, 10, 0, 2) });
        details.Controls.Add(selected);
        details.Controls.Add(new Label { Text = "Possible script references to scene IDs are not rewritten.", AutoSize = true, MaximumSize = new Size(270, 0), Padding = new Padding(4) });
        details.Controls.Add(buttons);
        split.Controls.Add(details, 1, 0);

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 45, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(4) };
        var close = new Button { Text = "Close", DialogResult = DialogResult.OK, AutoSize = true };
        bottom.Controls.Add(close);
        Controls.Add(split);
        Controls.Add(bottom);
        AcceptButton = close;
        Reload();
    }

    private static void Add(FlowLayoutPanel panel, string text, EventHandler handler)
    {
        var button = new Button { Text = text, AutoSize = true, Margin = new Padding(3) };
        button.Click += handler;
        panel.Controls.Add(button);
    }

    private Engine2DSceneEntry? Current => scenes.SelectedItem as Engine2DSceneEntry;

    private void Reload()
    {
        scenes.BeginUpdate();
        scenes.Items.Clear();
        foreach (Engine2DSceneEntry entry in workspace.Settings.Scenes)
            scenes.Items.Add(entry);
        scenes.DisplayMember = nameof(Engine2DSceneEntry.Name);
        int index = Enumerable.Range(0, scenes.Items.Count)
            .FirstOrDefault(i => ((Engine2DSceneEntry)scenes.Items[i]!).Id == SelectedSceneId, -1);
        if (index < 0 && scenes.Items.Count > 0) index = 0;
        if (index >= 0) scenes.SelectedIndex = index;
        scenes.EndUpdate();
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        Engine2DSceneEntry? entry = Current;
        if (entry != null) SelectedSceneId = entry.Id;
        selected.Text = entry is null ? "No scene selected." :
            $"ID  {entry.Id}{Environment.NewLine}File  {entry.Path}{Environment.NewLine}Startup  {(workspace.Settings.StartupScene == entry.Id ? "Yes" : "No")}";
    }

    private void Commit(Engine2DWorkspace updated, string selectedId)
    {
        workspace = updated;
        SelectedSceneId = selectedId;
        Reload();
    }

    private void NewScene()
    {
        if (!AskIdentity("New Scene", "New Scene", "new-scene", out string id, out string name)) return;
        try { Commit(SceneCatalog.Create(workspace, id, name), id); }
        catch (Exception error) { ShowError(error); }
    }

    private void AddExisting()
    {
        using var picker = new OpenFileDialog
        {
            Title = "Add an existing scene under Scenes",
            InitialDirectory = Path.Combine(workspace.RootDirectory, "Scenes"),
            Filter = "Scene JSON (*.json)|*.json",
            CheckFileExists = true
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        string relative;
        try { relative = Path.GetRelativePath(workspace.RootDirectory, picker.FileName).Replace('\\', '/'); }
        catch (Exception error) { ShowError(error); return; }
        string id = Path.GetFileNameWithoutExtension(picker.FileName);
        if (!AskIdentity("Register Scene", "Scene display name", id, out string chosenId, out string name, initialName: Path.GetFileNameWithoutExtension(picker.FileName))) return;
        try { Commit(SceneCatalog.RegisterExisting(workspace, chosenId, name, relative), chosenId); }
        catch (Exception error) { ShowError(error); }
    }

    private void DuplicateScene()
    {
        if (Current is not { } source) return;
        string idDefault = source.Id + "-copy";
        if (!AskIdentity("Duplicate Scene", "Copy of " + source.Name, idDefault, out string id, out string name)) return;
        try { Commit(SceneCatalog.Duplicate(workspace, source.Id, id, name), id); }
        catch (Exception error) { ShowError(error); }
    }

    private void RenameScene()
    {
        if (Current is not { } source) return;
        if (!AskText("Rename Scene", "Display name", source.Name, out string name)) return;
        try { Commit(SceneCatalog.Rename(workspace, source.Id, name), source.Id); }
        catch (Exception error) { ShowError(error); }
    }

    private void MoveScene()
    {
        if (Current is not { } source) return;
        using var picker = new SaveFileDialog
        {
            Title = "Relocate scene file",
            InitialDirectory = Path.Combine(workspace.RootDirectory, "Scenes"),
            FileName = Path.GetFileName(source.Path),
            DefaultExt = "json",
            AddExtension = true,
            OverwritePrompt = false,
            Filter = "Scene JSON (*.json)|*.json"
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        string relative = Path.GetRelativePath(workspace.RootDirectory, picker.FileName).Replace('\\', '/');
        try { Commit(SceneCatalog.Relocate(workspace, source.Id, relative), source.Id); }
        catch (Exception error) { ShowError(error); }
    }

    private void SetStartup()
    {
        if (Current is not { } scene) return;
        try { Commit(SceneCatalog.SetStartup(workspace, scene.Id), scene.Id); }
        catch (Exception error) { ShowError(error); }
    }

    private void RemoveScene()
    {
        if (Current is not { } scene) return;
        if (MessageBox.Show(this, $"Remove '{scene.Name}' ({scene.Id}) from the project catalog?\nThe scene file will stay on disk.",
                "Remove Scene", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        string next = workspace.Settings.Scenes.FirstOrDefault(item => item.Id != scene.Id)?.Id ?? "";
        try { Commit(SceneCatalog.Remove(workspace, scene.Id), next); }
        catch (Exception error) { ShowError(error); }
    }

    private bool AskIdentity(string title, string heading, string id, out string chosenId, out string name, string? initialName = null)
    {
        using var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false, ClientSize = new Size(380, 150) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var idBox = new TextBox { Text = id, Dock = DockStyle.Fill };
        var nameBox = new TextBox { Text = initialName ?? heading, Dock = DockStyle.Fill };
        layout.Controls.Add(new Label { Text = "Stable ID", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(idBox, 1, 0);
        layout.Controls.Add(new Label { Text = "Display name", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(nameBox, 1, 1);
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(ok); buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 2); layout.SetColumnSpan(buttons, 2);
        dialog.Controls.Add(layout); dialog.AcceptButton = ok; dialog.CancelButton = cancel;
        bool accepted = dialog.ShowDialog(this) == DialogResult.OK;
        chosenId = idBox.Text.Trim();
        name = nameBox.Text.Trim();
        return accepted;
    }

    private bool AskText(string title, string label, string value, out string result)
    {
        using var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false, ClientSize = new Size(360, 115) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2, RowCount = 2 };
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        var box = new TextBox { Text = value, Dock = DockStyle.Fill };
        layout.Controls.Add(box, 1, 0);
        var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.Add(ok); buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 1); layout.SetColumnSpan(buttons, 2);
        dialog.Controls.Add(layout); dialog.AcceptButton = ok; dialog.CancelButton = cancel;
        bool accepted = dialog.ShowDialog(this) == DialogResult.OK;
        result = box.Text;
        return accepted;
    }

    private void ShowError(Exception error) =>
        MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
