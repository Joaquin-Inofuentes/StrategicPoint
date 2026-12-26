// VFXFinal · WP-25b · contrato v2-SP
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects.SP
{
    /// <summary>
    /// SH-TR-01 · Vegetación con viento, variante SP (PED-W25-01): <c>Shaders/SP/SH-TR-01_VegetacionViento_SP.shadergraph</c>.
    /// Para los árboles y arbustos de Cuarteles (<c>P_Env_ArbolA/B</c>, <c>P_Env_Arbusto_*</c>, <c>ArbolDeTerreno</c>,
    /// <c>MatorralDeTerreno</c>), unos 1129 renderers. URP Lit opaco con "Allow Material Override", una cara (como el
    /// trimsheet original). El grafo de Fase 1 sigue en el showcase.
    /// <para>Diferencias con Fase 1: <b>sin hoja procedural</b> (el alfa es el de la textura del juego y sólo recorta si el
    /// material enciende <c>_AlphaClip</c>); la flexibilidad sale de la altura del vértice en el objeto (las mallas del juego no
    /// traen color de vértice) y el desfase por planta, de la posición del objeto; el quemado cambia color y encoge, pero no
    /// come el alfa; no hay contraluz.</para>
    /// Propiedades que escribe <c>ShTr01_VegetacionVientoView</c>: <c>_Quemado</c>, <c>_VelocidadOnda</c>,
    /// <c>_DecaimientoOnda</c>, <c>_AnchoOnda</c>, <c>_AmplitudOnda</c> y los globales <c>_VFX_Empujador</c>,
    /// <c>_VFX_ImpulsoOrigen</c>, <c>_VFX_ImpulsoTiempo</c>; <c>WindGlobalsView</c> pone <c>_VFX_VientoDireccion</c>,
    /// <c>_VFX_VientoFuerza</c> y <c>_VFX_VientoRafaga</c>.
    /// </summary>
    public sealed class ShTr01_VegetacionVientoSpGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = SpVariantContract.ShTr01Path;

        /// <summary>Altura (en unidades del objeto) a la que la planta ya se mueve entera; la base (y = 0) no se mueve.</summary>
        public const float DefaultFlexHeight = 5f;

        public string EffectCode => SpVariantContract.ShTr01;

        public void Build(IGraphBuildContext context)
        {
            string viento = context.SharedSubGraph(SharedSubGraphs.VientoDesplazamiento);
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s
                .Opaque().AlphaClip(false).TwoSided(false).CastShadows(true).AllowMaterialOverride(true)));

            SpGameSurface.Properties game = SpGameSurface.Declare(g, 0.25f);

            SgProperty frecuencia, velocidad, amplitud, aleteo, alturaFlexible, fuerzaEmpuje, velocidadOnda, decaimientoOnda, anchoOnda, amplitudOnda;
            using (g.Category("Animación"))
            {
                frecuencia = g.Range("Frecuencia Viento", "_FrecuenciaViento", 0.6f, 0.05f, 5f);
                velocidad = g.Range("Velocidad Viento", "_VelocidadViento", 1.5f, 0f, 8f);
                amplitud = g.Range("Amplitud Viento", "_AmplitudViento", 0.25f, 0f, 1f);
                aleteo = g.Range("Amplitud Aleteo", "_AmplitudAleteo", 0.02f, 0f, 0.1f);
                alturaFlexible = g.Range("Altura Flexible", "_AlturaFlexible", DefaultFlexHeight, 0.1f, 30f);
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
                encogido = g.Range("Encogido Quemado", "_EncogidoQuemado", 0.25f, 0f, 1f);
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

            SpGameSurface.Sample surface = SpGameSurface.Read(g, game, "1 · Superficie del juego");

            // ------------------------------------------------------------------ 2 · Flexibilidad
            SgPort flex, seed;
            using (g.Group("2 · Flexibilidad sin color de vértice"))
            {
                g.Sticky("Altura del vértice y azar por planta",
                    "Las mallas del juego no traen color de vértice: flexibilidad = saturate(y del vértice en el objeto / Altura " +
                    "Flexible); la base no se mueve y la copa sí. El azar por planta sale de la posición del objeto: Fraction(Dot(" +
                    "xz, (0,137; 0,291)) x 43,7). Object y Fraction no se vieron en cursada: Object da el pivote en mundo y Fraction " +
                    "se queda con la parte decimal, un número distinto para cada árbol.");
                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                SgNode split = g.Node("SplitNode").In("In", position.Out());
                SgNode ratio = g.Node("DivideNode").In("A", split.Out("G")).In("B", alturaFlexible.Port);
                flex = g.Node("SaturateNode").In("In", ratio.Out()).Out();

                SgNode pivot = g.Node("ObjectNode");
                SgNode ps = g.Node("SplitNode").In("In", pivot.Out("Position"));
                SgNode xz = g.Node("CombineNode").In("R", ps.Out("R")).In("G", ps.Out("B"));
                SgNode dot = g.Node("DotProductNode").In("A", xz.Out("RG")).In("B", new Vector4(0.137f, 0.291f, 0f, 0f));
                SgNode spread = g.Node("MultiplyNode").In("A", dot.Out()).In("B", 43.7f);
                seed = g.Node("FractionNode").In("In", spread.Out()).Out();
            }

            // ------------------------------------------------------------------ 3 · Viento
            SgPort windOffset;
            using (g.Group("3 · Viento (vértices)"))
            {
                g.Sticky("Viento global con aleteo por planta",
                    "SGS_VientoDesplazamiento: fase = Dot(pos.xz, dir.xz) x Frecuencia + Tiempo x Velocidad; dos senos más la ráfaga " +
                    "por la flexibilidad al cuadrado. Encima, un aleteo: Sine(Tiempo x 11 + azar x 2 pi) x Amplitud Aleteo x fuerza " +
                    "del viento x flexibilidad. Sine no se vio en cursada. Los globals los escribe WindGlobalsView (y la vista por bloque).");
                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode force = g.Node("MultiplyNode").In("A", vientoFuerza.Port).In("B", amplitud.Port);
                SgNode gust = g.Node("MultiplyNode").In("A", vientoRafaga.Port).In("B", 0.6f);
                SgPort sway = g.SubGraph(viento,
                    ("Posicion", worldPos.Out()),
                    ("Direccion", vientoDireccion.Port),
                    ("Frecuencia", frecuencia.Port),
                    ("Velocidad", velocidad.Port),
                    ("Fuerza", force.Out()),
                    ("Rafaga", gust.Out()),
                    ("Flexibilidad", flex));

                SgNode time = g.Node("TimeNode");
                SgNode fast = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", 11f);
                SgNode phaseSeed = g.Node("MultiplyNode").In("A", seed).In("B", 6.2832f);
                SgNode phase = g.Node("AddNode").In("A", fast.Out()).In("B", phaseSeed.Out());
                SgNode sine = g.Node("SineNode").In("In", phase.Out());
                SgNode flutter0 = g.Node("MultiplyNode").In("A", sine.Out()).In("B", aleteo.Port);
                SgNode flutter1 = g.Node("MultiplyNode").In("A", flutter0.Out()).In("B", vientoFuerza.Port);
                SgNode flutter2 = g.Node("MultiplyNode").In("A", flutter1.Out()).In("B", flex);
                SgNode flutter = g.Node("MultiplyNode").In("A", vientoDireccion.Port).In("B", flutter2.Out());
                windOffset = g.Node("AddNode").In("A", sway).In("B", flutter.Out()).Out();
            }

            // ------------------------------------------------------------------ 4 · Empuje
            SgPort pushOffset;
            using (g.Group("4 · Empuje"))
            {
                g.Sticky("El caminante abre un claro",
                    "Normalize(pos - empujador) en el plano XZ x saturate(1 - Distance / radio) x Fuerza Empuje x flexibilidad: la " +
                    "planta se aparta y se aplasta. El radio viaja en _VFX_Empujador.w; con radio 0 (sin caminante) el Step lo apaga. " +
                    "Distance y Maximum no se vieron en cursada.");
                SgNode worldPos = g.Node("PositionNode").Set("Space", "World");
                SgNode ws = g.Node("SplitNode").In("In", worldPos.Out());
                SgNode posXZ = g.Node("CombineNode").In("R", ws.Out("R")).In("G", 0f).In("B", ws.Out("B"));
                SgNode es = g.Node("SplitNode").In("In", empujador.Port);
                SgNode pusherXZ = g.Node("CombineNode").In("R", es.Out("R")).In("G", 0f).In("B", es.Out("B"));
                SgNode offset = g.Node("SubtractNode").In("A", posXZ.Out("RGB")).In("B", pusherXZ.Out("RGB"));
                SgNode distance = g.Node("DistanceNode").In("A", posXZ.Out("RGB")).In("B", pusherXZ.Out("RGB"));
                SgNode radius = g.Node("MaximumNode").In("A", es.Out("A")).In("B", 0.01f);
                SgNode ratio = g.Node("DivideNode").In("A", distance.Out()).In("B", radius.Out());
                SgNode falloff = g.Node("SaturateNode").In("In", g.Node("OneMinusNode").In("In", ratio.Out()).Out());
                SgNode enabled = g.Node("StepNode").In("Edge", 0.001f).In("In", es.Out("A"));
                SgNode gated = g.Node("MultiplyNode").In("A", falloff.Out()).In("B", enabled.Out());
                SgNode k0 = g.Node("MultiplyNode").In("A", gated.Out()).In("B", fuerzaEmpuje.Port);
                SgNode k = g.Node("MultiplyNode").In("A", k0.Out()).In("B", flex);
                SgNode safe = g.Node("AddNode").In("A", offset.Out()).In("B", new Vector4(0.0001f, 0f, 0f, 0f));
                SgNode away = g.Node("NormalizeNode").In("In", safe.Out());
                SgNode side = g.Node("MultiplyNode").In("A", away.Out()).In("B", 0.8f);
                SgNode bent = g.Node("AddNode").In("A", side.Out()).In("B", new Vector4(0f, -0.6f, 0f, 0f));
                pushOffset = g.Node("MultiplyNode").In("A", bent.Out()).In("B", k.Out()).Out();
            }

            // ------------------------------------------------------------------ 5 · Onda de explosión
            SgPort waveOffset;
            using (g.Group("5 · Onda de explosión"))
            {
                g.Sticky("Anillo que se aleja y decae",
                    "Radio del anillo = edad x Velocidad Onda (la edad la escribe la vista). Perfil (Cosine(clamp((d - radio) / Ancho " +
                    "Onda) x pi) + 1) / 2, envolvente Exponential(-edad / Decaimiento Onda) y fuerza en _VFX_ImpulsoOrigen.w; empuja " +
                    "hacia afuera del origen por la flexibilidad. Cosine, Exponential, Distance y Clamp: los dos primeros no se vieron en cursada.");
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
                SgNode ring = g.Node("MultiplyNode").In("A", g.Node("AddNode").In("A", cosine.Out()).In("B", 1f).Out()).In("B", 0.5f);
                SgNode ageRatio = g.Node("DivideNode").In("A", impulsoTiempo.Port).In("B", decaimientoOnda.Port);
                SgNode negative = g.Node("MultiplyNode").In("A", ageRatio.Out()).In("B", -1f);
                SgNode envelope = g.Node("ExponentialNode").Set("exponentialBase", "BaseE").In("In", negative.Out());
                SgNode s0 = g.Node("MultiplyNode").In("A", ring.Out()).In("B", envelope.Out());
                SgNode s1 = g.Node("MultiplyNode").In("A", s0.Out()).In("B", os.Out("A"));
                SgNode s2 = g.Node("MultiplyNode").In("A", s1.Out()).In("B", amplitudOnda.Port);
                SgNode k = g.Node("MultiplyNode").In("A", s2.Out()).In("B", flex);
                SgNode outward = g.Node("SubtractNode").In("A", posXZ.Out("RGB")).In("B", originXZ.Out("RGB"));
                SgNode safe = g.Node("AddNode").In("A", outward.Out()).In("B", new Vector4(0.0001f, 0f, 0f, 0f));
                SgNode away = g.Node("NormalizeNode").In("In", safe.Out());
                SgNode bent = g.Node("AddNode").In("A", away.Out()).In("B", new Vector4(0f, -0.25f, 0f, 0f));
                waveOffset = g.Node("MultiplyNode").In("A", bent.Out()).In("B", k.Out()).Out();
            }

            // ------------------------------------------------------------------ 6 · Quemado
            SgPort burntColor, shrink;
            using (g.Group("6 · Quemado"))
            {
                g.Sticky("Se seca, se ennegrece y se encoge",
                    "Quemado 0..1 (lo escribe la vista por MaterialPropertyBlock): el color del juego va a Color Seco y después a " +
                    "Color Carbon por dos Lerp, y la planta se encoge hacia la base (Encogido Quemado). A diferencia de Fase 1 no " +
                    "come el alfa: el alfa es del juego y lo usa TransparenciaDeOclusores para fundir el árbol que tapa al soldado.");
                SgNode doubled = g.Node("MultiplyNode").In("A", quemado.Port).In("B", 2f);
                SgNode toDry = g.Node("SaturateNode").In("In", doubled.Out());
                SgNode dry = g.Node("LerpNode").In("A", surface.Albedo).In("B", colorSeco.Port).In("T", toDry.Out());
                SgNode toCoal = g.Node("SaturateNode").In("In", g.Node("SubtractNode").In("A", doubled.Out()).In("B", 1f).Out());
                burntColor = g.Node("LerpNode").In("A", dry.Out()).In("B", colorCarbon.Port).In("T", toCoal.Out()).Out();
                SgNode shrinkAmount = g.Node("MultiplyNode").In("A", quemado.Port).In("B", encogido.Port);
                shrink = g.Node("OneMinusNode").In("In", shrinkAmount.Out()).Out();
            }

            // ------------------------------------------------------------------ 7 · Salida
            using (g.Group("7 · Salida"))
            {
                g.Sticky("Suma en mundo y vuelta a objeto",
                    "Viento, empuje y onda se suman en espacio de mundo a la posición del vértice; Transform (no visto en cursada) " +
                    "vuelve a espacio objeto y el encogido escala Y hacia el pivote. El fragmento recibe el color quemado, la normal " +
                    "y la Suavidad del juego (lo carbonizado baja a 0,05) y el alfa y el umbral de recorte del juego (SpGameSurface).");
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

                SgNode smooth = g.Node("LerpNode").In("A", game.Smoothness.Port).In("B", 0.05f).In("T", quemado.Port);
                g.Fragment.BaseColor(burntColor)
                    .NormalTS(surface.Normal)
                    .Smoothness(smooth.Out())
                    .Metallic(game.Metallic.Port);
                SpGameSurface.ConnectAlpha(g, game, surface);
            }

            SgReport report = g.Save();
            context.Log.Info("SH-TR-01 SP: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
