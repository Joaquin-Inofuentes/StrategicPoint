# Indice del video final

Duracion total: 01:20:26.500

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
| 00:30:15.500 | Sal Negra · Capítulo 1 (con tu escuadra) | u_z1 | 120 |
| 00:32:18.500 | Sal Negra · Capítulo 2 (con tu escuadra) | u_z2 | 120 |
| 00:34:21.500 | Sal Negra · Capítulo 3 (con tu escuadra) | u_z3 | 120 |
| 00:36:24.500 | Sal Negra · Capítulo 4 (con tu escuadra) | u_z4 | 120 |
| 00:38:27.500 | Sal Negra · Capítulo 5 (con tu escuadra) | u_z5 | 120 |
| 00:40:30.500 | Sal Negra · Capítulo 6 (con tu escuadra) | u_z6 | 120 |
| 00:42:33.500 | Sal Negra · Capítulo 7 (con tu escuadra) | u_z7 | 120 |
| 00:44:36.500 | Sal Negra · Olas clásicas | u_zolas | 90 |
| 00:46:09.500 | Horda · olas con tu escuadra (modo nuevo) | horda_rio | 163 |
| 00:48:55.500 | MOBA · Cruce de Vías | moba | 85 |
| 00:50:23.500 | RTS · bandos emparejados | u_rts | 150 |
| 00:52:56.500 | Captura la bandera · Río | u_bandera | 130 |
| 00:55:09.500 | Captura la bandera · Cantera | u_cantera | 100 |
| 00:56:52.500 | Vehículos · Moto | moto | 85 |
| 00:58:20.500 | Vehículos · Lancha | lancha | 85 |
| 00:59:48.500 | Vehículos · Artillero | artillero | 85 |
| 01:01:16.500 | Clima · Vías | vias | 85 |
| 01:02:44.500 | Clima · Temporal | temporal | 85 |
| 01:04:12.500 | Bestiario · Desfile | desfile | 75 |
| 01:05:30.500 | Bestiario · Polígono | poligono | 60 |
| 01:06:33.500 | Galerías de los catálogos | galerias | 280 |
| 01:11:16.500 | Catálogos en juego · Nivel 3 | mil_n3 | 80 |
| 01:12:39.500 | Catálogos en juego · Olas | mil_olas | 80 |
| 01:14:02.500 | Catálogos en juego · Dominio | mil_dominio | 80 |
| 01:15:25.500 | La Plaga en las olas (de fábrica) | vida_plaga | 90 |
| 01:16:58.500 | La Plaga en Sal Negra · Capítulo 5 | vida_plaga_z5 | 115 |
| 01:18:56.500 | Fauna y catálogos en Dominio (de fábrica) | vida_fauna | 90 |

## Qué es este video (versión 7, 29/12 02:35 UTC)

- 44 tramos, 1 h 20 min. Cada tramo lo juega un bot dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos y al final un cartel de cierre.
- Nuevo contra la versión 6, grabado del ejecutable de `57d5ef12` (la rama integrada, congelada en ese commit):
  - **Sal Negra con tu escuadra** (00:30:15, los siete capítulos): el modo zombi de historia ya corre sobre el motor de la campaña. Tercera persona, escuadra de cuatro con sus clases, órdenes, granadas y cuchillo, mismos puzles y cinemáticas de siempre.
  - **Horda** y **Captura la bandera (Río)** regrabadas sobre esa misma base.
- Igual que en la versión 6: tutorial, Operación y olas clásicas son del ejecutable de `80982c0e`; menú, La Libreta, Dominio, Bruma, RTS, Cantera y Nivel 1, del de `29d7fddc`; el resto es anterior.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que no está o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| Sal Negra con tu escuadra | **El minimapa sale como un cuadrado blanco** en los siete capítulos (defecto avisado, sin arreglar). Los clips cortan por tiempo: ninguno muestra el capítulo terminado. Los juega el piloto automático del propio modo. En el log del clip aparece "ERROR: no apareció el juego zombi": es el bot viejo del grabador, que busca el motor anterior; no es un error del juego. |
| Caídos | En Sal Negra el caído tiene el tiempo del capítulo (45 s; a la tercera muere hasta el rescate). El "caído 10 s y muerte definitiva" sigue rigiendo en Dominio, bandera, RTS y Horda; en campaña, niveles, Operación y La Libreta no está comprobado que haya cambiado. |
| Olas clásicas | Las tres arenas clásicas siguen con el motor viejo (primera persona). |
| Monstruos en La Libreta | Están integrados con interruptor por campaña, pero no aparecen en este video: las cinco misiones de La Libreta son las de la versión 5. |
| Cooperativo en línea | No aparece jugado: el video es de un solo jugador. Probado con bots (campaña, modos, Horda y los siete capítulos de Sal Negra); falta la prueba con personas, y por UDP no se pudo probar en este entorno. |
| Rendimiento | 45 escenas medidas sobre este commit, todas con p95 bajo 16 ms. La basura por cuadro no está en cero: con la última entrega subió en olas con bestiario (617 B) y en Dominio (303 B). El Editor se cae al abrir el cuarto capítulo de Sal Negra seguido en un mismo proceso; en el ejecutable, un capítulo por vez, no pasó. |
| Bestiario | La pantalla del clip dice "101 tipos" (clip anterior). El juego hoy muestra 106 de 112, medido por un segundo juez independiente sobre el catálogo congelado. |
| Campaña jugada por pilotos de prueba | 10 de 12 capítulos ganados sin forzar la victoria (Operación es intermitente y Dominio no se gana). En el video, Nivel 1 y Operación van con MODO DIOS y no terminan dentro del tope. |
| Civiles | Encendidos en Nivel 1 y en Operación (12, antes 24). En los clips de esos niveles, que son anteriores, puede verse otra cantidad. |
| Dominio y Bruma | El bot del grabador pierde. |
| RTS y bandera | Las partidas no terminan dentro del tope. En bandera: 2 capturas y 11 robos al cortar. |
| Dificultad adaptativa | Apagada de fábrica (dos pruebas en rojo). |
| Versiones | Tramos de cuatro ejecutables. No es una sola versión del juego. |
| Sonido | -16,8 LUFS, pico real -0,7 dBFS (meta -1,5, no alcanzada). |
