# Memoria de continuidad

## Objetivo

Construir `E:\pruebas\NszDesktop`, una aplicación WinForms .NET 10 que replique el flujo de NSZ sin depender de `E:\pruebas\nsz-reference` ni ejecutar archivos Python.

## Estado actual

- ✅ Interfaz WinForms con menú Archivo/Herramientas, configuración separada, drag & drop, cola y operaciones NSZ.
- ✅ Operaciones y argumentos: compress, decompress, verify, info, extract, titlekeys, create y undupe.
- ✅ Configuración junto al ejecutable y selector Español/English.
- ✅ Diseño de configuración mantenido en `SettingsForm.Designer.cs`, con `.resx` asociado y constructor compatible con Visual Studio.
- ✅ Estándar visual inspirado en AOUpdate: tarjetas, tooltips, iconos lineales y paletas claro/oscuro mediante `ThemeManager`.
- ✅ Contrato automatizado Designer/Code-behind en `Tests/Validate-Designer.ps1`.
- ✅ Motor autónomo generado en `Tools\nsz-cli\nsz.exe` con PyInstaller onedir; no hay `.py` en el directorio distribuido.
- ⚠️ El binario portable oficial anterior fallaba cargando `python311.dll`; se conserva solo la solución reconstruida onedir.
- ⚠️ Falta probar compresión/descompresión real con un dump válido y claves del usuario.

## Verificación

```powershell
dotnet clean .\NszDesktop.sln --configuration Release
dotnet build .\NszDesktop.sln --configuration Release
.\bin\Release\net10.0-windows\Tools\nsz-cli\nsz.exe --help
```

Resultado verificado: compilación con 0 errores/advertencias y el motor devuelve `0` mostrando la ayuda completa.

## Próximos pasos

1. Ejecutar una prueba real de `--info` o `--verify` con un archivo válido y `.switch\prod.keys`.
2. Probar compresión NSP/XCI y descompresión NSZ/XCZ desde la UI.
3. Revisar la salida de progreso del motor reconstruido y ajustar el parser si fuese necesario.
4. Publicar Release con la carpeta `Tools\nsz-cli` completa.

## Gotchas

- El ejecutable que usa la aplicación se resuelve en `Configuration/ConfigurationService.cs` como `Tools\nsz-cli\nsz.exe`.
- `NszDesktop.csproj` copia recursivamente `Tools\nsz-cli\**\*` al output y publish.
- Las claves no se incluyen; deben estar en la carpeta `.switch` junto al ejecutable o configurarse desde Herramientas > Configuración.
