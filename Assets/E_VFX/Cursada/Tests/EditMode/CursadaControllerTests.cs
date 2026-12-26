// VFXFinal · WP-28 · efectos de cursada (U-03)
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Controller;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Cursada.Tests
{
    public sealed class CursadaControllerTests
    {
        private sealed class RecordingOutput : ICursadaPassOutput
        {
            public readonly List<string> Calls = new List<string>();

            public void Apply(CursadaPass pass, bool visible, float amount01)
            {
                Calls.Add(pass + ":" + visible + ":" + amount01.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        private CueBus _cues;
        private DomainBus _domain;
        private RecordingOutput _output;
        private CursadaPassSettings _settings;

        [SetUp]
        public void SetUp()
        {
            var log = new NullLog();
            _cues = new CueBus(log);
            _domain = new DomainBus(log);
            _output = new RecordingOutput();
            _settings = CursadaPassSettings.CreateDefault();
            _settings.SmoothSpeed = 0f;
        }

        [Test]
        public void Controller_CueTurnsPassOnAndTickApplies()
        {
            using (var controller = new CursadaPostController(_cues, _output, new CursadaPassModel(_settings)))
            {
                controller.Tick(0.016f);
                _output.Calls.Clear();
                _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, true, 0.5f));
                controller.Tick(0.016f);
                CollectionAssert.Contains(_output.Calls, "Pixelate:True:0.50");
                CollectionAssert.Contains(_output.Calls, "Dither:False:0.00");
            }
        }

        [Test]
        public void Controller_NoChange_NoOutputCalls()
        {
            using (var controller = new CursadaPostController(_cues, _output, new CursadaPassModel(_settings)))
            {
                controller.Tick(0.016f);
                _output.Calls.Clear();
                controller.Tick(0.016f);
                controller.Tick(0.016f);
                Assert.AreEqual(0, _output.Calls.Count);
            }
        }

        [Test]
        public void Controller_DisposeTurnsEverythingOffAndUnsubscribes()
        {
            var controller = new CursadaPostController(_cues, _output, new CursadaPassModel(_settings));
            Assert.AreEqual(1, _cues.SubscriptionCount);
            controller.Dispose();
            Assert.AreEqual(0, _cues.SubscriptionCount);
            CollectionAssert.Contains(_output.Calls, "Pixelate:False:0.00");
            CollectionAssert.Contains(_output.Calls, "Dither:False:0.00");
            controller.Dispose();
        }

        [Test]
        public void Director_PlayerDamageStartsDitherPulseThenEndsIt()
        {
            using (var director = new CursadaPostDirector(_domain, _cues, _settings))
            {
                var seen = new List<CursadaPostCue>();
                using (_cues.Subscribe<CursadaPostCue>((in CursadaPostCue c) => seen.Add(c)))
                {
                    _domain.Publish(new DamageApplied(
                        new EntityId(1), EntityKind.Player, 20f, 1f, 0.8f, DamageKind.Bullet, Vector3.zero, Vector3.forward));
                    Assert.AreEqual(1, seen.Count);
                    Assert.AreEqual(CursadaPass.Dither, seen[0].Pass);
                    Assert.IsTrue(seen[0].On);
                    Assert.AreEqual(0.75f, seen[0].Amount01, 1e-4f);
                    Assert.IsTrue(director.PulseActive);
                    director.Tick(_settings.DamagePulseSeconds * 0.5f);
                    Assert.AreEqual(1, seen.Count);
                    director.Tick(_settings.DamagePulseSeconds * 0.6f);
                    Assert.AreEqual(2, seen.Count);
                    Assert.IsFalse(seen[1].On);
                    Assert.IsFalse(director.PulseActive);
                }
            }
        }

        [Test]
        public void Director_IgnoresDamageToOthers()
        {
            using (new CursadaPostDirector(_domain, _cues, _settings))
            {
                long before = _cues.PublishedCount;
                _domain.Publish(new DamageApplied(
                    new EntityId(2), EntityKind.Enemy, 20f, 1f, 0.5f, DamageKind.Bullet, Vector3.zero, Vector3.forward));
                Assert.AreEqual(before, _cues.PublishedCount);
            }
        }

        [Test]
        public void Director_PlayerDeathPixelatesAndNewMissionClears()
        {
            using (new CursadaPostDirector(_domain, _cues, _settings))
            {
                var seen = new List<CursadaPostCue>();
                using (_cues.Subscribe<CursadaPostCue>((in CursadaPostCue c) => seen.Add(c)))
                {
                    _domain.Publish(new EntityDied(new EntityId(1), EntityKind.Player, DamageKind.Bullet, Vector3.zero, Vector3.forward));
                    Assert.AreEqual(1, seen.Count);
                    Assert.AreEqual(CursadaPass.Pixelate, seen[0].Pass);
                    Assert.IsTrue(seen[0].On);
                    _domain.Publish(new MissionStarted(1, LevelTheme.Forest));
                    Assert.AreEqual(3, seen.Count);
                    Assert.IsFalse(seen[1].On);
                    Assert.IsFalse(seen[2].On);
                }
            }
        }

        [Test]
        public void Director_DisposeUnsubscribes()
        {
            int before = _domain.SubscriptionCount;
            var director = new CursadaPostDirector(_domain, _cues, _settings);
            Assert.Greater(_domain.SubscriptionCount, before);
            director.Dispose();
            Assert.AreEqual(before, _domain.SubscriptionCount);
        }
    }
}
