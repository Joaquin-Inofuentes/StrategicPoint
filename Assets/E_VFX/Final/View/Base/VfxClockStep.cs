// VFXFinal · INT-3 · contrato v1
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Avanza un <see cref="VisualEffect"/> con el reloj del ámbito (<c>Context.Clock.DeltaTime</c>) en vez del tiempo
    /// real de Unity. Sin esto, en batch (tests y capturas del showcase) un cuadro dura ~0,2 ms reales mientras el
    /// reloj del ámbito avanza a saltos: el VFX no llega a simular nada (0 partículas a los "3,5 s" del loop).
    /// Deja el efecto en pausa (su Update propio no corre) y lo avanza con <c>Simulate</c> en pasos de hasta
    /// <paramref name="maxStep"/> segundos. Los eventos enviados antes se procesan en el primer paso.
    /// </summary>
    public static class VfxClockStep
    {
        /// <summary>Paso máximo de simulación (60 Hz).</summary>
        public const float DefaultMaxStep = 1f / 60f;

        /// <summary>Tope de pasos por llamada (un salto grande del reloj usa pasos más largos).</summary>
        public const int MaxSteps = 60;

        /// <summary>Pausa el efecto y lo avanza <paramref name="deltaTime"/> segundos del reloj del ámbito.</summary>
        public static void Advance(VisualEffect effect, float deltaTime, float maxStep = DefaultMaxStep)
        {
            if (effect == null || !effect.isActiveAndEnabled)
            {
                return;
            }

            if (!effect.pause)
            {
                effect.pause = true;
            }

            if (!(deltaTime > 0f))
            {
                return;
            }

            float step = maxStep > 0f ? maxStep : DefaultMaxStep;
            int steps = Mathf.Clamp(Mathf.CeilToInt(deltaTime / step), 1, MaxSteps);
            effect.Simulate(deltaTime / steps, (uint)steps);
        }
    }
}
