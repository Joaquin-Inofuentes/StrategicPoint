using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // Corredor de las comprobaciones TOT-* de la Fase Total (plan §4). No las define: reusa las de ChecksCoherencia
    // cuyo id empieza con TOT-, donde sea que esten. CLI:
    //   -batchmode -nographics -executeMethod SP.EditorTools.ChecksTotal.CorrerTodos   (-tot TOT-DDA filtra por prefijo)
    public static partial class ChecksTotal
    {
        public const string Prefijo = "TOT-";
        public const string ArchivoDeResultado = "Logs/total_checks.tsv";

        public static void CorrerTodos()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-tot");
            string filtro = i >= 0 && i + 1 < args.Length ? args[i + 1] : Prefijo;
            var informe = new StringBuilder("id\tresultado\tmilisegundos\tfalla\n");
            int total = 0, mal = 0;
            foreach (var x in ChecksCoherencia.Todas())
            {
                string id = x.Key.Id;
                if (!id.StartsWith(Prefijo, StringComparison.OrdinalIgnoreCase) || !id.StartsWith(filtro, StringComparison.OrdinalIgnoreCase)) continue;
                if (UnityEngine.Application.isBatchMode) EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var reloj = Stopwatch.StartNew();
                string falla = ChecksCoherencia.CorrerAislada(id, x.Value);
                reloj.Stop();
                total++;
                if (falla != null) mal++;
                Anotar(informe, id, falla == null ? "OK" : "FALLA", reloj.ElapsedMilliseconds, falla);
                Debug.Log("[Total] " + (falla == null ? "OK    " + id : "FALLA " + id + ": " + falla));
            }
            if (total == 0) { mal = 1; Anotar(informe, "-", "FALLA", 0, "no se encontro ninguna comprobacion " + filtro); }
            Directory.CreateDirectory(Path.GetDirectoryName(ArchivoDeResultado));
            File.WriteAllText(ArchivoDeResultado, informe.ToString());
            Debug.Log($"[Total] {total} comprobaciones, {mal} fallas");
            if (UnityEngine.Application.isBatchMode) EditorApplication.Exit(mal == 0 ? 0 : 1);
        }

        // Una falla por linea: los saltos y tabuladores del mensaje se aplastan para que el TSV siga siendo una tabla.
        static void Anotar(StringBuilder informe, string id, string resultado, long ms, string falla)
            => informe.Append(id).Append('\t').Append(resultado).Append('\t').Append(ms).Append('\t')
                      .Append((falla ?? "").Replace('\t', ' ').Replace("\r", "").Replace("\n", " | ")).Append('\n');
    }
}
