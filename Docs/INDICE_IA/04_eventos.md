# Mapa del bus de eventos

> `EventBus.Instance.Publish<T>` / `Subscribe<T>`. Los emisores no conocen a los oyentes: este mapa es
> la unica forma de ver la conexion completa.

**24 tipos de evento.**

| Evento | Publica | Escucha | Quien lo publica | Quien lo escucha |
|---|---|---|---|---|
| `AiStateChangedEvent` | 1 | 4 | `AiBrain.cs` | `ChecksBugs065.Wp4.cs`, `EnemyAlertIndicatorView.cs`, `SquadStateIndicatorView.cs`, `RosterRowView.cs` |
| `DamageTakenEvent` | 3 | 18 | `Health.cs`, `HeadlessTestRunner.Fase23.cs`, `HeadlessTestRunner.Fases8a12.cs` | `SpCombatAdapter.cs`, `AiBrain.cs`, `TeamCombatState.cs`, `DificultadAdaptativa.cs`, `InteligenciaDeEnemigos.cs`, `ChecksBugs065.R19b.cs` |
| `EntityDiedEvent` | 1 | 16 | `Health.cs` | `SpCombatAdapter.cs`, `DificultadAdaptativa.cs`, `SesionLog.cs`, `EstadisticasDeMision.cs`, `ReaccionAlDano.cs`, `MunicionPickup.cs` |
| `EnvironmentHitEvent` | 1 | 3 | `Projectile.cs` | `SpBallisticsAdapter.cs`, `AiBrain.ImpactosContraParedes.cs`, `AimUI.cs` |
| `GrenadeExplodedEvent` | 1 | 2 | `Granada.cs` | `SpGrenadeAdapter.cs`, `TutorialManager.cs` |
| `GrenadeThrownEvent` | 1 | 2 | `Granada.cs` | `SoldierGrenadeAnim.cs`, `TutorialManager.cs` |
| `HeadshotEvent` | 2 | 3 | `Projectile.cs`, `ChecksBugs065.Wp1.cs` | `SpCombatAdapter.cs`, `EstadisticasDeMision.cs`, `MarcaDeImpacto.cs` |
| `HealedEvent` | 3 | 1 | `Health.cs`, `EstadoDePartida.cs`, `RescateAutomatico.cs` | `RosterRowView.cs` |
| `LuminariaRotaEvent` | 1 | 1 | `Luminaria.cs` | `SpGlassAdapter.cs` |
| `MeleeAttackEvent` | 1 | 3 | `WeaponHolder.cs` | `SpCombatAdapter.cs`, `SoldierAnimatorDriver.cs`, `TutorialManager.cs` |
| `MoveOrderIssuedEvent` | 1 | 2 | `OrderService.cs` | `OperacionDirector.Mando.cs`, `TutorialManager.cs` |
| `OrderAcknowledgedEvent` | 1 | 1 | `OrderService.cs` | `SelectionRingManager.cs` |
| `OrderCompletedEvent` | 1 | 0 | `AiBrain.cs` | — ⚠ nadie lo escucha |
| `PossessionChangedEvent` | 1 | 5 | `PossessionService.cs` | `SpPlayerAdapter.cs`, `SesionLog.cs`, `PossessedMarkerView.cs`, `RosterRowView.cs`, `SelectedSoldierUI.cs` |
| `ProjectileReturnedEvent` | 1 | 0 | `Projectile.cs` | — ⚠ nadie lo escucha |
| `SelectionChangedEvent` | 1 | 4 | `SelectionController.cs` | `SelectionRingManager.cs`, `RosterRowView.cs`, `SelectedSoldierUI.cs`, `SelectionCountView.cs` |
| `ShotFiredEvent` | 5 | 15 | `WeaponHolder.cs`, `ChecksBugs065.Bugs231a255.cs`, `HeadlessTestRunner.Fases8a12.cs`, `CinematicaDeVictoria.cs` | `SpBallisticsAdapter.cs`, `AiBrain.cs`, `SesionLog.cs`, `ChecksBugs065.R19b.cs`, `ChecksBugs065.Wp4.cs`, `ChecksBugs065.Wp8.cs` |
| `SwapTargetClearedEvent` | 1 | 1 | `AimTargeting.cs` | `SpHighlightAdapter.cs` |
| `SwapTargetHighlightedEvent` | 1 | 1 | `AimTargeting.cs` | `SpHighlightAdapter.cs` |
| `TurretControlChangedEvent` | 1 | 1 | `TurretAI.cs` | `PlayerInputDriver.cs` |
| `VehicleDamagedEvent` | 1 | 7 | `Vehicle.cs` | `SpVehicleAdapter.cs`, `ChecksBugs065.Nov13c.cs`, `ChecksBugs065.R20c.cs`, `VehicleFxReactor.cs`, `HudDeTanqueSimple.cs`, `ImpactoEnVehiculoView.cs` |
| `VehicleDestroyedEvent` | 1 | 5 | `Vehicle.cs` | `SpExplosionAdapter.cs`, `EstadisticasDeMision.cs`, `PlayerInputDriver.cs`, `SonidosDeOperacion.cs`, `VehicleFxReactor.cs` |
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
