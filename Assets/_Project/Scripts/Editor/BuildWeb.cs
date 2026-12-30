using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SP.EditorTools
{
    // Build para navegador (WebGL), pensado para subir a una pagina de juegos: comprimido con gzip y con el descompresor de respaldo,
    // para que ande en cualquier servidor sin configurar cabeceras. Los ajustes del proyecto quedan como estaban.
    //   -executeMethod SP.EditorTools.BuildWeb.Construir -salida ruta/carpeta
    public static class BuildWeb
    {
        public static void Construir()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-salida");
            var salida = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Builds/WebGL";
            var compresion = PlayerSettings.WebGL.compressionFormat;
            bool respaldo = PlayerSettings.WebGL.decompressionFallback;
            bool datos = PlayerSettings.WebGL.dataCaching;
            var ok = false;
            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true;
                PlayerSettings.WebGL.dataCaching = true;
                var s = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                    locationPathName = salida,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                }).summary;
                ok = s.result == BuildResult.Succeeded;
                Debug.Log($"[BuildWeb] Resultado: {s.result} | Errores: {s.totalErrors} | Tamaño: {s.totalSize / (1024 * 1024)} MB | Salida: {s.outputPath}");
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = compresion;
                PlayerSettings.WebGL.decompressionFallback = respaldo;
                PlayerSettings.WebGL.dataCaching = datos;
                AssetDatabase.SaveAssets();
            }
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
