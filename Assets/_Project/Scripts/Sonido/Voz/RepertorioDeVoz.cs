using SP.Core;
using UnityEngine;

namespace SP.Sonido.Voz
{
    // Los clips con nombre propio (historia, tomas, comandante), para quien necesita medirlos.
    public static class RepertorioDeVoz
    {
        public static AudioClip Propio(string id) => RecursosCache.Cargar<AudioClip>("Audio/" + id);
    }
}
