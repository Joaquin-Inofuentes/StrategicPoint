# sub16 · Misiones en vehículo (`S/Secuencias/`)

## Qué hace ahora
Moto, lancha y artillero duran entre 4 y 8 minutos, con 4 o 5 puntos de control. El arma se recalienta. La pausa tiene "Horizonte estable".
- **Moto:** troncos, 3 rampas sobre camiones cruzados, 3 vados que frenan y 2 tornados (componente `SP.Ambiente.Tornado`) que cruzan el sendero.
- **Lancha:** minas flotantes, tiradores en la orilla, oleaje que mueve la mira y un tramo bajo huracán (componente `SP.Ambiente.Huracan`): ráfagas anunciadas que empujan a la orilla.
- **Quién maneja:** en lancha y helicóptero maneja el compañero; el jugador dispara y pide esquivar.
- **Artillero:** escolta el convoy, persigue un tren blindado (si llega al paso, embiste al convoy) y pelea con un helicóptero rival.

## Cómo se prueba
- `Tools/Linux/unity_cola.sh sec -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh COH-SEC`
- `XVFB=1 Tools/Linux/unity_cola.sh veh_play -executeMethod SP.EditorTools.BuilderSecuencias.JugarTodas -secuenciaauto <carpeta>`
- Igual con `-secuenciarecorrido <carpeta>`: menú → carga → misión → pausa → resultado con teclado y mouse virtuales.
- Player: `-executeMethod SP.EditorTools.BuilderSecuencias.ConstruirPlayerDePrueba`, luego `Logs/veh_build/misiones.x86_64 -secuenciarecorrido <carpeta>`.

## Medido (27-12-2026)
- COH-SEC (8) y TOT-SEC (19) en verde. Con `claude/coord-total` 1e99f203 fusionada: coherencia completa 390 OK y 1 falla en otro módulo (`TOT-BES-RESPUESTA`, bestiario); suite pasa.
- TOT: `-executeMethod SP.EditorTools.ChecksTotal.CorrerTodos -tot TOT-SEC`.
- TOT-SEC-CONTROL, -REPETIBLE y -MOTO (choque según velocidad) cubren el punto 3 del coordinador.
- Bot medio (0,4 s de reacción, error de puntería, se le pasa el 22 % de los peligros), 10 semillas. Gana 10/10 y recibe daño 10/10.

| Misión | Duración | Daño medio | Caídas en 10 corridas |
|---|---|---|---|
| moto | 332–358 s | 271 | 1 |
| lancha | 309–394 s | 211 | 4 |
| artillero | 264–360 s | 232 | 7 |

Acelerando siempre (mismo bot): moto 279–405 s (30 caídas), lancha 309–394 s (4 caídas; W no cambia su velocidad), 10/10 ganadas. En el helicóptero el jugador no acelera (W/S es la altura).

- Sin hacer nada se pierde en las 10 semillas.
- Recorrido con entrada simulada (menú → MODOS → En vehículo → misión → pausa → resultado, y desde la historia): 0 fallas. El tramo largo de cada misión lo vuela el piloto automático, no la entrada simulada.
- El player de Linux chico se probó antes de la segunda vuelta; no se repitió.
- Capturas: `sub16_capturas/` (`situaciones.jpg` es la de la segunda vuelta).

## Auditoría A02

| Id | Estado | Cómo se comprueba o por qué |
|---|---|---|
| A02-58 (bloqueante) | arreglado | `TOT-SEC-DURACION` y COH-SEC-01..03 exigen 240–480 s |
| A02-59 (alta) | arreglado | `Semilla` corre las apariciones; `TOT-SEC-COMPLETA-BOT` (10 semillas), `TOT-SEC-REPETIBLE` |
| A02-60 (alta) | arreglado | Daño según velocidad, nada por debajo de 18 m/s; `TOT-SEC-MOTO`, `TOT-SEC-ARCO`. Los árboles quedan fuera del corredor y no tienen colisión propia |
| A02-61 | arreglado | `TOT-SEC-CONTROL` |
| A02-62 | arreglado | Los que escapan se retiran sin contar; `TOT-SEC-CONTROL` mira que no sume bajas sin disparar |
| A02-63 | arreglado | Horizonte estable, oleaje, tornado (`TOT-SEC-MOTO-BOSQUE`), huracán (`TOT-SEC-HURACAN`) y entrada por `ComandoDeJugador` (`TOT-SEC-COMANDO`). El agua no sube ni cambia el recorrido con el huracán |
| A02-64 (baja) | arreglado en lo señalado | Partículas reutilizadas (`TOT-SEC-PARTICULAS`) y mayúsculas sin tilde. Enemigos, marcas de aviso y sonidos se siguen creando y destruyendo |

## Auditoría A04

| Id | Estado | Cómo se comprueba |
|---|---|---|
| A04-09 (media) | arreglado | La semilla elige encuentros, lados y distancias; rápidos en la lancha y viento en el helicóptero cambian la duración; el bot medio cae a veces. `TOT-SEC-SEMILLAS`; sin hacer nada se pierde (`TOT-SEC-COMPLETA-PIERDE`) |

## Adelanto del auditor (27-12, leyó hasta dac510af)

| Punto | Estado | Cómo se comprueba |
|---|---|---|
| 1. A fondo duraba menos de 4 min | arreglado: moto 7500 m, lancha 6300 m | `TOT-SEC-DURACION-A-FONDO` |
| 2. Semilla siempre 1234 al jugar | arreglado: cada partida sortea la suya; fija solo en pruebas y piloto automático | `TOT-SEC-SEMILLA-DE-PARTIDA` y el recorrido (REINICIAR cambia la semilla) |
| 3. `Bajas` contaba a los que se van | ya arreglado (A02-62, da1db901) | `TOT-SEC-CONTROL` |
| 4. Choque de moto con daño fijo | ya arreglado (A02-60, da1db901) | `TOT-SEC-MOTO` |
| 5. `TOT-SEC` fuera de `ChecksTotal` | ya arreglado: los ids empiezan con `TOT-SEC-` | `ChecksTotal.CorrerTodos -tot TOT-SEC` corre 14 |

## Auditoría A07

| Id | Estado | Cómo se comprueba |
|---|---|---|
| A07-06 (media) | arreglado | El compañero lleva la velocidad y vuelve a su puesto; `TOT-SEC-COMPANERO` |
| A07-01 (alta, con sub17) | mi parte del enganche hecha; faltan los nombres | `SP.Secuencias.MisionDeCampana.Lanzar(id, gano => ...)` con id `moto`, `lancha` o `artillero`; `TOT-SEC-CAMPANA` y el recorrido. Los personajes se cambian cuando sub17 pase la lista |
| Basura por cuadro (sub06) | baja, no llega a 0 (roja conocida) | Medido con el `MedirEscenas` de sub06 (`gc_nuevos`): moto 113 → 24 B, lancha 387 → 29 B, artillero 143 → 25 B. Queda lo que pide crear cada enemigo nuevo y sus piezas |

Para sub07: el paso "LLEGA AL CONTROL" sugiere la tecla W, que en lancha y helicóptero ya no acelera.

## Auditoría A08

| Id | Estado | Cómo se comprueba |
|---|---|---|
| A08-06 (media) | partículas y arreglos arreglados; la basura no es 0 | `TOT-SEC-PARTICULAS`. `MedirEscenas` sobre la base actual: mediana 34 B por cuadro en las tres; `gc_nuevos` medio moto 27, lancha 127 (tiene un pico de 52 KB), helicóptero 16. Cada enemigo nuevo todavía crea y destruye sus piezas |

## Video

Clips en `Video/` (`moto`, `lancha`, `artillero`: .mp4, .log.txt, .player.log.txt, .tsv), grabados del ejecutable con el build `47cabed3`.
Piloto: `Assets/ZzGrabador/GrabadorSecuencias.cs`. Dibujo por software, 960×540 a 12 cuadros por segundo, juega el piloto automático.
Los personajes usan los nombres de la campaña (Aldana, Vega, Ríos, Kes).

## Estado tras fusionar coord-total 63a41f99

Basura: queda la solución de sub06 (`EscribirMarcador` + `TextoSinBasura`) más reutilización de partículas, marcas, materiales y mallas.
`TOT-REN-SEC-MOTO` 65 B, `-LANCHA` 143 B, `-ARTILLERO` 42 B (tope 0: siguen rojas). Suite: pasa. Coherencia: 441 OK y 13 fallas
(las 3 de basura de vehículos; el resto de otros módulos: bestiario, dificultad adaptativa, rendimiento).

## Basura por cuadro a 0 (28-12)

Con `claude/coord-total` c60403a0 fusionada. Enemigos, proyectiles, partículas, marcas, trazos, materiales, sonidos y figuras de efectos se
preparan al cargar y se reutilizan (`TOT-SEC-RESERVA`, `TOT-SEC-PARTICULAS`). `MedirEscenas`, 6 corridas de las tres escenas (cada corrida
sortea su semilla): `gc_nuevos` 0 B en 14 de 18 medidas y 1 B en las otras 4. El artillero daba 234 B por un aviso que se sintetizaba al
primer uso y por los enemigos nuevos. `rendimiento_medicion.tsv` (de sub06) no lo toqué: `TOT-REN-SEC-*` sigue roja hasta que se vuelva a
versionar. Los clips de `Video/` son anteriores; el comportamiento de juego no cambió (mismos resultados con las 10 semillas).

## Límites
- La dificultad está medida con bots. Falta que la juegue una persona. A fondo se cae bastante más que a velocidad normal.
- Las oleadas comunes se repiten a lo largo del recorrido; las situaciones nuevas las cortan.
- Música y voces las lleva sub05. No enganchado a la dificultad adaptativa (sub02).
- Del plan §10 faltan: drones en la moto, troncos flotantes en la lancha, azoteas en el helicóptero.
- La entrada pasa por `ComandoDeJugador`, pero la autoridad de red (quién decide daño y apariciones) no está implementada en las secuencias.
- El player probado tiene solo menú, carga y las tres misiones; no es la build completa del juego.

## Archivos ajenos o compartidos
Ninguno de mi parte. sub05, sub07, sub08 y sub18 tienen enganches en `Secuencias/`; se conservaron.

## Visto y no tocado (para el coordinador)
Antes de la fusión, en el menú del Editor, el botón CATÁSTROFES queda encima del botón del MOBA (captura `sub16_capturas/menu_solapado.jpg`).
