// VFXFinal · WP-14 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Ajustes de fábrica y colores de las paletas del outline.</summary>
    public static class SettingsDefaults
    {
        /// <summary>Categorías con estilo propio (todas menos None), en orden estable.</summary>
        public static readonly OutlineCategory[] OutlineCategories =
        {
            OutlineCategory.Ally,
            OutlineCategory.Item,
            OutlineCategory.Weapon,
            OutlineCategory.Objective,
            OutlineCategory.Enemy,
            OutlineCategory.EnemyElite,
        };

        /// <summary>Ajustes de fábrica completos: 39 efectos encendidos al 100 %, seis categorías de outline.</summary>
        public static SettingsData Create()
        {
            var data = new SettingsData();
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                data.effects.Add(NewEffect(EffectRoster.At(i).Code));
            }

            for (int i = 0; i < OutlineCategories.Length; i++)
            {
                data.outline.categories.Add(NewCategory(OutlineCategories[i]));
            }

            QualityPresets.Apply(QualityProfile.High, data);
            return data;
        }

        public static EffectSettingData NewEffect(string code)
        {
            return new EffectSettingData { code = code, enabled = true, intensity = 1f };
        }

        public static OutlineCategorySettingData NewCategory(OutlineCategory category)
        {
            return new OutlineCategorySettingData
            {
                category = category,
                visible = true,
                useCustomColor = false,
                color = PaletteColor(OutlinePalette.Default, category),
            };
        }

        /// <summary>Color de la paleta para la categoría (opaco). Paletas elegidas para ser distinguibles entre sí.</summary>
        public static Color PaletteColor(OutlinePalette palette, OutlineCategory category)
        {
            switch (palette)
            {
                case OutlinePalette.RedGreenSafe:
                    switch (category)
                    {
                        case OutlineCategory.Ally: return Rgb(0.00f, 0.45f, 0.70f);
                        case OutlineCategory.Item: return Rgb(0.94f, 0.89f, 0.26f);
                        case OutlineCategory.Weapon: return Rgb(0.34f, 0.71f, 0.91f);
                        case OutlineCategory.Objective: return Rgb(0.80f, 0.47f, 0.65f);
                        case OutlineCategory.Enemy: return Rgb(0.90f, 0.62f, 0.00f);
                        case OutlineCategory.EnemyElite: return Rgb(1.00f, 1.00f, 1.00f);
                    }

                    break;
                case OutlinePalette.BlueYellowSafe:
                    switch (category)
                    {
                        case OutlineCategory.Ally: return Rgb(0.20f, 0.80f, 0.40f);
                        case OutlineCategory.Item: return Rgb(0.70f, 0.70f, 0.70f);
                        case OutlineCategory.Weapon: return Rgb(0.55f, 0.35f, 0.85f);
                        case OutlineCategory.Objective: return Rgb(0.95f, 0.45f, 0.75f);
                        case OutlineCategory.Enemy: return Rgb(0.90f, 0.15f, 0.15f);
                        case OutlineCategory.EnemyElite: return Rgb(1.00f, 0.55f, 0.10f);
                    }

                    break;
                default:
                    switch (category)
                    {
                        case OutlineCategory.Ally: return Rgb(0.25f, 0.75f, 1.00f);
                        case OutlineCategory.Item: return Rgb(0.95f, 0.85f, 0.30f);
                        case OutlineCategory.Weapon: return Rgb(0.30f, 1.00f, 0.55f);
                        case OutlineCategory.Objective: return Rgb(1.00f, 0.70f, 0.20f);
                        case OutlineCategory.Enemy: return Rgb(1.00f, 0.25f, 0.20f);
                        case OutlineCategory.EnemyElite: return Rgb(0.85f, 0.25f, 1.00f);
                    }

                    break;
            }

            return Color.white;
        }

        /// <summary>Cantidad de logros definidos (para armar la máscara válida).</summary>
        public static int AchievementCount => Enum.GetValues(typeof(AchievementId)).Length;

        private static Color Rgb(float r, float g, float b) => new Color(r, g, b, 1f);
    }
}
