# SH-OP-04 · Sangre escurrida (N° 4)

**Qué es.** "Sangre que chorrea por paredes y cuerpos, y se seca." Cuando una bala o una explosión lastima a un soldado,
en el punto del golpe aparece una mancha de borde irregular; de su borde inferior bajan hilos finos, cada uno con su
largo, su punto de salida y su serpenteo, con una gota chica en la punta. Si la bala sigue de largo y toca una pared (u
otra entidad) detrás, esa superficie también se mancha. Con el tiempo la sangre se seca: vira al marrón, pierde brillo y
se aplana.

Todo es procedural (sin texturas importadas): un subgraph propio, `SGS_CapaSangre`, hace la capa completa y lo usan el
material de pared de esta rebanada y el material del soldado de SH-EL-03 (disolución).

## Archivos

| Capa | Archivo |
|---|---|
| Controller | `Controller/Effects/ShOp04_SangreEscurrida/ShOp04_SangreEscurridaController.cs` (+ struct de ajustes) |
| Vista | `View/Effects/ShOp04_SangreEscurrida/ShOp04_SangreEscurridaView.cs` (`CueViewBehaviour` + `ITargetedView`) |
| Config | `Config/View/Effects/ShOp04_SangreEscurridaViewConfig.cs` (+ `ShOp04_SangreEscurridaCurves`, curvas puras) |
| Instalador | `Composition/Installers/Effects/ShOp04_SangreEscurridaInstaller.cs` (Order 100) |
| Escenario | `Showcase/Scenarios/ShOp04_SangreEscurridaScenario.cs` y `...ScenarioAsset.cs` |
| Grafos | `Editor/GraphBuilders/Effects/ShOp04_SangreEscurridaGraphs.cs` (el subgraph y el grafo de pared) |
| Assets | `Editor/AssetBuilders/Effects/ShOp04_SangreEscurridaAssets.cs` (materiales, config, prefab de vista, estación) |
| Tests | `Tests/EditMode/Effects/ShOp04_SangreEscurridaTests.cs` (19), `Tests/PlayMode/Effects/ShOp04_SangreEscurridaPlayTests.cs` (6) |

Assets generados: `Shaders/SubGraphs/SGS_CapaSangre.shadersubgraph`, `Shaders/SH-OP-04_SangreEscurrida.shadergraph`,
`Materials/SH-OP-04_Pared.mat`, `Materials/SH-OP-04_Cuerpo.mat`, `Data/ViewConfigs/ShOp04_SangreEscurridaViewConfig.asset`,
`Data/Installers/Effects/ShOp04_SangreEscurridaInstaller.asset`, `Data/Scenarios/ShOp04_SangreEscurridaScenario.asset`,
`Prefabs/Views/ShOp04_SangreEscurridaView.prefab` y la estación.

## Interfaz de `SGS_CapaSangre` (la usan otras rebanadas)

Ruta: `Shaders/SubGraphs/SGS_CapaSangre.shadersubgraph`. Se crea con
`ShOp04_SangreEscurridaGraphs.EnsureCapaSangre(context)`, que devuelve la ruta completa (la toma de
`context.SharedSubGraph` si ya existe y si no la construye). Hace falta porque el paso de grafos ordena por código y
**SH-EL-03 corre antes que SH-OP-04**.

Todo en **espacio objeto** del renderer que la usa.

| Entrada (visible) | Referencia | Tipo | Defecto | Qué es |
|---|---|---|---|---|
| Posicion | `_Posicion` | Vector4 | 0 | posición del fragmento en objeto (conectar `Position` Object) |
| Normal Superficie | `_NormalSuperficie` | Vector4 | (0, 0, -1) | normal en objeto (conectar `Normal Vector` Object) |
| Punto Impacto | `_PuntoImpacto` | Vector4 | 0 | herida en objeto (xyz; w = 1); la escribe la vista |
| Escurrido | `_Escurrido` | Range 0..1 | 0 | largo actual de los chorros |
| Secado | `_Secado` | Range 0..1 | 0 | 0 fresca, 1 seca |
| Cantidad | `_Cantidad` | Range 0..1 | 0 | tamaño de la herida; **0 = sin sangre** (ni un píxel) |
| Densidad Chorros | `_DensidadChorros` | Float | 14 | columnas por metro |
| Largo Maximo | `_LargoMaximo` | Float | 1,2 | m |
| Radio Mancha | `_RadioMancha` | Float | 0,18 | m |
| Color Superficie | `_ColorSuperficie` | Color (también acepta un Vector3 calculado) | concreto | lo que hay debajo de la sangre |
| Suavidad Superficie | `_SuavidadSuperficie` | Range 0..1 | 0,2 | suavidad de lo de debajo |
| Color Sangre Fresca | `_ColorSangreFresca` | Color | (0,40; 0,012; 0,014) | |
| Color Sangre Seca | `_ColorSangreSeca` | Color | (0,15; 0,055; 0,03) | |

| Salida | Tipo | Qué es |
|---|---|---|
| ColorFinal | Vector3 | superficie con la sangre encima (va a Base Color) |
| Suavidad | Float | va a Smoothness |
| Mascara | Float | 0..1, dónde hay sangre (para mezclar con otras capas) |
| Relieve | Vector3 | normal en espacio tangente (Normal From Height): **sólo fragmento** |

Quien la use declara en su grafo las propiedades dinámicas con las **mismas referencias** (`_PuntoImpacto`,
`_Escurrido`, `_Secado`, `_Cantidad`) para que `ShOp04_SangreEscurridaView` las maneje por `MaterialPropertyBlock`
sin saber de qué material se trata.

## Cómo funciona el subgraph, por grupos

**1 · Coordenadas.** `h = Pos.x · Normal.z − Pos.z · Normal.x` es la coordenada horizontal sobre la superficie
(perpendicular a la normal) y `Pos.y` la vertical. `Debajo = Punto.y − Pos.y` (positivo bajo la herida).
`|Dot Product(Posición − Punto, Normal)|` mide cuánto se aparta la cara del plano de la herida (en una pared plana es 0;
en los costados de un torso crece): se usa en el grupo 3 para que esas caras no chorreen. `Vertical = 1 − |Normal.y|`
apaga los chorros en caras horizontales.

**2 · Mancha.** `Distance(Posición, Punto)` contra un radio que crece con la cantidad (`r = Radio · Lerp(0,6; 1;
Cantidad)`) y cuyo borde mueve `SGS_RuidoFBM` sobre (h, debajo): `1 − Smoothstep(0,8 r', r', d)`.

**3 · Columnas al azar.** `Floor` y `Fraction` de `h · Densidad` parten la superficie en columnas. Tres Simple Noise con
el índice de columna como UV dan a cada columna su largo, si existe y su desfase (estirados a 0..1 con
`saturate(n · 1,6 − 0,2)`). Una columna chorrea sólo si:
- su centro está a menos de 0,8 r de la herida en horizontal (`q = |dh| / r < 0,8`): **los chorros nacen dentro de la
  mancha**, nunca al costado;
- su ruido de existencia pasa `0,36 + 0,25 q` (cerca del borde de la mancha hay menos);
- la cara no se aparta del plano de la herida (`1 − Smoothstep(0,25 r; 0,5 r; |dn|)`) y es vertical.
El chorro sale por el **borde inferior de la mancha** sobre esa columna, `borde = sqrt(max(r² − dh²; 0))` (Maximum y
Square Root), corrido al azar entre 0,82 y 1 del borde; su largo es `Escurrido · Largo Maximo · Lerp(0,2; 1; ruido) ·
tamaño` y se mide desde ahí.

**4 · Chorro y gota.** Cada hilo arranca escondido dentro de la mancha (0,55 del borde) y baja hasta `borde + largo`.
Se afina de 0,27 a 0,11 del ancho de columna, con un ancho propio por columna (× 0,65..1,15), y serpentea: un Gradient
Noise sobre (columna, Debajo · 4) corre el eje del hilo hasta ±0,12 de columna. En la punta, una gota (`Distance` en
metros) de radio `0,22 / Densidad`, sólo si el chorro ya tiene largo.

**5 · Color y secado.** Máscara = `saturate(mancha + chorros + gota) · Step(0,001; Cantidad)`. Color de la sangre =
`Lerp(fresca, seca, Secado)`; color final = `Lerp(superficie, sangre, máscara)`. Suavidad de la sangre `Lerp(0,9; 0,3;
Secado)` (mojada brilla, seca es mate).

**6 · Relieve.** `Normal From Height` (tangente, fuerza 0,02) sobre `máscara · Lerp(1; 0,4; Secado)`: el borde de cada
chorro agarra luz como un líquido espeso y, al secarse, se aplana.

## Grafo de pared `SH-OP-04_SangreEscurrida`

URP Lit, opaco, proyecta sombras. Categorías: **Superficie** (Color Superficie, Suavidad Superficie 0,15, Escala
Textura 18), **Sangre** (colores, Densidad Chorros 2..40 = 14, Largo Maximo 1,2, Radio Mancha 0,18) y **Dinámico
(código)** (Punto Impacto, Escurrido, Secado, Cantidad). Grupos: `1 · Superficie` (concreto: `SGS_RuidoFBM` sobre la UV
modula el color entre 80 y 110 %) y `2 · Capa de sangre` (Position Object + Normal Vector Object → `SGS_CapaSangre`).
Los bloques Base Color, Smoothness y Normal (Tangent) salen de la capa; Metallic 0.

Materiales: `SH-OP-04_Pared.mat` (radio 0,5 m, largo 1,9 m, densidad 14: entre 4 y 6 hilos por mancha que se leen a
5 m) y `SH-OP-04_Cuerpo.mat` (verde oliva, radio 0,10, largo 0,55, densidad 28: dos o tres hilos finos sobre el
uniforme). EC-04 reutiliza el material de pared.

## Controller

`ShOp04_SangreEscurridaController` (C# puro, recibe `ISpatialQuery`, que puede faltar). En `DamageApplied` con
`Amount > 0`, de bala o explosión, sobre Player, Soldier, Enemy o Ally:
1. `BloodDripCue(víctima, Point, −Direction, cantidad)` con `cantidad = clamp(daño / 50; 0,35; 1)`.
2. Lanza un rayo desde el punto en la dirección del daño (4 m) saltando a la víctima (hasta 3 veces, avanzando 2 cm);
   si toca otra entidad, `BloodDripCue(esa entidad, punto, normal, cantidad · 0,85)`. Si toca el suelo, nada.

## Vista

`ShOp04_SangreEscurridaView` (`CueViewBehaviour` + `ITargetedView`). Sus objetivos se serializan en el prefab (o se
agregan con `StationBuilder.AddTargets`). Por objetivo toma su `EntityLink` (propio o de un padre) y todos sus
renderers, con un `MaterialDriver` cada uno. Al `BloodDripCue` cuyo `Target` coincide:
- escribe `_PuntoImpacto` **en el espacio objeto de cada renderer** (así la mancha queda pegada a un cuerpo que después
  cae), `_Cantidad`, `_Escurrido = 0`, `_Secado = 0`;
- un golpe a menos de `MergeRadius` (0,25 m) del anterior sólo sube la cantidad; uno más lejos reinicia la mancha (una
  herida por material);
- en `Update`, con `Context.Clock`, anima `_Escurrido` 0 → 1 lineal en `DripSeconds` y después `_Secado` 0 → 1 con
  smoothstep en `DrySeconds`; escribe sólo si cambió más de `MinWriteStep` y se apaga al terminar.
`ResetCue` y `OnUnbind` limpian los bloques (`MaterialDriver.Clear`).

## Parámetros (`ShOp04_SangreEscurridaViewConfig`)

| Campo | Defecto | Showcase | |
|---|---|---|---|
| DripSeconds | 6 | 4 | escurrido completo |
| DrySeconds | 20 | 2 | secado completo (después del escurrido) |
| MergeRadius | 0,25 | 0,25 | m |
| MinWriteStep | 0,002 | 0,002 | ahorro de escrituras |

## Escenario y estación (8 s, tarima)

Un maniquí de la forja (material `SH-OP-04_Cuerpo`) de pie a 25 cm del frente de la tarima, de frente a la cámara, y
detrás dos paneles `M_Muro_Panel` (3 × 2,2 m, uno a cada lado del centro, a z = 1,7) como entidades `ParedIzq` y
`ParedDer`. Cámara más cerca que la por defecto (0; 1,75; −3,4 mirando a 0; 1,45; 1) porque los hilos son finos y la
sangre ocupa poco cuadro.
- 0,5: alta del soldado (200 de vida).
- 1,0: bala de 40 en el pecho hacia el panel izquierdo: mancha en el pecho y, detrás, en el panel izquierdo (arriba a
  la derecha de su centro, 1,75 m; Cantidad 0,68).
- 2,5: segunda bala de 40 hacia el panel derecho: el pecho se funde con la herida anterior; el panel derecho arranca
  una mancha fresca (1,6 m).
- 8: reinicio. Tecla de interacción: dispara alternando izquierda y derecha (tres disparos más antes de que el maniquí
  muera, como antes).

## Cómo verlo

Showcase → estación SH-OP-04. En el héroe (6,0 s): mancha del panel izquierdo con sus hilos enteros (escurrido 1) y a
medio secar (Secado 0,5: rojo oscuro tirando a marrón); mancha del panel derecho fresca, roja y brillante, con los
hilos al 87 % del largo; cada mancha con 4 a 6 hilos finos que salen del borde inferior, de largos distintos (en la
izquierda de 0,9 a 1,2 m, en la derecha de 0,55 a 0,9 m; ninguno llega al piso) y con una gota en la punta; el pecho del
maniquí con dos o tres hilos cortos. En el final (7,8 s): la izquierda y el pecho secos (marrón mate) y la derecha a
70 % de secado.

## Cumplimiento de la consigna

- **Checks del catálogo:** V no (no hay bloques de vértice conectados), D sí (cuatro propiedades dinámicas por MPB),
  T no (ni Sine, ni Cosine, ni Tangent, ni Atan2, ni Polar), X sí (Distance, Dot Product), subgraphs sí
  (`SGS_CapaSangre` propio + `SGS_RuidoFBM`).
- **Aceptación (a):** escurrido lineal: con 6 s, a 1 s 17 % y a 5 s 83 %; con 4 s (showcase), 25 % y 100 %.
- **(b):** fuera de la mancha sólo hay chorros y gotas; cada chorro arranca escondido dentro de la mancha, por lo menos
  0,33 r por debajo de la herida (0,55 · borde, con borde ≥ 0,6 r), y sale por el borde inferior: todo píxel de sangre
  fuera del radio está por debajo del impacto.
- **(c):** densidad 14 por metro y sólo columnas dentro de 0,8 r: en la pared (r 0,41–0,5 m) caben 9 a 11 columnas y
  chorrean 4 a 6, separadas.
- **(d):** secado 1: de (0,40; 0,012; 0,014) a (0,15; 0,055; 0,03), matiz ~+12° hacia el marrón y suavidad 0,9 → 0,3.
- **(e):** `Step(0,001; Cantidad)` anula la máscara sin golpe: 0 píxeles rojos (test `Bind_NoCue_RendersNeutral`).
- **Tests de ficha:** `Controller_RaycastsBehindVictim` y `View_DripGrowsThenDries` (EditMode).

## Desvíos respecto de la ficha (decididos)

- La ficha pide coordenadas "en mundo"; acá van en **espacio objeto** del renderer: la misma capa sirve en un cuerpo que
  cae (SH-EL-03, EC-04) y en paredes. El controller y el cue siguen en mundo; la vista convierte.
- El showcase usa `DripSeconds` 4 y `DrySeconds` 2 (la ficha: 6 y 20, "en el showcase 2") para que el secado se vea
  dentro del loop de 8 s.
- La estación usa dos paneles para que el segundo disparo no se funda con la mancha del primero.
- Ola 5: el segundo disparo es a **2,5 s** (la ficha dice 5,5) y las balas son de 40 (vida 200). A 5,5 s, en el
  héroe (6,0 s) la mancha derecha recién nacía sin chorros y la diferencia neutro→héroe quedaba en 2,01 % contra un
  mínimo de 2 %. Ahora en el héroe las dos manchas ya chorrearon y entre héroe y final las dos siguen secándose.

## Ola 5 (W5_H2): por qué cambió el grupo de chorros

La revisión (REV-A §4, REV-B §23) vio los chorros como un peine: barras iguales en fila ("!!!"), con la cabeza recta a
la altura del impacto y naciendo hasta 2,4 radios afuera de la mancha (la franja medía `|dh|` contra el radio sin
importar si la columna caía dentro). Ahora sólo chorrean columnas que caen dentro de la mancha, cada una sale por el
borde inferior de la mancha con desfase y largo propios, es más fina y serpentea. La interfaz del subgraph no cambió;
SH-EL-03 y EC-04 lo heredan sin tocar sus archivos (en el torso de SH-EL-03 desaparecen las columnas de los costados).
