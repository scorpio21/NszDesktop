# Memoria: rediseño de NszDesktop (WinForms .NET 10)

Fecha: 2026-12-15 · Estado: **aplicado en `E:\pruebas\NszDesktop`, compila con 0 errores / 0 advertencias**, `Tests\Validate-Designer.ps1` PASS, capturas revisadas en modo oscuro y claro.

## Objetivo
Mejorar el diseño de MainForm y SettingsForm. Todo el diseño en el Designer (`.Designer.cs` + `.resx`), nada construido por código. Estilo y botones como AOUpdate (`K:\AOUpdate\AOUpdate\Forms\TemaConfiguracion.cs`).

## Decisiones
- El zip `NszDesktop-diseno.zip` de la sesión anterior **nunca se aplicó**; el rediseño se rehízo directamente en el proyecto.
- Eliminados los controles propios (IconActionButton, RoundedCard, NszToggleSwitch, NszProgressBar, NszIconKind, UiMetrics): no se dibujaban en el diseñador de VS.
- Botones: **LaVolpeButton** de `lib\LaVolpe.Buttons.Net.dll` (fuente: `K:\Proyectos\LaVolpe-Buttons-Updated`, repo scorpio21/LaVolpe-Buttons-Updated_Net). Al ser una DLL compilada sí se dibuja en el diseñador. Referenciada en el csproj con HintPath.
  - Navegación: `Mode = OptionButton`, `ButtonStyle = Hover`, `Tag = "nav"`; activo = `Value = true`.
  - Secundarios: `ButtonStyle = Flat`, sin Tag. Primario: `Tag = "primario"`. `ButtonShape = Rectangular` siempre (RoundFlat dibuja elipses).
  - Iconos en `Picture` (PNG 24×24 embebidos en el `.resx`), `PictureAlign = LeftEdge` (lista) o `LeftOfCaption` (centrado).
- Resto: solo controles estándar (Panel, Label, CheckBox Flat, ComboBox, NumericUpDown, ListBox, RichTextBox, ProgressBar, SplitContainer, PictureBox). Posiciones fijas + `Anchor`/`Dock`, como AOUpdate.
- `Theme/ThemeManager.cs` aplica en ejecución color según `Tag`: `lateral`, `tarjeta` (redondeada 8 px), `pie`, `zona` (borde discontinuo; `SetHighlight`), `campo` (marco de TextBox sin borde, azul con foco), `pill` (`SetPill`), `linea`; etiquetas `ayuda`/`marca`; botones `primario`/`peligro`/`nav`.
  Además: barra de título oscura (DWM), barras de desplazamiento y ComboBox oscuros (`DarkMode_Explorer` / `DarkMode_CFD`).
- Paleta oscura AOUpdate: fondo 30,30,30 · lateral 37,37,40 · tarjeta 40,40,43 · primario 15,108,189 · borde 85,91,102 · secundario 52,52,56. Modo claro y alto contraste incluidos.
- Icono de la aplicación `Resources\app.ico` (ApplicationIcon y `$this.Icon` de ambos formularios).
- Títulos de tarjeta en mayúscula inicial (UiText: "Cola de archivos", "Ejecución", "Registro de actividad").

## Trampas de LaVolpeButton (resueltas)
- Pinta siempre un anillo 3D blanco/gris de 1 px en el borde (Flat/Hover) **después** del evento `Paint` (llama a `base.OnPaint` antes de dibujar). Solución: la región redondeada se recorta 1 px hacia dentro (`Round(button, inset: 1)`); los secundarios llevan relleno en vez de borde.
- Al poner `Value = false` en un OptionButton se desmarca el grupo: primero se ponen a `false` los demás y al final `true` el activo (`SelectOperation`, `MarkActive`).
- Implementa `IButtonControl`: `AcceptButton`/`CancelButton` del formulario funcionan.
- El texto se cambia con `Caption`.

## Estructura
- MainForm: menuStrip · sidebarPanel (232 px, Dock Left) · contentPanel (Fill): cabecera (operationLabel, subtitleLabel, statusPill) · dropPanel (clic = añadir archivos) · workSplit [queueCard + runCard | logCard].
- SettingsForm: settingsNavPanel (232 px) · contentScroll (AutoScroll, 7 tarjetas apiladas) · footerPanel (Cancelar / Guardar). La navegación sigue el desplazamiento (`Scroll` + `MouseWheel`).
- Las listas de regex de deduplicación (prioridad/permitida/bloqueada) se movieron de Avanzado a Deduplicación.

## Herramientas de la sesión (scratchpad, no en el proyecto)
Generador de iconos/ICO y arnés de capturas (`PrintWindow`) en el scratchpad de la sesión 2026-12-15; se pueden regenerar si hace falta.

## Pendiente
1. Abrir ambos formularios en el diseñador de VS y confirmar que LaVolpeButton y los iconos se ven.
2. Probar escalado 125 %/150 % y alto contraste.
3. Flechas del NumericUpDown siguen claras en modo oscuro (las pinta WinForms con el estilo visual); ProgressBar usa el verde del sistema.
4. Ajustar lo visual según capturas del usuario.
