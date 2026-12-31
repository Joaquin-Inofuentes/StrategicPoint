# Fase 4 · A: estabilidad y carga

**Resumen:** diálogos visibles, helicóptero fluido, modos jugables, carga con el juego detrás.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| A1 Diálogos | El velo negro del cambio de escena los tapaba hasta 20 s; ahora se corre. El dedo también avanza | Reproducido con fotos en negro y vuelto a jugar (`A_dialogos_antes_despues.jpg`) | |
| A1 Helicóptero e intro | El nivel termina de armarse tapado por la carga; las miras se pintan ahí y al tamaño que se ve; la toma lateral esquiva los árboles | Vuelo: ningún cuadro de más de 60 ms. Entrega del control: intro 172 ms (antes 981), helicóptero 317 (antes 720; 178 son del juego y el resto render por software) | Medirlo en un navegador |
| A1 Primera pelea | Cada derrumbe recontaba el mapa de caminos entero para un dato de diagnóstico; el sonido del francotirador se generaba al disparar | 40 s de pelea por nivel, peor cuadro: 142 / 229 (antes 398; unos 117 del juego) / 57 / 52 / 46 ms | Medirlo en un navegador |
| A2 Tarjetas | Las 28 escenas se ven, avanzan con tecla, clic y dedo, se pausan y cierran | 77 comprobaciones en Play; `F4-A-TARJETAS` | |
| A3 Modos | 37 mapas de todos los modos inician, se juegan, terminan y vuelven al menú, sin pantallas negras. Catástrofes: se puede salir sin teclado. Zombis: gemidos sin error de consola | [`A_modos.tsv`](A_modos.tsv): 12 partidas terminaron solas y 25 se cortaron a los 30 a 45 s; en todas se forzó cada final que el modo tiene, por su propio camino (34 victorias, 32 derrotas), y se volvió con el botón de la pantalla | La libreta se jugó en 4 de sus 45 misiones (una por mapa) |
| A3 Salida por la pausa | Sin fallas: Esc y VOLVER AL MENÚ en niveles 1 y 2 y tutorial completo | Jugado sin piloto | |
| A3 Huir/2, reparar el blindado | Kes no llegaba: el empuje que separa a los compañeros (3,2 m) la frenaba a 4,5 m del tanque y la corría mientras reparaba. Ya no la afecta en esa tarea; si su lugar está tapado o no avanza en 3 s, va a otro lado; pegada al casco siempre alcanza | Con las posiciones de la campaña trabada: antes 6,4 s frenada, ahora 0,8 s y termina la reparación; tapada por los cuatro costados; `F4-A-REPARAR` | |
| A3 Terreno de fondo (nivel 1) | `TerrainData_Fondo.asset` estaba dañado en el repositorio (6 bytes menos, saltos de línea) y no cargaba; regenerado. Se ve en escritorio; apagado en navegador y táctil, porque cuesta de 3 a 10 % del dibujo y a ras del piso casi no se nota | `F4-A-BINARIOS`, `F4-A-FONDO`, clon limpio idéntico, `A_terreno_sin_con.jpg` | Las llamadas de dibujo no se pudieron medir en modo batch |
| A4 Carga | Se queda 2 s como mínimo con el nivel ya activo detrás; lo que se aprieta sigue siendo del boxeador | 2,0 s medidos en los cinco niveles; `F4-A-CARGA-ENCIMA` | |
| A5 Ctrl y salida | Agacharse pasa a X, la vista táctica usa G, el MOBA Shift; la página pide confirmación al cerrar y captura las teclas en pantalla completa | `F4-A-SIN-CTRL`; página de prueba en Chromium | Dentro del marco de itch.io el navegador no permite la captura: queda la confirmación. |

**Medición:** Editor de Unity en Linux, sin placa de video. En modo batch la ventana no se dibuja; los tiempos incluyen efectos emulados por el procesador.

**Quedan con Ctrl a propósito:** borrar una palabra al escribir un reporte de bug y el cartel de la herramienta de Unity.

**Finales que no existen por diseño:** el tutorial y las misiones en vehículo no tienen derrota (en vehículo se repite el tramo); las arenas de olas no tienen victoria. Si la escuadra cae lejos de los enemigos, el juego la levanta a los 4 s.

**Archivos de otras áreas:** `UI/MirillaView.cs` (C), `Mil/Juego/VestidoDeNivel.cs` (G), `UI/Inicio/Estilo.cs` (I), `Dominio/MandoDeDominio.cs` y `DominioHud.cs` (F, antes del cambio de dueño), `Ai/AiBrain.Separacion.cs`, `Vehicles/Vehicle.cs`, `Presentation/PrecalentadoDeCombate.cs`, `Presentation/GameplaySceneBootstrap.cs`, `UI/Transiciones.cs`, `UI/HudGuardado.cs`, `UI/ControlsTable.cs`, `UI/KeyRebindView.cs`, `Ambiente/Demo/`, `Presentation/AudioDirector.cs`, `GenericSfx.cs`, `Sonido/` e importador de audio (H) y textos del tutorial.

**Repetir las pruebas:** `XVFB=1 Tools/Linux/unity_cola.sh <etiqueta> -executeMethod SP.EditorTools.JugarF4.Correr -f4 campana|tarjetas|pausas|pelea|modos|finales|terreno|reparacion -salida Logs/<etiqueta>`
