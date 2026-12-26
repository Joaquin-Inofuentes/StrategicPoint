// VFXFinal · WP-24 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Cuentas de pantalla de LG-08, puras: tamaño del cuadro de la cámara a una distancia, dónde queda la cinta (arriba,
    /// en el tercio superior) y la posición de la banda que la vista coloca delante de la cámara.
    /// </summary>
    public static class Lg08_MisionCumplidaMath
    {
        /// <summary>Ancho de la malla M_Cinta_Banner (WP-17): 4 m, borde fijo en x = 0.</summary>
        public const float RibbonMeshWidth = 4f;

        /// <summary>Alto de la malla M_Cinta_Banner (WP-17): 1 m, de y = -0,5 a 0,5.</summary>
        public const float RibbonMeshHeight = 1f;

        /// <summary>Alto del cuadro visible a <paramref name="distance"/> metros de la cámara.</summary>
        public static float FrustumHeight(float distance, float verticalFovDegrees, bool orthographic, float orthographicSize)
        {
            if (orthographic)
            {
                return Mathf.Max(0.0001f, 2f * orthographicSize);
            }

            float fov = Mathf.Clamp(verticalFovDegrees, 1f, 179f);
            return Mathf.Max(0.0001f, 2f * Mathf.Max(distance, 0f) * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
        }

        /// <summary>Distancia segura de la superposición: nunca más cerca que 1,5 veces el plano cercano.</summary>
        public static float SafeDistance(float wanted, float nearClip, float farClip)
        {
            float d = Mathf.Max(wanted, nearClip * 1.5f);
            return farClip > nearClip ? Mathf.Min(d, (nearClip + farClip) * 0.5f) : d;
        }

        /// <summary>Escala uniforme de la raíz de la cinta para que ocupe <paramref name="widthFraction"/> del ancho.</summary>
        public static float RibbonScale(float frustumWidth, float widthFraction)
        {
            return Mathf.Max(0.0001f, frustumWidth * Mathf.Clamp(widthFraction, 0.1f, 1f) / RibbonMeshWidth);
        }

        /// <summary>
        /// Altura (en el espacio de la superposición, 0 = centro de pantalla) de la cinta: baja desde arriba de la pantalla
        /// hasta <paramref name="restFraction"/> x alto con rebote, y al final vuelve a subir.
        /// </summary>
        public static float RibbonHeight(float frustumHeight, float restFraction, float ribbonWorldHeight, float drop01, float rise01,
            float overshoot)
        {
            float rest = frustumHeight * restFraction;
            float start = frustumHeight * 0.5f + ribbonWorldHeight;
            float y = Mathf.LerpUnclamped(start, rest, Lg08_MisionCumplidaTimeline.EaseOutBack(drop01, overshoot));
            return Mathf.Lerp(y, start, Lg08_MisionCumplidaTimeline.EaseIn(rise01));
        }

        /// <summary>Amplitud de la onda de la cinta: grande mientras baja, chica cuando se asienta.</summary>
        public static float WaveAmplitude(float dropAmplitude, float restAmplitude, float drop01)
        {
            return Mathf.Lerp(dropAmplitude, restAmplitude, Lg08_MisionCumplidaTimeline.SmoothStep01(drop01));
        }

        /// <summary>Franjas de cine 0..1 a partir de la profundidad de la cámara lenta (suavizadas).</summary>
        public static float Bars(float slowness01)
        {
            return Lg08_MisionCumplidaTimeline.SmoothStep01(Mathf.Clamp01(slowness01 * 1.6f));
        }

        /// <summary>Dilatación del tramo lento con la intensidad del efecto: 1 - (1 - k) x min(intensidad, 1).</summary>
        public static float SlowScaleFor(float slowScale, float intensity)
        {
            float k = Mathf.Clamp(slowScale, 0.05f, 1f);
            float i = float.IsNaN(intensity) ? 1f : Mathf.Clamp01(intensity);
            return 1f - (1f - k) * i;
        }
    }
}
