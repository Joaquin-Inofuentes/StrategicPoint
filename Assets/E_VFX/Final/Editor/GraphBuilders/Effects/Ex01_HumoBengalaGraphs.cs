// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafos de EX-01 (seed: <c>VFXGraphs/EX-01_HumoBengala.vfx</c> con salidas <c>VFX_Humo</c> y <c>VFX_Chispa</c>). El
    /// resplandor de la base usa un Shader Graph propio, <c>Shaders/EX-01_Resplandor.shadergraph</c> (llama con Length,
    /// Normalize y Dot Product: las operaciones vectoriales de la ficha; los compartidos no tienen). Los nombres de
    /// propiedades y del evento son las constantes de <see cref="SignalSmokeEmitterView"/>.
    /// </summary>
    public sealed class Ex01_HumoBengalaGraphs : IEffectGraphBuilder
    {
        public const string GlowShaderRelative = "Shaders/EX-01_Resplandor.shadergraph";
        public const string VfxRelative = "VFXGraphs/EX-01_HumoBengala.vfx";
        public const string GlowShaderAssetPath = "Assets/E_VFX/Final/" + GlowShaderRelative;

        /// <summary>Capacidades: el humo vive hasta 7 s a 30/s (densidad hasta 2), las chispas 0,5 s a 60/s.</summary>
        public const int SmokeCapacity = 512;
        public const int SparkCapacity = 64;
        public const int GlowCapacity = 2;

        public string EffectCode => "EX-01";

        public void Build(IGraphBuildContext context)
        {
            SgReport glow = BuildGlowShader(context);
            context.Log.Info("EX-01: " + GlowShaderRelative + " " + glow.Nodes + " nodos, " + glow.Groups + " grupos, " + glow.Errors + " errores.");
            VfxReport vfx = BuildVfx(context);
            context.Log.Info("EX-01: " + VfxRelative + " " + vfx.Systems + " sistemas, " + vfx.Groups + " grupos, " + vfx.Errors + " errores.");
        }

        /// <summary>Resplandor: Unlit transparente aditivo con Support VFX Graph; una llamita alargada hacia arriba.</summary>
        private static SgReport BuildGlowShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(GlowShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true).CastShadows(false)));

            SgProperty tint;
            SgProperty intensity;
            SgProperty stretch;
            using (g.Category("Dinámico (código)"))
            {
                tint = g.Color("Color Particula", "_ColorParticula", new Color(1f, 0.6f, 0.55f, 1f), true);
                intensity = g.Range("Intensidad Brillo", "_IntensidadBrillo", 1f, 0f, 2f);
            }

            using (g.Category("Forma"))
            {
                stretch = g.Range("Estiramiento", "_Estiramiento", 0.55f, 0f, 1f);
            }

            SgNode centered;
            SgNode direction;
            using (g.Group("1 · Dirección del píxel"))
            {
                g.Sticky("Coordenadas centradas",
                    "UV del quad centradas de -1 a 1 y su dirección con Normalize (se le suma un z chiquito para que el centro no "
                    + "divida por cero): con eso la llama puede ser más larga hacia arriba que hacia los costados.");
                SgNode shifted = g.Node("SubtractNode").In("A", g.Node("UVNode").Out()).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                centered = g.Node("MultiplyNode").In("A", shifted.Out()).In("B", new Vector4(2f, 2f, 0f, 0f));
                SgNode split = g.Node("SplitNode").In("In", centered.Out());
                SgNode withZ = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", 0.0001f);
                direction = g.Node("NormalizeNode").In("In", withZ.Out("RGB"));
            }

            SgPort flame;
            using (g.Group("2 · Llama alargada"))
            {
                g.Sticky("Más alta que ancha",
                    "Dot Product de la dirección con el eje Y da 1 arriba y -1 abajo; el radio de la llama crece hacia arriba según "
                    + "Estiramiento, y (1 - Length / radio) al cuadrado dibuja el núcleo brillante de la bengala sin texturas.");
                SgNode up = g.Node("DotProductNode").In("A", direction.Out()).In("B", new Vector4(0f, 1f, 0f, 0f));
                SgNode upOnly = g.Node("SaturateNode").In("In", up.Out());
                SgNode radius = g.Node("AddNode").In("A", 0.45f).In("B", g.Node("MultiplyNode").In("A", upOnly.Out()).In("B", stretch.Port).Out());
                SgNode distance = g.Node("LengthNode").In("In", centered.Out());
                SgNode ratio = g.Node("DivideNode").In("A", distance.Out()).In("B", radius.Out());
                SgNode inside = g.Node("OneMinusNode").In("In", g.Node("SaturateNode").In("In", ratio.Out()).Out());
                flame = g.Node("MultiplyNode").In("A", inside.Out()).In("B", inside.Out()).Out();
            }

            using (g.Group("3 · Color y parpadeo"))
            {
                g.Sticky("Brillo que tiembla",
                    "El núcleo por la Intensidad Brillo (la vista la hace parpadear con el reloj del ámbito) tiñe el color de la "
                    + "partícula, y el centro se acerca al blanco; el alfa es la misma forma saturada porque la mezcla es aditiva.");
                SgNode energy = g.Node("MultiplyNode").In("A", flame).In("B", intensity.Port);
                SgNode core = g.Node("MultiplyNode").In("A", g.Node("PowerNode").In("A", flame).In("B", 3f).Out()).In("B", new Vector4(0.5f, 0.5f, 0.5f, 0f));
                SgNode colored = g.Node("MultiplyNode").In("A", tint.Port).In("B", energy.Out());
                SgNode color = g.Node("AddNode").In("A", colored.Out()).In("B", core.Out());
                SgNode alpha = g.Node("SaturateNode").In("In", energy.Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        private static VfxReport BuildVfx(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(VfxRelative);

            VfxProperty smokeColor = g.Exposed(SignalSmokeEmitterView.SmokeColorProperty, VfxType.Color, new Color(0.88f, 0.12f, 0.1f, 0.9f),
                "Color Humo de la bengala (lo elige la vista con la tabla SignalColor -> color).");
            VfxProperty density = g.Exposed(SignalSmokeEmitterView.DensityProperty, VfxType.Float, 0f,
                "Densidad: partículas de humo por segundo (30 x densidad mientras está encendida, 0 apagada).");
            VfxProperty sparkRate = g.Exposed(SignalSmokeEmitterView.SparkRateProperty, VfxType.Float, 0f, "Chispas por segundo en la base (60 encendida).");
            VfxProperty sparkColor = g.Exposed(SignalSmokeEmitterView.SparkColorProperty, VfxType.Color, new Color(1f, 0.6f, 0.55f, 1f),
                "Color de la chispa y del resplandor (el del humo acercado al blanco).");
            VfxProperty wind = g.Exposed(SignalSmokeEmitterView.WindProperty, VfxType.Vector3, new Vector3(0f, 1.6f, 0f),
                "Viento (m/s) más la subida: con arrastre 1 la velocidad del humo tiende a este valor.");
            VfxProperty top = g.Exposed(SignalSmokeEmitterView.TopHeightProperty, VfxType.Float, 9f,
                "Altura Tope sobre la bengala: el humo que la pasa muere (plano de colisión hacia abajo).");
            VfxProperty smokeAge = g.Exposed(SignalSmokeEmitterView.SmokeAgeProperty, VfxType.Float, 0.2f,
                "Edad del humo 0..1: lava el color y erosiona el alfa; sube a 1 al apagar la bengala.");
            VfxProperty glow = g.Exposed(SignalSmokeEmitterView.GlowProperty, VfxType.Float, 0f, "Brillo del resplandor (parpadeo calculado por la vista).");

            VfxEvent ignite = g.Event(SignalSmokeEmitterView.IgniteEvent);

            VfxSystem smoke = g.System("Humo", SmokeCapacity, VfxSpace.Local)
                .SpawnRate(density)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", new Vector3(0f, 0.12f, 0f)),
                    ("arcSphere.sphere.radius", 0.08f))
                .InitRandom("velocity", new Vector3(-0.25f, 1.3f, -0.25f), new Vector3(0.25f, 2.1f, 0.25f))
                .InitRandom("lifetime", 4f, 7f)
                .InitRandom("size", 0.3f, 0.5f)
                .Update("Gravity", ("Force", wind))
                .Update("Drag", ("dragCoefficient", 1f))
                .Update("SetAttribute", ("@attribute", "size"), ("@Composition", "Add"), ("Size", 0.0075f))
                .Update("CollisionPlane", ("Plane.position.y", top), ("Plane.normal", new Vector3(0f, -1f, 0f)), ("Bounce", 0f),
                    ("Friction", 0f), ("LifetimeLoss", 1f))
                .OutputQuad(SharedParticleGraphs.Humo, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", smokeColor)
                    .Set("_EdadNormalizada", smokeAge));

            VfxSystem sparks = g.System("Chispa", SparkCapacity, VfxSpace.Local)
                .SpawnRate(sparkRate)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", new Vector3(0f, 0.14f, 0f)), ("arcSphere.sphere.radius", 0.04f))
                .InitRandom("velocity", new Vector3(-0.8f, 1.2f, -0.8f), new Vector3(0.8f, 3f, 0.8f))
                .InitRandom("lifetime", 0.25f, 0.5f)
                .InitRandom("size", 0.08f, 0.14f)   // LECCIONES L3: a 9 m, menos de 8 cm no se lee
                .InitSet("scale", new Vector3(1f, 2.5f, 1f))
                .Update("Gravity", ("Force", new Vector3(0f, -9.81f, 0f)))
                .OutputQuad(SharedParticleGraphs.Chispa, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", sparkColor)
                    .Set("_EdadNormalizada", 0.25f)
                    .Block("Orient", ("@mode", "AlongVelocity")));

            VfxSystem halo = g.System("Resplandor", GlowCapacity, VfxSpace.Local)
                .SpawnBurst(1f, ignite)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", new Vector3(0f, 0.2f, 0f)), ("arcSphere.sphere.radius", 0.001f))
                .InitSet("lifetime", 600f)
                .InitSet("size", 0.9f)
                .InitSet("velocity", Vector3.zero)
                .OutputQuad(GlowShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", sparkColor)
                    .Set("_IntensidadBrillo", glow)
                    .Set("_Estiramiento", 0.55f));

            g.Group("1 · Humo", smoke);
            g.Group("2 · Chispa", sparks);
            g.Group("3 · Resplandor", halo);
            g.Sticky("Columna de color",
                "Emisión continua (Densidad, 30/s) en un cono angosto hacia arriba; Gravity con Viento (viento + subida) y arrastre 1 "
                + "inclinan la columna. Cada paso suma 0,0075 al tamaño (de 0,3 a ~3 m en su vida) y el plano Altura Tope la corta.", smoke);
            g.Sticky("Chispa de la base",
                "Puntos brillantes de vida corta (0,25 a 0,5 s) que saltan de la boca de la bengala y caen por gravedad, estirados a "
                + "lo largo de la velocidad; el color es el del humo acercado al blanco.", sparks);
            g.Sticky("Resplandor que parpadea",
                "Una sola partícula que nace con el evento Encender y queda en la base: el Shader Graph EX-01_Resplandor dibuja la "
                + "llamita y la propiedad Brillo, que la vista hace temblar con el reloj del ámbito, la hace parpadear.", halo);

            return g.Save();
        }
    }
}
