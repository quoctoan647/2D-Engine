namespace Workshop;

public partial class MainForm
{
    private string? cli;
    private bool busy;

    private void ConnectPlay()
    {
        btnValidate.Click += ValidateClicked;
        FormClosing += (_, e) =>
        {
            if (busy) e.Cancel = true;
        };
    }

    private async void ValidateClicked(object? sender, EventArgs e)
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
        btnOpen.Enabled = btnValidate.Enabled = false;
        output.Text = $"Validating {root}...";
        try
        {
            output.Text = await PlayService.RunCli(cli, root, "validate");
        }
        catch (Exception ex)
        {
            output.Text = ex.Message;
        }
        finally
        {
            busy = false;
            btnOpen.Enabled = btnValidate.Enabled = true;
            output.SelectionStart = output.TextLength;
            output.ScrollToCaret();
        }
    }
}
