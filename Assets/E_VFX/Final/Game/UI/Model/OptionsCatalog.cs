// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Settings;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Qué filas tiene el panel (anexo E SP, 3.2). Sólo datos: no toca el servicio de ajustes ni Unity. Las 39 filas de
    /// efectos salen de <see cref="EffectRoster"/>, así que un efecto 40 aparece solo.
    /// </summary>
    public static class OptionsCatalog
    {
        public const int ChoiceColorPalette = 0;

        public static readonly string[] QualityChoices = { "Automático", "Baja", "Media", "Alta" };

        public static readonly string[] PaletteChoices = { "Normal", "Segura rojo-verde", "Segura azul-amarillo" };

        /// <summary>La primera opción es "la de la paleta"; las demás son colores propios (ver <see cref="OutlineColorPresets"/>).</summary>
        public static readonly string[] ColorChoices =
        {
            "Paleta", "Rojo", "Naranja", "Amarillo", "Verde", "Cian", "Azul", "Violeta", "Blanco",
        };

        public static OptionsPage[] Build()
        {
            return new[]
            {
                new OptionsPage(OptionsPageId.General, "GENERAL", General()),
                new OptionsPage(OptionsPageId.Effects, "EFECTOS", Effects()),
                new OptionsPage(OptionsPageId.Outline, "OUTLINE", Outline()),
                new OptionsPage(OptionsPageId.Performance, "RENDIMIENTO", Performance()),
                new OptionsPage(OptionsPageId.Accessibility, "ACCESIBILIDAD", Accessibility()),
                new OptionsPage(OptionsPageId.Achievements, "LOGROS", Achievements()),
            };
        }

        /// <summary>Nombre en español de una categoría de outline.</summary>
        public static string CategoryName(OutlineCategory category)
        {
            switch (category)
            {
                case OutlineCategory.Enemy: return "Enemigos";
                case OutlineCategory.EnemyElite: return "Enemigos de élite";
                case OutlineCategory.Ally: return "Aliados";
                case OutlineCategory.Weapon: return "Armas";
                case OutlineCategory.Item: return "Objetos";
                case OutlineCategory.Objective: return "Objetivos";
                default: return category.ToString();
            }
        }

        private static List<OptionRow> General()
        {
            return new List<OptionRow>
            {
                OptionRow.Header("gen.h1", "Efectos visuales y de sonido"),
                OptionRow.Toggle(OptionRowIds.Integration, "Efectos VFX activados",
                    "Apagado: el juego se ve y suena como el original."),
                OptionRow.Choice(OptionRowIds.Quality, "Calidad de los efectos",
                    "Automático sigue la calidad gráfica del juego.", QualityChoices, false),
                OptionRow.Slider(OptionRowIds.RenderScale, "Escala de render", "Menos es más rápido; más es más nítido.",
                    0.5f, 1.5f, 0.05f, SliderFormat.Percent),
                OptionRow.Slider(OptionRowIds.Volume, "Volumen de los sonidos de efectos",
                    "Se suma a los volúmenes del juego.", 0f, 1f, 0.05f, SliderFormat.Percent),
                OptionRow.Header("gen.h2", "Valores de fábrica"),
                OptionRow.Action(OptionRowIds.ResetAll, "Restablecer todo",
                    "Efectos, outline, calidad, sonido y accesibilidad. Los logros se conservan.", true),
            };
        }

        private static List<OptionRow> Effects()
        {
            var rows = new List<OptionRow>(EffectRoster.Count + 32)
            {
                OptionRow.Action(OptionRowIds.EffectsResetAll, "Todos al 100 % y encendidos", "Los 49 efectos vuelven a su diseño."),
            };

            string group = null;
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry entry = EffectRoster.At(i);
                string name = GroupOf(entry.Code);
                if (!string.Equals(name, group, StringComparison.Ordinal))
                {
                    group = name;
                    rows.Add(OptionRow.Header("fx.h." + i, name));
                }

                rows.Add(OptionRow.Effect(entry));
            }

            rows.Add(OptionRow.Header("fx.h.cursada", "Efectos de cursada (puestos nevados)"));
            for (int i = 0; i < CursadaSwitches.Count; i++)
            {
                string code = CursadaSwitches.Code(i);
                rows.Add(OptionRow.Toggle(OptionRowIds.Cursada(code), CursadaSwitches.Name(i), code));
            }

            rows.Add(OptionRow.Header("fx.h.campo", "Campo de batalla"));
            for (int i = 0; i < CampoSwitches.Count; i++)
            {
                rows.Add(OptionRow.Toggle(OptionRowIds.Campo(i), CampoSwitches.Name(i), string.Empty));
            }

            rows.Add(OptionRow.Slider(OptionRowIds.CampoIntensity, "Intensidad del campo de batalla", string.Empty,
                0f, 1f, 0.05f, SliderFormat.Percent));
            return rows;
        }

        private static List<OptionRow> Outline()
        {
            var rows = new List<OptionRow>
            {
                OptionRow.Header("ol.h1", "Contorno de enemigos y armas"),
                OptionRow.Toggle(OptionRowIds.OutlineEnabled, "Outline activado", string.Empty),
                OptionRow.Slider(OptionRowIds.OutlineWidth, "Grosor", string.Empty, 0.5f, 8f, 0.5f, SliderFormat.Decimal),
                OptionRow.Toggle(OptionRowIds.OutlineWalls, "Ver a través de paredes", string.Empty),
                OptionRow.Slider(OptionRowIds.OutlineDistance, "Distancia máxima", string.Empty, 0f, 200f, 5f, SliderFormat.Meters),
                OptionRow.Choice(OptionRowIds.OutlinePalette, "Paleta (daltonismo)",
                    "Las paletas seguras cambian los colores por categoría.", PaletteChoices, false),
                OptionRow.Header("ol.h2", "Por categoría"),
            };

            for (int i = 0; i < SettingsDefaults.OutlineCategories.Length; i++)
            {
                OutlineCategory category = SettingsDefaults.OutlineCategories[i];
                string name = CategoryName(category);
                rows.Add(OptionRow.Toggle(OptionRowIds.OutlineVisible(category), name + ": visible", string.Empty));
                rows.Add(OptionRow.Choice(OptionRowIds.OutlineColor(category), name + ": color", string.Empty, ColorChoices, true));
            }

            return rows;
        }

        private static List<OptionRow> Performance()
        {
            return new List<OptionRow>
            {
                OptionRow.Header("perf.h1", "Cupos (menos = más cuadros por segundo)"),
                OptionRow.Slider(OptionRowIds.Particles, "Presupuesto de partículas", string.Empty, 0.1f, 1.5f, 0.05f, SliderFormat.Percent),
                OptionRow.Slider(OptionRowIds.Decals, "Máximo de calcomanías", string.Empty, 0f, 400f, 10f, SliderFormat.Count),
                OptionRow.Slider(OptionRowIds.Precipitation, "Densidad de lluvia y ceniza", string.Empty, 0f, 1.5f, 0.05f, SliderFormat.Percent),
                OptionRow.Slider(OptionRowIds.OutlineBudget, "Cupo de outline (objetos a la vez)", string.Empty, 0f, 64f, 1f, SliderFormat.Count),
            };
        }

        private static List<OptionRow> Accessibility()
        {
            return new List<OptionRow>
            {
                OptionRow.Header("acc.h1", "Visión y movimiento"),
                OptionRow.Toggle(OptionRowIds.ReduceFlashes, "Reducir destellos",
                    "Limita a la mitad los destellos de pantalla: racha de bajas, misión cumplida, victoria y shock de explosión."),
                OptionRow.Slider(OptionRowIds.ShakeScale, "Temblor de pantalla", "0 % lo apaga.", 0f, 1f, 0.05f, SliderFormat.Percent),
            };
        }

        private static List<OptionRow> Achievements()
        {
            var rows = new List<OptionRow> { OptionRow.Header("ach.h1", "Logros de esta instalación") };
            string[] names = AchievementNames();
            for (int i = 0; i < names.Length; i++)
            {
                rows.Add(OptionRow.Info(OptionRowIds.Achievement((AchievementId)i), names[i]));
            }

            rows.Add(OptionRow.Header("ach.h2", "Volver a empezar"));
            rows.Add(OptionRow.Action(OptionRowIds.AchievementsReset, "Reiniciar logros", "Borra los doce. No se puede deshacer.", true));
            return rows;
        }

        /// <summary>Los doce logros en el orden de <see cref="AchievementId"/>.</summary>
        public static string[] AchievementNames()
        {
            return new[]
            {
                "Primera sangre", "Tirador", "Furia", "Doble baja", "Triple baja", "Granadero",
                "Demoledor", "Apagón", "Derribatorres", "Cazatanques", "Médico", "Veterano",
            };
        }

        private static string GroupOf(string code)
        {
            if (code.StartsWith("SH-OP", StringComparison.Ordinal)) return "Operación (materiales y superficies)";
            if (code.StartsWith("SH-TR", StringComparison.Ordinal)) return "Tramos (materiales y superficies)";
            if (code.StartsWith("SH-EL", StringComparison.Ordinal)) return "Elementos (contorno, brasas, calor)";
            if (code.StartsWith("PP", StringComparison.Ordinal)) return "Pantalla completa";
            if (code.StartsWith("PS", StringComparison.Ordinal)) return "Partículas";
            if (code.StartsWith("EC", StringComparison.Ordinal)) return "Escenas completas";
            if (code.StartsWith("EX", StringComparison.Ordinal)) return "Extras de ambiente";
            return "Efectos de logro";
        }
    }
}
