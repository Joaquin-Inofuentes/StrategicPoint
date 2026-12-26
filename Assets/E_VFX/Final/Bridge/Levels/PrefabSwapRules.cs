// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Reglas por prefab del anexo B SP, 6, con los nombres reales de <c>staging\F2SP\S01\materiales_por_sector.csv</c>:
    /// <list type="bullet">
    /// <item>Vegetación de Cuarteles (<c>P_Env_ArbolA</c> 574, <c>P_Env_ArbolB</c> 555, <c>P_Env_Arbusto_*</c>; o cualquier
    /// objeto con <c>ArbolDeTerreno</c>/<c>MatorralDeTerreno</c>) → SH-TR-01. Ruta queda afuera (TreeInstance).</item>
    /// <item>Destruibles de la lista blanca (<c>P_Env_Barricada_*</c>, <c>P_Mod_Muro_*</c>, <c>P_Env_Caja_Madera</c>) sólo si
    /// el <c>ObstacleMarker</c> dice que es destruible; las torres (<c>TorreDestruible</c>) siempre → SH-OP-01.</item>
    /// <item>Barriles (<c>P_Env_Barril</c> o <c>ObstacleMarker.EsExplosivo</c>) → SH-OP-03.</item>
    /// </list>
    /// La primera regla que coincide gana.
    /// </summary>
    public static class PrefabSwapRules
    {
        private const SegmentMask Green = SegmentMask.Bosque | SegmentMask.Ciudad;   // Ruta: TreeInstance del Terrain

        private static readonly PrefabSwapRule[] Defaults =
        {
            new PrefabSwapRule("P_Env_Arbol", true, PrefabSwapRole.Vegetation, "SH-TR-01", Green),
            new PrefabSwapRule("P_Env_Arbusto_", true, PrefabSwapRole.Vegetation, "SH-TR-01", Green),
            new PrefabSwapRule("P_Env_Barril", false, PrefabSwapRole.Flammable, "SH-OP-03", SegmentMask.Todos),
            new PrefabSwapRule("P_Env_Barricada_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("P_Mod_Muro_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("P_Env_Caja_Madera", false, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            // Los mismos muros y barricadas con el nombre del modelo ("SM_Env_*") y los muros caídos.
            new PrefabSwapRule("SM_Env_Barricada_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("P_Env_Muro_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("SM_Env_Muro_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            // Sacos, cajas y barricadas de escena: por prefab ("P_Esc_*") y por nombre de instancia ("Saco_B1", "Caja_P2").
            new PrefabSwapRule("P_Esc_Saco_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("P_Esc_Caja_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("P_Esc_Barricada_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("Saco_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
            new PrefabSwapRule("Caja_", true, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos),
        };

        /// <summary>Las reglas por defecto, en orden.</summary>
        public static IReadOnlyList<PrefabSwapRule> All => Defaults;

        /// <summary>
        /// La regla que aplica a un objeto en un sector; false si ninguna. <paramref name="objectName"/> es el nombre de la
        /// instancia (se normaliza con <see cref="PrefabNames.Base"/>).
        /// </summary>
        public static bool TryMatch(string objectName, in PrefabFacts facts, SegmentMask sector, out PrefabSwapRule rule)
        {
            string baseName = PrefabNames.Base(objectName);
            for (int i = 0; i < Defaults.Length; i++)
            {
                PrefabSwapRule candidate = Defaults[i];
                if (!SegmentMasks.Contains(candidate.Sectors, sector))
                {
                    continue;
                }

                if (Applies(in candidate, baseName, in facts))
                {
                    rule = candidate;
                    return true;
                }
            }

            if (facts.IsTower && SegmentMasks.Contains(SegmentMask.Todos, sector))
            {
                rule = new PrefabSwapRule("TorreDestruible", false, PrefabSwapRole.Destructible, "SH-OP-01", SegmentMask.Todos);
                return true;
            }

            if (facts.IsVegetation && SegmentMasks.Contains(Green, sector))
            {
                rule = Defaults[0];
                return true;
            }

            rule = default;
            return false;
        }

        private static bool Applies(in PrefabSwapRule rule, string baseName, in PrefabFacts facts)
        {
            switch (rule.Role)
            {
                case PrefabSwapRole.Vegetation:
                    return rule.MatchesName(baseName);
                case PrefabSwapRole.Flammable:
                    return rule.MatchesName(baseName) || facts.IsExplosive;
                case PrefabSwapRole.Destructible:
                    return rule.MatchesName(baseName) && facts.IsDestructible;
                default:
                    return false;
            }
        }
    }
}
