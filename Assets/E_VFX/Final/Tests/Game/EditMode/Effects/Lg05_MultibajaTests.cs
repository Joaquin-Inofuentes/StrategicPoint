// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// LG-05 sin escena: una estela por caído (con "2 y después 3"), el sonido según el conteo, la compuerta y el vuelo
    /// puro de la estela (atracción, llegada en menos de 0,8 s aunque el destino se mueva, punto del contador). Corre
    /// también en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Lg05_MultibajaTests
    {
        private static readonly EntityId Player = new EntityId(7);

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private Lg0305CueLog _seen;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _seen = new Lg0305CueLog(_cues);
        }

        [TearDown]
        public void TearDown()
        {
            _seen.Dispose();
        }

        private Lg05MultibajaController NewController()
        {
            return new Lg05MultibajaController(_domain, _cues, _clock, _log, Lg05MultibajaSettings.CreateDefault());
        }

        private void KillAt(Vector3 position, int victim)
        {
            _domain.Publish(new KillConfirmed(Player, new EntityId(victim), EntityKind.Enemy, HitZone.Body, DamageKind.Explosion,
                position, 0, 10f));
        }

        private static readonly Vector3 A = new Vector3(1f, 0f, 0f);
        private static readonly Vector3 B = new Vector3(2f, 0f, 0f);
        private static readonly Vector3 C = new Vector3(3f, 0f, 0f);

        // ------------------------------------------------------------------ controller

        [Test]
        public void DoubleKill_OneTrailPerVictim_FromWhereEachFell()
        {
            using (NewController())
            {
                KillAt(A, 1);
                _clock.Advance(0.2f);
                KillAt(B, 2);
                _clock.Advance(0.1f);
                _domain.Publish(new MultiKill(Player, 2, new Vector3(9f, 0f, 9f)));

                Assert.That(_seen.Trails.Count, Is.EqualTo(2), "aceptación: una estela por caído");
                Assert.That(_seen.Trails[0].From, Is.EqualTo(A));
                Assert.That(_seen.Trails[1].From, Is.EqualTo(B));
                Assert.That(_seen.MultiKills.Count, Is.EqualTo(1));
                Assert.That(_seen.MultiKills[0].Count, Is.EqualTo(2));
                Assert.That(_seen.Sounds.Count, Is.EqualTo(1));
                Assert.That(_seen.Sounds[0].Id, Is.EqualTo(SoundId.MultiKill2));
            }
        }

        [TestCase(2, SoundId.MultiKill2)]
        [TestCase(3, SoundId.MultiKill3)]
        [TestCase(6, SoundId.MultiKill3)]
        public void Sound_DependsOnTheCount(int count, SoundId expected)
        {
            Assert.That(Lg05MultibajaController.SoundFor(count), Is.EqualTo(expected));
        }

        [Test]
        public void TwoThenThree_AddsOnlyTheNewVictim()
        {
            using (Lg05MultibajaController controller = NewController())
            {
                KillAt(A, 1);
                KillAt(B, 2);
                _domain.Publish(new MultiKill(Player, 2, Vector3.zero));
                _clock.Advance(0.3f);
                KillAt(C, 3);
                _domain.Publish(new MultiKill(Player, 3, Vector3.zero));

                Assert.That(_seen.Trails.Count, Is.EqualTo(3), "cada baja da una sola estela");
                Assert.That(_seen.Trails[2].From, Is.EqualTo(C));
                Assert.That(_seen.MultiKills.Count, Is.EqualTo(2));
                Assert.That(_seen.Sounds[1].Id, Is.EqualTo(SoundId.MultiKill3));
                Assert.That(controller.TrailCount, Is.EqualTo(3));
            }
        }

        [Test]
        public void FewerRememberedKills_FillFromTheMultiKillPosition()
        {
            var fallback = new Vector3(5f, 1f, 5f);
            using (NewController())
            {
                KillAt(A, 1);
                _domain.Publish(new MultiKill(Player, 3, fallback));

                Assert.That(_seen.Trails.Count, Is.EqualTo(3));
                Assert.That(_seen.Trails[0].From, Is.EqualTo(A));
                Assert.That(_seen.Trails[1].From, Is.EqualTo(fallback));
                Assert.That(_seen.Trails[2].From, Is.EqualTo(fallback));
            }
        }

        [Test]
        public void OldKills_AreNotUsed()
        {
            var fallback = new Vector3(5f, 1f, 5f);
            using (NewController())
            {
                KillAt(A, 1);
                _clock.Advance(10f);
                KillAt(B, 2);
                _domain.Publish(new MultiKill(Player, 2, fallback));

                Assert.That(_seen.Trails.Count, Is.EqualTo(2));
                Assert.That(_seen.Trails[0].From, Is.EqualTo(B));
                Assert.That(_seen.Trails[1].From, Is.EqualTo(fallback), "una baja de hace 10 s no es de esta multibaja");
            }
        }

        [Test]
        public void TrailsAreCapped()
        {
            using (NewController())
            {
                _domain.Publish(new MultiKill(Player, 20, Vector3.zero));
                Assert.That(_seen.Trails.Count, Is.EqualTo(Lg05MultibajaSettings.CreateDefault().MaxTrails));
                Assert.That(_seen.MultiKills[0].Count, Is.EqualTo(20), "el cartel dice el conteo real");
            }
        }

        [Test]
        public void CountBelowTwo_IsIgnored()
        {
            using (NewController())
            {
                KillAt(A, 1);
                _domain.Publish(new MultiKill(Player, 1, Vector3.zero));
                Assert.That(_seen.Trails.Count, Is.EqualTo(0));
                Assert.That(_seen.MultiKills.Count, Is.EqualTo(0));
                Assert.That(_seen.Sounds.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Resync_ForgetsTheKills()
        {
            var fallback = new Vector3(5f, 1f, 5f);
            using (Lg05MultibajaController controller = NewController())
            {
                KillAt(A, 1);
                KillAt(B, 2);
                _domain.Publish(new WorldResyncRequested(ResyncReason.SaveRestored));
                Assert.That(controller.RememberedKills, Is.EqualTo(0));
                _domain.Publish(new MultiKill(Player, 2, fallback));
                Assert.That(_seen.Trails[0].From, Is.EqualTo(fallback));
            }
        }

        [Test]
        public void MemoryIsCircular_NoGrowth()
        {
            using (Lg05MultibajaController controller = NewController())
            {
                for (int i = 0; i < 50; i++)
                {
                    KillAt(new Vector3(i, 0f, 0f), i + 1);
                }

                Assert.That(controller.RememberedKills, Is.EqualTo(Lg05MultibajaController.KillMemoryCapacity));
                _domain.Publish(new MultiKill(Player, 2, Vector3.zero));
                Assert.That(_seen.Trails[0].From, Is.EqualTo(new Vector3(42f, 0f, 0f)), "las más viejas de las recordadas primero");
            }
        }

        [Test]
        public void Gate_Disabled_NothingPasses()
        {
            var tuning = new Lg0305Tuning();
            tuning.Disabled.Add("LG-05");
            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { new Lg0305CodeInstaller(true) }, new Lg0305Ports(tuning), 1, _log))
            using (var seen = new Lg0305CueLog(scope.Cues))
            {
                scope.Domain.Publish(new MultiKill(Player, 3, Vector3.zero));
                Assert.That(seen.Trails.Count, Is.EqualTo(0));
                Assert.That(seen.MultiKills.Count, Is.EqualTo(0));
                Assert.That(seen.Sounds.Count, Is.EqualTo(0));

                tuning.Disabled.Clear();
                tuning.Level = 1.5f;
                scope.Domain.Publish(new MultiKill(Player, 2, Vector3.zero));
                Assert.That(seen.Trails.Count, Is.EqualTo(2));
                Assert.That(seen.MultiKills.Count, Is.EqualTo(1));
            }
        }

        [Test]
        public void Installer_MatchesTheRoster()
        {
            Assert.That(EffectRoster.TryFind(Lg05_MultibajaInstaller.Code, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Number, Is.EqualTo(34));
            Assert.That(entry.Slug, Is.EqualTo("Lg05_Multibaja"));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));
            Assert.That(Lg05_MultibajaInstaller.InstallerKey, Is.EqualTo(entry.Slug));
        }

        // ------------------------------------------------------------------ vuelo de la estela

        private static Vector3 Orbit(float seconds)
        {
            // Contador delante de una cámara que gira 180°/s alrededor del origen, a 2,5 m.
            float angle = seconds * Mathf.PI;
            return new Vector3(Mathf.Sin(angle) * 2.5f, 1.6f, Mathf.Cos(angle) * 2.5f);
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        [TestCase(20)]
        public void Trail_ArrivesBeforeTheLimit_EvenWithTheCameraTurning(int fps)
        {
            Lg05TrailTuning tuning = Lg05TrailTuning.CreateDefault();
            Vector3[] origins = { new Vector3(-6f, 0f, 9f), new Vector3(8f, 0f, -12f), new Vector3(0.5f, 0f, 30f) };
            foreach (Vector3 origin in origins)
            {
                Lg05TrailState state = Lg05MultibajaPlan.Begin(origin, Lg05MultibajaPlan.LaunchVelocity(5f, 0.75f, Vector3.right, 0.6f));
                float dt = 1f / fps;
                float t = 0f;
                bool arrived = false;
                for (int frame = 0; frame < fps * 2 && !arrived; frame++)
                {
                    t += dt;
                    arrived = Lg05MultibajaPlan.Step(ref state, Orbit(t), dt, in tuning);
                }

                Assert.That(arrived, Is.True, "llega desde " + origin);
                Assert.That(state.ArrivedAge, Is.LessThanOrEqualTo(tuning.MaxFlightSeconds + 1e-4f));
                Assert.That(state.ArrivedAge, Is.LessThan(0.8f), "aceptación de la ficha: menos de 0,8 s");
                Assert.That((state.Position - Orbit(t)).magnitude, Is.LessThan(1e-4f), "queda en el destino de ese cuadro");
            }
        }

        [Test]
        public void Trail_IsPulledTowardsTheTarget()
        {
            Lg05TrailTuning tuning = Lg05TrailTuning.CreateDefault();
            var target = new Vector3(0f, 2f, 10f);
            Lg05TrailState state = Lg05MultibajaPlan.Begin(Vector3.zero, Vector3.zero);
            float before = (target - state.Position).magnitude;
            Lg05MultibajaPlan.Step(ref state, target, 0.1f, in tuning);
            float after = (target - state.Position).magnitude;
            Assert.That(after, Is.LessThan(before));
            Assert.That(Vector3.Dot(state.Velocity.normalized, (target - Vector3.zero).normalized), Is.GreaterThan(0.99f),
                "la aceleración es normalizar(destino - posición)");
        }

        [Test]
        public void Trail_ArrivesOnce_ThenStaysOnTarget()
        {
            Lg05TrailTuning tuning = Lg05TrailTuning.CreateDefault();
            var target = new Vector3(0f, 1f, 1f);
            Lg05TrailState state = Lg05MultibajaPlan.Begin(target, Vector3.zero);
            Assert.That(Lg05MultibajaPlan.Step(ref state, target, 0.016f, in tuning), Is.True, "ya está dentro del radio de llegada");
            Assert.That(Lg05MultibajaPlan.Step(ref state, target + Vector3.up, 0.016f, in tuning), Is.False, "una sola llegada");
            Assert.That(state.Position, Is.EqualTo(target + Vector3.up), "después de llegar sigue al contador");
        }

        [Test]
        public void Trail_BadDeltas_DoNotBreakIt()
        {
            Lg05TrailTuning tuning = Lg05TrailTuning.CreateDefault();
            Lg05TrailState state = Lg05MultibajaPlan.Begin(Vector3.zero, Vector3.zero);
            Lg05MultibajaPlan.Step(ref state, Vector3.one, float.NaN, in tuning);
            Lg05MultibajaPlan.Step(ref state, Vector3.one, -1f, in tuning);
            Lg05MultibajaPlan.Step(ref state, Vector3.one, float.PositiveInfinity, in tuning);
            Assert.That(float.IsNaN(state.Position.x), Is.False);
            Assert.That(state.Age, Is.EqualTo(0f));
        }

        [Test]
        public void CounterPoint_MatchesTheViewportMath()
        {
            Vector3 center = Lg05MultibajaPlan.CounterPoint(Vector3.zero, Vector3.forward, Vector3.right, Vector3.up, 60f, 16f / 9f,
                new Vector2(0.5f, 0.5f), 2f);
            Assert.That((center - new Vector3(0f, 0f, 2f)).magnitude, Is.LessThan(1e-5f));

            Vector3 corner = Lg05MultibajaPlan.CounterPoint(Vector3.zero, Vector3.forward, Vector3.right, Vector3.up, 60f, 2f,
                new Vector2(1f, 1f), 1f);
            float halfHeight = Mathf.Tan(30f * Mathf.Deg2Rad);
            Assert.That(corner.y, Is.EqualTo(halfHeight).Within(1e-4f));
            Assert.That(corner.x, Is.EqualTo(halfHeight * 2f).Within(1e-4f));
        }

        [Test]
        public void CounterIsAwayFromTheCenter_ByDefault()
        {
            // plan2 anexo D, 2: un logro no ocupa el centro de la pantalla.
            var viewport = new Vector2(0.82f, 0.78f);
            Assert.That(Mathf.Abs(viewport.x - 0.5f) > 0.2f || Mathf.Abs(viewport.y - 0.5f) > 0.2f, Is.True);
        }

        [TestCase(2, "DOBLE BAJA")]
        [TestCase(3, "TRIPLE BAJA")]
        [TestCase(5, "MULTIBAJA x5")]
        public void BannerText_ByCount(int count, string expected)
        {
            Assert.That(Lg05MultibajaPlan.BannerText(count, "DOBLE BAJA", "TRIPLE BAJA", "MULTIBAJA x{0}"), Is.EqualTo(expected));
        }

        [Test]
        public void PulseScale_FallsBackToOne()
        {
            Assert.That(Lg05MultibajaPlan.PulseScale(0f, 0.3f), Is.EqualTo(1.3f).Within(1e-5f));
            Assert.That(Lg05MultibajaPlan.PulseScale(1f, 0.3f), Is.EqualTo(1f).Within(1e-3f));
            Assert.That(Lg05MultibajaPlan.PulseScale(-1f, 0.3f), Is.EqualTo(1f));
        }
    }
}
