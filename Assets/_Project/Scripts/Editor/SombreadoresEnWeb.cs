using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEngine;

namespace SP.EditorTools
{
    // Los sombreadores eran tres cuartos de la descarga de la version web. Aca se sacan las variantes que el navegador no puede
    // pedir nunca (ver Docs/FASE_7/SOMBREADORES.md). "Logs/variantes_web.tsv" cuenta lo que queda por sombreador, pase y palabra.
    sealed class SombreadoresEnWeb : IPreprocessShaders, IPostprocessBuildWithReport
    {
        // Funciones que WebGL2 no tiene o que la calidad "Mobile" (la unica de la web) lleva apagadas.
        static readonly HashSet<string> Imposibles = new HashSet<string>
        {
            "DOTS_INSTANCING_ON", "_FORWARD_PLUS", "_CLUSTER_LIGHT_LOOP", "_SCREEN_SPACE_OCCLUSION", "_SCREEN_SPACE_IRRADIANCE", "_SCREEN_SPACE_REFLECTION",
            "_DBUFFER_MRT1", "_DBUFFER_MRT2", "_DBUFFER_MRT3", "_ADDITIONAL_LIGHT_SHADOWS", "_LIGHT_COOKIES", "_WRITE_RENDERING_LAYERS",
            "_MAIN_LIGHT_SHADOWS_SCREEN", "DYNAMICLIGHTMAP_ON", "PROBE_VOLUMES_L1", "PROBE_VOLUMES_L2", "_SHADOWS_SOFT", "_SHADOWS_SOFT_LOW", "_SHADOWS_SOFT_MEDIUM",
            "_SHADOWS_SOFT_HIGH", "_MAIN_LIGHT_SHADOWS_CASCADE", "_REFLECTION_PROBE_ATLAS", "_REFLECTION_PROBE_BLENDING", "_REFLECTION_PROBE_BOX_PROJECTION", "REFLECTION_PROBE_ROTATION",
            "_LIGHT_LAYERS", "META_QUEST_LIGHTUNROLL",
            "META_QUEST_ORTHO_PROJ", "META_QUEST_NO_SPOTLIGHTS_LIGHT_LOOP", "EDITOR_VISUALIZATION", "DEBUG_DISPLAY",
        };
        static readonly string[] PasesSinUso = { "GBuffer", "MotionVectors", "XRMotionVectors", "Meta", "Universal2D", "DepthNormals", "DepthNormalsOnly" };

        static readonly Dictionary<string, int> quedan = new Dictionary<string, int>(), salen = new Dictionary<string, int>();

        public int callbackOrder => int.MaxValue;

        public void OnProcessShader(Shader shader, ShaderSnippetData parte, IList<ShaderCompilerData> variantes)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL || variantes.Count == 0) return;
            bool pase = PasesSinUso.Contains(parte.passName) || shader.name.StartsWith("Hidden/Sentis");   // inferencia: nadie la usa en el juego
            string clave = shader.name + "\t" + parte.passName + "\t" + parte.shaderType;
            for (int i = variantes.Count - 1; i >= 0; i--)
            {
                var palabras = variantes[i].shaderKeywordSet.GetShaderKeywords();
                bool fuera = pase || palabras.Any(p => Imposibles.Contains(p.name));
                if (fuera) { variantes.RemoveAt(i); Contar(salen, clave); continue; }
                Contar(quedan, clave + "\t*");
                foreach (var p in palabras) Contar(quedan, clave + "\t" + p.name);
            }
        }

        static void Contar(Dictionary<string, int> d, string k) { d.TryGetValue(k, out int n); d[k] = n + 1; }

        public void OnPostprocessBuild(BuildReport r)
        {
            if (r.summary.platform != BuildTarget.WebGL) return;
            var t = new StringBuilder("# sombreador\tpase\tetapa\tpalabra\tvariantes\n");
            foreach (var kv in quedan.OrderBy(x => x.Key)) t.Append(kv.Key).Append('\t').Append(kv.Value).Append('\n');
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/variantes_web.tsv", t.ToString());
            Debug.Log($"[SombreadoresEnWeb] variantes que quedan: {quedan.Where(x => x.Key.EndsWith("\t*")).Sum(x => x.Value)}, fuera: {salen.Values.Sum()}");
            quedan.Clear(); salen.Clear();
        }
    }
}
