using System;
using UnityEngine;

namespace SP.Presentation
{
    // Unica puerta a AudioClip.GetData. En web, un clip mono recien cargado puede figurar todavia como estereo dentro del motor:
    // GetData escribe entonces el doble de lo pedido y pone en cero lo que haya al lado en memoria (sorteos y tablas rotos, o
    // el juego cerrado). Se lee con un margen detras: si el margen cambio, la lectura no sirve y se reintenta mas tarde.
    public static class LecturaDeMuestras
    {
        const float Marca = 12345.5f;

        internal static bool Leer(AudioClip clip, float[] datos)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (clip.channels == 1) return LeerConMargen(clip, datos);
#endif
            return clip.GetData(datos, 0);
        }

        public static bool LeerConMargen(AudioClip clip, float[] datos)
        {
            int n = datos.Length;
            var amplio = new float[n * 2];
            for (int i = n; i < amplio.Length; i++) amplio[i] = Marca;
            if (!clip.GetData(new Span<float>(amplio, 0, n), 0)) return false;
            for (int i = n; i < amplio.Length; i++) if (amplio[i] != Marca) { SP.Core.GameLog.Line("Sonido leido antes de tiempo, se reintenta: " + clip.name); return false; }
            Array.Copy(amplio, datos, n);
            return true;
        }
    }
}
