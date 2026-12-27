# Dificultad adaptativa (S/Adaptativa)

Qué hace: estima cada 10 s cómo le va al jugador (vida, caídas, puntería, daño/min, botiquines, tiempo por ola o etapa, recursos) y mueve un nivel de -1 a +1. Una caída sigue pesando las evaluaciones siguientes (se va un 10 % por período).

| Palanca | Rango | Dónde actúa |
|---|---|---|
| Daño enemigo | x0,7 – x1,4 | campaña, Dominio, zombis, olas, MOBA |
| Cantidad (solo entre encuentros) | x0,75 – x1,15 | campaña, Dominio, zombis, olas |
| Ritmo | x0,8 – x1,1 | tandas, especiales, golpes, granadas, reacción (también bots rivales del MOBA) |
| Puntería | x0,8 – x1,1 | campaña, Dominio, MOBA |
| Ayuda (nunca baja de 1) | x1 – x1,35 | avisos, precios y curas en olas; caja de munición (50 % → 68 %) y curación del médico (41 → 55/s) en campaña; reaparición en MOBA |

Modos: campaña, zombis, olas, Dominio, MOBA y las tres misiones en vehículo (ahí el daño, el ritmo de tiro, la puntería y la duración del aviso enemigo). Interruptor: Configuraciones > DIFICULTAD ADAPTATIVA. **Viene APAGADA** (decisión del coordinador) mientras ACERCA, BANDA y JUSTA no pasen con datos reales; apagada o en batch todo vale x1. El mismo interruptor apaga el ajuste de daño del director (bug #240). Quien ya la había prendido la conserva.
Registro: línea `ADAPT` en el log y `Logs/adapt_<modo>.csv` (en el juego compilado, `persistentDataPath/Logs`).
Pruebas: `-coh TOT-DDA-` (unos 3–4 min). ACERCA, BANDA y JUSTA leen `dda_campana.tsv` y fallan si cambiaron las ganancias; la tabla de olas queda en `Logs/adapt_calibracion.txt`.

## Calibración en campaña y Dominio (la que juzgan ACERCA, BANDA y JUSTA)

180 partidas en Play con paso fijo: 3 encuentros × 3 bots × apagada/prendida × 10 semillas (100–109), dificultad Medio. Datos por partida en `dda_campana.tsv`; se repiten con `-executeMethod SP.EditorTools.CalibracionDeEncuentros.Correr` (unas 2 h). Los bots manejan toda la escuadra y sus parámetros se fijaron antes de la corrida completa. "Vida" = vida media de la escuadra al terminar.

| Bot | Error de puntería | Reacción | Cobertura |
|---|---|---|---|
| novato | 8° | 0,9 s | no |
| medio | 4° | 0,45 s | se agacha bajo fuego |
| experto | 1,5° | 0,2 s | se agacha y busca cobertura |

| Encuentro | Bot | Adaptativa | Vida (mín–máx) | Gana | En 35–75 % | Duración | Nivel final |
|---|---|---|---|---|---|---|---|
| Nivel 3 entero | novato | apagada | 0,49 (0,24–0,63) | 10/10 | 8/10 | 175 s | – |
| Nivel 3 entero | novato | prendida | 0,51 (0,37–0,63) | 10/10 | 10/10 | 180 s | -0,33 |
| Nivel 3 entero | medio | apagada | 0,79 (0,68–0,84) | 10/10 | 2/10 | 138 s | – |
| Nivel 3 entero | medio | prendida | 0,82 (0,78–0,93) | 10/10 | 0/10 | 140 s | 0,02 |
| Nivel 3 entero | experto | apagada | 0,92 (0,86–1,00) | 10/10 | 0/10 | 121 s | – |
| Nivel 3 entero | experto | prendida | 0,96 (0,87–1,00) | 10/10 | 0/10 | 121 s | 0,10 |
| Operación, resistir (150 s) | novato | apagada | 0,17 (0,00–0,78) | 7/10 | 1/10 | 133 s | – |
| Operación, resistir (150 s) | novato | prendida | 0,40 (0,00–1,00) | 7/10 | 2/10 | 130 s | -0,17 |
| Operación, resistir (150 s) | medio | apagada | 0,70 (0,47–1,00) | 10/10 | 6/10 | 150 s | – |
| Operación, resistir (150 s) | medio | prendida | 0,70 (0,27–0,95) | 10/10 | 4/10 | 150 s | -0,03 |
| Operación, resistir (150 s) | experto | apagada | 0,83 (0,65–0,99) | 10/10 | 3/10 | 150 s | – |
| Operación, resistir (150 s) | experto | prendida | 0,86 (0,71–0,99) | 10/10 | 2/10 | 150 s | 0,05 |
| Dominio (150 s) | novato | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 25 s | – |
| Dominio (150 s) | novato | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 28 s | -0,06 |
| Dominio (150 s) | medio | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 29 s | – |
| Dominio (150 s) | medio | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 26 s | -0,07 |
| Dominio (150 s) | experto | apagada | 0,07 (0,00–0,67) | 1/10 | 1/10 | 48 s | – |
| Dominio (150 s) | experto | prendida | 0,10 (0,00–0,67) | 2/10 | 1/10 | 52 s | -0,11 |

| Prueba | Nivel 3 | Operación | Dominio | Resultado |
|---|---|---|---|---|
| ACERCA (distancia novato–experto −40 %) | 0,43 → 0,45 | 0,66 → 0,46 (−31 %) | 0,07 → 0,10 | **FALLA** |
| BANDA (8/10 en 35–75 %, novato/medio/experto) | 10 / 0 / 0 | 2 / 4 / 2 | 0 / 0 / 1 | **FALLA** |
| JUSTA (el experto no pierde más de 10 puntos) | 100 → 100 % | 100 → 100 % | 10 → 20 % | pasa |

Qué se ve:
- Ayuda al que le cuesta: en Operación el novato pasa de 0,17 a 0,40 de vida media (gana 7/10 en los dos casos); en el Nivel 3 entra en banda 10/10 (8/10 apagada).
- Casi no aprieta al que le sobra: el experto termina el Nivel 3 con nivel medio +0,10 (máximo +0,18). No medí en campaña si con las palancas al máximo entraría en banda; en olas no entra.
- Dominio no sirve todavía para juzgar: la escuadra de bots cae entera en 25–52 s en 57 de 60 partidas. Con una evaluación cada 10 s y paso 0,06 el nivel apenas llega a −0,12. Es en parte una limitación de mis bots.
- Con 10 partidas el porcentaje de ACERCA es muy ruidoso: remuestreando las de Operación, la reducción va de −7 % a 64 % (intervalo del 90 %).

Condiciones de la medición: en el Nivel 3 el blindado es invulnerable y avanza solo, y un bot trabado 6 s salta 4 m. Se midió **antes** de traer el MOBA nuevo (no afecta a estos tres encuentros).

## Umbrales: propuesta para aprobar (no aplicada)

Las pruebas siguen con los umbrales del plan y en rojo.

**Por qué el del plan no sale:** pide que los tres bots terminen entre 35 % y 75 %, pero con la adaptativa apagada el experto ya termina en 0,92 (Nivel 3) y 0,83 (Operación), y las palancas suben poco. En Dominio los tres terminan cerca de 0.

| Prueba | Umbral propuesto | Medido | ¿Pasaría? |
|---|---|---|---|
| BANDA | Nivel 3: novato 8/10 en 35–75 % | 10/10 | sí |
| BANDA | Nivel 3 y Operación, todos los bots: la vida media prendida no queda más de 0,10 por debajo de apagada | peor caso 0,00 | sí |
| ACERCA | Operación: la distancia baja 25 % | 31 % | sí |
| ACERCA | Nivel 3: la distancia no crece más de 0,05 | +0,02 | sí |
| JUSTA | sin cambios | | sí |
| Dominio | solo JUSTA hasta que los bots sobrevivan más de 60 s | | |

Cuidado: estos números se eligieron **después** de ver los datos, así que describen lo que el sistema hace hoy, no una meta independiente. No piden que el experto sienta más dificultad. Si eso es requisito, hace falta trabajo de diseño (palancas hacia arriba más fuertes o en más lugares), no otro umbral.

## Olas (informativo, sin prueba de banda)

Encuentro: supervivencia en la estación de servicio, 12 olas, cuatro bots de la misma habilidad, 10 semillas (100–109), dt 0,05 s. Los bots se fijaron mirando solo partidas con la adaptativa apagada.

| Bot | Error de puntería | Reacción | Empujones/s | Retrocede a | Se cura bajo |
|---|---|---|---|---|---|
| novato | 7° | 0,9 s | 0,5 | no | 25 |
| medio | 3,5° | 0,4 s | 3 | no | 50 |
| experto | 1,5° | 0,2 s | 6 | 1,6 m | 60 |

"Vida" = vida media de la escuadra al terminar cada ola (antes de la cura), con 0 en la ola perdida, promediada por partida y sobre las 10 partidas.

| Bot | Adaptativa | Vida | Olas | Gana | En 35–75 % | Nivel final | Cambios de sentido/min (máx.) |
|---|---|---|---|---|---|---|---|
| novato | apagada | 0,76 | 7,7 | 0/10 | 5/10 | – | – |
| novato | prendida | 0,73 | 7,6 | 0/10 | 6/10 | +0,05 | 2 |
| medio | prendida | 0,88 | 8,7 | 0/10 | 0/10 | +0,83 | 1 |
| experto | apagada | 0,99 | 12,0 | 10/10 | 0/10 | – | – |
| experto | prendida | 0,97 | 12,0 | 10/10 | 0/10 | +0,89 | 1 |

(La prueba no juega al medio con la adaptativa apagada: ningún criterio lo pide.)

En olas la distancia novato–experto fue 0,236 → 0,243 y en banda 6/10, 0/10, 0/10. `TOT-DDA-ESTABLE` sí corre sobre olas (≤ 2 cambios de sentido/min; medido máx. 2).

### Techo de las palancas en olas

Palancas fijas, 5 partidas, antes de recortar los topes:

| Daño / cantidad / ritmo | Vida experto | Gana | Vida medio | Gana |
|---|---|---|---|---|
| x1,6 / x1,25 / x1,2 | 0,95 | 4/5 | 0,88 | 0/5 |
| x2,2 / x1,5 / x1,4 | 0,90 | 0/5 | 0,86 | 0/5 |
| x3 / x1,75 / x1,6 | 0,89 | 0/5 | 0,83 | 0/5 |

La vida al terminar una ola es alta por diseño: cura entre olas, los caídos vuelven, y la derrota llega en cadena dentro de una ola.

### Qué se ajustó y qué se cedió

Antes: daño hasta x1,6, cantidad x1,25, ritmo y puntería x1,2, vida buscada 0,6, histéresis 0,08, sin memoria de caídas. Con eso: al novato se le **subía** el nivel (+0,47) y jugaba 6,6 olas en vez de 7,7; el experto pasaba de ganar 10/10 a 8/10; el novato cambiaba de sentido 3 veces/min.
Ahora: tabla de arriba, vida buscada 0,8, histéresis 0,12 (no frena la ayuda al llegar al tope) y memoria de caídas. El costo: el novato queda en banda 6/10 y no 9/10 (antes entraba porque se lo castigaba).

## Ola de ±12 % del daño

No cuenta como cambio de sentido de una palanca: no la decide el controlador ni depende del jugador (pedido del bug #240). Medido (`TOT-DDA-OLA`): va de x0,88 a x1,12, promedia x1,0000 y cambia de sentido 5,45 veces por minuto; si contara, ESTABLE fallaría siempre. En escaramuzas de campaña de 420 s (3 semillas, con y sin ola) el controlador hizo como mucho 1 cambio de sentido por minuto. Solo afecta al daño en la campaña; en batch la ola queda en x1 para que las pruebas no dependan del reloj del Editor.

## Límites

- La calibración es con bots, no con personas, y cubre Nivel 3, una fase de Operación, Dominio y olas. Zombis por capítulos, MOBA y el resto de la campaña solo comprueban que se registra y que las palancas actúan, no que el equilibrio sea el buscado. Puntería no tiene efecto en infectados.
- La escaramuza de campaña de las pruebas es una arena de prueba con la simulación y las reglas de la partida, no un nivel real; la vida media va de 49 % a 100 % según la semilla.
- "Entre encuentros" = 8 s sin recibir daño, sin pegar y sin disparar el soldado manejado (los compañeros no cuentan).
- El medidor avanza por `Update` en el juego (y por `Paso` en las pruebas): no está enganchado a `WorldSimulationDriver`.
- Falta probar en partida real.

## Qué pruebas son de juego y cuáles de modelo

- **De juego:** ACERCA, BANDA, JUSTA (sobre la tabla de campaña y Dominio), ESTABLE (olas reales), MODOS, APAGADA-PARTIDA, OLA, AYUDA-CAMPANA, MOBA.
- **De modelo o unitarias** (controlador contra un jugador sintético o falso): CONVERGE, CAMBIO, APAGADA, CALMA.
