# PP-01 · Shock de explosión (N° 13, titular)

**Ficha:** "Onda expansiva con aberración cromática, distorsión y sacudida." — post proceso de pantalla completa
(Fullscreen Shader Graph), estación Monitor, loop de 4 s, captura a 0,8 s.

## Qué es

Cuando una explosión ocurre cerca del observador, nace una onda en el punto de la explosión proyectado en la pantalla
y se expande como un anillo: deforma la imagen, separa los colores (rojo hacia afuera, azul hacia adentro), sacude la
imagen y deja un fogonazo blanco con un instante de colores lavados (aturdimiento). Cuanto más cerca y más potente la
explosión, más fuerte y más largo el shock.

## Cómo funciona: el grafo `Shaders/PP-01_ShockExplosion.shadergraph`

Fullscreen **sin mezcla**: reescribe el color leyendo la imagen con **URP Sample Buffer (Blit Source)**; la feature
"PP-01 Shock" pide copia de color. Todo desplazamiento y el destello se multiplican por `_VFX_ShockStrength`: con
fuerza 0 las tres lecturas caen en el mismo píxel, la saturación queda en 1 y el destello en 0, así que la imagen sale
idéntica (la cámara principal también pasa por esta pasada). Sin subgraphs (el seed declara subgraphs = No).

| Grupo | Qué hace |
|---|---|
| 1 · Anillo | `v = (uv - centro) x (aspecto, 1)`, `r = Length(v)`; `radio = Progreso x Radio Maximo`; banda = Smoothstep de subida x (1 - Smoothstep de bajada) de ancho `Ancho Anillo`; atenuación `(1 - Progreso)^2` x Fuerza. El centro llega por cámara; si la explosión está detrás de la cámara se usa el centro de la pantalla. |
| 2 · Distorsión | `uv += Normalize(v) x (banda + 0,3 x Sine(r x Frecuencia - Progreso x 20) adentro del anillo) x Amplitud x Fuerza atenuada`. |
| 3 · Sacudida | `uv += (Sine(t x 61), Cosine(t x 47)) x Sacudida x Fuerza x (1 - Progreso)`. |
| 4 · Aberración cromática | tres lecturas del buffer: R adelantado y B atrasado a lo largo de `Normalize(v)`, G en el uv desplazado. |
| 5 · Destello y aturdimiento | Saturation de 1 a 0,6 con Fuerza x (1 - Progreso) y suma blanca `(1 - Progreso)^4 x Destello x Fuerza`. |

Propiedades de estilo (material `Materials/PP-01_Shock.mat`): Radio Maximo (1,2), Ancho Anillo (0,08), Amplitud
Distorsion (0,03), Frecuencia Ondas (30), Aberracion Cromatica (0,008), Sacudida (0,006), Destello (0,6). Globals por
cámara: `_VFX_ShockCenter` (xy viewport, z delante/detrás, w distancia), `_VFX_ShockProgress`, `_VFX_ShockStrength`.

## Controller (`Pp01_ShockExplosionController`)

`ExplosionOccurred` (de BombardmentModel o GrenadeModel) -> `ScreenShockCue` con fuerza = potencia x saturate(1 -
distancia al observador / 60 m); el observador es el puerto `IViewerProbe` (en el showcase, la primera cámara del
ámbito: la del monitor). Descarta fuerzas menores a 0,05. Duración = de 0,6 a 1,2 s según la fuerza. Estos tres
valores la ficha los pone en la ViewConfig, pero los usa el controller (la vista no puede ver al controller): viven
en `Pp01_ShockExplosionControllerSettings`, dentro del instalador.

## Vista (`Pp01_ShockExplosionView`)

Guarda **un** shock en curso: uno nuevo lo reemplaza sólo si su fuerza supera la restante del actual (fuerza x (1 -
progreso)²). Por cuadro y por cámara del ámbito: `SetWorldPoint(centro)` (cada cámara lo proyecta a su pantalla),
progreso y fuerza en su `CameraShaderGlobals`. Al terminar deja de cargarlos (fuerza 0). `ResetCue` vuelve todo a 0.

## Escenario (4 s)

Calle en miniatura en el diorama. La estación usa una copia del instalador del bombardeo con el primer impacto a
0,5 s (`Data/Installers/Effects/Pp01_ShockExplosion_Bombardment.asset`).

| Tiempo | Qué pasa |
|---|---|
| 0 s | pedido de bombardeo de un proyectil en "ExplosionA" |
| 0,5 s | explosión fuerte cerca (potencia 1, ~8 m): shock ~0,86 |
| 2,0 s | granada de fragmentación soltada a 0,196 m en "ExplosionB" |
| 2,2 s | explosión media lejos (potencia 0,8, ~12 m): shock ~0,64 |
| 4 s | reinicio |

E o clic: otra granada en "ExplosionA".

## Cómo verlo

Fila PP (tecla 4), PP-01. En "uno por uno" el shock se ve también a pantalla completa en la cámara principal (con el
centro en el medio de la pantalla, porque la explosión del diorama queda detrás de esa cámara).

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Fullscreen Shader Graph | `Shaders/PP-01_ShockExplosion.shadergraph`, feature "PP-01 Shock" (requisito Color) |
| Dinámico por código | `_VFX_ShockCenter`, `_VFX_ShockProgress`, `_VFX_ShockStrength` escritos por la vista con `CameraShaderGlobals` |
| Trigonometría | Sine (grupos 2 y 3), Cosine (grupo 3) |
| Operaciones vectoriales | Length (grupo 1), Normalize (grupo 2) |
| Subgraphs | No (declarado No) |
| Sticky notes | una por grupo |
| Assets propios | sin texturas |
