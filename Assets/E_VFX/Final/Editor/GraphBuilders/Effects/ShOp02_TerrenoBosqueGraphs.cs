// VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): lluvia que oscurece, charcos con reflejo y gotas, ceniza gris media, hojas ocre
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-02 · Terreno de bosque: <c>Shaders/SH-OP-02_TerrenoBosque.shadergraph</c>. URP Lit opaco, todo procedural
    /// (sin texturas). Siete grupos: UV de mundo, máscaras (pendiente con Dot, altura con Remap, ruido FBM), capas
    /// (barro, hojas, pasto, roca), humedad y charcos, gotas de lluvia y reflejo del cielo (Sine de Distance al centro de
    /// la gota, Fresnel Effect), ceniza y relieve. Checks del seed: vértices NO, dinámico sí (Humedad, Intensidad Lluvia,
    /// Cobertura Ceniza), trigonometría sí (Sine en el grupo 5), vectores sí (Dot en el grupo 2, Distance y Fresnel en el
    /// 5), subgraphs sí (SGS_UVMundoXZ, SGS_RuidoFBM).
    /// <para>
    /// Ola 5 (REV-A §2): la humedad oscurecía x (1 - 0,45 x Humedad) y la vista llegaba a ~0,35 en el héroe: -4,7 % de
    /// luminancia, sin charcos (sólo bajo 3-10 cm de altura) y sin brillo (la escena casi no refleja el cielo). Ahora el
    /// suelo se oscurece del todo (x 0,3) con Humedad 0,5, los charcos ocupan manchas en lo bajo y plano, el reflejo del
    /// cielo lo aproxima el grafo (Fresnel a Emission) y las gotas lo modulan; la ceniza es gris media y sólo en lo casi
    /// plano; las hojas son ocre.
    /// </para>
    /// </summary>
    public sealed class ShOp02_TerrenoBosqueGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-OP-02_TerrenoBosque.shadergraph";

        // Colores EN RANGO (LECCIONES L2) y con matices bien distintos (aceptación (a): clasificar capas por color).
        // Barro poco saturado (0,39) y hojas saturadas (0,71): mismo matiz, se separan por saturación y valor.
        public static readonly Color DefaultMudColor = new Color(0.28f, 0.22f, 0.17f, 1f);
        public static readonly Color DefaultLeavesColor = new Color(0.52f, 0.38f, 0.15f, 1f);   // ola 5: ocre (antes naranja 0,62; 0,34; 0,10)
        public static readonly Color DefaultGrassColor = new Color(0.24f, 0.44f, 0.13f, 1f);
        public static readonly Color DefaultRockColor = new Color(0.46f, 0.45f, 0.43f, 1f);

        /// <summary>Color del cielo que reflejan los charcos (el del horizonte del cielo procedural del showcase).</summary>
        public static readonly Color DefaultReflectionColor = new Color(0.62f, 0.72f, 0.85f, 1f);

        public const float DefaultTextureScale = 1.5f;
        public const float DefaultMudHeight = 0.15f;
        public const float DefaultGrassHeight = 0.55f;
        public const float DefaultRockSlope = 0.55f;
        public const float DefaultBlendHardness = 0.2f;

        /// <summary>Fuerza del reflejo aproximado del cielo en los charcos (Emission). Bajarla si la escena hornea reflejos.</summary>
        public const float DefaultSkyReflection = 0.55f;

        /// <summary>Humedad desde la que el suelo ya está oscurecido del todo (albedo x 0,3).</summary>
        public const float FullDarkWetness = 0.5f;

        /// <summary>Humedad desde la que los charcos aparecen y con la que llegan a su tamaño máximo.</summary>
        public const float PuddleStartWetness = 0.2f;
        public const float PuddleFullWetness = 0.7f;

        public string EffectCode => "SH-OP-02";

        public void Build(IGraphBuildContext context)
        {
            string worldUvPath = context.SharedSubGraph("SGS_UVMundoXZ");
            string fbmPath = context.SharedSubGraph("SGS_RuidoFBM");

            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpLit(s => s.Opaque().CastShadows(true)));

            SgProperty mudColor, leavesColor, grassColor, rockColor, textureScale, mudHeight, grassHeight, rockSlope, hardness;
            using (g.Category("Superficie"))
            {
                mudColor = g.Color("Color Barro", "_ColorBarro", DefaultMudColor, false);
                leavesColor = g.Color("Color Hojas", "_ColorHojas", DefaultLeavesColor, false);
                grassColor = g.Color("Color Pasto", "_ColorPasto", DefaultGrassColor, false);
                rockColor = g.Color("Color Roca", "_ColorRoca", DefaultRockColor, false);
                textureScale = g.Range("Escala Textura", "_EscalaTextura", DefaultTextureScale, 0.2f, 8f);
                mudHeight = g.Float("Altura Barro", "_AlturaBarro", DefaultMudHeight);
                grassHeight = g.Float("Altura Pasto", "_AlturaPasto", DefaultGrassHeight);
                rockSlope = g.Range("Pendiente Roca", "_PendienteRoca", DefaultRockSlope, 0f, 1f);
                hardness = g.Range("Dureza Mezcla", "_DurezaMezcla", DefaultBlendHardness, 0.01f, 1f);
            }

            SgProperty reflectionColor, skyReflection;
            using (g.Category("Agua"))
            {
                reflectionColor = g.Color("Color Reflejo", "_ColorReflejo", DefaultReflectionColor, false);
                skyReflection = g.Range("Reflejo Cielo", "_ReflejoCielo", DefaultSkyReflection, 0f, 1f);
            }

            SgProperty wetness, rain, ash;
            using (g.Category("Dinámico (código)"))
            {
                wetness = g.Range("Humedad", "_Humedad", 0f, 0f, 1f);
                rain = g.Range("Intensidad Lluvia", "_IntensidadLluvia", 0f, 0f, 1f);
                ash = g.Range("Cobertura Ceniza", "_CoberturaCeniza", 0f, 0f, 1f);
            }

            SgPort worldUv, fbm, grain;
            using (g.Group("1 · UV de mundo"))
            {
                g.Sticky("Coordenadas desde arriba",
                    "SGS_UVMundoXZ proyecta X y Z del mundo como UV (Escala Textura): el patrón no se estira con las lomas ni " +
                    "se repite igual entre parches. Sobre esa UV salen el ruido FBM (manchas de ~0,5 m) y un Simple Noise " +
                    "fino (grano de 2-3 cm).");
                worldUv = g.SubGraph(worldUvPath, ("Escala", textureScale.Port));
                fbm = g.SubGraph(fbmPath, ("Coordenadas UV", worldUv), ("Escala", g.Constant(1.2f)), ("Persistencia", g.Constant(0.5f)));
                grain = g.Node("NoiseNode").In("UV", worldUv).In("Scale", 40f).Out();
            }

            SgPort flatness, rock, leavesMask, grassMask, height, fbmCentered;
            using (g.Group("2 · Máscaras"))
            {
                g.Sticky("Pendiente, altura y ruido",
                    "Pendiente: Dot Product entre la normal de mundo y arriba da 1 en lo plano; Saturate((1 - dot) x 2,5) va " +
                    "de 0 (plano) a 1 (53 grados). Altura: Remap de Posición.y (objeto) entre Altura Barro y Altura Pasto a " +
                    "0..1. El FBM corre las dos para que los bordes no sean líneas.");
                SgNode normal = g.Node("NormalVectorNode").Set("Space", "World");
                SgNode up = g.Node("CombineNode").In("R", 0f).In("G", 1f).In("B", 0f);
                flatness = g.Node("DotProductNode").In("A", normal.Out()).In("B", up.Out("RGB")).Out();
                SgNode steep = g.Node("SaturateNode").In("In",
                    g.Node("MultiplyNode").In("A", g.Node("OneMinusNode").In("In", flatness).Out()).In("B", 2.5f).Out());
                SgNode centered = g.Node("SubtractNode").In("A", fbm).In("B", 0.5f);
                fbmCentered = centered.Out();
                SgNode noisySteep = g.Node("AddNode").In("A", steep.Out()).In("B", g.Node("MultiplyNode").In("A", fbmCentered).In("B", 0.3f).Out());
                SgNode halfHard = g.Node("MultiplyNode").In("A", hardness.Port).In("B", 0.5f);
                SgNode rockLow = g.Node("SubtractNode").In("A", rockSlope.Port).In("B", halfHard.Out());
                SgNode rockHigh = g.Node("AddNode").In("A", rockSlope.Port).In("B", halfHard.Out());
                rock = g.Node("SmoothstepNode").In("Edge1", rockLow.Out()).In("Edge2", rockHigh.Out()).In("In", noisySteep.Out()).Out();

                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                height = g.Node("SplitNode").In("In", position.Out()).Out("G");
                SgNode range = g.Node("CombineNode").In("R", mudHeight.Port).In("G", grassHeight.Port);
                SgNode alt01 = g.Node("RemapNode").In("In", height).In("In Min Max", range.Out("RG")).In("Out Min Max", new Vector4(0f, 1f, 0f, 0f));
                SgNode altNoisy = g.Node("AddNode").In("A", alt01.Out()).In("B", g.Node("MultiplyNode").In("A", fbmCentered).In("B", 0.6f).Out());
                SgNode negHard = g.Node("MultiplyNode").In("A", hardness.Port).In("B", -1f);
                leavesMask = g.Node("SmoothstepNode").In("Edge1", negHard.Out()).In("Edge2", hardness.Port).In("In", altNoisy.Out()).Out();
                SgNode grassLow = g.Node("OneMinusNode").In("In", hardness.Port);
                SgNode grassHigh = g.Node("AddNode").In("A", hardness.Port).In("B", 1f);
                grassMask = g.Node("SmoothstepNode").In("Edge1", grassLow.Out()).In("Edge2", grassHigh.Out()).In("In", altNoisy.Out()).Out();
            }

            SgPort layered;
            using (g.Group("3 · Capas"))
            {
                g.Sticky("Barro, hojas, pasto y roca",
                    "Tres Lerp encadenados: barro (bajo) → hojas (medio) → pasto (alto y plano) → roca (pendiente fuerte, al " +
                    "final para que gane). Las hojas son celdas de Voronoi (no visto en cursada) con tinte al azar por celda, " +
                    "de ocre a pardo (hojarasca, no naranja); el barro y el pasto llevan el ruido y el grano para no ser planos.");
                SgNode leaves = g.Node("VoronoiNode").In("UV", worldUv).In("AngleOffset", 3f).In("CellDensity", 9f);
                SgNode leavesTinted = g.Node("MultiplyNode").In("A", leavesColor.Port).In("B", new Vector4(0.72f, 0.62f, 0.48f, 1f));
                SgNode leavesColorMix = g.Node("LerpNode").In("A", leavesColor.Port).In("B", leavesTinted.Out()).In("T", leaves.Out("Cells"));
                SgNode leavesShade = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", leaves.Out("Out")).In("B", 0.35f).Out()).In("B", 0.75f);
                SgNode leavesFinal = g.Node("MultiplyNode").In("A", leavesColorMix.Out()).In("B", leavesShade.Out());
                SgNode mud = g.Node("MultiplyNode").In("A", mudColor.Port)
                    .In("B", g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", fbm).In("B", 0.3f).Out()).In("B", 0.85f).Out());
                SgNode grass = g.Node("MultiplyNode").In("A", grassColor.Port)
                    .In("B", g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", grain).In("B", 0.4f).Out()).In("B", 0.8f).Out());
                SgNode stone = g.Node("MultiplyNode").In("A", rockColor.Port)
                    .In("B", g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", grain).In("B", 0.35f).Out()).In("B", 0.8f).Out());
                SgNode mudLeaves = g.Node("LerpNode").In("A", mud.Out()).In("B", leavesFinal.Out()).In("T", leavesMask);
                SgNode withGrass = g.Node("LerpNode").In("A", mudLeaves.Out()).In("B", grass.Out()).In("T", grassMask);
                layered = g.Node("LerpNode").In("A", withGrass.Out()).In("B", stone.Out()).In("T", rock).Out();
            }

            SgPort wetAlbedo, puddle, wetSmooth;
            using (g.Group("4 · Humedad"))
            {
                g.Sticky("Suelo mojado y charcos",
                    "La tierra mojada se oscurece enseguida: Saturate(Humedad x 2) lleva el albedo a x 0,3 con Humedad 0,5 y la " +
                    "suavidad de 0,12 a 0,45. Charcos sólo en lo bajo (altura con ruido bajo 0,10-0,22 m) y casi plano (dot " +
                    "0,90-0,97): las manchas del FBM que quedan bajo un nivel que sube con Smoothstep(0,2; 0,7; Humedad) hasta " +
                    "0,5 (sin humedad, nivel 0: ningún charco). Agua oscura (x 0,3) y muy lisa (0,95); su brillo es el reflejo " +
                    "del grupo 5.");
                SgNode wetDark = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", wetness.Port).In("B", 1f / FullDarkWetness).Out());
                SgNode darken = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", wetDark.Out()).In("B", 0.7f).Out());
                SgNode damp = g.Node("MultiplyNode").In("A", layered).In("B", darken.Out());
                SgNode noisyHeight = g.Node("AddNode").In("A", height).In("B", g.Node("MultiplyNode").In("A", fbmCentered).In("B", 0.1f).Out());
                SgNode low = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.1f).In("Edge2", 0.22f).In("In", noisyHeight.Out()).Out());
                SgNode flatGate = g.Node("SmoothstepNode").In("Edge1", 0.9f).In("Edge2", 0.97f).In("In", flatness);
                SgNode grow = g.Node("SmoothstepNode").In("Edge1", PuddleStartWetness).In("Edge2", PuddleFullWetness).In("In", wetness.Port);
                SgNode level = g.Node("MultiplyNode").In("A", grow.Out()).In("B", 0.5f);
                SgNode levelLow = g.Node("SubtractNode").In("A", level.Out()).In("B", 0.03f);
                SgNode blob = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", levelLow.Out()).In("Edge2", level.Out()).In("In", fbm).Out());
                puddle = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", low.Out()).In("B", flatGate.Out()).Out()).In("B", blob.Out()).Out();
                SgNode water = g.Node("MultiplyNode").In("A", damp.Out()).In("B", 0.3f);
                wetAlbedo = g.Node("LerpNode").In("A", damp.Out()).In("B", water.Out()).In("T", puddle).Out();
                SgNode dampSmooth = g.Node("LerpNode").In("A", 0.12f).In("B", 0.45f).In("T", wetDark.Out());
                wetSmooth = g.Node("LerpNode").In("A", dampSmooth.Out()).In("B", 0.95f).In("T", puddle).Out();
            }

            SgPort ripples, reflection;
            using (g.Group("5 · Gotas y reflejo"))
            {
                g.Sticky("Gotas en los charcos y cielo reflejado",
                    "La UV de mundo x 2,6 se parte en celdas de ~26 cm: Floor da la celda y Fraction (no visto en cursada) la " +
                    "posición adentro. Cada celda tiene una gota con fase al azar (Simple Noise de la celda) y el centro corrido; " +
                    "vida = Fraction(Tiempo x 1,6 + fase) y radio = vida x 0,42. Distance (no visto) al centro menos el radio, " +
                    "por Sine (no visto) y una envolvente con Absolute (no visto): dos o tres anillos que se abren y se apagan " +
                    "(x 1 - vida), x Intensidad Lluvia x charco. La escena casi no refleja el cielo (no hornea la sonda de " +
                    "reflexión), así que el charco lo aproxima: Fresnel Effect (no visto, potencia 2) + 0,15, por Color Reflejo y " +
                    "Reflejo Cielo y modulado por los anillos, va a Emission.");
                SgNode cellUv = g.Node("MultiplyNode").In("A", worldUv).In("B", 2.6f);
                SgNode cellId = g.Node("FloorNode").In("In", cellUv.Out());
                SgNode local = g.Node("FractionNode").In("In", cellUv.Out());
                SgNode phase = g.Node("NoiseNode").In("UV", cellId.Out()).In("Scale", 13.7f);
                SgNode phase2 = g.Node("FractionNode").In("In", g.Node("MultiplyNode").In("A", phase.Out()).In("B", 4.7f).Out());
                SgNode centerX = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", g.Node("SubtractNode").In("A", phase.Out()).In("B", 0.5f).Out()).In("B", 0.4f).Out())
                    .In("B", 0.5f);
                SgNode centerY = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", g.Node("SubtractNode").In("A", phase2.Out()).In("B", 0.5f).Out()).In("B", 0.4f).Out())
                    .In("B", 0.5f);
                SgNode center = g.Node("CombineNode").In("R", centerX.Out()).In("G", centerY.Out());
                SgNode distanceToCenter = g.Node("DistanceNode").In("A", local.Out()).In("B", center.Out("RG"));
                SgNode time = g.Node("TimeNode");
                SgNode life = g.Node("FractionNode").In("In",
                    g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", 1.6f).Out()).In("B", phase.Out()).Out());
                SgNode front = g.Node("SubtractNode").In("A", distanceToCenter.Out()).In("B", g.Node("MultiplyNode").In("A", life.Out()).In("B", 0.42f).Out());
                SgNode wave = g.Node("SineNode").In("In", g.Node("MultiplyNode").In("A", front.Out()).In("B", 26f).Out());
                SgNode envelope = g.Node("OneMinusNode").In("In",
                    g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.12f).In("In", g.Node("AbsoluteNode").In("In", front.Out()).Out()).Out());
                SgNode fade = g.Node("OneMinusNode").In("In", life.Out());
                SgNode ring = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", wave.Out()).In("B", envelope.Out()).Out()).In("B", fade.Out());
                SgNode inPuddle = g.Node("MultiplyNode").In("A", rain.Port).In("B", puddle);
                ripples = g.Node("MultiplyNode").In("A", ring.Out()).In("B", inPuddle.Out()).Out();

                SgNode fresnel = g.Node("FresnelNode").In("Power", 2f);
                SgNode sheen = g.Node("AddNode").In("A", fresnel.Out()).In("B", 0.15f);
                SgNode rippleLight = g.Node("AddNode").In("A", ripples).In("B", 1f);
                SgNode amount = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", sheen.Out()).In("B", rippleLight.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", puddle).In("B", skyReflection.Port).Out());
                reflection = g.Node("MultiplyNode").In("A", reflectionColor.Port).In("B", amount.Out()).Out();
            }

            SgPort ashCover;
            using (g.Group("6 · Ceniza"))
            {
                g.Sticky("Ceniza gris sólo sobre lo que mira arriba",
                    "Cobertura Ceniza x Smoothstep(0,87; 0,96; dot + ruido x 0,2): la ceniza se asienta en lo casi plano (hasta " +
                    "unos 16 grados) con borde irregular y no se queda en las laderas ni en la roca. Gris medio con grano (0,135 " +
                    "lineal, ~0,4 en pantalla: no blanco como nieve) y suavidad 0,1; tapa los charcos y apaga su reflejo.");
                SgNode upFacing = g.Node("SmoothstepNode").In("Edge1", 0.87f).In("Edge2", 0.96f)
                    .In("In", g.Node("AddNode").In("A", flatness).In("B", g.Node("MultiplyNode").In("A", fbmCentered).In("B", 0.2f).Out()).Out());
                ashCover = g.Node("MultiplyNode").In("A", ash.Port).In("B", upFacing.Out()).Out();
                SgNode ashGrey = g.Node("MultiplyNode").In("A", new Vector4(0.135f, 0.13f, 0.125f, 1f))
                    .In("B", g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", grain).In("B", 0.4f).Out()).In("B", 0.8f).Out());
                SgNode albedo = g.Node("LerpNode").In("A", wetAlbedo).In("B", ashGrey.Out()).In("T", ashCover);
                SgNode smooth = g.Node("LerpNode").In("A", wetSmooth).In("B", 0.1f).In("T", ashCover);
                SgNode emission = g.Node("MultiplyNode").In("A", reflection).In("B", g.Node("OneMinusNode").In("In", ashCover).Out());
                g.Fragment.BaseColor(albedo.Out()).Smoothness(smooth.Out()).Metallic(g.Constant(0f)).Emission(emission.Out());
            }

            using (g.Group("7 · Relieve"))
            {
                g.Sticky("Normal desde la altura procedural",
                    "Normal From Height de: ruido x 0,25 + grano x 0,05 + roca x grano x 0,2 (fuera de los charcos y de la " +
                    "ceniza, con Maximum, no visto en cursada) + anillos de las gotas x 0,05. Así el agua queda lisa salvo los " +
                    "anillos, la roca más áspera y la ceniza suave.");
                SgNode dry = g.Node("OneMinusNode").In("In", g.Node("MaximumNode").In("A", puddle).In("B", ashCover).Out());
                SgNode rough = g.Node("AddNode")
                    .In("A", g.Node("AddNode")
                        .In("A", g.Node("MultiplyNode").In("A", fbm).In("B", 0.25f).Out())
                        .In("B", g.Node("MultiplyNode").In("A", grain).In("B", 0.05f).Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", rock).In("B", grain).Out()).In("B", 0.2f).Out());
                SgNode relief = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", rough.Out()).In("B", dry.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", ripples).In("B", 0.05f).Out());
                SgNode normal = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", relief.Out()).In("Strength", 0.02f);
                g.Fragment.NormalTS(normal.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("SH-OP-02: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
