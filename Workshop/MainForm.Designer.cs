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
        components = new System.ComponentModel.Container();
        gravityPanel = new GroupBox();
        lblGravityX = new Label();
        numGravityX = new NumericUpDown();
        lblGravityY = new Label();
        numGravityY = new NumericUpDown();
        btnGravity = new Button();
        txtNewId = new TextBox();
        lblId = new Label();
        txtId = new TextBox();
        btnCopyId = new Button();
        chkEnabled = new CheckBox();
        cmbAddComponent = new ComboBox();
        tabsInspector = new TabControl();
        tabTransform = new TabPage();
        lblX = new Label();
        numX = new NumericUpDown();
        lblY = new Label();
        numY = new NumericUpDown();
        lblW = new Label();
        numW = new NumericUpDown();
        lblH = new Label();
        numH = new NumericUpDown();
        lblAngle = new Label();
        numAngle = new NumericUpDown();
        lblScale = new Label();
        numScale = new NumericUpDown();
        lblSpaceHint = new Label();
        tabSprite = new TabPage();
        chkSprite = new CheckBox();
        txtAsset = new TextBox();
        btnAsset = new Button();
        btnClearAsset = new Button();
        btnImport = new Button();
        lblLayer = new Label();
        numLayer = new NumericUpDown();
        lblRed = new Label();
        numRed = new NumericUpDown();
        lblGreen = new Label();
        numGreen = new NumericUpDown();
        lblBlue = new Label();
        numBlue = new NumericUpDown();
        lblAlpha = new Label();
        numAlpha = new NumericUpDown();
        tabPhysics = new TabPage();
        chkBody = new CheckBox();
        lblBody = new Label();
        cmbBody = new ComboBox();
        lblVelocity = new Label();
        numVelocityX = new NumericUpDown();
        numVelocityY = new NumericUpDown();
        lblGravity = new Label();
        numGravity = new NumericUpDown();
        lblDamping = new Label();
        numDamping = new NumericUpDown();
        chkFixed = new CheckBox();
        lblShape = new Label();
        cmbShape = new ComboBox();
        chkTrigger = new CheckBox();
        lblOffset = new Label();
        numOffsetX = new NumericUpDown();
        numOffsetY = new NumericUpDown();
        colliderRows = new FlowLayoutPanel();
        boxFields = new Panel();
        chkAutoBox = new CheckBox();
        lblBox = new Label();
        numBoxX = new NumericUpDown();
        numBoxY = new NumericUpDown();
        circleFields = new Panel();
        lblRadius = new Label();
        numRadius = new NumericUpDown();
        materialFields = new Panel();
        lblDensity = new Label();
        numDensity = new NumericUpDown();
        lblFriction = new Label();
        numFriction = new NumericUpDown();
        lblBounce = new Label();
        numBounce = new NumericUpDown();
        tabCamera = new TabPage();
        chkCamera = new CheckBox();
        chkActive = new CheckBox();
        lblCameraZoom = new Label();
        numCameraZoom = new NumericUpDown();
        lblTarget = new Label();
        cmbFollow = new ComboBox();
        lblFollow = new Label();
        numFollowX = new NumericUpDown();
        numFollowY = new NumericUpDown();
        lblCameraPreview = new Label();
        pnlCameraPreview = new Panel();
        lblGameCameraHint = new Label();
        btnApply = new Button();
        btnOpen = new Button();
        btnSave = new Button();
        btnUndo = new Button();
        btnRedo = new Button();
        btnValidate = new Button();
        btnBuild = new Button();
        btnPlay = new Button();
        btnPlayProject = new Button();
        btnStop = new Button();
        btnPause = new Button();
        btnStep = new Button();
        lblRuntime = new Label();
        lblEntities = new Label();
        treeEntities = new TreeView();
        lblParent = new Label();
        cmbParent = new ComboBox();
        cmbSpace = new ComboBox();
        btnAdd = new Button();
        btnCopy = new Button();
        btnDelete = new Button();
        lblScene = new Label();
        cmbScene = new ComboBox();
        tabsViewport = new TabControl();
        tabScene = new TabPage();
        pnlScene = new Panel();
        lblSceneStatus = new Label();
        toolBar = new FlowLayoutPanel();
        btnSelect = new Button();
        btnMove = new Button();
        btnRotate = new Button();
        btnResize = new Button();
        lblSnap = new Label();
        cameraBar = new TableLayoutPanel();
        cmbView = new ComboBox();
        chkLockCamera = new CheckBox();
        btnAlignCamera = new Button();
        tabGame = new TabPage();
        pnlGame = new Panel();
        lblGame = new Label();
        cameraHelp = new ToolTip(components);
        listScripts = new ListBox();
        output = new TextBox();
        chkExternal = new CheckBox();
        btnMinus = new Button();
        btnZoom = new Button();
        btnPlus = new Button();
        lblInspector = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblOutput = new Label();
        lblScripts = new Label();
        btnCreateScript = new Button();
        btnRefreshScripts = new Button();
        lblBinding = new Label();
        cmbScript = new ComboBox();
        btnAttachScript = new Button();
        btnEditScript = new Button();
        btnRemoveScript = new Button();
        gravityPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numGravityX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGravityY).BeginInit();
        tabsInspector.SuspendLayout();
        tabTransform.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numW).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numH).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numAngle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numScale).BeginInit();
        tabSprite.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numLayer).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRed).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGreen).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBlue).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numAlpha).BeginInit();
        tabPhysics.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numVelocityX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numVelocityY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGravity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDamping).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetY).BeginInit();
        colliderRows.SuspendLayout();
        boxFields.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numBoxX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBoxY).BeginInit();
        circleFields.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numRadius).BeginInit();
        materialFields.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numDensity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numFriction).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBounce).BeginInit();
        tabCamera.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCameraZoom).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numFollowX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numFollowY).BeginInit();
        tabsViewport.SuspendLayout();
        tabScene.SuspendLayout();
        pnlScene.SuspendLayout();
        toolBar.SuspendLayout();
        cameraBar.SuspendLayout();
        tabGame.SuspendLayout();
        SuspendLayout();
        // 
        // gravityPanel
        // 
        gravityPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        gravityPanel.BackColor = Color.FromArgb(80, 80, 80);
        gravityPanel.Controls.Add(lblGravityX);
        gravityPanel.Controls.Add(numGravityX);
        gravityPanel.Controls.Add(lblGravityY);
        gravityPanel.Controls.Add(numGravityY);
        gravityPanel.Controls.Add(btnGravity);
        gravityPanel.ForeColor = Color.Gainsboro;
        gravityPanel.Location = new Point(1424, 340);
        gravityPanel.Margin = new Padding(5, 6, 5, 6);
        gravityPanel.Name = "gravityPanel";
        gravityPanel.Padding = new Padding(5, 6, 5, 6);
        gravityPanel.Size = new Size(408, 262);
        gravityPanel.TabIndex = 29;
        gravityPanel.TabStop = false;
        gravityPanel.Text = "Scene gravity (px/s²)";
        gravityPanel.Visible = false;
        // 
        // lblGravityX
        // 
        lblGravityX.BackColor = Color.Transparent;
        lblGravityX.ForeColor = SystemColors.ScrollBar;
        lblGravityX.Location = new Point(17, 62);
        lblGravityX.Margin = new Padding(5, 0, 5, 0);
        lblGravityX.Name = "lblGravityX";
        lblGravityX.Size = new Size(69, 48);
        lblGravityX.TabIndex = 0;
        lblGravityX.Text = "X";
        // 
        // numGravityX
        // 
        numGravityX.BackColor = Color.FromArgb(42, 42, 42);
        numGravityX.DecimalPlaces = 3;
        numGravityX.ForeColor = Color.Gainsboro;
        numGravityX.Location = new Point(105, 54);
        numGravityX.Margin = new Padding(5, 6, 5, 6);
        numGravityX.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numGravityX.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numGravityX.Name = "numGravityX";
        numGravityX.Size = new Size(283, 35);
        numGravityX.TabIndex = 1;
        // 
        // lblGravityY
        // 
        lblGravityY.BackColor = Color.Transparent;
        lblGravityY.ForeColor = SystemColors.ScrollBar;
        lblGravityY.Location = new Point(17, 122);
        lblGravityY.Margin = new Padding(5, 0, 5, 0);
        lblGravityY.Name = "lblGravityY";
        lblGravityY.Size = new Size(69, 48);
        lblGravityY.TabIndex = 2;
        lblGravityY.Text = "Y";
        // 
        // numGravityY
        // 
        numGravityY.BackColor = Color.FromArgb(42, 42, 42);
        numGravityY.DecimalPlaces = 3;
        numGravityY.ForeColor = Color.Gainsboro;
        numGravityY.Location = new Point(105, 114);
        numGravityY.Margin = new Padding(5, 6, 5, 6);
        numGravityY.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numGravityY.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numGravityY.Name = "numGravityY";
        numGravityY.Size = new Size(283, 35);
        numGravityY.TabIndex = 3;
        // 
        // btnGravity
        // 
        btnGravity.BackColor = Color.FromArgb(80, 80, 80);
        btnGravity.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnGravity.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnGravity.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnGravity.FlatStyle = FlatStyle.Flat;
        btnGravity.ForeColor = SystemColors.ScrollBar;
        btnGravity.Location = new Point(18, 170);
        btnGravity.Margin = new Padding(5, 6, 5, 6);
        btnGravity.Name = "btnGravity";
        btnGravity.Size = new Size(370, 60);
        btnGravity.TabIndex = 4;
        btnGravity.Text = "Apply gravity";
        btnGravity.UseVisualStyleBackColor = false;
        btnGravity.Click += btnGravity_Click;
        // 
        // txtNewId
        // 
        txtNewId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtNewId.BackColor = Color.FromArgb(42, 42, 42);
        txtNewId.Enabled = false;
        txtNewId.ForeColor = Color.Gainsboro;
        txtNewId.Location = new Point(21, 892);
        txtNewId.Margin = new Padding(5, 6, 5, 6);
        txtNewId.Name = "txtNewId";
        txtNewId.PlaceholderText = "New ID (optional)";
        txtNewId.Size = new Size(340, 35);
        txtNewId.TabIndex = 30;
        // 
        // lblId
        // 
        lblId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblId.BackColor = Color.Transparent;
        lblId.ForeColor = SystemColors.ScrollBar;
        lblId.Location = new Point(1424, 228);
        lblId.Margin = new Padding(5, 0, 5, 0);
        lblId.Name = "lblId";
        lblId.Size = new Size(43, 46);
        lblId.TabIndex = 31;
        lblId.Text = "ID";
        // 
        // txtId
        // 
        txtId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtId.BackColor = Color.FromArgb(42, 42, 42);
        txtId.ForeColor = Color.Gainsboro;
        txtId.Location = new Point(1467, 220);
        txtId.Margin = new Padding(5, 6, 5, 6);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(263, 35);
        txtId.TabIndex = 32;
        // 
        // btnCopyId
        // 
        btnCopyId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCopyId.BackColor = Color.FromArgb(80, 80, 80);
        btnCopyId.Enabled = false;
        btnCopyId.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnCopyId.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnCopyId.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnCopyId.FlatStyle = FlatStyle.Flat;
        btnCopyId.ForeColor = SystemColors.ScrollBar;
        btnCopyId.Location = new Point(1740, 216);
        btnCopyId.Margin = new Padding(5, 6, 5, 6);
        btnCopyId.Name = "btnCopyId";
        btnCopyId.Size = new Size(93, 56);
        btnCopyId.TabIndex = 33;
        btnCopyId.Text = "Copy";
        btnCopyId.UseVisualStyleBackColor = false;
        btnCopyId.Click += btnCopyId_Click;
        // 
        // chkEnabled
        // 
        chkEnabled.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chkEnabled.Enabled = false;
        chkEnabled.ForeColor = SystemColors.ScrollBar;
        chkEnabled.Location = new Point(1424, 278);
        chkEnabled.Margin = new Padding(5, 6, 5, 6);
        chkEnabled.Name = "chkEnabled";
        chkEnabled.Size = new Size(147, 50);
        chkEnabled.TabIndex = 34;
        chkEnabled.Text = "Enabled";
        // 
        // cmbAddComponent
        // 
        cmbAddComponent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbAddComponent.BackColor = Color.FromArgb(42, 42, 42);
        cmbAddComponent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAddComponent.DropDownWidth = 265;
        cmbAddComponent.Enabled = false;
        cmbAddComponent.FlatStyle = FlatStyle.Flat;
        cmbAddComponent.ForeColor = Color.Gainsboro;
        cmbAddComponent.Location = new Point(1577, 278);
        cmbAddComponent.Margin = new Padding(5, 6, 5, 6);
        cmbAddComponent.Name = "cmbAddComponent";
        cmbAddComponent.Size = new Size(253, 38);
        cmbAddComponent.TabIndex = 35;
        cmbAddComponent.SelectionChangeCommitted += cmbAddComponent_SelectionChangeCommitted;
        // 
        // tabsInspector
        // 
        tabsInspector.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        tabsInspector.Controls.Add(tabTransform);
        tabsInspector.Controls.Add(tabSprite);
        tabsInspector.Controls.Add(tabPhysics);
        tabsInspector.Controls.Add(tabCamera);
        tabsInspector.Enabled = false;
        tabsInspector.Location = new Point(1424, 340);
        tabsInspector.Margin = new Padding(5, 6, 5, 6);
        tabsInspector.Name = "tabsInspector";
        tabsInspector.SelectedIndex = 0;
        tabsInspector.Size = new Size(408, 660);
        tabsInspector.TabIndex = 36;
        tabsInspector.SelectedIndexChanged += tabsInspector_SelectedIndexChanged;
        // 
        // tabTransform
        // 
        tabTransform.AutoScroll = true;
        tabTransform.BackColor = Color.FromArgb(56, 56, 56);
        tabTransform.Controls.Add(lblX);
        tabTransform.Controls.Add(numX);
        tabTransform.Controls.Add(lblY);
        tabTransform.Controls.Add(numY);
        tabTransform.Controls.Add(lblW);
        tabTransform.Controls.Add(numW);
        tabTransform.Controls.Add(lblH);
        tabTransform.Controls.Add(numH);
        tabTransform.Controls.Add(lblAngle);
        tabTransform.Controls.Add(numAngle);
        tabTransform.Controls.Add(lblScale);
        tabTransform.Controls.Add(numScale);
        tabTransform.Controls.Add(lblSpaceHint);
        tabTransform.ForeColor = SystemColors.ScrollBar;
        tabTransform.Location = new Point(4, 39);
        tabTransform.Margin = new Padding(5, 6, 5, 6);
        tabTransform.Name = "tabTransform";
        tabTransform.Size = new Size(400, 617);
        tabTransform.TabIndex = 0;
        tabTransform.Text = "Pose";
        // 
        // lblX
        // 
        lblX.Location = new Point(10, 28);
        lblX.Margin = new Padding(5, 0, 5, 0);
        lblX.Name = "lblX";
        lblX.Size = new Size(149, 44);
        lblX.TabIndex = 0;
        lblX.Text = "X";
        // 
        // numX
        // 
        numX.DecimalPlaces = 2;
        numX.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numX.Location = new Point(163, 20);
        numX.Margin = new Padding(5, 6, 5, 6);
        numX.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numX.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
        numX.Name = "numX";
        numX.Size = new Size(185, 35);
        numX.TabIndex = 1;
        // 
        // lblY
        // 
        lblY.Location = new Point(10, 90);
        lblY.Margin = new Padding(5, 0, 5, 0);
        lblY.Name = "lblY";
        lblY.Size = new Size(149, 44);
        lblY.TabIndex = 2;
        lblY.Text = "Y";
        // 
        // numY
        // 
        numY.DecimalPlaces = 2;
        numY.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numY.Location = new Point(163, 82);
        numY.Margin = new Padding(5, 6, 5, 6);
        numY.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numY.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
        numY.Name = "numY";
        numY.Size = new Size(185, 35);
        numY.TabIndex = 3;
        // 
        // lblW
        // 
        lblW.Location = new Point(10, 152);
        lblW.Margin = new Padding(5, 0, 5, 0);
        lblW.Name = "lblW";
        lblW.Size = new Size(149, 44);
        lblW.TabIndex = 4;
        lblW.Text = "Width";
        // 
        // numW
        // 
        numW.DecimalPlaces = 2;
        numW.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numW.Location = new Point(163, 144);
        numW.Margin = new Padding(5, 6, 5, 6);
        numW.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numW.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        numW.Name = "numW";
        numW.Size = new Size(185, 35);
        numW.TabIndex = 5;
        numW.Value = new decimal(new int[] { 1, 0, 0, 131072 });
        // 
        // lblH
        // 
        lblH.BackColor = Color.Transparent;
        lblH.ForeColor = SystemColors.ScrollBar;
        lblH.Location = new Point(13, 215);
        lblH.Margin = new Padding(5, 0, 5, 0);
        lblH.Name = "lblH";
        lblH.Size = new Size(149, 44);
        lblH.TabIndex = 6;
        lblH.Text = "Height";
        // 
        // numH
        // 
        numH.BackColor = Color.FromArgb(42, 42, 42);
        numH.DecimalPlaces = 2;
        numH.ForeColor = Color.Gainsboro;
        numH.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numH.Location = new Point(163, 215);
        numH.Margin = new Padding(5, 6, 5, 6);
        numH.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numH.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        numH.Name = "numH";
        numH.Size = new Size(185, 35);
        numH.TabIndex = 7;
        numH.Value = new decimal(new int[] { 1, 0, 0, 131072 });
        // 
        // lblAngle
        // 
        lblAngle.BackColor = Color.Transparent;
        lblAngle.ForeColor = SystemColors.ScrollBar;
        lblAngle.Location = new Point(10, 279);
        lblAngle.Margin = new Padding(5, 0, 5, 0);
        lblAngle.Name = "lblAngle";
        lblAngle.Size = new Size(149, 44);
        lblAngle.TabIndex = 8;
        lblAngle.Text = "Angle (°)";
        // 
        // numAngle
        // 
        numAngle.BackColor = Color.FromArgb(42, 42, 42);
        numAngle.DecimalPlaces = 2;
        numAngle.ForeColor = Color.Gainsboro;
        numAngle.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numAngle.Location = new Point(163, 279);
        numAngle.Margin = new Padding(5, 6, 5, 6);
        numAngle.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numAngle.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
        numAngle.Name = "numAngle";
        numAngle.Size = new Size(185, 35);
        numAngle.TabIndex = 9;
        // 
        // lblScale
        // 
        lblScale.BackColor = Color.Transparent;
        lblScale.ForeColor = SystemColors.ScrollBar;
        lblScale.Location = new Point(10, 346);
        lblScale.Margin = new Padding(5, 0, 5, 0);
        lblScale.Name = "lblScale";
        lblScale.Size = new Size(149, 44);
        lblScale.TabIndex = 10;
        lblScale.Text = "Scale";
        // 
        // numScale
        // 
        numScale.BackColor = Color.FromArgb(42, 42, 42);
        numScale.DecimalPlaces = 3;
        numScale.ForeColor = Color.Gainsboro;
        numScale.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numScale.Location = new Point(160, 349);
        numScale.Margin = new Padding(5, 6, 5, 6);
        numScale.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numScale.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
        numScale.Name = "numScale";
        numScale.Size = new Size(185, 35);
        numScale.TabIndex = 11;
        numScale.Value = new decimal(new int[] { 1, 0, 0, 196608 });
        // 
        // lblSpaceHint
        // 
        lblSpaceHint.ForeColor = SystemColors.ScrollBar;
        lblSpaceHint.Location = new Point(6, 390);
        lblSpaceHint.Margin = new Padding(5, 0, 5, 0);
        lblSpaceHint.Name = "lblSpaceHint";
        lblSpaceHint.Size = new Size(339, 96);
        lblSpaceHint.TabIndex = 12;
        lblSpaceHint.Text = "World / Local changes position, angle and scale. Size is local.";
        // 
        // tabSprite
        // 
        tabSprite.AutoScroll = true;
        tabSprite.BackColor = Color.FromArgb(56, 56, 56);
        tabSprite.Controls.Add(chkSprite);
        tabSprite.Controls.Add(txtAsset);
        tabSprite.Controls.Add(btnAsset);
        tabSprite.Controls.Add(btnClearAsset);
        tabSprite.Controls.Add(btnImport);
        tabSprite.Controls.Add(lblLayer);
        tabSprite.Controls.Add(numLayer);
        tabSprite.Controls.Add(lblRed);
        tabSprite.Controls.Add(numRed);
        tabSprite.Controls.Add(lblGreen);
        tabSprite.Controls.Add(numGreen);
        tabSprite.Controls.Add(lblBlue);
        tabSprite.Controls.Add(numBlue);
        tabSprite.Controls.Add(lblAlpha);
        tabSprite.Controls.Add(numAlpha);
        tabSprite.ForeColor = Color.Gainsboro;
        tabSprite.Location = new Point(4, 39);
        tabSprite.Margin = new Padding(5, 6, 5, 6);
        tabSprite.Name = "tabSprite";
        tabSprite.Size = new Size(400, 617);
        tabSprite.TabIndex = 1;
        tabSprite.Text = "Sprite";
        // 
        // chkSprite
        // 
        chkSprite.Location = new Point(10, 12);
        chkSprite.Margin = new Padding(5, 6, 5, 6);
        chkSprite.Name = "chkSprite";
        chkSprite.Size = new Size(339, 46);
        chkSprite.TabIndex = 0;
        chkSprite.Text = "Sprite";
        chkSprite.CheckedChanged += Component_CheckedChanged;
        // 
        // txtAsset
        // 
        txtAsset.Location = new Point(10, 68);
        txtAsset.Margin = new Padding(5, 6, 5, 6);
        txtAsset.Name = "txtAsset";
        txtAsset.PlaceholderText = "Solid color";
        txtAsset.ReadOnly = true;
        txtAsset.Size = new Size(335, 35);
        txtAsset.TabIndex = 1;
        // 
        // btnAsset
        // 
        btnAsset.Location = new Point(10, 128);
        btnAsset.Margin = new Padding(5, 6, 5, 6);
        btnAsset.Name = "btnAsset";
        btnAsset.Size = new Size(189, 56);
        btnAsset.TabIndex = 2;
        btnAsset.Text = "Choose PNG...";
        btnAsset.Click += btnAsset_Click;
        // 
        // btnClearAsset
        // 
        btnClearAsset.Location = new Point(206, 128);
        btnClearAsset.Margin = new Padding(5, 6, 5, 6);
        btnClearAsset.Name = "btnClearAsset";
        btnClearAsset.Size = new Size(142, 56);
        btnClearAsset.TabIndex = 3;
        btnClearAsset.Text = "Clear";
        btnClearAsset.Click += btnClearAsset_Click;
        // 
        // btnImport
        // 
        btnImport.Location = new Point(10, 192);
        btnImport.Margin = new Padding(5, 6, 5, 6);
        btnImport.Name = "btnImport";
        btnImport.Size = new Size(338, 56);
        btnImport.TabIndex = 4;
        btnImport.Text = "Import PNG...";
        btnImport.Click += btnImport_Click;
        // 
        // lblLayer
        // 
        lblLayer.Location = new Point(10, 272);
        lblLayer.Margin = new Padding(5, 0, 5, 0);
        lblLayer.Name = "lblLayer";
        lblLayer.Size = new Size(149, 44);
        lblLayer.TabIndex = 5;
        lblLayer.Text = "Layer";
        // 
        // numLayer
        // 
        numLayer.Location = new Point(163, 264);
        numLayer.Margin = new Padding(5, 6, 5, 6);
        numLayer.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        numLayer.Minimum = new decimal(new int[] { int.MinValue, 0, 0, int.MinValue });
        numLayer.Name = "numLayer";
        numLayer.Size = new Size(185, 35);
        numLayer.TabIndex = 6;
        // 
        // lblRed
        // 
        lblRed.Location = new Point(10, 334);
        lblRed.Margin = new Padding(5, 0, 5, 0);
        lblRed.Name = "lblRed";
        lblRed.Size = new Size(149, 44);
        lblRed.TabIndex = 7;
        lblRed.Text = "Red";
        // 
        // numRed
        // 
        numRed.DecimalPlaces = 3;
        numRed.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        numRed.Location = new Point(163, 326);
        numRed.Margin = new Padding(5, 6, 5, 6);
        numRed.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numRed.Name = "numRed";
        numRed.Size = new Size(185, 35);
        numRed.TabIndex = 8;
        // 
        // lblGreen
        // 
        lblGreen.Location = new Point(10, 396);
        lblGreen.Margin = new Padding(5, 0, 5, 0);
        lblGreen.Name = "lblGreen";
        lblGreen.Size = new Size(149, 44);
        lblGreen.TabIndex = 9;
        lblGreen.Text = "Green";
        // 
        // numGreen
        // 
        numGreen.DecimalPlaces = 3;
        numGreen.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        numGreen.Location = new Point(163, 388);
        numGreen.Margin = new Padding(5, 6, 5, 6);
        numGreen.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numGreen.Name = "numGreen";
        numGreen.Size = new Size(185, 35);
        numGreen.TabIndex = 10;
        // 
        // lblBlue
        // 
        lblBlue.Location = new Point(10, 458);
        lblBlue.Margin = new Padding(5, 0, 5, 0);
        lblBlue.Name = "lblBlue";
        lblBlue.Size = new Size(149, 44);
        lblBlue.TabIndex = 11;
        lblBlue.Text = "Blue";
        // 
        // numBlue
        // 
        numBlue.DecimalPlaces = 3;
        numBlue.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        numBlue.Location = new Point(163, 450);
        numBlue.Margin = new Padding(5, 6, 5, 6);
        numBlue.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numBlue.Name = "numBlue";
        numBlue.Size = new Size(185, 35);
        numBlue.TabIndex = 12;
        // 
        // lblAlpha
        // 
        lblAlpha.Location = new Point(10, 520);
        lblAlpha.Margin = new Padding(5, 0, 5, 0);
        lblAlpha.Name = "lblAlpha";
        lblAlpha.Size = new Size(149, 44);
        lblAlpha.TabIndex = 13;
        lblAlpha.Text = "Alpha";
        // 
        // numAlpha
        // 
        numAlpha.DecimalPlaces = 3;
        numAlpha.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        numAlpha.Location = new Point(163, 512);
        numAlpha.Margin = new Padding(5, 6, 5, 6);
        numAlpha.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numAlpha.Name = "numAlpha";
        numAlpha.Size = new Size(185, 35);
        numAlpha.TabIndex = 14;
        // 
        // tabPhysics
        // 
        tabPhysics.AutoScroll = true;
        tabPhysics.Controls.Add(chkBody);
        tabPhysics.Controls.Add(lblBody);
        tabPhysics.Controls.Add(cmbBody);
        tabPhysics.Controls.Add(lblVelocity);
        tabPhysics.Controls.Add(numVelocityX);
        tabPhysics.Controls.Add(numVelocityY);
        tabPhysics.Controls.Add(lblGravity);
        tabPhysics.Controls.Add(numGravity);
        tabPhysics.Controls.Add(lblDamping);
        tabPhysics.Controls.Add(numDamping);
        tabPhysics.Controls.Add(chkFixed);
        tabPhysics.Controls.Add(lblShape);
        tabPhysics.Controls.Add(cmbShape);
        tabPhysics.Controls.Add(chkTrigger);
        tabPhysics.Controls.Add(lblOffset);
        tabPhysics.Controls.Add(numOffsetX);
        tabPhysics.Controls.Add(numOffsetY);
        tabPhysics.Controls.Add(colliderRows);
        tabPhysics.Location = new Point(4, 39);
        tabPhysics.Margin = new Padding(5, 6, 5, 6);
        tabPhysics.Name = "tabPhysics";
        tabPhysics.Size = new Size(400, 617);
        tabPhysics.TabIndex = 2;
        tabPhysics.Text = "Physics";
        tabPhysics.UseVisualStyleBackColor = true;
        // 
        // chkBody
        // 
        chkBody.Location = new Point(10, 12);
        chkBody.Margin = new Padding(5, 6, 5, 6);
        chkBody.Name = "chkBody";
        chkBody.Size = new Size(339, 46);
        chkBody.TabIndex = 0;
        chkBody.Text = "Rigidbody";
        chkBody.CheckedChanged += Component_CheckedChanged;
        // 
        // lblBody
        // 
        lblBody.Location = new Point(10, 76);
        lblBody.Margin = new Padding(5, 0, 5, 0);
        lblBody.Name = "lblBody";
        lblBody.Size = new Size(149, 44);
        lblBody.TabIndex = 1;
        lblBody.Text = "Type";
        // 
        // cmbBody
        // 
        cmbBody.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBody.DropDownWidth = 265;
        cmbBody.Items.AddRange(new object[] { "Static", "Kinematic", "Dynamic" });
        cmbBody.Location = new Point(163, 68);
        cmbBody.Margin = new Padding(5, 6, 5, 6);
        cmbBody.Name = "cmbBody";
        cmbBody.Size = new Size(182, 38);
        cmbBody.TabIndex = 2;
        // 
        // lblVelocity
        // 
        lblVelocity.Location = new Point(10, 138);
        lblVelocity.Margin = new Padding(5, 0, 5, 0);
        lblVelocity.Name = "lblVelocity";
        lblVelocity.Size = new Size(103, 44);
        lblVelocity.TabIndex = 3;
        lblVelocity.Text = "Velocity";
        // 
        // numVelocityX
        // 
        numVelocityX.DecimalPlaces = 3;
        numVelocityX.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numVelocityX.Location = new Point(117, 130);
        numVelocityX.Margin = new Padding(5, 6, 5, 6);
        numVelocityX.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numVelocityX.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numVelocityX.Name = "numVelocityX";
        numVelocityX.Size = new Size(113, 35);
        numVelocityX.TabIndex = 4;
        // 
        // numVelocityY
        // 
        numVelocityY.DecimalPlaces = 3;
        numVelocityY.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numVelocityY.Location = new Point(235, 130);
        numVelocityY.Margin = new Padding(5, 6, 5, 6);
        numVelocityY.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numVelocityY.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numVelocityY.Name = "numVelocityY";
        numVelocityY.Size = new Size(113, 35);
        numVelocityY.TabIndex = 5;
        // 
        // lblGravity
        // 
        lblGravity.Location = new Point(10, 200);
        lblGravity.Margin = new Padding(5, 0, 5, 0);
        lblGravity.Name = "lblGravity";
        lblGravity.Size = new Size(149, 44);
        lblGravity.TabIndex = 6;
        lblGravity.Text = "Gravity scale";
        // 
        // numGravity
        // 
        numGravity.DecimalPlaces = 3;
        numGravity.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numGravity.Location = new Point(163, 192);
        numGravity.Margin = new Padding(5, 6, 5, 6);
        numGravity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numGravity.Name = "numGravity";
        numGravity.Size = new Size(185, 35);
        numGravity.TabIndex = 7;
        // 
        // lblDamping
        // 
        lblDamping.Location = new Point(10, 262);
        lblDamping.Margin = new Padding(5, 0, 5, 0);
        lblDamping.Name = "lblDamping";
        lblDamping.Size = new Size(149, 44);
        lblDamping.TabIndex = 8;
        lblDamping.Text = "Damping";
        // 
        // numDamping
        // 
        numDamping.DecimalPlaces = 3;
        numDamping.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numDamping.Location = new Point(163, 254);
        numDamping.Margin = new Padding(5, 6, 5, 6);
        numDamping.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numDamping.Name = "numDamping";
        numDamping.Size = new Size(185, 35);
        numDamping.TabIndex = 9;
        // 
        // chkFixed
        // 
        chkFixed.Location = new Point(10, 314);
        chkFixed.Margin = new Padding(5, 6, 5, 6);
        chkFixed.Name = "chkFixed";
        chkFixed.Size = new Size(339, 46);
        chkFixed.TabIndex = 10;
        chkFixed.Text = "Fixed rotation";
        // 
        // lblShape
        // 
        lblShape.Location = new Point(10, 378);
        lblShape.Margin = new Padding(5, 0, 5, 0);
        lblShape.Name = "lblShape";
        lblShape.Size = new Size(149, 44);
        lblShape.TabIndex = 11;
        lblShape.Text = "Collider";
        // 
        // cmbShape
        // 
        cmbShape.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbShape.DropDownWidth = 265;
        cmbShape.Items.AddRange(new object[] { "None", "Box", "Circle" });
        cmbShape.Location = new Point(163, 370);
        cmbShape.Margin = new Padding(5, 6, 5, 6);
        cmbShape.Name = "cmbShape";
        cmbShape.Size = new Size(182, 38);
        cmbShape.TabIndex = 12;
        cmbShape.SelectedIndexChanged += Component_CheckedChanged;
        // 
        // chkTrigger
        // 
        chkTrigger.Location = new Point(10, 430);
        chkTrigger.Margin = new Padding(5, 6, 5, 6);
        chkTrigger.Name = "chkTrigger";
        chkTrigger.Size = new Size(339, 46);
        chkTrigger.TabIndex = 13;
        chkTrigger.Text = "Is Trigger";
        // 
        // lblOffset
        // 
        lblOffset.Location = new Point(10, 496);
        lblOffset.Margin = new Padding(5, 0, 5, 0);
        lblOffset.Name = "lblOffset";
        lblOffset.Size = new Size(103, 44);
        lblOffset.TabIndex = 14;
        lblOffset.Text = "Offset";
        // 
        // numOffsetX
        // 
        numOffsetX.DecimalPlaces = 3;
        numOffsetX.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numOffsetX.Location = new Point(117, 488);
        numOffsetX.Margin = new Padding(5, 6, 5, 6);
        numOffsetX.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numOffsetX.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numOffsetX.Name = "numOffsetX";
        numOffsetX.Size = new Size(113, 35);
        numOffsetX.TabIndex = 15;
        // 
        // numOffsetY
        // 
        numOffsetY.DecimalPlaces = 3;
        numOffsetY.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numOffsetY.Location = new Point(235, 488);
        numOffsetY.Margin = new Padding(5, 6, 5, 6);
        numOffsetY.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numOffsetY.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numOffsetY.Name = "numOffsetY";
        numOffsetY.Size = new Size(113, 35);
        numOffsetY.TabIndex = 16;
        // 
        // colliderRows
        // 
        colliderRows.AutoSize = true;
        colliderRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        colliderRows.Controls.Add(boxFields);
        colliderRows.Controls.Add(circleFields);
        colliderRows.Controls.Add(materialFields);
        colliderRows.FlowDirection = FlowDirection.TopDown;
        colliderRows.Location = new Point(0, 550);
        colliderRows.Margin = new Padding(5, 6, 5, 6);
        colliderRows.Name = "colliderRows";
        colliderRows.Size = new Size(350, 362);
        colliderRows.TabIndex = 17;
        colliderRows.WrapContents = false;
        // 
        // boxFields
        // 
        boxFields.Controls.Add(chkAutoBox);
        boxFields.Controls.Add(lblBox);
        boxFields.Controls.Add(numBoxX);
        boxFields.Controls.Add(numBoxY);
        boxFields.Location = new Point(0, 0);
        boxFields.Margin = new Padding(0);
        boxFields.Name = "boxFields";
        boxFields.Size = new Size(350, 120);
        boxFields.TabIndex = 0;
        // 
        // chkAutoBox
        // 
        chkAutoBox.Location = new Point(10, 0);
        chkAutoBox.Margin = new Padding(5, 6, 5, 6);
        chkAutoBox.Name = "chkAutoBox";
        chkAutoBox.Size = new Size(339, 46);
        chkAutoBox.TabIndex = 0;
        chkAutoBox.Text = "Match sprite size";
        chkAutoBox.CheckedChanged += Component_CheckedChanged;
        // 
        // lblBox
        // 
        lblBox.Location = new Point(10, 64);
        lblBox.Margin = new Padding(5, 0, 5, 0);
        lblBox.Name = "lblBox";
        lblBox.Size = new Size(103, 44);
        lblBox.TabIndex = 1;
        lblBox.Text = "Size";
        // 
        // numBoxX
        // 
        numBoxX.DecimalPlaces = 3;
        numBoxX.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numBoxX.Location = new Point(117, 56);
        numBoxX.Margin = new Padding(5, 6, 5, 6);
        numBoxX.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numBoxX.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
        numBoxX.Name = "numBoxX";
        numBoxX.Size = new Size(113, 35);
        numBoxX.TabIndex = 2;
        numBoxX.Value = new decimal(new int[] { 1, 0, 0, 196608 });
        // 
        // numBoxY
        // 
        numBoxY.DecimalPlaces = 3;
        numBoxY.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numBoxY.Location = new Point(235, 56);
        numBoxY.Margin = new Padding(5, 6, 5, 6);
        numBoxY.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numBoxY.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
        numBoxY.Name = "numBoxY";
        numBoxY.Size = new Size(113, 35);
        numBoxY.TabIndex = 3;
        numBoxY.Value = new decimal(new int[] { 1, 0, 0, 196608 });
        // 
        // circleFields
        // 
        circleFields.Controls.Add(lblRadius);
        circleFields.Controls.Add(numRadius);
        circleFields.Location = new Point(0, 120);
        circleFields.Margin = new Padding(0);
        circleFields.Name = "circleFields";
        circleFields.Size = new Size(350, 62);
        circleFields.TabIndex = 1;
        // 
        // lblRadius
        // 
        lblRadius.Location = new Point(10, 8);
        lblRadius.Margin = new Padding(5, 0, 5, 0);
        lblRadius.Name = "lblRadius";
        lblRadius.Size = new Size(149, 44);
        lblRadius.TabIndex = 0;
        lblRadius.Text = "Radius";
        // 
        // numRadius
        // 
        numRadius.DecimalPlaces = 3;
        numRadius.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numRadius.Location = new Point(163, 0);
        numRadius.Margin = new Padding(5, 6, 5, 6);
        numRadius.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numRadius.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
        numRadius.Name = "numRadius";
        numRadius.Size = new Size(185, 35);
        numRadius.TabIndex = 1;
        numRadius.Value = new decimal(new int[] { 1, 0, 0, 196608 });
        // 
        // materialFields
        // 
        materialFields.Controls.Add(lblDensity);
        materialFields.Controls.Add(numDensity);
        materialFields.Controls.Add(lblFriction);
        materialFields.Controls.Add(numFriction);
        materialFields.Controls.Add(lblBounce);
        materialFields.Controls.Add(numBounce);
        materialFields.Location = new Point(0, 182);
        materialFields.Margin = new Padding(0);
        materialFields.Name = "materialFields";
        materialFields.Size = new Size(350, 180);
        materialFields.TabIndex = 2;
        // 
        // lblDensity
        // 
        lblDensity.Location = new Point(10, 8);
        lblDensity.Margin = new Padding(5, 0, 5, 0);
        lblDensity.Name = "lblDensity";
        lblDensity.Size = new Size(149, 44);
        lblDensity.TabIndex = 0;
        lblDensity.Text = "Density";
        // 
        // numDensity
        // 
        numDensity.DecimalPlaces = 3;
        numDensity.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numDensity.Location = new Point(163, 0);
        numDensity.Margin = new Padding(5, 6, 5, 6);
        numDensity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numDensity.Name = "numDensity";
        numDensity.Size = new Size(185, 35);
        numDensity.TabIndex = 1;
        // 
        // lblFriction
        // 
        lblFriction.Location = new Point(10, 70);
        lblFriction.Margin = new Padding(5, 0, 5, 0);
        lblFriction.Name = "lblFriction";
        lblFriction.Size = new Size(149, 44);
        lblFriction.TabIndex = 2;
        lblFriction.Text = "Friction";
        // 
        // numFriction
        // 
        numFriction.DecimalPlaces = 3;
        numFriction.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numFriction.Location = new Point(163, 62);
        numFriction.Margin = new Padding(5, 6, 5, 6);
        numFriction.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numFriction.Name = "numFriction";
        numFriction.Size = new Size(185, 35);
        numFriction.TabIndex = 3;
        // 
        // lblBounce
        // 
        lblBounce.Location = new Point(10, 132);
        lblBounce.Margin = new Padding(5, 0, 5, 0);
        lblBounce.Name = "lblBounce";
        lblBounce.Size = new Size(149, 44);
        lblBounce.TabIndex = 4;
        lblBounce.Text = "Restitution";
        // 
        // numBounce
        // 
        numBounce.DecimalPlaces = 3;
        numBounce.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        numBounce.Location = new Point(163, 124);
        numBounce.Margin = new Padding(5, 6, 5, 6);
        numBounce.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numBounce.Name = "numBounce";
        numBounce.Size = new Size(185, 35);
        numBounce.TabIndex = 5;
        // 
        // tabCamera
        // 
        tabCamera.AutoScroll = true;
        tabCamera.Controls.Add(chkCamera);
        tabCamera.Controls.Add(chkActive);
        tabCamera.Controls.Add(lblCameraZoom);
        tabCamera.Controls.Add(numCameraZoom);
        tabCamera.Controls.Add(lblTarget);
        tabCamera.Controls.Add(cmbFollow);
        tabCamera.Controls.Add(lblFollow);
        tabCamera.Controls.Add(numFollowX);
        tabCamera.Controls.Add(numFollowY);
        tabCamera.Controls.Add(lblCameraPreview);
        tabCamera.Controls.Add(pnlCameraPreview);
        tabCamera.Controls.Add(lblGameCameraHint);
        tabCamera.Location = new Point(4, 39);
        tabCamera.Margin = new Padding(5, 6, 5, 6);
        tabCamera.Name = "tabCamera";
        tabCamera.Size = new Size(400, 617);
        tabCamera.TabIndex = 3;
        tabCamera.Text = "Camera";
        tabCamera.UseVisualStyleBackColor = true;
        // 
        // chkCamera
        // 
        chkCamera.Location = new Point(10, 12);
        chkCamera.Margin = new Padding(5, 6, 5, 6);
        chkCamera.Name = "chkCamera";
        chkCamera.Size = new Size(339, 46);
        chkCamera.TabIndex = 0;
        chkCamera.Text = "Camera";
        chkCamera.CheckedChanged += Component_CheckedChanged;
        // 
        // chkActive
        // 
        chkActive.Location = new Point(10, 64);
        chkActive.Margin = new Padding(5, 6, 5, 6);
        chkActive.Name = "chkActive";
        chkActive.Size = new Size(339, 46);
        chkActive.TabIndex = 1;
        chkActive.Text = "Active game camera";
        // 
        // lblCameraZoom
        // 
        lblCameraZoom.Location = new Point(10, 128);
        lblCameraZoom.Margin = new Padding(5, 0, 5, 0);
        lblCameraZoom.Name = "lblCameraZoom";
        lblCameraZoom.Size = new Size(149, 44);
        lblCameraZoom.TabIndex = 2;
        lblCameraZoom.Text = "Lens zoom";
        // 
        // numCameraZoom
        // 
        numCameraZoom.DecimalPlaces = 3;
        numCameraZoom.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numCameraZoom.Location = new Point(163, 120);
        numCameraZoom.Margin = new Padding(5, 6, 5, 6);
        numCameraZoom.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        numCameraZoom.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
        numCameraZoom.Name = "numCameraZoom";
        numCameraZoom.Size = new Size(185, 35);
        numCameraZoom.TabIndex = 3;
        numCameraZoom.Value = new decimal(new int[] { 1, 0, 0, 196608 });
        // 
        // lblTarget
        // 
        lblTarget.Location = new Point(10, 190);
        lblTarget.Margin = new Padding(5, 0, 5, 0);
        lblTarget.Name = "lblTarget";
        lblTarget.Size = new Size(149, 44);
        lblTarget.TabIndex = 4;
        lblTarget.Text = "Follow";
        // 
        // cmbFollow
        // 
        cmbFollow.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFollow.DropDownWidth = 265;
        cmbFollow.Location = new Point(163, 182);
        cmbFollow.Margin = new Padding(5, 6, 5, 6);
        cmbFollow.Name = "cmbFollow";
        cmbFollow.Size = new Size(182, 38);
        cmbFollow.TabIndex = 5;
        cmbFollow.SelectedIndexChanged += Component_CheckedChanged;
        // 
        // lblFollow
        // 
        lblFollow.Location = new Point(10, 252);
        lblFollow.Margin = new Padding(5, 0, 5, 0);
        lblFollow.Name = "lblFollow";
        lblFollow.Size = new Size(103, 44);
        lblFollow.TabIndex = 6;
        lblFollow.Text = "Offset";
        // 
        // numFollowX
        // 
        numFollowX.DecimalPlaces = 3;
        numFollowX.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numFollowX.Location = new Point(117, 244);
        numFollowX.Margin = new Padding(5, 6, 5, 6);
        numFollowX.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numFollowX.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numFollowX.Name = "numFollowX";
        numFollowX.Size = new Size(113, 35);
        numFollowX.TabIndex = 7;
        // 
        // numFollowY
        // 
        numFollowY.DecimalPlaces = 3;
        numFollowY.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numFollowY.Location = new Point(235, 244);
        numFollowY.Margin = new Padding(5, 6, 5, 6);
        numFollowY.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numFollowY.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
        numFollowY.Name = "numFollowY";
        numFollowY.Size = new Size(113, 35);
        numFollowY.TabIndex = 8;
        // 
        // lblCameraPreview
        // 
        lblCameraPreview.Location = new Point(10, 314);
        lblCameraPreview.Margin = new Padding(5, 0, 5, 0);
        lblCameraPreview.Name = "lblCameraPreview";
        lblCameraPreview.Size = new Size(338, 42);
        lblCameraPreview.TabIndex = 9;
        lblCameraPreview.Text = "Camera Preview";
        lblCameraPreview.Visible = false;
        // 
        // pnlCameraPreview
        // 
        pnlCameraPreview.BackColor = Color.Black;
        pnlCameraPreview.Location = new Point(10, 360);
        pnlCameraPreview.Margin = new Padding(5, 6, 5, 6);
        pnlCameraPreview.Name = "pnlCameraPreview";
        pnlCameraPreview.Size = new Size(338, 222);
        pnlCameraPreview.TabIndex = 10;
        pnlCameraPreview.Visible = false;
        pnlCameraPreview.HandleDestroyed += pnlCameraPreview_HandleDestroyed;
        pnlCameraPreview.Resize += pnlCameraPreview_Resize;
        // 
        // lblGameCameraHint
        // 
        lblGameCameraHint.Location = new Point(10, 596);
        lblGameCameraHint.Margin = new Padding(5, 0, 5, 0);
        lblGameCameraHint.Name = "lblGameCameraHint";
        lblGameCameraHint.Size = new Size(338, 122);
        lblGameCameraHint.TabIndex = 11;
        lblGameCameraHint.Text = "Play uses the active camera. Free View only changes your editor view.";
        // 
        // btnApply
        // 
        btnApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnApply.BackColor = Color.FromArgb(80, 80, 80);
        btnApply.Enabled = false;
        btnApply.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnApply.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnApply.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnApply.FlatStyle = FlatStyle.Flat;
        btnApply.ForeColor = SystemColors.ScrollBar;
        btnApply.Location = new Point(1424, 1018);
        btnApply.Margin = new Padding(5, 6, 5, 6);
        btnApply.Name = "btnApply";
        btnApply.Size = new Size(408, 56);
        btnApply.TabIndex = 37;
        btnApply.Text = "Apply";
        btnApply.UseVisualStyleBackColor = false;
        btnApply.Click += btnApply_Click;
        // 
        // btnOpen
        // 
        btnOpen.BackColor = Color.FromArgb(80, 80, 80);
        btnOpen.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnOpen.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnOpen.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnOpen.FlatStyle = FlatStyle.Flat;
        btnOpen.ForeColor = SystemColors.ScrollBar;
        btnOpen.Location = new Point(21, 20);
        btnOpen.Margin = new Padding(5, 6, 5, 6);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(151, 64);
        btnOpen.TabIndex = 0;
        btnOpen.Text = "Open...";
        cameraHelp.SetToolTip(btnOpen, "Open project (Ctrl+O)");
        btnOpen.UseVisualStyleBackColor = false;
        btnOpen.Click += btnOpen_Click;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(80, 80, 80);
        btnSave.Enabled = false;
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnSave.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = SystemColors.ScrollBar;
        btnSave.Location = new Point(180, 20);
        btnSave.Margin = new Padding(5, 6, 5, 6);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(129, 64);
        btnSave.TabIndex = 1;
        btnSave.Text = "Save";
        cameraHelp.SetToolTip(btnSave, "Save current scene (Ctrl+S)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnUndo
        // 
        btnUndo.BackColor = Color.FromArgb(80, 80, 80);
        btnUndo.Enabled = false;
        btnUndo.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnUndo.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnUndo.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnUndo.FlatStyle = FlatStyle.Flat;
        btnUndo.ForeColor = SystemColors.ScrollBar;
        btnUndo.Location = new Point(338, 20);
        btnUndo.Margin = new Padding(5, 6, 5, 6);
        btnUndo.Name = "btnUndo";
        btnUndo.Size = new Size(120, 64);
        btnUndo.TabIndex = 2;
        btnUndo.Text = "Undo";
        cameraHelp.SetToolTip(btnUndo, "Undo (Ctrl+Z)");
        btnUndo.UseVisualStyleBackColor = false;
        btnUndo.Click += btnUndo_Click;
        // 
        // btnRedo
        // 
        btnRedo.BackColor = Color.FromArgb(80, 80, 80);
        btnRedo.Enabled = false;
        btnRedo.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnRedo.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnRedo.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnRedo.FlatStyle = FlatStyle.Flat;
        btnRedo.ForeColor = SystemColors.ScrollBar;
        btnRedo.Location = new Point(466, 20);
        btnRedo.Margin = new Padding(5, 6, 5, 6);
        btnRedo.Name = "btnRedo";
        btnRedo.Size = new Size(120, 64);
        btnRedo.TabIndex = 3;
        btnRedo.Text = "Redo";
        cameraHelp.SetToolTip(btnRedo, "Redo (Ctrl+Y or Ctrl+Shift+Z)");
        btnRedo.UseVisualStyleBackColor = false;
        btnRedo.Click += btnRedo_Click;
        // 
        // btnValidate
        // 
        btnValidate.BackColor = Color.FromArgb(80, 80, 80);
        btnValidate.Enabled = false;
        btnValidate.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnValidate.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnValidate.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnValidate.FlatStyle = FlatStyle.Flat;
        btnValidate.ForeColor = SystemColors.ScrollBar;
        btnValidate.Location = new Point(615, 20);
        btnValidate.Margin = new Padding(5, 6, 5, 6);
        btnValidate.Name = "btnValidate";
        btnValidate.Size = new Size(163, 64);
        btnValidate.TabIndex = 4;
        btnValidate.Text = "Validate";
        btnValidate.UseVisualStyleBackColor = false;
        btnValidate.Click += btnValidate_Click;
        // 
        // btnBuild
        // 
        btnBuild.BackColor = Color.FromArgb(80, 80, 80);
        btnBuild.Enabled = false;
        btnBuild.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnBuild.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnBuild.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnBuild.FlatStyle = FlatStyle.Flat;
        btnBuild.ForeColor = SystemColors.ScrollBar;
        btnBuild.Location = new Point(787, 20);
        btnBuild.Margin = new Padding(5, 6, 5, 6);
        btnBuild.Name = "btnBuild";
        btnBuild.Size = new Size(123, 64);
        btnBuild.TabIndex = 5;
        btnBuild.Text = "Build";
        btnBuild.UseVisualStyleBackColor = false;
        btnBuild.Click += btnBuild_Click;
        // 
        // btnPlay
        // 
        btnPlay.BackColor = Color.FromArgb(80, 80, 80);
        btnPlay.Enabled = false;
        btnPlay.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnPlay.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnPlay.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnPlay.FlatStyle = FlatStyle.Flat;
        btnPlay.ForeColor = SystemColors.ScrollBar;
        btnPlay.Location = new Point(919, 20);
        btnPlay.Margin = new Padding(5, 6, 5, 6);
        btnPlay.Name = "btnPlay";
        btnPlay.Size = new Size(178, 64);
        btnPlay.TabIndex = 6;
        btnPlay.Text = "Play Scene";
        btnPlay.UseVisualStyleBackColor = false;
        btnPlay.Click += btnPlay_Click;
        // 
        // btnPlayProject
        // 
        btnPlayProject.BackColor = Color.FromArgb(80, 80, 80);
        btnPlayProject.Enabled = false;
        btnPlayProject.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnPlayProject.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnPlayProject.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnPlayProject.FlatStyle = FlatStyle.Flat;
        btnPlayProject.ForeColor = SystemColors.ScrollBar;
        btnPlayProject.Location = new Point(1106, 20);
        btnPlayProject.Margin = new Padding(5, 6, 5, 6);
        btnPlayProject.Name = "btnPlayProject";
        btnPlayProject.Size = new Size(185, 64);
        btnPlayProject.TabIndex = 7;
        btnPlayProject.Text = "Play Project";
        btnPlayProject.UseVisualStyleBackColor = false;
        btnPlayProject.Click += btnPlayProject_Click;
        // 
        // btnStop
        // 
        btnStop.BackColor = Color.FromArgb(80, 80, 80);
        btnStop.Enabled = false;
        btnStop.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnStop.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnStop.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.ForeColor = SystemColors.ScrollBar;
        btnStop.Location = new Point(1299, 20);
        btnStop.Margin = new Padding(5, 6, 5, 6);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(120, 64);
        btnStop.TabIndex = 8;
        btnStop.Text = "Stop";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += btnStop_Click;
        // 
        // btnPause
        // 
        btnPause.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPause.BackColor = Color.FromArgb(80, 80, 80);
        btnPause.Enabled = false;
        btnPause.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnPause.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnPause.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnPause.FlatStyle = FlatStyle.Flat;
        btnPause.ForeColor = SystemColors.ScrollBar;
        btnPause.Location = new Point(896, 96);
        btnPause.Margin = new Padding(5, 6, 5, 6);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(141, 58);
        btnPause.TabIndex = 9;
        btnPause.Text = "Pause";
        btnPause.UseVisualStyleBackColor = false;
        btnPause.Click += btnPause_Click;
        // 
        // btnStep
        // 
        btnStep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnStep.BackColor = Color.FromArgb(80, 80, 80);
        btnStep.Enabled = false;
        btnStep.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnStep.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnStep.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnStep.FlatStyle = FlatStyle.Flat;
        btnStep.ForeColor = SystemColors.ScrollBar;
        btnStep.Location = new Point(1047, 96);
        btnStep.Margin = new Padding(5, 6, 5, 6);
        btnStep.Name = "btnStep";
        btnStep.Size = new Size(106, 58);
        btnStep.TabIndex = 10;
        btnStep.Text = "Step";
        btnStep.UseVisualStyleBackColor = false;
        btnStep.Click += btnStep_Click;
        // 
        // lblRuntime
        // 
        lblRuntime.AutoEllipsis = true;
        lblRuntime.Dock = DockStyle.Bottom;
        lblRuntime.ForeColor = Color.WhiteSmoke;
        lblRuntime.Location = new Point(0, 819);
        lblRuntime.Margin = new Padding(5, 0, 5, 0);
        lblRuntime.Name = "lblRuntime";
        lblRuntime.Size = new Size(1005, 56);
        lblRuntime.TabIndex = 2;
        lblRuntime.TextAlign = ContentAlignment.MiddleCenter;
        lblRuntime.Visible = false;
        // 
        // lblEntities
        // 
        lblEntities.BackColor = Color.Transparent;
        lblEntities.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblEntities.ForeColor = Color.Gainsboro;
        lblEntities.Location = new Point(21, 110);
        lblEntities.Margin = new Padding(5, 0, 5, 0);
        lblEntities.Name = "lblEntities";
        lblEntities.Size = new Size(343, 46);
        lblEntities.TabIndex = 11;
        lblEntities.Text = "Hierarchy";
        // 
        // treeEntities
        // 
        treeEntities.AllowDrop = true;
        treeEntities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        treeEntities.BackColor = Color.FromArgb(56, 56, 56);
        treeEntities.ForeColor = Color.Gainsboro;
        treeEntities.FullRowSelect = true;
        treeEntities.HideSelection = false;
        treeEntities.ItemHeight = 23;
        treeEntities.Location = new Point(21, 164);
        treeEntities.Margin = new Padding(5, 6, 5, 6);
        treeEntities.Name = "treeEntities";
        treeEntities.ShowLines = false;
        treeEntities.ShowNodeToolTips = true;
        treeEntities.Size = new Size(340, 712);
        treeEntities.TabIndex = 12;
        cameraHelp.SetToolTip(treeEntities, "Drag onto a parent, or onto the scene to detach.");
        treeEntities.ItemDrag += treeEntities_ItemDrag;
        treeEntities.AfterSelect += treeEntities_AfterSelect;
        treeEntities.DragDrop += treeEntities_DragDrop;
        treeEntities.DragEnter += treeEntities_DragOver;
        treeEntities.DragOver += treeEntities_DragOver;
        // 
        // lblParent
        // 
        lblParent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblParent.BackColor = Color.Transparent;
        lblParent.ForeColor = SystemColors.ScrollBar;
        lblParent.Location = new Point(21, 958);
        lblParent.Margin = new Padding(5, 0, 5, 0);
        lblParent.Name = "lblParent";
        lblParent.Size = new Size(89, 44);
        lblParent.TabIndex = 13;
        lblParent.Text = "Parent";
        // 
        // cmbParent
        // 
        cmbParent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbParent.BackColor = Color.FromArgb(42, 42, 42);
        cmbParent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbParent.DropDownWidth = 245;
        cmbParent.Enabled = false;
        cmbParent.FlatStyle = FlatStyle.Flat;
        cmbParent.ForeColor = Color.Gainsboro;
        cmbParent.Location = new Point(110, 950);
        cmbParent.Margin = new Padding(5, 6, 5, 6);
        cmbParent.Name = "cmbParent";
        cmbParent.Size = new Size(251, 38);
        cmbParent.TabIndex = 14;
        cmbParent.SelectionChangeCommitted += cmbParent_SelectionChangeCommitted;
        // 
        // cmbSpace
        // 
        cmbSpace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbSpace.BackColor = Color.FromArgb(42, 42, 42);
        cmbSpace.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSpace.FlatStyle = FlatStyle.Flat;
        cmbSpace.ForeColor = Color.Gainsboro;
        cmbSpace.Items.AddRange(new object[] { "World", "Local" });
        cmbSpace.Location = new Point(1568, 102);
        cmbSpace.Margin = new Padding(5, 6, 5, 6);
        cmbSpace.Name = "cmbSpace";
        cmbSpace.Size = new Size(261, 38);
        cmbSpace.TabIndex = 25;
        cameraHelp.SetToolTip(cmbSpace, "Position, angle and scale relative to the scene or parent. Dimensions are always local.");
        cmbSpace.SelectionChangeCommitted += cmbSpace_SelectionChangeCommitted;
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.BackColor = Color.FromArgb(80, 80, 80);
        btnAdd.Enabled = false;
        btnAdd.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnAdd.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = SystemColors.ScrollBar;
        btnAdd.Location = new Point(21, 1020);
        btnAdd.Margin = new Padding(5, 6, 5, 6);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(96, 62);
        btnAdd.TabIndex = 15;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnCopy
        // 
        btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCopy.BackColor = Color.FromArgb(80, 80, 80);
        btnCopy.Enabled = false;
        btnCopy.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnCopy.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnCopy.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnCopy.FlatStyle = FlatStyle.Flat;
        btnCopy.ForeColor = SystemColors.ScrollBar;
        btnCopy.Location = new Point(125, 1020);
        btnCopy.Margin = new Padding(5, 6, 5, 6);
        btnCopy.Name = "btnCopy";
        btnCopy.Size = new Size(106, 62);
        btnCopy.TabIndex = 16;
        btnCopy.Text = "Copy";
        btnCopy.UseVisualStyleBackColor = false;
        btnCopy.Click += btnCopy_Click;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.BackColor = Color.FromArgb(80, 80, 80);
        btnDelete.Enabled = false;
        btnDelete.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnDelete.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = SystemColors.ScrollBar;
        btnDelete.Location = new Point(240, 1020);
        btnDelete.Margin = new Padding(5, 6, 5, 6);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(123, 62);
        btnDelete.TabIndex = 17;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // lblScene
        // 
        lblScene.BackColor = Color.Transparent;
        lblScene.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblScene.ForeColor = Color.Gainsboro;
        lblScene.Location = new Point(374, 98);
        lblScene.Margin = new Padding(5, 0, 5, 0);
        lblScene.Name = "lblScene";
        lblScene.Size = new Size(97, 46);
        lblScene.TabIndex = 18;
        lblScene.Text = "Scene";
        // 
        // cmbScene
        // 
        cmbScene.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbScene.BackColor = Color.FromArgb(42, 42, 42);
        cmbScene.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScene.Enabled = false;
        cmbScene.FlatStyle = FlatStyle.Flat;
        cmbScene.ForeColor = Color.Gainsboro;
        cmbScene.Location = new Point(473, 102);
        cmbScene.Margin = new Padding(5, 6, 5, 6);
        cmbScene.Name = "cmbScene";
        cmbScene.Size = new Size(406, 38);
        cmbScene.TabIndex = 19;
        cmbScene.SelectionChangeCommitted += cmbScene_SelectionChangeCommitted;
        // 
        // tabsViewport
        // 
        tabsViewport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabsViewport.Controls.Add(tabScene);
        tabsViewport.Controls.Add(tabGame);
        tabsViewport.Location = new Point(387, 164);
        tabsViewport.Margin = new Padding(5, 6, 5, 6);
        tabsViewport.Name = "tabsViewport";
        tabsViewport.SelectedIndex = 0;
        tabsViewport.Size = new Size(1013, 918);
        tabsViewport.TabIndex = 20;
        // 
        // tabScene
        // 
        tabScene.Controls.Add(pnlScene);
        tabScene.Controls.Add(toolBar);
        tabScene.Controls.Add(cameraBar);
        tabScene.Location = new Point(4, 39);
        tabScene.Margin = new Padding(5, 6, 5, 6);
        tabScene.Name = "tabScene";
        tabScene.Size = new Size(1005, 875);
        tabScene.TabIndex = 0;
        tabScene.Text = "Scene";
        // 
        // pnlScene
        // 
        pnlScene.BackColor = Color.FromArgb(28, 33, 41);
        pnlScene.Controls.Add(lblSceneStatus);
        pnlScene.Dock = DockStyle.Fill;
        pnlScene.Location = new Point(0, 101);
        pnlScene.Margin = new Padding(5, 6, 5, 6);
        pnlScene.Name = "pnlScene";
        pnlScene.Size = new Size(1005, 774);
        pnlScene.TabIndex = 0;
        pnlScene.VisibleChanged += pnlScene_VisibleChanged;
        pnlScene.HandleCreated += pnlScene_HandleCreated;
        pnlScene.HandleDestroyed += pnlScene_HandleDestroyed;
        pnlScene.LostFocus += pnlScene_LostFocus;
        pnlScene.MouseWheel += pnlScene_MouseWheel;
        pnlScene.Resize += pnlScene_Resize;
        // 
        // lblSceneStatus
        // 
        lblSceneStatus.BackColor = Color.Transparent;
        lblSceneStatus.Dock = DockStyle.Fill;
        lblSceneStatus.FlatStyle = FlatStyle.Flat;
        lblSceneStatus.ForeColor = Color.Gainsboro;
        lblSceneStatus.Location = new Point(0, 0);
        lblSceneStatus.Margin = new Padding(5, 0, 5, 0);
        lblSceneStatus.Name = "lblSceneStatus";
        lblSceneStatus.Size = new Size(1005, 774);
        lblSceneStatus.TabIndex = 0;
        lblSceneStatus.Text = "Open a project to preview its scene.";
        lblSceneStatus.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // toolBar
        // 
        toolBar.AutoSize = true;
        toolBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        toolBar.Controls.Add(btnSelect);
        toolBar.Controls.Add(btnMove);
        toolBar.Controls.Add(btnRotate);
        toolBar.Controls.Add(btnResize);
        toolBar.Controls.Add(lblSnap);
        toolBar.Dock = DockStyle.Top;
        toolBar.Enabled = false;
        toolBar.Location = new Point(0, 68);
        toolBar.Name = "toolBar";
        toolBar.Padding = new Padding(0, 0, 0, 3);
        toolBar.Size = new Size(1005, 33);
        toolBar.TabIndex = 1;
        // 
        // btnSelect
        // 
        btnSelect.AccessibleName = "Select";
        btnSelect.FlatAppearance.BorderSize = 0;
        btnSelect.FlatStyle = FlatStyle.Flat;
        btnSelect.Location = new Point(0, 1);
        btnSelect.Margin = new Padding(0, 1, 3, 1);
        btnSelect.Name = "btnSelect";
        btnSelect.Size = new Size(32, 28);
        btnSelect.TabIndex = 0;
        cameraHelp.SetToolTip(btnSelect, "Select (Q) — Click empty space to clear the selection.");
        btnSelect.Click += btnSelect_Click;
        btnSelect.Paint += toolButton_Paint;
        // 
        // btnMove
        // 
        btnMove.AccessibleName = "Move";
        btnMove.FlatAppearance.BorderSize = 0;
        btnMove.FlatStyle = FlatStyle.Flat;
        btnMove.Location = new Point(35, 1);
        btnMove.Margin = new Padding(0, 1, 3, 1);
        btnMove.Name = "btnMove";
        btnMove.Size = new Size(32, 28);
        btnMove.TabIndex = 1;
        cameraHelp.SetToolTip(btnMove, "Move (W) — Drag a sprite or camera. Red locks X, green locks Y. Hold Ctrl to snap.");
        btnMove.Click += btnMove_Click;
        btnMove.Paint += toolButton_Paint;
        // 
        // btnRotate
        // 
        btnRotate.AccessibleName = "Rotate";
        btnRotate.FlatAppearance.BorderSize = 0;
        btnRotate.FlatStyle = FlatStyle.Flat;
        btnRotate.Location = new Point(70, 1);
        btnRotate.Margin = new Padding(0, 1, 3, 1);
        btnRotate.Name = "btnRotate";
        btnRotate.Size = new Size(32, 28);
        btnRotate.TabIndex = 2;
        cameraHelp.SetToolTip(btnRotate, "Rotate (E) — Drag the ring. Hold Ctrl to snap to 15° steps.");
        btnRotate.Click += btnRotate_Click;
        btnRotate.Paint += toolButton_Paint;
        // 
        // btnResize
        // 
        btnResize.AccessibleName = "Resize";
        btnResize.FlatAppearance.BorderSize = 0;
        btnResize.FlatStyle = FlatStyle.Flat;
        btnResize.Location = new Point(105, 1);
        btnResize.Margin = new Padding(0, 1, 3, 1);
        btnResize.Name = "btnResize";
        btnResize.Size = new Size(32, 28);
        btnResize.TabIndex = 3;
        cameraHelp.SetToolTip(btnResize, "Resize (R) — Drag a handle. Shift keeps proportions, Alt keeps the center, Ctrl snaps to the grid.");
        btnResize.Click += btnResize_Click;
        btnResize.Paint += toolButton_Paint;
        // 
        // lblSnap
        // 
        lblSnap.Anchor = AnchorStyles.Left;
        lblSnap.AutoSize = true;
        lblSnap.Location = new Point(145, 0);
        lblSnap.Margin = new Padding(5, 0, 0, 0);
        lblSnap.Name = "lblSnap";
        lblSnap.Size = new Size(0, 30);
        lblSnap.TabIndex = 4;
        // 
        // cameraBar
        // 
        cameraBar.ColumnCount = 3;
        cameraBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cameraBar.ColumnStyles.Add(new ColumnStyle());
        cameraBar.ColumnStyles.Add(new ColumnStyle());
        cameraBar.Controls.Add(cmbView, 0, 0);
        cameraBar.Controls.Add(chkLockCamera, 1, 0);
        cameraBar.Controls.Add(btnAlignCamera, 2, 0);
        cameraBar.Dock = DockStyle.Top;
        cameraBar.Location = new Point(0, 0);
        cameraBar.Margin = new Padding(5, 6, 5, 6);
        cameraBar.Name = "cameraBar";
        cameraBar.RowCount = 1;
        cameraBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cameraBar.Size = new Size(1005, 68);
        cameraBar.TabIndex = 1;
        // 
        // cmbView
        // 
        cmbView.AccessibleName = "Scene view camera";
        cmbView.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbView.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbView.Enabled = false;
        cmbView.Location = new Point(0, 15);
        cmbView.Margin = new Padding(0, 4, 10, 4);
        cmbView.Name = "cmbView";
        cmbView.Size = new Size(459, 38);
        cmbView.TabIndex = 0;
        cameraHelp.SetToolTip(cmbView, "Free View: middle-drag to pan, wheel to zoom, F to frame selection, Home to fit. Choose a camera to look through it.");
        cmbView.SelectionChangeCommitted += cmbView_SelectionChangeCommitted;
        // 
        // chkLockCamera
        // 
        chkLockCamera.Anchor = AnchorStyles.Left;
        chkLockCamera.AutoSize = true;
        chkLockCamera.Enabled = false;
        chkLockCamera.Location = new Point(474, 17);
        chkLockCamera.Margin = new Padding(5, 6, 5, 6);
        chkLockCamera.Name = "chkLockCamera";
        chkLockCamera.Size = new Size(233, 34);
        chkLockCamera.TabIndex = 1;
        chkLockCamera.Text = "Lock Camera to View";
        cameraHelp.SetToolTip(chkLockCamera, "Middle-drag and zoom now edit the viewed camera. Undo restores the previous pose.");
        chkLockCamera.CheckedChanged += chkLockCamera_CheckedChanged;
        // 
        // btnAlignCamera
        // 
        btnAlignCamera.Anchor = AnchorStyles.Right;
        btnAlignCamera.Enabled = false;
        btnAlignCamera.Location = new Point(722, 6);
        btnAlignCamera.Margin = new Padding(10, 4, 0, 4);
        btnAlignCamera.Name = "btnAlignCamera";
        btnAlignCamera.Size = new Size(283, 56);
        btnAlignCamera.TabIndex = 2;
        btnAlignCamera.Text = "Align Camera to View";
        cameraHelp.SetToolTip(btnAlignCamera, "Select a camera in Hierarchy, then copy the center and scale of Free View to that camera.");
        btnAlignCamera.Click += btnAlignCamera_Click;
        // 
        // tabGame
        // 
        tabGame.BackColor = Color.FromArgb(18, 22, 30);
        tabGame.Controls.Add(pnlGame);
        tabGame.Controls.Add(lblGame);
        tabGame.Controls.Add(lblRuntime);
        tabGame.Location = new Point(4, 39);
        tabGame.Margin = new Padding(5, 6, 5, 6);
        tabGame.Name = "tabGame";
        tabGame.Size = new Size(1005, 875);
        tabGame.TabIndex = 1;
        tabGame.Text = "Game";
        // 
        // pnlGame
        // 
        pnlGame.BackColor = Color.Black;
        pnlGame.Dock = DockStyle.Fill;
        pnlGame.Location = new Point(0, 0);
        pnlGame.Margin = new Padding(5, 6, 5, 6);
        pnlGame.Name = "pnlGame";
        pnlGame.Size = new Size(1005, 819);
        pnlGame.TabIndex = 0;
        pnlGame.Visible = false;
        // 
        // lblGame
        // 
        lblGame.Dock = DockStyle.Fill;
        lblGame.ForeColor = Color.WhiteSmoke;
        lblGame.Location = new Point(0, 0);
        lblGame.Margin = new Padding(5, 0, 5, 0);
        lblGame.Name = "lblGame";
        lblGame.Size = new Size(1005, 819);
        lblGame.TabIndex = 1;
        lblGame.Text = "Open a project to play.";
        lblGame.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // listScripts
        // 
        listScripts.AccessibleName = "Script files";
        listScripts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        listScripts.BackColor = Color.FromArgb(51, 51, 51);
        listScripts.Enabled = false;
        listScripts.ForeColor = SystemColors.ScrollBar;
        listScripts.HorizontalScrollbar = true;
        listScripts.IntegralHeight = false;
        listScripts.Location = new Point(21, 1156);
        listScripts.Margin = new Padding(5, 6, 5, 6);
        listScripts.Name = "listScripts";
        listScripts.Size = new Size(426, 216);
        listScripts.TabIndex = 41;
        cameraHelp.SetToolTip(listScripts, "Double-click a file or press Enter to open it in Visual Studio.");
        listScripts.KeyDown += listScripts_KeyDown;
        listScripts.MouseDoubleClick += listScripts_MouseDoubleClick;
        // 
        // output
        // 
        output.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        output.BackColor = Color.FromArgb(51, 51, 51);
        output.ForeColor = SystemColors.ScrollBar;
        output.Location = new Point(471, 1156);
        output.Margin = new Padding(5, 6, 5, 6);
        output.Multiline = true;
        output.Name = "output";
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Vertical;
        output.Size = new Size(926, 216);
        output.TabIndex = 43;
        output.Text = "Open a game folder containing project.engine2d.json.";
        cameraHelp.SetToolTip(output, "Double-click a C# error or warning to open the source line in Visual Studio.");
        output.MouseDoubleClick += output_MouseDoubleClick;
        // 
        // chkExternal
        // 
        chkExternal.AutoSize = true;
        chkExternal.ForeColor = SystemColors.ScrollBar;
        chkExternal.Location = new Point(1639, 36);
        chkExternal.Margin = new Padding(5, 6, 5, 6);
        chkExternal.Name = "chkExternal";
        chkExternal.Size = new Size(190, 34);
        chkExternal.TabIndex = 21;
        chkExternal.Text = "External window";
        // 
        // btnMinus
        // 
        btnMinus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnMinus.BackColor = Color.FromArgb(80, 80, 80);
        btnMinus.Enabled = false;
        btnMinus.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnMinus.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnMinus.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnMinus.FlatStyle = FlatStyle.Flat;
        btnMinus.ForeColor = SystemColors.ScrollBar;
        btnMinus.Location = new Point(1164, 96);
        btnMinus.Margin = new Padding(5, 6, 5, 6);
        btnMinus.Name = "btnMinus";
        btnMinus.Size = new Size(58, 58);
        btnMinus.TabIndex = 22;
        btnMinus.Text = "–";
        btnMinus.UseVisualStyleBackColor = false;
        btnMinus.Click += btnMinus_Click;
        // 
        // btnZoom
        // 
        btnZoom.AccessibleName = "Fit scene to viewport";
        btnZoom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnZoom.BackColor = Color.FromArgb(80, 80, 80);
        btnZoom.Enabled = false;
        btnZoom.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnZoom.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnZoom.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnZoom.FlatStyle = FlatStyle.Flat;
        btnZoom.ForeColor = SystemColors.ScrollBar;
        btnZoom.Location = new Point(1232, 96);
        btnZoom.Margin = new Padding(5, 6, 5, 6);
        btnZoom.Name = "btnZoom";
        btnZoom.Size = new Size(99, 58);
        btnZoom.TabIndex = 23;
        btnZoom.Text = "100%";
        btnZoom.UseVisualStyleBackColor = false;
        btnZoom.Click += btnZoom_Click;
        // 
        // btnPlus
        // 
        btnPlus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPlus.BackColor = Color.FromArgb(80, 80, 80);
        btnPlus.Enabled = false;
        btnPlus.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnPlus.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnPlus.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnPlus.FlatStyle = FlatStyle.Flat;
        btnPlus.ForeColor = SystemColors.ScrollBar;
        btnPlus.Location = new Point(1342, 96);
        btnPlus.Margin = new Padding(5, 6, 5, 6);
        btnPlus.Name = "btnPlus";
        btnPlus.Size = new Size(58, 58);
        btnPlus.TabIndex = 24;
        btnPlus.Text = "+";
        btnPlus.UseVisualStyleBackColor = false;
        btnPlus.Click += btnPlus_Click;
        // 
        // lblInspector
        // 
        lblInspector.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblInspector.BackColor = Color.Transparent;
        lblInspector.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblInspector.ForeColor = Color.Gainsboro;
        lblInspector.Location = new Point(1410, 98);
        lblInspector.Margin = new Padding(5, 0, 5, 0);
        lblInspector.Name = "lblInspector";
        lblInspector.Size = new Size(148, 46);
        lblInspector.TabIndex = 26;
        lblInspector.Text = "Inspector";
        // 
        // lblName
        // 
        lblName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblName.BackColor = Color.Transparent;
        lblName.ForeColor = SystemColors.ScrollBar;
        lblName.Location = new Point(1424, 168);
        lblName.Margin = new Padding(5, 0, 5, 0);
        lblName.Name = "lblName";
        lblName.Size = new Size(127, 48);
        lblName.TabIndex = 27;
        lblName.Text = "Name";
        // 
        // txtName
        // 
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtName.BackColor = Color.FromArgb(42, 42, 42);
        txtName.ForeColor = Color.Gainsboro;
        txtName.Location = new Point(1568, 162);
        txtName.Margin = new Padding(5, 6, 5, 6);
        txtName.Name = "txtName";
        txtName.ReadOnly = true;
        txtName.Size = new Size(261, 35);
        txtName.TabIndex = 28;
        // 
        // lblOutput
        // 
        lblOutput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblOutput.BackColor = Color.Transparent;
        lblOutput.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblOutput.ForeColor = Color.Gainsboro;
        lblOutput.Location = new Point(471, 1110);
        lblOutput.Margin = new Padding(5, 0, 5, 0);
        lblOutput.Name = "lblOutput";
        lblOutput.Size = new Size(943, 44);
        lblOutput.TabIndex = 42;
        lblOutput.Text = "Output";
        // 
        // lblScripts
        // 
        lblScripts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblScripts.BackColor = Color.Transparent;
        lblScripts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblScripts.ForeColor = Color.Gainsboro;
        lblScripts.Location = new Point(21, 1110);
        lblScripts.Margin = new Padding(5, 0, 5, 0);
        lblScripts.Name = "lblScripts";
        lblScripts.Size = new Size(111, 44);
        lblScripts.TabIndex = 38;
        lblScripts.Text = "Scripts";
        // 
        // btnCreateScript
        // 
        btnCreateScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCreateScript.BackColor = Color.FromArgb(80, 80, 80);
        btnCreateScript.Enabled = false;
        btnCreateScript.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnCreateScript.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnCreateScript.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnCreateScript.FlatStyle = FlatStyle.Flat;
        btnCreateScript.ForeColor = SystemColors.ScrollBar;
        btnCreateScript.Location = new Point(137, 1094);
        btnCreateScript.Margin = new Padding(5, 6, 5, 6);
        btnCreateScript.Name = "btnCreateScript";
        btnCreateScript.Size = new Size(185, 54);
        btnCreateScript.TabIndex = 39;
        btnCreateScript.Text = "Create Script...";
        btnCreateScript.UseVisualStyleBackColor = false;
        btnCreateScript.Click += btnCreateScript_Click;
        // 
        // btnRefreshScripts
        // 
        btnRefreshScripts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefreshScripts.BackColor = Color.FromArgb(80, 80, 80);
        btnRefreshScripts.Enabled = false;
        btnRefreshScripts.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnRefreshScripts.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnRefreshScripts.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnRefreshScripts.FlatStyle = FlatStyle.Flat;
        btnRefreshScripts.ForeColor = SystemColors.ScrollBar;
        btnRefreshScripts.Location = new Point(329, 1094);
        btnRefreshScripts.Margin = new Padding(5, 6, 5, 6);
        btnRefreshScripts.Name = "btnRefreshScripts";
        btnRefreshScripts.Size = new Size(120, 54);
        btnRefreshScripts.TabIndex = 40;
        btnRefreshScripts.Text = "Refresh";
        btnRefreshScripts.UseVisualStyleBackColor = false;
        btnRefreshScripts.Click += btnRefreshScripts_Click;
        // 
        // lblBinding
        // 
        lblBinding.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblBinding.AutoEllipsis = true;
        lblBinding.BackColor = Color.Transparent;
        lblBinding.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblBinding.ForeColor = Color.Gainsboro;
        lblBinding.Location = new Point(1424, 1110);
        lblBinding.Margin = new Padding(5, 0, 5, 0);
        lblBinding.Name = "lblBinding";
        lblBinding.Size = new Size(408, 44);
        lblBinding.TabIndex = 44;
        lblBinding.Text = "Script";
        // 
        // cmbScript
        // 
        cmbScript.AccessibleName = "Available scripts for this selection";
        cmbScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        cmbScript.BackColor = Color.FromArgb(42, 42, 42);
        cmbScript.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScript.DropDownWidth = 365;
        cmbScript.Enabled = false;
        cmbScript.FlatStyle = FlatStyle.Flat;
        cmbScript.ForeColor = Color.Gainsboro;
        cmbScript.Location = new Point(1424, 1156);
        cmbScript.Margin = new Padding(5, 6, 5, 6);
        cmbScript.Name = "cmbScript";
        cmbScript.Size = new Size(405, 38);
        cmbScript.TabIndex = 45;
        cmbScript.SelectedIndexChanged += cmbScript_SelectedIndexChanged;
        // 
        // btnAttachScript
        // 
        btnAttachScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnAttachScript.BackColor = Color.FromArgb(80, 80, 80);
        btnAttachScript.Enabled = false;
        btnAttachScript.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnAttachScript.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnAttachScript.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnAttachScript.FlatStyle = FlatStyle.Flat;
        btnAttachScript.ForeColor = SystemColors.ScrollBar;
        btnAttachScript.Location = new Point(1424, 1224);
        btnAttachScript.Margin = new Padding(5, 6, 5, 6);
        btnAttachScript.Name = "btnAttachScript";
        btnAttachScript.Size = new Size(408, 62);
        btnAttachScript.TabIndex = 46;
        btnAttachScript.Text = "Add Script";
        btnAttachScript.UseVisualStyleBackColor = false;
        btnAttachScript.Click += btnAttachScript_Click;
        // 
        // btnEditScript
        // 
        btnEditScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnEditScript.BackColor = Color.FromArgb(80, 80, 80);
        btnEditScript.Enabled = false;
        btnEditScript.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnEditScript.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnEditScript.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnEditScript.FlatStyle = FlatStyle.Flat;
        btnEditScript.ForeColor = SystemColors.ScrollBar;
        btnEditScript.Location = new Point(1424, 1300);
        btnEditScript.Margin = new Padding(5, 6, 5, 6);
        btnEditScript.Name = "btnEditScript";
        btnEditScript.Size = new Size(187, 62);
        btnEditScript.TabIndex = 47;
        btnEditScript.Text = "Edit Script";
        btnEditScript.UseVisualStyleBackColor = false;
        btnEditScript.Click += btnEditScript_Click;
        // 
        // btnRemoveScript
        // 
        btnRemoveScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRemoveScript.BackColor = Color.FromArgb(80, 80, 80);
        btnRemoveScript.Enabled = false;
        btnRemoveScript.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 35);
        btnRemoveScript.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 95, 100);
        btnRemoveScript.FlatAppearance.MouseOverBackColor = SystemColors.WindowFrame;
        btnRemoveScript.FlatStyle = FlatStyle.Flat;
        btnRemoveScript.ForeColor = SystemColors.ScrollBar;
        btnRemoveScript.Location = new Point(1621, 1300);
        btnRemoveScript.Margin = new Padding(5, 6, 5, 6);
        btnRemoveScript.Name = "btnRemoveScript";
        btnRemoveScript.Size = new Size(211, 62);
        btnRemoveScript.TabIndex = 48;
        btnRemoveScript.Text = "Remove Script";
        btnRemoveScript.UseVisualStyleBackColor = false;
        btnRemoveScript.Click += btnRemoveScript_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(12F, 30F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(80, 80, 80);
        ClientSize = new Size(1853, 1400);
        Controls.Add(btnOpen);
        Controls.Add(btnSave);
        Controls.Add(btnUndo);
        Controls.Add(btnRedo);
        Controls.Add(btnValidate);
        Controls.Add(btnBuild);
        Controls.Add(btnPlay);
        Controls.Add(btnPlayProject);
        Controls.Add(btnStop);
        Controls.Add(btnPause);
        Controls.Add(btnStep);
        Controls.Add(lblEntities);
        Controls.Add(treeEntities);
        Controls.Add(lblParent);
        Controls.Add(cmbParent);
        Controls.Add(btnAdd);
        Controls.Add(btnCopy);
        Controls.Add(btnDelete);
        Controls.Add(lblScene);
        Controls.Add(cmbScene);
        Controls.Add(tabsViewport);
        Controls.Add(chkExternal);
        Controls.Add(btnMinus);
        Controls.Add(btnZoom);
        Controls.Add(btnPlus);
        Controls.Add(cmbSpace);
        Controls.Add(lblInspector);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(gravityPanel);
        Controls.Add(txtNewId);
        Controls.Add(lblId);
        Controls.Add(txtId);
        Controls.Add(btnCopyId);
        Controls.Add(chkEnabled);
        Controls.Add(cmbAddComponent);
        Controls.Add(tabsInspector);
        Controls.Add(btnApply);
        Controls.Add(lblScripts);
        Controls.Add(btnCreateScript);
        Controls.Add(btnRefreshScripts);
        Controls.Add(listScripts);
        Controls.Add(lblOutput);
        Controls.Add(output);
        Controls.Add(lblBinding);
        Controls.Add(cmbScript);
        Controls.Add(btnAttachScript);
        Controls.Add(btnEditScript);
        Controls.Add(btnRemoveScript);
        ForeColor = Color.FromArgb(230, 234, 242);
        Margin = new Padding(5, 6, 5, 6);
        MinimumSize = new Size(1697, 1136);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Workshop";
        Deactivate += MainForm_Deactivate;
        FormClosing += MainForm_FormClosing;
        FormClosed += MainForm_FormClosed;
        gravityPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numGravityX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGravityY).EndInit();
        tabsInspector.ResumeLayout(false);
        tabTransform.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numW).EndInit();
        ((System.ComponentModel.ISupportInitialize)numH).EndInit();
        ((System.ComponentModel.ISupportInitialize)numAngle).EndInit();
        ((System.ComponentModel.ISupportInitialize)numScale).EndInit();
        tabSprite.ResumeLayout(false);
        tabSprite.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numLayer).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRed).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGreen).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBlue).EndInit();
        ((System.ComponentModel.ISupportInitialize)numAlpha).EndInit();
        tabPhysics.ResumeLayout(false);
        tabPhysics.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numVelocityX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numVelocityY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGravity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDamping).EndInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetY).EndInit();
        colliderRows.ResumeLayout(false);
        boxFields.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numBoxX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBoxY).EndInit();
        circleFields.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numRadius).EndInit();
        materialFields.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numDensity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numFriction).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBounce).EndInit();
        tabCamera.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numCameraZoom).EndInit();
        ((System.ComponentModel.ISupportInitialize)numFollowX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numFollowY).EndInit();
        tabsViewport.ResumeLayout(false);
        tabScene.ResumeLayout(false);
        tabScene.PerformLayout();
        pnlScene.ResumeLayout(false);
        toolBar.ResumeLayout(false);
        toolBar.PerformLayout();
        cameraBar.ResumeLayout(false);
        cameraBar.PerformLayout();
        tabGame.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private TextBox txtNewId;
    private Label lblId;
    private TextBox txtId;
    private Button btnCopyId;
    private CheckBox chkEnabled;
    private ComboBox cmbAddComponent;
    private TabControl tabsInspector;
    private TabPage tabTransform;
    private TabPage tabSprite;
    private TabPage tabPhysics;
    private TabPage tabCamera;
    private Label lblX;
    private NumericUpDown numX;
    private Label lblY;
    private NumericUpDown numY;
    private Label lblW;
    private NumericUpDown numW;
    private Label lblH;
    private NumericUpDown numH;
    private Label lblAngle;
    private NumericUpDown numAngle;
    private Label lblScale;
    private NumericUpDown numScale;
    private Label lblSpaceHint;
    private CheckBox chkSprite;
    private TextBox txtAsset;
    private Button btnAsset;
    private Button btnClearAsset;
    private Button btnImport;
    private Label lblLayer;
    private NumericUpDown numLayer;
    private Label lblRed;
    private NumericUpDown numRed;
    private Label lblGreen;
    private NumericUpDown numGreen;
    private Label lblBlue;
    private NumericUpDown numBlue;
    private Label lblAlpha;
    private NumericUpDown numAlpha;
    private CheckBox chkBody;
    private Label lblBody;
    private ComboBox cmbBody;
    private Label lblVelocity;
    private NumericUpDown numVelocityX;
    private NumericUpDown numVelocityY;
    private Label lblGravity;
    private NumericUpDown numGravity;
    private Label lblDamping;
    private NumericUpDown numDamping;
    private CheckBox chkFixed;
    private Label lblShape;
    private ComboBox cmbShape;
    private CheckBox chkTrigger;
    private Label lblOffset;
    private NumericUpDown numOffsetX;
    private NumericUpDown numOffsetY;
    private FlowLayoutPanel colliderRows;
    private Panel boxFields;
    private Panel circleFields;
    private Panel materialFields;
    private CheckBox chkAutoBox;
    private Label lblBox;
    private NumericUpDown numBoxX;
    private NumericUpDown numBoxY;
    private Label lblRadius;
    private NumericUpDown numRadius;
    private Label lblDensity;
    private NumericUpDown numDensity;
    private Label lblFriction;
    private NumericUpDown numFriction;
    private Label lblBounce;
    private NumericUpDown numBounce;
    private CheckBox chkCamera;
    private CheckBox chkActive;
    private Label lblCameraZoom;
    private NumericUpDown numCameraZoom;
    private Label lblTarget;
    private ComboBox cmbFollow;
    private Label lblFollow;
    private NumericUpDown numFollowX;
    private NumericUpDown numFollowY;
    private Label lblCameraPreview;
    private Panel pnlCameraPreview;
    private Label lblGameCameraHint;
    private Button btnApply;
    private GroupBox gravityPanel;
    private Label lblGravityX;
    private Label lblGravityY;
    private NumericUpDown numGravityX;
    private NumericUpDown numGravityY;
    private Button btnGravity;
    private Button btnOpen;
    private Button btnSave;
    private Button btnUndo;
    private Button btnRedo;
    private Button btnValidate;
    private Button btnBuild;
    private Button btnPlay;
    private Button btnPlayProject;
    private Button btnStop;
    private Button btnPause;
    private Button btnStep;
    private Label lblRuntime;
    private Label lblEntities;
    private TreeView treeEntities;
    private Label lblParent;
    private ComboBox cmbParent;
    private ComboBox cmbSpace;
    private Button btnAdd;
    private Button btnCopy;
    private Button btnDelete;
    private Label lblScene;
    private ComboBox cmbScene;
    private TabControl tabsViewport;
    private TabPage tabScene;
    private FlowLayoutPanel toolBar;
    private Button btnSelect;
    private Button btnMove;
    private Button btnRotate;
    private Button btnResize;
    private Label lblSnap;
    private TableLayoutPanel cameraBar;
    private ComboBox cmbView;
    private CheckBox chkLockCamera;
    private Button btnAlignCamera;
    private ToolTip cameraHelp;
    private TabPage tabGame;
    private Panel pnlGame;
    private CheckBox chkExternal;
    private Label lblGame;
    private Panel pnlScene;
    private Label lblSceneStatus;
    private Button btnMinus;
    private Button btnZoom;
    private Button btnPlus;
    private Label lblInspector;
    private Label lblName;
    private TextBox txtName;
    private Label lblOutput;
    private TextBox output;
    private Label lblScripts;
    private Button btnCreateScript;
    private Button btnRefreshScripts;
    private ListBox listScripts;
    private Label lblBinding;
    private ComboBox cmbScript;
    private Button btnAttachScript;
    private Button btnEditScript;
    private Button btnRemoveScript;
}
