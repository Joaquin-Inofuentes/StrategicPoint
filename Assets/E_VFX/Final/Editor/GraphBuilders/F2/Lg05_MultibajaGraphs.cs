// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-05 · Multibaja (ficha 34, plan2 anexo D): <c>VFXGraphs/LG-05_EstelaMultibaja.vfx</c> (método de cursada: VFX
    /// Graph) con salida <c>Shaders/LG-05_Estela.shadergraph</c> (Unlit aditivo, Support VFX Graph). Tres sistemas en
    /// mundo: la estela (partículas que suelta la cabeza mientras vuela), el núcleo (brillo en la punta) y el estallido al
    /// llegar al contador. Los nombres de propiedades y eventos son las constantes de <see cref="Lg05MultibajaView"/>.
    /// <para>
    /// Diferencia con la ficha (ver INFORME de WP-21): el DSL de grafos no tiene tiras de partículas (strips) ni eventos de
    /// GPU. La estela es una cola de partículas en mundo soltadas desde la cabeza (se ve como una tira que se afina) y el
    /// estallido lo dispara la vista con el evento <c>Estallar</c> en el cuadro en que la cabeza llega (medido, no estimado).
    /// La atracción hacia el destino (resta, normalizar, fuerza creciente) la integra <see cref="Lg05MultibajaPlan"/>.
    /// </para>
    /// </summary>
    public sealed class Lg05_MultibajaGraphs : IEffectGraphBuilder
    {
        public const string ShaderRelative = "Shaders/LG-05_Estela.shadergraph";
        public const string VfxRelative = "VFXGraphs/LG-05_EstelaMultibaja.vfx";
        public const string ShaderAssetPath = "Assets/E_VFX/Final/" + ShaderRelative;

        /// <summary>Sistemas en mundo: límites manuales que cubren el nivel (con automáticos el render los descarta, INT-3).</summary>
        private static readonly Vector3 WorldBoundsCenter = Vector3.zero;
        private static readonly Vector3 WorldBoundsSize = new Vector3(6000f, 1200f, 6000f);

        public string EffectCode => "LG-05";

        public void Build(IGraphBuildContext context)
        {
            SgReport shader = BuildShader(context);
            context.Log.Info("LG-05: " + ShaderRelative + " " + shader.Nodes + " nodos, " + shader.Groups + " grupos, " + shader.Errors + " errores.");
            VfxReport vfx = BuildVfx(context);
            context.Log.Info("LG-05: " + VfxRelative + " " + vfx.Systems + " sistemas, " + vfx.Groups + " grupos, " + vfx.Errors + " errores.");
        }

        private static SgReport BuildShader(IGraphBuildContext context)
        {
            string polar = context.SharedSubGraph(F2SubGraphs.Polar);
            SgGraph g = context.ShaderGraph(ShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).TwoSided(true).SupportVfxGraph(true).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty tinte;
            using (g.Category("Dinámico (código)"))
            {
                tinte = g.Color("Color Particula", "_ColorParticula", new Color(2.4f, 0.25f, 0.12f, 1f), true);
            }

            SgProperty brillo, dureza, nucleo;
            using (g.Category("Forma"))
            {
                brillo = g.Range("Brillo", "_Brillo", 1.5f, 0f, 6f);
                dureza = g.Range("Dureza", "_Dureza", 2.2f, 0.5f, 8f);
                nucleo = g.Range("Nucleo Blanco", "_NucleoBlanco", 0.35f, 0f, 1f);
            }

            SgPort radio;
            using (g.Group("1 · Radio desde el centro"))
            {
                g.Sticky("Punto de luz sin textura",
                    "SGS_Polar (forja F2) convierte la UV del quad en radio: 0 en el centro y 1 en el círculo inscripto. No hace "
                    + "falta ninguna textura de partícula: la forma sale del radio, igual que en los marcadores de LG-01.");
                SgNode p = g.SubGraphNode(polar, ("Coordenadas UV", g.Node("UVNode").Out()));
                radio = p.Out("Radio");
            }

            using (g.Group("2 · Brillo y núcleo"))
            {
                g.Sticky("Caída de luz y centro blanco",
                    "Brillo = Saturate(1 - radio)^Dureza: la luz cae suave hacia el borde. El centro se lleva al blanco con "
                    + "Nucleo Blanco (Lerp del color hacia (1,1,1) por el cubo del brillo) para que la estela parezca caliente. "
                    + "Aditivo: el alfa es el brillo x el alfa del color.");
                SgPort caida = o.Pow(o.Saturate(o.OneMinus(radio)), dureza.Port);
                SgPort blanco = o.Mul(o.Mul(o.Mul(caida, caida), caida), nucleo.Port);
                SgPort colorBase = o.Lerp(tinte.Port, g.Constant(new Vector4(1f, 1f, 1f, 1f)), blanco);
                SgPort rgb = o.Mul(o.Mul(colorBase, caida), brillo.Port);
                SgNode split = o.Split(tinte.Port);
                SgPort alfa = o.Mul(caida, split.Out("A"));
                g.Fragment.BaseColor(rgb);
                g.Fragment.Alpha(alfa);
            }

            return g.Save();
        }

        private static VfxReport BuildVfx(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(VfxRelative);

            VfxProperty head = g.Exposed(Lg05MultibajaView.HeadPositionProperty, VfxType.Vector3, Vector3.zero,
                "Posicion de la cabeza de la estela en mundo: la escribe la vista en cada cuadro (atracción hacia el contador).");
            VfxProperty burstPosition = g.Exposed(Lg05MultibajaView.BurstPositionProperty, VfxType.Vector3, Vector3.zero,
                "Punto del estallido (el contador, en mundo) al llegar la estela.");
            VfxProperty trailColor = g.Exposed(Lg05MultibajaView.TrailColorProperty, VfxType.Color, new Color(2.4f, 0.25f, 0.12f, 1f),
                "Color de la estela (rojo de baja, HDR).");
            VfxProperty burstColor = g.Exposed(Lg05MultibajaView.BurstColorProperty, VfxType.Color, new Color(3f, 1.5f, 0.4f, 1f),
                "Color de las chispas del estallido (HDR).");
            VfxProperty trailRate = g.Exposed(Lg05MultibajaView.TrailRateProperty, VfxType.Float, 0f,
                "Partículas de estela por segundo: la vista la pone en su valor mientras la cabeza vuela y en 0 al llegar.");
            VfxProperty coreRate = g.Exposed(Lg05MultibajaView.CoreRateProperty, VfxType.Float, 0f,
                "Partículas del brillo de la punta por segundo (0 = apagado; la vista lo prende con la estela).");
            VfxProperty trailSeconds = g.Exposed(Lg05MultibajaView.TrailSecondsProperty, VfxType.Float, 0.28f,
                "Largo de la estela en segundos (vida de cada partícula).");
            VfxProperty burstCount = g.Exposed(Lg05MultibajaView.BurstCountProperty, VfxType.Float, 28f,
                "Chispas del estallido al llegar.");

            VfxEvent burst = g.Event(Lg05MultibajaView.BurstEvent);

            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.35f, 0.75f), new Keyframe(1f, 0f));
            var pop = new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(0.15f, 1.2f), new Keyframe(1f, 0f));

            VfxSystem trail = g.System("Estela", 384, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnRate(trailRate)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", head), ("arcSphere.sphere.radius", 0.03f))
                .InitRandom("velocity", new Vector3(-0.25f, -0.25f, -0.25f), new Vector3(0.25f, 0.25f, 0.25f))
                .InitSet("lifetime", trailSeconds)
                .InitRandom("size", 0.06f, 0.1f)
                .Update("Drag", ("dragCoefficient", 2.5f))
                .OutputQuad(ShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", trailColor)
                    .Set("_Brillo", 1.4f)
                    .Set("_Dureza", 2.2f)
                    .Set("_NucleoBlanco", 0.25f)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(shrink))));

            VfxSystem core = g.System("Nucleo", 64, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnRate(coreRate)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", head), ("arcSphere.sphere.radius", 0.005f))
                .InitSet("velocity", Vector3.zero)
                .InitSet("lifetime", 0.06f)
                .InitRandom("size", 0.2f, 0.26f)
                .OutputQuad(ShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", trailColor)
                    .Set("_Brillo", 2.2f)
                    .Set("_Dureza", 3f)
                    .Set("_NucleoBlanco", 0.7f));

            VfxSystem sparks = g.System("Estallido", 96, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnBurst(burstCount, burst)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", burstPosition), ("arcSphere.sphere.radius", 0.02f))
                .InitRandom("velocity", new Vector3(-2.2f, -2.2f, -2.2f), new Vector3(2.2f, 2.2f, 2.2f))
                .InitRandom("lifetime", 0.25f, 0.5f)
                .InitRandom("size", 0.025f, 0.05f)
                .InitSet("scale", new Vector3(1f, 3f, 1f))
                .Update("Drag", ("dragCoefficient", 4f))
                .OutputQuad(ShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", burstColor)
                    .Set("_Brillo", 2f)
                    .Set("_Dureza", 1.6f)
                    .Set("_NucleoBlanco", 0.5f)
                    .Block("Orient", ("@mode", "AlongVelocity"))
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(pop))));

            g.Group("1 · Estela", trail);
            g.Group("2 · Nucleo", core);
            g.Group("3 · Estallido", sparks);
            g.Sticky("Estela que sigue a la cabeza",
                "Emisión continua (TasaEstela por segundo, la prende y la apaga la vista) en PosicionCabeza, que la vista mueve en "
                + "cada cuadro hacia el contador con una fuerza de atracción (normalizar(destino - posición) x fuerza creciente). "
                + "Las partículas quedan en mundo donde nacieron y se achican con la vida (LargoEstela): detrás de la cabeza se "
                + "dibuja la estela. Al llegar, TasaEstela vuelve a 0.", trail);
            g.Sticky("Brillo en la punta",
                "Con TasaNucleo, un sistema de partículas grandes y muy cortas (0,06 s) en la cabeza: es la luz que "
                + "encabeza la estela. El shader LG-05_Estela lleva el centro al blanco (Nucleo Blanco) para que se lea caliente.", core);
            g.Sticky("Estallido al llegar",
                "Estallar (lo manda la vista en el cuadro en que la cabeza llega; el DSL no tiene eventos de GPU) suelta "
                + "CantidadEstallido chispas en PosicionEstallido, estiradas a lo largo de la velocidad, con freno fuerte: un "
                + "chispazo corto junto al contador, fuera del centro de la pantalla.", sparks);

            return g.Save();
        }
    }
}
