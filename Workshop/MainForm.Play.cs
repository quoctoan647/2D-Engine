namespace Workshop;

public partial class MainForm
{
    private string? cli;
    private bool busy;

    private void CheckClosing(FormClosingEventArgs e)
    {
        if (busy || !CanDiscard()) e.Cancel = true;
    }

    private async Task ValidateProjectAsync()
    {
        if (busy || doc is null) return;

        if (!File.Exists(cli))
        {
            using var picker = new OpenFileDialog
            {
                Title = "Select the trusted Engine2D CLI project",
                Filter = "Engine2D CLI|Engine2D.Cli.csproj"
            };
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            cli = picker.FileName;
        }

        string root = doc.Workspace.RootDirectory;
        if (MessageBox.Show(this,
            $"Validation builds and runs project code. Only continue if you trust both paths.\r\n\r\n{cli}\r\n{root}",
            "Validate project", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.OK) return;

        busy = true;
        UpdateButtons();
        string projectName = doc.Workspace.Settings.Name;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        btnOpen.Enabled = btnSave.Enabled = btnValidate.Enabled = btnApply.Enabled = false;
        output.Text = $"Validating {root}...";
        try
        {
            //output.Text = await PlayService.RunCli(cli, root, "validate");
            string log = await PlayService.RunCli(cli, root, "validate");
            timer.Stop();
            output.Text = $"{log}\r\nProject: {projectName}\r\nFolder: {root}\r\n" +
                $"Status: PASS\r\nValidation time: {timer.Elapsed.TotalSeconds:F2} s";

        }
        catch (Exception ex)
        {
            //output.Text = ex.Message;
            timer.Stop();
            output.Text = $"{ex.Message}\r\nProject: {projectName}\r\nFolder: {root}\r\n" +
                $"Status: FAIL\r\nValidation time: {timer.Elapsed.TotalSeconds:F2} s";
        }
        finally
        {
            busy = false;
            UpdateButtons();
            btnOpen.Enabled = btnSave.Enabled = btnValidate.Enabled = true;
            btnApply.Enabled = doc.Selected is not null;
            output.SelectionStart = output.TextLength;
            output.ScrollToCaret();
        }
    }
}
