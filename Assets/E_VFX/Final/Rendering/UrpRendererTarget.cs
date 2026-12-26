// VFXFinal · WP-P4 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Un asset de URP del proyecto que recibe el renderer de efectos al final de su lista
    /// (<c>m_RendererDataList</c>). <see cref="BaseRendererName"/> es el renderer que tiene que seguir en el índice 0 y
    /// <see cref="LegacyRendererCount"/> cuántas entradas tenía la lista antes del toque declarado (T-3).
    /// </summary>
    public readonly struct UrpRendererTarget
    {
        public UrpRendererTarget(string assetPath, string baseRendererName, int legacyRendererCount)
        {
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal))
            {
                throw new ArgumentException("La ruta del asset de URP debe empezar con Assets/: " + assetPath, nameof(assetPath));
            }

            if (string.IsNullOrEmpty(baseRendererName))
            {
                throw new ArgumentException("Falta el nombre del renderer base.", nameof(baseRendererName));
            }

            if (legacyRendererCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(legacyRendererCount), "El asset tiene al menos un renderer propio.");
            }

            AssetPath = assetPath;
            BaseRendererName = baseRendererName;
            LegacyRendererCount = legacyRendererCount;
        }

        /// <summary>Ruta del asset de URP, desde <c>Assets/</c>.</summary>
        public string AssetPath { get; }

        /// <summary>Nombre del renderer que ocupa el índice 0 y no se mueve.</summary>
        public string BaseRendererName { get; }

        /// <summary>Renderers del proyecto antes de agregar el de efectos (el de efectos queda en esta posición).</summary>
        public int LegacyRendererCount { get; }

        public override string ToString()
        {
            return AssetPath + " (base " + BaseRendererName + ", " + LegacyRendererCount + " renderer(s) propios)";
        }
    }
}
