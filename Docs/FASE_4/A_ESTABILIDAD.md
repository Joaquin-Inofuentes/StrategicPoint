# Fase 4 · A: estabilidad y carga

**Resumen:** diálogos visibles, helicóptero fluido, modos jugables, carga con el juego detrás.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| A1 Diálogos | El velo negro del cambio de escena los tapaba hasta 20 s; ahora se corre. El dedo también avanza | Reproducido con fotos en negro y vuelto a jugar (`A_dialogos_antes_despues.jpg`) | |
| A1 Helicóptero e intro | El nivel termina de armarse tapado por la carga; las miras se pintan ahí y al tamaño que se ve; la toma lateral esquiva los árboles | Vuelo: ningún cuadro de más de 60 ms. Entrega del control: intro 172 ms (antes 981), helicóptero 317 (antes 720; 178 son del juego y el resto render por software) | Medirlo en un navegador |
| A1 Primera pelea | Cada derrumbe recontaba el mapa de caminos entero para un dato de diagnóstico; el sonido del francotirador se generaba al disparar | 40 s de pelea por nivel, peor cuadro: 142 / 229 (antes 398; unos 117 del juego) / 57 / 52 / 46 ms | Medirlo en un navegador |
| A2 Tarjetas | Las 28 escenas se ven, avanzan con tecla, clic y dedo, se pausan y cierran | 77 comprobaciones en Play; `F4-A-TARJETAS` | |
| A3 Modos | 37 mapas de todos los modos inician y se juegan, sin errores de consola ni pantallas negras. Catástrofes: se puede salir sin teclado | [`A_modos.tsv`](A_modos.tsv) | La libreta se jugó en 4 de sus 45 misiones (una por mapa). 12 mapas llegaron al final; 25 se cortaron a los 30 a 45 s |
| A3 Terreno de fondo | `TerrainData_Fondo.asset` estaba dañado en el repositorio (6 bytes menos, saltos de línea) y no cargaba; regenerado con el generador original | `F4-A-BINARIOS`, clon limpio idéntico | |
| A4 Carga | Se queda 2 s como mínimo con el nivel ya activo detrás; lo que se aprieta sigue siendo del boxeador | 2,0 s medidos en los cinco niveles; `F4-A-CARGA-ENCIMA` | |
| A5 Ctrl y salida | Agacharse pasa a X, la vista táctica usa G, el MOBA Shift; la página pide confirmación al cerrar y captura las teclas en pantalla completa | `F4-A-SIN-CTRL`; página de prueba en Chromium | Dentro del marco de itch.io el navegador no permite la captura: queda la confirmación. `Rts/` lo cambia el área F |

**Medición:** Editor de Unity en Linux, sin placa de video. En modo batch la ventana no se dibuja; los tiempos incluyen efectos emulados por el procesador.

**Quedan con Ctrl a propósito:** borrar una palabra al escribir un reporte de bug y el cartel de la herramienta de Unity.

**Archivos de otras áreas:** `UI/MirillaView.cs` (C), `Mil/Juego/VestidoDeNivel.cs` (G), `UI/Inicio/Estilo.cs` (I), `Dominio/MandoDeDominio.cs` y `DominioHud.cs` (F, antes del cambio de dueño), `Presentation/PrecalentadoDeCombate.cs`, `Presentation/GameplaySceneBootstrap.cs`, `UI/Transiciones.cs`, `UI/HudGuardado.cs`, `UI/ControlsTable.cs`, `UI/KeyRebindView.cs`, `Ambiente/Demo/` y textos del tutorial.

**Repetir las pruebas:** `XVFB=1 Tools/Linux/unity_cola.sh <etiqueta> -executeMethod SP.EditorTools.JugarF4.Correr -f4 campana|tarjetas|pausas|pelea|modos -salida Logs/<etiqueta>`
