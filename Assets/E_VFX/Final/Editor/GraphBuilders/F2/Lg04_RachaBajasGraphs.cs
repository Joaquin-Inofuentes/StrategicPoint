// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-04 · Racha de bajas: <c>Shaders/LG-04_AuraRacha.shadergraph</c>, Fullscreen con mezcla aditiva y SIN lecturas
    /// de color (la feature "LG-04 Aura" no pide copia). Post proceso dinámico: rayos cálidos que corren hacia afuera en
    /// los bordes de la pantalla; el ancho y el brillo crecen con la racha, cada baja da un latido y la furia del juego
    /// tiñe y hace latir el borde. El centro queda limpio: el borde nunca empieza antes de radio 0,6 (el 40 % central de
    /// la pantalla llega a radio 0,57).
    /// <para>Los tres valores dinámicos son globals por cámara que escribe <c>Lg04_RachaBajasView</c>. Con los tres en 0
    /// el color y el alfa salen exactamente 0 y la imagen no cambia. Usa los subgrafos de WP-17 (<c>SGS_Polar</c>, que
    /// tiene que existir: lo genera <c>F2Forja</c> antes que <c>GenerateAll</c>) y el de ruido de Fase 1 no hace falta.</para>
    /// </summary>
    public sealed class Lg04_RachaBajasGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/LG-04_AuraRacha.shadergraph";

        /// <summary>El borde nunca empieza antes de este radio (centro libre).</summary>
        public const float MinInnerRadius = 0.6f;

        /// <summary>Ancho máximo del borde (1 - MinInnerRadius).</summary>
        public const float MaxBorderWidth = 1f - MinInnerRadius;

        public static readonly Color WarmColor = new Color(1f, 0.62f, 0.18f, 1f);
        public static readonly Color FuryColor = new Color(1f, 0.22f, 0.06f, 1f);

        public string EffectCode => "LG-04";

        public void Build(IGraphBuildContext context)
        {
            string polar = context.SharedSubGraph(F2SubGraphs.Polar);
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpFullscreen(SgFullscreenBlend.Additive));

            SgProperty colorCalido, colorFuria, anchoBorde, densidad, velocidad, contraste;
            using (g.Category("Superficie"))
            {
                colorCalido = g.Color("Color Racha", "_ColorRacha", WarmColor, false);
                colorFuria = g.Color("Color Furia", "_ColorFuria", FuryColor, false);
                anchoBorde = g.Range("Ancho Borde", "_AnchoBorde", 0.3f, 0.05f, MaxBorderWidth);
                densidad = g.Range("Densidad Rayos", "_DensidadRayos", 22f, 4f, 64f);
                contraste = g.Range("Contraste Rayos", "_ContrasteRayos", 3f, 1f, 8f);
            }

            using (g.Category("Animación"))
            {
                velocidad = g.Range("Velocidad Rayos", "_VelocidadRayos", 0.8f, 0f, 4f);
            }

            SgProperty intensidad, pulso, furia;
            using (g.Category("Dinámico (código)"))
            {
                intensidad = g.Global("Racha Intensidad", Lg04_RachaBajasViewConfig.DefaultIntensityGlobal, SgType.Float);
                pulso = g.Global("Racha Pulso", Lg04_RachaBajasViewConfig.DefaultPulseGlobal, SgType.Float);
                furia = g.Global("Racha Furia", Lg04_RachaBajasViewConfig.DefaultFuryGlobal, SgType.Float);
            }

            SgNode coords;
            using (g.Group("1 · Polares desde el centro"))
            {
                g.Sticky("SGS_Polar sobre la pantalla",
                    "Screen Position (0..1) entra a SGS_Polar con el centro en (0,5; 0,5): da el Radio (0 en el centro, 1 en el "
                    + "círculo inscripto, 1,41 en las esquinas) y el ángulo en radianes. Es la misma conversión de UV a ángulo y "
                    + "radio que usan LG-01 y LG-09; el aura vive sólo donde el radio es grande.");
                SgNode pantalla = g.Node("ScreenPositionNode");
                coords = g.SubGraphNode(polar,
                    ("Coordenadas UV", pantalla.Out()),
                    ("Centro", g.Constant(new Vector4(0.5f, 0.5f, 0f, 0f))),
                    ("Giro", g.Constant(0f)));
            }

            SgPort borde;
            using (g.Group("2 · Máscara del borde"))
            {
                g.Sticky("Ancho que crece con la racha y el latido",
                    "ancho = Minimum(Ancho Borde x (0,55 + 0,45 x Intensidad + 0,3 x Pulso), 0,4). El borde empieza en "
                    + "radio = 1 - ancho y llega entero en 1,15 (Smoothstep). Minimum no se vio en cursada: es el tope que deja "
                    + "el 40 % central sin tocar aunque la racha y el latido estén al máximo.");
                SgNode crece = g.Node("AddNode")
                    .In("A", g.Node("AddNode").In("A", 0.55f)
                        .In("B", g.Node("MultiplyNode").In("A", intensidad.Port).In("B", 0.45f).Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", pulso.Port).In("B", 0.3f).Out());
                SgNode ancho = g.Node("MinimumNode")
                    .In("A", g.Node("MultiplyNode").In("A", anchoBorde.Port).In("B", crece.Out()).Out())
                    .In("B", MaxBorderWidth);
                SgNode inicio = g.Node("SubtractNode").In("A", 1f).In("B", ancho.Out());
                borde = g.Node("SmoothstepNode")
                    .In("Edge1", inicio.Out())
                    .In("Edge2", 1.15f)
                    .In("In", coords.Out("Radio"))
                    .Out();
            }

            SgPort rayos;
            using (g.Group("3 · Rayos que corren hacia afuera"))
            {
                g.Sticky("Bandas de ruido en el ángulo",
                    "u = ángulo x Densidad Rayos / 2 pi; v = Radio x 3 - Tiempo x Velocidad Rayos. Gradient Noise en (u, v) "
                    + "da bandas radiales que avanzan hacia afuera con el tiempo. Un Sine del ángulo las parte en rayos "
                    + "finos y Power (Contraste Rayos) las afila. El valor final va de 0,3 a 1 para que el borde nunca quede "
                    + "con huecos negros.");
                SgNode tiempo = g.Node("TimeNode");
                SgNode u = g.Node("MultiplyNode")
                    .In("A", coords.Out("AnguloRadianes"))
                    .In("B", g.Node("MultiplyNode").In("A", densidad.Port).In("B", 0.15915494f).Out());
                SgNode v = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", coords.Out("Radio")).In("B", 3f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", velocidad.Port).Out());
                SgNode uv = g.Node("CombineNode").In("R", u.Out()).In("G", v.Out());
                SgNode ruido = g.Node("GradientNoiseNode").In("UV", uv.Out("RG")).In("Scale", 4f);
                SgNode seno = g.Node("SineNode")
                    .In("In", g.Node("MultiplyNode").In("A", coords.Out("AnguloRadianes")).In("B", densidad.Port).Out());
                SgNode finos = g.Node("SaturateNode")
                    .In("In", g.Node("AddNode")
                        .In("A", g.Node("MultiplyNode").In("A", seno.Out()).In("B", 0.5f).Out())
                        .In("B", ruido.Out()).Out());
                SgNode afilados = g.Node("PowerNode").In("A", finos.Out()).In("B", contraste.Port);
                rayos = g.Node("LerpNode").In("A", 0.3f).In("B", 1f).In("T", afilados.Out()).Out();
            }

            SgPort fuerza, color;
            using (g.Group("4 · Latido y furia"))
            {
                g.Sticky("Cuánto brilla y de qué color",
                    "fuerza = Saturate(Intensidad + Pulso x 0,6 + Furia x 0,5): con los tres globals en 0 vale 0 y la pasada "
                    + "no suma nada. El vaivén de la furia lo calcula la vista (frecuencia menor a 3 por segundo, más lenta con "
                    + "'reducir destellos'): el grafo sólo lo usa. El color va de Color Racha a Color Furia con Lerp por Furia.");
                SgNode suma = g.Node("AddNode")
                    .In("A", g.Node("AddNode").In("A", intensidad.Port)
                        .In("B", g.Node("MultiplyNode").In("A", pulso.Port).In("B", 0.6f).Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", furia.Port).In("B", 0.5f).Out());
                fuerza = g.Node("SaturateNode").In("In", suma.Out()).Out();
                color = g.Node("LerpNode")
                    .In("A", colorCalido.Port)
                    .In("B", colorFuria.Port)
                    .In("T", g.Node("SaturateNode").In("In", furia.Port).Out())
                    .Out();
            }

            using (g.Group("5 · Salida aditiva"))
            {
                g.Sticky("Suma de luz sobre la imagen",
                    "Mezcla aditiva de la feature: se suma Color x máscara, nunca se oscurece la escena. máscara = borde x rayos "
                    + "x fuerza x 0,85. El alfa repite la máscara (por si la mezcla usa el alfa como factor). Fuera del borde "
                    + "o con fuerza 0 todo vale 0: imagen idéntica a la neutra, que es lo que pide la aceptación.");
                SgNode mascara = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", borde).In("B", rayos).Out())
                    .In("B", g.Node("MultiplyNode").In("A", fuerza).In("B", 0.85f).Out());
                SgNode luz = g.Node("MultiplyNode").In("A", color).In("B", mascara.Out());
                g.Fragment.BaseColor(luz.Out());
                g.Fragment.Alpha(mascara.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("LG-04: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
