// VFXFinal · WP-29 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Cupos por perfil (anexo F SP, 6.2), su combinación con los ajustes del jugador de WP-14 (sólo bajan) y que la vista
    /// <c>Data/Game/Profiles/Quality_cupos.json</c> sea la tabla.
    /// </summary>
    [Category("WP29")]
    public sealed class QualityQuotaTableTests
    {
        [Test]
        public void Table_HasThePlanNumbers()
        {
            QualityQuotas low = QualityQuotaTable.For(QualityProfile.Low);
            QualityQuotas med = QualityQuotaTable.For(QualityProfile.Medium);
            QualityQuotas high = QualityQuotaTable.For(QualityProfile.High);

            Assert.That(new[] { low.Particles, med.Particles, high.Particles }, Is.EqualTo(new[] { 3000, 8000, 15000 }));
            Assert.That(new[] { low.Decals, med.Decals, high.Decals }, Is.EqualTo(new[] { 16, 32, 64 }));
            Assert.That(new[] { low.OutlineTargets, med.OutlineTargets, high.OutlineTargets }, Is.EqualTo(new[] { 8, 16, 24 }));
            Assert.That(new[] { low.ImpactDistanceMeters, med.ImpactDistanceMeters, high.ImpactDistanceMeters }, Is.EqualTo(new[] { 40f, 70f, 100f }));
            Assert.That(new[] { low.FullscreenPasses, med.FullscreenPasses, high.FullscreenPasses }, Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(low.WindDistanceMeters, Is.EqualTo(60f));
            Assert.That(med.WindDistanceMeters, Is.EqualTo(120f));
            Assert.That(float.IsPositiveInfinity(high.WindDistanceMeters), Is.True, "Alta: viento en todo el sector");
        }

        [Test]
        public void Table_IsMonotonic_LowToHigh()
        {
            QualityQuotas low = QualityQuotaTable.For(QualityProfile.Low);
            QualityQuotas med = QualityQuotaTable.For(QualityProfile.Medium);
            QualityQuotas high = QualityQuotaTable.For(QualityProfile.High);

            Assert.That(low.ActiveGraphs, Is.LessThan(med.ActiveGraphs));
            Assert.That(med.ActiveGraphs, Is.LessThan(high.ActiveGraphs));
            Assert.That(low.Particles, Is.LessThan(med.Particles));
            Assert.That(med.Decals, Is.LessThan(high.Decals));
        }

        [Test]
        public void Auto_IsTreatedAsHigh_LikeQualityPresets()
        {
            Assert.That(QualityQuotaTable.For(QualityProfile.Auto), Is.EqualTo(QualityQuotaTable.For(QualityProfile.High)));
        }

        [TestCase(QualityProfile.Low)]
        [TestCase(QualityProfile.Medium)]
        [TestCase(QualityProfile.High)]
        public void Resolve_WithWp14Presets_GivesThePlanCaps(QualityProfile profile)
        {
            SettingsData data = SettingsDefaults.Create();
            QualityPresets.Apply(profile, data);

            Assert.That(QualityQuotaTable.Resolve(profile, data.performance), Is.EqualTo(QualityQuotaTable.For(profile)),
                "los presets de WP-14 (0,4/0,7/1; 60/120/200; 8/16/24) quedan dentro del techo del plan");
        }

        [Test]
        public void Resolve_PlayerCanOnlyLower()
        {
            var lower = new PerformanceSettingsData { particleBudget = 0.1f, maxDecals = 5, outlineBudget = 3 };
            QualityQuotas q = QualityQuotaTable.Resolve(QualityProfile.High, lower);
            Assert.That(q.Particles, Is.EqualTo(1500));
            Assert.That(q.Decals, Is.EqualTo(5));
            Assert.That(q.OutlineTargets, Is.EqualTo(3));

            var higher = new PerformanceSettingsData { particleBudget = 1.5f, maxDecals = 400, outlineBudget = 64 };
            Assert.That(QualityQuotaTable.Resolve(QualityProfile.Medium, higher), Is.EqualTo(QualityQuotaTable.For(QualityProfile.Medium)));
        }

        [Test]
        public void Resolve_NullOrNaN_AreSafe()
        {
            Assert.That(QualityQuotaTable.Resolve(QualityProfile.Low, null), Is.EqualTo(QualityQuotaTable.For(QualityProfile.Low)));
            var nan = new PerformanceSettingsData { particleBudget = float.NaN, maxDecals = 999, outlineBudget = 999 };
            Assert.That(QualityQuotaTable.Resolve(QualityProfile.High, nan).Particles, Is.EqualTo(QualityQuotaTable.HighParticles));
        }

        [Test]
        public void Scaled_AppliesStep_AndInfiniteWindGetsTheCap()
        {
            QualityQuotas high = QualityQuotaTable.For(QualityProfile.High);
            DegradationStep two = DegradationLadder.At(2);
            QualityQuotas q = high.Scaled(two);

            Assert.That(q.Particles, Is.EqualTo(8250));
            Assert.That(q.Decals, Is.EqualTo(32));
            Assert.That(q.OutlineTargets, Is.EqualTo(18));
            Assert.That(q.WindDistanceMeters, Is.EqualTo(two.WindCapMeters));
            Assert.That(high.Scaled(DegradationLadder.At(0)), Is.EqualTo(high));
        }

        [Test]
        public void Ladder_IsMonotonicallyCheaper()
        {
            for (int level = 1; level <= DegradationLadder.MaxLevel; level++)
            {
                DegradationStep a = DegradationLadder.At(level - 1);
                DegradationStep b = DegradationLadder.At(level);
                Assert.That(b.ParticleFactor, Is.LessThanOrEqualTo(a.ParticleFactor), "nivel " + level);
                Assert.That(b.DecalFactor, Is.LessThanOrEqualTo(a.DecalFactor), "nivel " + level);
                Assert.That(b.OutlineFactor, Is.LessThanOrEqualTo(a.OutlineFactor), "nivel " + level);
                Assert.That(b.GraphFactor, Is.LessThanOrEqualTo(a.GraphFactor), "nivel " + level);
                Assert.That(b.PassesReduction, Is.GreaterThanOrEqualTo(a.PassesReduction), "nivel " + level);
                Assert.That(b.OutlineFactor, Is.GreaterThan(0f), "el outline nunca se apaga");
            }

            Assert.That(DegradationLadder.At(-3).Level, Is.EqualTo(0));
            Assert.That(DegradationLadder.At(99).Level, Is.EqualTo(DegradationLadder.MaxLevel));
        }

        [Test]
        public void JsonView_MatchesTable()
        {
            Dictionary<string, object> doc = PerfTestFiles.ReadObject("Data/Game/Profiles/Quality_cupos.json");
            var perfiles = (List<object>)doc["perfiles"];
            var expected = new Dictionary<string, QualityProfile>
            {
                { "Baja", QualityProfile.Low }, { "Media", QualityProfile.Medium }, { "Alta", QualityProfile.High },
            };
            Assert.That(perfiles.Count, Is.EqualTo(3));
            foreach (object item in perfiles)
            {
                var p = (Dictionary<string, object>)item;
                QualityProfile profile = expected[(string)p["perfil"]];
                QualityQuotas q = QualityQuotaTable.For(profile);
                Assert.That(N(p["particulas"]), Is.EqualTo(q.Particles), profile + " partículas");
                Assert.That(N(p["calcomanias"]), Is.EqualTo(q.Decals), profile + " calcomanías");
                Assert.That(N(p["outline"]), Is.EqualTo(q.OutlineTargets), profile + " outline");
                Assert.That(N(p["impacto_m"]), Is.EqualTo(q.ImpactDistanceMeters), profile + " impacto");
                Assert.That(N(p["pasadas"]), Is.EqualTo(q.FullscreenPasses), profile + " pasadas");
                Assert.That(N(p["grafos"]), Is.EqualTo(q.ActiveGraphs), profile + " grafos");
                double wind = N(p["viento_m"]);
                Assert.That(wind < 0 ? float.PositiveInfinity : (float)wind, Is.EqualTo(q.WindDistanceMeters), profile + " viento");
                Assert.That(N(p["cuadro_ms"]), Is.EqualTo(DegradationGovernorSettings.ForProfile(profile).FrameBudgetMs).Within(1e-3), profile + " cuadro");
            }
        }

        private static double N(object value) => System.Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
    }
}
