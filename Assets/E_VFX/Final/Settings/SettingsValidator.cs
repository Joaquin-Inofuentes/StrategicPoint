// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Deja unos ajustes en estado válido, en el lugar: los 39 efectos presentes y en el orden de
    /// <see cref="EffectRoster"/> (se descartan los desconocidos y los repetidos, se agregan los que faltan), las seis
    /// categorías de outline, todo número finito y dentro de su rango, enumeraciones definidas, máscara de logros
    /// limitada a los logros que existen.
    /// </summary>
    public static class SettingsValidator
    {
        /// <summary>Corrige <paramref name="data"/> y devuelve cuántas cosas cambió (0 = ya era válido).</summary>
        public static int Sanitize(SettingsData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            int fixes = 0;
            if (data.outline == null)
            {
                data.outline = new OutlineSettingsData();
                fixes++;
            }

            if (data.performance == null)
            {
                data.performance = new PerformanceSettingsData();
                fixes++;
            }

            if (data.accessibility == null)
            {
                data.accessibility = new AccessibilitySettingsData();
                fixes++;
            }

            if (data.effects == null)
            {
                data.effects = new List<EffectSettingData>();
                fixes++;
            }

            if (data.outline.categories == null)
            {
                data.outline.categories = new List<OutlineCategorySettingData>();
                fixes++;
            }

            if (!Enum.IsDefined(typeof(QualityProfile), data.quality))
            {
                data.quality = QualityProfile.Auto;
                fixes++;
            }

            fixes += Clamp(ref data.renderScale, SettingsLimits.MinRenderScale, SettingsLimits.MaxRenderScale, 1f);
            fixes += Clamp(ref data.masterVolume, 0f, 1f, 1f);

            int validMask = (1 << SettingsDefaults.AchievementCount) - 1;
            if ((data.unlockedMask & ~validMask) != 0)
            {
                data.unlockedMask &= validMask;
                fixes++;
            }

            int validCursada = (1 << CursadaSwitches.Count) - 1;
            if ((data.cursadaOffMask & ~validCursada) != 0)
            {
                data.cursadaOffMask &= validCursada;
                fixes++;
            }

            int validCampo = (1 << CampoSwitches.Count) - 1;
            if ((data.campoOffMask & ~validCampo) != 0)
            {
                data.campoOffMask &= validCampo;
                fixes++;
            }

            fixes += Clamp(ref data.campoIntensity, 0f, 1f, 1f);
            fixes += SanitizeEffects(data);
            fixes += SanitizeOutline(data.outline);

            PerformanceSettingsData p = data.performance;
            fixes += Clamp(ref p.particleBudget, SettingsLimits.MinParticleBudget, SettingsLimits.MaxParticleBudget, 1f);
            fixes += Clamp(ref p.maxDecals, SettingsLimits.MinDecals, SettingsLimits.MaxDecals);
            fixes += Clamp(ref p.precipitationDensity, SettingsLimits.MinPrecipitation, SettingsLimits.MaxPrecipitation, 1f);
            fixes += Clamp(ref p.outlineBudget, SettingsLimits.MinOutlineBudget, SettingsLimits.MaxOutlineBudget);
            fixes += Clamp(ref data.accessibility.shakeScale, 0f, 1f, 1f);
            return fixes;
        }

        private static int SanitizeEffects(SettingsData data)
        {
            int fixes = 0;
            var byCode = new Dictionary<string, EffectSettingData>(EffectRoster.Count);
            for (int i = 0; i < data.effects.Count; i++)
            {
                EffectSettingData e = data.effects[i];
                if (e == null || string.IsNullOrEmpty(e.code) || !EffectRoster.TryFind(e.code, out _) || byCode.ContainsKey(e.code))
                {
                    fixes++;
                    continue;
                }

                byCode.Add(e.code, e);
            }

            var rebuilt = new List<EffectSettingData>(EffectRoster.Count);
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                if (!byCode.TryGetValue(code, out EffectSettingData e))
                {
                    e = SettingsDefaults.NewEffect(code);
                    fixes++;
                }
                else
                {
                    fixes += Clamp(ref e.intensity, SettingsLimits.MinIntensity, SettingsLimits.MaxIntensity, 1f);
                }

                rebuilt.Add(e);
            }

            bool sameOrder = data.effects.Count == rebuilt.Count;
            for (int i = 0; sameOrder && i < rebuilt.Count; i++)
            {
                sameOrder = ReferenceEquals(data.effects[i], rebuilt[i]);
            }

            if (!sameOrder && fixes == 0)
            {
                fixes++;
            }

            data.effects = rebuilt;
            return fixes;
        }

        private static int SanitizeOutline(OutlineSettingsData o)
        {
            int fixes = 0;
            if (!Enum.IsDefined(typeof(OutlinePalette), o.palette))
            {
                o.palette = OutlinePalette.Default;
                fixes++;
            }

            fixes += Clamp(ref o.width, SettingsLimits.MinOutlineWidth, SettingsLimits.MaxOutlineWidth, SettingsLimits.DefaultOutlineWidth);
            fixes += Clamp(ref o.maxDistance, SettingsLimits.MinOutlineDistance, SettingsLimits.MaxOutlineDistance, SettingsLimits.DefaultOutlineMaxDistance);

            var byCategory = new Dictionary<OutlineCategory, OutlineCategorySettingData>();
            for (int i = 0; i < o.categories.Count; i++)
            {
                OutlineCategorySettingData c = o.categories[i];
                if (c == null || Array.IndexOf(SettingsDefaults.OutlineCategories, c.category) < 0 || byCategory.ContainsKey(c.category))
                {
                    fixes++;
                    continue;
                }

                byCategory.Add(c.category, c);
            }

            var rebuilt = new List<OutlineCategorySettingData>(SettingsDefaults.OutlineCategories.Length);
            for (int i = 0; i < SettingsDefaults.OutlineCategories.Length; i++)
            {
                OutlineCategory cat = SettingsDefaults.OutlineCategories[i];
                if (!byCategory.TryGetValue(cat, out OutlineCategorySettingData c))
                {
                    c = SettingsDefaults.NewCategory(cat);
                    fixes++;
                }
                else
                {
                    Color col = c.color;
                    Color def = SettingsDefaults.PaletteColor(OutlinePalette.Default, cat);
                    fixes += Clamp(ref col.r, 0f, 1f, def.r);
                    fixes += Clamp(ref col.g, 0f, 1f, def.g);
                    fixes += Clamp(ref col.b, 0f, 1f, def.b);
                    fixes += Clamp(ref col.a, 0f, 1f, 1f);
                    c.color = col;
                }

                rebuilt.Add(c);
            }

            o.categories = rebuilt;
            return fixes;
        }

        /// <summary>Limita a [min, max]; un valor no finito pasa a <paramref name="fallback"/>. Devuelve 1 si cambió.</summary>
        private static int Clamp(ref float v, float min, float max, float fallback)
        {
            float before = v;
            if (float.IsNaN(v) || float.IsInfinity(v))
            {
                v = fallback;
            }

            v = Mathf.Clamp(v, min, max);
            return before.Equals(v) ? 0 : 1;
        }

        private static int Clamp(ref int v, int min, int max)
        {
            int before = v;
            v = Mathf.Clamp(v, min, max);
            return before == v ? 0 : 1;
        }
    }
}
