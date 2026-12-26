// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.IO;
using UnityEditor;
using UnityEditor.ShaderGraph;
using UnityEditor.VFX;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring.Samples
{
    /// <summary>
    /// Respaldo del generador (INFORME de WP-P3, sección 7): vuelve a grabar, en el formato de la versión de Unity abierta, los
    /// grafos de la variable <c>DSL_REGRABAR</c> ("Assets/...", separadas por ';') tal como quedan al actualizarse al importar.
    /// Es lo mismo que abrir cada grafo en su ventana y guardarlo, pero en batch: deja en disco un grafo "actualizado" que se
    /// puede clonar y editar a mano (JSON de Shader Graph, YAML de VFX Graph) si el DSL no puede armar algo en Unity 6.
    /// Escribe sobre el mismo archivo y conserva el .meta (GUID). Lo corre sólo el Integrador, en la copia.
    /// Batch: -executeMethod DaVinci.VFXFinal.GraphAuthoring.Samples.DslResave.Run
    /// </summary>
    public static class DslResave
    {
        public const string PathsVariable = "DSL_REGRABAR";

        public static void Run()
        {
            int code = 0;
            try
            {
                string[] paths = (Environment.GetEnvironmentVariable(PathsVariable) ?? string.Empty)
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (paths.Length == 0) throw new InvalidOperationException("Falta " + PathsVariable + " (rutas Assets/... separadas por ';').");
                foreach (string raw in paths)
                {
                    string path = raw.Trim();
                    if (path.Length == 0) continue;
                    Resave(path);
                    Debug.Log("[DSL] regrabado " + path);
                }
            }
            catch (Exception e)
            {
                code = 10;
                Debug.LogError("[DSL] " + e);
            }
            Debug.Log("[DSL] DslResave.Run termina con código " + code);
            EditorApplication.Exit(code);
        }

        /// <summary>Graba <paramref name="assetPath"/> (.shadergraph, .shadersubgraph o .vfx) en el formato actual.</summary>
        public static void Resave(string assetPath)
        {
            string extension = Path.GetExtension(assetPath ?? string.Empty).ToLowerInvariant();
            if (extension == ".shadergraph" || extension == ".shadersubgraph")
            {
                // La misma carga que el importador de Shader Graph (MultiJson, OnEnable, ValidateGraph: ahí cada objeto sube
                // a su versión actual) y la misma escritura que "Save Asset" de la ventana.
                GraphData data = SgInspector.Load(assetPath);
                if (FileUtilities.WriteShaderGraphToDisk(assetPath, data) == null)
                    throw new InvalidOperationException("No se pudo escribir " + assetPath);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                return;
            }

            if (extension == ".vfx")
            {
                // Lo mismo que abrirlo en la ventana de VFX Graph (que sanea y migra el grafo) y guardarlo.
                VisualEffectResource resource = VisualEffectResource.GetResourceAtPath(assetPath);
                if (resource == null) throw new InvalidOperationException("No existe el VFX " + assetPath);
                VFXGraph graph = VfxCompat.ExistingGraph(resource);
                if (graph == null) throw new InvalidOperationException("El VFX " + assetPath + " no tiene grafo.");
                graph.SanitizeGraph();
                graph.UpdateSubAssets();
                resource.WriteAsset();
                VfxCompat.ImportCompiled(assetPath);
                return;
            }

            throw new InvalidOperationException("No sé regrabar " + assetPath + " (sólo .shadergraph, .shadersubgraph y .vfx).");
        }
    }
}
