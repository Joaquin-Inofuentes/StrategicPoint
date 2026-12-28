# sub24 · Catálogos Vida dentro del juego

## Qué quedó

| Contenido | De fábrica | Dónde | Opción en CONTENIDO |
|---|---|---|---|
| La Plaga (60 zombis) | ENCENDIDA | 7 capítulos de Sal Negra y 3 arenas, con familias propias por lugar (`S/Vida/Juego/RepartoDePlaga.cs`) | LA PLAGA EN SAL NEGRA |
| Fauna (catálogo de 354) | ENCENDIDA | Campaña, Operación, Dominio, Bruma y bandera (10 a 20 animales); capítulos 4-7 (4) y Playa (3) | FAUNA |
| Fauna en capítulos 1-3, Estación y Represa | APAGADA | mediana por encima de +15 % (tabla de abajo) | - |
| Civiles y soldados | no integrados | sus ramas no entraron en `claude/coord-total` | - |

Sin fauna: niveles de vehículos, MOBA, RTS, tutorial y ambiente.
La fauna es paisaje: cápsulas trigger (no frenan balas, pasos ni visión). En campaña no se puede herir; en zombis el tiro del superviviente la hiere.
No salen especies que cargan o atacan.

## Balance de La Plaga (10 semillas por lugar, mismas semillas)

| | sin Plaga | primer ajuste | valores finales (v2) |
|---|---|---|---|
| Capítulos terminados (de 70) | 70 | 70 | 70 |
| Caídas en capítulos | 148 | 264 | 191 |
| Derrotas en capítulos | 13 | 34 | 21 |
| Arenas que llegan a 10 olas (Estación/Playa/Represa) | 8/9/9 | 4/4/7 | 8/9/10 |

Valores finales: tope 3, cada 18 s en olas y 45 s en capítulos, aguante x2,5, prisa x1,2, 1 a la vez en el capítulo 1.
Datos: `sub24_balance.tsv` (final) y `sub24_balance_v1.tsv` (primer ajuste). Se midió antes de los ajustes por bestiario y
dificultad adaptativa, que no cambian la partida de fábrica (los dos vienen apagados).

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
- Con dificultad adaptativa, la supervivencia del experto pasaba de 10/10 a 8/10: ahora la Plaga se espacia.

## Límites conocidos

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
