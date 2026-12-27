using System.Linq;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Controlador
{
    // Le dice al catálogo (Modelo) de dónde sale el texto.
    public static class FuenteDeFichas
    {
        public const string Carpeta = "Mil/Geo/fichas";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        public static void Conectar()
        {
            CatalogoGeo.Fuente = () => Resources.LoadAll<TextAsset>(Carpeta).OrderBy(a => a.name, System.StringComparer.Ordinal).Select(a => a.text);
            CatalogoGeo.FuenteDeConteo = () => { var a = SP.Core.RecursosCache.Cargar<TextAsset>("Mil/Geo/conteo"); return a != null ? a.text : null; };
            CatalogoGeo.Olvidar();
        }
    }
}
