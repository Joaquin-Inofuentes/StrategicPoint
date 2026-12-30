# Mapa de estado estatico

> Este proyecto corre con **"Enter Play Mode sin recarga de dominio"**: los `static` sobreviven de una
> partida a la siguiente dentro de la misma sesion de Editor. Cualquier estatico mutable que no se
> restablezca es una fuga de estado entre corridas — y la causa de los falsos fallos mas dificiles de
> encontrar.

**647 estaticos mutables fuera de `Editor/`:
65 cubiertos por `ReinicioDeEstaticos`,
369 en archivos con hook propio (hay que mirar si el hook cubre ESE campo),
y 213 sin nada.**

| Campo | Tipo | Donde | Quien lo restablece |
|---|---|---|---|
| `Count` | `int` | `CursadaCatalog.cs:69` | **nada** |
| `All` | `IReadOnlyList<PlannedSound>` | `SoundBankPlan.cs:26` | **nada** |
| `All` | `IReadOnlyList<LevelEffectRow>` | `LevelEffectTable.cs:135` | **nada** |
| `Count` | `int` | `LevelEffectTable.cs:138` | **nada** |
| `All` | `IReadOnlyList<PrefabSwapRule>` | `PrefabSwapRules.cs:42` | **nada** |
| `All` | `IReadOnlyList<TramoProfile>` | `TramoProfiles.cs:45` | **nada** |
| `Keys` | `IReadOnlyList<string>` | `GameInstallers.cs:13` | **nada** |
| `Count` | `int` | `EffectRoster.cs:61` | **nada** |
| `None` | `EntityId` | `EntityId.cs:23` | **nada** |
| `operator` | `bool` | `EntityId.cs:40` | **nada** |
| `Count` | `int` | `OutlineColorPresets.cs:22` | **nada** |
| `s_host` | `SpBridgeHost` | `SpBridgeBootstrap.cs:36` | hook propio *(revisar si cubre este campo)* |
| `s_panel` | `SpEffectsPanelHost` | `SpBridgeBootstrap.cs:37` | hook propio *(revisar si cubre este campo)* |
| `s_rootPrefab` | `GameObject` | `SpBridgeBootstrap.cs:38` | hook propio *(revisar si cubre este campo)* |
| `s_prefabLoaded` | `bool` | `SpBridgeBootstrap.cs:39` | hook propio *(revisar si cubre este campo)* |
| `s_listening` | `bool` | `SpBridgeBootstrap.cs:40` | hook propio *(revisar si cubre este campo)* |
| `Host` | `SpBridgeHost` | `SpBridgeBootstrap.cs:43` | hook propio *(revisar si cubre este campo)* |
| `Panel` | `SpEffectsPanelHost` | `SpBridgeBootstrap.cs:46` | hook propio *(revisar si cubre este campo)* |
| `IsRunning` | `bool` | `SpBridgeBootstrap.cs:48` | hook propio *(revisar si cubre este campo)* |
| `IsListening` | `bool` | `SpBridgeBootstrap.cs:51` | hook propio *(revisar si cubre este campo)* |
| `s_commandLine` | `int` | `SpIntegrationSwitch.cs:25` | hook propio *(revisar si cubre este campo)* |
| `s_override` | `int` | `SpIntegrationSwitch.cs:26` | hook propio *(revisar si cubre este campo)* |
| `HasOverride` | `bool` | `SpIntegrationSwitch.cs:46` | hook propio *(revisar si cubre este campo)* |
| `HardOff` | `bool` | `SpIntegrationSwitch.cs:49` | hook propio *(revisar si cubre este campo)* |
| `s_route` | `SpMetricsRoute` | `SpMetricsHarness.cs:22` | hook propio *(revisar si cubre este campo)* |
| `IsRunning` | `bool` | `SpMetricsHarness.cs:25` | hook propio *(revisar si cubre este campo)* |
| `IsRunning` | `bool` | `SpMetricsHarness.cs:87` | hook propio *(revisar si cubre este campo)* |
| `MainCount` | `int` | `SpSceneTable.cs:25` | **nada** |
| `SectorCount` | `int` | `SpSceneTable.cs:31` | **nada** |
| `s_service` | `SettingsService` | `SpSettingsHub.cs:18` | hook propio *(revisar si cubre este campo)* |
| `s_failed` | `bool` | `SpSettingsHub.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Loaded` | `bool` | `SpSettingsHub.cs:42` | hook propio *(revisar si cubre este campo)* |
| `AllCategoriesMask` | `uint` | `OutlineCameraSettings.cs:46` | **nada** |
| `CurrentFrame` | `int` | `OutlineCameraSettings.cs:75` | **nada** |
| `MaxLevel` | `int` | `DegradationLadder.cs:33` | **nada** |
| `AchievementCount` | `int` | `SettingsDefaults.cs:103` | **nada** |
| `GrenadeDropSeconds` | `float` | `Ps01_ExplosionBombardeoScenario.cs:46` | **nada** |
| `DissolveStartsAt` | `float` | `ShEl03_DisolucionScenario.cs:53` | **nada** |
| `PoolStartsAt` | `float` | `ShTr04_CharcoSangreScenario.cs:37` | **nada** |
| `ProjectRoot` | `string` | `UrpLegacyTouchTests.cs:426` | **nada** |
| `AllMessages` | `IEnumerable<Type>` | `ContractV2Tests.cs:233` | **nada** |
| `UrpActive` | `bool` | `Lg0102_PlayKit.cs:164` | **nada** |
| `UrpActive` | `bool` | `Lg03_Lg05_PlayRig.cs:72` | **nada** |
| `UrpActive` | `bool` | `Lg07Lg09_PlaySupport.cs:62` | **nada** |
| `UrpActive` | `bool` | `Lg08Lg10_PlaySupport.cs:68` | **nada** |
| `UrpActive` | `bool` | `Wp22PlayRig.cs:99` | **nada** |
| `UrpActive` | `bool` | `CaptureRig.cs:103` | **nada** |
| `nextId` | `int` | `Soldier.cs:18` | **nada** |
| `matInsignia` | `Material` | `SoldierLook.cs:60` | hook propio *(revisar si cubre este campo)* |
| `MaterialInsignia` | `Material` | `SoldierLook.cs:61` | hook propio *(revisar si cubre este campo)* |
| `matEnemigoVisible` | `Material` | `SoldierLook.cs:119` | hook propio *(revisar si cubre este campo)* |
| `matAliadoTenido` | `Material` | `SoldierLook.cs:225` | hook propio *(revisar si cubre este campo)* |
| `matMedico` | `Material` | `SoldierLook.cs:253` | hook propio *(revisar si cubre este campo)* |
| `paletaDeEscudero` | `Paleta` | `SoldierLook.cs:337` | hook propio *(revisar si cubre este campo)* |
| `ColorDeCubosEscudero` | `Color` | `SoldierLook.cs:346` | hook propio *(revisar si cubre este campo)* |
| `PlacaClara` | `bool` | `SoldierLook.cs:354` | hook propio *(revisar si cubre este campo)* |
| `ColorDePlacaEscudero` | `Color` | `SoldierLook.cs:355` | hook propio *(revisar si cubre este campo)* |
| `EmisionDePlacaEscudero` | `Color` | `SoldierLook.cs:356` | hook propio *(revisar si cubre este campo)* |
| `ColorDeChevronEscudero` | `Color` | `SoldierLook.cs:357` | hook propio *(revisar si cubre este campo)* |
| `MaterialDelEscuderoActual` | `Material` | `SoldierLook.cs:358` | hook propio *(revisar si cubre este campo)* |
| `matCivil` | `Material` | `SoldierLook.cs:424` | hook propio *(revisar si cubre este campo)* |
| `DescensoDeEscalonActivo` | `bool` | `SoldierMotor.cs:242` | **nada** |
| `AlejarseDeCargasActivo` | `bool` | `AiBrain.Cargas.cs:19` | **nada** |
| `Humanizada` | `bool` | `AiBrain.Disparo.cs:46` | **nada** |
| `proximoAvisoRadio` | `float` | `AiBrain.Granadas.cs:27` | **nada** |
| `ultimoAnuncioDeHerido` | `float` | `AiBrain.Herido.cs:36` | hook propio *(revisar si cubre este campo)* |
| `subImpactosContraParedes` | `IDisposable` | `AiBrain.ImpactosContraParedes.cs:18` | hook propio *(revisar si cubre este campo)* |
| `LineaDeTiroPivoteAPivote` | `bool` | `AiBrain.Sentidos.cs:48` | **nada** |
| `SeparacionActiva` | `bool` | `AiBrain.Separacion.cs:20` | **nada** |
| `SeparacionAlSeguirActiva` | `bool` | `AiBrain.Separacion.cs:21` | **nada** |
| `RadioDeCoberturaAMano` | `float` | `AiBrain.Tactica.cs:43` | **nada** |
| `DefaultVersionCobertura` | `int` | `AiBrain.Tactica.cs:49` | **nada** |
| `IAPausada` | `bool` | `AiBrain.Tactica.cs:147` | **nada** |
| `ultimoAvisoDeteccion` | `float` | `AiBrain.Tactica.cs:169` | **nada** |
| `ultimoAvisoDeSeguir` | `float` | `AiBrain.Tactica.cs:505` | **nada** |
| `RadioDeRegresoForzado` | `float` | `AiBrain.Tactica.cs:507` | **nada** |
| `RadioDeSeguirEnCombateCubierto` | `float` | `AiBrain.Tactica.cs:508` | **nada** |
| `DistanciaParaSeguir` | `float` | `AjustesDeEscuadra.cs:33` | `ReinicioDeEstaticos` |
| `DistanciaParaDetenerse` | `float` | `AjustesDeEscuadra.cs:34` | `ReinicioDeEstaticos` |
| `SeguirDesdeCobertura` | `bool` | `AjustesDeEscuadra.cs:35` | `ReinicioDeEstaticos` |
| `DistanciaLateralFormacion` | `float` | `AjustesDeEscuadra.cs:36` | `ReinicioDeEstaticos` |
| `DistanciaAtrasFormacion` | `float` | `AjustesDeEscuadra.cs:37` | `ReinicioDeEstaticos` |
| `Lider` | `Soldier` | `AjustesDeEscuadra.cs:41` | `ReinicioDeEstaticos` |
| `Correr` | `bool` | `AjustesDeEscuadra.cs:45` | `ReinicioDeEstaticos` |
| `proximo` | `float` | `VigilanteDeAtascos.cs:34` | `ReinicioDeEstaticos` |
| `LodPorDistancia` | `bool` | `WorldSimulationDriver.cs:55` | **nada** |
| `tickNumero` | `int` | `WorldSimulationDriver.cs:57` | **nada** |
| `cached` | `bool?` | `CameraFxSettings.cs:23` | **nada** |
| `ProveedorDeRtsForzado` | `System.Func<bool>` | `CameraRig.cs:466` | **nada** |
| `RtsForzado` | `bool` | `CameraRig.cs:467` | **nada** |
| `LimiteDePaneoRts` | `Rect?` | `CameraRig.cs:975` | **nada** |
| `RegeneracionPermitida` | `bool` | `Health.cs:33` | `ReinicioDeEstaticos` |
| `nextInstanceId` | `int` | `Projectile.cs:40` | `ReinicioDeEstaticos` |
| `MaxExplosionesVisualesPorFrame` | `int` | `Projectile.cs:1058` | `ReinicioDeEstaticos` |
| `frameDeEfectos` | `int` | `Projectile.cs:1062` | `ReinicioDeEstaticos` |
| `EfectosEnCola` | `int` | `Projectile.cs:1066` | `ReinicioDeEstaticos` |
| `HeadshotMataAlInstante` | `bool` | `Projectile.cs:1190` | `ReinicioDeEstaticos` |
| `damageSub` | `System.IDisposable` | `TeamCombatState.cs:9` | `ReinicioDeEstaticos` |
| `CargadoresDeReserva` | `int` | `WeaponHolder.cs:218` | `ReinicioDeEstaticos` |
| `ReservasActivas` | `bool` | `WeaponHolder.cs:219` | `ReinicioDeEstaticos` |
| `MunicionInfinitaConModoDios` | `bool` | `WeaponHolder.cs:226` | `ReinicioDeEstaticos` |
| `metralletaVehiculo` | `GameObject` | `WeaponModels.cs:129` | **nada** |
| `metralletaVehiculoCargada` | `bool` | `WeaponModels.cs:130` | **nada** |
| `All` | `IReadOnlyList<Soldier>` | `ActorRegistry.cs:63` | hook propio *(revisar si cubre este campo)* |
| `proximoBarrido` | `float` | `ActorRegistry.cs:70` | hook propio *(revisar si cubre este campo)* |
| `propio` | `float` | `AjustesDeDano.cs:17` | hook propio *(revisar si cubre este campo)* |
| `forzado` | `bool` | `AjustesDeDano.cs:23` | hook propio *(revisar si cubre este campo)* |
| `EstaForzado` | `bool` | `AjustesDeDano.cs:24` | hook propio *(revisar si cubre este campo)* |
| `CartelVisible` | `bool` | `AyudaDebugger.cs:17` | hook propio *(revisar si cubre este campo)* |
| `corriendo` | `bool` | `BancoDeRafagas.cs:27` | hook propio *(revisar si cubre este campo)* |
| `guardada` | `Camera` | `CamaraPrincipal.cs:9` | **nada** |
| `tecladoVirtual` | `UnityEngine.InputSystem.Keyboard` | `CapturasDeBuild.Lista.cs:411` | **nada** |
| `moldeFijo` | `Soldier` | `CapturasDeBuild.cs:53` | hook propio *(revisar si cubre este campo)* |
| `UmbralDeCubrirse` | `float` | `Coberturas.Puntuada.cs:54` | **nada** |
| `PesoTipoAlta` | `float` | `Coberturas.Puntuada.cs:55` | **nada** |
| `PesoVida` | `float` | `Coberturas.Puntuada.cs:56` | **nada** |
| `frameDelPresupuesto` | `int` | `Coberturas.Puntuada.cs:116` | **nada** |
| `version` | `int` | `Coberturas.cs:35` | hook propio *(revisar si cubre este campo)* |
| `cacheObstaculo` | `Transform` | `Coberturas.cs:36` | hook propio *(revisar si cubre este campo)* |
| `Puntos` | `IReadOnlyList<Vector3>` | `Coberturas.cs:38` | hook propio *(revisar si cubre este campo)* |
| `Duenos` | `IReadOnlyList<Collider>` | `Coberturas.cs:39` | hook propio *(revisar si cubre este campo)* |
| `Cantidad` | `int` | `Coberturas.cs:40` | hook propio *(revisar si cubre este campo)* |
| `root` | `Transform` | `Coberturas.cs:43` | hook propio *(revisar si cubre este campo)* |
| `marcasVisibles` | `bool` | `Coberturas.cs:380` | hook propio *(revisar si cubre este campo)* |
| `MarcasVisibles` | `bool` | `Coberturas.cs:381` | hook propio *(revisar si cubre este campo)* |
| `errores` | `int` | `ContextoDeBug.cs:24` | hook propio *(revisar si cubre este campo)* |
| `OrigenDePartida` | `string` | `ContextoDeBug.cs:25` | hook propio *(revisar si cubre este campo)* |
| `bugsEnLaSesion` | `int` | `ContextoDeBug.cs:26` | hook propio *(revisar si cubre este campo)* |
| `sello` | `string` | `ContextoDeBug.cs:103` | hook propio *(revisar si cubre este campo)* |
| `moverEsEnemigo` | `bool` | `Deslizador.cs:40` | **nada** |
| `actual` | `NivelDificultad?` | `Dificultad.cs:34` | hook propio *(revisar si cubre este campo)* |
| `FuegoAmigoExplosivo` | `bool` | `Dificultad.cs:39` | hook propio *(revisar si cubre este campo)* |
| `PerfilActual` | `Perfil` | `Dificultad.cs:85` | hook propio *(revisar si cubre este campo)* |
| `FactorDeCantidad` | `float` | `Dificultad.cs:141` | hook propio *(revisar si cubre este campo)* |
| `Habilitada` | `bool` | `DificultadAdaptativa.cs:20` | hook propio *(revisar si cubre este campo)* |
| `Forzado` | `float?` | `DificultadAdaptativa.cs:22` | hook propio *(revisar si cubre este campo)* |
| `proximaEvaluacion` | `float` | `DificultadAdaptativa.cs:29` | hook propio *(revisar si cubre este campo)* |
| `danoAcumulado` | `float` | `DificultadAdaptativa.cs:32` | hook propio *(revisar si cubre este campo)* |
| `ultimoLogFactor` | `float` | `DificultadAdaptativa.cs:34` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `DificultadAdaptativaTicker` | `DificultadAdaptativa.cs:129` | hook propio *(revisar si cubre este campo)* |
| `ultimaEscritura` | `float` | `GameLog.cs:20` | hook propio *(revisar si cubre este campo)* |
| `pendiente` | `bool` | `GameLog.cs:21` | hook propio *(revisar si cubre este campo)* |
| `FilePath` | `string` | `GameLog.cs:42` | hook propio *(revisar si cubre este campo)* |
| `Grabando` | `bool` | `GrabadorDePartida.cs:31` | hook propio *(revisar si cubre este campo)* |
| `nvencOk` | `bool?` | `GrabadorDePartida.cs:66` | hook propio *(revisar si cubre este campo)* |
| `Activa` | `bool` | `IluminacionTactica.cs:24` | `ReinicioDeEstaticos` |
| `CantidadDeLuces` | `int` | `IluminacionTactica.cs:38` | hook propio *(revisar si cubre este campo)* |
| `subDano` | `IDisposable` | `InteligenciaDeEnemigos.cs:26` | hook propio *(revisar si cubre este campo)* |
| `NombreDelIdioma` | `string` | `Loc.cs:108` | `ReinicioDeEstaticos` |
| `rutaCaptura` | `string` | `MetricasDeBuild.cs:35` | hook propio *(revisar si cubre este campo)* |
| `superCaptura` | `int` | `MetricasDeBuild.cs:37` | hook propio *(revisar si cubre este campo)* |
| `VelocidadActiva` | `bool` | `ModoDios.cs:51` | `ReinicioDeEstaticos` |
| `instancia` | `VigilanteDeVelocidadDios` | `ModoDios.cs:90` | `ReinicioDeEstaticos` |
| `penultimoRehacer` | `float` | `NavMeshViva.cs:29` | hook propio *(revisar si cubre este campo)* |
| `reloj` | `float` | `NavMeshViva.cs:32` | hook propio *(revisar si cubre este campo)* |
| `ultimoRehacer` | `float` | `NavMeshViva.cs:34` | hook propio *(revisar si cubre este campo)* |
| `rehacerEn` | `float` | `NavMeshViva.cs:35` | hook propio *(revisar si cubre este campo)* |
| `inicio` | `float` | `NavMeshViva.cs:44` | `ReinicioDeEstaticos` |
| `Pausado` | `bool` | `NavMeshViva.cs:48` | hook propio *(revisar si cubre este campo)* |
| `Rehaciendo` | `bool` | `NavMeshViva.cs:49` | hook propio *(revisar si cubre este campo)* |
| `rehorneosDesdeCompleta` | `int` | `NavMeshViva.cs:125` | hook propio *(revisar si cubre este campo)* |
| `reflexionFallo` | `bool` | `NavMeshViva.cs:127` | hook propio *(revisar si cubre este campo)* |
| `dirty` | `bool` | `NavService.cs:53` | hook propio *(revisar si cubre este campo)* |
| `IsReady` | `bool` | `NavService.cs:56` | hook propio *(revisar si cubre este campo)* |
| `area` | `Bounds` | `NavService.cs:67` | hook propio *(revisar si cubre este campo)* |
| `hayArea` | `bool` | `NavService.cs:68` | hook propio *(revisar si cubre este campo)* |
| `ModoPrueba` | `bool` | `PartidaGuardada.cs:48` | hook propio *(revisar si cubre este campo)* |
| `AutoguardadoActivo` | `bool` | `PartidaGuardada.cs:50` | hook propio *(revisar si cubre este campo)* |
| `CarpetaDePartidas` | `string` | `PartidaGuardada.cs:69` | hook propio *(revisar si cubre este campo)* |
| `HayPendiente` | `bool` | `PartidaGuardada.cs:232` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `IndicadorDeGuardado` | `PartidaGuardada.cs:276` | hook propio *(revisar si cubre este campo)* |
| `TextoActual` | `string` | `PartidaGuardada.cs:277` | hook propio *(revisar si cubre este campo)* |
| `Visible` | `bool` | `PartidaGuardada.cs:278` | hook propio *(revisar si cubre este campo)* |
| `cuenta` | `int` | `PerfSec.cs:16` | **nada** |
| `Cantidad` | `int` | `PerfSec.cs:30` | **nada** |
| `PruebaAbrir` | `bool` | `ReporteDeBug.cs:23` | **nada** |
| `PruebaMarcarBug` | `bool` | `SesionLog.cs:96` | hook propio *(revisar si cubre este campo)* |
| `DialogoAbierto` | `bool` | `SesionLog.cs:98` | hook propio *(revisar si cubre este campo)* |
| `fpsSuave` | `float` | `SesionLog.cs:556` | hook propio *(revisar si cubre este campo)* |
| `TextoIndicadorDeBug` | `string` | `SesionLog.cs:669` | hook propio *(revisar si cubre este campo)* |
| `built` | `bool` | `SpatialGrid.cs:45` | hook propio *(revisar si cubre este campo)* |
| `CellCount` | `int` | `SpatialGrid.cs:52` | hook propio *(revisar si cubre este campo)* |
| `Habilitada` | `bool` | `SubidaDeBug.cs:47` | **nada** |
| `http` | `HttpClient` | `SubidaDeBug.cs:54` | **nada** |
| `Http` | `HttpClient` | `SubidaDeBug.cs:57` | **nada** |
| `SubeAlSheet` | `bool` | `SubidaDeBug.cs:70` | **nada** |
| `Disponible` | `bool` | `SubidaDeBug.cs:74` | **nada** |
| `CarpetaPendientes` | `string` | `SubidaDeBug.cs:75` | **nada** |
| `watch` | `Stopwatch` | `TestLog.cs:9` | **nada** |
| `Elapsed` | `float` | `TestLog.cs:12` | **nada** |
| `corriendo` | `bool` | `ValidacionDeBuild.cs:17` | hook propio *(revisar si cubre este campo)* |
| `mapa` | `bool[,]` | `Vegetacion.cs:16` | hook propio *(revisar si cubre este campo)* |
| `origen` | `Vector2` | `Vegetacion.cs:19` | hook propio *(revisar si cubre este campo)* |
| `armado` | `bool` | `Vegetacion.cs:20` | hook propio *(revisar si cubre este campo)* |
| `intentado` | `bool` | `Vegetacion.cs:21` | hook propio *(revisar si cubre este campo)* |
| `Rige` | `bool` | `Vegetacion.cs:36` | hook propio *(revisar si cubre este campo)* |
| `VehicleBrains` | `IReadOnlyList<VehicleBrain>` | `WorldSystemsRegistry.cs:27` | hook propio *(revisar si cubre este campo)* |
| `TurretWeapons` | `IReadOnlyList<TurretWeapon>` | `WorldSystemsRegistry.cs:28` | hook propio *(revisar si cubre este campo)* |
| `TurretAis` | `IReadOnlyList<TurretAI>` | `WorldSystemsRegistry.cs:29` | hook propio *(revisar si cubre este campo)* |
| `Vehicles` | `IReadOnlyList<Vehicle>` | `WorldSystemsRegistry.cs:30` | hook propio *(revisar si cubre este campo)* |
| `Obstacles` | `IReadOnlyList<SP.Presentation.ObstacleMarker>` | `WorldSystemsRegistry.cs:31` | hook propio *(revisar si cubre este campo)* |
| `populated` | `bool` | `WorldSystemsRegistry.cs:54` | hook propio *(revisar si cubre este campo)* |
| `proximo` | `float` | `RolRequerido.cs:15` | **nada** |
| `SupervivientesForzados` | `int` | `EstadisticasDeMision.cs:197` | hook propio *(revisar si cubre este campo)* |
| `SegundosDeMision` | `float` | `EstadisticasDeMision.cs:203` | hook propio *(revisar si cubre este campo)* |
| `avisoDeCuenta` | `bool` | `EstadoDePartida.cs:37` | `ReinicioDeEstaticos` |
| `outcomeSuelto` | `GameOutcomeController` | `EstadoDePartida.cs:39` | `ReinicioDeEstaticos` |
| `Activo` | `bool` | `MisionDirector.cs:32` | `ReinicioDeEstaticos` |
| `MaterialDeLaton` | `Material` | `PivoteMetralleta.cs:91` | hook propio *(revisar si cubre este campo)* |
| `ColorDeEmision` | `Color` | `PivoteMetralleta.cs:92` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `CasquillosDeMetralleta` | `PivoteMetralleta.cs:93` | hook propio *(revisar si cubre este campo)* |
| `PisoY` | `float` | `PivoteMetralleta.cs:94` | hook propio *(revisar si cubre este campo)* |
| `material` | `Material` | `PivoteMetralleta.cs:103` | hook propio *(revisar si cubre este campo)* |
| `malla` | `Mesh` | `AnilloDeAviso.cs:18` | hook propio *(revisar si cubre este campo)* |
| `raizDelPool` | `GameObject` | `AnilloDeAviso.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Todos` | `IReadOnlyList<AnilloDeAviso>` | `AnilloDeAviso.cs:36` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `AnilloDeSubida` | `AnilloDeSubida.cs:37` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `AnilloDeSubida` | `AnilloDeSubida.cs:39` | hook propio *(revisar si cubre este campo)* |
| `EstaActivo` | `bool` | `AnilloDeSubida.cs:40` | hook propio *(revisar si cubre este campo)* |
| `materialDeCartel` | `Material` | `AnilloDeSubida.cs:195` | hook propio *(revisar si cubre este campo)* |
| `Puntos` | `int` | `ArbustoRodante.cs:12` | hook propio *(revisar si cubre este campo)* |
| `malla` | `Mesh` | `ArbustoRodante.cs:51` | hook propio *(revisar si cubre este campo)* |
| `Armadas` | `IReadOnlyList<CargaExplosiva>` | `CargaExplosiva.cs:64` | `ReinicioDeEstaticos` |
| `reloj` | `float` | `CazaDeEnemigos.cs:29` | hook propio *(revisar si cubre este campo)* |
| `Cazadores` | `int` | `CazaDeEnemigos.cs:30` | hook propio *(revisar si cubre este campo)* |
| `fuente` | `Font` | `CineDeHuida.cs:36` | hook propio *(revisar si cubre este campo)* |
| `IntroActiva` | `bool` | `CinematicaDeOperacion.cs:27` | hook propio *(revisar si cubre este campo)* |
| `YaVista` | `bool` | `CinematicaDeOperacion.cs:28` | hook propio *(revisar si cubre este campo)* |
| `PruebaMantenerEspacio` | `bool` | `CinematicaDeOperacion.cs:34` | hook propio *(revisar si cubre este campo)* |
| `PruebaTecla` | `bool` | `CinematicaDeOperacion.cs:35` | hook propio *(revisar si cubre este campo)* |
| `fuente` | `Font` | `CinematicaDeOperacion.cs:81` | hook propio *(revisar si cubre este campo)* |
| `YaVista` | `bool` | `CinematicaDeRapel.cs:32` | hook propio *(revisar si cubre este campo)* |
| `PruebaMantenerEspacio` | `bool` | `CinematicaDeRapel.cs:36` | hook propio *(revisar si cubre este campo)* |
| `fuente` | `Font` | `CinematicaDeRapel.cs:239` | hook propio *(revisar si cubre este campo)* |
| `MaterialesCompartidos` | `int` | `EnemigoEscudero.cs:134` | hook propio *(revisar si cubre este campo)* |
| `relojGlobal` | `float` | `EnemigoPesado.cs:70` | hook propio *(revisar si cubre este campo)* |
| `ultimoAnuncio` | `float` | `EnemigoPesado.cs:72` | hook propio *(revisar si cubre este campo)* |
| `RelojGlobal` | `float` | `EnemigoPesado.cs:88` | hook propio *(revisar si cubre este campo)* |
| `matLaser` | `Material` | `EnemigoPesado.cs:354` | hook propio *(revisar si cubre este campo)* |
| `Todos` | `IReadOnlyList<TiradorDeTorre>` | `FrancotiradorEnTorre.cs:24` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `GuiaDeMando` | `GuiaDeMando.cs:16` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `GuiaDeMando` | `GuiaDeMando.cs:17` | hook propio *(revisar si cubre este campo)* |
| `DibujarRuta` | `bool` | `GuiaDeMando.cs:31` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `GuiaDeObjetivo` | `GuiaDeObjetivo.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `GuiaDeObjetivo` | `GuiaDeObjetivo.cs:20` | hook propio *(revisar si cubre este campo)* |
| `texPunteado` | `Texture2D` | `GuiaDeObjetivo.cs:29` | hook propio *(revisar si cubre este campo)* |
| `spriteRombo` | `Sprite` | `GuiaDeObjetivo.cs:30` | hook propio *(revisar si cubre este campo)* |
| `mallaFlecha` | `Mesh` | `GuiaDeObjetivo.cs:134` | hook propio *(revisar si cubre este campo)* |
| `clipDeRotor` | `AudioClip` | `HeliDeDescarga.cs:87` | hook propio *(revisar si cubre este campo)* |
| `MilicianosAActivar` | `int` | `MandoTactico.cs:29` | hook propio *(revisar si cubre este campo)* |
| `RadioObligaARts` | `bool` | `MandoTactico.cs:30` | hook propio *(revisar si cubre este campo)* |
| `SoltarConToque` | `bool` | `MandoTactico.cs:31` | hook propio *(revisar si cubre este campo)* |
| `ModoDirecto` | `bool` | `MandoTactico.cs:39` | hook propio *(revisar si cubre este campo)* |
| `EnRadio` | `bool` | `MandoTactico.cs:47` | hook propio *(revisar si cubre este campo)* |
| `OperadorEsElJugador` | `bool` | `MandoTactico.cs:50` | hook propio *(revisar si cubre este campo)* |
| `PosicionDeLaRadio` | `Vector3?` | `MandoTactico.cs:65` | hook propio *(revisar si cubre este campo)* |
| `PrimerIngresoHecho` | `bool` | `MandoTactico.cs:96` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `MenuDeTrampas` | `MenuDeTrampas.cs:31` | hook propio *(revisar si cubre este campo)* |
| `materialHuella` | `Material` | `OperacionAuto.Efectos.cs:27` | **nada** |
| `ProbarBloqueoDelCentro` | `bool` | `OperacionDirector.Centro.cs:129` | **nada** |
| `DesplieguesActivos` | `bool` | `OperacionDirector.Despliegue.cs:14` | **nada** |
| `CoberturaEstacionaria` | `bool` | `OperacionDirector.Extraer.Cobertura.cs:23` | **nada** |
| `CoberturaEnSaltoDePrueba` | `bool` | `OperacionDirector.Extraer.Cobertura.cs:24` | **nada** |
| `HalconEnLaCarrera` | `bool` | `OperacionDirector.Final.cs:33` | **nada** |
| `PruebaDisparar` | `bool` | `OperacionDirector.Final.cs:49` | **nada** |
| `ResistirSinMando` | `bool` | `OperacionDirector.Mando.cs:36` | **nada** |
| `PasosSecuenciales` | `bool` | `OperacionDirector.Mando.cs:1070` | **nada** |
| `ApagarMansion` | `bool` | `OperacionDirector.Mansion.cs:32` | hook propio *(revisar si cubre este campo)* |
| `pantallaDeCamaras` | `Texture2D` | `OperacionDirector.TerminalDeCeldas.cs:56` | **nada** |
| `Activo` | `bool` | `OperacionDirector.cs:58` | `ReinicioDeEstaticos` |
| `MilicianosSuben` | `bool` | `OperacionDirector.cs:276` | **nada** |
| `PruebaMantenerE` | `bool` | `OperacionTerminal.cs:45` | **nada** |
| `PruebaToqueE` | `bool` | `OperacionTerminal.cs:46` | **nada** |
| `fuente` | `Font` | `OperacionTextoMundo.cs:12` | **nada** |
| `bloque` | `MaterialPropertyBlock` | `OperacionTextoMundo.cs:28` | **nada** |
| `SeparacionActiva` | `bool` | `PerroEnemigo.cs:61` | hook propio *(revisar si cubre este campo)* |
| `suave` | `Texture2D` | `PolvoDelDesierto.cs:16` | hook propio *(revisar si cubre este campo)* |
| `MargenPorVelocidad` | `bool` | `RampaCaminable.cs:20` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `IReadOnlyList<RampaCaminable>` | `RampaCaminable.cs:23` | hook propio *(revisar si cubre este campo)* |
| `frameDeLaLista` | `int` | `RampaCaminable.cs:81` | hook propio *(revisar si cubre este campo)* |
| `SoltarCompanerosQuietos` | `bool` | `ReaccionAlDano.cs:35` | hook propio *(revisar si cubre este campo)* |
| `Reloj` | `float` | `ReaccionAlDano.cs:55` | hook propio *(revisar si cubre este campo)* |
| `VictimasRegistradas` | `int` | `ReaccionAlDano.cs:56` | hook propio *(revisar si cubre este campo)* |
| `Pendientes` | `int` | `ReaccionAlDano.cs:57` | hook propio *(revisar si cubre este campo)* |
| `Todos` | `IReadOnlyList<ReflectorVigia>` | `ReflectorVigia.cs:41` | hook propio *(revisar si cubre este campo)* |
| `Rotos` | `IReadOnlyList<ReflectorVigia>` | `ReflectorVigia.cs:43` | hook propio *(revisar si cubre este campo)* |
| `PoseidoIluminado` | `bool` | `ReflectorVigia.cs:45` | hook propio *(revisar si cubre este campo)* |
| `texAro` | `Texture2D` | `SectorDeDefensa.cs:47` | `ReinicioDeEstaticos` |
| `quad` | `Mesh` | `SectorDeDefensa.cs:49` | `ReinicioDeEstaticos` |
| `Todas` | `IReadOnlyList<TorreDestruible>` | `TorreDestruible.cs:35` | hook propio *(revisar si cubre este campo)* |
| `hasta` | `float` | `UiDeInteraccion.cs:10` | hook propio *(revisar si cubre este campo)* |
| `Activa` | `bool` | `UiDeInteraccion.cs:11` | `ReinicioDeEstaticos` |
| `instancia` | `UmbralDelBlindado` | `UmbralDelBlindado.cs:22` | hook propio *(revisar si cubre este campo)* |
| `matCompartido` | `Material` | `UmbralDelBlindado.cs:24` | hook propio *(revisar si cubre este campo)* |
| `cubo` | `Mesh` | `UmbralDelBlindado.cs:25` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `UmbralDelBlindado` | `UmbralDelBlindado.cs:26` | hook propio *(revisar si cubre este campo)* |
| `Activa` | `bool` | `UmbralDelBlindado.cs:29` | `ReinicioDeEstaticos` |
| `Visible` | `bool` | `VentanaDeAntitanque.cs:17` | **nada** |
| `TextoActual` | `string` | `VentanaDeAntitanque.cs:18` | **nada** |
| `vista` | `DialogoView` | `VozDeCinematica.cs:55` | hook propio *(revisar si cubre este campo)* |
| `Hablando` | `bool` | `VozDeCinematica.cs:69` | hook propio *(revisar si cubre este campo)* |
| `TextoVisible` | `string` | `VozDeCinematica.cs:70` | hook propio *(revisar si cubre este campo)* |
| `PruebaApretada` | `bool` | `CambioDeAliado.cs:26` | hook propio *(revisar si cubre este campo)* |
| `Segundos` | `float` | `Demolicion.cs:20` | `ReinicioDeEstaticos` |
| `proximoAvisoE` | `float` | `Demolicion.cs:86` | `ReinicioDeEstaticos` |
| `Todos` | `IReadOnlyList<DemoledorAsalto>` | `Demolicion.cs:180` | `ReinicioDeEstaticos` |
| `AvisosDeNoSePuede` | `int` | `Demolicion.cs:272` | `ReinicioDeEstaticos` |
| `AllActions` | `IEnumerable<string>` | `KeyBindings.cs:195` | hook propio *(revisar si cubre este campo)* |
| `versionHay` | `int` | `KeyBindings.cs:302` | hook propio *(revisar si cubre este campo)* |
| `Pad` | `Gamepad` | `MandoFps.cs:16` | **nada** |
| `Conectado` | `bool` | `MandoFps.cs:17` | **nada** |
| `Mover` | `Vector2` | `MandoFps.cs:27` | **nada** |
| `Mirar` | `Vector2` | `MandoFps.cs:28` | **nada** |
| `Disparar` | `bool` | `MandoFps.cs:29` | **nada** |
| `Saltar` | `bool` | `MandoFps.cs:30` | **nada** |
| `Agachar` | `bool` | `MandoFps.cs:31` | **nada** |
| `Correr` | `bool` | `MandoFps.cs:32` | **nada** |
| `Recargar` | `bool` | `MandoFps.cs:33` | **nada** |
| `ArmaSiguiente` | `bool` | `MandoFps.cs:34` | **nada** |
| `ArmaAnterior` | `bool` | `MandoFps.cs:35` | **nada** |
| `Pausa` | `bool` | `MandoFps.cs:36` | **nada** |
| `subMuerte` | `System.IDisposable` | `MunicionPickup.cs:146` | hook propio *(revisar si cubre este campo)* |
| `head` | `int` | `OrderHistory.cs:35` | **nada** |
| `count` | `int` | `OrderHistory.cs:36` | **nada** |
| `Count` | `int` | `OrderHistory.cs:38` | **nada** |
| `ManejadoAMano` | `Soldier` | `OrderService.cs:38` | **nada** |
| `ultimoAvisoOcupado` | `float` | `OrderService.cs:54` | **nada** |
| `emitiendoOrden` | `bool` | `PedidoDeCuracion.cs:35` | hook propio *(revisar si cubre este campo)* |
| `Activo` | `bool` | `PedidoDeCuracion.cs:87` | `ReinicioDeEstaticos` |
| `medicoPasivo` | `Soldier` | `PedidoDeCuracion.cs:92` | hook propio *(revisar si cubre este campo)* |
| `ProgresoDeReanimar` | `float` | `PedidoDeCuracion.cs:93` | hook propio *(revisar si cubre este campo)* |
| `restante` | `float` | `PedidoDeCuracion.cs:139` | hook propio *(revisar si cubre este campo)* |
| `acumulado` | `float` | `PedidoDeCuracion.cs:141` | hook propio *(revisar si cubre este campo)* |
| `atendiendo` | `bool` | `PedidoDeCuracion.cs:144` | hook propio *(revisar si cubre este campo)* |
| `Atendiendo` | `bool` | `PedidoDeCuracion.cs:145` | hook propio *(revisar si cubre este campo)* |
| `proximoNumero` | `float` | `PedidoDeCuracion.cs:146` | hook propio *(revisar si cubre este campo)* |
| `EnCola` | `int` | `PedidoDeCuracion.cs:164` | hook propio *(revisar si cubre este campo)* |
| `BotiquinActivo` | `bool` | `PedidoDeCuracion.cs:249` | hook propio *(revisar si cubre este campo)* |
| `rechazado` | `Soldier` | `PedidoDeCuracion.cs:288` | hook propio *(revisar si cubre este campo)* |
| `retenido` | `Soldier` | `PedidoDeCuracion.cs:300` | hook propio *(revisar si cubre este campo)* |
| `Retenido` | `Soldier` | `PedidoDeCuracion.cs:301` | hook propio *(revisar si cubre este campo)* |
| `medicoRetenido` | `Soldier` | `PedidoDeCuracion.cs:312` | hook propio *(revisar si cubre este campo)* |
| `proximoReSeguir` | `float` | `PedidoDeCuracion.cs:314` | hook propio *(revisar si cubre este campo)* |
| `proximoEscaneo` | `float` | `PedidoDeCuracion.cs:357` | hook propio *(revisar si cubre este campo)* |
| `AtencionAutomatica` | `bool` | `PedidoDeCuracion.cs:360` | hook propio *(revisar si cubre este campo)* |
| `ReanimarEnCalma` | `bool` | `PedidoDeCuracion.cs:365` | hook propio *(revisar si cubre este campo)* |
| `reanimacionAutomatica` | `bool` | `PedidoDeCuracion.cs:368` | hook propio *(revisar si cubre este campo)* |
| `ReanimacionEsAutomatica` | `bool` | `PedidoDeCuracion.cs:369` | hook propio *(revisar si cubre este campo)* |
| `MiraFijaPorDefecto` | `bool` | `PlayerInputDriver.Vehiculo.cs:166` | `ReinicioDeEstaticos` |
| `SoloEscuadraParaRevivir` | `bool` | `PlayerInputDriver.cs:1712` | `ReinicioDeEstaticos` |
| `Activo` | `bool` | `RescateAutomatico.cs:32` | `ReinicioDeEstaticos` |
| `restante` | `float` | `RescateAutomatico.cs:33` | hook propio *(revisar si cubre este campo)* |
| `canalizado` | `float` | `RescateAutomatico.cs:35` | hook propio *(revisar si cubre este campo)* |
| `reordenar` | `float` | `RescateAutomatico.cs:36` | hook propio *(revisar si cubre este campo)* |
| `Puntos` | `IReadOnlyList<Vector3>` | `TrazadoDeCamino.cs:40` | hook propio *(revisar si cubre este campo)* |
| `Cantidad` | `int` | `TrazadoDeCamino.cs:41` | hook propio *(revisar si cubre este campo)* |
| `HayTrazado` | `bool` | `TrazadoDeCamino.cs:42` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `AccionesEnCursoView` | `AccionesEnCursoView.cs:36` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `AccionesEnCursoView` | `AccionesEnCursoView.cs:38` | hook propio *(revisar si cubre este campo)* |
| `vigilante` | `Vigilante` | `AjustesDeNivelNov08.cs:40` | hook propio *(revisar si cubre este campo)* |
| `firmaDeFase` | `string` | `AjustesDeNivelNov08.cs:51` | hook propio *(revisar si cubre este campo)* |
| `FraccionLedsConFase` | `float` | `AjustesDeNivelR17.cs:30` | hook propio *(revisar si cubre este campo)* |
| `otmCache` | `OperacionTextoMundo` | `AjustesDeNivelR17.cs:32` | hook propio *(revisar si cubre este campo)* |
| `cilindro` | `Mesh` | `AjustesDeNivelR17.cs:41` | hook propio *(revisar si cubre este campo)* |
| `esfera` | `Mesh` | `AjustesDeNivelR19.cs:78` | `ReinicioDeEstaticos` |
| `propios` | `int` | `AjustesDeNivelR19.cs:79` | `ReinicioDeEstaticos` |
| `Y` | `float` | `AjustesDeNivelR20.cs:34` | hook propio *(revisar si cubre este campo)* |
| `propios` | `int` | `AjustesDeNivelR20.cs:58` | hook propio *(revisar si cubre este campo)* |
| `Llegada` | `Vector3` | `AjustesDeNivelR20.cs:71` | hook propio *(revisar si cubre este campo)* |
| `NombreActual` | `string` | `AnuncioDeZonas.cs:43` | `ReinicioDeEstaticos` |
| `Desactivado` | `bool` | `AnuncioDeZonas.cs:52` | `ReinicioDeEstaticos` |
| `TopeActivo` | `bool` | `AttackLineManager.cs:27` | **nada** |
| `masterGainCache` | `float?` | `AudioDirector.cs:128` | hook propio *(revisar si cubre este campo)* |
| `Now` | `float` | `AudioDirector.cs:517` | hook propio *(revisar si cubre este campo)* |
| `instance` | `AudioDucking` | `AudioDucking.cs:23` | hook propio *(revisar si cubre este campo)* |
| `active` | `Coroutine` | `AudioDucking.cs:25` | hook propio *(revisar si cubre este campo)* |
| `UserVolumeCeiling` | `float` | `AudioDucking.cs:33` | hook propio *(revisar si cubre este campo)* |
| `CayendoAhora` | `int` | `CaidaDeCuerpos.cs:17` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `CaidaDeCuerpos` | `CaidaDeCuerpos.cs:20` | hook propio *(revisar si cubre este campo)* |
| `siguiente` | `int` | `ChispasDeMetal.cs:12` | hook propio *(revisar si cubre este campo)* |
| `instance` | `CoverHologram` | `CoverHologram.cs:18` | **nada** |
| `Instance` | `CoverHologram` | `CoverHologram.cs:20` | **nada** |
| `Visible` | `bool` | `CoverHologram.cs:21` | **nada** |
| `PuntoActual` | `Vector3` | `CoverHologram.cs:22` | **nada** |
| `ModeloActual` | `Soldier` | `CoverHologram.cs:23` | **nada** |
| `tintBlock` | `MaterialPropertyBlock` | `CubeFxReactor.cs:294` | **nada** |
| `proximaPermitida` | `float` | `CuchilladaLenta.cs:19` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `CuchilladaLenta` | `CuchilladaLenta.cs:22` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `AvisoCentral` | `CurandoAnimacion.cs:167` | `ReinicioDeEstaticos` |
| `TextoActual` | `string` | `CurandoAnimacion.cs:172` | `ReinicioDeEstaticos` |
| `root` | `Transform` | `DebrisPool.cs:20` | **nada** |
| `ActiveCount` | `int` | `DebrisPool.cs:22` | **nada** |
| `TotalCount` | `int` | `DebrisPool.cs:23` | **nada** |
| `root` | `Transform` | `DecalPool.cs:75` | **nada** |
| `spriteImpacto` | `Sprite` | `DecalPool.cs:148` | **nada** |
| `spriteSangre` | `Sprite` | `DecalPool.cs:187` | **nada** |
| `ChapasActivas` | `int` | `DestruccionDeVehiculo.cs:27` | hook propio *(revisar si cubre este campo)* |
| `ChapasLanzadas` | `int` | `DestruccionDeVehiculo.cs:28` | hook propio *(revisar si cubre este campo)* |
| `raiz` | `Transform` | `DestruccionDeVehiculo.cs:63` | hook propio *(revisar si cubre este campo)* |
| `material` | `Material` | `DestruccionDeVehiculo.cs:64` | hook propio *(revisar si cubre este campo)* |
| `raiz` | `Transform` | `DestruccionDeVehiculo.cs:175` | hook propio *(revisar si cubre este campo)* |
| `Piezas` | `IReadOnlyList<CraterVida>` | `DestruccionDeVehiculo.cs:181` | hook propio *(revisar si cubre este campo)* |
| `caraCompartida` | `Mesh` | `DiamondGizmo.cs:30` | **nada** |
| `shaderUnlit` | `Shader` | `DiamondGizmo.cs:101` | **nada** |
| `texturaEngranaje` | `Texture2D` | `DiamondGizmo.cs:161` | **nada** |
| `texturaEngranajeAlfa` | `Texture2D` | `DiamondGizmo.cs:201` | **nada** |
| `ColorDeAlerta` | `Color` | `EnemyAlertIndicatorView.cs:46` | **nada** |
| `instancia` | `EngranajesDeAccion` | `EngranajesDeAccion.cs:52` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `EngranajesDeAccion` | `EngranajesDeAccion.cs:54` | hook propio *(revisar si cubre este campo)* |
| `sharedMaterial` | `Material` | `EntityStateDebugView.cs:36` | hook propio *(revisar si cubre este campo)* |
| `propertyBlock` | `MaterialPropertyBlock` | `EntityStateDebugView.cs:38` | hook propio *(revisar si cubre este campo)* |
| `SharedMaterial` | `Material` | `EntityStateDebugView.cs:41` | hook propio *(revisar si cubre este campo)* |
| `active` | `EntityStateDebugView` | `EntityStateDebugView.cs:78` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `System.Collections.Generic.IReadOnlyList<WorldTag>` | `Feedback.cs:61` | **nada** |
| `next` | `int` | `Feedback.cs:65` | **nada** |
| `font` | `Font` | `Feedback.cs:66` | **nada** |
| `ApilarActivo` | `bool` | `Feedback.cs:99` | **nada** |
| `tex` | `Texture2D` | `FlechaDeOleada.cs:13` | hook propio *(revisar si cubre este campo)* |
| `quad` | `Mesh` | `FlechaDeOleada.cs:15` | hook propio *(revisar si cubre este campo)* |
| `raizDelPool` | `GameObject` | `FlechaDeOleada.cs:16` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `IReadOnlyList<FlechaDeOleada>` | `FlechaDeOleada.cs:29` | hook propio *(revisar si cubre este campo)* |
| `Cupo` | `int` | `Fragmentador.cs:92` | hook propio *(revisar si cubre este campo)* |
| `MaxPiezasPorFrame` | `int` | `Fragmentador.cs:96` | hook propio *(revisar si cubre este campo)* |
| `IteracionesDeSolver` | `int` | `Fragmentador.cs:97` | hook propio *(revisar si cubre este campo)* |
| `UmbralDeSueno` | `float` | `Fragmentador.cs:98` | hook propio *(revisar si cubre este campo)* |
| `TrozosConSombra` | `bool` | `Fragmentador.cs:99` | hook propio *(revisar si cubre este campo)* |
| `root` | `Transform` | `Fragmentador.cs:113` | hook propio *(revisar si cubre este campo)* |
| `mallas` | `Mesh[]` | `Fragmentador.cs:114` | hook propio *(revisar si cubre este campo)* |
| `Piezas` | `IReadOnlyList<Fragmento>` | `Fragmentador.cs:117` | hook propio *(revisar si cubre este campo)* |
| `adjuntosActual` | `Transform` | `Fragmentador.cs:292` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `FuentesBelicas` | `FuentesBelicas.cs:17` | hook propio *(revisar si cubre este campo)* |
| `Titulo` | `Font` | `FuentesBelicas.cs:21` | hook propio *(revisar si cubre este campo)* |
| `Texto` | `Font` | `FuentesBelicas.cs:22` | hook propio *(revisar si cubre este campo)* |
| `matParticulas` | `Material` | `FuentesDeAgua.cs:65` | hook propio *(revisar si cubre este campo)* |
| `Budget` | `int` | `ImpactFx.cs:51` | **nada** |
| `ActiveCount` | `int` | `ImpactFx.cs:52` | **nada** |
| `ReviveRingsActive` | `int` | `ImpactFx.cs:61` | **nada** |
| `materialDeAnillo` | `Material` | `ImpactFx.cs:62` | **nada** |
| `sharedMaterial` | `Material` | `ImpactFx.cs:73` | **nada** |
| `propertyBlock` | `MaterialPropertyBlock` | `ImpactFx.cs:88` | **nada** |
| `shaderWarmed` | `bool` | `ImpactFx.cs:229` | **nada** |
| `vistos` | `int[]` | `IndiceDeAdornos.cs:21` | hook propio *(revisar si cubre este campo)* |
| `listo` | `bool` | `IndiceDeAdornos.cs:22` | hook propio *(revisar si cubre este campo)* |
| `Cantidad` | `int` | `IndiceDeAdornos.cs:23` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `InteractGearMarker` | `InteractGearMarker.cs:19` | hook propio *(revisar si cubre este campo)* |
| `AnguloActual` | `float` | `InteractGearMarker.cs:29` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `InteractHintView` | `InteractHintView.cs:18` | hook propio *(revisar si cubre este campo)* |
| `Budget` | `int` | `KillCylinderFx.cs:23` | **nada** |
| `root` | `Transform` | `KillCylinderFx.cs:30` | **nada** |
| `sharedMaterial` | `Material` | `KillCylinderFx.cs:31` | **nada** |
| `propertyBlock` | `MaterialPropertyBlock` | `KillCylinderFx.cs:78` | **nada** |
| `enganchado` | `bool` | `LimpiezaDeEscena.cs:27` | hook propio *(revisar si cubre este campo)* |
| `cuadrado` | `Sprite` | `LoadingScreenController.cs:94` | **nada** |
| `circulo` | `Sprite` | `LoadingScreenController.cs:147` | **nada** |
| `creado` | `bool` | `LuminariasEnRts.cs:19` | hook propio *(revisar si cubre este campo)* |
| `actual` | `MenuAmbiente` | `MenuAmbiente.cs:16` | hook propio *(revisar si cubre este campo)* |
| `cuadroDelEmpujon` | `int` | `MinigunFx.cs:11` | hook propio *(revisar si cubre este campo)* |
| `mallaConoQuad` | `Mesh` | `MinimapIcon.cs:301` | hook propio *(revisar si cubre este campo)* |
| `texturaCono` | `Texture2D` | `MinimapIcon.cs:327` | hook propio *(revisar si cubre este campo)* |
| `shaderTransparente` | `Shader` | `MinimapIcon.cs:392` | hook propio *(revisar si cubre este campo)* |
| `FraccionDelRadio` | `float` | `MinimapIcon.cs:424` | hook propio *(revisar si cubre este campo)* |
| `mallaTriangulo` | `Mesh` | `MinimapIcon.cs:624` | hook propio *(revisar si cubre este campo)* |
| `mallaTrianguloChico` | `Mesh` | `MinimapIcon.cs:683` | hook propio *(revisar si cubre este campo)* |
| `mallaCirculo` | `Mesh` | `MinimapIcon.cs:748` | hook propio *(revisar si cubre este campo)* |
| `mallaRombo` | `Mesh` | `MinimapIcon.cs:791` | hook propio *(revisar si cubre este campo)* |
| `mallaCuadrado` | `Mesh` | `MinimapIcon.cs:830` | hook propio *(revisar si cubre este campo)* |
| `registroCompleto` | `bool` | `MinimapIcon.cs:1016` | hook propio *(revisar si cubre este campo)* |
| `estrategiaSource` | `AudioSource` | `MusicDirector.cs:57` | hook propio *(revisar si cubre este campo)* |
| `luchaSource` | `AudioSource` | `MusicDirector.cs:59` | hook propio *(revisar si cubre este campo)* |
| `fuentesListas` | `bool` | `MusicDirector.cs:60` | hook propio *(revisar si cubre este campo)* |
| `combateUltimo` | `bool` | `MusicDirector.cs:61` | hook propio *(revisar si cubre este campo)* |
| `VictoriaLista` | `bool` | `MusicDirector.cs:70` | hook propio *(revisar si cubre este campo)* |
| `VictoriaGenerando` | `bool` | `MusicDirector.cs:71` | hook propio *(revisar si cubre este campo)* |
| `VolumenVictoria` | `float` | `MusicDirector.cs:73` | hook propio *(revisar si cubre este campo)* |
| `VictoriaReproduciendo` | `bool` | `MusicDirector.cs:74` | hook propio *(revisar si cubre este campo)* |
| `VolumenDeLoops` | `float` | `MusicDirector.cs:76` | hook propio *(revisar si cubre este campo)* |
| `himnoClip` | `AudioClip` | `MusicDirector.cs:80` | hook propio *(revisar si cubre este campo)* |
| `himnoTarea` | `System.Threading.Tasks.Task<float[]>` | `MusicDirector.cs:82` | hook propio *(revisar si cubre este campo)* |
| `victoriaSource` | `AudioSource` | `MusicDirector.cs:83` | hook propio *(revisar si cubre este campo)* |
| `runnerVictoria` | `MusicaVictoriaRunner` | `MusicDirector.cs:84` | hook propio *(revisar si cubre este campo)* |
| `CombateForzado` | `bool` | `MusicDirector.cs:205` | hook propio *(revisar si cubre este campo)* |
| `MusicaDeAccionActiva` | `bool` | `MusicDirector.cs:206` | hook propio *(revisar si cubre este campo)* |
| `root` | `Transform` | `MuzzleLightPool.cs:19` | **nada** |
| `TotalCount` | `int` | `MuzzleLightPool.cs:21` | **nada** |
| `enContagio` | `bool` | `ObstacleMarker.cs:275` | hook propio *(revisar si cubre este campo)* |
| `material` | `Material` | `OndasDeRotor.cs:17` | hook propio *(revisar si cubre este campo)* |
| `texturaAnillo` | `Texture2D` | `OndasDeRotor.cs:18` | hook propio *(revisar si cubre este campo)* |
| `mallaPlana` | `Mesh` | `OndasDeRotor.cs:19` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `OrderLineManager` | `OrderLineManager.cs:36` | **nada** |
| `Instancia` | `OrderLineManager` | `OrderLineManager.cs:37` | **nada** |
| `Budget` | `int` | `OrderMarkerFx.cs:41` | **nada** |
| `root` | `Transform` | `OrderMarkerFx.cs:61` | **nada** |
| `sharedMaterial` | `Material` | `OrderMarkerFx.cs:269` | **nada** |
| `propertyBlock` | `MaterialPropertyBlock` | `OrderMarkerFx.cs:284` | **nada** |
| `shaderWarmed` | `bool` | `OrderMarkerFx.cs:445` | **nada** |
| `bloqueAnillo` | `MaterialPropertyBlock` | `OrderMarkerFx.cs:551` | **nada** |
| `texturaDegrade` | `Texture2D` | `PantallaDeResultado.cs:194` | **nada** |
| `spriteDegrade` | `Sprite` | `PantallaDeResultado.cs:195` | **nada** |
| `shaderCache` | `Shader` | `ParticleMaterialFactory.cs:24` | **nada** |
| `ToonActivo` | `bool` | `ParticleMaterialFactory.cs:29` | **nada** |
| `suscripto` | `bool` | `PolvorinSinCartelFlotante.cs:11` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `PrevisualizacionDeCoberturas` | `PrevisualizacionDeCoberturas.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Resaltadas` | `int` | `PrevisualizacionDeCoberturas.cs:21` | hook propio *(revisar si cubre este campo)* |
| `Pendientes` | `int` | `RetiroDeEnemigosCaidos.cs:46` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `RetiroDeEnemigosCaidos` | `RetiroDeEnemigosCaidos.cs:73` | hook propio *(revisar si cubre este campo)* |
| `iniciosEnVentana` | `int` | `RetiroDeEnemigosCaidos.cs:75` | hook propio *(revisar si cubre este campo)* |
| `dobleFlechaMundo` | `Texture2D` | `RoleIconFactory.cs:88` | **nada** |
| `template` | `Material` | `SafeMaterial.cs:19` | **nada** |
| `instancia` | `SalaDespejadaEnRts` | `SalaDespejadaEnRts.cs:14` | hook propio *(revisar si cubre este campo)* |
| `siguiente` | `int` | `SangreFx.cs:15` | hook propio *(revisar si cubre este campo)* |
| `sharedMaterial` | `Material` | `SelectionRingFx.cs:30` | **nada** |
| `propertyBlock` | `MaterialPropertyBlock` | `SelectionRingFx.cs:32` | **nada** |
| `estampidoFrancotirador` | `AudioClip` | `SfxSintetico.Francotirador.cs:9` | hook propio *(revisar si cubre este campo)* |
| `aguaDeFuente` | `AudioClip` | `SfxSintetico.Fuentes.cs:9` | **nada** |
| `rafagaHeli` | `AudioClip` | `SfxSintetico.RafagaHeli.cs:11` | **nada** |
| `matCirculo` | `Material` | `ShapeMarkerFx.cs:8` | **nada** |
| `matDestino` | `Material` | `ShapeMarkerFx.cs:43` | **nada** |
| `texturaDestino` | `Texture2D` | `ShapeMarkerFx.cs:44` | **nada** |
| `Nombres` | `IReadOnlyList<string>` | `SiluetasDeMinimapa.cs:68` | hook propio *(revisar si cubre este campo)* |
| `Cantidad` | `int` | `SiluetasDeMinimapa.cs:69` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `SombrasDeLuces` | `SombrasDeLuces.cs:25` | hook propio *(revisar si cubre este campo)* |
| `SolesGestionados` | `int` | `SombrasDeLuces.cs:42` | hook propio *(revisar si cubre este campo)* |
| `AmbienteActivo` | `bool` | `SonidosDeOperacion.cs:21` | hook propio *(revisar si cubre este campo)* |
| `root` | `Transform` | `SparkleBurstFx.cs:20` | **nada** |
| `root` | `Transform` | `SpriteFx.cs:47` | hook propio *(revisar si cubre este campo)* |
| `apuntado` | `Soldier` | `SquadStateIndicatorView.cs:49` | **nada** |
| `apuntadoHasta` | `float` | `SquadStateIndicatorView.cs:50` | **nada** |
| `tam` | `Tam` | `Subtitulos.cs:23` | hook propio *(revisar si cubre este campo)* |
| `Escala` | `float` | `Subtitulos.cs:34` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `SubtitulosView` | `SubtitulosView.cs:15` | hook propio *(revisar si cubre este campo)* |
| `TextoActual` | `string` | `SubtitulosView.cs:21` | hook propio *(revisar si cubre este campo)* |
| `TamanoDeFuenteActual` | `int` | `SubtitulosView.cs:22` | hook propio *(revisar si cubre este campo)* |
| `RenglonesVivos` | `int` | `SubtitulosView.cs:23` | hook propio *(revisar si cubre este campo)* |
| `TamanoDeFuente` | `int` | `SubtitulosView.cs:25` | hook propio *(revisar si cubre este campo)* |
| `frameDeAltas` | `int` | `UnitLabelView.cs:66` | **nada** |
| `materialBordeCompartido` | `Material` | `UnitLocatorCylinder.cs:86` | `ReinicioDeEstaticos` |
| `materialSombraCompartido` | `Material` | `UnitLocatorCylinder.cs:98` | `ReinicioDeEstaticos` |
| `OcultarRombosAliadosFueraDeRts` | `bool` | `UnitLocatorCylinder.cs:112` | `ReinicioDeEstaticos` |
| `MinimapIcons` | `IReadOnlyList<MinimapIcon>` | `WorldUiDirector.cs:50` | hook propio *(revisar si cubre este campo)* |
| `RegisteredCount` | `int` | `WorldUiDirector.cs:66` | hook propio *(revisar si cubre este campo)* |
| `active` | `WorldUiDirector` | `WorldUiDirector.cs:104` | hook propio *(revisar si cubre este campo)* |
| `RevelarEnemigos` | `bool` | `WorldUiDirector.cs:327` | hook propio *(revisar si cubre este campo)* |
| `populated` | `bool` | `WorldUiDirector.cs:354` | hook propio *(revisar si cubre este campo)* |
| `ignorarHumano` | `bool` | `EntradaVirtual.cs:19` | **nada** |
| `instancia` | `MarcaDeObjetivosEnMinimapa` | `MarcaDeObjetivosEnMinimapa.cs:16` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `MarcaDeObjetivosEnMinimapa` | `MarcaDeObjetivosEnMinimapa.cs:18` | hook propio *(revisar si cubre este campo)* |
| `Extras` | `System.Func<IEnumerable<Vector3>>` | `MarcaDeObjetivosEnMinimapa.cs:27` | hook propio *(revisar si cubre este campo)* |
| `Activas` | `IReadOnlyList<TutorialBeacon>` | `TutorialBeacon.cs:16` | `ReinicioDeEstaticos` |
| `fuente` | `Font` | `TutorialBeacon.cs:35` | **nada** |
| `Lineas` | `IReadOnlyList<string>` | `TutorialLog.cs:17` | **nada** |
| `t0` | `float` | `TutorialLog.cs:18` | **nada** |
| `RutaArchivo` | `string` | `TutorialLog.cs:19` | **nada** |
| `ModoSimple` | `bool` | `TutorialManager.cs:1831` | `ReinicioDeEstaticos` |
| `ClaveProgreso` | `string` | `TutorialManager.cs:1845` | `ReinicioDeEstaticos` |
| `SegundosDeAyudaActual` | `float` | `TutorialManager.cs:1848` | `ReinicioDeEstaticos` |
| `PasoGuardado` | `int` | `TutorialManager.cs:1849` | `ReinicioDeEstaticos` |
| `anilloConPunto` | `Sprite` | `AimUI.cs:86` | **nada** |
| `anilloCache` | `Sprite` | `AimUI.cs:129` | **nada** |
| `originalesTomados` | `bool` | `AjustesDeJuego.Graficos.cs:39` | hook propio *(revisar si cubre este campo)* |
| `CantidadDeCalidades` | `int` | `AjustesDeJuego.Graficos.cs:40` | hook propio *(revisar si cubre este campo)* |
| `PantallaCompleta` | `bool` | `AjustesDeJuego.cs:82` | hook propio *(revisar si cubre este campo)* |
| `count` | `int` | `AlertQueue.cs:60` | hook propio *(revisar si cubre este campo)* |
| `currentPriority` | `AlertPriority` | `AlertQueue.cs:65` | hook propio *(revisar si cubre este campo)* |
| `currentUntil` | `float` | `AlertQueue.cs:66` | hook propio *(revisar si cubre este campo)* |
| `PendingCount` | `int` | `AlertQueue.cs:69` | hook propio *(revisar si cubre este campo)* |
| `IsBusy` | `bool` | `AlertQueue.cs:70` | hook propio *(revisar si cubre este campo)* |
| `CurrentPriority` | `AlertPriority` | `AlertQueue.cs:71` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `AliadosSinEstorbo` | `AliadosSinEstorbo.cs:16` | **nada** |
| `Instancia` | `AliadosSinEstorbo` | `AliadosSinEstorbo.cs:22` | **nada** |
| `AlturaActual` | `float` | `AvisoUnico.cs:20` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `AvisoUnico` | `AvisoUnico.cs:25` | hook propio *(revisar si cubre este campo)* |
| `ordenFijo` | `int` | `AvisoUnico.cs:30` | hook propio *(revisar si cubre este campo)* |
| `TextoActual` | `string` | `AvisoUnico.cs:38` | hook propio *(revisar si cubre este campo)* |
| `Visible` | `bool` | `AvisoUnico.cs:39` | hook propio *(revisar si cubre este campo)* |
| `Historial` | `IReadOnlyList<string>` | `AvisoUnico.cs:40` | hook propio *(revisar si cubre este campo)* |
| `HayTemporal` | `bool` | `AvisoUnico.cs:41` | hook propio *(revisar si cubre este campo)* |
| `Dibujar` | `bool` | `AvisoUnico.cs:69` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `AyudasContextuales` | `AyudasContextuales.cs:39` | `ReinicioDeEstaticos` |
| `Visible` | `bool` | `AyudasContextuales.cs:46` | `ReinicioDeEstaticos` |
| `TextoDeTeclas` | `string` | `AyudasContextuales.cs:48` | `ReinicioDeEstaticos` |
| `SoloTeclasComoTexto` | `bool` | `AyudasContextuales.cs:49` | `ReinicioDeEstaticos` |
| `PanelRect` | `RectTransform` | `AyudasContextuales.cs:50` | `ReinicioDeEstaticos` |
| `instancia` | `CartelDeRacha` | `CartelDeRacha.cs:14` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `CartelDeRacha` | `CartelDeRacha.cs:15` | hook propio *(revisar si cubre este campo)* |
| `Visible` | `bool` | `CartelDeRacha.cs:97` | hook propio *(revisar si cubre este campo)* |
| `Texto` | `string` | `CartelDeRacha.cs:98` | hook propio *(revisar si cubre este campo)* |
| `FuriaVisible` | `bool` | `CartelDeRacha.cs:99` | hook propio *(revisar si cubre este campo)* |
| `TextoFuria` | `string` | `CartelDeRacha.cs:100` | hook propio *(revisar si cubre este campo)* |
| `EscalaActual` | `float` | `CartelDeRacha.cs:101` | hook propio *(revisar si cubre este campo)* |
| `InstanteForzado` | `float?` | `CartelDeRacha.cs:104` | hook propio *(revisar si cubre este campo)* |
| `forzarHasta` | `float` | `CartelVolverView.cs:24` | hook propio *(revisar si cubre este campo)* |
| `Forzado` | `bool` | `CartelVolverView.cs:27` | hook propio *(revisar si cubre este campo)* |
| `triangulo` | `Sprite` | `CartelVolverView.cs:140` | hook propio *(revisar si cubre este campo)* |
| `discoCache` | `Sprite` | `CirculoDeProgreso.cs:26` | **nada** |
| `cachedWedgeTexture` | `Texture2D` | `DamageDirectionView.cs:19` | **nada** |
| `cachedTexture` | `Texture2D` | `DamageVignetteView.cs:21` | **nada** |
| `instancia` | `EngranajeDeRevivir` | `EngranajeDeRevivir.cs:18` | **nada** |
| `sprite` | `Sprite` | `EngranajeDeRevivir.cs:20` | **nada** |
| `Visible` | `bool` | `EngranajeDeRevivir.cs:25` | **nada** |
| `Fill` | `float` | `EngranajeDeRevivir.cs:26` | **nada** |
| `instancia` | `HeadshotPopup` | `HeadshotPopup.cs:12` | **nada** |
| `Visible` | `bool` | `HeadshotPopup.cs:60` | **nada** |
| `Texto` | `string` | `HeadshotPopup.cs:61` | **nada** |
| `Visible` | `bool` | `HudDeTanqueSimple.cs:17` | hook propio *(revisar si cubre este campo)* |
| `destelloHasta` | `float` | `HudDeTanqueSimple.cs:49` | hook propio *(revisar si cubre este campo)* |
| `ColorDeMarca` | `Color` | `HudDeTanqueSimple.cs:147` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `HudPulido` | `HudPulido.cs:13` | hook propio *(revisar si cubre este campo)* |
| `sprite` | `Sprite` | `ImpactoEnVehiculoView.cs:22` | hook propio *(revisar si cubre este campo)* |
| `UltimoEscapeFrame` | `int` | `KeyRebindView.cs:30` | **nada** |
| `SonarLatido` | `bool` | `LowHealthPulseView.cs:31` | **nada** |
| `cachedTexture` | `Texture2D` | `LowHealthPulseView.cs:52` | **nada** |
| `cachedSprite` | `Sprite` | `LowHealthPulseView.cs:54` | **nada** |
| `PistaCategoria` | `int` | `MenuDeOrdenes.cs:170` | `ReinicioDeEstaticos` |
| `discoCentro` | `Sprite` | `MenuDeOrdenes.cs:850` | `ReinicioDeEstaticos` |
| `sharedSprite` | `Sprite` | `MilitaryButtonSkin.cs:24` | **nada** |
| `raiz` | `GameObject` | `MiraDeTorreta.cs:22` | **nada** |
| `textoBlanco` | `Text` | `MiraDeTorreta.cs:25` | **nada** |
| `spriteCruceta` | `Sprite` | `MiraDeTorreta.cs:26` | **nada** |
| `Visible` | `bool` | `MiraDeTorreta.cs:37` | **nada** |
| `CrucetaVisible` | `bool` | `MiraDeTorreta.cs:38` | **nada** |
| `RomboVisible` | `bool` | `MiraDeTorreta.cs:39` | **nada** |
| `TextoDelBlanco` | `string` | `MiraDeTorreta.cs:40` | **nada** |
| `ColorDeCruceta` | `Color` | `MiraDeTorreta.cs:43` | **nada** |
| `sprites` | `Sprite[]` | `MirillaView.cs:30` | **nada** |
| `mascara` | `Sprite` | `MirillaView.cs:32` | **nada** |
| `mascaraPeriscopio` | `Sprite` | `MirillaView.cs:210` | **nada** |
| `cuatro` | `Vector2[]` | `MirillaView.cs:348` | **nada** |
| `subirPedido` | `bool` | `ModeToastView.cs:20` | **nada** |
| `raiz` | `GameObject` | `RespawnPromptView.cs:17` | hook propio *(revisar si cubre este campo)* |
| `caja` | `RectTransform` | `RespawnPromptView.cs:18` | hook propio *(revisar si cubre este campo)* |
| `pulso` | `float` | `RespawnPromptView.cs:19` | hook propio *(revisar si cubre este campo)* |
| `MostrarCartel` | `bool` | `SelectionCountView.cs:25` | **nada** |
| `cache` | `Sprite` | `SpriteBlanco.cs:26` | **nada** |
| `cache` | `Sprite` | `SpriteDeTriangulo.cs:10` | **nada** |
| `Fuente` | `Font` | `TablaDeControles.cs:24` | **nada** |
| `instancia` | `TeclasEnPantalla` | `TeclasEnPantalla.cs:18` | `ReinicioDeEstaticos` |
| `Traducidos` | `int` | `TeclasEnPantalla.cs:25` | `ReinicioDeEstaticos` |
| `Activo` | `bool` | `TextoMinimo.cs:13` | `ReinicioDeEstaticos` |
| `Activo` | `bool` | `TextoSoloMision.cs:24` | `ReinicioDeEstaticos` |
| `instancia` | `TextoSoloMision` | `TextoSoloMision.cs:35` | hook propio *(revisar si cubre este campo)* |
| `Vibra` | `bool` | `TurretAimView.cs:125` | **nada** |
| `SoloAnilloDeZona` | `bool` | `TurretAimView.cs:126` | **nada** |
| `ultimaTorreta` | `TurretWeapon` | `TurretAimView.cs:236` | **nada** |
| `ultimoFrame` | `int` | `TurretAimView.cs:237` | **nada** |
| `ultimoImpacto` | `Impacto` | `TurretAimView.cs:238` | **nada** |
| `Todas` | `IReadOnlyList<TorretaFija>` | `TorretaFija.cs:31` | hook propio *(revisar si cubre este campo)* |
| `cachedLoopClip` | `AudioClip` | `VehicleAudioFeedback.cs:15` | **nada** |

## Las dos formas validas de restablecer

1. **`ReinicioDeEstaticos.Restablecer()`** (`Core/ReinicioDeEstaticos.cs`), que corre en
   `SubsystemRegistration`, antes de que cargue ninguna escena. Es el sitio para el estado de juego.
2. **Un `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` propio** en
   la clase duena del estado. Es el sitio para el estado de un subsistema que se basta solo.

Un estatico que no esta en ninguna de las dos es deuda. Ver `Docs/RONDA_10_BUGS.md`, bug 1.

## Los dos relojes, y por que importa cual se usa

| Reloj | Avanza en Edit mode | Respeta pausa | Cuando usarlo |
|---|---|---|---|
| `Time.time` | **No** (congelado) | Sí | Casi nunca en logica de juego |
| `Time.unscaledTime` | **No** | No | Interfaz, avisos |
| `Time.realtimeSinceStartup` | Sí (reloj de pared) | No | Perfilado |
| **Acumulador de `dt`** | **Sí** (simulado) | Sí | **Toda la logica de juego** |

La convencion del proyecto, documentada en `Combat/Health.cs`, es el acumulador de `dt`: es el unico
que avanza igual en el juego real y en la suite headless. Un `Time.time` en logica de juego significa
que ese codigo **no se puede probar**.
