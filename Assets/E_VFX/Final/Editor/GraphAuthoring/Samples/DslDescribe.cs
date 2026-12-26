// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring.Samples
{
    /// <summary>
    /// Batch para comparar un grafo regenerado con el DSL contra su versión de Fase 1 actualizada por importación (anexo C, 4).
    /// Por cada ruta de la variable <c>DSL_DESCRIBIR</c> ("Assets/...", separadas por ';') escribe en la carpeta
    /// <c>DSL_DESCRIBIR_SALIDA</c> (por defecto D:\Temp\vfx\out\reports\describir) un archivo con el nombre del grafo:
    /// <list type="bullet">
    /// <item>.vfx: <see cref="Vfx.Describe"/> (parámetros, contextos, flujo, bloques, settings y slots) en <c>nombre.vfx.txt</c>;</item>
    /// <item>.shadergraph y .shadersubgraph: <see cref="Sg.Inspect"/> en JSON (target, nodos, propiedades, salidas, grupos,
    /// notas, errores) en <c>nombre.shadergraph.json</c>.</item>
    /// </list>
    /// Se corre una vez antes de regenerar y otra después, con dos carpetas de salida, y se comparan los archivos.
    /// Batch: -executeMethod DaVinci.VFXFinal.GraphAuthoring.Samples.DslDescribe.Run
    /// </summary>
    public static class DslDescribe
    {
        public const string PathsVariable = "DSL_DESCRIBIR";
        public const string OutputVariable = "DSL_DESCRIBIR_SALIDA";

        public static void Run()
        {
            int code = 0;
            try
            {
                string[] paths = (Environment.GetEnvironmentVariable(PathsVariable) ?? string.Empty)
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (paths.Length == 0) throw new InvalidOperationException("Falta " + PathsVariable + " (rutas Assets/... separadas por ';').");
                string dir = Environment.GetEnvironmentVariable(OutputVariable);
                if (string.IsNullOrEmpty(dir)) dir = Path.Combine(DslSamples.ReportFolder, "describir");
                Directory.CreateDirectory(dir);
                foreach (string raw in paths)
                {
                    string path = raw.Trim();
                    if (path.Length == 0) continue;
                    string file = Path.Combine(dir, Path.GetFileName(path) + OutputExtension(path));
                    File.WriteAllText(file, Describe(path));
                    Debug.Log("[DSL] descripción de " + path + " -> " + file);
                }
            }
            catch (Exception e)
            {
                code = 10;
                Debug.LogError("[DSL] " + e);
            }
            Debug.Log("[DSL] DslDescribe.Run termina con código " + code);
            EditorApplication.Exit(code);
        }

        /// <summary>Descripción comparable de un grafo: texto canónico para .vfx, JSON de métricas para Shader Graph.</summary>
        public static string Describe(string assetPath)
        {
            string extension = Path.GetExtension(assetPath ?? string.Empty).ToLowerInvariant();
            switch (extension)
            {
                case ".vfx":
                    return Vfx.Describe(assetPath);
                case ".shadergraph":
                case ".shadersubgraph":
                    return Sg.Inspect(assetPath).ToJson();
                default:
                    throw new InvalidOperationException("No sé describir " + assetPath + " (sólo .vfx, .shadergraph y .shadersubgraph).");
            }
        }

        static string OutputExtension(string assetPath)
        {
            return Path.GetExtension(assetPath).Equals(".vfx", StringComparison.OrdinalIgnoreCase) ? ".txt" : ".json";
        }
    }
}
