// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EX-04 · Shader de la trazadora: URP Unlit, transparente aditivo, dos caras, sin sombras. Pensado para la malla
    /// <c>M_Trazadora</c> (dos cuadros cruzados, UV0.x a lo largo: 0 en la cola y 1 en la cabeza). Checks del seed:
    /// D sí (Largo, Intensidad y Semilla los escribe la vista), V no, T no, X no, subgraphs no: el grafo usa sólo nodos
    /// de cursada (UV, Split, Subtract, Multiply, Smoothstep, One Minus, Power, Clamp, Divide, Time, Simple Noise,
    /// Combine, Lerp, Add, Saturate).
    /// </summary>
    public sealed class Ex04_TrazadorasGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/EX-04_Trazadora.shadergraph";

        public string EffectCode => "EX-04";

        public void Build(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(GraphPath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).TwoSided(true).CastShadows(false).ReceiveShadows(false)));

            SgProperty color, headColor, coreWidth, haloGain;
            SgProperty tailFalloff, flickerSpeed, headLength;
            SgProperty length, intensity, seed;
            using (g.Category("Superficie"))
            {
                color = g.Color("Color Trazadora", "_ColorTrazadora", new Color(4f, 1.5f, 0.3f, 1f), true);
                headColor = g.Color("Color Cabeza", "_ColorCabeza", new Color(6f, 5f, 3.5f, 1f), true);
                coreWidth = g.Range("Ancho Nucleo", "_AnchoNucleo", 0.35f, 0.05f, 1f);
                haloGain = g.Range("Brillo Halo", "_BrilloHalo", 0.35f, 0f, 1f);
            }

            using (g.Category("Animación"))
            {
                tailFalloff = g.Range("Caida Cola", "_CaidaCola", 2.5f, 0.5f, 8f);
                flickerSpeed = g.Range("Velocidad Parpadeo", "_VelocidadParpadeo", 25f, 0f, 80f);
                headLength = g.Range("Largo Cabeza", "_LargoCabeza", 0.3f, 0.05f, 1f);
            }

            using (g.Category("Dinámico (código)"))
            {
                length = g.Float("Largo", "_Largo", 1f);
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
                seed = g.Float("Semilla", "_Semilla", 0f);
            }

            SgPort along, across;
            using (g.Group("1 · Coordenadas del trazo"))
            {
                g.Sticky("A lo largo y a lo ancho",
                    "La malla M_Trazadora trae UV0.x a lo largo del trazo (0 en la cola, 1 en la cabeza) y UV0.y a lo ancho de "
                    + "cada cuadro cruzado. Se separan con Split para que los grupos siguientes armen el perfil en cada eje.");
                SgNode split = g.Node("SplitNode").In("In", g.Node("UVNode").Set("uvChannel", "UV0").Out());
                along = split.Out("R");
                across = split.Out("G");
            }

            SgPort widthMask;
            using (g.Group("2 · Núcleo a lo ancho"))
            {
                g.Sticky("Núcleo fino con halo",
                    "Distancia al eje al cuadrado: (v - 0,5)² · 4 vale 0 en el centro y 1 en el borde. El núcleo es "
                    + "1 - Smoothstep(0, Ancho Nucleo, d) y el halo (1 - d)³ por Brillo Halo; la suma recortada da un trazo "
                    + "con centro duro y borde suave, sin usar valor absoluto ni trigonometría.");
                SgNode centered = g.Node("SubtractNode").In("A", across).In("B", 0.5f);
                SgNode squared = g.Node("MultiplyNode").In("A", centered.Out()).In("B", centered.Out());
                SgNode lateral = g.Node("MultiplyNode").In("A", squared.Out()).In("B", 4f);
                SgNode core = g.Node("OneMinusNode").In("In",
                    g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", coreWidth.Port).In("In", lateral.Out()).Out());
                // INT-5: Saturate antes del Power (1 - d ya va de 0 a 1): sin él, el build avisa "pow(f, e) will not work for negative f".
                SgNode haloBase = g.Node("SaturateNode").In("In", g.Node("OneMinusNode").In("In", lateral.Out()).Out());
                SgNode halo = g.Node("MultiplyNode")
                    .In("A", g.Node("PowerNode").In("A", haloBase.Out()).In("B", 3f).Out())
                    .In("B", haloGain.Port);
                widthMask = g.Node("SaturateNode").In("In", g.Node("AddNode").In("A", core.Out()).In("B", halo.Out()).Out()).Out();
            }

            SgPort headMask, profile;
            using (g.Group("3 · Cola que se apaga y cabeza"))
            {
                g.Sticky("Cola Power y cabeza de largo fijo",
                    "La cola se apaga con Power(u, Caida Cola). La cabeza es un Smoothstep en el último tramo del trazo: su "
                    + "fracción es Largo Cabeza / Largo, así mide siempre lo mismo en metros aunque la vista estire la malla "
                    + "en Z con el largo recorrido (Largo lo escribe la vista por MaterialPropertyBlock).");
                SgNode tail = g.Node("PowerNode").In("A", g.Node("SaturateNode").In("In", along).Out()).In("B", tailFalloff.Port);   // INT-5: sin aviso de pow
                SgNode safeLength = g.Node("ClampNode").In("In", length.Port).In("Min", 0.01f).In("Max", 1000f);
                SgNode headFraction = g.Node("SaturateNode").In("In",
                    g.Node("DivideNode").In("A", headLength.Port).In("B", safeLength.Out()).Out());
                SgNode headStart = g.Node("OneMinusNode").In("In", headFraction.Out());
                SgNode head = g.Node("SmoothstepNode").In("Edge1", headStart.Out()).In("Edge2", 1f).In("In", along);
                headMask = head.Out();
                profile = g.Node("SaturateNode").In("In", g.Node("AddNode").In("A", tail.Out()).In("B", headMask).Out()).Out();
            }

            SgPort flicker;
            using (g.Group("4 · Parpadeo que avanza"))
            {
                g.Sticky("Ruido que corre por el trazo",
                    "Simple Noise sobre la posición en metros a lo largo (u · Largo) menos el tiempo por Velocidad Parpadeo, "
                    + "más la Semilla de cada trazo: el brillo titila y las manchas viajan hacia la cola. Lerp entre 0,6 y 1 "
                    + "para que nunca se apague del todo.");
                SgNode meters = g.Node("MultiplyNode").In("A", along).In("B", length.Port);
                SgNode scroll = g.Node("MultiplyNode").In("A", g.Node("TimeNode").Out("Time")).In("B", flickerSpeed.Port);
                SgNode coordinate = g.Node("AddNode")
                    .In("A", g.Node("SubtractNode").In("A", meters.Out()).In("B", scroll.Out()).Out())
                    .In("B", seed.Port);
                SgNode noiseUv = g.Node("CombineNode").In("R", coordinate.Out()).In("G", seed.Port);
                SgNode noise = g.Node("NoiseNode").In("UV", noiseUv.Out("RG")).In("Scale", 6f);
                flicker = g.Node("LerpNode").In("A", 0.6f).In("B", 1f).In("T", noise.Out()).Out();
            }

            using (g.Group("5 · Salida aditiva"))
            {
                g.Sticky("Color HDR y alfa",
                    "Color: Lerp de Color Trazadora a Color Cabeza con la máscara de la cabeza (HDR, para que el bloom la "
                    + "abra). Alfa: núcleo por perfil por parpadeo por Intensidad, recortado; con mezcla aditiva el alfa "
                    + "decide cuánto suma cada píxel. Intensidad 0 (la vista al recoger la cola) borra el trazo.");
                SgNode tint = g.Node("LerpNode").In("A", color.Port).In("B", headColor.Port).In("T", headMask);
                SgNode shape = g.Node("MultiplyNode").In("A", widthMask).In("B", profile);
                SgNode gain = g.Node("MultiplyNode").In("A", flicker).In("B", intensity.Port);
                SgNode alpha = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", shape.Out()).In("B", gain.Out()).Out());
                g.Fragment.BaseColor(tint.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("EX-04: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
