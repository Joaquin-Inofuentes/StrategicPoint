// VFXFinal · WP-10 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// El contexto que recibe el instalador de un efecto cuando hay compuerta: igual al del ámbito, salvo
    /// <see cref="Cues"/>, que es la <see cref="GatedCueBus"/> de ese efecto. Lo crea <see cref="ScopeBuilder"/>.
    /// </summary>
    internal sealed class GatedInstallContext : IInstallContext
    {
        private readonly IInstallContext _inner;

        internal GatedInstallContext(IInstallContext inner, GatedCueBus cues)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            Gate = cues ?? throw new ArgumentNullException(nameof(cues));
        }

        /// <summary>La compuerta del efecto.</summary>
        internal GatedCueBus Gate { get; }

        public IDomainBus Domain => _inner.Domain;

        public ICueBus Cues => Gate;

        public IClock Clock => _inner.Clock;

        public IScheduler Scheduler => _inner.Scheduler;

        public IRandom Random => _inner.Random;

        public ILog Log => _inner.Log;

        public T Port<T>() where T : class
        {
            return _inner.Port<T>();
        }

        public void Own(IDisposable disposable)
        {
            _inner.Own(disposable);
        }

        public void AddTickable(ITickable tickable)
        {
            _inner.AddTickable(tickable);
        }

        public bool TryMarkInstalled(string key)
        {
            return _inner.TryMarkInstalled(key);
        }
    }
}
