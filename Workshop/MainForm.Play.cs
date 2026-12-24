using System.Diagnostics;

namespace Workshop;

public partial class MainForm
{
    private string? cli;
    private bool busy;
    private Process? game;
    private bool paused;
    private bool playerReady;

    private void ShowPlayTargets()
    {
        if (doc is null) return;
        lblGame.Text = $"F6   Play Scene     {doc.CurrentSceneId}\r\n\r\nF5   Play Project     {doc.Workspace.Settings.StartupScene}";
    }

    private void CheckClosing(FormClosingEventArgs e)
    {
        if (!busy)
        {
            if (!CanDiscard()) e.Cancel = true;
            return;
        }
        e.Cancel = true;
        output.AppendText(game is null
            ? "\r\nWait for the command to finish before closing Workshop."
            : "\r\nStop the game before closing Workshop.");
    }

    private void SendPlayback(string command)
    {
        if (game is null || game.HasExited) return;
        try
        {
            if (command == "step") tabsViewport.SelectedTab = tabGame;
            btnPause.Enabled = btnStep.Enabled = false;
            game.StandardInput.WriteLine(command);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException)
        {
            output.AppendText($"\r\nPlayer command failed: {ex.Message}");
        }
    }

    private async Task ReadPlayerAsync(StreamReader stream, bool errors)
    {
        while (await stream.ReadLineAsync() is { } line)
        {
            if (!errors && line is "ENGINE2D paused" or "ENGINE2D running" or "ENGINE2D stepped")
            {
                playerReady = true;
                paused = line != "ENGINE2D running";
                btnPause.Text = paused ? "Resume" : "Pause";
                btnPause.Enabled = true;
                btnStep.Enabled = paused;
                tabGame.Text = paused ? "Game (paused)" : "Game";
            }
            else if (!errors && line.StartsWith("ENGINE2D status ", StringComparison.Ordinal))
            {
                lblRuntime.Text = line["ENGINE2D status ".Length..];
                lblRuntime.Visible = lblRuntime.Text.Length > 0;
                continue;
            }
            output.AppendText($"\r\n{line}");
        }
    }

    private void StopGame()
    {
        if (game is null || game.HasExited) return;
        try
        {
            if (playerReady || !chkExternal.Checked)
            {
                SendPlayback("stop");
                output.AppendText("\r\nRequested game shutdown.");
                return;
            }
            game.Refresh();
            output.AppendText(game.CloseMainWindow()
                ? "\r\nRequested game shutdown."
                : "\r\nGame window not ready. Try Stop again or close the game window.");
        }
        catch (InvalidOperationException) when (game.HasExited)
        {
            // The player closed the window just before Stop.
        }
        catch (Exception ex)
        {
            output.AppendText($"\r\nCannot stop the game: {ex.Message}");
        }
    }

    private string? ConfirmCli(string action, string root)
    {
        cli = ProjectLauncher.GetCliPath(EngineRoot);
        if (!File.Exists(cli))
        {
            using var picker = new OpenFileDialog
            {
                Title = "Select the trusted Engine2D CLI project",
                Filter = "Engine2D CLI|Engine2D.Cli.csproj"
            };
            if (picker.ShowDialog(this) != DialogResult.OK) return null;
            ProjectLauncher.SetCliPath(picker.FileName);
            cli = picker.FileName;
        }

        return MessageBox.Show(this,
            $"This builds and runs project code. Only continue if you trust both paths.\r\n\r\n{cli}\r\n{root}",
            action, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK ? cli : null;
    }

    private Control[] LockEditor()
    {
        busy = true;
        // Restore only controls that were enabled before the operation.
        var locked = Controls.Cast<Control>().Where(c => c.Enabled && c != output && c != tabsViewport && c is not Label).ToArray();
        pnlScene.Enabled = false;
        toolBar.Enabled = false;
        cameraBar.Enabled = false;
        foreach (Control control in locked) control.Enabled = false;
        return locked;
    }

    private void UnlockEditor(Control[] locked)
    {
        foreach (Control control in locked) control.Enabled = true;
        pnlScene.Enabled = true;
        cameraBar.Enabled = true;
        busy = false;
        UpdateZoomButtons();
        output.SelectionStart = output.TextLength;
        output.ScrollToCaret();
    }

    private void ReportFailure(Exception error, string action, string project, string root, Stopwatch timer, string? staleBuild = null)
    {
        timer.Stop();
        // UnlockEditor scrolls to the end. Keep the actionable error visible there.
        var failure = error as CliFailure;
        string details = failure is null ? "" : failure.Message + "\r\n";
        string warning = staleBuild is null ? "" :
            $"Previous build in {staleBuild} may be out of date. Fix the error and build again.\r\n";
        output.Text = $"{details}Project: {project}\r\nFolder: {root}\r\n" +
            $"Status: FAIL\r\n{action} time: {timer.Elapsed.TotalSeconds:F2} s\r\n{warning}{failure?.Summary ?? error.Message}";
    }

    private async Task RunProjectCommandAsync(bool export)
    {
        if (busy || doc is null) return;
        if (export && HasPendingEdits(doc))
        {
            var apply = doc.Selected is null ? btnGravity : btnApply;
            output.Text = $"Unapplied changes. Click {apply.Text}, then click Build again.";
            apply.Focus();
            return;
        }
        string root = doc.Workspace.RootDirectory;
        string destination = Path.Combine(root, "Build");
        string action = export ? "Release build" : "Validation";
        string? tool = ConfirmCli(export && doc.Dirty ? "Save applied changes and export Release" : action, root);
        if (tool is null) return;

        string projectName = doc.Workspace.Settings.Name;
        var locked = LockEditor();
        var timer = Stopwatch.StartNew();
        try
        {
            if (export && doc.Dirty) doc.Save();
            output.Text = $"{action} in {root}...";
            string log = await PlayService.RunCli(tool, root, export ? "build" : "validate");
            timer.Stop();
            output.Text = $"{log}\r\nProject: {projectName}\r\nFolder: {(export ? destination : root)}\r\n" +
                $"Status: PASS\r\n{action} time: {timer.Elapsed.TotalSeconds:F2} s";
        }
        catch (Exception ex)
        {
            ReportFailure(ex, action, projectName, root, timer,
                export && File.Exists(Path.Combine(destination, "MyGame.exe")) ? destination : null);
        }
        finally
        {
            UnlockEditor(locked);
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!busy && !Navigating && keyData.HasFlag(Keys.Control))
        {
            // Leave text editing shortcuts to the focused field.
            bool typing = ActiveControl is TextBoxBase { ReadOnly: false } or UpDownBase;
            Button? command = keyData switch
            {
                Keys.Control | Keys.O => btnOpen,
                Keys.Control | Keys.S => btnSave,
                Keys.Control | Keys.Z when !typing => btnUndo,
                (Keys.Control | Keys.Y) or (Keys.Control | Keys.Shift | Keys.Z) when !typing => btnRedo,
                _ => null
            };
            if (command is { Enabled: true })
            {
                command.PerformClick();
                return true;
            }
        }
        if (Navigating && (keyData & Keys.KeyCode) == Keys.Escape)
        {
            CancelDrag();
            return true;
        }
        if (!busy && pnlScene.Visible && pnlScene.ContainsFocus && boundCamera is null &&
            keyData is Keys.Q or Keys.W or Keys.E or Keys.R)
        {
            if (!Navigating)
                SetTool(keyData switch
                {
                    Keys.Q => SceneTool.Select, Keys.W => SceneTool.Move,
                    Keys.E => SceneTool.Rotate, _ => SceneTool.Resize
                });
            return true;
        }
        if (!busy && pnlScene.Visible && (pnlScene.ContainsFocus || treeEntities.Focused)
            && keyData is Keys.F or Keys.Home)
        {
            FrameScene(selected: keyData == Keys.F);
            return true;
        }
        if (!busy && doc is not null && keyData is Keys.F5 or Keys.F6)
        {
            CancelDrag();
            (keyData == Keys.F6 ? btnPlay : btnPlayProject).PerformClick();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async Task PlayAsync(bool currentScene)
    {
        if (busy || doc is null) return;
        string root = doc.Workspace.RootDirectory;
        string sceneId = currentScene ? doc.CurrentSceneId : doc.Workspace.Settings.StartupScene;
        string action = currentScene ? "Play Scene" : "Play Project";
        string? tool = ConfirmCli($"{(doc.Dirty ? "Save and " : "")}{action} — {sceneId}", root);
        if (tool is null) return;

        string projectName = doc.Workspace.Settings.Name;
        var locked = LockEditor();
        var timer = Stopwatch.StartNew();
        try
        {
            tabsViewport.SelectedTab = tabGame;
            lblCameraPreview.Visible = pnlCameraPreview.Visible = false;
            lblGame.Text = $"Preparing {projectName} / {sceneId}…";
            output.Text = $"Preparing Debug game in {root}...";
            var build = await PlayService.BuildForPlay(tool, doc, currentScene);
            output.Text = build.Log;
            if (!chkExternal.Checked)
            {
                pnlGame.Visible = true;
            }
            PlayService.ConfigurePlayback(build.StartInfo, chkExternal.Checked ? IntPtr.Zero : pnlGame.Handle);
            using var child = Process.Start(build.StartInfo)
                ?? throw new InvalidOperationException("Cannot start the game.");
            game = child;
            lblGame.Text = $"{projectName} / {sceneId}\r\n\r\nRunning in a separate window   ·   PID {child.Id}";
            btnStop.Enabled = true;
            output.AppendText($"\r\n{action} — {projectName} / {sceneId}. Click Stop to exit.");
            await Task.WhenAll(child.WaitForExitAsync(), ReadPlayerAsync(child.StandardOutput, false),
                ReadPlayerAsync(child.StandardError, true));
            output.AppendText($"\r\nGame exited with code {child.ExitCode}.");
        }
        catch (Exception ex)
        {
            ReportFailure(ex, "Play", projectName, root, timer);
        }
        finally
        {
            game = null;
            paused = playerReady = false;
            btnPause.Enabled = btnStep.Enabled = false;
            btnPause.Text = "Pause";
            tabGame.Text = "Game";
            lblRuntime.Visible = false;
            pnlGame.Visible = false;
            btnStop.Enabled = false;
            ShowPlayTargets();
            tabsViewport.SelectedTab = tabScene;
            UnlockEditor(locked);
            RefreshPreview();
        }
    }
}
