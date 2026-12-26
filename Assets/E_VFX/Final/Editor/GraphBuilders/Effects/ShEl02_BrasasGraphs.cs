// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-EL-02 · Brasas y escombros calientes: <c>Shaders/SH-EL-02_Brasas.shadergraph</c>. URP Lit opaco CON soporte de
    /// VFX Graph: también lo usa la salida de malla de PS-02 (agente A4), que fija <c>_ColorBase</c> y <c>_Calor</c> desde
    /// el VFX. Tres grupos: distribución del calor (grietas + ruido que se retiran a las grietas al enfriar), color
    /// (rampa de cuerpo negro x parpadeo x pulso por celda con un seno) y superficie. Checks del seed: vértices NO,
    /// dinámico sí (Calor), trigonometría sí (Sine en el grupo 2, a nivel del grafo), vectores NO (ningún
    /// Distance/Dot/Normalize/Length en el grafo), subgraphs sí (SGS_GrietasVoronoi, SGS_RuidoFBM, SGS_UVMundoXZ,
    /// SGS_RampaCalor, SGS_Parpadeo).
    /// </summary>
    public sealed class ShEl02_BrasasGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-EL-02_Brasas.shadergraph";

        /// <summary>Hormigón gris (el mismo valor que PS-02 usa por defecto para ColorEscombro).</summary>
        public static readonly Color DefaultBaseColor = new Color(0.56f, 0.55f, 0.52f, 1f);

        public const float DefaultEmissionIntensity = 6f;
        public const float DefaultCrackDensity = 10f;
        public const float DefaultFlickerSpeed = 3f;

        /// <summary>
        /// Tope de la entrada de la rampa (LECCIONES L2: el showcase no tiene bloom ni tonemapping y el tramo blanco de
        /// SGS_RampaCalor se recorta a blanco puro). Con Calor x máscara x 0,7 la rampa se queda en rojo → naranja: el
        /// área roja crece con el calor y decrece al enfriar (aceptación (c) de la ficha).
        /// </summary>
        public const float RampLimit = 0.7f;

        public string EffectCode => "SH-EL-02";

        public void Build(IGraphBuildContext context)
        {
            string cracksPath = context.SharedSubGraph("SGS_GrietasVoronoi");
            string fbmPath = context.SharedSubGraph("SGS_RuidoFBM");
            string worldUvPath = context.SharedSubGraph("SGS_UVMundoXZ");
            string rampPath = context.SharedSubGraph("SGS_RampaCalor");
            string flickerPath = context.SharedSubGraph("SGS_Parpadeo");

            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s.Opaque().CastShadows(true).SupportVfxGraph(true)));

            SgProperty baseColor, emissionIntensity, crackDensity, flickerSpeed;
            using (g.Category("Superficie"))
            {
                baseColor = g.Color("Color Base", "_ColorBase", DefaultBaseColor, false);
                emissionIntensity = g.Range("Intensidad Emision", "_IntensidadEmision", DefaultEmissionIntensity, 0f, 20f);
                crackDensity = g.Range("Densidad Grietas", "_DensidadGrietas", DefaultCrackDensity, 1f, 30f);
                flickerSpeed = g.Range("Velocidad Parpadeo", "_VelocidadParpadeo", DefaultFlickerSpeed, 0f, 10f);
            }

            SgProperty heat;
            using (g.Category("Dinámico (código)"))
            {
                heat = g.Range("Calor", "_Calor", 0f, 0f, 1f);
            }

            SgPort cracks, cells, noise, mask;
            using (g.Group("1 · Distribución del calor"))
            {
                g.Sticky("El calor se retira a las grietas",
                    "máscara = Saturate(grietas x 1,5 + ruido FBM - (1 - Calor)). Con Calor 1 brilla casi todo el trozo; al " +
                    "enfriar se resta más y sólo quedan las grietas (que suman 1,5). Las grietas usan la UV de la malla; el " +
                    "ruido suma la UV de mundo (SGS_UVMundoXZ) para que cada trozo de la pila brille distinto.");
                SgNode uv = g.Node("UVNode");
                SgNode crackNode = g.SubGraphNode(cracksPath, ("Coordenadas UV", uv.Out()), ("Densidad", crackDensity.Port),
                    ("Ancho", g.Constant(0.012f)));   // ~8 mm en los trozos x 2,2: se lee a 7 m (LECCIONES L3)
                cracks = crackNode.Out("Grietas");
                cells = crackNode.Out("Celdas");
                SgPort worldUv = g.SubGraph(worldUvPath, ("Escala", g.Constant(1.5f)));
                SgNode noiseUv = g.Node("AddNode").In("A", g.Node("UVNode").Out()).In("B", worldUv);
                noise = g.SubGraph(fbmPath, ("Coordenadas UV", noiseUv.Out()), ("Escala", g.Constant(4f)), ("Persistencia", g.Constant(0.5f)));
                SgNode crackHeat = g.Node("MultiplyNode").In("A", cracks).In("B", 1.5f);
                SgNode sum = g.Node("AddNode").In("A", crackHeat.Out()).In("B", noise);
                SgNode cold = g.Node("OneMinusNode").In("In", heat.Port);
                SgNode shifted = g.Node("SubtractNode").In("A", sum.Out()).In("B", cold.Out());
                mask = g.Node("SaturateNode").In("In", shifted.Out()).Out();
            }

            using (g.Group("2 · Color"))
            {
                g.Sticky("Cuerpo negro que titila y respira",
                    "SGS_RampaCalor(Calor x máscara x 0,7, Intensidad Emision) da negro → rojo → naranja; el 0,7 la frena antes " +
                    "del tramo blanco (sin bloom, el blanco HDR se recorta y se pierde el color). SGS_Parpadeo (semilla = celda " +
                    "de Voronoi) titila cada celda a su ritmo y un seno la hace respirar: 0,85 + 0,15 x Sine(Tiempo x " +
                    "Velocidad Parpadeo x 0,6 + celda x 6,28). Sine no se vio en cursada: es la oscilación suave.");
                SgNode heatMask = g.Node("MultiplyNode").In("A", heat.Port).In("B", mask);
                SgNode rampInput = g.Node("MultiplyNode").In("A", heatMask.Out()).In("B", RampLimit);
                SgPort hot = g.SubGraph(rampPath, ("Calor", rampInput.Out()), ("Intensidad", emissionIntensity.Port));
                SgNode seed = g.Node("MultiplyNode").In("A", cells).In("B", 17f);
                SgPort flicker = g.SubGraph(flickerPath, ("Velocidad", flickerSpeed.Port), ("Semilla", seed.Out()),
                    ("Intensidad", g.Constant(0.3f)));
                SgNode time = g.Node("TimeNode");
                SgNode phase = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", time.Out("Time")).In("B",
                        g.Node("MultiplyNode").In("A", flickerSpeed.Port).In("B", 0.6f).Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", cells).In("B", 6.28f).Out());
                SgNode wave = g.Node("SineNode").In("In", phase.Out());
                SgNode breath = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", wave.Out()).In("B", 0.15f).Out()).In("B", 0.85f);
                SgNode glow = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", hot).In("B", flicker).Out()).In("B", breath.Out());
                g.Fragment.Emission(glow.Out());
            }

            using (g.Group("3 · Superficie"))
            {
                g.Sticky("Hormigón chamuscado y rugoso",
                    "Albedo = Color Base x (1 - grietas x 0,6) x (0,55 + ruido x 0,45): grietas oscuras y manchas de hollín. " +
                    "Lo que brilla se oscurece: x (1 - 0,85 x Saturate(Calor x máscara x 2)), así domina la emisión y el rojo " +
                    "no se lava con el gris. Normal From Height de (ruido x 0,3 - grietas x 0,5) da la rugosidad y hunde las " +
                    "grietas. Suavidad baja (0,12) y metálico 0: superficie mate.");
                SgNode crackDark = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", cracks).In("B", 0.6f).Out());
                SgNode soot = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", noise).In("B", 0.45f).Out()).In("B", 0.55f);
                SgNode glowing = g.Node("SaturateNode").In("In",
                    g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", heat.Port).In("B", mask).Out()).In("B", 2f).Out());
                SgNode charred = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", glowing.Out()).In("B", 0.85f).Out());
                SgNode albedo = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", baseColor.Port).In("B", crackDark.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", soot.Out()).In("B", charred.Out()).Out());
                SgNode height = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", noise).In("B", 0.3f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", cracks).In("B", 0.5f).Out());
                SgNode normal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.02f);
                g.Fragment.BaseColor(albedo.Out()).NormalTS(normal.Out()).Smoothness(g.Constant(0.12f)).Metallic(g.Constant(0f));
            }

            SgReport report = g.Save();
            context.Log.Info("SH-EL-02: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores, VFX "
                + (report.SupportsVfx ? "sí" : "NO") + ".");
        }
    }
}
