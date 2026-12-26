// VFXFinal · WP-14 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Estilo del outline de una categoría en el archivo del jugador.</summary>
    [Serializable]
    public sealed class OutlineCategorySettingData
    {
        /// <summary>Categoría (nunca <c>None</c>).</summary>
        public OutlineCategory category = OutlineCategory.Enemy;

        /// <summary>Visible.</summary>
        public bool visible = true;

        /// <summary>true si el jugador eligió un color propio; si no, vale el de la paleta.</summary>
        public bool useCustomColor;

        /// <summary>Color propio (sólo cuenta con <see cref="useCustomColor"/>).</summary>
        public Color color = Color.white;
    }
}
