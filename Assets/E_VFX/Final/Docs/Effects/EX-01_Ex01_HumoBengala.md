# EX-01 · Humo de bengala (N° 24)

**Qué es.** La bengala de señal que marca el objetivo del bombardeo: una columna de humo de color que sube varios
metros y se inclina con el viento, chispas que saltan de la boca de la bengala y un resplandor que parpadea en la base,
con una luz chica. Descripción de ficha: "Humo de color que marca el objetivo del bombardeo."

## Cómo funciona

Grafo de partículas `VFXGraphs/EX-01_HumoBengala.vfx` (VFX Graph, tres sistemas en espacio local, evento `Encender`;
cada bengala es una instancia del pool ubicada en su posición):

| Grupo | Sistema (capacidad) | Qué hace |
|---|---|---|
| 1 · Humo | Humo (512) | Emisión continua `Densidad` (30/s con densidad 1; 0 apagada) en una esferita sobre la boca, velocidad inicial hacia arriba en un cono angosto, vida 4–7 s, tamaño 0,3–0,5 m. Gravity con `Viento` (viento + subida) y arrastre 1: la velocidad tiende a ese valor, así la columna sube y se inclina. Cada paso suma 0,0075 al tamaño (el humo se abre). Un plano de colisión hacia abajo en `AlturaTope` mata lo que lo pasa. Salida `VFX_Humo` con `ColorHumo` y `EdadHumo`. |
| 2 · Chispa | Chispa (64) | `TasaChispas` (60/s) puntos de 8–14 cm que saltan de la boca (vida 0,25–0,5 s), caen por gravedad y se estiran a lo largo de la velocidad. Salida `VFX_Chispa` aditiva con `ColorChispa`. |
| 3 · Resplandor | Resplandor (2) | Una partícula que nace con `Encender` y queda en la base (vida 600 s, `Reinit` la borra): Shader Graph propio `EX-01_Resplandor` con `Brillo`, que la vista hace parpadear. |

Shader Graph propio `Shaders/EX-01_Resplandor.shadergraph` (URP Unlit, transparente aditivo, Support VFX Graph):

| Grupo | Qué hace |
|---|---|
| 1 · Dirección del píxel | UV centradas de −1 a 1 y su dirección con Normalize. |
| 2 · Llama alargada | Dot Product de la dirección con el eje Y; el radio crece hacia arriba según `Estiramiento`; (1 − Length / radio)² es el núcleo de la llama. |
| 3 · Color y parpadeo | Núcleo por `Intensidad Brillo` tiñe `Color Particula`; el centro se acerca al blanco; alfa = forma saturada. |

Las salidas de humo y chispa usan los Shader Graph compartidos `VFX_Humo` y `VFX_Chispa`, armados con los subgraphs
`SGS_*` de la base (por eso el check de subgraphs es Sí sin que el efecto cree uno propio).

## Vista, controller y modelo

- Modelos: `SignalSmokeModel` (bengalas: id, duración, tope de 4) y `WindModel` (compartido; la estación suma su
  instalador porque el escenario cambia el viento). El viento llega como `WindCue` por el `WindCueController` compartido.
- Controller `Ex01_HumoBengalaController`: `SignalFlareStarted` → `SignalSmokeCue` activo (id, posición, color);
  `SignalFlareEnded` → el mismo cue inactivo. Recuerda posición y color porque el fin sólo trae el id; un fin desconocido
  o repetido no publica.
- Vista `Ex01_HumoBengalaView` (`Prefabs/Views/Ex01_HumoBengalaView.prefab`): escucha `SignalSmokeCue` y `WindCue`. Una
  bengala activa alquila un `SignalSmokeEmitterView` del pool (tope 4, recicla la más vieja) en la posición del cue, con
  el color de la tabla `SignalColor` → color de la config; la inactiva lo apaga. El viento va a todos los emisores vivos.
- Emisor `SignalSmokeEmitterView` (`Prefabs/Views/Ex01_HumoBengala_Emisor.prefab`): VFX + luz puntual chica. Fija
  colores, tope y viento; en el segundo Update envía `Encender` y prende la emisión (`Densidad`, `TasaChispas`). Con el
  reloj del ámbito hace parpadear `Brillo` y la luz. Al apagar: emisión en 0, el resplandor se apaga en 0,3 s, `EdadHumo`
  sube hasta 1 a lo largo de la vida del humo y el emisor vuelve al pool cuando ya no puede quedar humo (vida máxima +
  0,5 s). `OnReset` → `Reinit()`. Si el reloj del ámbito se queda quieto, pausa el VFX.
- Cálculos puros en `Ex01_HumoBengalaMath` (probados sin Unity): viento, fuerza del humo, color de chispa, parpadeo,
  edad del humo y desagote.
- Config `Data/ViewConfigs/Ex01_HumoBengalaViewConfig.asset`: colores por `SignalColor` (≤ 1,2, sin bloom), blancura de
  la chispa, emisión, densidad, vida del humo, subida, viento máximo, altura tope, luz y parpadeo, pool de emisores.
- Prefab reutilizable: `Prefabs/Views/Ex01_HumoBengalaView.prefab` (EC-01 lo usa por ruta); responde a bengalas en
  cualquier posición.

## Escenario (loop de 10 s, tarima)

Suelo de tierra, dos tubitos de bengala en el piso y una vara de 4 m con marcas por metro (la de 4 m en rojo). A 0,5 s
se enciende una bengala roja en "BengalaA" (6 s); a 3,0 s una verde en "BengalaB" (5 s), 1,9 m a la derecha. A 5,0 s
cambia el viento (hacia +X y un poco al fondo, 3 m/s, ráfagas 0,3): las dos columnas se inclinan. La roja se apaga a
6,5 s y la verde a 8,0 s; el humo que quedó termina de subir y se aclara. E o clic: una bengala amarilla o violeta entre
las dos. Captura a 4,5 s: columna roja de más de 4 m sobre A y columna verde de ~2,5 m sobre B, con chispas y resplandor
en las bases, todavía sin viento.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada | VFX Graph con salidas Shader Graph |
| Dinámico por código | Propiedades expuestas (`ColorHumo`, `Densidad`, `Viento`, `AlturaTope`, `EdadHumo`, `Brillo`...) y evento `Encender` desde la vista; luz que parpadea |
| Trigonometría | No (en los grafos) |
| Operaciones vectoriales | Normalize, Dot Product, Length (`EX-01_Resplandor`) |
| Subgraphs | En los Shader Graph de las salidas (`VFX_Humo`, `VFX_Chispa`) |
| Sticky notes | Una por grupo en el VFX y en el Shader Graph del resplandor |
| Assets propios | Sin texturas; mallas de la forja |

Diferencias con la ficha: una instancia del VFX por bengala (pool de 4) en vez de una sola con atributos de evento, porque
el color de evento no llega a un Shader Graph (`ColorHumo` es propiedad expuesta); el viento entra por la propiedad
`Viento` (no hay subgraph de bloque `VFXS_*` en la base).
