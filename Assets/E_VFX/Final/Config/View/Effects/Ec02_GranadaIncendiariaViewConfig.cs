// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de la vista de EC-02 (Ec02_GranadaIncendiariaView, GrenadeProjectileView y FirePoolQuadView). Todo
    /// número visual de la vista sale de acá.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Config/Efectos/EC-02 Granada incendiaria", fileName = "Ec02_GranadaIncendiariaViewConfig")]
    public sealed class Ec02_GranadaIncendiariaViewConfig : ScriptableObject
    {
        [Header("Granada")]
        [Tooltip("Pool de granadas visuales: precalentar 2, máximo 4 a la vez; con el tope lleno no se dibuja la nueva.")]
        public PoolSettings GrenadePool = new PoolSettings(2, 4, OverflowPolicy.DropNew, 14f);

        [Tooltip("Giro de la granada en vuelo (grados por segundo).")]
        public float SpinDegreesPerSecond = 540f;

        [Tooltip("Escala visual de la malla M_Granada (11 cm reales: a 9 m de la cámara no se leería).")]
        [Min(0.1f)]
        public float GrenadeScale = 2.4f;

        [Tooltip("Segundos de vida de cada punto de la estela (TrailRenderer.time).")]
        [Min(0.05f)]
        public float TrailSeconds = 0.55f;

        [Tooltip("Ancho de la estela en la granada (m).")]
        [Min(0.01f)]
        public float TrailWidth = 0.2f;

        [Tooltip("Segundos en que la estela se apaga (Intensidad 1 -> 0) después del estallido.")]
        [Min(0.01f)]
        public float TrailFadeSeconds = 0.45f;

        [Tooltip("Tope de vuelo visual (s): si no llega el cue inactivo, la granada se retira sola.")]
        [Min(0.1f)]
        public float MaxFlightSeconds = 10f;

        [Header("Charco de fuego")]
        [Tooltip("Pool de charcos: precalentar 1, máximo 4 a la vez; con el tope lleno no se dibuja el nuevo.")]
        public PoolSettings FirePool = new PoolSettings(1, 4, OverflowPolicy.DropNew, 20f);

        [Tooltip("Segundos en que el charco crece hasta su radio al encenderse el área (la ficha pide 0,3).")]
        [Min(0.01f)]
        public float PoolGrowSeconds = 0.3f;

        [Tooltip("Segundos en que el charco se achica y se apaga al terminar el área (la ficha pide 1,0).")]
        [Min(0.01f)]
        public float PoolShrinkSeconds = 1f;

        [Tooltip("El cuadro mide el diámetro del área por este factor: con Radio Charco 0,77 el disco mide el radio del área y el borde irregular no toca el borde del cuadro.")]
        [Min(0.1f)]
        public float PoolRadiusScale = 1.3f;

        [Tooltip("Altura del cuadro sobre el suelo (m), para que no titile contra la arena.")]
        [Min(0f)]
        public float PoolHeightOffset = 0.03f;

        [Tooltip("Si el cue inactivo no llega, el charco empieza a achicarse a la duración del área más esto (s).")]
        [Min(0f)]
        public float PoolGraceSeconds = 0.5f;

        [Tooltip("Rango de la semilla por instancia (desfase del ruido en los shaders).")]
        [Min(0f)]
        public float SeedRange = 100f;
    }
}
