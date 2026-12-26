// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafos de EX-03 (seed: <c>VFXGraphs/EX-03_ImpactosBala.vfx</c> y <c>Shaders/EX-03_Agujero.shadergraph</c>). La ficha
    /// pide subgraphs = No, así que las salidas del VFX no usan los VFX_* compartidos (que traen subgraphs) sino dos
    /// Shader Graph propios sin subgraphs: <c>EX-03_Particula</c> (alfa, nube y fragmentos) y <c>EX-03_Chispa</c>
    /// (aditivo). Trigonometría (Polar Coordinates y Sine) y operaciones vectoriales (Distance) en el agujero.
    /// Ola 5: las distancias al centro del quad usan la UV en X e Y (<see cref="UvXY"/>); con la UV entera (w = 1 en una
    /// malla) el agujero era invisible.
    /// </summary>
    public sealed class Ex03_ImpactosBalaGraphs : IEffectGraphBuilder
    {
        public const string HoleShaderRelative = "Shaders/EX-03_Agujero.shadergraph";
        public const string ParticleShaderRelative = "Shaders/EX-03_Particula.shadergraph";
        public const string SparkShaderRelative = "Shaders/EX-03_Chispa.shadergraph";
        public const string VfxRelative = "VFXGraphs/EX-03_ImpactosBala.vfx";
        public const string ParticleShaderAssetPath = "Assets/E_VFX/Final/" + ParticleShaderRelative;
        public const string SparkShaderAssetPath = "Assets/E_VFX/Final/" + SparkShaderRelative;

        public string EffectCode => "EX-03";

        public void Build(IGraphBuildContext context)
        {
            SgReport hole = BuildHoleShader(context);
            context.Log.Info("EX-03: " + HoleShaderRelative + " " + hole.Nodes + " nodos, " + hole.Groups + " grupos, " + hole.Errors + " errores.");
            SgReport particle = BuildParticleShader(context);
            context.Log.Info("EX-03: " + ParticleShaderRelative + " " + particle.Nodes + " nodos, " + particle.Errors + " errores.");
            SgReport spark = BuildSparkShader(context);
            context.Log.Info("EX-03: " + SparkShaderRelative + " " + spark.Nodes + " nodos, " + spark.Errors + " errores.");
            VfxReport vfx = BuildVfx(context);
            context.Log.Info("EX-03: " + VfxRelative + " " + vfx.Systems + " sistemas, " + vfx.Groups + " grupos, " + vfx.Errors + " errores.");
        }

        /// <summary>
        /// Agujero: Unlit transparente (alfa) sobre un quad. Núcleo oscuro y borde astillado irregular con el ángulo de Polar
        /// Coordinates en dos senos, grietas radiales y opacidad por código.
        /// </summary>
        private static SgReport BuildHoleShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(HoleShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).CastShadows(false).ReceiveShadows(false)));

            SgProperty opacity;
            SgProperty seed;
            SgProperty cracks;
            SgProperty rimColor;
            SgProperty coreColor;
            SgProperty coreRadius;
            SgProperty rimRadius;
            using (g.Category("Dinámico (código)"))
            {
                opacity = g.Range("Opacidad", "_Opacidad", 1f, 0f, 1f);
                seed = g.Float("Semilla", "_Semilla", 0f);
                cracks = g.Range("Grietas", "_Grietas", 0.5f, 0f, 1f);
                rimColor = g.Color("Color Borde", "_ColorBorde", new Color(0.8f, 0.8f, 0.78f, 1f), false);
            }

            using (g.Category("Forma"))
            {
                coreColor = g.Color("Color Nucleo", "_ColorNucleo", new Color(0.03f, 0.025f, 0.02f, 1f), false);
                coreRadius = g.Range("Radio Nucleo", "_RadioNucleo", 0.14f, 0.02f, 0.45f);
                rimRadius = g.Range("Radio Borde", "_RadioBorde", 0.3f, 0.05f, 0.5f);
            }

            SgPort angle;
            SgPort distance;
            using (g.Group("1 · Coordenadas polares"))
            {
                g.Sticky("Radio y ángulo del píxel",
                    "Distance entre la UV (sólo X e Y, con Split y Combine) y el centro del quad da el radio (operación vectorial); "
                    + "Polar Coordinates da el ángulo normalizado (-0,5 a 0,5) que usan el borde astillado y las grietas. La UV "
                    + "entera es un Vector4 y en una malla con UV de 2 componentes la GPU completa (x, y, 0, 1): con esa w = 1 la "
                    + "distancia nunca bajaba de 1 y el agujero salía transparente entero (ola 5).");
                SgPort uv = UvXY(g);
                SgNode polar = g.Node("PolarCoordinatesNode").In("UV", uv).In("Center", new Vector4(0.5f, 0.5f, 0f, 0f))
                    .In("Radial Scale", 1f).In("Length Scale", 1f);
                angle = g.Node("SplitNode").In("In", polar.Out()).Out("G");
                distance = g.Node("DistanceNode").In("A", uv).In("B", new Vector4(0.5f, 0.5f, 0f, 0f)).Out();
            }

            SgPort core;
            SgPort rim;
            SgPort rimEdge;
            using (g.Group("2 · Borde astillado"))
            {
                g.Sticky("Irregular sin texturas",
                    "Dos senos del ángulo (7 y 13 vueltas, desfasados por la Semilla) deforman los radios del núcleo y del borde: "
                    + "el núcleo queda casi redondo y el borde astillado bien irregular, distinto en cada agujero.");
                SgNode a7 = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", angle).In("B", 43.98f).Out()).In("B", seed.Port);
                SgNode s7 = g.Node("SineNode").In("In", a7.Out());
                SgNode a13 = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", angle).In("B", 81.68f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", seed.Port).In("B", 1.7f).Out());
                SgNode s13 = g.Node("SineNode").In("In", a13.Out());
                SgNode jag = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", s7.Out()).In("B", 0.6f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", s13.Out()).In("B", 0.4f).Out());
                SgNode coreR = g.Node("MultiplyNode").In("A", coreRadius.Port)
                    .In("B", g.Node("AddNode").In("A", 1f).In("B", g.Node("MultiplyNode").In("A", jag.Out()).In("B", 0.12f).Out()).Out());
                rimEdge = g.Node("MultiplyNode").In("A", rimRadius.Port)
                    .In("B", g.Node("AddNode").In("A", 1f).In("B", g.Node("MultiplyNode").In("A", jag.Out()).In("B", 0.3f).Out()).Out()).Out();
                core = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("SubtractNode").In("A", coreR.Out()).In("B", 0.02f).Out())
                    .In("Edge2", g.Node("AddNode").In("A", coreR.Out()).In("B", 0.01f).Out())
                    .In("In", distance).Out()).Out();
                rim = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("SubtractNode").In("A", rimEdge).In("B", 0.04f).Out())
                    .In("Edge2", rimEdge)
                    .In("In", distance).Out()).Out();
            }

            SgPort crack;
            using (g.Group("3 · Grietas radiales"))
            {
                g.Sticky("Líneas que salen del centro",
                    "El seno del ángulo con 5 vueltas, en valor absoluto y elevado a 60, deja diez líneas finas; se apagan hacia el borde "
                    + "del quad y las escala Grietas (concreto y vidrio 1, madera poco, tierra y metal nada).");
                SgNode a5 = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", angle).In("B", 31.42f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", seed.Port).In("B", 2.3f).Out());
                SgNode lines = g.Node("PowerNode").In("A", g.Node("AbsoluteNode").In("In", g.Node("SineNode").In("In", a5.Out()).Out()).Out()).In("B", 60f);
                SgNode reach = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.25f).In("Edge2", 0.5f).In("In", distance).Out());
                SgNode outside = g.Node("OneMinusNode").In("In", core);
                SgNode shaped = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", lines.Out()).In("B", reach.Out()).Out()).In("B", outside.Out());
                crack = g.Node("MultiplyNode").In("A", shaped.Out()).In("B", cracks.Port).Out();
            }

            using (g.Group("4 · Color y opacidad"))
            {
                g.Sticky("Oscuro adentro, claro en el borde",
                    "El color va del Color Borde (el material de abajo que quedó a la vista) al Color Nucleo en el agujero y en las "
                    + "grietas; el alfa es el mayor entre núcleo, borde (0,8) y grietas, por la Opacidad que la vista baja al final.");
                SgNode dark = g.Node("MaximumNode").In("A", core).In("B", crack);
                SgNode color = g.Node("LerpNode").In("A", rimColor.Port).In("B", coreColor.Port).In("T", dark.Out());
                SgNode rimAlpha = g.Node("MultiplyNode").In("A", rim).In("B", 0.8f);
                SgNode shape = g.Node("MaximumNode").In("A", g.Node("MaximumNode").In("A", core).In("B", rimAlpha.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", crack).In("B", 0.9f).Out());
                SgNode alpha = g.Node("MultiplyNode").In("A", g.Node("SaturateNode").In("In", shape.Out()).Out()).In("B", opacity.Port);
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        /// <summary>Partícula de nube y fragmentos: Unlit transparente (alfa), Support VFX Graph; máscara redonda con Distance.</summary>
        private static SgReport BuildParticleShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(ParticleShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).TwoSided(true).SupportVfxGraph(true).CastShadows(false)));

            SgProperty tint;
            SgProperty age;
            SgProperty hardness;
            using (g.Category("Dinámico (código)"))
            {
                tint = g.Color("Color Particula", "_ColorParticula", new Color(0.64f, 0.64f, 0.62f, 0.85f), false);
                age = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
            }

            using (g.Category("Forma"))
            {
                hardness = g.Range("Dureza", "_Dureza", 0.2f, 0f, 1f);
            }

            SgPort mask;
            using (g.Group("1 · Mascara redonda"))
            {
                g.Sticky("Bocanada o fragmento",
                    "Distance de la UV (sólo X e Y) al centro y un Smoothstep cuyo borde interno sube con la Dureza: la nube usa "
                    + "Dureza baja (borde blando) y los fragmentos alta (borde nítido, estirados a lo largo de la velocidad en el VFX).");
                SgNode d = g.Node("DistanceNode").In("A", UvXY(g)).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                SgNode inner = g.Node("LerpNode").In("A", 0.05f).In("B", 0.42f).In("T", hardness.Port);
                mask = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", inner.Out()).In("Edge2", 0.5f).In("In", d.Out()).Out()).Out();
            }

            using (g.Group("2 · Color y edad"))
            {
                g.Sticky("Se aclara y se borra",
                    "El color de la partícula (perfil de la superficie) se aclara un poco con la Edad Normalizada que anima la vista; "
                    + "el alfa es la máscara por el alfa del color y se borra en la segunda mitad de la edad.");
                SgNode lighter = g.Node("LerpNode").In("A", tint.Port).In("B", new Vector4(0.85f, 0.85f, 0.85f, 1f))
                    .In("T", g.Node("MultiplyNode").In("A", age.Port).In("B", 0.3f).Out());
                SgNode fade = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.45f).In("Edge2", 1f).In("In", age.Port).Out());
                SgNode tintAlpha = g.Node("SplitNode").In("In", tint.Port);
                SgNode alpha = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", mask).In("B", tintAlpha.Out("A")).Out()).In("B", fade.Out());
                g.Fragment.BaseColor(lighter.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        /// <summary>Chispa: Unlit transparente aditivo, Support VFX Graph; punto con centro blanco que se apaga con la edad.</summary>
        private static SgReport BuildSparkShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(SparkShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true).CastShadows(false)));

            SgProperty tint;
            SgProperty age;
            using (g.Category("Dinámico (código)"))
            {
                tint = g.Color("Color Particula", "_ColorParticula", new Color(1.2f, 0.78f, 0.32f, 1f), true);
                age = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
            }

            SgPort glow;
            using (g.Group("1 · Punto brillante"))
            {
                g.Sticky("Chispa sin textura",
                    "Distance de la UV (sólo X e Y) al centro, invertida y al cuadrado: un punto que brilla en el centro y se apaga "
                    + "hacia el borde del quad; el VFX lo estira a lo largo de la velocidad para que parezca una raya incandescente.");
                SgNode d = g.Node("DistanceNode").In("A", UvXY(g)).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                SgNode inv = g.Node("SaturateNode").In("In", g.Node("OneMinusNode").In("In", g.Node("MultiplyNode").In("A", d.Out()).In("B", 2f).Out()).Out());
                glow = g.Node("MultiplyNode").In("A", inv.Out()).In("B", inv.Out()).Out();
            }

            using (g.Group("2 · Color y enfriado"))
            {
                g.Sticky("Se enfría al caer",
                    "El brillo por (1 - Edad Normalizada) tiñe el color de la chispa y suma un centro blanco; como la mezcla es aditiva, "
                    + "el alfa es la misma intensidad: al final de la vida la chispa ya no suma nada a la imagen.");
                SgNode life = g.Node("OneMinusNode").In("In", age.Port);
                SgNode energy = g.Node("MultiplyNode").In("A", glow).In("B", life.Out());
                SgNode colored = g.Node("MultiplyNode").In("A", tint.Port).In("B", energy.Out());
                SgNode hot = g.Node("MultiplyNode").In("A", g.Node("PowerNode").In("A", energy.Out()).In("B", 3f).Out()).In("B", new Vector4(0.4f, 0.4f, 0.4f, 0f));
                SgNode color = g.Node("AddNode").In("A", colored.Out()).In("B", hot.Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(g.Node("SaturateNode").In("In", energy.Out()).Out());
            }

            return g.Save();
        }

        /// <summary>
        /// UV0 con sólo X e Y (Split + Combine RG, nodos de cursada). El nodo UV entrega un Vector4 y la GPU completa con
        /// (x, y, 0, 1) la UV de 2 componentes de una malla (M_Quad): conectado entero a Distance, Shader Graph resuelve el
        /// puerto dinámico en Vector4 y la distancia al centro (0,5; 0,5; 0; 0) nunca baja de 1. Así el agujero salía con
        /// alfa 0 en todo el quad (0 px de cambio en la estación, REV-B §26). Con Vector2 el puerto se recorta a 2 componentes.
        /// Se crea dentro del grupo abierto (cada llamada, nodos nuevos).
        /// </summary>
        private static SgPort UvXY(SgGraph g)
        {
            SgNode split = g.Node("SplitNode").In("In", g.Node("UVNode").Out());
            return g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).Out("RG");
        }

        private static VfxReport BuildVfx(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(VfxRelative);

            VfxProperty cloudColor = g.Exposed(Ex03_ImpactosBalaView.CloudColorProperty, VfxType.Color, new Color(0.64f, 0.64f, 0.62f, 0.85f),
                "Color de la nube del material (lo elige la vista con el perfil de la superficie).");
            VfxProperty fragmentColor = g.Exposed(Ex03_ImpactosBalaView.FragmentColorProperty, VfxType.Color, new Color(0.5f, 0.5f, 0.48f, 1f),
                "Color de astillas, esquirlas, terrones o gotas.");
            VfxProperty sparkColor = g.Exposed(Ex03_ImpactosBalaView.SparkColorProperty, VfxType.Color, new Color(1.2f, 0.78f, 0.32f, 1f),
                "Color de las chispas (metal y un poco el concreto).");
            VfxProperty cloudCount = g.Exposed(Ex03_ImpactosBalaView.CloudCountProperty, VfxType.Float, 20f, "Bocanadas de nube por impacto.");
            VfxProperty fragmentCount = g.Exposed(Ex03_ImpactosBalaView.FragmentCountProperty, VfxType.Float, 16f, "Fragmentos por impacto.");
            VfxProperty sparkCount = g.Exposed(Ex03_ImpactosBalaView.SparkCountProperty, VfxType.Float, 0f, "Chispas por impacto (Chispas 0..1 x máximo).");
            VfxProperty cloudVelMin = g.Exposed(Ex03_ImpactosBalaView.CloudVelocityMinProperty, VfxType.Vector3, new Vector3(-0.6f, 0.4f, -0.6f),
                "Esquina mínima de la caja de velocidades de la nube (la arma la vista con la normal).");
            VfxProperty cloudVelMax = g.Exposed(Ex03_ImpactosBalaView.CloudVelocityMaxProperty, VfxType.Vector3, new Vector3(0.6f, 1.8f, 0.6f),
                "Esquina máxima de la caja de velocidades de la nube.");
            VfxProperty fragmentVelMin = g.Exposed(Ex03_ImpactosBalaView.FragmentVelocityMinProperty, VfxType.Vector3, new Vector3(-1.5f, 2f, -1.5f),
                "Esquina mínima de la caja de velocidades de los fragmentos.");
            VfxProperty fragmentVelMax = g.Exposed(Ex03_ImpactosBalaView.FragmentVelocityMaxProperty, VfxType.Vector3, new Vector3(1.5f, 4.5f, 1.5f),
                "Esquina máxima de la caja de velocidades de los fragmentos.");
            VfxProperty sparkVelMin = g.Exposed(Ex03_ImpactosBalaView.SparkVelocityMinProperty, VfxType.Vector3, new Vector3(-3f, 3f, -3f),
                "Esquina mínima de la caja de velocidades de las chispas.");
            VfxProperty sparkVelMax = g.Exposed(Ex03_ImpactosBalaView.SparkVelocityMaxProperty, VfxType.Vector3, new Vector3(3f, 7f, 3f),
                "Esquina máxima de la caja de velocidades de las chispas.");
            VfxProperty cloudSizeMin = g.Exposed(Ex03_ImpactosBalaView.CloudSizeMinProperty, VfxType.Float, 0.22f, "Tamaño mínimo de una bocanada (m).");
            VfxProperty cloudSizeMax = g.Exposed(Ex03_ImpactosBalaView.CloudSizeMaxProperty, VfxType.Float, 0.4f, "Tamaño máximo de una bocanada (m).");
            VfxProperty fragmentSizeMin = g.Exposed(Ex03_ImpactosBalaView.FragmentSizeMinProperty, VfxType.Float, 0.05f, "Tamaño mínimo de un fragmento (m).");
            VfxProperty fragmentSizeMax = g.Exposed(Ex03_ImpactosBalaView.FragmentSizeMaxProperty, VfxType.Float, 0.09f, "Tamaño máximo de un fragmento (m).");
            VfxProperty fragmentScale = g.Exposed(Ex03_ImpactosBalaView.FragmentScaleProperty, VfxType.Vector3, Vector3.one,
                "Escala de los fragmentos (y a lo largo de la velocidad: astillas largas).");
            VfxProperty cloudScale = g.Exposed(Ex03_ImpactosBalaView.CloudScaleProperty, VfxType.Vector3, Vector3.one,
                "Escala de la nube: crece con la edad (la anima la vista).");
            VfxProperty gravity = g.Exposed(Ex03_ImpactosBalaView.GravityProperty, VfxType.Vector3, new Vector3(0f, -9.81f, 0f), "Gravedad (m/s²).");
            VfxProperty cloudForce = g.Exposed(Ex03_ImpactosBalaView.CloudForceProperty, VfxType.Vector3, new Vector3(0f, 0.5f, 0f),
                "Fuerza sobre la nube: una subida lenta.");
            VfxProperty cloudAge = g.Exposed(Ex03_ImpactosBalaView.CloudAgeProperty, VfxType.Float, 0f, "Edad de la nube 0..1 (la anima la vista).");
            VfxProperty fragmentAge = g.Exposed(Ex03_ImpactosBalaView.FragmentAgeProperty, VfxType.Float, 0f, "Edad de los fragmentos 0..1.");
            VfxProperty sparkAge = g.Exposed(Ex03_ImpactosBalaView.SparkAgeProperty, VfxType.Float, 0f, "Edad de las chispas 0..1.");

            VfxEvent impact = g.Event(Ex03_ImpactosBalaView.ImpactEvent);

            VfxSystem cloud = g.System("Nube", Ex03_ImpactosBalaMath.CloudCapacity, VfxSpace.Local)
                .SpawnBurst(cloudCount, impact)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", Vector3.zero), ("arcSphere.sphere.radius", 0.04f))
                .InitRandom("velocity", cloudVelMin, cloudVelMax)
                .InitRandom("lifetime", 0.7f, 1.1f)
                .InitRandom("size", cloudSizeMin, cloudSizeMax)
                .Update("Gravity", ("Force", cloudForce))
                .Update("Drag", ("dragCoefficient", 4f))
                .UpdateSet("scale", cloudScale)
                .OutputQuad(ParticleShaderAssetPath, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", cloudColor)
                    .Set("_EdadNormalizada", cloudAge)
                    .Set("_Dureza", 0.1f));

            VfxSystem fragments = g.System("Fragmentos", Ex03_ImpactosBalaMath.FragmentCapacity, VfxSpace.Local)
                .SpawnBurst(fragmentCount, impact)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", Vector3.zero), ("arcSphere.sphere.radius", 0.02f))
                .InitRandom("velocity", fragmentVelMin, fragmentVelMax)
                .InitRandom("lifetime", 0.5f, 0.9f)
                .InitRandom("size", fragmentSizeMin, fragmentSizeMax)
                .InitSet("scale", fragmentScale)
                .Update("Gravity", ("Force", gravity))
                .Update("Drag", ("dragCoefficient", 0.6f))
                .OutputQuad(ParticleShaderAssetPath, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", fragmentColor)
                    .Set("_EdadNormalizada", fragmentAge)
                    .Set("_Dureza", 0.85f)
                    .Block("Orient", ("@mode", "AlongVelocity")));

            VfxSystem sparks = g.System("Chispas", Ex03_ImpactosBalaMath.SparkCapacity, VfxSpace.Local)
                .SpawnBurst(sparkCount, impact)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", Vector3.zero), ("arcSphere.sphere.radius", 0.01f))
                .InitRandom("velocity", sparkVelMin, sparkVelMax)
                .InitRandom("lifetime", 0.2f, 0.45f)
                .InitRandom("size", 0.08f, 0.14f)
                .InitSet("scale", new Vector3(0.6f, 3f, 1f))
                .Update("Gravity", ("Force", gravity))
                .OutputQuad(SparkShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", sparkColor)
                    .Set("_EdadNormalizada", sparkAge)
                    .Block("Orient", ("@mode", "AlongVelocity")));

            g.Group("1 · Nube", cloud);
            g.Group("2 · Fragmentos", fragments);
            g.Group("3 · Chispas", sparks);
            g.Sticky("Nube del material",
                "El evento Impactar suelta CantidadNube bocanadas blandas con velocidad dentro de la caja de la nube (abierta "
                + "alrededor de la normal); el arrastre alto las frena enseguida, suben despacio y EscalaNube las agranda con la edad.", cloud);
            g.Sticky("Astillas, esquirlas, terrones",
                "Con el mismo evento salen los fragmentos del perfil (color, cantidad, tamaño y estiramiento por superficie), más "
                + "rápidos y en un cono más cerrado; caen por Gravedad y se orientan a lo largo de la velocidad.", fragments);
            g.Sticky("Chispas del metal",
                "CantidadChispas sale del perfil (metal 60, concreto unas pocas, el resto 0): rayas aditivas muy rápidas, de vida "
                + "corta, que caen por gravedad; EdadChispas las enfría hasta apagarlas antes de medio segundo.", sparks);

            return g.Save();
        }
    }
}
