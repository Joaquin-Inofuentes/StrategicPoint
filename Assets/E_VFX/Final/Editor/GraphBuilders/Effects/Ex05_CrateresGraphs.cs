// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafo de EX-05 (Cráteres del bombardeo): <c>Shaders/EX-05_Crater.shadergraph</c>, URP Lit transparente alfa
    /// para la malla <c>M_Crater</c> (disco de radio 1 con UV0 planar centrada en 0,5). Centro chamuscado, rayos de
    /// eyección por ruido sobre el ángulo de Polar Coordinates, relieve por Normal From Height, brasas que se enfrían
    /// (SGS_BordeIncandescente + SGS_RampaCalor) y borde exterior que se funde. Sin desplazamiento de vértices (el
    /// relieve grueso ya está en la malla). <c>_Calor</c>, <c>_Opacidad</c> y <c>_TinteSuperficie</c> los escribe la vista.
    /// </summary>
    public sealed class Ex05_CrateresGraphs : IEffectGraphBuilder
    {
        public const string CraterPath = "Shaders/EX-05_Crater.shadergraph";

        public string EffectCode => "EX-05";

        public void Build(IGraphBuildContext context)
        {
            SgReport report = BuildCrater(context);
            context.Log.Info("EX-05: " + report.AssetPath + " " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        private static SgReport BuildCrater(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(CraterPath,
                SgTarget.UrpLit(s => s.Transparent(SgBlend.Alpha).CastShadows(false).ReceiveShadows(true)));

            string fbm = context.SharedSubGraph("SGS_RuidoFBM");
            string glowEdge = context.SharedSubGraph("SGS_BordeIncandescente");
            string heatRamp = context.SharedSubGraph("SGS_RampaCalor");

            SgProperty earth, scorched, rayAmount, relief, rayDensity;
            SgProperty heat, opacity, surfaceTint;
            using (g.Category("Superficie"))
            {
                earth = g.Color("Color Tierra", "_ColorTierra", new Color(0.42f, 0.34f, 0.25f, 1f), false);
                scorched = g.Color("Color Chamuscado", "_ColorChamuscado", new Color(0.07f, 0.06f, 0.05f, 1f), false);
                rayAmount = g.Range("Intensidad Rayos", "_IntensidadRayos", 0.75f, 0f, 1f);
                relief = g.Range("Altura Relieve", "_AlturaRelieve", 0.6f, 0f, 2f);
                rayDensity = g.Float("Densidad Rayos", "_DensidadRayos", 9f);
            }

            using (g.Category("Dinámico (código)"))
            {
                heat = g.Range("Calor", "_Calor", 0f, 0f, 1f);
                opacity = g.Range("Opacidad", "_Opacidad", 1f, 0f, 1f);
                surfaceTint = g.Color("Tinte Superficie", "_TinteSuperficie", new Color(1f, 1f, 1f, 1f), false);
            }

            SgPort uv, radius, angle;
            using (g.Group("1 · Coordenadas polares"))
            {
                g.Sticky("Radio y ángulo del disco",
                    "Polar Coordinates sobre la UV0 planar de M_Crater (centro en 0,5): R es la distancia al centro (0 en el centro, 1 en el borde de la malla) y G el ángulo en vueltas (-0,5 a 0,5). Todo el cráter se dibuja con esas dos coordenadas.");
                SgNode uvNode = g.Node("UVNode");
                SgNode uvSplit = g.Node("SplitNode").In("In", uvNode.Out());
                uv = g.Node("CombineNode").In("R", uvSplit.Out("R")).In("G", uvSplit.Out("G")).Out("RG");
                SgNode polar = g.Node("PolarCoordinatesNode")
                    .In("UV", uv)
                    .In("Center", new Vector4(0.5f, 0.5f, 0f, 0f))
                    .In("Radial Scale", 1f)
                    .In("Length Scale", 1f);
                SgNode split = g.Node("SplitNode").In("In", polar.Out());
                radius = split.Out("R");
                angle = split.Out("G");
            }

            SgPort rays;
            using (g.Group("2 · Rayos de eyección"))
            {
                g.Sticky("Ruido sobre el ángulo, sin costura",
                    "El ángulo pasa a radianes y se toma su coseno y su seno: un círculo sin la costura de -0,5 a 0,5. Gradient Noise sobre ese círculo (escala Densidad Rayos) varía sólo con el ángulo, así que dibuja rayos radiales; se cortan con Smoothstep y se apagan hacia el borde.");
                SgNode radians = g.Node("MultiplyNode").In("A", angle).In("B", 6.2831853f);
                SgNode cosine = g.Node("CosineNode").In("In", radians.Out());
                SgNode sine = g.Node("SineNode").In("In", radians.Out());
                SgNode circle = g.Node("CombineNode").In("R", cosine.Out()).In("G", sine.Out());
                SgNode noise = g.Node("GradientNoiseNode").In("UV", circle.Out("RG")).In("Scale", rayDensity.Port);
                SgNode streak = g.Node("SmoothstepNode").In("Edge1", 0.45f).In("Edge2", 0.75f).In("In", noise.Out());
                SgNode start = g.Node("SmoothstepNode").In("Edge1", 0.2f).In("Edge2", 0.5f).In("In", radius);
                SgNode fadeOut = g.Node("SmoothstepNode").In("Edge1", 1f).In("Edge2", 0.6f).In("In", radius);
                SgNode band = g.Node("MultiplyNode").In("A", start.Out()).In("B", fadeOut.Out());
                SgNode shaped = g.Node("MultiplyNode").In("A", streak.Out()).In("B", band.Out());
                rays = g.Node("MultiplyNode").In("A", shaped.Out()).In("B", rayAmount.Port).Out();
            }

            SgPort baseColor;
            using (g.Group("3 · Centro chamuscado"))
            {
                g.Sticky("Tierra quemada en el centro",
                    "El centro (radio menor a 0,35, fundido hasta 0,7) es Color Chamuscado; afuera queda Color Tierra por el Tinte Superficie que pone la vista según el suelo. Maximum suma los rayos: la parte quemada es el centro o un rayo, lo que sea mayor.");
                SgNode center = g.Node("SmoothstepNode").In("Edge1", 0.7f).In("Edge2", 0.35f).In("In", radius);
                SgNode scorch = g.Node("MaximumNode").In("A", center.Out()).In("B", rays);
                SgNode tinted = g.Node("MultiplyNode").In("A", earth.Port).In("B", surfaceTint.Port);
                baseColor = g.Node("LerpNode").In("A", tinted.Out()).In("B", scorched.Port).In("T", scorch.Out()).Out();
            }

            using (g.Group("4 · Relieve fino"))
            {
                g.Sticky("Terrones por Normal From Height",
                    "La malla ya trae el anillo levantado; acá se suma detalle: SGS_RuidoFBM da terrones y los rayos un surco. Esa altura por Altura Relieve entra a Normal From Height (espacio tangente) y la luz rasante marca cada terrón.");
                SgPort clods = g.SubGraph(fbm, ("Coordenadas UV", uv), ("Escala", g.Constant(28f)), ("Persistencia", g.Constant(0.5f)));
                SgNode clodPart = g.Node("MultiplyNode").In("A", clods).In("B", 0.7f);
                SgNode rayPart = g.Node("MultiplyNode").In("A", rays).In("B", -0.3f);
                SgNode height = g.Node("AddNode").In("A", clodPart.Out()).In("B", rayPart.Out());
                SgNode scaled = g.Node("MultiplyNode").In("A", height.Out()).In("B", relief.Port);
                SgNode normal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", scaled.Out()).In("Strength", 0.05f);
                g.Fragment.NormalTS(normal.Out());
            }

            using (g.Group("5 · Brasas que se enfrían"))
            {
                g.Sticky("Grietas encendidas que se apagan",
                    "Mascara con signo = ruido x zona interior - (1 - Calor): con Calor 1 casi todo el interior sobrevive y SGS_BordeIncandescente enciende la banda junto a cada corte; al enfriarse el umbral sube y las brasas se achican hasta desaparecer. SGS_RampaCalor da el color (rojo a amarillo).");
                SgPort ember = g.SubGraph(fbm, ("Coordenadas UV", uv), ("Escala", g.Constant(14f)), ("Persistencia", g.Constant(0.55f)));
                SgNode zone = g.Node("SmoothstepNode").In("Edge1", 0.9f).In("Edge2", 0.5f).In("In", radius);
                SgNode inside = g.Node("MultiplyNode").In("A", ember).In("B", zone.Out());
                SgNode cold = g.Node("OneMinusNode").In("In", heat.Port);
                SgNode threshold = g.Node("MultiplyNode").In("A", cold.Out()).In("B", 0.9f);
                SgNode threshold2 = g.Node("AddNode").In("A", threshold.Out()).In("B", 0.12f);
                SgNode signed = g.Node("SubtractNode").In("A", inside.Out()).In("B", threshold2.Out());
                SgPort edge = g.SubGraph(glowEdge, ("Mascara", signed.Out()), ("Ancho", g.Constant(0.1f)));
                SgNode glow = g.Node("MultiplyNode").In("A", edge).In("B", heat.Port);
                SgPort color = g.SubGraph(heatRamp, ("Calor", glow.Out()), ("Intensidad", g.Constant(1.4f)));
                g.Fragment.Emission(color);
            }

            using (g.Group("6 · Superficie y borde"))
            {
                g.Sticky("Color, brillo y fundido del borde",
                    "Color base del grupo 3, poco brillo (tierra seca) y nada de metal. El borde exterior se funde (radio de 0,82 a 1) para que el disco no se note contra el piso; Opacidad la baja la vista al reciclar el cráter.");
                g.Fragment.BaseColor(baseColor);
                g.Fragment.Smoothness(g.Constant(0.12f));
                g.Fragment.Metallic(g.Constant(0f));
                SgNode edgeFade = g.Node("SmoothstepNode").In("Edge1", 1f).In("Edge2", 0.82f).In("In", radius);
                SgNode alpha = g.Node("MultiplyNode").In("A", edgeFade.Out()).In("B", opacity.Port);
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }
    }
}
