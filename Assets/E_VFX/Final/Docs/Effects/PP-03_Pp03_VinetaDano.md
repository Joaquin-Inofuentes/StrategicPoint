# PP-03 · Viñeta roja de daño (N° 15, titular, piloto)

**Ficha:** "Viñeta roja que late al recibir daño o quemarse." — post proceso de pantalla completa (Fullscreen Shader
Graph), estación Monitor, loop de 6 s, captura a 1,6 s.

## Qué es

Un borde rojo irregular que **golpea** cuando el jugador recibe daño (más fuerte del lado de donde vino el golpe),
**late** al ritmo de un corazón cuando la vida está baja y se vuelve **anaranjado y tembloroso** mientras el jugador se
quema. Es la respuesta en pantalla del daño al jugador: no tapa la escena (el alfa nunca pasa de 0,92) y en reposo es
exactamente invisible.

## Cómo funciona: el grafo `Shaders/PP-03_VinetaDano.shadergraph`

Fullscreen con **mezcla alfa** y **sin lecturas de color**: la feature "PP-03 Vineta" del renderer no pide copia del
color (requisito vacío), así que el grafo no usa URP Sample Buffer; dibuja un color con alfa encima de la imagen. Con
los cuatro globals en 0 el alfa vale 0 y la imagen sale idéntica (la cámara principal también pasa por esta pasada).

| Grupo | Qué hace |
|---|---|
| 1 · Radial | `SGS_MascaraRadial` (Polar Coordinates centrado en la pantalla) con `Radio Base` y `Suavidad`: 1 - máscara es el borde. Un Gradient Noise sobre la pantalla lo corta en vetas (`Intensidad Venas`) y corre el radio que usa el golpe. |
| 2 · Latido | `Power(saturate(Sine(t · PPM · 2π/60)), 6)` + un segundo Sine desfasado 0,9 rad (x 0,6): "lub-dub". Va de 0,25 a 1 y multiplica la vida baja y el borde. |
| 3 · Golpe | Un segundo borde con radio `Radio Base - Golpe x 0,22`: el golpe mete la viñeta hacia el centro sin tocar el 40 % central. |
| 4 · Dirección | `Dot(Normalize(uv - 0,5), Dirección)`: peso `Clamp(1 + 0,8 Dot; 0,15; 1,8)` refuerza el lado del impacto y apaga el opuesto. |
| 5 · Quemándose | `SGS_Parpadeo` (seno + ruido) hace temblar el aporte de la quemadura; el color va de `Color Dano` a `Color Quemadura` con `Quemando`. La quemadura usa además un anillo exterior `Smoothstep(Radio Base - 0,05; Radio Base + 0,35; radio irregular)`: con el Radio Base 0,85 del material arranca en 0,8 (el 50 % central queda libre) y está entera desde 1,2 (las esquinas). |
| 6 · Salida | Alfa = saturate(golpe con dirección + vida baja con latido + quemadura) x 0,92. |

Propiedades de estilo (expuestas, en el material `Materials/PP-03_Vineta.mat`): Color Dano, Color Quemadura, Radio
Base (0,8 en el grafo; el material usa 0,85), Suavidad (0,35), Intensidad Venas (0,4; el material, 0,65), Pulsaciones
Por Minuto (96). Globals dinámicos (no expuestos, por cámara): `_VFX_VinetaGolpe`, `_VFX_VinetaVidaBaja`,
`_VFX_VinetaQuemando`, `_VFX_VinetaDireccion` (xy de pantalla).

### Ola 5: la quemadura en el borde

`Quemando` vale 1 todo el tiempo que el jugador arde (en EC-02, de ~2,5 a ~10 s) y antes usaba el mismo borde ancho que
la vida baja (desde Radio Base - Suavidad, la mitad del radio): teñía de naranja ~70 % del cuadro y la ficha (REV-A §15,
REV-B §21). Con el anillo del grupo 5 la quemadura sola cambia más de 40 niveles en ~31-35 % del cuadro (bordes y
esquinas) en vez de ~72-74 %, y la ficha de EC-02 ~25 niveles en vez de ~100 (simulación sobre los neutros). El golpe y
la vida baja no cambian (criterios b, c y d iguales); el matiz del borde con quemadura sigue entre 15 y 40 grados (e).
Test: `Burning_StaysAtTheBorder`.

## Controller (`Pp03_VinetaDanoController`)

Escucha `DamageApplied` (de `VitalsModel`) y sólo atiende `TargetKind == Player`:

- golpe = saturate(daño / `MaxHit`) (40);
- vida baja = saturate((`Umbral` - vida después) / `Umbral`) (umbral 0,5);
- quemándose = 1 con daño de fuego; vuelve a 0 tras `BurningHoldSeconds` (1 s) sin fuego: lo mide con el reloj
  (`ITickable`) y publica un cue sin golpe;
- dirección del cue = de dónde vino el golpe (la opuesta a la de viaje del hecho).

Cada golpe se publica (es un evento); un cue sin golpe sólo si algo cambió 0,01 o más.

## Vista (`Pp03_VinetaDanoView`)

No toca materiales: carga los globals en el `CameraShaderGlobals` de **cada cámara del ámbito** (`Context.Cameras`).
El golpe decae en `HitDecaySeconds` (0,6 s, caída cuadrática); vida baja y quemadura siguen su objetivo con
`SmoothSeconds` (0,3 s). La dirección de mundo se proyecta con cada cámara (derecha y arriba de esa cámara), así el
monitor y la cámara principal ven el golpe del lado correcto. En reposo deja de cargar los globals; a una cámara que
sale de la lista le quita los valores; `ResetCue` vuelve todo a 0.

## Escenario (6 s)

El observador del monitor es "el jugador" (entidad Player de 100 de vida en el ancla "Jugador"):

| Tiempo | Qué pasa |
|---|---|
| 0,5 s | golpe de 15 desde la izquierda |
| 1,5 s | golpe de 30 desde la derecha (captura a 1,6 s) |
| 2,5 s | golpe de 30 de frente: vida 25 %, empieza el latido |
| 4,0 a 5,0 s | daño de fuego de 2 cada 0,25 s: viñeta naranja y temblorosa |
| 6 s | reinicio |

## Cómo verlo

En el showcase, fila PP (tecla 4) y flecha hasta PP-03; en "uno por uno" la viñeta se ve también a pantalla completa
en la cámara principal. R reinicia el loop.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Fullscreen Shader Graph (método de cursada) | `Shaders/PP-03_VinetaDano.shadergraph`, feature "PP-03 Vineta" |
| Dinámico por código | cuatro globals `_VFX_Vineta*` escritos por la vista con `CameraShaderGlobals` |
| Trigonometría | Sine (grupo 2) y Polar Coordinates (dentro de `SGS_MascaraRadial`) |
| Operaciones vectoriales | Normalize y Dot Product (grupo 4) |
| Subgraphs | `SGS_MascaraRadial`, `SGS_Parpadeo` |
| Sticky notes | una por grupo, en castellano |
| Assets propios | sin texturas: todo procedural |
