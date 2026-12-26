// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-08 · Misión cumplida: los dos Shader Graph del seed.
    /// <list type="bullet">
    /// <item><c>Shaders/LG-08_BarridoMision.shadergraph</c>: Unlit transparente para el cuadro de pantalla
    /// (<c>M_Quad_Camara</c>) que la vista pone delante de la cámara. Banda diagonal con <c>SGS_BandaBarrido</c> (WP-17),
    /// franjas de cine y viñeta de la cámara lenta, compuestas a mano. Sin lecturas de color de la escena ni pasada del
    /// renderer: con Avance, Franjas y Lentitud en 0 el alfa es 0 en toda la pantalla.</item>
    /// <item><c>Shaders/LG-08_Cinta.shadergraph</c>: Unlit transparente de doble cara para <c>M_Cinta_Banner</c>: la onda
    /// de <c>SGS_OndaBandera</c> mueve los vértices (Z y un poco de Y), los pliegues aclaran y oscurecen con su
    /// inclinación, la cinta se desenrolla desde el borde fijo y la cruza un reflejo (otra vez <c>SGS_BandaBarrido</c>,
    /// ahora sobre la UV de la malla).</item>
    /// </list>
    /// Los dos con prueba de profundidad Always: la superposición no la tapa nada del mundo (ni el arma en primera
    /// persona). Necesitan los SGS de WP-17 (<c>F2Forja</c> antes que <c>GenerateAll</c>, PED-W17-02).
    /// </summary>
    public sealed class Lg08_MisionCumplidaGraphs : IEffectGraphBuilder
    {
        public const string SweepGraphPath = "Shaders/LG-08_BarridoMision.shadergraph";
        public const string RibbonGraphPath = "Shaders/LG-08_Cinta.shadergraph";

        public static readonly Color GoldColor = new Color(1f, 0.74f, 0.2f, 1f);
        public static readonly Color GoldCoreColor = new Color(1f, 0.95f, 0.72f, 1f);
        public static readonly Color RibbonColor = new Color(0.78f, 0.56f, 0.12f, 0.95f);
        public static readonly Color TrimColor = new Color(1f, 0.9f, 0.55f, 1f);

        public string EffectCode => "LG-08";

        public void Build(IGraphBuildContext context)
        {
            string band = context.SharedSubGraph(F2SubGraphs.BandaBarrido);
            string wave = context.SharedSubGraph(F2SubGraphs.OndaBandera);

            SgReport sweep = BuildSweep(context, band);
            context.Log.Info("LG-08 BarridoMision: " + sweep.Nodes + " nodos, " + sweep.Groups + " grupos, " + sweep.Errors + " errores.");
            SgReport ribbon = BuildRibbon(context, band, wave);
            context.Log.Info("LG-08 Cinta: " + ribbon.Nodes + " nodos, " + ribbon.Groups + " grupos, " + ribbon.Errors + " errores.");
        }

        private static SgReport BuildSweep(IGraphBuildContext context, string bandSubGraph)
        {
            SgGraph g = context.ShaderGraph(SweepGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZTest(SgZTest.Always).ZWrite(SgZWrite.Off).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty colorBanda, colorNucleo, direccion, ancho, suavidad;
            using (g.Category("Barrido"))
            {
                colorBanda = g.Color("Color Banda", Lg08_MisionCumplidaViewConfig.ColorBandaProperty, GoldColor, false);
                colorNucleo = g.Color("Color Nucleo", Lg08_MisionCumplidaViewConfig.ColorNucleoProperty, GoldCoreColor, false);
                direccion = g.Vector("Direccion", Lg08_MisionCumplidaViewConfig.DireccionProperty, new Vector4(1f, 0.42f, 0f, 0f));
                ancho = g.Range("Ancho", Lg08_MisionCumplidaViewConfig.AnchoProperty, 0.24f, 0.05f, 0.6f);
                suavidad = g.Range("Suavidad", Lg08_MisionCumplidaViewConfig.SuavidadProperty, 0.05f, 0.005f, 0.2f);
            }

            SgProperty colorFranjas, altoFranjas, fuerzaVineta;
            using (g.Category("Cámara lenta"))
            {
                colorFranjas = g.Color("Color Franjas", Lg08_MisionCumplidaViewConfig.ColorFranjasProperty, Color.black, false);
                altoFranjas = g.Range("Alto Franjas", Lg08_MisionCumplidaViewConfig.AltoFranjasProperty, 0.085f, 0f, 0.25f);
                fuerzaVineta = g.Range("Fuerza Vineta", Lg08_MisionCumplidaViewConfig.FuerzaVinetaProperty, 0.55f, 0f, 1f);
            }

            SgProperty avance, lentitud, franjas, intensidad;
            using (g.Category("Dinámico (código)"))
            {
                avance = g.Range("Avance", Lg08_MisionCumplidaViewConfig.AvanceProperty, 0f, 0f, 1f);
                lentitud = g.Range("Lentitud", Lg08_MisionCumplidaViewConfig.LentitudProperty, 0f, 0f, 1f);
                franjas = g.Range("Franjas", Lg08_MisionCumplidaViewConfig.FranjasProperty, 0f, 0f, 1f);
                intensidad = g.Range("Intensidad", Lg08_MisionCumplidaViewConfig.IntensidadProperty, 1f, 0f, 1.5f);
            }

            SgPort uv, aspect;
            using (g.Group("1 · Coordenadas de pantalla"))
            {
                g.Sticky("Pantalla de 0 a 1",
                    "Screen Position (Default) da la posición del píxel en la pantalla de 0 a 1, esté donde esté el cuadro delante "
                    + "de la cámara. Screen da el ancho y el alto en píxeles: su cociente corrige la viñeta para que sea redonda.");
                uv = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default").Out();
                SgNode screen = g.Node("ScreenNode");
                aspect = o.Div(screen.Out("Width"), o.Max(screen.Out("Height"), 1f));
            }

            SgNode band;
            using (g.Group("2 · Banda que cruza la pantalla"))
            {
                g.Sticky("SGS_BandaBarrido",
                    "La banda viaja en la Direccion con Avance de 0 a 1; en 0 y en 1 queda fuera de pantalla. La vista anima Avance "
                    + "con el reloj del ámbito: cruza toda la pantalla en 0,6 s (aceptación de la ficha); la cámara lenta la ponen la "
                    + "cinta, las franjas y la viñeta.");
                band = g.SubGraphNode(bandSubGraph,
                    ("Coordenadas UV", uv),
                    ("Direccion", direccion.Port),
                    ("Avance", avance.Port),
                    ("Ancho", ancho.Port),
                    ("Suavidad", suavidad.Port));
            }

            SgPort bandColor, bandAlpha;
            using (g.Group("3 · Color y brillo de la banda"))
            {
                g.Sticky("Centro claro, bordes dorados",
                    "núcleo = (1 - |PosicionEnBanda x 2 - 1|) al cubo (Power con base saturada). El color va de Color Banda a Color "
                    + "Nucleo con el núcleo y el alfa es Banda x (0,55 + 0,4 x núcleo) x Intensidad. Sin HDR: nada pasa de 1.");
                SgPort centered = o.Abs(o.Sub(o.Mul(band.Out("PosicionEnBanda"), 2f), 1f));
                SgPort core = o.Pow(o.Saturate(o.OneMinus(centered)), 3f);
                bandColor = o.Lerp(colorBanda.Port, colorNucleo.Port, core);
                bandAlpha = o.Saturate(o.Mul(o.Mul(band.Out("Banda"), o.Add(0.55f, o.Mul(core, 0.4f))), intensidad.Port));
            }

            SgPort bars;
            using (g.Group("4 · Franjas de cine"))
            {
                g.Sticky("Franjas arriba y abajo",
                    "alto = Alto Franjas x Franjas (la vista sube Franjas con la profundidad de la cámara lenta). Abajo: 1 - "
                    + "Smoothstep(alto ± 0,002, y); arriba: Smoothstep(1 - alto ± 0,002, y). Saturate(alto x 400) las apaga del todo "
                    + "cuando el alto es 0, sin una línea de un píxel en el borde.");
                SgNode split = o.Split(uv);
                SgPort y = split.Out("G");
                SgPort height = o.Mul(altoFranjas.Port, franjas.Port);
                SgPort bottom = o.OneMinus(o.Smoothstep(o.Sub(height, 0.002f), o.Add(height, 0.002f), y));
                SgPort topEdge = o.OneMinus(height);
                SgPort top = o.Smoothstep(o.Sub(topEdge, 0.002f), o.Add(topEdge, 0.002f), y);
                bars = o.Mul(o.Max(bottom, top), o.Saturate(o.Mul(height, 400f)));
            }

            SgPort vignette;
            using (g.Group("5 · Viñeta de la cámara lenta"))
            {
                g.Sticky("Bordes oscuros mientras el tiempo se estira",
                    "Distancia al centro con la x corregida por el aspecto: Length de (x - 0,5) x aspecto, y - 0,5. Smoothstep de "
                    + "0,35 a 0,95 oscurece sólo los bordes; se multiplica por Lentitud (la profundidad de la cámara lenta) y por "
                    + "Fuerza Vineta.");
                SgNode split = o.Split(uv);
                SgPort cx = o.Mul(o.Sub(split.Out("R"), 0.5f), aspect);
                SgPort cy = o.Sub(split.Out("G"), 0.5f);
                SgPort distance = o.Length(o.Combine2(cx, cy));
                vignette = o.Mul(o.Mul(o.Smoothstep(0.35f, 0.95f, distance), lentitud.Port), fuerzaVineta.Port);
            }

            using (g.Group("6 · Composición"))
            {
                g.Sticky("Tres capas, de abajo hacia arriba",
                    "Viñeta negra, franjas (Color Franjas) y la banda encima, compuestas con la regla 'sobre' (alfa = a + b x (1 - a)). "
                    + "El color sale sin premultiplicar (color / alfa) para la mezcla alfa común. Sin banda, franjas ni viñeta el "
                    + "alfa es 0: la imagen queda idéntica a la neutra.");
                SgPort under = o.Add(bars, o.Mul(vignette, o.OneMinus(bars)));
                SgPort alpha = o.Saturate(o.Add(bandAlpha, o.Mul(under, o.OneMinus(bandAlpha))));
                SgPort premultiplied = o.Add(o.Mul(bandColor, bandAlpha), o.Mul(o.Mul(colorFranjas.Port, bars), o.OneMinus(bandAlpha)));
                SgPort straight = o.Div(premultiplied, o.Max(alpha, 0.0001f));
                g.Fragment.BaseColor(straight);
                g.Fragment.Alpha(alpha);
            }

            return g.Save();
        }

        private static SgReport BuildRibbon(IGraphBuildContext context, string bandSubGraph, string waveSubGraph)
        {
            SgGraph g = context.ShaderGraph(RibbonGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZTest(SgZTest.Always).ZWrite(SgZWrite.Off).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty colorCinta, colorRibete, sombreado;
            using (g.Category("Tela"))
            {
                colorCinta = g.Color("Color Cinta", Lg08_MisionCumplidaViewConfig.ColorCintaProperty, RibbonColor, false);
                colorRibete = g.Color("Color Ribete", Lg08_MisionCumplidaViewConfig.ColorRibeteProperty, TrimColor, false);
                sombreado = g.Range("Sombreado", Lg08_MisionCumplidaViewConfig.SombreadoProperty, 0.8f, 0f, 2f);
            }

            SgProperty amplitud, frecuencia, velocidad, ondaVertical;
            using (g.Category("Onda"))
            {
                amplitud = g.Float("Amplitud Onda", Lg08_MisionCumplidaViewConfig.AmplitudOndaProperty, 0.035f);
                frecuencia = g.Float("Frecuencia Onda", Lg08_MisionCumplidaViewConfig.FrecuenciaOndaProperty, 3f);
                velocidad = g.Float("Velocidad Onda", Lg08_MisionCumplidaViewConfig.VelocidadOndaProperty, 2.2f);
                ondaVertical = g.Range("Onda Vertical", Lg08_MisionCumplidaViewConfig.OndaVerticalProperty, 0.35f, 0f, 1f);
            }

            SgProperty despliegue, opacidad, brillo;
            using (g.Category("Dinámico (código)"))
            {
                despliegue = g.Range("Despliegue", Lg08_MisionCumplidaViewConfig.DespliegueProperty, 1f, 0f, 1f);
                opacidad = g.Range("Opacidad", Lg08_MisionCumplidaViewConfig.OpacidadProperty, 1f, 0f, 1f);
                brillo = g.Range("Brillo", Lg08_MisionCumplidaViewConfig.BrilloProperty, 0f, 0f, 1f);
            }

            SgPort uv, u, v;
            using (g.Group("1 · Coordenadas de la cinta"))
            {
                g.Sticky("UV de M_Cinta_Banner",
                    "La malla de WP-17 mide 4 x 1 m con el borde fijo en x = 0: la UV.x vale 0 en el borde fijo y 1 en el libre, y la "
                    + "UV.y va de 0 abajo a 1 arriba. Las dos alimentan la onda, el desenrollado, los ribetes y el reflejo.");
                uv = g.Node("UVNode").Set("uvChannel", "UV0").Out();
                SgNode split = o.Split(uv);
                u = split.Out("R");
                v = split.Out("G");
            }

            SgNode wave;
            using (g.Group("2 · Onda de la tela"))
            {
                g.Sticky("SGS_OndaBandera",
                    "Dos senos que corren a lo largo de la tela con una envolvente que vale 0 en el borde fijo: Desplazamiento es "
                    + "cuánto se mueve el vértice (a lo largo de Z) e Inclinacion su pendiente, que acá se usa para sombrear los "
                    + "pliegues. La vista sube la Amplitud Onda mientras la cinta baja y la calma al llegar.");
                wave = g.SubGraphNode(waveSubGraph,
                    ("Coordenada Mastil", u),
                    ("Coordenada Alto", v),
                    ("Amplitud", amplitud.Port),
                    ("Frecuencia", frecuencia.Port),
                    ("Velocidad", velocidad.Port));
            }

            using (g.Group("3 · Vértices que ondean"))
            {
                g.Sticky("Desplazamiento de vértices",
                    "Posición de objeto + (0, Desplazamiento x Onda Vertical, Desplazamiento). La parte en Z da el relieve y la "
                    + "parte en Y es la que se ve de frente: los bordes de la cinta ondulan en la pantalla. El borde fijo no se mueve "
                    + "porque la envolvente vale 0 ahí.");
                SgNode position = o.Split(g.Node("PositionNode").Set("Space", "Object").Out());
                SgPort displacement = wave.Out("Desplazamiento");
                SgPort moved = o.Combine3(
                    position.Out("R"),
                    o.Add(position.Out("G"), o.Mul(displacement, ondaVertical.Port)),
                    o.Add(position.Out("B"), displacement));
                g.Vertex.Position(moved);
            }

            SgPort mask;
            using (g.Group("4 · Desenrollado y cola"))
            {
                g.Sticky("La tela aparece desde el borde fijo",
                    "visible = 1 - Smoothstep(Despliegue - 0,03, Despliegue, u): la vista anima Despliegue de 0 a 1 y la cinta se "
                    + "desenrolla hacia la derecha. La cola en V: el límite es 1 - 0,05 x (1 - |v x 2 - 1|), así el centro del borde "
                    + "libre queda recortado y las puntas no.");
                SgPort unroll = o.OneMinus(o.Smoothstep(o.Sub(despliegue.Port, 0.03f), despliegue.Port, u));
                SgPort limit = o.OneMinus(o.Mul(0.05f, o.OneMinus(o.Abs(o.Sub(o.Mul(v, 2f), 1f)))));
                SgPort tail = o.OneMinus(o.Smoothstep(o.Sub(limit, 0.008f), limit, u));
                mask = o.Mul(unroll, tail);
            }

            SgPort fabric;
            using (g.Group("5 · Ribetes y pliegues"))
            {
                g.Sticky("Color de la tela",
                    "Ribetes en el 12 % de arriba y de abajo (Smoothstep de 2 % de borde). Los pliegues: brillo = 1 + Inclinacion x "
                    + "Sombreado x 2, limitado a 0,6..1,3; la cara que mira a la luz se aclara y la otra se oscurece mientras la onda "
                    + "corre. Sin luces de la escena: es una pieza de pantalla.");
                SgPort trimBottom = o.OneMinus(o.Smoothstep(0.1f, 0.12f, v));
                SgPort trimTop = o.Smoothstep(0.88f, 0.9f, v);
                SgPort trim = o.Max(trimBottom, trimTop);
                SgPort baseColor = o.Lerp(colorCinta.Port, colorRibete.Port, trim);
                SgPort shade = o.Min(o.Max(o.Add(1f, o.Mul(o.Mul(wave.Out("Inclinacion"), sombreado.Port), 2f)), 0.6f), 1.3f);
                fabric = o.Mul(baseColor, shade);
            }

            SgPort glint;
            using (g.Group("6 · Reflejo"))
            {
                g.Sticky("SGS_BandaBarrido sobre la tela",
                    "El mismo subgrafo del barrido de pantalla, ahora con la UV de la malla y una dirección casi horizontal: un "
                    + "reflejo blanco cruza la cinta una vez (Brillo de 0 a 1, lo anima la vista) cuando ya se desenrolló.");
                glint = g.SubGraphNode(bandSubGraph,
                    ("Coordenadas UV", uv),
                    ("Direccion", g.Constant(new Vector4(1f, 0.3f, 0f, 0f))),
                    ("Avance", brillo.Port),
                    ("Ancho", g.Constant(0.14f)),
                    ("Suavidad", g.Constant(0.06f))).Out("Banda");
            }

            using (g.Group("7 · Salida"))
            {
                g.Sticky("Color y alfa",
                    "Color = tela + reflejo x 0,35 (gris claro, sin pasar de 1 en los colores de la ficha). Alfa = Opacidad x "
                    + "visible x alfa del Color Cinta: con Opacidad o Despliegue en 0 la cinta no dibuja nada.");
                SgPort color = o.Add(fabric, o.Mul(glint, 0.35f));
                SgPort alpha = o.Saturate(o.Mul(o.Mul(opacidad.Port, mask), o.Split(colorCinta.Port).Out("A")));
                g.Fragment.BaseColor(color);
                g.Fragment.Alpha(alpha);
            }

            return g.Save();
        }
    }
}
