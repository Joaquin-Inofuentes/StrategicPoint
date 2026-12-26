// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de las vistas propias de EC-01: las marcas en el piso (<c>GroundMarkerView</c>, en pool) y las estelas
    /// de los proyectiles que caen (<c>ShellStreakView</c>, en pool). El resto del bombardeo lo dibujan las vistas de
    /// los atómicos, cada una con su config.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Config/EC-01 Bombardeo aéreo", fileName = "Ec01_BombardeoAereoViewConfig")]
    public sealed class Ec01_BombardeoAereoViewConfig : ScriptableObject
    {
        [Header("Marcas en el piso")]
        [Tooltip("Pool de marcas: una por proyectil en vuelo. Tope lleno: se recicla la más vieja.")]
        public PoolSettings MarkerPool = new PoolSettings(5, 12, OverflowPolicy.RecycleOldest, 15f);

        [Tooltip("Color de la marca. En rango (sin HDR): el showcase no tiene bloom ni tonemapping y un valor > 1 se recorta.")]
        public Color MarkerColor = new Color(1f, 0.38f, 0.08f, 1f);

        [Tooltip("Segundos que tarda la marca en apagarse después del impacto.")]
        [Min(0.01f)]
        public float MarkerFadeOutSeconds = 0.3f;

        [Tooltip("Altura (m) de la marca sobre el punto de impacto (evita pelear con el piso).")]
        [Min(0f)]
        public float MarkerLift = 0.03f;

        [Header("Estelas de los proyectiles")]
        [Tooltip("Pool de estelas: una por proyectil en su último tramo.")]
        public PoolSettings StreakPool = new PoolSettings(3, 8, OverflowPolicy.RecycleOldest, 3f);

        [Tooltip("Segundos antes del impacto en que el proyectil aparece y cae (ficha: 0,4 s).")]
        [Min(0.05f)]
        public float StreakSeconds = 0.4f;

        [Tooltip("Desde dónde cae, relativo al punto de impacto (m): alto y un poco hacia atrás y a la izquierda.")]
        public Vector3 StreakOrigin = new Vector3(-3f, 24f, 7f);

        [Tooltip("Estiramiento del proyectil a lo largo de su caída (1 = malla tal cual): se lee como estela de movimiento.")]
        [Min(1f)]
        public float StreakStretch = 3f;
    }

    /// <summary>Cuentas puras de las vistas de EC-01 (para las vistas y los tests).</summary>
    public static class Ec01_BombardeoAereoMath
    {
        /// <summary>Avance 0..1 de una marca: 0 al encenderse, 1 en el momento previsto del impacto.</summary>
        public static float MarkerProgress(float now, float shownAt, float secondsToImpact)
        {
            if (!(secondsToImpact > 1e-4f))
            {
                return 1f;
            }

            return Mathf.Clamp01((now - shownAt) / secondsToImpact);
        }

        /// <summary>Opacidad 1..0 de una marca que se retira: lineal en <paramref name="fadeSeconds"/>.</summary>
        public static float MarkerFade(float now, float retiredAt, float fadeSeconds)
        {
            if (!(fadeSeconds > 1e-4f))
            {
                return 0f;
            }

            return 1f - Mathf.Clamp01((now - retiredAt) / fadeSeconds);
        }

        /// <summary>
        /// Posición de un proyectil que cae de <paramref name="from"/> a <paramref name="to"/> entre
        /// <paramref name="start"/> y <paramref name="end"/>, acelerando (t²: la gravedad se nota en el último tramo).
        /// </summary>
        public static Vector3 StreakPosition(Vector3 from, Vector3 to, float start, float end, float now)
        {
            float span = end - start;
            float t = span > 1e-4f ? Mathf.Clamp01((now - start) / span) : 1f;
            return Vector3.LerpUnclamped(from, to, t * t);
        }
    }
}
