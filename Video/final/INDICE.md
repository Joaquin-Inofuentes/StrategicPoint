# Indice del video final

Duracion total: 00:41:29.500

| Empieza | Capitulo | Modo (bot) | Segundos |
|---|---|---|---|
| 00:00:03.000 | Menú principal y pantalla MODOS | menu | 82 |
| 00:01:28.000 | Tutorial | tutorial | 70 |
| 00:02:41.000 | Campaña · Nivel 1 | n1 | 85 |
| 00:04:09.000 | Campaña · Nivel 2 · Operación | n2 | 88 |
| 00:05:40.000 | Campaña · Nivel 3 · El puente | n3 | 90 |
| 00:07:13.000 | Campaña · Nivel 4 · La refinería | n4 | 88 |
| 00:08:44.000 | Campaña · Nivel 5 · La antena | n5 | 90 |
| 00:10:17.000 | Historia de la campaña | historia | 86 |
| 00:11:46.500 | Dominio | dominio | 90 |
| 00:13:19.500 | Dominio · Bruma | bruma | 85 |
| 00:14:47.500 | Sal Negra · Capítulo 1 | z1 | 80 |
| 00:16:10.500 | Sal Negra · Capítulo 2 | z2 | 80 |
| 00:17:33.500 | Sal Negra · Capítulo 3 | z3 | 80 |
| 00:18:56.500 | Sal Negra · Capítulo 4 | z4 | 80 |
| 00:20:19.500 | Sal Negra · Capítulo 5 | z5 | 80 |
| 00:21:42.500 | Sal Negra · Capítulo 6 | z6 | 80 |
| 00:23:05.500 | Sal Negra · Capítulo 7 | z7 | 80 |
| 00:24:28.500 | Sal Negra · Olas | zolas | 80 |
| 00:25:51.500 | MOBA · Cruce de Vías | moba | 85 |
| 00:27:19.500 | RTS | rts | 85 |
| 00:28:47.500 | Captura la bandera · Río | bandera | 90 |
| 00:30:20.500 | Captura la bandera · Cantera | cantera | 88 |
| 00:31:51.500 | Vehículos · Moto | moto | 85 |
| 00:33:19.500 | Vehículos · Lancha | lancha | 85 |
| 00:34:47.500 | Vehículos · Artillero | artillero | 85 |
| 00:36:15.500 | Clima · Vías | vias | 85 |
| 00:37:43.500 | Clima · Temporal | temporal | 85 |
| 00:39:11.500 | Bestiario · Desfile | desfile | 75 |
| 00:40:29.500 | Bestiario · Polígono | poligono | 60 |

## Qué es este video (versión 3, 28/12 01:00 UTC)

- 29 tramos de los 29 modos, cada uno jugado por el bot del grabador dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos y al final un cartel de cierre.
- Cambios contra la versión 2: entra Captura la bandera (Río y Cantera), con lo que ya están todos los modos; Vías y Temporal son los niveles alargados (Vías con la segunda fase del tren de munición); el Nivel 4 ahora entra en silencio, a cuchillo; el Nivel 1 es nuevo, con el rótulo SEÑAL INTERFERIDA; el sonido pasa por un limitador (pico real -0,3 dB, antes saturaba en algunos tramos).
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que no está o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| Catálogos nuevos | Este video todavía NO muestra las galerías ni los catálogos (efectos, geometría, prefabs, zombis de La Plaga, animales) dentro del juego: se están integrando; irán en la versión 4. |
| Campaña (Niveles 1 a 5) | Todos grabados con MODO DIOS (se lee "MODO DIOS · F4" en pantalla). No hay pasada de campaña sin modo dios; se está midiendo. |
| Nivel 2 · Operación | Llega a Resistir pero no la completa en el tope de tiempo; el bot saltea al jefe blindado y su barra de vida queda encimada (ya corregido en el código, el clip es anterior). |
| Dominio y Bruma | El bot del grabador pierde por mucho (670 a 3098 y 800 a 2295). Con el piloto de pruebas en dificultad normal el modo da 40 % y 55 % de victorias, dentro de la banda; el que juega mal es el bot del video. |
| RTS y Captura la bandera | Las partidas no terminan dentro del tope de grabación. El equilibrio entre bandos se está revisando (un error de la IA táctica favorecía a un bando; arreglo hecho, medición en curso). |
| Sal Negra 1 a 5 | El tope de tiempo corta antes de terminar el capítulo (6 y 7 sí lo terminan). |
| Versiones | Los clips salieron de varios commits del día (cada dueña grabó en su máquina); no es una sola versión del juego. |
| Sonido | Normalizado y limitado al montar: -16,9 LUFS, pico real -0,3 dB (la meta era -1,5). |
