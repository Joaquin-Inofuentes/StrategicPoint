// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model.Game;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// Instaladores del juego por código (los assets delegan en ellos): una vez por ámbito, claves de los simuladores
    /// reemplazados, puertos opcionales, el perfil de logros, y el ámbito completo de punta a punta con un hecho por
    /// suceso (complemento dinámico de la regla I-10, que es estática).
    /// </summary>
    [Category("GameModels")]
    public sealed class GameInstallersTests
    {
        private static readonly string[] SimulatorKeys =
        {
            "Vitals", "SoldierLifecycle", "Combustion", "Destructible", "Explosion", "Grenade",
        };

        // ---------------------------------------------------------------- uno por uno

        [Test]
        public void EveryInstaller_InstallsOneModel_OnlyOnce()
        {
            foreach (IInstaller installer in GameInstallers.CreateDefaults())
            {
                using (var context = new FakeInstallContext().WithPort<IAchievementStore>(new FakeAchievementStore()))
                {
                    installer.Install(context);
                    installer.Install(context);

                    Assert.That(context.Owned.Count, Is.EqualTo(1), installer.Key + ": un solo modelo");
                    Assert.That(context.MarkedKeys, Does.Contain(installer.Key));
                    Assert.That(context.ListLog.Errors, Is.Empty, installer.Key);
                }
            }
        }

        [Test]
        public void NullContext_IsIgnored()
        {
            foreach (IInstaller installer in GameInstallers.CreateDefaults())
            {
                Assert.DoesNotThrow(() => installer.Install(null), installer.Key);
            }
        }

        [Test]
        public void KeysAndOrders_AreUnique_ModelRange_AndMirrorsGoBeforeTheirSimulators()
        {
            List<IInstaller> installers = GameInstallers.CreateDefaults();
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (IInstaller installer in installers)
            {
                Assert.That(keys.Add(installer.Key), Is.True, "clave repetida: " + installer.Key);
                Assert.That(installer.Order, Is.InRange(0, 99), installer.Key);
                Assert.That(Array.IndexOf(SimulatorKeys, installer.Key), Is.LessThan(0), "no usa la clave de un simulador");
            }

            Assert.That(GameInstallers.Keys, Is.EqualTo(installers.ConvertAll(i => i.Key)));
            Assert.That(installers.Count, Is.EqualTo(12));

            // órdenes de los instaladores de Fase 1 (Composition/Installers/Models)
            Assert.That(VitalsMirrorInstaller.InstallOrder, Is.LessThan(10));
            Assert.That(CombustionMirrorInstaller.InstallOrder, Is.LessThan(15));
            Assert.That(DestructibleMirrorInstaller.InstallOrder, Is.LessThan(20));
            Assert.That(ExplosionMirrorInstaller.InstallOrder, Is.LessThan(25));
            Assert.That(GrenadeMirrorInstaller.InstallOrder, Is.LessThan(36));
        }

        [Test]
        public void Mirrors_ClaimTheKeysOfTheSimulatorsTheyReplace()
        {
            using (var context = new FakeInstallContext())
            {
                new VitalsMirrorInstaller().Install(context);
                new CombustionMirrorInstaller().Install(context);
                new DestructibleMirrorInstaller().Install(context);
                new ExplosionMirrorInstaller().Install(context);
                new GrenadeMirrorInstaller().Install(context);

                foreach (string key in SimulatorKeys)
                {
                    Assert.That(context.TryMarkInstalled(key), Is.False, key + " quedó tomada: el simulador ya no se instala");
                }
            }
        }

        [Test]
        public void ASimulatorAlreadyInstalled_IsReportedAsAnError()
        {
            using (var context = new FakeInstallContext())
            {
                context.TryMarkInstalled("Vitals");   // VitalsModel instalado antes
                new VitalsMirrorInstaller().Install(context);

                Assert.That(context.ListLog.HasError("Vitals"), Is.True);
            }
        }

        [Test]
        public void AchievementInstaller_WithAStore_LoadsTheProfile()
        {
            var store = new FakeAchievementStore(1 << (int)AchievementId.Veterano);
            using (var context = new FakeInstallContext().WithPort<IAchievementStore>(store))
            {
                new AchievementInstaller().Install(context);

                var model = (AchievementModel)context.Owned[0];
                Assert.That(model.IsUnlocked(AchievementId.Veterano), Is.True);
            }
        }

        [Test]
        public void AchievementAndHitAttribution_WorkWithoutTheirOptionalPorts()
        {
            using (var context = new FakeInstallContext())
            {
                new AchievementInstaller().Install(context);
                new HitAttributionInstaller().Install(context);

                Assert.That(context.Owned.Count, Is.EqualTo(2));
                Assert.That(context.ListLog.Errors, Is.Empty);
            }
        }

        [Test]
        public void InstallerSettings_ReachTheModel()
        {
            AchievementSettings settings = AchievementSettings.CreateDefault();
            settings.TiradorHeadshots = 2;
            using (var context = new FakeInstallContext())
            {
                new AchievementInstaller(settings).Install(context);

                Assert.That(((AchievementModel)context.Owned[0]).Settings.TiradorHeadshots, Is.EqualTo(2));
            }
        }

        // ---------------------------------------------------------------- el ámbito completo

        [Test]
        public void FullGameScope_EndToEnd_OneFactPerEvent()
        {
            var log = new ListLog();
            var store = new FakeAchievementStore();
            var locator = new FakeEntityLocator().Set(1, Vector3.zero);
            var ports = new FakePortSource(r =>
            {
                r.Register<IAchievementStore>(store);
                r.Register<IEntityLocator>(locator);
            });

            using (Scope scope = ScopeBuilder.Build(GameInstallers.CreateDefaults(), ports, 11, log))
            using (FactLog facts = FactLog.ForGameModels(scope.Domain))
            {
                foreach (string key in GameInstallers.Keys)
                {
                    Assert.That(scope.InstalledKeys, Does.Contain(key));
                }

                IDomainBus bus = scope.Domain;
                bus.Publish(new PlayerEntityChanged(EntityId.None, new EntityId(1)));
                bus.Publish(new ObjectivePhaseObserved(MissionTrack.Operation, 0, -1, 1, 0, ObjectiveKind.Eliminate,
                    PhaseOutcome.InProgress, LevelTheme.Forest, true, new Vector3(5f, 0f, 5f), true, 0, 0, 0f));
                bus.Publish(new HitZoneResolved(new EntityId(1), new EntityId(50), HitZone.Head, new Vector3(0f, 1.7f, 20f),
                    Vector3.forward, 20f));
                bus.Publish(new DamageObserved(new EntityId(50), EntityKind.Enemy, new EntityId(1), 100f, 1f, 0f,
                    DamageKind.Bullet, new Vector3(0f, 1.7f, 20f), Vector3.forward));
                bus.Publish(new DeathObserved(new EntityId(50), EntityKind.Enemy, new EntityId(1), DamageKind.Bullet, true,
                    new Vector3(0f, 0f, 20f), Vector3.forward));
                bus.Publish(new DeathObserved(new EntityId(50), EntityKind.Enemy, new EntityId(1), DamageKind.Bullet, true,
                    new Vector3(0f, 0f, 20f), Vector3.forward));   // duplicado
                bus.Publish(new StreakObserved(new EntityId(1), 1, false, 0f));
                bus.Publish(new PickupCollected(new EntityId(1), PickupKind.Weapon, 1, Vector3.one));
                bus.Publish(new ExplosionObserved(ExplosionSource.Vehicle, ExplosionKind.Barrel, new Vector3(9f, 0f, 9f), Vector3.up,
                    6f, 1f, SurfaceKind.Metal, new EntityId(1), new EntityId(-8)));
                bus.Publish(new ObjectivePhaseObserved(MissionTrack.Operation, 1, 0, 1, 1, ObjectiveKind.Destroy,
                    PhaseOutcome.InProgress, LevelTheme.Forest, false, Vector3.zero, false, 1, 1, 30f));
                for (int i = 0; i < 40; i++)
                {
                    scope.Tick(0.25f);
                }

                Assert.That(facts.Count<DamageApplied>(), Is.EqualTo(1));
                Assert.That(facts.Count<EntityDied>(), Is.EqualTo(1));
                Assert.That(facts.Count<HitConfirmed>(), Is.EqualTo(1));
                Assert.That(facts.Count<KillConfirmed>(), Is.EqualTo(1));
                Assert.That(facts.Last<KillConfirmed>().Zone, Is.EqualTo(HitZone.Head));
                Assert.That(facts.Count<StreakChanged>(), Is.EqualTo(1));
                Assert.That(facts.Count<ItemPickedUp>(), Is.EqualTo(1));
                Assert.That(facts.Count<ExplosionOccurred>(), Is.EqualTo(1));
                Assert.That(facts.Count<MissionStarted>(), Is.EqualTo(1));
                Assert.That(facts.Count<ObjectiveActivated>(), Is.EqualTo(2));
                Assert.That(facts.Count<ObjectiveCompleted>(), Is.EqualTo(1));
                Assert.That(facts.Count<LevelSegmentChanged>(), Is.EqualTo(1));
                Assert.That(facts.Count<ScoreChanged>(), Is.EqualTo(2), "una baja y un objetivo");

                var states = facts.Of<SoldierStateChanged>().ConvertAll(s => s.State);
                Assert.That(states, Is.EqualTo(new[]
                {
                    SoldierState.Falling, SoldierState.Dead, SoldierState.Dissolving, SoldierState.Gone,
                }));

                var unlocked = facts.Of<AchievementUnlocked>().ConvertAll(a => a.Id);
                Assert.That(unlocked, Is.EquivalentTo(new[] { AchievementId.PrimeraSangre, AchievementId.Cazatanques }));
                Assert.That(store.Marked, Is.EquivalentTo(unlocked), "cada desbloqueo se guarda");
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }
    }
}
