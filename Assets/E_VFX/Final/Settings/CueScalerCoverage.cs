// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Events.Cues;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Cues que a propósito no tienen escalador ni cierre: sólo se publican o no se publican, o su magnitud es una
    /// posición, un id o un entero que no tiene sentido multiplicar. Un test recorre todos los tipos de cue y exige
    /// que cada uno esté en <see cref="SettingsCueScalers.Build"/> o en esta lista: un cue nuevo obliga a decidir.
    /// </summary>
    public static class CueScalerCoverage
    {
        /// <summary>Tipos sin escalador a propósito.</summary>
        public static readonly IReadOnlyList<Type> NotScaled = new[]
        {
            // Sin magnitud
            typeof(ResetCue), typeof(FireSpreadCue), typeof(ImpactCue), typeof(TracerCue), typeof(ShellWhistleCue),
            typeof(StationProgressCue), typeof(SoldierPoseCue), typeof(DissolveCue), typeof(DestructionStageCue),
            typeof(HeadshotBurstCue), typeof(KillConfirmCue), typeof(KillTrailCue), typeof(MultiKillCue),
            typeof(PickupAbsorbCue), typeof(MissionBannerCue), typeof(MedalToastCue), typeof(VictoryFinaleCue),

            // Los publica el servicio de ajustes por fuera de la compuerta
            typeof(EffectTuningCue), typeof(OutlineStyleCue),
        };
    }
}
