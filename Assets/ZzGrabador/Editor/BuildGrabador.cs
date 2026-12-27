using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.EditorTools
{
    // Build de Linux SOLO para grabar: una sola API grafica (OpenGL, la que dibuja llvmpipe bajo Xvfb). Con Vulkan y OpenGL juntos las
    // variantes de shader se compilan dos veces y el primer build tarda horas. Los ajustes del proyecto quedan como estaban.
    //   -executeMethod SP.EditorTools.BuildGrabador.Linux -salida ruta/StrategicPoint.x86_64
    public static class BuildGrabador
    {
        public static void Linux()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-salida");
            var salida = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Builds/Linux64/StrategicPoint.x86_64";
            const BuildTarget destino = BuildTarget.StandaloneLinux64;
            bool automatico = PlayerSettings.GetUseDefaultGraphicsAPIs(destino);
            var antes = PlayerSettings.GetGraphicsAPIs(destino);
            var ok = false;
            try
            {
                PlayerSettings.SetUseDefaultGraphicsAPIs(destino, false);
                PlayerSettings.SetGraphicsAPIs(destino, new[] { GraphicsDeviceType.OpenGLCore });
                var s = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                    locationPathName = salida,
                    target = destino,
                    options = BuildOptions.None
                }).summary;
                ok = s.result == BuildResult.Succeeded;
                Debug.Log($"[BuildGrabador] Resultado: {s.result} | Errores: {s.totalErrors} | Salida: {s.outputPath}");
            }
            finally
            {
                PlayerSettings.SetGraphicsAPIs(destino, antes);
                PlayerSettings.SetUseDefaultGraphicsAPIs(destino, automatico);
                AssetDatabase.SaveAssets();
            }
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
