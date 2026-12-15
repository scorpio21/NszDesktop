# Changelog

## 2026-12-15 · Rediseño estilo AOUpdate

- MainForm y SettingsForm rehechos en el Designer solo con controles estándar + `LaVolpeButton` (`lib\LaVolpe.Buttons.Net.dll`), visibles en el diseñador de Visual Studio.
- Eliminados los controles propios (`IconActionButton`, `RoundedCard`, `NszToggleSwitch`, `NszProgressBar`).
- Iconos PNG embebidos en los `.resx` e icono de aplicación nuevo (`Resources\app.ico`).
- `ThemeManager` por roles (`Tag`) con la paleta de AOUpdate: tarjetas redondeadas, campos enmarcados, zona de soltar, barra de título y barras de desplazamiento oscuras.
- Zona de soltar clicable; títulos en mayúscula inicial; regex de deduplicación agrupadas en su tarjeta.

## Rediseño de interfaz

- MainForm: layout con TableLayoutPanel/SplitContainer (sin posiciones absolutas), barra lateral con estado seleccionado, tarjeta de ejecución con botón principal, progreso y estado, píldora de estado y registro redimensionable.
- SettingsForm: InitializeComponent plano (editable en el diseñador), navegación por secciones, tarjetas con TableLayoutPanel y pie fijo con Guardar/Cerrar.
- Corregido: `progressBar` se declaraba pero nunca se creaba (NullReference al ejecutar).
- Controles: `IconActionButton` (Kind, Selected, iconos nuevos), escalado DPI en todos los controles dibujados, `ThemeManager` por roles (`Tag`) con modo claro funcional.
- `ApplicationHighDpiMode = PerMonitorV2`.

## 2026-12-12

- Adaptada la interfaz visual al estándar de AOUpdate: tarjetas, espaciado, estados y botones con iconos lineales.
- Movida la composición visual de `SettingsForm` a `SettingsForm.Designer.cs`.
- Añadido constructor sin parámetros para permitir abrir el formulario desde el diseñador de Visual Studio.
- Añadidos `ThemeManager` y paletas claro/oscuro sin dependencias externas.
- Añadido selector persistente de modo oscuro en configuración.
- Corregido el pintado de interruptores para eliminar texto nativo superpuesto.
- Añadidos tooltips y contrato automatizado de Designer.
- Configurados `.Designer.cs` y `.resx` como elementos dependientes de sus formularios.
- Compilación Release verificada con 0 errores y 0 advertencias.
