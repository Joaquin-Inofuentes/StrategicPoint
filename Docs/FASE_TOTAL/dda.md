# Dificultad adaptativa (S/Adaptativa)

Qué hace: estima cada 10 s cómo le va al jugador (vida, caídas, puntería, daño/min, botiquines, tiempo por ola o etapa, recursos) y mueve un nivel de -1 a +1. Una caída sigue pesando las evaluaciones siguientes (se va un 10 % por período).

| Palanca | Rango | Dónde actúa |
|---|---|---|
| Daño enemigo | x0,6 – x1,25 | campaña, Dominio, zombis, olas, MOBA |
| Cantidad (solo entre encuentros) | x0,75 – x1,1 | campaña, Dominio, zombis, olas |
| Ritmo | x0,7 – x1,1 | tandas, especiales, golpes, granadas, reacción (también bots rivales del MOBA) |
| Puntería | x0,65 – x1,1 | campaña, Dominio, MOBA |
| Ayuda (nunca baja de 1) | x1 – x1,6 | avisos, precios y curas en olas; caja de munición y curación del médico en campaña; reaparición en MOBA |

Además, en campaña y Dominio:
- **Reposición de la escuadra** (`ReposicionDeCampana`): por debajo de nivel −0,12 el médico repone a los que siguen en pie, entera desde −0,4: 5 % de la vida por segundo sin recibir golpes durante 4 s y 2 % bajo fuego, nunca por encima del 65 % ni levantando caídos.
- En los asaltos de Nivel 3 (`Niveles/Asalto.cs`) la palanca de cantidad cambia cuántos salen por oleada.
- **Aviso en pantalla** al cambiar de postura: «te estamos ayudando», «ajuste normal», «vas sobrado, sube la presión». El interruptor está en Configuraciones > CONTENIDO.

Cómo se mueve el nivel:
- Baja hasta 0,15 por evaluación; sube hasta 0,03 (la mitad).
- Solo sube por encima de cero tras dos evaluaciones seguidas de respiro (sin caídas, daño ≤ 0,6 vidas/min, vida ≥ 0,75).
- Una caída o daño > 1,2 vidas/min borra la dificultad extra acumulada.
- Con el jugador en apuros (una caída o 0,35 vidas de daño) evalúa a los 4 s sin esperar los 10.
- El nivel se conserva entre escenas de la misma familia (capítulos de una campaña). `t=` de `ADAPT` es tiempo de juego.

Modos: campaña, zombis, olas, Dominio, MOBA y las tres misiones en vehículo (ahí el daño, el ritmo de tiro, la puntería y la duración del aviso enemigo). Interruptor: Configuraciones > DIFICULTAD ADAPTATIVA. **Viene APAGADA** (decisión del coordinador) mientras ACERCA, BANDA y JUSTA no pasen con datos reales; apagada o en batch todo vale x1. El mismo interruptor apaga el ajuste de daño del director (bug #240). Quien ya la había prendido la conserva.
Registro: línea `ADAPT` en el log y `Logs/adapt_<modo>.csv` (en el juego compilado, `persistentDataPath/Logs`).
Pruebas: `-coh TOT-DDA-` (unos 3–4 min). ACERCA, BANDA y JUSTA leen `dda_campana.tsv` y fallan si cambiaron las ganancias; la tabla de olas queda en `Logs/adapt_calibracion.txt`.

## Calibración en campaña y Dominio (la que juzgan ACERCA, BANDA y JUSTA)

180 partidas en Play con paso fijo: 3 encuentros × 3 bots × apagada/prendida × 10 semillas (100–109), sobre `claude/coord-total` 7f3a03f2. Datos por partida en `dda_campana.tsv`. **Cada combinación (encuentro, bot, adaptativa) corre en su propio proceso de Unity** (`-encuentro`, `-calbot`, `-solo`), con `-topenivel 900` (antes 420) y las preferencias fijadas de fábrica (campaña FACIL, Dominio MEDIO). Unas 3 h. Los bots manejan toda la escuadra. "Vida" = vida media de la escuadra al terminar.

| Bot | Error de puntería | Reacción | Cobertura |
|---|---|---|---|
| novato | 8° | 0,9 s | no |
| medio | 4° | 0,45 s | se agacha bajo fuego |
| experto | 1,5° | 0,2 s | se agacha y busca cobertura |

| Encuentro | Bot | Adaptativa | Vida (mín–máx) | Gana | En 35–75 % | Duración | Nivel final |
|---|---|---|---|---|---|---|---|
| Nivel 3 entero | novato | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 225 s | – |
| Nivel 3 entero | novato | prendida | 0,42 (0,22–0,49) | 9/10 | 9/10 | 794 s | -0,96 |
| Nivel 3 entero | medio | apagada | 0,10 (0,00–0,50) | 4/10 | 1/10 | 344 s | – |
| Nivel 3 entero | medio | prendida | 0,67 (0,45–0,88) | 10/10 | 5/10 | 369 s | -0,30 |
| Nivel 3 entero | experto | apagada | 0,64 (0,32–0,91) | 10/10 | 6/10 | 307 s | – |
| Nivel 3 entero | experto | prendida | 0,76 (0,47–0,97) | 10/10 | 4/10 | 312 s | -0,10 |
| Operación, resistir (150 s) | novato | apagada | 0,20 (0,00–0,89) | 6/10 | 1/10 | 131 s | – |
| Operación, resistir (150 s) | novato | prendida | 0,45 (0,41–0,56) | 10/10 | 10/10 | 150 s | -0,29 |
| Operación, resistir (150 s) | medio | apagada | 0,65 (0,22–0,97) | 10/10 | 5/10 | 150 s | – |
| Operación, resistir (150 s) | medio | prendida | 0,52 (0,20–0,93) | 10/10 | 6/10 | 150 s | -0,27 |
| Operación, resistir (150 s) | experto | apagada | 0,79 (0,40–0,98) | 10/10 | 4/10 | 150 s | – |
| Operación, resistir (150 s) | experto | prendida | 0,66 (0,46–0,76) | 10/10 | 6/10 | 150 s | -0,07 |
| Dominio (150 s) | novato | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 25 s | – |
| Dominio (150 s) | novato | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 31 s | -0,24 |
| Dominio (150 s) | medio | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 28 s | – |
| Dominio (150 s) | medio | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 26 s | -0,28 |
| Dominio (150 s) | experto | apagada | 0,10 (0,00–0,67) | 2/10 | 1/10 | 55 s | – |
| Dominio (150 s) | experto | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 37 s | -0,27 |

| Prueba | Nivel 3 | Operación | Dominio | Resultado |
|---|---|---|---|---|
| ACERCA (distancia novato–experto −40 %) | 0,64 → 0,34 (−47 %) | 0,59 → 0,21 (−65 %) | 0,10 → 0,00 | pasa (en Dominio, de forma vacía) |
| BANDA (8/10 en 35–75 %, novato/medio/experto) | 9 / 5 / 4 | 10 / 6 / 6 | 0 / 0 / 0 | **FALLA** |
| JUSTA (el experto no pierde más de 10 puntos) | 100 → 100 % | 100 → 100 % | 20 → 0 % | **FALLA** (Dominio) |

Lo que falta para prenderla de fábrica:
- BANDA: el medio de Nivel 3 (5/10) y el experto de Nivel 3 (4/10) terminan por encima de 75 %; el medio y el experto de Operación quedan en 6/10. Dominio queda en 0/10: la escuadra de bots cae entera en menos de 60 s y el nivel no llega a pesar.
- JUSTA en Dominio: el experto pasa de ganar 2/10 a 0/10. Con tan pocas victorias no distingo ruido de efecto, pero el criterio no se cumple.
- El objetivo de la vuelta (novato de Nivel 3 y Operación en la banda) sí: 9/10 y 10/10.

**Ruido de medición:** la misma semilla con el mismo código no da el mismo resultado (tres partidas del experto en Nivel 3 repetidas: 0,76/0,92/0,81 y 0,72/0,83/0,65), y dentro de una tanda con todo mezclado salió 0,56/0,40/0,34. No aislé la causa. Por eso cada combinación corre aparte, y las tablas anteriores (una sola tanda mezclada) no son comparables con esta. Con 10 partidas por celda, diferencias de ±2 en la banda pueden ser ruido. Las ganancias se ajustaron mirando estas mismas semillas, así que el resultado puede ser optimista.

## Preferencias del Editor y el calibrador (revisión por la regresión de Nivel 3)

Volcado de `~/.config/unity3d/JOACO/Strategic Point/prefs` después de la tercera vuelta, solo lo que cambia el juego: `sp_dificultad_v2`=0 (FACIL, la de fábrica), `sp_dominio_dificultad`=1 (MEDIO), `sp_dificultad_adaptativa`=0, `sp_goap`=1. No hay claves de clima, tormenta, bestiario, daño ni meta/minutos de Dominio (valen las de fábrica).

Fallo del calibrador en las corridas anteriores: fijaba la dificultad de Dominio pero **no la global** (`sp_dificultad_v2`), la que usan Nivel 3 y Operación; la frase «dificultad Medio» de arriba solo vale para Dominio. El log de la última tanda dice FACIL. El de la primera no se conservó, así que no sé con cuál corrió. Además, al salir guardaba la adaptativa en 1 si no había clave. Ahora borra (= fábrica) todo lo que cambia el juego antes de jugar, lo restaura al salir y escribe los valores en el log. Si la corrida se corta, no restaura.

El tornado de Nivel 3 (8d5c4b1a) no existía en el código de la primera corrida.

### Regresión de Nivel 3: la línea base de la primera corrida no se reproduce

Novato, Nivel 3, adaptativa apagada, semillas 100–109, FACIL:

| Código | Condición | Gana | Vida media |
|---|---|---|---|
| primera corrida (tabla versionada en d964e168) | como se corrió entonces | 10/10 | 0,49 |
| d964e168, repetido hoy | tal cual | 0/10 | 0,025 |
| d964e168, repetido hoy | `-goapoff` | 0/10 | 0,09 |
| 3ae21ef4 + coord-total 29ab99ee | preferencias de fábrica fijadas | 0/10 | 0,00 |
| ídem | además `-ambclima no` | 0/10 | 0,00 |

Con el mismo código de entonces tampoco gana, así que los cambios posteriores y el tornado no explican la diferencia. Supongo que hubo algo del entorno que no quedó registrado (una preferencia del Editor u otra cosa); no lo encontré. No hay, por lo tanto, evidencia de una regresión del juego en Nivel 3 medida con este bot, ni de lo contrario. Experto en Dominio con fábrica fijada: 2/10, vida 0,05 (primera corrida 1/10, 0,07).

## Olas

Encuentro: supervivencia en la estación de servicio, 12 olas, cuatro bots de la misma habilidad, 10 semillas (100–109), dt 0,05 s. Los bots se fijaron mirando solo partidas con la adaptativa apagada.

| Bot | Error de puntería | Reacción | Empujones/s | Retrocede a | Se cura bajo |
|---|---|---|---|---|---|
| novato | 7° | 0,9 s | 0,5 | no | 25 |
| medio | 3,5° | 0,4 s | 3 | no | 50 |
| experto | 1,5° | 0,2 s | 6 | 1,6 m | 60 |

`TOT-DDA-JUSTA-OLAS` (medio y experto no ganan ni avanzan menos con la adaptativa):

| Bot | Apagada | Prendida |
|---|---|---|
| experto | gana 10/10, 12,0 olas | gana 9/10, 11,7 olas |
| medio | 9,0 olas | 8,9 olas |

`TOT-DDA-ESTABLE` corre sobre olas (≤ 2 cambios de sentido por minuto) y pasa.

### Techo de las palancas en olas

Palancas fijas, 5 partidas, antes de recortar los topes:

| Daño / cantidad / ritmo | Vida experto | Gana | Vida medio | Gana |
|---|---|---|---|---|
| x1,6 / x1,25 / x1,2 | 0,95 | 4/5 | 0,88 | 0/5 |
| x2,2 / x1,5 / x1,4 | 0,90 | 0/5 | 0,86 | 0/5 |
| x3 / x1,75 / x1,6 | 0,89 | 0/5 | 0,83 | 0/5 |

La vida al terminar una ola es alta por diseño: cura entre olas, los caídos vuelven, y la derrota llega en cadena dentro de una ola.

## Ola de ±12 % del daño

No cuenta como cambio de sentido de una palanca: no la decide el controlador ni depende del jugador (pedido del bug #240). Medido (`TOT-DDA-OLA`): va de x0,88 a x1,12, promedia x1,0000 y cambia de sentido 5,45 veces por minuto; si contara, ESTABLE fallaría siempre. En escaramuzas de campaña de 420 s (3 semillas, con y sin ola) el controlador hizo como mucho 1 cambio de sentido por minuto. Solo afecta al daño en la campaña; en batch la ola queda en x1 para que las pruebas no dependan del reloj del Editor.

## Límites

- La calibración es con bots, no con personas, y cubre Nivel 3, una fase de Operación, Dominio y olas. Zombis por capítulos, MOBA y el resto de la campaña solo comprueban que se registra y que las palancas actúan, no que el equilibrio sea el buscado. Puntería no tiene efecto en infectados.
- La escaramuza de campaña de las pruebas es una arena de prueba con la simulación y las reglas de la partida, no un nivel real; la vida media va de 49 % a 100 % según la semilla.
- "Entre encuentros" = 8 s sin recibir daño, sin pegar y sin disparar el soldado manejado (los compañeros no cuentan).
- El medidor avanza por `Update` en el juego (y por `Paso` en las pruebas): no está enganchado a `WorldSimulationDriver`.
- Falta probar en partida real.

## Qué pruebas son de juego y cuáles de modelo

- **De juego:** ACERCA, BANDA, JUSTA (sobre la tabla de campaña y Dominio), ESTABLE y JUSTA-OLAS (olas reales), MODOS, APAGADA-PARTIDA, OLA, AYUDA-CAMPANA, MOBA.
- **De modelo o unitarias** (controlador contra un jugador sintético o falso): CONVERGE, CAMBIO, APAGADA, CALMA.
