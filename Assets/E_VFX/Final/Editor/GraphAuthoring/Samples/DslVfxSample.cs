// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.GraphAuthoring.Samples
{
    /// <summary>
    /// Spike S2 del DSL de VFX: un Shader Graph Unlit transparente con Support VFX Graph (Shaders/_Muestras/DSL_ParticulaVfx)
    /// y un VFX (VFXGraphs/_Muestras/DSL_Chispas.vfx) con evento "Disparar" -> ráfaga -> Initialize (esfera, velocidad
    /// aleatoria, vida, tamaño, color) -> Update (gravedad, arrastre, colisión con plano) -> quads con ese grafo; una segunda
    /// columna con salida de mallas cuyo color sale del atributo del evento. Reporte: D:\Temp\vfx\out\reports\dsl_vfx.json.
    /// Batch: -executeMethod DaVinci.VFXFinal.GraphAuthoring.Samples.DslVfxSample.Run
    /// </summary>
    public static class DslVfxSample
    {
        public const string ShaderPath = DslSamples.Dir + "DSL_ParticulaVfx.shadergraph";
        public const string MeshShaderPath = DslSamples.Dir + "DSL_MallaVfx.shadergraph";
        public const string VfxDir = "Assets/E_VFX/Final/VFXGraphs/_Muestras/";
        public const string VfxPath = VfxDir + "DSL_Chispas.vfx";
        public const string EventName = "Disparar";

        [Serializable]
        sealed class FileReport
        {
            public string Unity;
            public string Graphics;
            public bool Ok;
            public string Exception;
            public SgReport Shader;
            public SgReport MeshShader;
            public VfxReport Vfx;
            public VfxReport Inspected;
            public int EditModeAliveParticles = -1;
            public DslCapture.Result EditModeCapture;
        }

        public static void Run()
        {
            int code = 0;
            var file = new FileReport { Unity = Application.unityVersion, Graphics = SystemInfo.graphicsDeviceType + " / " + SystemInfo.graphicsDeviceName };
            try
            {
                file.Shader = BuildShader();
                file.MeshShader = BuildMeshShader();
                file.Vfx = BuildVfx();
                file.Inspected = Vfx.Inspect(VfxPath);
                file.Ok = file.Shader.Errors == 0 && file.MeshShader.Errors == 0 && file.Vfx.Errors == 0 && file.Inspected.Errors == 0;
                DumpBlockCatalog(Path.Combine(DslSamples.ReportFolder, "dsl_vfx_blocks.txt"));
                DescribeContexts();
                try
                {
                    file.EditModeCapture = CaptureEditMode(out file.EditModeAliveParticles);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[DSL-VFX] captura en Edit mode: " + e.Message);
                }
            }
            catch (Exception e)
            {
                file.Ok = false;
                file.Exception = e.ToString();
                Debug.LogError("[DSL-VFX] " + e);
            }
            Directory.CreateDirectory(DslSamples.ReportFolder);
            File.WriteAllText(Path.Combine(DslSamples.ReportFolder, "dsl_vfx.json"), JsonUtility.ToJson(file, true));
            Debug.Log("[DSL-VFX] shader: " + file.Shader + " | vfx: " + file.Vfx + " | inspect: " + file.Inspected);
            if (file.Vfx != null) foreach (var m in file.Vfx.ErrorMessages) Debug.LogError("[DSL-VFX] error: " + m);
            code = file.Ok ? 0 : 10;
            Debug.Log("[DSL-VFX] DslVfxSample.Run termina con código " + code);
            EditorApplication.Exit(code);
        }

        public static SgReport BuildShader()
        {
            var g = Sg.NewGraph(ShaderPath, SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true).CastShadows(false)));
            SgProperty tint;
            using (g.Category("Dinámico (VFX)"))
                tint = g.Color("Color Particula", "_ColorParticula", new Color(4f, 2f, 0.6f, 1f), true);
            using (g.Group("1 · Disco suave"))
            {
                g.Sticky("Sprite sin textura",
                    "Distancia de la UV al centro del quad (Length de UV - 0,5) y Smoothstep invertido: un disco de borde suave. El VFX lo dibuja en cada partícula mirando a la cámara.");
                var centered = g.Node("SubtractNode").In("A", g.Node("UVNode").Out()).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                var dist = g.Node("LengthNode").In("In", centered.Out());
                var disk = g.Node("SmoothstepNode").In("Edge1", 0.5f).In("Edge2", 0.1f).In("In", dist.Out());
                var color = g.Node("MultiplyNode").In("A", tint.Port).In("B", disk.Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(disk.Out());
            }
            return g.Save();
        }

        /// <summary>Unlit opaco con Support VFX Graph para la salida de mallas: tinte por un sombreado falso según la normal
        /// (no depende de las UV de la malla).</summary>
        public static SgReport BuildMeshShader()
        {
            var g = Sg.NewGraph(MeshShaderPath, SgTarget.UrpUnlit(s => s.SupportVfxGraph(true)));
            SgProperty tint;
            using (g.Category("Dinámico (VFX)"))
                tint = g.Color("Color Particula", "_ColorParticula", new Color(0.6f, 1.2f, 3f, 1f), true);
            using (g.Group("1 · Sombreado falso"))
            {
                g.Sticky("Luz fija sin iluminación",
                    "Dot Product de la normal en mundo con una dirección fija, saturado y llevado a 0,3..1: las caras de cada cubo se distinguen sin usar luces ni UV. El tinte lo pone el VFX.");
                var normal = g.Node("NormalVectorNode");
                var dot = g.Node("DotProductNode").In("A", normal.Out()).In("B", new Vector4(0.4f, 0.8f, -0.45f, 0f));
                var lit = g.Node("SaturateNode").In("In", dot.Out());
                var shade = g.Node("RemapNode").In("In", lit.Out()).In("In Min Max", new Vector4(0f, 1f, 0f, 0f)).In("Out Min Max", new Vector4(0.3f, 1f, 0f, 0f));
                var color = g.Node("MultiplyNode").In("A", tint.Port).In("B", shade.Out());
                g.Fragment.BaseColor(color.Out());
            }
            return g.Save();
        }

        public static VfxReport BuildVfx()
        {
            var g = Vfx.NewGraph(VfxPath);
            var tint = g.Exposed("ColorChispa", VfxType.Color, new Color(4f, 2f, 0.6f, 1f), "Color HDR de las chispas (lo multiplica el Shader Graph).");
            var count = g.Exposed("CantidadRafaga", VfxType.Float, 300f, "Partículas por cada evento Disparar.");
            var fire = g.Event(EventName);

            var sparks = g.System("Chispas", 1024, VfxSpace.World)
                .SpawnBurst(count, fire)
                .Init("PositionSphere", ("arcSphere.sphere.radius", 0.2f))
                .InitRandom("velocity", new Vector3(-2.5f, 2.5f, -2.5f), new Vector3(2.5f, 6f, 2.5f))
                .InitRandom("lifetime", 1.5f, 2.5f)
                .InitSet("size", 0.07f)
                .InitSet("color", new Color(1f, 0.8f, 0.5f))
                .Update("Gravity", ("Force", new Vector3(0f, -9.81f, 0f)))
                .Update("Drag", ("dragCoefficient", 0.6f))
                .Update("CollisionPlane", ("Plane.position", Vector3.zero), ("Plane.normal", Vector3.up), ("Bounce", 0.45f), ("Friction", 0.1f))
                .OutputQuad(ShaderPath, VfxBlend.Additive, o => o.Set("_ColorParticula", tint));

            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var shards = g.System("Esquirlas", 128, VfxSpace.World)
                .SpawnBurst(24f, fire)
                .Init("PositionSphere", ("arcSphere.sphere.radius", 0.1f))
                .InitRandom("velocity", new Vector3(-1.5f, 3f, -1.5f), new Vector3(1.5f, 5f, 1.5f))
                .InitRandom("lifetime", 2f, 3f)
                .InitSet("size", 0.12f)
                .Update("Gravity", ("Force", new Vector3(0f, -9.81f, 0f)))
                .Update("CollisionPlane", ("Bounce", 0.3f), ("Friction", 0.3f))
                .OutputMesh(cube, MeshShaderPath, o => o.Set("_ColorParticula", new Color(0.6f, 1.2f, 3f, 1f)));

            g.Group("1 · Chispas", sparks);
            g.Group("2 · Esquirlas", shards);
            g.Sticky("Ráfaga de chispas",
                "El evento Disparar suelta CantidadRafaga partículas en una esfera chica, con velocidad aleatoria hacia arriba; la gravedad las baja, el arrastre las frena y rebotan contra el piso (plano y = 0).", sparks);
            g.Sticky("Esquirlas con color del evento",
                "Mismo evento, 24 cubos por disparo con salida de mallas (Cube incorporado de Unity) y un Shader Graph opaco propio; rebotan en el piso y se apagan entre 2 y 3 segundos.", shards);
            return g.Save();
        }

        /// <summary>Diagnóstico: settings y slots (con valor) de cada contexto del VFX de muestra, al log.</summary>
        static void DescribeContexts()
        {
            var graph = VfxCompat.ExistingGraph(UnityEditor.VFX.VisualEffectResource.GetResourceAtPath(VfxPath));
            if (graph == null) return;
            foreach (var ctx in graph.children)
            {
                if (!(ctx is UnityEditor.VFX.VFXContext c)) continue;
                var text = c.GetType().Name + " settings: " + string.Join(", ", VfxInternals.SettingValues(c)) + " | slots: ";
                foreach (var s in c.inputSlots) text += s.name + "=" + (s.value != null ? s.value.ToString() : "null") + (s.HasLink(true) ? "(enlazado)" : "") + "; ";
                Debug.Log("[DSL-VFX] contexto " + text);
            }
        }

        /// <summary>Lista de bloques del paquete con sus settings y slots por defecto (insumo de Docs/DSL_GRAFOS_VFX.md).</summary>
        static void DumpBlockCatalog(string path)
        {
            var lines = new List<string>();
            foreach (var t in VfxInternals.AllBlockTypes())
            {
                string slots;
                try
                {
                    var block = (UnityEditor.VFX.VFXBlock)ScriptableObject.CreateInstance(t);
                    slots = VfxInternals.SlotList(block);
                    UnityEngine.Object.DestroyImmediate(block);
                }
                catch (Exception e)
                {
                    slots = "(no se pudo instanciar: " + e.GetType().Name + ")";
                }
                lines.Add(t.Name + "\n  settings: " + string.Join(", ", VfxInternals.SettingNames(t)) + "\n  slots: " + slots);
            }
            lines.Sort(StringComparer.Ordinal);
            // Nombres de 14.0.8 que el DSL traduce en esta versión (VFX Graph 17.6: formas de PositionShape / CollisionShape).
            foreach (var alias in VfxCompat.LegacyAliasLines()) lines.Add("alias " + alias);
            File.WriteAllLines(path, lines);
        }

        /// <summary>Intento de simular y fotografiar en Edit mode (Simulate + Render). La prueba firme es el test de PlayMode.</summary>
        static DslCapture.Result CaptureEditMode(out int alive)
        {
            var asset = AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(VfxPath);
            var cam = DslCapture.NewStage(new Color(0.03f, 0.03f, 0.05f));
            cam.transform.position = new Vector3(0f, 1.6f, -5f);
            cam.transform.LookAt(new Vector3(0f, 1f, 0f));
            var go = new GameObject("VFX_Chispas");
            var vfx = go.AddComponent<VisualEffect>();
            vfx.visualEffectAsset = asset;
            vfx.Reinit();
            vfx.SendEvent(EventName);
            alive = 0;
            for (int i = 0; i < 30; i++)
            {
                vfx.Simulate(1f / 60f, 1);
                cam.Render();
                alive = Mathf.Max(alive, vfx.aliveParticleCount);
            }
            return DslCapture.Capture(cam, Path.Combine(DslSamples.EvidenceFolder, "DSL_Chispas_editmode.png"));
        }
    }
}
