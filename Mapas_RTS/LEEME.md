# Mapas RTS (blocking)

11 mapas de 2048 × 2048 m, 2 a 5 jugadores. No están probados jugando.

## Carpetas

- `datos/01` … `datos/11`: un mapa por carpeta. `datos/indice.json` los lista.
- `datos/edificios.json`: interiores (ambientes, puertas y escaleras por piso, grilla de 1 m).
- `generador/`: scripts de Python que arman los mapas (numpy, Pillow, reportlab, pymupdf).
- `Mapas_RTS.pdf`: láminas. Esta copia no incluye las comparaciones con Google Maps (el repositorio es público).

## Coordenadas

Grilla de 512 × 512 celdas de 4 m. Origen arriba a la izquierda (noroeste), `x` al este, `y` al sur.
En Unity: `X = x * 4`, `Z = (512 - y) * 4`.

## Capas (PNG de 512 × 512)

| Archivo | Contenido |
|---|---|
| `alturas.png` | gris; altura del terreno en metros = `valor / 4 - 10` |
| `terreno.png` | 0 tierra, 1 agua, 2 puente, 3 vado |
| `superficie.png` | 0 pasto, 1 barro, 2 nieve, 3-5 campos, 6 plaza, 7 arena, 8 piso urbano, 9 riel, 10 pista, 11 marca de pista |
| `caminos.png` | R calle urbana, G camino para vehículos, B senda |
| `extras.png` | R cerco (no bloquea el paso), G celda ocupada por una construcción, B avenida |

Los PNG están en Git LFS: después de clonar, `git lfs pull`.

## mapa.json

`puestos` (con perfil, pros y contras), `puestos_por_jugadores` (índices de `puestos` para 2 a 5),
`lugares`, `expansiones` (x, y, puesto, tipo), `puntos_control`, `muelles`, `barcos`, `rutas`, `tren`
(`via` celda por celda y `estaciones`), `entrables` (`cod` apunta a `edificios.json`) y `objetos`
(todo lo construido: tipo, celda, tamaño en celdas, base y alto en metros, color).

## Regenerar

Desde `generador/v5`: `python exportar.py ../../datos`. El PDF (`python generar_v5.py`) necesita
además las capturas en `generador/v4/referencias`, que no se suben; `generador/v4/capturar_gm.js` las rehace.
