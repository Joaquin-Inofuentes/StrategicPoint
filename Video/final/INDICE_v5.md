# Indice del video final

Duracion total: 01:11:07.500

| Empieza | Capitulo | Modo (bot) | Segundos |
|---|---|---|---|
| 00:00:03.000 | Menú principal, MODOS y CONTENIDO | u_menu | 93 |
| 00:01:39.000 | Tutorial | tutorial | 70 |
| 00:02:52.000 | Campaña · Nivel 1 (con civiles) | u_n1 | 170 |
| 00:05:45.000 | Campaña · Nivel 2 · Operación (con civiles y fauna) | u_n2 | 150 |
| 00:08:18.000 | Campaña · Nivel 3 · El puente | n3 | 90 |
| 00:09:51.000 | Campaña · Nivel 3 · sin modo dios | n3_sindios | 165 |
| 00:12:39.000 | Campaña · Nivel 4 · La refinería | n4 | 88 |
| 00:14:10.000 | Campaña · Nivel 5 · La antena | n5 | 90 |
| 00:15:43.000 | Campaña · Nivel 5 · sin modo dios | n5_sindios | 160 |
| 00:18:26.000 | Historia de la campaña | historia | 86 |
| 00:19:55.500 | La Libreta · Acto 1 · Monte y lluvia | libreta_a1 | 54 |
| 00:20:52.500 | La Libreta · Acto 2 · Islas del sur | libreta_a2 | 43 |
| 00:21:38.500 | La Libreta · Acto 3 · Arena negra | libreta_a3 | 50 |
| 00:22:31.500 | La Libreta · Acto 4 · Ciudad partida | libreta_a4 | 85 |
| 00:23:59.500 | La Libreta · Acto 5 · Cascos azules | libreta_a5 | 54 |
| 00:24:56.500 | Dominio · soldado único y tienda nueva | u_dominio | 130 |
| 00:27:09.500 | Dominio · Bruma | u_bruma | 90 |
| 00:28:42.500 | Sal Negra · Capítulo 1 | z1 | 80 |
| 00:30:05.500 | Sal Negra · Capítulo 2 | z2 | 80 |
| 00:31:28.500 | Sal Negra · Capítulo 3 | z3 | 80 |
| 00:32:51.500 | Sal Negra · Capítulo 4 | z4 | 80 |
| 00:34:14.500 | Sal Negra · Capítulo 5 | z5 | 80 |
| 00:35:37.500 | Sal Negra · Capítulo 6 | z6 | 80 |
| 00:37:00.500 | Sal Negra · Capítulo 7 | z7 | 80 |
| 00:38:23.500 | Sal Negra · Olas | zolas | 80 |
| 00:39:46.500 | MOBA · Cruce de Vías | moba | 85 |
| 00:41:14.500 | RTS · bandos emparejados | u_rts | 150 |
| 00:43:47.500 | Captura la bandera · Río | u_bandera | 120 |
| 00:45:50.500 | Captura la bandera · Cantera | u_cantera | 100 |
| 00:47:33.500 | Vehículos · Moto | moto | 85 |
| 00:49:01.500 | Vehículos · Lancha | lancha | 85 |
| 00:50:29.500 | Vehículos · Artillero | artillero | 85 |
| 00:51:57.500 | Clima · Vías | vias | 85 |
| 00:53:25.500 | Clima · Temporal | temporal | 85 |
| 00:54:53.500 | Bestiario · Desfile | desfile | 75 |
| 00:56:11.500 | Bestiario · Polígono | poligono | 60 |
| 00:57:14.500 | Galerías de los catálogos | galerias | 280 |
| 01:01:57.500 | Catálogos en juego · Nivel 3 | mil_n3 | 80 |
| 01:03:20.500 | Catálogos en juego · Olas | mil_olas | 80 |
| 01:04:43.500 | Catálogos en juego · Dominio | mil_dominio | 80 |
| 01:06:06.500 | La Plaga en las olas (de fábrica) | vida_plaga | 90 |
| 01:07:39.500 | La Plaga en Sal Negra · Capítulo 5 | vida_plaga_z5 | 115 |
| 01:09:37.500 | Fauna y catálogos en Dominio (de fábrica) | vida_fauna | 90 |

## Qué es este video (versión 5, 28/12 11:30 UTC)

- 43 tramos. Cada tramo lo juega el bot del grabador dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos y al final un cartel de cierre.
- Nuevo contra la versión 4, todo grabado del ejecutable de la base unificada (`29d7fddc`):
  - **Menú** (00:00:03): MODOS con LA LIBRETA, COOPERATIVO y GALERÍAS, y Configuraciones > CONTENIDO con todos los interruptores.
  - **La Libreta** (00:19:55): la campaña nueva de cinco actos; la primera misión de cada acto, las cinco terminadas con victoria.
  - **Dominio, Bruma, RTS y Captura la bandera** con el soldado único, la tienda de cuatro secciones y la regla de caído 10 segundos y muerte definitiva (en el log: "murió: nadie lo levantó en 10 s").
  - **Nivel 1 y Operación** regrabados sobre la base unificada.
- Sin cambios desde la versión 4: tutorial, Niveles 3 a 5, historia, Sal Negra, olas, MOBA, vehículos, clima, bestiario, galerías, catálogos y La Plaga en juego.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que no está o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| Unificación | Es parcial: el soldado único y el caído 10 s rigen en Dominio, bandera, RTS y La Libreta. En Operación, Nivel 1, tutorial y los niveles viejos todavía NO (en curso). El modo zombi unificado tampoco está: Sal Negra y olas son los de antes. |
| La Libreta | Las cinco misiones se grabaron con MODO DIOS: muestran que se pueden terminar, no que la dificultad esté bien. Son 5 de 45 misiones y duran entre 45 y 85 segundos con el bot. |
| Cooperativo en línea | No aparece jugado: el video es de un solo jugador. Se probó con bots en proceso aparte; falta una prueba con una persona y el transporte de red real no compila en el repositorio. |
| Civiles | Al grabar estaban encendidos en Nivel 1 y Operación. Después de grabar, Operación quedó APAGADA por rendimiento (p95 sobre el tope de 16 ms); en Nivel 1 siguen. No se distinguen con claridad en los clips. |
| Bestiario | La pantalla dice "101 tipos". La auditoría no acepta esa cifra (se ajustó después de ver qué fallaba): el número defendible es 99 de 112, por debajo del pedido de más de 100. Se está midiendo con una validación independiente. |
| Nivel 1 y Operación | Con MODO DIOS; ninguno termina dentro del tope de grabación (Nivel 1 llega a Escapar; Operación a Huir). |
| Niveles 3 a 5 | Los clips con MODO DIOS son anteriores; sin modo dios hay victoria grabada en 3 y 5 (capítulos aparte). |
| Dominio y Bruma | El bot del grabador pierde (400 a 1947 y 565 a 1123 al cortar). |
| RTS y bandera | Las partidas no terminan dentro del tope. En espejo el azul ganó 7 de 11 en RTS: mejor que antes (32 de 40), sin demostrar que quedó parejo. |
| La Plaga y fauna | Igual que en la versión 4: el log no marca cada zombi de La Plaga; con ella las derrotas automáticas en capítulos suben de 13 a 25 sobre 70. |
| Versiones | Los tramos nuevos son de `29d7fddc`; el resto, de commits anteriores. No es una sola versión del juego. |
| Sonido | -17,1 LUFS, pico real -1,4 dBFS (meta -1,5). El audio completo pasó por un limitador después del montaje porque las uniones entre clips dejaban un pico de +0,1. |
