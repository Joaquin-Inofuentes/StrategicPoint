// VFXFinal · WP-25b · contrato v2-SP
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects.SP
{
    /// <summary>
    /// SH-OP-01 · Degradación, variante SP (PED-W25-01): <c>Shaders/SP/SH-OP-01_Degradacion_SP.shadergraph</c>. Para muros,
    /// barricadas, cajas y torres de StrategicPoint (material de juego <c>MAT_Trimsheet</c> copiado por
    /// <c>SpSwapMaterialFactory</c>). URP Lit opaco con "Allow Material Override" (el material tiene <c>_Surface</c> y el
    /// juego lo puede volver transparente), una cara. El grafo de Fase 1 (<c>SH-OP-01_Degradacion</c>) sigue siendo el del
    /// showcase; éste no lo reemplaza.
    /// <para>Diferencias con Fase 1: el color base es el del juego (<c>_BaseMap</c> x <c>_BaseColor</c>) en vez de
    /// <c>_ColorBase</c>; el ruido y las grietas van en espacio objeto (la UV del trimsheet es compartida); no hay agujeros
    /// por recorte (el alfa es del juego); y suma <c>_Calor</c> (brasas de SH-EL-02 sobre los mismos objetos).</para>
    /// Propiedades que escriben las vistas: <c>_Integridad</c>, <c>_Quemado</c>, <c>_Impacto0..3</c> (SH-OP-01) y
    /// <c>_Calor</c> (SH-EL-02).
    /// </summary>
    public sealed class ShOp01_DegradacionSpGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = SpVariantContract.ShOp01Path;

        public static readonly Color DefaultInteriorColor = new Color(0.46f, 0.30f, 0.22f, 1f);
        public static readonly Color DefaultBurnColor = new Color(0.07f, 0.06f, 0.055f, 1f);

        /// <summary>Ruido por metro del objeto (Fase 1 usaba 6 por UV de un panel de 2 m).</summary>
        public const float DefaultNoiseScale = 1.5f;

        /// <summary>Celdas de grieta por metro.</summary>
        public const float DefaultCrackDensity = 3f;

        /// <summary>Tope de la rampa de calor (LECCIONES L2, igual que SH-EL-02 de Fase 1: sin bloom el blanco se recorta).</summary>
        public const float HeatRampLimit = 0.7f;

        public string EffectCode => SpVariantContract.ShOp01;

        public void Build(IGraphBuildContext context)
        {
            string fbmPath = context.SharedSubGraph(SharedSubGraphs.RuidoFBM);
            string cracksPath = context.SharedSubGraph(SharedSubGraphs.GrietasVoronoi);
            string rampPath = context.SharedSubGraph(SharedSubGraphs.RampaCalor);
            string flickerPath = context.SharedSubGraph(SharedSubGraphs.Parpadeo);

            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s
                .Opaque().AlphaClip(false).TwoSided(false).CastShadows(true).AllowMaterialOverride(true)));

            SpGameSurface.Properties game = SpGameSurface.Declare(g, 0.3f);

            SgProperty interiorColor, burnColor, noiseScale, crackDensity, dentDepth, emberIntensity;
            using (g.Category("Degradación"))
            {
                interiorColor = g.Color("Color Interior", "_ColorInterior", DefaultInteriorColor, false);
                burnColor = g.Color("Color Quemado", "_ColorQuemado", DefaultBurnColor, false);
                noiseScale = g.Range("Escala Ruido", "_EscalaRuido", DefaultNoiseScale, 0.1f, 10f);
                crackDensity = g.Range("Densidad Grietas", "_DensidadGrietas", DefaultCrackDensity, 0.5f, 20f);
                dentDepth = g.Range("Profundidad Abolladura", "_ProfundidadAbolladura", 0.05f, 0f, 0.3f);
                emberIntensity = g.Range("Intensidad Brasa", "_IntensidadBrasa", 2.2f, 0f, 6f);
            }

            SgProperty integrity, burn, heat, impact0, impact1, impact2, impact3;
            using (g.Category("Dinámico (código)"))
            {
                integrity = g.Range("Integridad", "_Integridad", 1f, 0f, 1f);
                burn = g.Range("Quemado", "_Quemado", 0f, 0f, 1f);
                heat = g.Range("Calor", "_Calor", 0f, 0f, 1f);
                impact0 = g.Vector("Impacto 0", "_Impacto0", Vector4.zero);
                impact1 = g.Vector("Impacto 1", "_Impacto1", Vector4.zero);
                impact2 = g.Vector("Impacto 2", "_Impacto2", Vector4.zero);
                impact3 = g.Vector("Impacto 3", "_Impacto3", Vector4.zero);
            }

            SpGameSurface.Sample surface = SpGameSurface.Read(g, game, "1 · Superficie del juego");

            SgPort coords, fbm, damage, f0, f1, f2, f3;
            using (g.Group("2 · Campo de daño"))
            {
                g.Sticky("Daño = integridad + ruido + impactos",
                    "daño = saturate((1 - Integridad) x 0,8 + (ruido - 0,5) x 0,9 x compuerta + impacto x (0,3 + ruido x 0,5)). El " +
                    "ruido se mide en metros del objeto (x + z, y), no en la UV del trimsheet. Cada impacto (_Impacto0..3: centro en " +
                    "espacio objeto y radio en w) cae con Distance y Smoothstep; Distance y Maximum no se vieron en cursada.");
                coords = SpGameSurface.ObjectPlanarCoords(g);
                fbm = g.SubGraph(fbmPath, ("Coordenadas UV", coords), ("Escala", noiseScale.Port));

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
            using (g.Group("3 · Grietas"))
            {
                g.Sticky("Grietas que crecen con el daño",
                    "SGS_GrietasVoronoi sobre las mismas coordenadas de objeto (Densidad Grietas = celdas por metro, ancho 0,02 m) " +
                    "da líneas de 1 o 0; se multiplican por Smoothstep(0,08; 0,45; daño): aparecen apenas hay daño y siguen la " +
                    "forma irregular del campo, así no se ven como una grilla pareja sobre el muro.");
                crackMask = g.Node("MultiplyNode")
                    .In("A", g.SubGraph(cracksPath, ("Coordenadas UV", coords), ("Densidad", crackDensity.Port), ("Ancho", g.Constant(0.02f))))
                    .In("B", g.Node("SmoothstepNode").In("Edge1", 0.08f).In("Edge2", 0.45f).In("In", damage).Out())
                    .Out();
            }

            SgPort exposed, burnMask, color;
            using (g.Group("4 · Capas sobre el color del juego"))
            {
                g.Sticky("Juego, interior y quemado",
                    "Tres capas por Lerp sobre el color del juego: donde el daño pasa de 0,42 a 0,6 se ve Color Interior (ladrillo o " +
                    "madera de adentro); el quemado oscurece con saturate(Quemado x 2 - ruido), así el hollín avanza en manchas; las " +
                    "grietas oscurecen un 85 %. Con Integridad 1 y Quemado 0 el color es exactamente el del juego.");
                exposed = g.Node("SmoothstepNode").In("Edge1", 0.42f).In("Edge2", 0.6f).In("In", damage).Out();
                SgNode layered = g.Node("LerpNode").In("A", surface.Albedo).In("B", interiorColor.Port).In("T", exposed);
                SgNode burnRaw = g.Node("SubtractNode").In("A", g.Node("MultiplyNode").In("A", burn.Port).In("B", 2f).Out()).In("B", fbm);
                burnMask = g.Node("SaturateNode").In("In", burnRaw.Out()).Out();
                SgNode burnt = g.Node("LerpNode").In("A", layered.Out()).In("B", burnColor.Port).In("T", burnMask);
                SgNode darken = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", crackMask).In("B", 0.85f).Out());
                color = g.Node("MultiplyNode").In("A", burnt.Out()).In("B", darken.Out()).Out();
            }

            SgPort emission;
            using (g.Group("5 · Brasas (SH-EL-02)"))
            {
                g.Sticky("Calor en grietas y hollín",
                    "SH-EL-02 escribe _Calor (0..1, se enfría solo) sobre los mismos objetos. Brillan las grietas y las manchas de " +
                    "hollín más gruesas: máscara = Maximum(grietas, quemado x Smoothstep(0,55; 0,8; ruido)); SGS_RampaCalor recibe " +
                    "máscara x Calor x 0,7 (rojo a naranja, sin blanco recortado) y SGS_Parpadeo la hace titilar. Con Calor 0 la " +
                    "emisión es exactamente 0.");
                SgNode thick = g.Node("MultiplyNode").In("A", burnMask)
                    .In("B", g.Node("SmoothstepNode").In("Edge1", 0.55f).In("Edge2", 0.8f).In("In", fbm).Out());
                SgNode glowMask = g.Node("MaximumNode").In("A", crackMask).In("B", thick.Out());
                SgNode heatIn = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", glowMask.Out()).In("B", heat.Port).Out())
                    .In("B", HeatRampLimit);
                SgPort ramp = g.SubGraph(rampPath, ("Calor", heatIn.Out()), ("Intensidad", emberIntensity.Port));
                SgPort flicker = g.SubGraph(flickerPath, ("Velocidad", g.Constant(3f)), ("Intensidad", g.Constant(0.35f)));
                emission = g.Node("MultiplyNode").In("A", ramp).In("B", flicker).Out();
            }

            using (g.Group("6 · Relieve y salida"))
            {
                g.Sticky("Normal del juego más la del daño",
                    "Altura = (1 - grietas) - interior x 0,4 → Normal From Height (espacio tangente); Normal Blend (vista en cursada) " +
                    "la mezcla con la normal del juego. Lo expuesto y lo quemado bajan la Suavidad del juego hacia 0,06 y apagan el " +
                    "Metalico. El alfa y el umbral de recorte son los del juego (SpGameSurface): el efecto nunca escribe _BaseColor.");
                SgNode height = g.Node("SubtractNode")
                    .In("A", g.Node("OneMinusNode").In("In", crackMask).Out())
                    .In("B", g.Node("MultiplyNode").In("A", exposed).In("B", 0.4f).Out());
                SgNode damageNormal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.03f);
                SgNode normal = g.Node("NormalBlendNode").In("A", surface.Normal).In("B", damageNormal.Out());
                SgNode rough = g.Node("SaturateNode").In("In", g.Node("AddNode").In("A", exposed).In("B", burnMask).Out());
                SgNode smooth = g.Node("LerpNode").In("A", game.Smoothness.Port).In("B", 0.06f).In("T", rough.Out());
                SgNode metal = g.Node("MultiplyNode").In("A", game.Metallic.Port).In("B", g.Node("OneMinusNode").In("In", rough.Out()).Out());
                g.Fragment.BaseColor(color).NormalTS(normal.Out()).Smoothness(smooth.Out()).Metallic(metal.Out()).Emission(emission);
                SpGameSurface.ConnectAlpha(g, game, surface);
            }

            using (g.Group("7 · Vértices"))
            {
                g.Sticky("Abolladura en cada impacto",
                    "Posición = Posición - Normal x Profundidad Abolladura x (suma de las caídas de los 4 impactos): el objeto se " +
                    "hunde alrededor de cada golpe. Las mallas del juego tienen pocos vértices, así que la abolladura es suave; lo " +
                    "que más se lee son las grietas y el interior. Con los impactos en cero no se mueve nada.");
                SgNode sumA = g.Node("AddNode").In("A", f0).In("B", f1);
                SgNode sumB = g.Node("AddNode").In("A", f2).In("B", f3);
                SgNode total = g.Node("AddNode").In("A", sumA.Out()).In("B", sumB.Out());
                SgNode depth = g.Node("MultiplyNode").In("A", dentDepth.Port).In("B", total.Out());
                SgNode objectNormal = g.Node("NormalVectorNode").Set("Space", "Object");
                SgNode offset = g.Node("MultiplyNode").In("A", objectNormal.Out()).In("B", depth.Out());
                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                SgNode displaced = g.Node("SubtractNode").In("A", position.Out()).In("B", offset.Out());
                g.Vertex.Position(displaced.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("SH-OP-01 SP: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        /// <summary>Caída de un impacto (igual que Fase 1): Smoothstep(0, 1, saturate((w - Distance(pos, xyz)) / max(w, 0,001))).</summary>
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
