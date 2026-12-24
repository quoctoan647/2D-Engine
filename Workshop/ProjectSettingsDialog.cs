using Engine2D.Core;
using Engine2D.Runtime;

namespace Workshop;

/// <summary>Edits the portable project manifest in one validated transaction.</summary>
internal sealed class ProjectSettingsDialog : Form
{
    private readonly ProjectDraft draft;
    private readonly string projectRoot;
    private readonly TabControl pages = new() { Dock = DockStyle.Fill };
    private readonly TextBox projectName = new();
    private readonly ComboBox startupScene = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox assetRoot = new() { ReadOnly = true };
    private readonly NumericUpDown width = Number(320, 7680);
    private readonly NumericUpDown height = Number(200, 4320);
    private readonly TextBox windowTitle = new();
    private readonly CheckBox closeOnEscape = new() { Text = "Close player window with Escape", AutoSize = true };
    private readonly ComboBox backend = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown[] clearColor = [Number(0, 1, 3), Number(0, 1, 3), Number(0, 1, 3), Number(0, 1, 3)];
    private readonly ListBox actions = new() { Dock = DockStyle.Fill };
    private readonly TextBox actionName = new() { Dock = DockStyle.Fill };
    private readonly ListBox bindings = new() { Dock = DockStyle.Fill };
    private readonly TextBox captureKey = new() { Dock = DockStyle.Fill, ReadOnly = true, TabStop = false };
    private readonly Label validation = new() { AutoSize = true, ForeColor = Color.Firebrick };
    private readonly ComboBox mouseButton = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 145 };
    private readonly Button listen = new() { Text = "Add binding...", AutoSize = true };
    private CaptureFilter? captureFilter;
    private readonly Button apply = new() { Text = "Apply", AutoSize = true };
    private readonly Button cancel = new() { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
    private bool capturing;

    public Engine2DWorkspace? SavedWorkspace { get; private set; }
    public bool BrowseAssets { get; private set; }

    public ProjectSettingsDialog(Engine2DWorkspace workspace)
    {
        draft = new ProjectDraft(workspace);
        projectRoot = workspace.RootDirectory;
        Text = "Project Settings";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(650, 500);
        Size = new Size(800, 650);
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimizeBox = false;
        MaximizeBox = true;
        ShowInTaskbar = false;
        KeyPreview = true;

        BuildGeneral();
        BuildWindow();
        BuildGraphics();
        BuildInput();
        LoadDraft();

        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8), WrapContents = false };
        apply.Click += Apply_Click;
        cancel.Click += (_, _) => { BrowseAssets = false; DialogResult = DialogResult.Cancel; Close(); };
        footer.Controls.Add(cancel);
        footer.Controls.Add(apply);

        Controls.Add(pages);
        Controls.Add(footer);
        AcceptButton = apply;
        CancelButton = cancel;
    }

    private void BuildGeneral()
    {
        var page = Page("General");
        AddRow(page, "Project name", projectName);
        AddRow(page, "Startup scene", startupScene);
        var asset = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        asset.Controls.Add(assetRoot);
        var open = new Button { Text = "Browse...", AutoSize = true };
        open.Click += (_, _) => { BrowseAssets = true; DialogResult = DialogResult.Cancel; Close(); };
        asset.Controls.Add(open);
        AddRow(page, "Asset folder", asset);
        page.Controls.Add(new Label { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), Text = "Project changes apply to the manifest. Scene changes remain in the open document." });
    }

    private void BuildWindow()
    {
        var page = Page("Window");
        AddRow(page, "Title", windowTitle);
        AddRow(page, "Width (pixels)", width);
        AddRow(page, "Height (pixels)", height);
        AddRow(page, "", closeOnEscape);
    }

    private void BuildGraphics()
    {
        var page = Page("Graphics");
        backend.Items.AddRange(["Direct3D11", "OpenGL"]);
        AddRow(page, "Renderer", backend);
        for (int i = 0; i < clearColor.Length; i++)
            AddRow(page, $"Clear color {"RGBA"[i]}", clearColor[i]);
    }

    private void BuildInput()
    {
        var page = new TabPage("Input") { Padding = new Padding(8), AutoScroll = true };
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new(SizeType.Percent, 38));
        split.ColumnStyles.Add(new(SizeType.Percent, 62));
        split.RowStyles.Add(new(SizeType.Percent, 100));
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.Controls.Add(actions, 0, 0);
        var actionsButtons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var add = new Button { Text = "Add", AutoSize = true };
        var rename = new Button { Text = "Rename", AutoSize = true };
        var remove = new Button { Text = "Remove", AutoSize = true };
        add.Click += AddAction_Click;
        rename.Click += RenameAction_Click;
        remove.Click += RemoveAction_Click;
        actionsButtons.Controls.AddRange([add, rename, remove]);
        left.Controls.Add(actionsButtons, 0, 1);
        split.Controls.Add(left, 0, 0);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, AutoScroll = true };
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.Controls.Add(new Label { Text = "Action name", AutoSize = true }, 0, 0);
        right.Controls.Add(actionName, 0, 1);
        right.Controls.Add(bindings, 0, 2);
        right.Controls.Add(captureKey, 0, 3);
        right.Controls.Add(listen, 0, 4);
        mouseButton.Items.AddRange(Enum.GetValues<PointerButton2D>().Where(x => x != PointerButton2D.None).Cast<object>().ToArray());
        mouseButton.SelectedIndex = 0;
        var mousePanel = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var addMouse = new Button { Text = "Add mouse binding", AutoSize = true };
        addMouse.Click += (_, _) => { if (mouseButton.SelectedItem is PointerButton2D button) AddCapturedMouse(button); };
        mousePanel.Controls.AddRange([mouseButton, addMouse]);
        right.Controls.Add(mousePanel, 0, 5);
        var bindingButtons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var removeBinding = new Button { Text = "Remove binding", AutoSize = true };
        removeBinding.Click += RemoveBinding_Click;
        bindingButtons.Controls.Add(removeBinding);
        right.Controls.Add(bindingButtons, 0, 6);
        right.Controls.Add(validation, 0, 7);
        split.Controls.Add(right, 1, 0);
        page.Controls.Add(split);
        listen.Click += Listen_Click;
        actions.SelectedIndexChanged += Action_SelectedIndexChanged;
        pages.TabPages.Add(page);
    }

    private void LoadDraft()
    {
        var value = draft.Settings;
        projectName.Text = value.Name;
        startupScene.Items.AddRange(value.Scenes.Select(s => $"{s.Name} ({s.Id})").ToArray());
        startupScene.SelectedIndex = value.Scenes.FindIndex(s => string.Equals(s.Id, value.StartupScene, StringComparison.OrdinalIgnoreCase));
        assetRoot.Text = value.AssetRoot;
        windowTitle.Text = value.Window.Title;
        width.Value = Math.Clamp(value.Window.Width, (int)width.Minimum, (int)width.Maximum);
        height.Value = Math.Clamp(value.Window.Height, (int)height.Minimum, (int)height.Maximum);
        closeOnEscape.Checked = value.Window.CloseOnEscape;
        closeOnEscape.CheckedChanged += (_, _) => ExplainCaptureConflicts();
        backend.SelectedItem = value.Graphics.Backend;
        float[] color = value.Graphics.ClearColor ?? [0, 0, 0, 1];
        for (int i = 0; i < clearColor.Length; i++) clearColor[i].Value = (decimal)Math.Clamp(color[i], 0, 1);
        foreach (string name in value.InputActions.Keys.Order(StringComparer.Ordinal)) actions.Items.Add(name);
        if (actions.Items.Count > 0) actions.SelectedIndex = 0;
    }

    private void Action_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string? name = actions.SelectedItem as string;
        actionName.Text = name ?? "";
        bindings.Items.Clear();
        foreach (string item in BindingLines(name)) bindings.Items.Add(item);
        validation.Text = "";
    }

    private IEnumerable<string> BindingLines(string? name)
    {
        if (name is null || !draft.Settings.InputActions.TryGetValue(name, out var binding)) yield break;
        foreach (var key in binding.Keys) yield return $"Key: {key}";
        foreach (int key in binding.VirtualKeys) yield return $"Virtual key: 0x{key:X2}";
        foreach (var button in binding.PointerButtons) yield return $"Mouse: {button}";
    }

    private void AddAction_Click(object? sender, EventArgs e)
    {
        string name = "newAction";
        for (int i = 2; draft.Settings.InputActions.ContainsKey(name); i++) name = "newAction" + i;
        draft.Settings.InputActions.Add(name, new InputActionBinding2D());
        actions.Items.Add(name);
        actions.SelectedItem = name;
        actionName.SelectAll();
        actionName.Focus();
    }

    private void RenameAction_Click(object? sender, EventArgs e)
    {
        if (actions.SelectedItem is not string oldName) return;
        string next = actionName.Text.Trim();
        if (next.Length == 0 || (draft.Settings.InputActions.ContainsKey(next) && next != oldName))
        { validation.Text = "Enter an unused, nonempty action name."; return; }
        if (HasCodeReference(oldName) && MessageBox.Show(this,
                $"C# scripts in this project reference '{oldName}'. Rename the manifest entry only?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        var binding = draft.Settings.InputActions[oldName];
        draft.Settings.InputActions.Remove(oldName);
        draft.Settings.InputActions[next] = binding;
        int index = actions.SelectedIndex;
        actions.Items[index] = next;
        actions.SelectedItem = next;
        validation.Text = "Scripts that use this name must be updated manually.";
    }

    private void RemoveAction_Click(object? sender, EventArgs e)
    {
        if (actions.SelectedItem is not string name) return;
        string warning = HasCodeReference(name) ? $"C# scripts reference '{name}'. Removing this input action will leave those references unresolved."
            : $"Remove action '{name}'?";
        if (MessageBox.Show(this, warning, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        draft.Settings.InputActions.Remove(name);
        actions.Items.Remove(name);
    }

    private bool HasCodeReference(string name)
    {
        string quoted = "\"" + name.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        string scripts = Path.Combine(projectRoot, "Scripts");
        return Directory.Exists(scripts) && Directory.EnumerateFiles(scripts, "*.cs", SearchOption.AllDirectories)
            .Any(path => File.ReadAllText(path).Contains(quoted, StringComparison.Ordinal));
    }

    private void Listen_Click(object? sender, EventArgs e)
    {
        if (captureFilter is not null) Application.RemoveMessageFilter(captureFilter);
        capturing = true;
        captureKey.Text = "Waiting for a key or mouse button";
        listen.Text = "Listening...";
        captureFilter = new CaptureFilter(CaptureControl, CaptureMouse);
        Application.AddMessageFilter(captureFilter);
    }

    private void CaptureControl(Keys key)
    {
        if (!capturing) return;
        capturing = false;
        listen.Text = "Add binding...";
        if (captureFilter is not null) Application.RemoveMessageFilter(captureFilter);
        captureFilter = null;
        string name = key is >= Keys.D0 and <= Keys.D9 ? $"Digit{(int)key - (int)Keys.D0}" :
            key == Keys.Enter ? "Enter" : key.ToString();
        if (Enum.GetNames<GameKey2D>().Contains(name, StringComparer.OrdinalIgnoreCase) && Enum.TryParse(name, true, out GameKey2D mapped))
        {
            captureKey.Text = $"Key: {mapped}";
            AddCapturedKey(mapped);
        }
        else
        {
            captureKey.Text = $"Virtual key: 0x{(int)key:X2}";
            AddCapturedVirtual((int)key);
        }
        ExplainCaptureConflicts();
    }

    private void CaptureMouse(PointerButton2D button)
    {
        if (!capturing) return;
        capturing = false;
        listen.Text = "Add binding...";
        if (captureFilter is not null) Application.RemoveMessageFilter(captureFilter);
        captureFilter = null;
        captureKey.Text = $"Mouse: {button}";
        AddCapturedMouse(button);
        ExplainCaptureConflicts();
    }

    private void AddCapturedKey(GameKey2D key) => UpdateBinding(current => current with { Keys = current.Keys.Append(key).Distinct().ToArray() });
    private void AddCapturedVirtual(int key) => UpdateBinding(current => current with { VirtualKeys = current.VirtualKeys.Append(key).Distinct().ToArray() });
    private void AddCapturedMouse(PointerButton2D button) => UpdateBinding(current => current with { PointerButtons = current.PointerButtons.Append(button).Distinct().ToArray() });
    private void ExplainCaptureConflicts()
    {
        if (closeOnEscape.Checked && draft.Settings.InputActions.Values.Any(binding =>
                binding.Keys.Any(key => key.ToString().Equals("Escape", StringComparison.OrdinalIgnoreCase)) ||
                binding.VirtualKeys.Contains((int)Keys.Escape)))
        {
            validation.Text = "Escape closes the player when this option is enabled. Disable it to use Escape in game.";
            return;
        }
        if (actions.SelectedItem is string current && draft.Settings.InputActions.Any(pair => pair.Key != current &&
                (pair.Value.Keys.Intersect(draft.Settings.InputActions[current].Keys).Any() ||
                 pair.Value.VirtualKeys.Intersect(draft.Settings.InputActions[current].VirtualKeys).Any() ||
                 pair.Value.PointerButtons.Intersect(draft.Settings.InputActions[current].PointerButtons).Any())))
            validation.Text = "A control is shared with another action. Both actions respond while it is held.";
    }
    private void UpdateBinding(Func<InputActionBinding2D, InputActionBinding2D> update)
    {
        if (actions.SelectedItem is not string name) { validation.Text = "Add or select an action first."; return; }
        var current = draft.Settings.InputActions[name];
        draft.Settings.InputActions[name] = update(current);
        Action_SelectedIndexChanged(null, EventArgs.Empty);
    }

    private void RemoveBinding_Click(object? sender, EventArgs e)
    {
        if (actions.SelectedItem is not string name || bindings.SelectedItem is not string line) return;
        var current = draft.Settings.InputActions[name];
        InputActionBinding2D next = line.StartsWith("Key: ") ? current with { Keys = current.Keys.Where(k => $"Key: {k}" != line).ToArray() }
            : line.StartsWith("Virtual key: ") ? current with { VirtualKeys = current.VirtualKeys.Where(k => $"Virtual key: 0x{k:X2}" != line).ToArray() }
            : current with { PointerButtons = current.PointerButtons.Where(k => $"Mouse: {k}" != line).ToArray() };
        if (next.Keys.Count + next.VirtualKeys.Count + next.PointerButtons.Count == 0)
        { validation.Text = "Each action must keep at least one binding."; return; }
        draft.Settings.InputActions[name] = next;
        Action_SelectedIndexChanged(null, EventArgs.Empty);
    }

    private void Apply_Click(object? sender, EventArgs e)
    {
        try
        {
            draft.Settings.Name = projectName.Text.Trim();
            draft.Settings.StartupScene = draft.Settings.Scenes[startupScene.SelectedIndex].Id;
            draft.Settings.Window.Title = windowTitle.Text.Trim();
            draft.Settings.Window.Width = (int)width.Value;
            draft.Settings.Window.Height = (int)height.Value;
            draft.Settings.Window.CloseOnEscape = closeOnEscape.Checked;
            draft.Settings.Graphics.Backend = backend.SelectedItem as string ?? "";
            draft.Settings.Graphics.ClearColor = clearColor.Select(value => (float)value.Value).ToArray();
            SavedWorkspace = draft.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or ArgumentException)
        {
            validation.Text = error.Message;
            pages.SelectedTab = pages.TabPages[0];
            MessageBox.Show(this, error.Message, "Project settings were not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private TabPage Page(string title)
    {
        var page = new TabPage(title) { Padding = new Padding(16), AutoScroll = true };
        var table = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(4) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.Controls.Add(table);
        pages.TabPages.Add(page);
        return page;
    }

    private static void AddRow(TabPage page, string label, Control control)
    {
        var table = (TableLayoutPanel)page.Controls[0];
        int row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(4, 9, 8, 8) }, 0, row);
        control.Dock = control is NumericUpDown ? DockStyle.Left : DockStyle.Fill;
        control.Margin = new Padding(4, 5, 4, 5);
        table.Controls.Add(control, 1, row);
    }

    private static NumericUpDown Number(decimal min, decimal max, int decimals = 0) =>
        new() { Minimum = min, Maximum = max, DecimalPlaces = decimals, Increment = decimals == 0 ? 1 : .01m, ThousandsSeparator = false, Width = 145 };

    protected override void Dispose(bool disposing)
    {
        if (disposing && captureFilter is not null) Application.RemoveMessageFilter(captureFilter);
        base.Dispose(disposing);
    }

    private sealed class CaptureFilter(Action<Keys> key, Action<PointerButton2D> mouse) : IMessageFilter
    {
        public bool PreFilterMessage(ref Message message)
        {
            if (message.Msg is 0x0100 or 0x0104)
            {
                Keys value = (Keys)(int)message.WParam;
                if ((int)value is < 1 or > 254) return true;
                key(value);
                return true;
            }
            PointerButton2D? button = message.Msg switch
            {
                0x0201 => PointerButton2D.Left,
                0x0204 => PointerButton2D.Right,
                0x0207 => PointerButton2D.Middle,
                _ => null
            };
            if (button is null) return false;
            mouse(button.Value);
            return true;
        }
    }
}
