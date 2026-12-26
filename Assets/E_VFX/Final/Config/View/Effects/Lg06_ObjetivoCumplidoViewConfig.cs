// VFXFinal · WP-22 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de <c>Lg06_ObjetivoCumplidoView</c> (LG-06 · Objetivo cumplido: columna de luz sobre
    /// <c>M_Columna_Baliza</c> y onda en el suelo sobre <c>M_Anillo_Suelo</c>). Todo número de la vista sale de acá. Los
    /// nombres de las propiedades tienen que coincidir con los de <c>Shaders/LG-06_BalizaObjetivo.shadergraph</c> y
    /// <c>Shaders/LG-06_OndaObjetivo.shadergraph</c> (el builder usa estas constantes).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-06 Objetivo cumplido", fileName = "Lg06_ObjetivoCumplidoViewConfig")]
    public sealed class Lg06_ObjetivoCumplidoViewConfig : ScriptableObject
    {
        public const string DefaultStateProperty = "_Estado";
        public const string DefaultCollapseProperty = "_Colapso";
        public const string DefaultColorProperty = "_ColorObjetivo";   // G2b C-17 (patrón C-05): "_Color" es referencia por defecto
        public const string DefaultHeightProperty = "_Altura";
        public const string DefaultRadiusProperty = "_Radio";
        public const string DefaultFlashProperty = "_Destello";
        public const string DefaultIntensityProperty = "_Intensidad";
        public const string DefaultProgressProperty = "_Avance";

        [Header("Propiedades de la columna (MaterialDriver)")]
        public string StateProperty = DefaultStateProperty;
        public string CollapseProperty = DefaultCollapseProperty;
        public string ColorProperty = DefaultColorProperty;
        public string HeightProperty = DefaultHeightProperty;
        public string RadiusProperty = DefaultRadiusProperty;
        public string FlashProperty = DefaultFlashProperty;
        public string IntensityProperty = DefaultIntensityProperty;

        [Header("Propiedades de la onda del suelo")]
        public string ProgressProperty = DefaultProgressProperty;

        [Header("Forma")]
        [Tooltip("Altura de la columna (m). La ficha: 12 m, visible desde 60 m.")]
        [Min(1f)]
        public float Height = 12f;

        [Tooltip("Radio de la columna (m).")]
        [Min(0.1f)]
        public float Radius = 1.1f;

        [Tooltip("Radio inicial de la onda del suelo (m).")]
        [Min(0.1f)]
        public float RingStartRadius = 1f;

        [Tooltip("Radio final de la onda del suelo (m).")]
        [Min(0.2f)]
        public float RingEndRadius = 7f;

        [Header("Atenuación de la columna activa")]
        [Tooltip("Segundos activa a los que la columna se atenúa para no tapar la escena (0 = nunca).")]
        [Min(0f)]
        public float ActiveDimAfterSeconds = 0f;

        [Tooltip("Visibilidad de la columna ya atenuada (1 = sin atenuar).")]
        [Range(0.05f, 1f)]
        public float ActiveDimLevel = 1f;

        [Tooltip("Segundos que tarda en atenuarse.")]
        [Min(0.01f)]
        public float ActiveDimFadeSeconds = 1f;

        [Header("Tiempos")]
        [Tooltip("Segundos en que la columna aparece.")]
        [Min(0.01f)]
        public float AppearSeconds = 0.35f;

        [Tooltip("Segundos del colapso al cumplirse (aceptación: menos de 0,8 s).")]
        [Range(0.1f, 0.79f)]
        public float CollapseSeconds = 0.6f;

        [Tooltip("Fracción final del colapso en que la columna se apaga (el resto es angostarse y estirarse).")]
        [Range(0.05f, 0.9f)]
        public float CollapseFadePortion = 0.35f;

        [Tooltip("Segundos del destello al final del colapso.")]
        [Min(0.01f)]
        public float FlashSeconds = 0.18f;

        [Tooltip("Segundos en que la columna se desvanece al ocultarse sin cumplirse.")]
        [Min(0.01f)]
        public float HideSeconds = 0.25f;

        [Tooltip("Segundos en que la columna se apaga en rojo al fallar la misión.")]
        [Min(0.01f)]
        public float FailSeconds = 0.6f;

        [Tooltip("Segundos que tarda la onda en recorrer el suelo.")]
        [Min(0.05f)]
        public float RingSeconds = 0.9f;

        [Header("Colores (lineales)")]
        [Tooltip("Color por tipo de objetivo, en el orden de ObjectiveKind (Collect, Eliminate, Burn, CallStrike, Destroy, Reach, Defend, Interact, Survive). Verde = objetivo.")]
        public Color[] KindColors =
        {
            new Color(0.25f, 1f, 0.45f, 1f),    // Collect
            new Color(0.35f, 1f, 0.3f, 1f),     // Eliminate
            new Color(0.75f, 1f, 0.25f, 1f),    // Burn
            new Color(0.3f, 1f, 0.7f, 1f),      // CallStrike
            new Color(0.3f, 1f, 0.35f, 1f),     // Destroy
            new Color(0.25f, 1f, 0.6f, 1f),     // Reach
            new Color(0.4f, 1f, 0.5f, 1f),      // Defend
            new Color(0.25f, 0.95f, 0.85f, 1f), // Interact
            new Color(0.5f, 1f, 0.4f, 1f),      // Survive
        };

        [Tooltip("Color de la columna al fallar la misión.")]
        public Color FailedColor = new Color(1f, 0.15f, 0.1f, 1f);

        [Header("Límites")]
        [Tooltip("Por debajo de este valor la columna se considera apagada (se apaga el renderer).")]
        [Range(0f, 0.05f)]
        public float Epsilon = 0.001f;

        /// <summary>Color de un tipo de objetivo (el primero si el índice no está).</summary>
        public Color ColorOf(int kind)
        {
            if (KindColors == null || KindColors.Length == 0)
            {
                return new Color(0.3f, 1f, 0.4f, 1f);
            }

            return kind >= 0 && kind < KindColors.Length ? KindColors[kind] : KindColors[0];
        }
    }
}
