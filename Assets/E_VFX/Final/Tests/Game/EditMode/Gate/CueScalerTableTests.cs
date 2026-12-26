// VFXFinal · WP-10 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>La tabla de escaladores que usa la compuerta (un escalador y una prueba de cierre por tipo de cue).</summary>
    [Category("Gate")]
    public sealed class CueScalerTableTests
    {
        [Test]
        public void Empty_PassesEverythingUnchanged_AndNothingIsARelease()
        {
            var table = new CueScalerTable();
            var cue = new HitMarkerCue(HitZone.Head, true, 0.7f);

            Assert.That(table.TryScale(in cue, 0.5f, out HitMarkerCue scaled), Is.False);
            Assert.That(scaled.Strength01, Is.EqualTo(0.7f));
            Assert.That(table.IsRelease(new SoundLoopCue(SoundId.FireLoop, 1, Vector3.zero, false, 0f)), Is.False);
            Assert.That(table.ScalerCount, Is.EqualTo(0));
            Assert.That(table.ReleaseCount, Is.EqualTo(0));
        }

        [Test]
        public void Registered_ScalesOnlyItsType()
        {
            var table = new CueScalerTable()
                .Scale<HitMarkerCue>((in HitMarkerCue cue, float k) => new HitMarkerCue(cue.Zone, cue.Lethal, cue.Strength01 * k));

            var marker = new HitMarkerCue(HitZone.Body, false, 0.8f);
            Assert.That(table.TryScale(in marker, 0.25f, out HitMarkerCue scaled), Is.True);
            Assert.That(scaled.Strength01, Is.EqualTo(0.2f).Within(1e-6f));
            Assert.That(scaled.Zone, Is.EqualTo(HitZone.Body));

            var loop = new SoundLoopCue(SoundId.RainLoop, 2, Vector3.one, true, 1f);
            Assert.That(table.TryScale(in loop, 0.25f, out SoundLoopCue sameLoop), Is.False);
            Assert.That(sameLoop.Volume01, Is.EqualTo(1f));
            Assert.That(table.HasScaler(typeof(HitMarkerCue)), Is.True);
            Assert.That(table.HasScaler(typeof(SoundLoopCue)), Is.False);
            Assert.That(table.HasScaler(null), Is.False);
        }

        [Test]
        public void ReleaseTest_DecidesPerCue()
        {
            var table = new CueScalerTable().Release<SoundLoopCue>((in SoundLoopCue cue) => !cue.On);

            Assert.That(table.IsRelease(new SoundLoopCue(SoundId.FireLoop, 1, Vector3.zero, false, 0f)), Is.True);
            Assert.That(table.IsRelease(new SoundLoopCue(SoundId.FireLoop, 1, Vector3.zero, true, 1f)), Is.False);
            Assert.That(table.HasRelease(typeof(SoundLoopCue)), Is.True);
            Assert.That(table.ReleaseCount, Is.EqualTo(1));
        }

        [Test]
        public void SameTypeTwice_OrNull_Throws()
        {
            var table = new CueScalerTable()
                .Scale<HitMarkerCue>((in HitMarkerCue cue, float k) => cue)
                .Release<SoundLoopCue>((in SoundLoopCue cue) => false);

            Assert.Throws<InvalidOperationException>(() => table.Scale<HitMarkerCue>((in HitMarkerCue cue, float k) => cue));
            Assert.Throws<InvalidOperationException>(() => table.Release<SoundLoopCue>((in SoundLoopCue cue) => true));
            Assert.Throws<ArgumentNullException>(() => table.Scale<KillTrailCue>(null));
            Assert.Throws<ArgumentNullException>(() => table.Release<KillTrailCue>(null));
        }
    }
}
