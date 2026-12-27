# sub16 · Misiones en vehículo (`S/Secuencias/`)

## Qué hace ahora
Moto, lancha y artillero duran entre 4 y 8 minutos, con 4 o 5 puntos de control. El arma se recalienta. La pausa tiene "Horizonte estable".

## Cómo se prueba
- `Tools/Linux/unity_cola.sh sec -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh COH-SEC`
- `XVFB=1 Tools/Linux/unity_cola.sh veh_play -executeMethod SP.EditorTools.BuilderSecuencias.JugarTodas -secuenciaauto <carpeta>`
- Igual con `-secuenciarecorrido <carpeta>`: menú → carga → misión → pausa → resultado con teclado y mouse virtuales.
- Player: `-executeMethod SP.EditorTools.BuilderSecuencias.ConstruirPlayerDePrueba`, luego `Logs/veh_build/misiones.x86_64 -secuenciarecorrido <carpeta>`.

## Medido (27-12-2026)
- COH-SEC-01 a 13 en verde. Coherencia completa: 269 OK y 2 fallas ajenas (COH-AMB-06, COH-BES-12).
- Suite: las mismas 4 fallas de higiene de la línea base, con los mismos números.
- Bot medio (0,4 s de reacción, error de puntería, se le pasa el 22 % de los peligros), 10 semillas. Gana 10/10 y recibe daño 10/10 en las tres.

| Misión | Duración | Daño medio | Caídas en 10 corridas |
|---|---|---|---|
| moto | 263–324 s | 327 | 7 |
| lancha | 256–257 s | 82 | 0 |
| artillero | 273 s | 156 | 0 |

- Sin hacer nada se pierde en las 10 semillas.
- Recorrido con entrada simulada: 81 pasos OK y 0 fallas, en el Editor y en un player de Linux.
- El recorrido no juega los minutos de cada misión a mano: ese tramo lo vuela el piloto automático.

## Límites
- La dificultad está medida con bots. Falta que la juegue una persona; la lancha es la más blanda (0 caídas).
- La duración larga se logra con más recorrido y las mismas oleadas (tiran más seguido hacia el final), sin situaciones nuevas.
- Sin música ni voces en las cinemáticas. No enganchado a la dificultad adaptativa (sub02).
- Del plan §10 faltan: rampas, vados, drones y tornado en la moto; oleaje en la mira y huracán en la lancha; helicóptero rival.
- TOT-SEC-CONTROL la cubre COH-SEC-05. TOT-SEC-MOTO (árboles y corredor) no tiene prueba propia: el carril está limitado por código.
- El player probado tiene solo menú, carga y las tres misiones; no es la build completa del juego.

## Archivos ajenos o compartidos
Ninguno.

## Visto y no tocado (para el coordinador)
En el menú del Editor, el botón CATÁSTROFES queda encima del botón del MOBA (captura `sub16_capturas/menu_solapado.jpg`).
