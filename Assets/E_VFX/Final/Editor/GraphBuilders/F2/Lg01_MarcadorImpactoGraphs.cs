// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Grafo de LG-01 (semilla: <c>Shaders/LG-01_MarcadorImpacto.shadergraph</c>). URP Unlit, transparente aditivo, dos
    /// caras, sin prueba ni escritura de profundidad (se dibuja delante de todo, sobre <c>M_Quad_Camara</c>). Cuatro marcas
    /// en polares: <c>SGS_Polar</c> da ángulo y radio, el ángulo se pliega en cuatro con Fraction y se vuelve a cartesianas
    /// con seno y coseno, y cada marca es una caja redondeada de <c>SGS_FormaPorDistancia</c> cuyo centro se aleja con
    /// <c>_Avance</c>. Las propiedades que escribe la vista son las constantes de <see cref="Lg01_MarcadorImpactoView"/>.
    /// </summary>
    public sealed class Lg01_MarcadorImpactoGraphs : IEffectGraphBuilder
    {
        public const string ShaderRelative = "Shaders/LG-01_MarcadorImpacto.shadergraph";
        public const string ShaderAssetPath = "Assets/E_VFX/Final/" + ShaderRelative;

        /// <summary>Cuartos de vuelta en radianes (2 pi / 4): el ancho angular de cada marca plegada.</summary>
        public const float QuarterTurn = 1.5707964f;

        public string EffectCode => "LG-01";

        public void Build(IGraphBuildContext context)
        {
            SgReport report = BuildShader(context);
            context.Log.Info("LG-01: " + ShaderRelative + " " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        private static SgReport BuildShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(ShaderRelative, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Additive).TwoSided(true).ZTest(SgZTest.Always).ZWrite(SgZWrite.Off)
                .CastShadows(false).ReceiveShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty advance, color, scale, spin;
            using (g.Category("Dinámico (código)"))
            {
                advance = g.Range("Avance", Lg01_MarcadorImpactoView.AdvanceProperty, 0f, 0f, 1f);
                // G2b (Integrador, C-05): "Color"/"_Color" son nombre y referencia por defecto (SgGraph.Save los rechaza).
                color = g.Color("Color Marcador", Lg01_MarcadorImpactoView.ColorProperty, new Color(1.6f, 1.6f, 1.6f, 1f), true);
                scale = g.Float("Escala", Lg01_MarcadorImpactoView.ScaleProperty, 1f);
                spin = g.Float("Giro", Lg01_MarcadorImpactoView.SpinProperty, 0.7854f);
            }

            SgProperty inner, travel, length, width, soft, fadeStart;
            using (g.Category("Forma"))
            {
                inner = g.Range("Radio Interior", "_RadioInterior", 0.28f, 0.05f, 0.6f);
                travel = g.Range("Recorrido", "_Recorrido", 0.18f, 0f, 0.4f);
                length = g.Range("Largo Marca", "_LargoMarca", 0.26f, 0.05f, 0.4f);
                width = g.Range("Ancho Marca", "_AnchoMarca", 0.05f, 0.01f, 0.15f);
                soft = g.Range("Suavidad", "_Suavidad", 0.012f, 0.002f, 0.05f);
                fadeStart = g.Range("Inicio Apagado", "_InicioApagado", 0.5f, 0.2f, 0.95f);
            }

            SgNode polar;
            using (g.Group("1 · Coordenadas polares"))
            {
                g.Sticky("De UV a ángulo y radio",
                    "SGS_Polar centra las UV del quad en la mira, las gira con Giro (radianes, seno y coseno adentro del subgrafo) y "
                    + "da el Angulo (0 a 1, 0,5 mira a +X) y el Radio (0 en la mira, 1 en el círculo inscripto). Todo lo que sigue "
                    + "trabaja sobre esas dos coordenadas.");
                polar = g.SubGraphNode(context.SharedSubGraph(F2SubGraphs.Polar),
                    ("Coordenadas UV", g.Node("UVNode").Set("uvChannel", "UV0").Out()),
                    ("Centro", g.Constant(new Vector4(0.5f, 0.5f, 0f, 0f))),
                    ("Giro", spin.Port));
            }

            SgPort localX, localY;
            using (g.Group("2 · Plegar en cuatro"))
            {
                g.Sticky("Cuatro marcas con una sola",
                    "Fraction(Angulo x 4 + 0,5) - 0,5 pliega la vuelta en cuatro cuartos iguales, de -0,5 a 0,5 alrededor de cada eje; "
                    + "por un cuarto de vuelta da el ángulo local. Coseno y seno lo vuelven cartesiano con el radio dividido por Escala: "
                    + "las cuatro marcas salen de dibujar una sola sobre +X.");
                SgPort folded = o.Sub(o.Fraction(o.Add(o.Mul(polar.Out("Angulo"), 4f), 0.5f)), 0.5f);
                SgPort theta = o.Mul(folded, QuarterTurn);
                SgPort radius = o.Div(polar.Out("Radio"), o.Max(scale.Port, 0.05f));
                localX = o.Mul(radius, o.Cos(theta));
                localY = o.Mul(radius, o.Sin(theta));
            }

            SgPort mark;
            using (g.Group("3 · Marca por distancia"))
            {
                g.Sticky("Caja redondeada que se abre",
                    "El centro de la marca está en Radio Interior + Avance x Recorrido + Largo Marca / 2: con el avance las marcas se "
                    + "alejan de la mira y el centro queda libre para el marcador nativo del juego. SGS_FormaPorDistancia dibuja la caja "
                    + "(semiejes Largo/2 y Ancho/2, puntas redondas) y su MascaraCaja hace el antialias con Suavidad.");
                SgPort center = o.Add(o.Add(inner.Port, o.Mul(advance.Port, travel.Port)), o.Mul(length.Port, 0.5f));
                SgPort halfWidth = o.Mul(width.Port, 0.5f);
                SgPort position = o.Combine2(o.Sub(localX, center), localY);
                SgPort halfSize = o.Combine2(o.Mul(length.Port, 0.5f), halfWidth);
                mark = g.SubGraphNode(context.SharedSubGraph(F2SubGraphs.FormaPorDistancia),
                    ("Posicion", position),
                    ("Medidas Caja", halfSize),
                    ("Redondeo", halfWidth),
                    ("Suavidad", soft.Port)).Out("MascaraCaja");
            }

            using (g.Group("4 · Apagado y salida"))
            {
                g.Sticky("Aditivo que se apaga",
                    "1 - Smoothstep(Inicio Apagado, 1, Avance) borra las marcas en la segunda mitad de la animación. Color (HDR) por "
                    + "máscara por apagado va al color; el alfa del Color por lo mismo va al alfa. Es aditivo, sin profundidad: se "
                    + "dibuja encima de todo y nunca oscurece la escena.");
                SgPort fade = o.OneMinus(o.Smoothstep(fadeStart.Port, 1f, advance.Port));
                SgPort amount = o.Mul(mark, fade);
                SgPort rgb = o.Mul(color.Port, amount);
                SgPort alpha = o.Mul(o.Split(color.Port).Out("A"), amount);
                g.Fragment.BaseColor(rgb);
                g.Fragment.Alpha(alpha);
            }

            return g.Save();
        }
    }
}
