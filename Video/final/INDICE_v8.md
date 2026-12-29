# Indice del video final

Duracion total: 01:20:29.500 (con el cartel de cierre)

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

## Qué es este video (versión 8, 29/12 06:35 UTC)

- 44 tramos, 1 h 20 min. Cada tramo lo juega un bot dentro del ejecutable (960x540, 12 cuadros por segundo, con sonido). Entre capítulos hay un cartel de 3 segundos y al final un cartel de cierre.
- **Único cambio contra la versión 7:** los siete capítulos de **Sal Negra con tu escuadra** (00:30:15 a 00:44:33) se regrabaron del ejecutable de `2d25c99b`, que es la rama integrada final. Todo lo demás es el mismo material de la versión 7.
- De qué ejecutable sale cada parte: Sal Negra con escuadra, de `2d25c99b`; Horda y bandera (Río), de `57d5ef12`; tutorial, Operación y olas clásicas, de `80982c0e`; menú, La Libreta, Dominio, Bruma, RTS, Cantera y Nivel 1, de `29d7fddc`; el resto es anterior.
- `video_final.log` trae las líneas de consola de cada tramo con dos tiempos: el del video final (`[final hh:mm:ss]`) y el del clip original (`[video mm:ss]`, `[juego s]`).
- Los clips completos, sus logs y sus cortes están en la rama `claude/video-final`, carpeta `Video/`.

## Lo que no está o no está bien (leer antes de mirar)

| Tema | Estado |
|---|---|
| Sal Negra con tu escuadra | El minimapa **ya no sale en blanco**: ahora es un fondo gris liso con tu posición y el norte, pero **no dibuja el mapa** del capítulo. Los clips cortan por tiempo: ninguno muestra el capítulo terminado. Los juega el piloto automático del propio modo. En el log de cada clip aparece "ERROR: no apareció el juego zombi": es el bot viejo del grabador, que busca el motor anterior; no es un error del juego (0 excepciones en los siete). |
| Caídos | **La regla de "caído 10 s y muerte definitiva" NO está en todos los modos.** Rige en Dominio, bandera, RTS y Horda. En La Libreta, niveles 1 a 5 y Operación el caído espera sin límite; Sal Negra tiene su propia regla (45 s; a la tercera muere hasta el rescate). |
| Soldados del catálogo | Los 50 tipos de soldado del catálogo no están en el juego; siguen las 10 clases. |
| Horda | El bot queda quieto cerca de un minuto (00:46:50 a 00:47:44). |
| Galerías | De los 280 s, unos 210 van en silencio (01:06:33 en adelante). |
| Olas clásicas | Las tres arenas clásicas siguen con el motor viejo (primera persona). |
| Monstruos en La Libreta | Están integrados con interruptor por campaña, pero no aparecen en este video: las cinco misiones de La Libreta son las de la versión 5. |
| Cooperativo en línea | No aparece jugado: el video es de un solo jugador. Probado con bots; falta la prueba con personas, y por UDP no se pudo probar en este entorno. |
| Rendimiento | 45 escenas medidas sobre `57d5ef12`, todas con p95 bajo 16 ms; la medición sobre la rama final está en curso. La basura por cuadro no está en cero: olas con bestiario 617 B, Dominio 303 B, Horda 87 B. El Editor se cae al abrir el cuarto capítulo de Sal Negra seguido en un mismo proceso; en el ejecutable, un capítulo por vez, no pasó. |
| Bestiario | La pantalla del clip dice "101 tipos" (clip anterior). El juego hoy muestra 106 de 112, medido por un segundo juez independiente sobre el catálogo congelado. |
| Campaña jugada por pilotos de prueba | El último registro válido dio 10 de 12 capítulos ganados sin forzar la victoria (Operación y Dominio no). Ese registro es de una versión anterior; se está repitiendo sobre la rama final. En el video, Nivel 1 y Operación van con MODO DIOS y no terminan dentro del tope. |
| Civiles | Encendidos en Nivel 1 y en Operación (12, antes 24). En los clips de esos niveles, que son anteriores, puede verse otra cantidad. |
| Dominio y Bruma | El bot del grabador pierde. |
| RTS y bandera | Las partidas no terminan dentro del tope. En bandera: 2 capturas y 11 robos al cortar. |
| Dificultad adaptativa | Apagada de fábrica (tres pruebas en rojo). |
| Auditoría final | 0 bloqueantes y 21 hallazgos altos abiertos (`Docs/AUDITORIAS_TOTAL/A15.md`). |
| Versiones | Tramos de cinco ejecutables. No es una sola versión del juego. |
| Sonido | -16,9 LUFS, pico real -0,7 dBFS (meta -1,5, no alcanzada). |
