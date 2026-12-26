// VFXFinal · A3 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de la vista de SH-TR-01 (vegetación con viento) y de su caminante (<c>PusherMover</c>). Todo número
    /// que usa la vista sale de acá.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-TR-01 Vegetación con viento", fileName = "ShTr01_VegetacionVientoViewConfig")]
    public sealed class ShTr01_VegetacionVientoViewConfig : ScriptableObject
    {
        /// <summary>Quién escribe el viento en los shaders de vegetación.</summary>
        public enum WindMode
        {
            /// <summary>La vista escribe el viento en cada renderer por MaterialPropertyBlock (showcase: pocas matas, un viento por estación).</summary>
            PerRenderer = 0,

            /// <summary>El viento lo ponen los globals de <c>WindGlobalsView</c> (juego: cientos de matas, un viento por escena).</summary>
            Global = 1,
        }

        [Header("Viento")]
        [Tooltip("PerRenderer: la vista escribe _VFX_Viento* por renderer. Global: los escribe WindGlobalsView.")]
        public WindMode WindScope = WindMode.PerRenderer;

        [Tooltip("Constante de tiempo (s) con la que el viento dibujado sigue al último WindCue (evita saltos entre cues).")]
        [Min(0.01f)]
        public float WindSmoothSeconds = 0.6f;

        [Header("Onda de explosión")]
        [Tooltip("Velocidad (m/s) a la que se aleja el anillo de la onda.")]
        [Min(0.1f)]
        public float ImpulseSpeed = 12f;

        [Tooltip("Constante de decaimiento (s) de la onda: su fuerza es exp(-edad / ImpulseDecaySeconds).")]
        [Min(0.05f)]
        public float ImpulseDecaySeconds = 1.2f;

        [Tooltip("Ancho (m) del anillo de la onda.")]
        [Min(0.05f)]
        public float ImpulseRingWidth = 1.6f;

        [Tooltip("Desplazamiento máximo (m) de la punta de una mata cuando la alcanza una onda de fuerza 1.")]
        [Min(0f)]
        public float ImpulseAmplitude = 0.55f;

        [Tooltip("Fracción final del radio del cue en la que la onda se apaga (0,3 = el último 30 %).")]
        [Range(0.05f, 1f)]
        public float ImpulseFadeFraction = 0.3f;

        [Header("Empujador (caminante)")]
        [Tooltip("Radio (m) del claro que abre el caminante.")]
        [Min(0f)]
        public float PusherRadius = 0.8f;

        [Tooltip("Inicio del recorrido del caminante (local al padre del caminante).")]
        public Vector3 PusherStartLocal = new Vector3(-2.9f, 0.2f, -0.75f);

        [Tooltip("Final del recorrido del caminante (local al padre del caminante).")]
        public Vector3 PusherEndLocal = new Vector3(2.9f, 0.2f, -0.75f);

        [Tooltip("Segundo de la vuelta en que el caminante empieza a moverse.")]
        [Min(0f)]
        public float PusherStartSeconds = 0.5f;

        [Tooltip("Segundos que tarda en cruzar.")]
        [Min(0.1f)]
        public float PusherTravelSeconds = 6.5f;

        [Tooltip("Radio (m) de la bola del caminante: decide cuánto gira al rodar.")]
        [Min(0.01f)]
        public float PusherBallRadius = 0.2f;

        [Header("Quemado")]
        [Tooltip("Constante de tiempo (s) con la que el quemado dibujado sigue al último FoliageBurnCue.")]
        [Min(0.01f)]
        public float BurnSmoothSeconds = 0.35f;

        [Tooltip("Cambio mínimo de un valor para volver a escribir el renderer (evita escrituras en reposo).")]
        [Min(0f)]
        public float MinWriteStep = 0.0005f;
    }
}
