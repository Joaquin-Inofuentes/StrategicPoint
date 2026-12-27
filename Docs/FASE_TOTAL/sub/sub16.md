# sub16 · Misiones en vehículo (`S/Secuencias/`)

## Qué hace ahora
Moto, lancha y artillero duran entre 4 y 8 minutos, con 4 o 5 puntos de control. El arma se recalienta. La pausa tiene "Horizonte estable".
- **Moto:** troncos, 3 rampas sobre camiones cruzados, 3 vados que frenan y 2 tornados (componente `SP.Ambiente.Tornado`) que cruzan el sendero.
- **Lancha:** minas flotantes, tiradores en la orilla y oleaje que mueve la mira.
- **Artillero:** escolta el convoy, persigue un tren blindado (si llega al paso, embiste al convoy) y pelea con un helicóptero rival.

## Cómo se prueba
- `Tools/Linux/unity_cola.sh sec -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh COH-SEC`
- `XVFB=1 Tools/Linux/unity_cola.sh veh_play -executeMethod SP.EditorTools.BuilderSecuencias.JugarTodas -secuenciaauto <carpeta>`
- Igual con `-secuenciarecorrido <carpeta>`: menú → carga → misión → pausa → resultado con teclado y mouse virtuales.
- Player: `-executeMethod SP.EditorTools.BuilderSecuencias.ConstruirPlayerDePrueba`, luego `Logs/veh_build/misiones.x86_64 -secuenciarecorrido <carpeta>`.

## Medido (27-12-2026)
- COH-SEC (8) y TOT-SEC (12) en verde. Con `claude/coord-total` al 27-12 14:20 UTC fusionada: coherencia completa 340 OK y 0 fallas; suite pasa.
- TOT: `-executeMethod SP.EditorTools.ChecksTotal.CorrerTodos -tot TOT-SEC`.
- TOT-SEC-CONTROL, -REPETIBLE y -MOTO (choque según velocidad) cubren el punto 3 del coordinador.
- Bot medio (0,4 s de reacción, error de puntería, se le pasa el 22 % de los peligros), 10 semillas. Gana 10/10 y recibe daño 10/10.

| Misión | Duración | Daño medio | Caídas en 10 corridas |
|---|---|---|---|
| moto | 266–335 s | 388 | 12 |
| lancha | 250–317 s | 159 | 2 |
| artillero | 264–329 s | 195 | 4 |

- Sin hacer nada se pierde en las 10 semillas.
- Recorrido con entrada simulada (menú → MODOS → En vehículo → misión → pausa → resultado): 85 pasos OK, 0 fallas. El tramo largo de cada misión lo vuela el piloto automático, no la entrada simulada.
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
| A02-63 | sigue en parte | Hechos: horizonte estable, oleaje (`TOT-SEC-LANCHA`), tornado en la moto (`TOT-SEC-MOTO-BOSQUE`). Faltan huracán en la lancha y entrada por `ComandoDeJugador` |
| A02-64 (baja) | sigue | Partículas sin pool y tildes en textos del HUD |

## Auditoría A04

| Id | Estado | Cómo se comprueba |
|---|---|---|
| A04-09 (media) | arreglado | La semilla elige encuentros, lados y distancias; rápidos en la lancha y viento en el helicóptero cambian la duración; el bot medio cae a veces. `TOT-SEC-SEMILLAS`; sin hacer nada se pierde (`TOT-SEC-COMPLETA-PIERDE`) |

## Límites
- La dificultad está medida con bots. Falta que la juegue una persona; la lancha es la más blanda (0 caídas).
- Las oleadas comunes se repiten a lo largo del recorrido; las situaciones nuevas las cortan.
- Música y voces las lleva sub05. No enganchado a la dificultad adaptativa (sub02).
- Del plan §10 faltan: drones y motoristas extra en la moto, troncos flotantes y huracán en la lancha, azoteas en el helicóptero.
- El player probado tiene solo menú, carga y las tres misiones; no es la build completa del juego.

## Archivos ajenos o compartidos
Ninguno de mi parte. sub05, sub07, sub08 y sub18 tienen enganches en `Secuencias/`; se conservaron.

## Visto y no tocado (para el coordinador)
Antes de la fusión, en el menú del Editor, el botón CATÁSTROFES queda encima del botón del MOBA (captura `sub16_capturas/menu_solapado.jpg`).
