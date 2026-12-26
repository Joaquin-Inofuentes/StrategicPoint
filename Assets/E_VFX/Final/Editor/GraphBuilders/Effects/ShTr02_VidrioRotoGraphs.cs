// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-TR-02 · Vidrio roto. URP Lit transparente (alfa), dos caras, ZWrite apagado, sin sombras. Lee los datos de cada
    /// esquirla de la malla M_Vidrio_Esquirlas (UV1 = centro de la esquirla en UV del paño, UV2.x = distancia al borde,
    /// color de vértice = 4 aleatorios por esquirla): así las grietas coinciden con los bordes reales y el estallido no
    /// salta. Checks: vértices sí (grupo 5), dinámico sí (Fractura, Estallido, Punto Impacto), trigonometría no,
    /// vectores sí (Distance, Normalize, Fresnel, Rotate About Axis), subgraphs no.
    /// </summary>
    public sealed class ShTr02_VidrioRotoGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-TR-02_VidrioRoto.shadergraph";

        public string EffectCode => "SH-TR-02";

        public void Build(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s
                .Transparent(SgBlend.Alpha)
                .TwoSided(true)
                .ZWrite(SgZWrite.Off)
                .CastShadows(false)));

            SgProperty tinte, opacidad, fuerzaRefraccion, colorGrieta, anchoGrieta, colorReflejo, potenciaFresnel;
            using (g.Category("Superficie"))
            {
                tinte = g.Color("Tinte Vidrio", "_TinteVidrio", new Color(0.80f, 0.90f, 0.92f, 1f), false);
                opacidad = g.Range("Opacidad", "_Opacidad", 0.15f, 0f, 1f);
                fuerzaRefraccion = g.Range("Fuerza Refraccion", "_FuerzaRefraccion", 0.02f, 0f, 0.1f);
                colorGrieta = g.Color("Color Grieta", "_ColorGrieta", new Color(0.92f, 0.96f, 1f, 1f), false);
                anchoGrieta = g.Range("Ancho Grieta", "_AnchoGrieta", 0.04f, 0.005f, 0.2f);
                colorReflejo = g.Color("Color Reflejo", "_ColorReflejo", new Color(0.55f, 0.68f, 0.85f, 1f), false);
                potenciaFresnel = g.Range("Potencia Fresnel", "_PotenciaFresnel", 4f, 0.5f, 10f);
            }

            SgProperty radioMaximo, velocidadEstallido, caidaEstallido, giroEstallido, medidaPano;
            using (g.Category("Animación"))
            {
                radioMaximo = g.Range("Radio Maximo", "_RadioMaximo", 1.5f, 0f, 2f);
                velocidadEstallido = g.Float("Velocidad Estallido", "_VelocidadEstallido", 3f);
                caidaEstallido = g.Float("Caida Estallido", "_CaidaEstallido", 2.5f);
                giroEstallido = g.Float("Giro Estallido", "_GiroEstallido", 540f);
                medidaPano = g.Vector("Medida Pano", "_MedidaPano", new Vector4(2f, 1.5f, 0f, 0f));
            }

            SgProperty puntoImpacto, fractura, estallido;
            using (g.Category("Dinámico (código)"))
            {
                puntoImpacto = g.Vector("Punto Impacto", "_PuntoImpacto", new Vector4(0.5f, 0.5f, 0f, 0f));
                fractura = g.Range("Fractura", "_Fractura", 0f, 0f, 1f);
                estallido = g.Range("Estallido", "_Estallido", 0f, 0f, 1f);
            }

            // 1 · Datos de esquirla ------------------------------------------------------------------------------
            SgPort centroUv, distanciaBorde, azarRg;
            using (g.Group("1 · Datos de esquirla"))
            {
                g.Sticky("Lo que trae la malla de cada esquirla",
                    "UV1 es el centro de la esquirla en UV del paño, UV2.x la distancia normalizada a su borde (0 en el borde, 1 en "
                    + "el centro) y el color de vértice cuatro números al azar por esquirla (Vertex Color). Todo lo calcula la forja: "
                    + "el shader no inventa la forma de las grietas, las lee.");
                SgNode uv1 = g.Node("UVNode").Set("uvChannel", "UV1");
                centroUv = Rg(g, uv1.Out());
                SgNode uv2 = g.Node("UVNode").Set("uvChannel", "UV2");
                distanciaBorde = g.Node("SplitNode").In("In", uv2.Out()).Out("R");
                azarRg = Rg(g, g.Node("VertexColorNode").Out());
            }

            // 2 · Grietas progresivas ----------------------------------------------------------------------------
            SgPort grieta, visible;
            using (g.Group("2 · Grietas progresivas"))
            {
                g.Sticky("La red de grietas crece desde el impacto",
                    "Distance entre el centro de la esquirla y Punto Impacto (en UV del paño): la esquirla se agrieta si queda "
                    + "dentro del radio Fractura x Radio Maximo (Step). La línea es 1 - Smoothstep(0, Ancho Grieta, distancia al "
                    + "borde): dibuja justo los bordes reales de las esquirlas. Con Fractura 0 no hay ninguna grieta.");
                SgPort impactoUv = Rg(g, puntoImpacto.Port);
                SgNode distancia = g.Node("DistanceNode").In("A", centroUv).In("B", impactoUv);
                SgNode radio = g.Node("MultiplyNode").In("A", fractura.Port).In("B", radioMaximo.Port);
                SgNode dentro = g.Node("StepNode").In("Edge", distancia.Out()).In("In", radio.Out());
                SgNode activo = g.Node("StepNode").In("Edge", 0.001f).In("In", fractura.Port);
                visible = g.Node("MultiplyNode").In("A", dentro.Out()).In("B", activo.Out()).Out();
                SgNode cercaBorde = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", anchoGrieta.Port).In("In", distanciaBorde);
                SgNode linea = g.Node("OneMinusNode").In("In", cercaBorde.Out());
                grieta = g.Node("MultiplyNode").In("A", linea.Out()).In("B", visible).Out();
            }

            // 3 · Refracción -------------------------------------------------------------------------------------
            SgPort superficie;
            using (g.Group("3 · Refracción"))
            {
                g.Sticky("Lo de atrás se ve corrido por esquirla",
                    "Scene Color (la Opaque Texture de URP) leído con la UV de pantalla desplazada: una inclinación base para todo "
                    + "el paño más una inclinación al azar por esquirla (color de vértice) que sólo aparece en las esquirlas ya "
                    + "agrietadas; por eso el fondo se quiebra justo en las grietas. Opacidad mezcla con el tinte del vidrio.");
                SgNode centrado = g.Node("SubtractNode").In("A", azarRg).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                SgNode inclinacion = g.Node("MultiplyNode").In("A", centrado.Out()).In("B", 2f);
                SgNode porEsquirla = g.Node("MultiplyNode").In("A", inclinacion.Out()).In("B", visible);
                SgNode conBase = g.Node("AddNode").In("A", porEsquirla.Out()).In("B", new Vector4(0.35f, 0.2f, 0f, 0f));
                SgNode desplazamiento = g.Node("MultiplyNode").In("A", conBase.Out()).In("B", fuerzaRefraccion.Port);
                SgPort pantalla = Rg(g, g.Node("ScreenPositionNode").Set("screenSpaceType", "Default").Out());
                SgNode uvRefractada = g.Node("AddNode").In("A", pantalla).In("B", desplazamiento.Out());
                SgNode fondo = g.Node("SceneColorNode").In("UV", uvRefractada.Out());
                SgPort tinteRgb = Rgb(g, tinte.Port);
                SgNode fondoTenido = g.Node("MultiplyNode").In("A", fondo.Out()).In("B", tinteRgb);
                SgNode conOpacidad = g.Node("LerpNode").In("A", fondoTenido.Out()).In("B", Rgb(g, tinte.Port)).In("T", opacidad.Port);
                SgNode conGrieta = g.Node("LerpNode").In("A", conOpacidad.Out()).In("B", Rgb(g, colorGrieta.Port)).In("T", grieta);
                superficie = conGrieta.Out();
            }

            // 4 · Reflejo ----------------------------------------------------------------------------------------
            SgPort alfa;
            using (g.Group("4 · Reflejo"))
            {
                g.Sticky("Brillo de borde tipo cielo",
                    "Fresnel Effect con la normal y la dirección de vista en mundo: de frente el vidrio casi no refleja y de costado "
                    + "toma el Color Reflejo (cielo). La refracción y el reflejo van a Emission (el color base es negro) y la "
                    + "suavidad 0,95 deja el brillo especular de las luces; las grietas son más ásperas.");
                SgNode fresnel = g.Node("FresnelNode")
                    .In("Normal", g.Node("NormalVectorNode").Set("Space", "World").Out())
                    .In("View Dir", g.Node("ViewDirectionNode").Set("Space", "World").Out())
                    .In("Power", potenciaFresnel.Port);
                SgNode reflejo = g.Node("MultiplyNode").In("A", Rgb(g, colorReflejo.Port)).In("B", fresnel.Out());
                SgNode emision = g.Node("AddNode").In("A", superficie).In("B", reflejo.Out());
                SgNode suavidad = g.Node("LerpNode").In("A", 0.95f).In("B", 0.4f).In("T", grieta);
                SgNode fundido = g.Node("SmoothstepNode").In("Edge1", 0.7f).In("Edge2", 1f).In("In", estallido.Port);
                alfa = g.Node("OneMinusNode").In("In", fundido.Out()).Out();
                g.Fragment.BaseColor(g.Constant(Vector4.zero))
                    .Metallic(g.Constant(0f))
                    .Smoothness(suavidad.Out())
                    .Emission(emision.Out())
                    .Alpha(alfa);
            }

            // 5 · Estallido (vértices) ---------------------------------------------------------------------------
            using (g.Group("5 · Estallido (vértices)"))
            {
                g.Sticky("Cada esquirla vuela, gira y cae",
                    "Con Estallido de 0 a 1 cada esquirla se aleja hacia el fondo y en dirección radial desde el impacto (Normalize "
                    + "de centro menos impacto), gira alrededor de su propio centro con Rotate About Axis sobre un eje al azar y cae "
                    + "en forma cuadrática (Caida x Estallido²). El centro en espacio objeto sale de UV1 por la medida del paño.");
                SgPort centro = PaneLocal(g, g.Node("UVNode").Set("uvChannel", "UV1").Out(), medidaPano.Port);
                SgPort impacto = PaneLocal(g, puntoImpacto.Port, medidaPano.Port);
                SgNode radialCrudo = g.Node("SubtractNode").In("A", centro).In("B", impacto);
                SgNode radialSeguro = g.Node("AddNode").In("A", radialCrudo.Out()).In("B", new Vector4(0.001f, 0.0007f, 0f, 0f));
                SgNode radial = g.Node("NormalizeNode").In("In", radialSeguro.Out());
                SgNode azarRgb = g.Node("SubtractNode").In("A", Rgb(g, g.Node("VertexColorNode").Out())).In("B", new Vector4(0.5f, 0.5f, 0.5f, 0f));
                SgNode radialPeso = g.Node("MultiplyNode").In("A", radial.Out()).In("B", 0.7f);
                SgNode azarPeso = g.Node("MultiplyNode").In("A", azarRgb.Out()).In("B", 0.6f);
                SgNode direccion = g.Node("AddNode")
                    .In("A", g.Node("AddNode").In("A", radialPeso.Out()).In("B", azarPeso.Out()).Out())
                    .In("B", new Vector4(0f, 0.25f, 1f, 0f));
                SgNode recorrido = g.Node("MultiplyNode").In("A", velocidadEstallido.Port).In("B", estallido.Port);
                SgNode vuelo = g.Node("MultiplyNode").In("A", direccion.Out()).In("B", recorrido.Out());
                SgNode cuadrado = g.Node("MultiplyNode").In("A", estallido.Port).In("B", estallido.Port);
                SgNode bajada = g.Node("MultiplyNode").In("A", cuadrado.Out()).In("B", caidaEstallido.Port);
                SgNode caida = g.Node("CombineNode").In("R", 0f).In("G", g.Node("NegateNode").In("In", bajada.Out()).Out()).In("B", 0f);
                SgNode eje = g.Node("NormalizeNode")
                    .In("In", g.Node("AddNode").In("A", azarRgb.Out()).In("B", new Vector4(0.001f, 0.002f, 0.0015f, 0f)).Out());
                SgNode azarA = g.Node("SplitNode").In("In", g.Node("VertexColorNode").Out());
                SgNode velocidadGiro = g.Node("AddNode").In("A", azarA.Out("A")).In("B", 0.5f);
                SgNode angulo = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", giroEstallido.Port).In("B", estallido.Port).Out())
                    .In("B", velocidadGiro.Out());
                SgNode posicion = g.Node("PositionNode").Set("Space", "Object");
                SgNode relativa = g.Node("SubtractNode").In("A", posicion.Out()).In("B", centro);
                SgNode girada = g.Node("RotateAboutAxisNode").Set("unit", "Degrees")
                    .In("In", relativa.Out()).In("Axis", eje.Out()).In("Rotation", angulo.Out());
                SgNode vuelta = g.Node("AddNode").In("A", girada.Out()).In("B", centro);
                SgNode conVuelo = g.Node("AddNode").In("A", vuelta.Out()).In("B", vuelo.Out());
                SgNode final = g.Node("AddNode").In("A", conVuelo.Out()).In("B", caida.Out("RGB"));
                g.Vertex.Position(final.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("SH-TR-02: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        /// <summary>xy de un puerto como Vector2 (Split + Combine): evita mezclar dimensiones en nodos dinámicos.</summary>
        private static SgPort Rg(SgGraph g, SgPort value)
        {
            SgNode split = g.Node("SplitNode").In("In", value);
            return g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).Out("RG");
        }

        /// <summary>rgb de un color (Split + Combine) como Vector3.</summary>
        private static SgPort Rgb(SgGraph g, SgPort value)
        {
            SgNode split = g.Node("SplitNode").In("In", value);
            return g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", split.Out("B")).Out("RGB");
        }

        /// <summary>UV del paño (xy) a espacio objeto: ((u - 0,5) x ancho, (v - 0,5) x alto, 0).</summary>
        private static SgPort PaneLocal(SgGraph g, SgPort uv, SgPort medida)
        {
            SgNode uvSplit = g.Node("SplitNode").In("In", uv);
            SgNode medidaSplit = g.Node("SplitNode").In("In", medida);
            SgNode x = g.Node("MultiplyNode")
                .In("A", g.Node("SubtractNode").In("A", uvSplit.Out("R")).In("B", 0.5f).Out())
                .In("B", medidaSplit.Out("R"));
            SgNode y = g.Node("MultiplyNode")
                .In("A", g.Node("SubtractNode").In("A", uvSplit.Out("G")).In("B", 0.5f).Out())
                .In("B", medidaSplit.Out("G"));
            return g.Node("CombineNode").In("R", x.Out()).In("G", y.Out()).In("B", 0f).Out("RGB");
        }
    }
}
