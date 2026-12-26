// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafos de EX-06 (Lluvia o ceniza), materiales de partículas Shuriken: <c>Shaders/PS_Lluvia.shadergraph</c> (gotas
    /// estiradas, salpicadura y bruma) y <c>Shaders/PS_Ceniza.shadergraph</c> (copos que se voltean y ascuas que titilan).
    /// URP Unlit transparentes alfa, sprite procedural sin texturas; la edad llega por custom vertex streams en
    /// <c>UV0.z</c> y el Color over Lifetime por el color de vértice. <c>_Intensidad</c> la escribe la vista.
    /// </summary>
    public sealed class Ex06_ClimaGraphs : IEffectGraphBuilder
    {
        public const string RainPath = "Shaders/PS_Lluvia.shadergraph";
        public const string AshPath = "Shaders/PS_Ceniza.shadergraph";

        public string EffectCode => "EX-06";

        public void Build(IGraphBuildContext context)
        {
            SgReport rain = BuildRain(context);
            context.Log.Info("EX-06: " + rain.AssetPath + " " + rain.Nodes + " nodos, " + rain.Groups + " grupos, " + rain.Errors + " errores.");
            SgReport ash = BuildAsh(context);
            context.Log.Info("EX-06: " + ash.AssetPath + " " + ash.Nodes + " nodos, " + ash.Groups + " grupos, " + ash.Errors + " errores.");
        }

        // ------------------------------------------------------------------ PS_Lluvia

        private static SgReport BuildRain(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(RainPath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).CastShadows(false).ReceiveShadows(false)));

            string radial = context.SharedSubGraph("SGS_MascaraRadial");
            string softDepth = context.SharedSubGraph("SGS_ProfundidadSuave");

            SgProperty tint, glintAmount, softness, mistMode, fadeDistance;
            SgProperty glintSpeed;
            SgProperty intensity;
            using (g.Category("Superficie"))
            {
                tint = g.Color("Color Lluvia", "_ColorLluvia", new Color(0.72f, 0.8f, 0.9f, 0.65f), false);
                glintAmount = g.Range("Brillo Reflejo", "_BrilloReflejo", 0.8f, 0f, 2f);
                softness = g.Range("Suavidad Borde", "_SuavidadBorde", 0.6f, 0.01f, 1f);
                mistMode = g.Range("Modo Bruma", "_ModoBruma", 0f, 0f, 1f);
                fadeDistance = g.Float("Distancia Fundido", "_DistanciaFundido", 0.4f);
            }

            using (g.Category("Animación"))
            {
                glintSpeed = g.Float("Velocidad Destello", "_VelocidadDestello", 7f);
            }

            using (g.Category("Dinámico (código)"))
            {
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
            }

            SgPort uv, age, vertexColor, vertexAlpha;
            using (g.Group("1 · Datos de la partícula"))
            {
                g.Sticky("Edad por custom vertex streams",
                    "El Renderer manda Position, Color, UV y AgePercent: UV0.xy es la UV del quad y UV0.z la edad normalizada (0 al nacer, 1 al morir). El color de vértice trae el Color over Lifetime de cada sistema (gota, salpicadura o bruma).");
                SgNode uvNode = g.Node("UVNode");
                SgNode split = g.Node("SplitNode").In("In", uvNode.Out());
                uv = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).Out("RG");
                age = split.Out("B");
                SgNode color = g.Node("VertexColorNode");
                SgNode colorSplit = g.Node("SplitNode").In("In", color.Out());
                vertexColor = color.Out();
                vertexAlpha = colorSplit.Out("A");
            }

            SgPort shape;
            using (g.Group("2 · Forma de gota o bruma"))
            {
                g.Sticky("Un disco que el billboard estira",
                    "SGS_MascaraRadial da un disco de borde suave; como el Renderer de la lluvia es Stretched Billboard, el quad ya viene alargado por la velocidad y el disco se vuelve un trazo fino. Con Modo Bruma = 1 el disco es más chico, blando e irregular: bocanada de bruma o gota de salpicadura.");
                SgNode radius = g.Node("LerpNode").In("A", 0.95f).In("B", 0.75f).In("T", mistMode.Port);
                SgNode soft = g.Node("LerpNode").In("A", softness.Port).In("B", 0.95f).In("T", mistMode.Port);
                SgNode irregular = g.Node("MultiplyNode").In("A", mistMode.Port).In("B", 0.35f);
                SgNode phase = g.Node("MultiplyNode").In("A", age).In("B", 3f);
                shape = g.SubGraph(radial,
                    ("Coordenadas UV", uv),
                    ("Radio", radius.Out()),
                    ("Suavidad", soft.Out()),
                    ("Irregularidad", irregular.Out()),
                    ("Frecuencia", g.Constant(5f)),
                    ("Desfase", phase.Out()));
            }

            SgPort glint;
            using (g.Group("3 · Destello de la gota"))
            {
                g.Sticky("Seno que hace brillar algunas gotas",
                    "Un seno de (edad por 12 + tiempo por la velocidad) pasa por un Smoothstep entre 0,6 y 1: cada gota brilla un instante en distintos momentos de su caída, como si atrapara la luz. En la bruma (Modo Bruma = 1) no hay destello.");
                SgNode ageTurn = g.Node("MultiplyNode").In("A", age).In("B", 12f);
                SgNode time = g.Node("TimeNode");
                SgNode speed = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", glintSpeed.Port);
                SgNode phase = g.Node("AddNode").In("A", ageTurn.Out()).In("B", speed.Out());
                SgNode sine = g.Node("SineNode").In("In", phase.Out());
                SgNode peak = g.Node("SmoothstepNode").In("Edge1", 0.6f).In("Edge2", 1f).In("In", sine.Out());
                SgNode notMist = g.Node("OneMinusNode").In("In", mistMode.Port);
                SgNode scaled = g.Node("MultiplyNode").In("A", peak.Out()).In("B", glintAmount.Port);
                glint = g.Node("MultiplyNode").In("A", scaled.Out()).In("B", notMist.Out()).Out();
            }

            SgPort fade;
            using (g.Group("4 · Fundido con la escena"))
            {
                g.Sticky("Partícula blanda contra el piso",
                    "SGS_ProfundidadSuave compara la profundidad de la escena con la de la partícula: donde la bruma o la salpicadura tocan el piso o la maqueta, el alfa se funde en la Distancia Fundido en vez de cortar con una línea dura.");
                fade = g.SubGraph(softDepth, ("Distancia", fadeDistance.Port));
            }

            using (g.Group("5 · Color y alfa"))
            {
                g.Sticky("Gris azulado y transparente",
                    "Color Lluvia por el color de vértice, más el destello en blanco. Alfa = forma x alfa del vértice x alfa del Color Lluvia x fundido x Intensidad: la vista baja la Intensidad durante el fundido hacia la ceniza.");
                SgNode colored = g.Node("MultiplyNode").In("A", tint.Port).In("B", vertexColor);
                SgNode bright = g.Node("AddNode").In("A", colored.Out()).In("B", glint);
                SgNode tintSplit = g.Node("SplitNode").In("In", tint.Port);
                SgNode alphaA = g.Node("MultiplyNode").In("A", shape).In("B", vertexAlpha);
                SgNode alphaB = g.Node("MultiplyNode").In("A", alphaA.Out()).In("B", tintSplit.Out("A"));
                SgNode alphaC = g.Node("MultiplyNode").In("A", alphaB.Out()).In("B", fade);
                SgNode alpha = g.Node("MultiplyNode").In("A", alphaC.Out()).In("B", intensity.Port);
                g.Fragment.BaseColor(bright.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        // ------------------------------------------------------------------ PS_Ceniza

        private static SgReport BuildAsh(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(AshPath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).CastShadows(false).ReceiveShadows(false)));

            string radial = context.SharedSubGraph("SGS_MascaraRadial");
            string heatRamp = context.SharedSubGraph("SGS_RampaCalor");
            string flicker = context.SharedSubGraph("SGS_Parpadeo");

            SgProperty dark, light, emberTint, softness, irregular, emberMode;
            SgProperty tumbleSpeed, flickerSpeed;
            SgProperty intensity;
            using (g.Category("Superficie"))
            {
                dark = g.Color("Color Ceniza", "_ColorCeniza", new Color(0.36f, 0.35f, 0.33f, 0.9f), false);
                light = g.Color("Color Ceniza Clara", "_ColorCenizaClara", new Color(0.68f, 0.66f, 0.62f, 1f), false);
                emberTint = g.Color("Color Brasa", "_ColorBrasa", new Color(1f, 0.75f, 0.45f, 1f), false);
                softness = g.Range("Suavidad Borde", "_SuavidadBorde", 0.35f, 0.01f, 1f);
                irregular = g.Range("Irregularidad", "_Irregularidad", 0.45f, 0f, 1f);
                emberMode = g.Range("Modo Brasa", "_ModoBrasa", 0f, 0f, 1f);
            }

            using (g.Category("Animación"))
            {
                tumbleSpeed = g.Float("Velocidad Volteo", "_VelocidadVolteo", 2.5f);
                flickerSpeed = g.Float("Velocidad Parpadeo", "_VelocidadParpadeo", 8f);
            }

            using (g.Category("Dinámico (código)"))
            {
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
            }

            SgPort uv, age, vertexColor, vertexAlpha;
            using (g.Group("1 · Datos de la partícula"))
            {
                g.Sticky("Edad por custom vertex streams",
                    "Igual que en PS_Lluvia: UV0.xy es la UV del quad, UV0.z la edad normalizada (AgePercent) y el color de vértice trae el color inicial al azar entre dos grises y el Color over Lifetime del sistema de ceniza.");
                SgNode uvNode = g.Node("UVNode");
                SgNode split = g.Node("SplitNode").In("In", uvNode.Out());
                uv = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).Out("RG");
                age = split.Out("B");
                SgNode color = g.Node("VertexColorNode");
                SgNode colorSplit = g.Node("SplitNode").In("In", color.Out());
                vertexColor = color.Out();
                vertexAlpha = colorSplit.Out("A");
            }

            SgPort tumbled;
            using (g.Group("2 · Volteo del copo"))
            {
                g.Sticky("Coseno que pone el copo de canto",
                    "El copo es una laminita que gira: el valor absoluto de un coseno de (tiempo por la velocidad + edad por 9) da el ancho aparente; dividir la U centrada por ese ancho (con piso 0,25 por Maximum) la angosta y la ensancha como si se diera vuelta en el aire.");
                SgNode time = g.Node("TimeNode");
                SgNode speed = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", tumbleSpeed.Port);
                SgNode ageTurn = g.Node("MultiplyNode").In("A", age).In("B", 9f);
                SgNode phase = g.Node("AddNode").In("A", speed.Out()).In("B", ageTurn.Out());
                SgNode cosine = g.Node("CosineNode").In("In", phase.Out());
                SgNode width = g.Node("AbsoluteNode").In("In", cosine.Out());
                SgNode floorWidth = g.Node("MaximumNode").In("A", width.Out()).In("B", 0.25f);
                SgNode uvSplit = g.Node("SplitNode").In("In", uv);
                SgNode centered = g.Node("SubtractNode").In("A", uvSplit.Out("R")).In("B", 0.5f);
                SgNode narrowed = g.Node("DivideNode").In("A", centered.Out()).In("B", floorWidth.Out());
                SgNode back = g.Node("AddNode").In("A", narrowed.Out()).In("B", 0.5f);
                tumbled = g.Node("CombineNode").In("R", back.Out()).In("G", uvSplit.Out("G")).Out("RG");
            }

            SgPort mask;
            using (g.Group("3 · Forma del copo"))
            {
                g.Sticky("Copo deshilachado o ascua redonda",
                    "SGS_MascaraRadial sobre la UV volteada da un copo de borde muy irregular (cada partícula con su desfase por la edad). Con Modo Brasa = 1 el disco es más chico y redondo: la ascua es un punto de luz.");
                SgNode radius = g.Node("LerpNode").In("A", 0.7f).In("B", 0.5f).In("T", emberMode.Port);
                SgNode rough = g.Node("LerpNode").In("A", irregular.Port).In("B", 0.1f).In("T", emberMode.Port);
                SgNode phase = g.Node("MultiplyNode").In("A", age).In("B", 5f);
                mask = g.SubGraph(radial,
                    ("Coordenadas UV", tumbled),
                    ("Radio", radius.Out()),
                    ("Suavidad", softness.Port),
                    ("Irregularidad", rough.Out()),
                    ("Frecuencia", g.Constant(7f)),
                    ("Desfase", phase.Out()));
            }

            SgPort ember;
            using (g.Group("4 · Ascua que titila"))
            {
                g.Sticky("Brasa que se apaga titilando",
                    "Calor = forma x (1 - edad / 2): SGS_RampaCalor lo pasa a color (amarillo en el centro, rojo en el borde, sin pasar de 1,4) y SGS_Parpadeo, con la edad como semilla para que cada ascua titile a destiempo, lo modula. Sólo se ve con Modo Brasa = 1.");
                SgNode halfAge = g.Node("MultiplyNode").In("A", age).In("B", 0.5f);
                SgNode youth = g.Node("OneMinusNode").In("In", halfAge.Out());
                SgNode heat = g.Node("MultiplyNode").In("A", mask).In("B", youth.Out());
                SgPort ramp = g.SubGraph(heatRamp, ("Calor", heat.Out()), ("Intensidad", g.Constant(1.4f)));
                SgNode seed = g.Node("MultiplyNode").In("A", age).In("B", 17f);
                SgPort flick = g.SubGraph(flicker,
                    ("Velocidad", flickerSpeed.Port), ("Semilla", seed.Out()), ("Intensidad", g.Constant(0.7f)));
                SgNode tinted = g.Node("MultiplyNode").In("A", ramp).In("B", emberTint.Port);
                ember = g.Node("MultiplyNode").In("A", tinted.Out()).In("B", flick).Out();
            }

            using (g.Group("5 · Color y alfa"))
            {
                g.Sticky("Gris que se aclara o brasa",
                    "La ceniza va del Color Ceniza al claro con la edad, por el color de vértice; Modo Brasa la reemplaza por el color de la ascua. Alfa = forma x alfa del vértice x opacidad del gris (1 en la brasa) x Intensidad, que la vista baja al fundir.");
                SgNode toned = g.Node("LerpNode").In("A", dark.Port).In("B", light.Port).In("T", age);
                SgNode colored = g.Node("MultiplyNode").In("A", toned.Out()).In("B", vertexColor);
                SgNode final = g.Node("LerpNode").In("A", colored.Out()).In("B", ember).In("T", emberMode.Port);
                SgNode darkSplit = g.Node("SplitNode").In("In", dark.Port);
                SgNode opacity = g.Node("LerpNode").In("A", darkSplit.Out("A")).In("B", 1f).In("T", emberMode.Port);
                SgNode alphaA = g.Node("MultiplyNode").In("A", mask).In("B", vertexAlpha);
                SgNode alphaB = g.Node("MultiplyNode").In("A", alphaA.Out()).In("B", opacity.Out());
                SgNode alpha = g.Node("MultiplyNode").In("A", alphaB.Out()).In("B", intensity.Port);
                g.Fragment.BaseColor(final.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }
    }
}
