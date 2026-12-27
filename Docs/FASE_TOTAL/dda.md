# Dificultad adaptativa (S/Adaptativa)

Qué hace: estima cada 10 s cómo le va al jugador (vida, caídas, puntería, daño/min, botiquines, tiempo por ola o etapa, recursos) y mueve un nivel de -1 a +1. Una caída sigue pesando las evaluaciones siguientes (se va un 10 % por período).

| Palanca | Rango | Dónde actúa |
|---|---|---|
| Daño enemigo | x0,6 – x1,25 | campaña, Dominio, zombis, olas, MOBA |
| Cantidad (solo entre encuentros) | x0,75 – x1,1 | campaña, Dominio, zombis, olas |
| Ritmo | x0,7 – x1,1 | tandas, especiales, golpes, granadas, reacción (también bots rivales del MOBA) |
| Puntería | x0,65 – x1,1 | campaña, Dominio, MOBA |
| Ayuda (nunca baja de 1) | x1 – x1,6 | avisos, precios y curas en olas; caja de munición y curación del médico en campaña; reaparición en MOBA |

Cómo se mueve el nivel:
- Baja hasta 0,06 por evaluación; sube hasta 0,03 (la mitad).
- Solo sube por encima de cero tras dos evaluaciones seguidas de respiro (sin caídas, daño ≤ 0,6 vidas/min, vida ≥ 0,75).
- Una caída o daño > 1,2 vidas/min borra la dificultad extra acumulada.
- Con el jugador en apuros (una caída o 0,35 vidas de daño) evalúa a los 4 s sin esperar los 10.
- El nivel se conserva entre escenas de la misma familia (capítulos de una campaña). `t=` de `ADAPT` es tiempo de juego.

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
| Nivel 3 entero | novato | apagada | 0,00 (0,00–0,03) | 0/10 | 0/10 | 256 s | – |
| Nivel 3 entero | novato | prendida | 0,00 (0,00–0,01) | 0/10 | 0/10 | 260 s | -0,61 |
| Nivel 3 entero | medio | apagada | 0,10 (0,00–0,36) | 6/10 | 1/10 | 355 s | – |
| Nivel 3 entero | medio | prendida | 0,15 (0,00–0,57) | 5/10 | 2/10 | 354 s | -0,40 |
| Nivel 3 entero | experto | apagada | 0,76 (0,58–0,98) | 10/10 | 6/10 | 295 s | – |
| Nivel 3 entero | experto | prendida | 0,75 (0,45–0,92) | 10/10 | 4/10 | 304 s | 0,03 |
| Operación, resistir (150 s) | novato | apagada | 0,37 (0,00–0,91) | 6/10 | 4/10 | 125 s | – |
| Operación, resistir (150 s) | novato | prendida | 0,57 (0,00–1,00) | 7/10 | 3/10 | 136 s | -0,11 |
| Operación, resistir (150 s) | medio | apagada | 0,79 (0,63–1,00) | 10/10 | 4/10 | 150 s | – |
| Operación, resistir (150 s) | medio | prendida | 0,80 (0,55–0,99) | 10/10 | 3/10 | 150 s | 0,04 |
| Operación, resistir (150 s) | experto | apagada | 0,91 (0,70–1,00) | 10/10 | 1/10 | 150 s | – |
| Operación, resistir (150 s) | experto | prendida | 0,98 (0,85–1,00) | 10/10 | 0/10 | 150 s | 0,11 |
| Dominio (150 s) | novato | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 28 s | – |
| Dominio (150 s) | novato | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 32 s | -0,20 |
| Dominio (150 s) | medio | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 41 s | – |
| Dominio (150 s) | medio | prendida | 0,01 (0,00–0,14) | 1/10 | 0/10 | 50 s | -0,25 |
| Dominio (150 s) | experto | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 63 s | – |
| Dominio (150 s) | experto | prendida | 0,00 (0,00–0,00) | 0/10 | 0/10 | 27 s | -0,11 |

| Prueba | Nivel 3 | Operación | Dominio | Resultado |
|---|---|---|---|---|
| ACERCA (distancia novato–experto −40 %) | 0,75 → 0,75 | 0,54 → 0,41 (−24 %) | 0,00 → 0,00 | **FALLA** |
| BANDA (8/10 en 35–75 %, novato/medio/experto) | 0 / 2 / 4 | 3 / 3 / 0 | 0 / 0 / 0 | **FALLA** |
| JUSTA (el experto no pierde más de 10 puntos) | 100 → 100 % | 100 → 100 % | 0 → 0 % | pasa |

Qué se ve (controlador de la tercera vuelta):
- **Operación:** es donde ayuda. El novato pasa de 0,37 a 0,57 de vida media y de ganar 6/10 a 7/10. No alcanza el 40 %.
- **Nivel 3:** la ayuda no llega al novato: nivel final medio −0,61 y aun así muere en los mismos tramos (depósito, camino oeste), 0/10 con y sin adaptativa. El medio baja a −0,40 sin mejorar (6/10 → 5/10, dentro del ruido de 10 partidas).
- **Experto:** casi no se le aprieta (nivel +0,03 en Nivel 3, +0,11 en Operación). Es el precio de endurecer lento y con tope menor.
- **Dominio:** ahora sí hay evaluaciones (niveles −0,11 a −0,25), pero la escuadra de bots cae entera en 27–63 s y el nivel no llega a pesar. No sirve para juzgar.
- JUSTA pasa en Dominio de forma vacía (el experto no gana ninguna en ningún caso).

**No comparable con la primera corrida** (ver «Regresión de Nivel 3»). Las diferencias válidas son apagada contra prendida dentro de esta tabla. Los cambios del controlador se midieron juntos, no de a uno.

Condiciones de la medición: en el Nivel 3 el blindado es invulnerable y avanza solo, y un bot trabado 6 s salta 4 m.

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
