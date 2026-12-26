// VFXFinal · WP-23 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// LG-07 sin escena: controller, compuerta, cadena con el <c>PickupModel</c> real, cuentas de la absorción (la
    /// aceptación de la ficha: al terminar ningún vértice a más de 5 cm del destino) y el escenario de la estación.
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg07_RecogerItemTests
    {
        private static readonly EntityId PlayerId = new EntityId(1);

        // ------------------------------------------------------------------ controller

        [Test]
        public void ItemPickedUp_PublishesAbsorbCueAndPickupSound()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(cues, clock))
            using (var sound = new Lg07Lg09_CueLog<SoundCue>(cues, clock))
            using (var controller = new Lg07_RecogerItemController(domain, cues, clock, log, Lg07_RecogerItemControllerSettings.CreateDefault()))
            {
                var at = new Vector3(3f, 0.1f, 7f);
                domain.Publish(new ItemPickedUp(PlayerId, PickupKind.Medkit, 1, at));

                Assert.That(absorb.Count, Is.EqualTo(1));
                Assert.That(absorb.Items[0].Position, Is.EqualTo(at));
                Assert.That(absorb.Items[0].Collector, Is.EqualTo(PlayerId));
                Assert.That(absorb.Items[0].Kind, Is.EqualTo(PickupKind.Medkit));
                Assert.That(sound.Count, Is.EqualTo(1));
                Assert.That(sound.Items[0].Id, Is.EqualTo(SoundId.Pickup));
                Assert.That(sound.Items[0].Position, Is.EqualTo(at));
                Assert.That(sound.Items[0].Pitch, Is.EqualTo(Lg07_RecogerItemControllerSettings.DefaultItemPitch));
                Assert.That(controller.PublishedCount, Is.EqualTo(1));
            }

            Assert.That(log.Errors, Is.Empty);
        }

        [Test]
        public void Weapon_SoundsLowerThanOtherItems()
        {
            var log = new ListLog();
            using (var controller = new Lg07_RecogerItemController(new DomainBus(log), new CueBus(log), new ManualClock(), log,
                Lg07_RecogerItemControllerSettings.CreateDefault()))
            {
                Assert.That(controller.PitchFor(PickupKind.Weapon), Is.LessThan(controller.PitchFor(PickupKind.Grenades)));
            }
        }

        [Test]
        public void Invalid_Or_DisabledKind_PublishesNothing()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            Lg07_RecogerItemControllerSettings settings = Lg07_RecogerItemControllerSettings.CreateDefault();
            settings.KindMask = Lg07_RecogerItemControllerSettings.AllKinds & ~(1 << (int)PickupKind.Ammo);
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(cues, clock))
            using (var sound = new Lg07Lg09_CueLog<SoundCue>(cues, clock))
            using (new Lg07_RecogerItemController(domain, cues, clock, log, settings))
            {
                domain.Publish(new ItemPickedUp(EntityId.None, PickupKind.Weapon, 1, Vector3.zero));
                domain.Publish(new ItemPickedUp(PlayerId, PickupKind.Weapon, 1, new Vector3(float.NaN, 0f, 0f)));
                domain.Publish(new ItemPickedUp(PlayerId, PickupKind.Weapon, 1, new Vector3(0f, float.PositiveInfinity, 0f)));
                domain.Publish(new ItemPickedUp(PlayerId, PickupKind.Ammo, 30, Vector3.zero));
                Assert.That(absorb.Count, Is.EqualTo(0));
                Assert.That(sound.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void SoundOff_PublishesOnlyTheEffect()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            Lg07_RecogerItemControllerSettings settings = Lg07_RecogerItemControllerSettings.CreateDefault();
            settings.PlaySound = false;
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(cues, clock))
            using (var sound = new Lg07Lg09_CueLog<SoundCue>(cues, clock))
            using (new Lg07_RecogerItemController(domain, cues, clock, log, settings))
            {
                domain.Publish(new ItemPickedUp(PlayerId, PickupKind.Grenades, 2, Vector3.one));
                Assert.That(absorb.Count, Is.EqualTo(1));
                Assert.That(sound.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Settings_Resolved_ReplacesInvalidValues()
        {
            var bad = new Lg07_RecogerItemControllerSettings { KindMask = -1, Volume01 = float.NaN, WeaponPitch = 0f, ItemPitch = float.PositiveInfinity };
            Lg07_RecogerItemControllerSettings r = bad.Resolved();
            Assert.That(r.KindMask, Is.EqualTo(Lg07_RecogerItemControllerSettings.AllKinds));
            Assert.That(r.Volume01, Is.EqualTo(Lg07_RecogerItemControllerSettings.DefaultVolume01));
            Assert.That(r.WeaponPitch, Is.EqualTo(Lg07_RecogerItemControllerSettings.DefaultWeaponPitch));
            Assert.That(r.ItemPitch, Is.EqualTo(Lg07_RecogerItemControllerSettings.DefaultItemPitch));
            Assert.That(r.Accepts((PickupKind)7), Is.False);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(cues, clock))
            {
                var controller = new Lg07_RecogerItemController(domain, cues, clock, log, Lg07_RecogerItemControllerSettings.CreateDefault());
                controller.Dispose();
                domain.Publish(new ItemPickedUp(PlayerId, PickupKind.Weapon, 1, Vector3.zero));
                Assert.That(absorb.Count, Is.EqualTo(0));
                Assert.That(domain.SubscriptionCount, Is.EqualTo(0));
            }
        }

        // ------------------------------------------------------------------ ámbito real y compuerta

        [Test]
        public void Scope_WithRealPickupModel_OneEffectPerPickup_EvenIfReportedTwice()
        {
            var log = new ListLog();
            var installers = new List<IInstaller> { new PickupInstaller(), new Lg07_RecogerItemEffectInstaller() };
            using (Scope scope = ScopeBuilder.Build(installers, new Lg07Lg09_Ports(), 7, log))
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(scope.Cues, scope.Clock))
            using (var sound = new Lg07Lg09_CueLog<SoundCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(new PlayerEntityChanged(EntityId.None, PlayerId));
                var at = new Vector3(1f, 0f, 4f);
                scope.Domain.Publish(new PickupCollected(PlayerId, PickupKind.Weapon, 1, at));
                scope.Domain.Publish(new PickupCollected(PlayerId, PickupKind.Weapon, 1, at + new Vector3(0.2f, 0f, 0f)));   // mismo objeto
                scope.Domain.Publish(new PickupCollected(new EntityId(9), PickupKind.Medkit, 1, at));   // otro soldado
                scope.Tick(0.5f);
                scope.Domain.Publish(new PickupCollected(PlayerId, PickupKind.Grenades, 2, at));

                Assert.That(absorb.Count, Is.EqualTo(2));
                Assert.That(absorb.Items[0].Kind, Is.EqualTo(PickupKind.Weapon));
                Assert.That(absorb.Items[1].Kind, Is.EqualTo(PickupKind.Grenades));
                Assert.That(sound.Count, Is.EqualTo(2));
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void Gate_EffectOff_NoCueAndNoSound_On_TheyPass()
        {
            foreach (bool enabled in new[] { false, true })
            {
                var log = new ListLog();
                var tuning = new Lg07Lg09_FakeTuning().Set("LG-07", enabled, 1f);
                var installers = new List<IInstaller> { new PickupInstaller(), new Lg07_RecogerItemEffectInstaller() };
                using (Scope scope = ScopeBuilder.Build(installers, new Lg07Lg09_Ports(r => r.Register<IEffectTuning>(tuning)), 7, log))
                using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(scope.Cues, scope.Clock))
                using (var sound = new Lg07Lg09_CueLog<SoundCue>(scope.Cues, scope.Clock))
                {
                    scope.Domain.Publish(new PickupCollected(PlayerId, PickupKind.Medkit, 1, Vector3.zero));
                    Assert.That(absorb.Count, Is.EqualTo(enabled ? 1 : 0), "encendido = " + enabled);
                    Assert.That(sound.Count, Is.EqualTo(enabled ? 1 : 0), "encendido = " + enabled);
                }
            }
        }

        [Test]
        public void Gate_IntensityZero_CountsAsOff()
        {
            var log = new ListLog();
            var tuning = new Lg07Lg09_FakeTuning().Set("LG-07", true, 0f);
            var installers = new List<IInstaller> { new PickupInstaller(), new Lg07_RecogerItemEffectInstaller() };
            using (Scope scope = ScopeBuilder.Build(installers, new Lg07Lg09_Ports(r => r.Register<IEffectTuning>(tuning)), 7, log))
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(new PickupCollected(PlayerId, PickupKind.Medkit, 1, Vector3.zero));
                Assert.That(absorb.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Installer_KeyOrderAndCode_MatchTheRoster()
        {
            var installer = new Lg07_RecogerItemEffectInstaller();
            Assert.That(installer.EffectCode, Is.EqualTo("LG-07"));
            Assert.That(installer.Order, Is.InRange(100, 199));
            Assert.That(EffectRoster.TryFindByNumber(36, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Code, Is.EqualTo(installer.EffectCode));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));
        }

        // ------------------------------------------------------------------ cuentas de la absorción

        [Test]
        public void Absorption_AtTheEnd_EveryVertexWithin5cmOfTheHand()
        {
            List<Vector3> rifle = RifleLikeVertices();
            var hands = new[] { new Vector3(0.2f, 1.4f, -1.5f), new Vector3(-3f, 2f, 4f), new Vector3(0f, 0.3f, 0.2f), new Vector3(12f, 1.7f, -9f) };
            foreach (Vector3 hand in hands)
            {
                float radius = Lg07_RecogerItemMath.ReferenceRadius(hand.magnitude, 0.6f);
                float end = Lg07_RecogerItemMath.TotalSeconds(Lg07_RecogerItemMath.DefaultMaterializeSeconds, Lg07_RecogerItemMath.DefaultAbsorbSeconds);
                float absorption = Lg07_RecogerItemMath.Absorption01(end, Lg07_RecogerItemMath.DefaultMaterializeSeconds, Lg07_RecogerItemMath.DefaultAbsorbSeconds);
                Assert.That(absorption, Is.EqualTo(1f));
                foreach (float delay in new[] { 0f, 0.5f, Lg07_RecogerItemMath.DefaultDelay, 0.9f })
                {
                    float max = Lg07_RecogerItemMath.MaxDistanceToTarget(rifle, hand, absorption, delay, radius);
                    Assert.That(max, Is.LessThanOrEqualTo(Lg07_RecogerItemMath.AcceptanceDistance), "mano " + hand + ", retraso " + delay);
                }
            }
        }

        [Test]
        public void Absorption_NearVerticesLeaveFirst_AndNothingMovesAtZero()
        {
            var hand = new Vector3(0f, 1.5f, -1f);
            var near = new Vector3(0f, 0.3f, -0.4f);
            var far = new Vector3(0f, 0f, 0.6f);
            float radius = Lg07_RecogerItemMath.ReferenceRadius(hand.magnitude, 0.6f);
            float delay = Lg07_RecogerItemMath.DefaultDelay;
            Assert.That(Lg07_RecogerItemMath.AbsorbVertex(near, hand, 0f, delay, radius), Is.EqualTo(near));
            Assert.That(Lg07_RecogerItemMath.AbsorbVertex(far, hand, 0f, delay, radius), Is.EqualTo(far));
            float pNear = Lg07_RecogerItemMath.VertexProgress01(Vector3.Distance(near, hand), 0.5f, delay, radius);
            float pFar = Lg07_RecogerItemMath.VertexProgress01(Vector3.Distance(far, hand), 0.5f, delay, radius);
            Assert.That(pNear, Is.GreaterThan(pFar), "los cercanos salen antes (la copia se estira)");
        }

        [Test]
        public void Timeline_AppearsHoldsAndFadesAtTheHand()
        {
            float m = Lg07_RecogerItemMath.DefaultMaterializeSeconds;
            float a = Lg07_RecogerItemMath.DefaultAbsorbSeconds;
            Assert.That(Lg07_RecogerItemMath.Opacity01(0f, m, a), Is.EqualTo(0f));
            Assert.That(Lg07_RecogerItemMath.Opacity01(m, m, a), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(Lg07_RecogerItemMath.Absorption01(m * 0.5f, m, a), Is.EqualTo(0f), "mientras aparece no se mueve");
            Assert.That(Lg07_RecogerItemMath.Opacity01(m + a, m, a), Is.EqualTo(0f).Within(1e-5f), "se deshace al llegar");
            Assert.That(Lg07_RecogerItemMath.Finished(m + a - 0.01f, m, a), Is.False);
            Assert.That(Lg07_RecogerItemMath.Finished(m + a, m, a), Is.True);
            Assert.That(m + a, Is.LessThan(0.8f), "corto: no tapa la acción");
        }

        [Test]
        public void Shake_IsZeroOnceAbsorbed_AndSmallBefore()
        {
            float amplitude = Lg07_RecogerItemMath.DefaultShakeAmplitude;
            for (int i = 0; i < 50; i++)
            {
                float y = i * 0.037f;
                Assert.That(Lg07_RecogerItemMath.Shake(y, i * 0.11f, 14f, amplitude, 1f), Is.EqualTo(0f));
                Assert.That(Mathf.Abs(Lg07_RecogerItemMath.Shake(y, i * 0.11f, 14f, amplitude, 0f)), Is.LessThanOrEqualTo(amplitude + 1e-6f));
            }
        }

        [Test]
        public void HandPoint_FollowsTheCameraRotation()
        {
            Vector3 offset = Lg07_RecogerItemMath.DefaultHandOffset;
            Vector3 a = Lg07_RecogerItemMath.HandPoint(Vector3.zero, Quaternion.identity, offset);
            var quarterTurnY = new Quaternion(0f, Mathf.Sqrt(0.5f), 0f, Mathf.Sqrt(0.5f));   // 90° sobre Y (Quaternion.Euler es nativo)
            Vector3 b = Lg07_RecogerItemMath.HandPoint(Vector3.zero, quarterTurnY, offset);
            Assert.That(a, Is.EqualTo(offset));
            Assert.That(b.x, Is.EqualTo(offset.z).Within(1e-4f), "girar la cámara 90° lleva el 'adelante' a +X");
        }

        // ------------------------------------------------------------------ escenario de la estación

        [Test]
        public void StationScenario_ThreePickupsPerLoop_ThroughTheRealModel()
        {
            var log = new ListLog();
            var installers = new List<IInstaller> { new PickupInstaller(), new Lg07_RecogerItemEffectInstaller() };
            using (Scope scope = ScopeBuilder.Build(installers, new Lg07Lg09_Ports(), 3, log))
            using (var absorb = new Lg07Lg09_CueLog<PickupAbsorbCue>(scope.Cues, scope.Clock))
            {
                var context = new FakeScenarioContext(scope, 8f);
                var scenario = new Lg07_RecogerItemScenario();
                scenario.Begin(context);
                for (float t = 0f; t <= 8f; t += 0.05f)
                {
                    scope.Tick(0.05f);
                    scenario.Tick(t, 0.05f);
                }

                scenario.TriggerInteraction();
                scenario.End();

                Assert.That(scenario.FitsInLoop, Is.True);
                Assert.That(absorb.Count, Is.EqualTo(4), "fusil, botiquín, granadas y la tecla E");
                Assert.That(absorb.Items[0].Kind, Is.EqualTo(PickupKind.Weapon));
                Assert.That(absorb.Items[1].Kind, Is.EqualTo(PickupKind.Medkit));
                Assert.That(absorb.Items[2].Kind, Is.EqualTo(PickupKind.Grenades));
                Assert.That(absorb.Items[0].Position, Is.EqualTo(FakeAnchors.PositionOf(Lg07_RecogerItemScenario.WeaponAnchor)));
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        private static List<Vector3> RifleLikeVertices()
        {
            // Caja larga de 1 x 0,08 x 0,25 m (un fusil) con vértices intermedios, centrada en el origen.
            var list = new List<Vector3>();
            for (int i = 0; i <= 10; i++)
            {
                float x = -0.5f + i * 0.1f;
                for (int y = 0; y <= 1; y++)
                {
                    for (int z = 0; z <= 1; z++)
                    {
                        list.Add(new Vector3(x, -0.04f + y * 0.08f, -0.125f + z * 0.25f));
                    }
                }
            }

            return list;
        }

        // ------------------------------------------------------------------ dobles del showcase

        private sealed class FakeScenarioContext : IScenarioContext
        {
            public FakeScenarioContext(Scope scope, float loopSeconds)
            {
                Domain = scope.Domain;
                Clock = scope.Clock;
                Scheduler = scope.Scheduler;
                Random = scope.Random;
                LoopSeconds = loopSeconds;
            }

            public IDomainBus Domain { get; }

            public IClock Clock { get; }

            public IScheduler Scheduler { get; }

            public IRandom Random { get; }

            public IStationAnchors Anchors { get; } = new FakeAnchors();

            public IMockWorld World { get; } = new FakeWorld();

            public float LoopSeconds { get; }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public static Vector3 PositionOf(string anchorName)
            {
                return new Vector3(anchorName.Length * 0.5f, 0f, 2f);
            }

            public Vector3 Position(string anchorName)
            {
                return PositionOf(anchorName);
            }

            public bool Has(string anchorName)
            {
                return true;
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            private int _next = 100;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                return new EntityId(_next++);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
            }
        }
    }
}
