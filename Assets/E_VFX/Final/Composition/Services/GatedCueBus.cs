// VFXFinal · WP-10 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Compuerta por efecto (plan anterior, anexo C, sección 8; anexo D SP, sección 6). Envuelve el bus de cues del
    /// ámbito para UN efecto: <see cref="ScopeBuilder"/> se la da como <c>Cues</c> al instalador de ese efecto, sólo si
    /// hay un <see cref="IEffectTuning"/> registrado. El controller del efecto no sabe que existe.
    /// <list type="bullet">
    /// <item>Efecto apagado, o intensidad 0 o menos: no publica, salvo <see cref="ResetCue"/> y los cues que
    /// <see cref="ICueScalers.IsRelease{T}"/> marca como cierre (para que nada quede encendido).</item>
    /// <item>Intensidad distinta de 1 y un escalador para ese tipo: publica el cue escalado.</item>
    /// <item>Si no: publica el cue tal cual (intensidad 1, NaN, o tipo sin escalador).</item>
    /// </list>
    /// <see cref="Subscribe{T}"/> va directo al bus del ámbito. No asigna memoria al publicar.
    /// </summary>
    public sealed class GatedCueBus : ICueBus
    {
        private readonly ICueBus _inner;
        private readonly IEffectTuning _tuning;
        private readonly ICueScalers _scalers;
        private readonly ICueGateObserver _observer;
        private readonly ICueVariator _variator;

        /// <param name="inner">Bus de cues del ámbito.</param>
        /// <param name="effectCode">Código del efecto ("SH-OP-01").</param>
        /// <param name="tuning">Ajustes por efecto (obligatorio).</param>
        /// <param name="scalers">Escaladores por tipo de cue (opcional).</param>
        /// <param name="observer">Diagnóstico (opcional).</param>
        public GatedCueBus(ICueBus inner, string effectCode, IEffectTuning tuning, ICueScalers scalers, ICueGateObserver observer)
        {
            if (string.IsNullOrEmpty(effectCode))
            {
                throw new ArgumentException("La compuerta necesita el código del efecto.", nameof(effectCode));
            }

            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            EffectCode = effectCode;
            _scalers = scalers;
            _observer = observer;
        }

        /// <summary>Con variantes (Fase Coherencia, 7.D): lo que pasa la compuerta se publica por <paramref name="variator"/>.</summary>
        public GatedCueBus(ICueBus inner, string effectCode, IEffectTuning tuning, ICueScalers scalers, ICueGateObserver observer,
            ICueVariator variator)
            : this(inner, effectCode, tuning, scalers, observer)
        {
            _variator = variator;
        }

        /// <summary>Código del efecto al que está atada.</summary>
        public string EffectCode { get; }

        /// <summary>El bus del ámbito que envuelve.</summary>
        public ICueBus Inner => _inner;

        public void Publish<T>(in T cue) where T : struct, ICue
        {
            float intensity = _tuning.IsEnabled(EffectCode) ? _tuning.Intensity(EffectCode) : 0f;
            if (float.IsNaN(intensity))
            {
                intensity = 1f;
            }

            if (intensity <= 0f)
            {
                if (typeof(T) == typeof(ResetCue) || (_scalers != null && _scalers.IsRelease(in cue)))
                {
                    _observer?.OnCuePassed(EffectCode, typeof(T));
                    (_observer as ICueReleaseObserver)?.OnCueReleased(EffectCode, typeof(T));
                    Emit(0f, in cue);
                    return;
                }

                _observer?.OnCueBlocked(EffectCode, typeof(T));
                return;
            }

            _observer?.OnCuePassed(EffectCode, typeof(T));
            if (intensity != 1f && _scalers != null && _scalers.TryScale(in cue, intensity, out T scaled))
            {
                Emit(intensity, in scaled);
                return;
            }

            Emit(intensity, in cue);
        }

        private void Emit<T>(float intensity, in T cue) where T : struct, ICue
        {
            if (_variator != null)
            {
                _variator.Publish(EffectCode, intensity, in cue, _inner);
                return;
            }

            _inner.Publish(in cue);
        }

        public ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, ICue
        {
            return _inner.Subscribe(handler);
        }
    }
}
