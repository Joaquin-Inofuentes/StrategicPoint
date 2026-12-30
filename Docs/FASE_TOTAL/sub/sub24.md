# sub24 · Catálogos Vida dentro del juego

## Qué quedó

| Contenido | De fábrica | Dónde | Opción en CONTENIDO |
|---|---|---|---|
| La Plaga (60 zombis) | ENCENDIDA | 7 capítulos de Sal Negra y 3 arenas, con familias propias por lugar (`S/Vida/Juego/RepartoDePlaga.cs`) | LA PLAGA EN SAL NEGRA |
| Fauna (catálogo de 354) | ENCENDIDA | Campaña, Operación, Dominio, Bruma y bandera (10 a 20 animales); capítulos 4-7 (4) y Playa (3) | FAUNA |
| Fauna en capítulos 1-3, Estación y Represa | APAGADA | mediana por encima de +15 % (tabla de abajo) | - |
| Civiles y soldados | no integrados | sus ramas no entraron en `claude/coord-total` | - |

Sin fauna: niveles de vehículos, MOBA, RTS, tutorial y ambiente.
La fauna es paisaje: sus cápsulas van apagadas, así ninguna consulta de física la ve (tampoco las que miran triggers, como el
apuntado o las órdenes), no está en `ActorRegistry` y no gasta azar del juego: no puede mover el balance (`TOT-VIDAJ-FAUNA-PAISAJE`;
es una garantía por construcción, no una serie de partidas en Play). En zombis el tiro del superviviente la hiere (cálculo propio).
No salen especies que cargan o atacan.

## Balance de La Plaga (10 semillas por lugar, mismas semillas)

| | sin Plaga | primer ajuste | valores finales (v2) |
|---|---|---|---|
| Capítulos terminados (de 70) | 70 | 70 | 70 |
| Caídas en capítulos | 148 | 264 | 210 |
| Derrotas en capítulos | 13 | 34 | 25 |
| Arenas que llegan a 10 olas (Estación/Playa/Represa) | 8/9/9 | 4/4/7 | 8/9/9 |

Valores finales (los del código y los de `sub24_balance.tsv`): tope 3, cada 24 s en olas y 45 s en capítulos, aguante x2,25,
prisa x1,2, 1 a la vez en el capítulo 1. Medido con los cuatro zombis ya rediseñados (commit `39b5d6fa`).
`sub24_balance_v1.tsv` es el primer ajuste. La medición es caótica: con 10 semillas, las caídas cambian ±20 % entre ajustes parecidos.

Banda jugable, exigida por `TOT-VIDAJ-PLAGA-BANDA`: los 70 capítulos terminan, ≤ 4 caídas y ≤ 0,5 derrotas por partida, y cada
arena llega a las 10 olas en 7 de 10 o más. El primer ajuste (4/4/7) no la cumplía. La banda es criterio de sub24.

## Rendimiento (ms de simulación, misma máquina, 3 pasadas alternadas de 300 cuadros)

Zombis y olas, con Plaga y fauna (4 / 3 animales) contra ambas apagadas:

| escena | p50 sin | p50 con | dif % | p95 con |
|---|---|---|---|---|
| zombi_n1 | 1.17 | 1.49 | +27 | 2.06 |
| zombi_n2 | 1.11 | 1.70 | +53 | 2.34 |
| zombi_n3 | 1.15 | 1.40 | +22 | 2.62 |
| zombi_n4 | 1.56 | 1.65 | +6 | 2.98 |
| zombi_n5 | 1.24 | 1.31 | +6 | 1.75 |
| zombi_n6 | 1.40 | 1.53 | +9 | 2.19 |
| zombi_n7 | 1.13 | 1.20 | +6 | 1.58 |
| olas_estacion | 1.23 | 1.44 | +17 | 2.21 |
| olas_playa | 1.07 | 1.13 | +6 | 1.74 |
| olas_represa | 1.01 | 1.19 | +18 | 1.64 |

Todas cumplen p95 ≤ 16 ms. En una pasada aparte, la Plaga sola quedó dentro del ruido; el costo es la fauna, que ahora avanza 1 de cada 4 cuadros lejos de la cámara.
La medición es ruidosa (±20 % en escenas de ~1 ms). Las otras 12 escenas, contra la base `a89ba8fc` (1 pasada de base contra 2 del cambio, con la fauna todavía más cara):
mediana entre -14 % y +10 %, p95 máximo 13,4 ms. Sin medir: el costo de dibujar (se mide sin gráficos).

## Fallos encontrados al encenderla (arreglados)

- `MissingReferenceException`: el nivel destruía un zombi de la Plaga con proyectiles o charcos todavía en vuelo.
- En red el cliente no veía los charcos ni las nubes; y la partida no era determinista (contadores de id sin reiniciar).
- Con el bestiario puesto en la campaña competían los dos catálogos: ahora la Plaga no se suma.
- Con dificultad adaptativa, la Plaga volvía injustas o inestables las olas (`TOT-DDA-JUSTA-OLAS`, `TOT-DDA-ESTABLE`): en la integración
  (`282cf6cf`) la Plaga no suma en olas cuando la adaptativa rige; en capítulos se espacia.

## Originalidad (A11-12)

ZOM-01 Alambiquero, ZOM-31 Molinete, ZOM-45 Cercador y ZOM-47 Surcador reemplazan las cuatro mecánicas calcadas; detalle en
`Docs/FASE_VIDA/zombis/fuentes.md`. Las tablas de rendimiento son anteriores a este cambio.

## Límites conocidos

- Sin grabar los clips `vida_plaga` y `vida_fauna` ni sus capturas. `atlas_60.jpg`, `video_60.mp4` y `play.tsv` de zombis ya tienen los nombres nuevos.
- Sin medir: civiles en los tres niveles. A11-14: `VIDA-ZOM-CONTRA` responde con el fusil real (34 cada 0,12 s, 0,4 s de reacción, aguante de partida); para pasar se bajó
  la vida de ZOM-37 y ZOM-24 a 110 y ZOM-25 pasó a `Alejarse`.
- A11-15, sin cumplir: el plan pide ≤ 3 materiales por tipo y los 60 usan más; 4 de 60 salen de 1200-3500 triángulos
  (`Docs/FASE_VIDA/zombis/plan_medido.tsv`). Los saltos de pose ≤ 20° y el efecto ±20 % tampoco se exigen.
- En el cliente de red se ven las áreas, pero no el velo de pantalla (ceguera, tinta) ni los proyectiles en vuelo de la Plaga.

## Archivos ajenos o compartidos tocados

| Archivo | Qué | Por qué |
|---|---|---|
| `S/UI/Modos/AjustesDeContenido.cs` | dos botones y sus dos filas | opciones pedidas |
| `S/Zombis/NivelZombi.cs`, `S/Zombis/Olas/ArenaDeOlas.cs` | `PlagaEnJuego.Enterrar` antes de destruir un especial | excepción de arriba |
| `S/Zombis/Red/ReplicaDeMundo.cs` | 2 líneas: escribir y leer las áreas | red |
| `S/Vida/Zombis/Controlador/*`, `S/Vida/Animales/Controlador/*` | encendido, reparto, red, fauna paisaje | la tarea |

## Pruebas

`TOT-VIDAJ-*` (5) en `S/Vida/Juego/Editor/`. Medición: `-executeMethod SP.EditorTools.ChecksCoherencia.MedirVidaJuego`.
