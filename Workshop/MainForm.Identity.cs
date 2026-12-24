namespace Workshop;

public partial class MainForm
{
    private void btnGroups_Click(object? sender, EventArgs e)
    {
        if (busy || doc == null || !ReadyForInspector()) return;
        using var dialog = new EntityGroupsDialog(doc);
        if (dialog.ShowDialog(this) == DialogResult.OK) BindTree();
    }

    private async void btnRenameId_Click(object? sender, EventArgs e)
    {
        if (busy || doc?.Selected is not { } item || !ReadyForInspector()) return;
        var session = doc;
        string oldId = item.Id;
        using var dialog = new Form { Text = $"Rename ID · {item.Name}" };
        var fields = new FormFields(dialog);
        dialog.ClientSize = new Size(510, 230);
        var id = fields.Add("Entity ID", new TextBox { Text = oldId });
        fields.Finish("Updates hierarchy, cameras and declared entity references in this scene. Review literal IDs in custom C# separately. Save after renaming.", "Rename", () =>
        {
            if (string.IsNullOrWhiteSpace(id.Text) || id.Text.Trim() != id.Text || id.Text.Any(char.IsControl))
                throw new ArgumentException("Enter a nonempty ID without surrounding spaces or control characters.");
            if (session.Scene.Entities.Any(e => e != item && e.Id == id.Text))
                throw new ArgumentException("This ID is already in use in the scene.");
        });
        if (dialog.ShowDialog(this) != DialogResult.OK || id.Text == oldId) return;

        try
        {
            IReadOnlyList<ScriptMetadataEntry> scripts = [];
            if (session.Scene.Script != null || session.Scene.Entities.Any(e => e.Script != null))
            {
                if (!TrustScriptMetadata(session.Workspace.RootDirectory)) return;
                var locked = LockEditor();
                try
                {
                    output.Text = "Checking script references before renaming...";
                    var metadata = await scriptMetadata.GetAsync(session.Workspace.RootDirectory);
                    if (metadata.Diagnostics.Count != 0)
                        throw new InvalidOperationException(string.Join(Environment.NewLine, metadata.Diagnostics));
                    scripts = metadata.Scripts;
                }
                finally { UnlockEditor(locked); }
            }
            if (doc != session || session.Selected != item || item.Id != oldId) return;
            session.RenameSelected(id.Text, scripts);
            BindTree();
            output.Text = $"Renamed {oldId} to {id.Text}. Save to write this scene. Review C# literals separately.";
        }
        catch (Exception error) { output.Text = error.Message; }
    }
}
