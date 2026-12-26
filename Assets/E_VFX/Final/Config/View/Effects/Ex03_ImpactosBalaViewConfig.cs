// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de impactos de bala (EX-03, efecto 26): un <see cref="Ex03_ImpactProfile"/> por superficie,
    /// tiempos de las partículas, gravedad, el pool de emisores (una instancia del VFX por impacto) y los agujeros
    /// (anillo de 64 que recicla el más viejo, se desvanecen a los 20 s).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EX-03 Impactos de bala", fileName = "Ex03_ImpactosBalaViewConfig")]
    public sealed class Ex03_ImpactosBalaViewConfig : ScriptableObject
    {
        [Header("Perfiles (índice = SurfaceKind: Dirt, Grass, Wood, Concrete, Metal, Glass, Flesh, Water, Snow)")]
        public Ex03_ImpactProfile[] Profiles = Ex03_ImpactProfile.DefaultTable();

        [Header("Chispas")]
        [Tooltip("Chispas de un perfil con Chispas = 1.")]
        [Min(0)] public int SparkCountMax = 60;
        [Tooltip("Color de las chispas (sin bloom: <= 1,2).")]
        public Color SparkColor = new Color(1.2f, 0.78f, 0.32f, 1f);
        [Min(0f)] public float SparkSpeed = 7f;

        [Header("Tiempos (s) y fuerzas")]
        [Tooltip("La nube se aclara y se borra en este tiempo.")]
        [Min(0.1f)] public float CloudSeconds = 1.1f;
        [Min(0.1f)] public float FragmentSeconds = 0.9f;
        [Min(0.05f)] public float SparkSeconds = 0.45f;
        [Tooltip("Cuánto crece la nube a lo largo de su vida (1 = no crece).")]
        [Min(1f)] public float CloudGrowth = 2.4f;
        [Tooltip("Subida lenta de la nube (m/s²).")]
        public float CloudRise = 0.5f;
        [Min(0f)] public float Gravity = 9.81f;

        [Header("Pool de emisores (una instancia del VFX por impacto)")]
        public PoolSettings EmitterPool = new PoolSettings(4, 12, OverflowPolicy.RecycleOldest, 3f);

        [Header("Agujeros (anillo: el 65.º recicla el más viejo)")]
        [Min(1)] public int HoleCapacity = 64;
        public PoolSettings HolePool = new PoolSettings(16, 64, OverflowPolicy.RecycleOldest, 30f);
        [Tooltip("Segundos que el agujero queda entero; después se desvanece.")]
        [Min(0.5f)] public float HoleLifetimeSeconds = 20f;
        [Min(0.05f)] public float HoleFadeSeconds = 1.5f;
        [Tooltip("Separación del quad sobre la superficie, a lo largo de la normal (m).")]
        [Min(0f)] public float HoleLift = 0.002f;
        [Tooltip("Color del núcleo del agujero.")]
        public Color HoleCoreColor = new Color(0.03f, 0.025f, 0.02f, 1f);

        /// <summary>Perfil de una superficie (vacío si la tabla no la tiene).</summary>
        public Ex03_ImpactProfile ProfileFor(SurfaceKind surface)
        {
            int index = (int)surface;
            return Profiles != null && index >= 0 && index < Profiles.Length ? Profiles[index] : Ex03_ImpactProfile.DefaultFor(SurfaceKind.Flesh);
        }

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            Profiles = Ex03_ImpactProfile.DefaultTable();
            SparkCountMax = 60;
            SparkColor = new Color(1.2f, 0.78f, 0.32f, 1f);
            SparkSpeed = 7f;
            CloudSeconds = 1.1f;
            FragmentSeconds = 0.9f;
            SparkSeconds = 0.45f;
            CloudGrowth = 2.4f;
            CloudRise = 0.5f;
            Gravity = 9.81f;
            EmitterPool = new PoolSettings(4, 12, OverflowPolicy.RecycleOldest, 3f);
            HoleCapacity = 64;
            HolePool = new PoolSettings(16, 64, OverflowPolicy.RecycleOldest, 30f);
            HoleLifetimeSeconds = 20f;
            HoleFadeSeconds = 1.5f;
            HoleLift = 0.002f;
            HoleCoreColor = new Color(0.03f, 0.025f, 0.02f, 1f);
        }
    }
}
