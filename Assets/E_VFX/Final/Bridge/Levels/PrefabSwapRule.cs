// VFXFinal · WP-25 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Una regla de cambio de material por prefab: si el nombre base del objeto coincide (prefijo o exacto) y el objeto
    /// cumple el rol, sus renderers usan el material del efecto en los sectores dados. Por prefab y no por material:
    /// <c>MAT_Trimsheet</c> lo comparten árboles y muros (S01, N-3; lista negra F2SP).
    /// </summary>
    public readonly struct PrefabSwapRule
    {
        /// <summary>Nombre o prefijo del prefab ("P_Env_Arbol", "P_Env_Barril").</summary>
        public readonly string Pattern;

        /// <summary>true = <see cref="Pattern"/> es prefijo; false = nombre exacto.</summary>
        public readonly bool IsPrefix;

        public readonly PrefabSwapRole Role;

        /// <summary>Efecto cuyo material se usa ("SH-TR-01", "SH-OP-01", "SH-OP-03").</summary>
        public readonly string EffectCode;

        /// <summary>Sectores donde aplica.</summary>
        public readonly SegmentMask Sectors;

        public PrefabSwapRule(string pattern, bool isPrefix, PrefabSwapRole role, string effectCode, SegmentMask sectors)
        {
            Pattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
            IsPrefix = isPrefix;
            Role = role;
            EffectCode = effectCode ?? throw new ArgumentNullException(nameof(effectCode));
            Sectors = sectors;
        }

        /// <summary>true si el nombre base coincide con el patrón.</summary>
        public bool MatchesName(string baseName)
        {
            if (string.IsNullOrEmpty(baseName))
            {
                return false;
            }

            return IsPrefix
                ? baseName.StartsWith(Pattern, StringComparison.Ordinal)
                : string.Equals(baseName, Pattern, StringComparison.Ordinal);
        }
    }
}
