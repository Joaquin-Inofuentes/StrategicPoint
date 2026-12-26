# EX-04 · Estela de trazadoras (`Ex04_Trazadoras`, N° 27)

> "Estelas luminosas que muestran la trayectoria de los disparos."

## Qué es

Cada disparo deja un trazo luminoso que recorre su trayectoria: una cabeza casi blanca y caliente seguida de una cola
naranja que se apaga hacia atrás, con un parpadeo que corre a lo largo del trazo. Al llegar a la placa, la cola alcanza
a la cabeza en 0,05 s y el trazo desaparece. Es un Shader Graph Unlit aditivo (método de cursada) manejado por código.

## Cómo funciona

```
ShotFired (escenario) -> BallisticsModel (Hitscan, TracerEvery = 1) -> TracerSpawned
  -> Ex04_TrazadorasController -> TracerCue -> Ex04_TrazadorasView -> pool de TracerStreakView (MPB)
```

### Grafo `Shaders/EX-04_Trazadora.shadergraph` (URP Unlit, transparente aditivo, dos caras, sin sombras)

La malla `M_Trazadora` de la forja son dos cuadros cruzados de 6 cm de ancho y 1 m de largo sobre +Z, con el pivote en
la cola y `UV0.x` a lo largo (0 en la cola, 1 en la cabeza). El grafo usa **sólo nodos de cursada**.

| Grupo | Qué hace |
|---|---|
| 1 · Coordenadas del trazo | `UV` -> `Split`: R = a lo largo, G = a lo ancho. |
| 2 · Núcleo a lo ancho | `d = (v - 0,5)² · 4` (0 en el eje, 1 en el borde). Núcleo `1 - Smoothstep(0, Ancho Nucleo, d)` + halo `(1 - d)³ · Brillo Halo`, recortado. |
| 3 · Cola que se apaga y cabeza | Cola `Power(u, Caida Cola)`. Cabeza `Smoothstep(1 - Largo Cabeza / Largo, 1, u)`: como la vista estira la malla, la fracción se corrige con `Largo` (m) para que la cabeza mida siempre `Largo Cabeza` metros. |
| 4 · Parpadeo que avanza | `Simple Noise((u · Largo - Time · Velocidad Parpadeo + Semilla, Semilla), 6)` -> `Lerp(0,6, 1, ruido)`: manchas que viajan hacia la cola, distintas en cada trazo. |
| 5 · Salida aditiva | Color = `Lerp(Color Trazadora, Color Cabeza, cabeza)` (HDR, lo abre el bloom). Alfa = núcleo · perfil · parpadeo · Intensidad. |

Propiedades: Color Trazadora (`_ColorTrazadora`, HDR), Color Cabeza (`_ColorCabeza`, HDR), Ancho Nucleo
(`_AnchoNucleo`, 0,05..1, 0,35), Brillo Halo (`_BrilloHalo`, 0..1, 0,35), Caida Cola (`_CaidaCola`, 0,5..8, 2,5),
Velocidad Parpadeo (`_VelocidadParpadeo`, 0..80, 25), Largo Cabeza (`_LargoCabeza`, m, 0,3). Dinámicas (las escribe
la vista por MaterialPropertyBlock): **Largo** (`_Largo`, m), **Intensidad** (`_Intensidad`, 0..1), **Semilla**
(`_Semilla`). El largo además va por la escala Z del transform (la ficha pide "Largo por transform"); `_Largo` en el
shader se agregó para que la cabeza no se deforme al estirar.

### Controller (`Ex04_TrazadorasController`)

`TracerSpawned` -> `TracerCue` con el mismo origen y fin. La velocidad se multiplica por `SpeedScale` (1) y se acota a
`MaxSpeed` (1000 m/s); se descartan trazos de menos de `MinLengthMeters` (0,2 m) o sin velocidad.

### Vista

- `Ex04_TrazadorasView` (cues `TracerCue` y `ResetCue`): por cue alquila un `TracerStreakView` del pool del ámbito
  (precalentar 16, máximo 32, `DropNew`: con 32 activos el nuevo se descarta) en el origen, mirando al fin, y lo lanza
  con una semilla de `Context.Random`. Al reiniciar devuelve todos los trazos.
- `TracerStreakView` (`IPooledView`): con el reloj del ámbito, la cabeza avanza `velocidad · t` hasta el fin; mientras
  vuela, largo = `min(MaxLength, recorrido)`; al llegar, la cola alcanza a la cabeza en `TailRetractSeconds` y la
  intensidad cae a 0; entonces termina y el pool lo devuelve. La cinemática es una función pura
  (`TracerStreakView.Evaluate`) que prueban los tests de EditMode.

ViewConfig (`Ex04_TrazadorasViewConfig`): `Pool`, `MaxLength` (6 m por defecto; **2,5 m en la estación**: a la
velocidad de cámara lenta del showcase un trazo de 6 m se lee como un rayo continuo), `TailRetractSeconds` 0,05,
`WidthScale` 1,5 (9 cm), `MinVisibleLength`, `MinScaleLength`, `SeedRange`.

## Escenario y estación (tarima, loop 4 s, captura 1,6 s)

Carril de tiro en diagonal sobre la tarima: el arma (ancla "Boca") adelante a la izquierda y una placa de acero (ancla
"Placa", esfera de 0,6 m en el MockWorld) atrás a la derecha, frente a un parapeto de sacos: 6,8 m de carril que el
trazo cruza de lado a lado del cuadro. `BallisticsModel` va en Hitscan con `TracerEvery = 1` (copia propia del
instalador: `Data/Installers/Effects/Ex04_Trazadoras_Ballistics.asset`, alcance 30 m).

| Tiempo | Qué pasa |
|---|---|
| 0,30 – 0,62 | ráfaga 1: 5 disparos, uno cada 0,08 s, a 32 m/s (cada trazo tarda 0,21 s) |
| 1,40 – 1,72 | ráfaga 2 |
| **1,6** | **captura: tres trazos en vuelo a la vez** (cabezas a 6,4, 3,8 y 1,3 m del arma) |
| 2,50 – 2,82 | ráfaga 3; el último trazo se apaga a 3,1 s |
| 4,0 | reinicio |

La ficha no fija tiempos: la velocidad (cámara lenta) y los arranques de ráfaga se eligieron para que la captura
caiga en mitad de una ráfaga. La placa queda delante del punto de impacto (los impactos caen dentro de su espesor):
ningún trazo asoma detrás. E o clic dispara una ráfaga más (la estación no es interactiva en el catálogo).

## Cómo verlo

Fila EX, columna 4 (tecla 7 y flechas). Uno por uno: el carril cruza el cuadro de izquierda a derecha.

## Cumplimiento de la consigna

| Check | Declarado | Dónde |
|---|---|---|
| Método de cursada | Sí | Shader Graph URP Unlit transparente aditivo |
| Dinámico por código | Sí | `_Largo`, `_Intensidad`, `_Semilla` por MPB + escala Z del transform |
| Desplazamiento de vértices | No | Position sin conectar (el largo lo da el transform) |
| Trigonometría / vectores / subgraphs | No / No / No | sin esos nodos (todo el grafo es de cursada) |
| Sticky notes | Sí | una nota de más de 80 caracteres por grupo |
| Propiedades prolijas | Sí | nombres de la sección 11.3 |
| Assets propios | Sí | malla `M_Trazadora` de la forja, sin texturas |

## Tests

- EditMode (`Ex04_TrazadorasTests`): controller (datos, descartes, escala, defaults, baja), cinemática (la cabeza llega
  en distancia/velocidad con un cuadro de tolerancia, el largo es `min(MaxLength, recorrido)`, la cola se recoge y
  termina), escenario (15 disparos, última acción < 4 s) y escenario + BallisticsModel real: 15 trazadoras que terminan
  en el borde de la placa, tres en vuelo a 1,6 s y ninguna a 3,8 s.
- PlayMode (`Ex04_TrazadorasPlayTests`): los 6 casos estándar, eje del trazo a menos de 3 grados de la dirección, 100
  disparos con 32 activos como máximo y devolución al pool al terminar.
