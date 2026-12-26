// VFXFinal · A7 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Tinte del cráter para una superficie del suelo.</summary>
    [Serializable]
    public struct CraterSurfaceTint
    {
        public SurfaceKind Surface;
        public Color Tint;

        public CraterSurfaceTint(SurfaceKind surface, Color tint)
        {
            Surface = surface;
            Tint = tint;
        }
    }

    /// <summary>
    /// Parámetros de la vista de EX-05 (Cráteres del bombardeo): pool de cráteres, factor de dibujo del radio, aparición,
    /// enfriado de las brasas, humo, fundido al reciclar y tintes por superficie. Todo número de la vista sale de acá.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EX-05 Cráteres", fileName = "Ex05_CrateresViewConfig")]
    public sealed class Ex05_CrateresViewConfig : ScriptableObject
    {
        [Header("Pool de cráteres")]
        [Tooltip("Precalentar 4, máximo 20 (16 del modelo + los que se están fundiendo); al llenarse se recicla el más viejo.")]
        public PoolSettings Pool = new PoolSettings(4, 20, OverflowPolicy.RecycleOldest, 0f);

        [Header("Tamaño")]
        [Tooltip("Radio dibujado = radio del cue (escala 1, el de la explosión) por este factor (DECISIONES WP-13A).")]
        [Range(0.05f, 2f)] public float RadiusFactor = 0.45f;

        [Tooltip("Altura extra por metro de radio para que el centro hundido de M_Crater (3,5 cm por metro) no quede bajo el piso.")]
        [Min(0f)] public float LiftPerRadius = 0.036f;

        [Tooltip("Altura extra fija (m) contra el z-fighting con el piso.")]
        [Min(0f)] public float LiftOffset = 0.004f;

        [Header("Tiempos")]
        [Tooltip("Segundos de la aparición (escala de 0 al radio; la tapa el destello de la explosión).")]
        [Min(0.01f)] public float AppearSeconds = 0.15f;
        [Tooltip("Segundos en que crece al fusionarse con otra explosión.")]
        [Min(0.01f)] public float GrowSeconds = 0.3f;
        [Tooltip("Segundos en que se enfrían las brasas (Calor de 1 a 0). Una fusión las vuelve a encender.")]
        [Min(0.1f)] public float CoolSeconds = 6f;
        [Tooltip("Segundos del hilo de humo (emite cada vez menos hasta 0).")]
        [Min(0.1f)] public float SmokeSeconds = 5f;
        [Tooltip("Segundos del fundido al reciclarse.")]
        [Min(0.05f)] public float RecycleFadeSeconds = 1f;

        [Header("Humo")]
        [Min(0f)] public float SmokeRate = 7f;
        [Tooltip("Radio de la forma del humo = radio dibujado por este factor.")]
        [Range(0.05f, 1f)] public float SmokeRadiusFactor = 0.35f;
        [Tooltip("_BrilloFuego del humo con Calor 1 (se ilumina desde abajo con las brasas).")]
        [Range(0f, 1f)] public float SmokeGlow = 0.45f;

        [Header("Superficie")]
        [Tooltip("Tinte (_TinteSuperficie) por superficie; la que no está usa blanco.")]
        public CraterSurfaceTint[] SurfaceTints =
        {
            new CraterSurfaceTint(SurfaceKind.Dirt, new Color(1f, 1f, 1f, 1f)),
            new CraterSurfaceTint(SurfaceKind.Grass, new Color(0.82f, 0.92f, 0.72f, 1f)),
            new CraterSurfaceTint(SurfaceKind.Concrete, new Color(0.95f, 0.95f, 1f, 1f)),
            new CraterSurfaceTint(SurfaceKind.Snow, new Color(1.15f, 1.15f, 1.2f, 1f)),
        };

        [Header("Simulación")]
        [Min(0.005f)] public float SimulationStep = 1f / 30f;
        [Min(1)] public int MaxSubsteps = 8;

        /// <summary>Radio dibujado para un radio del cue.</summary>
        public float DrawRadius(float cueRadius)
        {
            return DrawRadiusAt(cueRadius, RadiusFactor);
        }

        /// <summary>Tinte de una superficie (blanco si no está en la lista).</summary>
        public Color TintFor(SurfaceKind surface)
        {
            if (SurfaceTints != null)
            {
                for (int i = 0; i < SurfaceTints.Length; i++)
                {
                    if (SurfaceTints[i].Surface == surface)
                    {
                        return SurfaceTints[i].Tint;
                    }
                }
            }

            return Color.white;
        }

        /// <summary>Radio dibujado: radio del cue por el factor (mínimo 1 cm). Puro.</summary>
        public static float DrawRadiusAt(float cueRadius, float factor)
        {
            return Mathf.Max(0.01f, cueRadius * factor);
        }

        /// <summary>Calor de las brasas <paramref name="elapsed"/> segundos después de la explosión: lineal de 1 a 0. Puro.</summary>
        public static float HeatAt(float elapsed, float coolSeconds)
        {
            float cool = coolSeconds > 0.01f ? coolSeconds : 0.01f;
            return Mathf.Clamp01(1f - elapsed / cool);
        }

        /// <summary>Suavizado de salida (rápido al principio) para la aparición. Puro.</summary>
        public static float EaseOut(float t01)
        {
            float t = Mathf.Clamp01(t01);
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }
    }
}
