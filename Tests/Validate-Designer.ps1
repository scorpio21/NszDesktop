$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$forms = @('MainForm', 'SettingsForm')
foreach ($form in $forms) {
    $code = Get-Content (Join-Path $root "Forms\$form.cs") -Raw
    $designer = Get-Content (Join-Path $root "Forms\$form.Designer.cs") -Raw
    if (-not (Test-Path (Join-Path $root "Forms\$form.resx"))) { throw "$form.resx no existe" }
    if ($designer -notmatch 'private void InitializeComponent\(\)') { throw "$form no tiene InitializeComponent en Designer" }
    if ($designer -notmatch 'Controls\.Add') { throw "$form Designer no añade controles" }
    $methods = [regex]::Matches($designer, '(?m)^\s+(?:protected override|private)\s+(?:static\s+)?void\s+(\w+)\(') | ForEach-Object { $_.Groups[1].Value }
    $extra = $methods | Where-Object { $_ -notin @('Dispose', 'InitializeComponent') }
    if ($extra) { throw "$form.Designer.cs contiene métodos auxiliares ($($extra -join ', ')): el diseño debe estar solo en InitializeComponent" }
    if ($code -match 'new\s+(Panel|Label|Button|TextBox|ComboBox|CheckBox|ListBox|NumericUpDown|ToolTip|LaVolpeButton|PictureBox|ProgressBar|RichTextBox|TableLayoutPanel|FlowLayoutPanel|SplitContainer)\s*\(') { throw "$form.cs crea controles en tiempo de ejecución" }
}
$project = Get-Content (Join-Path $root 'NszDesktop.csproj') -Raw
foreach ($form in $forms) {
    if ($project -notmatch [regex]::Escape("Forms\$form.Designer.cs")) { throw "$form Designer no está anidado en el proyecto" }
}
Write-Output 'Designer contract: PASS'
