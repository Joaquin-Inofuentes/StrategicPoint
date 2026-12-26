// VFXFinal · WP-25b · contrato v2-SP
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects.SP
{
    /// <summary>
    /// La "superficie del juego" que comparten las tres variantes SP (PED-W25-01): las propiedades con los nombres de URP Lit
    /// que copia <c>SpSwapMaterialFactory</c> desde el material original (<c>MAT_Trimsheet</c> y compañía) y el grupo que las
    /// lee. El alfa sale de <c>_BaseMap.a x _BaseColor.a</c> y no lo toca el efecto: es el que baja
    /// <c>TransparenciaDeOclusores</c> en su copia "(transparente)".
    /// </summary>
    public static class SpGameSurface
    {
        public const string Category = "Superficie del juego";

        /// <summary>Propiedades declaradas por <see cref="Declare"/>.</summary>
        public sealed class Properties
        {
            public SgProperty BaseMap;
            public SgProperty BaseColor;
            public SgProperty BumpMap;
            public SgProperty BumpScale;
            public SgProperty Smoothness;
            public SgProperty Metallic;
            public SgProperty Cutoff;
        }

        /// <summary>Lo que devuelve el grupo de lectura (puertos para los grupos del efecto y la salida).</summary>
        public sealed class Sample
        {
            /// <summary>Color del juego: textura x color (RGBA; el efecto usa RGB).</summary>
            public SgPort Albedo;

            /// <summary>Alfa del juego (textura x color). Va directo al bloque Alpha.</summary>
            public SgPort Alpha;

            /// <summary>Normal del juego en espacio tangente, con su escala.</summary>
            public SgPort Normal;
        }

        /// <summary>Declara las siete propiedades en la categoría <see cref="Category"/> (nombres de URP Lit).</summary>
        public static Properties Declare(SgGraph g, float defaultSmoothness)
        {
            var p = new Properties();
            using (g.Category(Category))
            {
                p.BaseMap = g.MainTexture("Mapa Base", SpVariantContract.BaseMap, null);
                p.BaseColor = g.Color("Color Base", SpVariantContract.BaseColor, Color.white, false);
                p.BumpMap = g.NormalMap("Mapa Normal", SpVariantContract.BumpMap);
                p.BumpScale = g.Float("Escala Normal", SpVariantContract.BumpScale, 1f);
                p.Smoothness = g.Range("Suavidad", SpVariantContract.Smoothness, defaultSmoothness, 0f, 1f);
                p.Metallic = g.Range("Metalico", SpVariantContract.Metallic, 0f, 0f, 1f);
                p.Cutoff = g.Range("Umbral Recorte", SpVariantContract.Cutoff, 0.5f, 0f, 1f);
            }

            return p;
        }

        /// <summary>
        /// Grupo de lectura (primer grupo del grafo): textura base por la UV0 con la escala y el desplazamiento del material,
        /// color, normal del juego. Abre y cierra su propio grupo.
        /// </summary>
        public static Sample Read(SgGraph g, Properties p, string numberedTitle)
        {
            var result = new Sample();
            using (g.Group(numberedTitle))
            {
                g.Sticky("Lo que el juego ya tenía",
                    "Mapa Base (_BaseMap, con la escala y el desplazamiento del material original) por Color Base (_BaseColor) da " +
                    "el color del juego; su alfa va tal cual al bloque Alpha porque TransparenciaDeOclusores lo baja en la copia " +
                    "transparente. Normal Strength no se vio en cursada: escala la normal del Mapa Normal (_BumpMap) con Escala Normal.");
                SgNode uv = g.Node("UVNode");
                SgNode baseSample = g.Node("SampleTexture2DNode").In("Texture", p.BaseMap.Port).In("UV", uv.Out());
                SgNode tinted = g.Node("MultiplyNode").In("A", baseSample.Out("RGBA")).In("B", p.BaseColor.Port);
                SgNode split = g.Node("SplitNode").In("In", tinted.Out());
                result.Albedo = tinted.Out();
                result.Alpha = split.Out("A");

                SgNode bumpSample = g.Node("SampleTexture2DNode").Set("textureType", "Normal")
                    .In("Texture", p.BumpMap.Port).In("UV", uv.Out());
                SgNode scaled = g.Node("NormalStrengthNode").In("In", bumpSample.Out("RGBA")).In("Strength", p.BumpScale.Port);
                result.Normal = scaled.Out();
            }

            return result;
        }

        /// <summary>
        /// Coordenadas para el ruido del efecto en espacio objeto (metros del objeto, no UV): el trimsheet comparte la UV
        /// entre muros, cajas y árboles en tiras finas y un ruido por UV saldría estirado. (x + z, y): una proyección barata
        /// que no se estira en paredes ni en cilindros. Se crea en el grupo abierto.
        /// </summary>
        public static SgPort ObjectPlanarCoords(SgGraph g)
        {
            SgNode position = g.Node("PositionNode").Set("Space", "Object");
            SgNode split = g.Node("SplitNode").In("In", position.Out());
            SgNode across = g.Node("AddNode").In("A", split.Out("R")).In("B", split.Out("B"));
            SgNode coords = g.Node("CombineNode").In("R", across.Out()).In("G", split.Out("G"));
            return coords.Out("RG");
        }

        /// <summary>
        /// Conecta lo común de la salida: alfa del juego y umbral de recorte (sólo actúa si el material enciende
        /// <c>_AlphaClip</c>, como una copia de un material recortado de URP Lit).
        /// </summary>
        public static void ConnectAlpha(SgGraph g, Properties p, Sample s)
        {
            g.Fragment.Alpha(s.Alpha).AlphaClipThreshold(p.Cutoff.Port);
        }
    }
}
