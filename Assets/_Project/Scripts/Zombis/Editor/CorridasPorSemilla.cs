using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Partidas automaticas por semilla, en los capitulos y las arenas. Informe en Temp/corridas_semillas.txt.
        //   -executeMethod SP.EditorTools.ChecksCoherencia.CorridasPorSemilla [-caps 1,2] [-semillas 1,2,3] [-sinarenas]
        public static void CorridasPorSemilla()
        {
            var args = System.Environment.GetCommandLineArgs();
            int[] Lista(string clave, IEnumerable<int> porDefecto)
            {
                int i = System.Array.IndexOf(args, clave);
                return i >= 0 ? args[i + 1].Split(',').Where(x => x.Length > 0).Select(int.Parse).ToArray() : porDefecto.ToArray();
            }
            var semillas = Lista("-semillas", Enumerable.Range(1, 10));
            var informe = new System.Text.StringBuilder();
            int malas = 0;
            void Anotar(bool ok, string linea)
            {
                if (!ok) malas++;
                informe.AppendLine((ok ? "OK    " : "FALLO ") + linea);
                File.WriteAllText("Temp/corridas_semillas.txt", informe.ToString());
                Debug.Log("[Semillas] " + (ok ? "OK " : "FALLO ") + linea);
            }
            foreach (var c in Lista("-caps", Enumerable.Range(1, ModoZombi.CantidadDeCapitulos)))
                foreach (var semilla in semillas)
                {
                    var r = PartidaSola(c, semilla);
                    Anotar(r.termino, r.resumen);
                }
            if (System.Array.IndexOf(args, "-sinarenas") < 0)
                foreach (var id in new[] { "Estacion", "Playa", "Represa" })
                    foreach (var semilla in semillas)
                    {
                        bool ok = false;
                        // ConArena no borra lo que arma: sin esto cada corrida juega encima de las arenas anteriores.
                        var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                        var previos = new HashSet<GameObject>(escena.GetRootGameObjects());
                        string linea = ConArena(id, a =>
                        {
                            a.Automatico = true;
                            while (a.Superadas < AutoPartidaOlas.Olas && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 1800f) a.Paso(0.05f);
                            ok = a.Superadas >= AutoPartidaOlas.Olas;
                            return $"arena {id} semilla {semilla}: {a.Superadas} olas en {a.Tiempo:0}s, estado {a.Estado}";
                        }, semilla);
                        foreach (var go in escena.GetRootGameObjects()) if (!previos.Contains(go)) Object.DestroyImmediate(go);
                        Anotar(ok, linea);
                    }
            Debug.Log($"[Semillas] sin terminar: {malas}");
            EditorApplication.Exit(malas == 0 ? 0 : 1);
        }
    }
}
