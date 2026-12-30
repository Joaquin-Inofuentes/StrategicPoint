# Mapa de simbolos

> Clases, metodos publicos y propiedades publicas de cada archivo.
> Los metodos marcados `static` se pueden llamar sin instancia.

## `Assets/_Project/Scripts/Actors/Soldier.cs`

**Tipos:** `class Soldier`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetIdCounterForTests` | static | `void` | — | 26 |
| `SetRole` |  | `void` | `RoleType r` | 55 |
| `SetBodyVisible` |  | `void` | `bool visible` | 85 |
| `SetBodyVisible` |  | `void` | `bool visible, bool conservarArma` | 93 |
| `Configure` |  | `void` | `string name, TeamId t, RoleType r, int max` | 119 |
| `Bootstrap` |  | `void` | — | 132 |

**Propiedades:** `Id`, `DisplayName`, `Team`, `Role`, `ClassName`, `ClassNameTitulo`, `Health`, `Motor`, `Weapon`, `Brain`

## `Assets/_Project/Scripts/Actors/SoldierClasses.cs`

**Tipos:** `class SoldierClasses`, `struct Def`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Para` | static | `Def` | `Soldier s` | 51 |
| `NombreDe` | static | `string` | `Soldier s` | 72 |

## `Assets/_Project/Scripts/Actors/SoldierLook.cs`

**Tipos:** `class SoldierLook`, `enum Paleta`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` |  | `void` | — | 23 |

**Propiedades:** `Aplicado`, `Clase`, `MaterialInsignia`, `PaletaDeEscudero`, `ColorDeCubosEscudero`, `ColorDePlacaEscudero`, `EmisionDePlacaEscudero`, `ColorDeChevronEscudero`, `MaterialDelEscuderoActual`

## `Assets/_Project/Scripts/Actors/SoldierMotor.cs`

**Tipos:** `class SoldierMotor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetRunning` |  | `void` | `bool correr` | 89 |
| `Jump` |  | `void` | — | 96 |
| `TryVault` |  | `bool` | — | 119 |
| `IniciarTrepaVertical` |  | `bool` | `Vector3 hasta, float segundos` | 144 |
| `ResetMotionState` |  | `void` | — | 207 |
| `DanioDeCaida` | static | `int` | `float metros` | 236 |
| `TickVertical` |  | `void` | `float dt` | 265 |
| `SetCrouching` |  | `void` | `bool agachado` | 364 |
| `Move` |  | `void` | `Vector3 worldDirection, float dt` | 386 |
| `RevisarBordeParaPrueba` |  | `void` | `float dt` | 395 |
| `RotateYaw` |  | `void` | `float yawDeltaDegrees` | 397 |
| `LookTowards` |  | `void` | `Vector3 worldPoint, float dt` | 402 |
| `MoveTowards` |  | `bool` | `Vector3 worldPoint, float arriveThreshold, float dt` | 412 |

**Propiedades:** `IsJumping`, `Atado`, `MoveSpeed`, `Corriendo`, `Vaulting`, `UltimoMotivoDeTrepa`, `UltimaCaidaMetros`, `UltimoDanioDeCaida`, `IsCrouching`, `EyeHeightDrop`, `EyeHeightDropSuave`

## `Assets/_Project/Scripts/Ai/AiBrain.Cargas.cs`

**Tipos:** `class AiBrain`

**Propiedades:** `AlejandoseDeUnaCarga`, `AlejamientosDeCarga`

## `Assets/_Project/Scripts/Ai/AiBrain.Disparo.cs`

**Tipos:** `class AiBrain`

**Propiedades:** `Herido`

## `Assets/_Project/Scripts/Ai/AiBrain.Granadas.cs`

**Tipos:** `class AiBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RitmoDeGranadasDe` | static | `float` | `bool aliado` | 23 |
| `ReiniciarContadoresGranadaIA` | static | `void` | — | 35 |
| `OrdenSuprimir` |  | `void` | `Vector3 punto, float segundos = SegundosDeSupresionOrdenada` | 56 |
| `OrdenLanzarGranada` |  | `bool` | `Vector3 punto` | 79 |
| `RecibirSupresion` |  | `void` | `float segundos` | 159 |

**Propiedades:** `Suprimido`, `HuyendoDeGranada`, `GranadasLanzadasPorIA`, `HuidasDeGranada`, `SuprimiendoPorOrden`

## `Assets/_Project/Scripts/Ai/AiBrain.Herido.cs`

**Tipos:** `class AiBrain`

**Propiedades:** `EnRepliegue`, `YendoAlMedico`, `Repliegues`, `DestinoDeRepliegue`

## `Assets/_Project/Scripts/Ai/AiBrain.ImpactosContraParedes.cs`

**Tipos:** `class AiBrain`

**Propiedades:** `DescartesPorDispararAParedes`

## `Assets/_Project/Scripts/Ai/AiBrain.Navegacion.cs`

**Tipos:** `class AiBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ignorando` |  | `bool` | `Soldier s` | 121 |

**Propiedades:** `RemainingPathPoints`, `VaHaciaUnaCobertura`, `CoberturaElegida`, `ObjetivosDescartados`

## `Assets/_Project/Scripts/Ai/AiBrain.Revivir.cs`

**Tipos:** `class AiBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetearTrasRevivir` |  | `void` | `bool soltarPosesion` | 23 |
| `CancelarCuracionLocal` |  | `void` | — | 59 |

## `Assets/_Project/Scripts/Ai/AiBrain.Sentidos.cs`

**Tipos:** `class AiBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TieneLineaDeTiro` |  | `bool` | `Soldier objetivo` | 37 |

**Propiedades:** `EnVegetacion`

## `Assets/_Project/Scripts/Ai/AiBrain.Separacion.cs`

**Tipos:** `class AiBrain`

**Propiedades:** `EmpujesDeSeparacion`

## `Assets/_Project/Scripts/Ai/AiBrain.Tactica.cs`

**Tipos:** `class AiBrain`, `enum CoverSubState`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IssueCoverOrder` |  | `void` | `Vector3 punto, Collider dueno` | 64 |
| `TomarCoberturaInicial` |  | `void` | `Vector3 punto, Collider dueno` | 80 |
| `ReaccionarAGolpe` |  | `void` | `Soldier atacante` | 125 |
| `PuntajeDeObjetivo` |  | `float` | `Soldier s` | 734 |

**Propiedades:** `MountTargetVehicle`, `EnCobertura`, `YendoACobertura`, `CoberturaPorOrden`, `CoberturaPunto`, `VersionDeCobertura`, `UltimaPresion`, `CoberturasElegidas`, `CambiosDeCobertura`, `Quieto`, `Pasivo`, `SegundosSinVerParaSoltar`, `MantienePosicion`, `RegresosForzados`, `SiguiendoAlJugador`

## `Assets/_Project/Scripts/Ai/AiBrain.Vehiculos.cs`

**Tipos:** `class AiBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IssueAttackVehicleOrder` |  | `void` | `Vehicle v` | 42 |

**Propiedades:** `VehiculoAmenaza`, `VehiculoOrdenado`, `ConCoheteParaVehiculo`, `DisparosAVehiculos`

## `Assets/_Project/Scripts/Ai/AiBrain.cs`

**Tipos:** `enum CombatStance`, `class AiBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetPatrolRoute` |  | `void` | `Vector3[] points` | 204 |
| `SetPatrolWaypoints` |  | `void` | `Transform[] waypoints` | 213 |
| `ReactivarNavegacion` |  | `void` | — | 322 |
| `DescribirOrden` |  | `string` | — | 356 |
| `ConfigurarAlcances` |  | `void` | `float vision, float ataque` | 396 |
| `Bootstrap` |  | `void` | — | 489 |
| `IssueMoveOrder` |  | `void` | `Vector3 point, bool queued = false` | 642 |
| `IssueMountOrder` |  | `void` | `Vehicle vehicle` | 677 |
| `IssueFollowOrder` |  | `void` | `Soldier leader, Vector3 formationOffsetLocal = default, float forzarSe` | 705 |
| `IssueAttackOrder` |  | `void` | `Soldier enemy` | 724 |
| `CancelOrder` |  | `void` | — | 744 |
| `Tick` |  | `void` | `float dt` | 781 |

**Propiedades:** `PatrolCount`, `QueuedOrderCount`, `QueuedDestinations`, `State`, `MontadoEnVehiculo`, `IsPossessedByPlayer`, `CurrentTarget`, `TieneOrden`, `Stance`, `HomePosition`, `EffectiveVisionRange`, `BonusDeAlcance`, `EffectiveAttackRange`, `SenseIntervalTicks`, `TicksSinceLastSense`, `LastSensedTarget`, `CurrentOrderDestination`, `PendingMoveDestination`, `FollowTarget`, `LibreParaAyudar`, `SiguiendoForzado`

## `Assets/_Project/Scripts/Ai/AjustesDeEscuadra.cs`

**Tipos:** `class AjustesDeEscuadra`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 21 |
| `RegistrarActivo` |  | `void` | — | 22 |
| `Aplicar` |  | `void` | — | 59 |
| `AsegurarEnEscena` | static | `AjustesDeEscuadra` | — | 73 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/Ai/PathPreview.cs`

**Tipos:** `class PathPreview`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Attach` |  | `void` | `WaypointGraph waypointGraph` | 42 |
| `Show` |  | `bool` | `Vector3 from, Vector3 to` | 74 |
| `Hide` |  | `void` | — | 115 |

**Propiedades:** `Instance`, `IsShowing`, `PointCount`

## `Assets/_Project/Scripts/Ai/VigilanteDeAtascos.cs`

**Tipos:** `class VigilanteDeAtascos`, `enum Accion`, `struct Registro`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Evaluar` | static | `Accion` | `float segundosQuieto, float distanciaAlBlanco, bool yaLiberado, bool v` | 40 |
| `Tick` | static | `void` | — | 49 |

**Propiedades:** `Liberados`, `Retirados`

## `Assets/_Project/Scripts/Ai/WorldSimulationDriver.cs`

**Tipos:** `class WorldSimulationDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Step` | static | `void` | `float dt` | 65 |

**Propiedades:** `Instance`, `LastSoldadosSaltadosPorLod`, `LastRebuildMs`, `LastAiWeaponMs`, `LastVehicleMs`

## `Assets/_Project/Scripts/Camera/CameraFxSettings.cs`

**Tipos:** `class CameraFxSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `InvalidateCache` | static | `void` | — | 43 |

**Propiedades:** `Enabled`

## `Assets/_Project/Scripts/Camera/CameraRig.cs`

**Tipos:** `enum ControlMode`, `class CameraRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnsureInstanceForTests` | static | `void` | `CameraRig rig` | 35 |
| `OrbitarRts` |  | `void` | `float deltaYaw, float deltaInclinacion` | 85 |
| `SetCamera` |  | `void` | `Camera c` | 138 |
| `MostrarRutas` |  | `void` | `bool visibles` | 165 |
| `SetZoomed` |  | `void` | `bool value` | 181 |
| `ReiniciarZoom` |  | `void` | — | 191 |
| `RebotarZoom` |  | `void` | `float amplitud = AmplitudDelReboteDeZoom` | 202 |
| `FactorDeReboteDeZoom` |  | `float` | — | 208 |
| `SetZoomFactor` |  | `void` | `float factor` | 244 |
| `PisoRtsBajoElFoco` |  | `float` | — | 323 |
| `AddPitch` |  | `void` | `float delta` | 342 |
| `ResetPitch` |  | `void` | — | 343 |
| `KickRecoil` |  | `void` | `float degrees` | 359 |
| `KickDirectional` |  | `void` | `Vector3 worldDirection, float magnitude` | 381 |
| `AddFrameOffset` |  | `void` | `Vector3 offset` | 395 |
| `SetWalking` |  | `void` | `bool value` | 417 |
| `SetMode` |  | `void` | `ControlMode mode, Vector3? rtsFallbackCenter = null` | 469 |
| `RestoreOrSetRtsView` |  | `void` | `Vector3 fallbackCenter` | 518 |
| `ToggleMode` |  | `void` | `Vector3? rtsFallbackCenter = null` | 582 |
| `CentrarRtsEn` |  | `void` | `Vector3 foco, float radio` | 587 |
| `BeginTransition` |  | `void` | `Transform target, float duration = 0.35f` | 623 |
| `FollowFps` |  | `void` | `Soldier soldier` | 661 |
| `BeginFollowBlend` |  | `void` | `float seconds` | 701 |
| `FollowOverShoulder` |  | `void` | `Transform target, float distance = 4f, float height = 1.53f, float hei` | 806 |
| `FollowAnchor` |  | `void` | `Transform anchor` | 842 |
| `FollowThirdPerson` |  | `void` | `Transform target, float distance = 7f, float height = 3f` | 866 |
| `FollowThirdPersonAimed` |  | `void` | `Vector3 pivotPos, Vector3 aimForward, float distance = 7f, float heigh` | 908 |
| `SetRtsView` |  | `void` | `Vector3 center` | 937 |
| `GetForwardRay` |  | `Ray` | — | 948 |
| `MoverAlturaRts` |  | `float` | `float eje, float dt` | 982 |
| `Pan` |  | `void` | `Vector3 worldDelta` | 1016 |
| `RecenterOn` |  | `void` | `Vector3 point` | 1028 |
| `Zoom` |  | `void` | `float delta` | 1045 |
| `ZoomHaciaCursor` |  | `void` | `float delta, Vector2 pantalla` | 1072 |

**Propiedades:** `Instance`, `AlturaMinimaRts`, `Mode`, `RutasVisibles`, `ReboteDeZoomActivo`, `AdsBlend`, `AdsBlendSuave`, `Respiracion`, `ZoomFactor`, `EstaConZoom`, `FovDeZoom`, `FovObjetivo`, `Pitch`, `RecoilPitch`, `ShakeOffset`, `MaxShakeMagnitude`, `BobOffset`, `RtsForzado`, `RtsFoco`, `IsTransitioning`, `Cam`, `PanTargetActual`, `TieneVistaRtsGuardada`, `ZoomAtLimit`, `RtsTargetHeight`, `RtsHeight`, `RtsFocus`

## `Assets/E_VFX/Cursada/Scripts/Catalog/CursadaCatalog.cs`

**Tipos:** `class CursadaCatalog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `At` | static | `CursadaEffectInfo` | `int index` | 88 |
| `All` | static | `IEnumerable<CursadaEffectInfo>` | — | 93 |
| `TryFind` | static | `bool` | `string id, out CursadaEffectInfo info` | 98 |

**Propiedades:** `Count`, `PrimaryCount`

## `Assets/E_VFX/Cursada/Scripts/Catalog/CursadaEffectInfo.cs`

**Tipos:** `class CursadaEffectInfo`

**Propiedades:** `Id`, `Name`, `Kind`, `Primary`, `AssetPaths`, `Where`

## `Assets/_Project/Scripts/Combat/Granada.cs`

**Tipos:** `class Granada`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VelocidadHacia` | static | `Vector3` | `Vector3 origen, Vector3 objetivo, float rapidez = VelocidadDeLanzamien` | 55 |
| `Simular` | static | `int` | `Vector3 origen, Vector3 v, Transform ignorar, List<Vector3> puntos, ou` | 70 |
| `Sujetar` |  | `void` | — | 120 |
| `Soltar` |  | `void` | — | 127 |
| `Lanzar` | static | `Granada` | `Vector3 origen, Vector3 v, Soldier dueno` | 134 |
| `ResetearContadores` | static | `void` | — | 152 |

**Propiedades:** `Lanzadas`, `Explotadas`, `DuenoId`, `Sujeta`

## `Assets/_Project/Scripts/Combat/Health.cs`

**Tipos:** `class Health`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RestaurarVida` |  | `void` | `int actual` | 58 |
| `EscalarMaximo` |  | `void` | `int nuevoMax, float k` | 70 |
| `Initialize` |  | `void` | `int actorId, int max` | 79 |
| `Tick` |  | `void` | `float dt` | 102 |
| `TakeDamage` |  | `void` | `int amount, int attackerId` | 153 |
| `TakeDamage` |  | `void` | `int amount, int attackerId, bool headshot` | 168 |
| `Ejecutar` |  | `bool` | `int attackerId, bool respetarEscudo` | 248 |
| `AplicarDanoDeGuion` |  | `bool` | `int amount, int attackerId = -1` | 260 |
| `RecortarVidaA` |  | `bool` | `int tope, int attackerId, bool respetarEscudo` | 269 |
| `Heal` |  | `void` | `int amount` | 279 |

**Propiedades:** `MaxHealth`, `Current`, `IsAlive`, `ActorId`, `IsRegenerating`, `LastAttackerId`, `MaxEscalado`, `KEscalado`, `VidaBase`, `Invulnerable`, `FactorDeDano`, `CapasDeCabeza`, `MurioPorLaCabeza`

## `Assets/_Project/Scripts/Combat/HitboxCabeza.cs`

**Tipos:** `class HitboxCabeza`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `De` | static | `HitboxCabeza` | `Soldier s` | 68 |
| `Toca` |  | `bool` | `Vector3 punto, float radio` | 125 |
| `Cruza` |  | `bool` | `Vector3 desde, Vector3 hasta, float margen, out Vector3 punto` | 137 |

**Propiedades:** `Caja`, `Centro`

## `Assets/_Project/Scripts/Combat/NoFrenaBalas.cs`

**Tipos:** `class NoFrenaBalas`, `class SuperficieVisible`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tiene` | static | `bool` | `Collider c` | 13 |
| `Exento` | static | `bool` | `Collider c` | 36 |
| `SinSuperficie` | static | `bool` | `Collider c` | 43 |
| `De` | static | `Renderer[]` | `Collider c` | 61 |
| `Distancia` | static | `float` | `Renderer r, Vector3 p` | 92 |
| `DistanciaALaSuperficie` | static | `float` | `Collider c, Vector3 p` | 102 |
| `Impacto` | static | `bool` | `Collider c, Vector3 o, Vector3 d, float dist, Vector3 puntoFisico, Vec` | 140 |

## `Assets/_Project/Scripts/Combat/Projectile.cs`

**Tipos:** `class Projectile`, `struct EfectoPendiente`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ProjectilePool owningPool, Vector3 position, Vector3 direction, int sh` | 123 |
| `OnSpawn` |  | `void` | — | 271 |
| `OnDespawn` |  | `void` | — | 279 |
| `Tick` |  | `void` | `float dt` | 300 |
| `DestruirObstaculosEnRadio` | static | `void` | `Vector3 point, float radius, int ownerId = -1` | 920 |
| `ExplodeAt` | static | `void` | `Vector3 point, float radius, int damage, int ownerId, TeamId? spareTea` | 948 |
| `BombearEfectosDeExplosion` | static | `void` | — | 1071 |

**Propiedades:** `Gravity`, `Velocity`, `PoolGeneration`, `EsDeVehiculoEnemigo`, `SerieDeImpactosDelMundo`, `UltimoColliderDelMundo`, `UltimoPuntoDelMundo`, `UltimoDecal`, `InvisiblesAtravesados`, `UltimoSoldadoImpactado`, `SerieDeImpactosEnSoldado`, `DanoDeExplosionEnCurso`, `DestruidosPorGranada`, `ExplosionesConEfectoInmediato`, `ExplosionesDiferidas`, `ExplosionesSinEfectoPorCola`, `EfectosEnCola`, `HeadshotsDelJugador`, `UltimoImpactoEnSoldado`, `UltimoImpactoFueCabeza`

## `Assets/_Project/Scripts/Combat/ProjectilePool.cs`

**Tipos:** `class ProjectilePool`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 15 |
| `Registrar` |  | `void` | — | 16 |
| `Bootstrap` |  | `void` | — | 31 |
| `Configure` |  | `void` | `Projectile projectilePrefab, int prewarmCount` | 42 |
| `RecommendedPrewarm` | static | `int` | `int unitCount, float fireRatePerSecond, float projectileLifetime` | 84 |
| `Spawn` |  | `Projectile` | `Vector3 position, Vector3 direction, int shooterId, TeamId shooterTeam` | 101 |
| `Release` |  | `void` | `Projectile p` | 116 |

**Propiedades:** `Activo`, `ExhaustedCount`, `FreeCount`

## `Assets/_Project/Scripts/Combat/TeamCombatState.cs`

**Tipos:** `class TeamCombatState`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Init` | static | `void` | — | 11 |
| `Tick` | static | `void` | `float dt` | 18 |

**Propiedades:** `SegundosSinAccion`

## `Assets/_Project/Scripts/Combat/WeaponCatalog.cs`

**Tipos:** `class WeaponCatalog`, `struct Spec`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` | static | `Spec` | `WeaponKind kind` | 35 |

## `Assets/_Project/Scripts/Combat/WeaponHolder.cs`

**Tipos:** `struct WeaponChangedEvent`, `class WeaponHolder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetEnfoque` |  | `void` | `float progreso01` | 110 |
| `SetApuntado` |  | `void` | `float a01` | 128 |
| `RestaurarMunicion` |  | `void` | `int cargador` | 162 |
| `CapturarEstadoDeArmas` |  | `string` | — | 166 |
| `RestaurarEstadoDeArmas` |  | `void` | `string s` | 181 |
| `RestaurarGranadas` |  | `void` | `int n` | 204 |
| `FijarReservaParaPrueba` |  | `void` | `WeaponKind k, int balas` | 207 |
| `ReservaDe` |  | `int` | `WeaponKind k` | 208 |
| `ReponerMunicion` |  | `void` | — | 240 |
| `AgregarMunicion` |  | `void` | `int cargadores = 1` | 258 |
| `MunicionCompleta` |  | `bool` | — | 275 |
| `Bootstrap` |  | `void` | — | 288 |
| `SetPool` |  | `void` | `ProjectilePool projectilePool` | 318 |
| `SetTuning` |  | `void` | `int weaponDamage, float cooldown` | 320 |
| `EquipWeapon` |  | `void` | `WeaponKind kind, int weaponDamage, float cooldown, Color color` | 328 |
| `EquipFromLoadout` |  | `void` | `int index` | 508 |
| `ConfigurarCargador` |  | `void` | `int tamano, float segundosDeRecarga` | 519 |
| `CambiarArmaPrincipal` |  | `bool` | `int direccion` | 533 |
| `CycleNext` |  | `void` | — | 552 |
| `CyclePrevious` |  | `void` | — | 553 |
| `CambiarASiguienteConMunicion` |  | `bool` | — | 574 |
| `TryMelee` |  | `bool` | — | 604 |
| `HayObjetivoDeCuchilloCerca` |  | `bool` | — | 715 |
| `Tick` |  | `void` | `float dt` | 757 |
| `TryFire` |  | `bool` | `Vector3 origin, Vector3 direction` | 798 |
| `TryFire` |  | `bool` | `Vector3 origin, Vector3 direction, float dispersionMinima` | 800 |
| `TryFire` |  | `bool` | `Vector3 origin, Vector3 direction, float dispersionMinima, Vector3? bo` | 803 |
| `DispararEspecPrueba` |  | `bool` | `WeaponCatalog.Spec espec, Vector3 boca, Vector3 dir` | 863 |
| `DireccionBalistica` | static | `Vector3` | `Vector3 desde, Vector3 objetivo, float velocidad, float gravedad, Vect` | 875 |
| `ApplySpread` | static | `Vector3` | `Vector3 direction, float maxDeg` | 890 |
| `SonarDesenfunde` |  | `void` | — | 957 |
| `SonarGatilloVacio` |  | `void` | — | 964 |
| `ConsumirGranada` |  | `bool` | — | 973 |
| `ReponerGranadas` |  | `void` | `int cantidad = GranadasMaximas` | 979 |
| `Reload` |  | `bool` | — | 984 |

**Propiedades:** `Enfoque01`, `Apuntado01`, `FactorApuntandoDelArma`, `SpreadDegEfectivo`, `SpreadFraction01`, `CooldownRemaining`, `CurrentWeaponKind`, `CurrentLoadoutIndex`, `ReadinessFraction01`, `CurrentAmmo`, `MagazineSize`, `IsReloading`, `ReloadRemaining`, `UsaReservas`, `ReservaActual`, `MunicionInfinitaPorModoDios`, `SinMunicionTotal`, `MunicionTotal`, `KnifeCooldownRemaining`, `UltimoClipDeRecarga`, `UltimaRecargaFue2D`, `Granadas`

## `Assets/_Project/Scripts/Combat/WeaponModels.cs`

**Tipos:** `class WeaponModels`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` | static | `GameObject` | `WeaponKind kind` | 15 |
| `NaturalLength` | static | `float` | `WeaponKind kind` | 51 |
| `Prisma` | static | `Vector3` | `WeaponKind kind` | 72 |
| `MeasuredNaturalSize` | static | `Vector3` | `WeaponKind kind` | 106 |
| `GetMetralletaVehiculo` | static | `GameObject` | — | 131 |

## `Assets/_Project/Scripts/Combat/WeaponPickup.cs`

**Tipos:** `struct WeaponPickedUpEvent`, `class WeaponPickup`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `WeaponKind weaponKind, Color weaponColor` | 49 |
| `EquipOn` |  | `void` | `WeaponHolder holder, int soldierId` | 55 |

**Propiedades:** `Kind`, `Color`

## `Assets/E_VFX/Cursada/Scripts/Composition/CursadaInstaller.cs`

**Tipos:** `class CursadaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 34 |

**Propiedades:** `Key`, `Order`

## `Assets/E_VFX/Cursada/Scripts/Controller/CursadaPostController.cs`

**Tipos:** `class CursadaPostController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` |  | `void` | `float deltaTime` | 35 |
| `Dispose` |  | `void` | — | 49 |

**Propiedades:** `Model`

## `Assets/E_VFX/Cursada/Scripts/Controller/CursadaPostDirector.cs`

**Tipos:** `class CursadaPostDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` |  | `void` | `float deltaTime` | 48 |
| `Dispose` |  | `void` | — | 83 |

**Propiedades:** `PulseActive`

## `Assets/_Project/Scripts/Core/ActorRegistry.cs`

**Tipos:** `class ActorRegistry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Register` | static | `void` | `Soldier soldier` | 32 |
| `Unregister` | static | `void` | `Soldier soldier` | 42 |
| `Clear` | static | `void` | — | 55 |
| `Invalidate` | static | `void` | — | 69 |
| `EnsureAllRegistered` | static | `void` | — | 99 |
| `Rebarrer` | static | `void` | — | 109 |
| `CountAlive` | static | `int` | `TeamId team` | 124 |
| `CountDead` | static | `int` | `TeamId team` | 133 |
| `FindById` | static | `Soldier` | `int id` | 142 |
| `FindNearest` | static | `Soldier` | `Vector3 point, Func<Soldier, bool> predicate` | 147 |
| `FindNearestEnemyInRange` | static | `Soldier` | `Vector3 point, TeamId excludeTeam, float range` | 168 |

**Propiedades:** `All`

## `Assets/_Project/Scripts/Core/AjustesDeDano.cs`

**Tipos:** `class AjustesDeDano`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForzarParaPrueba` | static | `void` | `float valorPropio, float valorEnemigo` | 25 |
| `Liberar` | static | `void` | — | 26 |
| `Limpiar` | static | `float` | `float v` | 40 |
| `Restablecer` | static | `void` | — | 45 |
| `Multiplicador` | static | `float` | `int atacanteId, Health victima` | 51 |

**Propiedades:** `EstaForzado`, `Propio`, `Enemigo`

## `Assets/_Project/Scripts/Core/ApoyoEnElPiso.cs`

**Tipos:** `class ApoyoEnElPiso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ApoyarATodos` | static | `int` | — | 53 |
| `Apoyar` | static | `bool` | `Transform cuerpo` | 68 |

## `Assets/_Project/Scripts/Core/AuditoriaDeCamaras.cs`

**Tipos:** `class AuditoriaDeCamaras`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnPantalla` | static | `List<Camera>` | — | 14 |
| `EsSuperposicion` | static | `bool` | `Camera c` | 23 |
| `Sobrantes` | static | `List<Camera>` | — | 30 |
| `UnicaYCorrecta` | static | `bool` | — | 39 |
| `Informe` | static | `string` | — | 45 |
| `ApagarSobrantes` | static | `int` | `string motivo` | 62 |

## `Assets/_Project/Scripts/Core/AyudaDebugger.cs`

**Tipos:** `class AyudaDebugger`

**Propiedades:** `Instancia`, `CartelVisible`

## `Assets/_Project/Scripts/Core/BancoDeRafagas.cs`

**Tipos:** `class BancoDeRafagas`, `struct Fila`, `class FisicaMedida`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IniciarEnPlay` | static | `string` | `string etiqueta, int cantidad = 48, float cadenciaSeg = 0.15f, string ` | 59 |
| `ComprobarIndiceDeAdornos` | static | `string` | `int cuantos = 40` | 75 |
| `Iniciar` |  | `void` | — | 333 |
| `Terminar` |  | `void` | — | 361 |

**Propiedades:** `Estado`

## `Assets/_Project/Scripts/Core/BarreraSoloEnemigos.cs`

**Tipos:** `class BarreraSoloEnemigos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Contiene` | static | `bool` | `Collider c` | 13 |
| `Crear` | static | `BarreraSoloEnemigos` | `Transform padre, Vector3 localCentro, Vector3 tamano, string nombre = ` | 22 |

## `Assets/_Project/Scripts/Core/BuscarHijo.cs`

**Tipos:** `class BuscarHijo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ruta` | static | `Transform` | `Transform raiz, string ruta` | 10 |

## `Assets/_Project/Scripts/Core/CamaraPrincipal.cs`

**Tipos:** `class CamaraPrincipal`

**Propiedades:** `Actual`

## `Assets/_Project/Scripts/Core/CapturasDeBuild.Reportes17.cs`

**Tipos:** `class CapturasDeBuild`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IdsReportes17` | static | `string[]` | — | 47 |

## `Assets/_Project/Scripts/Core/Coberturas.Puntuada.cs`

**Tipos:** `class CoberturasPuntuadas`, `struct Eleccion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Presion` | static | `float` | `float vida01, bool recargando, int amenazas, float distanciaAlBlanco, ` | 58 |
| `AmenazasSobre` | static | `int` | `Soldier quien, float radio = 26f` | 66 |
| `Caracteristicas` | static | `int` | `int version` | 82 |
| `Usa` | static | `bool` | `int version, int caracteristica` | 108 |
| `PuedeBuscar` | static | `bool` | — | 117 |
| `TryElegir` | static | `bool` | `Vector3 desde, Soldier objetivo, Soldier quien, float radio, float ran` | 127 |

**Propiedades:** `Evaluaciones`

## `Assets/_Project/Scripts/Core/Coberturas.cs`

**Tipos:** `class Coberturas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Solidos` | static | `List<Collider>` | — | 47 |
| `AlDerrumbarse` | static | `void` | `Transform raiz` | 71 |
| `Registrar` | static | `int` | — | 88 |
| `Vigente` | static | `bool` | `Collider dueno` | 141 |
| `TryPuntoApuntado` | static | `bool` | `Vector3 puntoApuntado, Transform obstaculo, float radioPiso, out Vecto` | 151 |
| `IndicesCercanos` | static | `List<int>` | `Vector3 centro, int cantidad, float radio` | 182 |
| `FrenteDe` | static | `Vector3` | `int indice` | 205 |
| `FrenteDe` | static | `Vector3` | `Vector3 punto, Collider dueno` | 215 |
| `TryCercano` | static | `bool` | `Vector3 p, float radio, out Vector3 punto, out Collider dueno` | 225 |
| `Limpiar` | static | `void` | — | 238 |
| `TryMejorCobertura` | static | `bool` | `Vector3 desde, Soldier objetivo, Soldier quien, float radioMaximo, flo` | 252 |
| `TryMejorCobertura` | static | `bool` | `Vector3 desde, Soldier objetivo, Soldier quien, float radioMaximo, flo` | 263 |
| `TryCoberturaDeTiro` | static | `bool` | `Vector3 desde, Soldier objetivo, Soldier quien, float radio, float min` | 307 |
| `HayLineaDeTiroDesde` | static | `bool` | `Vector3 punto, Soldier objetivo, Soldier quien` | 336 |
| `PuntoDeTiro` | static | `Vector3` | `Soldier s` | 350 |
| `HayLineaDeTiroAlPecho` | static | `bool` | `Vector3 punto, Soldier objetivo, Soldier quien` | 357 |
| `MostrarMarcas` | static | `void` | `bool visibles` | 383 |

**Propiedades:** `Puntos`, `Duenos`, `Cantidad`, `Version`, `MarcasVisibles`

## `Assets/_Project/Scripts/Core/ComandosDeDepuracion.cs`

**Tipos:** `class ComandosDeDepuracion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Matar` | static | `string` | `int id = -1` | 14 |
| `Revivir` | static | `string` | — | 28 |

## `Assets/_Project/Scripts/Core/ContextoDeBug.cs`

**Tipos:** `class ContextoDeBug`, `class Vigilante`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Desplazamiento10s` | static | `float` | — | 89 |
| `BugId` | static | `string` | `int n` | 126 |
| `SiguienteOrdenEnSesion` | static | `int` | — | 127 |
| `Clasificar` | static | `string` | `string nota, float desplazamiento10s = -1f, int erroresLog = 0` | 198 |
| `Columnas` | static | `List<KeyValuePair<string, string>>` | `EstadoDeSesion e, int ordenEnSesion` | 221 |
| `FilaLocal` | static | `List<KeyValuePair<string, string>>` | `EstadoDeSesion e, string nota, string rutaJson, string rutaPng, List<K` | 249 |
| `AgregarFilaCsv` | static | `void` | `string carpeta, List<KeyValuePair<string, string>> columnas` | 285 |

**Propiedades:** `Fps5s`, `FrameMsMax5s`, `Errores`, `Build`

## `Assets/_Project/Scripts/Core/Deslizador.cs`

**Tipos:** `class Deslizador`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resolver` | static | `Vector3` | `Transform cuerpo, Collider propio, Vector3 delta, float radio, bool es` | 43 |
| `RadioDe` | static | `float` | `Collider col, Transform cuerpo, float porDefecto = 0.4f, bool usarMayo` | 167 |

## `Assets/_Project/Scripts/Core/Dificultad.cs`

**Tipos:** `enum NivelDificultad`, `class Dificultad`, `struct Perfil`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Datos` | static | `Perfil` | `NivelDificultad n` | 64 |
| `Resumen` | static | `string` | `NivelDificultad n` | 94 |
| `AplicarVida` | static | `int` | — | 104 |
| `EscalarVida` | static | `bool` | `Health h, float k` | 114 |
| `FactorDeVidaDe` | static | `float` | `Soldier s` | 124 |
| `FactorDeVidaDe` | static | `float` | `SP.Vehicles.Vehicle v` | 132 |
| `AjustarVida` | static | `bool` | `Soldier s` | 134 |
| `Cantidad` | static | `int` | `int baseN, int minimo = 1` | 142 |
| `AjustarTodo` | static | `int` | — | 149 |
| `MultiplicadorDeDano` | static | `float` | `int atacanteId, Health victima` | 164 |
| `FactorPorVidaDelJugador` | static | `float` | `float fraccion` | 205 |

**Propiedades:** `Activa`, `FuegoAmigoExplosivo`, `Actual`, `PerfilActual`, `FactorDeCantidad`

## `Assets/_Project/Scripts/Core/DificultadAdaptativa.cs`

**Tipos:** `class DificultadAdaptativa`, `class DificultadAdaptativaTicker`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resetear` | static | `void` | — | 45 |
| `MultiplicadorEnemigo` | static | `float` | `int atacanteId` | 67 |
| `RasgoDelEnemigo` | static | `float` | `int id` | 76 |
| `Tick` | static | `void` | `float ahora` | 86 |
| `Evaluar` | static | `void` | `float ahora` | 95 |

**Propiedades:** `Factor`, `Objetivo`, `VidaPromedioDeLaEscuadra`, `CaidosRecientes`, `Evaluaciones`

## `Assets/_Project/Scripts/Core/DificultadVigilante.cs`

**Tipos:** `class DificultadVigilante`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `DificultadVigilante` | — | 16 |

**Propiedades:** `Pasadas`, `Ajustados`

## `Assets/_Project/Scripts/Core/EventBus.cs`

**Tipos:** `class EventBus`, `class ActionDisposable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ClearAll` |  | `void` | — | 110 |
| `Dispose` |  | `void` | — | 120 |

## `Assets/_Project/Scripts/Core/FlowField.cs`

**Tipos:** `class FlowField`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Attach` |  | `void` | `WaypointGraph waypointGraph` | 64 |
| `Compute` |  | `bool` | `Vector3 destination` | 74 |
| `DirectionAt` |  | `Vector3` | `Vector3 worldPos` | 138 |
| `CostAt` |  | `float` | `Vector3 worldPos` | 151 |
| `IsReachable` |  | `bool` | `Vector3 worldPos` | 159 |

**Propiedades:** `IsComputed`, `ReachableCount`, `Destination`

## `Assets/_Project/Scripts/Core/GameLog.cs`

**Tipos:** `class GameLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Line` | static | `void` | `string message` | 23 |
| `Clear` | static | `void` | — | 33 |

## `Assets/_Project/Scripts/Core/GrabadorDePartida.cs`

**Tipos:** `class GrabadorDePartida`, `class Item`, `class CapturaDeAudio`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `string nombre = "partida", int fps = 30, int ancho = 0, int alto = 0, ` | 92 |
| `Detener` | static | `string` | — | 97 |
| `Marcar` | static | `void` | `string texto` | 99 |

**Propiedades:** `Instancia`, `Grabando`, `UltimaCarpeta`, `UltimoMensaje`

## `Assets/_Project/Scripts/Core/IluminacionTactica.cs`

**Tipos:** `class IluminacionTactica`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Registrar` | static | `void` | `Light l` | 31 |
| `Quitar` | static | `void` | `Light l` | 36 |
| `EstaIluminado` | static | `bool` | `Vector3 p` | 41 |
| `VisionContra` | static | `float` | `Vector3 p, float vision` | 67 |

**Propiedades:** `CantidadDeLuces`

## `Assets/_Project/Scripts/Core/InteligenciaDeEnemigos.cs`

**Tipos:** `class InteligenciaDeEnemigos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Revelar` | static | `void` | `int enemigoId` | 50 |
| `EstaRevelado` | static | `bool` | `int enemigoId` | 51 |

## `Assets/_Project/Scripts/Core/Loc.cs`

**Tipos:** `enum Idioma`, `class Loc`, `class LocTraductor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Poner` | static | `void` | `Idioma i` | 99 |
| `Alternar` | static | `void` | — | 107 |
| `T` | static | `string` | `string textoEs` | 139 |
| `TieneEntrada` | static | `bool` | `string textoEs` | 140 |
| `Ingles` | static | `string` | `string textoEs` | 141 |
| `Recorrer` | static | `void` | — | 171 |

**Propiedades:** `Actual`, `NombreDelIdioma`, `UltimasTraducciones`

## `Assets/_Project/Scripts/Core/MetricasDeBuild.cs`

**Tipos:** `class MetricasDeBuild`, `class Corredor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` |  | `IEnumerator` | — | 41 |

## `Assets/_Project/Scripts/Core/ModoDios.cs`

**Tipos:** `class ModoDios`, `class VigilanteDeVelocidadDios`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Poner` | static | `void` | `bool activo` | 21 |
| `Alternar` | static | `bool` | — | 29 |
| `MultiplicadorDeDano` | static | `float` | `int atacanteId` | 43 |
| `AjustarVelocidad` | static | `void` | — | 52 |
| `Protege` | static | `bool` | `Health h` | 63 |
| `TopeDeDano` | static | `int` | `Health h, int amount` | 79 |

**Propiedades:** `Activo`, `EnRts`

## `Assets/_Project/Scripts/Core/NavMeshViva.cs`

**Tipos:** `class NavMeshViva`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Solicitar` | static | `void` | — | 67 |
| `Tick` | static | `void` | `float dt` | 75 |

**Propiedades:** `Version`, `Pedidos`, `UltimaDuracion`, `Rehaciendo`

## `Assets/_Project/Scripts/Core/NavService.cs`

**Tipos:** `class NavService`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryArea` | static | `bool` | `out Bounds limites` | 73 |
| `Invalidate` | static | `void` | — | 90 |
| `Reset` | static | `void` | — | 117 |
| `EnsureBuilt` | static | `void` | — | 132 |
| `HayLineaDeTiro` | static | `bool` | `Vector3 desde, Vector3 hasta, Transform ignorarA, Transform ignorarB` | 168 |
| `BlocksMovement` | static | `bool` | `Collider c` | 188 |
| `TryFindDetour` | static | `bool` | `Vector3 from, Vector3 to, List<Vector3> result` | 206 |

**Propiedades:** `Graph`, `IsReady`, `Version`

## `Assets/_Project/Scripts/Core/ObjectPool.cs`

**Tipos:** `interface IPoolable`, `class ObjectPool`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` |  | `T` | — | 34 |
| `Release` |  | `void` | `T instance` | 60 |
| `Clear` |  | `void` | — | 80 |

**Propiedades:** `PrestadasCount`, `FreeCount`

## `Assets/_Project/Scripts/Core/PartidaGuardada.cs`

**Tipos:** `class PartidaGuardadaDatos`, `class PartidaGuardada`, `struct Info`, `class IndicadorDeGuardado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RutaDe` | static | `string` | `string escena` | 70 |
| `UltimaInfo` | static | `Info` | `string escena = EscenaDeLaOperacion` | 81 |
| `HayPartida` | static | `bool` | `string escena = EscenaDeLaOperacion` | 110 |
| `Cargar` | static | `PartidaGuardadaDatos` | `string escena = EscenaDeLaOperacion` | 112 |
| `Borrar` | static | `void` | `string escena = EscenaDeLaOperacion` | 114 |
| `MotivoDeBloqueo` | static | `string` | — | 129 |
| `Guardar` | static | `bool` | `string motivo` | 146 |
| `GuardarManual` | static | `string` | — | 191 |
| `AutoGuardar` | static | `bool` | `string motivo` | 200 |
| `Continuar` | static | `bool` | `string escena = EscenaDeLaOperacion` | 210 |
| `ContinuarSinPantallaDeCarga` | static | `bool` | `string escena = EscenaDeLaOperacion` | 222 |
| `ProgramarRestauracion` | static | `void` | — | 236 |
| `Mostrar` | static | `void` | `string t, float segundos, bool ok` | 285 |

**Propiedades:** `Restaurando`, `PendienteDeRestaurar`, `UltimoAviso`, `UltimoMotivoGuardado`, `GuardadosHechos`, `GuardadosPorMotivoAuto`, `CarpetaDePartidas`, `Texto`, `HayPendiente`, `TextoActual`, `Visible`

## `Assets/_Project/Scripts/Core/PerfSec.cs`

**Tipos:** `class PerfSec`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Id` | static | `int` | `string nombre` | 19 |
| `Nombre` | static | `string` | `int i` | 31 |
| `T` | static | `long` | — | 33 |
| `F` | static | `void` | `int id, long t0` | 34 |
| `SacarFrame` | static | `void` | `float[] ms, int[] n` | 37 |
| `Limpiar` | static | `void` | — | 47 |

**Propiedades:** `Cantidad`

## `Assets/_Project/Scripts/Core/PisoReal.cs`

**Tipos:** `class PisoReal`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Altura` | static | `bool` | `Vector3 p, out float y, out Vector3 normal, float desde = 3f, float la` | 15 |
| `Altura` | static | `float` | `Vector3 p` | 51 |

## `Assets/_Project/Scripts/Core/ProgresoDeNiveles.cs`

**Tipos:** `class ProgresoDeNiveles`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ClaveCompleto` | static | `string` | `int nivel` | 15 |
| `ClaveMejorTiempo` | static | `string` | `int nivel` | 16 |
| `Completar` | static | `void` | `int nivel, float segundos` | 18 |
| `EstaCompleto` | static | `bool` | `int nivel` | 30 |
| `MejorTiempo` | static | `float` | `int nivel` | 33 |
| `Borrar` | static | `void` | `int nivel` | 35 |
| `Formato` | static | `string` | `float segundos` | 43 |

## `Assets/_Project/Scripts/Core/RaicesDeEscena.cs`

**Tipos:** `class RaicesDeEscena`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Buscar` | static | `GameObject` | `string nombre` | 13 |

## `Assets/_Project/Scripts/Core/RecursosCache.cs`

**Tipos:** `class RecursosCache`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Precargar` | static | `void` | — | 26 |
| `Vaciar` | static | `void` | — | 38 |

**Propiedades:** `Cargas`, `Aciertos`

## `Assets/_Project/Scripts/Core/ReinicioDeEstaticos.cs`

**Tipos:** `class ReinicioDeEstaticos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Restablecer` | static | `void` | — | 13 |

## `Assets/_Project/Scripts/Core/ReporteDeBug.cs`

**Tipos:** `class ReporteDeBug`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `ReporteDeBug` | — | 35 |
| `Abrir` | static | `void` | — | 51 |
| `InicioDePalabraAnterior` | static | `int` | `string s, int fin` | 128 |
| `Confirmar` | static | `int` | `string nota` | 138 |
| `Cancelar` | static | `void` | — | 147 |

**Propiedades:** `Instancia`, `Abierto`, `NumeroPendiente`, `CapturaPendiente`

## `Assets/_Project/Scripts/Core/SceneLoader.cs`

**Tipos:** `class SceneLoader`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Cargar` | static | `void` | `string escenaDestino` | 17 |

**Propiedades:** `Destino`

## `Assets/_Project/Scripts/Core/SesionLog.cs`

**Tipos:** `interface IEstadoGuardable`, `class SnapSoldado`, `class SnapVehiculo`, `class SnapClave`, `class SnapJugador`, `class EstadoDeSesion`, `class SesionLog`, `class CulturaInvariante`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 143 |
| `Evento` | static | `void` | `string texto` | 146 |
| `Orden` | static | `void` | `string que, IEnumerable<Soldier> destinatarios, string detalle = null` | 152 |
| `Orden` | static | `void` | `string que, Soldier destinatario, string detalle = null` | 165 |
| `RegistrarGuardable` | static | `void` | `IEstadoGuardable g` | 450 |
| `QuitarGuardable` | static | `void` | `IEstadoGuardable g` | 451 |
| `Capturar` |  | `EstadoDeSesion` | `string nota = ""` | 470 |
| `MarcarBug` | static | `int` | `string nota = ""` | 684 |
| `MarcarBugConCaptura` | static | `int` | `string nota, Texture2D captura, EstadoDeSesion estado` | 691 |
| `ArchivoDeBug` | static | `string` | `int n` | 825 |
| `RestaurarBug` | static | `string` | `int n` | 833 |
| `RestaurarArchivo` | static | `string` | `string ruta` | 840 |
| `Restaurar` | static | `string` | `EstadoDeSesion e` | 864 |

**Propiedades:** `Instancia`, `DialogoAbierto`, `ProximoNumeroDeBug`, `UltimoBug`, `UltimoArchivoBug`, `Carpeta`, `TextoIndicadorDeBug`

## `Assets/_Project/Scripts/Core/SpatialGrid.cs`

**Tipos:** `class SpatialGrid`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Rebuild` | static | `void` | — | 70 |
| `QueryInRange` | static | `void` | `Vector3 point, float range, List<Soldier> resultado, Func<Soldier, boo` | 138 |
| `FindNearestInRange` | static | `Soldier` | `Vector3 point, float range, Func<Soldier, bool> predicate` | 158 |

**Propiedades:** `CellCount`

## `Assets/_Project/Scripts/Core/SubidaDeBug.cs`

**Tipos:** `class ReporteSubida`, `class SubidaDeBug`, `class Respuesta`, `class Pendiente`, `class Columnas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SubirDeDisco` | static | `System.Threading.Tasks.Task` | `ReporteSubida r` | 73 |
| `Subir` | static | `void` | `ReporteSubida r` | 80 |
| `Armar` | static | `ReporteSubida` | `EstadoDeSesion e, string nota, string rutaJson, string rutaPng, string` | 90 |
| `Comprimir` | static | `byte[]` | `Texture2D tex` | 181 |
| `ComprimirArchivo` | static | `byte[]` | `string rutaPng` | 211 |
| `ReintentarPendientes` | static | `void` | — | 226 |
| `S` |  | `void` | `string k, string v` | 253 |
| `I` |  | `void` | `string k, int v` | 254 |
| `N` |  | `void` | `string k, float v, string fmt = "0.##"` | 255 |
| `ToString` |  | `string` | — | 260 |

**Propiedades:** `Enviando`, `UltimoResultado`, `UltimaFila`, `UltimoBugSubido`, `SubeAlSheet`, `Disponible`

## `Assets/_Project/Scripts/Core/TestLog.cs`

**Tipos:** `class TestLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Begin` | static | `void` | — | 11 |
| `Phase` | static | `void` | `string title` | 15 |
| `Step` | static | `void` | `string message` | 18 |
| `Warn` | static | `void` | `string message` | 21 |

## `Assets/_Project/Scripts/Core/Vegetacion.cs`

**Tipos:** `class Vegetacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Invalidar` | static | `void` | — | 33 |
| `Dentro` | static | `bool` | `Vector3 p` | 41 |
| `DentroSinRegla` | static | `bool` | `Vector3 p` | 49 |
| `TryPuntoLibre` | static | `bool` | `Vector3 desde, out Vector3 libre` | 63 |
| `DespejarEnemigosIniciales` | static | `int` | `float maxMetros = 9f` | 160 |
| `Resumen` | static | `string` | — | 194 |

**Propiedades:** `Rige`, `HayMapa`

## `Assets/_Project/Scripts/Core/WaypointGraph.cs`

**Tipos:** `class WaypointGraph`, `class NodeMinHeap`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NeighborDirection` | static | `Vector3` | `int dir` | 162 |
| `Build` |  | `void` | `Vector3 min, Vector3 max, float spacing, System.Func<Vector3, bool> is` | 182 |
| `NodeIndex` |  | `int` | `int x, int z` | 274 |
| `NodeToXZ` |  | `void` | `int node, out int x, out int z` | 280 |
| `NodeAt` |  | `int` | `Vector3 worldPos` | 289 |
| `NodeToWorld` |  | `Vector3` | `int node` | 297 |
| `IsBlockedNode` |  | `bool` | `int node` | 304 |
| `IsBlockedAt` |  | `bool` | `Vector3 worldPos` | 310 |
| `TryGetNeighbor` |  | `bool` | `int node, int dir, out int neighbor, out float stepCost` | 317 |
| `FindFreeNodeNear` |  | `int` | `Vector3 worldPos` | 356 |
| `TryFindPath` |  | `bool` | `Vector3 from, Vector3 to, List<Vector3> result` | 402 |
| `HasLineOfSight` |  | `bool` | `Vector3 a, Vector3 b` | 555 |
| `PathLength` | static | `float` | `IReadOnlyList<Vector3> path` | 587 |
| `PathIsClear` |  | `bool` | `IReadOnlyList<Vector3> path` | 604 |
| `Clear` |  | `void` | — | 631 |
| `Push` |  | `void` | `int node, float key` | 650 |
| `Pop` |  | `int` | — | 672 |

**Propiedades:** `IsBuilt`, `Columns`, `Rows`, `NodeCount`, `BlockedCount`, `EdgeCount`, `Spacing`, `Origin`, `LastExpandedNodes`, `LastRawPathPoints`, `MaxSnapRings`, `SmoothPaths`, `Count`

## `Assets/_Project/Scripts/Core/WorldSystemsRegistry.cs`

**Tipos:** `class WorldSystemsRegistry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Register` | static | `void` | `VehicleBrain v` | 33 |
| `Unregister` | static | `void` | `VehicleBrain v` | 34 |
| `Register` | static | `void` | `TurretWeapon t` | 36 |
| `Unregister` | static | `void` | `TurretWeapon t` | 37 |
| `Register` | static | `void` | `TurretAI a` | 39 |
| `Unregister` | static | `void` | `TurretAI a` | 40 |
| `Register` | static | `void` | `Vehicle v` | 42 |
| `Unregister` | static | `void` | `Vehicle v` | 43 |
| `Register` | static | `void` | `SP.Presentation.ObstacleMarker o` | 45 |
| `Unregister` | static | `void` | `SP.Presentation.ObstacleMarker o` | 46 |
| `EnsurePopulated` | static | `void` | — | 56 |
| `Clear` | static | `void` | — | 86 |

**Propiedades:** `VehicleBrains`, `TurretWeapons`, `TurretAis`, `Vehicles`, `Obstacles`

## `Assets/_Project/Scripts/Demo/AutoDemoRunner.cs`

**Tipos:** `class AutoDemoRunner`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `StartDemo` |  | `void` | — | 67 |
| `StopDemo` |  | `void` | — | 73 |

**Propiedades:** `IsRunning`

## `Assets/_Project/Scripts/Editor/AjustesDeLuzNov08.cs`

**Tipos:** `class AjustesDeLuzNov08`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `string` | — | 16 |

## `Assets/_Project/Scripts/Editor/AmbientacionDelNivel.cs`

**Tipos:** `class AmbientacionDelNivel`, `struct EstiloDeFarola`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ambientar` | static | `void` | — | 46 |
| `RehacerNivelCompleto` | static | `void` | — | 79 |

## `Assets/_Project/Scripts/Editor/AmbienteDesiertoR13.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DesiertoR13EscenaAbierta` | static | `string` | `bool soloInforme = false, int arboles = 650, int arbustos = 250, int p` | 71 |

## `Assets/_Project/Scripts/Editor/AntesProbe.cs`

**Tipos:** `class AntesProbe`, `struct Paso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `string nombre` | 26 |
| `Marca` | static | `void` | `string que, string detalle = ""` | 72 |
| `Foto` | static | `string` | `string nombre` | 74 |
| `Guion` | static | `string` | `int id, string nombre, string texto, float duracion` | 99 |
| `Cerrar` | static | `void` | — | 166 |

**Propiedades:** `Carpeta`

## `Assets/_Project/Scripts/Editor/ArtBuilder.cs`

**Tipos:** `class ArtBuilder`, `enum Volumen`, `struct PropDef`, `struct Plantado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ArmarTodo` | static | `void` | — | 33 |
| `CrearAnimator` | static | `AnimatorController` | — | 70 |
| `AjustarTiemposDeSalto` | static | `void` | `AnimatorState arriba, AnimatorState aire, AnimatorState abajo, Animato` | 199 |
| `AjustarSaltoEnControllerExistente` | static | `string` | — | 210 |
| `CrearPrefabsDeProps` | static | `void` | — | 387 |
| `MontarSoldados` | static | `void` | `AnimatorController ctrl` | 462 |
| `PoblarEscena` | static | `void` | — | 747 |

## `Assets/_Project/Scripts/Editor/ArtSetup.cs`

**Tipos:** `class ArtSetup`, `struct Prop`, `class RecalibrarAlturaAlReimportar`, `class RecalibrarAlturaAlCargarDominio`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConfigurarTodo` | static | `void` | — | 125 |
| `ConfigurarClipsDeSalto` | static | `void` | — | 463 |
| `HornearClipsDeSalto` | static | `void` | — | 781 |
| `Informe` | static | `void` | — | 946 |
| `InformeTexto` | static | `string` | — | 948 |

## `Assets/_Project/Scripts/Editor/ArteDeOperacion.Pasada2.cs`

**Tipos:** `class ArteDeOperacion`, `class Lote`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Agregar` |  | `void` | `Mesh m, Matrix4x4 m4, Material mat, int sub = 0` | 38 |
| `Agregar` |  | `void` | `Gen g, Matrix4x4 m4, Material mat` | 46 |
| `Construir` |  | `Mesh` | `string nombre, out Material[] mats` | 53 |

## `Assets/_Project/Scripts/Editor/ArteDeOperacion.cs`

**Tipos:** `class ArteDeOperacion`, `class CeldaTrim`, `class MapaTrim`, `class Gen`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VestirMenu` | static | `void` | — | 45 |
| `Vestir` | static | `string` | — | 47 |
| `Tri` |  | `void` | `Vector3 a, Vector3 b, Vector3 c` | 406 |
| `Quad` |  | `void` | `Vector3 a, Vector3 b, Vector3 c, Vector3 d` | 411 |
| `TriFuera` |  | `void` | `Vector3 a, Vector3 b, Vector3 c, Vector3 centro` | 413 |
| `QuadFuera` |  | `void` | `Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 centro` | 418 |
| `GirarY90` |  | `void` | — | 420 |
| `Caja` |  | `void` | `float x0, float x1, float y0, float y1, float z0, float z1` | 425 |
| `Prisma` |  | `void` | `float cx, float cz, float y0, float y1, float rx0, float rz0, float rx` | 434 |
| `Crear` |  | `Mesh` | `string nombre` | 447 |

**Propiedades:** `Resumen`

## `Assets/_Project/Scripts/Editor/ArtsUsoReport.cs`

**Tipos:** `class ArtsUsoReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generar` | static | `string` | — | 16 |

## `Assets/E_VFX/Final/Editor/Pipeline/AssetBuildContext.cs`

**Tipos:** `class AssetBuildContext`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Material` |  | `UnityEngine.Material` | `string relativePath, string shaderGraphRelativePath, Action<UnityEngin` | 43 |
| `Prefab` |  | `GameObject` | `string relativePath, Func<GameObject> build` | 89 |
| `Mesh` |  | `UnityEngine.Mesh` | `string name` | 131 |
| `Texture` |  | `Texture2D` | `string name` | 143 |
| `Audio` |  | `AudioClip` | `string name` | 171 |
| `Station` |  | `StationBuilder` | `string effectCode` | 196 |
| `Definition` |  | `EffectDefinition` | `string effectCode` | 228 |
| `BeginBuilder` |  | `void` | — | 252 |
| `AbandonBuilder` |  | `void` | — | 259 |
| `EndBuilder` |  | `void` | `string builderName` | 283 |

**Propiedades:** `Log`, `Ledger`

## `Assets/_Project/Scripts/Editor/AudicionDeSonidos.cs`

**Tipos:** `class AudicionDeSonidos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generar` | static | `void` | — | 22 |

## `Assets/_Project/Scripts/Editor/AudioAnalisisReport.cs`

**Tipos:** `class AudioAnalisisReport`, `struct Fila`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generar` | static | `void` | — | 31 |
| `Analizar` | static | `List<Fila>` | — | 47 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/AudioForge.cs`

**Tipos:** `class AudioNames`, `class AudioForge`, `class OnePole`, `class PinkNoise`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsLoop` | static | `bool` | `string name` | 23 |
| `AllNames` | static | `IReadOnlyList<string>` | — | 30 |
| `DurationSeconds` | static | `double` | `string name` | 40 |
| `Synthesize` | static | `float[]` | `string name` | 57 |
| `SynthesizeWav` | static | `byte[]` | `string name` | 75 |
| `SetCutoff` |  | `void` | `double cutoffHz` | 90 |
| `Lp` |  | `double` | `double x` | 95 |
| `Hp` |  | `double` | `double x` | 101 |
| `Next` |  | `double` | `double white` | 115 |
| `NewBuffer` | static | `float[]` | `double seconds` | 124 |
| `Peak` | static | `double` | `float[] x` | 128 |
| `NormalizePeak` | static | `void` | `float[] x, double target` | 139 |
| `Fade` | static | `void` | `float[] x, double fadeInSeconds, double fadeOutSeconds` | 155 |
| `MakeLoop` | static | `float[]` | `float[] source, int length, int fade` | 175 |
| `Silbido` | static | `float[]` | — | 239 |
| `Explosion` | static | `float[]` | — | 265 |
| `FuegoLoop` | static | `float[]` | — | 312 |
| `Vidrio` | static | `float[]` | — | 361 |
| `Impacto` | static | `float[]` | — | 385 |
| `Derrumbe` | static | `float[]` | — | 407 |
| `Bengala` | static | `float[]` | — | 440 |
| `LluviaLoop` | static | `float[]` | — | 473 |

## `Assets/_Project/Scripts/Editor/AudioImportFix.cs`

**Tipos:** `class AudioImportFix`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Menu` | static | `void` | — | 29 |
| `Rutas` | static | `IEnumerable<string>` | `IEnumerable<string> carpetas` | 31 |
| `EsMono` | static | `bool` | `string ruta` | 46 |
| `Aplicar` | static | `string` | `bool tambienMundo = true` | 49 |

## `Assets/_Project/Scripts/Editor/AuditoriaDeColliders.cs`

**Tipos:** `class AuditoriaDeColliders`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Auditar` | static | `void` | — | 11 |
| `Informe` | static | `string` | `string etiqueta` | 79 |

## `Assets/_Project/Scripts/Editor/AuditoriaDeDestruccion.cs`

**Tipos:** `class AuditoriaDeDestruccion`, `class Fila`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsDestructible` | static | `bool` | `Collider c` | 32 |
| `Excepcion` | static | `string` | `Collider c` | 44 |
| `AuditarEscenaAbierta` | static | `List<Fila>` | `string nombre, List<string> hallazgos` | 56 |
| `Menu` | static | `void` | — | 88 |
| `Auditar` | static | `string` | `string dir` | 91 |
| `ContarHallazgosEscenaAbierta` | static | `int` | — | 121 |

**Propiedades:** `UltimosHallazgos`

## `Assets/_Project/Scripts/Editor/AuditoriaDeMansion.cs`

**Tipos:** `class AuditoriaDeMansion`, `class Fila`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clasificar` | static | `List<Fila>` | `List<string> violaciones` | 28 |
| `AzoteaAbiertos` | static | `int` | `List<string> huecos = null` | 63 |
| `Informe` | static | `string` | `out int violaciones` | 93 |
| `Menu` | static | `void` | — | 109 |
| `AbrirYAuditar` | static | `string` | `string dirSalida, out int violaciones` | 111 |

**Propiedades:** `UltimasViolaciones`, `UltimosAbiertosAzotea`, `UltimosHuecosAzotea`

## `Assets/_Project/Scripts/Editor/AuditoriaDeSolapesR13.cs`

**Tipos:** `class AuditoriaDeSolapesR13`, `class Hallazgo`, `struct Clave`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 25 |
| `Equals` |  | `bool` | `Clave o` | 51 |
| `Equals` |  | `bool` | `object o` | 52 |
| `GetHashCode` |  | `int` | — | 53 |
| `DuplicadosAyB` | static | `List<Hallazgo>` | — | 59 |
| `InterpenetracionesD` | static | `List<Hallazgo>` | `int maximo` | 104 |
| `PropsEnEdificiosE` | static | `List<Hallazgo>` | `int maximo` | 143 |
| `FlotantesYEnterradosF` | static | `List<Hallazgo>` | `int maximo` | 178 |
| `Informe` | static | `string` | `string etiqueta, int maxPorCategoria = 400, bool incluirC = true` | 213 |

## `Assets/_Project/Scripts/Editor/AzoteaPrueba.cs`

**Tipos:** `class AzoteaPrueba`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `string soloLados = ""` | 23 |

**Propiedades:** `Estado`, `Informe`, `Caidas`

## `Assets/_Project/Scripts/Editor/BalanceBench.cs`

**Tipos:** `class BalanceBench`, `struct Resultado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `void` | — | 38 |
| `Iniciar` | static | `void` | — | 45 |

**Propiedades:** `Corriendo`, `Informe`, `Progreso`

## `Assets/E_VFX/Final/Editor/Pipeline/BatchEntry.cs`

**Tipos:** `class BatchEntry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GenerateAll` | static | `void` | — | 20 |
| `GenerateOnly` | static | `void` | — | 26 |
| `ValidateAll` | static | `void` | — | 40 |
| `BuildShowcaseSmoke` | static | `void` | — | 58 |
| `CaptureGraphsInteractive` | static | `void` | — | 82 |

## `Assets/_Project/Scripts/Editor/BlockoutArtDresser.cs`

**Tipos:** `class BlockoutArtDresser`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VestirEscenaAbierta` | static | `void` | — | 69 |
| `RehornearNavMesh` | static | `void` | — | 341 |
| `RepararCollidersDeArteBloque` | static | `void` | — | 355 |
| `GenerarCollidersDeArbolMenu` | static | `void` | — | 628 |
| `AgregarColliderYDestruccion` | static | `void` | `GameObject inst, bool esDestructible, int vida, bool esBarril` | 1112 |

## `Assets/_Project/Scripts/Editor/BlockoutScenesBuilder.cs`

**Tipos:** `class BlockoutScenesBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GenerarTodas` | static | `void` | — | 45 |
| `Generar` | static | `string` | `int n` | 344 |

## `Assets/_Project/Scripts/Editor/BosqueDeInicioR18.cs`

**Tipos:** `class BosqueDeInicioR18`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `string` | — | 23 |

## `Assets/Editor/BuildAndPack.cs`

**Tipos:** `class BuildAndPack`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` | static | `void` | — | 11 |

## `Assets/E_VFX/Final/Editor/Pipeline/BuildReport.cs`

**Tipos:** `class BuildReport`, `class StepEntry`, `class BuilderEntry`, `class AssetLedger`, `class PipelineLog`, `class ReportWriter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddStep` |  | `StepEntry` | `string name` | 40 |
| `Record` |  | `void` | `string assetPath, bool created` | 88 |
| `CopyTo` |  | `void` | `BuilderEntry entry` | 102 |
| `Clear` |  | `void` | — | 109 |
| `Info` |  | `void` | `string message` | 137 |
| `Warn` |  | `void` | `string message` | 142 |
| `Error` |  | `void` | `string message` | 152 |
| `ReportsDirectory` | static | `string` | — | 170 |
| `Timestamp` | static | `string` | `DateTime local` | 177 |
| `UtcNow` | static | `string` | — | 182 |
| `Write` | static | `string` | `string directory, string fileName, object dto` | 188 |
| `WriteText` | static | `string` | `string directory, string fileName, string text` | 193 |

**Propiedades:** `Created`, `Updated`, `Assets`, `Warnings`, `Errors`

## `Assets/E_VFX/Final/Editor/Pipeline/BuilderDiscovery.cs`

**Tipos:** `class BuilderDiscovery`, `struct Found`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GraphBuilders` | static | `List<Found<IEffectGraphBuilder>>` | — | 32 |
| `AssetBuilders` | static | `List<Found<IEffectAssetBuilder>>` | — | 37 |
| `GraphBuilders` | static | `List<Found<IEffectGraphBuilder>>` | `IEnumerable<Type> candidates, bool includeTestAssemblies` | 46 |
| `AssetBuilders` | static | `List<Found<IEffectAssetBuilder>>` | `IEnumerable<Type> candidates, bool includeTestAssemblies` | 61 |
| `IsTestAssembly` | static | `bool` | `Assembly assembly` | 101 |
| `IsInstantiable` | static | `bool` | `Type type` | 127 |

**Propiedades:** `Instance`, `Type`, `Name`

## `Assets/_Project/Scripts/Editor/CallesR13.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CallesR13EscenaAbierta` | static | `string` | `bool soloInforme = false, bool coberturaSolida = false` | 33 |

## `Assets/_Project/Scripts/Editor/CapturasDeUi.cs`

**Tipos:** `class CapturasDeUi`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FotoPanelDeDano` | static | `string` | `string ruta` | 12 |

## `Assets/E_VFX/Final/Editor/Catalog/CatalogBuilder.cs`

**Tipos:** `class CatalogBuilder`, `class Result`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ContractVersionFor` | static | `int` | `SeedSet seeds` | 36 |
| `LoadOrCreateDefinition` | static | `EffectDefinition` | `PipelinePaths paths, SeedDto seed, out bool created` | 53 |
| `Build` | static | `Result` | `PipelinePaths paths, SeedSet seeds, ILog log` | 63 |
| `Load` | static | `EffectCatalog` | `PipelinePaths paths` | 137 |
| `DefinitionsOf` | static | `List<EffectDefinition>` | `EffectCatalog catalog` | 143 |
| `BaseName` | static | `string` | `EffectDefinition definition` | 163 |

## `Assets/E_VFX/Final/Editor/Catalog/CatalogValidator.cs`

**Tipos:** `interface ICatalogProbe`, `class AssetDatabaseCatalogProbe`, `class CheckEntry`, `class EffectCheckEntry`, `class CatalogChecksReport`, `class CatalogValidator`, `class Result`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Graph` |  | `GraphMetrics` | `string assetPath` | 41 |
| `Exists` |  | `bool` | `string assetPath` | 47 |
| `HasParticleSystem` |  | `bool` | `string prefabAssetPath` | 52 |
| `ForeignMedia` |  | `string[]` | `string[] assetPaths, string root` | 85 |
| `Validate` | static | `Result` | `IReadOnlyList<EffectDefinition> definitions, PipelinePaths paths, ICat` | 210 |
| `ValidateOne` | static | `EffectCheckEntry` | `EffectDefinition definition, IReadOnlyDictionary<string, EffectDefinit` | 286 |

**Propiedades:** `Passed`, `Failures`

## `Assets/_Project/Scripts/Editor/ChecksBugs065.Pendientes.cs`

**Tipos:** `class ChecksBugs065`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MedirArteNiveles` | static | `string` | — | 233 |

## `Assets/_Project/Scripts/Editor/ChecksBugs065.R17b.cs`

**Tipos:** `class ChecksBugs065`, `struct MedidaContraste`

**Propiedades:** `VolcarTomasDeContraste`

## `Assets/_Project/Scripts/Editor/ChecksBugs065.Wp11.cs`

**Tipos:** `class ChecksBugs065`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CapturaDesde` | static | `string` | `Vector3 pos, Vector3 mira, string archivo, int w = 1600, int h = 900, ` | 22 |
| `CapturaConHud` | static | `string` | `string archivo, int w = 1920, int h = 1080` | 27 |

## `Assets/_Project/Scripts/Editor/ChecksBugs065.Wp4.cs`

**Tipos:** `class ChecksBugs065`, `class W80Res`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Wp4Bug080Antes` | static | `string` | — | 161 |
| `Wp4BancoIniciar` | static | `string` | `string versiones, int trials, int rival` | 466 |
| `Wp4BancoInforme` | static | `string` | — | 480 |

## `Assets/_Project/Scripts/Editor/ChecksBugs065.Wp6.cs`

**Tipos:** `class ChecksBugs065`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CorrerUno` | static | `string` | `string nombre` | 27 |

## `Assets/_Project/Scripts/Editor/ChecksBugs065.Wp7.cs`

**Tipos:** `class ChecksBugs065`

**Propiedades:** `Wp7Reales`

## `Assets/_Project/Scripts/Editor/ChecksBugs065.cs`

**Tipos:** `class EscenaDelCheckAttribute`, `class ChecksBugs065`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Registrados` | static | `int[]` | — | 84 |
| `Fin` | static | `void` | `string texto` | 92 |
| `Esperar` | static | `IEnumerable` | `float segundosReales` | 96 |
| `Correr` | static | `string` | `int bug` | 143 |
| `CorrerTodos` | static | `string` | `int desde = 0, int hasta = 132, bool aislar = true` | 179 |
| `CorrerLista` | static | `string` | `string nombres, bool aislar = true` | 196 |

**Propiedades:** `Estado`, `Informe`, `Resultado`

## `Assets/_Project/Scripts/Editor/ChecksBugs104.Arte.cs`

**Tipos:** `class ChecksBugs065`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar109` | static | `string` | `int tipo` | 91 |
| `Render109` | static | `string` | `string prefijo` | 102 |

## `Assets/_Project/Scripts/Editor/ChecksBugs104.Cuartel.cs`

**Tipos:** `class ChecksBugs065`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Medir104` | static | `string` | `string nombre = "Enemigo_Artillero_TV2"` | 39 |
| `Medir104Anillo` | static | `string` | `string nombre = "Enemigo_Artillero_TV2", float radio = 35f` | 76 |

## `Assets/_Project/Scripts/Editor/CinematicaIntroBuilder.cs`

**Tipos:** `class CinematicaIntroBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 19 |
| `ActualizarSubtitulos` | static | `string` | — | 82 |

## `Assets/_Project/Scripts/Editor/CinematicaSonda.cs`

**Tipos:** `class CinematicaSonda`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | — | 18 |

**Propiedades:** `Informe`

## `Assets/_Project/Scripts/Editor/CliBuilder.cs`

**Tipos:** `class CliBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildWindows64` | static | `void` | — | 13 |
| `BuildWebGL` | static | `void` | — | 43 |

## `Assets/_Project/Scripts/Editor/CoberturaBench.cs`

**Tipos:** `class CoberturaBench`, `struct Trial`, `class Seguimiento`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `void` | — | 47 |
| `Iniciar` | static | `void` | — | 54 |
| `Abortar` | static | `void` | — | 61 |

**Propiedades:** `Corriendo`, `Informe`, `Progreso`

## `Assets/_Project/Scripts/Editor/CorreccionSolapesR13.cs`

**Tipos:** `class CorreccionSolapesR13`, `class Plan`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CorregirEscenaAbierta` | static | `string` | `bool aplicar = false` | 66 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/CueRecorder.cs`

**Tipos:** `class CueRecorder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` |  | `void` | — | 128 |
| `OnCuePassed` |  | `void` | `string effectCode, Type cueType` | 161 |
| `OnCueReleased` |  | `void` | `string effectCode, Type cueType` | 205 |
| `OnCueBlocked` |  | `void` | `string effectCode, Type cueType` | 226 |
| `OnCuePublished` |  | `void` | `Type cueType` | 244 |
| `OnDomainPublished` |  | `void` | `Type messageType` | 256 |
| `Pasaron` |  | `int` | `int numero, VfxTramo tramo` | 278 |
| `EnBorde` |  | `int` | `int numero, VfxTramo tramo` | 281 |
| `PasaronTrasGracia` |  | `int` | `int numero, VfxTramo tramo` | 284 |
| `Pasaron` |  | `int` | `int numero` | 287 |
| `Bloqueadas` |  | `int` | `int numero, VfxTramo tramo` | 298 |
| `Bloqueadas` |  | `int` | `int numero` | 300 |
| `Primero` |  | `float` | `int numero, VfxTramo tramo` | 312 |
| `Ultimo` |  | `float` | `int numero, VfxTramo tramo` | 315 |
| `CuesDeTipo` |  | `int` | `string nombre` | 318 |
| `DominioDeTipo` |  | `int` | `string nombre` | 321 |
| `ConteoDeCues` |  | `List<KeyValuePair<string, int>>` | — | 324 |
| `ConteoDeDominio` |  | `List<KeyValuePair<string, int>>` | — | 327 |

**Propiedades:** `Activo`, `GraciaDeTramo`, `Tramo`, `CambiosDeTramo`, `TotalPasaron`, `TotalBloqueadas`, `TotalReinicios`, `TotalCues`, `TotalDominio`, `CodigosDesconocidos`, `TiposDesbordados`, `CompuertaVista`, `TotalCierres`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Cursada/CursadaCodecs.cs`

**Tipos:** `class ImagenRgba`, `class PngCodec`, `class JpegGrisCodec`, `class SalidaBits`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Poner` |  | `void` | `int x, int y, byte r, byte g, byte b, byte a` | 26 |
| `Codificar` | static | `byte[]` | `ImagenRgba img` | 42 |
| `TryDecodificar` | static | `bool` | `byte[] png, out ImagenRgba img` | 72 |
| `TryLeerTamano` | static | `bool` | `byte[] png, out int ancho, out int alto` | 192 |
| `Codificar` | static | `byte[]` | `byte[] gris, int ancho, int alto, int calidad` | 349 |
| `TryLeerTamano` | static | `bool` | `byte[] jpg, out int ancho, out int alto, out int componentes` | 467 |
| `Poner` |  | `void` | `ulong codigo` | 574 |
| `Vaciar` |  | `void` | — | 591 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Cursada/CursadaCupulaPropia.cs`

**Tipos:** `class CursadaCupulaPropia`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Malla` | static | `RawMesh` | `double radioUnity = 1.0, int segmentos = 48, int anillos = 16` | 23 |
| `Fbx` | static | `byte[]` | `double radioUnity = 1.0` | 38 |
| `EscribirFbxAscii` | static | `string` | `RawMesh m` | 43 |
| `TryLeer` | static | `bool` | `string texto, out double[] vertices, out int[] indices` | 138 |

## `Assets/E_VFX/Final/Integration/SP/Cursada/Editor/CursadaInstallTool.cs`

**Tipos:** `class CursadaInstallTool`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `InstallMenu` | static | `void` | — | 30 |
| `Install` | static | `string` | — | 37 |
| `CollectRendererDatas` | static | `List<ScriptableRendererData>` | — | 101 |
| `EnsureFeature` | static | `FullScreenPassRendererFeature` | `ScriptableRendererData data, string name, Material material` | 134 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Cursada/CursadaReemplazos.cs`

**Tipos:** `enum TipoReemplazo`, `class Reemplazo`, `class CursadaReemplazosCatalogo`, `enum EstadoReemplazo`, `class ResultadoReemplazo`, `class ResultadoReemplazos`, `class CursadaReemplazos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sha256` | static | `string` | `byte[] datos` | 84 |
| `LeerGuid` | static | `string` | `string rutaArchivo` | 102 |
| `Aplicar` | static | `ResultadoReemplazos` | `string raizCursada, bool escribir, Action<string> log = null` | 172 |

**Propiedades:** `Id`, `RutaRelativa`, `Guid`, `Tipo`, `Ancho`, `Alto`, `ConAlfa`, `Sha256Original`, `Generar`, `Escritos`, `Errores`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Cursada/CursadaReemplazosMenu.cs`

**Tipos:** `class CursadaReemplazosMenu`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generar` | static | `void` | — | 14 |
| `GenerarBatch` | static | `void` | — | 21 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Cursada/CursadaTexturasPropias.cs`

**Tipos:** `class CursadaTexturasPropias`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ImpactoNaranja` | static | `ImagenRgba` | `int tam = 256, int semilla = 181` | 25 |
| `ImpactoDorado` | static | `ImagenRgba` | `int tam = 256, int semilla = 65` | 42 |
| `Fogonazo` | static | `ImagenRgba` | `int tam = 256, int semilla = 1490` | 53 |
| `Sangre` | static | `ImagenRgba` | `int ancho = 445, int alto = 280, int semilla = 2704` | 64 |
| `Nieve` | static | `ImagenRgba` | `int ancho = 168, int alto = 155, int semilla = 8510` | 122 |
| `Copo` | static | `ImagenRgba` | `int ancho = 187, int alto = 232` | 138 |
| `Humo` | static | `ImagenRgba` | `int tam = 128, int semilla = 8` | 170 |
| `NieblaGris` | static | `byte[]` | `int tam = 1024, int semilla = 28` | 204 |

## `Assets/_Project/Scripts/Editor/DestruccionTotalGameplay.cs`

**Tipos:** `class DestruccionTotalGameplay`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Menu` | static | `void` | — | 16 |
| `Aplicar` | static | `string` | — | 29 |

## `Assets/_Project/Scripts/Editor/DetalleR13.cs`

**Tipos:** `class OperacionBuilder`, `class PiezasR13`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Caja` |  | `void` | `Vector3 c, Vector3 tam, int slot, Vector3 euler = default` | 55 |
| `Cil` |  | `void` | `Vector3 c, int eje, float radio, float largo, int seg, int slot, Vecto` | 70 |
| `Guardar` |  | `Mesh` | `string nombre, Vector3? escalaReal = null, float giroY = 0f` | 93 |
| `DetalleR13EscenaAbierta` | static | `string` | `bool soloInforme = false` | 334 |

**Propiedades:** `Triangulos`

## `Assets/_Project/Scripts/Editor/DetectorCarasSolapadas.cs`

**Tipos:** `class DetectorCarasSolapadas`, `struct Cara`, `class Par`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Caras` | static | `List<Cara>` | `Scene[] escenas, out int combinados, out int analizados` | 26 |
| `Pares` | static | `List<Par>` | `List<Cara> caras` | 112 |
| `CorregirMenu` | static | `void` | — | 181 |
| `Corregir` | static | `string` | `bool guardar` | 185 |
| `Informe` | static | `string` | `string rutaSalida` | 240 |

## `Assets/_Project/Scripts/Editor/DetectorDeSolapes.cs`

**Tipos:** `class DetectorDeSolapes`, `struct Solape`, `struct Cara`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 20 |
| `Escanear` | static | `List<Solape>` | `Bounds zona, int maximo = 60, float tolerancia = 0.004f, float areaMin` | 25 |
| `Informe` | static | `string` | `Vector3 centro, Vector3 tamano, int maximo = 60, bool soloVerticales =` | 100 |

**Propiedades:** `MismoMaterial`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Samples/DslCapture.cs`

**Tipos:** `class DslCapture`, `class Result`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NewStage` | static | `Camera` | `Color background` | 30 |
| `Primitive` | static | `GameObject` | `PrimitiveType type, Material mat, Vector3 pos, Vector3 scale` | 59 |
| `Capture` | static | `Result` | `Camera cam, string pngPath` | 70 |
| `CaptureFullscreen` | static | `Result` | `Material mat, Texture source, Color background, string pngPath` | 87 |
| `Checker` | static | `Texture2D` | `int size, Color a, Color b` | 112 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Samples/DslDescribe.cs`

**Tipos:** `class DslDescribe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` | static | `void` | — | 26 |
| `Describe` | static | `string` | `string assetPath` | 56 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Samples/DslNodeCatalog.cs`

**Tipos:** `class DslNodeCatalog`, `class NodeInfo`, `class Catalog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dump` | static | `void` | `string path` | 28 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Samples/DslResave.cs`

**Tipos:** `class DslResave`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` | static | `void` | — | 23 |
| `Resave` | static | `void` | `string assetPath` | 49 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Samples/DslSamples.cs`

**Tipos:** `class DslSamples`, `class Entry`, `class FileReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` | static | `void` | — | 80 |
| `BuildAll` | static | `List<Entry>` | — | 98 |
| `BuildLit` | static | `SgReport` | — | 155 |
| `BuildSubGraph` | static | `SgReport` | — | 200 |
| `BuildUsesSubGraph` | static | `SgReport` | — | 228 |
| `BuildAdditive` | static | `SgReport` | — | 249 |
| `BuildFullscreen` | static | `SgReport` | — | 270 |
| `BuildDecal` | static | `SgReport` | — | 292 |
| `BuildXRay` | static | `SgReport` | — | 324 |

**Propiedades:** `ReportFolder`, `EvidenceFolder`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Samples/DslVfxSample.cs`

**Tipos:** `class DslVfxSample`, `class FileReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` | static | `void` | — | 41 |
| `BuildShader` | static | `SgReport` | — | 78 |
| `BuildMeshShader` | static | `SgReport` | — | 100 |
| `BuildVfx` | static | `VfxReport` | — | 120 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ec01_BombardeoAereoAssets.cs`

**Tipos:** `class Ec01_BombardeoAereoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 73 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ec01_BombardeoAereoGraphs.cs`

**Tipos:** `class Ec01_BombardeoAereoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ec02_GranadaIncendiariaAssets.cs`

**Tipos:** `class Ec02_GranadaIncendiariaAssets`, `class OwnAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CrateBase` | static | `Vector3` | `string key, out float yaw` | 107 |
| `PlantBase` | static | `Vector3` | `string key, out float yaw, out float scale, out bool bush` | 121 |
| `AnchorLocal` | static | `Vector3` | `string key` | 135 |
| `Build` |  | `void` | `IAssetBuildContext context` | 164 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ec02_GranadaIncendiariaGraphs.cs`

**Tipos:** `class Ec02_GranadaIncendiariaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 28 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ec03_DestruccionEtapasAssets.cs`

**Tipos:** `class Ec03_DestruccionEtapasAssets`, `class Built`, `class WallData`, `class WallPieceDto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 69 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ec03_DestruccionEtapasGraphs.cs`

**Tipos:** `class Ec03_DestruccionEtapasGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 13 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ec04_MuerteSoldadoAssets.cs`

**Tipos:** `class Ec04_MuerteSoldadoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 45 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ec04_MuerteSoldadoGraphs.cs`

**Tipos:** `class Ec04_MuerteSoldadoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 15 |

**Propiedades:** `EffectCode`

## `Assets/_Project/Scripts/Editor/EdicionR14.cs`

**Tipos:** `class EdicionR14`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Apagar` | static | `string` | `string nombre, System.Func<Transform, bool> filtro, bool aplicar` | 15 |
| `AplicarTanda1` | static | `string` | `bool aplicar` | 32 |
| `BosqueEnValleSur` | static | `string` | `bool aplicar` | 47 |
| `ColliderDeMalla` | static | `string` | `bool aplicar` | 78 |
| `TestBalasPorHuecos` | static | `string` | — | 102 |
| `QuitarFlechasDelPiso` | static | `string` | `bool aplicar, float zMin, float zMax` | 127 |

## `Assets/_Project/Scripts/Editor/EstrategiaDelNivel.cs`

**Tipos:** `class EstrategiaDelNivel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 30 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ex01_HumoBengalaAssets.cs`

**Tipos:** `class Ex01_HumoBengalaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 39 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ex01_HumoBengalaGraphs.cs`

**Tipos:** `class Ex01_HumoBengalaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 28 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ex02_PropagacionFuegoAssets.cs`

**Tipos:** `class Ex02_PropagacionFuegoAssets`, `class Parts`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 72 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ex02_PropagacionFuegoGraphs.cs`

**Tipos:** `class Ex02_PropagacionFuegoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 14 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ex03_ImpactosBalaAssets.cs`

**Tipos:** `class Ex03_ImpactosBalaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 63 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ex03_ImpactosBalaGraphs.cs`

**Tipos:** `class Ex03_ImpactosBalaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 27 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ex04_TrazadorasAssets.cs`

**Tipos:** `class Ex04_TrazadorasAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 40 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ex04_TrazadorasGraphs.cs`

**Tipos:** `class Ex04_TrazadorasGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ex05_CrateresAssets.cs`

**Tipos:** `class Ex05_CrateresAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 47 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ex05_CrateresGraphs.cs`

**Tipos:** `class Ex05_CrateresGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ex06_ClimaAssets.cs`

**Tipos:** `class Ex06_ClimaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 43 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ex06_ClimaGraphs.cs`

**Tipos:** `class Ex06_ClimaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/Pipeline/ExitCodes.cs`

**Tipos:** `class ExitCodes`, `class CommandLineArgs`, `class EffectCodeList`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Describe` | static | `string` | `int code` | 28 |
| `Value` | static | `string` | `string name` | 57 |
| `Has` | static | `bool` | `string name` | 63 |
| `Has` | static | `bool` | `string[] args, string name` | 69 |
| `Value` | static | `string` | `string[] args, string name` | 91 |
| `Parse` | static | `string[]` | `string list` | 122 |
| `Matches` | static | `bool` | `string list, string code` | 144 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/F2/F2Assets.cs`

**Tipos:** `class F2Assets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PathOf` | static | `string` | `string name` | 18 |
| `LoadMesh` | static | `Mesh` | `string name` | 24 |
| `BuildMeshes` | static | `void` | `ILog log` | 30 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/F2/F2Forja.cs`

**Tipos:** `class F2Forja`, `class Report`, `class DebugLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildAll` | static | `void` | `ILog log` | 23 |
| `BuildMenu` | static | `void` | — | 35 |
| `BuildBatch` | static | `void` | — | 50 |
| `Info` |  | `void` | `string message` | 93 |
| `Warn` |  | `void` | `string message` | 98 |
| `Error` |  | `void` | `string message` | 103 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Subgraphs/F2GraphOps.cs`

**Tipos:** `struct F2Value`, `class F2GraphOps`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `F2Value` | static | `implicit operator` | `SgPort port` | 20 |
| `F2Value` | static | `implicit operator` | `float constant` | 25 |
| `Add` |  | `SgPort` | `F2Value a, F2Value b` | 61 |
| `Sub` |  | `SgPort` | `F2Value a, F2Value b` | 62 |
| `Mul` |  | `SgPort` | `F2Value a, F2Value b` | 63 |
| `Div` |  | `SgPort` | `F2Value a, F2Value b` | 64 |
| `Pow` |  | `SgPort` | `F2Value a, F2Value b` | 65 |
| `Max` |  | `SgPort` | `F2Value a, F2Value b` | 66 |
| `Min` |  | `SgPort` | `F2Value a, F2Value b` | 67 |
| `Mod` |  | `SgPort` | `F2Value a, F2Value b` | 68 |
| `Atan2` |  | `SgPort` | `F2Value y, F2Value x` | 71 |
| `Dot` |  | `SgPort` | `F2Value a, F2Value b` | 73 |
| `Distance` |  | `SgPort` | `F2Value a, F2Value b` | 74 |
| `Step` |  | `SgPort` | `F2Value edge, F2Value value` | 77 |
| `Abs` |  | `SgPort` | `F2Value a` | 79 |
| `Sin` |  | `SgPort` | `F2Value a` | 80 |
| `Cos` |  | `SgPort` | `F2Value a` | 81 |
| `Length` |  | `SgPort` | `F2Value a` | 82 |
| `Saturate` |  | `SgPort` | `F2Value a` | 83 |
| `Floor` |  | `SgPort` | `F2Value a` | 84 |
| `Fraction` |  | `SgPort` | `F2Value a` | 85 |
| `OneMinus` |  | `SgPort` | `F2Value a` | 86 |
| `Negate` |  | `SgPort` | `F2Value a` | 87 |
| `Normalize` |  | `SgPort` | `F2Value a` | 88 |
| `Lerp` |  | `SgPort` | `F2Value a, F2Value b, F2Value t` | 90 |
| `Smoothstep` |  | `SgPort` | `F2Value edge1, F2Value edge2, F2Value value` | 99 |
| `Split` |  | `SgNode` | `SgPort vector` | 109 |
| `Combine2` |  | `SgPort` | `F2Value x, F2Value y` | 114 |
| `Combine3` |  | `SgPort` | `F2Value x, F2Value y, F2Value z` | 122 |
| `Time` |  | `SgPort` | — | 132 |
| `Rect` |  | `SgPort` | `F2Value x, F2Value y, F2Value cx, F2Value cy, F2Value hx, F2Value hy` | 138 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/F2/F2MeshForge.cs`

**Tipos:** `class F2MeshNames`, `class F2MeshSpecs`, `class F2MeshForge`, `struct Knot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildRaw` | static | `RawMesh` | `string name` | 77 |
| `BuildAll` | static | `List<RawMesh>` | — | 94 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Subgraphs/F2SegmentTable.cs`

**Tipos:** `class F2SegmentTable`, `struct Bar`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsOn` | static | `bool` | `int digit, int segment` | 29 |
| `DigitsWithSegment` | static | `int[]` | `int segment` | 37 |
| `Geometry` | static | `Bar[]` | `double thickness` | 75 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Subgraphs/F2StableIds.cs`

**Tipos:** `class F2StableIds`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GuidFor` | static | `string` | `string graphName, string reference` | 25 |
| `WithStableGuids` | static | `string` | `string text, string graphName` | 35 |
| `SameStructure` | static | `bool` | `string a, string b` | 65 |
| `Canonical` | static | `string` | `string text` | 71 |
| `SplitObjects` | static | `List<string>` | `string text` | 127 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Subgraphs/F2SubGraphs.cs`

**Tipos:** `class F2SubGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PathOf` | static | `string` | `string name` | 34 |
| `BuildAll` | static | `void` | `ILog log` | 40 |

## `Assets/E_VFX/Final/Editor/Showcase/FichaPlacementTable.cs`

**Tipos:** `class FichaPlacementRow`, `class FichaPlacementFile`, `class FichaPlacementTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `For` |  | `FichaPlacement` | `string code` | 52 |
| `Load` | static | `FichaPlacementTable` | `ILog log` | 58 |
| `Parse` | static | `FichaPlacementTable` | `string json` | 77 |

**Propiedades:** `Problems`

## `Assets/E_VFX/Final/Editor/Showcase/FichaPrefabBuilder.cs`

**Tipos:** `class FichaPrefabBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `GameObject` | `ILog log` | 28 |
| `Place` | static | `FichaView` | `GameObject prefab, StationRoot station, EffectDefinition definition, I` | 63 |
| `Place` | static | `FichaView` | `GameObject prefab, StationRoot station, EffectDefinition definition, F` | 72 |

## `Assets/_Project/Scripts/Editor/FondoDelMundoBuilder.cs`

**Tipos:** `class FondoDelMundoBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 28 |

## `Assets/E_VFX/Final/Editor/Pipeline/GenerationPipeline.cs`

**Tipos:** `class GenerationOptions`, `class GenerationPipeline`, `class BuilderFailedException`, `class PipelinePaths`, `class AssetFolders`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generate` |  | `BuildReport` | — | 81 |
| `Validate` |  | `BuildReport` | — | 130 |
| `DefinitionAsset` |  | `string` | `string code, string slug` | 679 |
| `StationPrefab` |  | `string` | `string code, string slug` | 684 |
| `ToAssetPath` |  | `string` | `string relativePath` | 693 |
| `Generated` |  | `string` | `string relativePath, string extension` | 728 |
| `ToRelative` |  | `string` | `string assetPath` | 748 |
| `Normalize` | static | `string` | `string path` | 754 |
| `ToFileSystem` | static | `string` | `string assetPath` | 760 |
| `EnsureFor` | static | `void` | `string assetPath` | 771 |
| `Ensure` | static | `void` | `string folder` | 782 |

**Propiedades:** `Builder`, `Root`, `Seeds`, `CatalogAsset`, `ShowcaseScene`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/Geometry2D.cs`

**Tipos:** `struct Vec2d`, `class ForgeRandom`, `class ForgeNoise`, `class Polygon2D`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dot` |  | `double` | `Vec2d o` | 34 |
| `Cross` |  | `double` | `Vec2d o` | 37 |
| `Normalized` |  | `Vec2d` | — | 46 |
| `Lerp` | static | `Vec2d` | `Vec2d a, Vec2d b, double t` | 52 |
| `Distance` | static | `double` | `Vec2d a, Vec2d b` | 54 |
| `ToString` |  | `string` | — | 56 |
| `Next64` |  | `ulong` | — | 78 |
| `NextDouble` |  | `double` | — | 91 |
| `Range` |  | `double` | `double min, double max` | 93 |
| `Range` |  | `int` | `int min, int max` | 96 |
| `Gaussian` |  | `double` | — | 107 |
| `Chance` |  | `bool` | `double probability` | 114 |
| `Value2` | static | `double` | `double x, double y, int seed` | 140 |
| `Value3` | static | `double` | `double x, double y, double z, int seed` | 143 |
| `Fbm3` | static | `double` | `double x, double y, double z, int seed, int octaves` | 172 |
| `Fbm2` | static | `double` | `double x, double y, int seed, int octaves` | 189 |
| `SmoothStep` | static | `double` | `double edge0, double edge1, double x` | 191 |
| `Clamp01` | static | `double` | `double v` | 202 |
| `SignedArea` | static | `double` | `IReadOnlyList<Vec2d> p` | 210 |
| `Area` | static | `double` | `IReadOnlyList<Vec2d> p` | 222 |
| `Perimeter` | static | `double` | `IReadOnlyList<Vec2d> p` | 224 |
| `Centroid` | static | `Vec2d` | `IReadOnlyList<Vec2d> p` | 237 |
| `Average` | static | `Vec2d` | `IReadOnlyList<Vec2d> p` | 261 |
| `IsConvex` | static | `bool` | `IReadOnlyList<Vec2d> p, double tolerance = 1e-9` | 275 |
| `GetBounds` | static | `void` | `IReadOnlyList<Vec2d> p, out Vec2d min, out Vec2d max` | 297 |
| `Rect` | static | `List<Vec2d>` | `double minX, double minY, double maxX, double maxY` | 315 |
| `Rotated` | static | `List<Vec2d>` | `IReadOnlyList<Vec2d> p, double radians` | 320 |
| `DistanceToSegment` | static | `double` | `Vec2d p, Vec2d a, Vec2d b` | 333 |
| `DistanceToEdges` | static | `double` | `Vec2d p, IReadOnlyList<Vec2d> poly` | 349 |
| `Split` | static | `bool` | `IReadOnlyList<Vec2d> poly, Vec2d point, Vec2d normal, double minArea, ` | 366 |
| `SubdivideRandom` | static | `List<List<Vec2d>>` | `IReadOnlyList<Vec2d> outline, int pieces, ForgeRandom rng, double minA` | 421 |
| `Compactness` | static | `double` | `IReadOnlyList<Vec2d> p` | 475 |
| `FixTJunctions` | static | `void` | `List<List<Vec2d>> polys, double eps = 1e-7` | 508 |
| `Triangulate` | static | `List<int>` | `IReadOnlyList<Vec2d> poly` | 575 |
| `PolylineOutline` | static | `List<Vec2d>` | `IReadOnlyList<Vec2d> pts, double halfWidth` | 689 |

**Propiedades:** `SqrLength`, `Length`, `Perp`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/Geometry3D.cs`

**Tipos:** `struct Vec3d`, `struct ColorD`, `struct RawVertex`, `class RawMesh`, `class ConvexPolyhedron`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dot` |  | `double` | `Vec3d o` | 40 |
| `Cross` |  | `Vec3d` | `Vec3d o` | 42 |
| `Normalized` |  | `Vec3d` | — | 48 |
| `Get` |  | `double` | `int axis` | 55 |
| `With` |  | `Vec3d` | `int axis, double value` | 57 |
| `Lerp` | static | `Vec3d` | `Vec3d a, Vec3d b, double t` | 62 |
| `Multiply` | static | `Vec3d` | `Vec3d a, Vec3d b` | 64 |
| `AnyPerpendicular` |  | `Vec3d` | — | 67 |
| `ToString` |  | `string` | — | 76 |
| `At` | static | `RawVertex` | `Vec3d position, Vec3d normal, Vec2d uv0` | 114 |
| `Indices` |  | `IReadOnlyList<int>` | `int submesh` | 145 |
| `EnsureSubmesh` |  | `void` | `int submesh` | 161 |
| `AddVertex` |  | `int` | `RawVertex v` | 169 |
| `AddTriangle` |  | `void` | `int a, int b, int c, int submesh = 0` | 176 |
| `AddTriangleOriented` |  | `bool` | `int a, int b, int c, int submesh = 0` | 188 |
| `Append` |  | `void` | `RawMesh other` | 211 |
| `Translate` |  | `void` | `Vec3d delta` | 232 |
| `Scale` |  | `void` | `Vec3d s` | 243 |
| `Scale` |  | `void` | `double s` | 256 |
| `RotateAxis` |  | `void` | `Vec3d axis, double radians` | 258 |
| `RotateX` |  | `void` | `double radians` | 273 |
| `RotateY` |  | `void` | `double radians` | 275 |
| `RotateZ` |  | `void` | `double radians` | 277 |
| `MapPositions` |  | `void` | `Func<Vec3d, Vec3d> f` | 285 |
| `MapColors` |  | `void` | `Func<RawVertex, ColorD> f` | 296 |
| `GetBounds` |  | `void` | `out Vec3d min, out Vec3d max` | 309 |
| `SurfaceArea` |  | `double` | — | 354 |
| `SignedVolume` |  | `double` | — | 371 |
| `RecalculateNormalsWelded` |  | `void` | `double weldEpsilon = 1e-6` | 395 |
| `ComputeTangents` |  | `void` | — | 435 |
| `Validate` |  | `string` | — | 491 |
| `InconsistentWindingFraction` |  | `double` | — | 537 |
| `Box` | static | `ConvexPolyhedron` | `Vec3d half` | 571 |
| `Clip` |  | `void` | `Vec3d normal, double d` | 603 |
| `Volume` |  | `double` | — | 710 |
| `VertexAverage` |  | `Vec3d` | — | 725 |
| `Translate` |  | `void` | `Vec3d delta` | 741 |
| `IsConvex` |  | `bool` | `double tolerance = 1e-7` | 753 |
| `AppendTo` |  | `void` | `RawMesh mesh, double uvScale, int submesh = 0` | 778 |

**Propiedades:** `SqrLength`, `Length`, `IsFinite`, `SubmeshCount`, `TriangleCount`, `Size`, `BoundsCenter`

## `Assets/E_VFX/Final/Editor/Pipeline/GraphBuildContext.cs`

**Tipos:** `class GraphBuildContext`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ShaderGraph` |  | `SgGraph` | `string relativePath, SgTarget target` | 37 |
| `SubGraph` |  | `SgGraph` | `string relativePath` | 48 |
| `VfxGraph` |  | `VfxGraph` | `string relativePath` | 54 |
| `SharedSubGraph` |  | `string` | `string name` | 60 |
| `BeginBuilder` |  | `void` | — | 93 |
| `EndBuilder` |  | `void` | `string builderName` | 100 |

**Propiedades:** `Log`, `Ledger`, `AllGraphs`

## `Assets/E_VFX/Final/Editor/Capture/GraphShots.cs`

**Tipos:** `class GraphShots`, `class Shot`, `class GraphShotSession`, `enum State`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Group` |  | `string` | `int index` | 36 |
| `Plan` | static | `List<Shot>` | `PipelinePaths paths` | 43 |
| `WritePending` | static | `string` | `string outputFolder, IReadOnlyList<Shot> plan, ILog log` | 72 |
| `Start` |  | `void` | — | 145 |

**Propiedades:** `Complete`, `Properties`

## `Assets/E_VFX/Final/Editor/Catalog/GraphValidator.cs`

**Tipos:** `class GraphMetrics`, `interface IGraphInspector`, `class DslGraphInspector`, `class PropertyNaming`, `class NodeNames`, `class GraphValidationResult`, `class GraphsReport`, `class GraphValidator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Inspect` |  | `GraphMetrics` | `string assetPath` | 58 |
| `Check` | static | `string` | `string name` | 221 |
| `CheckReference` | static | `string` | `string reference` | 244 |
| `CheckDisplay` | static | `string` | `string display` | 254 |
| `Normalize` | static | `string` | `string nodeType` | 297 |
| `ContainsAny` | static | `bool` | `IEnumerable<string> nodeTypes, HashSet<string> normalizedNames, out st` | 320 |
| `Find` |  | `GraphMetrics` | `string assetPath` | 354 |
| `KindOf` | static | `string` | `string path` | 395 |
| `FindGraphs` | static | `List<string>` | `PipelinePaths paths` | 408 |
| `Run` | static | `GraphValidationResult` | `PipelinePaths paths, IGraphInspector inspector, string reportsDirector` | 439 |
| `Evaluate` | static | `void` | `GraphMetrics metrics` | 476 |
| `FileNameOk` | static | `bool` | `string path, string kind` | 536 |

**Propiedades:** `Errors`, `Faults`, `CompileErrors`, `ReportPath`, `Passed`

## `Assets/Editor/HeadlessBuilder.cs`

**Tipos:** `class HeadlessBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResolveBuildPath` | static | `string` | — | 16 |
| `SetBuildPath` | static | `void` | `string path` | 23 |
| `BuildWebGL` | static | `void` | — | 30 |
| `BuildWebGLDesdeEditor` | static | `string` | — | 50 |

## `Assets/_Project/Scripts/Editor/HeadlessTestRunner.Camaras.cs`

**Tipos:** `class HeadlessTestRunner`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CamarasSospechosasEnEscenas` | static | `List<string>` | `out int escenasRevisadas, IEnumerable<string> escenas = null` | 14 |

## `Assets/_Project/Scripts/Editor/HeadlessTestRunner.Fase23.cs`

**Tipos:** `class HeadlessTestRunner`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RunPhase23` | static | `void` | `SP.Player.PlayerInputDriver inputDriver, SP.Vehicles.Vehicle vehicle, ` | 10 |

## `Assets/_Project/Scripts/Editor/HeadlessTestRunner.MenuAjustes.cs`

**Tipos:** `class HeadlessTestRunner`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildPauseUIParaMenu` | static | `void` | `Transform canvasParent` | 9 |

## `Assets/_Project/Scripts/Editor/HeadlessTestRunner.cs`

**Tipos:** `class HeadlessTestRunner`, `struct BenchResult`, `struct StressResult`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RunAll` | static | `void` | — | 211 |
| `RunManyHeadless` | static | `void` | — | 323 |
| `RunMany` | static | `void` | `int iterations` | 325 |
| `RunPerformanceBenchmarks` | static | `void` | — | 393 |
| `RunEquivalenceCheck` | static | `void` | — | 536 |
| `RunStressScenarios` | static | `void` | — | 662 |
| `BuildDemoScene` | static | `void` | — | 749 |

**Propiedades:** `LastBenchmarkCsv`, `LastEquivalenceMismatches`, `LastProjectileMs`, `FailedCheckCount`, `FailedCheckMessages`

## `Assets/Editor/HeliFix.cs`

**Tipos:** `class HeliFix`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Fix` | static | `void` | — | 4 |

## `Assets/_Project/Scripts/Editor/LevelBlockoutBuilder.cs`

**Tipos:** `class LevelBlockoutBuilder`, `struct Bloque`, `struct Ronda`, `struct DatosTanque`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TerrenoPrincipal` | static | `Terrain` | — | 53 |
| `Construir` | static | `void` | — | 283 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg0102_Mannequin.cs`

**Tipos:** `class Lg0102_Mannequin`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `void` | `IAssetBuildContext context, StationBuilder station, string code, strin` | 24 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg01_MarcadorImpactoAssets.cs`

**Tipos:** `class Lg01_MarcadorImpactoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 40 |
| `StationInstallers` | static | `InstallerAsset[]` | `IAssetBuildContext context, InstallerAsset effectInstaller` | 71 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg01_MarcadorImpactoGraphs.cs`

**Tipos:** `class Lg01_MarcadorImpactoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 25 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg02_DestelloCabezaAssets.cs`

**Tipos:** `class Lg02_DestelloCabezaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 35 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg02_DestelloCabezaGraphs.cs`

**Tipos:** `class Lg02_DestelloCabezaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 32 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg03_BajaConfirmadaAssets.cs`

**Tipos:** `class Lg03_BajaConfirmadaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 40 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg03_BajaConfirmadaGraphs.cs`

**Tipos:** `class Lg03_BajaConfirmadaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 35 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Lg04_RachaBajasAssets.cs`

**Tipos:** `class Lg04_RachaBajasAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 35 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg04_RachaBajasGraphs.cs`

**Tipos:** `class Lg04_RachaBajasGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 33 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg05_MultibajaAssets.cs`

**Tipos:** `class Lg05_MultibajaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 36 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg05_MultibajaGraphs.cs`

**Tipos:** `class Lg05_MultibajaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 32 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Lg06_ObjetivoCumplidoAssets.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 42 |
| `BuildViewObject` | static | `GameObject` | `Lg06_ObjetivoCumplidoViewConfig config, Mesh column, Mesh ring, Materi` | 120 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg06_ObjetivoCumplidoGraphs.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 33 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Lg07_RecogerItemAssets.cs`

**Tipos:** `class Lg07_RecogerItemAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 36 |
| `SetupMaterial` | static | `void` | `Material m` | 119 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg07_RecogerItemGraphs.cs`

**Tipos:** `class Lg07_RecogerItemGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 25 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg08_MisionCumplidaAssets.cs`

**Tipos:** `class Lg08_MisionCumplidaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 50 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg08_MisionCumplidaGraphs.cs`

**Tipos:** `class Lg08_MisionCumplidaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 35 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Lg09_MedallaLogroAssets.cs`

**Tipos:** `class Lg09_MedallaLogroAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 41 |
| `SetupMaterial` | static | `void` | `Material m` | 98 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg09_MedallaLogroGraphs.cs`

**Tipos:** `class Lg09_MedallaLogroGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 28 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg10_VictoriaAssets.cs`

**Tipos:** `class Lg10_VictoriaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 50 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/F2/Lg10_VictoriaGraphs.cs`

**Tipos:** `class Lg10_VictoriaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 51 |

**Propiedades:** `EffectCode`

## `Assets/_Project/Scripts/Editor/LimpiadorDeMallasKit.cs`

**Tipos:** `class LimpiadorDeMallasKit`, `struct Quad`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LimpiarTodas` | static | `string` | — | 28 |
| `Limpiar` | static | `string` | `string nombre` | 38 |

## `Assets/_Project/Scripts/Editor/LimpiezaDeNivel.cs`

**Tipos:** `class LimpiezaDeNivel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `InspeccionarBarricadas` | static | `string` | — | 92 |
| `QuitarBarricadasDeLaRuta` | static | `string` | — | 105 |
| `InspeccionarFuente` | static | `string` | — | 123 |
| `CentrarFuente` | static | `string` | — | 153 |

## `Assets/_Project/Scripts/Editor/LimpiezaDePlazaD2.cs`

**Tipos:** `class LimpiezaDePlazaD2`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Categoria` | static | `string` | `Transform t` | 21 |
| `Recuento` | static | `SortedDictionary<string, int>` | — | 67 |
| `GenericosActivos` | static | `int` | — | 79 |
| `TotalObstaculosDeLaPlaza` | static | `int` | — | 82 |
| `Limpiar` | static | `int` | `List<string> detalle = null` | 85 |
| `Tabla` | static | `string` | `SortedDictionary<string, int> r` | 108 |

## `Assets/_Project/Scripts/Editor/LoadingSceneBuilder.cs`

**Tipos:** `class LoadingSceneBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildLoadingScene` | static | `void` | — | 25 |
| `RegisterInBuildSettings` | static | `void` | — | 176 |

## `Assets/E_VFX/Final/Editor/Showcase/LogroCatalogSource.cs`

**Tipos:** `class LogroCatalogSource`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Load` | static | `SeedSet` | `string seedsDirectory` | 18 |

## `Assets/E_VFX/Final/Editor/Showcase/LogroStationRegistry.cs`

**Tipos:** `enum LogroStationState`, `class LogroStationRecord`, `class LogroStationRegistry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Classify` | static | `LogroStationState` | `bool hasStationPrefab, bool hasOwnScenario, bool backupScriptExists` | 63 |
| `GridMatchesContract` | static | `bool` | `int number, int row, int column` | 79 |
| `OwnScenarioPath` | static | `string` | `EffectDefinition definition` | 86 |
| `BackupScenarioPath` | static | `string` | `EffectDefinition definition` | 92 |
| `LogroDefinitions` | static | `List<EffectDefinition>` | `EffectCatalog catalog` | 98 |
| `Read` | static | `List<LogroStationRecord>` | `EffectCatalog catalog` | 121 |
| `BackupScenarioFor` | static | `ScenarioAsset` | `EffectDefinition definition, ILog log` | 155 |
| `Describe` | static | `string` | `IReadOnlyList<LogroStationRecord> records` | 183 |
| `Audit` | static | `void` | `EffectCatalog catalog, ILog log` | 205 |

## `Assets/_Project/Scripts/Editor/MapaDestruible.cs`

**Tipos:** `class MapaDestruible`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Menu` | static | `void` | — | 25 |
| `Categoria` | static | `string` | `Collider c, string estado, string motivo` | 29 |
| `Capturar` | static | `string` | `string png, float cx, float cz, float mitad, int px, float yCam, float` | 98 |
| `ExportarTodo` | static | `string` | `string dir` | 124 |

## `Assets/_Project/Scripts/Editor/MapasDeCarga.cs`

**Tipos:** `class MapasDeCarga`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RutaPng` | static | `string` | `string escena` | 22 |
| `RutaJson` | static | `string` | `string escena` | 23 |
| `GenerarGameplayMenu` | static | `void` | — | 26 |
| `GenerarOperacionMenu` | static | `void` | — | 29 |
| `Generar` | static | `string` | `string escena` | 32 |

## `Assets/_Project/Scripts/Editor/MedidorDeFases.cs`

**Tipos:** `class MedidorDeFases`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Materiales` | static | `string` | — | 28 |
| `Origenes` | static | `string` | `bool encender` | 50 |
| `InformeOrigenes` | static | `string` | `int top = 25` | 57 |
| `Iniciar` | static | `string` | `string nombre` | 68 |
| `Cerrar` | static | `string` | — | 114 |
| `Entorno` | static | `string` | — | 133 |

## `Assets/_Project/Scripts/Editor/MemoriaDelEditor.cs`

**Tipos:** `class MemoriaDelEditor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LiberarYMedir` | static | `string` | — | 57 |
| `BarrerRenderTexturesSueltas` | static | `int` | — | 68 |
| `Liberar` | static | `void` | — | 92 |
| `BarrerTexturasHuerfanas` | static | `int` | — | 102 |

## `Assets/_Project/Scripts/Editor/MenuSceneBuilder.cs`

**Tipos:** `class MenuSceneBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildMenuScene` | static | `void` | — | 20 |
| `RegisterScenesInBuildSettings` | static | `void` | — | 186 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/MeshForge.Props.cs`

**Tipos:** `class MeshForge`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TildeOutline` | static | `List<Vec2d>` | — | 73 |
| `CruzOutline` | static | `List<Vec2d>` | — | 80 |
| `GuionOutline` | static | `List<Vec2d>` | — | 93 |
| `CraterHeight` | static | `double` | `double r` | 206 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/MeshForge.Shards.cs`

**Tipos:** `class WallPiece`, `class MeshForge`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GlassShardPolygons` | static | `List<List<Vec2d>>` | — | 52 |
| `WallPieces` | static | `IReadOnlyList<WallPiece>` | — | 102 |
| `WallPiecesJson` | static | `string` | — | 213 |
| `ConcreteChunk` | static | `ConvexPolyhedron` | `int variant` | 265 |
| `WoodSplinter` | static | `ConvexPolyhedron` | — | 275 |
| `MetalShard` | static | `ConvexPolyhedron` | — | 316 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/MeshForge.Unity.cs`

**Tipos:** `class MeshForge`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `Mesh` | `string name` | 12 |
| `Fill` | static | `void` | `Mesh mesh, RawMesh raw` | 20 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/MeshForge.Vegetation.cs`

**Tipos:** `class MeshForge`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TerrainHeight` | static | `double` | `double x, double z` | 32 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/MeshForge.cs`

**Tipos:** `class MeshNames`, `class MeshForge`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AllNames` | static | `IReadOnlyList<string>` | — | 57 |
| `BuildRaw` | static | `RawMesh` | `string name` | 87 |
| `BuildAll` | static | `List<RawMesh>` | — | 145 |

## `Assets/_Project/Scripts/Editor/MinimapIconBakePipeline.cs`

**Tipos:** `class MinimapIconBakePipeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Hornear` | static | `void` | — | 28 |

## `Assets/_Project/Scripts/Editor/MisionBuilder.cs`

**Tipos:** `class MisionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 17 |

## `Assets/_Project/Scripts/Editor/MissionFlowTestRunner.cs`

**Tipos:** `class MissionFlowTestRunner`, `class MissionFlowTestBehaviour`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ProbarFlujoCompleto` | static | `void` | — | 28 |

## `Assets/E_VFX/Final/Editor/Pipeline/ModelInstallerAssets.cs`

**Tipos:** `class ModelInstallerAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ModelPath` | static | `string` | `PipelinePaths paths, Type type` | 21 |
| `SharedPath` | static | `string` | `PipelinePaths paths, Type type` | 26 |
| `ModelInstallerTypes` | static | `List<Type>` | — | 32 |
| `SharedInstallerTypes` | static | `List<Type>` | — | 52 |
| `IsSharedInstaller` | static | `bool` | `Type type` | 67 |
| `BuildAll` | static | `void` | `PipelinePaths paths, ILog log, StepEntry step` | 80 |

## `Assets/_Project/Scripts/Editor/MonedaMunicionBuilder.cs`

**Tipos:** `class MonedaMunicionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 18 |

## `Assets/Editor/NavMeshSetupPipeline.cs`

**Tipos:** `class NavMeshSetupPipeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RunFullSetup` | static | `void` | — | 13 |
| `SetupSoldierPrefabs` | static | `void` | — | 28 |
| `BakeScene` | static | `void` | `string scenePath` | 70 |

## `Assets/_Project/Scripts/Editor/NightLightingBuilder.cs`

**Tipos:** `class NightLightingBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PonerDeNoche` | static | `void` | — | 28 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Ambiente.cs`

**Tipos:** `class OperacionBuilder`, `class MallaGen`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tri` |  | `void` | `Vector3 a, Vector3 b, Vector3 c, Vector3 centro, bool dosCaras = false` | 45 |
| `Quad` |  | `void` | `Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 centro, bool dosCa` | 53 |
| `Tubo` |  | `void` | `Vector3 p0, Vector3 p1, float r0, float r1, int lados` | 59 |
| `Crear` |  | `Mesh` | `string nombre` | 75 |
| `Ambiente` | static | `void` | `Transform op, Transform[] ruta` | 260 |

**Propiedades:** `ResumenAmbiente`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Arte.cs`

**Tipos:** `class OperacionBuilder`, `struct EspecDeTextura`, `class CeldaTrim`, `class MapaTrim`, `class RuidoT`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Octava` |  | `float` | `int o, float u, float v, int estirarU = 1, int estirarV = 1` | 198 |
| `Fbm` |  | `float` | `float u, float v` | 207 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.ArteNiveles.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ArteExtraNivelEscenaAbierta` | static | `string` | — | 15 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Caminos.cs`

**Tipos:** `class OperacionBuilder`, `struct Callejon`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConstruirCaminos` | static | `string` | — | 319 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Caminos2.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConstruirCaminos2` | static | `string` | — | 103 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Casas.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RepararCasasSinCuerpoEscenaAbierta` | static | `string` | — | 14 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.CierreCiudad.cs`

**Tipos:** `class OperacionBuilder`

**Propiedades:** `EdificiosDeCierre`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Ciudad.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AmpliarCiudadEnEscena` | static | `void` | — | 34 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.CiudadDeCubos.cs`

**Tipos:** `class OperacionBuilder`, `class OcupacionCc`, `class MallaCc`, `class RegionesCc`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Rect` |  | `void` | `float x0, float z0, float x1, float z1, float margen` | 42 |
| `Disco` |  | `void` | `float x, float z, float radio` | 47 |
| `Segmento` |  | `void` | `Vector2 p, Vector2 q, float radio` | 57 |
| `Libre` |  | `bool` | `float x0, float z0, float x1, float z1` | 63 |
| `Ocupadas` |  | `int` | — | 69 |
| `OcuparFuera` |  | `void` | `float x0, float z0, float x1, float z1` | 71 |
| `Quad` |  | `void` | `Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal` | 158 |
| `Plano` |  | `void` | `float x, float y, float z, float w, float d, float yaw` | 167 |
| `Caja` |  | `void` | `float x, float y0, float z, float sx, float sy, float sz, float yaw` | 174 |
| `Construir` |  | `Mesh` | `string nombre` | 185 |
| `De` |  | `MallaCc` | `float x, float z, string mat` | 198 |
| `ReconstruirCiudadDeCubos` | static | `void` | — | 266 |
| `CiudadDeCubos` | static | `void` | `Transform padre` | 277 |

**Propiedades:** `ResumenCiudadDeCubos`, `EdificiosDeCubos`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.CiudadIntegral.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConstruirCiudadIntegral` | static | `string` | — | 265 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Correcciones.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CorregirCoberturasEscenaAbierta` | static | `string` | — | 17 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Cuartel.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SombraDeReflector` | static | `void` | `Light luz` | 413 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Decals.cs`

**Tipos:** `class OperacionBuilder`

**Propiedades:** `ResumenDecals`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Decorado.cs`

**Tipos:** `class OperacionBuilder`

**Propiedades:** `ResumenDecorado`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.DistribuirElementos.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DistribuirElementosEnSectores` | static | `string` | `bool simular = false` | 68 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.EmpaquetarSueltos.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EmpaquetarSueltosDeSectores` | static | `string` | — | 37 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.EntornoPorEscenas.cs`

**Tipos:** `class OperacionBuilder`, `class StringBuilderLite`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RutaEscenaDeSector` | static | `string` | `string sector` | 18 |
| `SepararEntornoEnEscenas` | static | `string` | — | 69 |
| `AbrirOperacionCompleta` | static | `string` | — | 123 |
| `AislarSector` | static | `string` | `string sector` | 132 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Fusion.cs`

**Tipos:** `class OperacionBuilder`, `struct ClaveFusion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FusionarMallas` | static | `string` | `Transform raiz, float celda = 40f` | 28 |
| `FusionarMallasEscenaAbierta` | static | `string` | — | 132 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.FusionOrden.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SectorDelEntorno` | static | `string` | `Vector3 p` | 34 |
| `OrdenarFusionadosEscenaAbierta` | static | `string` | — | 139 |
| `BarridoDeEstaticosEscenaAbierta` | static | `string` | — | 241 |
| `ReordenarEntornoPorSectorEscenaAbierta` | static | `string` | — | 304 |
| `OrdenarEntornoEscenaAbierta` | static | `string` | — | 350 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.HeroAssets.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `HeroAssetsEscenaAbierta` | static | `string` | — | 47 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.LoteA1214.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CorregirLoteA1214EscenaAbierta` | static | `string` | `bool soloInforme = false` | 20 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Mando.cs`

**Tipos:** `class OperacionBuilder`

**Propiedades:** `SacosDeMando`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Mansion.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LimitesAltosDeAzotea` | static | `void` | `Transform casco, float yParapeto` | 236 |
| `ConstruirMansion` | static | `string` | — | 430 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.PlazaUnica.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PlazaUnicaEscenaAbierta` | static | `string` | — | 15 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.PortonBlindado.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PortonBlindadoEscenaAbierta` | static | `string` | — | 28 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.PortonCuartel.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PortonCuartelEscenaAbierta` | static | `string` | — | 18 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Prestigio.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConstruirPrestigio` | static | `string` | — | 118 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.PulidoFinal.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PulidoFinalEscenaAbierta` | static | `string` | — | 60 |

**Propiedades:** `PulidoFinalObjetos`

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Rendimiento.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MarcarEstaticos` | static | `int` | `Transform raiz` | 14 |
| `MarcarEstaticosEscenaAbierta` | static | `string` | — | 48 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Retoque.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RetocarEscenaAbierta` | static | `string` | — | 19 |
| `SombrasDeFarolesEscenaAbierta` | static | `string` | — | 36 |
| `HornearNavMeshEscenaAbierta` | static | `void` | — | 55 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Ronda13.cs`

**Tipos:** `class EscenasR13`, `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RutaSector` | static | `string` | `string sector` | 29 |
| `EstaAbierta` | static | `bool` | `string path` | 31 |
| `Sector` | static | `Scene` | `string sector` | 41 |
| `Base` | static | `Scene` | — | 42 |
| `Asegurar` | static | `bool` | `StringBuilder sb, bool soloInforme` | 45 |
| `Todos` | static | `List<Transform>` | — | 59 |
| `DeEscena` | static | `List<Transform>` | `Scene sc` | 71 |
| `Ruta` | static | `string` | `Transform t` | 79 |
| `P` | static | `string` | `Vector3 v` | 87 |
| `GrupoNuevo` | static | `Transform` | `Scene sc, string nombre` | 90 |
| `Sucia` | static | `void` | `Scene sc` | 98 |
| `Tocar` | static | `void` | `Object o` | 101 |
| `Hijo` | static | `Transform` | `Transform padre, string nombre` | 108 |
| `Guardar` | static | `void` | `StringBuilder sb` | 115 |
| `Respaldar` | static | `void` | `string assetPath` | 123 |
| `EditarPrefab` | static | `bool` | `string assetPath, System.Action<GameObject> cambio, StringBuilder sb` | 135 |
| `AsegurarCarpetaGenerada` | static | `void` | — | 150 |
| `Cerrar` | static | `string` | `StringBuilder sb, string archivo` | 157 |
| `QuitarBarrerasHuerfanasEscenaAbierta` | static | `string` | `bool soloInforme = false` | 177 |
| `SinCamionNiGasolinaEscenaAbierta` | static | `string` | `bool soloInforme = false, bool apagarCamion3 = false` | 233 |
| `PatioSinCuadroGrisEscenaAbierta` | static | `string` | `bool soloInforme = false` | 326 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.SalaCubierta.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SalaCubiertaEscenaAbierta` | static | `string` | — | 36 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.SalidaNorte.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PortonSalidaNorteEscenaAbierta` | static | `string` | — | 18 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.Servidores.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ServidoresMenu` | static | `void` | — | 16 |
| `ServidoresEscenaAbierta` | static | `string` | — | 18 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.TerminalDeMando.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TerminalDeMandoEscenaAbierta` | static | `string` | — | 27 |

## `Assets/_Project/Scripts/Editor/OperacionBuilder.cs`

**Tipos:** `class OperacionBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 301 |

## `Assets/_Project/Scripts/Editor/OperacionPrueba.cs`

**Tipos:** `class OperacionPrueba`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Arrancar` | static | `string` | `int objetivo, int puesto = 1, int subfase = 0` | 37 |
| `Resumen` | static | `string` | — | 56 |
| `Recorrer` | static | `void` | `float segundosPorObjetivo = 4f` | 75 |

**Propiedades:** `Corriendo`, `Informe`, `Progreso`

## `Assets/_Project/Scripts/Editor/PerfExplosiones.cs`

**Tipos:** `class PerfExplosiones`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `string etiqueta, int explosionesPorRafaga = 5, int cantidadDeRafagas =` | 26 |
| `Banco` | static | `string` | `string etiqueta, bool legacy` | 119 |
| `Banco` | static | `string` | `string etiqueta, string modo` | 122 |

**Propiedades:** `Estado`

## `Assets/_Project/Scripts/Editor/PerfFrames.cs`

**Tipos:** `class PerfFrames`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Capturar` | static | `string` | — | 15 |
| `Analizar` | static | `string` | `float umbralMs = 300f, int maxFrames = 3` | 26 |
| `Resumen` | static | `string` | `float minMs = 1.5f, string filtro = null` | 49 |

## `Assets/_Project/Scripts/Editor/PerfSpikes.cs`

**Tipos:** `class PerfSpikes`, `class Marcador`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | — | 30 |
| `Detener` | static | `string` | — | 96 |

**Propiedades:** `Corriendo`

## `Assets/_Project/Scripts/Editor/PesadoAnimacion.cs`

**Tipos:** `class PesadoAnimacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generar` | static | `void` | — | 44 |

## `Assets/_Project/Scripts/Editor/PesadoArteBuilder.cs`

**Tipos:** `class PesadoArteBuilder`, `class Acum`, `enum Zona`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Caja` | static | `void` | `Acum a, Vector3 centro, Vector3 tam, Quaternion rot, int celda, int hu` | 45 |
| `Cilindro` | static | `void` | `Acum a, Vector3 centro, float radio, float largo, Quaternion rot, int ` | 63 |
| `ArmarCuerpo` | static | `void` | `List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int>` | 114 |
| `GenerarMinigun` | static | `void` | — | 243 |
| `GenerarTodo` | static | `void` | — | 295 |

## `Assets/_Project/Scripts/Editor/PielSoldadoAnalisis.cs`

**Tipos:** `class PielSoldadoAnalisis`, `enum Cadena`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NombresDeHueso` | static | `string[]` | — | 19 |
| `CadenaDe` | static | `Cadena` | `string hueso` | 29 |
| `EsAntebrazoOMano` | static | `bool` | `string hueso` | 41 |
| `EsCadera` | static | `bool` | `string hueso` | 42 |
| `CarasMezcladas` | static | `int` | `Mesh m, string[] n, out List<int> vertices` | 72 |
| `Sanear` | static | `int` | `Mesh m, string[] n` | 105 |
| `Diagnostico` | static | `string` | `string nombreMalla` | 226 |
| `Islas` | static | `List<List<int>>` | `Mesh m` | 250 |

## `Assets/_Project/Scripts/Editor/PlaymodeCleanup.cs`

**Tipos:** `class PlaymodeCleanup`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BarrerMaterialesHuerfanos` | static | `int` | — | 88 |
| `BarrerHuerfanos` | static | `void` | — | 112 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Pp01_ShockExplosionAssets.cs`

**Tipos:** `class Pp01_ShockExplosionAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 35 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Pp01_ShockExplosionGraphs.cs`

**Tipos:** `class Pp01_ShockExplosionGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 19 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Pp02_AtmosferaGuerraAssets.cs`

**Tipos:** `class Pp02_AtmosferaGuerraAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 36 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Pp02_AtmosferaGuerraGraphs.cs`

**Tipos:** `class Pp02_AtmosferaGuerraGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 39 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Pp03_VinetaDanoAssets.cs`

**Tipos:** `class Pp03_VinetaDanoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 29 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Pp03_VinetaDanoGraphs.cs`

**Tipos:** `class Pp03_VinetaDanoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 32 |

**Propiedades:** `EffectCode`

## `Assets/_Project/Scripts/Editor/PrimerFramePreview.cs`

**Tipos:** `class PrimerFramePreview`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `void` | — | 29 |
| `InicializarUiInferior` | static | `void` | — | 115 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ps01_ExplosionBombardeoAssets.cs`

**Tipos:** `class Ps01_ExplosionBombardeoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 48 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ps01_ExplosionBombardeoGraphs.cs`

**Tipos:** `class Ps01_ExplosionBombardeoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 26 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ps02_EscombrosAssets.cs`

**Tipos:** `class Ps02_EscombrosAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 34 |
| `MeshFor` | static | `string` | `SurfaceKind family` | 77 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ps02_EscombrosGraphs.cs`

**Tipos:** `class Ps02_EscombrosGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 41 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ps03_FuegoChispasAssets.cs`

**Tipos:** `class Ps03_FuegoChispasAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 41 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ps03_FuegoChispasGraphs.cs`

**Tipos:** `class Ps03_FuegoChispasGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/Ps04_SalpicaduraSangreAssets.cs`

**Tipos:** `class Ps04_SalpicaduraSangreAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 37 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/Ps04_SalpicaduraSangreGraphs.cs`

**Tipos:** `class Ps04_SalpicaduraSangreGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 21 |

**Propiedades:** `EffectCode`

## `Assets/_Project/Scripts/Editor/PulidoNivel2Nov11.cs`

**Tipos:** `class PulidoNivel2Nov11`, `struct Clave`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `string` | — | 28 |
| `Equals` |  | `bool` | `Clave o` | 48 |
| `Equals` |  | `bool` | `object o` | 49 |
| `GetHashCode` |  | `int` | — | 50 |

## `Assets/_Project/Scripts/Editor/PulidoNivel2R13.cs`

**Tipos:** `class PulidoNivel2R13`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EscenaAbierta` | static | `string` | `bool soloInforme = true, bool corregirColliders = false, bool corregir` | 35 |

## `Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs`

**Tipos:** `class ReadmeEditor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnInspectorGUI` |  | `void` | — | 123 |

## `Assets/E_VFX/Final/Editor/Rendering/RendererDataBuilder.cs`

**Tipos:** `class RendererDataBuilder`, `class FeatureSpec`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ExpectedFeatureNames` | static | `string[]` | — | 60 |
| `ExpectedFeatureTypes` | static | `Type[]` | — | 66 |
| `SsaoFeatureType` | static | `Type` | — | 81 |
| `Build` | static | `UniversalRendererData` | `ILog log` | 92 |
| `Build` | static | `UniversalRendererData` | `ILog log, string assetPath, string materialsFolder` | 98 |
| `DecalTechniqueOf` | static | `int` | `ScriptableRendererFeature feature` | 162 |
| `DecalFeatureType` | static | `Type` | — | 175 |

## `Assets/_Project/Scripts/Editor/RespaldoDeEscenas.cs`

**Tipos:** `class RespaldoDeEscenas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Respaldar` | static | `string` | `string rutaAsset` | 26 |

**Propiedades:** `Carpeta`

## `Assets/_Project/Scripts/Editor/RosterUiPipeline.cs`

**Tipos:** `class RosterUiPipeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Migrar` | static | `void` | — | 30 |
| `SimplificarConIconos` | static | `void` | — | 103 |

## `Assets/_Project/Scripts/Editor/RutasDelNivel.cs`

**Tipos:** `enum TipoDeRuta`, `struct RutaDelNivel`, `class RutasDelNivel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Muestrear` |  | `void` | `float d, out Vector2 punto, out Vector2 tangente` | 36 |
| `DistanciaABorde` | static | `float` | `float x, float z, out int indice` | 97 |
| `DistanciaABorde` | static | `float` | `float x, float z` | 114 |
| `DistanciaABorde` | static | `float` | `float x, float z, TipoDeRuta tipo` | 117 |
| `DistSegmento` | static | `float` | `Vector2 p, Vector2 a, Vector2 b` | 130 |

**Propiedades:** `Largo`

## `Assets/E_VFX/Final/Editor/Catalog/SeedImporter.cs`

**Tipos:** `class SeedDto`, `class SeedChecksDto`, `class SeedStationDto`, `class SeedCaptureDto`, `class SeedSet`, `class SeedImporter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Find` |  | `SeedDto` | `string code` | 91 |
| `Describe` |  | `string` | — | 124 |
| `LoadDirectory` | static | `SeedSet` | `string directory` | 154 |
| `LoadCatalogV2` | static | `SeedSet` | `string seedsDirectory` | 173 |
| `Parse` | static | `SeedDto` | `string json, string sourceName, SeedSet set` | 245 |
| `Validate` | static | `void` | `SeedDto seed, List<string> errors` | 275 |
| `Apply` | static | `void` | `SeedDto seed, EffectDefinition definition` | 344 |
| `ApplyV2` | static | `void` | `SeedDto seed, EffectDefinition definition` | 384 |
| `ToChecks` | static | `ConsignaChecks` | `SeedChecksDto dto` | 411 |

**Propiedades:** `Seeds`, `Errors`, `Ok`

## `Assets/_Project/Scripts/Editor/SegmentarMuros.cs`

**Tipos:** `class SegmentarMuros`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Menu` | static | `void` | — | 20 |
| `Aplicar` | static | `string` | — | 28 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/Sg.cs`

**Tipos:** `class Sg`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NewGraph` | static | `SgGraph` | `string assetPath, SgTarget target` | 10 |
| `NewSubGraph` | static | `SgGraph` | `string assetPath` | 18 |
| `Inspect` | static | `SgReport` | `string assetPath` | 25 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgGraph.cs`

**Tipos:** `class SgGraph`, `class Scope`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Float` |  | `SgProperty` | `string displayName, string reference, float value` | 106 |
| `Range` |  | `SgProperty` | `string displayName, string reference, float value, float min, float ma` | 113 |
| `Color` |  | `SgProperty` | `string displayName, string reference, Color value, bool hdr` | 120 |
| `Vector` |  | `SgProperty` | `string displayName, string reference, Vector4 value` | 127 |
| `Texture` |  | `SgProperty` | `string displayName, string reference, Texture2D value` | 134 |
| `MainTexture` |  | `SgProperty` | `string displayName, string reference, Texture2D value` | 146 |
| `NormalMap` |  | `SgProperty` | `string displayName, string reference` | 159 |
| `Boolean` |  | `SgProperty` | `string displayName, string reference, bool value` | 166 |
| `Global` |  | `SgProperty` | `string reference, SgType type` | 174 |
| `Global` |  | `SgProperty` | `string displayName, string reference, SgType type` | 180 |
| `Category` |  | `IDisposable` | `string name` | 211 |
| `Group` |  | `IDisposable` | `string numberedTitle` | 227 |
| `Sticky` |  | `void` | `string title, string body` | 243 |
| `Node` |  | `SgNode` | `string nodeType` | 255 |
| `SubGraph` |  | `SgPort` | `string assetPath, params (string input, SgPort value` | 281 |
| `SubGraphNode` |  | `SgNode` | `string assetPath, params (string input, SgPort value` | 287 |
| `Constant` |  | `SgPort` | `float value` | 308 |
| `Constant` |  | `SgPort` | `Vector4 value` | 311 |
| `Connect` |  | `void` | `SgPort from, SgNode to, string inputName` | 314 |
| `Output` |  | `void` | `string name, SgPort value` | 374 |
| `Output` |  | `void` | `string name, SgPort value, SgType type` | 380 |
| `Save` |  | `SgReport` | — | 419 |
| `Dispose` |  | `void` | — | 465 |

**Propiedades:** `Vertex`, `Fragment`, `Path`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgNaming.cs`

**Tipos:** `class SgNaming`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CheckDisplayName` | static | `string` | `string name` | 33 |
| `CheckExposedReference` | static | `string` | `string reference` | 43 |
| `CheckGlobalReference` | static | `string` | `string reference` | 53 |
| `CheckOutputName` | static | `string` | `string name` | 61 |
| `CheckGroupTitle` | static | `string` | `string title` | 71 |
| `DisplayFromReference` | static | `string` | `string reference` | 79 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgNode.cs`

**Tipos:** `class SgNode`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Out` |  | `SgPort` | `string outputName` | 29 |
| `Out` |  | `SgPort` | — | 38 |
| `In` |  | `SgNode` | `string inputName, SgPort value` | 47 |
| `In` |  | `SgNode` | `string inputName, float value` | 54 |
| `In` |  | `SgNode` | `string inputName, Vector4 value` | 61 |
| `Set` |  | `SgNode` | `string field, object value` | 71 |
| `ToString` |  | `string` | — | 89 |

**Propiedades:** `TypeName`, `DisplayName`, `InputNames`, `OutputNames`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgPort.cs`

**Tipos:** `class SgPort`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 37 |

**Propiedades:** `Node`, `IsConstant`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgProperty.cs`

**Tipos:** `class SgProperty`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 40 |

**Propiedades:** `Port`, `DisplayName`, `Reference`, `Exposed`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgReport.cs`

**Tipos:** `class SgReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToJson` |  | `string` | `bool pretty = true` | 50 |
| `ToString` |  | `string` | — | 52 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgStage.cs`

**Tipos:** `class SgStage`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Set` |  | `SgStage` | `string blockName, SgPort value` | 21 |
| `Position` |  | `SgStage` | `SgPort value` | 28 |
| `Normal` |  | `SgStage` | `SgPort value` | 31 |
| `Tangent` |  | `SgStage` | `SgPort value` | 32 |
| `BaseColor` |  | `SgStage` | `SgPort value` | 35 |
| `NormalTS` |  | `SgStage` | `SgPort value` | 36 |
| `Metallic` |  | `SgStage` | `SgPort value` | 37 |
| `Smoothness` |  | `SgStage` | `SgPort value` | 38 |
| `Emission` |  | `SgStage` | `SgPort value` | 39 |
| `Occlusion` |  | `SgStage` | `SgPort value` | 40 |
| `Alpha` |  | `SgStage` | `SgPort value` | 41 |
| `AlphaClipThreshold` |  | `SgStage` | `SgPort value` | 42 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgSurface.cs`

**Tipos:** `class SgSurface`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Opaque` |  | `SgSurface` | — | 23 |
| `Transparent` |  | `SgSurface` | `SgBlend blend` | 25 |
| `AlphaClip` |  | `SgSurface` | `bool on` | 27 |
| `TwoSided` |  | `SgSurface` | `bool on` | 29 |
| `ZTest` |  | `SgSurface` | `SgZTest test` | 31 |
| `ZWrite` |  | `SgSurface` | `SgZWrite write` | 33 |
| `CastShadows` |  | `SgSurface` | `bool on` | 35 |
| `ReceiveShadows` |  | `SgSurface` | `bool on` | 37 |
| `SupportVfxGraph` |  | `SgSurface` | `bool on` | 40 |
| `AllowMaterialOverride` |  | `SgSurface` | `bool on` | 50 |
| `DefaultDecalBlending` |  | `SgSurface` | `bool on` | 57 |
| `DefaultSsao` |  | `SgSurface` | `bool on` | 64 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/ShaderGraph/SgTarget.cs`

**Tipos:** `class SgTarget`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `UrpLit` | static | `SgTarget` | `Action<SgSurface> options` | 20 |
| `UrpUnlit` | static | `SgTarget` | `Action<SgSurface> options` | 28 |
| `UrpDecal` | static | `SgTarget` | — | 36 |
| `UrpDecal` | static | `SgTarget` | `bool affectsBaseColor, bool affectsNormal, bool affectsMaos, bool affe` | 42 |
| `UrpFullscreen` | static | `SgTarget` | `SgFullscreenBlend blend` | 53 |
| `Describe` |  | `string` | — | 66 |
| `ToString` |  | `string` | — | 80 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShEl01_OutlineAssets.cs`

**Tipos:** `class ShEl01_OutlineAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 34 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShEl01_OutlineGraphs.cs`

**Tipos:** `class ShEl01_OutlineGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 24 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShEl02_BrasasAssets.cs`

**Tipos:** `class ShEl02_BrasasAssets`, `struct Piece`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 58 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShEl02_BrasasGraphs.cs`

**Tipos:** `class ShEl02_BrasasGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 36 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShEl03_DisolucionAssets.cs`

**Tipos:** `class ShEl03_DisolucionAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 41 |
| `SetupSoldier` | static | `void` | `Material m` | 113 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShEl03_DisolucionGraphs.cs`

**Tipos:** `class ShEl03_DisolucionGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 30 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShEl04_DistorsionCalorAssets.cs`

**Tipos:** `class ShEl04_DistorsionCalorAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 52 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShEl04_DistorsionCalorGraphs.cs`

**Tipos:** `class ShEl04_DistorsionCalorGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 27 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShOp01_DegradacionAssets.cs`

**Tipos:** `class ShOp01_DegradacionAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 38 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShOp01_DegradacionGraphs.cs`

**Tipos:** `class ShOp01_DegradacionGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 25 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/SP/ShOp01_DegradacionSpGraphs.cs`

**Tipos:** `class ShOp01_DegradacionSpGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 38 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShOp02_TerrenoBosqueAssets.cs`

**Tipos:** `class ShOp02_TerrenoBosqueAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 52 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShOp02_TerrenoBosqueGraphs.cs`

**Tipos:** `class ShOp02_TerrenoBosqueGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 54 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShOp03_CarbonizacionAssets.cs`

**Tipos:** `class ShOp03_CarbonizacionAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 39 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShOp03_CarbonizacionGraphs.cs`

**Tipos:** `class ShOp03_CarbonizacionGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 26 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/SP/ShOp03_CarbonizacionSpGraphs.cs`

**Tipos:** `class ShOp03_CarbonizacionSpGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 33 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShOp04_SangreEscurridaAssets.cs`

**Tipos:** `class ShOp04_SangreEscurridaAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 50 |
| `SphereBehind` | static | `Vector3` | `Vector3 from, Vector3 impact, float radius` | 153 |
| `AddTargetsRecorded` | static | `int` | `StationBuilder station, GameObject viewRoot, GameObject target` | 163 |
| `BuildMannequin` | static | `GameObject` | `IAssetBuildContext context, StationBuilder station, string name, Mater` | 189 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShOp04_SangreEscurridaGraphs.cs`

**Tipos:** `class ShOp04_SangreEscurridaGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 43 |
| `EnsureCapaSangre` | static | `string` | `IGraphBuildContext context` | 53 |
| `BuildCapaSangre` | static | `string` | `IGraphBuildContext context` | 67 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShTr01_VegetacionVientoAssets.cs`

**Tipos:** `class ShTr01_VegetacionVientoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 59 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShTr01_VegetacionVientoGraphs.cs`

**Tipos:** `class ShTr01_VegetacionVientoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 19 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/GraphBuilders/SP/ShTr01_VegetacionVientoSpGraphs.cs`

**Tipos:** `class ShTr01_VegetacionVientoSpGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 31 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShTr02_VidrioRotoAssets.cs`

**Tipos:** `class ShTr02_VidrioRotoAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 37 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShTr02_VidrioRotoGraphs.cs`

**Tipos:** `class ShTr02_VidrioRotoGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShTr03_LlamasAssets.cs`

**Tipos:** `class ShTr03_LlamasAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 42 |

**Propiedades:** `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShTr03_LlamasGraphs.cs`

**Tipos:** `class ShTr03_LlamasGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 20 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Effects/ShTr04_CharcoSangreAssets.cs`

**Tipos:** `class ShTr04_CharcoSangreAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IAssetBuildContext context` | 42 |

**Propiedades:** `LyingRotationTowardsX`, `EffectCode`, `Order`

## `Assets/E_VFX/Final/Editor/GraphBuilders/Effects/ShTr04_CharcoSangreGraphs.cs`

**Tipos:** `class ShTr04_CharcoSangreGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 23 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/ShapeBuilders.cs`

**Tipos:** `class ShapeBuilders`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddSurface` | static | `void` | `RawMesh mesh, int nu, int nv, Func<int, int, RawVertex> sample, int su` | 16 |
| `AddGrid` | static | `void` | `RawMesh mesh, Vec3d origin, Vec3d du, Vec3d dv, int nu, int nv, Vec3d ` | 43 |
| `AddLathe` | static | `void` | `RawMesh mesh, IReadOnlyList<Vec2d> profile, int segments, double uRepe` | 58 |
| `CapsuleProfile` | static | `List<Vec2d>` | `double yBottom, double yTop, double rBottom, double rTop, int capSegme` | 105 |
| `AddEllipsoid` | static | `void` | `RawMesh mesh, Vec3d center, Vec3d radii, int segments, int rings, int ` | 127 |
| `AddRoundedBox` | static | `void` | `RawMesh mesh, Vec3d center, Vec3d half, double radius, int segments, i` | 152 |
| `AddExtrudedPolygon` | static | `void` | `RawMesh mesh, IReadOnlyList<Vec2d> poly, double zNear, double zFar, Fu` | 219 |
| `AddPolygonFan` | static | `int` | `RawMesh mesh, IReadOnlyList<Vec2d> poly, double z, Vec3d normal, Func<` | 270 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/SharedAssets.cs`

**Tipos:** `class SharedAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildAll` | static | `void` | `ILog log` | 23 |
| `LoadMesh` | static | `Mesh` | `string name` | 34 |
| `LoadAudio` | static | `AudioClip` | `string name` | 40 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/Shared/SharedBatch.cs`

**Tipos:** `class SharedBatch`, `class Report`, `class DebugLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Info` |  | `void` | `string message` | 40 |
| `Warn` |  | `void` | `string message` | 41 |
| `Error` |  | `void` | `string message` | 42 |
| `BuildSubGraphs` | static | `void` | — | 45 |
| `BuildParticleGraphs` | static | `void` | — | 71 |
| `BuildSample` | static | `SgReport` | — | 103 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/Shared/SharedParticleGraphs.cs`

**Tipos:** `class SharedParticleGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildAll` | static | `void` | `ILog log` | 24 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/Shared/SharedSubGraphs.cs`

**Tipos:** `class SharedSubGraphs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PathOf` | static | `string` | `string name` | 34 |
| `BuildAll` | static | `void` | `ILog log` | 44 |

## `Assets/E_VFX/Final/Editor/Showcase/ShowcaseRendererIndex.cs`

**Tipos:** `class ShowcaseRendererIndex`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resolve` | static | `int` | `ILog log` | 24 |
| `IndexOf` | static | `int` | `UniversalRenderPipelineAsset asset` | 45 |

## `Assets/E_VFX/Final/Editor/Showcase/ShowcaseSceneBuilder.cs`

**Tipos:** `class ShowcaseSceneBuilder`, `struct Placed`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `void` | `ILog log, EffectCatalog catalog` | 40 |

**Propiedades:** `Width`, `HalfDepth`

## `Assets/E_VFX/Final/Editor/Build/ShowcaseSmokeBuild.cs`

**Tipos:** `class ShowcaseSmokeBuild`, `class Result`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `Result` | `string outputFolder, string reportsDirectory, ILog log` | 75 |
| `IsAllowedOutput` | static | `bool` | `string outputFolder` | 214 |

**Propiedades:** `Succeeded`

## `Assets/_Project/Scripts/Editor/SkinTransfer.cs`

**Tipos:** `class SkinTransfer`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Generar` | static | `Mesh` | — | 40 |
| `Cargar` | static | `Mesh` | — | 244 |

## `Assets/_Project/Scripts/Editor/SoladoR13.cs`

**Tipos:** `class OperacionBuilder`, `struct CajaR13`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SoladoDePlazaR13` | static | `string` | — | 244 |
| `SoladoDePlazaR13EscenaAbierta` | static | `string` | `bool soloInforme = false` | 252 |

## `Assets/_Project/Scripts/Editor/SoldierPrefabPipeline.cs`

**Tipos:** `class SoldierPrefabPipeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CrearPrefabs` | static | `void` | — | 25 |

## `Assets/_Project/Scripts/Editor/SoldierVariantBuilder.cs`

**Tipos:** `class SoldierVariantBuilder`, `struct Pieza`, `class Variante`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GenerarTodas` | static | `void` | — | 64 |
| `GenerarSoloPesado` | static | `void` | — | 81 |

## `Assets/_Project/Scripts/Editor/SondaDeRendimiento.cs`

**Tipos:** `class SondaDeRendimiento`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | — | 19 |
| `Detener` | static | `string` | — | 27 |
| `Picos` | static | `string` | `int cuantos = 6, int porFrame = 10, int maxFrames = 400` | 34 |
| `Informe` | static | `string` | `int top = 30, int maxFrames = 300` | 71 |
| `Arbol` | static | `string` | `double minMs = 3, int cuantos = 2, int maxFrames = 400, int maxLineas ` | 118 |

## `Assets/E_VFX/Final/Integration/SP/Audio/Editor/SoundBankBuilder.cs`

**Tipos:** `class SoundBankBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildAll` | static | `void` | — | 24 |
| `Build` | static | `int` | `SoundBankProfile profile, string assetName` | 39 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpGameCopies.cs`

**Tipos:** `class SpGameCopies`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Material` |  | `Material` | `string sourcePath, string folder, Action<Material> apply` | 64 |
| `Prefab` |  | `GameObject` | `string sourcePath, string folder, Action<GameObject> extra = null` | 100 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/SP/SpGameSurface.cs`

**Tipos:** `class SpGameSurface`, `class Properties`, `class Sample`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Declare` | static | `Properties` | `SgGraph g, float defaultSmoothness` | 43 |
| `Read` | static | `Sample` | `SgGraph g, Properties p, string numberedTitle` | 64 |
| `ObjectPlanarCoords` | static | `SgPort` | `SgGraph g` | 94 |
| `ConnectAlpha` | static | `void` | `SgGraph g, Properties p, Sample s` | 107 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpLevelDataAssets.cs`

**Tipos:** `class SpLevelDataAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `WriteProfiles` | static | `LevelEffectProfile[]` | `SpNivelesReport report` | 16 |
| `LoadProfiles` | static | `LevelEffectProfile[]` | `SpNivelesReport report` | 34 |
| `EnsureSurfaceRules` | static | `SurfaceRuleSet` | `SpNivelesReport report` | 55 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpNivelesAssets.cs`

**Tipos:** `class SpNivelesAssets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnsureFolder` | static | `void` | `string folder` | 32 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpNivelesBuilder.cs`

**Tipos:** `class SpNivelesBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildAll` | static | `void` | — | 22 |
| `BuildAllWithFase1Graphs` | static | `void` | — | 28 |
| `WireSpRoot` | static | `void` | — | 34 |
| `Build` | static | `SpNivelesReport` | `bool fase1Fallback` | 46 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpNivelesReport.cs`

**Tipos:** `class SpNivelesReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Line` |  | `void` | `string text` | 38 |
| `Miss` |  | `void` | `string text` | 43 |
| `CountProfile` |  | `void` | — | 51 |
| `CountPrefab` |  | `void` | `bool matched` | 53 |
| `CountMaterial` |  | `void` | — | 59 |
| `Summary` |  | `string` | — | 61 |
| `Log` |  | `void` | — | 78 |

**Propiedades:** `Title`, `Lines`, `Missing`, `ProfilesWritten`, `PrefabsScanned`, `PrefabsMatched`, `MaterialsWritten`, `PairsWritten`

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpRootWiring.cs`

**Tipos:** `class SpRootWiring`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Wire` | static | `bool` | `SpNivelesReport report` | 24 |
| `SceneEntries` | static | `SpLevelSceneEntry[]` | `SpNivelesReport report` | 91 |
| `TargetedEntries` | static | `SpTargetedViewEntry[]` | `SpNivelesReport report` | 146 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpSwapMaterialFactory.cs`

**Tipos:** `class SpSwapMaterialFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Fase1GraphName` | static | `string` | `string code` | 27 |
| `VariantGraphName` | static | `string` | `string code` | 39 |
| `FindShader` | static | `Shader` | `string code, bool fase1Fallback, out bool isVariant` | 46 |
| `GetOrCreate` | static | `Material` | `Material original, string code, bool fase1Fallback, SpNivelesReport re` | 59 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpSwapTableBuilder.cs`

**Tipos:** `class SpSwapTableBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `PrefabSwapRuleSet` | `bool fase1Fallback, SpNivelesReport report` | 32 |

## `Assets/E_VFX/Final/Editor/GraphBuilders/SP/SpVariantContract.cs`

**Tipos:** `class SpVariantContract`, `class Variant`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RequiredExposed` |  | `IEnumerable<string>` | — | 125 |
| `Find` | static | `Variant` | `string code` | 155 |
| `ForCompanion` | static | `Variant` | `string code` | 172 |

**Propiedades:** `Code`, `Fase1GraphName`, `GraphName`, `RelativePath`, `AssetPath`, `ShaderName`, `ViewProperties`, `Globals`

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/SpVisibilityBuilder.cs`

**Tipos:** `class SpVisibilityBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Menu` | static | `void` | — | 32 |
| `Build` | static | `void` | `SpNivelesReport report` | 39 |

## `Assets/E_VFX/Final/Editor/Showcase/StationBuilder.cs`

**Tipos:** `class StationBuilder`, `class ShowcaseBuildUtil`, `enum ThinAxis`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DefaultPrefabPath` | static | `string` | `string effectCode, string slug` | 194 |
| `DefaultPrefabPath` | static | `string` | `EffectDefinition definition` | 199 |
| `DioramaOffset` | static | `Vector3` | `int column` | 205 |
| `Anchor` |  | `Transform` | `string name, Vector3 localPosition` | 211 |
| `CameraAnchor` |  | `Transform` | `Vector3 localPosition, Vector3 localTarget` | 237 |
| `Prop` |  | `GameObject` | `string name, Mesh mesh, Material material, Vector3 localPosition, Vect` | 244 |
| `ViewObject` |  | `GameObject` | `string name, Vector3 localPosition, Transform parent = null` | 278 |
| `ViewPrefab` |  | `GameObject` | `GameObject prefab, Vector3 localPosition, Transform parent = null` | 290 |
| `AddTargets` |  | `int` | `GameObject viewRoot, GameObject target` | 304 |
| `Entity` |  | `EntityLink` | `GameObject go, string key` | 331 |
| `Installers` |  | `void` | `params InstallerAsset[] installers` | 350 |
| `Scenario` |  | `void` | `ScenarioAsset scenario` | 373 |
| `Ground` |  | `void` | `SurfaceKind surface, float heightLocal` | 379 |
| `Save` |  | `GameObject` | — | 386 |
| `Discard` |  | `void` | — | 442 |
| `FullPath` | static | `string` | `string path` | 623 |
| `Directory` | static | `string` | `string assetPath` | 633 |
| `EnsureFolder` | static | `void` | `string folder` | 640 |
| `Child` | static | `Transform` | `Transform parent, string name` | 657 |
| `MeshObject` | static | `GameObject` | `Transform parent, string name, Mesh mesh, Material material` | 673 |
| `Primitive` | static | `Mesh` | `PrimitiveType type` | 682 |
| `ForgeMesh` | static | `Mesh` | `string name, PrimitiveType fallback, ThinAxis thin, ILog log` | 699 |
| `Fit` | static | `void` | `Transform target, Mesh mesh, Vector3 center, Vector3 size` | 720 |
| `PropMaterial` | static | `Material` | `ILog log` | 741 |
| `StageMaterial` | static | `Material` | `ILog log` | 743 |
| `BackdropMaterial` | static | `Material` | `ILog log` | 745 |
| `ArenaMaterial` | static | `Material` | `ILog log` | 747 |
| `FrameMaterial` | static | `Material` | `ILog log` | 749 |
| `FloorMaterial` | static | `Material` | `ILog log` | 751 |
| `Lit` | static | `Material` | `string name, Color color, ILog log` | 753 |
| `Unlit` | static | `Material` | `string name, Color color, ILog log` | 771 |
| `ScreenMaterial` | static | `Material` | `string effectCode, Texture texture, ILog log` | 784 |
| `MonitorTexture` | static | `RenderTexture` | `string effectCode, int width, int height, ILog log` | 826 |
| `SharedInstaller` | static | `InstallerAsset` | `string relativePath, ILog log` | 854 |
| `RendererIndexOrDefault` | static | `int` | `ILog log` | 869 |
| `ConfigureCamera` | static | `void` | `Camera camera, ILog log` | 878 |

**Propiedades:** `EffectCode`, `Root`, `Props`, `Views`, `Anchors`, `FloorHeight`, `MonitorCamera`, `Diorama`, `Definition`, `Slug`, `Kind`, `Span`, `Column`, `StageTop`, `ContentOrigin`, `Station`, `World`, `Composition`, `PrefabPath`

## `Assets/_Project/Scripts/Editor/SubirBacklogBugs.cs`

**Tipos:** `class SubirBacklogBugs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `int desde, int hasta` | 18 |

## `Assets/Editor/TerrainSetupHelper.cs`

**Tipos:** `class TerrainSetupHelper`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FixAndSetupTerrain` | static | `void` | — | 8 |
| `CaptureSnapshot` | static | `void` | — | 203 |
| `PrintMinimapHierarchy` | static | `void` | — | 232 |
| `ResizeMinimap` | static | `void` | — | 256 |
| `EnsureGameplaySceneAndCapture` | static | `void` | — | 276 |
| `DiagnoseTestFailure` | static | `void` | — | 293 |

## `Assets/_Project/Scripts/Editor/TexturasDeTerreno.cs`

**Tipos:** `class TexturasDeTerreno`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Grava` | static | `TerrainLayer` | — | 18 |
| `Hojarasca` | static | `TerrainLayer` | — | 28 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/TextureForge.cs`

**Tipos:** `class TextureForge`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NoiseGray` | static | `byte[]` | `int size, int cells, int seed, int octaves` | 12 |
| `Checker` | static | `byte[]` | `int size, int cellSize, byte[] colorA, byte[] colorB` | 28 |
| `GrayToRgba` | static | `byte[]` | `byte[] gray` | 48 |

## `Assets/_Project/Scripts/Editor/TutorialAutoPlayerMenu.cs`

**Tipos:** `class TutorialAutoPlayerMenu`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReproducirTutorialAutomatico` | static | `void` | — | 18 |
| `RestaurarEntradaHumana` | static | `void` | — | 38 |

## `Assets/_Project/Scripts/Editor/TutorialSceneBuilder.cs`

**Tipos:** `class TutorialSceneBuilder`, `struct Cubo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `void` | — | 39 |
| `AsegurarCatalogo` | static | `void` | — | 430 |

## `Assets/E_VFX/Final/Editor/Rendering/UrpAssetPatcher.cs`

**Tipos:** `class UrpAssetPatcher`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DetectProfile` | static | `ProjectRenderingProfile` | — | 40 |
| `Apply` | static | `void` | `ILog log` | 46 |
| `Apply` | static | `IReadOnlyList<int>` | `ILog log, ProjectRenderingProfile profile, string rendererPath` | 64 |
| `Apply` | static | `int` | `ILog log, string urpAssetPath, string rendererPath` | 89 |
| `Describe` | static | `IReadOnlyList<string>` | `ProjectRenderingProfile profile, string rendererName` | 165 |
| `RendererAt` | static | `ScriptableRendererData` | `string urpAssetPath, int index` | 188 |
| `RendererCount` | static | `int` | `string urpAssetPath` | 200 |
| `FingerprintExcept` | static | `string` | `SerializedObject so, string excludedPath` | 210 |

**Propiedades:** `RendererIndex`

## `Assets/E_VFX/Final/Editor/Rendering/UrpAssetPatcherEntry.cs`

**Tipos:** `class UrpAssetPatcherEntry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ApplyFromMenu` | static | `void` | — | 24 |
| `ReportFromMenu` | static | `void` | — | 30 |
| `ApplyBatch` | static | `void` | — | 35 |
| `ReportBatch` | static | `void` | — | 43 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/UsoEnJuego.cs`

**Tipos:** `class UsoEnJuego`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Leer` | static | `UsoEnJuego` | `string json` | 26 |
| `Buscar` |  | `UsoEnJuegoEfecto` | `int numero` | 61 |
| `TryTramo` | static | `bool` | `string nombre, out VfxTramo tramo` | 64 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/UsoEnJuegoEfecto.cs`

**Tipos:** `class UsoEnJuegoEfecto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aparece` |  | `bool` | `VfxTramo tramo` | 32 |
| `EsObligatorio` |  | `bool` | `VfxTramo tramo` | 34 |

**Propiedades:** `Numero`, `Codigo`, `Prioridad`, `TramosDondeAparece`, `ObligatorioEn`, `Minimo`

## `Assets/_Project/Scripts/Editor/ValidacionBugs.cs`

**Tipos:** `class ValidacionBugs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `int numero, bool capturas = false` | 47 |

**Propiedades:** `Estado`, `UltimoInforme`

## `Assets/_Project/Scripts/Editor/ValidacionR15.cs`

**Tipos:** `class ValidacionR15`, `struct Par`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SpawnsDeEnemigos` | static | `string` | `out int malos` | 18 |
| `Solapados` | static | `List<Par>` | `float minProf = 0.25f` | 74 |
| `CollidersSobrantes` | static | `string` | `bool aplicar, out int total` | 97 |

## `Assets/_Project/Scripts/Editor/ValidadorJugabilidad.cs`

**Tipos:** `class ValidadorJugabilidad`, `class Fs`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `string` | `int desde = 1, int hasta = 6, bool encadenar = true, bool modoDios = f` | 70 |
| `Detener` | static | `void` | — | 90 |

**Propiedades:** `Corriendo`, `Estado`, `Resultado`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/Vfx.cs`

**Tipos:** `class Vfx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NewGraph` | static | `VfxGraph` | `string assetPath` | 11 |
| `Inspect` | static | `VfxReport` | `string assetPath` | 18 |
| `Describe` | static | `string` | `string assetPath` | 29 |
| `BlockClassName` | static | `string` | `string blockType` | 40 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxAutoprueba.cs`

**Tipos:** `class VfxAutoprueba`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `bool` | `out string informe, string usoRealJson = null` | 21 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxAutopruebaEditor.cs`

**Tipos:** `class VfxAutopruebaEditor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `string` | — | 16 |
| `CorrerDesdeLineaDeComandos` | static | `void` | — | 29 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxBlockAlias.cs`

**Tipos:** `struct VfxBlockAlias`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 36 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxChecksLauncher.cs`

**Tipos:** `class VfxChecksLauncher`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `void` | — | 36 |
| `CorrerSinCerrar` | static | `string` | `string lista, double minutos = MinutosPorDefecto` | 52 |

**Propiedades:** `Estado`

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxCriterio.cs`

**Tipos:** `class VfxCriterio`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 29 |

**Propiedades:** `Id`, `Ok`, `Detalle`, `Informativo`, `Falla`

## `Assets/E_VFX/Final/Integration/SP/Editor/Niveles/VfxCriteriosDeNivel.cs`

**Tipos:** `class VfxCriteriosDeNivel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Evaluar` | static | `List<LevelCheckResult>` | `string tramo` | 25 |
| `Medir` | static | `LevelCheckMeasures` | — | 35 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxCriteriosDeNivelPuente.cs`

**Tipos:** `class VfxCriteriosDeNivelPuente`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Evaluar` | static | `List<VfxCriterio>` | `string tramo` | 22 |
| `Evaluar` | static | `List<VfxCriterio>` | `string tramo, Type tipo` | 25 |
| `Convertir` | static | `List<VfxCriterio>` | `object resultados` | 53 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxEscena.cs`

**Tipos:** `class VfxEscena`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuscarAmbito` | static | `SceneCompositionRoot` | `out int construidos` | 40 |
| `ApuntarRelevo` | static | `string` | `Scope scope, ICueGateObserver destino` | 66 |
| `TieneAjustes` | static | `bool` | `Scope scope` | 84 |
| `IndiceDeRenderer` | static | `int` | `Camera camara` | 87 |
| `ContarObjetosNuestros` | static | `int` | `Transform ambito, out int sueltos` | 105 |
| `ContarComponentesNuestros` | static | `int` | — | 127 |
| `ContarRenderersConMaterialNuestro` | static | `int` | — | 143 |
| `ContarParticulas` | static | `int` | `Transform ambito` | 167 |
| `ContarCalcomanias` | static | `int` | `Transform ambito` | 189 |
| `Capturar` | static | `string` | `Camera camara, string nombre, int ancho = 960, int alto = 540` | 212 |
| `EscribirEvidencia` | static | `string` | `string check, string json` | 263 |
| `CargarUso` | static | `UsoEnJuego` | `out string motivo` | 280 |

**Propiedades:** `Proyecto`, `CarpetaDeEvidencia`, `CarpetaDeCapturas`

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxEvaluacion.cs`

**Tipos:** `class VfxEvaluacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Cobertura` | static | `void` | `string check, CueRecorder r, UsoEnJuego uso, List<VfxCriterio> salida` | 23 |
| `Coherencia` | static | `void` | `CueRecorder r, UsoEnJuego uso, List<VfxCriterio> salida` | 105 |
| `TodoApagado` | static | `void` | `CueRecorder r, int vistasAlquiladasMaximo, int vistasAlquiladasBase, L` | 126 |
| `Limpieza` | static | `void` | `int erroresNuevos, int alquiladasFin, int alquiladasBase, int suscripc` | 140 |
| `TodoOk` | static | `bool` | `List<VfxCriterio> criterios` | 154 |
| `Linea` | static | `string` | `string titulo, List<VfxCriterio> criterios` | 168 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxEvent.cs`

**Tipos:** `class VfxEvent`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 19 |

**Propiedades:** `Name`

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxExpectativas.cs`

**Tipos:** `class VfxExpectativas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Base` | static | `string` | `string check` | 25 |
| `EfectosDe` | static | `int[]` | `string check` | 36 |
| `TramoDe` | static | `VfxTramo` | `string check` | 53 |
| `EsRecorridoCompleto` | static | `bool` | `string check` | 74 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxGraph.cs`

**Tipos:** `class VfxGraph`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Exposed` |  | `VfxProperty` | `string name, VfxType type, object defaultValue, string tooltip` | 54 |
| `Event` |  | `VfxEvent` | `string name` | 65 |
| `System` |  | `VfxSystem` | `string name, int capacity, VfxSpace space` | 79 |
| `Group` |  | `void` | `string numberedTitle, params VfxSystem[] systems` | 88 |
| `Sticky` |  | `void` | `string title, string body, VfxSystem near` | 94 |
| `Save` |  | `VfxReport` | — | 136 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxInformeJson.cs`

**Tipos:** `class VfxInformeJson`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Armar` | static | `string` | `string check, string integracion, string efectos, double segundos, Lis` | 16 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxListaDeChecks.cs`

**Tipos:** `class VfxListaDeChecks`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Expandir` | static | `List<string>` | `string texto, out string motivo` | 36 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxMiniJson.cs`

**Tipos:** `class VfxMiniJson`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Parse` | static | `object` | `string text` | 16 |
| `Quote` | static | `string` | `string s` | 35 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxModoDeCheck.cs`

**Tipos:** `class VfxModoDeCheck`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsNuestro` | static | `bool` | `string check` | 37 |
| `Integracion` | static | `string` | `string check` | 40 |
| `Efectos` | static | `string` | `string check` | 43 |
| `NombreDeEntrada` | static | `string` | `string entrada` | 54 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxOutput.cs`

**Tipos:** `class VfxOutput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Set` |  | `VfxOutput` | `string slot, VfxValue value` | 22 |
| `Block` |  | `VfxOutput` | `string blockType, params (string slot, VfxValue value` | 31 |
| `Setting` |  | `VfxOutput` | `string name, VfxValue value` | 37 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxPreparadorDeModo.cs`

**Tipos:** `class VfxPreparadorDeModo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ProximoCheck` | static | `string` | — | 41 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxProperty.cs`

**Tipos:** `class VfxProperty`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 24 |

**Propiedades:** `Name`, `Type`

## `Assets/E_VFX/Final/Integration/SP/Editor/Rendimiento/VfxRendimientoArchivos.cs`

**Tipos:** `class VfxRendimientoArchivos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Raiz` | static | `string` | — | 30 |
| `Carpeta` | static | `string` | `string sub` | 43 |
| `EscribirCorrida` | static | `string` | `string check, PerfRun corrida, string cuadrosCsv` | 46 |
| `Leer` | static | `List<PerfRun>` | `string dir, string prefijo, out List<string> problemas` | 70 |
| `HorasDesde` | static | `double` | `string check, string tramo` | 109 |
| `EscribirInforme` | static | `string` | `string dir, string nombre, string titulo, PerformanceBudget presupuest` | 116 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Rendimiento/VfxRendimientoConsolidar.cs`

**Tipos:** `class VfxRendimientoConsolidar`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Correr` | static | `void` | — | 23 |
| `Consolidar` | static | `int` | `string entrada, string copiaMarkdown, QualityProfile perfil, out strin` | 38 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxReport.cs`

**Tipos:** `class VfxReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToJson` |  | `string` | `bool pretty = true` | 31 |
| `ToString` |  | `string` | — | 33 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxResultado.cs`

**Tipos:** `class VfxResultado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LeerInforme` | static | `List<VfxResultadoEntrada>` | `string informe` | 19 |
| `Codigo` | static | `int` | `List<string> pedidos, List<VfxResultadoEntrada> entradas, bool cortada` | 51 |
| `Json` | static | `string` | `string proyecto, DateTime inicioUtc, DateTime finUtc, List<string> ped` | 72 |

## `Assets/E_VFX/Final/Integration/SP/Editor/Checks/VfxSesionDeCheck.cs`

**Tipos:** `class VfxSesionDeCheck`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VistasPersistentes` |  | `int` | — | 78 |
| `SuscripcionesSinPools` |  | `int` | — | 81 |
| `Enganchar` |  | `void` | — | 89 |
| `MarcarBase` |  | `void` | — | 112 |
| `Muestrear` |  | `void` | — | 123 |
| `ReiniciarBasura` |  | `void` | — | 144 |
| `Medir` |  | `void` | `string nombre, double valor` | 153 |
| `Agregar` |  | `void` | `VfxCriterio criterio` | 155 |
| `VistasAlquiladas` |  | `int` | — | 157 |
| `Suscripciones` |  | `int` | — | 159 |
| `Capturar` |  | `void` | `Camera camara` | 164 |
| `Cerrar` |  | `string` | `string titulo, int erroresNuevos, bool conLimpieza = true` | 177 |
| `Dispose` |  | `void` | — | 201 |

**Propiedades:** `Check`, `Integracion`, `Efectos`, `Recorder`, `Criterios`, `Capturas`, `Ambito`, `AmbitosConstruidos`, `EstadoDelRelevo`, `TieneAjustes`, `VistasAlquiladasBase`, `VistasAlquiladasMaximo`, `SuscripcionesBase`, `SueltosBase`, `VistasPersistentesBase`, `Segundos`, `ModoCorrecto`, `BasuraMediaPorCuadro`

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxSystem.cs`

**Tipos:** `class VfxSystem`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bounds` |  | `VfxSystem` | `Vector3 center, Vector3 size` | 52 |
| `SpawnBurst` |  | `VfxSystem` | `VfxValue count, VfxEvent onEvent` | 76 |
| `SpawnRate` |  | `VfxSystem` | `VfxValue rate` | 89 |
| `StartOn` |  | `VfxSystem` | `VfxEvent onEvent` | 97 |
| `StopOn` |  | `VfxSystem` | `VfxEvent onEvent` | 99 |
| `Init` |  | `VfxSystem` | `string blockType, params (string slot, VfxValue value` | 102 |
| `Update` |  | `VfxSystem` | `string blockType, params (string slot, VfxValue value` | 109 |
| `InitSet` |  | `VfxSystem` | `string attribute, VfxValue value` | 116 |
| `InitRandom` |  | `VfxSystem` | `string attribute, VfxValue a, VfxValue b` | 124 |
| `UpdateSet` |  | `VfxSystem` | `string attribute, VfxValue value` | 132 |
| `SubgraphBlock` |  | `VfxSystem` | `string assetPath, VfxStage stage` | 140 |
| `OutputQuad` |  | `VfxSystem` | `string shaderGraphPath, VfxBlend blend, Action<VfxOutput> setup` | 165 |
| `OutputMesh` |  | `VfxSystem` | `Mesh mesh, string shaderGraphPath, Action<VfxOutput> setup` | 176 |
| `ToString` |  | `string` | — | 263 |

## `Assets/E_VFX/Final/Editor/GraphAuthoring/Vfx/VfxValue.cs`

**Tipos:** `enum VfxType`, `enum VfxSpace`, `enum VfxBlend`, `enum VfxStage`, `class VfxValue`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Of` | static | `VfxValue` | `object value` | 60 |
| `VfxValue` | static | `implicit operator` | `float v` | 62 |
| `VfxValue` | static | `implicit operator` | `int v` | 63 |
| `VfxValue` | static | `implicit operator` | `bool v` | 64 |
| `VfxValue` | static | `implicit operator` | `Vector2 v` | 65 |
| `VfxValue` | static | `implicit operator` | `Vector3 v` | 66 |
| `VfxValue` | static | `implicit operator` | `Vector4 v` | 67 |
| `VfxValue` | static | `implicit operator` | `Color v` | 68 |
| `VfxValue` | static | `implicit operator` | `string v` | 69 |
| `VfxValue` | static | `implicit operator` | `Mesh v` | 70 |
| `VfxValue` | static | `implicit operator` | `Texture2D v` | 71 |
| `VfxValue` | static | `implicit operator` | `VfxProperty p` | 72 |
| `ToString` |  | `string` | — | 74 |

## `Assets/E_VFX/Final/Editor/Rendering/VolumeProfileBuilder.cs`

**Tipos:** `class VolumeProfileBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `VolumeProfile` | `ILog log` | 24 |
| `Build` | static | `VolumeProfile` | `ILog log, string assetPath` | 29 |

## `Assets/E_VFX/Final/Editor/AssetBuilders/Shared/WavWriter.cs`

**Tipos:** `struct WavInfo`, `class WavWriter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToPcm16` | static | `short` | `double sample` | 38 |
| `ToBytes` | static | `byte[]` | `float[] samples, int sampleRate` | 50 |
| `TryReadHeader` | static | `bool` | `byte[] data, out WavInfo info` | 76 |
| `ReadSample` | static | `double` | `byte[] data, int index` | 106 |

**Propiedades:** `Frames`

## `Assets/_Project/Scripts/Editor/WeaponPrefabBuilder.cs`

**Tipos:** `class WeaponPrefabBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuildAll` | static | `void` | — | 33 |

## `Assets/_Project/Scripts/Editor/WeaponStatusUiPipeline.cs`

**Tipos:** `class WeaponStatusUiPipeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Simplificar` | static | `void` | — | 29 |
| `ConstruirLayoutCompleto` | static | `void` | `GameObject panel` | 53 |

## `Assets/_Project/Scripts/Editor/WorldArtPipeline.cs`

**Tipos:** `class WorldArtPipeline`, `enum Volumen`, `struct ReglaCategoria`, `struct Plantado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ImportarTodo` | static | `void` | — | 64 |
| `ArmarPrefabs` | static | `void` | — | 231 |
| `ReemplazarEnEscena` | static | `void` | — | 315 |
| `AplicarVisualesVehiculo` | static | `void` | `GameObject veh` | 553 |
| `RepintarPisoEnEscena` | static | `void` | — | 641 |

## `Assets/_Project/Scripts/Interaction/RolRequerido.cs`

**Tipos:** `class RolRequerido`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` | static | `void` | — | 23 |
| `Nombre` | static | `string` | `RoleType rol` | 25 |
| `AliadoCon` | static | `Soldier` | `RoleType rol, Soldier excluir = null` | 39 |
| `NombreCorto` | static | `string` | `Soldier s` | 53 |
| `Texto` | static | `string` | `RoleType rol, string accion, Soldier yo` | 62 |
| `Avisar` | static | `bool` | `Soldier yo, RoleType rol, string accion = "INTERACTUAR CON ESTO"` | 71 |

**Propiedades:** `UltimoTexto`, `Cantidad`

## `Assets/_Project/Scripts/Mision/AntenaDeRadio.cs`

**Tipos:** `class AntenaDeRadio`

**Propiedades:** `Destruida`, `Activa`

## `Assets/_Project/Scripts/Mision/CinematicaDeIntro.cs`

**Tipos:** `class CinematicaDeIntro`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` |  | `void` | `PlayerInputDriver driver, CinematicaIntroPath ruta, System.Action alTe` | 77 |
| `Saltar` |  | `void` | — | 96 |

**Propiedades:** `EnCurso`, `Terminada`, `WaypointActual`

## `Assets/_Project/Scripts/Mision/CinematicaDeVictoria.cs`

**Tipos:** `class CinematicaDeVictoria`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` |  | `void` | `MisionDirector m, PlayerInputDriver driver, GameOutcomeController outc` | 36 |
| `EvitarObstruccion` | static | `Vector3` | `Vector3 mira, Vector3 posDeseada` | 81 |

**Propiedades:** `EnCurso`, `Terminada`, `SoldadosDeLaHorda`, `TracerasDisparadas`, `Tiempo`, `Plano`

## `Assets/_Project/Scripts/Mision/CinematicaIntroPath.cs`

**Tipos:** `class CinematicaIntroPath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reconectar` |  | `void` | — | 23 |

## `Assets/_Project/Scripts/Mision/EstadisticasDeMision.cs`

**Tipos:** `class EstadisticasDeMision`, `struct Fila`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Limpiar` |  | `void` | — | 60 |
| `Serializar` |  | `string` | — | 71 |
| `Restaurar` |  | `void` | `string s` | 83 |
| `Filas` | static | `List<Fila>` | `bool victoria` | 206 |

**Propiedades:** `Instancia`, `BajasPorMi`, `BajasPorAliados`, `BajasOtras`, `MisMuertes`, `CaidosDeLaEscuadra`, `Reanimaciones`, `VehiculosDestruidos`, `Disparos`, `Impactos`, `HeadshotsJugador`, `HeadshotsEscuadra`, `Inicio`, `BajasEnemigas`, `SegundosDeMision`

## `Assets/_Project/Scripts/Mision/EstadoDePartida.cs`

**Tipos:** `enum CausaDeDerrota`, `class EstadoDePartida`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` | static | `void` | — | 41 |
| `Tick` | static | `void` | `float dt` | 48 |
| `RegistrarDerrotaExterna` | static | `void` | `CausaDeDerrota causa` | 109 |

**Propiedades:** `SinVivos`, `CalmaAcumulada`, `Revivio`, `Perdio`, `Causa`

## `Assets/_Project/Scripts/Mision/Helicoptero.cs`

**Tipos:** `class Helicoptero`, `class EstadoDePivote`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RestaurarCobertura` |  | `void` | — | 48 |
| `SilenciarYa` |  | `void` | — | 109 |
| `ApagarSonido` |  | `void` | — | 111 |
| `RotorAFondo` |  | `void` | — | 119 |
| `PararRotor` |  | `void` | — | 120 |
| `Alerta` |  | `void` | `bool on` | 122 |

**Propiedades:** `Instancia`, `Vueltas`, `EnAlerta`, `DisparaCobertura`, `DanoDeCobertura`, `RadioDeBlancoActual`, `DispersionDeCobertura`, `FactorDePausa`, `DisparosHechos`, `Volando`, `Altura`, `PuntoDePiso`, `EmisionDePolvo`, `EmisionDeResiduos`, `ParticulasDePolvo`, `ParticulasDeResiduos`, `MaximoDePolvo`, `Ondas`, `Tripulacion`, `Pivotes`, `UltimoOrigenDeDisparo`, `UltimoPivoteQueDisparo`, `VolumenExtra`, `VolumenDelRotor`, `SonidoApagado`, `ClipDeRotor`

## `Assets/_Project/Scripts/Mision/MisionDirector.cs`

**Tipos:** `enum FaseDeMision`, `class MisionDirector`, `enum Carril`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PosicionDelJugador` |  | `Vector3` | — | 177 |
| `PuntoObjetivoActual` |  | `Vector3` | — | 197 |
| `DistanciaAlObjetivo` |  | `float` | — | 208 |
| `CrearEnemigo` |  | `Soldier` | `string nombre, Vector3 pos, float yaw = 180f` | 278 |
| `CarrilDe` | static | `Carril` | `Vector3 p` | 460 |
| `LanzarEmboscada` |  | `void` | — | 842 |
| `Perder` |  | `void` | `string motivo` | 893 |
| `SaltarAFase` |  | `void` | `FaseDeMision f` | 911 |

**Propiedades:** `Instancia`, `Activo`, `Plaza`, `Helipuerto`, `RefugioDelCivil`, `Fase`, `Restante`, `Civil`, `CivilRescatado`, `Heli`, `OleadasLanzadas`, `SoldadosGenerados`, `TensionSonando`, `CarrilDeIda`, `CarrilCerrado`, `OleadasDelBosqueLanzadas`, `EmboscadaLanzada`, `MusicaDeEmboscada`, `Emboscada`

## `Assets/_Project/Scripts/Mision/MisionHud.cs`

**Tipos:** `class MisionHud`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `MisionHud` | `MisionDirector d` | 32 |
| `Refrescar` |  | `void` | — | 185 |

**Propiedades:** `TextoTitulo`, `TextoDetalle`, `TextoDificultad`

## `Assets/_Project/Scripts/Mision/PivoteMetralleta.cs`

**Tipos:** `class PivoteMetralleta`, `class CasquillosDeMetralleta`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RumboHacia` |  | `float` | `Vector3 puntoMundo, out float cabeceo` | 41 |
| `EnArco` |  | `bool` | `float rumbo, float tolerancia = 0f` | 51 |
| `Apuntar` |  | `float` | `Vector3 puntoMundo, float dt` | 55 |
| `Reposo` |  | `void` | `float dt` | 67 |
| `Expulsar` | static | `void` | `Vector3 pos, Vector3 lado` | 142 |

**Propiedades:** `Boca`, `YawLocal`, `PitchLocal`, `YawDeReposo`, `CentroDeGiro`, `MaterialDeLaton`, `ColorDeEmision`, `Expulsados`, `Activos`

## `Assets/_Project/Scripts/Mision/TripulacionDelHeli.cs`

**Tipos:** `class TripulacionDelHeli`, `class PoseSentada`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SentarCopia` |  | `bool` | `Soldier s` | 118 |
| `LimpiarCopias` |  | `void` | — | 130 |

**Propiedades:** `Artilleros`, `Sentados`, `SentadosBase`, `CopiasDeEscuadra`, `Armada`, `ListaDeArtilleros`, `ListaDeSentados`

## `Assets/E_VFX/Cursada/Scripts/Model/CursadaOutpostRules.cs`

**Tipos:** `struct CursadaSpot`, `class CursadaPlacement`, `class CursadaPatrolBlink`, `class CursadaAim`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryFind` | static | `bool` | `Vector3 desired, float radius, float searchRadius, IReadOnlyList<Cursa` | 29 |
| `Level` | static | `float` | `float seconds, float hz, bool secondSide` | 80 |
| `IsAimed` | static | `bool` | `Vector3 eye, Vector3 forward, Vector3 target, float maxAngle, float ma` | 95 |

## `Assets/E_VFX/Cursada/Scripts/Model/CursadaOutpostSettings.cs`

**Tipos:** `class CursadaOutpostSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsOn` |  | `bool` | `string id` | 53 |
| `LoadOrDefault` | static | `CursadaOutpostSettings` | — | 59 |

## `Assets/E_VFX/Cursada/Scripts/Model/CursadaPassMapping.cs`

**Tipos:** `class CursadaPassMapping`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clamp01` | static | `float` | `float value` | 17 |
| `Lerp` | static | `float` | `float a, float b, float t` | 27 |
| `PixelCount` | static | `float` | `float amount01, CursadaPassSettings settings` | 32 |
| `DitherResolution` | static | `float` | `float amount01, CursadaPassSettings settings` | 38 |
| `DitherSpread` | static | `float` | `float amount01, CursadaPassSettings settings` | 43 |

## `Assets/E_VFX/Cursada/Scripts/Model/CursadaPassModel.cs`

**Tipos:** `class CursadaPassModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Request` |  | `void` | `CursadaPass pass, bool on, float amount01` | 31 |
| `Target` |  | `float` | `CursadaPass pass` | 37 |
| `Shown` |  | `float` | `CursadaPass pass` | 42 |
| `Visible` |  | `bool` | `CursadaPass pass` | 47 |
| `Step` |  | `bool` | `float deltaTime` | 53 |

## `Assets/E_VFX/Cursada/Scripts/Model/CursadaPassSettings.cs`

**Tipos:** `class CursadaPassSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `CursadaPassSettings` | — | 51 |

## `Assets/_Project/Scripts/Operacion/AmbientacionDeRuta.cs`

**Tipos:** `class AmbientacionDeRuta`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Armar` | static | `int` | `Transform[] ruta` | 33 |

**Propiedades:** `Faroles`, `Flechas`, `Conos`

## `Assets/_Project/Scripts/Operacion/AnilloDeAviso.cs`

**Tipos:** `class AnilloDeAviso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `AnilloDeAviso` | `Vector3 centro, float radio, float segundos, Color? color = null` | 42 |
| `CancelarTodos` | static | `void` | — | 50 |
| `Cancelar` |  | `void` | — | 189 |

**Propiedades:** `Activo`, `Progreso01`, `Edad`, `Duracion`, `Radio`, `Centro`, `Activos`, `Todos`

## `Assets/_Project/Scripts/Operacion/AnilloDeSubida.cs`

**Tipos:** `class AnilloDeSubida`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `AnilloDeSubida` | `Transform objetivo, float radio = 3.4f` | 71 |
| `Mostrar` | static | `AnilloDeSubida` | `Transform objetivo, float radio, float radioDeUso` | 74 |
| `Mostrar` | static | `AnilloDeSubida` | `Transform objetivo, float radioDeUso, string cartel` | 78 |
| `Ocultar` | static | `void` | — | 102 |
| `Ocultar` | static | `void` | `bool subio` | 105 |
| `EstadoDeOnda` | static | `void` | `int k, float e, out float escala, out float alfa` | 130 |
| `Tick` |  | `void` | `float dt` | 225 |

**Propiedades:** `Instancia`, `EstaActivo`, `OndasLanzadas`, `OcultadosSinOnda`, `EscalaActual`, `RadioDeUso`, `DentroDelRadio`, `DistanciaAlJugador`, `ColorDeUso`, `LlamadaActiva`, `EnDestello`, `EnOnda`, `SegundosDeOnda`, `Objetivo`, `EscalaLejosEfectiva`, `TextoDelCartel`

## `Assets/_Project/Scripts/Operacion/ArbustoRodante.cs`

**Tipos:** `class SectorDeRuta`, `class ArbustoRodante`, `class CoordinadorDeRodantes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Definir` | static | `void` | `Transform[] ruta` | 14 |
| `DistanciaALaRuta` | static | `float` | `Vector3 p` | 20 |
| `Contiene` | static | `bool` | `Vector3 p` | 35 |
| `Armar` | static | `void` | `Transform[] ruta` | 56 |
| `CrearMallaBola` | static | `Mesh` | — | 92 |
| `Reaparecer` |  | `bool` | `Camera cam` | 139 |

**Propiedades:** `Puntos`, `Activos`

## `Assets/_Project/Scripts/Operacion/ArtilleroDeTorreta.cs`

**Tipos:** `class ArtilleroDeTorreta`

**Propiedades:** `Rafagas`

## `Assets/_Project/Scripts/Operacion/Atrincherar.cs`

**Tipos:** `class Atrincherar`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `int` | `IEnumerable<Soldier> enemigos, Vector3 amenaza` | 28 |
| `ArmarCoberturas` | static | `int` | `IList<(Vector3 punto, Vector3 haciaAmenaza` | 124 |

**Propiedades:** `Barricadas`, `Atrincherados`

## `Assets/_Project/Scripts/Operacion/BlockoutObjetivo.cs`

**Tipos:** `class BlockoutObjetivo`, `enum Modo`

**Propiedades:** `Terminado`

## `Assets/_Project/Scripts/Operacion/CargaExplosiva.cs`

**Tipos:** `class CargaExplosiva`, `enum Estado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EstaArmada` | static | `bool` | `CargaExplosiva c` | 65 |
| `Reloj` | static | `string` | `float segundos` | 103 |
| `GetPrompt` |  | `string` | `PlayerInputDriver player` | 123 |
| `CanInteract` |  | `bool` | `PlayerInputDriver player` | 124 |
| `Interact` |  | `void` | `PlayerInputDriver player` | 125 |
| `PuedeOperar` |  | `bool` | `Soldier s` | 134 |
| `ElegirOperador` |  | `Soldier` | `IList<Soldier> candidatos` | 136 |
| `EnviarA` |  | `bool` | `Soldier s, out string motivo` | 159 |
| `Avanzar` |  | `void` | `float dt, Soldier quien = null` | 285 |
| `PlantarPorPrueba` |  | `bool` | `Soldier s` | 293 |
| `VolarYa` |  | `void` | — | 442 |
| `AcortarMecha` |  | `void` | `float restante` | 457 |
| `RestaurarMecha` |  | `void` | `float restante` | 463 |

**Propiedades:** `Situacion`, `Progreso01`, `MechaRestante`, `Habilitado`, `Plantador`, `Asignado`, `EstaPlantada`, `EstaVolada`, `UltimoMensaje`, `Bips`, `Armadas`, `Posicion`, `RadioDePeligro`, `Titulo`, `TextoDeEstado`, `NombreParaOrden`, `QuienDebe`, `VerboDeUso`, `Raiz`

## `Assets/_Project/Scripts/Operacion/CazaDeEnemigos.cs`

**Tipos:** `class CazaDeEnemigos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsCazador` | static | `bool` | `Soldier s` | 31 |
| `Reiniciar` | static | `void` | — | 37 |
| `Marcar` | static | `void` | `IEnumerable<Soldier> soldados` | 39 |
| `Tick` | static | `void` | `float dt` | 65 |

**Propiedades:** `Cazadores`, `RumbosDados`

## `Assets/_Project/Scripts/Operacion/CineDeHuida.cs`

**Tipos:** `class CineDeHuida`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Abrir` | static | `CineDeHuida` | `bool bloquear = true` | 38 |
| `Cancelar` | static | `void` | — | 50 |
| `Cerrar` |  | `void` | — | 55 |
| `Lento` |  | `void` | `float escala` | 106 |
| `TiempoNormal` |  | `void` | — | 113 |
| `Barras` |  | `void` | `float k` | 221 |
| `TarjetaDeJefe` |  | `void` | `string nombre, string linea, float alfa` | 229 |
| `Subtitulo` |  | `void` | `string texto, float alfa` | 236 |
| `Cartel` |  | `void` | `string texto, float alfa, Color? color = null` | 243 |
| `Fundido` |  | `void` | `float alfa` | 253 |
| `PonerCamara` |  | `void` | `Vector3 pos, Quaternion rot, float fov = -1f` | 258 |

**Propiedades:** `Activa`, `Instancia`, `Camara`, `CampoDeVisionOriginal`, `TextoDelSubtitulo`, `TextoDelCartel`, `TextoDeLaTarjeta`, `AlturaDeBarras`, `EscalaDeTiempoPropia`

## `Assets/_Project/Scripts/Operacion/CinematicaDeOperacion.cs`

**Tipos:** `class CinematicaDeOperacion`, `struct Clave`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `CinematicaDeOperacion` | `OperacionDirector director` | 83 |
| `Saltar` | static | `void` | — | 95 |
| `ReiniciarPorPrueba` | static | `CinematicaDeOperacion` | — | 104 |

**Propiedades:** `Activa`, `IntroActiva`, `Instancia`, `Paso`, `Tiempo`, `Duracion`, `ProgresoDeSalto`, `TextoDelPanel`, `TextoDelCartel`, `TextoDelTitulo`, `EsperandoTecla`, `SaltadaPorElJugador`, `PosicionDeCamara`, `CantidadDeCuadrosClave`

## `Assets/_Project/Scripts/Operacion/CinematicaDeRapel.cs`

**Tipos:** `class CinematicaDeRapel`, `class Rapelista`, `class PoseDeRapel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VolumenDelRotorEn` | static | `float` | `float t` | 52 |
| `Iniciar` | static | `CinematicaDeRapel` | `OperacionDirector director, bool encadenarConLosPasos = true` | 106 |
| `Saltar` | static | `void` | — | 118 |
| `ReiniciarPorPrueba` | static | `CinematicaDeRapel` | `bool encadenarConLosPasos = false` | 126 |

**Propiedades:** `Activa`, `Instancia`, `Tiempo`, `Toma`, `ProgresoDeSalto`, `SaltadaPorElJugador`, `UltimaFueSaltada`, `SoldadosEnElSuelo`, `CuerdasVisibles`, `CopiasColgando`, `PosicionDeCamara`, `Camara`, `Escuadra`

## `Assets/_Project/Scripts/Operacion/CivilesDeAmbiente.cs`

**Tipos:** `class CivilesDeAmbiente`, `class Ruta`, `class Figura`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ColocarInicial` |  | `void` | — | 67 |

**Propiedades:** `ActivosAhora`, `MaximoActivosVisto`

## `Assets/_Project/Scripts/Operacion/DefensaDelCentro.cs`

**Tipos:** `class DefensaDelCentro`, `class TorretaDeDefensa`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Preparar` | static | `DefensaDelCentro` | `Transform computadora, Transform plantillaHalcon` | 37 |
| `Comenzar` |  | `void` | — | 65 |
| `Terminar` |  | `void` | — | 85 |
| `HelicopterosVivos` | static | `IEnumerable<HelicopteroEnemigo>` | — | 96 |
| `Construir` | static | `TorretaDeDefensa` | `Transform padre, Vector3 pos, string nombre` | 119 |

**Propiedades:** `Instancia`, `HelicopterosLanzados`, `HelicopterosDerribados`, `Disparos`, `Objetivo`

## `Assets/_Project/Scripts/Operacion/EmboscadaDeCohetes.cs`

**Tipos:** `class CoheteDeAviso`, `class EmboscadaDeCohetes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Lanzar` | static | `CoheteDeAviso` | `Vector3 desde, Vector3 hasta, float segundos, int dano, float radio, b` | 31 |
| `Armar` |  | `void` | `Vehicle tanque` | 112 |
| `Silenciar` |  | `void` | — | 132 |
| `Desarmar` |  | `void` | — | 133 |

**Propiedades:** `Lanzados`, `Impactos`, `Destino`, `Progreso01`, `Armada`, `CohetesLanzados`, `TiradoresVivos`, `TiradoresTotales`

## `Assets/_Project/Scripts/Operacion/EmplazamientoDeTorreta.cs`

**Tipos:** `class EmplazamientoDeTorreta`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Decorar` | static | `EmplazamientoDeTorreta` | `TorretaFija t` | 25 |

**Propiedades:** `SacosCreados`, `AnillosVisibles`

## `Assets/_Project/Scripts/Operacion/EnemigoEscudero.cs`

**Tipos:** `class LiberarMaterialesAlDestruirse`, `class EnemigoEscudero`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `EnemigoEscudero` | `Soldier s` | 36 |
| `ProtegeContra` |  | `bool` | `Vector3 origen` | 64 |
| `RepintarSegunPaleta` | static | `void` | — | 139 |

**Propiedades:** `Creados`, `Bloqueados`, `Pasaron`, `Escudo`, `DisparosConParticulas`, `MaterialesCompartidos`, `MaterialDeVentana`, `Soltado`, `EscudoCaido`

## `Assets/_Project/Scripts/Operacion/EnemigoFrancotirador.cs`

**Tipos:** `class EnemigoFrancotirador`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `EnemigoFrancotirador` | `Soldier s` | 28 |

**Propiedades:** `Creados`, `TirosTotales`, `Tiros`, `Marcando`, `Laser`, `Razon`

## `Assets/_Project/Scripts/Operacion/EnemigoPesado.cs`

**Tipos:** `class EnemigoPesado`, `enum Fase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarEnfriamientos` | static | `void` | — | 90 |
| `Aplicar` | static | `EnemigoPesado` | `Soldier s` | 93 |
| `Tick` |  | `void` | `float dt` | 325 |
| `AlfaDeParpadeo` | static | `float` | `float falta` | 365 |

**Propiedades:** `Creados`, `Estado`, `InicioDeEstacionar`, `InicioDeFrenesi`, `VidaMaxima`, `AnimacionPropia`, `EnFuria`, `MascaraPuesta`, `PiezasDeMascaraSueltas`, `EstacionamientoActual`, `SinVerParaRelajarse`, `Anuncios`, `SacudidasDePaso`, `SacudidasDeMuerte`, `PolvosDeMuerte`, `GolpesDeMuerte`, `HumosDeRecarga`, `CartelesDeRecarga`, `RelojGlobal`, `Recargando`, `ArmaEsperada`, `PasosPesados`, `AlturaDeLosMarcadores`, `EnVentanaDeCastigo`, `VentanasDeCastigo`, `GolpeDeMuerteDado`, `TelegrafoActivo`, `AnchoDelTelegrafo`, `AlfaDelTelegrafo`, `CambiosDeParpadeo`

## `Assets/_Project/Scripts/Operacion/EntradaDeReserva.cs`

**Tipos:** `class EntradaDeReserva`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` | static | `void` | — | 15 |
| `Marcar` | static | `void` | `Vector3 pos` | 27 |

## `Assets/_Project/Scripts/Operacion/FrancotiradorDeAzotea.cs`

**Tipos:** `class FrancotiradorDeAzotea`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ArmarParapeto` | static | `void` | `Transform padre, Vector3 pies, float yaw` | 20 |

## `Assets/_Project/Scripts/Operacion/FrancotiradorEnTorre.cs`

**Tipos:** `class TiradorDeTorre`, `class FrancotiradorEnTorre`, `enum Fase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Pecho` | static | `Vector3` | `Soldier s` | 70 |

**Propiedades:** `Todos`, `Objetivo`, `Disparos`, `Activo`, `Boca`, `LaserActivo`, `LaserEncendidoDesde`, `UltimoDisparoT`, `LaserAntesDelUltimoTiro`, `Apuntando`

## `Assets/_Project/Scripts/Operacion/GeneradorDelCuartel.cs`

**Tipos:** `class GeneradorDelCuartel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsParte` | static | `bool` | `ObstacleMarker m` | 30 |
| `Caer` |  | `void` | — | 51 |
| `Reponer` |  | `void` | — | 62 |

**Propiedades:** `EstaCaido`, `Cima`

## `Assets/_Project/Scripts/Operacion/GuiaDeMando.cs`

**Tipos:** `class GuiaDeMando`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `GuiaDeMando` | — | 42 |

**Propiedades:** `Instancia`, `Activa`, `PasoGuiado`, `FlechaVisible`, `PosicionDeLaFlecha`, `RutaActiva`, `PuntosDeRuta`, `FinDeLaRuta`, `InicioDeLaRuta`, `AnchoDeLaRuta`

## `Assets/_Project/Scripts/Operacion/GuiaDeObjetivo.cs`

**Tipos:** `class GuiaDeObjetivo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `GuiaDeObjetivo` | — | 46 |
| `MallaFlecha` | static | `Mesh` | — | 121 |
| `TexturaPunteado` | static | `Texture2D` | — | 122 |

**Propiedades:** `Instancia`, `Activa`, `RutaActiva`, `PuntosDeRuta`, `FlechaVisible`, `RomboVisible`, `TextoDelRombo`, `PosicionDelRomboEnPantalla`, `PosicionDeLaFlecha`, `FlechaDelPiesVisible`, `ObjetivoActual`

## `Assets/_Project/Scripts/Operacion/HeliDeDescarga.cs`

**Tipos:** `class HeliDeDescarga`, `enum Fase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Soltar` | static | `HeliDeDescarga` | `Vector3 punto` | 36 |

**Propiedades:** `Activos`, `Lanzados`, `Derribados`, `Estado`, `Vehiculo`, `TieneSonidoPropio`, `Explosiones`

## `Assets/_Project/Scripts/Operacion/HelicopteroEnemigo.cs`

**Tipos:** `class HelicopteroEnemigo`, `enum Fase`, `enum Estado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForzarFase` |  | `void` | `Fase f, float segundos = -1f` | 46 |
| `Iniciar` | static | `HelicopteroEnemigo` | `Transform plantilla, Vehicle tanque, float distanciaDeEntrada = 160f` | 83 |
| `IniciarSobre` | static | `HelicopteroEnemigo` | `Transform plantilla, Transform punto, float anguloGrados, float distan` | 105 |
| `IniciarDespliegue` | static | `HelicopteroEnemigo` | `Transform plantillaHeli, Vehicle tanque, GameObject plantillaDeSoldado` | 138 |
| `IniciarDespliegueEnAncla` | static | `HelicopteroEnemigo` | `Transform plantillaHeli, Transform ancla, GameObject plantillaDeSoldad` | 161 |
| `LiberarDeLaCinematica` |  | `void` | — | 362 |
| `FijarParaLaCinematica` |  | `void` | `Vector3 pos, Quaternion rot` | 370 |
| `ExplotarEnElAire` |  | `void` | — | 680 |

**Propiedades:** `FaseActual`, `CambiosDeFase`, `CanonazosDisparados`, `FinDeFase`, `SegundosDeLaFase`, `PuntosDebilesActivos`, `Suspendido`, `Suspensiones`, `Instancia`, `Creados`, `Vehiculo`, `Situacion`, `Pasadas`, `CohetesSoltados`, `BalasDeMetralla`, `Fraccion01`, `Derribado`, `Altura`, `VelocidadActual`, `InstantesDeAviso`, `DeAsalto`, `EsDeDespliegue`, `SoldadosBajados`, `SoldadosPedidos`, `SogasColgadas`, `PuntoDeDespliegue`, `SoldadosDelDespliegue`, `ImpactoConElEscenario`, `Explosiones`

## `Assets/_Project/Scripts/Operacion/MandoTactico.cs`

**Tipos:** `class MandoTactico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsOperadorDeRadio` | static | `bool` | `Soldier s` | 51 |
| `EsMiliciano` | static | `bool` | `Soldier s` | 52 |
| `EsParteDeLaRadio` | static | `bool` | `Collider c, Vector3 punto` | 68 |
| `Establecer` | static | `void` | `Soldier operador` | 78 |
| `Soltar` | static | `void` | — | 85 |
| `BloqueaElCambioDeVista` | static | `bool` | — | 100 |
| `BloqueaLaPosesion` | static | `bool` | — | 101 |
| `AliadoParaRelevar` | static | `Soldier` | `Soldier operador` | 104 |
| `RelojCorre` | static | `bool` | `int pasosCompletos, bool enRadio, bool algunSectorCaido, int amenazado` | 122 |
| `MotivoDePausa` | static | `string` | `int pasosCompletos, bool enRadio, bool algunSectorCaido, int amenazado` | 126 |
| `TextoDeRecuperar` | static | `string` | — | 136 |
| `DebeCaer` | static | `bool` | `float segundosVacio` | 139 |
| `AliadosNecesarios` | static | `int` | `int aliadosVivosSinOperador` | 142 |
| `SeRecupera` | static | `bool` | `int aliadosAdentro, int aliadosVivosSinOperador, float segundosCumplid` | 143 |

**Propiedades:** `Operador`, `UltimoOperador`, `RadioTomada`, `EnRadio`, `OperadorEsElJugador`

## `Assets/_Project/Scripts/Operacion/MansionGeometria.cs`

**Tipos:** `class MansionGeometria`, `struct Torre`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Nivel` | static | `float` | `int n` | 24 |
| `Centro` | static | `Vector3` | `int nivel` | 25 |
| `Dentro` | static | `bool` | `Vector3 p, float margen = 0f` | 26 |
| `NivelDe` | static | `int` | `Vector3 p` | 29 |
| `Mundo` |  | `Vector2` | `float cu, float cv` | 38 |
| `EnTorre` | static | `bool` | `Vector3 p, out int indice, float margen = 0.3f` | 53 |
| `SalidaDeTorre` | static | `Vector3` | `int i` | 68 |
| `EntradaDeTorre` | static | `Vector3` | `int i` | 76 |
| `RellanoDeTorre` | static | `Vector3` | `int i` | 84 |
| `EnCeldas` | static | `bool` | `Vector3 p` | 117 |

## `Assets/_Project/Scripts/Operacion/MenuDeTrampas.cs`

**Tipos:** `class MenuDeTrampas`

**Propiedades:** `Abierto`

## `Assets/_Project/Scripts/Operacion/OperacionAuto.Efectos.cs`

**Tipos:** `class OperacionAuto`

**Propiedades:** `GiroActual`, `EstallidoHecho`, `HuellasActivas`, `VolumenRuedas`

## `Assets/_Project/Scripts/Operacion/OperacionAuto.Tanque.cs`

**Tipos:** `class OperacionAuto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConvertirEnTanque` |  | `void` | — | 23 |

**Propiedades:** `EsTanque`, `Obuses`, `TanquesCreados`

## `Assets/_Project/Scripts/Operacion/OperacionAuto.cs`

**Tipos:** `class OperacionAuto`, `enum Tactica`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FijarVelocidadInicial` |  | `void` | `float v` | 33 |
| `Retirarse` |  | `void` | — | 154 |
| `ConfigurarAsalto` |  | `void` | `Vector3 punto, float distanciaDeParada = 0f` | 177 |

**Propiedades:** `Vehiculo`, `Muerto`, `Disparos`, `Embestidas`, `VelocidadActual`, `TacticaActual`, `Retirado`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Azotea.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SaltarALaAzotea` |  | `void` | — | 159 |

**Propiedades:** `CuerdasLanzadas`, `AzoteaEnCurso`, `SegundosDeAzotea`, `HelisDeLaAzotea`, `ObstaculosDelTechoSoloParaAliados`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Centro.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VidaPromedioDeLaEscuadra` |  | `float` | — | 101 |
| `AbrirSalidaNortePorPrueba` |  | `void` | `bool conExplosion` | 233 |
| `ExplotarLaTerminalPorPrueba` |  | `void` | — | 235 |
| `DejarTerminalVoladaYa` |  | `void` | — | 316 |
| `LugarLibreParaCamioneta` | static | `bool` | `Vector3 centro, Quaternion rot, Transform ignorar = null` | 367 |
| `BuscarLugarParaCamioneta` | static | `Vector3` | `Vector3 deseado, Quaternion rot, float soloLado = 0f, Transform ignora` | 385 |
| `RetirarCamionetasDelCentro` |  | `int` | — | 405 |

**Propiedades:** `UltimaTandaAjustada`, `GuarnicionDelCentro`, `SalidaNorteAbierta`, `SalidaNorteAbiertaT`, `MuroDeSalidaCaidoPorPrueba`, `TerminalDestruida`, `DefensaDelCentroActual`, `CamionetasDelCentroCreadas`, `CamionetasDelCentroVivas`, `ParadasCorridas`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Compuertas.cs`

**Tipos:** `class OperacionDirector`, `class CompuertaDeTorre`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CompuertaDeSubidaCerrada` |  | `bool` | `int piso` | 30 |
| `CompuertaDeBajadaCerrada` |  | `bool` | `int piso` | 31 |

**Propiedades:** `CompuertasCerradas`, `CompuertasTotales`, `CompuertasDeBajadaCruzadas`, `AliadosReubicadosDePiso`, `AliadosLiberadosDeCompuerta`, `AliadosTraidosAlCambiarDePiso`, `AliadosAyudadosAlHeli`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Despliegue.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LanzarDespliegue` |  | `HelicopteroEnemigo` | `Vector3 punto, int soldados = SoldadosPorDespliegue` | 39 |

**Propiedades:** `DesplieguesLanzados`, `HelicopterosDeDespliegue`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Extraer.Cobertura.cs`

**Tipos:** `class OperacionDirector`

**Propiedades:** `CoberturaActiva`, `HeliBajando`, `SegundosDeCobertura`, `OleadasDeExtraer`, `EnemigosDeExtraer`, `BajasDelHeliEnExtraer`, `AliadosEnLaZona`, `AliadosAEvacuarTotal`, `EnemigosDeExtraerVivos`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Extraer.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TodosEnLaZonaDelHeli` |  | `bool` | — | 114 |
| `AliadosCaidos` | static | `int` | — | 129 |
| `SubirAlHeli` |  | `void` | — | 136 |

**Propiedades:** `EnemigosDeExtraccionCreados`, `TandasDeExtraccion`, `EnemigosDeExtraccionVivos`, `HeridosRescatados`, `SubidosAlHeli`, `FundidoActivo`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Final.cs`

**Tipos:** `class OperacionDirector`

**Propiedades:** `Halcon`, `HalconesCreados`, `HalconesDerribados`, `FinalActiva`, `FinalTerminada`, `FinalSegundosLentos`, `FinalSegundosTotales`, `FinalOtroHelicoptero`, `FinalDisparo`, `FinalDisparoAutomatico`, `FinalEscalaMinima`, `FinalEnPieAlTerminar`, `FinalDistanciaMaximaDeLaEscuadra`, `FinalPosicionDelTanque`, `FinalSubtitulo`, `FinalSegundoDeInicio`, `EmbosCohetesLanzados`, `EmbosTiradoresVivos`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Guardado.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ProgramarAutoguardado` |  | `void` | `string motivo, float demora = 1.5f` | 25 |
| `FijarRelojEfectivoParaPrueba` |  | `void` | `float s` | 65 |
| `AlRestaurarPartida` |  | `void` | `PartidaGuardadaDatos d` | 68 |
| `ResumenDeProgreso` |  | `string` | — | 148 |

**Propiedades:** `MotivoAutoPendiente`, `AutoguardadoPendiente`, `TerminalEnPieYSolida`, `TerminalSinRastro`, `MuroDeSalidaSigueEnPie`, `ColliderDelMuroDeSalida`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Huida.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PistaDeLanzacohetes` |  | `string` | `Soldier yo` | 45 |
| `Embarcar` |  | `void` | — | 71 |
| `CandidatosContraElTanque` |  | `List<Soldier>` | — | 152 |
| `DespejarRutaDelTanque` |  | `int` | — | 248 |
| `InstalarMetralletaConIA` |  | `TurretAI` | — | 338 |
| `DistanciaARuta` |  | `float` | — | 519 |

**Propiedades:** `OrdenesContraElTanque`, `PropsDespejadosDeLaRuta`, `RutaDespejadaPorLotes`, `AutosSimultaneosEfectivos`, `AutosVivosAhora`, `MaximoDeAutosVivos`, `RutaTerminadaAntesDeTiempo`, `DestrabadasDelTanque`, `RescatesDelTanque`, `HeridasAbordo`, `SoldadosPerdidosAbordo`, `SegundosSinBajas`, `FactorDePresion`, `SegundosFueraDeRuta`, `EnLlegada`, `BajaronDelTanque`, `AutosPorDelante`, `TanquesEnemigosCreados`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Infiltrar.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TorresCaidas` |  | `int` | `TorreDestruible.Tipo tipo` | 81 |
| `LineaDeSubobjetivos` |  | `string` | `int vivos` | 93 |

**Propiedades:** `ReflectoresRotos`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Jefe.cs`

**Tipos:** `enum SubfaseHuida`, `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SaltearJefeYReparacion` |  | `void` | — | 492 |

**Propiedades:** `RecordatoriosDeLaToma`, `SegundosConLaSalidaAbierta`, `MotivoDeLaToma`, `SubfaseDeHuida`, `Jefe`, `Reparacion`, `TomaDelJefeActiva`, `TomaDelJefeHecha`, `ReparacionCompletada`, `OleadasDeReparacionLanzadas`, `EnemigosDeLasOleadas`, `CamionetasDeReparacion`, `RelojDeSubfase`, `LineaDeNoRetrocesoZ`, `RetrocesosImpedidos`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Mando.cs`

**Tipos:** `class OperacionDirector`, `class OleadaDelMando`, `struct Vacio`, `struct GuiaDePaso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TiempoDeLanzamiento` |  | `float` | `float total` | 106 |
| `Pendientes` |  | `int` | `OperacionDirector d` | 108 |
| `VidaTotalDelBando` | static | `float` | — | 129 |
| `FactorDeVidaDeLaOleada` | static | `float` | `float vidaTotal` | 136 |
| `CantidadEscalada` | static | `int` | `int baseN, float factor` | 137 |
| `TomarLaRadioPorPrueba` |  | `void` | `bool ubicarSolos = false` | 209 |
| `OrdenarOperarLaRadio` |  | `bool` | `IReadOnlyList<Soldier> seleccion, out string motivo` | 509 |
| `RelevarOperador` |  | `void` | `Soldier nuevo` | 540 |
| `PuntosDeCoberturaDelSector` |  | `List<SectorDeDefensa.PuntoDeCobertura>` | `int i` | 939 |
| `GuiaDelPaso` |  | `bool` | `out GuiaDePaso g` | 1161 |

**Propiedades:** `MandoActivo`, `RelojEfectivo`, `RelojDelMandoCorre`, `MotivoDeLaPausa`, `SaltoDePrueba`, `UnidadA`, `UnidadC`, `MedicoDeApoyo`, `Milicianos`, `PasoHecho`, `PasoActualDelMando`, `CampanarioOcupado`, `SectoresCaidosTotales`, `CoberturasAutomaticas`, `OleadasDelMandoLanzadas`, `OleadasDelMandoAnunciadas`, `OleadasDelMando`, `ForzarHud`, `Vivos`, `VehiculosVivos`, `OperadorPendiente`, `ESostenidaParaSoltar`, `PendientesDelMando`, `AnillosDeGuia`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Mansion.cs`

**Tipos:** `class OperacionDirector`, `enum EtapaDeLaMansion`, `class SpawnMansion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SaltarAlSegundoPisoPorPrueba` |  | `void` | — | 426 |

**Propiedades:** `MansionActiva`, `EtapaMansion`, `CineDeMansionEnCurso`, `MansionEnemigosCreados`, `MilicianosLiberados`, `HeliDeLaAzotea`, `MansionNivelDelJugador`, `PropsQuitadosDelInterior`, `EnemigosBajadosPorEscalera`, `EnemigosRescatadosDeUnAtasco`, `RejaAbierta`, `LiberandoMilicianos`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Mitad.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MitadDeLaCantidad` | static | `int` | `int n` | 45 |

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Plaza.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EntradaDelMapa` | static | `Vector3` | `int i` | 40 |

**Propiedades:** `CivilDeLaPlaza`, `CivilVivo`, `VidaDelCivilPorcentaje`, `AzoteasActivadas`, `FrancotiradoresDeAzotea`, `FrancotiradoresVivos`, `CentroDeLaPlaza`, `AliadosQueVolvieron`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Puestos.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ContarVolados` |  | `int` | — | 69 |
| `GuardiasDeLosPuestos` |  | `List<Soldier>` | — | 77 |
| `AlTerminarIntro` |  | `void` | — | 343 |

**Propiedades:** `ContraatacantesActivados`, `CamionetasDePuestosCreadas`, `CargasRequeridas`, `CamionetasDePuestosVivas`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.Resistir.cs`

**Tipos:** `class OperacionDirector`

**Propiedades:** `CoberturasDeLaPlaza`, `RefuerzosCreados`, `RefuerzosVivos`, `PendientesDeLaCiudad`, `LiberadosEscalonados`, `ProximaOleadaDeLaCiudadEn`, `FlechaHeli`, `BaseInteractuable`, `ConfirmacionesDeBase`, `VelocidadHeli`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.TerminalDeCeldas.cs`

**Tipos:** `class OperacionDirector`

**Propiedades:** `TerminalDeCeldas`, `LucesApagadasDelPiso`, `PosTerminalDeCeldas`, `PosDeUsoDeLaTerminal`, `PosDelRomboDeLaTerminal`, `TerminalEnPared`, `DiagnosticoDeParedes`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.TomaFinal.cs`

**Tipos:** `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TiradoresDisparandoEnPantalla` |  | `int` | `float ventana = 1f` | 38 |

**Propiedades:** `TomaFinalActiva`, `CamaraFinal`, `TiradoresFinales`, `DisparosDeLaTomaFinal`, `FigurantesDeLaTomaFinal`, `DistanciaInicialCamaraHeli`, `DistanciaMaximaCamaraHeli`, `DistanciaCamaraHeli`, `AlturaDeCamaraSobrePiso`, `TomaFinalEnLaAzotea`, `ExplosionesDeLaToma`

## `Assets/_Project/Scripts/Operacion/OperacionDirector.cs`

**Tipos:** `enum FaseOperacion`, `class PuestoDeVoladura`, `class OleadaDeReserva`, `class OperacionDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TituloObjetivo` | static | `string` | `int n, string nombre` | 125 |
| `Indice` | static | `int` | `FaseOperacion f` | 131 |
| `CargadoresPorDificultad` | static | `int` | `NivelDificultad n` | 174 |
| `CargadoresPorDificultad` | static | `int` | — | 183 |
| `EscuadraDeLaOperacion` | static | `List<Soldier>` | — | 273 |
| `AliadosAEvacuar` | static | `List<Soldier>` | `bool soloVivos = true` | 277 |
| `EntrarFase` |  | `void` | `FaseOperacion f` | 302 |
| `GuiaPermitida` |  | `bool` | `out Vector3 objetivo` | 493 |
| `ObjetivoDelAnillo` |  | `bool` | `out Transform objetivo, out float radioDeUso, out string cartel` | 526 |
| `Perder` |  | `void` | `string motivo` | 596 |
| `CapturarEstado` |  | `void` | `Dictionary<string, string> kv` | 620 |
| `RestaurarEstado` |  | `void` | `Dictionary<string, string> kv` | 672 |
| `SaltarA` |  | `void` | `FaseOperacion destino, bool teletransportar = true, int subfase = 0` | 757 |
| `SaltarAPuesto` |  | `void` | `int indice` | 815 |
| `TeletransportarEscuadra` |  | `void` | `Vector3 punto, Quaternion rot` | 844 |

**Propiedades:** `Instancia`, `Activo`, `Fase`, `PuestoActual`, `Reloj`, `EnTanque`, `AutosDestruidos`, `AutosCreados`, `TrayectoRestante`, `ResistenciaRestante`, `HeliAterrizo`, `HeliEnLaZona`, `SubiendoAlHeli`, `ScriptHeli`, `Motivo`, `Subfase`, `OcultadosConOnda`, `SeguimientosAutomaticos`, `ClaveEstado`

## `Assets/_Project/Scripts/Operacion/OperacionHud.cs`

**Tipos:** `class OperacionHud`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `OperacionHud` | — | 29 |
| `Objetivo` |  | `void` | `string tit, string det, float progreso01, Color color` | 183 |
| `Subobjetivos` |  | `void` | `string linea` | 226 |
| `AlternarPasos` |  | `void` | — | 250 |
| `Pasos` |  | `void` | `string[] pasos, int actual` | 252 |
| `BarraDeJefe` |  | `void` | `string nombre, float frac` | 308 |
| `OcultarBarraDeJefe` |  | `void` | — | 350 |
| `Iluminado` |  | `void` | `bool si` | 367 |
| `Timer` |  | `void` | `string etiqueta, int segundos, Color color` | 406 |
| `OcultarTimer` |  | `void` | — | 412 |
| `Prompt` |  | `void` | `string texto, float progreso01 = -1f` | 418 |
| `Aviso` |  | `void` | `string texto, float segundos = 3.5f` | 428 |

**Propiedades:** `Instancia`, `TextoTitulo`, `TextoDetalle`, `TextoPrompt`, `TextoTimer`, `TextoSubobjetivo`, `TextoPasos`, `PasosPlegados`, `BarraDeJefeVisible`, `TextoJefe`, `FraccionDeJefe`, `IluminadoVisible`, `TextoIluminado`, `AlfaDeIluminacion`

## `Assets/_Project/Scripts/Operacion/OperacionTerminal.cs`

**Tipos:** `class OperacionTerminal`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EMantenida` | static | `bool` | — | 47 |
| `EToque` | static | `bool` | — | 48 |
| `TickDeBloqueo` |  | `void` | `float dt` | 72 |
| `ForzarDesbloqueo` |  | `void` | — | 101 |
| `PuedeOperar` |  | `bool` | `Soldier s` | 119 |
| `GetPrompt` |  | `string` | `PlayerInputDriver player` | 131 |
| `CanInteract` |  | `bool` | `PlayerInputDriver player` | 132 |
| `Interact` |  | `void` | `PlayerInputDriver player` | 133 |
| `ElegirOperador` |  | `Soldier` | `IList<Soldier> candidatos` | 135 |
| `EnviarA` |  | `bool` | `Soldier s, out string motivo` | 163 |
| `Enganchar` |  | `void` | `Soldier s` | 327 |
| `Avanzar` |  | `void` | `float dt, Soldier quien = null` | 347 |
| `ResetearProgreso` |  | `void` | — | 367 |

**Propiedades:** `DuracionEfectiva`, `Progreso01`, `Completo`, `Habilitado`, `Operador`, `Asignado`, `UltimoMensaje`, `Restantes`, `Bloqueada`, `SaltoLaSalvaguarda`, `NombreParaOrden`, `QuienDebe`, `Raiz`, `VerboDeUso`, `FrecuenciaDePulso`

## `Assets/_Project/Scripts/Operacion/OperacionTextoMundo.cs`

**Tipos:** `class OperacionTextoMundo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AsignarATodos` |  | `void` | — | 63 |

**Propiedades:** `TextosCorregidos`

## `Assets/_Project/Scripts/Operacion/PerroEnemigo.cs`

**Tipos:** `class PerroEnemigo`, `enum Fase`, `class NavMeshPathCache`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Retrasar` |  | `void` | `float segundos` | 65 |
| `Puesto` |  | `Vector3` | `Soldier blanco` | 73 |
| `Aplicar` | static | `PerroEnemigo` | `Soldier s` | 128 |
| `Ladrar` |  | `void` | `bool corto` | 408 |
| `SiguientePunto` |  | `Vector3` | `Vector3 desde, Vector3 meta` | 498 |

**Propiedades:** `Creados`, `Camino`, `Estado`, `Ladridos`, `Saltos`, `Mordidas`, `Pasos`, `VelocidadActual`, `VelocidadMaxima`, `Modelo`, `Blanco`, `ProgresoDelSalto`, `Replanes`, `Parciales`, `SinCamino`, `Atascos`

## `Assets/_Project/Scripts/Operacion/PlantasDeLaMansion.cs`

**Tipos:** `class PlantasDeLaMansion`

**Propiedades:** `Activa`, `NivelMostrado`, `Ocultos`, `Candidatos`

## `Assets/_Project/Scripts/Operacion/PolvoDelDesierto.cs`

**Tipos:** `class PolvoDelDesierto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Armar` | static | `void` | `Transform[] ruta` | 54 |

**Propiedades:** `Emisor`, `Remolinos`

## `Assets/_Project/Scripts/Operacion/PortonBlindadoAnimado.cs`

**Tipos:** `class PortonBlindadoAnimado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DejarAbierto` |  | `void` | — | 34 |
| `Cerrar` |  | `void` | — | 44 |
| `Volar` |  | `void` | — | 53 |

**Propiedades:** `Abierto`, `Abriendo`

## `Assets/_Project/Scripts/Operacion/PortonDeMansion.cs`

**Tipos:** `class PortonDeMansion`, `class AjustarObstaculo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Abrir` |  | `void` | — | 15 |
| `Cerrar` |  | `void` | — | 16 |
| `Ajustar` | static | `void` | `NavMeshObstacle o, Collider c` | 44 |
| `TallarSetosYPilares` | static | `int` | — | 54 |

**Propiedades:** `Abierto`, `Avance`, `Creados`

## `Assets/_Project/Scripts/Operacion/PuntoDebilDelHalcon.cs`

**Tipos:** `class PuntoDebilDelHalcon`

**Propiedades:** `EnCurso`, `Iluminado`

## `Assets/_Project/Scripts/Operacion/RampaCaminable.cs`

**Tipos:** `class RampaCaminable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Superficie` |  | `bool` | `Vector3 p, out float y` | 33 |
| `NormalDeLaSuperficie` |  | `Vector3` | — | 50 |
| `SosteniendoA` | static | `bool` | `Vector3 p, float pivoteSobrePiso, out RampaCaminable rampa, out float ` | 64 |
| `AjustarAlMoverse` | static | `bool` | `Transform t, SoldierMotor m` | 111 |

**Propiedades:** `Todas`, `SoldadosEnRampa`

## `Assets/_Project/Scripts/Operacion/ReaccionAlDano.cs`

**Tipos:** `class ReaccionAlDano`, `struct Pendiente`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Registrada` | static | `bool` | `int victimaId` | 58 |
| `ReiniciarMedicion` | static | `void` | — | 63 |
| `Activar` | static | `void` | — | 68 |
| `Desactivar` | static | `void` | — | 76 |
| `Tick` | static | `void` | `float dt` | 124 |

**Propiedades:** `Activa`, `Aplicadas`, `Testigos`, `Descartadas`, `Senales`, `UltimaReaccionSegundos`, `RelojDeSenal`, `MenorSeparacionEntreSenales`, `MaximoPorVentana`, `Reloj`, `VictimasRegistradas`, `Pendientes`

## `Assets/_Project/Scripts/Operacion/ReflectorVigia.cs`

**Tipos:** `class ReflectorVigia`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EstaAlumbrando` |  | `bool` | `Soldier s` | 271 |
| `RomperYa` |  | `void` | — | 362 |
| `FactorDeDispersionContraIluminado` | static | `float` | `Vector3 origen, Vector3 direccion` | 373 |
| `Iluminado` | static | `bool` | `Soldier s` | 389 |

**Propiedades:** `Todos`, `Rotos`, `UltimoAlumbradoDelPoseidoT`, `PoseidoIluminado`, `EstaRoto`, `Blanco`, `Siguiendo`, `Alertas`, `Luz`, `DireccionDelHaz`, `OperadorVivo`, `CaidosPorLaPata`, `HazVisible`, `LargoActualDelHaz`

## `Assets/_Project/Scripts/Operacion/ReparacionDeTanque.cs`

**Tipos:** `class ReparacionDeTanque`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `ReparacionDeTanque` | `Vehicle tanque` | 48 |
| `BuscarFlanqueador` | static | `Soldier` | — | 73 |
| `EnemigosCerca` | static | `int` | `Vector3 punto, float radio` | 87 |
| `CompletarYa` |  | `void` | — | 209 |
| `FijarProgreso` |  | `void` | `float p` | 217 |

**Propiedades:** `Activa`, `Tanque`, `Reparador`, `Progreso01`, `Pausada`, `MotivoDePausa`, `Completa`, `ElJugadorRepara`, `SegundosPausados`, `AvisosBajoFuego`, `Intervalos`, `TextoDeBarra`, `Bloqueado`, `Reposiciones`

## `Assets/_Project/Scripts/Operacion/SectorDeDefensa.cs`

**Tipos:** `class SectorDeDefensa`, `enum Estado`, `struct PuntoDeCobertura`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Contiene` |  | `bool` | `Vector3 p, float margen = 0f` | 39 |
| `Mostrar` |  | `void` | `bool si` | 168 |
| `PuntosDeCobertura` |  | `List<PuntoDeCobertura>` | `int max = 4` | 183 |

**Propiedades:** `Amenazado`, `Caido`, `AliadosDentro`, `SegundosVacio`, `SegundosRecuperando`, `Indice`, `Centro`, `PuntoCaminable`, `Situacion`, `ColorActual`, `Dibujado`, `AlfaActual`, `AlfaMaximoPintado`

## `Assets/_Project/Scripts/Operacion/TanqueJefe.cs`

**Tipos:** `class TanqueJefe`, `enum Estado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Preparar` | static | `TanqueJefe` | `Vehicle v` | 118 |
| `AplicarVidaMaxima` | static | `void` | `Vehicle v` | 136 |
| `Reposo` |  | `void` | — | 145 |
| `Despertar` |  | `void` | `Vector3[] puntosDePatrulla` | 159 |
| `Soltar` |  | `void` | — | 178 |
| `AdosarCarga` |  | `void` | — | 342 |
| `BajarTripulacion` |  | `void` | — | 392 |
| `RendirYa` |  | `void` | — | 405 |

**Propiedades:** `ReparadoEnLaCarrera`, `Instancia`, `Situacion`, `Vehiculo`, `Canonazos`, `BalasDeMetralla`, `BalasAbsorbidas`, `CartelesDeBalas`, `CargasAdosadas`, `VelocidadActual`, `TripulacionBajo`, `AnilloActual`, `PuntoDeImpacto`, `ProgresoDeCarga01`, `Fraccion01`, `FuegoHabilitado`

## `Assets/_Project/Scripts/Operacion/TorreDestruible.cs`

**Tipos:** `class TorreDestruible`, `enum Tipo`, `class VuelcoDeTorre`, `class PuestoElevado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Matar` | static | `void` | `Soldier s, int atacante` | 120 |
| `CaerYa` |  | `void` | — | 170 |
| `Montar` | static | `void` | `Soldier s, Vector3 pies, float yaw` | 238 |

**Propiedades:** `Todas`, `Marca`, `EstaCaida`, `Cayendo`, `Vida`, `VidaMaxima`, `Cima`, `AlturaDeLaCima`

## `Assets/_Project/Scripts/Operacion/UiDeInteraccion.cs`

**Tipos:** `class UiDeInteraccion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Marcar` | static | `void` | — | 12 |

**Propiedades:** `Activa`

## `Assets/_Project/Scripts/Operacion/UmbralDelBlindado.cs`

**Tipos:** `class UmbralDelBlindado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Cruzo` | static | `bool` | `float z, float umbral = OperacionDirector.ZParaLaToma` | 35 |
| `Asegurar` | static | `UmbralDelBlindado` | `float z, float x = 0f` | 57 |
| `Apagar` | static | `void` | — | 72 |
| `Quitar` | static | `void` | — | 80 |
| `Tick` |  | `void` | `float dt` | 180 |

**Propiedades:** `Instancia`, `CreadasEnLaPartida`, `Activa`, `Z`, `EnFundido`, `TextoMostrado`, `RenderersEncendidos`, `Alfa`

## `Assets/_Project/Scripts/Operacion/VentanaDeAntitanque.cs`

**Tipos:** `class VentanaDeAntitanque`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Activar` | static | `Soldier` | `System.Collections.Generic.IEnumerable<Soldier> escuadra` | 27 |
| `Mostrar` | static | `void` | `Soldier s` | 40 |
| `Ocultar` | static | `void` | — | 58 |

**Propiedades:** `Actual`, `Visible`, `TextoActual`

## `Assets/_Project/Scripts/Operacion/VozDeCinematica.cs`

**Tipos:** `class VozDeCinematica`, `struct Linea`, `class DialogoView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clip` | static | `AudioClip` | `Linea l` | 54 |
| `Decir` | static | `bool` | `Linea l` | 59 |
| `Callar` | static | `void` | — | 68 |
| `Crear` | static | `DialogoView` | — | 79 |
| `Mostrar` |  | `void` | `string quien, string linea, float segundos` | 112 |
| `Ocultar` |  | `void` | — | 119 |
| `Validar` | static | `List<string>` | `bool exigirClips = false` | 131 |

**Propiedades:** `Actual`, `Hablando`, `TextoVisible`, `Visible`, `TextoActual`

## `Assets/E_VFX/Final/Composition/Installers/Game/AchievementInstaller.cs`

**Tipos:** `class AchievementInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 43 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Game/AchievementModel.cs`

**Tipos:** `class AchievementModel`, `class Blast`, `struct ExplosiveKill`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsUnlocked` |  | `bool` | `AchievementId id` | 86 |
| `TierOf` | static | `MedalTier` | `AchievementId id` | 92 |
| `Dispose` |  | `void` | — | 111 |
| `Covers` |  | `bool` | `Vector3 point, float margin` | 364 |

**Propiedades:** `Settings`, `UnlockedMask`

## `Assets/E_VFX/Final/Composition/Installers/Game/AchievementModelInstaller.cs`

**Tipos:** `class AchievementModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/AchievementModelTests.cs`

**Tipos:** `class AchievementModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 26 |
| `TearDown` |  | `void` | — | 34 |
| `AllTwelve_UnlockOnce_EvenWhenEverythingHappensTwice` |  | `void` | — | 102 |
| `Tiers_FollowTheTable` |  | `void` | — | 114 |
| `PrimeraSangre_WithTheFirstKill` |  | `void` | — | 140 |
| `Tirador_NeedsFiveHeadshotKills` |  | `void` | — | 147 |
| `Furia_OnlyWithFuryActive` |  | `void` | — | 162 |
| `DobleAndTripleBaja_AndATripleAloneGivesBoth` |  | `void` | — | 171 |
| `Granadero_TwoKillsWithOneGrenade_ExplosionFirst` |  | `void` | — | 179 |
| `Granadero_KillsBeforeTheExplosionNotice_AlsoCount` |  | `void` | — | 191 |
| `Granadero_DoesNotCount_OutsideRadiusOrWindow_OrOtherSources_OrBullets` |  | `void` | — | 201 |
| `Granadero_AnotherSoldiersGrenade_DoesNotCount` |  | `void` | — | 219 |
| `Demoledor_NeedsTenDestroyed` |  | `void` | — | 229 |
| `Apagon_Derribatorres_Medico` |  | `void` | — | 242 |
| `Cazatanques_PlayerOrUnknownInstigator_ButNotAnotherSoldier` |  | `void` | — | 259 |
| `RequireKnownInstigator_RejectsUnknownAuthors` |  | `void` | — | 268 |
| `Veterano_OnlyForTheOperation_UnlessAnyTrack` |  | `void` | — | 283 |
| `OthersKills_DoNotCount` |  | `void` | — | 295 |
| `ProfileLoaded_PreventsAnnouncingWhatWasAlreadyUnlocked_AndAReloadOfZeroAllowsItAgain` |  | `void` | — | 307 |
| `Store_SavesEachUnlock_AndWhatItAlreadyHadIsNotAnnounced` |  | `void` | — | 320 |
| `HardResync_ResetsCounters_ButKeepsUnlocks` |  | `void` | — | 339 |
| `SectorLoaded_DoesNotResetCounters` |  | `void` | — | 360 |
| `Settings_InvalidThresholds_FallBackToTheTable` |  | `void` | — | 371 |
| `Dispose_Unsubscribes` |  | `void` | — | 386 |

## `Assets/E_VFX/Final/Model/Game/AchievementSettings.cs`

**Tipos:** `struct AchievementSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `AchievementSettings` | — | 68 |
| `Resolved` |  | `AchievementSettings` | — | 87 |

## `Assets/E_VFX/Final/Tests/EditMode/Architecture/ArchitectureTests.CatalogoV2.cs`

**Tipos:** `class ArchitectureTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EffectRoster_MatchesSeeds` |  | `void` | — | 28 |
| `LogroSeeds_AreTheTen` |  | `void` | — | 76 |
| `UsoEnJuego_IsCompleteAndConsistent` |  | `void` | — | 143 |

## `Assets/E_VFX/Final/Tests/EditMode/Architecture/ArchitectureTests.Integracion.cs`

**Tipos:** `class ArchitectureTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnlyIntegrationFolder_NamesSP` |  | `void` | — | 52 |
| `Legacy_DoesNotKnowVfx` |  | `void` | — | 65 |
| `LegacyFingerprint_Matches` |  | `void` | — | 97 |
| `Bridge_IsReadOnly` |  | `void` | — | 117 |
| `Adapters_PublishOnlyCommands` |  | `void` | — | 157 |
| `Adapters_AreHumble` |  | `void` | — | 179 |
| `Bridge_HasSingleLoop` |  | `void` | — | 214 |
| `Bridge_DisposesSubscriptions` |  | `void` | — | 237 |
| `BridgeLogic_IsSceneFree` |  | `void` | — | 291 |
| `Scope_OneOwnerPerFact` |  | `void` | — | 308 |
| `Legacy_ScenesHaveNoVfx` |  | `void` | — | 391 |
| `IntegrationOff_HasSingleEntryPoint` |  | `void` | — | 420 |
| `Bridge_SingleResourceLoad` |  | `void` | — | 456 |
| `Settings_DoNotUsePlayerPrefs` |  | `void` | — | 484 |
| `IntegrationSP_HasNoAsmdef` |  | `void` | — | 495 |
| `IntegrationSP_UsesOwnNamespace` |  | `void` | — | 515 |
| `IntegrationSP_NoObsoleteFindsNorOwnSingletons` |  | `void` | — | 563 |
| `NewObjects_UseVfxfPrefix` |  | `void` | — | 616 |

## `Assets/E_VFX/Final/Tests/EditMode/Architecture/ArchitectureTests.cs`

**Tipos:** `class ArchitectureTests`, `struct TextRule`, `class AsmdefFile`, `class AsmdefVersionDefine`, `class AsmdefExpectation`, `class MiniJson`, `class SchemaValidator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asmdefs_MatchReferenceMatrix` |  | `void` | — | 171 |
| `Asmdefs_UseNamesNotGuids` |  | `void` | — | 218 |
| `Model_HasNoForbiddenApis` |  | `void` | — | 245 |
| `View_DoesNotKnowDomain` |  | `void` | — | 271 |
| `Controller_DoesNotKnowViewOrModel` |  | `void` | — | 289 |
| `NoGlobalLookups` |  | `void` | — | 304 |
| `ShaderGlobals_OnlyFromAllowedTypes` |  | `void` | — | 326 |
| `Views_DoNotInstantiateMaterials` |  | `void` | — | 347 |
| `Views_UseContextClock` |  | `void` | — | 371 |
| `NoMutableStatics` |  | `void` | — | 385 |
| `NoSingletons` |  | `void` | — | 426 |
| `Messages_AreReadonlyStructs` |  | `void` | — | 472 |
| `Messages_HaveConstructorWithAllFieldsInOrder` |  | `void` | — | 491 |
| `Views_InheritCueViewBehaviour` |  | `void` | — | 544 |
| `EveryEffect_HasFullSlice` |  | `void` | — | 570 |
| `Seeds_MatchSchema` |  | `void` | — | 621 |
| `NoStrayScripts` |  | `void` | — | 751 |
| `GeneratedFolders_OnlyGenerated` |  | `void` | — | 781 |
| `Runtime` | static | `AsmdefExpectation` | `string path, string name, bool noEngineReferences, params string[] ref` | 1455 |
| `Editor` | static | `AsmdefExpectation` | `string path, string name, string rootNamespace, string[] references` | 1460 |
| `Tests` | static | `AsmdefExpectation` | `string path, string name, bool editorOnly, string[] references` | 1465 |
| `Compare` |  | `void` | `AsmdefFile actual, List<string> violations` | 1477 |
| `Parse` | static | `object` | `string text` | 1549 |
| `Validate` |  | `List<string>` | `object instance` | 1839 |

**Propiedades:** `Path`, `Unsupported`

## `Assets/E_VFX/Final/Tests/Game/EditMode/AudioLicenses/AudioLicenseTests.cs`

**Tipos:** `class AudioLicenseTests`, `class Row`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EveryDownloadedClip_HasARowInLicencias` |  | `void` | — | 159 |
| `EveryRow_HasItsFile_ALicenceFromTheAcceptedList_AndASource` |  | `void` | — | 167 |
| `LicenciasJson_ListsEveryClip_AndTheHashOfTheDeliveredFileMatches` |  | `void` | — | 199 |
| `TotalSize_IsUnder25MB` |  | `void` | — | 255 |
| `EveryClipOfThePlan_Exists` |  | `void` | — | 271 |
| `EveryDownloadedClip_IsAccountedForByThePlan` |  | `void` | — | 297 |
| `EveryActiveSoundId_ResolvesToAClipThatExists` |  | `void` | — | 314 |
| `TheCheck_FailsForAClipWithoutARow` |  | `void` | — | 354 |

## `Assets/E_VFX/Final/Audio/Runtime/AudioService.cs`

**Tipos:** `class AudioService`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryResolve` |  | `bool` | `SoundId id, out SoundRule source, out float pitchMultiplier, out float` | 123 |
| `LastVariantOf` |  | `int` | `SoundId id` | 137 |
| `Dispose` |  | `void` | — | 408 |

**Propiedades:** `PlayedCount`, `DroppedByCooldown`, `DroppedByVoices`, `DroppedDisabled`, `DroppedNoClip`, `DroppedSilent`, `SinkRefusedCount`, `DroppedLoops`, `PeakVoices`, `ActiveVoices`, `ActiveLoops`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Audio/AudioServiceTests.cs`

**Tipos:** `class AudioServiceTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 24 |
| `TearDown` |  | `void` | — | 33 |
| `OneShot_PlaysExactlyOneVoicePerCue` |  | `void` | — | 59 |
| `OneShot_PassesChannelSpatialPriorityPositionAndScaledVolume` |  | `void` | — | 72 |
| `Cooldown_DropsTheSecondShotInsideTheWindow` |  | `void` | — | 94 |
| `Cooldown_IsPerSound` |  | `void` | — | 113 |
| `MaxSimultaneous_LimitsVoicesOfOneSoundUntilTheyEnd` |  | `void` | — | 128 |
| `MaxTotalVoices_CapsEverythingTheServicePlays` |  | `void` | — | 147 |
| `ThirtyImpactsInOneSecond_NeverExceedTheBankMaximum` |  | `void` | — | 166 |
| `DisabledRule_IsSilentAndDoesNotUseTheFallback` |  | `void` | — | 185 |
| `UnknownSoundOrNone_PlaysNothingAndDoesNotThrow` |  | `void` | — | 199 |
| `ZeroVolume_PlaysNothing` |  | `void` | — | 211 |
| `SinkRefusal_IsCountedAndDoesNotStartTheCooldown` |  | `void` | — | 223 |
| `Variants_NeverRepeatTheLastOne_AndCoverAll` |  | `void` | — | 241 |
| `PitchVariation_StaysInsideTheRange` |  | `void` | — | 264 |
| `Fallback_BorrowsTheClipsOfAnotherSoundWithLowerPitch` |  | `void` | — | 286 |
| `Fallback_WithoutTargetOrCycle_PlaysNothing` |  | `void` | — | 307 |
| `ShellWhistle_InThePlan_ResolvesToFlareLaunchLowerPitch` |  | `void` | — | 320 |
| `Loop_StartsOnceByKeyAndUpdatesInPlace` |  | `void` | — | 338 |
| `Loop_Off_StopsThatKeyOnly` |  | `void` | — | 352 |
| `Loop_Off_ReachesTheSinkEvenIfTheSoundIsDisabled` |  | `void` | — | 366 |
| `Loop_RespectsTheLoopCap` |  | `void` | — | 379 |
| `Loop_DisabledRule_DoesNotStart` |  | `void` | — | 396 |
| `Loop_ZeroVolumeStopsAKnownLoop` |  | `void` | — | 409 |
| `ResetCue_StopsAllLoopsAndClearsVoices` |  | `void` | — | 422 |
| `Dispose_UnsubscribesAndStopsLoops` |  | `void` | — | 439 |
| `Constructor_RejectsNulls` |  | `void` | — | 457 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Audio/AudioTestKit.cs`

**Tipos:** `class FakeAudioSink`, `struct Shot`, `struct Loop`, `class FakeSoundBank`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PlayOneShot` |  | `bool` | `AudioClip clip, Vector3 position, AudioChannel channel, AudioSpatial s` | 39 |
| `SetLoop` |  | `void` | `int key, AudioClip clip, Vector3 position, AudioChannel channel, float` | 55 |
| `StopLoop` |  | `void` | `int key` | 61 |
| `StopAllLoops` |  | `void` | — | 67 |
| `Add` |  | `FakeSoundBank` | `SoundRule rule` | 83 |
| `TryGet` |  | `bool` | `SoundId id, out SoundRule rule` | 89 |
| `Rule` | static | `SoundRule` | `SoundId id, int variants, float length = 1f` | 95 |
| `FromPlan` | static | `FakeSoundBank` | `SoundBankProfile profile, float length = 1f` | 107 |

**Propiedades:** `MaxTotalVoices`, `MaxLoops`

## `Assets/E_VFX/Final/Model/Shared/BallisticsModel.cs`

**Tipos:** `enum BallisticsMode`, `struct BallisticsSettings`, `class BallisticsModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `BallisticsSettings` | — | 39 |
| `WithDefaults` |  | `BallisticsSettings` | — | 52 |
| `Dispose` |  | `void` | — | 101 |

**Propiedades:** `Settings`, `ShotCount`

## `Assets/E_VFX/Final/Composition/Installers/Models/BallisticsModelInstaller.cs`

**Tipos:** `class BallisticsModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/BallisticsModelTests.cs`

**Tipos:** `class BallisticsModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 22 |
| `TearDown` |  | `void` | — | 32 |
| `Hitscan_ResolvesByRaycast_ImpactAndDamage` |  | `void` | — | 56 |
| `Hitscan_SceneryHit_ImpactWithoutDamage` |  | `void` | — | 82 |
| `Hitscan_Miss_TracerToMaxDistance_NoImpact` |  | `void` | — | 97 |
| `Tracer_EndsAtHitPoint_WithShotSpeed` |  | `void` | — | 110 |
| `Tracer_ZeroSpeedUsesDefault` |  | `void` | — | 123 |
| `Tracer_EveryNShots` |  | `void` | — | 133 |
| `Tracer_PublishedBeforeImpact` |  | `void` | — | 146 |
| `Ex04_HundredShots_HundredTracers` |  | `void` | — | 161 |
| `Hitscan_IgnoresBulletHit` |  | `void` | — | 176 |
| `ExternalHits_BulletHitResolvesWithoutDamage` |  | `void` | — | 186 |
| `ExternalHits_ShotFiredOnlyGivesTracer` |  | `void` | — | 203 |
| `ZeroDirection_IsDiscarded` |  | `void` | — | 217 |
| `ZeroDamage_UsesDefaultDamage` |  | `void` | — | 229 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 240 |
| `Dispose_Unsubscribes` |  | `void` | — | 251 |

## `Assets/E_VFX/Final/View/Base/BillboardY.cs`

**Tipos:** `class BillboardY`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Face` |  | `bool` | — | 20 |

## `Assets/E_VFX/Final/View/Effects/ShTr04_CharcoSangre/BloodPoolDecalView.cs`

**Tipos:** `class BloodPoolDecalView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `DecalProjector decalProjector, Material templateMaterial` | 75 |
| `OnRent` |  | `void` | — | 123 |
| `OnReturn` |  | `void` | — | 138 |
| `Begin` |  | `void` | `int poolId, Vector3 position, Vector3 normal, float radius, float grow` | 148 |
| `FadeOut` |  | `void` | — | 180 |
| `Refresh` |  | `void` | — | 192 |

**Propiedades:** `PoolId`, `LastGrow`, `LastDry`, `LastFade`, `IsRunning`, `OwnedMaterial`, `Projector`, `IsFinished`

## `Assets/E_VFX/Final/Model/Shared/BombardmentModel.cs`

**Tipos:** `struct BombardmentSettings`, `class BombardmentModel`, `class Shell`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `BombardmentSettings` | — | 40 |
| `WithDefaults` |  | `BombardmentSettings` | — | 56 |
| `ImpactPoints` | static | `void` | `Vector3 center, float radius, int shells, int seed, List<Vector3> outp` | 131 |
| `Dispose` |  | `void` | — | 148 |

**Propiedades:** `Settings`, `PendingCount`

## `Assets/E_VFX/Final/Composition/Installers/Models/BombardmentModelInstaller.cs`

**Tipos:** `class BombardmentModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/BombardmentModelTests.cs`

**Tipos:** `class BombardmentModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 25 |
| `TearDown` |  | `void` | — | 35 |
| `Ec01Timeline_FlareFirst_WhistlesFrom15_ImpactsBetween25And85` |  | `void` | — | 51 |
| `Sequence_FlarePrecedesEverything_AndEachShellWarnsWithLead` |  | `void` | — | 71 |
| `Points_InsideDisk` |  | `void` | — | 93 |
| `Points_DeterministicBySeed` |  | `void` | — | 111 |
| `Points_IndependentOfScopeRandom` |  | `void` | — | 122 |
| `Explosion_UsesSurfaceAndGroundFromProbe` |  | `void` | — | 157 |
| `Explosion_SamplesGroundAtImpactTime` |  | `void` | — | 180 |
| `ShellIndex_IsUniqueAcrossOverlappingRequests` |  | `void` | — | 193 |
| `Request_ZeroValuesUseDefaults` |  | `void` | — | 212 |
| `ShortDelay_WarnsImmediatelyWithRemainingTime` |  | `void` | — | 228 |
| `Dispose_CancelsPendingShells` |  | `void` | — | 244 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 261 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/BridgeSettingsAsset.cs`

**Tipos:** `class BridgeSettingsAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToSettings` |  | `SpBridgeSettings` | — | 34 |

## `Assets/E_VFX/Final/Settings/Performance/BudgetCheck.cs`

**Tipos:** `class BudgetCheck`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 29 |

**Propiedades:** `Id`, `Ok`, `Detail`, `Informative`, `Fails`

## `Assets/E_VFX/Final/Settings/Performance/BudgetVerdict.cs`

**Tipos:** `class BudgetVerdict`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `BudgetCheck check` | 38 |
| `Summary` |  | `string` | — | 47 |

**Propiedades:** `Segment`, `Checks`, `Passed`

## `Assets/E_VFX/Final/View/Effects/Ex03_ImpactosBala/BulletHoleView.cs`

**Tipos:** `class BulletHoleView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `MeshRenderer renderer` | 56 |
| `OnRent` |  | `void` | — | 88 |
| `OnReturn` |  | `void` | — | 100 |
| `Place` |  | `void` | `Vector3 point, Vector3 normal, float lift, float size, float rollDegre` | 113 |

**Propiedades:** `Generation`, `IsActive`, `CurrentOpacity`, `Normal`, `Renderer`, `IsFinished`

## `Assets/E_VFX/Final/Tests/EditMode/Core/BusTests.cs`

**Tipos:** `class BusTests`, `struct Ping`, `struct Pong`, `struct PingCue`, `class RecordingSubscription`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 22 |
| `B1_Publish_DeliversSynchronouslyInSubscriptionOrder` |  | `void` | — | 32 |
| `B1_CueBus_DeliversSynchronouslyInSubscriptionOrder` |  | `void` | — | 49 |
| `B1_HandlersOfOtherTypes_DoNotReceiveTheMessage` |  | `void` | — | 61 |
| `B2_PublishInsideHandler_IsQueuedUntilCurrentDispatchEnds_InPublishOrder` |  | `void` | — | 77 |
| `B2_ChainedPublications_AreDeliveredBreadthFirst` |  | `void` | — | 104 |
| `B3_ExactlyMaxChainedMessages_AreDeliveredWithoutError` |  | `void` | — | 133 |
| `B3_InfiniteLoop_IsCutAfter256ChainedMessages_WithOneError` |  | `void` | — | 152 |
| `B3_FanOutBeyondTheCap_DropsTheRest` |  | `void` | — | 176 |
| `B4_HandlerException_IsLoggedAndOtherHandlersStillReceive` |  | `void` | — | 198 |
| `B4_ExceptionWhileDrainingTheQueue_DoesNotDropTheRestOfTheQueue` |  | `void` | — | 216 |
| `B4_CueBus_HandlerException_IsLogged` |  | `void` | — | 242 |
| `B5_SubscribeDuringDispatch_TakesEffectFromNextMessage` |  | `void` | — | 257 |
| `B5_UnsubscribeDuringDispatch_TakesEffectFromNextMessage` |  | `void` | — | 278 |
| `B5_SubscriptionMadeDuringDispatch_ReceivesMessagesQueuedInThatDispatch` |  | `void` | — | 298 |
| `B5_HandlerDisposingItself_StillCompletesTheCurrentDispatch` |  | `void` | — | 316 |
| `B6_Publish_DoesNotAllocateInSteadyState` |  | `void` | — | 337 |
| `B6_ChainedPublish_DoesNotAllocateInSteadyState` |  | `void` | — | 361 |
| `B6_CueBus_Publish_DoesNotAllocateInSteadyState` |  | `void` | — | 391 |
| `B7_PublishFromAnotherThread_ThrowsInvalidOperationException` |  | `void` | — | 416 |
| `B7_SubscribeFromAnotherThread_ThrowsInvalidOperationException` |  | `void` | — | 425 |
| `B7_CueBus_PublishFromAnotherThread_ThrowsInvalidOperationException` |  | `void` | — | 434 |
| `B8_SubscriptionDispose_IsIdempotent` |  | `void` | — | 444 |
| `Diagnostics_CountDispatchedMessages_AndRaisePublishedInDispatchOrder` |  | `void` | — | 468 |
| `Diagnostics_ExceptionInPublishedListener_IsLoggedAndDispatchContinues` |  | `void` | — | 482 |
| `Subscribe_NullHandler_Throws` |  | `void` | — | 495 |
| `Bus_NullLog_Throws` |  | `void` | — | 502 |
| `Buses_GenericConstraintsKeepDomainMessagesAndCuesApart` |  | `void` | — | 509 |
| `CompositeSubscription_DisposesAllInReverseOrder_AndIsReusable` |  | `void` | — | 519 |
| `CompositeSubscription_OneFailingDispose_StillReleasesTheOthers` |  | `void` | — | 542 |
| `Dispose` |  | `void` | — | 644 |

**Propiedades:** `IsActive`

## `Assets/E_VFX/Final/Rendering/Fullscreen/CameraShaderGlobals.cs`

**Tipos:** `class CameraShaderGlobals`, `enum Kind`, `struct Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetFloat` |  | `void` | `int id, float value` | 40 |
| `SetVector` |  | `void` | `int id, Vector4 value` | 45 |
| `SetColor` |  | `void` | `int id, Color value` | 50 |
| `SetTexture` |  | `void` | `int id, Texture value` | 56 |
| `SetWorldPoint` |  | `void` | `int id, Vector3 worldPosition` | 62 |
| `Remove` |  | `void` | `int id` | 68 |
| `ClearAll` |  | `void` | — | 78 |
| `Contains` |  | `bool` | `int id` | 84 |
| `TryGetValue` |  | `bool` | `int id, out Vector4 value` | 93 |
| `ToCameraPoint` |  | `Vector4` | `Vector3 worldPosition` | 108 |

**Propiedades:** `Count`, `Camera`, `IsApplied`

## `Assets/E_VFX/Final/Tests/PlayMode/Base/CameraShaderGlobalsTests.cs`

**Tipos:** `class CameraShaderGlobalsTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 27 |
| `TearDown` |  | `void` | — | 36 |
| `Rig_HasGlobalsAndOutlineComponents` |  | `void` | — | 45 |
| `SetAndRemove_TrackValuesPerComponent` |  | `void` | — | 52 |
| `SetWorldPoint_IsConvertedWithItsOwnCamera` |  | `void` | — | 69 |
| `Render_AppliesOnlyDuringItsOwnCamera_AndRestoresZero` |  | `void` | — | 86 |
| `Disable_RevertsAndStopsApplying` |  | `void` | — | 108 |

## `Assets/E_VFX/Final/Config/View/Shared/CameraShakeConfig.cs`

**Tipos:** `struct CameraShakeSettings`, `class CameraShakeConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `CameraShakeSettings` | — | 49 |
| `AttenuationAt` |  | `float` | `float distance` | 55 |
| `StrengthAt` |  | `float` | `float cueStrength01, float distance` | 75 |

## `Assets/E_VFX/Final/View/Base/CameraShakeReceiver.cs`

**Tipos:** `class CameraShakeReceiver`, `struct Shake`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddShake` |  | `void` | `float strength01, float durationSeconds` | 74 |
| `ClearShakes` |  | `void` | — | 104 |
| `Step` |  | `void` | `float deltaTime` | 112 |
| `Remaining01` |  | `float` | `float exponent` | 243 |

**Propiedades:** `ActiveShakeCount`, `IsShaking`, `CurrentAmplitude01`, `AppliedOffset`

## `Assets/E_VFX/Final/View/Base/CameraShakeView.cs`

**Tipos:** `class CameraShakeView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetConfig` |  | `void` | `CameraShakeConfig value` | 26 |

**Propiedades:** `RequestedShakes`

## `Assets/E_VFX/Final/Tests/PlayMode/Support/CaptureRig.cs`

**Tipos:** `class CaptureRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LookAt` |  | `void` | `Vector3 eye, Vector3 target, float fov = 50f` | 106 |
| `Tick` |  | `void` | — | 119 |
| `Capture` |  | `Texture2D` | — | 130 |
| `SavePng` | static | `void` | `Texture2D tex, string path` | 152 |
| `Dispose` |  | `void` | — | 168 |

**Propiedades:** `Camera`, `RendererIndex`, `UsesEffectsRenderer`, `Globals`, `Outline`, `UrpActive`

## `Assets/E_VFX/Final/Composition/Installers/Game/CombustionMirrorInstaller.cs`

**Tipos:** `class CombustionMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 41 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/CombustionMirrorModel.cs`

**Tipos:** `class CombustionMirrorModel`, `enum FireState`, `class Fire`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsBurning` |  | `bool` | `EntityId id` | 51 |
| `Dispose` |  | `void` | — | 56 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Game/CombustionMirrorModelInstaller.cs`

**Tipos:** `class CombustionMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/CombustionMirrorModelTests.cs`

**Tipos:** `class CombustionMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 19 |
| `TearDown` |  | `void` | — | 26 |
| `Object_HappyPath_IgniteProgressBurnOut` |  | `void` | — | 36 |
| `SmallChanges_UnderTheStep_DoNotPublish_ButReachingFullBurnDoes` |  | `void` | — | 52 |
| `DuplicateIgnition_AndDuplicateBurnOut_ArePublishedOnce` |  | `void` | — | 65 |
| `InvertedOrder_BurningBeforeIgnited_PublishesTheIgnitionFirst` |  | `void` | — | 77 |
| `LateSamplesAfterBurnOut_AreDropped_ButANewIgnitionRestarts` |  | `void` | — | 86 |
| `BurnOutOfSomethingThatNeverBurned_IsDropped` |  | `void` | — | 100 |
| `Area_StartsAndEndsOnce` |  | `void` | — | 110 |
| `Area_WithoutDuration_UsesTheDefault_AndCanRestartWithANewIgnition` |  | `void` | — | 127 |
| `Spread_IsPublishedOncePerPair` |  | `void` | — | 141 |
| `HardResync_ForgetsFiresAndSpreads_SectorLoadedDoesNot` |  | `void` | — | 158 |
| `InvalidInput_IsDropped_AndNaNValuesKeepThePreviousOnes` |  | `void` | — | 174 |
| `Dispose_Unsubscribes` |  | `void` | — | 187 |

## `Assets/E_VFX/Final/Model/Mirror/CombustionMirrorSettings.cs`

**Tipos:** `struct CombustionMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `CombustionMirrorSettings` | — | 26 |
| `Resolved` |  | `CombustionMirrorSettings` | — | 36 |

## `Assets/E_VFX/Final/Model/Shared/CombustionModel.cs`

**Tipos:** `struct CombustionSettings`, `class CombustionModel`, `enum NodeState`, `class Node`, `struct FireArea`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `CombustionSettings` | — | 73 |
| `WithDefaults` |  | `CombustionSettings` | — | 99 |
| `Burn01Of` |  | `float` | `EntityId id` | 219 |
| `Heat01Of` |  | `float` | `EntityId id` | 225 |
| `HasIgnited` |  | `bool` | `EntityId id` | 231 |
| `IsBurning` |  | `bool` | `EntityId id` | 238 |
| `Tick` |  | `void` | `float deltaTime` | 243 |
| `Dispose` |  | `void` | — | 267 |

**Propiedades:** `Settings`, `BurningCount`, `NodeCount`, `ActiveAreaCount`

## `Assets/E_VFX/Final/Composition/Installers/Models/CombustionModelInstaller.cs`

**Tipos:** `class CombustionModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/CombustionModelTests.cs`

**Tipos:** `class CombustionModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 23 |
| `TearDown` |  | `void` | — | 30 |
| `Burn_ProgressesAtBurnRateOverFuel` |  | `void` | — | 62 |
| `Heat_RisesOnIgnition_AndDecaysInCoolSeconds` |  | `void` | — | 78 |
| `Progress_PublishedWithThresholdOf002_AndEndpoints` |  | `void` | — | 102 |
| `BurnedOut_PublishedOnce_AtFullBurn` |  | `void` | — | 127 |
| `ShOp03Loop_BurnsOutAround75_AndCoolsByTheEnd` |  | `void` | — | 147 |
| `Ignite_ByEntity_RespectsThreshold` |  | `void` | — | 174 |
| `Ignite_UnknownEntity_DoesNothing` |  | `void` | — | 192 |
| `Ignite_ByZone_OnlyInsideRadius` |  | `void` | — | 203 |
| `FireArea_IgnitesFlammablesInside` |  | `void` | — | 218 |
| `FireArea_IgnitesNodesRegisteredWhileActive` |  | `void` | — | 235 |
| `FireDamage_ToEntitiesInsideArea_InIntervals` |  | `void` | — | 250 |
| `FireDamage_NextToBurningNode_NotToFlammablesThemselves` |  | `void` | — | 277 |
| `FireDamage_OncePerEntityPerInterval` |  | `void` | — | 299 |
| `ContractConstructor_WithoutSpatialQuery_HasNoEntityDamage` |  | `void` | — | 314 |
| `Spread_FavorsDownwind` |  | `void` | — | 382 |
| `Spread_IsotropicWithoutWind` |  | `void` | — | 393 |
| `Spread_RespectsRadius` |  | `void` | — | 405 |
| `Spread_PublishesFireSpreadAndIgnition` |  | `void` | — | 428 |
| `Spread_FasterWithMoreFuel` |  | `void` | — | 448 |
| `Spread_DeterministicBySeed` |  | `void` | — | 475 |
| `Spread_IndependentOfFrameRate` |  | `void` | — | 502 |
| `Ex02Station_WindModelDrivesSpreadDownwind_WithinBudget` |  | `void` | — | 532 |
| `Budget_MaxBurningNodes` |  | `void` | — | 587 |
| `Budget_SpreadStopsWhileFull` |  | `void` | — | 615 |
| `EntityDespawned_RemovesNode` |  | `void` | — | 634 |
| `Ec02_SurfacesInsideBurn_FarOnesStayIntact` |  | `void` | — | 654 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 670 |
| `ZeroFuel_UsesDefaultFuel` |  | `void` | — | 683 |
| `Dispose_Unsubscribes` |  | `void` | — | 695 |

## `Assets/E_VFX/Final/Core/Bus/CompositeSubscription.cs`

**Tipos:** `class CompositeSubscription`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `ISubscription subscription` | 20 |
| `Dispose` |  | `void` | — | 40 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Tests/PlayMode/Base/CompositionRootTests.cs`

**Tipos:** `class CompositionRootTests`, `class TestPorts`, `class FlatGround`, `class PortProbeInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 33 |
| `TearDown` |  | `void` | — | 50 |
| `Build_RunsTheInstallers_AndBindsTheViews` |  | `void` | — | 72 |
| `Build_Twice_DoesNothingTheSecondTime` |  | `void` | — | 89 |
| `Teardown_PublishesReset_UnbindsTheViews_AndClosesTheScope` |  | `void` | — | 101 |
| `Rebuild_GivesAFreshScope_AndRebindsTheSameViewsOnce` |  | `void` | — | 118 |
| `Rebuild_DoesNotBindOldPoolInstances` |  | `void` | — | 134 |
| `Tick_AdvancesTheScopeClock_AndThePools` |  | `void` | — | 150 |
| `SetCameras_ChangesTheLiveList_WithoutRebuilding` |  | `void` | — | 167 |
| `Ports_FromTheProvider_ReachTheInstallers` |  | `void` | — | 185 |
| `MissingPort_BuildThrows_AndLeavesNothingBuilt` |  | `void` | — | 206 |
| `Destroy_TearsDown` |  | `void` | — | 226 |
| `Build_WithoutViewScope_Throws` |  | `void` | — | 238 |
| `Register` |  | `void` | `IPortRegistry registry` | 266 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 275 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 280 |
| `Install` |  | `void` | `IInstallContext context` | 295 |

## `Assets/E_VFX/Final/Catalog/ConsignaChecks.cs`

**Tipos:** `struct ConsignaChecks`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` |  | `TriState` | `int index` | 20 |
| `Set` |  | `void` | `int index, TriState value` | 39 |
| `SameAs` |  | `bool` | `in ConsignaChecks other` | 58 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Contract/ContractV2Tests.cs`

**Tipos:** `class ContractV2Tests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Counts_MatchTheContract` |  | `void` | — | 236 |
| `Messages_ImplementTheirInterface_InTheirNamespace` |  | `void` | — | 245 |
| `Messages_AreReadonlyStructs_WithOneConstructorInFieldOrder` |  | `void` | — | 255 |
| `Messages_KeepEveryArgumentInItsField` |  | `void` | — | 311 |
| `Enums_KeepTheirValues` |  | `void` | — | 343 |
| `Enums_HaveNoRepeatedValues` |  | `void` | — | 368 |
| `Ports_HaveTheirMembers` |  | `void` | — | 384 |
| `AchievementIds_AreBitsOfAnInt` |  | `void` | — | 401 |

## `Assets/E_VFX/Final/Controller/Base/ControllerBase.cs`

**Tipos:** `class ControllerBase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 55 |

## `Assets/E_VFX/Final/View/Effects/Ex05_Crateres/CraterDecalView.cs`

**Tipos:** `class CraterDecalView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex05_CrateresViewConfig viewConfig, Transform craterTransform, MeshRen` | 78 |
| `OnRent` |  | `void` | — | 114 |
| `OnReturn` |  | `void` | — | 144 |
| `Show` |  | `void` | `int craterId, Vector3 position, Vector3 normal, float cueRadius, Surfa` | 153 |
| `Grow` |  | `void` | `float cueRadius` | 187 |
| `Retire` |  | `void` | — | 205 |

**Propiedades:** `Config`, `Crater`, `CraterRenderer`, `Smoke`, `CraterId`, `IsRented`, `IsShown`, `IsRetiring`, `CueRadius`, `DrawnRadius`, `Heat`, `Opacity`, `SmokeParticles`, `IsFinished`

## `Assets/E_VFX/Final/Model/Shared/CraterModel.cs`

**Tipos:** `struct CraterSettings`, `class CraterModel`, `struct Slot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `CraterSettings` | — | 51 |
| `Resolved` |  | `CraterSettings` | — | 65 |
| `TryGetRadius` |  | `bool` | `int craterId, out float radius` | 139 |
| `Dispose` |  | `void` | — | 154 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Models/CraterModelInstaller.cs`

**Tipos:** `class CraterModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/CraterModelTests.cs`

**Tipos:** `class CraterModelTests`, `class Spy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 26 |
| `TearDown` |  | `void` | — | 33 |
| `Explosion_CreatesACraterAtItsPosition_WithNormalRadiusAndSurface` |  | `void` | — | 44 |
| `Explosion_CraterIdsAreSequential_AndNeverReused` |  | `void` | — | 62 |
| `Explosion_RadiusIsTheExplosionRadiusTimesTheScale` |  | `void` | — | 74 |
| `Explosion_RadiusIsCappedAtMaxRadius` |  | `void` | — | 86 |
| `Explosion_WithoutAUsableRadius_IsIgnored` |  | `void` | `float radius` | 101 |
| `Explosion_BelowMinPower_LeavesNoCrater` |  | `void` | `float power, bool leavesCrater` | 116 |
| `Explosion_MinPowerIsConfigurable` |  | `void` | — | 125 |
| `Explosion_AWeakOneNearACrater_DoesNotGrowIt` |  | `void` | — | 139 |
| `Merge_AnExplosionCloserThanMergeDistance_EnlargesTheSameCrater_RepublishingItWithTheSameId` |  | `void` | — | 151 |
| `Merge_KeepsThePositionNormalAndSurfaceOfTheOriginal` |  | `void` | — | 165 |
| `Merge_RadiusGrowsByTheAreaRule` |  | `void` | — | 179 |
| `Merge_ManyCloseExplosions_KeepGrowingTheSameCrater_UpToMaxRadius` |  | `void` | — | 190 |
| `Merge_AtTheCapRadius_DoesNotRepublishANoChange` |  | `void` | — | 208 |
| `Merge_AtExactlyMergeDistance_CreatesANewCrater` |  | `void` | — | 221 |
| `Merge_JustInsideMergeDistance_Merges` |  | `void` | — | 231 |
| `Merge_EnlargesTheNearestOfSeveralCandidates` |  | `void` | — | 241 |
| `Merge_MergeDistanceIsConfigurable` |  | `void` | — | 256 |
| `Merge_ADistantExplosion_CreatesANewCrater` |  | `void` | — | 269 |
| `Ring_TheSeventeenthCrater_RecyclesTheOldest_PublishingRecycledBeforeCreated` |  | `void` | — | 282 |
| `Ring_ThenKeepsRecyclingInCreationOrder` |  | `void` | — | 302 |
| `Ring_MergingDoesNotUseUpOrRefreshASlot` |  | `void` | — | 318 |
| `Ring_CapacityIsConfigurable` |  | `void` | — | 337 |
| `Ring_NeverExceedsItsCapacity_AndEveryEventIsConsistent_UnderRandomExplosions` |  | `void` | — | 353 |
| `Settings_ZeroFields_FallBackToDefaults` |  | `void` | — | 375 |
| `Settings_CapacityIsClampedToTheHardLimit` |  | `void` | — | 388 |
| `Station_Ex05_ExplosionThenAMergingOneThenAFarOne` |  | `void` | — | 401 |
| `Station_Ex05_TheSeventeenthDistinctCraterRecyclesTheOldestOne` |  | `void` | — | 420 |
| `Station_Ec01_FiveShellsInADisk_NeverMakeMoreThanFiveCraters_AndCloseOnesMerge` |  | `void` | — | 432 |
| `Dispose_ReleasesTheSubscription_AndStopsReacting` |  | `void` | — | 451 |
| `Dispose_IsIdempotent` |  | `void` | — | 463 |
| `Constructor_RejectsANullBus` |  | `void` | — | 470 |
| `Dispose` |  | `void` | — | 511 |

**Propiedades:** `Last`

## `Assets/E_VFX/Final/Core/Bus/CueBus.cs`

**Tipos:** `class CueBus`

**Propiedades:** `SubscriptionCount`, `PublishedCount`

## `Assets/E_VFX/Final/Core/Bus/CueScalerTable.cs`

**Tipos:** `class CueScalerTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `HasScaler` |  | `bool` | `Type cueType` | 60 |
| `HasRelease` |  | `bool` | `Type cueType` | 63 |

**Propiedades:** `ScalerCount`, `ReleaseCount`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Gate/CueScalerTableTests.cs`

**Tipos:** `class CueScalerTableTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Empty_PassesEverythingUnchanged_AndNothingIsARelease` |  | `void` | — | 15 |
| `Registered_ScalesOnlyItsType` |  | `void` | — | 28 |
| `ReleaseTest_DecidesPerCue` |  | `void` | — | 47 |
| `SameTypeTwice_OrNull_Throws` |  | `void` | — | 58 |

## `Assets/E_VFX/Final/Tests/PlayMode/Support/CueSpy.cs`

**Tipos:** `class CueSpy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clear` |  | `void` | — | 42 |
| `Dispose` |  | `void` | — | 47 |

**Propiedades:** `Published`

## `Assets/E_VFX/Final/View/Base/CueViewBehaviour.cs`

**Tipos:** `class CueViewBehaviour`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `in ViewContext context` | 38 |
| `Unbind` |  | `void` | — | 67 |

**Propiedades:** `SubscriptionCount`

## `Assets/E_VFX/Cursada/Tests/EditMode/CursadaAssetsTests.cs`

**Tipos:** `class CursadaAssetsTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Catalog_HasTenPrimaryEffectsTwoPerKind` |  | `void` | — | 17 |
| `Catalog_IdsAreUnique` |  | `void` | — | 37 |
| `Catalog_EveryAssetImports` |  | `void` | — | 47 |
| `Catalog_ShaderGraphsHaveShaders` |  | `void` | — | 60 |
| `PortedMaterials_HaveNoMissingShader` |  | `void` | — | 100 |
| `UrpOutput_WritesPropertiesAndRestoresThem` |  | `void` | — | 113 |
| `UrpOutput_FromBinding_NullBindingGivesNullAndLogs` |  | `void` | — | 150 |
| `Layers_FindFreeSkipsTakenAndNamedLayers` |  | `void` | — | 158 |
| `Layers_HideAndRestoreCameraMask` |  | `void` | — | 168 |

## `Assets/E_VFX/Cursada/Tests/EditMode/CursadaControllerTests.cs`

**Tipos:** `class CursadaControllerTests`, `class RecordingOutput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Apply` |  | `void` | `CursadaPass pass, bool visible, float amount01` | 20 |
| `SetUp` |  | `void` | — | 32 |
| `Controller_CueTurnsPassOnAndTickApplies` |  | `void` | — | 43 |
| `Controller_NoChange_NoOutputCalls` |  | `void` | — | 57 |
| `Controller_DisposeTurnsEverythingOffAndUnsubscribes` |  | `void` | — | 70 |
| `Director_PlayerDamageStartsDitherPulseThenEndsIt` |  | `void` | — | 82 |
| `Director_IgnoresDamageToOthers` |  | `void` | — | 107 |
| `Director_PlayerDeathPixelatesAndNewMissionClears` |  | `void` | — | 119 |
| `Director_DisposeUnsubscribes` |  | `void` | — | 139 |

## `Assets/E_VFX/Final/Integration/SP/Cursada/CursadaGameInstallers.cs`

**Tipos:** `class CursadaGameInstallers`, `class SwitchedOutput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddTo` | static | `bool` | `List<InstallerAsset> into, List<Object> created, ILog log` | 25 |
| `Apply` |  | `void` | `CursadaPass pass, bool visible, float amount01` | 50 |
| `Dispose` |  | `void` | — | 56 |
| `BuildShowcase` | static | `CursadaWorld` | `Camera main, Transform player, Vector3 origin, Quaternion facing, ILog` | 66 |

## `Assets/E_VFX/Cursada/Tests/EditMode/CursadaOutpostTests.cs`

**Tipos:** `class CursadaOutpostTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Placement_KeepsFreeSpotAndMovesAwayFromOccupied` |  | `void` | — | 18 |
| `Blink_AlternatesSidesAndNeverGoesDark` |  | `void` | — | 30 |
| `Aim_NeedsAngleAndDistance` |  | `void` | — | 39 |
| `Settings_DisabledIdsAreOff` |  | `void` | — | 47 |
| `OwnShaders_AreInResources` |  | `void` | — | 57 |
| `Director_HeavyDamageAlsoPulsesPixelate` |  | `void` | — | 64 |

## `Assets/E_VFX/Cursada/Tests/EditMode/CursadaPassModelTests.cs`

**Tipos:** `class CursadaPassModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mapping_Extremes_MatchCursadaMaterials` |  | `void` | — | 11 |
| `Mapping_ClampsAndTreatsNaNAsZero` |  | `void` | — | 23 |
| `Model_ReachesTargetWithLimitedSpeed` |  | `void` | — | 33 |
| `Model_OffGoesBackToZeroAndHides` |  | `void` | — | 47 |
| `Model_BadDeltaIsIgnored` |  | `void` | — | 58 |
| `Model_ZeroSmoothSpeedJumps` |  | `void` | — | 68 |

## `Assets/E_VFX/Final/Settings/CursadaSwitches.cs`

**Tipos:** `class CursadaSwitches`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Code` | static | `string` | `int index` | 14 |
| `Name` | static | `string` | `int index` | 19 |
| `IndexOf` | static | `int` | `string code` | 38 |

## `Assets/E_VFX/Final/Integration/SP/Logic/DamageKindRule.cs`

**Tipos:** `class DamageKindRule`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resolve` | static | `DamageKind` | `bool bullet, bool melee, bool selfInflicted, bool explosionThisFrame` | 21 |
| `Ratio01` | static | `float` | `int value, int max` | 42 |

## `Assets/E_VFX/Final/Bridge/Destructibles/DamageStageMapper.cs`

**Tipos:** `class DamageStageMapper`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Map` |  | `DamageStage` | `int currentHealth, int maxHealth, bool collapsed` | 39 |
| `Update` |  | `DamageStage` | `EntityId id, int currentHealth, int maxHealth, bool collapsed, bool st` | 52 |
| `Release` |  | `void` | `EntityId id` | 67 |
| `Clear` |  | `void` | — | 73 |

**Propiedades:** `StageCount`, `TrackedCount`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/DamageStageMapperTests.cs`

**Tipos:** `class DamageStageMapperTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ThreeStages` |  | `void` | `int current, int max, bool collapsed, int expected` | 19 |
| `Integrity_IsClampedAndZeroWhenCollapsed` |  | `void` | — | 29 |
| `Update_FlagsOnlyStageChanges` |  | `void` | — | 41 |

## `Assets/E_VFX/Final/Settings/Performance/DegradationGovernor.cs`

**Tipos:** `class DegradationGovernor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetBaseQuotas` |  | `void` | `in QualityQuotas quotas` | 68 |
| `SetSettings` |  | `void` | `DegradationGovernorSettings settings` | 74 |
| `AddFrame` |  | `void` | `float frameMs` | 81 |
| `ObserveUsage` |  | `void` | `in QuotaUsage usage` | 101 |
| `Reset` |  | `void` | — | 107 |

**Propiedades:** `Settings`, `Level`, `PeakLevel`, `Step`, `LastWindowP95Ms`, `LastWindowUsage`, `WindowsEvaluated`, `BaseQuotas`, `EffectiveQuotas`

## `Assets/E_VFX/Final/Settings/Performance/DegradationGovernorSettings.cs`

**Tipos:** `class DegradationGovernorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForProfile` | static | `DegradationGovernorSettings` | `QualityProfile profile` | 45 |
| `FromReference` | static | `DegradationGovernorSettings` | `float referenceP95Ms, PerformanceBudget budget` | 53 |

**Propiedades:** `FrameBudgetMs`, `WindowSeconds`, `WindowsToDegrade`, `WindowsToRecover`, `RecoverRatio`, `CooldownSeconds`, `QuotaOverflowRatio`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/DegradationGovernorTests.cs`

**Tipos:** `class DegradationGovernorTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `UnderBudget_StaysAtZero` |  | `void` | — | 50 |
| `SustainedOverBudget_DegradesAfterTwoWindows_ThenWaitsCooldown` |  | `void` | — | 60 |
| `KeepsDegrading_UpToMaxLevel_AndNoFurther` |  | `void` | — | 74 |
| `Recovers_OneLevelAfterEightRelaxedWindows` |  | `void` | — | 84 |
| `BetweenRelaxedAndBudget_Holds_NoOscillation` |  | `void` | — | 101 |
| `QuotaOverflow_Degrades_EvenWithFastFrames` |  | `void` | — | 113 |
| `SlightQuotaOverflow_WithinTolerance_DoesNotDegrade` |  | `void` | — | 127 |
| `SameUsage_DoesNotCascade_WhenQuotasShrink` |  | `void` | — | 140 |
| `LevelChanged_IsRaised_WithNewLevel` |  | `void` | — | 158 |
| `EffectiveQuotas_FollowTheLadder` |  | `void` | — | 170 |
| `Reset_GoesBackToZero_Silently` |  | `void` | — | 184 |
| `IgnoresGarbageFrames` |  | `void` | — | 198 |
| `AddFrame_DoesNotAllocate` |  | `void` | — | 214 |
| `Settings_FromReference_UsesPlanMargin` |  | `void` | — | 240 |

## `Assets/E_VFX/Final/Settings/Performance/DegradationLadder.cs`

**Tipos:** `class DegradationLadder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `At` | static | `DegradationStep` | `int level` | 36 |

**Propiedades:** `MaxLevel`

## `Assets/E_VFX/Final/Settings/Performance/DegradationStep.cs`

**Tipos:** `struct DegradationStep`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 41 |

## `Assets/E_VFX/Final/Settings/Performance/DegradedEffectTuning.cs`

**Tipos:** `class DegradedEffectTuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsEnabled` |  | `bool` | `string effectCode` | 32 |
| `Intensity` |  | `float` | `string effectCode` | 37 |
| `Factor` |  | `float` | `string effectCode` | 49 |

**Propiedades:** `Inner`, `Governor`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/DegradedEffectTuningTests.cs`

**Tipos:** `class DegradedEffectTuningTests`, `class FixedTuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsEnabled` |  | `bool` | `string effectCode` | 23 |
| `Intensity` |  | `float` | `string effectCode` | 25 |
| `EveryRosterEffect_IsClassified` |  | `void` | — | 42 |
| `LevelZero_IsTransparent` |  | `void` | — | 54 |
| `NeverShed_AtMaxLevel_LogrosOutlineAndDamageVignette` |  | `void` | — | 67 |
| `Optionals_AreShed_FromLevelThree` |  | `void` | — | 78 |
| `Particles_AndDecals_ScaleWithTheStep` |  | `void` | — | 91 |
| `Shock_IsHalved_WhenTwoPassesAreRemoved` |  | `void` | — | 103 |
| `InnerOff_StaysOff_AndNaNCountsAsOne` |  | `void` | — | 110 |
| `Queries_DoNotAllocate` |  | `void` | — | 124 |
| `NullGovernor_Throws` |  | `void` | — | 154 |

## `Assets/E_VFX/Final/Integration/SP/Logic/DestructibleChangeRule.cs`

**Tipos:** `class DestructibleChangeRule`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resolve` | static | `DestructibleChange` | `bool collapsed, bool hit` | 21 |
| `Cause` | static | `DamageKind` | `bool explosion` | 31 |
| `Direction` | static | `Vector3` | `Vector3 point, Vector3 center, bool explosion` | 36 |

## `Assets/E_VFX/Final/Composition/Installers/Game/DestructibleMirrorInstaller.cs`

**Tipos:** `class DestructibleMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 41 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/DestructibleMirrorModel.cs`

**Tipos:** `class DestructibleMirrorModel`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryGetStage` |  | `bool` | `EntityId id, out int stage, out bool destroyed` | 48 |
| `Dispose` |  | `void` | — | 62 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Game/DestructibleMirrorModelInstaller.cs`

**Tipos:** `class DestructibleMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/DestructibleMirrorModelTests.cs`

**Tipos:** `class DestructibleMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 18 |
| `TearDown` |  | `void` | — | 25 |
| `HappyPath_StagesRise_ThenCollapse_PublishesTheLastStageAndDestroyedOnce` |  | `void` | — | 33 |
| `HitsWithoutAStageChange_DoNotPublish` |  | `void` | — | 53 |
| `AHitNeverReachesTheLastStage_OnlyACollapseDoes` |  | `void` | — | 63 |
| `DuplicateCollapse_OrDemolitionAfterCollapse_PublishesDestroyedOnce` |  | `void` | — | 72 |
| `InvertedOrder_AnOldHitAfterANewerOne_DoesNotGoBack` |  | `void` | — | 84 |
| `DemolitionWithoutPreviousHits_StillPublishesLastStageThenDestroyed` |  | `void` | — | 94 |
| `InvalidStageCount_IsTreatedAsOneStage` |  | `void` | — | 103 |
| `PublishOnEveryHit_PublishesRepeatedHits` |  | `void` | — | 112 |
| `HardResync_Forgets_SectorLoadedDoesNot` |  | `void` | — | 125 |
| `IdNone_IsIgnored_AndDisposeUnsubscribes` |  | `void` | — | 140 |

## `Assets/E_VFX/Final/Model/Mirror/DestructibleMirrorSettings.cs`

**Tipos:** `struct DestructibleMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `DestructibleMirrorSettings` | — | 15 |
| `Resolved` |  | `DestructibleMirrorSettings` | — | 21 |

## `Assets/E_VFX/Final/Model/Shared/DestructibleModel.cs`

**Tipos:** `struct DestructibleSettings`, `class DestructibleModel`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `DestructibleSettings` | — | 98 |
| `Resolved` |  | `DestructibleSettings` | — | 124 |
| `MultiplierOf` |  | `float` | `DamageKind kind` | 150 |
| `MultiplierOf` |  | `float` | `SurfaceKind material` | 164 |
| `IsKnown` |  | `bool` | `EntityId id` | 232 |
| `Integrity01Of` |  | `float` | `EntityId id` | 238 |
| `StageOf` |  | `int` | `EntityId id` | 244 |
| `IsDestroyed` |  | `bool` | `EntityId id` | 249 |
| `Dispose` |  | `void` | — | 254 |
| `Integrity01` |  | `float` | `DestructibleSettings settings` | 386 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Models/DestructibleModelInstaller.cs`

**Tipos:** `class DestructibleModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/DestructibleModelTests.cs`

**Tipos:** `class DestructibleModelTests`, `class Spy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 30 |
| `TearDown` |  | `void` | — | 37 |
| `Stage_WithFourStages_FollowsTheThresholds_1_066_033_0` |  | `void` | `float damage, int expectedStage` | 54 |
| `Stage_IsGeneralizedToAnyStageCount_WithEvenThresholds` |  | `void` | `int stageCount, float damage, int expectedStage` | 77 |
| `Stage_StartsAtZero_AndRegisteringPublishesNothing` |  | `void` | — | 87 |
| `StageChanged_IsPublishedOnlyWhenTheStageChanges` |  | `void` | — | 98 |
| `StageChanged_CanBePublishedOnEveryHit_KeepingTheStage` |  | `void` | — | 114 |
| `StageChanged_EveryHit_DoesNotPublishForADamageThatChangesNothing` |  | `void` | — | 133 |
| `StageChanged_AJumpOverSeveralStages_PublishesOneEventWithTheFinalStage` |  | `void` | — | 147 |
| `StageChanged_CarriesThePointDirectionAndCauseOfTheDamageThatCausedIt` |  | `void` | — | 159 |
| `StageChanged_SequentialStages_ComeInOrder_1_2_3_WithoutSkipping` |  | `void` | — | 176 |
| `Stage_NeverGoesBack_UnderRandomDamageAndBurn` |  | `void` | — | 192 |
| `Stage_NegativeOrZeroDamage_DoesNotHealOrChangeAnything` |  | `void` | — | 235 |
| `Destroyed_IsPublishedOnceWhenIntegrityReachesZero_AfterTheFinalStage` |  | `void` | — | 250 |
| `Destroyed_PositionIsTheRegisteredOne_OrTheLatestTargetPosition` |  | `void` | — | 271 |
| `Destroyed_IgnoresAnyFurtherDamageOrBurn` |  | `void` | — | 282 |
| `Destroyed_StageEqualsStageCountMinusOne_ForAnyStageCount` |  | `void` | — | 296 |
| `MaterialMultiplier_ScalesOnlyThatMaterial` |  | `void` | `SurfaceKind scaled` | 318 |
| `DamageKindMultiplier_ScalesOnlyThatKind` |  | `void` | `DamageKind scaled` | 347 |
| `Multipliers_Compose_MaterialTimesDamageKind` |  | `void` | — | 368 |
| `Burn_LowersIntegrity_ByBurnIntegrityLossTimesBurn` |  | `void` | — | 384 |
| `Burn_CanChangeTheStage_WithCauseFireAtTheDestructiblePosition` |  | `void` | — | 397 |
| `Burn_FullyBurnedWithTotalLoss_DestroysTheDestructible` |  | `void` | — | 415 |
| `Burn_OnlyCountsIncreases_ADecreasingBurnDoesNotHealNorCountTwice` |  | `void` | — | 429 |
| `Burn_StacksWithFireDamage` |  | `void` | — | 446 |
| `Burn_OnUnknownId_IsIgnored` |  | `void` | — | 460 |
| `Damage_OnUnknownEntity_IsIgnored` |  | `void` | — | 471 |
| `Register_AgainWithTheSameId_ResetsIntegrityAndStage` |  | `void` | — | 483 |
| `Register_WithLessThanTwoStages_UsesTheDefaultStageCount` |  | `void` | `int stageCount` | 499 |
| `Register_WithoutMaxHealth_UsesTheDefaultMaxHealth` |  | `void` | — | 513 |
| `Register_WithNoneId_IsIgnored` |  | `void` | — | 526 |
| `Settings_ZeroFields_FallBackToDefaults` |  | `void` | — | 534 |
| `Station_ShOp01_ConcreteWall_BulletsExplosionFireAndTheFinalHit` |  | `void` | — | 550 |
| `Station_ShTr02_GlassPane_ThreeStages_TwoBulletsThenTheExplosionShatters` |  | `void` | — | 571 |
| `Station_Ec01_SeveralWallsReactIndependently_ToTheSameExplosionDamage` |  | `void` | — | 590 |
| `Dispose_ReleasesEverySubscription_AndStopsReacting` |  | `void` | — | 611 |
| `Dispose_IsIdempotent` |  | `void` | — | 624 |
| `Constructor_RejectsANullBus` |  | `void` | — | 631 |
| `Dispose` |  | `void` | — | 688 |

**Propiedades:** `Last`

## `Assets/E_VFX/Cursada/Scripts/DitheMod.cs`

**Tipos:** `class DitheMod`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TriggerEffect` |  | `void` | `float targetValue` | 14 |

## `Assets/E_VFX/Final/Core/Bus/DomainBus.cs`

**Tipos:** `class DomainBus`

**Propiedades:** `SubscriptionCount`, `PublishedCount`

## `Assets/E_VFX/Final/Controller/Effects/Ec01_BombardeoAereo/Ec01_BombardeoAereoController.cs`

**Tipos:** `struct Ec01_BombardeoAereoControllerSettings`, `class Ec01_BombardeoAereoController`, `struct PendingMarker`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ec01_BombardeoAereoControllerSettings` | — | 34 |
| `WithDefaults` |  | `Ec01_BombardeoAereoControllerSettings` | — | 48 |
| `StrengthAt` |  | `float` | `float distance, float power01` | 66 |

**Propiedades:** `Settings`, `PendingMarkers`, `ShakesPublished`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ec01_BombardeoAereoInstaller.cs`

**Tipos:** `class Ec01_BombardeoAereoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ec01_BombardeoAereoPlayTests.cs`

**Tipos:** `class Ec01_BombardeoAereoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 48 |
| `TearDown` |  | `void` | — | 88 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 98 |
| `Cue_DrivesDeclaredProperties` |  | `void` | — | 109 |
| `Streak_FallsDuringLastSeconds_AndArrivesAtImpact` |  | `void` | — | 137 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 159 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 190 |
| `Markers_AllReturnedAtLoopEnd` |  | `void` | — | 224 |
| `NoErrorsInLog` |  | `void` | — | 249 |
| `Unbind_ReleasesEverything` |  | `void` | — | 269 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec01_BombardeoAereoScenario.cs`

**Tipos:** `class Ec01_BombardeoAereoScenario`

**Propiedades:** `LeftWall`, `RightWall`, `BombardmentCenter`, `InteractionCount`

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec01_BombardeoAereoScenarioAsset.cs`

**Tipos:** `class Ec01_BombardeoAereoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ec01_BombardeoAereoTests.cs`

**Tipos:** `class Ec01_BombardeoAereoTests`, `class FixedViewer`, `class Ec01World`, `class Ec01Anchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 49 |
| `TearDown` |  | `void` | — | 72 |
| `Sequence_OrderPerShell` |  | `void` | — | 85 |
| `Marker_ActiveAtLeastWhistleLeadBeforeExplosion` |  | `void` | — | 111 |
| `Model_DeterministicBySeed` |  | `void` | — | 134 |
| `Station_EachWallChangesStage` |  | `void` | — | 160 |
| `Controller_ShakeStrengthByDistance` |  | `void` | — | 185 |
| `Controller_FarViewer_NoShake_ButMarkerStillRetires` |  | `void` | — | 197 |
| `Controller_IgnoresOtherExplosionKinds` |  | `void` | — | 211 |
| `Controller_MatchesMarkerByPosition_OutOfOrder` |  | `void` | — | 222 |
| `Scenario_FitsInLoop_AndDeclaresTimeline` |  | `void` | — | 240 |
| `Scenario_WithModels_FlareFirst_FiveShells_NoMarkerLeft` |  | `void` | — | 255 |
| `Scenario_AtCaptureTime_FourthFireballIsYoungAndFifthMarkerIsOn` |  | `void` | — | 276 |
| `Scenario_FourthImpactIsTheFarRightOne` |  | `void` | — | 298 |
| `Station_AtCaptureTime_BothWallsAlreadyHit` |  | `void` | — | 316 |
| `Scenario_Interaction_RequestsBombardmentAtIndicatedPoint` |  | `void` | — | 343 |
| `ViewMath_MarkerProgressAndFade` |  | `void` | — | 361 |
| `ViewMath_StreakArrivesExactlyAtImpact` |  | `void` | — | 372 |
| `Station_WallsAndBushesStayInsideArena` |  | `void` | — | 383 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 470 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 476 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 480 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 484 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 486 |
| `Clear` |  | `void` | — | 490 |
| `Position` |  | `Vector3` | `string anchorName` | 502 |
| `Has` |  | `bool` | `string anchorName` | 518 |

**Propiedades:** `Position`, `Forward`, `Added`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ec01_BombardeoAereo/Ec01_BombardeoAereoView.cs`

**Tipos:** `class Ec01_BombardeoAereoView`, `struct PendingStreak`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MarkerFor` |  | `GroundMarkerView` | `int markerId` | 61 |
| `Configure` |  | `void` | `Ec01_BombardeoAereoViewConfig viewConfig, GroundMarkerView marker, She` | 67 |
| `Step` |  | `void` | — | 160 |

**Propiedades:** `Config`, `ActiveMarkers`, `PendingStreaks`, `FlyingStreaks`

## `Assets/E_VFX/Final/Config/View/Effects/Ec01_BombardeoAereoViewConfig.cs`

**Tipos:** `class Ec01_BombardeoAereoViewConfig`, `class Ec01_BombardeoAereoMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MarkerProgress` | static | `float` | `float now, float shownAt, float secondsToImpact` | 50 |
| `MarkerFade` | static | `float` | `float now, float retiredAt, float fadeSeconds` | 61 |
| `StreakPosition` | static | `Vector3` | `Vector3 from, Vector3 to, float start, float end, float now` | 75 |

## `Assets/E_VFX/Final/Controller/Effects/Ec02_GranadaIncendiaria/Ec02_GranadaIncendiariaController.cs`

**Tipos:** `struct Ec02_GranadaIncendiariaControllerSettings`, `class Ec02_GranadaIncendiariaController`, `struct Flight`, `struct Area`, `struct Burn`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ec02_GranadaIncendiariaControllerSettings` | — | 50 |
| `WithDefaults` |  | `Ec02_GranadaIncendiariaControllerSettings` | — | 67 |
| `BurnOf` |  | `float` | `EntityId id` | 142 |
| `HeatOf` |  | `float` | `EntityId id` | 149 |
| `PositionAt` |  | `Vector3` | `Vector3 origin, Vector3 velocity, float seconds` | 156 |
| `Tick` |  | `void` | `float deltaTime` | 162 |

**Propiedades:** `Settings`, `FlyingCount`, `ActiveAreaCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ec02_GranadaIncendiariaInstaller.cs`

**Tipos:** `class Ec02_GranadaIncendiariaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ec02_GranadaIncendiariaPlayTests.cs`

**Tipos:** `class Ec02_GranadaIncendiariaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 79 |
| `TearDown` |  | `void` | — | 136 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 193 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 209 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 227 |
| `Grenade_FollowsTheCueParabola_AndRetiresOnInactive` |  | `IEnumerator` | — | 250 |
| `FirePool_ShrinksAndReturns_AfterInactive` |  | `IEnumerator` | — | 277 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 295 |
| `PoolsAreCapped_NoExceptions` |  | `void` | — | 316 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 330 |
| `Unbind_ReleasesEverything` |  | `void` | — | 346 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec02_GranadaIncendiariaScenario.cs`

**Tipos:** `class Ec02_GranadaIncendiariaScenario`, `struct FlammableSpec`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VelocityForFlightTime` | static | `Vector3` | `Vector3 origin, Vector3 target, float seconds, float gravity` | 93 |
| `VelocityForArc` | static | `Vector3` | `Vector3 origin, Vector3 target, float degrees, float gravity, out floa` | 104 |

**Propiedades:** `SoldierA`, `SoldierB`, `Player`, `IsVegetation`

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec02_GranadaIncendiariaScenarioAsset.cs`

**Tipos:** `class Ec02_GranadaIncendiariaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ec02_GranadaIncendiariaTests.cs`

**Tipos:** `class Ec02_GranadaIncendiariaTests`, `class Recorder`, `class Anchors`, `class World`, `struct Entity`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 46 |
| `TearDown` |  | `void` | — | 68 |
| `Controller_FlightStarted_PublishesActiveCueWithModelGravity` |  | `void` | — | 117 |
| `Controller_Explosion_RetiresClosestGrenade_AndShakesLightly` |  | `void` | — | 136 |
| `Controller_FireArea_StartAndEnd_PublishPoolCues_AndFireSound` |  | `void` | — | 159 |
| `Controller_FireDamageOnSoldier_PublishesGrowingBurn_IgnoresOthers` |  | `void` | — | 180 |
| `Controller_HeatCoolsWithoutFire_AndDeathByFireKeepsBurn` |  | `void` | — | 201 |
| `Controller_ZeroSettings_UseDefaults_AndDisposeReleases` |  | `void` | — | 223 |
| `View_ParabolaMatchesModel` |  | `void` | — | 240 |
| `Trail_FadesAfterRetire` |  | `void` | — | 268 |
| `FirePool_GrowsInPointThree_AndShrinksInOneSecond` |  | `void` | — | 276 |
| `FirePool_EndsWithArea` |  | `void` | — | 298 |
| `Scenario_LastCueFitsLoop_AndAutomaticThrowLandsOnTargetAtFuse` |  | `void` | — | 317 |
| `Scenario_Interaction_ThrowsAt45Degrees_AndExplodesNearTheTarget` |  | `void` | — | 340 |
| `Sequence_FlightBurstFire` |  | `void` | — | 360 |
| `Layout_FitsArena_AndSeparatesContagion` |  | `void` | — | 411 |
| `Bind` |  | `void` | `Ec02_GranadaIncendiariaScenario scenario` | 561 |
| `Sample` |  | `void` | — | 568 |
| `BurnOf` |  | `float` | `string key` | 576 |
| `Dispose` |  | `void` | — | 582 |
| `Position` |  | `Vector3` | `string anchorName` | 654 |
| `Has` |  | `bool` | `string anchorName` | 659 |
| `IdOf` |  | `EntityId` | `string key` | 676 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 689 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 696 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 700 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 704 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 717 |
| `Clear` |  | `void` | — | 721 |
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 726 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 742 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 747 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 752 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ec02_GranadaIncendiaria/Ec02_GranadaIncendiariaView.cs`

**Tipos:** `class Ec02_GranadaIncendiariaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ec02_GranadaIncendiariaViewConfig viewConfig, GrenadeProjectileView gr` | 42 |
| `GrenadeOf` |  | `GrenadeProjectileView` | `int grenadeId` | 61 |
| `PoolOf` |  | `FirePoolQuadView` | `int areaId` | 76 |

**Propiedades:** `Config`, `LaunchedCount`, `PoolsStartedCount`, `DroppedCount`

## `Assets/E_VFX/Final/Controller/Effects/Ec03_DestruccionEtapas/Ec03_DestruccionEtapasController.cs`

**Tipos:** `struct Ec03_DestruccionEtapasControllerSettings`, `class Ec03_DestruccionEtapasController`, `struct Tracked`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ec03_DestruccionEtapasControllerSettings` | — | 38 |
| `Resolved` |  | `Ec03_DestruccionEtapasControllerSettings` | — | 52 |
| `LastStageOf` |  | `int` | `EntityId id` | 94 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ec03_DestruccionEtapasInstaller.cs`

**Tipos:** `class Ec03_DestruccionEtapasInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ec03_DestruccionEtapasPlayTests.cs`

**Tipos:** `class Ec03_DestruccionEtapasPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 42 |
| `TearDown` |  | `void` | — | 76 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 100 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 113 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 129 |
| `Stages_NeverGoBack` |  | `IEnumerator` | — | 146 |
| `Pieces_AllRestAboveGround` |  | `IEnumerator` | — | 157 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 173 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 197 |
| `Unbind_ReleasesEverything` |  | `void` | — | 208 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec03_DestruccionEtapasScenario.cs`

**Tipos:** `class Ec03_DestruccionEtapasScenario`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ImpactAnchor` | static | `string` | `int index` | 56 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec03_DestruccionEtapasScenarioAsset.cs`

**Tipos:** `class Ec03_DestruccionEtapasScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ec03_DestruccionEtapasTests.cs`

**Tipos:** `class Ec03_DestruccionEtapasTests`, `class FakeWorld`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 41 |
| `TearDown` |  | `void` | — | 56 |
| `Controller_StageChange_PublishesDestructionStage` |  | `void` | — | 69 |
| `Stages_NeverGoBack` |  | `void` | — | 86 |
| `Controller_Destroyed_PublishesLastStage_SoundAndShake` |  | `void` | — | 103 |
| `Controller_IgnoresOtherMaterials_AndReRegisterRestarts` |  | `void` | — | 124 |
| `Settings_ResolveZeroesToDefaults` |  | `void` | — | 143 |
| `View_StageFromName_AndReleaseRule` |  | `void` | — | 156 |
| `Release_PerStage_MatchesFicha` |  | `void` | — | 169 |
| `Pieces_AllRestAboveGround` |  | `void` | — | 189 |
| `Pieces_SameSeed_SameFinalPositions` |  | `void` | — | 214 |
| `Reset_RestoresSilhouette` |  | `void` | — | 238 |
| `Math_AngleAxisAndLayFlat` |  | `void` | — | 258 |
| `Scenario_StagesInOrder_WithDebris` |  | `void` | — | 275 |
| `Scenario_Interaction_DamagesWall` |  | `void` | — | 324 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 401 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 409 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 413 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 417 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 422 |
| `Clear` |  | `void` | — | 427 |
| `Set` |  | `void` | `string anchorName, Vector3 position` | 443 |
| `Position` |  | `Vector3` | `string anchorName` | 448 |
| `Has` |  | `bool` | `string anchorName` | 453 |

**Propiedades:** `Added`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ec03_DestruccionEtapas/Ec03_DestruccionEtapasView.cs`

**Tipos:** `class Ec03_DestruccionEtapasView`, `class Wall`, `struct Ec03_ReleaseTuning`, `class Ec03_DestruccionEtapasRelease`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ec03_DestruccionEtapasViewConfig viewConfig` | 45 |
| `SetRubble` |  | `void` | `Renderer[] renderers` | 52 |
| `AddTarget` |  | `void` | `GameObject target` | 69 |
| `ClearTargets` |  | `void` | — | 80 |
| `StageOf` |  | `int` | `int wall` | 87 |
| `PiecesOf` |  | `IReadOnlyList<FallingPiece>` | `int wall` | 93 |
| `ReleasedCount` |  | `int` | `int wall` | 99 |
| `StageFromName` | static | `int` | `string objectName` | 118 |
| `ReleasesAt` | static | `bool` | `int pieceStage, int pieceStages, int stage, int stageCount` | 148 |
| `SettingsFor` |  | `FallingPieceSettings` | — | 302 |
| `CreateDefault` | static | `Ec03_ReleaseTuning` | — | 409 |
| `From` | static | `Ec03_ReleaseTuning` | `Ec03_DestruccionEtapasViewConfig config` | 425 |
| `ReleaseStage` | static | `int` | `IList<FallingPiece> pieces, int maxPieceStage, Vector3 wallCenter, Vec` | 456 |

**Propiedades:** `Config`, `Targets`, `WallCount`, `RubbleVisible`, `ReleaseTimes`, `Written`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ec04_MuerteSoldadoInstaller.cs`

**Tipos:** `class Ec04_MuerteSoldadoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ec04_MuerteSoldadoPlayTests.cs`

**Tipos:** `class Ec04_MuerteSoldadoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 74 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 90 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 107 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 124 |
| `Hit_PulsesAndReturnsToRest` |  | `IEnumerator` | — | 147 |
| `FireDeath_RaisesQuemado` |  | `IEnumerator` | — | 162 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 173 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 196 |
| `Unbind_ReleasesEverything` |  | `void` | — | 209 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec04_MuerteSoldadoScenario.cs`

**Tipos:** `class Ec04_MuerteSoldadoScenario`

**Propiedades:** `SoldierA`, `SoldierB`

## `Assets/E_VFX/Final/Showcase/Scenarios/Ec04_MuerteSoldadoScenarioAsset.cs`

**Tipos:** `class Ec04_MuerteSoldadoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ec04_MuerteSoldadoTests.cs`

**Tipos:** `class Ec04_MuerteSoldadoTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 32 |
| `Controller_MapsEveryStateToAPose` |  | `void` | `SoldierState state` | 48 |
| `Controller_IgnoresNone_AndDisposes` |  | `void` | — | 66 |
| `Poses_InterpolateWithoutSnapping` |  | `void` | — | 81 |
| `Poses_FallAccelerates_PulseAndBounceAreShort` |  | `void` | — | 101 |
| `Poses_FallAxisTipsTowardTheShot` |  | `void` | — | 119 |
| `Scenario_FitsInLoop` |  | `void` | — | 131 |
| `Sequence_DeathOrder` |  | `void` | — | 141 |
| `Sequence_PoolUnderBody_DissolveTowardDeathDirection` |  | `void` | — | 183 |
| `Interaction_ShootsTheNextLivingSoldier` |  | `void` | — | 207 |

## `Assets/E_VFX/Final/View/Effects/Ec04_MuerteSoldado/Ec04_MuerteSoldadoView.cs`

**Tipos:** `class Ec04_MuerteSoldadoView`, `class Target`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ec04_MuerteSoldadoViewConfig viewConfig` | 43 |
| `AddTarget` |  | `void` | `GameObject target` | 48 |
| `ClearTargets` |  | `void` | — | 56 |
| `StateOf` |  | `SoldierState` | `int index` | 62 |
| `TiltOf` |  | `float` | `int index` | 68 |
| `RigOf` |  | `MannequinRig` | `int index` | 74 |
| `Enter` |  | `void` | `SoldierState state, float now, float duration, Vector3 direction, Dama` | 200 |
| `Tick` |  | `void` | `float now, Ec04_SoldierPoseSet poses, float burnSeconds` | 254 |
| `Reset` |  | `void` | — | 308 |

**Propiedades:** `Config`, `Targets`, `State`, `Tilt`

## `Assets/E_VFX/Final/Config/View/Effects/Ec04_SoldierPoseSet.cs`

**Tipos:** `struct Ec04_JointPose`, `class Ec04_SoldierPoseSet`, `class Ec04_PoseMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` |  | `Vector3` | `int index` | 29 |
| `Lerp` | static | `Ec04_JointPose` | `in Ec04_JointPose a, in Ec04_JointPose b, float t` | 48 |
| `CreateDefault` | static | `Ec04_SoldierPoseSet` | — | 101 |
| `HitPulse01` | static | `float` | `float elapsed, float seconds` | 140 |
| `Fall01` | static | `float` | `float elapsed, float seconds` | 152 |
| `BounceDegrees` | static | `float` | `float elapsedSinceLanding, float seconds, float amplitude` | 164 |
| `FallAxis` | static | `Vector3` | `Vector3 direction, Vector3 facing` | 179 |

## `Assets/E_VFX/Final/Catalog/EffectCatalog.cs`

**Tipos:** `class EffectCatalog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Find` |  | `EffectDefinition` | `string code` | 23 |
| `FindByNumber` |  | `EffectDefinition` | `int number` | 43 |
| `SetEffects` |  | `void` | `IReadOnlyList<EffectDefinition> definitions` | 58 |

**Propiedades:** `Effects`

## `Assets/E_VFX/Final/Settings/Performance/EffectCostTable.cs`

**Tipos:** `class EffectCostTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ClassOf` | static | `EffectCostClass` | `string effectCode` | 14 |
| `IsOptional` | static | `bool` | `string effectCode` | 67 |
| `IsKnown` | static | `bool` | `string effectCode` | 86 |
| `Factor` | static | `float` | `string effectCode, in DegradationStep step` | 96 |

## `Assets/E_VFX/Final/Catalog/EffectDefinition.cs`

**Tipos:** `struct StationLayout`, `struct CaptureThresholds`, `class EffectDefinition`

**Propiedades:** `EffectiveSpan`, `EffectiveSchemaVersion`

## `Assets/E_VFX/Final/Settings/EffectFlash.cs`

**Tipos:** `class EffectFlash`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsFlashing` | static | `bool` | `string effectCode` | 7 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Gate/EffectInstallerAssetGateTests.cs`

**Tipos:** `class EffectInstallerAssetGateTests`, `class FakeEffectAsset`, `class FakeModelAsset`, `class TuningPorts`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TearDown` |  | `void` | — | 25 |
| `EffectAsset_WithTuning_GetsAGateWithItsEffectCode` |  | `void` | — | 34 |
| `EffectAsset_WithoutTuning_GetsTheSceneBus` |  | `void` | — | 53 |
| `Install` |  | `void` | `IInstallContext context` | 130 |
| `Install` |  | `void` | `IInstallContext context` | 144 |
| `Register` |  | `void` | `IPortRegistry registry` | 152 |
| `IsEnabled` |  | `bool` | `string effectCode` | 157 |
| `Intensity` |  | `float` | `string effectCode` | 159 |

**Propiedades:** `SeenCues`, `SeenCues`

## `Assets/E_VFX/Final/Core/Primitives/EffectRoster.cs`

**Tipos:** `class EffectRoster`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `At` | static | `EffectRosterEntry` | `int index` | 64 |
| `TryFind` | static | `bool` | `string code, out EffectRosterEntry entry` | 75 |
| `TryFindByNumber` | static | `bool` | `int number, out EffectRosterEntry entry` | 94 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Core/Primitives/EffectRosterEntry.cs`

**Tipos:** `struct EffectRosterEntry`

**Propiedades:** `IsLogro`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Contract/EffectRosterTests.cs`

**Tipos:** `class EffectRosterTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Has39Effects_NumberedOneTo39_InOrder` |  | `void` | — | 33 |
| `CodesSlugsAndNames_AreUniqueAndFilled` |  | `void` | — | 41 |
| `Logros_Are30To39_FromLg01ToLg10` |  | `void` | — | 51 |
| `ControlKinds_FollowAnnexE` |  | `void` | — | 66 |
| `WarnWhenDisabled_IsTheAnnexFSet` |  | `void` | — | 78 |
| `Lookups_FindByCodeAndNumber_AndRejectTheRest` |  | `void` | — | 84 |

## `Assets/E_VFX/Final/Core/Primitives/EntityId.cs`

**Tipos:** `struct EntityId`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Equals` |  | `bool` | `EntityId other` | 25 |
| `Equals` |  | `bool` | `object obj` | 30 |
| `GetHashCode` |  | `int` | — | 35 |
| `ToString` |  | `string` | — | 50 |

**Propiedades:** `IsNone`, `None`

## `Assets/E_VFX/Final/Bridge/Identity/EntityIdMap.cs`

**Tipos:** `class EntityIdMap`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForSoldier` | static | `EntityId` | `int soldierId` | 28 |
| `GetOrAssign` |  | `EntityId` | `TKey key` | 34 |
| `TryGet` |  | `bool` | `TKey key, out EntityId id` | 57 |
| `Release` |  | `EntityId` | `TKey key` | 69 |
| `Clear` |  | `void` | — | 81 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/EntityIdMapTests.cs`

**Tipos:** `class EntityIdMapTests`, `class EqualToEverything`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Equals` |  | `bool` | `object obj` | 15 |
| `GetHashCode` |  | `int` | — | 17 |
| `NewObjects_GetNegativeIds_StableUntilReleased` |  | `void` | — | 21 |
| `Release_ForgetsTheObject_AndNeverReusesTheNumber` |  | `void` | — | 37 |
| `ComparesByReference_NotByEquals` |  | `void` | — | 53 |
| `Null_IsNone_AndSoldiersKeepTheirPositiveId` |  | `void` | — | 61 |

## `Assets/E_VFX/Final/View/Base/EntityLink.cs`

**Tipos:** `class EntityLink`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetKey` |  | `void` | `string key` | 31 |
| `Assign` |  | `void` | `EntityId id` | 36 |
| `Clear` |  | `void` | — | 42 |
| `Matches` |  | `bool` | `EntityId target` | 48 |

**Propiedades:** `Key`, `Id`, `HasId`

## `Assets/E_VFX/Final/Bridge/Impacts/EnvironmentHitCorrelator.cs`

**Tipos:** `class EnvironmentHitCorrelator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Observe` |  | `void` | `in EnvironmentHit hit, in WorldImpactSnapshot snapshotNow` | 62 |
| `Flush` |  | `int` | `in WorldImpactSnapshot snapshotNow, LevelTheme theme, bool hasTheme, L` | 78 |
| `Reset` |  | `void` | — | 105 |

**Propiedades:** `PendingCount`, `DeferredCredits`, `ImpactsTotal`, `EchoesSuppressedTotal`, `InferredExplosionsTotal`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/EnvironmentHitCorrelatorTests.cs`

**Tipos:** `class EnvironmentHitCorrelatorTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 29 |
| `BulletOnObstacle_UsesTheColliderSetAfterTheEvent_NotTheStaleOne` |  | `void` | — | 58 |
| `TwoBulletsInOneFrame_EachGetsItsOwnCollider` |  | `void` | — | 74 |
| `ExplosiveBarrel_IsMetal` |  | `void` | — | 88 |
| `HandGrenade_GroundEchoIsDropped_AndOneGrenadeExplosionGoesOut` |  | `void` | `bool grenadeEventFirst` | 98 |
| `TankShell_WithoutOwnEvent_BecomesAProjectileExplosion` |  | `void` | — | 124 |
| `BulletBelowGroundHeight_WithoutCollider_IsAGroundPlaneHit` |  | `void` | — | 142 |
| `DeferredEffects_EchoFramesLater_IsMatchedToThePublishedGrenade` |  | `void` | — | 156 |
| `DeferredProjectileExplosion_WithoutEvent_IsInferredFromItsCredit` |  | `void` | — | 177 |
| `DroppedDeferredEffects_LeaveNoCredit` |  | `void` | — | 190 |
| `ImmediateExplosion_NearAnOldOne_IsANewExplosion` |  | `void` | — | 202 |
| `VehicleHit_IsMetal_WithoutWaitingForTheCollider` |  | `void` | — | 213 |
| `ObstacleWithoutSerialChange_FallsBackToCover` |  | `void` | — | 222 |
| `MixedFrame_BulletGrenadeAndShell_KeepTheirOwnMeaning` |  | `void` | — | 231 |
| `GameCountersReset_DoesNotInventCredits` |  | `void` | — | 251 |
| `Reset_DropsPendingHits_AndCredits` |  | `void` | — | 261 |
| `ResolvedImpact_BuildsTheFase1BulletHit` |  | `void` | — | 275 |

## `Assets/E_VFX/Final/Controller/Effects/Ex01_HumoBengala/Ex01_HumoBengalaController.cs`

**Tipos:** `class Ex01_HumoBengalaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryGetPosition` |  | `bool` | `int flareId, out Vector3 position` | 58 |

**Propiedades:** `LitCount`, `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ex01_HumoBengalaInstaller.cs`

**Tipos:** `class Ex01_HumoBengalaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ex01_HumoBengalaPlayTests.cs`

**Tipos:** `class Ex01_HumoBengalaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 66 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 73 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 84 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 99 |
| `Stop_DrainsAndReturnsToPool` |  | `IEnumerator` | — | 126 |
| `Wind_ChangesSmokeForce` |  | `IEnumerator` | — | 146 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 165 |
| `View_ReinitOnReset` |  | `IEnumerator` | — | 183 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 198 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 217 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex01_HumoBengalaScenarioAsset.cs`

**Tipos:** `class Ex01_HumoBengalaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ex01_HumoBengalaTests.cs`

**Tipos:** `class Ex01_HumoBengalaTests`, `class UnityChecks`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `Controller_StartedPublishesActiveCue` |  | `void` | — | 50 |
| `Controller_EndedRepeatsPositionAndColor` |  | `void` | — | 66 |
| `Controller_UnknownOrRepeatedEnd_DoesNotPublish` |  | `void` | — | 83 |
| `Controller_TwoFlaresAreIndependent` |  | `void` | — | 97 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 112 |
| `Colors_FourDistinctWithoutHdr` |  | `void` | — | 126 |
| `SparkColor_MovesTowardWhite` |  | `void` | — | 146 |
| `Wind_ScalesWithStrengthAndGust` |  | `void` | — | 162 |
| `SmokeForce_AddsTheRiseToTheWind` |  | `void` | — | 178 |
| `Flicker_StaysInRangeAndDiffersPerFlare` |  | `void` | — | 185 |
| `SmokeAge_RisesToOneAfterStop` |  | `void` | — | 208 |
| `DrainSeconds_CoversTheLongestSmoke` |  | `void` | — | 218 |
| `Capacity_SmokeAndSparksFitTheGraph` |  | `void` | — | 225 |
| `Emitter_EventGoesOnTheSecondUpdate` |  | `void` | — | 234 |
| `Scenario_FitsInLoop` |  | `void` | — | 244 |
| `Chain_TwoFlaresAndWindAcrossTheLoop` |  | `void` | — | 256 |
| `Chain_InteractionAddsAFlareBetweenTheTwo` |  | `void` | — | 327 |
| `Graph_HasThreeSystemsInGroups` |  | `void` | — | 351 |
| `Graph_OutputsUseShaderGraphs` |  | `void` | — | 359 |
| `GlowShader_HasVectorOpsAndNoTrigonometry` |  | `void` | — | 367 |
| `Probe` | static | `void` | — | 414 |
| `HasThreeSystems` | static | `void` | — | 423 |
| `OutputsUseShaderGraphs` | static | `void` | — | 439 |
| `GlowShader` | static | `void` | — | 450 |
| `Set` |  | `void` | `string name, Vector3 position` | 474 |
| `Position` |  | `Vector3` | `string anchorName` | 479 |
| `Has` |  | `bool` | `string anchorName` | 484 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ex01_HumoBengala/Ex01_HumoBengalaView.cs`

**Tipos:** `class Ex01_HumoBengalaView`, `struct Ex01_SmokeSettings`, `class Ex01_HumoBengalaMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EmitterOf` |  | `SignalSmokeEmitterView` | `int flareId` | 62 |
| `Configure` |  | `void` | `Ex01_HumoBengalaViewConfig viewConfig, SignalSmokeEmitterView emitter` | 68 |
| `DrainSeconds` | static | `float` | `float smokeLifetimeMax` | 224 |
| `SparkColor` | static | `Color` | `Color smoke, float whiteness` | 230 |
| `WindVector` | static | `Vector3` | `Vector3 direction, float strength01, float gust01, float maxSpeed` | 237 |
| `SmokeForce` | static | `Vector3` | `Vector3 wind, float buoyancy` | 251 |
| `Flicker` | static | `float` | `float t, int seed, float amount, float hz` | 260 |
| `SmokeAge` | static | `float` | `bool stopping, float secondsSinceStop, float activeAge, float lifetime` | 270 |
| `SettingsFor` | static | `Ex01_SmokeSettings` | `Ex01_HumoBengalaViewConfig config, SignalColor color` | 283 |

**Propiedades:** `Config`, `CurrentWind`, `EmittingCount`, `LiveEmitters`

## `Assets/E_VFX/Final/Config/View/Effects/Ex01_HumoBengalaViewConfig.cs`

**Tipos:** `class Ex01_HumoBengalaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ColorFor` |  | `Color` | `SignalColor color` | 62 |
| `DefaultColors` | static | `Color[]` | — | 68 |
| `ResetToDefaults` |  | `void` | — | 80 |

## `Assets/E_VFX/Final/Controller/Effects/Ex02_PropagacionFuego/Ex02_PropagacionFuegoController.cs`

**Tipos:** `struct Ex02_PropagacionFuegoControllerSettings`, `class Ex02_PropagacionFuegoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ex02_PropagacionFuegoControllerSettings` | — | 24 |
| `WithDefaults` |  | `Ex02_PropagacionFuegoControllerSettings` | — | 34 |

**Propiedades:** `Settings`, `ArcCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ex02_PropagacionFuegoInstaller.cs`

**Tipos:** `class Ex02_PropagacionFuegoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ex02_PropagacionFuegoPlayTests.cs`

**Tipos:** `class Ex02_PropagacionFuegoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 69 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 80 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 88 |
| `Cue_DrivesDeclaredProperties` |  | `void` | — | 106 |
| `Pool_ReturnsAfterTail` |  | `void` | — | 130 |
| `Pool_CapsAtEight_RecyclingTheOldest` |  | `void` | — | 142 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 156 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 177 |
| `Unbind_ReleasesEverything` |  | `void` | — | 189 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex02_PropagacionFuegoScenario.cs`

**Tipos:** `class Ex02_PropagacionFuegoScenario`, `enum NodeKind`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IdOf` |  | `EntityId` | `int index` | 81 |
| `PositionOf` |  | `Vector3` | `int index` | 84 |
| `IndexOf` | static | `int` | `int column, int row` | 89 |
| `ColumnOf` | static | `int` | `int index` | 94 |
| `RowOf` | static | `int` | `int index` | 96 |
| `KeyOf` | static | `string` | `int index` | 99 |
| `KindOf` | static | `NodeKind` | `int index` | 104 |
| `NodeLocal` | static | `Vector3` | `int index` | 111 |

**Propiedades:** `WindDirection`

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex02_PropagacionFuegoScenarioAsset.cs`

**Tipos:** `class Ex02_PropagacionFuegoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ex02_PropagacionFuegoTests.cs`

**Tipos:** `class Ex02_PropagacionFuegoTests`, `class StationRun`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 47 |
| `Controller_FireSpread_PublishesArcLiftedOneAndAHalfMeters` |  | `void` | — | 55 |
| `Controller_DegenerateSpread_IsIgnored` |  | `void` | — | 70 |
| `Controller_Dispose_StopsListening` |  | `void` | — | 81 |
| `Settings_ZeroesTakeDefaults` |  | `void` | — | 93 |
| `Assets_TrunkCharsToTheTop_AndForestFogIsLight` |  | `void` | — | 104 |
| `Layout_ThirtyNodes_InsideDoubleArena_NeighborsOnlyContiguous` |  | `void` | — | 122 |
| `Scenario_RegistersWindAndIgnition_OnTime_AndFitsInLoop` |  | `void` | — | 167 |
| `Scenario_Interaction_IgnitesFarNodesInTurn` |  | `void` | — | 202 |
| `Chain_Station_FireAdvancesDownwind_OneArcPerSpread_WithinBudgets` |  | `void` | — | 224 |
| `Chain_Station_IsDeterministicBySeed` |  | `void` | — | 252 |
| `Spread_FromCenter_FavorsDownwind_ThreeToOne` |  | `void` | — | 262 |
| `Spread_FromCenter_WithoutWind_IsBalanced` |  | `void` | — | 271 |

## `Assets/E_VFX/Final/View/Effects/Ex02_PropagacionFuego/Ex02_PropagacionFuegoView.cs`

**Tipos:** `class Ex02_PropagacionFuegoView`, `struct Slot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex02_PropagacionFuegoViewConfig viewConfig, SparkArcView prefab` | 52 |

**Propiedades:** `Config`, `LaunchedCount`, `ActiveArcCount`, `LastArc`, `IsValid`

## `Assets/E_VFX/Final/Config/View/Effects/Ex02_PropagacionFuegoViewConfig.cs`

**Tipos:** `class Ex02_PropagacionFuegoViewConfig`

**Propiedades:** `Pool`, `TotalSeconds`

## `Assets/E_VFX/Final/Config/View/Effects/Ex03_ImpactProfile.cs`

**Tipos:** `struct Ex03_ImpactProfile`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DefaultTable` | static | `Ex03_ImpactProfile[]` | — | 52 |
| `DefaultFor` | static | `Ex03_ImpactProfile` | `SurfaceKind surface` | 65 |

**Propiedades:** `IsEmpty`

## `Assets/E_VFX/Final/Controller/Effects/Ex03_ImpactosBala/Ex03_ImpactosBalaController.cs`

**Tipos:** `class Ex03_ImpactosBalaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SafeNormal` | static | `Vector3` | `Vector3 normal, Vector3 bulletDirection` | 42 |

**Propiedades:** `PublishedCount`, `SkippedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ex03_ImpactosBalaInstaller.cs`

**Tipos:** `class Ex03_ImpactosBalaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ex03_ImpactosBalaPlayTests.cs`

**Tipos:** `class Ex03_ImpactosBalaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 49 |
| `TearDown` |  | `void` | — | 79 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 86 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 98 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 114 |
| `Holes_ShowOnAPanel` |  | `IEnumerator` | — | 147 |
| `Holes_KeepTheLast64` |  | `IEnumerator` | — | 222 |
| `WaterAndFlesh_LeaveNoHole` |  | `IEnumerator` | — | 238 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 251 |
| `View_ReinitOnReset` |  | `IEnumerator` | — | 270 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 284 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 300 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex03_ImpactosBalaScenario.cs`

**Tipos:** `class Ex03_ImpactosBalaScenario`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ImpactPoint` |  | `Vector3` | `int target, int shot` | 56 |
| `IsHorizontal` | static | `bool` | `int target` | 62 |
| `Spacing` | static | `float` | `int target` | 68 |
| `ShotTime` | static | `float` | `int target, int shot` | 74 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex03_ImpactosBalaScenarioAsset.cs`

**Tipos:** `class Ex03_ImpactosBalaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ex03_ImpactosBalaTests.cs`

**Tipos:** `class Ex03_ImpactosBalaTests`, `class UnityChecks`, `class SphereWorld`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 42 |
| `Profiles_CoverAllSurfaceKinds` |  | `void` | — | 55 |
| `Profiles_MatchTheCard` |  | `void` | — | 83 |
| `Controller_SkipsFlesh` |  | `void` | — | 104 |
| `Controller_CopiesPointAndNormalizesNormal` |  | `void` | — | 118 |
| `Controller_Dispose_ReleasesSubscription` |  | `void` | — | 134 |
| `Plan_VelocitiesLeaveAlongTheNormal` |  | `void` | — | 148 |
| `Plan_WaterGoesUpInANarrowColumn` |  | `void` | — | 164 |
| `Plan_SparksOnlyWhereTheCardSays` |  | `void` | — | 175 |
| `Plan_CountsFitTheGraph` |  | `void` | — | 183 |
| `Plan_FinishesBeforeTwoSeconds` |  | `void` | — | 206 |
| `Timeline_AgesGrowAndSaturate` |  | `void` | — | 221 |
| `VelocityBox_InvalidNormal_GoesUp` |  | `void` | — | 238 |
| `Holes_RingBufferOf64` |  | `void` | — | 250 |
| `HoleAlpha_StaysTwentySecondsThenFades` |  | `void` | `float age, float expected` | 288 |
| `Hash_IsDeterministicAndSpread` |  | `void` | — | 294 |
| `Scenario_FitsInLoop` |  | `void` | — | 313 |
| `Scenario_FinalCatchesTheWaterColumn` |  | `void` | — | 324 |
| `Water_IsAColumnOfDropsNotABall` |  | `void` | — | 341 |
| `Station_WaterColumnStaysLeftOfTheFicha` |  | `void` | — | 361 |
| `Holes_ReadFromTheStationCamera` |  | `void` | — | 391 |
| `Chain_FiveTargetsThreeShotsEach` |  | `void` | — | 415 |
| `Graph_HasThreeSystemsInGroups` |  | `void` | — | 465 |
| `Graph_OutputsUseOwnShaderGraphsWithoutSubgraphs` |  | `void` | — | 473 |
| `HoleShader_HasPolarCoordinatesAndDistance` |  | `void` | — | 481 |
| `Probe` | static | `void` | — | 541 |
| `HasThreeSystems` | static | `void` | — | 550 |
| `OutputsWithoutSubgraphs` | static | `void` | — | 564 |
| `HoleShader` | static | `void` | — | 581 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 604 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 613 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 617 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 622 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 635 |
| `Clear` |  | `void` | — | 647 |
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 654 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 659 |
| `Set` |  | `void` | `string name, Vector3 position` | 703 |
| `Position` |  | `Vector3` | `string anchorName` | 708 |
| `Has` |  | `bool` | `string anchorName` | 713 |

**Propiedades:** `Anchors`, `EntityCount`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ex03_ImpactosBala/Ex03_ImpactosBalaView.cs`

**Tipos:** `class Ex03_ImpactosBalaView`, `struct Ex03_BurstPlan`, `struct Ex03_Timeline`, `class Ex03_HoleRing`, `class Ex03_ImpactosBalaMath`, `struct Tuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex03_ImpactosBalaViewConfig viewConfig, Ex03_ImpactosBalaView emitter,` | 160 |
| `Tuning` | static | `Ex03_ImpactosBalaMath.Tuning` | `Ex03_ImpactosBalaViewConfig source` | 336 |
| `Play` |  | `void` | `in Ex03_BurstPlan plan, Ex03_ImpactosBalaViewConfig viewConfig` | 355 |
| `OnRent` |  | `void` | — | 441 |
| `OnReturn` |  | `void` | — | 464 |
| `Push` |  | `int` | — | 539 |
| `Clear` |  | `void` | — | 552 |
| `CreateDefault` | static | `Tuning` | — | 588 |
| `SafeNormal` | static | `Vector3` | `Vector3 normal` | 606 |
| `VelocityBox` | static | `void` | `Vector3 normal, float speedMin, float speedMax, float spreadDegrees, o` | 622 |
| `Clamp` | static | `int` | `int count, int capacity` | 637 |
| `SparkCount` | static | `int` | `float sparks01, int sparkCountMax` | 643 |
| `Compute` | static | `Ex03_BurstPlan` | `Vector3 normal, in Ex03_ImpactProfile profile, in Tuning tuning` | 650 |
| `Evaluate` | static | `Ex03_Timeline` | `in Ex03_BurstPlan plan, float seconds` | 689 |
| `HoleAlpha` | static | `float` | `float age, float lifetime, float fade` | 703 |
| `Hash01` | static | `float` | `Vector3 point, int salt` | 719 |

**Propiedades:** `IsDirector`, `Effect`, `Config`, `IsPlaying`, `IsEventPending`, `LastPlan`, `LastEmitter`, `LastHole`, `ActiveEmitters`, `LiveHoles`, `IsFinished`, `HasParticles`, `Capacity`, `Count`, `Pushed`, `IsFull`, `OldestSlot`

## `Assets/E_VFX/Final/Config/View/Effects/Ex03_ImpactosBalaViewConfig.cs`

**Tipos:** `class Ex03_ImpactosBalaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ProfileFor` |  | `Ex03_ImpactProfile` | `SurfaceKind surface` | 51 |
| `ResetToDefaults` |  | `void` | — | 58 |

## `Assets/E_VFX/Final/Controller/Effects/Ex04_Trazadoras/Ex04_TrazadorasController.cs`

**Tipos:** `struct Ex04_TrazadorasControllerSettings`, `class Ex04_TrazadorasController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ex04_TrazadorasControllerSettings` | — | 30 |
| `WithDefaults` |  | `Ex04_TrazadorasControllerSettings` | — | 41 |

**Propiedades:** `Settings`, `PublishedCount`, `SkippedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ex04_TrazadorasInstaller.cs`

**Tipos:** `class Ex04_TrazadorasInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ex04_TrazadorasPlayTests.cs`

**Tipos:** `class Ex04_TrazadorasPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 52 |
| `TearDown` |  | `void` | — | 95 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 131 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 145 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 160 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 183 |
| `Streak_ReturnsToPoolAfterArrival` |  | `IEnumerator` | — | 201 |
| `HundredShots_AtMost32Active_NoExceptions` |  | `void` | — | 214 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 228 |
| `Unbind_ReleasesEverything` |  | `void` | — | 239 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex04_TrazadorasScenarioAsset.cs`

**Tipos:** `class Ex04_TrazadorasScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 13 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ex04_TrazadorasTests.cs`

**Tipos:** `class Ex04_TrazadorasTests`, `class Anchors`, `class World`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 51 |
| `Controller_TracerSpawned_PublishesTracerCueWithSameData` |  | `void` | — | 70 |
| `Controller_SkipsTooShortOrWithoutSpeed` |  | `void` | — | 85 |
| `Controller_ScalesAndCapsSpeed` |  | `void` | — | 99 |
| `Controller_ZeroSettings_UseDefaults` |  | `void` | — | 116 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 127 |
| `Streak_HeadReachesEndAtDistanceOverSpeed` |  | `void` | — | 142 |
| `Streak_LengthIsMinOfMaxLengthAndTraveled` |  | `void` | — | 162 |
| `Streak_RetractsInTailSecondsAndFinishes` |  | `void` | — | 175 |
| `Streak_InvalidInput_FinishesImmediately` |  | `void` | — | 195 |
| `Scenario_LastCueFitsLoop_AndFiresFifteenShots` |  | `void` | — | 204 |
| `Scenario_WithHitscanBallistics_TracersEndOnPlate_AndThreeFlyAtCapture` |  | `void` | — | 223 |
| `GraphBuilder_UsesTheSeedPathAndCode` |  | `void` | — | 272 |
| `Position` |  | `Vector3` | `string anchorName` | 294 |
| `Has` |  | `bool` | `string anchorName` | 304 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 322 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 329 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 333 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 337 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 342 |
| `Clear` |  | `void` | — | 346 |
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 352 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 357 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ex04_Trazadoras/Ex04_TrazadorasView.cs`

**Tipos:** `class Ex04_TrazadorasView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex04_TrazadorasViewConfig viewConfig, TracerStreakView prefab` | 30 |

**Propiedades:** `Config`, `StreakPrefab`, `LaunchedCount`, `DroppedCount`, `ActiveCount`

## `Assets/E_VFX/Final/Controller/Effects/Ex05_Crateres/Ex05_CrateresController.cs`

**Tipos:** `struct Ex05_CrateresControllerSettings`, `class Ex05_CrateresController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ex05_CrateresControllerSettings` | — | 26 |
| `Resolved` |  | `Ex05_CrateresControllerSettings` | — | 36 |

**Propiedades:** `Settings`, `LiveCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ex05_CrateresInstaller.cs`

**Tipos:** `class Ex05_CrateresInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ex05_CrateresPlayTests.cs`

**Tipos:** `class Ex05_CrateresPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Prefab_HasCraterMeshAndSmoke` |  | `void` | — | 86 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 102 |
| `Cue_CenteredWithScaledRadius_AndChangesPixels` |  | `IEnumerator` | — | 127 |
| `Merge_GrowsTheSameCrater_AndHeatCools` |  | `IEnumerator` | — | 170 |
| `Recycle_FadesAndReturns` |  | `IEnumerator` | — | 189 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 207 |
| `NoErrorsInLog_AndUnbindReleases` |  | `IEnumerator` | — | 223 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex05_CrateresScenarioAsset.cs`

**Tipos:** `class Ex05_CrateresScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 13 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ex05_CrateresTests.cs`

**Tipos:** `class Ex05_CrateresTests`, `class ControllerRig`, `class StationRig`, `class FlatGround`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Controller_Created_PublishesActiveCueWithModelRadius` |  | `void` | — | 32 |
| `Controller_Merge_RepublishesSameId` |  | `void` | — | 49 |
| `Controller_Recycled_PublishesInactiveWithLastData` |  | `void` | — | 68 |
| `Controller_TinyRadius_IsIgnored` |  | `void` | — | 88 |
| `Controller_Dispose_ReleasesDomainSubscriptions` |  | `void` | — | 99 |
| `Settings_Resolved_ReplacesInvalidValues` |  | `void` | — | 113 |
| `Scenario_FitsInLoop` |  | `void` | — | 122 |
| `Scenario_WithRealModels_CreatesMergesAndCreatesAnother` |  | `void` | — | 133 |
| `Model_SeventeenthExplosion_RecyclesTheOldest` |  | `void` | — | 166 |
| `View_DrawRadiusAndCooling` |  | `void` | — | 187 |
| `Dispose` |  | `void` | — | 231 |
| `Run` |  | `void` | `IShowcaseScenario scenario, float until, float dt = 1f / 30f` | 284 |
| `Dispose` |  | `void` | — | 301 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 337 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 342 |
| `Add` |  | `void` | `string name, Vector3 position` | 361 |
| `Position` |  | `Vector3` | `string anchorName` | 366 |
| `Has` |  | `bool` | `string anchorName` | 371 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 381 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 386 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 390 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 394 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 399 |
| `Clear` |  | `void` | — | 403 |

**Propiedades:** `Log`, `Domain`, `Cues`, `Controller`, `Craters`, `Log`, `Domain`, `Cues`, `Context`, `Craters`, `Times`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ex05_Crateres/Ex05_CrateresView.cs`

**Tipos:** `class Ex05_CrateresView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex05_CrateresViewConfig viewConfig, CraterDecalView decal` | 49 |
| `TryGetDecal` |  | `bool` | `int craterId, out CraterDecalView decal` | 56 |

**Propiedades:** `Config`, `DecalPrefab`, `ShownCount`, `DecalCount`

## `Assets/E_VFX/Final/Config/View/Effects/Ex05_CrateresViewConfig.cs`

**Tipos:** `struct CraterSurfaceTint`, `class Ex05_CrateresViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DrawRadius` |  | `float` | `float cueRadius` | 77 |
| `TintFor` |  | `Color` | `SurfaceKind surface` | 83 |
| `DrawRadiusAt` | static | `float` | `float cueRadius, float factor` | 100 |
| `HeatAt` | static | `float` | `float elapsed, float coolSeconds` | 106 |
| `EaseOut` | static | `float` | `float t01` | 113 |

## `Assets/E_VFX/Final/Controller/Effects/Ex06_Clima/Ex06_ClimaController.cs`

**Tipos:** `struct Ex06_ClimaControllerSettings`, `class Ex06_ClimaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ex06_ClimaControllerSettings` | — | 29 |
| `Resolved` |  | `Ex06_ClimaControllerSettings` | — | 40 |
| `PrecipitationWind` | static | `Vector3` | `Vector3 direction, float speed, float maxSpeed` | 99 |
| `AshCover` | static | `float` | `LevelTheme theme, PrecipitationKind kind, float intensity01` | 108 |
| `RainIntensity` | static | `float` | `PrecipitationKind kind, float intensity01` | 114 |

**Propiedades:** `Settings`, `Wind`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ex06_ClimaInstaller.cs`

**Tipos:** `class Ex06_ClimaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ex06_ClimaPlayTests.cs`

**Tipos:** `class Ex06_ClimaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Prefab_HasRainAndAshRigs` |  | `void` | — | 75 |
| `IntensityZero_NoParticles` |  | `IEnumerator` | — | 100 |
| `Rain_FallsSlantedAndSplashes` |  | `IEnumerator` | — | 120 |
| `Ash_IsSlowAndDrifts` |  | `IEnumerator` | — | 158 |
| `View_CrossfadeKeepsBothAlive` |  | `IEnumerator` | — | 180 |
| `Wetness_DarkensTargets_AndResetRestores` |  | `IEnumerator` | — | 201 |
| `NoErrorsInLog_AndUnbindReleases` |  | `IEnumerator` | — | 232 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ex06_ClimaScenarioAsset.cs`

**Tipos:** `class Ex06_ClimaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 13 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ex06_ClimaTests.cs`

**Tipos:** `class Ex06_ClimaTests`, `class ControllerRig`, `class StationRig`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Controller_Weather_PublishesPrecipitationAndWetness` |  | `void` | — | 30 |
| `Controller_ReemitsOnWind` |  | `void` | — | 51 |
| `Controller_IgnoresTinyChanges` |  | `void` | — | 70 |
| `Controller_AshCover_OnlyCityWithAsh` |  | `void` | — | 88 |
| `Controller_WithoutWetness_PublishesOnlyPrecipitation` |  | `void` | — | 101 |
| `Controller_Dispose_ReleasesDomainSubscriptions` |  | `void` | — | 112 |
| `Settings_Resolved_ReplacesInvalidValues` |  | `void` | — | 126 |
| `Scenario_FitsInLoop` |  | `void` | — | 137 |
| `Scenario_WithRealModels_RainThenAshThenGust` |  | `void` | — | 148 |
| `View_CrossfadeKeepsBothAlive` |  | `void` | — | 191 |
| `Surface_WetIsDarkerAndGlossier_AshIsLighter` |  | `void` | — | 217 |
| `Dispose` |  | `void` | — | 260 |
| `LastWetnessBefore` |  | `SurfaceWetnessCue` | `float seconds` | 317 |
| `Run` |  | `void` | `IShowcaseScenario scenario, float until, float dt = 1f / 30f` | 328 |
| `Dispose` |  | `void` | — | 345 |
| `Position` |  | `Vector3` | `string anchorName` | 389 |
| `Has` |  | `bool` | `string anchorName` | 394 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 404 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 409 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 413 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 417 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 422 |
| `Clear` |  | `void` | — | 426 |

**Propiedades:** `Log`, `Domain`, `Cues`, `Controller`, `Precipitations`, `Wetness`, `Log`, `Domain`, `Cues`, `Context`, `Precipitations`, `PrecipitationTimes`, `Wetness`, `WetnessTimes`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ex06_Clima/Ex06_ClimaView.cs`

**Tipos:** `class Ex06_ClimaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex06_ClimaViewConfig viewConfig, ParticleSystem rainSystem, ParticleSy` | 83 |
| `AddTarget` |  | `void` | `GameObject target` | 94 |
| `ClearTargets` |  | `void` | — | 102 |
| `Advance` |  | `void` | `float dt` | 200 |

**Propiedades:** `Config`, `Rain`, `Splash`, `Mist`, `Ash`, `Embers`, `TargetCount`, `RainTarget`, `AshTarget`, `RainLevel`, `AshLevel`, `Wind`, `Wetness`, `AshCover`, `RainParticles`, `SplashParticles`, `AshParticles`, `TotalParticles`

## `Assets/E_VFX/Final/Config/View/Effects/Ex06_ClimaViewConfig.cs`

**Tipos:** `class Ex06_ClimaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ShaderIntensity` |  | `float` | `float level01` | 66 |
| `SurfaceColor` |  | `Color` | `float wetness01, float ashCover01` | 72 |
| `SurfaceSmoothness` |  | `float` | `float wetness01, float ashCover01` | 78 |
| `Slew` | static | `float` | `float current, float target, float dt, float seconds` | 88 |
| `Smooth` | static | `float` | `float current, float target, float dt, float seconds` | 95 |
| `SurfaceColorAt` | static | `Color` | `Color dry, Color wet, Color ash, float ashCoverMax, float wetness01, f` | 112 |
| `SurfaceSmoothnessAt` | static | `float` | `float dry, float wet, float ashCoverMax, float wetness01, float ashCov` | 119 |

## `Assets/E_VFX/Final/Bridge/Explosions/ExplosionDedupSettings.cs`

**Tipos:** `struct ExplosionDedupSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Standard` | static | `ExplosionDedupSettings` | — | 45 |

## `Assets/E_VFX/Final/Bridge/Explosions/ExplosionDeduper.cs`

**Tipos:** `class ExplosionDeduper`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Report` |  | `ExplosionReportOutcome` | `in ExplosionReport report` | 48 |
| `IsEcho` |  | `bool` | `Vector3 point, float now, bool longWindow` | 77 |
| `Flush` |  | `int` | `float now, List<ExplosionObserved> output` | 104 |
| `Reset` |  | `void` | — | 125 |

**Propiedades:** `Settings`, `PendingCount`, `RecentCount`, `PublishedTotal`, `MergedTotal`, `LateTotal`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/ExplosionDeduperTests.cs`

**Tipos:** `class ExplosionDeduperTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TwoReportsOfTheSameExplosion_GiveOneCommand` |  | `void` | — | 28 |
| `Merge_KeepsTheBestSource_InAnyOrder_AndCompletesTheData` |  | `void` | `bool grenadeFirst` | 43 |
| `FarApart_AreTwoExplosions` |  | `void` | — | 64 |
| `SameEmitter_Merges_EvenFarApart_AndTheChargeWins` |  | `void` | — | 74 |
| `OutsideTheMergeWindow_AreTwoExplosions` |  | `void` | — | 91 |
| `LateReport_OfAPublishedExplosion_IsDropped` |  | `void` | — | 99 |
| `IsEcho_SeesPendingAndRecent_WithTwoWindows` |  | `void` | — | 112 |
| `Flush_Appends_AndKeepsArrivalOrder` |  | `void` | — | 130 |
| `Reset_ForgetsEverything` |  | `void` | — | 145 |
| `SourceRank_ChargeOverGrenadeOverVehicleOverStructureOverProjectile` |  | `void` | — | 159 |

## `Assets/E_VFX/Final/View/Effects/Ps01_ExplosionBombardeo/ExplosionLightView.cs`

**Tipos:** `class ExplosionLightView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Light lightComponent` | 32 |
| `Falloff` | static | `float` | `float t, float seconds` | 38 |
| `Flash` |  | `void` | `float intensity, float range, Color color, float seconds` | 50 |
| `OnRent` |  | `void` | — | 106 |
| `OnReturn` |  | `void` | — | 113 |

**Propiedades:** `Light`, `IsActive`, `Seconds`, `PeakIntensity`, `IsFinished`

## `Assets/E_VFX/Final/Composition/Installers/Game/ExplosionMirrorInstaller.cs`

**Tipos:** `class ExplosionMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 41 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/ExplosionMirrorModel.cs`

**Tipos:** `class ExplosionMirrorModel`, `struct Recent`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 51 |

**Propiedades:** `Settings`, `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Game/ExplosionMirrorModelInstaller.cs`

**Tipos:** `class ExplosionMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/ExplosionMirrorModelTests.cs`

**Tipos:** `class ExplosionMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 19 |
| `TearDown` |  | `void` | — | 26 |
| `Observed_IsPublishedAsExplosionOccurred_WithTheGameValues` |  | `void` | — | 34 |
| `MissingValues_AreSanitized` |  | `void` | — | 50 |
| `PowerAboveOne_IsClamped_AndNonFinitePositions_AreDropped` |  | `void` | — | 62 |
| `TheSameExplosionReportedTwice_IsPublishedOnce` |  | `void` | — | 72 |
| `TwoRealExplosions_ArePublished_FarApart_LaterOrFromAnotherSource` |  | `void` | — | 82 |
| `ManyExplosions_InOneFrame_AreAllPublished_WhenDistinct` |  | `void` | — | 94 |
| `HardResync_ForgetsTheDuplicateMemory_SectorLoadedDoesNot` |  | `void` | — | 105 |
| `Dispose_Unsubscribes` |  | `void` | — | 119 |
| `Settings_ZeroOrNaN_FallBackToDefaults` |  | `void` | — | 128 |

## `Assets/E_VFX/Final/Model/Mirror/ExplosionMirrorSettings.cs`

**Tipos:** `struct ExplosionMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ExplosionMirrorSettings` | — | 31 |
| `Resolved` |  | `ExplosionMirrorSettings` | — | 42 |

## `Assets/E_VFX/Final/Model/Shared/ExplosionModel.cs`

**Tipos:** `struct ExplosionSettings`, `class ExplosionModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ExplosionSettings` | — | 43 |
| `WithDefaults` |  | `ExplosionSettings` | — | 60 |
| `DamageOf` |  | `float` | `ExplosionKind kind` | 78 |
| `Dispose` |  | `void` | — | 122 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Models/ExplosionModelInstaller.cs`

**Tipos:** `class ExplosionModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/ExplosionModelTests.cs`

**Tipos:** `class ExplosionModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 21 |
| `TearDown` |  | `void` | — | 30 |
| `Damage_FallsOffLinearlyWithDistance` |  | `void` | — | 60 |
| `Damage_NothingBeyondRadius` |  | `void` | — | 76 |
| `Damage_ScalesWithPowerAndKind` |  | `void` | — | 88 |
| `Damage_FieldsAreExplosionOutwardFromCenter` |  | `void` | — | 99 |
| `Damage_BelowMinimumIsDiscarded` |  | `void` | — | 115 |
| `Damage_FalloffPowerShapesTheCurve` |  | `void` | — | 126 |
| `Incendiary_IgnitesByZone` |  | `void` | — | 139 |
| `NonIncendiary_DoesNotIgnite` |  | `void` | `ExplosionKind kind` | 156 |
| `Ec01_WallsInsideRadiusGetDamaged` |  | `void` | — | 166 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 178 |
| `Dispose_Unsubscribes` |  | `void` | — | 189 |

## `Assets/E_VFX/Final/Bridge/Explosions/ExplosionReport.cs`

**Tipos:** `struct ExplosionReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToCommand` |  | `ExplosionObserved` | — | 51 |

## `Assets/E_VFX/Final/Bridge/Explosions/ExplosionSourceRank.cs`

**Tipos:** `class ExplosionSourceRank`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Of` | static | `int` | `ExplosionSource source` | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/F2/F2ForjaTests.cs`

**Tipos:** `class F2ForjaTests`, `class CountingLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Names_AreTheSevenOfThePlan_AndBuildAllFollowsTheOrder` |  | `void` | — | 29 |
| `UnknownName_Throws` |  | `void` | — | 43 |
| `EveryMesh_IsValid_WindingMatchesNormals_AndFitsUInt16` |  | `void` | — | 49 |
| `Build_IsDeterministic` |  | `void` | — | 66 |
| `QuadCamara_IsUnitQuadFacingMinusZ_WithCenteredUv1` |  | `void` | — | 86 |
| `AnilloSuelo_Has64Segments_FlatOnY_FacingUp_BetweenRadii` |  | `void` | — | 106 |
| `ColumnaBaliza_IsAnOpenTube_UnitHeight_NormalsRadial` |  | `void` | — | 128 |
| `CintaYEstandarte_FixedEdgeIsUZero_AndTheyFaceMinusZ` |  | `void` | — | 148 |
| `Medalla_IsACoinAroundZ_FrontFacesMinusZ_PlanarUv_MirroredBack` |  | `void` | — | 180 |
| `Mastil_IsSevenMetersPlusBall_PivotAtTheBase` |  | `void` | — | 230 |
| `SegmentTable_MatchesTheStandardDisplay` |  | `void` | — | 244 |
| `SegmentTable_AllDigitsAreDistinct` |  | `void` | — | 271 |
| `SegmentGeometry_FitsTheCell_AndBarsDoNotOverlap` |  | `void` | `double thickness` | 280 |
| `SubGraphNames_AreSevenUniqueSgsNames_InTheSharedFolder` |  | `void` | — | 304 |
| `SubGraphNames_DoNotCollideWithPhase1` |  | `void` | — | 319 |
| `Info` |  | `void` | `string message` | 331 |
| `Warn` |  | `void` | `string message` | 332 |
| `Error` |  | `void` | `string message` | 333 |
| `BuildAll_GeneratesTheSevenSubGraphs_ValidatorPasses_AndIsIdempotent` |  | `void` | — | 337 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/Support/FactLog.cs`

**Tipos:** `class FactLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForGameModels` | static | `FactLog` | `IDomainBus bus` | 44 |
| `Clear` |  | `void` | — | 109 |
| `Dispose` |  | `void` | — | 114 |

**Propiedades:** `Messages`, `Names`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/Support/FakeAchievementStore.cs`

**Tipos:** `class FakeAchievementStore`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MarkUnlocked` |  | `bool` | `AchievementId id` | 21 |
| `ResetAll` |  | `void` | — | 34 |

**Propiedades:** `UnlockedMask`, `ResetCount`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/Support/FakeEntityLocator.cs`

**Tipos:** `class FakeEntityLocator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Set` |  | `FakeEntityLocator` | `int id, Vector3 position` | 15 |
| `TryGetPosition` |  | `bool` | `EntityId id, out Vector3 position` | 21 |
| `TryGetAimPoint` |  | `bool` | `EntityId id, HitZone zone, out Vector3 point` | 26 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/Support/FakeInstallContext.cs`

**Tipos:** `class FakeInstallContext`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Own` |  | `void` | `IDisposable disposable` | 61 |
| `AddTickable` |  | `void` | `ITickable tickable` | 66 |
| `TryMarkInstalled` |  | `bool` | `string key` | 71 |
| `Dispose` |  | `void` | — | 76 |

**Propiedades:** `Domain`, `Cues`, `Clock`, `Scheduler`, `Random`, `Log`, `MarkedKeys`

## `Assets/E_VFX/Final/Tests/Game/EditMode/UI/FakeOptionsView.cs`

**Tipos:** `class FakeOptionsView`, `class FakeEffectPreview`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IReadOnlyList<OptionsPage> pages, ITextProvider text` | 41 |
| `SetOpen` |  | `void` | `bool open` | 48 |
| `ShowPage` |  | `void` | `int index` | 53 |
| `SetRow` |  | `void` | `in OptionRowState state` | 58 |
| `SetStatus` |  | `void` | `string text` | 64 |
| `ShowConfirm` |  | `void` | `string question, string yes, string no` | 69 |
| `HideConfirm` |  | `void` | — | 75 |
| `RaiseToggle` |  | `void` | `string id, bool value` | 81 |
| `RaiseSlider` |  | `void` | `string id, float value` | 86 |
| `RaiseChoice` |  | `void` | `string id, int delta` | 91 |
| `RaiseAction` |  | `void` | `string id` | 96 |
| `RaisePage` |  | `void` | `int index` | 101 |
| `RaisePageStep` |  | `void` | `int delta` | 106 |
| `RaiseClose` |  | `void` | — | 111 |
| `RaiseConfirmAccepted` |  | `void` | — | 116 |
| `RaiseConfirmCancelled` |  | `void` | — | 121 |
| `CanPreview` |  | `bool` | `string effectCode` | 134 |
| `Preview` |  | `PreviewResult` | `string effectCode` | 139 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/Support/FakePortSource.cs`

**Tipos:** `class FakePortSource`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Register` |  | `void` | `IPortRegistry registry` | 17 |

## `Assets/E_VFX/Final/View/Effects/Ec03_DestruccionEtapas/FallingPiece.cs`

**Tipos:** `struct FallingPieceSettings`, `class FallingPiece`, `class FallingPieceMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `FallingPieceSettings` | `float floorHeight` | 17 |
| `Reset` |  | `void` | — | 97 |
| `Release` |  | `void` | `Vector3 velocity, Vector3 spinAxis, float spinDegreesPerSecond, float ` | 113 |
| `AdvanceTo` |  | `void` | `float elapsedSinceRelease, in FallingPieceSettings settings` | 128 |
| `BottomHeight` |  | `float` | — | 151 |
| `WorldCenter` |  | `Vector3` | — | 157 |
| `AngleAxis` | static | `Quaternion` | `float degrees, Vector3 axis` | 263 |
| `Normalize` | static | `Quaternion` | `Quaternion q` | 271 |
| `NLerp` | static | `Quaternion` | `Quaternion a, Quaternion b, float t` | 278 |
| `FromTo` | static | `Quaternion` | `Vector3 from, Vector3 to` | 291 |
| `LayFlat` | static | `Quaternion` | `Quaternion rotation` | 316 |
| `Hash01` | static | `float` | `int seed, int index, int channel` | 324 |

**Propiedades:** `Index`, `Stage`, `StartPosition`, `StartRotation`, `BoundsCenter`, `BoundsExtents`, `Position`, `Rotation`, `Velocity`, `Released`, `Resting`, `Delay`, `SimulatedSeconds`, `Bounces`

## `Assets/E_VFX/Final/Showcase/Ficha/FichaLayout.cs`

**Tipos:** `class FichaLayout`, `struct FichaPlacement`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CheckIconCenter` | static | `Vector2` | `int index` | 118 |
| `CheckLabelRect` | static | `Vector4` | `int index` | 126 |
| `CategoryColor` | static | `Color` | `EffectCategory category` | 168 |
| `TextOn` | static | `Color` | `Color background` | 189 |
| `BandContrast` | static | `float` | `Color text, Color background` | 200 |
| `SrgbToLinear` | static | `float` | `float value` | 211 |
| `CheckColor` | static | `Color` | `TriState state` | 217 |
| `CheckAt` | static | `TriState` | `in ConsignaChecks checks, int index` | 230 |
| `HasMeasurement` | static | `bool` | `in ConsignaChecks measured` | 252 |
| `FormatCode` | static | `string` | `string code` | 268 |
| `FormatNumber` | static | `string` | `int number` | 274 |
| `FormatSeconds` | static | `string` | `float seconds` | 280 |
| `FormatLoop` | static | `string` | `float seconds` | 286 |
| `FormatFooter` | static | `string` | `string methodLabel, string driverLabel` | 292 |
| `PlaceFromCamera` | static | `void` | `Vector3 cameraPosition, Quaternion cameraRotation, float groundY, out ` | 306 |
| `PlaceFromCamera` | static | `void` | `Vector3 cameraPosition, Quaternion cameraRotation, float groundY, in F` | 316 |
| `PlateCenterHeightFor` | static | `float` | `in FichaPlacement placement` | 335 |
| `PlateOffsetXZ` | static | `Vector2` | `float forwardX, float forwardZ, in FichaPlacement placement` | 344 |
| `Clamped` |  | `FichaPlacement` | — | 383 |

**Propiedades:** `IsStandard`

## `Assets/E_VFX/Final/Tests/EditMode/Showcase/FichaLayoutTests.cs`

**Tipos:** `class FichaLayoutTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EveryCategoryBand_TextReachesFourAndAHalfToOne` |  | `void` | — | 29 |
| `LightBands_UseBlackText_DarkBandsUseWhite` |  | `void` | — | 46 |
| `LogroBand_HasItsOwnColor_DistinctFromEveryOtherCategory` |  | `void` | — | 60 |
| `BandContrast_ReproducesWhatTheReviewMeasured` |  | `void` | — | 79 |
| `StandardPlacement_IsThePlanOne` |  | `void` | — | 94 |
| `Placement_IsClampedToTheLimits` |  | `void` | — | 106 |
| `PlateOffset_TurnsToTheRightOfTheGaze` |  | `void` | — | 117 |
| `Table_ReadsRows_ClampsAndReportsProblems` |  | `void` | — | 132 |
| `ProjectTable_IsCleanAndNamesRealStations` |  | `void` | — | 156 |

## `Assets/E_VFX/Final/Tests/PlayMode/Showcase/FichaTests.cs`

**Tipos:** `class FichaTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 30 |
| `TearDown` |  | `void` | — | 76 |
| `Shows_CodeNumberNameAndDescription` |  | `void` | — | 87 |
| `Shows_LoopDuration` |  | `void` | — | 98 |
| `Shows_TenChecklistItems_WithDeclaredStates` |  | `void` | — | 104 |
| `UsesMeasured_WhenTheValidatorMeasured` |  | `void` | — | 119 |
| `Bar_FollowsStationProgressCue` |  | `void` | — | 134 |
| `ResetCue_ReturnsTheBarToZero` |  | `void` | — | 149 |
| `Badges_FollowTitularAndIntegrated` |  | `void` | — | 159 |
| `Unbind_ReleasesSubscriptions` |  | `void` | — | 174 |

## `Assets/E_VFX/Final/Catalog/FichaText.cs`

**Tipos:** `class FichaText`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CheckLabel` | static | `string` | `int index` | 31 |
| `MethodLabel` | static | `string` | `EffectMethod method` | 42 |
| `CategoryLabel` | static | `string` | `EffectCategory category` | 58 |
| `ControlLabel` | static | `string` | `EffectControlKind control` | 75 |
| `DriverLabel` | static | `string` | `DynamicDriver driver` | 87 |
| `WordCount` | static | `int` | `string text` | 103 |

## `Assets/E_VFX/Final/Showcase/Ficha/FichaView.cs`

**Tipos:** `struct FichaParts`, `class FichaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CheckLabelText` |  | `string` | `int index` | 74 |
| `CheckState` |  | `TriState` | `int index` | 80 |
| `CheckMesh` |  | `Mesh` | `int index` | 86 |
| `SetParts` |  | `void` | `in FichaParts fichaParts` | 97 |
| `Configure` |  | `void` | `EffectDefinition effect` | 107 |
| `Apply` |  | `void` | — | 114 |
| `SetProgress` |  | `void` | `float progress01` | 192 |

**Propiedades:** `Definition`, `Parts`, `Progress01`, `ShowsMeasured`, `IsPending`, `CodeText`, `NumberText`, `NameText`, `DescriptionText`, `LoopText`, `FooterText`, `CheckCount`

## `Assets/E_VFX/Final/Settings/FileSettingsStorage.cs`

**Tipos:** `class FileSettingsStorage`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryRead` |  | `StorageRead` | `out string text` | 26 |
| `TryWrite` |  | `bool` | `string text` | 45 |
| `TryQuarantine` |  | `bool` | — | 75 |
| `TryBackup` |  | `bool` | `string suffix` | 99 |

**Propiedades:** `Path`

## `Assets/E_VFX/Final/View/Effects/Ps03_FuegoChispas/FireEmitterView.cs`

**Tipos:** `class FireEmitterView`, `class FireEmitterSelection`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ps03_FuegoChispasViewConfig viewConfig, ParticleSystem flameSystem, Pa` | 114 |
| `OnRent` |  | `void` | — | 162 |
| `OnReturn` |  | `void` | — | 196 |
| `Ignite` |  | `void` | `int fireId, float radius, float intensity01, Vector3 wind` | 210 |
| `SetFire` |  | `void` | `float radius, float intensity01` | 239 |
| `SetWind` |  | `void` | `Vector3 wind` | 255 |
| `Extinguish` |  | `void` | — | 269 |
| `Advance` |  | `void` | `float dt` | 307 |
| `Score` | static | `float` | `bool burning, float targetIntensity01` | 582 |
| `Weakest` | static | `int` | `IReadOnlyList<float> scores` | 588 |
| `ShouldSteal` | static | `bool` | `float weakestScore, float incoming01` | 605 |

**Propiedades:** `FireId`, `IsRented`, `IsBurning`, `TargetIntensity`, `Intensity`, `LightLevel`, `Wind`, `Flames`, `Sparks`, `Smoke`, `Embers`, `FireLight`, `Config`, `LiveParticles`, `SystemsAlive`, `IsFinished`

## `Assets/E_VFX/Final/View/Effects/Ec02_GranadaIncendiaria/FirePoolQuadView.cs`

**Tipos:** `class FirePoolQuadView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Renderer renderer` | 38 |
| `Evaluate` | static | `bool` | `float elapsed, float endedAfter, float growSeconds, float shrinkSecond` | 80 |
| `OnRent` |  | `void` | — | 120 |
| `OnReturn` |  | `void` | — | 130 |
| `Begin` |  | `void` | `int areaId, Vector3 position, float radius, float durationSeconds, flo` | 140 |
| `End` |  | `void` | — | 167 |
| `Refresh` |  | `void` | — | 179 |

**Propiedades:** `PoolRenderer`, `AreaId`, `IsRunning`, `IsEnding`, `Growth`, `IsFinished`

## `Assets/E_VFX/Final/View/Effects/ShTr03_Llamas/FlameCardView.cs`

**Tipos:** `class FlameCardView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShTr03_LlamasViewConfig viewConfig, MeshRenderer renderer` | 52 |
| `OnRent` |  | `void` | — | 89 |
| `OnReturn` |  | `void` | — | 102 |
| `Ignite` |  | `void` | `Vector3 position, float size, float intensity01, float phase01, float ` | 113 |
| `SetTarget` |  | `void` | `Vector3 position, float size, float intensity01` | 125 |
| `Extinguish` |  | `void` | — | 134 |
| `SetWind` |  | `void` | `Vector3 direction, float strength01, float gust01` | 147 |
| `Advance` |  | `void` | `float deltaTime` | 166 |
| `ApplyFrame` |  | `void` | — | 178 |

**Propiedades:** `Generation`, `CurrentIntensity`, `IsBurning`, `IsFinished`

## `Assets/E_VFX/Final/Tests/EditMode/Shared/ForjasPurasTests.cs`

**Tipos:** `class ForjasGeometria2DTests`, `class ForjasMallasPurasTests`, `class ForjasAudioTests`, `class ForjasTexturasTests`, `class ForjasHigieneTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Random_IsDeterministicAndInRange` |  | `void` | — | 15 |
| `Noise_IsDeterministicBoundedAndSmooth` |  | `void` | — | 42 |
| `Polygon_AreaCentroidAndConvexity` |  | `void` | — | 66 |
| `Split_KeepsAreaAndSharesCutPoints` |  | `void` | — | 80 |
| `Subdivide_GivesExactCountConvexAndCoversOutline` |  | `void` | `int pieces, int seed` | 109 |
| `TJunctions_AreResolvedSoNeighboursShareEdges` |  | `void` | — | 137 |
| `Triangulate_CoversConcavePolygonsExactly` |  | `void` | — | 186 |
| `PolylineOutline_IsCounterClockwiseWithRightArea` |  | `void` | — | 217 |
| `BuildEverything` |  | `void` | — | 235 |
| `Catalog_HasEveryRequiredMeshAndNoDuplicates` |  | `void` | — | 264 |
| `EveryMesh_IsValidWithUnitNormalsFiniteTangentsAndConsistentWinding` |  | `void` | — | 290 |
| `Meshes_AreDeterministic` |  | `void` | — | 312 |
| `ClosedMeshes_AreWatertightWithPositiveVolume` |  | `void` | — | 331 |
| `Props_HaveTheExpectedSizesAndPivots` |  | `void` | — | 412 |
| `Icons_AreFlatInXyAndAboutOneCentimetreThick` |  | `void` | — | 433 |
| `WallPanel_Is3By2Point2With32By24Divisions` |  | `void` | — | 459 |
| `Flame_IsThreeCrossedQuadsWithVUp` |  | `void` | — | 476 |
| `Tracer_IsTwoCrossedQuadsAlongPlusZ` |  | `void` | — | 493 |
| `Terrain_Is6By6WithHillsUpTo1Point2AndCorrectNormals` |  | `void` | — | 509 |
| `Crater_IsADiscWithA12CentimetreRimAtThreeQuarters` |  | `void` | — | 554 |
| `GlassShards_AreFortyConvexPolygonsThatCoverThePane` |  | `void` | — | 591 |
| `GlassShards_CarryCentreEdgeDistanceAndPerShardColour` |  | `void` | — | 611 |
| `PrefracturedWall_Has24PiecesInThreeStagesThatSumTheVolume` |  | `void` | — | 654 |
| `PrefracturedWall_FirstStageIsEdgeOrTopAndCentresMatchTheMeshes` |  | `void` | — | 706 |
| `PrefracturedWall_JsonDescribesEveryPiece` |  | `void` | — | 741 |
| `Debris_AreConvexChunksOfTheRightSize` |  | `void` | — | 760 |
| `ConvexPolyhedron_ClipKeepsTheCorrectHalf` |  | `void` | — | 788 |
| `Mannequin_StandsAbout1Point8MetresWithFeetOnTheGround` |  | `void` | — | 805 |
| `Mannequin_PivotsAreAtTheJoints` |  | `void` | — | 825 |
| `Vegetation_HasFlexibilityZeroAtTheBaseAndOneAtTheTip` |  | `void` | — | 850 |
| `SynthesizeEverything` |  | `void` | — | 918 |
| `Wav_HeaderIsCanonicalPcm16Mono` |  | `void` | — | 930 |
| `Wav_SamplesRoundTripAndClip` |  | `void` | — | 965 |
| `AllClips_HaveTheRightLengthLevelAndAreDeterministic` |  | `void` | — | 984 |
| `OneShots_StartAndEndAtSilenceWithoutClicks` |  | `void` | — | 1017 |
| `Whistle_SweepsDownwardOverTwoSeconds` |  | `void` | — | 1033 |
| `Explosion_IsLoudAtTheStartDecaysAndIsMostlyBass` |  | `void` | — | 1045 |
| `Glass_IsMostlyHighFrequency` |  | `void` | — | 1065 |
| `Loops_JoinWithoutAClick` |  | `void` | `string name` | 1083 |
| `Fire_CracklesWithPeaksAboveItsBody` |  | `void` | — | 1102 |
| `Collapse_IsLowAndFadesOut` |  | `void` | — | 1110 |
| `Filters_AndLoopHelperBehave` |  | `void` | — | 1128 |
| `NoiseGray_IsDeterministicTilesAndUsesTheRange` |  | `void` | — | 1205 |
| `Checker_AlternatesAndGrayToRgbaExpands` |  | `void` | — | 1228 |
| `Forges_HaveNoMutableStaticState` |  | `void` | — | 1242 |

## `Assets/E_VFX/Final/Settings/Performance/FrameStats.cs`

**Tipos:** `struct FrameStats`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 31 |

**Propiedades:** `HasData`

## `Assets/E_VFX/Final/Settings/Performance/FrameStatsCalculator.cs`

**Tipos:** `class FrameStatsCalculator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Compute` | static | `FrameStats` | `float[] samplesMs, int count, float[] scratch` | 16 |
| `Percentile` | static | `float` | `float[] sorted, int n, float p` | 49 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/FrameStatsCalculatorTests.cs`

**Tipos:** `class FrameStatsCalculatorTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Compute_OneToHundred_GivesNearestRankPercentiles` |  | `void` | — | 13 |
| `Compute_IgnoresNonFiniteAndNonPositive_AndDoesNotTouchInput` |  | `void` | — | 32 |
| `Compute_EmptyOrNull_GivesNoData` |  | `void` | — | 46 |
| `Compute_SingleSpike_MovesP99ButNotP95` |  | `void` | — | 54 |
| `Compute_DoesNotAllocate` |  | `void` | — | 71 |

## `Assets/E_VFX/Final/Showcase/Camera/FreeCameraController.cs`

**Tipos:** `class FreeCameraController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Begin` |  | `void` | `Vector3 position, Quaternion rotation` | 35 |
| `Step` |  | `void` | `float deltaTime, Vector3 move, Vector2 lookDelta, bool fast` | 46 |

**Propiedades:** `Position`, `Rotation`

## `Assets/E_VFX/Final/Composition/Installers/Game/GameInstallSupport.cs`

**Tipos:** `class GameInstallSupport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ClaimSimulatorKeys` | static | `void` | `IInstallContext context, string owner, params string[] simulatorKeys` | 17 |

## `Assets/E_VFX/Final/Composition/Installers/Game/GameInstallers.cs`

**Tipos:** `class GameInstallers`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefaults` | static | `List<IInstaller>` | — | 30 |

**Propiedades:** `Keys`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/GameInstallersTests.cs`

**Tipos:** `class GameInstallersTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EveryInstaller_InstallsOneModel_OnlyOnce` |  | `void` | — | 32 |
| `NullContext_IsIgnored` |  | `void` | — | 49 |
| `KeysAndOrders_AreUnique_ModelRange_AndMirrorsGoBeforeTheirSimulators` |  | `void` | — | 58 |
| `Mirrors_ClaimTheKeysOfTheSimulatorsTheyReplace` |  | `void` | — | 81 |
| `ASimulatorAlreadyInstalled_IsReportedAsAnError` |  | `void` | — | 99 |
| `AchievementInstaller_WithAStore_LoadsTheProfile` |  | `void` | — | 111 |
| `AchievementAndHitAttribution_WorkWithoutTheirOptionalPorts` |  | `void` | — | 124 |
| `InstallerSettings_ReachTheModel` |  | `void` | — | 137 |
| `FullGameScope_EndToEnd_OneFactPerEvent` |  | `void` | — | 152 |

## `Assets/E_VFX/Final/Controller/Game/GameSoundController.cs`

**Tipos:** `struct SegmentAmbience`, `struct GameSoundSettings`, `class GameSoundController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `GameSoundSettings` | — | 49 |
| `KeyOf` | static | `int` | `SoundId sound` | 83 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Audio/GameSoundControllerTests.cs`

**Tipos:** `class GameSoundControllerTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 21 |
| `TearDown` |  | `void` | — | 31 |
| `FirstSegment_StartsItsAmbience` |  | `void` | — | 43 |
| `ForestToRoad_KeepsTheSameWindWithoutRestartingIt_ButUpdatesVolume` |  | `void` | — | 54 |
| `RoadToCity_StopsWindAndStartsAsh` |  | `void` | — | 67 |
| `SameSegmentTwice_PublishesNothingNew` |  | `void` | — | 82 |
| `Dispose_StopsWhatIsPlaying` |  | `void` | — | 93 |
| `EmptySettings_PlayNothing` |  | `void` | — | 106 |

## `Assets/E_VFX/Final/Composition/Services/GatedCueBus.cs`

**Tipos:** `class GatedCueBus`

**Propiedades:** `EffectCode`, `Inner`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Gate/GatedCueBusTests.cs`

**Tipos:** `class GatedCueBusTests`, `class FakeTuning`, `class RecordingObserver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 32 |
| `Enabled_AtFullIntensity_PassesTheSameCue_WithoutAskingTheScalers` |  | `void` | — | 63 |
| `Disabled_PublishesNothing` |  | `void` | — | 73 |
| `IntensityZeroOrLess_IsTheSameAsDisabled` |  | `void` | — | 88 |
| `Disabled_StillLetsResetCuePass` |  | `void` | — | 101 |
| `Disabled_StillLetsReleaseCuesPass_SoNothingStaysOn` |  | `void` | — | 110 |
| `Disabled_WithoutScalers_OnlyResetPasses` |  | `void` | — | 123 |
| `ChangesApplyImmediately_OnTheNextCue` |  | `void` | — | 135 |
| `Intensity_UsesTheScalerOfThatCueType` |  | `void` | — | 150 |
| `Intensity_AboveOne_IsAllowed` |  | `void` | — | 161 |
| `Intensity_TypeWithoutScaler_PassesUnchanged` |  | `void` | — | 170 |
| `Intensity_WithoutScalersRegistered_PassesUnchanged` |  | `void` | — | 179 |
| `Intensity_NaN_IsTreatedAsOne` |  | `void` | — | 188 |
| `Subscribe_GoesStraightToTheSceneBus` |  | `void` | — | 200 |
| `Observer_SeesCodeAndType` |  | `void` | — | 213 |
| `Constructor_RequiresBusTuningAndCode` |  | `void` | — | 227 |
| `Publish_DoesNotAllocateInSteadyState` |  | `void` | — | 237 |
| `IsEnabled` |  | `bool` | `string effectCode` | 305 |
| `OnCuePassed` |  | `void` | `string effectCode, Type cueType` | 317 |
| `OnCueBlocked` |  | `void` | `string effectCode, Type cueType` | 324 |

## `Assets/E_VFX/Final/Composition/Services/GatedInstallContext.cs`

**Tipos:** `class GatedInstallContext`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Own` |  | `void` | `IDisposable disposable` | 41 |
| `AddTickable` |  | `void` | `ITickable tickable` | 46 |
| `TryMarkInstalled` |  | `bool` | `string key` | 51 |

**Propiedades:** `Domain`, `Cues`, `Clock`, `Scheduler`, `Random`, `Log`

## `Assets/E_VFX/Final/Composition/Installers/Game/GrenadeMirrorInstaller.cs`

**Tipos:** `class GrenadeMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 41 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/GrenadeMirrorModel.cs`

**Tipos:** `class GrenadeMirrorModel`, `class Track`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsTracked` |  | `bool` | `int grenadeId` | 57 |
| `Dispose` |  | `void` | — | 62 |

**Propiedades:** `Settings`, `TrackedCount`

## `Assets/E_VFX/Final/Composition/Installers/Game/GrenadeMirrorModelInstaller.cs`

**Tipos:** `class GrenadeMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/GrenadeMirrorModelTests.cs`

**Tipos:** `class GrenadeMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 19 |
| `TearDown` |  | `void` | — | 26 |
| `HappyPath_ThrowBounceGone` |  | `void` | — | 34 |
| `DuplicateThrow_AndDuplicateBounce_ArePublishedOnce` |  | `void` | — | 54 |
| `InvertedOrder_BounceBeforeThrow_StartsTheFlightThere_AndTheLateThrowIsDropped` |  | `void` | — | 68 |
| `FlightSamples_InferABounce_WhenTheFallTurnsUp_OncePerBounce` |  | `void` | — | 78 |
| `SkipBounceInference_LeavesOnlyExplicitBounces` |  | `void` | — | 93 |
| `IgnoreUnseenBounces_DropsBouncesOfUnknownGrenades` |  | `void` | — | 114 |
| `AfterGone_LateMessagesOfThatGrenade_AreDropped` |  | `void` | — | 127 |
| `TwoGrenades_AreTrackedApart` |  | `void` | — | 140 |
| `MaxTracked_ForgetsTheOldest` |  | `void` | — | 153 |
| `InvalidInput_IsDropped_AndValuesSanitized` |  | `void` | — | 170 |
| `HardResync_ForgetsAll_SoTheSameIdCanBeThrownAgain` |  | `void` | — | 185 |
| `Dispose_Unsubscribes` |  | `void` | — | 196 |

## `Assets/E_VFX/Final/Model/Mirror/GrenadeMirrorSettings.cs`

**Tipos:** `struct GrenadeMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `GrenadeMirrorSettings` | — | 42 |
| `Resolved` |  | `GrenadeMirrorSettings` | — | 56 |

## `Assets/E_VFX/Final/Model/Shared/GrenadeModel.cs`

**Tipos:** `struct GrenadeSettings`, `class GrenadeModel`, `class Grenade`, `class FireAreaEnd`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `GrenadeSettings` | — | 59 |
| `WithDefaults` |  | `GrenadeSettings` | — | 80 |
| `PositionAt` |  | `Vector3` | `Vector3 origin, Vector3 velocity, float seconds` | 155 |
| `Tick` |  | `void` | `float deltaTime` | 160 |
| `Dispose` |  | `void` | — | 180 |

**Propiedades:** `Settings`, `FlyingCount`

## `Assets/E_VFX/Final/Composition/Installers/Models/GrenadeModelInstaller.cs`

**Tipos:** `class GrenadeModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/GrenadeModelTests.cs`

**Tipos:** `class GrenadeModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 27 |
| `TearDown` |  | `void` | — | 39 |
| `Thrown_PublishesFlightStarted` |  | `void` | — | 61 |
| `Parabola_ExplodesAtAnalyticGroundContact` |  | `void` | — | 77 |
| `Parabola_SameResultAtAnyFrameRate` |  | `void` | — | 96 |
| `Fuse_ExplodesMidAirAtFusePosition` |  | `void` | — | 115 |
| `Ground_HeightComesFromProbe` |  | `void` | — | 132 |
| `Ground_StepHeightIsHonored` |  | `void` | — | 147 |
| `Explosion_KindRadiusPowerAndSurface` |  | `void` | — | 160 |
| `Incendiary_FireAreaLastsFireSeconds` |  | `void` | — | 182 |
| `Incendiary_MidAirBurst_PutsFireOnTheGround` |  | `void` | — | 199 |
| `Fragmentation_HasNoFireArea` |  | `void` | — | 211 |
| `Bounce_OptionalBouncesBeforeBursting` |  | `void` | — | 224 |
| `Bounce_NoneByDefault` |  | `void` | — | 248 |
| `Ec02Timeline_BurstAt21_FireEndsAt91` |  | `void` | — | 260 |
| `MaxFlight_CapsEndlessFlights` |  | `void` | — | 275 |
| `ZeroFuse_UsesDefaultFuse` |  | `void` | — | 288 |
| `Grenades_HaveDistinctIds` |  | `void` | — | 300 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 314 |
| `Dispose_CancelsFlightsAndFireEnd` |  | `void` | — | 326 |

## `Assets/E_VFX/Final/View/Effects/Ec02_GranadaIncendiaria/GrenadeProjectileView.cs`

**Tipos:** `class GrenadeProjectileView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Transform bodyTransform, Renderer bodyMesh, TrailRenderer trailRendere` | 51 |
| `PositionAt` | static | `Vector3` | `Vector3 origin, Vector3 velocity, float gravity, float seconds` | 92 |
| `TrailFade` | static | `float` | `float sinceRetire, float fadeSeconds` | 98 |
| `OnRent` |  | `void` | — | 124 |
| `OnReturn` |  | `void` | — | 140 |
| `Launch` |  | `void` | `int grenadeId, Vector3 origin, Vector3 velocity, float gravity, Vector` | 150 |
| `Retire` |  | `void` | — | 193 |
| `Refresh` |  | `void` | — | 212 |

**Propiedades:** `Body`, `Trail`, `GrenadeId`, `IsFlying`, `TrailIntensity`, `FlightSeconds`, `IsFinished`

## `Assets/E_VFX/Final/View/Effects/Ec01_BombardeoAereo/GroundMarkerView.cs`

**Tipos:** `class GroundMarkerView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Renderer quadRenderer` | 46 |
| `Show` |  | `void` | `int markerId, float radius, float secondsToImpact, Color color, float ` | 52 |
| `Retire` |  | `void` | — | 70 |
| `Step` |  | `void` | — | 83 |
| `OnRent` |  | `void` | — | 107 |
| `OnReturn` |  | `void` | — | 117 |

**Propiedades:** `MarkerId`, `Progress`, `Opacity`, `IsActive`, `IsFinished`

## `Assets/E_VFX/Final/View/Effects/ShEl04_DistorsionCalor/HeatHazeQuadView.cs`

**Tipos:** `class HeatHazeQuadView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShEl04_DistorsionCalorViewConfig viewConfig, MeshRenderer renderer` | 41 |
| `OnRent` |  | `void` | — | 77 |
| `OnReturn` |  | `void` | — | 90 |
| `SetSource` |  | `void` | `Vector3 sourcePosition, float radius, float strength01` | 100 |
| `FadeOut` |  | `void` | — | 124 |
| `Advance` |  | `void` | `float deltaTime` | 144 |
| `ApplyFrame` |  | `void` | — | 162 |

**Propiedades:** `Generation`, `CurrentIntensity`, `IsActive`, `IsFinished`

## `Assets/E_VFX/Final/Composition/Installers/Game/HitAttributionInstaller.cs`

**Tipos:** `class HitAttributionInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 41 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Game/HitAttributionModel.cs`

**Tipos:** `class HitAttributionModel`, `struct PendingZone`, `struct Stamp`, `struct DeathInfo`, `struct LastHit`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 73 |

**Propiedades:** `Settings`, `Player`

## `Assets/E_VFX/Final/Composition/Installers/Game/HitAttributionModelInstaller.cs`

**Tipos:** `class HitAttributionModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/HitAttributionModelTests.cs`

**Tipos:** `class HitAttributionModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 28 |
| `TearDown` |  | `void` | — | 38 |
| `HeadshotBeforeDamage_ConfirmsAHeadHit_FromThePlayer` |  | `void` | — | 49 |
| `WithoutZone_ItIsABodyHit_AndTheDistanceComesFromTheLocator` |  | `void` | — | 64 |
| `AStaleZone_DoesNotApply_AndNonBulletDamageIsNeverAHeadshot` |  | `void` | — | 75 |
| `OthersHits_SelfDamage_AlliesAndProps_AreNotConfirmed` |  | `void` | — | 88 |
| `WithoutAKnownPlayer_NothingIsConfirmed` |  | `void` | — | 100 |
| `ChangingSoldier_CountsTheNewOneOnly` |  | `void` | — | 110 |
| `HappyPath_LethalHeadshot_ThenDeath_ConfirmsTheKillAsHead` |  | `void` | — | 123 |
| `DeathWithoutKiller_IsAttributedToTheLastHit_WithinTheWindow` |  | `void` | — | 141 |
| `DeathLongAfterTheLastHit_WithoutKiller_IsNotAttributed` |  | `void` | — | 151 |
| `SomeoneElsesKill_IsNotConfirmed_EvenIfIHitFirst` |  | `void` | — | 161 |
| `DuplicateDeath_ConfirmsOneKill` |  | `void` | — | 170 |
| `InvertedOrder_DeathBeforeItsDamage_StillOneKill_AndALethalHitMarker` |  | `void` | — | 181 |
| `ARevivedEnemy_CanBeKilledAgain` |  | `void` | — | 192 |
| `AwardPoints_UsesKindZoneAndDistance` |  | `void` | — | 203 |
| `ShowcasePath_DamageRequestedGivesTheAttacker` |  | `void` | — | 222 |
| `HardResync_ForgetsKillsAndPendingZones_ButKeepsThePlayer` |  | `void` | — | 235 |
| `Dispose_Unsubscribes` |  | `void` | — | 250 |

## `Assets/E_VFX/Final/Model/Game/HitAttributionSettings.cs`

**Tipos:** `struct HitAttributionSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `HitAttributionSettings` | — | 58 |
| `Resolved` |  | `HitAttributionSettings` | — | 75 |
| `PointsFor` |  | `int` | `bool headshot, float distance` | 89 |

## `Assets/E_VFX/Final/Game/UI/View/IControlDresser.cs`

**Tipos:** `class SliderParts`, `class ToggleParts`, `interface IControlDresser`, `class NullControlDresser`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DressSlider` |  | `void` | `SliderParts parts` | 44 |
| `DressToggle` |  | `bool` | `ToggleParts parts` | 48 |
| `DressButton` |  | `void` | `Button button, bool primary` | 53 |

## `Assets/E_VFX/Final/Game/UI/Controller/IEffectPreview.cs`

**Tipos:** `enum PreviewResult`, `interface IEffectPreview`, `class NullEffectPreview`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CanPreview` |  | `bool` | `string effectCode` | 29 |
| `Preview` |  | `PreviewResult` | `string effectCode` | 34 |

## `Assets/E_VFX/Final/Tests/PlayMode/Support/ImageProbe.cs`

**Tipos:** `class ImageProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, float threshold = 0.04f` | 25 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, RectInt region, float threshold = 0.04f` | 30 |
| `MeanLuminance` | static | `float` | `Texture2D t, RectInt region` | 46 |
| `FractionWhere` | static | `float` | `Texture2D t, RectInt region, Func<Color, bool> predicate` | 52 |
| `Centroid` | static | `Vector2` | `Texture2D t, Func<Color, bool> predicate` | 59 |
| `IsUniform` | static | `bool` | `Texture2D t, float stdDevThreshold = 0.01f` | 66 |
| `MagentaFraction` | static | `float` | `Texture2D t` | 73 |
| `Full` | static | `RectInt` | `Texture2D t` | 79 |
| `ChangedFraction` | static | `float` | `Color32[] a, Color32[] b, int width, int height, RectInt region, float` | 87 |
| `MeanLuminance` | static | `float` | `Color32[] pixels, int width, int height, RectInt region` | 128 |
| `FractionWhere` | static | `float` | `Color32[] pixels, int width, int height, RectInt region, Func<Color, b` | 149 |
| `Centroid` | static | `Vector2` | `Color32[] pixels, int width, int height, Func<Color, bool> predicate` | 178 |
| `IsUniform` | static | `bool` | `Color32[] pixels, float stdDevThreshold` | 206 |
| `MagentaFraction` | static | `float` | `Color32[] pixels` | 232 |

## `Assets/E_VFX/Final/Tests/PlayMode/Base/ImageProbeTests.cs`

**Tipos:** `class ImageProbeTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ChangedFraction_CountsPixelsAboveThreshold` |  | `void` | — | 32 |
| `ChangedFraction_RespectsAndClipsTheRegion` |  | `void` | — | 46 |
| `MeanLuminance_UsesRec709Weights` |  | `void` | — | 58 |
| `FractionWhere_AndCentroid` |  | `void` | — | 68 |
| `IsUniform_DetectsFlatImages` |  | `void` | — | 80 |
| `MagentaFraction_CountsBrokenShaderPixels` |  | `void` | — | 91 |
| `WrongSize_Throws` |  | `void` | — | 101 |
| `CueSpy_RecordsTypesInOrder_AndStopsAfterDispose` |  | `void` | — | 107 |

## `Assets/E_VFX/Final/Showcase/Director/InputSystemInputSource.cs`

**Tipos:** `class InputSystemInputSource`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `KeyDown` |  | `bool` | `ShowcaseKey key` | 27 |
| `KeyHeld` |  | `bool` | `ShowcaseKey key` | 34 |
| `MouseButtonDown` |  | `bool` | `int button` | 41 |
| `MouseButtonHeld` |  | `bool` | `int button` | 47 |
| `LookDelta` |  | `Vector2` | — | 53 |
| `HasMapping` | static | `bool` | `ShowcaseKey key` | 60 |
| `MappedName` | static | `string` | `ShowcaseKey key` | 66 |

**Propiedades:** `BackendName`

## `Assets/E_VFX/Final/Composition/InstallContext.cs`

**Tipos:** `class InstallContext`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Own` |  | `void` | `IDisposable disposable` | 37 |
| `AddTickable` |  | `void` | `ITickable tickable` | 42 |
| `TryMarkInstalled` |  | `bool` | `string key` | 47 |

**Propiedades:** `Domain`, `Cues`, `Clock`, `Scheduler`, `Random`, `Log`

## `Assets/E_VFX/Final/Composition/InstallerAsset.cs`

**Tipos:** `class InstallerAsset`, `class ModelInstallerAsset`, `class EffectInstallerAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `abstract void` | `IInstallContext context` | 19 |

## `Assets/E_VFX/Final/Showcase/Director/LegacyInputSource.cs`

**Tipos:** `class LegacyInputSource`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `KeyDown` |  | `bool` | `ShowcaseKey key` | 19 |
| `KeyHeld` |  | `bool` | `ShowcaseKey key` | 25 |
| `MouseButtonDown` |  | `bool` | `int button` | 31 |
| `MouseButtonHeld` |  | `bool` | `int button` | 36 |
| `LookDelta` |  | `Vector2` | — | 41 |
| `HasMapping` | static | `bool` | `ShowcaseKey key` | 47 |
| `MappedName` | static | `string` | `ShowcaseKey key` | 53 |

**Propiedades:** `BackendName`

## `Assets/E_VFX/Final/Bridge/Levels/LevelCheckCriteria.cs`

**Tipos:** `class LevelCheckCriteria`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Evaluate` | static | `void` | `in LevelCheckMeasures m, SegmentMask tramo, List<LevelCheckResult> int` | 24 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/LevelCheckCriteriaTests.cs`

**Tipos:** `class LevelCheckCriteriaTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NotBuilt_FailsWithN0Only` |  | `void` | — | 50 |
| `HealthyBosque_Ruta_Ciudad_HaveNoFailures` |  | `void` | — | 60 |
| `Ruta_WithRainOrFoliage_FailsN5` |  | `void` | — | 68 |
| `InsideTheGrace_N5IsOnlyInformative` |  | `void` | — | 76 |
| `WrongSegment_FailsN1_AndSkipsN5` |  | `void` | — | 84 |
| `NoOutline_FailsN2_AndPropsAreInformativeInRuta` |  | `void` | — | 92 |
| `Bosque_WithoutRegisteredProps_FailsN3` |  | `void` | — | 103 |

## `Assets/E_VFX/Final/Bridge/Levels/LevelCheckResult.cs`

**Tipos:** `struct LevelCheckResult`

**Propiedades:** `Fails`

## `Assets/E_VFX/Final/Integration/SP/Effects/Profiles/LevelEffectProfile.cs`

**Tipos:** `class LevelEffectProfile`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToProfile` |  | `TramoProfile` | — | 58 |
| `CopyFrom` |  | `void` | `in TramoProfile profile` | 66 |

## `Assets/E_VFX/Final/Bridge/Levels/LevelEffectRow.cs`

**Tipos:** `struct LevelEffectRow`

**Propiedades:** `IsLogro`, `IsFase1`, `IsRequired`

## `Assets/E_VFX/Final/Bridge/Levels/LevelEffectTable.cs`

**Tipos:** `class LevelEffectTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryFind` | static | `bool` | `string code, out LevelEffectRow row` | 141 |
| `TryFindByNumber` | static | `bool` | `int number, out LevelEffectRow row` | 154 |
| `Validate` | static | `List<string>` | — | 170 |

**Propiedades:** `All`, `Count`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/LevelEffectTableTests.cs`

**Tipos:** `class LevelEffectTableTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Validate_FindsNoProblems` |  | `void` | — | 17 |
| `Rows_MatchTheRoster_ByNumberAndCode` |  | `void` | — | 24 |
| `PriorityZero_AreTheTwentyOneOfAnexoB_WithDirectHook` |  | `void` | — | 39 |
| `Partials_AreTheEight_EachWithItsWrittenReason` |  | `void` | — | 59 |
| `EveryEffect_IsOn_AndRequiredInBothLevels` |  | `void` | — | 77 |
| `Vignette_ComplementsTheNativeRed_AtEightyPercent` |  | `void` | — | 89 |
| `BloodSplatter_ComplementsTheNativeBlood_AtFull` |  | `void` | — | 97 |
| `EnvironmentEffects_StayInTheirSegments` |  | `void` | `string code, SegmentMask expected` | 108 |
| `DepthAndSceneColorReaders_AreOffOnMobile` |  | `void` | — | 116 |

## `Assets/E_VFX/Final/Bridge/Levels/LevelGate.cs`

**Tipos:** `class LevelGate`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Factor` | static | `float` | `string code, SceneKind scene, SegmentMask segment, float secondsSinceS` | 23 |
| `Factor` | static | `float` | `in LevelEffectRow row, SceneKind scene, SegmentMask segment, float sec` | 31 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/LevelGateTests.cs`

**Tipos:** `class LevelGateTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FormerlyOff_IsOnInTheForest` |  | `void` | `string code` | 20 |
| `Complementa_UsesItsFactor` |  | `void` | — | 26 |
| `OutsideItsSegment_IsZero_AfterTheGrace_AndPassesInsideIt` |  | `void` | — | 34 |
| `UnknownSegment_DoesNotFilter_AndNaNCountsAsPastTheGrace` |  | `void` | — | 46 |
| `Mobile_TurnsOffDepthReaders_AndReducesParticles` |  | `void` | — | 53 |
| `Tutorial_HasNoObjectiveMissionOrVictoryBanners` |  | `void` | — | 64 |
| `Menus_GetNothing_AndForeignCodesPassThrough` |  | `void` | — | 75 |

## `Assets/E_VFX/Final/Composition/Installers/Game/LevelSegmentInstaller.cs`

**Tipos:** `class LevelSegmentInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 39 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/LevelSegmentModel.cs`

**Tipos:** `class LevelSegmentModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 52 |

**Propiedades:** `Settings`, `HasSegment`, `Segment`

## `Assets/E_VFX/Final/Composition/Installers/Game/LevelSegmentModelInstaller.cs`

**Tipos:** `class LevelSegmentModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/LevelSegmentModelTests.cs`

**Tipos:** `class LevelSegmentModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 18 |
| `TearDown` |  | `void` | — | 25 |
| `FirstPhase_PublishesTheSegmentWithItselfAsPrevious_AndTheForestWeather` |  | `void` | — | 33 |
| `HappyPath_ForestRoadCity_WithTheTableProfiles` |  | `void` | — | 51 |
| `RepeatedPhase_OrSameSegment_PublishesNothing` |  | `void` | — | 69 |
| `JumpBack_IsCarriedToTheFact` |  | `void` | — | 80 |
| `HardResync_ReassertsWeather_EvenWithoutAChange_AndMarksTheNextChangeAsJumpBack` |  | `void` | — | 90 |
| `SectorLoaded_ChangesNothing_AndTheAdoptWindowExpires` |  | `void` | — | 106 |
| `Settings_AreSanitized` |  | `void` | — | 121 |
| `Dispose_Unsubscribes` |  | `void` | — | 137 |

## `Assets/E_VFX/Final/Model/Mirror/LevelSegmentSettings.cs`

**Tipos:** `struct LevelSegmentSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `LevelSegmentSettings` | — | 37 |
| `Resolved` |  | `LevelSegmentSettings` | — | 50 |
| `ProfileOf` |  | `SegmentProfile` | `LevelTheme theme` | 62 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/LevelsTestFiles.cs`

**Tipos:** `class LevelsTestFiles`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Root` | static | `string` | — | 21 |
| `ReadObject` | static | `Dictionary<string, object>` | `string relative` | 48 |
| `Parse` | static | `Dictionary<string, object>` | `string path` | 60 |
| `Strings` | static | `List<string>` | `object value` | 68 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg0102_PlayKit.cs`

**Tipos:** `class Lg0102Scope`, `class Lg0102Capture`, `class Lg0102Image`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FlushPrewarm` |  | `void` | — | 56 |
| `Instantiate` |  | `GameObject` | `GameObject prefab` | 63 |
| `Bind` |  | `void` | — | 68 |
| `Unbind` |  | `void` | — | 74 |
| `Advance` |  | `void` | `float seconds, int steps = 10` | 85 |
| `Dispose` |  | `void` | — | 96 |
| `LookAt` |  | `void` | `Vector3 eye, Vector3 target, float fov` | 166 |
| `Tick` |  | `void` | — | 175 |
| `Capture` |  | `Texture2D` | — | 181 |
| `RegionAround` |  | `RectInt` | `Vector3 world, int side` | 197 |
| `Dispose` |  | `void` | — | 205 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, RectInt region, float threshold = 0.04f` | 227 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, float threshold = 0.04f` | 254 |
| `MeanChangedColor` | static | `Color` | `Texture2D before, Texture2D after, float threshold = 0.04f` | 260 |
| `MagentaFraction` | static | `float` | `Texture2D t` | 283 |

**Propiedades:** `Cues`, `Clock`, `Cameras`, `Log`, `Root`, `RentedCount`, `InstanceCount`, `LiveSubscriptions`, `Camera`, `Width`, `Height`, `UrpActive`

## `Assets/E_VFX/Final/Controller/Game/Lg01_MarcadorImpactoController.cs`

**Tipos:** `class Lg01_MarcadorImpactoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Strength01` | static | `float` | `float amount, in Lg01_MarcadorImpactoControllerSettings settings` | 51 |
| `IsMarkedTarget` | static | `bool` | `EntityKind kind` | 61 |

**Propiedades:** `Settings`, `PublishedCount`, `SoundCount`, `SkippedCount`

## `Assets/E_VFX/Final/Controller/Game/Lg01_MarcadorImpactoControllerSettings.cs`

**Tipos:** `struct Lg01_MarcadorImpactoControllerSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg01_MarcadorImpactoControllerSettings` | — | 40 |

**Propiedades:** `IsUnset`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg01_MarcadorImpactoEffectInstaller.cs`

**Tipos:** `class Lg01_MarcadorImpactoEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 37 |
| `InstallInto` | static | `void` | `IInstallContext context, Lg01_MarcadorImpactoControllerSettings settin` | 43 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg01_MarcadorImpactoInstaller.cs`

**Tipos:** `class Lg01_MarcadorImpactoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg01_MarcadorImpactoPlayTests.cs`

**Tipos:** `class Lg01_MarcadorImpactoPlayTests`, `class Lg01OffTuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 64 |
| `Bind_NoCue_RendersNeutral_AndTheQuadIsOff` |  | `IEnumerator` | — | 71 |
| `Cue_AppearsInTheSameFrame_AroundTheCrosshair_LeavingTheCenterFree` |  | `IEnumerator` | — | 85 |
| `Marker_IsGoneBeforeAQuarterSecond` |  | `IEnumerator` | — | 105 |
| `DisabledEffect_CaptureEqualsNeutral` |  | `IEnumerator` | — | 129 |
| `Color_FollowsTheZone_GoldForHead_RedForLethal` |  | `IEnumerator` | — | 145 |
| `Reset_HidesAndForgets_Unbind_ReleasesEverything` |  | `IEnumerator` | — | 167 |
| `IsEnabled` |  | `bool` | `string effectCode` | 191 |
| `Intensity` |  | `float` | `string effectCode` | 196 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg01_MarcadorImpactoScenarioAsset.cs`

**Tipos:** `class Lg01_MarcadorImpactoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg01_MarcadorImpactoTests.cs`

**Tipos:** `class Lg01_MarcadorImpactoTests`, `class Lg01Ports`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `BodyHit_PublishesOneMarker_AndTheHitSound` |  | `void` | — | 65 |
| `HeadHit_KeepsTheZone` |  | `void` | — | 81 |
| `LethalHit_UsesTheKillSound` |  | `void` | — | 91 |
| `Strength01_FromDamage` |  | `void` | `float amount, float expected` | 109 |
| `Burst_SoundHasCooldown_ButEveryHitShowsAMarker` |  | `void` | — | 116 |
| `HitWithoutShooter_OrOnANonSoldier_IsIgnored` |  | `void` | — | 135 |
| `ZeroVolume_PublishesMarkerWithoutSound` |  | `void` | — | 148 |
| `UnsetSettings_UseDefaults_AndWarn` |  | `void` | — | 160 |
| `Dispose_StopsListening` |  | `void` | — | 169 |
| `GameChain_DamageObservedFromThePlayer_ReachesTheMarker` |  | `void` | — | 182 |
| `GameChain_DamageFromAnotherSoldier_ShowsNothing` |  | `void` | — | 196 |
| `Gate_DisabledEffect_PublishesNoMarkerAndNoSound` |  | `void` | — | 208 |
| `Gate_Intensity_ScalesStrengthAndVolume` |  | `void` | — | 226 |
| `Installer_IsAnEffectInstaller_WithItsCode_AndInstallsOnce` |  | `void` | — | 240 |
| `Style_ColorByZoneAndLethal` |  | `void` | — | 260 |
| `Style_ScaleGrowsWithStrength_AndLethalIsBigger_ButFitsTheQuad` |  | `void` | — | 271 |
| `Style_NeverStaysMoreThanAQuarterSecond` |  | `void` | — | 288 |
| `Advance_StartsAtZero_EndsAtOne_AndNeverGoesBack` |  | `void` | — | 301 |
| `QuadSize_CoversTheScreenFraction` |  | `void` | — | 318 |
| `Graph_UsesTheSeedPath_AndTheViewPropertyNames` |  | `void` | — | 328 |
| `Register` |  | `void` | `IPortRegistry registry` | 379 |

## `Assets/E_VFX/Final/View/Game/Lg01_MarcadorImpacto/Lg01_MarcadorImpactoView.cs`

**Tipos:** `class Lg01_MarcadorImpactoView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg01_MarcadorImpactoViewConfig viewConfig, MeshRenderer markerRenderer` | 65 |
| `Tuning` | static | `Lg01_MarkerTuning` | `Lg01_MarcadorImpactoViewConfig source` | 72 |

**Propiedades:** `IsShowing`, `ShownCount`, `LastStyle`, `LastAdvance`, `Marker`, `Config`

## `Assets/E_VFX/Final/Config/View/Effects/Lg01_MarcadorImpactoViewConfig.cs`

**Tipos:** `class Lg01_MarcadorImpactoViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetToDefaults` |  | `void` | — | 57 |

## `Assets/E_VFX/Final/View/Game/Lg01_MarcadorImpacto/Lg01_MarkerStyle.cs`

**Tipos:** `struct Lg01_MarkerTuning`, `struct Lg01_MarkerStyle`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg01_MarkerTuning` | — | 25 |
| `Compute` | static | `Lg01_MarkerStyle` | `in HitMarkerCue cue, in Lg01_MarkerTuning tuning` | 82 |
| `Advance` | static | `float` | `float t` | 107 |
| `SpinAt` |  | `float` | `float advance` | 115 |
| `QuadSize` | static | `float` | `bool orthographic, float orthographicSize, float fieldOfViewDegrees, f` | 125 |
| `SafeDistance` | static | `float` | `float wanted, float nearClip` | 139 |

## `Assets/E_VFX/Final/View/Game/Lg02_DestelloCabeza/Lg02_BurstPlan.cs`

**Tipos:** `struct Lg02_BurstPlan`, `struct Lg02_BurstTuning`, `class Lg02_BurstMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg02_BurstTuning` | — | 67 |
| `Compute` | static | `Lg02_BurstPlan` | `Vector3 point, Vector3 shotDirection, in Lg02_BurstTuning tuning` | 104 |
| `Reflect` | static | `Vector3` | `Vector3 v, Vector3 n` | 131 |
| `SafeNormalize` | static | `Vector3` | `Vector3 v, Vector3 fallback` | 138 |

## `Assets/E_VFX/Final/Controller/Game/Lg02_DestelloCabezaController.cs`

**Tipos:** `class Lg02_DestelloCabezaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SafeDirection` | static | `Vector3` | `Vector3 direction` | 45 |

**Propiedades:** `Settings`, `PublishedCount`, `SkippedCount`

## `Assets/E_VFX/Final/Controller/Game/Lg02_DestelloCabezaControllerSettings.cs`

**Tipos:** `struct Lg02_DestelloCabezaControllerSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg02_DestelloCabezaControllerSettings` | — | 31 |

**Propiedades:** `IsUnset`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg02_DestelloCabezaEffectInstaller.cs`

**Tipos:** `class Lg02_DestelloCabezaEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 37 |
| `InstallInto` | static | `void` | `IInstallContext context, Lg02_DestelloCabezaControllerSettings setting` | 43 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg02_DestelloCabezaInstaller.cs`

**Tipos:** `class Lg02_DestelloCabezaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg02_DestelloCabezaPlayTests.cs`

**Tipos:** `class Lg02_DestelloCabezaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 65 |
| `Bind_PrewarmsEightEmitters_NoneRented` |  | `IEnumerator` | — | 72 |
| `Cue_RentsAnEmitterAtThePoint_AndDrivesTheExposedProperties` |  | `IEnumerator` | — | 81 |
| `Cue_ChangesPixelsNearTheImpact_WithoutBrokenShaders` |  | `IEnumerator` | — | 101 |
| `EightSimultaneousBursts_DoNotAllocate_AndAllReturnToThePool` |  | `IEnumerator` | — | 124 |
| `Reset_ReturnsEverything_Unbind_ReleasesSubscriptions` |  | `IEnumerator` | — | 162 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg02_DestelloCabezaScenarioAsset.cs`

**Tipos:** `class Lg02_DestelloCabezaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg02_DestelloCabezaTests.cs`

**Tipos:** `class Lg02_DestelloCabezaTests`, `class Lg02Ports`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 40 |
| `HeadHit_PublishesBurstAtTheExactPoint_WithNormalizedDirection_AndSound` |  | `void` | — | 66 |
| `BodyHit_DoesNotFlash` |  | `void` | — | 80 |
| `NonLethalHeadHit_CanBeExcluded` |  | `void` | — | 92 |
| `TwoHeadshotsInTheSameInstant_GiveOneBurst` |  | `void` | — | 104 |
| `ZeroDirection_FallsBackToForward` |  | `void` | — | 118 |
| `UnsetSettings_UseDefaults_AndWarn` |  | `void` | — | 125 |
| `GameChain_HeadshotEventThenDamage_ReachesTheBurst` |  | `void` | — | 136 |
| `GameChain_BodyShot_DoesNotFlash` |  | `void` | — | 147 |
| `Gate_DisabledEffect_PublishesNothing_EnabledComesBack` |  | `void` | — | 158 |
| `Gate_Intensity_ScalesTheSound_TheBurstHasNoMagnitude` |  | `void` | — | 176 |
| `Installer_IsAnEffectInstaller_WithItsCode` |  | `void` | — | 189 |
| `Plan_HorizontalShot_SparksGoBackAndUp` |  | `void` | — | 203 |
| `Plan_WithoutUpBias_IsThePureReflection` |  | `void` | — | 214 |
| `Reflect_MatchesTheFormula` |  | `void` | — | 226 |
| `Plan_FocusFromCone` |  | `void` | `float cone, float focus` | 236 |
| `Plan_CountsAndSpeedsAreSane` |  | `void` | — | 244 |
| `Plan_FinishesAfterTheLastParticle` |  | `void` | — | 261 |
| `Graphs_UseTheSeedPaths_AndTheViewNames` |  | `void` | — | 273 |
| `Register` |  | `void` | `IPortRegistry registry` | 318 |

## `Assets/E_VFX/Final/View/Game/Lg02_DestelloCabeza/Lg02_DestelloCabezaView.cs`

**Tipos:** `class Lg02_DestelloCabezaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg02_DestelloCabezaViewConfig viewConfig, Lg02_DestelloCabezaView emit` | 119 |
| `Tuning` | static | `Lg02_BurstTuning` | `Lg02_DestelloCabezaViewConfig source` | 127 |
| `Play` |  | `void` | `in Lg02_BurstPlan plan, Lg02_DestelloCabezaViewConfig viewConfig` | 251 |
| `OnRent` |  | `void` | — | 328 |
| `OnReturn` |  | `void` | — | 351 |

**Propiedades:** `IsDirector`, `IsEmitter`, `Effect`, `Config`, `IsPlaying`, `IsBurstPending`, `LastPlan`, `LastEmitter`, `BurstCount`, `ActiveEmitters`, `IsFinished`

## `Assets/E_VFX/Final/Config/View/Effects/Lg02_DestelloCabezaViewConfig.cs`

**Tipos:** `class Lg02_DestelloCabezaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetToDefaults` |  | `void` | — | 62 |

## `Assets/E_VFX/Final/Controller/Game/Lg03_BajaConfirmada/Lg03BajaController.cs`

**Tipos:** `class Lg03BajaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ValueFor` | static | `int` | `int points, float distance, in Lg03BajaSettings settings, out bool isM` | 40 |

**Propiedades:** `Settings`, `PublishedCount`

## `Assets/E_VFX/Final/View/Game/Lg03_BajaConfirmada/Lg03BajaPlan.cs`

**Tipos:** `struct Lg03BajaFrame`, `struct Lg03BajaTuning`, `class Lg03BajaPlan`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg03BajaTuning` | — | 41 |
| `Evaluate` | static | `Lg03BajaFrame` | `float seconds, in Lg03BajaTuning tuning` | 67 |
| `ClampValue` | static | `int` | `int value` | 89 |
| `DigitCount` | static | `int` | `int value` | 95 |
| `PickGround` | static | `bool` | `Vector3[] points, Vector3[] normals, float[] distances, int count, Vec` | 106 |
| `SafeNormal` | static | `Vector3` | `Vector3 value` | 149 |
| `CosDegrees` | static | `float` | `float degrees` | 162 |

## `Assets/E_VFX/Final/Controller/Game/Lg03_BajaConfirmada/Lg03BajaSettings.cs`

**Tipos:** `struct Lg03BajaSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg03BajaSettings` | — | 36 |
| `Resolved` |  | `Lg03BajaSettings` | — | 50 |

## `Assets/E_VFX/Final/View/Game/Lg03_BajaConfirmada/Lg03BajaView.cs`

**Tipos:** `class Lg03BajaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg03_BajaConfirmadaViewConfig viewConfig, Lg03BajaView instance, MeshR` | 113 |
| `TuningOf` | static | `Lg03BajaTuning` | `Lg03_BajaConfirmadaViewConfig source` | 122 |
| `Play` |  | `void` | `in KillConfirmCue cue, Lg03_BajaConfirmadaViewConfig viewConfig` | 253 |
| `OnRent` |  | `void` | — | 369 |
| `OnReturn` |  | `void` | — | 376 |

**Propiedades:** `IsDirector`, `ActiveInstances`, `LastInstance`, `IsPlaying`, `ShownValue`, `ShownMeters`, `LastFrame`, `RingRenderer`, `ScoreRenderer`, `Config`, `IsFinished`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg03_BajaConfirmadaInstaller.cs`

**Tipos:** `class Lg03_BajaConfirmadaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg03_BajaConfirmadaPlayTests.cs`

**Tipos:** `class Lg03_BajaConfirmadaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 32 |
| `TearDown` |  | `void` | — | 60 |
| `Cue_ChangesPixels_ThenReturnsToNeutral` |  | `IEnumerator` | — | 70 |
| `ShownNumber_IsTheCueValue` |  | `IEnumerator` | — | 97 |
| `Meters_HideTheSign` |  | `IEnumerator` | — | 115 |
| `Ring_FollowsASlope` |  | `IEnumerator` | — | 128 |
| `Reset_ReturnsEverything` |  | `IEnumerator` | — | 143 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg03_BajaConfirmadaScenarioAsset.cs`

**Tipos:** `class Lg03_BajaConfirmadaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg03_BajaConfirmadaTests.cs`

**Tipos:** `class Lg03_BajaConfirmadaTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 33 |
| `TearDown` |  | `void` | — | 43 |
| `KillConfirmed_PublishesOneCueAtTheVictim_WithPoints` |  | `void` | — | 61 |
| `WithoutPoints_ShowsTheShotDistanceInMeters` |  | `void` | — | 78 |
| `PreferPointsOff_AlwaysShowsMeters` |  | `void` | — | 90 |
| `ValueFor_StaysInsideTheThreeDigits` |  | `void` | `int points, float distance, int expected, bool meters` | 108 |
| `Headshot_FlagsTheCue_AndRaisesThePitch` |  | `void` | — | 117 |
| `EveryKill_SoundsOnce` |  | `void` | — | 131 |
| `PlaySoundOff_PublishesOnlyTheCue` |  | `void` | — | 145 |
| `OtherFacts_PublishNothing` |  | `void` | — | 159 |
| `Dispose_StopsListening` |  | `void` | — | 172 |
| `ZeroSettings_AreResolvedToDefaults` |  | `void` | — | 182 |
| `Gate_Disabled_NoCueAndNoSound_EnabledAgain_Passes` |  | `void` | — | 193 |
| `Gate_ZeroIntensity_IsOff` |  | `void` | — | 212 |
| `Installer_MatchesTheRoster` |  | `void` | — | 224 |
| `Plan_StartsHiddenAndGrows` |  | `void` | — | 236 |
| `Plan_ScoreRisesTheConfiguredMeters_AndEverythingEnds` |  | `void` | — | 253 |
| `Plan_HeightNeverDecreases` |  | `void` | — | 268 |
| `DigitCount_MatchesTheShaderLayout` |  | `void` | `int value, int digits` | 288 |
| `PickGround_TakesTheNearestWalkableHit_BelowTheCue` |  | `void` | — | 294 |
| `PickGround_WithoutValidHits_ReturnsTheCueAndUp` |  | `void` | — | 311 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg03_BajaConfirmadaViewConfig.cs`

**Tipos:** `class Lg03_BajaConfirmadaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetToDefaults` |  | `void` | — | 79 |

**Propiedades:** `TotalSeconds`

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg03_Lg05_PlayRig.cs`

**Tipos:** `class Lg0305PlayRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Instantiate` |  | `GameObject` | `GameObject prefab` | 88 |
| `Bind` |  | `void` | — | 93 |
| `LookAt` |  | `void` | `Vector3 eye, Vector3 target` | 99 |
| `Advance` |  | `void` | `float seconds, int steps = 10` | 113 |
| `Capture` |  | `Texture2D` | — | 124 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, float threshold = 0.04f` | 140 |
| `Dispose` |  | `void` | — | 158 |

**Propiedades:** `UrpActive`, `Log`, `Cues`, `Clock`, `Cameras`, `Root`, `Camera`, `Pools`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg03_Lg05_TestKit.cs`

**Tipos:** `class Lg0305Tuning`, `class Lg0305Ports`, `class Lg0305CodeInstaller`, `class Lg0305CueLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsEnabled` |  | `bool` | `string effectCode` | 19 |
| `Intensity` |  | `float` | `string effectCode` | 24 |
| `Register` |  | `void` | `IPortRegistry registry` | 40 |
| `Install` |  | `void` | `IInstallContext context` | 65 |
| `Dispose` |  | `void` | — | 100 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/View/Game/Lg04_RachaBajas/Lg04_AuraMath.cs`

**Tipos:** `class Lg04_AuraMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FollowFactor` | static | `float` | `float delta, float seconds` | 16 |
| `Pulse` | static | `float` | `float peak, float elapsed, float seconds, float exponent` | 27 |
| `Liveliness` | static | `float` | `float intensity` | 42 |
| `FuryBeatsPerSecond` | static | `float` | `float intensity, float normalHz, float calmHz` | 48 |
| `FuryDepth` | static | `float` | `float intensity, float calmDepth` | 55 |
| `FuryWave` | static | `float` | `float phaseRadians, float floor, float depth` | 64 |
| `Rebase` | static | `float` | `float value, float intensityAtCue, float intensityNow` | 76 |

## `Assets/E_VFX/Final/Controller/Game/Lg04_RachaBajas/Lg04_RachaBajasController.cs`

**Tipos:** `class Lg04_RachaBajasController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Level01Of` |  | `float` | `int level` | 57 |
| `PitchOf` |  | `float` | `int level` | 70 |

**Propiedades:** `Settings`, `IsAuraOn`, `Level`

## `Assets/E_VFX/Final/Controller/Game/Lg04_RachaBajas/Lg04_RachaBajasControllerSettings.cs`

**Tipos:** `struct Lg04_RachaBajasControllerSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg04_RachaBajasControllerSettings` | — | 84 |

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg04_RachaBajasEffectInstaller.cs`

**Tipos:** `class Lg04_RachaBajasEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 36 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg04_RachaBajasInstaller.cs`

**Tipos:** `class Lg04_RachaBajasInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg04_RachaBajasPlayTests.cs`

**Tipos:** `class Lg04_RachaBajasPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 49 |
| `Bind_NoCue_LoadsNothing` |  | `void` | — | 56 |
| `Cue_DrivesTheThreeGlobals` |  | `void` | — | 66 |
| `LevelZero_FadesOut_AndReleasesTheGlobals` |  | `void` | — | 86 |
| `Tuning_Disabled_ReleasesAtOnce_AndEnabled_BringsItBack` |  | `void` | — | 101 |
| `Tuning_OtherEffectNumber_IsIgnored` |  | `void` | — | 118 |
| `Tuning_Intensity_RebasesWhatIsAlreadyVisible` |  | `void` | — | 131 |
| `Fury_Wave_IsUnderThreeHz_AndCalmerWithReducedFlashes` |  | `void` | — | 145 |
| `Reset_RestoresInitialState` |  | `void` | — | 162 |
| `Unbind_ReleasesEverything` |  | `void` | — | 176 |
| `Capture_GrowsWithLevel_CenterStaysClean_AndOffIsNeutral` |  | `void` | — | 193 |
| `Prefab_HasConfiguredView` |  | `void` | — | 222 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg04_RachaBajasScenarioAsset.cs`

**Tipos:** `class Lg04_RachaBajasScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 8 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg04_RachaBajasTests.cs`

**Tipos:** `class Lg04_RachaBajasTests`, `class Spy`, `class Lg22Ports`, `class Lg22Anchors`, `class Lg22World`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 40 |
| `Controller_BelowMinLevel_PublishesNothing` |  | `void` | — | 51 |
| `Controller_MinLevel_TurnsAuraOnWithPulseAndStreakUp` |  | `void` | — | 64 |
| `Controller_Level01_GrowsWithLevel_2_5_10` |  | `void` | — | 83 |
| `Controller_StreakUpPitch_RisesPerLevel_AndIsCapped` |  | `void` | — | 100 |
| `Controller_PulsesAreAtLeastMinGapApart_UnderThreeFlashesPerSecond` |  | `void` | — | 122 |
| `Controller_Fury_KeepsAuraOnBelowMin_PulsesOnStart_NoSound` |  | `void` | — | 152 |
| `Controller_FuryToggleAtSameLevel_RepublishesWithoutPulse` |  | `void` | — | 171 |
| `Controller_StreakEnded_TurnsOffWithLevelZero_AndPlaysStreakLost` |  | `void` | — | 187 |
| `Controller_StreakEndedBelowMin_IsSilent` |  | `void` | — | 203 |
| `Controller_CutAndKillBetweenSamples_EndsThenStartsAgain` |  | `void` | — | 216 |
| `Controller_InvalidSettings_FallBackToDefaults` |  | `void` | — | 235 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 246 |
| `AuraMath_FuryFrequency_StaysUnderThreeHz_AndIsCalmWithReducedFlashes` |  | `void` | — | 260 |
| `AuraMath_FuryWave_StaysBetweenFloorAndOne` |  | `void` | — | 274 |
| `AuraMath_PulseDecaysToZero` |  | `void` | — | 285 |
| `AuraMath_Rebase_FollowsTheNewIntensity` |  | `void` | — | 294 |
| `Chain_StreakObserved_ThroughMirrorModel_ProducesTheAura` |  | `void` | — | 305 |
| `Scope_WithoutSettings_TheAuraPasses` |  | `void` | — | 330 |
| `Scope_EffectDisabled_ZeroCues_ButTheCloseStillPasses` |  | `void` | — | 342 |
| `Scope_Intensity_ScalesLevelAndPulse` |  | `void` | — | 361 |
| `Scope_ReduceFlashes_CapsBrightnessAtHalf_EvenAt150Percent` |  | `void` | — | 377 |
| `Scope_TuningChange_PublishesEffectTuningCueForTheScreenView` |  | `void` | — | 394 |
| `Installer_IsAnEffectInstallerWithItsCode_AndInstallsOnce` |  | `void` | — | 413 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 435 |
| `Scenario_EndToEnd_AuraGrows_FuryAtCapture_EndsBeforeLoop` |  | `void` | — | 446 |
| `Graph_HasTheDynamicGlobals_NoColorRead_AndThePolarSubgraph` |  | `void` | — | 485 |
| `Dispose` |  | `void` | — | 584 |
| `Register` |  | `void` | `IPortRegistry registry` | 610 |
| `Position` |  | `Vector3` | `string anchorName` | 623 |
| `Has` |  | `bool` | `string anchorName` | 625 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 632 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 634 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 638 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 642 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 644 |
| `Clear` |  | `void` | — | 648 |

**Propiedades:** `Auras`, `AuraTimes`, `Sounds`, `Clock`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Game/Lg04_RachaBajas/Lg04_RachaBajasView.cs`

**Tipos:** `class Lg04_RachaBajasView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg04_RachaBajasViewConfig viewConfig` | 84 |
| `ApplyNow` |  | `void` | — | 94 |

**Propiedades:** `Config`, `ShownIntensity`, `ShownPulse`, `ShownFury`, `TuningEnabled`, `TuningIntensity`, `HasContent`

## `Assets/E_VFX/Final/Controller/Game/Lg05_Multibaja/Lg05MultibajaController.cs`

**Tipos:** `class Lg05MultibajaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SoundFor` | static | `SoundId` | `int count` | 59 |

**Propiedades:** `Settings`, `TrailCount`, `MultiKillCount`, `RememberedKills`

## `Assets/E_VFX/Final/View/Game/Lg05_Multibaja/Lg05MultibajaPlan.cs`

**Tipos:** `struct Lg05TrailState`, `struct Lg05TrailTuning`, `class Lg05MultibajaPlan`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg05TrailTuning` | — | 25 |
| `Begin` | static | `Lg05TrailState` | `Vector3 from, Vector3 launchVelocity` | 61 |
| `LaunchVelocity` | static | `Vector3` | `float speed, float up01, Vector3 side, float side01` | 67 |
| `Step` | static | `bool` | `ref Lg05TrailState state, Vector3 target, float deltaTime, in Lg05Trai` | 87 |
| `CounterPoint` | static | `Vector3` | `Vector3 cameraPosition, Vector3 forward, Vector3 right, Vector3 up, fl` | 150 |
| `BannerText` | static | `string` | `int count, string doubleText, string tripleText, string manyText` | 161 |
| `PulseScale` | static | `float` | `float secondsSinceArrival, float pulse` | 178 |

## `Assets/E_VFX/Final/Controller/Game/Lg05_Multibaja/Lg05MultibajaSettings.cs`

**Tipos:** `struct Lg05MultibajaSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg05MultibajaSettings` | — | 30 |
| `Resolved` |  | `Lg05MultibajaSettings` | — | 42 |

## `Assets/E_VFX/Final/View/Game/Lg05_Multibaja/Lg05MultibajaView.cs`

**Tipos:** `class Lg05MultibajaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg05_MultibajaViewConfig viewConfig, Lg05MultibajaView emitter, TextMe` | 123 |
| `TuningOf` | static | `Lg05TrailTuning` | `Lg05_MultibajaViewConfig source` | 132 |
| `TryGetCounterPoint` |  | `bool` | `out Vector3 point` | 145 |
| `Launch` |  | `void` | `Lg05MultibajaView director, Vector3 from, Vector3 launchVelocity, Lg05` | 349 |
| `OnRent` |  | `void` | — | 463 |
| `OnReturn` |  | `void` | — | 475 |

**Propiedades:** `IsDirector`, `ActiveEmitters`, `Arrivals`, `LastCount`, `BannerVisible`, `LastEmitter`, `Trail`, `IsPlaying`, `Effect`, `Banner`, `Config`, `IsFinished`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg05_MultibajaInstaller.cs`

**Tipos:** `class Lg05_MultibajaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 30 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg05_MultibajaPlayTests.cs`

**Tipos:** `class Lg05_MultibajaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 31 |
| `TearDown` |  | `void` | — | 56 |
| `OneEmitterPerTrail_AllArriveInTime_WhileTheCameraTurns` |  | `IEnumerator` | — | 72 |
| `Trails_ChangePixels_ThenEverythingReturns` |  | `IEnumerator` | — | 97 |
| `Reset_ReturnsEmittersAndHidesTheBanner` |  | `IEnumerator` | — | 128 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg05_MultibajaScenarioAsset.cs`

**Tipos:** `class Lg05_MultibajaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg05_MultibajaTests.cs`

**Tipos:** `class Lg05_MultibajaTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 33 |
| `TearDown` |  | `void` | — | 43 |
| `DoubleKill_OneTrailPerVictim_FromWhereEachFell` |  | `void` | — | 66 |
| `Sound_DependsOnTheCount` |  | `void` | `int count, SoundId expected` | 89 |
| `TwoThenThree_AddsOnlyTheNewVictim` |  | `void` | — | 95 |
| `FewerRememberedKills_FillFromTheMultiKillPosition` |  | `void` | — | 115 |
| `OldKills_AreNotUsed` |  | `void` | — | 131 |
| `TrailsAreCapped` |  | `void` | — | 148 |
| `CountBelowTwo_IsIgnored` |  | `void` | — | 159 |
| `Resync_ForgetsTheKills` |  | `void` | — | 172 |
| `MemoryIsCircular_NoGrowth` |  | `void` | — | 187 |
| `Gate_Disabled_NothingPasses` |  | `void` | — | 203 |
| `Installer_MatchesTheRoster` |  | `void` | — | 224 |
| `Trail_ArrivesBeforeTheLimit_EvenWithTheCameraTurning` |  | `void` | `int fps` | 246 |
| `Trail_IsPulledTowardsTheTarget` |  | `void` | — | 270 |
| `Trail_ArrivesOnce_ThenStaysOnTarget` |  | `void` | — | 284 |
| `Trail_BadDeltas_DoNotBreakIt` |  | `void` | — | 295 |
| `CounterPoint_MatchesTheViewportMath` |  | `void` | — | 307 |
| `CounterIsAwayFromTheCenter_ByDefault` |  | `void` | — | 321 |
| `BannerText_ByCount` |  | `void` | `int count, string expected` | 331 |
| `PulseScale_FallsBackToOne` |  | `void` | — | 337 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg05_MultibajaViewConfig.cs`

**Tipos:** `class Lg05_MultibajaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetToDefaults` |  | `void` | — | 89 |

## `Assets/E_VFX/Final/View/Game/Lg06_ObjetivoCumplido/Lg06_BeaconMath.cs`

**Tipos:** `class Lg06_BeaconMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Appear` | static | `float` | `float elapsed, float seconds` | 13 |
| `Collapse` | static | `float` | `float elapsed, float seconds` | 20 |
| `CollapseVisibility` | static | `float` | `float collapse01, float fadePortion` | 28 |
| `Flash` | static | `float` | `float elapsed, float collapseSeconds, float flashSeconds` | 45 |
| `Fade` | static | `float` | `float elapsed, float seconds, float from` | 53 |
| `RingProgress` | static | `float` | `float elapsed, float seconds` | 59 |
| `RingRadius` | static | `float` | `float progress01, float startRadius, float endRadius` | 65 |

## `Assets/E_VFX/Final/Controller/Game/Lg06_ObjetivoCumplido/Lg06_ObjetivoCumplidoController.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `KindOf` | static | `ObjectiveKind` | `SubObjectiveKind kind` | 64 |
| `Tick` |  | `void` | `float deltaTime` | 76 |

**Propiedades:** `Settings`, `HasActiveBeacon`, `ActiveIndex`, `PendingReleases`

## `Assets/E_VFX/Final/Controller/Game/Lg06_ObjetivoCumplido/Lg06_ObjetivoCumplidoControllerSettings.cs`

**Tipos:** `struct Lg06_ObjetivoCumplidoControllerSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg06_ObjetivoCumplidoControllerSettings` | — | 71 |

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg06_ObjetivoCumplidoEffectInstaller.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 36 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg06_ObjetivoCumplidoInstaller.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg06_ObjetivoCumplidoPlayTests.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 45 |
| `TearDown` |  | `void` | — | 73 |
| `Bind_NothingVisible` |  | `void` | — | 84 |
| `Active_AppearsAtThePosition_AndReachesFullState` |  | `void` | — | 94 |
| `Completed_CollapsesInUnder08Seconds_WithFlashAndRing` |  | `void` | — | 109 |
| `SubObjectiveCompleted_WithoutPriorBeacon_StillCollapses` |  | `void` | — | 142 |
| `NeverTwoActive_ThePreviousFades` |  | `void` | — | 155 |
| `RefreshOfTheSameBeacon_DoesNotRestartIt` |  | `void` | — | 169 |
| `Hidden_FadesAnActiveBeacon` |  | `void` | — | 182 |
| `Tuning_Disabled_HidesAtOnce_KeepsState_AndIntensityScales` |  | `void` | — | 195 |
| `Reset_TurnsEverythingOff` |  | `void` | — | 214 |
| `Unbind_ReleasesEverything` |  | `void` | — | 228 |
| `Capture_ActiveBeaconChangesTheImage_AndIsVisibleFrom60m` |  | `void` | — | 244 |
| `Prefab_HasViewWithItsRenderers` |  | `void` | — | 268 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg06_ObjetivoCumplidoScenarioAsset.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 8 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg06_ObjetivoCumplidoTests.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoTests`, `class Spy`, `class Lg22Ports`, `class Lg22Anchors`, `class Lg22World`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 41 |
| `Controller_Activated_PublishesActiveBeaconAtThePosition` |  | `void` | — | 52 |
| `Controller_NeverTwoActive_ThePreviousIsHiddenFirst` |  | `void` | — | 68 |
| `Controller_RepeatedActivation_IsNotRepublished` |  | `void` | — | 85 |
| `Controller_ActivatedWithoutPosition_NoBeacon_AndHidesThePrevious` |  | `void` | — | 97 |
| `Controller_Completed_CollapsesWithSound_ThenHidesAfterTheHold` |  | `void` | — | 111 |
| `Controller_CompletedWithoutPosition_UsesTheActiveBeacon` |  | `void` | — | 135 |
| `Controller_CompletedWithNoPositionAtAll_OnlySounds` |  | `void` | — | 148 |
| `Controller_SubObjective_CollapsesInPlace_WithOwnIndexAndSofterSound` |  | `void` | — | 160 |
| `Controller_Revive_IsNotCelebratedByDefault` |  | `void` | — | 179 |
| `Controller_MissionFailed_ActiveBeaconFailsThenHides` |  | `void` | — | 191 |
| `Controller_RefreshesTheActiveBeacon_ForThePersistentClass` |  | `void` | — | 206 |
| `Controller_ReleaseDoesNotHideAReactivatedIndex` |  | `void` | — | 222 |
| `Controller_InvalidSettings_FallBackToDefaults` |  | `void` | — | 238 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 249 |
| `BeaconMath_CollapseEndsUnder08Seconds_WithFlashAtTheEnd` |  | `void` | — | 263 |
| `BeaconMath_AppearFadeAndRing_AreMonotonic` |  | `void` | — | 278 |
| `Chain_Phases_ThroughMirrorModel_ActivateCompleteAndActivate` |  | `void` | — | 298 |
| `Chain_TowerFalls_ThroughMirrorModel_CelebratesOnce` |  | `void` | — | 315 |
| `Scope_Disabled_NothingVisibleIsPublished_HiddenStillPasses` |  | `void` | — | 335 |
| `Scope_ReEnabled_TheActiveBeaconComesBackWithinTheRefresh` |  | `void` | — | 358 |
| `Scope_PersistentClass_PublishesEffectTuningCueOnChange` |  | `void` | — | 379 |
| `Installer_IsAnEffectInstaller_AddsTheControllerAsTickable` |  | `void` | — | 397 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 412 |
| `Scenario_EndToEnd_OneActiveAtATime_CollapsesAndTower` |  | `void` | — | 422 |
| `Scenario_Interaction_CompletesTheActiveObjective` |  | `void` | — | 469 |
| `Graph_DisplacesVerticesAndUsesTheScanLines` |  | `void` | — | 489 |
| `Dispose` |  | `void` | — | 602 |
| `Register` |  | `void` | `IPortRegistry registry` | 627 |
| `Position` |  | `Vector3` | `string anchorName` | 640 |
| `Has` |  | `bool` | `string anchorName` | 650 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 657 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 659 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 663 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 667 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 669 |
| `Clear` |  | `void` | — | 673 |

**Propiedades:** `Beacons`, `Sounds`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Game/Lg06_ObjetivoCumplido/Lg06_ObjetivoCumplidoView.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VisibilityOf` |  | `float` | `int objectiveIndex` | 124 |
| `CollapseOf` |  | `float` | `int objectiveIndex` | 131 |
| `Configure` |  | `void` | `Lg06_ObjetivoCumplidoViewConfig viewConfig, MeshRenderer[] beaconRende` | 138 |
| `ApplyNow` |  | `void` | — | 147 |

**Propiedades:** `Config`, `BeaconCount`, `RingCount`, `TuningEnabled`, `TuningIntensity`, `BusyBeacons`, `ActiveBeacons`, `BusyRings`

## `Assets/E_VFX/Final/Config/View/Effects/Lg06_ObjetivoCumplidoViewConfig.cs`

**Tipos:** `class Lg06_ObjetivoCumplidoViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ColorOf` |  | `Color` | `int kind` | 119 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg07Lg09_GraphTests.cs`

**Tipos:** `class Lg07Lg09_GraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Lg07_Graph_Generates_Imports_AndPassesTheValidator` |  | `void` | — | 24 |
| `Lg09_Graph_Generates_Imports_AndPassesTheValidator` |  | `void` | — | 30 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg07Lg09_PlaySupport.cs`

**Tipos:** `class Lg07Lg09_PlayScope`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | — | 73 |
| `Advance` |  | `void` | `float seconds, int steps = 10` | 85 |
| `Capture` |  | `Texture2D` | `int width = 480, int height = 270` | 96 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, float threshold = 0.04f` | 116 |
| `Dispose` |  | `void` | — | 133 |

**Propiedades:** `Cues`, `Clock`, `Cameras`, `Log`, `Root`, `Camera`, `Pools`, `UrpActive`, `Context`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg07Lg09_TestSupport.cs`

**Tipos:** `class Lg07Lg09_FakeTuning`, `class Lg07Lg09_Ports`, `class Lg07Lg09_CueLog`, `class Lg07Lg09_FactLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Set` |  | `Lg07Lg09_FakeTuning` | `string code, bool enabled, float intensity` | 15 |
| `IsEnabled` |  | `bool` | `string effectCode` | 22 |
| `Intensity` |  | `float` | `string effectCode` | 27 |
| `Register` |  | `void` | `IPortRegistry registry` | 43 |
| `Dispose` |  | `void` | — | 67 |
| `Dispose` |  | `void` | — | 93 |

**Propiedades:** `Items`, `Times`, `Count`, `Items`, `Count`

## `Assets/E_VFX/Final/View/Game/Lg07_RecogerItem/Lg07_HologramaView.cs`

**Tipos:** `class Lg07_HologramaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `MeshFilter filter, MeshRenderer renderer` | 68 |
| `Begin` |  | `void` | `PickupKind kind, Mesh mesh, float scale, Color color, Lg07_RecogerItem` | 75 |
| `Step` |  | `void` | `Vector3 destination` | 110 |
| `OnRent` |  | `void` | — | 143 |
| `OnReturn` |  | `void` | — | 151 |

**Propiedades:** `Kind`, `Absorption`, `Opacity`, `Destination`, `ReferenceRadius`, `Delay`, `IsRunning`, `CurrentMesh`, `IsFinished`

## `Assets/E_VFX/Final/Controller/Game/Lg07_RecogerItemController.cs`

**Tipos:** `struct Lg07_RecogerItemControllerSettings`, `class Lg07_RecogerItemController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg07_RecogerItemControllerSettings` | — | 39 |
| `Resolved` |  | `Lg07_RecogerItemControllerSettings` | — | 52 |
| `Accepts` |  | `bool` | `PickupKind kind` | 75 |
| `PitchFor` |  | `float` | `PickupKind kind` | 107 |

**Propiedades:** `Settings`, `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg07_RecogerItemEffectInstaller.cs`

**Tipos:** `class Lg07_RecogerItemEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 36 |
| `InstallInto` | static | `void` | `IInstallContext context, Lg07_RecogerItemControllerSettings settings` | 42 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg07_RecogerItemInstaller.cs`

**Tipos:** `class Lg07_RecogerItemInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg07_RecogerItemMath.cs`

**Tipos:** `class Lg07_RecogerItemMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TotalSeconds` | static | `float` | `float materializeSeconds, float absorbSeconds` | 39 |
| `Absorption01` | static | `float` | `float elapsed, float materializeSeconds, float absorbSeconds` | 45 |
| `Opacity01` | static | `float` | `float elapsed, float materializeSeconds, float absorbSeconds` | 60 |
| `Finished` | static | `bool` | `float elapsed, float materializeSeconds, float absorbSeconds` | 75 |
| `HandPoint` | static | `Vector3` | `Vector3 cameraPosition, Quaternion cameraRotation, Vector3 handOffset` | 81 |
| `ReferenceRadius` | static | `float` | `float distanceToTarget, float meshExtent` | 90 |
| `VertexProgress01` | static | `float` | `float distanceToTarget, float absorption01, float delay, float referen` | 100 |
| `AbsorbVertex` | static | `Vector3` | `Vector3 vertex, Vector3 target, float absorption01, float delay, float` | 111 |
| `Shake` | static | `float` | `float worldY, float time, float lineDensity, float amplitude, float ab` | 118 |
| `MaxDistanceToTarget` | static | `float` | `IReadOnlyList<Vector3> vertices, Vector3 target, float absorption01, f` | 127 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg07_RecogerItemPlayTests.cs`

**Tipos:** `class Lg07_RecogerItemPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 64 |
| `Cue_RentsACopy_AbsorbsTowardsTheHand_AndReturnsIt` |  | `IEnumerator` | — | 79 |
| `AtTheEnd_EveryVertexOfTheCopy_Within5cmOfTheHand` |  | `IEnumerator` | — | 104 |
| `Reset_ReturnsEveryCopy` |  | `IEnumerator` | — | 121 |
| `Capture_TheCopyChangesPixels_AndLeavesNoTrace` |  | `IEnumerator` | — | 137 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg07_RecogerItemScenario.cs`

**Tipos:** `class Lg07_RecogerItemScenario`

**Propiedades:** `Player`, `PickupsPublished`

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg07_RecogerItemScenarioAsset.cs`

**Tipos:** `class Lg07_RecogerItemScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg07_RecogerItemTests.cs`

**Tipos:** `class Lg07_RecogerItemTests`, `class FakeScenarioContext`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ItemPickedUp_PublishesAbsorbCueAndPickupSound` |  | `void` | — | 32 |
| `Weapon_SoundsLowerThanOtherItems` |  | `void` | — | 60 |
| `Invalid_Or_DisabledKind_PublishesNothing` |  | `void` | — | 71 |
| `SoundOff_PublishesOnlyTheEffect` |  | `void` | — | 93 |
| `Settings_Resolved_ReplacesInvalidValues` |  | `void` | — | 112 |
| `Dispose_StopsListening` |  | `void` | — | 124 |
| `Scope_WithRealPickupModel_OneEffectPerPickup_EvenIfReportedTwice` |  | `void` | — | 143 |
| `Gate_EffectOff_NoCueAndNoSound_On_TheyPass` |  | `void` | — | 169 |
| `Gate_IntensityZero_CountsAsOff` |  | `void` | — | 188 |
| `Installer_KeyOrderAndCode_MatchTheRoster` |  | `void` | — | 202 |
| `Absorption_AtTheEnd_EveryVertexWithin5cmOfTheHand` |  | `void` | — | 215 |
| `Absorption_NearVerticesLeaveFirst_AndNothingMovesAtZero` |  | `void` | — | 234 |
| `Timeline_AppearsHoldsAndFadesAtTheHand` |  | `void` | — | 249 |
| `Shake_IsZeroOnceAbsorbed_AndSmallBefore` |  | `void` | — | 263 |
| `HandPoint_FollowsTheCameraRotation` |  | `void` | — | 275 |
| `StationScenario_ThreePickupsPerLoop_ThroughTheRealModel` |  | `void` | — | 288 |
| `PositionOf` | static | `Vector3` | `string anchorName` | 371 |
| `Position` |  | `Vector3` | `string anchorName` | 376 |
| `Has` |  | `bool` | `string anchorName` | 381 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 391 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 396 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 400 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 404 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 409 |
| `Clear` |  | `void` | — | 413 |

**Propiedades:** `Domain`, `Clock`, `Scheduler`, `Random`, `Anchors`, `World`, `LoopSeconds`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Game/Lg07_RecogerItem/Lg07_RecogerItemView.cs`

**Tipos:** `class Lg07_RecogerItemView`, `struct Active`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg07_RecogerItemViewConfig viewConfig, Lg07_HologramaView prefab` | 36 |
| `ActiveAt` |  | `Lg07_HologramaView` | `int index` | 43 |
| `DestinationFor` |  | `Vector3` | `Vector3 itemPosition` | 49 |

**Propiedades:** `Config`, `ActiveCount`, `StartedCount`

## `Assets/E_VFX/Final/Config/View/Effects/Lg07_RecogerItemViewConfig.cs`

**Tipos:** `class Lg07_RecogerItemViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ColorFor` |  | `Color` | `PickupKind kind` | 93 |
| `MeshFor` |  | `Mesh` | `PickupKind kind` | 106 |
| `ScaleFor` |  | `float` | `PickupKind kind` | 119 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg08Lg10_ContractTests.cs`

**Tipos:** `class Lg08Lg10_ContractTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NobodyOfOurs_ReadsOrWritesTimeScale` |  | `void` | — | 43 |
| `Views_UseTheContextClock_NeverUnityTime` |  | `void` | — | 59 |
| `Views_DoNotInstantiateMaterials_NorSetGlobals` |  | `void` | — | 75 |
| `NoMutableStatics_NoSingletons` |  | `void` | — | 100 |
| `EveryFile_HasTheHeader_Utf8WithoutBom_AndLf` |  | `void` | — | 124 |
| `Views_AreCueViews_AndListenToTheCuesOfTheirSeed` |  | `void` | — | 153 |
| `Seeds_MatchTheRoster_AndListTheGraphsTheBuildersGenerate` |  | `void` | — | 162 |
| `Builders_HaveTheRightCodes_AndRunAfterEx01` |  | `void` | — | 181 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg08Lg10_GraphTests.cs`

**Tipos:** `class Lg08Lg10_GraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Lg08_Graphs_Generate_Import_AndPassTheValidator` |  | `void` | — | 28 |
| `Lg10_Graphs_Generate_Import_AndPassTheValidator` |  | `void` | — | 43 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg08Lg10_PlaySupport.cs`

**Tipos:** `class Lg08Lg10_PlayScope`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | — | 79 |
| `Advance` |  | `void` | `float seconds, int steps = 10` | 91 |
| `Capture` |  | `Texture2D` | `int width = 480, int height = 270` | 102 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, float threshold = 0.04f` | 122 |
| `MeshOr` | static | `Mesh` | `string forgeName, PrimitiveType fallback` | 150 |
| `MeshChild` | static | `MeshRenderer` | `Transform parent, string name, Mesh mesh, Material material` | 165 |
| `Text` | static | `TextMeshPro` | `Transform parent, string name` | 176 |
| `Child` | static | `Transform` | `Transform parent, string name` | 189 |
| `Dispose` |  | `void` | — | 196 |

**Propiedades:** `Cues`, `Clock`, `Cameras`, `Log`, `Root`, `Camera`, `UrpActive`, `Context`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg08Lg10_TestSupport.cs`

**Tipos:** `class Lg08Lg10_FakeTuning`, `class Lg08Lg10_Ports`, `class Lg08Lg10_CueLog`, `class Lg08Lg10_Script`, `class Lg08Lg10_Unity`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Set` |  | `Lg08Lg10_FakeTuning` | `string code, bool enabled, float intensity` | 20 |
| `IsEnabled` |  | `bool` | `string effectCode` | 27 |
| `Intensity` |  | `float` | `string effectCode` | 32 |
| `Register` |  | `void` | `IPortRegistry registry` | 48 |
| `Dispose` |  | `void` | — | 72 |
| `Phase` | static | `ObjectivePhaseObserved` | `int phase, int previous, int mission, int objective, PhaseOutcome outc` | 95 |
| `Root` | static | `string` | — | 105 |
| `Source` | static | `string` | `string relativePath` | 131 |
| `Destroy` | static | `void` | `UnityEngine.Object target` | 164 |

**Propiedades:** `Items`, `Times`, `Count`

## `Assets/E_VFX/Final/Config/View/Effects/Lg08_BannerPolicy.cs`

**Tipos:** `class Lg08_BannerPolicy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Interrupts` | static | `bool` | `BannerKind showing, BannerKind incoming` | 15 |
| `Queues` | static | `bool` | `BannerKind showing, BannerKind incoming` | 21 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg08_BannerStyle.cs`

**Tipos:** `struct Lg08_BannerStyle`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForStart` | static | `Lg08_BannerStyle` | — | 63 |
| `ForComplete` | static | `Lg08_BannerStyle` | — | 70 |
| `ForFailed` | static | `Lg08_BannerStyle` | — | 77 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg08_BannerText.cs`

**Tipos:** `class Lg08_BannerText`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MissionName` | static | `string` | `int missionId, int[] ids, string[] names, string fallbackFormat` | 19 |
| `Clock` | static | `string` | `float seconds` | 45 |
| `Summary` | static | `string` | `string missionName, float seconds, int kills, int headshots, int score` | 65 |

## `Assets/E_VFX/Final/Controller/Game/Lg08_MisionCumplidaController.cs`

**Tipos:** `class Lg08_MisionCumplidaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FlareIdFor` |  | `int` | `int missionId` | 70 |

**Propiedades:** `SoundsYielded`, `Settings`, `BannersPublished`, `FlareLit`, `FlareId`

## `Assets/E_VFX/Final/Controller/Game/Lg08_MisionCumplidaControllerSettings.cs`

**Tipos:** `struct Lg08_MisionCumplidaControllerSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg08_MisionCumplidaControllerSettings` | — | 64 |
| `Sanitized` |  | `Lg08_MisionCumplidaControllerSettings` | — | 71 |

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg08_MisionCumplidaEffectInstaller.cs`

**Tipos:** `class Lg08_MisionCumplidaEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 37 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg08_MisionCumplidaInstaller.cs`

**Tipos:** `class Lg08_MisionCumplidaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg08_MisionCumplidaMath.cs`

**Tipos:** `class Lg08_MisionCumplidaMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FrustumHeight` | static | `float` | `float distance, float verticalFovDegrees, bool orthographic, float ort` | 19 |
| `SafeDistance` | static | `float` | `float wanted, float nearClip, float farClip` | 31 |
| `RibbonScale` | static | `float` | `float frustumWidth, float widthFraction` | 38 |
| `RibbonHeight` | static | `float` | `float frustumHeight, float restFraction, float ribbonWorldHeight, floa` | 47 |
| `WaveAmplitude` | static | `float` | `float dropAmplitude, float restAmplitude, float drop01` | 57 |
| `Bars` | static | `float` | `float slowness01` | 63 |
| `SlowScaleFor` | static | `float` | `float slowScale, float intensity` | 69 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg08_MisionCumplidaPlayTests.cs`

**Tipos:** `class Lg08_MisionCumplidaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 60 |
| `Complete_SweepCrossesIn06s_SlowMotionIsLocal_TimeScaleNeverChanges_AndItEnds` |  | `IEnumerator` | — | 70 |
| `Pause_TheScopeClockStops_TheEffectWaitsFrozen` |  | `IEnumerator` | — | 102 |
| `Ribbon_RestsInTheUpperPart_InFrontOfTheCamera_TextReadable` |  | `IEnumerator` | — | 121 |
| `StartWaitsBehindTheComplete_FailedInterrupts` |  | `IEnumerator` | — | 140 |
| `Reset_AndTuningOff_StopAtOnce_TuningOn_PlaysAgain` |  | `IEnumerator` | — | 160 |
| `Capture_TheBannerChangesTheFrame` |  | `IEnumerator` | — | 187 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg08_MisionCumplidaTests.cs`

**Tipos:** `class Lg08_MisionCumplidaTests`, `class Rig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MissionCompleted_PublishesTheBanner_WithTheFactNumbers_AndTheSoundOnTheNextTick` |  | `void` | — | 31 |
| `VictoryInTheSameFrame_TheCompleteSoundYieldsToLg10` |  | `void` | — | 55 |
| `YieldOff_TheSoundGoesOutAtOnce` |  | `void` | — | 71 |
| `GreenFlare_AtTheLastObjectiveOfThatMission_LitWithHiss_ThenOffAfterFlareSeconds` |  | `void` | — | 85 |
| `NoFlare_WithoutObjectivePosition_OrForAnotherMission` |  | `void` | — | 118 |
| `FlareOff_InTheSettings_NoSignalSmoke` |  | `void` | — | 134 |
| `SecondFlare_PutsOutTheFirstBeforeLighting` |  | `void` | — | 148 |
| `MissionFailed_RedBanner_FailSound_NoFlare` |  | `void` | — | 167 |
| `MissionStarted_StartBanner_UnlessTurnedOff` |  | `void` | — | 182 |
| `Dispose_CancelsTheFlareAndTheSound_WithoutPublishing` |  | `void` | — | 203 |
| `Settings_ZeroStruct_IsSanitized_DefaultsAreTheFicha` |  | `void` | — | 218 |
| `Scope_RealMirror_MissionChange_StartCompleteFlareAndNextStart` |  | `void` | — | 240 |
| `Scope_RealMirror_Victory_BannerWithoutTheCompleteSound_Defeat_RedBanner` |  | `void` | — | 274 |
| `Gate_EffectOff_NoBannerNoSoundNoFlare_On_TheyPass` |  | `void` | — | 305 |
| `Gate_TurnedOffWhileTheFlareBurns_TheFlareAndItsHissStillGoOut` |  | `void` | — | 328 |
| `Installer_KeyOrderAndCode_MatchTheRoster` |  | `void` | — | 357 |
| `Timeline_Complete_SlowsTo035_For12s_AndAlwaysComesBackToOne` |  | `void` | — | 371 |
| `Timeline_BandCrossesTheWholeScreenIn06s_OfTheScopeClock` |  | `void` | — | 394 |
| `Timeline_LocalTime_IsTheExactIntegralOfTheDilation` |  | `void` | — | 407 |
| `Timeline_FailedAndStart_HaveNoSlowMotion` |  | `void` | — | 424 |
| `Timeline_Pause_TheSlowSegmentWaitsFrozen_AndStillEndsAtOne` |  | `void` | — | 434 |
| `Timeline_Ribbon_DropsUnrollsHoldsAndRises_TextOnlyWhileReadable` |  | `void` | — | 448 |
| `SlowScaleFor_IntensityMakesTheSlowMotionShallower` |  | `void` | — | 463 |
| `Math_RibbonComesFromAboveTheScreen_AndRestsInTheUpperThird` |  | `void` | — | 473 |
| `Policy_StartWaits_CompleteAndFailedInterrupt` |  | `void` | — | 489 |
| `Text_SummaryUsesTheCueNumbers_ClockAndNames` |  | `void` | — | 498 |
| `Config_TimelineFor_MatchesTheFicha_OnlyCompleteSlows_NeedsUnity` |  | `void` | — | 515 |
| `SoundsOf` |  | `int` | `SoundId id` | 583 |
| `Tick` |  | `void` | `float dt` | 588 |
| `Advance` |  | `void` | `float seconds, float step` | 594 |
| `Dispose` |  | `void` | — | 602 |

**Propiedades:** `Log`, `Domain`, `Cues`, `Clock`, `Scheduler`, `Banners`, `Smokes`, `Sounds`, `Loops`, `Controller`

## `Assets/E_VFX/Final/Config/View/Effects/Lg08_MisionCumplidaTimeline.cs`

**Tipos:** `struct Lg08_MisionCumplidaTimeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dilation` |  | `float` | `float t` | 95 |
| `LocalTime` |  | `float` | `float t` | 119 |
| `ScopeTimeFor` |  | `float` | `float local` | 156 |
| `Slowness` |  | `float` | `float t` | 188 |
| `SweepProgress` |  | `float` | `float t` | 194 |
| `RibbonDropProgress` |  | `float` | `float local` | 200 |
| `RibbonUnrollProgress` |  | `float` | `float local` | 206 |
| `RibbonRiseProgress` |  | `float` | `float local` | 212 |
| `GlintProgress` |  | `float` | `float local` | 218 |
| `RibbonVisible` |  | `bool` | `float local` | 224 |
| `TextAlpha` |  | `float` | `float local` | 230 |
| `IsFinished` |  | `bool` | `float t` | 238 |
| `WithSlowScale` |  | `Lg08_MisionCumplidaTimeline` | `float slowScale` | 244 |
| `WithRibbonHold` |  | `Lg08_MisionCumplidaTimeline` | `float ribbonHold` | 251 |
| `EaseOutBack` | static | `float` | `float x, float overshoot` | 258 |
| `EaseIn` | static | `float` | `float x` | 266 |
| `SmoothStep01` | static | `float` | `float x` | 273 |

**Propiedades:** `HasSlowMotion`, `SlowEnd`, `RibbonEnd`, `ScopeDuration`

## `Assets/E_VFX/Final/View/Game/Lg08_MisionCumplida/Lg08_MisionCumplidaView.cs`

**Tipos:** `class Lg08_MisionCumplidaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg08_MisionCumplidaViewConfig viewConfig, Transform overlay, Renderer ` | 168 |

**Propiedades:** `IsPlaying`, `HasPending`, `CurrentKind`, `CurrentMission`, `Elapsed`, `LocalElapsed`, `Dilation`, `Slowness`, `SweepProgress`, `Bars`, `RibbonDrop`, `RibbonUnroll`, `RibbonRise`, `Glint`, `TextAlpha`, `Intensity`, `TuningEnabled`, `Timeline`, `Config`, `OverlayRoot`, `BannerRoot`, `ScreenRenderer`, `RibbonRenderer`, `TitleText`, `SummaryText`, `MaxCameraDistance`

## `Assets/E_VFX/Final/Config/View/Effects/Lg08_MisionCumplidaViewConfig.cs`

**Tipos:** `class Lg08_MisionCumplidaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetToDefaults` |  | `void` | — | 152 |
| `StyleFor` |  | `Lg08_BannerStyle` | `BannerKind kind` | 196 |
| `TimelineFor` |  | `Lg08_MisionCumplidaTimeline` | `BannerKind kind, float intensity` | 210 |
| `MissionName` |  | `string` | `int missionId` | 220 |
| `SecondLine` |  | `string` | `BannerKind kind, int missionId, float seconds, int kills, int headshot` | 226 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg09_AchievementRecipes.cs`

**Tipos:** `class Lg09_AchievementRecipes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AnnouncePlayer` | static | `void` | `IDomainBus bus` | 29 |
| `ResetUnlocked` | static | `void` | `IDomainBus bus` | 35 |
| `Publish` | static | `void` | `IDomainBus bus, AchievementId id, int serial, Vector3 origin` | 41 |

## `Assets/E_VFX/Final/Controller/Game/Lg09_MedalQueue.cs`

**Tipos:** `class Lg09_MedalQueue`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Contains` |  | `bool` | `AchievementId id` | 32 |
| `TryEnqueue` |  | `bool` | `AchievementId id, MedalTier tier` | 46 |
| `TryDequeue` |  | `bool` | `out AchievementId id, out MedalTier tier` | 61 |
| `Clear` |  | `void` | — | 78 |

**Propiedades:** `Capacity`, `Count`

## `Assets/E_VFX/Final/Config/View/Effects/Lg09_MedallaLogroCatalog.cs`

**Tipos:** `enum Lg09_Emblem`, `class Lg09_MedallaLogroCatalog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsKnown` | static | `bool` | `AchievementId id` | 52 |
| `SpanishName` | static | `string` | `AchievementId id` | 59 |
| `DisplayName` | static | `string` | `AchievementId id, ITextProvider text` | 65 |
| `EmblemOf` | static | `Lg09_Emblem` | `AchievementId id` | 78 |
| `LevelValue` | static | `float` | `MedalTier tier` | 84 |

## `Assets/E_VFX/Final/Controller/Game/Lg09_MedallaLogroController.cs`

**Tipos:** `struct Lg09_MedallaLogroControllerSettings`, `class Lg09_MedallaLogroController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg09_MedallaLogroControllerSettings` | — | 43 |
| `Resolved` |  | `Lg09_MedallaLogroControllerSettings` | — | 58 |
| `PitchFor` |  | `float` | `MedalTier tier` | 83 |
| `Tick` |  | `void` | `float deltaTime` | 137 |

**Propiedades:** `Settings`, `Pending`, `ShownCount`, `DroppedCount`, `FreeAt`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg09_MedallaLogroEffectInstaller.cs`

**Tipos:** `class Lg09_MedallaLogroEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 37 |
| `InstallInto` | static | `void` | `IInstallContext context, Lg09_MedallaLogroControllerSettings settings` | 43 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg09_MedallaLogroInstaller.cs`

**Tipos:** `class Lg09_MedallaLogroInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg09_MedallaLogroMath.cs`

**Tipos:** `class Lg09_MedallaLogroMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Visible` | static | `bool` | `float t, float onScreenSeconds` | 38 |
| `Appear01` | static | `float` | `float t, float onScreenSeconds, float appearSeconds, float disappearSe` | 44 |
| `Spin` | static | `float` | `float t, float spinSeconds, float turns` | 58 |
| `Sweep01` | static | `float` | `float t, float sweepStartSeconds, float sweepSeconds` | 67 |
| `TurnsOf` | static | `float` | `float spinRadians` | 73 |
| `Viewport` | static | `Vector2` | `Vector3 cameraLocal, float verticalFovDegrees, float aspect` | 82 |
| `InCentralArea` | static | `bool` | `Vector2 viewport, float fraction` | 91 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg09_MedallaLogroPlayTests.cs`

**Tipos:** `class Lg09_MedallaLogroPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 80 |
| `Cue_ShowsMedalTopRight_WithEmblemTierAndName_ThenLeaves` |  | `IEnumerator` | — | 95 |
| `StageMode_StaysWhereItIs` |  | `IEnumerator` | — | 122 |
| `Reset_HidesTheMedal` |  | `IEnumerator` | — | 134 |
| `Capture_TheMedalChangesTheTopRightCorner_AndNotTheCenter` |  | `IEnumerator` | — | 145 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg09_MedallaLogroScenario.cs`

**Tipos:** `class Lg09_MedallaLogroScenario`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AchievementFor` | static | `AchievementId` | `int loop, int step` | 36 |

**Propiedades:** `Loop`

## `Assets/E_VFX/Final/Showcase/Scenarios/Lg09_MedallaLogroScenarioAsset.cs`

**Tipos:** `class Lg09_MedallaLogroScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg09_MedallaLogroTests.cs`

**Tipos:** `class Lg09_MedallaLogroTests`, `class UpperText`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FirstMedal_ShowsAtOnce_WithSoundPitchedByTier` |  | `void` | — | 31 |
| `TwoInARow_DoNotOverlap_SecondWaitsItsTurn` |  | `void` | — | 53 |
| `SamePending_NotQueuedTwice_FullQueue_DropsAndWarns` |  | `void` | — | 79 |
| `UnknownAchievement_IsIgnored` |  | `void` | — | 109 |
| `Queue_IsAFixedRing_InOrder` |  | `void` | — | 124 |
| `Settings_Resolved_ReplacesInvalidValues` |  | `void` | — | 146 |
| `Slot_CoversTheViewTimeOnScreen` |  | `void` | — | 157 |
| `EveryRecipe_UnlocksItsAchievement_ThroughTheRealModels` |  | `void` | — | 165 |
| `StationInstallers_AreEnoughForTheTwelveRecipes` |  | `void` | — | 203 |
| `AllTwelveAtOnce_TwelveMedals_EachOnce_NeverOverlapping` |  | `void` | — | 225 |
| `Gate_EffectOff_NoMedalAndNoSound` |  | `void` | — | 259 |
| `Scenario_ThreeLoops_ShowTheTwelve_AndEachLoopHasTheThreeTiers` |  | `void` | — | 282 |
| `Timeline_AppearsSpinsOneAndAHalfSweepsAndLeaves` |  | `void` | — | 307 |
| `Medal_SitsTopRight_OutsideTheCentralArea` |  | `void` | — | 330 |
| `Catalog_TwelveNamesEmblemsAndLevels` |  | `void` | — | 342 |
| `Catalog_UsesTheTextProvider_WhenThereIsOne` |  | `void` | — | 364 |
| `Installer_KeyOrderAndCode_MatchTheRoster` |  | `void` | — | 372 |
| `Text` |  | `string` | `string spanish` | 405 |

## `Assets/E_VFX/Final/View/Game/Lg09_MedallaLogro/Lg09_MedallaLogroView.cs`

**Tipos:** `class Lg09_MedallaLogroView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Lg09_MedallaLogroViewConfig viewConfig, Transform root, Renderer rende` | 80 |
| `SetTextProvider` |  | `void` | `ITextProvider provider` | 89 |

**Propiedades:** `Config`, `IsShowing`, `CurrentId`, `CurrentTier`, `CurrentLabel`, `Appear`, `Spin`, `Sweep`, `Emblem`, `Level`, `ShownCount`

## `Assets/E_VFX/Final/Config/View/Effects/Lg10_FlarePlan.cs`

**Tipos:** `struct Lg10_FlarePlan`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsFlying` |  | `bool` | `float t` | 43 |
| `HeadAt` |  | `Vector3` | `float t` | 49 |

**Propiedades:** `BurstTime`, `Rise`, `Gravity`, `LaunchSpeed`

## `Assets/E_VFX/Final/Controller/Game/Lg10_VictoriaController.cs`

**Tipos:** `class Lg10_VictoriaController`

**Propiedades:** `Settings`, `FinaleCount`, `LastPosition`, `PendingSounds`

## `Assets/E_VFX/Final/Controller/Game/Lg10_VictoriaControllerSettings.cs`

**Tipos:** `struct Lg10_VictoriaControllerSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Lg10_VictoriaControllerSettings` | — | 71 |
| `Sanitized` |  | `Lg10_VictoriaControllerSettings` | — | 78 |
| `LaunchTime` |  | `float` | `int index` | 93 |
| `BurstTime` |  | `float` | `int index` | 99 |
| `PitchFor` |  | `float` | `int index` | 105 |

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg10_VictoriaEffectInstaller.cs`

**Tipos:** `class Lg10_VictoriaEffectInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 36 |

**Propiedades:** `Key`, `Order`, `EffectCode`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Lg10_VictoriaInstaller.cs`

**Tipos:** `class Lg10_VictoriaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Config/View/Effects/Lg10_VictoriaMath.cs`

**Tipos:** `class Lg10_VictoriaMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LaunchTime` | static | `float` | `int index, float firstLaunchSeconds, float launchIntervalSeconds` | 28 |
| `BuildPlans` | static | `Lg10_FlarePlan[]` | `int count, float firstLaunchSeconds, float launchIntervalSeconds, floa` | 38 |
| `LastBurst` | static | `float` | `Lg10_FlarePlan[] plans` | 62 |
| `FacingCamera` | static | `Quaternion` | `Vector3 monumentPosition, Vector3 cameraPosition` | 83 |
| `StandardHeightAt` | static | `float` | `float hoist01, float bottom, float top` | 97 |
| `ScaledCount` | static | `float` | `float count, float intensity` | 103 |
| `ScoreText` | static | `string` | `int score, string format` | 110 |
| `SafeDistance` | static | `float` | `float wanted, float nearClip, float farClip` | 129 |
| `FrustumHeight` | static | `float` | `float distance, float verticalFovDegrees, bool orthographic, float ort` | 137 |
| `Hash` | static | `float` | `int index, int seed, int channel` | 149 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Lg10_VictoriaPlayTests.cs`

**Tipos:** `class Lg10_VictoriaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 42 |
| `TearDown` |  | `void` | — | 77 |
| `Cue_MonumentAtThePoint_FacingTheCamera_MastGrows_ThenTheStandardHoists` |  | `IEnumerator` | — | 87 |
| `Flares_RiseFromTheRing_AndBurstAtThePlannedTimes` |  | `IEnumerator` | — | 116 |
| `Color_WaitsForTheShot_ThenWarmWithTheTitleAndTheScore` |  | `IEnumerator` | — | 142 |
| `Finale_EndsAndHidesEverything_TimeScaleNeverChanges` |  | `IEnumerator` | — | 171 |
| `Pause_TheScopeClockStops_TheFinaleWaitsFrozen` |  | `IEnumerator` | — | 185 |
| `Reset_TuningOff_AndASecondCue` |  | `IEnumerator` | — | 203 |
| `Capture_TheFinaleChangesTheFrame` |  | `IEnumerator` | — | 229 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Effects/Lg10_VictoriaTests.cs`

**Tipos:** `class Lg10_VictoriaTests`, `class Rig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GameWon_WithPoint_FinaleThere_WithTheScore_VictorySound_AndTheFlareSoundsScheduled` |  | `void` | — | 34 |
| `GameWon_WithoutPoint_UsesTheLastObjectiveWithPoint_ElseTheOriginWithAWarning` |  | `void` | — | 57 |
| `NegativeScore_IsClampedToZero` |  | `void` | — | 80 |
| `FlareSounds_LaunchAndBurst_AtThePlannedTimes_BurstUpHigh_WithMirroredPitch` |  | `void` | — | 90 |
| `SecondGameWon_RestartsTheSchedule_TheOldPendingSoundsNeverGoOut` |  | `void` | — | 121 |
| `Dispose_CancelsTheScheduledSounds_WithoutPublishing` |  | `void` | — | 144 |
| `Settings_ZeroStruct_IsSanitized_DefaultsAreTheFicha` |  | `void` | — | 159 |
| `ControllerTimes_AreTheViewConfigTimes_SourceOfBoth` |  | `void` | — | 192 |
| `Config_MatchesTheController_AndBuildsThePlan_NeedsUnity` |  | `void` | — | 204 |
| `Scope_RealMirror_Victory_OneFinaleAtTheExtraction_WithTheRunScore` |  | `void` | — | 238 |
| `Scope_RealMirror_VictoryWithoutPoint_FinaleAtTheLastObjective` |  | `void` | — | 274 |
| `Gate_EffectOff_NoFinaleNoSound_On_TheyPass` |  | `void` | — | 294 |
| `Gate_TurnedOffDuringTheFinale_TheScheduledFlareSoundsAreCut` |  | `void` | — | 321 |
| `Installer_KeyOrderAndCode_MatchTheRoster` |  | `void` | — | 347 |
| `Timeline_MastGrowsFirst_StandardHoistsAfter_BothRetreatAtTheEnd` |  | `void` | — | 362 |
| `Timeline_ColorWaitsForTheShot_EntersWithTheSweep_TextAfter_BothLeaveBeforeTheEnd` |  | `void` | — | 390 |
| `Timeline_SanitizesNegativeNaNAndOutOfOrderValues` |  | `void` | — | 408 |
| `Seed_CaptureShowsTheWholeFinale_AndItEndsInsideTheStationLoop` |  | `void` | — | 422 |
| `FlarePlan_ReachesTheApexExactlyAtTheBurst_WithZeroVerticalSpeed` |  | `void` | — | 444 |
| `BuildPlans_SameSeedSamePlan_TheTimesNeverDependOnTheSeed` |  | `void` | — | 481 |
| `BuildPlans_OnTheRing_EachInItsOwnSector_ApexAndDriftInRange` |  | `void` | — | 503 |
| `BuildPlans_CountIsClampedTo1And8_SwappedRangesStillWork` |  | `void` | — | 527 |
| `FacingCamera_TheFrontOfTheStandardLooksAtTheCamera_Flat` |  | `void` | — | 544 |
| `StandardHeight_ScaledCount_SafeDistance_FrustumHeight_Hash` |  | `void` | — | 569 |
| `ScoreText_EmptyWithoutScore_FormatWithFallback_InvariantDigits` |  | `void` | — | 601 |
| `SoundsOf` |  | `int` | `SoundId id` | 676 |
| `IndicesOf` |  | `List<int>` | `SoundId id` | 681 |
| `Advance` |  | `void` | `float seconds, float step` | 695 |
| `Dispose` |  | `void` | — | 704 |

**Propiedades:** `Log`, `Domain`, `Cues`, `Clock`, `Scheduler`, `Finales`, `Sounds`, `Controller`

## `Assets/E_VFX/Final/Config/View/Effects/Lg10_VictoriaTimeline.cs`

**Tipos:** `struct Lg10_VictoriaTimeline`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MastGrowth` |  | `float` | `float t` | 44 |
| `Hoist` |  | `float` | `float t` | 51 |
| `ColorAmount` |  | `float` | `float t` | 57 |
| `ColorSweep` |  | `float` | `float t` | 65 |
| `TextAlpha` |  | `float` | `float t` | 71 |
| `Retreat` |  | `float` | `float t` | 78 |
| `IsFinished` |  | `bool` | `float t` | 84 |

## `Assets/E_VFX/Final/View/Game/Lg10_Victoria/Lg10_VictoriaView.cs`

**Tipos:** `class Lg10_VictoriaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PlanOf` |  | `Lg10_FlarePlan` | `int index` | 194 |
| `HeadWorldPosition` |  | `Vector3` | `int index` | 200 |
| `Configure` |  | `void` | `Lg10_VictoriaViewConfig viewConfig, Transform monument, Transform mast` | 207 |

**Propiedades:** `IsPlaying`, `CurrentCue`, `Elapsed`, `MastGrowth`, `Hoist`, `ColorAmount`, `ColorSweep`, `TextAlpha`, `FlaresInFlight`, `BurstsSent`, `PlannedFlares`, `Intensity`, `TuningEnabled`, `Config`, `MonumentRoot`, `MastTransform`, `StandardTransform`, `StandardRenderer`, `OverlayRoot`, `ColorRenderer`, `TitleText`, `ScoreText`, `Flares`, `MaxCameraDistance`

## `Assets/E_VFX/Final/Config/View/Effects/Lg10_VictoriaViewConfig.cs`

**Tipos:** `class Lg10_VictoriaViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DefaultFlareColors` | static | `Color[]` | — | 206 |
| `ResetToDefaults` |  | `void` | — | 217 |
| `Timeline` |  | `Lg10_VictoriaTimeline` | — | 283 |
| `Plans` |  | `Lg10_FlarePlan[]` | — | 290 |
| `FlareColor` |  | `Color` | `int index` | 297 |

## `Assets/E_VFX/Final/Core/Logging/ListLog.cs`

**Tipos:** `class ListLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Info` |  | `void` | `string message` | 22 |
| `Warn` |  | `void` | `string message` | 27 |
| `Error` |  | `void` | `string message` | 32 |
| `HasError` |  | `bool` | `string fragment` | 38 |
| `Clear` |  | `void` | — | 51 |

**Propiedades:** `Infos`, `Warnings`, `Errors`, `Count`

## `Assets/E_VFX/Final/Settings/Performance/LoadSchedule.cs`

**Tipos:** `class LoadSchedule`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ExplosionsDue` |  | `int` | `float t` | 39 |
| `ShotsDue` |  | `int` | `float t` | 42 |
| `RingOffset` | static | `void` | `int k, float minRadius, float radiusStep, out float x, out float z` | 48 |

**Propiedades:** `WindowSeconds`, `Explosions`, `Shots`

## `Assets/E_VFX/Final/Showcase/Stations/Logros/LogroGuionScenario.cs`

**Tipos:** `class LogroGuionScenario`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Supports` | static | `bool` | `string effectCode` | 59 |

**Propiedades:** `EffectCode`

## `Assets/E_VFX/Final/Showcase/Stations/Logros/LogroGuionScenarioAsset.cs`

**Tipos:** `class LogroGuionScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `string code` | 18 |
| `Create` |  | `IShowcaseScenario` | — | 23 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Showcase/LogroGuionTests.cs`

**Tipos:** `class LogroGuionTests`, `class Rig`, `class RecordingBus`, `class FakeWorld`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Supports_TheTenCodes_AndNothingElse` |  | `void` | — | 45 |
| `Script_FitsTheLoopOfItsSeed` |  | `void` | `string code` | 67 |
| `Script_PublishesOnlyDomainCommands` |  | `void` | `string code` | 88 |
| `Interaction_RepeatsTheMainAction` |  | `void` | `string code` | 114 |
| `Script_StartsWithThePlayerEntity_ForAttribution` |  | `void` | — | 126 |
| `LG01_BodyShots_ConfirmHitsThatAreNotLethal` |  | `void` | — | 140 |
| `LG02_Headshots_ConfirmHeadZoneHits` |  | `void` | — | 155 |
| `LG03_ThreeKills_TheSecondOneInTheHead` |  | `void` | — | 169 |
| `LG03_Interaction_KillsTheNextDummy` |  | `void` | — | 186 |
| `LG04_StreakClimbsEntersFuryAndEnds` |  | `void` | — | 202 |
| `LG05_DoubleAndTripleKill_ThenAnotherDouble` |  | `void` | — | 217 |
| `LG06_ObjectivesActivateAndComplete` |  | `void` | — | 232 |
| `LG07_ThreePickups_OfDifferentKinds` |  | `void` | — | 246 |
| `LG08_ForestEnds_ThenTheRoadIsLost` |  | `void` | — | 259 |
| `LG09_UnlocksSeveralMedals_EachOnce` |  | `void` | — | 274 |
| `LG10_TheExtractionEndsInVictory` |  | `void` | — | 290 |
| `EveryScript_ProducesAtLeastOneFactOfItsKind` |  | `void` | `string code` | 311 |
| `Tick` |  | `void` | `float seconds` | 387 |
| `RunLoop` |  | `void` | — | 401 |
| `Settle` |  | `void` | — | 407 |
| `AssertNoErrors` |  | `void` | — | 415 |
| `Dispose` |  | `void` | — | 420 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 457 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 463 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 467 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 471 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 473 |
| `Clear` |  | `void` | — | 481 |
| `Position` |  | `Vector3` | `string anchorName` | 492 |
| `Has` |  | `bool` | `string anchorName` | 494 |

**Propiedades:** `Facts`, `Bus`, `Scenario`, `Types`, `Center`, `Forward`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/LogroSeedScenesTests.cs`

**Tipos:** `class LogroSeedScenesTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LogroScenes_AreTheSeedLevels` |  | `void` | — | 21 |

## `Assets/E_VFX/Final/Showcase/Stations/LogroShowcase.cs`

**Tipos:** `class LogroShowcase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsLogroNumber` | static | `bool` | `int number` | 38 |
| `IsLogroCode` | static | `bool` | `string code` | 44 |
| `ExpectedRow` | static | `int` | `int number` | 50 |
| `ExpectedColumn` | static | `int` | `int number` | 56 |
| `Entries` | static | `IReadOnlyList<EffectRosterEntry>` | — | 62 |
| `RowLabel` | static | `string` | `int row` | 78 |

## `Assets/E_VFX/Final/Tests/EditMode/Showcase/LogroShowcaseTests.cs`

**Tipos:** `class LogroShowcaseTests`, `struct Seed`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Roster_HasThirtyNine_TenAreLogros` |  | `void` | — | 48 |
| `Grid_LG01To05AreRow7_LG06To10AreRow8_ColumnsZeroToFour` |  | `void` | — | 68 |
| `RowLabels_NameEveryRowOfTheShowcase` |  | `void` | — | 81 |
| `LogroSeeds_AreTenAndSitOnTheContractGrid` |  | `void` | — | 92 |
| `LogroSeeds_FichaTextsFitThePlate` |  | `void` | — | 126 |
| `LogroSeeds_MatchTheRosterNamesAndNumbers` |  | `void` | — | 162 |
| `Registry_ClassifiesWhatTheSliceBrought` |  | `void` | `bool prefab, bool ownScenario, bool backup, LogroStationState expected` | 180 |
| `Registry_GridMatchesContract_RejectsAnythingElse` |  | `void` | — | 186 |
| `Registry_ReadsNoCatalog_AsEmpty` |  | `void` | — | 199 |

## `Assets/E_VFX/Final/Tests/PlayMode/Showcase/LogroStationsPlayTests.cs`

**Tipos:** `class LogroStationsPlayTests`, `class CueCounter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LoadShowcase` |  | `IEnumerator` | — | 40 |
| `IntegratedLogroStations_PublishTheirCuesInOneLoop` |  | `IEnumerator` | — | 59 |
| `PendingLogroStations_AreListedAndStillRun` |  | `IEnumerator` | — | 147 |
| `Add` |  | `void` | `string name` | 231 |
| `Describe` |  | `string` | — | 238 |

**Propiedades:** `Total`

## `Assets/E_VFX/Final/View/Effects/Ec04_MuerteSoldado/MannequinRig.cs`

**Tipos:** `class MannequinRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Joint` |  | `Transform` | `int index` | 56 |
| `Resolve` |  | `void` | `GameObject rootObject` | 62 |
| `CaptureRest` |  | `void` | — | 92 |
| `Restore` |  | `void` | — | 110 |
| `Apply` |  | `void` | `in Ec04_JointPose pose, Vector3 axis, float tiltDegrees, float lift` | 134 |

**Propiedades:** `Root`, `FoundJoints`, `IsComplete`, `RestFacing`

## `Assets/E_VFX/Final/Core/Time/ManualClock.cs`

**Tipos:** `class ManualClock`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Advance` |  | `void` | `float deltaTime` | 22 |
| `Reset` |  | `void` | — | 37 |

**Propiedades:** `Time`, `DeltaTime`, `Frame`

## `Assets/E_VFX/Final/View/Base/MaterialDriver.cs`

**Tipos:** `class MaterialDriver`, `enum Kind`, `struct Property`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetFloat` |  | `void` | `int propertyId, float value` | 48 |
| `SetVector` |  | `void` | `int propertyId, Vector4 value` | 53 |
| `SetColor` |  | `void` | `int propertyId, Color value` | 58 |
| `Owns` |  | `bool` | `int propertyId` | 64 |
| `Apply` |  | `void` | — | 70 |
| `Clear` |  | `void` | — | 89 |

**Propiedades:** `Renderer`, `PropertyCount`, `HasPending`

## `Assets/E_VFX/Final/Tests/PlayMode/Base/MaterialDriverTests.cs`

**Tipos:** `class MaterialDriverTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 25 |
| `TearDown` |  | `void` | — | 41 |
| `Set_DoesNotWriteUntilApply` |  | `void` | — | 62 |
| `Apply_WritesThroughThePropertyBlock_AndLeavesTheSharedMaterialAlone` |  | `void` | — | 73 |
| `TwoDrivers_OnTheSameRenderer_KeepEachOthersValues` |  | `void` | — | 90 |
| `Clear_RemovesOnlyItsOwnProperties` |  | `void` | — | 105 |
| `Clear_OfTheLastDriver_RemovesTheBlock` |  | `void` | — | 123 |
| `Apply_AfterAnotherDriversClear_RestoresAllItsOwnValues` |  | `void` | — | 135 |
| `DestroyedRenderer_IsANoOp` |  | `void` | — | 155 |

## `Assets/E_VFX/Final/Integration/SP/Materials/MaterialSwapPair.cs`

**Tipos:** `struct MaterialSwapPair`

**Propiedades:** `IsUsable`

## `Assets/E_VFX/Final/Integration/SP/Materials/MaterialSwapTable.cs`

**Tipos:** `class MaterialSwapTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PairAt` |  | `MaterialSwapPair` | `int index` | 32 |
| `AppliesTo` |  | `bool` | `string sceneName` | 35 |
| `Configure` |  | `void` | `string sector, string effect, MaterialSwapPair[] newPairs` | 41 |

**Propiedades:** `SectorScene`, `EffectCode`, `Count`

## `Assets/E_VFX/Final/Game/UI/Sandbox/MemoryOptionsStorage.cs`

**Tipos:** `class MemoryOptionsStorage`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryRead` |  | `StorageRead` | `out string text` | 11 |
| `TryWrite` |  | `bool` | `string text` | 17 |
| `TryQuarantine` |  | `bool` | — | 23 |
| `TryBackup` |  | `bool` | `string suffix` | 29 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/MemorySettingsStorage.cs`

**Tipos:** `class MemorySettingsStorage`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryRead` |  | `StorageRead` | `out string text` | 16 |
| `TryWrite` |  | `bool` | `string text` | 33 |
| `TryQuarantine` |  | `bool` | — | 45 |
| `TryBackup` |  | `bool` | `string suffix` | 52 |

## `Assets/E_VFX/Final/Tests/EditMode/Shared/MeshForgeTests.cs`

**Tipos:** `class MeshForgeTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DestroyCreated` |  | `void` | — | 17 |
| `EveryMesh_IsValid_WithUnitNormalsAndIndicesInRange` |  | `void` | — | 38 |
| `Bounds_MatchTheDocumentedSizes` |  | `void` | — | 76 |
| `GlassShards_CarryTheCrackChannels` |  | `void` | — | 98 |
| `Vegetation_HasVertexColorAndTheConiferHasTwoSubmeshes` |  | `void` | — | 117 |
| `Terrain_Uses16BitIndicesAndKeepsTheFlatBase` |  | `void` | — | 142 |
| `Fill_ReusesTheSameMeshObject_SoTheGuidSurvivesRegeneration` |  | `void` | — | 152 |
| `SharedAssets_ExposesTheContractConstants` |  | `void` | — | 171 |
| `Audio_GeneratedSamplesAreAcceptedByUnity` |  | `void` | — | 178 |

## `Assets/E_VFX/Final/Core/Bus/MessageBusCore.cs`

**Tipos:** `class MessageBusCore`, `class TypeKey`, `class ChannelBase`, `class Channel`, `class Subscription`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 360 |

**Propiedades:** `IsActive`

## `Assets/E_VFX/Final/Settings/Performance/MetricsArguments.cs`

**Tipos:** `class MetricsArguments`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Parse` | static | `MetricsArguments` | `string[] args` | 57 |
| `TrySegment` | static | `bool` | `string value, out string segment, out int objective` | 125 |

**Propiedades:** `Requested`, `Error`, `Segment`, `Objective`, `OutputDirectory`, `Repetition`, `MeasureSeconds`, `WarmupSeconds`, `LoadScale`, `EffectsOff`, `Mode`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/MetricsRouteLogicTests.cs`

**Tipos:** `class MetricsRouteLogicTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NoFlag_IsNotRequested` |  | `void` | — | 15 |
| `FullCommandLine_IsRead` |  | `void` | — | 25 |
| `Defaults_FollowThePlan` |  | `void` | — | 47 |
| `Segments_AreRecognized` |  | `void` | `string text, string segment, int objective` | 64 |
| `BadValues_GiveAnError` |  | `void` | — | 72 |
| `Schedule_HalfStress_Is15Explosions100Shots_EvenlySpread` |  | `void` | — | 81 |
| `Schedule_IsMonotonic` |  | `void` | — | 98 |
| `RingOffsets_AreDeterministic_AndWithinRadius` |  | `void` | — | 113 |

## `Assets/E_VFX/Final/Settings/MiniJson.cs`

**Tipos:** `class MiniJson`, `class Parser`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryParse` | static | `bool` | `string text, out object value, out string error` | 21 |
| `WriteString` | static | `void` | `StringBuilder sb, string s` | 46 |
| `WriteNumber` | static | `void` | `StringBuilder sb, float v` | 80 |
| `ParseDocument` |  | `object` | — | 100 |

## `Assets/E_VFX/Final/Model/Mirror/MirrorMath.cs`

**Tipos:** `class MirrorMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsFinite` | static | `bool` | `float value` | 13 |
| `IsFinite` | static | `bool` | `Vector3 value` | 19 |
| `Clamp01` | static | `float` | `float value, float fallback` | 25 |
| `PositiveOr` | static | `float` | `float value, float fallback` | 31 |
| `NonNegative` | static | `float` | `float value` | 37 |
| `NormalOrUp` | static | `Vector3` | `Vector3 normal` | 43 |
| `FiniteOrZero` | static | `Vector3` | `Vector3 value` | 49 |

## `Assets/E_VFX/Final/Showcase/Mocks/MockWorld.cs`

**Tipos:** `class MockWorld`, `struct Entity`, `struct SurfaceZone`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Transform station, StationAnchors stationAnchors, SceneCompositionRoot` | 79 |
| `SetDefaultGround` |  | `void` | `SurfaceKind surface, float heightLocal` | 90 |
| `RegisterLink` |  | `void` | `EntityLink link` | 97 |
| `SetLog` |  | `void` | `ILog log` | 107 |
| `Register` |  | `void` | `IPortRegistry registry` | 114 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 129 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 168 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 175 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 207 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 213 |
| `Clear` |  | `void` | — | 222 |
| `TryGetEntity` |  | `bool` | `EntityId id, out EntityKind kind, out Vector3 position, out float radi` | 239 |
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 261 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 282 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 352 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 381 |
| `WithPosition` |  | `Entity` | `Vector3 position` | 524 |
| `WithSurface` |  | `Entity` | `SurfaceKind surface` | 529 |

**Propiedades:** `EntityCount`, `GroundSurface`, `GroundHeightLocal`, `GroundHeightWorld`, `SerializedLinks`, `Position`, `Forward`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/Support/ModelRig.cs`

**Tipos:** `class ModelRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Advance` |  | `void` | `float seconds` | 31 |
| `Run` |  | `void` | `float seconds, float step = 0.05f` | 38 |
| `AssertNoErrors` |  | `void` | — | 55 |
| `Dispose` |  | `void` | — | 60 |
| `Id` | static | `EntityId` | `int value` | 67 |
| `Player` |  | `void` | `int current, int previous = 0` | 72 |
| `Damage` |  | `void` | `int target, float before, float after, int attacker = 0, EntityKind ki` | 77 |
| `Death` |  | `void` | `int id, int killer = 0, EntityKind kind = EntityKind.Enemy, DamageKind` | 85 |
| `Zone` |  | `void` | `int shooter, int target, HitZone zone, float distance = 12f` | 91 |
| `Explosion` |  | `void` | `ExplosionSource source, Vector3 position, float radius = 5f, int insti` | 96 |
| `Grenade` |  | `void` | `int id, GrenadeStage stage, Vector3 position, int owner = 1, float fus` | 103 |
| `Destructible` |  | `void` | `int id, DestructibleChange change, int stage, int stageCount = 4, floa` | 109 |
| `Ignition` |  | `void` | `int id, IgnitionState state, float burn = 0f, float heat = 0.5f, float` | 116 |
| `Streak` |  | `void` | `int player, int level, bool fury = false, float furySeconds = 0f` | 122 |
| `MultiKillSeen` |  | `void` | `int player, int count` | 127 |
| `Phase` |  | `void` | `int phase, int previous, int mission, int objective, LevelTheme segmen` | 132 |
| `SubObjective` |  | `void` | `SubObjectiveKind kind, int subject, SubObjectiveStage stage = SubObjec` | 140 |
| `Pickup` |  | `void` | `int collector, PickupKind kind, int amount, Vector3 position` | 146 |
| `Resync` |  | `void` | `ResyncReason reason` | 151 |

## `Assets/E_VFX/Final/Tests/EditMode/Model/Support/ModelTestRig.cs`

**Tipos:** `class ModelTestRig`, `class FactRecorder`, `class SphereWorldFake`, `struct Body`, `class FlatGroundFake`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `At` |  | `void` | `float seconds, Action action` | 59 |
| `Step` |  | `void` | `float deltaTime` | 64 |
| `RunTo` |  | `void` | `float time, float deltaTime = 1f / 60f` | 75 |
| `Run` |  | `void` | `float seconds, float deltaTime = 1f / 60f` | 84 |
| `Dispose` |  | `void` | — | 89 |
| `Clear` |  | `void` | — | 123 |
| `Dispose` |  | `void` | — | 129 |
| `Add` |  | `EntityId` | `int id, EntityKind kind, Vector3 center, float radius, SurfaceKind sur` | 159 |
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 166 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 183 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 267 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 273 |

**Propiedades:** `Log`, `Bus`, `Clock`, `Scheduler`, `Random`, `Items`, `Times`, `Count`, `Last`, `First`, `HasGround`, `GroundHeight`, `GroundSurface`, `OverlapCalls`, `RaycastCalls`, `Height`, `Surface`, `SurfaceCalls`, `HeightCalls`

## `Assets/E_VFX/Final/Bridge/Surfaces/NameTokenizer.cs`

**Tipos:** `class NameTokenizer`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tokenize` | static | `int` | `string name, List<string> into` | 16 |
| `Normalize` | static | `string` | `string word` | 53 |

## `Assets/E_VFX/Final/Showcase/Director/NullInputSource.cs`

**Tipos:** `class NullInputSource`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `KeyDown` |  | `bool` | `ShowcaseKey key` | 11 |
| `KeyHeld` |  | `bool` | `ShowcaseKey key` | 16 |
| `MouseButtonDown` |  | `bool` | `int button` | 21 |
| `MouseButtonHeld` |  | `bool` | `int button` | 26 |
| `LookDelta` |  | `Vector2` | — | 31 |

**Propiedades:** `BackendName`

## `Assets/E_VFX/Final/Core/Logging/NullLog.cs`

**Tipos:** `class NullLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Info` |  | `void` | `string message` | 7 |
| `Warn` |  | `void` | `string message` | 11 |
| `Error` |  | `void` | `string message` | 15 |

## `Assets/E_VFX/Final/Composition/Installers/Game/ObjectiveMirrorInstaller.cs`

**Tipos:** `class ObjectiveMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 39 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/ObjectiveMirrorModel.cs`

**Tipos:** `class ObjectiveMirrorModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 106 |

**Propiedades:** `Settings`, `HasOpenMission`, `MissionId`, `ObjectiveIndex`, `GameWonPublished`

## `Assets/E_VFX/Final/Composition/Installers/Game/ObjectiveMirrorModelInstaller.cs`

**Tipos:** `class ObjectiveMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/ObjectiveMirrorModelTests.cs`

**Tipos:** `class ObjectiveMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 22 |
| `TearDown` |  | `void` | — | 29 |
| `HappyPath_TheWholeOperation` |  | `void` | — | 39 |
| `ObjectiveCompleted_CarriesThePositionAndKindOfTheActivation` |  | `void` | — | 78 |
| `PerMissionCounters_ThatResetToZero_AreCountedToo` |  | `void` | — | 91 |
| `MissionSeconds_FallBackToTheClock_WhenTheGameGivesNone` |  | `void` | — | 104 |
| `BestStreakAndScore_ComeFromTheirFacts_PerMission` |  | `void` | — | 114 |
| `TheSamePhaseTwice_PublishesNothing` |  | `void` | — | 137 |
| `VictoryTwice_PublishesGameWonOnce` |  | `void` | — | 150 |
| `PhaseChangeInsideTheSameObjective_PublishesNothing` |  | `void` | — | 161 |
| `ForwardSkip_CompletesTheOldMission_AndStartsTheNewOne` |  | `void` | — | 173 |
| `JumpBack_IsAdoptedWithoutCelebrating_AndProgressResumesAfterwards` |  | `void` | — | 187 |
| `JumpBackFromVictory_AllowsANewVictory` |  | `void` | — | 209 |
| `SceneStart_MarkedAsJumpBack_AtTheFirstObjective_IsAnnounced` |  | `void` | — | 222 |
| `SceneStart_AtALaterObjective_IsAdoptedSilently` |  | `void` | — | 230 |
| `SceneStart_WithSkipSceneStartAnnouncement_IsAdoptedSilently` |  | `void` | — | 238 |
| `BridgeOperationScript_ObjectivesZeroToFive_ThenVictoryWithTheCurrentMission` |  | `void` | — | 251 |
| `Defeat_PublishesMissionFailedOnce_AndTheRetryIsAdoptedSilently` |  | `void` | — | 271 |
| `HardResync_AdoptsTheNextPhaseSilently_WithinTheWindow` |  | `void` | — | 291 |
| `HardResync_WindowExpires` |  | `void` | — | 309 |
| `SectorLoaded_DoesNotSwallowTheEndOfTheSegment` |  | `void` | — | 322 |
| `Tutorial_IsIgnoredByDefault_AndTranslatedWhenIncluded` |  | `void` | — | 335 |
| `Village_Victory_AlsoPublishesGameWon` |  | `void` | — | 350 |
| `SubObjectives_ArePublishedOncePerSubject_AndStartedIsIgnored` |  | `void` | — | 361 |
| `Revive_IsRepeatable_OutsideTheDuplicateWindow` |  | `void` | — | 378 |
| `HardResync_ClearsTheSubObjectiveMemory` |  | `void` | — | 389 |
| `Dispose_Unsubscribes` |  | `void` | — | 399 |

## `Assets/E_VFX/Final/Model/Mirror/ObjectiveMirrorSettings.cs`

**Tipos:** `struct ObjectiveMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ObjectiveMirrorSettings` | — | 36 |
| `Resolved` |  | `ObjectiveMirrorSettings` | — | 49 |

## `Assets/E_VFX/Final/Bridge/Levels/OcclusionSwapPolicy.cs`

**Tipos:** `class OcclusionSwapPolicy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsOcclusionCopy` | static | `bool` | `string materialName` | 28 |
| `Decide` | static | `OcclusionSwapAction` | `in RendererMaterialState state, bool wantSwapped` | 34 |
| `CanFadeUnderOcclusion` | static | `bool` | `Func<string, bool> hasProperty` | 53 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/OcclusionSwapPolicyTests.cs`

**Tipos:** `class OcclusionSwapPolicyTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `WhileTheGameHoldsTheRenderer_Waits` |  | `void` | — | 18 |
| `WantingTheEffect_AppliesOnlyOverTheOriginals` |  | `void` | — | 25 |
| `NotWantingIt_RestoresOurs_IncludingWhenTheGameGaveThemBack` |  | `void` | — | 34 |
| `FullCycle_GameFadesAfterOurSwap_ThenGivesOursBack` |  | `void` | — | 41 |
| `OcclusionCopies_AreRecognizedByTheGameSuffix` |  | `void` | `string name, bool expected` | 56 |
| `OnlyFadeableMaterials_AreUsable` |  | `void` | — | 62 |

## `Assets/E_VFX/Final/Game/UI/Model/OptionRow.cs`

**Tipos:** `class OptionRow`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Header` | static | `OptionRow` | `string id, string label` | 60 |
| `Toggle` | static | `OptionRow` | `string id, string label, string hint` | 65 |
| `Slider` | static | `OptionRow` | `string id, string label, string hint, float min, float max, float step` | 70 |
| `Choice` | static | `OptionRow` | `string id, string label, string hint, string[] choices, bool swatch` | 83 |
| `Action` | static | `OptionRow` | `string id, string label, string hint, bool dangerous = false` | 93 |
| `Info` | static | `OptionRow` | `string id, string label` | 98 |
| `Effect` | static | `OptionRow` | `EffectRosterEntry entry` | 104 |

**Propiedades:** `Id`, `Kind`, `Label`, `Hint`, `Min`, `Max`, `Step`, `Format`, `Choices`, `HasSwatch`, `Dangerous`, `EffectCode`, `WarnWhenDisabled`, `StepCount`

## `Assets/E_VFX/Final/Game/UI/Model/OptionRowIds.cs`

**Tipos:** `class OptionRowIds`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Cursada` | static | `string` | `string code` | 42 |
| `TryCursada` | static | `bool` | `string id, out string code` | 48 |
| `Effect` | static | `string` | `string code` | 60 |
| `EffectTest` | static | `string` | `string code` | 65 |
| `EffectReset` | static | `string` | `string code` | 70 |
| `OutlineVisible` | static | `string` | `OutlineCategory category` | 75 |
| `OutlineColor` | static | `string` | `OutlineCategory category` | 80 |
| `Achievement` | static | `string` | `AchievementId id` | 85 |
| `TryEffect` | static | `bool` | `string id, out string code` | 91 |
| `TryEffectTest` | static | `bool` | `string id, out string code` | 111 |
| `TryEffectReset` | static | `bool` | `string id, out string code` | 117 |
| `TryOutlineVisible` | static | `bool` | `string id, out OutlineCategory category` | 123 |
| `TryOutlineColor` | static | `bool` | `string id, out OutlineCategory category` | 129 |
| `TryAchievement` | static | `bool` | `string id, out AchievementId achievement` | 135 |

## `Assets/E_VFX/Final/Game/UI/Model/OptionsCatalog.cs`

**Tipos:** `class OptionsCatalog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `OptionsPage[]` | — | 27 |
| `CategoryName` | static | `string` | `OutlineCategory category` | 41 |
| `AchievementNames` | static | `string[]` | — | 168 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/UI/OptionsCatalogTests.cs`

**Tipos:** `class OptionsCatalogTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Pages_AreTheSixOfTheAnnex_InEnumOrder` |  | `void` | — | 30 |
| `RowIds_AreUnique` |  | `void` | — | 42 |
| `EffectsPage_HasThe39Effects_InRosterOrder` |  | `void` | — | 52 |
| `EffectRows_CarryTheWarningFlagOfTheRoster` |  | `void` | — | 72 |
| `EveryEffectsHeader_IsFollowedByAtLeastOneEffect` |  | `void` | — | 88 |
| `Sliders_HaveAValidRange_AndTheStepFitsExactly` |  | `void` | — | 103 |
| `SliderRanges_MatchTheLimitsOfTheSettingsService` |  | `void` | — | 121 |
| `Choices_HaveTheRightOptions` |  | `void` | — | 151 |
| `OutlinePage_HasVisibilityAndColorForEveryCategory` |  | `void` | — | 174 |
| `AchievementsPage_ListsTheTwelve_AndOneDangerousReset` |  | `void` | — | 191 |
| `SpanishTexts_AreNotEmpty_AndTrimmed` |  | `void` | — | 216 |
| `ColorPresets_AreDistinct_AndIndexRoundTrips` |  | `void` | — | 235 |
| `EffectIds_RoundTrip_ForAll39` |  | `void` | — | 255 |
| `EffectIds_RejectGarbage` |  | `void` | `string id` | 278 |
| `CategoryAndAchievementIds_RoundTrip_AndRejectGarbage` |  | `void` | — | 286 |
| `SliderFormatter_WritesEachFormat` |  | `void` | — | 314 |
| `SliderFormatter_IgnoresTheWindowsCulture` |  | `void` | — | 328 |
| `OptionRow_RejectsBrokenDefinitions` |  | `void` | — | 344 |
| `Model_OpenClose_AreIdempotent_AndCloseDropsTheConfirmation` |  | `void` | — | 355 |
| `Model_Pages_WrapAndIgnoreOutOfRange` |  | `void` | — | 370 |
| `Layout_FitsInTheSevenQaResolutions` |  | `void` | `int width, int height` | 397 |
| `Layout_SupersampledFourKHasTheSameCanvasAsFullHd` |  | `void` | — | 409 |
| `Layout_ReferenceScreenGivesTheReferenceCanvas` |  | `void` | — | 418 |

## `Assets/E_VFX/Final/Game/UI/View/OptionsControlHook.cs`

**Tipos:** `class OptionsControlHook`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Action<RectTransform> onSelected, Action onCancel` | 18 |
| `OnSelect` |  | `void` | `BaseEventData eventData` | 24 |
| `OnCancel` |  | `void` | `BaseEventData eventData` | 29 |

## `Assets/E_VFX/Final/Game/UI/View/OptionsLayoutMath.cs`

**Tipos:** `class OptionsLayoutMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CanvasSize` | static | `Vector2` | `int screenWidth, int screenHeight` | 29 |
| `PanelSize` | static | `Vector2` | `int screenWidth, int screenHeight` | 38 |

## `Assets/E_VFX/Final/Game/UI/Model/OptionsPage.cs`

**Tipos:** `class OptionsPage`

**Propiedades:** `Id`, `Title`, `Rows`

## `Assets/E_VFX/Final/Game/UI/Controller/OptionsPanelController.cs`

**Tipos:** `class OptionsPanelController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Open` |  | `void` | — | 69 |
| `Close` |  | `void` | — | 83 |
| `Toggle` |  | `void` | — | 96 |
| `StepPage` |  | `void` | `int delta` | 109 |
| `Dispose` |  | `void` | — | 121 |
| `StateOf` |  | `OptionRowState` | `OptionRow row` | 358 |

**Propiedades:** `IsOpen`, `PageIndex`, `PendingConfirm`, `Status`

## `Assets/E_VFX/Final/Tests/Game/EditMode/UI/OptionsPanelControllerTests.cs`

**Tipos:** `class OptionsPanelControllerTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 26 |
| `TearDown` |  | `void` | — | 42 |
| `Construction_BuildsTheViewOnce_AndStartsClosed` |  | `void` | — | 64 |
| `Open_ShowsFirstPage_AndPaintsItsRows` |  | `void` | — | 74 |
| `Open_Twice_PaintsOnce` |  | `void` | — | 87 |
| `Close_HidesAndClearsStatusAndConfirmation` |  | `void` | — | 96 |
| `Toggle_FlipsOpenState` |  | `void` | — | 113 |
| `ReopeningKeepsThePageTheUserWasOn` |  | `void` | — | 122 |
| `PageSelected_ShowsThatPage_AndPaintsItsRows` |  | `void` | — | 134 |
| `PageSelected_TheSamePageOrAnInvalidOne_DoesNothing` |  | `void` | — | 153 |
| `StepPage_WrapsBothWays_AndShoulderEventsDoTheSame` |  | `void` | — | 165 |
| `StepPage_WhileClosed_IsIgnored` |  | `void` | — | 177 |
| `ChangingPage_DropsAnOpenConfirmation` |  | `void` | — | 184 |
| `EffectToggle_AppliesRightAway_ToTheServiceTheGateAndTheView` |  | `void` | — | 196 |
| `EffectToggle_OnAPersistentEffect_PublishesTheTuningCueImmediately` |  | `void` | — | 211 |
| `TurningOffAWarnedEffect_ShowsTheWarningWithItsName` |  | `void` | — | 224 |
| `TurningOffAnUnwarnedEffect_ShowsNoWarning` |  | `void` | — | 238 |
| `EffectSlider_SnapsToFivePoints_AndShowsThePercentage` |  | `void` | — | 247 |
| `Slider_NotANumber_FallsBackToTheMinimum` |  | `void` | — | 262 |
| `IntegerSliders_AreStoredAsWholeNumbers` |  | `void` | — | 271 |
| `ReduceFlashes_MarksTheCappedEffects_WithANote` |  | `void` | — | 283 |
| `WrongKindOfEvent_IsIgnored` |  | `void` | — | 298 |
| `UnknownIds_DoNotThrow` |  | `void` | — | 309 |
| `Quality_StepsThroughTheFourProfiles_AndAppliesThePreset` |  | `void` | — | 327 |
| `AutomaticQuality_FollowsTheGame_AndTheOpenPanelRepaints` |  | `void` | — | 343 |
| `OutlineColor_ChoiceCyclesThroughPaletteAndPresets` |  | `void` | — | 351 |
| `ACustomColorFromTheFile_ShowsAsOwn_AndTheNextStepStartsFromTheFirstOption` |  | `void` | — | 368 |
| `EffectRows_ReportWhetherTheyCanBePreviewed` |  | `void` | — | 382 |
| `Preview_FiresTheEffect_WhenOnAndIntegrationIsOn` |  | `void` | — | 392 |
| `Preview_OfADisabledEffect_AsksToTurnItOn_AndDoesNotFire` |  | `void` | — | 403 |
| `Preview_WithTheIntegrationOff_SaysSo_AndDoesNotFire` |  | `void` | — | 415 |
| `Preview_NotAvailable_SaysItIsSeenOnlyWhilePlaying` |  | `void` | — | 427 |
| `NullPreview_MeansNoPreviewAnywhere` |  | `void` | — | 437 |
| `ResetEffect_RestoresOnlyThatEffect_WithoutAsking` |  | `void` | — | 452 |
| `ResetAllEffects_NeedsNoConfirmation` |  | `void` | — | 466 |
| `ResetAchievements_AsksFirst_Cancel_KeepsThem` |  | `void` | — | 479 |
| `ResetAchievements_Accept_ClearsThem_AndRepaintsTheList` |  | `void` | — | 495 |
| `ConfirmAccepted_WithNothingPending_DoesNothing` |  | `void` | — | 511 |
| `ResetAll_AsksFirst_ThenRestoresDefaults_KeepingTheAchievements` |  | `void` | — | 520 |
| `CloseRequest_WithAConfirmationOpen_OnlyCancelsIt` |  | `void` | — | 536 |
| `LanguageChange_RebuildsTheView_AndRepaintsWhileOpen` |  | `void` | — | 550 |
| `LanguageChange_WhileClosed_RebuildsButPaintsNothing` |  | `void` | — | 563 |
| `ExternalSettingsChange_RepaintsTheOpenPage_ButNotWhenClosed` |  | `void` | — | 573 |
| `Dispose_UnsubscribesEverything` |  | `void` | — | 585 |
| `Disposed_CannotBeOpened` |  | `void` | — | 604 |
| `EverythingTheUserChanges_IsSaved_AfterTheDebounce` |  | `void` | — | 612 |
| `Constructor_RejectsNulls` |  | `void` | — | 627 |
| `StateOf_DescribesEachKindOfRow` |  | `void` | — | 637 |

## `Assets/E_VFX/Final/Game/UI/Model/OptionsPanelModel.cs`

**Tipos:** `class OptionsPanelModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Open` |  | `bool` | — | 34 |
| `Close` |  | `bool` | — | 46 |
| `SelectPage` |  | `bool` | `int index` | 60 |
| `StepPage` |  | `void` | `int delta` | 73 |
| `AskConfirm` |  | `void` | `string actionId` | 79 |
| `ClearConfirm` |  | `void` | — | 84 |
| `SetStatus` |  | `void` | `string text` | 89 |

**Propiedades:** `IsOpen`, `PageIndex`, `PendingConfirm`, `Status`

## `Assets/E_VFX/Final/Game/UI/Sandbox/OptionsPanelSandbox.cs`

**Tipos:** `class OptionsPanelSandbox`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | — | 42 |
| `OpenPanel` |  | `void` | — | 61 |

**Propiedades:** `Controller`, `Service`, `View`

## `Assets/E_VFX/Final/Game/UI/View/OptionsPanelView.cs`

**Tipos:** `class OptionsPanelView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PageRoot` |  | `RectTransform` | `int index` | 76 |
| `Widgets` |  | `RowWidgets` | `string rowId` | 82 |
| `RequestClose` |  | `void` | — | 95 |
| `RequestPageStep` |  | `void` | `int delta` | 107 |
| `Create` | static | `OptionsPanelView` | `OptionsStyle style, IControlDresser dresser, int sortingOrder` | 116 |
| `Build` |  | `void` | `IReadOnlyList<OptionsPage> pages, ITextProvider text` | 139 |
| `SetOpen` |  | `void` | `bool open` | 162 |
| `ShowPage` |  | `void` | `int index` | 171 |
| `SetRow` |  | `void` | `in OptionRowState state` | 186 |
| `SetStatus` |  | `void` | `string text` | 231 |
| `ShowConfirm` |  | `void` | `string question, string yes, string no` | 236 |
| `HideConfirm` |  | `void` | — | 246 |
| `EnsureVisible` |  | `void` | `RectTransform target` | 456 |

**Propiedades:** `IsOpen`, `PageIndex`

## `Assets/E_VFX/Final/Tests/Game/EditMode/UI/OptionsPanelViewTests.cs`

**Tipos:** `class OptionsPanelViewTests`, `class CountingDresser`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DressSlider` |  | `void` | `SliderParts parts` | 27 |
| `DressToggle` |  | `bool` | `ToggleParts parts` | 38 |
| `DressButton` |  | `void` | `Button button, bool primary` | 47 |
| `SetUp` |  | `void` | — | 58 |
| `TearDown` |  | `void` | — | 66 |
| `Create_BuildsAHiddenOverlayCanvas_With960x540Reference` |  | `void` | — | 112 |
| `EveryObjectWeCreate_StartsWithTheVfxfPrefix` |  | `void` | — | 126 |
| `Build_MakesOneTabAndOnePagePerPage` |  | `void` | — | 137 |
| `Build_MakesAControlSetForEveryRow` |  | `void` | — | 165 |
| `Build_Twice_ReplacesThePagesInsteadOfDuplicatingThem` |  | `void` | — | 216 |
| `BuildBeforeCreate_AndNullArguments_AreRejected` |  | `void` | — | 236 |
| `SetOpen_ShowsAndHidesTheFrame` |  | `void` | — | 247 |
| `ShowPage_ActivatesOnlyThatPage_AndPointsTheScrollAtIt` |  | `void` | — | 257 |
| `SetStatus_WritesTheStatusLine` |  | `void` | — | 274 |
| `SetRow_PaintsWithoutRaisingEvents` |  | `void` | — | 300 |
| `EffectRowWithoutPreview_ShowsADashAndAnInertButton` |  | `void` | — | 331 |
| `SetRow_WithAnUnknownIdOrNull_IsIgnored` |  | `void` | — | 342 |
| `TouchingAToggle_RaisesTheEventWithTheRowId` |  | `void` | — | 355 |
| `MovingASlider_RaisesTheRealValue_NotTheStepIndex` |  | `void` | — | 371 |
| `ClickingChoiceArrows_RaisesPreviousAndNext` |  | `void` | — | 392 |
| `ClickingTestAndReset_RaisesTheActionIds` |  | `void` | — | 405 |
| `ClickingATab_RaisesPageSelected` |  | `void` | — | 418 |
| `CloseButtonAndHooks_RaiseCloseRequested` |  | `void` | — | 435 |
| `CloseRequests_InTheSameFrame_CountOnce_WhenCoalescing` |  | `void` | — | 456 |
| `PageStepRequest_IsForwarded` |  | `void` | — | 468 |
| `Confirm_BlocksTheMainAreaWhileShown_AndForwardsTheButtons` |  | `void` | — | 480 |
| `Dresser_IsCalledForEverySliderToggleAndButton` |  | `void` | — | 514 |
| `WithoutADresserPaintingToggles_TheViewPaintsThemItself` |  | `void` | — | 524 |
| `WhenTheDresserPaintsToggles_NoOwnSkinIsAdded` |  | `void` | — | 536 |
| `EndToEnd_TouchingTheRealControls_ChangesTheRealSettings` |  | `void` | — | 545 |
| `EndToEnd_CloseButtonClosesThePanel_AndBackFromConfirmationComesFirst` |  | `void` | — | 576 |
| `Sandbox_BuildsAndOpensThePanelWithoutTheGame` |  | `void` | — | 597 |

## `Assets/E_VFX/Final/Game/UI/View/OptionsStyle.cs`

**Tipos:** `class OptionsStyle`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `OptionsStyle` | — | 39 |

## `Assets/E_VFX/Final/Game/UI/View/OptionsUi.cs`

**Tipos:** `class OptionsUi`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MakeRect` | static | `RectTransform` | `string name, Transform parent` | 10 |
| `Stretch` | static | `void` | `RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f` | 18 |
| `MakeImage` | static | `Image` | `string name, Transform parent, Color color, Sprite sprite, bool raycas` | 26 |
| `MakeText` | static | `Text` | `string name, Transform parent, OptionsStyle style, string text, int si` | 41 |
| `Size` | static | `LayoutElement` | `GameObject go, float minWidth = -1f, float preferredWidth = -1f, float` | 65 |
| `Horizontal` | static | `HorizontalLayoutGroup` | `RectTransform rt, float spacing, int padLeft, int padRight, TextAnchor` | 82 |
| `Vertical` | static | `VerticalLayoutGroup` | `RectTransform rt, float spacing, int pad` | 95 |
| `MakeButton` | static | `Button` | `string name, Transform parent, OptionsStyle style, string text, int si` | 109 |

## `Assets/E_VFX/Final/View/Effects/ShEl01_Outline/OutlineBudgetTopK.cs`

**Tipos:** `class OutlineBudgetTopK`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Select` | static | `int` | `int[] priorities, float[] distances, int count, int maxTargets, float ` | 22 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/OutlineBudgetTopKTests.cs`

**Tipos:** `class OutlineBudgetTopKTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SameSelection_AsInsertionBudget_OnRandomCases` |  | `void` | — | 28 |
| `EdgeCases` |  | `void` | — | 57 |
| `NaNDistance_NeverBlocksABetterCandidate` |  | `void` | — | 72 |
| `DoesNotAllocate` |  | `void` | — | 85 |
| `ScalesBetter_WithManyActors_Informative` |  | `void` | — | 105 |

## `Assets/E_VFX/Final/Rendering/Outline/OutlineCameraSettings.cs`

**Tipos:** `class OutlineCameraSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LayerMaskOf` | static | `uint` | `int categoryIndex` | 35 |
| `Report` |  | `void` | `int frame, int activeTargets, in OutlineFrameData data` | 53 |
| `ReportNow` |  | `void` | `int activeTargets, in OutlineFrameData data` | 78 |
| `ActiveTargetsFor` |  | `int` | `int frame` | 87 |
| `ClearReport` |  | `void` | — | 103 |

**Propiedades:** `LastReportFrame`, `AllCategoriesMask`, `CurrentFrame`

## `Assets/E_VFX/Final/Bridge/Levels/OutlineCategoryMask.cs`

**Tipos:** `class OutlineCategoryMask`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Of` | static | `int` | `params OutlineCategory[] categories` | 14 |
| `Allows` | static | `bool` | `int mask, OutlineCategory category` | 34 |

## `Assets/E_VFX/Final/Game/UI/Model/OutlineColorPresets.cs`

**Tipos:** `class OutlineColorPresets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryGet` | static | `bool` | `int choiceIndex, out Color color` | 25 |
| `IndexOf` | static | `int` | `Color color` | 38 |
| `SameRgb` | static | `bool` | `Color a, Color b` | 52 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Rendering/Outline/OutlineFrameData.cs`

**Tipos:** `struct OutlineFrameData`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `OutlineFrameData` | — | 33 |
| `DefaultCategoryColor` | static | `Color` | `int categoryIndex` | 55 |
| `CategoryColor` |  | `Color` | `int categoryIndex` | 70 |
| `Sanitized` |  | `OutlineFrameData` | — | 89 |

## `Assets/E_VFX/Final/Rendering/Outline/OutlineHaloPass.cs`

**Tipos:** `class OutlineHaloPass`, `class PassData`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Setup` |  | `void` | `RenderPassEvent passEvent, Material material` | 35 |
| `RecordRenderGraph` |  | `void` | `RenderGraph renderGraph, ContextContainer frameData` | 41 |
| `Setup` |  | `void` | `RenderPassEvent passEvent, Material material, RTHandle mask` | 80 |
| `Execute` |  | `void` | `ScriptableRenderContext context, ref RenderingData renderingData` | 87 |

## `Assets/E_VFX/Final/Rendering/Outline/OutlineHiddenFillPass.cs`

**Tipos:** `class OutlineHiddenFillPass`, `class PassData`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Setup` |  | `void` | `RenderPassEvent passEvent, Material material, in OutlineFrameData data` | 53 |
| `RecordRenderGraph` |  | `void` | `RenderGraph renderGraph, ContextContainer frameData` | 61 |
| `Execute` |  | `void` | `ScriptableRenderContext context, ref RenderingData renderingData` | 112 |

## `Assets/E_VFX/Final/Rendering/Outline/OutlineMarkPass.cs`

**Tipos:** `class OutlineMarkPass`, `class PassData`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Setup` |  | `void` | `RenderPassEvent passEvent, Material material, in OutlineFrameData data` | 54 |
| `RecordRenderGraph` |  | `void` | `RenderGraph renderGraph, ContextContainer frameData` | 63 |
| `Execute` |  | `void` | `ScriptableRenderContext context, ref RenderingData renderingData` | 105 |

## `Assets/E_VFX/Final/Rendering/Outline/OutlineMaskPass.cs`

**Tipos:** `class OutlineMaskPass`, `class FrameMask`, `class PassData`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Setup` |  | `void` | `RenderPassEvent passEvent, Material material, int width, int height` | 63 |
| `RecordRenderGraph` |  | `void` | `RenderGraph renderGraph, ContextContainer frameData` | 71 |
| `Reset` |  | `void` | — | 147 |
| `Setup` |  | `void` | `RenderPassEvent passEvent, Material material, RTHandle mask` | 162 |
| `Execute` |  | `void` | `ScriptableRenderContext context, ref RenderingData renderingData` | 169 |

## `Assets/E_VFX/Final/Model/Shared/OutlineModel.cs`

**Tipos:** `struct OutlineSettings`, `class OutlineModel`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `OutlineSettings` | — | 30 |
| `Resolved` |  | `OutlineSettings` | — | 40 |
| `IsRegistered` |  | `bool` | `EntityId id` | 88 |
| `IsEnabled` |  | `bool` | `EntityId id` | 94 |
| `BoostOf` |  | `float` | `EntityId id` | 100 |
| `PriorityOf` |  | `int` | `EntityId id` | 106 |
| `Dispose` |  | `void` | — | 111 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Models/OutlineModelInstaller.cs`

**Tipos:** `class OutlineModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/OutlineModelTests.cs`

**Tipos:** `class OutlineModelTests`, `class Spy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 29 |
| `TearDown` |  | `void` | — | 36 |
| `Register_PublishesAnEnabledStateWithoutHighlight_WithTheCategory` |  | `void` | — | 46 |
| `Register_EveryCategory_IsKept` |  | `void` | `OutlineCategory category` | 66 |
| `Register_WithCategoryNone_IsIgnored` |  | `void` | — | 74 |
| `Register_WithNoneId_IsIgnored` |  | `void` | — | 83 |
| `Register_AgainWithTheSameId_UpdatesCategoryAndPriority_KeepingTheHighlight` |  | `void` | — | 92 |
| `Register_BeyondMaxTargets_IsIgnored_ButUpdatingAKnownOneStillWorks` |  | `void` | — | 106 |
| `Highlight_On_PublishesBoostOne_AndOff_PublishesBoostZero` |  | `void` | — | 127 |
| `Highlight_RepeatedRequestWithTheSameValue_DoesNotRepublish` |  | `void` | — | 143 |
| `Highlight_OnAnUnknownTarget_IsIgnored` |  | `void` | — | 157 |
| `Highlight_TheBoostIsAlwaysZeroOrOne_UnderRandomRequests` |  | `void` | — | 165 |
| `Highlight_UsesTheConfiguredBoost` |  | `void` | — | 186 |
| `Death_OfARegisteredEntity_DisablesItsOutline` |  | `void` | — | 202 |
| `Death_ClearsAnActiveHighlight` |  | `void` | — | 218 |
| `Death_OfAnEntityWithoutOutline_PublishesNothing` |  | `void` | — | 230 |
| `Death_Twice_DisablesOnlyOnce` |  | `void` | — | 238 |
| `Death_ADisabledTargetNoLongerAcceptsHighlight` |  | `void` | — | 250 |
| `Death_OnlyTheDeadEntityIsDisabled` |  | `void` | — | 263 |
| `Unregister_PublishesDisabled_AndFreesTheSlot` |  | `void` | — | 277 |
| `Unregister_OfAnUnknownTarget_IsIgnored` |  | `void` | — | 295 |
| `Unregister_ThenRegisterAgain_StartsClean` |  | `void` | — | 303 |
| `Settings_ZeroFields_FallBackToDefaults` |  | `void` | — | 320 |
| `Station_ShEl01_SixCategories_HoverOnTheWeapon_AndTheEnemyDies` |  | `void` | — | 331 |
| `Dispose_ReleasesEverySubscription_AndStopsReacting` |  | `void` | — | 367 |
| `Dispose_IsIdempotent` |  | `void` | — | 379 |
| `Constructor_RejectsANullBus` |  | `void` | — | 386 |
| `Clear` |  | `void` | — | 420 |
| `Dispose` |  | `void` | — | 425 |

**Propiedades:** `Last`

## `Assets/E_VFX/Final/Rendering/Outline/OutlineShaderIds.cs`

**Tipos:** `class OutlineShaderIds`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PaletteColorOf` | static | `int` | `int categoryIndex` | 52 |

## `Assets/E_VFX/Final/Config/View/Effects/OutlineStyleConfig.cs`

**Tipos:** `struct OutlineStyleConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `OutlineStyleConfig` | — | 84 |
| `DefaultColor` | static | `Color` | `int categoryIndex` | 110 |
| `ColorOf` |  | `Color` | `int categoryIndex` | 125 |
| `PulseAt` |  | `float` | `float seconds` | 140 |
| `ThicknessFor` |  | `float` | `float boost01` | 155 |

## `Assets/E_VFX/Final/Integration/SP/Logic/OutlineTargetTracker.cs`

**Tipos:** `class OutlineTargetTracker`, `struct Scored`, `class ScoreComparer`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Compare` |  | `int` | `Scored a, Scored b` | 39 |
| `IsRegistered` |  | `bool` | `EntityId id` | 64 |
| `Begin` |  | `void` | — | 67 |
| `Add` |  | `void` | `in OutlineCandidate candidate` | 72 |
| `Resolve` |  | `void` | `Vector3 viewer, List<OutlineTargetChange> output` | 81 |
| `Clear` |  | `void` | `List<OutlineTargetChange> output` | 112 |
| `WeightOf` | static | `int` | `OutlineCategory category` | 120 |

**Propiedades:** `Quota`, `Radius`, `RegisteredCount`

## `Assets/E_VFX/Final/View/Effects/ShEl01_Outline/OutlineTargetView.cs`

**Tipos:** `class OutlineTargetView`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddTarget` |  | `void` | `GameObject target` | 32 |
| `ClearTargets` |  | `void` | — | 41 |
| `IdAt` |  | `EntityId` | `int index` | 59 |
| `PositionAt` |  | `Vector3` | `int index` | 66 |
| `CategoryAt` |  | `int` | `int index` | 88 |
| `SetCategory` |  | `void` | `int index, int categoryIndex` | 97 |
| `SwitchAllOff` |  | `void` | — | 122 |

**Propiedades:** `TargetCount`, `SerializedTargetCount`

## `Assets/E_VFX/Final/Game/UI/Sandbox/PassThroughTextProvider.cs`

**Tipos:** `class PassThroughTextProvider`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Text` |  | `string` | `string spanish` | 12 |
| `RaiseChanged` |  | `void` | — | 18 |

## `Assets/E_VFX/Final/Bridge/Impacts/PendingEnvironmentHit.cs`

**Tipos:** `struct PendingEnvironmentHit`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `WithAfter` |  | `PendingEnvironmentHit` | `in WorldImpactSnapshot after` | 20 |

## `Assets/E_VFX/Final/Settings/Performance/PerfConsolidation.cs`

**Tipos:** `class PerfConsolidation`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Median` | static | `PerfRun` | `IReadOnlyList<PerfRun> reps` | 19 |
| `MediansBySegmentAndMode` | static | `List<PerfRun>` | `IEnumerable<PerfRun> runs` | 75 |
| `EvaluateAll` | static | `List<BudgetVerdict>` | `IReadOnlyList<PerfRun> medians, PerformanceBudget budget, in QualityQu` | 111 |
| `Find` | static | `PerfRun` | `IReadOnlyList<PerfRun> runs, string segment, string mode` | 134 |

## `Assets/E_VFX/Final/Settings/Performance/PerfMarkdown.cs`

**Tipos:** `class PerfMarkdown`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `string` | `string title, PerformanceBudget budget, IReadOnlyList<PerfRun> runs, I` | 16 |

## `Assets/E_VFX/Final/Settings/Performance/PerfReportFormat.cs`

**Tipos:** `class PerfReportFormat`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToCsvRow` | static | `string` | `PerfRun r` | 23 |
| `TryParseCsvRow` | static | `bool` | `string header, string row, out PerfRun run` | 49 |
| `FramesCsv` | static | `string` | `float[] samplesMs, int count` | 112 |
| `RunToJson` | static | `string` | `PerfRun r` | 129 |
| `ReportToJson` | static | `string` | `string title, PerformanceBudget budget, IReadOnlyList<PerfRun> runs, I` | 137 |
| `Q` | static | `string` | `string s` | 200 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/PerfReportTests.cs`

**Tipos:** `class PerfReportTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CsvRow_RoundTrips` |  | `void` | — | 19 |
| `Csv_UsesInvariantCulture_EvenWithCommaDecimalCulture` |  | `void` | — | 49 |
| `TryParse_RejectsGarbage` |  | `void` | — | 66 |
| `ReportJson_IsValidJson_WithVerdicts` |  | `void` | — | 74 |
| `RunJson_IsValidJson` |  | `void` | — | 89 |
| `Markdown_HasVerdictTableAndFailingCriteria` |  | `void` | — | 97 |
| `Consolidation_TakesFieldMedians_AndMaxOfOurPeaks` |  | `void` | — | 112 |
| `Consolidation_GroupsBySegmentAndMode_InReportOrder_AndEvaluates` |  | `void` | — | 130 |

## `Assets/E_VFX/Final/Settings/Performance/PerfRun.cs`

**Tipos:** `class PerfRun`

**Propiedades:** `Segment`, `Mode`, `Source`, `Repetition`, `Frames`, `Seconds`, `GcBytesPerFrameMean`, `GcBytesPerFrameMax`, `GcCollections`, `MainThreadMsMean`, `DrawCallsMean`, `DrawCallsMax`, `SetPassMean`, `OurParticlesMax`, `OurParticlesMean`, `OurDecalsMax`, `OurOutlineMax`, `OurGraphsMax`, `MemoryStartMb`, `MemoryEndMb`, `ManagedHeapMb`, `LoadSeconds`, `DegradationLevelMax`, `Explosions`, `Shots`, `Quality`, `ScreenWidth`, `ScreenHeight`, `Notes`, `IsOn`, `PeakUsage`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/PerfTestFiles.cs`

**Tipos:** `class PerfTestFiles`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Root` | static | `string` | — | 21 |
| `ReadObject` | static | `Dictionary<string, object>` | `string relative` | 47 |
| `Parse` | static | `Dictionary<string, object>` | `string json, string what` | 58 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/PerfTestRuns.cs`

**Tipos:** `class PerfTestRuns`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Make` | static | `PerfRun` | `string segment, string mode, float p95, float p99, int frames = 1000, ` | 9 |
| `On` | static | `PerfRun` | `string segment, float p95, float p99, int particles = 1000` | 29 |
| `Off` | static | `PerfRun` | `string segment, float p95, float p99` | 31 |

## `Assets/E_VFX/Final/Tests/PlayMode/Capture/PerfTests.cs`

**Tipos:** `class PerfTests`, `class PerfEntry`, `class PerfReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Showcase_FrameTimes` |  | `IEnumerator` | — | 34 |
| `Showcase_FrameTimes1080` |  | `IEnumerator` | — | 100 |

## `Assets/E_VFX/Final/Settings/Performance/PerformanceBudget.cs`

**Tipos:** `class PerformanceBudget`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForBuild` | static | `PerformanceBudget` | — | 54 |
| `ForEditor` | static | `PerformanceBudget` | — | 57 |
| `AllowedP95DeltaMs` |  | `float` | `float offP95Ms` | 60 |

**Propiedades:** `Name`, `TimeFactor`, `StrictGcAndMemory`, `P95RelativeMax`, `P95AbsoluteMaxMs`, `P99RelativeMax`, `OurGcBytesPerFrame`, `GcToleranceBytes`, `ExtraMemoryMb`, `ExtraLoadSeconds`, `OffNoiseRelative`, `MinimumFrames`

## `Assets/E_VFX/Final/Settings/Performance/PerformanceBudgetEvaluator.cs`

**Tipos:** `class PerformanceBudgetEvaluator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Compare` | static | `BudgetVerdict` | `PerfRun on, PerfRun off, PerformanceBudget budget, in QualityQuotas qu` | 26 |
| `AddQuotaChecks` | static | `void` | `BudgetVerdict verdict, in QuotaUsage peak, in QualityQuotas quotas` | 88 |
| `CompareNoise` | static | `BudgetCheck` | `PerfRun reference, PerfRun vfxOff, PerformanceBudget budget` | 105 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/PerformanceBudgetEvaluatorTests.cs`

**Tipos:** `class PerformanceBudgetEvaluatorTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `WithinBudget_Passes` |  | `void` | — | 21 |
| `P95_RelativeLimit_Fails_WhenMoreThan15PercentWorse` |  | `void` | — | 31 |
| `P95_AbsoluteLimit_Fails_OnSlowBaseline_EvenUnder15Percent` |  | `void` | — | 44 |
| `P99_Fails_WhenMoreThan25PercentWorse` |  | `void` | — | 56 |
| `Editor_DoublesTimeLimits` |  | `void` | — | 65 |
| `Gc_IsStrictInBuild_AndInformativeInEditor` |  | `void` | — | 77 |
| `Gc_WithinNoiseTolerance_Passes` |  | `void` | — | 92 |
| `Memory_AndLoad_Limits` |  | `void` | — | 101 |
| `UnmeasuredLoad_IsInformative` |  | `void` | — | 113 |
| `TooFewFrames_FailsV1_AndStops` |  | `void` | — | 124 |
| `OffReference_WithOurParticles_FailsZ1` |  | `void` | — | 135 |
| `Quotas_AreChecked_AgainstPeakUsage` |  | `void` | — | 144 |
| `MissingRun_FailsV1` |  | `void` | — | 160 |
| `Noise_VfxOffWithin2Percent` |  | `void` | — | 169 |
| `AllowedDelta_IsTheSmallerOfBothLimits` |  | `void` | — | 177 |

## `Assets/E_VFX/Final/Bridge/Phases/PhaseInfo.cs`

**Tipos:** `struct PhaseInfo`

**Propiedades:** `IsTerminal`

## `Assets/E_VFX/Final/Bridge/Phases/PhaseMap.cs`

**Tipos:** `class PhaseMap`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `PhaseMap` | `PhaseInfo info` | 37 |
| `Contains` |  | `bool` | `int rawPhase` | 48 |
| `Resolve` |  | `PhaseInfo` | `int rawPhase` | 51 |
| `Operation` | static | `PhaseMap` | — | 66 |
| `Village` | static | `PhaseMap` | — | 83 |
| `Tutorial` | static | `PhaseMap` | — | 95 |
| `For` | static | `PhaseMap` | `MissionTrack track` | 101 |

**Propiedades:** `Track`, `FallbackSegment`, `FallbackMissionId`, `FallbackKind`, `UnknownPhaseIsObjective`, `Count`

## `Assets/E_VFX/Final/Bridge/Phases/PhaseTracker.cs`

**Tipos:** `class PhaseTracker`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RequestResync` |  | `void` | — | 52 |
| `Reset` |  | `void` | — | 58 |
| `Observe` |  | `bool` | `int rawPhase, out PhaseTransition transition` | 73 |

**Propiedades:** `Track`, `HasPhase`, `CurrentPhase`, `CurrentSegment`, `ResyncPending`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/PhaseTrackerTests.cs`

**Tipos:** `class PhaseTrackerTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FirstPhase_IsPublished_WithForestSegmentAndFirstObjective` |  | `void` | — | 38 |
| `SamePhase_EveryFrame_PublishesNothing` |  | `void` | — | 58 |
| `ForwardOneByOne_HasNoSkipsNorJumpBack` |  | `void` | — | 69 |
| `ForwardJump_CountsSkippedPhases_AndChangesSegment` |  | `void` | — | 82 |
| `Backward_IsJumpBack_AndRestoresTheOlderSegment` |  | `void` | — | 97 |
| `Victory_KeepsTheCitySegment_AndHasNoObjective` |  | `void` | — | 111 |
| `DefeatOnTheRoad_KeepsTheRoadSegment` |  | `void` | — | 127 |
| `FromAnEndingBackToPlay_IsJumpBack` |  | `void` | — | 139 |
| `FirstPhaseIsAnEnding_UsesTheMapSegment` |  | `void` | — | 157 |
| `Resync_RepublishesTheSamePhase_AsJumpBack_Once` |  | `void` | — | 167 |
| `Resync_BeforeTheFirstPhase_MarksItAsJumpBack` |  | `void` | — | 181 |
| `NoDirector_PublishesNothing_AndKeepsTheState` |  | `void` | — | 192 |
| `Reset_MakesTheNextPhaseTheFirst` |  | `void` | — | 202 |
| `UnknownOperationPhase_IsInProgress_WithoutObjective` |  | `void` | — | 218 |
| `Village_FaseDeMision_EndsWithVictoryAt4` |  | `void` | — | 229 |
| `Tutorial_EachStepIsAnObjective` |  | `void` | — | 243 |
| `ToCommand_CopiesEveryFieldInOrder` |  | `void` | — | 257 |
| `Maps_RejectNegativePhases_AndCoverEveryRawValue` |  | `void` | — | 280 |

## `Assets/E_VFX/Final/Bridge/Phases/PhaseTransition.cs`

**Tipos:** `struct PhaseTransition`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToCommand` |  | `ObjectivePhaseObserved` | `Vector3 position, bool hasPosition, int kills, int headshots, float mi` | 56 |

## `Assets/E_VFX/Final/Composition/Installers/Game/PickupInstaller.cs`

**Tipos:** `class PickupInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 39 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Game/PickupModel.cs`

**Tipos:** `class PickupModel`, `struct Recent`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 52 |

**Propiedades:** `Settings`, `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Game/PickupModelInstaller.cs`

**Tipos:** `class PickupModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/PickupModelTests.cs`

**Tipos:** `class PickupModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 19 |
| `TearDown` |  | `void` | — | 26 |
| `Collected_IsPublishedAsItemPickedUp` |  | `void` | — | 34 |
| `TheSamePickupReportedTwice_CountsOnce_EventPlusProbe` |  | `void` | — | 47 |
| `DifferentKind_FarAway_OrLater_AreDifferentPickups` |  | `void` | — | 58 |
| `OnlyThePlayersPickups_WhenThePlayerIsKnown` |  | `void` | — | 71 |
| `IncludeOtherCollectors_CountsEveryone` |  | `void` | — | 81 |
| `InvalidInput_IsDropped_AndNonPositiveAmountsCountAsOne` |  | `void` | — | 95 |
| `HardResync_ForgetsTheDuplicateMemory` |  | `void` | — | 106 |
| `Dispose_Unsubscribes` |  | `void` | — | 119 |

## `Assets/E_VFX/Final/Model/Game/PickupSettings.cs`

**Tipos:** `struct PickupSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `PickupSettings` | — | 30 |
| `Resolved` |  | `PickupSettings` | — | 41 |

## `Assets/E_VFX/Final/Tests/EditMode/Pipeline/PipelineTests.cs`

**Tipos:** `class PipelineTestGraphBuilderB`, `class PipelineTestGraphBuilderA`, `class PipelineTestAbstractGraphBuilder`, `class PipelineTestGraphBuilderWithArgument`, `class PipelineTestAssetBuilderComplex`, `class PipelineTestAssetBuilderAtomicB`, `class PipelineTestAssetBuilderAtomicA`, `class PipelinePureTests`, `class PipelineTests`, `class FakeProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IGraphBuildContext context` | 24 |
| `Build` |  | `void` | `IGraphBuildContext context` | 33 |
| `Build` |  | `void` | `IGraphBuildContext context` | 42 |
| `Build` |  | `void` | `IGraphBuildContext context` | 58 |
| `Build` |  | `void` | `IAssetBuildContext context` | 69 |
| `Build` |  | `void` | `IAssetBuildContext context` | 80 |
| `Build` |  | `void` | `IAssetBuildContext context` | 91 |
| `Discovery_FindsTestGraphBuilders_OrderedByCode` |  | `void` | — | 113 |
| `Discovery_SkipsTestAssemblies_UnlessAsked` |  | `void` | — | 124 |
| `Discovery_AssetBuilders_OrderedByOrderThenCode` |  | `void` | — | 133 |
| `Discovery_OnlyCode_FiltersForVfxOnly` |  | `void` | — | 149 |
| `Discovery_BuilderWithoutEmptyConstructor_FailsNamingIt` |  | `void` | — | 161 |
| `Paths_OnlyGeneratedFoldersAndRelative` |  | `void` | — | 170 |
| `CommandLine_ReadsOwnArguments` |  | `void` | — | 186 |
| `CommandLine_ContinueFlagAndCodeLists` |  | `void` | — | 198 |
| `PropertyNaming_FollowsConvention` |  | `void` | `string name, bool valid` | 225 |
| `NodeNames_NormalizeClassAndDisplayNames` |  | `void` | — | 231 |
| `GraphValidator_FaultsForMissingNotesGroupsAndNames` |  | `void` | — | 240 |
| `SetUp` |  | `void` | — | 292 |
| `TearDown` |  | `void` | — | 301 |
| `Discovery_TypeCacheFindsTestBuilders_ButProductionListDoesNot` |  | `void` | — | 313 |
| `AssetContext_Data_CreatesThenUpdates_KeepingGuid` |  | `void` | — | 334 |
| `AssetContext_Material_CreatesThenUpdates_KeepingGuid` |  | `void` | — | 354 |
| `AssetContext_Prefab_OverwritesKeepingGuid_AndDestroysTemporary` |  | `void` | — | 377 |
| `AssetContext_RefusesForeignTypeAndOutsidePaths` |  | `void` | — | 398 |
| `GraphContext_MissingSharedSubGraph_FailsWithClearMessage` |  | `void` | — | 410 |
| `Catalog_FromTestSeeds_CreatesDefinitions_KeepsGuids_AndDetectsIntegration` |  | `void` | — | 422 |
| `SeedImporter_ReportsBadValuesAndNames` |  | `void` | — | 464 |
| `Validator_HonestDefinition_Passes_AndWritesMeasured` |  | `void` | — | 481 |
| `Validator_DetectsLyingCheck` |  | `void` | — | 500 |
| `Validator_TextLimits_ApplyEvenToPendingEffects` |  | `void` | — | 520 |
| `Graph` |  | `GraphMetrics` | `string assetPath` | 615 |
| `Exists` |  | `bool` | `string assetPath` | 620 |
| `HasParticleSystem` |  | `bool` | `string prefabAssetPath` | 625 |
| `ForeignMedia` |  | `string[]` | `string[] assetPaths, string root` | 630 |

**Propiedades:** `EffectCode`, `EffectCode`, `EffectCode`, `Value`, `EffectCode`, `EffectCode`, `Order`, `EffectCode`, `Order`, `EffectCode`, `Order`

## `Assets/E_VFX/Final/Audio/Runtime/PlannedSound.cs`

**Tipos:** `class PlannedSound`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToRule` |  | `SoundRule` | `SoundBankProfile profile, UnityEngine.AudioClip[] clips, float[] lengt` | 54 |

**Propiedades:** `Id`, `Clips`, `Volume`, `Pitch`, `PitchVariation`, `Cooldown`, `MaxSimultaneous`, `Channel`, `Spatial`, `Priority01`, `Loop`, `GameEnabled`, `FallbackId`, `FallbackPitch`, `FallbackVolume`, `Note`

## `Assets/E_VFX/Final/Composition/PortRegistry.cs`

**Tipos:** `class PortRegistry`

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Composition/PortsProviderBehaviour.cs`

**Tipos:** `class PortsProviderBehaviour`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Register` |  | `abstract void` | `IPortRegistry registry` | 12 |

## `Assets/E_VFX/Final/Controller/Effects/Pp01_ShockExplosion/Pp01_ShockExplosionController.cs`

**Tipos:** `struct Pp01_ShockExplosionControllerSettings`, `class Pp01_ShockExplosionController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Pp01_ShockExplosionControllerSettings` | — | 49 |
| `StrengthFor` |  | `float` | `float power01, float distance` | 79 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Pp01_ShockExplosionInstaller.cs`

**Tipos:** `class Pp01_ShockExplosionInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Pp01_ShockExplosionPlayTests.cs`

**Tipos:** `class Pp01_ShockExplosionPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 51 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 65 |
| `Cue_ChangesPixels` |  | `void` | — | 79 |
| `Cue_DrivesDeclaredProperties` |  | `void` | — | 95 |
| `View_KeepsStrongestShock` |  | `void` | — | 116 |
| `Globals_ArePerCamera` |  | `void` | — | 134 |
| `Reset_RestoresInitialState` |  | `void` | — | 154 |
| `NoErrorsInLog` |  | `void` | — | 173 |
| `Unbind_ReleasesEverything` |  | `void` | — | 185 |
| `Prefab_HasConfiguredView` |  | `void` | — | 200 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Pp01_ShockExplosionScenarioAsset.cs`

**Tipos:** `class Pp01_ShockExplosionScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Pp01_ShockExplosionTests.cs`

**Tipos:** `class Pp01_ShockExplosionTests`, `class FakeViewer`, `class FakeGround`, `class Collector`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `Controller_StrengthIsPowerTimesDistanceFalloff` |  | `void` | `float power, float distance, float expected` | 48 |
| `Controller_UsesTheViewerPosition` |  | `void` | — | 62 |
| `Controller_DiscardsWeakOrFarExplosions` |  | `void` | — | 75 |
| `Controller_DurationGrowsWithStrength` |  | `void` | `float power, float expectedDuration` | 90 |
| `Controller_InvalidSettings_FallBackToDefaults` |  | `void` | — | 102 |
| `Controller_NeedsAViewer` |  | `void` | — | 112 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 119 |
| `Scenario_EndToEnd_StrongAtHalfSecond_MediumAtTwoPointTwo` |  | `void` | — | 129 |
| `Graph_SamplesBufferThreeTimes` |  | `void` | — | 169 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 216 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 218 |
| `Dispose` |  | `void` | — | 234 |
| `Position` |  | `Vector3` | `string anchorName` | 251 |
| `Has` |  | `bool` | `string anchorName` | 256 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 261 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 263 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 267 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 271 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 273 |
| `Clear` |  | `void` | — | 277 |

**Propiedades:** `Position`, `Forward`, `Received`, `Last`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Pp01_ShockExplosion/Pp01_ShockExplosionView.cs`

**Tipos:** `class Pp01_ShockExplosionView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Pp01_ShockExplosionViewConfig viewConfig` | 51 |
| `ApplyNow` |  | `void` | — | 58 |

**Propiedades:** `Config`, `IsActive`, `Strength`, `Origin`, `Progress`

## `Assets/E_VFX/Final/Controller/Effects/Pp02_AtmosferaGuerra/Pp02_AtmosferaGuerraController.cs`

**Tipos:** `struct Pp02_AtmosferaGuerraControllerSettings`, `class Pp02_AtmosferaGuerraController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Pp02_AtmosferaGuerraControllerSettings` | — | 47 |

**Propiedades:** `Settings`, `CurrentDensity`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Pp02_AtmosferaGuerraInstaller.cs`

**Tipos:** `class Pp02_AtmosferaGuerraInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Pp02_AtmosferaGuerraPlayTests.cs`

**Tipos:** `class Pp02_AtmosferaGuerraPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 54 |
| `TearDown` |  | `void` | — | 70 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 84 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 100 |
| `Cue_DrivesDeclaredProperties` |  | `void` | — | 118 |
| `View_BlendsThemeAndDensity` |  | `void` | — | 133 |
| `View_DustDecays` |  | `void` | — | 150 |
| `View_LaterDustNeverLowersAPeak` |  | `void` | — | 166 |
| `View_SmoothsWind` |  | `void` | — | 177 |
| `Globals_ArePerCamera` |  | `void` | — | 193 |
| `CameraLeavingTheList_LosesItsValues` |  | `void` | — | 213 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 231 |
| `Vineta_CornersAtMost70PercentOfCenter` |  | `IEnumerator` | — | 253 |
| `Sky_FarPlaneHasNoColumnStripes` |  | `IEnumerator` | — | 281 |
| `NoErrorsInLog` |  | `void` | — | 303 |
| `Unbind_ReleasesEverything` |  | `void` | — | 316 |
| `Prefab_HasConfiguredView` |  | `void` | — | 332 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Pp02_AtmosferaGuerraScenarioAsset.cs`

**Tipos:** `class Pp02_AtmosferaGuerraScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Pp02_AtmosferaGuerraTests.cs`

**Tipos:** `class Pp02_AtmosferaGuerraTests`, `class FakeGround`, `class Collector`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `Controller_DensityIsThemeBasePlusPrecipitation` |  | `void` | `LevelTheme theme, PrecipitationKind kind, float intensity, float expec` | 48 |
| `Controller_ExplosionSpikesDustWithCurrentClimate` |  | `void` | — | 64 |
| `Controller_WithoutWeather_OnlyDust` |  | `void` | — | 80 |
| `Controller_FireAreasRaiseDensityAndRestoreIt` |  | `void` | — | 95 |
| `Controller_IgnoresTinyClimateChanges` |  | `void` | — | 115 |
| `Controller_InvalidSettings_FallBackToDefaults` |  | `void` | — | 131 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 141 |
| `Scenario_EndToEnd_ClimateDustAndThemeChange` |  | `void` | — | 151 |
| `Graph_ReadsDepthNotCameraColor` |  | `void` | — | 205 |
| `Graph_SmokeFadesWithDistanceAndSkipsTheSky` |  | `void` | — | 226 |
| `VignetteDefaults_DarkenTheCorners` |  | `void` | — | 243 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 273 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 275 |
| `Dispose` |  | `void` | — | 291 |
| `Position` |  | `Vector3` | `string anchorName` | 308 |
| `Has` |  | `bool` | `string anchorName` | 310 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 315 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 317 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 321 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 325 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 327 |
| `Clear` |  | `void` | — | 331 |

**Propiedades:** `Received`, `Last`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Pp02_AtmosferaGuerra/Pp02_AtmosferaGuerraView.cs`

**Tipos:** `class Pp02_AtmosferaGuerraView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Pp02_AtmosferaGuerraViewConfig viewConfig` | 57 |
| `ApplyNow` |  | `void` | — | 64 |

**Propiedades:** `Config`, `Theme`, `Density`, `Dust`, `Wind`

## `Assets/E_VFX/Final/Controller/Effects/Pp03_VinetaDano/Pp03_VinetaDanoController.cs`

**Tipos:** `struct Pp03_VinetaDanoControllerSettings`, `class Pp03_VinetaDanoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Pp03_VinetaDanoControllerSettings` | — | 47 |
| `Tick` |  | `void` | `float deltaTime` | 86 |

**Propiedades:** `Settings`, `IsBurning`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Pp03_VinetaDanoInstaller.cs`

**Tipos:** `class Pp03_VinetaDanoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Pp03_VinetaDanoPlayTests.cs`

**Tipos:** `class Pp03_VinetaDanoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 35 |
| `TearDown` |  | `void` | — | 49 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 57 |
| `Cue_ChangesPixels` |  | `void` | — | 71 |
| `Cue_DrivesDeclaredProperties` |  | `void` | — | 89 |
| `Reset_RestoresInitialState` |  | `void` | — | 108 |
| `NoErrorsInLog` |  | `void` | — | 129 |
| `Unbind_ReleasesEverything` |  | `void` | — | 142 |
| `View_DirectionIsPerCamera` |  | `void` | — | 157 |
| `Globals_OnlyForListedCameras_AndRemovedWhenACameraLeaves` |  | `void` | — | 174 |
| `Hit_FromLeft_RedderOnTheLeft` |  | `void` | — | 191 |
| `Burning_StaysAtTheBorder` |  | `void` | — | 209 |
| `Prefab_HasConfiguredView` |  | `void` | — | 235 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Pp03_VinetaDanoScenarioAsset.cs`

**Tipos:** `class Pp03_VinetaDanoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Pp03_VinetaDanoTests.cs`

**Tipos:** `class Pp03_VinetaDanoTests`, `class Collector`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 34 |
| `Controller_HitIsAmountOverMaxHit` |  | `void` | `float amount, float expected` | 47 |
| `Controller_IgnoresNonPlayer` |  | `void` | — | 60 |
| `Controller_LowHealthUsesThreshold` |  | `void` | `float healthAfter, float expected` | 78 |
| `Controller_DirectionPointsToWhereTheHitCameFrom` |  | `void` | — | 90 |
| `Controller_BurningClearsAfterOneSecond` |  | `void` | — | 104 |
| `Controller_NonFireDamageDoesNotBurn` |  | `void` | — | 133 |
| `Controller_EveryHitIsPublished` |  | `void` | — | 146 |
| `Controller_InvalidSettings_FallBackToDefaults` |  | `void` | — | 159 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 170 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 184 |
| `Scenario_EndToEnd_ProducesTheTimelineOfTheFicha` |  | `void` | — | 196 |
| `Graph_HasDynamicGlobals_AndNoColorRead` |  | `void` | — | 245 |
| `Dispose` |  | `void` | — | 310 |
| `Position` |  | `Vector3` | `string anchorName` | 327 |
| `Has` |  | `bool` | `string anchorName` | 329 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 336 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 338 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 342 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 346 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 348 |
| `Clear` |  | `void` | — | 352 |

**Propiedades:** `Received`, `Last`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Pp03_VinetaDano/Pp03_VinetaDanoView.cs`

**Tipos:** `class Pp03_VinetaDanoView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Pp03_VinetaDanoViewConfig viewConfig` | 59 |
| `ApplyNow` |  | `void` | — | 69 |
| `ScreenDirection` |  | `Vector4` | `Transform cameraTransform` | 126 |

**Propiedades:** `Config`, `Hit`, `LowHealth`, `Burning`, `WorldDirection`

## `Assets/E_VFX/Final/Bridge/Levels/PrefabNames.cs`

**Tipos:** `class PrefabNames`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Base` | static | `string` | `string name` | 10 |

## `Assets/E_VFX/Final/Bridge/Levels/PrefabSwapRule.cs`

**Tipos:** `struct PrefabSwapRule`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MatchesName` |  | `bool` | `string baseName` | 37 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Materials/PrefabSwapRuleSet.cs`

**Tipos:** `class PrefabSwapRuleSet`, `struct Key`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetPairs` |  | `void` | `IEnumerable<PrefabSwapPair> source` | 26 |
| `TryGet` |  | `bool` | `Material original, string effectCode, out Material replacement` | 38 |
| `CountFor` |  | `int` | `string effectCode` | 55 |
| `Equals` |  | `bool` | `Key other` | 98 |
| `Equals` |  | `bool` | `object obj` | 100 |
| `GetHashCode` |  | `int` | — | 102 |

**Propiedades:** `Pairs`

## `Assets/E_VFX/Final/Bridge/Levels/PrefabSwapRules.cs`

**Tipos:** `class PrefabSwapRules`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryMatch` | static | `bool` | `string objectName, in PrefabFacts facts, SegmentMask sector, out Prefa` | 48 |

**Propiedades:** `All`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/PrefabSwapRulesTests.cs`

**Tipos:** `class PrefabSwapRulesTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BaseName_DropsUnityCopySuffixes` |  | `void` | `string name, string expected` | 21 |
| `Trees_UseTheFoliageMaterial_InBosqueAndCiudad` |  | `void` | — | 27 |
| `Walls_Degrade_OnlyWhenTheGameSaysTheyAreDestructible` |  | `void` | — | 39 |
| `ModelNamedWalls_AlsoDegrade` |  | `void` | `string name` | 53 |
| `Barrels_Burn_ByNameOrBecauseTheyExplode` |  | `void` | — | 61 |
| `Towers_AlwaysDegrade_AndUnknownPropsAreLeftAlone` |  | `void` | — | 71 |

## `Assets/E_VFX/Final/Rendering/ProjectRenderingProfile.cs`

**Tipos:** `class ProjectRenderingProfile`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Detect` | static | `ProjectRenderingProfile` | `Func<string, bool> assetExists` | 82 |
| `ToString` |  | `string` | — | 97 |

**Propiedades:** `Name`, `Targets`

## `Assets/E_VFX/Final/Controller/Effects/Ps01_ExplosionBombardeo/Ps01_ExplosionBombardeoController.cs`

**Tipos:** `struct Ps01_ExplosionBombardeoControllerSettings`, `class Ps01_ExplosionBombardeoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ps01_ExplosionBombardeoControllerSettings` | — | 35 |
| `Resolved` |  | `Ps01_ExplosionBombardeoControllerSettings` | — | 49 |
| `ScaleOf` |  | `float` | `ExplosionKind kind` | 63 |
| `ScaleFor` | static | `float` | `ExplosionKind kind, float power01, in Ps01_ExplosionBombardeoControlle` | 103 |
| `SafeNormal` | static | `Vector3` | `Vector3 normal` | 110 |

**Propiedades:** `Settings`, `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ps01_ExplosionBombardeoInstaller.cs`

**Tipos:** `class Ps01_ExplosionBombardeoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ps01_ExplosionBombardeoPlayTests.cs`

**Tipos:** `class Ps01_ExplosionBombardeoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 66 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 73 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 84 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 99 |
| `Wind_ChangesSmokeForce` |  | `IEnumerator` | — | 136 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 151 |
| `View_ReinitOnReset` |  | `IEnumerator` | — | 169 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 183 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 198 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ps01_ExplosionBombardeoScenario.cs`

**Tipos:** `class Ps01_ExplosionBombardeoScenario`

**Propiedades:** `GrenadeDropSeconds`

## `Assets/E_VFX/Final/Showcase/Scenarios/Ps01_ExplosionBombardeoScenarioAsset.cs`

**Tipos:** `class Ps01_ExplosionBombardeoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ps01_ExplosionBombardeoTests.cs`

**Tipos:** `class Ps01_ExplosionBombardeoTests`, `class UnityChecks`, `class ZoneProbe`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 40 |
| `Controller_ScaleIsKindTableTimesPowerLerp` |  | `void` | `ExplosionKind kind, float power, float expected` | 58 |
| `Controller_PowerIsClamped` |  | `void` | — | 70 |
| `Controller_CopiesPositionSurfaceAndNormalizesNormal` |  | `void` | — | 82 |
| `Controller_InvalidSettings_AreResolved` |  | `void` | — | 98 |
| `Controller_Dispose_ReleasesSubscription` |  | `void` | — | 110 |
| `Capacity_SixOverlappingBursts` |  | `void` | — | 124 |
| `Plan_ScaleOneUsesTheBaseCounts` |  | `void` | — | 139 |
| `Plan_GrenadeIsSmallerThanShell` |  | `void` | — | 151 |
| `Plan_EachBurstIsOverWithin7_5sOfItsCue` |  | `void` | `ExplosionKind kind, float scale` | 166 |
| `Plan_GrenadeColumnStillRisesAtTheFinal` |  | `void` | — | 180 |
| `Plan_ShellSmokeStaysDarkUntilItPassesTheThreeMeterMark` |  | `void` | — | 200 |
| `Plan_GroundNeverAboveTheExplosion` |  | `void` | — | 211 |
| `Plan_InvalidScale_UsesTheMinimum` |  | `void` | — | 224 |
| `Plan_SparksGoUpAndSpread` |  | `void` | — | 233 |
| `Timeline_AgesGrowAndSaturate` |  | `void` | — | 244 |
| `Timeline_SmokeShaderAge_HoldsWhileTheColumnIsFed` |  | `void` | — | 265 |
| `View_SmokeColorGoesToTheShaderInLinear` |  | `void` | — | 299 |
| `Wind_ScalesWithStrengthAndGust` |  | `void` | — | 315 |
| `Light_FallsOffQuadratically` |  | `void` | `float t, float seconds, float expected` | 334 |
| `Scenario_FitsInLoop` |  | `void` | — | 342 |
| `Scenario_RequestsTheSameWindAsEc01` |  | `void` | — | 353 |
| `Station_WindTiltsTheSmokeFromTheShellOn` |  | `void` | — | 372 |
| `Chain_ShellAt08OnDirt_GrenadeAt45OnConcrete` |  | `void` | — | 408 |
| `Graph_HasFiveSystemsInGroups` |  | `void` | — | 460 |
| `Graph_OutputsUseOwnShaderGraphs` |  | `void` | — | 468 |
| `FlashShader_HasVectorOpsAndNoTrigonometry` |  | `void` | — | 476 |
| `Probe` | static | `void` | — | 563 |
| `HasFiveSystems` | static | `void` | — | 572 |
| `OutputsUseShaderGraphs` | static | `void` | — | 586 |
| `FlashShader` | static | `void` | — | 598 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 629 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 643 |
| `Set` |  | `void` | `string name, Vector3 position` | 657 |
| `Position` |  | `Vector3` | `string anchorName` | 662 |
| `Has` |  | `bool` | `string anchorName` | 667 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 677 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 682 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 686 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 691 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 696 |
| `Clear` |  | `void` | — | 700 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ps01_ExplosionBombardeo/Ps01_ExplosionBombardeoView.cs`

**Tipos:** `class Ps01_ExplosionBombardeoView`, `struct Ps01_BurstPlan`, `struct Ps01_Timeline`, `class Ps01_ExplosionBombardeoPlan`, `struct Tuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ps01_ExplosionBombardeoViewConfig viewConfig, Ps01_ExplosionBombardeoV` | 153 |
| `Tuning` | static | `Ps01_ExplosionBombardeoPlan.Tuning` | `Ps01_ExplosionBombardeoViewConfig source` | 314 |
| `Play` |  | `void` | `in Ps01_BurstPlan plan, Ps01_ExplosionBombardeoViewConfig viewConfig, ` | 341 |
| `SetWind` |  | `void` | `Vector3 wind` | 394 |
| `OnRent` |  | `void` | — | 477 |
| `OnReturn` |  | `void` | — | 502 |
| `CreateDefault` | static | `Tuning` | — | 661 |
| `CountFor` | static | `int` | `int baseCount, float scale, float amount, int capacity` | 687 |
| `WindVector` | static | `Vector3` | `Vector3 direction, float strength01, float gust01, float maxSpeed` | 696 |
| `SmokeForce` | static | `Vector3` | `Vector3 wind, float buoyancy` | 710 |
| `Compute` | static | `Ps01_BurstPlan` | `Vector3 position, float scale, float groundHeight, in Tuning tuning, f` | 715 |
| `Evaluate` | static | `Ps01_Timeline` | `in Ps01_BurstPlan plan, float t` | 777 |
| `SmokeShaderAge` | static | `float` | `float t, float smokeSeconds, float lifeMin, float lifeMax` | 807 |
| `ToLinear` | static | `Color` | `Color c` | 826 |

**Propiedades:** `IsDirector`, `IsEmitter`, `Effect`, `Config`, `IsPlaying`, `IsEventPending`, `LastPlan`, `LastEmitter`, `LastLight`, `CurrentWind`, `ActiveEmitters`, `IsFinished`

## `Assets/E_VFX/Final/Config/View/Effects/Ps01_ExplosionBombardeoViewConfig.cs`

**Tipos:** `struct Ps01_KindProfile`, `class Ps01_ExplosionBombardeoViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DustColorFor` |  | `Color` | `SurfaceKind surface` | 119 |
| `ProfileFor` |  | `Ps01_KindProfile` | `ExplosionKind kind` | 128 |
| `DefaultProfile` | static | `Ps01_KindProfile` | `ExplosionKind kind` | 144 |
| `DefaultDustColors` | static | `Color[]` | — | 155 |
| `ResetToDefaults` |  | `void` | — | 172 |

## `Assets/E_VFX/Final/Config/View/Effects/Ps02_DebrisProfile.cs`

**Tipos:** `class Ps02_DebrisProfile`

**Propiedades:** `DustLifeMin`, `DustLifeMax`

## `Assets/E_VFX/Final/Controller/Effects/Ps02_Escombros/Ps02_EscombrosController.cs`

**Tipos:** `struct Ps02_EscombrosControllerSettings`, `class Ps02_EscombrosController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ps02_EscombrosControllerSettings` | — | 32 |
| `Resolved` |  | `Ps02_EscombrosControllerSettings` | — | 44 |
| `AmountForStageDelta` | static | `float` | `int delta, int stageCount, float stageMinAmount, float hitAmount` | 84 |
| `DebrisDirection` | static | `Vector3` | `Vector3 hitDirection, float upBias` | 97 |
| `IsHot` | static | `bool` | `DamageKind cause` | 104 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ps02_EscombrosInstaller.cs`

**Tipos:** `class Ps02_EscombrosInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 17 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ps02_EscombrosPlayTests.cs`

**Tipos:** `class Ps02_EscombrosPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 38 |
| `TearDown` |  | `void` | — | 73 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 89 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 104 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 126 |
| `Dust_StaysVisibleWithTheMaterialColor` |  | `IEnumerator` | — | 149 |
| `Cue_RoutesByMaterial` |  | `IEnumerator` | — | 196 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 214 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 235 |
| `Unbind_ReleasesEverything` |  | `void` | — | 250 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ps02_EscombrosScenarioAsset.cs`

**Tipos:** `class Ps02_EscombrosScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ps02_EscombrosTests.cs`

**Tipos:** `class Ps02_EscombrosTests`, `class FakeWorld`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 44 |
| `TearDown` |  | `void` | — | 55 |
| `Controller_AmountFromStageDelta` |  | `void` | — | 61 |
| `Controller_StageJump_PublishesBurstAgainstHitAndUp` |  | `void` | — | 71 |
| `Controller_LastStage_IsLeftToDestroyed_NoDuplicate` |  | `void` | — | 89 |
| `Controller_HotOnlyForExplosionAndFire` |  | `void` | — | 106 |
| `Controller_DirectionWithoutHit_IsUp` |  | `void` | — | 115 |
| `Settings_ResolveZeroesToDefaults_KeepsZeroHit` |  | `void` | — | 122 |
| `Profiles_CoverAllSurfaceKinds` |  | `void` | — | 133 |
| `Profiles_ConcreteDustier_MetalSparks` |  | `void` | — | 160 |
| `Profiles_DustHasMaterialColorAndLivesTwoToFourSeconds` |  | `void` | — | 177 |
| `Profiles_DebrisStaysInFrame` |  | `void` | — | 210 |
| `ViewMath_DustAgeHoldsThenErodes` |  | `void` | — | 227 |
| `ViewMath_ToLinear` |  | `void` | — | 250 |
| `Scenario_HeroCatchesThreeLiveDustClouds` |  | `void` | — | 262 |
| `View_RoutesByMaterial` |  | `void` | — | 291 |
| `ViewMath_CountsAgesAndHeat` |  | `void` | — | 304 |
| `Scenario_FitsInLoop_AndBreaksEveryBlockOnce` |  | `void` | — | 319 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 405 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 413 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 417 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 421 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 426 |
| `Clear` |  | `void` | — | 431 |
| `Set` |  | `void` | `string anchorName, Vector3 position` | 447 |
| `Position` |  | `Vector3` | `string anchorName` | 452 |
| `Has` |  | `bool` | `string anchorName` | 457 |

**Propiedades:** `Added`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ps02_Escombros/Ps02_EscombrosView.cs`

**Tipos:** `class Ps02_EscombrosView`, `class Burst`, `class Ps02_EscombrosMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ps02_EscombrosViewConfig viewConfig, VisualEffect[] familyInstances` | 74 |
| `SetSources` |  | `void` | `Renderer[] sourceRenderers` | 85 |
| `InstanceOf` |  | `VisualEffect` | `SurfaceKind family` | 95 |
| `AmountFactor` | static | `float` | `float amount01, float minFactor` | 370 |
| `Count` | static | `int` | `int baseCount, float factor` | 376 |
| `Age` | static | `float` | `float elapsed, float lifeSeconds` | 382 |
| `Heat` | static | `float` | `float elapsed, float coolSeconds, float power` | 388 |
| `DustShaderAge` | static | `float` | `float life01, float holdFraction, float holdAge, float endAge` | 401 |
| `ToLinear` | static | `Color` | `Color srgb` | 419 |

**Propiedades:** `Config`, `LastBurstFamily`, `BurstCount`

## `Assets/E_VFX/Final/Config/View/Effects/Ps02_EscombrosViewConfig.cs`

**Tipos:** `class Ps02_EscombrosViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ProfileOf` |  | `Ps02_DebrisProfile` | `SurfaceKind family` | 58 |
| `FindProfile` | static | `Ps02_DebrisProfile` | `Ps02_DebrisProfile[] profiles, SurfaceKind family` | 64 |
| `TryFamilyOf` | static | `bool` | `SurfaceKind material, out SurfaceKind family` | 83 |
| `Families` | static | `SurfaceKind[]` | — | 105 |
| `CreateDefaultProfiles` | static | `Ps02_DebrisProfile[]` | — | 117 |

## `Assets/E_VFX/Final/Controller/Effects/Ps03_FuegoChispas/Ps03_FuegoChispasController.cs`

**Tipos:** `struct Ps03_FuegoChispasControllerSettings`, `class Ps03_FuegoChispasController`, `class FireState`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ps03_FuegoChispasControllerSettings` | — | 44 |
| `Resolved` |  | `Ps03_FuegoChispasControllerSettings` | — | 58 |
| `AreaFireId` | static | `int` | `int areaId` | 114 |
| `EntityFireId` | static | `int` | `EntityId id` | 120 |
| `Tick` |  | `void` | `float deltaTime` | 125 |

**Propiedades:** `Settings`, `ActiveFireCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ps03_FuegoChispasInstaller.cs`

**Tipos:** `class Ps03_FuegoChispasInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 22 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ps03_FuegoChispasPlayTests.cs`

**Tipos:** `class Ps03_FuegoChispasPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Prefab_HasFourSystemsAndLight` |  | `void` | — | 76 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 98 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 116 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 135 |
| `Emitter_ReturnsWhenNoParticles` |  | `IEnumerator` | — | 160 |
| `Pool_StealsWeakestWhenFull` |  | `IEnumerator` | — | 178 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 209 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 233 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 247 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ps03_FuegoChispasScenarioAsset.cs`

**Tipos:** `class Ps03_FuegoChispasScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 13 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ps03_FuegoChispasTests.cs`

**Tipos:** `class Ps03_FuegoChispasTests`, `class ControllerRig`, `class StationRig`, `class FlatGround`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Controller_AreaStartAndEnd_PublishOnAndOff` |  | `void` | — | 32 |
| `Controller_Ignition_UsesFlammableRadiusAndInitialIntensity` |  | `void` | — | 54 |
| `Controller_BurnProgress_IsThrottledAndFlushedInTick` |  | `void` | — | 67 |
| `Controller_BurnProgress_IgnoresTinyChangesAndUnknownFires` |  | `void` | — | 90 |
| `Controller_BurnedOut_TurnsOffOnce` |  | `void` | — | 106 |
| `Controller_Dispose_ReleasesDomainSubscriptions` |  | `void` | — | 119 |
| `Settings_Resolved_ReplacesInvalidValues` |  | `void` | — | 133 |
| `Scenario_FitsInLoop` |  | `void` | — | 146 |
| `Scenario_WithRealModels_LightsAreaAndTurnsItOff` |  | `void` | — | 157 |
| `Selection_WeakestPrefersExtinguished` |  | `void` | — | 182 |
| `Selection_TwentyFires_KeepTwelveStrongest` |  | `void` | — | 199 |
| `Flicker_StaysInRange_AndVariesTenToFortyPercent` |  | `void` | — | 235 |
| `Step` |  | `void` | `float dt` | 279 |
| `Dispose` |  | `void` | — | 285 |
| `Run` |  | `void` | `IShowcaseScenario scenario, float until, float dt = 1f / 30f` | 344 |
| `Dispose` |  | `void` | — | 361 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 402 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 407 |
| `Add` |  | `void` | `string name, Vector3 position` | 426 |
| `Position` |  | `Vector3` | `string anchorName` | 431 |
| `Has` |  | `bool` | `string anchorName` | 436 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 446 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 451 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 455 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 459 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 464 |
| `Clear` |  | `void` | — | 468 |

**Propiedades:** `Log`, `Domain`, `Cues`, `Clock`, `Settings`, `Controller`, `Fires`, `Log`, `Domain`, `Cues`, `Context`, `Fires`, `FireTimes`, `WindCues`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ps03_FuegoChispas/Ps03_FuegoChispasView.cs`

**Tipos:** `class Ps03_FuegoChispasView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ps03_FuegoChispasViewConfig viewConfig, FireEmitterView emitter` | 54 |
| `TryGetEmitter` |  | `bool` | `int fireId, out FireEmitterView emitter` | 61 |

**Propiedades:** `Config`, `EmitterPrefab`, `ActiveFireCount`, `EmitterCount`, `Wind`

## `Assets/E_VFX/Final/Config/View/Effects/Ps03_FuegoChispasViewConfig.cs`

**Tipos:** `class Ps03_FuegoChispasViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RadiusFactor` |  | `float` | `float radius` | 70 |
| `EmissionScale` |  | `float` | `float intensity01` | 78 |
| `SizeScale` |  | `float` | `float intensity01` | 84 |
| `Flicker` |  | `float` | `float time, float seed` | 90 |
| `FlickerAt` | static | `float` | `float time, float seed, float amplitude01, float frequency` | 99 |

## `Assets/E_VFX/Final/Controller/Effects/Ps04_SalpicaduraSangre/Ps04_SalpicaduraSangreController.cs`

**Tipos:** `struct Ps04_SalpicaduraSangreControllerSettings`, `class Ps04_SalpicaduraSangreController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `Ps04_SalpicaduraSangreControllerSettings` | — | 29 |
| `Resolved` |  | `Ps04_SalpicaduraSangreControllerSettings` | — | 40 |
| `Bleeds` | static | `bool` | `EntityKind kind` | 83 |
| `Splashes` | static | `bool` | `DamageKind kind` | 89 |
| `AmountFor` | static | `float` | `float damage, in Ps04_SalpicaduraSangreControllerSettings settings` | 95 |

**Propiedades:** `Settings`, `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/Ps04_SalpicaduraSangreInstaller.cs`

**Tipos:** `class Ps04_SalpicaduraSangreInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/Ps04_SalpicaduraSangrePlayTests.cs`

**Tipos:** `class Ps04_SalpicaduraSangrePlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 38 |
| `TearDown` |  | `void` | — | 68 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 75 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 87 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 101 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 142 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 160 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 176 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Ps04_SalpicaduraSangreScenarioAsset.cs`

**Tipos:** `class Ps04_SalpicaduraSangreScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 13 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/Ps04_SalpicaduraSangreTests.cs`

**Tipos:** `class Ps04_SalpicaduraSangreTests`, `class UnityChecks`, `class FakeAnchors`, `class FakeWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 35 |
| `Controller_AmountFromDamage` |  | `void` | `float damage, float expected` | 50 |
| `Controller_BleedingTargets_Publish` |  | `void` | `EntityKind kind` | 64 |
| `Controller_NonBleedingTargets_AreIgnored` |  | `void` | `EntityKind kind` | 78 |
| `Controller_FireAndFall_DoNotSplash` |  | `void` | `DamageKind kind` | 90 |
| `Controller_CueCarriesPointAndNormalizedDirection` |  | `void` | — | 101 |
| `Controller_ZeroDirection_FallsBackToForward` |  | `void` | — | 115 |
| `Controller_FleshImpactWithoutEntity_Publishes` |  | `void` | — | 126 |
| `Controller_FleshImpactWithEntity_IsNotDuplicated` |  | `void` | — | 138 |
| `Controller_NonFleshImpact_IsIgnored` |  | `void` | — | 149 |
| `Controller_InvalidSettings_AreResolved` |  | `void` | — | 160 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 169 |
| `Plan_VelocityBoxIsCenteredOnTheDirection` |  | `void` | `float x, float y, float z` | 186 |
| `Plan_EmitterSitsOnTheGroundBelowTheCue` |  | `void` | — | 200 |
| `Plan_CueBelowGround_ClampsHeightToZero` |  | `void` | — | 211 |
| `Plan_StainsLandAheadInTheDirection` |  | `void` | — | 219 |
| `Plan_StainDelayIsTheMeanFlightTime` |  | `void` | — | 235 |
| `Plan_StainDelayIsClampedToTheConfiguredRange` |  | `void` | — | 244 |
| `Plan_FinishesAfterTheStainsFade` |  | `void` | — | 255 |
| `Plan_AmountOneDoublesTheBloodOfAmountPointThree` |  | `void` | — | 264 |
| `Plan_ZeroDirection_GoesTowardsTheBack` |  | `void` | — | 275 |
| `Plan_GravityPointsDown` |  | `void` | — | 283 |
| `Plan_FlightTime` |  | `void` | `float height, float vy, float g, float expected` | 293 |
| `Scenario_LastCueFitsInTheLoop` |  | `void` | — | 301 |
| `Scenario_WithVitals_ProducesTwoSplattersWithTheirAmounts` |  | `void` | — | 312 |
| `Graph_HasThreeSystems` |  | `void` | — | 342 |
| `Graph_UsesOwnShaderGraph` |  | `void` | — | 350 |
| `Shader_HasVectorOpsAndSubgraphButNoTrigonometry` |  | `void` | — | 358 |
| `Probe` | static | `void` | — | 416 |
| `HasThreeSystems` | static | `void` | — | 425 |
| `UsesOwnShaderGraph` | static | `void` | — | 439 |
| `ShaderChecks` | static | `void` | — | 450 |
| `Set` |  | `void` | `string name, Vector3 position` | 474 |
| `Position` |  | `Vector3` | `string anchorName` | 479 |
| `Has` |  | `bool` | `string anchorName` | 484 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 494 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 500 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 504 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 508 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 513 |
| `Clear` |  | `void` | — | 517 |

**Propiedades:** `Center`, `Forward`, `Added`

## `Assets/E_VFX/Final/View/Effects/Ps04_SalpicaduraSangre/Ps04_SalpicaduraSangreView.cs`

**Tipos:** `class Ps04_SalpicaduraSangreView`, `struct Ps04_SplatterPlan`, `class Ps04_SalpicaduraSangrePlan`, `struct Tuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ps04_SalpicaduraSangreViewConfig viewConfig, Ps04_SalpicaduraSangreVie` | 125 |
| `Tuning` | static | `Ps04_SalpicaduraSangrePlan.Tuning` | `Ps04_SalpicaduraSangreViewConfig source` | 278 |
| `Play` |  | `void` | `in Ps04_SplatterPlan plan, Ps04_SalpicaduraSangreViewConfig viewConfig` | 303 |
| `OnRent` |  | `void` | — | 397 |
| `OnReturn` |  | `void` | — | 422 |
| `CreateDefault` | static | `Tuning` | — | 528 |
| `SafeDirection` | static | `Vector3` | `Vector3 direction` | 552 |
| `CountFor` | static | `int` | `int min, int max, float amount01` | 565 |
| `FlightTime` | static | `float` | `float height, float vy, float gravity` | 572 |
| `Compute` | static | `Ps04_SplatterPlan` | `Vector3 position, Vector3 direction, float amount01, float groundHeigh` | 584 |

**Propiedades:** `IsDirector`, `IsEmitter`, `Effect`, `IsPlaying`, `ActiveEmitters`, `LastEmitter`, `IsSplashPending`, `LastPlan`, `Config`, `IsFinished`

## `Assets/E_VFX/Final/Config/View/Effects/Ps04_SalpicaduraSangreViewConfig.cs`

**Tipos:** `enum Ps04_GroundHeightMode`, `class Ps04_SalpicaduraSangreViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetToDefaults` |  | `void` | — | 82 |

## `Assets/E_VFX/Final/View/Effects/ShTr01_VegetacionViento/PusherMover.cs`

**Tipos:** `class PusherMover`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShTr01_VegetacionVientoViewConfig viewConfig` | 25 |
| `Step` |  | `void` | `float loopTime` | 57 |

**Propiedades:** `Progress`

## `Assets/E_VFX/Final/Settings/QualityPresets.cs`

**Tipos:** `class QualityPresets`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Apply` | static | `void` | `QualityProfile profile, SettingsData data` | 11 |

## `Assets/E_VFX/Final/Settings/Performance/QualityQuotaTable.cs`

**Tipos:** `class QualityQuotaTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `For` | static | `QualityQuotas` | `QualityProfile profile` | 54 |
| `Resolve` | static | `QualityQuotas` | `QualityProfile effective, PerformanceSettingsData player` | 72 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Performance/QualityQuotaTableTests.cs`

**Tipos:** `class QualityQuotaTableTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Table_HasThePlanNumbers` |  | `void` | — | 17 |
| `Table_IsMonotonic_LowToHigh` |  | `void` | — | 34 |
| `Auto_IsTreatedAsHigh_LikeQualityPresets` |  | `void` | — | 47 |
| `Resolve_WithWp14Presets_GivesThePlanCaps` |  | `void` | `QualityProfile profile` | 55 |
| `Resolve_PlayerCanOnlyLower` |  | `void` | — | 65 |
| `Resolve_NullOrNaN_AreSafe` |  | `void` | — | 78 |
| `Scaled_AppliesStep_AndInfiniteWindGetsTheCap` |  | `void` | — | 86 |
| `Ladder_IsMonotonicallyCheaper` |  | `void` | — | 100 |
| `JsonView_MatchesTable` |  | `void` | — | 119 |

## `Assets/E_VFX/Final/Settings/Performance/QualityQuotas.cs`

**Tipos:** `struct QualityQuotas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Scaled` |  | `QualityQuotas` | `in DegradationStep step` | 39 |
| `Min` |  | `QualityQuotas` | `in QualityQuotas other` | 54 |
| `Admits` |  | `bool` | `in QuotaUsage usage` | 67 |
| `Equals` |  | `bool` | `QualityQuotas other` | 73 |
| `Equals` |  | `bool` | `object obj` | 80 |
| `GetHashCode` |  | `int` | — | 82 |
| `ToString` |  | `string` | — | 95 |

## `Assets/E_VFX/Final/Settings/Performance/QuotaUsage.cs`

**Tipos:** `struct QuotaUsage`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Max` |  | `QuotaUsage` | `in QuotaUsage other` | 24 |
| `WorstRatio` |  | `float` | `in QualityQuotas quotas` | 37 |
| `ToString` |  | `string` | — | 45 |

## `Assets/E_VFX/Final/Tests/EditMode/Core/RandomTests.cs`

**Tipos:** `class RandomTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SameSeed_ProducesSameSequence` |  | `void` | `int seed` | 16 |
| `KnownSeed_ProducesTheRecordedSequence` |  | `void` | — | 30 |
| `NeighbourSeeds_ProduceDifferentSequences` |  | `void` | — | 49 |
| `Seed_ReturnsTheConstructorSeed` |  | `void` | `int seed` | 68 |
| `ZeroSeed_IsNotDegenerate` |  | `void` | — | 74 |
| `Value01_StaysInHalfOpenUnitInterval` |  | `void` | — | 87 |
| `RangeFloat_StaysWithinInclusiveBounds` |  | `void` | `float min, float max` | 101 |
| `RangeFloat_EqualBounds_ReturnsThatValue` |  | `void` | — | 114 |
| `RangeInt_StaysWithinBounds_AndHitsEveryValue` |  | `void` | — | 120 |
| `RangeInt_EmptyOrInvertedRange_ReturnsMin` |  | `void` | `int min, int max` | 139 |
| `RangeInt_FullIntRange_DoesNotOverflow` |  | `void` | — | 145 |
| `Value01_IsRoughlyUniform` |  | `void` | — | 162 |

## `Assets/E_VFX/Final/Tests/EditMode/Cursada/ReemplazosPropiosTests.cs`

**Tipos:** `class ReemplazosPropiosTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Catalogo_TieneNueveArchivosConGuidYHashUnicos` |  | `void` | — | 33 |
| `Generadores_SonDeterministasYNoSonLosOriginales` |  | `void` | — | 50 |
| `Generadores_TienenLasDimensionesDelOriginal` |  | `void` | — | 62 |
| `Generadores_Png_TienenAlfaRazonable` |  | `void` | — | 84 |
| `Generadores_Niebla_EsGrisParejaYRepite` |  | `void` | — | 96 |
| `Cupula_EsUnHemisferioDeRadioUnoConNormalesAfuera` |  | `void` | — | 128 |
| `Cupula_FbxAscii_TieneLasSeccionesQueUnityNecesita` |  | `void` | — | 135 |
| `Aplicar_EscribeNueveArchivosYUnaSegundaCorridaNoCambiaNada` |  | `void` | — | 147 |
| `Aplicar_SoloInforma_CuandoEscribirEsFalso` |  | `void` | — | 173 |
| `Aplicar_RepisaUnArchivoModificadoSinTocarLosDemas` |  | `void` | — | 192 |
| `Aplicar_SinMeta_NoEscribeNada` |  | `void` | — | 211 |
| `Aplicar_ConGuidDistinto_NoEscribeEseArchivo` |  | `void` | — | 235 |
| `Disco_LosNueveArchivosTienenElGuidDeW28YYaNoSonLosOriginales` |  | `void` | — | 257 |
| `Disco_ElContenidoEsElQueGeneraElCodigo` |  | `void` | — | 270 |
| `Disco_AlfaYDimensionesDeLosPng` |  | `void` | — | 291 |
| `Disco_LaCupulaConservaElTamanoConElScaleDelMeta` |  | `void` | — | 304 |

## `Assets/E_VFX/Final/Bridge/Identity/ReferenceKeyComparer.cs`

**Tipos:** `class ReferenceKeyComparer`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Equals` |  | `bool` | `T x, T y` | 13 |
| `GetHashCode` |  | `int` | `T obj` | 18 |

## `Assets/E_VFX/Final/Tests/EditMode/Rendering/RendererDataTests.cs`

**Tipos:** `class RendererDataTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 33 |
| `TearDown` |  | `void` | — | 40 |
| `Build_FeaturesInContractOrder` |  | `void` | — | 57 |
| `Build_RendererSettings` |  | `void` | — | 75 |
| `Build_TwiceDoesNotDuplicate_AndKeepsGuidAndSubAssets` |  | `void` | — | 95 |
| `Build_MissingMaterials_FeaturesCreatedButInactive` |  | `void` | — | 121 |
| `Build_WithMaterials_FeaturesActiveAndWired` |  | `void` | — | 140 |
| `Patcher_AddsRendererAtIndex2_KeepsIndices0And1_Idempotent` |  | `void` | — | 179 |
| `Patcher_RealAsset_HasRendererAtIndex2` |  | `void` | — | 218 |
| `Patcher_IndexDependsOnListLength_NotOnAFixedNumber` |  | `void` | — | 240 |
| `Patcher_RefusesAnotherRendererWithTheSameName_AndLeavesTheAssetAsIs` |  | `void` | — | 261 |
| `Patcher_RealAssets_ProfileDetected` |  | `void` | — | 279 |
| `LayerMaskOf_MapsCategoriesToBits8To13` |  | `void` | — | 293 |
| `AllCategoriesMask_IsBits8To13` |  | `void` | — | 306 |
| `ActiveTargetsFor_ThisOrPreviousFrameOnly_AndSumsWithinFrame` |  | `void` | — | 319 |
| `Feature_NoPassesWhenIdle` |  | `void` | — | 347 |
| `RadiusToUv_IsConstantFractionOfScreenHeight` |  | `void` | — | 371 |
| `ComputeMaskSize_CapsHeightKeepingAspect` |  | `void` | — | 386 |
| `FrameData_SanitizedFillsDefaults` |  | `void` | — | 398 |

## `Assets/E_VFX/Final/Rendering/RendererIndexResolver.cs`

**Tipos:** `class RendererIndexResolver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Find` | static | `RendererLookup` | `IReadOnlyList<string> rendererNames, string rendererName` | 22 |
| `Find` | static | `RendererLookup` | `UniversalRenderPipelineAsset asset, string rendererName` | 53 |
| `FindInActivePipeline` | static | `RendererLookup` | `string rendererName` | 59 |
| `ResolveEffectsRenderer` | static | `int` | — | 68 |
| `ResolveOrDefault` | static | `int` | `string rendererName, int fallback` | 74 |
| `RendererNames` | static | `string[]` | `UniversalRenderPipelineAsset asset` | 84 |

## `Assets/E_VFX/Final/Tests/EditMode/Rendering/RendererIndexResolverTests.cs`

**Tipos:** `class RendererIndexResolverTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TearDown` |  | `void` | — | 27 |
| `Find_ReturnsThePositionOfTheName` |  | `void` | — | 43 |
| `Find_FollowsTheNameWhereverItIs` |  | `void` | — | 54 |
| `Find_IsOrdinalAndExact` |  | `void` | — | 64 |
| `Find_SkipsEmptyEntries` |  | `void` | — | 72 |
| `Find_NotFound` |  | `void` | — | 81 |
| `Find_DuplicatedName_IsAmbiguous` |  | `void` | — | 92 |
| `Find_NullOrEmptyInputs` |  | `void` | — | 103 |
| `Find_OnAsset_ResolvesByName_AndFollowsReordering` |  | `void` | — | 116 |
| `Find_OnAsset_EmptySlotIsNull` |  | `void` | — | 134 |
| `PatcherRendererIndex_IsTheResolverOfTheActiveAsset` |  | `void` | — | 147 |
| `EffectsRendererName_MatchesRendererAssetFile` |  | `void` | — | 156 |
| `Profile_StrategicPoint_TargetsBothQualityAssets` |  | `void` | — | 163 |
| `Profile_Fase1_KeepsTheOriginalAsset` |  | `void` | — | 177 |
| `Profile_Detect_ByExistingAssets` |  | `void` | — | 188 |
| `Profile_IsImmutableAndValidated` |  | `void` | — | 205 |
| `Profile_DetectedInThisProject_MatchesItsAssets` |  | `void` | — | 225 |

## `Assets/E_VFX/Final/Rendering/RendererLookup.cs`

**Tipos:** `struct RendererLookup`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IndexOr` |  | `int` | `int fallback` | 34 |
| `ToString` |  | `string` | — | 39 |

**Propiedades:** `Index`, `Matches`, `Count`, `IsUnique`

## `Assets/E_VFX/Final/Bridge/Impacts/ResolvedImpact.cs`

**Tipos:** `struct ResolvedImpact`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToBulletHit` |  | `BulletHit` | `Vector3 normal, EntityId target, Vector3 direction, float damage` | 32 |

## `Assets/E_VFX/Final/Model/Mirror/ResyncPolicy.cs`

**Tipos:** `class ResyncPolicy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsHard` | static | `bool` | `ResyncReason reason` | 15 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Base/ScenarioAsset.cs`

**Tipos:** `class ScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `abstract IShowcaseScenario` | — | 16 |

## `Assets/E_VFX/Final/Showcase/Scenarios/Base/ScenarioContext.cs`

**Tipos:** `class ScenarioContext`

**Propiedades:** `Domain`, `Clock`, `Scheduler`, `Random`, `Anchors`, `World`, `LoopSeconds`

## `Assets/E_VFX/Final/Composition/SceneCompositionRoot.cs`

**Tipos:** `class SceneCompositionRoot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `InstallerAsset[] installers, ViewScope viewScope, PortsProviderBehavio` | 107 |
| `Build` |  | `void` | — | 120 |
| `Teardown` |  | `void` | — | 155 |
| `Rebuild` |  | `void` | — | 160 |
| `Tick` |  | `void` | `float deltaTime` | 166 |
| `SetCameras` |  | `void` | `IReadOnlyList<Camera> cameras` | 178 |

**Propiedades:** `Scope`, `IsBuilt`, `Cameras`, `Pools`, `Registry`, `ViewScope`, `Seed`, `AutoBuild`, `AutoTick`

## `Assets/E_VFX/Final/Bridge/Levels/ScenePlan.cs`

**Tipos:** `class ScenePlan`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CompanionOf` | static | `string` | `string code` | 53 |
| `KindOf` | static | `SceneKind` | `string sceneName` | 76 |
| `Installs` | static | `bool` | `SceneKind scene, in LevelEffectRow row` | 88 |
| `CodesFor` | static | `List<string>` | `SceneKind scene` | 105 |
| `IsTargeted` | static | `bool` | `string code` | 122 |
| `TrySlug` | static | `bool` | `string code, out string slug` | 128 |
| `InstallerAssetName` | static | `string` | `string code` | 140 |
| `ViewPrefabNames` | static | `string[]` | `string code` | 149 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/ScenePlanTests.cs`

**Tipos:** `class ScenePlanTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `KindOf_MapsTheMainScenes` |  | `void` | `string scene, SceneKind expected` | 20 |
| `Operacion_InstallsEverythingThatIsOnInGame` |  | `void` | — | 26 |
| `Gameplay_IsTheGenericLayer_WithoutForestOnlyEffects` |  | `void` | — | 35 |
| `Tutorial_IsImpactsExplosionsOutline_AndTheLogrosOfItsSeeds` |  | `void` | — | 43 |
| `Slugs_MatchTheRoster_AndGiveAssetNames` |  | `void` | — | 53 |
| `Targeted_AreTheThreeMaterialEffects_AndTheEmbersThatRideOnThem` |  | `void` | — | 66 |

## `Assets/E_VFX/Final/Core/Time/Scheduler.cs`

**Tipos:** `class Scheduler`, `class Call`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `After` |  | `IScheduledCall` | `float seconds, Action action` | 46 |
| `Every` |  | `IScheduledCall` | `float intervalSeconds, Action action` | 51 |
| `CancelAll` |  | `void` | — | 62 |
| `Tick` |  | `void` | `float deltaTime` | 73 |
| `Cancel` |  | `void` | — | 243 |

**Propiedades:** `PendingCount`, `IsPending`

## `Assets/E_VFX/Final/Tests/EditMode/Core/SchedulerTests.cs`

**Tipos:** `class SchedulerTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 21 |
| `After_RunsOnceWhenDue_NotBefore` |  | `void` | — | 29 |
| `Tick_RunsDueActionsInDueOrder_TiesInSchedulingOrder` |  | `void` | — | 47 |
| `Every_FirstRunIsAfterOneInterval_ThenRepeatsWithoutDrift` |  | `void` | — | 61 |
| `Cancel_PreventsExecution_AndIsIdempotent` |  | `void` | — | 79 |
| `Every_CancelledFromItsOwnAction_StopsRepeating` |  | `void` | — | 94 |
| `CancelAll_CancelsEverythingPending` |  | `void` | — | 118 |
| `CancelAll_FromInsideAnAction_StopsTheRestOfTheTick` |  | `void` | — | 135 |
| `ActionCancellingAnotherDueInTheSameTick_PreventsIt` |  | `void` | — | 151 |
| `ActionSchedulingAnother_DoesNotRunItInTheSameTick` |  | `void` | — | 168 |
| `ActionSchedulingAnother_OverdueByMoreThanOneFrame_CatchesUpInTheSameTick` |  | `void` | — | 185 |
| `Every_AfterALongFrame_LagsAtMostOneFrame` |  | `void` | — | 198 |
| `NestedScheduling_UsesTheRunningActionDueTimeAsBase` |  | `void` | — | 211 |
| `ExceptionInAnAction_IsLoggedAndTheOthersStillRun` |  | `void` | — | 224 |
| `After_NegativeDelay_IsTreatedAsZero` |  | `void` | — | 239 |
| `InvalidArguments_Throw` |  | `void` | — | 250 |
| `Tick_CapsExecutionsPerTick_AndLogsAnError` |  | `void` | — | 262 |
| `ManualClock_AdvancesTimeDeltaAndFrame_AndResets` |  | `void` | — | 276 |
| `ManualClock_LongRun_DoesNotAccumulateRoundingError` |  | `void` | — | 300 |

## `Assets/E_VFX/Final/Composition/Scope.cs`

**Tipos:** `class Scope`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` |  | `void` | `float deltaTime` | 88 |
| `Dispose` |  | `void` | — | 111 |

**Propiedades:** `Domain`, `Cues`, `DomainDiagnostics`, `CueDiagnostics`, `Clock`, `Scheduler`, `Random`, `Log`, `Seed`, `InstalledKeys`, `OwnedCount`, `TickableCount`, `IsDisposed`

## `Assets/E_VFX/Final/Composition/ScopeBuilder.cs`

**Tipos:** `class ScopeBuilder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `Scope` | `IReadOnlyList<InstallerAsset> installers, PortsProviderBehaviour ports` | 31 |
| `Build` | static | `Scope` | `IReadOnlyList<InstallerAsset> installers, IPortSource ports, int seed,` | 37 |
| `Build` | static | `Scope` | `IReadOnlyList<IInstaller> installers, IPortSource ports, int seed, ILo` | 64 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Gate/ScopeBuilderGateTests.cs`

**Tipos:** `class ScopeBuilderGateTests`, `class RecordingInstaller`, `class MapTuning`, `class CountingObserver`, `class FakePorts`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 22 |
| `WithoutTuning_EffectInstallers_GetTheSceneBusItself` |  | `void` | — | 28 |
| `WithTuning_EachEffectInstaller_GetsAGateWithItsCode` |  | `void` | — | 39 |
| `WithTuning_ModelAndServiceInstallers_AreNotGated` |  | `void` | — | 59 |
| `DisabledEffect_PublishesNothing_OthersStillDo` |  | `void` | — | 72 |
| `ScalersAndObserver_AreTakenFromTheScope` |  | `void` | — | 89 |
| `GatedContext_DelegatesEverythingElse` |  | `void` | — | 114 |
| `Install` |  | `void` | `IInstallContext context` | 164 |
| `IsEnabled` |  | `bool` | `string effectCode` | 181 |
| `Intensity` |  | `float` | `string effectCode` | 183 |
| `OnCuePassed` |  | `void` | `string effectCode, Type cueType` | 191 |
| `OnCueBlocked` |  | `void` | `string effectCode, Type cueType` | 193 |
| `Register` |  | `void` | `IPortRegistry registry` | 205 |

**Propiedades:** `Key`, `Order`, `EffectCode`, `SeenCues`, `SeenDomain`

## `Assets/E_VFX/Final/Tests/EditMode/Composition/ScopeBuilderTests.cs`

**Tipos:** `class ScopeBuilderTests`, `class FakeInstaller`, `class FakePorts`, `class FlatGround`, `class Disposable`, `class Throwing`, `class Tickable`, `struct FakeCue`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 24 |
| `Build_RunsInstallersByOrder_ThenByKey` |  | `void` | — | 43 |
| `Build_KeyOrderIsOrdinal` |  | `void` | — | 57 |
| `Build_SameInstallerTwice_RunsOnce_Silently` |  | `void` | — | 67 |
| `Build_TwoInstallersWithTheSameKey_FirstInTheListWins_AndWarns` |  | `void` | — | 78 |
| `Build_NullInstaller_IsSkippedWithAWarning` |  | `void` | — | 92 |
| `Build_EmptyKey_Throws` |  | `void` | — | 101 |
| `TryMarkInstalled_IsIdempotent_AcrossInstallers` |  | `void` | — | 107 |
| `Port_Missing_BuildThrows_NamesThePort_AndDisposesWhatWasBuilt` |  | `void` | — | 127 |
| `Port_Present_IsResolved_ByItsExactType` |  | `void` | — | 142 |
| `PortRegistry_SameTypeTwice_Throws` |  | `void` | — | 158 |
| `Dispose_ReleasesOwnedInReverseOrder` |  | `void` | — | 174 |
| `Dispose_IsIdempotent` |  | `void` | — | 192 |
| `Dispose_AnExceptionIsLogged_AndTheRestAreStillReleased` |  | `void` | — | 205 |
| `Dispose_ReleasesControllersSubscriptions_AndWarnsAboutLeaks` |  | `void` | — | 223 |
| `Own_AfterDispose_Throws` |  | `void` | — | 239 |
| `InstallerThatThrows_IsWrapped_AndTheScopeIsReleased` |  | `void` | — | 249 |
| `Tick_AdvancesClock_ThenScheduler_ThenTickablesInOrder` |  | `void` | — | 263 |
| `Tick_ATickableThatThrows_IsLogged_AndTheOthersRun` |  | `void` | — | 289 |
| `Tick_InvalidDelta_IsTakenAsZero_WithOneWarning` |  | `void` | — | 305 |
| `Tick_AfterDispose_Throws` |  | `void` | — | 318 |
| `Dispose_CancelsScheduledCalls` |  | `void` | — | 327 |
| `Random_IsDeterministicBySeed` |  | `void` | — | 341 |
| `Context_ExposesTheScopeServices` |  | `void` | — | 353 |
| `Build_NullList_GivesAnEmptyScope` |  | `void` | — | 367 |
| `Install` |  | `void` | `IInstallContext context` | 400 |
| `Register` |  | `void` | `IPortRegistry registry` | 417 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 425 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 430 |
| `Dispose` |  | `void` | — | 451 |
| `Dispose` |  | `void` | — | 460 |
| `Tick` |  | `void` | `float deltaTime` | 475 |

**Propiedades:** `Key`, `Order`, `Runs`, `Count`, `Disposed`

## `Assets/E_VFX/Final/Composition/Installers/Game/ScoreInstaller.cs`

**Tipos:** `class ScoreInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 39 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Game/ScoreModel.cs`

**Tipos:** `class ScoreModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 48 |

**Propiedades:** `Settings`, `Total`

## `Assets/E_VFX/Final/Composition/Installers/Game/ScoreModelInstaller.cs`

**Tipos:** `class ScoreModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/ScoreModelTests.cs`

**Tipos:** `class ScoreModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 19 |
| `TearDown` |  | `void` | — | 27 |
| `KillsAndObjectives_AddUp` |  | `void` | — | 41 |
| `ResyncKeepsTheScore_UnlessResetOnResync` |  | `void` | — | 56 |
| `Settings_ZeroFallsBackToDefaults` |  | `void` | — | 74 |
| `Dispose_Unsubscribes` |  | `void` | — | 84 |

## `Assets/E_VFX/Final/Model/Game/ScoreSettings.cs`

**Tipos:** `struct ScoreSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ScoreSettings` | — | 34 |
| `Resolved` |  | `ScoreSettings` | — | 46 |

## `Assets/E_VFX/Final/Tests/EditMode/Catalog/SeedTests.cs`

**Tipos:** `class SeedTests`, `struct PlanRow`, `class ChecksDto`, `class StationDto`, `class CaptureDto`, `class SeedDto`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LoadSeeds` |  | `void` | — | 213 |
| `Seeds_AreTwentyNineAndReadable` |  | `void` | — | 337 |
| `Seeds_HaveUniqueCodesAndNumbersFromThePlan` |  | `void` | — | 366 |
| `Seeds_MatchThePlanTable` |  | `void` | — | 419 |
| `Seeds_TextsFitTheFicha` |  | `void` | — | 451 |
| `Seeds_CaptureMomentIsInsideTheLoop` |  | `void` | — | 479 |
| `Seeds_GraphPathsAreWellFormed` |  | `void` | — | 507 |
| `Seeds_ComposesReferenceExistingAtomicEffects` |  | `void` | — | 603 |
| `Seeds_ListenedCuesExist` |  | `void` | — | 661 |
| `Seeds_StationsFollowTheGridWithoutCollisions` |  | `void` | — | 696 |
| `Seeds_ChecksFollowTheRules` |  | `void` | — | 796 |
| `Seeds_FulfilTheConsignaMatrix` |  | `void` | — | 851 |
| `FichaText_HasTenCheckLabelsInTheSheetOrder` |  | `void` | — | 935 |
| `FichaText_LabelsEveryMethodAndDriver` |  | `void` | — | 954 |
| `FichaText_WordCountSplitsOnBlanks` |  | `void` | — | 973 |
| `ConsignaChecks_GetAndSetFollowTheSheetOrder` |  | `void` | — | 984 |
| `EffectCatalog_FindsByCode` |  | `void` | — | 1013 |

**Propiedades:** `Prefix`, `IsCompound`

## `Assets/E_VFX/Final/Bridge/Phases/SegmentMapper.cs`

**Tipos:** `class SegmentMapper`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryFromScene` | static | `bool` | `string sceneName, out LevelTheme theme` | 18 |
| `TryTrackForScene` | static | `bool` | `string sceneName, out MissionTrack track` | 48 |
| `FromOperationPhase` | static | `LevelTheme` | `int rawPhase` | 78 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/SegmentMapperTests.cs`

**Tipos:** `class SegmentMapperTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SectorScenes_MapToTheirSegment` |  | `void` | `string scene, LevelTheme expected` | 17 |
| `OtherScenes_HaveNoSegment` |  | `void` | `string scene` | 27 |
| `PlayableScenes_MapToTheirTrack_SectorsDoNot` |  | `void` | — | 33 |
| `OperationPhases_FollowAnnexB` |  | `void` | — | 46 |

## `Assets/E_VFX/Final/Bridge/Levels/SegmentMasks.cs`

**Tipos:** `class SegmentMasks`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FromTheme` | static | `SegmentMask` | `LevelTheme theme` | 16 |
| `FromSectorScene` | static | `SegmentMask` | `string sceneName` | 28 |
| `Contains` | static | `bool` | `SegmentMask mask, SegmentMask segment` | 40 |
| `Names` | static | `List<string>` | `SegmentMask mask` | 46 |
| `TryParse` | static | `bool` | `string name, out SegmentMask segment` | 68 |

## `Assets/E_VFX/Final/Model/Mirror/SegmentProfile.cs`

**Tipos:** `struct SegmentProfile`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resolved` |  | `SegmentProfile` | — | 43 |

## `Assets/E_VFX/Final/Settings/SettingsCueScalers.cs`

**Tipos:** `class SettingsCueScalers`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` | static | `CueScalerTable` | — | 19 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/SettingsCueScalersTests.cs`

**Tipos:** `class SettingsCueScalersTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EveryCueType_HasAScalerOrAReleaseOrIsListedAsNotScaled` |  | `void` | — | 28 |
| `NotScaledList_HasOnlyRealCueTypes_AndNoneIsAlsoInTheTable` |  | `void` | — | 45 |
| `TableCoversManyTypes` |  | `void` | — | 59 |
| `ScaledFields01_AreMultipliedAndClamped_OthersKept` |  | `void` | — | 67 |
| `RadiiAndScales_AreMultipliedWithoutAnyCap` |  | `void` | — | 84 |
| `Sounds_AreScaledByEffectIntensity_AndKeepIdAndPitch` |  | `void` | — | 100 |
| `Releases_AreRecognised_AndOnlyThose` |  | `void` | — | 111 |
| `ScalingZeroNeverProducesNaN` |  | `void` | — | 128 |
| `SetUp` |  | `void` | — | 145 |
| `Gate_EffectOff_NoCues_ButLoopCloseStillPasses` |  | `void` | — | 158 |
| `Gate_IntensityScalesTheCue_AndChangesApplyFromTheNextCue` |  | `void` | — | 172 |
| `Gate_IntensityZeroIsOff` |  | `void` | — | 190 |
| `Gate_Only_TheSwitchedOffEffectIsSilenced` |  | `void` | — | 199 |
| `Gate_ReduceFlashes_CapsTheScaledCue` |  | `void` | — | 212 |
| `Gate_ServiceTable_DoesNotAllocateWhenConsulted` |  | `void` | — | 226 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/SettingsDataTests.cs`

**Tipos:** `class SettingsDataTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Defaults_Have39EffectsEnabledAt100Percent_InRosterOrder` |  | `void` | — | 15 |
| `Defaults_AreAlreadyValid` |  | `void` | — | 31 |
| `Defaults_HaveSixOutlineCategories_NoneExcluded_WithDistinctColors` |  | `void` | — | 37 |
| `Palettes_GiveSixDistinctColorsEach` |  | `void` | — | 52 |
| `QualityPresets_AreMonotonic_LowToHigh` |  | `void` | — | 69 |
| `Sanitize_ClampsEveryRange` |  | `void` | — | 87 |
| `Sanitize_ReplacesNaNAndInfinityWithDefaults` |  | `void` | — | 119 |
| `Sanitize_DropsUnknownAndDuplicateEffects_AddsMissing_RestoresOrder` |  | `void` | — | 138 |
| `Sanitize_FixesNullBranchesAndUndefinedEnums` |  | `void` | — | 161 |
| `Sanitize_OutlineCategories_DropNoneUnknownAndDuplicates` |  | `void` | — | 182 |
| `Sanitize_LimitsAchievementMaskToExistingAchievements` |  | `void` | — | 199 |
| `Sanitize_Null_Throws` |  | `void` | — | 211 |
| `Sanitize_IsIdempotent` |  | `void` | — | 217 |

## `Assets/E_VFX/Final/Settings/SettingsDefaults.cs`

**Tipos:** `class SettingsDefaults`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `SettingsData` | — | 23 |
| `NewEffect` | static | `EffectSettingData` | `string code` | 40 |
| `NewCategory` | static | `OutlineCategorySettingData` | `OutlineCategory category` | 45 |
| `PaletteColor` | static | `Color` | `OutlinePalette palette, OutlineCategory category` | 57 |

**Propiedades:** `AchievementCount`

## `Assets/E_VFX/Final/Settings/SettingsJson.cs`

**Tipos:** `class SettingsJson`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Write` | static | `string` | `SettingsData d` | 19 |
| `TryRead` | static | `bool` | `string text, out SettingsData data, out int ignoredFields, out string ` | 91 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/SettingsJsonTests.cs`

**Tipos:** `class SettingsJsonTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RoundTrip_PreservesEverything` |  | `void` | — | 43 |
| `Write_IsInvariantCultureText_WithEnumNames` |  | `void` | — | 66 |
| `Write_NeverEmitsNaNOrInfinity` |  | `void` | — | 78 |
| `TryRead_RejectsWhatIsNotAJsonObject` |  | `void` | `string text` | 107 |
| `TryRead_TruncatedRealFile_Fails` |  | `void` | — | 115 |
| `TryRead_DeepNesting_FailsWithoutOverflow` |  | `void` | — | 125 |
| `TryRead_WrongTypesAndUnknownEnums_AreIgnoredAndCounted` |  | `void` | — | 134 |
| `TryRead_MissingVersion_IsZero_AndNegativeOrFractionalVersionsAreHandled` |  | `void` | — | 161 |
| `TryRead_AcceptsBomAndEscapes` |  | `void` | — | 175 |
| `TryRead_OutlineColorWithWrongShape_IsIgnored` |  | `void` | — | 185 |

## `Assets/E_VFX/Final/Settings/SettingsMigrator.cs`

**Tipos:** `enum MigrationOutcome`, `class SettingsMigrator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Step` |  | `delegate void` | `SettingsData data` | 32 |
| `Migrate` |  | `MigrationOutcome` | `SettingsData data` | 65 |

**Propiedades:** `TargetVersion`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/SettingsMigratorTests.cs`

**Tipos:** `class SettingsMigratorTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DefaultChain_ReachesCurrentVersion` |  | `void` | — | 13 |
| `UnversionedFile_IsMigratedToCurrent_WithoutLosingData` |  | `void` | — | 20 |
| `CurrentVersion_IsLeftAlone` |  | `void` | — | 34 |
| `NewerVersion_IsReportedAndNotTouched` |  | `void` | — | 41 |
| `NegativeVersion_IsTreatedAsZero` |  | `void` | — | 53 |
| `InjectedChain_RunsEachStepOnce_InOrder_FromTheFileVersion` |  | `void` | — | 62 |
| `Constructor_RejectsNullChainOrStep` |  | `void` | — | 82 |

## `Assets/E_VFX/Final/Settings/SettingsPaths.cs`

**Tipos:** `class SettingsPaths`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FileIn` | static | `string` | `string dataFolder` | 19 |
| `DefaultFile` | static | `string` | — | 30 |
| `LooksLikeVfxProduct` | static | `bool` | `string dataFolder` | 37 |

## `Assets/E_VFX/Final/Settings/SettingsRepository.cs`

**Tipos:** `enum LoadStatus`, `class SettingsRepository`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Load` |  | `SettingsData` | `out LoadStatus status` | 56 |
| `Save` |  | `bool` | `SettingsData data` | 106 |

**Propiedades:** `LastFixCount`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/SettingsRepositoryTests.cs`

**Tipos:** `class SettingsRepositoryTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 17 |
| `NoFile_GivesFactoryDefaults_AndWritesNothing` |  | `void` | — | 24 |
| `SaveThenLoad_IsAnExactRoundTrip` |  | `void` | — | 34 |
| `Save_StampsTheCurrentVersion` |  | `void` | — | 52 |
| `BrokenFile_IsQuarantined_AndDefaultsAreUsed` |  | `void` | `string content` | 64 |
| `UnreadableFile_UsesDefaults_AndNeverOverwritesIt` |  | `void` | — | 76 |
| `OutOfRangeValues_AreRepaired_AndReported` |  | `void` | — | 90 |
| `UnversionedFile_IsMigrated` |  | `void` | — | 104 |
| `NewerVersion_ReadsWhatItCan_AndKeepsABackupBeforeBeingOverwritten` |  | `void` | — | 114 |
| `FailedWrite_ReturnsFalse_AndDoesNotThrow` |  | `void` | — | 126 |
| `Constructor_AndSave_RejectNull` |  | `void` | — | 133 |
| `TearDown` |  | `void` | — | 144 |
| `Disk_WriteCreatesFolders_ReplacesAtomically_AndLeavesNoTempFile` |  | `void` | — | 159 |
| `Disk_CorruptFile_GoesToBad_AndAnOlderBadIsReplaced` |  | `void` | — | 176 |
| `Disk_FullCycle_ThroughRepository` |  | `void` | — | 192 |
| `Disk_LockedFile_ReadReportsUnreadable_AndWriteFailsWithoutThrowing` |  | `void` | — | 207 |
| `Paths_FileIn_AndProductFolderCheck` |  | `void` | — | 224 |

## `Assets/E_VFX/Final/Settings/SettingsService.cs`

**Tipos:** `class SettingsService`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Load` | static | `SettingsService` | `SettingsRepository repository` | 57 |
| `AttachBus` |  | `void` | `ICueBus bus` | 75 |
| `IsEnabled` |  | `bool` | `string effectCode` | 83 |
| `Intensity` |  | `float` | `string effectCode` | 89 |
| `UserIntensity` |  | `float` | `string effectCode` | 111 |
| `SetEnabled` |  | `bool` | `string effectCode, bool enabled` | 116 |
| `SetIntensity` |  | `bool` | `string effectCode, float intensity` | 133 |
| `ResetEffect` |  | `bool` | `string effectCode` | 151 |
| `CursadaEnabled` |  | `bool` | `string code` | 170 |
| `SetCursadaEnabled` |  | `void` | `string code, bool enabled` | 176 |
| `ResetAllEffects` |  | `void` | — | 193 |
| `MarkUnlocked` |  | `bool` | `AchievementId id` | 225 |
| `ResetAll` |  | `void` | — | 239 |
| `SetQuality` |  | `void` | `QualityProfile profile` | 273 |
| `SetAutomaticLevel` |  | `void` | `QualityProfile level` | 289 |
| `SetRenderScale` |  | `void` | `float value` | 306 |
| `SetMasterVolume` |  | `void` | `float value` | 314 |
| `SetParticleBudget` |  | `void` | `float value` | 321 |
| `SetMaxDecals` |  | `void` | `int value` | 328 |
| `SetPrecipitationDensity` |  | `void` | `float value` | 340 |
| `SetOutlineBudget` |  | `void` | `int value` | 347 |
| `SetReduceFlashes` |  | `void` | `bool value` | 360 |
| `SetShakeScale` |  | `void` | `float value` | 382 |
| `SetOutlineEnabled` |  | `void` | `bool value` | 391 |
| `SetOutlineWidth` |  | `void` | `float value` | 402 |
| `SetOutlineThroughWalls` |  | `void` | `bool value` | 412 |
| `SetOutlineMaxDistance` |  | `void` | `float value` | 423 |
| `SetPalette` |  | `void` | `OutlinePalette palette` | 433 |
| `OutlineVisible` |  | `bool` | `OutlineCategory category` | 442 |
| `SetOutlineVisible` |  | `bool` | `OutlineCategory category, bool visible` | 447 |
| `OutlineColor` |  | `Color` | `OutlineCategory category` | 464 |
| `SetOutlineColor` |  | `bool` | `OutlineCategory category, Color color` | 474 |
| `ResetOutlineColor` |  | `bool` | `OutlineCategory category` | 493 |
| `OutlineStyle` |  | `OutlineStyleCue` | `OutlineCategory category` | 510 |
| `PublishAll` |  | `void` | — | 524 |
| `ResetToDefaults` |  | `void` | — | 535 |
| `Tick` |  | `void` | `float unscaledDeltaSeconds` | 554 |
| `Flush` |  | `bool` | — | 569 |

**Propiedades:** `LoadStatus`, `IsDirty`, `Scalers`, `UnlockedMask`, `IntegrationEnabled`, `Quality`, `EffectiveQuality`, `RenderScale`, `MasterVolume`, `ParticleBudget`, `MaxDecals`, `PrecipitationDensity`, `OutlineBudget`, `ReduceFlashes`, `ShakeScale`, `OutlineEnabled`, `OutlineWidth`, `OutlineThroughWalls`, `OutlineMaxDistance`, `Palette`

## `Assets/E_VFX/Final/Game/UI/Controller/SettingsServiceOptions.cs`

**Tipos:** `class SettingsServiceOptions`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GetBool` |  | `bool` | `string id` | 28 |
| `SetBool` |  | `void` | `string id, bool value` | 60 |
| `GetFloat` |  | `float` | `string id` | 89 |
| `SetFloat` |  | `void` | `string id, float value` | 111 |
| `GetChoice` |  | `int` | `string id` | 133 |
| `SetChoice` |  | `void` | `string id, int index` | 155 |
| `GetSwatch` |  | `Color` | `string id` | 190 |
| `IsCapped` |  | `bool` | `string effectCode` | 195 |
| `Invoke` |  | `void` | `string id` | 201 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/UI/SettingsServiceOptionsTests.cs`

**Tipos:** `class SettingsServiceOptionsTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 22 |
| `EveryToggleRow_ChangesTheServiceAndReadsBack` |  | `void` | — | 46 |
| `EverySliderRow_ChangesTheServiceAndReadsBackTheTopAndBottom` |  | `void` | — | 65 |
| `EveryChoiceRow_StepsThroughAllItsOptions` |  | `void` | — | 88 |
| `General_MapsToTheRightProperties` |  | `void` | — | 109 |
| `Outline_MapsToTheRightProperties` |  | `void` | — | 122 |
| `OutlineCategory_VisibilityAndColor_AreIndependentPerCategory` |  | `void` | — | 138 |
| `OutlineColor_AColorFromTheFileThatIsNoPreset_ShowsAsCustom` |  | `void` | — | 166 |
| `OutlineColor_FollowsThePaletteWhileNothingIsCustom` |  | `void` | — | 173 |
| `Performance_MapsToTheRightProperties` |  | `void` | — | 185 |
| `Accessibility_MapsToTheRightProperties` |  | `void` | — | 198 |
| `Effects_TurnOffOneByOne_AndTheServiceGateSeesIt` |  | `void` | — | 207 |
| `Effects_IntensityGoesToTheGate_AndReduceFlashesCapsOnlyTheFlashingOnes` |  | `void` | — | 233 |
| `Achievements_ReflectTheMask_AndResetClearsThem` |  | `void` | — | 252 |
| `Actions_ResetWhatTheyPromise` |  | `void` | — | 265 |
| `UnknownIds_AreHarmless` |  | `void` | — | 285 |
| `Changed_ForwardsTheServiceEvent_AndCanBeUnsubscribed` |  | `void` | — | 305 |
| `EveryChange_IsSavedAndComesBackAfterReloading` |  | `void` | — | 319 |
| `Constructor_RejectsNull` |  | `void` | — | 340 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Settings/SettingsServiceTests.cs`

**Tipos:** `class SettingsServiceTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 22 |
| `Fresh_EveryEffectIsEnabledAtFullIntensity` |  | `void` | — | 50 |
| `EachOfThe39_CanBeSwitchedOffAndOn_Independently` |  | `void` | — | 62 |
| `Intensity_IsPerEffect_AndClamped` |  | `void` | — | 78 |
| `Setters_RejectUnknownCodesAndNonNumbers` |  | `void` | — | 91 |
| `UnknownCode_CountsAsEnabledAtFullIntensity` |  | `void` | — | 103 |
| `ReduceFlashes_CapsOnlyFlashingEffects_NotTheStoredChoice` |  | `void` | — | 112 |
| `ResetEffect_AndResetAll_RestoreEnabledAt100` |  | `void` | — | 130 |
| `ChangingAnEventEffect_PublishesNoTuningCue` |  | `void` | — | 148 |
| `ChangingPersistentAndScreenEffects_PublishesTheirTuningCue` |  | `void` | — | 155 |
| `SettingTheSameValueAgain_PublishesNothingAndStaysClean` |  | `void` | — | 173 |
| `ReduceFlashes_RepublishesTheCappedScreenEffect` |  | `void` | — | 184 |
| `PublishAll_SendsOneCuePerNonEventEffect_AndSixOutlineStyles` |  | `void` | — | 195 |
| `WithoutABus_ChangesWorkAndNothingIsPublished` |  | `void` | — | 214 |
| `Outline_ColorVisibilityWidthWallsDistance_FlowIntoTheStyleCue` |  | `void` | — | 227 |
| `Outline_MasterOffHidesEveryCategory` |  | `void` | — | 249 |
| `Outline_PaletteChangesDefaultColors_ButNotCustomOnes` |  | `void` | — | 257 |
| `Outline_RejectsNoneAndBadColors_AndClampsNumbers` |  | `void` | — | 272 |
| `Quality_ChoosingAProfileAppliesItsPreset_ThenPlayerCanTweak` |  | `void` | — | 289 |
| `Quality_Auto_FollowsTheGameLevel_AndAFixedProfileIgnoresIt` |  | `void` | — | 309 |
| `Volume_AndShake_AreClamped_AndNonNumbersIgnored` |  | `void` | — | 330 |
| `Achievements_AreMarkedOnce_PersistImmediately_AndSurviveReload` |  | `void` | — | 345 |
| `Achievements_ResetAll_ClearsThem_AndResetToDefaultsKeepsThem` |  | `void` | — | 358 |
| `Achievements_OutOfRangeIdIsRejected` |  | `void` | — | 372 |
| `Tick_SavesOnlyAfterOneSecondWithoutChanges` |  | `void` | — | 382 |
| `Flush_FailureKeepsTheChangesPendingForARetry` |  | `void` | — | 398 |
| `Tick_IgnoresNegativeDelta` |  | `void` | — | 411 |
| `EverythingSurvivesSaveAndReload` |  | `void` | — | 419 |
| `BrokenFileOnDisk_StartsFromDefaults_AndTheServiceStillWorks` |  | `void` | — | 447 |
| `ChangeEvents_FireOncePerRealChange` |  | `void` | — | 460 |
| `Constructor_SanitizesWhatItIsGiven` |  | `void` | — | 476 |

## `Assets/E_VFX/Final/Settings/SettingsValidator.cs`

**Tipos:** `class SettingsValidator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sanitize` | static | `int` | `SettingsData data` | 18 |

## `Assets/E_VFX/Final/Tests/EditMode/GraphAuthoring/SgDslTests.cs`

**Tipos:** `class SgDslTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TearDown` |  | `void` | — | 18 |
| `Nombres_DePropiedad_SeValidan` |  | `void` | — | 24 |
| `Save_RechazaNodoFueraDeGrupo_SinEscribir` |  | `void` | — | 40 |
| `Save_RechazaNombreDePropiedadInvalido_SinEscribir` |  | `void` | — | 51 |
| `Muestra_LitOndulado_TieneDesplazamientoYGrupos` |  | `void` | — | 70 |
| `Muestra_SubGraph_DeclaraSusSalidas` |  | `void` | — | 82 |
| `Muestra_ParticulaVfx_SoportaVfxGraph` |  | `void` | — | 93 |
| `Muestras_CompilanSinErrores` |  | `void` | — | 102 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShEl01_OutlineAcceptanceTests.cs`

**Tipos:** `class ShEl01_OutlineAcceptanceTests`, `class Shots`, `struct Ring`, `class Stats`, `class NamedValue`, `class OutResult`, `class AcceptanceReport`, `class PassCost`, `class CostReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 71 |
| `TearDown` |  | `void` | — | 93 |
| `WriteAcceptance` |  | `void` | — | 104 |
| `Out1_ThicknessConstantAt5And40Meters` |  | `void` | — | 128 |
| `Out2_FullyBehindWall_ClosedHaloAndFill` |  | `void` | — | 155 |
| `Out3_HalfCovered_FillOnlyOnCoveredHalf` |  | `void` | — | 207 |
| `Out4_VisibleRotating_NoHiddenFillOnObject` |  | `void` | — | 274 |
| `Out5_SixCategories_HaloColorMatches` |  | `void` | — | 351 |
| `Out6_DistanceFade_35And60Meters` |  | `void` | — | 392 |
| `Out10_Cost24TargetsReport` |  | `IEnumerator` | — | 427 |
| `Dispose` |  | `void` | — | 1209 |
| `Add` |  | `void` | `float value` | 1271 |
| `AtLeast` |  | `int` | `float threshold` | 1276 |
| `InRange` |  | `int` | `float min, float max` | 1290 |

**Propiedades:** `Count`, `Mean`, `Min`, `Max`

## `Assets/E_VFX/Final/Controller/Effects/ShEl01_Outline/ShEl01_OutlineController.cs`

**Tipos:** `struct ShEl01_OutlineControllerSettings`, `class ShEl01_OutlineController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShEl01_OutlineControllerSettings` | — | 18 |

**Propiedades:** `PublishedCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShEl01_OutlineInstaller.cs`

**Tipos:** `class ShEl01_OutlineInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShEl01_OutlinePlayTests.cs`

**Tipos:** `class ShEl01_OutlinePlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 70 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 78 |
| `Cue_DrivesDeclaredProperties` |  | `void` | — | 89 |
| `Target_RestoresRenderingLayerMask` |  | `void` | — | 113 |
| `Cue_ChangesPixels` |  | `void` | — | 132 |
| `Reset_RestoresInitialState` |  | `void` | — | 156 |
| `StaticScene_PulseOff_IsStable` |  | `void` | — | 180 |
| `NoErrorsInLog` |  | `void` | — | 203 |
| `Unbind_ReleasesEverything` |  | `void` | — | 217 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl01_OutlineScenario.cs`

**Tipos:** `class ShEl01_OutlineScenario`

**Propiedades:** `Enemy`, `Weapon`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl01_OutlineScenarioAsset.cs`

**Tipos:** `class ShEl01_OutlineScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShEl01_OutlineTests.cs`

**Tipos:** `class ShEl01_OutlineTests`, `class FakeWorld`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 47 |
| `Controller_ForwardsStateChangedAsCue` |  | `void` | — | 55 |
| `Controller_SkipsIdenticalStates_AndTinyBoostChanges` |  | `void` | — | 70 |
| `Controller_DisabledState_HasNoBoost_AndIgnoresNoneId` |  | `void` | — | 86 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 99 |
| `ModelAndController_RegisterHighlightAndDeath_ProduceCuesInOrder` |  | `void` | — | 112 |
| `Rig_BudgetByPriorityThenDistance` |  | `void` | — | 133 |
| `Rig_Budget_FortyTargets_DrawsExactlyTwentyFour` |  | `void` | — | 151 |
| `Rig_Budget_SkipsBeyondMaxDistance_AndEmptyInput` |  | `void` | — | 179 |
| `Style_PulseOff_IsExactlyOne` |  | `void` | — | 195 |
| `Style_DefaultPulse_FollowsFormula` |  | `void` | — | 207 |
| `Style_HighlightBoost_ScalesThickness` |  | `void` | — | 217 |
| `FrameData_UsesPlanValuesAndPalette` |  | `void` | — | 227 |
| `Feature_NoPassesWhenIdle` |  | `void` | — | 252 |
| `Categories_MapToRenderingLayerBits8To13` |  | `void` | — | 259 |
| `PanelProgress_IsSmoothAndClamped` |  | `void` | — | 268 |
| `Scenario_FitsInLoop_AndDeclaresTimeline` |  | `void` | — | 281 |
| `Scenario_WithModels_RegistersSix_HighlightsWeapon_KillsEnemy` |  | `void` | — | 295 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 350 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 356 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 360 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 364 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 366 |
| `Clear` |  | `void` | — | 370 |
| `Position` |  | `Vector3` | `string anchorName` | 381 |
| `Has` |  | `bool` | `string anchorName` | 383 |

**Propiedades:** `Added`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShEl01_Outline/ShEl01_OutlineView.cs`

**Tipos:** `class ShEl01_OutlineView`, `struct TargetState`, `class OutlineBudget`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShEl01_OutlineViewConfig viewConfig, Transform panel = null` | 58 |
| `BuildFrameData` | static | `OutlineFrameData` | `in OutlineStyleConfig style, float pulse, float boost01` | 71 |
| `Refresh` |  | `void` | — | 220 |
| `Select` | static | `int` | `int[] priorities, float[] distances, int count, int maxTargets, float ` | 382 |

**Propiedades:** `ActiveCount`, `CandidateCount`, `LastFrameData`, `Config`, `Style`

## `Assets/E_VFX/Final/Config/View/Effects/ShEl01_OutlineViewConfig.cs`

**Tipos:** `class ShEl01_OutlineViewConfig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PanelProgressAt` |  | `float` | `float seconds` | 43 |
| `SmoothProgress` | static | `float` | `float seconds, float start, float end` | 49 |

## `Assets/E_VFX/Final/Controller/Effects/ShEl02_Brasas/ShEl02_BrasasController.cs`

**Tipos:** `struct ShEl02_BrasasControllerSettings`, `class ShEl02_BrasasController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShEl02_BrasasControllerSettings` | — | 31 |
| `Resolved` |  | `ShEl02_BrasasControllerSettings` | — | 43 |
| `HeatFor` |  | `float` | `DamageKind cause` | 58 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShEl02_BrasasInstaller.cs`

**Tipos:** `class ShEl02_BrasasInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShEl02_BrasasPlayTests.cs`

**Tipos:** `class ShEl02_BrasasPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 46 |
| `TearDown` |  | `void` | — | 104 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 208 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 223 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 239 |
| `Heat1_AtLeast20PercentOfTheRubbleIsEmissive` |  | `IEnumerator` | — | 255 |
| `Heat0_HasNoEmissivePixels` |  | `IEnumerator` | — | 269 |
| `Cooling_EmissiveAreaShrinksMonotonically` |  | `IEnumerator` | — | 284 |
| `View_StopsWritingWhenCold` |  | `IEnumerator` | — | 310 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 329 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 349 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 364 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl02_BrasasScenario.cs`

**Tipos:** `class ShEl02_BrasasScenario`

**Propiedades:** `Pile`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl02_BrasasScenarioAsset.cs`

**Tipos:** `class ShEl02_BrasasScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShEl02_BrasasTests.cs`

**Tipos:** `class ShEl02_BrasasTests`, `class FakeAnchors`, `class FakeWorld`, `class ShEl02_BrasasGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 38 |
| `TearDown` |  | `void` | — | 50 |
| `Controller_ExplosionAndFireLeaveEmbers_OtherCausesDoNot` |  | `void` | — | 72 |
| `Controller_BurnedOut_GlowsAtFullHeat_WithTheSettingsCooling` |  | `void` | — | 92 |
| `Controller_Settings_ResolveInvalidValues` |  | `void` | — | 107 |
| `Controller_Dispose_ReleasesItsSubscriptions` |  | `void` | — | 119 |
| `Cooling_FollowsThePowerCurve_AndReachesZero` |  | `void` | — | 129 |
| `Cooling_ShouldWrite_OnlyOnRealChanges` |  | `void` | — | 151 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 161 |
| `Scenario_WithRealModels_ExplosionLeavesTheRubbleGlowing_AndItCoolsInsideTheLoop` |  | `void` | — | 171 |
| `Set` |  | `void` | `string name, Vector3 position` | 219 |
| `Position` |  | `Vector3` | `string anchorName` | 224 |
| `Has` |  | `bool` | `string anchorName` | 229 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 246 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 253 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 257 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 261 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 266 |
| `Clear` |  | `void` | — | 271 |
| `LoadReport` |  | `void` | — | 289 |
| `Graph_SupportsVfx` |  | `void` | — | 300 |
| `Graph_MatchesTheDeclaredChecks` |  | `void` | — | 306 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShEl02_Brasas/ShEl02_BrasasView.cs`

**Tipos:** `class ShEl02_BrasasView`, `class TargetState`, `class ShEl02_BrasasCooling`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShEl02_BrasasViewConfig viewConfig` | 53 |
| `AddTarget` |  | `void` | `GameObject target` | 58 |
| `ClearTargets` |  | `void` | — | 66 |
| `Stop` |  | `void` | — | 212 |
| `HeatAt` | static | `float` | `float startHeat, float elapsed, float coolSeconds, float power` | 233 |
| `ShouldWrite` | static | `bool` | `float lastWritten, float next, float minStep` | 245 |

**Propiedades:** `Config`, `TargetCount`, `CoolingCount`, `WriteCount`

## `Assets/E_VFX/Final/Config/View/Effects/ShEl02_BrasasViewConfig.cs`

**Tipos:** `class ShEl02_BrasasViewConfig`

**Propiedades:** `EffectiveCoolCurvePower`, `EffectiveMinStepToWrite`

## `Assets/E_VFX/Final/Controller/Effects/ShEl03_Disolucion/ShEl03_DisolucionController.cs`

**Tipos:** `struct ShEl03_DisolucionControllerSettings`, `class ShEl03_DisolucionController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShEl03_DisolucionControllerSettings` | — | 25 |
| `Resolved` |  | `ShEl03_DisolucionControllerSettings` | — | 35 |
| `DirectionFor` | static | `Vector3` | `Vector3 deathDirection, bool useDeathDirection` | 68 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShEl03_DisolucionInstaller.cs`

**Tipos:** `class ShEl03_DisolucionInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShEl03_DisolucionPlayTests.cs`

**Tipos:** `class ShEl03_DisolucionPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 42 |
| `TearDown` |  | `void` | — | 98 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 114 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 131 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 148 |
| `Dissolve_AtOne_HidesBodyAndShadows` |  | `IEnumerator` | — | 166 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 180 |
| `View_RestoresShadowsOnReset` |  | `IEnumerator` | — | 199 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 215 |
| `Unbind_ReleasesEverything` |  | `void` | — | 227 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl03_DisolucionScenario.cs`

**Tipos:** `class ShEl03_DisolucionScenario`

**Propiedades:** `Soldier`, `LeftSoldier`, `RightSoldier`, `DissolveStartsAt`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl03_DisolucionScenarioAsset.cs`

**Tipos:** `class ShEl03_DisolucionScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShEl03_DisolucionTests.cs`

**Tipos:** `class ShEl03_DisolucionTests`, `class ShEl03_DisolucionGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 35 |
| `Controller_OnlyOnDissolvingState` |  | `void` | `SoldierState state` | 50 |
| `Controller_DirectionUpByDefault_OrHorizontalDeathDirection` |  | `void` | — | 67 |
| `Controller_UsesDeathDirectionWhenAsked` |  | `void` | — | 79 |
| `Controller_ZeroSeconds_UsesFallback_AndIgnoresNone` |  | `void` | — | 92 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 108 |
| `View_ProgressEasesAndClamps` |  | `void` | — | 121 |
| `View_ReverseRematerializes` |  | `void` | — | 140 |
| `View_ShadowsOffFromThreshold_RenderersOffAtOne` |  | `void` | — | 148 |
| `Scenario_FitsInLoop` |  | `void` | — | 159 |
| `Scenario_DissolvesFrom2_2To5_2_WithStationLifecycle` |  | `void` | — | 170 |
| `LoadReport` |  | `void` | — | 245 |
| `Graph_VertexPositionConnected` |  | `void` | — | 256 |
| `Graph_AlphaClipTwoSided` |  | `void` | — | 262 |
| `Graph_MatchesTheDeclaredChecks` |  | `void` | — | 269 |

## `Assets/E_VFX/Final/View/Effects/ShEl03_Disolucion/ShEl03_DisolucionView.cs`

**Tipos:** `class ShEl03_DisolucionView`, `class Target`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShEl03_DisolucionViewConfig viewConfig` | 42 |
| `AddTarget` |  | `void` | `GameObject target` | 47 |
| `ClearTargets` |  | `void` | — | 55 |
| `DissolveOf` |  | `float` | `int targetIndex` | 61 |
| `Begin` |  | `void` | `float now, float seconds, Vector3 direction, bool reverse` | 181 |
| `Tick` |  | `void` | `float now, float ease, float disableShadowsAt, float minWriteStep` | 193 |
| `Restore` |  | `void` | — | 213 |

**Propiedades:** `Config`, `Targets`, `Active`, `LastDissolve`

## `Assets/E_VFX/Final/Config/View/Effects/ShEl03_DisolucionViewConfig.cs`

**Tipos:** `class ShEl03_DisolucionViewConfig`, `class ShEl03_DisolucionCurves`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Progress01` | static | `float` | `float elapsed, float durationSeconds, float ease` | 49 |
| `Dissolve01` | static | `float` | `float progress01, bool reverse` | 62 |
| `CastsShadows` | static | `bool` | `float dissolve01, float disableShadowsAt` | 69 |
| `Visible` | static | `bool` | `float dissolve01` | 75 |

## `Assets/E_VFX/Final/Controller/Effects/ShEl04_DistorsionCalor/ShEl04_DistorsionCalorController.cs`

**Tipos:** `struct ShEl04_DistorsionCalorControllerSettings`, `class ShEl04_DistorsionCalorController`, `struct Source`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShEl04_DistorsionCalorControllerSettings` | — | 44 |
| `WithDefaults` |  | `ShEl04_DistorsionCalorControllerSettings` | — | 60 |

**Propiedades:** `Settings`, `PendingTransients`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShEl04_DistorsionCalorInstaller.cs`

**Tipos:** `class ShEl04_DistorsionCalorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShEl04_DistorsionCalorPlayTests.cs`

**Tipos:** `class ShEl04_DistorsionCalorPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 65 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 76 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 83 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 100 |
| `Pool_ReturnsAfterFade` |  | `IEnumerator` | — | 123 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 140 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 160 |
| `Unbind_ReleasesEverything` |  | `void` | — | 173 |
| `Camera_HasOpaqueTexture` |  | `void` | — | 183 |
| `Material_SubtleAndDrawnBeforeFlames` |  | `void` | — | 192 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShEl04_DistorsionCalorScenarioAsset.cs`

**Tipos:** `class ShEl04_DistorsionCalorScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShEl04_DistorsionCalorTests.cs`

**Tipos:** `class ShEl04_DistorsionCalorTests`, `class ShEl04_DistorsionCalorGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 48 |
| `Controller_FireArea_TurnsHazeOnAndOff` |  | `void` | — | 54 |
| `Controller_TransientHazeEndsItself` |  | `void` | — | 73 |
| `Controller_TwoExplosions_HaveDistinctSources` |  | `void` | — | 94 |
| `Controller_Dispose_CancelsPendingTransient` |  | `void` | — | 106 |
| `Controller_WeakExplosion_IsIgnored` |  | `void` | — | 119 |
| `Controller_BurningNode_HazeOnRegisteredPosition` |  | `void` | — | 130 |
| `Settings_ZeroesTakeDefaults` |  | `void` | — | 149 |
| `Scenario_FitsInLoop_AndIgnitesAtHalfSecond` |  | `void` | — | 160 |
| `Chain_IncendiaryArea_HazeFromHalfSecondToFive_PlusTransient` |  | `void` | — | 186 |
| `Graph_MatchesSeedChecks` |  | `void` | — | 270 |

## `Assets/E_VFX/Final/View/Effects/ShEl04_DistorsionCalor/ShEl04_DistorsionCalorView.cs`

**Tipos:** `class ShEl04_DistorsionCalorView`, `struct Slot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `QuadOf` |  | `HeatHazeQuadView` | `int sourceId` | 44 |
| `Configure` |  | `void` | `ShEl04_DistorsionCalorViewConfig viewConfig, HeatHazeQuadView prefab` | 50 |

**Propiedades:** `ActiveSourceCount`, `Config`, `IsValid`

## `Assets/E_VFX/Final/Config/View/Effects/ShEl04_DistorsionCalorViewConfig.cs`

**Tipos:** `class ShEl04_DistorsionCalorViewConfig`

**Propiedades:** `Pool`

## `Assets/E_VFX/Final/Controller/Effects/ShOp01_Degradacion/ShOp01_DegradacionController.cs`

**Tipos:** `struct ShOp01_DegradacionControllerSettings`, `class ShOp01_DegradacionController`, `struct Shown`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShOp01_DegradacionControllerSettings` | — | 29 |
| `Resolved` |  | `ShOp01_DegradacionControllerSettings` | — | 41 |
| `RadiusFor` |  | `float` | `DamageKind cause` | 53 |

**Propiedades:** `Settings`, `KnownCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShOp01_DegradacionInstaller.cs`

**Tipos:** `class ShOp01_DegradacionInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShOp01_DegradacionPlayTests.cs`

**Tipos:** `class ShOp01_DegradacionPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 45 |
| `TearDown` |  | `void` | — | 89 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 117 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 136 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 151 |
| `Integrity0_ShowsTheBackground_AndBurn1_Darkens` |  | `IEnumerator` | — | 167 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 195 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 213 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 228 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp01_DegradacionScenario.cs`

**Tipos:** `class ShOp01_DegradacionScenario`

**Propiedades:** `Wall`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp01_DegradacionScenarioAsset.cs`

**Tipos:** `class ShOp01_DegradacionScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 13 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShOp01_DegradacionTests.cs`

**Tipos:** `class ShOp01_DegradacionTests`, `class FakeAnchors`, `class FakeWorld`, `class ShOp01_DegradacionGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 38 |
| `TearDown` |  | `void` | — | 49 |
| `Controller_MapsStageToCue` |  | `void` | — | 67 |
| `Controller_RadiusDependsOnCause_FireLeavesNoMark` |  | `void` | — | 87 |
| `Controller_BurnOfDestructible_UpdatesBurn01_AndIgnoresOthers` |  | `void` | — | 103 |
| `Controller_SmallChangeWithoutMark_IsNotRepeated` |  | `void` | — | 121 |
| `Controller_EveryBulletPublishes_EvenWithoutStageChange` |  | `void` | — | 134 |
| `Controller_Dispose_ReleasesItsSubscriptions` |  | `void` | — | 147 |
| `Settings_Resolved_ReplacesZeros` |  | `void` | — | 160 |
| `Impacts_RingBufferKeepsLastFour` |  | `void` | — | 174 |
| `Impacts_OpenFromZeroToTheirRadius_AndZeroRadiusIsIgnored` |  | `void` | — | 194 |
| `Ramp_StartsFromTheVisibleValue_WithoutJumps` |  | `void` | — | 217 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 233 |
| `Scenario_WithRealModels_DegradesBurnsAndDestroysTheWall` |  | `void` | — | 244 |
| `Set` |  | `void` | `string name, Vector3 position` | 314 |
| `Position` |  | `Vector3` | `string anchorName` | 319 |
| `Has` |  | `bool` | `string anchorName` | 324 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 342 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 349 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 353 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 357 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 362 |
| `Clear` |  | `void` | — | 367 |
| `LoadReport` |  | `void` | — | 388 |
| `Graph_VertexPositionConnected` |  | `void` | — | 399 |
| `Graph_AlphaClipEnabled` |  | `void` | — | 405 |
| `Graph_MatchesTheDeclaredChecks` |  | `void` | — | 412 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShOp01_Degradacion/ShOp01_DegradacionView.cs`

**Tipos:** `class ShOp01_DegradacionView`, `class TargetState`, `struct ShOp01_DegradacionRamp`, `class ShOp01_DegradacionImpactRing`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShOp01_DegradacionViewConfig viewConfig` | 43 |
| `AddTarget` |  | `void` | `GameObject target` | 48 |
| `ClearTargets` |  | `void` | — | 56 |
| `Reset` |  | `void` | — | 215 |
| `At` | static | `ShOp01_DegradacionRamp` | `float value` | 240 |
| `ValueAt` |  | `float` | `float now, float seconds` | 245 |
| `IsMoving` |  | `bool` | `float now, float seconds` | 255 |
| `StartTo` |  | `void` | `float target, float now, float seconds` | 264 |
| `Add` |  | `void` | `Vector3 worldPoint, float radius, float now` | 303 |
| `Clear` |  | `void` | — | 320 |
| `TryGet` |  | `bool` | `int slot, float now, float openSeconds, out Vector3 worldPoint, out fl` | 333 |
| `IsOpening` |  | `bool` | `float now, float openSeconds` | 352 |
| `Contains` |  | `bool` | `Vector3 worldPoint` | 366 |

**Propiedades:** `Config`, `TargetCount`, `Capacity`, `Count`, `Newest`

## `Assets/E_VFX/Final/Config/View/Effects/ShOp01_DegradacionViewConfig.cs`

**Tipos:** `class ShOp01_DegradacionViewConfig`

**Propiedades:** `EffectiveMaxImpacts`, `EffectiveSmoothSeconds`

## `Assets/E_VFX/Final/Controller/Effects/ShOp02_TerrenoBosque/ShOp02_TerrenoBosqueController.cs`

**Tipos:** `class ShOp02_TerrenoBosqueController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AshFor` | static | `float` | `LevelTheme theme, PrecipitationKind kind, float intensity01` | 33 |
| `RainFor` | static | `float` | `PrecipitationKind kind, float intensity01` | 39 |

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShOp02_TerrenoBosqueInstaller.cs`

**Tipos:** `class ShOp02_TerrenoBosqueInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 17 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShOp02_TerrenoBosquePlayTests.cs`

**Tipos:** `class ShOp02_TerrenoBosquePlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 42 |
| `TearDown` |  | `void` | — | 85 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 196 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 211 |
| `Cue_DrivesDeclaredProperties_AfterTheBlend` |  | `IEnumerator` | — | 226 |
| `Dry_EachLayerCoversAtLeastTenPercent` |  | `IEnumerator` | — | 239 |
| `Wetness1_DarkensAtLeast15Percent` |  | `IEnumerator` | — | 281 |
| `Rain_AnimatesThePuddles_WithoutRainNothingMoves` |  | `IEnumerator` | — | 298 |
| `Ash1_DesaturatesTheFlatGround` |  | `IEnumerator` | — | 325 |
| `Wet_PuddlesReflectTheSky` |  | `IEnumerator` | — | 359 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 401 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 419 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 432 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp02_TerrenoBosqueScenarioAsset.cs`

**Tipos:** `class ShOp02_TerrenoBosqueScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShOp02_TerrenoBosqueTests.cs`

**Tipos:** `class ShOp02_TerrenoBosqueTests`, `class FakeAnchors`, `class FakeWorld`, `class ShOp02_TerrenoBosqueGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 50 |
| `Controller_AshOnlyInCityTheme` |  | `void` | — | 68 |
| `Controller_RainOnlyWhenRaining_AndWetnessPassesThrough` |  | `void` | — | 85 |
| `Controller_DoesNotRepeatAnIdenticalCue` |  | `void` | — | 99 |
| `Controller_Dispose_ReleasesItsSubscriptions` |  | `void` | — | 113 |
| `Station_CameraLooksDownAtThePuddles_FichaStaysInFrontOfTheStage` |  | `void` | — | 123 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 139 |
| `Scenario_WithWeather_WetWithRainAtCapture_AshAtTheEnd` |  | `void` | — | 149 |
| `Position` |  | `Vector3` | `string anchorName` | 207 |
| `Has` |  | `bool` | `string anchorName` | 212 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 222 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 227 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 231 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 235 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 240 |
| `Clear` |  | `void` | — | 244 |
| `LoadReport` |  | `void` | — | 261 |
| `Graph_UsesDotProductForSlope` |  | `void` | — | 272 |
| `Graph_MatchesTheDeclaredChecks` |  | `void` | — | 278 |
| `Graph_PuddlesReflectTheSky` |  | `void` | — | 297 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShOp02_TerrenoBosque/ShOp02_TerrenoBosqueView.cs`

**Tipos:** `class ShOp02_TerrenoBosqueView`, `struct Ramp`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShOp02_TerrenoBosqueViewConfig viewConfig` | 39 |
| `AddTarget` |  | `void` | `GameObject target` | 44 |
| `ClearTargets` |  | `void` | — | 62 |
| `At` | static | `Ramp` | `float value` | 170 |
| `ValueAt` |  | `float` | `float now, float seconds` | 175 |
| `IsMoving` |  | `bool` | `float now, float seconds` | 185 |
| `StartTo` |  | `bool` | `float target, float now, float seconds` | 191 |

**Propiedades:** `Config`, `TargetCount`, `RendererCount`

## `Assets/E_VFX/Final/Config/View/Effects/ShOp02_TerrenoBosqueViewConfig.cs`

**Tipos:** `class ShOp02_TerrenoBosqueViewConfig`

**Propiedades:** `EffectiveBlendSeconds`

## `Assets/E_VFX/Final/Controller/Effects/ShOp03_Carbonizacion/ShOp03_CarbonizacionController.cs`

**Tipos:** `struct ShOp03_CarbonizacionControllerSettings`, `class ShOp03_CarbonizacionController`, `struct Shown`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShOp03_CarbonizacionControllerSettings` | — | 20 |
| `Resolved` |  | `ShOp03_CarbonizacionControllerSettings` | — | 26 |
| `TryGetOrigin` |  | `bool` | `EntityId id, out Vector3 origin` | 64 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShOp03_CarbonizacionInstaller.cs`

**Tipos:** `class ShOp03_CarbonizacionInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 20 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShOp03_CarbonizacionPlayTests.cs`

**Tipos:** `class ShOp03_CarbonizacionPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 46 |
| `TearDown` |  | `void` | — | 90 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 125 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 140 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 156 |
| `View_ConvertsOriginToObjectSpace` |  | `IEnumerator` | — | 171 |
| `Burn1_Heat0_HasNoEmissivePixels` |  | `IEnumerator` | — | 188 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 207 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 226 |
| `Unbind_ReleasesEverything` |  | `IEnumerator` | — | 241 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp03_CarbonizacionScenario.cs`

**Tipos:** `class ShOp03_CarbonizacionScenario`

**Propiedades:** `Panel`, `Crate`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp03_CarbonizacionScenarioAsset.cs`

**Tipos:** `class ShOp03_CarbonizacionScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShOp03_CarbonizacionTests.cs`

**Tipos:** `class ShOp03_CarbonizacionTests`, `class FakeAnchors`, `class FakeWorld`, `class ShOp03_CarbonizacionGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `TearDown` |  | `void` | — | 48 |
| `Controller_KeepsOriginPerEntity` |  | `void` | — | 64 |
| `Controller_IgnitionPublishesTheOrigin_ProgressWithoutIgnitionIsIgnored` |  | `void` | — | 92 |
| `Controller_BurnedOut_PublishesBurn1_KeepingTheHeat` |  | `void` | — | 107 |
| `Controller_SmallChanges_AreNotRepeated_ButExtremesAre` |  | `void` | — | 125 |
| `Controller_Dispose_ReleasesItsSubscriptions` |  | `void` | — | 141 |
| `Scenario_LastActionFitsInLoop` |  | `void` | — | 151 |
| `Scenario_WithCombustion_PanelBurnsFromTheCorner_CrateCatches_AndEmbersCool` |  | `void` | — | 161 |
| `Set` |  | `void` | `string name, Vector3 position` | 230 |
| `Position` |  | `Vector3` | `string anchorName` | 235 |
| `Has` |  | `bool` | `string anchorName` | 240 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 257 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 264 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 268 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 272 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 277 |
| `Clear` |  | `void` | — | 282 |
| `LoadReport` |  | `void` | — | 300 |
| `Graph_MatchesTheDeclaredChecks` |  | `void` | — | 311 |

**Propiedades:** `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShOp03_Carbonizacion/ShOp03_CarbonizacionView.cs`

**Tipos:** `class ShOp03_CarbonizacionView`, `class TargetState`, `struct Ramp`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShOp03_CarbonizacionViewConfig viewConfig` | 32 |
| `AddTarget` |  | `void` | `GameObject target` | 37 |
| `ClearTargets` |  | `void` | — | 45 |
| `ToObjectSpace` | static | `Vector3` | `Transform space, Vector3 worldOrigin` | 51 |
| `Reset` |  | `void` | — | 188 |
| `At` | static | `Ramp` | `float value` | 208 |
| `ValueAt` |  | `float` | `float now, float seconds` | 213 |
| `IsMoving` |  | `bool` | `float now, float seconds` | 223 |
| `StartTo` |  | `void` | `float target, float now, float seconds` | 228 |

**Propiedades:** `Config`, `TargetCount`

## `Assets/E_VFX/Final/Config/View/Effects/ShOp03_CarbonizacionViewConfig.cs`

**Tipos:** `class ShOp03_CarbonizacionViewConfig`

**Propiedades:** `EffectiveSmoothSeconds`

## `Assets/E_VFX/Final/Controller/Effects/ShOp04_SangreEscurrida/ShOp04_SangreEscurridaController.cs`

**Tipos:** `struct ShOp04_SangreEscurridaControllerSettings`, `class ShOp04_SangreEscurridaController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShOp04_SangreEscurridaControllerSettings` | — | 46 |
| `Resolved` |  | `ShOp04_SangreEscurridaControllerSettings` | — | 59 |
| `Bleeds` | static | `bool` | `EntityKind kind` | 105 |
| `Causes` | static | `bool` | `DamageKind kind` | 111 |
| `AmountFor` |  | `float` | `float damage` | 117 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShOp04_SangreEscurridaInstaller.cs`

**Tipos:** `class ShOp04_SangreEscurridaInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 26 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShOp04_SangreEscurridaPlayTests.cs`

**Tipos:** `class ShOp04_SangreEscurridaPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 39 |
| `TearDown` |  | `void` | — | 82 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 98 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 114 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 131 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 156 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 175 |
| `Unbind_ReleasesEverything` |  | `void` | — | 186 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp04_SangreEscurridaScenario.cs`

**Tipos:** `class ShOp04_SangreEscurridaScenario`

**Propiedades:** `Soldier`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShOp04_SangreEscurridaScenarioAsset.cs`

**Tipos:** `class ShOp04_SangreEscurridaScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShOp04_SangreEscurridaTests.cs`

**Tipos:** `class ShOp04_SangreEscurridaTests`, `class A2FakeAnchors`, `class A2FakeWorld`, `class A2Harness`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 32 |
| `Controller_RaycastsBehindVictim` |  | `void` | — | 43 |
| `Controller_SurfaceOutOfRange_OnlyVictimBleeds` |  | `void` | — | 66 |
| `Controller_GroundHit_DoesNotStainScenery` |  | `void` | — | 81 |
| `Controller_IgnoresThingsThatDoNotBleed` |  | `void` | `EntityKind kind` | 98 |
| `Controller_IgnoresDamageKindsThatDoNotSplash` |  | `void` | `DamageKind kind` | 112 |
| `Controller_AmountFromDamage` |  | `void` | `float damage, float expected` | 127 |
| `Controller_ZeroSettings_FallBackToDefaults` |  | `void` | — | 134 |
| `Controller_Dispose_ReleasesSubscriptions` |  | `void` | — | 142 |
| `View_DripGrowsThenDries` |  | `void` | — | 155 |
| `View_MergeRadius_DecidesIfAHitRestarts` |  | `void` | — | 179 |
| `Scenario_FitsInLoop` |  | `void` | — | 188 |
| `Scenario_StainsChestThenLeftWallThenRightWall` |  | `void` | — | 199 |
| `Set` |  | `A2FakeAnchors` | `string name, Vector3 position` | 249 |
| `Position` |  | `Vector3` | `string anchorName` | 255 |
| `Has` |  | `bool` | `string anchorName` | 260 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 284 |
| `AddEntityAt` |  | `EntityId` | `EntityKind kind, string key, Vector3 position, float radius` | 289 |
| `IdOf` |  | `EntityId` | `string key` | 296 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 309 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 314 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 318 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 331 |
| `Clear` |  | `void` | — | 343 |
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 349 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 364 |
| `ForShOp04` | static | `A2Harness` | — | 466 |
| `Begin` |  | `void` | `IShowcaseScenario scenario, float loopSeconds` | 497 |
| `RunUntil` |  | `void` | `IShowcaseScenario scenario, float until, float step = 1f / 30f` | 504 |
| `Step` |  | `void` | `IShowcaseScenario scenario, float dt` | 512 |
| `Dispose` |  | `void` | — | 524 |

**Propiedades:** `Center`, `Forward`, `GroundY`, `Count`, `Log`, `Domain`, `Cues`, `Clock`, `Scheduler`, `Random`, `Anchors`, `World`

## `Assets/E_VFX/Final/View/Effects/ShOp04_SangreEscurrida/ShOp04_SangreEscurridaView.cs`

**Tipos:** `class ShOp04_SangreEscurridaView`, `class Target`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShOp04_SangreEscurridaViewConfig viewConfig` | 44 |
| `AddTarget` |  | `void` | `GameObject target` | 49 |
| `ClearTargets` |  | `void` | — | 57 |
| `EscurridoOf` |  | `float` | `int targetIndex` | 63 |
| `SecadoOf` |  | `float` | `int targetIndex` | 69 |
| `Hit` |  | `void` | `Vector3 worldPoint, float amount, float now, float mergeRadius` | 177 |
| `Tick` |  | `void` | `float now, ShOp04_SangreEscurridaViewConfig config` | 219 |
| `Reset` |  | `void` | — | 247 |

**Propiedades:** `Config`, `Targets`, `Active`, `LastDrip`, `LastDry`

## `Assets/E_VFX/Final/Config/View/Effects/ShOp04_SangreEscurridaViewConfig.cs`

**Tipos:** `class ShOp04_SangreEscurridaViewConfig`, `class ShOp04_SangreEscurridaCurves`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Drip01` | static | `float` | `float elapsed, float dripSeconds` | 52 |
| `Dry01` | static | `float` | `float elapsed, float dripSeconds, float drySeconds` | 65 |
| `Merges` | static | `bool` | `float distance, float mergeRadius` | 84 |

## `Assets/E_VFX/Final/Controller/Effects/ShTr01_VegetacionViento/ShTr01_VegetacionVientoController.cs`

**Tipos:** `struct ShTr01_VegetacionVientoControllerSettings`, `class ShTr01_VegetacionVientoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShTr01_VegetacionVientoControllerSettings` | — | 31 |
| `WithDefaults` |  | `ShTr01_VegetacionVientoControllerSettings` | — | 43 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShTr01_VegetacionVientoInstaller.cs`

**Tipos:** `class ShTr01_VegetacionVientoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShTr01_VegetacionVientoPlayTests.cs`

**Tipos:** `class ShTr01_VegetacionVientoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 49 |
| `TearDown` |  | `void` | — | 93 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 109 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 124 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 144 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 176 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 203 |
| `Unbind_ReleasesEverything` |  | `void` | — | 218 |
| `View_GlobalModeUsesWindGlobalsView` |  | `void` | — | 235 |
| `Pusher_WritesPositionAndRadius_OnlyWhenPresent` |  | `void` | — | 266 |
| `PusherMover_CrossesThePatch_AndResets` |  | `void` | — | 294 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShTr01_VegetacionVientoScenarioAsset.cs`

**Tipos:** `class ShTr01_VegetacionVientoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShTr01_VegetacionVientoTests.cs`

**Tipos:** `class ShTr01_VegetacionVientoTests`, `class FakeWorld`, `class FakeAnchors`, `class ShTr01_VegetacionVientoGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 38 |
| `TearDown` |  | `void` | — | 51 |
| `Controller_ExplosionPublishesImpulse_WithScaledRadius` |  | `void` | — | 58 |
| `Controller_WeakOrPointlessExplosion_IsIgnored` |  | `void` | — | 72 |
| `Controller_StrengthIsSaturated` |  | `void` | — | 83 |
| `Controller_BurnIsThrottled_ButAlwaysReachesOne` |  | `void` | — | 95 |
| `Controller_BurnIsPerEntity` |  | `void` | — | 113 |
| `Controller_AfterDispose_PublishesNothing` |  | `void` | — | 124 |
| `Settings_ZeroesTakeDefaults` |  | `void` | — | 137 |
| `Scenario_FitsInLoop_AndFollowsTheFicha` |  | `void` | — | 149 |
| `Scenario_Interaction_ThrowsAnotherExplosion` |  | `void` | — | 186 |
| `Chain_ScenarioGrenadeController_ImpulseArrivesAtFiveSeconds` |  | `void` | — | 199 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 261 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 269 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 273 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 277 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 282 |
| `Clear` |  | `void` | — | 287 |
| `Set` |  | `void` | `string anchorName, Vector3 position` | 303 |
| `Position` |  | `Vector3` | `string anchorName` | 308 |
| `Has` |  | `bool` | `string anchorName` | 313 |
| `Graph_VertexPositionConnected` |  | `void` | — | 342 |
| `Graph_HasSineAndDot` |  | `void` | — | 350 |
| `Graph_GroupsNotesAndGlobals` |  | `void` | — | 362 |

**Propiedades:** `Added`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShTr01_VegetacionViento/ShTr01_VegetacionVientoView.cs`

**Tipos:** `class ShTr01_VegetacionVientoView`, `class Plant`, `struct Frame`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BurnOf` |  | `float` | `EntityId id` | 73 |
| `Configure` |  | `void` | `ShTr01_VegetacionVientoViewConfig viewConfig, Transform pusherTransfor` | 87 |
| `AddTarget` |  | `void` | `GameObject target` | 93 |
| `ClearTargets` |  | `void` | — | 101 |
| `Advance` |  | `void` | `float deltaTime` | 165 |
| `ApplyFrame` |  | `void` | — | 191 |
| `ClearDrivers` |  | `void` | — | 357 |
| `SameAs` |  | `bool` | `in Frame other, float epsilon` | 377 |

**Propiedades:** `Config`, `PlantCount`, `CurrentWindStrength`

## `Assets/E_VFX/Final/Controller/Effects/ShTr02_VidrioRoto/ShTr02_VidrioRotoController.cs`

**Tipos:** `struct ShTr02_VidrioRotoControllerSettings`, `class ShTr02_VidrioRotoController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShTr02_VidrioRotoControllerSettings` | — | 28 |
| `Resolved` |  | `ShTr02_VidrioRotoControllerSettings` | — | 39 |
| `LastCrackOf` |  | `float` | `EntityId id` | 81 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShTr02_VidrioRotoInstaller.cs`

**Tipos:** `class ShTr02_VidrioRotoInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 17 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShTr02_VidrioRotoPlayTests.cs`

**Tipos:** `class ShTr02_VidrioRotoPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 45 |
| `TearDown` |  | `void` | — | 87 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 103 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 111 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 126 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 154 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 172 |
| `Unbind_ReleasesEverything` |  | `void` | — | 183 |
| `Camera_HasOpaqueTexture` |  | `void` | — | 194 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShTr02_VidrioRotoScenarioAsset.cs`

**Tipos:** `class ShTr02_VidrioRotoScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 12 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShTr02_VidrioRotoTests.cs`

**Tipos:** `class ShTr02_VidrioRotoTests`, `class FakeWorld`, `class FakeAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 35 |
| `TearDown` |  | `void` | — | 46 |
| `Controller_MapsStageToGlassCrack` |  | `void` | — | 52 |
| `Controller_LastStage_Shatters` |  | `void` | — | 66 |
| `Controller_IgnoresOtherMaterials` |  | `void` | — | 79 |
| `Controller_CrackNeverGoesBack_AndIgnoresAfterShatter` |  | `void` | — | 89 |
| `Controller_BulletOnGlass_AddsSmallStep_WithoutShatter` |  | `void` | — | 105 |
| `Controller_DirectionIsNormalized` |  | `void` | — | 122 |
| `Settings_ResolveZeroesToDefaults` |  | `void` | — | 133 |
| `Chain_ScenarioDamage_WithPublishOnEveryHit_CracksTwiceThenShatters` |  | `void` | — | 144 |
| `Chain_WithoutPublishOnEveryHit_FirstBulletIsSilent` |  | `void` | — | 168 |
| `Scenario_FitsInLoop_AndPublishesInOrder` |  | `void` | — | 181 |
| `View_WorldPointToPaneUv` |  | `void` | — | 207 |
| `View_ProgressClampsAndHandlesZeroDuration` |  | `void` | — | 219 |
| `MeshForge_ShardsAreConvexAndCoverQuad_AndMatchViewMapping` |  | `void` | — | 228 |
| `AddEntity` |  | `EntityId` | `EntityKind kind, string anchorName, float radius` | 298 |
| `SetGround` |  | `void` | `SurfaceKind surface, float height` | 306 |
| `SetSurfaceAt` |  | `void` | `string anchorName, SurfaceKind surface` | 310 |
| `PositionOf` |  | `Vector3` | `EntityId id` | 314 |
| `SetPosition` |  | `void` | `EntityId id, Vector3 worldPosition` | 319 |
| `Clear` |  | `void` | — | 324 |
| `Set` |  | `void` | `string anchorName, Vector3 position` | 340 |
| `Position` |  | `Vector3` | `string anchorName` | 345 |
| `Has` |  | `bool` | `string anchorName` | 350 |

**Propiedades:** `Added`, `Center`, `Forward`

## `Assets/E_VFX/Final/View/Effects/ShTr02_VidrioRoto/ShTr02_VidrioRotoView.cs`

**Tipos:** `class ShTr02_VidrioRotoView`, `class Pane`, `class ShTr02_VidrioRotoMath`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShTr02_VidrioRotoViewConfig viewConfig` | 38 |
| `AddTarget` |  | `void` | `GameObject target` | 44 |
| `ClearTargets` |  | `void` | — | 55 |
| `CurrentCrack` |  | `float` | `int index` | 62 |
| `CurrentShatter` |  | `float` | `int index` | 68 |
| `Reset` |  | `void` | — | 228 |
| `LocalPointToPaneUv` | static | `Vector2` | `Vector3 local, float width, float height` | 253 |
| `Progress` | static | `float` | `float now, float start, float seconds` | 261 |

**Propiedades:** `Config`, `Targets`

## `Assets/E_VFX/Final/Controller/Effects/ShTr03_Llamas/ShTr03_LlamasController.cs`

**Tipos:** `struct ShTr03_LlamasControllerSettings`, `class ShTr03_LlamasController`, `class Node`, `struct Flame`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShTr03_LlamasControllerSettings` | — | 65 |
| `WithDefaults` |  | `ShTr03_LlamasControllerSettings` | — | 88 |
| `RingCount` | static | `int` | `float radius, in ShTr03_LlamasControllerSettings settings` | 177 |
| `AreaFlameId` | static | `int` | `int areaId, int index` | 184 |

**Propiedades:** `Settings`, `ActiveFlames`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShTr03_LlamasInstaller.cs`

**Tipos:** `class ShTr03_LlamasInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 24 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShTr03_LlamasPlayTests.cs`

**Tipos:** `class ShTr03_LlamasPlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 36 |
| `TearDown` |  | `void` | — | 66 |
| `Bind_NoCue_RendersNeutral` |  | `void` | — | 77 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 84 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 102 |
| `Pool_ReturnsAfterFadeOut` |  | `IEnumerator` | — | 130 |
| `Pool_RecyclesOldest_AtTheCap` |  | `IEnumerator` | — | 149 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 167 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 188 |
| `Unbind_ReleasesEverything` |  | `void` | — | 203 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShTr03_LlamasScenarioAsset.cs`

**Tipos:** `class ShTr03_LlamasScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShTr03_LlamasTests.cs`

**Tipos:** `class ShTr03_LlamasTests`, `class ShTr03_LlamasGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 35 |
| `TearDown` |  | `void` | — | 46 |
| `Controller_DistributesFlamesInArea` |  | `void` | — | 52 |
| `Controller_RingCount_ScalesWithRadius_AndIsClamped` |  | `void` | — | 98 |
| `Controller_SameSeed_SameFlames` |  | `void` | — | 107 |
| `Controller_RestartedArea_TurnsOldFlamesOff` |  | `void` | — | 125 |
| `Controller_EntityFlame_FollowsHeat_AndGoesOut` |  | `void` | — | 140 |
| `Controller_UnregisteredNode_UsesIgnitionPoint_AndBurnedOutTurnsOff` |  | `void` | — | 166 |
| `Settings_ZeroesTakeDefaults` |  | `void` | — | 182 |
| `Scenario_FitsInLoop_AndFollowsTheFicha` |  | `void` | — | 195 |
| `Chain_IncendiaryArea_FlamesFromPoint3To4Point8` |  | `void` | — | 228 |
| `Graph_VertexPositionConnected` |  | `void` | — | 286 |
| `Graph_ChecksAndSubgraphs` |  | `void` | — | 294 |

## `Assets/E_VFX/Final/View/Effects/ShTr03_Llamas/ShTr03_LlamasView.cs`

**Tipos:** `class ShTr03_LlamasView`, `struct Slot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CardOf` |  | `FlameCardView` | `int flameId` | 37 |
| `Configure` |  | `void` | `ShTr03_LlamasViewConfig viewConfig, FlameCardView prefab` | 43 |
| `Advance` |  | `void` | `float deltaTime` | 89 |

**Propiedades:** `ActiveFlameCount`, `Config`, `IsValid`

## `Assets/E_VFX/Final/Config/View/Effects/ShTr03_LlamasViewConfig.cs`

**Tipos:** `class ShTr03_LlamasViewConfig`

**Propiedades:** `Pool`

## `Assets/E_VFX/Final/Controller/Effects/ShTr04_CharcoSangre/ShTr04_CharcoSangreController.cs`

**Tipos:** `struct ShTr04_CharcoSangreControllerSettings`, `class ShTr04_CharcoSangreController`, `class Pool`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `ShTr04_CharcoSangreControllerSettings` | — | 49 |
| `Resolved` |  | `ShTr04_CharcoSangreControllerSettings` | — | 63 |
| `BodyCenter` | static | `Vector3` | `Vector3 position, Vector3 direction, float offset` | 114 |

**Propiedades:** `Settings`, `ActiveCount`

## `Assets/E_VFX/Final/Composition/Installers/Effects/ShTr04_CharcoSangreInstaller.cs`

**Tipos:** `class ShTr04_CharcoSangreInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 26 |

## `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShTr04_CharcoSangrePlayTests.cs`

**Tipos:** `class ShTr04_CharcoSangrePlayTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 41 |
| `TearDown` |  | `void` | — | 82 |
| `Renderer_HasDecalFeature` |  | `void` | — | 98 |
| `Bind_NoCue_RendersNeutral` |  | `IEnumerator` | — | 127 |
| `Cue_ChangesPixels` |  | `IEnumerator` | — | 143 |
| `Cue_DrivesDeclaredProperties` |  | `IEnumerator` | — | 160 |
| `Pool_OwnsOneMaterialPerInstance` |  | `IEnumerator` | — | 182 |
| `Scope_Dispose_DestroysMaterials` |  | `IEnumerator` | — | 205 |
| `InactiveCue_FadesAndReturnsToPool` |  | `IEnumerator` | — | 218 |
| `Reset_RestoresInitialState` |  | `IEnumerator` | — | 233 |
| `NoErrorsInLog` |  | `IEnumerator` | — | 253 |
| `Unbind_ReleasesEverything` |  | `void` | — | 269 |

## `Assets/E_VFX/Final/Showcase/Scenarios/ShTr04_CharcoSangreScenario.cs`

**Tipos:** `class ShTr04_CharcoSangreScenario`

**Propiedades:** `Soldier`, `PoolStartsAt`

## `Assets/E_VFX/Final/Showcase/Scenarios/ShTr04_CharcoSangreScenarioAsset.cs`

**Tipos:** `class ShTr04_CharcoSangreScenarioAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `IShowcaseScenario` | — | 9 |

## `Assets/E_VFX/Final/Tests/EditMode/Effects/ShTr04_CharcoSangreTests.cs`

**Tipos:** `class ShTr04_CharcoSangreTests`, `class ShTr04_CharcoSangreGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 37 |
| `Controller_Dead_PublishesPoolUnderTheBody_OnTheGround` |  | `void` | — | 49 |
| `Controller_RadiusJitter_StaysInRange_AndVaries` |  | `void` | — | 71 |
| `Controller_NoSpatial_UsesBodyCenterAtSoldierHeight` |  | `void` | — | 88 |
| `Controller_OnlyDeadStartsAPool` |  | `void` | `SoldierState state` | 102 |
| `Controller_Gone_TurnsOffAfterLinger` |  | `void` | — | 112 |
| `Controller_Respawn_CancelsPendingTurnOff` |  | `void` | — | 134 |
| `Controller_Dispose_CancelsAndUnsubscribes` |  | `void` | — | 148 |
| `Controller_ZeroSettings_FallBackToDefaults` |  | `void` | — | 163 |
| `View_GrowEasesOut_AndAreaQuadruples` |  | `void` | — | 174 |
| `View_DriesAfterGrowing_ThenFades` |  | `void` | — | 192 |
| `View_BoxCoversTheWholePool` |  | `void` | — | 203 |
| `Scenario_FitsInLoop` |  | `void` | — | 212 |
| `Scenario_PoolGrowsFrom1_5_UnderTheLyingBody` |  | `void` | — | 223 |
| `LoadReport` |  | `void` | — | 292 |
| `Graph_IsDecal_WithPolarAndNoVectorOps` |  | `void` | — | 303 |

## `Assets/E_VFX/Final/View/Effects/ShTr04_CharcoSangre/ShTr04_CharcoSangreView.cs`

**Tipos:** `class ShTr04_CharcoSangreView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DecalOf` |  | `BloodPoolDecalView` | `int poolId` | 49 |
| `Configure` |  | `void` | `ShTr04_CharcoSangreViewConfig viewConfig, BloodPoolDecalView prefab` | 55 |

**Propiedades:** `Config`, `DecalPrefab`, `ActiveCount`

## `Assets/E_VFX/Final/Config/View/Effects/ShTr04_CharcoSangreViewConfig.cs`

**Tipos:** `class ShTr04_CharcoSangreViewConfig`, `class ShTr04_CharcoSangreCurves`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Grow01` | static | `float` | `float elapsed, float growSeconds` | 55 |
| `Dry01` | static | `float` | `float elapsed, float growSeconds, float drySeconds` | 68 |
| `Fade01` | static | `float` | `float elapsed, float fadeSeconds` | 86 |
| `BoxSize` | static | `float` | `float radius` | 97 |
| `RelativeArea` | static | `float` | `float grow01` | 106 |

## `Assets/E_VFX/Final/Tests/EditMode/Controller/SharedControllersTests.cs`

**Tipos:** `class SharedControllersTests`, `class CueSpy`, `class ProbeController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 27 |
| `Wind_StrengthIsSaturatedSpeedOverMaxSpeed` |  | `void` | `float speed, float expectedStrength` | 42 |
| `Wind_DirectionIsNormalized_AndGustIsClamped` |  | `void` | — | 55 |
| `Wind_ChangesBelowOneHundredth_AreNotRepublished` |  | `void` | — | 69 |
| `Wind_DefaultSettings_UseMaxSpeedOfTen` |  | `void` | — | 95 |
| `Wind_InvalidMaxSpeed_FallsBackToTen_WithAWarning` |  | `void` | — | 108 |
| `Wind_Dispose_StopsListening_AndIsIdempotent` |  | `void` | — | 120 |
| `Sound_MapsEachFactToItsSound_AtTheFactPosition` |  | `void` | — | 137 |
| `Sound_UsesVolumeAndPitchFromSettings` |  | `void` | — | 169 |
| `Sound_UnconfiguredSettings_FallBackToDefaults_WithAWarning` |  | `void` | — | 181 |
| `Sound_IgnoresFactsOutsideItsTable` |  | `void` | — | 194 |
| `Sound_Dispose_ReleasesAllItsSubscriptions` |  | `void` | — | 207 |
| `ControllerBase_RejectsNullDependencies` |  | `void` | — | 220 |
| `ControllerBase_Dispose_ReleasesSubscriptions_CallsOnDisposeOnce_AndRejectsNewOnes` |  | `void` | — | 230 |
| `Dispose` |  | `void` | — | 279 |
| `Listen` |  | `void` | — | 300 |

**Propiedades:** `Received`, `Last`, `DisposeHookCalls`

## `Assets/E_VFX/Final/View/Effects/Ec01_BombardeoAereo/ShellStreakView.cs`

**Tipos:** `class ShellStreakView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Launch` |  | `void` | `Vector3 from, Vector3 to, float start, float end, float stretch` | 29 |
| `Step` |  | `void` | — | 44 |
| `OnRent` |  | `void` | — | 60 |
| `OnReturn` |  | `void` | — | 68 |

**Propiedades:** `IsFlying`, `ArrivalTime`, `IsFinished`

## `Assets/E_VFX/Final/Tests/PlayMode/Showcase/ShowcaseAllStationsLoopTests.cs`

**Tipos:** `class ShowcaseAllStationsLoopTests`, `class SeedLoop`, `class LoopEntry`, `class LoopReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LoadShowcase` |  | `IEnumerator` | — | 46 |
| `Showcase_AllStationsLoop` |  | `IEnumerator` | — | 66 |

## `Assets/E_VFX/Final/Showcase/Camera/ShowcaseCameraRig.cs`

**Tipos:** `class ShowcaseCameraRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Transform cameraPivot, Camera camera` | 62 |
| `Initialize` |  | `void` | `IReadOnlyList<StationRoot> stations` | 69 |
| `SetMode` |  | `void` | `CameraRigMode mode, int focusedStationIndex` | 92 |
| `FocusOn` |  | `void` | `StationRoot station, bool instant` | 117 |
| `Snap` |  | `void` | `Vector3 position, Quaternion rotation` | 141 |
| `SetFreeInput` |  | `void` | `Vector3 move, Vector2 lookDelta, bool fast` | 152 |
| `Step` |  | `void` | `float deltaTime` | 159 |

**Propiedades:** `Mode`, `MainCamera`, `Pivot`, `Tour`, `Free`, `IsTravelling`, `TourStationIndex`, `Position`, `Rotation`

## `Assets/E_VFX/Final/Tests/PlayMode/Capture/ShowcaseCaptureTests.cs`

**Tipos:** `class ShowcaseCaptureTests`, `class MainCameraAutoRender`, `class LoopWait`, `class StationCapture`, `class CaptureSummary`, `class ShowcaseRun`, `class CaptureImageMetrics`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Showcase_CapturesEveryStation` |  | `IEnumerator` | — | 43 |
| `Dispose` |  | `void` | — | 131 |
| `LoadScene` |  | `IEnumerator` | — | 660 |
| `StepIfManual` |  | `void` | `ShowcaseDirector director` | 690 |
| `Dispose` |  | `void` | — | 698 |
| `OutputDirectory` | static | `string` | `string fallback` | 709 |
| `StationFilter` | static | `List<string>` | — | 725 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, float threshold = 0.04f` | 767 |
| `IsUniform` | static | `bool` | `Texture2D texture, float stdDevThreshold = 0.01f` | 793 |
| `MagentaFraction` | static | `float` | `Texture2D texture` | 821 |
| `MeanLuminance` | static | `float` | `Texture2D texture` | 841 |

**Propiedades:** `Director`, `Errors`

## `Assets/E_VFX/Final/Showcase/ShowcaseCompositionRoot.cs`

**Tipos:** `class ShowcaseCompositionRoot`, `class ShowcaseLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `IReadOnlyList<StationRoot> stationList, Camera camera` | 35 |
| `Initialize` |  | `void` | — | 50 |
| `Info` |  | `void` | `string message` | 91 |
| `Warn` |  | `void` | `string message` | 96 |
| `Error` |  | `void` | `string message` | 101 |

**Propiedades:** `Stations`, `MainCamera`, `IsInitialized`, `Log`

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseDirector.cs`

**Tipos:** `class ShowcaseDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShowcaseCompositionRoot compositionRoot, ShowcaseCameraRig cameraRig, ` | 74 |
| `StartShowcase` |  | `void` | — | 83 |
| `Execute` |  | `void` | `ShowcaseCommand command, int argument` | 109 |
| `Focus` |  | `void` | `int index` | 163 |
| `SetMode` |  | `void` | `ShowcaseMode mode` | 191 |
| `GotoRow` |  | `void` | `int row` | 225 |
| `SetFichasVisible` |  | `void` | `bool visible` | 238 |
| `FreeCameraInput` |  | `void` | `Vector3 move, Vector2 lookDelta, bool fast` | 252 |
| `Step` |  | `void` | `float deltaTime` | 261 |

**Propiedades:** `Stations`, `FocusedIndex`, `Focused`, `Mode`, `Paused`, `MainCamera`, `Rig`, `Policy`, `AutoStep`, `HelpVisible`, `FichasVisible`, `IsStarted`

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseHelpPanel.cs`

**Tipos:** `class ShowcaseHelpPanel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShowcaseDirector target` | 47 |
| `StatusText` |  | `string` | — | 53 |

**Propiedades:** `Visible`

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseInput.cs`

**Tipos:** `class ShowcaseInput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShowcaseDirector target` | 48 |
| `UseSource` |  | `void` | `IShowcaseInputSource source` | 54 |

**Propiedades:** `InputEnabled`, `BackendName`

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseInputMapper.cs`

**Tipos:** `class ShowcaseInputMapper`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PollCommands` | static | `void` | `IShowcaseInputSource input, IShowcaseCommandSink sink, bool freeCamera` | 21 |
| `PollFreeCamera` | static | `ShowcaseFreeCameraSample` | `IShowcaseInputSource input` | 49 |

## `Assets/E_VFX/Final/Tests/EditMode/Showcase/ShowcaseInputMapperTests.cs`

**Tipos:** `class ShowcaseInputMapperTests`, `struct Sent`, `class FakeSink`, `class FakeInput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 24 |
| `Key_PublishesItsCommand` |  | `void` | `ShowcaseKey key, ShowcaseCommand expected` | 42 |
| `LeftClick_Interacts` |  | `void` | — | 50 |
| `RightAndMiddleClick_DoNothing` |  | `void` | — | 58 |
| `ETogetherWithClick_InteractsOnce` |  | `void` | — | 67 |
| `Rows_DigitAndKeypadJumpToTheSameRow` |  | `void` | `int row` | 84 |
| `RowKeys_AreNineAndConsecutive` |  | `void` | — | 98 |
| `RowKeys8And9_JumpToTheLogroRows` |  | `void` | — | 106 |
| `FreeCamera_AAndDStopNavigating_ArrowsStillNavigate` |  | `void` | — | 120 |
| `SeveralKeysInOneFrame_KeepTheFaseUnoOrder` |  | `void` | — | 134 |
| `HeldKeys_DoNotRepeatCommands` |  | `void` | — | 146 |
| `NothingPressed_NothingSent` |  | `void` | — | 155 |
| `NullInputOrSink_DoesNotThrow` |  | `void` | — | 162 |
| `FreeCamera_MovesWithWasdAndQz` |  | `void` | — | 171 |
| `FreeCamera_OppositeKeysCancel` |  | `void` | — | 188 |
| `FreeCamera_ShiftIsFast_EitherSide` |  | `void` | — | 196 |
| `FreeCamera_MouseLooksOnlyWithTheRightButton` |  | `void` | — | 207 |
| `EveryKey_HasAnEquivalentInTheCompiledBackend_AndTheyAreDistinct` |  | `void` | — | 217 |
| `AutoBackend_NameMatchesWhatIsCreated` |  | `void` | — | 244 |
| `NullSource_ReportsNothing` |  | `void` | — | 253 |
| `ToString` |  | `string` | — | 296 |
| `Execute` |  | `void` | `ShowcaseCommand command, int argument` | 306 |
| `Down` |  | `void` | `ShowcaseKey key` | 323 |
| `Hold` |  | `void` | `ShowcaseKey key` | 329 |
| `ClickDown` |  | `void` | `int button` | 334 |
| `HoldClick` |  | `void` | `int button` | 340 |
| `Clear` |  | `void` | — | 345 |
| `KeyDown` |  | `bool` | `ShowcaseKey key` | 353 |
| `KeyHeld` |  | `bool` | `ShowcaseKey key` | 358 |
| `MouseButtonDown` |  | `bool` | `int button` | 363 |
| `MouseButtonHeld` |  | `bool` | `int button` | 368 |
| `LookDelta` |  | `Vector2` | — | 373 |

**Propiedades:** `BackendName`

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseInputSelfTest.cs`

**Tipos:** `class ShowcaseInputSelfTest`, `class Result`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` | static | `IEnumerator` | `ShowcaseDirector director, ShowcaseInput input, Result result` | 41 |
| `Run` | static | `IEnumerator` | `ShowcaseDirector director, ShowcaseInput input, Result result` | 333 |

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseInputSources.cs`

**Tipos:** `class ShowcaseInputSources`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `IShowcaseInputSource` | — | 23 |

## `Assets/E_VFX/Final/Showcase/Director/ShowcaseSmokeProbe.cs`

**Tipos:** `class ShowcaseSmokeProbe`, `class PerfEntry`, `class PerfReport`, `class LogroEntry`, `class SmokeReport`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ShowcaseDirector target` | 81 |
| `Configure` |  | `void` | `ShowcaseDirector target, ShowcaseInput showcaseInput` | 87 |
| `FolderFromCommandLine` | static | `string` | — | 112 |

**Propiedades:** `Active`

## `Assets/E_VFX/Final/Tests/PlayMode/Showcase/ShowcaseSmokeTests.cs`

**Tipos:** `class ShowcaseSmokeTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LoadShowcase` |  | `IEnumerator` | — | 33 |
| `Scene_EntersPlayWithoutErrors` |  | `IEnumerator` | — | 52 |
| `Scene_Has39StationsWithFichas` |  | `IEnumerator` | — | 65 |
| `LogroStations_SitOnRows7And8_WithTheirFicha30To39` |  | `IEnumerator` | — | 87 |
| `GotoRow_7And8_FocusTheFirstLogroStationOfEachRow` |  | `IEnumerator` | — | 123 |
| `ModesAndNavigation_ThroughCommandSink` |  | `IEnumerator` | — | 140 |
| `OneLoop_LastsLoopSeconds` |  | `IEnumerator` | — | 215 |

## `Assets/E_VFX/Final/View/Effects/Ex01_HumoBengala/SignalSmokeEmitterView.cs`

**Tipos:** `class SignalSmokeEmitterView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `VisualEffect visualEffect, Light lightComponent` | 78 |
| `Play` |  | `void` | `int flareId, in Ex01_SmokeSettings settings, Vector3 wind` | 85 |
| `Stop` |  | `void` | — | 121 |
| `SetWind` |  | `void` | `Vector3 wind` | 144 |
| `OnRent` |  | `void` | — | 250 |
| `OnReturn` |  | `void` | — | 276 |

**Propiedades:** `Effect`, `FlareLight`, `FlareId`, `IsPlaying`, `IsEmitting`, `IsStopping`, `IsEventPending`, `Settings`, `IsFinished`

## `Assets/E_VFX/Final/Model/Shared/SignalSmokeModel.cs`

**Tipos:** `struct SignalSmokeSettings`, `class SignalSmokeModel`, `class Flare`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `SignalSmokeSettings` | — | 34 |
| `Resolved` |  | `SignalSmokeSettings` | — | 45 |
| `Dispose` |  | `void` | — | 99 |

**Propiedades:** `Settings`, `ActiveCount`

## `Assets/E_VFX/Final/Composition/Installers/Models/SignalSmokeModelInstaller.cs`

**Tipos:** `class SignalSmokeModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/SignalSmokeModelTests.cs`

**Tipos:** `class SignalSmokeModelTests`, `class Spy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 30 |
| `TearDown` |  | `void` | — | 40 |
| `Request_StartsAFlare_WithPositionColorAndDuration` |  | `void` | — | 51 |
| `Request_KeepsEveryColor` |  | `void` | `SignalColor color` | 70 |
| `Flare_EndsAfterItsDuration_NotBefore` |  | `void` | — | 78 |
| `Flare_EndsExactlyOnce` |  | `void` | — | 93 |
| `Flare_IdsAreSequential_AndNeverReused` |  | `void` | — | 103 |
| `Duration_EachRequestHasItsOwn` |  | `void` | — | 118 |
| `Duration_ZeroOrInvalid_UsesTheDefaultDuration` |  | `void` | `float requested` | 135 |
| `Duration_LongerThanTheMaximum_IsCapped` |  | `void` | — | 147 |
| `Duration_TheDefaultDurationIsConfigurable` |  | `void` | — | 161 |
| `Cap_TheFifthFlare_EndsTheOldestOne_SoThereAreNeverMoreThanFour` |  | `void` | — | 175 |
| `Cap_ARecycledFlareDoesNotEndAgainWhenItsOwnTimeComes` |  | `void` | — | 197 |
| `Cap_AFlareThatExpiredFreesItsSlot_SoNothingIsRecycled` |  | `void` | — | 212 |
| `Cap_IsConfigurable` |  | `void` | — | 229 |
| `Cap_NeverMoreThanFourSimultaneous_AndEveryFlareEndsOnce_UnderRandomRequests` |  | `void` | — | 246 |
| `Settings_ZeroFields_FallBackToDefaults` |  | `void` | — | 281 |
| `Settings_DefaultDurationNeverExceedsTheMaximum` |  | `void` | — | 291 |
| `Station_Ex01_RedFlareSixSeconds_ThenGreenFlareFiveSeconds` |  | `void` | — | 305 |
| `Station_Ec01_TheBombardmentFlareRequestStartsASmokeBeforeTheShells` |  | `void` | — | 326 |
| `Dispose_CancelsEveryPendingEnd_AndReleasesTheSubscription` |  | `void` | — | 342 |
| `Dispose_IsIdempotent` |  | `void` | — | 359 |
| `Constructor_RejectsNullDependencies` |  | `void` | — | 366 |
| `Dispose` |  | `void` | — | 424 |

**Propiedades:** `Last`

## `Assets/E_VFX/Final/Rendering/Outline/SilhouetteOutlineFeature.cs`

**Tipos:** `class SilhouetteOutlineFeature`, `class OutlinePassUtil`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` |  | `void` | — | 79 |
| `AddRenderPasses` |  | `void` | `ScriptableRenderer renderer, ref RenderingData renderingData` | 87 |
| `ShouldEnqueue` | static | `bool` | `CameraType cameraType, bool hasSettings, int activeTargets, bool mater` | 143 |
| `RadiusToUv` | static | `Vector4` | `float thicknessPx, float edgeSoftnessPx, int targetWidth, int targetHe` | 158 |
| `ComputeMaskSize` | static | `void` | `int targetWidth, int targetHeight, int maxHeight, out int width, out i` | 167 |
| `BindCameraTargets` | static | `void` | `CommandBuffer cmd, ref RenderingData renderingData` | 221 |
| `CreateShaderTags` | static | `List<ShaderTagId>` | — | 229 |
| `PushFrameGlobals` | static | `void` | `RasterCommandBuffer cmd, in OutlineFrameData data, Vector4 texel` | 241 |
| `PushFrameGlobals` | static | `void` | `CommandBuffer cmd, in OutlineFrameData data, Vector4 texel` | 244 |
| `ShaderColor` | static | `Vector4` | `Color color` | 262 |
| `HasCameraTargets` | static | `bool` | `UniversalResourceData resources` | 272 |
| `OverrideDrawing` | static | `DrawingSettings` | `List<ShaderTagId> tags, UniversalRenderingData renderingData, Universa` | 281 |
| `CreateRendererList` | static | `RendererListHandle` | `RenderGraph renderGraph, in CullingResults cullResults, in DrawingSett` | 298 |
| `OverrideDrawing` | static | `DrawingSettings` | `ScriptableRenderPass pass, List<ShaderTagId> tags, ref RenderingData r` | 314 |

**Propiedades:** `MarkMaterial`, `FillMaterial`, `MaskMaterial`, `HaloMaterial`, `PassEvent`, `MaterialsReady`, `EnqueuedPassCount`

## `Assets/E_VFX/Final/Game/UI/Model/SliderFormatter.cs`

**Tipos:** `class SliderFormatter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Format` | static | `string` | `SliderFormat format, float value` | 10 |

## `Assets/E_VFX/Final/Model/Shared/SoldierLifecycleModel.cs`

**Tipos:** `struct SoldierLifecycleSettings`, `class SoldierLifecycleModel`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `SoldierLifecycleSettings` | — | 43 |
| `Resolved` |  | `SoldierLifecycleSettings` | — | 55 |
| `TryGetState` |  | `bool` | `EntityId id, out SoldierState state` | 116 |
| `Dispose` |  | `void` | — | 128 |
| `CancelPending` |  | `void` | — | 291 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Models/SoldierLifecycleModelInstaller.cs`

**Tipos:** `class SoldierLifecycleModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/SoldierLifecycleModelTests.cs`

**Tipos:** `class SoldierLifecycleModelTests`, `class Spy`, `class StateSpy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 32 |
| `TearDown` |  | `void` | — | 43 |
| `Hit_AliveSoldierTakingANonLethalHit_GoesToHit_ThenBackToAlive` |  | `void` | — | 53 |
| `Hit_ReportsItsDuration_AndTheDirectionAndCauseOfTheDamage` |  | `void` | — | 70 |
| `Hit_ASecondHitWhileHit_RestartsTheHitTimer` |  | `void` | — | 87 |
| `Hit_ALethalDamageDoesNotPassThroughHit` |  | `void` | — | 104 |
| `Hit_DoesNotRepeatAnAliveEventWhenTheHitTimerWasCancelledByDeath` |  | `void` | — | 115 |
| `Death_FollowsFalling_Dead_Dissolving_Gone_WithTheConfiguredDurations` |  | `void` | — | 130 |
| `Death_WithDefaultSettings_MatchesTheEc04Timeline` |  | `void` | — | 152 |
| `Death_EachStateCarriesPositionDirectionAndCauseOfTheDeath` |  | `void` | — | 168 |
| `Death_FallingIsPublishedImmediately_NotAfterADelay` |  | `void` | — | 188 |
| `Death_GonePublishesEntityDespawned_ExactlyOnce_AndStopsTrackingTheSoldier` |  | `void` | — | 199 |
| `Death_AfterAStalledFrame_TheNextFramesCatchUpEveryStateInOrder` |  | `void` | — | 216 |
| `Death_ASecondEntityDiedForTheSameSoldier_IsIgnored` |  | `void` | — | 235 |
| `DeadSoldier_IgnoresDamageInEveryStageOfTheDeath` |  | `void` | `float secondsAfterDeath` | 252 |
| `DeadSoldier_AfterGone_IgnoresDamageToo` |  | `void` | — | 266 |
| `Tracking_OnlySoldiersEnemiesAndAlliesHaveALifecycle` |  | `void` | `EntityKind kind, bool tracked` | 288 |
| `Tracking_UnknownEntities_AreIgnored` |  | `void` | — | 298 |
| `Tracking_SoldiersAreIndependent` |  | `void` | — | 308 |
| `Tracking_SpawnPublishesNothing` |  | `void` | — | 321 |
| `Tracking_RespawnWithTheSameId_CancelsTheOldChain` |  | `void` | — | 330 |
| `Despawn_FromOutside_CancelsThePendingStates_AndPublishesNoDespawnOfItsOwn` |  | `void` | — | 347 |
| `Settings_ZeroFields_FallBackToDefaults` |  | `void` | — | 366 |
| `Settings_AllowEveryDurationToBeTuned` |  | `void` | — | 377 |
| `Integration_WithVitals_Ec04_NonLethalShotThenLethalShot` |  | `void` | — | 394 |
| `Integration_WithVitals_ShotsAfterDeathProduceNoNewState` |  | `void` | — | 413 |
| `Station_ShEl03_FallBleedAndDissolveDurationsOfTheStation` |  | `void` | — | 428 |
| `Dispose_CancelsEveryPendingStateChange_AndReleasesTheSubscriptions` |  | `void` | — | 446 |
| `Dispose_IsIdempotent` |  | `void` | — | 462 |
| `Constructor_RejectsNullDependencies` |  | `void` | — | 469 |
| `Dispose` |  | `void` | — | 535 |
| `Clear` |  | `void` | — | 561 |
| `Dispose` |  | `void` | — | 568 |

## `Assets/E_VFX/Final/Audio/Runtime/SoundBankAsset.cs`

**Tipos:** `class SoundBankAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryGet` |  | `bool` | `SoundId id, out SoundRule rule` | 37 |
| `Set` |  | `void` | `SoundRule[] newRules, int totalVoices, int loops` | 57 |

**Propiedades:** `MaxTotalVoices`, `MaxLoops`, `Rules`

## `Assets/E_VFX/Final/Audio/Runtime/SoundBankPlan.cs`

**Tipos:** `class SoundBankPlan`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Find` | static | `PlannedSound` | `SoundId id` | 39 |
| `AllClipNames` | static | `HashSet<string>` | — | 54 |
| `CreateRules` | static | `SoundRule[]` | `SoundBankProfile profile, Func<string, AudioClip> loadClip, Func<Audio` | 73 |

**Propiedades:** `All`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Audio/SoundBankPlanTests.cs`

**Tipos:** `class SoundBankPlanTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EverySoundId_HasExactlyOnePlannedRow` |  | `void` | — | 26 |
| `EveryActiveSound_HasClipsOrAWorkingFallback` |  | `void` | — | 44 |
| `Showcase_HasEverythingOn` |  | `void` | — | 77 |
| `Game_PlaysTheSoundsOfAnnexE42_AndSilencesTheNativeDuplicates` |  | `void` | — | 86 |
| `Loops_AreMarkedAndOneShotsAreNot` |  | `void` | — | 118 |
| `Rules_AreInsideTheirRanges` |  | `void` | — | 131 |
| `ClipNames_UseThePrefixAndNeverRepeatInsideARow` |  | `void` | — | 146 |
| `ExtraClips_AreNotUsedByAnySoundId` |  | `void` | — | 165 |
| `CreateRules_KeepsTheRowOrderAndCounts` |  | `void` | — | 177 |

## `Assets/E_VFX/Final/Controller/Shared/SoundCueController.cs`

**Tipos:** `struct SoundCueControllerSettings`, `class SoundCueController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `SoundCueControllerSettings` | — | 32 |

## `Assets/E_VFX/Final/Composition/Installers/Shared/SoundCueInstaller.cs`

**Tipos:** `class SoundCueInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 27 |

## `Assets/E_VFX/Final/Audio/Runtime/SoundRule.cs`

**Tipos:** `class SoundRule`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LengthOf` |  | `float` | `int index` | 78 |

**Propiedades:** `ClipCount`

## `Assets/E_VFX/Final/Config/View/Shared/SoundTable.cs`

**Tipos:** `struct SoundEntry`, `class SoundTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `SoundEntry` | `SoundId id, AudioClip clip` | 56 |
| `TryGet` |  | `bool` | `SoundId id, out SoundEntry entry` | 88 |
| `SetEntries` |  | `void` | `SoundEntry[] newEntries` | 107 |
| `SetMaxVoices` |  | `void` | `int voices` | 113 |

**Propiedades:** `Entries`, `MaxVoices`

## `Assets/E_VFX/Final/View/Base/SoundView.cs`

**Tipos:** `class SoundView`, `struct Voice`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetTable` |  | `void` | `SoundTable value` | 36 |

**Propiedades:** `PlayedCount`, `VoiceCount`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpActors.cs`

**Tipos:** `class SpActors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Find` | static | `Soldier` | `int soldierId` | 18 |
| `Center` | static | `Vector3` | `Soldier soldier` | 24 |
| `TryShot` | static | `bool` | `int attackerId, Vector3 point, out Vector3 direction, out float distan` | 33 |
| `ShotDirection` | static | `Vector3` | `int attackerId, Vector3 point` | 51 |

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpAircraftHook.cs`

**Tipos:** `class SpAircraftHook`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 31 |

**Propiedades:** `Aircraft`, `Target`

## `Assets/E_VFX/Final/Integration/SP/Probes/SpAmmoPickupProbe.cs`

**Tipos:** `class SpAmmoPickupProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 32 |

## `Assets/E_VFX/Final/Integration/SP/Probes/SpAreaFireProbe.cs`

**Tipos:** `class SpAreaFireProbe`, `struct Area`, `struct Catching`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 68 |

**Propiedades:** `ActiveAreas`

## `Assets/E_VFX/Final/Integration/SP/Audio/SpAudioMapping.cs`

**Tipos:** `class SpAudioMapping`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToChannel` | static | `SfxChannel` | `AudioChannel channel` | 11 |
| `ToProfile` | static | `PerfilEspacial` | `AudioSpatial spatial` | 22 |

## `Assets/E_VFX/Final/Integration/SP/Audio/SpAudioSink.cs`

**Tipos:** `class SpAudioSink`, `class LoopVoice`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PlayOneShot` |  | `bool` | `AudioClip clip, Vector3 position, AudioChannel channel, AudioSpatial s` | 39 |
| `SetLoop` |  | `void` | `int key, AudioClip clip, Vector3 position, AudioChannel channel, float` | 52 |
| `StopLoop` |  | `void` | `int key` | 95 |
| `StopAllLoops` |  | `void` | — | 108 |
| `RefreshGains` |  | `void` | — | 119 |
| `Dispose` |  | `void` | — | 131 |

**Propiedades:** `LoopCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpAudioWiring.cs`

**Tipos:** `class SpAudioWiring`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryCreate` | static | `SpAudioWiring` | `ScriptableObject bank` | 35 |
| `Start` |  | `void` | `Scope scope` | 41 |
| `RefreshGains` |  | `void` | — | 52 |
| `Dispose` |  | `void` | — | 57 |

**Propiedades:** `Sink`, `Started`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpBallisticsAdapter.cs`

**Tipos:** `class SpBallisticsAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Flush` |  | `void` | `float now` | 49 |
| `Dispose` |  | `void` | — | 63 |
| `ClassOf` | static | `EnvironmentHitClass` | `EnvironmentHitKind kind` | 129 |

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpBossTankHook.cs`

**Tipos:** `class SpBossTankHook`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 30 |

**Propiedades:** `Tank`, `Target`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpBridgeBootstrap.cs`

**Tipos:** `class SpBridgeBootstrap`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddPortSource` | static | `void` | `IPortSource source` | 54 |
| `RemovePortSource` | static | `void` | `IPortSource source` | 62 |
| `Evaluate` | static | `void` | — | 68 |

**Propiedades:** `Host`, `Panel`, `IsRunning`, `IsListening`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpBridgeContext.cs`

**Tipos:** `class SpBridgeContext`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetWorldMemory` |  | `void` | — | 79 |
| `Clear` |  | `void` | — | 88 |

**Propiedades:** `Commands`, `Clock`, `Ids`, `Surfaces`, `Settings`, `SceneName`, `Track`, `HasTrack`, `Explosions`, `Impacts`, `Stages`, `Fire`, `Glass`, `ObjectiveIndex`, `Now`

## `Assets/E_VFX/Final/Integration/SP/Effects/SpBridgeExtensions.cs`

**Tipos:** `class SpBridgeExtensions`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Find` | static | `ISpBridgeExtension[]` | `GameObject root` | 17 |
| `SurfaceClassifierOf` | static | `SurfaceClassifier` | `ISpBridgeExtension[] extensions` | 23 |
| `DecorateTuning` | static | `IEffectTuning` | `ISpBridgeExtension[] extensions, IEffectTuning tuning, SpCheckEffectsM` | 50 |
| `BeforeBuild` | static | `void` | `ISpBridgeExtension[] extensions, SpExtensionBuild build` | 74 |
| `AfterBuild` | static | `void` | `ISpBridgeExtension[] extensions, SpExtensionAttach attach` | 94 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpBridgeHost.cs`

**Tipos:** `class SpBridgeHost`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Run` |  | `void` | `SpHostSetup setup` | 53 |
| `OnSectorLoaded` |  | `void` | `Scene scene` | 67 |
| `Shutdown` |  | `void` | — | 80 |

**Propiedades:** `SceneName`, `IsRunning`, `Root`, `Context`, `Parts`, `CameraBinder`, `Materials`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpBridgeParts.cs`

**Tipos:** `class SpBridgeParts`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `object part, float period` | 91 |
| `Sample` |  | `void` | `float now` | 120 |
| `Flush` |  | `void` | `float now` | 144 |
| `NotifyWorldChanged` |  | `void` | — | 160 |
| `Dispose` |  | `void` | — | 168 |

**Propiedades:** `Player`, `Phase`, `Performance`, `ProbeCount`, `OwnedCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpBridgeSettings.cs`

**Tipos:** `struct SpBridgeSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Standard` | static | `SpBridgeSettings` | — | 63 |
| `Resolved` |  | `SpBridgeSettings` | — | 69 |
| `ToString` |  | `string` | — | 86 |

**Propiedades:** `IsValid`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpCameraBinder.cs`

**Tipos:** `class SpCameraBinder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Refresh` |  | `bool` | — | 41 |
| `Release` |  | `void` | — | 80 |

**Propiedades:** `Bound`, `BoundIndex`, `Cameras`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpChargeHooks.cs`

**Tipos:** `class SpChargeHooks`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Attach` |  | `void` | `CargaExplosiva charge` | 43 |
| `Attach` |  | `void` | `OperacionTerminal terminal` | 53 |
| `Prune` |  | `void` | `bool all` | 63 |
| `Dispose` |  | `void` | — | 87 |

**Propiedades:** `ChargeCount`, `TerminalCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpCheckSession.cs`

**Tipos:** `class SpCheckSession`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ParseEffectsMode` | static | `SpCheckEffectsMode` | `string value` | 45 |

**Propiedades:** `IntegrationOff`, `EffectsMode`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpCodeInstallerAsset.cs`

**Tipos:** `class SpCodeInstallerAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Wrap` | static | `SpCodeInstallerAsset` | `IInstaller inner` | 26 |
| `Install` |  | `void` | `IInstallContext context` | 40 |

**Propiedades:** `Inner`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpCombatAdapter.cs`

**Tipos:** `class SpCombatAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Flush` |  | `void` | `float now` | 59 |
| `Dispose` |  | `void` | — | 89 |

**Propiedades:** `PendingCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpCommandPublisher.cs`

**Tipos:** `class SpCommandPublisher`

**Propiedades:** `Published`, `Dropped`, `IsMuted`

## `Assets/E_VFX/Final/Integration/SP/UI/SpControlDresser.cs`

**Tipos:** `class SpControlDresser`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DressSlider` |  | `void` | `SliderParts parts` | 15 |
| `DressToggle` |  | `bool` | `ToggleParts parts` | 21 |
| `DressButton` |  | `void` | `Button button, bool primary` | 28 |

## `Assets/E_VFX/Final/Integration/SP/Ports/SpCueGateObserverRelay.cs`

**Tipos:** `class SpCueGateObserverRelay`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnCuePassed` |  | `void` | `string effectCode, Type cueType` | 18 |
| `OnCueReleased` |  | `void` | `string effectCode, Type cueType` | 27 |
| `OnCueBlocked` |  | `void` | `string effectCode, Type cueType` | 32 |

**Propiedades:** `Target`

## `Assets/E_VFX/Final/Integration/SP/Cursada/SpCursadaShowcase.cs`

**Tipos:** `class SpCursadaShowcase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsRequested` | static | `bool` | `string sceneName` | 44 |
| `Sample` |  | `void` | `float now` | 61 |
| `Dispose` |  | `void` | — | 117 |

**Propiedades:** `Worlds`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpDestructibleAdapter.cs`

**Tipos:** `class SpDestructibleAdapter`, `struct Pending`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Flush` |  | `void` | `float now` | 61 |
| `Dispose` |  | `void` | — | 74 |

**Propiedades:** `PendingCount`

## `Assets/E_VFX/Final/Integration/SP/Effects/Dressing/SpDressingArtillery.cs`

**Tipos:** `class SpDressingArtillery`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now, SegmentMask segment` | 40 |
| `Dispose` |  | `void` | — | 68 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Dressing/SpDressingCorpses.cs`

**Tipos:** `class SpDressingCorpses`, `class Body`, `struct Falling`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 62 |
| `Dispose` |  | `void` | — | 84 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Dressing/SpDressingMeshes.cs`

**Tipos:** `class SpDressingMeshes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `GroundY` | static | `float` | `Vector3 point` | 17 |
| `GroundDisc` | static | `Mesh` | `Vector3 center, float radius` | 43 |
| `Pane` | static | `Mesh` | `float width, float height` | 92 |
| `Box` | static | `Mesh` | `Vector3 size` | 109 |

## `Assets/E_VFX/Final/Integration/SP/UI/SpEffectPreview.cs`

**Tipos:** `class SpEffectPreview`, `enum Recipe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `ICueBus cues, IDomainBus domain` | 33 |
| `CanPreview` |  | `bool` | `string effectCode` | 39 |
| `Preview` |  | `PreviewResult` | `string effectCode` | 44 |

## `Assets/E_VFX/Final/Integration/SP/UI/SpEffectsPanelHost.cs`

**Tipos:** `class SpEffectsPanelHost`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` | static | `SpEffectsPanelHost` | `SettingsService service, ICueBus cues, IDomainBus domain` | 36 |
| `Rebind` |  | `void` | `ICueBus cues, IDomainBus domain` | 61 |
| `OnWorldChanged` |  | `void` | — | 74 |
| `OpenFromPause` |  | `void` | — | 80 |
| `ToggleFromHotkey` |  | `void` | — | 86 |

**Propiedades:** `Controller`, `View`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpEntityIds.cs`

**Tipos:** `class SpEntityIds`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForSoldier` | static | `EntityId` | `int soldierId` | 26 |
| `ForSoldier` | static | `EntityId` | `global::SP.Actors.Soldier soldier` | 32 |
| `For` |  | `EntityId` | `Component component` | 38 |
| `TryGet` |  | `bool` | `Component component, out EntityId id` | 56 |
| `Release` |  | `EntityId` | `Component component` | 62 |
| `TryGetTransform` |  | `bool` | `EntityId id, out Transform transform` | 74 |
| `Clear` |  | `void` | — | 86 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpExplosionAdapter.cs`

**Tipos:** `class SpExplosionAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Flush` |  | `void` | `float now` | 53 |
| `Dispose` |  | `void` | — | 75 |

**Propiedades:** `AgonizingCount`

## `Assets/E_VFX/Final/Integration/SP/Effects/SpExtensionAttach.cs`

**Tipos:** `class SpExtensionAttach`

**Propiedades:** `Context`, `Root`, `Parts`, `Scene`

## `Assets/E_VFX/Final/Integration/SP/Effects/SpExtensionBuild.cs`

**Tipos:** `class SpExtensionBuild`

**Propiedades:** `Scene`, `Installers`, `Views`, `Created`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpFireBarrel.cs`

**Tipos:** `class SpFireBarrel`

**Propiedades:** `Visual`, `Marker`, `Since`, `Announced`

## `Assets/E_VFX/Final/Integration/SP/Probes/SpFireProbe.cs`

**Tipos:** `class SpFireProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 34 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpFireWatch.cs`

**Tipos:** `class SpFireWatch`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BarrelAt` |  | `SpFireBarrel` | `int index` | 36 |
| `VegetationAt` |  | `ObstacleMarker` | `int index` | 38 |
| `WatchBarrel` |  | `void` | `ObstacleMarker marker, float now` | 41 |
| `ForgetBarrelAt` |  | `void` | `int index` | 49 |
| `WatchVisualBarrel` |  | `void` | `ObstacleMarker marker, float now` | 52 |
| `MarkBurned` |  | `bool` | `ObstacleMarker marker` | 73 |
| `HasBurned` |  | `bool` | `ObstacleMarker marker` | 75 |
| `IsBarrelBlast` |  | `bool` | `ObstacleMarker marker` | 82 |
| `NoteVegetation` |  | `void` | `ObstacleMarker marker` | 88 |
| `ClearVegetation` |  | `void` | — | 96 |
| `Clear` |  | `void` | — | 98 |

**Propiedades:** `BarrelCount`, `VegetationCount`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpFixedEffectTuning.cs`

**Tipos:** `class SpFixedEffectTuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsEnabled` |  | `bool` | `string effectCode` | 23 |
| `Intensity` |  | `float` | `string effectCode` | 25 |

**Propiedades:** `AllEnabled`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpFrameSampler.cs`

**Tipos:** `class SpFrameSampler`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Begin` |  | `void` | `float now` | 72 |
| `Frame` |  | `void` | `float unscaledDeltaSeconds, float now` | 101 |
| `End` |  | `PerfRun` | `string segment, string mode, string source, int repetition` | 160 |
| `FramesCsv` |  | `string` | — | 198 |
| `Dispose` |  | `void` | — | 200 |

**Propiedades:** `Counters`, `IsRunning`, `FrameCount`, `Seconds`, `Peak`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpGameInstallers.cs`

**Tipos:** `class SpGameInstallers`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddDefaults` | static | `void` | `List<InstallerAsset> into, List<Object> created` | 30 |

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpGlassAdapter.cs`

**Tipos:** `class SpGlassAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 40 |
| `PublishShatter` | static | `void` | `SpBridgeContext context, EntityId pane, Vector3 point, Vector3 directi` | 78 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpGlassPanes.cs`

**Tipos:** `class SpGlassPanes`, `class Pane`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `EntityId id, Collider collider, Vector3 center, Vector3 normal` | 33 |
| `TryHit` |  | `bool` | `Vector3 point, out EntityId id, out bool shatter` | 39 |
| `TryNearest` |  | `bool` | `Vector3 point, float reach, out EntityId id, out Vector3 center, out V` | 65 |
| `ResetHits` |  | `void` | — | 95 |
| `Clear` |  | `void` | — | 108 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpGrenadeAdapter.cs`

**Tipos:** `class SpGrenadeAdapter`, `struct Track`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 53 |
| `Dispose` |  | `void` | — | 82 |

**Propiedades:** `TrackedCount`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpHighlightAdapter.cs`

**Tipos:** `class SpHighlightAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 33 |

**Propiedades:** `Current`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpInstanceHooks.cs`

**Tipos:** `class SpInstanceHooks`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 38 |
| `OnWorldChanged` |  | `void` | — | 43 |
| `Dispose` |  | `void` | — | 48 |

**Propiedades:** `HookCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpIntegrationSwitch.cs`

**Tipos:** `class SpIntegrationSwitch`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetOverride` | static | `void` | `bool on` | 66 |
| `ClearOverride` | static | `void` | — | 79 |
| `HasOffArgument` | static | `bool` | `string[] args` | 91 |

**Propiedades:** `OffByCommandLine`, `HasOverride`, `HardOff`, `IsOn`

## `Assets/E_VFX/Final/Integration/SP/Effects/Dressing/SpLevelDressing.cs`

**Tipos:** `class SpLevelDressing`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 77 |
| `Dispose` |  | `void` | — | 116 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Tuning/SpLevelEffectTuning.cs`

**Tipos:** `class SpLevelEffectTuning`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AttachClock` |  | `void` | `IClock clock` | 49 |
| `SetSegment` |  | `void` | `SegmentMask segment` | 54 |
| `SetMobile` |  | `void` | `bool mobile` | 65 |
| `Factor` |  | `float` | `string effectCode` | 71 |
| `IsEnabled` |  | `bool` | `string effectCode` | 76 |
| `Intensity` |  | `float` | `string effectCode` | 81 |

**Propiedades:** `Inner`, `Scene`, `Segment`, `Mobile`, `SecondsInSegment`

## `Assets/E_VFX/Final/Integration/SP/Effects/SpLevelEffects.cs`

**Tipos:** `class SpLevelEffects`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `SpLevelSceneEntry[] sceneEntries, SpTargetedViewEntry[] targeted, Leve` | 80 |
| `ConfigureDressing` |  | `void` | `SpDressingMaterials materials` | 90 |
| `CreateSurfaceClassifier` |  | `SurfaceClassifier` | — | 95 |
| `DecorateTuning` |  | `IEffectTuning` | `IEffectTuning inner, SpCheckEffectsMode mode, string sceneName` | 100 |
| `BeforeBuild` |  | `void` | `SpExtensionBuild build` | 111 |
| `AfterBuild` |  | `void` | `SpExtensionAttach attach` | 140 |
| `ProfileFor` |  | `TramoProfile` | `SegmentMask segment` | 179 |

**Propiedades:** `Scenes`, `TargetedViews`, `Profiles`, `SwapRules`, `SurfaceRules`, `Dressing`, `LastParts`

## `Assets/E_VFX/Final/Integration/SP/Effects/SpLevelEffectsParts.cs`

**Tipos:** `class SpLevelEffectsParts`

**Propiedades:** `Tuning`, `Segments`, `Outline`, `Pickups`, `Registration`, `Swapper`, `Targeted`

## `Assets/E_VFX/Final/Integration/SP/Effects/Tuning/SpLevelSegmentListener.cs`

**Tipos:** `class SpLevelSegmentListener`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `ISpSegmentAware part` | 38 |
| `Sample` |  | `void` | `float now` | 46 |
| `Dispose` |  | `void` | — | 51 |

**Propiedades:** `Current`

## `Assets/E_VFX/Final/Integration/SP/Effects/Profiles/SpLevelSegmentSettingsFactory.cs`

**Tipos:** `class SpLevelSegmentSettingsFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `LevelSegmentSettings` | `in TramoProfile bosque, in TramoProfile ruta, in TramoProfile ciudad` | 13 |
| `ToSegment` | static | `SegmentProfile` | `in TramoProfile profile` | 23 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Scenes/SpLoadedScenes.cs`

**Tipos:** `class SpLoadedScenes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CollectIntegrated` | static | `void` | `Scene main, List<Scene> into` | 16 |
| `SegmentOf` | static | `SegmentMask` | `Scene scene` | 56 |

## `Assets/E_VFX/Final/Integration/SP/Materials/SpMaterialSwapper.cs`

**Tipos:** `class SpMaterialSwapper`, `class Swap`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CountFor` |  | `int` | `string sceneName` | 54 |
| `ApplyScene` |  | `int` | `Scene scene` | 69 |
| `RefreshEffect` |  | `void` | `string effectCode` | 96 |
| `RestoreAll` |  | `void` | — | 115 |

**Propiedades:** `SwappedRenderers`, `TableCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpMetricsHarness.cs`

**Tipos:** `class SpMetricsHarness`

**Propiedades:** `IsRunning`, `IsRunning`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpMetricsRoute.cs`

**Tipos:** `class SpMetricsRoute`, `enum Phase`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` |  | `void` | `float now, float unscaledDeltaSeconds` | 81 |
| `ReportDegradationLevel` |  | `void` | `int level` | 151 |
| `Dispose` |  | `void` | — | 167 |

**Propiedades:** `Status`, `Finished`, `OutputDirectory`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpMissionState.cs`

**Tipos:** `class SpMissionState`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RawPhase` | static | `int` | `MissionTrack track` | 25 |
| `TryObjectivePosition` | static | `bool` | `MissionTrack track, int objectiveIndex, out Vector3 position` | 42 |
| `Kills` | static | `int` | — | 61 |
| `Headshots` | static | `int` | — | 67 |
| `MissionSeconds` | static | `float` | — | 73 |

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpObjectiveAdapter.cs`

**Tipos:** `class SpObjectiveAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 41 |
| `Publish` | static | `void` | `SpBridgeContext context, SubObjectiveKind kind, SubObjectiveStage stag` | 50 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Outline/SpOutlineLinker.cs`

**Tipos:** `class SpOutlineLinker`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnSegmentChanged` |  | `void` | `SegmentMask segment, in TramoProfile profile` | 76 |
| `Sample` |  | `void` | `float now` | 83 |
| `Dispose` |  | `void` | — | 88 |

**Propiedades:** `KnownCount`, `LinkedCount`

## `Assets/E_VFX/Final/Integration/SP/Probes/SpOutlineObjectives.cs`

**Tipos:** `class SpOutlineObjectives`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddTo` |  | `void` | `OutlineTargetTracker tracker` | 30 |

## `Assets/E_VFX/Final/Integration/SP/Probes/SpOutlineProbe.cs`

**Tipos:** `class SpOutlineProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 47 |
| `Dispose` |  | `void` | — | 85 |

**Propiedades:** `RegisteredCount`

## `Assets/E_VFX/Final/Integration/SP/UI/SpPanelInput.cs`

**Tipos:** `class SpPanelInput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetPanelOpen` |  | `void` | `bool open` | 42 |
| `Dispose` |  | `void` | — | 63 |

## `Assets/E_VFX/Final/Integration/SP/UI/SpPanelStyle.cs`

**Tipos:** `class SpPanelStyle`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `OptionsStyle` | — | 10 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Materials/SpPassMaterialOverride.cs`

**Tipos:** `class SpPassMaterialOverride`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ScriptableRendererData data, string passFeatureName, Material gameMate` | 26 |

**Propiedades:** `FeatureName`, `Material`

## `Assets/E_VFX/Final/Integration/SP/UI/SpPauseButtonPlacer.cs`

**Tipos:** `class SpPauseButtonPlacer`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Rebuild` |  | `void` | `CanvasUpdate executing` | 34 |
| `LayoutComplete` |  | `void` | — | 42 |
| `GraphicUpdateComplete` |  | `void` | — | 46 |
| `IsDestroyed` |  | `bool` | — | 50 |
| `Place` |  | `void` | — | 56 |

**Propiedades:** `Source`

## `Assets/E_VFX/Final/Integration/SP/UI/SpPauseMenuHook.cs`

**Tipos:** `class SpPauseMenuHook`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryInstall` |  | `bool` | — | 41 |
| `Dispose` |  | `void` | — | 87 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpPerformanceGovernor.cs`

**Tipos:** `class SpPerformanceGovernor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Wrap` |  | `IEffectTuning` | `IEffectTuning inner` | 44 |
| `Sample` |  | `void` | `float now` | 46 |

**Propiedades:** `Governor`, `EffectiveQuotas`

## `Assets/E_VFX/Final/Integration/SP/Probes/SpPhaseProbe.cs`

**Tipos:** `class SpPhaseProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RequestResync` |  | `void` | — | 45 |
| `Sample` |  | `void` | `float now` | 50 |

**Propiedades:** `HasTracker`, `CurrentPhase`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpPickupAdapter.cs`

**Tipos:** `class SpPickupAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 30 |

## `Assets/E_VFX/Final/Integration/SP/Effects/Probes/SpPickupOutlineProbe.cs`

**Tipos:** `class SpPickupOutlineProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 42 |
| `Dispose` |  | `void` | — | 59 |

**Propiedades:** `RegisteredCount`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpPlayerAdapter.cs`

**Tipos:** `class SpPlayerAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 33 |
| `Forget` |  | `void` | — | 39 |
| `Dispose` |  | `void` | — | 44 |

**Propiedades:** `Current`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpPlayerLookup.cs`

**Tipos:** `class SpPlayerLookup`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Possessed` | static | `Soldier` | — | 18 |
| `KindOf` | static | `EntityKind` | `Soldier soldier, Soldier player` | 25 |

## `Assets/E_VFX/Final/Integration/SP/Ports/SpPortRegistryGuard.cs`

**Tipos:** `class SpPortRegistryGuard`

**Propiedades:** `Skipped`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpPortsProvider.cs`

**Tipos:** `class SpPortsProvider`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `SpWorldPorts world, SettingsService settings, SpCheckEffectsMode mode,` | 54 |
| `TuningFor` | static | `IEffectTuning` | `SpCheckEffectsMode mode, IEffectTuning player` | 66 |
| `ReplaceTuning` |  | `void` | `IEffectTuning tuning` | 77 |
| `Register` |  | `void` | `IPortRegistry registry` | 82 |

**Propiedades:** `EffectTuning`, `EffectsMode`, `GateRelay`, `SkippedPorts`

## `Assets/E_VFX/Final/Integration/SP/Effects/Materials/SpPrefabMaterialSwapper.cs`

**Tipos:** `class SpPrefabMaterialSwapper`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Apply` |  | `int` | `GameObject root, string effectCode, Scene scene` | 59 |
| `Sample` |  | `void` | `float now` | 95 |
| `ForgetScene` |  | `void` | `Scene scene` | 115 |
| `RestoreAll` |  | `int` | — | 129 |
| `Dispose` |  | `void` | — | 153 |

**Propiedades:** `SwappedCount`, `TrackedCount`, `Deferred`, `RejectedForFade`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpProbeSlot.cs`

**Tipos:** `class SpProbeSlot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsDue` |  | `bool` | `float now` | 30 |
| `Ran` |  | `void` | `float now` | 32 |
| `Fault` |  | `void` | — | 37 |

**Propiedades:** `Probe`, `Period`, `Next`, `Faulted`

## `Assets/E_VFX/Final/Integration/SP/Effects/Adapters/SpRegistrationAdapter.cs`

**Tipos:** `class SpRegistrationAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnWorldChanged` |  | `void` | — | 55 |
| `Sample` |  | `void` | `float now` | 67 |
| `Dispose` |  | `void` | — | 84 |

**Propiedades:** `FlammablesRegistered`, `DestructiblesRegistered`, `SoldiersRegistered`

## `Assets/E_VFX/Final/Integration/SP/Effects/Tuning/SpRenderPipelineProbe.cs`

**Tipos:** `class SpRenderPipelineProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LacksSceneTextures` | static | `bool` | — | 14 |

## `Assets/E_VFX/Final/Integration/SP/Probes/SpRingObjectiveProbe.cs`

**Tipos:** `class SpRingObjectiveProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 32 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpRootFactory.cs`

**Tipos:** `class SpRootFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `SpBridgeHost` | `Scene scene, GameObject prefab, IReadOnlyList<IPortSource> extraSource` | 43 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpRootProfile.cs`

**Tipos:** `class SpRootProfile`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryGetScene` |  | `bool` | `string sceneName, out SpSceneProfile profile` | 38 |
| `Configure` |  | `void` | `SpSceneProfile[] sceneProfiles, MaterialSwapTable[] tables, BridgeSett` | 58 |

**Propiedades:** `MaterialTables`, `Settings`, `SoundBank`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpSaveAdapter.cs`

**Tipos:** `class SpSaveAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 36 |

**Propiedades:** `RestoredCount`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpSceneProfile.cs`

**Tipos:** `class SpSceneProfile`

**Propiedades:** `SceneName`, `Installers`, `Seed`, `IncludeGameModels`

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpSceneTable.cs`

**Tipos:** `class SpSceneTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MainAt` | static | `string` | `int index` | 28 |
| `SectorAt` | static | `string` | `int index` | 34 |
| `IsMain` | static | `bool` | `string sceneName` | 37 |
| `IsSector` | static | `bool` | `string sceneName` | 40 |
| `TryTrack` | static | `bool` | `string sceneName, out MissionTrack track` | 43 |
| `TryTheme` | static | `bool` | `string sceneName, out LevelTheme theme` | 49 |

**Propiedades:** `MainCount`, `SectorCount`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpSettingsAdapter.cs`

**Tipos:** `class SpSettingsAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 27 |
| `LevelFor` | static | `QualityProfile` | `int gameQuality` | 33 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpSettingsHub.cs`

**Tipos:** `class SpSettingsHub`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` | static | `void` | `float unscaledDeltaSeconds` | 45 |
| `Flush` | static | `void` | — | 54 |

**Propiedades:** `Service`, `IntegrationEnabled`, `Loaded`

## `Assets/E_VFX/Final/Integration/SP/Probes/SpStreakProbe.cs`

**Tipos:** `class SpStreakProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Sample` |  | `void` | `float now` | 35 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpSubscriptionBag.cs`

**Tipos:** `class SpSubscriptionBag`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `IDisposable subscription` | 21 |
| `Dispose` |  | `void` | — | 29 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Integration/SP/Ports/SpSurfaceLookup.cs`

**Tipos:** `class SpSurfaceLookup`, `struct Names`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetTheme` |  | `void` | `LevelTheme theme` | 50 |
| `Classify` |  | `SurfaceKind` | `Collider collider, EnvironmentHitClass hitClass` | 57 |
| `ClassifyMarker` |  | `SurfaceKind` | `global::SP.Presentation.ObstacleMarker marker` | 70 |
| `SnapshotOfGame` |  | `WorldImpactSnapshot` | — | 93 |
| `LastWorldHitOn` | static | `Vector3` | `Component target, Vector3 fallback` | 112 |
| `ExplosionCounter` | static | `int` | — | 124 |
| `Clear` |  | `void` | — | 131 |

**Propiedades:** `Classifier`, `Theme`, `HasTheme`, `Ground`

## `Assets/E_VFX/Final/Integration/SP/Effects/Views/SpTargetedViewBinder.cs`

**Tipos:** `class SpTargetedViewBinder`, `class SceneBinding`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TargetCount` |  | `int` | `string effectCode` | 56 |
| `OnWorldChanged` |  | `void` | — | 67 |
| `Sample` |  | `void` | `float now` | 82 |
| `Dispose` |  | `void` | — | 113 |
| `CountFor` |  | `int` | `string effectCode` | 302 |

## `Assets/E_VFX/Final/Integration/SP/UI/SpTextProvider.cs`

**Tipos:** `class SpTextProvider`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Text` |  | `string` | `string spanish` | 23 |
| `Dispose` |  | `void` | — | 28 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/SP/SpVariantContractTests.cs`

**Tipos:** `class SpVariantContractTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ThereAreExactlyTheThreeRequestedVariants` |  | `void` | — | 23 |
| `GraphName_IsTheOneW25LooksUp` |  | `void` | `string code` | 36 |
| `Fase1GraphNames_MatchTheFase1Builders_WhichStayUntouched` |  | `void` | — | 48 |
| `Path_IsUnderShaders_AndFollowsTheFileNameConvention` |  | `void` | `string code` | 61 |
| `Builders_PointAtTheContract_AndKeepTheirEffectCode` |  | `void` | — | 71 |
| `ViewProperties_AreExactlyThoseOfPedW2501` |  | `void` | — | 85 |
| `GameSurface_HasWhatTheW25FactoryCopies` |  | `void` | `string code` | 106 |
| `ShEl02_UsesTheShOp01Variant_WithCalor` |  | `void` | — | 115 |
| `AllReferences_FollowTheNamingConvention` |  | `void` | `string code` | 127 |
| `WithMaterialOverride_TheGameCanFadeIt` |  | `void` | `string code` | 150 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/SP/SpVariantGraphTests.cs`

**Tipos:** `class SpVariantGraphTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Graph_HasNoErrors_GroupsAndNotes` |  | `void` | `string code` | 46 |
| `Graph_IsLitOpaque_WithMaterialOverride` |  | `void` | `string code` | 62 |
| `Graph_DeclaresEveryContractProperty` |  | `void` | `string code` | 76 |
| `TreeVariant_KeepsWindAndHasNoProceduralLeaf` |  | `void` | — | 87 |
| `DegradationVariant_CarriesHeatForShEl02` |  | `void` | — | 100 |
| `Validator_PassesTheGraph` |  | `void` | `string code` | 114 |
| `Shader_HasTheNameAndPropertiesW25Expects` |  | `void` | `string code` | 127 |
| `Material_PassesW25Check_AndTakesTheGameTransparentCopy` |  | `void` | `string code` | 153 |
| `W25Tool_MaterialsUseTheVariant` |  | `void` | `string code` | 207 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/SP/SpVariantPlayTests.cs`

**Tipos:** `class SpVariantPlayTests`, `class Rig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TearDown` |  | `void` | — | 56 |
| `TreeVariant_AppearsOnAtLeast1000Renderers` |  | `IEnumerator` | — | 71 |
| `Variants_LookLikeTheGameAtRest_AndChangeWithTheEffect` |  | `IEnumerator` | — | 131 |
| `DegradationVariant_GlowsWithShEl02Heat` |  | `IEnumerator` | — | 177 |
| `GameTransparentCopy_OverOurMaterial_LetsTheBackgroundThrough` |  | `IEnumerator` | — | 206 |
| `Quad` |  | `MeshRenderer` | `Mesh mesh, Material material` | 384 |
| `CenterAfterFrames` |  | `Color` | `MeshRenderer target` | 394 |
| `AverageAfterFrames` |  | `Color` | `MeshRenderer target` | 402 |
| `Dispose` |  | `void` | — | 433 |

**Propiedades:** `Camera`

## `Assets/E_VFX/Final/Integration/SP/Adapters/SpVehicleAdapter.cs`

**Tipos:** `class SpVehicleAdapter`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryTakeThisFrame` |  | `bool` | `Vector3 impact, out EntityId vehicle, out Vector3 direction, out float` | 40 |
| `Dispose` |  | `void` | — | 51 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpVfxCounters.cs`

**Tipos:** `class SpVfxCounters`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetRoot` |  | `void` | `Transform root` | 32 |
| `Count` |  | `QuotaUsage` | `float now` | 42 |

## `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpVisualFuel.cs`

**Tipos:** `class SpVisualFuel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsVegetation` | static | `bool` | `ObstacleMarker marker` | 18 |
| `IsTerrainPlant` | static | `bool` | `ObstacleMarker marker` | 35 |
| `CollectNeighbours` | static | `void` | `SpFireWatch watch, Vector3 position, float radius, Collider[] buffer, ` | 44 |
| `IsInertBarrel` | static | `bool` | `ObstacleMarker marker` | 65 |

## `Assets/E_VFX/Final/Integration/SP/Ports/SpWorldPorts.cs`

**Tipos:** `class SpWorldPorts`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OverlapSphere` |  | `int` | `Vector3 center, float radius, SpatialHit[] buffer` | 40 |
| `Raycast` |  | `RayHit` | `Vector3 origin, Vector3 direction, float maxDistance` | 71 |
| `SurfaceAt` |  | `SurfaceKind` | `Vector3 point` | 96 |
| `GroundHeightAt` |  | `float` | `Vector3 point` | 107 |
| `TryGetPosition` |  | `bool` | `EntityId id, out Vector3 position` | 134 |
| `TryGetAimPoint` |  | `bool` | `EntityId id, HitZone zone, out Vector3 point` | 146 |
| `AimPointOf` | static | `Vector3` | `Soldier soldier, HitZone zone` | 168 |

**Propiedades:** `Position`, `Forward`

## `Assets/E_VFX/Final/View/Effects/Ex02_PropagacionFuego/SparkArcView.cs`

**Tipos:** `class SparkArcView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Ex02_PropagacionFuegoViewConfig viewConfig, ParticleSystem system` | 62 |
| `ArcPoint` | static | `Vector3` | `Vector3 from, Vector3 to, float height, float t01` | 70 |
| `OnRent` |  | `void` | — | 107 |
| `OnReturn` |  | `void` | — | 120 |
| `Launch` |  | `void` | `Vector3 from, Vector3 to` | 131 |
| `Advance` |  | `void` | `float deltaTime` | 161 |

**Propiedades:** `Generation`, `HeadPosition`, `Progress01`, `HasArrived`, `IsFlying`, `EmittedCount`, `AliveCount`, `IsFinished`, `Config`

## `Assets/E_VFX/Final/Showcase/Director/StationActivityPolicy.cs`

**Tipos:** `class StationActivityPolicy`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Evaluate` |  | `StationActivity` | `ShowcaseMode mode, bool focused, float distanceToCamera, bool inView` | 31 |

**Propiedades:** `EffectiveStride`

## `Assets/E_VFX/Final/Showcase/Stations/StationAnchors.cs`

**Tipos:** `class StationAnchors`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Position` |  | `Vector3` | `string anchorName` | 49 |
| `Has` |  | `bool` | `string anchorName` | 54 |
| `Find` |  | `Transform` | `string anchorName` | 60 |
| `TryFind` |  | `bool` | `string anchorName, out Transform anchor` | 65 |
| `Configure` |  | `void` | `Transform stationOrigin` | 97 |
| `Register` |  | `void` | `Transform anchor` | 103 |

**Propiedades:** `Origin`, `Registered`, `Center`, `Forward`

## `Assets/E_VFX/Final/Tests/PlayMode/Capture/StationDiagnosticTests.cs`

**Tipos:** `class StationDiagnosticTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Diagnose_SelectedStations` |  | `IEnumerator` | — | 25 |

## `Assets/E_VFX/Final/Showcase/Stations/StationPlaceholder.cs`

**Tipos:** `class StationPlaceholder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `string code, TMP_Text pendingLabel` | 26 |

**Propiedades:** `EffectCode`, `Label`

## `Assets/E_VFX/Final/Showcase/Stations/StationRoot.cs`

**Tipos:** `class StationRoot`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `EffectDefinition effect, string code, StationKind stationKind, int sta` | 157 |
| `SetDefinition` |  | `void` | `EffectDefinition effect` | 174 |
| `SetScenario` |  | `void` | `ScenarioAsset asset` | 179 |
| `SetFicha` |  | `void` | `FichaView fichaView` | 184 |
| `SetPlaceholder` |  | `void` | `StationPlaceholder marker` | 189 |
| `SetFallbackLoopSeconds` |  | `void` | `float seconds` | 194 |
| `PolicyFor` | static | `StationCameraPolicy` | `StationKind stationKind, IReadOnlyList<string> composes` | 200 |
| `Initialize` |  | `void` | `Camera mainCamera, ILog log` | 228 |
| `Begin` |  | `void` | — | 288 |
| `Step` |  | `void` | `float deltaTime` | 313 |
| `RestartLoop` |  | `void` | — | 343 |
| `Interact` |  | `void` | — | 366 |
| `SetFocus` |  | `void` | `Camera main, bool focused, ShowcaseMode mode` | 387 |
| `SetActivity` |  | `void` | `StationActivity activity, int reducedStride = StationActivityPolicy.De` | 403 |
| `GetCameraPose` |  | `void` | `out Vector3 position, out Quaternion rotation` | 452 |
| `SetFichaVisible` |  | `void` | `bool visible` | 466 |
| `Shutdown` |  | `void` | — | 475 |

**Propiedades:** `EffectCode`, `Definition`, `Kind`, `Span`, `Row`, `Column`, `CameraPolicy`, `LoopSeconds`, `LoopTime`, `Progress01`, `LoopCount`, `Paused`, `IsInitialized`, `IsRunning`, `Activity`, `Focused`, `Anchors`, `AnchorSet`, `World`, `MockWorld`, `Composition`, `Views`, `MonitorCamera`, `Ficha`, `Placeholder`, `IsPlaceholder`, `ScenarioAsset`, `Scenario`, `ScenarioContext`, `ActiveCameras`, `Footprint`, `WorldBounds`

## `Assets/E_VFX/Final/Composition/Installers/Game/StreakMirrorInstaller.cs`

**Tipos:** `class StreakMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 39 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/StreakMirrorModel.cs`

**Tipos:** `class StreakMirrorModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Dispose` |  | `void` | — | 63 |

**Propiedades:** `Settings`, `Level`, `FuryActive`, `Best`

## `Assets/E_VFX/Final/Composition/Installers/Game/StreakMirrorModelInstaller.cs`

**Tipos:** `class StreakMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/StreakMirrorModelTests.cs`

**Tipos:** `class StreakMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 18 |
| `TearDown` |  | `void` | — | 25 |
| `HappyPath_LevelsRise_FuryStartsAndEnds_ThenTheStreakIsCut` |  | `void` | — | 33 |
| `RepeatedSamples_OrOnlyFurySecondsChanging_DoNotPublish` |  | `void` | — | 54 |
| `CutAndNewKillBetweenTwoSamples_PublishesEndedThenChanged` |  | `void` | — | 64 |
| `ChangingSoldier_WithAStreak_EndsTheOldOne` |  | `void` | — | 78 |
| `NegativeLevel_AndNaNFurySeconds_AreSanitized` |  | `void` | — | 90 |
| `MultiKill_IsPublished_DuplicatesInTheWindowAreNot_AndTwoThenThreeAreBoth` |  | `void` | — | 101 |
| `TheSameCountLater_IsANewMultiKill` |  | `void` | — | 114 |
| `HardResync_ReturnsToZeroSilently_AndTheNextSampleShowsTheRealState` |  | `void` | — | 124 |
| `ResetBestOnResync_ClearsTheBest` |  | `void` | — | 142 |
| `SectorLoaded_KeepsTheStreak` |  | `void` | — | 156 |
| `Dispose_Unsubscribes` |  | `void` | — | 168 |

## `Assets/E_VFX/Final/Model/Mirror/StreakMirrorSettings.cs`

**Tipos:** `struct StreakMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `StreakMirrorSettings` | — | 24 |
| `Resolved` |  | `StreakMirrorSettings` | — | 34 |

## `Assets/E_VFX/Final/Bridge/Surfaces/SurfaceClassifier.cs`

**Tipos:** `class SurfaceClassifier`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateStrategicPoint` | static | `SurfaceClassifier` | — | 34 |
| `Classify` |  | `SurfaceResult` | `in SurfaceQuery query` | 45 |
| `GroundFor` |  | `SurfaceKind` | `LevelTheme theme` | 83 |
| `ClassifyName` |  | `SurfaceResult` | `string name` | 97 |

**Propiedades:** `Settings`, `CachedNames`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/SurfaceClassifierCoverageTests.cs`

**Tipos:** `class SurfaceClassifierCoverageTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Fixture_HasTheRowsOfS01` |  | `void` | — | 19 |
| `AtLeast90PercentOfMaterialRows_AreClassifiedByPrefab` |  | `void` | — | 25 |
| `AtLeast95PercentOfUses_AreClassifiedByPrefab` |  | `void` | — | 49 |
| `TrimsheetMaterials_SpanSeveralSurfaces` |  | `void` | — | 67 |
| `DistinctPrefabsWithoutRule_AreOnlyTheKnownSkyDecor` |  | `void` | — | 87 |

## `Assets/E_VFX/Final/Bridge/Surfaces/SurfaceClassifierSettings.cs`

**Tipos:** `struct SurfaceClassifierSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Standard` | static | `SurfaceClassifierSettings` | — | 40 |

## `Assets/E_VFX/Final/Tests/Game/EditMode/Bridge/SurfaceClassifierTests.cs`

**Tipos:** `class SurfaceClassifierTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tokenizer_SplitsUnderscoresCamelCaseCapsRunsAndNumbers` |  | `void` | — | 18 |
| `SharedTrimsheet_TreesAndWallsGetDifferentSurfaces` |  | `void` | — | 42 |
| `Prefabs_OfTheThreeSectors` |  | `void` | `string prefab, SurfaceKind expected` | 71 |
| `HigherTierWins_TiesGoToTheLastWord` |  | `void` | — | 79 |
| `ColliderName_WinsOverRoot_WhenItIsAtLeastAsSpecific` |  | `void` | — | 94 |
| `ExplosiveMarker_IsMetal_EvenWithAnotherName` |  | `void` | — | 111 |
| `Fallbacks_VehicleThenMarkerThenThemeThenDefault` |  | `void` | — | 120 |
| `Cache_RemembersEachNameOnce_AndClearsWhenFull` |  | `void` | — | 144 |
| `CustomTable_NormalizesAccents_AndAcceptsPlurals` |  | `void` | — | 162 |

## `Assets/E_VFX/Final/Bridge/Surfaces/SurfaceQuery.cs`

**Tipos:** `struct SurfaceQuery`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForPrefab` | static | `SurfaceQuery` | `string rootName` | 46 |

## `Assets/E_VFX/Final/Bridge/Surfaces/SurfaceResult.cs`

**Tipos:** `struct SurfaceResult`

**Propiedades:** `IsRule`

## `Assets/E_VFX/Final/Integration/SP/Effects/Surfaces/SurfaceRuleSet.cs`

**Tipos:** `class SurfaceRuleSet`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetRows` |  | `void` | `IEnumerable<SurfaceRuleRow> source, bool startFromStrategicPoint` | 32 |
| `ToTable` |  | `SurfaceRuleTable` | — | 43 |
| `CreateClassifier` |  | `SurfaceClassifier` | — | 59 |

**Propiedades:** `IncludeStrategicPointBase`, `Rows`, `Count`

## `Assets/E_VFX/Final/Bridge/Surfaces/SurfaceRuleTable.cs`

**Tipos:** `class SurfaceRuleTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `SurfaceRuleTable` | `string token, SurfaceKind kind, SurfaceRuleTier tier` | 21 |
| `TryGet` |  | `bool` | `string token, out SurfaceRule rule` | 34 |
| `CreateStrategicPoint` | static | `SurfaceRuleTable` | — | 67 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Tests/PlayMode/Support/TestScope.cs`

**Tipos:** `class TestScope`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Instantiate` |  | `GameObject` | `GameObject prefab` | 92 |
| `Bind` |  | `void` | — | 103 |
| `Unbind` |  | `void` | — | 109 |
| `Advance` |  | `void` | `float seconds, int steps = 10` | 120 |
| `Dispose` |  | `void` | — | 131 |

**Propiedades:** `Cues`, `Clock`, `Spy`, `Cameras`, `Log`, `Root`, `ViewScope`, `Pools`, `Registry`, `Random`, `Context`, `LiveSubscriptions`, `RentedCount`

## `Assets/E_VFX/Final/Composition/Services/TickRegistry.cs`

**Tipos:** `class TickRegistry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Add` |  | `void` | `ITickable tickable` | 25 |
| `Remove` |  | `bool` | `ITickable tickable` | 44 |
| `Clear` |  | `void` | — | 59 |
| `Tick` |  | `void` | `float deltaTime` | 64 |

**Propiedades:** `Count`

## `Assets/E_VFX/Final/Showcase/Scenarios/Base/TimelineScenario.cs`

**Tipos:** `class TimelineScenario`, `struct TimedAction`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CueSeconds` |  | `float` | `int index` | 48 |
| `Begin` |  | `void` | `IScenarioContext context` | 53 |
| `Tick` |  | `void` | `float loopTime, float deltaTime` | 86 |
| `TriggerInteraction` |  | `void` | — | 107 |
| `End` |  | `void` | — | 115 |

**Propiedades:** `LastCueSeconds`, `CueCount`, `FiredCount`, `IsRunning`, `FitsInLoop`

## `Assets/E_VFX/Final/Tests/EditMode/Showcase/TimelineScenarioTests.cs`

**Tipos:** `class TimelineScenarioTests`, `class RecordingScenario`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `At_RunsInTimeOrder_TiesInDeclarationOrder` |  | `void` | — | 21 |
| `LastCueSeconds_IsTheLatestAt_AndBelowLoopSeconds` |  | `void` | — | 35 |
| `LastCueSeconds_AtOrAfterLoopEnd_DoesNotFit` |  | `void` | — | 46 |
| `LastCueSeconds_WithoutActions_IsZero` |  | `void` | — | 56 |
| `Tick_FiresDueActionsExactlyOnce` |  | `void` | — | 66 |
| `Tick_LateFrame_FiresEverythingOverdueInOrder` |  | `void` | — | 88 |
| `Tick_PassesTimesToOnTick` |  | `void` | — | 99 |
| `Tick_BeforeBegin_DoesNothing` |  | `void` | — | 111 |
| `ActionThatThrows_IsNotRepeated` |  | `void` | — | 123 |
| `End_DiscardsPending` |  | `void` | — | 135 |
| `EndThenBegin_RestartsTheTimelineWithTheNewContext` |  | `void` | — | 152 |
| `Begin_WhileRunning_EndsThePreviousLoopFirst` |  | `void` | — | 172 |
| `At_OutsideBuild_Throws` |  | `void` | — | 184 |
| `At_NegativeOrNotFinite_Throws` |  | `void` | — | 193 |
| `Begin_NullContext_Throws` |  | `void` | — | 201 |
| `TriggerInteraction_OnlyWhileRunning` |  | `void` | — | 207 |
| `ScenarioContext_RejectsInvalidLoopSeconds` |  | `void` | — | 224 |
| `AddLate` |  | `void` | `float seconds` | 265 |

**Propiedades:** `Fired`, `ThrowOn`, `BuildCount`, `EndCount`, `InteractionCount`, `LastTickTime`, `LastTickDelta`, `SeenContext`

## `Assets/E_VFX/Final/Game/UI/View/ToggleSkin.cs`

**Tipos:** `class ToggleSkin`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `ToggleParts parts, Color off, Color on` | 16 |
| `Repaint` |  | `void` | — | 33 |

## `Assets/E_VFX/Final/Showcase/Camera/TourPath.cs`

**Tipos:** `struct TourStop`, `class TourPath`, `struct Waypoint`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Build` |  | `void` | `IReadOnlyList<TourStop> stops` | 64 |
| `JumpToStation` |  | `void` | `int stationIndex` | 133 |
| `Step` |  | `void` | `float deltaTime` | 155 |
| `Evaluate` |  | `void` | `out Vector3 position, out Quaternion rotation` | 193 |

**Propiedades:** `Count`, `CurrentStationIndex`, `IsTravelling`

## `Assets/E_VFX/Final/View/Effects/Ex04_Trazadoras/TracerStreakView.cs`

**Tipos:** `class TracerStreakView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configure` |  | `void` | `Renderer renderer` | 42 |
| `OnRent` |  | `void` | — | 94 |
| `OnReturn` |  | `void` | — | 104 |
| `Launch` |  | `void` | `Vector3 origin, Vector3 end, float speed, float seed, Ex04_TrazadorasV` | 114 |
| `Refresh` |  | `void` | — | 137 |
| `Evaluate` | static | `bool` | `float distance, float speed, float maxLength, float retractSeconds, fl` | 174 |

**Propiedades:** `StreakRenderer`, `IsRunning`, `CurrentLength`, `CurrentHead`, `CurrentIntensity`, `IsFinished`

## `Assets/E_VFX/Final/Bridge/Levels/TramoProfiles.cs`

**Tipos:** `class TramoProfiles`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ForSegment` | static | `TramoProfile` | `SegmentMask segment` | 48 |
| `TryFind` | static | `bool` | `string name, out TramoProfile profile` | 59 |
| `ForScene` | static | `TramoProfile` | `SceneKind scene` | 75 |

**Propiedades:** `All`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/TramoProfilesTests.cs`

**Tipos:** `class TramoProfilesTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `WeatherAndWind_MatchTheSegmentModelDefaults` |  | `void` | — | 15 |
| `Ruta_HasNoRainFogFoliageWindNorSpreadingFire` |  | `void` | — | 25 |
| `FoliageWind_OnlyInBosque` |  | `void` | — | 38 |
| `SixProfiles_ByName_AndBySegment` |  | `void` | — | 49 |

## `Assets/E_VFX/Final/Composition/Services/UnityLog.cs`

**Tipos:** `class UnityLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Info` |  | `void` | `string message` | 28 |
| `Warn` |  | `void` | `string message` | 33 |
| `Error` |  | `void` | `string message` | 38 |

## `Assets/E_VFX/Final/Tests/EditMode/Rendering/UrpLegacyTouchTests.cs`

**Tipos:** `class UrpLegacyTouchTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 52 |
| `TearDown` |  | `void` | — | 59 |
| `Patch_OnCopy_ChangesExactlyOneYamlLine` |  | `void` | — | 67 |
| `Patch_OnCopy_SecondRunWritesNothing` |  | `void` | — | 92 |
| `RealUrpAssets_DifferFromLegacyBaselineOnlyByTheEffectsRendererLine` |  | `void` | — | 112 |
| `RealBaseRenderersAndMetas_AreUntouched` |  | `void` | — | 134 |
| `RealUrpAssets_ResolveTheEffectsRendererToTheSameIndex` |  | `void` | — | 165 |
| `Sources_HaveNoFixedRendererIndex` |  | `void` | — | 192 |
| `SavedCameras_UseTheResolvedEffectsRendererIndex` |  | `void` | — | 229 |

## `Assets/E_VFX/Final/Rendering/UrpRendererTarget.cs`

**Tipos:** `struct UrpRendererTarget`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ToString` |  | `string` | — | 44 |

**Propiedades:** `AssetPath`, `BaseRendererName`, `LegacyRendererCount`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Levels/UsoEnJuegoTableTests.cs`

**Tipos:** `class UsoEnJuegoTableTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `UsoEnJuego_IsTheTable` |  | `void` | — | 18 |
| `Coexistence_IsTheTable` |  | `void` | — | 36 |

## `Assets/E_VFX/Final/View/Base/VfxClockStep.cs`

**Tipos:** `class VfxClockStep`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Advance` | static | `void` | `VisualEffect effect, float deltaTime, float maxStep = DefaultMaxStep` | 23 |

## `Assets/E_VFX/Final/Tests/PlayMode/GraphAuthoring/VfxDslPlayModeTests.cs`

**Tipos:** `class VfxDslPlayModeTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TearDown` |  | `void` | — | 22 |
| `Disparar_EmiteParticulasVivas` |  | `IEnumerator` | — | 30 |
| `Disparar_SinChispas_QuedanLasEsquirlas` |  | `IEnumerator` | — | 38 |

## `Assets/E_VFX/Final/Tests/EditMode/GraphAuthoring/VfxDslTests.cs`

**Tipos:** `class VfxDslTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TearDown` |  | `void` | — | 18 |
| `Muestra_Chispas_TieneEventoPropiedadesGruposYNotas` |  | `void` | — | 24 |
| `Muestra_Chispas_ExponeLasPropiedadesAlComponente` |  | `void` | — | 41 |
| `Save_RechazaSistemaFueraDeGrupo` |  | `void` | — | 61 |
| `Save_RechazaNombresInvalidos` |  | `void` | — | 70 |
| `BloqueOSlotInexistente_DaErrorClaro` |  | `void` | — | 82 |

## `Assets/E_VFX/Final/View/Base/ViewCameras.cs`

**Tipos:** `class ViewCameras`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` |  | `Camera` | `int index` | 28 |
| `Set` |  | `void` | `IReadOnlyList<Camera> cameras` | 39 |
| `Contains` |  | `bool` | `Camera camera` | 58 |
| `GlobalsOf` |  | `CameraShaderGlobals` | `Camera camera` | 63 |
| `OutlineOf` |  | `OutlineCameraSettings` | `Camera camera` | 68 |

**Propiedades:** `Primary`, `Count`, `Version`

## `Assets/E_VFX/Final/View/Base/ViewContext.cs`

**Tipos:** `struct ViewContext`

**Propiedades:** `IsValid`

## `Assets/E_VFX/Final/View/Base/ViewPoolService.cs`

**Tipos:** `class ViewPoolService`, `class Pool`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Return` |  | `void` | `IPooledView view` | 226 |
| `ReturnAll` |  | `void` | — | 247 |
| `Tick` |  | `void` | — | 263 |
| `FlushPrewarm` |  | `void` | — | 318 |
| `TryGetState` |  | `bool` | `IPooledView view, out PoolState state` | 325 |
| `InstanceCountOf` |  | `int` | `Component prefab` | 338 |
| `RentedCountOf` |  | `int` | `Component prefab` | 344 |
| `Dispose` |  | `void` | — | 350 |

**Propiedades:** `PrewarmPerTick`, `RentedCount`, `PersistentRentedCount`, `InstanceSubscriptionCount`, `InstanceCount`, `PendingPrewarm`, `PoolCount`, `IsDisposed`, `PendingPrewarm`

## `Assets/E_VFX/Final/Tests/PlayMode/Base/ViewPoolTests.cs`

**Tipos:** `class ViewPoolTests`, `class PooledProbe`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 20 |
| `TearDown` |  | `void` | — | 29 |
| `Prewarm_IsSpreadOverTicks_AndFlushCreatesTheRest` |  | `void` | — | 41 |
| `Rent_ReusesAPrewarmedInstance_PlacesActivatesAndCallsOnRent` |  | `void` | — | 58 |
| `Return_CallsOnReturn_DeactivatesAndFreesIt_Idempotent` |  | `void` | — | 77 |
| `Tick_ReturnsFinishedInstances` |  | `void` | — | 93 |
| `MaxLifetime_ForcesTheEnd_WithTheScopeClock` |  | `void` | — | 108 |
| `Overflow_RecycleOldest_ReturnsTheOldestAndReusesIt` |  | `void` | — | 122 |
| `Overflow_DropNew_ReturnsNull` |  | `void` | — | 138 |
| `Overflow_Grow_CreatesBeyondMax` |  | `void` | — | 148 |
| `KeyIsThePrefab_TwoPrefabsAreTwoPools` |  | `void` | — | 159 |
| `Instances_AreBoundToTheScope_AndHearResetWhileFree` |  | `void` | — | 181 |
| `ReturnAll_AndUnbind_LeaveNothingRentedNorSubscribed` |  | `void` | — | 195 |
| `Dispose_DestroysInstances_AndRentThrowsAfter` |  | `void` | — | 209 |
| `MaxNotSet_IsWarned_AndUsesPrewarmAsMax` |  | `void` | — | 222 |
| `OnRent` |  | `void` | — | 248 |
| `OnReturn` |  | `void` | — | 254 |

**Propiedades:** `Bound`, `IsFinished`

## `Assets/E_VFX/Final/View/Base/ViewRegistry.cs`

**Tipos:** `class ViewRegistry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clear` |  | `void` | — | 57 |

## `Assets/E_VFX/Final/Tests/PlayMode/Base/ViewRegistryTests.cs`

**Tipos:** `class ViewRegistryTests`, `interface IItem`, `class Item`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Register_ByType_InOrder_WithoutDuplicates` |  | `void` | — | 23 |
| `Unregister_AndClear_KeepTheReturnedListValid` |  | `void` | — | 39 |
| `Register_Null_Throws` |  | `void` | — | 59 |
| `ViewCameras_Empty_HasNoPrimary` |  | `void` | — | 67 |
| `CameraShake_AttenuationByDistance` |  | `void` | `float distance, float expected` | 83 |
| `CameraShake_StrengthBelowMinimum_IsZero` |  | `void` | — | 91 |

## `Assets/E_VFX/Final/View/Base/ViewScope.cs`

**Tipos:** `class ViewScope`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `in ViewContext context` | 38 |
| `BindSpawned` |  | `void` | `GameObject instance` | 69 |
| `Unbind` |  | `void` | — | 92 |

**Propiedades:** `BoundCount`, `IsBound`, `Context`

## `Assets/E_VFX/Final/Tests/PlayMode/Base/ViewScopeTests.cs`

**Tipos:** `class ViewScopeTests`, `class ProbeView`, `class ThrowingView`, `class RegisteringView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 20 |
| `TearDown` |  | `void` | — | 26 |
| `Bind_BindsActiveAndInactiveViewsOfItsHierarchy` |  | `void` | — | 32 |
| `Bind_IgnoresViewsOutsideItsHierarchy` |  | `void` | — | 47 |
| `Listen_DeliversCues_AndUnbindReleasesEverySubscription` |  | `void` | — | 67 |
| `ResetCue_CallsOnReset_EvenOnInactiveViews` |  | `void` | — | 86 |
| `Bind_Twice_DoesNotDuplicateSubscriptions` |  | `void` | — | 98 |
| `Unbind_IsIdempotent` |  | `void` | — | 112 |
| `BindSpawned_BindsAnInstanceCreatedLater_WithoutDuplicates` |  | `void` | — | 125 |
| `BindSpawned_WithoutBind_Throws` |  | `void` | — | 141 |
| `ViewThatThrowsOnBind_IsLogged_AndTheOthersStillBind` |  | `void` | — | 150 |
| `DestroyedView_UnbindsItself_AndScopeUnbindSkipsIt` |  | `void` | — | 165 |
| `Listen_OutsideBind_Throws` |  | `void` | — | 178 |
| `Context_IsAvailableInOnUnbind_AndClearedAfter` |  | `void` | — | 186 |
| `Registry_LetsAGroupViewFindItemViews` |  | `void` | — | 198 |
| `ListenWithoutBind` |  | `void` | — | 226 |

**Propiedades:** `Bound`, `HasContext`

## `Assets/E_VFX/Final/Composition/Installers/Game/VitalsMirrorInstaller.cs`

**Tipos:** `class VitalsMirrorInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 41 |

**Propiedades:** `Settings`, `Key`, `Order`

## `Assets/E_VFX/Final/Model/Mirror/VitalsMirrorModel.cs`

**Tipos:** `class VitalsMirrorModel`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IsDead` |  | `bool` | `EntityId id` | 60 |
| `TryGetState` |  | `bool` | `EntityId id, out SoldierState state` | 66 |
| `Dispose` |  | `void` | — | 78 |
| `IsSoldierKind` | static | `bool` | `EntityKind kind` | 91 |
| `CancelPending` |  | `void` | — | 297 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Game/VitalsMirrorModelInstaller.cs`

**Tipos:** `class VitalsMirrorModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 33 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/Game/EditMode/Models/VitalsMirrorModelTests.cs`

**Tipos:** `class VitalsMirrorModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 18 |
| `TearDown` |  | `void` | — | 25 |
| `Damage_IsPublishedAsDamageApplied_WithTheGameValues` |  | `void` | — | 35 |
| `NonLethalDamage_OnASoldier_GoesHitAndBackToAlive` |  | `void` | — | 50 |
| `LethalDamage_DoesNotKill_TheModelWaitsForTheGame` |  | `void` | — | 64 |
| `Death_AfterItsLethalDamage_PublishesEntityDied_AndTheWholeDeathChain` |  | `void` | — | 73 |
| `NonSoldiers_DieWithoutSoldierStates` |  | `void` | — | 94 |
| `DuplicateDeath_IsPublishedOnce` |  | `void` | — | 107 |
| `LethalDamageOnADeadEntity_OutsideTheWindow_IsDropped` |  | `void` | — | 118 |
| `InvertedOrder_LateLethalDamage_IsReportedOnce_WithoutASecondDeath` |  | `void` | — | 133 |
| `DamageThatLeavesHealthOnADeadSoldier_RevivesIt_AndItCanDieAgain` |  | `void` | — | 148 |
| `ReviveSubObjective_RevivesTheSubject` |  | `void` | — | 168 |
| `HardResync_ForgetsEverything_CancelsChains_AndAllowsANewDeath` |  | `void` | — | 183 |
| `PhaseJump_IsAlsoAHardResync` |  | `void` | — | 198 |
| `SectorLoaded_ForgetsNothing` |  | `void` | — | 207 |
| `Dispose_Unsubscribes_AndCancelsPendingStates` |  | `void` | — | 218 |
| `InvalidInput_IsIgnored_OrSanitized` |  | `void` | — | 233 |
| `SkipSoldierStates_PublishesOnlyDamageAndDeath` |  | `void` | — | 249 |
| `Settings_ZeroOrNaN_FallBackToDefaults` |  | `void` | — | 264 |

## `Assets/E_VFX/Final/Model/Mirror/VitalsMirrorSettings.cs`

**Tipos:** `struct VitalsMirrorSettings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `VitalsMirrorSettings` | — | 45 |
| `Resolved` |  | `VitalsMirrorSettings` | — | 59 |

## `Assets/E_VFX/Final/Model/Shared/VitalsModel.cs`

**Tipos:** `struct VitalsSettings`, `class VitalsModel`, `class Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `VitalsSettings` | — | 47 |
| `Resolved` |  | `VitalsSettings` | — | 61 |
| `MultiplierOf` |  | `float` | `DamageKind kind` | 75 |
| `IsKnown` |  | `bool` | `EntityId id` | 132 |
| `IsAlive` |  | `bool` | `EntityId id` | 138 |
| `Health01Of` |  | `float` | `EntityId id` | 144 |
| `Dispose` |  | `void` | — | 149 |

**Propiedades:** `Settings`, `Count`

## `Assets/E_VFX/Final/Composition/Installers/Models/VitalsModelInstaller.cs`

**Tipos:** `class VitalsModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 31 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/VitalsModelTests.cs`

**Tipos:** `class VitalsModelTests`, `class Spy`, `class Order`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 28 |
| `TearDown` |  | `void` | — | 36 |
| `Damage_SubtractsFirst_ThenEvaluatesDeath_SoALethalHitKillsInThatSameHit` |  | `void` | — | 45 |
| `Damage_ReportsHealthBeforeAndAfter_AlreadySubtracted` |  | `void` | — | 59 |
| `Damage_BeyondTheRemainingHealth_ClampsHealthToZero_NeverNegative` |  | `void` | — | 76 |
| `Damage_CarriesTargetKindPointDirectionAndCause` |  | `void` | — | 88 |
| `Damage_OnUnknownEntity_IsIgnored` |  | `void` | — | 108 |
| `Damage_OnNoneTarget_IsIgnored` |  | `void` | — | 120 |
| `Damage_OnDeadEntity_IsIgnored_NoNewFacts` |  | `void` | — | 131 |
| `Damage_AfterDespawn_IsIgnored` |  | `void` | — | 146 |
| `Damage_WithAnInvalidAmount_IsIgnored` |  | `void` | `float amount` | 162 |
| `Death_PublishesExactlyOneEntityDied_EvenWithManyLethalHits` |  | `void` | — | 176 |
| `Death_NestedLethalRequestsFromAHandler_StillPublishOneEntityDied` |  | `void` | — | 189 |
| `Death_CarriesCauseKindPositionAndDirection` |  | `void` | — | 204 |
| `Death_WithoutTargetPosition_UsesTheSpawnPosition` |  | `void` | — | 223 |
| `Multiplier_ScalesOnlyItsOwnDamageKind` |  | `void` | `DamageKind scaled` | 241 |
| `Multiplier_ChangesTheHealthActuallyLost` |  | `void` | — | 270 |
| `Settings_ZeroFields_FallBackToDefaults` |  | `void` | — | 286 |
| `Settings_CreateDefault_HasAHundredHealthAndNeutralMultipliers` |  | `void` | — | 300 |
| `Spawn_WithoutMaxHealth_UsesTheDefaultMaxHealth` |  | `void` | `float maxHealth` | 311 |
| `Spawn_AgainWithTheSameId_ResetsHealthAndRevives` |  | `void` | — | 326 |
| `Spawn_WithNoneId_IsIgnored` |  | `void` | — | 341 |
| `Entities_AreIndependent` |  | `void` | — | 349 |
| `Station_Pp03_PlayerHitsReportTheirAmountForTheVignette` |  | `void` | — | 364 |
| `Station_Ec04_ANonLethalShotThenALethalOne_KillsWithOneEntityDied` |  | `void` | — | 383 |
| `Dispose_ReleasesEverySubscription_AndStopsReacting` |  | `void` | — | 403 |
| `Dispose_IsIdempotent` |  | `void` | — | 417 |
| `Constructor_RejectsANullBus` |  | `void` | — | 424 |
| `Dispose` |  | `void` | — | 454 |
| `Dispose` |  | `void` | — | 478 |

**Propiedades:** `Last`

## `Assets/E_VFX/Final/Model/Shared/WeatherModel.cs`

**Tipos:** `struct WeatherSettings`, `class WeatherModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `WeatherSettings` | — | 32 |
| `WithDefaults` |  | `WeatherSettings` | — | 46 |
| `Tick` |  | `void` | `float deltaTime` | 124 |
| `Dispose` |  | `void` | — | 146 |

**Propiedades:** `Settings`, `Theme`, `Kind`, `Intensity01`, `Wetness01`

## `Assets/E_VFX/Final/Composition/Installers/Models/WeatherModelInstaller.cs`

**Tipos:** `class WeatherModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 30 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/WeatherModelTests.cs`

**Tipos:** `class WeatherModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 16 |
| `TearDown` |  | `void` | — | 22 |
| `Blend_SameKind_IsLinearOverBlendSeconds` |  | `void` | — | 33 |
| `Blend_ZeroSeconds_IsImmediate` |  | `void` | — | 49 |
| `Blend_KindChange_FadesOutThenIn_SwitchingAtMidpoint` |  | `void` | — | 61 |
| `Blend_FromNone_RisesDirectlyWithNewKind` |  | `void` | — | 92 |
| `Wetness_IntegratesRain` |  | `void` | — | 104 |
| `Wetness_DriesByItself` |  | `void` | — | 124 |
| `Wetness_AshDoesNotWet` |  | `void` | — | 139 |
| `Publish_OnFirstTick_AndOnlyOnChange` |  | `void` | — | 150 |
| `Publish_ChangesOfAtLeastEpsilon_AndExactFinalValue` |  | `void` | — | 163 |
| `ShOp02Loop_WetBeforeAsh_AshAtTheEnd` |  | `void` | — | 189 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 210 |
| `Dispose_Unsubscribes` |  | `void` | — | 222 |

## `Assets/E_VFX/Final/Controller/Shared/WindCueController.cs`

**Tipos:** `struct WindCueControllerSettings`, `class WindCueController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `WindCueControllerSettings` | — | 30 |

## `Assets/E_VFX/Final/Composition/Installers/Shared/WindCueInstaller.cs`

**Tipos:** `class WindCueInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 28 |

## `Assets/E_VFX/Final/View/Base/WindGlobalsView.cs`

**Tipos:** `class WindGlobalsView`

**Propiedades:** `Current`

## `Assets/E_VFX/Final/Model/Shared/WindModel.cs`

**Tipos:** `struct WindSettings`, `class WindModel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CreateDefault` | static | `WindSettings` | — | 37 |
| `WithDefaults` |  | `WindSettings` | — | 53 |
| `Tick` |  | `void` | `float deltaTime` | 138 |
| `Dispose` |  | `void` | — | 186 |

**Propiedades:** `Settings`, `Direction`, `Speed`, `Gust01`, `LastPublishTime`

## `Assets/E_VFX/Final/Composition/Installers/Models/WindModelInstaller.cs`

**Tipos:** `class WindModelInstaller`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Install` |  | `void` | `IInstallContext context` | 30 |

**Propiedades:** `Settings`

## `Assets/E_VFX/Final/Tests/EditMode/Model/WindModelTests.cs`

**Tipos:** `class WindModelTests`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetUp` |  | `void` | — | 18 |
| `TearDown` |  | `void` | — | 24 |
| `Blend_ApproachesRequestSmoothly_AndMonotonically` |  | `void` | — | 35 |
| `Blend_RotatesDirectionWithoutJumps` |  | `void` | — | 58 |
| `Publish_AtMostFourTimesPerSecond` |  | `void` | — | 78 |
| `Publish_StopsWhenSteady` |  | `void` | — | 96 |
| `Gust_IsBoundedSmoothRandomWalk_ScaledByGustiness` |  | `void` | — | 113 |
| `Gust_ZeroGustinessGivesZeroGust` |  | `void` | — | 138 |
| `DeterministicBySeed` |  | `void` | — | 148 |
| `ZeroSettings_UseDefaults` |  | `void` | — | 171 |
| `MaxPublishes_IsCappedAtFour` |  | `void` | — | 183 |
| `FirstTick_PublishesInitialState` |  | `void` | — | 194 |
| `Dispose_Unsubscribes` |  | `void` | — | 206 |

## `Assets/E_VFX/Final/Tests/Game/PlayMode/Effects/Wp22PlayRig.cs`

**Tipos:** `class Wp22PlayRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddRenderer` | static | `MeshRenderer` | `Transform parent, string name, Mesh mesh, Material material` | 114 |
| `Bind` |  | `void` | — | 127 |
| `Unbind` |  | `void` | — | 133 |
| `Advance` |  | `void` | `float seconds, Action apply, int steps = 10` | 144 |
| `LookAt` |  | `void` | `Vector3 eye, Vector3 target` | 156 |
| `Capture` |  | `Texture2D` | — | 164 |
| `ChangedFraction` | static | `float` | `Texture2D a, Texture2D b, RectInt region, float threshold = 0.04f` | 180 |
| `MeanDifference` | static | `float` | `Texture2D a, Texture2D b, RectInt region` | 202 |
| `Full` | static | `RectInt` | `Texture2D t` | 221 |
| `Center` | static | `RectInt` | `Texture2D t, float fraction` | 224 |
| `Dispose` |  | `void` | — | 231 |

**Propiedades:** `Log`, `Cues`, `Clock`, `Cameras`, `Root`, `Camera`, `Globals`, `UsesEffectsRenderer`, `UrpActive`, `LiveSubscriptions`, `Context`

## `Assets/E_VFX/Final/Core/Random/XorShiftRandom.cs`

**Tipos:** `class XorShiftRandom`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Value01` |  | `float` | — | 35 |
| `Range` |  | `float` | `float minInclusive, float maxInclusive` | 40 |
| `Range` |  | `int` | `int minInclusive, int maxExclusive` | 56 |

**Propiedades:** `Seed`

## `Assets/_Project/Scripts/Player/AccionesEnCurso.cs`

**Tipos:** `class AccionesEnCurso`, `struct Accion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reportar` | static | `void` | `Soldier actor, string verboEs, Vector3 puntoObjetivo, float progreso01` | 35 |
| `Terminar` | static | `void` | `Soldier actor` | 54 |
| `Limpiar` | static | `void` | — | 61 |
| `De` | static | `bool` | `Soldier actor, out Accion accion` | 67 |
| `Vigentes` | static | `int` | `List<Accion> destino` | 77 |

**Propiedades:** `Punto`, `Cantidad`

## `Assets/_Project/Scripts/Player/AimTargeting.cs`

**Tipos:** `enum AimTargetType`, `struct AimResult`, `class AimTargeting`, `class InfoDeCollider`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AliadoBajoSuRombo` | static | `Soldier` | `Ray ray, Soldier excludeSelf` | 41 |
| `PuntoDeTiro` |  | `Vector3` | `Ray ray, Soldier excludeSelf` | 101 |
| `Evaluate` |  | `AimResult` | `Ray ray, Soldier excludeSelf` | 146 |
| `PisoBajoRayo` | static | `bool` | `Ray ray, out Vector3 punto` | 314 |

**Propiedades:** `MaxDistance`

## `Assets/_Project/Scripts/Player/CajaDeSuministros.cs`

**Tipos:** `class CajaDeSuministros`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MasCercana` | static | `CajaDeSuministros` | `Vector3 pos, float radio` | 27 |
| `Crear` | static | `CajaDeSuministros` | `Vector3 pos, float segundosDeReposicion` | 46 |
| `Crear` | static | `CajaDeSuministros` | `Vector3 pos` | 54 |

**Propiedades:** `Recogidas`, `Disponible`, `SegundosPropios`, `UnSoloUso`, `AgotadasParaSiempre`

## `Assets/_Project/Scripts/Player/CambioDeAliado.cs`

**Tipos:** `class CambioDeAliado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `CambioDeAliado` | `PlayerInputDriver d` | 49 |
| `Actualizar` |  | `void` | `bool apretada, float dt` | 87 |
| `Cancelar` |  | `void` | — | 108 |
| `MasCercano` |  | `Soldier` | — | 134 |
| `MasCentrado` |  | `Soldier` | `Camera cam` | 150 |

**Propiedades:** `Instancia`, `Resaltando`, `Candidato`, `RombosVisibles`, `Pista`, `Cambios`, `UltimoElegido`

## `Assets/_Project/Scripts/Player/Demolicion.cs`

**Tipos:** `class Demolicion`, `class DemoledorAsalto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SegundosPara` | static | `float` | `ObstacleMarker m` | 23 |
| `EsPuerta` | static | `bool` | `ObstacleMarker m` | 34 |
| `MarcadorApuntado` | static | `ObstacleMarker` | `Transform golpeado, Vector3 punto` | 41 |
| `MarcadorDeLaMira` | static | `ObstacleMarker` | `AimResult aim` | 54 |
| `EsDemolible` | static | `bool` | `ObstacleMarker m, out string motivo` | 64 |
| `DistanciaA` | static | `float` | `Soldier s, ObstacleMarker m` | 78 |
| `AvisarSiNoSePuede` | static | `string` | `Soldier yo, AimResult aim, Ray rayoDeMira, bool apretoE` | 92 |
| `Ejecutar` | static | `void` | `ObstacleMarker m, Soldier quien` | 133 |
| `AsegurarEnAsaltos` | static | `int` | — | 183 |
| `CancelarTodos` | static | `bool` | — | 197 |
| `IniciarComoJugador` |  | `bool` | `ObstacleMarker m, out string motivo` | 208 |
| `IniciarAutomatico` |  | `bool` | `ObstacleMarker m` | 218 |
| `IniciarComoAliado` |  | `bool` | `ObstacleMarker m, out string motivo` | 225 |
| `Cancelar` |  | `void` | `string aviso` | 245 |

**Propiedades:** `Progreso`, `Objetivo`, `EstaCargando`, `Todos`, `HayEnCurso`

## `Assets/_Project/Scripts/Player/KeyBindings.cs`

**Tipos:** `class KeyBindings`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Get` | static | `Key` | `string actionId` | 149 |
| `Set` | static | `string` | `string actionId, Key key` | 155 |
| `ResetToDefaults` | static | `void` | — | 180 |
| `InvalidateCache` | static | `void` | — | 193 |
| `WasPressed` | static | `bool` | `string actionId` | 201 |
| `IsPressed` | static | `bool` | `string actionId` | 210 |
| `WasTapped` | static | `bool` | `string actionId, float holdSeconds = 0.3f` | 230 |
| `IsHeld` | static | `bool` | `string actionId, float holdSeconds = 0.3f` | 248 |
| `HeldSeconds` | static | `float` | `string actionId` | 268 |
| `ForzarInicioDePulsacion` | static | `void` | `string actionId, float segundos` | 283 |
| `HayPulsacionRegistrada` | static | `bool` | `string actionId, float holdSeconds` | 288 |
| `DisplayName` | static | `string` | `string actionId` | 294 |
| `PorDefecto` | static | `Key` | `string actionId` | 316 |
| `NombreDeTecla` | static | `string` | `Key key` | 319 |
| `Etiqueta` | static | `string` | `string actionId` | 353 |
| `Corchetes` | static | `string` | `string actionId` | 356 |
| `Texto` | static | `string` | `string texto` | 370 |

**Propiedades:** `Version`, `AllActions`, `HayReasignadas`

## `Assets/_Project/Scripts/Player/MandoFps.cs`

**Tipos:** `class MandoFps`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Zona` | static | `Vector2` | `Vector2 v` | 20 |

**Propiedades:** `Pad`, `Conectado`, `Mover`, `Mirar`, `Disparar`, `Saltar`, `Agachar`, `Correr`, `Recargar`, `ArmaSiguiente`, `ArmaAnterior`, `Pausa`

## `Assets/_Project/Scripts/Player/MunicionPickup.cs`

**Tipos:** `class MunicionPickup`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CrearGranada` | static | `MunicionPickup` | `Vector3 pos` | 32 |
| `Crear` | static | `MunicionPickup` | `Vector3 pos, Color? colorRombo = null` | 42 |

**Propiedades:** `EsGranada`, `GranadasSoltadas`, `AlturaApoyada`

## `Assets/_Project/Scripts/Player/OrdenesDeEscuadra.cs`

**Tipos:** `class OrdenesDeEscuadra`, `struct PuntoDeCobertura`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `BuscarSegunMirada` | static | `List<PuntoDeCobertura>` | `Vector3 origen, Vector3 dir, int cantidad, float distanciaMin = 2.5f, ` | 19 |
| `CubrirSegunMirada` | static | `int` | `IList<Soldier> soldados, Vector3 origen, Vector3 dir, out Vector3 prim` | 75 |
| `Quietos` | static | `int` | `IEnumerable<Soldier> soldados` | 95 |

## `Assets/_Project/Scripts/Player/OrderHistory.cs`

**Tipos:** `class OrderHistory`, `struct Entry`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Record` | static | `void` | `string description, int actorCount` | 40 |
| `TryGet` | static | `bool` | `int index, out Entry entry` | 51 |
| `Clear` | static | `void` | — | 60 |
| `RecentText` | static | `string` | `int maxLines = 5` | 67 |
| `Snapshot` | static | `IReadOnlyList<Entry>` | — | 84 |

**Propiedades:** `Count`

## `Assets/_Project/Scripts/Player/OrderService.cs`

**Tipos:** `enum FormationKind`, `class OrderService`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `LoManejaElJugador` | static | `bool` | `Soldier s` | 42 |
| `FindNearestFreeAlly` | static | `Soldier` | `Vector3 point, TeamId team, Soldier exclude` | 86 |
| `PuntoAlcanzable` | static | `bool` | `Vector3 desde, Vector3 punto, out Vector3 ajustado` | 134 |
| `IssueMoveOrder` | static | `bool` | `Soldier soldier, Vector3 point, bool queued = false` | 145 |
| `IssueCoverOrder` | static | `bool` | `Soldier soldier, Vector3 point, Collider owner` | 174 |
| `FormationPoints` | static | `Vector3[]` | `Vector3 center, int count` | 200 |
| `FormationPoints` | static | `Vector3[]` | `Vector3 center, Vector3 forward, int count, FormationKind kind` | 209 |
| `FormationPoints` | static | `Vector3[]` | `Vector3 center, Vector3 forward, int count, FormationKind kind, float ` | 218 |
| `SpreadOf` | static | `float` | `IReadOnlyList<Vector3> positions` | 311 |
| `TryResolveDestination` | static | `bool` | `Vector3 point, out Vector3 resuelto` | 361 |
| `IsValidDestination` | static | `bool` | `Vector3 point` | 378 |
| `IssueAttackOrder` | static | `void` | `Soldier soldier, Soldier enemy` | 404 |
| `IssueAttackOrderForSelection` | static | `void` | `IEnumerable<Soldier> selection, Soldier enemy` | 425 |
| `IssueAttackVehicleOrderForSelection` | static | `int` | `IEnumerable<Soldier> selection, Vehicle vehiculo` | 439 |
| `IssueMoveOrderForSelection` | static | `void` | `IEnumerable<Soldier> selection, Vector3 point, bool queued = false` | 460 |
| `IssueFormationOrderForSelection` | static | `void` | `IEnumerable<Soldier> selection, Vector3 center, Vector3 forward, Forma` | 473 |
| `PlayRejectSound` | static | `void` | — | 555 |
| `IssueFollowOrder` | static | `void` | `Soldier soldier, Soldier leader, Vector3 formationOffsetLocal = defaul` | 564 |
| `NombreCorto` | static | `string` | `Soldier s` | 579 |
| `TextoDeSeguimiento` | static | `string` | `IList<Soldier> soldados` | 586 |
| `IssueFollowOrderForSelection` | static | `void` | `IEnumerable<Soldier> selection, Soldier leader, float forzarSegundos =` | 634 |
| `IssueMountOrder` | static | `void` | `Soldier soldier, Vehicle vehicle` | 658 |
| `IssueMountOrderForSelection` | static | `void` | `IEnumerable<Soldier> selection, Vehicle vehicle` | 666 |
| `RegroupSelection` | static | `Vector3[]` | `IEnumerable<Soldier> selection, FormationKind kind = FormationKind.Cua` | 684 |
| `IssueRetreatOrderForSelection` | static | `void` | `IEnumerable<Soldier> selection, float distance = RetreatDistance, floa` | 763 |

**Propiedades:** `RechazosPorOcupado`, `UltimoRechazoPorOcupado`

## `Assets/_Project/Scripts/Player/PedidoDeCuracion.cs`

**Tipos:** `class PedidoDeCuracion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CuracionPorSegundoDe` | static | `int` | `Soldier herido` | 31 |
| `RespetandoOrden` | static | `bool` | `Soldier s` | 43 |
| `SoltarSiEsElEnfermero` | static | `void` | `Soldier s` | 45 |
| `CurandoAlJugador` | static | `bool` | `Soldier poseido` | 79 |
| `MedicoDisponible` | static | `Soldier` | `Soldier excluir = null` | 95 |
| `RescatistaCercano` | static | `Soldier` | `Soldier caido` | 109 |
| `SolicitarReanimar` | static | `bool` | `Soldier caido, Soldier medicoManual = null` | 113 |
| `LimpiarCola` | static | `void` | — | 165 |
| `Solicitar` | static | `bool` | `Soldier herido, Soldier medicoManual = null` | 192 |
| `Botiquin` | static | `bool` | `Soldier medico` | 236 |
| `BuscarEnfermero` | static | `Soldier` | `Soldier herido` | 272 |
| `RechazoActivo` | static | `bool` | `Soldier s` | 289 |
| `CancelarPorElJugador` | static | `void` | — | 291 |
| `Cancelar` | static | `void` | — | 330 |
| `HayCalma` | static | `bool` | `Vector3 punto` | 371 |
| `Tick` | static | `void` | `float dt` | 459 |

**Propiedades:** `Herido`, `Enfermero`, `Activo`, `Reanimando`, `ProgresoDeReanimar`, `Atendiendo`, `EnCola`, `BotiquinDe`, `BotiquinListoEn`, `BotiquinActivo`, `Retenido`, `ReanimacionEsAutomatica`

## `Assets/_Project/Scripts/Player/PlayerBrain.cs`

**Tipos:** `class PlayerBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 16 |
| `Registrar` |  | `void` | — | 17 |
| `Possess` |  | `bool` | `Soldier soldier` | 39 |
| `Move` |  | `void` | `Vector3 worldDirection, float dt` | 68 |
| `RotateYaw` |  | `void` | `float yawDeltaDegrees` | 70 |
| `Fire` |  | `bool` | `Vector3? aimPoint = null` | 90 |

**Propiedades:** `Activo`, `Current`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Contextual.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OrdenableEnLaMira` |  | `IOrdenableAAliados` | `AimResult aim` | 18 |
| `EnviarAInteractuar` |  | `bool` | `IOrdenableAAliados o, int sub` | 25 |
| `OrdenableBajoRayoRts` |  | `IOrdenableAAliados` | `Ray ray` | 52 |
| `MontarDesdeRts` |  | `int` | `AimResult result` | 59 |
| `DemolerDesdeRts` |  | `bool` | `AimResult r` | 72 |
| `EnviarAInteractuarDesdeRts` |  | `bool` | `IOrdenableAAliados o` | 94 |
| `NecesitaCuracion` |  | `bool` | `Soldier s` | 113 |
| `EnviarACurarDesdeRts` |  | `bool` | `Soldier herido` | 116 |
| `AccionContextualDeQ` |  | `string` | `AimResult aim` | 133 |

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Escuadra.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MoverEnEscuadra` |  | `bool` | `Soldier s, int direccion` | 44 |
| `SeleccionarSoldadoDeEscuadra` |  | `bool` | `int indice, bool sumar` | 89 |

## `Assets/_Project/Scripts/Player/PlayerInputDriver.GestoMoverAliado.cs`

**Tipos:** `class PlayerInputDriver`

**Propiedades:** `GestoDeMoverAliadoEnCurso`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Interaccion.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ObjetivoInteractuable` |  | `IInteractable` | — | 34 |
| `PromptDeInteraccion` |  | `string` | — | 61 |
| `RecordarEnemigoApuntadoHace` |  | `void` | `Soldier s, float haceSegundos` | 107 |
| `TryInteractuarConMira` |  | `bool` | — | 144 |

**Propiedades:** `UltimaAccionRapida`, `UltimoEnemigoApuntado`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Radial.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResolverGestoDeQ` |  | `void` | `bool toque, bool sostenido, bool sigueApretada` | 63 |
| `EstaCercaParaSeguirme` | static | `bool` | `Soldier s, Soldier yo` | 140 |
| `SeguirTodosSiOSi` |  | `int` | — | 147 |
| `DestinatariosDeOrden` |  | `List<Soldier>` | — | 181 |
| `EjecutarOrdenDelMenu` |  | `bool` | `int opcion` | 199 |
| `EjecutarOrdenRadial` |  | `bool` | `int categoria, int sub = 0` | 266 |
| `UsarTorreta` |  | `bool` | `TorretaFija t` | 591 |
| `SalirDeTorreta` |  | `void` | — | 618 |

**Propiedades:** `RadialAbierto`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Registro.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 10 |
| `Registrar` |  | `void` | — | 11 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Rts.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AvisarRechazo` |  | `void` | `string reason` | 639 |
| `ClicSobreAliado` |  | `bool` | `Soldier s, bool shift` | 858 |
| `AliadoBajoElRombo` |  | `Soldier` | `Vector2 pantalla` | 869 |

**Propiedades:** `AliadoApuntadoRts`, `MotivoDelResalte`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.Vehiculo.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnterVehicle` |  | `void` | `Vehicle vehicle` | 29 |
| `ExitVehicle` |  | `void` | — | 139 |
| `SwitchSeat` |  | `void` | `VehicleSeatRole newRole` | 443 |
| `PuntoBajoLaMira` |  | `bool` | `out Vector3 punto` | 667 |

**Propiedades:** `CurrentSeat`, `MiraDelCanonFijada`, `InclinacionArtillero`

## `Assets/_Project/Scripts/Player/PlayerInputDriver.cs`

**Tipos:** `class PlayerInputDriver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MostrarProgresoDemolicion` |  | `void` | `float f01` | 332 |
| `OcultarProgresoDemolicion` |  | `void` | — | 333 |
| `SetDestination` |  | `void` | `Vector3 punto` | 500 |
| `CancelDestination` |  | `void` | — | 522 |
| `ToggleVehicleCameraView` |  | `void` | — | 524 |
| `ShowTutorialMessage` |  | `void` | `string text, float holdSeconds = 1.4f` | 533 |
| `ReclamarControl` |  | `void` | `Soldier s` | 847 |
| `FindNearestDownedAlly` |  | `Soldier` | — | 1713 |
| `TryRevivir` |  | `bool` | `Soldier caido, bool sostenidoLoSuficiente` | 1736 |
| `TryResolverCobertura` |  | `bool` | `AimResult r, out Vector3 punto, out Collider dueno` | 2068 |
| `IssueCoverOrderT` |  | `bool` | `Vector3 punto, Collider dueno` | 2105 |
| `IssueCoverOrderForSelection` |  | `int` | `IReadOnlyList<Soldier> seleccion, Vector3 puntoApuntado, Transform obs` | 2129 |
| `SubirATodos` |  | `int` | `Vehicle v` | 2158 |
| `BajarATodos` |  | `int` | `Vehicle v` | 2179 |
| `IssueGroundOrderT` |  | `void` | `Vector3 punto, bool shiftHeld` | 2227 |
| `GOrderOnVehicle` |  | `void` | `Vehicle vehicle` | 2361 |
| `AlternarVista` |  | `void` | — | 2490 |
| `PanearRts` |  | `void` | `Vector3 direccion, bool rapido, float dt` | 2574 |
| `CentrarRtsEnElPoseido` |  | `void` | `Vector3 foco` | 2584 |
| `CentrarRtsEnLaEscuadra` |  | `void` | — | 2589 |
| `SoldadoUnicoSeleccionado` |  | `Soldier` | — | 2616 |
| `SoldadoElegidoParaTab` |  | `Soldier` | — | 2627 |
| `TryPossess` |  | `bool` | `Soldier target` | 2649 |
| `EquipSlot` |  | `void` | `int slot` | 2798 |
| `EquipWeaponHotkey` |  | `void` | `WeaponKind kind` | 2826 |
| `TryIssueVehicleMoveOrder` |  | `bool` | `Vector3 point, Vehicle vehicle = null` | 2852 |
| `ConstruirContextoRadial` |  | `ContextoRadial` | `AimResult aim` | 2982 |

**Propiedades:** `LookSensitivity`, `TurretSensitivity`, `InvertLookY`, `EspecialSostenido`, `RadioDeInteraccion`, `UltimaMira`, `DemolicionEnCurso`, `GranadaApuntando`, `GranadasLanzadasPorElJugador`, `MiraInteractivaActual`, `Mira`, `ApuntadoVisual`, `TieneDestino`, `DestinoActual`, `IsHandlingDeath`, `EsperandoRescate`, `ReviviendoActivo`, `MovimientoTrabadoPorRevivir`, `AnimandoRevivir`, `EnTorretaFija`, `TorretaActual`

## `Assets/_Project/Scripts/Player/PossessionService.cs`

**Tipos:** `class PossessionService`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Swap` | static | `bool` | `PlayerBrain brain, Soldier target` | 15 |

## `Assets/_Project/Scripts/Player/Reanimacion.cs`

**Tipos:** `class Reanimacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ejecutar` | static | `bool` | `Soldier caido, float fraccionDeVida = 1f` | 18 |

## `Assets/_Project/Scripts/Player/Rehen.cs`

**Tipos:** `class Rehen`, `class GiroDeMarcador`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DesactivarMarcador` |  | `void` | — | 92 |

## `Assets/_Project/Scripts/Player/RescateAutomatico.cs`

**Tipos:** `class RescateAutomatico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Solicitar` | static | `bool` | `Soldier caido` | 50 |
| `Cancelar` | static | `void` | — | 82 |
| `Tick` | static | `void` | `float dt` | 90 |

**Propiedades:** `Caido`, `Rescatista`, `Activo`

## `Assets/_Project/Scripts/Player/SelectionController.cs`

**Tipos:** `class SelectionController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SelectSingle` |  | `void` | `Soldier s` | 58 |
| `AddToSelection` |  | `void` | `Soldier s` | 67 |
| `SelectVehicle` |  | `void` | `Vehicle v` | 75 |
| `SelectAll` |  | `void` | `IEnumerable<Soldier> squad` | 86 |
| `SelectWoundedOnly` |  | `bool` | `float threshold01 = 0.5f` | 102 |
| `IsWounded` | static | `bool` | `int current, int max, float threshold01` | 142 |
| `SelectSameTypeOnScreen` |  | `void` | `Soldier reference, Camera cam` | 160 |
| `Clear` |  | `void` | — | 227 |

**Propiedades:** `Instance`, `Selected`, `SelectedVehicle`

## `Assets/_Project/Scripts/Player/TrazadoDeCamino.cs`

**Tipos:** `class TrazadoDeCamino`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Marcar` | static | `bool` | `Vector3 punto` | 46 |
| `Limpiar` | static | `void` | — | 62 |
| `Ejecutar` | static | `int` | `IReadOnlyList<Soldier> seleccion` | 79 |

**Propiedades:** `Puntos`, `Cantidad`, `HayTrazado`

## `Assets/_Project/Scripts/Presentation/AccionesEnCursoView.cs`

**Tipos:** `class AccionesEnCursoView`, `class BarraMundo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `AccionesEnCursoView` | — | 87 |
| `Refrescar` |  | `void` | — | 223 |
| `EsRevivirDelLider` | static | `bool` | `in AccionesEnCurso.Accion a` | 263 |
| `Linea` | static | `string` | `in AccionesEnCurso.Accion a, bool propia` | 307 |

**Propiedades:** `Instancia`, `BarrasVisibles`, `TextoDeEstado`, `TextoDeEstadoCompleto`, `HudVisible`, `RaizDelHud`, `PosicionesDeBarras`, `RellenoDeLaPrimeraBarra`, `TiempoDeLaPrimeraBarra`

## `Assets/_Project/Scripts/Presentation/AjustesDeNivelNov08.cs`

**Tipos:** `class AjustesDeNivelNov08`, `class Vigilante`, `class MarcaLuzAtenuada`, `class MarcaEquipoMovido`, `class MarcaChorroAlineado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `void` | `bool registrar = true` | 106 |

**Propiedades:** `ColliderAgregados`, `Apagados`, `LucesAtenuadas`, `PasadasPorLotes`, `TransformsProcesados`, `EscenarioQuitado`, `GuiasHuerfanasApagadas`, `RellenosHundidos`, `EquiposMovidos`, `ChorrosAlineados`

## `Assets/_Project/Scripts/Presentation/AjustesDeNivelNov11.cs`

**Tipos:** `class AjustesDeNivelNov11`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DebeQuitarse` | static | `bool` | `Transform t` | 18 |
| `Quitar` | static | `bool` | `Transform t` | 28 |

**Propiedades:** `Quitados`

## `Assets/_Project/Scripts/Presentation/AjustesDeNivelOpus.cs`

**Tipos:** `class AjustesDeNivelOpus`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `void` | `OperacionDirector d` | 56 |
| `BloqueosDeLaRuta` | static | `List<Collider>` | `OperacionDirector d, float paso = 3f` | 91 |

**Propiedades:** `BancosCreados`, `ObjetosDeRutaApagados`, `ListoGaleria`, `ListoRuta`

## `Assets/_Project/Scripts/Presentation/AjustesDeNivelR17.cs`

**Tipos:** `class AjustesDeNivelR17`, `class ParpadeoDeLeds`, `class ServidoresVivosR17`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `void` | `OperacionDirector d` | 72 |
| `Preparar` |  | `void` | `List<MeshRenderer> leds` | 395 |
| `Armar` |  | `void` | `Transform grupo, Transform sala` | 471 |

**Propiedades:** `ListoInterior`, `ListoFachada`, `ObjetosCreados`, `CoberturasCreadas`, `CoberturasOmitidas`, `LedsTotales`, `LedsConFase`, `FraccionLedsConFase`, `TextosCreados`, `MaterialesDeFase`, `LedsAsignados`, `BalizasEncendidas`, `HackeoActivo`

## `Assets/_Project/Scripts/Presentation/AjustesDeNivelR19.cs`

**Tipos:** `class AjustesDeNivelR19`, `struct Cara`, `struct Zona`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Punto` | static | `Vector3` | `Cara c, float s, float y, float d` | 93 |
| `CajaEnCara` | static | `Bounds` | `Cara c, float s0, float s1, float y0, float y1, float d0, float d1` | 97 |
| `CajaDeZona` | static | `Bounds` | `Zona z, float haciaAfuera = 1.5f` | 104 |
| `Asoma` | static | `float` | `Cara c, Bounds b` | 107 |
| `EnZonaLibre` | static | `bool` | `Bounds b` | 116 |
| `Aplicar` | static | `void` | — | 146 |

**Propiedades:** `Largo`, `Listo`, `GrupoActual`, `Construcciones`, `ObjetosCreados`, `CoberturasCreadas`, `SolidosCreados`, `PiezasOmitidas`, `Pilastras`, `PilaresDelKit`, `Rejas`, `Luminarias`, `LucesReales`, `ObstaculosRecogidos`

## `Assets/_Project/Scripts/Presentation/AjustesDeNivelR20.cs`

**Tipos:** `class AjustesDeNivelR20`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `HuellaDeTorre` | static | `Rect` | `int i` | 74 |
| `EnZonaReservada` | static | `bool` | `Bounds b` | 90 |
| `Aplicar` | static | `void` | — | 109 |
| `Mostrar` | static | `void` | `bool aplicado` | 119 |
| `PisoEn` | static | `bool` | `float x, float z, out float y` | 197 |

**Propiedades:** `Y`, `Listo`, `GrupoActual`, `Mansion`, `Construcciones`, `ObjetosCreados`, `CoberturasCreadas`, `SolidosCreados`, `PiezasOmitidas`, `LucesReales`, `CadenasRecortadas`, `FlotantesApagados`, `Pedestales`, `RemateApagado`, `Aplicado`, `Llegada`

## `Assets/_Project/Scripts/Presentation/AnimacionDeAccion.cs`

**Tipos:** `enum TipoAccion`, `class AnimacionDeAccion`, `class AnimacionDeAccionSoldado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TipoDeVerbo` | static | `TipoAccion?` | `string verboEs` | 40 |
| `Tick` | static | `void` | `Soldier actor, Vector3 objetivo, TipoAccion tipo, float dt` | 64 |
| `Iniciar` | static | `void` | `Soldier actor, TipoAccion tipo, Vector3 objetivo, float duracion` | 70 |
| `ProgresoDeRecarga` | static | `void` | `Soldier actor, float progreso01, Vector3 objetivo` | 78 |
| `Terminar` | static | `void` | `Soldier actor` | 86 |
| `Activa` | static | `bool` | `Soldier actor` | 92 |
| `TipoActivo` | static | `TipoAccion?` | `Soldier actor` | 98 |
| `TieneRig` | static | `bool` | `Soldier actor` | 105 |
| `DesplazamientoDeManos` | static | `float` | `Soldier actor` | 106 |
| `DesplazamientoMaximoDeManos` | static | `float` | `Soldier actor` | 107 |
| `ReiniciarMedicion` | static | `void` | `Soldier actor` | 108 |
| `Diagnostico` | static | `string` | `Soldier actor` | 109 |
| `AgachadaPropia` | static | `bool` | `Soldier actor` | 110 |
| `Prop` | static | `string` | `Soldier actor` | 111 |
| `Mantener` |  | `void` | `TipoAccion nuevo, Vector3 destino, float segundos` | 171 |
| `Cortar` |  | `void` | — | 191 |

**Propiedades:** `Activa`, `Tipo`, `ProgresoExterno`, `TieneRig`, `DesplazamientoActual`, `DesplazamientoMaximo`, `AgachadaPropia`, `NombreDelProp`

## `Assets/_Project/Scripts/Presentation/AnuncioDeZonas.cs`

**Tipos:** `class AnuncioDeZonas`, `struct Zona`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 15 |
| `RegistrarActivo` |  | `void` | — | 16 |
| `Asegurar` | static | `AnuncioDeZonas` | — | 54 |

**Propiedades:** `Activo`, `ZonaActual`, `NombreActual`

## `Assets/_Project/Scripts/Presentation/ArbolDeTerreno.cs`

**Tipos:** `class ArbolDeTerreno`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DatosPropios` | static | `TerrainData` | `Terrain t` | 22 |
| `AlCaer` |  | `void` | `Vector3 origen, float fuerza` | 35 |

**Propiedades:** `Caidos`

## `Assets/_Project/Scripts/Presentation/ArmaEnLaMano.cs`

**Tipos:** `class ArmaEnLaMano`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Colgar` |  | `bool` | — | 96 |
| `Reposicionar` |  | `void` | `WeaponKind kind` | 153 |

## `Assets/_Project/Scripts/Presentation/AttackLineManager.cs`

**Tipos:** `class AttackLineManager`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DebeDibujar` | static | `bool` | `float distancia, float rangoDelArma, bool enemigoVisible, out float op` | 30 |
| `TieneLinea` |  | `bool` | `int soldadoId` | 126 |
| `Prewarm` | static | `void` | — | 169 |

**Propiedades:** `LineasActivas`

## `Assets/_Project/Scripts/Presentation/AudioDirector.cs`

**Tipos:** `enum SfxChannel`, `struct PerfilEspacial`, `struct VoiceState`, `class AudioDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Para` | static | `PerfilEspacial` | `SfxKind kind` | 40 |
| `GainFor` | static | `float` | `SfxChannel c` | 142 |
| `ChannelSetting` | static | `float` | `SfxChannel c` | 152 |
| `MasterSetting` | static | `float` | — | 160 |
| `SetGain` | static | `void` | `SfxChannel c, float v` | 166 |
| `SetMasterGain` | static | `void` | `float v` | 176 |
| `InvalidateGainCache` | static | `void` | — | 184 |
| `RecorteParaRms` | static | `float` | `float rmsDb` | 205 |
| `RecorteDe` | static | `float` | `AudioClip clip` | 211 |
| `Attenuation` | static | `float` | `float distance` | 256 |
| `Attenuation` | static | `float` | `float distance, PerfilEspacial p` | 264 |
| `CutoffFor` | static | `float` | `float distance, float max` | 273 |
| `CutoffFor` | static | `float` | `float distance` | 287 |
| `NextPitch` | static | `float` | — | 307 |
| `SelectVictim` | static | `int` | `VoiceState[] voices, float newAudibility, float now` | 333 |
| `SonoRecien` | static | `bool` | `string nombreDeClip, int ultimos = 12` | 388 |
| `EnsureVoices` |  | `void` | — | 415 |
| `Play` |  | `void` | `SfxKind kind, Vector3 position, float volume, float priority` | 523 |
| `Play` |  | `void` | `SfxKind kind, Vector3 position, float volume` | 528 |
| `PlayClip` |  | `bool` | `AudioClip clip, Vector3 position, float volume, float priority` | 535 |
| `PlayClip` |  | `bool` | `AudioClip clip, Vector3 position, float volume, float priority, SfxCha` | 541 |
| `PlayClip` |  | `bool` | `AudioClip clip, Vector3 position, float volume, float priority, SfxCha` | 545 |
| `PlayFlat` |  | `bool` | `AudioClip clip, SfxChannel channel, float volume, float priority, floa` | 611 |
| `PlayUi` |  | `bool` | `SfxKind kind, float volume, float priority` | 650 |
| `PlayVoice` |  | `bool` | `SfxKind kind, float volume, float priority` | 656 |
| `PlayAt` | static | `bool` | `SfxKind kind, Vector3 position, float volume, float priority = 1f` | 665 |
| `PlayAt` | static | `bool` | `SfxKind kind, Vector3 position, float volume, float priority, PerfilEs` | 668 |
| `PlayClipAt` | static | `bool` | `AudioClip clip, Vector3 position, float volume, float priority = 1f` | 671 |
| `PlayClipAt` | static | `bool` | `AudioClip clip, Vector3 position, float volume, float priority, Perfil` | 674 |
| `PlayUi2D` | static | `bool` | `SfxKind kind, float volume, float priority = 1f` | 677 |
| `PlayVoice2D` | static | `bool` | `SfxKind kind, float volume, float priority = 1f` | 680 |
| `DistanceOrUnknown` | static | `float` | `Transform listener, Vector3 position` | 683 |
| `Ocluido` |  | `bool` | `Vector3 position` | 691 |
| `ResetStats` |  | `void` | — | 797 |

**Propiedades:** `Instance`, `DroppedCount`, `TotalReproducidos`, `UltimoSonidoTapado`, `VoiceCount`, `FreeVoiceCount`, `ActiveVoiceCount`, `Active3DVoiceCount`, `Active2DVoiceCount`

## `Assets/_Project/Scripts/Presentation/AudioDucking.cs`

**Tipos:** `class AudioDucking`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Duck` | static | `void` | `float intensity01` | 39 |

**Propiedades:** `UserVolumeCeiling`

## `Assets/_Project/Scripts/Presentation/AyudaDeCaido.cs`

**Tipos:** `class AyudaDeCaido`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `DebePedirAyuda` | static | `bool` | `Soldier s` | 20 |
| `Activar` | static | `AyudaDeCaido` | `Soldier s` | 23 |

## `Assets/_Project/Scripts/Presentation/BalizaPulsante.cs`

**Tipos:** `class BalizaPulsante`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configurar` |  | `void` | `Light l, Renderer r, Color emisionHdr, float ciclos, float min, float ` | 21 |

## `Assets/_Project/Scripts/Presentation/BarraDeVidaVehiculo.cs`

**Tipos:** `class BarraDeVidaVehiculo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `BarraDeVidaVehiculo` | `Vehicle v` | 35 |
| `Refrescar` |  | `void` | — | 116 |

**Propiedades:** `Relleno01`, `Visible`, `ColorDelRelleno`

## `Assets/_Project/Scripts/Presentation/BrazoIk.cs`

**Tipos:** `class BrazoIk`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Resolver` | static | `void` | `Transform raiz, Transform brazo, Transform antebrazo, Transform mano, ` | 13 |
| `Suave` | static | `float` | `float k` | 45 |

## `Assets/_Project/Scripts/Presentation/CaidaConExplosion.cs`

**Tipos:** `class CaidaConExplosion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Soltar` | static | `void` | `Transform pivote, Soldier ocupante, Vector3 centroDeLaBase` | 22 |

**Propiedades:** `Caidas`, `Aterrizajes`

## `Assets/_Project/Scripts/Presentation/CaidaDeCuerpos.cs`

**Tipos:** `class CaidaDeCuerpos`, `class Cuerpo`, `class CuerpoEnRampa`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Fijar` |  | `void` | `Soldier s, Vector3 n, float y` | 106 |

**Propiedades:** `Caidos`, `CayendoAhora`, `AcostadosEnRampa`

## `Assets/_Project/Scripts/Presentation/CascadaDeApoyos.cs`

**Tipos:** `class CascadaDeApoyos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsDintel` | static | `bool` | `Collider c` | 23 |
| `TrasDerrumbe` | static | `void` | `Bounds tapa` | 33 |
| `SinApoyoEnUnExtremo` | static | `bool` | `Collider c` | 56 |

**Propiedades:** `DintelesCaidos`

## `Assets/_Project/Scripts/Presentation/ChispasDeMetal.cs`

**Tipos:** `class ChispasDeMetal`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Spawn` | static | `void` | `Vector3 punto, Vector3 normal, int cantidad = ChispasPorImpacto` | 51 |

**Propiedades:** `Rafagas`, `VivasAhora`

## `Assets/_Project/Scripts/Presentation/ColisionesDeLaCiudad.cs`

**Tipos:** `class ColisionesDeLaCiudad`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Corresponde` | static | `bool` | `string n` | 25 |
| `Aplicar` | static | `int` | — | 28 |

**Propiedades:** `Agregados`

## `Assets/_Project/Scripts/Presentation/CoverHologram.cs`

**Tipos:** `class CoverHologram`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `void` | `Soldier quien, Vector3 p, Vector3 frente, Transform obstaculo` | 96 |
| `ResaltarSolo` | static | `void` | `Transform obstaculo` | 124 |
| `Ocultar` | static | `void` | — | 126 |

**Propiedades:** `Instance`, `Visible`, `PuntoActual`, `ModeloActual`

## `Assets/_Project/Scripts/Presentation/CubeFxReactor.cs`

**Tipos:** `class CubeFxReactor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bootstrap` |  | `void` | — | 54 |
| `ReiniciarActivo` | static | `void` | — | 93 |
| `ElegirMuerte` | static | `int` | `Soldier victima` | 262 |
| `ElegirMuertePorAngulo` | static | `int` | `float anguloGrados, bool headshot, bool agachado` | 282 |
| `WriteTint` | static | `void` | `Renderer r, Color c` | 298 |
| `ReadTint` | static | `Color` | `Renderer r` | 310 |

**Propiedades:** `EscalaBase`

## `Assets/_Project/Scripts/Presentation/CuchilladaLenta.cs`

**Tipos:** `class CuchilladaLenta`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetearContadores` | static | `void` | — | 27 |
| `Disparar` | static | `void` | `Vector3 donde` | 30 |

**Propiedades:** `Activa`, `Disparadas`, `UltimoLogro`

## `Assets/_Project/Scripts/Presentation/CuchilloFx.cs`

**Tipos:** `class CuchilloFx`, `class TajoVisual`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetearContadores` | static | `void` | — | 16 |
| `Tajo` | static | `void` | `Soldier dueno, Soldier objetivo` | 18 |
| `Iniciar` |  | `void` | `Transform dueno` | 71 |

**Propiedades:** `Tajos`, `Aciertos`, `SonidosDeSangre`

## `Assets/_Project/Scripts/Presentation/CurandoAnimacion.cs`

**Tipos:** `class CurandoAnimacion`, `class Estado`, `class AvisoCentral`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Animando` | static | `bool` | `Soldier medico` | 28 |
| `CrucesVivas` | static | `int` | `Soldier medico` | 29 |
| `Tick` | static | `void` | `Soldier medico, Soldier herido, float dt, bool orientar = true, bool s` | 85 |
| `Terminar` | static | `void` | `Soldier medico` | 152 |
| `Mostrar` | static | `void` | `string mensaje, float segundos, Color? colorDeFondo = null` | 206 |
| `Ocultar` | static | `void` | — | 217 |

**Propiedades:** `TextoActual`

## `Assets/_Project/Scripts/Presentation/CursorContextual.cs`

**Tipos:** `enum CursorTipo`, `class CursorContextual`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `void` | `CursorTipo tipo` | 16 |
| `Restaurar` | static | `void` | — | 33 |

**Propiedades:** `Actual`

## `Assets/_Project/Scripts/Presentation/DebrisPool.cs`

**Tipos:** `class DebrisPool`, `class Debris`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetIfStale` | static | `void` | — | 28 |
| `ClearAll` | static | `void` | — | 46 |
| `Prewarm` | static | `void` | — | 98 |
| `Spawn` | static | `Debris` | `Vector3 position, Vector3 velocity, Color color, float size, float lif` | 135 |
| `Release` | static | `void` | `Debris d` | 170 |
| `Launch` |  | `void` | `Vector3 position, Vector3 initialVelocity, Color color, float size, fl` | 193 |
| `Recycle` |  | `void` | — | 224 |

**Propiedades:** `ActiveCount`, `TotalCount`

## `Assets/_Project/Scripts/Presentation/DecalPool.cs`

**Tipos:** `enum DecalKind`, `class DecalDesvanecido`, `class DecalAnclado`, `class DecalPool`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` |  | `void` | `SpriteRenderer render, Color color` | 15 |
| `Iniciar` |  | `void` | `SpriteRenderer render, Color color, float mantenerS, float desvanecerS` | 17 |
| `Anclar` |  | `void` | `Collider c` | 37 |
| `Soltar` |  | `void` | — | 44 |
| `AnclaVigente` |  | `bool` | — | 46 |
| `Budget` | static | `int` | `DecalKind kind` | 78 |
| `CountOf` | static | `int` | `DecalKind kind` | 79 |
| `ResetIfStale` | static | `void` | — | 81 |
| `ClearAll` | static | `void` | — | 102 |
| `Prewarm` | static | `void` | — | 143 |
| `Spawn` | static | `GameObject` | `DecalKind kind, Vector3 position, Vector3 normal, float size` | 221 |
| `Spawn` | static | `GameObject` | `DecalKind kind, Vector3 position, Vector3 normal, float size, Collider` | 225 |

**Propiedades:** `Ancla`

## `Assets/_Project/Scripts/Presentation/DestruccionDeVehiculo.cs`

**Tipos:** `class DestruccionDeVehiculo`, `class ChapaVolante`, `class CraterPool`, `class CraterVida`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AlturaDelPiso` | static | `float` | `Vector3 p` | 20 |
| `Chapas` | static | `void` | `Vector3 centro, int cantidad, float fuerza` | 30 |
| `RomperPiezas` | static | `int` | `Transform visual, string[] nombres, Vector3 origen, float fuerza, int ` | 42 |
| `LimpiarTodo` | static | `void` | — | 71 |
| `Lanzar` | static | `void` | `Vector3 pos, Vector3 velocidad, float sueloY` | 114 |
| `LimpiarTodo` | static | `void` | — | 186 |
| `Crear` | static | `CraterVida` | `Vector3 punto, float pisoY, float diametro` | 273 |

**Propiedades:** `ChapasActivas`, `ChapasLanzadas`, `Lanzadas`, `Activas`, `Activos`, `Lanzados`, `Piezas`

## `Assets/_Project/Scripts/Presentation/DestructibilidadDelNivel.cs`

**Tipos:** `class DestructibilidadDelNivel`, `class VigilanteDeDestruccion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnAlcance` | static | `bool` | `Bounds b` | 38 |
| `EsMobiliario` | static | `bool` | `Transform t` | 45 |
| `EstructuraDeMansion` | static | `string` | `Collider c` | 63 |
| `EsEscenaDeOperacion` | static | `bool` | `Collider c` | 95 |
| `PorDiseno` | static | `string` | `Collider c` | 97 |
| `LimiteODeSuelo` | static | `string` | `Collider c` | 109 |
| `EsEstructural` | static | `bool` | `Collider c` | 134 |
| `VidaSegun` | static | `int` | `Collider c` | 137 |
| `TieneLogicaPropia` | static | `bool` | `Collider c` | 157 |
| `YaEsDestructible` | static | `bool` | `Collider c` | 171 |
| `AplicarEnEditor` | static | `int` | — | 176 |
| `Aplicar` | static | `void` | — | 178 |

**Propiedades:** `Convertidos`, `Indestructibilizados`

## `Assets/_Project/Scripts/Presentation/DiamondGizmo.cs`

**Tipos:** `class DiamondGizmo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CrearCara` | static | `GameObject` | `string nombre, Transform padre, float tamano, Material mat` | 69 |
| `NuevoMaterialCompartido` | static | `Material` | `Color color` | 119 |
| `NuevoMaterial` | static | `Material` | `Color color, bool zTestAlways = false` | 128 |
| `TexturaEngranajeConAlfa` | static | `Texture2D` | — | 202 |
| `NuevoMaterialSiempreVisible` | static | `Material` | `Color color, Texture textura = null` | 236 |
| `NuevoMaterialTransparente` | static | `Material` | `Color color, Texture textura, bool zTestAlways = false` | 254 |
| `NuevoMaterialConEngranaje` | static | `Material` | `Color color` | 293 |

## `Assets/_Project/Scripts/Presentation/DianaDeObjetivo.cs`

**Tipos:** `class DianaDeObjetivo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `DianaDeObjetivo` | `Soldier enemigo` | 40 |
| `SobreElEnemigo` | static | `DianaDeObjetivo` | `Soldier s` | 62 |
| `AlguienLoAtaca` | static | `bool` | `Soldier objetivo` | 172 |

**Propiedades:** `Enemigo`, `Edad`, `Activas`

## `Assets/_Project/Scripts/Presentation/EnemyAlertIndicatorView.cs`

**Tipos:** `class EnemyAlertIndicatorView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Recolocar` |  | `void` | `float alturaSobrePivote, float tamanoEnMundo` | 55 |
| `Pulsar` |  | `void` | `Color c` | 71 |

**Propiedades:** `EsferaVisible`, `ColorDeAlerta`, `Marcador`, `EscalaBase`, `Latiendo`, `Latidos`, `IsBlinkingLowHealth`

## `Assets/_Project/Scripts/Presentation/EngranajesDeAccion.cs`

**Tipos:** `class EngranajesDeAccion`, `class Engranaje`, `struct Muestra`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Muestras` | static | `List<Muestra>` | — | 92 |
| `Asegurar` | static | `EngranajesDeAccion` | — | 118 |
| `Refrescar` |  | `void` | — | 188 |

**Propiedades:** `Instancia`, `Activos`, `Visibles`

## `Assets/_Project/Scripts/Presentation/EntityStateDebugView.cs`

**Tipos:** `class EntityStateDebugView`

**Propiedades:** `Visible`

## `Assets/_Project/Scripts/Presentation/Feedback.cs`

**Tipos:** `class Feedback`, `class WorldTag`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reset` | static | `void` | — | 24 |
| `Visual` | static | `void` | `string texto, Vector3? enMundo = null, Color? color = null, bool aviso` | 28 |
| `Accion` | static | `void` | `SfxKind sonido, string texto, Vector3? enMundo = null, Color? color = ` | 38 |
| `ClearAll` | static | `void` | — | 82 |
| `Spawn` | static | `WorldTag` | `Vector3 pos, string text, Color color` | 116 |

**Propiedades:** `Contador`, `UltimoTexto`, `UltimoSonido`, `Inicio`, `Texto`, `Malla`, `Todas`, `ActiveCount`

## `Assets/_Project/Scripts/Presentation/FeedbackDeRevivir.cs`

**Tipos:** `class FeedbackDeRevivir`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` | static | `void` | — | 34 |

**Propiedades:** `Cantidad`, `Ultimo`

## `Assets/_Project/Scripts/Presentation/FlechaDeOleada.cs`

**Tipos:** `class FlechaDeOleada`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `FlechaDeOleada` | `Vector3 centro, Vector3 direccion, float segundos` | 35 |
| `QuitarTodas` | static | `void` | — | 43 |
| `Apagar` |  | `void` | — | 149 |

**Propiedades:** `Activa`, `Centro`, `Direccion`, `Edad`, `Activas`, `Todas`

## `Assets/_Project/Scripts/Presentation/FocoBarredor.cs`

**Tipos:** `class FocoBarredor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configurar` |  | `void` | `float yaw, float cabeceoGrados, float barridoGrados, float ciclosPorSe` | 17 |

## `Assets/_Project/Scripts/Presentation/Fragmentador.cs`

**Tipos:** `class Fragmento`, `class Fragmentador`, `class Lote`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EmularFrame` |  | `void` | `float dt` | 59 |
| `Liberar` |  | `void` | — | 68 |
| `LimpiarTodo` | static | `void` | — | 122 |
| `Precalentar` | static | `void` | — | 183 |
| `Bombear` | static | `void` | — | 329 |
| `Romper` | static | `int` | `Transform objeto, Vector3 origen, float fuerza, int piezas = 0` | 404 |

**Propiedades:** `PendientesDeLanzar`, `MaxLanzadasEnUnFrame`, `PiezasDescartadasPorCupo`, `Lanzados`, `Activos`, `Piezas`

## `Assets/_Project/Scripts/Presentation/FuentesBelicas.cs`

**Tipos:** `class FuentesBelicas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Para` | static | `Font` | `int tamano = 0` | 26 |
| `EsBelica` | static | `bool` | `Font f` | 54 |
| `Aplicar` | static | `int` | — | 57 |
| `Aplicar` | static | `int` | `FindObjectsInactive inactivos` | 59 |
| `Aplicar` | static | `bool` | `Text t, Font titulo, Font texto` | 86 |
| `Aplicar` | static | `bool` | `TextMesh m, Font texto` | 100 |

**Propiedades:** `Cambiados`, `Titulo`, `Texto`

## `Assets/_Project/Scripts/Presentation/FuentesDeAgua.cs`

**Tipos:** `class FuentesDeAgua`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsAgua` | static | `bool` | `string n` | 29 |
| `Aplicar` | static | `int` | — | 32 |
| `ArmarParticulas` | static | `int` | — | 70 |

**Propiedades:** `Aplicadas`, `ParticulasArmadas`, `Solapes`

## `Assets/_Project/Scripts/Presentation/GameOutcomeController.cs`

**Tipos:** `class GameOutcomeController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 19 |
| `Registrar` |  | `void` | — | 20 |
| `Bind` |  | `void` | `GameObject victory, GameObject defeat` | 66 |
| `ShowVictory` |  | `void` | `bool congelar = true, float alfaFondo = 1f` | 212 |
| `ShowDefeat` |  | `void` | `string motivo = null` | 248 |
| `OnCargarGuardadoClicked` |  | `void` | — | 295 |
| `OnRetryClicked` |  | `void` | — | 305 |
| `OnExitClicked` |  | `void` | — | 322 |

**Propiedades:** `Activo`, `IsShowing`, `AlfaFondoDeVictoria`, `VictoriaCongelada`, `BotonCargar`

## `Assets/_Project/Scripts/Presentation/GameplaySceneBootstrap.cs`

**Tipos:** `class GameplaySceneBootstrap`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 18 |
| `RegistrarActivo` |  | `void` | — | 19 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/Presentation/GenericSfx.cs`

**Tipos:** `enum SfxKind`, `class GenericSfx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Precargar` | static | `int` | — | 56 |
| `Get` | static | `AudioClip` | `SfxKind kind` | 73 |
| `GetWeaponShot` | static | `AudioClip` | `WeaponKind kind` | 212 |
| `GetWeaponReload` | static | `AudioClip` | `WeaponKind kind` | 253 |
| `GetWeaponDraw` | static | `AudioClip` | `WeaponKind kind` | 264 |
| `GetWeaponDry` | static | `AudioClip` | `WeaponKind kind` | 275 |
| `PlayOneShot2D` | static | `void` | `AudioClip clip, float volume, float pitch, string name = "OneShotTone"` | 298 |

## `Assets/_Project/Scripts/Presentation/HealthBarView.cs`

**Tipos:** `class HealthBarView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetLodAllowed` |  | `void` | `bool value` | 73 |
| `Bootstrap` |  | `void` | — | 120 |
| `Tick` |  | `bool` | — | 158 |
| `ApplyBillboard` |  | `void` | `Quaternion cameraRotation` | 199 |

**Propiedades:** `LodAllowed`

## `Assets/_Project/Scripts/Presentation/HudIconFactory.cs`

**Tipos:** `class HudIconFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Cuchillo` | static | `Sprite` | — | 24 |
| `Granada` | static | `Sprite` | — | 25 |
| `Reloj` | static | `Sprite` | — | 26 |
| `Escudo` | static | `Sprite` | — | 27 |
| `TexturaGenerada` | static | `Texture2D` | `string nombre` | 40 |

## `Assets/_Project/Scripts/Presentation/ImpactCubes.cs`

**Tipos:** `enum ImpactSurface`, `class ImpactCubes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ColorOf` | static | `Color` | `ImpactSurface s` | 16 |
| `CountFor` | static | `int` | `ImpactSurface s, int damage` | 28 |
| `Spawn` | static | `int` | `Vector3 point, Vector3 normal, ImpactSurface surface, int damage` | 34 |

## `Assets/_Project/Scripts/Presentation/ImpactFx.cs`

**Tipos:** `class ImpactFx`, `enum FxMode`, `class ImpactFxPool`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ClearAll` | static | `void` | — | 190 |
| `RecycleAll` | static | `void` | — | 214 |
| `Spawn` | static | `void` | `Vector3 position, Color color, float peakScale = 0.55f, float duration` | 223 |
| `Prewarm` | static | `void` | — | 235 |
| `SpawnScaledByDamage` | static | `void` | `Vector3 position, Color color, int damage` | 248 |
| `SpawnImpactoDeMetralla` | static | `void` | `Vector3 position, Vector3 surfaceNormal` | 261 |
| `SpawnArmorSparks` | static | `void` | `Vector3 position, Vector3 surfaceNormal` | 274 |
| `SpawnExplosion` | static | `void` | `Vector3 position, float radius` | 288 |
| `SpawnMuzzleBlast` | static | `void` | `Vector3 pos, Vector3 dir, float size, Color? tinte = null` | 296 |
| `SpawnExplosion` | static | `void` | `Vector3 position, float radius, bool conCrater` | 319 |
| `MarcarBando` | static | `void` | `Vector3 position, float radius, SP.Combat.TeamId? bando` | 352 |
| `SpawnMuzzleBlastLite` | static | `void` | `Vector3 pos, Vector3 dir, float size, Color? tinte = null` | 364 |
| `SpawnShockwaveRing` | static | `void` | `Vector3 center, float radius` | 379 |
| `SpawnShockwaveRing` | static | `void` | `Vector3 center, Color color, float radioFinal, float duracion, float d` | 388 |
| `Recycle` |  | `void` | — | 639 |
| `Contains` |  | `bool` | `ImpactFx fx` | 676 |
| `ResetIfStale` |  | `void` | — | 681 |
| `Take` |  | `ImpactFx` | — | 712 |
| `Release` |  | `void` | `ImpactFx fx` | 745 |
| `LimpiarTodo` |  | `void` | — | 755 |
| `RecycleAll` |  | `void` | — | 775 |

**Propiedades:** `Budget`, `ActiveCount`, `ReviveRingsActive`, `Budget`, `ActiveCount`, `TotalCount`

## `Assets/_Project/Scripts/Presentation/IndicadorDeCaidos.cs`

**Tipos:** `class IndicadorDeCaidos`, `class Marca`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TieneMarca` |  | `bool` | `Soldier s` | 34 |
| `TextoDe` |  | `string` | `Soldier s` | 35 |
| `Asegurar` | static | `IndicadorDeCaidos` | — | 47 |

**Propiedades:** `Instancia`, `MarcasVisibles`

## `Assets/_Project/Scripts/Presentation/IndiceDeAdornos.cs`

**Tipos:** `class IndiceDeAdornos`, `struct Entrada`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Invalidar` | static | `void` | — | 30 |
| `Construir` | static | `void` | — | 34 |
| `Candidatos` | static | `void` | `Bounds caja, List<Renderer> destino` | 63 |

**Propiedades:** `Cantidad`, `MsDeConstruccion`, `Construcciones`

## `Assets/_Project/Scripts/Presentation/InteractGearMarker.cs`

**Tipos:** `class InteractGearMarker`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `void` | `Vector3 ancla, bool destacado` | 80 |
| `Ocultar` | static | `void` | — | 131 |

**Propiedades:** `AnguloActual`

## `Assets/_Project/Scripts/Presentation/InteractHintView.cs`

**Tipos:** `class InteractHintView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `InteractHintView` | — | 31 |
| `Mostrar` | static | `void` | `string mensaje` | 87 |
| `Ocultar` | static | `void` | — | 95 |

## `Assets/_Project/Scripts/Presentation/InteractableDiamond.cs`

**Tipos:** `class InteractableDiamond`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Agregar` | static | `InteractableDiamond` | `Transform padre, Vector3 localOffset, Color color, bool enSuelo = fals` | 12 |

## `Assets/_Project/Scripts/Presentation/KillCylinderFx.cs`

**Tipos:** `class KillCylinderFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetIfStale` | static | `void` | — | 33 |
| `Spawn` | static | `void` | `Vector3 position` | 147 |
| `Prewarm` | static | `void` | — | 154 |
| `LimpiarTodo` | static | `void` | — | 173 |
| `Recycle` |  | `void` | — | 241 |

**Propiedades:** `Budget`, `ActiveCount`, `TotalCount`

## `Assets/_Project/Scripts/Presentation/KillFeedbackDirector.cs`

**Tipos:** `class KillFeedbackDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FeedText` |  | `string` | — | 187 |

**Propiedades:** `Instance`, `GroupedKills`, `Streak`, `LastKillWasPlayer`, `LastKiller`, `SlowMotionActive`

## `Assets/_Project/Scripts/Presentation/LightProp.cs`

**Tipos:** `class LightProp`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Knock` |  | `void` | `Vector3 fromDirection` | 26 |

**Propiedades:** `IsKnocked`, `KnockRadius`

## `Assets/_Project/Scripts/Presentation/LimpiezaDeDuplicados.cs`

**Tipos:** `class LimpiezaDeDuplicados`, `struct Clave`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SepararClaraboya` | static | `bool` | — | 37 |
| `Equals` |  | `bool` | `Clave o` | 60 |
| `Equals` |  | `bool` | `object o` | 61 |
| `GetHashCode` |  | `int` | — | 62 |
| `Limpiar` | static | `int` | `out int collidersApagados` | 67 |

**Propiedades:** `Apagados`, `CollidersApagados`

## `Assets/_Project/Scripts/Presentation/LimpiezaDeEscena.cs`

**Tipos:** `class LimpiezaDeEscena`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Limpiar` | static | `int` | — | 50 |
| `ContarHuerfanos` | static | `int` | — | 106 |

## `Assets/_Project/Scripts/Presentation/LoadingScreenController.cs`

**Tipos:** `class DatosDelMapa`, `class MapaDeCarga`, `class LoadingScreenController`

**Propiedades:** `MapaVisible`, `EscenaDelMapa`, `TexturaDelMapa`, `PuntosDelRecorrido`, `PuntosRevelados`, `Hitos`

## `Assets/_Project/Scripts/Presentation/Luminaria.cs`

**Tipos:** `class Luminaria`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TakeDamage` |  | `void` | `int amount, Vector3 hitPoint` | 28 |

**Propiedades:** `Rota`

## `Assets/_Project/Scripts/Presentation/LuminariasEnRts.cs`

**Tipos:** `class LuminariasEnRts`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EsLuminaria` | static | `bool` | `Renderer r` | 39 |
| `Ocultar` |  | `void` | — | 61 |
| `Restaurar` |  | `void` | — | 72 |

**Propiedades:** `Oculto`, `UltimaCantidad`

## `Assets/_Project/Scripts/Presentation/LuzTitilante.cs`

**Tipos:** `class LuzTitilante`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configurar` |  | `void` | `Light l, Transform malla, float amp = 0.28f, float vel = 7f` | 23 |

## `Assets/_Project/Scripts/Presentation/MainMenuController.cs`

**Tipos:** `class MainMenuController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnConfiguracionesClicked` |  | `void` | — | 101 |
| `OnContinuarClicked` |  | `void` | — | 159 |
| `OnPlayClicked` |  | `void` | — | 176 |
| `TextoDeTarjeta` | static | `string` | `int n` | 201 |
| `TarjetaJugable` | static | `bool` | `int n` | 202 |
| `MostrarNiveles` |  | `void` | — | 213 |
| `TextoDeEstadoDelNivel` |  | `string` | `int n` | 294 |
| `NivelResaltado` |  | `bool` | `int n` | 295 |
| `RefrescarProgresoDeNiveles` |  | `void` | — | 297 |
| `ElegirNivel` |  | `void` | `int n` | 327 |
| `MostrarEnDesarrollo` |  | `void` | `int n` | 341 |
| `MostrarDificultad` |  | `void` | — | 391 |
| `IniciarPartida` |  | `void` | `NivelDificultad nivel` | 469 |
| `OnTutorialClicked` |  | `void` | — | 478 |
| `OnTutorialCompletoClicked` |  | `void` | — | 487 |
| `OnExitClicked` |  | `void` | — | 499 |
| `OnConfirmExitNo` |  | `void` | — | 524 |
| `OnConfirmExitYes` |  | `void` | — | 531 |

**Propiedades:** `BotonContinuar`, `BotonConfiguraciones`, `BotonTutorialCompleto`, `PanelNiveles`, `PopupEnDesarrollo`, `UltimoNivelPedido`

## `Assets/_Project/Scripts/Presentation/MatorralDeTerreno.cs`

**Tipos:** `class MatorralDeTerreno`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AlCaer` |  | `void` | `Vector3 origen, float fuerza` | 19 |

**Propiedades:** `Caidos`

## `Assets/_Project/Scripts/Presentation/MenuAmbiente.cs`

**Tipos:** `class MenuAmbiente`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `MenuAmbiente` | `Scene escena` | 36 |

**Propiedades:** `Existe`

## `Assets/_Project/Scripts/Presentation/MinigunFx.cs`

**Tipos:** `class MinigunFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Disparo` | static | `void` | `Vector3 boca, Vector3 dir` | 16 |

**Propiedades:** `Disparos`

## `Assets/_Project/Scripts/Presentation/MinimapAttackerRings.cs`

**Tipos:** `class MinimapAttackerRings`, `class RingState`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 12 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/Presentation/MinimapIcon.cs`

**Tipos:** `class MinimapIcon`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnableFogOfWar` |  | `void` | — | 70 |
| `RepintarPorEquipo` |  | `void` | `bool forzar = false` | 191 |
| `TickFollow` |  | `bool` | — | 493 |
| `ApplyFog` |  | `void` | `bool spotted` | 587 |
| `EnableDirectionMarker` |  | `void` | `int layer, float iconRadius` | 653 |
| `ConvertirEnTriangulo` |  | `bool` | — | 658 |
| `ConvertirEnTrianguloAnidado` |  | `bool` | `Color colorInterior` | 708 |
| `ConvertirEnCirculo` |  | `bool` | — | 777 |
| `ConvertirEnRombo` |  | `bool` | — | 813 |
| `ConvertirEnCuadrado` |  | `bool` | — | 859 |
| `RegistrarVehiculosLibres` | static | `int` | — | 887 |
| `RegistrarObstaculos` | static | `int` | `Color color, float radius = 2.8f` | 913 |
| `Spawn` | static | `MinimapIcon` | `Transform target, Color color, int layer, float radius = 1.6f` | 951 |
| `AsegurarParaVehiculo` | static | `MinimapIcon` | `SP.Vehicles.Vehicle v` | 982 |
| `ExisteIconoPara` | static | `bool` | `Transform target` | 1003 |
| `BuscarPorTarget` | static | `MinimapIcon` | `Transform target` | 1024 |

**Propiedades:** `Target`, `FogEnabled`, `SoldadoId`, `CaidoParpadeando`, `IsRendered`, `TargetPosition`, `EsEstatico`, `UltimoRenderizado`, `EsCuadrado`

## `Assets/_Project/Scripts/Presentation/MiraOptica.cs`

**Tipos:** `class MiraOptica`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `MiraOptica` | `Transform camaraPrincipal, Transform visorDelArma` | 40 |
| `Configurar` |  | `void` | `WeaponKind arma` | 107 |
| `Mostrar` |  | `void` | `bool apuntando` | 141 |
| `Seguir` |  | `void` | `Camera principal, float fovObjetivo` | 157 |

**Propiedades:** `Optica`, `Textura`, `Tubo`, `Forma`, `Amplia`

## `Assets/_Project/Scripts/Presentation/MusicDirector.cs`

**Tipos:** `class MusicDirector`, `class MusicaVictoriaRunner`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PrecargarVictoria` | static | `void` | — | 88 |
| `TocarVictoria` | static | `void` | `float fadeIn = 6f, float fadeOtros = 4f` | 98 |
| `DetenerVictoria` | static | `void` | — | 115 |
| `Tick` | static | `void` | `float dt` | 191 |

**Propiedades:** `GananciaLucha`, `Atenuacion`, `VictoriaSonando`, `VictoriaLista`, `VictoriaGenerando`, `VolumenVictoria`, `VictoriaReproduciendo`, `VolumenDeLoops`, `FactorOtros`

## `Assets/_Project/Scripts/Presentation/MuzzleLightPool.cs`

**Tipos:** `class MuzzleLightPool`, `class MuzzleFlashLight`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Flash` | static | `void` | `Vector3 position, Color color, float intensity = 9f, float range = 14f` | 43 |
| `Flash` |  | `void` | `Vector3 position, Color color, float intensity, float range, float sec` | 94 |
| `ForceOff` |  | `void` | — | 113 |

**Propiedades:** `TotalCount`, `ActiveCount`, `IsOn`, `OffAt`

## `Assets/_Project/Scripts/Presentation/ObjectiveArrowIndicator.cs`

**Tipos:** `class ObjectiveArrowIndicator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `ObjectiveArrowIndicator` | — | 15 |
| `Actualizar` |  | `void` | `Vector3 origenJugador, Vector3 objetivo` | 37 |
| `Ocultar` |  | `void` | — | 68 |

## `Assets/_Project/Scripts/Presentation/ObjectiveDiamondMarker.cs`

**Tipos:** `class ObjectiveDiamondMarker`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `ObjectiveDiamondMarker` | `System.Func<Vector3> obtenerPunto` | 34 |

## `Assets/_Project/Scripts/Presentation/ObstacleMarker.cs`

**Tipos:** `class ObstacleMarker`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` | static | `void` | `float dt` | 49 |
| `ConfigurarVida` |  | `void` | `int vida` | 65 |
| `ConfigurarIndestructible` |  | `void` | — | 67 |
| `ConfigurarExplosivo` |  | `void` | `float radio, int dano, float demora = 2.5f` | 70 |
| `ConfigurarSinNavMesh` |  | `void` | — | 78 |
| `ConfigurarSinRegistro` |  | `void` | — | 84 |
| `ConfigurarSoloExplosiones` |  | `void` | — | 155 |
| `TakeDamage` |  | `void` | `int amount, Vector3? desde = null` | 157 |
| `Demoler` |  | `void` | `Vector3? desde = null, float fuerza = 9f` | 182 |
| `AdornosQueOcultaria` |  | `int` | `Bounds tapa, bool legacy, List<Renderer> salida` | 308 |

**Propiedades:** `EsExplosivo`, `EstaEncendido`, `SinNavMesh`, `SinRegistro`, `MaxHealth`, `EsDestruible`, `CurrentHealth`, `IsCollapsed`, `Stage`, `SoloExplosiones`, `ContagiosVegetales`

## `Assets/_Project/Scripts/Presentation/OcultadorDeArma.cs`

**Tipos:** `class OcultadorDeArma`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ocultar` |  | `void` | `Transform mano, Transform raiz` | 15 |
| `Restaurar` |  | `void` | — | 30 |

**Propiedades:** `Oculta`

## `Assets/_Project/Scripts/Presentation/OndasDeRotor.cs`

**Tipos:** `class OndasDeRotor`, `class Onda`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tick` |  | `void` | `bool emitir, Vector3 centro, float alfa01, float dt` | 101 |

**Propiedades:** `Emitidas`, `Activas`

## `Assets/_Project/Scripts/Presentation/OrderLineManager.cs`

**Tipos:** `class OrderLineManager`, `class Linea`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Estado` |  | `bool` | `int soldadoId, out float alfa, out bool activa, out float edad` | 43 |
| `AlfaSegunEdad` | static | `float` | `float edad` | 53 |
| `Prewarm` | static | `void` | — | 148 |

**Propiedades:** `Instancia`

## `Assets/_Project/Scripts/Presentation/OrderMarkerFx.cs`

**Tipos:** `class OrderMarkerFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetIfStale` | static | `void` | — | 66 |
| `LimpiarTodo` | static | `void` | — | 235 |
| `RecycleAll` | static | `void` | — | 255 |
| `Spawn` | static | `void` | `Vector3 position, Color color, int orderIndex, float duration = 0.6f` | 317 |
| `Spawn` | static | `void` | `Vector3 position, Color color, float duration = 0.6f` | 329 |
| `ClearQueuedMarkers` | static | `void` | — | 341 |
| `SpawnPlan` | static | `OrderMarkerFx` | `Vector3 position, Color color, int orderIndex` | 373 |
| `ReleasePlan` | static | `void` | `OrderMarkerFx m` | 383 |
| `HayOrdenPendienteEn` | static | `bool` | `Vector3 punto` | 403 |
| `PurgarCompletados` | static | `int` | — | 429 |
| `Prewarm` | static | `void` | — | 454 |
| `MasCercanoA` | static | `OrderMarkerFx` | `Vector3 punto, float radio = 1.5f` | 610 |
| `Recycle` |  | `void` | — | 759 |

**Propiedades:** `Budget`, `ActiveCount`, `TotalCount`, `EscalaActual`, `AlfaActual`, `AnguloActual`, `PulsoFinal`, `PuntoDeOrden`

## `Assets/_Project/Scripts/Presentation/PantallaDeResultado.cs`

**Tipos:** `class PantallaDeResultado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Animar` | static | `IEnumerator` | `GameObject panel, List<EstadisticasDeMision.Fila> filas, Text statsVie` | 31 |

**Propiedades:** `Animando`, `FilasMostradas`, `AlfaDeFondoUltimo`, `TituloMostrado`

## `Assets/_Project/Scripts/Presentation/ParticleMaterialFactory.cs`

**Tipos:** `class ParticleMaterialFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Toon` | static | `Texture2D` | `Texture2D src` | 32 |
| `CreateTransparent` | static | `Material` | `Color color, Texture2D textura = null` | 75 |
| `MallaEsfera` | static | `Mesh` | — | 129 |
| `MallaCubo` | static | `Mesh` | — | 162 |

## `Assets/_Project/Scripts/Presentation/PatrolRouteLine.cs`

**Tipos:** `class PatrolRouteLine`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Spawn` | static | `PatrolRouteLine` | `Vector3[] points, Color color, float height = 0.05f` | 36 |

**Propiedades:** `Markers`

## `Assets/_Project/Scripts/Presentation/PauseController.cs`

**Tipos:** `class PauseController`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `GameObject pause, GameObject settings` | 49 |
| `ShowPause` |  | `void` | — | 368 |
| `RefrescarBotonesDeGuardado` |  | `void` | — | 446 |
| `OnGuardarClicked` |  | `void` | — | 463 |
| `OnCargarClicked` |  | `void` | — | 472 |
| `OnContinueClicked` |  | `void` | — | 483 |
| `OnSettingsClicked` |  | `void` | — | 505 |
| `OnSettingsBackClicked` |  | `void` | — | 519 |
| `ToggleControlsOverlay` |  | `void` | — | 551 |
| `OnControlsClicked` |  | `void` | — | 561 |
| `OnControlsBackClicked` |  | `void` | — | 570 |
| `OnRebindClicked` |  | `void` | — | 579 |
| `OnRebindBackClicked` |  | `void` | — | 591 |
| `OnRebindResetClicked` |  | `void` | — | 599 |
| `OnMenuClicked` |  | `void` | — | 612 |
| `OnConfirmExitNo` |  | `void` | — | 621 |
| `OnConfirmExitYes` |  | `void` | — | 629 |

**Propiedades:** `IsPaused`, `BotonGuardar`, `BotonCargar`, `TextoDeLaNota`, `IsControlsOverlayOpen`

## `Assets/_Project/Scripts/Presentation/PisoInteractableHighlight.cs`

**Tipos:** `class PisoInteractableHighlight`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Agregar` | static | `PisoInteractableHighlight` | `Transform objetivo, float radio, float yOffsetAlPiso = -0.4f` | 29 |

## `Assets/_Project/Scripts/Presentation/PolvorinSinCartelFlotante.cs`

**Tipos:** `class PolvorinSinCartelFlotante`

**Propiedades:** `CartelesRetirados`

## `Assets/_Project/Scripts/Presentation/PossessedMarkerView.cs`

**Tipos:** `class PossessedMarkerView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetLodAllowed` |  | `void` | `bool value` | 31 |
| `TryGetLodProbe` |  | `bool` | `out Vector3 position` | 53 |
| `Tick` |  | `bool` | — | 92 |
| `SetInitial` |  | `void` | `Soldier soldier` | 123 |

**Propiedades:** `LodAllowed`

## `Assets/_Project/Scripts/Presentation/PostFxDirector.cs`

**Tipos:** `class PostFxDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PulseDamageAberration` |  | `void` | `float amount01` | 144 |
| `SetSpeedBlur` |  | `void` | `float amount01` | 151 |
| `EnableOnCamera` | static | `void` | `Camera cam` | 206 |

**Propiedades:** `Instance`, `AberrationIntensity`, `BlurIntensity`, `VolumeWeight`

## `Assets/_Project/Scripts/Presentation/PrecalentadoDeCombate.cs`

**Tipos:** `class PrecalentadoDeCombate`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ejecutar` | static | `void` | — | 17 |

**Propiedades:** `Hecho`, `Resumen`

## `Assets/_Project/Scripts/Presentation/PrevisualizacionDeCoberturas.cs`

**Tipos:** `class PrevisualizacionDeCoberturas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AlphaDelPunto` | static | `float` | `int i` | 22 |
| `RadioDelPunto` | static | `float` | `int i` | 23 |
| `Mostrar` | static | `int` | `IReadOnlyList<Soldier> seleccion, Vector3 puntoApuntado, Transform obs` | 53 |
| `Ocultar` | static | `void` | — | 101 |

**Propiedades:** `Resaltadas`

## `Assets/_Project/Scripts/Presentation/RachaDeBajas.cs`

**Tipos:** `class RachaDeBajas`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MultiplicadorPara` | static | `float` | `int duenoId` | 42 |
| `NombreDeRacha` | static | `string` | `int n` | 48 |
| `SinEnfriamiento` |  | `void` | — | 129 |

**Propiedades:** `Instancia`, `Multikill`, `Racha`, `FuriaActiva`, `FuriaRestante`, `EnfriamientoRestante`, `SoldadoConFuria`, `AuraVisible`

## `Assets/_Project/Scripts/Presentation/RagdollDeExplosion.cs`

**Tipos:** `class RagdollDeExplosion`, `struct Hueso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Lanzar` | static | `bool` | `Soldier s, Vector3 origen, float fuerza = FuerzaBase` | 47 |
| `Desarmar` |  | `void` | — | 124 |

**Propiedades:** `Activo`, `CantidadDeCuerpos`, `TotalLanzados`

## `Assets/_Project/Scripts/Presentation/RetiroDeEnemigosCaidos.cs`

**Tipos:** `class RetiroDeEnemigosCaidos`, `enum Fase`, `class Cadaver`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FaseDe` | static | `Fase?` | `Soldier s` | 48 |
| `FaseEn` | static | `Fase` | `float t, float espera` | 51 |
| `AplicaEn` | static | `bool` | `string escena` | 98 |
| `Registrar` | static | `void` | `Soldier s, GameObject arma = null` | 127 |
| `Tick` | static | `void` | `float dt` | 145 |

**Propiedades:** `Retirados`, `Desintegrados`, `CubosLanzados`, `UltimosCubos`, `Cancelados`, `EnCurso`, `Pendientes`, `PolvosAlCaer`, `ArmasSoltadas`

## `Assets/_Project/Scripts/Presentation/RevivePromptView.cs`

**Tipos:** `class RevivePromptView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bootstrap` |  | `void` | — | 38 |
| `Tick` |  | `bool` | — | 49 |
| `ApplyBillboard` |  | `void` | `Quaternion cameraRotation` | 61 |
| `Construir` | static | `RevivePromptView` | `Transform unidad` | 70 |
| `RegistrarTodas` | static | `int` | — | 128 |

**Propiedades:** `IsVisible`

## `Assets/_Project/Scripts/Presentation/RoleIconFactory.cs`

**Tipos:** `class RoleIconFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `For` | static | `Sprite` | `RoleType role` | 21 |
| `WorldIconTexture` | static | `Texture2D` | `RoleType role` | 50 |
| `WorldIconTextureForWeapon` | static | `Texture2D` | `WeaponKind kind` | 76 |

## `Assets/_Project/Scripts/Presentation/RomboVisibilidad.cs`

**Tipos:** `class RomboVisibilidad`

**Propiedades:** `Suprimidos`

## `Assets/_Project/Scripts/Presentation/RutaAlObjetivo.cs`

**Tipos:** `class RutaAlObjetivo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `RutaAlObjetivo` | — | 22 |

## `Assets/_Project/Scripts/Presentation/SafeMaterial.cs`

**Tipos:** `class SafeMaterial`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RegistrarOrigen` | static | `void` | `int saltar = 2` | 26 |
| `Create` | static | `Material` | `Color color` | 91 |
| `CreateLinea` | static | `Material` | `Color color` | 125 |
| `CreateShared` | static | `Material` | — | 140 |
| `LiberarDe` | static | `void` | `Component raiz` | 144 |

## `Assets/_Project/Scripts/Presentation/SafeMaterialTint.cs`

**Tipos:** `class SafeMaterialTint`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetColor` |  | `void` | `Color c` | 23 |

## `Assets/_Project/Scripts/Presentation/SalaDespejadaEnRts.cs`

**Tipos:** `class SalaDespejadaEnRts`

**Propiedades:** `PiezasOcultas`

## `Assets/_Project/Scripts/Presentation/SangreFx.cs`

**Tipos:** `class SangreFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ResetearContadores` | static | `void` | — | 24 |
| `Spawn` | static | `ParticleSystem` | `Vector3 punto, Vector3 dir` | 71 |

**Propiedades:** `Rafagas`, `Manchas`, `VivasAhora`

## `Assets/_Project/Scripts/Presentation/SelectionRingFx.cs`

**Tipos:** `class SelectionRingFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TrackHealth` |  | `void` | `Soldier soldier` | 25 |
| `SetColor` |  | `void` | `Color c` | 48 |
| `ResetSpawnCount` | static | `void` | — | 64 |
| `Spawn` | static | `SelectionRingFx` | `Transform target, Color color, float radius = 0.75f` | 66 |
| `FlashAcknowledge` |  | `void` | — | 95 |

**Propiedades:** `SpawnCount`

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Faro.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `VidrioRoto` | static | `AudioClip` | — | 9 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Francotirador.cs`

**Tipos:** `class SfxSintetico`, `class SniperFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EstampidoDeFrancotirador` | static | `AudioClip` | — | 11 |
| `ReiniciarFrancotirador` | static | `void` | — | 35 |
| `Disparo` | static | `void` | `Vector3 boca, Vector3 dir, bool propio, bool conVisual = true` | 47 |

**Propiedades:** `Disparos`

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Fuentes.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AguaDeFuente` | static | `AudioClip` | — | 10 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Graves.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SubGolpeDatos` | static | `float[]` | `int sr` | 13 |
| `RetumboDeExplosionDatos` | static | `float[]` | `int sr` | 33 |
| `SubGolpe` | static | `AudioClip` | — | 57 |
| `DestruccionVehiculo` | static | `AudioClip` | — | 65 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Operacion.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Logro` | static | `AudioClip` | — | 39 |
| `ObjetivoCumplido` | static | `AudioClip` | — | 52 |
| `ImpactoPesado` | static | `AudioClip` | — | 70 |
| `BalaImpacto` | static | `AudioClip` | — | 86 |
| `Orugas` | static | `AudioClip` | — | 117 |
| `MotorCamioneta` | static | `AudioClip` | — | 142 |
| `RuedasCamioneta` | static | `AudioClip` | — | 165 |
| `AmbienteDesierto` | static | `AudioClip` | — | 184 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Perro.cs`

**Tipos:** `class SfxSintetico`, `class Resonador`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Poner` |  | `void` | `float f, float q` | 15 |
| `Paso` |  | `float` | `float x` | 20 |
| `Ladrido` | static | `AudioClip` | `bool corto` | 67 |
| `GruniidoDePerro` | static | `AudioClip` | — | 83 |
| `PasoDePerro` | static | `AudioClip` | — | 107 |
| `PasoPesado` | static | `AudioClip` | — | 116 |
| `ImpactoEscudo` | static | `AudioClip` | — | 126 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.RafagaHeli.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RafagaDeHeli` | static | `AudioClip` | — | 13 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Victoria.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `HimnoDeVictoriaDatos` | static | `float[]` | `int sr = HimnoSR` | 107 |
| `ClipDelHimno` | static | `AudioClip` | `float[] datos, int sr = HimnoSR` | 223 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.Victoria2.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `HimnoEpicoDatos` | static | `float[]` | `int sr = HimnoEpicoSR` | 167 |
| `ClipDelHimnoEpico` | static | `AudioClip` | `float[] datos, int sr = HimnoEpicoSR` | 360 |

## `Assets/_Project/Scripts/Presentation/SfxSintetico.cs`

**Tipos:** `class SfxSintetico`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Explosion` | static | `AudioClip` | — | 129 |
| `LanzamientoDeCohete` | static | `AudioClip` | — | 147 |
| `GranadaSeguro` | static | `AudioClip` | — | 162 |
| `GranadaLanzada` | static | `AudioClip` | — | 171 |
| `GranadaRebote` | static | `AudioClip` | — | 179 |
| `CuchilloTajo` | static | `AudioClip` | — | 187 |
| `CuchilloImpacto` | static | `AudioClip` | — | 196 |
| `CuchilloSangre` | static | `AudioClip` | — | 206 |
| `RejaAbriendo` | static | `AudioClip` | — | 220 |
| `Salto` | static | `AudioClip` | — | 231 |
| `Aterrizaje` | static | `AudioClip` | — | 239 |
| `RadialAbrir` | static | `AudioClip` | — | 251 |
| `RadialTick` | static | `AudioClip` | — | 259 |
| `RadialConfirmar` | static | `AudioClip` | — | 266 |
| `RadialCancelar` | static | `AudioClip` | — | 274 |
| `CuracionInicio` | static | `AudioClip` | — | 282 |
| `CuracionFin` | static | `AudioClip` | — | 290 |
| `Reanimar` | static | `AudioClip` | — | 300 |
| `CargaPlantada` | static | `AudioClip` | — | 314 |
| `CargaTic` | static | `AudioClip` | — | 321 |
| `Recarga` | static | `AudioClip` | `WeaponKind arma` | 332 |
| `Desenfundar` | static | `AudioClip` | `WeaponKind arma` | 432 |
| `GatilloVacio` | static | `AudioClip` | `WeaponKind arma` | 450 |

## `Assets/_Project/Scripts/Presentation/ShapeMarkerFx.cs`

**Tipos:** `class ShapeMarkerFx`, `class LiberarMaterialClonado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `MatCirculo` | static | `Material` | `Color c` | 10 |
| `MaterialDeDestino` | static | `Material` | — | 46 |
| `CrearMarcador` | static | `GameObject` | `Color c, float radio` | 90 |

## `Assets/_Project/Scripts/Presentation/SiluetasDeMinimapa.cs`

**Tipos:** `class SiluetaMinimapa`, `class SiluetasDeMinimapa`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Registrar` | static | `int` | — | 79 |

**Propiedades:** `Nombres`, `Cantidad`, `Raiz`

## `Assets/_Project/Scripts/Presentation/SoldierAnimatorDriver.cs`

**Tipos:** `class SoldierAnimatorDriver`

**Propiedades:** `PesoCapaDisparoActual`, `AlturaMinimaDeApoyo`, `DesfaseDelModelo`

## `Assets/_Project/Scripts/Presentation/SoldierGrenadeAnim.cs`

**Tipos:** `class SoldierGrenadeAnim`

**Propiedades:** `Activo`, `Progreso`, `Mano`

## `Assets/_Project/Scripts/Presentation/SoldierMeleeAnim.cs`

**Tipos:** `class SoldierMeleeAnim`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` |  | `bool` | — | 60 |

**Propiedades:** `Activo`, `Progreso`, `Mano`, `Cuchillo`

## `Assets/_Project/Scripts/Presentation/SombrasDeLuces.cs`

**Tipos:** `class SombrasDeLuces`

**Propiedades:** `LucesAtenuadas`, `SolesGestionados`

## `Assets/_Project/Scripts/Presentation/SonidosDeOperacion.cs`

**Tipos:** `class SonidosDeOperacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `IniciarAmbiente` | static | `void` | `float volumen = 0.5f` | 89 |
| `DetenerAmbiente` | static | `void` | — | 107 |

**Propiedades:** `Instancia`, `Logros`, `VehiculosConSonido`, `AmbienteActivo`

## `Assets/_Project/Scripts/Presentation/SparkleBurstFx.cs`

**Tipos:** `class SparkleBurstFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Spawn` | static | `void` | `Vector3 position, Color color, float duration = 0.8f, float radius = 2` | 100 |
| `Tick` | static | `void` | — | 145 |
| `ClearAll` | static | `void` | — | 158 |

**Propiedades:** `ActiveCount`

## `Assets/_Project/Scripts/Presentation/SpriteFx.cs`

**Tipos:** `class SpritesReales`, `class SpriteFx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Obtener` | static | `Sprite` | `string nombre` | 17 |
| `Precargar` | static | `int` | — | 32 |
| `LimpiarTodo` | static | `void` | — | 59 |
| `Precalentar` | static | `void` | — | 67 |
| `Lanzar` | static | `SpriteFx` | `string sprite, Vector3 pos, Color color, float tam0, float tam1, float` | 102 |
| `Explosion` | static | `int` | `Vector3 pos, float radio` | 166 |
| `Golpe` | static | `void` | `Vector3 pos, Color color, float tam` | 197 |

**Propiedades:** `Activos`, `Lanzados`

## `Assets/_Project/Scripts/Presentation/SquadStateIndicatorView.cs`

**Tipos:** `class SquadStateIndicatorView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Apuntar` | static | `void` | `Soldier aliado` | 52 |

## `Assets/_Project/Scripts/Presentation/Subtitulos.cs`

**Tipos:** `class Subtitulos`, `enum Tam`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Poner` | static | `void` | `bool v` | 28 |
| `PonerTamano` | static | `void` | `Tam t` | 35 |
| `SiguienteTamano` | static | `void` | — | 41 |
| `TextoDeTamano` | static | `string` | — | 42 |
| `Etiqueta` | static | `string` | `string nombreDeClip` | 51 |
| `Lado` | static | `string` | `Vector3 oyente, float yawGrados, Vector3 fuente` | 66 |
| `Describir` | static | `string` | `string nombreDeClip, Vector3 oyente, float yawGrados, Vector3 fuente` | 75 |
| `Anunciar` | static | `void` | `AudioClip clip, Vector3 posicion` | 85 |

**Propiedades:** `Activos`, `Tamano`, `Escala`, `Emitidos`

## `Assets/_Project/Scripts/Presentation/SubtitulosView.cs`

**Tipos:** `class SubtitulosView`, `struct Renglon`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `SubtitulosView` | — | 33 |
| `Mostrar` | static | `void` | `string linea, float segundos = Segundos` | 92 |
| `VistaPrevia` | static | `void` | — | 106 |
| `Limpiar` | static | `void` | — | 108 |

**Propiedades:** `TextoActual`, `TamanoDeFuenteActual`, `RenglonesVivos`, `TamanoDeFuente`

## `Assets/_Project/Scripts/Presentation/TechoOcultable.cs`

**Tipos:** `class TechoOcultable`

**Propiedades:** `Oculto`

## `Assets/_Project/Scripts/Presentation/TitulosDeObjetosOcultos.cs`

**Tipos:** `class TitulosDeObjetosOcultos`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Aplicar` | static | `int` | — | 32 |

**Propiedades:** `Ocultos`

## `Assets/_Project/Scripts/Presentation/TomaDeVictoria.cs`

**Tipos:** `class TomaDeVictoria`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `void` | — | 23 |
| `Detener` | static | `void` | — | 30 |

**Propiedades:** `Activa`

## `Assets/_Project/Scripts/Presentation/TransparenciaDeOclusores.cs`

**Tipos:** `class TransparenciaDeOclusores`, `class Estado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EstaTransparente` |  | `bool` | `Renderer r` | 39 |

**Propiedades:** `Instancia`, `CantidadTransparentes`

## `Assets/_Project/Scripts/Presentation/TrayectoriaGranadaView.cs`

**Tipos:** `class TrayectoriaGranadaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `TrayectoriaGranadaView` | — | 29 |
| `ClearAll` | static | `void` | — | 42 |
| `Mostrar` |  | `void` | `Vector3 origen, Vector3 velocidad, Transform ignorar` | 96 |
| `Ocultar` |  | `void` | — | 141 |

**Propiedades:** `Instancia`, `Visible`, `Caida`, `CantidadDePuntos`

## `Assets/_Project/Scripts/Presentation/UnitLabelView.cs`

**Tipos:** `class UnitLabelView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bootstrap` |  | `void` | — | 51 |
| `Tick` |  | `bool` | `bool enRts` | 83 |
| `ApplyBillboard` |  | `void` | `Quaternion cameraRotation` | 137 |
| `Construir` | static | `UnitLabelView` | `Transform unidad` | 158 |
| `RegistrarTodas` | static | `int` | — | 224 |

**Propiedades:** `CurrentText`, `IsVisible`

## `Assets/_Project/Scripts/Presentation/UnitLocatorCylinder.cs`

**Tipos:** `class UnitLocatorCylinder`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 97 |
| `EnRts` | static | `bool` | — | 115 |
| `AlturaRomboAliado` | static | `float` | — | 120 |

**Propiedades:** `EscalaActual`, `MarcadorVisible`, `SiempreEncima`

## `Assets/_Project/Scripts/Presentation/VehicleFxReactor.cs`

**Tipos:** `class VehicleFxReactor`, `class VehicleSmokePuff`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bootstrap` |  | `void` | — | 33 |
| `Begin` |  | `void` | `Vector3 origin` | 204 |

## `Assets/_Project/Scripts/Presentation/VehicleMountIndicator.cs`

**Tipos:** `class VehicleMountIndicator`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `VehicleMountIndicator` | — | 27 |
| `Show` |  | `void` | `Vehicle vehicle, IEnumerable<Soldier> incomingAllies, bool puedeMontar` | 131 |
| `Hide` |  | `void` | — | 162 |

**Propiedades:** `UltimoPuedeMontar`

## `Assets/_Project/Scripts/Presentation/WorldUiDirector.cs`

**Tipos:** `class WorldUiDirector`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Register` | static | `void` | `HealthBarView v` | 45 |
| `Unregister` | static | `void` | `HealthBarView v` | 46 |
| `Register` | static | `void` | `MinimapIcon v` | 48 |
| `Unregister` | static | `void` | `MinimapIcon v` | 49 |
| `Register` | static | `void` | `PossessedMarkerView v` | 52 |
| `Unregister` | static | `void` | `PossessedMarkerView v` | 53 |
| `Register` | static | `void` | `UnitLabelView v` | 55 |
| `Unregister` | static | `void` | `UnitLabelView v` | 56 |
| `Register` | static | `void` | `RevivePromptView v` | 58 |
| `Unregister` | static | `void` | `RevivePromptView v` | 59 |
| `Tick` |  | `void` | — | 148 |
| `Revelar` | static | `void` | `Soldier s, float segundos` | 331 |
| `EstaReveladoTemporal` | static | `bool` | `int id` | 336 |
| `EnsurePopulated` | static | `void` | — | 361 |
| `Clear` | static | `void` | — | 378 |

**Propiedades:** `MinimapIcons`, `RegisteredCount`, `VisibleCount`, `CulledCount`, `IsDrivingUpdates`

## `Assets/_Project/Scripts/Tutorial/AutoplayRegistro.cs`

**Tipos:** `class LineaLog`, `class MuestraAutoplay`, `class CapturaAutoplay`, `class PasoAutoplay`, `class CorridaAutoplay`, `class EstadoVivoAutoplay`, `class AutoplayRegistro`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `AutoplayRegistro` | `GameObject donde, PlayerInputDriver driver, TutorialManager tm, bool c` | 89 |
| `Evento` |  | `void` | `string tipo, string detalle` | 170 |
| `PasoInicio` |  | `void` | `int indice, TutorialManager.Paso p` | 225 |
| `Reintento` |  | `void` | `string motivo` | 235 |
| `ActualizarIntentos` |  | `void` | `int n` | 236 |
| `Tope` |  | `void` | `float s` | 237 |
| `IniciarDurante` |  | `void` | — | 239 |
| `PasoFin` |  | `IEnumerator` | `string resultado` | 259 |
| `Capturar` |  | `IEnumerator` | `string fase` | 301 |
| `Finalizar` |  | `void` | `string resultado` | 428 |

**Propiedades:** `Actual`, `RunId`, `Carpeta`, `Corrida`

## `Assets/_Project/Scripts/Tutorial/CatalogoDelTutorial.cs`

**Tipos:** `class CatalogoDelTutorial`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 13 |
| `RegistrarActivo` |  | `void` | — | 14 |
| `CamposVacios` |  | `System.Collections.Generic.List<string>` | — | 31 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/Tutorial/EntradaVirtual.cs`

**Tipos:** `class EntradaVirtual`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RestaurarHumano` | static | `void` | — | 56 |
| `Asegurar` | static | `EntradaVirtual` | `GameObject donde` | 67 |
| `Apretar` |  | `void` | `params Key[] teclas` | 91 |
| `Soltar` |  | `void` | `params Key[] teclas` | 92 |
| `BotonIzquierdo` |  | `void` | `bool abajo` | 93 |
| `BotonDerecho` |  | `void` | `bool abajo` | 94 |
| `Mover` |  | `void` | `Vector2 delta` | 96 |
| `SoltarTodo` |  | `void` | — | 97 |
| `EstaApretada` |  | `bool` | `Key k` | 98 |

**Propiedades:** `Actual`, `IgnorarHumano`

## `Assets/_Project/Scripts/Tutorial/KeyCapView.cs`

**Tipos:** `class TutorialTextures`, `enum Estado`, `class KeyCapView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Tecla` | static | `Texture2D` | `int w, int h, Estado e` | 27 |
| `Mouse` | static | `Texture2D` | `int modo` | 61 |
| `Casilla` | static | `Texture2D` | `bool hecha` | 97 |
| `Crear` | static | `KeyCapView` | `Transform padre, string token, Font fuente` | 154 |

**Propiedades:** `Token`, `Encendida`, `Hecha`

## `Assets/_Project/Scripts/Tutorial/MarcaDeObjetivosEnMinimapa.cs`

**Tipos:** `class MarcaDeObjetivosEnMinimapa`, `class Marca`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `MarcaDeObjetivosEnMinimapa` | — | 37 |
| `PosicionDe` |  | `Vector3` | `int i` | 49 |

**Propiedades:** `Instancia`, `Visibles`, `EnElBorde`

## `Assets/_Project/Scripts/Tutorial/TutorialAutoPlayer.cs`

**Tipos:** `class TutorialAutoPlayer`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Lanzar` | static | `TutorialAutoPlayer` | `int desdePaso = 0, bool ignorarHumano = true, bool capturas = true` | 54 |

**Propiedades:** `PasosOk`, `PasosConReintento`, `PasosSaltados`, `PasosFallidos`, `Cerrada`, `RunId`, `Carpeta`

## `Assets/_Project/Scripts/Tutorial/TutorialBeacon.cs`

**Tipos:** `class TutorialBeacon`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AlfaSegunDistanciaAMira` | static | `float` | `float distanciaPx` | 31 |
| `Crear` | static | `TutorialBeacon` | `string texto, Color color, Vector3 posicion, Transform sigue = null, f` | 41 |
| `OcultarAnillo` |  | `void` | — | 57 |
| `QuitarTodas` | static | `void` | — | 59 |
| `Quitar` |  | `void` | — | 66 |
| `OcultarColumna` |  | `void` | — | 78 |

**Propiedades:** `Activas`, `Texto`, `AlfaEtiqueta`, `AnilloVisible`

## `Assets/_Project/Scripts/Tutorial/TutorialFlags.cs`

**Tipos:** `class TutorialFlags`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` |  | `void` | — | 82 |

## `Assets/_Project/Scripts/Tutorial/TutorialLog.cs`

**Tipos:** `class TutorialLog`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Reiniciar` | static | `void` | — | 22 |
| `Escribir` | static | `void` | `string prefijo, string mensaje` | 31 |
| `Paso` | static | `void` | `int indice, int total, string titulo, string mensaje` | 40 |
| `Sub` | static | `void` | `int indice, int total, string titulo, int sub, int subTotal, string te` | 43 |

**Propiedades:** `Lineas`

## `Assets/_Project/Scripts/Tutorial/TutorialManager.Simple.cs`

**Tipos:** `class TutorialManager`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `EnemigosVivosDeLaOla` |  | `int` | — | 246 |

**Propiedades:** `OlaDelCanonLanzada`, `Pasos`, `AnilloDeLaBalizaDelTanqueVisible`, `HayBalizaDelTanque`, `UltimoErrorDeMiraGrados`

## `Assets/_Project/Scripts/Tutorial/TutorialManager.cs`

**Tipos:** `class TutorialManager`, `class Sub`, `class Paso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CoberturaDePractica` |  | `GameObject` | `int numero` | 252 |
| `PonerVidaDePractica` | static | `void` | `Soldier s` | 1353 |
| `SaltarPaso` |  | `void` | — | 1820 |
| `BorrarProgreso` | static | `void` | — | 1850 |
| `SaltarPasoDelJugador` |  | `void` | — | 1870 |
| `Retomar` |  | `bool` | — | 1879 |
| `RegruparAliados` |  | `void` | `float distanciaMaxima = 14f` | 1889 |
| `DireccionHacia` | static | `string` | `Vector3 desde, float yawGrados, Vector3 objetivo` | 1928 |
| `Finalizar` |  | `void` | — | 1940 |
| `IrAlNivel1` |  | `void` | — | 1951 |
| `Reintentar` |  | `void` | — | 1962 |
| `VolverAlMenu` |  | `void` | — | 1968 |

**Propiedades:** `Instance`, `Indice`, `Total`, `Terminado`, `EnPausa`, `Ui`, `TiempoTotal`, `PasoActual`, `DuracionPorPaso`, `Bajas`, `TextoActual`, `Dummy`, `Pared`, `Destruible`, `ZonaA`, `ZonaB`, `Meta`, `EnemigoCuchillo`, `EnemigoGranada`, `EnemigoAtaque`, `MuroDePractica`, `TorretaDePractica`, `ClaveProgreso`, `SegundosDeAyudaActual`, `PasoGuardado`, `Retomando`

## `Assets/_Project/Scripts/Tutorial/TutorialUI.cs`

**Tipos:** `class TutorialUI`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `TutorialUI` | `Transform canvas` | 43 |
| `MostrarPaso` |  | `void` | `int indice, int total, string tituloPaso, string[] textosSub, string l` | 195 |
| `Refrescar` |  | `void` | `string textoInstruccion, bool[] hechas, string[] textosSub, string tex` | 242 |
| `TeclaEncendida` |  | `bool` | `string token` | 311 |
| `TeclaHecha` |  | `bool` | `string token` | 317 |
| `OcultarPanel` |  | `void` | — | 323 |
| `DestelloDePaso` |  | `void` | `string texto, Color color` | 325 |
| `Mensaje` |  | `void` | `string texto, Color color` | 332 |

**Propiedades:** `TextoInstruccion`, `TextoTitulo`, `TextoCabecera`, `TextoPista`, `TextoBanner`, `Teclas`, `SubsVisibles`, `Panel`

## `Assets/_Project/Scripts/Tutorial/VictoriaTutorial.cs`

**Tipos:** `class VictoriaTutorial`, `struct Cubito`, `class Confeti`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Iniciar` | static | `VictoriaTutorial` | `TutorialManager m, Vector3 centro` | 46 |

**Propiedades:** `PanelVisible`, `CubitosVivos`, `ConfetiActivo`, `BotonRepetir`, `BotonMenu`, `BotonSiguiente`, `TituloDelPanel`, `Actual`

## `Assets/_Project/Scripts/UI/AimUI.cs`

**Tipos:** `class AimUI`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SetCrosshairScale` |  | `void` | `float scale` | 30 |
| `SetCrosshairZoomScale` |  | `void` | `float multiplier` | 44 |
| `SetSpread01` |  | `void` | `float fraction` | 55 |
| `SetCrosshairStyle` |  | `void` | `Sprite sprite, float lado` | 64 |
| `SetBaseCrosshairHidden` |  | `void` | `bool hidden` | 80 |
| `SetCrosshairColor` |  | `void` | `Color color` | 165 |
| `BindAmmoWarning` |  | `void` | `Text text` | 178 |
| `UpdateReloadCircle` |  | `void` | `SP.Combat.WeaponHolder weapon` | 225 |
| `UpdateAmmoWarning` |  | `void` | `SP.Combat.WeaponHolder weapon` | 259 |
| `SetVisible` |  | `void` | `bool visible` | 274 |
| `Bind` |  | `void` | `Text prompt, Image cross` | 289 |
| `BindSoldierInfo` |  | `void` | `GameObject panel, Text info` | 305 |
| `BindVehicleInfo` |  | `void` | `GameObject panel, Image[] squares` | 320 |
| `Initialize` |  | `void` | — | 328 |
| `SetWatchedShooter` |  | `void` | `int soldierId` | 422 |
| `UpdateFromAimResult` |  | `void` | `AimResult result` | 590 |

**Propiedades:** `CurrentAimTintColor`, `FormaInteractuable`, `CurrentPrompt`, `IsVisible`, `CurrentPulseFrequency`

## `Assets/_Project/Scripts/UI/AjustesDeJuego.Graficos.cs`

**Tipos:** `class AjustesDeJuego`, `enum NivelDeIluminacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `NombreDeCalidad` | static | `string` | `int nivel` | 41 |
| `TextoCalidad` | static | `string` | — | 42 |
| `PonerCalidad` | static | `void` | `int nivel` | 45 |
| `SiguienteCalidad` | static | `void` | — | 52 |
| `TextoIluminacion` | static | `string` | — | 87 |
| `PonerIluminacion` | static | `void` | `NivelDeIluminacion n` | 88 |
| `SiguienteIluminacion` | static | `void` | — | 94 |
| `TextoBrillo` | static | `string` | — | 97 |
| `PonerBrillo` | static | `void` | `float b` | 98 |
| `SiguienteBrillo` | static | `void` | — | 104 |

**Propiedades:** `Iluminacion`, `Brillo`, `VersionGrafica`, `CalidadActual`, `CantidadDeCalidades`, `EscalaDeRenderActual`

## `Assets/_Project/Scripts/UI/AjustesDeJuego.cs`

**Tipos:** `class AjustesDeJuego`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TextoEscala` | static | `string` | — | 26 |
| `SiguienteEscala` | static | `void` | — | 27 |
| `PonerEscala` | static | `void` | `float e` | 32 |
| `AplicarEscala` | static | `void` | — | 38 |
| `Resoluciones` | static | `List<Resolution>` | — | 84 |
| `IndiceResolucion` | static | `int` | — | 98 |
| `TextoResolucion` | static | `string` | — | 106 |
| `AlternarPantallaCompleta` | static | `void` | — | 108 |
| `SiguienteResolucion` | static | `void` | — | 109 |
| `AplicarPantalla` | static | `void` | — | 111 |
| `PonerDaltonismo` | static | `void` | `bool v` | 120 |
| `PonerHudMinimo` | static | `void` | `bool v` | 121 |
| `Adaptar` | static | `Color` | `Color c` | 124 |

**Propiedades:** `Daltonismo`, `HudMinimo`, `Escala`, `PantallaCompleta`

## `Assets/_Project/Scripts/UI/AlertQueue.cs`

**Tipos:** `enum AlertPriority`, `struct PendingAlert`, `class AlertQueue`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clear` | static | `void` | — | 79 |
| `Push` | static | `void` | `string message, AlertPriority priority, float seconds` | 87 |
| `PushAt` | static | `void` | `string message, AlertPriority priority, float seconds, float now` | 93 |
| `TryDequeue` | static | `bool` | `out string message, out float seconds` | 132 |
| `NotifyFinished` | static | `void` | — | 162 |
| `SelectNext` | static | `int` | `PendingAlert[] pending, float now` | 180 |
| `IsStale` | static | `bool` | `PendingAlert alert, float now` | 203 |

**Propiedades:** `PendingCount`, `IsBusy`, `CurrentPriority`

## `Assets/_Project/Scripts/UI/AliadosSinEstorbo.cs`

**Tipos:** `class AliadosSinEstorbo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `void` | — | 24 |
| `Actualizar` |  | `void` | `Camera cam` | 32 |

**Propiedades:** `Ocultos`, `Instancia`

## `Assets/_Project/Scripts/UI/AvisoUnico.cs`

**Tipos:** `class AvisoUnico`, `struct Aviso`, `struct Fijado`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Normalizar` | static | `string` | `string t` | 60 |
| `MostrarVibrante` | static | `void` | `string mensaje, float segundos = 2.5f, Color? color = null, int priori` | 72 |
| `Mostrar` | static | `void` | `string mensaje, float segundos = 3f, Color? color = null, int priorida` | 75 |
| `Fijo` | static | `void` | `string clave, string mensaje, Color? color = null` | 97 |
| `FijoPermanente` | static | `void` | `string clave, string mensaje, Color? color = null` | 108 |
| `FijoVibrante` | static | `void` | `string clave, string mensaje, Color? color = null` | 115 |
| `QuitarFijo` | static | `void` | `string clave` | 121 |
| `Limpiar` | static | `void` | — | 122 |

**Propiedades:** `TextoActual`, `Visible`, `Historial`, `HayTemporal`

## `Assets/_Project/Scripts/UI/AyudasContextuales.cs`

**Tipos:** `class AyudasContextuales`, `struct Def`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `PonerActivas` | static | `void` | `bool v` | 56 |
| `Vista` | static | `bool` | `string id` | 61 |
| `ResetearVistos` | static | `void` | — | 62 |
| `Asegurar` | static | `AyudasContextuales` | — | 80 |
| `Mostrar` | static | `bool` | `string id, bool siempre = false` | 91 |
| `Ocultar` | static | `void` | `string id, bool marcarVista = true` | 107 |

**Propiedades:** `IdActual`, `Visible`, `Mostradas`, `TextoDeTeclas`, `SoloTeclasComoTexto`, `PanelRect`, `Activas`

## `Assets/_Project/Scripts/UI/ButtonSfx.cs`

**Tipos:** `class ButtonSfx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `OnPointerEnter` |  | `void` | `PointerEventData eventData` | 51 |
| `OnPointerExit` |  | `void` | `PointerEventData eventData` | 58 |
| `Attach` | static | `void` | `Button button` | 88 |

## `Assets/_Project/Scripts/UI/CapasDeHud.cs`

**Tipos:** `class CapasDeHud`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ModoTanque` | static | `void` | `bool activo` | 36 |
| `SoldadoSeleccionado` | static | `SP.Actors.Soldier` | — | 108 |
| `ActivarModo` | static | `void` | `ControlMode modo` | 130 |

**Propiedades:** `Instancia`, `EnRts`, `EnModoTanque`

## `Assets/_Project/Scripts/UI/CartelDeRacha.cs`

**Tipos:** `class CartelDeRacha`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `void` | `string texto, int nivelDeRacha` | 72 |
| `MostrarFuria` | static | `void` | `string texto` | 86 |

**Propiedades:** `Instancia`, `Visible`, `Texto`, `FuriaVisible`, `TextoFuria`, `EscalaActual`

## `Assets/_Project/Scripts/UI/CartelVolverView.cs`

**Tipos:** `interface IObjetivoParaVolver`, `class CartelVolverView`, `class FuenteMision`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Forzar` | static | `void` | `float segundos` | 28 |
| `Distancia` |  | `float` | — | 54 |
| `Umbral` |  | `float` | — | 55 |
| `Punto` |  | `Vector3` | — | 67 |
| `Crear` | static | `CartelVolverView` | `IObjetivoParaVolver fuente = null, Transform padre = null` | 71 |

**Propiedades:** `Actual`, `Forzado`, `Alfa`, `SegundosAlejandose`, `Visible`, `TextoActual`, `TieneCollider`, `Activa`

## `Assets/_Project/Scripts/UI/CirculoDeProgreso.cs`

**Tipos:** `class CirculoDeProgreso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Construir` | static | `CirculoDeProgreso` | `Transform padre, float diametro, Color colorFondo, Color colorRelleno` | 75 |
| `SetProgreso` |  | `void` | `float valor01` | 107 |
| `SetVisible` |  | `void` | `bool visible` | 112 |

**Propiedades:** `Relleno`, `Fondo`

## `Assets/_Project/Scripts/UI/ControlsTable.cs`

**Tipos:** `enum ControlContext`, `struct ControlEntry`, `class ControlsTable`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `For` | static | `IEnumerable<ControlEntry>` | `ControlContext ctx` | 183 |
| `LineFor` | static | `string` | `ControlContext ctx` | 193 |
| `LineFor` | static | `string` | `ControlContext ctx, int maxEntries` | 196 |
| `FullText` | static | `string` | — | 212 |
| `DisplayKeyFor` | static | `string` | `ControlEntry e` | 226 |
| `HeaderFor` | static | `string` | `ControlContext ctx` | 235 |
| `FormatKey` | static | `string` | `string key` | 250 |
| `Validate` | static | `bool` | `out string problem` | 262 |

## `Assets/_Project/Scripts/UI/DamageDirectionView.cs`

**Tipos:** `class DamageDirectionView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image arrowImage, PlayerBrain playerBrain` | 21 |
| `Initialize` |  | `void` | — | 99 |

## `Assets/_Project/Scripts/UI/DamageVignetteView.cs`

**Tipos:** `class DamageVignetteView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image img, PlayerBrain playerBrain` | 23 |
| `SetSpeedFraction` |  | `void` | `float frac01` | 125 |

**Propiedades:** `CurrentAlpha`, `CurrentRedAlpha`

## `Assets/_Project/Scripts/UI/DeadNoticeView.cs`

**Tipos:** `class DeadNoticeView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text, CanvasGroup canvasGroup` | 15 |
| `Show` |  | `void` | `string message, float fadeSeconds = 3f` | 41 |

## `Assets/_Project/Scripts/UI/Diagramador.cs`

**Tipos:** `class Diagramador`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AcomodarConfirmarSalida` | static | `void` | `GameObject panel` | 43 |
| `AcomodarResultado` | static | `void` | `GameObject panel` | 68 |
| `AcomodarSelectionCount` | static | `void` | `GameObject countPanel` | 96 |
| `ContarSolapes` | static | `int` | `GameObject panel` | 115 |

## `Assets/_Project/Scripts/UI/EngranajeDeRevivir.cs`

**Tipos:** `class EngranajeDeRevivir`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `void` | `Transform padre, float progreso01` | 39 |
| `Ocultar` | static | `void` | — | 51 |

**Propiedades:** `Visible`, `Fill`

## `Assets/_Project/Scripts/UI/EstadoIconFactory.cs`

**Tipos:** `enum EstadoDeFila`, `class EstadoIconFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Para` | static | `Sprite` | `EstadoDeFila e` | 15 |
| `Disco` | static | `Sprite` | — | 26 |

## `Assets/_Project/Scripts/UI/EstiloDeAjustes.cs`

**Tipos:** `class EstiloDeAjustes`, `class SliderDeAjuste`, `class InterruptorDeAjuste`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Redondeado` | static | `Sprite` | — | 33 |
| `Contorno` | static | `Sprite` | — | 38 |
| `Circulo` | static | `Sprite` | — | 43 |
| `AcentoDe` | static | `Color` | `string nombre` | 88 |
| `Vestir` | static | `void` | `RectTransform panel` | 96 |
| `VestirBoton` | static | `void` | `Transform boton, bool principal = false` | 259 |
| `Configurar` |  | `void` | `Slider s, Image pistaIm, RectTransform perillaRt, Image nucleoIm, Imag` | 295 |
| `OnPointerEnter` |  | `void` | `PointerEventData e` | 323 |
| `OnPointerExit` |  | `void` | `PointerEventData e` | 324 |
| `OnPointerDown` |  | `void` | `PointerEventData e` | 325 |
| `OnPointerUp` |  | `void` | `PointerEventData e` | 326 |
| `Configurar` |  | `void` | `Toggle t, Image fondoIm, RectTransform perillaRt` | 359 |
| `OnPointerEnter` |  | `void` | `PointerEventData e` | 375 |
| `OnPointerExit` |  | `void` | `PointerEventData e` | 376 |

**Propiedades:** `Apretado`

## `Assets/_Project/Scripts/UI/FlechaDeObjetivo.cs`

**Tipos:** `class FlechaDeObjetivo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `FlechaDeObjetivo` | `Transform objetivo, string nombre, Color color` | 28 |
| `Quitar` |  | `void` | — | 61 |

**Propiedades:** `Visible`, `EnBorde`, `TextoActual`

## `Assets/_Project/Scripts/UI/FondoOpaco.cs`

**Tipos:** `class FondoOpaco`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AsegurarContraste` | static | `void` | `Text texto` | 59 |
| `Poner` | static | `Image` | `Text texto` | 72 |
| `LlevarArribaAlCentro` | static | `void` | `RectTransform rt, float margenDesdeArriba = AlturaLibreArriba` | 178 |

## `Assets/_Project/Scripts/UI/GroupCardsView.cs`

**Tipos:** `class GroupCardsView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text[] slots` | 34 |
| `SetGroups` |  | `void` | `IReadOnlyList<List<Soldier>> groups` | 42 |
| `Refresh` |  | `void` | — | 59 |
| `Summarize` | static | `void` | `List<Soldier> group, out int vivos, out float vidaPromedio` | 98 |

## `Assets/_Project/Scripts/UI/HeadshotPopup.cs`

**Tipos:** `class HeadshotPopup`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `void` | `bool mata` | 16 |

**Propiedades:** `Visible`, `Texto`

## `Assets/_Project/Scripts/UI/HudDeTanqueSimple.cs`

**Tipos:** `class HudDeTanqueSimple`, `class Marca`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `RectEnPantalla` | static | `Rect` | `RectTransform rt` | 26 |
| `Mostrar` | static | `void` | `Vehicle v` | 39 |
| `Destellar` | static | `void` | — | 51 |
| `Ocultar` | static | `void` | — | 52 |
| `Rellenar` | static | `void` | `Image img, float f` | 133 |
| `RegistrarImpactoEn` | static | `void` | `Vehicle v, Vector3 origen` | 240 |

**Propiedades:** `Instancia`, `Visible`, `FraccionDeVida`, `FraccionDeRecarga`, `InsigniaDeDiosVisible`, `AnchoDeLaBarraDeVida`, `RectDeVida`, `RectDeRecarga`, `RectDeInsignia`, `AnchoRellenoDeVida`, `ColorDeMarca`, `AngulosActivos`, `CantidadDeMarcas`, `RectDelAnillo`, `AnilloActivo`

## `Assets/_Project/Scripts/UI/ImpactoEnVehiculoView.cs`

**Tipos:** `class ImpactoEnVehiculoView`

**Propiedades:** `Instancia`, `Mostrados`, `AlphaActual`, `UltimaIntensidad`

## `Assets/_Project/Scripts/UI/IndicadorDeExposicion.cs`

**Tipos:** `class IndicadorDeExposicion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Crear` | static | `IndicadorDeExposicion` | `Transform raiz` | 19 |

## `Assets/_Project/Scripts/UI/InstructionBannerView.cs`

**Tipos:** `class InstructionBannerView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text` | 22 |
| `SetText` |  | `void` | `string message` | 32 |

## `Assets/_Project/Scripts/UI/KeyRebindView.cs`

**Tipos:** `class KeyRebindView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TextOfRow` |  | `string` | `int i` | 36 |
| `Bind` |  | `void` | `Button[] rows, Text[] labels, string[] actionIds` | 53 |
| `BeginListening` |  | `void` | `int row` | 75 |
| `ShouldIgnoreCapture` | static | `bool` | `int listenStartFrame, int currentFrame` | 91 |
| `RefreshAll` |  | `void` | — | 134 |
| `NameOf` | static | `string` | `string actionId` | 179 |

**Propiedades:** `IsListening`

## `Assets/_Project/Scripts/UI/KillFeedView.cs`

**Tipos:** `class KillFeedView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text` | 20 |
| `ShowKill` |  | `void` | — | 40 |

## `Assets/_Project/Scripts/UI/LayoutDeAjustes.cs`

**Tipos:** `class LayoutDeAjustes`, `struct Resultado`, `struct Fila`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `LayoutDeAjustes` | `GameObject settingsPanel` | 49 |
| `AreaDelCanvas` |  | `Vector2` | — | 90 |
| `Aplicar` |  | `void` | — | 98 |
| `Aplicar` |  | `void` | `Vector2 area` | 100 |
| `Diagnosticar` | static | `List<string>` | `GameObject settingsPanel, Vector2 area` | 252 |

**Propiedades:** `Ultimo`, `Aplicaciones`

## `Assets/_Project/Scripts/UI/LowHealthPulseView.cs`

**Tipos:** `class LowHealthPulseView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image image` | 60 |

**Propiedades:** `CurrentAlpha`

## `Assets/_Project/Scripts/UI/MarcaDeImpacto.cs`

**Tipos:** `class MarcaDeImpacto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` |  | `void` | `bool esBaja, bool conHeadshot = false` | 165 |

**Propiedades:** `Instancia`, `Mostradas`, `UltimaFueBaja`, `UltimaFueHeadshot`, `Visible`, `EsBaja`, `EsHeadshot`, `DuracionActual`, `AnilloVisible`, `AnilloDobleVisible`, `RadioDelAnillo`, `RayasActivas`, `EscalaActual`

## `Assets/_Project/Scripts/UI/MenuDeOrdenes.cs`

**Tipos:** `class ContextoRadial`, `class MenuDeOrdenes`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` |  | `void` | `int cat, bool contextual, params int[] opciones` | 29 |
| `ReiniciarActivo` | static | `void` | — | 58 |
| `RegistrarActivo` |  | `void` | — | 59 |
| `PonerPista` | static | `void` | `int categoria, int opcion = -1` | 171 |
| `EsVisible` |  | `bool` | `int categoria` | 278 |
| `EsContextual` |  | `bool` | `int categoria` | 279 |
| `Bind` |  | `void` | `Text texto, CanvasGroup canvasGroup` | 282 |
| `PonerSoldados` |  | `void` | `string s1, string s2, string s3, bool m1 = false, bool m2 = false, boo` | 309 |
| `SoldadoDeOpcion` | static | `int` | `int cat, int sub` | 320 |
| `NombreDeOpcion` | static | `string` | `int categoria, int sub` | 345 |
| `NombreCorto` | static | `string` | `int categoria` | 354 |
| `Partir` | static | `string` | `string s` | 364 |
| `Abrir` |  | `void` | — | 406 |
| `Abrir` |  | `void` | `ContextoRadial ctx` | 411 |
| `CancelarSeleccion` |  | `void` | — | 458 |
| `Cerrar` |  | `void` | — | 467 |
| `MoverSeleccion` |  | `void` | `Vector2 delta` | 480 |
| `ElegirDirecto` |  | `void` | `int categoria, int sub = -1` | 533 |
| `CategoriaDeTecla` |  | `int` | `int tecla` | 567 |
| `AsegurarEnEscena` | static | `MenuDeOrdenes` | — | 777 |
| `Construir` | static | `MenuDeOrdenes` | `Transform padre` | 920 |
| `LeerTecla` | static | `int` | — | 990 |

**Propiedades:** `Activo`, `Apertura01`, `Cerrandose`, `Abierto`, `Seleccion`, `Sub`, `EsRadial`, `EnAnilloExterior`, `CategoriasVisibles`, `OpcionesVisibles`

## `Assets/_Project/Scripts/UI/MilitaryButtonSkin.cs`

**Tipos:** `class MilitaryButtonSkin`

**Propiedades:** `Shared`

## `Assets/_Project/Scripts/UI/MinimapFollow.cs`

**Tipos:** `class MinimapFollow`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 25 |
| `RegistrarActivo` |  | `void` | — | 26 |
| `TryMinimapPointToWorld` |  | `bool` | `Vector2 localPoint, out Vector3 world` | 221 |
| `TryWorldToMinimapPoint` |  | `bool` | `Vector3 world, out Vector2 localPoint` | 261 |
| `AplicarTamanoInicial` |  | `void` | — | 415 |
| `AplicarTamanoGuardado` |  | `void` | — | 436 |
| `AlternarTamano` |  | `bool` | — | 441 |
| `TamanoFijo` |  | `Vector2` | `int indice` | 455 |
| `CiclarTamanoFijo` |  | `int` | — | 461 |

**Propiedades:** `Activo`, `MinimapRect`, `MinimapCamera`, `GroundY`, `MapHalfExtent`, `Giro`, `Agrandado`, `Marco`, `IndiceTamanoFijo`

## `Assets/_Project/Scripts/UI/MiraDeTorreta.cs`

**Tipos:** `class MiraDeTorreta`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Ocultar` | static | `void` | — | 48 |
| `Actualizar` | static | `void` | `Transform canvasRoot, Camera cam, TurretWeapon arma, Transform vehicul` | 55 |

**Propiedades:** `Visible`, `CrucetaVisible`, `RomboVisible`, `TextoDelBlanco`, `ApuntaAEnemigo`, `EstadoDeCruceta`, `ColorDeCruceta`, `VidaDelBlanco01`, `Recarga01`, `PosicionRomboPx`

## `Assets/_Project/Scripts/UI/MirillaView.cs`

**Tipos:** `class MirillaView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `MirillaView` | `Transform canvasRoot` | 46 |
| `Actualizar` |  | `void` | `bool zoom, ReticleStyle estilo, Color tinte` | 95 |
| `Ocultar` |  | `void` | — | 170 |
| `SpriteDe` | static | `Sprite` | `ReticleStyle e` | 179 |

**Propiedades:** `Visible`, `Estilo`, `Alfa`, `Reticula`, `Instancia`

## `Assets/_Project/Scripts/UI/MissionStatusView.cs`

**Tipos:** `class MissionStatusView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Refresh` |  | `void` | — | 40 |

## `Assets/_Project/Scripts/UI/ModeToastView.cs`

**Tipos:** `class ModeToastView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `SubirSobreElTemporizador` | static | `void` | `bool subir` | 21 |
| `Bind` |  | `void` | `Text text, CanvasGroup canvasGroup` | 33 |
| `Show` |  | `void` | `string text, float fadeSeconds = 1f` | 54 |

## `Assets/_Project/Scripts/UI/ModoDiosView.cs`

**Tipos:** `class ModoDiosView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 14 |
| `RegistrarActivo` |  | `void` | — | 15 |
| `Asegurar` | static | `ModoDiosView` | `Transform canvasRoot` | 31 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/UI/OffscreenAllyMarkerView.cs`

**Tipos:** `class OffscreenAllyMarkerView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image[] arrows` | 80 |
| `SetSquad` |  | `void` | `IEnumerable<Soldier> soldiers` | 86 |

**Propiedades:** `VisibleMarkerCount`

## `Assets/_Project/Scripts/UI/OffscreenKillMarkerView.cs`

**Tipos:** `class OffscreenKillMarkerView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image image` | 23 |
| `Report` |  | `void` | `Vector3 worldPosition` | 30 |

**Propiedades:** `IsShowing`, `ArrowPosition`

## `Assets/_Project/Scripts/UI/PanelAjustesExtra.cs`

**Tipos:** `class PanelAjustesExtra`, `class SelectorSfx`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Preparar` | static | `void` | `GameObject settingsPanel` | 18 |
| `Refrescar` | static | `void` | `Transform panel` | 209 |
| `AplicarHudMinimo` | static | `void` | `Transform canvas` | 232 |
| `OnPointerEnter` |  | `void` | `UnityEngine.EventSystems.PointerEventData e` | 248 |
| `OnPointerClick` |  | `void` | `UnityEngine.EventSystems.PointerEventData e` | 249 |

## `Assets/_Project/Scripts/UI/PanelDeDano.cs`

**Tipos:** `class PanelDeDano`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `PanelDeDano` | `GameObject settingsPanel` | 20 |
| `RefrescarEn` | static | `void` | `Transform panel` | 32 |
| `Refrescar` |  | `void` | — | 84 |

## `Assets/_Project/Scripts/UI/PanelDeMando.cs`

**Tipos:** `class PanelDeMando`, `struct Paso`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `PanelDeMando` | — | 43 |
| `Quitar` | static | `void` | — | 53 |
| `MostrarBotonSoltar` |  | `void` | `bool si` | 121 |
| `PulsarBotonSoltar` |  | `void` | — | 122 |
| `Fijar` |  | `void` | `IList<Paso> pasos, IList<bool> hechos, int actual` | 125 |
| `Aviso` |  | `void` | `string texto, Color color` | 151 |
| `Mostrar` |  | `void` | `bool si` | 162 |

**Propiedades:** `Instancia`, `Actual`, `Hechos`, `TextoActual`, `TextoAviso`, `Visible`, `Filas`, `RectDelPanel`, `BotonSoltarVisible`

## `Assets/_Project/Scripts/UI/PanelDeReasignacion.cs`

**Tipos:** `class PanelDeReasignacion`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Acomodar` | static | `void` | `RectTransform panel` | 15 |
| `EsReasignable` | static | `bool` | `string accion` | 77 |

## `Assets/_Project/Scripts/UI/PerfHudView.cs`

**Tipos:** `class PerfHudView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text` | 42 |
| `Toggle` |  | `void` | — | 48 |

**Propiedades:** `Visible`, `MedianMs`, `P95Ms`

## `Assets/_Project/Scripts/UI/PhaseBannerView.cs`

**Tipos:** `class PhaseBannerView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text` | 14 |
| `Show` |  | `void` | `string message, float holdSeconds = 2.2f` | 43 |

## `Assets/_Project/Scripts/UI/PlayerHealthView.cs`

**Tipos:** `class PlayerHealthView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text, Image fillImage` | 24 |
| `UpdateFrom` |  | `void` | `Soldier soldier` | 48 |

## `Assets/_Project/Scripts/UI/RadialIconFactory.cs`

**Tipos:** `class RadialIconFactory`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Calavera` | static | `Sprite` | — | 26 |
| `ForCategoria` | static | `Sprite` | `int categoria` | 29 |
| `ForOpcion` | static | `Sprite` | `int categoria, int sub` | 49 |

## `Assets/_Project/Scripts/UI/RespawnPromptView.cs`

**Tipos:** `class RespawnPromptView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Mostrar` | static | `void` | — | 59 |
| `Ocultar` | static | `void` | — | 68 |
| `Tick` | static | `void` | — | 78 |

## `Assets/_Project/Scripts/UI/RosterRowView.cs`

**Tipos:** `class RosterRowView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ClicSimple` |  | `void` | — | 190 |
| `Bind` |  | `void` | `Soldier soldier, int index, bool milicia = false` | 198 |
| `OnPointerClick` |  | `void` | `PointerEventData eventData` | 401 |

**Propiedades:** `Soldier`, `SoldierId`, `Index`, `Estado`, `EsMilicia`, `IsHighlighted`

## `Assets/_Project/Scripts/UI/RosterView.cs`

**Tipos:** `class RosterView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 17 |
| `RegistrarActivo` |  | `void` | — | 18 |
| `SetRowPrefab` |  | `void` | `RosterRowView prefab` | 26 |
| `Rebuild` |  | `void` | — | 45 |

**Propiedades:** `Activo`

## `Assets/_Project/Scripts/UI/ScreenFlashView.cs`

**Tipos:** `class ScreenFlashView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image image` | 50 |
| `Flash` |  | `void` | `Color color, float peakAlpha, float seconds` | 88 |
| `Explosion` | static | `void` | `float intensity01` | 169 |
| `ModeChange` | static | `void` | — | 195 |

**Propiedades:** `Instance`, `CurrentAlpha`

## `Assets/_Project/Scripts/UI/SelectedSoldierUI.cs`

**Tipos:** `class SelectedSoldierUI`, `class Row`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `AddRow` |  | `void` | `Soldier soldier, Image background, Text label, Image healthFill = null` | 60 |
| `Initialize` |  | `void` | — | 220 |
| `IsHighlighted` |  | `bool` | `int soldierId` | 267 |

## `Assets/_Project/Scripts/UI/SelectionCountView.cs`

**Tipos:** `class SelectionCountView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text text` | 15 |
| `SetModeVisible` |  | `void` | `bool allowed` | 39 |

## `Assets/_Project/Scripts/UI/SpriteBlanco.cs`

**Tipos:** `class SpriteBlanco`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Obtener` | static | `Sprite` | — | 28 |
| `Reparar` | static | `void` | `Image img` | 46 |
| `RepararTodo` | static | `int` | `GameObject raiz` | 56 |

## `Assets/_Project/Scripts/UI/SpriteDeTriangulo.cs`

**Tipos:** `class SpriteTriangulo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Obtener` | static | `Sprite` | — | 12 |
| `Aplicar` | static | `void` | `Image img` | 38 |

## `Assets/_Project/Scripts/UI/TablaDeControles.cs`

**Tipos:** `class TablaDeControles`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Firma` | static | `int` | — | 28 |
| `Existente` | static | `RectTransform` | `RectTransform contenedor` | 37 |
| `Contenido` | static | `RectTransform` | `RectTransform contenedor` | 44 |
| `Construir` | static | `RectTransform` | `RectTransform contenedor, float arriba = 60f, float abajo = 76f, float` | 54 |
| `Asegurar` | static | `RectTransform` | `RectTransform contenedor, float arriba = 60f, float abajo = 76f, float` | 125 |
| `Tokens` | static | `List<string>` | `string crudo` | 165 |

## `Assets/_Project/Scripts/UI/TeclasEnPantalla.cs`

**Tipos:** `class TeclasEnPantalla`, `struct Reg`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `TeclasEnPantalla` | — | 33 |
| `ForzarAhora` | static | `void` | — | 125 |

**Propiedades:** `Traducidos`

## `Assets/_Project/Scripts/UI/TextoMinimo.cs`

**Tipos:** `class TextoMinimo`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Titulo` | static | `string` | `string t` | 35 |
| `Detalle` | static | `string` | `string d` | 54 |

## `Assets/_Project/Scripts/UI/TextoSoloMision.cs`

**Tipos:** `class TextoSoloMision`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Permitir` | static | `void` | `Graphic g` | 28 |
| `EsDeMision` | static | `bool` | `Graphic g` | 29 |
| `Barrer` |  | `void` | — | 66 |

**Propiedades:** `OcultosEnElUltimoBarrido`

## `Assets/_Project/Scripts/UI/TurretAimView.cs`

**Tipos:** `class TurretAimView`, `enum TipoDeImpacto`, `struct Impacto`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Image reticleImage, Image gap, Image cooldown, LineRenderer ring` | 31 |
| `SetVisible` |  | `void` | `bool visible` | 61 |
| `UpdateFrom` |  | `void` | `TurretWeapon turret` | 68 |
| `PuntoEnElPiso` | static | `Vector3` | `Vector3 punto` | 205 |
| `ColorDe` | static | `Color` | `TipoDeImpacto t` | 220 |
| `PredictedImpactPoint` | static | `Vector3` | `TurretWeapon turret` | 230 |
| `Predecir` | static | `Impacto` | `TurretWeapon turret` | 241 |
| `ClasificarCollider` | static | `TipoDeImpacto` | `Collider c` | 326 |

**Propiedades:** `UltimoTipo`, `UltimoPunto`, `UltimaNormal`, `UltimoRadioDibujado`, `UltimoAnchoDibujado`, `UltimoColor`, `UltimoCentroDibujado`, `UltimaEscalaDeFeedback`

## `Assets/_Project/Scripts/UI/VehicleKeysPanel.cs`

**Tipos:** `class VehicleKeysPanel`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Asegurar` | static | `VehicleKeysPanel` | `Transform canvasRaiz` | 46 |
| `SetExpandido` |  | `void` | `bool v` | 142 |
| `SetVisible` |  | `void` | `bool v` | 147 |
| `Destellar` |  | `void` | `string tecla` | 153 |
| `Actualizar` |  | `void` | `Vehicle v, VehicleSeatRole? miAsiento, int aliadosEnCamino` | 162 |

**Propiedades:** `UltimoTexto`, `Visible`

## `Assets/_Project/Scripts/UI/VehicleStatusView.cs`

**Tipos:** `class VehicleStatusView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Text speed, Image health, Text gunner` | 43 |
| `BindCrew` |  | `void` | `GameObject panelRoot, GameObject[] rows, Image[] icons, Text[] iconLab` | 54 |
| `RoleIconText` | static | `string` | `SP.Vehicles.VehicleSeatRole role` | 172 |
| `RoleIconColor` | static | `Color` | `SP.Vehicles.VehicleSeatRole role` | 180 |
| `SetSeat` |  | `void` | `SP.Vehicles.VehicleSeatRole? role` | 188 |
| `UpdateFrom` |  | `void` | `Vehicle vehicle, VehicleMotor motor, bool braking = false` | 223 |

## `Assets/_Project/Scripts/UI/WeaponStatusView.cs`

**Tipos:** `class WeaponStatusView`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ReiniciarActivo` | static | `void` | — | 15 |
| `RegistrarActivo` |  | `void` | — | 18 |
| `IconFor` | static | `Sprite` | `WeaponKind kind` | 39 |
| `EnsureIcon` |  | `Image` | — | 75 |
| `Bind` |  | `void` | `Text text, Image fillImage` | 107 |
| `UpdateFrom` |  | `void` | `WeaponHolder weapon` | 171 |
| `EnsureExtras` |  | `void` | — | 374 |

**Propiedades:** `Activo`, `Texto`, `FuenteDelContador`, `Icon`

## `Assets/_Project/Scripts/Vehicles/Atropello.cs`

**Tipos:** `class Atropello`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Barrer` | static | `int` | `Transform vehiculo, Collider casco, float velocidad, Vehicle datos` | 37 |
| `AplastarObstaculos` | static | `int` | `Transform vehiculo, float velocidad, float radioDelCasco` | 90 |
| `EquipoDeLaTripulacion` | static | `TeamId?` | `Vehicle datos` | 118 |
| `Derribar` | static | `void` | `Soldier victima, Vector3 direccion` | 131 |

## `Assets/_Project/Scripts/Vehicles/DetachedTurretFlight.cs`

**Tipos:** `class DetachedTurretFlight`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Launch` |  | `void` | — | 19 |

## `Assets/_Project/Scripts/Vehicles/TorretaFija.cs`

**Tipos:** `class TorretaFija`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `De` | static | `TorretaFija` | `Soldier s` | 84 |
| `MasCercana` | static | `TorretaFija` | `Vector3 p, float radio` | 91 |
| `Ocupar` |  | `bool` | `Soldier s, out string motivo` | 106 |
| `Liberar` |  | `void` | — | 142 |
| `AcotarGiro` |  | `void` | `Soldier s` | 159 |
| `FraccionDeArco` |  | `float` | `Soldier s` | 169 |
| `InstalarEnEscena` | static | `int` | — | 205 |
| `Instalar` | static | `TorretaFija` | `GameObject go` | 221 |

**Propiedades:** `Todas`, `Ocupante`, `Libre`, `Puesto`, `YawCentro`

## `Assets/_Project/Scripts/Vehicles/TurretAI.cs`

**Tipos:** `class TurretAI`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `ConfigurarAsiento` |  | `void` | `VehicleSeatRole nuevo, float alcance` | 21 |
| `Bootstrap` |  | `void` | — | 85 |
| `Tick` |  | `void` | `float dt` | 108 |

**Propiedades:** `Asiento`, `Disparos`, `Silenciada`, `IsEngaging`, `TargetVehicle`

## `Assets/_Project/Scripts/Vehicles/TurretWeapon.cs`

**Tipos:** `class TurretWeapon`, `enum AmmoType`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `CycleAmmo` |  | `void` | — | 63 |
| `IsOnTarget` |  | `bool` | `float toleranceDeg = 4f` | 147 |
| `Bootstrap` |  | `void` | — | 156 |
| `AddDesiredYaw` |  | `void` | `float delta` | 187 |
| `AddDesiredPitch` |  | `void` | `float delta` | 202 |
| `ElevarHacia` |  | `void` | `Vector3 punto` | 211 |
| `FijarLimitesDeElevacion` |  | `void` | `float arriba, float abajo` | 223 |
| `TickPlayerAim` |  | `void` | `float dt` | 233 |
| `SetPool` |  | `void` | `ProjectilePool projectilePool` | 285 |
| `RotateYaw` |  | `void` | `float yawDelta` | 287 |
| `AimAt` |  | `void` | `Vector3 worldPoint, float dt` | 297 |
| `IsAimedAt` |  | `bool` | `Vector3 worldPoint, float toleranceDeg = 4f` | 331 |
| `Tick` |  | `void` | `float dt` | 340 |
| `ResolverTirador` |  | `void` | `out int shooterId, out TeamId team` | 375 |
| `TryFire` |  | `bool` | — | 389 |

**Propiedades:** `PitchActual`, `MinPitch`, `MaxPitch`, `Ammo`, `ExplosionRadius`, `CurrentDamage`, `CurrentProjectileColor`, `ProjectileGravity`, `Heat`, `MultiplicadorDeVelocidad`, `FactorDeCadencia`, `EffectiveCooldown`, `CooldownFraction01`, `DesiredYaw`, `DesiredPitch`, `YawMundo`, `YawGapDeg`, `CuerpoNivelado`, `MuzzleIsNearGround`

## `Assets/_Project/Scripts/Vehicles/Vehicle.cs`

**Tipos:** `class Vehicle`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TakeDamage` |  | `void` | `int amount, int attackerId, Vector3 origen` | 62 |
| `TakeDamage` |  | `void` | `int amount, int attackerId` | 80 |
| `PonerVida01` |  | `void` | `float f` | 133 |
| `DestruirPorGuion` |  | `void` | — | 137 |
| `QuitarMetralleta` |  | `void` | `bool quitar` | 193 |
| `AsignarBando` |  | `void` | `SP.Combat.TeamId bando, Color tinte` | 240 |
| `MarcarBando` |  | `void` | `SP.Combat.TeamId bando` | 259 |
| `FinalExplosion` |  | `void` | — | 301 |
| `IsMountAnimating` |  | `bool` | `Soldier soldier` | 380 |
| `RefreshOccupancyColor` |  | `void` | — | 416 |
| `Hostil` |  | `bool` | `SP.Combat.TeamId para` | 481 |
| `ClosestBoardingPoint` |  | `Vector3` | `Vector3 desde` | 518 |
| `IsSeatFree` |  | `bool` | `VehicleSeatRole role` | 538 |
| `FirstFreeSeat` |  | `VehicleSeatRole?` | — | 540 |
| `ConfigurarTripulacion` |  | `void` | `Soldier[] tripulantes, VehicleSeatRole[] roles, bool enemigo` | 555 |
| `PuedeAbordar` |  | `bool` | `Soldier soldier, out string motivo` | 581 |
| `PuedeAbordar` |  | `bool` | `Soldier soldier` | 589 |
| `Mount` |  | `bool` | `Soldier soldier, VehicleSeatRole? preferredRole = null, bool instantan` | 591 |
| `Dismount` |  | `bool` | `Soldier soldier` | 834 |
| `SwapSeats` |  | `bool` | `Soldier a, Soldier b` | 969 |
| `MoveToSeat` |  | `bool` | `Soldier soldier, VehicleSeatRole role` | 994 |
| `RoleOf` |  | `VehicleSeatRole?` | `Soldier soldier` | 1036 |
| `SoldierInSeat` |  | `Soldier` | `VehicleSeatRole role` | 1061 |

**Propiedades:** `Health`, `IsDestroyed`, `PisoDeVida01`, `PisoDeVida`, `DanoDeExplosionEnCurso`, `IsInAgony`, `TorretaCanon`, `TorretaMetralleta`, `FinalExplosionDone`, `SinMetralleta`, `Bando`, `PlayerAboard`, `Capacity`, `OccupantCount`, `EsAutonomo`, `HasAnyRoom`, `Driver`, `EsTanque`, `Gunner`, `Occupants`, `EsTanqueEnemigo`, `AllSeatRoles`

## `Assets/_Project/Scripts/Vehicles/VehicleAudioFeedback.cs`

**Tipos:** `class VehicleAudioFeedback`

**Propiedades:** `UsaGrabacionReal`

## `Assets/_Project/Scripts/Vehicles/VehicleBrain.cs`

**Tipos:** `class VehicleBrain`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bootstrap` |  | `void` | — | 38 |
| `IssueMoveOrder` |  | `void` | `Vector3 point` | 67 |
| `ConfigurarPatrulla` |  | `void` | `Vector3[] puntos, bool frenarSiCombate, float gasTope` | 86 |
| `Stop` |  | `void` | — | 120 |
| `Tick` |  | `void` | `float dt` | 214 |

**Propiedades:** `HasOrder`, `CurrentDestination`, `IsPlayerDriving`, `Route`, `RouteIndex`, `TienePatrulla`, `IndiceDePatrulla`

## `Assets/_Project/Scripts/Vehicles/VehicleMotor.cs`

**Tipos:** `class VehicleMotor`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Configurar` |  | `void` | `float velocidadMaxima, float aceleracionNueva = -1f` | 35 |
| `Drive` |  | `void` | `float throttle, float steer, float dt` | 42 |
| `Brake` |  | `void` | `float dt` | 65 |
| `Nudge` |  | `void` | `Vector3 worldDelta` | 169 |

**Propiedades:** `CurrentSpeed`, `MaxSpeed`, `VelocidadBase`, `VariarRitmo`, `FactorDeRitmo`, `Aceleracion`, `IsStopped`

## `Assets/E_VFX/Cursada/Scripts/View/CursadaBindingAsset.cs`

**Tipos:** `class CursadaBindingAsset`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Load` | static | `CursadaBindingAsset` | — | 50 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaCameraFollow.cs`

**Tipos:** `class CursadaCameraFollow`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Camera own, Camera source` | 13 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaFacing.cs`

**Tipos:** `class CursadaFacing`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Camera camera` | 11 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaLayers.cs`

**Tipos:** `class CursadaLayers`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Hide` | static | `int` | `Camera camera, int layer` | 15 |
| `Restore` | static | `void` | `Camera camera, int originalMask` | 28 |
| `FindFree` | static | `int` | `int from, int taken` | 37 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaOutlineRig.cs`

**Tipos:** `class CursadaOutlineRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `CursadaOutlineRig` | `Camera source, Material geometry, Shader overlay, int layer, float thi` | 34 |
| `Highlight` |  | `void` | `Renderer target` | 43 |
| `Clear` |  | `void` | `Renderer target` | 65 |
| `IsHighlighted` |  | `bool` | `Renderer target` | 74 |

**Propiedades:** `Layer`

## `Assets/E_VFX/Cursada/Scripts/View/CursadaPatrolLights.cs`

**Tipos:** `class CursadaPatrolLights`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `Material[] glow, Light[] lights, Color[] colors, CursadaOutpostSetting` | 17 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaProximityHighlight.cs`

**Tipos:** `class CursadaProximityHighlight`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Bind` |  | `void` | `CursadaOutlineRig rig, Renderer target, Transform focus, float radius,` | 18 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaTracksRig.cs`

**Tipos:** `class CursadaTracksRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `CursadaTracksRig` | `Camera main, Transform focus, VisualEffectAsset asset, Material snowCo` | 38 |

**Propiedades:** `Mask`, `Trail`

## `Assets/E_VFX/Cursada/Scripts/View/CursadaWindshieldRig.cs`

**Tipos:** `class CursadaWindshieldRig`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Create` | static | `CursadaWindshieldRig` | `Camera main, Material glass, Material wiperMask, Vector3 position, Qua` | 22 |

## `Assets/E_VFX/Cursada/Scripts/View/CursadaWorld.cs`

**Tipos:** `class CursadaWorld`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `TryGetStation` |  | `bool` | `string id, out Vector3 position` | 39 |
| `SetStationVisible` |  | `void` | `string id, bool visible` | 45 |
| `Build` | static | `CursadaWorld` | `CursadaBindingAsset binding, Camera main, Transform focus, Vector3 ori` | 77 |
| `Dispose` |  | `void` | — | 94 |

**Propiedades:** `Root`, `StationCount`

## `Assets/E_VFX/Cursada/Scripts/View/UrpFullScreenPassOutput.cs`

**Tipos:** `class UrpFullScreenPassOutput`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `FromBinding` | static | `UrpFullScreenPassOutput` | `CursadaBindingAsset binding, CursadaPassSettings settings, ILog log` | 45 |
| `Apply` |  | `void` | `CursadaPass pass, bool visible, float amount01` | 64 |
| `Dispose` |  | `void` | — | 89 |

## `Assets/E_VFX/Cursada/Scripts/View/WiperTrail.cs`

**Tipos:** `class WiperTrail`

**Metodos publicos**

| Metodo |  | Devuelve | Argumentos | Linea |
|---|---|---|---|---|
| `Clean01` | static | `float` | `float age` | 26 |
| `Configure` |  | `void` | `Transform arm, Material material, float radius` | 31 |
