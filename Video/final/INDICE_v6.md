# Indice del video final

Duracion total: 01:15:21.500

| Empieza | Capitulo | Modo (bot) | Segundos |
|---|---|---|---|
| 00:00:03.000 | Menú principal, MODOS y CONTENIDO | u_menu | 93 |
| 00:01:39.000 | Tutorial | u_tutorial | 73 |
| 00:02:55.000 | Campaña · Nivel 1 (con civiles) | u_n1 | 170 |
| 00:05:48.000 | Campaña · Nivel 2 · Operación | u_n2 | 240 |
| 00:09:51.000 | Campaña · Nivel 3 · El puente | n3 | 90 |
| 00:11:24.000 | Campaña · Nivel 3 · sin modo dios | n3_sindios | 165 |
| 00:14:12.000 | Campaña · Nivel 4 · La refinería | n4 | 88 |
| 00:15:43.000 | Campaña · Nivel 5 · La antena | n5 | 90 |
| 00:17:16.000 | Campaña · Nivel 5 · sin modo dios | n5_sindios | 160 |
| 00:19:59.000 | Historia de la campaña | historia | 86 |
| 00:21:28.500 | La Libreta · Acto 1 · Monte y lluvia | libreta_a1 | 54 |
| 00:22:25.500 | La Libreta · Acto 2 · Islas del sur | libreta_a2 | 43 |
| 00:23:11.500 | La Libreta · Acto 3 · Arena negra | libreta_a3 | 50 |
| 00:24:04.500 | La Libreta · Acto 4 · Ciudad partida | libreta_a4 | 85 |
| 00:25:32.500 | La Libreta · Acto 5 · Cascos azules | libreta_a5 | 54 |
| 00:26:29.500 | Dominio · soldado único y tienda nueva | u_dominio | 130 |
| 00:28:42.500 | Dominio · Bruma | u_bruma | 90 |
| 00:30:15.500 | Sal Negra · Capítulo 1 | z1 | 80 |
| 00:31:38.500 | Sal Negra · Capítulo 2 | z2 | 80 |
| 00:33:01.500 | Sal Negra · Capítulo 3 | z3 | 80 |
| 00:34:24.500 | Sal Negra · Capítulo 4 | z4 | 80 |
| 00:35:47.500 | Sal Negra · Capítulo 5 | z5 | 80 |
| 00:37:10.500 | Sal Negra · Capítulo 6 | z6 | 80 |
| 00:38:33.500 | Sal Negra · Capítulo 7 | z7 | 80 |
| 00:39:56.500 | Sal Negra · Olas clásicas | u_zolas | 90 |
| 00:41:29.500 | Horda · olas con tu escuadra (modo nuevo) | horda_rio | 148 |
| 00:44:00.500 | MOBA · Cruce de Vías | moba | 85 |
| 00:45:28.500 | RTS · bandos emparejados | u_rts | 150 |
| 00:48:01.500 | Captura la bandera · Río | u_bandera | 120 |
| 00:50:04.500 | Captura la bandera · Cantera | u_cantera | 100 |
| 00:51:47.500 | Vehículos · Moto | moto | 85 |
| 00:53:15.500 | Vehículos · Lancha | lancha | 85 |
| 00:54:43.500 | Vehículos · Artillero | artillero | 85 |
| 00:56:11.500 | Clima · Vías | vias | 85 |
| 00:57:39.500 | Clima · Temporal | temporal | 85 |
| 00:59:07.500 | Bestiario · Desfile | desfile | 75 |
| 01:00:25.500 | Bestiario · Polígono | poligono | 60 |
| 01:01:28.500 | Galerías de los catálogos | galerias | 280 |
| 01:06:11.500 | Catálogos en juego · Nivel 3 | mil_n3 | 80 |
| 01:07:34.500 | Catálogos en juego · Olas | mil_olas | 80 |
| 01:08:57.500 | Catálogos en juego · Dominio | mil_dominio | 80 |
| 01:10:20.500 | La Plaga en las olas (de fábrica) | vida_plaga | 90 |
| 01:11:53.500 | La Plaga en Sal Negra · Capítulo 5 | vida_plaga_z5 | 115 |
| 01:13:51.500 | Fauna y catálogos en Dominio (de fábrica) | vida_fauna | 90 |

## Qué es este video (versión 6, 28/12 14:10 UTC)

- 44 tramos. Cada tramo lo juega el bot del grabador dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos y al final un cartel de cierre.
- Nuevo contra la versión 5, grabado del ejecutable de `80982c0e` (segunda entrega de la unificación):
  - **Horda** (00:41:29): el modo zombi nuevo, olas de infectados con la escuadra de la campaña en tercera persona, con órdenes, tienda y créditos. Mapa Río, 3 olas superadas y la cuarta en curso.
  - **Tutorial, Operación y olas clásicas** regrabados: Operación y el tutorial ya crean sus soldados con la fábrica única. Operación llega hasta la fase Resistir.
- Igual que en la versión 5: menú, La Libreta (cinco actos), Dominio, Bruma, RTS, bandera y Nivel 1 son del ejecutable de `29d7fddc`; el resto es anterior.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que no está o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| Modo zombi "como la campaña" | Lo cumple solo la Horda, que es un modo nuevo. Sal Negra (7 capítulos) y las olas clásicas siguen con el motor viejo: primera persona, sin órdenes ni tienda de soldados. La Horda se grabó en un solo mapa de los cuatro y con MODO DIOS. |
| Caído 10 s y muerte definitiva | Rige solo en Dominio, bandera y RTS. En campaña, niveles, Operación y La Libreta el caído espera sin límite, como antes. |
| Cooperativo en línea | No aparece jugado: el video es de un solo jugador. Está probado con bots (campaña, modos y Horda; 20 partidas registradas por WebSocket); falta la prueba con personas, y por UDP no se pudo probar en este entorno. |
| Bestiario | La pantalla del clip dice "101 tipos". Corregido el 28/12 15:50 UTC: los tipos se rehicieron y el primer juez independiente midió 110 de 112 (antes, 87); el juego ya muestra 110. La auditoría A14 lo deja pendiente de confirmación porque ese juez publicó su lista de fallas mientras se ajustaban fichas; hay un segundo juez midiendo sobre el catálogo congelado. |
| La Libreta | Cinco misiones de 45, con MODO DIOS: muestran que se pueden terminar, no que la dificultad esté bien. |
| Campaña jugada por pilotos de prueba | Corregido el 28/12 15:50 UTC: son 9 de 12 capítulos ganados sin forzar la victoria (no 10); sin ganar: tutorial, Nivel 5 y Dominio. En el video, Nivel 1 y Operación van con MODO DIOS y no terminan dentro del tope. |
| Civiles | Encendidos solo en Nivel 1. En Operación quedaron apagados por una medición de rendimiento que otra máquina no confirma; se está re-midiendo. |
| Dominio y Bruma | El bot del grabador pierde. |
| RTS y bandera | Las partidas no terminan dentro del tope. En espejo el azul ganó 7 de 11 en RTS: sin demostrar que quedó parejo. Falta la reserva de soldados (basura por cuadro en rojo). |
| Dificultad adaptativa | Apagada de fábrica: en Dominio no ayuda (dos pruebas en rojo). |
| Versiones | Tramos de tres ejecutables (`80982c0e`, `29d7fddc` y anteriores). No es una sola versión del juego. |
| Sonido | -17,1 LUFS, pico real -0,8 dBFS (meta -1,5, no alcanzada). |
