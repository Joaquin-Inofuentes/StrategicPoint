// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de la vista de PS-03 (Fuego y chispas): pool de emisores, emisión por intensidad, forma, luz que
    /// parpadea, viento y paso de la simulación. Todo número de la vista sale de acá (plan, 6.1, regla 2).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PS-03 Fuego y chispas", fileName = "Ps03_FuegoChispasViewConfig")]
    public sealed class Ps03_FuegoChispasViewConfig : ScriptableObject
    {
        [Header("Pool de emisores")]
        [Tooltip("Precalentar 4, máximo 12. Con el tope lleno, un fuego más intenso toma el emisor del más débil (lo decide la vista; el pool descarta).")]
        public PoolSettings Pool = new PoolSettings(4, 12, OverflowPolicy.DropNew, 0f);

        [Header("Emisión (partículas por segundo con intensidad 1 y radio de referencia)")]
        [Min(0f)] public float FlameRate = 80f;
        [Min(0f)] public float SparkRate = 22f;
        [Min(0f)] public float SmokeRate = 12f;
        [Min(0f)] public float EmberRate = 9f;

        [Tooltip("Multiplicador de emisión con intensidad 0 (x) y 1 (y): emisión = Lerp(x, y, intensidad).")]
        public Vector2 EmissionByIntensity = new Vector2(0.25f, 1f);

        [Tooltip("Multiplicador de tamaño con intensidad 0 (x) y 1 (y).")]
        public Vector2 SizeByIntensity = new Vector2(0.6f, 1f);

        [Header("Forma")]
        [Tooltip("Radio (m) para el que valen las tasas de emisión; un fuego más grande emite en proporción a su radio.")]
        [Min(0.05f)] public float ReferenceRadius = 1f;

        [Tooltip("Tope inferior (x) y superior (y) del factor de radio de la emisión.")]
        public Vector2 RadiusFactorRange = new Vector2(0.4f, 2.5f);

        [Tooltip("Radio de la forma de emisión = radio del cue por este factor (las llamas quedan adentro del charco).")]
        [Range(0.1f, 1.5f)] public float ShapeRadiusFactor = 0.8f;

        [Tooltip("Segundos en que la intensidad visible llega a la pedida (encendido y cambios).")]
        [Min(0.01f)] public float RampSeconds = 0.3f;

        [Header("Luz")]
        [Min(0f)] public float LightRange = 4.5f;
        [Min(0f)] public float LightIntensity = 2.6f;
        public Color LightColor = new Color(1f, 0.55f, 0.2f, 1f);
        [Tooltip("Altura (m) de la luz sobre la base del fuego.")]
        [Min(0f)] public float LightHeight = 0.6f;
        [Tooltip("Amplitud del parpadeo (0..1): la luz oscila entre (1 - amplitud) y 1 de su valor.")]
        [Range(0f, 1f)] public float LightFlickerAmplitude = 0.3f;
        [Tooltip("Frecuencia del parpadeo (Hz): seno + ruido con el reloj del ámbito.")]
        [Min(0f)] public float LightFlickerFrequency = 7f;
        [Tooltip("Segundos en que la luz se apaga al extinguirse el fuego.")]
        [Min(0.01f)] public float LightFadeSeconds = 0.4f;

        [Header("Viento (m/s por unidad de fuerza del WindCue)")]
        [Min(0f)] public float WindFlameLean = 0.6f;
        [Min(0f)] public float WindSparkPush = 1.2f;
        [Min(0f)] public float WindSmokePush = 2.2f;

        [Header("Simulación")]
        [Tooltip("Paso máximo (s) de cada sub-paso de la simulación de partículas (se simula con el reloj del ámbito).")]
        [Min(0.005f)] public float SimulationStep = 1f / 30f;
        [Tooltip("Sub-pasos como máximo por cuadro (si el reloj saltó más, se descarta el resto).")]
        [Min(1)] public int MaxSubsteps = 12;
        [Tooltip("Tope de seguridad (s) desde que se apaga hasta devolverse al pool, aunque queden partículas.")]
        [Min(0.5f)] public float MaxLingerSeconds = 6f;

        /// <summary>Factor de emisión por radio, recortado a <see cref="RadiusFactorRange"/>.</summary>
        public float RadiusFactor(float radius)
        {
            float reference = ReferenceRadius > 0.05f ? ReferenceRadius : 0.05f;
            float factor = radius / reference;
            return Mathf.Clamp(factor, RadiusFactorRange.x, RadiusFactorRange.y);
        }

        /// <summary>Multiplicador de emisión para una intensidad (0..1).</summary>
        public float EmissionScale(float intensity01)
        {
            return Mathf.Lerp(EmissionByIntensity.x, EmissionByIntensity.y, Mathf.Clamp01(intensity01));
        }

        /// <summary>Multiplicador de tamaño para una intensidad (0..1).</summary>
        public float SizeScale(float intensity01)
        {
            return Mathf.Lerp(SizeByIntensity.x, SizeByIntensity.y, Mathf.Clamp01(intensity01));
        }

        /// <summary>Parpadeo de la luz con los valores de este asset (ver <see cref="FlickerAt"/>).</summary>
        public float Flicker(float time, float seed)
        {
            return FlickerAt(time, seed, LightFlickerAmplitude, LightFlickerFrequency);
        }

        /// <summary>
        /// Factor de parpadeo de la luz (en [1 - amplitud, 1]): seno a la frecuencia dada mezclado con dos senos
        /// desfasados (cuasi ruido), con la semilla del emisor como fase. Puro: se prueba sin Unity.
        /// </summary>
        public static float FlickerAt(float time, float seed, float amplitude01, float frequency)
        {
            float amplitude = Mathf.Clamp01(amplitude01);
            float w = 2f * Mathf.PI * frequency;
            float a = 0.5f + 0.5f * Mathf.Sin(w * time + seed);
            float b = 0.5f + 0.5f * Mathf.Sin(w * 2.37f * time + seed * 1.7f + 1.3f);
            float c = 0.5f + 0.5f * Mathf.Sin(w * 0.61f * time + seed * 0.3f + 2.1f);
            float wave = a * 0.5f + b * 0.3f + c * 0.2f;
            return 1f - amplitude * wave;
        }
    }
}
