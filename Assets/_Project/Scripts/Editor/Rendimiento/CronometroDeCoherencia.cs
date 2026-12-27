using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // Cuanto tarda cada comprobacion de coherencia, de la mas lenta a la mas rapida, en Logs/coherencia_tiempos.tsv.
    //   unity_cola.sh cron -nographics -executeMethod SP.EditorTools.CronometroDeCoherencia.Correr
    public static class CronometroDeCoherencia
    {
        public static void Correr()
        {
            var filas = new List<(string id, string archivo, double ms, bool ok)>();
            foreach (var x in ChecksCoherencia.Todas())
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var reloj = Stopwatch.StartNew();
                string falla = ChecksCoherencia.Correr(x.Value);
                filas.Add((x.Key.Id, x.Value.Name, reloj.Elapsed.TotalMilliseconds, falla == null));
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/coherencia_tiempos.tsv", new[] { "id\tmetodo\tms\tok" }.Concat(filas.OrderByDescending(f => f.ms)
                .Select(f => string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2:0}\t{3}", f.id, f.archivo, f.ms, f.ok ? "OK" : "FALLA"))));
            Debug.Log($"[Cronometro] {filas.Count} comprobaciones, {filas.Sum(f => f.ms) / 1000.0:0} s");
            EditorApplication.Exit(0);
        }
    }
}
