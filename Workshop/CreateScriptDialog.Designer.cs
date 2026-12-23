namespace Workshop;

partial class CreateScriptDialog
{
    private void InitializeComponent()
    {
        lblTarget = new Label();
        cmbTarget = new ComboBox();
        lblClass = new Label();
        txtClass = new TextBox();
        lblTypeId = new Label();
        txtTypeId = new TextBox();
        lblHint = new Label();
        btnCreate = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblTarget.Text = "Script kind";
        lblTarget.Location = new Point(14, 19);
        lblTarget.AutoSize = true;
        cmbTarget.Name = "cmbTarget";
        cmbTarget.Location = new Point(114, 16);
        cmbTarget.Size = new Size(242, 24);
        cmbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTarget.Items.AddRange(new object[] { "Entity (IGameScript)", "Scene (ISceneScript)" });
        cmbTarget.TabIndex = 0;

        lblClass.Text = "Class name";
        lblClass.Location = new Point(14, 57);
        lblClass.AutoSize = true;
        txtClass.Name = "txtClass";
        txtClass.Location = new Point(114, 54);
        txtClass.Size = new Size(242, 24);
        txtClass.PlaceholderText = "RoundTimer";
        txtClass.TabIndex = 1;

        lblTypeId.Text = "Script ID";
        lblTypeId.Location = new Point(14, 95);
        lblTypeId.AutoSize = true;
        txtTypeId.Name = "txtTypeId";
        txtTypeId.Location = new Point(114, 92);
        txtTypeId.Size = new Size(242, 24);
        txtTypeId.PlaceholderText = "round.timer";
        txtTypeId.TabIndex = 2;

        lblHint.Text = "Create a C# file in Scripts and open it in Visual Studio. Attach it separately in the Inspector.";
        lblHint.Location = new Point(14, 131);
        lblHint.Size = new Size(342, 44);
        btnCreate.Name = "btnCreate";
        btnCreate.Location = new Point(164, 182);
        btnCreate.Size = new Size(92, 30);
        btnCreate.Text = "Create";
        btnCreate.DialogResult = DialogResult.OK;
        btnCreate.TabIndex = 3;
        btnCancel.Name = "btnCancel";
        btnCancel.Location = new Point(264, 182);
        btnCancel.Size = new Size(92, 30);
        btnCancel.Text = "Cancel";
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.TabIndex = 4;

        AcceptButton = btnCreate;
        CancelButton = btnCancel;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(370, 226);
        Controls.Add(lblTarget);
        Controls.Add(cmbTarget);
        Controls.Add(lblClass);
        Controls.Add(txtClass);
        Controls.Add(lblTypeId);
        Controls.Add(txtTypeId);
        Controls.Add(lblHint);
        Controls.Add(btnCreate);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Create Script";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTarget;
    private ComboBox cmbTarget;
    private Label lblClass;
    private TextBox txtClass;
    private Label lblTypeId;
    private TextBox txtTypeId;
    private Label lblHint;
    private Button btnCreate;
    private Button btnCancel;
}
