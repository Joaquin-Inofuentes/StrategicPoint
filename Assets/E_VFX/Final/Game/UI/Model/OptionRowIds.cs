// VFXFinal · WP-26 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Identificadores de las filas. Son texto estable: los usan las pruebas y el check Bug870a.</summary>
    public static class OptionRowIds
    {
        public const string Integration = "gen.integration";
        public const string Quality = "gen.quality";
        public const string RenderScale = "gen.renderScale";
        public const string Volume = "gen.volume";
        public const string ResetAll = "gen.resetAll";

        public const string EffectsResetAll = "fx.resetAll";

        public const string OutlineEnabled = "ol.enabled";
        public const string OutlineWidth = "ol.width";
        public const string OutlineWalls = "ol.walls";
        public const string OutlineDistance = "ol.distance";
        public const string OutlinePalette = "ol.palette";

        public const string Particles = "perf.particles";
        public const string Decals = "perf.decals";
        public const string Precipitation = "perf.precipitation";
        public const string OutlineBudget = "perf.outlineBudget";

        public const string ReduceFlashes = "acc.flashes";
        public const string ShakeScale = "acc.shake";

        public const string AchievementsReset = "ach.reset";

        private const string EffectPrefix = "fx.";
        private const string TestSuffix = ".test";
        private const string ResetSuffix = ".reset";
        private const string OutlineCategoryPrefix = "ol.cat.";
        private const string AchievementPrefix = "ach.";

        private const string CursadaPrefix = "cu.";
        private const string CampoPrefix = "campo.g";

        public const string CampoIntensity = "campo.intensity";

        public static string Campo(int group)
        {
            return CampoPrefix + group;
        }

        /// <summary>"campo.g2" a 2.</summary>
        public static bool TryCampo(string id, out int group)
        {
            group = -1;
            return id != null && id.StartsWith(CampoPrefix, StringComparison.Ordinal)
                   && int.TryParse(id.Substring(CampoPrefix.Length), out group)
                   && group >= 0 && group < Settings.CampoSwitches.Count;
        }

        public static string Cursada(string code)
        {
            return CursadaPrefix + code;
        }

        /// <summary>"cu.CU-05" a "CU-05".</summary>
        public static bool TryCursada(string id, out string code)
        {
            code = null;
            if (id == null || !id.StartsWith(CursadaPrefix, StringComparison.Ordinal))
            {
                return false;
            }

            code = id.Substring(CursadaPrefix.Length);
            return Settings.CursadaSwitches.IndexOf(code) >= 0;
        }

        public static string Effect(string code)
        {
            return EffectPrefix + code;
        }

        public static string EffectTest(string code)
        {
            return EffectPrefix + code + TestSuffix;
        }

        public static string EffectReset(string code)
        {
            return EffectPrefix + code + ResetSuffix;
        }

        public static string OutlineVisible(OutlineCategory category)
        {
            return OutlineCategoryPrefix + category + ".visible";
        }

        public static string OutlineColor(OutlineCategory category)
        {
            return OutlineCategoryPrefix + category + ".color";
        }

        public static string Achievement(AchievementId id)
        {
            return AchievementPrefix + (int)id;
        }

        /// <summary>"fx.SH-OP-01" a "SH-OP-01". false si no es el id de la fila de un efecto.</summary>
        public static bool TryEffect(string id, out string code)
        {
            code = null;
            if (id == null || !id.StartsWith(EffectPrefix, StringComparison.Ordinal))
            {
                return false;
            }

            string rest = id.Substring(EffectPrefix.Length);
            if (rest.EndsWith(TestSuffix, StringComparison.Ordinal) || rest.EndsWith(ResetSuffix, StringComparison.Ordinal)
                || !EffectRoster.TryFind(rest, out EffectRosterEntry _))
            {
                return false;
            }

            code = rest;
            return true;
        }

        /// <summary>"fx.LG-04.test" a "LG-04".</summary>
        public static bool TryEffectTest(string id, out string code)
        {
            return TrySuffixed(id, TestSuffix, out code);
        }

        /// <summary>"fx.LG-04.reset" a "LG-04".</summary>
        public static bool TryEffectReset(string id, out string code)
        {
            return TrySuffixed(id, ResetSuffix, out code);
        }

        /// <summary>"ol.cat.Enemy.visible" a Enemy.</summary>
        public static bool TryOutlineVisible(string id, out OutlineCategory category)
        {
            return TryCategory(id, ".visible", out category);
        }

        /// <summary>"ol.cat.Enemy.color" a Enemy.</summary>
        public static bool TryOutlineColor(string id, out OutlineCategory category)
        {
            return TryCategory(id, ".color", out category);
        }

        /// <summary>"ach.3" a DobleBaja.</summary>
        public static bool TryAchievement(string id, out AchievementId achievement)
        {
            achievement = default;
            if (id == null || !id.StartsWith(AchievementPrefix, StringComparison.Ordinal)
                || !int.TryParse(id.Substring(AchievementPrefix.Length), out int value) || !Enum.IsDefined(typeof(AchievementId), value))
            {
                return false;
            }

            achievement = (AchievementId)value;
            return true;
        }

        private static bool TrySuffixed(string id, string suffix, out string code)
        {
            code = null;
            if (id == null || !id.StartsWith(EffectPrefix, StringComparison.Ordinal) || !id.EndsWith(suffix, StringComparison.Ordinal)
                || id.Length <= EffectPrefix.Length + suffix.Length)
            {
                return false;
            }

            string middle = id.Substring(EffectPrefix.Length, id.Length - EffectPrefix.Length - suffix.Length);
            if (!EffectRoster.TryFind(middle, out EffectRosterEntry _))
            {
                return false;
            }

            code = middle;
            return true;
        }

        private static bool TryCategory(string id, string suffix, out OutlineCategory category)
        {
            category = OutlineCategory.None;
            if (id == null || !id.StartsWith(OutlineCategoryPrefix, StringComparison.Ordinal) || !id.EndsWith(suffix, StringComparison.Ordinal)
                || id.Length <= OutlineCategoryPrefix.Length + suffix.Length)
            {
                return false;
            }

            string name = id.Substring(OutlineCategoryPrefix.Length, id.Length - OutlineCategoryPrefix.Length - suffix.Length);
            if (!Enum.IsDefined(typeof(OutlineCategory), name))
            {
                return false;
            }

            category = (OutlineCategory)Enum.Parse(typeof(OutlineCategory), name);
            return category != OutlineCategory.None;
        }
    }
}
