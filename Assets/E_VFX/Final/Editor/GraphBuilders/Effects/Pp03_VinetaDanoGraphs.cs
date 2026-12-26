// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// PP-03 · Viñeta roja de daño: <c>Shaders/PP-03_VinetaDano.shadergraph</c>, Fullscreen con mezcla alfa y SIN
    /// lecturas de color (la feature "PP-03 Vineta" no pide copia de color: leer el buffer ahí daría basura). El color
    /// sale de dos propiedades y el alfa de la máscara por la suma de golpe, vida baja y quemadura: con los cuatro
    /// globals en 0 el alfa es exactamente 0 y la imagen no cambia.
    /// <para>Ola 5 (W5_H1, por EC-02): la quemadura queda en el borde. Antes usaba el mismo borde ancho que la vida baja
    /// (desde Radio Base - Suavidad: con 0,85 / 0,35 del material, desde la mitad del radio) y, como Quemando vale 1
    /// mientras el jugador arde, teñía de naranja ~70 % del cuadro y la ficha (REV-A §15, REV-B §21). Ahora además se
    /// multiplica por un anillo exterior: Smoothstep(Radio Base - 0,05; Radio Base + 0,35; radio irregular).</para>
    /// </summary>
    public sealed class Pp03_VinetaDanoGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/PP-03_VinetaDano.shadergraph";

        /// <summary>El anillo de la quemadura empieza en Radio Base menos esto (con 0,85: en 0,8, el 50 % central libre).</summary>
        public const float BurnRingInner = 0.05f;

        /// <summary>El anillo de la quemadura está entero en Radio Base más esto (con 0,85: en 1,2, sólo en las esquinas).</summary>
        public const float BurnRingOuter = 0.35f;

        /// <summary>2 pi / 60: pasa pulsaciones por minuto a radianes por segundo.</summary>
        private const float BeatsToRadians = 0.10471976f;

        public string EffectCode => "PP-03";

        public void Build(IGraphBuildContext context)
        {
            string mascaraRadial = context.SharedSubGraph("SGS_MascaraRadial");
            string parpadeo = context.SharedSubGraph("SGS_Parpadeo");
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpFullscreen(SgFullscreenBlend.Alpha));

            SgProperty colorDano, colorQuemadura, radioBase, suavidad, venas, ppm;
            using (g.Category("Superficie"))
            {
                colorDano = g.Color("Color Dano", "_ColorDano", new Color(0.78f, 0.03f, 0.03f, 1f), false);
                colorQuemadura = g.Color("Color Quemadura", "_ColorQuemadura", new Color(1f, 0.45f, 0.06f, 1f), false);
                radioBase = g.Range("Radio Base", "_RadioBase", 0.8f, 0f, 1f);
                suavidad = g.Range("Suavidad", "_Suavidad", 0.35f, 0.01f, 1f);
                venas = g.Range("Intensidad Venas", "_IntensidadVenas", 0.4f, 0f, 1f);
            }

            using (g.Category("Animación"))
            {
                ppm = g.Range("Pulsaciones Por Minuto", "_PulsacionesPorMinuto", 96f, 40f, 180f);
            }

            SgProperty golpe, vidaBaja, quemando, direccion;
            using (g.Category("Dinámico (código)"))
            {
                golpe = g.Global("Vineta Golpe", "_VFX_VinetaGolpe", SgType.Float);
                vidaBaja = g.Global("Vineta Vida Baja", "_VFX_VinetaVidaBaja", SgType.Float);
                quemando = g.Global("Vineta Quemando", "_VFX_VinetaQuemando", SgType.Float);
                direccion = g.Global("Vineta Direccion", "_VFX_VinetaDireccion", SgType.Vector4);
            }

            SgPort borde, radialIrregular;
            using (g.Group("1 · Radial"))
            {
                g.Sticky("Máscara radial con venas",
                    "SGS_MascaraRadial (Polar Coordinates centrado en la pantalla) da 1 adentro del Radio Base y 0 afuera, con el borde "
                    + "corrido por ruido según el ángulo. 1 - máscara es el borde. Un Gradient Noise sobre la pantalla lo corta en "
                    + "vetas (Intensidad Venas) y también corre el radio que usa el golpe, para que el borde no sea un óvalo perfecto.");
                SgNode pantalla = g.Node("ScreenPositionNode");
                SgNode irregularidad = g.Node("MultiplyNode").In("A", venas.Port).In("B", 0.25f);
                SgNode mascara = g.SubGraphNode(mascaraRadial,
                    ("Coordenadas UV", pantalla.Out()),
                    ("Radio", radioBase.Port),
                    ("Suavidad", suavidad.Port),
                    ("Irregularidad", irregularidad.Out()),
                    ("Frecuencia", g.Constant(9f)));
                SgNode ruido = g.Node("GradientNoiseNode").In("UV", pantalla.Out()).In("Scale", 12f);
                SgNode fuera = g.Node("OneMinusNode").In("In", mascara.Out("Mascara"));
                SgNode vetas = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", ruido.Out()).In("B", 1.6f).Out())
                    .In("B", 0.2f);
                SgNode modulacion = g.Node("LerpNode").In("A", 1f).In("B", vetas.Out()).In("T", venas.Port);
                borde = g.Node("SaturateNode")
                    .In("In", g.Node("MultiplyNode").In("A", fuera.Out()).In("B", modulacion.Out()).Out())
                    .Out();
                SgNode corrimiento = g.Node("MultiplyNode")
                    .In("A", g.Node("SubtractNode").In("A", ruido.Out()).In("B", 0.5f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", venas.Port).In("B", 0.2f).Out());
                radialIrregular = g.Node("AddNode").In("A", mascara.Out("Radial")).In("B", corrimiento.Out()).Out();
            }

            SgPort vidaTermino;
            using (g.Group("2 · Latido"))
            {
                g.Sticky("Latido doble de vida baja",
                    "Sine no se vio en cursada. fase = Tiempo x Pulsaciones Por Minuto x 2 pi / 60. Power(saturate(Sine(fase)), 6) "
                    + "da un golpe corto por pulsación y un segundo Sine desfasado 0,9 rad (x 0,6) hace el 'lub-dub'. El latido "
                    + "va de 0,25 a 1 y multiplica la vida baja y el borde: con vida baja 0 no aporta nada.");
                SgNode tiempo = g.Node("TimeNode");
                SgNode fase = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", ppm.Port).Out())
                    .In("B", BeatsToRadians);
                SgNode primero = g.Node("PowerNode")
                    .In("A", g.Node("SaturateNode").In("In", g.Node("SineNode").In("In", fase.Out()).Out()).Out())
                    .In("B", 6f);
                SgNode faseDesfasada = g.Node("SubtractNode").In("A", fase.Out()).In("B", 0.9f);
                SgNode segundo = g.Node("MultiplyNode")
                    .In("A", g.Node("PowerNode")
                        .In("A", g.Node("SaturateNode").In("In", g.Node("SineNode").In("In", faseDesfasada.Out()).Out()).Out())
                        .In("B", 6f).Out())
                    .In("B", 0.6f);
                SgNode pulso = g.Node("AddNode").In("A", primero.Out()).In("B", segundo.Out());
                SgNode latido = g.Node("SaturateNode")
                    .In("In", g.Node("AddNode").In("A", 0.25f)
                        .In("B", g.Node("MultiplyNode").In("A", pulso.Out()).In("B", 0.75f).Out()).Out());
                vidaTermino = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", vidaBaja.Port).In("B", latido.Out()).Out())
                    .In("B", borde)
                    .Out();
            }

            SgPort golpeBase;
            using (g.Group("3 · Golpe"))
            {
                g.Sticky("El golpe mete la viñeta",
                    "El golpe corre hacia el centro un segundo borde: radio = Radio Base - Golpe x 0,22, con un Smoothstep de "
                    + "ancho Suavidad centrado en ese radio sobre el radio irregular del grupo 1. Con Golpe 1 el borde arranca en "
                    + "0,4 del radio: el 40 % central de la pantalla no cambia. El resultado se multiplica por el Golpe.");
                SgNode radio = g.Node("SubtractNode")
                    .In("A", radioBase.Port)
                    .In("B", g.Node("MultiplyNode").In("A", golpe.Port).In("B", 0.22f).Out());
                SgNode medio = g.Node("MultiplyNode").In("A", suavidad.Port).In("B", 0.5f);
                SgNode cobertura = g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("SubtractNode").In("A", radio.Out()).In("B", medio.Out()).Out())
                    .In("Edge2", g.Node("AddNode").In("A", radio.Out()).In("B", medio.Out()).Out())
                    .In("In", radialIrregular);
                golpeBase = g.Node("MultiplyNode").In("A", golpe.Port).In("B", cobertura.Out()).Out();
            }

            SgPort golpeTermino;
            using (g.Group("4 · Dirección"))
            {
                g.Sticky("Lado del impacto",
                    "Dot(Normalize(uv - 0,5), Dirección): +1 en el lado de la pantalla de donde vino el golpe y -1 en el opuesto. "
                    + "Peso = Clamp(1 + 0,8 x Dot, 0,15; 1,8): refuerza el lado del impacto y apaga el otro. La dirección la "
                    + "proyecta la vista con cada cámara; en (0,0) el peso es 1 parejo. Se suma 0,0001 para no normalizar un cero.");
                SgNode pantalla = g.Node("ScreenPositionNode");
                SgNode partes = g.Node("SplitNode").In("In", pantalla.Out());
                SgNode centrado = g.Node("CombineNode")
                    .In("R", g.Node("SubtractNode").In("A", partes.Out("R")).In("B", 0.5f).Out())
                    .In("G", g.Node("SubtractNode").In("A", partes.Out("G")).In("B", 0.5f).Out());
                SgNode seguro = g.Node("AddNode").In("A", centrado.Out("RG")).In("B", new Vector4(0.0001f, 0.0001f, 0f, 0f));
                SgNode normal = g.Node("NormalizeNode").In("In", seguro.Out());
                SgNode lado = g.Node("SplitNode").In("In", direccion.Port);
                SgNode dir2 = g.Node("CombineNode").In("R", lado.Out("R")).In("G", lado.Out("G"));
                SgNode alineado = g.Node("DotProductNode").In("A", normal.Out()).In("B", dir2.Out("RG"));
                SgNode peso = g.Node("ClampNode")
                    .In("In", g.Node("AddNode").In("A", 1f).In("B", g.Node("MultiplyNode").In("A", alineado.Out()).In("B", 0.8f).Out()).Out())
                    .In("Min", 0.15f)
                    .In("Max", 1.8f);
                golpeTermino = g.Node("MultiplyNode").In("A", golpeBase).In("B", peso.Out()).Out();
            }

            SgPort quemaTermino, color;
            using (g.Group("5 · Quemándose"))
            {
                g.Sticky("Variante quemadura, sólo en el borde",
                    "SGS_Parpadeo (seno + ruido en el tiempo, entre 0,35 y 1) hace temblar la viñeta mientras el jugador se quema. "
                    + "El color pasa por Lerp de Color Dano a Color Quemadura con el global Quemando: rojo con daño común, "
                    + "anaranjado con fuego. El aporte al alfa es Quemando x Parpadeo x borde x anillo, con anillo = "
                    + "Smoothstep(Radio Base - 0,05; Radio Base + 0,35; radio irregular): Quemando vale 1 todo el tiempo que el "
                    + "jugador arde y sin el anillo teñía casi todo el cuadro; así queda en los bordes y las esquinas.");
                SgPort temblor = g.SubGraph(parpadeo,
                    ("Velocidad", g.Constant(11f)),
                    ("Semilla", g.Constant(3.7f)),
                    ("Intensidad", g.Constant(0.65f)));
                SgPort radio = radioBase.Port;
                SgNode anillo = g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("SubtractNode").In("A", radio).In("B", BurnRingInner).Out())
                    .In("Edge2", g.Node("AddNode").In("A", radio).In("B", BurnRingOuter).Out())
                    .In("In", radialIrregular);
                quemaTermino = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", quemando.Port).In("B", temblor).Out())
                    .In("B", g.Node("MultiplyNode").In("A", borde).In("B", anillo.Out()).Out())
                    .Out();
                color = g.Node("LerpNode")
                    .In("A", colorDano.Port)
                    .In("B", colorQuemadura.Port)
                    .In("T", quemando.Port)
                    .Out();
            }

            using (g.Group("6 · Salida"))
            {
                g.Sticky("Color y alfa",
                    "Alfa = saturate(golpe con dirección + vida baja con latido + quemadura) x 0,92 (nunca tapa del todo la escena). "
                    + "Mezcla alfa de la feature: con los cuatro globals en 0 el alfa es exactamente 0 y la imagen sale idéntica, "
                    + "que es lo que necesita la cámara principal, que también pasa por esta pasada.");
                SgNode suma = g.Node("AddNode")
                    .In("A", g.Node("AddNode").In("A", golpeTermino).In("B", vidaTermino).Out())
                    .In("B", quemaTermino);
                SgNode alfa = g.Node("MultiplyNode")
                    .In("A", g.Node("SaturateNode").In("In", suma.Out()).Out())
                    .In("B", 0.92f);
                g.Fragment.BaseColor(color);
                g.Fragment.Alpha(alfa.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("PP-03: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
