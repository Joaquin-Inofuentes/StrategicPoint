using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Mete en el build un texto con la version y el commit, para que cada reporte de la tecla U diga de que build salio.
    public static class SelloDelBuild
    {
        const string Ruta = "Assets/_Project/Resources/build_sello.txt";

        public static void Poner()
        {
            File.WriteAllText(Ruta, Application.version + "+" + Commit());
            AssetDatabase.ImportAsset(Ruta);
        }

        public static void Sacar() => AssetDatabase.DeleteAsset(Ruta);

        public static string Commit()
        {
            try
            {
                using var p = Process.Start(new ProcessStartInfo("git", "rev-parse --short=9 HEAD") { RedirectStandardOutput = true, UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(Application.dataPath) });
                string s = p.StandardOutput.ReadToEnd().Trim();
                p.WaitForExit();
                return s.Length > 0 ? s : "sin-git";
            }
            catch (System.Exception) { return "sin-git"; }
        }
    }
}
