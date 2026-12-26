// VFXFinal · WP-13 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Frecuencias de las sondas, radios y cupos del puente (anexo D SP, 4 y anexo F SP, 6: fase cada cuadro, racha a
    /// 10 Hz, fuego a 5 Hz, outline a 2 Hz). Valores del juego en <see cref="Standard"/>; un asset
    /// (<see cref="BridgeSettingsAsset"/>) los puede cambiar sin tocar código. Un valor no positivo o NaN se reemplaza por
    /// el estándar al resolver (<see cref="Resolved"/>).
    /// </summary>
    public readonly struct SpBridgeSettings
    {
        public readonly float StreakPeriod;
        public readonly float FirePeriod;
        public readonly float OutlinePeriod;
        public readonly float PickupPeriod;
        public readonly float RingPeriod;
        public readonly float InstanceScanPeriod;
        public readonly float CameraCheckPeriod;
        public readonly float AudioGainsPeriod;

        /// <summary>Distancia (m) a la cámara hasta la que un soldado recibe contorno (anexo B SP, 2: 60 m en Bosque).</summary>
        public readonly float OutlineRadius;

        /// <summary>Contornos registrados a la vez (el modelo de Fase 1 admite 64; el cupo real lo baja el perfil).</summary>
        public readonly int OutlineQuota;

        /// <summary>Segundos de la bengala que marca el objetivo del anillo.</summary>
        public readonly float FlareSeconds;

        /// <summary>Segundos de un incendio de área por contagio de vegetación (el juego no lo dice).</summary>
        public readonly float AreaFireSeconds;

        /// <summary>Segundos en los que un objeto encendido llega a "quemado" (Burn01 = 1) si el juego no lo apaga antes.</summary>
        public readonly float BurnSeconds;

        /// <summary>Etapas de daño de un destruible (el juego usa 0..3, con 3 = derrumbado: <c>ObstacleMarker.cs:97</c>).</summary>
        public readonly int DestructibleStages;

        public SpBridgeSettings(
            float streakPeriod, float firePeriod, float outlinePeriod, float pickupPeriod, float ringPeriod,
            float instanceScanPeriod, float cameraCheckPeriod, float audioGainsPeriod, float outlineRadius, int outlineQuota,
            float flareSeconds, float areaFireSeconds, float burnSeconds, int destructibleStages)
        {
            StreakPeriod = streakPeriod;
            FirePeriod = firePeriod;
            OutlinePeriod = outlinePeriod;
            PickupPeriod = pickupPeriod;
            RingPeriod = ringPeriod;
            InstanceScanPeriod = instanceScanPeriod;
            CameraCheckPeriod = cameraCheckPeriod;
            AudioGainsPeriod = audioGainsPeriod;
            OutlineRadius = outlineRadius;
            OutlineQuota = outlineQuota;
            FlareSeconds = flareSeconds;
            AreaFireSeconds = areaFireSeconds;
            BurnSeconds = burnSeconds;
            DestructibleStages = destructibleStages;
        }

        /// <summary>Los valores del anexo D SP para StrategicPoint.</summary>
        public static SpBridgeSettings Standard()
        {
            return new SpBridgeSettings(0.1f, 0.2f, 0.5f, 0.1f, 0.5f, 1f, 0.5f, 1f, 60f, 24, 30f, 8f, 6f, 4);
        }

        /// <summary>Copia con los valores inválidos reemplazados por los estándar.</summary>
        public SpBridgeSettings Resolved()
        {
            SpBridgeSettings d = Standard();
            return new SpBridgeSettings(
                Pick(StreakPeriod, d.StreakPeriod), Pick(FirePeriod, d.FirePeriod), Pick(OutlinePeriod, d.OutlinePeriod),
                Pick(PickupPeriod, d.PickupPeriod), Pick(RingPeriod, d.RingPeriod), Pick(InstanceScanPeriod, d.InstanceScanPeriod),
                Pick(CameraCheckPeriod, d.CameraCheckPeriod), Pick(AudioGainsPeriod, d.AudioGainsPeriod),
                Pick(OutlineRadius, d.OutlineRadius), OutlineQuota > 0 ? OutlineQuota : d.OutlineQuota,
                Pick(FlareSeconds, d.FlareSeconds), Pick(AreaFireSeconds, d.AreaFireSeconds), Pick(BurnSeconds, d.BurnSeconds),
                DestructibleStages >= 2 ? DestructibleStages : d.DestructibleStages);
        }

        private static float Pick(float value, float fallback)
        {
            return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value) ? value : fallback;
        }

        public override string ToString()
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "racha {0}s, fuego {1}s, outline {2}s ({3} m, cupo {4})", StreakPeriod, FirePeriod, OutlinePeriod,
                OutlineRadius, OutlineQuota);
        }

        /// <summary>Para pruebas: true si todos los períodos son positivos y finitos.</summary>
        public bool IsValid => Math.Min(Math.Min(StreakPeriod, FirePeriod), Math.Min(OutlinePeriod, PickupPeriod)) > 0f
            && OutlineQuota > 0 && DestructibleStages >= 2;
    }
}
