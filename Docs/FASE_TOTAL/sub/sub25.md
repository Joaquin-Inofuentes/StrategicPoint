# sub25 · Civiles en el juego

## `VIDA-CIV-EMPEORA` corregida (autorizado por el coordinador)

- **Antes medía:** pares con/sin y, además, UNA pasada de la tabla versionada contra una referencia tomada en otro arranque
  (la de Operación, encima, medida sin civiles).
- **Ahora mide:** pares alternados con/sin de un mismo arranque (mediana +15 % como mucho; p95, mediana de las pasadas, 16 ms) y
  p95 16 ms en la fila de la tabla. Además falla si `Scripts/Vida/Civiles` cambió después del commit que midieron los pares, o si
  hay menos de 6 pares por nivel encendido. Umbrales sin cambios.
- **Por qué no es más débil en lo que importa:** la condición quitada se ponía roja donde nada había cambiado (Gameplay, 3,78
  contra 3,70), por ruido entre arranques de 1,03 a 1,3x. La deriva de la tabla la cubre `TOT-REN-MEDIANA-VERSIONADA`, y los
  pares ya no pueden quedar viejos sin que se note.

Pares vigentes (`sub25_datos/rendimiento_pares.tsv`, commit `e3cce92a`, 6 por nivel; vueltos a medir por la unificación porque el oído de los civiles pasó a `Oido.Llega`):

| escena | p50 sin | p50 con | p95 sin | p95 con |
|---|---|---|---|---|
| gameplay (24) | 3,59 | 3,67 | 4,60 | 4,95 |
| operacion (12) | 8,14 | 6,93 | 13,23 | 11,18 |

Pares anteriores (commit `b62b699b`, arranque `2eba3b19`):

| escena | p50 sin | p50 con | p95 sin | p95 con |
|---|---|---|---|---|
| gameplay (24) | 3,22 | 3,15 | 3,94 | 3,82 |
| operacion (12) | 8,39 | 7,56 | 12,61 | 11,45 |

**Puede fallar (comprobado):** con 0,15 ms de espera plantada por civil y cuadro, medido igual
(`sub25_datos/pares_plantado.tsv`), da roja en Gameplay (7,25 contra 3,22 ms). También da roja si cambia un archivo de civiles
o si hay 5 pares.

**Límite importante:** ese mismo costo plantado NO se ve en Operación (8,04 contra 8,39 ms). Lo más probable es que durante la
medición haya pocos civiles activos ahí (solo se activan a menos de 150 m de la cámara; no los conté), así que ni esta prueba ni
las cifras de Operación dicen cuánto cuestan cuando el jugador los tiene delante.

## Operación con 12 civiles (vigente)

Con 24, la tabla re-medida por sub06 dio 5,87 ms contra 5,09 de referencia (+15,3 %, tope 15). Ahora Operación pone 12
(`GenteDeNivel.CuantosEn`); los demás niveles siguen con 24. 6 pares alternados en esta máquina:

| operacion | sin | con 12 |
|---|---|---|
| p50 mediano (ms) | 5,42 | 5,27 |
| p50 de cada pasada | 5,74 5,76 5,52 5,18 5,13 5,32 | 5,05 5,48 5,57 5,92 4,74 4,88 |
| p95 mediano (ms) | 8,17 | 7,80 |

La diferencia (-3 %) es ruido: dice que 12 no se distinguen de cero, no que abaraten. No medí 24 contra 12 en esta máquina.
La prueba y sus umbrales no cambiaron. `VIDA-CIV-EMPEORA` compara contra la fila de la tabla, así que sigue roja hasta que
sub06 re-mida la fila de Operación con 12.

## Estado final (sobre `911e1210`): Operación y Nivel 1 ENCENDIDOS, Nivel 3 apagado

El coordinador pidió volver a encender Operación con la tabla re-medida por sub06. Aviso sobre ese dato: la fila de Operación
de la tabla (p50 5,09, p95 8,48) se midió en `22b9fd67`, donde los civiles de Operación estaban apagados de fábrica: es una
medida **sin** civiles. Por eso volví a medir los pares (`sub25_datos/rendimiento_pares_911e1210.tsv`, 3 alternados):

| escena | p50 sin | p50 con | p95 sin (tres pasadas) | p95 con (tres pasadas) |
|---|---|---|---|---|
| operacion | 10,16 | 8,19 | 20,0 / 16,6 / 14,8 | 12,9 / 13,3 / 18,9 |
| gameplay | 3,85 | 3,85 | 5,5 / 7,5 / 5,4 | 4,9 / 5,1 / 6,1 |

Con civiles no se ve costo por encima del ruido (que en esta máquina es grande: Operación pasa 16 ms en alguna pasada con y sin).

Cambios en las pruebas. `VIDA-CIV-EMPEORA` antes: pares viejos, **máximo** p95 con civiles y fila contra la mediana de esos
pares. Ahora: pares nuevos, **mediana** de los p95 (una pasada suelta mide la máquina: sin civiles llega a 20,0), tope de 16 ms
además sobre la fila versionada, y la fila contra una copia de referencia corrigiendo la velocidad de la máquina. Es más estricta
con la tabla (la referencia de Operación es sin civiles) y **más floja en un punto**: una pasada suelta sobre 16 ms en los pares
ya no la pone roja. `VIDA-CIV-OPCION` además exige la fila de cada nivel encendido bajo 16 ms.

Lo que sigue es la historia anterior.

## Qué quedó (remedido sobre `29d7fddc`, base unificada)

| Nivel | De fábrica | Por qué |
|---|---|---|
| Nivel 1 (`SC_Gameplay`) | ENCENDIDO | mediana +13,9 % (tope 15, poco margen), p95 hasta 9,07 ms |
| Operación (`SC_Operacion`) | APAGADO | p95 17,4 / 17,5 / 21,1 ms con civiles (tope 16). Sin civiles también pasa: 20,4 / 16,7 / 16,8 |
| Nivel 3 (`SC_Nivel3`) | APAGADO | mediana +29 % (medido antes de la unificación); además mueren 69 civiles en 18 partidas |

### Rendimiento sobre `29d7fddc` (3 pares alternados; mediana de cada variante)

| escena | p50 sin | p50 con | dif | p95 sin | p95 con |
|---|---|---|---|---|---|
| gameplay | 6,47 | 7,37 | +13,9 % | 8,39 | 8,91 |
| operacion | 11,38 | 12,15 | +6,8 % | 16,77 | 17,51 |

Filas por pasada en `sub25_datos/rendimiento_unificada.tsv`. En `rendimiento_medicion.tsv` quedaron las medianas del estado de
fábrica. La de Operación (p95 16,77, sin civiles) deja `TOT-REN-OPERACION` en rojo: es de esta máquina, que es más lenta que la
de las otras filas; conviene que la remida sub06 en la suya. Apagar los civiles no baja Operación del tope.

`VIDA-CIV-EMPEORA` falla si un nivel encendido no tiene su par medido, si pasa de +15 % o de 16 ms de p95, o si una remedición
de su fila sube más de 15 % sobre la mediana anotada acá. Al remedir en una máquina más lenta hay que rehacer los pares.
El balance de abajo se midió antes de la unificación y no se repitió.

Opción: Configuraciones > Contenido > CIVILES EN NIVELES (clave `sp_civiles_niveles`). Prendida de fábrica; solo puebla
los niveles de la tabla `GenteDeNivel.DeFabrica`. Para medir: `-civiles` (los tres) y `-sinciviles`.

## Bala real

Un arma de un soldado -> `ProjectilePool` -> `Projectile` contra un civil: reacciona al disparo (`ShotFiredEvent`), la
primera bala lo hiere (34 de 60), la segunda lo mata, vivo frena la bala y muerto no. Los 120 tipos reciben el tiro al torso.
Pruebas `VIDA-CIV-BALA`, `VIDA-CIV-BALA-TIPOS` y `VIDA-CIV-OPCION`; las dos primeras fallan si se quita la suscripción a
`Projectile.ImpactoEnEscenario` (comprobado).

## Rendimiento antes de la unificación (ms de simulación, 3 pasadas alternadas de 600 cuadros; mediana de las tres)

| escena | p50 sin | p50 con | dif | p95 sin | p95 con |
|---|---|---|---|---|---|
| gameplay | 5,47 | 6,07 | +11 % | 6,40 | 7,44 |
| operacion | 10,33 | 10,57 | +2 % | 14,03 | 15,07 |
| nivel3 | 4,61 | 5,96 | +29 % | 6,30 | 8,43 |

24 civiles (23 en Nivel 3). La medición es ruidosa (las pasadas de una misma variante se separan hasta casi un 50 %).
Operación con civiles tuvo una pasada con p95 18,5 ms (sin civiles, una con 17,7).
Cuadro máximo en esas pasadas (la tabla de `sub25_datos/rendimiento.tsv`): sin civiles 35 / 35 / 57 ms, con civiles
173 / 182 / 49 ms. Una corrida aparte con `-picos`, **sin** civiles y no versionada, tuvo un cuadro de 171 ms. Antes esta nota
decía que el pico "aparece igual sin civiles": era más de lo que muestran los datos versionados. Sobre la base unificada
(abajo) el máximo de Operación queda entre 48 y 58 ms, con y sin civiles.

## Balance (antes y después, mismas semillas)

Nivel 3 y Operación: `CalibracionDeEncuentros`, 3 bots x 6 semillas (100-105), dificultad adaptativa apagada.

| nivel | sin civiles | con civiles |
|---|---|---|
| Nivel 3, victorias de 18 (novato/medio/experto) | 8 (0/2/6) | 10 (0/4/6) |
| Operación, victorias de 18 | 16 (4/6/6) | 16 (4/6/6) |
| Operación, vida final media (medio) | 0,44 | 0,68 |
| Civiles muertos en 18 partidas (Nivel 3 / Operación) | - | 69 / 0 |

Nivel 1: `PilotoDeNiveles`, 3 partidas por variante, sin semilla y con escuadra invulnerable.
Las 6 terminan en victoria; duración mediana 244 s sin civiles y 273 s con (rangos 223-293 y 244-279: se pisan).
Muertos civiles: 1 en 3 partidas. Datos en `sub25_datos/`.

## Qué no pude comprobar

- El costo de dibujar: todo se midió sin gráficos, y cada civil son varias mallas.
- La dificultad del Nivel 1: el piloto no puede morir. Tampoco que un civil no confunda con el civil de la misión.
- Ruido del balance: no repetí la misma semilla sin civiles; con 18 partidas, 8 contra 10 no es concluyente.
- En Operación ningún civil murió: se reparten por toda la ciudad y quizá casi no cruzan el combate.
- Cómo se ve: la bala contra un civil deja la marca y el sonido de impacto contra tierra, no sangre
  (está en `Combat/Projectile.cs`, fuera de mis archivos).
- Proyectiles explosivos (cañón, cohete) no dañan civiles: solo balas y granadas.
- Cooperativo en red: los civiles no se replican (solo afecta a zombis, donde no entran).
- El texto del botón no tiene traducción, igual que las otras filas de Contenido.

## Portón (`porton.sh sub25b --rapido`)

0 errores CS, suite OK, coherencia 499 comprobaciones con 13 fallas (34 lentas salteadas), sin archivos nuevos en el repo.
11 son las conocidas de `linea_base.tsv`. Las 2 que no están listadas miden tiempo y **fallan también en la base**
(`claude/coord-total` sin estos cambios, corridas solas en esta máquina):

| prueba | tope | con estos cambios | base |
|---|---|---|---|
| `MIL-PRE-COSTO` (armar, mediana) | 2 ms | 2,33 / 3,46 ms | 3,10 ms |
| `TOT-AMB-COSTO-OLEADA` (tornado, mediana de p95) | 0,3 ms | 0,378 / 0,328 ms | 0,308 ms |

No las agregué a la línea base: no son mías.

## Portón tras la vuelta sobre `29d7fddc` (`porton.sh sub25c --rapido`)

0 errores CS, suite OK, coherencia 556 comprobaciones con 9 fallas (35 lentas salteadas), sin archivos nuevos. Las `VIDA-CIV-*`
pasan. No listadas en `linea_base.tsv`: `TOT-REN-OPERACION` (p95 16,77 ms sin civiles, la fila que remedí en esta máquina),
`MIL-PRE-COSTO` (2,32 ms, tope 2) y `TOT-AMB-COSTO-OLEADA`; las dos últimas ya fallaban acá sin mis cambios.

## A13-09 (`porton.sh sub25d --rapido`)

- Las pruebas de bala devuelven las suscripciones del `EventBus` como estaban (`VIDA-CIV-BUS`).
- El mínimo de 8 civiles entra en el tope de 60: con civiles de nivel presentes, el ambiente activa hasta 52 (`VIDA-CIV-TOPE`).
  De fábrica solo cambia algo si se prenden civiles en un nivel que además tenga ambiente (Operación está apagada).
- Las dos pruebas nuevas fallan si se quita su arreglo (comprobado).
- Portón: 0 errores CS, suite OK, 558 comprobaciones con 7 fallas, sin archivos nuevos. La única no listada es
  `TOT-REN-OPERACION` (la fila de Operación que el coordinador deja afuera hasta que la remida sub06).

### Portón de esta vuelta (`porton.sh sub25f --rapido`, antes de este apartado de la nota)

0 errores CS, suite OK, 576 comprobaciones con 19 fallas (35 lentas salteadas), sin archivos nuevos. `VIDA-CIV-*` pasan y
`TOT-REN-OPERACION` ya no falla. No listadas en `linea_base.tsv`: `MIL-PRE-COSTO` (2,23 ms sola, tope 2) y `VIDA-ZOM-COSTO`
(armar 3,32 ms en el portón y 4,92 sola, tope 3). Miden tiempo de armado en catálogos que no toqué; no las corrí en la base.

### Portón con 12 civiles en Operación (`porton.sh sub25h --rapido`)

PORTON OK: 0 errores CS, suite OK, 579 comprobaciones con 18 fallas, todas en `linea_base.tsv` (entre ellas
`VIDA-CIV-EMPEORA`, a la espera de la fila re-medida), sin archivos nuevos.
