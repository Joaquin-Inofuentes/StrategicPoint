// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>De dónde saca la vista de PS-04 la altura del suelo donde caen las gotas y quedan las manchas.</summary>
    public enum Ps04_GroundHeightMode
    {
        /// <summary>La altura de la vista director (el builder la apoya en el piso de la estación).</summary>
        ViewTransform = 0,

        /// <summary>Un valor fijo de mundo (<see cref="Ps04_SalpicaduraSangreViewConfig.FixedGroundHeight"/>).</summary>
        Fixed = 1,

        /// <summary>El piso que está debajo del punto de impacto (raycast; azoteas y desniveles).</summary>
        Raycast = 2,
    }

    /// <summary>
    /// Ajustes de la vista de la salpicadura de sangre (PS-04, efecto 19). Todo número que usa la vista sale de acá:
    /// cantidades por ráfaga, velocidades, apertura del cono, gravedad, duración de manchas y bruma, colores y el pool
    /// de emisores (cada salpicadura es una instancia del VFX en la posición del cue).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PS-04 Salpicadura de sangre", fileName = "Ps04_SalpicaduraSangreViewConfig")]
    public sealed class Ps04_SalpicaduraSangreViewConfig : ScriptableObject
    {
        [Header("Suelo")]
        [Tooltip("ViewTransform: el suelo es la altura de la vista director. Fixed: FixedGroundHeight (mundo). El cue no trae suelo.")]
        public Ps04_GroundHeightMode GroundHeightMode = Ps04_GroundHeightMode.ViewTransform;

        [Tooltip("Altura de mundo del suelo cuando GroundHeightMode = Fixed.")]
        public float FixedGroundHeight;

        [Header("Cantidades (cantidad del cue 0..1 interpola entre mínimo y máximo)")]
        [Min(0)] public int DropsMin = 24;
        [Min(0)] public int DropsMax = 90;
        [Min(0)] public int MistCount = 14;
        [Min(0)] public int StainsMin = 4;
        [Min(0)] public int StainsMax = 18;

        [Header("Vuelo de las gotas")]
        [Tooltip("Velocidad mínima (m/s) a lo largo de la dirección del golpe.")]
        [Min(0f)] public float SpeedMin = 2f;

        [Tooltip("Velocidad máxima (m/s) a lo largo de la dirección del golpe.")]
        [Min(0f)] public float SpeedMax = 7f;

        [Tooltip("Apertura total del cono de gotas (grados).")]
        [Range(0f, 120f)] public float SpreadDegrees = 35f;

        [Tooltip("Gravedad (m/s², hacia abajo).")]
        [Min(0f)] public float Gravity = 9.81f;

        [Tooltip("Vida máxima de una gota (s); debe coincidir con el tope del grafo (1,3 s).")]
        [Min(0.1f)] public float DropLifetimeMax = 1.3f;

        [Header("Bruma y manchas")]
        [Tooltip("Duración visible de la bruma roja (s).")]
        [Min(0.05f)] public float MistSeconds = 0.35f;

        [Tooltip("Duración de las manchas en el piso (s): se oscurecen y se borran al final (Duracion Manchas).")]
        [Min(0.1f)] public float StainSeconds = 2.2f;

        [Tooltip("Retraso mínimo y máximo (s) entre el golpe y la aparición de las manchas (tiempo de vuelo).")]
        public Vector2 StainDelayRange = new Vector2(0.15f, 1.2f);

        [Tooltip("Alto de las manchas sobre el suelo (m), para que no peleen con el piso.")]
        [Min(0f)] public float StainLift = 0.004f;

        [Header("Colores (HDR; el alfa multiplica)")]
        public Color BloodColor = new Color(0.32f, 0.015f, 0.02f, 1f);
        public Color MistColor = new Color(0.38f, 0.03f, 0.03f, 0.45f);

        [Header("Pool de emisores (una instancia del VFX por salpicadura)")]
        public PoolSettings Pool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 6f);

        [Tooltip("Cuadros seguidos sin que avance el reloj del ámbito para pausar el VFX (estación en pausa o dormida).")]
        [Min(1)] public int StillFramesToPause = 4;

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            GroundHeightMode = Ps04_GroundHeightMode.ViewTransform;
            FixedGroundHeight = 0f;
            DropsMin = 24;
            DropsMax = 90;
            MistCount = 14;
            StainsMin = 4;
            StainsMax = 18;
            SpeedMin = 2f;
            SpeedMax = 7f;
            SpreadDegrees = 35f;
            Gravity = 9.81f;
            DropLifetimeMax = 1.3f;
            MistSeconds = 0.35f;
            StainSeconds = 2.2f;
            StainDelayRange = new Vector2(0.15f, 1.2f);
            StainLift = 0.004f;
            BloodColor = new Color(0.32f, 0.015f, 0.02f, 1f);
            MistColor = new Color(0.38f, 0.03f, 0.03f, 0.45f);
            Pool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 6f);
            StillFramesToPause = 4;
        }
    }
}
