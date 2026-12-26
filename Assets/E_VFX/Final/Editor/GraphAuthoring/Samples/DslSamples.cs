// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.GraphAuthoring.Samples
{
    /// <summary>
    /// Spike S1: genera los grafos de muestra en Shaders/_Muestras/, los importa, renderiza cada material y escribe
    /// D:\Temp\vfx\out\reports\dsl_samples.json. Batch: -executeMethod DaVinci.VFXFinal.GraphAuthoring.Samples.DslSamples.Run
    /// </summary>
    public static class DslSamples
    {
        public const string Dir = "Assets/E_VFX/Final/Shaders/_Muestras/";
        public const string ReportDir = @"D:\Temp\vfx\out\reports";
        public const string EvidenceDir = @"D:\Temp\vfx\evidencia\dsl";

        // G1 (C-13, PED-G1-07): con -vfxReports <carpeta>, los reportes van a esa carpeta y las fotos a <carpeta>\dsl
        // (antes pisaban la evidencia de Fase 1); sin el argumento, las rutas de siempre.
        /// <summary>Carpeta de reportes del DSL: <c>-vfxReports</c> si se pasó; si no, <see cref="ReportDir"/>.</summary>
        public static string ReportFolder => ReportsArgument() ?? ReportDir;

        /// <summary>Carpeta de fotos del DSL: <c>&lt;-vfxReports&gt;\dsl</c> si se pasó; si no, <see cref="EvidenceDir"/>.</summary>
        public static string EvidenceFolder
        {
            get
            {
                string reports = ReportsArgument();
                return reports == null ? EvidenceDir : Path.Combine(reports, "dsl");
            }
        }

        private static string ReportsArgument()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], "-vfxReports", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(args[i + 1]))
                {
                    return args[i + 1];
                }
            }

            return null;
        }

        public const string LitPath = Dir + "DSL_LitOndulado.shadergraph";
        public const string SubPath = Dir + "SGM_Ondas.shadersubgraph";
        public const string UsesSubPath = Dir + "DSL_UsaSubgraph.shadergraph";
        public const string AdditivePath = Dir + "DSL_UnlitAditivo.shadergraph";
        public const string FullscreenPath = Dir + "DSL_FullscreenTinte.shadergraph";
        public const string DecalPath = Dir + "DSL_DecalMancha.shadergraph";
        public const string XRayPath = Dir + "DSL_UnlitRayosX.shadergraph";

        [Serializable]
        public sealed class Entry
        {
            public string Name;
            public string Path;
            public bool Ok;
            public string Exception;
            public SgReport Report;
            public DslCapture.Result Capture;
        }

        [Serializable]
        sealed class FileReport
        {
            public string Unity;
            public string Graphics;
            public int TotalShaderErrors;
            public int Failures;
            public List<Entry> Samples = new List<Entry>();
        }

        public static void Run()
        {
            int code = 0;
            try
            {
                var entries = BuildAll();
                code = WriteReport("dsl_samples.json", entries);
                DslNodeCatalog.Dump(Path.Combine(ReportFolder, "dsl_nodes.json"));
            }
            catch (Exception e)
            {
                Debug.LogError("[DSL] " + e);
                code = 1;
            }
            Debug.Log("[DSL] DslSamples.Run termina con código " + code);
            EditorApplication.Exit(code);
        }

        public static List<Entry> BuildAll()
        {
            var list = new List<Entry>
            {
                Try("Lit opaco con desplazamiento", LitPath, BuildLit),
                Try("Subgraph propio", SubPath, BuildSubGraph),
            };
            list.Add(Try("Grafo que usa el subgraph", UsesSubPath, BuildUsesSubGraph));
            list.Add(Try("Unlit transparente aditivo", AdditivePath, BuildAdditive));
            list.Add(Try("Fullscreen con mezcla alfa", FullscreenPath, BuildFullscreen));
            list.Add(Try("Decal", DecalPath, BuildDecal));
            list.Add(Try("Unlit ZTest Greater", XRayPath, BuildXRay));

            CaptureAll(list);
            return list;
        }

        internal static int WriteReport(string fileName, List<Entry> entries)
        {
            var file = new FileReport
            {
                Unity = Application.unityVersion,
                Graphics = SystemInfo.graphicsDeviceType + " / " + SystemInfo.graphicsDeviceName,
                Samples = entries,
            };
            foreach (var e in entries)
            {
                if (e.Report != null) file.TotalShaderErrors += e.Report.Errors;
                if (!e.Ok || (e.Report != null && e.Report.Errors > 0) || (e.Capture != null && e.Capture.LooksBroken)) file.Failures++;
            }
            Directory.CreateDirectory(ReportFolder);
            File.WriteAllText(Path.Combine(ReportFolder, fileName), JsonUtility.ToJson(file, true));
            foreach (var e in entries)
                Debug.Log("[DSL] " + (e.Ok ? "OK  " : "FALLA ") + e.Name + " -> " + (e.Report != null ? e.Report.ToString() : e.Exception)
                    + (e.Capture != null ? " | captura magenta " + e.Capture.MagentaFraction.ToString("0.000") + " lum " + e.Capture.MeanLuminance.ToString("0.000") + " sd " + e.Capture.LuminanceStdDev.ToString("0.000") : ""));
            Debug.Log("[DSL] errores de shader: " + file.TotalShaderErrors + ", fallas: " + file.Failures);
            return file.Failures == 0 ? 0 : 10;
        }

        internal static Entry Try(string name, string path, Func<SgReport> build)
        {
            var e = new Entry { Name = name, Path = path };
            try
            {
                e.Report = build();
                e.Ok = e.Report.Errors == 0;
            }
            catch (Exception ex)
            {
                e.Ok = false;
                e.Exception = ex.ToString();
                Debug.LogError("[DSL] " + name + ": " + ex);
            }
            return e;
        }

        // ------------------------------------------------------------------ 1. Lit opaco
        public static SgReport BuildLit()
        {
            var g = Sg.NewGraph(LitPath, SgTarget.UrpLit(s => s.Opaque()));
            SgProperty color, amp, speed;
            using (g.Category("Superficie")) color = g.Color("Color Base", "_ColorBase", new Color(0.15f, 0.55f, 0.95f), false);
            using (g.Category("Animación"))
            {
                amp = g.Range("Amplitud Onda", "_AmplitudOnda", 0.08f, 0f, 0.4f);
                speed = g.Float("Velocidad Onda", "_VelocidadOnda", 2f);
            }

            SgNode sine;
            using (g.Group("1 · Onda en el tiempo"))
            {
                g.Sticky("Onda senoidal",
                    "El seno de (tiempo x velocidad + altura x 8) da una onda que recorre la malla de abajo hacia arriba; vale entre -1 y 1.");
                var time = g.Node("TimeNode");
                var pos = g.Node("PositionNode").Set("space", "Object");
                var split = g.Node("SplitNode").In("In", pos.Out());
                var t = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", speed.Port);
                var h = g.Node("MultiplyNode").In("A", split.Out("G")).In("B", 8f);
                var phase = g.Node("AddNode").In("A", t.Out()).In("B", h.Out());
                sine = g.Node("SineNode").In("In", phase.Out());
            }
            using (g.Group("2 · Desplazamiento de vértices"))
            {
                g.Sticky("Empuje por la normal",
                    "Cada vértice se mueve sobre su normal (espacio objeto) según la onda por la amplitud; el resultado va al bloque Position.");
                var k = g.Node("MultiplyNode").In("A", sine.Out()).In("B", amp.Port);
                var n = g.Node("NormalVectorNode").Set("space", "Object");
                var off = g.Node("MultiplyNode").In("A", n.Out()).In("B", k.Out());
                var p = g.Node("PositionNode").Set("space", "Object");
                var sum = g.Node("AddNode").In("A", p.Out()).In("B", off.Out());
                g.Vertex.Position(sum.Out());
            }
            using (g.Group("3 · Color"))
            {
                g.Sticky("Superficie", "Color base desde la propiedad expuesta y suavidad fija.");
                g.Fragment.BaseColor(color.Port);
                g.Fragment.Smoothness(g.Constant(0.45f));
            }
            return g.Save();
        }

        // ------------------------------------------------------------------ 2. Subgraph propio
        public static SgReport BuildSubGraph()
        {
            var g = Sg.NewSubGraph(SubPath);
            SgProperty freq, speed;
            using (g.Category("Entradas"))
            {
                freq = g.Float("Frecuencia", "_Frecuencia", 6f);
                speed = g.Float("Velocidad", "_Velocidad", 1f);
            }
            using (g.Group("1 · Bandas animadas"))
            {
                g.Sticky("Bandas", "Seno de (U x frecuencia + tiempo x velocidad) llevado de [-1, 1] a [0, 1]. Sine no se vio en cursada: produce bandas periódicas.");
                var uv = g.Node("UVNode");
                var split = g.Node("SplitNode").In("In", uv.Out());
                var a = g.Node("MultiplyNode").In("A", split.Out("R")).In("B", freq.Port);
                var time = g.Node("TimeNode");
                var b = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", speed.Port);
                var sum = g.Node("AddNode").In("A", a.Out()).In("B", b.Out());
                var sin = g.Node("SineNode").In("In", sum.Out());
                var half = g.Node("MultiplyNode").In("A", sin.Out()).In("B", 0.5f);
                var onda = g.Node("AddNode").In("A", half.Out()).In("B", 0.5f);
                var inv = g.Node("OneMinusNode").In("In", onda.Out());
                g.Output("Onda", onda.Out());
                g.Output("Inversa", inv.Out());
            }
            return g.Save();
        }

        public static SgReport BuildUsesSubGraph()
        {
            var g = Sg.NewGraph(UsesSubPath, SgTarget.UrpUnlit(s => s.Opaque()));
            SgProperty a, b, speed;
            using (g.Category("Superficie"))
            {
                a = g.Color("Color Claro", "_ColorClaro", new Color(1f, 0.85f, 0.3f), false);
                b = g.Color("Color Oscuro", "_ColorOscuro", new Color(0.4f, 0.05f, 0.35f), false);
            }
            using (g.Category("Animación")) speed = g.Float("Velocidad Bandas", "_VelocidadBandas", 1.5f);
            using (g.Group("1 · Bandas del subgraph"))
            {
                g.Sticky("Subgraph propio", "SGM_Ondas devuelve dos salidas por nombre: Onda e Inversa. Acá se usa Onda para mezclar los colores.");
                var sub = g.SubGraphNode(SubPath, ("Frecuencia", g.Constant(14f)), ("Velocidad", speed.Port));
                var mix = g.Node("LerpNode").In("A", b.Port).In("B", a.Port).In("T", sub.Out("Onda"));
                g.Fragment.BaseColor(mix.Out());
            }
            return g.Save();
        }

        // ------------------------------------------------------------------ 3. Unlit transparente aditivo
        public static SgReport BuildAdditive()
        {
            var g = Sg.NewGraph(AdditivePath, SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).TwoSided(false)));
            SgProperty glow, power;
            using (g.Category("Superficie"))
            {
                glow = g.Color("Color Brillo", "_ColorBrillo", new Color(0.3f, 1.4f, 2.2f), true);
                power = g.Range("Potencia Borde", "_PotenciaBorde", 2.5f, 0.5f, 8f);
            }
            using (g.Group("1 · Halo por Fresnel"))
            {
                g.Sticky("Fresnel", "Fresnel Effect no se vio en cursada: vale 1 en los bordes (normal perpendicular a la vista) y 0 al centro; arma un halo aditivo.");
                var fr = g.Node("FresnelNode").In("Power", power.Port);
                var col = g.Node("MultiplyNode").In("A", glow.Port).In("B", fr.Out());
                g.Fragment.BaseColor(col.Out());
                g.Fragment.Alpha(fr.Out());
            }
            return g.Save();
        }

        // ------------------------------------------------------------------ 4. Fullscreen alfa
        public static SgReport BuildFullscreen()
        {
            var g = Sg.NewGraph(FullscreenPath, SgTarget.UrpFullscreen(SgFullscreenBlend.Alpha));
            SgProperty tint, opacity;
            using (g.Category("Superficie"))
            {
                tint = g.Color("Color Tinte", "_ColorTinte", new Color(1f, 0.55f, 0.2f), false);
                opacity = g.Range("Opacidad", "_Opacidad", 0.6f, 0f, 1f);
            }
            using (g.Group("1 · Color de cámara invertido"))
            {
                g.Sticky("URP Sample Buffer", "Lee el color de la cámara (Blit Source), lo invierte con One Minus y lo tiñe; se mezcla por alfa con la imagen.");
                var buf = g.Node("UniversalSampleBufferNode").Set("bufferType", "BlitSource");
                var inv = g.Node("OneMinusNode").In("In", buf.Out("Output"));
                var col = g.Node("MultiplyNode").In("A", inv.Out()).In("B", tint.Port);
                g.Fragment.BaseColor(col.Out());
                g.Fragment.Alpha(opacity.Port);
            }
            return g.Save();
        }

        // ------------------------------------------------------------------ 5. Decal
        public static SgReport BuildDecal()
        {
            var g = Sg.NewGraph(DecalPath, SgTarget.UrpDecal());
            SgProperty color, smooth;
            using (g.Category("Superficie"))
            {
                color = g.Color("Color Mancha", "_ColorMancha", new Color(0.25f, 0.02f, 0.02f), false);
                smooth = g.Range("Suavidad Mancha", "_SuavidadMancha", 0.85f, 0f, 1f);
            }
            SgNode mask;
            using (g.Group("1 · Máscara radial"))
            {
                g.Sticky("Distancia al centro", "Length no se vio en cursada: mide la distancia del UV al centro; Smoothstep la vuelve una mancha redonda de borde suave.");
                var uv = g.Node("UVNode");
                var c = g.Node("SubtractNode").In("A", uv.Out()).In("B", new Vector4(0.5f, 0.5f, 0f, 0f));
                var len = g.Node("LengthNode").In("In", c.Out());
                mask = g.Node("SmoothstepNode").In("Edge1", 0.5f).In("Edge2", 0.35f).In("In", len.Out());
            }
            using (g.Group("2 · Salidas del decal"))
            {
                g.Sticky("Decal", "Afecta color base, normal y suavidad; la máscara recorta las tres.");
                g.Fragment.BaseColor(color.Port);
                g.Fragment.Alpha(mask.Out());
                g.Fragment.NormalTS(g.Constant(new Vector4(0f, 0f, 1f, 0f)));
                g.Fragment.Set("NormalAlpha", mask.Out());
                g.Fragment.Smoothness(smooth.Port);
                g.Fragment.Set("MAOSAlpha", mask.Out());
            }
            return g.Save();
        }

        // ------------------------------------------------------------------ 6. ZTest Greater
        public static SgReport BuildXRay()
        {
            var g = Sg.NewGraph(XRayPath, SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).ZTest(SgZTest.Greater).ZWrite(SgZWrite.Off).CastShadows(false)));
            SgProperty color;
            using (g.Category("Superficie")) color = g.Color("Color Silueta", "_ColorSilueta", new Color(1f, 0.85f, 0.1f, 0.75f), false);
            using (g.Group("1 · Silueta detrás de muros"))
            {
                g.Sticky("ZTest Greater", "Sólo se dibuja donde hay algo más cerca de la cámara: la silueta aparece a través de la pared.");
                var split = g.Node("SplitNode").In("In", color.Port);
                g.Fragment.BaseColor(color.Port);
                g.Fragment.Alpha(split.Out("A"));
            }
            return g.Save();
        }

        // ------------------------------------------------------------------ capturas
        static void CaptureAll(List<Entry> list)
        {
            Directory.CreateDirectory(EvidenceFolder);
            foreach (var e in list)
            {
                if (!e.Ok) continue;
                try { e.Capture = CaptureOne(e.Path); }
                catch (Exception ex) { Debug.LogError("[DSL] captura " + e.Name + ": " + ex); e.Capture = new DslCapture.Result { Note = "excepción: " + ex.Message, LooksBroken = true }; }
            }
        }

        /// <summary>Datos del shader importado (subshader activo, pases y LightMode) y mensajes después de renderizar.</summary>
        static string Diagnose(string path, Shader shader, Material mat)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("isSupported=").Append(shader.isSupported).Append(" passCount=").Append(shader.passCount).Append(" matPasses=").Append(mat.passCount);
            try
            {
                var data = ShaderUtil.GetShaderData(shader);
                sb.Append(" subshaders=").Append(data.SubshaderCount).Append(" activo=").Append(data.ActiveSubshaderIndex);
                var active = data.ActiveSubshader;
                if (active != null)
                    for (int i = 0; i < active.PassCount; i++)
                        sb.Append(" [").Append(active.GetPass(i).Name).Append(":").Append(active.GetPass(i).FindTagValue(new UnityEngine.Rendering.ShaderTagId("LightMode")).name).Append("]");
            }
            catch (Exception e) { sb.Append(" shaderData:").Append(e.Message); }
            foreach (var m in ShaderUtil.GetShaderMessages(shader)) sb.Append(" | ").Append(m.severity).Append(": ").Append(m.message);
            try
            {
                var dir = Path.Combine(ReportFolder, "dsl_gen");
                Directory.CreateDirectory(dir);
                var text = UnityEditor.ShaderGraph.ShaderGraphImporter.GetShaderText(path, out _, null, out _);
                File.WriteAllText(Path.Combine(dir, Path.GetFileNameWithoutExtension(path) + ".shader"), text);
            }
            catch (Exception e) { sb.Append(" gen:").Append(e.Message); }
            Debug.Log("[DSL] diagnóstico " + path + ": " + sb);
            return sb.ToString();
        }

        static DslCapture.Result CaptureOne(string path)
        {
            if (path.EndsWith(".shadersubgraph")) return null;
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (shader == null) throw new InvalidOperationException("sin shader");
            var mat = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            var png = Path.Combine(EvidenceFolder, Path.GetFileNameWithoutExtension(path) + ".png");
            try
            {
                if (path == FullscreenPath)
                {
                    var src = DslCapture.Checker(256, new Color(0.1f, 0.35f, 0.9f), new Color(0.95f, 0.95f, 0.95f));
                    var r = DslCapture.CaptureFullscreen(mat, src, new Color(0.2f, 0.2f, 0.2f), png);
                    Object.DestroyImmediate(src);
                    r.Note = "Fullscreen dibujado con DrawProcedural sobre un damero como _BlitTexture";
                    return r;
                }
                if (path == DecalPath)
                    return new DslCapture.Result { Note = "Decal: sin captura (necesita la DecalRendererFeature del renderer de WP-17); sólo se verifica la importación", LooksBroken = false };

                var cam = DslCapture.NewStage(new Color(0.22f, 0.24f, 0.28f));
                var floorMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.55f, 0.55f, 0.55f), hideFlags = HideFlags.HideAndDontSave };
                if (path == XRayPath)
                {
                    DslCapture.Primitive(PrimitiveType.Cube, floorMat, new Vector3(0f, 0f, -0.6f), new Vector3(0.9f, 1.6f, 0.15f));
                    DslCapture.Primitive(PrimitiveType.Sphere, mat, new Vector3(0f, 0f, 0.4f), Vector3.one * 1.3f);
                }
                else
                {
                    DslCapture.Primitive(PrimitiveType.Sphere, mat, Vector3.zero, Vector3.one * 1.4f);
                }
                var res = DslCapture.Capture(cam, png);
                Object.DestroyImmediate(floorMat);
                res.Note = Diagnose(path, shader, mat);
                return res;
            }
            finally
            {
                Object.DestroyImmediate(mat);
            }
        }
    }
}
