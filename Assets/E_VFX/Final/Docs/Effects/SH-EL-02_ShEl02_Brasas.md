# SH-EL-02 · Brasas y escombros calientes (N° 10)

> "Escombros incandescentes cuya emisión se apaga con el tiempo."

Shader Graph **URP Lit opaco con soporte de VFX Graph**: `Shaders/SH-EL-02_Brasas.shadergraph`. Escombros que quedan al
rojo después de una explosión o un incendio: el brillo titila, se retira hacia las grietas al enfriarse y se apaga.

## Para PS-02 (y cualquier VFX que use este grafo)

- Ruta: `Assets/E_VFX/Final/Shaders/SH-EL-02_Brasas.shadergraph` (constante `ShEl02_BrasasGraphs.GraphPath`;
  builder `ShEl02_BrasasGraphs`, `EffectCode` "SH-EL-02", constructor sin parámetros).
- `SupportVfxGraph(true)`: sirve como shader de una salida de malla (Output Mesh) de VFX Graph.
- Propiedades que se pueden fijar desde el VFX (`o.Set(referencia, propiedad expuesta)`):

| Nombre visible | Referencia | Tipo | Por defecto | Qué hace |
|---|---|---|---|---|
| Color Base | `_ColorBase` | Color | (0,56; 0,55; 0,52) hormigón | color propio del trozo (frío) |
| Calor | `_Calor` | Range 0..1 | 0 | 0 = apagado (sin emisión); 1 = al rojo; en PS-02 lo baja la vista o la edad de la partícula |
| Intensidad Emision | `_IntensidadEmision` | Range 0..20 | 6 | brillo HDR de la rampa de calor |
| Densidad Grietas | `_DensidadGrietas` | Range 1..30 | 10 | celdas de Voronoi por unidad de UV |
| Velocidad Parpadeo | `_VelocidadParpadeo` | Range 0..10 | 3 | ritmo del titileo y del pulso |

- Las grietas usan la UV de la malla y el ruido suma la posición de mundo: los trozos de una misma ráfaga brillan
  distinto aunque tengan la misma malla.
- Con `_Calor` 0 la emisión es exactamente 0 (multiplica todo el grupo 2).

## Cómo funciona el grafo (por grupos)

| Grupo | Qué hace | Por qué |
|---|---|---|
| 1 · Distribución del calor | `máscara = Saturate(SGS_GrietasVoronoi x 1,5 + SGS_RuidoFBM(UV + SGS_UVMundoXZ) - (1 - Calor))` | Con Calor 1 brilla casi todo; al enfriar se resta más y sólo sobreviven las grietas (suman 1,5). |
| 2 · Color | `SGS_RampaCalor(Calor x máscara x 0,7, Intensidad Emision)` x `SGS_Parpadeo` (semilla = celda) x `(0,85 + 0,15 x Sine(Tiempo x Velocidad Parpadeo x 0,6 + celda x 6,28))` → Emission | Rojo → naranja; el 0,7 frena la rampa antes del tramo blanco porque el showcase no tiene bloom y el blanco HDR se recorta (LECCIONES L2). Cada celda titila a su ritmo y "respira" con el seno. |
| 3 · Superficie | Albedo = Color Base x grietas oscuras x hollín x (1 - 0,85 x lo que brilla); Normal From Height (ruido y grietas); suavidad 0,12; metálico 0 | Hormigón chamuscado y mate; donde brilla domina la emisión y el rojo no se lava con el gris. |

Nodos fuera de cursada (con nota): Sine (grupo 2); Voronoi y Absolute van dentro de `SGS_GrietasVoronoi`; el Sine de
`SGS_Parpadeo` dentro de su subgraph. Sin operaciones vectoriales (no hay Distance/Dot/Normalize/Length).

## MVC

- **Modelo** (compartido): `DestructibleModel` (etapas, causa del daño) y `CombustionModel` (`BurnedOut`).
- **Controller** `ShEl02_BrasasController`: `DestructibleStageChanged` con causa Explosion → `HeatGlowCue(calor 1)`,
  con causa Fire → `HeatGlowCue(0,8)`; `BurnedOut` → `HeatGlowCue(1)`; bala, golpe y caída no dejan brasas. El enfriado
  sale de los ajustes (`CoolSeconds` 6).
- **Vista** `ShEl02_BrasasView` (`ITargetedView`): objetivos con `EntityLink` y renderers (la pila entera es un objetivo
  con sus 13 trozos hijos). Con el cue toma el calor inicial (el mayor entre el que tenía y el del cue) y lo baja como
  `inicial x (1 - t / CoolSeconds) ^ CoolCurvePower` (`ShEl02_BrasasCooling`), escribiendo `_Calor` sólo si cambió al
  menos `MinStepToWrite`. Al enfriarse quita su bloque de propiedades (el material ya vale Calor 0) y deja de escribir.
- **Config** `ShEl02_BrasasViewConfig`: `CoolCurvePower` 1,6; `MinStepToWrite` 0,005.

## Escenario y estación (8 s, tarima)

Pila de 12 escombros (`M_Escombro_Concreto_A..C` x 2,2) con una viga (la losa C estirada) en diagonal, toda la pila
escalada x 1,2 (~2,7 x 1,3 m, para que ocupe área real en la captura), todo con `Materials/SH-EL-02_Brasas.mat`. Una
sola entidad: "Escombros" (la raíz de la pila; los 13 trozos son hijos).

| t (s) | Comando | Qué se ve |
|---|---|---|
| 0,5 | `DestructibleRegistered` + `DamageRequested` (explosión, 60) | la pila pasa de etapa: queda al rojo |
| 0,5–6,5 | (la vista) | el brillo se retira a las grietas y se apaga |
| 8 | reinicio | hormigón gris |

## Cómo verlo

`Scenes/VFX_Showcase.unity`, fila 2, columna 1 (SH-EL-02). Captura del catálogo a 1,0 s: la pila al rojo vivo (calor
~0,87), naranja en casi toda la superficie con las grietas más brillantes.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | No (no se declara) |
| Dinámico por código | `_Calor` (MaterialPropertyBlock desde la vista) |
| Método de cursada | Shader Graph URP Lit |
| Trigonometría | Sine en el grupo 2 (pulso por celda) |
| Operaciones vectoriales | No (no se declara) |
| Subgraphs | `SGS_GrietasVoronoi`, `SGS_RuidoFBM`, `SGS_UVMundoXZ`, `SGS_RampaCalor`, `SGS_Parpadeo` |
| Sticky notes | una por grupo (80+ caracteres) |
| Propiedades prolijas | sección 11.3 |
| Assets propios | mallas de la forja, sin texturas |

Tests: `Tests/EditMode/Effects/ShEl02_BrasasTests.cs` (controller, curva de enfriado, escenario con los modelos
reales; `Graph_SupportsVfx` y los checks del grafo en Unity) y `Tests/PlayMode/Effects/ShEl02_BrasasPlayTests.cs`
(6 casos + `View_StopsWritingWhenCold` + aceptación (a), (b) y (c) de la ficha).
