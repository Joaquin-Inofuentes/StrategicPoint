// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-TR-04 (ficha 8): <c>Shaders/SH-TR-04_CharcoSangre.shadergraph</c>, URP Decal que afecta color, normal y MAOS
    /// (suavidad). Checks del seed: V no, D sí (Crecimiento, Secado; Semilla la fija la vista), T sí (Polar Coordinates),
    /// X no (ni Dot, Cross, Normalize, Distance, Length, Reflection, Fresnel ni Rotate About Axis: tampoco en
    /// SGS_MascaraRadial), subgraphs sí (SGS_MascaraRadial para los lóbulos).
    /// </summary>
    public sealed class ShTr04_CharcoSangreGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-TR-04_CharcoSangre.shadergraph";

        /// <summary>Colores por defecto (lineales): charco fresco casi negro rojizo, seco marrón.</summary>
        public static readonly Color PoolFresh = new Color(0.28f, 0.010f, 0.012f, 1f);
        public static readonly Color PoolDry = new Color(0.12f, 0.045f, 0.025f, 1f);

        public string EffectCode => "SH-TR-04";

        public void Build(IGraphBuildContext context)
        {
            string radial = context.SharedSubGraph("SGS_MascaraRadial");
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpDecal(true, true, true, false));

            SgProperty fresca, seca;
            using (g.Category("Sangre"))
            {
                fresca = g.Color("Color Sangre Fresca", "_ColorSangreFresca", PoolFresh, false);
                seca = g.Color("Color Sangre Seca", "_ColorSangreSeca", PoolDry, false);
            }

            SgProperty irregularidad, suavidadBorde, alturaMenisco, opacidad, semilla;
            using (g.Category("Forma"))
            {
                irregularidad = g.Range("Irregularidad", "_Irregularidad", 0.35f, 0f, 1f);
                suavidadBorde = g.Range("Suavidad Borde", "_SuavidadBorde", 0.03f, 0.001f, 0.2f);
                alturaMenisco = g.Range("Altura Menisco", "_AlturaMenisco", 0.4f, 0f, 1f);
                opacidad = g.Range("Opacidad", "_Opacidad", 0.95f, 0f, 1f);
                semilla = g.Float("Semilla", "_Semilla", 0f);
            }

            SgProperty crecimiento, secado;
            using (g.Category("Dinámico (código)"))
            {
                crecimiento = g.Range("Crecimiento", "_Crecimiento", 0f, 0f, 1f);
                secado = g.Range("Secado", "_Secado", 0f, 0f, 1f);
            }

            SgNode radio, angulo, giro;
            using (g.Group("1 · Polares"))
            {
                g.Sticky("Radio y ángulo sobre el decal",
                    "Target Decal: la UV es la de la caja del DecalProjector (0..1 en su cara). Polar Coordinates centrado en "
                    + "(0,5; 0,5): X = radio (0 en el centro, 1 en el borde del cuadrado inscripto) e Y = ángulo de -0,5 a 0,5. "
                    + "Giro = ángulo + 0,5 (0..1) sirve para cerrar la costura del ruido.");
                SgNode uv = g.Node("UVNode");
                SgNode polar = g.Node("PolarCoordinatesNode")
                    .In("UV", uv.Out())
                    .In("Center", new Vector4(0.5f, 0.5f, 0f, 0f))
                    .In("Radial Scale", 1f)
                    .In("Length Scale", 1f);
                SgNode ps = g.Node("SplitNode").In("In", polar.Out());
                radio = ps;
                angulo = ps;
                giro = g.Node("AddNode").In("A", ps.Out("G")).In("B", 0.5f);
            }

            SgNode mascara, interior, activo;
            using (g.Group("2 · Borde irregular"))
            {
                g.Sticky("Borde que crece con lóbulos",
                    "Ruido del ángulo sin costura: Lerp(ruido(a + 1), ruido(a), a + 0,5) coincide en los dos extremos. Dos octavas "
                    + "(7 y 19). borde = Crecimiento x 0,92 x (1 - Irregularidad x ruido); máscara = 1 - Smoothstep(borde - "
                    + "Suavidad Borde, borde, radio). SGS_MascaraRadial suma lóbulos que asoman del borde (Maximum).");
                SgNode a = angulo;
                SgNode a1 = g.Node("AddNode").In("A", a.Out("G")).In("B", 1f);
                SgNode uvA = g.Node("CombineNode").In("R", a.Out("G")).In("G", semilla.Port);
                SgNode uvB = g.Node("CombineNode").In("R", a1.Out()).In("G", semilla.Port);
                SgNode n1a = g.Node("NoiseNode").In("UV", uvA.Out("RG")).In("Scale", 7f);
                SgNode n1b = g.Node("NoiseNode").In("UV", uvB.Out("RG")).In("Scale", 7f);
                SgNode n1 = g.Node("LerpNode").In("A", n1b.Out()).In("B", n1a.Out()).In("T", giro.Out());
                SgNode n2a = g.Node("NoiseNode").In("UV", uvA.Out("RG")).In("Scale", 19f);
                SgNode n2b = g.Node("NoiseNode").In("UV", uvB.Out("RG")).In("Scale", 19f);
                SgNode n2 = g.Node("LerpNode").In("A", n2b.Out()).In("B", n2a.Out()).In("T", giro.Out());
                SgNode w1 = g.Node("MultiplyNode").In("A", n1.Out()).In("B", 0.7f);
                SgNode w2 = g.Node("MultiplyNode").In("A", n2.Out()).In("B", 0.3f);
                SgNode ruido = g.Node("AddNode").In("A", w1.Out()).In("B", w2.Out());

                SgNode irr = g.Node("MultiplyNode").In("A", irregularidad.Port).In("B", ruido.Out());
                SgNode keep = g.Node("OneMinusNode").In("In", irr.Out());
                SgNode full = g.Node("MultiplyNode").In("A", crecimiento.Port).In("B", 0.92f);
                SgNode borde = g.Node("MultiplyNode").In("A", full.Out()).In("B", keep.Out());
                SgNode e1 = g.Node("SubtractNode").In("A", borde.Out()).In("B", suavidadBorde.Port);
                SgNode ss = g.Node("SmoothstepNode").In("Edge1", e1.Out()).In("Edge2", borde.Out()).In("In", radio.Out("R"));
                SgNode cuerpo = g.Node("OneMinusNode").In("In", ss.Out());
                interior = g.Node("SubtractNode").In("A", borde.Out()).In("B", radio.Out("R"));

                SgNode lobRadius = g.Node("MultiplyNode").In("A", crecimiento.Port).In("B", 0.8f);
                SgNode lobIrr = g.Node("MultiplyNode").In("A", irregularidad.Port).In("B", 0.8f);
                SgNode uvL = g.Node("UVNode");
                SgPort lobulos = g.SubGraph(radial,
                    ("Coordenadas UV", uvL.Out()),
                    ("Radio", lobRadius.Out()),
                    ("Suavidad", suavidadBorde.Port),
                    ("Irregularidad", lobIrr.Out()),
                    ("Frecuencia", g.Constant(23f)),
                    ("Desfase", semilla.Port));
                SgNode union = g.Node("MaximumNode").In("A", cuerpo.Out()).In("B", lobulos);
                activo = g.Node("StepNode").In("Edge", 0.001f).In("In", crecimiento.Port);
                mascara = g.Node("MultiplyNode").In("A", union.Out()).In("B", activo.Out());
            }

            SgNode relieve;
            using (g.Group("3 · Menisco"))
            {
                g.Sticky("Borde abultado del líquido",
                    "Normal From Height sobre el perfil de la máscara (x Altura Menisco): el borde del charco agarra luz como un "
                    + "líquido con tensión superficial. Seco, la altura baja al 35 % (se aplana). Salida en espacio tangente del "
                    + "decal.");
                SgNode flat = g.Node("LerpNode").In("A", 1f).In("B", 0.35f).In("T", secado.Port);
                SgNode h1 = g.Node("MultiplyNode").In("A", mascara.Out()).In("B", alturaMenisco.Port);
                SgNode height = g.Node("MultiplyNode").In("A", h1.Out()).In("B", flat.Out());
                relieve = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.03f);
            }

            SgNode color, suavidad;
            using (g.Group("4 · Color y secado"))
            {
                g.Sticky("Fresca, seca y aureola",
                    "Lerp de fresca a seca con Secado; la suavidad baja de 0,92 (espejo húmedo) a 0,25. Seco, una aureola más "
                    + "clara en el borde (1 - Smoothstep(0, 0,08, borde - radio)): la sangre del borde se seca primero y queda "
                    + "más marrón y opaca.");
                SgNode sangre = g.Node("LerpNode").In("A", fresca.Port).In("B", seca.Port).In("T", secado.Port);
                SgNode claro = g.Node("MultiplyNode").In("A", seca.Port).In("B", 1.8f);
                SgNode bandS = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.08f).In("In", interior.Out());
                SgNode band = g.Node("OneMinusNode").In("In", bandS.Out());
                SgNode h1 = g.Node("MultiplyNode").In("A", band.Out()).In("B", secado.Port);
                SgNode halo = g.Node("MultiplyNode").In("A", h1.Out()).In("B", 0.7f);
                color = g.Node("LerpNode").In("A", sangre.Out()).In("B", claro.Out()).In("T", halo.Out());
                suavidad = g.Node("LerpNode").In("A", 0.92f).In("B", 0.25f).In("T", secado.Port);
            }

            SgNode alfa;
            using (g.Group("5 · Alfa"))
            {
                g.Sticky("Máscara por Opacidad",
                    "El alfa del decal es máscara x Opacidad y recorta color, normal y MAOS por igual. Con Crecimiento 0 la máscara "
                    + "es 0 (Step), así el piso queda idéntico. El fundido final lo hace la vista con el fadeFactor del proyector.");
                alfa = g.Node("MultiplyNode").In("A", mascara.Out()).In("B", opacidad.Port);
            }

            g.Fragment.BaseColor(color.Out())
                .Alpha(alfa.Out())
                .NormalTS(relieve.Out())
                .Set("NormalAlpha", alfa.Out())
                .Smoothness(suavidad.Out())
                .Set("MAOSAlpha", alfa.Out());

            SgReport report = g.Save();
            context.Log.Info("SH-TR-04: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
