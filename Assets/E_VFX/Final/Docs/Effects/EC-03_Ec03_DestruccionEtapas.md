# EC-03 · Destrucción por etapas (N° 22)

**Qué es.** Un tramo de fachada de concreto que pasa de intacto a dañado, quemado y colapsado: primero balas que marcan
el muro y sueltan las piezas de los bordes y de arriba, después el fuego que lo tizna, suelta más piezas y deja restos
calientes al pie, y al final un proyectil que lo derrumba entero y deja la pila de escombros con brasas. Al lado, una
columna de madera que se carboniza y una ventana que se agrieta y estalla. Descripción de ficha: "De intacto a dañado,
quemado y colapso con escombros."

## Composición (no duplica grafos)

| Atómico | Qué aporta en EC-03 | Cómo se reutiliza |
|---|---|---|
| SH-OP-01 Degradación | Marcas de bala, grietas y hollín sobre las 24 piezas del muro (material `SH-OP-01_Degradacion.mat`) | `Prefabs/Views/ShOp01_DegradacionView.prefab` + `AddTargets(muro)`; su instalador por ruta |
| SH-OP-03 Carbonización | La columna de madera se quema desde el punto de encendido (material `SH-OP-03_Cajon.mat`) | prefab de vista + `AddTargets(columna)`; instalador por ruta |
| SH-TR-02 Vidrio roto | La ventana: se agrieta con una bala perdida y estalla con la onda del colapso | prefab de vista + `AddTargets(paño)`; instalador por ruta |
| SH-EL-02 Brasas | La pila de escombros calientes (material propio `EC-03_Brasas.mat` con el shader de SH-EL-02) brilla y se enfría | prefab de vista + `AddTargets(restos)`; instalador por ruta (si no está integrado, la estación sigue sin esa parte y avisa) |
| PS-02 Escombros | Escombros de concreto en cada bala y cada etapa (más grandes al colapsar) y de vidrio al estallar la ventana | `Prefabs/Views/Ps02_EscombrosView.prefab` en el piso; instalador por ruta |

Modelos: `DestructibleModel` (copia propia con `PublishOnEveryHit`, para que cada bala deje marca y escombros aunque no
cambie la etapa) y `CombustionModel` (compartido). El muro está registrado como destruible **y** como inflamable: su
quemado (`BurnProgressChanged`) baja la integridad (`BurnIntegrityLoss` 0,3 del modelo) y lo lleva a la etapa Quemado.

## Artefactos propios

- Malla `M_Muro_Prefracturado` de la forja (WP-16c): muro de 4 x 3 x 0,3 m cortado por código en 24 piezas convexas,
  cada una un objeto hijo `M_Muro_Prefracturado_E{etapa}_{nn}` en su centroide (datos de
  `Meshes/M_Muro_Prefracturado_Piezas.json`): 4 se sueltan en la etapa 1 (las más cercanas al borde lateral o superior),
  8 en la 2 y 12 en la 3.
- Cinemática propia de las piezas (`FallingPiece`): balística + giro + rebote en el plano del piso; al frenar, la pieza
  se acuesta sobre su cara grande y queda quieta. Sin `Rigidbody`, en pasos fijos de 1/120 s con el reloj del ámbito:
  determinista (misma semilla, mismas posiciones finales, sin importar el ritmo de cuadros) y testeable sin Unity.

## Controller, vista y config

- Controller `Ec03_DestruccionEtapasController`: `DestructibleStageChanged` (sólo concreto, sólo si sube de etapa, salvo
  la última) → `DestructionStageCue`; `DestructibleDestroyed` → `DestructionStageCue` de la última etapa +
  `SoundCue(Collapse)` + `CameraShakeCue`. Nunca retrocede ni repite. Registrar otra vez (loop nuevo) vuelve a intacto.
- Vista `Ec03_DestruccionEtapasView` (dirigida, `ITargetedView`): su objetivo es la raíz del muro (EntityLink); toma las
  piezas de los hijos por nombre. Con cada etapa suelta las piezas que tocan (y las anteriores que falten) hacia el frente
  del muro, desviadas por el golpe, abiertas a los costados y escalonadas de arriba hacia abajo; fuego = impulso chico
  (se desprenden), explosión = grande. En el colapso cae todo. Desde la etapa 2 muestra los restos calientes.
  `OnReset` devuelve cada pieza a su pose (la silueta vuelve exacta) y oculta los restos.
- `Ec03_DestruccionEtapasViewConfig`: `PieceImpulse` 2,2; `UpImpulse` 1,4; `LateralSpread` 0,5; `SpinDegreesPerSecond`
  260; `FireImpulseScale` 0,35; `ExplosionImpulseScale` 1,8; `Gravity` 9,81; `Bounce` 0,25; `Friction` 0,55;
  `SettleSpeed` 0,7; `SettleSeconds` 0,3; `RubbleLingerSeconds` 2,5 (tope de caída: después queda en reposo sí o sí);
  `StaggerSeconds` 0,08; `CollapseSpreadSeconds` 0,35; `RubbleRevealStage` 2; `Seed` 22.
- Sacudida de cámara: `CameraShakeView` de la estación con su config (`Ec03_DestruccionEtapas_Sacudida.asset`).

## Escenario (loop de 12 s, arena, interactivo)

Muro a la izquierda (base en x −1,2), columna de madera en x 1,5 y ventana en x 3,3.

| Tiempo | Qué pasa | Etapa |
|---|---|---|
| 0,5 | Registro: muro (concreto, 58 de vida, 4 etapas, inflamable), ventana (vidrio, 30, 3 etapas), columna (inflamable) | 0 Intacto |
| 1,0 · 1,6 · 2,2 · 2,8 | Cuatro balas de 8 sobre las piezas de la etapa 1: marcas, escombros chicos; con la tercera se sueltan las 4 piezas de los bordes | 1 Dañado |
| 3,4 | Una bala perdida agrieta la ventana | |
| 4,5 · 5,2 | Fuego al pie del muro; se enciende la columna. El hollín avanza y el quemado baja la integridad | |
| ~7,0 | El muro llega a Quemado: se desprenden 8 piezas más y aparecen los restos calientes | 2 Quemado |
| 9,0 | Proyectil de 60 en el centro: cae todo, sonido de colapso, sacudida, ráfaga grande de escombros; la ventana estalla | 3 Colapso |
| 12 | Reinicio: muro entero otra vez | |

Tecla E (o clic): 25 de daño en el centro del muro. Captura del héroe a 9,6 s: piezas en el aire y rebotando, nube de
escombros, esquirlas de la ventana y la pila brillando al pie.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Dinámico por código | Las vistas de los atómicos escriben sus propiedades (MaterialDriver / VFX) y la vista propia mueve las piezas |
| Método de cursada | Compuesto: Shader Graph (SH-OP-01, SH-OP-03, SH-TR-02, SH-EL-02) y VFX Graph (PS-02) |
| Sticky notes / propiedades limpias | Las de los grafos compuestos |
| Interacción | Tecla E / clic: 25 de daño |
| Assets propios | Muro prefracturado de la forja y su cinemática |

Limitaciones: las piezas no chocan entre sí (sólo con el piso); el rebote usa la caja orientada de cada pieza, no su
forma exacta.
