// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Degradación escalonada automática: sube con ventanas seguidas sobre el presupuesto (cuadro o cupos), baja con
    /// ventanas holgadas, respeta la espera entre cambios, no oscila en la zona intermedia, no se dispara sola por achicar
    /// los cupos y no asigna memoria por cuadro.
    /// </summary>
    [Category("WP29")]
    public sealed class DegradationGovernorTests
    {
        private static readonly QualityQuotas Medium = QualityQuotaTable.For(QualityProfile.Medium);

        private static DegradationGovernor Make(float budgetMs = 16.7f)
        {
            return new DegradationGovernor(new DegradationGovernorSettings(budgetMs, windowSeconds: 1f, windowsToDegrade: 2, windowsToRecover: 8,
                recoverRatio: 0.8f, cooldownSeconds: 2f), Medium);
        }

        /// <summary>
        /// Alimenta cuadros de <paramref name="ms"/> hasta que se evalúen <paramref name="windows"/> ventanas más (cada
        /// ventana queda con cuadros de un solo valor; contar por tiempo dejaría ventanas mezcladas por el redondeo).
        /// </summary>
        private static void FeedWindows(DegradationGovernor g, float ms, int windows)
        {
            int target = g.WindowsEvaluated + windows;
            for (int guard = 0; g.WindowsEvaluated < target && guard < 10000000; guard++)
            {
                g.AddFrame(ms);
            }
        }

        /// <summary>Alimenta <paramref name="seconds"/> segundos de cuadros de <paramref name="ms"/> ms.</summary>
        private static void Feed(DegradationGovernor g, float ms, float seconds)
        {
            int frames = (int)Math.Ceiling(seconds * 1000f / ms);
            for (int i = 0; i < frames; i++)
            {
                g.AddFrame(ms);
            }
        }

        [Test]
        public void UnderBudget_StaysAtZero()
        {
            DegradationGovernor g = Make();
            Feed(g, 10f, 30f);

            Assert.That(g.Level, Is.EqualTo(0));
            Assert.That(g.WindowsEvaluated, Is.GreaterThanOrEqualTo(29));
        }

        [Test]
        public void SustainedOverBudget_DegradesAfterTwoWindows_ThenWaitsCooldown()
        {
            DegradationGovernor g = Make();
            FeedWindows(g, 25f, 1);
            Assert.That(g.Level, Is.EqualTo(0), "una ventana sola no alcanza");
            FeedWindows(g, 25f, 1);
            Assert.That(g.Level, Is.EqualTo(1));
            FeedWindows(g, 25f, 1);
            Assert.That(g.Level, Is.EqualTo(1), "dentro de la espera de 2 s no sube");
            FeedWindows(g, 25f, 1);
            Assert.That(g.Level, Is.EqualTo(2));
        }

        [Test]
        public void KeepsDegrading_UpToMaxLevel_AndNoFurther()
        {
            DegradationGovernor g = Make();
            FeedWindows(g, 40f, 30);

            Assert.That(g.Level, Is.EqualTo(DegradationLadder.MaxLevel));
            Assert.That(g.PeakLevel, Is.EqualTo(DegradationLadder.MaxLevel));
        }

        [Test]
        public void Recovers_OneLevelAfterEightRelaxedWindows()
        {
            DegradationGovernor g = Make();
            FeedWindows(g, 30f, 6);
            int degraded = g.Level;
            Assert.That(degraded, Is.GreaterThan(0));

            FeedWindows(g, 10f, 7);
            Assert.That(g.Level, Is.EqualTo(degraded), "con 7 ventanas holgadas todavía no baja");
            FeedWindows(g, 10f, 1);
            Assert.That(g.Level, Is.EqualTo(degraded - 1));
            FeedWindows(g, 10f, 100);
            Assert.That(g.Level, Is.EqualTo(0));
            Assert.That(g.PeakLevel, Is.EqualTo(degraded), "el pico se recuerda");
        }

        [Test]
        public void BetweenRelaxedAndBudget_Holds_NoOscillation()
        {
            DegradationGovernor g = Make();
            FeedWindows(g, 30f, 3);
            int level = g.Level;
            Assert.That(level, Is.EqualTo(1));
            FeedWindows(g, 15f, 30);   // 15 ms: bajo 16,7 pero sobre 16,7 × 0,8 = 13,4

            Assert.That(g.Level, Is.EqualTo(level));
        }

        [Test]
        public void QuotaOverflow_Degrades_EvenWithFastFrames()
        {
            DegradationGovernor g = Make();
            var overflow = new QuotaUsage((int)(Medium.Particles * 1.2f), 0, 0, 0);
            for (int w = 0; w < 2; w++)
            {
                g.ObserveUsage(overflow);
                FeedWindows(g, 8f, 1);
            }

            Assert.That(g.Level, Is.EqualTo(1));
        }

        [Test]
        public void SlightQuotaOverflow_WithinTolerance_DoesNotDegrade()
        {
            DegradationGovernor g = Make();
            for (int w = 0; w < 10; w++)
            {
                g.ObserveUsage(new QuotaUsage((int)(Medium.Particles * 1.05f), 0, 0, 0));
                FeedWindows(g, 8f, 1);
            }

            Assert.That(g.Level, Is.EqualTo(0));
        }

        [Test]
        public void SameUsage_DoesNotCascade_WhenQuotasShrink()
        {
            // Uso justo en el cupo base: tras degradar por cuadro lento, el cupo efectivo baja pero el mismo uso no debe
            // seguir empujando (se compara contra el cupo base).
            DegradationGovernor g = Make();
            FeedWindows(g, 30f, 2);
            Assert.That(g.Level, Is.EqualTo(1));
            for (int w = 0; w < 20; w++)
            {
                g.ObserveUsage(new QuotaUsage(Medium.Particles, Medium.Decals, Medium.OutlineTargets, 0));
                FeedWindows(g, 15f, 1);   // cuadro bien (sin holgura)
            }

            Assert.That(g.Level, Is.EqualTo(1));
            Assert.That(g.EffectiveQuotas.Particles, Is.LessThan(Medium.Particles));
        }

        [Test]
        public void LevelChanged_IsRaised_WithNewLevel()
        {
            DegradationGovernor g = Make();
            var seen = new List<int>();
            g.LevelChanged += seen.Add;
            FeedWindows(g, 30f, 2);
            FeedWindows(g, 10f, 10);

            Assert.That(seen, Is.EqualTo(new[] { 1, 0 }));
        }

        [Test]
        public void EffectiveQuotas_FollowTheLadder()
        {
            DegradationGovernor g = Make();
            FeedWindows(g, 40f, 30);
            QualityQuotas q = g.EffectiveQuotas;
            DegradationStep last = DegradationLadder.At(DegradationLadder.MaxLevel);

            Assert.That(q.Particles, Is.EqualTo((int)Math.Floor(Medium.Particles * (double)last.ParticleFactor)));
            Assert.That(q.Decals, Is.EqualTo((int)Math.Floor(Medium.Decals * (double)last.DecalFactor)));
            Assert.That(q.FullscreenPasses, Is.EqualTo(0));
            Assert.That(q.OutlineTargets, Is.GreaterThan(0), "el outline nunca queda en cero");
        }

        [Test]
        public void Reset_GoesBackToZero_Silently()
        {
            DegradationGovernor g = Make();
            FeedWindows(g, 40f, 10);
            int events = 0;
            g.LevelChanged += _ => events++;
            g.Reset();

            Assert.That(g.Level, Is.EqualTo(0));
            Assert.That(g.PeakLevel, Is.EqualTo(0));
            Assert.That(events, Is.EqualTo(0));
        }

        [Test]
        public void IgnoresGarbageFrames()
        {
            DegradationGovernor g = Make();
            for (int i = 0; i < 10000; i++)
            {
                g.AddFrame(float.NaN);
                g.AddFrame(-5f);
                g.AddFrame(0f);
                g.AddFrame(float.PositiveInfinity);
            }

            Assert.That(g.WindowsEvaluated, Is.EqualTo(0));
            Assert.That(g.Level, Is.EqualTo(0));
        }

        [Test]
        public void AddFrame_DoesNotAllocate()
        {
            DegradationGovernor g = Make();
            g.LevelChanged += _ => { };
            Mixed(g);   // calentar: el mismo recorrido (sube y baja de nivel) para que todo esté compilado
            g.Reset();
            long before = GC.GetAllocatedBytesForCurrentThread();
            Mixed(g);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(g.PeakLevel, Is.GreaterThan(0), "el recorrido tiene que cambiar de nivel para que la prueba valga");
            Assert.That(allocated, Is.EqualTo(0), "el gobernador asignó " + allocated + " bytes en 20000 cuadros");
        }

        private static void Mixed(DegradationGovernor g)
        {
            for (int i = 0; i < 20000; i++)
            {
                g.AddFrame(i % 7 == 0 ? 30f : 12f);
                if (i % 100 == 0)
                {
                    g.ObserveUsage(new QuotaUsage(i % 9000, 3, 2, 1));
                }
            }
        }

        [Test]
        public void Settings_FromReference_UsesPlanMargin()
        {
            Assert.That(DegradationGovernorSettings.FromReference(10f, PerformanceBudget.ForBuild()).FrameBudgetMs, Is.EqualTo(11.5f).Within(1e-4f));
            Assert.That(DegradationGovernorSettings.FromReference(30f, PerformanceBudget.ForBuild()).FrameBudgetMs, Is.EqualTo(32f).Within(1e-4f));
            Assert.That(DegradationGovernorSettings.ForProfile(QualityProfile.Low).FrameBudgetMs, Is.EqualTo(33.3f).Within(1e-4f));
            Assert.That(DegradationGovernorSettings.ForProfile(QualityProfile.High).FrameBudgetMs, Is.EqualTo(16.7f).Within(1e-4f));
        }
    }
}
