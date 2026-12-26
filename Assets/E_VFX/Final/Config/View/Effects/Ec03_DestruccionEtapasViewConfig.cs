// VFXFinal · A4 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Parámetros de la vista de destrucción por etapas (EC-03): cinemática propia de las piezas que caen.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/EC-03 Destrucción por etapas", fileName = "Ec03_DestruccionEtapasViewConfig")]
    public sealed class Ec03_DestruccionEtapasViewConfig : ScriptableObject
    {
        [Tooltip("Velocidad (m/s) con que una pieza sale del muro hacia afuera (hacia el frente del muro) con un golpe de bala.")]
        [Min(0f)] public float PieceImpulse = 2.2f;

        [Tooltip("Velocidad (m/s) hacia arriba al soltarse.")]
        [Min(0f)] public float UpImpulse = 1.4f;

        [Tooltip("Velocidad lateral (m/s) por metro de distancia al centro del muro (las piezas se abren hacia los costados).")]
        [Min(0f)] public float LateralSpread = 0.5f;

        [Tooltip("Giro (grados/s) máximo de una pieza en el aire.")]
        [Min(0f)] public float SpinDegreesPerSecond = 260f;

        [Tooltip("Multiplicador del impulso cuando la causa es fuego (las piezas se desprenden y caen casi sin salir).")]
        [Min(0f)] public float FireImpulseScale = 0.35f;

        [Tooltip("Multiplicador del impulso cuando la causa es una explosión.")]
        [Min(0f)] public float ExplosionImpulseScale = 1.8f;

        [Tooltip("Gravedad (m/s²).")]
        [Min(0f)] public float Gravity = 9.81f;

        [Tooltip("Rebote contra el piso (0 = no rebota, 1 = rebote perfecto).")]
        [Range(0f, 1f)] public float Bounce = 0.25f;

        [Tooltip("Lo que queda de la velocidad horizontal y del giro en cada toque con el piso.")]
        [Range(0f, 1f)] public float Friction = 0.55f;

        [Tooltip("Por debajo de esta velocidad (m/s) tras un toque, la pieza se acuesta y queda quieta.")]
        [Min(0f)] public float SettleSpeed = 0.7f;

        [Tooltip("Segundos en que una pieza se acuesta sobre una cara al quedar quieta.")]
        [Min(0.01f)] public float SettleSeconds = 0.3f;

        [Tooltip("Segundos máximos de caída: pasado este tiempo la pieza queda en reposo sobre el piso sí o sí (ninguna flota).")]
        [Min(0.5f)] public float RubbleLingerSeconds = 2.5f;

        [Tooltip("Demora (s) entre piezas de la misma etapa (sueltan en cascada, de arriba hacia abajo).")]
        [Min(0f)] public float StaggerSeconds = 0.08f;

        [Tooltip("En el colapso, demora máxima (s) de la última pieza (las bajas caen un poco después que las altas).")]
        [Min(0f)] public float CollapseSpreadSeconds = 0.35f;

        [Tooltip("Desde esta etapa se muestra la pila de escombros calientes (los renderers asignados como 'restos').")]
        [Min(1)] public int RubbleRevealStage = 2;

        [Tooltip("Semilla de las variaciones por pieza (misma semilla, mismas posiciones finales).")]
        public int Seed = 22;
    }
}
