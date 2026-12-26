// VFXFinal · WP-25b · contrato v2-SP
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects.SP
{
    /// <summary>
    /// SH-OP-03 · Carbonización, variante SP (PED-W25-01): <c>Shaders/SP/SH-OP-03_Carbonizacion_SP.shadergraph</c>. Para los
    /// barriles de StrategicPoint (<c>P_Env_Barril</c> u objetos con <c>EsExplosivo</c>). URP Lit opaco con "Allow Material
    /// Override", una cara. El grafo de Fase 1 sigue en el showcase.
    /// <para>Diferencias con Fase 1: el color de partida es el del juego (<c>_BaseMap</c> x <c>_BaseColor</c>) en vez de
    /// <c>_ColorBase</c>; ruido y grietas en espacio objeto; radio por defecto a la escala de un barril; metálico y suavidad
    /// del juego que se apagan al carbonizarse.</para>
    /// Propiedades que escribe <c>ShOp03_CarbonizacionView</c>: <c>_Quemado</c>, <c>_Calor</c>, <c>_OrigenQuemado</c>
    /// (espacio objeto, como en Fase 1).
    /// </summary>
    public sealed class ShOp03_CarbonizacionSpGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = SpVariantContract.ShOp03Path;

        public static readonly Color DefaultToastColor = new Color(0.33f, 0.19f, 0.09f, 1f);
        public static readonly Color DefaultCharcoalColor = new Color(0.035f, 0.03f, 0.028f, 1f);

        /// <summary>Rojo anaranjado en rango (LECCIONES L2), igual que Fase 1.</summary>
        public static readonly Color DefaultEmberColor = new Color(1f, 0.3f, 0.05f, 1f);

        /// <summary>Radio que alcanza el frente con Quemado 1: un barril mide ~1,2 m (Fase 1: 3 m para tablones).</summary>
        public const float DefaultMaxRadius = 1.5f;

        public string EffectCode => SpVariantContract.ShOp03;

        public void Build(IGraphBuildContext context)
        {
            string fbmPath = context.SharedSubGraph(SharedSubGraphs.RuidoFBM);
            string edgePath = context.SharedSubGraph(SharedSubGraphs.BordeIncandescente);
            string rampPath = context.SharedSubGraph(SharedSubGraphs.RampaCalor);
            string flickerPath = context.SharedSubGraph(SharedSubGraphs.Parpadeo);
            string cracksPath = context.SharedSubGraph(SharedSubGraphs.GrietasVoronoi);

            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s
                .Opaque().AlphaClip(false).TwoSided(false).CastShadows(true).AllowMaterialOverride(true)));

            SpGameSurface.Properties game = SpGameSurface.Declare(g, 0.35f);

            SgProperty toastColor, charcoalColor, emberColor, maxRadius, frontWidth, irregularity, crackDensity, noiseScale;
            using (g.Category("Carbonización"))
            {
                toastColor = g.Color("Color Tostado", "_ColorTostado", DefaultToastColor, false);
                charcoalColor = g.Color("Color Carbon", "_ColorCarbon", DefaultCharcoalColor, false);
                emberColor = g.Color("Color Brasa", "_ColorBrasa", DefaultEmberColor, true);
                maxRadius = g.Float("Radio Maximo", "_RadioMaximo", DefaultMaxRadius);
                frontWidth = g.Range("Ancho Frente", "_AnchoFrente", 0.15f, 0.01f, 1f);
                irregularity = g.Range("Irregularidad", "_Irregularidad", 0.3f, 0f, 1f);
                crackDensity = g.Range("Densidad Grietas", "_DensidadGrietas", 6f, 0.5f, 30f);
                noiseScale = g.Range("Escala Ruido", "_EscalaRuido", 3f, 0.1f, 20f);
            }

            SgProperty burn, heat, origin;
            using (g.Category("Dinámico (código)"))
            {
                burn = g.Range("Quemado", "_Quemado", 0f, 0f, 1f);
                heat = g.Range("Calor", "_Calor", 0f, 0f, 1f);
                origin = g.Vector("Origen Quemado", "_OrigenQuemado", Vector4.zero);
            }

            SpGameSurface.Sample surface = SpGameSurface.Read(g, game, "1 · Superficie del juego");

            SgPort coords, distance, noisyDistance, front, burnt, signedFront, fbm;
            using (g.Group("2 · Frente"))
            {
                g.Sticky("Frente de quemado por distancia",
                    "d = Distance(posición objeto, Origen Quemado); frente = Quemado x Radio Maximo; quemado = 1 - Smoothstep(frente - " +
                    "Ancho Frente, frente, d + ruido x Irregularidad). Distance no se vio en cursada: mide cuánto le falta al fuego " +
                    "para llegar a cada punto. El ruido usa coordenadas del objeto (x + z, y) para no estirarse en la UV del trimsheet.");
                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                SgNode split = g.Node("SplitNode").In("In", origin.Port);
                SgNode center = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", split.Out("B"));
                distance = g.Node("DistanceNode").In("A", position.Out()).In("B", center.Out("RGB")).Out();
                coords = SpGameSurface.ObjectPlanarCoords(g);
                fbm = g.SubGraph(fbmPath, ("Coordenadas UV", coords), ("Escala", noiseScale.Port));
                SgNode wobble = g.Node("MultiplyNode").In("A", fbm).In("B", irregularity.Port);
                noisyDistance = g.Node("AddNode").In("A", distance).In("B", wobble.Out()).Out();
                front = g.Node("MultiplyNode").In("A", burn.Port).In("B", maxRadius.Port).Out();
                SgNode inner = g.Node("SubtractNode").In("A", front).In("B", frontWidth.Port);
                SgNode edge = g.Node("SmoothstepNode").In("Edge1", inner.Out()).In("Edge2", front).In("In", noisyDistance);
                burnt = g.Node("OneMinusNode").In("In", edge.Out()).Out();
                signedFront = g.Node("SubtractNode").In("A", front).In("B", noisyDistance).Out();
            }

            SgPort edgeEmission;
            using (g.Group("3 · Borde incandescente"))
            {
                g.Sticky("Banda de brasa detrás del frente",
                    "SGS_BordeIncandescente recibe frente - d (positivo = ya quemado) y devuelve una banda justo detrás del frente. " +
                    "Esa banda x Calor x 0,7 entra a SGS_RampaCalor (intensidad 2,2): el 0,7 frena la rampa en naranja porque sin " +
                    "bloom el blanco HDR se recorta. SGS_Parpadeo la hace titilar. Con Calor 0 la emisión es exactamente 0.");
                SgNode bandWidth = g.Node("MultiplyNode").In("A", frontWidth.Port).In("B", 0.6f);
                SgNode band = g.SubGraphNode(edgePath, ("Mascara", signedFront), ("Ancho", bandWidth.Out()));
                SgNode bandHeat = g.Node("MultiplyNode").In("A", band.Out("Borde")).In("B", heat.Port);
                SgNode rampInput = g.Node("MultiplyNode").In("A", bandHeat.Out()).In("B", 0.7f);
                SgPort color = g.SubGraph(rampPath, ("Calor", rampInput.Out()), ("Intensidad", g.Constant(2.2f)));
                SgPort flicker = g.SubGraph(flickerPath, ("Velocidad", g.Constant(7f)), ("Intensidad", g.Constant(0.35f)));
                edgeEmission = g.Node("MultiplyNode").In("A", color).In("B", flicker).Out();
            }

            SgPort cracksInBurnt, charredColor, emission;
            using (g.Group("4 · Carbón y brasas"))
            {
                g.Sticky("Del color del juego al carbón",
                    "Dos Lerp: color del juego → tostado (un halo apenas delante del frente) → carbón (lo quemado). En lo quemado, " +
                    "SGS_GrietasVoronoi marca grietas negras que brillan sólo en manchas: Color Brasa x grieta x mancha x Calor x " +
                    "(0,6 + 0,4 x Sine(d x 9 - Tiempo x 3)). Sine no se vio en cursada: hace que la brasa respire en ondas.");
                SgNode toastGate = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", burn.Port).In("B", 10f).Out());
                SgNode toastEnd = g.Node("AddNode").In("A", front).In("B", g.Node("MultiplyNode").In("A", frontWidth.Port).In("B", 2f).Out());
                SgNode toastEdge = g.Node("SmoothstepNode").In("Edge1", front).In("Edge2", toastEnd.Out()).In("In", noisyDistance);
                SgNode toast = g.Node("MultiplyNode").In("A", g.Node("OneMinusNode").In("In", toastEdge.Out()).Out()).In("B", toastGate.Out());
                SgNode toasted = g.Node("LerpNode").In("A", surface.Albedo).In("B", toastColor.Port).In("T", toast.Out());
                SgNode charred = g.Node("LerpNode").In("A", toasted.Out()).In("B", charcoalColor.Port).In("T", burnt);

                SgPort cracks = g.SubGraph(cracksPath, ("Coordenadas UV", coords), ("Densidad", crackDensity.Port), ("Ancho", g.Constant(0.01f)));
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
                emission = g.Node("AddNode").In("A", edgeEmission).In("B", ember.Out()).Out();
                SgNode darken = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", cracksInBurnt).In("B", 0.7f).Out());
                charredColor = g.Node("MultiplyNode").In("A", charred.Out()).In("B", darken.Out()).Out();
            }

            using (g.Group("5 · Superficie y salida"))
            {
                g.Sticky("Carbón áspero sobre la normal del juego",
                    "Lo quemado lleva la Suavidad y el Metalico del juego a casi 0 (carbón mate) y gana relieve: Normal From Height " +
                    "de (quemado x 0,2 - grietas x 0,5) mezclado con la normal del juego por Normal Blend. El alfa y el umbral de " +
                    "recorte son los del juego: el efecto nunca escribe _BaseColor, así la transparencia de oclusores sigue andando.");
                SgNode smooth = g.Node("LerpNode").In("A", game.Smoothness.Port).In("B", 0.04f).In("T", burnt);
                SgNode metal = g.Node("MultiplyNode").In("A", game.Metallic.Port).In("B", g.Node("OneMinusNode").In("In", burnt).Out());
                SgNode height = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", burnt).In("B", 0.2f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", cracksInBurnt).In("B", 0.5f).Out());
                SgNode burntNormal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.02f);
                SgNode normal = g.Node("NormalBlendNode").In("A", surface.Normal).In("B", burntNormal.Out());
                g.Fragment.BaseColor(charredColor).Emission(emission).Smoothness(smooth.Out()).Metallic(metal.Out()).NormalTS(normal.Out());
                SpGameSurface.ConnectAlpha(g, game, surface);
            }

            SgReport report = g.Save();
            context.Log.Info("SH-OP-03 SP: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
