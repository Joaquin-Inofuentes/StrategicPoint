// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Estilo del outline por categoría, desde el panel de opciones (SH-EL-01).</summary>
    public readonly struct OutlineStyleCue : ICue
    {
        /// <summary>Categoría.</summary>
        public readonly OutlineCategory Category;

        /// <summary>Color.</summary>
        public readonly Color Color;

        /// <summary>Visible.</summary>
        public readonly bool Visible;

        /// <summary>Grosor, en píxeles.</summary>
        public readonly float Width;

        /// <summary>Se ve a través de paredes.</summary>
        public readonly bool ThroughWalls;

        /// <summary>Distancia máxima, en metros (0 = sin límite).</summary>
        public readonly float MaxDistance;

        public OutlineStyleCue(
            OutlineCategory category, Color color, bool visible, float width, bool throughWalls, float maxDistance)
        {
            Category = category;
            Color = color;
            Visible = visible;
            Width = width;
            ThroughWalls = throughWalls;
            MaxDistance = maxDistance;
        }
    }
}
