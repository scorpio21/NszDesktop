# NSZ Desktop

<p align="center">
  <img src="docs/screenshot.png" alt="Ventana principal de NSZ Desktop en modo oscuro" width="640">
</p>

Frontend Windows Forms para NSZ. El proyecto incluye `Tools\\nsz-cli\\nsz.exe` como motor autónomo compilado desde NSZ; no necesita Python para funcionar.

## Requisitos

- Visual Studio 2026 o .NET SDK 10 para Windows.
- Un archivo `prod.keys`/`keys.txt` obtenido legalmente cuando NSZ lo requiera.

## Uso

1. Abre `NszDesktop.csproj`.
2. Indica el ejecutable `nsz` si no está en `PATH`.
3. Selecciona archivos `.nsp`, `.nsz`, `.xci` o `.xcz`.
4. Elige comprimir o descomprimir, ajusta las opciones y pulsa `Ejecutar`.
5. La configuración se guarda en `settings.json`, junto al ejecutable de la aplicación.
6. Coloca las claves en `.switch\prod.keys` junto al ejecutable; la aplicación pasa esa carpeta a NSZ mediante `--keys`.

La cola procesa los archivos seleccionados de forma secuencial. `Cancelar` termina el proceso NSZ activo y conserva la interfaz operativa. Las operaciones disponibles son compresión, descompresión, verify, info, title keys, extract, create/repack y undupe, con sus opciones avanzadas del CLI.

## Verificación

```powershell
dotnet restore .\NszDesktop.csproj
dotnet build .\NszDesktop.csproj --configuration Release
```

El proyecto usa interfaces para configuración, logging, ejecución de procesos y operaciones. El formulario solo coordina eventos y actualiza controles; la construcción de argumentos y la ejecución viven en `Services`.

## Diseño y mantenimiento

La interfaz sigue el patrón visual de AOUpdate: tarjetas editables desde el diseñador, botones con iconos lineales, tooltips descriptivos, paletas claro/oscuro y estados de foco/hover. La composición de cada formulario está en su correspondiente `.Designer.cs`; el código `.cs` contiene la lógica funcional.

Validación del contrato de diseñador:

```powershell
powershell -ExecutionPolicy Bypass -File .\Tests\Validate-Designer.ps1
```

Consulta [docs/MANUAL.md](docs/MANUAL.md) para editar formularios y ejecutar operaciones.
