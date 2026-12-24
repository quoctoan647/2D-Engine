using System.Drawing;
using System.IO;

namespace Workshop;

/// <summary>Project-scoped image browser and reference-aware asset actions.</summary>
internal sealed class AssetBrowserDialog : Form
{
    private readonly EditorSession document;
    private readonly AssetLibrary library;
    private readonly TreeView folders = new() { Dock = DockStyle.Fill, HideSelection = false, ShowLines = false, FullRowSelect = true };
    private readonly TextBox search = new() { PlaceholderText = "Search assets", Width = 210 };
    private readonly ListView files = new() { View = View.Details, FullRowSelect = true, HideSelection = false };
    private readonly ImageList thumbnails = new() { ImageSize = new Size(72, 56), ColorDepth = ColorDepth.Depth32Bit };
    private readonly ImageList smallImages = new() { ImageSize = new Size(20, 20), ColorDepth = ColorDepth.Depth32Bit };
    private readonly PictureBox preview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(28, 31, 36) };
    private readonly ListBox references = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly Label details = new() { Dock = DockStyle.Top, Height = 48, AutoEllipsis = true };
    private readonly Button use = new() { Text = "Use selected", AutoSize = true };
    private string? selection;
    private Image? image;
    private Label? breadcrumb;
    private Button? modeButton;

    public AssetBrowserDialog(EditorSession session)
    {
        document = session;
        library = new AssetLibrary(session);
        Text = "Project Assets";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(780, 480);
        Size = new Size(1040, 650);
        folders.AfterSelect += (_, _) => { RefreshBreadcrumb(); RefreshFiles(); };
        BuildFolderTree();

        files.Columns.Add("Name", 240);
        files.Columns.Add("Type", 85);
        files.Columns.Add("Size", 95);
        files.Columns.Add("References", 90);
        files.LargeImageList = thumbnails;
        files.SmallImageList = smallImages;
        files.Dock = DockStyle.Fill;
        files.SelectedIndexChanged += (_, _) => SelectFile();
        files.DoubleClick += (_, _) => UseSelected();
        search.TextChanged += (_, _) => RefreshFiles();

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6), WrapContents = true };
        breadcrumb = new Label { Text = library.AssetRoot, AutoSize = true, Padding = new Padding(3, 7, 3, 0), Width = 260, AutoEllipsis = true };
        top.Controls.Add(breadcrumb);
        top.Controls.Add(search);
        var refresh = Button("Refresh", RefreshFolders);
        modeButton = Button("Thumbnails", () =>
        {
            files.View = files.View == View.Details ? View.LargeIcon : View.Details;
            files.Columns[0].Width = files.View == View.Details ? 240 : 0;
            modeButton!.Text = files.View == View.Details ? "Thumbnails" : "List";
        });
        var import = Button("Import PNG...", Import);
        var relink = Button("Relink missing...", RelinkMissing);
        var replace = Button("Replace PNG...", ReplaceSelected);
        var changeRoot = Button("Asset root...", ChangeAssetRoot);
        top.Controls.Add(modeButton); top.Controls.Add(refresh); top.Controls.Add(Button("New folder...", NewFolder));
        top.Controls.Add(import); top.Controls.Add(relink); top.Controls.Add(replace);
        changeRoot.Dock = DockStyle.Bottom;

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(6) };
        split.ColumnStyles.Add(new(SizeType.Percent, 19));
        split.ColumnStyles.Add(new(SizeType.Percent, 49));
        split.ColumnStyles.Add(new(SizeType.Percent, 32));
        split.RowStyles.Add(new(SizeType.Percent, 100));
        var directoryPanel = new Panel { Dock = DockStyle.Fill };
        directoryPanel.Controls.Add(folders);
        directoryPanel.Controls.Add(changeRoot);
        split.Controls.Add(directoryPanel, 0, 0);
        split.Controls.Add(files, 1, 0);
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        right.RowStyles.Add(new(SizeType.Percent, 65));
        right.RowStyles.Add(new(SizeType.AutoSize));
        right.RowStyles.Add(new(SizeType.Percent, 35));
        right.Controls.Add(preview, 0, 0);
        right.Controls.Add(details, 0, 1);
        right.Controls.Add(references, 0, 2);
        split.Controls.Add(right, 2, 0);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
        use.Enabled = false;
        use.Click += (_, _) => UseSelected();
        actions.Controls.Add(Button("Close", () => DialogResult = DialogResult.Cancel));
        actions.Controls.Add(use);
        var clear = Button("Clear sprite", () => { SelectedAsset = ""; DialogResult = DialogResult.OK; });
        clear.Enabled = session.Selected?.Sprite != null;
        actions.Controls.Add(clear);
        actions.Controls.Add(Button("Delete", DeleteSelected));
        actions.Controls.Add(Button("Move / Rename...", MoveSelected));
        actions.Controls.Add(Button("Find References", FindReferences));
        Controls.Add(split); Controls.Add(actions); Controls.Add(top);
        AcceptButton = use;
        RefreshBreadcrumb();
        RefreshFiles();
    }

    public bool ReloadRequired { get; private set; }
    public string? SelectedAsset { get; private set; }

    private static Button Button(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 28, Margin = new Padding(3) };
        button.Click += (_, _) =>
        {
            try { action(); }
            catch (Exception error) { MessageBox.Show(button.FindForm(), error.Message, "Project Assets", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        return button;
    }

    private string? CurrentFolder => folders.SelectedNode?.Tag as string;

    private void BuildFolderTree()
    {
        folders.BeginUpdate();
        folders.Nodes.Clear();
        var root = new TreeNode(Path.GetFileName(library.AssetRoot)) { Tag = null };
        folders.Nodes.Add(root);
        if (Directory.Exists(library.AssetRoot))
            AddFolders(root, library.AssetRoot, Path.GetRelativePath(document.Workspace.RootDirectory, library.AssetRoot).Replace('\\', '/'));
        root.Expand();
        folders.SelectedNode = root;
        folders.EndUpdate();
    }

    private static void AddFolders(TreeNode parent, string absolute, string relative)
    {
        foreach (string child in Directory.GetDirectories(absolute).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) != 0) continue;
            string path = Path.Combine(relative, Path.GetFileName(child)).Replace('\\', '/');
            var node = new TreeNode(Path.GetFileName(child)) { Tag = path };
            parent.Nodes.Add(node);
            AddFolders(node, child, path);
        }
    }

    private void RefreshBreadcrumb()
    {
        if (breadcrumb is not null)
            breadcrumb.Text = (CurrentFolder ?? document.Workspace.Settings.AssetRoot).Replace("/", "  ›  ");
    }

    private void RefreshFiles()
    {
        files.BeginUpdate();
        try { PopulateFiles(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            details.Text = error.Message;
            use.Enabled = false;
        }
        finally { files.EndUpdate(); }
    }

    private void PopulateFiles()
    {
        selection = null;
        thumbnails.Images.Clear();
        smallImages.Images.Clear();
        files.Items.Clear();
        var index = library.ReferenceIndex();
        foreach (AssetRecord record in library.ListAssets(CurrentFolder, search.Text))
        {
            string path = record.RelativePath;
            string full = Path.Combine(document.Workspace.RootDirectory, path.Replace('/', Path.DirectorySeparatorChar));
            long length = record.Exists && File.Exists(full) ? new FileInfo(full).Length : 0;
            int count = index[path].Count();
            var row = new ListViewItem(Path.GetFileName(path)) { Tag = path };
            row.SubItems.Add(record.Exists ? record.IsImage ? "PNG image" : "File" : "Missing");
            row.SubItems.Add(record.Exists ? $"{length / 1024.0:0.0} KB" : "");
            row.SubItems.Add(count.ToString());
            if (record.IsImage && record.Exists)
            {
                try
                {
                    using var stream = File.OpenRead(full);
                    using var decoded = Image.FromStream(stream);
                    thumbnails.Images.Add(path, new Bitmap(decoded, thumbnails.ImageSize));
                    smallImages.Images.Add(path, new Bitmap(decoded, smallImages.ImageSize));
                    row.ImageKey = path;
                }
                catch (Exception ex) when (ex is IOException or ArgumentException) { }
            }
            files.Items.Add(row);
        }
        ShowSelection();
    }

    private void SelectFile()
    {
        selection = files.SelectedItems.Count == 1 ? files.SelectedItems[0].Tag as string : null;
        ShowSelection();
    }

    private void ShowSelection()
    {
        use.Enabled = selection is not null && document.Selected != null;
        references.Items.Clear();
        details.Text = selection ?? "Select an asset to preview it and inspect scene references.";
        image?.Dispose(); image = null; preview.Image = null;
        if (selection is not { } path) return;
        var refs = library.FindReferences(path);
        foreach (AssetReference reference in refs)
            references.Items.Add($"{reference.SceneId}  ·  {reference.OwnerName}{(reference.InDirtyDocument ? "  (unsaved editor)" : "")}");
        details.Text = refs.Count == 0 ? path : $"{path}   ·   {refs.Count} reference(s)";
        string full = Path.Combine(document.Workspace.RootDirectory, path.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            try { using var stream = File.OpenRead(full); using var src = Image.FromStream(stream); image = new Bitmap(src); preview.Image = image; }
            catch (Exception ex) when (ex is IOException or ArgumentException) { details.Text += $"   ·   {ex.Message}"; }
        }
    }

    private void FindReferences()
    {
        if (selection is null) return;
        references.Items.Clear();
        foreach (AssetReference reference in library.FindReferences(selection))
            references.Items.Add($"{reference.ScenePath}  ·  {reference.OwnerName} [{reference.OwnerId}]");
        if (references.Items.Count == 0) references.Items.Add("No scene references.");
    }

    private void UseSelected()
    {
        if (!use.Enabled || selection is null) return;
        SelectedAsset = selection;
        DialogResult = DialogResult.OK;
    }

    private void MoveSelected()
    {
        if (selection is not { } old) return;
        using var dialog = new AssetPathDialog(document.Workspace.RootDirectory, library.AssetRoot, "Move or rename asset", old);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        string destination = dialog.RelativePath;
        var plan = library.PreviewMove(old, destination);
        string affected = string.Join(Environment.NewLine, plan.AffectedScenes);
        string warnings = plan.Warnings.Count == 0 ? "" : $"{Environment.NewLine}{string.Join(Environment.NewLine, plan.Warnings)}";
        if (MessageBox.Show(this, $"Move {plan.SourcePath} to {plan.DestinationPath}?{Environment.NewLine}{Environment.NewLine}" +
                $"{plan.References.Count} reference(s), {plan.AffectedScenes.Count} scene(s).{Environment.NewLine}{affected}{warnings}",
                "Confirm asset move", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
        library.Move(old, destination);
        ReloadRequired = true;
        RefreshFolders();
        RefreshFiles();
    }

    private void DeleteSelected()
    {
        if (selection is not { } path) return;
        var refs = library.FindReferences(path);
        if (refs.Count != 0)
        {
            MessageBox.Show(this, $"This asset is used in {refs.Count} scene reference(s). Move or relink it first.",
                "Asset in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            FindReferences();
            return;
        }
        if (MessageBox.Show(this, $"Delete {path}?", "Delete asset", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning) != DialogResult.OK) return;
        library.Delete(path);
        ReloadRequired = true;
        RefreshFiles();
    }

    private void RelinkMissing()
    {
        var missingPaths = AssetLibrary.InspectRepair(document.Workspace.RootDirectory)
            .Where(item => item.Kind == RepairKind.MissingAsset).Select(item => item.MissingPath)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (missingPaths.Length == 0)
        {
            MessageBox.Show(this, "No missing sprite assets were found.", "Relink", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new RelinkAssetDialog(missingPaths, document.Workspace.RootDirectory, library.AssetRoot);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.MissingPath is null || dialog.ReplacementPath is null) return;
        library.RelinkReferences(dialog.MissingPath, dialog.ReplacementPath);
        ReloadRequired = true;
        RefreshFolders();
        RefreshFiles();
    }

    private void RefreshFolders()
    {
        BuildFolderTree();
    }

    private void ReplaceSelected()
    {
        if (selection is null) return;
        using var picker = new OpenFileDialog { Title = "Choose existing replacement asset", Filter = "PNG images (*.png)|*.png", InitialDirectory = library.AssetRoot };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        string replacement = Path.GetFileName(picker.FileName);
        var refs = library.FindReferences(selection);
        if (MessageBox.Show(this, $"Overwrite {selection} with the image from {replacement}?{Environment.NewLine}{Environment.NewLine}" +
                string.Join(Environment.NewLine, refs.Select(item => $"{item.SceneId} · {item.OwnerName}")),
                "Confirm replacement", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
        library.ReplaceFile(selection, picker.FileName);
        ReloadRequired = true;
        RefreshFiles();
    }

    private void ChangeAssetRoot()
    {
        string current = Path.GetRelativePath(document.Workspace.RootDirectory, library.AssetRoot).Replace('\\', '/');
        using var dialog = new AssetRootDialog(current);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        AssetRootPreview preview;
        try { preview = library.PreviewAssetRoot(dialog.Destination); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        { MessageBox.Show(this, ex.Message, "Asset root preview", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        string references = string.Join(Environment.NewLine, preview.References.Select(item => $"{item.SceneId} · {item.OwnerName}"));
        string warnings = preview.Warnings.Count == 0 ? "" : $"{Environment.NewLine}{string.Join(Environment.NewLine, preview.Warnings)}";
        if (MessageBox.Show(this, $"Move the asset folder and update the project manifest?{Environment.NewLine}{Environment.NewLine}" +
                $"{preview.CurrentRoot} → {preview.DestinationRoot}{Environment.NewLine}{preview.FileCount} file(s), {preview.References.Count} reference(s)." +
                $"{Environment.NewLine}{references}{warnings}", "Confirm asset root change",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
        try
        {
            library.ChangeAssetRoot(dialog.Destination);
            ReloadRequired = true;
            Close();
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        { MessageBox.Show(this, ex.Message, "Asset root change failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Import()
    {
        using var picker = new OpenFileDialog { Filter = "PNG images (*.png)|*.png", Title = "Import PNG images", Multiselect = true };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        string? path = null;
        List<string> failures = [];
        foreach (string file in picker.FileNames)
        {
            try { path = library.Import(CurrentFolder, file); }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
            { failures.Add($"{Path.GetFileName(file)} — {error.Message}"); }
        }
        search.Clear();
        RefreshFiles();
        var item = files.Items.Cast<ListViewItem>().FirstOrDefault(i => (string?)i.Tag == path);
        if (item != null) { item.Selected = true; item.EnsureVisible(); }
        if (failures.Count > 0)
            MessageBox.Show(this, string.Join(Environment.NewLine, failures), "Skipped images", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void NewFolder()
    {
        using var dialog = new Form { Text = "New asset folder" };
        var fields = new FormFields(dialog);
        var name = fields.Add("Folder name", new TextBox());
        string? path = null;
        fields.Finish("The folder will be created under the current selection.", "Create",
            () => path = library.CreateFolder(CurrentFolder, name.Text.Trim()));
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        var parent = folders.SelectedNode ?? folders.Nodes[0];
        var added = parent.Nodes.Add(name.Text.Trim());
        added.Tag = path;
        folders.SelectedNode = added;
        folders.SelectedNode.EnsureVisible();
        RefreshBreadcrumb();
        RefreshFiles();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { image?.Dispose(); thumbnails.Dispose(); smallImages.Dispose(); }
        base.Dispose(disposing);
    }
}

internal sealed class AssetRootDialog : Form
{
    private readonly TextBox path = new() { Dock = DockStyle.Top };
    public string Destination => path.Text.Trim();
    public AssetRootDialog(string current)
    {
        Text = "Change asset root"; StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MinimizeBox = MaximizeBox = false;
        Width = 540; Height = 150;
        path.Text = current;
        var ok = new Button { Text = "Preview", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var row = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, FlowDirection = FlowDirection.RightToLeft };
        row.Controls.Add(cancel); row.Controls.Add(ok);
        Controls.Add(path);
        Controls.Add(new Label { Text = "Project-relative folder under Assets", Dock = DockStyle.Top, Height = 25 });
        Controls.Add(row); AcceptButton = ok; CancelButton = cancel;
    }
}

internal sealed class AssetPathDialog : Form
{
    private readonly TextBox name = new() { Dock = DockStyle.Top };
    private readonly ComboBox folder = new() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
    public string RelativePath => Path.Combine(folder.SelectedItem!.ToString()!, name.Text.Trim()).Replace('\\', '/');
    public AssetPathDialog(string projectRoot, string assetRoot, string title, string value)
    {
        Text = title; StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = MaximizeBox = false; Width = 470; Height = 220;

        string valuePath = Path.GetFullPath(Path.Combine(projectRoot, value.Replace('/', Path.DirectorySeparatorChar)));
        string projectRelative = Path.GetRelativePath(projectRoot, valuePath).Replace('\\', '/');
        string sourceFolder = Path.GetDirectoryName(projectRelative)?.Replace('\\', '/') ?? "Assets";
        string fileName = Path.GetFileName(projectRelative);
        string rootName = Path.GetRelativePath(projectRoot, assetRoot).Replace('\\', '/');
        folder.Items.Add(rootName);
        AddFolderPaths(folder.Items, assetRoot, projectRoot);
        folder.SelectedItem = folder.Items.Contains(sourceFolder) ? sourceFolder : rootName;
        name.Text = fileName;
        var ok = new Button { Text = "Move", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var row = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, FlowDirection = FlowDirection.RightToLeft };
        row.Controls.Add(cancel); row.Controls.Add(ok);
        Controls.Add(name); Controls.Add(new Label { Text = "File name", Dock = DockStyle.Top, Height = 25 });
        Controls.Add(folder); Controls.Add(new Label { Text = "Folder", Dock = DockStyle.Top, Height = 25 }); Controls.Add(row);
        AcceptButton = ok; CancelButton = cancel;
    }

    private static void AddFolderPaths(ComboBox.ObjectCollection items, string current, string projectRoot)
    {
        foreach (string child in Directory.GetDirectories(current).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) != 0) continue;
            items.Add(Path.GetRelativePath(projectRoot, child).Replace('\\', '/'));
            AddFolderPaths(items, child, projectRoot);
        }
    }
}

internal sealed class RelinkAssetDialog : Form
{
    private readonly ComboBox missing = new() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox replacement = new() { Dock = DockStyle.Top, ReadOnly = true };
    public string? MissingPath => missing.SelectedItem as string;
    public string? ReplacementPath { get; private set; }

    public RelinkAssetDialog(IEnumerable<string> missingPaths, string projectRoot, string assetRoot)
    {
        Text = "Relink missing sprite"; StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MinimizeBox = MaximizeBox = false; Width = 570; Height = 200;
        foreach (string path in missingPaths) missing.Items.Add(path);
        if (missing.Items.Count > 0) missing.SelectedIndex = 0;
        var browse = new Button { Text = "Choose replacement PNG...", AutoSize = true };
        browse.Click += (_, _) =>
        {
            using var picker = new OpenFileDialog { Filter = "PNG images (*.png)|*.png", InitialDirectory = assetRoot };
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            string chosen = Path.GetFullPath(picker.FileName);
            string prefix = Path.GetFullPath(assetRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!chosen.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Choose an image inside the configured asset root.", "Outside asset root",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ReplacementPath = Path.GetRelativePath(projectRoot, chosen).Replace('\\', '/');
            replacement.Text = ReplacementPath;
        };
        var ok = new Button { Text = "Relink", DialogResult = DialogResult.OK, AutoSize = true };
        ok.Enabled = false;
        replacement.TextChanged += (_, _) => ok.Enabled = ReplacementPath is not null;
        browse.Click += (_, _) => ok.Enabled = ReplacementPath is not null;
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var row = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, FlowDirection = FlowDirection.RightToLeft };
        row.Controls.Add(cancel); row.Controls.Add(ok); row.Controls.Add(browse);
        Controls.Add(replacement); Controls.Add(new Label { Text = "Replacement asset", Dock = DockStyle.Top, Height = 24 });
        Controls.Add(missing); Controls.Add(new Label { Text = "Missing asset path", Dock = DockStyle.Top, Height = 24 });
        Controls.Add(row); AcceptButton = ok; CancelButton = cancel;
    }
}
