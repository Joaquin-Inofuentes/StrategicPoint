using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;

namespace SP.EditorTools
{
    // Imagenes que URP mete en todo build y este juego no usa (el grano de pelicula esta siempre en 0). Se sacan de los ajustes
    // mientras dura el build y vuelven al terminar.
    static class SobrantesDeUrpEnWeb
    {
        const string Ajustes = "Assets/Settings/UniversalRenderPipelineGlobalSettings.asset";

        public static List<(string ruta, string antes)> Sacar()
        {
            AssetDatabase.SaveAssets();
            var antes = new List<(string, string)> { (Ajustes, File.ReadAllText(Ajustes)) };
            string t = antes[0].Item2;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Packages/com.unity.render-pipelines.universal/Textures/FilmGrain" }))
                t = Regex.Replace(t, @"\{fileID: 2800000, guid: " + guid + @", type: 3\}", "{fileID: 0}");
            Escribir(Ajustes, t);
            return antes;
        }

        public static void Devolver(List<(string ruta, string antes)> todo) { foreach (var (ruta, antes) in todo) Escribir(ruta, antes); }

        static void Escribir(string ruta, string texto) { File.WriteAllText(ruta, texto); AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate); }
    }
}
