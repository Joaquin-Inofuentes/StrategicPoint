// VFXFinal · A7 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de la vista de EX-06 (Lluvia o ceniza): seguimiento de cámara, tasas de los dos aparejos Shuriken,
    /// fundido entre aparejos, viento, humedad de la maqueta y paso de la simulación. Todo número de la vista sale de acá.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EX-06 Lluvia o ceniza", fileName = "Ex06_ClimaViewConfig")]
    public sealed class Ex06_ClimaViewConfig : ScriptableObject
    {
        [Header("Aparejos")]
        [Tooltip("Además de XZ, seguir la altura de la cámara (juego). En el showcase, apagado.")]
        public bool FollowCameraHeight;

        [Tooltip("Con la caja siguiendo a la cámara: radio (m) sin lluvia alrededor de ella y gotas finas en pantalla (0 = como viene).")]
        [Min(0f)] public float NearClearRadius;

        [Tooltip("Con FollowCameraHeight: el piso de las partículas queda esta distancia por debajo de la cámara (m).")]
        public float FloorBelowCamera = 2f;

        [Tooltip("Tamaño (x, z) de las cajas de lluvia y ceniza; 0 = el del prefab. Con valor, también aplica MaxRainParticles y MaxAshParticles.")]
        public Vector2 AreaOverride = Vector2.zero;

        [Tooltip("Seguir en XZ a la cámara principal (en el juego). En el showcase queda fija sobre la estación.")]
        public bool FollowCamera;

        [Tooltip("Tope de partículas del aparejo de lluvia (gotas). Lo aplica el builder al ParticleSystem.")]
        [Min(1)] public int MaxRainParticles = 2000;

        [Tooltip("Tope de partículas del aparejo de ceniza (copos). Lo aplica el builder al ParticleSystem.")]
        [Min(1)] public int MaxAshParticles = 1000;

        [Tooltip("Segundos que tarda un aparejo en ir de 0 a 1 (la transición lluvia <-> ceniza dura esto por intensidad).")]
        [Min(0.05f)] public float CrossfadeSeconds = 2f;

        [Header("Emisión (partículas por segundo con intensidad 1)")]
        [Min(0f)] public float RainRate = 2600f;
        [Min(0f)] public float MistRate = 6f;
        [Min(0f)] public float AshRate = 150f;
        [Tooltip("Fracción de la ceniza que sale como ascuas encendidas (sistema aparte).")]
        [Range(0f, 0.5f)] public float EmberFraction = 0.05f;

        [Tooltip("_Intensidad del shader con el aparejo en 0 (x) y en 1 (y): las partículas que quedan se desvanecen al fundir.")]
        public Vector2 ShaderIntensityRange = new Vector2(0.5f, 1f);

        [Header("Viento (m/s por unidad del viento del cue)")]
        [Min(0f)] public float RainWindSpeed = 9f;
        [Min(0f)] public float AshWindSpeed = 3.5f;
        [Min(0f)] public float MistWindSpeed = 1f;

        [Header("Humedad y ceniza de la maqueta (MaterialPropertyBlock sobre URP/Lit)")]
        [Min(0.01f)] public float WetnessSmoothSeconds = 1f;
        public Color DryColor = new Color(0.55f, 0.56f, 0.58f, 1f);
        public Color WetColor = new Color(0.28f, 0.29f, 0.31f, 1f);
        public Color AshColor = new Color(0.8f, 0.79f, 0.76f, 1f);
        [Range(0f, 1f)] public float AshCoverMax = 0.75f;
        [Range(0f, 1f)] public float DrySmoothness = 0.15f;
        [Range(0f, 1f)] public float WetSmoothness = 0.8f;

        [Header("Simulación")]
        [Tooltip("Paso máximo (s) de cada sub-paso de la simulación (se simula con el reloj del ámbito).")]
        [Min(0.005f)] public float SimulationStep = 1f / 30f;
        [Tooltip("Sub-pasos como máximo por cuadro (si el reloj saltó más, se descarta el resto).")]
        [Min(1)] public int MaxSubsteps = 6;

        /// <summary>_Intensidad del shader para un nivel de aparejo (0..1).</summary>
        public float ShaderIntensity(float level01)
        {
            return Mathf.Lerp(ShaderIntensityRange.x, ShaderIntensityRange.y, Mathf.Clamp01(level01));
        }

        /// <summary>Color de la maqueta (ver <see cref="SurfaceColorAt"/>).</summary>
        public Color SurfaceColor(float wetness01, float ashCover01)
        {
            return SurfaceColorAt(DryColor, WetColor, AshColor, AshCoverMax, wetness01, ashCover01);
        }

        /// <summary>Smoothness de la maqueta (ver <see cref="SurfaceSmoothnessAt"/>).</summary>
        public float SurfaceSmoothness(float wetness01, float ashCover01)
        {
            return SurfaceSmoothnessAt(DrySmoothness, WetSmoothness, AshCoverMax, wetness01, ashCover01);
        }

        /// <summary>
        /// Nivel de un aparejo que va hacia <paramref name="target"/> a velocidad constante (de 0 a 1 en
        /// <paramref name="seconds"/>). Un fundido simétrico: la lluvia baja al mismo ritmo que sube la ceniza, así a
        /// mitad de la transición conviven los dos. Puro: se prueba sin Unity.
        /// </summary>
        public static float Slew(float current, float target, float dt, float seconds)
        {
            float s = seconds > 0.01f ? seconds : 0.01f;
            return Mathf.MoveTowards(current, target, dt > 0f ? dt / s : 0f);
        }

        /// <summary>Suavizado exponencial (constante de tiempo <paramref name="seconds"/>). Puro.</summary>
        public static float Smooth(float current, float target, float dt, float seconds)
        {
            if (!(dt > 0f))
            {
                return current;
            }

            float s = seconds > 0.01f ? seconds : 0.01f;
            float k = 1f - Mathf.Exp(-dt / s);
            float next = current + (target - current) * k;
            return Mathf.Abs(target - next) < 1e-4f ? target : next;
        }

        /// <summary>
        /// Color de la maqueta: del seco al mojado (oscuro) con la humedad; la ceniza lo aclara hasta
        /// <paramref name="ashCoverMax"/> por encima. Puro.
        /// </summary>
        public static Color SurfaceColorAt(Color dry, Color wet, Color ash, float ashCoverMax, float wetness01, float ashCover01)
        {
            Color damp = Color.Lerp(dry, wet, Mathf.Clamp01(wetness01));
            return Color.Lerp(damp, ash, Mathf.Clamp01(ashCover01) * Mathf.Clamp01(ashCoverMax));
        }

        /// <summary>Smoothness: brilla mojada, la ceniza la apaga. Puro.</summary>
        public static float SurfaceSmoothnessAt(float dry, float wet, float ashCoverMax, float wetness01, float ashCover01)
        {
            float glossy = Mathf.Lerp(dry, wet, Mathf.Clamp01(wetness01));
            return Mathf.Lerp(glossy, dry, Mathf.Clamp01(ashCover01) * Mathf.Clamp01(ashCoverMax));
        }
    }
}
