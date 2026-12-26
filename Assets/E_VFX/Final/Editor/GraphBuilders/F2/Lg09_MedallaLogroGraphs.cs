// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-09 (n° 38): <c>Shaders/LG-09_Medalla.shadergraph</c>. URP Lit <b>opaco</b> con recorte (alpha clip), metálico,
    /// sobre <c>M_Medalla</c> (WP-17). El emblema no es una textura: se calcula con <c>SGS_Polar</c> y
    /// <c>SGS_FormaPorDistancia</c> (estrella, mira, llama, escudo o cruz según <c>_Emblema</c>); el relieve sale de la
    /// pendiente de esa forma (Normal From Height: derivadas en pantalla); el giro es una rotación de vértices con seno y
    /// coseno; aparece y se va con una disolución de borde brillante (<c>SGS_RuidoFBM</c> de Fase 1); un barrido de luz
    /// (<c>SGS_BandaBarrido</c>) la cruza. Checks de la semilla: V, D, T, X, subgrafos y notas: sí.
    /// </summary>
    public sealed class Lg09_MedallaLogroGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/LG-09_Medalla.shadergraph";

        public static readonly Color Bronze = new Color(0.56f, 0.30f, 0.14f, 1f);
        public static readonly Color Silver = new Color(0.78f, 0.80f, 0.84f, 1f);
        public static readonly Color Gold = new Color(1f, 0.70f, 0.22f, 1f);
        public static readonly Color EdgeGlow = new Color(1f, 0.82f, 0.45f, 1f);

        public string EffectCode => "LG-09";

        public void Build(IGraphBuildContext context)
        {
            string polar = F2Shared(context, F2SubGraphs.Polar);
            string forma = F2Shared(context, F2SubGraphs.FormaPorDistancia);
            string banda = F2Shared(context, F2SubGraphs.BandaBarrido);
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");

            SgGraph g = context.ShaderGraph(GraphPath,
                SgTarget.UrpLit(s => s.Opaque().AlphaClip(true).TwoSided(false).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty bronce, plata, oro, metalico, suavidadBase, relieve, brilloBarrido, anchoBarrido, emisionBase;
            using (g.Category("Metal"))
            {
                bronce = g.Color("Color Bronce", "_ColorBronce", Bronze, false);
                plata = g.Color("Color Plata", "_ColorPlata", Silver, false);
                oro = g.Color("Color Oro", "_ColorOro", Gold, false);
                metalico = g.Range("Metalico", "_Metalico", 0.95f, 0f, 1f);
                suavidadBase = g.Range("Suavidad Base", "_SuavidadBase", 0.72f, 0f, 1f);
                relieve = g.Range("Profundidad Relieve", "_ProfundidadRelieve", 0.04f, 0f, 0.2f);
                brilloBarrido = g.Float("Brillo Barrido", "_BrilloBarrido", 1.6f);
                anchoBarrido = g.Float("Ancho Barrido", "_AnchoBarrido", 0.22f);
                emisionBase = g.Float("Emision Base", "_EmisionBase", 0f);   // de noche el metal sin luz sale negro
            }

            SgProperty colorBorde, anchoBorde, escalaRuido;
            using (g.Category("Aparición"))
            {
                colorBorde = g.Color("Color Borde Aparicion", "_ColorBordeAparicion", EdgeGlow, true);
                anchoBorde = g.Range("Ancho Borde", "_AnchoBorde", 0.06f, 0.005f, 0.3f);
                escalaRuido = g.Float("Escala Ruido", "_EscalaRuido", 9f);
            }

            SgProperty nivel, emblema, giro, aparicion, barrido;
            using (g.Category("Dinámico (código)"))
            {
                nivel = g.Float("Nivel", "_Nivel", 2f);
                emblema = g.Float("Emblema", "_Emblema", 0f);
                giro = g.Float("Giro", "_Giro", 0f);
                aparicion = g.Range("Aparicion", "_Aparicion", 1f, 0f, 1f);
                barrido = g.Range("Barrido", "_Barrido", 0f, 0f, 1f);
            }

            SgPort posicionGirada, normalGirada, tangenteGirada;
            using (g.Group("1 · Giro de vértices"))
            {
                g.Sticky("Rotación sobre el eje vertical",
                    "Desplazamiento de vértices: x' = x cos(Giro) + z sin(Giro), z' = z cos(Giro) - x sin(Giro). La misma rotación "
                    + "se aplica a la normal y a la tangente para que la luz y el relieve giren con la medalla. Giro lo escribe la "
                    + "vista: una vuelta y media frenando, que termina de frente (0).");
                SgPort c = o.Cos(giro.Port);
                SgPort s = o.Sin(giro.Port);
                posicionGirada = RotateY(g, o, g.Node("PositionNode").Set("Space", "Object").Out(), c, s);
                normalGirada = RotateY(g, o, g.Node("NormalVectorNode").Set("Space", "Object").Out(), c, s);
                tangenteGirada = RotateY(g, o, g.Node("TangentVectorNode").Set("Space", "Object").Out(), c, s);
            }

            SgPort uv, centrado, radio;
            using (g.Group("2 · Coordenadas polares"))
            {
                g.Sticky("SGS_Polar sobre la cara",
                    "El UV0 de M_Medalla es planar: el círculo inscripto 0..1 es la cara (el dorso está espejado). SGS_Polar da el "
                    + "radio (0 en el centro, 1 en el borde) y las coordenadas centradas -1..1 que usan todas las formas del emblema; "
                    + "con radio mayor a 0,92 es el canto, sin emblema.");
                uv = g.Node("UVNode").Set("uvChannel", "UV0").Out();
                SgNode p = g.SubGraphNode(polar, ("Coordenadas UV", uv));
                centrado = p.Out("Centrado");
                radio = p.Out("Radio");
            }

            SgPort dEstrella, dMira, dLlama, dEscudo, dCruz, dAro;
            using (g.Group("3 · Formas del emblema"))
            {
                g.Sticky("Distancias con signo (SGS_FormaPorDistancia)",
                    "Cada emblema es una distancia con signo (negativa adentro): estrella de 5 puntas; mira = anillo unido a dos "
                    + "barras (Minimum = unión); llama = disco más estrella de 3 puntas; escudo = caja redondeada más un rombo (la "
                    + "caja girada 45° con suma y resta de coordenadas); cruz = dos cajas. Un aro fino enmarca todos.");
                SgNode estrella = g.SubGraphNode(forma, ("Posicion", centrado),
                    ("Radio Estrella", g.Constant(0.52f)), ("Puntas", g.Constant(5f)), ("Hundimiento", g.Constant(0.45f)),
                    ("Afilado", g.Constant(2f)), ("Radio Anillo", g.Constant(0.8f)), ("Grosor Anillo", g.Constant(0.045f)));
                dEstrella = estrella.Out("Estrella");
                dAro = estrella.Out("Anillo");

                SgNode barraV = g.SubGraphNode(forma, ("Posicion", centrado),
                    ("Medidas Caja", g.Constant(new Vector4(0.05f, 0.5f, 0f, 0f))), ("Redondeo", g.Constant(0.02f)),
                    ("Radio Anillo", g.Constant(0.34f)), ("Grosor Anillo", g.Constant(0.05f)));
                SgNode barraH = g.SubGraphNode(forma, ("Posicion", centrado),
                    ("Medidas Caja", g.Constant(new Vector4(0.5f, 0.05f, 0f, 0f))), ("Redondeo", g.Constant(0.02f)));
                dMira = o.Min(barraV.Out("Anillo"), o.Min(barraV.Out("Caja"), barraH.Out("Caja")));

                SgNode cs = o.Split(centrado);
                SgPort abajo = o.Combine2(cs.Out("R"), o.Add(cs.Out("G"), 0.16f));
                SgNode disco = g.SubGraphNode(forma, ("Posicion", abajo),
                    ("Radio Anillo", g.Constant(0f)), ("Grosor Anillo", g.Constant(0.27f)));
                SgPort arriba = o.Combine2(cs.Out("R"), o.Sub(cs.Out("G"), 0.04f));
                SgNode lengua = g.SubGraphNode(forma, ("Posicion", arriba),
                    ("Radio Estrella", g.Constant(0.5f)), ("Puntas", g.Constant(3f)), ("Hundimiento", g.Constant(0.3f)),
                    ("Afilado", g.Constant(2.5f)));
                dLlama = o.Min(disco.Out("Anillo"), lengua.Out("Estrella"));

                SgPort alto = o.Combine2(cs.Out("R"), o.Sub(cs.Out("G"), 0.1f));
                SgNode caja = g.SubGraphNode(forma, ("Posicion", alto),
                    ("Medidas Caja", g.Constant(new Vector4(0.34f, 0.24f, 0f, 0f))), ("Redondeo", g.Constant(0.08f)));
                SgPort bx = cs.Out("R");
                SgPort by = o.Add(cs.Out("G"), 0.1f);
                SgPort rombo = o.Combine2(o.Mul(o.Add(bx, by), 0.7071f), o.Mul(o.Sub(by, bx), 0.7071f));
                SgNode punta = g.SubGraphNode(forma, ("Posicion", rombo),
                    ("Medidas Caja", g.Constant(new Vector4(0.27f, 0.27f, 0f, 0f))), ("Redondeo", g.Constant(0.04f)));
                dEscudo = o.Min(caja.Out("Caja"), punta.Out("Caja"));

                SgNode cruzV = g.SubGraphNode(forma, ("Posicion", centrado),
                    ("Medidas Caja", g.Constant(new Vector4(0.13f, 0.42f, 0f, 0f))), ("Redondeo", g.Constant(0.04f)));
                SgNode cruzH = g.SubGraphNode(forma, ("Posicion", centrado),
                    ("Medidas Caja", g.Constant(new Vector4(0.42f, 0.13f, 0f, 0f))), ("Redondeo", g.Constant(0.04f)));
                dCruz = o.Min(cruzV.Out("Caja"), cruzH.Out("Caja"));
            }

            SgPort altura;
            using (g.Group("4 · Elegir emblema y altura"))
            {
                g.Sticky("Selección sin ramas",
                    "peso_k = 1 - Step(0,5, |Emblema - k|) vale 1 sólo para el emblema elegido (0 estrella, 1 mira, 2 llama, 3 "
                    + "escudo, 4 cruz); la distancia final es la suma de cada forma por su peso. La altura es Saturate(-d x 8): "
                    + "un bisel de un octavo del radio que sube hacia adentro; el aro suma su propio bisel; en el canto la altura es 0.");
                SgPort d = o.Mul(dEstrella, Peso(o, emblema.Port, 0f));
                d = o.Add(d, o.Mul(dMira, Peso(o, emblema.Port, 1f)));
                d = o.Add(d, o.Mul(dLlama, Peso(o, emblema.Port, 2f)));
                d = o.Add(d, o.Mul(dEscudo, Peso(o, emblema.Port, 3f)));
                d = o.Add(d, o.Mul(dCruz, Peso(o, emblema.Port, 4f)));
                SgPort hEmblema = o.Saturate(o.Mul(d, -8f));
                SgPort hAro = o.Saturate(o.Mul(dAro, -12f));
                SgPort cara = o.OneMinus(o.Step(0.92f, radio));
                altura = o.Mul(o.Max(hEmblema, hAro), cara);
            }

            SgPort relieveNormal;
            using (g.Group("5 · Relieve por derivadas"))
            {
                g.Sticky("Normal From Height",
                    "Normal From Height (no visto en cursada) toma la altura del emblema, mide cuánto cambia entre píxeles vecinos "
                    + "(derivadas en pantalla, ddx y ddy) y arma la normal en espacio tangente: el emblema calculado se ve en relieve "
                    + "con la luz de la escena sin ninguna textura. Profundidad Relieve regula la fuerza.");
                relieveNormal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent")
                    .In("In", altura).In("Strength", relieve.Port).Out();
            }

            SgPort colorNivel, colorBase, suavidad;
            using (g.Group("6 · Metal por nivel"))
            {
                g.Sticky("Bronce, plata u oro",
                    "Nivel 0, 1 o 2 elige el color con dos Lerp y Step (sin ramas). El campo queda más oscuro y el emblema más claro "
                    + "(Lerp por la altura), como una medalla acuñada; metálico casi 1 y suavidad alta para que refleje la luz al "
                    + "girar. Los colores son propiedades: la vista los copia de la config.");
                SgPort c1 = o.Lerp(bronce.Port, plata.Port, o.Step(0.5f, nivel.Port));
                colorNivel = o.Lerp(c1, oro.Port, o.Step(1.5f, nivel.Port));
                colorBase = o.Mul(colorNivel, o.Lerp(0.62f, 1.05f, altura));
                suavidad = o.Mul(suavidadBase.Port, o.Lerp(0.85f, 1f, altura));
            }

            SgPort barridoLuz;
            using (g.Group("7 · Barrido de luz"))
            {
                g.Sticky("SGS_BandaBarrido en diagonal",
                    "Una banda cruza la cara en diagonal (dirección 1,1) cuando Barrido va de 0 a 1; 0 y 1 dejan la medalla limpia. "
                    + "La banda por el color del nivel y por Brillo Barrido entra como emisión: el destello metálico que pide la "
                    + "ficha, independiente de la luz de la escena.");
                SgPort b = g.SubGraph(banda, ("Coordenadas UV", uv), ("Direccion", g.Constant(new Vector4(1f, 1f, 0f, 0f))),
                    ("Avance", barrido.Port), ("Ancho", anchoBarrido.Port), ("Suavidad", g.Constant(0.08f)));
                barridoLuz = o.Mul(o.Mul(colorNivel, b), brilloBarrido.Port);
            }

            SgPort recorte, emision, metalicoFinal;
            using (g.Group("8 · Disolución de aparición"))
            {
                g.Sticky("Borde brillante que aparece y se va",
                    "resto = ruido FBM + 0,02 - (1 - Aparicion) x 1,05: con Aparicion 1 todo queda (resto > 0), con 0 nada. Step da "
                    + "el recorte (Alpha, umbral 0,5) y una banda de Ancho Borde del lado visible se pinta con Color Borde Aparicion "
                    + "como emisión; con Aparicion 1 la banda se apaga.");
                SgPort ruido = g.SubGraph(fbm, ("Coordenadas UV", uv), ("Escala", escalaRuido.Port));
                SgPort resto = o.Sub(o.Add(ruido, 0.02f), o.Mul(o.OneMinus(aparicion.Port), 1.05f));
                recorte = o.Step(0f, resto);
                SgPort banda0 = o.OneMinus(o.Smoothstep(0f, anchoBorde.Port, resto));
                SgPort activa = o.OneMinus(o.Step(0.999f, aparicion.Port));
                SgPort borde = o.Mul(o.Mul(colorBorde.Port, banda0), activa);
                emision = o.Add(o.Add(borde, barridoLuz), o.Mul(colorBase, emisionBase.Port));
                // G2b C-22 (patrón C-21): el nodo de la propiedad se crea al pedir .Port; afuera de un grupo Save lo rechaza.
                metalicoFinal = metalico.Port;
            }

            g.Vertex.Position(posicionGirada).Normal(normalGirada).Tangent(tangenteGirada);
            g.Fragment.BaseColor(colorBase)
                .Metallic(metalicoFinal)
                .Smoothness(suavidad)
                .NormalTS(relieveNormal)
                .Emission(emision)
                .Alpha(recorte)
                .AlphaClipThreshold(g.Constant(0.5f));

            SgReport report = g.Save();
            context.Log.Info("LG-09: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        /// <summary>Gira un vector de espacio objeto alrededor de Y con el coseno y el seno dados.</summary>
        private static SgPort RotateY(SgGraph g, F2GraphOps o, SgPort vector, SgPort cos, SgPort sin)
        {
            SgNode v = o.Split(vector);
            SgPort x = o.Add(o.Mul(v.Out("R"), cos), o.Mul(v.Out("B"), sin));
            SgPort z = o.Sub(o.Mul(v.Out("B"), cos), o.Mul(v.Out("R"), sin));
            return o.Combine3(x, v.Out("G"), z);
        }

        /// <summary>1 si <paramref name="value"/> está a menos de 0,5 de <paramref name="k"/>, 0 si no.</summary>
        private static SgPort Peso(F2GraphOps o, SgPort value, float k)
        {
            return o.OneMinus(o.Step(0.5f, o.Abs(o.Sub(value, k))));
        }

        /// <summary>Ruta de un subgrafo F2 (WP-17); si falta, genera los siete con <see cref="F2SubGraphs.BuildAll"/>.</summary>
        private static string F2Shared(IGraphBuildContext context, string name)
        {
            try
            {
                return context.SharedSubGraph(name);
            }
            catch (InvalidOperationException)
            {
                context.Log.Warn("LG-09: falta " + name + "; se generan los subgrafos F2 (F2SubGraphs.BuildAll).");
                F2SubGraphs.BuildAll(context.Log);
                AssetDatabase.Refresh();
                return context.SharedSubGraph(name);
            }
        }
    }
}
