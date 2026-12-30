# Mapa de archivos
> 2090 scripts. Generado el 2026-12-30 15:37 UTC.

## Actors — 4 scripts, 1,120 lineas

> El soldado: identidad, piezas, motor de movimiento y aspecto.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SoldierLook.cs` | 448 | SoldierLook, Paleta | Viste al soldado segun su clase: cambia la malla del SkinnedMeshRenderer por la variante armada por SoldierVariantBuilde… |
| `SoldierMotor.cs` | 437 | SoldierMotor | Mueve el transform. Lo usan por igual el jugador y la IA detrás de la misma llamada, sin que a ninguno le importe quién … |
| `Soldier.cs` | 160 | Soldier | Reúne las piezas del GameObject y las expone. No decide nada por sí mismo. Se auto-inicializa en Awake a partir de sus p… |
| `SoldierClasses.cs` | 75 | SoldierClasses, Def | Las clases del juego, en un solo lugar: como se llama, que modelo lleva, que armas trae (las teclas 1/2/3 son sus ranura… |

## Ai — 17 scripts, 4,404 lineas

> Cerebro de una unidad no poseida y el driver que avanza la simulacion.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `AiBrain.cs` | 1369 | CombatStance, AiBrain | Postura de combate de una unidad. Libre es el comportamiento historico y por defecto: las otras dos NO son un camino de … |
| `AiBrain.Tactica.cs` | 815 | AiBrain, CoverSubState | Parte "tactica" del cerebro: coberturas (ordenadas por el jugador o buscadas por el propio enemigo en combate), seguir a… |
| `AiBrain.Navegacion.cs` | 275 | AiBrain | AiBrain (parte): navegacion. Simple a proposito: el NavMeshAgent calcula la ruta y el cuerpo la sigue (SoldierMotor apli… |
| `AiBrain.Sentidos.cs` | 252 | AiBrain | AiBrain (parte): linea de tiro, posturas, cobertura y sensado del enemigo mas cercano. |
| `AiBrain.Herido.cs` | 246 | AiBrain | Bug #087 ("un aliado herido se manda al muere"): antes un aliado con poca vida seguia cargando contra el enemigo (Herido… |
| `AiBrain.Granadas.cs` | 185 | AiBrain | Granadas para la IA: (57) los aliados las lanzan contra enemigos agrupados, y los enemigos tambien en DIFICIL; (58) cual… |
| `AiBrain.Vehiculos.cs` | 182 | AiBrain | Pedido explicito: "que los enemigos me ataquen si estoy en el tanque". Antes esto era imposible: el jugador (o cualquier… |
| `WorldSimulationDriver.cs` | 176 | WorldSimulationDriver | Avanza IA, armas y vehículos cada frame en Play mode real. El test automático no usa esto: simula el mismo paso a mano p… |
| `AiBrain.Revivir.cs` | 157 | AiBrain | Ronda 13 (punto 1): "el companero revivido no me sigue ni obedece ninguna orden". Habia cuatro caminos para revivir (tec… |
| `VigilanteDeAtascos.cs` | 133 | VigilanteDeAtascos, Accion, Registro | Bug #79 (2026-12-15, SC_Operacion, fase Resistir): "se quedaron trabados todos los enemigos aqui, solucionalo". En el in… |
| `PathPreview.cs` | 126 | PathPreview | Item 218: vista previa de la ruta. Antes de este item el jugador no tenia forma de saber POR DONDE iba a ir la escuadra:… |
| `AiBrain.Disparo.cs` | 123 | AiBrain | Ronda 11 (puntos 3, 12 y 13): como dispara la IA. Antes cada soldado gatillaba en el mismo tick en que entraba en Attack… |
| `AiBrain.Cargas.cs` | 110 | AiBrain | Bug #106: con una carga explosiva a punto de detonar (CargaExplosiva con la mecha encendida) los aliados de la IA no rea… |
| `AiBrain.ImpactosContraParedes.cs` | 91 | AiBrain | AiBrain (parte): "los enemigos disparan a un edificio" (bug #193). Si la linea de tiro dice que hay vista pero las balas… |
| `AjustesDeEscuadra.cs` | 82 | AjustesDeEscuadra | Ajustes de la escuadra aliada, editables desde el Inspector. GameObject: "Systems/AjustesDeEscuadra" (componente Ajustes… |
| `AiBrain.Separacion.cs` | 67 | AiBrain | Bug #086 ("los enemigos se solapan"): el NavMeshAgent solo planifica (sin evitacion, ver SyncAgentSettings) y NavService… |
| `AiState.cs` | 15 | AiState | — |

## Camera — 2 scripts, 1,163 lineas

> Rig de camara: hombro, RTS, transiciones, sacudidas, zoom.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CameraRig.cs` | 1117 | ControlMode, CameraRig | Posee la cámara y delega su posición en el modo activo (FPS u RTS). |
| `CameraFxSettings.cs` | 46 | CameraFxSettings | Interruptor global de los efectos de camara (sacudida, balanceo al caminar, viñeta de velocidad, destellos, latido). Es … |

## Catalog — 3 scripts, 182 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaCatalog.cs` | 131 | CursadaCatalog | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaEffectInfo.cs` | 37 | CursadaEffectInfo | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaEffectKind.cs` | 14 | CursadaEffectKind | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Combat — 15 scripts, 3,683 lineas

> Vida, dano, armas, proyectiles y catalogo.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Projectile.cs` | 1254 | Projectile, EfectoPendiente | Viaja, comprueba su propio impacto por distancia (sin física) y se devuelve solo al pool. Nunca lo instancia nadie salvo… |
| `WeaponHolder.cs` | 1008 | WeaponChangedEvent, WeaponHolder | Un solo evento para "este soldado tiene otra arma puesta", sin importar el camino (recogida del piso, ciclado 1/2/3, IA)… |
| `Granada.cs` | 294 | Granada | Granada de mano (tecla [G], ronda 7). Se tira con una parabola que ella misma calcula: la vista previa que se dibuja al … |
| `Health.cs` | 294 | Health | Única responsabilidad: llevar la cuenta de puntos de vida y avisar cuando cambian o llegan a cero. No sabe que existe un… |
| `HitboxCabeza.cs` | 166 | HitboxCabeza | Bug #044: "si le apunto y disparo en la cabeza deberia decir HEADSHOT; debe haber un cubo de collider especial para la c… |
| `NoFrenaBalas.cs` | 164 | NoFrenaBalas, SuperficieVisible | Marcador (#409/#410, "bug de colliders de disparos"): el collider SIGUE frenando el movimiento (NavService.BlocksMovemen… |
| `WeaponModels.cs` | 142 | WeaponModels | Carga (y cachea) los prefabs de arma real armados por SP.EditorTools.WeaponPrefabBuilder a partir de los FBX de Assets/A… |
| `ProjectilePool.cs` | 126 | ProjectilePool | Dueño del pool de proyectiles. Cero Instantiate en combate: todo pasa por acá. El pool en sí (ObjectPool<T>) es estado d… |
| `WeaponCatalog.cs` | 85 | WeaponCatalog, Spec | Estadísticas y color de cada arma, en un solo lugar. Las armas recogibles del piso (WeaponPickup) y las teclas rápidas 1… |
| `WeaponPickup.cs` | 81 | WeaponPickedUpEvent, WeaponPickup | Cubo en el mundo que representa un arma. Al equiparla (E cerca), cambia el arma del soldado: daño, cadencia y el color d… |
| `TeamCombatState.cs` | 34 | TeamCombatState | — |
| `IWeapon.cs` | 13 | IWeapon | Contrato mínimo de un arma equipable. Un arma cuerpo a cuerpo puede implementar esto sin implementar recarga (eso vive e… |
| `WeaponKind.cs` | 11 | WeaponKind, ReticleStyle | Los tres primeros se mantienen (los serializa el prefab de armas del piso); los nuevos se agregan al final para no corre… |
| `RoleType.cs` | 6 | RoleType | Flanker se agrega al final: el enum se serializa en las escenas. |
| `TeamId.cs` | 5 | TeamId | — |

## Composition — 1 scripts, 59 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaInstaller.cs` | 59 | CursadaInstaller | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Controller — 3 scripts, 258 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaPostDirector.cs` | 166 | CursadaPostDirector | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaPostController.cs` | 79 | CursadaPostController | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `ICursadaPassOutput.cs` | 13 | ICursadaPassOutput | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Core — 61 scripts, 11,077 lineas

> Servicios sin escena: bus de eventos, registros, grilla espacial, navegacion, pools, idioma, dificultad.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SesionLog.cs` | 947 | IEstadoGuardable, SnapSoldado, SnapVehiculo | Una mision (o cualquier sistema) con estado propio que entra en el registro de sesion y se puede restaurar. |
| `WaypointGraph.cs` | 696 | WaypointGraph, NodeMinHeap | ITEM 226 -- Grafo de waypoints (grilla + A* sobre el plano XZ). POR QUE EXISTE (y por que NO es una optimizacion). El mo… |
| `CapturasDeBuild.Combate.cs` | 527 | CapturasDeBuild | R13 T0: tomas de combate (cuchillo, cohetes contra el heli, revivir) y del tanque. |
| `GrabadorDePartida.cs` | 437 | GrabadorDePartida, Item, CapturaDeAudio | Graba la partida a un MP4 (con sonido) y deja, junto al video, un registro de eventos con el tiempo EXACTO del video (fa… |
| `CapturasDeBuild.Lista.cs` | 434 | CapturasDeBuild, Grupo, ResPerf | Ronda 13, T0 (2026-11-16): lista ordenada de tomas del arnes "-capturas" y ayudantes comunes. Las tomas viven en Captura… |
| `Coberturas.cs` | 432 | Coberturas | Los puntos de cobertura del mapa: donde pararse para tener un obstaculo entre uno y el enemigo. Que cuenta como obstacul… |
| `SubidaDeBug.cs` | 416 | ReporteSubida, SubidaDeBug, Respuesta | Todo lo que viaja al Sheet en un reporte. imagen: JPG ya comprimido; datosJson: objeto JSON {"Columna":valor,...}. |
| `BancoDeRafagas.cs` | 379 | BancoDeRafagas, Fila, FisicaMedida | 2026-12-15 (pedido "picos de ms con MUCHOS cohetes y destruir y destruir"): banco REPRODUCIBLE de rafaga de cohetes con … |
| `LocTextos.cs` | 370 | LocTextos | Textos del tutorial y de la mision en ingles (item 27). Loc los suma a su tabla al iniciar; la clave es el texto origina… |
| `CapturasDeBuild.cs` | 350 | CapturasDeBuild | Capturas DESDE LA BUILD para validar un cambio de antes/despues (2026-11-13): "StrategicPoint.exe -capturas <carpeta>" e… |
| `PartidaGuardada.cs` | 324 | PartidaGuardadaDatos, PartidaGuardada, Info | v2 (Cola #2, 2026-11-27): resumen legible del progreso de los objetivos al guardar (terminal, salida norte, puestos, tom… |
| `ContextoDeBug.cs` | 308 | ContextoDeBug, Vigilante | Columnas nuevas del reporte de bugs (plan de Opus 5.5: Docs/PLAN_columnas_bugs_opus.md, 2026-11-08). Un solo armador par… |
| `ReporteDeBug.cs` | 296 | ReporteDeBug | Pedido: "cuando apriete U para reportar, que me abra un cuadro de dialogo para escribir, que se ponga en PAUSA hasta que… |
| `Coberturas.Puntuada.cs` | 275 | CoberturasPuntuadas, Eleccion | Eleccion PONDERADA de cobertura (pedido: "que la IA use las coberturas al atacar con decisiones ponderadas segun su vida… |
| `NavService.cs` | 269 | NavService | EL PEGAMENTO QUE FALTABA. El proyecto ya tenia WaypointGraph (A*) y FlowField, escritos y cubiertos por la suite headles… |
| `Events.cs` | 238 | DamageTakenEvent, HealedEvent, EntityDiedEvent | Eventos: structs inmutables. Nunca llevan una referencia a un MonoBehaviour, solo ids, posiciones y valores. Es la única… |
| `CapturasDeBuild.Ronda17.cs` | 233 | CapturasDeBuild | Ronda 17: tomas ANTES/DESPUES del atlas. Usa SOLO APIs que ya existian en la build anterior (lo nuevo se lee por reflexi… |
| `CapturasDeBuild.Mundo.cs` | 229 | CapturasDeBuild | R13 T0: tomas del mundo (inicio, reservas, salida norte, patio del tanque, plaza, camion, desierto, huida, compuerta, al… |
| `NavMeshViva.cs` | 225 | NavMeshViva | EL NAVMESH QUE SE QUEDABA CON LOS MUROS EN PIE. El NavMesh se hornea en el editor y en partida no cambiaba nunca. Cuando… |
| `FlowField.cs` | 222 | FlowField | Item 227: campo de flujo. ADVERTENCIA HONESTA SOBRE CUANDO USARLO. Este proyecto mueve a los soldados en linea recta (So… |
| `Dificultad.cs` | 209 | NivelDificultad, Dificultad, Perfil | Dificultad de la partida: se elige al tocar JUGAR y reparte "potenciadores" de vida y dano a tres grupos: los ENEMIGOS, … |
| `Vegetacion.cs` | 204 | Vegetacion | Arbustos y bosques del terreno jugable (la mancha incluye 1,5 m de margen alrededor de cada arbol y matorral). Pedido ex… |
| `Loc.cs` | 196 | Idioma, Loc, LocTraductor | Localizacion (item 27), espanol -> ingles. El texto original del juego es la CLAVE (no hay tablas de ids que mantener): … |
| `Deslizador.cs` | 192 | Deslizador | Resolucion de colision para cuerpos que se mueven ESCRIBIENDO EL TRANSFORM, que es como se mueve todo en este proyecto: … |
| `SpatialGrid.cs` | 192 | SpatialGrid | ActorRegistry.FindNearest(EnemyInRange) barre linealmente TODOS los soldados en cada llamada. AiBrain.Tick() llama a esa… |
| `ActorRegistry.cs` | 175 | ActorRegistry | Registro simple de soldados vivos en la escena, para consultas de distancia y de sensado. Sustituye a FindObjectOfType. |
| `ValidacionDeBuild.cs` | 162 | ValidacionDeBuild | 2026-11-27: "StrategicPoint.exe -validar <carpeta>" hace UNA corrida directo contra la build: desde el menu elige cada t… |
| `DificultadAdaptativa.cs` | 151 | DificultadAdaptativa, DificultadAdaptativaTicker | Bug #240 ("quiero un sistema de dificultad para que se ajuste y sea desafiante, y que vayan variando los danos de los en… |
| `ApoyoEnElPiso.cs` | 128 | ApoyoEnElPiso | Nadie deberia estar flotando ni enterrado, y habia de los dos. En SC_TestLevel -- la escena que arma la suite headless -… |
| `EventBus.cs` | 128 | EventBus, ActionDisposable | Bus de eventos desacoplado: los emisores publican, los oyentes se suscriben. Ninguno de los dos se conoce entre sí. |
| `ObjectPool.cs` | 117 | IPoolable, ObjectPool | Un objeto agrupable sabe reiniciarse al salir del pool y limpiarse al volver. |
| `PruebaEnPlayer.cs` | 109 | PruebaEnPlayer, Mirador | Prueba de la build SIN tocar el mouse ni el foco: "StrategicPoint.exe -pruebaop [-pruebaop-seg 60]" entra solo al nivel … |
| `ModoDios.cs` | 104 | ModoDios, VigilanteDeVelocidadDios | MODO DIOS ([F4]): nadie del bando del jugador recibe dano. Ni el soldado que manejas, ni la escuadra ni el civil. El tan… |
| `MetricasDeBuild.cs` | 100 | MetricasDeBuild, Corredor | Modo de medicion para builds: `Juego.exe -spmetrics` carga SC_Gameplay desde el menu (o donde este), espera 6 s de calen… |
| `WorldSystemsRegistry.cs` | 97 | WorldSystemsRegistry | Mismo patron que ActorRegistry, pero para los tres tipos que WorldSimulationDriver necesita recorrer cada frame. Antes e… |
| `AyudaDebugger.cs` | 94 | AyudaDebugger | Bugs #045 y #048: Ctrl+Borrar es el atajo de Unity (URP) para el "Rendering Debugger" (Display Stats, Frequently Used, R… |
| `AuditoriaDeCamaras.cs` | 74 | AuditoriaDeCamaras | #53/#54 (2026-12-15): en la Operacion Cuartel la pantalla se veia "tapada" por una camara que no era la del jugador: una… |
| `IluminacionTactica.cs` | 74 | IluminacionTactica | LA LUZ COMO RIESGO (diseño del nivel). De noche, un enemigo solo te ve a distancia completa si estas ILUMINADO: bajo una… |
| `CapturasDeBuild.R15.cs` | 73 | CapturasDeBuild | Ronda 15: capturas del atlas (ANTES con la build del 18/11 14:44, DESPUES con la actual) de lo que se ve en pantalla de … |
| `AjustesDeDano.cs` | 71 | AjustesDeDano | Pedido 2026-11-13: "sliders para regular dano propio y dano enemigo; ese coeficiente se aplica global; con sliders y num… |
| `PisoReal.cs` | 69 | PisoReal | Bugs #287/#294 (cosas que "levitan" tras una explosion; marcas en el aire): el piso REAL bajo un punto, sin contar lo qu… |
| `CapturasDeBuild.Reportes17.cs` | 66 | CapturasDeBuild | R14: recrea la camara exacta de los 31 reportes del 17/11 (F2 del tester) para tener el ANTES y el DESPUES de cada nota.… |
| `ComandosDeDepuracion.cs` | 57 | ComandosDeDepuracion | Ronda 11 (punto 15): comandos de prueba para reproducir a mano el caso "muere el soldado que manejo" y ver si viene el m… |
| `GameLog.cs` | 54 | GameLog | Log de flujo de juego (menú, pausa, victoria/derrota, ordenes de alto nivel) separado a propósito de TestLog: TestLog es… |
| `InteligenciaDeEnemigos.cs` | 54 | InteligenciaDeEnemigos | Pedido explicito: "en rojo los enemigos solamente los que los aliados hayan visto o vos hayas visto o te hayan disparado… |
| `ProgresoDeNiveles.cs` | 51 | ProgresoDeNiveles | Ronda 19 (plan R19 v2, punto 1, tarea A1): que niveles del menu se terminaron y el mejor tiempo de cada uno. Estatico y … |
| `PerfSec.cs` | 50 | PerfSec | 2026-12-15 (pedido "picos de ms con muchos cohetes"): cronometros por SECCION que funcionan tambien en la build (no solo… |
| `RecursosCache.cs` | 41 | RecursosCache | Resources.Load con memoria: el primer pedido carga, los siguientes salen de un diccionario. No guarda los fallos (un .mp… |
| `ReinicioDeEstaticos.cs` | 41 | ReinicioDeEstaticos | Con "Enter Play Mode sin recarga de dominio" los estaticos sobreviven entre una corrida y la otra (modo dios, regeneraci… |
| `BuscarHijo.cs` | 34 | BuscarHijo | Busca un hijo por nombre (o por ruta "A/B/C") recorriendo SOLO los hijos directos de cada nivel. Mismo resultado que Tra… |
| `CargadorDeEntorno.cs` | 33 | CargadorDeEntorno | EL ENTORNO DE SC_Operacion VIVE EN TRES ESCENAS ADITIVAS (cuartel, ruta, ciudad). Cada sector es la raiz de su propia es… |
| `DificultadVigilante.cs` | 33 | DificultadVigilante | C2 (2026-12-14): "todos los coeficientes de dificultad, sin excepcion". La vida solo se escalaba al arrancar la partida … |
| `LocAjustes.cs` | 33 | LocAjustes | PM2: textos nuevos de Configuraciones, de la reasignacion de controles y de los subtitulos, en ingles. Loc los suma a su… |
| `BarreraSoloEnemigos.cs` | 32 | BarreraSoloEnemigos | Collider que bloquea al jugador y a sus aliados pero DEJA PASAR a los enemigos: lo llevan las entradas de las reservas (… |
| `RaicesDeEscena.cs` | 29 | RaicesDeEscena | Busca un objeto que es RAIZ de escena por su nombre. Recorre solo las raices de las escenas cargadas (decenas de objetos… |
| `CapturasDeBuild.Subida.cs` | 28 | CapturasDeBuild | Prueba REAL de la subida al Sheet desde la build: abre el dialogo [U], confirma con una nota de prueba y espera la respu… |
| `WebGlOptimizador.cs` | 27 | WebGlOptimizador | Ajustes de ejecucion solo para la build WebGL, sin tocar los assets de calidad de PC: el navegador corre en un solo hilo… |
| `TestLog.cs` | 25 | TestLog | Logueo con timer para el test de integración. [t=0.00s] mensaje. |
| `SceneLoader.cs` | 24 | SceneLoader | Unico punto de entrada para cambiar de escena en el juego real. Antes cada pantalla (menu, victoria/derrota, pausa, tuto… |
| `CamaraPrincipal.cs` | 22 | CamaraPrincipal | Camara principal cacheada: Camera.main busca por tag en cada llamada; aqui se resuelve una vez y solo se vuelve a buscar… |
| `AjusteDeTiempoFisico.cs` | 17 | AjusteDeTiempoFisico | Pedido "picos de ms con muchos cohetes": Unity recupera el tiempo perdido de un frame lento ejecutando varios pasos de f… |

## Demo — 1 scripts, 671 lineas

> Corredor de demo automatica.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `AutoDemoRunner.cs` | 671 | AutoDemoRunner | Corre las 4 fases del guion de prueba en Play mode real (no en Edit mode como HeadlessTestRunner): usa las mismas APIs p… |

## Editor — 458 scripts, 112,289 lineas

> Herramientas de Editor: suite headless, constructores de escena, pipelines de arte.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `HeadlessTestRunner.cs` | 4390 | HeadlessTestRunner, BenchResult, StressResult | Construye el entorno de prueba (suelo, obstáculos, prefabs, 3 soldados, cámara, UI, pool de proyectiles) y corre las 3 f… |
| `HeadlessTestRunner.Fases8a12.cs` | 1616 | HeadlessTestRunner | HeadlessTestRunner (parte): fases 8 a 12 de la suite. |
| `BlockoutArtDresser.cs` | 1320 | BlockoutArtDresser | "Implementa arte en todo": viste el BLOCKOUT (cubos grises) con los prefabs de arte de Assets/_Project/Prefabs/ArteMundo… |
| `ChecksBugs065.Hoy.cs` | 1314 | ChecksBugs065 | Tanda del 2026-11-06 (bugs #345-#353 + "distinguir asalto y francotirador"). Cada check deja capturas en Assets/Validaci… |
| `ArtSetup.cs` | 1064 | ArtSetup, Prop, RecalibrarAlturaAlReimportar | Pipeline de importacion del arte de Assets/ARTS. Es una herramienta y no un README con pasos a mano a proposito: el arte… |
| `ValidadorJugabilidad.cs` | 966 | ValidadorJugabilidad, Fs | Validador de jugabilidad de la Operacion Cuartel (Informes/11_Validacion_jugabilidad.md). Un "jugador automatico" que re… |
| `WorldArtPipeline.cs` | 915 | WorldArtPipeline, Volumen, ReglaCategoria | Pipeline del pack de arte nuevo (Assets/ARTS/SP_Arte/_FBX_Export): ~90 mallas modulares/ambiente/vehiculos/personajes/ar… |
| `StationBuilder.cs` | 902 | StationBuilder, ShowcaseBuildUtil, ThinAxis | VFXFinal · WP-18 · contrato v1 |
| `ArtBuilder.cs` | 812 | ArtBuilder, Volumen, PropDef | Segunda mitad del pipeline de arte: con los FBX ya importados y materializados por ArtSetup, esto arma lo que el juego u… |
| `GenerationPipeline.cs` | 806 | GenerationOptions, GenerationPipeline, BuilderFailedException | VFXFinal · WP-19 · contrato v1 · WP-P4: renderer de efectos resuelto por nombre · WP-27: el catálogo del pipeline son la… |
| `Geometry3D.cs` | 801 | Vec3d, ColorD, RawVertex | VFXFinal · WP-16c · contrato v1 Geometría 3D pura (sin UnityEngine): vectores, malla "cruda" (RawMesh) y poliedros conve… |
| `HeadlessTestRunner.Fase23.cs` | 799 | HeadlessTestRunner | La suite corre en Edit mode, donde Unity NO llama Awake/OnEnable/OnDisable a un MonoBehaviour comun (ver CameraRig.Ensur… |
| `AmbientacionDelNivel.cs` | 778 | AmbientacionDelNivel, EstiloDeFarola | AMBIENTACION del nivel de SC_Gameplay (pedido explicito: "que el camino este iluminado", "mejora la iluminacion" y "la a… |
| `LevelBlockoutBuilder.cs` | 763 | LevelBlockoutBuilder, Bloque, Ronda | "Blockout" del nivel de SC_Gameplay: SOLO pintura de terreno + cubos. Todo el bloqueo es un cubo (BoxCollider + Obstacle… |
| `HeadlessTestRunner.Fases13a17.cs` | 740 | HeadlessTestRunner | HeadlessTestRunner (parte): fases 13 a 17 de la suite. |
| `Geometry2D.cs` | 727 | Vec2d, ForgeRandom, ForgeNoise | VFXFinal · WP-16c · contrato v1 Matemática pura de las forjas (sin UnityEngine): vectores 2D, azar y ruido deterministas… |
| `ArteDeOperacion.cs` | 709 | ArteDeOperacion, CeldaTrim, MapaTrim | Pedido: "agrega arte a todo, no quiero ver blocking, mejora el nivel". Cubos de SC_Operacion que seguian siendo cajas gr… |
| `ChecksBugs065.Wp1.cs` | 704 | ChecksBugs065 | WP1: combate. #094 headshots, #095 municion en el HUD, #079 rachas, #065 cursor de baja, #096 Q con margen y diana. Hay … |
| `OperacionBuilder.CiudadDeCubos.cs` | 682 | OperacionBuilder, OcupacionCc, MallaCc | Ciudad de cubos que puebla el RESTO del mapa (800 x 800) fuera del recorrido jugable: manzanas de edificios-cubo de altu… |
| `OperacionBuilder.cs` | 680 | OperacionBuilder | "Operacion Cuartel": nivel NUEVO de blockout (SC_Operacion). Todo el escenario es cubos (con colliders y NavMesh real); … |
| `ChecksBugs065.Nov08b.cs` | 675 | ChecksBugs065 | Checks de los bugs #396-#414 (2026-11-08, segunda tanda). Plan: Docs/PLAN_bugs_396_414_opus.md. |
| `CatalogValidator.cs` | 671 | ICatalogProbe, AssetDatabaseCatalogProbe, CheckEntry | / <summary>Lo que el validador necesita del proyecto (real: AssetDatabase; en tests, un doble).</summary> |
| `ArteDeOperacion.Pasada2.cs` | 655 | ArteDeOperacion, Lote | Segunda pasada de arte ("mejora todo lo que puedas"): lo que despues de la primera seguia leyendose como blocking. de es… |
| `OperacionBuilder.Huida.cs` | 650 | OperacionBuilder | Zona 4: patio del tanque, autopista, plantilla de la camioneta enemiga y helicoptero (OperacionDirector.Huida/Extraer). |
| `ChecksBugs065.Wp6.cs` | 644 | ChecksBugs065 | WP6: vehiculos y tanque. #091 giro/anillo/cruceta, #090 el tanque destruye obstaculos, #069/#071 aliados contra vehiculo… |
| `Ec02_GranadaIncendiariaAssets.cs` | 622 | Ec02_GranadaIncendiariaAssets, OwnAssets | VFXFinal · A9 · contrato v1 |
| `ChecksBugs065.Nov08.cs` | 622 | ChecksBugs065 | Checks de los bugs #368-#395 (2026-11-08). |
| `CursadaCodecs.cs` | 617 | ImagenRgba, PngCodec, JpegGrisCodec | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Codificadores de imagen sin UnityEngine ni zlib de… |
| `VfxAutoprueba.cs` | 589 | VfxAutoprueba | VFXFinal · WP-18 · contrato v2-SP |
| `HeadlessTestRunner.Fase21.cs` | 587 | HeadlessTestRunner | FASE 21 (Ronda 13): los doce pedidos de la ronda. Cada bloque nombra el punto del pedido que audita. 1 revivido obedece … |
| `ChecksBugs065.Wp10.cs` | 581 | ChecksBugs065 | WP10 (#101): RESISTIR dependiente del RTS, "DIRIGIR LA DEFENSA DESDE LA RADIO". Play FRESCO por check (ChecksBugs065.Cor… |
| `ChecksBugs104.Guardado.cs` | 574 | ChecksBugs065, CasoDeGuardado | P10 (#120): checks del guardado de partida. Todos corren en ModoPrueba (archivo partida_<escena>_prueba.json): la partid… |
| `ChecksBugs065.Wp9a.cs` | 568 | ChecksBugs065 | WP9a: rediseno de los Puestos (#082, #085 parte puestos, #084 con la carga) y la cinematica inicial (#097 parte 1). Hay … |
| `GraphValidator.cs` | 565 | GraphMetrics, IGraphInspector, DslGraphInspector | VFXFinal · WP-19 · contrato v1 |
| `ChecksBugs065.Wp5a.cs` | 560 | ChecksBugs065 | WP5a: interaccion con [E]. #083/#084 rol requerido y cartel, #088 revivir con animacion y bloqueo, #089 sonido y anillos… |
| `BlockoutScenesBuilder.cs` | 554 | BlockoutScenesBuilder | Cinco escenas de PURO BLOCKING para diseno de niveles (SC_Blockout_01..05): solo cubos de color plano, rampas, plataform… |
| `ChecksBugs065.Bugs256a281.cs` | 547 | ChecksBugs065 | Tanda de bugs #256-#281 (pedidos de juego del 2026-10-19). Cada check pide un Play FRESCO sobre SC_Operacion: ChecksBugs… |
| `ChecksBugs065.Wp8.cs` | 542 | ChecksBugs065 | WP8: rediseno del cuartel (#078). Hay que estar en Play sobre SC_Operacion y conviene un Play fresco por check (ChecksBu… |
| `SharedSubGraphs.cs` | 541 | SharedSubGraphs | VFXFinal · WP-16 · contrato v1 |
| `HierarchyPowerTools.cs` | 533 | HierarchyPowerTools | Caches de GUI y GC Alloc |
| `EstrategiaDelNivel.cs` | 521 | EstrategiaDelNivel | LA ESTRATEGIA DEL NIVEL: que cada camino pida un ROL distinto y que cambiar de soldado sea la decision clave. ASALTO (Do… |
| `ChecksBugs065.Nov13b.cs` | 518 | ChecksBugs065 | Checks de los tres enemigos nuevos del 2026-11-13: pesado mas grande y violeta (950a), escudero (951a), perro (952a) y s… |
| `AudioForge.cs` | 514 | AudioNames, AudioForge, OnePole | VFXFinal · WP-16c · contrato v1 Forja de audio propia: síntesis por código (osciladores, ruido blanco y rosa con semilla… |
| `ChecksBugs065.Vfx.cs` | 513 | ChecksBugs065 | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R19z.cs` | 512 | ChecksBugs065 | Ronda 19, T0.2 (Docs/PLAN_R19_v2.md, seccion 6.2): tomas ANTES/DESPUES con camara propia a RenderTexture (patron R18bFot… |
| `ChecksBugs104.Rts.cs` | 512 | ChecksBugs065 | Tanda #104-#132, P6: RTS, controles, lectura y ordenes (#116, #121, #124, #117, #119, #112, #118, #115). En RTS no se pu… |
| `Ex02_PropagacionFuegoAssets.cs` | 509 | Ex02_PropagacionFuegoAssets, Parts | VFXFinal · A3 · contrato v1 |
| `ChecksBugs065.R19b.cs` | 509 | ChecksBugs065, R19bMedida | Ronda 19, carril B (plan Docs/PLAN_R19_v2.md, puntos 2 y 9). 994c/994d: el PESADO (marcador sobre la cabeza, parpadeo de… |
| `ValidacionBugs.cs` | 506 | ValidacionBugs | Validacion automatica de los bugs 8-21 + el nivel completo (pedido: "itera 20 veces si o si todo el nivel y sobre los bu… |
| `ChecksBugs065.Wp9b.cs` | 498 | ChecksBugs065, W9bCarrera | WP9b: HUIR rediseñado (#097 parte 2 + #073 ajuste). Hay que estar en Play sobre SC_Operacion y conviene un Play FRESCO p… |
| `OperacionBuilder.Mansion.cs` | 497 | OperacionBuilder | La mansion de la ciudad (ver MansionGeometria): se arma como UN prefab entero (P_Op_8_Mansion) y se instancia en la esce… |
| `ChecksBugs065.Wp4.cs` | 493 | ChecksBugs065, W80Res | WP4: IA de combate. #080 (enemigo que no dispara), #081 (cubrirse para disparar), #074 (aliados usan coberturas), #085 (… |
| `ChecksBugs065.Wp2.cs` | 490 | ChecksBugs065 | WP2: audio. #065 muerte 3D y mas baja, #095 disparos 3D con distorsion y nada 2D salvo musica/ambiente/UI, #072 graves y… |
| `ShowcaseSceneBuilder.cs` | 483 | ShowcaseSceneBuilder, Placed | VFXFinal · WP-18 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro por catálogo) |
| `OperacionBuilder.Ambiente.cs` | 482 | OperacionBuilder, MallaGen | Ambiente de la Operacion (pedido: "el terreno debe ser tierra, algo de pasto, tiendas de campana y todo militar, y en la… |
| `SeedImporter.cs` | 481 | SeedDto, SeedChecksDto, SeedStationDto | VFXFinal · WP-19 · contrato v1 · esquema 2 y LoadCatalogV2: WP-10 · contrato v2-SP |
| `OperacionBuilder.Cuartel.cs` | 480 | OperacionBuilder | Zona 1: cuartel militar (OperacionDirector.Infiltrar). Rediseno WP8 (#078): cuatro sectores con su color, divisiones int… |
| `ChecksBugs104.Resistir.cs` | 473 | ChecksBugs065 | Tanda #104-#132, P7: Resistir rediseñado (#120 revivir / radio como rol / cambio con C, #122 cuentas, #114 pasos y guia)… |
| `ChecksBugs065.Wp5b.cs` | 472 | ChecksBugs065, CasoDeAccion | WP5b: feedback de acciones. #066 engranajes sobre el que opera y sobre el interactuable, #067 animacion para toda accion… |
| `ChecksBugs065.cs` | 471 | EscenaDelCheckAttribute, ChecksBugs065 | Escena en la que corre un check (por defecto SC_Operacion). Lo lee la maquina de fases de ChecksBugs065. |
| `SgGraph.cs` | 469 | SgGraph, Scope | / <summary> / Un Shader Graph (o Sub Graph) en construcción. Se obtiene con <c>Sg.NewGraph</c> / <c>Sg.NewSubGraph</c>, … |
| `RendererDataBuilder.cs` | 469 | RendererDataBuilder, FeatureSpec | VFXFinal · WP-17 · contrato v1 · WP-P4: compatibilidad 2022/6000 (useNativeRenderPass) |
| `TutorialSceneBuilder.cs` | 461 | TutorialSceneBuilder, Cubo | Arma SC_Tutorial: una escena NUEVA hecha a partir de SC_Gameplay (asi trae el jugador, los aliados, el tanque, el HUD, l… |
| `ChecksBugs065.VfxGuion.cs` | 457 | ChecksBugs065 | VFXFinal · WP-18 · contrato v2-SP |
| `Ex06_ClimaAssets.cs` | 446 | Ex06_ClimaAssets | / <summary> / Assets de EX-06 (Lluvia o ceniza): 5 materiales de partículas, config de la vista, instalador, escenario, … |
| `ChecksBugs065.Nov11.cs` | 443 | ChecksBugs065 | Checks de los bugs #415-#422 (2026-11-11). Las capturas de los reportes estan en Registros/bug_415..422_*.png; las "desp… |
| `HeadlessTestRunner.Fase19.cs` | 435 | HeadlessTestRunner | FASE 19 (ronda 9, segunda tanda): ayudas del tutorial, radial legible, boton de menu uniforme, zoom, salto agachado, ord… |
| `Ps03_FuegoChispasAssets.cs` | 427 | Ps03_FuegoChispasAssets | VFXFinal · A7 · contrato v1 |
| `ChecksBugs065.AuditoriaDeNivel.cs` | 423 | ChecksBugs065 | Auditoria de nivel (2026-11-06): (a) los puntos donde aparecen los enemigos (reservas de la escena y puntos de la mansio… |
| `ChecksBugs065.R19d.cs` | 423 | ChecksBugs065, R19dResultado | Ronda 19, carriles C y D (PLAN_R19_v2 3.5 y 3.6). #994i  contraste del escudero con la paleta vigente (default A "antidi… |
| `DslSamples.cs` | 422 | DslSamples, Entry, FileReport | VFXFinal · WP-16 · contrato v1 |
| `OperacionBuilder.FusionOrden.cs` | 419 | OperacionBuilder | Orden del ENTORNO de SC_Operacion. Todo lo estatico y solo visual cuelga de UNA raiz ("Environment"), asi se apaga y se … |
| `SgInternals.cs` | 418 | SgInternals | / <summary> / Todo lo que toca tipos internos de Shader Graph o de URP Editor. Los de Shader Graph se usan directo / (In… |
| `ChecksBugs065.Pendientes.cs` | 417 | ChecksBugs065 | Checks de los bugs que habian quedado sin prueba propia (#242 y #251). Un Play FRESCO sobre SC_Operacion cada uno. 242a … |
| `ChecksBugs065.Bugs303a316.cs` | 414 | ChecksBugs065 | Tanda de bugs #303-#316 (reportes con la tecla U del 2026-10-30). La "u" del nombre es de la tecla, para no pisar Bug303… |
| `Lg10_VictoriaGraphs.cs` | 411 | Lg10_VictoriaGraphs | VFXFinal · WP-24 · contrato v2-SP |
| `CueRecorder.cs` | 407 | CueRecorder | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R17.cs` | 404 | ChecksBugs065 | Ronda 17: evidencia medida de la reaccion al dano (pedidos 2/15) y del trigger contra el blindado (pedido 14). |
| `OperacionBuilder.PulidoFinal.cs` | 403 | OperacionBuilder | Pulido final del Nivel 2 (pedido: "modelos de edificio y PC, mas arte en la parte de hackear, rework salida norte, mas a… |
| `ChecksBugs065.Bugs231a255.cs` | 399 | ChecksBugs065 | Tanda de bugs #231-#255 (pedidos de juego del 2026-10-15). Cada check pide un Play FRESCO sobre SC_Operacion: ChecksBugs… |
| `ChecksBugs065.R20a.cs` | 398 | ChecksBugs065, R20Caja, R20Linea | Ronda 20, punto 1 de COLA_PENDIENTES ("disparo a enemigos y la bala se frena por un collider invisible; queda el decal f… |
| `ChecksBugs065.R19a.cs` | 391 | ChecksBugs065, R19aPref | Ronda 19 (Docs/PLAN_R19_v2.md), checks del carril A (G1): puntos 1 (tutorial y NIVEL 1 terminados), 3 (tutorial simple v… |
| `DetalleR13.cs` | 390 | OperacionBuilder, PiezasR13 | Ronda 13 · T16: assets menos primitivos. Se editan los PREFAB ASSETS (Mobiliario, PlazaCivica, Cam2_Patios y los dos cam… |
| `OperacionBuilder.Arte.cs` | 386 | OperacionBuilder, EspecDeTextura, CeldaTrim | Pedido ("no quiero nada de blocking, todo arte"): los cubos del nivel ya no son de color plano. Cada material del nivel … |
| `SoladoR13.cs` | 384 | OperacionBuilder, CajaR13 | Ronda 13 · T15: la plaza deja de ser un damero de 100 cubos "Adoquin" y pasa a ser un solado real: texturas procedurales… |
| `ShOp04_SangreEscurridaGraphs.cs` | 380 | ShOp04_SangreEscurridaGraphs | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): chorros sólo desde el borde inferior de la mancha |
| `ChecksBugs065.Azotea.cs` | 378 | ChecksBugs065 | Bugs #326-#341 (2026-11-04): objetivo 5 termina RESISTIENDO EN LA AZOTEA hasta el rescate, el helipad es el techo y los … |
| `ShowcaseSmokeBuild.cs` | 375 | ShowcaseSmokeBuild, Result | VFXFinal · WP-19 · contrato v1 · WP-P5 contrato v2-SP (Unity 6) · WP-27: 39 estaciones y logros pendientes en el reporte |
| `AssetBuildContext.cs` | 371 | AssetBuildContext | VFXFinal · WP-19 · contrato v1 |
| `Ec03_DestruccionEtapasAssets.cs` | 365 | Ec03_DestruccionEtapasAssets, Built, WallData | VFXFinal · A4 · contrato v1 |
| `ChecksBugs065.Nuevos.cs` | 365 | ChecksBugs065 | Bugs 318-325 (reportes con la tecla U del 2026-10-30 16:23 a 16:27). Capturas "despues" en Assets/Validacion/v3_NNN_desp… |
| `OperacionBuilder.Ciudad.cs` | 365 | OperacionBuilder | Bug #063: "mejora el diseño del nivel ... mas casas, que sea una ciudad (esta aislada) ... mejora las luminarias y quier… |
| `OperacionBuilder.Ronda13.cs` | 358 | EscenasR13, OperacionBuilder | Ronda 13, Carril E (herramientas de nivel). NADA de esto se ejecuta solo: la Ola 2 lo corre, de a uno y en orden, con la… |
| `OperacionBuilder.CiudadIntegral.cs` | 354 | OperacionBuilder | Rediseno integral de la ciudad: las cuatro manzanas entre el anillo de calles y la cruz estaban vacias (arena). Se llena… |
| `Ex03_ImpactosBalaGraphs.cs` | 352 | Ex03_ImpactosBalaGraphs | VFXFinal · A6 · contrato v1 |
| `UrpAssetPatcher.cs` | 352 | UrpAssetPatcher | VFXFinal · WP-P4 · contrato v2-SP (antes WP-17 · contrato v1) |
| `ChecksBugs065.R20d.cs` | 352 | ChecksBugs065 | Ronda 20, punto 4 de Docs/COLA_PENDIENTES.md ("emprolijar totalmente la zona final": la azotea de la mansion, objetivo 6… |
| `ChecksBugs065.Wp7.cs` | 347 | ChecksBugs065 | WP7: helicoptero de extraccion y cierre de la mision. #075 ondas de viento y polvo, #076 ametralladoras con artilleros, … |
| `OperacionBuilder.Caminos.cs` | 347 | OperacionBuilder, Callejon | Rediseno de caminos (2026-11-03, 50 pasadas): la ciudad y la mansion ganan rutas alternas y opciones tacticas. callejone… |
| `OperacionBuilder.Decorado.cs` | 346 | OperacionBuilder | Pedido ("agrega arte en todo lado, que no haya nada de blocking"): ademas de las texturas, el nivel se viste con 1) deta… |
| `Ps02_EscombrosGraphs.cs` | 338 | Ps02_EscombrosGraphs | / <summary> / PS-02 · Escombros y polvo por material. Genera: / <list type="bullet"> / <item><c>Shaders/PS-02_Fragmento.… |
| `F2MeshForge.cs` | 335 | F2MeshNames, F2MeshSpecs, F2MeshForge | VFXFinal · WP-17 · contrato v2-SP Forja F2 de mallas: las siete mallas propias de los efectos de logro (anexo D de plan2… |
| `MeshForge.Shards.cs` | 335 | WallPiece, MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: esquirlas de vidrio, muro prefracturado y escombros (concreto, madera, … |
| `VfxCompat.cs` | 332 | VfxCompat | VFXFinal · WP-P3 · contrato v2-SP |
| `ChecksBugs104.Combate.cs` | 330 | ChecksBugs065 | Tanda #104-#132, P1: combate. #107/#108 headshot, #110 arma inicial / reservas / ADS, #132 sonido y animacion de recarga… |
| `ChecksBugs065.R20b.cs` | 324 | ChecksBugs065, R20bCheckpoint | Cola de pendientes #2 (2026-11-27): "que mi ultimo guardado guarde tambien el progreso del nivel, no solo aparecer en es… |
| `SpVisibilityBuilder.cs` | 323 | SpVisibilityBuilder | VFXFinal · visibilidad en el juego · contrato v2-SP |
| `FichaPrefabBuilder.cs` | 322 | FichaPrefabBuilder | VFXFinal · WP-18 · contrato v1 |
| `HeadlessTestRunner.FasePM2.cs` | 321 | HeadlessTestRunner | FASE PM2 (consigna "Programacion de Mejoras 2"): configuraciones guardadas y teclas dinamicas. PM2.1 idioma Es/En (contr… |
| `TerrainSetupHelper.cs` | 319 | TerrainSetupHelper | 1. Asegurar carpeta para assets de terreno |
| `WeaponStatusUiPipeline.cs` | 309 | WeaponStatusUiPipeline | Configura e inicializa el panel de arma y municion (WeaponStatus) en modo edicion para que se vea IDENTICO a como se ve … |
| `PesadoArteBuilder.cs` | 303 | PesadoArteBuilder, Acum, Zona | Arte del enemigo PESADO (pedido 2026-11-07: "que haga referencia a ese soldado [el Heavy de TF2], muy parecido pero con … |
| `Ec01_BombardeoAereoAssets.cs` | 299 | Ec01_BombardeoAereoAssets | VFXFinal · A8 · contrato v1 |
| `ChecksBugs065.R20c.cs` | 299 | ChecksBugs065 | Ronda 20, carril C (Docs/COLA_PENDIENTES.md punto 3): "balancear parte blindado: casi imposible de ganar, con 5 bombazos… |
| `SoldierVariantBuilder.cs` | 297 | SoldierVariantBuilder, Pieza, Variante | Arma las VARIANTES de soldado (asalto, flanqueador, medico, fusilero y francotirador) a partir de los FBX de arte de Ass… |
| `Ec02_GranadaIncendiariaGraphs.cs` | 296 | Ec02_GranadaIncendiariaGraphs | VFXFinal · A9 · contrato v1 |
| `ShEl01_OutlineGraphs.cs` | 296 | ShEl01_OutlineGraphs | VFXFinal · WP-P3 · contrato v2-SP |
| `VfxEscena.cs` | 296 | VfxEscena | VFXFinal · WP-18 · contrato v2-SP |
| `Lg08_MisionCumplidaGraphs.cs` | 294 | Lg08_MisionCumplidaGraphs | VFXFinal · WP-24 · contrato v2-SP |
| `ChecksBugs065.Wp3.cs` | 294 | ChecksBugs065 | WP3: UI de opciones, controles y minimapa (#098, #099, #100, #065 minimapa). Hay que estar en Play sobre SC_Operacion. |
| `ChecksBugs104.Extraer.cs` | 294 | ChecksBugs065 | Tanda #104-#132, P8: Extraer y Victoria (#127 oleadas + helicoptero que cubre, #128 los milicianos suben, #129 himno nue… |
| `ShTr01_VegetacionVientoGraphs.cs` | 293 | ShTr01_VegetacionVientoGraphs | VFXFinal · A3 · contrato v1 |
| `ShapeBuilders.cs` | 291 | ShapeBuilders | VFXFinal · WP-16c · contrato v1 Primitivas geométricas puras (sin UnityEngine) sobre RawMesh: superficies paramétricas, … |
| `MeshForge.Vegetation.cs` | 289 | MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: terreno, vegetación (tarjetas y conos con UV de hoja y color de vértice… |
| `Lg06_ObjetivoCumplidoGraphs.cs` | 281 | Lg06_ObjetivoCumplidoGraphs | VFXFinal · WP-22 · contrato v2-SP |
| `CursadaTexturasPropias.cs` | 280 | CursadaTexturasPropias | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Texturas procedurales (sin UnityEngine) que reempl… |
| `Ps03_FuegoChispasGraphs.cs` | 280 | Ps03_FuegoChispasGraphs | VFXFinal · A7 · contrato v1 |
| `PielSoldadoAnalisis.cs` | 279 | PielSoldadoAnalisis, Cadena | Analisis y saneado de los pesos de piel de las mallas de soldado (#109). Las mallas del arte son cajas de bajo poligonaj… |
| `Ps01_ExplosionBombardeoGraphs.cs` | 278 | Ps01_ExplosionBombardeoGraphs | VFXFinal · A6 · contrato v1 |
| `CoberturaBench.cs` | 276 | CoberturaBench, Trial, Seguimiento | Banco de la IA de coberturas (pedido: "iterar 5 veces con medicion"). Corre en Play (SC_Gameplay) con el tiempo acelerad… |
| `VfxChecksLauncher.cs` | 274 | VfxChecksLauncher | VFXFinal · WP-18 · contrato v2-SP |
| `BalanceBench.cs` | 273 | BalanceBench, Resultado | Banco de balance: corre en Play mode (SC_Gameplay) y hace pelear a los soldados entre si con el tiempo acelerado, para m… |
| `ShOp02_TerrenoBosqueGraphs.cs` | 270 | ShOp02_TerrenoBosqueGraphs | / <summary> / SH-OP-02 · Terreno de bosque: <c>Shaders/SH-OP-02_TerrenoBosque.shadergraph</c>. URP Lit opaco, todo proce… |
| `Pp02_AtmosferaGuerraGraphs.cs` | 269 | Pp02_AtmosferaGuerraGraphs | VFXFinal · A5 · contrato v1 |
| `Lg03_BajaConfirmadaGraphs.cs` | 269 | Lg03_BajaConfirmadaGraphs | VFXFinal · WP-21 · contrato v2-SP |
| `NightLightingBuilder.cs` | 267 | NightLightingBuilder | Pedido explicito: "quiero que de la imagen de noche, una noche medio iluminada por lamparas y estrellas en el cielo" + "… |
| `VfxSystem.cs` | 266 | VfxSystem | VFXFinal · WP-P3 · contrato v2-SP |
| `VfxMiniJson.cs` | 266 | VfxMiniJson | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs104.Guia.cs` | 266 | ChecksBugs065 | Tanda #104-#132, P4: guia y feedback en FPS (fases 1-4). #105 aliados que te siguen + carteles sin superponer + guia de … |
| `Lg09_MedallaLogroGraphs.cs` | 262 | Lg09_MedallaLogroGraphs | VFXFinal · WP-23 · contrato v2-SP |
| `Ex05_CrateresAssets.cs` | 259 | Ex05_CrateresAssets | / <summary> / Assets de EX-05 (Cráteres del bombardeo): material del cráter (grafo propio) y del humo (reutiliza / <c>Sh… |
| `MeshForge.Props.cs` | 259 | MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: utilería de escena, íconos de la ficha, muro y proyectiles. Medidas en … |
| `ChecksBugs104.Motor.cs` | 259 | ChecksBugs065 | Tanda #104-#132, P5: motor, efectos y lineas. #126 el soldado que queda apoyado mas alto que su piso baja (no levita a y… |
| `DetectorCarasSolapadas.cs` | 259 | DetectorCarasSolapadas, Cara, Par | Bug #45 (2026-12-14): detector de caras coplanares que se solapan (z-fighting) en las escenas abiertas. Cubos y quads pr… |
| `Ex06_ClimaGraphs.cs` | 257 | Ex06_ClimaGraphs | VFXFinal · A7 · contrato v1 |
| `ChecksBugs065.Nov13d.cs` | 257 | ChecksBugs065, ChecksBugs065 | Tanda del 2026-11-13 (2): fotos del HUD del tanque / ruta / plaza, perros de la ciudad y azotea. Sirven para el "antes" … |
| `OperacionBuilder.Puestos.cs` | 255 | OperacionBuilder | Zona 2 (WP9a, #082/#097/#085): MURALLA DE CONTENCION. Una sola capa transversal en z = -170 (x -61..61, 5 m de alto) con… |
| `Lg02_DestelloCabezaGraphs.cs` | 252 | Lg02_DestelloCabezaGraphs | VFXFinal · WP-20 · contrato v2-SP |
| `AuditoriaDeSolapesR13.cs` | 252 | AuditoriaDeSolapesR13, Hallazgo, Clave | / <summary> / Ronda 13 · T11. Auditoria de SOLO LECTURA de solapes de geometria y objetos duplicados en las 4 escenas de… |
| `RosterUiPipeline.cs` | 247 | RosterUiPipeline | Pedido explicito: "en Roster los bloques... quiero un prefab para cada caso y q tenga puntero al soldado... y se sincron… |
| `SkinTransfer.cs` | 247 | SkinTransfer | POR QUE EXISTE ESTO. El soldado del juego venia con la textura ESTIRADA en franjas, y no era un problema del material: s… |
| `OperacionBuilder.Decals.cs` | 246 | OperacionBuilder | Pedido ("hay lineas separadoras entre los tiles; no deberian tener tiles y si decals para emular variedad y que no haya … |
| `CursadaInstallTool.cs` | 245 | CursadaInstallTool | VFXFinal · WP-28 · efectos de cursada (U-03) · herramienta del editor (Assembly-CSharp-Editor, sin asmdef) |
| `ReadmeEditor.cs` | 243 | ReadmeEditor | Match selection color which works nicely for both light and dark skins |
| `ShEl03_DisolucionGraphs.cs` | 242 | ShEl03_DisolucionGraphs | VFXFinal · A2 · contrato v1 |
| `ShTr01_VegetacionVientoSpGraphs.cs` | 242 | ShTr01_VegetacionVientoSpGraphs | VFXFinal · WP-25b · contrato v2-SP |
| `ChecksBugs065.R19e.cs` | 242 | ChecksBugs065 | Ronda 19, punto 4 "Vestir exterior servidores" (Docs/PLAN_R19_v2.md, 3.4; carril F, parte F de G3). Checks deterministas… |
| `GraphShots.cs` | 241 | GraphShots, Shot, GraphShotSession | VFXFinal · WP-19 · contrato v1 |
| `HeadlessTestRunner.Fase20.cs` | 240 | HeadlessTestRunner | FASE 20 (Ronda 11): fin de partida por escuadra caida, IA con dispersion/rafagas/alcance de arma, umbral de Q, E tap/hol… |
| `LogroStationRegistry.cs` | 239 | LogroStationState, LogroStationRecord, LogroStationRegistry | VFXFinal · WP-27 · contrato v2-SP |
| `ShTr03_LlamasGraphs.cs` | 238 | ShTr03_LlamasGraphs | / <summary> / SH-TR-03 · Llamas: <c>Shaders/SH-TR-03_Llamas.shadergraph</c> (URP Unlit transparente aditivo, dos caras, … |
| `F2SubGraphs.Forms.cs` | 238 | F2SubGraphs | VFXFinal · WP-17 · contrato v2-SP Subgrafos de formas: SGS_Polar, SGS_FormaPorDistancia y SGS_SieteSegmentos. |
| `OperacionBuilder.MansionLujo.cs` | 238 | OperacionBuilder | Las veinte pasadas de lujo de la mansion (todo visual, sin colliders: el NavMesh no cambia). Cada Iter* es una pasada. |
| `Lg08_MisionCumplidaAssets.cs` | 237 | Lg08_MisionCumplidaAssets | VFXFinal · WP-24 · contrato v2-SP |
| `OperacionBuilder.Servidores.cs` | 237 | OperacionBuilder | Pedido: "la parte de servidores mejorala, que sea mas estilo servidores y que tenga puertas de acceso y computadoras y m… |
| `ChecksBugs065.R19c.cs` | 234 | ChecksBugs065 | Ronda 19, carril E (PLAN_R19_v2 3.7 y 3.8; G3 parte E). Los de fachada (994g/h) van en R19e.cs (carril F). #994k  anillo… |
| `VfxInternals.cs` | 233 | VfxInternals | VFXFinal · WP-P3 · contrato v2-SP |
| `CursadaReemplazos.cs` | 227 | TipoReemplazo, Reemplazo, CursadaReemplazosCatalogo | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Catálogo de los 9 archivos de origen no confirmado… |
| `OperacionBuilder.DistribuirElementos.cs` | 227 | OperacionBuilder | Reparte los ELEMENTOS ENTEROS de Operacion (SC_Operacion) en las escenas de sector (SC_Operacion_<Sector>), siempre como… |
| `ShOp04_SangreEscurridaAssets.cs` | 226 | ShOp04_SangreEscurridaAssets | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): pared con radio 0,5 y 14 columnas, cámara más cerca |
| `VfxSesionDeCheck.cs` | 226 | VfxSesionDeCheck | VFXFinal · WP-18 · contrato v2-SP |
| `ShEl04_DistorsionCalorAssets.cs` | 224 | ShEl04_DistorsionCalorAssets | / <summary> / SH-EL-04 · assets: material de refracción, config, instalador, copia del GrenadeModel (incendiaria de radi… |
| `Lg10_VictoriaAssets.cs` | 224 | Lg10_VictoriaAssets | VFXFinal · WP-24 · contrato v2-SP |
| `ShEl01_OutlineAssets.cs` | 223 | ShEl01_OutlineAssets | VFXFinal · A8 · contrato v1 |
| `F2StableIds.cs` | 223 | F2StableIds | VFXFinal · G2b (Integrador) · PED-G2a-02 · contrato v2-SP Subgrafos F2 estables al regenerar. Shader Graph le da a cada … |
| `OperacionBuilder.Retoque.cs` | 222 | OperacionBuilder | Pulido de SC_Operacion (parte 3), pensado para correr sobre la escena YA construida (reconstruirla entera tarda varios m… |
| `PrimerFramePreview.cs` | 222 | PrimerFramePreview | Deja SC_Gameplay, SIN dar Play, como se ve el primer frame del juego real: camara detras del primer soldado, minimapa mi… |
| `DslVfxSample.cs` | 221 | DslVfxSample, FileReport | VFXFinal · WP-P3 · contrato v2-SP |
| `CallesR13.cs` | 220 | OperacionBuilder | Ronda 13 · T9: calles con sentido y un comienzo sin ruta. (SIN bidones de gasolina) y un muro de contencion caido. cordo… |
| `ShTr01_VegetacionVientoAssets.cs` | 219 | ShTr01_VegetacionVientoAssets | VFXFinal · A3 · contrato v1 |
| `SpGameCopies.cs` | 217 | SpGameCopies | VFXFinal · visibilidad en el juego · contrato v2-SP |
| `PerfExplosiones.cs` | 217 | PerfExplosiones | 2026-12-15 (bug #80 "se traba mucho"): banco de MEDICION de la sobrecarga de explosiones. Mismo escenario antes y despue… |
| `Ps04_SalpicaduraSangreGraphs.cs` | 216 | Ps04_SalpicaduraSangreGraphs | / <summary> / Grafos de PS-04 (seed: <c>VFXGraphs/PS-04_SalpicaduraSangre.vfx</c> y <c>Shaders/VFX_Sangre2.shadergraph</… |
| `AmbienteDesiertoR13.cs` | 215 | OperacionBuilder | Ronda 13 · T14: ambientacion de desierto con presupuesto de rendimiento (referencia: el nivel 1, que usa arboles de Terr… |
| `Pp03_VinetaDanoGraphs.cs` | 214 | Pp03_VinetaDanoGraphs | VFXFinal · A5 · contrato v1 |
| `SharedAssets.cs` | 212 | SharedAssets | VFXFinal · WP-16c · contrato v1 Punto de entrada del pipeline para las forjas compartidas: genera las mallas (Meshes/*.a… |
| `ShTr02_VidrioRotoGraphs.cs` | 212 | ShTr02_VidrioRotoGraphs | VFXFinal · A4 · contrato v1 |
| `SpRootWiring.cs` | 212 | SpRootWiring | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.AyudasC3.cs` | 208 | ChecksBugs065, C3Prefs | Lote C3 (2026-12-14): ayudas contextuales (AyudasContextuales): imagen animada + SOLO la tecla como texto. Bug999a (SC_O… |
| `Ex03_ImpactosBalaAssets.cs` | 207 | Ex03_ImpactosBalaAssets | VFXFinal · A6 · contrato v1 |
| `Ex04_TrazadorasAssets.cs` | 207 | Ex04_TrazadorasAssets | VFXFinal · A9 · contrato v1 |
| `ShOp01_DegradacionSpGraphs.cs` | 207 | ShOp01_DegradacionSpGraphs | VFXFinal · WP-25b · contrato v2-SP |
| `F2SubGraphs.Motion.cs` | 206 | F2SubGraphs | VFXFinal · WP-17 · contrato v2-SP Subgrafos de movimiento y barrido: SGS_BandaBarrido, SGS_LineasEscaneo, SGS_AbsorberHa… |
| `HeadlessTestRunner.BusquedasGlobales.cs` | 204 | HeadlessTestRunner | Red de seguridad del plan "eliminar los Find de runtime": el codigo de runtime solo puede BAJAR su cantidad de busquedas… |
| `BuildReport.cs` | 202 | BuildReport, StepEntry, BuilderEntry | VFXFinal · WP-19 · contrato v1 |
| `MenuSceneBuilder.cs` | 200 | MenuSceneBuilder | Arma la escena de menú principal: fondo, título, botón Jugar y botón Salir. Mismo patrón que HeadlessTestRunner: todo po… |
| `Pp01_ShockExplosionGraphs.cs` | 199 | Pp01_ShockExplosionGraphs | VFXFinal · A5 · contrato v1 |
| `ChecksBugs065.NivelOpus.cs` | 199 | ChecksBugs065 | Revision Opus 5.5 (2026-11-11): auditoria de la destructibilidad automatica (#402), de los desplazamientos de 1 cm (#405… |
| `ChecksBugs065.R13_T3.cs` | 199 | ChecksBugs065 | Ronda 13, T3 (decisiones D5): el dano propio / enemigo es un coeficiente global y la tarjeta DAÑO vive DENTRO de Configu… |
| `Ec04_MuerteSoldadoAssets.cs` | 197 | Ec04_MuerteSoldadoAssets | VFXFinal · A2 · contrato v1 |
| `LimpiezaDeNivel.cs` | 196 | LimpiezaDeNivel | Retoques de escena del 2026-11-13 hechos por codigo (la escena SC_Operacion es un artefacto del OperacionBuilder y no se… |
| `ChecksBugs104.Cuartel.cs` | 195 | ChecksBugs065 | Tanda #104-#132, P3: cuartel. #104 visibilidad de los enemigos en altura (torres, reflectores) y faro visible / con efec… |
| `VfxEvaluacion.cs` | 194 | VfxEvaluacion | VFXFinal · WP-18 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoAssets.cs` | 193 | Lg06_ObjetivoCumplidoAssets | VFXFinal · WP-22 · contrato v2-SP |
| `ChecksBugs065.Revision.cs` | 192 | ChecksBugs065 | Revision punto por punto (2026-11-03): comprobaciones que no tenian check propio. |
| `CursadaCupulaPropia.cs` | 191 | CursadaCupulaPropia | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Cúpula de niebla generada por código (RawMesh + Sh… |
| `VfxGraph.cs` | 191 | VfxGraph | VFXFinal · WP-P3 · contrato v2-SP |
| `ChecksBugs065.VfxRendimiento.cs` | 190 | ChecksBugs065 | VFXFinal · WP-29 · contrato v2-SP |
| `MapasDeCarga.cs` | 190 | MapasDeCarga | P11 (#130): imagenes del mapa para la pantalla de carga. Renderiza una vista cenital ortografica del nivel (generada loc… |
| `ChecksBugs065.Bugs298a302.cs` | 189 | ChecksBugs065 | Tanda de bugs #298-#302 (pedidos de juego del 2026-10-27). Cada check pide un Play sobre SC_Operacion: ChecksBugs065.Cor… |
| `SpSwapTableBuilder.cs` | 187 | SpSwapTableBuilder | VFXFinal · WP-25 · contrato v2-SP |
| `LoadingSceneBuilder.cs` | 185 | LoadingSceneBuilder | Arma la escena intermedia de carga: nada mas que fondo oscuro, un texto "CARGANDO" y una barra de progreso. Mismo patron… |
| `ShOp01_DegradacionGraphs.cs` | 184 | ShOp01_DegradacionGraphs | VFXFinal · A1 · contrato v1 |
| `ChecksBugs065.R13_T1.cs` | 184 | ChecksBugs065 | Ronda 13, T1 (decisiones D2 y D3): el cuchillo es LETAL y sangra. Bug970a  letalidad: soldado de espaldas 1 golpe (aun c… |
| `ChecksBugs065.R17b.cs` | 184 | ChecksBugs065, MedidaContraste | Ronda 17b: metrica de contraste enemigo/fondo (el punto 1 de la R17 quedo PARCIAL porque no habia numero). Se renderiza … |
| `HeadlessTestRunner.FaseC2.cs` | 184 | HeadlessTestRunner | FASE C2 (2026-12-14): TODAS las entidades respetan los coeficientes de dificultad (Facil / Medio / Dificil), sin excepci… |
| `Lg09_MedallaLogroAssets.cs` | 183 | Lg09_MedallaLogroAssets | VFXFinal · WP-23 · contrato v2-SP |
| `Lg05_MultibajaGraphs.cs` | 183 | Lg05_MultibajaGraphs | VFXFinal · WP-21 · contrato v2-SP |
| `ChecksBugs065.Wp11.cs` | 183 | ChecksBugs065 | WP11: integracion. Checks que faltaban: #063 (oleadas de la ciudad escalonadas y dispersas) y #064 (los aliados suben al… |
| `SgInspector.cs` | 182 | SgInspector | VFXFinal · WP-16 · contrato v1 |
| `EdicionR14.cs` | 181 | EdicionR14 | Ronda 14 (reportes del 17/11): ediciones de escena que no se pueden hacer a mano. Todo trabaja sobre las 4 escenas abier… |
| `Ex01_HumoBengalaGraphs.cs` | 180 | Ex01_HumoBengalaGraphs | VFXFinal · A6 · contrato v1 |
| `ChecksBugs104.Rapel.cs` | 180 | ChecksBugs065 | Tanda #104-#132, P9: cinematica de apertura con rapel desde el helicoptero (#123). El arnes de checks entra a un Play fr… |
| `Lg07_RecogerItemGraphs.cs` | 179 | Lg07_RecogerItemGraphs | VFXFinal · WP-23 · contrato v2-SP |
| `BuilderDiscovery.cs` | 179 | BuilderDiscovery, Found | VFXFinal · WP-19 · contrato v1 |
| `MapaDestruible.cs` | 179 | MapaDestruible | G2 (2026-12-15): exporta, por escena, cada collider solido con su huella, categoria y estado REAL (la misma logica que e… |
| `SpVariantContract.cs` | 178 | SpVariantContract, Variant | VFXFinal · WP-25b · contrato v2-SP |
| `Ps02_EscombrosAssets.cs` | 177 | Ps02_EscombrosAssets | VFXFinal · A4 · contrato v1 |
| `OperacionBuilder.Mando.cs` | 176 | OperacionBuilder | WP10 (#101): "DIRIGIR LA DEFENSA DESDE LA RADIO". Lo que el objetivo 5 necesita en el nivel (en el grupo 6_Ciudad/Mando,… |
| `AntesProbe.cs` | 175 | AntesProbe, Paso | Ronda 11: instrumento SOLO de medicion (no toca ninguna regla del juego). Sirve para dejar registrado el "antes" de cada… |
| `ShTr03_LlamasAssets.cs` | 174 | ShTr03_LlamasAssets | / <summary> / SH-TR-03 · assets: material de llamas, config, instalador, copia del GrenadeModel (incendiaria de radio 1,… |
| `MeshForge.cs` | 174 | MeshNames, MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas propias: catálogo de nombres y despacho. Cada malla es una función pura … |
| `OperacionBuilder.HeroAssets.cs` | 171 | OperacionBuilder | Pedido "mejorar hero assets: bomba, portones, generador". El portón vive en OperacionBuilder.PortonBlindado.cs. Aca: Cue… |
| `CatalogBuilder.cs` | 169 | CatalogBuilder, Result | VFXFinal · WP-19 · contrato v1 · versión 2 del catálogo con semillas de esquema 2: WP-10 · contrato v2-SP |
| `LimpiadorDeMallasKit.cs` | 169 | LimpiadorDeMallasKit, Quad | Bug #298 ("parpadean esas caras, es porque se solapan las geometrias"): las piezas modulares de muro (SM_Mod_*) estan ar… |
| `OperacionBuilder.Caminos2.cs` | 168 | OperacionBuilder | Rediseno de caminos, segunda tanda (2026-11-03, pasadas 51-100): a diferencia de la primera (rutas que solo usa el jugad… |
| `ShTr02_VidrioRotoAssets.cs` | 167 | ShTr02_VidrioRotoAssets | VFXFinal · A4 · contrato v1 |
| `ShTr04_CharcoSangreGraphs.cs` | 167 | ShTr04_CharcoSangreGraphs | VFXFinal · A2 · contrato v1 |
| `Ps01_ExplosionBombardeoAssets.cs` | 165 | Ps01_ExplosionBombardeoAssets | VFXFinal · A6 · contrato v1 |
| `SharedParticleGraphs.cs` | 165 | SharedParticleGraphs | VFXFinal · WP-16 · contrato v1 |
| `Ec01_BombardeoAereoGraphs.cs` | 164 | Ec01_BombardeoAereoGraphs | VFXFinal · A8 · contrato v1 |
| `ShOp03_CarbonizacionSpGraphs.cs` | 163 | ShOp03_CarbonizacionSpGraphs | VFXFinal · WP-25b · contrato v2-SP |
| `ChecksBugs065.R17c.cs` | 163 | ChecksBugs065 | Ronda 17c: los efectos que quedaron pendientes (polvo y arma caida al morir un enemigo; murmullo y niebla de las fuentes… |
| `OperacionBuilder.PrestigioCalles.cs` | 163 | OperacionBuilder | Farola ornamental: poste, brazo, farol de cristal y luz (opcionalmente con maceta colgante y estandarte). |
| `SondaDeRendimiento.cs` | 163 | SondaDeRendimiento | Sonda de rendimiento por CLI (en Play): eval "return SP.EditorTools.SondaDeRendimiento.Iniciar();"   -> prende el Profil… |
| `Lg04_RachaBajasGraphs.cs` | 162 | Lg04_RachaBajasGraphs | VFXFinal · WP-22 · contrato v2-SP |
| `SpSwapMaterialFactory.cs` | 162 | SpSwapMaterialFactory | VFXFinal · WP-25 · contrato v2-SP |
| `DslCapture.cs` | 161 | DslCapture, Result | VFXFinal · WP-P3 · contrato v2-SP |
| `OperacionBuilder.SalaCubierta.cs` | 159 | OperacionBuilder | Bugs #289/#290 ("falta el techo, debe estar cubierto, baja el brillo a las barras de los muros" / "dale mas altura"): la… |
| `Lg03_BajaConfirmadaAssets.cs` | 157 | Lg03_BajaConfirmadaAssets | VFXFinal · WP-21 · contrato v2-SP |
| `SharedBatch.cs` | 157 | SharedBatch, Report, DebugLog | VFXFinal · WP-16 · contrato v1 |
| `CorreccionSolapesR13.cs` | 157 | CorreccionSolapesR13, Plan | / <summary> / Ronda 13 · T11, correccion. MODO PRUEBA por defecto (aplicar = false): solo informa que haria. Con aplicar… |
| `ExitCodes.cs` | 156 | ExitCodes, CommandLineArgs, EffectCodeList | VFXFinal · WP-19 · contrato v1 |
| `WavWriter.cs` | 154 | WavInfo, WavWriter | VFXFinal · WP-16c · contrato v1 Escritor de archivos WAV propio (PCM de 16 bits, mono o estéreo) y lector de cabecera pa… |
| `ModelInstallerAssets.cs` | 154 | ModelInstallerAssets | VFXFinal · WP-19 · contrato v1 |
| `Pp01_ShockExplosionAssets.cs` | 153 | Pp01_ShockExplosionAssets | VFXFinal · A5 · contrato v1 |
| `ChecksBugs065.R13_T10.cs` | 153 | ChecksBugs065 | Ronda 13, T10: los bloqueos de progresion (compuertas de la mansion, retroceso en la huida, lejania) ya no frenan al jug… |
| `ShOp03_CarbonizacionGraphs.cs` | 152 | ShOp03_CarbonizacionGraphs | VFXFinal · A1 · contrato v1 |
| `Lg07_RecogerItemAssets.cs` | 150 | Lg07_RecogerItemAssets | VFXFinal · WP-23 · contrato v2-SP |
| `VfxDescriber.cs` | 150 | VfxDescriber | VFXFinal · WP-P3 · contrato v2-SP |
| `OperacionBuilder.ArteNiveles.cs` | 150 | OperacionBuilder | Arte y entorno para el Nivel 1 (SC_Gameplay) y el Tutorial (SC_Tutorial), igual que el "9_ArteExtra" del Nivel 2: arbole… |
| `OperacionBuilder.Fusion.cs` | 147 | OperacionBuilder, ClaveFusion | Pulido de rendimiento de SC_Operacion (parte 2): la ciudad usa ~6.000 piezas del kit SOLO VISUALES (losetas de piso, asf… |
| `OperacionBuilder.Prestigio.cs` | 147 | OperacionBuilder | "Prestigio": cien pasadas de ambiente, decoracion y juego de luces de la ciudad (todo visual, sin colliders; el NavMesh … |
| `Ex05_CrateresGraphs.cs` | 146 | Ex05_CrateresGraphs | VFXFinal · A7 · contrato v1 |
| `F2GraphOps.cs` | 146 | F2Value, F2GraphOps | VFXFinal · WP-17 · contrato v2-SP Atajos para armar subgrafos con el DSL público (SgGraph / SgNode / SgPort). Cada opera… |
| `MedidorDeFases.cs` | 146 | MedidorDeFases | WP11: medidor de rendimiento por fase que separa lo que cuesta el JUEGO de lo que cuesta el editor. Se usa por CLI en Pl… |
| `ShEl03_DisolucionAssets.cs` | 145 | ShEl03_DisolucionAssets | VFXFinal · A2 · contrato v1 |
| `ShTr04_CharcoSangreAssets.cs` | 145 | ShTr04_CharcoSangreAssets | / <summary> / Assets de SH-TR-04: material plantilla del charco (<c>Materials/SH-TR-04_Charco.mat</c>; cada decal del po… |
| `SgLayout.cs` | 145 | SgLayout | VFXFinal · WP-16 · contrato v1 |
| `VfxRendimientoArchivos.cs` | 143 | VfxRendimientoArchivos | VFXFinal · WP-29 · contrato v2-SP |
| `ShEl04_DistorsionCalorGraphs.cs` | 142 | ShEl04_DistorsionCalorGraphs | VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): radio de la máscara como propiedad (Radio Mascara) |
| `GraphBuildContext.cs` | 141 | GraphBuildContext | VFXFinal · WP-19 · contrato v1 |
| `HeadlessBuilder.cs` | 141 | HeadlessBuilder | Resuelve el path de salida: variable de entorno (para CI) > EditorPrefs (configurable por herramienta) > default relativ… |
| `Pp02_AtmosferaGuerraAssets.cs` | 140 | Pp02_AtmosferaGuerraAssets | VFXFinal · A5 · contrato v1 |
| `VfxInformeJson.cs` | 140 | VfxInformeJson | VFXFinal · WP-18 · contrato v2-SP |
| `MonedaMunicionBuilder.cs` | 140 | MonedaMunicionBuilder | Ronda 12: la municion que sueltan los enemigos era un cubo amarillo. Ahora es una MONEDA 3D con una bala en relieve, com… |
| `BatchEntry.cs` | 139 | BatchEntry | VFXFinal · WP-19 · contrato v1 |
| `OperacionBuilder.EntornoPorEscenas.cs` | 139 | OperacionBuilder, StringBuilderLite | El entorno de SC_Operacion repartido en tres escenas aditivas: SC_Operacion_Cuarteles, _Ruta y _Ciudad. Cada una tiene c… |
| `RutasDelNivel.cs` | 138 | TipoDeRuta, RutaDelNivel, RutasDelNivel | Los CAMINOS del nivel de SC_Gameplay como datos (poligonales en XZ): una sola fuente de verdad para El nivel es un corre… |
| `ShEl02_BrasasAssets.cs` | 137 | ShEl02_BrasasAssets, Piece | VFXFinal · A1 · contrato v1 |
| `ShEl02_BrasasGraphs.cs` | 135 | ShEl02_BrasasGraphs | VFXFinal · A1 · contrato v1 |
| `FichaPlacementTable.cs` | 135 | FichaPlacementRow, FichaPlacementFile, FichaPlacementTable | VFXFinal · INT-5 · ola 5 |
| `Ex04_TrazadorasGraphs.cs` | 134 | Ex04_TrazadorasGraphs | VFXFinal · A9 · contrato v1 |
| `Ex01_HumoBengalaAssets.cs` | 132 | Ex01_HumoBengalaAssets | VFXFinal · A6 · contrato v1 |
| `HeadlessTestRunner.Fase18.cs` | 132 | HeadlessTestRunner | FASE 18 (ronda 9): reservas de municion, mando, accesibilidad, fuego amigo en DIFICIL, IA con granadas y supresion, esta… |
| `BosqueDeInicioR18.cs` | 131 | BosqueDeInicioR18 | Ronda 18: (1) el punto de arranque queda limpio de arboles y arbustos; (2) el muro sur desaparece y detras del arranque … |
| `WeaponPrefabBuilder.cs` | 131 | WeaponPrefabBuilder | Arma los prefabs de arma REAL (rifle/pistola/pesada/metralleta) a partir de los FBX multi-parte de Assets/ARTS/SP_Arte/_… |
| `Ps04_SalpicaduraSangreAssets.cs` | 130 | Ps04_SalpicaduraSangreAssets | VFXFinal · A6 · contrato v1 |
| `DestruccionTotalGameplay.cs` | 129 | DestruccionTotalGameplay | Bug #037/#038 (2026-12-14): SC_Gameplay "muy muy destruible": muros, casas, torres, contenedores, arboles, farolas y ado… |
| `VfxResultado.cs` | 128 | VfxResultado | VFXFinal · WP-18 · contrato v2-SP |
| `MemoriaDelEditor.cs` | 128 | MemoriaDelEditor | La RAM del editor crecia con cada Play (hasta ~14 GB). Causas medidas fuera de Play (editor parado, SC_Operacion abierta… |
| `Pp03_VinetaDanoAssets.cs` | 127 | Pp03_VinetaDanoAssets | VFXFinal · A5 · contrato v1 |
| `PlaymodeCleanup.cs` | 127 | PlaymodeCleanup | BUG REAL: decals (agujeros de bala, crateres) y escombros creados en Play mode quedaban manchando la escena despues de f… |
| `FondoDelMundoBuilder.cs` | 126 | FondoDelMundoBuilder | Pedido explicito: "expandi el mapa, no debo poder ver el vacio, llena el nivel y poblalo de arboles en el fondo muy lejo… |
| `OperacionBuilder.MansionLujo2.cs` | 126 | OperacionBuilder | Pasadas de lujo 11 a 17: salon de baile, celdas, azotea y fachada (todo visual, sin colliders). |
| `OperacionBuilder.PortonBlindado.cs` | 126 | OperacionBuilder | Bug #309: arte del portón blindado (dos hojas de acero con costillas, cruz, banda de peligro, remaches, cerradura y dint… |
| `PerfSpikes.cs` | 126 | PerfSpikes, Marcador | Cazador de picos ("hipo cada X segundos al caminar"). En Play, cada frame de juego mide el tiempo real y, si pasa del um… |
| `AuditoriaDeMansion.cs` | 125 | AuditoriaDeMansion, Fila | D2 (2026-12-15): regla de la mansion pedida por el usuario. Indestructible = muro perimetral (Casco) + escaleras + losas… |
| `MeshForge.Mannequin.cs` | 124 | MannequinLayout, MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: maniquí del soldado (11 piezas con 8 mallas) de unos 1,8 m de pie. El s… |
| `AuditoriaDeColliders.cs` | 124 | AuditoriaDeColliders | R13 T10: cuenta solo los renderers ENCENDIDOS (antes contaba tambien los apagados y no detectaba portones, sacos ni comp… |
| `AuditoriaDeDestruccion.cs` | 124 | AuditoriaDeDestruccion, Fila | C2 (2026-12-14): auditoria de destruccion de TODAS las escenas jugables. "Todo destruible salvo los limites del mundo". … |
| `VfxLayout.cs` | 123 | VfxLayout | VFXFinal · WP-P3 · contrato v2-SP |
| `Lg01_MarcadorImpactoGraphs.cs` | 122 | Lg01_MarcadorImpactoGraphs | VFXFinal · WP-20 · contrato v2-SP |
| `VfxRendimientoConsolidar.cs` | 122 | VfxRendimientoConsolidar | VFXFinal · WP-29 · contrato v2-SP |
| `UsoEnJuego.cs` | 121 | UsoEnJuego | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R13_T5.cs` | 120 | ChecksBugs065 | Ronda 13, T5 (decision D7): al mantener [E] sobre un caido queda UN solo elemento de feedback visual (el engranaje radia… |
| `Lg04_RachaBajasAssets.cs` | 119 | Lg04_RachaBajasAssets | VFXFinal · WP-22 · contrato v2-SP |
| `ChecksBugs065.Nov13.cs` | 119 | ChecksBugs065 | Revision del 2026-11-13 de la lista de pendientes de la tanda del 07/11: lo que no tenia medicion propia (snap al dispar… |
| `ChecksBugs065.R13_T9.cs` | 119 | ChecksBugs065 | Ronda 13, T9: calles con sentido. Sin calle de aproximacion, la T existe, los bordes cortos de cada calle nueva tocan ot… |
| `ChecksBugs104.Arte.cs` | 119 | ChecksBugs065 | Tanda #104-#132, P2: arte. #109 pesos de piel de los soldados (astillas mano->cadera con la animacion de accion). |
| `OperacionPrueba.cs` | 119 | OperacionPrueba | Prueba por CLI de la Operacion Cuartel: "arranca desde el objetivo X". Desde la terminal (editor abierto, SC_Operacion e… |
| `TextureForge.cs` | 118 | TextureForge | VFXFinal · WP-16c · contrato v1 Utilidades de textura procedural (sin UnityEngine). El plan no prevé ninguna textura: lo… |
| `Lg05_MultibajaAssets.cs` | 118 | Lg05_MultibajaAssets | VFXFinal · WP-21 · contrato v2-SP |
| `CinematicaIntroBuilder.cs` | 118 | CinematicaIntroBuilder | Arma el camino de camara de la cinematica de apertura en SC_Gameplay: un GameObject raiz "CinematicaDeIntro" (mismo nive… |
| `PulidoNivel2Nov11.cs` | 118 | PulidoNivel2Nov11, Clave | Pulido del nivel 2 (SC_Operacion + 3 sectores aditivos), 2026-11-11. Corre con las 4 escenas abiertas. Todo es IDEMPOTEN… |
| `ValidacionR15.cs` | 117 | ValidacionR15, Par | Ronda 15: validaciones de nivel que se corren desde el Editor sobre las escenas abiertas (EscenasR13.Asegurar) sin entra… |
| `ShOp01_DegradacionAssets.cs` | 116 | ShOp01_DegradacionAssets | VFXFinal · A1 · contrato v1 |
| `VfxCriteriosDeNivelPuente.cs` | 116 | VfxCriteriosDeNivelPuente | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs104.Carga.cs` | 116 | ChecksBugs065 | P11 (#130, #131): pantalla de carga con mapa y texto de la intro. Bug130  (SC_MainMenu) SceneLoader.Cargar("SC_Gameplay"… |
| `LimpiezaDePlazaD2.cs` | 116 | LimpiezaDePlazaD2 | D2 (2026-12-15): "limpia un poco mas la plaza, que no haya tantos obstaculos genericos". Retoque EN SITIO e idempotente … |
| `F2SubGraphs.cs` | 115 | F2SubGraphs | VFXFinal · WP-17 · contrato v2-SP Los siete subgrafos compartidos de los efectos de logro (plan2 anexo D, sección 2), en… |
| `Lg01_MarcadorImpactoAssets.cs` | 113 | Lg01_MarcadorImpactoAssets | VFXFinal · WP-20 · contrato v2-SP |
| `SpGameSurface.cs` | 113 | SpGameSurface, Properties, Sample | VFXFinal · WP-25b · contrato v2-SP |
| `OperacionBuilder.PrestigioPlaza.cs` | 113 | OperacionBuilder | Pasadas 41-60: la plaza civica (centro 322, 228; fuente al sur en 322, 215.5). |
| `AzoteaPrueba.cs` | 112 | AzoteaPrueba | D2 (2026-12-15): prueba en Play de que nadie cae al vacio desde la azotea de la mansion. Con el editor en Play (SC_Opera… |
| `F2Forja.cs` | 111 | F2Forja, Report, DebugLog | VFXFinal · WP-17 · contrato v2-SP Punto de entrada de la forja F2: mallas + subgrafos compartidos de los efectos de logr… |
| `ChecksBugs065.R13_T4.cs` | 111 | ChecksBugs065 | Ronda 13, T4: mira del canon fija por defecto en el asiento de artillero de la Operacion (clic derecho alterna) y anillo… |
| `DetectorDeSolapes.cs` | 109 | DetectorDeSolapes, Solape, Cara | Bug #298 ("parpadean esas caras, es porque se solapan las geometrias"): z-fighting = dos caras con la misma normal, en e… |
| `MissionFlowTestRunner.cs` | 109 | MissionFlowTestRunner, MissionFlowTestBehaviour | Pedido explicito: "testea el completar la mision inicial" + "testea el nivel entero hasta terminarlo y quiero que diseñe… |
| `ShOp03_CarbonizacionAssets.cs` | 108 | ShOp03_CarbonizacionAssets | VFXFinal · A1 · contrato v1 |
| `VfxCriteriosDeNivel.cs` | 108 | VfxCriteriosDeNivel | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R13_T8.cs` | 108 | ChecksBugs065 | Ronda 13, T8: enemigos atrapados en los cubiculos de reserva tras la 2.a puerta. Sin sin Barrera_Reserva_SoloEnemigos hu… |
| `SegmentarMuros.cs` | 108 | SegmentarMuros | Bug #047 (2026-12-14): "los muros no deben romperse todos, toda la hilada entera, sino por tramos". Cada muro largo del … |
| `PerfFrames.cs` | 107 | PerfFrames | Captura el profiler del Editor sin abrir la ventana y vuelca, para los frames mas lentos, el camino mas caro del arbol d… |
| `PulidoNivel2R13.cs` | 106 | PulidoNivel2R13 | / <summary> / Ronda 13 · T17, pulido general del nivel 2. A diferencia de PulidoNivel2Nov11 (mismo patron de lista de no… |
| `ShOp02_TerrenoBosqueAssets.cs` | 105 | ShOp02_TerrenoBosqueAssets | VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): cámara sobre los charcos, mezcla de la vista 0,5 s, reflejo del cielo |
| `VfxInspector.cs` | 105 | VfxInspector | VFXFinal · WP-P3 · contrato v2-SP |
| `SpNivelesAssets.cs` | 104 | SpNivelesAssets | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R17d.cs` | 104 | ChecksBugs065 | Ronda 17d: requisito de entrega "menu de opciones modificable en partida: resolucion, calidad grafica, iluminacion y sen… |
| `ChecksBugs104.Comun.cs` | 104 | ChecksBugs065 | Tanda #104-#132, P0: helpers comunes de los checks. Las capturas de validacion usan el prefijo v3_ + numero de bug (Asse… |
| `MinimapIconBakePipeline.cs` | 104 | MinimapIconBakePipeline | Hornea en la escena el icono de minimapa de cada soldado/vehiculo YA colocado a mano (por el level builder), para que el… |
| `OperacionBuilder.Centro.cs` | 104 | OperacionBuilder | Zona 3: centro de datos, computadora, oleadas y torretas de la salida norte (OperacionDirector.Centro). |
| `OperacionBuilder.TerminalDeMando.cs` | 104 | OperacionBuilder | Bug #315 ("mejora la geometria de aqui"): la terminal del Centro de Datos tenia un monitor rojo de 3,2 x 1,5 m y tres pa… |
| `OperacionBuilder.LoteA1214.cs` | 103 | OperacionBuilder | Bugs 21, 22, 27(no, es runtime), 29 y 30 del reporte del 14/12 sobre las escenas de Operacion ya construidas (se corre c… |
| `ChecksBugs065.R13_T2.cs` | 102 | ChecksBugs065 | Ronda 13, T2 (decision D4): el lanzacohetes mata al helicoptero jefe de la azotea con 4 / 4 / 5 cohetes (Facil / Medio /… |
| `OperacionBuilder.SalidaNorte.cs` | 102 | OperacionBuilder | Portón de la SALIDA NORTE del Centro de Datos (el primero del nivel): entre los pilares de franjas amarillas y negras el… |
| `AudioAnalisisReport.cs` | 101 | AudioAnalisisReport, Fila | Item 65 (Ronda 11): "los sonidos se verificaron por metricas y no de oido". Un agente no oye, pero puede medir mas que "… |
| `ChecksBugs065.R13_T6.cs` | 101 | ChecksBugs065 | Ronda 13, T6: liberar milicianos con una cinematica de 2 s (reja que baja, camara corta) y el aviso DESPUES. |
| `F2SegmentTable.cs` | 100 | F2SegmentTable, Bar | VFXFinal · WP-17 · contrato v2-SP Datos puros del dígito de siete segmentos (sin Unity): qué barras se prenden para cada… |
| `TexturasDeTerreno.cs` | 99 | TexturasDeTerreno | Capas extra del terreno del nivel, generadas por codigo (mismo estilo de manchas suaves de 128 px que las de pasto y tie… |
| `NavMeshSetupPipeline.cs` | 98 | NavMeshSetupPipeline | Dejar activa la escena principal |
| `SoundBankBuilder.cs` | 97 | SoundBankBuilder | VFXFinal · WP-15 · contrato v2-SP |
| `Lg02_DestelloCabezaAssets.cs` | 96 | Lg02_DestelloCabezaAssets | VFXFinal · WP-20 · contrato v2-SP |
| `SpNivelesReport.cs` | 96 | SpNivelesReport | VFXFinal · WP-25 · contrato v2-SP |
| `PesadoAnimacion.cs` | 95 | PesadoAnimacion | Animacion del enemigo PESADO (pedido 2026-11-07: "su animacion de mixamo tambien sea de alguien pesado con esa metrallet… |
| `OperacionBuilder.EmpaquetarSueltos.cs` | 94 | OperacionBuilder | Lo que el reparto dejo sin prefab (contenedores con NavMesh o luces propias, o de menos de 60 m): cada uno pasa a ser un… |
| `MeshForge.Unity.cs` | 93 | MeshForge | VFXFinal · WP-16c · contrato v1 Última capa de la forja de mallas: convierte el RawMesh puro en UnityEngine.Mesh (único … |
| `SgNaming.cs` | 93 | SgNaming | VFXFinal · WP-16 · contrato v1 |
| `ChecksBugs065.R13_T7.cs` | 93 | ChecksBugs065, MedidaDeManada | Ronda 13, T7: perros en manada sin solaparse. 12 perros contra un jugador quieto e invulnerable: distancia minima entre … |
| `OperacionBuilder.PortonCuartel.cs` | 93 | OperacionBuilder | Portón norte del cuartel (el primero del nivel, el de la bomba "CARGA PORTON NORTE"): era una barrera lisa roja y blanca… |
| `SgNode.cs` | 92 | SgNode | VFXFinal · WP-16 · contrato v1 |
| `ChecksBugs065.R18b.cs` | 92 | ChecksBugs065 | Ronda 18, BUG #017 ("estan enterrados"): la guarnicion del Centro de datos (y sus refuerzos) nacian con el pivote a piso… |
| `VolumeProfileBuilder.cs` | 88 | VolumeProfileBuilder | VFXFinal · WP-17 · contrato v1 |
| `VfxListaDeChecks.cs` | 88 | VfxListaDeChecks | VFXFinal · WP-18 · contrato v2-SP |
| `F2Assets.cs` | 85 | F2Assets | VFXFinal · WP-17 · contrato v2-SP Escribe en Meshes/ las siete mallas F2. Idempotente: una malla que ya existe se rellen… |
| `OperacionBuilder.PrestigioMansion.cs` | 85 | OperacionBuilder | Pasadas 81-100: fachada y entorno de la mansion (norte = +z; la fachada principal mira al sur, z = Z0). |
| `Sg.cs` | 84 | Sg | VFXFinal · WP-16 · contrato v1 |
| `SgTarget.cs` | 83 | SgTarget | VFXFinal · WP-16 · contrato v1 |
| `HeadlessTestRunner.FaseG1.cs` | 83 | HeadlessTestRunner | G1 (2026-12-15, bugs #64-#78): regla CORREGIDA de destruccion de la Operacion. Check permanente: |
| `ChecksBugs065.R13_T16.cs` | 82 | ChecksBugs065 | Ronda 13, T16: assets menos primitivos. Cada prop tocado tiene >= 5 piezas visuales o >= 200 triangulos, el collider rai… |
| `OperacionBuilder.Correcciones.cs` | 82 | OperacionBuilder | Correcciones de los bugs #236 / #239 / #252 sobre SC_Operacion ya construida (se corre despues de RetocarEscenaAbierta):… |
| `DslResave.cs` | 81 | DslResave | VFXFinal · WP-P3 · contrato v2-SP |
| `UrpAssetPatcherEntry.cs` | 81 | UrpAssetPatcherEntry | VFXFinal · WP-P4 · contrato v2-SP |
| `VfxPreparadorDeModo.cs` | 81 | VfxPreparadorDeModo | VFXFinal · WP-18 · contrato v2-SP |
| `AudicionDeSonidos.cs` | 79 | AudicionDeSonidos | Item 65 (Ronda 12): el analisis de audio mide, pero el timbre y "si queda bien" solo lo juzga un oido. Esta herramienta … |
| `SgSurface.cs` | 78 | SgSurface | VFXFinal · WP-P3 · contrato v2-SP |
| `DslDescribe.cs` | 77 | DslDescribe | VFXFinal · WP-P3 · contrato v2-SP |
| `VfxValue.cs` | 77 | VfxType, VfxSpace, VfxBlend | VFXFinal · WP-16 · contrato v1 |
| `VfxExpectativas.cs` | 77 | VfxExpectativas | VFXFinal · WP-18 · contrato v2-SP |
| `HeadlessTestRunner.Fase25.cs` | 77 | HeadlessTestRunner | FASE 25 (Ronda 19, Docs/PLAN_R19_v2.md, tarea G4): logica pura de la R19, sin Play. H25.1 ProgresoDeNiveles (carril A)  … |
| `AudioImportFix.cs` | 76 | AudioImportFix | WP2 (#065/#095): un clip ESTEREO en una AudioSource 3D no se posiciona bien (los dos canales quedan abiertos a izquierda… |
| `ChecksBugs065.R17e.cs` | 76 | ChecksBugs065 | Ronda 17e: cierre de los huecos de feedback. Lo que se puede medir sin teclado: la orden de mover devuelve false (y no s… |
| `CliBuilder.cs` | 76 | CliBuilder | Build de Windows x64 invocable por linea de comandos (-batchmode -executeMethod SP.EditorTools.CliBuilder.BuildWindows64… |
| `VfxCriterios.cs` | 75 | VfxCriterios | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R13_T12.cs` | 73 | ChecksBugs065 | Ronda 13, T12: sin camion, tambores ni generador junto al inicio; la 1.a puerta se abre solo con la carga del porton nor… |
| `ShowcaseRendererIndex.cs` | 71 | ShowcaseRendererIndex | VFXFinal · WP-P5 · contrato v2-SP |
| `SpLevelDataAssets.cs` | 71 | SpLevelDataAssets | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R13_T14.cs` | 69 | ChecksBugs065 | Ronda 13, T14: ambientacion de desierto. Arboles de terreno entre 600 y 1500 (escena Ruta, Ola 2), arbustos rodantes ent… |
| `ChecksBugs065.VisualDemolicion.cs` | 68 | ChecksBugs065 | Verificacion visual de lo que quedaba sin mirar: (a) [quitado en R13 T12 con el generador], (b) la trazadora de primera … |
| `SgEnums.cs` | 66 | SgBlend, SgFullscreenBlend, SgZTest | VFXFinal · WP-16 · contrato v1 |
| `VfxModoDeCheck.cs` | 66 | VfxModoDeCheck | VFXFinal · WP-18 · contrato v2-SP |
| `SubirBacklogBugs.cs` | 66 | SubirBacklogBugs | Sube al Sheet los reportes que quedaron solo en Registros/ (los marcados desde el Editor antes de 2026-11-20). Uso: Subi… |
| `SgCompat.cs` | 64 | SgCompat | VFXFinal · WP-P3 · contrato v2-SP |
| `CinematicaSonda.cs` | 64 | CinematicaSonda | Sonda de la cinematica inicial (bug #136, "esta solapado"): con el juego en Play, mira cada frame si la camara de la cin… |
| `SoldierPrefabPipeline.cs` | 64 | SoldierPrefabPipeline | Pedido explicito: "Crea un prefab para cada soldado y limpia un poco". Los 3 aliados jugables (Soldado_1_Vega/2_Kes/3_Do… |
| `DslNodeCatalog.cs` | 63 | DslNodeCatalog, NodeInfo, Catalog | VFXFinal · WP-16 · contrato v1 |
| `BuildAndPack.cs` | 62 | BuildAndPack | — |
| `ChecksBugs065.Nov13c.cs` | 62 | ChecksBugs065 | Tanda del 2026-11-13 (tanque, barricadas de la ruta, perros, fuente, azotea). |
| `IAssetBuildContext.cs` | 61 | IAssetBuildContext | VFXFinal · WP-19 · contrato v1 |
| `SgReport.cs` | 59 | SgReport | VFXFinal · WP-16 · contrato v1 |
| `OperacionBuilder.Rendimiento.cs` | 59 | OperacionBuilder | Pulido de rendimiento de SC_Operacion: la ciudad tiene ~13.000 renderers y casi ninguno era estatico (9.361 draw calls e… |
| `VfxAutopruebaEditor.cs` | 58 | VfxAutopruebaEditor | VFXFinal · WP-18 · contrato v2-SP |
| `SpNivelesBuilder.cs` | 58 | SpNivelesBuilder | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R13_T13.cs` | 58 | ChecksBugs065 | Ronda 13, T13: el "cuadro gris" del objetivo 4. Dos hipotesis: la losa Plaza_Cemento (cubo liso de 30 x 30 bajo el tanqu… |
| `OperacionBuilder.PlazaUnica.cs` | 57 | OperacionBuilder | Bug #295 (retoque EN SITIO e idempotente de SC_Operacion, nunca reconstruye): los dos sectores de la defensa (A calle no… |
| `TutorialAutoPlayerMenu.cs` | 57 | TutorialAutoPlayerMenu | Menu de Editor para el pedido "quiero un script con timers para el tutorial que de manera mecanica haga todo el tutorial… |
| `ChecksBugs065.R13_T15.cs` | 56 | ChecksBugs065 | Ronda 13, T15: la plaza con solado real. 0 'Adoquin' ni 'Patio_Losa' activos, a lo sumo 12 renderers de piso en la caja … |
| `ArtsUsoReport.cs` | 55 | ArtsUsoReport | Item 89: dice cuanto de Assets/ARTS usa de verdad el juego. Raices = todo lo que vive fuera de ARTS (escenas, prefabs, m… |
| `RespaldoDeEscenas.cs` | 55 | RespaldoDeEscenas | Item 93: SC_TestLevel, SC_Menu y SC_Tutorial se regeneran por codigo (la suite y los builders las reescriben), asi que u… |
| `Vfx.cs` | 52 | Vfx | VFXFinal · WP-P3 · contrato v2-SP |
| `Lg0102_Mannequin.cs` | 52 | Lg0102_Mannequin | VFXFinal · WP-20 · contrato v2-SP |
| `OperacionBuilder.CierreCiudad.cs` | 52 | OperacionBuilder | #116: "en el mapa hay sectores no terminados". Vista cenital de los 4 bordes de la ciudad (Assets/Validacion/v3_116_*): … |
| `HeadlessTestRunner.Camaras.cs` | 51 | HeadlessTestRunner | #53/#54 (2026-12-15): check permanente de camaras. Una camara de capturas ("__shotcam", depth 0 como la MainCamera) qued… |
| `HeadlessTestRunner.Fase22.cs` | 51 | HeadlessTestRunner | FASE 22: eliminacion de los Find de runtime. Los servicios unicos exponen "Activo", el tutorial lee un catalogo serializ… |
| `CursadaReemplazosMenu.cs` | 50 | CursadaReemplazosMenu | VFXFinal · WP-28b · menú y entrada por línea de comandos de la herramienta de reemplazos de cursada. Único archivo del p… |
| `ChecksBugs065.Bug317.cs` | 50 | ChecksBugs065 | Bug #317 ("ese no me dispara, quiero que me dispare a mi o a mis aliados"): en la captura la escuadra esta a ~70 m del f… |
| `HeadlessTestRunner.FaseH1.cs` | 49 | HeadlessTestRunner | H1 (2026-12-15, bugs #79 y #80): "se traba mucho" con muchas explosiones + enemigos trabados. Checks permanentes de las … |
| `LogroCatalogSource.cs` | 48 | LogroCatalogSource | VFXFinal · WP-27 · contrato v2-SP |
| `CapturasDeUi.cs` | 47 | CapturasDeUi | Foto de la tarjeta DANO de Configuraciones sin entrar en Play (los objetos son temporales y no se guardan en ninguna esc… |
| `SgPort.cs` | 45 | SgPort | VFXFinal · WP-16 · contrato v1 |
| `SgStage.cs` | 45 | SgStage | VFXFinal · WP-16 · contrato v1 |
| `VfxOutput.cs` | 44 | VfxOutput | VFXFinal · WP-16 · contrato v1 |
| `HeadlessTestRunner.FaseI1.cs` | 44 | HeadlessTestRunner | I1 (2026-12-15, pedidos #81-#90 del dueno): checks permanentes. Los de comportamiento viven en el codigo fuente (lo visu… |
| `SgProperty.cs` | 43 | SgProperty | VFXFinal · WP-16 · contrato v1 |
| `VfxBlockAlias.cs` | 43 | VfxBlockAlias | VFXFinal · WP-P3 · contrato v2-SP |
| `ChecksBugs065.R13_Ola3.cs` | 43 | ChecksBugs065 | Ronda 13, T19: la fuente del gameplay sale de FuentesBelicas; la integrada (LegacyRuntime) queda solo como respaldo ahi. |
| `VfxReport.cs` | 40 | VfxReport | VFXFinal · WP-16 · contrato v1 |
| `AjustesDeLuzNov08.cs` | 40 | AjustesDeLuzNov08 | Bugs #382 y #387 (2026-11-08): "baja el brillo de las ventanas, es mucho" y "el resto de luces deberian tener menos inte… |
| `MisionBuilder.cs` | 38 | MisionBuilder | Arma la mision de rescate en SC_Gameplay: un objeto "Mision" con el MisionDirector y las referencias a los prefabs (enem… |
| `OperacionBuilder.Casas.cs` | 38 | OperacionBuilder | Bug #296 ("se rompio la geometria del edificio, repararlo"): las 16 casas de la ciudad (Casa_1..Casa_16) tenian el MeshR… |
| `UsoEnJuegoEfecto.cs` | 37 | UsoEnJuegoEfecto | VFXFinal · WP-18 · contrato v2-SP |
| `HeadlessTestRunner.Guarda.cs` | 36 | HeadlessTestRunner | 2026-12-15: una corrida de la suite lanzada justo al salir de Play se cruzaba con la recarga/limpieza que el editor term… |
| `RunOnLaunch.cs` | 35 | RunOnLaunch | Solo correr si estamos en batchmode y pasamos un argumento especial |
| `ChecksBugs065.R13_T17.cs` | 35 | ChecksBugs065 | Ronda 13, T17: lo que agrega la Ronda 13 al nivel NO agrega choque: ningun renderer Detalle_R13 ni R13_* tiene collider. |
| `ChecksBugs065.R18a.cs` | 35 | ChecksBugs065 | Ronda 18: el arranque queda limpio de arboles, el muro sur no existe y detras hay un bosque poblado; el valle trae decor… |
| `VfxEntradaBatch.cs` | 34 | VfxEntradaBatch | VFXFinal · Integrador G5 · contrato v2-SP |
| `VfxSilencio.cs` | 34 | VfxSilencio | VFXFinal · Integrador G4 · las corridas en batchmode no suenan |
| `ChecksBugs065.R19w.cs` | 34 | ChecksBugs065 | R19, pasada 2 (integracion sin atajos de los checks): recorre los 6 objetivos de la Operacion con OperacionPrueba.Recorr… |
| `CursadaVitrinaMenu.cs` | 32 | CursadaVitrinaMenu | VFXFinal · cursada dentro del juego (G-D) · apagado de los puestos para una sesión del Editor |
| `VfxCriterio.cs` | 32 | VfxCriterio | VFXFinal · WP-18 · contrato v2-SP |
| `HeadlessTestRunner.FaseH2.cs` | 32 | HeadlessTestRunner | H2 (2026-12-15, "picos de ms con muchos cohetes"): checks permanentes de las salvaguardas que suavizan una rafaga de der… |
| `IGraphBuildContext.cs` | 31 | IGraphBuildContext | VFXFinal · WP-19 · contrato v1 |
| `ChecksBugs065.R13_T11.cs` | 31 | ChecksBugs065 | Ronda 13, T11: una vez limpio en ORIGEN, las redes de seguridad en juego no apagan nada. |
| `VfxProperty.cs` | 27 | VfxProperty | VFXFinal · WP-16 · contrato v1 |
| `HeliFix.cs` | 24 | HeliFix | — |
| `TexturasDeAyudas.cs` | 24 | TexturasDeAyudas | Los frames de las ayudas contextuales (Resources/Ayudas/<id>/frame_NN.png) se leen como Texture2D y se convierten en Spr… |
| `VfxBuscar.cs` | 23 | VfxBuscar | VFXFinal · WP-18 · contrato v2-SP |
| `VfxEvent.cs` | 22 | VfxEvent | VFXFinal · WP-16 · contrato v1 |
| `HeadlessTestRunner.MenuAjustes.cs` | 22 | HeadlessTestRunner | PM2: el menu principal usa EXACTAMENTE el mismo panel de Configuraciones que la pausa (SettingsPanel + ControlsPanel + R… |
| `Ec04_MuerteSoldadoGraphs.cs` | 21 | Ec04_MuerteSoldadoGraphs | VFXFinal · A2 · contrato v1 |
| `IEffectAssetBuilder.cs` | 21 | IEffectAssetBuilder | VFXFinal · WP-19 · contrato v1 |
| `Ex02_PropagacionFuegoGraphs.cs` | 20 | Ex02_PropagacionFuegoGraphs | VFXFinal · A3 · contrato v1 |
| `Ec03_DestruccionEtapasGraphs.cs` | 19 | Ec03_DestruccionEtapasGraphs | VFXFinal · A4 · contrato v1 |
| `IEffectGraphBuilder.cs` | 19 | IEffectGraphBuilder | VFXFinal · WP-19 · contrato v1 |
| `SeedTuningDto.cs` | 18 | SeedTuningDto | VFXFinal · WP-10 · contrato v2-SP |
| `SeedGameDto.cs` | 17 | SeedGameDto | VFXFinal · WP-10 · contrato v2-SP |
| `VfxResultadoEntrada.cs` | 17 | VfxResultadoEntrada | VFXFinal · WP-18 · contrato v2-SP |
| `VfxTramo.cs` | 16 | VfxTramo | VFXFinal · WP-18 · contrato v2-SP |

## Interaction — 3 scripts, 145 lineas

> Contrato de lo interactuable.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `RolRequerido.cs` | 84 | RolRequerido | Bugs #083/#084: apretar [E] frente a algo que exige OTRO rol no hacia nada ("aprieto E y no pasa nada"). Este es el unic… |
| `IInteractable.cs` | 32 | IInteractable | Interfaz comun para "objetos con los que el jugador interactua" (cajas de suministro, puntos de cobertura manuales, rehe… |
| `IOrdenableAAliados.cs` | 29 | IOrdenableAAliados | Un interactuable que el jugador puede MANDAR a hacer a un aliado: apuntarle, tocar [Q] (o elegir INTERACTUAR en el radia… |

## Mision — 13 scripts, 3,505 lineas

> La partida: objetivos, oleadas, rehen, helicoptero, cinematica final.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `MisionDirector.cs` | 927 | FaseDeMision, MisionDirector, Carril | MISION DE RESCATE (partida principal). 1. INFILTRAR   avanzar entre las lineas enemigas hasta el CENTRO (la plaza de la … |
| `Helicoptero.cs` | 660 | Helicoptero, EstadoDePivote | El helicoptero de extraccion (geometria P_Veh_Heli del arte): helices que giran, disco de desenfoque a tope de vueltas, … |
| `CinematicaDeIntro.cs` | 387 | CinematicaDeIntro | Cinematica de APERTURA: pedido explicito ("una simple cinematica donde muestra primero donde apareces, luego a donde deb… |
| `CinematicaDeVictoria.cs` | 344 | CinematicaDeVictoria | Cinematica de victoria: la escuadra y el civil suben al helicoptero, este despega en una nube de polvo y huye hacia el o… |
| `EstadisticasDeMision.cs` | 254 | EstadisticasDeMision, Fila | Bug #064: "quiero que diga con cuantos termine vivos y metricas de cuantos eliminaron mis aliados y cuantas muertes tuve… |
| `MisionHud.cs` | 238 | MisionHud | Cartel de la mision (arriba al centro, debajo de "ENEMIGOS · ESCUADRA"): capitulo, objetivo con su distancia o su tempor… |
| `PivoteMetralleta.cs` | 178 | PivoteMetralleta, CasquillosDeMetralleta | Bug #076: la ametralladora del helicoptero ya no es decorativa ni fija. Hay una por lado (puerta izquierda y derecha), c… |
| `TripulacionDelHeli.cs` | 178 | TripulacionDelHeli, PoseSentada | Bug #076: los que viajan en el helicoptero se ven por las puertas abiertas. Dos artilleros (uno por ametralladora, giran… |
| `EstadoDePartida.cs` | 125 | CausaDeDerrota, EstadoDePartida | Ronda 11 (puntos 1 y 20). Antes la derrota se decidia UNA sola vez, en la corrutina de muerte del soldado poseido, asi q… |
| `CinematicaIntroPath.cs` | 104 | CinematicaIntroPath | Camino de la camara de la cinematica de apertura: una lista ORDENADA de CinematicaWaypoint, hijos directos de este mismo… |
| `AntenaDeRadio.cs` | 54 | AntenaDeRadio | La antena de radio del fortin: objetivo OPCIONAL que cambia el final de la partida. Mientras siga en pie, el enemigo pid… |
| `MarcadorDeAparicion.cs` | 29 | MarcadorDeAparicion | Marcador puramente visual (Gizmos, sin Renderer/Collider: cero costo e invisible en Game view/build) que queda en el pun… |
| `CinematicaWaypoint.cs` | 27 | CinematicaWaypoint | Un punto de camara de la cinematica de apertura (ver CinematicaIntroPath/CinematicaDeIntro). Pedido explicito: "cada emp… |

## Model — 5 scripts, 395 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaOutpostRules.cs` | 108 | CursadaSpot, CursadaPlacement, CursadaPatrolBlink | VFXFinal · cursada dentro del juego (G-D) · reglas puras de los puestos (modelo) |
| `CursadaPassModel.cs` | 108 | CursadaPassModel | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaOutpostSettings.cs` | 73 | CursadaOutpostSettings | VFXFinal · cursada dentro del juego (G-D) · ajustes de los puestos (modelo) |
| `CursadaPassSettings.cs` | 57 | CursadaPassSettings | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaPassMapping.cs` | 49 | CursadaPassMapping | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Operacion — 77 scripts, 20,427 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `OperacionDirector.Mando.cs` | 1495 | OperacionDirector, OleadaDelMando, Vacio | Fase 5 (RESISTIR), WP10 (#101): "DIRIGIR LA DEFENSA DESDE LA RADIO". El objetivo solo se gana coordinando desde la vista… |
| `OperacionDirector.cs` | 862 | FaseOperacion, PuestoDeVoladura, OleadaDeReserva | WP9a (#082/#097): un puesto de la muralla de contencion = un bunker con su punto de carga. El "Asalto" coloca la carga, … |
| `OperacionDirector.Mansion.cs` | 750 | OperacionDirector, EtapaDeLaMansion, SpawnMansion | Objetivo 5 rediseñado: LA MANSION. Reemplaza la defensa de los cuatro flancos (mando tactico + helicoptero que aterriza)… |
| `OperacionDirector.Huida.cs` | 717 | OperacionDirector | Fase 4 (HUIR): subir al tanque, trayecto de 60 s con camionetas perseguidoras, llegada en calma y destruccion del tanque… |
| `HelicopteroEnemigo.cs` | 689 | HelicopteroEnemigo, Fase, Estado | WP9b (#097/#073): el helicoptero enemigo HALCON de la carrera. NO es el Helicoptero de la extraccion (ese tiene un singl… |
| `CinematicaDeRapel.cs` | 651 | CinematicaDeRapel, Rapelista, PoseDeRapel | P9 (#123): cinematica de APERTURA de la Operacion Cuartel (~12,5 s): el helicoptero entra de frente a la camara, frena y… |
| `PerroEnemigo.cs` | 530 | PerroEnemigo, Fase, NavMeshPathCache | Pedido 2026-11-13: "un perro que venga saltando a gran velocidad y ataque; su ladrido real y su caminata". Es un soldado… |
| `OperacionDirector.Jefe.cs` | 525 | SubfaseHuida, OperacionDirector | Subfases del objetivo 4 (HUIR). WP9b (#097 parte 2): el tanque ya no espera con las puertas abiertas; es un JEFE que hay… |
| `EnemigoPesado.cs` | 489 | EnemigoPesado, Fase | Pedido 2026-11-07: "nuevo enemigo pesado y gordo con una minigun, 4 veces mas vida; ve al enemigo, se estaciona 2 segund… |
| `CargaExplosiva.cs` | 474 | CargaExplosiva, Estado | WP9a (#082, #084): punto de carga de un puesto de la muralla. SOLO el ASALTO la coloca (mantener [E] 3,5 s a menos de 2,… |
| `CinematicaDeOperacion.cs` | 474 | CinematicaDeOperacion, Clave | Cinematica INICIAL de la Operacion Cuartel (rediseno): UNA SOLA CAMARA que recorre todo el nivel sin cortes, de principi… |
| `OperacionDirector.Centro.cs` | 470 | OperacionDirector | Fase 3 (CENTRO DE DATOS): hackeo de 30 s con oleadas y camionetas de asalto. Activar()/InstanciarCamioneta() tambien los… |
| `OperacionDirector.TomaFinal.cs` | 458 | OperacionDirector | Bug #077: toma final de la extraccion. En vez de planos aereos y un fundido a negro, la camara salta al piso (1,2 m), de… |
| `OperacionHud.cs` | 458 | OperacionHud | Cartel de la Operacion Cuartel: capitulo + objetivo (arriba a la izquierda), temporizador grande al centro, barra de pro… |
| `OperacionDirector.Resistir.cs` | 431 | OperacionDirector | Fase 5 (RESISTIR): coberturas de la plaza, refuerzos y oleadas de la ciudad, llegada del helicoptero. |
| `TanqueJefe.cs` | 422 | TanqueJefe, Estado | WP9b (#097): el BLINDADO GOLIAT, jefe del objetivo 4. Es el tanque de la fuga en manos enemigas (bando Enemy, Driver + P… |
| `OperacionDirector.Extraer.cs` | 421 | OperacionDirector | Fase 6 (EXTRAER): subida al helicoptero, cinematica de salida, fundido y victoria. |
| `OperacionTerminal.cs` | 403 | OperacionTerminal | Punto de interaccion de la Operacion Cuartel: el panel de cada puesto de control (se mantiene [E] y SOLO lo puede hacer … |
| `ReflectorVigia.cs` | 400 | ReflectorVigia | WP8 (#078): reflector de vigilancia del cuartel. Torre de 6 m con un operador (soldado enemigo en la plataforma) y una l… |
| `OperacionDirector.Final.cs` | 389 | OperacionDirector | WP9b-2 (#097 / #073): la carrera (emboscadas del canadon, helicoptero Halcon) y la cinematica final en camara lenta. |
| `OperacionDirector.Puestos.cs` | 350 | OperacionDirector | Fase 2 (PUESTOS, WP9a #082/#097): MURALLA DE CONTENCION. Una sola capa transversal (z -170) con dos bunkers en los flanc… |
| `AnilloDeSubida.cs` | 330 | AnilloDeSubida | Bug #111 + Ronda 17 (plan 2.11): el anillo del piso que marca "aca se sube". Hoy son TRES aros bajo el objetivo (el tanq… |
| `OperacionDirector.Extraer.Cobertura.cs` | 306 | OperacionDirector | Fase 6 (EXTRAER), #127: el helicoptero llega y se queda en ESTACIONARIO sobre la zona de aterrizaje, cubriendo con fuego… |
| `FrancotiradorEnTorre.cs` | 288 | TiradorDeTorre, FrancotiradorEnTorre, Fase | WP8 (#078): tiradores fijos de las torres del cuartel. Son soldados enemigos comunes (con vida, cuerpo y baja) subidos a… |
| `OperacionDirector.Compuertas.cs` | 279 | OperacionDirector, CompuertaDeTorre | Bug #013 (build, "no deberian poder bajar una vez que suben de piso y no deberian poder subir si faltan enemigos"): las … |
| `TorreDestruible.cs` | 269 | TorreDestruible, Tipo, VuelcoDeTorre | WP8 (#078): torre del cuartel con alguien arriba (francotirador de 12 m o torreta vigia de 5 m). Va en la RAIZ de la tor… |
| `OperacionAuto.cs` | 268 | OperacionAuto, Tactica | CAMIONETA enemiga con metralleta que persigue al tanque por la ruta de escape (los enemigos manejan camionetas, el jugad… |
| `CineDeHuida.cs` | 267 | CineDeHuida | WP9b (#097): lienzo y bloqueo compartidos por las dos cinematicas de la huida (la toma del jefe y la cinematica final). … |
| `OperacionDirector.Plaza.cs` | 237 | OperacionDirector | Bug #295 ("rediseno de la defensa de la plaza"): UN solo puesto, la plaza. Un civil al centro al que hay que proteger, l… |
| `ReparacionDeTanque.cs` | 234 | ReparacionDeTanque | WP9b (#097): H2 de la huida. Kes (el Flanqueador) dice "¡Puedo repararlo, cubrime!", recibe una orden forzada de ir al t… |
| `SectorDeDefensa.cs` | 228 | SectorDeDefensa, Estado, PuntoDeCobertura | WP10 (#101): un SECTOR de la defensa de la ciudad. Anillo amarillo de 9 m de radio en el piso (se lee desde la vista tac… |
| `AnilloDeAviso.cs` | 226 | AnilloDeAviso | WP9b (#097): telegrafia de impacto en el piso, reutilizable (cañonazo del jefe, cohetes del helicoptero). Un circulo roj… |
| `HeliDeDescarga.cs` | 223 | HeliDeDescarga, Fase | Pedido 2026-11-07 ("los portones de la zona del tanque aparecen de la nada: quiero que sean helicopteros que sueltan ene… |
| `GuiaDeObjetivo.cs` | 220 | GuiaDeObjetivo | Bug #105: guia de "que hago ahora" en las fases 1 a 4 (cuartel, muralla, centro de datos, patio/tanque). Une tres ayudas… |
| `EnemigoEscudero.cs` | 216 | LiberarMaterialesAlDestruirse, EnemigoEscudero | Pedido 2026-11-13: "un enemigo que tiene un escudo y dispara detras del escudo con una pistola; que demore en girar; si … |
| `ReaccionAlDano.cs` | 215 | ReaccionAlDano, Pendiente | R17 (pedidos 2 y 15: "IA de enemigos que vengan a atacar despues de atacar" / "ataque de enemigos cuando reciben dano").… |
| `UmbralDelBlindado.cs` | 214 | UmbralDelBlindado | Ronda 19 (plan R19 v2, punto 8-A, tarea E3): la MARCA VISIBLE del umbral que dispara la pelea contra el BLINDADO. Antes … |
| `DefensaDelCentro.cs` | 210 | DefensaDelCentro, TorretaDeDefensa | Bug #272: "quiero que haya equipo de torretas para defender este puesto y que los enemigos vengan en helicopteros; los h… |
| `OperacionDirector.Azotea.cs` | 210 | OperacionDirector | Fin del objetivo 5: RESISTIR EN LA AZOTEA hasta que llegue el helicoptero de rescate. Al liberar a los milicianos y subi… |
| `OperacionDirector.TerminalDeCeldas.cs` | 204 | OperacionDirector | Pedido 2026-11-07: "en la parte de celdas falta una computadora para interactuar, con su rombo bien notorio y claro, con… |
| `OperacionAuto.Efectos.cs` | 198 | OperacionAuto | Bug #056 / #058: la camioneta enemiga se tiene que SENTIR. #058 "que los giros de las curvas no sean tan bruscos, que te… |
| `EmboscadaDeCohetes.cs` | 192 | CoheteDeAviso, EmboscadaDeCohetes | WP9b (#097/#073): cohete LENTO con aviso en el piso, comun a las emboscadas del canadon y al helicoptero Halcon. Al lanz… |
| `ArbustoRodante.cs` | 186 | SectorDeRuta, ArbustoRodante, CoordinadorDeRodantes | Ronda 13 T14: ambientacion de desierto. El "sector Ruta" es la franja de la autopista del tanque (a SectorDeRuta.Margen … |
| `Atrincherar.cs` | 180 | Atrincherar | Bug #042: "estaria bueno que los enemigos esten cubiertos, asi daria mas la ilusion de guerra". Los guardias del cuartel… |
| `OperacionDirector.Guardado.cs` | 175 | OperacionDirector | P10 (#120): guardar partida. El autoguardado se programa al empezar cada objetivo y al terminar cada cinematica (apertur… |
| `CivilesDeAmbiente.cs` | 163 | CivilesDeAmbiente, Ruta, Figura | Gente y autos DECORATIVOS de la ciudad de cubos (OperacionBuilder.CiudadDeCubos): civiles-cubo que caminan por las vered… |
| `RampaCaminable.cs` | 157 | RampaCaminable | WP10 (#101): la rampa del campanario. El motor de los soldados camina en plano (la altura solo cambia con saltos, trepas… |
| `GuiaDeMando.cs` | 147 | GuiaDeMando | P7 (#114): guia del tutorial del mando tactico (objetivo 5, "Aca me perdi: falta mas instrucciones o punteado del piso")… |
| `MandoTactico.cs` | 147 | MandoTactico | WP10 (#101): estado y reglas del objetivo 5, "DIRIGIR LA DEFENSA DESDE LA RADIO". El director (OperacionDirector.Mando.c… |
| `VozDeCinematica.cs` | 144 | VozDeCinematica, Linea, DialogoView | Voz del COMANDANTE en las cinematicas de apertura (sobrevuelo + rapel). Cada linea es un clip aparte en Resources/Audio/… |
| `OperacionDirector.Infiltrar.cs` | 137 | OperacionDirector | Fase 1 (INFILTRAR): cuartel militar. Hundir() lo comparten el porton y las barreras de los puestos. |
| `PlantasDeLaMansion.cs` | 132 | PlantasDeLaMansion | Bug #336 ("aqui deberia recortarse y ver la planta en la q estan mis soldados principales"): con la camara por encima de… |
| `PolvoDelDesierto.cs` | 132 | PolvoDelDesierto | Ronda 13 T14: polvo del desierto. Un ParticleSystem en espacio mundo que sigue a la camara (maximo 150 particulas, alfa … |
| `AmbientacionDeRuta.cs` | 131 | AmbientacionDeRuta | Bug #006 (Sheets, Huir): "acomodar ruta (darle sentido al nivel a traves de ambientacion)". La ruta de escape del tanque… |
| `MenuDeTrampas.cs` | 130 | MenuDeTrampas | Bug #147 ("quiero modo cheat para cambiar entre momentos, saltearme escenas o ir a una parte ya avanzada"): [F10] abre u… |
| `MansionGeometria.cs` | 121 | MansionGeometria, Torre | La mansion de la ciudad (rediseno de Resistir): una sola cascara de 52 x 40 m con tres pisos de 6,5 m de alto y azotea. … |
| `VentanaDeAntitanque.cs` | 119 | VentanaDeAntitanque | Bug #24 (14/12): "quiero que al iniciar esta escena se cambie al soldado de antitanque y aparezca una ventana que diga q… |
| `EmplazamientoDeTorreta.cs` | 115 | EmplazamientoDeTorreta | Bug #171 ("quiero efecto de circulos vibrantes sobre estas torretas y que tengan sacos de arena"): se agrega en tiempo d… |
| `CazaDeEnemigos.cs` | 113 | CazaDeEnemigos | Bugs #17, #20 y #21: "los enemigos no se mueven / no vienen a atacarme, estan inmoviles. Falta trigger y destino fijado"… |
| `EnemigoFrancotirador.cs` | 113 | EnemigoFrancotirador | Bug #381 (2026-11-08: "quiero q haya flancotiradores"). Soldado enemigo que ve a su objetivo a mas de 20 m se planta, lo… |
| `BlockoutObjetivo.cs` | 97 | BlockoutObjetivo, Modo | Objetivo cumplible de las escenas de blockout (SC_Blockout_01..05). Sin el, la unica forma de ganar era matar a TODOS lo… |
| `PortonBlindadoAnimado.cs` | 97 | PortonBlindadoAnimado | Bug #309 ("cambia la puerta, mejor geometria, animacion de que se abre o rompe y cinematica de 4 segundos"): el arte del… |
| `GeneradorDelCuartel.cs` | 96 | GeneradorDelCuartel | Etapa C del rediseño del cuartel (referencia: Bruneval): el objetivo 1 ya no es "derribar torretas" sino CORTAR LA ENERG… |
| `OperacionTextoMundo.cs` | 95 | OperacionTextoMundo | Los carteles del nivel son TextMesh. Con la fuente integrada el shader de texto (GUI/Text Shader) ignora la profundidad … |
| `OperacionDirector.Despliegue.cs` | 82 | OperacionDirector | Bug #321: durante la fuga en el tanque llegan helicopteros enemigos que se paran sobre la ruta, bajan soldados por cuerd… |
| `PortonDeMansion.cs` | 69 | PortonDeMansion, AjustarObstaculo | Hoja del porton: se desliza hacia un costado cuando el director abre la entrada (con collider mientras esta cerrada). |
| `OperacionAuto.Tanque.cs` | 66 | OperacionAuto | Bug #378 (2026-11-08: "quiero ver los disparos de los vehiculos enemigos y quiero q haya tanques enemigos tambien con ot… |
| `ArtilleroDeTorreta.cs` | 64 | ArtilleroDeTorreta | Una MonoBehaviour que se agrega a la escena desde el builder debe vivir en un archivo con su mismo nombre: si no, el pla… |
| `EntradaDeReserva.cs` | 64 | EntradaDeReserva | Las reservas aparecian en suelo abierto, sin ningun acceso (bug 12). Al activarse una reserva se levanta, una sola vez p… |
| `JuegoDeLuces.cs` | 57 | JuegoDeLuces, Modo | Animacion de luces y de piezas luminosas de la ciudad (reflectores que barren el cielo, fuente con colores, antorchas, b… |
| `OperacionDirector.Mitad.cs` | 48 | OperacionDirector | Pedido (2026-12-18): "baja a la mitad de enemigos al comienzo, antes de subirte al tanque: esta demasiado dificil". Todo… |
| `FrancotiradorDeAzotea.cs` | 43 | FrancotiradorDeAzotea | Bug #295: francotiradores que aparecen de a uno en las azoteas de las casas que rodean la plaza. Son el mismo tirador de… |
| `EscaleraTrepable.cs` | 39 | EscaleraTrepable | Bug #141 ("bug de escalera"): la escalera de la torreta de artilleria era solo decorado (aparecia el icono de trepar y n… |
| `PuntoDebilDelHalcon.cs` | 20 | PuntoDebilDelHalcon | Bug #033 (2026-12-14): el HALCON de la azotea tiene 3 estados. En "Recargando" queda quieto y se le iluminan los LATERAL… |
| `RotuloQueMira.cs` | 20 | RotuloQueMira | Rotulo de texto en el mundo (TextMesh) que gira solo sobre Y para leerse siempre del lado de la camara: el del generador… |
| `OperacionDirector.Volver.cs` | 18 | OperacionDirector | Ronda 13 T10: la Operacion le da al unico cartel «DEBES VOLVER A LA GUERRA» (CartelVolverView) lo que necesita. El estad… |
| `UiDeInteraccion.cs` | 18 | UiDeInteraccion | R15 ("apagar UI segun corresponda para interacciones: revivir, explotar cosas"): mientras el jugador mantiene [E] para r… |

## Otros — 1147 scripts, 159,015 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `ArchitectureTests.cs` | 2389 | ArchitectureTests, TextRule, AsmdefFile | VFXFinal · WP-11 · contrato v1 · Fase 2 SP (assemblies del juego, Integration/SP, catálogo v2): WP-10 · contrato v2-SP |
| `ArchitectureTests.Integracion.cs` | 1375 | ArchitectureTests | VFXFinal · WP-10 · contrato v2-SP |
| `ShEl01_OutlineAcceptanceTests.cs` | 1372 | ShEl01_OutlineAcceptanceTests, Shots, Ring | VFXFinal · WP-P2 · contrato v2-SP · origen INT-4 (contrato v1) |
| `ForjasPurasTests.cs` | 1280 | ForjasGeometria2DTests, ForjasMallasPurasTests, ForjasAudioTests | VFXFinal · WP-16c · contrato v1 Tests de la matemática pura de las forjas (geometría 2D y 3D, mallas crudas, escritor WA… |
| `SeedTests.cs` | 1039 | SeedTests, PlanRow, ChecksDto | VFXFinal · WP-12 · contrato v1 |
| `ShowcaseCaptureTests.cs` | 864 | ShowcaseCaptureTests, MainCameraAutoRender, LoopWait | / <summary> / Capturas del showcase (plan 14.4, anexo D C5): por estación, neutro (0,2 s), héroe (<c>captureAtSeconds</c… |
| `Ps01_ExplosionBombardeoView.cs` | 852 | Ps01_ExplosionBombardeoView, Ps01_BurstPlan, Ps01_Timeline | / <summary> / Vista de la explosión de bombardeo (PS-01). La misma clase cumple dos papeles (la rebanada sólo tiene como… |
| `Ec02_GranadaIncendiariaTests.cs` | 777 | Ec02_GranadaIncendiariaTests, Recorder, Anchors | VFXFinal · A9 · contrato v1 |
| `ShowcaseSmokeProbe.cs` | 767 | ShowcaseSmokeProbe, PerfEntry, PerfReport | VFXFinal · INT-4 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro) |
| `Ex03_ImpactosBalaView.cs` | 748 | Ex03_ImpactosBalaView, Ex03_BurstPlan, Ex03_Timeline | / <summary> / Vista de impactos de bala (EX-03). La misma clase cumple dos papeles (como PS-01 y PS-04): / <list type="b… |
| `StationRoot.cs` | 736 | StationRoot | VFXFinal · WP-18 · contrato v1 |
| `Lg10_VictoriaView.cs` | 729 | Lg10_VictoriaView | VFXFinal · WP-24 · contrato v2-SP |
| `Ex03_ImpactosBalaTests.cs` | 720 | Ex03_ImpactosBalaTests, UnityChecks, SphereWorld | VFXFinal · A6 · contrato v1 |
| `Lg10_VictoriaTests.cs` | 718 | Lg10_VictoriaTests, Rig | VFXFinal · WP-24 · contrato v2-SP |
| `CombustionModel.cs` | 716 | CombustionSettings, CombustionModel, NodeState | VFXFinal · WP-13B · contrato v1 |
| `Ps01_ExplosionBombardeoTests.cs` | 707 | Ps01_ExplosionBombardeoTests, UnityChecks, ZoneProbe | VFXFinal · A6 · contrato v1 |
| `CombustionModelTests.cs` | 707 | CombustionModelTests | VFXFinal · WP-13B · contrato v1 |
| `DestructibleModelTests.cs` | 700 | DestructibleModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `Lg06_ObjetivoCumplidoTests.cs` | 680 | Lg06_ObjetivoCumplidoTests, Spy, Lg22Ports | VFXFinal · WP-22 · contrato v2-SP |
| `SettingsService.cs` | 679 | SettingsService | VFXFinal · WP-14 · contrato v2-SP |
| `Ps04_SalpicaduraSangreView.cs` | 669 | Ps04_SalpicaduraSangreView, Ps04_SplatterPlan, Ps04_SalpicaduraSangrePlan | / <summary> / Vista de la salpicadura de sangre (PS-04). La misma clase cumple dos papeles (la rebanada no tiene archivo… |
| `OptionsPanelControllerTests.cs` | 667 | OptionsPanelControllerTests | VFXFinal · WP-26 · contrato v2-SP |
| `BusTests.cs` | 656 | BusTests, Ping, Pong | VFXFinal · WP-10 · contrato v1 |
| `Lg04_RachaBajasTests.cs` | 655 | Lg04_RachaBajasTests, Spy, Lg22Ports | VFXFinal · WP-22 · contrato v2-SP |
| `PipelineTests.cs` | 637 | PipelineTestGraphBuilderB, PipelineTestGraphBuilderA, PipelineTestAbstractGraphBuilder | VFXFinal · WP-19 · contrato v1 |
| `Lg06_ObjetivoCumplidoView.cs` | 627 | Lg06_ObjetivoCumplidoView | VFXFinal · WP-22 · contrato v2-SP |
| `OptionsPanelViewTests.cs` | 619 | OptionsPanelViewTests, CountingDresser | VFXFinal · WP-26 · contrato v2-SP |
| `Lg08_MisionCumplidaTests.cs` | 614 | Lg08_MisionCumplidaTests, Rig | VFXFinal · WP-24 · contrato v2-SP |
| `FireEmitterView.cs` | 611 | FireEmitterView, FireEmitterSelection | VFXFinal · A7 · contrato v1 |
| `RendererDataTests.cs` | 604 | RendererDataTests | VFXFinal · WP-17 · contrato v1 · WP-P4: parche por perfil y renderer resuelto por nombre |
| `ViewPoolService.cs` | 596 | ViewPoolService, Pool, Entry | VFXFinal · WP-14 · contrato v1 |
| `SoldierLifecycleModelTests.cs` | 582 | SoldierLifecycleModelTests, Spy, StateSpy | VFXFinal · WP-13A · contrato v1 |
| `Lg08_MisionCumplidaView.cs` | 562 | Lg08_MisionCumplidaView | VFXFinal · WP-24 · contrato v2-SP |
| `MockWorld.cs` | 550 | MockWorld, Entity, SurfaceZone | VFXFinal · WP-18 · contrato v1 |
| `OptionsPanelView.cs` | 544 | OptionsPanelView | VFXFinal · WP-26 · contrato v2-SP |
| `ShOp04_SangreEscurridaTests.cs` | 536 | ShOp04_SangreEscurridaTests, A2FakeAnchors, A2FakeWorld | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): segundo disparo a 2,5 s, el maniquí no muere |
| `Ps04_SalpicaduraSangreTests.cs` | 523 | Ps04_SalpicaduraSangreTests, UnityChecks, FakeAnchors | VFXFinal · A6 · contrato v1 |
| `CraterModelTests.cs` | 523 | CraterModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `Ec01_BombardeoAereoTests.cs` | 522 | Ec01_BombardeoAereoTests, FixedViewer, Ec01World | VFXFinal · A8 · contrato v1 |
| `Ec03_DestruccionEtapasView.cs` | 514 | Ec03_DestruccionEtapasView, Wall, Ec03_ReleaseTuning | VFXFinal · A4 · contrato v1 |
| `ContractV2Tests.cs` | 511 | ContractV2Tests | VFXFinal · WP-10 · contrato v2-SP |
| `LogroGuionTests.cs` | 498 | LogroGuionTests, Rig, RecordingBus | VFXFinal · WP-27 · contrato v2-SP |
| `Ex01_HumoBengalaTests.cs` | 491 | Ex01_HumoBengalaTests, UnityChecks, FakeAnchors | VFXFinal · A6 · contrato v1 |
| `SettingsServiceTests.cs` | 488 | SettingsServiceTests | VFXFinal · WP-14 · contrato v2-SP |
| `ScopeBuilderTests.cs` | 486 | ScopeBuilderTests, FakeInstaller, FakePorts | VFXFinal · WP-15 · contrato v1 |
| `VitalsModelTests.cs` | 486 | VitalsModelTests, Spy, Order | VFXFinal · WP-13A · contrato v1 |
| `Lg05MultibajaView.cs` | 481 | Lg05MultibajaView | VFXFinal · WP-21 · contrato v2-SP |
| `Ps03_FuegoChispasTests.cs` | 475 | Ps03_FuegoChispasTests, ControllerRig, StationRig | VFXFinal · A7 · contrato v1 |
| `ReemplazosPropiosTests.cs` | 471 | ReemplazosPropiosTests | VFXFinal · WP-28b · pruebas de los reemplazos propios de los 9 assets de cursada de origen no confirmado. Las pruebas "D… |
| `Ex06_ClimaView.cs` | 470 | Ex06_ClimaView | VFXFinal · A7 · contrato v1 |
| `AudioServiceTests.cs` | 465 | AudioServiceTests | VFXFinal · WP-15 · contrato v2-SP |
| `Ps02_EscombrosTests.cs` | 464 | Ps02_EscombrosTests, FakeWorld, FakeAnchors | VFXFinal · A4 · contrato v1 |
| `Ec03_DestruccionEtapasTests.cs` | 460 | Ec03_DestruccionEtapasTests, FakeWorld, FakeAnchors | VFXFinal · A4 · contrato v1 |
| `ShOp01_DegradacionTests.cs` | 455 | ShOp01_DegradacionTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 |
| `SpVariantPlayTests.cs` | 452 | SpVariantPlayTests, Rig | VFXFinal · WP-25b · contrato v2-SP |
| `UrpLegacyTouchTests.cs` | 447 | UrpLegacyTouchTests | VFXFinal · WP-P4 · contrato v2-SP |
| `ShOp02_TerrenoBosquePlayTests.cs` | 445 | ShOp02_TerrenoBosquePlayTests | VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): charcos que reflejan el cielo y ceniza gris media (no nieve) |
| `ShEl01_OutlineView.cs` | 438 | ShEl01_OutlineView, TargetState, OutlineBudget | VFXFinal · A8 · contrato v1 |
| `OutlineModelTests.cs` | 437 | OutlineModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `SignalSmokeModelTests.cs` | 436 | SignalSmokeModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `Ps02_EscombrosView.cs` | 435 | Ps02_EscombrosView, Burst, Ps02_EscombrosMath | / <summary> / Vista de escombros por material (PS-02). Tiene una instancia hija del mismo <c>PS-02_Escombros.vfx</c> por… |
| `Ex06_ClimaTests.cs` | 433 | Ex06_ClimaTests, ControllerRig, StationRig | VFXFinal · A7 · contrato v1 |
| `Pp02_AtmosferaGuerraPlayTests.cs` | 430 | Pp02_AtmosferaGuerraPlayTests | VFXFinal · A5 · contrato v1 |
| `OptionsCatalogTests.cs` | 426 | OptionsCatalogTests | VFXFinal · WP-26 · contrato v2-SP |
| `AudioService.cs` | 425 | AudioService | VFXFinal · WP-15 · contrato v2-SP |
| `OptionsPanelController.cs` | 419 | OptionsPanelController | VFXFinal · WP-26 · contrato v2-SP |
| `Lg07_RecogerItemTests.cs` | 419 | Lg07_RecogerItemTests, FakeScenarioContext, FakeAnchors | VFXFinal · WP-23 · contrato v2-SP |
| `Ex02_PropagacionFuegoTests.cs` | 412 | Ex02_PropagacionFuegoTests, StationRun | VFXFinal · A3 · contrato v1 |
| `Lg09_MedallaLogroTests.cs` | 412 | Lg09_MedallaLogroTests, UpperText | VFXFinal · WP-23 · contrato v2-SP |
| `SpLevelDressing.cs` | 410 | SpLevelDressing | VFXFinal · auditoría 25/12 |
| `Ex05_CrateresTests.cs` | 410 | Ex05_CrateresTests, ControllerRig, StationRig | VFXFinal · A7 · contrato v1 |
| `ObjectiveMirrorModelTests.cs` | 409 | ObjectiveMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Enums.cs` | 402 | EntityKind, SurfaceKind, DamageKind | VFXFinal · WP-10 · contrato v2-SP (v1 sin cambios de valor; sólo se agregan valores y enumeraciones) |
| `MiniJson.cs` | 401 | MiniJson, Parser | VFXFinal · WP-14 · contrato v2-SP |
| `ShowcaseDirector.cs` | 401 | ShowcaseDirector | VFXFinal · WP-18 · contrato v1 |
| `AchievementModelTests.cs` | 395 | AchievementModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeModel.cs` | 394 | GrenadeSettings, GrenadeModel, Grenade | VFXFinal · WP-13B · contrato v1 |
| `DestructibleModel.cs` | 393 | DestructibleSettings, DestructibleModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `FichaLayout.cs` | 393 | FichaLayout, FichaPlacement | VFXFinal · WP-18 · contrato v1 · WP-27: color de la categoría Logro |
| `AudioLicenseTests.cs` | 391 | AudioLicenseTests, Row | VFXFinal · WP-15 · contrato v2-SP |
| `ShTr01_VegetacionVientoView.cs` | 389 | ShTr01_VegetacionVientoView, Plant, Frame | VFXFinal · A3 · contrato v1 |
| `ShEl01_OutlineTests.cs` | 387 | ShEl01_OutlineTests, FakeWorld, FakeAnchors | VFXFinal · A8 · contrato v1 |
| `Lg01_MarcadorImpactoTests.cs` | 387 | Lg01_MarcadorImpactoTests, Lg01Ports | VFXFinal · WP-20 · contrato v2-SP |
| `Ec02_GranadaIncendiariaController.cs` | 384 | Ec02_GranadaIncendiariaControllerSettings, Ec02_GranadaIncendiariaController, Flight | VFXFinal · A9 · contrato v1 |
| `AchievementModel.cs` | 384 | AchievementModel, Blast, ExplosiveKill | VFXFinal · WP-11 · contrato v2-SP |
| `Ex04_TrazadorasTests.cs` | 384 | Ex04_TrazadorasTests, Anchors, World | VFXFinal · A9 · contrato v1 |
| `Lg03BajaView.cs` | 382 | Lg03BajaView | VFXFinal · WP-21 · contrato v2-SP |
| `ShowcaseInputMapperTests.cs` | 380 | ShowcaseInputMapperTests, Sent, FakeSink | VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 (logros) |
| `ShOp01_DegradacionView.cs` | 380 | ShOp01_DegradacionView, TargetState, ShOp01_DegradacionRamp | VFXFinal · A1 · contrato v1 |
| `ShTr01_VegetacionVientoTests.cs` | 378 | ShTr01_VegetacionVientoTests, FakeWorld, FakeAnchors | VFXFinal · A3 · contrato v1 |
| `ShEl02_BrasasPlayTests.cs` | 378 | ShEl02_BrasasPlayTests | VFXFinal · A1 · contrato v1 |
| `MessageBusCore.cs` | 375 | MessageBusCore, TypeKey, ChannelBase | VFXFinal · WP-10 · contrato v1 |
| `F2ForjaTests.cs` | 374 | F2ForjaTests, CountingLog | VFXFinal · WP-17 · contrato v2-SP Pruebas de la forja F2. Las de mallas y tablas son puras (no usan el AssetDatabase). L… |
| `SettingsJson.cs` | 373 | SettingsJson | VFXFinal · WP-14 · contrato v2-SP |
| `ObjectiveMirrorModel.cs` | 372 | ObjectiveMirrorModel | VFXFinal · WP-11 · contrato v2-SP |
| `Ec02_GranadaIncendiariaPlayTests.cs` | 372 | Ec02_GranadaIncendiariaPlayTests | VFXFinal · A9 · contrato v1 |
| `Lg06_ObjetivoCumplidoPlayTests.cs` | 369 | Lg06_ObjetivoCumplidoPlayTests | VFXFinal · WP-22 · contrato v2-SP |
| `CraterDecalView.cs` | 362 | CraterDecalView | VFXFinal · A7 · contrato v1 |
| `Pp03_VinetaDanoTests.cs` | 359 | Pp03_VinetaDanoTests, Collector, FakeAnchors | VFXFinal · A5 · contrato v1 |
| `Lg08Lg10_ContractTests.cs` | 359 | Lg08Lg10_ContractTests | VFXFinal · WP-24 · contrato v2-SP |
| `ArchitectureTests.CatalogoV2.cs` | 357 | ArchitectureTests | VFXFinal · WP-10 · contrato v2-SP |
| `ShTr02_VidrioRotoTests.cs` | 357 | ShTr02_VidrioRotoTests, FakeWorld, FakeAnchors | VFXFinal · A4 · contrato v1 |
| `Lg02_DestelloCabezaView.cs` | 357 | Lg02_DestelloCabezaView | VFXFinal · WP-20 · contrato v2-SP |
| `ShEl02_BrasasTests.cs` | 355 | ShEl02_BrasasTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionTests.cs` | 354 | ShOp03_CarbonizacionTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 |
| `Ex03_ImpactosBalaPlayTests.cs` | 354 | Ex03_ImpactosBalaPlayTests | VFXFinal · A6 · contrato v1 |
| `ShTr04_CharcoSangreTests.cs` | 349 | ShTr04_CharcoSangreTests, ShTr04_CharcoSangreGraphTests | VFXFinal · A2 · contrato v1 |
| `ShTr03_LlamasController.cs` | 348 | ShTr03_LlamasControllerSettings, ShTr03_LlamasController, Node | VFXFinal · A3 · contrato v1 |
| `Ps02_EscombrosPlayTests.cs` | 348 | Ps02_EscombrosPlayTests | VFXFinal · A4 · contrato v1 |
| `ShowcaseAllStationsLoopTests.cs` | 348 | ShowcaseAllStationsLoopTests, SeedLoop, LoopEntry | VFXFinal · INT-4 · contrato v1 · WP-27: 39 estaciones |
| `Ec04_MuerteSoldadoView.cs` | 348 | Ec04_MuerteSoldadoView, Target | VFXFinal · A2 · contrato v1 |
| `SettingsServiceOptionsTests.cs` | 346 | SettingsServiceOptionsTests | VFXFinal · WP-26 · contrato v2-SP |
| `Lg05_MultibajaTests.cs` | 345 | Lg05_MultibajaTests | VFXFinal · WP-21 · contrato v2-SP |
| `ShowcaseInputSelfTest.cs` | 342 | ShowcaseInputSelfTest, Result | VFXFinal · WP-P5 · contrato v2-SP |
| `GrenadeModelTests.cs` | 342 | GrenadeModelTests | VFXFinal · WP-13B · contrato v1 |
| `FallingPiece.cs` | 339 | FallingPieceSettings, FallingPiece, FallingPieceMath | VFXFinal · A4 · contrato v1 |
| `S01MaterialRows.cs` | 338 | S01MaterialRows | VFXFinal · WP-12 · contrato v2-SP |
| `Lg04_RachaBajasView.cs` | 338 | Lg04_RachaBajasView | VFXFinal · WP-22 · contrato v2-SP |
| `Pp02_AtmosferaGuerraTests.cs` | 337 | Pp02_AtmosferaGuerraTests, FakeGround, Collector | VFXFinal · A5 · contrato v1 |
| `ShOp02_TerrenoBosqueTests.cs` | 336 | ShOp02_TerrenoBosqueTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): héroe a 5,5 s (suelo empapado) y checks del reflejo en el grafo |
| `GatedCueBusTests.cs` | 333 | GatedCueBusTests, FakeTuning, RecordingObserver | VFXFinal · WP-10 · contrato v2-SP |
| `ShTr01_VegetacionVientoPlayTests.cs` | 331 | ShTr01_VegetacionVientoPlayTests | VFXFinal · A3 · contrato v1 |
| `SchedulerTests.cs` | 330 | SchedulerTests | VFXFinal · WP-10 · contrato v1 |
| `OptionsPanelView.Rows.cs` | 327 | OptionsPanelView | VFXFinal · WP-26 · contrato v2-SP |
| `Lg02_DestelloCabezaTests.cs` | 326 | Lg02_DestelloCabezaTests, Lg02Ports | VFXFinal · WP-20 · contrato v2-SP |
| `SilhouetteOutlineFeature.cs` | 324 | SilhouetteOutlineFeature, OutlinePassUtil | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `Lg03_BajaConfirmadaTests.cs` | 321 | Lg03_BajaConfirmadaTests | VFXFinal · WP-21 · contrato v2-SP |
| `LogroGuionScenario.cs` | 317 | LogroGuionScenario | VFXFinal · WP-27 · contrato v2-SP |
| `ShEl03_DisolucionTests.cs` | 315 | ShEl03_DisolucionTests, ShEl03_DisolucionGraphTests | VFXFinal · A2 · contrato v1 |
| `SharedControllersTests.cs` | 312 | SharedControllersTests, CueSpy, ProbeController | VFXFinal · WP-15 · contrato v1 |
| `Ex01_HumoBengalaView.cs` | 311 | Ex01_HumoBengalaView, Ex01_SmokeSettings, Ex01_HumoBengalaMath | VFXFinal · A6 · contrato v1 |
| `Lg10_VictoriaViewConfig.cs` | 309 | Lg10_VictoriaViewConfig | VFXFinal · WP-24 · contrato v2-SP |
| `SpTargetedViewBinder.cs` | 309 | SpTargetedViewBinder, SceneBinding | VFXFinal · WP-25 · contrato v2-SP |
| `Pp03_VinetaDanoView.cs` | 309 | Pp03_VinetaDanoView | VFXFinal · A5 · contrato v1 |
| `VitalsMirrorModel.cs` | 308 | VitalsMirrorModel, Entry | VFXFinal · WP-11 · contrato v2-SP |
| `ShTr03_LlamasTests.cs` | 308 | ShTr03_LlamasTests, ShTr03_LlamasGraphTests | VFXFinal · A3 · contrato v1 |
| `Lg0102_PlayKit.cs` | 308 | Lg0102Scope, Lg0102Capture, Lg0102Image | VFXFinal · WP-20 · contrato v2-SP |
| `TimelineScenarioTests.cs` | 306 | TimelineScenarioTests, RecordingScenario | VFXFinal · WP-18 · contrato v1 |
| `ImageProbe.cs` | 304 | ImageProbe | VFXFinal · WP-14 · contrato v1 |
| `Ec01_BombardeoAereoPlayTests.cs` | 303 | Ec01_BombardeoAereoPlayTests | VFXFinal · A8 · contrato v1 |
| `SoldierLifecycleModel.cs` | 302 | SoldierLifecycleSettings, SoldierLifecycleModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `Lg08_MisionCumplidaTimeline.cs` | 301 | Lg08_MisionCumplidaTimeline | VFXFinal · WP-24 · contrato v2-SP |
| `CompositionRootTests.cs` | 301 | CompositionRootTests, TestPorts, FlatGround | VFXFinal · WP-15 · contrato v1 |
| `GrenadeProjectileView.cs` | 301 | GrenadeProjectileView | VFXFinal · A9 · contrato v1 |
| `HitAttributionModel.cs` | 296 | HitAttributionModel, PendingZone, Stamp | VFXFinal · WP-11 · contrato v2-SP |
| `FichaView.cs` | 295 | FichaParts, FichaView | VFXFinal · WP-18 · contrato v1 |
| `Lg04_RachaBajasPlayTests.cs` | 295 | Lg04_RachaBajasPlayTests | VFXFinal · WP-22 · contrato v2-SP |
| `PhaseTrackerTests.cs` | 293 | PhaseTrackerTests | VFXFinal · WP-12 · contrato v2-SP |
| `Pp03_VinetaDanoPlayTests.cs` | 293 | Pp03_VinetaDanoPlayTests | VFXFinal · A5 · contrato v1 |
| `PerfReportFormat.cs` | 291 | PerfReportFormat | VFXFinal · WP-29 · contrato v2-SP |
| `ViewScopeTests.cs` | 291 | ViewScopeTests, ProbeView, ThrowingView | VFXFinal · WP-14 · contrato v1 |
| `SoundBankPlan.cs` | 290 | SoundBankPlan | VFXFinal · WP-15 · contrato v2-SP |
| `SceneCompositionRoot.cs` | 289 | SceneCompositionRoot | VFXFinal · WP-15 · contrato v1 |
| `EnvironmentHitCorrelatorTests.cs` | 289 | EnvironmentHitCorrelatorTests | VFXFinal · WP-12 · contrato v2-SP |
| `ShEl03_DisolucionView.cs` | 288 | ShEl03_DisolucionView, Target | VFXFinal · A2 · contrato v1 |
| `Ec01_BombardeoAereoView.cs` | 287 | Ec01_BombardeoAereoView, PendingStreak | VFXFinal · A8 · contrato v1 |
| `SpMetricsRoute.cs` | 286 | SpMetricsRoute, Phase | VFXFinal · WP-29 · contrato v2-SP |
| `PerfTests.cs` | 286 | PerfTests, PerfEntry, PerfReport | VFXFinal · WP-19 · contrato v1 |
| `ShEl04_DistorsionCalorTests.cs` | 285 | ShEl04_DistorsionCalorTests, ShEl04_DistorsionCalorGraphTests | VFXFinal · A3 · contrato v1 |
| `Ec03_DestruccionEtapasPlayTests.cs` | 284 | Ec03_DestruccionEtapasPlayTests | VFXFinal · A4 · contrato v1 |
| `Pp01_ShockExplosionTests.cs` | 283 | Pp01_ShockExplosionTests, FakeViewer, FakeGround | VFXFinal · A5 · contrato v1 |
| `Pp02_AtmosferaGuerraView.cs` | 283 | Pp02_AtmosferaGuerraView | VFXFinal · A5 · contrato v1 |
| `SignalSmokeEmitterView.cs` | 282 | SignalSmokeEmitterView | / <summary> / Un emisor de humo de bengala de EX-01 (instancia del pool, <c>Prefabs/Views/Ex01_HumoBengala_Emisor.prefab… |
| `CraterModel.cs` | 281 | CraterSettings, CraterModel, Slot | VFXFinal · WP-13A · contrato v1 |
| `ShTr04_CharcoSangrePlayTests.cs` | 281 | ShTr04_CharcoSangrePlayTests | VFXFinal · A2 · contrato v1 |
| `SparkArcView.cs` | 281 | SparkArcView | VFXFinal · A3 · contrato v1 |
| `ModelTestRig.cs` | 280 | ModelTestRig, FactRecorder, SphereWorldFake | VFXFinal · WP-13B · contrato v1 |
| `SpLevelEffects.cs` | 278 | SpLevelEffects | VFXFinal · WP-25 · contrato v2-SP |
| `Lg09_MedallaLogroView.cs` | 277 | Lg09_MedallaLogroView | VFXFinal · WP-23 · contrato v2-SP |
| `RendererIndexResolverTests.cs` | 276 | RendererIndexResolverTests | VFXFinal · WP-P4 · contrato v2-SP |
| `VitalsMirrorModelTests.cs` | 276 | VitalsMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Ec02_GranadaIncendiariaView.cs` | 276 | Ec02_GranadaIncendiariaView | VFXFinal · A9 · contrato v1 |
| `SpPrefabMaterialSwapper.cs` | 274 | SpPrefabMaterialSwapper, Entry | VFXFinal · WP-25 · contrato v2-SP |
| `CameraShaderGlobals.cs` | 274 | CameraShaderGlobals, Kind, Entry | VFXFinal · WP-14 · contrato v1 |
| `BombardmentModelTests.cs` | 273 | BombardmentModelTests | VFXFinal · WP-13B · contrato v1 |
| `Ex04_TrazadorasPlayTests.cs` | 272 | Ex04_TrazadorasPlayTests | VFXFinal · A9 · contrato v1 |
| `ShTr02_VidrioRotoView.cs` | 272 | ShTr02_VidrioRotoView, Pane, ShTr02_VidrioRotoMath | VFXFinal · A4 · contrato v1 |
| `LevelEffectTable.cs` | 269 | LevelEffectTable | VFXFinal · WP-25 · contrato v2-SP |
| `ViewPoolTests.cs` | 269 | ViewPoolTests, PooledProbe | VFXFinal · WP-14 · contrato v1 |
| `LogroShowcaseTests.cs` | 267 | LogroShowcaseTests, Seed | VFXFinal · WP-27 · contrato v2-SP |
| `ShOp01_DegradacionPlayTests.cs` | 267 | ShOp01_DegradacionPlayTests | VFXFinal · A1 · contrato v1 |
| `ShEl04_DistorsionCalorPlayTests.cs` | 266 | ShEl04_DistorsionCalorPlayTests | VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): tablero de 24 franjas como la estación |
| `Ec04_MuerteSoldadoTests.cs` | 264 | Ec04_MuerteSoldadoTests | VFXFinal · A2 · contrato v1 |
| `BallisticsModelTests.cs` | 263 | BallisticsModelTests | VFXFinal · WP-13B · contrato v1 |
| `Ps03_FuegoChispasPlayTests.cs` | 263 | Ps03_FuegoChispasPlayTests | VFXFinal · A7 · contrato v1 |
| `ShOp04_SangreEscurridaView.cs` | 262 | ShOp04_SangreEscurridaView, Target | VFXFinal · A2 · contrato v1 |
| `Scheduler.cs` | 261 | Scheduler, Call | VFXFinal · WP-10 · contrato v1 |
| `ShEl02_BrasasView.cs` | 261 | ShEl02_BrasasView, TargetState, ShEl02_BrasasCooling | VFXFinal · A1 · contrato v1 |
| `Ps03_FuegoChispasController.cs` | 260 | Ps03_FuegoChispasControllerSettings, Ps03_FuegoChispasController, FireState | VFXFinal · A7 · contrato v1 |
| `HitAttributionModelTests.cs` | 260 | HitAttributionModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Pp01_ShockExplosionView.cs` | 260 | Pp01_ShockExplosionView | VFXFinal · A5 · contrato v1 |
| `TourPath.cs` | 259 | TourStop, TourPath, Waypoint | VFXFinal · WP-18 · contrato v1 |
| `ShowcaseSmokeTests.cs` | 258 | ShowcaseSmokeTests | VFXFinal · WP-18 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro) |
| `SpOutlineLinker.cs` | 256 | SpOutlineLinker, Entry | VFXFinal · WP-25 · contrato v2-SP |
| `Wp22PlayRig.cs` | 256 | Wp22PlayRig | VFXFinal · WP-22 · contrato v2-SP |
| `Pp01_ShockExplosionPlayTests.cs` | 256 | Pp01_ShockExplosionPlayTests | VFXFinal · A5 · contrato v1 |
| `ShOp03_CarbonizacionPlayTests.cs` | 255 | ShOp03_CarbonizacionPlayTests | / <summary> / SH-OP-03 · vista aislada (plan 6.3): prefab de vista generado + panel M_Muro_Panel con el material del pan… |
| `BombardmentModel.cs` | 253 | BombardmentSettings, BombardmentModel, Shell | VFXFinal · WP-13B · contrato v1 |
| `Ec04_MuerteSoldadoPlayTests.cs` | 253 | Ec04_MuerteSoldadoPlayTests | VFXFinal · A2 · contrato v1 |
| `MaterialDriver.cs` | 253 | MaterialDriver, Kind, Property | VFXFinal · WP-14 · contrato v1 |
| `BloodPoolDecalView.cs` | 253 | BloodPoolDecalView | VFXFinal · A2 · contrato v1 |
| `Lg10_VictoriaPlayTests.cs` | 251 | Lg10_VictoriaPlayTests | VFXFinal · WP-24 · contrato v2-SP |
| `LogroStationsPlayTests.cs` | 251 | LogroStationsPlayTests, CueCounter | VFXFinal · WP-27 · contrato v2-SP |
| `CameraShakeReceiver.cs` | 251 | CameraShakeReceiver, Shake | VFXFinal · WP-14 · contrato v1 |
| `Ex06_ClimaPlayTests.cs` | 250 | Ex06_ClimaPlayTests | VFXFinal · A7 · contrato v1 |
| `DegradationGovernorTests.cs` | 249 | DegradationGovernorTests | VFXFinal · WP-29 · contrato v2-SP |
| `SettingsCueScalersTests.cs` | 247 | SettingsCueScalersTests | VFXFinal · WP-14 · contrato v2-SP |
| `CombustionMirrorModel.cs` | 246 | CombustionMirrorModel, FireState, Fire | VFXFinal · WP-11 · contrato v2-SP |
| `WeatherModel.cs` | 245 | WeatherSettings, WeatherModel | VFXFinal · WP-13B · contrato v1 |
| `FirePoolQuadView.cs` | 245 | FirePoolQuadView | VFXFinal · A9 · contrato v1 |
| `ShEl01_OutlinePlayTests.cs` | 244 | ShEl01_OutlinePlayTests | VFXFinal · WP-P2 · contrato v2-SP · origen A8 (contrato v1) |
| `TracerStreakView.cs` | 244 | TracerStreakView | VFXFinal · A9 · contrato v1 |
| `FlameCardView.cs` | 244 | FlameCardView | VFXFinal · A3 · contrato v1 |
| `Ex01_HumoBengalaPlayTests.cs` | 243 | Ex01_HumoBengalaPlayTests | / <summary> / EX-01 aislado: el prefab de vista generado (<c>Prefabs/Views/Ex01_HumoBengalaView.prefab</c>) en el origen… |
| `Ex05_CrateresPlayTests.cs` | 243 | Ex05_CrateresPlayTests | / <summary> / EX-05 · Cráteres del bombardeo, vista aislada (plan 6.3 + ficha 28): prefab del cráter, neutro sin cues, c… |
| `ShOp03_CarbonizacionView.cs` | 242 | ShOp03_CarbonizacionView, TargetState, Ramp | VFXFinal · A1 · contrato v1 |
| `SpVariantGraphTests.cs` | 240 | SpVariantGraphTests | VFXFinal · WP-25b · contrato v2-SP |
| `ShTr03_LlamasPlayTests.cs` | 239 | ShTr03_LlamasPlayTests | / <summary> / SH-TR-03 aislado: el prefab de vista generado (<c>Prefabs/Views/ShTr03_LlamasView.prefab</c>) con su pool … |
| `ShEl03_DisolucionPlayTests.cs` | 238 | ShEl03_DisolucionPlayTests | / <summary> / SH-EL-03 aislado (plan 6.3): el prefab de vista generado, dirigido a un "cuerpo" de dos piezas (cápsula y … |
| `Lg06_ObjetivoCumplidoController.cs` | 236 | Lg06_ObjetivoCumplidoController | VFXFinal · WP-22 · contrato v2-SP |
| `SettingsRepositoryTests.cs` | 236 | SettingsRepositoryTests | VFXFinal · WP-14 · contrato v2-SP |
| `Lg08_MisionCumplidaViewConfig.cs` | 235 | Lg08_MisionCumplidaViewConfig | VFXFinal · WP-24 · contrato v2-SP |
| `SpMaterialSwapper.cs` | 235 | SpMaterialSwapper, Swap | VFXFinal · WP-13 · contrato v2-SP |
| `VitalsModel.cs` | 235 | VitalsSettings, VitalsModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `WeatherModelTests.cs` | 234 | WeatherModelTests | VFXFinal · WP-13B · contrato v1 |
| `Lg01_MarcadorImpactoView.cs` | 234 | Lg01_MarcadorImpactoView | VFXFinal · WP-20 · contrato v2-SP |
| `ShTr04_CharcoSangreController.cs` | 228 | ShTr04_CharcoSangreControllerSettings, ShTr04_CharcoSangreController, Pool | VFXFinal · A2 · contrato v1 |
| `WindModelTests.cs` | 228 | WindModelTests | VFXFinal · WP-13B · contrato v1 |
| `SettingsDataTests.cs` | 227 | SettingsDataTests | VFXFinal · WP-14 · contrato v2-SP |
| `SpFrameSampler.cs` | 225 | SpFrameSampler | VFXFinal · WP-29 · contrato v2-SP |
| `Ps01_ExplosionBombardeoPlayTests.cs` | 224 | Ps01_ExplosionBombardeoPlayTests | / <summary> / PS-01 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps01_ExplosionBombardeoView.prefab</c>, direc… |
| `ShEl04_DistorsionCalorController.cs` | 223 | ShEl04_DistorsionCalorControllerSettings, ShEl04_DistorsionCalorController, Source | VFXFinal · A3 · contrato v1 |
| `GameInstallersTests.cs` | 223 | GameInstallersTests | VFXFinal · WP-11 · contrato v2-SP |
| `ShTr02_VidrioRotoPlayTests.cs` | 222 | ShTr02_VidrioRotoPlayTests | VFXFinal · A4 · contrato v1 |
| `Lg08Lg10_PlaySupport.cs` | 221 | Lg08Lg10_PlayScope | VFXFinal · WP-24 · contrato v2-SP |
| `SettingsServiceOptions.cs` | 218 | SettingsServiceOptions | VFXFinal · WP-26 · contrato v2-SP |
| `ScopeBuilder.cs` | 217 | ScopeBuilder | VFXFinal · WP-15 · contrato v1 · compuerta por efecto: WP-10 · contrato v2-SP |
| `SpDressingCorpses.cs` | 217 | SpDressingCorpses, Body, Falling | VFXFinal · auditoría 25/12 (SH-EL-03) |
| `Ex02_PropagacionFuegoPlayTests.cs` | 217 | Ex02_PropagacionFuegoPlayTests | VFXFinal · A3 · contrato v1 |
| `SpBridgeBootstrap.cs` | 216 | SpBridgeBootstrap | VFXFinal · WP-13 · contrato v2-SP |
| `Lg08_MisionCumplidaPlayTests.cs` | 213 | Lg08_MisionCumplidaPlayTests | VFXFinal · WP-24 · contrato v2-SP |
| `CaptureRig.cs` | 213 | CaptureRig | VFXFinal · WP-14 · contrato v1 · WP-P4: renderer de efectos resuelto por nombre |
| `Ps01_ExplosionBombardeoViewConfig.cs` | 212 | Ps01_KindProfile, Ps01_ExplosionBombardeoViewConfig | VFXFinal · A6 · contrato v1 |
| `SettingsValidator.cs` | 212 | SettingsValidator | VFXFinal · WP-14 · contrato v2-SP |
| `ScopeBuilderGateTests.cs` | 212 | ScopeBuilderGateTests, RecordingInstaller, MapTuning | VFXFinal · WP-10 · contrato v2-SP |
| `Ps03_FuegoChispasView.cs` | 212 | Ps03_FuegoChispasView | VFXFinal · A7 · contrato v1 |
| `Lg08_MisionCumplidaController.cs` | 211 | Lg08_MisionCumplidaController | VFXFinal · WP-24 · contrato v2-SP |
| `Lg07_RecogerItemView.cs` | 211 | Lg07_RecogerItemView, Active | VFXFinal · WP-23 · contrato v2-SP |
| `OutlineModel.cs` | 210 | OutlineSettings, OutlineModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `WindModel.cs` | 210 | WindSettings, WindModel | VFXFinal · WP-13B · contrato v1 |
| `GrenadeMirrorModel.cs` | 209 | GrenadeMirrorModel, Track | VFXFinal · WP-11 · contrato v2-SP |
| `EnvironmentHitCorrelator.cs` | 207 | EnvironmentHitCorrelator | VFXFinal · WP-12 · contrato v2-SP |
| `SpBridgeParts.cs` | 206 | SpBridgeParts | VFXFinal · WP-13 · contrato v2-SP |
| `ShowcaseCameraRig.cs` | 206 | ShowcaseCameraRig | VFXFinal · WP-18 · contrato v1 |
| `ShOp02_TerrenoBosqueView.cs` | 206 | ShOp02_TerrenoBosqueView, Ramp | VFXFinal · A1 · contrato v1 |
| `Lg07_HologramaView.cs` | 206 | Lg07_HologramaView | VFXFinal · WP-23 · contrato v2-SP |
| `GrenadeMirrorModelTests.cs` | 205 | GrenadeMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineTargetView.cs` | 205 | OutlineTargetView, Entry | VFXFinal · A8 · contrato v1 |
| `Ec01_BombardeoAereoController.cs` | 203 | Ec01_BombardeoAereoControllerSettings, Ec01_BombardeoAereoController, PendingMarker | VFXFinal · A8 · contrato v1 |
| `Lg01_MarcadorImpactoPlayTests.cs` | 203 | Lg01_MarcadorImpactoPlayTests, Lg01OffTuning | VFXFinal · WP-20 · contrato v2-SP |
| `ExplosionModelTests.cs` | 202 | ExplosionModelTests | VFXFinal · WP-13B · contrato v1 |
| `OutlineMaskPass.cs` | 201 | OutlineMaskPass, FrameMask, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `ShOp04_SangreEscurridaPlayTests.cs` | 201 | ShOp04_SangreEscurridaPlayTests | VFXFinal · A2 · contrato v1 |
| `PerfConsolidation.cs` | 198 | PerfConsolidation | VFXFinal · WP-29 · contrato v2-SP |
| `Ps04_SalpicaduraSangrePlayTests.cs` | 198 | Ps04_SalpicaduraSangrePlayTests | / <summary> / PS-04 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps04_SalpicaduraSangreView.prefab</c>, direct… |
| `Lg05MultibajaPlan.cs` | 198 | Lg05TrailState, Lg05TrailTuning, Lg05MultibajaPlan | VFXFinal · WP-21 · contrato v2-SP |
| `SpRootFactory.cs` | 197 | SpRootFactory | VFXFinal · WP-13 · contrato v2-SP |
| `Ec04_SoldierPoseSet.cs` | 196 | Ec04_JointPose, Ec04_SoldierPoseSet, Ec04_PoseMath | VFXFinal · A2 · contrato v1 |
| `FichaLayoutTests.cs` | 196 | FichaLayoutTests | VFXFinal · INT-5 · ola 5 · WP-27: banda de la categoría Logro |
| `CombustionMirrorModelTests.cs` | 196 | CombustionMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Pp02_AtmosferaGuerraController.cs` | 195 | Pp02_AtmosferaGuerraControllerSettings, Pp02_AtmosferaGuerraController | VFXFinal · A5 · contrato v1 |
| `SpBridgeHost.cs` | 195 | SpBridgeHost | VFXFinal · WP-13 · contrato v2-SP |
| `MeshForgeTests.cs` | 195 | MeshForgeTests | VFXFinal · WP-16c · contrato v1 Tests de la forja con Unity: las mallas de verdad (UnityEngine.Mesh) salen válidas y con… |
| `SettingsJsonTests.cs` | 195 | SettingsJsonTests | VFXFinal · WP-14 · contrato v2-SP |
| `Ex06_ClimaController.cs` | 194 | Ex06_ClimaControllerSettings, Ex06_ClimaController | VFXFinal · A7 · contrato v1 |
| `SpCursadaShowcase.cs` | 194 | SpCursadaShowcase | VFXFinal · cursada dentro del juego (G-D) · controlador de los puestos en la Operación · contrato v2-SP |
| `Lg08Lg10_TestSupport.cs` | 194 | Lg08Lg10_FakeTuning, Lg08Lg10_Ports, Lg08Lg10_CueLog | VFXFinal · WP-24 · contrato v2-SP |
| `Lg09_MedallaLogroPlayTests.cs` | 193 | Lg09_MedallaLogroPlayTests | VFXFinal · WP-23 · contrato v2-SP |
| `HeatHazeQuadView.cs` | 193 | HeatHazeQuadView | / <summary> / Un cuadro de distorsión del pool de SH-EL-04 (<c>M_Quad</c> con el material de refracción; un / <see cref=… |
| `ShTr03_LlamasView.cs` | 193 | ShTr03_LlamasView, Slot | / <summary> / SH-TR-03 · Llamas. Escucha <see cref="FlameCue"/> (una llama = un id) y <see cref="WindCue"/>: alquila una… |
| `SpWorldPorts.cs` | 192 | SpWorldPorts | VFXFinal · WP-13 · contrato v2-SP |
| `SoundBankPlanTests.cs` | 191 | SoundBankPlanTests | VFXFinal · WP-15 · contrato v2-SP |
| `OptionsCatalog.cs` | 190 | OptionsCatalog | VFXFinal · WP-26 · contrato v2-SP |
| `Ec02_GranadaIncendiariaScenario.cs` | 190 | Ec02_GranadaIncendiariaScenario, FlammableSpec | VFXFinal · A9 · contrato v1 |
| `Ex05_CrateresView.cs` | 190 | Ex05_CrateresView | VFXFinal · A7 · contrato v1 |
| `DegradationGovernor.cs` | 189 | DegradationGovernor | VFXFinal · WP-29 · contrato v2-SP |
| `WiperPendulum.cs` | 188 | WiperPendulum | VFXFinal · WP-28 · portado de la cursada (Assets/E_VFX/Shaders/Transparentes/Cristal/WiperPendulum.cs, DV_C4_Juego origi… |
| `CursadaAssetsTests.cs` | 188 | CursadaAssetsTests | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `Scope.cs` | 188 | Scope | VFXFinal · WP-15 · contrato v1 |
| `SpAudioSink.cs` | 188 | SpAudioSink, LoopVoice | VFXFinal · WP-15 · contrato v2-SP |
| `OptionRowIds.cs` | 187 | OptionRowIds | VFXFinal · WP-26 · contrato v2-SP |
| `TimelineScenario.cs` | 187 | TimelineScenario, TimedAction | VFXFinal · WP-18 · contrato v1 |
| `Lg03_Lg05_PlayRig.cs` | 187 | Lg0305PlayRig | VFXFinal · WP-21 · contrato v2-SP |
| `Ec03_DestruccionEtapasController.cs` | 186 | Ec03_DestruccionEtapasControllerSettings, Ec03_DestruccionEtapasController, Tracked | VFXFinal · A4 · contrato v1 |
| `OptionsPanelSandbox.cs` | 186 | OptionsPanelSandbox | VFXFinal · WP-26 · contrato v2-SP |
| `SpDestructibleAdapter.cs` | 186 | SpDestructibleAdapter, Pending | VFXFinal · WP-13 · contrato v2-SP |
| `BulletHoleView.cs` | 186 | BulletHoleView | VFXFinal · A6 · contrato v1 |
| `SpPauseButtonPlacer.cs` | 185 | SpPauseButtonPlacer | VFXFinal · WP-26 · contrato v2-SP |
| `PerformanceBudgetEvaluatorTests.cs` | 185 | PerformanceBudgetEvaluatorTests | VFXFinal · WP-29 · contrato v2-SP |
| `Lg09_MedallaLogroController.cs` | 184 | Lg09_MedallaLogroControllerSettings, Lg09_MedallaLogroController | VFXFinal · WP-23 · contrato v2-SP |
| `SpEffectsPanelHost.cs` | 182 | SpEffectsPanelHost | VFXFinal · WP-26 · contrato v2-SP |
| `FichaTests.cs` | 182 | FichaTests | VFXFinal · WP-18 · contrato v1 |
| `OutlineTargetTracker.cs` | 180 | OutlineTargetTracker, Scored, ScoreComparer | VFXFinal · WP-13 · contrato v2-SP |
| `MetricsArguments.cs` | 179 | MetricsArguments | VFXFinal · WP-29 · contrato v2-SP |
| `RandomTests.cs` | 179 | RandomTests | VFXFinal · WP-10 · contrato v1 |
| `Lg03BajaPlan.cs` | 179 | Lg03BajaFrame, Lg03BajaTuning, Lg03BajaPlan | VFXFinal · WP-21 · contrato v2-SP |
| `Lg04_RachaBajasController.cs` | 178 | Lg04_RachaBajasController | VFXFinal · WP-22 · contrato v2-SP |
| `StreakMirrorModelTests.cs` | 178 | StreakMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Lg02_DestelloCabezaPlayTests.cs` | 178 | Lg02_DestelloCabezaPlayTests | VFXFinal · WP-20 · contrato v2-SP |
| `SpAreaFireProbe.cs` | 177 | SpAreaFireProbe, Area, Catching | VFXFinal · WP-13 · contrato v2-SP |
| `ShOp04_SangreEscurridaController.cs` | 176 | ShOp04_SangreEscurridaControllerSettings, ShOp04_SangreEscurridaController | VFXFinal · A2 · contrato v1 |
| `ExplosionDeduper.cs` | 175 | ExplosionDeduper | VFXFinal · WP-12 · contrato v2-SP |
| `SurfaceClassifierTests.cs` | 174 | SurfaceClassifierTests | VFXFinal · WP-12 · contrato v2-SP |
| `ExplosionModel.cs` | 173 | ExplosionSettings, ExplosionModel | VFXFinal · WP-13B · contrato v1 |
| `ShOp01_DegradacionController.cs` | 171 | ShOp01_DegradacionControllerSettings, ShOp01_DegradacionController, Shown | VFXFinal · A1 · contrato v1 |
| `GameSoundController.cs` | 170 | SegmentAmbience, GameSoundSettings, GameSoundController | VFXFinal · WP-15 · contrato v2-SP |
| `Ex02_PropagacionFuegoScenario.cs` | 170 | Ex02_PropagacionFuegoScenario, NodeKind | VFXFinal · A3 · contrato v1 |
| `SoundView.cs` | 170 | SoundView, Voice | VFXFinal · WP-14 · contrato v1 |
| `GroundMarkerView.cs` | 170 | GroundMarkerView | VFXFinal · A8 · contrato v1 |
| `ExplosionDeduperTests.cs` | 169 | ExplosionDeduperTests | VFXFinal · WP-12 · contrato v2-SP |
| `Pp03_VinetaDanoController.cs` | 167 | Pp03_VinetaDanoControllerSettings, Pp03_VinetaDanoController | VFXFinal · A5 · contrato v1 |
| `Ps02_EscombrosViewConfig.cs` | 166 | Ps02_EscombrosViewConfig | VFXFinal · A4 · contrato v1 |
| `MaterialDriverTests.cs` | 166 | MaterialDriverTests | VFXFinal · WP-14 · contrato v1 |
| `Lg07_RecogerItemPlayTests.cs` | 165 | Lg07_RecogerItemPlayTests | VFXFinal · WP-23 · contrato v2-SP |
| `OutlineStyleConfig.cs` | 164 | OutlineStyleConfig | VFXFinal · A8 · contrato v1 |
| `SpSurfaceLookup.cs` | 164 | SpSurfaceLookup, Names | VFXFinal · WP-13 · contrato v2-SP |
| `EffectInstallerAssetGateTests.cs` | 163 | EffectInstallerAssetGateTests, FakeEffectAsset, FakeModelAsset | VFXFinal · WP-10 · contrato v2-SP |
| `SpEffectPreview.cs` | 162 | SpEffectPreview, Recipe | VFXFinal · WP-26 · contrato v2-SP |
| `SpGrenadeAdapter.cs` | 161 | SpGrenadeAdapter, Track | VFXFinal · WP-13 · contrato v2-SP |
| `Lg02_BurstPlan.cs` | 161 | Lg02_BurstPlan, Lg02_BurstTuning, Lg02_BurstMath | VFXFinal · WP-20 · contrato v2-SP |
| `ScenePlan.cs` | 160 | ScenePlan | VFXFinal · WP-25 · contrato v2-SP |
| `Lg07_RecogerItemMath.cs` | 160 | Lg07_RecogerItemMath | VFXFinal · WP-23 · contrato v2-SP |
| `Lg10_VictoriaController.cs` | 160 | Lg10_VictoriaController | VFXFinal · WP-24 · contrato v2-SP |
| `SpCombatAdapter.cs` | 160 | SpCombatAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SignalSmokeModel.cs` | 160 | SignalSmokeSettings, SignalSmokeModel, Flare | VFXFinal · WP-13A · contrato v1 |
| `DegradedEffectTuningTests.cs` | 160 | DegradedEffectTuningTests, FixedTuning | VFXFinal · WP-29 · contrato v2-SP |
| `SpVariantContractTests.cs` | 160 | SpVariantContractTests | VFXFinal · WP-25b · contrato v2-SP |
| `Ex04_TrazadorasView.cs` | 160 | Ex04_TrazadorasView | VFXFinal · A9 · contrato v1 |
| `Lg07Lg09_PlaySupport.cs` | 158 | Lg07Lg09_PlayScope | VFXFinal · WP-23 · contrato v2-SP |
| `ModelRig.cs` | 157 | ModelRig | VFXFinal · WP-11 · contrato v2-SP |
| `Lg10_VictoriaMath.cs` | 156 | Lg10_VictoriaMath | VFXFinal · WP-24 · contrato v2-SP |
| `BallisticsModel.cs` | 156 | BallisticsMode, BallisticsSettings, BallisticsModel | VFXFinal · WP-13B · contrato v1 |
| `Lg03_BajaConfirmadaPlayTests.cs` | 155 | Lg03_BajaConfirmadaPlayTests | VFXFinal · WP-21 · contrato v2-SP |
| `Lg05MultibajaController.cs` | 154 | Lg05MultibajaController | VFXFinal · WP-21 · contrato v2-SP |
| `PerfReportTests.cs` | 153 | PerfReportTests | VFXFinal · WP-29 · contrato v2-SP |
| `ViewScope.cs` | 153 | ViewScope | VFXFinal · WP-14 · contrato v1 |
| `MannequinRig.cs` | 153 | MannequinRig | VFXFinal · A2 · contrato v1 |
| `Lg01_MarkerStyle.cs` | 151 | Lg01_MarkerTuning, Lg01_MarkerStyle | VFXFinal · WP-20 · contrato v2-SP |
| `StreakMirrorModel.cs` | 150 | StreakMirrorModel | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorModelTests.cs` | 150 | DestructibleMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `CursadaControllerTests.cs` | 149 | CursadaControllerTests, RecordingOutput | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `QualityQuotaTableTests.cs` | 148 | QualityQuotaTableTests | VFXFinal · WP-29 · contrato v2-SP |
| `Ex02_PropagacionFuegoView.cs` | 147 | Ex02_PropagacionFuegoView, Slot | VFXFinal · A3 · contrato v1 |
| `SurfaceClassifier.cs` | 146 | SurfaceClassifier | VFXFinal · WP-12 · contrato v2-SP |
| `LevelSegmentModelTests.cs` | 146 | LevelSegmentModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineBudgetTopKTests.cs` | 146 | OutlineBudgetTopKTests | VFXFinal · WP-29 · contrato v2-SP |
| `FakeOptionsView.cs` | 146 | FakeOptionsView, FakeEffectPreview | VFXFinal · WP-26 · contrato v2-SP |
| `TestScope.cs` | 146 | TestScope | VFXFinal · WP-14 · contrato v1 |
| `SpCameraBinder.cs` | 145 | SpCameraBinder | VFXFinal · WP-13 · contrato v2-SP |
| `DestructibleMirrorModel.cs` | 144 | DestructibleMirrorModel, Entry | VFXFinal · WP-11 · contrato v2-SP |
| `Ex03_ImpactProfile.cs` | 143 | Ex03_ImpactProfile | VFXFinal · A6 · contrato v1 |
| `SpBallisticsAdapter.cs` | 143 | SpBallisticsAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpPortsProvider.cs` | 143 | SpPortsProvider | VFXFinal · WP-13 · contrato v2-SP |
| `Ps04_SalpicaduraSangreController.cs` | 142 | Ps04_SalpicaduraSangreControllerSettings, Ps04_SalpicaduraSangreController | VFXFinal · A6 · contrato v1 |
| `OutlineFrameData.cs` | 142 | OutlineFrameData | VFXFinal · WP-17 · contrato v1 |
| `OutlineHiddenFillPass.cs` | 141 | OutlineHiddenFillPass, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `CameraShaderGlobalsTests.cs` | 140 | CameraShaderGlobalsTests | VFXFinal · WP-14 · contrato v1 |
| `Ps02_EscombrosController.cs` | 139 | Ps02_EscombrosControllerSettings, Ps02_EscombrosController | VFXFinal · A4 · contrato v1 |
| `InputSystemInputSource.cs` | 139 | InputSystemInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `Lg05_MultibajaPlayTests.cs` | 139 | Lg05_MultibajaPlayTests | VFXFinal · WP-21 · contrato v2-SP |
| `ExplosionMirrorModelTests.cs` | 138 | ExplosionMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `ShTr04_CharcoSangreView.cs` | 138 | ShTr04_CharcoSangreView | / <summary> / SH-TR-04: charcos de sangre. Vista de conjunto: precalienta el pool de <see cref="BloodPoolDecalView"/> (t… |
| `ShOp03_CarbonizacionController.cs` | 137 | ShOp03_CarbonizacionControllerSettings, ShOp03_CarbonizacionController, Shown | VFXFinal · A1 · contrato v1 |
| `SpInstanceHooks.cs` | 136 | SpInstanceHooks | VFXFinal · WP-13 · contrato v2-SP |
| `ExplosionMirrorModel.cs` | 136 | ExplosionMirrorModel, Recent | VFXFinal · WP-11 · contrato v2-SP |
| `ShEl04_DistorsionCalorView.cs` | 136 | ShEl04_DistorsionCalorView, Slot | / <summary> / SH-EL-04 · Distorsión de calor. Escucha <see cref="HeatHazeCue"/> (una fuente = un SourceId): alquila un /… |
| `Lg07_RecogerItemViewConfig.cs` | 135 | Lg07_RecogerItemViewConfig | VFXFinal · WP-23 · contrato v2-SP |
| `ShTr02_VidrioRotoController.cs` | 135 | ShTr02_VidrioRotoControllerSettings, ShTr02_VidrioRotoController | VFXFinal · A4 · contrato v1 |
| `PerformanceBudgetEvaluator.cs` | 135 | PerformanceBudgetEvaluator | VFXFinal · WP-29 · contrato v2-SP |
| `OutlineBudgetTopK.cs` | 135 | OutlineBudgetTopK | VFXFinal · WP-29 · contrato v2-SP |
| `Lg07_RecogerItemController.cs` | 134 | Lg07_RecogerItemControllerSettings, Lg07_RecogerItemController | VFXFinal · WP-23 · contrato v2-SP |
| `PhaseTracker.cs` | 133 | PhaseTracker | VFXFinal · WP-12 · contrato v2-SP |
| `FileSettingsStorage.cs` | 133 | FileSettingsStorage | VFXFinal · WP-14 · contrato v2-SP |
| `CueViewBehaviour.cs` | 133 | CueViewBehaviour | VFXFinal · WP-14 · contrato v1 |
| `PickupModel.cs` | 132 | PickupModel, Recent | VFXFinal · WP-11 · contrato v2-SP |
| `SpDressingMeshes.cs` | 131 | SpDressingMeshes | VFXFinal · auditoría 25/12 |
| `SpPickupOutlineProbe.cs` | 131 | SpPickupOutlineProbe | VFXFinal · WP-25 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoViewConfig.cs` | 130 | Lg06_ObjetivoCumplidoViewConfig | VFXFinal · WP-22 · contrato v2-SP |
| `Ps01_ExplosionBombardeoController.cs` | 130 | Ps01_ExplosionBombardeoControllerSettings, Ps01_ExplosionBombardeoController | VFXFinal · A6 · contrato v1 |
| `OutlineMarkPass.cs` | 130 | OutlineMarkPass, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `Lg09_AchievementRecipes.cs` | 130 | Lg09_AchievementRecipes | VFXFinal · WP-23 · contrato v2-SP |
| `AudioTestKit.cs` | 130 | FakeAudioSink, Shot, Loop | VFXFinal · WP-15 · contrato v2-SP |
| `ImageProbeTests.cs` | 130 | ImageProbeTests | VFXFinal · WP-14 · contrato v1 |
| `OptionsUi.cs` | 129 | OptionsUi | VFXFinal · WP-26 · contrato v2-SP |
| `SpRegistrationAdapter.cs` | 129 | SpRegistrationAdapter | VFXFinal · WP-25 · contrato v2-SP |
| `ShTr01_VegetacionVientoController.cs` | 128 | ShTr01_VegetacionVientoControllerSettings, ShTr01_VegetacionVientoController | VFXFinal · A3 · contrato v1 |
| `ShowcaseHelpPanel.cs` | 128 | ShowcaseHelpPanel | VFXFinal · WP-18 · contrato v1 · WP-27: ayuda de las filas 1 a 9 |
| `PickupModelTests.cs` | 128 | PickupModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `SurfaceRuleTable.cs` | 127 | SurfaceRuleTable | VFXFinal · WP-12 · contrato v2-SP |
| `FichaText.cs` | 127 | FichaText | VFXFinal · WP-12 · contrato v1 · CategoryLabel y ControlLabel: WP-10 · contrato v2-SP |
| `EffectCostTable.cs` | 127 | EffectCostTable | VFXFinal · WP-29 · contrato v2-SP |
| `MetricsRouteLogicTests.cs` | 127 | MetricsRouteLogicTests | VFXFinal · WP-29 · contrato v2-SP |
| `Ex06_ClimaViewConfig.cs` | 126 | Ex06_ClimaViewConfig | VFXFinal · A7 · contrato v1 |
| `Lg03_Lg05_TestKit.cs` | 126 | Lg0305Tuning, Lg0305Ports, Lg0305CodeInstaller | VFXFinal · WP-21 · contrato v2-SP |
| `LevelEffectTableTests.cs` | 126 | LevelEffectTableTests | VFXFinal · WP-25 · contrato v2-SP |
| `Pp01_ShockExplosionController.cs` | 125 | Pp01_ShockExplosionControllerSettings, Pp01_ShockExplosionController | VFXFinal · A5 · contrato v1 |
| `FactLog.cs` | 125 | FactLog | VFXFinal · WP-11 · contrato v2-SP |
| `SpExplosionAdapter.cs` | 124 | SpExplosionAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpFireWatch.cs` | 124 | SpFireWatch | VFXFinal · WP-13 · contrato v2-SP |
| `SpIntegrationSwitch.cs` | 124 | SpIntegrationSwitch | VFXFinal · WP-13 · contrato v2-SP |
| `Ex03_ImpactosBalaScenario.cs` | 124 | Ex03_ImpactosBalaScenario | VFXFinal · A6 · contrato v1 |
| `Lg10_VictoriaControllerSettings.cs` | 123 | Lg10_VictoriaControllerSettings | VFXFinal · WP-24 · contrato v2-SP |
| `SettingsRepository.cs` | 123 | LoadStatus, SettingsRepository | VFXFinal · WP-14 · contrato v2-SP |
| `Ex05_CrateresViewConfig.cs` | 121 | CraterSurfaceTint, Ex05_CrateresViewConfig | VFXFinal · A7 · contrato v1 |
| `SpBridgeExtensions.cs` | 121 | SpBridgeExtensions | VFXFinal · WP-25 · contrato v2-SP |
| `QualityQuotas.cs` | 121 | QualityQuotas | VFXFinal · WP-29 · contrato v2-SP |
| `SpPauseMenuHook.cs` | 120 | SpPauseMenuHook | VFXFinal · WP-26 · contrato v2-SP |
| `Lg08Lg10_GraphTests.cs` | 120 | Lg08Lg10_GraphTests | VFXFinal · WP-24 · contrato v2-SP |
| `SoundTable.cs` | 119 | SoundEntry, SoundTable | VFXFinal · WP-14 · contrato v1 |
| `OptionRow.cs` | 119 | OptionRow | VFXFinal · WP-26 · contrato v2-SP |
| `ExplosionLightView.cs` | 119 | ExplosionLightView | VFXFinal · A6 · contrato v1 |
| `SoundCueController.cs` | 118 | SoundCueControllerSettings, SoundCueController | VFXFinal · WP-15 · contrato v1 |
| `RendererIndexResolver.cs` | 118 | RendererIndexResolver | VFXFinal · WP-P4 · contrato v2-SP |
| `Ec01_BombardeoAereoScenario.cs` | 118 | Ec01_BombardeoAereoScenario | VFXFinal · A8 · contrato v1 |
| `GameSoundControllerTests.cs` | 118 | GameSoundControllerTests | VFXFinal · WP-15 · contrato v2-SP |
| `Lg05_MultibajaViewConfig.cs` | 117 | Lg05_MultibajaViewConfig | VFXFinal · WP-21 · contrato v2-SP |
| `SpGlassPanes.cs` | 117 | SpGlassPanes, Pane | VFXFinal · auditoría 25/12 (SH-TR-02) |
| `Lg10_VictoriaTimeline.cs` | 116 | Lg10_VictoriaTimeline | VFXFinal · WP-24 · contrato v2-SP |
| `SpChargeHooks.cs` | 116 | SpChargeHooks | VFXFinal · WP-13 · contrato v2-SP |
| `SpVfxCounters.cs` | 116 | SpVfxCounters | VFXFinal · WP-29 · contrato v2-SP |
| `ProjectRenderingProfile.cs` | 116 | ProjectRenderingProfile | VFXFinal · WP-P4 · contrato v2-SP |
| `PhaseMap.cs` | 115 | PhaseMap | VFXFinal · WP-12 · contrato v2-SP |
| `OutlineCameraSettings.cs` | 115 | OutlineCameraSettings | VFXFinal · WP-17 · contrato v1 |
| `NameTokenizer.cs` | 113 | NameTokenizer | VFXFinal · WP-12 · contrato v2-SP |
| `ShTr04_CharcoSangreViewConfig.cs` | 113 | ShTr04_CharcoSangreViewConfig, ShTr04_CharcoSangreCurves | VFXFinal · A2 · contrato v1 |
| `ShEl02_BrasasController.cs` | 113 | ShEl02_BrasasControllerSettings, ShEl02_BrasasController | VFXFinal · A1 · contrato v1 |
| `Ec04_MuerteSoldadoScenario.cs` | 113 | Ec04_MuerteSoldadoScenario | VFXFinal · A2 · contrato v1 |
| `SgDslTests.cs` | 113 | SgDslTests | VFXFinal · WP-16 · contrato v1 |
| `StationAnchors.cs` | 112 | StationAnchors | VFXFinal · WP-18 · contrato v1 |
| `Ps03_FuegoChispasViewConfig.cs` | 111 | Ps03_FuegoChispasViewConfig | VFXFinal · A7 · contrato v1 |
| `SpPanelInput.cs` | 111 | SpPanelInput | VFXFinal · WP-26 · contrato v2-SP |
| `VfxDslPlayModeTests.cs` | 111 | VfxDslPlayModeTests | VFXFinal · WP-16 · contrato v1 |
| `EffectRoster.cs` | 110 | EffectRoster | VFXFinal · WP-10 · contrato v2-SP |
| `SpOutlineProbe.cs` | 110 | SpOutlineProbe | VFXFinal · WP-13 · contrato v2-SP |
| `LegacyInputSource.cs` | 110 | LegacyInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `LevelCheckCriteriaTests.cs` | 110 | LevelCheckCriteriaTests | VFXFinal · WP-25 · contrato v2-SP |
| `Ex05_CrateresController.cs` | 109 | Ex05_CrateresControllerSettings, Ex05_CrateresController | VFXFinal · A7 · contrato v1 |
| `SpSettingsHub.cs` | 108 | SpSettingsHub | VFXFinal · WP-13 · contrato v2-SP |
| `AchievementSettings.cs` | 108 | AchievementSettings | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineHaloPass.cs` | 108 | OutlineHaloPass, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `SettingsDefaults.cs` | 108 | SettingsDefaults | VFXFinal · WP-14 · contrato v2-SP |
| `Ec03_DestruccionEtapasScenario.cs` | 108 | Ec03_DestruccionEtapasScenario | VFXFinal · A4 · contrato v1 |
| `ShowcaseCompositionRoot.cs` | 108 | ShowcaseCompositionRoot, ShowcaseLog | VFXFinal · WP-18 · contrato v1 |
| `StationDiagnosticTests.cs` | 108 | StationDiagnosticTests | / <summary> / INT-3 (herramienta de integración, categoría "Diag"): corre una vuelta de cada estación de <c>-vfxStations… |
| `Ps04_SalpicaduraSangreViewConfig.cs` | 107 | Ps04_GroundHeightMode, Ps04_SalpicaduraSangreViewConfig | VFXFinal · A6 · contrato v1 |
| `Lg01_MarcadorImpactoController.cs` | 106 | Lg01_MarcadorImpactoController | VFXFinal · WP-20 · contrato v2-SP |
| `XorShiftRandom.cs` | 106 | XorShiftRandom | VFXFinal · WP-10 · contrato v1 |
| `PrefabSwapRuleSet.cs` | 106 | PrefabSwapRuleSet, Key | VFXFinal · WP-25 · contrato v2-SP |
| `HitAttributionSettings.cs` | 106 | HitAttributionSettings | VFXFinal · WP-11 · contrato v2-SP |
| `ShEl01_OutlineScenario.cs` | 104 | ShEl01_OutlineScenario | VFXFinal · A8 · contrato v1 |
| `SurfaceClassifierCoverageTests.cs` | 104 | SurfaceClassifierCoverageTests | VFXFinal · WP-12 · contrato v2-SP |
| `Lg07Lg09_TestSupport.cs` | 104 | Lg07Lg09_FakeTuning, Lg07Lg09_Ports, Lg07Lg09_CueLog | VFXFinal · WP-23 · contrato v2-SP |
| `Lg03_BajaConfirmadaViewConfig.cs` | 103 | Lg03_BajaConfirmadaViewConfig | VFXFinal · WP-21 · contrato v2-SP |
| `LevelCheckCriteria.cs` | 102 | LevelCheckCriteria | VFXFinal · WP-25 · contrato v2-SP |
| `Ex01_HumoBengalaViewConfig.cs` | 102 | Ex01_HumoBengalaViewConfig | VFXFinal · A6 · contrato v1 |
| `ViewRegistryTests.cs` | 102 | ViewRegistryTests, IItem, Item | VFXFinal · WP-14 · contrato v1 |
| `SettingsMigrator.cs` | 101 | MigrationOutcome, SettingsMigrator | VFXFinal · WP-14 · contrato v2-SP |
| `EffectRosterTests.cs` | 100 | EffectRosterTests | VFXFinal · WP-10 · contrato v2-SP |
| `SoundRule.cs` | 98 | SoundRule | VFXFinal · WP-15 · contrato v2-SP |
| `PrefabSwapRules.cs` | 98 | PrefabSwapRules | VFXFinal · WP-25 · contrato v2-SP |
| `Lg09_MedallaLogroMath.cs` | 98 | Lg09_MedallaLogroMath | VFXFinal · WP-23 · contrato v2-SP |
| `SpBridgeSettings.cs` | 98 | SpBridgeSettings | VFXFinal · WP-13 · contrato v2-SP |
| `CameraShakeView.cs` | 98 | CameraShakeView | VFXFinal · WP-14 · contrato v1 |
| `WindCueController.cs` | 97 | WindCueControllerSettings, WindCueController | VFXFinal · WP-15 · contrato v1 |
| `SpBridgeContext.cs` | 97 | SpBridgeContext | VFXFinal · WP-13 · contrato v2-SP |
| `LevelSegmentModel.cs` | 97 | LevelSegmentModel | VFXFinal · WP-11 · contrato v2-SP |
| `LogroShowcase.cs` | 96 | LogroShowcase | VFXFinal · WP-27 · contrato v2-SP |
| `Lg09_MedallaLogroCatalog.cs` | 95 | Lg09_Emblem, Lg09_MedallaLogroCatalog | VFXFinal · WP-23 · contrato v2-SP |
| `Lg08_MisionCumplidaControllerSettings.cs` | 95 | Lg08_MisionCumplidaControllerSettings | VFXFinal · WP-24 · contrato v2-SP |
| `OptionsPanelModel.cs` | 95 | OptionsPanelModel | VFXFinal · WP-26 · contrato v2-SP |
| `SegmentMapper.cs` | 94 | SegmentMapper | VFXFinal · WP-12 · contrato v2-SP |
| `Ex04_TrazadorasController.cs` | 94 | Ex04_TrazadorasControllerSettings, Ex04_TrazadorasController | VFXFinal · A9 · contrato v1 |
| `SpEntityIds.cs` | 93 | SpEntityIds | VFXFinal · WP-13 · contrato v2-SP |
| `VfxDslTests.cs` | 93 | VfxDslTests | VFXFinal · WP-16 · contrato v1 |
| `ScoreModelTests.cs` | 93 | ScoreModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `FrameStatsCalculatorTests.cs` | 93 | FrameStatsCalculatorTests | VFXFinal · WP-29 · contrato v2-SP |
| `PusherMover.cs` | 93 | PusherMover | VFXFinal · A3 · contrato v1 |
| `Lg08_BannerText.cs` | 92 | Lg08_BannerText | VFXFinal · WP-24 · contrato v2-SP |
| `Lg04_RachaBajasControllerSettings.cs` | 92 | Lg04_RachaBajasControllerSettings | VFXFinal · WP-22 · contrato v2-SP |
| `ScoreModel.cs` | 92 | ScoreModel | VFXFinal · WP-11 · contrato v2-SP |
| `Lg05_MultibajaScenario.cs` | 92 | Lg05_MultibajaScenario | VFXFinal · WP-21 · contrato v2-SP |
| `CameraShakeConfig.cs` | 91 | CameraShakeSettings, CameraShakeConfig | VFXFinal · WP-14 · contrato v1 |
| `ShEl03_DisolucionController.cs` | 91 | ShEl03_DisolucionControllerSettings, ShEl03_DisolucionController | VFXFinal · A2 · contrato v1 |
| `SpMetricsHarness.cs` | 91 | SpMetricsHarness | VFXFinal · WP-29 · contrato v2-SP |
| `SettingsCueScalers.cs` | 91 | SettingsCueScalers | VFXFinal · WP-14 · contrato v2-SP |
| `ShOp01_DegradacionScenario.cs` | 91 | ShOp01_DegradacionScenario | VFXFinal · A1 · contrato v1 |
| `GatedCueBus.cs` | 90 | GatedCueBus | VFXFinal · WP-10 · contrato v2-SP |
| `ShOp04_SangreEscurridaViewConfig.cs` | 90 | ShOp04_SangreEscurridaViewConfig, ShOp04_SangreEscurridaCurves | VFXFinal · A2 · contrato v1 |
| `SpObjectiveAdapter.cs` | 90 | SpObjectiveAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpLevelEffectTuning.cs` | 90 | SpLevelEffectTuning | VFXFinal · WP-25 · contrato v2-SP |
| `LogroSeedScenesTests.cs` | 90 | LogroSeedScenesTests | VFXFinal · WP-25 · contrato v2-SP |
| `SettingsMigratorTests.cs` | 90 | SettingsMigratorTests | VFXFinal · WP-14 · contrato v2-SP |
| `PerfMarkdown.cs` | 89 | PerfMarkdown | VFXFinal · WP-29 · contrato v2-SP |
| `LevelsTestFiles.cs` | 89 | LevelsTestFiles | VFXFinal · WP-25 · contrato v2-SP |
| `QualityQuotaTable.cs` | 88 | QualityQuotaTable | VFXFinal · WP-29 · contrato v2-SP |
| `ShEl03_DisolucionScenario.cs` | 88 | ShEl03_DisolucionScenario | VFXFinal · A2 · contrato v1 |
| `EntityIdMap.cs` | 87 | EntityIdMap | VFXFinal · WP-12 · contrato v2-SP |
| `ShEl01_OutlineController.cs` | 87 | ShEl01_OutlineControllerSettings, ShEl01_OutlineController | VFXFinal · A8 · contrato v1 |
| `Lg09_MedalQueue.cs` | 87 | Lg09_MedalQueue | VFXFinal · WP-23 · contrato v2-SP |
| `SpPerformanceGovernor.cs` | 87 | SpPerformanceGovernor | VFXFinal · WP-29 · contrato v2-SP |
| `SpDressingArtillery.cs` | 87 | SpDressingArtillery | VFXFinal · auditoría 25/12 (EC-01) |
| `FakeInstallContext.cs` | 87 | FakeInstallContext | VFXFinal · WP-11 · contrato v2-SP |
| `Lg04_AuraMath.cs` | 87 | Lg04_AuraMath | VFXFinal · WP-22 · contrato v2-SP |
| `CursadaOutpostTests.cs` | 86 | CursadaOutpostTests | VFXFinal · cursada dentro del juego (G-D) |
| `TramoProfiles.cs` | 86 | TramoProfiles | VFXFinal · WP-25 · contrato v2-SP |
| `LevelEffectProfile.cs` | 86 | LevelEffectProfile | VFXFinal · WP-25 · contrato v2-SP |
| `ShellStreakView.cs` | 86 | ShellStreakView | VFXFinal · A8 · contrato v1 |
| `ShTr01_VegetacionVientoViewConfig.cs` | 85 | ShTr01_VegetacionVientoViewConfig, WindMode | VFXFinal · A3 · contrato v1 |
| `Lg02_DestelloCabezaController.cs` | 85 | Lg02_DestelloCabezaController | VFXFinal · WP-20 · contrato v2-SP |
| `SpGlassAdapter.cs` | 85 | SpGlassAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `Ex04_TrazadorasScenario.cs` | 85 | Ex04_TrazadorasScenario | VFXFinal · A9 · contrato v1 |
| `ScenePlanTests.cs` | 85 | ScenePlanTests | VFXFinal · WP-25 · contrato v2-SP |
| `Lg08_BannerStyle.cs` | 84 | Lg08_BannerStyle | VFXFinal · WP-24 · contrato v2-SP |
| `Ex02_PropagacionFuegoController.cs` | 84 | Ex02_PropagacionFuegoControllerSettings, Ex02_PropagacionFuegoController | VFXFinal · A3 · contrato v1 |
| `Ps01_ExplosionBombardeoScenario.cs` | 84 | Ps01_ExplosionBombardeoScenario | VFXFinal · A6 · contrato v1 |
| `Ec01_BombardeoAereoViewConfig.cs` | 83 | Ec01_BombardeoAereoViewConfig, Ec01_BombardeoAereoMath | VFXFinal · A8 · contrato v1 |
| `Lg02_DestelloCabezaViewConfig.cs` | 83 | Lg02_DestelloCabezaViewConfig | VFXFinal · WP-20 · contrato v2-SP |
| `CueScalerTable.cs` | 83 | CueScalerTable | VFXFinal · WP-10 · contrato v2-SP |
| `SpFireProbe.cs` | 83 | SpFireProbe | VFXFinal · WP-13 · contrato v2-SP |
| `PerfRun.cs` | 83 | PerfRun | VFXFinal · WP-29 · contrato v2-SP |
| `LevelGateTests.cs` | 83 | LevelGateTests | VFXFinal · WP-25 · contrato v2-SP |
| `ViewRegistry.cs` | 83 | ViewRegistry | VFXFinal · WP-14 · contrato v1 |
| `Ex02_PropagacionFuegoViewConfig.cs` | 82 | Ex02_PropagacionFuegoViewConfig | VFXFinal · A3 · contrato v1 |
| `LevelEffectRow.cs` | 81 | LevelEffectRow | VFXFinal · WP-25 · contrato v2-SP |
| `TickRegistry.cs` | 81 | TickRegistry | VFXFinal · WP-15 · contrato v1 |
| `Ps02_DebrisProfile.cs` | 81 | Ps02_DebrisProfile | VFXFinal · A4 · contrato v1 |
| `ShEl03_DisolucionViewConfig.cs` | 81 | ShEl03_DisolucionViewConfig, ShEl03_DisolucionCurves | VFXFinal · A2 · contrato v1 |
| `ObjectivePhaseObserved.cs` | 81 | ObjectivePhaseObserved | VFXFinal · WP-10 · contrato v2-SP |
| `SpCommandPublisher.cs` | 81 | SpCommandPublisher | VFXFinal · WP-13 · contrato v2-SP |
| `PrefabSwapRulesTests.cs` | 81 | PrefabSwapRulesTests | VFXFinal · WP-25 · contrato v2-SP |
| `DamageStageMapper.cs` | 80 | DamageStageMapper | VFXFinal · WP-12 · contrato v2-SP |
| `SegmentMasks.cs` | 80 | SegmentMasks | VFXFinal · WP-25 · contrato v2-SP |
| `Ex03_ImpactosBalaViewConfig.cs` | 80 | Ex03_ImpactosBalaViewConfig | VFXFinal · A6 · contrato v1 |
| `ShowcaseInputMapper.cs` | 80 | ShowcaseInputMapper | VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 (logros) |
| `CursadaPassModelTests.cs` | 79 | CursadaPassModelTests | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `PlannedSound.cs` | 79 | PlannedSound | VFXFinal · WP-15 · contrato v2-SP |
| `SpMissionState.cs` | 79 | SpMissionState | VFXFinal · WP-13 · contrato v2-SP |
| `TramoProfile.cs` | 78 | TramoProfile | VFXFinal · WP-25 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoControllerSettings.cs` | 78 | Lg06_ObjetivoCumplidoControllerSettings | VFXFinal · WP-22 · contrato v2-SP |
| `ShowcaseInput.cs` | 78 | ShowcaseInput | VFXFinal · WP-18 · contrato v1 · WP-P5 contrato v2-SP (Input System) |
| `ShOp04_SangreEscurridaScenario.cs` | 78 | ShOp04_SangreEscurridaScenario | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): segundo disparo a 2,5 s y de 40 |
| `Lg08_MisionCumplidaMath.cs` | 77 | Lg08_MisionCumplidaMath | VFXFinal · WP-24 · contrato v2-SP |
| `SpPhaseProbe.cs` | 77 | SpPhaseProbe | VFXFinal · WP-13 · contrato v2-SP |
| `SpStreakProbe.cs` | 77 | SpStreakProbe | VFXFinal · WP-13 · contrato v2-SP |
| `Lg03_BajaConfirmadaScenario.cs` | 77 | Lg03_BajaConfirmadaScenario | VFXFinal · WP-21 · contrato v2-SP |
| `Lg04_RachaBajasScenario.cs` | 77 | Lg04_RachaBajasScenario | VFXFinal · WP-22 · contrato v2-SP |
| `EffectCatalog.cs` | 76 | EffectCatalog | VFXFinal · WP-12 · contrato v1 · FindByNumber: WP-10 · contrato v2-SP |
| `Lg03BajaController.cs` | 76 | Lg03BajaController | VFXFinal · WP-21 · contrato v2-SP |
| `FrameStatsCalculator.cs` | 75 | FrameStatsCalculator | VFXFinal · WP-29 · contrato v2-SP |
| `Ps02_EscombrosScenario.cs` | 75 | Ps02_EscombrosScenario | VFXFinal · A4 · contrato v1 |
| `TramoProfilesTests.cs` | 75 | TramoProfilesTests | VFXFinal · WP-25 · contrato v2-SP |
| `Lg01_MarcadorImpactoViewConfig.cs` | 74 | Lg01_MarcadorImpactoViewConfig | VFXFinal · WP-20 · contrato v2-SP |
| `LoadSchedule.cs` | 74 | LoadSchedule | VFXFinal · WP-29 · contrato v2-SP |
| `EntityIdMapTests.cs` | 74 | EntityIdMapTests, EqualToEverything | VFXFinal · WP-12 · contrato v2-SP |
| `OcclusionSwapPolicyTests.cs` | 74 | OcclusionSwapPolicyTests | VFXFinal · WP-25 · contrato v2-SP |
| `ViewCameras.cs` | 74 | ViewCameras | VFXFinal · WP-14 · contrato v1 |
| `ControllerBase.cs` | 73 | ControllerBase | VFXFinal · WP-15 · contrato v1 |
| `SpSceneTable.cs` | 73 | SpSceneTable | VFXFinal · WP-13 · contrato v2-SP |
| `CursadaGameInstallers.cs` | 73 | CursadaGameInstallers, SwitchedOutput | VFXFinal · WP-28 · efectos de cursada (U-03) · adaptador al juego (sin asmdef; Assembly-CSharp) |
| `LevelSegmentSettings.cs` | 73 | LevelSegmentSettings | VFXFinal · WP-11 · contrato v2-SP |
| `Lg01_MarcadorImpactoScenario.cs` | 73 | Lg01_MarcadorImpactoScenario | VFXFinal · WP-20 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoScenario.cs` | 73 | Lg06_ObjetivoCumplidoScenario | VFXFinal · WP-22 · contrato v2-SP |
| `Lg09_MedallaLogroScenario.cs` | 73 | Lg09_MedallaLogroScenario | VFXFinal · WP-23 · contrato v2-SP |
| `Ps04_SalpicaduraSangreScenario.cs` | 73 | Ps04_SalpicaduraSangreScenario | VFXFinal · A6 · contrato v1 |
| `Lg06_BeaconMath.cs` | 73 | Lg06_BeaconMath | VFXFinal · WP-22 · contrato v2-SP |
| `ConsignaChecks.cs` | 72 | ConsignaChecks | VFXFinal · WP-12 · contrato v1 |
| `Ex03_ImpactosBalaController.cs` | 72 | Ex03_ImpactosBalaController | VFXFinal · A6 · contrato v1 |
| `SpVisualFuel.cs` | 72 | SpVisualFuel | VFXFinal · Integrador G4 · PED-G3-14: fuentes de combustión VISUAL de la Operación |
| `Lg02_DestelloCabezaScenario.cs` | 72 | Lg02_DestelloCabezaScenario | VFXFinal · WP-20 · contrato v2-SP |
| `PerfTestFiles.cs` | 72 | PerfTestFiles | VFXFinal · WP-29 · contrato v2-SP |
| `Ex01_HumoBengalaController.cs` | 71 | Ex01_HumoBengalaController | VFXFinal · A6 · contrato v1 |
| `SpVehicleAdapter.cs` | 71 | SpVehicleAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `VitalsMirrorSettings.cs` | 71 | VitalsMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `ShowcaseEnums.cs` | 71 | ShowcaseMode, ShowcaseCommand, StationActivity | VFXFinal · WP-18 · contrato v1 |
| `CueScalerTableTests.cs` | 71 | CueScalerTableTests | VFXFinal · WP-10 · contrato v2-SP |
| `Ec02_GranadaIncendiariaViewConfig.cs` | 70 | Ec02_GranadaIncendiariaViewConfig | VFXFinal · A9 · contrato v1 |
| `SpPassMaterialOverride.cs` | 70 | SpPassMaterialOverride | VFXFinal · visibilidad en el juego · contrato v2-SP |
| `SpLevelSegmentListener.cs` | 70 | SpLevelSegmentListener | VFXFinal · WP-25 · contrato v2-SP |
| `SpOutlineObjectives.cs` | 70 | SpOutlineObjectives | VFXFinal · WP-13 · contrato v2-SP |
| `Lg07_RecogerItemScenario.cs` | 70 | Lg07_RecogerItemScenario | VFXFinal · WP-23 · contrato v2-SP |
| `Pp03_VinetaDanoScenario.cs` | 70 | Pp03_VinetaDanoScenario | VFXFinal · A5 · contrato v1 |
| `Ps03_FuegoChispasScenario.cs` | 69 | Ps03_FuegoChispasScenario | VFXFinal · A7 · contrato v1 |
| `Lg04_RachaBajasViewConfig.cs` | 68 | Lg04_RachaBajasViewConfig | VFXFinal · WP-22 · contrato v2-SP |
| `Lg09_MedallaLogroViewConfig.cs` | 68 | Lg09_MedallaLogroViewConfig | VFXFinal · WP-23 · contrato v2-SP |
| `Lg10_FlarePlan.cs` | 68 | Lg10_FlarePlan | VFXFinal · WP-24 · contrato v2-SP |
| `SpPlayerAdapter.cs` | 68 | SpPlayerAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `Lg07Lg09_GraphTests.cs` | 68 | Lg07Lg09_GraphTests | VFXFinal · WP-23 · contrato v2-SP |
| `SpAudioWiring.cs` | 67 | SpAudioWiring | VFXFinal · WP-13 · contrato v2-SP |
| `SpGameInstallers.cs` | 67 | SpGameInstallers | VFXFinal · WP-13 · contrato v2-SP |
| `SpRootProfile.cs` | 67 | SpRootProfile | VFXFinal · WP-13 · contrato v2-SP |
| `GrenadeMirrorSettings.cs` | 67 | GrenadeMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineShaderIds.cs` | 67 | OutlineShaderIds | VFXFinal · WP-17 · contrato v1 |
| `BudgetVerdict.cs` | 67 | BudgetVerdict | VFXFinal · WP-29 · contrato v2-SP |
| `PerformanceBudget.cs` | 67 | PerformanceBudget | VFXFinal · WP-29 · contrato v2-SP |
| `ShOp03_CarbonizacionScenario.cs` | 67 | ShOp03_CarbonizacionScenario | VFXFinal · A1 · contrato v1 |
| `SurfaceRuleSet.cs` | 66 | SurfaceRuleSet | VFXFinal · WP-25 · contrato v2-SP |
| `ShTr01_VegetacionVientoScenario.cs` | 66 | ShTr01_VegetacionVientoScenario | VFXFinal · A3 · contrato v1 |
| `SoundBankAsset.cs` | 65 | SoundBankAsset | VFXFinal · WP-15 · contrato v2-SP |
| `PhaseTransition.cs` | 65 | PhaseTransition | VFXFinal · WP-12 · contrato v2-SP |
| `CompositeSubscription.cs` | 65 | CompositeSubscription | VFXFinal · WP-10 · contrato v1 |
| `SpRingObjectiveProbe.cs` | 65 | SpRingObjectiveProbe | VFXFinal · WP-13 · contrato v2-SP |
| `LevelCheckMeasures.cs` | 64 | LevelCheckMeasures | VFXFinal · WP-25 · contrato v2-SP |
| `OcclusionSwapPolicy.cs` | 64 | OcclusionSwapPolicy | VFXFinal · WP-25 · contrato v2-SP |
| `PortRegistry.cs` | 64 | PortRegistry | VFXFinal · WP-15 · contrato v1 |
| `DestructibleObserved.cs` | 64 | DestructibleObserved | VFXFinal · WP-10 · contrato v2-SP |
| `CueSpy.cs` | 64 | CueSpy | VFXFinal · WP-14 · contrato v1 |
| `BillboardY.cs` | 64 | BillboardY | VFXFinal · WP-14 · contrato v1 |
| `WindGlobalsView.cs` | 64 | WindGlobalsView | VFXFinal · WP-14 · contrato v1 |
| `LevelGate.cs` | 63 | LevelGate | VFXFinal · WP-25 · contrato v2-SP |
| `Lg03BajaSettings.cs` | 63 | Lg03BajaSettings | VFXFinal · WP-21 · contrato v2-SP |
| `OutlineColorPresets.cs` | 63 | OutlineColorPresets | VFXFinal · WP-26 · contrato v2-SP |
| `SpHighlightAdapter.cs` | 63 | SpHighlightAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `QuotaUsage.cs` | 63 | QuotaUsage | VFXFinal · WP-29 · contrato v2-SP |
| `EffectDefinition.cs` | 62 | StationLayout, CaptureThresholds, EffectDefinition | VFXFinal · WP-12 · contrato v1 · campos del catálogo v2: WP-10 · contrato v2-SP |
| `ShEl01_OutlineViewConfig.cs` | 62 | ShEl01_OutlineViewConfig | VFXFinal · A8 · contrato v1 |
| `ShOp02_TerrenoBosqueController.cs` | 62 | ShOp02_TerrenoBosqueController | VFXFinal · A1 · contrato v1 |
| `SpLoadedScenes.cs` | 62 | SpLoadedScenes | VFXFinal · WP-25 · contrato v2-SP |
| `FreeCameraController.cs` | 62 | FreeCameraController | VFXFinal · WP-18 · contrato v1 |
| `ShTr02_VidrioRotoScenario.cs` | 62 | ShTr02_VidrioRotoScenario | VFXFinal · A4 · contrato v1 |
| `SegmentMapperTests.cs` | 62 | SegmentMapperTests | VFXFinal · WP-12 · contrato v2-SP |
| `ShTr03_LlamasViewConfig.cs` | 61 | ShTr03_LlamasViewConfig | VFXFinal · A3 · contrato v1 |
| `SpCheckSession.cs` | 61 | SpCheckSession | VFXFinal · WP-13 · contrato v2-SP |
| `UsoEnJuegoTableTests.cs` | 61 | UsoEnJuegoTableTests | VFXFinal · WP-25 · contrato v2-SP |
| `AchievementInstaller.cs` | 60 | AchievementInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DegradationGovernorSettings.cs` | 60 | DegradationGovernorSettings | VFXFinal · WP-29 · contrato v2-SP |
| `Ex06_ClimaScenario.cs` | 60 | Ex06_ClimaScenario | VFXFinal · A7 · contrato v1 |
| `DamageStageMapperTests.cs` | 60 | DamageStageMapperTests | VFXFinal · WP-12 · contrato v2-SP |
| `Ec03_DestruccionEtapasViewConfig.cs` | 59 | Ec03_DestruccionEtapasViewConfig | VFXFinal · A4 · contrato v1 |
| `ListLog.cs` | 59 | ListLog | VFXFinal · WP-10 · contrato v1 |
| `ExplosionObserved.cs` | 59 | ExplosionObserved | VFXFinal · WP-10 · contrato v2-SP |
| `ToggleSkin.cs` | 59 | ToggleSkin | VFXFinal · WP-26 · contrato v2-SP |
| `MemorySettingsStorage.cs` | 59 | MemorySettingsStorage | VFXFinal · WP-14 · contrato v2-SP |
| `PrefabNames.cs` | 58 | PrefabNames | VFXFinal · WP-25 · contrato v2-SP |
| `IControlDresser.cs` | 58 | SliderParts, ToggleParts, IControlDresser | VFXFinal · WP-26 · contrato v2-SP |
| `SpActors.cs` | 58 | SpActors | VFXFinal · WP-13 · contrato v2-SP |
| `ObjectiveMirrorSettings.cs` | 58 | ObjectiveMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `Ex01_HumoBengalaScenario.cs` | 58 | Ex01_HumoBengalaScenario | VFXFinal · A6 · contrato v1 |
| `ExplosionReport.cs` | 57 | ExplosionReport | VFXFinal · WP-12 · contrato v2-SP |
| `CatalogEnums.cs` | 57 | EffectCategory, EffectMethod, TriState | VFXFinal · WP-12 · contrato v1 · categoría Logro: WP-10 · contrato v2-SP |
| `GatedInstallContext.cs` | 57 | GatedInstallContext | VFXFinal · WP-10 · contrato v2-SP |
| `DamageObserved.cs` | 57 | DamageObserved | VFXFinal · WP-10 · contrato v2-SP |
| `HitConfirmed.cs` | 57 | HitConfirmed | VFXFinal · WP-10 · contrato v2-SP |
| `Lg09_MedallaLogroEffectInstaller.cs` | 56 | Lg09_MedallaLogroEffectInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `ShEl04_DistorsionCalorViewConfig.cs` | 56 | ShEl04_DistorsionCalorViewConfig | / <summary>Parámetros de la vista de SH-EL-04 (distorsión de calor) y de cada cuadro del pool.</summary> |
| `EntityId.cs` | 56 | EntityId | VFXFinal · WP-10 · contrato v1 |
| `DamageApplied.cs` | 56 | DamageApplied | VFXFinal · WP-11 · contrato v1 |
| `DestructibleStageChanged.cs` | 56 | DestructibleStageChanged | VFXFinal · WP-11 · contrato v1 |
| `IOptionsPanelView.cs` | 56 | IOptionsPanelView | VFXFinal · WP-26 · contrato v2-SP |
| `SpAmmoPickupProbe.cs` | 56 | SpAmmoPickupProbe | VFXFinal · WP-13 · contrato v2-SP |
| `ScoreSettings.cs` | 56 | ScoreSettings | VFXFinal · WP-11 · contrato v2-SP |
| `SegmentProfile.cs` | 56 | SegmentProfile | VFXFinal · WP-11 · contrato v2-SP |
| `Ex05_CrateresScenario.cs` | 56 | Ex05_CrateresScenario | VFXFinal · A7 · contrato v1 |
| `Lg05MultibajaSettings.cs` | 55 | Lg05MultibajaSettings | VFXFinal · WP-21 · contrato v2-SP |
| `MirrorMath.cs` | 55 | MirrorMath | VFXFinal · WP-11 · contrato v2-SP |
| `DegradedEffectTuning.cs` | 55 | DegradedEffectTuning | VFXFinal · WP-29 · contrato v2-SP |
| `StationActivityPolicy.cs` | 55 | StationActivityPolicy | VFXFinal · WP-18 · contrato v1 |
| `Lg01_MarcadorImpactoEffectInstaller.cs` | 54 | Lg01_MarcadorImpactoEffectInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `Lg02_DestelloCabezaEffectInstaller.cs` | 54 | Lg02_DestelloCabezaEffectInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `CombustionMirrorInstaller.cs` | 54 | CombustionMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorInstaller.cs` | 54 | DestructibleMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ExplosionMirrorInstaller.cs` | 54 | ExplosionMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeMirrorInstaller.cs` | 54 | GrenadeMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `VitalsMirrorInstaller.cs` | 54 | VitalsMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeObserved.cs` | 54 | GrenadeObserved | VFXFinal · WP-10 · contrato v2-SP |
| `SpSaveAdapter.cs` | 54 | SpSaveAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `DamageKindRule.cs` | 54 | DamageKindRule | VFXFinal · WP-13 · contrato v2-SP |
| `ShTr04_CharcoSangreScenario.cs` | 54 | ShTr04_CharcoSangreScenario | VFXFinal · A2 · contrato v1 |
| `EntityLink.cs` | 54 | EntityLink | VFXFinal · WP-14 · contrato v1 |
| `InstallContext.cs` | 53 | InstallContext | VFXFinal · WP-15 · contrato v1 |
| `Lg07_RecogerItemEffectInstaller.cs` | 53 | Lg07_RecogerItemEffectInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `GameInstallSupport.cs` | 53 | GameInstallSupport | VFXFinal · WP-11 · contrato v2-SP |
| `HitAttributionInstaller.cs` | 53 | HitAttributionInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `KillConfirmed.cs` | 53 | KillConfirmed | VFXFinal · WP-10 · contrato v2-SP |
| `Pp02_AtmosferaGuerraScenario.cs` | 53 | Pp02_AtmosferaGuerraScenario | VFXFinal · A5 · contrato v1 |
| `ShTr03_LlamasScenario.cs` | 53 | ShTr03_LlamasScenario | VFXFinal · A3 · contrato v1 |
| `DitheMod.cs` | 52 | DitheMod | VFXFinal · WP-28 · portado de la cursada (Assets/E_VFX/Postprocesos/dither/DitheMod.cs, DV_C4_Juego origin/Joaco): sólo … |
| `SurfaceQuery.cs` | 52 | SurfaceQuery | VFXFinal · WP-12 · contrato v2-SP |
| `DeathObserved.cs` | 52 | DeathObserved | VFXFinal · WP-10 · contrato v2-SP |
| `ExplosionMirrorSettings.cs` | 52 | ExplosionMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `CursadaSwitches.cs` | 52 | CursadaSwitches | VFXFinal · efectos de cursada en el panel EFECTOS VFX (CU-01 a CU-10) |
| `Pp01_ShockExplosionScenario.cs` | 52 | Pp01_ShockExplosionScenario | VFXFinal · A5 · contrato v1 |
| `ExplosionDedupSettings.cs` | 51 | ExplosionDedupSettings | VFXFinal · WP-12 · contrato v2-SP |
| `LevelSegmentInstaller.cs` | 51 | LevelSegmentInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ObjectiveMirrorInstaller.cs` | 51 | ObjectiveMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `PickupInstaller.cs` | 51 | PickupInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ScoreInstaller.cs` | 51 | ScoreInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `StreakMirrorInstaller.cs` | 51 | StreakMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DamageRequested.cs` | 51 | DamageRequested | VFXFinal · WP-11 · contrato v1 |
| `OptionsStyle.cs` | 51 | OptionsStyle | VFXFinal · WP-26 · contrato v2-SP |
| `PrefabSwapRule.cs` | 50 | PrefabSwapRule | VFXFinal · WP-25 · contrato v2-SP |
| `Lg08_MisionCumplidaEffectInstaller.cs` | 50 | Lg08_MisionCumplidaEffectInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `GameInstallers.cs` | 50 | GameInstallers | VFXFinal · WP-11 · contrato v2-SP |
| `Lg01_MarcadorImpactoControllerSettings.cs` | 50 | Lg01_MarcadorImpactoControllerSettings | VFXFinal · WP-20 · contrato v2-SP |
| `IgnitionObserved.cs` | 50 | IgnitionObserved | VFXFinal · WP-10 · contrato v2-SP |
| `PickupSettings.cs` | 50 | PickupSettings | VFXFinal · WP-11 · contrato v2-SP |
| `UrpRendererTarget.cs` | 50 | UrpRendererTarget | VFXFinal · WP-P4 · contrato v2-SP |
| `ShowcaseKey.cs` | 50 | ShowcaseKey | VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 |
| `ShEl02_BrasasScenario.cs` | 50 | ShEl02_BrasasScenario | VFXFinal · A1 · contrato v1 |
| `Lg06_ObjetivoCumplidoEffectInstaller.cs` | 49 | Lg06_ObjetivoCumplidoEffectInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `Lg10_VictoriaEffectInstaller.cs` | 49 | Lg10_VictoriaEffectInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `Pp02_AtmosferaGuerraViewConfig.cs` | 49 | Pp02_AtmosferaGuerraViewConfig | VFXFinal · A5 · contrato v1 |
| `Pp03_VinetaDanoViewConfig.cs` | 49 | Pp03_VinetaDanoViewConfig | VFXFinal · A5 · contrato v1 |
| `PoolSettings.cs` | 49 | PoolState, OverflowPolicy, PoolSettings | VFXFinal · WP-10 · contrato v1 |
| `SpAircraftHook.cs` | 49 | SpAircraftHook | VFXFinal · WP-13 · contrato v2-SP |
| `SpSettingsAdapter.cs` | 49 | SpSettingsAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpCodeInstallerAsset.cs` | 49 | SpCodeInstallerAsset | VFXFinal · WP-13 · contrato v2-SP |
| `SpSceneProfile.cs` | 49 | SpSceneProfile | VFXFinal · WP-13 · contrato v2-SP |
| `MaterialSwapTable.cs` | 49 | MaterialSwapTable | VFXFinal · WP-13 · contrato v2-SP |
| `SettingsData.cs` | 49 | SettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `SettingsPaths.cs` | 49 | SettingsPaths | VFXFinal · WP-14 · contrato v2-SP |
| `ViewContext.cs` | 49 | ViewContext | VFXFinal · WP-14 · contrato v1 |
| `Lg04_RachaBajasEffectInstaller.cs` | 48 | Lg04_RachaBajasEffectInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `ShTr04_CharcoSangreInstaller.cs` | 48 | ShTr04_CharcoSangreInstaller | VFXFinal · A2 · contrato v1 |
| `SpBossTankHook.cs` | 48 | SpBossTankHook | VFXFinal · WP-13 · contrato v2-SP |
| `DestructibleChangeRule.cs` | 48 | DestructibleChangeRule | VFXFinal · WP-13 · contrato v2-SP |
| `SurfaceClassifierSettings.cs` | 47 | SurfaceClassifierSettings | VFXFinal · WP-12 · contrato v2-SP |
| `ShOp04_SangreEscurridaInstaller.cs` | 47 | ShOp04_SangreEscurridaInstaller | VFXFinal · A2 · contrato v1 |
| `SubObjectiveObserved.cs` | 47 | SubObjectiveObserved | VFXFinal · WP-10 · contrato v2-SP |
| `SpSubscriptionBag.cs` | 47 | SpSubscriptionBag | VFXFinal · WP-13 · contrato v2-SP |
| `SpPortRegistryGuard.cs` | 47 | SpPortRegistryGuard | VFXFinal · WP-13 · contrato v2-SP |
| `ManualClock.cs` | 46 | ManualClock | VFXFinal · WP-10 · contrato v1 |
| `DestructionStageCue.cs` | 46 | DestructionStageCue | VFXFinal · WP-11 · contrato v1 |
| `SurfaceDamageCue.cs` | 46 | SurfaceDamageCue | VFXFinal · WP-11 · contrato v1 |
| `BulletHit.cs` | 46 | BulletHit | VFXFinal · WP-11 · contrato v1 |
| `SoldierStateChanged.cs` | 46 | SoldierStateChanged | VFXFinal · WP-11 · contrato v1 |
| `SpPickupAdapter.cs` | 46 | SpPickupAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `VfxClockStep.cs` | 46 | VfxClockStep | VFXFinal · INT-3 · contrato v1 |
| `Ec01_BombardeoAereoInstaller.cs` | 45 | Ec01_BombardeoAereoInstaller | VFXFinal · A8 · contrato v1 |
| `GrenadeFlightCue.cs` | 45 | GrenadeFlightCue | VFXFinal · WP-11 · contrato v1 |
| `HitZoneResolved.cs` | 45 | HitZoneResolved | VFXFinal · WP-10 · contrato v2-SP |
| `ExplosionOccurred.cs` | 45 | ExplosionOccurred | VFXFinal · WP-11 · contrato v1 |
| `OptionsLayoutMath.cs` | 45 | OptionsLayoutMath | VFXFinal · WP-26 · contrato v2-SP |
| `CombustionMirrorSettings.cs` | 45 | CombustionMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `RendererLookup.cs` | 45 | RendererLookup | VFXFinal · WP-P4 · contrato v2-SP |
| `CombustionModelInstaller.cs` | 44 | CombustionModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `GrenadeModelInstaller.cs` | 44 | GrenadeModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `UnityLog.cs` | 44 | UnityLog | VFXFinal · WP-15 · contrato v1 |
| `DegradationStep.cs` | 44 | DegradationStep | VFXFinal · WP-29 · contrato v2-SP |
| `BallisticsModelInstaller.cs` | 43 | BallisticsModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `BombardmentModelInstaller.cs` | 43 | BombardmentModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `CraterModelInstaller.cs` | 43 | CraterModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `DestructibleModelInstaller.cs` | 43 | DestructibleModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `ExplosionModelInstaller.cs` | 43 | ExplosionModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `OutlineModelInstaller.cs` | 43 | OutlineModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `SignalSmokeModelInstaller.cs` | 43 | SignalSmokeModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `SoldierLifecycleModelInstaller.cs` | 43 | SoldierLifecycleModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `VitalsModelInstaller.cs` | 43 | VitalsModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `WeatherModelInstaller.cs` | 43 | WeatherModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `WindModelInstaller.cs` | 43 | WindModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `DomainBus.cs` | 43 | DomainBus | VFXFinal · WP-10 · contrato v1 |
| `BridgeSettingsAsset.cs` | 43 | BridgeSettingsAsset | VFXFinal · WP-13 · contrato v2-SP |
| `SpProbeSlot.cs` | 43 | SpProbeSlot | VFXFinal · WP-13 · contrato v2-SP |
| `SpTextProvider.cs` | 43 | SpTextProvider | VFXFinal · WP-26 · contrato v2-SP |
| `Lg03_BajaConfirmadaInstaller.cs` | 42 | Lg03_BajaConfirmadaInstaller | VFXFinal · WP-21 · contrato v2-SP |
| `Ex04_TrazadorasViewConfig.cs` | 42 | Ex04_TrazadorasViewConfig | VFXFinal · A9 · contrato v1 |
| `SpCueGateObserverRelay.cs` | 42 | SpCueGateObserverRelay | VFXFinal · WP-13 · contrato v2-SP |
| `StreakMirrorSettings.cs` | 42 | StreakMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `DegradationLadder.cs` | 42 | DegradationLadder | VFXFinal · WP-29 · contrato v2-SP |
| `ScenarioContext.cs` | 42 | ScenarioContext | VFXFinal · WP-18 · contrato v1 |
| `ShEl04_DistorsionCalorScenario.cs` | 42 | ShEl04_DistorsionCalorScenario | VFXFinal · A3 · contrato v1 |
| `Lg05_MultibajaInstaller.cs` | 41 | Lg05_MultibajaInstaller | VFXFinal · WP-21 · contrato v2-SP |
| `SoldierPoseCue.cs` | 41 | SoldierPoseCue | VFXFinal · WP-11 · contrato v1 |
| `DestructibleRegistered.cs` | 41 | DestructibleRegistered | VFXFinal · WP-11 · contrato v1 |
| `BulletImpactResolved.cs` | 41 | BulletImpactResolved | VFXFinal · WP-11 · contrato v1 |
| `MissionCompleted.cs` | 41 | MissionCompleted | VFXFinal · WP-10 · contrato v2-SP |
| `SpPlayerLookup.cs` | 41 | SpPlayerLookup | VFXFinal · WP-13 · contrato v2-SP |
| `SpControlDresser.cs` | 41 | SpControlDresser | VFXFinal · WP-26 · contrato v2-SP |
| `QualityPresets.cs` | 41 | QualityPresets | VFXFinal · WP-14 · contrato v2-SP |
| `FakeAchievementStore.cs` | 41 | FakeAchievementStore | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineCategoryMask.cs` | 40 | OutlineCategoryMask | VFXFinal · WP-25 · contrato v2-SP |
| `PhaseInfo.cs` | 40 | PhaseInfo | VFXFinal · WP-12 · contrato v2-SP |
| `InstallerAsset.cs` | 40 | InstallerAsset, ModelInstallerAsset, EffectInstallerAsset | VFXFinal · WP-15 · contrato v1 |
| `WindCueInstaller.cs` | 40 | WindCueInstaller | VFXFinal · WP-15 · contrato v1 |
| `Lg02_DestelloCabezaControllerSettings.cs` | 40 | Lg02_DestelloCabezaControllerSettings | VFXFinal · WP-20 · contrato v2-SP |
| `EffectRosterEntry.cs` | 40 | EffectRosterEntry | VFXFinal · WP-10 · contrato v2-SP |
| `OutlineStyleCue.cs` | 40 | OutlineStyleCue | VFXFinal · WP-10 · contrato v2-SP |
| `GrenadeFlightStarted.cs` | 40 | GrenadeFlightStarted | VFXFinal · WP-11 · contrato v1 |
| `SubObjectiveCompleted.cs` | 40 | SubObjectiveCompleted | VFXFinal · WP-10 · contrato v2-SP |
| `RayHit.cs` | 40 | RayHit | VFXFinal · WP-11 · contrato v1 |
| `IEffectPreview.cs` | 40 | PreviewResult, IEffectPreview, NullEffectPreview | VFXFinal · WP-26 · contrato v2-SP |
| `SettingsLimits.cs` | 40 | SettingsLimits | VFXFinal · WP-14 · contrato v2-SP |
| `WorldImpactSnapshot.cs` | 39 | WorldImpactSnapshot | VFXFinal · WP-12 · contrato v2-SP |
| `AchievementModelInstaller.cs` | 39 | AchievementModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `CombustionMirrorModelInstaller.cs` | 39 | CombustionMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorModelInstaller.cs` | 39 | DestructibleMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ExplosionMirrorModelInstaller.cs` | 39 | ExplosionMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeMirrorModelInstaller.cs` | 39 | GrenadeMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `HitAttributionModelInstaller.cs` | 39 | HitAttributionModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `LevelSegmentModelInstaller.cs` | 39 | LevelSegmentModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ObjectiveMirrorModelInstaller.cs` | 39 | ObjectiveMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `PickupModelInstaller.cs` | 39 | PickupModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ScoreModelInstaller.cs` | 39 | ScoreModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `StreakMirrorModelInstaller.cs` | 39 | StreakMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `VitalsMirrorModelInstaller.cs` | 39 | VitalsMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `SoundCueInstaller.cs` | 39 | SoundCueInstaller | VFXFinal · WP-15 · contrato v1 |
| `BloodPoolCue.cs` | 39 | BloodPoolCue | VFXFinal · WP-11 · contrato v1 |
| `CraterCue.cs` | 39 | CraterCue | VFXFinal · WP-11 · contrato v1 |
| `IOptionsSettings.cs` | 39 | IOptionsSettings | VFXFinal · WP-26 · contrato v2-SP |
| `FrameStats.cs` | 39 | FrameStats | VFXFinal · WP-29 · contrato v2-SP |
| `ResolvedImpact.cs` | 38 | ResolvedImpact | VFXFinal · WP-12 · contrato v2-SP |
| `IInstallContext.cs` | 38 | IInstallContext | VFXFinal · WP-15 · contrato v1 |
| `CueBus.cs` | 38 | CueBus | VFXFinal · WP-10 · contrato v1 |
| `MissionBannerCue.cs` | 38 | MissionBannerCue | VFXFinal · WP-10 · contrato v2-SP |
| `ObjectiveActivated.cs` | 38 | ObjectiveActivated | VFXFinal · WP-10 · contrato v2-SP |
| `ObjectiveCompleted.cs` | 38 | ObjectiveCompleted | VFXFinal · WP-10 · contrato v2-SP |
| `OptionRowState.cs` | 38 | OptionRowState | VFXFinal · WP-26 · contrato v2-SP |
| `IMockWorld.cs` | 38 | IMockWorld | VFXFinal · WP-18 · contrato v1 |
| `FakeEntityLocator.cs` | 38 | FakeEntityLocator | VFXFinal · WP-11 · contrato v2-SP |
| `Ec02_GranadaIncendiariaInstaller.cs` | 37 | Ec02_GranadaIncendiariaInstaller | VFXFinal · A9 · contrato v1 |
| `StreakChanged.cs` | 37 | StreakChanged | VFXFinal · WP-10 · contrato v2-SP |
| `NullInputSource.cs` | 37 | NullInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `StationPlaceholder.cs` | 37 | StationPlaceholder | VFXFinal · WP-18 · contrato v1 |
| `Pp01_ShockExplosionInstaller.cs` | 36 | Pp01_ShockExplosionInstaller | VFXFinal · A5 · contrato v1 |
| `Pp03_VinetaDanoInstaller.cs` | 36 | Pp03_VinetaDanoInstaller | VFXFinal · A5 · contrato v1 |
| `GlassCrackCue.cs` | 36 | GlassCrackCue | VFXFinal · WP-11 · contrato v1 |
| `FlammableRegistered.cs` | 36 | FlammableRegistered | VFXFinal · WP-11 · contrato v1 |
| `GrenadeThrown.cs` | 36 | GrenadeThrown | VFXFinal · WP-11 · contrato v1 |
| `PickupCollected.cs` | 36 | PickupCollected | VFXFinal · WP-10 · contrato v2-SP |
| `ShotFired.cs` | 36 | ShotFired | VFXFinal · WP-11 · contrato v1 |
| `EntityDied.cs` | 36 | EntityDied | VFXFinal · WP-11 · contrato v1 |
| `SpLevelEffectsParts.cs` | 36 | SpLevelEffectsParts | VFXFinal · WP-25 · contrato v2-SP |
| `Ps01_ExplosionBombardeoInstaller.cs` | 35 | Ps01_ExplosionBombardeoInstaller | VFXFinal · A6 · contrato v1 |
| `Ps03_FuegoChispasInstaller.cs` | 35 | Ps03_FuegoChispasInstaller | VFXFinal · A7 · contrato v1 |
| `ShTr01_VegetacionVientoInstaller.cs` | 35 | ShTr01_VegetacionVientoInstaller | VFXFinal · A3 · contrato v1 |
| `ShTr03_LlamasInstaller.cs` | 35 | ShTr03_LlamasInstaller | VFXFinal · A3 · contrato v1 |
| `DebrisBurstCue.cs` | 35 | DebrisBurstCue | VFXFinal · WP-11 · contrato v1 |
| `ExplosionBurstCue.cs` | 35 | ExplosionBurstCue | VFXFinal · WP-11 · contrato v1 |
| `FireFxCue.cs` | 35 | FireFxCue | VFXFinal · WP-11 · contrato v1 |
| `FirePoolCue.cs` | 35 | FirePoolCue | VFXFinal · WP-11 · contrato v1 |
| `FlameCue.cs` | 35 | FlameCue | VFXFinal · WP-11 · contrato v1 |
| `GroundMarkerCue.cs` | 35 | GroundMarkerCue | VFXFinal · WP-11 · contrato v1 |
| `HeatHazeCue.cs` | 35 | HeatHazeCue | VFXFinal · WP-11 · contrato v1 |
| `SoundLoopCue.cs` | 35 | SoundLoopCue | VFXFinal · WP-10 · contrato v2-SP |
| `BombardmentRequested.cs` | 35 | BombardmentRequested | VFXFinal · WP-11 · contrato v1 |
| `FireSpreadObserved.cs` | 35 | FireSpreadObserved | VFXFinal · WP-10 · contrato v2-SP |
| `CraterCreated.cs` | 35 | CraterCreated | VFXFinal · WP-11 · contrato v1 |
| `ItemPickedUp.cs` | 35 | ItemPickedUp | VFXFinal · WP-10 · contrato v2-SP |
| `MemoryOptionsStorage.cs` | 35 | MemoryOptionsStorage | VFXFinal · WP-26 · contrato v2-SP |
| `OptionsControlHook.cs` | 35 | OptionsControlHook | VFXFinal · WP-26 · contrato v2-SP |
| `SpExtensionBuild.cs` | 35 | SpExtensionBuild | VFXFinal · WP-25 · contrato v2-SP |
| `IShowcaseInputSource.cs` | 35 | IShowcaseInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `ShowcaseInputSources.cs` | 35 | ShowcaseInputSources | VFXFinal · WP-P5 · contrato v2-SP |
| `Ex02_PropagacionFuegoInstaller.cs` | 34 | Ex02_PropagacionFuegoInstaller | VFXFinal · A3 · contrato v1 |
| `Ex05_CrateresInstaller.cs` | 34 | Ex05_CrateresInstaller | VFXFinal · A7 · contrato v1 |
| `Ex06_ClimaInstaller.cs` | 34 | Ex06_ClimaInstaller | VFXFinal · A7 · contrato v1 |
| `Pp02_AtmosferaGuerraInstaller.cs` | 34 | Pp02_AtmosferaGuerraInstaller | VFXFinal · A5 · contrato v1 |
| `Ps04_SalpicaduraSangreInstaller.cs` | 34 | Ps04_SalpicaduraSangreInstaller | VFXFinal · A6 · contrato v1 |
| `ShEl03_DisolucionInstaller.cs` | 34 | ShEl03_DisolucionInstaller | VFXFinal · A2 · contrato v1 |
| `ShEl04_DistorsionCalorInstaller.cs` | 34 | ShEl04_DistorsionCalorInstaller | VFXFinal · A3 · contrato v1 |
| `ShOp01_DegradacionInstaller.cs` | 34 | ShOp01_DegradacionInstaller | VFXFinal · A1 · contrato v1 |
| `Pp01_ShockExplosionViewConfig.cs` | 34 | Pp01_ShockExplosionViewConfig | VFXFinal · A5 · contrato v1 |
| `GameWon.cs` | 34 | GameWon | VFXFinal · WP-10 · contrato v2-SP |
| `SpAudioMapping.cs` | 34 | SpAudioMapping | VFXFinal · WP-15 · contrato v2-SP |
| `PerfTestRuns.cs` | 34 | PerfTestRuns | VFXFinal · WP-29 · contrato v2-SP |
| `Ec04_MuerteSoldadoInstaller.cs` | 33 | Ec04_MuerteSoldadoInstaller | VFXFinal · A2 · contrato v1 |
| `Ec04_MuerteSoldadoController.cs` | 33 | Ec04_MuerteSoldadoController | VFXFinal · A2 · contrato v1 |
| `StreakObserved.cs` | 33 | StreakObserved | VFXFinal · WP-10 · contrato v2-SP |
| `LevelSegmentChanged.cs` | 33 | LevelSegmentChanged | VFXFinal · WP-10 · contrato v2-SP |
| `SurfaceRuleRow.cs` | 33 | SurfaceRuleRow | VFXFinal · WP-25 · contrato v2-SP |
| `IViewPools.cs` | 33 | IViewPools | VFXFinal · WP-14 · contrato v1 |
| `ExplosionSourceRank.cs` | 32 | ExplosionSourceRank | VFXFinal · WP-12 · contrato v2-SP |
| `ShOp01_DegradacionViewConfig.cs` | 32 | ShOp01_DegradacionViewConfig | VFXFinal · A1 · contrato v1 |
| `IScheduler.cs` | 32 | IScheduledCall, IScheduler | VFXFinal · WP-10 · contrato v1 |
| `BloodDripCue.cs` | 32 | BloodDripCue | VFXFinal · WP-11 · contrato v1 |
| `BurnVisualCue.cs` | 32 | BurnVisualCue | VFXFinal · WP-11 · contrato v1 |
| `DissolveCue.cs` | 32 | DissolveCue | VFXFinal · WP-11 · contrato v1 |
| `IAudioSink.cs` | 32 | IAudioSink | VFXFinal · WP-10 · contrato v2-SP |
| `EntitySpawned.cs` | 32 | EntitySpawned | VFXFinal · WP-11 · contrato v1 |
| `IgniteRequested.cs` | 32 | IgniteRequested | VFXFinal · WP-11 · contrato v1 |
| `DestructibleDestroyed.cs` | 32 | DestructibleDestroyed | VFXFinal · WP-11 · contrato v1 |
| `FireSpread.cs` | 32 | FireSpread | VFXFinal · WP-11 · contrato v1 |
| `SpatialHit.cs` | 32 | SpatialHit | VFXFinal · WP-11 · contrato v1 |
| `SliderFormatter.cs` | 32 | SliderFormatter | VFXFinal · WP-26 · contrato v2-SP |
| `ISettingsStorage.cs` | 32 | StorageRead, ISettingsStorage | VFXFinal · WP-14 · contrato v2-SP |
| `BudgetCheck.cs` | 32 | BudgetCheck | VFXFinal · WP-29 · contrato v2-SP |
| `Ec03_DestruccionEtapasInstaller.cs` | 31 | Ec03_DestruccionEtapasInstaller | VFXFinal · A4 · contrato v1 |
| `Ex01_HumoBengalaInstaller.cs` | 31 | Ex01_HumoBengalaInstaller | VFXFinal · A6 · contrato v1 |
| `Ex03_ImpactosBalaInstaller.cs` | 31 | Ex03_ImpactosBalaInstaller | VFXFinal · A6 · contrato v1 |
| `Ex04_TrazadorasInstaller.cs` | 31 | Ex04_TrazadorasInstaller | VFXFinal · A9 · contrato v1 |
| `ShEl01_OutlineInstaller.cs` | 31 | ShEl01_OutlineInstaller | VFXFinal · A8 · contrato v1 |
| `ShEl02_BrasasInstaller.cs` | 31 | ShEl02_BrasasInstaller | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionInstaller.cs` | 31 | ShOp03_CarbonizacionInstaller | VFXFinal · A1 · contrato v1 |
| `DamageVignetteCue.cs` | 31 | DamageVignetteCue | VFXFinal · WP-11 · contrato v1 |
| `KillConfirmCue.cs` | 31 | KillConfirmCue | VFXFinal · WP-10 · contrato v2-SP |
| `ObjectiveBeaconCue.cs` | 31 | ObjectiveBeaconCue | VFXFinal · WP-10 · contrato v2-SP |
| `SignalSmokeCue.cs` | 31 | SignalSmokeCue | VFXFinal · WP-11 · contrato v1 |
| `SoundCue.cs` | 31 | SoundCue | VFXFinal · WP-11 · contrato v1 |
| `MultiKillObserved.cs` | 31 | MultiKillObserved | VFXFinal · WP-10 · contrato v2-SP |
| `FireAreaStarted.cs` | 31 | FireAreaStarted | VFXFinal · WP-11 · contrato v1 |
| `ShellIncoming.cs` | 31 | ShellIncoming | VFXFinal · WP-11 · contrato v1 |
| `SignalFlareStarted.cs` | 31 | SignalFlareStarted | VFXFinal · WP-11 · contrato v1 |
| `ISpBridgeExtension.cs` | 31 | ISpBridgeExtension | VFXFinal · WP-25 · contrato v2-SP |
| `SpPanelStyle.cs` | 31 | SpPanelStyle | VFXFinal · WP-26 · contrato v2-SP |
| `SurfaceResult.cs` | 30 | SurfaceResult | VFXFinal · WP-12 · contrato v2-SP |
| `Lg01_MarcadorImpactoInstaller.cs` | 30 | Lg01_MarcadorImpactoInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `Lg02_DestelloCabezaInstaller.cs` | 30 | Lg02_DestelloCabezaInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `ShTr02_VidrioRotoViewConfig.cs` | 30 | ShTr02_VidrioRotoViewConfig | VFXFinal · A4 · contrato v1 |
| `AtmosphereCue.cs` | 30 | AtmosphereCue | VFXFinal · WP-11 · contrato v1 |
| `OutlineStateCue.cs` | 30 | OutlineStateCue | VFXFinal · WP-11 · contrato v1 |
| `StreakAuraCue.cs` | 30 | StreakAuraCue | VFXFinal · WP-10 · contrato v2-SP |
| `WeatherChangeRequested.cs` | 30 | WeatherChangeRequested | VFXFinal · WP-11 · contrato v1 |
| `MultiKill.cs` | 30 | MultiKill | VFXFinal · WP-10 · contrato v2-SP |
| `OutlineStateChanged.cs` | 30 | OutlineStateChanged | VFXFinal · WP-11 · contrato v1 |
| `WeatherChanged.cs` | 30 | WeatherChanged | VFXFinal · WP-11 · contrato v1 |
| `SpLevelSegmentSettingsFactory.cs` | 30 | SpLevelSegmentSettingsFactory | VFXFinal · WP-25 · contrato v2-SP |
| `SpExtensionAttach.cs` | 30 | SpExtensionAttach | VFXFinal · WP-25 · contrato v2-SP |
| `OutlineSettingsData.cs` | 30 | OutlineSettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `Lg07_RecogerItemInstaller.cs` | 29 | Lg07_RecogerItemInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `Lg09_MedallaLogroInstaller.cs` | 29 | Lg09_MedallaLogroInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `ICueGateObserver.cs` | 29 | ICueGateObserver, ICueReleaseObserver | VFXFinal · WP-10 · contrato v2-SP |
| `EffectTuningCue.cs` | 29 | EffectTuningCue | VFXFinal · WP-10 · contrato v2-SP |
| `ScoreChanged.cs` | 29 | ScoreChanged | VFXFinal · WP-10 · contrato v2-SP |
| `OptionRowKind.cs` | 29 | OptionRowKind | VFXFinal · WP-26 · contrato v2-SP |
| `SpCombatRecord.cs` | 29 | SpCombatRecord | VFXFinal · WP-13 · contrato v2-SP |
| `SpLevelSceneEntry.cs` | 29 | SpLevelSceneEntry | VFXFinal · WP-25 · contrato v2-SP |
| `CueScalerCoverage.cs` | 29 | CueScalerCoverage | VFXFinal · WP-14 · contrato v2-SP |
| `EffectCostClass.cs` | 29 | EffectCostClass | VFXFinal · WP-29 · contrato v2-SP |
| `IScenarioContext.cs` | 29 | IScenarioContext | VFXFinal · WP-18 · contrato v1 |
| `LogroGuionScenarioAsset.cs` | 29 | LogroGuionScenarioAsset | VFXFinal · WP-27 · contrato v2-SP |
| `IViewCameras.cs` | 29 | IViewCameras | VFXFinal · WP-14 · contrato v1 |
| `Lg04_RachaBajasInstaller.cs` | 28 | Lg04_RachaBajasInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoInstaller.cs` | 28 | Lg06_ObjetivoCumplidoInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `Lg08_MisionCumplidaInstaller.cs` | 28 | Lg08_MisionCumplidaInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `Lg10_VictoriaInstaller.cs` | 28 | Lg10_VictoriaInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `Ps02_EscombrosInstaller.cs` | 28 | Ps02_EscombrosInstaller | VFXFinal · A4 · contrato v1 |
| `ShOp02_TerrenoBosqueInstaller.cs` | 28 | ShOp02_TerrenoBosqueInstaller | VFXFinal · A1 · contrato v1 |
| `ShTr02_VidrioRotoInstaller.cs` | 28 | ShTr02_VidrioRotoInstaller | VFXFinal · A4 · contrato v1 |
| `PickupAbsorbCue.cs` | 28 | PickupAbsorbCue | VFXFinal · WP-10 · contrato v2-SP |
| `SpFireBarrel.cs` | 28 | SpFireBarrel | VFXFinal · WP-13 · contrato v2-SP |
| `SpHostSetup.cs` | 28 | SpHostSetup | VFXFinal · WP-13 · contrato v2-SP |
| `SpFixedEffectTuning.cs` | 28 | SpFixedEffectTuning | VFXFinal · WP-13 · contrato v2-SP |
| `Lg08_BannerPolicy.cs` | 27 | Lg08_BannerPolicy | VFXFinal · WP-24 · contrato v2-SP |
| `Lg06_BeaconRelease.cs` | 27 | Lg06_BeaconRelease | VFXFinal · WP-22 · contrato v2-SP |
| `BloodSplatterCue.cs` | 27 | BloodSplatterCue | VFXFinal · WP-11 · contrato v1 |
| `CameraShakeCue.cs` | 27 | CameraShakeCue | VFXFinal · WP-11 · contrato v1 |
| `FoliageImpulseCue.cs` | 27 | FoliageImpulseCue | VFXFinal · WP-11 · contrato v1 |
| `ImpactCue.cs` | 27 | ImpactCue | VFXFinal · WP-11 · contrato v1 |
| `PrecipitationCue.cs` | 27 | PrecipitationCue | VFXFinal · WP-11 · contrato v1 |
| `ScreenShockCue.cs` | 27 | ScreenShockCue | VFXFinal · WP-11 · contrato v1 |
| `ShellWhistleCue.cs` | 27 | ShellWhistleCue | VFXFinal · WP-11 · contrato v1 |
| `TracerCue.cs` | 27 | TracerCue | VFXFinal · WP-11 · contrato v1 |
| `WindCue.cs` | 27 | WindCue | VFXFinal · WP-11 · contrato v1 |
| `SignalFlareRequested.cs` | 27 | SignalFlareRequested | VFXFinal · WP-11 · contrato v1 |
| `WindChangeRequested.cs` | 27 | WindChangeRequested | VFXFinal · WP-11 · contrato v1 |
| `GrenadeBounced.cs` | 27 | GrenadeBounced | VFXFinal · WP-11 · contrato v1 |
| `TracerSpawned.cs` | 27 | TracerSpawned | VFXFinal · WP-11 · contrato v1 |
| `WindChanged.cs` | 27 | WindChanged | VFXFinal · WP-11 · contrato v1 |
| `SpDressingMaterials.cs` | 27 | SpDressingMaterials | VFXFinal · auditoría 25/12 |
| `OutlineTargetChange.cs` | 27 | OutlineTargetChange | VFXFinal · WP-13 · contrato v2-SP |
| `MaterialSwapPair.cs` | 27 | MaterialSwapPair | VFXFinal · WP-13 · contrato v2-SP |
| `DestructibleMirrorSettings.cs` | 27 | DestructibleMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `ShOp02_TerrenoBosqueScenario.cs` | 27 | ShOp02_TerrenoBosqueScenario | VFXFinal · A1 · contrato v1 |
| `EnvironmentHit.cs` | 26 | EnvironmentHit | VFXFinal · WP-12 · contrato v2-SP |
| `PendingEnvironmentHit.cs` | 26 | PendingEnvironmentHit | VFXFinal · WP-12 · contrato v2-SP |
| `CursadaPostCue.cs` | 26 | CursadaPostCue | VFXFinal · WP-10 · contrato v2-SP |
| `HeatGlowCue.cs` | 26 | HeatGlowCue | VFXFinal · WP-11 · contrato v1 |
| `HitMarkerCue.cs` | 26 | HitMarkerCue | VFXFinal · WP-10 · contrato v2-SP |
| `SurfaceWetnessCue.cs` | 26 | SurfaceWetnessCue | VFXFinal · WP-11 · contrato v1 |
| `OutlineTargetRegistered.cs` | 26 | OutlineTargetRegistered | VFXFinal · WP-11 · contrato v1 |
| `BurnProgressChanged.cs` | 26 | BurnProgressChanged | VFXFinal · WP-11 · contrato v1 |
| `SpRenderPipelineProbe.cs` | 26 | SpRenderPipelineProbe | VFXFinal · WP-25 · contrato v2-SP |
| `IPooledView.cs` | 26 | IPooledView | VFXFinal · WP-14 · contrato v1 |
| `DamageStage.cs` | 25 | DamageStage | VFXFinal · WP-12 · contrato v2-SP |
| `PrefabFacts.cs` | 25 | PrefabFacts | VFXFinal · WP-25 · contrato v2-SP |
| `ShEl02_BrasasViewConfig.cs` | 25 | ShEl02_BrasasViewConfig | VFXFinal · A1 · contrato v1 |
| `Messages.cs` | 25 | IMessage, IDomainMessage, IDomainCommand | VFXFinal · WP-10 · contrato v1 |
| `PlayerEntityChanged.cs` | 25 | PlayerEntityChanged | VFXFinal · WP-10 · contrato v2-SP |
| `AchievementUnlocked.cs` | 25 | AchievementUnlocked | VFXFinal · WP-10 · contrato v2-SP |
| `MissionFailed.cs` | 25 | MissionFailed | VFXFinal · WP-10 · contrato v2-SP |
| `MissionStarted.cs` | 25 | MissionStarted | VFXFinal · WP-10 · contrato v2-SP |
| `StreakEnded.cs` | 25 | StreakEnded | VFXFinal · WP-10 · contrato v2-SP |
| `OptionsPage.cs` | 25 | OptionsPage | VFXFinal · WP-26 · contrato v2-SP |
| `RowWidgets.cs` | 25 | RowWidgets | VFXFinal · WP-26 · contrato v2-SP |
| `OutlineCategorySettingData.cs` | 25 | OutlineCategorySettingData | VFXFinal · WP-14 · contrato v2-SP |
| `IShowcaseScenario.cs` | 25 | IShowcaseScenario | VFXFinal · WP-18 · contrato v1 |
| `ReferenceKeyComparer.cs` | 24 | ReferenceKeyComparer | VFXFinal · WP-12 · contrato v2-SP |
| `LevelCheckResult.cs` | 24 | LevelCheckResult | VFXFinal · WP-25 · contrato v2-SP |
| `SurfaceRuleTier.cs` | 24 | SurfaceRuleTier | VFXFinal · WP-12 · contrato v2-SP |
| `EffectTuningDefaults.cs` | 24 | EffectTuningDefaults | VFXFinal · WP-10 · contrato v2-SP |
| `ICueScalers.cs` | 24 | ICueScalers | VFXFinal · WP-10 · contrato v2-SP |
| `IgnitionStarted.cs` | 24 | IgnitionStarted | VFXFinal · WP-11 · contrato v1 |
| `PassThroughTextProvider.cs` | 24 | PassThroughTextProvider | VFXFinal · WP-26 · contrato v2-SP |
| `PrefabSwapPair.cs` | 24 | PrefabSwapPair | VFXFinal · WP-25 · contrato v2-SP |
| `IStationAnchors.cs` | 24 | IStationAnchors | VFXFinal · WP-18 · contrato v1 |
| `IViewRegistry.cs` | 24 | IViewRegistry | VFXFinal · WP-14 · contrato v1 |
| `SurfaceSource.cs` | 23 | SurfaceSource | VFXFinal · WP-12 · contrato v2-SP |
| `IRandom.cs` | 23 | IRandom | VFXFinal · WP-10 · contrato v1 |
| `FireSpreadCue.cs` | 23 | FireSpreadCue | VFXFinal · WP-11 · contrato v1 |
| `HeadshotBurstCue.cs` | 23 | HeadshotBurstCue | VFXFinal · WP-10 · contrato v2-SP |
| `VictoryFinaleCue.cs` | 23 | VictoryFinaleCue | VFXFinal · WP-10 · contrato v2-SP |
| `FireAreaEnded.cs` | 23 | FireAreaEnded | VFXFinal · WP-11 · contrato v1 |
| `OutlineCandidate.cs` | 23 | OutlineCandidate | VFXFinal · WP-13 · contrato v2-SP |
| `PerformanceSettingsData.cs` | 23 | PerformanceSettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `FakePortSource.cs` | 23 | FakePortSource | VFXFinal · WP-11 · contrato v2-SP |
| `ISoundBank.cs` | 22 | ISoundBank | VFXFinal · WP-15 · contrato v2-SP |
| `RendererMaterialState.cs` | 22 | RendererMaterialState | VFXFinal · WP-25 · contrato v2-SP |
| `EnvironmentHitClass.cs` | 22 | EnvironmentHitClass | VFXFinal · WP-12 · contrato v2-SP |
| `IEffectTuning.cs` | 22 | IEffectTuning | VFXFinal · WP-10 · contrato v2-SP |
| `FoliageBurnCue.cs` | 22 | FoliageBurnCue | VFXFinal · WP-11 · contrato v1 |
| `MedalToastCue.cs` | 22 | MedalToastCue | VFXFinal · WP-10 · contrato v2-SP |
| `StationProgressCue.cs` | 22 | StationProgressCue | VFXFinal · WP-11 · contrato v1 |
| `OutlineHighlightRequested.cs` | 22 | OutlineHighlightRequested | VFXFinal · WP-11 · contrato v1 |
| `WorldResyncRequested.cs` | 22 | WorldResyncRequested | VFXFinal · WP-10 · contrato v2-SP |
| `ISpatialQuery.cs` | 22 | ISpatialQuery | VFXFinal · WP-11 · contrato v1 |
| `SpVehicleHit.cs` | 22 | SpVehicleHit | VFXFinal · WP-13 · contrato v2-SP |
| `ITargetedView.cs` | 22 | ITargetedView | VFXFinal · INT · contrato v1.2 |
| `SegmentMask.cs` | 21 | SegmentMask | VFXFinal · WP-25 · contrato v2-SP |
| `SurfaceRule.cs` | 21 | SurfaceRule | VFXFinal · WP-12 · contrato v2-SP |
| `Ec04_MuerteSoldadoViewConfig.cs` | 21 | Ec04_MuerteSoldadoViewConfig | VFXFinal · A2 · contrato v1 |
| `IAchievementStore.cs` | 21 | IAchievementStore | VFXFinal · WP-10 · contrato v2-SP |
| `AchievementProfileLoaded.cs` | 21 | AchievementProfileLoaded | VFXFinal · WP-10 · contrato v2-SP |
| `IEntityLocator.cs` | 21 | IEntityLocator | VFXFinal · WP-10 · contrato v2-SP |
| `ResyncPolicy.cs` | 21 | ResyncPolicy | VFXFinal · WP-11 · contrato v2-SP |
| `ShowcaseFreeCameraSample.cs` | 21 | ShowcaseFreeCameraSample | VFXFinal · WP-P5 · contrato v2-SP |
| `MaterialRow.cs` | 21 | MaterialRow | VFXFinal · WP-12 · contrato v2-SP |
| `ImpactOrigin.cs` | 20 | ImpactOrigin | VFXFinal · WP-12 · contrato v2-SP |
| `OcclusionSwapAction.cs` | 20 | OcclusionSwapAction | VFXFinal · WP-25 · contrato v2-SP |
| `IInstaller.cs` | 20 | IInstaller | VFXFinal · WP-15 · contrato v1 |
| `IBusDiagnostics.cs` | 20 | IBusDiagnostics | VFXFinal · WP-10 · contrato v1 |
| `NullLog.cs` | 20 | NullLog | VFXFinal · WP-10 · contrato v1 |
| `ITextProvider.cs` | 20 | ITextProvider | VFXFinal · WP-10 · contrato v2-SP |
| `IClock.cs` | 20 | IClock | VFXFinal · WP-10 · contrato v1 |
| `SliderFormat.cs` | 20 | SliderFormat | VFXFinal · WP-26 · contrato v2-SP |
| `EffectSettingData.cs` | 20 | EffectSettingData | VFXFinal · WP-14 · contrato v2-SP |
| `PrefabSwapRole.cs` | 19 | PrefabSwapRole | VFXFinal · WP-25 · contrato v2-SP |
| `KillTrailCue.cs` | 19 | KillTrailCue | VFXFinal · WP-10 · contrato v2-SP |
| `ScenarioAsset.cs` | 19 | ScenarioAsset | VFXFinal · WP-18 · contrato v1 |
| `Ex04_TrazadorasScenarioAsset.cs` | 19 | Ex04_TrazadorasScenarioAsset | VFXFinal · A9 · contrato v1 |
| `Ex05_CrateresScenarioAsset.cs` | 19 | Ex05_CrateresScenarioAsset | VFXFinal · A7 · contrato v1 |
| `Ex06_ClimaScenarioAsset.cs` | 19 | Ex06_ClimaScenarioAsset | VFXFinal · A7 · contrato v1 |
| `Ps03_FuegoChispasScenarioAsset.cs` | 19 | Ps03_FuegoChispasScenarioAsset | VFXFinal · A7 · contrato v1 |
| `Ps04_SalpicaduraSangreScenarioAsset.cs` | 19 | Ps04_SalpicaduraSangreScenarioAsset | VFXFinal · A6 · contrato v1 |
| `ShOp01_DegradacionScenarioAsset.cs` | 19 | ShOp01_DegradacionScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShOp02_TerrenoBosqueViewConfig.cs` | 18 | ShOp02_TerrenoBosqueViewConfig | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionViewConfig.cs` | 18 | ShOp03_CarbonizacionViewConfig | VFXFinal · A1 · contrato v1 |
| `MultiKillCue.cs` | 18 | MultiKillCue | VFXFinal · WP-10 · contrato v2-SP |
| `EntityDespawned.cs` | 18 | EntityDespawned | VFXFinal · WP-11 · contrato v1 |
| `OutlineTargetUnregistered.cs` | 18 | OutlineTargetUnregistered | VFXFinal · WP-11 · contrato v1 |
| `BurnedOut.cs` | 18 | BurnedOut | VFXFinal · WP-11 · contrato v1 |
| `CraterRecycled.cs` | 18 | CraterRecycled | VFXFinal · WP-11 · contrato v1 |
| `SignalFlareEnded.cs` | 18 | SignalFlareEnded | VFXFinal · WP-11 · contrato v1 |
| `Ec02_GranadaIncendiariaScenarioAsset.cs` | 18 | Ec02_GranadaIncendiariaScenarioAsset | VFXFinal · A9 · contrato v1 |
| `ExplosionReportOutcome.cs` | 17 | ExplosionReportOutcome | VFXFinal · WP-12 · contrato v2-SP |
| `MissionIds.cs` | 17 | MissionIds | VFXFinal · WP-12 · contrato v2-SP |
| `GameUsage.cs` | 17 | GameUsage | VFXFinal · WP-10 · contrato v2-SP |
| `CraterSettingsAsset.cs` | 17 | CraterSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `DestructibleSettingsAsset.cs` | 17 | DestructibleSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `AchievementSettingsAsset.cs` | 17 | AchievementSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `CombustionMirrorSettingsAsset.cs` | 17 | CombustionMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorSettingsAsset.cs` | 17 | DestructibleMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `ExplosionMirrorSettingsAsset.cs` | 17 | ExplosionMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeMirrorSettingsAsset.cs` | 17 | GrenadeMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `HitAttributionSettingsAsset.cs` | 17 | HitAttributionSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `LevelSegmentSettingsAsset.cs` | 17 | LevelSegmentSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `ObjectiveMirrorSettingsAsset.cs` | 17 | ObjectiveMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `PickupSettingsAsset.cs` | 17 | PickupSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `ScoreSettingsAsset.cs` | 17 | ScoreSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `StreakMirrorSettingsAsset.cs` | 17 | StreakMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `VitalsMirrorSettingsAsset.cs` | 17 | VitalsMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineSettingsAsset.cs` | 17 | OutlineSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `SignalSmokeSettingsAsset.cs` | 17 | SignalSmokeSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `SoldierLifecycleSettingsAsset.cs` | 17 | SoldierLifecycleSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `VitalsSettingsAsset.cs` | 17 | VitalsSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `ILog.cs` | 17 | ILog | VFXFinal · WP-10 · contrato v1 |
| `ISurfaceProbe.cs` | 17 | ISurfaceProbe | VFXFinal · WP-11 · contrato v1 |
| `SpCheckEffectsMode.cs` | 17 | SpCheckEffectsMode | VFXFinal · WP-13 · contrato v2-SP |
| `AccessibilitySettingsData.cs` | 17 | AccessibilitySettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `ICueView.cs` | 17 | ICueView | VFXFinal · WP-14 · contrato v1 |
| `Readme.cs` | 17 | Readme, Section | — |
| `CoexistenceMode.cs` | 16 | CoexistenceMode | VFXFinal · WP-25 · contrato v2-SP |
| `MobileRule.cs` | 16 | MobileRule | VFXFinal · WP-25 · contrato v2-SP |
| `SceneKind.cs` | 16 | SceneKind | VFXFinal · WP-25 · contrato v2-SP |
| `IViewerProbe.cs` | 16 | IViewerProbe | VFXFinal · WP-11 · contrato v1 |
| `ISpFrameFlush.cs` | 16 | ISpFrameFlush | VFXFinal · WP-13 · contrato v2-SP |
| `SpTargetedViewEntry.cs` | 16 | SpTargetedViewEntry | VFXFinal · WP-25 · contrato v2-SP |
| `GameHook.cs` | 15 | GameHook | VFXFinal · WP-25 · contrato v2-SP |
| `IEffectInstaller.cs` | 15 | IEffectInstaller | VFXFinal · WP-10 · contrato v2-SP |
| `PortsProviderBehaviour.cs` | 15 | PortsProviderBehaviour | VFXFinal · WP-15 · contrato v1 |
| `BallisticsSettingsAsset.cs` | 15 | BallisticsSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `BombardmentSettingsAsset.cs` | 15 | BombardmentSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `CombustionSettingsAsset.cs` | 15 | CombustionSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `ExplosionSettingsAsset.cs` | 15 | ExplosionSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `GrenadeSettingsAsset.cs` | 15 | GrenadeSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `WeatherSettingsAsset.cs` | 15 | WeatherSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `WindSettingsAsset.cs` | 15 | WindSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `ICueBus.cs` | 15 | ICueBus | VFXFinal · WP-10 · contrato v1 |
| `IDomainBus.cs` | 15 | IDomainBus | VFXFinal · WP-10 · contrato v1 |
| `IAudioVolume.cs` | 15 | IAudioVolume | VFXFinal · G2a (Integrador) · contrato v2-SP: puerto aditivo aprobado por el coordinador (pedido 1 de WP-14) |
| `OptionsPageId.cs` | 15 | OptionsPageId | VFXFinal · WP-26 · contrato v2-SP |
| `ISpProbe.cs` | 15 | ISpProbe | VFXFinal · WP-13 · contrato v2-SP |
| `ISpWorldListener.cs` | 15 | ISpWorldListener | VFXFinal · WP-13 · contrato v2-SP |
| `IShowcaseCommandSink.cs` | 15 | IShowcaseCommandSink | VFXFinal · WP-18 · contrato v1 |
| `Ec04_MuerteSoldadoScenarioAsset.cs` | 15 | Ec04_MuerteSoldadoScenarioAsset | VFXFinal · A2 · contrato v1 |
| `Ex01_HumoBengalaScenarioAsset.cs` | 15 | Ex01_HumoBengalaScenarioAsset | VFXFinal · A6 · contrato v1 |
| `Ex03_ImpactosBalaScenarioAsset.cs` | 15 | Ex03_ImpactosBalaScenarioAsset | VFXFinal · A6 · contrato v1 |
| `Lg01_MarcadorImpactoScenarioAsset.cs` | 15 | Lg01_MarcadorImpactoScenarioAsset | VFXFinal · WP-20 · contrato v2-SP |
| `Lg02_DestelloCabezaScenarioAsset.cs` | 15 | Lg02_DestelloCabezaScenarioAsset | VFXFinal · WP-20 · contrato v2-SP |
| `Lg03_BajaConfirmadaScenarioAsset.cs` | 15 | Lg03_BajaConfirmadaScenarioAsset | VFXFinal · WP-21 · contrato v2-SP |
| `Lg05_MultibajaScenarioAsset.cs` | 15 | Lg05_MultibajaScenarioAsset | VFXFinal · WP-21 · contrato v2-SP |
| `Lg07_RecogerItemScenarioAsset.cs` | 15 | Lg07_RecogerItemScenarioAsset | VFXFinal · WP-23 · contrato v2-SP |
| `Lg09_MedallaLogroScenarioAsset.cs` | 15 | Lg09_MedallaLogroScenarioAsset | VFXFinal · WP-23 · contrato v2-SP |
| `Pp01_ShockExplosionScenarioAsset.cs` | 15 | Pp01_ShockExplosionScenarioAsset | VFXFinal · A5 · contrato v1 |
| `Pp02_AtmosferaGuerraScenarioAsset.cs` | 15 | Pp02_AtmosferaGuerraScenarioAsset | VFXFinal · A5 · contrato v1 |
| `Pp03_VinetaDanoScenarioAsset.cs` | 15 | Pp03_VinetaDanoScenarioAsset | VFXFinal · A5 · contrato v1 |
| `Ps01_ExplosionBombardeoScenarioAsset.cs` | 15 | Ps01_ExplosionBombardeoScenarioAsset | VFXFinal · A6 · contrato v1 |
| `ShEl01_OutlineScenarioAsset.cs` | 15 | ShEl01_OutlineScenarioAsset | VFXFinal · A8 · contrato v1 |
| `ShEl02_BrasasScenarioAsset.cs` | 15 | ShEl02_BrasasScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShEl03_DisolucionScenarioAsset.cs` | 15 | ShEl03_DisolucionScenarioAsset | VFXFinal · A2 · contrato v1 |
| `ShOp02_TerrenoBosqueScenarioAsset.cs` | 15 | ShOp02_TerrenoBosqueScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionScenarioAsset.cs` | 15 | ShOp03_CarbonizacionScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShOp04_SangreEscurridaScenarioAsset.cs` | 15 | ShOp04_SangreEscurridaScenarioAsset | VFXFinal · A2 · contrato v1 |
| `ShTr02_VidrioRotoScenarioAsset.cs` | 15 | ShTr02_VidrioRotoScenarioAsset | VFXFinal · A4 · contrato v1 |
| `ShTr04_CharcoSangreScenarioAsset.cs` | 15 | ShTr04_CharcoSangreScenarioAsset | VFXFinal · A2 · contrato v1 |
| `SoundBankProfile.cs` | 14 | SoundBankProfile | VFXFinal · WP-15 · contrato v2-SP |
| `IPortRegistry.cs` | 14 | IPortRegistry | VFXFinal · WP-15 · contrato v1 |
| `ISubscription.cs` | 14 | ISubscription | VFXFinal · WP-10 · contrato v1 |
| `IScreenShakeScale.cs` | 14 | IScreenShakeScale | VFXFinal · G2a (Integrador) · contrato v2-SP: puerto aditivo aprobado por el coordinador (pedido 2 de WP-14) |
| `ISpInstanceHook.cs` | 13 | ISpInstanceHook | VFXFinal · WP-13 · contrato v2-SP |
| `EffectFlash.cs` | 13 | EffectFlash | VFXFinal · WP-14 · contrato v2-SP |
| `QualityProfile.cs` | 13 | QualityProfile | VFXFinal · WP-14 · contrato v2-SP |
| `EffectPriority.cs` | 12 | EffectPriority | VFXFinal · WP-25 · contrato v2-SP |
| `ISpSegmentAware.cs` | 12 | ISpSegmentAware | VFXFinal · WP-25 · contrato v2-SP |
| `OutlinePalette.cs` | 12 | OutlinePalette | VFXFinal · WP-14 · contrato v2-SP |
| `Ec01_BombardeoAereoScenarioAsset.cs` | 12 | Ec01_BombardeoAereoScenarioAsset | VFXFinal · A8 · contrato v1 |
| `Ec03_DestruccionEtapasScenarioAsset.cs` | 12 | Ec03_DestruccionEtapasScenarioAsset | VFXFinal · A4 · contrato v1 |
| `Ex02_PropagacionFuegoScenarioAsset.cs` | 12 | Ex02_PropagacionFuegoScenarioAsset | VFXFinal · A3 · contrato v1 |
| `Ps02_EscombrosScenarioAsset.cs` | 12 | Ps02_EscombrosScenarioAsset | VFXFinal · A4 · contrato v1 |
| `ShEl04_DistorsionCalorScenarioAsset.cs` | 12 | ShEl04_DistorsionCalorScenarioAsset | VFXFinal · A3 · contrato v1 |
| `ShTr03_LlamasScenarioAsset.cs` | 12 | ShTr03_LlamasScenarioAsset | VFXFinal · A3 · contrato v1 |
| `ResetCue.cs` | 11 | ResetCue | VFXFinal · WP-11 · contrato v1 |
| `Lg04_RachaBajasScenarioAsset.cs` | 11 | Lg04_RachaBajasScenarioAsset | VFXFinal · WP-22 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoScenarioAsset.cs` | 11 | Lg06_ObjetivoCumplidoScenarioAsset | VFXFinal · WP-22 · contrato v2-SP |
| `ShTr01_VegetacionVientoScenarioAsset.cs` | 11 | ShTr01_VegetacionVientoScenarioAsset | VFXFinal · A3 · contrato v1 |
| `IPortSource.cs` | 10 | IPortSource | VFXFinal · WP-15 · contrato v1 |
| `CueReleaseTest.cs` | 10 | — | VFXFinal · WP-10 · contrato v2-SP |
| `CueScaler.cs` | 10 | — | VFXFinal · WP-10 · contrato v2-SP |
| `ITickable.cs` | 10 | ITickable | VFXFinal · WP-10 · contrato v1 |

## Player — 28 scripts, 10,815 lineas

> Traduccion de intencion a ordenes: input, posesion, seleccion, ordenes.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `PlayerInputDriver.cs` | 3286 | PlayerInputDriver | Traduce teclado/ratón reales a los mismos métodos que usa el test automático. No decide nada nuevo: es el "pegamento" de… |
| `PlayerInputDriver.Rts.cs` | 963 | PlayerInputDriver | PlayerInputDriver (parte): vista RTS -- UpdateRts, vista previa de formacion, grupos de control y seleccion por arrastre… |
| `OrderService.cs` | 815 | FormationKind, OrderService | Disposiciones posibles de un lote de destinos. Vive AFUERA de OrderService (que es una clase estatica) para que el drive… |
| `PlayerInputDriver.Radial.cs` | 773 | PlayerInputDriver | PlayerInputDriver (parte): menu radial de [Q] y ejecucion de las ordenes de escuadra. |
| `PlayerInputDriver.Vehiculo.cs` | 755 | PlayerInputDriver | PlayerInputDriver (parte): manejo de vehiculos (entrar, asientos, camara, ordenes con [T]). |
| `PedidoDeCuracion.cs` | 582 | PedidoDeCuracion | "Necesito curarme" del menu de ordenes ([Q] sostenido). De las cinco ordenes del menu, cuatro ya existian en OrderServic… |
| `Demolicion.cs` | 475 | Demolicion, DemoledorAsalto | DEMOLER (habilidad del soldado de ASALTO): plantar una carga en un muro o cobertura. Hay que estar AGACHADO y QUIETO fre… |
| `KeyBindings.cs` | 386 | KeyBindings | Item 208: remapeo de teclas. Las ~35 lecturas de teclado de PlayerInputDriver estaban hardcodeadas (kb.rKey, kb.eKey, ..… |
| `AimTargeting.cs` | 328 | AimTargetType, AimResult, AimTargeting | B4: raiz del objeto golpeado, para el anillo generico de apuntado (SelectionRingFx necesita un Transform a quien seguir,… |
| `CambioDeAliado.cs` | 266 | CambioDeAliado | P7 (#120c): cambio de aliado con [C], en FPS. pantalla, no objetos del mundo); el candidato es el mas centrado en pantal… |
| `SelectionController.cs` | 243 | SelectionController | Selección múltiple en vista RTS. |
| `PlayerInputDriver.Contextual.cs` | 232 | PlayerInputDriver | PlayerInputDriver (parte): la orden CONTEXTUAL de un toque de [Q] y el envio de aliados a interactuar. Pedido explicito:… |
| `CajaDeSuministros.cs` | 210 | CajaDeSuministros | Caja de suministros: antes las granadas (3) y la vida no se reponian NUNCA durante la partida. Caminar hasta la caja con… |
| `MunicionPickup.cs` | 168 | MunicionPickup | Municion suelta al morir un enemigo (item nuevo). 100% por codigo, sin prefab ni asset externo -- mismo espiritu que Caj… |
| `PlayerBrain.cs` | 162 | PlayerBrain | La consciencia que salta de cuerpo en cuerpo. Traduce intención en llamadas al soldado que ocupa. Es único en la escena. |
| `PlayerInputDriver.Interaccion.cs` | 162 | PlayerInputDriver | PlayerInputDriver (parte): detector central de IInteractable. Archivo NUEVO y aditivo: no reemplaza nada de PlayerInputD… |
| `Rehen.cs` | 154 | Rehen, GiroDeMarcador | Hace que el civil de la mision de rescate (RoleType.Civilian, creado por MisionDirector.AparecerCivil) se distinga a sim… |
| `PlayerInputDriver.Escuadra.cs` | 128 | PlayerInputDriver | PlayerInputDriver (parte): orden de la escuadra. El lugar en la lista fija a que numero de roster y a que [F1..F9] respo… |
| `RescateAutomatico.cs` | 126 | RescateAutomatico | A5: "un aliado libre va a revivirte y frena el timer". Mismo patron que PedidoDeCuracion (curarse por pedido del jugador… |
| `TrazadoDeCamino.cs` | 113 | TrazadoDeCamino | Trazar un recorrido con [Ctrl] y arrancarlo con [Espacio]. La diferencia con Shift+click (que ya encolaba ordenes) es cu… |
| `OrdenesDeEscuadra.cs` | 109 | OrdenesDeEscuadra, PuntoDeCobertura | Ordenes nuevas del radial que no vivian en OrderService: cubrirse segun hacia donde se mira y "todos quietos". Estaticas… |
| `OrderHistory.cs` | 96 | OrderHistory, Entry | Item 221: historial de ordenes. El jugador daba una orden a un lote y a los pocos segundos ya no tenia forma de saber qu… |
| `AccionesEnCurso.cs` | 92 | AccionesEnCurso, Accion | Ronda 13 (puntos 2 y 3): registro de "que esta haciendo ahora cada soldado" cuando la accion tarda (reanimar, curar, det… |
| `Reanimacion.cs` | 53 | Reanimacion | Ronda 13 (puntos 1 y 8): UNICO camino para revivir a un soldado caido. Lo usan la tecla [E], la habilidad del medico ([C… |
| `PlayerInputDriver.GestoMoverAliado.cs` | 52 | PlayerInputDriver | PlayerInputDriver (parte): bug #205 ("si mantengo sobre un aliado y mantengo apretada la barra espaciadora y muevo el cu… |
| `MandoFps.cs` | 39 | MandoFps | Lectura del gamepad para la vista en primera persona. El juego lee el teclado directo (no usa InputActions), asi que el … |
| `PossessionService.cs` | 28 | PossessionService | Ejecuta la transferencia de control y la anuncia. El cuerpo abandonado no se destruye ni se congela: su AiBrain se react… |
| `PlayerInputDriver.Registro.cs` | 19 | PlayerInputDriver | Servicio unico de la escena: se registra al activarse en vez de que cada consumidor lo busque con un barrido. El suite (… |

## Presentation — 143 scripts, 28,787 lineas

> Todo lo que se ve y se oye en el mundo: VFX, audio, marcadores, pools visuales.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `MinimapIcon.cs` | 1041 | MinimapIcon | Circulo chato que representa a un soldado/vehiculo en el minimapa. Vive en su propia capa (Minimap), que la cámara princ… |
| `AudioDirector.cs` | 800 | SfxChannel, PerfilEspacial, VoiceState | Canales de mezcla (item 186). Van a nivel de namespace y no anidados en AudioDirector por la misma razon que SfxKind viv… |
| `ImpactFx.cs` | 789 | ImpactFx, FxMode, ImpactFxPool | Mini-explosion al impactar: una esfera que se agranda rapido y despues se achica hasta desaparecer, en el punto exacto d… |
| `OrderMarkerFx.cs` | 780 | OrderMarkerFx | Pedido explicito: "en el caso de la orden no quiero un cilindro en destino, quiero un sistema de particulas". Estallido … |
| `GenericSfx.cs` | 720 | SfxKind, GenericSfx | Los miembros nuevos van SIEMPRE al final: el valor entero de cada uno es lo que quedaria guardado si alguna vez se seria… |
| `AjustesDeNivelR19.cs` | 646 | AjustesDeNivelR19, Cara, Zona | Ronda 19, punto 4 "Vestir exterior servidores" (Docs/PLAN_R19_v2.md, 3.4, tareas F1-F2). Parche de RUNTIME (las escenas … |
| `PauseController.cs` | 640 | PauseController | Pausa con [ESC]: congela el tiempo (Time.timeScale=0) y muestra el panel de pausa, con un sub-panel de "Configuraciones"… |
| `AjustesDeNivelR20.cs` | 563 | AjustesDeNivelR20 | Ronda 20, punto 4 de Docs/COLA_PENDIENTES.md: "emprolijar totalmente la zona final" (objetivo 6: la azotea de la mansion… |
| `AjustesDeNivelR17.cs` | 555 | AjustesDeNivelR17, ParpadeoDeLeds, ServidoresVivosR17 | Ronda 17, pedidos 3 y 10 (plan 2.7): vida en la sala de servidores (interior) y en su fachada (exterior). Mismo patron q… |
| `MainMenuController.cs` | 544 | MainMenuController | Menú de inicio: [Jugar] carga la escena de gameplay, [Salir] cierra el juego (o sale de Play mode si esto corre en el Ed… |
| `AnimacionDeAccion.cs` | 495 | TipoAccion, AnimacionDeAccion, AnimacionDeAccionSoldado | Bug #067: animacion para TODA accion de un soldado (curar, revivir, plantar carga, operar un panel, hackear, reparar, re… |
| `Fragmentador.cs` | 469 | Fragmento, Fragmentador, Lote | Ronda 12: "quiero fisicas... que las cosas se destruyan de a piezas reales, que se fragmente". Antes un obstaculo que co… |
| `SfxSintetico.cs` | 459 | SfxSintetico | Sintesis por codigo de los sonidos de combate que no tienen grabacion real (ronda 7): explosion, cohete, granada, cuchil… |
| `UnitLocatorCylinder.cs` | 458 | UnitLocatorCylinder | Pedido explicito: reemplazar los cilindros localizadores por un gizmo de ROMBO (dos capas: un rombo blanco de fondo, mas… |
| `ObstacleMarker.cs` | 427 | ObstacleMarker | Marca un cubo como "obstáculo" para que un proyectil lo detecte y el jugador tenga feedback distinto al pegarle a un obs… |
| `WorldUiDirector.cs` | 422 | WorldUiDirector | Un unico recorrido para TODA la UI de mundo (barras de vida, marcador de poseido, iconos de minimapa) mas nivel de detal… |
| `SoldierAnimatorDriver.cs` | 413 | SoldierAnimatorDriver | Traduce lo que el soldado YA hace a parametros del Animator. No decide nada: no mueve, no dispara, no cambia de estado. … |
| `SfxSintetico.Victoria2.cs` | 368 | SfxSintetico | #129: himno de victoria v2, sintetizado por codigo (nada descargado). ESTEREO, 44,1 kHz, ~38 s en Re mayor a 100 bpm, 15… |
| `CubeFxReactor.cs` | 358 | CubeFxReactor | Único puente entre el bus de eventos y lo que se ve/oye de un soldado. No decide nada de gameplay: solo reacciona. Se au… |
| `MusicDirector.cs` | 336 | MusicDirector, MusicaVictoriaRunner | G4: dos temas que se cruzan solos segun si hay combate cerca de la camara. Este prototipo no tiene pistas de musica impo… |
| `GameOutcomeController.cs` | 333 | GameOutcomeController | Pantallas de victoria y derrota: UI distinta para cada una (colores, texto) pero los mismos dos botones -- Reintentar (r… |
| `RetiroDeEnemigosCaidos.cs` | 330 | RetiroDeEnemigosCaidos, Fase, Cadaver | Pulido del nivel 2 (Sheets, Centro de datos: "estan durmiendo siesta"): los enemigos abatidos se quedaban tirados en el … |
| `AccionesEnCursoView.cs` | 322 | AccionesEnCursoView, BarraMundo | Ronda 13 (puntos 2 y 3). Dibuja lo que reporta AccionesEnCurso: * una BARRA DE CARGA en el mundo, en el punto medio entr… |
| `DecalPool.cs` | 312 | DecalKind, DecalDesvanecido, DecalAnclado | La quemadura del crater dura 25 s entera y se desvanece en los 35 s siguientes; despues se apaga y su lugar se reusa. |
| `DestruccionDeVehiculo.cs` | 307 | DestruccionDeVehiculo, ChapaVolante, CraterPool | Bug #072 (parte visual): explosiones con CRATER en el piso (que antes quedaba escondido bajo el asfalto), chapas que sal… |
| `DiamondGizmo.cs` | 303 | DiamondGizmo | Utilidad compartida para armar el gizmo de rombo que reemplaza a los cilindros localizadores. Pedido explicito: "esos ro… |
| `LoadingScreenController.cs` | 285 | DatosDelMapa, MapaDeCarga, LoadingScreenController | P11 (#130): lo que MapasDeCarga (Editor) deja en Mapa_<escena>.json: el recorrido de la escena normalizado (0..1, arriba… |
| `DebrisPool.cs` | 277 | DebrisPool, Debris | Escombros con presupuesto FIJO. Instanciar por evento haria que un combate masivo generase basura sin control y el recol… |
| `EngranajesDeAccion.cs` | 270 | EngranajesDeAccion, Engranaje, Muestra | Bug #066: "engranaje girando sobre el operador y sobre el interactuable". Por cada accion que reporta AccionesEnCurso (c… |
| `EntityStateDebugView.cs` | 270 | EntityStateDebugView | Pedido explicito: una esfera chica flotando arriba de cada soldado (aliado/enemigo), del vehiculo y de cada obstaculo, q… |
| `WeaponBackRack.cs` | 270 | WeaponBackRack | Pedido explicito: "quiero poder ver el soldado q manejo y sus armas en su espalda". Cuelga un cubo chico por cada arma d… |
| `PantallaDeResultado.cs` | 266 | PantallaDeResultado | Bug #064: "agrega una animacion, que no sea una pantalla de golpe, que tenga su fade o efecto". La pantalla de victoria/… |
| `EnemyAlertIndicatorView.cs` | 254 | EnemyAlertIndicatorView | Marca sobre la cabeza del enemigo que dice si ya te detecto o no. Sin esto no habia forma de saber, antes de que empiece… |
| `KillCylinderFx.cs` | 248 | KillCylinderFx | Marca el lugar donde cae un enemigo con un cilindro delgado que sube muy por encima del mapa y se desvanece solo. Mismo … |
| `GameplaySceneBootstrap.cs` | 244 | GameplaySceneBootstrap | Marca en el log de flujo que la escena de gameplay terminó de cargar (Start corre después de que todo el resto ya se con… |
| `VehicleFxReactor.cs` | 244 | VehicleFxReactor, VehicleSmokePuff | Reaccion visual/sonora propia del vehiculo al recibir daño. Antes un impacto solo bajaba una barra de vida en el HUD -- … |
| `RoleIconFactory.cs` | 241 | RoleIconFactory | Iconos chicos para el roster (abajo a la izquierda). Pedido explicito: "mas simplificado con iconos simples que descargu… |
| `UnitLabelView.cs` | 239 | UnitLabelView | C1: etiqueta al pie de cada unidad con su vida, su tipo (aliado / enemigo / vehiculo / interactuable) y, si es montable,… |
| `AjustesDeNivelNov08.cs` | 237 | AjustesDeNivelNov08, Vigilante, MarcaLuzAtenuada | Ajustes del nivel pedidos en los bugs #369, #375, #382, #387 y #392 (2026-11-08). Se aplican al cargar SC_Operacion* sob… |
| `TransparenciaDeOclusores.cs` | 234 | TransparenciaDeOclusores, Estado | Bug #219 ("me obstaculiza algo: aplica transparencia a lo que esta entre la camara y el seleccionado"): paredes, techos … |
| `SfxSintetico.Victoria.cs` | 231 | SfxSintetico | WP2 (#093): himno de victoria y salvataje, sintetizado por codigo (nada descargado). 26,5 s en Re mayor a 92 bpm, progre… |
| `CurandoAnimacion.cs` | 228 | CurandoAnimacion, Estado, AvisoCentral | Animacion de CURAR / REANIMAR (pedido del bug #8: "quiero que tenga una animacion de curarme"). Los soldados son de bloq… |
| `DestructibilidadDelNivel.cs` | 228 | DestructibilidadDelNivel, VigilanteDeDestruccion | #402 ("todos los objetos se tienen que poder destruir"): el nivel se arma por codigo y cada builder decidia por su cuent… |
| `PostFxDirector.cs` | 215 | PostFxDirector | Items 176 (aberracion cromatica por daño) y 178 (desenfoque de movimiento en el vehiculo). Los dos necesitan post-proces… |
| `CoverHologram.cs` | 214 | CoverHologram | Holograma de cobertura. Mientras el jugador mantiene [Shift] apuntando a una cobertura se muestra, ESTATICO y 90 % trans… |
| `FuentesDeAgua.cs` | 212 | FuentesDeAgua | Bug #008 (Sheets): "sumar shader (ambientacion de fuente de agua)". El agua de las fuentes era un cilindro con un color … |
| `IndicadorDeCaidos.cs` | 206 | IndicadorDeCaidos, Marca | Bug #10: "falta un indicador para saber que necesita reanimacion y ubicacion; en el minimapa debe parpadear". Por cada a… |
| `SfxSintetico.Operacion.cs` | 206 | SfxSintetico | Sintesis por codigo de los sonidos de la Operacion Cuartel (todo CC0 por construccion: se genera con matematica, no se d… |
| `SpriteFx.cs` | 204 | SpritesReales, SpriteFx | Ronda 12: los impactos de granada/canon eran una esfera de color y las marcas en el piso, quads grises lisos (placeholde… |
| `HealthBarView.cs` | 202 | HealthBarView | Barra de vida flotante sobre un soldado. Sube y baja con la vida y siempre mira a la cámara activa (billboard) — sirve i… |
| `SoldierMeleeAnim.cs` | 197 | SoldierMeleeAnim | Animacion del golpe de cuchillo ([F]), procedural y por CODIGO sobre el esqueleto humanoide. Pedido explicito: "la anima… |
| `KillFeedbackDirector.cs` | 196 | KillFeedbackDirector | Un solo lugar que decide como se comunica una baja. Estaba repartido (el kill feed apilaba lineas por su cuenta, la miri… |
| `DianaDeObjetivo.cs` | 191 | DianaDeObjetivo | Bug #096: "una diana sobre el enemigo al que mandas atacar". Marca de blanco sobre la cabeza del enemigo elegido: dos an… |
| `SonidosDeOperacion.cs` | 190 | SonidosDeOperacion | Sonidos "vivos" del nivel, todos generados por codigo (ver SfxSintetico.Operacion): como cada uno es un AudioSource 3D c… |
| `VehicleMountIndicator.cs` | 186 | VehicleMountIndicator | Cuando le apuntás a un vehículo, muestra una flecha (cilindro + cono, apuntando de arriba hacia abajo) sobre el vehículo… |
| `RachaDeBajas.cs` | 183 | RachaDeBajas | Bug #079: "carteles DOBLE/TRIPLE/PENTA KILL; con 5 seguidas, mas velocidad y doble dano". 3 = TRIPLE KILL, 4 = CUADRUPLE… |
| `AttackLineManager.cs` | 181 | AttackLineManager | Línea roja entre un soldado y el enemigo al que le está disparando mientras está en estado Attack. Revisa a todo el mund… |
| `FloatingDamageTextManager.cs` | 181 | FloatingDamageTextManager, Entry | Numero de daño que sube y se desvanece sobre el objetivo golpeado. Antes no habia ninguna confirmacion visual de cuanto … |
| `FlechaDeOleada.cs` | 179 | FlechaDeOleada | WP10 (#101): la flecha roja que anuncia por donde entra una oleada. Una flecha grande (12 m) en el piso, apoyada sobre l… |
| `ArmaEnLaMano.cs` | 178 | ArmaEnLaMano | Del plan del usuario: "Los soldados no tienen armas. Deberian tener armas". Armas tenian: WeaponVisual existe en todos d… |
| `HudIconFactory.cs` | 175 | HudIconFactory | Iconos chicos para el HUD de abajo a la derecha (cuchillo/granada/ recarga). Pedido explicito: "q use iconos... intenta … |
| `SparkleBurstFx.cs` | 175 | SparkleBurstFx | Estallido generico de particulas de un solo uso, pooleado con tope duro (mismo criterio que OrderMarkerFx/DebrisPool/Imp… |
| `MiraOptica.cs` | 172 | MiraOptica | La optica del arma en primera persona. El zoom que ya existia angosta el FOV de la camara principal (60 -> 25): eso acer… |
| `ParticleMaterialFactory.cs` | 172 | ParticleMaterialFactory | Fuente unica de materiales para ParticleSystem con blend alfa real y colorOverLifetime funcionando de verdad. BUG REAL e… |
| `Feedback.cs` | 171 | Feedback, WorldTag | Punto unico de feedback de las ACCIONES del juego. Pedido de pulido: un solo canal por accion. Feedback.Accion = sonido … |
| `MinimapAttackerRings.cs` | 164 | MinimapAttackerRings, RingState | Usa un material simple para que se vea el color |
| `OrderLineManager.cs` | 160 | OrderLineManager, Linea | Linea del soldado a su destino mientras dure una orden de movimiento simple en RTS. El marcador (OrderMarkerFx) ya dice … |
| `SiluetasDeMinimapa.cs` | 160 | SiluetaMinimapa, SiluetasDeMinimapa | Marcador opcional: un builder puede agregarlo a cualquier objeto con BoxCollider para que su silueta aparezca en el mini… |
| `BarraDeVidaVehiculo.cs` | 157 | BarraDeVidaVehiculo | Ronda 13 (punto 9): los tanques tambien tienen barra de vida. HealthBarView es solo de soldados (se ata con GetComponent… |
| `SafeMaterial.cs` | 157 | SafeMaterial | Fuente unica y a prueba de fallos para materiales solidos de FX (anillos, marcadores, impactos, debris, indicadores...).… |
| `InteractGearMarker.cs` | 154 | InteractGearMarker | Pedido explicito: "que no aparezca texto sino arriba un rombo pero con imagen de un engranaje para saber que es interact… |
| `SquadStateIndicatorView.cs` | 154 | SquadStateIndicatorView | AiStateChangedEvent se publicaba en cada cambio pero nadie lo consumia visualmente del lado propio: el jugador no sabia … |
| `TrayectoriaGranadaView.cs` | 152 | TrayectoriaGranadaView | Vista previa de la granada mientras se MANTIENE [G]: la curva exacta (la misma simulacion que usa la granada de verdad, … |
| `SoldierGrenadeAnim.cs` | 149 | SoldierGrenadeAnim | Animacion del lanzamiento de granada ([G]), procedural y por CODIGO sobre el esqueleto humanoide, en el mismo estilo que… |
| `CuchilloFx.cs` | 148 | CuchilloFx, TajoVisual | Presentacion del golpe de cuchillo ([F], ronda 7): el cuchillo aparece en la mano, barre un arco con estela, suena el ta… |
| `RagdollDeExplosion.cs` | 146 | RagdollDeExplosion, Hueso | Ragdoll fisico (item 55) para los soldados que MUEREN por una explosion: en vez de la animacion de muerte, el esqueleto … |
| `OndasDeRotor.cs` | 144 | OndasDeRotor, Onda | Bug #075: ondas de viento circulares que se expanden por el piso bajo el helicoptero. Pool propio de 10 quads planos con… |
| `SelectionRingFx.cs` | 142 | SelectionRingFx | Anillo (cilindro chato) que sigue a un soldado seleccionado y pulsa a simple vista quién está elegido en la vista RTS. |
| `RevivePromptView.cs` | 141 | RevivePromptView | Cartel mundial "[Q] REVIVIR" sobre un aliado caido. Mismo patron que UnitLabelView (Canvas WorldSpace propio, billboard … |
| `MenuAmbiente.cs` | 139 | MenuAmbiente | Ambiente del menu principal (item 21): musica de fondo y un fondo tactico animado (mapa con cuadricula que se desplaza y… |
| `SfxSintetico.Perro.cs` | 136 | SfxSintetico, Resonador | Sonidos del perro enemigo y de los enemigos pesados/escudero (2026-11-13), sintetizados con un modelo fuente-filtro como… |
| `SubtitulosView.cs` | 134 | SubtitulosView, Renglon | PM2: los subtitulos de sonido ya no pasan por la cola de avisos del HUD: tienen su propia banda abajo, con hasta tres re… |
| `AjustesDeNivelOpus.cs` | 132 | AjustesDeNivelOpus | Revision Opus 5.5 del diseno del nivel (2026-11-11). Dos ajustes que se aplican en juego (el nivel se arma por codigo y … |
| `Luminaria.cs` | 131 | Luminaria | #104: duracion del parpadeo de la lampara agonizando (luz cosmetica, la funcional se apaga en el acto). |
| `LimpiezaDeEscena.cs` | 126 | LimpiezaDeEscena | Del plan del usuario: "Al re cargar la escena no se limpian los decals". Es cierto y no era solo de los decals. Los tres… |
| `PossessedMarkerView.cs` | 126 | PossessedMarkerView | En vista RTS el roster marcaba al poseido pero el mundo no: con la tropa dispersa habia que cruzar el nombre del roster … |
| `MuzzleLightPool.cs` | 120 | MuzzleLightPool, MuzzleFlashLight | Un destello plano pegado a la boca no ilumina nada. Una Light real encendida uno o dos frames cambia por completo la per… |
| `PatrolRouteLine.cs` | 119 | PatrolRouteLine | Marca el circuito de patrulla de un enemigo con una esfera por punto, en vez de un LineRenderer. Pedido explicito: la lí… |
| `PrevisualizacionDeCoberturas.cs` | 117 | PrevisualizacionDeCoberturas | Bug #189 ("al apuntar X soldados a coberturas, que se iluminen esas coberturas segun la cantidad de soldados y cercania,… |
| `CaidaDeCuerpos.cs` | 116 | CaidaDeCuerpos, Cuerpo, CuerpoEnRampa | Bug #421 ("hay cuerpos flotando, no deberia pasar"): un soldado muerto que queda en el aire (lo mataron colgado de la cu… |
| `SangreFx.cs` | 115 | SangreFx | Ronda 13 (T1): sangre de la cuchillada. Pedido del dueno: "particulas de sangre MUY visibles". Una rafaga de 48 particul… |
| `ShapeMarkerFx.cs` | 112 | ShapeMarkerFx, LiberarMaterialClonado | Bug #068: anillo de DESTINO. Anillo con barrido angular (estela que se apaga alrededor del circulo, una punta brillante … |
| `FuentesBelicas.cs` | 111 | FuentesBelicas | Ronda 12: dos fuentes belicas (OFL, Resources/UI/Fuentes) para TODOS los textos: menu inicial, tutorial y partida. Los ~… |
| `ObjectiveArrowIndicator.cs` | 109 | ObjectiveArrowIndicator | Pedido explicito: "en la base del soldado una flecha que indique hacia donde ir" -- un decal plano en el suelo, pegado a… |
| `SalaDespejadaEnRts.cs` | 109 | SalaDespejadaEnRts | Pedido 2026-11-07: "eliminar luces y vigas para vista desde arriba, en la zona de servidores y computadoras, SOLO en la … |
| `InteractHintView.cs` | 103 | InteractHintView | Pedido explicito: "cuando me acerco a un interactuable quiero abajo un texto que diga: Apreté [E] para entrar". El rombo… |
| `ObjectiveDiamondMarker.cs` | 103 | ObjectiveDiamondMarker | Pedido explicito: el mismo gizmo de rombo (fondo blanco + interior de color) que usan enemigos/aliados, pero AMARILLO y … |
| `SelectionRingManager.cs` | 103 | SelectionRingManager | Escucha SelectionChangedEvent y mantiene un anillo pulsante por cada soldado seleccionado, creándolos y destruyéndolos s… |
| `LimpiezaDeDuplicados.cs` | 102 | LimpiezaDeDuplicados, Clave | Bugs #002 y #003 (Sheets, Infiltrar): "corregir modelos duplicados o encimados" y "corregir colisiones de objetos (chequ… |
| `SombrasDeLuces.cs` | 101 | SombrasDeLuces | Bug #138 ("la luz no es real, no deberia pasar obstaculos"): las luces puntuales (farolas, luces de los edificios) proye… |
| `Subtitulos.cs` | 101 | Subtitulos, Tam | Subtitulos de sonido (accesibilidad, item 28): con la opcion activa, los sonidos que importan en combate (disparos, expl… |
| `AyudaDeCaido.cs` | 100 | AyudaDeCaido | Bug #253 ("quiero ver sus cadaveres y con animacion de pidiendo ayuda"): un aliado caido (todavia reviviable) se queda e… |
| `CaidaConExplosion.cs` | 100 | CaidaConExplosion | G1 (#66, 2026-12-15): "quedo flotando lo de arriba: deberia caerse y explotar en la caida". Cuando cae el soporte de alg… |
| `CascadaDeApoyos.cs` | 99 | CascadaDeApoyos | G1 (#77, 2026-12-15): "tire los muros y hay unas barritas arriba de las entradas: quitalas". Un dintel (la viga sobre el… |
| `AudioDucking.cs` | 98 | AudioDucking | Sordera momentanea tras una explosion muy cercana (item 181). Este proyecto no tiene AudioMixer (todos los clips se gene… |
| `AnuncioDeZonas.cs` | 97 | AnuncioDeZonas, Zona | Avisa en que bloque del nivel esta el jugador (el nivel mide 320 m de largo: sin esto no hay sensacion de avance). Al en… |
| `IndiceDeAdornos.cs` | 87 | IndiceDeAdornos, Entrada | Pedido "picos de ms con muchos cohetes": cada derrumbe (ObstacleMarker.OcultarAdornosHuerfanos) buscaba los adornos suel… |
| `SfxSintetico.Graves.cs` | 85 | SfxSintetico | WP2 (#072): graves de explosion/cañon y chapa de la destruccion de un vehiculo. Todo sintetizado por codigo (determinist… |
| `ArbolDeTerreno.cs` | 80 | ArbolDeTerreno | Bug #037/#038 (2026-12-14): "todo es destructible, los arboles tambien". Un arbol del Terrain no es un GameObject: solo … |
| `LuminariasEnRts.cs` | 80 | LuminariasEnRts | Bug #43 (2026-12-14): "En RTS quita las luminarias". Vistas desde arriba, los apliques, faroles, farolas y guirnaldas so… |
| `CursorContextual.cs` | 79 | CursorTipo, CursorContextual | Ronda 11 (punto 16): en RTS, con soldados seleccionados, el cursor cambia al apuntar algo con lo que se puede interactua… |
| `TomaDeVictoria.cs` | 79 | TomaDeVictoria | Bug #220 ("mejora la toma de camara"): al ganar, la camara quedaba pegada al hombro del soldado que manejabas. Ahora hac… |
| `PisoInteractableHighlight.cs` | 77 | PisoInteractableHighlight | Pedido explicito: "los interactuables en el piso resalten con un cilindro para saber que es interactuable, solamente al … |
| `SfxSintetico.Francotirador.cs` | 76 | SfxSintetico, SniperFx | Bug #241 ("el disparo del francotirador deberia tener un efecto visual y sonoro especial y la recarga un efecto sonoro f… |
| `RutaAlObjetivo.cs` | 73 | RutaAlObjetivo | Pedido explicito: "quiero q al mantener C se muestre un destino, una linea del camino hacia el objetivo". A diferencia d… |
| `CuchilladaLenta.cs` | 72 | CuchilladaLenta | Bug #274: "al dar una cuchillada el tiempo se relentiza y se escucha un desgarro, un buen efecto sonoro; mata de una cuc… |
| `ChispasDeMetal.cs` | 70 | ChispasDeMetal | Chispas de una bala contra metal (el escudo del escudero): una rafaga de cubitos incandescentes que sale disparada por l… |
| `ImpactCubes.cs` | 61 | ImpactSurface, ImpactCubes | Impacto de un proyectil, en cubitos (pedido: "si es soldado cubitos de distintos tamaños rojos, si es piso verde y si es… |
| `InteractableDiamond.cs` | 61 | InteractableDiamond | — |
| `FeedbackDeRevivir.cs` | 58 | FeedbackDeRevivir | Bug #089: "quiero un sonido gratificante y anillos en el piso al revivir". Reanimacion.Revivido es el camino UNICO de fi… |
| `LuzTitilante.cs` | 58 | LuzTitilante | Luz de fuego / farol viejo: la intensidad oscila con ruido suave (nunca se apaga del todo) y, si tiene `Llama`, esa mall… |
| `LightProp.cs` | 50 | LightProp | Objeto liviano (un bidon, una caja) que se vuelca al ser atropellado por el vehiculo. El tanque atravesaba el escenario … |
| `BalizaPulsante.cs` | 49 | BalizaPulsante | Baliza que late: la luz (y la malla emisiva, si tiene) suben y bajan de forma pareja. Sirve para el refugio del rehen (c… |
| `BattleManager.cs` | 49 | BattleManager | Condición de victoria: cuando todos los enemigos de la lista mueren y todavía queda algún soldado propio vivo, muestra l… |
| `MatorralDeTerreno.cs` | 49 | MatorralDeTerreno | Bug #046 (2026-12-14): "los arboles y arbustos tambien deben ser destruibles". Los arbustos grandes y medios de SC_Gamep… |
| `MinigunFx.cs` | 49 | MinigunFx | Particulas y "feeling" de los disparos de la minigun del enemigo pesado (pedido 2026-11-07: "que tenga particulas sus di… |
| `BrazoIk.cs` | 48 | BrazoIk | IK analitico de dos huesos para el brazo derecho, en el espacio del soldado (derecha, arriba, adelante). No depende de l… |
| `ColisionesDeLaCiudad.cs` | 48 | ColisionesDeLaCiudad | Coherencia de la ciudad (2026-11-06): el barrido de piezas grandes sin collider encontro props macizos que se atravesaba… |
| `PolvorinSinCartelFlotante.cs` | 47 | PolvorinSinCartelFlotante | #61: "ese cartel quedo flotando". El Polvorin (4 barriles explosivos) lleva un mastil y un cartel amarillo "PELIGRO / EX… |
| `TitulosDeObjetosOcultos.cs` | 47 | TitulosDeObjetosOcultos | Pulido del nivel 2 (2026-11-07): "titulos de zonas innecesarias / titulos de nombres de objeto". Los letreros de texto f… |
| `LucesDelHelipuerto.cs` | 42 | LucesDelHelipuerto | Bug #063: "quiero puntitos de luminarias chiquitas donde aterriza el helicoptero". Balizas chiquitas alrededor del helip… |
| `OcultadorDeArma.cs` | 41 | OcultadorDeArma | Apaga los renderers del arma que el soldado lleva en la mano durante una animacion procedural (golpe de cuchillo, lanzam… |
| `FocoBarredor.cs` | 38 | FocoBarredor | Reflector de una torre: el haz barre de un lado a otro (yaw oscilante alrededor de `yawCentro`, con el cabeceo fijo haci… |
| `SafeMaterialTint.cs` | 38 | SafeMaterialTint | Reaplica un SafeMaterial.Create(color) a los Renderer hijos cada vez que el objeto se habilita. Existe para contenido de… |
| `SfxSintetico.Faro.cs` | 37 | SfxSintetico | #104: sonido del faro (Luminaria) al romperse: estallido de vidrio (crack seco + cascada de tintineos agudos) y el chisp… |
| `AjustesDeNivelNov11.cs` | 36 | AjustesDeNivelNov11 | Ajustes del nivel de los bugs #415 y #422 (2026-11-11). Lo recorre AjustesDeNivelNov08.ProcesarTransform, con el mismo r… |
| `TechoOcultable.cs` | 36 | TechoOcultable | Bug #289: la sala del centro de datos ahora tiene techo. Para que no tape la vista tactica (RTS, camara cenital) ni una … |
| `PrecalentadoDeCombate.cs` | 35 | PrecalentadoDeCombate | Bug #052/#053/#062 ("se me trabo todo", "se laguea muchisimo"): el profiler mostro que los tirones de 80-150 ms salian d… |
| `SfxSintetico.RafagaHeli.cs` | 34 | SfxSintetico | Bug #297 ("el sonido de disparos del helicoptero es molesto, reemplazalo por uno mejor"): antes cada bala de las dos ame… |
| `SfxSintetico.Fuentes.cs` | 32 | SfxSintetico | R17 (pendiente 2.8): murmullo de agua de las fuentes. Ruido filtrado en dos pasadas (un "shhh" grave y otro mas suave) c… |
| `MarcadorDeMision.cs` | 27 | MarcadorDeMision | Marcador de referencia para puntos clave de la mision (plaza, helipuerto, refugio del civil): sin Renderer ni Collider, … |
| `RomboVisibilidad.cs` | 22 | RomboVisibilidad | Pedido explicito: "en la cinematica se desactivan todos los rombos, todos". Un interruptor global unico en vez de que ca… |
| `EstructuraEnCaida.cs` | 8 | EstructuraEnCaida | Marca al pivote (y al corredor de la corrutina) de lo que esta cayendo (CaidaConExplosion): el derrumbe de otros obstacu… |

## Simulacion — 1 scripts, 121 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SimulacionBatallaBootstrap.cs` | 121 | SimulacionBatallaBootstrap | SC_Simulacion: escena aparte (no SC_Gameplay) para probar rendimiento y estabilidad con muchos soldados en pantalla a la… |

## Tutorial — 15 scripts, 5,172 lineas

> Modulo de ensenanza y su reproductor automatico.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `TutorialManager.cs` | 1975 | TutorialManager, Sub, Paso | Modulo de tutorial. Recorre 35 pasos en orden; cada paso tiene sub-pasos y cada sub-paso una BANDERA booleana (ver Tutor… |
| `AutoplayRegistro.cs` | 460 | LineaLog, MuestraAutoplay, CapturaAutoplay | Registro mecanico del reproductor automatico: todo lo que pasa en una corrida queda en disco, en formato pensado para qu… |
| `TutorialAutoPlayer.cs` | 422 | TutorialAutoPlayer | Reproductor automatico y cronometrado del tutorial (pedido: "quiero un script con timers para el tutorial que de manera … |
| `TutorialUI.cs` | 363 | TutorialUI | Cuadro de dialogo del tutorial (columna derecha, debajo del minimapa): TUTORIAL · PASO 3 / 17 DISPARAR                  … |
| `TutorialAutoPlayer.Radial.cs` | 348 | TutorialAutoPlayer | Gestos de las ordenes radiales, la seleccion en FPS, el tanque y la torreta fija. La mira es real (se gira al soldado y … |
| `TutorialManager.Simple.cs` | 292 | TutorialManager | Ronda 19 (Docs/PLAN_R19_v2.md, punto 3, tareas A2-A4): tutorial SIMPLE v2. Ocho pasos de UN gesto cada uno: camara · was… |
| `KeyCapView.cs` | 250 | TutorialTextures, Estado, KeyCapView | Texturas de teclas dibujadas por codigo (no hay assets: el tutorial se arma solo). Cada tecla es un RawImage con una de … |
| `VictoriaTutorial.cs` | 236 | VictoriaTutorial, Cubito, Confeti | Efecto de victoria y cierre del tutorial (paso 17): REPETIR TUTORIAL y VOLVER AL MENU |
| `TutorialAutoPlayer.Entrada.cs` | 206 | TutorialAutoPlayer | Gestos con teclado y mouse virtuales (ver EntradaVirtual): el juego los lee como si los hiciera una persona. |
| `TutorialBeacon.cs` | 183 | TutorialBeacon | Baliza del mundo para "mira aca": un anillo en el piso que pulsa y una etiqueta que siempre mira a la camara. Puede segu… |
| `EntradaVirtual.cs` | 130 | EntradaVirtual | Teclado y mouse VIRTUALES para el reproductor automatico del tutorial (item 95): el reproductor no llama a las APIs del … |
| `MarcaDeObjetivosEnMinimapa.cs` | 125 | MarcaDeObjetivosEnMinimapa, Marca | Pedido: "en el minimapa se vean los objetivos bien marcados". Cada baliza activa (TutorialBeacon) se dibuja en el minima… |
| `TutorialFlags.cs` | 85 | TutorialFlags | Todos los booleanos del tutorial, a la vista en el Inspector (componente TutorialManager > Banderas). El cuadro de dialo… |
| `TutorialLog.cs` | 57 | TutorialLog | Log claro del tutorial: una linea por INICIO de paso, por SUB-PASO cumplido, por PISTA mostrada y por PASO completado. S… |
| `CatalogoDelTutorial.cs` | 40 | CatalogoDelTutorial | Los objetos del tutorial que viven bakeados en SC_Tutorial, con referencias serializadas. Antes el tutorial y su corrida… |

## UI — 70 scripts, 14,023 lineas

> HUD y pantallas: mira, roster, minimapa, radial, menus, ajustes.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `MenuDeOrdenes.cs` | 1007 | ContextoRadial, MenuDeOrdenes | Contexto del radial: que categorias y opciones tienen sentido AHORA segun lo que se apunta. Las contextuales (curar al h… |
| `AimUI.cs` | 766 | AimUI | Retículo + prompt contextual: "F: Poseer a X" o "T: Ir aquí". También resalta el retículo cuando el disparo del jugador … |
| `MinimapFollow.cs` | 487 | MinimapFollow | Cámara cenital del minimapa: sigue al objetivo actual (soldado o vehículo poseído) desde arriba, mirando siempre hacia a… |
| `WeaponStatusView.cs` | 446 | WeaponStatusView | HUD fijo (no depende de apuntar a nada) con qué arma tenés, cuánta munición te queda y una barra de recarga/enfriamiento… |
| `RadialIconFactory.cs` | 430 | RadialIconFactory | Pedido explicito: "para el radial, para todas las opciones, quiero texto chico e iconos grandes, descriptivos y claros".… |
| `RosterRowView.cs` | 425 | RosterRowView | Una fila del roster = un prefab por soldado. Pedido explicito: "un prefab para cada caso... con puntero al soldado... si… |
| `EstiloDeAjustes.cs` | 396 | EstiloDeAjustes, SliderDeAjuste, InterruptorDeAjuste | Aspecto y respuesta de la pantalla de Configuraciones. Pedido explicito: "la UI de scrolls corrigela, que sea mejor; tod… |
| `TurretAimView.cs` | 375 | TurretAimView, TipoDeImpacto, Impacto | HUD propio del artillero. Como artillero se usaba la misma mirilla de infanteria, que no comunica lo unico que importa e… |
| `AyudasContextuales.cs` | 370 | AyudasContextuales, Def | Ayudas contextuales (2026-12-14): imagenes animadas simples que muestran QUE HACER en el momento justo. El unico texto e… |
| `LayoutDeAjustes.cs` | 354 | LayoutDeAjustes, Resultado, Fila | Acomoda toda la pantalla de Configuraciones en una sola tarjeta de dos columnas, en tiempo de ejecucion (las posiciones … |
| `MirillaView.cs` | 353 | MirillaView | La mirilla que se ve al mantener el clic derecho (apuntar con zoom). Antes el "zoom" agrandaba x4 el anillo de la mira (… |
| `VehicleStatusView.cs` | 339 | VehicleStatusView | HUD que reemplaza al de arma en cuanto se sube al vehículo: velocímetro, barra de vida del vehículo y quién está de arti… |
| `HudDeTanqueSimple.cs` | 296 | HudDeTanqueSimple, Marca | Bug #374 (2026-11-08): "la barra de vida que aparezca en el centro abajo y oculta lo de los aliados temporalmente mientr… |
| `ControlsTable.cs` | 294 | ControlContext, ControlEntry, ControlsTable | Los seis contextos de entrada reales. Son flags porque un mismo atajo puede leerse en varios (por ejemplo [TAB], que se … |
| `SelectedSoldierUI.cs` | 270 | SelectedSoldierUI, Row | Roster de la escuadra: resalta al soldado poseído y a los seleccionados en vista RTS. Solo escucha el bus, nunca decide … |
| `MarcaDeImpacto.cs` | 265 | MarcaDeImpacto | Bug #059: "quiero que cuando impacte el proyectil, alrededor tenga rayitas, como indicando que el impacto llego al enemi… |
| `MiraDeTorreta.cs` | 258 | MiraDeTorreta | La mira del ARTILLERO del tanque / metralleta (pedido: "se vea la mira, la torreta no se ve bien donde apunta; el radial… |
| `AlertQueue.cs` | 257 | AlertPriority, PendingAlert, AlertQueue | Prioridad de un aviso. El orden de los valores ES la regla de desempate, asi que no se reordena ni se le meten valores n… |
| `PanelAjustesExtra.cs` | 252 | PanelAjustesExtra, SelectorSfx | Arma y viste la pantalla de Configuraciones. Los sliders y toggles ya estan en la escena (PauseController les conecta el… |
| `AvisoUnico.cs` | 249 | AvisoUnico, Aviso, Fijado | EL UNICO lugar de la pantalla donde aparecen los textos sorpresivos (abajo al centro). Antes cada vista ponia su cartel … |
| `PanelDeMando.cs` | 246 | PanelDeMando, Paso | WP10 (#101): el panel de INSTRUCCIONES del mando tactico (arriba a la derecha, bajo el minimapa). Una lista corta de pas… |
| `TablaDeControles.cs` | 246 | TablaDeControles | Tabla de CONTROLES de la pausa (bug #100): reemplaza el bloque de texto unico de ~110 lineas (que se cortaba y se pisaba… |
| `CartelVolverView.cs` | 224 | IObjetivoParaVolver, CartelVolverView, FuenteMision | Ronda 13 T10: lo que necesita el cartel «DEBES VOLVER A LA GUERRA» de cualquier director (Mision = nivel 1, Operacion = … |
| `DamageVignetteView.cs` | 222 | DamageVignetteView | Viñeta negra granulada que se degrada hacia el centro (oscura en los bordes, transparente en el medio) y destella cada v… |
| `LowHealthPulseView.cs` | 206 | LowHealthPulseView | Pulso rojo en los bordes de la pantalla + latido sonoro cuando al soldado poseido le queda poca vida. Hasta ahora la uni… |
| `ScreenFlashView.cs` | 202 | ScreenFlashView | Destello a pantalla completa, reutilizable para dos cosas distintas que necesitaban lo mismo (items 181 y 184 del backlo… |
| `FondoOpaco.cs` | 188 | FondoOpaco | Del plan del usuario, tres renglones que piden lo mismo: "El cartel de F poseer a soldados fondo opaco para saber q es i… |
| `OffscreenAllyMarkerView.cs` | 188 | OffscreenAllyMarkerView | Item 63: marcas en el borde apuntando a los aliados que quedaron fuera de encuadre. En primera persona el jugador perdia… |
| `VehicleKeysPanel.cs` | 185 | VehicleKeysPanel | Panel de TECLAS dentro del vehiculo (pedido: "cuando estes en el tanque aparezcan las teclas para decir que salgan todos… |
| `KeyRebindView.cs` | 183 | KeyRebindView | La mitad visible del item 208. KeyBindings guarda y resuelve los mapeos, pero sin esto el jugador no tiene forma de camb… |
| `DamageDirectionView.cs` | 175 | DamageDirectionView | Marca en el borde de pantalla que apunta hacia de donde vino el ultimo golpe. Antes, recibir un disparo desde fuera de c… |
| `Diagramador.cs` | 171 | Diagramador | Del plan del usuario, dos renglones distintos que resultaron ser el mismo defecto: "EN la pantalla de ganar y perder. Lo… |
| `CapasDeHud.cs` | 152 | CapasDeHud | MODO TANQUE: dentro del tanque solo se ven los 3 soldados con su vida (Roster), la vida del tanque y la municion del can… |
| `PanelAjustesExtra.PM2.cs` | 142 | PanelAjustesExtra | PM2 (consigna): Configuraciones con a) IDIOMA Es/En (aplica al instante: Loc.Poner reescribe todos los Text vivos), b) T… |
| `AjustesDeJuego.cs` | 134 | AjustesDeJuego | Opciones que no tenian donde vivir: pantalla completa, resolucion, calidad, paleta para daltonismo y HUD minimo. Se guar… |
| `CartelDeRacha.cs` | 133 | CartelDeRacha | Bug #079: carteles de bajas seguidas tipo LoL (DOBLE / TRIPLE / CUADRUPLE / PENTA KILL) y el aviso fijo de la FURIA. Pan… |
| `TeclasEnPantalla.cs` | 128 | TeclasEnPantalla, Reg | PM2 (actualizacion dinamica de inputs): todo texto del juego nombra las teclas con su letra POR DEFECTO entre corchetes … |
| `FlechaDeObjetivo.cs` | 126 | FlechaDeObjetivo | Bug #048: "quiero una flechita igual que las de los aliados pero para el helicoptero, que me diga donde esta y me vaya d… |
| `PerfHudView.cs` | 123 | PerfHudView | Item 235: panel de diagnostico en vivo. El backlog lo ponia ULTIMO, con dependencias en 229 y 234. La dependencia esta a… |
| `KillFeedView.cs` | 117 | KillFeedView | "SOLDADO ABATIDO": texto grande, rojo/naranja, que explota (overshoot de escala + sacudida) y se desvanece en 2 segundos… |
| `GroupCardsView.cs` | 116 | GroupCardsView | Item 215: tarjetas de grupo de control. Los grupos (Ctrl+1..9) existian pero eran INVISIBLES: el jugador tenia que acord… |
| `TextoSoloMision.cs` | 116 | TextoSoloMision | Pedido de pulido de UI: "eliminar textos: todos los textos exceptuando el de mision, y el de mision con las minimas pala… |
| `CirculoDeProgreso.cs` | 115 | CirculoDeProgreso | Anillo de progreso 0-1 reutilizable: un circulo de fondo (siempre entero) mas un circulo de relleno encima (Image.type=F… |
| `AjustesDeJuego.Graficos.cs` | 111 | AjustesDeJuego, NivelDeIluminacion | Requisito de la entrega: el menu de opciones debe permitir cambiar EN PARTIDA resolucion, calidad grafica, iluminacion y… |
| `ButtonSfx.cs` | 111 | ButtonSfx | Pedido explicito: "todos los botones deben tener un sonido al apuntar al boton y otro sonido al hacerle click". Un solo … |
| `OffscreenKillMarkerView.cs` | 108 | OffscreenKillMarkerView | Las bajas fuera de encuadre solo llegaban por el feed de texto, que se pierde entre el resto de la informacion. Una flec… |
| `IndicadorDeExposicion.cs` | 106 | IndicadorDeExposicion | Icono chico abajo al centro (antes un cartel de texto): dice si el soldado que manejas esta a la LUZ (los enemigos te ve… |
| `MilitaryButtonSkin.cs` | 103 | MilitaryButtonSkin | Pedido explicito: "imagen low-poly futurista belico" para el fondo de los botones, y "mejorar el arte de la UI" en gener… |
| `EngranajeDeRevivir.cs` | 101 | EngranajeDeRevivir | Ronda 13 (T5, decision D7): el UNICO feedback visual del revivir del jugador (y del medico). Un engranaje de 64 px centr… |
| `PanelDeDano.cs` | 100 | PanelDeDano | Logica de la seccion "DAÑO" de Configuraciones (pedido 2026-11-13; Ronda 13 T3: ya NO es una tarjeta suelta pegada al co… |
| `ModoDiosView.cs` | 97 | ModoDiosView | Cartel fijo "MODO DIOS [F4]" mientras nadie de tu bando recibe dano: se ve siempre para que nadie juegue una partida ent… |
| `RosterView.cs` | 96 | RosterView | Arma el roster instanciando UN prefab de fila (RosterRowView) por soldado del equipo del jugador -- pedido explicito: "u… |
| `PhaseBannerView.cs` | 94 | PhaseBannerView | Cartel grande centrado al completar una fase ("Felicidades, terminaste la Fase 1..."), con una animación de tamaño (lerp… |
| `HeadshotPopup.cs` | 91 | HeadshotPopup | Bug #044: el "HEADSHOT" salia como etiqueta en el mundo, pegada a la cabeza del enemigo: a 30 m eran 4 pixeles rojos al … |
| `ModeToastView.cs` | 91 | ModeToastView | Aviso breve del modo al que se acaba de pasar ("VISTA RTS" / "VISTA FPS"). Antes, el cambio de modo era un corte de proy… |
| `DeadNoticeView.cs` | 90 | DeadNoticeView | Cartel "Está muerto" que aparece al intentar poseer a un aliado caído (F1/F2/F3 o apuntando), y se desvanece solo en 3 s… |
| `PlayerHealthView.cs` | 90 | PlayerHealthView | Vida del soldado que estás manejando ahora mismo. Antes no existía: la única forma de saber cuánta vida te quedaba era b… |
| `PanelDeReasignacion.cs` | 89 | PanelDeReasignacion | PM2: acomoda la pantalla de REASIGNAR CONTROLES. El panel que arma el Editor pone 27 filas en dos columnas (la tercera q… |
| `RespawnPromptView.cs` | 87 | RespawnPromptView | Pedido explicito: "cuando muera quiero que aparezca que diga apreta barra espaciadora para reaparecer y ese cuadro vibre… |
| `ImpactoEnVehiculoView.cs` | 84 | ImpactoEnVehiculoView | Bug #398 ("me falta feedback sonoro y visual de cuando me impactan los proyectiles enemigos"): el daño al soldado tiene … |
| `EstadoIconFactory.cs` | 83 | EstadoDeFila, EstadoIconFactory | Iconos de estado del soldado para el roster (arriba de cada tarjeta): calmado / atacando / interactuando. Formas blancas… |
| `AliadosSinEstorbo.cs` | 80 | AliadosSinEstorbo | Con la camara sobre el hombro, un aliado (vivo o caido) que se para pegado a la camara llenaba media pantalla con un blo… |
| `HudPulido.cs` | 72 | HudPulido | Ajustes de HUD que valen para TODAS las escenas de juego (gameplay, tutorial, pruebas) sin tocar cada constructor de esc… |
| `SpriteBlanco.cs` | 70 | SpriteBlanco | BUG REAL, y afectaba a TODAS las barras del juego a la vez. Una Image de uGUI con type = Filled solo respeta fillAmount … |
| `TextoMinimo.cs` | 69 | TextoMinimo | Pedido: "el texto de mision con las minimas palabras posibles". Los directores de nivel arman frases largas ("Avanza ent… |
| `MissionStatusView.cs` | 66 | MissionStatusView | Cuántos enemigos quedan y cuántos de los tuyos siguen vivos. Antes no había forma de saberlo: se peleaba a ciegas, sin s… |
| `SelectionCountView.cs` | 63 | SelectionCountView | Cuantos hay seleccionados, en un numero grande y propio -- antes solo aparecia al final del texto de ayuda de RTS, mezcl… |
| `SpriteDeTriangulo.cs` | 57 | SpriteTriangulo | Ronda 12: las flechas del HUD (aliados fuera de encuadre, bajas) eran rectangulos lisos de 16x22. Deben ser triangulos. … |
| `FondoOpacoLink.cs` | 44 | FondoOpacoLink | BUG REAL ("la UI que solapa feo" -- cajas negras vacias que se quedaban pegadas en pantalla): FondoOpaco.Poner cuelga el… |
| `InstructionBannerView.cs` | 43 | InstructionBannerView | Texto persistente abajo-centro: qué tecla apretar ahora, o que no hay nada que hacer. Lo actualiza quien conduce el fluj… |

## Vehicles — 11 scripts, 3,098 lineas

> Tanque, asientos, torretas y ametralladoras fijas.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Vehicle.cs` | 1064 | Vehicle | Vehículo con 4 asientos: conductor, artillero y dos pasajeros. Los soldados que suben quedan ocultos (su cuerpo se desac… |
| `TurretWeapon.cs` | 604 | TurretWeapon, AmmoType | Arma montada en el vehículo: gira sola (no con el chasis) y dispara proyectiles del mismo pool que las armas de mano. |
| `TurretAI.cs` | 330 | TurretAI | Apuntado automático de la torreta cuando no hay un artillero humano adentro: busca al enemigo vivo más cercano en rango,… |
| `VehicleBrain.cs` | 327 | VehicleBrain | Conduce el vehículo solo cuando nadie lo está manejando a mano. Recibe una orden de ir a un punto (clic derecho) y gira … |
| `TorretaFija.cs` | 264 | TorretaFija | AMETRALLADORA FIJA: los emplazamientos del mapa (P_Env_Emplazamiento_MG, en las torres y los bunkers) dejan de ser decor… |
| `VehicleMotor.cs` | 177 | VehicleMotor | Motor del vehículo: acelera y frena de forma progresiva (no es instantáneo como el motor de un soldado), y gira más rápi… |
| `Atropello.cs` | 147 | Atropello | Atropellar con el vehiculo en movimiento. KnockNearbyProps ya hacia este barrido para los objetos livianos (bidones, caj… |
| `VehicleAudioFeedback.cs` | 108 | VehicleAudioFeedback | El vehiculo era completamente mudo: ninguna realimentacion sonora de que estabas conduciendo ni de a que velocidad ibas.… |
| `DetachedTurretFlight.cs` | 49 | DetachedTurretFlight | El cañon desprendido en la explosion final: sale hacia arriba con algo de giro y cae. Gravedad a mano, no Rigidbody -- e… |
| `HitboxDeImpacto.cs` | 23 | HitboxDeImpacto | Marca un collider que existe SOLO para que le puedan pegar -- no es un obstaculo real. NavService.BlocksMovement lo excl… |
| `VehicleSeatRole.cs` | 5 | VehicleSeatRole | — |

## View — 12 scripts, 1,503 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaWorld.cs` | 472 | CursadaWorld | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaWindshieldRig.cs` | 183 | CursadaWindshieldRig | VFXFinal · WP-28 · efectos de cursada (U-03) · transparente: parabrisas con nieve y limpiaparabrisas (Cristal) |
| `CursadaOutlineRig.cs` | 177 | CursadaOutlineRig | VFXFinal · WP-28 · efectos de cursada (U-03) · interactivo 1: Outline al apuntar (SI_Outline) |
| `CursadaTracksRig.cs` | 174 | CursadaTracksRig | VFXFinal · WP-28 · efectos de cursada (U-03) · interactivo 2: huellas en la nieve (camino.vfx + cámara de pisadas) |
| `UrpFullScreenPassOutput.cs` | 124 | UrpFullScreenPassOutput | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `WiperTrail.cs` | 98 | WiperTrail | VFXFinal · efectos de cursada (U-03) · CU-03: zona que el limpiaparabrisas deja sin nieve |
| `CursadaBindingAsset.cs` | 56 | CursadaBindingAsset | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaProximityHighlight.cs` | 52 | CursadaProximityHighlight | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaLayers.cs` | 51 | CursadaLayers | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaPatrolLights.cs` | 48 | CursadaPatrolLights | VFXFinal · cursada dentro del juego (G-D) · CU-04: destello de las luces del patrullero (vista) |
| `CursadaCameraFollow.cs` | 37 | CursadaCameraFollow | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaFacing.cs` | 31 | CursadaFacing | VFXFinal · WP-28 · efectos de cursada (U-03) |
