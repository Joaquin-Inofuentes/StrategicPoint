// VFXFinal · WP-12 · contrato v1 · CategoryLabel y ControlLabel: WP-10 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>Textos de la ficha, en un solo lugar.</summary>
    public static class FichaText
    {
        /// <summary>Máximo de caracteres del nombre de un efecto en la ficha.</summary>
        public const int MaxNameLength = 32;

        /// <summary>Máximo de palabras de la descripción de un efecto en la ficha.</summary>
        public const int MaxDescriptionWords = 10;

        private static readonly string[] CheckLabels =
        {
            "Desplazamiento de vértices",
            "Dinámico por código",
            "Método de cursada",
            "Trigonometría",
            "Operaciones vectoriales",
            "Subgraphs",
            "Sticky notes",
            "Propiedades prolijas",
            "Interacción del jugador",
            "Assets propios",
        };

        /// <summary>Las 10 etiquetas del checklist, en el orden de <see cref="ConsignaChecks"/> (0 a 9).</summary>
        public static string CheckLabel(int index)
        {
            if (index < 0 || index >= CheckLabels.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "El checklist tiene 10 etiquetas (0 a 9).");
            }

            return CheckLabels[index];
        }

        /// <summary>Nombre del método de construcción, como se lee en la ficha.</summary>
        public static string MethodLabel(EffectMethod method)
        {
            switch (method)
            {
                case EffectMethod.ShaderGraphLit: return "Shader Graph Lit";
                case EffectMethod.ShaderGraphUnlit: return "Shader Graph Unlit";
                case EffectMethod.ShaderGraphDecal: return "Shader Graph Decal";
                case EffectMethod.FullscreenShaderGraph: return "Fullscreen Shader Graph";
                case EffectMethod.VfxGraph: return "VFX Graph";
                case EffectMethod.Shuriken: return "Shuriken";
                case EffectMethod.Compuesto: return "Compuesto";
                default: return method.ToString();
            }
        }

        /// <summary>Nombre de la categoría de la consigna, como se lee en la ficha y en el panel de opciones.</summary>
        public static string CategoryLabel(EffectCategory category)
        {
            switch (category)
            {
                case EffectCategory.ShaderOpaco: return "Shader opaco";
                case EffectCategory.ShaderTransparente: return "Shader transparente";
                case EffectCategory.ShaderEleccion: return "Shader a elección";
                case EffectCategory.PostProceso: return "Post proceso";
                case EffectCategory.Particulas: return "Partículas";
                case EffectCategory.Complejo: return "Efecto complejo";
                case EffectCategory.Extra: return "Extra";
                case EffectCategory.Logro: return "Logro";
                default: return category.ToString();
            }
        }

        /// <summary>Clase de control de un efecto (anexo F), como se lee en el panel de opciones.</summary>
        public static string ControlLabel(EffectControlKind control)
        {
            switch (control)
            {
                case EffectControlKind.Event: return "evento";
                case EffectControlKind.Persistent: return "permanente";
                case EffectControlKind.Screen: return "pantalla";
                default: return control.ToString();
            }
        }

        /// <summary>Qué mueve las variables dinámicas, como se lee en la ficha.</summary>
        public static string DriverLabel(DynamicDriver driver)
        {
            switch (driver)
            {
                case DynamicDriver.Ninguno: return "—";
                case DynamicDriver.Codigo: return "código";
                case DynamicDriver.Animacion: return "animación";
                case DynamicDriver.CodigoYAnimacion: return "código y animación";
                default: return driver.ToString();
            }
        }

        /// <summary>
        /// Cantidad de palabras: tramos de caracteres separados por blancos (la misma cuenta que usan el validador,
        /// <c>tools/seed_check.py</c> y <c>ArchitectureTests</c>). Un texto nulo o vacío tiene 0.
        /// </summary>
        public static int WordCount(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            int words = 0;
            bool inWord = false;
            for (int i = 0; i < text.Length; i++)
            {
                bool blank = char.IsWhiteSpace(text[i]);
                if (!blank && !inWord)
                {
                    words++;
                }

                inWord = !blank;
            }

            return words;
        }
    }
}
