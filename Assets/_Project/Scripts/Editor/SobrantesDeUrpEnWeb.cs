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
        const string Ajustes = "Assets/Settings/UniversalRenderPipelineGlobalSettings.asset", Texturas = "Packages/com.unity.render-pipelines.universal/Textures/";
        // El grano esta siempre en 0 y ninguna camara usa SMAA. BlueNoise256 se queda: la usa la oclusion ambiental (SSAO).
        static readonly string[] Sobran = { Texturas + "FilmGrain" };
        const string TablaDeSmaa = "d1f1048909d55cd4fa1126ab998f617e", DatosDePost = "41439944d30ece34e96484bdb6645b55";
        const string PostDeLaWeb = "Assets/Settings/PostDeLaWeb.asset";
        static readonly string[] Dibujantes = { "Assets/Settings/Mobile_Renderer.asset", "Assets/E_VFX/Final/Data/Rendering/VFXFinal_Renderer.asset" };

        public static List<(string ruta, string antes)> Sacar()
        {
            AssetDatabase.SaveAssets();
            var antes = new List<(string, string)>();
            string t = Guardar(Ajustes, antes).Replace(TablaDeSmaa, Chiquita);
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", Sobran)) t = t.Replace(guid, Chiquita);
            Escribir(Ajustes, t);
            // Los datos de post viven en el paquete, que no se puede tocar: la web usa una copia.
            Escribir(PostDeLaWeb, File.ReadAllText(Path.GetFullPath(AssetDatabase.GUIDToAssetPath(DatosDePost))).Replace(TablaDeSmaa, Chiquita));
            string copia = AssetDatabase.AssetPathToGUID(PostDeLaWeb);
            foreach (var d in Dibujantes) Escribir(d, Guardar(d, antes).Replace(DatosDePost, copia));
            return antes;
        }

        static string Guardar(string ruta, List<(string, string)> antes) { string t = File.ReadAllText(ruta); antes.Add((ruta, t)); return t; }

        public static void Devolver(List<(string ruta, string antes)> todo)
        {
            foreach (var (ruta, antes) in todo) Escribir(ruta, antes);
            AssetDatabase.DeleteAsset(PostDeLaWeb);
        }

        static void Escribir(string ruta, string texto) { File.WriteAllText(ruta, texto); AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate); }
    }
}
