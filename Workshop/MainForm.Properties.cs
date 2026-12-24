using Engine2D.Core;

namespace Workshop;

public partial class MainForm
{
    private readonly ScriptMetadataService scriptMetadata = new();
    private static readonly HashSet<string> trustedPropertyProjects = new(StringComparer.OrdinalIgnoreCase);
    private bool editingProperties;

    /// <summary>Open the editor for exported [SceneProperty] values of the attached script.</summary>
    private async void EditScriptProperties(object? sender, EventArgs e)
    {
        if (busy || editingProperties || doc is null || doc.SelectedScript is not { } binding)
            return;
        if (HasPendingEdits(doc))
        {
            output.Text = "Apply the Inspector changes before editing script properties.";
            return;
        }

        editingProperties = true;
        EditorSession session = doc;
        string? selectedId = session.SelectedId;
        string project = Path.GetFullPath(session.Workspace.RootDirectory);
        string trustKey = Path.TrimEndingDirectorySeparator(project);
        if (!trustedPropertyProjects.Contains(trustKey) &&
            MessageBox.Show(this,
                $"Script properties require compiling and loading the attached project assembly in an isolated metadata process. This can run build steps, script constructors and property getters.\r\n\r\n{project}\r\n\r\nContinue only if you trust this project.",
                "Trust this game project?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            editingProperties = false;
            return;
        }

        trustedPropertyProjects.Add(trustKey);
        Control[] locked = [];
        bool isLocked = false;
        try
        {
            locked = LockEditor();
            isLocked = true;
            output.Text = "Reading script properties from the Debug build...";
            ScriptMetadataResult metadata = await scriptMetadata.GetAsync(session.Workspace.RootDirectory);
            UnlockEditor(locked);
            isLocked = false;
            if (IsDisposed || !ReferenceEquals(doc, session) || session.SelectedId != selectedId) return;
            if (metadata.Diagnostics.Count > 0)
            {
                output.Text = string.Join(Environment.NewLine, metadata.Diagnostics);
                MessageBox.Show(this, "The game scripts could not be compiled. Details are in Output.",
                    "Script properties unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ScriptMetadataEntry? entry = metadata.Scripts.SingleOrDefault(script =>
                script.TypeId == binding.TypeId && script.IsScene == (selectedId is null));
            if (entry is null)
            {
                output.Text = $"The attached script '{binding.TypeId}' is missing from the compiled project. Refresh Scripts after fixing the source.";
                return;
            }
            ScriptEntry? source = BoundScript;
            if (source is not null && !entry.RelativePath.StartsWith("Engine2D built-in:", StringComparison.Ordinal) &&
                !string.Equals(entry.RelativePath, source.RelativePath, StringComparison.OrdinalIgnoreCase))
            {
                output.Text = $"The compiled source for '{binding.TypeId}' changed. Refresh Scripts and try again.";
                return;
            }
            if (entry.Properties.Count == 0)
            {
                output.Text = $"{entry.ClassName} does not export any [SceneProperty] values.";
                MessageBox.Show(this, $"{entry.ClassName} has no editable [SceneProperty] properties.",
                    "No script properties", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            output.Text = $"Loaded {entry.Properties.Count} properties for {entry.ClassName}.";
            using var dialog = new ScriptPropertiesDialog(entry.ClassName, entry.Properties, binding.Properties,
                session.Workspace.Settings, session.Scene, session.Workspace.AssetRootPath);
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Values is not { } values) return;
            if (!ReferenceEquals(doc, session) || session.SelectedId != selectedId ||
                session.SelectedScript?.TypeId != entry.TypeId) return;

            locked = LockEditor();
            isLocked = true;
            IReadOnlyList<string> errors;
            try
            {
                errors = await scriptMetadata.ValidateAsync(
                    session.Workspace.RootDirectory, entry.TypeId, entry.IsScene, values);
            }
            finally
            {
                UnlockEditor(locked);
                isLocked = false;
            }
            if (errors.Count > 0)
            {
                output.Text = string.Join(Environment.NewLine, errors);
                MessageBox.Show(this, output.Text, "Invalid script properties",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            session.SetScriptProperties(values);
            btnUndo.Enabled = session.CanUndo;
            btnRedo.Enabled = session.CanRedo;
            output.Text = $"Applied {values.Count} script property override(s) to {entry.ClassName}. Save to write the scene.";
            RefreshPreview();
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
            {
                output.Text = exception.Message;
                MessageBox.Show(this, exception.Message, "Cannot edit script properties",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            if (isLocked && !IsDisposed) UnlockEditor(locked);
            editingProperties = false;
        }
    }

}
