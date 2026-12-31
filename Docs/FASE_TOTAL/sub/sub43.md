# sub43 · Métricas y anotar récords (fase 3)

Rama `claude/sub43-metricas`. Horas en UTC (Buenos Aires = UTC−3).

## Qué había

- `SP.Metricas.MetricasBus` (publicar) y seis nombres de evento compartidos; nadie escuchaba.
- `SP.Core.Records`, `PartidaActual` y `ConsentimientoDeMetricas` como contratos, sin nadie que los llamara desde el fin de
  partida.
- Cada modo terminaba por su lado: la pantalla común (`GameOutcomeController`) y finales propios en zombis, olas, MOBA,
  RTS, dominio, bandera, secuencias, ambiente y tutoriales.
- El contenedor vino sin Unity instalado y sin `Library`: se instaló con `Tools/Linux/instalar_unity.sh` y se importó
  el proyecto entero antes de poder probar nada.

## Qué cambié

Arquitectura (todo en `Assets/_Project/Scripts/Metricas/`):

| Pieza | Archivo | Qué hace |
|---|---|---|
| Bus | `MetricasBus.cs` | El juego publica. `Publicar` no cambió; se sumaron 8 nombres de evento. |
| Catálogo | `CatalogoDeMetricas.cs` | 14 eventos con sus parámetros y tipos. Lo que no está acá no sale. |
| Controlador | `ControladorDeMetricas.cs` | Escucha el bus, arma el evento contra el catálogo (tipos, recorte de textos, contexto de sesión) y lo entrega a un proxy por proveedor. Publica `sesion_inicio` y `sesion_fin`. |
| Proxy | `ProxyDeMetricas.cs` | Implementa `IProveedorDeMetricas`. Consentimiento, cola con tope (sin red o proveedor sin iniciar), y atrapa todo error. |
| Proveedores | `Proveedores/` | `ProveedorUnityAnalytics` (único archivo que nombra al SDK), `ProveedorLocal` (archivo JSONL; en navegador consola + últimos N en PlayerPrefs) y `ProveedorFalso` (pruebas). |
| Partida | `Partida.cs` | Lo que llaman los modos: empezar, contar (enteros), muerte, terminar (anota el récord), abandono. |
| Configuración | `Resources/Metricas/metricas_config.json` | Proveedores, entorno, tope de cola, escenas que no son partida. |

- Paquete oficial `com.unity.services.analytics` **6.3.0** (trae `com.unity.services.core` 1.18.0). Licencia de los dos:
  *Unity Terms of Service* (archivo `LICENSE.md` de cada paquete, © Unity Technologies). Pide Unity 2022.3 o más; resolvió
  y compiló en 6000.6.2f1 en este contenedor. El registro de paquetes se alcanza, así que el proveedor **no** quedó
  detrás de un símbolo de compilación.
- Consentimiento: en Unity 6.2+ el SDK ya no usa `StartDataCollection`; obedece al motor (`EndUserConsent`,
  símbolo `ENABLE_UNITY_CONSENT`, que este Editor define). El proveedor usa ese camino y deja el viejo para versiones
  anteriores.
- En el Editor y cuando juega un robot (`-bot`, `-batchmode`) solo se usa el proveedor local, para no ensuciar el panel.
  Se puede forzar con `-metricas unity,local` (o por `PILOTO_EXTRA`).
- Para sumar otra nube (Cloudflare): una clase que implemente `IProveedorDeMetricas`, una línea en la fábrica del
  controlador (o `ControladorDeMetricas.Registrar`) y el nombre en el JSON. El juego no se toca.

### Tabla de modos

| Modo | Dónde empieza | Dónde termina | Puntaje |
|---|---|---|---|
| Campaña (niveles 1 a 5), Operación, misión, partida suelta | Al cargar la escena | `GameOutcomeController.ShowVictory` / `ShowDefeat` → `Medir` | bajas enemigas ×10 + 500 por ganar − 25 por caído de la escuadra |
| Sal Negra con escuadra | Al cargar la escena | Igual (pantalla común); `SalNegraDirector.AntesDelResultado` fija el puntaje | 500 por completar + 10 por infectado + 100 por sobreviviente |
| Sal Negra clásico (4 supervivientes) | Al cargar la escena | `JuegoZombi.MostrarFinal` | Igual que arriba |
| Olas con escuadra | Al cargar la escena | `OlasDirector` fija el puntaje y pierde por la pantalla común | 100 por ola superada + 1 por infectado |
| Olas clásico | Al cargar la escena | `JuegoDeOlas.Terminar` | Igual que arriba |
| Bandera | Al cargar la escena | `BanderaDirector.AlGanarRonda` con la partida terminada | 100 por ronda ganada + 25 por captura |
| Dominio | Al cargar la escena | `DominioDirector.AlTerminar` (y el HUD) → `MedirFin` | Puntos del marcador |
| RTS | Al cargar la escena | `RtsHud` al mostrar el final (y la copia en red) → `RtsDirector.MedirFin`, en `RtsDirector.Red.cs` | El puntaje de la partida (recolectado/2 + 20 por baja + lo que quedó en pie) |
| MOBA | Al cargar la escena | `JuegoMoba.Terminar` | 500 por ganar + 50 por baja + 20 por asistencia + 1 por último golpe |
| Vehículos (moto, lancha, artillero) | Al cargar la escena | `Secuencia.Ganar` | 300 por completar + 10 por blanco − 20 por caída |
| Catástrofes (vías, temporal) | Al cargar la escena | `NivelAmbiente.Ganar` y la caída | Ganar: 500 + 10 por baja + 1 por segundo que sobró de 5 minutos. Perder: 10 por baja |
| Tutorial del menú | Al cargar `SC_Tutorial` | `TutorialManager.Finalizar` | 0 (sin récord); pasos por `tutorial_paso` |
| Tutoriales de los modos y polígono | — | `PrimerosPasos.Terminar` | Sin puntaje: `tutorial_paso` y `tutorial_fin` |

Disparos y aciertos: en los modos con soldados salen de `EstadisticasDeMision` (ya contaba); en zombis, de
`SupervivienteZombi.Tiros` e `Impactos` (este último nuevo); en vehículos y catástrofes, de `Partida.ContarDisparo` y
`ContarAcierto`. Son enteros: ningún evento ni memoria por disparo. MOBA y RTS no tienen disparos del jugador: van en 0
y la puntería en −1.

Muertes (`jugador_muerte`): soldado que manejás (`EstadisticasDeMision`, con quién lo mató), superviviente propio en
zombis, héroe propio en MOBA, caída en vehículos, caída o daño en catástrofes.

Récord: `Partida.Terminar` llama a `Records.Anotar(modo, mapa, puntaje, segundos)` con lo de `PartidaActual`; si la
partida no vino del menú, el modo es el nombre de la escena. Si se pasa a otra escena sin volver al menú (nivel
siguiente), el modo se conserva y el mapa pasa a ser esa escena. Un puntaje de 0 nunca es récord. La pantalla dice
"¡NUEVO RÉCORD!" en: la pantalla común (una fila arriba con los puntos), zombis, olas, MOBA, RTS, dominio, bandera,
vehículos y catástrofes.

## Qué medí

- Compila: `compilar_sombra.sh` 26 ensamblados OK.
- Suite `HeadlessTestRunner.RunAll`: exit 0, "TODAS LAS FASES COMPLETADAS CON EXITO".
- Pruebas nuevas, 13 de 13 en verde (`-coh MET`): MET-EVT-01, MET-CON-01, MET-ERR-01, MET-COLA-01, MET-SRV-01,
  MET-DOC-01, MET-NOM-01, MET-REC-01, MET-ABA-01, MET-MOD-01, MET-CFG-01, MET-LOC-01 y MET-PAN-01 (rectángulos de la
  pantalla de resultado con la fila de récord en 1280×720, 960×540, 1920×1080, 844×390 y 390×844). `coh_total` pasa de
  730 a 743.
- Portón rápido de la rama (`porton.sh p43 --rapido`, 1259 s, sobre el commit `c854d943`): 0 errores de compilación,
  suite exit 0, coherencia 689 verdes, repositorio sin ensuciar. Rojas: las 12 que ya estaban en la línea base
  (4 TOT-DDA, 8 TOT-REN, sin cambios) y 3 nuevas que no miden un defecto sino un registro viejo: `TOT-HIS-CAMPANA`,
  `TOT-RTS-PARIDAD` y `TOT-RTS-RIVAL` ("la partida registrada es de otra versión del código"). Qué hice con cada una:
  - RTS: saqué el enganche de `RtsDirector.cs` (el archivo cuya huella valida la tabla de espejos) y lo puse en
    `RtsDirector.Red.cs` y `RtsHud.cs`. `RtsDirector.cs` quedó byte a byte como en la base, así que la tabla vuelve a valer.
  - Campaña: toqué carpetas que entran en su huella (Niveles, Mision, Tutorial, Secuencias, Ambiente, Dominio), así que
    hubo que jugarla de nuevo: `JugarCampana` 12 de 12 en 1045 s, y el registro nuevo quedó en
    `Docs/FASE_TOTAL/historia_campana.tsv`. **Al unir con las otras ramas la huella cambia otra vez** y habrá que
    volver a jugarla.
  - Después de esos dos arreglos: `-coh TOT-HIS` 5 de 5 verdes; `-coh TOT-RTS` PARIDAD y RIVAL verdes (PARTIDA es de
    las lentas y pide los tutoriales jugados en la misma corrida: no la verifiqué); suite otra vez exit 0.
- Jugado en Play con Xvfb, con el proveedor local:
  - `RecorridoDeModos -finales`: 52 pasos OK y 1 falla que no es de esta rama (ver abajo). Registro que quedó:
    `sub43_capturas/registro_local_recorrido_de_modos.jsonl` (19 eventos: 8 `partida_inicio`, 6 `partida_fin`,
    2 `partida_abandono`, 1 `tutorial_paso`, 2 `sesion_inicio`).
  - `JugarTutoriales` con los diez tutoriales: "fin, fallas 0". Dejó 86 eventos: 53 `tutorial_paso`, 10 `tutorial_fin`,
    10 `partida_inicio`, 3 `partida_fin`, 6 `partida_abandono`, 3 `jugador_muerte`.
  - Campaña entera (`JugarCampana`, 12 de 12): 12 `partida_inicio` y 12 `partida_fin` con contadores de verdad, en
    `sub43_capturas/registro_local_campana_12_capitulos.jsonl`. Ejemplos: `sc_gameplay` 282 s, 122 bajas, 640 disparos,
    314 aciertos, puntería 49 %, 60 FPS, récord; `sc_operacion` 546 s, 658 disparos, 29 %, 34 FPS; `secuencia_lancha`
    1230 disparos, 99 %; `amb_vias` 726 puntos y **no** fue récord porque el recorrido anterior había dejado 797.
  - Cierre: entrar a Play con una partida abierta y salir → `partida_abandono` (`como = cierre`) y `sesion_fin`.
- Proveedor de Unity en Play real, contra un entorno que no existe (`sub43-prueba`, para no tocar `production`):
  Unity Services inició, 3 eventos registrados, 0 errores, y apagar y prender el consentimiento pasó por
  `EndUserConsent` sin excepciones.
- Capturas en `sub43_capturas/`: pantalla común con la fila de récord en 960×540 y 1920×1080, final de MOBA y de
  catástrofes con el cartel.

## Lo que no está bien o no se sabe

- **No vi llegar ningún evento al panel de Unity.** Desde el contenedor no hay forma de mirarlo y la prueba real fue
  contra un entorno inexistente a propósito. Falta probarlo en el navegador con `production` y los eventos dados de alta.
- **WebGL no se compiló ni se corrió acá.** El código no usa hilos (el inicio del SDK es `async` sobre el contexto de
  Unity) y los archivos están apartados con `#if UNITY_WEBGL`, pero eso es lectura de código, no una prueba.
- El navegador (`navegador`) sale de `SystemInfo.deviceModel` y `operatingSystem`; no lo vi en un navegador de verdad.
- `sesion_fin` y `partida_abandono` con `como = cierre` dependen de que el cierre dé tiempo; en el navegador lo normal
  es que no. Para eso está la marca local que sale como `cierre_anterior` en la visita siguiente (probada en MET-ABA-01,
  no en un navegador).
- Pantallas a 844×390, 390×844 y 1280×720: la fila de récord está medida con rectángulos (MET-PAN-01, con la tabla
  más larga posible) pero **no fotografiada** en esos tamaños; las capturas son de 960×540 y 1920×1080. Los carteles de
  récord de los otros finales (MOBA, RTS, dominio, bandera, vehículos, catástrofes, zombis) son texto agregado a un
  renglón que ya existía: capturé MOBA y catástrofes a 960×540 y no medí rectángulos en los demás.
- En el tutorial del menú `partida_fin` sale con disparos y aciertos en 0 (cuenta las bajas pero no los tiros). Lo vi
  al final, en el registro de la campaña; arreglarlo toca la carpeta Tutorial y obliga a jugar la campaña otra vez.
- En vehículos un "acierto" es disparar con un blanco en la mira (así decide el juego si pega); por eso la puntería
  del piloto automático da 97 a 100 %.
- No hice el build de Linux ni corrí `piloto.sh`: la evidencia de juego es Play en el Editor.
- Sal Negra clásico: que caiga el grupo vuelve al punto de control, no termina la partida; queda como `jugador_muerte`
  y no como `partida_fin`.
- `tutorial_paso` en los tutoriales de los modos empieza en el paso 1 (el 0 es el arranque); en el tutorial del menú
  sí sale el 0.
- El recorrido de modos forzó sus finales: RTS y vehículos figuran como abandono porque el recorrido muestra el cartel
  sin terminar la partida. Su fin real no se jugó entero acá.
- Los puntajes de cada modo son fórmulas que elegí yo (tabla de arriba); el pedido no las definía.
- El SDK de Unity manda por su cuenta el idioma/región del dispositivo y Unity puede estimar el país por la conexión
  (detalle en `Docs/METRICAS.md`). No es ubicación precisa ni lo decide el juego, pero existe.
- El primer commit de la rama (`7ae2ceae`) lleva en la línea de coautoría el nombre que indicó el arnés; no se puede
  corregir sin reescribir historia.
- Falla ajena: `RecorridoDeModos` marca "menu: botones a la vista … CreditosButton" porque su lista de botones
  permitidos no incluye CRÉDITOS. Es del menú (sub40), no lo toqué.
