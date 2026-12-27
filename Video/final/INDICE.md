# Indice del video final

Duracion total: 00:38:01.632

| Empieza | Capitulo | Modo (bot) | Segundos |
|---|---|---|---|
| 00:00:03.000 | Menú principal y pantalla MODOS | menu | 82 |
| 00:01:28.000 | Tutorial | tutorial | 70 |
| 00:02:41.000 | Campaña · Nivel 1 | n1 | 86 |
| 00:04:10.000 | Campaña · Nivel 2 · Operación | n2 | 88 |
| 00:05:41.000 | Campaña · Nivel 3 · El puente | n3 | 90 |
| 00:07:14.000 | Campaña · Nivel 4 · La refinería | n4 | 90 |
| 00:08:47.000 | Campaña · Nivel 5 · La antena | n5 | 90 |
| 00:10:20.000 | Historia de la campaña | historia | 88 |
| 00:11:51.000 | Dominio | dominio | 90 |
| 00:13:24.000 | Dominio · Bruma | bruma | 85 |
| 00:14:52.000 | Sal Negra · Capítulo 1 | z1 | 80 |
| 00:16:15.000 | Sal Negra · Capítulo 2 | z2 | 80 |
| 00:17:38.000 | Sal Negra · Capítulo 3 | z3 | 80 |
| 00:19:01.000 | Sal Negra · Capítulo 4 | z4 | 80 |
| 00:20:24.000 | Sal Negra · Capítulo 5 | z5 | 80 |
| 00:21:47.000 | Sal Negra · Capítulo 6 | z6 | 80 |
| 00:23:10.000 | Sal Negra · Capítulo 7 | z7 | 80 |
| 00:24:33.000 | Sal Negra · Olas | zolas | 80 |
| 00:25:56.000 | MOBA · Cruce de Vías | moba | 85 |
| 00:27:24.000 | RTS | rts | 85 |
| 00:28:52.000 | Vehículos · Moto | moto | 85 |
| 00:30:20.000 | Vehículos · Lancha | lancha | 85 |
| 00:31:48.000 | Vehículos · Artillero | artillero | 85 |
| 00:33:16.000 | Clima · Vías | vias | 60 |
| 00:34:19.000 | Clima · Temporal | temporal | 81 |
| 00:35:43.632 | Bestiario · Desfile | desfile | 75 |
| 00:37:01.632 | Bestiario · Polígono | poligono | 60 |

## Qué es este video (versión 2, 27/12 22:15 UTC)

- 27 tramos de 27 modos, cada uno jugado por el bot del grabador dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos.
- Cambios contra la versión 1: entra el RTS, el Nivel 2 ya no es provisional (llega a la fase Resistir) y los tres vehículos están regrabados con el compañero manejando.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que falta o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| Captura la bandera (Río y Cantera) | Sin clip todavía: falta el bot de video del modo. Es lo único que falta. |
| Nivel 2 · Operación | Llega a Resistir pero no la completa en el tope de tiempo; el bot saltea al jefe blindado y su barra de vida queda encimada sobre la fase Resistir (defecto anotado). |
| Niveles 2 a 5 | Grabados con MODO DIOS (se lee "MODO DIOS · F4" en pantalla). No hay pasada de campaña sin modo dios. En el Nivel 4 (sigilo) el bot dispara a los vigías y suena la alarma. |
| Dominio y Bruma | El rival termina muy arriba (670 a 3098 y 800 a 2295). Desequilibrio en investigación. |
| RTS | La partida no termina dentro del tope de grabación (sin ganador). |
| Sal Negra 1 a 5 | El tope de tiempo corta antes de terminar el capítulo (6 y 7 sí lo terminan). |
| Clima (Vías, Temporal) | El bot las gana en 50 y 73 segundos: son cortas. En el cartel de misión cumplida se ve una figura verde grande (ya corregido en el código, el clip es anterior). |
| Versiones | Los clips salieron de varios commits del día (cada dueña grabó en su máquina); no es una sola versión del juego. |
| Sonido | Normalizado al montar; algunos picos llegan a 0 dB. |
