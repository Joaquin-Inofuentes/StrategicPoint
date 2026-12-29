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
