// VFXFinal · WP-15 · contrato v1
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// <see cref="IInstallContext"/> de un <see cref="Scope"/> en construcción. Lo crea <see cref="ScopeBuilder"/> y lo
    /// pasa a cada instalador; un instalador no lo guarda.
    /// </summary>
    public sealed class InstallContext : IInstallContext
    {
        private readonly Scope _scope;

        internal InstallContext(Scope scope)
        {
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        }

        public IDomainBus Domain => _scope.Domain;

        public ICueBus Cues => _scope.Cues;

        public IClock Clock => _scope.Clock;

        public IScheduler Scheduler => _scope.Scheduler;

        public IRandom Random => _scope.Random;

        public ILog Log => _scope.Log;

        public T Port<T>() where T : class
        {
            return _scope.Port<T>();
        }

        public void Own(IDisposable disposable)
        {
            _scope.Own(disposable);
        }

        public void AddTickable(ITickable tickable)
        {
            _scope.AddTickable(tickable);
        }

        public bool TryMarkInstalled(string key)
        {
            return _scope.TryMarkInstalled(key);
        }
    }
}
