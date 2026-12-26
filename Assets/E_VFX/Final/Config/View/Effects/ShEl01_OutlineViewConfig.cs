// VFXFinal · A8 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de las vistas de SH-EL-01 (<c>ShEl01_OutlineView</c> y <c>OutlineTargetView</c>): el estilo del
    /// outline (plan, 9.4) y la utilería animada de la estación de demostración (un panel que se desliza delante de un
    /// objetivo; sólo se usa si la vista tiene asignado el panel, por ejemplo NO en EC-04).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Config/SH-EL-01 Outline", fileName = "ShEl01_OutlineViewConfig")]
    public sealed class ShEl01_OutlineViewConfig : ScriptableObject
    {
        [Tooltip("Estilo del outline: grosor, rellenos, pulso, fundido, presupuesto y paleta.")]
        public OutlineStyleConfig Style = OutlineStyleConfig.CreateDefault();

        [Header("Panel de opciones (OutlineStyleCue)")]
        [Tooltip("El color, el grosor, el alcance y la visibilidad del panel cambian el dibujo.")]
        public bool ApplyPanelStyle = true;

        [Tooltip("Grosor del panel que equivale a Style.ThicknessPx (el valor de fábrica del panel).")]
        [Min(0.1f)] public float PanelReferenceWidth = 2f;

        [Tooltip("Alcance del panel que equivale a Style.MaxDistanceMeters (el valor de fábrica del panel).")]
        [Min(1f)] public float PanelReferenceMaxDistance = 60f;

        [Header("Panel deslizante (sólo estación de demostración)")]
        [Tooltip("Posición local del panel al empezar el loop.")]
        public Vector3 PanelFrom = new Vector3(-3.2f, 0.3f, -0.4f);

        [Tooltip("Posición local del panel al terminar de deslizarse.")]
        public Vector3 PanelTo = new Vector3(-0.8f, 0.3f, -0.4f);

        [Tooltip("Segundos del loop en que el panel empieza a moverse.")]
        [Min(0f)]
        public float PanelStartSeconds = 1.3f;

        [Tooltip("Segundos del loop en que el panel termina de taparlo.")]
        [Min(0f)]
        public float PanelEndSeconds = 2f;

        /// <summary>Avance 0..1 del panel a esos segundos (suavizado; 0 antes de empezar, 1 después de terminar).</summary>
        public float PanelProgressAt(float seconds)
        {
            return SmoothProgress(seconds, PanelStartSeconds, PanelEndSeconds);
        }

        /// <summary>Smoothstep de 0 a 1 entre <paramref name="start"/> y <paramref name="end"/>. Función pura.</summary>
        public static float SmoothProgress(float seconds, float start, float end)
        {
            float span = end - start;
            if (!(span > 1e-4f))
            {
                return seconds >= end ? 1f : 0f;
            }

            float t = Mathf.Clamp01((seconds - start) / span);
            return t * t * (3f - 2f * t);
        }
    }
}
