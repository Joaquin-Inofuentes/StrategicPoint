using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Que comprobacion ensucia el repositorio: compara `git status` y los materiales marcados en memoria antes y despues de cada una.
    // Lo segundo hace falta porque un material marcado se escribe mas tarde (en el SaveAssets de otra), y ahi el disco culpa a la otra.
    public static class RastroDeArchivos
    {
        public const string Archivo = "Logs/ensuciados.tsv";   // id <TAB> disco|memoria <TAB> ruta

        public struct Foto { public HashSet<string> Disco, Memoria; }

        public static Foto Sacar() => new Foto { Disco = EnDisco(), Memoria = EnMemoria() };

        public static void Anotar(string id, Foto antes)
        {
            if (!Application.isBatchMode) return;
            var lineas = new List<string>();
            var clave = id.Split(' ')[0];
            foreach (var r in EnDisco().Except(antes.Disco).OrderBy(r => r)) lineas.Add(clave + "\tdisco\t" + r);
            foreach (var r in EnMemoria().Except(antes.Memoria).OrderBy(r => r)) lineas.Add(clave + "\tmemoria\t" + r);
            if (lineas.Count == 0) return;
            Directory.CreateDirectory("Logs");
            File.AppendAllLines(Archivo, lineas);
            foreach (var l in lineas) Debug.Log("[Ensucia] " + l);
        }

        static HashSet<string> EnMemoria()
        {
            var r = new HashSet<string>();
            if (!Application.isBatchMode) return r;
            foreach (var m in Resources.FindObjectsOfTypeAll<Material>())
                if (EditorUtility.IsPersistent(m) && EditorUtility.IsDirty(m)) r.Add(AssetDatabase.GetAssetPath(m));
            return r;
        }

        static HashSet<string> EnDisco()
        {
            var r = new HashSet<string>();
            if (!Application.isBatchMode) return r;
            try
            {
                var p = new System.Diagnostics.ProcessStartInfo("git", "-c core.quotepath=off status --porcelain --untracked-files=all")
                { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true };
                using (var proceso = System.Diagnostics.Process.Start(p))
                {
                    foreach (var l in proceso.StandardOutput.ReadToEnd().Split('\n'))
                        if (l.Length > 3) r.Add(l.Substring(3).Trim('"'));
                    proceso.WaitForExit();
                }
            }
            catch (Exception e) { Debug.LogWarning("[Ensucia] sin git: " + e.Message); }
            return r;
        }
    }
}
