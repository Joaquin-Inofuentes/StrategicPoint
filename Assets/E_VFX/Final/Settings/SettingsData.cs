// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Contenido de <c>vfxfinal_ajustes.json</c>. Sólo campos públicos serializables por <c>JsonUtility</c> (sin
    /// diccionarios). Un archivo leído se valida y migra antes de usarse (<see cref="SettingsValidator"/>,
    /// <see cref="SettingsMigrator"/>).
    /// </summary>
    [Serializable]
    public sealed class SettingsData
    {
        /// <summary>Versión del formato (0 = archivo sin versión).</summary>
        public int version = SettingsMigrator.CurrentVersion;

        /// <summary>Integración con el juego encendida.</summary>
        public bool integrationEnabled = true;

        /// <summary>Perfil de calidad elegido.</summary>
        public QualityProfile quality = QualityProfile.Auto;

        /// <summary>Escala de render de URP.</summary>
        public float renderScale = 1f;

        /// <summary>Volumen de nuestros sonidos (0 a 1), aparte de los volúmenes del juego.</summary>
        public float masterVolume = 1f;

        /// <summary>Los 39 efectos.</summary>
        public List<EffectSettingData> effects = new List<EffectSettingData>();

        /// <summary>Outline.</summary>
        public OutlineSettingsData outline = new OutlineSettingsData();

        /// <summary>Rendimiento.</summary>
        public PerformanceSettingsData performance = new PerformanceSettingsData();

        /// <summary>Accesibilidad.</summary>
        public AccessibilitySettingsData accessibility = new AccessibilitySettingsData();

        /// <summary>Logros desbloqueados: bit i = <c>AchievementId</c> i.</summary>
        public int unlockedMask;

        /// <summary>Efectos de cursada apagados: bit i = CU-(i+1).</summary>
        public int cursadaOffMask;

        /// <summary>Bloque "CAMPO DE BATALLA": bit i = grupo i de los efectos de campo apagado.</summary>
        public int campoOffMask;

        /// <summary>Intensidad de los efectos de campo (0 a 1). Ausente en el archivo = 1.</summary>
        public float campoIntensity = 1f;
    }
}
