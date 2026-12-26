// VFXFinal · WP-15 · contrato v2-SP
using DaVinci.VFXFinal.Audio;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// <see cref="AudioService"/> con un <see cref="IAudioSink"/> falso (anexo E SP, 4.4, puntos 2 y 4): una voz por
    /// disparo, enfriamiento, máximos, bucles por clave y respaldo. Sin motor: corren también en VfxTestRunner.
    /// </summary>
    [Category("Audio")]
    public sealed class AudioServiceTests
    {
        private CueBus _cues;
        private FakeAudioSink _sink;
        private FakeSoundBank _bank;
        private ManualClock _clock;
        private AudioService _service;

        [SetUp]
        public void SetUp()
        {
            _cues = new CueBus(new ListLog());
            _sink = new FakeAudioSink();
            _bank = new FakeSoundBank();
            _clock = new ManualClock();
        }

        [TearDown]
        public void TearDown()
        {
            _service?.Dispose();
        }

        private AudioService Make(int seed = 7)
        {
            _service = new AudioService(_cues, _bank, _sink, _clock, new XorShiftRandom(seed), new ListLog());
            return _service;
        }

        private void Play(SoundId id, float volume = 1f, float pitch = 1f)
        {
            var cue = new SoundCue(id, new Vector3(1f, 2f, 3f), volume, pitch);
            _cues.Publish(in cue);
        }

        private void Loop(SoundId id, int key, bool on, float volume = 1f)
        {
            var cue = new SoundLoopCue(id, key, Vector3.zero, on, volume);
            _cues.Publish(in cue);
        }

        // ------------------------------------------------------------------ puntuales

        [Test]
        public void OneShot_PlaysExactlyOneVoicePerCue()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.HitMarker, 3));
            Make();

            Play(SoundId.HitMarker);

            Assert.That(_sink.Shots.Count, Is.EqualTo(1));
            Assert.That(_service.PlayedCount, Is.EqualTo(1));
            Assert.That(_service.ActiveVoices, Is.EqualTo(1));
        }

        [Test]
        public void OneShot_PassesChannelSpatialPriorityPositionAndScaledVolume()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.HitMarker, 1);
            rule.Volume = 0.5f;
            rule.Channel = AudioChannel.Ui;
            rule.Spatial = AudioSpatial.Flat2D;
            rule.Priority01 = 0.8f;
            _bank.Add(rule);
            Make();

            Play(SoundId.HitMarker, 0.5f);

            FakeAudioSink.Shot shot = _sink.Shots[0];
            Assert.That(shot.Channel, Is.EqualTo(AudioChannel.Ui));
            Assert.That(shot.Spatial, Is.EqualTo(AudioSpatial.Flat2D));
            Assert.That(shot.Priority, Is.EqualTo(0.8f).Within(1e-6f));
            Assert.That(shot.Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(shot.Volume, Is.EqualTo(0.25f).Within(1e-6f), "volumen de la regla por el de la cue");
            Assert.That(shot.Pitch, Is.EqualTo(1f).Within(1e-6f));
        }

        [Test]
        public void Cooldown_DropsTheSecondShotInsideTheWindow()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.Pickup, 1, 0.1f);
            rule.Cooldown = 0.5f;
            _bank.Add(rule);
            Make();

            Play(SoundId.Pickup);
            _clock.Advance(0.2f);
            Play(SoundId.Pickup);
            Assert.That(_sink.Shots.Count, Is.EqualTo(1));
            Assert.That(_service.DroppedByCooldown, Is.EqualTo(1));

            _clock.Advance(0.4f);
            Play(SoundId.Pickup);
            Assert.That(_sink.Shots.Count, Is.EqualTo(2), "pasada la ventana vuelve a sonar");
        }

        [Test]
        public void Cooldown_IsPerSound()
        {
            SoundRule a = FakeSoundBank.Rule(SoundId.Pickup, 1);
            a.Cooldown = 1f;
            _bank.Add(a);
            _bank.Add(FakeSoundBank.Rule(SoundId.Headshot, 1));
            Make();

            Play(SoundId.Pickup);
            Play(SoundId.Headshot);

            Assert.That(_sink.Shots.Count, Is.EqualTo(2));
        }

        [Test]
        public void MaxSimultaneous_LimitsVoicesOfOneSoundUntilTheyEnd()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.Headshot, 1, 1f);
            rule.MaxSimultaneous = 2;
            _bank.Add(rule);
            Make();

            Play(SoundId.Headshot);
            Play(SoundId.Headshot);
            Play(SoundId.Headshot);
            Assert.That(_sink.Shots.Count, Is.EqualTo(2));
            Assert.That(_service.DroppedByVoices, Is.EqualTo(1));

            _clock.Advance(1.2f);
            Play(SoundId.Headshot);
            Assert.That(_sink.Shots.Count, Is.EqualTo(3), "al terminar las voces, hay lugar de nuevo");
        }

        [Test]
        public void MaxTotalVoices_CapsEverythingTheServicePlays()
        {
            _bank.MaxTotalVoices = 3;
            _bank.Add(FakeSoundBank.Rule(SoundId.HitMarker, 1, 5f));
            _bank.Add(FakeSoundBank.Rule(SoundId.Headshot, 1, 5f));
            _bank.Add(FakeSoundBank.Rule(SoundId.Pickup, 1, 5f));
            _bank.Add(FakeSoundBank.Rule(SoundId.StreakUp, 1, 5f));
            Make();

            Play(SoundId.HitMarker);
            Play(SoundId.Headshot);
            Play(SoundId.Pickup);
            Play(SoundId.StreakUp);

            Assert.That(_sink.Shots.Count, Is.EqualTo(3));
            Assert.That(_service.PeakVoices, Is.EqualTo(3));
        }

        [Test]
        public void ThirtyImpactsInOneSecond_NeverExceedTheBankMaximum()
        {
            // Anexo E SP, 4.4, punto 4, con las reglas reales del plan.
            FakeSoundBank bank = FakeSoundBank.FromPlan(SoundBankProfile.Showcase, 0.5f);
            _service = new AudioService(_cues, bank, _sink, _clock, new XorShiftRandom(3), new ListLog());

            for (int i = 0; i < 30; i++)
            {
                Play(SoundId.BulletImpact);
                _clock.Advance(1f / 30f);
            }

            Assert.That(_service.PeakVoices, Is.LessThanOrEqualTo(bank.MaxTotalVoices));
            Assert.That(_service.PeakVoices, Is.LessThanOrEqualTo(SoundBankPlan.Find(SoundId.BulletImpact).MaxSimultaneous));
            Assert.That(_sink.Shots.Count, Is.LessThan(30), "el enfriamiento y el máximo descartan");
            Assert.That(_sink.Shots.Count, Is.GreaterThan(0));
        }

        [Test]
        public void DisabledRule_IsSilentAndDoesNotUseTheFallback()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.ExplosionNear, 2);
            rule.Enabled = false;
            _bank.Add(rule);
            Make();

            Play(SoundId.ExplosionNear);

            Assert.That(_sink.Shots, Is.Empty);
            Assert.That(_service.DroppedDisabled, Is.EqualTo(1));
        }

        [Test]
        public void UnknownSoundOrNone_PlaysNothingAndDoesNotThrow()
        {
            Make();

            Play(SoundId.None);
            Play(SoundId.Victory);

            Assert.That(_sink.Shots, Is.Empty);
            Assert.That(_service.DroppedNoClip, Is.EqualTo(1));
        }

        [Test]
        public void ZeroVolume_PlaysNothing()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.Pickup, 1));
            Make();

            Play(SoundId.Pickup, 0f);

            Assert.That(_sink.Shots, Is.Empty);
            Assert.That(_service.DroppedSilent, Is.EqualTo(1));
        }

        [Test]
        public void SinkRefusal_IsCountedAndDoesNotStartTheCooldown()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.Pickup, 1);
            rule.Cooldown = 10f;
            _bank.Add(rule);
            Make();

            _sink.Accept = false;
            Play(SoundId.Pickup);
            _sink.Accept = true;
            Play(SoundId.Pickup);

            Assert.That(_service.SinkRefusedCount, Is.EqualTo(1));
            Assert.That(_sink.Shots.Count, Is.EqualTo(1), "el rechazo del sumidero no bloquea el siguiente");
            Assert.That(_service.ActiveVoices, Is.EqualTo(1), "una voz rechazada no ocupa lugar");
        }

        [Test]
        public void Variants_NeverRepeatTheLastOne_AndCoverAll()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.GlassBreak, 3, 0.01f);
            _bank.Add(rule);
            Make(11);
            var seen = new System.Collections.Generic.HashSet<int>();
            int last = -1;
            for (int i = 0; i < 60; i++)
            {
                _clock.Advance(0.1f);
                int before = _sink.Shots.Count;
                Play(SoundId.GlassBreak);
                Assert.That(_sink.Shots.Count, Is.EqualTo(before + 1));
                int variant = _service.LastVariantOf(SoundId.GlassBreak);
                Assert.That(variant, Is.Not.EqualTo(last), "no repite la variante anterior");
                last = variant;
                seen.Add(variant);
            }

            Assert.That(seen.Count, Is.EqualTo(3));
        }

        [Test]
        public void PitchVariation_StaysInsideTheRange()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.Pickup, 1, 0.01f);
            rule.PitchVariation = 0.1f;
            _bank.Add(rule);
            Make(5);

            for (int i = 0; i < 50; i++)
            {
                _clock.Advance(0.1f);
                Play(SoundId.Pickup, 1f, 1.5f);
            }

            foreach (FakeAudioSink.Shot shot in _sink.Shots)
            {
                Assert.That(shot.Pitch, Is.InRange(1.5f * 0.9f - 1e-4f, 1.5f * 1.1f + 1e-4f));
            }
        }

        // ------------------------------------------------------------------ respaldo

        [Test]
        public void Fallback_BorrowsTheClipsOfAnotherSoundWithLowerPitch()
        {
            SoundRule borrowed = FakeSoundBank.Rule(SoundId.FlareLaunch, 1);
            SoundRule whistle = new SoundRule
            {
                Id = SoundId.ShellWhistle, FallbackId = SoundId.FlareLaunch, FallbackPitch = 0.5f, FallbackVolume = 0.5f,
                Volume = 0.8f, MaxSimultaneous = 0,
            };
            _bank.Add(borrowed).Add(whistle);
            Make();

            Play(SoundId.ShellWhistle);

            Assert.That(_sink.Shots.Count, Is.EqualTo(1));
            Assert.That(_sink.Shots[0].Pitch, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(_sink.Shots[0].Volume, Is.EqualTo(0.4f).Within(1e-5f), "regla 0,8 por respaldo 0,5");
            Assert.That(_service.TryResolve(SoundId.ShellWhistle, out SoundRule source, out _, out _), Is.True);
            Assert.That(source.Id, Is.EqualTo(SoundId.FlareLaunch));
        }

        [Test]
        public void Fallback_WithoutTargetOrCycle_PlaysNothing()
        {
            _bank.Add(new SoundRule { Id = SoundId.ShellWhistle, FallbackId = SoundId.GrenadeBounce });
            _bank.Add(new SoundRule { Id = SoundId.GrenadeBounce, FallbackId = SoundId.ShellWhistle });
            Make();

            Play(SoundId.ShellWhistle);

            Assert.That(_sink.Shots, Is.Empty);
            Assert.That(_service.DroppedNoClip, Is.EqualTo(1));
        }

        [Test]
        public void ShellWhistle_InThePlan_ResolvesToFlareLaunchLowerPitch()
        {
            FakeSoundBank bank = FakeSoundBank.FromPlan(SoundBankProfile.Showcase);
            _service = new AudioService(_cues, bank, _sink, _clock, new XorShiftRandom(1), new ListLog());

            Assert.That(_service.TryResolve(SoundId.ShellWhistle, out SoundRule source, out float pitch, out float volume), Is.True);
            Assert.That(source.Id, Is.EqualTo(SoundId.FlareLaunch));
            Assert.That(pitch, Is.LessThan(1f));
            Assert.That(volume, Is.GreaterThan(0f));

            Play(SoundId.ShellWhistle);
            Assert.That(_sink.Shots.Count, Is.EqualTo(1));
            Assert.That(_sink.Shots[0].Pitch, Is.LessThan(0.7f));
        }

        // ------------------------------------------------------------------ bucles

        [Test]
        public void Loop_StartsOnceByKeyAndUpdatesInPlace()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.FireLoop, 1));
            Make();

            Loop(SoundId.FireLoop, 42, true, 1f);
            Loop(SoundId.FireLoop, 42, true, 0.5f);

            Assert.That(_service.ActiveLoops, Is.EqualTo(1));
            Assert.That(_sink.LiveLoops.Count, Is.EqualTo(1));
            Assert.That(_sink.LoopCalls[1].Volume, Is.EqualTo(0.5f).Within(1e-6f));
        }

        [Test]
        public void Loop_Off_StopsThatKeyOnly()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.FireLoop, 1));
            Make();
            Loop(SoundId.FireLoop, 1, true);
            Loop(SoundId.FireLoop, 2, true);

            Loop(SoundId.FireLoop, 1, false);

            Assert.That(_sink.LiveLoops, Is.EquivalentTo(new[] { 2 }));
            Assert.That(_service.ActiveLoops, Is.EqualTo(1));
        }

        [Test]
        public void Loop_Off_ReachesTheSinkEvenIfTheSoundIsDisabled()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.FireLoop, 1);
            rule.Enabled = false;
            _bank.Add(rule);
            Make();

            Loop(SoundId.FireLoop, 9, false);

            Assert.That(_sink.StopLoopCalls, Is.EqualTo(1), "un loop que se apaga: nada queda prendido");
        }

        [Test]
        public void Loop_RespectsTheLoopCap()
        {
            _bank.MaxLoops = 2;
            _bank.Add(FakeSoundBank.Rule(SoundId.FireLoop, 1));
            Make();

            Loop(SoundId.FireLoop, 1, true);
            Loop(SoundId.FireLoop, 2, true);
            Loop(SoundId.FireLoop, 3, true);
            Loop(SoundId.FireLoop, 1, true);   // actualizar uno existente sigue valiendo

            Assert.That(_service.ActiveLoops, Is.EqualTo(2));
            Assert.That(_service.DroppedLoops, Is.EqualTo(1));
            Assert.That(_sink.LiveLoops.Contains(3), Is.False);
        }

        [Test]
        public void Loop_DisabledRule_DoesNotStart()
        {
            SoundRule rule = FakeSoundBank.Rule(SoundId.WindLoop, 1);
            rule.Enabled = false;
            _bank.Add(rule);
            Make();

            Loop(SoundId.WindLoop, 5, true);

            Assert.That(_sink.LoopCalls, Is.Empty);
        }

        [Test]
        public void Loop_ZeroVolumeStopsAKnownLoop()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.RainLoop, 1));
            Make();
            Loop(SoundId.RainLoop, 7, true, 1f);

            Loop(SoundId.RainLoop, 7, true, 0f);

            Assert.That(_sink.LiveLoops, Is.Empty);
            Assert.That(_service.ActiveLoops, Is.EqualTo(0));
        }

        [Test]
        public void ResetCue_StopsAllLoopsAndClearsVoices()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.FireLoop, 1));
            _bank.Add(FakeSoundBank.Rule(SoundId.Pickup, 1, 5f));
            Make();
            Loop(SoundId.FireLoop, 1, true);
            Play(SoundId.Pickup);

            var reset = new ResetCue();
            _cues.Publish(in reset);

            Assert.That(_sink.LiveLoops, Is.Empty);
            Assert.That(_service.ActiveLoops, Is.EqualTo(0));
            Assert.That(_service.ActiveVoices, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_UnsubscribesAndStopsLoops()
        {
            _bank.Add(FakeSoundBank.Rule(SoundId.FireLoop, 1));
            _bank.Add(FakeSoundBank.Rule(SoundId.Pickup, 1));
            Make();
            Loop(SoundId.FireLoop, 1, true);
            int before = _cues.SubscriptionCount;

            _service.Dispose();
            _service.Dispose();

            Assert.That(_sink.LiveLoops, Is.Empty);
            Assert.That(_cues.SubscriptionCount, Is.LessThan(before));
            Play(SoundId.Pickup);
            Assert.That(_sink.Shots, Is.Empty);
        }

        [Test]
        public void Constructor_RejectsNulls()
        {
            Assert.Throws<System.ArgumentNullException>(() => new AudioService(null, _bank, _sink, _clock, new XorShiftRandom(1), new ListLog()));
            Assert.Throws<System.ArgumentNullException>(() => new AudioService(_cues, null, _sink, _clock, new XorShiftRandom(1), new ListLog()));
            Assert.Throws<System.ArgumentNullException>(() => new AudioService(_cues, _bank, null, _clock, new XorShiftRandom(1), new ListLog()));
        }
    }
}
