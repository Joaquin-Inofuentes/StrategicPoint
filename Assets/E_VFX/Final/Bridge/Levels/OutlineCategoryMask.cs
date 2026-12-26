// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>Conjunto de <see cref="OutlineCategory"/> como bits (bit = 1 &lt;&lt; valor), para los perfiles de tramo.</summary>
    public static class OutlineCategoryMask
    {
        /// <summary>Todas las categorías con valor (Ally..EnemyElite).</summary>
        public const int All = (1 << (int)OutlineCategory.Ally) | (1 << (int)OutlineCategory.Item) | (1 << (int)OutlineCategory.Weapon)
            | (1 << (int)OutlineCategory.Objective) | (1 << (int)OutlineCategory.Enemy) | (1 << (int)OutlineCategory.EnemyElite);

        /// <summary>Máscara con las categorías dadas.</summary>
        public static int Of(params OutlineCategory[] categories)
        {
            int mask = 0;
            if (categories == null)
            {
                return mask;
            }

            for (int i = 0; i < categories.Length; i++)
            {
                if (categories[i] != OutlineCategory.None)
                {
                    mask |= 1 << (int)categories[i];
                }
            }

            return mask;
        }

        /// <summary>true si la máscara deja pasar la categoría (None nunca pasa).</summary>
        public static bool Allows(int mask, OutlineCategory category)
        {
            return category != OutlineCategory.None && (mask & (1 << (int)category)) != 0;
        }
    }
}
