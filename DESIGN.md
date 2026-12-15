# NSZ Desktop — sistema visual

## Dirección

Herramienta de escritorio con el lenguaje de AOUpdate: fondo neutro oscuro, tarjetas redondeadas de 8 px, navegación lateral persistente y un único botón primario azul por pantalla.

## Tokens (modo oscuro / claro)

| Token | Oscuro | Claro | Uso |
|---|---|---|---|
| `fondo` | 30,30,30 | 247,248,250 | Formulario |
| `lateral` | 37,37,40 | 238,241,245 | Navegación lateral |
| `tarjeta` | 40,40,43 | 255,255,255 | Tarjetas, pie |
| `entrada` | 30,30,30 | 250,251,252 | Campos, listas, registro |
| `borde` | 85,91,102 | 205,212,222 | Marcos de campo, separadores |
| `texto` | WhiteSmoke | 31,31,31 | Texto principal |
| `ayuda` | 180,188,200 | 77,85,95 | Texto secundario |
| `primario` | 15,108,189 | 15,108,189 | Acción principal, foco |
| `secundario` | 52,52,56 | 236,240,245 | Botones secundarios |
| `seleccion` | 28,52,82 | 222,236,252 | Navegación activa |

Estados (píldora): listo/completado verde, en ejecución/cancelada ámbar, error rojo.

## Componentes

- Botones: `LaVolpeButton` (`lib\LaVolpe.Buttons.Net.dll`), `ButtonShape.Rectangular`; navegación `Hover` + `OptionButton`, resto `Flat`. Iconos PNG 24×24 en el `.resx`.
- Roles por `Tag` (los aplica `Theme/ThemeManager.cs`): `lateral`, `tarjeta`, `pie`, `zona`, `campo`, `pill`, `linea`, `ayuda`, `marca`, `primario`, `peligro`, `nav`.
- Tipografía: Segoe UI 9 (base), 11–12 negrita (títulos de tarjeta), 16–20 negrita (cabeceras); registro en Consolas 9.

## Layout

- Lateral 232 px. Márgenes de 24 px, separación entre tarjetas 16 px, relleno interno de tarjeta 20 px.
- Todo con posiciones fijas + `Anchor`/`Dock` en el Designer; nada se crea por código.
