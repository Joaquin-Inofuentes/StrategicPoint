// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Ajustes del outline (SH-EL-01).</summary>
    [Serializable]
    public sealed class OutlineSettingsData
    {
        /// <summary>Encendido general del outline.</summary>
        public bool enabled = true;

        /// <summary>Grosor en píxeles.</summary>
        public float width = SettingsLimits.DefaultOutlineWidth;

        /// <summary>Se ve a través de paredes.</summary>
        public bool throughWalls = true;

        /// <summary>Distancia máxima en metros (0 = sin límite).</summary>
        public float maxDistance = SettingsLimits.DefaultOutlineMaxDistance;

        /// <summary>Paleta.</summary>
        public OutlinePalette palette = OutlinePalette.Default;

        /// <summary>Una fila por categoría (Ally, Item, Weapon, Objective, Enemy, EnemyElite).</summary>
        public List<OutlineCategorySettingData> categories = new List<OutlineCategorySettingData>();
    }
}
