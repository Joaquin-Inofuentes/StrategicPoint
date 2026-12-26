// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Integration.SP.Effects;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Materiales <c>VFXF_&lt;original&gt;_&lt;código&gt;.mat</c> para el intercambio por prefab
    /// (<c>Data/Game/Bridge/Materials/</c>). Usan la <b>variante SP</b> del grafo del efecto
    /// (<c>Shaders/…/&lt;grafo de Fase 1&gt;_SP</c>, PED-W25-01): mismo efecto, con <c>_BaseMap</c>/<c>_BaseColor</c> (para
    /// tomar la textura del juego) y superficie elegible por material (<c>_Surface</c>, para que
    /// <c>TransparenciaDeOclusores</c> la pueda fundir). Del original copia textura base, color, normal, suavidad y metal;
    /// no copia texturas a disco ni modifica el material del juego.
    /// <para>Con <c>fase1Fallback</c> usa el grafo de Fase 1 si no hay variante (sólo para mirar en el editor: el
    /// intercambiador lo rechaza salvo que se active <c>allowSwapWithoutOcclusionFade</c> en <c>SpLevelEffects</c>).</para>
    /// </summary>
    public static class SpSwapMaterialFactory
    {
        public const string VariantSuffix = "_SP";

        private static readonly string[] BaseMaps = { "_BaseMap", "_MainTex" };
        private static readonly string[] BaseColors = { "_BaseColor", "_Color" };

        /// <summary>"SH-OP-01" → "SH-OP-01_Degradacion" (nombre del grafo de Fase 1); null si el código no existe.</summary>
        public static string Fase1GraphName(string code)
        {
            if (!ScenePlan.TrySlug(code, out string slug))
            {
                return null;
            }

            int cut = slug.IndexOf('_');
            return cut >= 0 ? code + slug.Substring(cut) : code;
        }

        /// <summary>"SH-OP-01" → "SH-OP-01_Degradacion_SP".</summary>
        public static string VariantGraphName(string code)
        {
            string fase1 = Fase1GraphName(code);
            return fase1 != null ? fase1 + VariantSuffix : null;
        }

        /// <summary>El shader para el código: la variante SP; si no hay y se permite, el de Fase 1.</summary>
        public static Shader FindShader(string code, bool fase1Fallback, out bool isVariant)
        {
            Shader variant = SpNivelesAssets.FindByExactName<Shader>(VariantGraphName(code), SpNivelesAssets.ShadersFolder, null);
            isVariant = variant != null;
            if (variant != null || !fase1Fallback)
            {
                return variant;
            }

            return SpNivelesAssets.FindByExactName<Shader>(Fase1GraphName(code), SpNivelesAssets.ShadersFolder, null);
        }

        /// <summary>Crea o actualiza el material nuestro para (original, código); null si no hay shader.</summary>
        public static Material GetOrCreate(Material original, string code, bool fase1Fallback, SpNivelesReport report)
        {
            Shader shader = FindShader(code, fase1Fallback, out bool isVariant);
            if (shader == null)
            {
                report.Miss("variante SP del grafo de " + code + ": " + VariantGraphName(code) + " (PED-W25-01); sin ella "
                    + code + " no cambia materiales en el juego");
                return null;
            }

            if (!isVariant)
            {
                report.Miss(code + ": se usó el grafo de Fase 1 (sólo para mirar; TransparenciaDeOclusores no lo funde)");
            }

            string path = SpNivelesAssets.SwapMaterialsFolder + "/VFXF_" + FileSafe(original.name) + "_" + code + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                SpNivelesAssets.EnsureFolder(SpNivelesAssets.SwapMaterialsFolder);
                material = new Material(shader) { name = "VFXF_" + FileSafe(original.name) + "_" + code };
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            CopySurface(original, material);
            EditorUtility.SetDirty(material);
            report.CountMaterial();
            return material;
        }

        private static void CopySurface(Material from, Material to)
        {
            string fromMap = First(from, BaseMaps);
            if (fromMap != null && to.HasProperty("_BaseMap"))
            {
                to.SetTexture("_BaseMap", from.GetTexture(fromMap));
                to.SetTextureScale("_BaseMap", from.GetTextureScale(fromMap));
                to.SetTextureOffset("_BaseMap", from.GetTextureOffset(fromMap));
            }

            string fromColor = First(from, BaseColors);
            Color color = fromColor != null ? from.GetColor(fromColor) : Color.white;
            string toColor = to.HasProperty("_BaseColor") ? "_BaseColor" : (to.HasProperty("_ColorBase") ? "_ColorBase" : null);
            if (toColor != null)
            {
                to.SetColor(toColor, color);
            }

            CopyTexture(from, to, "_BumpMap");
            CopyFloat(from, to, "_Smoothness");
            CopyFloat(from, to, "_Metallic");
            if (to.HasProperty("_Surface"))
            {
                to.SetFloat("_Surface", 0f);   // opaco; el juego hace su copia transparente cuando ocluye
            }
        }

        private static string First(Material material, string[] names)
        {
            foreach (string name in names)
            {
                if (material.HasProperty(name))
                {
                    return name;
                }
            }

            return null;
        }

        private static void CopyTexture(Material from, Material to, string property)
        {
            if (from.HasProperty(property) && to.HasProperty(property))
            {
                to.SetTexture(property, from.GetTexture(property));
            }
        }

        private static void CopyFloat(Material from, Material to, string property)
        {
            if (from.HasProperty(property) && to.HasProperty(property))
            {
                to.SetFloat(property, from.GetFloat(property));
            }
        }

        private static string FileSafe(string name)
        {
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            var chars = name.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = System.Array.IndexOf(invalid, chars[i]) >= 0 ? '_' : chars[i];
            }

            return new string(chars);
        }
    }
}
