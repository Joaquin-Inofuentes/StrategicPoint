# Mapa del bus de eventos

> `EventBus.Instance.Publish<T>` / `Subscribe<T>`. Los emisores no conocen a los oyentes: este mapa es
> la unica forma de ver la conexion completa.

**25 tipos de evento.**

| Evento | Publica | Escucha | Quien lo publica | Quien lo escucha |
|---|---|---|---|---|
| `AiStateChangedEvent` | 1 | 4 | `AiBrain.cs` | `ChecksBugs065.Wp4.cs`, `EnemyAlertIndicatorView.cs`, `SquadStateIndicatorView.cs`, `RosterRowView.cs` |
| `DamageTakenEvent` | 3 | 27 | `Health.cs`, `HeadlessTestRunner.Fase23.cs`, `HeadlessTestRunner.Fases8a12.cs` | `SpCombatAdapter.cs`, `CalibracionDeEncuentros.cs`, `MedidorDeDesempeno.cs`, `AiBrain.cs`, `MedidaGoap.cs`, `TeamCombatState.cs` |
| `EntityDiedEvent` | 1 | 24 | `Health.cs` | `SpCombatAdapter.cs`, `MedidorDeDesempeno.cs`, `MedidaGoap.cs`, `DificultadAdaptativa.cs`, `SesionLog.cs`, `DominioDirector.cs` |
| `EnvironmentHitEvent` | 2 | 4 | `Projectile.cs`, `ChecksCoherencia.EnemigosZapadorOficial.cs` | `SpBallisticsAdapter.cs`, `AiBrain.ImpactosContraParedes.cs`, `MinaDeZapador.cs`, `AimUI.cs` |
| `GrenadeExplodedEvent` | 4 | 6 | `Granada.cs`, `ChecksCoherencia.EfectosAmbiente.cs`, `ChecksCoherencia.EfectosDeCombate.cs`, `ChecksCoherencia.VestidorYAmbiente.cs` | `SpGrenadeAdapter.cs`, `EnemigoFogonero.cs`, `AmbienteDeBioma.cs`, `TutorialManager.cs`, `VfxAuto.cs`, `SentidosCiviles.cs` |
| `GrenadeThrownEvent` | 1 | 2 | `Granada.cs` | `SoldierGrenadeAnim.cs`, `TutorialManager.cs` |
| `HeadshotEvent` | 2 | 4 | `Projectile.cs`, `ChecksBugs065.Wp1.cs` | `SpCombatAdapter.cs`, `EstadisticasDeMision.cs`, `MarcaDeImpacto.cs`, `VfxAuto.cs` |
| `HealedEvent` | 4 | 2 | `NivelAmbiente.cs`, `Health.cs`, `EstadoDePartida.cs`, `RescateAutomatico.cs` | `RosterRowView.cs`, `VfxAuto.cs` |
| `LuminariaRotaEvent` | 1 | 1 | `Luminaria.cs` | `SpGlassAdapter.cs` |
| `MeleeAttackEvent` | 1 | 5 | `WeaponHolder.cs` | `SpCombatAdapter.cs`, `Nivel4_RefineriaEnLlamas.cs`, `SoldierAnimatorDriver.cs`, `CoopDeCampana.Invitado.cs`, `TutorialManager.cs` |
| `MoveOrderIssuedEvent` | 1 | 2 | `OrderService.cs` | `OperacionDirector.Mando.cs`, `TutorialManager.cs` |
| `OrderAcknowledgedEvent` | 1 | 1 | `OrderService.cs` | `SelectionRingManager.cs` |
| `OrderCompletedEvent` | 1 | 0 | `AiBrain.cs` | — ⚠ nadie lo escucha |
| `PossessionChangedEvent` | 1 | 5 | `PossessionService.cs` | `SpPlayerAdapter.cs`, `SesionLog.cs`, `PossessedMarkerView.cs`, `RosterRowView.cs`, `SelectedSoldierUI.cs` |
| `ProjectileReturnedEvent` | 1 | 0 | `Projectile.cs` | — ⚠ nadie lo escucha |
| `SelectionChangedEvent` | 1 | 4 | `SelectionController.cs` | `SelectionRingManager.cs`, `RosterRowView.cs`, `SelectedSoldierUI.cs`, `SelectionCountView.cs` |
| `ShotFiredEvent` | 12 | 21 | `ChecksCoherencia.TotalAmbiente.cs`, `WeaponHolder.cs`, `ChecksBugs065.Bugs231a255.cs`, `ChecksCoherencia.SueloYVehiculos.cs` | `SpBallisticsAdapter.cs`, `MedidorDeDesempeno.cs`, `AiBrain.cs`, `SesionLog.cs`, `ChecksBugs065.R19b.cs`, `ChecksBugs065.Wp4.cs` |
| `SondaDeBus` | 1 | 1 | `ChecksCoherencia.VidaCivilesBala.cs` | `ChecksCoherencia.VidaCivilesBala.cs` |
| `SwapTargetClearedEvent` | 1 | 1 | `AimTargeting.cs` | `SpHighlightAdapter.cs` |
| `SwapTargetHighlightedEvent` | 1 | 1 | `AimTargeting.cs` | `SpHighlightAdapter.cs` |
| `TurretControlChangedEvent` | 1 | 1 | `TurretAI.cs` | `PlayerInputDriver.cs` |
| `VehicleDamagedEvent` | 1 | 7 | `Vehicle.cs` | `SpVehicleAdapter.cs`, `ChecksBugs065.Nov13c.cs`, `ChecksBugs065.R20c.cs`, `VehicleFxReactor.cs`, `HudDeTanqueSimple.cs`, `ImpactoEnVehiculoView.cs` |
| `VehicleDestroyedEvent` | 2 | 8 | `ChecksCoherencia.EfectosVehiculos.cs`, `Vehicle.cs` | `SpExplosionAdapter.cs`, `DominioDirector.cs`, `EstadisticasDeMision.cs`, `PlayerInputDriver.cs`, `AmbienteDeBioma.cs`, `SonidosDeOperacion.cs` |
| `WeaponChangedEvent` | 1 | 1 | `WeaponHolder.cs` | `RosterRowView.cs` |
| `WeaponPickedUpEvent` | 1 | 1 | `WeaponPickup.cs` | `SpPickupAdapter.cs` |

## Eventos con un solo lado (2)

- `OrderCompletedEvent`
- `ProjectileReturnedEvent`

Un evento que se publica y nadie escucha es trabajo tirado; uno que se escucha y nadie publica es una
feature que no llega a activarse. Los dos casos valen una revision.

## Reglas del bus

1. **Guardar el `IDisposable` en un campo y liberarlo en `OnDestroy`/`OnDisable`.** Un oyente que no se
   da de baja queda como referencia fake-null y `Publish` lo reporta como excepcion capturada.
2. **`Publish` es sincrono.** Lo que haga un oyente pasa dentro del `Publish`: cuidado con el orden.
3. **Una excepcion en un oyente no corta a los demas** (`EventBus.cs:54-67`), pero se loguea con nombre.
