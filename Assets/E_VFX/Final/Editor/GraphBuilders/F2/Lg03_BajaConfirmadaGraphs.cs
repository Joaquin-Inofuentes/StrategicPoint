// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-03 · Baja confirmada (ficha 32, plan2 anexo D): dos Shader Graph de URP Unlit transparentes.
    /// <list type="bullet">
    /// <item><c>Shaders/LG-03_AnilloBaja.shadergraph</c> sobre <c>M_Anillo_Suelo</c>: <b>desplazamiento de vértices</b> (cada
    /// vértice se aleja del centro con <c>_Avance</c> y sube con <c>sin(ángulo x Ondas + tiempo)</c>), anillo por distancia
    /// (<c>SGS_FormaPorDistancia</c>) y borde que se deshace con ruido.</item>
    /// <item><c>Shaders/LG-03_PuntajeFlotante.shadergraph</c> sobre <c>M_Quad_Camara</c>: el puntaje sin textura de letras,
    /// con <c>SGS_SieteSegmentos</c> (W17) calculando cada dígito de <c>_Valor</c>; el signo "+" con dos barras; sube por
    /// vértices en mundo con <c>_Altura</c>.</item>
    /// </list>
    /// Checks del seed: V sí (Position conectado en los dos), D sí (_Avance, _Valor, _Altura, _Opacidad, _Color por código),
    /// T sí (Sine, Cosine), X sí (Combine, Length en el subgrafo, resta de vectores), subgraphs sí, sticky notes en cada
    /// grupo. Necesita los subgrafos de la forja F2 (<c>F2Forja.BuildAll</c>) ya generados.
    /// </summary>
    public sealed class Lg03_BajaConfirmadaGraphs : IEffectGraphBuilder
    {
        public const string RingGraphPath = "Shaders/LG-03_AnilloBaja.shadergraph";
        public const string ScoreGraphPath = "Shaders/LG-03_PuntajeFlotante.shadergraph";

        private const float Tau = 6.2831853f;

        /// <summary>Radios de la malla <c>M_Anillo_Suelo</c> (W17): la UV.y va de 0 en el interior a 1 en el exterior.</summary>
        private const float MeshInnerRadius = 0.6f;
        private const float MeshOuterRadius = 1.0f;

        public string EffectCode => "LG-03";

        public void Build(IGraphBuildContext context)
        {
            SgReport ring = BuildRing(context);
            context.Log.Info("LG-03: " + RingGraphPath + " " + ring.Nodes + " nodos, " + ring.Groups + " grupos, " + ring.Errors + " errores.");
            SgReport score = BuildScore(context);
            context.Log.Info("LG-03: " + ScoreGraphPath + " " + score.Nodes + " nodos, " + score.Groups + " grupos, " + score.Errors + " errores.");
        }

        // ================================================================== anillo

        private static SgReport BuildRing(IGraphBuildContext context)
        {
            string forma = context.SharedSubGraph(F2SubGraphs.FormaPorDistancia);
            SgGraph g = context.ShaderGraph(RingGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty avance, color, opacidad;
            using (g.Category("Dinámico (código)"))
            {
                avance = g.Range("Avance", Lg03BajaView.ProgressProperty, 0f, 0f, 1f);
                color = g.Color("Color Anillo", Lg03BajaView.ColorProperty, new Color(2.2f, 0.12f, 0.08f, 1f), true);
                opacidad = g.Range("Opacidad", Lg03BajaView.OpacityProperty, 0f, 0f, 1f);
            }

            SgProperty radioInicial, radioFinal, ondas, alturaOnda, velocidadOnda, grosor, escalaRuido, deshecho;
            using (g.Category("Forma"))
            {
                radioInicial = g.Float("Radio Inicial", Lg03BajaView.StartRadiusProperty, 0.35f);
                radioFinal = g.Float("Radio Final", Lg03BajaView.EndRadiusProperty, 1.6f);
                ondas = g.Float("Ondas", "_Ondas", 8f);
                alturaOnda = g.Range("Altura Onda", "_AlturaOnda", 0.08f, 0f, 0.5f);
                velocidadOnda = g.Range("Velocidad Onda", "_VelocidadOnda", 7f, 0f, 20f);
                grosor = g.Range("Grosor Anillo", "_GrosorAnillo", 0.07f, 0.01f, 0.2f);
                escalaRuido = g.Range("Escala Ruido", "_EscalaRuido", 3f, 0.5f, 10f);
                deshecho = g.Range("Borde Deshecho", "_BordeDeshecho", 0.8f, 0f, 1f);
            }

            SgPort cosA, sinA, angulo, radioMalla;
            using (g.Group("1 · Ángulo y radio de la malla"))
            {
                g.Sticky("Coordenadas del anillo sin polares",
                    "M_Anillo_Suelo (forja F2) trae la UV ya en polares: UV.x = ángulo / 2pi y UV.y = 0 en el borde interior y 1 "
                    + "en el exterior. Ángulo = UV.x x 2pi; Cosine y Sine de ese ángulo dan la dirección de cada vértice y el "
                    + "radio de la malla es Lerp(0,6; 1,0; UV.y).");
                SgNode uv = g.Node("UVNode");
                SgNode split = o.Split(uv.Out());
                angulo = o.Mul(split.Out("R"), Tau);
                cosA = o.Cos(angulo);
                sinA = o.Sin(angulo);
                radioMalla = o.Lerp(MeshInnerRadius, MeshOuterRadius, split.Out("G"));
            }

            SgPort finalPosition;
            using (g.Group("2 · Desplazamiento de vértices"))
            {
                g.Sticky("El anillo se abre y ondula",
                    "Cada vértice se aleja del centro: x y z se multiplican por la escala Lerp(Radio Inicial, Radio Final, 1 - (1 - "
                    + "Avance)^2), que sale rápido y frena. Además sube (0,5 + 0,5 sin(ángulo x Ondas + Tiempo x Velocidad Onda)) x "
                    + "Altura Onda x (1 - Avance): ocho crestas que corren y se aplanan al final. Nunca baja del suelo.");
                SgNode pos = g.Node("PositionNode").Set("Space", "Object");
                SgNode p = o.Split(pos.Out());
                SgPort keep = o.OneMinus(avance.Port);
                SgPort ease = o.OneMinus(o.Mul(keep, keep));
                SgPort escala = o.Lerp(radioInicial.Port, radioFinal.Port, ease);
                SgPort fase = o.Add(o.Mul(angulo, ondas.Port), o.Mul(o.Time(), velocidadOnda.Port));
                SgPort onda01 = o.Add(o.Mul(o.Sin(fase), 0.5f), 0.5f);
                SgPort subida = o.Mul(o.Mul(onda01, alturaOnda.Port), keep);
                finalPosition = o.Combine3(o.Mul(p.Out("R"), escala), o.Add(p.Out("G"), subida), o.Mul(p.Out("B"), escala));
            }

            SgPort mascaraAnillo, distanciaAnillo;
            using (g.Group("3 · Anillo por distancia"))
            {
                g.Sticky("Forma por distancia al borde",
                    "SGS_FormaPorDistancia recibe el punto (radio de la malla, 0): su salida Anillo es la distancia con signo al "
                    + "círculo de radio 0,8 menos el Grosor Anillo, y MascaraAnillo la convierte en una banda nítida con antialias. "
                    + "Es la misma forma que usan LG-01 y LG-09; acá en la corona de la malla.");
                SgPort punto = o.Combine2(radioMalla, 0f);
                SgNode forms = g.SubGraphNode(forma,
                    ("Posicion", punto),
                    ("Radio Anillo", g.Constant(0.8f)),
                    ("Grosor Anillo", grosor.Port),
                    ("Suavidad", g.Constant(0.05f)));
                mascaraAnillo = forms.Out("MascaraAnillo");
                distanciaAnillo = forms.Out("Anillo");
            }

            SgPort conservar, brilloBorde;
            using (g.Group("4 · Borde que se deshace"))
            {
                g.Sticky("Ruido sobre el círculo, sin costura",
                    "El ruido se lee en (cos, sin) del ángulo x Escala Ruido (más la UV.y): como es un círculo, no hay costura en "
                    + "ángulo 0. Umbral = Avance x Borde Deshecho; lo que queda por debajo se borra con Smoothstep y lo que está "
                    + "justo encima brilla (brasa del borde). Con Avance 0 no se borra nada.");
                SgNode uv = g.Node("UVNode");
                SgNode split = o.Split(uv.Out());
                SgPort ruidoUv = o.Combine2(o.Mul(cosA, escalaRuido.Port), o.Add(o.Mul(sinA, escalaRuido.Port), split.Out("G")));
                SgNode ruido = g.Node("NoiseNode").In("UV", ruidoUv).In("Scale", 6f);
                SgPort umbral = o.Mul(avance.Port, deshecho.Port);
                conservar = o.Smoothstep(o.Sub(umbral, 0.05f), o.Add(umbral, 0.05f), ruido.Out());
                SgPort cerca = o.OneMinus(o.Smoothstep(0f, 0.12f, o.Sub(ruido.Out(), umbral)));
                brilloBorde = o.Mul(cerca, o.Step(0.001f, umbral));
            }

            using (g.Group("5 · Color y alfa"))
            {
                g.Sticky("Rojo de baja con halo",
                    "Color = Color Anillo x (1 + 2 x brillo del borde + halo); el halo es 1 - Saturate(distancia al anillo / 0,15) "
                    + "y da un resplandor suave a los costados de la banda. Alfa = banda x lo que no se deshizo x Opacidad x alfa "
                    + "del color. La vista escribe Opacidad: en 0 el anillo no se ve.");
                SgPort halo = o.OneMinus(o.Saturate(o.Div(o.Abs(distanciaAnillo), 0.15f)));
                SgPort alfaHalo = o.Mul(halo, 0.35f);
                SgPort forma2 = o.Max(mascaraAnillo, alfaHalo);
                SgPort realce = o.Add(1f, o.Add(o.Mul(brilloBorde, 2f), halo));
                SgPort rgb = o.Mul(color.Port, realce);
                SgNode colorSplit = o.Split(color.Port);
                SgPort alfa = o.Mul(o.Mul(o.Mul(forma2, conservar), opacidad.Port), colorSplit.Out("A"));
                g.Vertex.Position(finalPosition);
                g.Fragment.BaseColor(rgb).Alpha(alfa);
            }

            return g.Save();
        }

        // ================================================================== puntaje

        private static SgReport BuildScore(IGraphBuildContext context)
        {
            string siete = context.SharedSubGraph(F2SubGraphs.SieteSegmentos);
            SgGraph g = context.ShaderGraph(ScoreGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZWrite(SgZWrite.Off).ZTest(SgZTest.Always).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty valor, altura, opacidad, color;
            using (g.Category("Dinámico (código)"))
            {
                valor = g.Float("Valor", Lg03BajaView.ValueProperty, 100f);
                altura = g.Float("Altura", Lg03BajaView.HeightProperty, 0f);
                opacidad = g.Range("Opacidad", Lg03BajaView.OpacityProperty, 0f, 0f, 1f);
                color = g.Color("Color Puntaje", Lg03BajaView.ColorProperty, new Color(2f, 0.18f, 0.12f, 1f), true);
            }

            SgProperty grosor, inclinacion, signo;
            using (g.Category("Forma"))
            {
                grosor = g.Range("Grosor", "_Grosor", 0.14f, 0.05f, 0.25f);
                inclinacion = g.Range("Inclinacion", "_Inclinacion", 0.12f, 0f, 0.3f);
                signo = g.Range("Mostrar Signo", Lg03BajaView.ShowSignProperty, 1f, 0f, 1f);
            }

            SgPort celda, xCelda, yCelda;
            using (g.Group("1 · Celdas"))
            {
                g.Sticky("Cuatro celdas: signo y tres dígitos",
                    "El quad se parte en 4 celdas a lo ancho: celda = Floor(UV.x x 4) y la UV de cada celda es (Fraction(UV.x x 4), "
                    + "UV.y). Inclinacion corre la x según la altura (x - Inclinacion x (y - 0,5)) para que los números se lean "
                    + "en cursiva, como un marcador.");
                SgNode uv = g.Node("UVNode");
                SgNode split = o.Split(uv.Out());
                SgPort u4 = o.Mul(split.Out("R"), (float)Lg03BajaView.ScoreCells);
                celda = o.Floor(u4);
                yCelda = split.Out("G");
                xCelda = o.Sub(o.Fraction(u4), o.Mul(inclinacion.Port, o.Sub(yCelda, 0.5f)));
            }

            SgPort digito;
            using (g.Group("2 · Dígitos de siete segmentos"))
            {
                g.Sticky("Cifra calculada, sin textura de letras",
                    "SGS_SieteSegmentos (forja F2) saca la cifra de Valor en la Posicion Digito pedida: Modulo(Floor(Valor / 10^pos), "
                    + "10) y la dibuja con siete barras. Posicion Digito = 3 - celda (celda 3 = unidades, 2 = decenas, 1 = centenas). "
                    + "Con Ceros Izquierda en 0 los ceros de adelante quedan apagados; la celda 0 es sólo del signo.");
                SgPort posicion = o.Sub(3f, celda);
                SgPort uvCelda = o.Combine2(xCelda, yCelda);
                SgNode seg = g.SubGraphNode(siete,
                    ("Numero", valor.Port),
                    ("Posicion Digito", posicion),
                    ("Coordenadas UV", uvCelda),
                    ("Grosor", grosor.Port),
                    ("Ceros Izquierda", g.Constant(0f)));
                digito = o.Mul(seg.Out("Digito"), o.Step(1f, celda));
            }

            SgPort mas;
            using (g.Group("3 · Signo más"))
            {
                g.Sticky("El + se ubica delante de la primera cifra",
                    "Cifras = 1 + Step(10, Valor redondeado) + Step(100, Valor redondeado); el signo va en la celda 3 - Cifras, así "
                    + "\"+7\", \"+42\" y \"+100\" quedan pegados al número. Son dos barras (F2GraphOps.Rect) del mismo grosor que "
                    + "los segmentos. Mostrar Signo = 0 lo apaga: en metros no hay signo.");
                SgPort redondeado = o.Floor(o.Add(valor.Port, 0.5f));
                SgPort cifras = o.Add(1f, o.Add(o.Step(10f, redondeado), o.Step(100f, redondeado)));
                SgPort celdaSigno = o.Sub(3f, cifras);
                SgPort esCelda = o.Step(o.Abs(o.Sub(celda, celdaSigno)), 0.5f);
                SgPort medio = o.Mul(grosor.Port, 0.5f);
                SgPort horizontal = o.Rect(xCelda, yCelda, 0.5f, 0.5f, 0.32f, medio);
                SgPort vertical = o.Rect(xCelda, yCelda, 0.5f, 0.5f, medio, 0.24f);
                mas = o.Mul(o.Mul(o.Max(horizontal, vertical), esCelda), signo.Port);
            }

            SgPort posicionFinal;
            using (g.Group("4 · Subida por vértices"))
            {
                g.Sticky("Altura en mundo, no en objeto",
                    "El quad mira a la cámara (lo gira la vista), así que su eje Y local no es el de arriba. La posición se pasa a "
                    + "mundo, se le suma (0, Altura, 0) y se vuelve a objeto con Transform: el número sube derecho aunque la cámara "
                    + "esté inclinada. La vista agranda los límites del renderer para que no se recorte.");
                SgNode posMundo = g.Node("PositionNode").Set("Space", "World");
                SgPort subida = o.Combine3(0f, altura.Port, 0f);
                SgPort desplazada = o.Add(posMundo.Out(), subida);
                SgNode aObjeto = g.Node("TransformNode")
                    .Set("conversion.from", "World").Set("conversion.to", "Object").Set("conversionType", "Position")
                    .In("In", desplazada);
                posicionFinal = aObjeto.Out();
            }

            using (g.Group("5 · Color y alfa"))
            {
                g.Sticky("Número nítido con brillo",
                    "Máscara = Maximum(dígitos, signo). El color HDR de la propiedad hace brillar el número con el bloom; el alfa "
                    + "es máscara x Opacidad x alfa del color. Sin prueba de profundidad (ZTest Always): el número no se esconde "
                    + "detrás del cuerpo del caído, y dura poco (se desvanece en 1,2 s).");
                SgPort mascara = o.Max(digito, mas);
                SgNode colorSplit = o.Split(color.Port);
                SgPort alfa = o.Mul(o.Mul(mascara, opacidad.Port), colorSplit.Out("A"));
                g.Vertex.Position(posicionFinal);
                g.Fragment.BaseColor(color.Port).Alpha(alfa);
            }

            return g.Save();
        }
    }
}
