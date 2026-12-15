using LaVolpe.Buttons.Net;

namespace NszDesktop.Forms;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel settingsNavPanel = null!;
    private Label settingsHeaderLabel = null!;
    private Label settingsIntroLabel = null!;
    private LaVolpeButton navGeneralButton = null!;
    private LaVolpeButton navAppearanceButton = null!;
    private LaVolpeButton navPerformanceButton = null!;
    private LaVolpeButton navCompressionButton = null!;
    private LaVolpeButton navVerificationButton = null!;
    private LaVolpeButton navDeduplicationButton = null!;
    private LaVolpeButton navAdvancedButton = null!;
    private Panel contentScroll = null!;
    private Panel generalCard = null!;
    private Label generalTitleLabel = null!;
    private Label executableLabel = null!;
    private Panel executableField = null!;
    private TextBox executableTextBox = null!;
    private Label keysLabel = null!;
    private Panel keysField = null!;
    private TextBox keysTextBox = null!;
    private LaVolpeButton keysBrowseButton = null!;
    private Label outputLabel = null!;
    private Panel outputField = null!;
    private TextBox outputTextBox = null!;
    private LaVolpeButton outputBrowseButton = null!;
    private Panel appearanceCard = null!;
    private Label appearanceTitleLabel = null!;
    private Label languageLabel = null!;
    private ComboBox languageCombo = null!;
    private CheckBox darkModeCheckBox = null!;
    private Panel performanceCard = null!;
    private Label performanceTitleLabel = null!;
    private Label levelLabel = null!;
    private NumericUpDown levelNumeric = null!;
    private Label blockSizeLabel = null!;
    private NumericUpDown blockSizeNumeric = null!;
    private Label threadsLabel = null!;
    private NumericUpDown threadsNumeric = null!;
    private Label multiLabel = null!;
    private NumericUpDown multiNumeric = null!;
    private Label depthLabel = null!;
    private NumericUpDown depthNumeric = null!;
    private Panel compressionCard = null!;
    private Label compressionTitleLabel = null!;
    private CheckBox blockCheckBox = null!;
    private CheckBox solidCheckBox = null!;
    private CheckBox longCheckBox = null!;
    private CheckBox keepCheckBox = null!;
    private CheckBox fixPaddingCheckBox = null!;
    private CheckBox overwriteCheckBox = null!;
    private CheckBox removeSourceCheckBox = null!;
    private Panel verificationCard = null!;
    private Label verificationTitleLabel = null!;
    private Label verifyLabel = null!;
    private ComboBox verifyCombo = null!;
    private Panel deduplicationCard = null!;
    private Label deduplicationTitleLabel = null!;
    private CheckBox undupeDryRunCheckBox = null!;
    private CheckBox undupeRenameCheckBox = null!;
    private CheckBox undupeHardlinkCheckBox = null!;
    private CheckBox undupeOldVersionsCheckBox = null!;
    private Label priorityLabel = null!;
    private Panel priorityField = null!;
    private TextBox priorityTextBox = null!;
    private Label whitelistLabel = null!;
    private Panel whitelistField = null!;
    private TextBox whitelistTextBox = null!;
    private Label blacklistLabel = null!;
    private Panel blacklistField = null!;
    private TextBox blacklistTextBox = null!;
    private Panel advancedCard = null!;
    private Label advancedTitleLabel = null!;
    private Label extractRegexLabel = null!;
    private Panel extractRegexField = null!;
    private TextBox extractRegexTextBox = null!;
    private CheckBox parseCnmtCheckBox = null!;
    private CheckBox removeOldVersionCheckBox = null!;
    private CheckBox machineReadableCheckBox = null!;
    private CheckBox minimalOutputCheckBox = null!;
    private Panel footerPanel = null!;
    private Panel footerLine = null!;
    private LaVolpeButton cancelButton = null!;
    private LaVolpeButton saveButton = null!;
    private ToolTip toolTip = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
        settingsNavPanel = new Panel();
        settingsHeaderLabel = new Label();
        settingsIntroLabel = new Label();
        navGeneralButton = new LaVolpeButton();
        navAppearanceButton = new LaVolpeButton();
        navPerformanceButton = new LaVolpeButton();
        navCompressionButton = new LaVolpeButton();
        navVerificationButton = new LaVolpeButton();
        navDeduplicationButton = new LaVolpeButton();
        navAdvancedButton = new LaVolpeButton();
        contentScroll = new Panel();
        generalCard = new Panel();
        generalTitleLabel = new Label();
        executableLabel = new Label();
        executableField = new Panel();
        executableTextBox = new TextBox();
        keysLabel = new Label();
        keysField = new Panel();
        keysTextBox = new TextBox();
        keysBrowseButton = new LaVolpeButton();
        outputLabel = new Label();
        outputField = new Panel();
        outputTextBox = new TextBox();
        outputBrowseButton = new LaVolpeButton();
        appearanceCard = new Panel();
        appearanceTitleLabel = new Label();
        languageLabel = new Label();
        languageCombo = new ComboBox();
        darkModeCheckBox = new CheckBox();
        performanceCard = new Panel();
        performanceTitleLabel = new Label();
        levelLabel = new Label();
        levelNumeric = new NumericUpDown();
        blockSizeLabel = new Label();
        blockSizeNumeric = new NumericUpDown();
        threadsLabel = new Label();
        threadsNumeric = new NumericUpDown();
        multiLabel = new Label();
        multiNumeric = new NumericUpDown();
        depthLabel = new Label();
        depthNumeric = new NumericUpDown();
        compressionCard = new Panel();
        compressionTitleLabel = new Label();
        blockCheckBox = new CheckBox();
        solidCheckBox = new CheckBox();
        longCheckBox = new CheckBox();
        keepCheckBox = new CheckBox();
        fixPaddingCheckBox = new CheckBox();
        overwriteCheckBox = new CheckBox();
        removeSourceCheckBox = new CheckBox();
        verificationCard = new Panel();
        verificationTitleLabel = new Label();
        verifyLabel = new Label();
        verifyCombo = new ComboBox();
        deduplicationCard = new Panel();
        deduplicationTitleLabel = new Label();
        undupeDryRunCheckBox = new CheckBox();
        undupeRenameCheckBox = new CheckBox();
        undupeHardlinkCheckBox = new CheckBox();
        undupeOldVersionsCheckBox = new CheckBox();
        priorityLabel = new Label();
        priorityField = new Panel();
        priorityTextBox = new TextBox();
        whitelistLabel = new Label();
        whitelistField = new Panel();
        whitelistTextBox = new TextBox();
        blacklistLabel = new Label();
        blacklistField = new Panel();
        blacklistTextBox = new TextBox();
        advancedCard = new Panel();
        advancedTitleLabel = new Label();
        extractRegexLabel = new Label();
        extractRegexField = new Panel();
        extractRegexTextBox = new TextBox();
        parseCnmtCheckBox = new CheckBox();
        removeOldVersionCheckBox = new CheckBox();
        machineReadableCheckBox = new CheckBox();
        minimalOutputCheckBox = new CheckBox();
        footerPanel = new Panel();
        footerLine = new Panel();
        cancelButton = new LaVolpeButton();
        saveButton = new LaVolpeButton();
        toolTip = new ToolTip(components);
        settingsNavPanel.SuspendLayout();
        contentScroll.SuspendLayout();
        generalCard.SuspendLayout();
        executableField.SuspendLayout();
        keysField.SuspendLayout();
        outputField.SuspendLayout();
        appearanceCard.SuspendLayout();
        performanceCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)levelNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)blockSizeNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)threadsNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)multiNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)depthNumeric).BeginInit();
        compressionCard.SuspendLayout();
        verificationCard.SuspendLayout();
        deduplicationCard.SuspendLayout();
        priorityField.SuspendLayout();
        whitelistField.SuspendLayout();
        blacklistField.SuspendLayout();
        advancedCard.SuspendLayout();
        extractRegexField.SuspendLayout();
        footerPanel.SuspendLayout();
        SuspendLayout();
        //
        // settingsNavPanel
        //
        settingsNavPanel.Controls.Add(settingsHeaderLabel);
        settingsNavPanel.Controls.Add(settingsIntroLabel);
        settingsNavPanel.Controls.Add(navGeneralButton);
        settingsNavPanel.Controls.Add(navAppearanceButton);
        settingsNavPanel.Controls.Add(navPerformanceButton);
        settingsNavPanel.Controls.Add(navCompressionButton);
        settingsNavPanel.Controls.Add(navVerificationButton);
        settingsNavPanel.Controls.Add(navDeduplicationButton);
        settingsNavPanel.Controls.Add(navAdvancedButton);
        settingsNavPanel.Dock = DockStyle.Left;
        settingsNavPanel.Location = new Point(0, 0);
        settingsNavPanel.Name = "settingsNavPanel";
        settingsNavPanel.Size = new Size(232, 652);
        settingsNavPanel.TabIndex = 0;
        settingsNavPanel.Tag = "lateral";
        //
        // settingsHeaderLabel
        //
        settingsHeaderLabel.AutoEllipsis = true;
        settingsHeaderLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        settingsHeaderLabel.Location = new Point(18, 18);
        settingsHeaderLabel.Name = "settingsHeaderLabel";
        settingsHeaderLabel.Size = new Size(200, 34);
        settingsHeaderLabel.TabIndex = 0;
        settingsHeaderLabel.Text = "Configuración";
        //
        // settingsIntroLabel
        //
        settingsIntroLabel.Location = new Point(20, 56);
        settingsIntroLabel.Name = "settingsIntroLabel";
        settingsIntroLabel.Size = new Size(198, 52);
        settingsIntroLabel.TabIndex = 1;
        settingsIntroLabel.Tag = "ayuda";
        settingsIntroLabel.Text = "Personaliza el motor NSZ y el comportamiento de las operaciones.";
        //
        // navGeneralButton
        //
        navGeneralButton.ButtonShape = ButtonShape.Rectangular;
        navGeneralButton.ButtonStyle = BackStyle.Hover;
        navGeneralButton.Caption = "General";
        navGeneralButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navGeneralButton.Cursor = Cursors.Hand;
        navGeneralButton.Location = new Point(12, 124);
        navGeneralButton.Mode = ButtonMode.OptionButton;
        navGeneralButton.Name = "navGeneralButton";
        navGeneralButton.Picture = (Image)resources.GetObject("navGeneralButton.Picture");
        navGeneralButton.PictureAlign = ImagePlacement.LeftEdge;
        navGeneralButton.PictureSize = ImageSize.Size24x24;
        navGeneralButton.ShowFocusRect = false;
        navGeneralButton.Size = new Size(208, 40);
        navGeneralButton.TabIndex = 2;
        navGeneralButton.Tag = "nav";
        navGeneralButton.Value = true;
        navGeneralButton.Click += SectionButton_Click;
        //
        // navAppearanceButton
        //
        navAppearanceButton.ButtonShape = ButtonShape.Rectangular;
        navAppearanceButton.ButtonStyle = BackStyle.Hover;
        navAppearanceButton.Caption = "Apariencia";
        navAppearanceButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navAppearanceButton.Cursor = Cursors.Hand;
        navAppearanceButton.Location = new Point(12, 168);
        navAppearanceButton.Mode = ButtonMode.OptionButton;
        navAppearanceButton.Name = "navAppearanceButton";
        navAppearanceButton.Picture = (Image)resources.GetObject("navAppearanceButton.Picture");
        navAppearanceButton.PictureAlign = ImagePlacement.LeftEdge;
        navAppearanceButton.PictureSize = ImageSize.Size24x24;
        navAppearanceButton.ShowFocusRect = false;
        navAppearanceButton.Size = new Size(208, 40);
        navAppearanceButton.TabIndex = 3;
        navAppearanceButton.Tag = "nav";
        navAppearanceButton.Click += SectionButton_Click;
        //
        // navPerformanceButton
        //
        navPerformanceButton.ButtonShape = ButtonShape.Rectangular;
        navPerformanceButton.ButtonStyle = BackStyle.Hover;
        navPerformanceButton.Caption = "Rendimiento";
        navPerformanceButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navPerformanceButton.Cursor = Cursors.Hand;
        navPerformanceButton.Location = new Point(12, 212);
        navPerformanceButton.Mode = ButtonMode.OptionButton;
        navPerformanceButton.Name = "navPerformanceButton";
        navPerformanceButton.Picture = (Image)resources.GetObject("navPerformanceButton.Picture");
        navPerformanceButton.PictureAlign = ImagePlacement.LeftEdge;
        navPerformanceButton.PictureSize = ImageSize.Size24x24;
        navPerformanceButton.ShowFocusRect = false;
        navPerformanceButton.Size = new Size(208, 40);
        navPerformanceButton.TabIndex = 4;
        navPerformanceButton.Tag = "nav";
        navPerformanceButton.Click += SectionButton_Click;
        //
        // navCompressionButton
        //
        navCompressionButton.ButtonShape = ButtonShape.Rectangular;
        navCompressionButton.ButtonStyle = BackStyle.Hover;
        navCompressionButton.Caption = "Compresión";
        navCompressionButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navCompressionButton.Cursor = Cursors.Hand;
        navCompressionButton.Location = new Point(12, 256);
        navCompressionButton.Mode = ButtonMode.OptionButton;
        navCompressionButton.Name = "navCompressionButton";
        navCompressionButton.Picture = (Image)resources.GetObject("navCompressionButton.Picture");
        navCompressionButton.PictureAlign = ImagePlacement.LeftEdge;
        navCompressionButton.PictureSize = ImageSize.Size24x24;
        navCompressionButton.ShowFocusRect = false;
        navCompressionButton.Size = new Size(208, 40);
        navCompressionButton.TabIndex = 5;
        navCompressionButton.Tag = "nav";
        navCompressionButton.Click += SectionButton_Click;
        //
        // navVerificationButton
        //
        navVerificationButton.ButtonShape = ButtonShape.Rectangular;
        navVerificationButton.ButtonStyle = BackStyle.Hover;
        navVerificationButton.Caption = "Verificación";
        navVerificationButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navVerificationButton.Cursor = Cursors.Hand;
        navVerificationButton.Location = new Point(12, 300);
        navVerificationButton.Mode = ButtonMode.OptionButton;
        navVerificationButton.Name = "navVerificationButton";
        navVerificationButton.Picture = (Image)resources.GetObject("navVerificationButton.Picture");
        navVerificationButton.PictureAlign = ImagePlacement.LeftEdge;
        navVerificationButton.PictureSize = ImageSize.Size24x24;
        navVerificationButton.ShowFocusRect = false;
        navVerificationButton.Size = new Size(208, 40);
        navVerificationButton.TabIndex = 6;
        navVerificationButton.Tag = "nav";
        navVerificationButton.Click += SectionButton_Click;
        //
        // navDeduplicationButton
        //
        navDeduplicationButton.ButtonShape = ButtonShape.Rectangular;
        navDeduplicationButton.ButtonStyle = BackStyle.Hover;
        navDeduplicationButton.Caption = "Deduplicación";
        navDeduplicationButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navDeduplicationButton.Cursor = Cursors.Hand;
        navDeduplicationButton.Location = new Point(12, 344);
        navDeduplicationButton.Mode = ButtonMode.OptionButton;
        navDeduplicationButton.Name = "navDeduplicationButton";
        navDeduplicationButton.Picture = (Image)resources.GetObject("navDeduplicationButton.Picture");
        navDeduplicationButton.PictureAlign = ImagePlacement.LeftEdge;
        navDeduplicationButton.PictureSize = ImageSize.Size24x24;
        navDeduplicationButton.ShowFocusRect = false;
        navDeduplicationButton.Size = new Size(208, 40);
        navDeduplicationButton.TabIndex = 7;
        navDeduplicationButton.Tag = "nav";
        navDeduplicationButton.Click += SectionButton_Click;
        //
        // navAdvancedButton
        //
        navAdvancedButton.ButtonShape = ButtonShape.Rectangular;
        navAdvancedButton.ButtonStyle = BackStyle.Hover;
        navAdvancedButton.Caption = "Avanzado";
        navAdvancedButton.CaptionAlign = ContentAlignment.MiddleLeft;
        navAdvancedButton.Cursor = Cursors.Hand;
        navAdvancedButton.Location = new Point(12, 388);
        navAdvancedButton.Mode = ButtonMode.OptionButton;
        navAdvancedButton.Name = "navAdvancedButton";
        navAdvancedButton.Picture = (Image)resources.GetObject("navAdvancedButton.Picture");
        navAdvancedButton.PictureAlign = ImagePlacement.LeftEdge;
        navAdvancedButton.PictureSize = ImageSize.Size24x24;
        navAdvancedButton.ShowFocusRect = false;
        navAdvancedButton.Size = new Size(208, 40);
        navAdvancedButton.TabIndex = 8;
        navAdvancedButton.Tag = "nav";
        navAdvancedButton.Click += SectionButton_Click;
        //
        // contentScroll
        //
        contentScroll.AutoScroll = true;
        contentScroll.AutoScrollMargin = new Size(0, 24);
        contentScroll.Controls.Add(generalCard);
        contentScroll.Controls.Add(appearanceCard);
        contentScroll.Controls.Add(performanceCard);
        contentScroll.Controls.Add(compressionCard);
        contentScroll.Controls.Add(verificationCard);
        contentScroll.Controls.Add(deduplicationCard);
        contentScroll.Controls.Add(advancedCard);
        contentScroll.Dock = DockStyle.Fill;
        contentScroll.Location = new Point(232, 0);
        contentScroll.Name = "contentScroll";
        contentScroll.Size = new Size(748, 652);
        contentScroll.TabIndex = 1;
        //
        // generalCard
        //
        generalCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        generalCard.Controls.Add(generalTitleLabel);
        generalCard.Controls.Add(executableLabel);
        generalCard.Controls.Add(executableField);
        generalCard.Controls.Add(keysLabel);
        generalCard.Controls.Add(keysField);
        generalCard.Controls.Add(keysBrowseButton);
        generalCard.Controls.Add(outputLabel);
        generalCard.Controls.Add(outputField);
        generalCard.Controls.Add(outputBrowseButton);
        generalCard.Location = new Point(24, 24);
        generalCard.Name = "generalCard";
        generalCard.Size = new Size(680, 262);
        generalCard.TabIndex = 0;
        generalCard.Tag = "tarjeta";
        //
        // generalTitleLabel
        //
        generalTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        generalTitleLabel.Location = new Point(20, 16);
        generalTitleLabel.Name = "generalTitleLabel";
        generalTitleLabel.Size = new Size(400, 26);
        generalTitleLabel.TabIndex = 0;
        generalTitleLabel.Text = "General";
        //
        // executableLabel
        //
        executableLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        executableLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        executableLabel.Location = new Point(20, 56);
        executableLabel.Name = "executableLabel";
        executableLabel.Size = new Size(640, 20);
        executableLabel.TabIndex = 1;
        executableLabel.Text = "Ejecutable NSZ";
        //
        // executableField
        //
        executableField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        executableField.Controls.Add(executableTextBox);
        executableField.Location = new Point(20, 78);
        executableField.Name = "executableField";
        executableField.Size = new Size(640, 32);
        executableField.TabIndex = 2;
        executableField.Tag = "campo";
        //
        // executableTextBox
        //
        executableTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        executableTextBox.BorderStyle = BorderStyle.None;
        executableTextBox.Location = new Point(8, 8);
        executableTextBox.Name = "executableTextBox";
        executableTextBox.PlaceholderText = "Tools\\nsz-cli\\nsz.exe";
        executableTextBox.Size = new Size(624, 16);
        executableTextBox.TabIndex = 0;
        //
        // keysLabel
        //
        keysLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        keysLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        keysLabel.Location = new Point(20, 122);
        keysLabel.Name = "keysLabel";
        keysLabel.Size = new Size(640, 20);
        keysLabel.TabIndex = 3;
        keysLabel.Text = "Carpeta de claves";
        //
        // keysField
        //
        keysField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        keysField.Controls.Add(keysTextBox);
        keysField.Location = new Point(20, 144);
        keysField.Name = "keysField";
        keysField.Size = new Size(584, 32);
        keysField.TabIndex = 4;
        keysField.Tag = "campo";
        //
        // keysTextBox
        //
        keysTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        keysTextBox.BorderStyle = BorderStyle.None;
        keysTextBox.Location = new Point(8, 8);
        keysTextBox.Name = "keysTextBox";
        keysTextBox.PlaceholderText = ".switch";
        keysTextBox.Size = new Size(568, 16);
        keysTextBox.TabIndex = 0;
        //
        // keysBrowseButton
        //
        keysBrowseButton.AccessibleName = "Examinar carpeta de claves";
        keysBrowseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        keysBrowseButton.ButtonShape = ButtonShape.Rectangular;
        keysBrowseButton.ButtonStyle = BackStyle.Flat;
        keysBrowseButton.Caption = "";
        keysBrowseButton.Cursor = Cursors.Hand;
        keysBrowseButton.Location = new Point(612, 144);
        keysBrowseButton.Name = "keysBrowseButton";
        keysBrowseButton.Picture = (Image)resources.GetObject("keysBrowseButton.Picture");
        keysBrowseButton.PictureAlign = ImagePlacement.TopCenter;
        keysBrowseButton.PictureSize = ImageSize.Size24x24;
        keysBrowseButton.ShowFocusRect = false;
        keysBrowseButton.Size = new Size(48, 32);
        keysBrowseButton.TabIndex = 5;
        keysBrowseButton.Click += BrowseKeysButton_Click;
        //
        // outputLabel
        //
        outputLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        outputLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        outputLabel.Location = new Point(20, 188);
        outputLabel.Name = "outputLabel";
        outputLabel.Size = new Size(640, 20);
        outputLabel.TabIndex = 6;
        outputLabel.Text = "Directorio de salida";
        //
        // outputField
        //
        outputField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        outputField.Controls.Add(outputTextBox);
        outputField.Location = new Point(20, 210);
        outputField.Name = "outputField";
        outputField.Size = new Size(584, 32);
        outputField.TabIndex = 7;
        outputField.Tag = "campo";
        //
        // outputTextBox
        //
        outputTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        outputTextBox.BorderStyle = BorderStyle.None;
        outputTextBox.Location = new Point(8, 8);
        outputTextBox.Name = "outputTextBox";
        outputTextBox.PlaceholderText = "Misma carpeta que el archivo de origen";
        outputTextBox.Size = new Size(568, 16);
        outputTextBox.TabIndex = 0;
        //
        // outputBrowseButton
        //
        outputBrowseButton.AccessibleName = "Examinar directorio de salida";
        outputBrowseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        outputBrowseButton.ButtonShape = ButtonShape.Rectangular;
        outputBrowseButton.ButtonStyle = BackStyle.Flat;
        outputBrowseButton.Caption = "";
        outputBrowseButton.Cursor = Cursors.Hand;
        outputBrowseButton.Location = new Point(612, 210);
        outputBrowseButton.Name = "outputBrowseButton";
        outputBrowseButton.Picture = (Image)resources.GetObject("outputBrowseButton.Picture");
        outputBrowseButton.PictureAlign = ImagePlacement.TopCenter;
        outputBrowseButton.PictureSize = ImageSize.Size24x24;
        outputBrowseButton.ShowFocusRect = false;
        outputBrowseButton.Size = new Size(48, 32);
        outputBrowseButton.TabIndex = 8;
        outputBrowseButton.Click += BrowseOutputButton_Click;
        //
        // appearanceCard
        //
        appearanceCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        appearanceCard.Controls.Add(appearanceTitleLabel);
        appearanceCard.Controls.Add(languageLabel);
        appearanceCard.Controls.Add(languageCombo);
        appearanceCard.Controls.Add(darkModeCheckBox);
        appearanceCard.Location = new Point(24, 302);
        appearanceCard.Name = "appearanceCard";
        appearanceCard.Size = new Size(680, 162);
        appearanceCard.TabIndex = 1;
        appearanceCard.Tag = "tarjeta";
        //
        // appearanceTitleLabel
        //
        appearanceTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        appearanceTitleLabel.Location = new Point(20, 16);
        appearanceTitleLabel.Name = "appearanceTitleLabel";
        appearanceTitleLabel.Size = new Size(400, 26);
        appearanceTitleLabel.TabIndex = 0;
        appearanceTitleLabel.Text = "Apariencia";
        //
        // languageLabel
        //
        languageLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        languageLabel.Location = new Point(20, 56);
        languageLabel.Name = "languageLabel";
        languageLabel.Size = new Size(260, 20);
        languageLabel.TabIndex = 1;
        languageLabel.Text = "Idioma";
        //
        // languageCombo
        //
        languageCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        languageCombo.FlatStyle = FlatStyle.Flat;
        languageCombo.Items.AddRange(new object[] { "Español", "English" });
        languageCombo.Location = new Point(20, 78);
        languageCombo.Name = "languageCombo";
        languageCombo.Size = new Size(260, 23);
        languageCombo.TabIndex = 2;
        //
        // darkModeCheckBox
        //
        darkModeCheckBox.Cursor = Cursors.Hand;
        darkModeCheckBox.FlatStyle = FlatStyle.Flat;
        darkModeCheckBox.Location = new Point(20, 118);
        darkModeCheckBox.Name = "darkModeCheckBox";
        darkModeCheckBox.Size = new Size(300, 24);
        darkModeCheckBox.TabIndex = 3;
        darkModeCheckBox.Text = "Modo oscuro";
        //
        // performanceCard
        //
        performanceCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        performanceCard.Controls.Add(performanceTitleLabel);
        performanceCard.Controls.Add(levelLabel);
        performanceCard.Controls.Add(levelNumeric);
        performanceCard.Controls.Add(blockSizeLabel);
        performanceCard.Controls.Add(blockSizeNumeric);
        performanceCard.Controls.Add(threadsLabel);
        performanceCard.Controls.Add(threadsNumeric);
        performanceCard.Controls.Add(multiLabel);
        performanceCard.Controls.Add(multiNumeric);
        performanceCard.Controls.Add(depthLabel);
        performanceCard.Controls.Add(depthNumeric);
        performanceCard.Location = new Point(24, 480);
        performanceCard.Name = "performanceCard";
        performanceCard.Size = new Size(680, 184);
        performanceCard.TabIndex = 2;
        performanceCard.Tag = "tarjeta";
        //
        // performanceTitleLabel
        //
        performanceTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        performanceTitleLabel.Location = new Point(20, 16);
        performanceTitleLabel.Name = "performanceTitleLabel";
        performanceTitleLabel.Size = new Size(400, 26);
        performanceTitleLabel.TabIndex = 0;
        performanceTitleLabel.Text = "Rendimiento";
        //
        // levelLabel
        //
        levelLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        levelLabel.Location = new Point(20, 56);
        levelLabel.Name = "levelLabel";
        levelLabel.Size = new Size(190, 20);
        levelLabel.TabIndex = 1;
        levelLabel.Text = "Nivel de compresión";
        //
        // levelNumeric
        //
        levelNumeric.BorderStyle = BorderStyle.FixedSingle;
        levelNumeric.Location = new Point(20, 78);
        levelNumeric.Maximum = new decimal(new int[] { 22, 0, 0, 0 });
        levelNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        levelNumeric.Name = "levelNumeric";
        levelNumeric.Size = new Size(190, 23);
        levelNumeric.TabIndex = 2;
        levelNumeric.Value = new decimal(new int[] { 18, 0, 0, 0 });
        //
        // blockSizeLabel
        //
        blockSizeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        blockSizeLabel.Location = new Point(230, 56);
        blockSizeLabel.Name = "blockSizeLabel";
        blockSizeLabel.Size = new Size(190, 20);
        blockSizeLabel.TabIndex = 3;
        blockSizeLabel.Text = "Tamaño de bloque (2^x)";
        //
        // blockSizeNumeric
        //
        blockSizeNumeric.BorderStyle = BorderStyle.FixedSingle;
        blockSizeNumeric.Location = new Point(230, 78);
        blockSizeNumeric.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
        blockSizeNumeric.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
        blockSizeNumeric.Name = "blockSizeNumeric";
        blockSizeNumeric.Size = new Size(190, 23);
        blockSizeNumeric.TabIndex = 4;
        blockSizeNumeric.Value = new decimal(new int[] { 20, 0, 0, 0 });
        //
        // threadsLabel
        //
        threadsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        threadsLabel.Location = new Point(440, 56);
        threadsLabel.Name = "threadsLabel";
        threadsLabel.Size = new Size(190, 20);
        threadsLabel.TabIndex = 5;
        threadsLabel.Text = "Hilos";
        //
        // threadsNumeric
        //
        threadsNumeric.BorderStyle = BorderStyle.FixedSingle;
        threadsNumeric.Location = new Point(440, 78);
        threadsNumeric.Maximum = new decimal(new int[] { 256, 0, 0, 0 });
        threadsNumeric.Name = "threadsNumeric";
        threadsNumeric.Size = new Size(190, 23);
        threadsNumeric.TabIndex = 6;
        //
        // multiLabel
        //
        multiLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        multiLabel.Location = new Point(20, 116);
        multiLabel.Name = "multiLabel";
        multiLabel.Size = new Size(190, 20);
        multiLabel.TabIndex = 7;
        multiLabel.Text = "Multitarea";
        //
        // multiNumeric
        //
        multiNumeric.BorderStyle = BorderStyle.FixedSingle;
        multiNumeric.Location = new Point(20, 138);
        multiNumeric.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
        multiNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        multiNumeric.Name = "multiNumeric";
        multiNumeric.Size = new Size(190, 23);
        multiNumeric.TabIndex = 8;
        multiNumeric.Value = new decimal(new int[] { 4, 0, 0, 0 });
        //
        // depthLabel
        //
        depthLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        depthLabel.Location = new Point(230, 116);
        depthLabel.Name = "depthLabel";
        depthLabel.Size = new Size(190, 20);
        depthLabel.TabIndex = 9;
        depthLabel.Text = "Profundidad de información";
        //
        // depthNumeric
        //
        depthNumeric.BorderStyle = BorderStyle.FixedSingle;
        depthNumeric.Location = new Point(230, 138);
        depthNumeric.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        depthNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        depthNumeric.Name = "depthNumeric";
        depthNumeric.Size = new Size(190, 23);
        depthNumeric.TabIndex = 10;
        depthNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // compressionCard
        //
        compressionCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        compressionCard.Controls.Add(compressionTitleLabel);
        compressionCard.Controls.Add(blockCheckBox);
        compressionCard.Controls.Add(solidCheckBox);
        compressionCard.Controls.Add(longCheckBox);
        compressionCard.Controls.Add(keepCheckBox);
        compressionCard.Controls.Add(fixPaddingCheckBox);
        compressionCard.Controls.Add(overwriteCheckBox);
        compressionCard.Controls.Add(removeSourceCheckBox);
        compressionCard.Location = new Point(24, 680);
        compressionCard.Name = "compressionCard";
        compressionCard.Size = new Size(680, 196);
        compressionCard.TabIndex = 3;
        compressionCard.Tag = "tarjeta";
        //
        // compressionTitleLabel
        //
        compressionTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        compressionTitleLabel.Location = new Point(20, 16);
        compressionTitleLabel.Name = "compressionTitleLabel";
        compressionTitleLabel.Size = new Size(400, 26);
        compressionTitleLabel.TabIndex = 0;
        compressionTitleLabel.Text = "Compresión";
        //
        // blockCheckBox
        //
        blockCheckBox.Cursor = Cursors.Hand;
        blockCheckBox.FlatStyle = FlatStyle.Flat;
        blockCheckBox.Location = new Point(20, 56);
        blockCheckBox.Name = "blockCheckBox";
        blockCheckBox.Size = new Size(300, 24);
        blockCheckBox.TabIndex = 1;
        blockCheckBox.Text = "Modo bloque";
        //
        // solidCheckBox
        //
        solidCheckBox.Cursor = Cursors.Hand;
        solidCheckBox.FlatStyle = FlatStyle.Flat;
        solidCheckBox.Location = new Point(340, 56);
        solidCheckBox.Name = "solidCheckBox";
        solidCheckBox.Size = new Size(300, 24);
        solidCheckBox.TabIndex = 2;
        solidCheckBox.Text = "Modo sólido";
        //
        // longCheckBox
        //
        longCheckBox.Cursor = Cursors.Hand;
        longCheckBox.FlatStyle = FlatStyle.Flat;
        longCheckBox.Location = new Point(20, 88);
        longCheckBox.Name = "longCheckBox";
        longCheckBox.Size = new Size(300, 24);
        longCheckBox.TabIndex = 3;
        longCheckBox.Text = "Distancia larga";
        //
        // keepCheckBox
        //
        keepCheckBox.Cursor = Cursors.Hand;
        keepCheckBox.FlatStyle = FlatStyle.Flat;
        keepCheckBox.Location = new Point(340, 88);
        keepCheckBox.Name = "keepCheckBox";
        keepCheckBox.Size = new Size(300, 24);
        keepCheckBox.TabIndex = 4;
        keepCheckBox.Text = "Mantener original";
        //
        // fixPaddingCheckBox
        //
        fixPaddingCheckBox.Cursor = Cursors.Hand;
        fixPaddingCheckBox.FlatStyle = FlatStyle.Flat;
        fixPaddingCheckBox.Location = new Point(20, 120);
        fixPaddingCheckBox.Name = "fixPaddingCheckBox";
        fixPaddingCheckBox.Size = new Size(300, 24);
        fixPaddingCheckBox.TabIndex = 5;
        fixPaddingCheckBox.Text = "Corregir padding";
        //
        // overwriteCheckBox
        //
        overwriteCheckBox.Cursor = Cursors.Hand;
        overwriteCheckBox.FlatStyle = FlatStyle.Flat;
        overwriteCheckBox.Location = new Point(340, 120);
        overwriteCheckBox.Name = "overwriteCheckBox";
        overwriteCheckBox.Size = new Size(300, 24);
        overwriteCheckBox.TabIndex = 6;
        overwriteCheckBox.Text = "Sobrescribir";
        //
        // removeSourceCheckBox
        //
        removeSourceCheckBox.Cursor = Cursors.Hand;
        removeSourceCheckBox.FlatStyle = FlatStyle.Flat;
        removeSourceCheckBox.Location = new Point(20, 152);
        removeSourceCheckBox.Name = "removeSourceCheckBox";
        removeSourceCheckBox.Size = new Size(300, 24);
        removeSourceCheckBox.TabIndex = 7;
        removeSourceCheckBox.Text = "Eliminar origen";
        //
        // verificationCard
        //
        verificationCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        verificationCard.Controls.Add(verificationTitleLabel);
        verificationCard.Controls.Add(verifyLabel);
        verificationCard.Controls.Add(verifyCombo);
        verificationCard.Location = new Point(24, 892);
        verificationCard.Name = "verificationCard";
        verificationCard.Size = new Size(680, 124);
        verificationCard.TabIndex = 4;
        verificationCard.Tag = "tarjeta";
        //
        // verificationTitleLabel
        //
        verificationTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        verificationTitleLabel.Location = new Point(20, 16);
        verificationTitleLabel.Name = "verificationTitleLabel";
        verificationTitleLabel.Size = new Size(400, 26);
        verificationTitleLabel.TabIndex = 0;
        verificationTitleLabel.Text = "Verificación";
        //
        // verifyLabel
        //
        verifyLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        verifyLabel.Location = new Point(20, 56);
        verifyLabel.Name = "verifyLabel";
        verifyLabel.Size = new Size(260, 20);
        verifyLabel.TabIndex = 1;
        verifyLabel.Text = "Tipo de verificación";
        //
        // verifyCombo
        //
        verifyCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        verifyCombo.FlatStyle = FlatStyle.Flat;
        verifyCombo.Items.AddRange(new object[] { "Ninguna", "Rápida", "Completa" });
        verifyCombo.Location = new Point(20, 78);
        verifyCombo.Name = "verifyCombo";
        verifyCombo.Size = new Size(260, 23);
        verifyCombo.TabIndex = 2;
        //
        // deduplicationCard
        //
        deduplicationCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        deduplicationCard.Controls.Add(deduplicationTitleLabel);
        deduplicationCard.Controls.Add(undupeDryRunCheckBox);
        deduplicationCard.Controls.Add(undupeRenameCheckBox);
        deduplicationCard.Controls.Add(undupeHardlinkCheckBox);
        deduplicationCard.Controls.Add(undupeOldVersionsCheckBox);
        deduplicationCard.Controls.Add(priorityLabel);
        deduplicationCard.Controls.Add(priorityField);
        deduplicationCard.Controls.Add(whitelistLabel);
        deduplicationCard.Controls.Add(whitelistField);
        deduplicationCard.Controls.Add(blacklistLabel);
        deduplicationCard.Controls.Add(blacklistField);
        deduplicationCard.Location = new Point(24, 1032);
        deduplicationCard.Name = "deduplicationCard";
        deduplicationCard.Size = new Size(680, 334);
        deduplicationCard.TabIndex = 5;
        deduplicationCard.Tag = "tarjeta";
        //
        // deduplicationTitleLabel
        //
        deduplicationTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        deduplicationTitleLabel.Location = new Point(20, 16);
        deduplicationTitleLabel.Name = "deduplicationTitleLabel";
        deduplicationTitleLabel.Size = new Size(400, 26);
        deduplicationTitleLabel.TabIndex = 0;
        deduplicationTitleLabel.Text = "Deduplicación";
        //
        // undupeDryRunCheckBox
        //
        undupeDryRunCheckBox.Cursor = Cursors.Hand;
        undupeDryRunCheckBox.FlatStyle = FlatStyle.Flat;
        undupeDryRunCheckBox.Location = new Point(20, 56);
        undupeDryRunCheckBox.Name = "undupeDryRunCheckBox";
        undupeDryRunCheckBox.Size = new Size(300, 24);
        undupeDryRunCheckBox.TabIndex = 1;
        undupeDryRunCheckBox.Text = "Simulación";
        //
        // undupeRenameCheckBox
        //
        undupeRenameCheckBox.Cursor = Cursors.Hand;
        undupeRenameCheckBox.FlatStyle = FlatStyle.Flat;
        undupeRenameCheckBox.Location = new Point(340, 56);
        undupeRenameCheckBox.Name = "undupeRenameCheckBox";
        undupeRenameCheckBox.Size = new Size(300, 24);
        undupeRenameCheckBox.TabIndex = 2;
        undupeRenameCheckBox.Text = "Renombrar";
        //
        // undupeHardlinkCheckBox
        //
        undupeHardlinkCheckBox.Cursor = Cursors.Hand;
        undupeHardlinkCheckBox.FlatStyle = FlatStyle.Flat;
        undupeHardlinkCheckBox.Location = new Point(20, 88);
        undupeHardlinkCheckBox.Name = "undupeHardlinkCheckBox";
        undupeHardlinkCheckBox.Size = new Size(300, 24);
        undupeHardlinkCheckBox.TabIndex = 3;
        undupeHardlinkCheckBox.Text = "Enlaces duros";
        //
        // undupeOldVersionsCheckBox
        //
        undupeOldVersionsCheckBox.Cursor = Cursors.Hand;
        undupeOldVersionsCheckBox.FlatStyle = FlatStyle.Flat;
        undupeOldVersionsCheckBox.Location = new Point(340, 88);
        undupeOldVersionsCheckBox.Name = "undupeOldVersionsCheckBox";
        undupeOldVersionsCheckBox.Size = new Size(300, 24);
        undupeOldVersionsCheckBox.TabIndex = 4;
        undupeOldVersionsCheckBox.Text = "Versiones antiguas";
        //
        // priorityLabel
        //
        priorityLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        priorityLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        priorityLabel.Location = new Point(20, 128);
        priorityLabel.Name = "priorityLabel";
        priorityLabel.Size = new Size(640, 20);
        priorityLabel.TabIndex = 5;
        priorityLabel.Text = "Regex de prioridad";
        //
        // priorityField
        //
        priorityField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        priorityField.Controls.Add(priorityTextBox);
        priorityField.Location = new Point(20, 150);
        priorityField.Name = "priorityField";
        priorityField.Size = new Size(640, 32);
        priorityField.TabIndex = 6;
        priorityField.Tag = "campo";
        //
        // priorityTextBox
        //
        priorityTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        priorityTextBox.BorderStyle = BorderStyle.None;
        priorityTextBox.Location = new Point(8, 8);
        priorityTextBox.Name = "priorityTextBox";
        priorityTextBox.Size = new Size(624, 16);
        priorityTextBox.TabIndex = 0;
        //
        // whitelistLabel
        //
        whitelistLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        whitelistLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        whitelistLabel.Location = new Point(20, 194);
        whitelistLabel.Name = "whitelistLabel";
        whitelistLabel.Size = new Size(640, 20);
        whitelistLabel.TabIndex = 7;
        whitelistLabel.Text = "Regex de lista permitida";
        //
        // whitelistField
        //
        whitelistField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        whitelistField.Controls.Add(whitelistTextBox);
        whitelistField.Location = new Point(20, 216);
        whitelistField.Name = "whitelistField";
        whitelistField.Size = new Size(640, 32);
        whitelistField.TabIndex = 8;
        whitelistField.Tag = "campo";
        //
        // whitelistTextBox
        //
        whitelistTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        whitelistTextBox.BorderStyle = BorderStyle.None;
        whitelistTextBox.Location = new Point(8, 8);
        whitelistTextBox.Name = "whitelistTextBox";
        whitelistTextBox.Size = new Size(624, 16);
        whitelistTextBox.TabIndex = 0;
        //
        // blacklistLabel
        //
        blacklistLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        blacklistLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        blacklistLabel.Location = new Point(20, 260);
        blacklistLabel.Name = "blacklistLabel";
        blacklistLabel.Size = new Size(640, 20);
        blacklistLabel.TabIndex = 9;
        blacklistLabel.Text = "Regex de lista bloqueada";
        //
        // blacklistField
        //
        blacklistField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        blacklistField.Controls.Add(blacklistTextBox);
        blacklistField.Location = new Point(20, 282);
        blacklistField.Name = "blacklistField";
        blacklistField.Size = new Size(640, 32);
        blacklistField.TabIndex = 10;
        blacklistField.Tag = "campo";
        //
        // blacklistTextBox
        //
        blacklistTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        blacklistTextBox.BorderStyle = BorderStyle.None;
        blacklistTextBox.Location = new Point(8, 8);
        blacklistTextBox.Name = "blacklistTextBox";
        blacklistTextBox.Size = new Size(624, 16);
        blacklistTextBox.TabIndex = 0;
        //
        // advancedCard
        //
        advancedCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        advancedCard.Controls.Add(advancedTitleLabel);
        advancedCard.Controls.Add(extractRegexLabel);
        advancedCard.Controls.Add(extractRegexField);
        advancedCard.Controls.Add(parseCnmtCheckBox);
        advancedCard.Controls.Add(removeOldVersionCheckBox);
        advancedCard.Controls.Add(machineReadableCheckBox);
        advancedCard.Controls.Add(minimalOutputCheckBox);
        advancedCard.Location = new Point(24, 1382);
        advancedCard.Name = "advancedCard";
        advancedCard.Size = new Size(680, 200);
        advancedCard.TabIndex = 6;
        advancedCard.Tag = "tarjeta";
        //
        // advancedTitleLabel
        //
        advancedTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        advancedTitleLabel.Location = new Point(20, 16);
        advancedTitleLabel.Name = "advancedTitleLabel";
        advancedTitleLabel.Size = new Size(400, 26);
        advancedTitleLabel.TabIndex = 0;
        advancedTitleLabel.Text = "Avanzado";
        //
        // extractRegexLabel
        //
        extractRegexLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        extractRegexLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        extractRegexLabel.Location = new Point(20, 56);
        extractRegexLabel.Name = "extractRegexLabel";
        extractRegexLabel.Size = new Size(640, 20);
        extractRegexLabel.TabIndex = 1;
        extractRegexLabel.Text = "Regex de extracción";
        //
        // extractRegexField
        //
        extractRegexField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        extractRegexField.Controls.Add(extractRegexTextBox);
        extractRegexField.Location = new Point(20, 78);
        extractRegexField.Name = "extractRegexField";
        extractRegexField.Size = new Size(640, 32);
        extractRegexField.TabIndex = 2;
        extractRegexField.Tag = "campo";
        //
        // extractRegexTextBox
        //
        extractRegexTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        extractRegexTextBox.BorderStyle = BorderStyle.None;
        extractRegexTextBox.Location = new Point(8, 8);
        extractRegexTextBox.Name = "extractRegexTextBox";
        extractRegexTextBox.Size = new Size(624, 16);
        extractRegexTextBox.TabIndex = 0;
        //
        // parseCnmtCheckBox
        //
        parseCnmtCheckBox.Cursor = Cursors.Hand;
        parseCnmtCheckBox.FlatStyle = FlatStyle.Flat;
        parseCnmtCheckBox.Location = new Point(20, 124);
        parseCnmtCheckBox.Name = "parseCnmtCheckBox";
        parseCnmtCheckBox.Size = new Size(300, 24);
        parseCnmtCheckBox.TabIndex = 3;
        parseCnmtCheckBox.Text = "Analizar CNMT";
        //
        // removeOldVersionCheckBox
        //
        removeOldVersionCheckBox.Cursor = Cursors.Hand;
        removeOldVersionCheckBox.FlatStyle = FlatStyle.Flat;
        removeOldVersionCheckBox.Location = new Point(340, 124);
        removeOldVersionCheckBox.Name = "removeOldVersionCheckBox";
        removeOldVersionCheckBox.Size = new Size(300, 24);
        removeOldVersionCheckBox.TabIndex = 4;
        removeOldVersionCheckBox.Text = "Eliminar versión antigua";
        //
        // machineReadableCheckBox
        //
        machineReadableCheckBox.Cursor = Cursors.Hand;
        machineReadableCheckBox.FlatStyle = FlatStyle.Flat;
        machineReadableCheckBox.Location = new Point(20, 156);
        machineReadableCheckBox.Name = "machineReadableCheckBox";
        machineReadableCheckBox.Size = new Size(300, 24);
        machineReadableCheckBox.TabIndex = 5;
        machineReadableCheckBox.Text = "Salida para máquina";
        //
        // minimalOutputCheckBox
        //
        minimalOutputCheckBox.Cursor = Cursors.Hand;
        minimalOutputCheckBox.FlatStyle = FlatStyle.Flat;
        minimalOutputCheckBox.Location = new Point(340, 156);
        minimalOutputCheckBox.Name = "minimalOutputCheckBox";
        minimalOutputCheckBox.Size = new Size(300, 24);
        minimalOutputCheckBox.TabIndex = 6;
        minimalOutputCheckBox.Text = "Salida mínima";
        //
        // footerPanel
        //
        footerPanel.Controls.Add(footerLine);
        footerPanel.Controls.Add(cancelButton);
        footerPanel.Controls.Add(saveButton);
        footerPanel.Dock = DockStyle.Bottom;
        footerPanel.Location = new Point(0, 652);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(980, 68);
        footerPanel.TabIndex = 2;
        footerPanel.Tag = "pie";
        //
        // footerLine
        //
        footerLine.Dock = DockStyle.Top;
        footerLine.Location = new Point(0, 0);
        footerLine.Name = "footerLine";
        footerLine.Size = new Size(980, 1);
        footerLine.TabIndex = 0;
        footerLine.Tag = "linea";
        //
        // cancelButton
        //
        cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cancelButton.ButtonShape = ButtonShape.Rectangular;
        cancelButton.ButtonStyle = BackStyle.Flat;
        cancelButton.Caption = "Cancelar";
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(660, 14);
        cancelButton.Name = "cancelButton";
        cancelButton.Picture = (Image)resources.GetObject("cancelButton.Picture");
        cancelButton.PictureAlign = ImagePlacement.LeftOfCaption;
        cancelButton.PictureSize = ImageSize.Size24x24;
        cancelButton.ShowFocusRect = false;
        cancelButton.Size = new Size(124, 40);
        cancelButton.TabIndex = 1;
        //
        // saveButton
        //
        saveButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        saveButton.ButtonShape = ButtonShape.Rectangular;
        saveButton.ButtonStyle = BackStyle.Flat;
        saveButton.Caption = "Guardar cambios";
        saveButton.Cursor = Cursors.Hand;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        saveButton.Location = new Point(796, 14);
        saveButton.Name = "saveButton";
        saveButton.Picture = (Image)resources.GetObject("saveButton.Picture");
        saveButton.PictureAlign = ImagePlacement.LeftOfCaption;
        saveButton.PictureSize = ImageSize.Size24x24;
        saveButton.ShowFocusRect = false;
        saveButton.Size = new Size(160, 40);
        saveButton.TabIndex = 2;
        saveButton.Tag = "primario";
        saveButton.Click += SaveButton_Click;
        //
        // SettingsForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(980, 720);
        Controls.Add(contentScroll);
        Controls.Add(settingsNavPanel);
        Controls.Add(footerPanel);
        Font = new Font("Segoe UI", 9F);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimizeBox = false;
        MinimumSize = new Size(880, 560);
        Name = "SettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Configuración";
        settingsNavPanel.ResumeLayout(false);
        contentScroll.ResumeLayout(false);
        generalCard.ResumeLayout(false);
        executableField.ResumeLayout(false);
        executableField.PerformLayout();
        keysField.ResumeLayout(false);
        keysField.PerformLayout();
        outputField.ResumeLayout(false);
        outputField.PerformLayout();
        appearanceCard.ResumeLayout(false);
        performanceCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)levelNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)blockSizeNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)threadsNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)multiNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)depthNumeric).EndInit();
        compressionCard.ResumeLayout(false);
        verificationCard.ResumeLayout(false);
        deduplicationCard.ResumeLayout(false);
        priorityField.ResumeLayout(false);
        priorityField.PerformLayout();
        whitelistField.ResumeLayout(false);
        whitelistField.PerformLayout();
        blacklistField.ResumeLayout(false);
        blacklistField.PerformLayout();
        advancedCard.ResumeLayout(false);
        extractRegexField.ResumeLayout(false);
        extractRegexField.PerformLayout();
        footerPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
