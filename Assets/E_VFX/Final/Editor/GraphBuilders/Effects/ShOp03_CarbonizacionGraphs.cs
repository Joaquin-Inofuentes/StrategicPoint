// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-03 · Quemado y carbonización: <c>Shaders/SH-OP-03_Carbonizacion.shadergraph</c>. URP Lit opaco. Cuatro
    /// grupos: frente (distancia al origen + ruido), borde incandescente (SGS_BordeIncandescente → SGS_RampaCalor x
    /// SGS_Parpadeo x Calor), carbón y brasas (tostado, carbón, grietas con brasa que late con un seno) y superficie.
    /// Checks del seed: vértices NO, dinámico sí (Quemado, Calor, Origen Quemado), trigonometría sí (Sine en el grupo 3,
    /// a nivel del grafo), vectores sí (Distance), subgraphs sí (5 SGS_*).
    /// </summary>
    public sealed class ShOp03_CarbonizacionGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-OP-03_Carbonizacion.shadergraph";

        public static readonly Color DefaultBaseColor = new Color(0.56f, 0.40f, 0.25f, 1f);
        public static readonly Color DefaultToastColor = new Color(0.33f, 0.19f, 0.09f, 1f);
        public static readonly Color DefaultCharcoalColor = new Color(0.035f, 0.03f, 0.028f, 1f);
        /// <summary>Rojo anaranjado EN RANGO (LECCIONES L2: sin bloom, un HDR alto se recorta a amarillo-blanco).</summary>
        public static readonly Color DefaultEmberColor = new Color(1f, 0.3f, 0.05f, 1f);

        public string EffectCode => "SH-OP-03";

        public void Build(IGraphBuildContext context)
        {
            string fbmPath = context.SharedSubGraph("SGS_RuidoFBM");
            string edgePath = context.SharedSubGraph("SGS_BordeIncandescente");
            string rampPath = context.SharedSubGraph("SGS_RampaCalor");
            string flickerPath = context.SharedSubGraph("SGS_Parpadeo");
            string cracksPath = context.SharedSubGraph("SGS_GrietasVoronoi");

            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s.Opaque().CastShadows(true)));

            SgProperty baseColor, toastColor, charcoalColor, emberColor, maxRadius, frontWidth, irregularity, crackDensity;
            using (g.Category("Superficie"))
            {
                baseColor = g.Color("Color Base", "_ColorBase", DefaultBaseColor, false);
                toastColor = g.Color("Color Tostado", "_ColorTostado", DefaultToastColor, false);
                charcoalColor = g.Color("Color Carbon", "_ColorCarbon", DefaultCharcoalColor, false);
                emberColor = g.Color("Color Brasa", "_ColorBrasa", DefaultEmberColor, true);
                maxRadius = g.Float("Radio Maximo", "_RadioMaximo", 3f);
                frontWidth = g.Range("Ancho Frente", "_AnchoFrente", 0.25f, 0.01f, 1f);
                irregularity = g.Range("Irregularidad", "_Irregularidad", 0.4f, 0f, 1f);
                crackDensity = g.Range("Densidad Grietas", "_DensidadGrietas", 14f, 1f, 30f);
            }

            SgProperty burn, heat, origin;
            using (g.Category("Dinámico (código)"))
            {
                burn = g.Range("Quemado", "_Quemado", 0f, 0f, 1f);
                heat = g.Range("Calor", "_Calor", 0f, 0f, 1f);
                origin = g.Vector("Origen Quemado", "_OrigenQuemado", Vector4.zero);
            }

            SgPort distance, noisyDistance, front, burnt, signedFront, fbm;
            using (g.Group("1 · Frente"))
            {
                g.Sticky("Frente de quemado por distancia",
                    "d = Distance(posición objeto, Origen Quemado); frente = Quemado x Radio Maximo; quemado = 1 - " +
                    "Smoothstep(frente - Ancho Frente, frente, d + ruido FBM x Irregularidad). Distance no se vio en " +
                    "cursada: mide cuánto falta para que el fuego llegue a cada punto; el ruido rompe el círculo perfecto.");
                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                SgNode split = g.Node("SplitNode").In("In", origin.Port);
                SgNode center = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", split.Out("B"));
                distance = g.Node("DistanceNode").In("A", position.Out()).In("B", center.Out("RGB")).Out();
                SgNode uv = g.Node("UVNode");
                fbm = g.SubGraph(fbmPath, ("Coordenadas UV", uv.Out()), ("Escala", g.Constant(5f)));
                SgNode wobble = g.Node("MultiplyNode").In("A", fbm).In("B", irregularity.Port);
                noisyDistance = g.Node("AddNode").In("A", distance).In("B", wobble.Out()).Out();
                front = g.Node("MultiplyNode").In("A", burn.Port).In("B", maxRadius.Port).Out();
                SgNode inner = g.Node("SubtractNode").In("A", front).In("B", frontWidth.Port);
                SgNode edge = g.Node("SmoothstepNode").In("Edge1", inner.Out()).In("Edge2", front).In("In", noisyDistance);
                burnt = g.Node("OneMinusNode").In("In", edge.Out()).Out();
                signedFront = g.Node("SubtractNode").In("A", front).In("B", noisyDistance).Out();
            }

            SgPort edgeEmission;
            using (g.Group("2 · Borde incandescente"))
            {
                g.Sticky("Banda de brasa detrás del frente",
                    "SGS_BordeIncandescente recibe frente - d (positivo = ya quemado) y devuelve una banda justo detrás del " +
                    "frente. Esa banda x Calor x 0,7 entra a SGS_RampaCalor (intensidad 2,2): el 0,7 frena la rampa en naranja " +
                    "porque sin bloom el blanco HDR se recorta y la banda se veía como papel blanco. SGS_Parpadeo la hace " +
                    "titilar. Con Calor 0 la emisión es exactamente 0.");
                SgNode bandWidth = g.Node("MultiplyNode").In("A", frontWidth.Port).In("B", 0.6f);
                SgNode band = g.SubGraphNode(edgePath, ("Mascara", signedFront), ("Ancho", bandWidth.Out()));
                SgNode bandHeat = g.Node("MultiplyNode").In("A", band.Out("Borde")).In("B", heat.Port);
                SgNode rampInput = g.Node("MultiplyNode").In("A", bandHeat.Out()).In("B", 0.7f);
                SgPort color = g.SubGraph(rampPath, ("Calor", rampInput.Out()), ("Intensidad", g.Constant(2.2f)));
                SgPort flicker = g.SubGraph(flickerPath, ("Velocidad", g.Constant(7f)), ("Intensidad", g.Constant(0.35f)));
                edgeEmission = g.Node("MultiplyNode").In("A", color).In("B", flicker).Out();
            }

            SgPort cracksInBurnt;
            using (g.Group("3 · Carbón y brasas"))
            {
                g.Sticky("Tostado, carbón y grietas que laten",
                    "Dos Lerp: base → tostado (un halo apenas delante del frente) → carbón (lo quemado). En lo quemado, " +
                    "SGS_GrietasVoronoi marca grietas negras; brillan sólo en manchas (Smoothstep(0,4; 0,65; ruido)): Color " +
                    "Brasa x grieta x mancha x Calor x (0,6 + 0,4 x Sine(d x 9 - Tiempo x 3)). Sine no se vio en cursada: " +
                    "hace que la brasa 'respire' en ondas desde el origen.");
                SgNode toastGate = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", burn.Port).In("B", 10f).Out());
                SgNode toastEnd = g.Node("AddNode").In("A", front).In("B", g.Node("MultiplyNode").In("A", frontWidth.Port).In("B", 2f).Out());
                SgNode toastEdge = g.Node("SmoothstepNode").In("Edge1", front).In("Edge2", toastEnd.Out()).In("In", noisyDistance);
                SgNode toast = g.Node("MultiplyNode").In("A", g.Node("OneMinusNode").In("In", toastEdge.Out()).Out()).In("B", toastGate.Out());
                SgNode toasted = g.Node("LerpNode").In("A", baseColor.Port).In("B", toastColor.Port).In("T", toast.Out());
                SgNode charred = g.Node("LerpNode").In("A", toasted.Out()).In("B", charcoalColor.Port).In("T", burnt);

                SgNode uv = g.Node("UVNode");
                SgPort cracks = g.SubGraph(cracksPath, ("Coordenadas UV", uv.Out()), ("Densidad", crackDensity.Port),
                    ("Ancho", g.Constant(0.005f)));
                cracksInBurnt = g.Node("MultiplyNode").In("A", cracks).In("B", burnt).Out();
                SgNode time = g.Node("TimeNode");
                SgNode phase = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", distance).In("B", 9f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", 3f).Out());
                SgNode wave = g.Node("SineNode").In("In", phase.Out());
                SgNode patches = g.Node("SmoothstepNode").In("Edge1", 0.4f).In("Edge2", 0.65f).In("In", fbm);
                SgNode pulse = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", wave.Out()).In("B", 0.4f).Out()).In("B", 0.6f);
                SgNode glow = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode")
                        .In("A", g.Node("MultiplyNode").In("A", cracksInBurnt).In("B", patches.Out()).Out())
                        .In("B", heat.Port).Out())
                    .In("B", pulse.Out());
                SgNode ember = g.Node("MultiplyNode").In("A", emberColor.Port).In("B", glow.Out());
                SgNode emission = g.Node("AddNode").In("A", edgeEmission).In("B", ember.Out());
                SgNode darken = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", cracksInBurnt).In("B", 0.7f).Out());
                SgNode color = g.Node("MultiplyNode").In("A", charred.Out()).In("B", darken.Out());
                g.Fragment.BaseColor(color.Out()).Emission(emission.Out());
            }

            using (g.Group("4 · Superficie"))
            {
                g.Sticky("Carbón áspero con relieve",
                    "Lo quemado pierde suavidad (de 0,35 a 0,04) y gana relieve: Normal From Height de (quemado x 0,2 - " +
                    "grietas x 0,5) hunde las grietas del carbón. Metálico 0 fijo: madera y carbón no reflejan como metal.");
                SgNode smooth = g.Node("LerpNode").In("A", 0.35f).In("B", 0.04f).In("T", burnt);
                SgNode height = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", burnt).In("B", 0.2f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", cracksInBurnt).In("B", 0.5f).Out());
                SgNode normal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.02f);
                g.Fragment.Smoothness(smooth.Out()).NormalTS(normal.Out()).Metallic(g.Constant(0f));
            }

            SgReport report = g.Save();
            context.Log.Info("SH-OP-03: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
