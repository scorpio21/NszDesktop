using LaVolpe.Buttons.Net;

namespace NszDesktop.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel sidebarPanel = null!;
    private Panel navIndicator = null!;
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
    private Panel infoBar = null!;
    private Label infoGlyphLabel = null!;
    private Label infoTitleLabel = null!;
    private Label infoTextLabel = null!;
    private Panel dropPanel = null!;
    private PictureBox dropPictureBox = null!;
    private Label dropTitleLabel = null!;
    private Label dropHintLabel = null!;
    private LaVolpeButton selectFilesButton = null!;
    private Label queueTitleLabel = null!;
    private Label queueCountLabel = null!;
    private LaVolpeButton removeFileButton = null!;
    private Panel queueCard = null!;
    private ListBox inputListBox = null!;
    private Panel logCard = null!;
    private Label logTitleLabel = null!;
    private RichTextBox logRichTextBox = null!;
    private Panel commandBar = null!;
    private ProgressBar progressBar = null!;
    private Label settingsSummaryLabel = null!;
    private LaVolpeButton changeSettingsButton = null!;
    private Label statusLabel = null!;
    private LaVolpeButton optionsButton = null!;
    private LaVolpeButton cancelButton = null!;
    private LaVolpeButton startButton = null!;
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
        sidebarPanel = new Panel();
        navIndicator = new Panel();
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
        infoBar = new Panel();
        infoGlyphLabel = new Label();
        infoTitleLabel = new Label();
        infoTextLabel = new Label();
        dropPanel = new Panel();
        dropPictureBox = new PictureBox();
        dropTitleLabel = new Label();
        dropHintLabel = new Label();
        selectFilesButton = new LaVolpeButton();
        queueTitleLabel = new Label();
        queueCountLabel = new Label();
        removeFileButton = new LaVolpeButton();
        queueCard = new Panel();
        inputListBox = new ListBox();
        logCard = new Panel();
        logTitleLabel = new Label();
        logRichTextBox = new RichTextBox();
        commandBar = new Panel();
        progressBar = new ProgressBar();
        settingsSummaryLabel = new Label();
        changeSettingsButton = new LaVolpeButton();
        statusLabel = new Label();
        optionsButton = new LaVolpeButton();
        cancelButton = new LaVolpeButton();
        startButton = new LaVolpeButton();
        openFileDialog = new OpenFileDialog();
        toolTip = new ToolTip(components);
        sidebarPanel.SuspendLayout();
        contentPanel.SuspendLayout();
        statusPill.SuspendLayout();
        infoBar.SuspendLayout();
        dropPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dropPictureBox).BeginInit();
        queueCard.SuspendLayout();
        logCard.SuspendLayout();
        commandBar.SuspendLayout();
        SuspendLayout();
        //
        // sidebarPanel
        //
        sidebarPanel.Controls.Add(navIndicator);
        sidebarPanel.Controls.Add(compressButton);
        sidebarPanel.Controls.Add(decompressButton);
        sidebarPanel.Controls.Add(verifyButton);
        sidebarPanel.Controls.Add(sidebarLine);
        sidebarPanel.Controls.Add(infoButton);
        sidebarPanel.Controls.Add(titleKeysButton);
        sidebarPanel.Controls.Add(extractButton);
        sidebarPanel.Controls.Add(createButton);
        sidebarPanel.Controls.Add(undupeButton);
        sidebarPanel.Controls.Add(settingsNavButton);
        sidebarPanel.Dock = DockStyle.Left;
        sidebarPanel.Location = new Point(0, 0);
        sidebarPanel.Name = "sidebarPanel";
        sidebarPanel.Size = new Size(264, 760);
        sidebarPanel.TabIndex = 0;
        sidebarPanel.Tag = "lateral";
        //
        // navIndicator
        //
        navIndicator.Location = new Point(8, 18);
        navIndicator.Name = "navIndicator";
        navIndicator.Size = new Size(3, 16);
        navIndicator.TabIndex = 0;
        navIndicator.Tag = "acento";
        //
        // compressButton
        //
        compressButton.AccessibleName = "Comprimir";
        compressButton.AccessibleRole = AccessibleRole.RadioButton;
        compressButton.ButtonStyle = BackStyle.Hover;
        compressButton.Caption = "Comprimir";
        compressButton.CaptionAlign = ContentAlignment.MiddleLeft;
        compressButton.Cursor = Cursors.Hand;
        compressButton.Font = new Font("Segoe UI", 10F);
        compressButton.Location = new Point(8, 8);
        compressButton.Mode = ButtonMode.OptionButton;
        compressButton.Name = "compressButton";
        compressButton.Picture = (Image)resources.GetObject("compressButton.Picture");
        compressButton.PictureAlign = ImagePlacement.LeftEdge;
        compressButton.PictureSize = ImageSize.Size16x16;
        compressButton.ShowFocusRect = false;
        compressButton.Size = new Size(248, 36);
        compressButton.TabIndex = 1;
        compressButton.Tag = "nav";
        compressButton.Value = true;
        compressButton.SelectedChanged += CompressButton_SelectedChanged;
        //
        // decompressButton
        //
        decompressButton.AccessibleName = "Descomprimir";
        decompressButton.AccessibleRole = AccessibleRole.RadioButton;
        decompressButton.ButtonStyle = BackStyle.Hover;
        decompressButton.Caption = "Descomprimir";
        decompressButton.CaptionAlign = ContentAlignment.MiddleLeft;
        decompressButton.Cursor = Cursors.Hand;
        decompressButton.Font = new Font("Segoe UI", 10F);
        decompressButton.Location = new Point(8, 46);
        decompressButton.Mode = ButtonMode.OptionButton;
        decompressButton.Name = "decompressButton";
        decompressButton.Picture = (Image)resources.GetObject("decompressButton.Picture");
        decompressButton.PictureAlign = ImagePlacement.LeftEdge;
        decompressButton.PictureSize = ImageSize.Size16x16;
        decompressButton.ShowFocusRect = false;
        decompressButton.Size = new Size(248, 36);
        decompressButton.TabIndex = 2;
        decompressButton.Tag = "nav";
        decompressButton.SelectedChanged += DecompressButton_SelectedChanged;
        //
        // verifyButton
        //
        verifyButton.AccessibleName = "Verificar";
        verifyButton.AccessibleRole = AccessibleRole.RadioButton;
        verifyButton.ButtonStyle = BackStyle.Hover;
        verifyButton.Caption = "Verificar";
        verifyButton.CaptionAlign = ContentAlignment.MiddleLeft;
        verifyButton.Cursor = Cursors.Hand;
        verifyButton.Font = new Font("Segoe UI", 10F);
        verifyButton.Location = new Point(8, 84);
        verifyButton.Mode = ButtonMode.OptionButton;
        verifyButton.Name = "verifyButton";
        verifyButton.Picture = (Image)resources.GetObject("verifyButton.Picture");
        verifyButton.PictureAlign = ImagePlacement.LeftEdge;
        verifyButton.PictureSize = ImageSize.Size16x16;
        verifyButton.ShowFocusRect = false;
        verifyButton.Size = new Size(248, 36);
        verifyButton.TabIndex = 3;
        verifyButton.Tag = "nav";
        verifyButton.SelectedChanged += VerifyButton_SelectedChanged;
        //
        // sidebarLine
        //
        sidebarLine.Location = new Point(20, 130);
        sidebarLine.Name = "sidebarLine";
        sidebarLine.Size = new Size(224, 1);
        sidebarLine.TabIndex = 4;
        sidebarLine.Tag = "linea";
        //
        // infoButton
        //
        infoButton.AccessibleName = "Información";
        infoButton.AccessibleRole = AccessibleRole.RadioButton;
        infoButton.ButtonStyle = BackStyle.Hover;
        infoButton.Caption = "Información";
        infoButton.CaptionAlign = ContentAlignment.MiddleLeft;
        infoButton.Cursor = Cursors.Hand;
        infoButton.Font = new Font("Segoe UI", 10F);
        infoButton.Location = new Point(8, 141);
        infoButton.Mode = ButtonMode.OptionButton;
        infoButton.Name = "infoButton";
        infoButton.Picture = (Image)resources.GetObject("infoButton.Picture");
        infoButton.PictureAlign = ImagePlacement.LeftEdge;
        infoButton.PictureSize = ImageSize.Size16x16;
        infoButton.ShowFocusRect = false;
        infoButton.Size = new Size(248, 36);
        infoButton.TabIndex = 5;
        infoButton.Tag = "nav";
        infoButton.SelectedChanged += InfoButton_SelectedChanged;
        //
        // titleKeysButton
        //
        titleKeysButton.AccessibleName = "Title Keys";
        titleKeysButton.AccessibleRole = AccessibleRole.RadioButton;
        titleKeysButton.ButtonStyle = BackStyle.Hover;
        titleKeysButton.Caption = "Title Keys";
        titleKeysButton.CaptionAlign = ContentAlignment.MiddleLeft;
        titleKeysButton.Cursor = Cursors.Hand;
        titleKeysButton.Font = new Font("Segoe UI", 10F);
        titleKeysButton.Location = new Point(8, 179);
        titleKeysButton.Mode = ButtonMode.OptionButton;
        titleKeysButton.Name = "titleKeysButton";
        titleKeysButton.Picture = (Image)resources.GetObject("titleKeysButton.Picture");
        titleKeysButton.PictureAlign = ImagePlacement.LeftEdge;
        titleKeysButton.PictureSize = ImageSize.Size16x16;
        titleKeysButton.ShowFocusRect = false;
        titleKeysButton.Size = new Size(248, 36);
        titleKeysButton.TabIndex = 6;
        titleKeysButton.Tag = "nav";
        titleKeysButton.SelectedChanged += TitleKeysButton_SelectedChanged;
        //
        // extractButton
        //
        extractButton.AccessibleName = "Extraer";
        extractButton.AccessibleRole = AccessibleRole.RadioButton;
        extractButton.ButtonStyle = BackStyle.Hover;
        extractButton.Caption = "Extraer";
        extractButton.CaptionAlign = ContentAlignment.MiddleLeft;
        extractButton.Cursor = Cursors.Hand;
        extractButton.Font = new Font("Segoe UI", 10F);
        extractButton.Location = new Point(8, 217);
        extractButton.Mode = ButtonMode.OptionButton;
        extractButton.Name = "extractButton";
        extractButton.Picture = (Image)resources.GetObject("extractButton.Picture");
        extractButton.PictureAlign = ImagePlacement.LeftEdge;
        extractButton.PictureSize = ImageSize.Size16x16;
        extractButton.ShowFocusRect = false;
        extractButton.Size = new Size(248, 36);
        extractButton.TabIndex = 7;
        extractButton.Tag = "nav";
        extractButton.SelectedChanged += ExtractButton_SelectedChanged;
        //
        // createButton
        //
        createButton.AccessibleName = "Crear NSP";
        createButton.AccessibleRole = AccessibleRole.RadioButton;
        createButton.ButtonStyle = BackStyle.Hover;
        createButton.Caption = "Crear NSP";
        createButton.CaptionAlign = ContentAlignment.MiddleLeft;
        createButton.Cursor = Cursors.Hand;
        createButton.Font = new Font("Segoe UI", 10F);
        createButton.Location = new Point(8, 255);
        createButton.Mode = ButtonMode.OptionButton;
        createButton.Name = "createButton";
        createButton.Picture = (Image)resources.GetObject("createButton.Picture");
        createButton.PictureAlign = ImagePlacement.LeftEdge;
        createButton.PictureSize = ImageSize.Size16x16;
        createButton.ShowFocusRect = false;
        createButton.Size = new Size(248, 36);
        createButton.TabIndex = 8;
        createButton.Tag = "nav";
        createButton.SelectedChanged += CreateButton_SelectedChanged;
        //
        // undupeButton
        //
        undupeButton.AccessibleName = "Deduplicar";
        undupeButton.AccessibleRole = AccessibleRole.RadioButton;
        undupeButton.ButtonStyle = BackStyle.Hover;
        undupeButton.Caption = "Deduplicar";
        undupeButton.CaptionAlign = ContentAlignment.MiddleLeft;
        undupeButton.Cursor = Cursors.Hand;
        undupeButton.Font = new Font("Segoe UI", 10F);
        undupeButton.Location = new Point(8, 293);
        undupeButton.Mode = ButtonMode.OptionButton;
        undupeButton.Name = "undupeButton";
        undupeButton.Picture = (Image)resources.GetObject("undupeButton.Picture");
        undupeButton.PictureAlign = ImagePlacement.LeftEdge;
        undupeButton.PictureSize = ImageSize.Size16x16;
        undupeButton.ShowFocusRect = false;
        undupeButton.Size = new Size(248, 36);
        undupeButton.TabIndex = 9;
        undupeButton.Tag = "nav";
        undupeButton.SelectedChanged += UndupeButton_SelectedChanged;
        //
        // settingsNavButton
        //
        settingsNavButton.AccessibleName = "Configuración";
        settingsNavButton.AccessibleRole = AccessibleRole.PushButton;
        settingsNavButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        settingsNavButton.ButtonStyle = BackStyle.Hover;
        settingsNavButton.Caption = "Configuración";
        settingsNavButton.CaptionAlign = ContentAlignment.MiddleLeft;
        settingsNavButton.Cursor = Cursors.Hand;
        settingsNavButton.Font = new Font("Segoe UI", 10F);
        settingsNavButton.Location = new Point(8, 716);
        settingsNavButton.Name = "settingsNavButton";
        settingsNavButton.Picture = (Image)resources.GetObject("settingsNavButton.Picture");
        settingsNavButton.PictureAlign = ImagePlacement.LeftEdge;
        settingsNavButton.PictureSize = ImageSize.Size16x16;
        settingsNavButton.ShowFocusRect = false;
        settingsNavButton.Size = new Size(248, 36);
        settingsNavButton.TabIndex = 10;
        settingsNavButton.Tag = "nav";
        settingsNavButton.Click += OpenSettings_Click;
        //
        // contentPanel
        //
        contentPanel.Controls.Add(operationLabel);
        contentPanel.Controls.Add(statusPill);
        contentPanel.Controls.Add(subtitleLabel);
        contentPanel.Controls.Add(infoBar);
        contentPanel.Controls.Add(dropPanel);
        contentPanel.Controls.Add(queueTitleLabel);
        contentPanel.Controls.Add(queueCountLabel);
        contentPanel.Controls.Add(removeFileButton);
        contentPanel.Controls.Add(queueCard);
        contentPanel.Controls.Add(logCard);
        contentPanel.Controls.Add(commandBar);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(264, 0);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(916, 760);
        contentPanel.TabIndex = 1;
        contentPanel.Tag = "capa";
        //
        // operationLabel
        //
        operationLabel.AutoEllipsis = true;
        operationLabel.Font = new Font("Segoe UI Semibold", 21F);
        operationLabel.Location = new Point(36, 24);
        operationLabel.Name = "operationLabel";
        operationLabel.Size = new Size(560, 42);
        operationLabel.TabIndex = 0;
        operationLabel.Text = "Comprimir";
        //
        // statusPill
        //
        statusPill.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusPill.Controls.Add(headerStatusLabel);
        statusPill.Location = new Point(752, 34);
        statusPill.Name = "statusPill";
        statusPill.Size = new Size(124, 24);
        statusPill.TabIndex = 1;
        statusPill.Tag = "pill";
        //
        // headerStatusLabel
        //
        headerStatusLabel.Dock = DockStyle.Fill;
        headerStatusLabel.Font = new Font("Segoe UI Semibold", 8.25F);
        headerStatusLabel.Location = new Point(0, 0);
        headerStatusLabel.Name = "headerStatusLabel";
        headerStatusLabel.Size = new Size(124, 24);
        headerStatusLabel.TabIndex = 0;
        headerStatusLabel.Tag = "pill";
        headerStatusLabel.Text = "Listo";
        headerStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // subtitleLabel
        //
        subtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        subtitleLabel.AutoEllipsis = true;
        subtitleLabel.Font = new Font("Segoe UI", 10.5F);
        subtitleLabel.Location = new Point(40, 68);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(836, 22);
        subtitleLabel.TabIndex = 2;
        subtitleLabel.Tag = "ayuda";
        subtitleLabel.Text = "Convierte NSP y XCI en NSZ y XCZ sin perder datos.";
        //
        // infoBar
        //
        infoBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        infoBar.Controls.Add(infoGlyphLabel);
        infoBar.Controls.Add(infoTitleLabel);
        infoBar.Controls.Add(infoTextLabel);
        infoBar.Location = new Point(40, 106);
        infoBar.Name = "infoBar";
        infoBar.Size = new Size(836, 48);
        infoBar.TabIndex = 3;
        infoBar.Tag = "info";
        //
        // infoGlyphLabel
        //
        infoGlyphLabel.Font = new Font("Segoe MDL2 Assets", 12F);
        infoGlyphLabel.Location = new Point(14, 12);
        infoGlyphLabel.Name = "infoGlyphLabel";
        infoGlyphLabel.Size = new Size(24, 24);
        infoGlyphLabel.TabIndex = 0;
        infoGlyphLabel.Tag = "glifo";
        infoGlyphLabel.Text = "";
        infoGlyphLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // infoTitleLabel
        //
        infoTitleLabel.AutoSize = true;
        infoTitleLabel.Font = new Font("Segoe UI Semibold", 10.5F);
        infoTitleLabel.Location = new Point(44, 13);
        infoTitleLabel.Name = "infoTitleLabel";
        infoTitleLabel.Size = new Size(94, 19);
        infoTitleLabel.TabIndex = 1;
        infoTitleLabel.Tag = "info";
        infoTitleLabel.Text = "Claves listas";
        //
        // infoTextLabel
        //
        infoTextLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        infoTextLabel.AutoEllipsis = true;
        infoTextLabel.Font = new Font("Segoe UI", 10.5F);
        infoTextLabel.Location = new Point(146, 13);
        infoTextLabel.Name = "infoTextLabel";
        infoTextLabel.Size = new Size(674, 22);
        infoTextLabel.TabIndex = 2;
        infoTextLabel.Tag = "info";
        infoTextLabel.Text = "prod.keys se ha cargado desde .switch";
        //
        // dropPanel
        //
        dropPanel.AllowDrop = true;
        dropPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dropPanel.Controls.Add(dropPictureBox);
        dropPanel.Controls.Add(dropTitleLabel);
        dropPanel.Controls.Add(dropHintLabel);
        dropPanel.Controls.Add(selectFilesButton);
        dropPanel.Cursor = Cursors.Hand;
        dropPanel.Location = new Point(40, 170);
        dropPanel.Name = "dropPanel";
        dropPanel.Size = new Size(836, 72);
        dropPanel.TabIndex = 4;
        dropPanel.Tag = "zona";
        dropPanel.Click += SelectFilesButton_Click;
        dropPanel.DragDrop += MainForm_DragDrop;
        dropPanel.DragEnter += MainForm_DragEnter;
        dropPanel.DragLeave += DropPanel_DragLeave;
        //
        // dropPictureBox
        //
        dropPictureBox.Image = (Image)resources.GetObject("dropPictureBox.Image");
        dropPictureBox.Location = new Point(20, 24);
        dropPictureBox.Name = "dropPictureBox";
        dropPictureBox.Size = new Size(24, 24);
        dropPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        dropPictureBox.TabIndex = 0;
        dropPictureBox.TabStop = false;
        dropPictureBox.Tag = "icono";
        dropPictureBox.Click += SelectFilesButton_Click;
        //
        // dropTitleLabel
        //
        dropTitleLabel.AllowDrop = true;
        dropTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dropTitleLabel.AutoEllipsis = true;
        dropTitleLabel.Font = new Font("Segoe UI", 10.5F);
        dropTitleLabel.Location = new Point(60, 14);
        dropTitleLabel.Name = "dropTitleLabel";
        dropTitleLabel.Size = new Size(620, 22);
        dropTitleLabel.TabIndex = 1;
        dropTitleLabel.Text = "Añadir archivos";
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
        dropHintLabel.Location = new Point(60, 38);
        dropHintLabel.Name = "dropHintLabel";
        dropHintLabel.Size = new Size(620, 20);
        dropHintLabel.TabIndex = 2;
        dropHintLabel.Tag = "ayuda";
        dropHintLabel.Text = "Arrastra NSP, XCI o carpetas aquí, o elígelos en el explorador";
        dropHintLabel.Click += SelectFilesButton_Click;
        dropHintLabel.DragDrop += MainForm_DragDrop;
        dropHintLabel.DragEnter += MainForm_DragEnter;
        dropHintLabel.DragLeave += DropPanel_DragLeave;
        //
        // selectFilesButton
        //
        selectFilesButton.AccessibleName = "Examinar";
        selectFilesButton.AccessibleRole = AccessibleRole.PushButton;
        selectFilesButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        selectFilesButton.ButtonStyle = BackStyle.lv_Flat;
        selectFilesButton.Caption = "Examinar…";
        selectFilesButton.Cursor = Cursors.Hand;
        selectFilesButton.Font = new Font("Segoe UI", 10F);
        selectFilesButton.Location = new Point(696, 20);
        selectFilesButton.Name = "selectFilesButton";
        selectFilesButton.ShowFocusRect = false;
        selectFilesButton.Size = new Size(124, 32);
        selectFilesButton.TabIndex = 3;
        selectFilesButton.Click += SelectFilesButton_Click;
        //
        // queueTitleLabel
        //
        queueTitleLabel.AutoSize = true;
        queueTitleLabel.Font = new Font("Segoe UI Semibold", 10.5F);
        queueTitleLabel.Location = new Point(40, 266);
        queueTitleLabel.Name = "queueTitleLabel";
        queueTitleLabel.Size = new Size(57, 19);
        queueTitleLabel.TabIndex = 5;
        queueTitleLabel.Text = "En cola";
        //
        // queueCountLabel
        //
        queueCountLabel.AutoEllipsis = true;
        queueCountLabel.Location = new Point(160, 268);
        queueCountLabel.Name = "queueCountLabel";
        queueCountLabel.Size = new Size(400, 18);
        queueCountLabel.TabIndex = 6;
        queueCountLabel.Tag = "ayuda";
        queueCountLabel.Text = "La cola está vacía";
        //
        // removeFileButton
        //
        removeFileButton.AccessibleName = "Quitar selección";
        removeFileButton.AccessibleRole = AccessibleRole.PushButton;
        removeFileButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        removeFileButton.ButtonStyle = BackStyle.Hover;
        removeFileButton.Caption = "Quitar selección";
        removeFileButton.Cursor = Cursors.Hand;
        removeFileButton.Font = new Font("Segoe UI", 10F);
        removeFileButton.Location = new Point(716, 260);
        removeFileButton.Name = "removeFileButton";
        removeFileButton.ShowFocusRect = false;
        removeFileButton.Size = new Size(160, 30);
        removeFileButton.TabIndex = 7;
        removeFileButton.Tag = "sutil";
        removeFileButton.Click += RemoveFileButton_Click;
        //
        // queueCard
        //
        queueCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        queueCard.Controls.Add(inputListBox);
        queueCard.Location = new Point(40, 298);
        queueCard.Name = "queueCard";
        queueCard.Padding = new Padding(1, 4, 1, 4);
        queueCard.Size = new Size(836, 214);
        queueCard.TabIndex = 8;
        queueCard.Tag = "tarjeta";
        //
        // inputListBox
        //
        inputListBox.AllowDrop = true;
        inputListBox.BorderStyle = BorderStyle.None;
        inputListBox.Dock = DockStyle.Fill;
        inputListBox.DrawMode = DrawMode.OwnerDrawFixed;
        inputListBox.IntegralHeight = false;
        inputListBox.ItemHeight = 56;
        inputListBox.Location = new Point(1, 4);
        inputListBox.Name = "inputListBox";
        inputListBox.SelectionMode = SelectionMode.MultiExtended;
        inputListBox.Size = new Size(834, 206);
        inputListBox.TabIndex = 0;
        inputListBox.DrawItem += InputListBox_DrawItem;
        inputListBox.DragDrop += MainForm_DragDrop;
        inputListBox.DragEnter += MainForm_DragEnter;
        inputListBox.KeyDown += InputListBox_KeyDown;
        inputListBox.Resize += InputListBox_Resize;
        //
        // logCard
        //
        logCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logCard.Controls.Add(logTitleLabel);
        logCard.Controls.Add(logRichTextBox);
        logCard.Location = new Point(40, 528);
        logCard.Name = "logCard";
        logCard.Size = new Size(836, 132);
        logCard.TabIndex = 9;
        logCard.Tag = "tarjeta";
        //
        // logTitleLabel
        //
        logTitleLabel.AutoSize = true;
        logTitleLabel.Font = new Font("Segoe UI Semibold", 10.5F);
        logTitleLabel.Location = new Point(16, 10);
        logTitleLabel.Name = "logTitleLabel";
        logTitleLabel.Size = new Size(152, 19);
        logTitleLabel.TabIndex = 0;
        logTitleLabel.Text = "Registro de actividad";
        //
        // logRichTextBox
        //
        logRichTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logRichTextBox.BorderStyle = BorderStyle.None;
        logRichTextBox.DetectUrls = false;
        logRichTextBox.Font = new Font("Consolas", 9F);
        logRichTextBox.Location = new Point(16, 38);
        logRichTextBox.Name = "logRichTextBox";
        logRichTextBox.ReadOnly = true;
        logRichTextBox.Size = new Size(804, 84);
        logRichTextBox.TabIndex = 1;
        logRichTextBox.Text = "";
        //
        // commandBar
        //
        commandBar.Controls.Add(progressBar);
        commandBar.Controls.Add(settingsSummaryLabel);
        commandBar.Controls.Add(changeSettingsButton);
        commandBar.Controls.Add(statusLabel);
        commandBar.Controls.Add(optionsButton);
        commandBar.Controls.Add(cancelButton);
        commandBar.Controls.Add(startButton);
        commandBar.Dock = DockStyle.Bottom;
        commandBar.Location = new Point(0, 684);
        commandBar.Name = "commandBar";
        commandBar.Size = new Size(916, 76);
        commandBar.TabIndex = 10;
        commandBar.Tag = "barra";
        //
        // progressBar
        //
        progressBar.Dock = DockStyle.Top;
        progressBar.Location = new Point(0, 0);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(916, 3);
        progressBar.TabIndex = 0;
        progressBar.Visible = false;
        //
        // settingsSummaryLabel
        //
        settingsSummaryLabel.AutoEllipsis = true;
        settingsSummaryLabel.Location = new Point(40, 16);
        settingsSummaryLabel.Name = "settingsSummaryLabel";
        settingsSummaryLabel.Size = new Size(300, 20);
        settingsSummaryLabel.TabIndex = 1;
        settingsSummaryLabel.Tag = "ayuda";
        settingsSummaryLabel.Text = "Nivel 18, modo sólido, salida junto al original";
        //
        // changeSettingsButton
        //
        changeSettingsButton.AccessibleName = "Cambiar ajustes";
        changeSettingsButton.AccessibleRole = AccessibleRole.PushButton;
        changeSettingsButton.ButtonStyle = BackStyle.Hover;
        changeSettingsButton.Caption = "Cambiar";
        changeSettingsButton.Cursor = Cursors.Hand;
        changeSettingsButton.Location = new Point(344, 12);
        changeSettingsButton.Name = "changeSettingsButton";
        changeSettingsButton.ShowFocusRect = false;
        changeSettingsButton.Size = new Size(72, 28);
        changeSettingsButton.TabIndex = 2;
        changeSettingsButton.Tag = "sutil";
        changeSettingsButton.Click += OpenSettings_Click;
        //
        // statusLabel
        //
        statusLabel.AutoEllipsis = true;
        statusLabel.Location = new Point(40, 42);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(376, 20);
        statusLabel.TabIndex = 3;
        statusLabel.Text = "Añade archivos para empezar";
        //
        // optionsButton
        //
        optionsButton.AccessibleName = "Opciones";
        optionsButton.AccessibleRole = AccessibleRole.PushButton;
        optionsButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        optionsButton.ButtonStyle = BackStyle.lv_Flat;
        optionsButton.Caption = "Opciones";
        optionsButton.Cursor = Cursors.Hand;
        optionsButton.Font = new Font("Segoe UI", 10F);
        optionsButton.Location = new Point(538, 20);
        optionsButton.Name = "optionsButton";
        optionsButton.ShowFocusRect = false;
        optionsButton.Size = new Size(120, 36);
        optionsButton.TabIndex = 4;
        optionsButton.Click += OpenSettings_Click;
        //
        // cancelButton
        //
        cancelButton.AccessibleName = "Cancelar operación";
        cancelButton.AccessibleRole = AccessibleRole.PushButton;
        cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cancelButton.ButtonStyle = BackStyle.lv_Flat;
        cancelButton.Caption = "Cancelar";
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.Font = new Font("Segoe UI", 10F);
        cancelButton.Location = new Point(538, 20);
        cancelButton.Name = "cancelButton";
        cancelButton.ShowFocusRect = false;
        cancelButton.Size = new Size(120, 36);
        cancelButton.TabIndex = 5;
        cancelButton.Visible = false;
        cancelButton.Click += CancelButton_Click;
        //
        // startButton
        //
        startButton.AccessibleName = "Ejecutar operación";
        startButton.AccessibleRole = AccessibleRole.PushButton;
        startButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        startButton.ButtonStyle = BackStyle.lv_Flat;
        startButton.Caption = "Comprimir";
        startButton.Cursor = Cursors.Hand;
        startButton.Font = new Font("Segoe UI Semibold", 10F);
        startButton.Location = new Point(666, 20);
        startButton.Name = "startButton";
        startButton.Picture = (Image)resources.GetObject("startButton.Picture");
        startButton.PictureAlign = ImagePlacement.LeftOfCaption;
        startButton.PictureSize = ImageSize.Size16x16;
        startButton.ShowFocusRect = false;
        startButton.Size = new Size(210, 36);
        startButton.TabIndex = 6;
        startButton.Tag = "primario";
        startButton.Click += StartButton_Click;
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
        Font = new Font("Segoe UI", 9F);
        Icon = (Icon)resources.GetObject("$this.Icon");
        KeyPreview = true;
        MinimumSize = new Size(1080, 700);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NSZ Desktop";
        DragDrop += MainForm_DragDrop;
        DragEnter += MainForm_DragEnter;
        sidebarPanel.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        contentPanel.PerformLayout();
        statusPill.ResumeLayout(false);
        infoBar.ResumeLayout(false);
        infoBar.PerformLayout();
        dropPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dropPictureBox).EndInit();
        queueCard.ResumeLayout(false);
        logCard.ResumeLayout(false);
        logCard.PerformLayout();
        commandBar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
