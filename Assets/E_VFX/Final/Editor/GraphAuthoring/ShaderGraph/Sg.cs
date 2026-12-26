// VFXFinal · WP-16 · contrato v1
using System;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Puntos de entrada del DSL de Shader Graph (contrato v1.1, sección D). Rutas completas "Assets/E_VFX/Final/...".</summary>
    public static class Sg
    {
        /// <summary>Grafo nuevo en memoria con el target indicado. Si el archivo ya existe, Save lo sobrescribe conservando el .meta (GUID).</summary>
        public static SgGraph NewGraph(string assetPath, SgTarget target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            CheckPath(assetPath, ".shadergraph");
            return new SgGraph(assetPath, target);
        }

        /// <summary>Subgraph nuevo en memoria (entradas = propiedades; salidas = Output).</summary>
        public static SgGraph NewSubGraph(string assetPath)
        {
            CheckPath(assetPath, ".shadersubgraph");
            return new SgGraph(assetPath, SgTarget.SubGraphMarker());
        }

        /// <summary>Lee un .shadergraph o .shadersubgraph del disco y devuelve sus métricas (no lo modifica).</summary>
        public static SgReport Inspect(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) throw new ArgumentNullException(nameof(assetPath));
            var data = SgInspector.Load(assetPath);
            string target = data.isSubGraph ? "SubGraph" : string.Join("+", System.Linq.Enumerable.Select(data.activeTargets, DescribeTarget));
            return SgInspector.Build(data, assetPath, target);
        }

        /// <summary>
        /// INT-3: "Universal (Lit)" / "Universal (Unlit)" / "Universal (Fullscreen)" / "Universal (Decal)". Antes devolvía
        /// sólo "Universal" y el validador del catálogo no podía comparar el método (cursadaMethod mentía). El sub-target es
        /// interno del paquete de URP: se lee por reflexión y, si no se puede, queda el nombre del target solo.
        /// </summary>
        static string DescribeTarget(UnityEditor.ShaderGraph.Target target)
        {
            if (target == null) return string.Empty;
            string name = target.displayName;
            try
            {
                const System.Reflection.BindingFlags Flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                System.Type type = target.GetType();
                object sub = type.GetProperty("activeSubTarget", Flags)?.GetValue(target);
                string subName = sub?.GetType().GetProperty("displayName", Flags)?.GetValue(sub) as string;
                if (!string.IsNullOrEmpty(subName)) name += " (" + subName + ")";

                // Superficie con las mismas palabras que SgSurface.Describe (los tests de las rebanadas buscan "AlphaClip", "DosCaras").
                object Field(string f) => type.GetField(f, Flags)?.GetValue(target);
                if (subName == "Lit" || subName == "Unlit")
                {
                    object surface = Field("m_SurfaceType");
                    bool transparent = surface != null && System.Convert.ToInt32(surface) == 1;
                    string text = transparent ? "Transparente " + Field("m_AlphaMode") : "Opaco";
                    if (Field("m_AlphaClip") is bool clip && clip) text += ", AlphaClip";
                    object face = Field("m_RenderFace");
                    if (face != null && System.Convert.ToInt32(face) == 0) text += ", DosCaras";
                    if (Field("m_ZTestMode") is object zt) text += ", ZTest " + zt;
                    if (Field("m_ZWriteControl") is object zw) text += ", ZWrite " + zw;
                    if (Field("m_CastShadows") is bool cast && !cast) text += ", SinSombras";
                    if (Field("m_SupportVFX") is bool vfx && vfx) text += ", VFX";
                    if (Field("m_AllowMaterialOverride") is bool over && over) text += ", OverrideMaterial";   // PED-W25-01
                    name += ": " + text;
                }
            }
            catch (Exception)
            {
                // Sin sub-target legible: queda "Universal".
            }

            return name;
        }

        static void CheckPath(string assetPath, string ext)
        {
            if (string.IsNullOrEmpty(assetPath)) throw new ArgumentNullException(nameof(assetPath));
            if (!assetPath.StartsWith("Assets/", StringComparison.Ordinal)) throw new ArgumentException("La ruta debe empezar con \"Assets/\": " + assetPath);
            if (!assetPath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("La ruta debe terminar en " + ext + ": " + assetPath);
        }
    }
}
