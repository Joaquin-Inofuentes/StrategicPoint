// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafos de PS-04 (seed: <c>VFXGraphs/PS-04_SalpicaduraSangre.vfx</c> y <c>Shaders/VFX_Sangre2.shadergraph</c>).
    /// Primero el Shader Graph (la salida del VFX lo necesita importado), después el VFX con tres sistemas: gotas,
    /// bruma y manchas. Los nombres de propiedades y eventos del VFX son las constantes de la vista.
    /// </summary>
    public sealed class Ps04_SalpicaduraSangreGraphs : IEffectGraphBuilder
    {
        public const string ShaderRelative = "Shaders/VFX_Sangre2.shadergraph";
        public const string VfxRelative = "VFXGraphs/PS-04_SalpicaduraSangre.vfx";
        public const string ShaderAssetPath = "Assets/E_VFX/Final/" + ShaderRelative;

        public string EffectCode => "PS-04";

        public void Build(IGraphBuildContext context)
        {
            SgReport shader = BuildShader(context);
            context.Log.Info("PS-04: " + ShaderRelative + " " + shader.Nodes + " nodos, " + shader.Groups + " grupos, " + shader.Errors + " errores.");
            VfxReport vfx = BuildVfx(context);
            context.Log.Info("PS-04: " + VfxRelative + " " + vfx.Systems + " sistemas, " + vfx.Groups + " grupos, " + vfx.Errors + " errores.");
        }

        /// <summary>
        /// VFX_Sangre2: Unlit transparente (alfa), dos caras, con Support VFX Graph. Gota procedural (SGS_MascaraRadial),
        /// brillo falso con una normal de domo (Length, Normalize, Dot Product) y oscurecido por edad.
        /// </summary>
        private static SgReport BuildShader(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(ShaderRelative,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).TwoSided(true).SupportVfxGraph(true).CastShadows(false)));

            SgProperty age;
            SgProperty tint;
            SgProperty irregular;
            SgProperty shine;
            SgProperty darken;
            using (g.Category("Dinámico (código)"))
            {
                age = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
                tint = g.Color("Color Particula", "_ColorParticula", new Color(0.32f, 0.015f, 0.02f, 1f), true);
            }

            using (g.Category("Forma"))
            {
                irregular = g.Range("Irregularidad", "_Irregularidad", 0.15f, 0f, 0.5f);
                shine = g.Range("Brillo", "_Brillo", 0.6f, 0f, 1f);
                darken = g.Range("Oscurecido", "_Oscurecido", 0.6f, 0f, 1f);
            }

            SgPort mask;
            using (g.Group("1 · Gota procedural"))
            {
                g.Sticky("Forma sin textura",
                    "SGS_MascaraRadial sobre las UV del quad dibuja una gota de borde irregular; la Irregularidad la sube la salida de "
                    + "las manchas para que parezcan charquitos y la bajan las gotas en vuelo, que tienen que verse redondas y nítidas.");
                mask = g.SubGraph(context.SharedSubGraph("SGS_MascaraRadial"),
                    ("Coordenadas UV", g.Node("UVNode").Out()),
                    ("Radio", g.Constant(0.72f)),
                    ("Suavidad", g.Constant(0.22f)),
                    ("Irregularidad", irregular.Port),
                    ("Frecuencia", g.Constant(7f)));
            }

            SgPort highlight;
            using (g.Group("2 · Brillo falso"))
            {
                g.Sticky("Volumen sin luces",
                    "Normal de un domo sobre el quad: xy = UV centradas, z = 1 - Length(xy); Normalize y Dot Product con una luz fija "
                    + "arriba a la izquierda, elevado a 10, da el punto de brillo húmedo de la sangre sin usar luces ni texturas.");
                SgNode centered = g.Node("SubtractNode").In("A", g.Node("UVNode").Out()).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                SgNode scaled = g.Node("MultiplyNode").In("A", centered.Out()).In("B", new Vector4(2f, 2f, 0f, 0f));
                SgNode split = g.Node("SplitNode").In("In", scaled.Out());
                SgNode xy = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G"));
                SgNode radius = g.Node("LengthNode").In("In", xy.Out("RG"));
                SgNode dome = g.Node("OneMinusNode").In("In", g.Node("SaturateNode").In("In", radius.Out()).Out());
                SgNode normal = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).In("B", dome.Out());
                SgNode unit = g.Node("NormalizeNode").In("In", normal.Out("RGB"));
                SgNode lambert = g.Node("DotProductNode").In("A", unit.Out()).In("B", new Vector4(-0.35f, 0.55f, 0.76f, 0f));
                SgNode spot = g.Node("PowerNode").In("A", g.Node("SaturateNode").In("In", lambert.Out()).Out()).In("B", 10f);
                SgNode shaped = g.Node("MultiplyNode").In("A", spot.Out()).In("B", mask);
                highlight = g.Node("MultiplyNode").In("A", shaped.Out()).In("B", shine.Port).Out();
            }

            using (g.Group("3 · Color y oscurecido"))
            {
                g.Sticky("Sangre que se seca",
                    "El color de la partícula se oscurece con la Edad Normalizada (Lerp de 1 a 1 - Oscurecido) y suma el brillo; el alfa "
                    + "es la gota por el alfa del color y se borra en el último 20 % de la edad: así las manchas se secan y desaparecen.");
                SgNode keep = g.Node("OneMinusNode").In("In", darken.Port);
                SgNode factor = g.Node("LerpNode").In("A", 1f).In("B", keep.Out()).In("T", age.Port);
                SgNode baseColor = g.Node("MultiplyNode").In("A", tint.Port).In("B", factor.Out());
                SgNode wet = g.Node("MultiplyNode").In("A", highlight).In("B", new Vector4(0.9f, 0.75f, 0.75f, 0f));
                SgNode color = g.Node("AddNode").In("A", baseColor.Out()).In("B", wet.Out());
                SgNode tintSplit = g.Node("SplitNode").In("In", tint.Port);
                SgNode fadeOut = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode").In("Edge1", 0.8f).In("Edge2", 1f).In("In", age.Port).Out());
                SgNode alphaA = g.Node("MultiplyNode").In("A", mask).In("B", tintSplit.Out("A"));
                SgNode alpha = g.Node("MultiplyNode").In("A", alphaA.Out()).In("B", fadeOut.Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        private static VfxReport BuildVfx(IGraphBuildContext context)
        {
            VfxGraph g = context.VfxGraph(VfxRelative);

            VfxProperty bloodColor = g.Exposed(Ps04_SalpicaduraSangreView.BloodColorProperty, VfxType.Color, new Color(0.32f, 0.015f, 0.02f, 1f),
                "Color Sangre: tinte de gotas y manchas (el Shader Graph lo oscurece con la edad).");
            VfxProperty mistColor = g.Exposed(Ps04_SalpicaduraSangreView.MistColorProperty, VfxType.Color, new Color(0.38f, 0.03f, 0.03f, 0.45f),
                "Color de la bruma roja (el alfa la hace más o menos densa).");
            VfxProperty drops = g.Exposed(Ps04_SalpicaduraSangreView.DropCountProperty, VfxType.Float, 40f,
                "Cantidad: gotas por cada evento Salpicar (la vista la saca de la cantidad del cue).");
            VfxProperty mist = g.Exposed(Ps04_SalpicaduraSangreView.MistCountProperty, VfxType.Float, 8f, "Quads de bruma por evento Salpicar.");
            VfxProperty stains = g.Exposed(Ps04_SalpicaduraSangreView.StainCountProperty, VfxType.Float, 10f, "Manchas por evento Manchar.");
            VfxProperty origin = g.Exposed(Ps04_SalpicaduraSangreView.OriginProperty, VfxType.Vector3, new Vector3(0f, 1.2f, 0f),
                "Punto del golpe relativo al emisor (el emisor está en el suelo, debajo del golpe).");
            VfxProperty velocityMin = g.Exposed(Ps04_SalpicaduraSangreView.VelocityMinProperty, VfxType.Vector3, new Vector3(-1f, 0f, 1.5f),
                "Velocidad y Dispersion: esquina mínima de la caja de velocidades (la arma la vista con la dirección del golpe).");
            VfxProperty velocityMax = g.Exposed(Ps04_SalpicaduraSangreView.VelocityMaxProperty, VfxType.Vector3, new Vector3(1f, 1.5f, 6f),
                "Esquina máxima de la caja de velocidades.");
            VfxProperty gravity = g.Exposed(Ps04_SalpicaduraSangreView.GravityProperty, VfxType.Vector3, new Vector3(0f, -9.81f, 0f),
                "Gravedad (m/s²).");
            VfxProperty ground = g.Exposed(Ps04_SalpicaduraSangreView.GroundProperty, VfxType.Vector3, Vector3.zero,
                "Altura Suelo: punto del plano del piso relativo al emisor (normalmente el origen).");
            VfxProperty stainCenter = g.Exposed(Ps04_SalpicaduraSangreView.StainCenterProperty, VfxType.Vector3, new Vector3(0f, 0.004f, 1.2f),
                "Centro del área donde caen las gotas (parábola proyectada al piso, la calcula la vista).");
            VfxProperty stainScale = g.Exposed(Ps04_SalpicaduraSangreView.StainScaleProperty, VfxType.Vector3, new Vector3(0.4f, 0.0005f, 0.6f),
                "Semiejes de la elipse de manchas (escala de una esfera de radio 1 aplastada en Y).");
            VfxProperty stainSeconds = g.Exposed(Ps04_SalpicaduraSangreView.StainSecondsProperty, VfxType.Float, 2.4f,
                "Duracion Manchas: vida de cada mancha (la vista la anima y la borra antes de que muera).");
            VfxProperty mistAge = g.Exposed(Ps04_SalpicaduraSangreView.MistAgeProperty, VfxType.Float, 0f,
                "Edad de la bruma 0..1: la anima la vista con el reloj del ámbito.");
            VfxProperty stainAge = g.Exposed(Ps04_SalpicaduraSangreView.StainAgeProperty, VfxType.Float, 0f,
                "Edad de las manchas 0..1: las oscurece y al final las borra.");

            VfxEvent splash = g.Event(Ps04_SalpicaduraSangreView.SplashEvent);
            VfxEvent stain = g.Event(Ps04_SalpicaduraSangreView.StainEvent);

            VfxSystem dropSystem = g.System("Gotas", 96, VfxSpace.Local)
                .SpawnBurst(drops, splash)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", origin), ("arcSphere.sphere.radius", 0.05f))
                .InitRandom("velocity", velocityMin, velocityMax)
                .InitRandom("lifetime", 0.8f, 1.3f)
                .InitRandom("size", 0.06f, 0.11f)   // INT-3: 2,5-5 cm no se leían a 7 m (L3)
                .InitSet("scale", new Vector3(1f, 2.6f, 1f))
                .Update("Gravity", ("Force", gravity))
                .Update("Drag", ("dragCoefficient", 0.15f))
                .Update("CollisionPlane", ("Plane.position", ground), ("Plane.normal", Vector3.up), ("Bounce", 0f), ("Friction", 1f), ("LifetimeLoss", 1f))
                .OutputQuad(ShaderAssetPath, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", bloodColor)
                    .Set("_EdadNormalizada", 0f)
                    .Set("_Irregularidad", 0.04f)
                    .Set("_Brillo", 0.8f)
                    .Set("_Oscurecido", 0f)
                    .Block("Orient", ("@mode", "AlongVelocity")));

            VfxSystem mistSystem = g.System("Bruma", 16, VfxSpace.Local)
                .SpawnBurst(mist, splash)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", origin), ("arcSphere.sphere.radius", 0.12f))
                .InitRandom("velocity", new Vector3(-0.5f, -0.1f, -0.5f), new Vector3(0.5f, 0.5f, 0.5f))
                .InitSet("lifetime", 0.6f)
                .InitRandom("size", 0.6f, 1.0f)   // INT-3
                .Update("Drag", ("dragCoefficient", 3f))
                .OutputQuad(ShaderAssetPath, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", mistColor)
                    .Set("_EdadNormalizada", mistAge)
                    .Set("_Irregularidad", 0.35f)
                    .Set("_Brillo", 0f)
                    .Set("_Oscurecido", 0.2f));

            VfxSystem stainSystem = g.System("Manchas", 32, VfxSpace.Local)
                .SpawnBurst(stains, stain)
                .Init("PositionSphere", ("@positionMode", "Volume"), ("arcSphere.sphere.transform.position", stainCenter),
                    ("arcSphere.sphere.transform.scale", stainScale), ("arcSphere.sphere.radius", 1f))
                .InitSet("lifetime", stainSeconds)
                .InitRandom("size", 0.16f, 0.34f)   // INT-3
                .InitRandom("scale", new Vector3(0.7f, 0.7f, 1f), new Vector3(1.4f, 1.4f, 1f))
                .InitSet("velocity", Vector3.zero)
                .OutputQuad(ShaderAssetPath, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", bloodColor)
                    .Set("_EdadNormalizada", stainAge)
                    .Set("_Irregularidad", 0.3f)
                    .Set("_Brillo", 0.25f)
                    .Set("_Oscurecido", 0.65f)
                    .Block("SetAttribute", ("@attribute", "axisX"), ("AxisX", new Vector3(1f, 0f, 0f)))
                    .Block("SetAttribute", ("@attribute", "axisY"), ("AxisY", new Vector3(0f, 0f, 1f)))
                    .Block("SetAttribute", ("@attribute", "axisZ"), ("AxisZ", new Vector3(0f, -1f, 0f))));

            g.Group("1 · Gotas", dropSystem);
            g.Group("2 · Bruma", mistSystem);
            g.Group("3 · Manchas", stainSystem);
            g.Sticky("Gotas direccionales",
                "El evento Salpicar suelta CantidadGotas gotas desde OrigenGotas con velocidad al azar dentro de la caja "
                + "VelocidadMin..VelocidadMax (la vista la orienta con la dirección del golpe); caen por Gravedad, se estiran a lo "
                + "largo de la velocidad y mueren al tocar el plano del piso (pierden toda la vida en la colisión).", dropSystem);
            g.Sticky("Bruma roja breve",
                "Con el mismo evento salen unos quads grandes y blandos que casi no se mueven (arrastre alto); la vista sube "
                + "EdadBruma de 0 a 1 en 0,35 s y el Shader Graph los borra: es el rocío que queda un instante en el aire.", mistSystem);
            g.Sticky("Manchas en el piso",
                "El evento Manchar llega cuando se cumple el tiempo de vuelo: las manchas aparecen dentro de la elipse "
                + "CentroManchas/EscalaManchas (la parábola proyectada al piso), acostadas sobre el plano, y se oscurecen y borran "
                + "con EdadManchas a lo largo de DuracionManchas.", stainSystem);

            return g.Save();
        }
    }
}
