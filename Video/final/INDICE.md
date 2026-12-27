# Indice del video final

Duracion total: 00:36:41.632

| Empieza | Capitulo | Modo (bot) | Segundos |
|---|---|---|---|
| 00:00:03.000 | Menú principal y pantalla MODOS | menu | 82 |
| 00:01:28.000 | Tutorial | tutorial | 70 |
| 00:02:41.000 | Campaña · Nivel 1 | n1 | 86 |
| 00:04:10.000 | Nivel 2 · Operación (provisional) | n2 | 60 |
| 00:05:10.000 | Nivel 2 · Operación (provisional) | n2 | 36 |
| 00:05:49.000 | Campaña · Nivel 3 · El puente | n3 | 90 |
| 00:07:22.000 | Campaña · Nivel 4 · La refinería | n4 | 90 |
| 00:08:55.000 | Campaña · Nivel 5 · La antena | n5 | 90 |
| 00:10:28.000 | Historia de la campaña | historia | 88 |
| 00:11:59.000 | Dominio | dominio | 90 |
| 00:13:32.000 | Dominio · Bruma | bruma | 85 |
| 00:15:00.000 | Sal Negra · Capítulo 1 | z1 | 80 |
| 00:16:23.000 | Sal Negra · Capítulo 2 | z2 | 80 |
| 00:17:46.000 | Sal Negra · Capítulo 3 | z3 | 80 |
| 00:19:09.000 | Sal Negra · Capítulo 4 | z4 | 80 |
| 00:20:32.000 | Sal Negra · Capítulo 5 | z5 | 80 |
| 00:21:55.000 | Sal Negra · Capítulo 6 | z6 | 80 |
| 00:23:18.000 | Sal Negra · Capítulo 7 | z7 | 80 |
| 00:24:41.000 | Sal Negra · Olas | zolas | 80 |
| 00:26:04.000 | MOBA · Cruce de Vías | moba | 85 |
| 00:27:32.000 | Vehículos · Moto | moto | 85 |
| 00:29:00.000 | Vehículos · Lancha | lancha | 85 |
| 00:30:28.000 | Vehículos · Artillero | artillero | 85 |
| 00:31:56.000 | Clima · Vías | vias | 60 |
| 00:32:59.000 | Clima · Temporal | temporal | 81 |
| 00:34:23.632 | Bestiario · Desfile | desfile | 75 |
| 00:35:41.632 | Bestiario · Polígono | poligono | 60 |

## Qué es este video (versión 1, 27/12 21:25 UTC)

- 27 tramos de 26 modos, cada uno jugado por el bot del grabador dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que falta o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| RTS | Sin clip todavía: su dueña está agregando el bot de video (el anterior quedó en el grabador de audio). |
| Captura la bandera (Río y Cantera) | Sin clip todavía: falta el bot de video del modo. |
| Nivel 2 · Operación | Clip PROVISIONAL: el bot se traba en la carga del portón y salta la fase Resistir. Causa encontrada (el jugador parado sobre la carga frena al soldado de asalto); arreglo hecho, falta verificarlo y regrabar. |
| Niveles 3, 4 y 5 | Grabados con MODO DIOS (se lee "MODO DIOS · F4" en pantalla). No hay pasada de campaña sin modo dios. En el Nivel 4 (sigilo) el bot dispara a los vigías y suena la alarma. |
| Dominio y Bruma | El rival termina muy arriba (670 a 3098 y 800 a 2295). Desequilibrio en investigación. |
| Sal Negra 1 a 5 | El tope de tiempo corta antes de terminar el capítulo (6 y 7 sí lo terminan). |
| Clima (Vías, Temporal) | El bot las gana en 50 y 73 segundos: son cortas. |
| Versiones | Los clips salieron de varios commits del día (cada dueña grabó en su máquina); no es una sola versión del juego. |
| Sonido | Normalizado al montar; algunos picos llegan a 0 dB. |
