// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de la vista de escombros (PS-02): un perfil por familia de material y los tiempos de las edades. Ola 5: la
    /// vida del polvo es de cada perfil y la edad que recibe VFX_Humo se sostiene baja casi toda la vida
    /// (<see cref="DustHoldFraction"/>, <see cref="DustHoldAge"/>) y se deshace al final (<see cref="DustEndAge"/>).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PS-02 Escombros", fileName = "Ps02_EscombrosViewConfig")]
    public sealed class Ps02_EscombrosViewConfig : ScriptableObject
    {
        [Tooltip("Un perfil por familia: Concrete, Wood, Dirt, Metal, Glass (en ese orden; la vista busca por Family).")]
        public Ps02_DebrisProfile[] Profiles = CreateDefaultProfiles();

        [Tooltip("Fracción de las cantidades que sale con Amount01 = 0 (con 1 sale todo).")]
        [Range(0f, 1f)] public float MinAmountFactor = 0.35f;

        [Tooltip("Segundos en que los trozos calientes (Hot) pasan de Calor 1 a 0.")]
        [Min(0.05f)] public float HotCoolSeconds = 2.5f;

        [Tooltip("Potencia de la curva de enfriado (más alta = se apaga antes).")]
        [Min(0.1f)] public float HotCoolPower = 1.6f;

        [Tooltip("Chispas extra cuando la ráfaga viene caliente (explosión o fuego), en cualquier material.")]
        [Min(0)] public int HotExtraSparks = 24;

        [Tooltip("Segundos de vida de los fragmentos (su edad normalizada la escribe la vista).")]
        [Min(0.05f)] public float FragmentLifeSeconds = 0.9f;

        [Tooltip("Segundos de vida de las chispas.")]
        [Min(0.05f)] public float SparkLifeSeconds = 0.8f;

        /// <summary>Valores por defecto del polvo (los usan también los tests sin instanciar el asset).</summary>
        public const float DefaultDustHoldFraction = 0.7f;
        public const float DefaultDustHoldAge = 0.15f;
        public const float DefaultDustEndAge = 0.85f;

        [Header("Polvo (ola 5, REV-B §17)")]
        [Tooltip("Parte de la vida del polvo en que la nube se mantiene densa (después se deshace). La vida es de cada perfil.")]
        [Range(0.1f, 0.95f)] public float DustHoldFraction = DefaultDustHoldFraction;

        [Tooltip("Edad Normalizada que recibe VFX_Humo mientras la nube se mantiene: baja = poca erosión y casi todo el color del material.")]
        [Range(0f, 0.5f)] public float DustHoldAge = DefaultDustHoldAge;

        [Tooltip("Edad Normalizada al final de la vida (VFX_Humo ya se comió la partícula).")]
        [Range(0.3f, 1f)] public float DustEndAge = DefaultDustEndAge;

        [Tooltip("Aceleración del viento sobre polvo y fragmentos con WindCue de fuerza 1 (m/s²).")]
        [Min(0f)] public float WindAcceleration = 1.5f;

        [Tooltip("Radio (m) alrededor de una ráfaga en el que se ocultan los objetos de origen asignados a la vista.")]
        [Min(0f)] public float HideSourceRadius = 0.6f;

        /// <summary>Perfil de esa familia (null si no hay).</summary>
        public Ps02_DebrisProfile ProfileOf(SurfaceKind family)
        {
            return FindProfile(Profiles, family);
        }

        /// <summary>Perfil de esa familia dentro de <paramref name="profiles"/> (null si no hay).</summary>
        public static Ps02_DebrisProfile FindProfile(Ps02_DebrisProfile[] profiles, SurfaceKind family)
        {
            if (profiles == null)
            {
                return null;
            }

            for (int i = 0; i < profiles.Length; i++)
            {
                if (profiles[i] != null && profiles[i].Family == family)
                {
                    return profiles[i];
                }
            }

            return null;
        }

        /// <summary>Familia que emite por cada material: Grass y Snow → Dirt; Flesh y Water → ninguna (false).</summary>
        public static bool TryFamilyOf(SurfaceKind material, out SurfaceKind family)
        {
            switch (material)
            {
                case SurfaceKind.Concrete:
                case SurfaceKind.Wood:
                case SurfaceKind.Dirt:
                case SurfaceKind.Metal:
                case SurfaceKind.Glass:
                    family = material;
                    return true;
                case SurfaceKind.Grass:
                case SurfaceKind.Snow:
                    family = SurfaceKind.Dirt;
                    return true;
                default:
                    family = SurfaceKind.Concrete;
                    return false;
            }
        }

        /// <summary>Las 5 familias, en el orden de las instancias hijas de la vista.</summary>
        public static SurfaceKind[] Families()
        {
            return new[] { SurfaceKind.Concrete, SurfaceKind.Wood, SurfaceKind.Dirt, SurfaceKind.Metal, SurfaceKind.Glass };
        }

        /// <summary>
        /// Perfiles por defecto (sin mallas: las asigna el builder desde la forja). Ola 5 (REV-B §17): el polvo no se veía
        /// (gris claro sobre el muro gris, y a la mitad de la vida VFX_Humo ya lo había comido). Ahora cada material tiene su
        /// color de polvo tal como se ve (concreto gris claro y denso, tierra marrón y densa, madera beige y poca, metal humo
        /// oscuro y poco, vidrio blancuzco y apenas) y su vida de 2 a 4 s. Concreto y vidrio salen más despacio: un trozo de
        /// concreto caía delante de la tarima y las esquirlas de vidrio salían por arriba del cuadro.
        /// </summary>
        public static Ps02_DebrisProfile[] CreateDefaultProfiles()
        {
            return new[]
            {
                new Ps02_DebrisProfile
                {
                    Family = SurfaceKind.Concrete, DebrisColor = new Color(0.56f, 0.55f, 0.52f, 1f),
                    FragmentColor = new Color(0.66f, 0.64f, 0.6f, 1f), DustColor = new Color(0.8f, 0.78f, 0.74f, 0.85f),
                    DustLife = new Vector2(3.4f, 4f),
                    Chunks = 22, Fragments = 30, Dust = 22, Sparks = 0, MinSpeed = 2.5f, MaxSpeed = 6.5f, DirectionFocus = 0.7f,
                    Gravity = 9.81f, Bounce = 0.3f, ChunkScale = 1f, DustScale = 0.6f, RestOffset = 0.1f,
                },
                new Ps02_DebrisProfile
                {
                    Family = SurfaceKind.Wood, DebrisColor = new Color(0.55f, 0.38f, 0.2f, 1f),
                    FragmentColor = new Color(0.72f, 0.55f, 0.32f, 1f), DustColor = new Color(0.76f, 0.62f, 0.42f, 0.55f),
                    DustLife = new Vector2(2.4f, 3f),
                    Chunks = 26, Fragments = 24, Dust = 8, Sparks = 0, MinSpeed = 4f, MaxSpeed = 9f, DirectionFocus = 0.6f,
                    Gravity = 9.81f, Bounce = 0.45f, ChunkScale = 1.4f, DustScale = 0.45f, RestOffset = 0.03f,
                },
                new Ps02_DebrisProfile
                {
                    Family = SurfaceKind.Dirt, DebrisColor = new Color(0.36f, 0.26f, 0.17f, 1f),
                    FragmentColor = new Color(0.42f, 0.31f, 0.2f, 1f), DustColor = new Color(0.5f, 0.37f, 0.24f, 0.85f),
                    DustLife = new Vector2(3.2f, 3.8f),
                    Chunks = 18, Fragments = 36, Dust = 20, Sparks = 0, MinSpeed = 2.5f, MaxSpeed = 6.5f, DirectionFocus = 0.7f,
                    Gravity = 9.81f, Bounce = 0.15f, ChunkScale = 0.9f, DustScale = 0.6f, RestOffset = 0.09f,
                },
                new Ps02_DebrisProfile
                {
                    Family = SurfaceKind.Metal, DebrisColor = new Color(0.32f, 0.33f, 0.35f, 1f),
                    FragmentColor = new Color(0.5f, 0.52f, 0.55f, 1f), DustColor = new Color(0.24f, 0.23f, 0.22f, 0.5f),
                    DustLife = new Vector2(2.6f, 3.2f),
                    SparkColor = new Color(1.2f, 0.62f, 0.16f, 1f),   // L2: sin bloom, un HDR > 1 se recorta a blanco
                    Chunks = 16, Fragments = 18, Dust = 6, Sparks = 60, MinSpeed = 4f, MaxSpeed = 10f, DirectionFocus = 0.5f,
                    Gravity = 9.81f, Bounce = 0.4f, ChunkScale = 1.2f, DustScale = 0.45f, RestOffset = 0.02f,
                },
                new Ps02_DebrisProfile
                {
                    Family = SurfaceKind.Glass, DebrisColor = new Color(0.62f, 0.78f, 0.82f, 1f),
                    FragmentColor = new Color(0.85f, 0.95f, 1f, 1f), DustColor = new Color(0.88f, 0.92f, 0.95f, 0.3f),
                    DustLife = new Vector2(2f, 2.6f),
                    Chunks = 18, Fragments = 40, Dust = 4, Sparks = 0, MinSpeed = 2f, MaxSpeed = 5.5f, DirectionFocus = 0.6f,
                    Gravity = 9.81f, Bounce = 0.25f, ChunkScale = 1f, DustScale = 0.35f, RestOffset = 0.02f,
                },
            };
        }
    }
}
