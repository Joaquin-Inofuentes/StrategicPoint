// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// <see cref="IInstallContext"/> mínimo para probar instaladores uno por uno: bus real, reloj manual, puertos a
    /// mano, y registro de lo que el instalador entrega con <c>Own</c> y de las claves que marca.
    /// </summary>
    public sealed class FakeInstallContext : IInstallContext, IDisposable
    {
        private readonly Dictionary<Type, object> _ports = new Dictionary<Type, object>();
        private readonly HashSet<string> _keys = new HashSet<string>(StringComparer.Ordinal);

        public readonly List<IDisposable> Owned = new List<IDisposable>();
        public readonly List<ITickable> Tickables = new List<ITickable>();
        public readonly ListLog ListLog = new ListLog();
        public readonly ManualClock ManualClock = new ManualClock();

        public FakeInstallContext()
        {
            Domain = new DomainBus(ListLog);
            Cues = new CueBus(ListLog);
            Scheduler = new Scheduler(ManualClock, ListLog);
            Random = new XorShiftRandom(7);
        }

        public IDomainBus Domain { get; }

        public ICueBus Cues { get; }

        public IClock Clock => ManualClock;

        public IScheduler Scheduler { get; }

        public IRandom Random { get; }

        public ILog Log => ListLog;

        public IReadOnlyCollection<string> MarkedKeys => _keys;

        public FakeInstallContext WithPort<T>(T port) where T : class
        {
            _ports[typeof(T)] = port;
            return this;
        }

        public T Port<T>() where T : class
        {
            if (_ports.TryGetValue(typeof(T), out object port))
            {
                return (T)port;
            }

            throw new InvalidOperationException("Falta el puerto " + typeof(T).Name + ".");
        }

        public void Own(IDisposable disposable)
        {
            Owned.Add(disposable);
        }

        public void AddTickable(ITickable tickable)
        {
            Tickables.Add(tickable);
        }

        public bool TryMarkInstalled(string key)
        {
            return _keys.Add(key);
        }

        public void Dispose()
        {
            for (int i = Owned.Count - 1; i >= 0; i--)
            {
                Owned[i].Dispose();
            }

            Owned.Clear();
        }
    }
}
