// VFXFinal · A4 · contrato v1
using System;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// PS-02 · Escombros y polvo por material. Genera:
    /// <list type="bullet">
    /// <item><c>Shaders/PS-02_Fragmento.shadergraph</c>: astilla procedural (Unlit transparente con Support VFX Graph) para
    /// los fragmentos chicos; sombrea las facetas con Normalize + Dot Product y recorta con Length.</item>
    /// <item><c>VFXGraphs/PS-02_Escombros.vfx</c>: evento <c>Estallar</c> y cuatro sistemas en espacio de mundo: trozos
    /// (salida de malla con <c>SH-EL-02_Brasas</c>, de A1), fragmentos (quads con PS-02_Fragmento), chispas
    /// (<c>VFX_Chispa</c>) y polvo (<c>VFX_Humo</c>).</item>
    /// </list>
    /// La malla no puede variar por evento: la vista usa una instancia de este .vfx por familia de material y le fija las
    /// propiedades expuestas. El DSL no tiene operadores (Get Attribute age): la edad de fragmentos, chispas y polvo y el
    /// calor de los trozos los escribe la vista por propiedades expuestas (todas las partículas de una ráfaga nacen juntas).
    /// Ola 5 (REV-B §17): la vida del polvo sale de dos propiedades expuestas (VidaPolvoMin/Max) que la vista fija por
    /// material, de 2 a 4 s; antes era fija de 2,3 a 2,8 s y la nube del concreto ya no estaba en el héroe.
    /// </summary>
    public sealed class Ps02_EscombrosGraphs : IEffectGraphBuilder
    {
        // INT-3: sistemas en MUNDO con bounds automáticos: en batch la lectura de bounds llega tarde y la estación está
        // lejos del origen, así que el render los descartaba (estación sin partículas). Bounds manuales que cubren el parque.
        private static readonly Vector3 WorldBoundsCenter = Vector3.zero;
        private static readonly Vector3 WorldBoundsSize = new Vector3(2000f, 400f, 2000f);

        public const string Root = "Assets/E_VFX/Final/";
        public const string VfxPath = "VFXGraphs/PS-02_Escombros.vfx";
        public const string FragmentoPath = "Shaders/PS-02_Fragmento.shadergraph";
        public const string BrasasPath = "Shaders/SH-EL-02_Brasas.shadergraph";
        public const string BrasasEffectCode = "SH-EL-02";
        public const string EventName = "Estallar";

        public string EffectCode => "PS-02";

        public void Build(IGraphBuildContext context)
        {
            BuildFragmento(context);
            string brasas = EnsureBrasas(context);
            SgReport brasasReport = Sg.Inspect(brasas);
            if (!brasasReport.SupportsVfx)
            {
                context.Log.Warn("PS-02: SH-EL-02_Brasas no tiene 'Support VFX Graph'; la salida de malla de los trozos no va a compilar.");
            }

            string colorRef = FindReference(brasasReport.PropertyReferences, "_ColorBase", "ColorBase");
            string calorRef = FindReference(brasasReport.PropertyReferences, "_Calor", "Calor");
            if (colorRef == null || calorRef == null)
            {
                context.Log.Warn("PS-02: SH-EL-02_Brasas no expone " + (colorRef == null ? "_ColorBase " : string.Empty)
                    + (calorRef == null ? "_Calor" : string.Empty) + "; los trozos quedan con su valor por defecto.");
            }

            VfxReport report = BuildVfx(context, brasas, colorRef, calorRef);
            context.Log.Info("PS-02: " + report.Systems + " sistemas, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        // ------------------------------------------------------------------ Shader Graph de los fragmentos

        private static void BuildFragmento(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(FragmentoPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha)
                .SupportVfxGraph(true)
                .CastShadows(false)));

            SgProperty edad, tinte;
            using (g.Category("Dinámico (código)"))
            {
                edad = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
                tinte = g.Color("Color Particula", "_ColorParticula", new Color(0.6f, 0.6f, 0.6f, 1f), true);
            }

            SgPort mascara, sombra;
            using (g.Group("1 · Astilla procedural"))
            {
                g.Sticky("Forma sin textura",
                    "La UV del quad centrada y estirada en Y da una astilla: Length de esa UV con un Smoothstep invertido recorta "
                    + "el borde. Normalize de la UV centrada y Dot Product con una luz fija en pantalla sombrean las dos mitades "
                    + "como si fueran facetas, así el fragmento se lee como un trozo con volumen.");
                SgNode uvSplit = g.Node("SplitNode").In("In", g.Node("UVNode").Out());
                SgNode uv = g.Node("CombineNode").In("R", uvSplit.Out("R")).In("G", uvSplit.Out("G"));
                SgNode centrada = g.Node("SubtractNode").In("A", uv.Out("RG")).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                SgNode estirada = g.Node("MultiplyNode").In("A", centrada.Out()).In("B", new Vector4(1f, 1.8f, 0f, 0f));
                SgNode largo = g.Node("LengthNode").In("In", estirada.Out());
                SgNode borde = g.Node("SmoothstepNode").In("Edge1", 0.36f).In("Edge2", 0.44f).In("In", largo.Out());
                mascara = g.Node("OneMinusNode").In("In", borde.Out()).Out();
                SgNode segura = g.Node("AddNode").In("A", centrada.Out()).In("B", new Vector4(0.0005f, 0.0003f, 0f, 0f));
                SgNode direccion = g.Node("NormalizeNode").In("In", segura.Out());
                SgNode luz = g.Node("DotProductNode").In("A", direccion.Out()).In("B", new Vector4(0.6f, 0.8f, 0f, 0f));
                sombra = g.Node("RemapNode").In("In", luz.Out())
                    .In("In Min Max", new Vector4(-1f, 1f, 0f, 0f))
                    .In("Out Min Max", new Vector4(0.55f, 1.1f, 0f, 0f)).Out();
            }

            using (g.Group("2 · Color y desvanecido"))
            {
                g.Sticky("Tinte del material y fin de vida",
                    "El color sale de Color Particula (lo fija el VFX según el material) por el sombreado de facetas. El alfa es la "
                    + "máscara por el alfa del tinte y se apaga en el último 40 % de la vida con Smoothstep sobre Edad Normalizada, "
                    + "que la vista escribe en el VFX.");
                SgNode tinteSplit = g.Node("SplitNode").In("In", tinte.Port);
                SgNode rgb = g.Node("CombineNode").In("R", tinteSplit.Out("R")).In("G", tinteSplit.Out("G")).In("B", tinteSplit.Out("B"));
                SgNode color = g.Node("MultiplyNode").In("A", rgb.Out("RGB")).In("B", sombra);
                SgNode fin = g.Node("SmoothstepNode").In("Edge1", 0.6f).In("Edge2", 1f).In("In", edad.Port);
                SgNode vida = g.Node("OneMinusNode").In("In", fin.Out());
                SgNode alfaTinte = g.Node("MultiplyNode").In("A", mascara).In("B", tinteSplit.Out("A"));
                SgNode alfa = g.Node("MultiplyNode").In("A", alfaTinte.Out()).In("B", vida.Out());
                g.Fragment.BaseColor(color.Out()).Alpha(alfa.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("PS-02: " + FragmentoPath + " " + report.Nodes + " nodos, " + report.Errors + " errores.");
        }

        // ------------------------------------------------------------------ VFX

        private static VfxReport BuildVfx(IGraphBuildContext context, string brasas, string colorRef, string calorRef)
        {
            Mesh defaultMesh = SharedAssets.LoadMesh("M_Escombro_Concreto_A");
            VfxGraph g = context.VfxGraph(VfxPath);

            // Propiedades expuestas (la vista las fija por instancia y por ráfaga).
            VfxProperty origen = g.Exposed("OrigenEstallido", VfxType.Vector3, Vector3.zero, "Punto del estallido (mundo).");
            VfxProperty direccion = g.Exposed("DireccionEstallido", VfxType.Vector3, Vector3.up, "Dirección principal (mundo).");
            VfxProperty foco = g.Exposed("FocoDireccion", VfxType.Float, 0.55f, "1 = todos salen en la dirección; 0 = en todas direcciones (apertura del cono).");
            VfxProperty velocidadMinima = g.Exposed("VelocidadMinima", VfxType.Float, 3f, "Velocidad mínima de salida (m/s).");
            VfxProperty velocidadMaxima = g.Exposed("VelocidadMaxima", VfxType.Float, 9f, "Velocidad máxima de salida (m/s).");
            VfxProperty gravedad = g.Exposed("Gravedad", VfxType.Vector3, new Vector3(0f, -9.81f, 0f), "Aceleración de la gravedad.");
            VfxProperty alturaSuelo = g.Exposed("AlturaSuelo", VfxType.Float, 0f, "Altura del piso (mundo) para fragmentos y chispas.");
            VfxProperty alturaApoyo = g.Exposed("AlturaApoyoTrozos", VfxType.Float, 0.08f, "Altura del plano donde se apoya el centro de los trozos.");
            VfxProperty rebote = g.Exposed("Rebote", VfxType.Float, 0.35f, "Rebote de los trozos contra el piso.");
            VfxProperty malla = g.Exposed("MallaEscombro", VfxType.Mesh, defaultMesh, "Malla de los trozos (una por familia de material).");
            VfxProperty colorEscombro = colorRef != null ? g.Exposed("ColorEscombro", VfxType.Color, new Color(0.56f, 0.55f, 0.52f, 1f), "Color base de los trozos.") : null;
            VfxProperty calorTrozos = calorRef != null ? g.Exposed("CalorTrozos", VfxType.Float, 0f, "Calor de los trozos (0..1); lo baja la vista al enfriar.") : null;
            VfxProperty cantidadTrozos = g.Exposed("CantidadTrozos", VfxType.Float, 20f, "Trozos por ráfaga.");
            VfxProperty escalaTrozos = g.Exposed("EscalaTrozos", VfxType.Float, 1f, "Escala de la malla de los trozos.");
            VfxProperty cantidadFragmentos = g.Exposed("CantidadFragmentos", VfxType.Float, 30f, "Fragmentos chicos por ráfaga.");
            VfxProperty colorFragmento = g.Exposed("ColorFragmento", VfxType.Color, new Color(0.66f, 0.64f, 0.6f, 1f), "Color de los fragmentos.");
            VfxProperty edadFragmentos = g.Exposed("EdadFragmentos", VfxType.Float, 1f, "Edad normalizada de los fragmentos (la escribe la vista).");
            VfxProperty cantidadChispas = g.Exposed("CantidadChispas", VfxType.Float, 0f, "Chispas por ráfaga (metal o caliente).");
            VfxProperty colorChispa = g.Exposed("ColorChispa", VfxType.Color, new Color(1.2f, 0.62f, 0.16f, 1f), "Color de las chispas (en rango: sin bloom un HDR se recorta).");
            VfxProperty edadChispas = g.Exposed("EdadChispas", VfxType.Float, 1f, "Edad normalizada de las chispas (la escribe la vista).");
            VfxProperty cantidadPolvo = g.Exposed("CantidadPolvo", VfxType.Float, 12f, "Partículas de polvo por ráfaga.");
            VfxProperty colorPolvo = g.Exposed("ColorPolvo", VfxType.Color, new Color(0.62f, 0.6f, 0.56f, 0.75f), "Color del polvo, en lineal (alfa = densidad).");
            VfxProperty edadPolvo = g.Exposed("EdadPolvo", VfxType.Float, 1f, "Edad normalizada del polvo para VFX_Humo (la escribe la vista: baja casi toda la vida).");
            VfxProperty escalaPolvo = g.Exposed("EscalaPolvo", VfxType.Float, 0.6f, "Tamaño inicial del polvo (m).");
            VfxProperty vidaPolvoMin = g.Exposed("VidaPolvoMin", VfxType.Float, 2.6f, "Vida mínima del polvo (s); la fija la vista según el material.");
            VfxProperty vidaPolvoMax = g.Exposed("VidaPolvoMax", VfxType.Float, 3.2f, "Vida máxima del polvo (s); la fija la vista según el material.");
            VfxProperty viento = g.Exposed("Viento", VfxType.Vector3, Vector3.zero, "Aceleración del viento (la escribe la vista con WindCue).");
            VfxEvent estallar = g.Event(EventName);

            var shrink = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.85f, 1f), new Keyframe(1f, 0f));
            var grow = new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1.2f), new Keyframe(1f, 2.6f));
            var flicker = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.4f));

            VfxSystem trozos = g.System("Trozos", 256, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnBurst(cantidadTrozos, estallar)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", origen), ("arcSphere.sphere.radius", 0.15f))
                .Init("VelocityDirection", ("@speedMode", "Random"), ("Direction.direction", direccion), ("MinSpeed", velocidadMinima),
                    ("MaxSpeed", velocidadMaxima), ("DirectionBlend", foco))
                .InitRandom("lifetime", 3f, 5f)
                .InitRandom("size", 0.7f, 1.3f)
                .Init("SetAttribute", ("@attribute", "size"), ("@Composition", "Multiply"), ("Size", escalaTrozos))
                .InitRandom("angle", Vector3.zero, new Vector3(360f, 360f, 360f))
                .InitRandom("angularVelocity", new Vector3(-420f, -420f, -420f), new Vector3(420f, 420f, 420f))
                .Update("Gravity", ("Force.vector", gravedad))
                .Update("Drag", ("dragCoefficient", 0.1f))
                .Update("CollisionPlane", ("Plane.position.y", alturaApoyo), ("Plane.normal", Vector3.up), ("Bounce", rebote), ("Friction", 0.6f))
                .Update("SetAttribute", ("@attribute", "angularVelocity"), ("@Composition", "Multiply"), ("AngularVelocity", new Vector3(0.985f, 0.985f, 0.985f)))
                .OutputMesh(defaultMesh, brasas, o =>
                {
                    o.Set("mesh", malla);
                    if (colorEscombro != null)
                    {
                        o.Set(colorRef, colorEscombro);
                    }

                    if (calorTrozos != null)
                    {
                        o.Set(calorRef, calorTrozos);
                    }

                    o.Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(shrink)));
                });

            VfxSystem fragmentos = g.System("Fragmentos", 512, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnBurst(cantidadFragmentos, estallar)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", origen), ("arcSphere.sphere.radius", 0.1f))
                .Init("VelocityDirection", ("@speedMode", "Random"), ("Direction.direction", direccion), ("MinSpeed", velocidadMinima),
                    ("MaxSpeed", velocidadMaxima), ("DirectionBlend", foco))
                .InitRandom("lifetime", 0.95f, 1.3f)
                .InitRandom("size", 0.07f, 0.14f)
                .InitRandom("angle", Vector3.zero, new Vector3(0f, 0f, 360f))
                .Update("Gravity", ("Force.vector", gravedad))
                .Update("Force", ("Force.vector", viento))
                .Update("CollisionPlane", ("Plane.position.y", alturaSuelo), ("Plane.normal", Vector3.up), ("Bounce", 0.2f), ("Friction", 0.5f))
                .OutputQuad(Root + FragmentoPath, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", colorFragmento)
                    .Set("_EdadNormalizada", edadFragmentos));

            VfxSystem chispas = g.System("Chispas", 512, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnBurst(cantidadChispas, estallar)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", origen), ("arcSphere.sphere.radius", 0.08f))
                .Init("VelocityDirection", ("@speedMode", "Random"), ("Direction.direction", direccion), ("MinSpeed", 4f),
                    ("MaxSpeed", 11f), ("DirectionBlend", 0.4f))
                .InitRandom("lifetime", 0.6f, 0.95f)
                .InitRandom("size", 0.06f, 0.11f)
                .Update("Gravity", ("Force.vector", gravedad))
                .Update("Drag", ("dragCoefficient", 0.4f))
                .Update("CollisionPlane", ("Plane.position.y", alturaSuelo), ("Plane.normal", Vector3.up), ("Bounce", 0.5f), ("Friction", 0.2f))
                .OutputQuad(SharedParticleGraphs.Chispa, VfxBlend.Additive, o => o
                    .Set("_ColorParticula", colorChispa)
                    .Set("_EdadNormalizada", edadChispas)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(flicker))));

            VfxSystem polvo = g.System("Polvo", 128, VfxSpace.World)
                .Bounds(WorldBoundsCenter, WorldBoundsSize)
                .SpawnBurst(cantidadPolvo, estallar)
                .Init("PositionSphere", ("arcSphere.sphere.transform.position", origen), ("arcSphere.sphere.radius", 0.3f))
                .Init("VelocityDirection", ("@speedMode", "Random"), ("Direction.direction", direccion), ("MinSpeed", 0.3f),
                    ("MaxSpeed", 1.4f), ("DirectionBlend", 0.35f))
                .InitRandom("lifetime", vidaPolvoMin, vidaPolvoMax)
                .InitRandom("size", 0.8f, 1.2f)
                .Init("SetAttribute", ("@attribute", "size"), ("@Composition", "Multiply"), ("Size", escalaPolvo))
                .InitRandom("angle", Vector3.zero, new Vector3(0f, 0f, 360f))
                .Update("Drag", ("dragCoefficient", 1.5f))
                .Update("Gravity", ("Force.vector", new Vector3(0f, 0.35f, 0f)))
                .Update("Force", ("Force.vector", viento))
                .OutputQuad(SharedParticleGraphs.Humo, VfxBlend.Alpha, o => o
                    .Set("_ColorParticula", colorPolvo)
                    .Set("_EdadNormalizada", edadPolvo)
                    .Block("AttributeFromCurve", ("@attribute", "size"), ("@SampleMode", "OverLife"), ("@Composition", "Multiply"),
                        ("Size", VfxValue.Of(grow))));

            g.Group("1 · Trozos", trozos);
            g.Group("2 · Fragmentos", fragmentos);
            g.Group("3 · Chispas", chispas);
            g.Group("4 · Polvo", polvo);
            g.Sticky("Trozos con forma del material",
                "Cada Estallar suelta CantidadTrozos mallas (MallaEscombro: concreto, astilla, terrón o esquirla) en una esfera chica "
                + "y las lanza con Velocity from Direction: FocoDireccion mezcla la dirección del evento con una al azar (la apertura "
                + "del cono). Giran, caen con Gravedad, rebotan en el plano del piso y se achican en el último 15 % de la vida. El "
                + "Shader Graph es SH-EL-02_Brasas: con CalorTrozos > 0 brillan al rojo.", trozos);
            g.Sticky("Fragmentos chicos",
                "Muchos quads chicos y rápidos con el Shader Graph propio PS-02_Fragmento (astilla procedural con facetas), del color "
                + "del material. Viven alrededor de un segundo, caen, rebotan poco y el viento los corre; la vista escribe su edad para "
                + "el desvanecido.", fragmentos);
            g.Sticky("Chispas del metal",
                "Sólo salen si CantidadChispas es mayor que 0: el metal siempre, cualquier material si la ráfaga viene caliente. Quads "
                + "aditivos VFX_Chispa, muy rápidos y de vida corta, con gravedad y rebote; se achican con la vida.", chispas);
            g.Sticky("Nube de polvo",
                "Quads VFX_Humo del color del material que salen despacio, frenan con Drag, suben apenas y se expanden con Size over "
                + "Life; el viento los arrastra. La cantidad, la densidad (alfa de ColorPolvo) y la vida (VidaPolvoMin a VidaPolvoMax, "
                + "de 2 a 4 s) dependen del material: mucha nube en concreto y tierra, poca en madera, metal y vidrio. La vista "
                + "sostiene EdadPolvo baja casi toda la vida para que VFX_Humo no la erosione antes de tiempo.", polvo);
            return g.Save();
        }

        // ------------------------------------------------------------------ apoyo

        /// <summary>
        /// Ruta completa del grafo de brasas de SH-EL-02. El paso 03 corre los builders por código y "PS-02" va antes que
        /// "SH-EL-02": si el grafo todavía no existe, se corre el builder de SH-EL-02 por la interfaz (sin depender de su
        /// clase). Lanza con un mensaje claro si igual falta.
        /// </summary>
        private static string EnsureBrasas(IGraphBuildContext context)
        {
            string full = Root + BrasasPath;
            if (AssetDatabase.LoadAssetAtPath<Shader>(full) != null)
            {
                return full;
            }

            foreach (Type type in TypeCache.GetTypesDerivedFrom<IEffectGraphBuilder>())
            {
                if (type.IsAbstract || type.GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }

                var builder = (IEffectGraphBuilder)Activator.CreateInstance(type);
                if (string.Equals(builder.EffectCode, BrasasEffectCode, StringComparison.Ordinal))
                {
                    context.Log.Info("PS-02: genera antes " + BrasasPath + " con " + type.Name + " (lo usa la salida de malla).");
                    builder.Build(context);
                    break;
                }
            }

            if (AssetDatabase.LoadAssetAtPath<Shader>(full) == null)
            {
                throw new InvalidOperationException("PS-02 necesita " + BrasasPath + " (SH-EL-02, agente A1) para la salida de malla "
                    + "de los trozos, y no existe: integrar SH-EL-02 antes que PS-02.");
            }

            return full;
        }

        /// <summary>Referencia exacta si está; si no, la primera que contiene <paramref name="fragment"/>; null si ninguna.</summary>
        private static string FindReference(string[] references, string exact, string fragment)
        {
            if (references == null)
            {
                return null;
            }

            for (int i = 0; i < references.Length; i++)
            {
                if (string.Equals(references[i], exact, StringComparison.Ordinal))
                {
                    return references[i];
                }
            }

            for (int i = 0; i < references.Length; i++)
            {
                if (references[i] != null && references[i].IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return references[i];
                }
            }

            return null;
        }
    }
}
