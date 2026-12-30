# sub30 — Caído 10 s y muerte definitiva en todos los modos (A15-01)

Rama `claude/sub30-caido-todos`, sale de `claude/coord-total` (`e5c7a317`).

**La regla.** Un soldado caído se puede levantar durante 10 s. El reloj se ve y espera mientras alguien lo está levantando. Si nadie llega, muere de verdad: aviso,
cuerpo deshecho en cubos y ya no se lo puede reanimar. Cada caída cuenta entera.

## Cómo quedó hecho

- `S/Tropa/CaidasDeTropa.cs` sigue siendo la única cuenta. No hay copia.
- `S/Tropa/CaidasDeCampana.cs` (nuevo) la lleva en los modos donde no se recluta. **No la crea ningún director**: la avanza `WorldSimulationDriver.Step`, que corre
  en todos. Un modo nuevo la tiene sin hacer nada. Se aparta solo donde ya hay otra (Dominio, Bandera, Horda y RTS).
- Mira quién está caído en vez de escuchar la muerte: vale también para el que cae al cargar una partida.

| Modo | Antes | Ahora |
|---|---|---|
| La Libreta (5 actos) | el caído esperaba sin límite | 10 s y muerte |
| Niveles 1, 3, 4 y 5 | ídem | 10 s y muerte |
| Nivel 2 / Operación | ídem | 10 s y muerte |
| Sal Negra (7 capítulos) | 45 s, después 22,5 s, a la tercera muerte en el acto | 10 s cada vez; el muerto vuelve en el rescate o en el punto de control |
| Arenas clásicas de olas | la misma regla vieja de Sal Negra | 10 s cada vez; el muerto vuelve al terminar la ola, como antes |
| Dominio, Bandera, Horda, RTS | 10 s y muerte | sin cambios |

## Decisiones

**1. Muere el que maneja la persona.** Pasa al compañero en pie más cercano, igual que en Dominio. Si no queda nadie:
niveles y La Libreta, derrota, con REINTENTAR desde el punto de control donde lo hay; Sal Negra, vuelve al último punto de control. Lo de "sin enemigos cerca la escuadra se
recupera sola a los 4 s" sigue (es un pedido anterior del usuario), pero solo levanta a quien todavía estaba dentro de sus 10 s; con todos muertos se pierde aunque haya calma.

**2. Sal Negra.** `SupervivienteZombi` ya no cuenta: copia el reloj común para el HUD y la red. El rescate y el punto de control devuelven al muerto, como antes. El auxilio de un
compañero (4 s) frena el reloj.

**3. Cooperativo.** El reloj lo lleva el anfitrión. El invitado ya recibía el resto y la muerte en la foto; ahora además ve el mismo aviso y efecto. En la campaña **no entra un
refuerzo** por el que murió de verdad (en Dominio sí): si no, el invitado sería inmortal y quien juega solo no. Si se queda sin cuerpo, mira hasta que haya uno libre o se vuelva al punto de control.

**4. Dificultad.** Ver "Mediciones".

**Lo que hubo que resolver además, para no dejar misiones sin salida:**

- **Oficios.** Las cargas, los paneles, el blindado a reparar y la demolición piden un rol. Si el último de la escuadra que lo tenía murió de verdad, lo hace cualquiera
  (`RolRequerido.Cumple`). Mientras está caído y se lo puede levantar, le sigue tocando a él.
- **Heridos de la misión** (objetivo AUXILIAR de La Libreta) y el paso de reanimar del tutorial: esperan *estabilizados* a que lleguen. Si no, morirían antes de que nadie pudiera
  acercarse. Una vez levantados, si vuelven a caer tienen los 10 s de cualquiera. Si muere más de la mitad, la misión se pierde (antes quedaba trabada).
- **Extracción de Operación.** El helicóptero ya no espera a que "recuperes" a quien murió de verdad.
- **Partida guardada.** Recuerda al muerto y los segundos que le quedaban al caído: cargar no resucita ni regala tiempo.
- **Rival.** También muere a los 10 s (su médico no lo levanta después), pero su cuerpo queda a la vista: es la decisión D12 de la campaña.
- El muerto no se retira de la escena de campaña (hay conteos y objetivos que lo nombran): deja de verse, de pedir ayuda, de titilar en el minimapa y de poder apuntarse para reanimar.

## Pruebas y defectos plantados

Cada prueba se corrió con el defecto puesto a mano y falló; sin el defecto pasa.

| Prueba | Qué mira | Defecto plantado que la hizo fallar |
|---|---|---|
| `UNI-CAIDA-PLAY-*` (11, en Play) | en cada modo dos caen: uno muere a los 10 s y al otro se lo levanta. La Libreta 5 actos, niveles 1, 3, 4 y 5, Operación, Sal Negra 7 capítulos, Dominio, Bandera, RTS y Horda | nadie avanza la regla; el reloj corre pero nadie muere |
| `UNI-CAIDA-05` (estática) | una sola cuenta, y toda escena con soldado propio la avanza | 45 s en las olas clásicas |
| `UNI-CAIDA-06` | el paso común la avanza | nadie avanza la regla |
| `UNI-CAIDA-07` | auxilio, estabilizado, reloj ajeno | se quita la protección del herido estabilizado; y el criterio viejo de reloj ("la segunda caída hereda el reloj de la primera") |
| `UNI-CAIDA-08` | derrota y calma | con todos muertos la partida sigue |
| `UNI-CAIDA-09` | oficios | nadie reemplaza al último con el oficio |
| `UNI-CAIDA-10` | partida guardada | la foto no guarda la caída |
| `UNI-CAIDA-RED-01` | el invitado ve la misma muerte (con el código de red, sin dos máquinas) | el invitado no anuncia la muerte |
| `SAL-CAIDA-01` | Sal Negra, regla nueva | el reloj corre pero nadie muere |
| `COH-ZOM-12` | olas clásicas, regla nueva | 45 s en vez de 10 |

**Pruebas viejas que medían la regla vieja** (en el código está escrito qué medían antes y qué miden ahora):

- `SAL-CAIDA-01`: medía 45 s, 22,5 s y muerte a la tercera. Ahora mide 10 s en cada caída, muerte definitiva y que levantarse y volver a caer da otros 10 s.
- `COH-ZOM-12`: ídem para las olas clásicas.

`SAL-CAIDA-01` encontró un defecto real: levantado y vuelto a caer en el mismo instante heredaba el reloj viejo. Corregido en `a8864898` (`Health.Vueltas`).

## Mediciones (sin protección, antes `e5c7a317`, después `74687c97` o posterior)

| Qué | Antes | Después |
|---|---|---|
| Nivel 3 (4 partidas, tope 600 s) | 2 ganadas, 1 perdida, 1 sin terminar | 3 ganadas, 1 sin terminar |
| Nivel 5 (4) | 4 ganadas | 4 ganadas |
| La Libreta, una misión por acto (a1c2m2, a2c2m3, a3c3m3, a4c2m2, a5c3m3) | 5 de 5 | 5 de 5 |
| Sal Negra, capítulos 1 y 6 | completos | completos |
| Operación, defensa, novato, se auxilian (10) | 10 de 10, vida final 0,55 | 10 de 10, vida final 0,48 |
| Operación, defensa, medio, se auxilian (10) | 10 de 10, vida final 0,58 | 10 de 10, vida final 0,54 |
| Operación, defensa, novato, nadie auxilia (10) | 8 de 10, vida final 0,15 | 7 de 10, vida final 0,13 |
| Operación, defensa, medio, nadie auxilia (10) | 10 de 10, vida final 0,54 | 10 de 10, vida final 0,43 |

**Nada de lo medido dejó de poder ganarse, y por eso no se tocó la dificultad.** Con sus límites:

- Una primera tanda más chica de Operación sin auxilio (12 partidas, tres bots) dio 11 antes y **8 después**; por eso se repitió con más. Sumando lo que hay sin auxilio: 29 de 32
  antes y 25 de 32 después. La diferencia no alcanza para distinguirla del azar (p = 0,30), pero **tampoco descarta un empeoramiento chico**: la vida final también baja un poco en las cuatro filas.
- Con auxilio la regla casi no mata: después hubo 25 caídas en 20 partidas y se levantó a 24 (antes, 19 y 18).
- En los niveles, La Libreta y Sal Negra casi no hubo caídas (el piloto apunta perfecto): muestran que se pueden terminar, **no** cuánto le cuesta ahora a una persona.
- En los niveles los vehículos siguieron protegidos: sin eso el piloto perdía por el blindado y no por la regla.

## Suite y coherencia

- Suite: verde sobre `5520924c`. No se repitió después de los arreglos posteriores.
- Coherencia rápida entera, código de `a8864898`: 614 comprobaciones, 35 salteadas, 16 rojas. 14 ya eran conocidas; `SAL-*`, `UNI-CAIDA*`, `UNI-RESERVA` y `COH-ZOM-12`, en verde.
- Las otras 2 son de tiempo, **`MIL-PRE-COSTO`** y **`TOT-AMB-COSTO-OLEADA`**. Corridas solas, alternando los dos códigos, 3 veces cada una: con el viejo fallan 2 de 3 y 3 de 3; con el
  nuevo, 3 de 3 y 3 de 3. Pasan el tope por poco también sin estos cambios: no las trae esta rama, y siguen rojas en esta máquina.
- La coherencia **completa** se corrió sobre `7154a3be` (20 rojas, 6 de ellas de caídos, corregidas después), **no** sobre el código final.

- Sobre la fusión con `claude/coord-total` (`b9ee7aab`): `UNI-CAIDA*` 22, `SAL-*` 9 y `COH-ZOM-*` 36, todas en verde. Las mediciones de Sal Negra son de antes de esa fusión,
  que cambia la puntería de los bots.

**Letra de respaldo de TextMesh Pro.** Jugar en el Editor la reescribía y dejaba sucio el repositorio: estaba en un formato viejo que TMP actualiza al cargarla. Se guardó en el
formato actual, sin letras nuevas (lo mismo que hizo sub08 con la fuente principal). Tres corridas en Play seguidas dejaron `git status` limpio.

## Lo que NO quedó

- Repetir suite, coherencia completa, tutoriales jugados y `JugarCampana` sobre la unión de ramas: lo hace el Coordinador.
- Dificultad para una persona: sin medir. Los pilotos no se equivocan como alguien jugando.
- Niveles 1 y 4: hay medición solo de antes (el piloto se traba y casi todo termina por tiempo); no se midió después.
- Sal Negra: jugados enteros los capítulos 1 y 6, no los otros cinco. La regla sí se probó en Play en los siete.
- Cooperativo: probado con el código de red en una sola máquina, no con dos jugadores reales.
- El efecto y el aviso de la muerte no se miraron con gráficos en estos modos: las corridas fueron sin pantalla.
