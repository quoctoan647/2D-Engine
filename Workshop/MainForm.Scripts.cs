namespace Workshop;

public partial class MainForm
{
    private void ImportScript_Click(object? sender, EventArgs e)
    {
        if (busy || doc == null) return;
        using var file = new OpenFileDialog { Title = "Import a trusted gameplay script", Filter = "C# script|*.cs" };
        if (file.ShowDialog(this) != DialogResult.OK) return;
        TryEdit(() =>
        {
            var root = doc.Workspace.RootDirectory;
            var path = ScriptImporter.Import(root, file.FileName);
            scriptMetadata.Invalidate(root);
            RefreshScripts();
            listScripts.SelectedItem = path;
            output.Text = $"Imported {path}. Select an entity or the scene root and choose Add Script.";
        });
    }

    private ScriptCatalog? catalog;
    private bool openingSource;

    private ScriptEntry? BoundScript => doc?.SelectedScript is { } script
        ? catalog?.Scripts.SingleOrDefault(s => s.TypeId == script.TypeId && s.IsScene == (doc.SelectedId is null))
        : null;

    private void RefreshScripts()
    {
        if (doc is null || busy) return;
        btnCreateScript.Enabled = btnRefreshScripts.Enabled = listScripts.Enabled = true;
        catalog = null;
        listScripts.Items.Clear();
        try
        {
            catalog = ScriptCatalog.Scan(doc.Workspace.RootDirectory);
            listScripts.Items.AddRange(catalog.Files.ToArray());
            if (catalog.Errors.Count > 0)
                output.AppendText("\r\n" + string.Join("\r\n", catalog.Errors));
        }
        catch (Exception ex)
        {
            output.AppendText($"\r\nCannot read scripts. {ex.Message}");
        }
        ShowScriptBinding();
    }

    private void ShowScriptBinding()
    {
        if (doc is null) return;
        bool scene = doc.SelectedId is null;
        string target = scene ? "Scene Script" : "Entity Script";
        var bound = BoundScript;
        string? id = doc.SelectedScript?.TypeId;
        lblBinding.Text = id is null ? $"{target} · None" :
            bound is null ? $"{target} · Missing {id}" : $"{target} · {id}";
        cameraHelp.SetToolTip(lblBinding, bound?.RelativePath ?? lblBinding.Text);
        cmbScript.Items.Clear();
        if (catalog != null)
            foreach (var entry in catalog.Scripts.Where(s => s.IsScene == scene))
                cmbScript.Items.Add(entry);
        cmbScript.SelectedItem = bound;
        cmbScript.Enabled = cmbScript.Items.Count > 0;
        btnEditScript.Enabled = bound is { IsBuiltIn: false };
        btnProperties.Enabled = bound != null;
        btnRemoveScript.Enabled = id != null;
        btnAttachScript.Text = id is null ? "Add Script" : "Replace Script";
        if (bound is { IsBuiltIn: false }) listScripts.SelectedItem = bound.RelativePath;
        else listScripts.ClearSelected();
        UpdateScriptButtons();
    }

    private void UpdateScriptButtons()
    {
        btnAttachScript.Enabled = !busy && doc != null && cmbScript.SelectedItem is ScriptEntry selected &&
            selected.TypeId != doc.SelectedScript?.TypeId;
    }

    private void ChangeScript(ScriptEntry? entry)
    {
        if (busy || doc is null) return;
        if (HasPendingEdits(doc))
        {
            output.Text = "Apply Inspector changes before changing the script.";
            return;
        }
        if (entry != null)
        {
            RefreshScripts();
            if (catalog is null || !catalog.Scripts.Contains(entry))
            {
                output.AppendText("\r\nScript changed or unavailable. Select a script again.");
                return;
            }
        }
        if (doc.SelectedScript is { } current)
        {
            string action = entry is null ? "Remove" : "Replace";
            if (MessageBox.Show(this, $"{action} '{current.TypeId}' on {doc.Selected?.Name ?? doc.Scene.Name}?\r\n" +
                "This clears its property values. The C# file stays in the project.",
                $"{action} Script", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        }
        Change(session =>
        {
            session.SetScript(entry);
            string change = entry is null ? "Removed script" : $"Attached {entry.TypeId}";
            output.Text = $"{change} · {session.Selected?.Name ?? session.Scene.Name}. Save to write the scene.";
        });
    }

    private async Task CreateScriptAsync()
    {
        if (busy || doc is null || openingSource) return;
        using var dialog = new CreateScriptDialog(doc.SelectedId is null);
        while (dialog.ShowDialog(this) == DialogResult.OK)
        {
            ScriptEntry entry;
            try
            {
                entry = ScriptCatalog.Scan(doc.Workspace.RootDirectory).Create(dialog.ClassName, dialog.TypeId, dialog.IsScene);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Cannot create script", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                continue;
            }
            output.Text = $"Created {entry.RelativePath}. Select {(entry.IsScene ? "the scene root" : "an entity")} and choose Add Script or Replace Script.";
            RefreshScripts();
            listScripts.SelectedItem = entry.RelativePath;
            if (entry.IsScene == (doc.SelectedId is null)) cmbScript.SelectedItem = entry;
            await OpenSourceAsync(entry.RelativePath);
            return;
        }
    }

    private async Task OpenSourceAsync(string? relativePath, int line = 1, int column = 1)
    {
        if (doc is null || busy || openingSource || relativePath is null) return;
        var session = doc;
        openingSource = true;
        UseWaitCursor = true;
        try
        {
            await VisualStudioLauncher.OpenAsync(session.Workspace.RootDirectory, relativePath, line, column);
        }
        catch (Exception ex)
        {
            if (!IsDisposed && doc == session) output.AppendText($"\r\nCannot open {relativePath}. {ex.Message}");
        }
        finally
        {
            openingSource = false;
            if (!IsDisposed) UseWaitCursor = false;
        }
    }
}
