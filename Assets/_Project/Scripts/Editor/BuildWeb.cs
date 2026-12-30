using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SP.EditorTools
{
    // Build para navegador (WebGL), pensado para subir a una pagina de juegos: comprimido con gzip y con el descompresor de respaldo,
    // para que ande en cualquier servidor sin configurar cabeceras. Los ajustes del proyecto quedan como estaban.
    // El recorte de codigo va al minimo: el juego busca clases por reflexion (fuentes de fichas, catalogos) y con el recorte alto
    // del proyecto esas clases no llegan al navegador ("no hay ninguna IFuenteDeFichas" al abrir el menu).
    // Las excepciones lanzadas a mano se dejan atrapables: hay codigo que cuenta con sus try/catch.
    //   -executeMethod SP.EditorTools.BuildWeb.Construir -salida ruta/carpeta [-simbolos]
    // -simbolos deja los nombres de las funciones dentro del wasm, para ver en el depurador del navegador donde se traba algo.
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
            var excepciones = PlayerSettings.WebGL.exceptionSupport;
            var recorte = PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.WebGL);
            int ancho = PlayerSettings.defaultWebScreenWidth, alto = PlayerSettings.defaultWebScreenHeight;
            var simbolos = PlayerSettings.WebGL.debugSymbolMode;
            var ok = false;
            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true;
                PlayerSettings.WebGL.dataCaching = true;
                PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Minimal);
                PlayerSettings.defaultWebScreenWidth = 1280;
                PlayerSettings.defaultWebScreenHeight = 720;
                PlayerSettings.WebGL.debugSymbolMode = System.Array.IndexOf(args, "-simbolos") >= 0 ? WebGLDebugSymbolMode.Embedded : WebGLDebugSymbolMode.Off;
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
                PlayerSettings.WebGL.exceptionSupport = excepciones;
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, recorte);
                PlayerSettings.defaultWebScreenWidth = ancho;
                PlayerSettings.defaultWebScreenHeight = alto;
                PlayerSettings.WebGL.debugSymbolMode = simbolos;
                AssetDatabase.SaveAssets();
            }
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
