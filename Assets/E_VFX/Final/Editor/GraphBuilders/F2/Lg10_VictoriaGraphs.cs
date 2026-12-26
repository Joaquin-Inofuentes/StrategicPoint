// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-10 · Victoria: los tres grafos del seed.
    /// <list type="bullet">
    /// <item><c>VFXGraphs/LG-10_BengalasVictoria.vfx</c>: UNA bengala (la vista usa una instancia por bengala). Estela
    /// continua en la cabeza (la mueve la vista por un tiro vertical) y, con el evento <c>Estallar</c>, chispas que caen,
    /// brillos que titilan y humo. El lenguaje de grafos de Fase 1 no tiene eventos de GPU: el "cohete que muere y dispara
    /// el estallido" es la vista, que conoce el tiempo de vuelo y manda el evento en el punto más alto.</item>
    /// <item><c>Shaders/LG-10_Estandarte.shadergraph</c>: Lit opaco de doble cara para <c>M_Estandarte</c>: onda de
    /// <c>SGS_OndaBandera</c> en los vértices (con normal recalculada), más fuerte con el izado y con el viento de Fase 1;
    /// emblema de estrella y anillo con <c>SGS_FormaPorDistancia</c> y borde dorado.</item>
    /// <item><c>Shaders/LG-10_ColorVictoria.shadergraph</c>: Unlit transparente para el cuadro de pantalla: tinte cálido
    /// parejo, bordes cálidos, resplandor arriba y una banda de entrada (<c>SGS_BandaBarrido</c>). Con Cambio en 0 el alfa
    /// es 0 (la imagen queda idéntica).</item>
    /// </list>
    /// Necesitan los SGS de WP-17 (<c>F2Forja</c> antes que <c>GenerateAll</c>, PED-W17-02) y los grafos de partículas
    /// compartidos de Fase 1 (<c>VFX_Chispa</c>, <c>VFX_Humo</c>).
    /// </summary>
    public sealed class Lg10_VictoriaGraphs : IEffectGraphBuilder
    {
        public const string FlaresGraphPath = "VFXGraphs/LG-10_BengalasVictoria.vfx";
        public const string StandardGraphPath = "Shaders/LG-10_Estandarte.shadergraph";
        public const string ColorGraphPath = "Shaders/LG-10_ColorVictoria.shadergraph";

        /// <summary>Capacidades por sistema (una instancia = una bengala; intensidad hasta 150 %).</summary>
        public const int TrailCapacity = 256;
        public const int BurstCapacity = 160;
        public const int GlitterCapacity = 96;
        public const int SmokeCapacity = 16;

        /// <summary>Ancho de <c>M_Estandarte</c> (m): la pendiente de la onda se divide por él para la normal.</summary>
        public const float StandardWidth = 1.5f;

        private const string SortPrioritySetting = "vfxSystemSortPriority";

        public static readonly Color ClothColor = new Color(0.07f, 0.15f, 0.42f, 1f);
        public static readonly Color BorderColor = new Color(1f, 0.74f, 0.2f, 1f);
        public static readonly Color EmblemColor = new Color(1f, 0.82f, 0.32f, 1f);
        public static readonly Color WarmColor = new Color(1f, 0.7f, 0.36f, 1f);
        public static readonly Color GlowColor = new Color(1f, 0.88f, 0.55f, 1f);

        public string EffectCode => "LG-10";

        public void Build(IGraphBuildContext context)
        {
            string band = context.SharedSubGraph(F2SubGraphs.BandaBarrido);
            string wave = context.SharedSubGraph(F2SubGraphs.OndaBandera);
            string forms = context.SharedSubGraph(F2SubGraphs.FormaPorDistancia);

            SgReport standard = BuildStandard(context, wave, forms);
            context.Log.Info("LG-10 Estandarte: " + standard.Nodes + " nodos, " + standard.Groups + " grupos, " + standard.Errors + " errores.");
            SgReport color = BuildColor(context, band);
            context.Log.Info("LG-10 ColorVictoria: " + color.Nodes + " nodos, " + color.Groups + " grupos, " + color.Errors + " errores.");
            VfxReport flares = BuildFlares(context);
            context.Log.Info("LG-10 BengalasVictoria: " + flares.Systems + " sistemas, " + flares.Groups + " grupos, " + flares.Errors + " errores.");
        }

        // ================================================================== Estandarte
        private static SgReport BuildStandard(IGraphBuildContext context, string waveSubGraph, string formsSubGraph)
        {
            SgGraph g = context.ShaderGraph(StandardGraphPath, SgTarget.UrpLit(s => s.Opaque().TwoSided(true).CastShadows(true)));
            var o = new F2GraphOps(g);

            SgProperty colorTela, colorBorde, colorEmblema, anchoBorde;
            using (g.Category("Tela"))
            {
                colorTela = g.Color("Color Tela", Lg10_VictoriaViewConfig.ColorTelaProperty, ClothColor, false);
                colorBorde = g.Color("Color Borde", Lg10_VictoriaViewConfig.ColorBordeProperty, BorderColor, false);
                colorEmblema = g.Color("Color Emblema", Lg10_VictoriaViewConfig.ColorEmblemaProperty, EmblemColor, false);
                anchoBorde = g.Range("Ancho Borde", Lg10_VictoriaViewConfig.AnchoBordeProperty, 0.06f, 0f, 0.2f);
            }

            SgProperty radioEstrella, puntas, hundimiento;
            using (g.Category("Emblema"))
            {
                radioEstrella = g.Range("Radio Estrella", Lg10_VictoriaViewConfig.RadioEstrellaProperty, 0.55f, 0.1f, 0.9f);
                puntas = g.Range("Puntas", Lg10_VictoriaViewConfig.PuntasProperty, 5f, 3f, 8f);
                hundimiento = g.Range("Hundimiento", Lg10_VictoriaViewConfig.HundimientoProperty, 0.45f, 0.1f, 0.9f);
            }

            SgProperty amplitudBaja, amplitudAlta, frecuencia, velocidad, influenciaViento;
            using (g.Category("Onda"))
            {
                amplitudBaja = g.Range("Amplitud Baja", Lg10_VictoriaViewConfig.AmplitudBajaProperty, 0.03f, 0f, 0.3f);
                amplitudAlta = g.Range("Amplitud Alta", Lg10_VictoriaViewConfig.AmplitudAltaProperty, 0.13f, 0f, 0.3f);
                frecuencia = g.Range("Frecuencia", Lg10_VictoriaViewConfig.FrecuenciaProperty, 3f, 0.5f, 8f);
                velocidad = g.Range("Velocidad Onda", Lg10_VictoriaViewConfig.VelocidadOndaProperty, 2.4f, 0f, 8f);
                influenciaViento = g.Range("Influencia Viento", Lg10_VictoriaViewConfig.InfluenciaVientoProperty, 0.6f, 0f, 2f);
            }

            SgProperty izado, brilloEmblema, vientoFuerza, vientoRafaga;
            using (g.Category("Dinámico (código)"))
            {
                izado = g.Range("Izado", Lg10_VictoriaViewConfig.IzadoProperty, 1f, 0f, 1f);
                brilloEmblema = g.Range("Brillo Emblema", Lg10_VictoriaViewConfig.BrilloEmblemaProperty, 0f, 0f, 1f);
                vientoFuerza = g.Global("_VFX_VientoFuerza", SgType.Float);
                vientoRafaga = g.Global("_VFX_VientoRafaga", SgType.Float);
            }

            SgPort u, v, px, py;
            using (g.Group("1 · Coordenadas de la tela"))
            {
                g.Sticky("UV de M_Estandarte",
                    "La malla de WP-17 mide 1,5 x 1 m con el borde del mástil en x = 0: UV.x va de 0 (mástil) a 1 (borde libre) y UV.y "
                    + "de 0 abajo a 1 arriba. Para el emblema se centran: ((u - 0,5) x 3, (v - 0,5) x 2), así una unidad vale lo mismo "
                    + "en los dos ejes (medio alto de la tela).");
                SgNode split = o.Split(g.Node("UVNode").Set("uvChannel", "UV0").Out());
                u = split.Out("R");
                v = split.Out("G");
                px = o.Mul(o.Sub(u, 0.5f), 3f);
                py = o.Mul(o.Sub(v, 0.5f), 2f);
            }

            SgNode wave;
            using (g.Group("2 · Onda con izado y viento"))
            {
                g.Sticky("SGS_OndaBandera",
                    "Amplitud = Lerp(Amplitud Baja, Amplitud Alta, Izado) x (1 + Viento Fuerza x Influencia Viento): abajo cuelga casi "
                    + "quieta y arriba flamea; el viento global de Fase 1 (_VFX_VientoFuerza, _VFX_VientoRafaga, de WindGlobalsView) la "
                    + "agranda y la ráfaga la acelera. La envolvente del subgrafo deja quieto el borde del mástil.");
                SgPort amplitude = o.Mul(o.Lerp(amplitudBaja.Port, amplitudAlta.Port, izado.Port),
                    o.Add(1f, o.Mul(vientoFuerza.Port, influenciaViento.Port)));
                SgPort speed = o.Mul(velocidad.Port, o.Add(1f, o.Mul(vientoRafaga.Port, 0.5f)));
                wave = g.SubGraphNode(waveSubGraph,
                    ("Coordenada Mastil", u),
                    ("Coordenada Alto", v),
                    ("Amplitud", amplitude),
                    ("Frecuencia", frecuencia.Port),
                    ("Velocidad", speed));
            }

            using (g.Group("3 · Vértices y normal"))
            {
                g.Sticky("La tela se mueve y la luz lo nota",
                    "Posición de objeto + (0, 0, Desplazamiento): la tela se ondula hacia adelante y hacia atrás. La normal sale de la "
                    + "pendiente: Normalize(Inclinacion / 1,5, 0, -1) (1,5 m de ancho, frente hacia -Z), así los pliegues se iluminan "
                    + "y se oscurecen con las luces de la escena.");
                SgNode position = o.Split(g.Node("PositionNode").Set("Space", "Object").Out());
                SgPort moved = o.Combine3(position.Out("R"), position.Out("G"), o.Add(position.Out("B"), wave.Out("Desplazamiento")));
                g.Vertex.Position(moved);
                g.Vertex.Normal(o.Normalize(o.Combine3(o.Div(wave.Out("Inclinacion"), StandardWidth), 0f, -1f)));
            }

            SgPort emblem;
            using (g.Group("4 · Emblema por distancia"))
            {
                g.Sticky("Estrella y anillo sin textura",
                    "SGS_FormaPorDistancia con las coordenadas giradas un cuarto de vuelta ((y, -x)) para que una punta de la estrella "
                    + "mire hacia arriba: máscara de estrella (Radio Estrella, Puntas, Hundimiento) más un anillo fino alrededor. Las "
                    + "dos máscaras se juntan con Maximum.");
                SgNode shape = g.SubGraphNode(formsSubGraph,
                    ("Posicion", o.Combine2(py, o.Negate(px))),
                    ("Radio Anillo", g.Constant(0.74f)),
                    ("Grosor Anillo", g.Constant(0.07f)),
                    ("Radio Estrella", radioEstrella.Port),
                    ("Puntas", puntas.Port),
                    ("Hundimiento", hundimiento.Port),
                    ("Afilado", g.Constant(1.5f)),
                    ("Suavidad", g.Constant(0.025f)));
                emblem = o.Max(shape.Out("MascaraEstrella"), shape.Out("MascaraAnillo"));
            }

            SgPort border;
            using (g.Group("5 · Borde dorado"))
            {
                g.Sticky("Ribete en tres lados",
                    "Arriba, abajo y en el borde libre: distancia al borde en metros (v, 1 - v y (1 - u) x 1,5) contra Ancho Borde con "
                    + "un Smoothstep de 4 mm. El lado del mástil queda sin ribete (ahí va la vaina de la tela).");
                SgPort w = anchoBorde.Port;
                SgPort bottom = o.OneMinus(o.Smoothstep(w, o.Add(w, 0.004f), v));
                SgPort top = o.OneMinus(o.Smoothstep(w, o.Add(w, 0.004f), o.OneMinus(v)));
                SgPort free = o.OneMinus(o.Smoothstep(w, o.Add(w, 0.004f), o.Mul(o.OneMinus(u), StandardWidth)));
                border = o.Max(o.Max(bottom, top), free);
            }

            using (g.Group("6 · Color, luz y brillo"))
            {
                g.Sticky("Tela mate con emblema que brilla",
                    "Color = Lerp(Lerp(Color Tela, Color Borde, borde), Color Emblema, emblema). Suavidad 0,25 y nada metálico: tela. "
                    + "Emisión = Color Emblema x emblema x Brillo Emblema: la vista la sube con el izado y la limita con la "
                    + "intensidad del efecto (\"reducir destellos\").");
                SgPort cloth = o.Lerp(colorTela.Port, colorBorde.Port, border);
                g.Fragment.BaseColor(o.Lerp(cloth, colorEmblema.Port, emblem));
                g.Fragment.Smoothness(g.Constant(0.25f));
                g.Fragment.Metallic(g.Constant(0f));
                g.Fragment.Emission(o.Mul(o.Mul(colorEmblema.Port, emblem), brilloEmblema.Port));
            }

            return g.Save();
        }

        // ================================================================== Color final de pantalla
        private static SgReport BuildColor(IGraphBuildContext context, string bandSubGraph)
        {
            SgGraph g = context.ShaderGraph(ColorGraphPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZTest(SgZTest.Always).ZWrite(SgZWrite.Off).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty colorCalido, colorResplandor, alfaBase, alfaBorde;
            using (g.Category("Color"))
            {
                colorCalido = g.Color("Color Calido", Lg10_VictoriaViewConfig.ColorCalidoProperty, WarmColor, false);
                colorResplandor = g.Color("Color Resplandor", Lg10_VictoriaViewConfig.ColorResplandorProperty, GlowColor, false);
                alfaBase = g.Range("Alfa Base", Lg10_VictoriaViewConfig.AlfaBaseProperty, 0.14f, 0f, 0.5f);
                alfaBorde = g.Range("Alfa Borde", Lg10_VictoriaViewConfig.AlfaBordeProperty, 0.36f, 0f, 0.8f);
            }

            SgProperty direccion, anchoBarrido, alfaBarrido;
            using (g.Category("Barrido de entrada"))
            {
                direccion = g.Vector("Direccion", Lg10_VictoriaViewConfig.DireccionProperty, new Vector4(0.35f, 1f, 0f, 0f));
                anchoBarrido = g.Range("Ancho Barrido", Lg10_VictoriaViewConfig.AnchoBarridoProperty, 0.3f, 0.02f, 1f);
                alfaBarrido = g.Range("Alfa Barrido", Lg10_VictoriaViewConfig.AlfaBarridoProperty, 0.3f, 0f, 0.8f);
            }

            SgProperty cambio, barrido, intensidad;
            using (g.Category("Dinámico (código)"))
            {
                cambio = g.Range("Cambio", Lg10_VictoriaViewConfig.CambioProperty, 0f, 0f, 1f);
                barrido = g.Range("Barrido", Lg10_VictoriaViewConfig.BarridoProperty, 0f, 0f, 1f);
                intensidad = g.Range("Intensidad", Lg10_VictoriaViewConfig.IntensidadProperty, 1f, 0f, 1f);
            }

            SgPort uv, aspect;
            using (g.Group("1 · Coordenadas de pantalla"))
            {
                g.Sticky("Pantalla de 0 a 1",
                    "Screen Position (Default) da la posición del píxel en la pantalla de 0 a 1 aunque el cuadro esté delante de la "
                    + "cámara a 0,6 m; Screen da ancho y alto en píxeles y su cociente corrige los bordes para que sean parejos.");
                uv = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default").Out();
                SgNode screen = g.Node("ScreenNode");
                aspect = o.Div(screen.Out("Width"), o.Max(screen.Out("Height"), 1f));
            }

            SgPort edges, glow;
            using (g.Group("2 · Bordes cálidos y resplandor"))
            {
                g.Sticky("Luz de atardecer",
                    "Bordes: Smoothstep(0,25, 0,9, distancia al centro con la x corregida por el aspecto) x Alfa Borde. Resplandor: "
                    + "Smoothstep(0,45, 1, y) aclara la parte de arriba hacia Color Resplandor, como el cielo de un final. Nada de "
                    + "esto lee la imagen de la escena: es un velo que se mezcla con alfa.");
                SgNode split = o.Split(uv);
                SgPort cx = o.Mul(o.Sub(split.Out("R"), 0.5f), aspect);
                SgPort cy = o.Sub(split.Out("G"), 0.5f);
                edges = o.Mul(o.Smoothstep(0.25f, 0.9f, o.Length(o.Combine2(cx, cy))), alfaBorde.Port);
                glow = o.Smoothstep(0.45f, 1f, split.Out("G"));
            }

            SgPort band;
            using (g.Group("3 · Banda de entrada"))
            {
                g.Sticky("SGS_BandaBarrido",
                    "Cuando entra el color, una banda clara cruza la pantalla de abajo hacia arriba (Direccion casi vertical; la vista "
                    + "anima Barrido de 0 a 1 una vez). En 0 y en 1 la banda queda fuera de pantalla: después no se ve.");
                band = g.SubGraphNode(bandSubGraph,
                    ("Coordenadas UV", uv),
                    ("Direccion", direccion.Port),
                    ("Avance", barrido.Port),
                    ("Ancho", anchoBarrido.Port),
                    ("Suavidad", g.Constant(0.08f))).Out("Banda");
            }

            using (g.Group("4 · Composición"))
            {
                g.Sticky("Velo cálido limitado",
                    "Alfa = (Alfa Base + bordes + resplandor x 0,12) x Cambio + banda x Alfa Barrido, todo por Intensidad y con tope "
                    + "0,7: nunca tapa la imagen. Color = Lerp(Color Calido, Color Resplandor, Saturate(resplandor + banda)). Con "
                    + "Cambio y Barrido en 0 el alfa es 0.");
                SgPort veil = o.Mul(o.Add(o.Add(alfaBase.Port, edges), o.Mul(glow, 0.12f)), cambio.Port);
                SgPort alpha = o.Min(o.Saturate(o.Mul(o.Add(veil, o.Mul(band, alfaBarrido.Port)), intensidad.Port)), 0.7f);
                g.Fragment.BaseColor(o.Lerp(colorCalido.Port, colorResplandor.Port, o.Saturate(o.Add(glow, band))));
                g.Fragment.Alpha(alpha);
            }

            return g.Save();
        }

        // ================================================================== Bengalas
        private static VfxReport BuildFlares(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(FlaresGraphPath);

            VfxProperty head = g.Exposed(Lg10_VictoriaViewConfig.HeadPositionProperty, VfxType.Vector3, Vector3.zero,
                "Cabeza de la bengala (local del monumento): la vista la mueve cada cuadro por un tiro vertical.");
            VfxProperty trailRate = g.Exposed(Lg10_VictoriaViewConfig.TrailRateProperty, VfxType.Float, 0f,
                "Partículas por segundo de la estela: la vista la prende mientras la bengala sube y la apaga al estallar.");
            VfxProperty flareColor = g.Exposed(Lg10_VictoriaViewConfig.FlareColorProperty, VfxType.Color, new Color(4f, 2.6f, 0.9f, 1f),
                "Color HDR de esta bengala (estela y chispas): dorado, blanco o verde; la intensidad del efecto lo baja.");
            VfxProperty burstPoint = g.Exposed(Lg10_VictoriaViewConfig.BurstPointProperty, VfxType.Vector3, new Vector3(0f, 14f, 0f),
                "Punto del estallido (local del monumento): el más alto del vuelo.");
            VfxProperty sparkCount = g.Exposed(Lg10_VictoriaViewConfig.SparkCountProperty, VfxType.Float, 90f, "Chispas por estallido.");
            VfxProperty speedMin = g.Exposed(Lg10_VictoriaViewConfig.SparkSpeedMinProperty, VfxType.Float, 6.5f, "Velocidad mínima de las chispas (m/s).");
            VfxProperty speedMax = g.Exposed(Lg10_VictoriaViewConfig.SparkSpeedMaxProperty, VfxType.Float, 9f, "Velocidad máxima de las chispas (m/s).");
            VfxProperty glitterCount = g.Exposed(Lg10_VictoriaViewConfig.GlitterCountProperty, VfxType.Float, 50f, "Brillos lentos por estallido.");
            VfxProperty glitterColor = g.Exposed(Lg10_VictoriaViewConfig.GlitterColorProperty, VfxType.Color, new Color(2.6f, 2.1f, 1.2f, 1f),
                "Color HDR de los brillos que titilan.");
            VfxProperty smokeCount = g.Exposed(Lg10_VictoriaViewConfig.SmokeCountProperty, VfxType.Float, 6f, "Bocanadas de humo por estallido.");
            VfxProperty smokeColor = g.Exposed(Lg10_VictoriaViewConfig.SmokeColorProperty, VfxType.Color, new Color(0.22f, 0.2f, 0.18f, 0.4f),
                "Color del humo, en lineal (el alfa lo hace más o menos denso).");
            VfxProperty gravity = g.Exposed(Lg10_VictoriaViewConfig.GravityProperty, VfxType.Vector3, new Vector3(0f, -4f, 0f),
                "Gravedad de las chispas (m/s²): suave, para que caigan como lluvia.");
            VfxProperty trailAge = g.Exposed(Lg10_VictoriaViewConfig.TrailAgeProperty, VfxType.Float, 0.1f, "Edad 0..1 que ve la estela (VFX_Chispa).");
            VfxProperty burstAge = g.Exposed(Lg10_VictoriaViewConfig.BurstAgeProperty, VfxType.Float, 0f, "Edad 0..1 del estallido (la anima la vista).");
            VfxProperty glitterAge = g.Exposed(Lg10_VictoriaViewConfig.GlitterAgeProperty, VfxType.Float, 0f, "Edad 0..1 de los brillos.");
            VfxProperty smokeAge = g.Exposed(Lg10_VictoriaViewConfig.SmokeAgeProperty, VfxType.Float, 0f, "Edad 0..1 del humo (VFX_Humo lo aclara).");

            VfxEvent burst = g.Event(Lg10_VictoriaViewConfig.BurstEvent);

            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.8f), new Keyframe(1f, 0f));
            VfxSystem trail = g.System("Estela", TrailCapacity, VfxSpace.Local)
                .SpawnRate(trailRate)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", head), ("arcSphere.sphere.radius", 0.06f))
                .InitRandom("velocity", new Vector3(-0.4f, -1.6f, -0.4f), new Vector3(0.4f, -0.4f, 0.4f))
                .InitRandom("lifetime", 0.35f, 0.6f)
                .InitRandom("size", 0.05f, 0.09f)
                .Update("Gravity", ("Force", new Vector3(0f, -3f, 0f)))
                .Update("Drag", ("dragCoefficient", 1.5f))
                .OutputQuad(SharedParticleGraphs.Chispa, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", flareColor)
                    .Set("_EdadNormalizada", trailAge)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(shrink)))
                    .Setting(SortPrioritySetting, 1));

            var sparkFade = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 0.85f), new Keyframe(1f, 0f));
            VfxSystem sparks = g.System("Estallido", BurstCapacity, VfxSpace.Local)
                .SpawnBurst(sparkCount, burst)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", burstPoint), ("arcSphere.sphere.radius", 0.15f))
                .Init("VelocitySpherical", ("@composition", "Overwrite"), ("@speedMode", "Random"), ("center", burstPoint),
                    ("MinSpeed", speedMin), ("MaxSpeed", speedMax))
                .InitRandom("lifetime", 1.7f, 2.2f)
                .InitRandom("size", 0.07f, 0.12f)
                .InitSet("scale", new Vector3(1f, 3.5f, 1f))
                .Update("Gravity", ("Force", gravity))
                .Update("Drag", ("dragCoefficient", 1.3f))
                .OutputQuad(SharedParticleGraphs.Chispa, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", flareColor)
                    .Set("_EdadNormalizada", burstAge)
                    .Block("Orient", ("@mode", "AlongVelocity"))
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(sparkFade)))
                    .Setting(SortPrioritySetting, 2));

            var twinkle = new AnimationCurve(
                new Keyframe(0f, 0.2f), new Keyframe(0.08f, 1f), new Keyframe(0.18f, 0.25f), new Keyframe(0.3f, 0.9f),
                new Keyframe(0.42f, 0.15f), new Keyframe(0.55f, 1f), new Keyframe(0.68f, 0.2f), new Keyframe(0.8f, 0.7f),
                new Keyframe(1f, 0f));
            VfxSystem glitter = g.System("Brillos", GlitterCapacity, VfxSpace.Local)
                .SpawnBurst(glitterCount, burst)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", burstPoint), ("arcSphere.sphere.radius", 0.3f))
                .Init("VelocitySpherical", ("@composition", "Overwrite"), ("@speedMode", "Random"), ("center", burstPoint),
                    ("MinSpeed", 2f), ("MaxSpeed", 4.5f))
                .InitRandom("lifetime", 2.6f, 3.4f)
                .InitRandom("size", 0.05f, 0.09f)
                .Update("Gravity", ("Force", new Vector3(0f, -1.2f, 0f)))
                .Update("Drag", ("dragCoefficient", 1.8f))
                .OutputQuad(SharedParticleGraphs.Chispa, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", glitterColor)
                    .Set("_EdadNormalizada", glitterAge)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(twinkle)))
                    .Setting(SortPrioritySetting, 3));

            var swell = new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 1.4f));
            VfxSystem smoke = g.System("Humo", SmokeCapacity, VfxSpace.Local)
                .SpawnBurst(smokeCount, burst)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", burstPoint), ("arcSphere.sphere.radius", 0.8f))
                .InitRandom("velocity", new Vector3(-0.6f, -0.2f, -0.6f), new Vector3(0.6f, 0.5f, 0.6f))
                .InitRandom("lifetime", 4f, 5f)
                .InitRandom("size", 1.6f, 2.6f)
                .Update("Gravity", ("Force", new Vector3(0f, 0.15f, 0f)))
                .Update("Drag", ("dragCoefficient", 0.6f))
                .OutputQuad(SharedParticleGraphs.Humo, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", smokeColor)
                    .Set("_EdadNormalizada", smokeAge)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(swell)))
                    .Setting(SortPrioritySetting, 0));

            g.Group("1 · Estela de la bengala", trail);
            g.Group("2 · Estallido", sparks);
            g.Group("3 · Brillos que titilan", glitter);
            g.Group("4 · Humo del estallido", smoke);
            g.Sticky("Estela movida desde la vista",
                "Emisión continua (TasaEstela) en una esfera chica alrededor de PosicionCabeza. La vista mueve la cabeza por un tiro "
                + "vertical que llega arriba con velocidad 0 (g = 2 H / T²) y apaga la tasa al estallar; las chispas caen un poco y "
                + "se achican con la vida: queda un trazo brillante del color de la bengala.", trail);
            g.Sticky("Evento Estallar en vez de evento de GPU",
                "La ficha pedía 'cohete que muere y dispara el estallido' con un evento de GPU; el lenguaje de grafos de Fase 1 no "
                + "los tiene. La vista sabe cuándo llega arriba cada bengala y manda Estallar con PuntoEstallido: ráfaga de "
                + "CantidadChispas con velocidad esférica al azar entre VelocidadMinima y VelocidadMaxima, gravedad suave, arrastre "
                + "y orientadas a la velocidad; se achican al final de la vida.", sparks);
            g.Sticky("Brillos",
                "Del mismo evento salen CantidadBrillos chispas lentas (2 a 4,5 m/s, mucho arrastre) que bajan despacio y titilan: "
                + "una curva de tamaño con picos y valles sobre la vida (Size over Life que multiplica) hace el parpadeo.", glitter);
            g.Sticky("Humo del estallido",
                "Pocas bocanadas grandes de VFX_Humo (mezcla alfa) que se quedan donde estalló, suben apenas y crecen con la vida; "
                + "ColorHumo llega en lineal y EdadHumo (la anima la vista) lo aclara. Se dibuja detrás de las chispas.", smoke);

            return g.Save();
        }
    }
}
