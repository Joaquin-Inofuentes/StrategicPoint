// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-TR-01 · Vegetación con viento: <c>Shaders/SH-TR-01_VegetacionViento.shadergraph</c> (URP Lit transparente con
    /// mezcla alfa, ZWrite forzado, alpha clip, dos caras, proyecta sombras). Siete grupos: forma de hoja, color con
    /// contraluz, viento (SGS_VientoDesplazamiento + aleteo), empuje del caminante, onda de explosión, quemado y salida.
    /// Checks del seed: V (Position conectado), D (globals y _Quemado), T (Sine, Cosine), X (Dot, Normalize, Distance).
    /// </summary>
    public sealed class ShTr01_VegetacionVientoGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-TR-01_VegetacionViento.shadergraph";

        public string EffectCode => "SH-TR-01";

        public void Build(IGraphBuildContext context)
        {
            string viento = context.SharedSubGraph("SGS_VientoDesplazamiento");
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s
                .Transparent(SgBlend.Alpha).AlphaClip(true).TwoSided(true).ZWrite(SgZWrite.On).CastShadows(true)));

            SgProperty colorBase, colorPunta, variacion, anchoHoja, formaHoja, corteAlfa, contraluz, suavidad;
            using (g.Category("Superficie"))
            {
                colorBase = g.Color("Color Base", "_ColorBase", new Color(0.16f, 0.3f, 0.09f, 1f), false);
                colorPunta = g.Color("Color Punta", "_ColorPunta", new Color(0.52f, 0.62f, 0.2f, 1f), false);
                variacion = g.Range("Variacion Color", "_VariacionColor", 0.35f, 0f, 1f);
                anchoHoja = g.Range("Ancho Hoja", "_AnchoHoja", 0.7f, 0.05f, 1f);
                formaHoja = g.Range("Forma Hoja", "_FormaHoja", 1f, 0f, 1f);
                corteAlfa = g.Range("Corte Alfa", "_CorteAlfa", 0.35f, 0f, 1f);
                contraluz = g.Range("Intensidad Contraluz", "_IntensidadContraluz", 0.6f, 0f, 2f);
                suavidad = g.Range("Suavidad", "_Suavidad", 0.25f, 0f, 1f);
            }

            SgProperty frecuencia, velocidad, amplitud, aleteo, fuerzaEmpuje, velocidadOnda, decaimientoOnda, anchoOnda, amplitudOnda;
            using (g.Category("Animación"))
            {
                frecuencia = g.Range("Frecuencia Viento", "_FrecuenciaViento", 1.2f, 0.1f, 5f);
                velocidad = g.Range("Velocidad Viento", "_VelocidadViento", 2f, 0f, 8f);
                amplitud = g.Range("Amplitud Viento", "_AmplitudViento", 0.25f, 0f, 1f);
                aleteo = g.Range("Amplitud Aleteo", "_AmplitudAleteo", 0.025f, 0f, 0.1f);
                fuerzaEmpuje = g.Range("Fuerza Empuje", "_FuerzaEmpuje", 0.5f, 0f, 1f);
                velocidadOnda = g.Float("Velocidad Onda", "_VelocidadOnda", 12f);
                decaimientoOnda = g.Float("Decaimiento Onda", "_DecaimientoOnda", 1.2f);
                anchoOnda = g.Float("Ancho Onda", "_AnchoOnda", 1.6f);
                amplitudOnda = g.Float("Amplitud Onda", "_AmplitudOnda", 0.55f);
            }

            SgProperty colorSeco, colorCarbon, encogido;
            using (g.Category("Quemado"))
            {
                colorSeco = g.Color("Color Seco", "_ColorSeco", new Color(0.42f, 0.3f, 0.1f, 1f), false);
                colorCarbon = g.Color("Color Carbon", "_ColorCarbon", new Color(0.03f, 0.025f, 0.02f, 1f), false);
                encogido = g.Range("Encogido Quemado", "_EncogidoQuemado", 0.5f, 0f, 1f);
            }

            SgProperty quemado, vientoDireccion, vientoFuerza, vientoRafaga, empujador, impulsoOrigen, impulsoTiempo;
            using (g.Category("Dinámico (código)"))
            {
                quemado = g.Range("Quemado", "_Quemado", 0f, 0f, 1f);
                vientoDireccion = g.Global("_VFX_VientoDireccion", SgType.Vector3);
                vientoFuerza = g.Global("_VFX_VientoFuerza", SgType.Float);
                vientoRafaga = g.Global("_VFX_VientoRafaga", SgType.Float);
                empujador = g.Global("_VFX_Empujador", SgType.Vector4);
                impulsoOrigen = g.Global("_VFX_ImpulsoOrigen", SgType.Vector4);
                impulsoTiempo = g.Global("_VFX_ImpulsoTiempo", SgType.Float);
            }

            // ------------------------------------------------------------------ 1 · Forma de hoja
            SgPort leafAlpha;
            using (g.Group("1 · Forma de hoja"))
            {
                g.Sticky("Hoja procedural sin textura",
                    "Las tarjetas traen u de lado a lado y v de la base a la punta. Medio ancho = Ancho Hoja x 0,5 x (1 - saturate(v)^1,6): la hoja se afina hacia la punta. "
                    + "Smoothstep sobre |u - 0,5| (Absolute, no visto en cursada) da un borde suave; Forma Hoja en 0 lo apaga (tronco del árbol).");
                SgNode uv = g.Node("UVNode");
                SgNode uvSplit = g.Node("SplitNode").In("In", uv.Out());
                SgNode centered = g.Node("SubtractNode").In("A", uvSplit.Out("R")).In("B", 0.5f);
                SgNode absU = g.Node("AbsoluteNode").In("In", centered.Out());
                // INT-5: Saturate antes del Power (v ya va de 0 a 1): sin él, el build avisa "pow(f, e) will not work for negative f".
                SgNode vSat = g.Node("SaturateNode").In("In", uvSplit.Out("G"));
                SgNode vPow = g.Node("PowerNode").In("A", vSat.Out()).In("B", 1.6f);
                SgNode taper = g.Node("OneMinusNode").In("In", vPow.Out());
                SgNode halfWidth0 = g.Node("MultiplyNode").In("A", anchoHoja.Port).In("B", 0.5f);
                SgNode halfWidth = g.Node("MultiplyNode").In("A", halfWidth0.Out()).In("B", taper.Out());
                SgNode outer = g.Node("AddNode").In("A", halfWidth.Out()).In("B", 0.002f);
                SgNode inner = g.Node("MultiplyNode").In("A", halfWidth.Out()).In("B", 0.55f);
                SgNode edge = g.Node("SmoothstepNode").In("Edge1", inner.Out()).In("Edge2", outer.Out()).In("In", absU.Out());
                SgNode leaf = g.Node("OneMinusNode").In("In", edge.Out());
                SgNode shape = g.Node("LerpNode").In("A", 1f).In("B", leaf.Out()).In("T", formaHoja.Port);
                leafAlpha = shape.Out();
            }

            // ------------------------------------------------------------------ 2 · Color
            SgPort leafColor;
            SgPort backLight;
            using (g.Group("2 · Color"))
            {
                g.Sticky("Degradado, variación y contraluz",
                    "Lerp de Color Base a Color Punta por la flexibilidad (color de vértice R: 0 en la base, 1 en la punta) y variación por tarjeta con el alfa del color de vértice. "
                    + "Contraluz: Dot(dirección de la luz principal, dirección de vista normalizada) elevado al cubo; Main Light Direction, View Direction y Vertex Color no se vieron en cursada.");
                SgNode vertexColor = g.Node("VertexColorNode");
                SgNode vc = g.Node("SplitNode").In("In", vertexColor.Out());
                SgNode gradient = g.Node("LerpNode").In("A", colorBase.Port).In("B", colorPunta.Port).In("T", vc.Out("R"));
                SgNode randomCentered = g.Node("SubtractNode").In("A", vc.Out("A")).In("B", 0.5f);
                SgNode variation = g.Node("MultiplyNode").In("A", randomCentered.Out()).In("B", variacion.Port);
                SgNode tint = g.Node("AddNode").In("A", variation.Out()).In("B", 1f);
                SgNode colored = g.Node("MultiplyNode").In("A", gradient.Out()).In("B", tint.Out());
                leafColor = colored.Out();

                SgNode light = g.Node("MainLightDirectionNode");
                SgNode view = g.Node("ViewDirectionNode").Set("Space", "World");
                SgNode viewN = g.Node("NormalizeNode").In("In", view.Out());
                SgNode facing = g.Node("DotProductNode").In("A", light.Out("Direction")).In("B", viewN.Out());
                SgNode facingSat = g.Node("SaturateNode").In("In", facing.Out());
                SgNode facingPow = g.Node("PowerNode").In("A", facingSat.Out()).In("B", 3f);
                SgNode amount = g.Node("MultiplyNode").In("A", facingPow.Out()).In("B", contraluz.Port);
                SgNode atTips = g.Node("MultiplyNode").In("A", amount.Out()).In("B", vc.Out("R"));
                SgNode glow = g.Node("MultiplyNode").In("A", colorPunta.Port).In("B", atTips.Out());
                backLight = glow.Out();
            }

            // ------------------------------------------------------------------ 3 · Viento (vértices)
            SgPort windOffset;
            using (g.Group("3 · Viento (vértices)"))
            {
                g.Sticky("Viento global con aleteo",
                    "SGS_VientoDesplazamiento: fase = Dot(pos.xz, dir.xz) x Frecuencia + Tiempo x Velocidad; dos senos más la ráfaga, por la flexibilidad al cuadrado (la base no se mueve). "
                    + "Encima, un aleteo por tarjeta: Sine(Tiempo x 11 + azar de la tarjeta x 2 pi) x Amplitud Aleteo x fuerza del viento. Los globals los escribe la vista o WindGlobalsView.");
                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode vertexColor = g.Node("VertexColorNode");
                SgNode vc = g.Node("SplitNode").In("In", vertexColor.Out());
                SgNode force = g.Node("MultiplyNode").In("A", vientoFuerza.Port).In("B", amplitud.Port);
                SgNode gust = g.Node("MultiplyNode").In("A", vientoRafaga.Port).In("B", 0.6f);
                SgPort sway = g.SubGraph(viento,
                    ("Posicion", worldPos.Out()),
                    ("Direccion", vientoDireccion.Port),
                    ("Frecuencia", frecuencia.Port),
                    ("Velocidad", velocidad.Port),
                    ("Fuerza", force.Out()),
                    ("Rafaga", gust.Out()),
                    ("Flexibilidad", vc.Out("R")));

                SgNode time = g.Node("TimeNode");
                SgNode fast = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", 11f);
                SgNode seed = g.Node("MultiplyNode").In("A", vc.Out("A")).In("B", 6.2832f);
                SgNode phase = g.Node("AddNode").In("A", fast.Out()).In("B", seed.Out());
                SgNode sine = g.Node("SineNode").In("In", phase.Out());
                SgNode flutter0 = g.Node("MultiplyNode").In("A", sine.Out()).In("B", aleteo.Port);
                SgNode flutter1 = g.Node("MultiplyNode").In("A", flutter0.Out()).In("B", vientoFuerza.Port);
                SgNode flutter2 = g.Node("MultiplyNode").In("A", flutter1.Out()).In("B", vc.Out("R"));
                SgNode flutter = g.Node("MultiplyNode").In("A", vientoDireccion.Port).In("B", flutter2.Out());
                SgNode total = g.Node("AddNode").In("A", sway).In("B", flutter.Out());
                windOffset = total.Out();
            }

            // ------------------------------------------------------------------ 4 · Empuje
            SgPort pushOffset;
            using (g.Group("4 · Empuje"))
            {
                g.Sticky("El caminante abre un claro",
                    "Normalize(pos - empujador) en el plano XZ x saturate(1 - Distance / radio) x Fuerza Empuje x flexibilidad: las matas se apartan y se aplastan (componente hacia abajo). "
                    + "El radio viaja en _VFX_Empujador.w; con radio 0 (sin caminante) el Step lo apaga. Distance y Maximum no se vieron en cursada.");
                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode ws = g.Node("SplitNode").In("In", worldPos.Out());
                SgNode posXZ = g.Node("CombineNode").In("R", ws.Out("R")).In("G", 0f).In("B", ws.Out("B"));
                SgNode es = g.Node("SplitNode").In("In", empujador.Port);
                SgNode pusherXZ = g.Node("CombineNode").In("R", es.Out("R")).In("G", 0f).In("B", es.Out("B"));
                SgNode offset = g.Node("SubtractNode").In("A", posXZ.Out("RGB")).In("B", pusherXZ.Out("RGB"));
                SgNode distance = g.Node("DistanceNode").In("A", posXZ.Out("RGB")).In("B", pusherXZ.Out("RGB"));
                SgNode radius = g.Node("MaximumNode").In("A", es.Out("A")).In("B", 0.01f);
                SgNode ratio = g.Node("DivideNode").In("A", distance.Out()).In("B", radius.Out());
                SgNode inside = g.Node("OneMinusNode").In("In", ratio.Out());
                SgNode falloff = g.Node("SaturateNode").In("In", inside.Out());
                SgNode enabled = g.Node("StepNode").In("Edge", 0.001f).In("In", es.Out("A"));
                SgNode gated = g.Node("MultiplyNode").In("A", falloff.Out()).In("B", enabled.Out());
                SgNode vertexColor = g.Node("VertexColorNode");
                SgNode vc = g.Node("SplitNode").In("In", vertexColor.Out());
                SgNode k0 = g.Node("MultiplyNode").In("A", gated.Out()).In("B", fuerzaEmpuje.Port);
                SgNode k = g.Node("MultiplyNode").In("A", k0.Out()).In("B", vc.Out("R"));
                SgNode safe = g.Node("AddNode").In("A", offset.Out()).In("B", new Vector4(0.0001f, 0f, 0f, 0f));
                SgNode away = g.Node("NormalizeNode").In("In", safe.Out());
                SgNode side = g.Node("MultiplyNode").In("A", away.Out()).In("B", 0.8f);
                SgNode bent = g.Node("AddNode").In("A", side.Out()).In("B", new Vector4(0f, -0.6f, 0f, 0f));
                SgNode push = g.Node("MultiplyNode").In("A", bent.Out()).In("B", k.Out());
                pushOffset = push.Out();
            }

            // ------------------------------------------------------------------ 5 · Onda de explosión
            SgPort waveOffset;
            using (g.Group("5 · Onda de explosión"))
            {
                g.Sticky("Anillo que se aleja y decae",
                    "Radio del anillo = edad x Velocidad Onda (la edad la escribe la vista con el reloj de la estación). Perfil (Cosine(clamp((d - radio) / Ancho Onda) x pi) + 1) / 2, "
                    + "envolvente Exponential(-edad / Decaimiento Onda) y fuerza en _VFX_ImpulsoOrigen.w; empuja hacia afuera del origen. Cosine y Exponential no se vieron en cursada.");
                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode ws = g.Node("SplitNode").In("In", worldPos.Out());
                SgNode posXZ = g.Node("CombineNode").In("R", ws.Out("R")).In("G", 0f).In("B", ws.Out("B"));
                SgNode os = g.Node("SplitNode").In("In", impulsoOrigen.Port);
                SgNode originXZ = g.Node("CombineNode").In("R", os.Out("R")).In("G", 0f).In("B", os.Out("B"));
                SgNode distance = g.Node("DistanceNode").In("A", posXZ.Out("RGB")).In("B", originXZ.Out("RGB"));
                SgNode front = g.Node("MultiplyNode").In("A", impulsoTiempo.Port).In("B", velocidadOnda.Port);
                SgNode behind = g.Node("SubtractNode").In("A", distance.Out()).In("B", front.Out());
                SgNode scaled = g.Node("DivideNode").In("A", behind.Out()).In("B", anchoOnda.Port);
                SgNode clamped = g.Node("ClampNode").In("In", scaled.Out()).In("Min", -1f).In("Max", 1f);
                SgNode angle = g.Node("MultiplyNode").In("A", clamped.Out()).In("B", 3.14159f);
                SgNode cosine = g.Node("CosineNode").In("In", angle.Out());
                SgNode lifted = g.Node("AddNode").In("A", cosine.Out()).In("B", 1f);
                SgNode ring = g.Node("MultiplyNode").In("A", lifted.Out()).In("B", 0.5f);
                SgNode ageRatio = g.Node("DivideNode").In("A", impulsoTiempo.Port).In("B", decaimientoOnda.Port);
                SgNode negative = g.Node("MultiplyNode").In("A", ageRatio.Out()).In("B", -1f);
                SgNode envelope = g.Node("ExponentialNode").Set("exponentialBase", "BaseE").In("In", negative.Out());
                SgNode s0 = g.Node("MultiplyNode").In("A", ring.Out()).In("B", envelope.Out());
                SgNode s1 = g.Node("MultiplyNode").In("A", s0.Out()).In("B", os.Out("A"));
                SgNode s2 = g.Node("MultiplyNode").In("A", s1.Out()).In("B", amplitudOnda.Port);
                SgNode vertexColor = g.Node("VertexColorNode");
                SgNode vc = g.Node("SplitNode").In("In", vertexColor.Out());
                SgNode k = g.Node("MultiplyNode").In("A", s2.Out()).In("B", vc.Out("R"));
                SgNode outward = g.Node("SubtractNode").In("A", posXZ.Out("RGB")).In("B", originXZ.Out("RGB"));
                SgNode safe = g.Node("AddNode").In("A", outward.Out()).In("B", new Vector4(0.0001f, 0f, 0f, 0f));
                SgNode away = g.Node("NormalizeNode").In("In", safe.Out());
                SgNode bent = g.Node("AddNode").In("A", away.Out()).In("B", new Vector4(0f, -0.25f, 0f, 0f));
                SgNode wave = g.Node("MultiplyNode").In("A", bent.Out()).In("B", k.Out());
                waveOffset = wave.Out();
            }

            // ------------------------------------------------------------------ 6 · Quemado
            SgPort burntColor, burntAlpha, burntGlow, shrink;
            using (g.Group("6 · Quemado"))
            {
                g.Sticky("Se seca, se ennegrece y se deshace",
                    "Quemado 0..1 (lo escribe la vista por MaterialPropertyBlock): el color va a Color Seco y después a Color Carbon por dos Lerp; "
                    + "un Gradient Noise come el alfa (la hoja se deshace desde los huecos), el contraluz se apaga y la planta se encoge hacia la base (Encogido Quemado).");
                SgNode doubled = g.Node("MultiplyNode").In("A", quemado.Port).In("B", 2f);
                SgNode toDry = g.Node("SaturateNode").In("In", doubled.Out());
                SgNode dry = g.Node("LerpNode").In("A", leafColor).In("B", colorSeco.Port).In("T", toDry.Out());
                SgNode late = g.Node("SubtractNode").In("A", doubled.Out()).In("B", 1f);
                SgNode toCoal = g.Node("SaturateNode").In("In", late.Out());
                SgNode coal = g.Node("LerpNode").In("A", dry.Out()).In("B", colorCarbon.Port).In("T", toCoal.Out());
                burntColor = coal.Out();

                SgNode uv = g.Node("UVNode");
                SgNode noise = g.Node("GradientNoiseNode").In("UV", uv.Out()).In("Scale", 14f);
                SgNode lifted = g.Node("AddNode").In("A", noise.Out()).In("B", 0.25f);
                SgNode eaten = g.Node("SubtractNode").In("A", lifted.Out()).In("B", quemado.Port);
                SgNode sharp = g.Node("MultiplyNode").In("A", eaten.Out()).In("B", 5f);
                SgNode erosion = g.Node("SaturateNode").In("In", sharp.Out());
                SgNode alpha = g.Node("MultiplyNode").In("A", leafAlpha).In("B", erosion.Out());
                burntAlpha = alpha.Out();

                SgNode alive = g.Node("OneMinusNode").In("In", quemado.Port);
                SgNode glow = g.Node("MultiplyNode").In("A", backLight).In("B", alive.Out());
                burntGlow = glow.Out();

                SgNode shrinkAmount = g.Node("MultiplyNode").In("A", quemado.Port).In("B", encogido.Port);
                SgNode keep = g.Node("OneMinusNode").In("In", shrinkAmount.Out());
                shrink = keep.Out();
            }

            // ------------------------------------------------------------------ 7 · Salida
            using (g.Group("7 · Salida"))
            {
                g.Sticky("Suma en mundo y vuelta a objeto",
                    "Los tres desplazamientos (viento, empuje y onda) se suman en espacio de mundo a la posición del vértice; el Transform (no visto en cursada) vuelve a espacio objeto "
                    + "y el encogido del quemado escala Y hacia el pivote (la base). El fragmento recibe color, contraluz como emisión, alfa y el umbral Corte Alfa.");
                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode sum0 = g.Node("AddNode").In("A", windOffset).In("B", pushOffset);
                SgNode sum1 = g.Node("AddNode").In("A", sum0.Out()).In("B", waveOffset);
                SgNode displaced = g.Node("AddNode").In("A", worldPos.Out()).In("B", sum1.Out());
                SgNode toObject = g.Node("TransformNode")
                    .Set("conversion.from", "World").Set("conversion.to", "Object").Set("conversionType", "Position")
                    .In("In", displaced.Out());
                SgNode scale = g.Node("CombineNode").In("R", 1f).In("G", shrink).In("B", 1f);
                SgNode final = g.Node("MultiplyNode").In("A", toObject.Out()).In("B", scale.Out("RGB"));
                g.Vertex.Position(final.Out());

                g.Fragment.BaseColor(burntColor)
                    .Emission(burntGlow)
                    .Alpha(burntAlpha)
                    .AlphaClipThreshold(corteAlfa.Port)
                    .Smoothness(suavidad.Port)
                    .Metallic(g.Constant(0f));
            }

            SgReport report = g.Save();
            context.Log.Info("SH-TR-01: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
