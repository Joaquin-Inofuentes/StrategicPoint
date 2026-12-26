# SH-EL-01 · Outline de enemigos y armas (N° 9, titular de "shader a elección")

**Qué es.** Siluetas de color por categoría, al estilo Left 4 Dead 2, que se leen **a través de las paredes**: un halo
de grosor constante en pantalla, un relleno leve tipo "rayos X" sobre lo que está tapado, un velo muy suave sobre lo
que se ve, un pulso sutil y un fundido por distancia. Seis categorías con color y prioridad:

| Índice | Categoría | Color | Bit de Rendering Layer |
|---|---|---|---|
| 1 | Aliado | verde `#4CFF6A` | 8 |
| 2 | Ítem | azul `#3D7BFF` | 9 |
| 3 | Arma | cian `#35C8FF` | 10 |
| 4 | Objetivo | dorado `#FFC83D` | 11 |
| 5 | Enemigo | rojo `#FF3B30` | 12 |
| 6 | Enemigo especial | naranja `#FF8A1F` | 13 |

El índice es también la prioridad: donde dos siluetas se pisan gana la mayor.

## Cómo funciona

La feature de render (`Rendering/Outline/SilhouetteOutlineFeature`, ya integrada) encola cuatro pasadas por cámara y
usa cuatro materiales de nombre fijo, uno por grafo:

| Pasada | Grafo / material | Qué hace |
|---|---|---|
| P1 Marca | `SH-EL-01_Outline_Marca` (Unlit opaco) | dibuja los objetivos sin color, sólo para escribir el bit 0x08 del stencil donde se ven |
| P2 Relleno | `SH-EL-01_Outline_Relleno` (Unlit transparente, **ZTest Greater**, ZWrite apagado) | pinta lo tapado, una sola vez por píxel (stencil 0x08 = 0 y 0x04 = 0) y de la categoría 6 a la 1 |
| P3 Máscara | `SH-EL-01_Outline_Mascara` (Unlit, ZTest Always) | silueta completa en una RT: R = fundido, B = índice / 8, A = cobertura; mezcla Max |
| P4 Halo | `SH-EL-01_Outline_Halo` (Fullscreen, mezcla alfa) | dilata la máscara y pinta el anillo de color + el velo interior |

### Grafos por grupos

**Marca.** `1 · Marca de lo visible`: un color cualquiera (la feature apaga la escritura de color).

**Relleno.** `1 · Color de categoría` (`_VFX_OutlineColor`, lo fija la feature antes de cada categoría) ·
`2 · Fundido por distancia` (`1 - Smoothstep(35, 60, Distance(Camera, Position World))`) · `3 · Trama sutil`
(`Sine(pantallaY x Frecuencia Trama + Time x Velocidad Trama)` llevado a 0..1 y mezclado con 1 por Intensidad Trama) ·
`4 · Alfa` (`_VFX_OutlineFill.x x fundido x trama`).

**Máscara.** `1 · Fundido` (igual que el relleno) a R · `2 · Índice de categoría` (`_VFX_OutlineIndex / 8`) a B.

**Halo.** `1 · Dilatación`: radio en UV = `_VFX_OutlineTexel.y x _VFX_OutlinePulse`; `SGS_Dilatar8` mide en texeles, así
que su Radio = UV / alto de texel de la máscara (Texture Size); dos llamadas (r y r/2) = 16 lecturas + el centro;
Maximum junta ambas. `2 · Anillo`: `saturate(dilatado.A - centro.A)` (cobertura: 1 sólo afuera de la silueta),
suavizado con Smoothstep(0, borde/radio) (`_VFX_OutlineTexel.w`) y multiplicado por el fundido dilatado (R).
`3 · Color por índice`: `índice = Floor(B / A x 8 + 0,5)` (dividir por la cobertura corrige el filtrado bilineal del
borde) y `color = Σ _VFX_OutlineColork x (1 - saturate(|índice - k|))`. `4 · Pulso`: alfa del anillo x
`_VFX_OutlinePulse`. `5 · Velo interior`: `centro.R x _VFX_OutlineFill.y`. `6 · Salida`: rgb = color, alfa =
`saturate(max(anillo x pulso, velo))`.

Nota de diseño: el contrato escribe el anillo como `saturate(dilatado.R - centro.R)`. Con un solo objeto es lo mismo;
acá la forma del anillo sale de la cobertura (A) y R sólo lo atenúa, así dos siluetas a distinta distancia no dibujan
un borde falso entre ellas y el borde suave no deforma el fundido.

## Vistas

- **`OutlineTargetView`** (por objeto, `ITargetedView`): sus objetivos son objetos de la estación con `EntityLink` y
  renderers. Al enlazar guarda la máscara de Rendering Layers de cada renderer (sin bits de categoría); encender =
  `original | LayerMaskOf(categoría)`, apagar = original. Se anota en el registro del ámbito. Un complejo le agrega
  objetivos por prefab (`Prefabs/Views/ShEl01_OutlineView.prefab`) con `StationBuilder.AddTargets`.
- **`ShEl01_OutlineView`** (el "rig", una por ámbito): escucha `OutlineStateCue`, guarda el estado por entidad y en
  cada cuadro junta los objetivos habilitados de todas las `OutlineTargetView`, aplica el **presupuesto**
  (`OutlineBudget`: prioridad, después distancia a la cámara principal; 24 como máximo dentro de 60 m), enciende o
  apaga los bits y reporta al `OutlineCameraSettings` de **cada cámara del ámbito** con `ReportNow` (cuadro de
  render; nunca `IClock.Frame`). Sin objetivos no reporta: la feature no encola nada. El pulso
  (`1 + 0,15 sen(2π 0,8 t)`) lo evalúa con el reloj del ámbito. El realce (hover) multiplica el grosor del cuadro por
  1,5 (la feature tiene un grosor por cámara). En la estación también anima el panel deslizante (utilería de la demo).

## Controller

`ShEl01_OutlineController`: `OutlineStateChanged` (OutlineModel) → `OutlineStateCue`, sin repetir un estado igual
(realce con cambio menor a 0,01). Deshabilitado = realce 0.

## Escenario y estación (8 s, tarima)

Seis objetos de la forja (maniquíes, cajón, barril y un fusil armado con piezas): aliado y cajón delante; enemigo, arma
sobre un soporte y barril detrás de una **pared de listones** (oclusión parcial); enemigo especial detrás de un **muro
macizo** (totalmente tapado). 0,3 s registra los seis; 1,3 a 2,0 un **panel se desliza** y tapa al enemigo; 4,0 realce
sobre el arma; 5,5 muere el enemigo (VitalsModel → `EntityDied` → el OutlineModel lo deshabilita) y su contorno se
apaga; 6,5 se apaga el realce; 8 reinicio. Modelos: Outline y Vitals.

**Cómo verlo:** fila SH-EL (tecla 3), primera estación. A los 3 s (captura) se ven los seis contornos: verde y azul
delante con un velo leve, cian/dorado/rojo cortados por los listones con el relleno de rayos X entre listón y listón,
el rojo entero detrás del panel y el naranja entero dibujado sobre el muro.

## Parámetros (`ShEl01_OutlineViewConfig` → `OutlineStyleConfig`)

Grosor 3 px a 1080p, borde 1 px, relleno 0,28, velo 0,06, pulso 0,8 Hz y 0,15, fundido 35–60 m, presupuesto 24 y
60 m, máscara hasta 1080, realce x 1,5, paleta de la tabla. En el material del relleno: Frecuencia Trama 140,
Velocidad Trama 2, Intensidad Trama 0,3.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada | 3 Shader Graph Unlit + 1 Fullscreen Shader Graph + Renderer Feature (evolución del outline por RT + Fullscreen de cursada) |
| Dinámico por código | todos los globals `_VFX_Outline*` (los fija la feature con lo que reporta la vista: objetivos, pulso, grosor) y los bits de Rendering Layer que mueve `OutlineTargetView` |
| Trigonometría | `Sine` en la trama del relleno |
| Vectores | `Distance` (cámara-fragmento) en relleno y máscara |
| Subgraphs | `SGS_Dilatar8` (dos veces) en el halo |
| Sticky notes | una por grupo, con lo no visto en cursada (Sine, Camera, Distance, Maximum, Absolute) |
| Vértices | no (el outline no desplaza vértices) |
| Criterios OUT | OUT-5 (paleta), OUT-7 (24 de 40), OUT-8 (0 pasadas sin objetivos) y OUT-9 (pulso apagado) tienen test puro; OUT-2, OUT-4 (sin relleno sobre lo visible), cambio de imagen y reinicio, test de PlayMode con captura |
