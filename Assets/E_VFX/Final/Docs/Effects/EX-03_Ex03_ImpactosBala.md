# EX-03 · Impactos de bala por superficie (N° 26)

**Qué es.** Cada bala deja una respuesta propia del material: astillas en la madera, nube gris y esquirlas en el
concreto, terrones y polvareda en la tierra, chispas en el metal, una columna de gotas en el agua; y un agujero que queda
20 s. Descripción de ficha: "Madera, concreto y tierra responden distinto a cada bala."

## Cómo funciona

Grafo de partículas `VFXGraphs/EX-03_ImpactosBala.vfx` (VFX Graph, tres sistemas en espacio local, evento `Impactar`;
cada impacto es una instancia del pool ubicada en el punto, sin rotación):

| Grupo | Sistema (capacidad) | Qué hace |
|---|---|---|
| 1 · Nube | Nube (48) | `CantidadNube` bocanadas blandas con velocidad dentro de la caja `VelocidadNubeMin..Max` (abierta alrededor de la normal), arrastre 4 y una subida lenta (`FuerzaNube`); `EscalaNube` las agranda con la edad y `EdadNube` las aclara y borra. |
| 2 · Fragmentos | Fragmentos (48) | Astillas, esquirlas, terrones o gotas según el perfil (`ColorFragmentos`, `CantidadFragmentos`, `TamanoFragmentosMin..Max`, `EscalaFragmentos`), más rápidos y en un cono más cerrado, con `Gravedad` y orientados a lo largo de la velocidad. |
| 3 · Chispas | Chispas (96) | `CantidadChispas` rayas aditivas rápidas y cortas (0,2–0,45 s) con gravedad; `EdadChispas` las enfría. |

Shader Graph del seed `Shaders/EX-03_Agujero.shadergraph` (URP Unlit, transparente, sobre un quad):

| Grupo | Qué hace |
|---|---|
| 1 · Coordenadas polares | Distance de la UV (sólo X e Y: Split + Combine) al centro = radio; Polar Coordinates = ángulo. |
| 2 · Borde astillado | Dos senos del ángulo (7 y 13 vueltas, con la `Semilla`) deforman el radio del núcleo (poco) y del borde (mucho). |
| 3 · Grietas radiales | \|seno(5 vueltas)\|⁶⁰: diez líneas finas que se apagan hacia el borde, escaladas por `Grietas`. |
| 4 · Color y opacidad | Color Borde → Color Nucleo en núcleo y grietas; alfa = máximo de núcleo, borde (0,8) y grietas, por `Opacidad`. |

La ficha pide subgraphs = No: las salidas del VFX usan dos Shader Graph propios sin subgraphs (no los `VFX_*`
compartidos): `Shaders/EX-03_Particula.shadergraph` (alfa, máscara redonda con Distance y `Dureza`: blanda para la nube,
nítida para los fragmentos) y `Shaders/EX-03_Chispa.shadergraph` (aditivo, punto que se enfría con la edad).

**Ola 5: por qué no se veía ningún agujero (REV-B §26).** El nodo UV de Shader Graph da un Vector4 y el quad de la
forja (`M_Quad`) tiene UV de dos componentes: la GPU completa lo que falta con (x, y, 0, 1). Distance entre esa UV y el
centro (0,5; 0,5; 0; 0) resolvía en Vector4, así que la distancia era √(r² + 1) ≥ 1 en todo el quad: núcleo, borde y
grietas daban 0 y el alfa también. El quad estaba bien ubicado (en la cara del panel, 2 mm afuera, mirando a la cámara);
era transparente entero. Ahora la UV pasa por Split → Combine (RG) antes de Distance y de Polar Coordinates (`UvXY` en
el constructor del grafo), y lo mismo en `EX-03_Particula` y `EX-03_Chispa` (en las partículas del VFX la UV ya traía
z = w = 0, por eso esas sí se veían). `Holes_ShowOnAPanel` (PlayMode) mide los agujeros sobre un panel.

## Vista, controller y modelo

- Modelo: `BallisticsModel` en modo Hitscan (la estación usa una copia propia:
  `Data/Installers/Effects/Ex03_ImpactosBala_Ballistics.asset`, alcance 10 m). Cada `ShotFired` se resuelve contra el
  MockWorld y publica `BulletImpactResolved`.
- Controller `Ex03_ImpactosBalaController`: `BulletImpactResolved` con superficie distinta de Flesh → `ImpactCue` (punto,
  normal normalizada; si es nula, la opuesta a la bala; si tampoco, arriba).
- Vista `Ex03_ImpactosBalaView`, la misma clase en dos papeles:
  - **Director** (`Prefabs/Views/Ex03_ImpactosBalaView.prefab`): escucha `ImpactCue`; toma el `Ex03_ImpactProfile` de la
    superficie, calcula el plan (`Ex03_ImpactosBalaMath`, puro y probado sin Unity: cajas de velocidades alrededor de la
    normal, cantidades con tope, edades) y alquila un emisor en el punto; si el perfil deja agujero, toma el próximo lugar
    del anillo de 64 (`Ex03_HoleRing`) y devuelve el agujero más viejo si estaba ocupado.
  - **Emisor** (`Prefabs/Views/Ex03_ImpactosBala_Emisor.prefab`, pool de 12): fija las propiedades, envía `Impactar` un
    cuadro después de activarse, anima las edades y la escala de la nube con el reloj del ámbito y vuelve al pool a los
    ~1,4 s. `OnReset` → `Reinit()`.
- `BulletHoleView` (`Prefabs/Views/Ex03_ImpactosBala_Agujero.prefab`, pool de 64): quad con `Materials/EX-03_Agujero.mat`
  alineado a la normal, 2 mm afuera, giro y semilla deterministas por el punto; parámetros por `MaterialDriver`
  (nunca toca el material compartido); queda 20 s y se desvanece en 1,5 s.
- Config `Data/ViewConfigs/Ex03_ImpactosBalaViewConfig.asset`: `Profiles` (uno por `SurfaceKind`), chispas, tiempos,
  pool de emisores, `HoleCapacity`, `HolePool`, `HoleLifetimeSeconds`, `HoleFadeSeconds`, `HoleLift`, color del núcleo.

| Superficie | Nube | Fragmentos | Chispas | Agujero |
|---|---|---|---|---|
| Wood | poca, clara | astillas marrones largas | no | sí, 26 cm, grietas 0,25 |
| Concrete | mucha, gris | esquirlas | pocas | sí, 30 cm, con grietas |
| Dirt | polvareda marrón (18 bocanadas al 70 %) | terrones | no | sí, 24 cm |
| Metal | casi nada | pocas | muchas | sí, 20 cm |
| Glass | apenas | esquirlas blancas | no | sí, 26 cm, con grietas |
| Water | rocío tenue (5 bocanadas al 28 %) | columna de 40 gotas estiradas (0,4 x 2,4), cono de 14° | no | no |
| Grass / Snow | polvo verde / blanco | briznas / grumos | no | sí, 22 / 24 cm |
| Flesh | — | — | — | — (lo hace PS-04) |

El lado del quad del agujero es `HoleSize`; el núcleo oscuro tiene radio 0,14 del lado y el borde astillado 0,3: desde
la cámara de la estación (5,1 m, 1080 px) el agujero más chico (metal) tiene un núcleo de 13 px y un borde de 27 px.

## Escenario (loop de 6 s, tarima)

Fila de blancos frente a la cámara: panel de madera, panel de concreto, panel de tierra, una chapa en un poste y una
batea con agua, en x = -2,5 / -1,55 / -0,6 / 0,35 / 1,3 (ola 5: antes -2 / -1 / 0 / 1 / 2, con la batea debajo de la
ficha). La cámara está en (0,3; 1,6; -4,8) mirando a x = 0,3: la ficha, que se ubica a 28° a la derecha de la cámara,
queda a la derecha de la batea. Tres disparos a cada blanco, en orden, desde 0,5 / 1,5 / 2,5 / 3,5 / 4,5 s (separados
0,15 s; al agua 0,5 s: 4,5 / 5,0 / 5,5, para que el final de 5,8 s agarre la columna de gotas del último tiro en el
aire). Cada blanco tiene tres esferas chicas detrás de su cara en el MockWorld y el tiro pasa por el centro de una: el
impacto cae justo en la cara con la normal hacia la cámara (en el agua, hacia arriba).

Capturas (ola 5): **héroe a 3,9 s**, nueve agujeros en los paneles (madera con borde claro astillado, concreto con
grietas, tierra con borde marrón oscuro), tres en la chapa, las chispas del tercer tiro a la chapa (3,8 s) y un velo
ralo de la polvareda de la tierra (último tiro a 2,8 s: la nube va por el 79 % de su vida, alfa ~0,24; a 3,6 s todavía
tapaba el panel); **final a 5,8 s**, los doce agujeros y la columna de gotas del agua (0,2 a 1 m sobre la batea), a la
izquierda de la ficha.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada | VFX Graph con salidas Shader Graph + Shader Graph del agujero |
| Dinámico por código | Propiedades expuestas y evento `Impactar` desde la vista; agujeros por MaterialDriver |
| Trigonometría | Polar Coordinates y Sine (`EX-03_Agujero`) |
| Operaciones vectoriales | Distance (`EX-03_Agujero`, `EX-03_Particula`, `EX-03_Chispa`) |
| Subgraphs | No (salidas con Shader Graph propios sin subgraphs) |
| Sticky notes | Una por grupo en el VFX y en los tres Shader Graph |
| Assets propios | Sin texturas; mallas de la forja |

Diferencias con la ficha: una instancia del VFX por impacto (pool) en vez de un único VFX con atributos de evento
(`color`, `size`, `Chispas`): el color de un atributo de evento no llega a un Shader Graph, así que colores, cantidades y
velocidades van por propiedades expuestas de cada instancia.
