# Fase 4, área I: lobby único para todo lo que es en línea

**Resumen:** Lobby único listo y probado sobre Photon; falta probar WebGL.

**Por qué:** había una sala que solo servía con un código y no mostraba nombres ni quién estaba conectado. **Cómo:** la lógica está separada de las pantallas y habla por un canal común; la sala de siempre (`SesionEnRed`) sigue siendo la que juega. **Cuándo:** 31/12/2026, hora de Buenos Aires, rama `claude/f4-online`.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| Entrada con Crear sala y Unirse a sala | sí | F4-I-20, F4-I-23, capturas | |
| Creador: En la sala, Disponibles, Invitar, Invitar a todos, Empezar | sí | F4-I-20 a 22, cuatro procesos | |
| Espera con boxeo, quiénes están y quién es el dueño | sí | F4-I-24, cuatro procesos | |
| Carteles con Aceptar, Rechazar, creador, cupo y barra (hasta 3) | sí | F4-I-25, F4-I-06, cuatro procesos | nadie apretó las teclas de verdad: se probó lo que hacen |
| Todas las partidas que ya se jugaban en red | sí, se llega a todas con las flechas de modo y mapa | F4-I-22; Puente Cortado jugado de a dos por sockets | |
| Presencia, invitaciones, tiempos y casos borde | sí | F4-I-01 a 19 y dos guiones con procesos | |
| Canal de presencia sobre Photon (`CanalFusion`) | sí | cuatro procesos sobre Photon (región `sa`, `-redwss`) | UDP: este contenedor lo bloquea |
| Sonidos propios reemplazables | sí | F4-I-25 (se pide el sonido) | nadie los escuchó |
| WebGL | escrito (`sessionStorage`) | la biblioteca del navegador, con un reemplazo en Node | no se armó ni se probó un WebGL |

## Probado sobre Photon
Fusion 2.0.12, players de Linux por WebSocket seguro. Los dos guiones de abajo, en verde. Tiempos desde este contenedor: conectar al canal 4 a 4,5 s, abrir la sala unos 2,5 s, aceptar y estar adentro 3 a 3,3 s. Puente Cortado (203) de a dos también quedó en verde con el protocolo nuevo.

- **Las dos conexiones del creador** (presencia y sala) conviven sin problema. Si alguna vez la sala no abriera, el lobby suelta el canal y prueba una vez más; ese respaldo solo se probó simulado (F4-I-17).
- **Error que solo se vio con Photon:** en modo Shared, Fusion informa como remitente de un mensaje al que lo recibe. Las invitaciones no llegaban. Ahora el remitente viaja en el mensaje. Consecuencia: un cliente modificado podría hacerse pasar por otro; el juego ya estaba pensado para jugar entre conocidos.
- **No probado:** WebGL (el navegador de este contenedor no llega a Photon), UDP, Windows, ni más de cuatro personas conectadas.

## Qué se probó con procesos de verdad
`Tools/Online/probar_lobby.sh`: cuatro players de Linux que tocan los botones de las pantallas, unidos por sockets de la misma máquina o, con `RED_EXTRA="-redphoton -redwss"`, por Photon. Todo en verde de las dos formas:
- invitar, "Solicitud enviada", "Pendiente", aceptar y entrar;
- rechazar y volver a invitar a los 30,0 s;
- entrar con el código en minúsculas;
- un invitado muere sin avisar, vuelve con el mismo id, figura una sola vez y vuelve a entrar;
- empezar con una invitación pendiente: el cartel se va y los tres cargan la partida.

Con `probar_lobby.sh caida caida`, el creador muere: el de adentro vuelve a la entrada con "La sala se cerró: el creador se fue" y queda disponible, y el cartel del otro se va. Por sockets y por Photon la caída se nota en menos de un segundo; sin aviso de la red son 25 s (F4-I-08).

## Usuarios simultáneos de Photon
La presencia es una sesión Shared invisible (`SP-MENU-…`). Se descartó publicar a cada persona en la lista de salas: también ocupa una conexión y no deja mandarle una invitación a nadie.

| Dónde está | Conexiones |
|---|---|
| Menú, recibiendo invitaciones | 1 |
| Creador armando la sala | 2 |
| Invitado en la sala | 1 (suelta el canal al entrar) |
| En partida | 1, igual que antes |
| Jugando solo, 5 minutos sin tocar nada, o con invitaciones apagadas | 0 |

- **Ojo:** cada visita que abre el menú ocupa un lugar del plan. Si el plan se llena, no se puede ver quién está ni crear salas hasta que alguien se vaya.
- Hasta 60 personas por sesión de presencia y 5 sesiones. Las de sesiones distintas no se ven entre sí; el código funciona siempre.
- Los latidos van solo a quien tiene una sala abierta. Con 20 personas mirando el menú y ninguna sala, no viaja ningún mensaje (F4-I-14).
- Si el canal falla se reintenta a los 5, 10, 20… hasta 120 s y mientras tanto se juega con el código (F4-I-15).

## Protocolo de eventos
Canal común. Cada mensaje empieza con versión y tipo (512 bytes como mucho); lo ilegible o de otra versión se ignora. Nunca viaja una hora: solo duraciones.

| Mensaje | De → a | Lleva |
|---|---|---|
| Presencia | todos → todos al cambiar; latido cada 10 s a los creadores | id, recarga n.º, nombre, estado, permite invitaciones, sala |
| Invitar | creador → jugador | número, sala, creador, cupo, partida, segundos de vida |
| Recibida | jugador → creador | pasa de `SENDING` a `PENDING` |
| Aceptar / Rechazar | jugador → creador | número y motivo |
| Entrar | creador → jugador | **el código, recién acá**: rechazar no lo revela |
| Negada / Cancelar | creador → jugador | llena, cerrada, empezó, venció, ya entró |

El creador reserva el lugar 20 s al que acepta. La sala tiene su propio tope de cuatro, así que tampoco entran cinco con el código.

**DTO:** `PlayerPresence`, `RoomState`, `InviteRecord` en `Scripts/Red/Lobby/Contratos.cs`. **Lógica:** `ControladorDeLobby` y `SalaDeLobby`. **Bus:** `BusDeLobby`. **Pantallas:** `Scripts/UI/Lobby/`.

## Matriz de pruebas
| Caso | Prueba | Con procesos |
|---|---|---|
| Dos aceptan el último cupo | F4-I-03 | |
| Empezar con invitaciones pendientes | F4-I-04 | sí |
| Cerrar con invitaciones pendientes | F4-I-05 | |
| Invitaciones de varias salas | F4-I-06, 25 | |
| Pestaña cerrada sin aviso | F4-I-07 | sí |
| Caída del creador | F4-I-08 | sí |
| F5 y pestaña duplicada | F4-I-09 | sí (F5) |
| Tiempos 20, 30 y 10 s, y aceptar en el último segundo | F4-I-10 | sí (30 s) |
| Invitar a todos: 20, los más recientes, cada 15 s | F4-I-11 | en parte |
| Entrar a mano cancela la invitación | F4-I-12 | |
| Aceptó y no llegó | F4-I-13 | |
| Mensajes malos o de un tercero | F4-I-16 | |

Los relojes de las máquinas simuladas están corridos miles de segundos entre sí: si algo restara horas de dos equipos, fallarían todas.

## Falla intermitente del guion: era de la prueba
Al coordinador le falló "se puede reinvitar al que rechazó" a los 12,3 s. Se reprodujo igual (12,9 s) corriendo dos guiones a la vez: el canal de Photon es uno para todos, y la fila que mostraba INVITAR era del CLIENTE2 **de la otra corrida**. El rechazo propio seguía guardado; la prueba busca por nombre y encontró al recién llegado. Cinco corridas aisladas del mismo código habían dado verde.

Arreglo: cada corrida usa un canal e ids propios (`-redcanal`), así tampoco les aparece a los jugadores. Después: cinco seguidas en verde y tres a la vez, también. F4-I-19 cubre dos personas con el mismo nombre.

Buscando la causa apareció **un error del juego**: un aviso de "disponible" mandado justo antes de entrar podía llegar después y sacar de la sala al que recién entraba. F4-I-18 fallaba y ahora pasa.

## Error encontrado por las pruebas
Un mensaje de pocos bytes con un largo de texto inventado hacía que Unity pidiera gigas de memoria y se cerrara el juego. Los textos del lobby y de la sala ahora se leen con tope (`TextoDeRed`). Después se pasaron también las lecturas de todos los modos (F4-I-26 vigila que nadie vuelva a usar `ReadString`). El formato no cambió: se probó sobre Photon con Puestos (401), RTS en equipo (405) y Sal Negra 2.

## Decisiones
- **Carteles sin mouse:** el primero de la pila se contesta con Y o N, o en el mando con Y (arriba) o X (izquierda); el botón lo dice. No responde mientras se escribe el código ni hasta que el cartel terminó de entrar.
- **Nombres al azar** ("PUMA 11"): no se piden datos ni se muestra texto libre entre desconocidos.
- Sin Photon, al crear una sala aparecen tres compañeros de práctica para probar cómo se invita; el segundo rechaza la primera vez.
- Aceptar una invitación cancela las demás al instante, aunque después salga "Sala llena".
- En la sala se toleran 25 s de silencio (antes 10), para poder cambiar de pestaña y pasar el código. Falta ver qué hace cada navegador con la pestaña oculta.
- El protocolo de la sala pasó de 5 a 6: una versión vieja y una nueva no se mezclan.

## Sonidos (para el área H)
Se reemplazan dejando el archivo en `Resources/Audio/Online/`: `invitacion`, `entra`, `sale`, `rechazo`, `empieza`. La invitación ya usa `Audio/UI/invitacion`, del área H; mientras no estén los demás, suenan otros del juego.

## Portón rápido
749 comprobaciones de coherencia, 14 rojas: 13 conocidas y `MIL-PRE-COSTO` (2,07 ms contra 2), que la línea base ya describe como dependiente de la máquina. Se corrió antes de los últimos retoques; después se repitieron la suite, F4-I (23 de 23) y los dos guiones con procesos.

Tras unir `claude/fase4` (con el arreglo de `Estilo.cs`), la suite sale **sin ninguna roja**, F4-I da 26 de 26, y siguen en verde las de red (COH-RED, TOT-RED) y las de inicio. El portón entero no se repitió.

## Archivos ajenos tocados
- `Dominio/DominioDirector.cs`, `Rts/RtsDirector.Red.cs` y `Zombis/Escuadra/SalNegraDirector.Red.cs`: solo la lectura de textos con tope.
- `Campana/PantallaDeLibreta.cs`, una línea: con el lobby encima, ESC ya no cierra también la libreta.

## Repetir
```bash
Tools/Linux/unity_cola.sh coh -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh F4-I
Tools/Linux/unity_cola.sh red -nographics -executeMethod SP.EditorTools.ConstruirRedLocal.Construir
Tools/Online/probar_lobby.sh; Tools/Online/probar_lobby.sh caida caida   # con RED_EXTRA="-redphoton -redwss", sobre Photon
XVFB=1 Tools/Linux/unity_cola.sh cap -executeMethod SP.EditorTools.CapturasDeLobby.Correr -salida Logs/lobby -quit
```
