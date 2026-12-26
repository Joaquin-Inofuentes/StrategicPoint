// VFXFinal · WP-20 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista del marcador de impacto (LG-01, efecto 30): duración, tamaños, colores, giro y dónde se
    /// dibuja el quad delante de la cámara. Todo número que usa la vista sale de acá (el grafo sólo tiene valores de
    /// diseño que la vista pisa por bloque de propiedades). El halo deja libre el centro de la mira: ahí sigue el
    /// marcador nativo del juego (<c>UI\MarcaDeImpacto.cs</c>).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-01 Marcador de impacto", fileName = "Lg01_MarcadorImpactoViewConfig")]
    public sealed class Lg01_MarcadorImpactoViewConfig : ScriptableObject
    {
        [Header("Tiempo")]
        [Tooltip("Duración de la apertura y el apagado (s). La vista nunca pasa de 0,25 s (regla de los logros).")]
        [Range(0.05f, 0.25f)] public float DurationSeconds = 0.18f;

        [Tooltip("Duración extra de un golpe letal (s); el total también queda limitado a 0,25 s.")]
        [Range(0f, 0.1f)] public float LethalExtraSeconds = 0.05f;

        [Header("Tamaño (escala del dibujo dentro del quad)")]
        [Tooltip("Escala con el golpe más débil (Strength01 = 0).")]
        [Range(0.3f, 1.35f)] public float ScaleMin = 0.8f;

        [Tooltip("Escala con el golpe más fuerte (Strength01 = 1).")]
        [Range(0.3f, 1.35f)] public float ScaleMax = 1.05f;

        [Tooltip("Multiplicador de escala de un golpe letal (rojo y más grande).")]
        [Range(1f, 1.6f)] public float LethalScale = 1.25f;

        [Header("Colores (HDR: el shader es aditivo)")]
        [Tooltip("Acierto en el cuerpo.")]
        [ColorUsage(true, true)] public Color BodyColor = new Color(1.6f, 1.6f, 1.6f, 1f);

        [Tooltip("Acierto en la cabeza: el dorado de las brasas (SH-EL-02) con más brillo.")]
        [ColorUsage(true, true)] public Color HeadColor = new Color(2.4f, 1.55f, 0.35f, 1f);

        [Tooltip("Golpe letal (gana sobre la cabeza).")]
        [ColorUsage(true, true)] public Color LethalColor = new Color(2.6f, 0.25f, 0.18f, 1f);

        [Header("Giro")]
        [Tooltip("Giro de reposo de las cuatro marcas (radianes). 0,785 (45°) las pone en X.")]
        [Range(-3.1416f, 3.1416f)] public float RestSpinRadians = 0.7854f;

        [Tooltip("Giro adicional durante la animación (radianes, de 0 a este valor).")]
        [Range(-1.5708f, 1.5708f)] public float SpinTravelRadians = 0.12f;

        [Header("Encuadre")]
        [Tooltip("Distancia del quad a la cámara (m). Se corrige para quedar siempre delante del plano cercano.")]
        [Min(0.02f)] public float DistanceMeters = 0.5f;

        [Tooltip("Alto del quad como fracción del alto de la pantalla.")]
        [Range(0.02f, 0.6f)] public float ScreenFraction = 0.16f;

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            DurationSeconds = 0.18f;
            LethalExtraSeconds = 0.05f;
            ScaleMin = 0.8f;
            ScaleMax = 1.05f;
            LethalScale = 1.25f;
            BodyColor = new Color(1.6f, 1.6f, 1.6f, 1f);
            HeadColor = new Color(2.4f, 1.55f, 0.35f, 1f);
            LethalColor = new Color(2.6f, 0.25f, 0.18f, 1f);
            RestSpinRadians = 0.7854f;
            SpinTravelRadians = 0.12f;
            DistanceMeters = 0.5f;
            ScreenFraction = 0.16f;
        }
    }
}
