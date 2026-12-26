// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>Los números de la vista de LG-01 sin el ScriptableObject (los pueden armar los tests sin Unity).</summary>
    public struct Lg01_MarkerTuning
    {
        public float DurationSeconds;
        public float LethalExtraSeconds;
        public float ScaleMin;
        public float ScaleMax;
        public float LethalScale;
        public Color BodyColor;
        public Color HeadColor;
        public Color LethalColor;
        public float RestSpinRadians;
        public float SpinTravelRadians;
        public float DistanceMeters;
        public float ScreenFraction;

        /// <summary>Los mismos valores que la config por defecto.</summary>
        public static Lg01_MarkerTuning CreateDefault()
        {
            return new Lg01_MarkerTuning
            {
                DurationSeconds = 0.18f,
                LethalExtraSeconds = 0.05f,
                ScaleMin = 0.8f,
                ScaleMax = 1.05f,
                LethalScale = 1.25f,
                BodyColor = new Color(1.6f, 1.6f, 1.6f, 1f),
                HeadColor = new Color(2.4f, 1.55f, 0.35f, 1f),
                LethalColor = new Color(2.6f, 0.25f, 0.18f, 1f),
                RestSpinRadians = 0.7854f,
                SpinTravelRadians = 0.12f,
                DistanceMeters = 0.5f,
                ScreenFraction = 0.16f,
            };
        }
    }

    /// <summary>
    /// Cómo se ve UN marcador (LG-01): color, escala, duración y giro, calculados del cue. Cálculo puro (sin llamadas
    /// nativas): lo prueban los tests de EditMode fuera del Editor.
    /// <list type="bullet">
    /// <item>Color: rojo si mató (gana sobre la cabeza), dorado si fue en la cabeza, blanco si no.</item>
    /// <item>Escala: de <c>ScaleMin</c> a <c>ScaleMax</c> según <c>Strength01</c>, por <c>LethalScale</c> si mató;
    /// nunca más de <see cref="MaxScale"/> (el dibujo tiene que entrar en el quad).</item>
    /// <item>Duración: la de la config (+ el extra letal), nunca más de <see cref="MaxSeconds"/>: ningún logro ocupa el
    /// centro de la pantalla más de 0,5 s (el juego usa 0,4 s: más corto no se notaba bajo el aro nativo).</item>
    /// </list>
    /// </summary>
    public readonly struct Lg01_MarkerStyle
    {
        /// <summary>Tope de duración (s): regla común de los logros.</summary>
        public const float MaxSeconds = 0.5f;

        /// <summary>Duración mínima (s), para que se vea al menos un par de cuadros.</summary>
        public const float MinSeconds = 0.05f;

        /// <summary>Tope de escala: con 1,35 la punta exterior de la marca (0,72 del radio del quad) queda adentro.</summary>
        public const float MaxScale = 1.35f;

        public readonly Color Color;
        public readonly float Scale;
        public readonly float DurationSeconds;
        public readonly float SpinStartRadians;
        public readonly float SpinTravelRadians;

        public Lg01_MarkerStyle(Color color, float scale, float durationSeconds, float spinStartRadians, float spinTravelRadians)
        {
            Color = color;
            Scale = scale;
            DurationSeconds = durationSeconds;
            SpinStartRadians = spinStartRadians;
            SpinTravelRadians = spinTravelRadians;
        }

        public static Lg01_MarkerStyle Compute(in HitMarkerCue cue, in Lg01_MarkerTuning tuning)
        {
            float strength = Saturate(cue.Strength01);
            float min = Mathf.Min(tuning.ScaleMin, tuning.ScaleMax);
            float max = Mathf.Max(tuning.ScaleMin, tuning.ScaleMax);
            float scale = min + (max - min) * strength;
            float seconds = tuning.DurationSeconds;
            Color color;
            if (cue.Lethal)
            {
                scale *= tuning.LethalScale > 1f ? tuning.LethalScale : 1f;
                seconds += tuning.LethalExtraSeconds > 0f ? tuning.LethalExtraSeconds : 0f;
                color = tuning.LethalColor;
            }
            else
            {
                color = cue.Zone == HitZone.Head ? tuning.HeadColor : tuning.BodyColor;
            }

            scale = Mathf.Clamp(scale, 0.05f, MaxScale);
            seconds = Mathf.Clamp(float.IsNaN(seconds) ? MaxSeconds : seconds, MinSeconds, MaxSeconds);
            return new Lg01_MarkerStyle(color, scale, seconds, tuning.RestSpinRadians, tuning.SpinTravelRadians);
        }

        /// <summary>Avance del dibujo (0..1) para el tiempo normalizado t: sale rápido y frena (1 - (1 - t)²).</summary>
        public static float Advance(float t)
        {
            float s = Saturate(t);
            float r = 1f - s;
            return 1f - r * r;
        }

        /// <summary>Giro del dibujo (radianes) para un avance dado.</summary>
        public float SpinAt(float advance)
        {
            return SpinStartRadians + SpinTravelRadians * Saturate(advance);
        }

        /// <summary>
        /// Lado del quad (m) para que ocupe <paramref name="screenFraction"/> del alto de la pantalla a
        /// <paramref name="distance"/> metros: 2 · d · tan(fov / 2) · fracción (perspectiva) o 2 · tamaño · fracción
        /// (ortográfica).
        /// </summary>
        public static float QuadSize(bool orthographic, float orthographicSize, float fieldOfViewDegrees, float distance, float screenFraction)
        {
            float fraction = screenFraction > 0f ? screenFraction : 0.16f;
            if (orthographic)
            {
                return 2f * (orthographicSize > 0f ? orthographicSize : 1f) * fraction;
            }

            float fov = Mathf.Clamp(fieldOfViewDegrees, 1f, 179f);
            float d = distance > 0f ? distance : 0.5f;
            return 2f * d * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * fraction;
        }

        /// <summary>Distancia segura al plano cercano: nunca menos que el plano cercano + 2 cm.</summary>
        public static float SafeDistance(float wanted, float nearClip)
        {
            float floor = (nearClip > 0f ? nearClip : 0.01f) + 0.02f;
            return wanted > floor ? wanted : floor;
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
