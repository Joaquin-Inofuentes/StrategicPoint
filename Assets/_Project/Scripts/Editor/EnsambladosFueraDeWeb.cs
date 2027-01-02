using System.Linq;
using UnityEditor;
using UnityEditor.Build;

namespace SP.EditorTools
{
    // Paquetes que sirven en el Editor y que el juego no usa: igual viajaban en el build del navegador, con todos sus nombres.
    sealed class EnsambladosFueraDeWeb : IFilterBuildAssemblies
    {
        public static readonly string[] Sobran = { "Unity.VisualScripting", "Unity.Pipeline", "Microsoft.CodeAnalysis", "Unity.AI.MCP", "Unity.AI.Tracing", "Unity.AI.Assistant", "Unity.InferenceEngine", "Unity.Collections.Tests" };

        public int callbackOrder => 0;

        public string[] OnFilterAssemblies(BuildOptions opciones, string[] ensamblados) =>
            EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL ? ensamblados
                : ensamblados.Where(a => !Sobran.Any(s => System.IO.Path.GetFileName(a).StartsWith(s, System.StringComparison.Ordinal))).ToArray();
    }
}
