// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>Reglas por prefab (anexo B SP, 6; S01 N-3: nunca por material).</summary>
    [Category("WP25")]
    public sealed class PrefabSwapRulesTests
    {
        private static readonly PrefabFacts Plain = new PrefabFacts(false, false, false, false);
        private static readonly PrefabFacts Destructible = new PrefabFacts(false, true, false, false);
        private static readonly PrefabFacts Plant = new PrefabFacts(true, true, false, false);

        [TestCase("P_Env_ArbolA (231)", "P_Env_ArbolA")]
        [TestCase("P_Env_Barril(Clone)", "P_Env_Barril")]
        [TestCase("P_Env_Barril (3)(Clone)", "P_Env_Barril")]
        [TestCase("  P_Mod_Muro_Recto  ", "P_Mod_Muro_Recto")]
        [TestCase("Torre (A)", "Torre (A)")]
        [TestCase("", "")]
        public void BaseName_DropsUnityCopySuffixes(string name, string expected)
        {
            Assert.That(PrefabNames.Base(name), Is.EqualTo(expected));
        }

        [Test]
        public void Trees_UseTheFoliageMaterial_InBosqueAndCiudad()
        {
            Assert.That(PrefabSwapRules.TryMatch("P_Env_ArbolA (12)", in Plant, SegmentMask.Bosque, out PrefabSwapRule rule), Is.True);
            Assert.That(rule.EffectCode, Is.EqualTo("SH-TR-01"));
            Assert.That(rule.Role, Is.EqualTo(PrefabSwapRole.Vegetation));
            Assert.That(PrefabSwapRules.TryMatch("P_Env_ArbolB", in Plant, SegmentMask.Ruta, out _), Is.False, "Ruta: TreeInstance");
            Assert.That(PrefabSwapRules.TryMatch("P_Env_Arbusto_Medio", in Plant, SegmentMask.Ciudad, out _), Is.True);
            Assert.That(PrefabSwapRules.TryMatch("Pino_Raro", in Plant, SegmentMask.Bosque, out rule), Is.True, "por componente");
            Assert.That(rule.EffectCode, Is.EqualTo("SH-TR-01"));
        }

        [Test]
        public void Walls_Degrade_OnlyWhenTheGameSaysTheyAreDestructible()
        {
            Assert.That(PrefabSwapRules.TryMatch("P_Mod_Muro_Recto (40)", in Destructible, SegmentMask.Ciudad, out PrefabSwapRule rule),
                Is.True);
            Assert.That(rule.EffectCode, Is.EqualTo("SH-OP-01"));
            Assert.That(PrefabSwapRules.TryMatch("P_Mod_Muro_Recto (41)", in Plain, SegmentMask.Ciudad, out _), Is.False);
            Assert.That(PrefabSwapRules.TryMatch("P_Env_Barricada_Sacos", in Destructible, SegmentMask.Bosque, out rule), Is.True);
            Assert.That(PrefabSwapRules.TryMatch("P_Env_Caja_Madera (2)", in Destructible, SegmentMask.Ruta, out rule), Is.True);
            Assert.That(rule.EffectCode, Is.EqualTo("SH-OP-01"));
        }

        [TestCase("SM_Env_Barricada_Concreto (4)")]
        [TestCase("P_Env_Muro_Caido")]
        [TestCase("SM_Env_Muro_Caido (1)")]
        public void ModelNamedWalls_AlsoDegrade(string name)
        {
            Assert.That(PrefabSwapRules.TryMatch(name, in Destructible, SegmentMask.Bosque, out PrefabSwapRule rule), Is.True);
            Assert.That(rule.EffectCode, Is.EqualTo("SH-OP-01"));
            Assert.That(PrefabSwapRules.TryMatch(name, in Plain, SegmentMask.Bosque, out _), Is.False);
        }

        [Test]
        public void Barrels_Burn_ByNameOrBecauseTheyExplode()
        {
            Assert.That(PrefabSwapRules.TryMatch("P_Env_Barril (1)", in Plain, SegmentMask.Ruta, out PrefabSwapRule rule), Is.True);
            Assert.That(rule.EffectCode, Is.EqualTo("SH-OP-03"));
            var explosive = new PrefabFacts(false, true, true, false);
            Assert.That(PrefabSwapRules.TryMatch("Bidon_Viejo", in explosive, SegmentMask.Ciudad, out rule), Is.True);
            Assert.That(rule.Role, Is.EqualTo(PrefabSwapRole.Flammable));
        }

        [Test]
        public void Towers_AlwaysDegrade_AndUnknownPropsAreLeftAlone()
        {
            var tower = new PrefabFacts(false, true, false, true);
            Assert.That(PrefabSwapRules.TryMatch("TorreVigia", in tower, SegmentMask.Bosque, out PrefabSwapRule rule), Is.True);
            Assert.That(rule.EffectCode, Is.EqualTo("SH-OP-01"));
            Assert.That(PrefabSwapRules.TryMatch("P_Esc_Farola_Poste", in Destructible, SegmentMask.Ciudad, out _), Is.False);
            Assert.That(PrefabSwapRules.TryMatch("P_Env_Barril", in Plain, SegmentMask.None, out _), Is.False, "sin sector no hay cambio");
        }
    }
}
