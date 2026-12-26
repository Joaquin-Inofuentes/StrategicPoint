// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-01 · Degradación de destruibles: <c>Shaders/SH-OP-01_Degradacion.shadergraph</c>. URP Lit opaco, alpha
    /// clip y dos caras. Seis grupos: campo de daño (integridad + ruido + 4 impactos), grietas, capas (revoque, interior,
    /// quemado), pérdida de material (recorte), relieve y vértices (abolladura hacia adentro en cada impacto).
    /// Checks del seed: vértices sí (Vertex.Position conectado), dinámico sí (Integridad, Quemado, Impacto 0..3),
    /// trigonometría NO (ningún Sine/Cosine/Tangent/Arctangent2/Polar Coordinates en este grafo), vectores sí (Distance),
    /// subgraphs sí (SGS_RuidoFBM y SGS_GrietasVoronoi).
    /// </summary>
    public sealed class ShOp01_DegradacionGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-OP-01_Degradacion.shadergraph";

        public static readonly Color DefaultBaseColor = new Color(0.60f, 0.58f, 0.54f, 1f);
        public static readonly Color DefaultInteriorColor = new Color(0.46f, 0.30f, 0.22f, 1f);
        public static readonly Color DefaultBurnColor = new Color(0.07f, 0.06f, 0.055f, 1f);

        public string EffectCode => "SH-OP-01";

        public void Build(IGraphBuildContext context)
        {
            string fbmPath = context.SharedSubGraph("SGS_RuidoFBM");
            string cracksPath = context.SharedSubGraph("SGS_GrietasVoronoi");

            SgGraph g = context.ShaderGraph(GraphPath,
                SgTarget.UrpLit(s => s.Opaque().AlphaClip(true).TwoSided(true).CastShadows(true)));

            SgProperty baseColor, interiorColor, burnColor, noiseScale, crackDensity, dentDepth, materialLoss;
            using (g.Category("Superficie"))
            {
                baseColor = g.Color("Color Base", "_ColorBase", DefaultBaseColor, false);
                interiorColor = g.Color("Color Interior", "_ColorInterior", DefaultInteriorColor, false);
                burnColor = g.Color("Color Quemado", "_ColorQuemado", DefaultBurnColor, false);
                noiseScale = g.Range("Escala Ruido", "_EscalaRuido", 6f, 1f, 20f);
                crackDensity = g.Range("Densidad Grietas", "_DensidadGrietas", 12f, 1f, 30f);
                dentDepth = g.Range("Profundidad Abolladura", "_ProfundidadAbolladura", 0.08f, 0f, 0.3f);
                materialLoss = g.Range("Perdida Material", "_PerdidaMaterial", 1f, 0f, 1f);
            }

            SgProperty integrity, burn, impact0, impact1, impact2, impact3;
            using (g.Category("Dinámico (código)"))
            {
                integrity = g.Range("Integridad", "_Integridad", 1f, 0f, 1f);
                burn = g.Range("Quemado", "_Quemado", 0f, 0f, 1f);
                impact0 = g.Vector("Impacto 0", "_Impacto0", Vector4.zero);
                impact1 = g.Vector("Impacto 1", "_Impacto1", Vector4.zero);
                impact2 = g.Vector("Impacto 2", "_Impacto2", Vector4.zero);
                impact3 = g.Vector("Impacto 3", "_Impacto3", Vector4.zero);
            }

            SgPort fbm, damage, f0, f1, f2, f3;
            using (g.Group("1 · Campo de daño"))
            {
                g.Sticky("Daño = integridad + ruido + impactos",
                    "daño = saturate((1 - Integridad) x 0,8 + (ruido FBM - 0,5) x 0,9 + impacto x (0,3 + ruido x 0,5)). " +
                    "El ruido sólo pesa si ya hay daño (así el muro intacto queda idéntico al base). Cada impacto es " +
                    "saturate((radio - Distance(posición objeto, centro)) / radio) suavizado con Smoothstep; Distance y " +
                    "Maximum no se vieron en cursada: Maximum se queda con el impacto más fuerte de los cuatro.");
                SgNode uv = g.Node("UVNode");
                fbm = g.SubGraph(fbmPath, ("Coordenadas UV", uv.Out()), ("Escala", noiseScale.Port));

                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                f0 = Falloff(g, position.Out(), impact0);
                f1 = Falloff(g, position.Out(), impact1);
                f2 = Falloff(g, position.Out(), impact2);
                f3 = Falloff(g, position.Out(), impact3);
                SgNode maxA = g.Node("MaximumNode").In("A", f0).In("B", f1);
                SgNode maxB = g.Node("MaximumNode").In("A", f2).In("B", f3);
                SgNode impactMax = g.Node("MaximumNode").In("A", maxA.Out()).In("B", maxB.Out());

                SgNode lost = g.Node("OneMinusNode").In("In", integrity.Port);
                SgNode gate = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", lost.Out()).In("B", 4f).Out());
                SgNode centered = g.Node("SubtractNode").In("A", fbm).In("B", 0.5f);
                SgNode noiseAmount = g.Node("MultiplyNode").In("A", centered.Out()).In("B", 0.9f);
                SgNode noiseTerm = g.Node("MultiplyNode").In("A", noiseAmount.Out()).In("B", gate.Out());
                SgNode baseTerm = g.Node("MultiplyNode").In("A", lost.Out()).In("B", 0.8f);
                SgNode irregular = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", fbm).In("B", 0.5f).Out()).In("B", 0.3f);
                SgNode impactTerm = g.Node("MultiplyNode").In("A", impactMax.Out()).In("B", irregular.Out());
                SgNode sumA = g.Node("AddNode").In("A", baseTerm.Out()).In("B", noiseTerm.Out());
                SgNode sumB = g.Node("AddNode").In("A", sumA.Out()).In("B", impactTerm.Out());
                damage = g.Node("SaturateNode").In("In", sumB.Out()).Out();
            }

            SgPort crackMask;
            using (g.Group("2 · Grietas"))
            {
                g.Sticky("Grietas que crecen con el daño",
                    "SGS_GrietasVoronoi dibuja los bordes de celdas Voronoi (líneas de grieta de 1 o 0). Se multiplican por " +
                    "Smoothstep(0,08; 0,45; daño): aparecen apenas hay daño, se completan a medio daño y siguen la forma " +
                    "irregular del campo, así no se ven como una grilla pareja de baldosas.");
                SgNode uv = g.Node("UVNode");
                SgPort cracks = g.SubGraph(cracksPath, ("Coordenadas UV", uv.Out()), ("Densidad", crackDensity.Port),
                    ("Ancho", g.Constant(0.01f)));
                SgNode grow = g.Node("SmoothstepNode").In("Edge1", 0.08f).In("Edge2", 0.45f).In("In", damage);
                crackMask = g.Node("MultiplyNode").In("A", cracks).In("B", grow.Out()).Out();
            }

            SgPort exposed, burnMask;
            using (g.Group("3 · Capas"))
            {
                g.Sticky("Revoque, interior y quemado",
                    "Tres capas por Lerp: el revoque (Color Base) deja ver el interior (Color Interior) donde el daño pasa " +
                    "de 0,42 a 0,6; el quemado oscurece con saturate(Quemado x 2 - ruido), así el hollín avanza en manchas; " +
                    "por último las grietas oscurecen el color un 85 %.");
                exposed = g.Node("SmoothstepNode").In("Edge1", 0.42f).In("Edge2", 0.6f).In("In", damage).Out();
                SgNode layered = g.Node("LerpNode").In("A", baseColor.Port).In("B", interiorColor.Port).In("T", exposed);
                SgNode burnRaw = g.Node("SubtractNode").In("A", g.Node("MultiplyNode").In("A", burn.Port).In("B", 2f).Out()).In("B", fbm);
                burnMask = g.Node("SaturateNode").In("In", burnRaw.Out()).Out();
                SgNode burnt = g.Node("LerpNode").In("A", layered.Out()).In("B", burnColor.Port).In("T", burnMask);
                SgNode darken = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", crackMask).In("B", 0.85f).Out());
                SgNode color = g.Node("MultiplyNode").In("A", burnt.Out()).In("B", darken.Out());
                g.Fragment.BaseColor(color.Out()).Metallic(g.Constant(0f));
            }

            using (g.Group("4 · Pérdida de material"))
            {
                g.Sticky("Recorte por alpha clip",
                    "alfa = 1 - Smoothstep(0,82; 0,95; daño) x Perdida Material, con umbral de recorte 0,5: donde el daño " +
                    "casi llega a 1 el muro desaparece y se ve lo que hay detrás. El shader es de dos caras para que el " +
                    "borde del hueco no muestre el muro por dentro vacío.");
                SgNode hole = g.Node("SmoothstepNode").In("Edge1", 0.82f).In("Edge2", 0.95f).In("In", damage);
                SgNode loss = g.Node("MultiplyNode").In("A", hole.Out()).In("B", materialLoss.Port);
                SgNode alpha = g.Node("OneMinusNode").In("In", loss.Out());
                g.Fragment.Alpha(alpha.Out()).AlphaClipThreshold(g.Constant(0.5f));
            }

            using (g.Group("5 · Relieve"))
            {
                g.Sticky("Normal desde la altura del daño",
                    "Altura = (1 - grietas) - interior x 0,4: Normal From Height la convierte en normal de espacio tangente, " +
                    "así las grietas se hunden y el revoque roto tiene borde. Lo expuesto y lo quemado pierden suavidad " +
                    "(de 0,28 a 0,06) para que se lean ásperos con la luz.");
                SgNode height = g.Node("SubtractNode")
                    .In("A", g.Node("OneMinusNode").In("In", crackMask).Out())
                    .In("B", g.Node("MultiplyNode").In("A", exposed).In("B", 0.4f).Out());
                SgNode normal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.03f);
                SgNode rough = g.Node("SaturateNode").In("In", g.Node("AddNode").In("A", exposed).In("B", burnMask).Out());
                SgNode smooth = g.Node("LerpNode").In("A", 0.28f).In("B", 0.06f).In("T", rough.Out());
                g.Fragment.NormalTS(normal.Out()).Smoothness(smooth.Out());
            }

            using (g.Group("6 · Vértices"))
            {
                g.Sticky("Abolladura en cada impacto",
                    "Posición = Posición - Normal x Profundidad Abolladura x (suma de las caídas de los 4 impactos): el muro " +
                    "se hunde hacia adentro alrededor de cada golpe. Es desplazamiento real de vértices; la malla del panel " +
                    "tiene 32 x 24 divisiones para que la abolladura se vea redonda.");
                SgNode sumA = g.Node("AddNode").In("A", f0).In("B", f1);
                SgNode sumB = g.Node("AddNode").In("A", f2).In("B", f3);
                SgNode total = g.Node("AddNode").In("A", sumA.Out()).In("B", sumB.Out());
                SgNode depth = g.Node("MultiplyNode").In("A", dentDepth.Port).In("B", total.Out());
                SgNode normal = g.Node("NormalVectorNode").Set("Space", "Object");
                SgNode offset = g.Node("MultiplyNode").In("A", normal.Out()).In("B", depth.Out());
                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                SgNode displaced = g.Node("SubtractNode").In("A", position.Out()).In("B", offset.Out());
                g.Vertex.Position(displaced.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("SH-OP-01: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        /// <summary>
        /// Caída de un impacto: Smoothstep(0, 1, saturate((w - Distance(pos, xyz)) / max(w, 0,001))). Con w = 0 (lugar
        /// vacío) da 0 en todos lados, también sobre el origen del objeto.
        /// </summary>
        private static SgPort Falloff(SgGraph g, SgPort position, SgProperty impact)
        {
            SgNode split = g.Node("SplitNode").In("In", impact.Port);
            SgNode center = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", split.Out("B"));
            SgNode distance = g.Node("DistanceNode").In("A", position).In("B", center.Out("RGB"));
            SgNode inside = g.Node("SubtractNode").In("A", split.Out("A")).In("B", distance.Out());
            SgNode safeRadius = g.Node("MaximumNode").In("A", split.Out("A")).In("B", 0.001f);
            SgNode ratio = g.Node("SaturateNode").In("In", g.Node("DivideNode").In("A", inside.Out()).In("B", safeRadius.Out()).Out());
            return g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 1f).In("In", ratio.Out()).Out();
        }
    }
}
