# sub25 · Civiles en el juego

## Qué quedó

| Nivel | De fábrica | Por qué |
|---|---|---|
| Operación (`SC_Operacion`) | ENCENDIDO | mediana +2 %, mismo resultado de partidas |
| Nivel 1 (`SC_Gameplay`) | ENCENDIDO | mediana +11 %, todas las partidas ganadas |
| Nivel 3 (`SC_Nivel3`) | APAGADO | mediana +29 % (tope del plan +15 %); además mueren 69 civiles en 18 partidas |

Opción: Configuraciones > Contenido > CIVILES EN NIVELES (clave `sp_civiles_niveles`). Prendida de fábrica; solo puebla
los niveles de la tabla `GenteDeNivel.DeFabrica`. Para medir: `-civiles` (los tres) y `-sinciviles`.

## Bala real

Un arma de un soldado -> `ProjectilePool` -> `Projectile` contra un civil: reacciona al disparo (`ShotFiredEvent`), la
primera bala lo hiere (34 de 60), la segunda lo mata, vivo frena la bala y muerto no. Los 120 tipos reciben el tiro al torso.
Pruebas `VIDA-CIV-BALA`, `VIDA-CIV-BALA-TIPOS` y `VIDA-CIV-OPCION`; las dos primeras fallan si se quita la suscripción a
`Projectile.ImpactoEnEscenario` (comprobado).

## Rendimiento (ms de simulación, 3 pasadas alternadas de 600 cuadros; mediana de las tres)

| escena | p50 sin | p50 con | dif | p95 sin | p95 con |
|---|---|---|---|---|---|
| gameplay | 5,47 | 6,07 | +11 % | 6,40 | 7,44 |
| operacion | 10,33 | 10,57 | +2 % | 14,03 | 15,07 |
| nivel3 | 4,61 | 5,96 | +29 % | 6,30 | 8,43 |

24 civiles (23 en Nivel 3). La medición es ruidosa (las pasadas de una misma variante se separan hasta casi un 50 %).
Operación con civiles tuvo una pasada con p95 18,5 ms (sin civiles, una con 17,7).
El cuadro suelto de ~180 ms de Operación aparece igual sin civiles (171 ms, mismo cuadro): no es de ellos.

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
