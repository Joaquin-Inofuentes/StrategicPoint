// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-06 · Objetivo cumplido: dos grafos URP Unlit transparentes aditivos, de doble cara, sin sombras ni escritura de
    /// profundidad.
    /// <list type="bullet">
    /// <item><c>Shaders/LG-06_BalizaObjetivo.shadergraph</c> sobre <c>M_Columna_Baliza</c> (WP-17: tubo abierto de 24 x 16,
    /// radio 0,5 y alto 1). <b>Desplazamiento de vértices</b>: la malla unitaria se lleva a <c>_Radio</c> x <c>_Altura</c>;
    /// el radio respira con <c>sin(tiempo)</c> y, con <c>_Colapso</c>, cada vértice se acerca al eje (la base primero) y
    /// la columna se estira hacia arriba. Fragmento: borde por ángulo de vista (1 - |dot(normal, vista)|),
    /// <c>SGS_LineasEscaneo</c> (WP-17) que suben por la posición de mundo, desvanecido arriba y abajo, y cerca de la
    /// cámara (para no tapar al jugador que entra a la zona). <c>_Destello</c> lo blanquea al final del colapso.</item>
    /// <item><c>Shaders/LG-06_OndaObjetivo.shadergraph</c> sobre <c>M_Anillo_Suelo</c>: la onda que recorre el suelo al
    /// cumplirse; la vista la agranda con la escala y el grafo la apaga con <c>_Avance</c>.</item>
    /// </list>
    /// Con <c>_Estado</c>, <c>_Destello</c> (columna) o <c>1 - _Avance</c> (onda) en 0 el alfa es exactamente 0.
    /// </summary>
    public sealed class Lg06_ObjetivoCumplidoGraphs : IEffectGraphBuilder
    {
        public const string BeaconGraphPath = "Shaders/LG-06_BalizaObjetivo.shadergraph";
        public const string RingGraphPath = "Shaders/LG-06_OndaObjetivo.shadergraph";

        /// <summary>Verde de objetivo (el color real lo escribe la vista por tipo de objetivo).</summary>
        public static readonly Color ObjectiveGreen = new Color(0.3f, 1f, 0.4f, 1f);

        public string EffectCode => "LG-06";

        public void Build(IGraphBuildContext context)
        {
            BuildBeacon(context);
            BuildRing(context);
        }

        private static void BuildBeacon(IGraphBuildContext context)
        {
            string lineas = context.SharedSubGraph(F2SubGraphs.LineasEscaneo);
            SgGraph g = context.ShaderGraph(BeaconGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Additive).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false).ReceiveShadows(false)));

            SgProperty estado, colapso, color, altura, radio, destello, intensidad;
            using (g.Category("Dinámico (código)"))
            {
                estado = g.Range("Estado", Lg06_ObjetivoCumplidoViewConfig.DefaultStateProperty, 0f, 0f, 1f);
                colapso = g.Range("Colapso", Lg06_ObjetivoCumplidoViewConfig.DefaultCollapseProperty, 0f, 0f, 1f);
                color = g.Color("Color Objetivo", Lg06_ObjetivoCumplidoViewConfig.DefaultColorProperty, ObjectiveGreen, false);
                altura = g.Float("Altura", Lg06_ObjetivoCumplidoViewConfig.DefaultHeightProperty, 12f);
                radio = g.Float("Radio", Lg06_ObjetivoCumplidoViewConfig.DefaultRadiusProperty, 1.1f);
                destello = g.Range("Destello", Lg06_ObjetivoCumplidoViewConfig.DefaultFlashProperty, 0f, 0f, 1f);
                intensidad = g.Range("Intensidad", Lg06_ObjetivoCumplidoViewConfig.DefaultIntensityProperty, 1f, 0f, 1.5f);
            }

            SgProperty respiracion, frecuencia, estiramiento;
            using (g.Category("Forma"))
            {
                respiracion = g.Range("Respiracion", "_Respiracion", 0.06f, 0f, 0.25f);
                frecuencia = g.Range("Frecuencia Respiracion", "_FrecuenciaRespiracion", 2.5f, 0f, 8f);
                estiramiento = g.Range("Estiramiento Colapso", "_EstiramientoColapso", 0.6f, 0f, 2f);
            }

            SgProperty densidad, velocidad, grosor, distancia, rango;
            using (g.Category("Escaneo y cámara"))
            {
                densidad = g.Range("Densidad Lineas", "_DensidadLineas", 1.5f, 0.2f, 8f);
                velocidad = g.Range("Velocidad Lineas", "_VelocidadLineas", 1.2f, 0f, 6f);
                grosor = g.Range("Grosor Lineas", "_GrosorLineas", 0.25f, 0.02f, 0.9f);
                distancia = g.Float("Distancia Desvanecer", "_DistanciaDesvanecer", 3f);
                rango = g.Float("Rango Desvanecer", "_RangoDesvanecer", 5f);
            }

            SgNode posicion;
            using (g.Group("1 · Vértices: respirar y colapsar"))
            {
                g.Sticky("Desplazamiento de vértices",
                    "La malla es unitaria (radio 0,5, alto 1). radial = (1 + Respiracion x Sine(Tiempo x Frecuencia)) x "
                    + "(1 - 0,92 x c) x 2 x Radio, con c = Saturate(Colapso x 1,5 - v x 0,5): la base se angosta primero. "
                    + "y = y x Altura x (1 + Estiramiento Colapso x Colapso) + c x c x 0,15 x Altura: se estira y sube. "
                    + "x y z se multiplican por el radial (Split y Combine, operaciones con vectores).");
                SgNode objeto = g.Node("PositionNode").Set("Space", "Object");
                SgNode partes = g.Node("SplitNode").In("In", objeto.Out());
                SgNode uv = g.Node("SplitNode").In("In", g.Node("UVNode").Out());
                SgNode tiempo = g.Node("TimeNode");
                SgNode respira = g.Node("AddNode")
                    .In("A", 1f)
                    .In("B", g.Node("MultiplyNode")
                        .In("A", respiracion.Port)
                        .In("B", g.Node("SineNode")
                            .In("In", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", frecuencia.Port).Out()).Out()).Out());
                SgNode c = g.Node("SaturateNode")
                    .In("In", g.Node("SubtractNode")
                        .In("A", g.Node("MultiplyNode").In("A", colapso.Port).In("B", 1.5f).Out())
                        .In("B", g.Node("MultiplyNode").In("A", uv.Out("G")).In("B", 0.5f).Out()).Out());
                SgNode angosta = g.Node("SubtractNode")
                    .In("A", 1f)
                    .In("B", g.Node("MultiplyNode").In("A", c.Out()).In("B", 0.92f).Out());
                SgNode radial = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", respira.Out()).In("B", angosta.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", radio.Port).In("B", 2f).Out());
                SgNode estira = g.Node("AddNode")
                    .In("A", 1f)
                    .In("B", g.Node("MultiplyNode").In("A", estiramiento.Port).In("B", colapso.Port).Out());
                SgNode sube = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", c.Out()).In("B", c.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", altura.Port).In("B", 0.15f).Out());
                SgNode y = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode")
                        .In("A", g.Node("MultiplyNode").In("A", partes.Out("G")).In("B", altura.Port).Out())
                        .In("B", estira.Out()).Out())
                    .In("B", sube.Out());
                posicion = g.Node("CombineNode")
                    .In("R", g.Node("MultiplyNode").In("A", partes.Out("R")).In("B", radial.Out()).Out())
                    .In("G", y.Out())
                    .In("B", g.Node("MultiplyNode").In("A", partes.Out("B")).In("B", radial.Out()).Out());
            }

            SgPort borde;
            using (g.Group("2 · Borde por ángulo de vista"))
            {
                g.Sticky("Más brillo donde la columna se ve de canto",
                    "borde = Power(1 - Absolute(Dot(Normal mundo, Normalize(Dirección de vista))), 1,5). Dot Product, "
                    + "Absolute y Normalize son operaciones con vectores; con doble cara la cara de adentro también suma. "
                    + "Es el mismo efecto que un Fresnel, armado a mano para mostrar la cuenta.");
                SgNode normal = g.Node("NormalVectorNode").Set("Space", "World");
                SgNode vista = g.Node("NormalizeNode").In("In", g.Node("ViewDirectionNode").Set("Space", "World").Out());
                SgNode alineado = g.Node("AbsoluteNode").In("In", g.Node("DotProductNode").In("A", normal.Out()).In("B", vista.Out()).Out());
                borde = g.Node("PowerNode").In("A", g.Node("OneMinusNode").In("In", alineado.Out()).Out()).In("B", 1.5f).Out();
            }

            SgPort lineasPort;
            using (g.Group("3 · Líneas que suben"))
            {
                g.Sticky("SGS_LineasEscaneo de WP-17",
                    "Fraction(y de mundo x Densidad Lineas - Tiempo x Velocidad Lineas) con un Smoothstep de Grosor Lineas: "
                    + "bandas horizontales que suben por la columna. Al estar en espacio de mundo, la densidad es por metro y "
                    + "no cambia con la altura de la baliza. Mismo subgrafo que usa LG-07.");
                SgNode mundo = g.Node("PositionNode").Set("Space", "World");
                lineasPort = g.SubGraph(lineas,
                    ("Posicion Mundo", mundo.Out()),
                    ("Densidad", densidad.Port),
                    ("Velocidad", velocidad.Port),
                    ("Grosor", grosor.Port),
                    ("Suavidad", g.Constant(0.15f)));
            }

            SgPort desvanecido;
            using (g.Group("4 · Desvanecidos"))
            {
                g.Sticky("Arriba, abajo y cerca de la cámara",
                    "Vertical: Smoothstep(0; 0,04; v) x (1 - Smoothstep(0,55; 1; v)), la punta se pierde en el cielo. Cámara: "
                    + "Smoothstep(Distancia Desvanecer; + Rango Desvanecer; Distance(posición mundo, Camera Position)): si el "
                    + "jugador entra a la zona la columna se aparta y no tapa la vista.");
                SgNode v = g.Node("SplitNode").In("In", g.Node("UVNode").Out());
                SgNode abajo = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.04f).In("In", v.Out("G"));
                SgNode arriba = g.Node("OneMinusNode")
                    .In("In", g.Node("SmoothstepNode").In("Edge1", 0.55f).In("Edge2", 1f).In("In", v.Out("G")).Out());
                SgNode mundo = g.Node("PositionNode").Set("Space", "World");
                SgNode camara = g.Node("CameraNode");
                SgNode distanciaCam = g.Node("DistanceNode").In("A", mundo.Out()).In("B", camara.Out("Position"));
                SgNode cerca = g.Node("SmoothstepNode")
                    .In("Edge1", distancia.Port)
                    .In("Edge2", g.Node("AddNode").In("A", distancia.Port).In("B", rango.Port).Out())
                    .In("In", distanciaCam.Out());
                desvanecido = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", abajo.Out()).In("B", arriba.Out()).Out())
                    .In("B", cerca.Out())
                    .Out();
            }

            SgPort colorFinal, alfa;
            using (g.Group("5 · Salida aditiva"))
            {
                g.Sticky("Luz que se suma, destello al final",
                    "brillo = 0,18 + borde x 0,7 + líneas x 0,45. alfa = Saturate(brillo x desvanecidos x (Estado + Destello) x "
                    + "Intensidad). Color = Lerp(Color Objetivo, blanco, Destello x 0,8) x (1 + Destello x 1,5). Con Estado y "
                    + "Destello en 0 no se suma nada: la vista además apaga el renderer cuando la baliza no está en uso.");
                SgNode brillo = g.Node("AddNode")
                    .In("A", g.Node("AddNode").In("A", 0.18f).In("B", g.Node("MultiplyNode").In("A", borde).In("B", 0.7f).Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", lineasPort).In("B", 0.45f).Out());
                SgNode vida = g.Node("MultiplyNode")
                    .In("A", g.Node("AddNode").In("A", estado.Port).In("B", destello.Port).Out())
                    .In("B", intensidad.Port);
                alfa = g.Node("SaturateNode")
                    .In("In", g.Node("MultiplyNode")
                        .In("A", g.Node("MultiplyNode").In("A", brillo.Out()).In("B", desvanecido).Out())
                        .In("B", vida.Out()).Out())
                    .Out();
                SgNode blanco = g.Node("LerpNode")
                    .In("A", color.Port)
                    .In("B", new Vector4(1f, 1f, 1f, 1f))
                    .In("T", g.Node("MultiplyNode").In("A", destello.Port).In("B", 0.8f).Out());
                colorFinal = g.Node("MultiplyNode")
                    .In("A", blanco.Out())
                    .In("B", g.Node("AddNode").In("A", 1f).In("B", g.Node("MultiplyNode").In("A", destello.Port).In("B", 1.5f).Out()).Out())
                    .Out();
            }

            g.Vertex.Position(posicion.Out("RGB"));
            g.Fragment.BaseColor(colorFinal);
            g.Fragment.Alpha(alfa);

            SgReport report = g.Save();
            context.Log.Info("LG-06 baliza: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        private static void BuildRing(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(RingGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Additive).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false).ReceiveShadows(false)));

            SgProperty color, avance, intensidad, segmentos;
            using (g.Category("Dinámico (código)"))
            {
                color = g.Color("Color Objetivo", Lg06_ObjetivoCumplidoViewConfig.DefaultColorProperty, ObjectiveGreen, false);
                avance = g.Range("Avance", Lg06_ObjetivoCumplidoViewConfig.DefaultProgressProperty, 1f, 0f, 1f);
                intensidad = g.Range("Intensidad", Lg06_ObjetivoCumplidoViewConfig.DefaultIntensityProperty, 1f, 0f, 1.5f);
            }

            using (g.Category("Forma"))
            {
                segmentos = g.Range("Segmentos Onda", "_SegmentosOnda", 32f, 4f, 96f);
            }

            SgPort banda;
            using (g.Group("1 · Banda del anillo"))
            {
                g.Sticky("Corona suave sobre M_Anillo_Suelo",
                    "La UV de la malla trae v = 0 en el borde interior y 1 en el exterior. banda = Smoothstep(0; 0,45; v) x "
                    + "(1 - Smoothstep(0,55; 1; v)): la luz se concentra en el medio de la corona y los dos bordes quedan "
                    + "suaves. La vista agranda el anillo con la escala, de 1 a 7 m.");
                SgNode uv = g.Node("SplitNode").In("In", g.Node("UVNode").Out());
                SgNode adentro = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.45f).In("In", uv.Out("G"));
                SgNode afuera = g.Node("OneMinusNode")
                    .In("In", g.Node("SmoothstepNode").In("Edge1", 0.55f).In("Edge2", 1f).In("In", uv.Out("G")).Out());
                banda = g.Node("MultiplyNode").In("A", adentro.Out()).In("B", afuera.Out()).Out();
            }

            SgPort trazos;
            using (g.Group("2 · Trazos que giran"))
            {
                g.Sticky("Seno sobre el ángulo",
                    "u = ángulo / 2 pi (la UV de la malla). trazos = 0,55 + 0,45 x Sine(u x 2 pi x Segmentos Onda - Tiempo x 5): "
                    + "la onda no es un aro liso, avanza en segmentos que giran. Sine y Time son trigonometría animada en el "
                    + "fragmento; el radio lo pone el transform.");
                SgNode uv = g.Node("SplitNode").In("In", g.Node("UVNode").Out());
                SgNode tiempo = g.Node("TimeNode");
                SgNode fase = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode")
                        .In("A", uv.Out("R"))
                        .In("B", g.Node("MultiplyNode").In("A", segmentos.Port).In("B", 6.2831853f).Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", 5f).Out());
                trazos = g.Node("AddNode")
                    .In("A", 0.55f)
                    .In("B", g.Node("MultiplyNode").In("A", g.Node("SineNode").In("In", fase.Out()).Out()).In("B", 0.45f).Out())
                    .Out();
            }

            using (g.Group("3 · Salida aditiva"))
            {
                g.Sticky("Se apaga al llegar",
                    "vida = Power(1 - Avance, 1,5). alfa = Saturate(banda x trazos x vida x Intensidad). Con Avance 1 (el valor "
                    + "por defecto del material) la onda no suma nada; la vista la anima de 0 a 1 en RingSeconds y después apaga "
                    + "el renderer.");
                SgNode vida = g.Node("PowerNode").In("A", g.Node("OneMinusNode").In("In", avance.Port).Out()).In("B", 1.5f);
                SgNode alfa = g.Node("SaturateNode")
                    .In("In", g.Node("MultiplyNode")
                        .In("A", g.Node("MultiplyNode").In("A", banda).In("B", trazos).Out())
                        .In("B", g.Node("MultiplyNode").In("A", vida.Out()).In("B", intensidad.Port).Out()).Out());
                g.Fragment.BaseColor(color.Port);
                g.Fragment.Alpha(alfa.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("LG-06 onda: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
