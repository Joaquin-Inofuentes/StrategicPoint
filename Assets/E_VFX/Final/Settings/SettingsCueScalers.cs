// VFXFinal · WP-14 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// La tabla de escaladores: un escalador por tipo de cue con magnitud y una prueba de cierre por tipo que apaga algo
    /// que quedó encendido. Reglas: los campos "01" se multiplican por la intensidad y se limitan a [0, 1]; los radios,
    /// tamaños y escalas se multiplican sin tope (la intensidad ya está limitada a 1,5); los campos discretos (ids,
    /// etapas, posiciones, enteros) no se tocan. Los tipos sin magnitud escalable se prenden o apagan con la compuerta y
    /// están listados en <see cref="CueScalerCoverage.NotScaled"/>. La compuerta sólo consulta la tabla si la intensidad
    /// no es 1: por eso el volumen general y la escala de temblor NO viven acá (no se aplicarían con intensidad 1) sino
    /// como propiedades del servicio, que consumen el servicio de audio y el controller del temblor.
    /// </summary>
    public static class SettingsCueScalers
    {
        public static CueScalerTable Build()
        {
            return new CueScalerTable()
                // Mundo y ambiente
                .Scale<AtmosphereCue>((in AtmosphereCue c, float k) => new AtmosphereCue(c.Theme, S(c.Density01, k), S(c.Dust01, k), c.BlendSeconds))
                .Release<AtmosphereCue>((in AtmosphereCue c) => c.Density01 <= 0f && c.Dust01 <= 0f)
                .Scale<PrecipitationCue>((in PrecipitationCue c, float k) => new PrecipitationCue(c.Kind, S(c.Intensity01, k), c.Wind))
                .Release<PrecipitationCue>((in PrecipitationCue c) => c.Intensity01 <= 0f)
                .Scale<SurfaceWetnessCue>((in SurfaceWetnessCue c, float k) => new SurfaceWetnessCue(S(c.Wetness01, k), S(c.AshCover01, k), S(c.RainIntensity01, k)))
                .Release<SurfaceWetnessCue>((in SurfaceWetnessCue c) => c.Wetness01 <= 0f && c.AshCover01 <= 0f && c.RainIntensity01 <= 0f)
                .Scale<WindCue>((in WindCue c, float k) => new WindCue(c.Direction, S(c.Strength01, k), S(c.Gust01, k)))
                .Release<WindCue>((in WindCue c) => c.Strength01 <= 0f && c.Gust01 <= 0f)
                .Scale<FoliageImpulseCue>((in FoliageImpulseCue c, float k) => new FoliageImpulseCue(c.Position, c.Radius, S(c.Strength01, k)))
                .Scale<FoliageBurnCue>((in FoliageBurnCue c, float k) => new FoliageBurnCue(c.Target, S(c.Burn01, k)))
                .Release<FoliageBurnCue>((in FoliageBurnCue c) => c.Burn01 <= 0f)
                .Scale<SurfaceDamageCue>((in SurfaceDamageCue c, float k) => new SurfaceDamageCue(c.Target, c.Integrity01, c.Stage, c.WorldPoint, c.Radius, S(c.Burn01, k)))

                // Explosiones, fuego, escombros, sangre
                .Scale<ExplosionBurstCue>((in ExplosionBurstCue c, float k) => new ExplosionBurstCue(c.Kind, c.Position, c.Normal, c.Scale * k, c.Surface))
                .Scale<DebrisBurstCue>((in DebrisBurstCue c, float k) => new DebrisBurstCue(c.Position, c.Direction, c.Material, S(c.Amount01, k), c.Hot))
                .Scale<CraterCue>((in CraterCue c, float k) => new CraterCue(c.CraterId, c.Position, c.Normal, c.Radius * k, c.Surface, c.Active))
                .Release<CraterCue>((in CraterCue c) => !c.Active)
                .Scale<FireFxCue>((in FireFxCue c, float k) => new FireFxCue(c.FireId, c.Position, c.Radius, S(c.Intensity01, k), c.Active))
                .Release<FireFxCue>((in FireFxCue c) => !c.Active)
                .Scale<FirePoolCue>((in FirePoolCue c, float k) => new FirePoolCue(c.AreaId, c.Position, c.Radius * k, c.DurationSeconds, c.Active))
                .Release<FirePoolCue>((in FirePoolCue c) => !c.Active)
                .Scale<FlameCue>((in FlameCue c, float k) => new FlameCue(c.FlameId, c.Position, c.Size, S(c.Intensity01, k), c.Active))
                .Release<FlameCue>((in FlameCue c) => !c.Active)
                .Scale<BurnVisualCue>((in BurnVisualCue c, float k) => new BurnVisualCue(c.Target, S(c.Burn01, k), S(c.Heat01, k), c.WorldOrigin))
                .Release<BurnVisualCue>((in BurnVisualCue c) => c.Burn01 <= 0f && c.Heat01 <= 0f)
                .Scale<HeatGlowCue>((in HeatGlowCue c, float k) => new HeatGlowCue(c.Target, S(c.Heat01, k), c.CoolSeconds))
                .Release<HeatGlowCue>((in HeatGlowCue c) => c.Heat01 <= 0f)
                .Scale<HeatHazeCue>((in HeatHazeCue c, float k) => new HeatHazeCue(c.SourceId, c.Position, c.Radius, S(c.Strength01, k), c.Active))
                .Release<HeatHazeCue>((in HeatHazeCue c) => !c.Active)
                .Scale<BloodSplatterCue>((in BloodSplatterCue c, float k) => new BloodSplatterCue(c.Position, c.Direction, S(c.Amount01, k)))
                .Scale<BloodDripCue>((in BloodDripCue c, float k) => new BloodDripCue(c.Target, c.WorldPoint, c.Normal, S(c.Amount01, k)))
                .Scale<BloodPoolCue>((in BloodPoolCue c, float k) => new BloodPoolCue(c.PoolId, c.Position, c.Normal, c.Radius * k, c.GrowSeconds, c.Active))
                .Release<BloodPoolCue>((in BloodPoolCue c) => !c.Active)
                .Scale<GlassCrackCue>((in GlassCrackCue c, float k) => new GlassCrackCue(c.Target, c.WorldPoint, S(c.Crack01, k), c.Shatter, c.Direction))

                // Cierres sin magnitud escalable: lo que se apaga debe pasar siempre
                .Release<GrenadeFlightCue>((in GrenadeFlightCue c) => !c.Active)
                .Release<GroundMarkerCue>((in GroundMarkerCue c) => !c.Active)
                .Release<SignalSmokeCue>((in SignalSmokeCue c) => !c.Active)

                // Pantalla
                .Scale<CameraShakeCue>((in CameraShakeCue c, float k) => new CameraShakeCue(c.WorldPosition, S(c.Strength01, k), c.DurationSeconds))
                .Scale<ScreenShockCue>((in ScreenShockCue c, float k) => new ScreenShockCue(c.WorldPosition, S(c.Strength01, k), c.DurationSeconds))
                .Scale<DamageVignetteCue>((in DamageVignetteCue c, float k) => new DamageVignetteCue(S(c.Hit01, k), S(c.LowHealth01, k), S(c.Burning01, k), c.WorldDirection))
                .Release<DamageVignetteCue>((in DamageVignetteCue c) => c.Hit01 <= 0f && c.LowHealth01 <= 0f && c.Burning01 <= 0f)
                .Scale<CursadaPostCue>((in CursadaPostCue c, float k) => new CursadaPostCue(c.Pass, c.On, S(c.Amount01, k)))
                .Release<CursadaPostCue>((in CursadaPostCue c) => !c.On)

                // Outline
                .Scale<OutlineStateCue>((in OutlineStateCue c, float k) => new OutlineStateCue(c.Target, c.Category, c.Enabled, S(c.Boost01, k)))
                .Release<OutlineStateCue>((in OutlineStateCue c) => !c.Enabled)

                // Logros
                .Scale<HitMarkerCue>((in HitMarkerCue c, float k) => new HitMarkerCue(c.Zone, c.Lethal, S(c.Strength01, k)))
                .Scale<StreakAuraCue>((in StreakAuraCue c, float k) => new StreakAuraCue(c.Level, S(c.Level01, k), S(c.Pulse01, k), c.Fury))
                .Release<StreakAuraCue>((in StreakAuraCue c) => c.Level <= 0 || c.Level01 <= 0f)
                .Release<ObjectiveBeaconCue>((in ObjectiveBeaconCue c) => c.State == ObjectiveState.Hidden)

                // Sonido (sólo la intensidad del efecto; el volumen general lo aplica el servicio de audio con SettingsService.MasterVolume)
                .Scale<SoundCue>((in SoundCue c, float k) => new SoundCue(c.Id, c.Position, S(c.Volume01, k), c.Pitch))
                .Scale<SoundLoopCue>((in SoundLoopCue c, float k) => new SoundLoopCue(c.Id, c.Key, c.Position, c.On, S(c.Volume01, k)))
                .Release<SoundLoopCue>((in SoundLoopCue c) => !c.On);
        }

        private static float S(float value01, float k) => Mathf.Clamp01(value01 * k);
    }
}
