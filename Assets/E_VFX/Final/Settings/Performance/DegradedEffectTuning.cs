// VFXFinal · WP-29 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// <c>IEffectTuning</c> con la degradación automática: envuelve el del juego (el del jugador o la capa de tramo de
    /// WP-25) y multiplica la intensidad por <see cref="EffectCostTable.Factor"/> del escalón actual del
    /// <see cref="DegradationGovernor"/>. La compuerta (<c>GatedCueBus</c>) lo consulta en cada publicación: un cambio de
    /// nivel vale desde el cue siguiente. No toca los ajustes guardados (el panel sigue mostrando lo que eligió el
    /// jugador). No asigna memoria. Sin ajuste interior cuenta como encendido al 100 %.
    /// <para>Sólo se arma con los ajustes del jugador: en los checks de WP-18 (modos "todos" y "ninguno") no va, para que
    /// la cobertura no dependa de lo lento que esté el Editor.</para>
    /// </summary>
    public sealed class DegradedEffectTuning : IEffectTuning
    {
        private readonly IEffectTuning _inner;
        private readonly DegradationGovernor _governor;

        public DegradedEffectTuning(IEffectTuning inner, DegradationGovernor governor)
        {
            _inner = inner;
            _governor = governor ?? throw new ArgumentNullException(nameof(governor));
        }

        /// <summary>El ajuste envuelto (null si no había).</summary>
        public IEffectTuning Inner => _inner;

        public DegradationGovernor Governor => _governor;

        public bool IsEnabled(string effectCode)
        {
            return (_inner == null || _inner.IsEnabled(effectCode)) && Factor(effectCode) > 0f;
        }

        public float Intensity(string effectCode)
        {
            float inner = _inner != null ? _inner.Intensity(effectCode) : 1f;
            if (float.IsNaN(inner))
            {
                inner = 1f;   // contrato de IEffectTuning: NaN cuenta como 1
            }

            return inner * Factor(effectCode);
        }

        /// <summary>Factor de la degradación para el código (0..1).</summary>
        public float Factor(string effectCode)
        {
            return EffectCostTable.Factor(effectCode, _governor.Step);
        }
    }
}
