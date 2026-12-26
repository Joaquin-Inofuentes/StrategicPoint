// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-TR-03 · Llamas: <c>Shaders/SH-TR-03_Llamas.shadergraph</c> (URP Unlit transparente aditivo, dos caras, ZWrite
    /// apagado, sin sombras) para tarjetas cruzadas <c>M_Llama_Cruz</c>. Seis grupos: UV que sube, ruido, forma, degradado,
    /// vértices (ondulación + viento + alto por intensidad) y fundido (profundidad + tarjetas de canto).
    /// Checks: V (Position conectado), D (_Intensidad, _Fase y globals de viento), T (Sine), X (Dot Product, Normalize),
    /// subgraphs (SGS_Panner, SGS_RuidoFBM, SGS_RampaCalor, SGS_VientoDesplazamiento, SGS_ProfundidadSuave).
    /// </summary>
    public sealed class ShTr03_LlamasGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-TR-03_Llamas.shadergraph";

        public string EffectCode => "SH-TR-03";

        public void Build(IGraphBuildContext context)
        {
            string panner = context.SharedSubGraph("SGS_Panner");
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");
            string ramp = context.SharedSubGraph("SGS_RampaCalor");
            string viento = context.SharedSubGraph("SGS_VientoDesplazamiento");
            string depthFade = context.SharedSubGraph("SGS_ProfundidadSuave");
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Additive).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false)));

            SgProperty colorNucleo, colorMedio, colorPunta, brillo, ancho, afinado;
            using (g.Category("Color y forma"))
            {
                colorNucleo = g.Color("Color Nucleo", "_ColorNucleo", new Color(1f, 0.85f, 0.55f, 1f), true);
                colorMedio = g.Color("Color Medio", "_ColorMedio", new Color(1f, 0.5f, 0.12f, 1f), true);
                colorPunta = g.Color("Color Punta", "_ColorPunta", new Color(0.85f, 0.2f, 0.04f, 1f), true);
                brillo = g.Float("Brillo Llama", "_BrilloLlama", 1.3f);
                ancho = g.Range("Ancho Llama", "_AnchoLlama", 1.1f, 0.5f, 2f);
                afinado = g.Range("Afinado", "_Afinado", 1.8f, 0.5f, 4f);
            }

            SgProperty ascenso, escalaRuido, distorsion, frecuenciaOnda, amplitudOnda, inclinacion, fundido;
            using (g.Category("Animación"))
            {
                ascenso = g.Range("Velocidad Ascenso", "_VelocidadAscenso", 1.6f, 0f, 5f);
                escalaRuido = g.Range("Escala Ruido", "_EscalaRuido", 3f, 0.5f, 12f);
                distorsion = g.Range("Distorsion", "_Distorsion", 0.25f, 0f, 1f);
                frecuenciaOnda = g.Range("Frecuencia Onda", "_FrecuenciaOnda", 5f, 0f, 20f);
                amplitudOnda = g.Range("Amplitud Onda", "_AmplitudOnda", 0.12f, 0f, 0.5f);
                inclinacion = g.Range("Inclinacion Viento", "_InclinacionViento", 0.5f, 0f, 2f);
                fundido = g.Float("Distancia Fundido", "_DistanciaFundido", 0.3f);
            }

            SgProperty intensidad, fase, vientoDireccion, vientoFuerza, vientoRafaga;
            using (g.Category("Dinámico (código)"))
            {
                intensidad = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
                fase = g.Range("Fase", "_Fase", 0f, 0f, 1f);
                vientoDireccion = g.Global("_VFX_VientoDireccion", SgType.Vector3);
                vientoFuerza = g.Global("_VFX_VientoFuerza", SgType.Float);
                vientoRafaga = g.Global("_VFX_VientoRafaga", SgType.Float);
            }

            // ------------------------------------------------------------------ 1 · UV que sube
            SgPort uvFast, uvSlow, uvBase;
            using (g.Group("1 · UV que sube"))
            {
                g.Sticky("Dos panners a distinta escala",
                    "SGS_Panner corre las UV hacia abajo (el ruido sube) con Velocidad Ascenso. Dos capas: una grande y lenta y otra chica y rápida; la Fase de cada llama desplaza "
                    + "el inicio para que dos llamas vecinas no sean iguales.");
                SgNode uv = g.Node("UVNode");
                SgNode phaseOffset = g.Node("MultiplyNode").In("A", fase.Port).In("B", new Vector4(3.1f, 7.3f, 0f, 0f));
                SgNode uvPhased = g.Node("AddNode").In("A", uv.Out()).In("B", phaseOffset.Out());
                SgNode slowSpeed = g.Node("MultiplyNode").In("A", ascenso.Port).In("B", new Vector4(0.05f, -0.6f, 0f, 0f));
                uvSlow = g.SubGraph(panner,
                    ("Coordenadas UV", uvPhased.Out()),
                    ("Velocidad", slowSpeed.Out()),
                    ("Escala", g.Constant(new Vector4(1.2f, 0.8f, 0f, 0f))));
                SgNode fastSpeed = g.Node("MultiplyNode").In("A", ascenso.Port).In("B", new Vector4(-0.08f, -1.3f, 0f, 0f));
                uvFast = g.SubGraph(panner,
                    ("Coordenadas UV", uvPhased.Out()),
                    ("Velocidad", fastSpeed.Out()),
                    ("Escala", g.Constant(new Vector4(2.4f, 1.6f, 0f, 0f))));
                uvBase = uv.Out();
            }

            // ------------------------------------------------------------------ 2 · Ruido
            SgPort noise, u, v;
            using (g.Group("2 · Ruido"))
            {
                g.Sticky("Ruido fractal que deforma",
                    "SGS_RuidoFBM sobre cada capa (tres octavas de Gradient Noise); se mezclan 60/40. El ruido centrado en cero corre la u por Distorsion x v: "
                    + "la base queda firme y la punta ondea como una lengua de fuego.");
                SgPort slow = g.SubGraph(fbm, ("Coordenadas UV", uvSlow), ("Escala", escalaRuido.Port), ("Persistencia", g.Constant(0.5f)));
                SgNode fastScale = g.Node("MultiplyNode").In("A", escalaRuido.Port).In("B", 1.5f);
                SgPort fast = g.SubGraph(fbm, ("Coordenadas UV", uvFast), ("Escala", fastScale.Out()), ("Persistencia", g.Constant(0.55f)));
                SgNode mixed = g.Node("LerpNode").In("A", slow).In("B", fast).In("T", 0.4f);
                noise = mixed.Out();

                SgNode split = g.Node("SplitNode").In("In", uvBase);
                SgNode centered = g.Node("SubtractNode").In("A", noise).In("B", 0.5f);
                SgNode bend0 = g.Node("MultiplyNode").In("A", centered.Out()).In("B", distorsion.Port);
                SgNode bend = g.Node("MultiplyNode").In("A", bend0.Out()).In("B", split.Out("G"));
                SgNode uBent = g.Node("AddNode").In("A", split.Out("R")).In("B", bend.Out());
                u = uBent.Out();
                v = split.Out("G");
            }

            // ------------------------------------------------------------------ 3 · Forma
            SgPort shape, body;
            using (g.Group("3 · Forma"))
            {
                g.Sticky("Lengua que se afina",
                    "Cuerpo = saturate((1 - v^Afinado) - |u - 0,5| x 2 x Ancho Llama), multiplicado por el ruido (x 1,6) y recortado con Smoothstep: una gota que se afina hacia arriba "
                    + "y se deshilacha. Smoothstep(0; 0,1; v) borra el corte de la base. Absolute no se vio en cursada.");
                // INT-5: Saturate antes del Power (v ya va de 0 a 1): sin él, el build avisa "pow(f, e) will not work for negative f".
                SgNode vSat = g.Node("SaturateNode").In("In", v);
                SgNode vPow = g.Node("PowerNode").In("A", vSat.Out()).In("B", afinado.Port);
                SgNode taper = g.Node("OneMinusNode").In("In", vPow.Out());
                SgNode centeredU = g.Node("SubtractNode").In("A", u).In("B", 0.5f);
                SgNode absU = g.Node("AbsoluteNode").In("In", centeredU.Out());
                SgNode side0 = g.Node("MultiplyNode").In("A", absU.Out()).In("B", 2f);
                SgNode side = g.Node("MultiplyNode").In("A", side0.Out()).In("B", ancho.Port);
                SgNode raw = g.Node("SubtractNode").In("A", taper.Out()).In("B", side.Out());
                SgNode inside = g.Node("SaturateNode").In("In", raw.Out());
                body = inside.Out();
                SgNode noisy0 = g.Node("MultiplyNode").In("A", noise).In("B", 1.6f);
                SgNode noisy = g.Node("MultiplyNode").In("A", inside.Out()).In("B", noisy0.Out());
                SgNode cut = g.Node("SmoothstepNode").In("Edge1", 0.12f).In("Edge2", 0.45f).In("In", noisy.Out());
                SgNode baseFade = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.1f).In("In", v);
                SgNode masked = g.Node("MultiplyNode").In("A", cut.Out()).In("B", baseFade.Out());
                shape = masked.Out();
            }

            // ------------------------------------------------------------------ 4 · Degradado
            SgPort flameColor;
            using (g.Group("4 · Degradado"))
            {
                g.Sticky("Calor por altura y por núcleo",
                    "Calor = saturate(cuerpo x 1,5 - v x 0,45) x Intensidad: más caliente abajo y en el centro. SGS_RampaCalor lo pasa a color de cuerpo negro (Brillo Llama 1,3: sin bloom, más de 1 se recorta) y se le suma "
                    + "un degradado Nucleo -> Medio -> Punta por la altura (escalado por el calor), para que la punta quede roja y el núcleo casi blanco.");
                SgNode core = g.Node("MultiplyNode").In("A", body).In("B", 1.5f);
                SgNode lower = g.Node("MultiplyNode").In("A", v).In("B", 0.45f);
                SgNode heat0 = g.Node("SubtractNode").In("A", core.Out()).In("B", lower.Out());
                SgNode heat1 = g.Node("SaturateNode").In("In", heat0.Out());
                SgNode heat = g.Node("MultiplyNode").In("A", heat1.Out()).In("B", intensidad.Port);
                SgPort rampColor = g.SubGraph(ramp, ("Calor", heat.Out()), ("Intensidad", brillo.Port));

                SgNode v2 = g.Node("MultiplyNode").In("A", v).In("B", 2f);
                SgNode lowT = g.Node("SaturateNode").In("In", v2.Out());
                SgNode highT0 = g.Node("SubtractNode").In("A", v2.Out()).In("B", 1f);
                SgNode highT = g.Node("SaturateNode").In("In", highT0.Out());
                SgNode tintLow = g.Node("LerpNode").In("A", colorNucleo.Port).In("B", colorMedio.Port).In("T", lowT.Out());
                SgNode tint = g.Node("LerpNode").In("A", tintLow.Out()).In("B", colorPunta.Port).In("T", highT.Out());
                SgNode heatBoost0 = g.Node("MultiplyNode").In("A", heat.Out()).In("B", 1.8f);
                SgNode heatBoost = g.Node("SaturateNode").In("In", heatBoost0.Out());
                SgNode tintLevel = g.Node("MultiplyNode").In("A", heatBoost.Out()).In("B", brillo.Port);
                SgNode tintBright = g.Node("MultiplyNode").In("A", tint.Out()).In("B", tintLevel.Out());
                SgNode sum = g.Node("AddNode").In("A", rampColor).In("B", tintBright.Out());
                SgNode colored = g.Node("MultiplyNode").In("A", sum.Out()).In("B", 0.6f);
                flameColor = colored.Out();
            }

            // ------------------------------------------------------------------ 5 · Vértices
            using (g.Group("5 · Vértices"))
            {
                g.Sticky("Ondula, se inclina y crece",
                    "x += Sine(Tiempo x Frecuencia Onda + v x 4 + Fase x 2 pi) x Amplitud Onda x v². El viento (SGS_VientoDesplazamiento con los globals y Flexibilidad = v) inclina "
                    + "la punta; Transform lo pasa a objeto. El alto se escala por Lerp(0,35; 1; Intensidad): una llama débil es baja.");
                SgNode objectPos = g.Node("PositionNode").Set("Space", "Object");
                SgNode uv = g.Node("UVNode");
                SgNode uvSplit = g.Node("SplitNode").In("In", uv.Out());
                SgNode height = g.Node("LerpNode").In("A", 0.35f).In("B", 1f).In("T", intensidad.Port);
                SgNode stretch = g.Node("CombineNode").In("R", 1f).In("G", height.Out()).In("B", 1f);
                SgNode scaled = g.Node("MultiplyNode").In("A", objectPos.Out()).In("B", stretch.Out("RGB"));

                SgNode time = g.Node("TimeNode");
                SgNode t0 = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", frecuenciaOnda.Port);
                SgNode t1 = g.Node("MultiplyNode").In("A", uvSplit.Out("G")).In("B", 4f);
                SgNode t2 = g.Node("MultiplyNode").In("A", fase.Port).In("B", 6.2832f);
                SgNode p0 = g.Node("AddNode").In("A", t0.Out()).In("B", t1.Out());
                SgNode p1 = g.Node("AddNode").In("A", p0.Out()).In("B", t2.Out());
                SgNode wave = g.Node("SineNode").In("In", p1.Out());
                SgNode vSquared = g.Node("MultiplyNode").In("A", uvSplit.Out("G")).In("B", uvSplit.Out("G"));
                SgNode sway0 = g.Node("MultiplyNode").In("A", wave.Out()).In("B", amplitudOnda.Port);
                SgNode sway = g.Node("MultiplyNode").In("A", sway0.Out()).In("B", vSquared.Out());
                SgNode swayVector = g.Node("CombineNode").In("R", sway.Out()).In("G", 0f).In("B", 0f);

                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode force = g.Node("MultiplyNode").In("A", vientoFuerza.Port).In("B", inclinacion.Port);
                SgNode gust = g.Node("MultiplyNode").In("A", vientoRafaga.Port).In("B", 0.5f);
                SgPort lean = g.SubGraph(viento,
                    ("Posicion", worldPos.Out()),
                    ("Direccion", vientoDireccion.Port),
                    ("Frecuencia", g.Constant(0.8f)),
                    ("Velocidad", g.Constant(3f)),
                    ("Fuerza", force.Out()),
                    ("Rafaga", gust.Out()),
                    ("Flexibilidad", uvSplit.Out("G")));
                // INT-3: Transform en modo Direction NORMALIZA: el viento cero daba NaN (llama invisible sin viento) y con
                // viento corría toda la llama 1 unidad. Se suma en mundo y se vuelve a objeto como posición (igual que SH-TR-01).
                SgNode withSway = g.Node("AddNode").In("A", scaled.Out()).In("B", swayVector.Out("RGB"));
                SgNode toWorld = g.Node("TransformNode")
                    .Set("conversion.from", "Object").Set("conversion.to", "World").Set("conversionType", "Position")
                    .In("In", withSway.Out());
                SgNode leaned = g.Node("AddNode").In("A", toWorld.Out()).In("B", lean);
                SgNode final = g.Node("TransformNode")
                    .Set("conversion.from", "World").Set("conversion.to", "Object").Set("conversionType", "Position")
                    .In("In", leaned.Out());
                g.Vertex.Position(final.Out());
            }

            // ------------------------------------------------------------------ 6 · Fundido y salida
            using (g.Group("6 · Fundido y salida"))
            {
                g.Sticky("Sin cortes contra el piso ni de canto",
                    "SGS_ProfundidadSuave funde la llama donde toca el piso o los troncos. Las tarjetas vistas de canto se apagan con |Dot(normal, vista normalizada)| "
                    + "(Dot Product y Normalize no se vieron en cursada). Alfa = forma x fundidos x Intensidad; mezcla aditiva.");
                SgPort soft = g.SubGraph(depthFade, ("Distancia", fundido.Port));
                SgNode normal = g.Node("NormalVectorNode").Set("Space", "World");
                SgNode view = g.Node("ViewDirectionNode").Set("Space", "World");
                SgNode viewN = g.Node("NormalizeNode").In("In", view.Out());
                SgNode facing = g.Node("DotProductNode").In("A", normal.Out()).In("B", viewN.Out());
                SgNode facingAbs = g.Node("AbsoluteNode").In("In", facing.Out());
                SgNode edgeFade = g.Node("SmoothstepNode").In("Edge1", 0.05f).In("Edge2", 0.45f).In("In", facingAbs.Out());
                SgNode a0 = g.Node("MultiplyNode").In("A", shape).In("B", soft);
                SgNode a1 = g.Node("MultiplyNode").In("A", a0.Out()).In("B", edgeFade.Out());
                SgNode a2 = g.Node("MultiplyNode").In("A", a1.Out()).In("B", intensidad.Port);
                SgNode alpha = g.Node("SaturateNode").In("In", a2.Out());

                g.Fragment.BaseColor(flameColor).Alpha(alpha.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("SH-TR-03: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
