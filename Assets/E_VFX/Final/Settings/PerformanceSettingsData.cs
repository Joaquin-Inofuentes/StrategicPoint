// VFXFinal · WP-14 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Ajustes de rendimiento. Los llena el perfil de calidad y el jugador los puede tocar después.</summary>
    [Serializable]
    public sealed class PerformanceSettingsData
    {
        /// <summary>Multiplicador del presupuesto de partículas (1 = el de diseño).</summary>
        public float particleBudget = 1f;

        /// <summary>Máximo de calcomanías vivas.</summary>
        public int maxDecals = 200;

        /// <summary>Multiplicador de la densidad de precipitación.</summary>
        public float precipitationDensity = 1f;

        /// <summary>Cupo de objetos con outline a la vez.</summary>
        public int outlineBudget = 24;
    }
}
