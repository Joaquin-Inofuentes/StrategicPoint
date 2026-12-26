# SH-OP-03 · Quemado y carbonización (N° 3, titular)

> "Superficies que se ennegrecen con un frente de brasa."

Shader Graph **URP Lit opaco**: `Shaders/SH-OP-03_Carbonizacion.shadergraph`. Una superficie se ennegrece desde el
punto donde empezó el fuego, con un frente irregular incandescente; lo quemado queda como carbón agrietado con brasas
que laten y se apagan cuando el calor baja.

## Cómo funciona el grafo (por grupos)

| Grupo | Qué hace | Por qué |
|---|---|---|
| 1 · Frente | `d = Distance(posición objeto, Origen Quemado)`; `frente = Quemado x Radio Maximo`; `quemado = 1 - Smoothstep(frente - Ancho Frente, frente, d + FBM x Irregularidad)` | El fuego avanza como un círculo desde el origen; `SGS_RuidoFBM` lo vuelve irregular. Con Quemado 0 el frente es 0: nada cambia. |
| 2 · Borde incandescente | `SGS_BordeIncandescente(frente - d, Ancho Frente x 0,6)` → banda x Calor x 0,7 → `SGS_RampaCalor` (intensidad 2,2) x `SGS_Parpadeo` → Emission | Una banda de brasa naranja justo detrás del frente, con titileo. El 0,7 frena la rampa antes del blanco: sin bloom el HDR se recorta (LECCIONES L2). Con Calor 0 la emisión es 0. |
| 3 · Carbón y brasas | Lerp base → tostado (halo apenas delante del frente, sólo si Quemado > 0) → carbón (lo quemado). `SGS_GrietasVoronoi` (ancho 0,005) en lo quemado: grietas negras; brillan en manchas: `Color Brasa x grieta x Smoothstep(0,4; 0,65; FBM) x Calor x (0,6 + 0,4 x Sine(d x 9 - Tiempo x 3))` | Carbón agrietado con brasas sueltas (no todo el panel brilla igual); la brasa "respira" en ondas que salen del origen y se apaga con el calor. |
| 4 · Superficie | Suavidad de 0,35 a 0,04 en lo quemado; Normal From Height de `quemado x 0,2 - grietas x 0,5` | Carbón áspero con grietas hundidas. |

Nodos fuera de cursada (con nota en su grupo): Distance (1), Sine (3); Voronoi/Absolute y el Sine de `SGS_Parpadeo`
van dentro de sus subgraphs (con sus notas).

### Propiedades

| Nombre visible | Referencia | Tipo | Valor | Categoría |
|---|---|---|---|---|
| Color Base | `_ColorBase` | Color | madera (0,56; 0,40; 0,25) | Superficie |
| Color Tostado | `_ColorTostado` | Color | (0,33; 0,19; 0,09) | Superficie |
| Color Carbon | `_ColorCarbon` | Color | (0,035; 0,03; 0,028) | Superficie |
| Color Brasa | `_ColorBrasa` | Color HDR | (1; 0,3; 0,05), en rango a propósito (L2) | Superficie |
| Radio Maximo | `_RadioMaximo` | Float | 3 (panel 4,5 m; cajón 1,3 en unidades de objeto) | Superficie |
| Ancho Frente | `_AnchoFrente` | Range 0,01..1 | 0,25 | Superficie |
| Irregularidad | `_Irregularidad` | Range 0..1 | 0,4 | Superficie |
| Densidad Grietas | `_DensidadGrietas` | Range 1..30 | 14 (cajón 7: sus UV por cara son más chicas) | Superficie |
| Quemado (D) | `_Quemado` | Range 0..1 | 0 | Dinámico (código) |
| Calor (D) | `_Calor` | Range 0..1 | 0 | Dinámico (código) |
| Origen Quemado (D) | `_OrigenQuemado` | Vector4 (xyz espacio objeto) | 0 | Dinámico (código) |

## MVC

- **Modelo** (compartido): `CombustionModel` (quemado, calor, contagio).
- **Controller** `ShOp03_CarbonizacionController`: `IgnitionStarted` guarda el origen por entidad (el del primer
  encendido) y publica el primer `BurnVisualCue`; `BurnProgressChanged` → `BurnVisualCue(quemado, calor, origen)`;
  `BurnedOut` → cue con quemado 1. Sin encendido conocido no publica; no repite cambios menores a 0,01 salvo los
  extremos (calor 1, calor 0, quemado 1).
- **Vista** `ShOp03_CarbonizacionView` (`ITargetedView`): objetivos con `EntityLink` y renderers. Con el primer cue
  pasa el origen de mundo a espacio objeto de cada renderer (`_OrigenQuemado`, así sirve con objetos escalados o
  rotados); lleva `_Quemado` y `_Calor` al valor del cue en `SmoothSeconds` (0,15 s) con `MaterialDriver`. `ResetCue`
  limpia todo.
- **Config** `ShOp03_CarbonizacionViewConfig`: `SmoothSeconds` 0,15.

## Escenario y estación (10 s, tarima)

Panel de madera de 3 x 2,2 m (`M_Muro_Panel` con `Materials/SH-OP-03_Panel.mat`) a la izquierda y un cajón
(`M_Cajon` x 1,5 con `Materials/SH-OP-03_Cajon.mat`) a la derecha. Entidades "Panel" y "Cajon".

| t (s) | Comando | Qué se ve |
|---|---|---|
| 0,5 | `FlammableRegistered` x 2 | madera sana |
| 1,0 | `IgniteRequested` en la esquina inferior izquierda del panel | nace el frente de brasa |
| 1–7,5 | (el modelo) | el frente cruza el panel en ~6,5 s; ~4,5 s el fuego contagia al cajón (por cercanía) |
| 7,5 | (el modelo: `BurnedOut`) | panel todo carbón; las brasas de las grietas se apagan en 2 s |
| 10 | reinicio | madera sana |

E o clic: prende el cajón por su frente.

## Cómo verlo

`Scenes/VFX_Showcase.unity`, tecla 1 y una flecha a la derecha dos veces (SH-OP-03). Captura del catálogo a 5,5 s:
panel quemado en un 70 % aprox. con el frente incandescente cruzando la parte superior derecha, y el cajón recién
prendido.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | No (no se declara) |
| Dinámico por código | `_Quemado`, `_Calor`, `_OrigenQuemado` (MaterialPropertyBlock desde la vista) |
| Método de cursada | Shader Graph URP Lit |
| Trigonometría | Sine en el grupo 3 (pulso de las brasas) |
| Operaciones vectoriales | Distance en el grupo 1 |
| Subgraphs | `SGS_RuidoFBM`, `SGS_BordeIncandescente`, `SGS_RampaCalor`, `SGS_Parpadeo`, `SGS_GrietasVoronoi` |
| Sticky notes | una por grupo (80+ caracteres) |
| Propiedades prolijas | sección 11.3 |
| Assets propios | mallas de la forja, sin texturas |

Tests: `Tests/EditMode/Effects/ShOp03_CarbonizacionTests.cs` (controller y escenario con el CombustionModel real; el
grafo en Unity) y `Tests/PlayMode/Effects/ShOp03_CarbonizacionPlayTests.cs` (6 casos + `View_ConvertsOriginToObjectSpace`
+ quemado 1 con calor 0 sin píxeles emisivos).
