// VFXFinal · WP-22 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de <c>Lg04_RachaBajasView</c> (LG-04 · Racha de bajas, post proceso dinámico de pantalla completa).
    /// Todo número de la vista sale de acá. Los nombres de los globals tienen que coincidir con los del grafo
    /// <c>Shaders/LG-04_AuraRacha.shadergraph</c> (los escribe el builder del grafo con las mismas constantes).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-04 Racha de bajas", fileName = "Lg04_RachaBajasViewConfig")]
    public sealed class Lg04_RachaBajasViewConfig : ScriptableObject
    {
        public const string DefaultIntensityGlobal = "_VFX_RachaIntensidad";
        public const string DefaultPulseGlobal = "_VFX_RachaPulso";
        public const string DefaultFuryGlobal = "_VFX_RachaFuria";

        [Header("Globals del shader (por cámara)")]
        [Tooltip("Intensidad del aura (0..1): el nivel de la racha suavizado.")]
        public string IntensityGlobal = DefaultIntensityGlobal;

        [Tooltip("Latido de la baja nueva (0..1): salta a 1 y cae en PulseSeconds.")]
        public string PulseGlobal = DefaultPulseGlobal;

        [Tooltip("Furia del juego (0..1): ya trae el vaivén calculado por la vista (frecuencia limitada).")]
        public string FuryGlobal = DefaultFuryGlobal;

        [Header("Tiempos")]
        [Tooltip("Constante de tiempo con la que la intensidad sigue al nivel (sube y baja suave).")]
        [Min(0.01f)]
        public float LevelSmoothSeconds = 0.25f;

        [Tooltip("Segundos en que un latido se apaga.")]
        [Min(0.05f)]
        public float PulseSeconds = 0.45f;

        [Tooltip("Exponente de la caída del latido (2 = cae rápido y termina suave).")]
        [Min(0.1f)]
        public float PulseDecayExponent = 2f;

        [Tooltip("Constante de tiempo con la que entra y sale la furia.")]
        [Min(0.01f)]
        public float FurySmoothSeconds = 0.3f;

        [Tooltip("Segundos sin bajas tras los que el aura de racha se funde a 0 (0 = no se funde). La furia no se funde.")]
        [Min(0f)]
        public float FadeAfterSeconds;

        [Tooltip("Duración del fundido.")]
        [Min(0.05f)]
        public float FadeSeconds = 0.4f;

        [Tooltip("Cuánto de la furia llega a la pantalla (menos de 1 la deja en un filete fino).")]
        [Range(0f, 1f)]
        public float FuryScale = 1f;

        [Header("Furia (vaivén)")]
        [Tooltip("Vaivén de la furia con intensidad 1 (ciclos por segundo). Menor a 3 siempre (WCAG 2.3.1).")]
        [Range(0.2f, 2.9f)]
        public float FuryBeatsPerSecond = 1.6f;

        [Tooltip("Vaivén con intensidad efectiva 0,5 o menos (lo que deja 'reducir destellos'): más lento.")]
        [Range(0.2f, 2.9f)]
        public float CalmFuryBeatsPerSecond = 0.7f;

        [Tooltip("Piso del vaivén (0..1): la furia nunca se apaga del todo entre latidos.")]
        [Range(0f, 1f)]
        public float FuryFloor = 0.45f;

        [Tooltip("Profundidad del vaivén con intensidad efectiva 0,5 o menos (1 = la misma que con intensidad 1).")]
        [Range(0f, 1f)]
        public float CalmFuryDepth = 0.4f;

        [Header("Límites")]
        [Tooltip("Por debajo de este valor un canal se considera apagado (la vista deja de cargar los globals).")]
        [Range(0f, 0.05f)]
        public float Epsilon = 0.001f;
    }
}
