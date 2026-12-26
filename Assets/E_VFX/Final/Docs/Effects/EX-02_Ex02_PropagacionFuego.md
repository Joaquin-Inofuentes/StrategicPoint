# EX-02 · Fuego que se propaga (N° 25)

**Qué es.** Un bosque chico en la arena doble: un árbol prendido contagia a sus vecinos y el fuego avanza a favor del
viento, saltando de copa en copa con arcos de chispas; atrás quedan árboles carbonizados con brasas al pie. Es el extra
compuesto e interactivo: casi todo lo que se ve lo dibujan siete atómicos; lo propio es el arco de chispas.

## Cómo funciona

No tiene grafos propios (seed `graphs: []`): reutiliza los de sus atómicos por material y por prefab, sin duplicarlos.

| Parte | De dónde sale |
|---|---|
| Follaje que se mece con el viento y se quema (tuesta, carboniza, encoge) | SH-TR-01: materiales de pasto, arbusto y follaje; su vista tiene de objetivo a las 30 plantas |
| Troncos que se carbonizan desde el punto de encendido | SH-OP-03: el submesh del tronco de cada conífera lleva `EX-02_Tronco.mat`, un material propio sobre el grafo de SH-OP-03 (sin duplicarlo) con Radio Maximo 3,4 (a la medida del tronco) y grietas 10; su vista tiene de objetivo a los 14 árboles |
| Llamas en cada nodo encendido | SH-TR-03 (vista posicional por pool, tope 32) |
| Fuego, chispas, humo y luz de cada nodo | PS-03 (vista posicional por pool, tope 12) |
| Brasas al rojo que se enfrían cuando un árbol se consume | SH-EL-02: pila de 3 astillas al pie de cada árbol, con la misma Key que el árbol |
| Aire caliente que ondula sobre cada nodo | SH-EL-04 (vista posicional por pool, tope 8) |
| Niebla de bosque | PP-02 (copia de su instalador con densidad de bosque 0,08 en vez de 0,55) |
| **Arco de chispas del contagio** | **propio**: `SparkArcView` (Shuriken en pool) sobre `Shaders/PS_Fuego.shadergraph` de PS-03 |

### Ola 5: troncos negros y niebla liviana

- **Troncos.** El frente de SH-OP-03 avanza desde el punto de encendido hasta `Quemado x Radio Maximo` (en unidades de
  la malla). Con el material del cajón (Radio Maximo 1,3) llegaba a ~1,3-1,7 de los 2,4 que mide la conífera: al
  consumirse el árbol, la mitad de arriba del tronco quedaba de color madera o tostado (pardo). `EX-02_Tronco.mat` usa
  3,4: el punto más lejano del tronco está a ~2,46 del origen (base, o hasta 0,6 m / escala de costado), más el ruido
  (0,4) y el ancho del frente (0,25). El frente sigue subiendo con el quemado y, con el árbol consumido, todo el tronco
  es carbón negro con las grietas de brasa mientras le dura el calor.
- **Niebla.** Con 0,3 (0,075 por metro) la primera fila de árboles quedaba detrás de un 41 % de niebla verdosa y la
  última de un 62 %. Con 0,08 (0,02 por metro): ~13 % y ~23 %, ~50 % a 40 m; el cielo queda liso (PP-02, ola 5) y la
  viñeta de PP-02, a 0,24 de su fuerza.

### Arco de chispas (`SparkArcView`, prefab `Prefabs/Views/Ex02_PropagacionFuego_Arco.prefab`)

Un ParticleSystem en espacio de mundo sin emisión propia ni `playOnAwake`. La vista mueve una "cabeza" por la parábola
`Lerp(origen, destino, t) + arriba · 4 · ArcHeight · t · (1 - t)` en `ArcSeconds` (0,6 s, panza de 1,5 m) y emite a
mano (`Emit`, con el azar del ámbito) 14 chispas por metro recorrido (la estela), una ráfaga de 10 al salir y otra de 16
al caer. Las partículas se simulan con `ParticleSystem.Simulate` en sub-pasos de 1/30 s con el reloj del ámbito (se
pausa con la estación, se repite igual). Color por vida blanco cálido → naranja → rojo, tamaño por vida 1 → 0,25,
estela corta por partícula (`EX-02_ArcoEstela.mat`), sprites estirados por velocidad (`EX-02_ArcoChispa.mat`, emisión
1,2: sin bloom, LECCIONES L2). Después de llegar sigue `TailSeconds` (0,9 s) hasta que la estela se apaga y vuelve al pool.

## Vista, controller y modelo

- Modelos: `CombustionModel` (grafo de propagación: radio de contagio 3,5 m, sesgo de viento, tope de 12 ardiendo),
  `WindModel` y, para la atmósfera de PP-02, `WeatherModel`.
- Controller `Ex02_PropagacionFuegoController`: `FireSpread` → `FireSpreadCue` con origen y destino subidos 1,5 m (de
  copa a copa); ignora contagios degenerados (< 5 cm). Los controllers de los atómicos (instalados con sus instaladores)
  traducen el resto: `IgnitionStarted`, `BurnProgressChanged`, `BurnedOut`, `WindChanged`, `WeatherChanged`.
- Vista `Ex02_PropagacionFuegoView`: un `SparkArcView` del pool por contagio (prewarm 4, tope 8, recicla el más viejo,
  detecta reciclados por `Generation`); `ResetCue` (y el desenlace) devuelven todos.
- ViewConfig `Ex02_PropagacionFuegoViewConfig`: `ArcSeconds` 0,6, `ArcHeight` 1,5, `TailSeconds`, chispas por metro,
  ráfagas, vida, tamaño, velocidades, paso de simulación y pool (`Pool`).

## Estación y escenario (arena doble 24 x 12, loop de 20 s)

Treinta nodos en una grilla de 10 x 3 (2,4 m entre columnas, 3 m entre filas, con un desorden fijo de hasta 0,6 m):
14 coníferas (escala 1,15 a 1,4: de 2,8 a 3,4 m), 8 arbustos y 8 matas de pasto (tres matas juntas), sobre un suelo
de tierra oscura. Cada nodo tiene su ancla y su EntityLink "Nodo_NN"; los vecinos dentro del radio de contagio son sólo
los contiguos.

| Tiempo | Qué pasa |
|---|---|
| 0,0 | clima de bosque (niebla suave de PP-02) |
| 0,5 | registro de los 30 nodos (radio 0,6, combustible 1, umbral 0,2); viento hacia +X (derecha) a 3 m/s |
| 1,0 | se enciende el árbol del medio de la columna 0 (borde de barlovento) |
| 1 a 13 | el fuego avanza hacia la derecha: un arco de chispas por contagio; los primeros árboles se consumen a los ~7,5 s y quedan carbonizados con brasas |
| 14,0 | el viento gira hacia el fondo y amaina (2 m/s) |
| 20 | reinicio |

Tecla E: enciende, por turno, tres nodos lejos del frente (fondo derecha, frente al centro, fondo al centro).
Captura a los 10 s: el frente entre x ≈ 0 y x ≈ 6 m con 12 nodos ardiendo, arcos en vuelo y, a la izquierda, árboles
negros con brasas.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Dinámico por código | `SparkArcView` mueve la cabeza y emite las chispas; los atómicos escriben sus propiedades por `MaterialDriver` |
| Método de cursada | Compuesto: Shader Graph (SH-OP-03, SH-TR-01, SH-TR-03, SH-EL-02, SH-EL-04, PP-02) + Shuriken (PS-03 y el arco) |
| Sticky notes / propiedades limpias | En los grafos de los atómicos compuestos |
| Interacción del jugador | Tecla E: enciende nodos |
| Assets propios | Mallas de la forja (conífera, arbusto, pasto, astilla, quad); sin texturas |
| Desplazamiento de vértices, trigonometría, vectoriales, subgraphs | Sí desde la ola 5: no hay grafo propio, pero los compuestos los tienen (Position en SH-TR-01; Sine, Distance y subgraph en SH-OP-03) y el validador mide la unión (D-INT-15) |

## Criterios de aceptación (ficha 25) y dónde se prueban

| Criterio | Test |
|---|---|
| (a) con viento +X, a los 10 s, 3 veces más nodos encendidos a sotavento | `Spread_FromCenter_FavorsDownwind_ThreeToOne` (13 contra 0) y la estación (`Chain_Station_...`) |
| (b) sin viento, relación entre 0,5 y 2 | `Spread_FromCenter_WithoutWind_IsBalanced` (4 y 4) |
| (c) nadie se enciende fuera del radio de contagio | `Chain_Station_...` (cada `FireSpread` ≤ 3,5 m) |
| (d) un arco por cada `FireSpread` | `Chain_Station_...` (14 contagios, 14 arcos) y PlayMode `Cue_DrivesDeclaredProperties` |
| (e) ≤ 12 emisores de fuego y ≤ 32 llamas | `Chain_Station_...` (picos 12 / 12 / 12) |
| (f) determinista por semilla | `Chain_Station_IsDeterministicBySeed` |
| bosque carbonizado (troncos negros) y niebla liviana (ola 5) | `Assets_TrunkCharsToTheTop_AndForestFogIsLight` (pura) y las capturas |

Limitaciones: el cuadro de 20 ms sólo se puede medir en Unity. Los atómicos escriben `_Quemado` sobre el mismo renderer
de cada conífera (SH-TR-01 y SH-OP-03, ambos con el quemado del nodo): conviven por `MaterialDriver` con valores casi
iguales.
