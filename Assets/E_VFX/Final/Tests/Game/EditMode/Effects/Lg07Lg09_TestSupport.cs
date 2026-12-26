// VFXFinal · WP-23 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>Ajustes falsos por efecto (encendido e intensidad) para probar la compuerta de LG-07 y LG-09.</summary>
    public sealed class Lg07Lg09_FakeTuning : IEffectTuning
    {
        private readonly Dictionary<string, bool> _enabled = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly Dictionary<string, float> _intensity = new Dictionary<string, float>(StringComparer.Ordinal);

        public Lg07Lg09_FakeTuning Set(string code, bool enabled, float intensity)
        {
            _enabled[code] = enabled;
            _intensity[code] = intensity;
            return this;
        }

        public bool IsEnabled(string effectCode)
        {
            return !_enabled.TryGetValue(effectCode, out bool on) || on;
        }

        public float Intensity(string effectCode)
        {
            return _intensity.TryGetValue(effectCode, out float value) ? value : 1f;
        }
    }

    /// <summary>Fuente de puertos que registra lo que le pasa la prueba.</summary>
    public sealed class Lg07Lg09_Ports : IPortSource
    {
        private readonly Action<IPortRegistry> _register;

        public Lg07Lg09_Ports(Action<IPortRegistry> register = null)
        {
            _register = register;
        }

        public void Register(IPortRegistry registry)
        {
            _register?.Invoke(registry);
        }
    }

    /// <summary>Junta los cues de un tipo, con el segundo del reloj en que llegaron.</summary>
    public sealed class Lg07Lg09_CueLog<T> : IDisposable where T : struct, ICue
    {
        private readonly ISubscription _subscription;
        private readonly IClock _clock;

        public Lg07Lg09_CueLog(ICueBus bus, IClock clock)
        {
            _clock = clock;
            _subscription = bus.Subscribe<T>(Add);
        }

        public List<T> Items { get; } = new List<T>();

        public List<float> Times { get; } = new List<float>();

        public int Count => Items.Count;

        public void Dispose()
        {
            _subscription.Dispose();
        }

        private void Add(in T cue)
        {
            Items.Add(cue);
            Times.Add(_clock != null ? _clock.Time : 0f);
        }
    }

    /// <summary>Junta los mensajes de dominio de un tipo.</summary>
    public sealed class Lg07Lg09_FactLog<T> : IDisposable where T : struct, IDomainMessage
    {
        private readonly ISubscription _subscription;

        public Lg07Lg09_FactLog(IDomainBus bus)
        {
            _subscription = bus.Subscribe<T>(Add);
        }

        public List<T> Items { get; } = new List<T>();

        public int Count => Items.Count;

        public void Dispose()
        {
            _subscription.Dispose();
        }

        private void Add(in T message)
        {
            Items.Add(message);
        }
    }
}
