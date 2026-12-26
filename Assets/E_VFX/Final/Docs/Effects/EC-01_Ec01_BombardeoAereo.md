# EC-01 · Bombardeo aéreo (N° 20, complejo)

**Qué es.** Un bombardeo de artillería sobre la arena, de punta a punta: una bengala de humo rojo marca la zona, se
oyen los silbidos, en el piso aparece una **marca de peligro** donde va a caer cada proyectil (un anillo que se cierra
hacia el centro mientras se acerca), el proyectil cae del cielo, explota, sacude la cámara, levanta escombros, deja un
cráter, deforma el aire con el calor, empuja los arbustos y rompe los muros cercanos. La atmósfera de guerra tiñe todo.

Es un **complejo**: casi todo lo dibujan los atómicos que compone, reutilizados por prefab y por instalador, sin tocar
sus clases ni duplicar sus grafos. Lo propio de EC-01 es la marca en el piso, el proyectil que cae, la sacudida
(con el `CameraShakeView` compartido) y la orquestación.

| Capa | Atómico | Lo dispara |
|---|---|---|
| Bengala y humo de señal | EX-01 `Ex01_HumoBengala` | `SignalFlareRequested` del BombardmentModel -> SignalSmokeModel |
| Bola de fuego y onda | PS-01 `Ps01_ExplosionBombardeo` | `ExplosionOccurred` (Shell) |
| Shock en pantalla | PP-01 `Pp01_ShockExplosion` | `ExplosionOccurred` |
| Atmósfera de guerra | PP-02 `Pp02_AtmosferaGuerra` | su propio controller |
| Escombros | PS-02 `Ps02_Escombros` | explosión / etapas de los muros |
| Cráteres | EX-05 `Ex05_Crateres` | CraterModel |
| Distorsión de calor | SH-EL-04 `ShEl04_DistorsionCalor` | explosiones |
| Arbustos que se sacuden | SH-TR-01 `ShTr01_VegetacionViento` | `ExplosionOccurred` (impulso) y viento |
| Muros que se degradan | SH-OP-01 `ShOp01_Degradacion` | DestructibleModel (daño de ExplosionModel) |
| **Marca en el piso, proyectil, sacudida** | **EC-01** | `ShellIncoming` / `ExplosionOccurred` |

## Grafo propio: `Shaders/EC-01_MarcadorPiso.shadergraph`

Unlit transparente (alfa), dos caras, sin escribir profundidad, sobre un quad horizontal de 1 x 1 que la vista escala
al diámetro de la marca. Sin subgraphs (el seed lo declara "No").

1. **Coordenadas de la marca.** Radio = `Length(UV - 0,5) x 2` (0 en el centro, 1 en el borde); ángulo = canal G de
   `Polar Coordinates`.
2. **Borde punteado.** Banda entre 0,86 y 1 del radio (dos `Smoothstep`) cortada en guiones con
   `Step(0,5, Fraction(ángulo x Segmentos Borde + Progreso x 0,5))`: el límite del daño, que gira despacio.
3. **Anillo que se cierra.** Radio objetivo `(1 - Progreso) x 0,92`; anillo = `1 - Smoothstep(0, Grosor Anillo,
   |radio - objetivo|)`. La zona que el anillo ya barrió se rellena suave (0,18) y un punto fijo marca el centro.
4. **Pulso que se acelera.** `Sine(Time x Velocidad Pulso x (1 + 2 Progreso))` llevado a 0..1 y mezclado entre 0,55 y 1.
5. **Fundido por profundidad.** `saturate((Scene Depth Eye - profundidad del fragmento) / Distancia Fundido)`: donde la
   marca corta un muro, un cráter o un arbusto se desvanece; sobre el piso abierto vale 1.
6. **Salida.** Alfa = `saturate((borde + anillo + zona + centro) x pulso) x Opacidad x fundido x (radio < 1)`; color =
   `Color Marca x (1 + 0,6 anillo)`, en rango (el showcase no tiene bloom: LECCIONES L2).

Propiedades: **Progreso** y **Opacidad** las escribe la vista por `MaterialPropertyBlock` (dinámico por código);
Color Marca (naranja `1; 0,38; 0,08`), Segmentos Borde 16, Grosor Anillo 0,06, Velocidad Pulso 7, Distancia Fundido 0,05.

## Controller

`Ec01_BombardeoAereoController` (recibe `IViewerProbe` del ámbito):

- `ShellIncoming` -> `ShellWhistleCue` + `GroundMarkerCue` activo (id = índice del proyectil, radio = radio del
  proyectil x 0,6, segundos que faltan).
- `ExplosionOccurred` de tipo Shell -> `GroundMarkerCue` inactivo de la marca que estaba en ese punto (se empareja por
  posición, tolerancia 0,25 m, así dos proyectiles que caen fuera de orden apagan la marca correcta) +
  `CameraShakeCue` con fuerza `0,6 x potencia x (1 - (d - 4) / (30 - 4))` según la distancia `d` al observador.
- El **sonido** (silbido, explosión, bengala) lo emite el `SoundCueController` compartido, que la estación siempre
  instala: emitir `SoundCue` acá lo duplicaría (ver pedidos en el LISTO).

## Vistas

- **`Ec01_BombardeoAereoView`** (conjunto, una por estación; prefab `Prefabs/Views/Ec01_BombardeoAereoView.prefab`):
  escucha `GroundMarkerCue` y `ShellWhistleCue`. Alquila marcas y proyectiles de `Context.Pools`, los avanza con
  `Context.Clock` en su `Update` y en `OnReset` devuelve todo (al final del loop no queda nada alquilado).
- **`GroundMarkerView`** (en pool, `IPooledView`): `_Progreso` de 0 a 1 hasta el impacto; al retirarse baja
  `_Opacidad` en 0,3 s y queda terminada (el pool la devuelve).
- **`ShellStreakView`** (en pool, `IPooledView`): la malla `M_Proyectil` estirada x 3 a lo largo de su caída, que baja
  desde 24 m (un poco atrás y a la izquierda) en los últimos 0,4 s acelerando (t²) y termina al llegar.
- **`CameraShakeView`** (compartida) con una config propia que no vuelve a atenuar por distancia (el controller ya lo
  hizo con el observador).

## Escenario y estación (14 s, arena 12 x 12)

0,1 viento suave · 0,2 registra dos muros de hormigón (80 de vida, 4 etapas) y cuatro arbustos · 0,5
`BombardmentRequested` (centro 1,5 m al fondo del centro, radio 4, 5 proyectiles, 6 s, **semilla 165**). La estación
usa su propia copia del instalador del BombardmentModel (`Data/Installers/Effects/Ec01_BombardeoAereo_Bombardment.asset`)
con **aviso de 2 s** en lugar de 1: es lo que dura el clip `A_Silbido`, así el silbido termina justo en el impacto, y en
la captura ya se ve una marca. Resultado: bengala desde 0,5; silbidos y marcas a 0,5 / 2 / 3,5 / 5 / 6,5; impactos a
2,5 / 4 / 5,5 / 7 / 8,5 s; la bengala dura hasta 11,5 y el humo y los cráteres quedan hasta el reinicio a 14 s. (La
ficha decía "silbidos desde 1,5" con el aviso por defecto; los impactos no cambian.)

La semilla se eligió para que los cinco impactos se repartan (separados más de 3 m) y para ubicar los muros junto a
dos de ellos. Impactos (x; z locales): 1 (0,22; 2,31) centro · 2 (-1,61; -2,13) adelante a la izquierda · 3 (-3,88;
1,13) izquierda, al pie del **muro izquierdo** (base -3; 2,3, de frente) · 4 (3,06; 4,06) atrás a la derecha, al lado
del **muro derecho** (base 4,2; 3, de costado) · 5 (2,84; -0,27) adelante a la derecha. Cada muro cambia de etapa con
su impacto (test `Station_EachWallChangesStage`). Arbustos cerca de los impactos 2, 1/5, al fondo y a la derecha; una
trinchera de sacos al fondo.

**Interacción (E o clic):** un bombardeo chico (3 proyectiles, radio 2,5, 2 s, semilla al azar) en el punto indicado
(ancla `PuntoInteraccion`, 1 m a la derecha y 0,5 m al fondo del centro).

**Cómo verlo:** fila 5, columna 0. Captura (héroe) a **7,4 s**, 0,4 s después del 4.º impacto, el mismo instante que el
héroe de PS-01 (criterio (c) de su ficha): atrás a la derecha, junto al muro derecho, la **bola de fuego** amarilla y
naranja con su casquete de humo oscuro, recortada contra los árboles y el cielo, con el polvo gris del muro (PS-02) que
sube a su derecha; a la izquierda el muro izquierdo ya degradado y las columnas oscuras de los impactos anteriores
inclinadas por el viento; en el centro la bengala roja; tres cráteres con brasas y el cuarto recién abierto; adelante a
la derecha la marca naranja del 5.º proyectil a mitad de su recorrido. La ficha sube sobre el cielo (tabla de
ubicación de fichas, INT-5) y deja ver el muro derecho.

### Ola 5: por qué se veía una mancha crema (REV-B §20)

El héroe estaba en 5,5 s, justo en el 3.er impacto, al pie del muro izquierdo:
1. La luz de destello de PS-01 (intensidad 40 x escala 1,2, 0,15 s) nace a ~1,2 m de la cara del muro: sin tonemapping
   el muro y el piso de alrededor se queman a blanco y PP-02 los tiñe de crema. La mancha medida (430-750 x 440-770 px)
   es el rectángulo del muro (437-736 x 450-668 px en la cámara estándar) más el piso.
2. En ese cuadro la bola de fuego todavía no existe: el emisor manda `Explotar` en su 2.º Update (PS-01,
   `EventDelayUpdates`).
3. La bruma de SH-EL-04 (fuerza 0,14, cola 3000) deformaba esa mancha en lóbulos con agujeros (sin estructura de fuego)
   y podía borrar transparentes dibujados antes. Se corrigió en SH-EL-04 en la misma ola (fuerza 0,03, cola 2999).
4. Aun corriendo el héroe 0,4 s, a 5,9 s la columna del 2.º impacto (a 5 m de la cámara) queda delante del muro
   izquierdo y del 3.er impacto y tapa entre el 40 y el 70 % de su bola (simulación de las partículas de PS-01 en la
   cámara de la estación).

Arreglo: héroe a 7,4 s. El 4.º impacto cae lejos (11 m), a 13° o más de los anteriores (test
`Scenario_FourthImpactIsTheFarRightOne`), sin columnas delante: su bola queda en ~1170-1420 x 360-690 px, contra árboles y
cielo, debajo de la ficha levantada. Los dos muros ya fueron golpeados (`Station_AtCaptureTime_BothWallsAlreadyHit`) y la
luz se apagó hace 0,25 s (`Scenario_AtCaptureTime_FourthFireballIsYoungAndFifthMarkerIsOn`). Además PS-01 (ola 5) manda
el humo en lineal y le sostiene la edad: la bola sale con un casquete oscuro y las columnas quedan oscuras y densas
mientras se alimentan (ver la doc de PS-01).

Lo que cambia respecto de la sugerencia de REV-B: no se bajó `Intensidad Fuego` (la bola es la de PS-01, compartida con su
estación) y el shock de PP-01 no se busca a 0,1-0,2 s del impacto: en ese tramo la luz de destello todavía quema el muro
y la bola recién nace; a 0,4 s el anillo de PP-01 todavía se expande, más tenue. Ya no cae ningún proyectil en el héroe
(con impactos cada 1,5 s y la estela de 0,4 s, el cuadro de una bola formada no puede tener uno cayendo).

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada | compuesto: Shader Graph Unlit propio + VFX/partículas/post de los atómicos |
| Dinámico por código | `_Progreso` y `_Opacidad` por `MaterialPropertyBlock` desde `GroundMarkerView`; puntos, tiempos y fuerza de sacudida desde el dominio |
| Trigonometría | `Sine` (pulso) y `Polar Coordinates` (ángulo, atan2) |
| Vectores | `Subtract` de vectores y `Length` (radio), `Absolute` de la diferencia de radios; en C#, distancia al observador |
| Subgraphs | el grafo propio no usa; el seed declara Sí porque el validador mide la unión con los compuestos (subgraph en VFX_Humo, D-INT-15) |
| Sticky notes | una por grupo, con lo no visto en cursada (Polar Coordinates, Sine, Scene Depth) |
| Vértices | Sí desde la ola 5: el grafo propio no conecta Position, pero SH-TR-01 (compuesto) sí; el seed declara lo medido (D-INT-34) |
| Interacción | E / clic: otro bombardeo en el punto indicado |
| Criterios de la ficha | orden por proyectil y anticipación de la marca, 5 proyectiles, puntos en el disco y deterministas, cambio de etapa por muro, sin marcas al final del loop: tests puros; pixeles, reinicio y pools: PlayMode |
