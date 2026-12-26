// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.GraphAuthoring.Samples;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>
    /// Entradas batch de los grafos compartidos.
    /// <c>-executeMethod DaVinci.VFXFinal.Editor.Shared.SharedBatch.BuildSubGraphs</c>: genera los 13 SGS_*, arma un grafo de
    /// muestra que usa cinco de ellos, lo renderiza y escribe D:\Temp\vfx\out\reports\dsl_shared.json. Sale con 0 si todo importa sin errores.
    /// <c>-executeMethod DaVinci.VFXFinal.Editor.Shared.SharedBatch.BuildParticleGraphs</c>: VFX_Fuego, VFX_Humo y VFX_Chispa.
    /// </summary>
    public static class SharedBatch
    {
        public const string SamplePath = "Assets/E_VFX/Final/Shaders/_Muestras/DSL_UsaCompartidos.shadergraph";
        // G1 (C-13): -vfxReports respetado (DslSamples.ReportFolder / EvidenceFolder); sin él, las rutas de siempre.
        static string ReportPath => Path.Combine(DslSamples.ReportFolder, "dsl_shared.json");

        [Serializable]
        sealed class Report
        {
            public bool Ok;
            public string Exception;
            public List<SgReport> SubGraphs = new List<SgReport>();
            public SgReport Sample;
            public DslCapture.Result SampleCapture;
            public List<SgReport> ParticleGraphs = new List<SgReport>();
        }

        sealed class DebugLog : ILog
        {
            public int ErrorCount;
            public void Info(string message) { Debug.Log(message); }
            public void Warn(string message) { Debug.LogWarning(message); }
            public void Error(string message) { ErrorCount++; Debug.LogError(message); }
        }

        public static void BuildSubGraphs()
        {
            var report = new Report();
            int code = 0;
            try
            {
                var log = new DebugLog();
                SharedSubGraphs.BuildAll(log);
                foreach (var name in SharedSubGraphs.All) report.SubGraphs.Add(Sg.Inspect(SharedSubGraphs.PathOf(name)));
                report.Sample = BuildSample();
                report.SampleCapture = CaptureSample();
                report.Ok = log.ErrorCount == 0 && report.Sample.Errors == 0 && !report.SampleCapture.LooksBroken;
                foreach (var r in report.SubGraphs) if (r.Errors > 0) report.Ok = false;
                code = report.Ok ? 0 : 10;
            }
            catch (Exception e)
            {
                report.Exception = e.ToString();
                Debug.LogError("[SharedBatch] " + e);
                code = 10;
            }
            Write(report);
            Debug.Log("[SharedBatch] BuildSubGraphs termina con código " + code);
            EditorApplication.Exit(code);
        }

        public static void BuildParticleGraphs()
        {
            var report = new Report();
            int code = 0;
            try
            {
                var log = new DebugLog();
                SharedParticleGraphs.BuildAll(log);
                foreach (var p in SharedParticleGraphs.Paths) report.ParticleGraphs.Add(Sg.Inspect(p));
                report.Ok = log.ErrorCount == 0;
                foreach (var r in report.ParticleGraphs) if (r.Errors > 0) report.Ok = false;
                code = report.Ok ? 0 : 10;
            }
            catch (Exception e)
            {
                report.Exception = e.ToString();
                Debug.LogError("[SharedBatch] " + e);
                code = 10;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(Path.Combine(DslSamples.ReportFolder, "dsl_particles.json"), JsonUtility.ToJson(report, true));
            Debug.Log("[SharedBatch] BuildParticleGraphs termina con código " + code);
            EditorApplication.Exit(code);
        }

        static void Write(Report report)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
        }

        /// <summary>Lit de muestra con SGS_UVMundoXZ, SGS_RuidoFBM, SGS_GrietasVoronoi, SGS_RampaCalor y SGS_Parpadeo.</summary>
        public static SgReport BuildSample()
        {
            var g = Sg.NewGraph(SamplePath, SgTarget.UrpLit(s => s.Opaque()));
            SgProperty heat, scale;
            using (g.Category("Dinámico (código)")) heat = g.Range("Calor", "_Calor", 0.8f, 0f, 1f);
            using (g.Category("Superficie")) scale = g.Float("Escala Grietas", "_EscalaGrietas", 3f);

            SgPort uvMundo, ruido;
            using (g.Group("1 · Coordenadas y ruido"))
            {
                g.Sticky("Subgraphs compartidos", "SGS_UVMundoXZ da UV desde la posición de mundo; SGS_RuidoFBM suma tres octavas de Gradient Noise sobre esas UV.");
                uvMundo = g.SubGraph(SharedSubGraphs.PathOf(SharedSubGraphs.UVMundoXZ), ("Escala", scale.Port));
                ruido = g.SubGraph(SharedSubGraphs.PathOf(SharedSubGraphs.RuidoFBM), ("Coordenadas UV", uvMundo), ("Escala", g.Constant(6f)));
            }
            SgNode grietas;
            using (g.Group("2 · Grietas"))
            {
                g.Sticky("Grietas Voronoi", "SGS_GrietasVoronoi marca con 1 los bordes de las celdas; el ruido ensucia el resultado para que las grietas no sean perfectas.");
                grietas = g.SubGraphNode(SharedSubGraphs.PathOf(SharedSubGraphs.GrietasVoronoi), ("Coordenadas UV", uvMundo), ("Densidad", g.Constant(4f)));
            }
            using (g.Group("3 · Brasa en las grietas"))
            {
                g.Sticky("Calor y parpadeo", "SGS_RampaCalor pasa Calor x grieta x ruido a color HDR y SGS_Parpadeo lo hace titilar; va a Emission. La base es roca oscura.");
                var m1 = g.Node("MultiplyNode").In("A", grietas.Out("Grietas")).In("B", heat.Port);
                var m2 = g.Node("MultiplyNode").In("A", m1.Out()).In("B", ruido);
                var mask = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", m2.Out()).In("B", 2f).Out());
                var color = g.SubGraph(SharedSubGraphs.PathOf(SharedSubGraphs.RampaCalor), ("Calor", mask.Out()), ("Intensidad", g.Constant(6f)));
                var flick = g.SubGraph(SharedSubGraphs.PathOf(SharedSubGraphs.Parpadeo), ("Intensidad", g.Constant(0.4f)));
                var emis = g.Node("MultiplyNode").In("A", color).In("B", flick);
                var baseCol = g.Node("MultiplyNode").In("A", ruido).In("B", new Vector4(0.25f, 0.22f, 0.2f, 1f));
                g.Fragment.BaseColor(baseCol.Out());
                g.Fragment.Emission(emis.Out());
                g.Fragment.Smoothness(g.Constant(0.15f));
            }
            return g.Save();
        }

        static DslCapture.Result CaptureSample()
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(SamplePath);
            var mat = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var cam = DslCapture.NewStage(new Color(0.22f, 0.24f, 0.28f));
                DslCapture.Primitive(PrimitiveType.Sphere, mat, Vector3.zero, Vector3.one * 1.4f);
                return DslCapture.Capture(cam, Path.Combine(DslSamples.EvidenceFolder, "DSL_UsaCompartidos.png"));
            }
            finally
            {
                Object.DestroyImmediate(mat);
            }
        }
    }
}
