// VFXFinal · WP-25b · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Effects.SP
{
    /// <summary>
    /// Lo que WP-25 espera de las variantes SP de los grafos (PED-W25-01), en un solo lugar y sin Unity: nombre exacto del
    /// asset (la herramienta "Armar perfiles de nivel" lo busca por nombre bajo <c>Shaders/</c>: <c>SpSwapMaterialFactory</c>
    /// arma "&lt;grafo de Fase 1&gt;_SP"), ruta donde lo escribe el builder, propiedades que escriben las vistas de Fase 1 por
    /// <c>MaterialDriver</c> y propiedades "del juego" que copia la fábrica de materiales y lee
    /// <c>TransparenciaDeOclusores</c>. Las pruebas comparan los builders y los grafos generados contra esta tabla.
    /// </summary>
    public static class SpVariantContract
    {
        /// <summary>Sufijo que <c>SpSwapMaterialFactory.VariantSuffix</c> agrega al nombre del grafo de Fase 1.</summary>
        public const string VariantSuffix = "_SP";

        /// <summary>Carpeta (relativa a <c>Assets/E_VFX/Final/</c>) de las variantes. Está bajo <c>Shaders/</c>: la búsqueda de WP-25 baja a subcarpetas.</summary>
        public const string Folder = "Shaders/SP/";

        /// <summary>Carpeta de materiales y shaders compartidos con el juego (para la ruta completa).</summary>
        public const string FinalRoot = "Assets/E_VFX/Final/";

        public const string ShOp01 = "SH-OP-01";
        public const string ShOp03 = "SH-OP-03";
        public const string ShTr01 = "SH-TR-01";
        public const string ShEl02 = "SH-EL-02";

        public const string ShOp01Name = "SH-OP-01_Degradacion_SP";
        public const string ShOp03Name = "SH-OP-03_Carbonizacion_SP";
        public const string ShTr01Name = "SH-TR-01_VegetacionViento_SP";

        public const string ShOp01Path = Folder + ShOp01Name + ".shadergraph";
        public const string ShOp03Path = Folder + ShOp03Name + ".shadergraph";
        public const string ShTr01Path = Folder + ShTr01Name + ".shadergraph";

        /// <summary>Prefijo del nombre del shader (<c>GraphData.path</c> del DSL): "VFXFinal/SH-OP-01_Degradacion_SP".</summary>
        public const string ShaderPathPrefix = "VFXFinal/";

        // ------------------------------------------------------------------ propiedades del juego (las tres variantes)
        public const string BaseMap = "_BaseMap";
        public const string BaseColor = "_BaseColor";
        public const string BumpMap = "_BumpMap";
        public const string BumpScale = "_BumpScale";
        public const string Smoothness = "_Smoothness";
        public const string Metallic = "_Metallic";
        public const string Cutoff = "_Cutoff";

        /// <summary>
        /// Propiedades "de superficie del juego" que tiene cada variante. <c>SpSwapMaterialFactory.CopySurface</c> copia del
        /// material original <c>_BaseMap</c> (con escala y desplazamiento), <c>_BaseColor</c>, <c>_BumpMap</c>,
        /// <c>_Smoothness</c> y <c>_Metallic</c>; <c>_BumpScale</c> y <c>_Cutoff</c> tienen los nombres de URP Lit para que
        /// una copia futura los encuentre (PED-W25b-03).
        /// </summary>
        public static readonly string[] GameSurfaceProperties =
        {
            BaseMap, BaseColor, BumpMap, BumpScale, Smoothness, Metallic, Cutoff,
        };

        /// <summary>
        /// Propiedades que el shader generado agrega por "Allow Material Override" y que <c>TransparenciaDeOclusores</c>
        /// necesita (<c>OcclusionSwapPolicy.CanFadeUnderOcclusion</c>: <c>_Surface</c> + <c>_BaseColor</c>).
        /// No las declara el builder: las pone URP.
        /// </summary>
        public static readonly string[] MaterialOverrideProperties =
        {
            "_Surface", "_Blend", "_AlphaClip", "_Cull", "_ZWrite", "_SrcBlend", "_DstBlend",
        };

        /// <summary>SH-OP-01: las cuatro de <c>ShOp01_DegradacionView</c> + <c>_Calor</c> de <c>ShEl02_BrasasView</c> (brasas sobre los mismos objetos).</summary>
        public static readonly string[] ShOp01ViewProperties =
        {
            "_Integridad", "_Quemado", "_Impacto0", "_Impacto1", "_Impacto2", "_Impacto3", "_Calor",
        };

        /// <summary>SH-OP-03: las de <c>ShOp03_CarbonizacionView</c>.</summary>
        public static readonly string[] ShOp03ViewProperties =
        {
            "_Calor", "_OrigenQuemado", "_Quemado",
        };

        /// <summary>SH-TR-01: expuestas que escribe <c>ShTr01_VegetacionVientoView</c>.</summary>
        public static readonly string[] ShTr01ViewProperties =
        {
            "_AmplitudOnda", "_AnchoOnda", "_DecaimientoOnda", "_VelocidadOnda", "_Quemado",
        };

        /// <summary>SH-TR-01: globales (no expuestos) que escriben la vista y <c>WindGlobalsView</c>.</summary>
        public static readonly string[] ShTr01Globals =
        {
            "_VFX_VientoDireccion", "_VFX_VientoFuerza", "_VFX_VientoRafaga", "_VFX_Empujador", "_VFX_ImpulsoOrigen", "_VFX_ImpulsoTiempo",
        };

        /// <summary>Una fila por variante.</summary>
        public sealed class Variant
        {
            public Variant(string code, string fase1GraphName, string graphName, string relativePath, string[] viewProperties, string[] globals)
            {
                Code = code;
                Fase1GraphName = fase1GraphName;
                GraphName = graphName;
                RelativePath = relativePath;
                ViewProperties = viewProperties;
                Globals = globals ?? Array.Empty<string>();
            }

            public string Code { get; }

            public string Fase1GraphName { get; }

            public string GraphName { get; }

            public string RelativePath { get; }

            public string AssetPath => FinalRoot + RelativePath;

            public string ShaderName => ShaderPathPrefix + GraphName;

            public string[] ViewProperties { get; }

            public string[] Globals { get; }

            /// <summary>Todas las referencias expuestas que el grafo tiene que declarar (juego + vistas).</summary>
            public IEnumerable<string> RequiredExposed()
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (string p in GameSurfaceProperties)
                {
                    if (seen.Add(p))
                    {
                        yield return p;
                    }
                }

                foreach (string p in ViewProperties)
                {
                    if (seen.Add(p))
                    {
                        yield return p;
                    }
                }
            }
        }

        /// <summary>Las tres variantes (SH-EL-02 no tiene grafo propio: escribe <c>_Calor</c> sobre la de SH-OP-01).</summary>
        public static readonly Variant[] All =
        {
            new Variant(ShOp01, "SH-OP-01_Degradacion", ShOp01Name, ShOp01Path, ShOp01ViewProperties, null),
            new Variant(ShOp03, "SH-OP-03_Carbonizacion", ShOp03Name, ShOp03Path, ShOp03ViewProperties, null),
            new Variant(ShTr01, "SH-TR-01_VegetacionViento", ShTr01Name, ShTr01Path, ShTr01ViewProperties, ShTr01Globals),
        };

        /// <summary>La fila del código, o null.</summary>
        public static Variant Find(string code)
        {
            foreach (Variant v in All)
            {
                if (string.Equals(v.Code, code, StringComparison.Ordinal))
                {
                    return v;
                }
            }

            return null;
        }

        /// <summary>
        /// Compañera que usa el grafo de otro código: SH-EL-02 (brasas) escribe <c>_Calor</c> sobre los objetivos de SH-OP-01
        /// (<c>ScenePlan.CompanionOf</c> de WP-25), así que su "variante" es la de SH-OP-01.
        /// </summary>
        public static Variant ForCompanion(string code)
        {
            return string.Equals(code, ShEl02, StringComparison.Ordinal) ? Find(ShOp01) : Find(code);
        }
    }
}
