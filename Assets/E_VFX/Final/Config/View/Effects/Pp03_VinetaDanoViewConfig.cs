// VFXFinal · A5 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de <c>Pp03_VinetaDanoView</c> (PP-03 · Viñeta roja de daño). Todo número de la vista sale de acá.
    /// Los nombres de los globals tienen que coincidir con los del grafo <c>Shaders/PP-03_VinetaDano.shadergraph</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PP-03 Viñeta de daño", fileName = "Pp03_VinetaDanoViewConfig")]
    public sealed class Pp03_VinetaDanoViewConfig : ScriptableObject
    {
        [Header("Globals del shader (por cámara)")]
        [Tooltip("Golpe recién recibido (0..1); decae en HitDecaySeconds.")]
        public string HitGlobal = "_VFX_VinetaGolpe";

        [Tooltip("Vida baja (0..1); hace latir la viñeta.")]
        public string LowHealthGlobal = "_VFX_VinetaVidaBaja";

        [Tooltip("Quemadura (0..1); pasa la viñeta a naranja con parpadeo.")]
        public string BurningGlobal = "_VFX_VinetaQuemando";

        [Tooltip("Lado del golpe en pantalla (xy, largo 0..1) calculado con cada cámara.")]
        public string DirectionGlobal = "_VFX_VinetaDireccion";

        [Header("Tiempos")]
        [Tooltip("Segundos en que un golpe se apaga por completo.")]
        [Min(0.01f)]
        public float HitDecaySeconds = 0.6f;

        [Tooltip("Exponente de la caída del golpe (1 = lineal, 2 = rápida al principio y suave al final).")]
        [Min(0.1f)]
        public float HitDecayExponent = 2f;

        [Tooltip("Constante de tiempo con la que vida baja y quemadura siguen su valor objetivo.")]
        [Min(0.01f)]
        public float SmoothSeconds = 0.3f;

        [Header("Límites")]
        [Tooltip("Por debajo de este valor un canal se considera apagado (la vista deja de cargar los globals).")]
        [Range(0f, 0.05f)]
        public float Epsilon = 0.001f;

        [Tooltip("Largo mínimo de la dirección proyectada para considerarla (golpes de frente o de atrás quedan parejos).")]
        [Range(0f, 0.5f)]
        public float MinScreenDirection = 0.05f;
    }
}
