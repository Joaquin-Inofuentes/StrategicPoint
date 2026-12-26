// VFXFinal · WP-13 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// <c>BridgeSettingsAsset</c> del anexo E SP, 3.1: frecuencias de las sondas, radios y cupos del puente como datos.
    /// Opcional: sin asset rige <see cref="SpBridgeSettings.Standard"/>. Lo referencia <see cref="SpRootProfile"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "VFXF_BridgeSettings", menuName = "VFXFinal/StrategicPoint/Ajustes del puente")]
    public sealed class BridgeSettingsAsset : ScriptableObject
    {
        [Header("Períodos de las sondas (segundos)")]
        [SerializeField] private float streakPeriod = 0.1f;
        [SerializeField] private float firePeriod = 0.2f;
        [SerializeField] private float outlinePeriod = 0.5f;
        [SerializeField] private float pickupPeriod = 0.1f;
        [SerializeField] private float ringPeriod = 0.5f;
        [SerializeField] private float instanceScanPeriod = 1f;
        [SerializeField] private float cameraCheckPeriod = 0.5f;
        [SerializeField] private float audioGainsPeriod = 1f;

        [Header("Contorno")]
        [SerializeField] private float outlineRadius = 60f;
        [SerializeField] private int outlineQuota = 24;

        [Header("Objetivos y fuego")]
        [SerializeField] private float flareSeconds = 30f;
        [SerializeField] private float areaFireSeconds = 8f;
        [SerializeField] private float burnSeconds = 6f;
        [SerializeField] private int destructibleStages = 4;

        /// <summary>Los valores del asset, ya resueltos (los inválidos pasan a los estándar).</summary>
        public SpBridgeSettings ToSettings()
        {
            return new SpBridgeSettings(
                streakPeriod, firePeriod, outlinePeriod, pickupPeriod, ringPeriod, instanceScanPeriod, cameraCheckPeriod,
                audioGainsPeriod, outlineRadius, outlineQuota, flareSeconds, areaFireSeconds, burnSeconds,
                destructibleStages).Resolved();
        }
    }
}
