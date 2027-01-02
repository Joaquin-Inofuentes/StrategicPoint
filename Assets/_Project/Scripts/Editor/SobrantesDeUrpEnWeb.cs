using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace SP.EditorTools
{
    // Imagenes que URP mete en todo build y este juego no usa (el grano de pelicula esta siempre en 0). Se sacan de los ajustes
    // mientras dura el build y vuelven al terminar.
    static class SobrantesDeUrpEnWeb
    {
        // Un hueco vacio lo vuelve a llenar URP solo: se pone en su lugar una imagen de 1 KB que ya viaja (Textures/SMAA/SearchTex.tga).
        const string Chiquita = "51eee22c2a633ef4aada830eed57c3fd";
        const string Ajustes = "Assets/Settings/UniversalRenderPipelineGlobalSettings.asset";

        public static List<(string ruta, string antes)> Sacar()
        {
            AssetDatabase.SaveAssets();
            var antes = new List<(string, string)> { (Ajustes, File.ReadAllText(Ajustes)) };
            string t = antes[0].Item2;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Packages/com.unity.render-pipelines.universal/Textures/FilmGrain" })) t = t.Replace(guid, Chiquita);
            Escribir(Ajustes, t);
            return antes;
        }

        public static void Devolver(List<(string ruta, string antes)> todo) { foreach (var (ruta, antes) in todo) Escribir(ruta, antes); }

        static void Escribir(string ruta, string texto) { File.WriteAllText(ruta, texto); AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate); }
    }
}
