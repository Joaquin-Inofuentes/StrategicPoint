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
    /// LG-03 sin escena: el controller (un cue por baja, puntos o metros, sonido), la compuerta (apagado = cero cues y cero
    /// sonido) y el cálculo puro de la vista (tiempos, cifras, elección del suelo). Corre también en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Lg03_BajaConfirmadaTests
    {
        private static readonly EntityId Player = new EntityId(7);
        private static readonly EntityId Enemy = new EntityId(42);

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

        private static KillConfirmed Kill(int points, float distance, HitZone zone = HitZone.Body)
        {
            return new KillConfirmed(Player, Enemy, EntityKind.Enemy, zone, DamageKind.Bullet, new Vector3(3f, 0f, 5f), points, distance);
        }

        private Lg03BajaController NewController(Lg03BajaSettings settings)
        {
            return new Lg03BajaController(_domain, _cues, _clock, _log, settings);
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void KillConfirmed_PublishesOneCueAtTheVictim_WithPoints()
        {
            using (Lg03BajaController controller = NewController(Lg03BajaSettings.CreateDefault()))
            {
                _domain.Publish(Kill(100, 23.6f));

                Assert.That(_seen.Kills.Count, Is.EqualTo(1));
                KillConfirmCue cue = _seen.Kills[0];
                Assert.That(cue.Position, Is.EqualTo(new Vector3(3f, 0f, 5f)));
                Assert.That(cue.Value, Is.EqualTo(100), "aceptación: el número es igual a Points");
                Assert.That(cue.ValueIsMeters, Is.False);
                Assert.That(cue.Headshot, Is.False);
                Assert.That(controller.PublishedCount, Is.EqualTo(1));
            }
        }

        [Test]
        public void WithoutPoints_ShowsTheShotDistanceInMeters()
        {
            using (NewController(Lg03BajaSettings.CreateDefault()))
            {
                _domain.Publish(Kill(0, 23.6f));

                Assert.That(_seen.Kills[0].Value, Is.EqualTo(24));
                Assert.That(_seen.Kills[0].ValueIsMeters, Is.True);
            }
        }

        [Test]
        public void PreferPointsOff_AlwaysShowsMeters()
        {
            Lg03BajaSettings settings = Lg03BajaSettings.CreateDefault();
            settings.PreferPoints = false;
            using (NewController(settings))
            {
                _domain.Publish(Kill(150, 8.2f));

                Assert.That(_seen.Kills[0].Value, Is.EqualTo(8));
                Assert.That(_seen.Kills[0].ValueIsMeters, Is.True);
            }
        }

        [TestCase(5000, 0f, 999, false)]
        [TestCase(0, 1234.4f, 999, true)]
        [TestCase(0, float.NaN, 0, true)]
        [TestCase(0, -3f, 0, true)]
        [TestCase(0, float.PositiveInfinity, 0, true)]
        public void ValueFor_StaysInsideTheThreeDigits(int points, float distance, int expected, bool meters)
        {
            Lg03BajaSettings settings = Lg03BajaSettings.CreateDefault();
            int value = Lg03BajaController.ValueFor(points, distance, in settings, out bool isMeters);
            Assert.That(value, Is.EqualTo(expected));
            Assert.That(isMeters, Is.EqualTo(meters));
        }

        [Test]
        public void Headshot_FlagsTheCue_AndRaisesThePitch()
        {
            using (Lg03BajaController controller = NewController(Lg03BajaSettings.CreateDefault()))
            {
                _domain.Publish(Kill(150, 12f, HitZone.Head));

                Assert.That(_seen.Kills[0].Headshot, Is.True);
                Assert.That(_seen.Sounds.Count, Is.EqualTo(1));
                Assert.That(_seen.Sounds[0].Id, Is.EqualTo(SoundId.KillConfirm));
                Assert.That(_seen.Sounds[0].Pitch, Is.EqualTo(controller.Settings.HeadshotPitch));
            }
        }

        [Test]
        public void EveryKill_SoundsOnce()
        {
            using (NewController(Lg03BajaSettings.CreateDefault()))
            {
                _domain.Publish(Kill(100, 10f));
                _domain.Publish(Kill(100, 11f));
                _domain.Publish(Kill(100, 12f));

                Assert.That(_seen.Kills.Count, Is.EqualTo(3), "cada baja es un evento discreto");
                Assert.That(_seen.Sounds.Count, Is.EqualTo(3), "anexo E SP, 4.4 punto 2: una voz por disparo");
            }
        }

        [Test]
        public void PlaySoundOff_PublishesOnlyTheCue()
        {
            Lg03BajaSettings settings = Lg03BajaSettings.CreateDefault();
            settings.PlaySound = false;
            using (NewController(settings))
            {
                _domain.Publish(Kill(100, 10f));

                Assert.That(_seen.Kills.Count, Is.EqualTo(1));
                Assert.That(_seen.Sounds.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void OtherFacts_PublishNothing()
        {
            using (NewController(Lg03BajaSettings.CreateDefault()))
            {
                _domain.Publish(new HitConfirmed(Player, Enemy, EntityKind.Enemy, HitZone.Body, 30f, false, Vector3.zero, Vector3.forward, 10f));
                _domain.Publish(new MultiKill(Player, 2, Vector3.zero));

                Assert.That(_seen.Kills.Count, Is.EqualTo(0));
                Assert.That(_seen.Sounds.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Dispose_StopsListening()
        {
            Lg03BajaController controller = NewController(Lg03BajaSettings.CreateDefault());
            controller.Dispose();
            _domain.Publish(Kill(100, 10f));
            Assert.That(_seen.Kills.Count, Is.EqualTo(0));
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        [Test]
        public void ZeroSettings_AreResolvedToDefaults()
        {
            Lg03BajaSettings resolved = default(Lg03BajaSettings).Resolved();
            Assert.That(resolved.MaxValue, Is.EqualTo(999));
            Assert.That(resolved.Pitch, Is.GreaterThan(0f));
            Assert.That(resolved.HeadshotPitch, Is.GreaterThan(0f));
        }

        // ------------------------------------------------------------------ compuerta e instalador

        [Test]
        public void Gate_Disabled_NoCueAndNoSound_EnabledAgain_Passes()
        {
            var tuning = new Lg0305Tuning();
            tuning.Disabled.Add("LG-03");
            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { new Lg0305CodeInstaller(false) }, new Lg0305Ports(tuning), 1, _log))
            using (var seen = new Lg0305CueLog(scope.Cues))
            {
                scope.Domain.Publish(Kill(100, 10f));
                Assert.That(seen.Kills.Count, Is.EqualTo(0), "efecto apagado = cero cues");
                Assert.That(seen.Sounds.Count, Is.EqualTo(0), "el sonido del efecto también pasa por la compuerta");

                tuning.Disabled.Clear();
                scope.Domain.Publish(Kill(100, 10f));
                Assert.That(seen.Kills.Count, Is.EqualTo(1), "los cambios valen desde el cue siguiente");
                Assert.That(seen.Sounds.Count, Is.EqualTo(1));
            }
        }

        [Test]
        public void Gate_ZeroIntensity_IsOff()
        {
            var tuning = new Lg0305Tuning { Level = 0f };
            using (Scope scope = ScopeBuilder.Build(new IInstaller[] { new Lg0305CodeInstaller(false) }, new Lg0305Ports(tuning), 1, _log))
            using (var seen = new Lg0305CueLog(scope.Cues))
            {
                scope.Domain.Publish(Kill(100, 10f));
                Assert.That(seen.Kills.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Installer_MatchesTheRoster()
        {
            Assert.That(EffectRoster.TryFind(Lg03_BajaConfirmadaInstaller.Code, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Number, Is.EqualTo(32));
            Assert.That(entry.Slug, Is.EqualTo("Lg03_BajaConfirmada"));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event), "anexo E SP, 3.5: LG-03 es de clase Evento");
            Assert.That(Lg03_BajaConfirmadaInstaller.InstallerKey, Is.EqualTo(entry.Slug));
        }

        // ------------------------------------------------------------------ cálculo de la vista

        [Test]
        public void Plan_StartsHiddenAndGrows()
        {
            Lg03BajaTuning tuning = Lg03BajaTuning.CreateDefault();
            Lg03BajaFrame start = Lg03BajaPlan.Evaluate(0f, in tuning);
            Assert.That(start.RingProgress01, Is.EqualTo(0f));
            Assert.That(start.RingOpacity01, Is.EqualTo(1f));
            Assert.That(start.ScoreHeight, Is.EqualTo(0f));
            Assert.That(start.ScoreOpacity01, Is.EqualTo(0f), "el puntaje aparece con un fundido");
            Assert.That(start.Finished, Is.False);

            Lg03BajaFrame mid = Lg03BajaPlan.Evaluate(0.45f, in tuning);
            Assert.That(mid.RingProgress01, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(mid.ScoreOpacity01, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(mid.ScoreHeight, Is.GreaterThan(0.5f * tuning.ScoreRiseMeters), "ease-out: más de la mitad de la subida a mitad de tiempo");
        }

        [Test]
        public void Plan_ScoreRisesTheConfiguredMeters_AndEverythingEnds()
        {
            Lg03BajaTuning tuning = Lg03BajaTuning.CreateDefault();
            Lg03BajaFrame end = Lg03BajaPlan.Evaluate(tuning.ScoreSeconds, in tuning);
            Assert.That(end.ScoreHeight, Is.EqualTo(1.2f).Within(1e-4f), "ficha: el puntaje sube 1,2 m");
            Assert.That(end.Finished, Is.True);
            Assert.That(end.RingOpacity01, Is.EqualTo(0f));
            Assert.That(end.ScoreOpacity01, Is.EqualTo(0f));

            Lg03BajaFrame almost = Lg03BajaPlan.Evaluate(tuning.RingSeconds - 0.01f, in tuning);
            Assert.That(almost.Finished, Is.False);
            Assert.That(almost.RingOpacity01, Is.LessThan(0.05f), "el anillo se apaga al final de su vida");
        }

        [Test]
        public void Plan_HeightNeverDecreases()
        {
            Lg03BajaTuning tuning = Lg03BajaTuning.CreateDefault();
            float last = -1f;
            for (int i = 0; i <= 60; i++)
            {
                float h = Lg03BajaPlan.Evaluate(i * 0.025f, in tuning).ScoreHeight;
                Assert.That(h, Is.GreaterThanOrEqualTo(last));
                last = h;
            }
        }

        [TestCase(0, 1)]
        [TestCase(7, 1)]
        [TestCase(10, 2)]
        [TestCase(99, 2)]
        [TestCase(100, 3)]
        [TestCase(999, 3)]
        [TestCase(12345, 3)]
        [TestCase(-5, 1)]
        public void DigitCount_MatchesTheShaderLayout(int value, int digits)
        {
            Assert.That(Lg03BajaPlan.DigitCount(value), Is.EqualTo(digits));
        }

        [Test]
        public void PickGround_TakesTheNearestWalkableHit_BelowTheCue()
        {
            var cue = new Vector3(0f, 1f, 0f);
            Vector3[] points = { new Vector3(0f, 1.8f, 0f), new Vector3(0f, 0.95f, 0f), new Vector3(0f, 0.2f, 0f), new Vector3(0f, -1f, 0f) };
            Vector3[] normals = { Vector3.up, new Vector3(1f, 0.2f, 0f), new Vector3(0f, 0.97f, 0.24f), Vector3.up };
            float[] distances = { 0.4f, 1.25f, 2f, 3.2f };
            float minUp = Lg03BajaPlan.CosDegrees(55f);

            bool found = Lg03BajaPlan.PickGround(points, normals, distances, 4, cue, 0.6f, minUp, out Vector3 point, out Vector3 normal);

            Assert.That(found, Is.True);
            Assert.That(point, Is.EqualTo(points[2]), "el techo (más arriba que el cue) y la pared (empinada) no cuentan");
            Assert.That(normal.magnitude, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(normal.z, Is.GreaterThan(0.2f), "el anillo sigue la pendiente: la normal es la del suelo");
        }

        [Test]
        public void PickGround_WithoutValidHits_ReturnsTheCueAndUp()
        {
            var cue = new Vector3(2f, 3f, 4f);
            bool found = Lg03BajaPlan.PickGround(new Vector3[4], new Vector3[4], new float[4], 0, cue, 0.6f, 0.5f, out Vector3 point, out Vector3 normal);
            Assert.That(found, Is.False);
            Assert.That(point, Is.EqualTo(cue));
            Assert.That(normal, Is.EqualTo(Vector3.up));
        }
    }
}
