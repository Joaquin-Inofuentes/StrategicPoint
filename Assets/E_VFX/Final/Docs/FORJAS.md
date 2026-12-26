# Forjas compartidas: mallas, audio y texturas procedurales (WP-16c)

Todo lo de esta página lo genera código propio (sin descargas ni assets de terceros) y es **determinista**: cada forja usa su
propio generador de azar con semilla fija (`ForgeRandom`, SplitMix64), así que regenerar da los mismos bytes.

Punto de entrada del pipeline: `DaVinci.VFXFinal.Editor.Shared.SharedAssets.BuildAll(ILog)`.

- Mallas -> `Assets/E_VFX/Final/Meshes/<nombre>.asset` (60: 36 del catálogo + las 24 piezas del muro).
- Datos del muro prefracturado -> `Meshes/M_Muro_Prefracturado_Piezas.json`.
- Audio -> `Assets/E_VFX/Final/Audio/<nombre>.wav` (8).
- Para usarlos: `SharedAssets.LoadMesh("M_Barril")` y `SharedAssets.LoadAudio("A_Explosion")` (devuelven `null` si todavía no se generó);
  en un builder de efecto, `context.Mesh(name)` / `context.Audio(name)`.
- Idempotente: una malla que ya existe se rellena **en el mismo objeto** (`Mesh.Clear` + datos nuevos): el GUID no cambia. Un `.wav` con
  el mismo contenido no se reescribe. Nunca se borra nada.

## Convenciones de todas las mallas

| Tema | Regla |
|---|---|
| Unidades y ejes | metros; +Y arriba; +Z hacia el fondo de la estación; el frente de lo que se ve de cara a la cámara mira a **-Z** |
| Caras | normal del triángulo = `cross(b - a, c - a)` (cara frontal de Unity); todas las mallas pasan el test de giro consistente con sus normales |
| Normales y tangentes | normales unitarios en todos los vértices (suaves en las superficies curvas, planos en las facetadas); tangentes calculadas desde UV0 |
| UV0 | siempre presente; la tabla dice cómo está proyectada en cada malla |
| Canales opcionales | **UV1 = `mesh.uv2` = nodo UV1 de Shader Graph**; **UV2 = `mesh.uv3` = nodo UV2**. En el plan "UV2" y "UV3" se leen como el segundo y el tercer juego de UV, o sea `mesh.uv2` y `mesh.uv3` (en Shader Graph, UV1 y UV2) |
| Índices | 16 bits (la malla más grande, el terreno, tiene 16 641 vértices) |
| Lectura | las mallas quedan legibles (Read/Write) |

## Catálogo de mallas

Medidas = caja envolvente con el pivote en el origen. Entre paréntesis, vértices / triángulos.

### Utilería de las estaciones

| Malla | Medidas | Pivote | UV0 | Otros canales |
|---|---|---|---|---|
| `M_Quad` (4 / 2) | 1 x 1 x 0 | centro | 0..1 | cara a -Z, igual que el Quad de Unity (para tenderlo en el piso: girar 90 grados en X) |
| `M_Tarima` (216 / 300) | 6 x 0,3 x 6 (y de 0 a 0,3: el tope queda en `FloorHeight` = 0,3) | centro de la base | 0..1 por cara | aristas biseladas 1,5 cm |
| `M_Fondo` (96 / 108) | 6 x 3,5 x 0,06 | centro de la base | 0..1 por cara (frente a -Z: u con +X, v con +Y) | |
| `M_Placa` (216 / 300) | 1,6 x 1,0 x 0,05 | centro | 0..1 por cara | canto redondeado 1,2 cm; frente a -Z |
| `M_Icono_Tilde` (36 / 20) | 0,087 x 0,081 x 0,01 | centro | planar en XY: (x / 0,1 + 0,5, y / 0,1 + 0,5) | prisma extruido de un contorno cóncavo; frente a -Z |
| `M_Icono_Cruz` (72 / 44) | 0,066 x 0,066 x 0,01 | centro | ídem | una "+" girada 45 grados |
| `M_Icono_Guion` (24 / 12) | 0,076 x 0,017 x 0,01 | centro | ídem | |
| `M_Barril` (425 / 624) | 0,65 x 0,9 x 0,65 | centro de la base | u alrededor, v por el perfil | aros y panza; tapas planas |
| `M_Cajon` (216 / 300) | 0,7 x 0,5 x 0,5 | centro de la base | 0..1 por cara | aristas biseladas 2 cm |
| `M_Saco_Arena` (375 / 624) | 0,6 x 0,155 x 0,34 | centro de la base | esférica (u alrededor, v polo a polo) | base plana, puntas pellizcadas |

### Destrucción

| Malla | Medidas | Pivote | UV0 | Otros canales |
|---|---|---|---|---|
| `M_Muro_Panel` (825 / 1536) | 3 x 2,2 x 0 (x de -1,5 a 1,5; y de 0 a 2,2) | centro de la base | 0..1 sobre el panel | grilla de **32 x 24** divisiones; cara a -Z; el shader es de dos caras |
| `M_Vidrio_Esquirlas` (258 / 218) | 2 x 1,5 x 0 (x de -1 a 1; y de -0,75 a 0,75) | centro del paño | posición en el paño: `((x / 2) + 0,5, (y / 1,5) + 0,5)` | **UV1** (`mesh.uv2`) = centro de la esquirla en UV del paño; **UV2** (`mesh.uv3`).x = distancia normalizada al borde de la esquirla (0 en el borde, 1 en el centro; lineal entre ambos); **color** = 4 números aleatorios por esquirla (R, G, B, A) |
| `M_Muro_Prefracturado` (780 / 424) | 4 x 3 x 0,3 (x de -2 a 2; y de 0 a 3; z de -0,15 a 0,15) | centro de la base | tapas = UV del muro entero (0..1); paredes = (metros a lo largo del borde, z) | el muro entero, todas las piezas juntas; UV1 = centro de la pieza en metros del muro; color = (R, G, B aleatorios de la pieza, A = etapa / 3) |
| `M_Muro_Prefracturado_E<etapa>_<nn>` (24 mallas) | piezas convexas extruidas, 0,3 de espesor | **centroide de la pieza** (x, y del muro; z = 0) | ídem | ídem |
| `M_Escombro_Concreto_A` (72 / 44) | 0,32 x 0,22 x 0,24 | centro de sus vértices | planar por cara, 0,3 m por unidad | trozo facetado de sombreado plano |
| `M_Escombro_Concreto_B` (66 / 40) | 0,26 x 0,26 x 0,22 | ídem | ídem | más cúbico |
| `M_Escombro_Concreto_C` (66 / 40) | 0,40 x 0,14 x 0,24 | ídem | ídem | losa chata |
| `M_Astilla_Madera` (52 / 30) | 0,27 x 0,04 x 0,02 (largo sobre X) | centro | planar por cara | prisma largo con las dos puntas afiladas |
| `M_Terron_Tierra` (315 / 520) | 0,24 x 0,20 x 0,25 | centro | esférica | esfera con ruido radial, normales suaves |
| `M_Esquirla_Metal` (42 / 24) | 0,2 x 0,11 x 0,012 | centro | planar por cara | chapa de contorno irregular |

#### Muro prefracturado: piezas y datos

- 24 piezas en 3 etapas: **etapa 1 = 4 piezas** (índices 00 a 03: las más cercanas al borde lateral o a lo alto), **etapa 2 = 8** (04 a 11,
  las que siguen hacia adentro) y **etapa 3 = 12** (12 a 23, el resto). El índice es global y va ordenado por etapa; el nombre lleva la etapa:
  `M_Muro_Prefracturado_E1_03`, `M_Muro_Prefracturado_E2_05`, `M_Muro_Prefracturado_E3_23`.
- Cada pieza es un prisma recto de un polígono convexo (con las uniones en T resueltas: las vecinas comparten vértices en el borde común, no hay
  grietas entre piezas). Las 24 suman el área del frente (12 m2) y el volumen del muro (3,6 m3) con 1 % de tolerancia.
- Para armar el muro: un hijo por pieza, con la malla de la pieza y la posición local `(cx, cy, 0)` del JSON, sin rotación ni escala. Armado así
  coincide con `M_Muro_Prefracturado`. Como el pivote es el centroide, la pieza gira sobre sí misma al caer.
- **Datos: `Meshes/M_Muro_Prefracturado_Piezas.json`** (un `TextAsset`; formato compatible con `JsonUtility.FromJson`):

```json
{
  "width": 4, "height": 3, "thickness": 0.3,
  "pieces": [
    { "name": "M_Muro_Prefracturado_E1_00", "index": 0, "stage": 1, "cx": 0.48941, "cy": 2.80961, "cz": 0,
      "sx": 1.297, "sy": 0.57117, "area": 0.3704, "vertexCount": 5 }
  ]
}
```

  `cx, cy, cz` = centro (posición local de la pieza dentro del muro, con el pivote del muro en el centro de su base); `sx, sy` = tamaño del
  contorno; `stage` = etapa en que se suelta (1, 2 o 3).
- **Pedido de contrato (para el INT):** si la vista del destruible (EC-03) necesita estos datos en runtime, hace falta un tipo de runtime. Propuesta:
  en `DaVinci.VFXFinal.Config.View` (assembly de runtime, sin Unity más allá de `[Serializable]`), `[Serializable] class PrefracturedWallPiece { string name; int index;
  int stage; float cx, cy, cz, sx, sy, area; int vertexCount; }` y `[Serializable] class PrefracturedWallData { float width, height, thickness; PrefracturedWallPiece[] pieces; }`,
  más un `TextAsset` serializado en la config de la vista. No agregué ningún tipo fuera de mi carpeta; por ahora la etapa va en el nombre de la malla y en el JSON.

### Terreno, cráter, proyectiles y efectos

| Malla | Medidas | Pivote | UV0 | Otros canales |
|---|---|---|---|---|
| `M_Terreno_Parche` (16 641 / 32 768) | 6 x 1,18 x 6 (lomas de hasta 1,2 m; 0 en el borde) | centro; el plano de y = 0 es el piso | 0..1 sobre el parche | 128 x 128 celdas (4,7 cm); **normales analíticos** de la función de altura; hay lomas de más de 45 grados de pendiente (capa de roca). `MeshForge.TerrainHeight(x, z)` da la misma altura para apoyar objetos |
| `M_Crater` (3 185 / 6 080) | disco de radio 1 sobre XZ; anillo de **12 cm en r = 0,75**; centro hundido 3,5 cm; 0 en el borde | centro | planar centrada en 0,5 (lista para Polar Coordinates) | **UV1** = (radio 0..1, ángulo 0..1) explícito; 64 sectores x 48 anillos, normales analíticos; cara a +Y |
| `M_Llama_Cruz` (195 / 288) | 0,5 x 1,0 x 0,43 | centro de la base | 0..1, v hacia arriba | 3 cuadros verticales a 0, 60 y 120 grados, de **4 x 12** divisiones; UV1.x = índice del cuadro / 3 |
| `M_Trazadora` (20 / 16) | 0,06 x 0,06 x 1 (z de 0 a 1) | la **cola** (z = 0); la cabeza está en +Z | **UV0.x = a lo largo** (0 cola, 1 cabeza), UV0.y = a lo ancho | dos cuadros cruzados; el largo se cambia con la escala en Z |
| `M_Granada` (424 / 624) | 0,085 x 0,106 x 0,084 (cuerpo de 8 cm, cuello y tapa; palanca en +X) | centro del cuerpo; +Y arriba | u alrededor, v por el perfil | |
| `M_Proyectil` (657 / 872) | 0,42 x 0,42 x 0,9 (cuerpo de 0,2 de diámetro; 4 aletas) | centro; **eje sobre +Z, la punta en +Z** | u alrededor, v por el perfil | mirarlo con `Quaternion.LookRotation(dirección)` |

### Vegetación

Color de vértice: **R = G = B = flexibilidad** (0 en lo más bajo de la planta, 1 en lo más alto: `(y - yMin) / (yMax - yMin)`), **A = número aleatorio fijo por
tarjeta** en [0, 1] (variación y fase). UV0 de las tarjetas y gajos: **u de lado a lado (0..1), v de la base (0) a la punta (1)**, para que el shader
dibuje la hoja con un alfa procedural (ancho que se afina con `uv.y`). Los normales de las tarjetas están mezclados con +Y (mata) o abombados hacia
afuera (arbusto) para que se iluminen como un volumen; el shader es de dos caras.

| Malla | Medidas | Pivote | Notas |
|---|---|---|---|
| `M_Pasto_Mata` (135 / 144) | 0,55 x 0,52 x 0,54 | base | 9 tarjetas de 0,35 a 0,55 m y 0,16 a 0,24 m de ancho, curvadas hacia afuera |
| `M_Arbusto` (336 / 336) | 1,25 x 0,73 x 1,22 (y de 0,12 a 0,85) | base (las tarjetas nacen a 12 cm) | 28 tarjetas de 0,55 a 0,8 m que irradian desde un centro bajo |
| `M_Arbol_Conifera` (614 / 422) | 1,9 x 2,4 x 1,8 | base del tronco | **2 submeshes**: 0 = follaje (5 faldas cónicas de 14 gajos, cada gajo con su UV 0..1), 1 = tronco (8 lados, radio de 10 a 0 cm). El tronco tiene color 0 (no se mece). Hay que asignar **dos materiales** al renderer (follaje y tronco); con uno solo, el tronco no se dibuja |

### Maniquí del soldado

De pie mide **1,78 m con casco** y los pies en y = 0. Mira hacia **+Z** (la nariz de la cabeza marca el frente); +X queda a su izquierda.
**Cada pieza tiene el pivote en la articulación con su padre**: las colgantes (brazo, antebrazo, muslo, pierna) lo tienen en su extremo
**superior**; el torso y la cabeza se apoyan sobre su articulación, así que su pivote está en la **base**. Las mallas de brazo, antebrazo, muslo y pierna son simétricas
respecto de su eje: la misma malla sirve para el lado izquierdo y el derecho (no hace falta escala negativa).

```
Raiz (a los pies, y = 0)
 └ Pelvis          pivote en el centro de las caderas, y = 0,92
     ├ Torso       pivote en la cintura: (0, 0,10, 0) de la pelvis        (y = 1,02)
     │   ├ Cabeza y Casco   los dos con pivote en la base del cuello: (0, 0,43, 0) del torso (y = 1,45)
     │   └ Brazo x2         pivote en el hombro: (±0,215, 0,38, 0) del torso
     │       └ Antebrazo    pivote en el codo: (0, -0,30, 0) del brazo
     └ Muslo x2            pivote en la cadera: (±0,095, -0,02, 0) de la pelvis
         └ Pierna          pivote en la rodilla: (0, -0,42, 0) del muslo
```

Las constantes están en `MannequinLayout` (`HipHeight`, `WaistOffset`, `NeckOffset`, `ShoulderX`, `ShoulderY`, `UpperArmLength`, `HipX`, `HipOffsetY`, `ThighLength`,
`ShinLength`, `NeckHeight`, `KneeHeight`).

| Malla | Medidas (con el pivote en el origen) | Qué es |
|---|---|---|
| `M_Soldado_Maniqui_Pelvis` (384 / 588) | 0,34 x 0,16 x 0,21; y de -0,05 a 0,11 | caja redondeada (radio 5 cm) |
| `M_Soldado_Maniqui_Torso` (384 / 588) | 0,36 x 0,45 x 0,22; y de 0 a 0,45 | caja redondeada (radio 7 cm) |
| `M_Soldado_Maniqui_Cabeza` (395 / 488) | 0,18 x 0,29 x 0,22; y de 0 a 0,29 | cuello (r 4,5 cm, 9 cm) + elipsoide + nariz en +Z |
| `M_Soldado_Maniqui_Casco` (266 / 396) | 0,28 x 0,15 x 0,28; y de 0,165 a 0,318 | cúpula con ala, cáscara de dos superficies |
| `M_Soldado_Maniqui_Brazo` (180 / 280) | 0,10 x 0,35 x 0,10; y de -0,31 a 0,04 | cápsula cónica (r 5 a 4,2 cm); articulaciones a 0 y -0,30 |
| `M_Soldado_Maniqui_Antebrazo` (396 / 580) | 0,08 x 0,39 x 0,08; y de -0,355 a 0,035 | cápsula (r 4,2 a 3,4 cm) + mano (caja redondeada) |
| `M_Soldado_Maniqui_Muslo` (180 / 280) | 0,17 x 0,50 x 0,17; y de -0,45 a 0,05 | cápsula cónica (r 8,5 a 6,5 cm); articulaciones a 0 y -0,42 |
| `M_Soldado_Maniqui_Pierna` (396 / 580) | 0,12 x 0,53 x 0,23; y de -0,48 a 0,05, z hasta 0,155 | canilla + bota hacia +Z; la suela queda a -0,48 (el piso, con la rodilla a 0,48) |

UV0 de las piezas: cápsulas con u alrededor y v por el perfil; cajas con 0..1 por cara. Sin color de vértice (el shader del maniquí es procedural).

## Audio

44,1 kHz, mono, 16 bits, escrito por `WavWriter` (cabecera RIFF/WAVE canónica de 44 bytes). Síntesis propia en `AudioForge`: osciladores, ruido blanco
y rosa con semilla, envolventes exponenciales, filtros de un polo, ráfagas de ruido y tonos con decaimiento. Los sonidos de una sola vez empiezan y
terminan en silencio (sin clic); los de bucle están empalmados con un cruce de potencia constante (la última muestra enlaza con la primera como si fueran vecinas).

| Audio | Duración | Bucle | Qué es | Importador |
|---|---|---|---|---|
| `A_Silbido` | 2,0 s | no | barrido descendente de 2 600 a 520 Hz con vibrato, armónicos y un poco de soplido; crece en volumen | PCM, se descomprime al cargar |
| `A_Explosion` | 3,5 s | no | chasquido agudo, golpe grave que baja de 128 a 38 Hz, retumbo de ruido rosa que se cierra y cola muy grave | Vorbis (calidad 0,7), comprimido en memoria |
| `A_Fuego_Loop` | 4,0 s | **sí** | ronroneo de ruido rosa y grave con ondulación lenta, más chasquidos y estallidos al azar | PCM, se descomprime al cargar |
| `A_Vidrio` | 1,8 s | no | chasquido seco y 70 campanitas agudas inarmónicas (2,5 a 9 kHz) cada vez más espaciadas | PCM, se descomprime al cargar |
| `A_Impacto` | 0,7 s | no | latido grave que baja de 160 a 55 Hz, ruido de banda media y un chasquido | PCM, se descomprime al cargar |
| `A_Derrumbe` | 4,5 s | no | retumbo grave que crece y se apaga, con 38 golpes de piedras cada vez menos seguidos | Vorbis (0,7), comprimido en memoria |
| `A_Bengala` | 3,0 s | no | estampido breve y siseo de banda ancha que titila y se apaga, con chispas | Vorbis (0,7), comprimido en memoria |
| `A_Lluvia_Loop` | 6,0 s | **sí** | ruido de banda ancha con ondulación lenta, gotas agudas y golpecitos graves | PCM, se descomprime al cargar |

`SharedAssets` ajusta además en cada importación `forceToMono = true` y `loadInBackground = false`.

## Texturas

Ninguna. `TextureForge` deja utilidades puras por si una rebanada la necesitara (`NoiseGray`, que repite sin costura, `Checker` y `GrayToRgba`); devuelven bytes
listos para `Texture2D.LoadRawTextureData`, y nadie las llama hoy.

## Código

| Archivo (`Editor/AssetBuilders/Shared/`) | Qué hay |
|---|---|
| `Geometry2D.cs` | `Vec2d`, `ForgeRandom`, `ForgeNoise` (ruido de valor), `Polygon2D` (área, centroide, convexidad, corte por recta, subdivisión aleatoria en convexos, uniones en T, triangulación de orejas, contorno de polilínea) |
| `Geometry3D.cs` | `Vec3d`, `ColorD`, `RawVertex`, `RawMesh` (malla en memoria: transformaciones, normales soldados, tangentes, validación, área y volumen), `ConvexPolyhedron` (tallado por planos) |
| `ShapeBuilders.cs` | superficies paramétricas, grillas, tornos, cápsulas, elipsoides, cajas redondeadas, prismas de polígono |
| `MeshForge.cs`, `.Props.cs`, `.Shards.cs`, `.Mannequin.cs`, `.Vegetation.cs` | las mallas, como `RawMesh` puro (`BuildRaw(nombre)`, `BuildAll()`, `AllNames()`) |
| `MeshForge.Unity.cs` | la única parte de la forja que toca Unity: `MeshForge.Create(nombre)` y `MeshForge.Fill(mesh, raw)` |
| `AudioForge.cs`, `WavWriter.cs`, `TextureForge.cs` | síntesis y escritura de WAV (sin Unity) |
| `SharedAssets.cs` | `BuildAll(ILog)`, `LoadMesh`, `LoadAudio` (única clase que usa `AssetDatabase`) |

Todo menos `MeshForge.Unity.cs` y `SharedAssets.cs` es C# puro: se compila también en un proyecto sombra sin Unity y se testea con el runner offline
(`Tests/EditMode/Shared/ForjasPurasTests.cs`). `MeshForgeTests.cs` cubre lo que necesita Unity (mallas reales, canales, `Fill` sobre una malla existente).
