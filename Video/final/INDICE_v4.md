# Indice del video final

Duracion total: 01:00:56.500

| Empieza | Capitulo | Modo (bot) | Segundos |
|---|---|---|---|
| 00:00:03.000 | Menú principal y pantalla MODOS | menu | 82 |
| 00:01:28.000 | Tutorial | tutorial | 70 |
| 00:02:41.000 | Campaña · Nivel 1 | n1 | 85 |
| 00:04:09.000 | Campaña · Nivel 2 · Operación | n2 | 88 |
| 00:05:40.000 | Campaña · Nivel 3 · El puente | n3 | 90 |
| 00:07:13.000 | Campaña · Nivel 3 · sin modo dios | n3_sindios | 165 |
| 00:10:01.000 | Campaña · Nivel 4 · La refinería | n4 | 88 |
| 00:11:32.000 | Campaña · Nivel 5 · La antena | n5 | 90 |
| 00:13:05.000 | Campaña · Nivel 5 · sin modo dios | n5_sindios | 160 |
| 00:15:48.000 | Historia de la campaña | historia | 86 |
| 00:17:17.500 | Dominio | dominio | 90 |
| 00:18:50.500 | Dominio · Bruma | bruma | 85 |
| 00:20:18.500 | Sal Negra · Capítulo 1 | z1 | 80 |
| 00:21:41.500 | Sal Negra · Capítulo 2 | z2 | 80 |
| 00:23:04.500 | Sal Negra · Capítulo 3 | z3 | 80 |
| 00:24:27.500 | Sal Negra · Capítulo 4 | z4 | 80 |
| 00:25:50.500 | Sal Negra · Capítulo 5 | z5 | 80 |
| 00:27:13.500 | Sal Negra · Capítulo 6 | z6 | 80 |
| 00:28:36.500 | Sal Negra · Capítulo 7 | z7 | 80 |
| 00:29:59.500 | Sal Negra · Olas | zolas | 80 |
| 00:31:22.500 | MOBA · Cruce de Vías | moba | 85 |
| 00:32:50.500 | RTS | rts | 85 |
| 00:34:18.500 | Captura la bandera · Río | bandera | 90 |
| 00:35:51.500 | Captura la bandera · Cantera | cantera | 88 |
| 00:37:22.500 | Vehículos · Moto | moto | 85 |
| 00:38:50.500 | Vehículos · Lancha | lancha | 85 |
| 00:40:18.500 | Vehículos · Artillero | artillero | 85 |
| 00:41:46.500 | Clima · Vías | vias | 85 |
| 00:43:14.500 | Clima · Temporal | temporal | 85 |
| 00:44:42.500 | Bestiario · Desfile | desfile | 75 |
| 00:46:00.500 | Bestiario · Polígono | poligono | 60 |
| 00:47:03.500 | Galerías de los catálogos | galerias | 280 |
| 00:51:46.500 | Catálogos en juego · Nivel 3 | mil_n3 | 80 |
| 00:53:09.500 | Catálogos en juego · Olas | mil_olas | 80 |
| 00:54:32.500 | Catálogos en juego · Dominio | mil_dominio | 80 |
| 00:55:55.500 | La Plaga en las olas (de fábrica) | vida_plaga | 90 |
| 00:57:28.500 | La Plaga en Sal Negra · Capítulo 5 | vida_plaga_z5 | 115 |
| 00:59:26.500 | Fauna y catálogos en Dominio (de fábrica) | vida_fauna | 90 |

## Qué es este video (versión 4, 28/12 05:15 UTC)

- 38 tramos: los 29 modos de la versión 3 más lo nuevo. Cada tramo lo juega el bot del grabador dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos y al final un cartel de cierre.
- Nuevo contra la versión 3:
  - **Galerías de los catálogos** (00:47:03, 4 min 40 s): desde el menú MODOS > GALERÍAS se recorren efectos (1374), geometría (1342), piezas y prefabs (1235), La Plaga, animales y civiles.
  - **Catálogos dentro del juego**: Nivel 3, olas y Dominio con los efectos y el decorado del catálogo encendidos de fábrica.
  - **La Plaga** (los zombis nuevos) encendida de fábrica en las olas y en el capítulo 5 de Sal Negra, y **fauna** en Dominio.
  - **Campaña sin modo dios**: Nivel 3 (victoria al tercer intento) y Nivel 5 (victoria al primero).
  - El desfile del bestiario está regrabado: ahora se oyen los llamados.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que no está o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| La Plaga en los clips | El log no marca cada aparición de un zombi de La Plaga; en las olas se ven sus proyectiles y charcos, pero no hay un rótulo que los distinga del resto. Con La Plaga encendida, en las pruebas automáticas las derrotas en capítulos suben de 13 a 25 sobre 70 partidas (los 70 capítulos se terminan). |
| Fauna en Dominio | Desde la cámara alta los animales se ven muy chicos. En los capítulos 1 a 3 de Sal Negra y en dos arenas de olas la fauna quedó apagada porque subía la mediana de cuadro más de 15 %. |
| Civiles | Se ven en la galería, pero dentro de los niveles siguen apagados: falta medir rendimiento, balance y la bala real contra un civil (en curso). |
| Soldados del catálogo Vida | No están integrados todavía. |
| Campaña (Niveles 1, 2 y 4) | Grabados con MODO DIOS (se lee en pantalla). Sin modo dios, el bot pierde en los Niveles 1 y 4 y no termina el 2; solo 3 y 5 tienen victoria grabada sin modo dios. |
| Nivel 2 · Operación | Llega a Resistir pero no la completa en el tope de tiempo. |
| Nivel 4 | Entra a cuchillo, pero la alarma salta a los 10 segundos porque dispara un compañero. |
| Dominio y Bruma | El bot del grabador pierde por mucho. Con el piloto de pruebas en dificultad normal el modo da 40 % y 55 % de victorias. Con el decorado del catálogo encendido las series dieron 3, 8 y 10 victorias de 20: no quedó demostrado que el balance se mantenga. |
| RTS y Captura la bandera | Las partidas no terminan dentro del tope de grabación. En espejo el bando azul gana 80 % en RTS: desequilibrio sin resolver (pasa a la unificación). |
| Sal Negra 1 a 5 | El tope de tiempo corta antes de terminar el capítulo (6 y 7 sí lo terminan). |
| Versiones | Los clips salieron de varios commits (cada dueña grabó en su máquina); los tres tramos de La Plaga y fauna son del ejecutable de `507375ac`. No es una sola versión del juego. |
| Sonido | Normalizado y limitado al montar: -17,0 LUFS, pico real -1,0 dBFS (la meta era -1,5). |
