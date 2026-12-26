// VFXFinal · WP-23 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Línea de tiempo de una medalla de LG-09, sin estado ni escena (la usan la vista y las pruebas). Con
    /// <c>t</c> = segundos desde el <c>MedalToastCue</c>:
    /// <list type="bullet">
    /// <item><c>_Aparicion</c>: sube de 0 a 1 en <c>AppearSeconds</c> y vuelve a 0 en los últimos
    /// <c>DisappearSeconds</c>; afuera vale 0 (la medalla no se dibuja).</item>
    /// <item><c>_Giro</c> (radianes): <c>2π x vueltas x (frenado(t / SpinSeconds) - 1)</c>, con frenado cúbico; arranca
    /// de espaldas tras una vuelta y media y termina de frente (0).</item>
    /// <item><c>_Barrido</c>: de 0 a 1 entre <c>SweepStartSeconds</c> y el fin del barrido (0 y 1 = sin banda).</item>
    /// </list>
    /// </summary>
    public static class Lg09_MedallaLogroMath
    {
        public const float DefaultOnScreenSeconds = 2.2f;
        public const float DefaultAppearSeconds = 0.25f;
        public const float DefaultDisappearSeconds = 0.3f;
        public const float DefaultSpinSeconds = 0.9f;
        public const float DefaultSpinTurns = 1.5f;
        public const float DefaultSweepStartSeconds = 0.95f;
        public const float DefaultSweepSeconds = 0.5f;

        private const float Tau = 6.2831853f;

        /// <summary>Arriba a la derecha, a 0,9 m de la cámara (con 60° de campo y 16:9 queda fuera del 40 % central).</summary>
        public static readonly Vector3 DefaultCameraLocalPosition = new Vector3(0.62f, 0.33f, 0.9f);

        /// <summary>Bronce, plata y oro (lineales). El oro es el de las brasas de SH-EL-02 con más brillo.</summary>
        public static readonly Color DefaultBronze = new Color(0.56f, 0.30f, 0.14f, 1f);
        public static readonly Color DefaultSilver = new Color(0.78f, 0.80f, 0.84f, 1f);
        public static readonly Color DefaultGold = new Color(1f, 0.70f, 0.22f, 1f);

        /// <summary>true mientras la medalla está en pantalla.</summary>
        public static bool Visible(float t, float onScreenSeconds)
        {
            return t >= 0f && t < Mathf.Max(0.01f, onScreenSeconds);
        }

        /// <summary>Valor de <c>_Aparicion</c> (0..1).</summary>
        public static float Appear01(float t, float onScreenSeconds, float appearSeconds, float disappearSeconds)
        {
            float total = Mathf.Max(0.01f, onScreenSeconds);
            if (!(t >= 0f) || t >= total)
            {
                return 0f;
            }

            float up = Mathf.Clamp01(t / Mathf.Max(0.01f, appearSeconds));
            float down = Mathf.Clamp01((total - t) / Mathf.Max(0.01f, disappearSeconds));
            return Mathf.Min(up, down);
        }

        /// <summary>Valor de <c>_Giro</c> en radianes: de <c>-2π x vueltas</c> a 0, frenando.</summary>
        public static float Spin(float t, float spinSeconds, float turns)
        {
            float u = Mathf.Clamp01(t / Mathf.Max(0.01f, spinSeconds));
            float inv = 1f - u;
            float eased = 1f - inv * inv * inv;
            return Tau * Mathf.Max(0f, turns) * (eased - 1f);
        }

        /// <summary>Valor de <c>_Barrido</c> (0..1).</summary>
        public static float Sweep01(float t, float sweepStartSeconds, float sweepSeconds)
        {
            return Mathf.Clamp01((t - sweepStartSeconds) / Mathf.Max(0.01f, sweepSeconds));
        }

        /// <summary>Vueltas completas de un ángulo de <c>_Giro</c> (para pruebas: 1,5 al empezar).</summary>
        public static float TurnsOf(float spinRadians)
        {
            return Mathf.Abs(spinRadians) / Tau;
        }

        /// <summary>
        /// Coordenada de viewport (0..1, origen abajo a la izquierda) de un punto en el espacio local de una cámara de
        /// perspectiva con campo vertical <paramref name="verticalFovDegrees"/> y relación <paramref name="aspect"/>.
        /// </summary>
        public static Vector2 Viewport(Vector3 cameraLocal, float verticalFovDegrees, float aspect)
        {
            float z = Mathf.Max(0.0001f, cameraLocal.z);
            float halfHeight = z * Mathf.Tan(0.5f * verticalFovDegrees * Mathf.Deg2Rad);
            float halfWidth = halfHeight * Mathf.Max(0.01f, aspect);
            return new Vector2(0.5f + 0.5f * cameraLocal.x / halfWidth, 0.5f + 0.5f * cameraLocal.y / halfHeight);
        }

        /// <summary>true si el punto queda dentro del rectángulo central que ocupa <paramref name="fraction"/> de cada lado.</summary>
        public static bool InCentralArea(Vector2 viewport, float fraction)
        {
            float half = 0.5f * Mathf.Clamp01(fraction);
            return Mathf.Abs(viewport.x - 0.5f) <= half && Mathf.Abs(viewport.y - 0.5f) <= half;
        }
    }
}
