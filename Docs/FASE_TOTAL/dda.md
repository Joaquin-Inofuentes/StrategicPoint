# Dificultad adaptativa (S/Adaptativa)

Qué hace: estima cada 10 s cómo le va al jugador (vida, caídas, puntería, daño/min, botiquines, tiempo por ola o etapa, recursos) y mueve un nivel de -1 a +1. Una caída sigue pesando las evaluaciones siguientes (se va un 10 % por período).

| Palanca | Rango | Dónde actúa |
|---|---|---|
| Daño enemigo | x0,7 – x1,4 | campaña, Dominio, zombis, olas, MOBA |
| Cantidad (solo entre encuentros) | x0,75 – x1,15 | campaña, Dominio, zombis, olas |
| Ritmo | x0,8 – x1,1 | tandas, especiales, golpes, granadas, reacción (también bots rivales del MOBA) |
| Puntería | x0,8 – x1,1 | campaña, Dominio, MOBA |
| Ayuda (nunca baja de 1) | x1 – x1,35 | avisos, precios y curas en olas; caja de munición (50 % → 68 %) y curación del médico (41 → 55/s) en campaña; reaparición en MOBA |

Modos: campaña, zombis, olas, Dominio, MOBA y las tres misiones en vehículo (ahí el daño, el ritmo de tiro, la puntería y la duración del aviso enemigo). Interruptor: Configuraciones > DIFICULTAD ADAPTATIVA; apagada o en batch todo vale x1.
Registro: línea `ADAPT` en el log y `Logs/adapt_<modo>.csv` (en el juego compilado, `persistentDataPath/Logs`).
Pruebas: `-coh TOT-DDA-` (unos 3–4 min). Deja la tabla por partida en `Logs/adapt_calibracion.txt`.

## Calibración con los bots del juego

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

| Prueba | Criterio | Medido | Resultado |
|---|---|---|---|
| ACERCA | la distancia novato–experto baja 40 % | 0,236 → 0,243 | **FALLA** |
| BANDA | 8/10 partidas en 35–75 %, los tres bots | 6/10, 0/10, 0/10 | **FALLA** |
| ESTABLE | ≤ 2 cambios de sentido/min, en límites | máx. 2 | pasa |
| JUSTA | el experto no pierde más de 10 puntos | 100 % → 100 % | pasa |

### Por qué ACERCA y BANDA quedan en rojo

Techo medido (palancas fijas, 5 partidas, antes de recortar los topes):

| Daño / cantidad / ritmo | Vida experto | Gana | Vida medio | Gana |
|---|---|---|---|---|
| x1,6 / x1,25 / x1,2 | 0,95 | 4/5 | 0,88 | 0/5 |
| x2,2 / x1,5 / x1,4 | 0,90 | 0/5 | 0,86 | 0/5 |
| x3 / x1,75 / x1,6 | 0,89 | 0/5 | 0,83 | 0/5 |

En olas la vida al terminar una ola es alta por diseño: cura entre olas, los caídos vuelven, y la derrota llega en cadena dentro de una ola. Con ningún valor probado el medio o el experto bajan a 75 %, y al subirlos pierden. Los umbrales no se cambiaron. Decidir si BANDA debe medirse de otra forma en olas (por ejemplo, vida mínima dentro de la ola) es del coordinador o del usuario.

### Qué se ajustó y qué se cedió

Antes: daño hasta x1,6, cantidad x1,25, ritmo y puntería x1,2, vida buscada 0,6, histéresis 0,08, sin memoria de caídas. Con eso: al novato se le **subía** el nivel (+0,47) y jugaba 6,6 olas en vez de 7,7; el experto pasaba de ganar 10/10 a 8/10; el novato cambiaba de sentido 3 veces/min.
Ahora: tabla de arriba, vida buscada 0,8, histéresis 0,12 (no frena la ayuda al llegar al tope) y memoria de caídas. El costo: el novato queda en banda 6/10 y no 9/10 (antes entraba porque se lo castigaba).

## Ola de ±12 % del daño

No cuenta como cambio de sentido de una palanca: no la decide el controlador ni depende del jugador (pedido del bug #240). Medido (`TOT-DDA-OLA`): va de x0,88 a x1,12, promedia x1,0000 y cambia de sentido 5,45 veces por minuto; si contara, ESTABLE fallaría siempre. En escaramuzas de campaña de 420 s (3 semillas, con y sin ola) el controlador hizo como mucho 1 cambio de sentido por minuto. Solo afecta al daño en la campaña; en batch la ola queda en x1 para que las pruebas no dependan del reloj del Editor.

## Límites

- La calibración es **solo en olas**, con bots, no con personas. Campaña, Dominio, zombis y MOBA comprueban que se registra y que las palancas actúan, no que el equilibrio sea el buscado. Puntería no tiene efecto en infectados.
- La escaramuza de campaña de las pruebas es una arena de prueba con la simulación y las reglas de la partida, no un nivel real; la vida media va de 49 % a 100 % según la semilla.
- "Entre encuentros" = 8 s sin recibir daño, sin pegar y sin disparar el soldado manejado (los compañeros no cuentan).
- El medidor avanza por `Update` en el juego (y por `Paso` en las pruebas): no está enganchado a `WorldSimulationDriver`.
- Falta probar en partida real.

## Qué pruebas son de juego y cuáles de modelo

- **De juego:** ACERCA, BANDA, ESTABLE, JUSTA (olas reales), MODOS, APAGADA-PARTIDA, OLA, AYUDA-CAMPANA, MOBA.
- **De modelo o unitarias** (controlador contra un jugador sintético o falso): CONVERGE, CAMBIO, APAGADA, CALMA.
