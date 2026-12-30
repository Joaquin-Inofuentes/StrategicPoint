using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Player Linux minimo para la prueba en dos procesos (Tools/Linux/probar_red_local.sh).
    public static class ConstruirRedLocal
    {
        public const string Destino = "Logs/redlocal/player/redlocal.x86_64";

        // Player con una sola escena (la primera arranca sola): partidas de IA contra IA en paralelo, sin ocupar el Editor.
        // -executeMethod SP.EditorTools.ConstruirRedLocal.UnaEscena -escena SC_RTS -salida <archivo>
        public static void UnaEscena()
        {
            var a = System.Environment.GetCommandLineArgs();
            string Valor(string n) { int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
            string ruta = null;
            foreach (var s in EditorBuildSettings.scenes) if (System.IO.Path.GetFileNameWithoutExtension(s.path) == Valor("-escena")) ruta = s.path;
            SinShaders.Activo = true;
            var r = BuildPipeline.BuildPlayer(new[] { ruta }, Valor("-salida"), BuildTarget.StandaloneLinux64, BuildOptions.None);
            Debug.Log($"[RedLocal] build {r.summary.result}, {ruta}, {r.summary.totalErrors} errores");
            EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        public static void Construir()
        {
            var escenas = new System.Collections.Generic.List<string> { "SC_MainMenu", "SC_Loading" };
            for (int i = 0; i < SP.Red.CampanaEnRed.Cantidad; i++) escenas.Add(SP.Red.CampanaEnRed.Escena(SP.Red.CampanaEnRed.Partida(i)));
            for (int i = 1; i <= ModoZombi.CantidadDeCapitulos; i++) escenas.Add(ModoZombi.Escena(i));
            foreach (var a in MenuDeOlas.Arenas) escenas.Add(MenuDeOlas.Escena(a));
            var rutas = new System.Collections.Generic.List<string>();
            foreach (var s in EditorBuildSettings.scenes)
                if (s.enabled && escenas.Contains(System.IO.Path.GetFileNameWithoutExtension(s.path))) rutas.Add(s.path);
            rutas.Sort((a, b) => (b.Contains("SC_MainMenu") ? 1 : 0) - (a.Contains("SC_MainMenu") ? 1 : 0));   // el menu primero
            SinShaders.Activo = true;
            var r = BuildPipeline.BuildPlayer(rutas.ToArray(), Destino, BuildTarget.StandaloneLinux64, BuildOptions.None);
            Debug.Log($"[RedLocal] build {r.summary.result}, {rutas.Count} escenas, {r.summary.totalErrors} errores");
            EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }

    // El player de prueba corre sin graficos: las variantes de shaders de la campana tardan horas en compilar y aca no se usan.
    sealed class SinShaders : UnityEditor.Build.IPreprocessShaders, UnityEditor.Build.IPreprocessComputeShaders
    {
        public static bool Activo;
        public int callbackOrder => int.MaxValue;
        public void OnProcessShader(Shader shader, UnityEditor.Rendering.ShaderSnippetData parte, System.Collections.Generic.IList<UnityEditor.Rendering.ShaderCompilerData> variantes)
        { if (Activo) variantes.Clear(); }
        public void OnProcessComputeShader(ComputeShader shader, string nucleo, System.Collections.Generic.IList<UnityEditor.Rendering.ShaderCompilerData> variantes)
        { if (Activo) variantes.Clear(); }
    }
}
