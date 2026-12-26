# PS-03 · Fuego y chispas (efecto 18)

**Ficha:** "Fuego continuo con chispas, humo y luz parpadeante." · Partículas · Shuriken · loop de 8 s · captura a 3,5 s.

## Qué es

El fuego sostenido que deja la granada incendiaria: llamas que se mecen, chispas brillantes con estela que suben y se
arremolinan, humo que se lleva el viento, brasas que caen y rebotan en el piso y una luz naranja que parpadea sobre lo
que tiene cerca. Es un efecto **autónomo y posicional**: lo reutilizan EX-02 (fuego que se propaga entre árboles) y
EC-02 (granada incendiaria) instanciando su prefab de vista, sin conocer sus clases.

## Cómo está hecho

### Partículas (Shuriken, armadas por código)

Cada fuego es una instancia del prefab `Prefabs/Views/Ps03_FuegoChispas_Emisor.prefab`, que arma el builder
(`Ps03_FuegoChispasAssets`) con la API pública de `ParticleSystem`:

| Sistema | Módulos | Material |
|---|---|---|
| **Llamas** | Main (loop, espacio de mundo, gravedad -0,12), Emission (por tiempo), Shape (círculo acostado del radio del fuego), Size y Color over Lifetime, Noise, Velocity over Lifetime (viento), custom vertex streams | `PS-03_Llamas` (PS_Fuego) |
| **Chispas** | billboard estirado por la velocidad, **Trails** (estela que se afina), gravedad negativa, Noise fuerte (remolino), Color over Lifetime | `PS-03_Chispas` + estela `PS-03_Estela` (PS_Fuego con Modo Estela = 1) |
| **Humo** | Size y Color over Lifetime, Rotation over Lifetime, Velocity over Lifetime (sube + viento) | `PS-03_Humo` (PS_Humo) |
| **Brasas** | gravedad 1, **Collision** contra el plano del piso con rebote 0,4 | `PS-03_Brasas` (PS_Fuego) |
| **Luz** | puntual, naranja; el parpadeo lo calcula la vista (senos con el reloj del ámbito) | — |

Las partículas **no corren con el tiempo de Unity**: la vista las avanza con `ParticleSystem.Simulate` por sub-pasos
según el reloj del ámbito. Así el fuego se pausa con la estación (Espacio), respeta el modo Reducido y, con la semilla
fija del emisor, se ve igual en cada vuelta del loop.

### Shader Graphs (URP Unlit transparentes, sin texturas)

La edad de la partícula llega por **custom vertex streams**: el renderer manda Position, Color, UV y AgePercent, que
quedan en `UV0.xy` (UV del quad) y `UV0.z` (edad 0..1). El Color over Lifetime llega como color de vértice.

`Shaders/PS_Fuego.shadergraph` (aditivo):

1. **Datos de la partícula** — UV, edad y color de vértice.
2. **Ondulación de la llama** — un **seno** de (UV.y·6 + tiempo + semilla) corre la UV en X, más arriba que abajo: la
   lengua de fuego se mece. *(trigonometría)*
3. **Sprite procedural** — `SGS_MascaraRadial` da un disco de borde irregular; para las estelas se mezcla con una
   banda a lo ancho (1 - (2·UV.y - 1)²) según `Modo Estela`.
4. **Erosión por edad** — `SGS_Panner` + `SGS_RuidoFBM` y un Smoothstep entre la edad y edad + 0,25: la partícula se
   deshace desde los huecos del ruido al envejecer.
5. **Color de fuego** — calor = forma · (1 - edad) → `SGS_RampaCalor` (blanco amarillo → rojo, HDR) · tinte · color de
   vértice · `SGS_Parpadeo` · **Intensidad** (la escribe la vista).

`Shaders/PS_Humo.shadergraph` (alfa):

1. **Datos de la partícula**.
2. **Remolino** — **seno y coseno** del tiempo (con la edad y la semilla) tuercen la UV en direcciones cruzadas.
3. **Sprite procedural** — `SGS_MascaraRadial` blando e irregular.
4. **Erosión por edad** — ruido que sube, el humo viejo se deshilacha.
5. **Color y luz del fuego** — del gris oscuro al claro con la edad; **Brillo Fuego** (lo escribe la vista con el
   parpadeo de la luz) suma un resplandor naranja abajo: el humo se ve iluminado por el fuego.

Propiedades (11.3): Superficie (`Color Fuego` HDR, `Intensidad Emision`, `Suavidad Borde`, `Irregularidad`,
`Escala Ruido`, `Modo Estela`; `Color Humo`, `Color Humo Claro`, `Color Brillo`), Animación (`Velocidad Ondulacion`,
`Amplitud Ondulacion`, `Velocidad Parpadeo`, `Velocidad Remolino`, `Amplitud Remolino`) y Dinámico (código)
(`Intensidad`, `Semilla`, `Densidad`, `Brillo Fuego`).

## Vista

- `Ps03_FuegoChispasView` (vista de conjunto): por cada `FireFxCue` activo alquila un `FireEmitterView` del pool
  (precalentar 4, tope 12) en la posición del cue y lo sigue por `FireId`. Con el cue inactivo lo apaga. Con el tope
  lleno, un fuego nuevo más intenso que el más débil toma su emisor (los que ya se están apagando ceden primero); si no,
  se descarta. `WindCue` → viento a todos los emisores. `ResetCue` y Unbind → devuelve todo al pool.
- `FireEmitterView` (`IPooledView`): intensidad (multiplica emisión y tamaño, sube en 0,3 s), radio (forma), viento
  (Velocity over Lifetime de llamas, chispas y humo), luz con parpadeo (seno + dos senos desfasados, amplitud 0,3 a
  7 Hz). Escribe por MaterialPropertyBlock `_Intensidad`, `_Semilla`, `_Densidad`, `_BrilloFuego`. Al apagar: emisión
  0 en el acto, la luz se va en 0,4 s y el pool la devuelve cuando no quedan partículas (tope de seguridad 6 s).
- Config: `Data/ViewConfigs/Ps03_FuegoChispasViewConfig.asset` (pool, tasas, emisión y tamaño por intensidad, forma,
  luz, viento, paso de simulación).

## Controller

`Ps03_FuegoChispasController` (C# puro, `ITickable`):

| Hecho | Cue |
|---|---|
| `FireAreaStarted` | `FireFxCue` activo, `FireId = -AreaId`, radio del área, intensidad 1 |
| `FireAreaEnded` | `FireFxCue` inactivo del área |
| `IgnitionStarted` | `FireFxCue` activo, `FireId = EntityId`, radio 0,6 m, intensidad inicial 0,35 |
| `BurnProgressChanged` | intensidad = Lerp(0,25, 1, calor), a lo sumo cada 0,1 s por fuego (lo pendiente sale en `Tick`) y sólo si cambió 0,01 |
| `BurnedOut` | `FireFxCue` inactivo del inflamable |

## Escenario y estación

Tarima con un plano gris de referencia detrás del fuego (para ver la luz). Modelos: Combustion, Grenade (copia de la
estación: área de 1,2 m y 6 s) y Wind.

| Tiempo | Qué pasa |
|---|---|
| 0,0 | viento calmo |
| 0,3 | una incendiaria cae 5 cm sobre el ancla "Fuego"; estalla al tocar el piso (~0,4 s) → área de fuego |
| 3,0 | ráfaga de viento hacia +X: llamas inclinadas, humo de costado |
| ~6,4 | fin del área: emisión 0, el humo y las brasas que quedan siguen hasta el reinicio |
| 8,0 | reinicio |

**Cómo verlo:** fila 4 (tecla 5), columna 2. En la captura (3,5 s) se ven llamas altas sobre la tarima, chispas con
estela por encima de 1,5 m y humo inclinado hacia la derecha.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada (Shuriken) | 4 `ParticleSystem` en el prefab del emisor, dentro de la estación |
| Dinámico por código | `_Intensidad`, `_Semilla`, `_Densidad`, `_BrilloFuego` por MaterialPropertyBlock; emisión, tamaño, forma y viento por la API de módulos |
| Trigonometría | `Sine` en PS_Fuego (grupo 2), `Sine` y `Cosine` en PS_Humo (grupo 2) |
| Operaciones vectoriales | No (declarado No) |
| Subgraphs | `SGS_MascaraRadial`, `SGS_Panner`, `SGS_RuidoFBM`, `SGS_RampaCalor`, `SGS_Parpadeo` |
| Sticky notes / propiedades | una nota por grupo (≥ 80 caracteres), nombres según 11.3 |
| Assets propios | sin texturas: todo procedural |
