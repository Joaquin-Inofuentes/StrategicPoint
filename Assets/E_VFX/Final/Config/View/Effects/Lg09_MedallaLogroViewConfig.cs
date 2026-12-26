// VFXFinal · WP-23 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de LG-09 (medalla de logro, n° 38): una medalla metálica (malla <c>M_Medalla</c> de WP-17,
    /// shader opaco con luz) aparece arriba a la derecha, gira una vuelta y media, la cruza un barrido de luz y se va con
    /// una disolución de borde brillante; al lado, el nombre del logro. La línea de tiempo pura está en
    /// <see cref="Lg09_MedallaLogroMath"/>. La cola (dos logros seguidos no se pisan) la lleva el controller.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-09 Medalla de logro", fileName = "Lg09_MedallaLogroViewConfig")]
    public sealed class Lg09_MedallaLogroViewConfig : ScriptableObject
    {
        [Header("Tiempos (segundos)")]
        [Tooltip("Tiempo total en pantalla de una medalla (aparecer + girar + barrido + quedarse + irse).")]
        [Min(0.5f)]
        public float OnScreenSeconds = Lg09_MedallaLogroMath.DefaultOnScreenSeconds;

        [Tooltip("Aparición: la disolución de borde brillante va de 0 a 1 en este tiempo.")]
        [Min(0.01f)]
        public float AppearSeconds = Lg09_MedallaLogroMath.DefaultAppearSeconds;

        [Tooltip("Salida: la disolución vuelve de 1 a 0 en los últimos segundos.")]
        [Min(0.01f)]
        public float DisappearSeconds = Lg09_MedallaLogroMath.DefaultDisappearSeconds;

        [Tooltip("El giro (vuelta y media, frenando) dura esto desde que empieza a aparecer.")]
        [Min(0.05f)]
        public float SpinSeconds = Lg09_MedallaLogroMath.DefaultSpinSeconds;

        [Tooltip("Vueltas del giro (la ficha pide una y media; termina de frente).")]
        [Min(0f)]
        public float SpinTurns = Lg09_MedallaLogroMath.DefaultSpinTurns;

        [Tooltip("El barrido de luz arranca en este segundo.")]
        [Min(0f)]
        public float SweepStartSeconds = Lg09_MedallaLogroMath.DefaultSweepStartSeconds;

        [Tooltip("El barrido cruza la medalla en este tiempo.")]
        [Min(0.05f)]
        public float SweepSeconds = Lg09_MedallaLogroMath.DefaultSweepSeconds;

        [Header("Colores por nivel (lineales)")]
        public Color BronzeColor = Lg09_MedallaLogroMath.DefaultBronze;
        public Color SilverColor = Lg09_MedallaLogroMath.DefaultSilver;
        public Color GoldColor = Lg09_MedallaLogroMath.DefaultGold;

        [Header("Ubicación")]
        [Tooltip("true: la medalla cuelga de la cámara principal del ámbito (juego). false: queda donde está el objeto (tarima del showcase).")]
        public bool FollowCamera = true;

        [Tooltip("Posición en el espacio local de la cámara (x derecha, y arriba, z adelante), en metros: arriba a la derecha.")]
        public Vector3 CameraLocalPosition = Lg09_MedallaLogroMath.DefaultCameraLocalPosition;

        [Tooltip("Diámetro de la medalla en metros cuando cuelga de la cámara.")]
        [Min(0.01f)]
        public float CameraScale = 0.11f;

        [Tooltip("Desplazamiento del nombre respecto de la medalla (local de la medalla, antes de escalar).")]
        public Vector3 LabelOffset = new Vector3(-0.62f, -0.02f, 0f);

        [Tooltip("Tamaño del texto del nombre (TextMeshPro 3D, antes de la escala de la medalla: 2 ≈ 2 cm a 0,11 m de diámetro).")]
        [Min(0.01f)]
        public float LabelSize = 2f;
    }
}
