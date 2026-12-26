// VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): radio de la máscara como propiedad (Radio Mascara)
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-EL-04 · Distorsión de calor: <c>Shaders/SH-EL-04_DistorsionCalor.shadergraph</c> (URP Unlit transparente con
    /// mezcla alfa, dos caras, ZWrite apagado, sin sombras) sobre un cuadro que mira a la cámara. Lee la Opaque Texture
    /// (Scene Color) con la UV de pantalla corrida por dos capas de ruido que suben, dentro de una máscara radial.
    /// Checks del seed: V No (no se tocan vértices: el giro lo hace BillboardY), D (_Intensidad), T No y X No (ningún
    /// nodo trigonométrico ni vectorial en el grafo propio), subgraphs (SGS_Panner, SGS_MascaraRadial,
    /// SGS_ProfundidadSuave).
    /// <para>
    /// Ola 5 (REV-A §12): el radio de la máscara radial era una constante 0,5 (en coordenadas polares: la distorsión
    /// llena sólo vivía a 0,1 del centro del cuadro y se apagaba a 0,25); ahora es la propiedad Radio Mascara, y el
    /// material lo lleva a 0,85 para que la bruma cubra todo el tablero con una fuerza sutil en vez de una mancha
    /// chica con mucha fuerza.
    /// </para>
    /// </summary>
    public sealed class ShEl04_DistorsionCalorGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-EL-04_DistorsionCalor.shadergraph";

        public string EffectCode => "SH-EL-04";

        public void Build(IGraphBuildContext context)
        {
            string panner = context.SharedSubGraph("SGS_Panner");
            string radial = context.SharedSubGraph("SGS_MascaraRadial");
            string depthFade = context.SharedSubGraph("SGS_ProfundidadSuave");
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false)));

            SgProperty fuerza, escala, ascenso, suavidad, radioMascara, referencia, fundido;
            using (g.Category("Distorsión"))
            {
                fuerza = g.Range("Fuerza Distorsion", "_FuerzaDistorsion", 0.02f, 0f, 0.1f);
                escala = g.Range("Escala Ruido", "_EscalaRuido", 4f, 0.5f, 12f);
                ascenso = g.Range("Velocidad Ascenso", "_VelocidadAscenso", 1.2f, 0f, 5f);
                suavidad = g.Range("Suavidad Borde", "_SuavidadBorde", 0.5f, 0.01f, 1f);
                radioMascara = g.Range("Radio Mascara", "_RadioMascara", 0.5f, 0.2f, 1f);
                referencia = g.Float("Distancia Referencia", "_DistanciaReferencia", 7f);
                fundido = g.Float("Distancia Fundido", "_DistanciaFundido", 0.4f);
            }

            SgProperty intensidad;
            using (g.Category("Dinámico (código)"))
            {
                intensidad = g.Range("Intensidad", "_Intensidad", 0f, 0f, 1f);
            }

            // ------------------------------------------------------------------ 1 · Ruido que sube
            SgPort offsetX, offsetY;
            using (g.Group("1 · Ruido que sube"))
            {
                g.Sticky("Dos capas de Gradient Noise",
                    "SGS_Panner corre las UV hacia abajo (el ruido sube como el aire caliente) a dos escalas y velocidades distintas. Cada capa es un Gradient Noise centrado en cero "
                    + "(-0,5..0,5): una da el corrimiento horizontal y la otra el vertical.");
                SgNode uv = g.Node("UVNode");
                SgNode speedA = g.Node("MultiplyNode").In("A", ascenso.Port).In("B", new Vector4(0.03f, -0.35f, 0f, 0f));
                SgNode scaleA = g.Node("MultiplyNode").In("A", escala.Port).In("B", new Vector4(1f, 0.7f, 0f, 0f));
                SgPort uvA = g.SubGraph(panner, ("Coordenadas UV", uv.Out()), ("Velocidad", speedA.Out()), ("Escala", scaleA.Out()));
                SgNode speedB = g.Node("MultiplyNode").In("A", ascenso.Port).In("B", new Vector4(-0.05f, -0.55f, 0f, 0f));
                SgNode scaleB = g.Node("MultiplyNode").In("A", escala.Port).In("B", new Vector4(1.7f, 1.2f, 0f, 0f));
                SgPort uvB = g.SubGraph(panner, ("Coordenadas UV", uv.Out()), ("Velocidad", speedB.Out()), ("Escala", scaleB.Out()));
                SgNode noiseA = g.Node("GradientNoiseNode").In("UV", uvA).In("Scale", 1f);
                SgNode noiseB = g.Node("GradientNoiseNode").In("UV", uvB).In("Scale", 1f);
                SgNode centeredA = g.Node("SubtractNode").In("A", noiseA.Out()).In("B", 0.5f);
                SgNode centeredB = g.Node("SubtractNode").In("A", noiseB.Out()).In("B", 0.5f);
                offsetX = centeredA.Out();
                offsetY = centeredB.Out();
            }

            // ------------------------------------------------------------------ 2 · Máscara
            SgPort mask;
            using (g.Group("2 · Máscara"))
            {
                g.Sticky("Dónde distorsiona",
                    "SGS_MascaraRadial (Radio Mascara y borde irregular con Suavidad Borde; el radio polar vale 1 en el borde del cuadro) por un degradado vertical (se apaga "
                    + "abajo y arriba) por SGS_ProfundidadSuave (sin corte contra el piso o el bidón) por Intensidad, que la escribe la vista con los fundidos.");
                SgNode uv = g.Node("UVNode");
                SgNode uvSplit = g.Node("SplitNode").In("In", uv.Out());
                SgPort round = g.SubGraph(radial,
                    ("Coordenadas UV", uv.Out()),
                    ("Radio", radioMascara.Port),
                    ("Suavidad", suavidad.Port),
                    ("Irregularidad", g.Constant(0.12f)),
                    ("Frecuencia", g.Constant(6f)),
                    ("Desfase", g.Constant(0f)));
                SgNode bottom = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.25f).In("In", uvSplit.Out("G"));
                SgNode top0 = g.Node("SmoothstepNode").In("Edge1", 0.6f).In("Edge2", 1f).In("In", uvSplit.Out("G"));
                SgNode top = g.Node("OneMinusNode").In("In", top0.Out());
                SgNode vertical = g.Node("MultiplyNode").In("A", bottom.Out()).In("B", top.Out());
                SgPort soft = g.SubGraph(depthFade, ("Distancia", fundido.Port));
                SgNode m0 = g.Node("MultiplyNode").In("A", round).In("B", vertical.Out());
                SgNode m1 = g.Node("MultiplyNode").In("A", m0.Out()).In("B", soft);
                SgNode m2 = g.Node("MultiplyNode").In("A", m1.Out()).In("B", intensidad.Port);
                mask = m2.Out();
            }

            // ------------------------------------------------------------------ 3 · Refracción
            SgPort refracted;
            using (g.Group("3 · Refracción"))
            {
                g.Sticky("Scene Color corrido",
                    "Scene Color lee la Opaque Texture (la cámara tiene que pedirla). La UV de pantalla se corre por el ruido x Fuerza Distorsion x máscara y por Distancia Referencia "
                    + "/ profundidad (w de la posición Raw): la Fuerza vale tal cual para un cuadro a Distancia Referencia de la cámara y, más lejos, el corrimiento en "
                    + "pantalla baja en proporción (el temblor tiene el mismo tamaño en el mundo).");
                SgNode screen = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default");
                SgNode raw = g.Node("ScreenPositionNode").Set("screenSpaceType", "Raw");
                SgNode rawSplit = g.Node("SplitNode").In("In", raw.Out());
                SgNode depth = g.Node("MaximumNode").In("A", rawSplit.Out("A")).In("B", 0.5f);
                SgNode perspective = g.Node("DivideNode").In("A", referencia.Port).In("B", depth.Out());
                SgNode limited = g.Node("ClampNode").In("In", perspective.Out()).In("Min", 0.2f).In("Max", 3f);
                SgNode k0 = g.Node("MultiplyNode").In("A", fuerza.Port).In("B", mask);
                SgNode k = g.Node("MultiplyNode").In("A", k0.Out()).In("B", limited.Out());
                SgNode dx = g.Node("MultiplyNode").In("A", offsetX).In("B", k.Out());
                SgNode dy = g.Node("MultiplyNode").In("A", offsetY).In("B", k.Out());
                SgNode offset = g.Node("CombineNode").In("R", dx.Out()).In("G", dy.Out()).In("B", 0f).In("A", 0f);
                SgNode uvScreen = g.Node("AddNode").In("A", screen.Out()).In("B", offset.Out("RGBA"));
                SgNode scene = g.Node("SceneColorNode").In("UV", uvScreen.Out());
                refracted = scene.Out();
            }

            // ------------------------------------------------------------------ 4 · Salida
            using (g.Group("4 · Salida"))
            {
                g.Sticky("Color de la escena y alfa",
                    "El color es la escena ya distorsionada; el alfa es saturate(máscara x 4): adentro reemplaza a la escena por su versión corrida y en el borde se mezcla suave, "
                    + "así el cuadro no se nota.");
                SgNode alpha0 = g.Node("MultiplyNode").In("A", mask).In("B", 4f);
                SgNode alpha = g.Node("SaturateNode").In("In", alpha0.Out());
                g.Fragment.BaseColor(refracted).Alpha(alpha.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("SH-EL-04: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
