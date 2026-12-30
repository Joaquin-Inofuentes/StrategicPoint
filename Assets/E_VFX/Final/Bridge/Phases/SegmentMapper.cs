// VFXFinal · WP-12 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Traduce nombres de escena del juego a tramo (<see cref="LevelTheme"/>) y a guion (<see cref="MissionTrack"/>).
    /// El tramo de la Operación lo decide la fase (PhaseTracker); el nombre del sector sólo sirve de respaldo antes de
    /// la primera fase y para el suelo del clasificador. Sin estado.
    /// </summary>
    public static class SegmentMapper
    {
        private static readonly string[] CampaignScenes = { "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio", "SC_DominioBruma" };

        /// <summary>
        /// Sector aditivo de la Operación: <c>SC_Operacion_Cuarteles</c> -> Bosque, <c>SC_Operacion_Ruta</c> -> Ruta,
        /// <c>SC_Operacion_Ciudad</c> -> Ciudad. También la aldea (<c>SC_Gameplay</c>, Ciudad) y el tutorial (Bosque).
        /// </summary>
        public static bool TryFromScene(string sceneName, out LevelTheme theme)
        {
            theme = LevelTheme.Forest;
            if (string.IsNullOrEmpty(sceneName))
            {
                return false;
            }

            if (Has(sceneName, "Cuarteles") || Has(sceneName, "Tutorial") || Has(sceneName, "SC_Nivel3") || Has(sceneName, "SC_Nivel5"))
            {
                theme = LevelTheme.Forest;
                return true;
            }

            if (Has(sceneName, "Ruta") || Has(sceneName, "SC_Dominio"))
            {
                theme = LevelTheme.Road;
                return true;
            }

            if (Has(sceneName, "Ciudad") || Has(sceneName, "SC_Gameplay") || Has(sceneName, "SC_Nivel4"))
            {
                theme = LevelTheme.City;
                return true;
            }

            return false;
        }

        /// <summary>Guion de una escena jugable: SC_Operacion, SC_Gameplay (aldea), SC_Tutorial o de campaña (N3, N4, N5, Dominio). Los sectores no cuentan.</summary>
        public static bool TryTrackForScene(string sceneName, out MissionTrack track)
        {
            track = MissionTrack.Operation;
            if (string.IsNullOrEmpty(sceneName))
            {
                return false;
            }

            if (string.Equals(sceneName, "SC_Operacion", StringComparison.OrdinalIgnoreCase))
            {
                track = MissionTrack.Operation;
                return true;
            }

            if (string.Equals(sceneName, "SC_Gameplay", StringComparison.OrdinalIgnoreCase))
            {
                track = MissionTrack.Village;
                return true;
            }

            if (string.Equals(sceneName, "SC_Tutorial", StringComparison.OrdinalIgnoreCase))
            {
                track = MissionTrack.Tutorial;
                return true;
            }

            for (int i = 0; i < CampaignScenes.Length; i++)
            {
                if (string.Equals(sceneName, CampaignScenes[i], StringComparison.OrdinalIgnoreCase))
                {
                    track = MissionTrack.Campaign;
                    return true;
                }
            }

            return false;
        }

        /// <summary>Tramo de una fase cruda de <c>FaseOperacion</c> (en curso; los finales devuelven Ciudad).</summary>
        public static LevelTheme FromOperationPhase(int rawPhase)
        {
            if (rawPhase <= 2)
            {
                return LevelTheme.Forest;
            }

            return rawPhase == 3 ? LevelTheme.Road : LevelTheme.City;
        }

        private static bool Has(string text, string part)
        {
            return text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
