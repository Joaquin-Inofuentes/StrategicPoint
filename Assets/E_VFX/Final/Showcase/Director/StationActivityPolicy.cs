// VFXFinal · WP-18 · contrato v1
using System;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Decide cuánto trabaja cada estación para sostener el rendimiento con 39 estaciones:
    /// <list type="bullet">
    /// <item>Uno por uno: sólo la enfocada corre (Activa); las demás duermen en su estado de reinicio.</item>
    /// <item>Ver todos: todas corren; la enfocada siempre Activa; las que están a más de <see cref="ReducedDistance"/>
    /// metros de la cámara, o fuera de su cuadro, Reducidas (corren cada <see cref="ReducedStride"/> cuadros con el
    /// delta acumulado: el loop dura lo mismo).</item>
    /// </list>
    /// Sin estado propio de Unity: se puede probar sin escena.
    /// </summary>
    [Serializable]
    public sealed class StationActivityPolicy
    {
        public const float DefaultReducedDistance = 45f;
        public const int DefaultReducedStride = 3;

        /// <summary>Distancia (m) desde la que una estación no enfocada pasa a Reducida en Ver todos.</summary>
        public float ReducedDistance = DefaultReducedDistance;

        /// <summary>Cada cuántos cuadros corre una estación Reducida (1 = todos).</summary>
        public int ReducedStride = DefaultReducedStride;

        /// <summary>Si es false, en Ver todos las que están fuera de cuadro no se reducen (sólo cuenta la distancia).</summary>
        public bool ReduceOutOfView = true;

        public StationActivity Evaluate(ShowcaseMode mode, bool focused, float distanceToCamera, bool inView)
        {
            if (focused)
            {
                return StationActivity.Active;
            }

            if (mode == ShowcaseMode.Single)
            {
                return StationActivity.Dormant;
            }

            if (distanceToCamera > ReducedDistance || (ReduceOutOfView && !inView))
            {
                return StationActivity.Reduced;
            }

            return StationActivity.Active;
        }

        /// <summary><see cref="ReducedStride"/> con piso en 1.</summary>
        public int EffectiveStride => ReducedStride < 1 ? 1 : ReducedStride;
    }
}
