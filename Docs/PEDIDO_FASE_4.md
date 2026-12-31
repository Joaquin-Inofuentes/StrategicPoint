# Fase 4: pedido del usuario (31/12), ordenado

Proyecto Unity `StrategicPoint`, publicado en https://mmojoaco.itch.io/strategicpoint (WebGL). Textos en español con voseo.
Cada punto tiene un **Listo cuando** que hay que demostrar (prueba de coherencia, captura o video corto).
El video final largo queda fuera: no grabarlo.

## A. Estabilidad (primero)
- A1. Campaña: la primera escena de diálogos está rota y la cinemática del helicóptero se traba. **Listo cuando** se juega de punta a punta sin cortes ni tirones de más de 200 ms.
- A2. La historia contada con tarjetas está rota. **Listo cuando** todas las tarjetas se ven, avanzan y cierran.
- A3. Todos los modos inician, se juegan y terminan. Ninguna pantalla negra ni traba. **Listo cuando** hay una pasada automática por cada modo y mapa sin errores de consola.
- A4. La pantalla de carga se queda al menos 2 s **después** de que la escena está lista, para que al salir ya se vea el juego o la cinemática andando.
- A5. Ctrl+W cerró la pestaña. El navegador no deja anular Ctrl+W en una pestaña normal: pedir confirmación al salir (`beforeunload`) y usar Keyboard Lock en pantalla completa. Cambiar cualquier atajo del juego que use Ctrl.

## B. Pausa (ESC), en todas las pantallas y modos
- Siempre, en este orden y arriba de todo lo demás: **Continuar, Reiniciar, Configuraciones, Volver al menú**.
- Botón en una esquina para volver a pantalla completa.
- Configuraciones incluye controles, horizonte estable y el resto de las opciones actuales.

## C. Disparo (todos los modos donde se dispara)
- C1. Zoom con clic derecho.
- C2. El cursor del modo clásico viejo, en todos: marca visual de impacto en el enemigo, marca de destrucción, munición restante o sobrecalentamiento.
- C3. Desgaste visible (daño progresivo) en vehículos propios, aliados y enemigos.

## D. Lancha
- Tramos a la mitad de largo.
- Más variedad: enemigos que sueltan bombas, tiburones, más tormentas, olas que empujan de frente y en diagonal, curvas del río, escombros y rocas como obstáculos.
- Las bombas que hago explotar yo o los tiburones dañan también a las lanchas enemigas.

## E. Helicóptero
- Cada tanto aparece un tren sobre sus vías con vagones de carga con enemigos. Al eliminarlos, el tren frena y queda atrás para que se recargue (vuelva a usarse más adelante).
- Motos enemigas. Drones que llegan desde todas las direcciones. Más variedad en general.

## F. RTS
- Quitar el panel de órdenes de la izquierda ("conmigo", "defender").
- Se crean solas unidades de bajo consumo; el jugador elige cuántas comprar cada tanto.
- Todas actúan solas salvo orden. Orden de ir a un punto: van. Apuntar a una unidad y **mantener Q**: me sigue. Repetir la Q: vuelve a actuar sola.

## G. Modelos
- Revisar y mejorar la geometría de todos los tanques.
- La vaca se ve aplastada. Revisar escala y forma de todos los animales, y que puedan recibir daño.
- Zombis: el 4.º soldado solo tiene armas, sin cuerpo.
- **Listo cuando** hay una lámina con todos los animales, tanques y soldados del modo zombi.

## H. Audio
- Voces para todo, con distintos tonos según el personaje.
- Zombis: revisar sonidos; sonidos de zombi y de impacto de internet **solo con licencia que permita redistribuir (CC0 o equivalente)**, anotada en `Resources/Audio/.../CREDITOS.txt` (el repo es público).
- El usuario va a mandar audios nuevos (introducción, loop de acción, calma, menú, selector). Dejar los enganches listos con esos nombres y reemplazar cuando lleguen.

## I. Cooperativo y online (un solo lobby para todo lo que sea en línea)
Supuesto: el pedido repite el mismo flujo para "cooperativo" y "online"; se implementa una vez.
Stack: Unity WebGL + Photon Fusion. `MAX_PLAYERS` 4, `INVITE_TTL_SEC` 20, `BULK_INVITE_CD_SEC` 15, `PLAYER_REJECT_CD_SEC` 30, presencia: latido cada 10 s, vence a los 25 s.

**Pantallas**
- Entrada: solo **Crear sala** y **Unirse a sala**. Todo simple, con fundidos, animaciones y sonidos (incluido el de invitación).
- Creador: lista **En la sala** y lista **Disponibles** (conectados en inicio, selector o lobby; fuera de sala y de partida), botón **Invitar** por fila, **Invitar a todos** al pie y **Empezar**.
- Invitado o quien entra: pantalla de boxeo para pegarle a la bolsa, lista de los que están y quién es el dueño.
- Quien está disponible recibe un aviso con Aceptar / Rechazar, nombre del creador, cupo y barra de tiempo (hasta 3 a la vez).

**Estados**
- Presencia: `AVAILABLE, IN_ROOM, IN_MATCH, IN_SOLO, OFFLINE`. Solo `AVAILABLE` figura en Disponibles.
- Invitación por (sala, jugador): `IDLE, SENDING, PENDING, ACCEPTED, REJECTED, EXPIRED, CANCELLED`. Se muestra "Solicitud enviada", "Pendiente (hace X s)", "Rechazada (hace X s)", "Sin respuesta (hace X s)".
- Rechazo: 30 s sin reenviar. Sin respuesta: 10 s.

**Reglas**
- "Invitar a todos" solo a los `IDLE`, máximo 20 (los más recientes), con cuenta regresiva.
- Entrar a mano cancela la invitación previa. Aceptar una cancela las demás.
- Tiempos con reloj monótono local; nunca restar relojes de equipos distintos.
- Opción `allowInvites` (encendida por defecto).

**Casos borde (con prueba cada uno)**
Dos aceptan el último cupo ("Sala llena" al segundo); el creador empieza o cierra con invitaciones pendientes; invitaciones de varias salas; pestaña cerrada sin aviso; caída del creador (la sala se cierra, todos vuelven a disponibles con aviso); recarga F5 (mismo `sessionClientId` en `sessionStorage`, sin duplicados).

**Entregables**: DTOs mínimos (`PlayerPresence, RoomState, InviteRecord`), protocolo de eventos, lógica separada de la vista (MVC + bus de eventos) y matriz de pruebas.

## Reglas comunes
- Antes de programar: `Tools/Linux/instalar_unity.sh` y `git lfs pull -I "Assets/**,Packages/**,ProjectSettings/**"`.
- No saltear ni aflojar pruebas. Referencia: 753 de 765 (12 rojas conocidas: TOT-DDA y TOT-REN). Ninguna nueva.
- Métricas solo de Unity, por el proxy existente. En pruebas, bloquear `*.unity3d.com`.
- Nunca commitear: `Assets/Photon`, el App ID, `Assets/csc.rsp`, cambios de Photon en `manifest.json` y `ProjectSettings.asset`, claves.
- Informes: "**Resumen:**" (unas 10 palabras) y después por qué, cómo y cuándo. Horas de Buenos Aires.

## Agregado del 31/12 (19:56, Buenos Aires)
Textual: «Ok agrega voces en donde faltan y testes todo y agrega que no haya diálogo sin voz y siempre con mvc muy claro y bus event».
- Ningún diálogo sin voz, tampoco los que llevan nombres o números. **Listo cuando** una prueba recorre todos los diálogos y falla si a uno le falta la voz o si su texto cambió.
- Quien muestra un diálogo publica un evento; un controlador elige la voz y una vista la reproduce. **Listo cuando** no quedan llamadas directas al audio de voces fuera de esa vista.
- El peso puede pasar de 15 MB, informando peso y memoria en la web.
