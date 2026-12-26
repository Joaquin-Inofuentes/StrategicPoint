// VFXFinal · WP-10 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    /// <summary>Campo <c>game</c> del seed de esquema 2, para JsonUtility (valores por defecto si la clave falta).</summary>
    [Serializable]
    public sealed class SeedGameDto
    {
        /// <summary>Señal del juego de la que nace el efecto.</summary>
        public string origin = string.Empty;

        /// <summary>Escenas del juego donde corre.</summary>
        public string[] levels = new string[0];
    }
}
