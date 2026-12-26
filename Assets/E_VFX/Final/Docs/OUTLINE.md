# Outline estilo Left 4 Dead 2 (SH-EL-01) — cómo funciona

Contrato entre la feature de render (`Rendering/Outline/`, WP-17), los cuatro Shader Graph del outline y las vistas
(`OutlineRigView`, `OutlineTargetView`). Diseño completo: plan, sección 9.

## 1. Piezas

| Pieza | Dónde | Qué hace |
|---|---|---|
| `SilhouetteOutlineFeature` | `Rendering/Outline/` | `ScriptableRendererFeature` de URP 14 (API sin RenderGraph). Encola 4 pasadas por cámara |
| `OutlineCameraSettings` | `Rendering/Outline/` | componente de la cámara: objetivos activos del cuadro + estilo (`OutlineFrameData`) |
| `OutlineFrameData` | `Rendering/Outline/` | grosor, borde, rellenos, pulso, fundido, alto de máscara y paleta de 6 colores |
| `OutlineShaderIds` | `Rendering/Outline/` | ids y nombres de los globals `_VFX_Outline*` |
| 4 materiales | `Materials/SH-EL-01_Outline_{Marca,Relleno,Mascara,Halo}.mat` | uno por pasada, de los grafos de `Shaders/` |
| Renderer | `Data/Rendering/VFXFinal_Renderer.asset` (índice 2 de URP-HighFidelity) | 3.ª feature, después de Decal y PP-02 |

## 2. Las cuatro pasadas

Todas en el evento `passEvent` de la feature (por defecto `BeforeRenderingPostProcessing` = 550, encolado después de la niebla PP-02 y antes de PP-01/PP-03 por el orden de las features; decisión del INT, plan 10.1), en este orden. P1, P2 y P3
usan `DrawRenderers` con `overrideMaterial` (pasada 0), etiquetas `UniversalForward`, `UniversalForwardOnly`,
`SRPDefaultUnlit`, y `FilteringSettings(RenderQueueRange.all, -1, máscara de Rendering Layers)`.

| Pasada | Destino | Estado (`RenderStateBlock`) | Resultado |
|---|---|---|---|
| P1 Marca | color + profundidad de la cámara | ZTest LEqual, ZWrite off, Cull Back, offset -1/-1, ColorWriteMask 0; stencil Always, Replace, ref 0x08, escritura 0x08. Las 6 categorías juntas | bit 0x08 = 1 donde el objetivo se ve |
| P2 Relleno | color + profundidad de la cámara | ZTest Greater, ZWrite off; stencil Equal, ref 0, lectura 0x0C, Invert, escritura 0x04. Una vez por categoría, de 6 a 1, con `_VFX_OutlineColor` fijado antes | relleno semitransparente sólo donde el objetivo está tapado, una sola vez por píxel |
| P3 Máscara | RT `_VFX_OutlineMask` (RGBA8, sin profundidad, sin MSAA, alto ≤ `MaskMaxHeight`, limpia a 0) | ZTest Always, ZWrite off, mezcla Max (One One Max en color y alfa). Una vez por categoría, de 1 a 6, con `_VFX_OutlineIndex` fijado antes | silueta completa (visible + oculta) de cada objetivo |
| P4 Halo | color de la cámara | dibujo de pantalla completa (`CoreUtils.DrawFullScreen`, pasada 0 del Fullscreen SG); la mezcla la define el grafo | anillo de grosor constante en pantalla + velo interior |

### Por qué el stencil 0x08 / 0x04

- Un ZTest Greater solo también pinta las caras lejanas del propio objeto detrás de sus caras cercanas (un brazo
  delante del torso) y tiñe el objeto visible. P1 marca con 0x08 todo píxel donde el objetivo se VE; P2 exige 0x08 = 0,
  así que no pinta sobre lo visible (OUT-4).
- Varias capas ocultas superpuestas mezclarían el relleno dos veces. P2 exige también 0x04 = 0 y al pintar lo invierte
  a 1: cada píxel recibe relleno una sola vez. Como P2 va de la categoría 6 a la 1, en la superposición gana la de mayor
  prioridad.
- Ambos bits están dentro de `StencilUsage.UserMask` (0x0F) de URP 14 y quedan **reservados** para el outline en el
  renderer 2. Nada más en ese renderer debe escribir esos bits. El stencil se limpia con la profundidad al inicio del
  cuadro; los bits quedan escritos después de P2 (nada posterior los lee).
- P1 y P2 usan el buffer de profundidad real de la cámara (correcto por muestra con MSAA 4): la decisión visible u
  oculto es por píxel, no por objeto (OUT-3). P3 y P4 no usan profundidad: el halo es continuo aunque el objeto esté
  tapado a medias.

### Por qué máscara + halo

Dilatar una máscara en espacio de pantalla da el mismo grosor a 5 m y a 40 m sin depender de las normales (OUT-1). El
radio se da en píxeles a 1080p y la feature lo convierte a UV de cada cámara: `v = px / 1080`, `u = v * alto / ancho`.
Con render scale 1,777 o en un monitor de 960 x 540 el grosor relativo al alto de pantalla es el mismo.

### Costo cero en reposo (OUT-8)

`AddRenderPasses` no encola nada si: la cámara es de escena, preview o reflexión; la cámara no tiene
`OutlineCameraSettings` habilitado; `ActiveTargetsFor(Time.frameCount) == 0`; o falta alguno de los 4 materiales.
`EnqueuedPassCount` dice cuántas pasadas encoló la última llamada (0 o 4). La RT de máscara se pide con
`RenderingUtils.ReAllocateIfNeeded` (una por cámara, hasta 8 en caché) y se libera en `Dispose`.

### Destinos explícitos

Cada pasada enlaza su destino con `CoreUtils.SetRenderTarget` dentro de `Execute` (color + profundidad de la cámara,
o la máscara en P3). Motivo: `FullScreenPassRendererFeature` de URP 14 enlaza sólo color por fuera del estado que
recuerda el renderer; si el outline se mueve al evento 550 detrás de PP-02, sin esto P1/P2 dibujarían sin
profundidad. P3 vuelve a enlazar la cámara al terminar.

## 3. Globals que fija la feature (por cámara, con `CommandBuffer.SetGlobal*`)

En los grafos se declaran como propiedades **no expuestas** (Exposed apagado) con exactamente esta referencia.

| Global | Tipo SG | Lo fija | Semántica |
|---|---|---|---|
| `_VFX_OutlineTexel` | Vector4 | P1 | xy = radio del halo en UV (x horizontal, y vertical), SIN pulso; zw = borde suave en UV |
| `_VFX_OutlineFade` | Vector4 | P1 | x = metros donde empieza el fundido (35), y = metros donde termina (60) |
| `_VFX_OutlineFill` | Vector4 | P1 | x = alfa del relleno de lo oculto (0,28), y = alfa del velo de lo visible (0,06) |
| `_VFX_OutlinePulse` | Float | P1 | multiplicador ya evaluado `1 + 0,15 sin(2π 0,8 t)` (1 = sin pulso) |
| `_VFX_OutlineColor1` … `_VFX_OutlineColor6` | Color | P1 | paleta por categoría (sRGB; `SetGlobalColor` la pasa a lineal) |
| `_VFX_OutlineColor` | Color | P2, antes de cada categoría | color de la categoría que se está dibujando |
| `_VFX_OutlineIndex` | Float | P3, antes de cada categoría | índice de la categoría, 1 a 6 (entero en un float) |
| `_VFX_OutlineMask` | Texture2D | P4 | máscara de P3 |

## 4. Qué lee cada Shader Graph (contrato para quien escribe los grafos)

### `SH-EL-01_Outline_Marca` (Unlit, opaco)
Trivial: cualquier color (la feature apaga la escritura de color). No lee globals. Sin stencil en el grafo (lo pone
la feature). Sin vértices desplazados: si el objetivo deforma vértices en su propio shader, la marca no lo sigue.

### `SH-EL-01_Outline_Relleno` (Unlit transparente, mezcla alfa, **ZTest Greater**, ZWrite apagado)
- Color = `_VFX_OutlineColor.rgb`.
- Fundido = `1 - Smoothstep(_VFX_OutlineFade.x, _VFX_OutlineFade.y, Distance(Cámara, Posición de mundo))`.
- Trama sutil "rayos X" = `Sine(PantallaY * frecuencia + Time)` remapeada cerca de 1 (opcional, leve).
- Alfa = `_VFX_OutlineFill.x * fundido * trama`.
- El ZTest del grafo se ignora en la práctica (la feature fija Greater por `RenderStateBlock`), pero se deja en
  Greater para que el material se vea igual fuera de la feature.

### `SH-EL-01_Outline_Mascara` (Unlit, ZTest Always, opaco)
Salida exacta (la mezcla Max la pone la feature):
- **R** = fundido por distancia (misma fórmula que el relleno; 1 hasta 35 m, 0 a 60 m).
- **G** = 0 (reservado).
- **B** = `_VFX_OutlineIndex / 8` (1/8 … 6/8). Con Max gana el índice mayor = la prioridad.
- **A** = 1 (cobertura).

### `SH-EL-01_Outline_Halo` (Fullscreen, mezcla alfa: SrcAlpha OneMinusSrcAlpha, sin profundidad)
1. **UV** = posición de pantalla 0..1 (la máscara está alineada con el color de la cámara).
2. **Centro** = `_VFX_OutlineMask(UV)`.
3. **Dilatación** (`SGS_Dilatar8`): radio `r = _VFX_OutlineTexel.xy * _VFX_OutlinePulse`; 8 direcciones
   (±1,0) (0,±1) (±0,7071,±0,7071) con radio `r` y con radio `0,5 r` = 16 lecturas + centro = 17. `dilatado` = máximo
   de cada canal sobre las 16.
4. **Anillo** = `saturate(dilatado.R - centro.R)`; borde suave con `_VFX_OutlineTexel.zw` (p. ej. una lectura extra a
   `r + borde` promediada, o `smoothstep` sobre la diferencia).
5. **Color**: índice = `Floor(dilatado.B * 8 + 0,5)`; color = Σ k=1..6 `_VFX_OutlineColork * (1 - saturate(Abs(índice - k)))`.
6. **Pulso**: alfa del anillo × `_VFX_OutlinePulse` (ya evaluado por la vista; el grafo sólo multiplica).
7. **Velo interior**: `centro.R * _VFX_OutlineFill.y` (alfa del velo sobre lo visible).
8. **Salida**: rgb = color; alfa = `saturate(max(anillo * pulso, velo))`.

## 5. Cómo una vista enciende objetivos y reporta

Categorías (plan, 9.2): 1 Aliado, 2 Ítem, 3 Arma, 4 Objetivo, 5 Enemigo, 6 Enemigo especial. Bit de Rendering Layer
= 8 + categoría - 1 (bits 8 a 13). Se usan Rendering Layers del renderer, no layers de GameObject.

`OutlineTargetView` (por objeto):
```csharp
uint bit = OutlineCameraSettings.LayerMaskOf((int)category);     // OutlineCategory -> int (Rendering no ve Core)
_original = renderer.renderingLayerMask;                         // guardar para restaurar
renderer.renderingLayerMask = (_original & ~OutlineCameraSettings.AllCategoriesMask) | bit;   // encender (una sola categoría)
renderer.renderingLayerMask = _original;                         // apagar / restaurar
```

`OutlineRigView` (una por ámbito), cada cuadro, para cada cámara del ámbito:
```csharp
OutlineCameraSettings s = Context.Cameras.OutlineOf(camera);   // null si la cámara no lo tiene
if (s != null) s.ReportNow(activeTargets, in frameData);         // = Report(OutlineCameraSettings.CurrentFrame, ...)
```
- Las vistas de `View/Effects` no pueden leer `Time`: el cuadro de render se obtiene con
  `OutlineCameraSettings.CurrentFrame` o se usa `ReportNow`. **No usar `IClock.Frame`**: es el contador del ámbito,
  no el de render, y la feature compara con `Time.frameCount`.
- Varias vistas en el mismo cuadro suman objetivos; el estilo es el del último reporte.
- Un rig que deja de reportar apaga el outline solo: `ActiveTargetsFor` devuelve 0 si el último reporte no es del
  cuadro actual ni del anterior. `ClearReport()` lo apaga en el acto.
- `frameData.Pulse` lo evalúa la vista con su reloj (`1 + amplitud * sin(2π Hz t)`); para OUT-9 se pasa 1.
- Presupuesto (24 objetivos, 60 m, prioridad y distancia) y realce por hover (× 1,5 el grosor) son del lado de la
  vista: la feature dibuja lo que tenga el bit encendido.

## 6. Requisitos de la cámara

`SetRenderer(2)`, `OutlineCameraSettings` agregado, MSAA y render scale los del asset (4 y 1,777 sirven).
**Sin oclusión horneada** (`useOcclusionCulling = false` o sin datos de oclusión): un objetivo totalmente tapado debe
sobrevivir al culling para que su silueta se dibuje (OUT-2).
