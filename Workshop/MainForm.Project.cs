using Engine2D.Core;
using Engine2D.Graphics;
using Engine2D.Runtime;

namespace Workshop;

public partial class MainForm
{
    // Only search the editor installation, never the project being opened.
    private static string EngineRoot
    {
        get
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
                if (File.Exists(ProjectLauncher.FindCli(dir.FullName))) return dir.FullName;
            return AppContext.BaseDirectory;
        }
    }

    private void FileMenu_Opening(object? sender, EventArgs e)
    {
        enginePath.ToolTipText = ProjectLauncher.GetCliPath(EngineRoot);
        foreach (var item in recentMenu.DropDownItems.Cast<ToolStripItem>().ToArray()) item.Dispose();
        foreach (string root in ProjectLauncher.GetRecentProjects())
        {
            bool missing = !File.Exists(Path.Combine(root, Engine2DWorkspace.ManifestName));
            recentMenu.DropDownItems.Add(root.Replace("&", "&&") + (missing ? " (locate...)" : ""), null, (_, _) =>
            {
                if (missing) btnOpen.PerformClick();
                else OpenProject(root);
            });
        }
        recentMenu.Enabled = recentMenu.DropDownItems.Count > 0;
    }

    private void EnginePath_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select the trusted Engine2D CLI project",
            FileName = ProjectLauncher.GetCliPath(EngineRoot),
            Filter = "Engine2D CLI|Engine2D.Cli.csproj"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        ProjectLauncher.SetCliPath(dialog.FileName);
        output.Text = $"Engine CLI · {dialog.FileName}";
    });

    private void NewProject_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        if (busy || !CanSwitch()) return;
        using var dialog = new NewProjectDialog(EngineRoot);
        if (dialog.ShowDialog(this) == DialogResult.OK && dialog.CreatedProjectPath is { } folder)
            OpenProject(folder, confirmed: true);
    });

    private bool CanSwitch()
    {
        if (doc == null) return true;
        if (HasPendingEdits(doc))
        {
            output.Text = "Apply or revert the Inspector changes before switching.";
            return false;
        }
        if (!doc.Dirty) return true;
        var choice = MessageBox.Show(this, $"Save changes to {doc.Scene.Name} before switching?\r\nNo discards the changes.",
            "Unsaved scene", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
        if (choice == DialogResult.Yes) doc.Save();
        return choice != DialogResult.Cancel;
    }

    private void OpenProject(string root, bool confirmed = false)
    {
        if (busy) return;
        try
        {
            if (!confirmed && !CanSwitch()) return;
            EditorSession next;
            try { next = new EditorSession(root); }
            catch (Exception error) when (error is IOException or InvalidDataException or ArgumentException)
            {
                if (!RepairDialog.TryRepair(this, root, error)) throw;
                next = new EditorSession(root);
            }
            string engine = EngineRoot;
            string? warning = null;
            ReferenceRepair? repair = null;
            try { repair = ProjectLauncher.GetReferenceRepair(next.Workspace, engine); }
            catch (Exception error) { warning = error.Message; }
            if (repair != null &&
                MessageBox.Show(this, $"Repair the missing Runtime reference in {repair.ProjectPath}?\r\n\r\nFrom  {repair.CurrentReference}\r\nTo       {repair.CandidateReference}",
                    "Runtime reference", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                ProjectLauncher.RepairRuntimeReference(next.Workspace, engine);
            previewOverride = null;
            ShowProject(next);
            if (warning != null) output.AppendText($"\r\n{warning}");
            try { ProjectLauncher.AddRecentProject(root); }
            catch (Exception ex) { output.AppendText($"\r\nCannot update Recent Projects. {ex.Message}"); }
        }
        catch (Exception ex) { output.Text = $"Cannot open {root}\r\n{ex.Message}"; }
    }

    private void ShowProject(EditorSession next)
    {
        cmbScene.Items.Clear();
        foreach (var scene in next.Workspace.Settings.Scenes) cmbScene.Items.Add($"{scene.Name} ({scene.Id})");
        Text = $"Workshop — {next.Workspace.Settings.Name}";
        OpenDocument(next);
        SelectCurrentScene();
        cmbScene.Enabled = cmbScene.Items.Count > 1;
        btnSave.Enabled = btnValidate.Enabled = btnBuild.Enabled = btnPlay.Enabled = btnPlayProject.Enabled = true;
    }

    private void ProjectSettings_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        if (busy || doc == null) return;
        using var dialog = new ProjectSettingsDialog(doc.Workspace);
        dialog.ShowDialog(this);
        if (dialog.BrowseAssets) { Assets_Click(sender, e); return; }
        if (dialog.SavedWorkspace is not { } settings) return;
        doc.UpdateSettings(settings);
        Text = $"Workshop — {settings.Settings.Name}";
        ShowPlayTargets();
        SetPreview(null);
    });

    private void FollowProject_Click(object? sender, EventArgs e) => SetPreview(null);
    private void Direct3D_Click(object? sender, EventArgs e) => SetPreview(RendererBackend.Direct3D11);
    private void OpenGL_Click(object? sender, EventArgs e) => SetPreview(RendererBackend.OpenGL);

    private void SetPreview(RendererBackend? backend)
    {
        if (busy || doc == null) return;
        previewOverride = backend;
        DisposePreview();
        previewFailed = false;
        tabsViewport.SelectedTab = tabScene;
        RefreshPreview();
    }

    private void SceneManager_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        if (busy || doc == null || !CanSwitch()) return;
        using var dialog = new SceneManagerDialog(doc);
        var result = dialog.ShowDialog(this);
        if (ReferenceEquals(dialog.UpdatedWorkspace, doc.Workspace) &&
            (result != DialogResult.OK || dialog.SelectedSceneId == doc.CurrentSceneId)) return;
        var next = new EditorSession(doc.Workspace.RootDirectory);
        var id = dialog.SelectedSceneId ?? doc.CurrentSceneId;
        ShowProject(next.Workspace.Settings.Scenes.Any(s => s.Id == id) ? next.OpenScene(id) : next);
    });

    private void SceneSettings_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        if (busy || doc == null || !ReadyForInspector()) return;
        using var dialog = new RoomSettingsDialog(doc.Scene);
        if (dialog.ShowDialog(this) == DialogResult.OK) Change(session => session.ApplyRoom(dialog.Value));
    });

    private bool ReadyForInspector()
    {
        if (doc == null || !HasPendingEdits(doc)) return true;
        output.Text = "Apply the pending Inspector changes first.";
        return false;
    }

    private void Assets_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        if (doc == null || busy || !ReadyForInspector()) return;
        using var dialog = new AssetBrowserDialog(doc);
        var result = dialog.ShowDialog(this);
        if (dialog.ReloadRequired)
        {
            string? id = doc.SelectedId;
            ShowProject(new EditorSession(doc.Workspace.RootDirectory).OpenScene(doc.CurrentSceneId));
            doc.SelectedId = id;
            BindTree();
        }
        if (result != DialogResult.OK) return;
        if (dialog.SelectedAsset is { } path && doc.SelectedId is { } owner)
            Change(s => new AssetLibrary(s).AssignAsset(owner, path.Length == 0 ? null : path));
    });

    private void CreateSceneButton_Click(object? sender, EventArgs e) => TryEdit(() =>
    {
        if (busy || doc == null || !ReadyForInspector()) return;
        using var dialog = new SceneButtonDialog(doc);
        if (dialog.ShowDialog(this) == DialogResult.OK) Change(s => s.AddSceneButton(dialog.CreateButton()));
    });
}
