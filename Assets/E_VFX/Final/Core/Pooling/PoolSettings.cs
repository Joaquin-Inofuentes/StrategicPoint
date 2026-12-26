// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Estado de un elemento de pool: Prewarmed -> Rented -> Finishing -> Prewarmed.</summary>
    public enum PoolState
    {
        Prewarmed = 0,
        Rented = 1,
        Finishing = 2,
    }

    /// <summary>Qué hacer cuando se pide un elemento y ya hay <see cref="PoolSettings.Max"/> alquilados.</summary>
    public enum OverflowPolicy
    {
        /// <summary>Se termina el alquilado más viejo y se reusa.</summary>
        RecycleOldest = 0,

        /// <summary>Se ignora el pedido nuevo.</summary>
        DropNew = 1,

        /// <summary>Se crea uno más (el tope deja de ser duro; usar sólo si el efecto lo justifica).</summary>
        Grow = 2,
    }

    /// <summary>Ajustes de un pool de vistas. La clave del pool es el prefab.</summary>
    [System.Serializable]
    public struct PoolSettings
    {
        /// <summary>Instancias creadas al iniciar el ámbito (el prewarm se reparte en varios cuadros).</summary>
        public int Prewarm;

        /// <summary>Tope duro de instancias.</summary>
        public int Max;

        public OverflowPolicy Overflow;

        /// <summary>Vida máxima de un alquiler, en segundos; al vencer se fuerza Finishing. 0 = sin tope.</summary>
        public float MaxLifetimeSeconds;

        public PoolSettings(int prewarm, int max, OverflowPolicy overflow, float maxLifetimeSeconds)
        {
            Prewarm = prewarm;
            Max = max;
            Overflow = overflow;
            MaxLifetimeSeconds = maxLifetimeSeconds;
        }
    }
}
