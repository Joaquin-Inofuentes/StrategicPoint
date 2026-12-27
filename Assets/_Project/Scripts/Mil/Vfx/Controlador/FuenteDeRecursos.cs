using SP.Core;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Controlador
{
    // Los textos salen de Resources/Mil/Vfx.
    public sealed class FuenteDeRecursos : IFuenteDeFichas
    {
        public string Leer(string nombre)
        {
            var t = RecursosCache.Cargar<TextAsset>("Mil/Vfx/" + nombre);
            return t != null ? t.text : null;
        }
    }
}
