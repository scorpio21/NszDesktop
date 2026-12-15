using LaVolpe.Buttons.Net;

namespace NszDesktop.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private MenuStrip menuStrip = null!;
    private ToolStripMenuItem fileMenu = null!;
    private ToolStripMenuItem addFilesMenuItem = null!;
    private ToolStripSeparator fileMenuSeparator = null!;
    private ToolStripMenuItem exitMenuItem = null!;
    private ToolStripMenuItem toolsMenu = null!;
    private ToolStripMenuItem settingsMenuItem = null!;
    private Panel sidebarPanel = null!;
    private Label sidebarBrandLabel = null!;
    private Label sidebarSubtitleLabel = null!;
    private Label navCaptionLabel = null!;
    private LaVolpeButton compressButton = null!;
    private LaVolpeButton decompressButton = null!;
    private LaVolpeButton verifyButton = null!;
    private LaVolpeButton infoButton = null!;
    private LaVolpeButton titleKeysButton = null!;
    private LaVolpeButton extractButton = null!;
    private LaVolpeButton createButton = null!;
    private LaVolpeButton undupeButton = null!;
    private Panel sidebarLine = null!;
    private LaVolpeButton settingsNavButton = null!;
    private Panel contentPanel = null!;
    private Label operationLabel = null!;
    private Label subtitleLabel = null!;
    private Panel statusPill = null!;
    private Label headerStatusLabel = null!;
    private Panel dropPanel = null!;
    private PictureBox dropPictureBox = null!;
    private Label dropTitleLabel = null!;
    private Label dropHintLabel = null!;
    private SplitContainer workSplit = null!;
    private Panel queueCard = null!;
    private Label queueTitleLabel = null!;
    private Panel queueField = null!;
    private ListBox inputListBox = null!;
    private LaVolpeButton selectFilesButton = null!;
    private LaVolpeButton removeFileButton = null!;
    private Panel runCard = null!;
    private Label runTitleLabel = null!;
    private LaVolpeButton startButton = null!;
    private LaVolpeButton cancelButton = null!;
    private ProgressBar progressBar = null!;
    private Label statusLabel = null!;
    private Panel logCard = null!;
    private Label logTitleLabel = null!;
    private Panel logField = null!;
    private RichTextBox logRichTextBox = null!;
    private OpenFileDialog openFileDialog = null!;
    private ToolTip toolTip = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem();
        addFilesMenuItem = new ToolStripMenuItem();
        fileMenuSeparator = new ToolStripSeparator();
        exitMenuItem = new ToolStripMenuItem();
        toolsMenu = new ToolStripMenuItem();
        settingsMenuItem = new ToolStripMenuItem();
        sidebarPanel = new Panel();
        sidebarBrandLabel = new Label();
        sidebarSubtitleLabel = new Label();
        navCaptionLabel = new Label();
        compressButton = new LaVolpeButton();
        decompressButton = new LaVolpeButton();
        verifyButton = new LaVolpeButton();
        infoButton = new LaVolpeButton();
        titleKeysButton = new LaVolpeButton();
        extractButton = new LaVolpeButton();
        createButton = new LaVolpeButton();
        undupeButton = new LaVolpeButton();
        sidebarLine = new Panel();
        settingsNavButton = new LaVolpeButton();
        contentPanel = new Panel();
        operationLabel = new Label();
        subtitleLabel = new Label();
        statusPill = new Panel();
        headerStatusLabel = new Label();
        dropPanel = new Panel();
        dropPictureBox = new PictureBox();
        dropTitleLabel = new Label();
        dropHintLabel = new Label();
        workSplit = new SplitContainer();
        queueCard = new Panel();
        queueTitleLabel = new Label();
        queueField = new Panel();
        inputListBox = new ListBox();
        selectFilesButton = new LaVolpeButton();
        removeFileButton = new LaVolpeButton();
        runCard = new Panel();
        runTitleLabel = new Label();
        startButton = new LaVolpeButton();
        cancelButton = new LaVolpeButton();
        progressBar = new ProgressBar();
        statusLabel = new Label();
        logCard = new Panel();
        logTitleLabel = new Label();
        logField = new Panel();
        logRichTextBox = new RichTextBox();
        openFileDialog = new OpenFileDialog();
        toolTip = new ToolTip(components);
        menuStrip.SuspendLayout();
        sidebarPanel.SuspendLayout();
        contentPanel.SuspendLayout();
        statusPill.SuspendLayout();
        dropPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dropPictureBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)workSplit).BeginInit();
        workSplit.Panel1.SuspendLayout();
        workSplit.Panel2.SuspendLayout();
        workSplit.SuspendLayout();
        queueCard.SuspendLayout();
        queueField.SuspendLayout();
        runCard.SuspendLayout();
        logCard.SuspendLayout();
        logField.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, toolsMenu });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Padding = new Padding(8, 2, 0, 2);
        menuStrip.Size = new Size(1180, 24);
        menuStrip.TabIndex = 0;
        // 
        // fileMenu
        // 
        fileMenu.DropDownItems.AddRange(new ToolStripItem[] { addFilesMenuItem, fileMenuSeparator, exitMenuItem });
        fileMenu.Name = "fileMenu";
        fileMenu.Size = new Size(60, 20);
        fileMenu.Text = "Archivo";
        // 
        // addFilesMenuItem
        // 
        addFilesMenuItem.Name = "addFilesMenuItem";
        addFilesMenuItem.ShortcutKeys = Keys.Control | Keys.O;
        addFilesMenuItem.Size = new Size(199, 22);
        addFilesMenuItem.Text = "Añadir archivos";
        addFilesMenuItem.Click += SelectFilesButton_Click;
        // 
        // fileMenuSeparator
        // 
        fileMenuSeparator.Name = "fileMenuSeparator";
        fileMenuSeparator.Size = new Size(196, 6);
        // 
        // exitMenuItem
        // 
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.Size = new Size(199, 22);
        exitMenuItem.Text = "Salir";
        exitMenuItem.Click += Exit_Click;
        // 
        // toolsMenu
        // 
        toolsMenu.DropDownItems.AddRange(new ToolStripItem[] { settingsMenuItem });
        toolsMenu.Name = "toolsMenu";
        toolsMenu.Size = new Size(90, 20);
        toolsMenu.Text = "Herramientas";
        // 
        // settingsMenuItem
        // 
        settingsMenuItem.Name = "settingsMenuItem";
        settingsMenuItem.ShortcutKeys = Keys.Control | Keys.Oemcomma;
        settingsMenuItem.Size = new Size(251, 22);
        settingsMenuItem.Text = "Configuración";
        settingsMenuItem.Click += OpenSettings_Click;
        // 
        // sidebarPanel
        // 
        sidebarPanel.Controls.Add(sidebarBrandLabel);
        sidebarPanel.Controls.Add(sidebarSubtitleLabel);
        sidebarPanel.Controls.Add(navCaptionLabel);
        sidebarPanel.Controls.Add(compressButton);
        sidebarPanel.Controls.Add(decompressButton);
        sidebarPanel.Controls.Add(verifyButton);
        sidebarPanel.Controls.Add(infoButton);
        sidebarPanel.Controls.Add(titleKeysButton);
        sidebarPanel.Controls.Add(extractButton);
        sidebarPanel.Controls.Add(createButton);
        sidebarPanel.Controls.Add(undupeButton);
        sidebarPanel.Controls.Add(sidebarLine);
        sidebarPanel.Controls.Add(settingsNavButton);
        sidebarPanel.Dock = DockStyle.Left;
        sidebarPanel.Location = new Point(0, 24);
        sidebarPanel.Name = "sidebarPanel";
        sidebarPanel.Size = new Size(232, 736);
        sidebarPanel.TabIndex = 1;
        sidebarPanel.Tag = "lateral";
        // 
        // sidebarBrandLabel
        // 
        sidebarBrandLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        sidebarBrandLabel.Location = new Point(18, 18);
        sidebarBrandLabel.Name = "sidebarBrandLabel";
        sidebarBrandLabel.Size = new Size(196, 36);
        sidebarBrandLabel.TabIndex = 0;
        sidebarBrandLabel.Tag = "marca";
        sidebarBrandLabel.Text = "NSZ";
        // 
        // sidebarSubtitleLabel
        // 
        sidebarSubtitleLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        sidebarSubtitleLabel.Location = new Point(21, 54);
        sidebarSubtitleLabel.Name = "sidebarSubtitleLabel";
        sidebarSubtitleLabel.Size = new Size(193, 18);
        sidebarSubtitleLabel.TabIndex = 1;
        sidebarSubtitleLabel.Tag = "ayuda";
        sidebarSubtitleLabel.Text = "DESKTOP";
        // 
        // navCaptionLabel
        // 
        navCaptionLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        navCaptionLabel.Location = new Point(21, 98);
        navCaptionLabel.Name = "navCaptionLabel";
        navCaptionLabel.Size = new Size(193, 18);
        navCaptionLabel.TabIndex = 2;
        navCaptionLabel.Tag = "ayuda";
        navCaptionLabel.Text = "OPERACIONES";
        // 
        // compressButton
        // 
        compressButton.AccessibleName = "Comprimir";
        compressButton.AccessibleRole = AccessibleRole.RadioButton;
        compressButton.BackColor = SystemColors.Control;
        compressButton.ButtonStyle = BackStyle.Hover;
        compressButton.Caption = "Comprimir";
        compressButton.CaptionAlign = ContentAlignment.MiddleLeft;
        compressButton.Cursor = Cursors.Hand;
        compressButton.DragIcon = null;
        compressButton.GradientColor = SystemColors.ControlLight;
        compressButton.HoverBackColor = SystemColors.Control;
        compressButton.HoverForeColor = SystemColors.ControlText;
        compressButton.Location = new Point(12, 122);
        compressButton.Mode = ButtonMode.OptionButton;
        compressButton.MouseIcon = null;
        compressButton.Name = "compressButton";
        compressButton.Picture = (Image)resources.GetObject("compressButton.Picture");
        compressButton.PictureAlign = ImagePlacement.LeftEdge;
        compressButton.PictureSize = ImageSize.Size24x24;
        compressButton.ResetDefaultColors = false;
        compressButton.ShowFocusRect = false;
        compressButton.Size = new Size(208, 40);
        compressButton.TabIndex = 3;
        compressButton.Tag = "nav";
        compressButton.Value = true;
        compressButton.Click += CompressButton_Click;
        // 
        // decompressButton
        // 
        decompressButton.AccessibleName = "Descomprimir";
        decompressButton.AccessibleRole = AccessibleRole.RadioButton;
        decompressButton.BackColor = SystemColors.Control;
        decompressButton.ButtonStyle = BackStyle.Hover;
        decompressButton.Caption = "Descomprimir";
        decompressButton.CaptionAlign = ContentAlignment.MiddleLeft;
        decompressButton.Cursor = Cursors.Hand;
        decompressButton.DragIcon = null;
        decompressButton.GradientColor = SystemColors.ControlLight;
        decompressButton.HoverBackColor = SystemColors.Control;
        decompressButton.HoverForeColor = SystemColors.ControlText;
        decompressButton.Location = new Point(12, 168);
        decompressButton.Mode = ButtonMode.OptionButton;
        decompressButton.MouseIcon = null;
        decompressButton.Name = "decompressButton";
        decompressButton.Picture = (Image)resources.GetObject("decompressButton.Picture");
        decompressButton.PictureAlign = ImagePlacement.LeftEdge;
        decompressButton.PictureSize = ImageSize.Size24x24;
        decompressButton.ResetDefaultColors = false;
        decompressButton.ShowFocusRect = false;
        decompressButton.Size = new Size(208, 40);
        decompressButton.TabIndex = 4;
        decompressButton.Tag = "nav";
        decompressButton.Click += DecompressButton_Click;
        // 
        // verifyButton
        // 
        verifyButton.AccessibleName = "Verificar";
        verifyButton.AccessibleRole = AccessibleRole.RadioButton;
        verifyButton.BackColor = SystemColors.Control;
        verifyButton.ButtonStyle = BackStyle.Hover;
        verifyButton.Caption = "Verificar";
        verifyButton.CaptionAlign = ContentAlignment.MiddleLeft;
        verifyButton.Cursor = Cursors.Hand;
        verifyButton.DragIcon = null;
        verifyButton.GradientColor = SystemColors.ControlLight;
        verifyButton.HoverBackColor = SystemColors.Control;
        verifyButton.HoverForeColor = SystemColors.ControlText;
        verifyButton.Location = new Point(12, 210);
        verifyButton.Mode = ButtonMode.OptionButton;
        verifyButton.MouseIcon = null;
        verifyButton.Name = "verifyButton";
        verifyButton.Picture = (Image)resources.GetObject("verifyButton.Picture");
        verifyButton.PictureAlign = ImagePlacement.LeftEdge;
        verifyButton.PictureSize = ImageSize.Size24x24;
        verifyButton.ResetDefaultColors = false;
        verifyButton.ShowFocusRect = false;
        verifyButton.Size = new Size(208, 40);
        verifyButton.TabIndex = 5;
        verifyButton.Tag = "nav";
        verifyButton.Click += VerifyButton_Click;
        // 
        // infoButton
        // 
        infoButton.AccessibleName = "Información";
        infoButton.AccessibleRole = AccessibleRole.RadioButton;
        infoButton.BackColor = SystemColors.Control;
        infoButton.ButtonStyle = BackStyle.Hover;
        infoButton.Caption = "Información";
        infoButton.CaptionAlign = ContentAlignment.MiddleLeft;
        infoButton.Cursor = Cursors.Hand;
        infoButton.DragIcon = null;
        infoButton.GradientColor = SystemColors.ControlLight;
        infoButton.HoverBackColor = SystemColors.Control;
        infoButton.HoverForeColor = SystemColors.ControlText;
        infoButton.Location = new Point(12, 254);
        infoButton.Mode = ButtonMode.OptionButton;
        infoButton.MouseIcon = null;
        infoButton.Name = "infoButton";
        infoButton.Picture = (Image)resources.GetObject("infoButton.Picture");
        infoButton.PictureAlign = ImagePlacement.LeftEdge;
        infoButton.PictureSize = ImageSize.Size24x24;
        infoButton.ResetDefaultColors = false;
        infoButton.ShowFocusRect = false;
        infoButton.Size = new Size(208, 40);
        infoButton.TabIndex = 6;
        infoButton.Tag = "nav";
        infoButton.Click += InfoButton_Click;
        // 
        // titleKeysButton
        // 
        titleKeysButton.AccessibleName = "Title Keys";
        titleKeysButton.AccessibleRole = AccessibleRole.RadioButton;
        titleKeysButton.BackColor = SystemColors.Control;
        titleKeysButton.ButtonStyle = BackStyle.Hover;
        titleKeysButton.Caption = "Title Keys";
        titleKeysButton.CaptionAlign = ContentAlignment.MiddleLeft;
        titleKeysButton.Cursor = Cursors.Hand;
        titleKeysButton.DragIcon = null;
        titleKeysButton.GradientColor = SystemColors.ControlLight;
        titleKeysButton.HoverBackColor = SystemColors.Control;
        titleKeysButton.HoverForeColor = SystemColors.ControlText;
        titleKeysButton.Location = new Point(12, 298);
        titleKeysButton.Mode = ButtonMode.OptionButton;
        titleKeysButton.MouseIcon = null;
        titleKeysButton.Name = "titleKeysButton";
        titleKeysButton.Picture = (Image)resources.GetObject("titleKeysButton.Picture");
        titleKeysButton.PictureAlign = ImagePlacement.LeftEdge;
        titleKeysButton.PictureSize = ImageSize.Size24x24;
        titleKeysButton.ResetDefaultColors = false;
        titleKeysButton.ShowFocusRect = false;
        titleKeysButton.Size = new Size(208, 40);
        titleKeysButton.TabIndex = 7;
        titleKeysButton.Tag = "nav";
        titleKeysButton.Click += TitleKeysButton_Click;
        // 
        // extractButton
        // 
        extractButton.AccessibleName = "Extraer";
        extractButton.AccessibleRole = AccessibleRole.RadioButton;
        extractButton.BackColor = SystemColors.Control;
        extractButton.ButtonStyle = BackStyle.Hover;
        extractButton.Caption = "Extraer";
        extractButton.CaptionAlign = ContentAlignment.MiddleLeft;
        extractButton.Cursor = Cursors.Hand;
        extractButton.DragIcon = null;
        extractButton.GradientColor = SystemColors.ControlLight;
        extractButton.HoverBackColor = SystemColors.Control;
        extractButton.HoverForeColor = SystemColors.ControlText;
        extractButton.Location = new Point(12, 342);
        extractButton.Mode = ButtonMode.OptionButton;
        extractButton.MouseIcon = null;
        extractButton.Name = "extractButton";
        extractButton.Picture = (Image)resources.GetObject("extractButton.Picture");
        extractButton.PictureAlign = ImagePlacement.LeftEdge;
        extractButton.PictureSize = ImageSize.Size24x24;
        extractButton.ResetDefaultColors = false;
        extractButton.ShowFocusRect = false;
        extractButton.Size = new Size(208, 40);
        extractButton.TabIndex = 8;
        extractButton.Tag = "nav";
        extractButton.Click += ExtractButton_Click;
        // 
        // createButton
        // 
        createButton.AccessibleName = "Crear NSP";
        createButton.AccessibleRole = AccessibleRole.RadioButton;
        createButton.BackColor = SystemColors.Control;
        createButton.ButtonStyle = BackStyle.Hover;
        createButton.Caption = "Crear NSP";
        createButton.CaptionAlign = ContentAlignment.MiddleLeft;
        createButton.Cursor = Cursors.Hand;
        createButton.DragIcon = null;
        createButton.GradientColor = SystemColors.ControlLight;
        createButton.HoverBackColor = SystemColors.Control;
        createButton.HoverForeColor = SystemColors.ControlText;
        createButton.Location = new Point(12, 386);
        createButton.Mode = ButtonMode.OptionButton;
        createButton.MouseIcon = null;
        createButton.Name = "createButton";
        createButton.Picture = (Image)resources.GetObject("createButton.Picture");
        createButton.PictureAlign = ImagePlacement.LeftEdge;
        createButton.PictureSize = ImageSize.Size24x24;
        createButton.ResetDefaultColors = false;
        createButton.ShowFocusRect = false;
        createButton.Size = new Size(208, 40);
        createButton.TabIndex = 9;
        createButton.Tag = "nav";
        createButton.Click += CreateButton_Click;
        // 
        // undupeButton
        // 
        undupeButton.AccessibleName = "Deduplicar";
        undupeButton.AccessibleRole = AccessibleRole.RadioButton;
        undupeButton.BackColor = SystemColors.Control;
        undupeButton.ButtonStyle = BackStyle.Hover;
        undupeButton.Caption = "Deduplicar";
        undupeButton.CaptionAlign = ContentAlignment.MiddleLeft;
        undupeButton.Cursor = Cursors.Hand;
        undupeButton.DragIcon = null;
        undupeButton.GradientColor = SystemColors.ControlLight;
        undupeButton.HoverBackColor = SystemColors.Control;
        undupeButton.HoverForeColor = SystemColors.ControlText;
        undupeButton.Location = new Point(12, 430);
        undupeButton.Mode = ButtonMode.OptionButton;
        undupeButton.MouseIcon = null;
        undupeButton.Name = "undupeButton";
        undupeButton.Picture = (Image)resources.GetObject("undupeButton.Picture");
        undupeButton.PictureAlign = ImagePlacement.LeftEdge;
        undupeButton.PictureSize = ImageSize.Size24x24;
        undupeButton.ResetDefaultColors = false;
        undupeButton.ShowFocusRect = false;
        undupeButton.Size = new Size(208, 40);
        undupeButton.TabIndex = 10;
        undupeButton.Tag = "nav";
        undupeButton.Click += UndupeButton_Click;
        // 
        // sidebarLine
        // 
        sidebarLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        sidebarLine.Location = new Point(20, 671);
        sidebarLine.Name = "sidebarLine";
        sidebarLine.Size = new Size(192, 1);
        sidebarLine.TabIndex = 11;
        sidebarLine.Tag = "linea";
        // 
        // settingsNavButton
        // 
        settingsNavButton.AccessibleName = "Configuración";
        settingsNavButton.AccessibleRole = AccessibleRole.PushButton;
        settingsNavButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        settingsNavButton.BackColor = SystemColors.Control;
        settingsNavButton.ButtonStyle = BackStyle.Hover;
        settingsNavButton.Caption = "Configuración";
        settingsNavButton.CaptionAlign = ContentAlignment.MiddleLeft;
        settingsNavButton.Cursor = Cursors.Hand;
        settingsNavButton.DragIcon = null;
        settingsNavButton.GradientColor = SystemColors.ControlLight;
        settingsNavButton.HoverBackColor = SystemColors.Control;
        settingsNavButton.HoverForeColor = SystemColors.ControlText;
        settingsNavButton.Location = new Point(12, 682);
        settingsNavButton.MouseIcon = null;
        settingsNavButton.Name = "settingsNavButton";
        settingsNavButton.Picture = (Image)resources.GetObject("settingsNavButton.Picture");
        settingsNavButton.PictureAlign = ImagePlacement.LeftEdge;
        settingsNavButton.PictureSize = ImageSize.Size24x24;
        settingsNavButton.ResetDefaultColors = false;
        settingsNavButton.ShowFocusRect = false;
        settingsNavButton.Size = new Size(208, 40);
        settingsNavButton.TabIndex = 12;
        settingsNavButton.Tag = "nav";
        settingsNavButton.Click += OpenSettings_Click;
        // 
        // contentPanel
        // 
        contentPanel.Controls.Add(operationLabel);
        contentPanel.Controls.Add(subtitleLabel);
        contentPanel.Controls.Add(statusPill);
        contentPanel.Controls.Add(dropPanel);
        contentPanel.Controls.Add(workSplit);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(232, 24);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(948, 736);
        contentPanel.TabIndex = 2;
        // 
        // operationLabel
        // 
        operationLabel.AutoEllipsis = true;
        operationLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        operationLabel.Location = new Point(20, 16);
        operationLabel.Name = "operationLabel";
        operationLabel.Size = new Size(620, 42);
        operationLabel.TabIndex = 0;
        operationLabel.Text = "Comprimir";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoEllipsis = true;
        subtitleLabel.Location = new Point(24, 58);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(620, 22);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Tag = "ayuda";
        subtitleLabel.Text = "Utilidad de archivos Nintendo Switch · arrastra, elige y ejecuta";
        // 
        // statusPill
        // 
        statusPill.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusPill.Controls.Add(headerStatusLabel);
        statusPill.Location = new Point(784, 30);
        statusPill.Name = "statusPill";
        statusPill.Size = new Size(140, 32);
        statusPill.TabIndex = 2;
        statusPill.Tag = "pill";
        // 
        // headerStatusLabel
        // 
        headerStatusLabel.Dock = DockStyle.Fill;
        headerStatusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        headerStatusLabel.Location = new Point(0, 0);
        headerStatusLabel.Name = "headerStatusLabel";
        headerStatusLabel.Size = new Size(140, 32);
        headerStatusLabel.TabIndex = 0;
        headerStatusLabel.Tag = "pill";
        headerStatusLabel.Text = "LISTO";
        headerStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // dropPanel
        // 
        dropPanel.AllowDrop = true;
        dropPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dropPanel.Controls.Add(dropPictureBox);
        dropPanel.Controls.Add(dropTitleLabel);
        dropPanel.Controls.Add(dropHintLabel);
        dropPanel.Cursor = Cursors.Hand;
        dropPanel.Location = new Point(24, 96);
        dropPanel.Name = "dropPanel";
        dropPanel.Size = new Size(900, 104);
        dropPanel.TabIndex = 3;
        dropPanel.Tag = "zona";
        dropPanel.Click += SelectFilesButton_Click;
        dropPanel.DragDrop += MainForm_DragDrop;
        dropPanel.DragEnter += MainForm_DragEnter;
        dropPanel.DragLeave += DropPanel_DragLeave;
        // 
        // dropPictureBox
        // 
        dropPictureBox.Image = (Image)resources.GetObject("dropPictureBox.Image");
        dropPictureBox.Location = new Point(28, 28);
        dropPictureBox.Name = "dropPictureBox";
        dropPictureBox.Size = new Size(48, 48);
        dropPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        dropPictureBox.TabIndex = 0;
        dropPictureBox.TabStop = false;
        dropPictureBox.Click += SelectFilesButton_Click;
        // 
        // dropTitleLabel
        // 
        dropTitleLabel.AllowDrop = true;
        dropTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dropTitleLabel.AutoEllipsis = true;
        dropTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        dropTitleLabel.Location = new Point(92, 28);
        dropTitleLabel.Name = "dropTitleLabel";
        dropTitleLabel.Size = new Size(780, 26);
        dropTitleLabel.TabIndex = 1;
        dropTitleLabel.Text = "Suelta aquí tus archivos o carpetas";
        dropTitleLabel.Click += SelectFilesButton_Click;
        dropTitleLabel.DragDrop += MainForm_DragDrop;
        dropTitleLabel.DragEnter += MainForm_DragEnter;
        dropTitleLabel.DragLeave += DropPanel_DragLeave;
        // 
        // dropHintLabel
        // 
        dropHintLabel.AllowDrop = true;
        dropHintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dropHintLabel.AutoEllipsis = true;
        dropHintLabel.Location = new Point(93, 56);
        dropHintLabel.Name = "dropHintLabel";
        dropHintLabel.Size = new Size(779, 22);
        dropHintLabel.TabIndex = 2;
        dropHintLabel.Tag = "ayuda";
        dropHintLabel.Text = "NSP · NSPZ · NSZ · XCI · XCZ · NCZ  —  o haz clic para elegirlos";
        dropHintLabel.Click += SelectFilesButton_Click;
        dropHintLabel.DragDrop += MainForm_DragDrop;
        dropHintLabel.DragEnter += MainForm_DragEnter;
        dropHintLabel.DragLeave += DropPanel_DragLeave;
        // 
        // workSplit
        // 
        workSplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        workSplit.FixedPanel = FixedPanel.Panel1;
        workSplit.Location = new Point(24, 216);
        workSplit.Name = "workSplit";
        workSplit.Orientation = Orientation.Horizontal;
        // 
        // workSplit.Panel1
        // 
        workSplit.Panel1.Controls.Add(queueCard);
        workSplit.Panel1.Controls.Add(runCard);
        workSplit.Panel1MinSize = 230;
        // 
        // workSplit.Panel2
        // 
        workSplit.Panel2.Controls.Add(logCard);
        workSplit.Panel2MinSize = 140;
        workSplit.Size = new Size(900, 496);
        workSplit.SplitterDistance = 268;
        workSplit.SplitterWidth = 16;
        workSplit.TabIndex = 4;
        workSplit.TabStop = false;
        // 
        // queueCard
        // 
        queueCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        queueCard.Controls.Add(queueTitleLabel);
        queueCard.Controls.Add(queueField);
        queueCard.Controls.Add(selectFilesButton);
        queueCard.Controls.Add(removeFileButton);
        queueCard.Location = new Point(0, 0);
        queueCard.Name = "queueCard";
        queueCard.Size = new Size(584, 268);
        queueCard.TabIndex = 0;
        queueCard.Tag = "tarjeta";
        // 
        // queueTitleLabel
        // 
        queueTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        queueTitleLabel.Location = new Point(20, 16);
        queueTitleLabel.Name = "queueTitleLabel";
        queueTitleLabel.Size = new Size(380, 26);
        queueTitleLabel.TabIndex = 0;
        queueTitleLabel.Text = "Cola de archivos";
        // 
        // queueField
        // 
        queueField.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        queueField.Controls.Add(inputListBox);
        queueField.Location = new Point(20, 52);
        queueField.Name = "queueField";
        queueField.Padding = new Padding(1);
        queueField.Size = new Size(392, 196);
        queueField.TabIndex = 1;
        queueField.Tag = "campo";
        // 
        // inputListBox
        // 
        inputListBox.BorderStyle = BorderStyle.None;
        inputListBox.Dock = DockStyle.Fill;
        inputListBox.HorizontalScrollbar = true;
        inputListBox.IntegralHeight = false;
        inputListBox.Location = new Point(1, 1);
        inputListBox.Name = "inputListBox";
        inputListBox.SelectionMode = SelectionMode.MultiExtended;
        inputListBox.Size = new Size(390, 194);
        inputListBox.TabIndex = 0;
        // 
        // selectFilesButton
        // 
        selectFilesButton.AccessibleName = "Añadir archivos";
        selectFilesButton.AccessibleRole = AccessibleRole.PushButton;
        selectFilesButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        selectFilesButton.BackColor = SystemColors.Control;
        selectFilesButton.ButtonStyle = BackStyle.lv_Flat;
        selectFilesButton.Caption = "Añadir archivos";
        selectFilesButton.CaptionAlign = ContentAlignment.MiddleLeft;
        selectFilesButton.Cursor = Cursors.Hand;
        selectFilesButton.DragIcon = null;
        selectFilesButton.GradientColor = SystemColors.ControlLight;
        selectFilesButton.HoverBackColor = SystemColors.Control;
        selectFilesButton.HoverForeColor = SystemColors.ControlText;
        selectFilesButton.Location = new Point(428, 52);
        selectFilesButton.MouseIcon = null;
        selectFilesButton.Name = "selectFilesButton";
        selectFilesButton.Picture = (Image)resources.GetObject("selectFilesButton.Picture");
        selectFilesButton.PictureAlign = ImagePlacement.LeftEdge;
        selectFilesButton.PictureSize = ImageSize.Size24x24;
        selectFilesButton.ResetDefaultColors = false;
        selectFilesButton.ShowFocusRect = false;
        selectFilesButton.Size = new Size(136, 40);
        selectFilesButton.TabIndex = 2;
        selectFilesButton.Click += SelectFilesButton_Click;
        // 
        // removeFileButton
        // 
        removeFileButton.AccessibleName = "Quitar selección";
        removeFileButton.AccessibleRole = AccessibleRole.PushButton;
        removeFileButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        removeFileButton.BackColor = SystemColors.Control;
        removeFileButton.ButtonStyle = BackStyle.lv_Flat;
        removeFileButton.Caption = "Quitar selección";
        removeFileButton.CaptionAlign = ContentAlignment.MiddleLeft;
        removeFileButton.Cursor = Cursors.Hand;
        removeFileButton.DragIcon = null;
        removeFileButton.GradientColor = SystemColors.ControlLight;
        removeFileButton.HoverBackColor = SystemColors.Control;
        removeFileButton.HoverForeColor = SystemColors.ControlText;
        removeFileButton.Location = new Point(428, 100);
        removeFileButton.MouseIcon = null;
        removeFileButton.Name = "removeFileButton";
        removeFileButton.Picture = (Image)resources.GetObject("removeFileButton.Picture");
        removeFileButton.PictureAlign = ImagePlacement.LeftEdge;
        removeFileButton.PictureSize = ImageSize.Size24x24;
        removeFileButton.ResetDefaultColors = false;
        removeFileButton.ShowFocusRect = false;
        removeFileButton.Size = new Size(136, 40);
        removeFileButton.TabIndex = 3;
        removeFileButton.Click += RemoveFileButton_Click;
        // 
        // runCard
        // 
        runCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        runCard.Controls.Add(runTitleLabel);
        runCard.Controls.Add(startButton);
        runCard.Controls.Add(cancelButton);
        runCard.Controls.Add(progressBar);
        runCard.Controls.Add(statusLabel);
        runCard.Location = new Point(600, 0);
        runCard.Name = "runCard";
        runCard.Size = new Size(300, 268);
        runCard.TabIndex = 1;
        runCard.Tag = "tarjeta";
        // 
        // runTitleLabel
        // 
        runTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        runTitleLabel.Location = new Point(20, 16);
        runTitleLabel.Name = "runTitleLabel";
        runTitleLabel.Size = new Size(260, 26);
        runTitleLabel.TabIndex = 0;
        runTitleLabel.Text = "Ejecución";
        // 
        // startButton
        // 
        startButton.AccessibleName = "Ejecutar operación";
        startButton.AccessibleRole = AccessibleRole.PushButton;
        startButton.BackColor = SystemColors.Control;
        startButton.ButtonStyle = BackStyle.lv_Flat;
        startButton.Caption = "Ejecutar operación";
        startButton.Cursor = Cursors.Hand;
        startButton.DragIcon = null;
        startButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        startButton.GradientColor = SystemColors.ControlLight;
        startButton.HoverBackColor = SystemColors.Control;
        startButton.HoverForeColor = SystemColors.ControlText;
        startButton.Location = new Point(20, 52);
        startButton.MouseIcon = null;
        startButton.Name = "startButton";
        startButton.Picture = (Image)resources.GetObject("startButton.Picture");
        startButton.PictureSize = ImageSize.Size24x24;
        startButton.ResetDefaultColors = false;
        startButton.ShowFocusRect = false;
        startButton.Size = new Size(260, 48);
        startButton.TabIndex = 1;
        startButton.Tag = "primario";
        startButton.Click += StartButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.AccessibleName = "Cancelar operación";
        cancelButton.AccessibleRole = AccessibleRole.PushButton;
        cancelButton.BackColor = SystemColors.Control;
        cancelButton.ButtonStyle = BackStyle.lv_Flat;
        cancelButton.Caption = "Cancelar operación";
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.DragIcon = null;
        cancelButton.Enabled = false;
        cancelButton.GradientColor = SystemColors.ControlLight;
        cancelButton.HoverBackColor = SystemColors.Control;
        cancelButton.HoverForeColor = SystemColors.ControlText;
        cancelButton.Location = new Point(20, 108);
        cancelButton.MouseIcon = null;
        cancelButton.Name = "cancelButton";
        cancelButton.Picture = (Image)resources.GetObject("cancelButton.Picture");
        cancelButton.PictureSize = ImageSize.Size24x24;
        cancelButton.ResetDefaultColors = false;
        cancelButton.ShowFocusRect = false;
        cancelButton.Size = new Size(260, 40);
        cancelButton.TabIndex = 2;
        cancelButton.Click += CancelButton_Click;
        // 
        // progressBar
        // 
        progressBar.Location = new Point(20, 168);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(260, 10);
        progressBar.TabIndex = 3;
        // 
        // statusLabel
        // 
        statusLabel.AutoEllipsis = true;
        statusLabel.Location = new Point(20, 188);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(260, 60);
        statusLabel.TabIndex = 4;
        statusLabel.Tag = "ayuda";
        statusLabel.Text = "Listo para comenzar";
        // 
        // logCard
        // 
        logCard.Controls.Add(logTitleLabel);
        logCard.Controls.Add(logField);
        logCard.Dock = DockStyle.Fill;
        logCard.Location = new Point(0, 0);
        logCard.Name = "logCard";
        logCard.Size = new Size(900, 212);
        logCard.TabIndex = 0;
        logCard.Tag = "tarjeta";
        // 
        // logTitleLabel
        // 
        logTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        logTitleLabel.Location = new Point(20, 16);
        logTitleLabel.Name = "logTitleLabel";
        logTitleLabel.Size = new Size(400, 26);
        logTitleLabel.TabIndex = 0;
        logTitleLabel.Text = "Registro de actividad";
        // 
        // logField
        // 
        logField.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logField.Controls.Add(logRichTextBox);
        logField.Location = new Point(20, 52);
        logField.Name = "logField";
        logField.Padding = new Padding(8, 6, 1, 1);
        logField.Size = new Size(860, 140);
        logField.TabIndex = 1;
        logField.Tag = "campo";
        // 
        // logRichTextBox
        // 
        logRichTextBox.BorderStyle = BorderStyle.None;
        logRichTextBox.DetectUrls = false;
        logRichTextBox.Dock = DockStyle.Fill;
        logRichTextBox.Font = new Font("Consolas", 9F);
        logRichTextBox.Location = new Point(8, 6);
        logRichTextBox.Name = "logRichTextBox";
        logRichTextBox.ReadOnly = true;
        logRichTextBox.Size = new Size(851, 133);
        logRichTextBox.TabIndex = 0;
        logRichTextBox.Text = "";
        // 
        // openFileDialog
        // 
        openFileDialog.Filter = "Archivos NSZ|*.nsp;*.nspz;*.nsz;*.xci;*.xcz;*.ncz|Todos los archivos|*.*";
        openFileDialog.Multiselect = true;
        // 
        // MainForm
        // 
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 760);
        Controls.Add(contentPanel);
        Controls.Add(sidebarPanel);
        Controls.Add(menuStrip);
        Font = new Font("Segoe UI", 9F);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(1000, 680);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NSZ Desktop";
        DragDrop += MainForm_DragDrop;
        DragEnter += MainForm_DragEnter;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        sidebarPanel.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        statusPill.ResumeLayout(false);
        dropPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dropPictureBox).EndInit();
        workSplit.Panel1.ResumeLayout(false);
        workSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)workSplit).EndInit();
        workSplit.ResumeLayout(false);
        queueCard.ResumeLayout(false);
        queueField.ResumeLayout(false);
        runCard.ResumeLayout(false);
        logCard.ResumeLayout(false);
        logField.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}
