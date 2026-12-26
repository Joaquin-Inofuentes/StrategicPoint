// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EC-02 · Grafos propios del complejo (los de los atómicos que compone no se duplican):
    /// <list type="bullet">
    /// <item><c>Shaders/EC-02_EstelaGranada.shadergraph</c>: URP Unlit transparente (mezcla alfa) para el
    /// <c>TrailRenderer</c> de la granada: humo gris que ondula (Sine) y se disipa hacia la cola, con una brasa naranja en la
    /// punta; el perfil transversal usa Length.</item>
    /// <item><c>Shaders/EC-02_CharcoFuego.shadergraph</c>: URP Unlit aditivo sobre un cuadro tendido al ras:
    /// SGS_MascaraRadial (disco irregular) + ruido que avanza hacia afuera en coordenadas polares + núcleo por Distance +
    /// parpadeo con Sine -> SGS_RampaCalor.</item>
    /// </list>
    /// Checks del seed que cumplen estos grafos: cursada sí (Shader Graph URP Unlit), D sí (Intensidad, Semilla y
    /// Crecimiento los escribe la vista), T sí (Sine, Polar Coordinates), X sí (Length, Distance), subgraphs sí
    /// (SGS_MascaraRadial, SGS_RampaCalor). Ningún grafo propio conecta Vertex.Position.
    /// </summary>
    public sealed class Ec02_GranadaIncendiariaGraphs : IEffectGraphBuilder
    {
        public const string TrailGraphPath = "Shaders/EC-02_EstelaGranada.shadergraph";
        public const string PoolGraphPath = "Shaders/EC-02_CharcoFuego.shadergraph";

        public string EffectCode => "EC-02";

        public void Build(IGraphBuildContext context)
        {
            BuildTrail(context);
            BuildPool(context);
        }

        private static void BuildTrail(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(TrailGraphPath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).TwoSided(true).CastShadows(false).ReceiveShadows(false)));

            SgProperty smokeColor, emberColor, emberLength, smokeOpacity;
            SgProperty waveFrequency, waveSpeed, waveAmplitude;
            SgProperty intensity, seed;
            using (g.Category("Superficie"))
            {
                smokeColor = g.Color("Color Humo", "_ColorHumo", new Color(0.36f, 0.34f, 0.31f, 1f), false);
                emberColor = g.Color("Color Brasa", "_ColorBrasa", new Color(1f, 0.48f, 0.1f, 1f), false);
                emberLength = g.Range("Largo Brasa", "_LargoBrasa", 0.18f, 0.02f, 0.8f);
                smokeOpacity = g.Range("Opacidad Humo", "_OpacidadHumo", 0.6f, 0f, 1f);
            }

            using (g.Category("Animación"))
            {
                waveFrequency = g.Range("Frecuencia Ondas", "_FrecuenciaOndas", 9f, 0f, 30f);
                waveSpeed = g.Range("Velocidad Ondas", "_VelocidadOndas", 6f, 0f, 20f);
                waveAmplitude = g.Range("Amplitud Ondas", "_AmplitudOndas", 0.22f, 0f, 0.5f);
            }

            using (g.Category("Dinámico (código)"))
            {
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
                seed = g.Float("Semilla", "_Semilla", 0f);
            }

            SgPort along, across;
            using (g.Group("1 · Coordenadas de la estela"))
            {
                g.Sticky("A lo largo y a lo ancho",
                    "El TrailRenderer en modo Stretch da UV0.x a lo largo de la estela (0 en la granada, 1 en la cola) y UV0.y "
                    + "a lo ancho de la cinta. Se separan con Split para armar el perfil transversal y el desvanecido a lo largo.");
                SgNode split = g.Node("SplitNode").In("In", g.Node("UVNode").Set("uvChannel", "UV0").Out());
                along = split.Out("R");
                across = split.Out("G");
            }

            SgPort profile, centerDistance;
            using (g.Group("2 · Perfil que ondula"))
            {
                g.Sticky("Sine corre el eje y Length mide la distancia",
                    "Una onda Sine(u · Frecuencia Ondas - Time · Velocidad Ondas + Semilla) corre el centro de la cinta, más "
                    + "hacia la cola (multiplicada por u): el humo serpentea. Length del desvío al centro (escalado a 0..1) da la "
                    + "distancia al eje; 1 - Smoothstep(0,35, 1, d) deja el centro denso y el borde suave.");
                SgNode phase = g.Node("AddNode")
                    .In("A", g.Node("SubtractNode")
                        .In("A", g.Node("MultiplyNode").In("A", along).In("B", waveFrequency.Port).Out())
                        .In("B", g.Node("MultiplyNode").In("A", g.Node("TimeNode").Out("Time")).In("B", waveSpeed.Port).Out())
                        .Out())
                    .In("B", seed.Port);
                SgNode wave = g.Node("MultiplyNode")
                    .In("A", g.Node("SineNode").In("In", phase.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", waveAmplitude.Port).In("B", along).Out());
                SgNode offset = g.Node("MultiplyNode")
                    .In("A", g.Node("SubtractNode")
                        .In("A", g.Node("SubtractNode").In("A", across).In("B", 0.5f).Out())
                        .In("B", wave.Out())
                        .Out())
                    .In("B", 2f);
                SgNode lateral = g.Node("CombineNode").In("R", offset.Out()).In("G", 0f);
                centerDistance = g.Node("LengthNode").In("In", lateral.Out("RG")).Out();
                profile = g.Node("OneMinusNode")
                    .In("In", g.Node("SmoothstepNode").In("Edge1", 0.35f).In("Edge2", 1f).In("In", centerDistance).Out())
                    .Out();
            }

            SgPort ember;
            using (g.Group("3 · Brasa en la punta"))
            {
                g.Sticky("Punta caliente",
                    "La granada incendiaria deja una punta encendida: 1 - Smoothstep(0, Largo Brasa, u) vale 1 en la granada y se "
                    + "apaga enseguida; multiplicada por un núcleo angosto (1 - Smoothstep(0, 0,5, d)) queda una brasa fina en el "
                    + "centro de la cinta, que después se pinta con Color Brasa (naranja en rango: el showcase no tiene bloom).");
                SgNode head = g.Node("OneMinusNode")
                    .In("In", g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", emberLength.Port).In("In", along).Out());
                SgNode core = g.Node("OneMinusNode")
                    .In("In", g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", 0.5f).In("In", centerDistance).Out());
                ember = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", head.Out()).In("B", core.Out()).Out()).Out();
            }

            SgPort smoke;
            using (g.Group("4 · Humo que se disipa"))
            {
                g.Sticky("Desvanecido y bocanadas",
                    "El humo se apaga hacia la cola con Power(saturate(1 - u), 1,5) y se corta en bocanadas con Simple Noise sobre "
                    + "(u · 6 - Time, v), mezclado con Lerp entre 0,55 y 1 para que nunca quede un agujero. El alfa del vértice "
                    + "(gradiente de color del TrailRenderer) también lo apaga en la cola. El Saturate antes del Power no cambia "
                    + "nada con u entre 0 y 1; le asegura al compilador una base no negativa (sin él avisa pow(f, e) con f negativo).");
                // Ola 5 (W5_H1): Saturate antes del Power (aviso "pow(f, e) will not work for negative f"); mismo aspecto.
                SgNode fadeBase = g.Node("SaturateNode").In("In", g.Node("OneMinusNode").In("In", along).Out());
                SgNode fade = g.Node("PowerNode").In("A", fadeBase.Out()).In("B", 1.5f);
                SgNode puffU = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", along).In("B", 6f).Out())
                    .In("B", g.Node("TimeNode").Out("Time"));
                SgNode puffUv = g.Node("CombineNode").In("R", puffU.Out()).In("G", across);
                SgNode puffs = g.Node("LerpNode").In("A", 0.55f).In("B", 1f)
                    .In("T", g.Node("NoiseNode").In("UV", puffUv.Out("RG")).In("Scale", 8f).Out());
                SgNode vertexAlpha = g.Node("SplitNode").In("In", g.Node("VertexColorNode").Out());
                smoke = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", profile).In("B", fade.Out()).Out())
                    .In("B", g.Node("MultiplyNode").In("A", puffs.Out()).In("B", vertexAlpha.Out("A")).Out())
                    .Out();
            }

            using (g.Group("5 · Salida transparente"))
            {
                g.Sticky("Color y alfa",
                    "Color: Lerp de Color Humo a Color Brasa con la máscara de la brasa. Alfa: humo por Opacidad Humo más la "
                    + "brasa, recortado, por Intensidad: la vista la baja de 1 a 0 después del estallido para que la estela se "
                    + "desvanezca en vez de cortarse de golpe.");
                SgNode tint = g.Node("LerpNode").In("A", smokeColor.Port).In("B", emberColor.Port).In("T", ember);
                SgNode body = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", smoke).In("B", smokeOpacity.Port).Out())
                    .In("B", ember);
                SgNode alpha = g.Node("SaturateNode")
                    .In("In", g.Node("MultiplyNode").In("A", g.Node("SaturateNode").In("In", body.Out()).Out()).In("B", intensity.Port).Out());
                g.Fragment.BaseColor(tint.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("EC-02 estela: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        private static void BuildPool(IGraphBuildContext context)
        {
            string radialMask = context.SharedSubGraph("SGS_MascaraRadial");
            string heatRamp = context.SharedSubGraph("SGS_RampaCalor");
            SgGraph g = context.ShaderGraph(PoolGraphPath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).CastShadows(false).ReceiveShadows(false)));

            SgProperty poolRadius, edgeSoftness, irregularity, heatGain;
            SgProperty noiseScale, flameSpeed, flickerSpeed;
            SgProperty growth, intensity, seed;
            using (g.Category("Superficie"))
            {
                poolRadius = g.Range("Radio Charco", "_RadioCharco", 0.77f, 0.05f, 1f);
                edgeSoftness = g.Range("Suavidad Borde", "_SuavidadBorde", 0.12f, 0.01f, 0.4f);
                irregularity = g.Range("Irregularidad", "_Irregularidad", 0.15f, 0f, 0.5f);
                heatGain = g.Range("Intensidad Calor", "_IntensidadCalor", 1.3f, 0f, 4f);
            }

            using (g.Category("Animación"))
            {
                noiseScale = g.Range("Escala Ruido", "_EscalaRuido", 6f, 1f, 20f);
                flameSpeed = g.Range("Velocidad Llamas", "_VelocidadLlamas", 0.7f, 0f, 4f);
                flickerSpeed = g.Range("Velocidad Parpadeo", "_VelocidadParpadeo", 9f, 0f, 30f);
            }

            using (g.Category("Dinámico (código)"))
            {
                growth = g.Range("Crecimiento", "_Crecimiento", 1f, 0f, 1f);
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
                seed = g.Float("Semilla", "_Semilla", 0f);
            }

            SgPort uv, mask, radius;
            using (g.Group("1 · Disco irregular que crece"))
            {
                g.Sticky("Máscara radial con Crecimiento",
                    "SGS_MascaraRadial (coordenadas polares centradas en 0,5: radio 1 en el borde del cuadro) da 1 adentro del "
                    + "radio y 0 afuera, con el borde corrido por ruido según el ángulo. El radio es Radio Charco por Crecimiento: la vista lo sube de 0 a 1 en "
                    + "0,3 s al encenderse el área y lo baja a 0 en 1 s al terminar. La Semilla cambia el desfase del borde.");
                uv = g.Node("UVNode").Set("uvChannel", "UV0").Out();
                radius = g.Node("MultiplyNode").In("A", poolRadius.Port).In("B", growth.Port).Out();
                SgNode disc = g.SubGraphNode(radialMask,
                    ("Coordenadas UV", uv),
                    ("Radio", radius),
                    ("Suavidad", edgeSoftness.Port),
                    ("Irregularidad", irregularity.Port),
                    ("Frecuencia", g.Constant(7f)),
                    ("Desfase", seed.Port));
                mask = disc.Out("Mascara");
            }

            SgPort flames;
            using (g.Group("2 · Llamas que avanzan hacia afuera"))
            {
                g.Sticky("Ruido en coordenadas polares",
                    "Polar Coordinates convierte el cuadro en (distancia al centro, ángulo). Tiling And Offset corre la distancia "
                    + "con -Time · Velocidad Llamas y Gradient Noise la lee: las manchas de fuego nacen en el centro y avanzan hacia "
                    + "el borde, en vez de deslizarse en una dirección fija como un ruido plano.");
                SgNode polar = g.Node("PolarCoordinatesNode").In("UV", uv).In("Center", new Vector4(0.5f, 0.5f, 0f, 0f))
                    .In("Radial Scale", 1f).In("Length Scale", 1f);
                SgNode scroll = g.Node("CombineNode")
                    .In("R", g.Node("MultiplyNode").In("A", g.Node("TimeNode").Out("Time")).In("B", flameSpeed.Port).Out())
                    .In("G", seed.Port);
                SgNode shifted = g.Node("TilingAndOffsetNode").In("UV", polar.Out())
                    .In("Tiling", new Vector4(2f, 5f, 0f, 0f))
                    .In("Offset", g.Node("MultiplyNode").In("A", scroll.Out("RG")).In("B", new Vector4(-1f, 1f, 0f, 0f)).Out());
                SgNode noise = g.Node("GradientNoiseNode").In("UV", shifted.Out()).In("Scale", noiseScale.Port);
                flames = g.Node("SaturateNode")
                    .In("In", g.Node("MultiplyNode").In("A", noise.Out()).In("B", 1.4f).Out())
                    .Out();
            }

            SgPort core, flicker;
            using (g.Group("3 · Núcleo y parpadeo"))
            {
                g.Sticky("Distance al centro y Sine en el tiempo",
                    "Distance(UV, 0,5) por 2 mide cuánto se aleja cada píxel del centro, en las mismas unidades que el radio "
                    + "polar: 1 - Smoothstep(0, radio, d) deja el centro del "
                    + "charco más caliente que el borde. La UV entra sólo con X e Y (Split y Combine RG): entera es un Vector4 y "
                    + "el cuadro la completa con (u, v, 0, 1), así la distancia nunca bajaba de 1 y el núcleo valía 0. "
                    + "Sine(Time · Velocidad Parpadeo + Semilla) por 0,15 más 0,85 hace latir "
                    + "todo el charco, con fase distinta en cada instancia.");
                // INT-5 (L42): Distance contra la UV entera (Vector4, w = 1 en M_Quad) daba >= 1 en todo el cuadro y el
                // núcleo no existía. Se recorta a RG antes de medir; Polar Coordinates y SGS_MascaraRadial ya la recortan.
                SgNode uvSplit = g.Node("SplitNode").In("In", uv);
                SgNode uvXY = g.Node("CombineNode").In("R", uvSplit.Out("R")).In("G", uvSplit.Out("G"));
                SgNode distance = g.Node("MultiplyNode")
                    .In("A", g.Node("DistanceNode").In("A", uvXY.Out("RG")).In("B", new Vector4(0.5f, 0.5f, 0f, 0f)).Out())
                    .In("B", 2f);
                core = g.Node("OneMinusNode")
                    .In("In", g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", radius).In("In", distance.Out()).Out())
                    .Out();
                SgNode beat = g.Node("SineNode").In("In", g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", g.Node("TimeNode").Out("Time")).In("B", flickerSpeed.Port).Out())
                    .In("B", seed.Port)
                    .Out());
                flicker = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", beat.Out()).In("B", 0.15f).Out()).In("B", 0.85f).Out();
            }

            SgPort heat;
            using (g.Group("4 · Calor y rampa"))
            {
                g.Sticky("Calor a color con SGS_RampaCalor",
                    "Calor = máscara · (llamas · 0,75 + núcleo · 0,5) · parpadeo, recortado. SGS_RampaCalor lo pasa a color de "
                    + "fuego (negro, rojo, naranja, blanco cálido) multiplicado por Intensidad Calor (1,3: sin bloom un valor alto "
                    + "se recorta a blanco): las zonas frías del ruido quedan rojas y las calientes, amarillas.");
                SgNode mix = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", flames).In("B", 0.75f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", core).In("B", 0.5f).Out());
                heat = g.Node("SaturateNode")
                    .In("In", g.Node("MultiplyNode")
                        .In("A", g.Node("MultiplyNode").In("A", mask).In("B", mix.Out()).Out())
                        .In("B", flicker)
                        .Out())
                    .Out();
            }

            using (g.Group("5 · Salida aditiva"))
            {
                g.Sticky("Color de fuego por Intensidad",
                    "Color = SGS_RampaCalor(calor, Intensidad Calor) por Intensidad; alfa = calor por Intensidad. Con mezcla "
                    + "aditiva el negro no suma nada: fuera del disco el cuadro es invisible. La vista baja Intensidad con el "
                    + "achique, así el charco se apaga a la par que se cierra.");
                SgPort ramp = g.SubGraph(heatRamp, ("Calor", heat), ("Intensidad", heatGain.Port));
                SgNode color = g.Node("MultiplyNode").In("A", ramp).In("B", intensity.Port);
                SgNode alpha = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", heat).In("B", intensity.Port).Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("EC-02 charco: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
