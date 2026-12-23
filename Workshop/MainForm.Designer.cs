namespace Workshop;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        btnOpen = new Button();
        btnSave = new Button();
        btnUndo = new Button();
        btnRedo = new Button();
        btnValidate = new Button();
        btnBuild = new Button();
        btnPlay = new Button();
        btnStop = new Button();
        lblEntities = new Label();
        listEntities = new ListBox();
        btnAdd = new Button();
        btnCopy = new Button();
        btnDelete = new Button();
        lblScene = new Label();
        pnlScene = new Panel();
        btnMinus = new Button();
        btnPlus = new Button();
        lblInspector = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblX = new Label();
        numX = new NumericUpDown();
        lblY = new Label();
        numY = new NumericUpDown();
        lblW = new Label();
        numW = new NumericUpDown();
        lblH = new Label();
        numH = new NumericUpDown();
        lblRadius = new Label();
        numRadius = new NumericUpDown();
        btnApply = new Button();
        btnImport = new Button();
        lblOutput = new Label();
        output = new TextBox();
        ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numW).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numH).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRadius).BeginInit();
        SuspendLayout();
        // 
        // btnOpen
        // 
        btnOpen.Location = new Point(21, 20);
        btnOpen.Margin = new Padding(5, 6, 5, 6);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(151, 64);
        btnOpen.TabIndex = 0;
        btnOpen.Text = "Open...";
        btnOpen.Click += btnOpen_Click;
        // 
        // btnSave
        // 
        btnSave.Enabled = false;
        btnSave.Location = new Point(180, 20);
        btnSave.Margin = new Padding(5, 6, 5, 6);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(129, 64);
        btnSave.TabIndex = 1;
        btnSave.Text = "Save";
        btnSave.Click += btnSave_Click;
        // 
        // btnUndo
        // 
        btnUndo.Enabled = false;
        btnUndo.Location = new Point(338, 20);
        btnUndo.Margin = new Padding(5, 6, 5, 6);
        btnUndo.Name = "btnUndo";
        btnUndo.Size = new Size(120, 64);
        btnUndo.TabIndex = 2;
        btnUndo.Text = "Undo";
        btnUndo.Click += btnUndo_Click;
        // 
        // btnRedo
        // 
        btnRedo.Enabled = false;
        btnRedo.Location = new Point(466, 20);
        btnRedo.Margin = new Padding(5, 6, 5, 6);
        btnRedo.Name = "btnRedo";
        btnRedo.Size = new Size(120, 64);
        btnRedo.TabIndex = 3;
        btnRedo.Text = "Redo";
        btnRedo.Click += btnRedo_Click;
        // 
        // btnValidate
        // 
        btnValidate.Enabled = false;
        btnValidate.Location = new Point(615, 20);
        btnValidate.Margin = new Padding(5, 6, 5, 6);
        btnValidate.Name = "btnValidate";
        btnValidate.Size = new Size(163, 64);
        btnValidate.TabIndex = 4;
        btnValidate.Text = "Validate";
        btnValidate.Click += btnValidate_Click;
        // 
        // btnBuild
        // 
        btnBuild.Enabled = false;
        btnBuild.Location = new Point(787, 20);
        btnBuild.Margin = new Padding(5, 6, 5, 6);
        btnBuild.Name = "btnBuild";
        btnBuild.Size = new Size(123, 64);
        btnBuild.TabIndex = 5;
        btnBuild.Text = "Build";
        // 
        // btnPlay
        // 
        btnPlay.Enabled = false;
        btnPlay.Location = new Point(919, 20);
        btnPlay.Margin = new Padding(5, 6, 5, 6);
        btnPlay.Name = "btnPlay";
        btnPlay.Size = new Size(120, 64);
        btnPlay.TabIndex = 6;
        btnPlay.Text = "Play";
        // 
        // btnStop
        // 
        btnStop.Enabled = false;
        btnStop.Location = new Point(1047, 20);
        btnStop.Margin = new Padding(5, 6, 5, 6);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(120, 64);
        btnStop.TabIndex = 7;
        btnStop.Text = "Stop";
        // 
        // lblEntities
        // 
        lblEntities.Location = new Point(21, 110);
        lblEntities.Margin = new Padding(5, 0, 5, 0);
        lblEntities.Name = "lblEntities";
        lblEntities.Size = new Size(343, 46);
        lblEntities.TabIndex = 8;
        lblEntities.Text = "Hierarchy";
        // 
        // listEntities
        // 
        listEntities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        listEntities.IntegralHeight = false;
        listEntities.Location = new Point(21, 164);
        listEntities.Margin = new Padding(5, 6, 5, 6);
        listEntities.Name = "listEntities";
        listEntities.Size = new Size(340, 840);
        listEntities.TabIndex = 9;
        listEntities.SelectedIndexChanged += listEntities_SelectedIndexChanged;
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Enabled = false;
        btnAdd.Location = new Point(21, 1020);
        btnAdd.Margin = new Padding(5, 6, 5, 6);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(96, 62);
        btnAdd.TabIndex = 10;
        btnAdd.Text = "Add";
        btnAdd.Click += btnAdd_Click;
        // 
        // btnCopy
        // 
        btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCopy.Enabled = false;
        btnCopy.Location = new Point(125, 1020);
        btnCopy.Margin = new Padding(5, 6, 5, 6);
        btnCopy.Name = "btnCopy";
        btnCopy.Size = new Size(106, 62);
        btnCopy.TabIndex = 11;
        btnCopy.Text = "Copy";
        btnCopy.Click += btnCopy_Click;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Enabled = false;
        btnDelete.Location = new Point(240, 1020);
        btnDelete.Margin = new Padding(5, 6, 5, 6);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(123, 62);
        btnDelete.TabIndex = 12;
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;
        // 
        // lblScene
        // 
        lblScene.Location = new Point(387, 110);
        lblScene.Margin = new Padding(5, 0, 5, 0);
        lblScene.Name = "lblScene";
        lblScene.Size = new Size(377, 46);
        lblScene.TabIndex = 13;
        lblScene.Text = "Scene · Bounds";
        // 
        // pnlScene
        // 
        pnlScene.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlScene.BackColor = Color.FromArgb(28, 33, 41);
        pnlScene.Location = new Point(387, 164);
        pnlScene.Margin = new Padding(5, 6, 5, 6);
        pnlScene.Name = "pnlScene";
        pnlScene.Size = new Size(1046, 918);
        pnlScene.TabIndex = 14;
        pnlScene.Paint += pnlScene_Paint;
        pnlScene.Resize += pnlScene_Resize;
        // 
        // btnMinus
        // 
        btnMinus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnMinus.Enabled = false;
        btnMinus.Location = new Point(1306, 96);
        btnMinus.Margin = new Padding(5, 6, 5, 6);
        btnMinus.Name = "btnMinus";
        btnMinus.Size = new Size(58, 58);
        btnMinus.TabIndex = 15;
        btnMinus.Text = "–";
        // 
        // btnPlus
        // 
        btnPlus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPlus.Enabled = false;
        btnPlus.Location = new Point(1375, 96);
        btnPlus.Margin = new Padding(5, 6, 5, 6);
        btnPlus.Name = "btnPlus";
        btnPlus.Size = new Size(58, 58);
        btnPlus.TabIndex = 16;
        btnPlus.Text = "+";
        // 
        // lblInspector
        // 
        lblInspector.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblInspector.Location = new Point(1457, 110);
        lblInspector.Margin = new Padding(5, 0, 5, 0);
        lblInspector.Name = "lblInspector";
        lblInspector.Size = new Size(408, 46);
        lblInspector.TabIndex = 17;
        lblInspector.Text = "Inspector";
        // 
        // lblName
        // 
        lblName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblName.Location = new Point(1457, 168);
        lblName.Margin = new Padding(5, 0, 5, 0);
        lblName.Name = "lblName";
        lblName.Size = new Size(127, 48);
        lblName.TabIndex = 18;
        lblName.Text = "Name";
        // 
        // txtName
        // 
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtName.Location = new Point(1601, 162);
        txtName.Margin = new Padding(5, 6, 5, 6);
        txtName.Name = "txtName";
        txtName.ReadOnly = true;
        txtName.Size = new Size(261, 35);
        txtName.TabIndex = 19;
        // 
        // lblX
        // 
        lblX.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblX.Location = new Point(1457, 252);
        lblX.Margin = new Padding(5, 0, 5, 0);
        lblX.Name = "lblX";
        lblX.Size = new Size(141, 48);
        lblX.TabIndex = 20;
        lblX.Text = "X";
        // 
        // numX
        // 
        numX.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numX.DecimalPlaces = 2;
        numX.Enabled = false;
        numX.Location = new Point(1601, 246);
        numX.Margin = new Padding(5, 6, 5, 6);
        numX.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numX.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
        numX.Name = "numX";
        numX.Size = new Size(264, 35);
        numX.TabIndex = 21;
        // 
        // lblY
        // 
        lblY.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblY.Location = new Point(1457, 326);
        lblY.Margin = new Padding(5, 0, 5, 0);
        lblY.Name = "lblY";
        lblY.Size = new Size(141, 48);
        lblY.TabIndex = 22;
        lblY.Text = "Y";
        // 
        // numY
        // 
        numY.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numY.DecimalPlaces = 2;
        numY.Enabled = false;
        numY.Location = new Point(1601, 320);
        numY.Margin = new Padding(5, 6, 5, 6);
        numY.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numY.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
        numY.Name = "numY";
        numY.Size = new Size(264, 35);
        numY.TabIndex = 23;
        // 
        // lblW
        // 
        lblW.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblW.Location = new Point(1457, 400);
        lblW.Margin = new Padding(5, 0, 5, 0);
        lblW.Name = "lblW";
        lblW.Size = new Size(141, 48);
        lblW.TabIndex = 24;
        lblW.Text = "Width";
        // 
        // numW
        // 
        numW.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numW.DecimalPlaces = 2;
        numW.Enabled = false;
        numW.Location = new Point(1601, 394);
        numW.Margin = new Padding(5, 6, 5, 6);
        numW.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numW.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        numW.Name = "numW";
        numW.Size = new Size(264, 35);
        numW.TabIndex = 25;
        numW.Value = new decimal(new int[] { 1, 0, 0, 131072 });
        // 
        // lblH
        // 
        lblH.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblH.Location = new Point(1457, 474);
        lblH.Margin = new Padding(5, 0, 5, 0);
        lblH.Name = "lblH";
        lblH.Size = new Size(141, 48);
        lblH.TabIndex = 26;
        lblH.Text = "Height";
        // 
        // numH
        // 
        numH.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numH.DecimalPlaces = 2;
        numH.Enabled = false;
        numH.Location = new Point(1601, 468);
        numH.Margin = new Padding(5, 6, 5, 6);
        numH.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numH.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        numH.Name = "numH";
        numH.Size = new Size(264, 35);
        numH.TabIndex = 27;
        numH.Value = new decimal(new int[] { 1, 0, 0, 131072 });
        // 
        // lblRadius
        // 
        lblRadius.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblRadius.Location = new Point(1457, 548);
        lblRadius.Margin = new Padding(5, 0, 5, 0);
        lblRadius.Name = "lblRadius";
        lblRadius.Size = new Size(141, 48);
        lblRadius.TabIndex = 28;
        lblRadius.Text = "Radius";
        // 
        // numRadius
        // 
        numRadius.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numRadius.DecimalPlaces = 2;
        numRadius.Enabled = false;
        numRadius.Location = new Point(1601, 542);
        numRadius.Margin = new Padding(5, 6, 5, 6);
        numRadius.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numRadius.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        numRadius.Name = "numRadius";
        numRadius.Size = new Size(264, 35);
        numRadius.TabIndex = 29;
        numRadius.Value = new decimal(new int[] { 1, 0, 0, 131072 });
        // 
        // btnApply
        // 
        btnApply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApply.Enabled = false;
        btnApply.Location = new Point(1457, 632);
        btnApply.Margin = new Padding(5, 6, 5, 6);
        btnApply.Name = "btnApply";
        btnApply.Size = new Size(408, 64);
        btnApply.TabIndex = 30;
        btnApply.Text = "Apply";
        btnApply.Click += btnApply_Click;
        // 
        // btnImport
        // 
        btnImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnImport.Enabled = false;
        btnImport.Location = new Point(1457, 714);
        btnImport.Margin = new Padding(5, 6, 5, 6);
        btnImport.Name = "btnImport";
        btnImport.Size = new Size(408, 64);
        btnImport.TabIndex = 31;
        btnImport.Text = "Import PNG...";
        btnImport.Click += btnImport_Click_1;
        // 
        // lblOutput
        // 
        lblOutput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblOutput.Location = new Point(21, 1104);
        lblOutput.Margin = new Padding(5, 0, 5, 0);
        lblOutput.Name = "lblOutput";
        lblOutput.Size = new Size(309, 44);
        lblOutput.TabIndex = 32;
        lblOutput.Text = "Output";
        // 
        // output
        // 
        output.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        output.BackColor = SystemColors.Window;
        output.Location = new Point(21, 1156);
        output.Margin = new Padding(5, 6, 5, 6);
        output.Multiline = true;
        output.Name = "output";
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Vertical;
        output.Size = new Size(1842, 216);
        output.TabIndex = 33;
        output.Text = "Open a game folder containing project.engine2d.json.";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(12F, 30F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1886, 1400);
        Controls.Add(btnOpen);
        Controls.Add(btnSave);
        Controls.Add(btnUndo);
        Controls.Add(btnRedo);
        Controls.Add(btnValidate);
        Controls.Add(btnBuild);
        Controls.Add(btnPlay);
        Controls.Add(btnStop);
        Controls.Add(lblEntities);
        Controls.Add(listEntities);
        Controls.Add(btnAdd);
        Controls.Add(btnCopy);
        Controls.Add(btnDelete);
        Controls.Add(lblScene);
        Controls.Add(pnlScene);
        Controls.Add(btnMinus);
        Controls.Add(btnPlus);
        Controls.Add(lblInspector);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblX);
        Controls.Add(numX);
        Controls.Add(lblY);
        Controls.Add(numY);
        Controls.Add(lblW);
        Controls.Add(numW);
        Controls.Add(lblH);
        Controls.Add(numH);
        Controls.Add(lblRadius);
        Controls.Add(numRadius);
        Controls.Add(btnApply);
        Controls.Add(btnImport);
        Controls.Add(lblOutput);
        Controls.Add(output);
        Margin = new Padding(5, 6, 5, 6);
        MinimumSize = new Size(1526, 1136);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Workshop";
        FormClosing += MainForm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)numX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numW).EndInit();
        ((System.ComponentModel.ISupportInitialize)numH).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRadius).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Button btnOpen;
    private Button btnSave;
    private Button btnUndo;
    private Button btnRedo;
    private Button btnValidate;
    private Button btnBuild;
    private Button btnPlay;
    private Button btnStop;
    private Label lblEntities;
    private ListBox listEntities;
    private Button btnAdd;
    private Button btnCopy;
    private Button btnDelete;
    private Label lblScene;
    private Panel pnlScene;
    private Button btnMinus;
    private Button btnPlus;
    private Label lblInspector;
    private Label lblName;
    private TextBox txtName;
    private Label lblX;
    private NumericUpDown numX;
    private Label lblY;
    private NumericUpDown numY;
    private Label lblW;
    private NumericUpDown numW;
    private Label lblH;
    private NumericUpDown numH;
    private Label lblRadius;
    private NumericUpDown numRadius;
    private Button btnApply;
    private Button btnImport;
    private Label lblOutput;
    private TextBox output;
}
