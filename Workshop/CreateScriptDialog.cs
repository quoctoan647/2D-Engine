namespace Workshop;

internal partial class CreateScriptDialog : Form
{
    internal string ClassName => txtClass.Text.Trim();
    internal string TypeId => txtTypeId.Text.Trim();
    internal bool IsScene => cmbTarget.SelectedIndex == 1;

    internal CreateScriptDialog(bool scene)
    {
        InitializeComponent();
        cmbTarget.SelectedIndex = scene ? 1 : 0;
    }
}
