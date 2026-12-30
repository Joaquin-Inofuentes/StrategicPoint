// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using global::SP.Mision;
using global::SP.Operacion;
using global::SP.Tutorial;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Lectura (sólo lectura, I-4) del estado de la misión que el juego no publica como evento:
    /// <list type="bullet">
    /// <item>Fase cruda: <c>OperacionDirector.Instancia.Fase</c> (<c>Operacion/OperacionDirector.cs:57</c>, <c>:106</c>),
    /// <c>MisionDirector.Instancia.Fase</c> (<c>Mision/MisionDirector.cs:31</c>, <c>:71</c>) o
    /// <c>TutorialManager.Instance.Indice</c> (<c>Tutorial/TutorialManager.cs:36</c>, <c>:38</c>, -1 antes del primer paso).
    /// -1 = no hay director (<c>PhaseTracker</c> no publica ni olvida).</item>
    /// <item>Lugar del objetivo de la Operación: <c>anclasDeZona[objetivo + 1]</c> (<c>OperacionDirector.cs:77</c>:
    /// 1 cuartel … 6 helipuerto).</item>
    /// <item>Bajas y tiros a la cabeza del jugador y segundos de misión: <c>EstadisticasDeMision</c>
    /// (<c>Mision/EstadisticasDeMision.cs:18</c>, <c>:20</c>, <c>:29</c>, <c>:203</c>).</item>
    /// </list>
    /// </summary>
    public static class SpMissionState
    {
        public static int RawPhase(MissionTrack track)
        {
            switch (track)
            {
                case MissionTrack.Village:
                    MisionDirector village = MisionDirector.Instancia;
                    return village != null ? (int)village.Fase : -1;
                case MissionTrack.Tutorial:
                    TutorialManager tutorial = TutorialManager.Instance;
                    return tutorial != null ? tutorial.Indice : -1;
                case MissionTrack.Campaign:
                    global::SP.Niveles.IGuiaDeNivel guide = global::SP.Niveles.GuiaDeNivel.Actual;
                    if (guide == null)
                    {
                        return -1;
                    }

                    return !guide.Terminado ? guide.FaseCruda : guide.Victoria ? PhaseMap.CampaignVictory : PhaseMap.CampaignDefeat;
                default:
                    OperacionDirector operation = OperacionDirector.Instancia;
                    return operation != null ? (int)operation.Fase : -1;
            }
        }

        /// <summary>
        /// Lugar del objetivo (Operación, objetivos 0..5; aldea y campaña, el objetivo en curso del director o la guía).
        /// </summary>
        public static bool TryObjectivePosition(MissionTrack track, int objectiveIndex, out Vector3 position)
        {
            position = Vector3.zero;
            if (track == MissionTrack.Campaign)
            {
                global::SP.Niveles.IGuiaDeNivel guide = global::SP.Niveles.GuiaDeNivel.Actual;
                if (guide == null || guide.Terminado || objectiveIndex < 0)
                {
                    return false;
                }

                position = guide.PuntoObjetivo();
                return true;
            }

            if (track == MissionTrack.Village)
            {
                MisionDirector village = MisionDirector.Instancia;
                if (village == null || objectiveIndex < 0 || objectiveIndex != (int)village.Fase)
                {
                    return false;
                }

                position = village.PuntoObjetivoActual();
                return true;
            }

            OperacionDirector operation = OperacionDirector.Instancia;
            if (track != MissionTrack.Operation || operation == null || objectiveIndex < 0 || operation.anclasDeZona == null)
            {
                return false;
            }

            int anchor = objectiveIndex + 1;
            if (anchor >= operation.anclasDeZona.Length || operation.anclasDeZona[anchor] == null)
            {
                return false;
            }

            position = operation.anclasDeZona[anchor].position;
            return true;
        }

        public static int Kills()
        {
            EstadisticasDeMision stats = EstadisticasDeMision.Instancia;
            return stats != null ? stats.BajasPorMi : 0;
        }

        public static int Headshots()
        {
            EstadisticasDeMision stats = EstadisticasDeMision.Instancia;
            return stats != null ? stats.HeadshotsJugador : 0;
        }

        public static float MissionSeconds()
        {
            return EstadisticasDeMision.SegundosDeMision;
        }
    }
}
