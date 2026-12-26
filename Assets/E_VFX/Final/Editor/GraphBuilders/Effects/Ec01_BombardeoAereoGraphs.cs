// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// El único grafo propio de EC-01: <c>Shaders/EC-01_MarcadorPiso.shadergraph</c>, la marca de peligro que aparece en
    /// el piso donde va a caer cada proyectil (Unlit transparente sobre un quad horizontal). Un borde punteado fijo, un
    /// anillo que se cierra hacia el centro con <c>_Progreso</c> (0 al silbido, 1 en el impacto), un relleno de la zona
    /// barrida, un pulso que se acelera y un fundido por profundidad donde la marca corta otra geometría. Sin subgraphs
    /// (el seed lo declara "No"): lo resuelven nodos sueltos. Los efectos compuestos conservan sus propios grafos.
    /// </summary>
    public sealed class Ec01_BombardeoAereoGraphs : IEffectGraphBuilder
    {
        public const string MarkerPath = "Shaders/EC-01_MarcadorPiso.shadergraph";

        public string EffectCode => "EC-01";

        public void Build(IGraphBuildContext context)
        {
            SgReport report = BuildMarker(context);
            string line = "EC-01: " + report.AssetPath + " · " + report.Nodes + " nodos, " + report.Groups + " grupos, "
                + report.Errors + " errores.";
            if (report.Errors > 0)
            {
                context.Log.Error(line + " " + string.Join(" | ", report.ErrorMessages));
            }
            else
            {
                context.Log.Info(line);
            }
        }

        private static SgReport BuildMarker(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(MarkerPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false).ReceiveShadows(false)));

            SgProperty progress, opacity, color, segments, thickness, pulseSpeed, fadeDistance;
            using (g.Category("Dinámico (código)"))
            {
                progress = g.Range("Progreso", "_Progreso", 0f, 0f, 1f);
                opacity = g.Range("Opacidad", "_Opacidad", 1f, 0f, 1f);
                color = g.Color("Color Marca", "_ColorMarca", new Color(1f, 0.38f, 0.08f, 1f), false);
            }

            using (g.Category("Forma"))
            {
                segments = g.Float("Segmentos Borde", "_SegmentosBorde", 16f);
                thickness = g.Range("Grosor Anillo", "_GrosorAnillo", 0.06f, 0.01f, 0.3f);
            }

            using (g.Category("Animación"))
            {
                pulseSpeed = g.Float("Velocidad Pulso", "_VelocidadPulso", 7f);
            }

            using (g.Category("Profundidad"))
            {
                fadeDistance = g.Float("Distancia Fundido", "_DistanciaFundido", 0.05f);
            }

            SgPort radius, angle;
            using (g.Group("1 · Coordenadas de la marca"))
            {
                g.Sticky("Radio y ángulo",
                    "Radio = Length(UV - 0,5) x 2: 0 en el centro y 1 en el borde del quad (resta de vectores y largo, nada de "
                    + "subgraph). Polar Coordinates no se vio en cursada: su segundo canal es el ángulo alrededor del centro (-0,5..0,5), "
                    + "que sirve para recortar el borde en segmentos.");
                SgNode uv = g.Node("UVNode");
                SgNode uvSplit = g.Node("SplitNode").In("In", uv.Out());
                SgNode uv2 = g.Node("CombineNode").In("R", uvSplit.Out("R")).In("G", uvSplit.Out("G"));
                SgNode centered = g.Node("SubtractNode").In("A", uv2.Out("RG")).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                SgNode length = g.Node("LengthNode").In("In", centered.Out());
                radius = g.Node("MultiplyNode").In("A", length.Out()).In("B", 2f).Out();
                SgNode polar = g.Node("PolarCoordinatesNode").In("UV", uv.Out());
                angle = g.Node("SplitNode").In("In", polar.Out()).Out("G");
            }

            SgPort border;
            using (g.Group("2 · Borde punteado"))
            {
                g.Sticky("Límite del daño",
                    "Una banda fina entre 0,86 y 1 del radio marca hasta dónde llega la explosión. Fraction del ángulo por la cantidad "
                    + "de segmentos (más un corrimiento con el progreso) y Step a 0,5 la cortan en guiones que giran despacio.");
                SgNode inner = g.Node("SmoothstepNode").In("Edge1", 0.86f).In("Edge2", 0.92f).In("In", radius);
                SgNode outer = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.96f).In("Edge2", 1f).In("In", radius).Out());
                SgNode band = g.Node("MultiplyNode").In("A", inner.Out()).In("B", outer.Out());
                SgNode turns = g.Node("MultiplyNode").In("A", angle).In("B", segments.Port);
                SgNode drift = g.Node("AddNode").In("A", turns.Out()).In("B", g.Node("MultiplyNode").In("A", progress.Port).In("B", 0.5f).Out());
                SgNode dashes = g.Node("StepNode").In("Edge", 0.5f).In("In", g.Node("FractionNode").In("In", drift.Out()).Out());
                SgNode dashed = g.Node("LerpNode").In("A", 0.35f).In("B", 1f).In("T", dashes.Out());
                border = g.Node("MultiplyNode").In("A", band.Out()).In("B", dashed.Out()).Out();
            }

            SgPort closing, zone, pip;
            using (g.Group("3 · Anillo que se cierra"))
            {
                g.Sticky("Cuenta regresiva",
                    "El anillo está en el radio (1 - Progreso) x 0,92: nace en el borde al silbido y llega al centro en el impacto. "
                    + "Absolute de la diferencia de radios y Smoothstep con el grosor lo dibujan; la zona que ya barrió se rellena "
                    + "suave y un punto fijo marca el centro.");
                SgNode target = g.Node("MultiplyNode").In("A", g.Node("OneMinusNode").In("In", progress.Port).Out()).In("B", 0.92f);
                SgNode gap = g.Node("AbsoluteNode").In("In", g.Node("SubtractNode").In("A", radius).In("B", target.Out()).Out());
                closing = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", thickness.Port).In("In", gap.Out()).Out()).Out();
                SgNode swept = g.Node("SmoothstepNode").In("Edge1", target.Out()).In("Edge2", g.Node("AddNode").In("A", target.Out()).In("B", 0.03f).Out()).In("In", radius);
                SgNode insideBorder = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.9f).In("Edge2", 0.95f).In("In", radius).Out());
                zone = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", swept.Out()).In("B", insideBorder.Out()).Out()).In("B", 0.18f).Out();
                pip = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.04f).In("Edge2", 0.07f).In("In", radius).Out()).Out();
            }

            SgPort pulse;
            using (g.Group("4 · Pulso que se acelera"))
            {
                g.Sticky("Urgencia",
                    "Sine no se vio en cursada: el seno del tiempo por la velocidad del pulso, que se triplica a medida que el progreso "
                    + "llega a 1, se lleva a 0..1 y se mezcla entre 0,55 y 1. Cuanto más cerca del impacto, más rápido parpadea.");
                SgNode speedUp = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", progress.Port).In("B", 2f).Out()).In("B", 1f);
                SgNode rate = g.Node("MultiplyNode").In("A", pulseSpeed.Port).In("B", speedUp.Out());
                SgNode phase = g.Node("MultiplyNode").In("A", g.Node("TimeNode").Out("Time")).In("B", rate.Out());
                SgNode sine = g.Node("SineNode").In("In", phase.Out());
                SgNode wave01 = g.Node("MultiplyNode").In("A", g.Node("AddNode").In("A", sine.Out()).In("B", 1f).Out()).In("B", 0.5f);
                pulse = g.Node("LerpNode").In("A", 0.55f).In("B", 1f).In("T", wave01.Out()).Out();
            }

            SgPort depthFade;
            using (g.Group("5 · Fundido por profundidad"))
            {
                g.Sticky("Corte suave con la geometría",
                    "Scene Depth (Eye) menos la profundidad del propio fragmento (Screen Position Raw, canal A), dividido por la "
                    + "distancia de fundido y saturado: donde la marca corta un muro, un cráter o un arbusto se desvanece en vez de "
                    + "dibujar un borde duro. Sobre el piso abierto vale 1.");
                SgNode screen = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default");
                SgNode scene = g.Node("SceneDepthNode").Set("depthSamplingMode", "Eye").In("UV", screen.Out());
                SgNode raw = g.Node("ScreenPositionNode").Set("screenSpaceType", "Raw");
                SgNode own = g.Node("SplitNode").In("In", raw.Out());
                SgNode difference = g.Node("SubtractNode").In("A", scene.Out()).In("B", own.Out("A"));
                SgNode safeDistance = g.Node("MaximumNode").In("A", fadeDistance.Port).In("B", 0.001f);
                depthFade = g.Node("SaturateNode").In("In", g.Node("DivideNode").In("A", difference.Out()).In("B", safeDistance.Out()).Out()).Out();
            }

            using (g.Group("6 · Salida"))
            {
                g.Sticky("Color y alfa",
                    "Alfa = saturate((borde + anillo + zona + centro) x pulso) x Opacidad (la vista la baja al retirar la marca) x "
                    + "fundido x (radio menor que 1). Color de la marca (en rango: sin bloom) aclarado sobre el anillo para que el anillo se destaque.");
                SgNode shapes = g.Node("AddNode").In("A", g.Node("AddNode").In("A", border).In("B", closing).Out())
                    .In("B", g.Node("AddNode").In("A", zone).In("B", pip).Out());
                SgNode pulsed = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", shapes.Out()).In("B", pulse).Out());
                SgNode inside = g.Node("OneMinusNode").In("In", g.Node("StepNode").In("Edge", 1f).In("In", radius).Out());
                SgNode faded = g.Node("MultiplyNode").In("A", pulsed.Out()).In("B", opacity.Port);
                SgNode clipped = g.Node("MultiplyNode").In("A", g.Node("MultiplyNode").In("A", faded.Out()).In("B", depthFade).Out()).In("B", inside.Out());
                SgNode glow = g.Node("AddNode").In("A", 1f).In("B", g.Node("MultiplyNode").In("A", closing).In("B", 0.6f).Out());
                SgNode tint = g.Node("MultiplyNode").In("A", color.Port).In("B", glow.Out());
                g.Fragment.BaseColor(tint.Out());
                g.Fragment.Alpha(clipped.Out());
            }

            return g.Save();
        }
    }
}
