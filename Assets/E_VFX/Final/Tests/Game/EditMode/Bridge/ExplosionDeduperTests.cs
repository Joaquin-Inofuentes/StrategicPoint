// VFXFinal · WP-12 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>ExplosionDeduper: dos avisos de la misma explosión dan un solo ExplosionObserved.</summary>
    [Category("Bridge")]
    public sealed class ExplosionDeduperTests
    {
        private static readonly Vector3 P = new Vector3(10f, 0f, 20f);

        private static ExplosionReport Report(
            ExplosionSource source, Vector3 position, float time, float radius = 3f, int instigator = 0, int emitter = 0,
            bool hasSurface = false, SurfaceKind surface = SurfaceKind.Dirt)
        {
            ExplosionKind kind = source == ExplosionSource.HandGrenade ? ExplosionKind.Grenade : ExplosionKind.Shell;
            return new ExplosionReport(source, kind, position, Vector3.up, radius, 0.5f, surface, hasSurface,
                new EntityId(instigator), new EntityId(emitter), time);
        }

        [Test]
        public void TwoReportsOfTheSameExplosion_GiveOneCommand()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            Assert.That(d.Report(Report(ExplosionSource.Projectile, P, 1f)), Is.EqualTo(ExplosionReportOutcome.Added));
            Assert.That(d.Report(Report(ExplosionSource.HandGrenade, P + new Vector3(0f, 0.15f, 0f), 1f)), Is.EqualTo(ExplosionReportOutcome.Merged));

            var output = new List<ExplosionObserved>();
            Assert.That(d.Flush(1f, output), Is.EqualTo(1));
            Assert.That(output.Count, Is.EqualTo(1));
            Assert.That(d.MergedTotal, Is.EqualTo(1));
            Assert.That(d.PublishedTotal, Is.EqualTo(1));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Merge_KeepsTheBestSource_InAnyOrder_AndCompletesTheData(bool grenadeFirst)
        {
            // Granada.cs: ExplodeAt (eco Ground) y después GrenadeExplodedEvent, a 0,15 m.
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            ExplosionReport grenade = Report(ExplosionSource.HandGrenade, P + new Vector3(0f, 0.15f, 0f), 2f, 4f, 7);
            ExplosionReport echo = Report(ExplosionSource.Projectile, P, 2f, 4.5f, 0, 0, true, SurfaceKind.Grass);
            d.Report(grenadeFirst ? grenade : echo);
            d.Report(grenadeFirst ? echo : grenade);

            var output = new List<ExplosionObserved>();
            d.Flush(2f, output);
            ExplosionObserved e = output[0];
            Assert.That(e.Source, Is.EqualTo(ExplosionSource.HandGrenade));
            Assert.That(e.Kind, Is.EqualTo(ExplosionKind.Grenade));
            Assert.That(e.Position, Is.EqualTo(grenade.Position));
            Assert.That(e.Radius, Is.EqualTo(4.5f));
            Assert.That(e.Instigator, Is.EqualTo(new EntityId(7)));
            Assert.That(e.Surface, Is.EqualTo(SurfaceKind.Grass), "la superficie viene del aviso que la sabía");
        }

        [Test]
        public void FarApart_AreTwoExplosions()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            d.Report(Report(ExplosionSource.Projectile, P, 1f));
            d.Report(Report(ExplosionSource.Projectile, P + new Vector3(5f, 0f, 0f), 1f));
            var output = new List<ExplosionObserved>();
            Assert.That(d.Flush(1f, output), Is.EqualTo(2));
        }

        [Test]
        public void SameEmitter_Merges_EvenFarApart_AndTheChargeWins()
        {
            // CargaExplosiva.AlExplotar en el punto de carga y TorreDestruible.Cayo en la base de la torre.
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            d.Report(Report(ExplosionSource.Structure, P, 3f, 6f, 0, -12));
            Assert.That(d.Report(Report(ExplosionSource.Charge, P + new Vector3(4f, 1f, 0f), 3.05f, 3f, 5, -12)),
                Is.EqualTo(ExplosionReportOutcome.Merged));
            var output = new List<ExplosionObserved>();
            d.Flush(3.1f, output);
            Assert.That(output.Count, Is.EqualTo(1));
            Assert.That(output[0].Source, Is.EqualTo(ExplosionSource.Charge));
            Assert.That(output[0].Radius, Is.EqualTo(6f));
            Assert.That(output[0].Emitter, Is.EqualTo(new EntityId(-12)));
            Assert.That(output[0].Instigator, Is.EqualTo(new EntityId(5)));
        }

        [Test]
        public void OutsideTheMergeWindow_AreTwoExplosions()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            d.Report(Report(ExplosionSource.Projectile, P, 1f));
            Assert.That(d.Report(Report(ExplosionSource.Projectile, P, 1.6f)), Is.EqualTo(ExplosionReportOutcome.Added));
        }

        [Test]
        public void LateReport_OfAPublishedExplosion_IsDropped()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            var output = new List<ExplosionObserved>();
            d.Report(Report(ExplosionSource.Vehicle, P, 4f, 5f, 0, -3));
            d.Flush(4f, output);
            Assert.That(d.Report(Report(ExplosionSource.Projectile, P, 4.1f)), Is.EqualTo(ExplosionReportOutcome.Late));
            Assert.That(d.Flush(4.1f, output), Is.EqualTo(0));
            Assert.That(output.Count, Is.EqualTo(1));
            Assert.That(d.LateTotal, Is.EqualTo(1));
        }

        [Test]
        public void IsEcho_SeesPendingAndRecent_WithTwoWindows()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            d.Report(Report(ExplosionSource.HandGrenade, P, 5f));
            Assert.That(d.IsEcho(P + new Vector3(0.3f, 0f, 0f), 5f, false), Is.True, "aviso del cuadro");
            Assert.That(d.IsEcho(P + new Vector3(3f, 0f, 0f), 5f, true), Is.False, "lejos");

            var output = new List<ExplosionObserved>();
            d.Flush(5f, output);
            Assert.That(d.IsEcho(P, 5.1f, false), Is.True, "reciente, ventana corta");
            Assert.That(d.IsEcho(P, 5.6f, false), Is.False, "pasó la ventana corta");
            Assert.That(d.IsEcho(P, 6.2f, true), Is.True, "eco diferido, ventana larga");
            d.Flush(7f, output);
            Assert.That(d.RecentCount, Is.EqualTo(0));
            Assert.That(d.IsEcho(P, 7f, true), Is.False);
        }

        [Test]
        public void Flush_Appends_AndKeepsArrivalOrder()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            var output = new List<ExplosionObserved> { default };
            d.Report(Report(ExplosionSource.Projectile, P, 1f));
            d.Report(Report(ExplosionSource.Vehicle, P + new Vector3(20f, 0f, 0f), 1f));
            d.Flush(1f, output);
            Assert.That(output.Count, Is.EqualTo(3));
            Assert.That(output[1].Source, Is.EqualTo(ExplosionSource.Projectile));
            Assert.That(output[2].Source, Is.EqualTo(ExplosionSource.Vehicle));
            Assert.That(d.PendingCount, Is.EqualTo(0));
            Assert.That(() => d.Flush(1f, null), Throws.ArgumentNullException);
        }

        [Test]
        public void Reset_ForgetsEverything()
        {
            var d = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            var output = new List<ExplosionObserved>();
            d.Report(Report(ExplosionSource.Projectile, P, 1f));
            d.Flush(1f, output);
            d.Report(Report(ExplosionSource.Projectile, P + Vector3.right * 9f, 1f));
            d.Reset();
            Assert.That(d.PendingCount, Is.EqualTo(0));
            Assert.That(d.RecentCount, Is.EqualTo(0));
            Assert.That(d.Report(Report(ExplosionSource.Projectile, P, 1.05f)), Is.EqualTo(ExplosionReportOutcome.Added));
        }

        [Test]
        public void SourceRank_ChargeOverGrenadeOverVehicleOverStructureOverProjectile()
        {
            Assert.That(ExplosionSourceRank.Of(ExplosionSource.Charge), Is.GreaterThan(ExplosionSourceRank.Of(ExplosionSource.HandGrenade)));
            Assert.That(ExplosionSourceRank.Of(ExplosionSource.HandGrenade), Is.GreaterThan(ExplosionSourceRank.Of(ExplosionSource.Vehicle)));
            Assert.That(ExplosionSourceRank.Of(ExplosionSource.Vehicle), Is.GreaterThan(ExplosionSourceRank.Of(ExplosionSource.Structure)));
            Assert.That(ExplosionSourceRank.Of(ExplosionSource.Structure), Is.GreaterThan(ExplosionSourceRank.Of(ExplosionSource.Projectile)));
            Assert.That(ExplosionSourceRank.Of(ExplosionSource.Projectile), Is.GreaterThan(ExplosionSourceRank.Of(ExplosionSource.Unknown)));
        }
    }
}
