// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafos de PS-01 (seed: <c>VFXGraphs/PS-01_ExplosionBombardeo.vfx</c> con salidas <c>VFX_Fuego</c>, <c>VFX_Humo</c> y
    /// <c>VFX_Chispa</c>). El destello usa un Shader Graph propio, <c>Shaders/PS-01_Destello.shadergraph</c> (halo con Length
    /// y rayos en cruz con Normalize y Dot Product: las operaciones vectoriales de la ficha; los compartidos no tienen).
    /// Los nombres de propiedades y del evento son las constantes de la vista.
    /// </summary>
    public sealed class Ps01_ExplosionBombardeoGraphs : IEffectGraphBuilder
    {
        public const string FlashShaderRelative = "Shaders/PS-01_Destello.shadergraph";
        public const string VfxRelative = "VFXGraphs/PS-01_ExplosionBombardeo.vfx";
        public const string FlashShaderAssetPath = "Assets/E_VFX/Final/" + FlashShaderRelative;

        /// <summary>INT-4: setting de la salida que fija su orden de dibujo dentro del VisualEffect (menor = antes).</summary>
        private const string SortPrioritySetting = "vfxSystemSortPriority";

        public string EffectCode => "PS-01";

        public void Build(IGraphBuildContext context)
        {
            SgReport flash = BuildFlashShader(context);
            context.Log.Info("PS-01: " + FlashShaderRelative + " " + flash.Nodes + " nodos, " + flash.Groups + " grupos, " + flash.Errors + " errores.");
            VfxReport vfx = BuildVfx(context);
            context.Log.Info("PS-01: " + VfxRelative + " " + vfx.Systems + " sistemas, " + vfx.Groups + " grupos, " + vfx.Errors + " errores.");
        }

        /// <summary>Destello: Unlit transparente aditivo con Support VFX Graph; halo radial + rayos en cruz que se apagan con la edad.</summary>
        private static SgReport BuildFlashShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(FlashShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true).CastShadows(false)));

            SgProperty age;
            SgProperty tint;
            SgProperty rays;
            SgProperty sharpness;
            using (g.Category("Dinámico (código)"))
            {
                age = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
                tint = g.Color("Color Particula", "_ColorParticula", new Color(1f, 0.78f, 0.5f, 1f), true);
            }

            using (g.Category("Forma"))
            {
                rays = g.Range("Fuerza Rayos", "_FuerzaRayos", 0.7f, 0f, 2f);
                sharpness = g.Range("Finura Rayos", "_FinuraRayos", 40f, 4f, 120f);
            }

            SgNode centered;
            SgPort halo;
            using (g.Group("1 · Halo radial"))
            {
                g.Sticky("Bola de luz",
                    "UV centradas en el quad (de -1 a 1) y Length da la distancia al centro; (1 - distancia) elevado a la 3 es un halo "
                    + "blando que se concentra en el centro: el fogonazo que tapa el punto de impacto durante una décima de segundo.");
                SgNode shifted = g.Node("SubtractNode").In("A", g.Node("UVNode").Out()).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                centered = g.Node("MultiplyNode").In("A", shifted.Out()).In("B", new Vector4(2f, 2f, 0f, 0f));
                SgNode distance = g.Node("LengthNode").In("In", centered.Out());
                SgNode inside = g.Node("OneMinusNode").In("In", g.Node("SaturateNode").In("In", distance.Out()).Out());
                halo = g.Node("PowerNode").In("A", inside.Out()).In("B", 3f).Out();
            }

            SgPort streaks;
            using (g.Group("2 · Rayos en cruz"))
            {
                g.Sticky("Estrella del destello",
                    "Normalize de la UV centrada da la dirección de cada píxel; Dot Product con los ejes X e Y, en valor absoluto y elevado "
                    + "a Finura Rayos, deja sólo dos rayos finos en cruz que se apagan hacia el borde con el halo lineal.");
                SgNode split = g.Node("SplitNode").In("In", centered.Out());
                SgNode direction3 = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", 0.0001f);
                SgNode direction = g.Node("NormalizeNode").In("In", direction3.Out("RGB"));
                SgNode alongX = g.Node("AbsoluteNode").In("In", g.Node("DotProductNode").In("A", direction.Out()).In("B", new Vector4(1f, 0f, 0f, 0f)).Out());
                SgNode alongY = g.Node("AbsoluteNode").In("In", g.Node("DotProductNode").In("A", direction.Out()).In("B", new Vector4(0f, 1f, 0f, 0f)).Out());
                SgNode rayX = g.Node("PowerNode").In("A", alongX.Out()).In("B", sharpness.Port);
                SgNode rayY = g.Node("PowerNode").In("A", alongY.Out()).In("B", sharpness.Port);
                SgNode both = g.Node("AddNode").In("A", rayX.Out()).In("B", rayY.Out());
                SgNode fadeToEdge = g.Node("OneMinusNode").In("In", g.Node("SaturateNode").In("In", g.Node("LengthNode").In("In", centered.Out()).Out()).Out());
                SgNode masked = g.Node("MultiplyNode").In("A", both.Out()).In("B", fadeToEdge.Out());
                streaks = g.Node("MultiplyNode").In("A", masked.Out()).In("B", rays.Port).Out();
            }

            using (g.Group("3 · Apagado"))
            {
                g.Sticky("Se apaga enseguida",
                    "La luz total es halo + rayos por (1 - Edad Normalizada) al cuadrado: muy fuerte al principio y nada al final de la "
                    + "vida; el color HDR de la partícula la tiñe y el alfa es la misma intensidad saturada (mezcla aditiva).");
                SgNode light = g.Node("AddNode").In("A", halo).In("B", streaks);
                SgNode life = g.Node("OneMinusNode").In("In", age.Port);
                SgNode curve = g.Node("MultiplyNode").In("A", life.Out()).In("B", life.Out());
                SgNode energy = g.Node("MultiplyNode").In("A", light.Out()).In("B", curve.Out());
                SgNode color = g.Node("MultiplyNode").In("A", tint.Port).In("B", energy.Out());
                SgNode alpha = g.Node("SaturateNode").In("In", energy.Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        private static VfxReport BuildVfx(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(VfxRelative);

            VfxProperty globalScale = g.Exposed(Ps01_ExplosionBombardeoView.GlobalScaleProperty, VfxType.Float, 1f,
                "Escala Global de la explosión (la fija la vista con la escala del cue); acá da el tamaño del destello.");
            VfxProperty fireColor = g.Exposed(Ps01_ExplosionBombardeoView.FireColorProperty, VfxType.Color, new Color(1f, 0.78f, 0.5f, 1f),
                "Color Fuego ya multiplicado por la Intensidad Fuego: bola de fuego y destello.");
            VfxProperty smokeColor = g.Exposed(Ps01_ExplosionBombardeoView.SmokeColorProperty, VfxType.Color, new Color(0.022f, 0.0196f, 0.0174f, 0.85f),
                "Color Humo de la columna, en lineal: la vista convierte el color de la config (el que se ve). El alfa la hace más o menos densa.");
            VfxProperty dustColor = g.Exposed(Ps01_ExplosionBombardeoView.DustColorProperty, VfxType.Color, new Color(0.42f, 0.33f, 0.24f, 0.85f),
                "Color del anillo de polvo: la vista lo saca de la superficie del impacto.");
            VfxProperty sparkColor = g.Exposed(Ps01_ExplosionBombardeoView.SparkColorProperty, VfxType.Color, new Color(1.2f, 0.7f, 0.25f, 1f),
                "Tinte de las chispas.");
            VfxProperty fireCount = g.Exposed(Ps01_ExplosionBombardeoView.FireCountProperty, VfxType.Float, 24f, "Partículas de la bola de fuego por evento.");
            VfxProperty dustCount = g.Exposed(Ps01_ExplosionBombardeoView.DustCountProperty, VfxType.Float, 24f, "Partículas del anillo de polvo por evento.");
            VfxProperty sparkCount = g.Exposed(Ps01_ExplosionBombardeoView.SparkCountProperty, VfxType.Float, 40f, "Chispas por evento.");
            VfxProperty smokeRate = g.Exposed(Ps01_ExplosionBombardeoView.SmokeRateProperty, VfxType.Float, 0f,
                "Tasa Humo (partículas/s) = 40 x Cantidad Humo; la vista la prende con el evento y la apaga al cumplirse Duracion Humo.");
            VfxProperty smokeLifeMin = g.Exposed(Ps01_ExplosionBombardeoView.SmokeLifeMinProperty, VfxType.Float, 2.8f, "Vida mínima del humo (s).");
            VfxProperty smokeLifeMax = g.Exposed(Ps01_ExplosionBombardeoView.SmokeLifeMaxProperty, VfxType.Float, 4.4f, "Vida máxima del humo (s).");
            VfxProperty fireballCenter = g.Exposed(Ps01_ExplosionBombardeoView.FireballCenterProperty, VfxType.Vector3, new Vector3(0f, 0.5f, 0f),
                "Centro de la bola de fuego relativo al emisor (el emisor está en el punto del impacto).");
            VfxProperty fireballRadius = g.Exposed(Ps01_ExplosionBombardeoView.FireballRadiusProperty, VfxType.Float, 0.5f, "Radio de la esfera de la bola de fuego (m).");
            VfxProperty fireSpeed = g.Exposed(Ps01_ExplosionBombardeoView.FireSpeedProperty, VfxType.Float, 2.8f,
                "Velocidad radial máxima del fuego (m/s): cada partícula sale con una velocidad al azar entre 0 y este valor.");
            VfxProperty dustRadius = g.Exposed(Ps01_ExplosionBombardeoView.DustRadiusProperty, VfxType.Float, 0.35f, "Radio inicial del anillo de polvo (m).");
            VfxProperty dustSpeed = g.Exposed(Ps01_ExplosionBombardeoView.DustSpeedProperty, VfxType.Float, 8f, "Velocidad radial del polvo (m/s).");
            VfxProperty sparkVelocityMin = g.Exposed(Ps01_ExplosionBombardeoView.SparkVelocityMinProperty, VfxType.Vector3, new Vector3(-12f, 4f, -12f),
                "Esquina mínima de la caja de velocidades de las chispas.");
            VfxProperty sparkVelocityMax = g.Exposed(Ps01_ExplosionBombardeoView.SparkVelocityMaxProperty, VfxType.Vector3, new Vector3(12f, 20f, 12f),
                "Esquina máxima de la caja de velocidades de las chispas.");
            VfxProperty gravity = g.Exposed(Ps01_ExplosionBombardeoView.GravityProperty, VfxType.Vector3, new Vector3(0f, -9.81f, 0f), "Gravedad de las chispas (m/s²).");
            VfxProperty wind = g.Exposed(Ps01_ExplosionBombardeoView.WindProperty, VfxType.Vector3, new Vector3(0f, 2f, 0f),
                "Viento sobre el humo (m/s) más la subida: el arrastre 1 lleva la velocidad del humo a este valor.");
            VfxProperty groundHeight = g.Exposed(Ps01_ExplosionBombardeoView.GroundHeightProperty, VfxType.Float, 0f,
                "Altura Suelo relativa al emisor (0 si la explosión es en el piso): ahí rebotan las chispas.");
            VfxProperty fireScale = g.Exposed(Ps01_ExplosionBombardeoView.FireScaleProperty, VfxType.Vector3, Vector3.one,
                "Escala de las partículas de fuego: la vista la hace crecer con la edad (tamaño creciente).");
            VfxProperty smokeScale = g.Exposed(Ps01_ExplosionBombardeoView.SmokeScaleProperty, VfxType.Vector3, Vector3.one, "Escala del humo (crece con la edad de la columna).");
            VfxProperty dustScale = g.Exposed(Ps01_ExplosionBombardeoView.DustScaleProperty, VfxType.Vector3, Vector3.one, "Escala del polvo (crece al expandirse).");
            VfxProperty flashAge = g.Exposed(Ps01_ExplosionBombardeoView.FlashAgeProperty, VfxType.Float, 0f, "Edad del destello 0..1 (la anima la vista).");
            VfxProperty fireAge = g.Exposed(Ps01_ExplosionBombardeoView.FireAgeProperty, VfxType.Float, 0f, "Edad del fuego 0..1: rampa de calor de blanco a rojo.");
            VfxProperty smokeAge = g.Exposed(Ps01_ExplosionBombardeoView.SmokeAgeProperty, VfxType.Float, 0f,
                "Edad del humo 0..1 para VFX_Humo (aclara y erosiona): la vista la deja en 0..0,15 mientras la columna se alimenta y después la sube a 1.");
            VfxProperty dustAge = g.Exposed(Ps01_ExplosionBombardeoView.DustAgeProperty, VfxType.Float, 0f, "Edad del polvo 0..1.");
            VfxProperty sparkAge = g.Exposed(Ps01_ExplosionBombardeoView.SparkAgeProperty, VfxType.Float, 0f, "Edad de las chispas 0..1: se apagan al final.");

            VfxEvent explode = g.Event(Ps01_ExplosionBombardeoView.ExplodeEvent);

            // INT-4 · Orden de dibujo de las salidas (vfxSystemSortPriority, de menor a mayor): polvo, humo, bola de fuego,
            // destello y chispas. Antes todas tenían prioridad 0 y el humo (alfa, oscuro) se dibujaba ENCIMA de la bola de
            // fuego (aditiva) y la apagaba; ahora el fuego brilla sobre el humo que lo rodea.
            VfxSystem flash = g.System("Destello", Ps01_ExplosionBombardeoPlan.FlashCapacity, VfxSpace.Local)
                .SpawnBurst(1f, explode)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", fireballCenter), ("arcSphere.sphere.radius", 0.01f))
                .InitSet("lifetime", 0.15f)
                .InitSet("size", globalScale)
                .InitSet("scale", new Vector3(6f, 6f, 6f))
                .InitSet("velocity", Vector3.zero)
                .OutputQuad(FlashShaderAssetPath, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", fireColor)
                    .Set("_EdadNormalizada", flashAge)
                    .Set("_FuerzaRayos", 0.7f)
                    .Set("_FinuraRayos", 40f)
                    .Setting(SortPrioritySetting, 3));

            // INT-4 · Bola de fuego compacta (DECISIONES D-INT-19): la ficha pedía 16 partículas a 4-9 m/s con arrastre 2 y
            // vida 0,5-0,9 s, y en el cuadro héroe se veían trozos de fuego sueltos a 1,3-2,8 m del centro. Ahora salen
            // muchas más (CantidadFuego), más grandes, con velocidad radial al azar entre 0 y VelocidadFuego (las lentas
            // quedan en el centro y forman el núcleo blanco-amarillo por suma aditiva), arrastre 3,5, una flotación que la
            // hace subir y vida 0,8-1,1 s (EdadFuego recorre la rampa de calor en 1 s).
            VfxSystem fire = g.System("Bola de fuego", Ps01_ExplosionBombardeoPlan.FireCapacity, VfxSpace.Local)
                .SpawnBurst(fireCount, explode)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", fireballCenter),
                    ("arcSphere.sphere.radius", fireballRadius))
                .Init("VelocitySpherical", ("@composition", "Overwrite"), ("@speedMode", "Random"), ("center", fireballCenter),
                    ("MinSpeed", 0f), ("MaxSpeed", fireSpeed))
                .Init("SetAttribute", ("@attribute", "velocity"), ("@Composition", "Add"), ("@Random", "PerComponent"),
                    ("A", new Vector3(-0.5f, 0.4f, -0.5f)), ("B", new Vector3(0.5f, 1.6f, 0.5f)))
                .InitRandom("lifetime", 0.8f, 1.1f)
                .InitRandom("size", 1.0f, 1.6f)
                .Update("Gravity", ("Force", new Vector3(0f, Ps01_ExplosionBombardeoPlan.FireBuoyancy, 0f)))
                .Update("Drag", ("dragCoefficient", Ps01_ExplosionBombardeoPlan.FireDrag))
                .UpdateSet("scale", fireScale)
                .OutputQuad(SharedParticleGraphs.Fuego, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", fireColor)
                    .Set("_EdadNormalizada", fireAge)
                    .Setting(SortPrioritySetting, 2));

            // Ola 5: cada bocanada se achica en el último 30 % de su vida (Size over Life en la salida, multiplica sin
            // acumular). La edad del shader (EdadHumo) es una por instancia y la vista la sostiene baja mientras la columna
            // se alimenta: sin esto, las que mueren en ese tramo desaparecían de golpe, enteras y oscuras.
            var smokeFade = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f));
            VfxSystem smoke = g.System("Columna de humo", Ps01_ExplosionBombardeoPlan.SmokeCapacity, VfxSpace.Local)
                .SpawnRate(smokeRate)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", fireballCenter),
                    ("arcSphere.sphere.radius", fireballRadius))
                .InitRandom("velocity", new Vector3(-0.5f, 1f, -0.5f), new Vector3(0.5f, 2.4f, 0.5f))
                .InitRandom("lifetime", smokeLifeMin, smokeLifeMax)
                .InitRandom("size", 0.8f, 1.6f)
                .Update("Gravity", ("Force", wind))
                .Update("Drag", ("dragCoefficient", 1f))
                .UpdateSet("scale", smokeScale)
                .OutputQuad(SharedParticleGraphs.Humo, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", smokeColor)
                    .Set("_EdadNormalizada", smokeAge)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(smokeFade)))
                    .Setting(SortPrioritySetting, 1));

            VfxSystem dust = g.System("Anillo de polvo", Ps01_ExplosionBombardeoPlan.DustCapacity, VfxSpace.Local)
                .SpawnBurst(dustCount, explode)
                .Init("PositionCircle", ("arcCircle.circle.transform.position", new Vector3(0f, 0.08f, 0f)),
                    ("arcCircle.circle.transform.angles", new Vector3(90f, 0f, 0f)), ("arcCircle.circle.radius", dustRadius))
                .Init("VelocitySpherical", ("@composition", "Overwrite"), ("center", new Vector3(0f, 0.08f, 0f)), ("Speed", dustSpeed))
                .InitRandom("lifetime", 1.5f, 2.5f)
                .InitRandom("size", 0.5f, 0.9f)
                .Update("Drag", ("dragCoefficient", 3f))
                .UpdateSet("scale", dustScale)
                .OutputQuad(SharedParticleGraphs.Humo, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", dustColor)
                    .Set("_EdadNormalizada", dustAge)
                    .Setting(SortPrioritySetting, 0));

            VfxSystem sparks = g.System("Chispas", Ps01_ExplosionBombardeoPlan.SparkCapacity, VfxSpace.Local)
                .SpawnBurst(sparkCount, explode)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", fireballCenter), ("arcSphere.sphere.radius", 0.25f))
                .InitRandom("velocity", sparkVelocityMin, sparkVelocityMax)
                .InitRandom("lifetime", 0.8f, 1.6f)
                .InitRandom("size", 0.06f, 0.1f)
                .InitSet("scale", new Vector3(1f, 4f, 1f))
                .Update("Gravity", ("Force", gravity))
                .Update("Drag", ("dragCoefficient", 0.4f))
                .Update("CollisionPlane", ("Plane.position.y", groundHeight), ("Plane.normal", Vector3.up), ("Bounce", 0.35f),
                    ("Friction", 0.4f), ("LifetimeLoss", 0.2f))
                .OutputQuad(SharedParticleGraphs.Chispa, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", sparkColor)
                    .Set("_EdadNormalizada", sparkAge)
                    .Block("Orient", ("@mode", "AlongVelocity"))
                    .Setting(SortPrioritySetting, 4));

            g.Group("1 · Destello", flash);
            g.Group("2 · Bola de fuego", fire);
            g.Group("3 · Columna de humo", smoke);
            g.Group("4 · Anillo de polvo", dust);
            g.Group("5 · Chispas", sparks);
            g.Sticky("Destello",
                "Una sola partícula grande (6 x Escala Global) con el Shader Graph PS-01_Destello: halo y rayos en cruz que se "
                + "apagan en 0,12 s con EdadDestello. La vista prende además una luz puntual de 0,15 s del pool.", flash);
            g.Sticky("Bola de fuego",
                "Ráfaga de CantidadFuego partículas grandes en una esfera alrededor de CentroBola, con velocidad radial al azar entre 0 "
                + "y VelocidadFuego (VelocitySpherical): las lentas forman el núcleo y la suma aditiva lo pone blanco-amarillo. "
                + "Arrastre 3,5 y una flotación hacia arriba: la bola queda compacta y sube. EscalaFuego la agranda con la edad, "
                + "EdadFuego la enfría por la rampa de calor hasta el rojo, y se dibuja encima del humo que la envuelve.", fire);
            g.Sticky("Columna de humo",
                "Emisión continua (TasaHumo) mientras dura el humo; sube por Gravity con la propiedad Viento (viento + subida) y el "
                + "arrastre 1 lleva su velocidad a ese valor. ColorHumo llega en lineal (oscuro). EdadHumo, sostenida baja mientras la "
                + "columna se alimenta, la aclara y la erosiona recién al final; EscalaHumo la agranda y cada bocanada se achica en el "
                + "último 30 % de su vida.", smoke);
            g.Sticky("Anillo de polvo",
                "Un anillo de CantidadPolvo partículas a ras del piso (círculo acostado) que sale disparado en forma radial y frena "
                + "con arrastre 3. El color es el de la superficie del impacto (ColorPolvo), elegido por la vista.", dust);
            g.Sticky("Chispas",
                "Ráfaga de chispas rápidas dentro de la caja VelocidadChispasMin..Max, con gravedad, estiradas a lo largo de la "
                + "velocidad, que rebotan en el plano del piso (AlturaSuelo) y se apagan con EdadChispas.", sparks);

            return g.Save();
        }
    }
}
