# Manual de NSZ Desktop

## Configuración

Abre `Herramientas > Configuración`. El formulario está construido íntegramente en `SettingsForm.Designer.cs` y puede editarse desde el diseñador de Visual Studio.

- `Ejecutable NSZ`: ruta de `nsz.exe` o `nsz-cli.exe`.
- `Carpeta de claves`: carpeta `.switch` que contiene las claves obtenidas legalmente.
- `Directorio de salida`: carpeta opcional para los resultados.
- `Idioma`: Español o English.
- `Modo oscuro`: cambia entre la paleta oscura y la paleta clara.

La configuración se guarda en `settings.json`, junto al ejecutable de la aplicación.

## Operaciones

Arrastra archivos o carpetas a la zona central, selecciona una operación en la navegación lateral y pulsa `Ejecutar operación`. La cola admite NSP, NSPZ, NSZ, XCI, XCZ y NCZ.

El registro inferior muestra la salida del proceso. `Cancelar operación` detiene el proceso activo mediante cancelación segura.

## Diseñador de Visual Studio

Los formularios mantienen la separación habitual:

- `Forms/MainForm.cs`: eventos y coordinación.
- `Forms/MainForm.Designer.cs`: controles, disposición y propiedades visuales.
- `Forms/MainForm.resx`: recursos del formulario.
- `Forms/SettingsForm.cs`: lógica y persistencia.
- `Forms/SettingsForm.Designer.cs`: controles y distribución de configuración.
- `Forms/SettingsForm.resx`: recursos del formulario.

Para validar esta separación:

```powershell
powershell -ExecutionPolicy Bypass -File .\Tests\Validate-Designer.ps1
```
