using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // TransporteFusion.cs esta detras de SP_FUSION y el SDK no se versiona: sin esto, un cambio en ITransporte lo rompe y nadie se entera.
    public static partial class ChecksCoherencia
    {
        [Coherencia("TOT-RED-FUSION-COMPILA el transporte de Photon compila con el codigo de hoy (firmas propias; y contra el SDK si esta instalado)")]
        static string RedFusionCompila()
        {
            const string fuente = "Assets/_Project/Scripts/Red/Fusion/TransporteFusion.cs", canal = "Assets/_Project/Scripts/Red/Fusion/CanalFusion.cs", firmas = "Tools/Online/firmas_fusion/Fusion.cs";
            var falla = CompilarFusion(new[] { fuente, canal, firmas }, null);
            if (falla != null) return "con las firmas: " + falla;
            // Que la prueba pueda fallar: con una firma de menos tiene que quejarse.
            string recortada = Path.Combine(Path.GetTempPath(), "sp_firmas_recortadas.cs");
            File.WriteAllText(recortada, File.ReadAllText(firmas).Replace("public int ReliableDataSendRate { get; set; }", ""));
            falla = CompilarFusion(new[] { fuente, canal, recortada }, null);
            File.Delete(recortada);
            if (falla == null || !falla.Contains("ReliableDataSendRate")) return "no detecta una firma que falta: " + falla;
            if (!Directory.Exists("Assets/Photon/Fusion/Assemblies")) return null;
            var sdk = new List<string>();
            foreach (var d in Directory.GetFiles("Assets/Photon", "*.dll", SearchOption.AllDirectories))
                if (!d.Contains("Editor") && !d.Contains("CodeGen") && !d.Contains("Metro") && !Path.GetFileName(d).StartsWith("nanosockets")) sdk.Add(d);
            foreach (var d in Directory.GetFiles("Library/ScriptAssemblies", "Fusion*.dll")) if (!d.Contains("Editor") && !d.Contains("CodeGen")) sdk.Add(d);
            falla = CompilarFusion(new[] { fuente, canal }, sdk);
            return falla != null ? "con el SDK instalado: " + falla : null;
        }

        static string CompilarFusion(string[] fuentes, List<string> sdk)
        {
            string raiz = Path.Combine(EditorApplication.applicationContentsPath, "DotNetSdk");
            string dotnet = Path.Combine(raiz, Application.platform == RuntimePlatform.WindowsEditor ? "dotnet.exe" : "dotnet");
            var csc = Directory.Exists(raiz) ? Directory.GetFiles(Path.Combine(raiz, "sdk"), "csc.dll", SearchOption.AllDirectories) : new string[0];
            if (csc.Length == 0) return "no encuentro el compilador de Unity en " + raiz;
            var l = new List<string> { "-nologo", "-noconfig", "-nostdlib", "-target:library", "-define:SP_FUSION", "-nowarn:0436,1701,1702", "-out:\"" + Path.Combine(Path.GetTempPath(), "sp_fusion_prueba.dll") + "\"" };
            var refs = new HashSet<string>();
            void Ref(string f) { if (refs.Add(Path.GetFileName(f))) l.Add("-r:\"" + Path.GetFullPath(f) + "\""); }
            if (sdk != null) foreach (var d in sdk) Ref(d);
            Ref("Library/ScriptAssemblies/Assembly-CSharp.dll");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                if (a.IsDynamic || string.IsNullOrEmpty(a.Location)) continue;
                string n = a.GetName().Name;
                if (n == "mscorlib" || n == "netstandard" || n == "System" || n == "System.Core" || (n.StartsWith("UnityEngine") && !n.Contains("Editor"))) Ref(a.Location);
            }
            foreach (var f in fuentes) l.Add("\"" + Path.GetFullPath(f) + "\"");
            string rsp = Path.Combine(Path.GetTempPath(), "sp_fusion_prueba.rsp");
            File.WriteAllLines(rsp, l);
            var info = new System.Diagnostics.ProcessStartInfo(dotnet, $"\"{csc[0]}\" \"@{rsp}\"") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
            using var p = System.Diagnostics.Process.Start(info);
            string salida = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
            p.WaitForExit();
            if (p.ExitCode == 0) return null;
            foreach (var r in salida.Split('\n')) if (r.Contains("error")) return r.Trim();
            return "el compilador salio con " + p.ExitCode;
        }
    }
}
