# PS-01 · Explosión de bombardeo (N° 16)

**Qué es.** El impacto de un proyectil: un destello con luz, una bola de fuego que se enfría de blanco a rojo, una
columna de humo que sube y se la lleva el viento, un anillo de polvo a ras del piso del color de la superficie y chispas
que caen y rebotan. Descripción de ficha: "Impacto con destello, bola de fuego, humo y polvo."

## Cómo funciona

Grafo de partículas `VFXGraphs/PS-01_ExplosionBombardeo.vfx` (VFX Graph, cinco sistemas en espacio local, evento
`Explotar`; cada explosión es una instancia del pool ubicada en el punto del impacto):

| Grupo | Sistema (capacidad) | Qué hace |
|---|---|---|
| 1 · Destello | Destello (8) | Una partícula de 6 x `EscalaGlobal` con el Shader Graph propio `PS-01_Destello`, vida 0,15 s; `EdadDestello` la apaga en 0,12 s. |
| 2 · Bola de fuego | Bola de fuego (256) | Ráfaga de `CantidadFuego` (24 a escala 1) partículas grandes (1–1,6) en una esfera (`CentroBola`, `RadioBola`), velocidad radial al azar entre 0 y `VelocidadFuego` (2,8 m/s, VelocitySpherical en modo Random) más un empuje al azar hacia arriba, flotación 2,4 m/s², arrastre 3,5, vida 0,8–1,1 s. Las partículas lentas se quedan en el centro y la suma aditiva hace el núcleo blanco-amarillo; el borde queda naranja-rojo por la rampa. `EscalaFuego` crece con la edad; `EdadFuego` recorre la rampa de calor de `VFX_Fuego` en 1 s. |
| 3 · Columna de humo | Columna de humo (512) | Emisión continua `TasaHumo` (40/s x Cantidad Humo) mientras dura el humo; sube con Gravity = `Viento` (viento + subida) y arrastre 1 (la velocidad tiende a ese valor), vida `VidaHumoMin..Max`. `ColorHumo` llega en lineal (oscuro). `EdadHumo` aclara y erosiona (`VFX_Humo`), sostenida baja mientras la columna se alimenta; `EscalaHumo` la agranda y cada bocanada se achica en el último 30 % de su vida (Size over Life en la salida). |
| 4 · Anillo de polvo | Anillo de polvo (256) | Ráfaga de `CantidadPolvo` en un círculo acostado a ras del piso, velocidad radial `VelocidadPolvo`, arrastre 3, vida 1,5–2,5 s; color `ColorPolvo` según la superficie. |
| 5 · Chispas | Chispas (512) | Ráfaga de `CantidadChispas` con velocidad dentro de `VelocidadChispasMin..Max`, gravedad, estiradas a lo largo de la velocidad, rebote en el plano `AlturaSuelo`; `EdadChispas` las apaga (`VFX_Chispa`). |

Shader Graph propio `Shaders/PS-01_Destello.shadergraph` (URP Unlit, transparente aditivo, Support VFX Graph):

| Grupo | Qué hace |
|---|---|
| 1 · Halo radial | UV centradas, Length = distancia al centro, (1 − distancia)³: un halo blando. |
| 2 · Rayos en cruz | Normalize de la UV centrada y Dot Product con los ejes X e Y, en valor absoluto, elevado a `Finura Rayos`: dos rayos finos que se apagan hacia el borde. |
| 3 · Apagado | Halo + rayos por (1 − Edad Normalizada)²; el tinte HDR lo colorea y el alfa es la misma intensidad saturada. |

Orden de dibujo dentro del VFX (`vfxSystemSortPriority`): polvo, humo, bola de fuego, destello y chispas. La bola de
fuego (aditiva) va encima del humo (alfa) que la envuelve; con el orden de creación el humo oscuro la tapaba.

Las salidas de fuego, humo, polvo y chispas usan los Shader Graph compartidos `VFX_Fuego`, `VFX_Humo` y `VFX_Chispa`
(con los subgraphs `SGS_MascaraRadial`, `SGS_Panner`, `SGS_RuidoFBM` y `SGS_RampaCalor`). Como un Shader Graph no lee la
edad de cada partícula sin operadores, las edades y las escalas las anima la vista por instancia: todas las partículas de
una ráfaga nacen juntas, así que una edad por sistema equivale a la edad de cada partícula (el humo usa la edad de la
columna).

**Ola 5: humo oscuro y columna que se ve (REV-B §16 y §20).** Tres cambios en el humo, que valen para la estación y para
EC-01/EC-02, que reutilizan la vista:
1. **Color en lineal.** `ColorHumo` se fijaba como `Vector4` y el shader lo toma lineal (LECCIONES L27): el gris
   0,16/0,15/0,14 de la config se veía 0,44 (gris medio, casi el del fondo de la tarima). Ahora la vista lo convierte
   (`Ps01_ExplosionBombardeoPlan.ToLinear`) y `SmokeColor` es el color que se ve: humo carbón. La bola de fuego, que se
   dibuja encima del humo, queda naranja sobre un casquete oscuro en vez de lavarse a crema sobre el fondo claro.
2. **Edad sostenida.** `VFX_Humo` aclara el color hacia gris 0,7 y erosiona el alfa con la edad de la instancia; con la
   edad lineal la columna salía gris clara y comida a los 2–3 s. Ahora `EdadHumo` =
   `Ps01_ExplosionBombardeoPlan.SmokeShaderAge`: sube de 0 a 0,15 (`SmokeHoldAge`) hasta el último de dos instantes, el
   fin de la emisión y la primera muerte posible (vida mínima), y recién después sube hasta 1 cuando muere la última
   bocanada. `EscalaHumo` sigue con la edad lineal.
3. **Cada bocanada se achica al morir.** Size over Life en la salida (1 hasta el 70 % de la vida, 0 al final): con la
   edad sostenida, las que mueren mientras la columna todavía se alimenta (la granada) ya no desaparecen de golpe.

Proyectil a 0,4 s (héroe): `EdadHumo` 0,02, humo casi del color de la config. A 2,5 s (criterio (d)): 0,13, oscuro y
denso por encima de la marca de 3 m.

## Vista, controller y modelo

- Modelos: `BombardmentModel` (proyectiles) y `GrenadeModel` (granadas). La estación usa copias propias:
  `Data/Installers/Effects/Ps01_ExplosionBombardeo_Bombardment.asset` (primer impacto a 0,8 s en vez de 2 s) y
  `Data/Installers/Effects/Ps01_ExplosionBombardeo_Grenade.asset` (fragmentación con potencia 0,5). Ola 5: también
  instala el `WindModel` compartido (antes la estación no tenía viento y la vista nunca recibía `WindCue`).
- Controller `Ps01_ExplosionBombardeoController`: `ExplosionOccurred` → `ExplosionBurstCue` con escala = tabla por tipo
  (proyectil 1; granada 0,6; incendiaria 0,5; barril 0,8) x Lerp(0,6; 1,2; potencia), normal normalizada (nula → arriba) y
  la superficie.
- Vista `Ps01_ExplosionBombardeoView`, la misma clase en dos papeles:
  - **Director** (`Prefabs/Views/Ps01_ExplosionBombardeoView.prefab`): escucha `ExplosionBurstCue` y `WindCue`; calcula el
    plan (`Ps01_ExplosionBombardeoPlan`, puro y probado sin Unity), alquila un emisor en el punto del cue y una luz.
  - **Emisor** (`Prefabs/Views/Ps01_ExplosionBombardeo_Emisor.prefab`): fija las propiedades, envía `Explotar` un cuadro
    después de activarse, prende y apaga la emisión del humo y anima edades y escalas con el reloj del ámbito. Vuelve al
    pool cuando no queda humo. `OnReset` → `Reinit()`.
  - `ExplosionLightView` (`Prefabs/Views/Ps01_ExplosionBombardeo_Luz.prefab`, pool de 6): luz puntual que cae como
    (1 − t)² en 0,15 s.
- Las cantidades tienen tope: 6 explosiones superpuestas siempre entran en las capacidades del grafo.
- Config `Data/ViewConfigs/Ps01_ExplosionBombardeoViewConfig.asset`: colores, intensidad del fuego, `SurfaceDustColors`,
  cantidades y medidas para escala 1, perfil por tipo (duración y vida del humo, cantidades), viento, `LightPool`,
  `LightIntensity`, `LightSeconds`, pool de emisores.
- Prefab reutilizable: `Prefabs/Views/Ps01_ExplosionBombardeoView.prefab` (EC-01 y EC-02 lo usan por ruta); el suelo de
  las chispas es la altura de la vista.

## Escenario (loop de 8 s, tarima)

Suelo de tierra, un parche de concreto a la derecha y una vara de 3 m con marcas por metro (la de 3 m en rojo). Al
empezar se pide un bombardeo de un proyectil sobre el ancla "Impacto": explota a 0,8 s sobre tierra (potencia 1,
escala 1,2). A 4,15 s se suelta una granada de fragmentación 0,6 m sobre el parche de concreto, 1,5 m a la derecha: toca
el piso y explota a 4,5 s (potencia 0,5, escala 0,54, polvo gris claro). Captura del héroe a 1,2 s (0,4 s después de la
explosión, el instante del criterio (c) de la ficha): bola de fuego compacta con núcleo blanco-amarillo y borde
naranja-rojo, subiendo, envuelta por el humo que empieza a salir, anillo de polvo marrón y chispas en el aire.

Ola 5 (REV-B §16: "a 7,8 s no hay nada, así que se la lleva el viento no se ve"): a 0,1 s el escenario pide el mismo
viento que EC-01 (3 m/s hacia la derecha y un poco al fondo; el humo corre a ~1,3 m/s contra 2 m/s de subida) y la
granada humea 3,2 s con bocanadas de 2,2–3 s y cantidad 1 (antes 0,6 s, 1,2–2,2 s y 0,7; perfil `Grenade` de la config).
**Final a 7,8 s:** sobre el parche de concreto, una columna gris oscura que sale del piso y sube inclinada hacia la
derecha hasta el borde de arriba del cuadro (unas 50 bocanadas vivas, de 0,5 a 6 m de alto; simulación de la cinemática
del grafo en la cámara de la estación, sin pasar por la ficha). Se corta con el reinicio a 8 s.

El criterio (e) de la ficha ("a 7,5 s: partículas vivas en 5 % del pico o menos") se mide desde el cue, como (b), (c) y
(d): a los 7,5 s de cada explosión ya no queda humo (la última bocanada de la granada muere a 6,2 s de su cue; la del
proyectil, a 6,4 s). Antes un test lo medía en el reloj del loop y eso obligaba a que el final quedara vacío.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada | VFX Graph con salidas Shader Graph |
| Dinámico por código | Propiedades expuestas y evento `Explotar` desde la vista; luz del pool |
| Trigonometría | No |
| Operaciones vectoriales | Length, Normalize, Dot Product (`PS-01_Destello`) |
| Subgraphs | En los Shader Graph de las salidas (`VFX_Fuego`, `VFX_Humo`, `VFX_Chispa`) |
| Sticky notes | Una por grupo en el VFX y en el Shader Graph del destello |
| Assets propios | Sin texturas; mallas de la forja |

Diferencias con la ficha: el VFX no es una única instancia en espacio de mundo con atributos de evento sino una
instancia del pool por explosión (los Shader Graph no reciben atributos de evento y la edad por partícula no llega sin
operadores); el subgraph de VFX `VFXS_VientoTurbulencia` no existe en la base (el DSL no crea `.vfxblock`), el viento
entra por la propiedad `Viento`. Bola de fuego (INT-4, D-INT-19): 24 partículas por evento en vez de 16, velocidad
radial al azar 0–2,8 m/s en vez de 4–9, arrastre 3,5 en vez de 2, vida 0,8–1,1 s en vez de 0,5–0,9, flotación hacia
arriba y capacidad 256; con los valores de la ficha el cuadro héroe mostraba trozos de fuego sueltos y no una bola.
