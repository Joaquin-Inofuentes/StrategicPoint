# sub16 · Misiones en vehículo (`S/Secuencias/`)

## Qué hace ahora
Moto, lancha y artillero duran entre 4 y 8 minutos, con 4 o 5 puntos de control. El arma se recalienta. La pausa tiene "Horizonte estable".

## Cómo se prueba
- `Tools/Linux/unity_cola.sh sec -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh COH-SEC`
- `XVFB=1 Tools/Linux/unity_cola.sh veh_play -executeMethod SP.EditorTools.BuilderSecuencias.JugarTodas -secuenciaauto <carpeta>`
- Igual con `-secuenciarecorrido <carpeta>`: menú → carga → misión → pausa → resultado con teclado y mouse virtuales.
- Player: `-executeMethod SP.EditorTools.BuilderSecuencias.ConstruirPlayerDePrueba`, luego `Logs/veh_build/misiones.x86_64 -secuenciarecorrido <carpeta>`.

## Medido (27-12-2026)
- COH-SEC (8) y TOT-SEC (7) en verde. Coherencia completa: 292 OK y 0 fallas. Suite: pasa (con `claude/coord-total` 86e72506 fusionada).
- TOT: `-executeMethod SP.EditorTools.ChecksTotal.CorrerTodos -tot TOT-SEC`.
- Bot medio (0,4 s de reacción, error de puntería, se le pasa el 22 % de los peligros), 10 semillas. Gana 10/10 y recibe daño 10/10.

| Misión | Duración | Daño medio | Caídas en 10 corridas |
|---|---|---|---|
| moto | 263–374 s | 363 | 12 |
| lancha | 256–259 s | 94 | 0 |
| artillero | 273–325 s | 199 | 3 |

- Sin hacer nada se pierde en las 10 semillas.
- Recorrido con entrada simulada: 0 fallas en el Editor (repetido tras los últimos cambios). El player de Linux se probó antes de la fusión.
- El recorrido no juega los minutos de cada misión a mano: ese tramo lo vuela el piloto automático.

## Auditoría A02

| Id | Estado | Cómo se comprueba o por qué |
|---|---|---|
| A02-58 (bloqueante) | arreglado | `TOT-SEC-DURACION` y COH-SEC-01..03 exigen 240–480 s |
| A02-59 (alta) | arreglado | `Semilla` corre las apariciones; `TOT-SEC-COMPLETA-BOT` (10 semillas), `TOT-SEC-REPETIBLE` |
| A02-60 (alta) | arreglado | Daño según velocidad, nada por debajo de 18 m/s; `TOT-SEC-MOTO`, `TOT-SEC-ARCO`. Los árboles quedan fuera del corredor y no tienen colisión propia |
| A02-61 | arreglado | `TOT-SEC-CONTROL` |
| A02-62 | arreglado | Los que escapan se retiran sin contar; `TOT-SEC-CONTROL` mira que no sume bajas sin disparar |
| A02-63 | sigue en parte | Hechos: horizonte estable y oleaje en la mira de la lancha. Faltan tornado en la moto, huracán en la lancha y entrada por `ComandoDeJugador` |
| A02-64 (baja) | sigue | Partículas sin pool y tildes en textos del HUD |

## Límites
- La dificultad está medida con bots. Falta que la juegue una persona; la lancha es la más blanda (0 caídas).
- La duración larga se logra con más recorrido y las mismas oleadas (tiran más seguido hacia el final), sin situaciones nuevas.
- Sin música ni voces en las cinemáticas. No enganchado a la dificultad adaptativa (sub02).
- Del plan §10 faltan: rampas, vados, drones y tornado en la moto; oleaje en la mira y huracán en la lancha; helicóptero rival.
- El player probado tiene solo menú, carga y las tres misiones; no es la build completa del juego.

## Archivos ajenos o compartidos
Ninguno de mi parte. sub05, sub07, sub08 y sub18 tienen enganches en `Secuencias/`; se conservaron.

## Visto y no tocado (para el coordinador)
Antes de la fusión, en el menú del Editor, el botón CATÁSTROFES queda encima del botón del MOBA (captura `sub16_capturas/menu_solapado.jpg`).
