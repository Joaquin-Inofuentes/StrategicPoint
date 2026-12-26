// VFXFinal · WP-29 · contrato v2-SP
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Lo puro del arnés <c>-vfxmetrics</c>: lectura de argumentos (un jugador sin argumento no dispara nada) y la carga
    /// provocada determinista (mismos tiempos y posiciones encendido y apagado).
    /// </summary>
    [Category("WP29")]
    public sealed class MetricsRouteLogicTests
    {
        [Test]
        public void NoFlag_IsNotRequested()
        {
            MetricsArguments a = MetricsArguments.Parse(new[] { "StrategicPoint.exe", "-screen-width", "1920", "-vfxoff" });

            Assert.That(a.Requested, Is.False);
            Assert.That(a.EffectsOff, Is.True);
            Assert.That(MetricsArguments.Parse(null).Requested, Is.False);
        }

        [Test]
        public void FullCommandLine_IsRead()
        {
            MetricsArguments a = MetricsArguments.Parse(new[]
            {
                "x.exe", "-vfxmetrics", "Ciudad", "-vfxmetrics-out", @"D:\Temp\vfx\out\perf\build", "-vfxmetrics-rep", "3",
                "-vfxmetrics-seg", "25", "-vfxmetrics-espera", "6", "-vfxmetrics-carga", "0.75", "-VFXOFF",
            });

            Assert.That(a.Error, Is.Null);
            Assert.That(a.Requested, Is.True);
            Assert.That(a.Segment, Is.EqualTo("Ciudad"));
            Assert.That(a.Objective, Is.EqualTo(5));
            Assert.That(a.OutputDirectory, Is.EqualTo(@"D:\Temp\vfx\out\perf\build"));
            Assert.That(a.Repetition, Is.EqualTo(3));
            Assert.That(a.MeasureSeconds, Is.EqualTo(25f));
            Assert.That(a.WarmupSeconds, Is.EqualTo(6f));
            Assert.That(a.LoadScale, Is.EqualTo(0.75f));
            Assert.That(a.EffectsOff, Is.True);
            Assert.That(a.Mode, Is.EqualTo(PerfRun.ModeOff));
        }

        [Test]
        public void Defaults_FollowThePlan()
        {
            MetricsArguments a = MetricsArguments.Parse(new[] { "-vfxmetrics", "cuarteles" });

            Assert.That(a.Objective, Is.EqualTo(1));
            Assert.That(a.MeasureSeconds, Is.EqualTo(30f));
            Assert.That(a.WarmupSeconds, Is.EqualTo(8f));
            Assert.That(a.LoadScale, Is.EqualTo(0.5f));
            Assert.That(a.Mode, Is.EqualTo(PerfRun.ModeOn));
            Assert.That(a.OutputDirectory, Is.Null);
        }

        [TestCase("bosque", "Cuarteles", 1)]
        [TestCase("1", "Cuarteles", 1)]
        [TestCase("RUTA", "Ruta", 4)]
        [TestCase("huir", "Ruta", 4)]
        [TestCase("5", "Ciudad", 5)]
        public void Segments_AreRecognized(string text, string segment, int objective)
        {
            Assert.That(MetricsArguments.TrySegment(text, out string s, out int o), Is.True);
            Assert.That(s, Is.EqualTo(segment));
            Assert.That(o, Is.EqualTo(objective));
        }

        [Test]
        public void BadValues_GiveAnError()
        {
            Assert.That(MetricsArguments.Parse(new[] { "-vfxmetrics" }).Error, Is.Not.Null);
            Assert.That(MetricsArguments.Parse(new[] { "-vfxmetrics", "luna" }).Error, Is.Not.Null);
            Assert.That(MetricsArguments.Parse(new[] { "-vfxmetrics", "ruta", "-vfxmetrics-seg", "2" }).Error, Is.Not.Null);
            Assert.That(MetricsArguments.Parse(new[] { "-vfxmetrics", "ruta", "-vfxmetrics-carga", "abc" }).Error, Is.Not.Null);
        }

        [Test]
        public void Schedule_HalfStress_Is15Explosions100Shots_EvenlySpread()
        {
            var s = new LoadSchedule(30f, 0.5f);

            Assert.That(s.Explosions, Is.EqualTo(15));
            Assert.That(s.Shots, Is.EqualTo(100));
            Assert.That(s.ExplosionsDue(0f), Is.EqualTo(0));
            Assert.That(s.ExplosionsDue(0.99f), Is.EqualTo(0));
            Assert.That(s.ExplosionsDue(1.0f), Is.EqualTo(1), "la primera cae en ½·30/15 = 1 s");
            Assert.That(s.ExplosionsDue(15f), Is.EqualTo(8), "eventos en 1, 3, 5, … 15 s");
            Assert.That(s.ExplosionsDue(29.99f), Is.EqualTo(15));
            Assert.That(s.ExplosionsDue(1000f), Is.EqualTo(15));
            Assert.That(s.ShotsDue(15f), Is.EqualTo(50));
            Assert.That(s.ShotsDue(-1f), Is.EqualTo(0));
        }

        [Test]
        public void Schedule_IsMonotonic()
        {
            var s = new LoadSchedule(20f, 1f);
            int last = 0;
            for (float t = 0f; t <= 21f; t += 0.013f)
            {
                int due = s.ShotsDue(t);
                Assert.That(due, Is.GreaterThanOrEqualTo(last));
                last = due;
            }

            Assert.That(last, Is.EqualTo(LoadSchedule.StressShots));
        }

        [Test]
        public void RingOffsets_AreDeterministic_AndWithinRadius()
        {
            for (int k = 0; k < 50; k++)
            {
                LoadSchedule.RingOffset(k, 8f, 4f, out float x1, out float z1);
                LoadSchedule.RingOffset(k, 8f, 4f, out float x2, out float z2);
                Assert.That(x1, Is.EqualTo(x2));
                Assert.That(z1, Is.EqualTo(z2));
                float r = (float)System.Math.Sqrt(x1 * x1 + z1 * z1);
                Assert.That(r, Is.InRange(8f - 1e-3f, 24f + 1e-3f));
            }
        }
    }
}
