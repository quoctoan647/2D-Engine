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
        lblAngle = new Label();
        numAngle = new NumericUpDown();
        lblScale = new Label();
        numScale = new NumericUpDown();
        btnAdd = new Button();
        btnCopy = new Button();
        btnDelete = new Button();
        lblScene = new Label();
        cmbScene = new ComboBox();
        tabsViewport = new TabControl();
        tabScene = new TabPage();
        cameraBar = new TableLayoutPanel();
        cmbView = new ComboBox();
        chkLockCamera = new CheckBox();
        btnAlignCamera = new Button();
        components = new System.ComponentModel.Container();
        cameraHelp = new ToolTip(components);
        tabGame = new TabPage();
        pnlGame = new Panel();
        chkExternal = new CheckBox();
        lblGame = new Label();
        pnlScene = new Panel();
        lblSceneStatus = new Label();
        btnMinus = new Button();
        btnZoom = new Button();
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
        lblCameraZoom = new Label();
        numCameraZoom = new NumericUpDown();
        lblCameraPreview = new Label();
        pnlCameraPreview = new Panel();
        btnApply = new Button();
        btnImport = new Button();
        lblOutput = new Label();
        output = new TextBox();
        ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numW).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numH).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRadius).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCameraZoom).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numAngle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numScale).BeginInit();
        tabsViewport.SuspendLayout();
        tabScene.SuspendLayout();
        tabGame.SuspendLayout();
        SuspendLayout();

        btnOpen.Name = "btnOpen";
        btnOpen.Location = new Point(12, 10);
        btnOpen.Size = new Size(88, 32);
        btnOpen.Text = "Open...";
        btnOpen.Click += btnOpen_Click;
        Controls.Add(btnOpen);

        btnSave.Name = "btnSave";
        btnSave.Location = new Point(105, 10);
        btnSave.Size = new Size(75, 32);
        btnSave.Text = "Save";
        btnSave.Enabled = false;
        btnSave.Click += btnSave_Click;
        Controls.Add(btnSave);

        btnUndo.Name = "btnUndo";
        btnUndo.Location = new Point(197, 10);
        btnUndo.Size = new Size(70, 32);
        btnUndo.Text = "Undo";
        btnUndo.Enabled = false;
        btnUndo.Click += btnUndo_Click;
        Controls.Add(btnUndo);

        btnRedo.Name = "btnRedo";
        btnRedo.Location = new Point(272, 10);
        btnRedo.Size = new Size(70, 32);
        btnRedo.Text = "Redo";
        btnRedo.Enabled = false;
        btnRedo.Click += btnRedo_Click;
        Controls.Add(btnRedo);

        btnValidate.Name = "btnValidate";
        btnValidate.Location = new Point(359, 10);
        btnValidate.Size = new Size(95, 32);
        btnValidate.Text = "Validate";
        btnValidate.Enabled = false;
        btnValidate.Click += btnValidate_Click;
        Controls.Add(btnValidate);

        btnBuild.Name = "btnBuild";
        btnBuild.Location = new Point(459, 10);
        btnBuild.Size = new Size(72, 32);
        btnBuild.Text = "Build";
        btnBuild.Enabled = false;
        btnBuild.Click += btnBuild_Click;
        Controls.Add(btnBuild);

        btnPlay.Name = "btnPlay";
        btnPlay.Location = new Point(536, 10);
        btnPlay.Size = new Size(104, 32);
        btnPlay.Text = "Play Scene";
        btnPlay.Enabled = false;
        btnPlay.Click += btnPlay_Click;
        Controls.Add(btnPlay);

        btnPlayProject.Name = "btnPlayProject";
        btnPlayProject.Location = new Point(645, 10);
        btnPlayProject.Size = new Size(108, 32);
        btnPlayProject.Text = "Play Project";
        btnPlayProject.Enabled = false;
        btnPlayProject.Click += btnPlayProject_Click;
        Controls.Add(btnPlayProject);

        btnStop.Name = "btnStop";
        btnStop.Location = new Point(758, 10);
        btnStop.Size = new Size(70, 32);
        btnStop.Text = "Stop";
        btnStop.Enabled = false;
        btnStop.Click += btnStop_Click;
        Controls.Add(btnStop);

        btnPause.Name = "btnPause";
        btnPause.Location = new Point(542, 48);
        btnPause.Size = new Size(82, 29);
        btnPause.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPause.Text = "Pause";
        btnPause.Enabled = false;
        btnPause.Click += btnPause_Click;
        Controls.Add(btnPause);

        btnStep.Name = "btnStep";
        btnStep.Location = new Point(630, 48);
        btnStep.Size = new Size(62, 29);
        btnStep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnStep.Text = "Step";
        btnStep.Enabled = false;
        btnStep.Click += btnStep_Click;
        Controls.Add(btnStep);

        lblEntities.Name = "lblEntities";
        lblEntities.Location = new Point(12, 55);
        lblEntities.Size = new Size(200, 23);
        lblEntities.Text = "Hierarchy";
        Controls.Add(lblEntities);

        treeEntities.Name = "treeEntities";
        treeEntities.Location = new Point(12, 82);
        treeEntities.Size = new Size(200, 387);
        treeEntities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        treeEntities.HideSelection = false;
        treeEntities.AllowDrop = true;
        treeEntities.ShowNodeToolTips = true;
        treeEntities.FullRowSelect = true;
        treeEntities.ShowLines = false;
        treeEntities.ItemHeight = 23;
        treeEntities.AfterSelect += treeEntities_AfterSelect;
        treeEntities.ItemDrag += treeEntities_ItemDrag;
        treeEntities.DragEnter += treeEntities_DragOver;
        treeEntities.DragOver += treeEntities_DragOver;
        treeEntities.DragDrop += treeEntities_DragDrop;
        cameraHelp.SetToolTip(treeEntities, "Drag onto a parent, or onto the scene to detach.");
        Controls.Add(treeEntities);

        lblParent.Name = "lblParent";
        lblParent.Text = "Parent";
        lblParent.Location = new Point(12, 479);
        lblParent.Size = new Size(52, 22);
        lblParent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(lblParent);

        cmbParent.Name = "cmbParent";
        cmbParent.Location = new Point(64, 475);
        cmbParent.Size = new Size(148, 27);
        cmbParent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbParent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbParent.DropDownWidth = 245;
        cmbParent.Enabled = false;
        cmbParent.SelectionChangeCommitted += cmbParent_SelectionChangeCommitted;
        Controls.Add(cmbParent);

        btnAdd.Name = "btnAdd";
        btnAdd.Location = new Point(12, 510);
        btnAdd.Size = new Size(56, 31);
        btnAdd.Text = "Add";
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Enabled = false;
        btnAdd.Click += btnAdd_Click;
        Controls.Add(btnAdd);

        btnCopy.Name = "btnCopy";
        btnCopy.Location = new Point(73, 510);
        btnCopy.Size = new Size(62, 31);
        btnCopy.Text = "Copy";
        btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCopy.Enabled = false;
        btnCopy.Click += btnCopy_Click;
        Controls.Add(btnCopy);

        btnDelete.Name = "btnDelete";
        btnDelete.Location = new Point(140, 510);
        btnDelete.Size = new Size(72, 31);
        btnDelete.Text = "Delete";
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Enabled = false;
        btnDelete.Click += btnDelete_Click;
        Controls.Add(btnDelete);

        lblScene.Name = "lblScene";
        lblScene.Location = new Point(226, 55);
        lblScene.Size = new Size(48, 23);
        lblScene.Text = "Scene";
        Controls.Add(lblScene);

        cmbScene.Name = "cmbScene";
        cmbScene.Location = new Point(276, 51);
        cmbScene.Size = new Size(258, 23);
        cmbScene.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbScene.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScene.Enabled = false;
        cmbScene.SelectionChangeCommitted += cmbScene_SelectionChangeCommitted;
        Controls.Add(cmbScene);

        tabsViewport.Name = "tabsViewport";
        tabsViewport.Location = new Point(226, 82);
        tabsViewport.Size = new Size(610, 459);
        tabsViewport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right | AnchorStyles.Left;
        tabsViewport.Controls.Add(tabScene);
        tabsViewport.Controls.Add(tabGame);
        tabsViewport.SelectedIndex = 0;
        Controls.Add(tabsViewport);

        tabScene.Name = "tabScene";
        tabScene.Text = "Scene";
        tabScene.Controls.Add(pnlScene);
        tabScene.Controls.Add(cameraBar);

        cameraBar.Name = "cameraBar";
        cameraBar.Dock = DockStyle.Top;
        cameraBar.Size = new Size(602, 34);
        cameraBar.ColumnCount = 3;
        cameraBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cameraBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        cameraBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        cameraBar.RowCount = 1;
        cameraBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cameraBar.Controls.Add(cmbView, 0, 0);
        cameraBar.Controls.Add(chkLockCamera, 1, 0);
        cameraBar.Controls.Add(btnAlignCamera, 2, 0);

        cmbView.Name = "cmbView";
        cmbView.AccessibleName = "Scene view camera";
        cmbView.Margin = new Padding(0, 2, 6, 2);
        cmbView.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbView.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbView.Enabled = false;
        cmbView.SelectionChangeCommitted += cmbView_SelectionChangeCommitted;
        cameraHelp.SetToolTip(cmbView, "Free View: middle-drag to pan, wheel to zoom, F to frame selection, Home to fit. Choose a camera to look through it.");

        chkLockCamera.Name = "chkLockCamera";
        chkLockCamera.Text = "Lock Camera to View";
        chkLockCamera.AutoSize = true;
        chkLockCamera.Anchor = AnchorStyles.Left;
        chkLockCamera.Enabled = false;
        chkLockCamera.CheckedChanged += chkLockCamera_CheckedChanged;
        cameraHelp.SetToolTip(chkLockCamera, "Middle-drag and zoom now edit the viewed camera. Undo restores the previous pose.");

        btnAlignCamera.Name = "btnAlignCamera";
        btnAlignCamera.Text = "Align Camera to View";
        btnAlignCamera.Margin = new Padding(6, 2, 0, 2);
        btnAlignCamera.Size = new Size(165, 28);
        btnAlignCamera.Anchor = AnchorStyles.Right;
        btnAlignCamera.Enabled = false;
        btnAlignCamera.Click += btnAlignCamera_Click;
        cameraHelp.SetToolTip(btnAlignCamera, "Select a camera in Hierarchy, then copy the center and scale of Free View to that camera.");

        tabGame.Name = "tabGame";
        tabGame.Text = "Game";
        tabGame.BackColor = Color.FromArgb(18, 22, 30);
        tabGame.Controls.Add(pnlGame);
        tabGame.Controls.Add(lblGame);
        tabGame.Controls.Add(lblRuntime);

        lblRuntime.Name = "lblRuntime";
        lblRuntime.Dock = DockStyle.Bottom;
        lblRuntime.Height = 28;
        lblRuntime.TextAlign = ContentAlignment.MiddleCenter;
        lblRuntime.AutoEllipsis = true;
        lblRuntime.ForeColor = Color.WhiteSmoke;
        lblRuntime.Visible = false;

        pnlGame.Name = "pnlGame";
        pnlGame.Dock = DockStyle.Fill;
        pnlGame.BackColor = Color.Black;
        pnlGame.Visible = false;

        chkExternal.Name = "chkExternal";
        chkExternal.Text = "External window";
        chkExternal.AutoSize = true;
        chkExternal.Location = new Point(833, 17);
        Controls.Add(chkExternal);

        lblGame.Name = "lblGame";
        lblGame.Text = "Open a project to play.";
        lblGame.Dock = DockStyle.Fill;
        lblGame.ForeColor = Color.WhiteSmoke;
        lblGame.TextAlign = ContentAlignment.MiddleCenter;

        pnlScene.Name = "pnlScene";
        pnlScene.Dock = DockStyle.Fill;
        pnlScene.BackColor = Color.FromArgb(28, 33, 41);
        pnlScene.Controls.Add(lblSceneStatus);
        pnlScene.Resize += pnlScene_Resize;
        pnlScene.MouseWheel += pnlScene_MouseWheel;
        pnlScene.VisibleChanged += pnlScene_VisibleChanged;
        pnlScene.LostFocus += pnlScene_LostFocus;
        pnlScene.HandleCreated += pnlScene_HandleCreated;
        pnlScene.HandleDestroyed += pnlScene_HandleDestroyed;

        lblSceneStatus.Name = "lblSceneStatus";
        lblSceneStatus.Dock = DockStyle.Fill;
        lblSceneStatus.ForeColor = Color.LightGray;
        lblSceneStatus.TextAlign = ContentAlignment.MiddleCenter;
        lblSceneStatus.Text = "Open a project to preview its scene.";

        btnMinus.Name = "btnMinus";
        btnMinus.Location = new Point(698, 48);
        btnMinus.Size = new Size(34, 29);
        btnMinus.Text = "–";
        btnMinus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnMinus.Enabled = false;
        btnMinus.Click += btnMinus_Click;
        Controls.Add(btnMinus);

        btnZoom.Name = "btnZoom";
        btnZoom.Location = new Point(738, 48);
        btnZoom.Size = new Size(58, 29);
        btnZoom.Text = "100%";
        btnZoom.AccessibleName = "Fit scene to viewport";
        btnZoom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnZoom.Enabled = false;
        btnZoom.Click += btnZoom_Click;
        Controls.Add(btnZoom);

        btnPlus.Name = "btnPlus";
        btnPlus.Location = new Point(802, 48);
        btnPlus.Size = new Size(34, 29);
        btnPlus.Text = "+";
        btnPlus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPlus.Enabled = false;
        btnPlus.Click += btnPlus_Click;
        Controls.Add(btnPlus);

        lblInspector.Name = "lblInspector";
        lblInspector.Location = new Point(850, 55);
        lblInspector.Size = new Size(80, 23);
        cmbSpace.Name = "cmbSpace";
        cmbSpace.Location = new Point(934, 51);
        cmbSpace.Size = new Size(154, 26);
        cmbSpace.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSpace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbSpace.Items.AddRange(new object[] { "World", "Local" });
        cmbSpace.SelectionChangeCommitted += cmbSpace_SelectionChangeCommitted;
        cameraHelp.SetToolTip(cmbSpace, "Position, angle and scale relative to the scene or parent. Dimensions are always local.");
        Controls.Add(cmbSpace);
        lblInspector.Text = "Inspector";
        lblInspector.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblInspector);

        lblName.Name = "lblName";
        lblName.Location = new Point(850, 84);
        lblName.Size = new Size(74, 24);
        lblName.Text = "Name";
        lblName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblName);

        txtName.Name = "txtName";
        txtName.Location = new Point(934, 81);
        txtName.Size = new Size(154, 27);
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtName.ReadOnly = true;
        Controls.Add(txtName);

        lblX.Name = "lblX";
        lblX.Location = new Point(850, 115);
        lblX.Size = new Size(82, 24);
        lblX.Text = "X";
        lblX.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblX);

        numX.Name = "numX";
        numX.Location = new Point(934, 112);
        numX.Size = new Size(154, 27);
        numX.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numX.DecimalPlaces = 2;
        numX.Maximum = 10000M;
        numX.Minimum = -10000M;
        numX.Enabled = false;
        Controls.Add(numX);

        lblY.Name = "lblY";
        lblY.Location = new Point(850, 146);
        lblY.Size = new Size(82, 24);
        lblY.Text = "Y";
        lblY.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblY);

        numY.Name = "numY";
        numY.Location = new Point(934, 143);
        numY.Size = new Size(154, 27);
        numY.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numY.DecimalPlaces = 2;
        numY.Maximum = 10000M;
        numY.Minimum = -10000M;
        numY.Enabled = false;
        Controls.Add(numY);

        lblW.Name = "lblW";
        lblW.Location = new Point(850, 177);
        lblW.Size = new Size(82, 24);
        lblW.Text = "Width";
        lblW.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblW);

        numW.Name = "numW";
        numW.Location = new Point(934, 174);
        numW.Size = new Size(154, 27);
        numW.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numW.DecimalPlaces = 2;
        numW.Maximum = 10000M;
        numW.Minimum = 0.01M;
        numW.Enabled = false;
        Controls.Add(numW);

        lblH.Name = "lblH";
        lblH.Location = new Point(850, 208);
        lblH.Size = new Size(82, 24);
        lblH.Text = "Height";
        lblH.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblH);

        numH.Name = "numH";
        numH.Location = new Point(934, 205);
        numH.Size = new Size(154, 27);
        numH.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numH.DecimalPlaces = 2;
        numH.Maximum = 10000M;
        numH.Minimum = 0.01M;
        numH.Enabled = false;
        Controls.Add(numH);

        lblRadius.Name = "lblRadius";
        lblRadius.Location = new Point(850, 239);
        lblRadius.Size = new Size(82, 24);
        lblRadius.Text = "Radius";
        lblRadius.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblRadius);

        numRadius.Name = "numRadius";
        numRadius.Location = new Point(934, 236);
        numRadius.Size = new Size(154, 27);
        numRadius.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numRadius.DecimalPlaces = 2;
        numRadius.Maximum = 10000M;
        numRadius.Minimum = 0.01M;
        numRadius.Enabled = false;
        Controls.Add(numRadius);

        lblAngle.Name = "lblAngle";
        lblAngle.Text = "Deg";
        lblAngle.Location = new Point(850, 271);
        lblAngle.Size = new Size(32, 23);
        lblAngle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblAngle);

        numAngle.Name = "numAngle";
        numAngle.Location = new Point(883, 267);
        numAngle.Size = new Size(82, 27);
        numAngle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numAngle.DecimalPlaces = 2;
        numAngle.Maximum = 10000M;
        numAngle.Minimum = -10000M;
        numAngle.Increment = 1M;
        numAngle.Enabled = false;
        Controls.Add(numAngle);

        lblScale.Name = "lblScale";
        lblScale.Text = "Scale";
        lblScale.Location = new Point(969, 271);
        lblScale.Size = new Size(42, 23);
        lblScale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblScale);

        numScale.Name = "numScale";
        numScale.Location = new Point(1013, 267);
        numScale.Size = new Size(75, 27);
        numScale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numScale.DecimalPlaces = 3;
        numScale.Maximum = 10000M;
        numScale.Minimum = 0.001M;
        numScale.Increment = 0.1M;
        numScale.Enabled = false;
        Controls.Add(numScale);

        lblCameraZoom.Name = "lblCameraZoom";
        lblCameraZoom.Location = new Point(850, 306);
        lblCameraZoom.Size = new Size(84, 23);
        lblCameraZoom.Text = "Lens zoom";
        lblCameraZoom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCameraZoom.Visible = false;
        Controls.Add(lblCameraZoom);

        numCameraZoom.Name = "numCameraZoom";
        numCameraZoom.Location = new Point(934, 303);
        numCameraZoom.Size = new Size(154, 27);
        numCameraZoom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numCameraZoom.DecimalPlaces = 3;
        numCameraZoom.Maximum = 1000M;
        numCameraZoom.Minimum = 0.001M;
        numCameraZoom.Increment = 0.1M;
        numCameraZoom.Visible = false;
        Controls.Add(numCameraZoom);

        lblCameraPreview.Name = "lblCameraPreview";
        lblCameraPreview.Location = new Point(850, 372);
        lblCameraPreview.Size = new Size(238, 21);
        lblCameraPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCameraPreview.Text = "Camera Preview";
        lblCameraPreview.Visible = false;
        Controls.Add(lblCameraPreview);

        pnlCameraPreview.Name = "pnlCameraPreview";
        pnlCameraPreview.Location = new Point(850, 396);
        pnlCameraPreview.Size = new Size(238, 144);
        pnlCameraPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlCameraPreview.BackColor = Color.Black;
        pnlCameraPreview.Visible = false;
        pnlCameraPreview.Resize += pnlCameraPreview_Resize;
        pnlCameraPreview.HandleDestroyed += pnlCameraPreview_HandleDestroyed;
        Controls.Add(pnlCameraPreview);

        btnApply.Name = "btnApply";
        btnApply.Location = new Point(850, 333);
        btnApply.Size = new Size(238, 32);
        btnApply.Text = "Apply";
        btnApply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApply.Enabled = false;
        btnApply.Click += btnApply_Click;
        Controls.Add(btnApply);

        btnImport.Name = "btnImport";
        btnImport.Location = new Point(850, 374);
        btnImport.Size = new Size(238, 32);
        btnImport.Text = "Import PNG...";
        btnImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnImport.Enabled = false;
        btnImport.Click += btnImport_Click;
        Controls.Add(btnImport);

        lblOutput.Name = "lblOutput";
        lblOutput.Location = new Point(12, 552);
        lblOutput.Size = new Size(180, 22);
        lblOutput.Text = "Output";
        lblOutput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(lblOutput);

        output.Name = "output";
        output.Location = new Point(12, 578);
        output.Size = new Size(1076, 110);
        output.Text = "Open a game folder containing project.engine2d.json.";
        output.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        output.Multiline = true;
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Vertical;
        output.BackColor = SystemColors.Window;
        Controls.Add(output);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        MinimumSize = new Size(1000, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Workshop";
        FormClosing += MainForm_FormClosing;
        Deactivate += MainForm_Deactivate;
        FormClosed += MainForm_FormClosed;
        ((System.ComponentModel.ISupportInitialize)numX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numW).EndInit();
        ((System.ComponentModel.ISupportInitialize)numH).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRadius).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCameraZoom).EndInit();
        ((System.ComponentModel.ISupportInitialize)numAngle).EndInit();
        ((System.ComponentModel.ISupportInitialize)numScale).EndInit();
        tabGame.ResumeLayout(false);
        tabScene.ResumeLayout(false);
        tabsViewport.ResumeLayout(false);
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
    private Label lblAngle;
    private NumericUpDown numAngle;
    private Label lblScale;
    private NumericUpDown numScale;
    private Button btnAdd;
    private Button btnCopy;
    private Button btnDelete;
    private Label lblScene;
    private ComboBox cmbScene;
    private TabControl tabsViewport;
    private TabPage tabScene;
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
    private NumericUpDown numCameraZoom;
    private Label lblCameraZoom;
    private Label lblCameraPreview;
    private Panel pnlCameraPreview;
    private Button btnApply;
    private Button btnImport;
    private Label lblOutput;
    private TextBox output;
}
