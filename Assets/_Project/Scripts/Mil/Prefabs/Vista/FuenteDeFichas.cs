using System.Collections.Generic;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Entrega al modelo el texto de Resources/Mil/Prefabs (el modelo no puede tocar el motor).
    public static class FuenteDeFichas
    {
        public const string Carpeta = "Mil/Prefabs/fichas";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        public static void Registrar()
        {
            CatalogoDePiezas.Fuente = Leer;
            CatalogoDePiezas.FuenteDeConteo = () => { var t = SP.Core.RecursosCache.Cargar<TextAsset>("Mil/Prefabs/conteo"); return t != null ? t.text : null; };
            CatalogoDePiezas.Recargar();
        }

        static IReadOnlyDictionary<string, string> Leer()
        {
            var d = new Dictionary<string, string>();
            foreach (var t in Resources.LoadAll<TextAsset>(Carpeta)) d[t.name] = t.text;
            return d;
        }
    }
}
