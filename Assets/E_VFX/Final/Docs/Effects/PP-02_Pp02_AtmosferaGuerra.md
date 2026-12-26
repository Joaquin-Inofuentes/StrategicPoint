# PP-02 · Humo, polvo y niebla de guerra (N° 14)

**Ficha:** niebla y atmósfera de combate por profundidad — post proceso de pantalla completa (Fullscreen Shader
Graph), estación Monitor, loop de 12 s.

## Qué es

Una niebla que se espesa con la distancia y se junta cerca del piso, con bancos de humo que viajan con el viento.
Cambia de color con el nivel (verdosa y húmeda en el bosque, parda en la ciudad), se tiñe de cálido al mirar hacia el
sol y, tras cada explosión, se levanta un velo de polvo que se va asentando en unos segundos. Una viñeta atada a la
atmósfera oscurece las esquinas del cuadro.

## Cómo funciona: el grafo `Shaders/PP-02_AtmosferaGuerra.shadergraph`

Fullscreen con **mezcla Alpha**: dibuja la niebla encima de la imagen. La feature "PP-02 Atmosfera" pide **Depth**
(no Color), así que el grafo **no** lee el color de la cámara (URP Sample Buffer quedaría sin textura): no le hace
falta, porque la niebla es una capa encima. Con los globals `_VFX_AtmosDensidad` y `_VFX_AtmosPolvo` en 0 la niebla,
el polvo y la viñeta valen exactamente 0, el alfa es 0 y la imagen sale idéntica (la cámara principal también pasa
por esta pasada).

| Grupo | Qué hace |
|---|---|
| 1 · Profundidad y posición | Scene Depth (Eye) = metros desde la cámara; SGS_PosicionMundoDesdeProfundidad rearma posición de mundo y dirección de vista. |
| 2 · Niebla por distancia | `1 - Exponential(-(Densidad x Escala Densidad) x Maximum(profundidad - Inicio Niebla, 0))`. |
| 3 · Niebla por altura | `Lerp(0,45; 1; saturate((Altura Tope - y) / Caida Altura))`: más espesa abajo. |
| 4 · Humo animado | SGS_RuidoFBM sobre el XZ de mundo x Escala Humo, corrido por el viento (global) x tiempo y una deriva fija; modula la niebla entre 0,6 y 1,4. Peso del humo = `(1 - Smoothstep(Alcance Humo / 3; Alcance Humo; profundidad)) x (1 - Step(0,99 x Far Plane; profundidad))`: se apaga con la distancia y no se dibuja en el cielo (Camera, Far Plane). |
| 5 · Color por tema | `Lerp(Color Bosque, Color Ciudad, Tema)`; halo de sol = `Power(saturate(Dot(vista, -Main Light Direction)), 8)` tiñe con Color Sol. |
| 6 · Polvo de explosión | velo pardo `saturate(Polvo x 0,85 x bancos de humo)`; capas: `alfa = 1 - (1 - niebla)(1 - polvo)`, color pesado por la parte del polvo. |
| 7 · Viñeta | SGS_Vineta con Aspecto 1 (sigue la forma del cuadro: oscurece las esquinas y respeta los costados), suavidad 0,2, Radio Vineta e Intensidad Vineta x `saturate(Densidad x 3 + Polvo x 0,5)`: la niebla la prende entera, el polvo solo apenas (EC-01 usa PP-02 sólo con polvo y su bomba cae por la esquina de arriba); apagada con la atmósfera en 0. |
| 8 · Salida | la atmósfera se topa en Opacidad Maxima (Minimum); la viñeta va encima sin tope: `A = 1 - (1 - atmósfera)(1 - viñeta)`; color = color de la atmósfera x atmósfera x (1 - viñeta) / max(A, 0,0001). |

Propiedades de estilo (material `Materials/PP-02_Atmosfera.mat`): Color Bosque, Color Ciudad, Color Sol, Color Polvo
(todos en rango, sin HDR), Opacidad Maxima (0,75), Inicio Niebla (3 m), Escala Densidad (0,25), Altura Tope (6 m),
Caida Altura (5 m), Escala Humo (0,2), Alcance Humo (36 m), Intensidad Vineta (0,75), Radio Vineta (0,45). La ficha
proponía 0,35 y 0,75 para la viñeta, pero con esos valores las esquinas quedaban al 89-97 % de la luz del centro y su
criterio (d) pide 70 % o menos: con 0,75 / 0,45 quedan al ~55 % (cajas de 10 % del cuadro). Globals por cámara:
`_VFX_AtmosTema` (0 bosque, 1 ciudad), `_VFX_AtmosDensidad`, `_VFX_AtmosPolvo`, `_VFX_AtmosViento` (xy = XZ de mundo x
fuerza).

### Ola 5: el cielo sin rayas

En el cielo no hay superficie: la profundidad es la del plano lejano y la posición de mundo rearmada desde ella casi no
cambia su XZ a lo largo de una columna de píxeles (cámara sin giro). El ruido del humo, que se muestrea en ese XZ, quedaba
constante por columna y dibujaba rayas verticales en el cielo de PP-02, EC-01 y EX-02 (la diferencia media entre columnas
vecinas de la banda de cielo era de 0,26-0,46 niveles contra 0,01-0,05 en una estación sin PP-02). Ahora el humo pesa 1
hasta Alcance Humo / 3 (12 m), se apaga hasta Alcance Humo (36 m) y vale 0 en el plano lejano: más allá la niebla es lisa
(sigue la distancia y la altura), y cerca los bancos se ven igual que antes. El tope de Opacidad Maxima ya no recorta la
viñeta (antes se aplicaba al alfa final y la achicaba).

## Controller (`Pp02_AtmosferaGuerraController`)

- `WeatherChanged` -> `AtmosphereCue` con densidad = base del tema (bosque 0,55, ciudad 0,5) + precipitación x 0,3
  (+ 0,1 por área de fuego activa). Se publica si cambia el tema o la densidad cambia 0,01 o más (la humedad sola no
  publica).
- `ExplosionOccurred` -> cue con polvo = potencia x 0,4 (con el clima vigente).
- `FireAreaStarted` / `FireAreaEnded` -> suben o bajan la densidad.

La ficha pone las densidades base en la ViewConfig, pero las decide el controller (la vista no ve al controller):
viven en `Pp02_AtmosferaGuerraControllerSettings`, dentro del instalador.

## Vista (`Pp02_AtmosferaGuerraView`)

Mezcla tema y densidad desde los valores actuales hacia los del cue en su `BlendSeconds` (el primer cue se aplica de
golpe), toma el máximo entre el polvo vigente y el nuevo y lo hace decaer con constante de 6 s, y suaviza el viento de
`WindCue` (1 s). Por cuadro y por cámara del ámbito carga los cuatro globals en su `CameraShaderGlobals`; con densidad
y polvo en 0 deja de cargarlos, a una cámara que sale de la lista le quita los valores y `ResetCue` vuelve todo a 0.

## Escenario (12 s)

Corredor de cinco pilares alternados a 4, 6,5, 9, 11 y 12,5 m de la cámara del monitor, con paredes bajas y utilería.
La estación instala WeatherModel, WindModel y GrenadeModel (para la explosión).

| Tiempo | Qué pasa |
|---|---|
| 0 s | bosque con llovizna 0,35 (inmediato) y viento de 4 m/s |
| 4,0 s | granada de fragmentación (soltada a 3,8 s en "Explosion"): pico de polvo 0,32 |
| 6,0 s | pasa a ciudad con ceniza 0,6 en 2 s (el tema cambia a los 7 s) |
| 10,0 s | vuelve al bosque con llovizna en 1,5 s |
| 12 s | reinicio |

Captura a los 4,5 s: niebla de bosque espesándose hacia el fondo del corredor + velo de polvo de ~0,29, cielo liso
(sin rayas) y esquinas oscurecidas por la viñeta. La estación no es interactiva (seed); el escenario igual responde a la
interacción con otra granada si alguien la envía.

## Cómo verlo

Fila PP (tecla 4), PP-02. En "uno por uno" la atmósfera también se ve a pantalla completa en la cámara principal.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Fullscreen Shader Graph | `Shaders/PP-02_AtmosferaGuerra.shadergraph`, feature "PP-02 Atmosfera" (requisito Depth) |
| Dinámico por código | `_VFX_AtmosTema`, `_VFX_AtmosDensidad`, `_VFX_AtmosPolvo`, `_VFX_AtmosViento` escritos por la vista con `CameraShaderGlobals` |
| Trigonometría | No (declarado No) |
| Operaciones vectoriales | Dot Product (grupo 5); Length dentro de SGS_Vineta |
| Tests de la ficha | (a) neutro idéntico (`Bind_NoCue_RendersNeutral`, `Reset_RestoresInitialState`); (d) esquinas ≤ 70 % del centro (`Vineta_CornersAtMost70PercentOfCenter`); cielo sin rayas (`Sky_FarPlaneHasNoColumnStripes`) |
| Subgraphs | SGS_PosicionMundoDesdeProfundidad, SGS_RuidoFBM, SGS_Vineta |
| Sticky notes | una por grupo |
| Assets propios | sin texturas |
