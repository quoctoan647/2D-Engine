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
        gravityPanel = new GroupBox();
        lblGravityX = new Label();
        lblGravityY = new Label();
        numGravityX = new NumericUpDown();
        numGravityY = new NumericUpDown();
        btnGravity = new Button();
        gravityPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numGravityX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGravityY).BeginInit();
        txtNewId = new TextBox();
        lblId = new Label();
        txtId = new TextBox();
        btnCopyId = new Button();
        chkEnabled = new CheckBox();
        cmbAddComponent = new ComboBox();
        tabsInspector = new TabControl();
        tabTransform = new TabPage();
        tabSprite = new TabPage();
        tabPhysics = new TabPage();
        tabCamera = new TabPage();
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
        circleFields = new Panel();
        materialFields = new Panel();
        chkAutoBox = new CheckBox();
        lblBox = new Label();
        numBoxX = new NumericUpDown();
        numBoxY = new NumericUpDown();
        lblRadius = new Label();
        numRadius = new NumericUpDown();
        lblDensity = new Label();
        numDensity = new NumericUpDown();
        lblFriction = new Label();
        numFriction = new NumericUpDown();
        lblBounce = new Label();
        numBounce = new NumericUpDown();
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
        lblOutput = new Label();
        output = new TextBox();
        lblScripts = new Label();
        btnCreateScript = new Button();
        btnRefreshScripts = new Button();
        listScripts = new ListBox();
        lblBinding = new Label();
        cmbScript = new ComboBox();
        btnAttachScript = new Button();
        btnEditScript = new Button();
        btnRemoveScript = new Button();
        tabsInspector.SuspendLayout();
        tabTransform.SuspendLayout();
        tabSprite.SuspendLayout();
        tabPhysics.SuspendLayout();
        colliderRows.SuspendLayout();
        boxFields.SuspendLayout();
        circleFields.SuspendLayout();
        materialFields.SuspendLayout();
        tabCamera.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numW).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numH).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numAngle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numScale).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numLayer).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRed).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGreen).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBlue).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numAlpha).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numVelocityX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numVelocityY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGravity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDamping).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBoxX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBoxY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRadius).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDensity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numFriction).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBounce).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCameraZoom).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numFollowX).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numFollowY).BeginInit();
        tabsViewport.SuspendLayout();
        tabScene.SuspendLayout();
        toolBar.SuspendLayout();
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
        treeEntities.Size = new Size(200, 358);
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
        tabScene.Controls.Add(toolBar);
        tabScene.Controls.Add(cameraBar);

        toolBar.Name = "toolBar";
        toolBar.Dock = DockStyle.Top;
        toolBar.AutoSize = true;
        toolBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        toolBar.Enabled = false;
        toolBar.Padding = new Padding(0, 0, 0, 3);

        btnSelect.Name = "btnSelect";
        btnSelect.Text = "Select  Q";
        btnSelect.AutoSize = true;
        btnSelect.Size = new Size(78, 28);
        btnSelect.Margin = new Padding(0, 1, 3, 1);
        btnSelect.Click += btnSelect_Click;
        cameraHelp.SetToolTip(btnSelect, "Select only. Click empty space to clear selection.");
        toolBar.Controls.Add(btnSelect);

        btnMove.Name = "btnMove";
        btnMove.Text = "Move  W";
        btnMove.AutoSize = true;
        btnMove.Size = new Size(78, 28);
        btnMove.Margin = new Padding(0, 1, 3, 1);
        btnMove.Click += btnMove_Click;
        cameraHelp.SetToolTip(btnMove, "Drag a sprite or camera. Red moves along X, green along Y. Hold Ctrl to snap.");
        toolBar.Controls.Add(btnMove);

        btnRotate.Name = "btnRotate";
        btnRotate.Text = "Rotate  E";
        btnRotate.AutoSize = true;
        btnRotate.Size = new Size(78, 28);
        btnRotate.Margin = new Padding(0, 1, 3, 1);
        btnRotate.Click += btnRotate_Click;
        cameraHelp.SetToolTip(btnRotate, "Drag the blue ring. Hold Ctrl to snap to 15° increments.");
        toolBar.Controls.Add(btnRotate);

        btnResize.Name = "btnResize";
        btnResize.Text = "Resize  R";
        btnResize.AutoSize = true;
        btnResize.Size = new Size(78, 28);
        btnResize.Margin = new Padding(0, 1, 3, 1);
        btnResize.Click += btnResize_Click;
        cameraHelp.SetToolTip(btnResize, "Drag a handle. Shift keeps proportions, Alt keeps the center, Ctrl snaps to the grid.");
        toolBar.Controls.Add(btnResize);

        lblSnap.Name = "lblSnap";
        lblSnap.AutoSize = true;
        lblSnap.Anchor = AnchorStyles.Left;
        lblSnap.Margin = new Padding(5, 0, 0, 0);
        toolBar.Controls.Add(lblSnap);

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

        gravityPanel.Name = "gravityPanel";
        gravityPanel.Text = "Scene gravity (px/s²)";
        gravityPanel.Location = new Point(850, 170);
        gravityPanel.Size = new Size(238, 131);
        gravityPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        gravityPanel.Visible = false;
        Controls.Add(gravityPanel);
        lblGravityX.Name = "lblGravityX";
        lblGravityX.Text = "X";
        lblGravityX.Location = new Point(10, 31);
        lblGravityX.Size = new Size(40, 24);
        gravityPanel.Controls.Add(lblGravityX);
        numGravityX.Name = "numGravityX";
        numGravityX.Location = new Point(61, 27);
        numGravityX.Size = new Size(165, 24);
        numGravityX.DecimalPlaces = 3;
        numGravityX.Minimum = -100000M;
        numGravityX.Maximum = 100000M;
        gravityPanel.Controls.Add(numGravityX);
        lblGravityY.Name = "lblGravityY";
        lblGravityY.Text = "Y";
        lblGravityY.Location = new Point(10, 61);
        lblGravityY.Size = new Size(40, 24);
        gravityPanel.Controls.Add(lblGravityY);
        numGravityY.Name = "numGravityY";
        numGravityY.Location = new Point(61, 57);
        numGravityY.Size = new Size(165, 24);
        numGravityY.DecimalPlaces = 3;
        numGravityY.Minimum = -100000M;
        numGravityY.Maximum = 100000M;
        gravityPanel.Controls.Add(numGravityY);
        btnGravity.Name = "btnGravity";
        btnGravity.Text = "Apply gravity";
        btnGravity.Location = new Point(10, 89);
        btnGravity.Size = new Size(216, 30);
        btnGravity.Click += btnGravity_Click;
        gravityPanel.Controls.Add(btnGravity);

        txtNewId.Name = "txtNewId";
        txtNewId.Location = new Point(12, 446);
        txtNewId.Size = new Size(200, 23);
        txtNewId.PlaceholderText = "New ID (optional)";
        txtNewId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtNewId.Enabled = false;
        Controls.Add(txtNewId);

        lblId.Name = "lblId";
        lblId.Location = new Point(850, 114);
        lblId.Size = new Size(25, 23);
        lblId.Text = "ID";
        lblId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(lblId);

        txtId.Name = "txtId";
        txtId.Location = new Point(875, 110);
        txtId.Size = new Size(155, 24);
        txtId.ReadOnly = true;
        txtId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(txtId);

        btnCopyId.Name = "btnCopyId";
        btnCopyId.Location = new Point(1034, 108);
        btnCopyId.Size = new Size(54, 28);
        btnCopyId.Text = "Copy";
        btnCopyId.Click += btnCopyId_Click;
        btnCopyId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCopyId.Enabled = false;
        Controls.Add(btnCopyId);

        chkEnabled.Name = "chkEnabled";
        chkEnabled.Location = new Point(850, 139);
        chkEnabled.Size = new Size(86, 25);
        chkEnabled.Text = "Enabled";
        chkEnabled.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chkEnabled.Enabled = false;
        Controls.Add(chkEnabled);

        cmbAddComponent.Name = "cmbAddComponent";
        cmbAddComponent.Location = new Point(939, 139);
        cmbAddComponent.Size = new Size(149, 25);
        cmbAddComponent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAddComponent.DropDownWidth = 265;
        cmbAddComponent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbAddComponent.Enabled = false;
        cmbAddComponent.SelectionChangeCommitted += cmbAddComponent_SelectionChangeCommitted;
        Controls.Add(cmbAddComponent);

        tabsInspector.Name = "tabsInspector";
        tabsInspector.Location = new Point(850, 170);
        tabsInspector.Size = new Size(238, 330);
        tabsInspector.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        tabsInspector.Enabled = false;
        tabsInspector.SelectedIndexChanged += tabsInspector_SelectedIndexChanged;
        Controls.Add(tabsInspector);

        tabTransform.Name = "tabTransform";
        tabTransform.Location = new Point(4, 24);
        tabTransform.Size = new Size(230, 302);
        tabTransform.Text = "Pose";
        tabTransform.AutoScroll = true;
        tabTransform.UseVisualStyleBackColor = true;
        tabsInspector.Controls.Add(tabTransform);

        tabSprite.Name = "tabSprite";
        tabSprite.Location = new Point(4, 24);
        tabSprite.Size = new Size(230, 302);
        tabSprite.Text = "Sprite";
        tabSprite.AutoScroll = true;
        tabSprite.UseVisualStyleBackColor = true;
        tabsInspector.Controls.Add(tabSprite);

        tabPhysics.Name = "tabPhysics";
        tabPhysics.Location = new Point(4, 24);
        tabPhysics.Size = new Size(230, 302);
        tabPhysics.Text = "Physics";
        tabPhysics.AutoScroll = true;
        tabPhysics.UseVisualStyleBackColor = true;
        tabsInspector.Controls.Add(tabPhysics);

        tabCamera.Name = "tabCamera";
        tabCamera.Location = new Point(4, 24);
        tabCamera.Size = new Size(230, 302);
        tabCamera.Text = "Camera";
        tabCamera.AutoScroll = true;
        tabCamera.UseVisualStyleBackColor = true;
        tabsInspector.Controls.Add(tabCamera);

        lblX.Name = "lblX";
        lblX.Location = new Point(6, 14);
        lblX.Size = new Size(87, 22);
        lblX.Text = "X";
        tabTransform.Controls.Add(lblX);

        numX.Name = "numX";
        numX.Location = new Point(95, 10);
        numX.Size = new Size(108, 24);
        numX.DecimalPlaces = 2;
        numX.Maximum = 10000M;
        numX.Minimum = -10000M;
        numX.Increment = 0.1M;
        tabTransform.Controls.Add(numX);

        lblY.Name = "lblY";
        lblY.Location = new Point(6, 45);
        lblY.Size = new Size(87, 22);
        lblY.Text = "Y";
        tabTransform.Controls.Add(lblY);

        numY.Name = "numY";
        numY.Location = new Point(95, 41);
        numY.Size = new Size(108, 24);
        numY.DecimalPlaces = 2;
        numY.Maximum = 10000M;
        numY.Minimum = -10000M;
        numY.Increment = 0.1M;
        tabTransform.Controls.Add(numY);

        lblW.Name = "lblW";
        lblW.Location = new Point(6, 76);
        lblW.Size = new Size(87, 22);
        lblW.Text = "Width";
        tabTransform.Controls.Add(lblW);

        numW.Name = "numW";
        numW.Location = new Point(95, 72);
        numW.Size = new Size(108, 24);
        numW.DecimalPlaces = 2;
        numW.Maximum = 10000M;
        numW.Minimum = 0.01M;
        numW.Increment = 0.1M;
        tabTransform.Controls.Add(numW);

        lblH.Name = "lblH";
        lblH.Location = new Point(6, 107);
        lblH.Size = new Size(87, 22);
        lblH.Text = "Height";
        tabTransform.Controls.Add(lblH);

        numH.Name = "numH";
        numH.Location = new Point(95, 103);
        numH.Size = new Size(108, 24);
        numH.DecimalPlaces = 2;
        numH.Maximum = 10000M;
        numH.Minimum = 0.01M;
        numH.Increment = 0.1M;
        tabTransform.Controls.Add(numH);

        lblAngle.Name = "lblAngle";
        lblAngle.Location = new Point(6, 138);
        lblAngle.Size = new Size(87, 22);
        lblAngle.Text = "Angle (°)";
        tabTransform.Controls.Add(lblAngle);

        numAngle.Name = "numAngle";
        numAngle.Location = new Point(95, 134);
        numAngle.Size = new Size(108, 24);
        numAngle.DecimalPlaces = 2;
        numAngle.Maximum = 10000M;
        numAngle.Minimum = -10000M;
        numAngle.Increment = 0.1M;
        tabTransform.Controls.Add(numAngle);

        lblScale.Name = "lblScale";
        lblScale.Location = new Point(6, 169);
        lblScale.Size = new Size(87, 22);
        lblScale.Text = "Scale";
        tabTransform.Controls.Add(lblScale);

        numScale.Name = "numScale";
        numScale.Location = new Point(95, 165);
        numScale.Size = new Size(108, 24);
        numScale.DecimalPlaces = 3;
        numScale.Maximum = 10000M;
        numScale.Minimum = 0.001M;
        numScale.Increment = 0.1M;
        tabTransform.Controls.Add(numScale);

        lblSpaceHint.Name = "lblSpaceHint";
        lblSpaceHint.Location = new Point(6, 202);
        lblSpaceHint.Size = new Size(198, 48);
        lblSpaceHint.Text = "World / Local changes position, angle and scale. Size is local.";
        tabTransform.Controls.Add(lblSpaceHint);

        chkSprite.Name = "chkSprite";
        chkSprite.Location = new Point(6, 6);
        chkSprite.Size = new Size(198, 23);
        chkSprite.Text = "Sprite";
        chkSprite.CheckedChanged += Component_CheckedChanged;
        tabSprite.Controls.Add(chkSprite);

        txtAsset.Name = "txtAsset";
        txtAsset.Location = new Point(6, 34);
        txtAsset.Size = new Size(197, 24);
        txtAsset.ReadOnly = true;
        txtAsset.PlaceholderText = "Solid color";
        tabSprite.Controls.Add(txtAsset);

        btnAsset.Name = "btnAsset";
        btnAsset.Location = new Point(6, 64);
        btnAsset.Size = new Size(110, 28);
        btnAsset.Text = "Choose PNG...";
        btnAsset.Click += btnAsset_Click;
        tabSprite.Controls.Add(btnAsset);

        btnClearAsset.Name = "btnClearAsset";
        btnClearAsset.Location = new Point(120, 64);
        btnClearAsset.Size = new Size(83, 28);
        btnClearAsset.Text = "Clear";
        btnClearAsset.Click += btnClearAsset_Click;
        tabSprite.Controls.Add(btnClearAsset);

        btnImport.Name = "btnImport";
        btnImport.Location = new Point(6, 96);
        btnImport.Size = new Size(197, 28);
        btnImport.Text = "Import PNG...";
        btnImport.Click += btnImport_Click;
        tabSprite.Controls.Add(btnImport);

        lblLayer.Name = "lblLayer";
        lblLayer.Location = new Point(6, 136);
        lblLayer.Size = new Size(87, 22);
        lblLayer.Text = "Layer";
        tabSprite.Controls.Add(lblLayer);

        numLayer.Name = "numLayer";
        numLayer.Location = new Point(95, 132);
        numLayer.Size = new Size(108, 24);
        numLayer.DecimalPlaces = 0;
        numLayer.Maximum = 2147483647M;
        numLayer.Minimum = -2147483648M;
        tabSprite.Controls.Add(numLayer);

        lblRed.Name = "lblRed";
        lblRed.Location = new Point(6, 167);
        lblRed.Size = new Size(87, 22);
        lblRed.Text = "Red";
        tabSprite.Controls.Add(lblRed);

        numRed.Name = "numRed";
        numRed.Location = new Point(95, 163);
        numRed.Size = new Size(108, 24);
        numRed.DecimalPlaces = 3;
        numRed.Maximum = 1M;
        numRed.Minimum = 0M;
        numRed.Increment = 0.05M;
        tabSprite.Controls.Add(numRed);

        lblGreen.Name = "lblGreen";
        lblGreen.Location = new Point(6, 198);
        lblGreen.Size = new Size(87, 22);
        lblGreen.Text = "Green";
        tabSprite.Controls.Add(lblGreen);

        numGreen.Name = "numGreen";
        numGreen.Location = new Point(95, 194);
        numGreen.Size = new Size(108, 24);
        numGreen.DecimalPlaces = 3;
        numGreen.Maximum = 1M;
        numGreen.Minimum = 0M;
        numGreen.Increment = 0.05M;
        tabSprite.Controls.Add(numGreen);

        lblBlue.Name = "lblBlue";
        lblBlue.Location = new Point(6, 229);
        lblBlue.Size = new Size(87, 22);
        lblBlue.Text = "Blue";
        tabSprite.Controls.Add(lblBlue);

        numBlue.Name = "numBlue";
        numBlue.Location = new Point(95, 225);
        numBlue.Size = new Size(108, 24);
        numBlue.DecimalPlaces = 3;
        numBlue.Maximum = 1M;
        numBlue.Minimum = 0M;
        numBlue.Increment = 0.05M;
        tabSprite.Controls.Add(numBlue);

        lblAlpha.Name = "lblAlpha";
        lblAlpha.Location = new Point(6, 260);
        lblAlpha.Size = new Size(87, 22);
        lblAlpha.Text = "Alpha";
        tabSprite.Controls.Add(lblAlpha);

        numAlpha.Name = "numAlpha";
        numAlpha.Location = new Point(95, 256);
        numAlpha.Size = new Size(108, 24);
        numAlpha.DecimalPlaces = 3;
        numAlpha.Maximum = 1M;
        numAlpha.Minimum = 0M;
        numAlpha.Increment = 0.05M;
        tabSprite.Controls.Add(numAlpha);

        chkBody.Name = "chkBody";
        chkBody.Location = new Point(6, 6);
        chkBody.Size = new Size(198, 23);
        chkBody.Text = "Rigidbody";
        chkBody.CheckedChanged += Component_CheckedChanged;
        tabPhysics.Controls.Add(chkBody);

        lblBody.Name = "lblBody";
        lblBody.Location = new Point(6, 38);
        lblBody.Size = new Size(87, 22);
        lblBody.Text = "Type";
        tabPhysics.Controls.Add(lblBody);

        cmbBody.Name = "cmbBody";
        cmbBody.Location = new Point(95, 34);
        cmbBody.Size = new Size(108, 25);
        cmbBody.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBody.DropDownWidth = 265;
        cmbBody.Items.AddRange(new object[] { "Static", "Kinematic", "Dynamic" });
        tabPhysics.Controls.Add(cmbBody);

        lblVelocity.Name = "lblVelocity";
        lblVelocity.Location = new Point(6, 69);
        lblVelocity.Size = new Size(60, 22);
        lblVelocity.Text = "Velocity";
        tabPhysics.Controls.Add(lblVelocity);

        numVelocityX.Name = "numVelocityX";
        numVelocityX.Location = new Point(68, 65);
        numVelocityX.Size = new Size(66, 24);
        numVelocityX.DecimalPlaces = 3;
        numVelocityX.Maximum = 100000M;
        numVelocityX.Minimum = -100000M;
        numVelocityX.Increment = 0.1M;
        tabPhysics.Controls.Add(numVelocityX);

        numVelocityY.Name = "numVelocityY";
        numVelocityY.Location = new Point(137, 65);
        numVelocityY.Size = new Size(66, 24);
        numVelocityY.DecimalPlaces = 3;
        numVelocityY.Maximum = 100000M;
        numVelocityY.Minimum = -100000M;
        numVelocityY.Increment = 0.1M;
        tabPhysics.Controls.Add(numVelocityY);

        lblGravity.Name = "lblGravity";
        lblGravity.Location = new Point(6, 100);
        lblGravity.Size = new Size(87, 22);
        lblGravity.Text = "Gravity scale";
        tabPhysics.Controls.Add(lblGravity);

        numGravity.Name = "numGravity";
        numGravity.Location = new Point(95, 96);
        numGravity.Size = new Size(108, 24);
        numGravity.DecimalPlaces = 3;
        numGravity.Maximum = 100000M;
        numGravity.Minimum = 0M;
        numGravity.Increment = 0.1M;
        tabPhysics.Controls.Add(numGravity);

        lblDamping.Name = "lblDamping";
        lblDamping.Location = new Point(6, 131);
        lblDamping.Size = new Size(87, 22);
        lblDamping.Text = "Damping";
        tabPhysics.Controls.Add(lblDamping);

        numDamping.Name = "numDamping";
        numDamping.Location = new Point(95, 127);
        numDamping.Size = new Size(108, 24);
        numDamping.DecimalPlaces = 3;
        numDamping.Maximum = 100000M;
        numDamping.Minimum = 0M;
        numDamping.Increment = 0.1M;
        tabPhysics.Controls.Add(numDamping);

        chkFixed.Name = "chkFixed";
        chkFixed.Location = new Point(6, 157);
        chkFixed.Size = new Size(198, 23);
        chkFixed.Text = "Fixed rotation";
        tabPhysics.Controls.Add(chkFixed);

        lblShape.Name = "lblShape";
        lblShape.Location = new Point(6, 189);
        lblShape.Size = new Size(87, 22);
        lblShape.Text = "Collider";
        tabPhysics.Controls.Add(lblShape);

        cmbShape.Name = "cmbShape";
        cmbShape.Location = new Point(95, 185);
        cmbShape.Size = new Size(108, 25);
        cmbShape.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbShape.DropDownWidth = 265;
        cmbShape.Items.AddRange(new object[] { "None", "Box", "Circle" });
        cmbShape.SelectedIndexChanged += Component_CheckedChanged;
        tabPhysics.Controls.Add(cmbShape);

        chkTrigger.Name = "chkTrigger";
        chkTrigger.Location = new Point(6, 215);
        chkTrigger.Size = new Size(198, 23);
        chkTrigger.Text = "Is Trigger";
        tabPhysics.Controls.Add(chkTrigger);

        lblOffset.Name = "lblOffset";
        lblOffset.Location = new Point(6, 248);
        lblOffset.Size = new Size(60, 22);
        lblOffset.Text = "Offset";
        tabPhysics.Controls.Add(lblOffset);

        numOffsetX.Name = "numOffsetX";
        numOffsetX.Location = new Point(68, 244);
        numOffsetX.Size = new Size(66, 24);
        numOffsetX.DecimalPlaces = 3;
        numOffsetX.Maximum = 100000M;
        numOffsetX.Minimum = -100000M;
        numOffsetX.Increment = 0.1M;
        tabPhysics.Controls.Add(numOffsetX);

        numOffsetY.Name = "numOffsetY";
        numOffsetY.Location = new Point(137, 244);
        numOffsetY.Size = new Size(66, 24);
        numOffsetY.DecimalPlaces = 3;
        numOffsetY.Maximum = 100000M;
        numOffsetY.Minimum = -100000M;
        numOffsetY.Increment = 0.1M;
        tabPhysics.Controls.Add(numOffsetY);

        colliderRows.Name = "colliderRows";
        colliderRows.Location = new Point(0, 275);
        colliderRows.AutoSize = true;
        colliderRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        colliderRows.FlowDirection = FlowDirection.TopDown;
        colliderRows.WrapContents = false;
        tabPhysics.Controls.Add(colliderRows);

        boxFields.Name = "boxFields";
        boxFields.Margin = Padding.Empty;
        boxFields.Size = new Size(204, 60);
        colliderRows.Controls.Add(boxFields);

        circleFields.Name = "circleFields";
        circleFields.Margin = Padding.Empty;
        circleFields.Size = new Size(204, 31);
        colliderRows.Controls.Add(circleFields);

        materialFields.Name = "materialFields";
        materialFields.Margin = Padding.Empty;
        materialFields.Size = new Size(204, 90);
        colliderRows.Controls.Add(materialFields);

        chkAutoBox.Name = "chkAutoBox";
        chkAutoBox.Location = new Point(6, 0);
        chkAutoBox.Size = new Size(198, 23);
        chkAutoBox.Text = "Match sprite size";
        chkAutoBox.CheckedChanged += Component_CheckedChanged;
        boxFields.Controls.Add(chkAutoBox);

        lblBox.Name = "lblBox";
        lblBox.Location = new Point(6, 32);
        lblBox.Size = new Size(60, 22);
        lblBox.Text = "Size";
        boxFields.Controls.Add(lblBox);

        numBoxX.Name = "numBoxX";
        numBoxX.Location = new Point(68, 28);
        numBoxX.Size = new Size(66, 24);
        numBoxX.DecimalPlaces = 3;
        numBoxX.Maximum = 100000M;
        numBoxX.Minimum = 0.001M;
        numBoxX.Increment = 0.1M;
        boxFields.Controls.Add(numBoxX);

        numBoxY.Name = "numBoxY";
        numBoxY.Location = new Point(137, 28);
        numBoxY.Size = new Size(66, 24);
        numBoxY.DecimalPlaces = 3;
        numBoxY.Maximum = 100000M;
        numBoxY.Minimum = 0.001M;
        numBoxY.Increment = 0.1M;
        boxFields.Controls.Add(numBoxY);

        lblRadius.Name = "lblRadius";
        lblRadius.Location = new Point(6, 4);
        lblRadius.Size = new Size(87, 22);
        lblRadius.Text = "Radius";
        circleFields.Controls.Add(lblRadius);

        numRadius.Name = "numRadius";
        numRadius.Location = new Point(95, 0);
        numRadius.Size = new Size(108, 24);
        numRadius.DecimalPlaces = 3;
        numRadius.Maximum = 100000M;
        numRadius.Minimum = 0.001M;
        numRadius.Increment = 0.1M;
        circleFields.Controls.Add(numRadius);

        lblDensity.Name = "lblDensity";
        lblDensity.Location = new Point(6, 4);
        lblDensity.Size = new Size(87, 22);
        lblDensity.Text = "Density";
        materialFields.Controls.Add(lblDensity);

        numDensity.Name = "numDensity";
        numDensity.Location = new Point(95, 0);
        numDensity.Size = new Size(108, 24);
        numDensity.DecimalPlaces = 3;
        numDensity.Maximum = 100000M;
        numDensity.Minimum = 0M;
        numDensity.Increment = 0.1M;
        materialFields.Controls.Add(numDensity);

        lblFriction.Name = "lblFriction";
        lblFriction.Location = new Point(6, 35);
        lblFriction.Size = new Size(87, 22);
        lblFriction.Text = "Friction";
        materialFields.Controls.Add(lblFriction);

        numFriction.Name = "numFriction";
        numFriction.Location = new Point(95, 31);
        numFriction.Size = new Size(108, 24);
        numFriction.DecimalPlaces = 3;
        numFriction.Maximum = 100000M;
        numFriction.Minimum = 0M;
        numFriction.Increment = 0.1M;
        materialFields.Controls.Add(numFriction);

        lblBounce.Name = "lblBounce";
        lblBounce.Location = new Point(6, 66);
        lblBounce.Size = new Size(87, 22);
        lblBounce.Text = "Restitution";
        materialFields.Controls.Add(lblBounce);

        numBounce.Name = "numBounce";
        numBounce.Location = new Point(95, 62);
        numBounce.Size = new Size(108, 24);
        numBounce.DecimalPlaces = 3;
        numBounce.Maximum = 1M;
        numBounce.Minimum = 0M;
        numBounce.Increment = 0.05M;
        materialFields.Controls.Add(numBounce);

        chkCamera.Name = "chkCamera";
        chkCamera.Location = new Point(6, 6);
        chkCamera.Size = new Size(198, 23);
        chkCamera.Text = "Camera";
        chkCamera.CheckedChanged += Component_CheckedChanged;
        tabCamera.Controls.Add(chkCamera);

        chkActive.Name = "chkActive";
        chkActive.Location = new Point(6, 32);
        chkActive.Size = new Size(198, 23);
        chkActive.Text = "Active game camera";
        tabCamera.Controls.Add(chkActive);

        lblCameraZoom.Name = "lblCameraZoom";
        lblCameraZoom.Location = new Point(6, 64);
        lblCameraZoom.Size = new Size(87, 22);
        lblCameraZoom.Text = "Lens zoom";
        tabCamera.Controls.Add(lblCameraZoom);

        numCameraZoom.Name = "numCameraZoom";
        numCameraZoom.Location = new Point(95, 60);
        numCameraZoom.Size = new Size(108, 24);
        numCameraZoom.DecimalPlaces = 3;
        numCameraZoom.Maximum = 1000M;
        numCameraZoom.Minimum = 0.001M;
        numCameraZoom.Increment = 0.1M;
        tabCamera.Controls.Add(numCameraZoom);

        lblTarget.Name = "lblTarget";
        lblTarget.Location = new Point(6, 95);
        lblTarget.Size = new Size(87, 22);
        lblTarget.Text = "Follow";
        tabCamera.Controls.Add(lblTarget);

        cmbFollow.Name = "cmbFollow";
        cmbFollow.Location = new Point(95, 91);
        cmbFollow.Size = new Size(108, 25);
        cmbFollow.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFollow.DropDownWidth = 265;
        cmbFollow.SelectedIndexChanged += Component_CheckedChanged;
        tabCamera.Controls.Add(cmbFollow);

        lblFollow.Name = "lblFollow";
        lblFollow.Location = new Point(6, 126);
        lblFollow.Size = new Size(60, 22);
        lblFollow.Text = "Offset";
        tabCamera.Controls.Add(lblFollow);

        numFollowX.Name = "numFollowX";
        numFollowX.Location = new Point(68, 122);
        numFollowX.Size = new Size(66, 24);
        numFollowX.DecimalPlaces = 3;
        numFollowX.Maximum = 100000M;
        numFollowX.Minimum = -100000M;
        numFollowX.Increment = 0.1M;
        tabCamera.Controls.Add(numFollowX);

        numFollowY.Name = "numFollowY";
        numFollowY.Location = new Point(137, 122);
        numFollowY.Size = new Size(66, 24);
        numFollowY.DecimalPlaces = 3;
        numFollowY.Maximum = 100000M;
        numFollowY.Minimum = -100000M;
        numFollowY.Increment = 0.1M;
        tabCamera.Controls.Add(numFollowY);

        lblCameraPreview.Name = "lblCameraPreview";
        lblCameraPreview.Location = new Point(6, 157);
        lblCameraPreview.Size = new Size(197, 21);
        lblCameraPreview.Text = "Camera Preview";
        lblCameraPreview.Visible = false;
        tabCamera.Controls.Add(lblCameraPreview);

        pnlCameraPreview.Name = "pnlCameraPreview";
        pnlCameraPreview.Location = new Point(6, 180);
        pnlCameraPreview.Size = new Size(197, 111);
        pnlCameraPreview.BackColor = Color.Black;
        pnlCameraPreview.Visible = false;
        pnlCameraPreview.Resize += pnlCameraPreview_Resize;
        pnlCameraPreview.HandleDestroyed += pnlCameraPreview_HandleDestroyed;
        tabCamera.Controls.Add(pnlCameraPreview);

        lblGameCameraHint.Name = "lblGameCameraHint";
        lblGameCameraHint.Location = new Point(6, 298);
        lblGameCameraHint.Size = new Size(197, 61);
        lblGameCameraHint.Text = "Play uses the active camera. Free View only changes your editor view.";
        tabCamera.Controls.Add(lblGameCameraHint);

        btnApply.Name = "btnApply";
        btnApply.Location = new Point(850, 509);
        btnApply.Size = new Size(238, 28);
        btnApply.Text = "Apply";
        btnApply.Click += btnApply_Click;
        btnApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnApply.Enabled = false;
        Controls.Add(btnApply);

        lblScripts.Name = "lblScripts";
        lblScripts.Location = new Point(12, 555);
        lblScripts.Size = new Size(65, 22);
        lblScripts.Text = "Scripts";
        lblScripts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(lblScripts);

        btnCreateScript.Name = "btnCreateScript";
        btnCreateScript.Location = new Point(80, 547);
        btnCreateScript.Size = new Size(108, 27);
        btnCreateScript.Text = "Create Script...";
        btnCreateScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCreateScript.Enabled = false;
        btnCreateScript.Click += btnCreateScript_Click;
        Controls.Add(btnCreateScript);

        btnRefreshScripts.Name = "btnRefreshScripts";
        btnRefreshScripts.Location = new Point(192, 547);
        btnRefreshScripts.Size = new Size(70, 27);
        btnRefreshScripts.Text = "Refresh";
        btnRefreshScripts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefreshScripts.Enabled = false;
        btnRefreshScripts.Click += btnRefreshScripts_Click;
        Controls.Add(btnRefreshScripts);

        listScripts.Name = "listScripts";
        listScripts.AccessibleName = "Script files";
        listScripts.Location = new Point(12, 578);
        listScripts.Size = new Size(250, 110);
        listScripts.IntegralHeight = false;
        listScripts.HorizontalScrollbar = true;
        listScripts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        listScripts.Enabled = false;
        listScripts.MouseDoubleClick += listScripts_MouseDoubleClick;
        listScripts.KeyDown += listScripts_KeyDown;
        cameraHelp.SetToolTip(listScripts, "Double-click a file or press Enter to open it in Visual Studio.");
        Controls.Add(listScripts);

        lblOutput.Name = "lblOutput";
        lblOutput.Location = new Point(275, 555);
        lblOutput.Size = new Size(550, 22);
        lblOutput.Text = "Output";
        lblOutput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(lblOutput);

        output.Name = "output";
        output.Location = new Point(275, 578);
        output.Size = new Size(561, 110);
        output.Text = "Open a game folder containing project.engine2d.json.";
        output.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        output.Multiline = true;
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Vertical;
        output.BackColor = SystemColors.Window;
        output.MouseDoubleClick += output_MouseDoubleClick;
        cameraHelp.SetToolTip(output, "Double-click a C# error or warning to open the source line in Visual Studio.");
        Controls.Add(output);

        lblBinding.Name = "lblBinding";
        lblBinding.Text = "Script";
        lblBinding.AutoEllipsis = true;
        lblBinding.Location = new Point(850, 555);
        lblBinding.Size = new Size(238, 22);
        lblBinding.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        Controls.Add(lblBinding);

        cmbScript.Name = "cmbScript";
        cmbScript.AccessibleName = "Available scripts for this selection";
        cmbScript.Location = new Point(850, 578);
        cmbScript.Size = new Size(238, 25);
        cmbScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        cmbScript.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScript.DropDownWidth = 365;
        cmbScript.Enabled = false;
        cmbScript.SelectedIndexChanged += cmbScript_SelectedIndexChanged;
        Controls.Add(cmbScript);

        btnAttachScript.Name = "btnAttachScript";
        btnAttachScript.Text = "Add Script";
        btnAttachScript.Location = new Point(850, 612);
        btnAttachScript.Size = new Size(238, 31);
        btnAttachScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnAttachScript.Enabled = false;
        btnAttachScript.Click += btnAttachScript_Click;
        Controls.Add(btnAttachScript);

        btnEditScript.Name = "btnEditScript";
        btnEditScript.Text = "Edit Script";
        btnEditScript.Location = new Point(850, 650);
        btnEditScript.Size = new Size(109, 31);
        btnEditScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnEditScript.Enabled = false;
        btnEditScript.Click += btnEditScript_Click;
        Controls.Add(btnEditScript);

        btnRemoveScript.Name = "btnRemoveScript";
        btnRemoveScript.Text = "Remove Script";
        btnRemoveScript.Location = new Point(965, 650);
        btnRemoveScript.Size = new Size(123, 31);
        btnRemoveScript.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRemoveScript.Enabled = false;
        btnRemoveScript.Click += btnRemoveScript_Click;
        Controls.Add(btnRemoveScript);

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
        tabCamera.ResumeLayout(false);
        materialFields.ResumeLayout(false);
        circleFields.ResumeLayout(false);
        boxFields.ResumeLayout(false);
        colliderRows.ResumeLayout(false);
        tabPhysics.ResumeLayout(false);
        tabPhysics.PerformLayout();
        tabSprite.ResumeLayout(false);
        tabTransform.ResumeLayout(false);
        tabsInspector.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numW).EndInit();
        ((System.ComponentModel.ISupportInitialize)numH).EndInit();
        ((System.ComponentModel.ISupportInitialize)numAngle).EndInit();
        ((System.ComponentModel.ISupportInitialize)numScale).EndInit();
        ((System.ComponentModel.ISupportInitialize)numLayer).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRed).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGreen).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBlue).EndInit();
        ((System.ComponentModel.ISupportInitialize)numAlpha).EndInit();
        ((System.ComponentModel.ISupportInitialize)numVelocityX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numVelocityY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGravity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDamping).EndInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numOffsetY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBoxX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBoxY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRadius).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDensity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numFriction).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBounce).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCameraZoom).EndInit();
        ((System.ComponentModel.ISupportInitialize)numFollowX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numFollowY).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGravityX).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGravityY).EndInit();
        gravityPanel.ResumeLayout(false);
        tabGame.ResumeLayout(false);
        tabScene.ResumeLayout(false);
        toolBar.ResumeLayout(false);
        toolBar.PerformLayout();
        tabScene.PerformLayout();
        tabsViewport.ResumeLayout(false);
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
