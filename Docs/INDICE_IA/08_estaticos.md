# Mapa de estado estatico

> Este proyecto corre con **"Enter Play Mode sin recarga de dominio"**: los `static` sobreviven de una
> partida a la siguiente dentro de la misma sesion de Editor. Cualquier estatico mutable que no se
> restablezca es una fuga de estado entre corridas — y la causa de los falsos fallos mas dificiles de
> encontrar.

**1188 estaticos mutables fuera de `Editor/`:
129 cubiertos por `ReinicioDeEstaticos`,
583 en archivos con hook propio (hay que mirar si el hook cubre ESE campo),
y 476 sin nada.**

| Campo | Tipo | Donde | Quien lo restablece |
|---|---|---|---|
| `Count` | `int` | `CursadaCatalog.cs:69` | **nada** |
| `_brush` | `Texture2D` | `CursadaTracksRig.cs:17` | **nada** |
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
| `MainCount` | `int` | `SpSceneTable.cs:29` | **nada** |
| `SectorCount` | `int` | `SpSceneTable.cs:35` | **nada** |
| `s_service` | `SettingsService` | `SpSettingsHub.cs:18` | hook propio *(revisar si cubre este campo)* |
| `s_failed` | `bool` | `SpSettingsHub.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Loaded` | `bool` | `SpSettingsHub.cs:42` | hook propio *(revisar si cubre este campo)* |
| `AllCategoriesMask` | `uint` | `OutlineCameraSettings.cs:52` | **nada** |
| `CurrentFrame` | `int` | `OutlineCameraSettings.cs:81` | **nada** |
| `MaxLevel` | `int` | `DegradationLadder.cs:33` | **nada** |
| `AchievementCount` | `int` | `SettingsDefaults.cs:103` | **nada** |
| `GrenadeDropSeconds` | `float` | `Ps01_ExplosionBombardeoScenario.cs:46` | **nada** |
| `DissolveStartsAt` | `float` | `ShEl03_DisolucionScenario.cs:53` | **nada** |
| `PoolStartsAt` | `float` | `ShTr04_CharcoSangreScenario.cs:37` | **nada** |
| `ProjectRoot` | `string` | `UrpLegacyTouchTests.cs:426` | **nada** |
| `AllMessages` | `IEnumerable<Type>` | `ContractV2Tests.cs:234` | **nada** |
| `UrpActive` | `bool` | `Lg0102_PlayKit.cs:164` | **nada** |
| `UrpActive` | `bool` | `Lg03_Lg05_PlayRig.cs:72` | **nada** |
| `UrpActive` | `bool` | `Lg07Lg09_PlaySupport.cs:62` | **nada** |
| `UrpActive` | `bool` | `Lg08Lg10_PlaySupport.cs:68` | **nada** |
| `UrpActive` | `bool` | `Wp22PlayRig.cs:99` | **nada** |
| `UrpActive` | `bool` | `CaptureRig.cs:103` | **nada** |
| `Arrinconada` | `bool` | `Lg09_MedallaLogroView.cs:31` | **nada** |
| `nextId` | `int` | `Soldier.cs:18` | **nada** |
| `matInsignia` | `Material` | `SoldierLook.cs:82` | hook propio *(revisar si cubre este campo)* |
| `MaterialInsignia` | `Material` | `SoldierLook.cs:83` | hook propio *(revisar si cubre este campo)* |
| `matEnemigoVisible` | `Material` | `SoldierLook.cs:141` | hook propio *(revisar si cubre este campo)* |
| `matAliadoTenido` | `Material` | `SoldierLook.cs:247` | hook propio *(revisar si cubre este campo)* |
| `matMedico` | `Material` | `SoldierLook.cs:275` | hook propio *(revisar si cubre este campo)* |
| `paletaDeEscudero` | `Paleta` | `SoldierLook.cs:359` | hook propio *(revisar si cubre este campo)* |
| `ColorDeCubosEscudero` | `Color` | `SoldierLook.cs:368` | hook propio *(revisar si cubre este campo)* |
| `PlacaClara` | `bool` | `SoldierLook.cs:376` | hook propio *(revisar si cubre este campo)* |
| `ColorDePlacaEscudero` | `Color` | `SoldierLook.cs:377` | hook propio *(revisar si cubre este campo)* |
| `EmisionDePlacaEscudero` | `Color` | `SoldierLook.cs:378` | hook propio *(revisar si cubre este campo)* |
| `ColorDeChevronEscudero` | `Color` | `SoldierLook.cs:379` | hook propio *(revisar si cubre este campo)* |
| `MaterialDelEscuderoActual` | `Material` | `SoldierLook.cs:380` | hook propio *(revisar si cubre este campo)* |
| `matCivil` | `Material` | `SoldierLook.cs:446` | hook propio *(revisar si cubre este campo)* |
| `DescensoDeEscalonActivo` | `bool` | `SoldierMotor.cs:242` | **nada** |
| `ForzadaEnBatch` | `bool` | `Adaptacion.cs:14` | **nada** |
| `ajuste` | `bool?` | `Adaptacion.cs:17` | **nada** |
| `Rige` | `bool` | `Adaptacion.cs:31` | **nada** |
| `nivelDeCantidad` | `float` | `Adaptacion.cs:33` | **nada** |
| `Desempeno` | `float` | `Adaptacion.cs:49` | **nada** |
| `Dano` | `float` | `Adaptacion.cs:51` | **nada** |
| `Cantidad` | `float` | `Adaptacion.cs:52` | **nada** |
| `Agresividad` | `float` | `Adaptacion.cs:53` | **nada** |
| `Punteria` | `float` | `Adaptacion.cs:54` | **nada** |
| `Ayuda` | `float` | `Adaptacion.cs:55` | **nada** |
| `Carpeta` | `string` | `Adaptacion.cs:74` | **nada** |
| `Archivo` | `string` | `CalibracionDeEncuentros.cs:35` | **nada** |
| `cola` | `Queue<Corrida>` | `CalibracionDeEncuentros.cs:127` | **nada** |
| `actual` | `Corrida` | `CalibracionDeEncuentros.cs:129` | **nada** |
| `ultimoCuadro` | `int` | `CalibracionDeEncuentros.cs:130` | **nada** |
| `carga` | `AsyncOperation` | `CalibracionDeEncuentros.cs:131` | `ReinicioDeEstaticos` |
| `medidor` | `MedidorDeDesempeno` | `CalibracionDeEncuentros.cs:132` | **nada** |
| `azar` | `System.Random` | `CalibracionDeEncuentros.cs:134` | **nada** |
| `nivel` | `DirectorDeNivelBase` | `CalibracionDeEncuentros.cs:135` | **nada** |
| `piloto` | `PilotoDeDominio` | `CalibracionDeEncuentros.cs:136` | **nada** |
| `real` | `double` | `CalibracionDeEncuentros.cs:138` | **nada** |
| `Tope` | `float` | `CalibracionDeEncuentros.cs:469` | **nada** |
| `TopeDeDominio` | `float` | `CalibracionDeEncuentros.cs:471` | **nada** |
| `golpes` | `IDisposable` | `CalibracionDeEncuentros.cs:500` | **nada** |
| `proximoEstado` | `float` | `CalibracionDeEncuentros.cs:501` | **nada** |
| `instancia` | `MedidorDeDesempeno` | `MedidorDeDesempeno.cs:20` | hook propio *(revisar si cubre este campo)* |
| `local` | `SupervivienteZombi` | `MedidorDeDesempeno.cs:23` | hook propio *(revisar si cubre este campo)* |
| `arenaAnotada` | `ArenaDeOlas` | `MedidorDeDesempeno.cs:24` | hook propio *(revisar si cubre este campo)* |
| `nivelAnotado` | `NivelZombi` | `MedidorDeDesempeno.cs:25` | hook propio *(revisar si cubre este campo)* |
| `externa` | `IPartidaMedible` | `MedidorDeDesempeno.cs:29` | hook propio *(revisar si cubre este campo)* |
| `Neutros` | `Factores` | `ModeloAdaptativo.cs:29` | **nada** |
| `Huella` | `string` | `ModeloAdaptativo.cs:55` | **nada** |
| `Fuerza` | `float` | `ReposicionDeCampana.cs:20` | **nada** |
| `postura` | `int` | `ReposicionDeCampana.cs:35` | **nada** |
| `Postura` | `int` | `ReposicionDeCampana.cs:37` | **nada** |
| `AlejarseDeCargasActivo` | `bool` | `AiBrain.Cargas.cs:19` | **nada** |
| `Humanizada` | `bool` | `AiBrain.Disparo.cs:46` | **nada** |
| `proximoAvisoRadio` | `float` | `AiBrain.Granadas.cs:27` | **nada** |
| `ultimoAnuncioDeHerido` | `float` | `AiBrain.Herido.cs:36` | hook propio *(revisar si cubre este campo)* |
| `subImpactosContraParedes` | `IDisposable` | `AiBrain.ImpactosContraParedes.cs:18` | hook propio *(revisar si cubre este campo)* |
| `LineaDeTiroPivoteAPivote` | `bool` | `AiBrain.Sentidos.cs:48` | **nada** |
| `SeparacionActiva` | `bool` | `AiBrain.Separacion.cs:20` | **nada** |
| `SeparacionAlSeguirActiva` | `bool` | `AiBrain.Separacion.cs:21` | **nada** |
| `RadioDeCoberturaAMano` | `float` | `AiBrain.Tactica.cs:43` | hook propio *(revisar si cubre este campo)* |
| `DefaultVersionCobertura` | `int` | `AiBrain.Tactica.cs:49` | hook propio *(revisar si cubre este campo)* |
| `IAPausada` | `bool` | `AiBrain.Tactica.cs:148` | hook propio *(revisar si cubre este campo)* |
| `ultimoAvisoDeteccion` | `float` | `AiBrain.Tactica.cs:172` | hook propio *(revisar si cubre este campo)* |
| `proximoGrito` | `float` | `AiBrain.Tactica.cs:502` | hook propio *(revisar si cubre este campo)* |
| `ultimoAvisoDeSeguir` | `float` | `AiBrain.Tactica.cs:516` | hook propio *(revisar si cubre este campo)* |
| `RadioDeRegresoForzado` | `float` | `AiBrain.Tactica.cs:518` | hook propio *(revisar si cubre este campo)* |
| `RadioDeSeguirEnCombateCubierto` | `float` | `AiBrain.Tactica.cs:519` | hook propio *(revisar si cubre este campo)* |
| `DistanciaParaSeguir` | `float` | `AjustesDeEscuadra.cs:33` | `ReinicioDeEstaticos` |
| `DistanciaParaDetenerse` | `float` | `AjustesDeEscuadra.cs:34` | `ReinicioDeEstaticos` |
| `SeguirDesdeCobertura` | `bool` | `AjustesDeEscuadra.cs:35` | `ReinicioDeEstaticos` |
| `DistanciaLateralFormacion` | `float` | `AjustesDeEscuadra.cs:36` | `ReinicioDeEstaticos` |
| `DistanciaAtrasFormacion` | `float` | `AjustesDeEscuadra.cs:37` | `ReinicioDeEstaticos` |
| `Lider` | `Soldier` | `AjustesDeEscuadra.cs:41` | `ReinicioDeEstaticos` |
| `Correr` | `bool` | `AjustesDeEscuadra.cs:45` | `ReinicioDeEstaticos` |
| `UnOficialCada` | `int` | `ActivadorGoap.cs:25` | hook propio *(revisar si cubre este campo)* |
| `director` | `MonoBehaviour` | `ActivadorGoap.cs:35` | hook propio *(revisar si cubre este campo)* |
| `reloj` | `float` | `ActivadorGoap.cs:36` | hook propio *(revisar si cubre este campo)* |
| `BandosIguales` | `bool` | `ActivadorGoap.cs:40` | hook propio *(revisar si cubre este campo)* |
| `Elegidos` | `IReadOnlyList<Elegido>` | `ActivadorGoap.cs:52` | hook propio *(revisar si cubre este campo)* |
| `partida` | `int` | `MedidaGoap.cs:27` | hook propio *(revisar si cubre este campo)* |
| `limiteReal` | `double` | `MedidaGoap.cs:32` | hook propio *(revisar si cubre este campo)* |
| `faseEn` | `float` | `MedidaGoap.cs:34` | hook propio *(revisar si cubre este campo)* |
| `ConFotos` | `bool` | `MedidaGoap.cs:45` | hook propio *(revisar si cubre este campo)* |
| `Escena` | `string` | `MedidaGoap.cs:47` | hook propio *(revisar si cubre este campo)* |
| `Salida` | `string` | `MedidaGoap.cs:48` | hook propio *(revisar si cubre este campo)* |
| `Partidas` | `int` | `MedidaGoap.cs:49` | hook propio *(revisar si cubre este campo)* |
| `Tope` | `float` | `MedidaGoap.cs:50` | hook propio *(revisar si cubre este campo)* |
| `Enteras` | `string[]` | `MedidaGoap.cs:69` | hook propio *(revisar si cubre este campo)* |
| `GoapEnEsta` | `bool` | `MedidaGoap.cs:128` | hook propio *(revisar si cubre este campo)* |
| `Semilla` | `int` | `MedidaGoap.cs:130` | hook propio *(revisar si cubre este campo)* |
| `Forzado` | `bool?` | `InterruptorGoap.cs:13` | hook propio *(revisar si cubre este campo)* |
| `porArgumento` | `bool?` | `InterruptorGoap.cs:14` | hook propio *(revisar si cubre este campo)* |
| `PresupuestoPorCuadro` | `int` | `ServicioGoap.cs:12` | hook propio *(revisar si cubre este campo)* |
| `turnos` | `int` | `ServicioGoap.cs:16` | hook propio *(revisar si cubre este campo)* |
| `actual` | `AgenteGoap` | `ServicioGoap.cs:25` | hook propio *(revisar si cubre este campo)* |
| `Acciones` | `AccionGoap[]` | `ServicioGoap.cs:47` | `ReinicioDeEstaticos` |
| `EnCola` | `int` | `ServicioGoap.cs:48` | hook propio *(revisar si cubre este campo)* |
| `proximo` | `float` | `VigilanteDeAtascos.cs:34` | `ReinicioDeEstaticos` |
| `LodPorDistancia` | `bool` | `WorldSimulationDriver.cs:55` | **nada** |
| `tickNumero` | `int` | `WorldSimulationDriver.cs:57` | **nada** |
| `proxima` | `float` | `FotosDeClima.cs:16` | **nada** |
| `limite` | `double` | `MedirClima.cs:23` | **nada** |
| `inicio` | `float` | `MedirClima.cs:24` | `ReinicioDeEstaticos` |
| `enganchado` | `bool` | `MedirClima.cs:25` | **nada** |
| `creados` | `int` | `HelicopteroDeAtaque.cs:16` | hook propio *(revisar si cubre este campo)* |
| `punto` | `Texture2D` | `KitDeAmbiente.cs:13` | hook propio *(revisar si cubre este campo)* |
| `proximoEstallido` | `int` | `KitDeAmbiente.cs:82` | hook propio *(revisar si cubre este campo)* |
| `Volumen` | `float` | `KitDeAmbiente.cs:147` | hook propio *(revisar si cubre este campo)* |
| `proximaFuente` | `int` | `KitDeAmbiente.cs:163` | hook propio *(revisar si cubre este campo)* |
| `fuerza` | `float` | `KitDeAmbiente.cs:228` | hook propio *(revisar si cubre este campo)* |
| `Oyente` | `Vector3` | `KitDeAmbiente.cs:229` | hook propio *(revisar si cubre este campo)* |
| `Activada` | `bool` | `TormentaDeCuenca.cs:23` | hook propio *(revisar si cubre este campo)* |
| `arena` | `ArenaDeOlas` | `AntiTrabas.cs:17` | hook propio *(revisar si cubre este campo)* |
| `quieto` | `float` | `AntiTrabas.cs:19` | hook propio *(revisar si cubre este campo)* |
| `activo` | `bool?` | `BestiarioEnCampana.cs:14` | hook propio *(revisar si cubre este campo)* |
| `nivel` | `NivelZombi` | `BestiarioEnCampana.cs:20` | hook propio *(revisar si cubre este campo)* |
| `proximo` | `float` | `BestiarioEnCampana.cs:22` | hook propio *(revisar si cubre este campo)* |
| `azar` | `System.Random` | `BestiarioEnCampana.cs:24` | hook propio *(revisar si cubre este campo)* |
| `Activo` | `bool` | `BestiarioEnOlas.cs:10` | `ReinicioDeEstaticos` |
| `Ficha` | `FichaDeEnemigo` | `BestiarioPoligono.cs:13` | hook propio *(revisar si cubre este campo)* |
| `Activo` | `bool` | `BestiarioPoligono.cs:14` | `ReinicioDeEstaticos` |
| `ElPilotoTira` | `bool` | `BestiarioPoligono.cs:16` | hook propio *(revisar si cubre este campo)* |
| `cartel` | `GameObject` | `BestiarioPoligono.cs:17` | hook propio *(revisar si cubre este campo)* |
| `arena` | `ArenaDeOlas` | `BestiarioPoligono.cs:18` | hook propio *(revisar si cubre este campo)* |
| `bicho` | `InfectadoDeBestiario` | `BestiarioPoligono.cs:20` | hook propio *(revisar si cubre este campo)* |
| `espera` | `float` | `BestiarioPoligono.cs:21` | hook propio *(revisar si cubre este campo)* |
| `creados` | `int` | `BestiarioPoligono.cs:22` | hook propio *(revisar si cubre este campo)* |
| `todos` | `List<FichaDeEnemigo>` | `Catalogo.cs:90` | `ReinicioDeEstaticos` |
| `Todos` | `IReadOnlyList<FichaDeEnemigo>` | `Catalogo.cs:92` | **nada** |
| `distintos` | `int` | `Catalogo.cs:96` | **nada** |
| `variantes` | `HashSet<string>` | `Catalogo.cs:97` | **nada** |
| `cerradas` | `int` | `ChecksCoherencia.Bestiario.cs:106` | **nada** |
| `robustos` | `Juego[]` | `ChecksCoherencia.BestiarioBusqueda.cs:105` | **nada** |
| `juego` | `Juego` | `ChecksCoherencia.BestiarioTotal.cs:34` | **nada** |
| `Columna` | `Vector3` | `ChecksCoherencia.BestiarioTotal.cs:35` | **nada** |
| `medicion` | `string[][]` | `ChecksCoherencia.BestiarioTotal.cs:300` | **nada** |
| `mascaras` | `List<SiluetasEnMascara.Mascara>` | `ChecksCoherencia.BestiarioTotal.cs:302` | **nada** |
| `porArmar` | `FichaDeEnemigo` | `InfectadoDeBestiario.cs:40` | **nada** |
| `No` | `Maniobra` | `Modulos.cs:49` | `ReinicioDeEstaticos` |
| `activo` | `bool?` | `NeutralesDeBestiario.cs:22` | hook propio *(revisar si cubre este campo)* |
| `actual` | `NeutralesDeBestiario` | `NeutralesDeBestiario.cs:28` | hook propio *(revisar si cubre este campo)* |
| `TextoDeSoldados` | `string` | `PantallaDeBestiario.cs:102` | **nada** |
| `TextoDeCampana` | `string` | `PantallaDeBestiario.cs:104` | **nada** |
| `reserva` | `Transform` | `Peligros.cs:43` | hook propio *(revisar si cubre este campo)* |
| `creados` | `int` | `Peligros.cs:62` | hook propio *(revisar si cubre este campo)* |
| `turno` | `int` | `Voces.cs:50` | **nada** |
| `cached` | `bool?` | `CameraFxSettings.cs:23` | **nada** |
| `ProveedorDeRtsForzado` | `System.Func<bool>` | `CameraRig.cs:467` | **nada** |
| `RtsForzado` | `bool` | `CameraRig.cs:468` | **nada** |
| `LimiteDePaneoRts` | `Rect?` | `CameraRig.cs:976` | **nada** |
| `bloque` | `MaterialPropertyBlock` | `AmbienteDeMision.cs:23` | **nada** |
| `actos` | `ActoDeLibreta[]` | `ModeloDeMision.cs:68` | **nada** |
| `misiones` | `MisionDeActo[]` | `ModeloDeMision.cs:70` | **nada** |
| `filas` | `List<MonstruosDeCampana>` | `MonstruosDeMision.cs:21` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `IReadOnlyList<MonstruosDeCampana>` | `MonstruosDeMision.cs:23` | hook propio *(revisar si cubre este campo)* |
| `ultima` | `MisionDeActo` | `PantallaDeLibreta.cs:20` | hook propio *(revisar si cubre este campo)* |
| `volvioDeMision` | `bool` | `PantallaDeLibreta.cs:21` | hook propio *(revisar si cubre este campo)* |
| `RegeneracionPermitida` | `bool` | `Health.cs:33` | `ReinicioDeEstaticos` |
| `nextInstanceId` | `int` | `Projectile.cs:40` | `ReinicioDeEstaticos` |
| `MaxExplosionesVisualesPorFrame` | `int` | `Projectile.cs:1122` | `ReinicioDeEstaticos` |
| `frameDeEfectos` | `int` | `Projectile.cs:1126` | `ReinicioDeEstaticos` |
| `EfectosEnCola` | `int` | `Projectile.cs:1130` | `ReinicioDeEstaticos` |
| `HeadshotMataAlInstante` | `bool` | `Projectile.cs:1254` | `ReinicioDeEstaticos` |
| `BandosIguales` | `bool` | `Projectile.cs:1257` | `ReinicioDeEstaticos` |
| `damageSub` | `System.IDisposable` | `TeamCombatState.cs:9` | `ReinicioDeEstaticos` |
| `CargadoresDeReserva` | `int` | `WeaponHolder.cs:220` | `ReinicioDeEstaticos` |
| `ReservasActivas` | `bool` | `WeaponHolder.cs:221` | `ReinicioDeEstaticos` |
| `MunicionInfinitaConModoDios` | `bool` | `WeaponHolder.cs:228` | `ReinicioDeEstaticos` |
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
| `vigilante` | `Vigilante` | `ContextoDeBug.cs:31` | hook propio *(revisar si cubre este campo)* |
| `sello` | `string` | `ContextoDeBug.cs:105` | hook propio *(revisar si cubre este campo)* |
| `moverEsEnemigo` | `bool` | `Deslizador.cs:42` | **nada** |
| `actual` | `NivelDificultad?` | `Dificultad.cs:34` | hook propio *(revisar si cubre este campo)* |
| `FuegoAmigoExplosivo` | `bool` | `Dificultad.cs:45` | hook propio *(revisar si cubre este campo)* |
| `PerfilActual` | `Perfil` | `Dificultad.cs:94` | hook propio *(revisar si cubre este campo)* |
| `FactorDeCantidad` | `float` | `Dificultad.cs:151` | hook propio *(revisar si cubre este campo)* |
| `Habilitada` | `bool` | `DificultadAdaptativa.cs:16` | hook propio *(revisar si cubre este campo)* |
| `Forzado` | `float?` | `DificultadAdaptativa.cs:18` | hook propio *(revisar si cubre este campo)* |
| `RelojDeLaOla` | `Func<float>` | `DificultadAdaptativa.cs:20` | hook propio *(revisar si cubre este campo)* |
| `Factor` | `float` | `DificultadAdaptativa.cs:22` | hook propio *(revisar si cubre este campo)* |
| `ultimoDano` | `float` | `DificultadAdaptativa.cs:27` | hook propio *(revisar si cubre este campo)* |
| `salida` | `StreamWriter` | `GameLog.cs:18` | hook propio *(revisar si cubre este campo)* |
| `escritos` | `int` | `GameLog.cs:19` | hook propio *(revisar si cubre este campo)* |
| `ultimaEscritura` | `float` | `GameLog.cs:20` | hook propio *(revisar si cubre este campo)* |
| `pendiente` | `bool` | `GameLog.cs:21` | hook propio *(revisar si cubre este campo)* |
| `FilePath` | `string` | `GameLog.cs:47` | hook propio *(revisar si cubre este campo)* |
| `Grabando` | `bool` | `GrabadorDePartida.cs:31` | hook propio *(revisar si cubre este campo)* |
| `nvencOk` | `bool?` | `GrabadorDePartida.cs:66` | hook propio *(revisar si cubre este campo)* |
| `Activa` | `bool` | `IluminacionTactica.cs:24` | `ReinicioDeEstaticos` |
| `CantidadDeLuces` | `int` | `IluminacionTactica.cs:38` | hook propio *(revisar si cubre este campo)* |
| `subDano` | `IDisposable` | `InteligenciaDeEnemigos.cs:26` | hook propio *(revisar si cubre este campo)* |
| `NombreDelIdioma` | `string` | `Loc.cs:122` | `ReinicioDeEstaticos` |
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
| `HilosDeHorneado` | `int` | `NavMeshViva.cs:51` | hook propio *(revisar si cubre este campo)* |
| `Rehaciendo` | `bool` | `NavMeshViva.cs:52` | hook propio *(revisar si cubre este campo)* |
| `rehorneosDesdeCompleta` | `int` | `NavMeshViva.cs:128` | hook propio *(revisar si cubre este campo)* |
| `reflexionFallo` | `bool` | `NavMeshViva.cs:130` | hook propio *(revisar si cubre este campo)* |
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
| `PruebaMarcarBug` | `bool` | `SesionLog.cs:97` | hook propio *(revisar si cubre este campo)* |
| `DialogoAbierto` | `bool` | `SesionLog.cs:99` | hook propio *(revisar si cubre este campo)* |
| `fpsSuave` | `float` | `SesionLog.cs:562` | hook propio *(revisar si cubre este campo)* |
| `TextoIndicadorDeBug` | `string` | `SesionLog.cs:675` | hook propio *(revisar si cubre este campo)* |
| `built` | `bool` | `SpatialGrid.cs:45` | hook propio *(revisar si cubre este campo)* |
| `CellCount` | `int` | `SpatialGrid.cs:52` | hook propio *(revisar si cubre este campo)* |
| `Habilitada` | `bool` | `SubidaDeBug.cs:47` | **nada** |
| `http` | `HttpClient` | `SubidaDeBug.cs:54` | **nada** |
| `Http` | `HttpClient` | `SubidaDeBug.cs:57` | **nada** |
| `SubeAlSheet` | `bool` | `SubidaDeBug.cs:70` | **nada** |
| `Disponible` | `bool` | `SubidaDeBug.cs:74` | **nada** |
| `CarpetaPendientes` | `string` | `SubidaDeBug.cs:75` | **nada** |
| `activo` | `SueloDeTerreno` | `SueloDeTerreno.cs:34` | **nada** |
| `Activo` | `SueloDeTerreno` | `SueloDeTerreno.cs:36` | `ReinicioDeEstaticos` |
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
| `Segundos` | `float` | `AjustesDePartida.cs:28` | `ReinicioDeEstaticos` |
| `bloque` | `MaterialPropertyBlock` | `Bandera.cs:28` | **nada** |
| `Todos` | `IReadOnlyList<ItemDeCompra>` | `CatalogoDeUnidades.cs:167` | **nada** |
| `MejorPuntaje` | `int` | `DominioDirector.cs:54` | **nada** |
| `limiteReal` | `double` | `SerieDeDominio.cs:19` | **nada** |
| `Total` | `int` | `SerieDeDominio.cs:27` | **nada** |
| `Jugadas` | `int` | `SerieDeDominio.cs:30` | **nada** |
| `deEscena` | `Vector3[]` | `MapaDeDominio.cs:19` | **nada** |
| `todos` | `bool` | `AjustesDeCampo.cs:15` | `ReinicioDeEstaticos` |
| `prisma` | `Mesh` | `CB06_Casquillos.cs:36` | hook propio *(revisar si cubre este campo)* |
| `disco` | `Mesh` | `CB08_Charcos.cs:56` | hook propio *(revisar si cubre este campo)* |
| `material` | `Material` | `CB08_Charcos.cs:57` | hook propio *(revisar si cubre este campo)* |
| `cubo` | `Mesh` | `CB13_DanoDeVehiculo.cs:36` | `ReinicioDeEstaticos` |
| `matPlaca` | `Material` | `CB13_DanoDeVehiculo.cs:37` | `ReinicioDeEstaticos` |
| `disco` | `Texture2D` | `CB13_DanoDeVehiculo.cs:221` | `ReinicioDeEstaticos` |
| `manchas` | `Texture2D` | `CB19_Supresion.cs:35` | **nada** |
| `tela` | `Mesh` | `CB25_Bengala.cs:30` | **nada** |
| `matTela` | `Material` | `CB25_Bengala.cs:31` | **nada** |
| `Prueba` | `Vector3?` | `CB26_Reflectores.cs:13` | hook propio *(revisar si cubre este campo)* |
| `quad` | `Mesh` | `CB29_FrenteLejano.cs:26` | hook propio *(revisar si cubre este campo)* |
| `bloque` | `MaterialPropertyBlock` | `CB33_Marcadores.cs:137` | **nada** |
| `Anillo` | `Mesh` | `CB33_Marcadores.cs:140` | **nada** |
| `Prueba` | `Vector3?` | `CB36_LenteSucia.cs:39` | hook propio *(revisar si cubre este campo)* |
| `atlas` | `Texture2D` | `CintaDeSuelo.cs:417` | hook propio *(revisar si cubre este campo)* |
| `relojDeFuego` | `float` | `InfluenciaDeCampo.cs:42` | `ReinicioDeEstaticos` |
| `factorDeVision` | `float` | `InfluenciaDeCampo.cs:43` | `ReinicioDeEstaticos` |
| `Total` | `int` | `InfluenciaDeCampo.cs:48` | `ReinicioDeEstaticos` |
| `OidoEfectivo` | `float` | `InfluenciaDeCampo.cs:60` | `ReinicioDeEstaticos` |
| `VisionEfectiva` | `float` | `InfluenciaDeCampo.cs:61` | `ReinicioDeEstaticos` |
| `vivas` | `int` | `PresupuestoDeEfectos.cs:35` | hook propio *(revisar si cubre este campo)* |
| `Factor` | `float` | `PresupuestoDeEfectos.cs:38` | hook propio *(revisar si cubre este campo)* |
| `TopeGlobalDeParticulas` | `int` | `PresupuestoDeEfectos.cs:39` | hook propio *(revisar si cubre este campo)* |
| `TopeGlobalDeEmisores` | `int` | `PresupuestoDeEfectos.cs:40` | hook propio *(revisar si cubre este campo)* |
| `ParticulasVivas` | `int` | `PresupuestoDeEfectos.cs:41` | hook propio *(revisar si cubre este campo)* |
| `quad` | `Mesh` | `SelloDeSuelo.cs:24` | **nada** |
| `monton` | `Texture2D` | `TexturasDeRastro.cs:10` | hook propio *(revisar si cubre este campo)* |
| `Acento` | `Color` | `EnemigoDron.cs:25` | **nada** |
| `Acento` | `Color` | `EnemigoFogonero.cs:32` | **nada** |
| `Acento` | `Color` | `EnemigoMortero.cs:21` | **nada** |
| `Acento` | `Color` | `EnemigoMula.cs:21` | **nada** |
| `Acento` | `Color` | `EnemigoOficial.cs:23` | `ReinicioDeEstaticos` |
| `Acento` | `Color` | `EnemigoZapador.cs:20` | `ReinicioDeEstaticos` |
| `instancia` | `InterferenciaDeSenal` | `InterferenciaDeSenal.cs:13` | hook propio *(revisar si cubre este campo)* |
| `bloque` | `MaterialPropertyBlock` | `KitDeEnemigo.cs:36` | hook propio *(revisar si cubre este campo)* |
| `Acero` | `Material` | `KitDeEnemigo.cs:123` | hook propio *(revisar si cubre este campo)* |
| `Metal` | `Material` | `KitDeEnemigo.cs:124` | hook propio *(revisar si cubre este campo)* |
| `Oliva` | `Material` | `KitDeEnemigo.cs:125` | hook propio *(revisar si cubre este campo)* |
| `Caucho` | `Material` | `KitDeEnemigo.cs:126` | hook propio *(revisar si cubre este campo)* |
| `Vivos` | `IReadOnlyList<EnemigoDeCampo>` | `KitDeEnemigo.cs:236` | `ReinicioDeEstaticos` |
| `EnCache` | `int` | `MallaProcedural.cs:14` | hook propio *(revisar si cubre este campo)* |
| `Activas` | `IReadOnlyList<MinaDeZapador>` | `MinaDeZapador.cs:21` | `ReinicioDeEstaticos` |
| `PilotoForzado` | `bool` | `BanderaDirector.cs:56` | hook propio *(revisar si cubre este campo)* |
| `CapturasForzadas` | `int` | `BanderaDirector.cs:57` | hook propio *(revisar si cubre este campo)* |
| `CtfPartidasPorMapa` | `int` | `ChecksCoherencia.BanderaEnPlay.cs:56` | hook propio *(revisar si cubre este campo)* |
| `fotos` | `int` | `PartidaDeBanderaAutomatica.cs:21` | **nada** |
| `sembrada` | `bool` | `PartidaDeBanderaAutomatica.cs:22` | **nada** |
| `perfilInformado` | `bool` | `PartidaDeBanderaAutomatica.cs:29` | **nada** |
| `actual` | `GameObject` | `PanelDeBandera.cs:14` | hook propio *(revisar si cubre este campo)* |
| `rutina` | `IEnumerator` | `RecorridoDeGalerias.cs:25` | **nada** |
| `salida` | `string` | `RecorridoDeGalerias.cs:26` | **nada** |
| `limite` | `float` | `RecorridoDeGalerias.cs:27` | **nada** |
| `fallas` | `int` | `RecorridoDeGalerias.cs:28` | **nada** |
| `Escena` | `string` | `RecorridoDeGalerias.cs:106` | **nada** |
| `Panel` | `PantallaDeGalerias` | `RecorridoDeGalerias.cs:108` | **nada** |
| `PanelAbierto` | `bool` | `RecorridoDeGalerias.cs:110` | **nada** |
| `pasoDeTecla` | `int` | `RecorridoDeGalerias.cs:214` | **nada** |
| `teclaPedida` | `Key` | `RecorridoDeGalerias.cs:215` | **nada** |
| `teclado` | `Keyboard` | `RecorridoDeGalerias.cs:216` | **nada** |
| `todas` | `Exhibidor[]` | `Exhibidor.cs:115` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `IReadOnlyList<Exhibidor>` | `Exhibidor.cs:117` | hook propio *(revisar si cubre este campo)* |
| `actual` | `PantallaDeGalerias` | `PantallaDeGalerias.cs:18` | hook propio *(revisar si cubre este campo)* |
| `Actual` | `PantallaDeGalerias` | `PantallaDeGalerias.cs:20` | hook propio *(revisar si cubre este campo)* |
| `pedido` | `bool` | `PantallaDeGalerias.cs:151` | hook propio *(revisar si cubre este campo)* |
| `Pedida` | `string` | `VisorDeGaleria.cs:23` | hook propio *(revisar si cubre este campo)* |
| `botonDelMenu` | `Button` | `DiarioDeHistoria.cs:21` | hook propio *(revisar si cubre este campo)* |
| `BotonDelMenu` | `Button` | `DiarioDeHistoria.cs:23` | hook propio *(revisar si cubre este campo)* |
| `forzada` | `bool` | `DirectorDeHistoria.cs:59` | hook propio *(revisar si cubre este campo)* |
| `carpeta` | `string` | `CapturasDeHistoria.cs:17` | **nada** |
| `cuadroDeCierre` | `int` | `EscenaDeHistoria.cs:21` | hook propio *(revisar si cubre este campo)* |
| `CapturaEsc` | `bool` | `EscenaDeHistoria.cs:24` | hook propio *(revisar si cubre este campo)* |
| `PilotoDeSuelo` | `Action<float>` | `RecorridoDeHistoria.cs:134` | hook propio *(revisar si cubre este campo)* |
| `SoltarPiloto` | `Action` | `RecorridoDeHistoria.cs:135` | hook propio *(revisar si cubre este campo)* |
| `CapituloEnCurso` | `int` | `RegistroDeCampana.cs:30` | **nada** |
| `Bajas` | `int` | `RegistroDeCampana.cs:71` | **nada** |
| `Derrotas` | `int` | `RegistroDeCampana.cs:72` | **nada** |
| `HayFinal` | `bool` | `RegistroDeCampana.cs:82` | **nada** |
| `Final` | `FinalDeCampana` | `RegistroDeCampana.cs:84` | **nada** |
| `Volumen` | `float` | `SonidoDeRadio.cs:42` | hook propio *(revisar si cubre este campo)* |
| `Paso` | `float` | `UiDeHistoria.cs:73` | **nada** |
| `Todas` | `IReadOnlyList<FichaDeInfectado>` | `CatalogoDeInfectados.cs:40` | **nada** |
| `proximo` | `float` | `RolRequerido.cs:15` | **nada** |
| `actual` | `FabricaGeo` | `FabricaGeo.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Actual` | `FabricaGeo` | `FabricaGeo.cs:20` | hook propio *(revisar si cubre este campo)* |
| `medidasGeo` | `List<Medida>` | `ChecksCoherencia.MilGeo.cs:20` | **nada** |
| `Fuente` | `Func<IEnumerable<string>>` | `CatalogoGeo.cs:12` | **nada** |
| `FuenteDeConteo` | `Func<string>` | `CatalogoGeo.cs:13` | **nada** |
| `actual` | `CatalogoGeo` | `CatalogoGeo.cs:14` | **nada** |
| `Actual` | `CatalogoGeo` | `CatalogoGeo.cs:15` | **nada** |
| `cara` | `Vector3[]` | `Geometria.cs:110` | `ReinicioDeEstaticos` |
| `area` | `float[]` | `Geometria.cs:111` | `ReinicioDeEstaticos` |
| `punto` | `int[]` | `Geometria.cs:112` | `ReinicioDeEstaticos` |
| `pendiente` | `bool` | `PoligonoDePiezas.cs:24` | hook propio *(revisar si cubre este campo)* |
| `escenaLeida` | `Scene` | `VarianteDeEfecto.cs:20` | **nada** |
| `nombreLeido` | `string` | `VarianteDeEfecto.cs:22` | **nada** |
| `caminable` | `CaminableMil` | `VestidoDeNivel.cs:334` | hook propio *(revisar si cubre este campo)* |
| `milConteo` | `Conteo` | `ChecksCoherencia.MilPre.cs:33` | **nada** |
| `estadoDibujado` | `int` | `Program.cs:13` | **nada** |
| `zero` | `Vector2` | `Stub.cs:9` | **nada** |
| `one` | `Vector2` | `Stub.cs:10` | `ReinicioDeEstaticos` |
| `up` | `Vector2` | `Stub.cs:11` | **nada** |
| `right` | `Vector2` | `Stub.cs:12` | **nada** |
| `zero` | `Vector3` | `Stub.cs:30` | **nada** |
| `one` | `Vector3` | `Stub.cs:31` | `ReinicioDeEstaticos` |
| `up` | `Vector3` | `Stub.cs:32` | **nada** |
| `down` | `Vector3` | `Stub.cs:33` | **nada** |
| `right` | `Vector3` | `Stub.cs:34` | **nada** |
| `left` | `Vector3` | `Stub.cs:35` | **nada** |
| `forward` | `Vector3` | `Stub.cs:36` | **nada** |
| `back` | `Vector3` | `Stub.cs:37` | **nada** |
| `operator` | `bool` | `Stub.cs:48` | **nada** |
| `identity` | `Quaternion` | `Stub.cs:70` | **nada** |
| `actual` | `CatalogoDePiezas` | `CatalogoDePiezas.cs:12` | **nada** |
| `EnCache` | `int` | `ArmadoDePieza.cs:12` | hook propio *(revisar si cubre este campo)* |
| `material` | `Material` | `Materiales.cs:8` | hook propio *(revisar si cubre este campo)* |
| `Celdas` | `int` | `Materiales.cs:9` | hook propio *(revisar si cubre este campo)* |
| `ultimo` | `int` | `FxMil.cs:31` | hook propio *(revisar si cubre este campo)* |
| `Activos` | `int` | `FxMil.cs:33` | hook propio *(revisar si cubre este campo)* |
| `Creadas` | `int` | `FxMil.cs:34` | hook propio *(revisar si cubre este campo)* |
| `actual` | `FxMilReloj` | `FxMil.cs:129` | hook propio *(revisar si cubre este campo)* |
| `pisoActual` | `Transform` | `GaleriaMilFx.cs:63` | **nada** |
| `bufer` | `ParticleSystem.Particle[]` | `MedidorUnity.cs:28` | **nada** |
| `actual` | `CatalogoFx` | `FxModelo.cs:130` | **nada** |
| `Actual` | `CatalogoFx` | `FxModelo.cs:131` | **nada** |
| `Nombres` | `IEnumerable<string>` | `CatalogoDeVista.cs:40` | **nada** |
| `Nombres` | `IEnumerable<string>` | `CatalogoDeVista.cs:96` | **nada** |
| `actual` | `LienzoNucleo` | `LienzoNucleo.cs:10` | **nada** |
| `actual` | `NucleoMil` | `NucleoMil.cs:17` | **nada** |
| `Actual` | `NucleoMil` | `NucleoMil.cs:19` | **nada** |
| `Existe` | `bool` | `NucleoMil.cs:20` | **nada** |
| `bufer` | `ParticleSystem.Particle[]` | `NucleoMil.cs:25` | **nada** |
| `quad` | `Mesh` | `NucleoMil.cs:28` | **nada** |
| `SupervivientesForzados` | `int` | `EstadisticasDeMision.cs:197` | hook propio *(revisar si cubre este campo)* |
| `SegundosDeMision` | `float` | `EstadisticasDeMision.cs:203` | hook propio *(revisar si cubre este campo)* |
| `avisoDeCuenta` | `bool` | `EstadoDePartida.cs:40` | `ReinicioDeEstaticos` |
| `outcomeSuelto` | `GameOutcomeController` | `EstadoDePartida.cs:42` | `ReinicioDeEstaticos` |
| `Activo` | `bool` | `MisionDirector.cs:34` | `ReinicioDeEstaticos` |
| `MaterialDeLaton` | `Material` | `PivoteMetralleta.cs:91` | hook propio *(revisar si cubre este campo)* |
| `ColorDeEmision` | `Color` | `PivoteMetralleta.cs:92` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `CasquillosDeMetralleta` | `PivoteMetralleta.cs:93` | hook propio *(revisar si cubre este campo)* |
| `PisoY` | `float` | `PivoteMetralleta.cs:94` | hook propio *(revisar si cubre este campo)* |
| `material` | `Material` | `PivoteMetralleta.cs:103` | hook propio *(revisar si cubre este campo)* |
| `enEspejo` | `SimMoba[]` | `ChecksCoherencia.Moba.cs:29` | **nada** |
| `nombresCortos` | `string[]` | `HudMoba.cs:31` | **nada** |
| `EnRed` | `bool` | `JuegoMoba.Red.cs:24` | `ReinicioDeEstaticos` |
| `Copia` | `bool` | `JuegoMoba.Red.cs:25` | `ReinicioDeEstaticos` |
| `Apuro` | `float` | `JuegoMoba.Red.cs:38` | `ReinicioDeEstaticos` |
| `LargoDeVia` | `float` | `MapaMoba.cs:23` | **nada** |
| `libre` | `bool[]` | `MapaMoba.cs:110` | **nada** |
| `Proveedor` | `ProveedorDeNeutrales` | `NeutralesMoba.cs:30` | hook propio *(revisar si cubre este campo)* |
| `Forzada` | `bool?` | `ComposicionDeEnemigos.cs:66` | hook propio *(revisar si cubre este campo)* |
| `Habilitada` | `bool` | `ComposicionDeEnemigos.cs:67` | hook propio *(revisar si cubre este campo)* |
| `DificultadActual` | `NivelDificultad` | `ComposicionDeEnemigos.cs:76` | hook propio *(revisar si cubre este campo)* |
| `desde` | `double` | `FotoDeResultadoN2.cs:18` | **nada** |
| `mascara` | `int` | `FotoDeResultadoN2.cs:19` | **nada** |
| `pendientes` | `List<string>` | `PilotoDeNiveles.cs:66` | **nada** |
| `auxilio` | `float` | `PilotoDeNiveles.cs:68` | **nada** |
| `SinProteccion` | `bool` | `PilotoDeNiveles.cs:108` | **nada** |
| `proximoPedido` | `float` | `PilotoDeNiveles.cs:113` | **nada** |
| `cuadroDelLatido` | `int` | `PilotoDeNiveles.cs:151` | **nada** |
| `inicio` | `float` | `PilotoDeNiveles.cs:152` | `ReinicioDeEstaticos` |
| `fase` | `string` | `PilotoDeNiveles.cs:153` | **nada** |
| `nivel` | `DirectorDeNivelBase` | `PilotoDeNiveles.cs:154` | **nada** |
| `mision` | `MisionDirector` | `PilotoDeNiveles.cs:155` | **nada** |
| `peorRachaFase` | `string` | `PilotoDeNiveles.cs:159` | **nada** |
| `proximaCompra` | `float` | `PilotoDeNiveles.cs:275` | **nada** |
| `compras` | `int` | `PilotoDeNiveles.cs:276` | **nada** |
| `blancoFirme` | `Soldier` | `PilotoDeNiveles.cs:330` | **nada** |
| `sinDanoDesde` | `float` | `PilotoDeNiveles.cs:333` | **nada** |
| `FrenosDejados` | `int` | `PilotoDeNiveles.cs:335` | **nada** |
| `vidaDelFreno` | `int` | `PilotoDeNiveles.cs:337` | **nada** |
| `proximoTajo` | `float` | `PilotoDeNiveles.cs:500` | **nada** |
| `finDesde` | `double` | `PilotoDeNiveles.cs:504` | **nada** |
| `cuadros` | `int` | `PruebaDeSigiloN4.cs:19` | **nada** |
| `bloque` | `MaterialPropertyBlock` | `Nivel3_PuenteCortado.cs:53` | **nada** |
| `escena` | `string` | `PuntoDeControlDeNivel.cs:16` | `ReinicioDeEstaticos` |
| `punto` | `Punto` | `PuntoDeControlDeNivel.cs:18` | hook propio *(revisar si cubre este campo)* |
| `pedido` | `bool` | `PuntoDeControlDeNivel.cs:19` | hook propio *(revisar si cubre este campo)* |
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
| `fuente` | `Font` | `CinematicaDeRapel.cs:230` | hook propio *(revisar si cubre este campo)* |
| `limite` | `double` | `LucesPorNivel.cs:19` | **nada** |
| `dibujando` | `Camera` | `LucesPorNivel.cs:46` | **nada** |
| `etapa` | `string` | `PartidaDeResistir.cs:27` | **nada** |
| `destino` | `Vector3?` | `PartidaDeResistir.cs:169` | **nada** |
| `vidaDelBlanco` | `int` | `PartidaDeResistir.cs:173` | **nada** |
| `esquina` | `int` | `PartidaDeResistir.cs:176` | **nada** |
| `fase` | `int` | `SondaDeCarga.cs:18` | **nada** |
| `asalto` | `Soldier` | `SondaDeCarga.cs:20` | **nada** |
| `carga` | `CargaExplosiva` | `SondaDeCarga.cs:21` | `ReinicioDeEstaticos` |
| `Desde1` | `bool` | `SondaDeCarga.cs:22` | **nada** |
| `Encima` | `bool` | `SondaDeCarga.cs:26` | **nada** |
| `Barra` | `bool` | `SondaDeCarga.cs:29` | **nada** |
| `fin` | `float` | `SondaDeFauna.cs:14` | **nada** |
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
| `ProbarBloqueoDelCentro` | `bool` | `OperacionDirector.Centro.cs:127` | **nada** |
| `DesplieguesActivos` | `bool` | `OperacionDirector.Despliegue.cs:14` | **nada** |
| `CoberturaEstacionaria` | `bool` | `OperacionDirector.Extraer.Cobertura.cs:23` | **nada** |
| `CoberturaEnSaltoDePrueba` | `bool` | `OperacionDirector.Extraer.Cobertura.cs:24` | **nada** |
| `HalconEnLaCarrera` | `bool` | `OperacionDirector.Final.cs:33` | **nada** |
| `PruebaDisparar` | `bool` | `OperacionDirector.Final.cs:49` | **nada** |
| `ResistirSinMando` | `bool` | `OperacionDirector.Mando.cs:36` | **nada** |
| `PasosSecuenciales` | `bool` | `OperacionDirector.Mando.cs:1067` | **nada** |
| `ApagarMansion` | `bool` | `OperacionDirector.Mansion.cs:33` | hook propio *(revisar si cubre este campo)* |
| `pantallaDeCamaras` | `Texture2D` | `OperacionDirector.TerminalDeCeldas.cs:56` | **nada** |
| `Activo` | `bool` | `OperacionDirector.cs:58` | `ReinicioDeEstaticos` |
| `MilicianosSuben` | `bool` | `OperacionDirector.cs:278` | **nada** |
| `PruebaMantenerE` | `bool` | `OperacionTerminal.cs:45` | **nada** |
| `PruebaToqueE` | `bool` | `OperacionTerminal.cs:46` | **nada** |
| `fuente` | `Font` | `OperacionTextoMundo.cs:12` | **nada** |
| `bloque` | `MaterialPropertyBlock` | `OperacionTextoMundo.cs:32` | **nada** |
| `SeparacionActiva` | `bool` | `PerroEnemigo.cs:61` | hook propio *(revisar si cubre este campo)* |
| `suave` | `Texture2D` | `PolvoDelDesierto.cs:16` | hook propio *(revisar si cubre este campo)* |
| `foco` | `Vector3` | `PresupuestoDeLuces.cs:19` | hook propio *(revisar si cubre este campo)* |
| `MargenPorVelocidad` | `bool` | `RampaCaminable.cs:20` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `IReadOnlyList<RampaCaminable>` | `RampaCaminable.cs:23` | hook propio *(revisar si cubre este campo)* |
| `frameDeLaLista` | `int` | `RampaCaminable.cs:95` | hook propio *(revisar si cubre este campo)* |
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
| `objetivoHasta` | `float` | `UiDeInteraccion.cs:14` | hook propio *(revisar si cubre este campo)* |
| `ObjetivoCercano` | `bool` | `UiDeInteraccion.cs:15` | hook propio *(revisar si cubre este campo)* |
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
| `proximoAvisoE` | `float` | `Demolicion.cs:87` | `ReinicioDeEstaticos` |
| `Todos` | `IReadOnlyList<DemoledorAsalto>` | `Demolicion.cs:181` | `ReinicioDeEstaticos` |
| `AvisosDeNoSePuede` | `int` | `Demolicion.cs:273` | `ReinicioDeEstaticos` |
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
| `ProbabilidadDeSoltarAhora` | `float` | `MunicionPickup.cs:156` | hook propio *(revisar si cubre este campo)* |
| `head` | `int` | `OrderHistory.cs:35` | **nada** |
| `count` | `int` | `OrderHistory.cs:36` | **nada** |
| `Count` | `int` | `OrderHistory.cs:38` | **nada** |
| `ManejadoAMano` | `Soldier` | `OrderService.cs:38` | **nada** |
| `ultimoAvisoOcupado` | `float` | `OrderService.cs:55` | **nada** |
| `emitiendoOrden` | `bool` | `PedidoDeCuracion.cs:36` | hook propio *(revisar si cubre este campo)* |
| `Activo` | `bool` | `PedidoDeCuracion.cs:88` | `ReinicioDeEstaticos` |
| `medicoPasivo` | `Soldier` | `PedidoDeCuracion.cs:93` | hook propio *(revisar si cubre este campo)* |
| `ProgresoDeReanimar` | `float` | `PedidoDeCuracion.cs:94` | hook propio *(revisar si cubre este campo)* |
| `restante` | `float` | `PedidoDeCuracion.cs:140` | hook propio *(revisar si cubre este campo)* |
| `acumulado` | `float` | `PedidoDeCuracion.cs:142` | hook propio *(revisar si cubre este campo)* |
| `atendiendo` | `bool` | `PedidoDeCuracion.cs:145` | hook propio *(revisar si cubre este campo)* |
| `Atendiendo` | `bool` | `PedidoDeCuracion.cs:146` | hook propio *(revisar si cubre este campo)* |
| `proximoNumero` | `float` | `PedidoDeCuracion.cs:147` | hook propio *(revisar si cubre este campo)* |
| `EnCola` | `int` | `PedidoDeCuracion.cs:165` | hook propio *(revisar si cubre este campo)* |
| `BotiquinActivo` | `bool` | `PedidoDeCuracion.cs:250` | hook propio *(revisar si cubre este campo)* |
| `rechazado` | `Soldier` | `PedidoDeCuracion.cs:289` | hook propio *(revisar si cubre este campo)* |
| `retenido` | `Soldier` | `PedidoDeCuracion.cs:301` | hook propio *(revisar si cubre este campo)* |
| `Retenido` | `Soldier` | `PedidoDeCuracion.cs:302` | hook propio *(revisar si cubre este campo)* |
| `medicoRetenido` | `Soldier` | `PedidoDeCuracion.cs:313` | hook propio *(revisar si cubre este campo)* |
| `proximoReSeguir` | `float` | `PedidoDeCuracion.cs:315` | hook propio *(revisar si cubre este campo)* |
| `proximoEscaneo` | `float` | `PedidoDeCuracion.cs:358` | hook propio *(revisar si cubre este campo)* |
| `AtencionAutomatica` | `bool` | `PedidoDeCuracion.cs:361` | hook propio *(revisar si cubre este campo)* |
| `ReanimarEnCalma` | `bool` | `PedidoDeCuracion.cs:366` | hook propio *(revisar si cubre este campo)* |
| `reanimacionAutomatica` | `bool` | `PedidoDeCuracion.cs:369` | hook propio *(revisar si cubre este campo)* |
| `ReanimacionEsAutomatica` | `bool` | `PedidoDeCuracion.cs:370` | hook propio *(revisar si cubre este campo)* |
| `MiraFijaPorDefecto` | `bool` | `PlayerInputDriver.Vehiculo.cs:187` | `ReinicioDeEstaticos` |
| `SoloEscuadraParaRevivir` | `bool` | `PlayerInputDriver.cs:1750` | `ReinicioDeEstaticos` |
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
| `Desactivado` | `bool` | `AnuncioDeZonas.cs:54` | `ReinicioDeEstaticos` |
| `TopeActivo` | `bool` | `AttackLineManager.cs:27` | **nada** |
| `masterGainCache` | `float?` | `AudioDirector.cs:128` | hook propio *(revisar si cubre este campo)* |
| `cuadroDelReloj` | `int` | `AudioDirector.cs:564` | hook propio *(revisar si cubre este campo)* |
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
| `tintBlock` | `MaterialPropertyBlock` | `CubeFxReactor.cs:293` | **nada** |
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
| `NotaDeResultado` | `string` | `GameOutcomeController.cs:167` | `ReinicioDeEstaticos` |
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
| `raizDeIconos` | `GameObject` | `InteractableDiamond.cs:9` | **nada** |
| `Budget` | `int` | `KillCylinderFx.cs:23` | **nada** |
| `root` | `Transform` | `KillCylinderFx.cs:30` | **nada** |
| `sharedMaterial` | `Material` | `KillCylinderFx.cs:31` | **nada** |
| `propertyBlock` | `MaterialPropertyBlock` | `KillCylinderFx.cs:78` | **nada** |
| `enganchado` | `bool` | `LimpiezaDeEscena.cs:27` | hook propio *(revisar si cubre este campo)* |
| `cuadrado` | `Sprite` | `LoadingScreenController.cs:95` | **nada** |
| `circulo` | `Sprite` | `LoadingScreenController.cs:180` | **nada** |
| `creado` | `bool` | `LuminariasEnRts.cs:19` | hook propio *(revisar si cubre este campo)* |
| `NivelesDev` | `bool` | `MainMenuController.cs:322` | hook propio *(revisar si cubre este campo)* |
| `CantidadDeTarjetas` | `int` | `MainMenuController.cs:326` | hook propio *(revisar si cubre este campo)* |
| `actual` | `MenuAmbiente` | `MenuAmbiente.cs:16` | hook propio *(revisar si cubre este campo)* |
| `cuadroDelEmpujon` | `int` | `MinigunFx.cs:11` | hook propio *(revisar si cubre este campo)* |
| `mallaConoQuad` | `Mesh` | `MinimapIcon.cs:321` | hook propio *(revisar si cubre este campo)* |
| `texturaCono` | `Texture2D` | `MinimapIcon.cs:347` | hook propio *(revisar si cubre este campo)* |
| `shaderTransparente` | `Shader` | `MinimapIcon.cs:412` | hook propio *(revisar si cubre este campo)* |
| `FraccionDelRadio` | `float` | `MinimapIcon.cs:444` | hook propio *(revisar si cubre este campo)* |
| `mallaTriangulo` | `Mesh` | `MinimapIcon.cs:645` | hook propio *(revisar si cubre este campo)* |
| `mallaTrianguloChico` | `Mesh` | `MinimapIcon.cs:704` | hook propio *(revisar si cubre este campo)* |
| `mallaCirculo` | `Mesh` | `MinimapIcon.cs:769` | hook propio *(revisar si cubre este campo)* |
| `mallaRombo` | `Mesh` | `MinimapIcon.cs:812` | hook propio *(revisar si cubre este campo)* |
| `mallaCuadrado` | `Mesh` | `MinimapIcon.cs:851` | hook propio *(revisar si cubre este campo)* |
| `registroCompleto` | `bool` | `MinimapIcon.cs:1037` | hook propio *(revisar si cubre este campo)* |
| `volumenDeCalma` | `float` | `MusicDirector.cs:54` | hook propio *(revisar si cubre este campo)* |
| `estrategiaSource` | `AudioSource` | `MusicDirector.cs:60` | hook propio *(revisar si cubre este campo)* |
| `luchaSource` | `AudioSource` | `MusicDirector.cs:62` | hook propio *(revisar si cubre este campo)* |
| `fuentesListas` | `bool` | `MusicDirector.cs:63` | hook propio *(revisar si cubre este campo)* |
| `combateUltimo` | `bool` | `MusicDirector.cs:64` | hook propio *(revisar si cubre este campo)* |
| `VictoriaLista` | `bool` | `MusicDirector.cs:73` | hook propio *(revisar si cubre este campo)* |
| `VictoriaGenerando` | `bool` | `MusicDirector.cs:74` | hook propio *(revisar si cubre este campo)* |
| `VolumenVictoria` | `float` | `MusicDirector.cs:76` | hook propio *(revisar si cubre este campo)* |
| `VictoriaReproduciendo` | `bool` | `MusicDirector.cs:77` | hook propio *(revisar si cubre este campo)* |
| `VolumenDeLoops` | `float` | `MusicDirector.cs:79` | hook propio *(revisar si cubre este campo)* |
| `himnoClip` | `AudioClip` | `MusicDirector.cs:83` | hook propio *(revisar si cubre este campo)* |
| `himnoTarea` | `System.Threading.Tasks.Task<float[]>` | `MusicDirector.cs:85` | hook propio *(revisar si cubre este campo)* |
| `victoriaSource` | `AudioSource` | `MusicDirector.cs:86` | hook propio *(revisar si cubre este campo)* |
| `runnerVictoria` | `MusicaVictoriaRunner` | `MusicDirector.cs:87` | hook propio *(revisar si cubre este campo)* |
| `CombateForzado` | `bool` | `MusicDirector.cs:208` | hook propio *(revisar si cubre este campo)* |
| `MusicaDeAccionActiva` | `bool` | `MusicDirector.cs:209` | hook propio *(revisar si cubre este campo)* |
| `root` | `Transform` | `MuzzleLightPool.cs:19` | **nada** |
| `TotalCount` | `int` | `MuzzleLightPool.cs:21` | **nada** |
| `enContagio` | `bool` | `ObstacleMarker.cs:287` | hook propio *(revisar si cubre este campo)* |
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
| `texturaDegrade` | `Texture2D` | `PantallaDeResultado.cs:231` | **nada** |
| `spriteDegrade` | `Sprite` | `PantallaDeResultado.cs:232` | **nada** |
| `shaderCache` | `Shader` | `ParticleMaterialFactory.cs:24` | **nada** |
| `ToonActivo` | `bool` | `ParticleMaterialFactory.cs:29` | **nada** |
| `suscripto` | `bool` | `PolvorinSinCartelFlotante.cs:11` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `PrevisualizacionDeCoberturas` | `PrevisualizacionDeCoberturas.cs:19` | hook propio *(revisar si cubre este campo)* |
| `Resaltadas` | `int` | `PrevisualizacionDeCoberturas.cs:21` | hook propio *(revisar si cubre este campo)* |
| `Pendientes` | `int` | `RetiroDeEnemigosCaidos.cs:47` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `RetiroDeEnemigosCaidos` | `RetiroDeEnemigosCaidos.cs:74` | hook propio *(revisar si cubre este campo)* |
| `iniciosEnVentana` | `int` | `RetiroDeEnemigosCaidos.cs:76` | hook propio *(revisar si cubre este campo)* |
| `dobleFlechaMundo` | `Texture2D` | `RoleIconFactory.cs:90` | **nada** |
| `template` | `Material` | `SafeMaterial.cs:19` | **nada** |
| `instancia` | `SalaDespejadaEnRts` | `SalaDespejadaEnRts.cs:14` | hook propio *(revisar si cubre este campo)* |
| `siguiente` | `int` | `SangreFx.cs:15` | hook propio *(revisar si cubre este campo)* |
| `sharedMaterial` | `Material` | `SelectionRingFx.cs:30` | **nada** |
| `propertyBlock` | `MaterialPropertyBlock` | `SelectionRingFx.cs:32` | **nada** |
| `material` | `Material` | `SenaleticaDeNivel.cs:20` | hook propio *(revisar si cubre este campo)* |
| `estampidoFrancotirador` | `AudioClip` | `SfxSintetico.Francotirador.cs:9` | hook propio *(revisar si cubre este campo)* |
| `aguaDeFuente` | `AudioClip` | `SfxSintetico.Fuentes.cs:9` | **nada** |
| `rafagaHeli` | `AudioClip` | `SfxSintetico.RafagaHeli.cs:11` | **nada** |
| `matCirculo` | `Material` | `ShapeMarkerFx.cs:8` | **nada** |
| `matDestino` | `Material` | `ShapeMarkerFx.cs:43` | **nada** |
| `texturaDestino` | `Texture2D` | `ShapeMarkerFx.cs:44` | **nada** |
| `Nombres` | `IReadOnlyList<string>` | `SiluetasDeMinimapa.cs:68` | hook propio *(revisar si cubre este campo)* |
| `Cantidad` | `int` | `SiluetasDeMinimapa.cs:69` | hook propio *(revisar si cubre este campo)* |
| `desde` | `Vector3` | `SombrasDeLuces.cs:27` | hook propio *(revisar si cubre este campo)* |
| `instancia` | `SombrasDeLuces` | `SombrasDeLuces.cs:29` | hook propio *(revisar si cubre este campo)* |
| `SolesGestionados` | `int` | `SombrasDeLuces.cs:56` | hook propio *(revisar si cubre este campo)* |
| `AmbienteActivo` | `bool` | `SonidosDeOperacion.cs:21` | hook propio *(revisar si cubre este campo)* |
| `root` | `Transform` | `SparkleBurstFx.cs:20` | **nada** |
| `root` | `Transform` | `SpriteFx.cs:45` | hook propio *(revisar si cubre este campo)* |
| `apuntado` | `Soldier` | `SquadStateIndicatorView.cs:46` | **nada** |
| `apuntadoHasta` | `float` | `SquadStateIndicatorView.cs:47` | **nada** |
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
| `horneada` | `Mesh` | `WeaponBackRack.cs:34` | **nada** |
| `MinimapIcons` | `IReadOnlyList<MinimapIcon>` | `WorldUiDirector.cs:50` | hook propio *(revisar si cubre este campo)* |
| `etiquetasGuardadas` | `bool` | `WorldUiDirector.cs:62` | hook propio *(revisar si cubre este campo)* |
| `RegisteredCount` | `int` | `WorldUiDirector.cs:72` | hook propio *(revisar si cubre este campo)* |
| `active` | `WorldUiDirector` | `WorldUiDirector.cs:110` | hook propio *(revisar si cubre este campo)* |
| `RevelarEnemigos` | `bool` | `WorldUiDirector.cs:343` | hook propio *(revisar si cubre este campo)* |
| `populated` | `bool` | `WorldUiDirector.cs:370` | hook propio *(revisar si cubre este campo)* |
| `Cantidad` | `int` | `CampanaEnRed.cs:38` | **nada** |
| `EnCurso` | `bool` | `CampanaEnRed.cs:61` | `ReinicioDeEstaticos` |
| `SoyInvitado` | `bool` | `CampanaEnRed.cs:62` | **nada** |
| `Pide` | `bool` | `CoopDeCampana.Invitado.cs:39` | **nada** |
| `Bloquea` | `bool` | `CoopDeCampana.Ordenes.cs:26` | `ReinicioDeEstaticos` |
| `Ahora` | `float` | `CoopDeCampana.cs:94` | `ReinicioDeEstaticos` |
| `relojDeEditor` | `float` | `CoopDeCampana.cs:95` | `ReinicioDeEstaticos` |
| `SinSoldado` | `bool` | `PruebaDeCampanaEnRed.Modos.cs:18` | **nada** |
| `Moba` | `JuegoMoba` | `PruebaDeCampanaEnRed.Modos.cs:134` | **nada** |
| `Coop` | `CoopDeCampana` | `PruebaDeCampanaEnRed.cs:122` | hook propio *(revisar si cubre este campo)* |
| `PorWebSocket` | `bool` | `TransporteFusion.cs:23` | **nada** |
| `servicio` | `IServicioDeSalas` | `ITransporte.cs:51` | **nada** |
| `EnRed` | `bool` | `Sesion.cs:7` | `ReinicioDeEstaticos` |
| `TengoAutoridad` | `bool` | `Sesion.cs:8` | `ReinicioDeEstaticos` |
| `JugadorLocal` | `int` | `Sesion.cs:9` | `ReinicioDeEstaticos` |
| `Red` | `SesionEnRed` | `Sesion.cs:11` | `ReinicioDeEstaticos` |
| `HuellaDeContenido` | `Func<int>` | `SesionEnRed.cs:17` | `ReinicioDeEstaticos` |
| `panelAbierto` | `GameObject` | `MenuRts.cs:37` | hook propio *(revisar si cubre este campo)* |
| `Duelo` | `bool` | `RtsDirector.Red.cs:19` | `ReinicioDeEstaticos` |
| `Mapa` | `int` | `RtsDirector.cs:18` | **nada** |
| `BasesInvertidas` | `bool` | `RtsDirector.cs:19` | **nada** |
| `Dificultad` | `int` | `RtsDirector.cs:20` | **nada** |
| `delCuartel` | `TipoDeUnidad[]` | `RtsIA.cs:169` | **nada** |
| `Activa` | `bool` | `AutoSecuencia.cs:19` | `ReinicioDeEstaticos` |
| `fallas` | `int` | `AutoSecuencia.cs:20` | **nada** |
| `botonDelMenu` | `Button` | `MenuDeSecuencias.cs:14` | hook propio *(revisar si cubre este campo)* |
| `BotonDelMenu` | `Button` | `MenuDeSecuencias.cs:16` | hook propio *(revisar si cubre este campo)* |
| `panelAbierto` | `GameObject` | `MenuDeSecuencias.cs:17` | hook propio *(revisar si cubre este campo)* |
| `mision` | `string` | `MisionDeCampana.cs:13` | hook propio *(revisar si cubre este campo)* |
| `alTerminar` | `Action<bool>` | `MisionDeCampana.cs:14` | hook propio *(revisar si cubre este campo)* |
| `Tierra` | `Material` | `PiezasDeSecuencia.cs:29` | hook propio *(revisar si cubre este campo)* |
| `Pasto` | `Material` | `PiezasDeSecuencia.cs:30` | hook propio *(revisar si cubre este campo)* |
| `Tronco` | `Material` | `PiezasDeSecuencia.cs:31` | hook propio *(revisar si cubre este campo)* |
| `Hoja` | `Material` | `PiezasDeSecuencia.cs:32` | hook propio *(revisar si cubre este campo)* |
| `Hoja2` | `Material` | `PiezasDeSecuencia.cs:33` | hook propio *(revisar si cubre este campo)* |
| `Roca` | `Material` | `PiezasDeSecuencia.cs:34` | hook propio *(revisar si cubre este campo)* |
| `Agua` | `Material` | `PiezasDeSecuencia.cs:35` | hook propio *(revisar si cubre este campo)* |
| `Espuma` | `Material` | `PiezasDeSecuencia.cs:36` | hook propio *(revisar si cubre este campo)* |
| `Arena` | `Material` | `PiezasDeSecuencia.cs:37` | hook propio *(revisar si cubre este campo)* |
| `Acero` | `Material` | `PiezasDeSecuencia.cs:38` | hook propio *(revisar si cubre este campo)* |
| `Negro` | `Material` | `PiezasDeSecuencia.cs:39` | hook propio *(revisar si cubre este campo)* |
| `Oliva` | `Material` | `PiezasDeSecuencia.cs:40` | hook propio *(revisar si cubre este campo)* |
| `Rojo` | `Material` | `PiezasDeSecuencia.cs:41` | hook propio *(revisar si cubre este campo)* |
| `Naranja` | `Material` | `PiezasDeSecuencia.cs:42` | hook propio *(revisar si cubre este campo)* |
| `Azul` | `Material` | `PiezasDeSecuencia.cs:43` | hook propio *(revisar si cubre este campo)* |
| `Piel` | `Material` | `PiezasDeSecuencia.cs:44` | hook propio *(revisar si cubre este campo)* |
| `Blanco` | `Material` | `PiezasDeSecuencia.cs:45` | hook propio *(revisar si cubre este campo)* |
| `Madera` | `Material` | `PiezasDeSecuencia.cs:46` | hook propio *(revisar si cubre este campo)* |
| `Activo` | `bool` | `RecorridoSecuencia.cs:20` | `ReinicioDeEstaticos` |
| `actual` | `RecorridoSecuencia` | `RecorridoSecuencia.cs:21` | hook propio *(revisar si cubre este campo)* |
| `Experto` | `Habilidad` | `Secuencia.cs:38` | `ReinicioDeEstaticos` |
| `Media` | `Habilidad` | `Secuencia.cs:39` | `ReinicioDeEstaticos` |
| `fuente` | `Font` | `SecuenciaHud.cs:18` | **nada** |
| `actual` | `AudioTotal` | `AudioTotal.cs:58` | hook propio *(revisar si cubre este campo)* |
| `Ahora` | `float` | `AudioTotal.cs:162` | hook propio *(revisar si cubre este campo)* |
| `Todos` | `IEnumerable<SonidoTotal>` | `CatalogoTotal.cs:103` | **nada** |
| `Rige` | `bool` | `CaidasDeCampana.cs:17` | hook propio *(revisar si cubre este campo)* |
| `Forzado` | `bool?` | `CatalogoDeTropa.cs:14` | **nada** |
| `Texto` | `string` | `CatalogoDeTropa.cs:20` | **nada** |
| `todas` | `FichaDeTropa[]` | `CatalogoDeTropa.cs:113` | **nada** |
| `Todas` | `IReadOnlyList<FichaDeTropa>` | `CatalogoDeTropa.cs:127` | **nada** |
| `Tipos` | `IReadOnlyList<FichaDeTropa>` | `CatalogoDeTropa.cs:128` | **nada** |
| `CaidaFaltan` | `bool` | `ChecksCoherencia.CaidaEnPlay.cs:66` | **nada** |
| `caidaCual` | `int` | `ChecksCoherencia.CaidaEnPlay.cs:102` | **nada** |
| `caidaReal` | `double` | `ChecksCoherencia.CaidaEnPlay.cs:103` | **nada** |
| `caidaEtapa` | `int` | `ChecksCoherencia.CaidaEnPlay.cs:105` | **nada** |
| `caidaLugarA` | `Vector3` | `ChecksCoherencia.CaidaEnPlay.cs:107` | **nada** |
| `caidaMiroB` | `bool` | `ChecksCoherencia.CaidaEnPlay.cs:108` | **nada** |
| `SemillasDeBatalla` | `int` | `ChecksCoherencia.Tipos.cs:421` | **nada** |
| `raiz` | `Transform` | `ReservaDeSoldados.cs:21` | hook propio *(revisar si cubre este campo)* |
| `dueno` | `object` | `ReservaDeSoldados.cs:22` | hook propio *(revisar si cubre este campo)* |
| `Activa` | `bool` | `ReservaDeSoldados.cs:24` | `ReinicioDeEstaticos` |
| `cadaveres` | `IList` | `ReservaDeSoldados.cs:149` | hook propio *(revisar si cubre este campo)* |
| `raiz` | `Transform` | `ReservaDeVehiculos.cs:19` | hook propio *(revisar si cubre este campo)* |
| `dueno` | `object` | `ReservaDeVehiculos.cs:20` | hook propio *(revisar si cubre este campo)* |
| `Activa` | `bool` | `ReservaDeVehiculos.cs:22` | `ReinicioDeEstaticos` |
| `Fusil` | `EspecDeArma` | `ArmaDeTropa.cs:15` | **nada** |
| `Pivote` | `float` | `Arena.cs:60` | **nada** |
| `pila` | `Stack<IEnumerator>` | `JugarTipos.cs:37` | **nada** |
| `ultimoCuadro` | `int` | `JugarTipos.cs:38` | **nada** |
| `primeraExcepcion` | `string` | `JugarTipos.cs:39` | **nada** |
| `arranques` | `int` | `JugarTipos.cs:103` | **nada** |
| `lugarActual` | `string` | `JugarTipos.cs:215` | **nada** |
| `matrices` | `Matrix4x4[]` | `EquipoDeTropa.cs:142` | hook propio *(revisar si cubre este campo)* |
| `alto` | `float` | `EquipoDeTropa.cs:143` | hook propio *(revisar si cubre este campo)* |
| `textura` | `Texture2D` | `EquipoDeTropa.cs:183` | hook propio *(revisar si cubre este campo)* |
| `Mate` | `Material` | `EquipoDeTropa.cs:212` | hook propio *(revisar si cubre este campo)* |
| `Emisivo` | `Material` | `EquipoDeTropa.cs:213` | hook propio *(revisar si cubre este campo)* |
| `reloj` | `float` | `ObrasDeTropa.cs:39` | hook propio *(revisar si cubre este campo)* |
| `Reloj` | `float` | `ObrasDeTropa.cs:40` | hook propio *(revisar si cubre este campo)* |
| `deposito` | `Transform` | `ObrasDeTropa.cs:168` | hook propio *(revisar si cubre este campo)* |
| `ignorarHumano` | `bool` | `EntradaVirtual.cs:19` | **nada** |
| `instancia` | `MarcaDeObjetivosEnMinimapa` | `MarcaDeObjetivosEnMinimapa.cs:16` | hook propio *(revisar si cubre este campo)* |
| `Instancia` | `MarcaDeObjetivosEnMinimapa` | `MarcaDeObjetivosEnMinimapa.cs:18` | hook propio *(revisar si cubre este campo)* |
| `Extras` | `System.Func<IEnumerable<Vector3>>` | `MarcaDeObjetivosEnMinimapa.cs:27` | hook propio *(revisar si cubre este campo)* |
| `carpeta` | `string` | `CapturarTutoriales.cs:20` | **nada** |
| `faltas` | `int` | `CapturarTutoriales.cs:21` | **nada** |
| `pila` | `Stack<IEnumerator>` | `CapturarTutoriales.cs:22` | **nada** |
| `hasta` | `double` | `CapturarTutoriales.cs:23` | **nada** |
| `pila` | `Stack<IEnumerator>` | `JugarTutoriales.cs:28` | **nada** |
| `ultimoCuadro` | `int` | `JugarTutoriales.cs:29` | **nada** |
| `Activas` | `IReadOnlyList<TutorialBeacon>` | `TutorialBeacon.cs:16` | `ReinicioDeEstaticos` |
| `fuente` | `Font` | `TutorialBeacon.cs:35` | **nada** |
| `Lineas` | `IReadOnlyList<string>` | `TutorialLog.cs:17` | **nada** |
| `t0` | `float` | `TutorialLog.cs:18` | **nada** |
| `RutaArchivo` | `string` | `TutorialLog.cs:19` | **nada** |
| `ModoSimple` | `bool` | `TutorialManager.cs:1851` | `ReinicioDeEstaticos` |
| `ClaveProgreso` | `string` | `TutorialManager.cs:1865` | `ReinicioDeEstaticos` |
| `SegundosDeAyudaActual` | `float` | `TutorialManager.cs:1868` | `ReinicioDeEstaticos` |
| `PasoGuardado` | `int` | `TutorialManager.cs:1869` | `ReinicioDeEstaticos` |
| `anilloConPunto` | `Sprite` | `AimUI.cs:86` | **nada** |
| `anilloCache` | `Sprite` | `AimUI.cs:137` | **nada** |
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
| `instancia` | `AvisoUnico` | `AvisoUnico.cs:26` | hook propio *(revisar si cubre este campo)* |
| `ordenFijo` | `int` | `AvisoUnico.cs:31` | hook propio *(revisar si cubre este campo)* |
| `TextoActual` | `string` | `AvisoUnico.cs:39` | hook propio *(revisar si cubre este campo)* |
| `Visible` | `bool` | `AvisoUnico.cs:40` | hook propio *(revisar si cubre este campo)* |
| `Historial` | `IReadOnlyList<string>` | `AvisoUnico.cs:41` | hook propio *(revisar si cubre este campo)* |
| `HayTemporal` | `bool` | `AvisoUnico.cs:42` | hook propio *(revisar si cubre este campo)* |
| `Dibujar` | `bool` | `AvisoUnico.cs:70` | hook propio *(revisar si cubre este campo)* |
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
| `triangulo` | `Sprite` | `CartelVolverView.cs:145` | hook propio *(revisar si cubre este campo)* |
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
| `todos` | `Modo[]` | `CatalogoDeModos.cs:19` | `ReinicioDeEstaticos` |
| `Todos` | `Modo[]` | `CatalogoDeModos.cs:21` | `ReinicioDeEstaticos` |
| `rutina` | `IEnumerator` | `RecorridoDeModos.cs:29` | **nada** |
| `salida` | `string` | `RecorridoDeModos.cs:31` | **nada** |
| `solo` | `string[]` | `RecorridoDeModos.cs:33` | **nada** |
| `limite` | `float` | `RecorridoDeModos.cs:34` | **nada** |
| `fallas` | `int` | `RecorridoDeModos.cs:35` | **nada** |
| `camaraUi` | `Camera` | `RecorridoDeModos.cs:38` | **nada** |
| `fondoMundo` | `RawImage` | `RecorridoDeModos.cs:40` | **nada** |
| `Escena` | `string` | `RecorridoDeModos.cs:127` | **nada** |
| `Elegido` | `GameObject` | `RecorridoDeModos.cs:208` | **nada** |
| `pasoDeTecla` | `int` | `RecorridoDeModos.cs:239` | **nada** |
| `teclaPedida` | `Key` | `RecorridoDeModos.cs:240` | **nada** |
| `teclado` | `Keyboard` | `RecorridoDeModos.cs:241` | **nada** |
| `Apagado` | `bool` | `EstiloDeModo.cs:9` | hook propio *(revisar si cubre este campo)* |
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
| `candado` | `Sprite` | `UiKit.cs:48` | **nada** |
| `Reloj` | `System.Func<float>` | `Atropello.cs:33` | hook propio *(revisar si cubre este campo)* |
| `Todas` | `IReadOnlyList<TorretaFija>` | `TorretaFija.cs:31` | hook propio *(revisar si cubre este campo)* |
| `cachedLoopClip` | `AudioClip` | `VehicleAudioFeedback.cs:15` | **nada** |
| `escena` | `Escenario` | `MedirVfxPares.cs:26` | `ReinicioDeEstaticos` |
| `bot` | `Action` | `MedirVfxPares.cs:28` | **nada** |
| `cargados` | `int` | `MedirVfxPares.cs:125` | **nada** |
| `Apagado` | `bool` | `Vfx.cs:23` | hook propio *(revisar si cubre este campo)* |
| `N` | `VfxNucleo` | `Vfx.cs:24` | `ReinicioDeEstaticos` |
| `QuitarSustituto` | `System.Action<int>` | `Vfx.cs:32` | hook propio *(revisar si cubre este campo)* |
| `cupo` | `float` | `VfxAuto.cs:18` | hook propio *(revisar si cubre este campo)* |
| `escenaVista` | `Scene` | `VfxAuto.cs:20` | hook propio *(revisar si cubre este campo)* |
| `Enganchado` | `bool` | `VfxAuto.cs:22` | hook propio *(revisar si cubre este campo)* |
| `EnPrueba` | `bool` | `VfxAuto.cs:23` | hook propio *(revisar si cubre este campo)* |
| `suave` | `Sprite` | `VfxHistoria.cs:22` | **nada** |
| `EnPrueba` | `bool` | `VfxModos.cs:12` | hook propio *(revisar si cubre este campo)* |
| `actual` | `VfxNucleo` | `VfxNucleo.cs:22` | hook propio *(revisar si cubre este campo)* |
| `Actual` | `VfxNucleo` | `VfxNucleo.cs:24` | hook propio *(revisar si cubre este campo)* |
| `Existe` | `bool` | `VfxNucleo.cs:25` | hook propio *(revisar si cubre este campo)* |
| `TopeDeParticulas` | `int` | `VfxNucleo.cs:49` | hook propio *(revisar si cubre este campo)* |
| `MatFigura` | `Material` | `VfxNucleo.cs:180` | hook propio *(revisar si cubre este campo)* |
| `MatRayo` | `Material` | `VfxNucleo.cs:182` | hook propio *(revisar si cubre este campo)* |
| `Disco` | `Texture2D` | `VfxTexturas.cs:32` | **nada** |
| `Nube` | `Texture2D` | `VfxTexturas.cs:34` | **nada** |
| `Esquirla` | `Texture2D` | `VfxTexturas.cs:35` | **nada** |
| `Estrella` | `Texture2D` | `VfxTexturas.cs:36` | **nada** |
| `Cruz` | `Texture2D` | `VfxTexturas.cs:37` | **nada** |
| `Copo` | `Texture2D` | `VfxTexturas.cs:38` | **nada** |
| `Hoja` | `Texture2D` | `VfxTexturas.cs:43` | **nada** |
| `Burbuja` | `Texture2D` | `VfxTexturas.cs:44` | **nada** |
| `actual` | `VfxUi` | `VfxUi.cs:11` | hook propio *(revisar si cubre este campo)* |
| `Actual` | `VfxUi` | `VfxUi.cs:13` | hook propio *(revisar si cubre este campo)* |
| `catalogo` | `CatalogoAnimales` | `FabricaAnimales.cs:11` | hook propio *(revisar si cubre este campo)* |
| `proximoId` | `int` | `FabricaAnimales.cs:12` | hook propio *(revisar si cubre este campo)* |
| `activo` | `bool?` | `FaunaDeNivel.cs:29` | hook propio *(revisar si cubre este campo)* |
| `cache` | `List<Medida>` | `EvaluadorAnimales.cs:306` | **nada** |
| `catalogo` | `CatalogoCiviles` | `CargaCiviles.cs:9` | hook propio *(revisar si cubre este campo)* |
| `siguienteActor` | `int` | `CivilVida.cs:41` | hook propio *(revisar si cubre este campo)* |
| `Reserva` | `int` | `GenteDeNivel.cs:33` | `ReinicioDeEstaticos` |
| `tex` | `Texture2D` | `Paleta.cs:10` | hook propio *(revisar si cubre este campo)* |
| `Oscuro` | `Material` | `Ataques_Invocacion.cs:29` | **nada** |
| `Hueso` | `Material` | `Ataques_Invocacion.cs:30` | **nada** |
| `Cruda` | `Material` | `Ataques_Invocacion.cs:31` | **nada** |
| `Cascara` | `Material` | `Ataques_Invocacion.cs:32` | **nada** |
| `Carne` | `Material` | `Ataques_Invocacion.cs:33` | **nada** |
| `ultimoId` | `int` | `CampoDeEfectos.cs:74` | `ReinicioDeEstaticos` |
| `Piso` | `float` | `CampoDeEfectos.cs:77` | `ReinicioDeEstaticos` |
| `AlLevantarseInfectado` | `System.Action<Vector3>` | `EstadosDeVictima.cs:35` | hook propio *(revisar si cubre este campo)* |
| `actual` | `FabricaZombi` | `FabricaZombi.cs:9` | hook propio *(revisar si cubre este campo)* |
| `catalogo` | `CatalogoZombi` | `FabricaZombi.cs:10` | hook propio *(revisar si cubre este campo)* |
| `Actual` | `FabricaZombi` | `FabricaZombi.cs:11` | hook propio *(revisar si cubre este campo)* |
| `indice` | `int` | `FabricaZombi.cs:12` | hook propio *(revisar si cubre este campo)* |
| `creados` | `int` | `ObjetoPlaga.cs:13` | **nada** |
| `vidaPorArmar` | `int` | `ObjetoPlaga.cs:14` | **nada** |
| `Activos` | `IReadOnlyList<ObjetoPlaga>` | `ObjetoPlaga.cs:16` | **nada** |
| `activa` | `bool?` | `PlagaEnJuego.cs:17` | hook propio *(revisar si cubre este campo)* |
| `partida` | `object` | `PlagaEnJuego.cs:23` | hook propio *(revisar si cubre este campo)* |
| `proximo` | `float` | `PlagaEnJuego.cs:25` | hook propio *(revisar si cubre este campo)* |
| `ola` | `int` | `PlagaEnJuego.cs:26` | hook propio *(revisar si cubre este campo)* |
| `azar` | `System.Random` | `PlagaEnJuego.cs:27` | hook propio *(revisar si cubre este campo)* |
| `creados` | `int` | `PlagaEnJuego.cs:28` | hook propio *(revisar si cubre este campo)* |
| `reloj` | `float` | `PlagaEnJuego.cs:37` | hook propio *(revisar si cubre este campo)* |
| `derrotas` | `int` | `PlagaEnJuego.cs:38` | hook propio *(revisar si cubre este campo)* |
| `porArmar` | `FichaZombi` | `ZombiVida.cs:12` | **nada** |
| `Sesion_` | `bool` | `ZombiVida.cs:240` | **nada** |
| `VzFichas` | `IReadOnlyList<FichaZombi>` | `ChecksCoherencia.VidaZombis.cs:20` | **nada** |
| `a` | `Atrezzo` | `VestuarioZombi.cs:20` | `ReinicioDeEstaticos` |
| `azar` | `System.Random` | `VestuarioZombi.cs:22` | hook propio *(revisar si cubre este campo)* |
| `RutaDePrueba` | `string` | `GuardadoZombi.cs:21` | `ReinicioDeEstaticos` |
| `Continuando` | `bool` | `GuardadoZombi.cs:23` | `ReinicioDeEstaticos` |
| `Ruta` | `string` | `GuardadoZombi.cs:25` | `ReinicioDeEstaticos` |
| `arena` | `Transform` | `BuilderZombiNivel1.cs:19` | **nada** |
| `azar` | `System.Random` | `BuilderZombiNivel1.cs:22` | **nada** |
| `Asfalto` | `Material` | `BuilderZombiNivel1.cs:99` | **nada** |
| `Tierra` | `Material` | `BuilderZombiNivel1.cs:100` | **nada** |
| `Vereda` | `Material` | `BuilderZombiNivel1.cs:101` | **nada** |
| `Madera` | `Material` | `BuilderZombiNivel1.cs:102` | **nada** |
| `Metal` | `Material` | `BuilderZombiNivel1.cs:103` | **nada** |
| `Oscuro` | `Material` | `BuilderZombiNivel1.cs:104` | **nada** |
| `Blanco` | `Material` | `BuilderZombiNivel1.cs:105` | **nada** |
| `Rojo` | `Material` | `BuilderZombiNivel1.cs:106` | **nada** |
| `Amarillo` | `Material` | `BuilderZombiNivel1.cs:107` | **nada** |
| `Sal` | `Material` | `BuilderZombiNivel1.cs:108` | **nada** |
| `VentanaEncendida` | `Material` | `BuilderZombiNivel1.cs:109` | **nada** |
| `Corteza` | `Material` | `DecoradoZombi.cs:16` | **nada** |
| `Seco` | `Material` | `DecoradoZombi.cs:18` | **nada** |
| `Lona` | `Material` | `DecoradoZombi.cs:19` | **nada** |
| `Arpillera` | `Material` | `DecoradoZombi.cs:20` | **nada** |
| `Teja` | `Material` | `DecoradoZombi.cs:21` | **nada** |
| `capitulos` | `List<int>` | `PartidaDeSalNegra.cs:35` | **nada** |
| `fase` | `string` | `PartidaDeSalNegra.cs:40` | **nada** |
| `Teclado` | `bool` | `PartidaDeSalNegra.cs:118` | **nada** |
| `paso` | `int` | `PartidaDeSalNegra.cs:119` | **nada** |
| `pasoDesde` | `float` | `PartidaDeSalNegra.cs:120` | **nada** |
| `estado` | `UnityEngine.InputSystem.LowLevel.KeyboardState` | `PartidaDeSalNegra.cs:172` | **nada** |
| `rastro` | `StreamWriter` | `PartidaDeSalNegra.cs:174` | **nada** |
| `enganchado` | `bool` | `PartidaDeSalNegra.cs:184` | **nada** |
| `ComoSoldados` | `bool` | `Infectado.Soldado.cs:14` | `ReinicioDeEstaticos` |
| `Automatica` | `bool` | `SalNegraDirector.cs:40` | hook propio *(revisar si cubre este campo)* |
| `SinCine` | `bool` | `SalNegraDirector.cs:41` | hook propio *(revisar si cubre este campo)* |
| `mancha` | `Texture2D` | `HudPulido.cs:18` | **nada** |
| `fuente` | `Font` | `HudZombi.cs:22` | **nada** |
| `Clasico` | `bool` | `ModoZombi.cs:16` | **nada** |
| `ConEscuadra` | `bool` | `ModoZombi.cs:17` | **nada** |
| `arena` | `Transform` | `BuilderZombiOlas.cs:19` | **nada** |
| `azar` | `System.Random` | `BuilderZombiOlas.cs:20` | **nada** |
| `Corresponde` | `bool` | `OlasDirector.cs:40` | hook propio *(revisar si cubre este campo)* |
| `Activo` | `bool` | `ConstruirRedLocal.cs:48` | `ReinicioDeEstaticos` |
| `Volumen` | `float` | `SonidosZombi.cs:15` | **nada** |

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
