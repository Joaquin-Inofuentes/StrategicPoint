// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>La tabla de uso en el juego (anexo B SP, 3, 4 y 9): 39 filas, 21 directos P0, 8 parciales con motivo.</summary>
    [Category("WP25")]
    public sealed class LevelEffectTableTests
    {
        private static readonly int[] P0Fase1 = { 1, 3, 5, 7, 8, 9, 10, 12, 13, 14, 16, 17, 18, 19, 21, 22, 23, 24, 25, 26, 29 };
        private static readonly int[] Partials = { 2, 4, 6, 11, 15, 20, 27, 28 };

        [Test]
        public void Validate_FindsNoProblems()
        {
            List<string> problems = LevelEffectTable.Validate();
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void Rows_MatchTheRoster_ByNumberAndCode()
        {
            Assert.That(LevelEffectTable.Count, Is.EqualTo(39));
            Assert.That(EffectRoster.Count, Is.EqualTo(39));
            for (int n = 1; n <= 39; n++)
            {
                Assert.That(LevelEffectTable.TryFindByNumber(n, out LevelEffectRow row), Is.True, "falta el número " + n);
                Assert.That(EffectRoster.TryFindByNumber(n, out EffectRosterEntry entry), Is.True);
                Assert.That(row.Code, Is.EqualTo(entry.Code), "número " + n);
                Assert.That(LevelEffectTable.TryFind(row.Code, out LevelEffectRow byCode), Is.True);
                Assert.That(byCode.Number, Is.EqualTo(n));
            }
        }

        [Test]
        public void PriorityZero_AreTheTwentyOneOfAnexoB_WithDirectHook()
        {
            var direct = new List<int>();
            foreach (LevelEffectRow row in LevelEffectTable.All)
            {
                if (row.IsFase1 && row.Priority == EffectPriority.P0)
                {
                    direct.Add(row.Number);
                    Assert.That(row.Hook, Is.EqualTo(GameHook.Direct), row.Code);
                    Assert.That(row.OnInGame, Is.True, row.Code);
                    Assert.That(row.RequiredIn, Is.Not.EqualTo(SegmentMask.None), row.Code);
                    Assert.That(row.MinFires, Is.GreaterThanOrEqualTo(1), row.Code);
                    Assert.That(row.Source, Is.Not.Empty, row.Code);
                }
            }

            Assert.That(direct, Is.EqualTo(P0Fase1));
        }

        [Test]
        public void Partials_AreTheEight_EachWithItsWrittenReason()
        {
            var partial = new List<int>();
            foreach (LevelEffectRow row in LevelEffectTable.All)
            {
                if (row.IsFase1 && row.Hook == GameHook.Partial)
                {
                    partial.Add(row.Number);
                    Assert.That(row.Priority, Is.Not.EqualTo(EffectPriority.P0), row.Code);
                    Assert.That(row.Note.Length, Is.GreaterThan(20), row.Code + " necesita el motivo escrito");
                    Assert.That(row.OnInGame, Is.True, row.Code);
                }
            }

            Assert.That(partial, Is.EqualTo(Partials));
        }

        [Test]
        public void EveryEffect_IsOn_AndRequiredInBothLevels()
        {
            SegmentMask levels = SegmentMask.Bosque | SegmentMask.Ciudad;
            foreach (LevelEffectRow row in LevelEffectTable.All)
            {
                Assert.That(row.OnInGame, Is.True, row.Code);
                Assert.That(row.Mode, Is.Not.EqualTo(CoexistenceMode.Cede), row.Code);
                Assert.That(row.RequiredIn & levels, Is.EqualTo(levels), row.Code);
            }
        }

        [Test]
        public void Vignette_ComplementsTheNativeRed_AtEightyPercent()
        {
            Assert.That(LevelEffectTable.TryFind("PP-03", out LevelEffectRow row), Is.True);
            Assert.That(row.Mode, Is.EqualTo(CoexistenceMode.Complementa));
            Assert.That(row.GameIntensity01, Is.EqualTo(0.8f).Within(1e-6f));
        }

        [Test]
        public void BloodSplatter_ComplementsTheNativeBlood_AtFull()
        {
            Assert.That(LevelEffectTable.TryFind("PS-04", out LevelEffectRow row), Is.True);
            Assert.That(row.Mode, Is.EqualTo(CoexistenceMode.Complementa));
            Assert.That(row.GameIntensity01, Is.EqualTo(1f).Within(1e-6f));
        }

        [TestCase("SH-TR-01", SegmentMask.Bosque | SegmentMask.Ciudad)]
        [TestCase("EX-02", SegmentMask.Bosque | SegmentMask.Ciudad)]
        [TestCase("EX-06", SegmentMask.Bosque | SegmentMask.Ciudad)]
        [TestCase("PP-02", SegmentMask.Bosque | SegmentMask.Ciudad)]
        public void EnvironmentEffects_StayInTheirSegments(string code, SegmentMask expected)
        {
            Assert.That(LevelEffectTable.TryFind(code, out LevelEffectRow row), Is.True);
            Assert.That(row.Segments, Is.EqualTo(expected));
            Assert.That(row.Segments & SegmentMask.Ruta, Is.EqualTo(SegmentMask.None), "sin lluvia, niebla ni viento de árboles en Ruta");
        }

        [Test]
        public void DepthAndSceneColorReaders_AreOffOnMobile()
        {
            foreach (string code in new[] { "PP-02", "SH-EL-04", "SH-TR-02", "SH-TR-04", "EC-01" })
            {
                Assert.That(LevelEffectTable.TryFind(code, out LevelEffectRow row), Is.True);
                Assert.That(row.Mobile, Is.EqualTo(MobileRule.Off), code);
            }
        }
    }
}
