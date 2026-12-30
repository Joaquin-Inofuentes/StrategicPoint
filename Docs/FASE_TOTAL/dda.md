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

Modos: campaña, zombis, olas, Dominio, MOBA y las tres misiones en vehículo (ahí el daño, el ritmo de tiro, la puntería y la duración del aviso enemigo). Interruptor: Configuraciones > DIFICULTAD ADAPTATIVA. **Viene APAGADA** (decisión del coordinador) mientras BANDA no pase con datos reales; apagada o en batch todo vale x1. El mismo interruptor apaga el ajuste de daño del director (bug #240). Quien ya la había prendido la conserva.
Registro: línea `ADAPT` en el log y `Logs/adapt_<modo>.csv` (en el juego compilado, `persistentDataPath/Logs`).
Pruebas: `-coh TOT-DDA-` (unos 3–4 min). ACERCA, BANDA y JUSTA leen `dda_campana.tsv` y fallan si cambiaron las ganancias; la tabla de olas queda en `Logs/adapt_calibracion.txt`.

## Calibración en campaña y Dominio (la que juzgan ACERCA, BANDA y JUSTA)

180 partidas en Play con paso fijo: 3 encuentros × 3 bots × apagada/prendida × 10 semillas (100–109), sobre `claude/coord-total` 75ece57f. Datos por partida en `dda_campana.tsv`. Cada combinación (encuentro, bot, adaptativa) corre en su propio proceso de Unity (`-encuentro`, `-calbot`, `-solo`), con `-topenivel 900`, Dominio hasta 600 s (`-topedominio`) y las preferencias fijadas de fábrica (campaña FACIL, Dominio MEDIO). Los bots manejan toda la escuadra. "Vida" = vida media de la escuadra al terminar.

| Bot | Error de puntería | Reacción | Cobertura |
|---|---|---|---|
| novato | 8° | 0,9 s | no |
| medio | 4° | 0,45 s | se agacha bajo fuego |
| experto | 1,5° | 0,2 s | se agacha y busca cobertura |

| Encuentro | Bot | Adaptativa | Vida (mín–máx) | Gana | En 35–75 % | Duración | Nivel final |
|---|---|---|---|---|---|---|---|
| Nivel 3 entero | novato | apagada | 0,00 (0,00–0,00) | 0/10 | 0/10 | 215 s | – |
| Nivel 3 entero | novato | prendida | 0,45 (0,20–0,76) | 7/10 | 6/10 | 784 s | -0,83 |
| Nivel 3 entero | medio | apagada | 0,08 (0,00–0,58) | 2/10 | 1/10 | 327 s | – |
| Nivel 3 entero | medio | prendida | 0,73 (0,46–0,89) | 10/10 | 7/10 | 376 s | -0,28 |
| Nivel 3 entero | experto | apagada | 0,62 (0,15–1,00) | 10/10 | 5/10 | 311 s | – |
| Nivel 3 entero | experto | prendida | 0,79 (0,51–0,97) | 10/10 | 3/10 | 302 s | -0,10 |
| Operación, resistir (150 s) | novato | apagada | 0,18 (0,00–0,48) | 8/10 | 2/10 | 147 s | – |
| Operación, resistir (150 s) | novato | prendida | 0,44 (0,12–0,79) | 10/10 | 7/10 | 150 s | -0,30 |
| Operación, resistir (150 s) | medio | apagada | 0,41 (0,07–0,67) | 10/10 | 6/10 | 150 s | – |
| Operación, resistir (150 s) | medio | prendida | 0,52 (0,20–0,83) | 10/10 | 8/10 | 150 s | -0,29 |
| Operación, resistir (150 s) | experto | apagada | 0,77 (0,51–1,00) | 10/10 | 4/10 | 150 s | – |
| Operación, resistir (150 s) | experto | prendida | 0,72 (0,51–0,98) | 10/10 | 6/10 | 150 s | -0,02 |
| Dominio | novato | apagada | 0,67 (0,44–0,97) | 10/10 | 8/10 | 437 s | – |
| Dominio | novato | prendida | 0,79 (0,49–1,00) | 10/10 | 4/10 | 356 s | -0,88 |
| Dominio | medio | apagada | 0,70 (0,32–1,00) | 10/10 | 4/10 | 377 s | – |
| Dominio | medio | prendida | 0,85 (0,53–1,00) | 10/10 | 3/10 | 341 s | -0,78 |
| Dominio | experto | apagada | 0,72 (0,44–1,00) | 10/10 | 6/10 | 345 s | – |
| Dominio | experto | prendida | 0,73 (0,25–0,97) | 10/10 | 4/10 | 324 s | -0,69 |

| Prueba | Nivel 3 | Operación | Dominio | Resultado |
|---|---|---|---|---|
| ACERCA (distancia novato–experto −40 %) | 0,62 → 0,34 | 0,59 → 0,28 | 0,05 → −0,06 | **FALLA** en Dominio (la distancia ya era chica y con la adaptativa el novato termina con más vida que el experto) |
| BANDA (8/10 en 35–75 %, novato/medio/experto) | 6 / 7 / 3 | 7 / 8 / 6 | 4 / 3 / 4 | **FALLA** |
| JUSTA (el experto no pierde más de 10 puntos) | 100 → 100 % | 100 → 100 % | 100 → 100 % | pasa |

BANDA: 8 de las 9 celdas no llegan a 8/10, por encima de 75 % o por debajo de 35 %. En Dominio el nivel termina entre −0,69 y −0,88 también para el experto: supongo que las caídas y relevos pesan como apuro aunque la partida se gane con holgura; no lo verifiqué.

Con la base anterior (29d7fddc, mismo controlador) ACERCA pasaba y BANDA daba 10/6/5, 7/8/6 y 5/4/4 (55 de 90 partidas en banda; ahora 48). Entre una base y otra cambiaron cosas del juego (por ejemplo, Operación pasó de 24 a 12 civiles): la calibración no se sostiene sola ante cambios del juego.

**Dominio antes daba 0/10 (A06-02): era el calibrador, no el modo ni la adaptativa.** La partida de prueba terminaba al caer el soldado manejado. Ahora, como en el juego, se releva a otro vivo y solo termina por las reglas de Dominio.

**Ruido de medición (sin resolver del todo):** la misma semilla con el mismo código no da el mismo resultado. Una causa era que los sonidos consumían `UnityEngine.Random` con límite por reloj real; ahora tienen su propio generador (`AudioDirector.AzarDeSonido`). Queda una segunda: a los ~4,8 s de Nivel 3 la partida toma una de dos trayectorias (dos enemigos difieren en un cuadro de movimiento). Sospecho la resolución asincrónica de caminos del NavMesh; no lo confirmé, y ni `-job-worker-count 0` ni subir las iteraciones lo quitó. Con 10 partidas por celda, ±2 en la banda puede ser ruido. Las ganancias se ajustaron mirando estas semillas, así que el resultado puede ser optimista.

## CONVERGE, CAMBIO y CALMA sobre olas reales

| Prueba | Resultado |
|---|---|
| `TOT-DDA-CAMBIO` (bot experto que pasa a novato tras la ola 6) | pasa: nivel 0,51 → −0,28 sin saltos |
| `TOT-DDA-CALMA` (la cantidad no cambia en plena ola) | pasa (antes fallaba: A06-11, corregido en `MedidorDeDesempeno`) |
| `TOT-DDA-CONVERGE` (oscilación ≤ 0,3 en el último tercio; experto ≥ 0,5) | **FALLA**: oscilación 0,45 novato, 1,05 medio, 0,45 experto; nivel final del experto 0,37 |

Las versiones sobre modelo pasan y se llaman ahora `TOT-DDA-MODELO-*`: no demostraban esto.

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

## Sexta vuelta: intentos sobre BANDA y CONVERGE (ninguno adoptado)

Código de la quinta vuelta sin cambios, medido contra la base 29d7fddc. BANDA y CONVERGE siguen rojas y la adaptativa queda apagada.

### Cuánta fuerza tienen las palancas

Nivel fijado en +1, 10 semillas, vida media (entre paréntesis, con la adaptativa normal): Nivel 3 medio 0,00 (0,70) y experto 0,17 (0,75); Operación medio 0,23 (0,62) y experto 0,60 (0,59); Dominio medio 0,64 (0,77) y experto 0,67 (0,74). En Nivel 3 y en Operación medio sobra fuerza para bajar la vida; en Operación experto y en Dominio, mucho menos.

### BANDA: mover el objetivo

`VidaBuscada` y `VidaDeRespiro` en 0,60 (centro de la banda), 90 partidas prendidas: las partidas en banda bajan de 55 a 38 de 90. Nivel 3 medio pasa de vida 0,70 a 0,31. Solo mejora Dominio experto (4 → 9 de 10). Con 0,70 bajan a 46 de 90: ayuda a Nivel 3 medio (6 → 7) y a Dominio experto (4 → 5) y empeora Operación novato (7 → 4) y Nivel 3 experto (5 → 3). Con estos tres objetivos (0,80, 0,70 y 0,60) el mejor es el actual.

Si cada celda pudiera centrar su media donde quisiera sin cambiar su dispersión (ventana de 0,40 deslizante sobre la tabla oficial), el máximo sería 10/9/9 en Nivel 3, 8/9/7 en Operación y 8/7/9 en Dominio (novato/medio/experto): 7 de 9 celdas llegan a 8. Es un análisis de los datos medidos, no una demostración: la dispersión puede cambiar con los parámetros.

En Dominio, ignorar las caídas de los compañeros no cambió nada (4/4/4 en banda).

### CONVERGE: once variantes del controlador

El vaivén del último tercio (novato / medio / experto) en el código actual es 0,45 / 1,05 / 0,45; el límite es 0,3. Las trazas muestran subida de +0,03 por evaluación y caída en pasos de 0,15 con las primeras caídas. Se probó: quitar el recorte del acumulado ante una caída, subir más rápido, más integral, recortar solo con la caída propia, recortes parciales, paso máximo menor y condicionar la subida al acierto. Ninguna deja las tres por debajo de 0,3 sin romper CAMBIO, JUSTA-OLAS, ESTABLE o MODELO-CONVERGE. Las olas no son estacionarias (se endurecen y terminan en derrota) y el criterio cuenta como vaivén también una bajada sostenida; no se aflojó. No está demostrado que sea imposible.

## Límites

- La calibración es con bots, no con personas, y cubre Nivel 3, una fase de Operación, Dominio y olas. Zombis por capítulos, MOBA y el resto de la campaña solo comprueban que se registra y que las palancas actúan, no que el equilibrio sea el buscado. Puntería no tiene efecto en infectados.
- La escaramuza de campaña de las pruebas es una arena de prueba con la simulación y las reglas de la partida, no un nivel real; la vida media va de 49 % a 100 % según la semilla.
- "Entre encuentros" = 8 s sin recibir daño, sin pegar y sin disparar el soldado manejado (los compañeros no cuentan).
- El medidor avanza por `Update` en el juego (y por `Paso` en las pruebas): no está enganchado a `WorldSimulationDriver`.
- Falta probar en partida real.

## Qué pruebas son de juego y cuáles de modelo

- **De juego:** ACERCA, BANDA, JUSTA (sobre la tabla de campaña y Dominio), ESTABLE, JUSTA-OLAS, CONVERGE, CAMBIO y CALMA (olas reales), MODOS, APAGADA-PARTIDA, OLA, AYUDA-CAMPANA, MOBA.
- **De modelo o unitarias** (controlador contra un jugador sintético o falso): MODELO-CONVERGE, MODELO-CAMBIO, MODELO-CALMA, APAGADA.
