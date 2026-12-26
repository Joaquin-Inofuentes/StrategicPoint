// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Linq;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// La lista de los 39 efectos que usan el servicio de ajustes y el panel. Que coincida con las semillas lo
    /// verifica <c>ArchitectureTests.EffectRoster_MatchesSeeds</c>; acá, su forma y lo que fijan los anexos.
    /// </summary>
    [Category("Contract")]
    public sealed class EffectRosterTests
    {
        private static readonly string[] Persistent = { "SH-OP-02", "SH-TR-01", "SH-EL-01", "EX-06", "LG-06" };
        private static readonly string[] Screen = { "PP-01", "PP-02", "PP-03", "LG-04" };
        private static readonly string[] Warn = { "SH-TR-03", "EC-01", "EC-02", "EC-03", "EX-02", "LG-06" };

        private static List<EffectRosterEntry> All()
        {
            var list = new List<EffectRosterEntry>();
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                list.Add(EffectRoster.At(i));
            }

            return list;
        }

        [Test]
        public void Has39Effects_NumberedOneTo39_InOrder()
        {
            List<EffectRosterEntry> all = All();
            Assert.That(all.Count, Is.EqualTo(39));
            Assert.That(all.Select(e => e.Number), Is.EqualTo(Enumerable.Range(1, 39)));
        }

        [Test]
        public void CodesSlugsAndNames_AreUniqueAndFilled()
        {
            List<EffectRosterEntry> all = All();
            Assert.That(all.Select(e => e.Code).Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(39));
            Assert.That(all.Select(e => e.Slug).Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(39));
            Assert.That(all.All(e => !string.IsNullOrEmpty(e.DisplayName) && e.DisplayName.Length <= 32), Is.True,
                "nombres de ficha de 1 a 32 caracteres");
        }

        [Test]
        public void Logros_Are30To39_FromLg01ToLg10()
        {
            Assert.That(EffectRoster.FirstLogroNumber, Is.EqualTo(30));
            for (int n = 1; n <= 10; n++)
            {
                Assert.That(EffectRoster.TryFindByNumber(29 + n, out EffectRosterEntry entry), Is.True);
                Assert.That(entry.Code, Is.EqualTo("LG-" + n.ToString("00")));
                Assert.That(entry.Slug, Does.StartWith("Lg" + n.ToString("00") + "_"));
                Assert.That(entry.IsLogro, Is.True);
            }

            Assert.That(All().Count(e => e.IsLogro), Is.EqualTo(10));
        }

        [Test]
        public void ControlKinds_FollowAnnexE()
        {
            foreach (EffectRosterEntry entry in All())
            {
                EffectControlKind expected = Persistent.Contains(entry.Code) ? EffectControlKind.Persistent
                    : Screen.Contains(entry.Code) ? EffectControlKind.Screen
                    : EffectControlKind.Event;
                Assert.That(entry.Control, Is.EqualTo(expected), entry.Code);
            }
        }

        [Test]
        public void WarnWhenDisabled_IsTheAnnexFSet()
        {
            Assert.That(All().Where(e => e.WarnWhenDisabled).Select(e => e.Code), Is.EquivalentTo(Warn));
        }

        [Test]
        public void Lookups_FindByCodeAndNumber_AndRejectTheRest()
        {
            Assert.That(EffectRoster.TryFind("EX-01", out EffectRosterEntry ex01), Is.True);
            Assert.That(ex01.Number, Is.EqualTo(24));
            Assert.That(EffectRoster.TryFind("LG-10", out EffectRosterEntry lg10), Is.True);
            Assert.That(lg10.Number, Is.EqualTo(39));
            Assert.That(EffectRoster.TryFind("lg-10", out _), Is.False, "los códigos distinguen mayúsculas");
            Assert.That(EffectRoster.TryFind(null, out _), Is.False);
            Assert.That(EffectRoster.TryFind(string.Empty, out _), Is.False);
            Assert.That(EffectRoster.TryFindByNumber(0, out _), Is.False);
            Assert.That(EffectRoster.TryFindByNumber(40, out _), Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => EffectRoster.At(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => EffectRoster.At(39));
        }
    }
}
