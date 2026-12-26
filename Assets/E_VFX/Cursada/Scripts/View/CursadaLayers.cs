// VFXFinal · WP-28 · efectos de cursada (U-03)
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Busca capas libres (sin nombre) para las cámaras auxiliares de los efectos interactivos. No se toca
    /// <c>TagManager</c>: se usa el índice de una capa sin nombre. Capas 0..7 reservadas, se empieza en la 8.
    /// </summary>
    public static class CursadaLayers
    {
        public const int NotFound = -1;

        /// <summary>Saca una capa de la máscara de una cámara; devuelve la máscara original para restaurarla.</summary>
        public static int Hide(Camera camera, int layer)
        {
            if (camera == null || layer < 0)
            {
                return 0;
            }

            int original = camera.cullingMask;
            camera.cullingMask = original & ~(1 << layer);
            return original;
        }

        /// <summary>Devuelve la máscara guardada por <see cref="Hide"/> (si la cámara sigue viva).</summary>
        public static void Restore(Camera camera, int originalMask)
        {
            if (camera != null)
            {
                camera.cullingMask = originalMask;
            }
        }

        /// <summary>La primera capa libre desde <paramref name="from"/> que no esté en <paramref name="taken"/> (máscara de bits).</summary>
        public static int FindFree(int from, int taken)
        {
            for (int layer = Mathf.Max(8, from); layer < 32; layer++)
            {
                if ((taken & (1 << layer)) == 0 && string.IsNullOrEmpty(LayerMask.LayerToName(layer)))
                {
                    return layer;
                }
            }

            return NotFound;
        }
    }
}
