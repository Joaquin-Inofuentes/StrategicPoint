// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// Grafos de LG-02 (semilla: <c>VFXGraphs/LG-02_DestelloCabeza.vfx</c> y <c>Shaders/LG-02_Chispa.shadergraph</c>).
    /// Primero el Shader Graph (la salida del VFX lo necesita importado), después el VFX con tres sistemas en espacio local:
    /// chispas estiradas por la velocidad, la estrella de cuatro puntas y el anillo que se abre. Los nombres de propiedades
    /// y del evento son las constantes de <see cref="Lg02_DestelloCabezaView"/>.
    /// </summary>
    public sealed class Lg02_DestelloCabezaGraphs : IEffectGraphBuilder
    {
        public const string ShaderRelative = "Shaders/LG-02_Chispa.shadergraph";
        public const string VfxRelative = "VFXGraphs/LG-02_DestelloCabeza.vfx";
        public const string ShaderAssetPath = "Assets/E_VFX/Final/" + ShaderRelative;

        /// <summary>Capacidades de los sistemas del VFX.</summary>
        public const int SparkCapacity = Lg02_BurstMath.SparkCapacity;
        public const int StarCapacity = 2;
        public const int RingCapacity = 2;

        /// <summary>Valores de <c>_Forma</c> que elige cada salida.</summary>
        public const float FormSpark = 0f;
        public const float FormStar = 1f;
        public const float FormRing = 2f;

        public string EffectCode => "LG-02";

        public void Build(IGraphBuildContext context)
        {
            SgReport shader = BuildShader(context);
            context.Log.Info("LG-02: " + ShaderRelative + " " + shader.Nodes + " nodos, " + shader.Groups + " grupos, " + shader.Errors + " errores.");
            VfxReport vfx = BuildVfx(context);
            context.Log.Info("LG-02: " + VfxRelative + " " + vfx.Systems + " sistemas, " + vfx.Groups + " grupos, " + vfx.Errors + " errores.");
        }

        /// <summary>
        /// LG-02_Chispa: Unlit transparente aditivo, dos caras, con Support VFX Graph. Una sola forma procedural elegida por
        /// <c>_Forma</c> (0 chispa, 1 estrella, 2 anillo), con bordes suaves contra la escena.
        /// </summary>
        private static SgReport BuildShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(ShaderRelative, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Additive).TwoSided(true).SupportVfxGraph(true).CastShadows(false).ReceiveShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty tint, age, form;
            using (g.Category("Dinámico (código)"))
            {
                tint = g.Color("Color Particula", "_ColorParticula", new Color(3.2f, 1.9f, 0.35f, 1f), true);
                age = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
                form = g.Range("Forma", "_Forma", 0f, 0f, 2f);
            }

            SgProperty points, sharp, ringWidth, soft, sceneFade;
            using (g.Category("Forma"))
            {
                points = g.Float("Puntas", "_Puntas", 4f);
                sharp = g.Float("Afilado", "_Afilado", 6f);
                ringWidth = g.Range("Grosor Anillo", "_GrosorAnillo", 0.12f, 0.02f, 0.4f);
                soft = g.Range("Suavidad", "_Suavidad", 0.04f, 0.005f, 0.2f);
                sceneFade = g.Range("Fundido Escena", "_FundidoEscena", 0.15f, 0.01f, 1f);
            }

            SgNode polar;
            using (g.Group("1 · Coordenadas polares"))
            {
                g.Sticky("Quad centrado",
                    "SGS_Polar centra las UV de cada partícula: Centrado va de -1 a 1 y Radio vale 0 en el centro y 1 en el borde del "
                    + "círculo inscripto. Las tres formas (chispa, estrella y anillo) se calculan sobre esas coordenadas, sin texturas.");
                polar = g.SubGraphNode(context.SharedSubGraph(F2SubGraphs.Polar),
                    ("Coordenadas UV", g.Node("UVNode").Set("uvChannel", "UV0").Out()),
                    ("Centro", g.Constant(new Vector4(0.5f, 0.5f, 0f, 0f))),
                    ("Giro", g.Constant(0f)));
            }

            SgPort spark;
            using (g.Group("2 · Chispa"))
            {
                g.Sticky("Gota de luz",
                    "Saturate(1 - Radio) al cuadrado: brillante en el centro y nula en el borde. La salida del VFX estira el quad a lo "
                    + "largo de la velocidad (Orient AlongVelocity y escala 0,35 x 2,8), así que la gota redonda se ve como una raya.");
                SgPort falloff = o.Saturate(o.OneMinus(polar.Out("Radio")));
                spark = o.Mul(falloff, falloff);
            }

            SgPort star, ring;
            using (g.Group("3 · Estrella y anillo"))
            {
                g.Sticky("Formas por distancia",
                    "SGS_FormaPorDistancia: la estrella usa Lerp(Hundimiento, 1, |cos(Puntas x ángulo / 2)|^Afilado), cuatro puntas "
                    + "finas, y suma un núcleo Saturate(1 - Radio)^5. El anillo crece con la Edad Normalizada (radio de 0,2 a 0,85) "
                    + "con el Grosor Anillo: es la onda que se abre desde el impacto.");
                SgPort ringRadius = o.Lerp(0.2f, 0.85f, age.Port);
                SgNode shapes = g.SubGraphNode(context.SharedSubGraph(F2SubGraphs.FormaPorDistancia),
                    ("Posicion", polar.Out("Centrado")),
                    ("Radio Anillo", ringRadius),
                    ("Grosor Anillo", ringWidth.Port),
                    ("Radio Estrella", g.Constant(0.95f)),
                    ("Puntas", points.Port),
                    ("Hundimiento", g.Constant(0.06f)),
                    ("Afilado", sharp.Port),
                    ("Suavidad", soft.Port));
                SgPort core = o.Pow(o.Saturate(o.OneMinus(polar.Out("Radio"))), 5f);
                star = o.Max(shapes.Out("MascaraEstrella"), core);
                ring = shapes.Out("MascaraAnillo");
            }

            SgPort mask;
            using (g.Group("4 · Elegir forma"))
            {
                g.Sticky("Una forma por salida",
                    "Cada salida del VFX fija Forma: 0 chispa, 1 estrella, 2 anillo. Los pesos son Saturate(1 - Forma), "
                    + "Saturate(1 - |Forma - 1|) y Saturate(Forma - 1): con valores enteros sólo uno vale 1, y el mismo shader sirve "
                    + "para los tres sistemas.");
                SgPort wSpark = o.Saturate(o.OneMinus(form.Port));
                SgPort wStar = o.Saturate(o.OneMinus(o.Abs(o.Sub(form.Port, 1f))));
                SgPort wRing = o.Saturate(o.Sub(form.Port, 1f));
                mask = o.Add(o.Add(o.Mul(spark, wSpark), o.Mul(star, wStar)), o.Mul(ring, wRing));
            }

            SgPort depthFade;
            using (g.Group("5 · Bordes suaves contra la escena"))
            {
                g.Sticky("Partículas suaves",
                    "Scene Depth (Eye) menos la profundidad del propio fragmento (Screen Position Raw, canal A), dividido por Fundido "
                    + "Escena y saturado: donde la estrella o el anillo cortan la cabeza o una pared se desvanecen en vez de dejar un "
                    + "borde duro.");
                SgNode screen = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default");
                SgNode scene = g.Node("SceneDepthNode").Set("depthSamplingMode", "Eye").In("UV", screen.Out());
                SgNode raw = g.Node("ScreenPositionNode").Set("screenSpaceType", "Raw");
                SgPort own = o.Split(raw.Out()).Out("A");
                depthFade = o.Saturate(o.Div(o.Sub(scene.Out(), own), o.Max(sceneFade.Port, 0.001f)));
            }

            using (g.Group("6 · Salida"))
            {
                g.Sticky("Dorado aditivo",
                    "Color Particula (HDR, el dorado de las brasas con más brillo) por máscara, por fundido y por 1 - Smoothstep(0,55; "
                    + "1; Edad Normalizada): la estrella y el anillo se apagan solos con la edad que anima la vista. El alfa es lo "
                    + "mismo por el alfa del color.");
                SgPort life = o.OneMinus(o.Smoothstep(0.55f, 1f, age.Port));
                SgPort amount = o.Mul(o.Mul(mask, depthFade), life);
                g.Fragment.BaseColor(o.Mul(tint.Port, amount));
                g.Fragment.Alpha(o.Mul(o.Split(tint.Port).Out("A"), amount));
            }

            return g.Save();
        }

        private static VfxReport BuildVfx(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(VfxRelative);

            VfxProperty count = g.Exposed(Lg02_DestelloCabezaView.SparkCountProperty, VfxType.Float, 30f,
                "Cantidad de chispas por evento Destellar (la vista la toma de la config; el sistema tiene lugar para 48).");
            VfxProperty direction = g.Exposed(Lg02_DestelloCabezaView.DirectionProperty, VfxType.Vector3, new Vector3(0f, 0.5f, -0.85f),
                "Dirección de salida: el disparo reflejado sobre la normal del golpe e inclinado hacia arriba (la calcula la vista).");
            VfxProperty focus = g.Exposed(Lg02_DestelloCabezaView.FocusProperty, VfxType.Float, 0.6f,
                "Enfoque del cono: 1 = todas en la dirección de salida, 0 = esfera completa (mezcla con una dirección al azar).");
            VfxProperty speedMin = g.Exposed(Lg02_DestelloCabezaView.SpeedMinProperty, VfxType.Float, 2.2f, "Velocidad mínima de salida (m/s).");
            VfxProperty speedMax = g.Exposed(Lg02_DestelloCabezaView.SpeedMaxProperty, VfxType.Float, 5.5f, "Velocidad máxima de salida (m/s).");
            VfxProperty gravity = g.Exposed(Lg02_DestelloCabezaView.GravityProperty, VfxType.Vector3, new Vector3(0f, -9.81f, 0f), "Gravedad (m/s²).");
            VfxProperty sparkColor = g.Exposed(Lg02_DestelloCabezaView.SparkColorProperty, VfxType.Color, new Color(3.2f, 1.9f, 0.35f, 1f),
                "Color de las chispas (HDR, dorado).");
            VfxProperty starColor = g.Exposed(Lg02_DestelloCabezaView.StarColorProperty, VfxType.Color, new Color(4f, 2.8f, 0.9f, 1f),
                "Color de la estrella de cuatro puntas (HDR).");
            VfxProperty ringColor = g.Exposed(Lg02_DestelloCabezaView.RingColorProperty, VfxType.Color, new Color(2.2f, 1.4f, 0.3f, 1f),
                "Color del anillo que se abre (HDR).");
            VfxProperty starSize = g.Exposed(Lg02_DestelloCabezaView.StarSizeProperty, VfxType.Float, 0.45f, "Tamaño de la estrella (m).");
            VfxProperty ringSize = g.Exposed(Lg02_DestelloCabezaView.RingSizeProperty, VfxType.Float, 0.7f, "Tamaño del anillo (m).");
            VfxProperty starSeconds = g.Exposed(Lg02_DestelloCabezaView.StarSecondsProperty, VfxType.Float, 0.12f, "Vida de la estrella (s).");
            VfxProperty ringSeconds = g.Exposed(Lg02_DestelloCabezaView.RingSecondsProperty, VfxType.Float, 0.3f, "Vida del anillo (s).");
            VfxProperty scale = g.Exposed(Lg02_DestelloCabezaView.ScaleProperty, VfxType.Float, 1f,
                "Escala general: multiplica el tamaño de chispas, estrella y anillo.");
            VfxProperty starAge = g.Exposed(Lg02_DestelloCabezaView.StarAgeProperty, VfxType.Float, 0f,
                "Edad de la estrella 0..1: la anima la vista con el reloj del ámbito (el Shader Graph la apaga).");
            VfxProperty ringAge = g.Exposed(Lg02_DestelloCabezaView.RingAgeProperty, VfxType.Float, 0f,
                "Edad del anillo 0..1: abre el anillo y lo apaga.");

            VfxEvent burst = g.Event(Lg02_DestelloCabezaView.BurstEvent);

            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.8f), new Keyframe(1f, 0f));
            var pop = new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(0.25f, 1.15f), new Keyframe(0.6f, 1f), new Keyframe(1f, 0.2f));

            VfxSystem sparks = g.System("Chispas", SparkCapacity, VfxSpace.Local)
                .SpawnBurst(count, burst)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", Vector3.zero), ("arcSphere.sphere.radius", 0.02f))
                .Init("VelocityDirection", ("@speedMode", "Random"), ("Direction.direction", direction), ("MinSpeed", speedMin),
                    ("MaxSpeed", speedMax), ("DirectionBlend", focus))
                .InitRandom("lifetime", 0.3f, 0.6f)
                .InitRandom("size", 0.025f, 0.05f)
                .Init("SetAttribute", ("@attribute", "size"), ("@Composition", "Multiply"), ("Size", scale))
                .InitSet("scale", new Vector3(0.35f, 2.8f, 1f))
                .Update("Gravity", ("Force", gravity))
                .Update("Drag", ("dragCoefficient", 1.2f))
                .OutputQuad(ShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", sparkColor)
                    .Set("_EdadNormalizada", 0f)
                    .Set("_Forma", FormSpark)
                    .Block("Orient", ("@mode", "AlongVelocity"))
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(shrink))));

            VfxSystem star = g.System("Estrella", StarCapacity, VfxSpace.Local)
                .SpawnBurst(1f, burst)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", Vector3.zero), ("arcSphere.sphere.radius", 0.001f))
                .InitSet("lifetime", starSeconds)
                .InitSet("size", starSize)
                .Init("SetAttribute", ("@attribute", "size"), ("@Composition", "Multiply"), ("Size", scale))
                .InitSet("velocity", Vector3.zero)
                .OutputQuad(ShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", starColor)
                    .Set("_EdadNormalizada", starAge)
                    .Set("_Forma", FormStar)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(pop))));

            VfxSystem ring = g.System("Anillo", RingCapacity, VfxSpace.Local)
                .SpawnBurst(1f, burst)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", Vector3.zero), ("arcSphere.sphere.radius", 0.001f))
                .InitSet("lifetime", ringSeconds)
                .InitSet("size", ringSize)
                .Init("SetAttribute", ("@attribute", "size"), ("@Composition", "Multiply"), ("Size", scale))
                .InitSet("velocity", Vector3.zero)
                .OutputQuad(ShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", ringColor)
                    .Set("_EdadNormalizada", ringAge)
                    .Set("_Forma", FormRing));

            g.Group("1 · Chispas", sparks);
            g.Group("2 · Estrella", star);
            g.Group("3 · Anillo", ring);
            g.Sticky("Chispas en cono",
                "El evento Destellar suelta CantidadChispas chispas desde el punto del impacto. Velocity from Direction mezcla "
                + "DireccionSalida (el disparo reflejado, que calcula la vista) con una dirección al azar según EnfoqueCono; la "
                + "Gravedad y el arrastre las hacen caer, se estiran a lo largo de la velocidad y se achican con la vida.", sparks);
            g.Sticky("Estrella de cuatro puntas",
                "Una sola partícula quieta de DuracionEstrella (0,12 s) con Forma 1: la estrella en polares de "
                + "SGS_FormaPorDistancia. La curva de tamaño la hace saltar al 115 % y encoger; EdadEstrella la apaga.", star);
            g.Sticky("Anillo que se abre",
                "Una partícula de DuracionAnillo con Forma 2: el Shader Graph agranda el radio del anillo con EdadAnillo, que "
                + "anima la vista, y lo apaga al final. Es la onda fina que marca el punto exacto del tiro a la cabeza.", ring);

            return g.Save();
        }
    }
}
