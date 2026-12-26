// VFXFinal · cursada dentro del juego (G-D)
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Controller;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Cursada.View;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Cursada.Tests
{
    public sealed class CursadaOutpostTests
    {
        [Test]
        public void Placement_KeepsFreeSpotAndMovesAwayFromOccupied()
        {
            Assert.IsTrue(CursadaPlacement.TryFind(Vector3.zero, 2f, 10f, null, (p, r) => true, out Vector3 same));
            Assert.AreEqual(Vector3.zero, same);
            var taken = new List<CursadaSpot> { new CursadaSpot(Vector3.zero, 2f) };
            Assert.IsTrue(CursadaPlacement.TryFind(Vector3.zero, 2f, 10f, taken, (p, r) => true, out Vector3 moved));
            Assert.GreaterOrEqual(moved.magnitude, 4f);
            Assert.IsFalse(CursadaPlacement.TryFind(Vector3.one, 2f, 10f, null, (p, r) => false, out Vector3 kept));
            Assert.AreEqual(Vector3.one, kept);
        }

        [Test]
        public void Blink_AlternatesSidesAndNeverGoesDark()
        {
            Assert.AreEqual(1f, CursadaPatrolBlink.Level(0.05f, 1f, false));
            Assert.AreEqual(CursadaPatrolBlink.Floor, CursadaPatrolBlink.Level(0.05f, 1f, true));
            Assert.AreEqual(1f, CursadaPatrolBlink.Level(0.55f, 1f, true));
            Assert.Greater(CursadaPatrolBlink.Floor, 0f);
        }

        [Test]
        public void Aim_NeedsAngleAndDistance()
        {
            Assert.IsTrue(CursadaAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 10f), 10f, 40f));
            Assert.IsFalse(CursadaAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(10f, 0f, 10f), 10f, 40f));
            Assert.IsFalse(CursadaAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 50f), 10f, 40f));
        }

        [Test]
        public void Settings_DisabledIdsAreOff()
        {
            var settings = ScriptableObject.CreateInstance<CursadaOutpostSettings>();
            settings.Disabled = new[] { "CU-04" };
            Assert.IsFalse(settings.IsOn("CU-04"));
            Assert.IsTrue(settings.IsOn("CU-03"));
            Object.DestroyImmediate(settings);
        }

        [Test]
        public void OwnShaders_AreInResources()
        {
            Assert.IsNotNull(Resources.Load<Shader>(CursadaWorld.HaloShaderName));
            Assert.IsNotNull(Resources.Load<Shader>(CursadaWorld.OutlineShaderName));
        }

        [Test]
        public void Director_HeavyDamageAlsoPulsesPixelate()
        {
            var log = new NullLog();
            var cues = new CueBus(log);
            var domain = new DomainBus(log);
            CursadaPassSettings settings = CursadaPassSettings.CreateDefault();
            var seen = new List<CursadaPostCue>();
            using (var director = new CursadaPostDirector(domain, cues, settings))
            using (cues.Subscribe<CursadaPostCue>((in CursadaPostCue c) => seen.Add(c)))
            {
                domain.Publish(new DamageApplied(
                    new EntityId(1), EntityKind.Player, 50f, 1f, 0.5f, DamageKind.Bullet, Vector3.zero, Vector3.forward));
                Assert.AreEqual(2, seen.Count);
                Assert.AreEqual(CursadaPass.Pixelate, seen[1].Pass);
                Assert.IsTrue(seen[1].On);
                director.Tick(settings.PixelPulseSeconds + 0.01f);
                Assert.AreEqual(CursadaPass.Pixelate, seen[2].Pass);
                Assert.IsFalse(seen[2].On);
            }
        }
    }
}
