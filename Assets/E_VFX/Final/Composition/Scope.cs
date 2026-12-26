// VFXFinal · WP-15 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Un ámbito armado (una estación del showcase o la escena de juego): buses, reloj, planificador, azar, puertos y
    /// todo lo que los instaladores entregaron. Lo crea <see cref="ScopeBuilder"/>; nunca es global.
    /// <list type="bullet">
    /// <item><see cref="Tick"/>: <c>Clock.Advance</c> -> <c>Scheduler.Tick</c> -> tickables (en orden de alta).</item>
    /// <item><see cref="Dispose"/>: lo entregado con <c>Own</c> en orden inverso (controllers antes que modelos, porque
    /// se instalan después), cancela lo agendado y suelta los tickables; al final avisa si quedaron suscripciones
    /// vivas en algún bus (alguien no se dio de baja). Idempotente. Las vistas se desenlazan ANTES, desde el root.</item>
    /// </list>
    /// </summary>
    public sealed class Scope : IDisposable
    {
        private readonly DomainBus _domain;
        private readonly CueBus _cues;
        private readonly Scheduler _scheduler;
        private readonly PortRegistry _ports;
        private readonly TickRegistry _tickables;
        private readonly List<IDisposable> _owned = new List<IDisposable>();
        private readonly HashSet<string> _marked = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string> _installedKeys = new List<string>();
        private bool _invalidDeltaReported;

        internal Scope(int seed, ILog log, PortRegistry ports)
        {
            Log = log ?? throw new ArgumentNullException(nameof(log));
            _ports = ports ?? throw new ArgumentNullException(nameof(ports));
            Seed = seed;
            _domain = new DomainBus(log);
            _cues = new CueBus(log);
            Clock = new ManualClock();
            _scheduler = new Scheduler(Clock, log);
            Random = new XorShiftRandom(seed);
            _tickables = new TickRegistry(log);
        }

        public IDomainBus Domain => _domain;

        public ICueBus Cues => _cues;

        public IBusDiagnostics DomainDiagnostics => _domain;

        public IBusDiagnostics CueDiagnostics => _cues;

        public ManualClock Clock { get; }

        public IScheduler Scheduler => _scheduler;

        public IRandom Random { get; }

        public ILog Log { get; }

        /// <summary>Semilla con la que se armó.</summary>
        public int Seed { get; }

        /// <summary>Claves de los instaladores que corrió el builder, en el orden en que corrieron.</summary>
        public IReadOnlyList<string> InstalledKeys => _installedKeys;

        /// <summary>Cantidad de objetos entregados con <c>Own</c> todavía sin liberar.</summary>
        public int OwnedCount => _owned.Count;

        /// <summary>Cantidad de tickables.</summary>
        public int TickableCount => _tickables.Count;

        public bool IsDisposed { get; private set; }

        /// <summary>El puerto de ese tipo; lanza <see cref="InvalidOperationException"/> si falta.</summary>
        public T Port<T>() where T : class
        {
            return _ports.Get<T>();
        }

        public bool TryPort<T>(out T port) where T : class
        {
            return _ports.TryGet(out port);
        }

        /// <summary>
        /// Avanza el ámbito: reloj, planificador y tickables, con el mismo delta. Un delta negativo, NaN o infinito se
        /// toma como 0 (se avisa una vez). Después de <see cref="Dispose"/> lanza <see cref="ObjectDisposedException"/>.
        /// </summary>
        public void Tick(float deltaTime)
        {
            if (IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Scope));
            }

            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
            {
                if (!_invalidDeltaReported)
                {
                    _invalidDeltaReported = true;
                    Log.Warn("Scope: delta inválido (" + deltaTime + "); se usa 0.");
                }

                deltaTime = 0f;
            }

            Clock.Advance(deltaTime);
            _scheduler.Tick(deltaTime);
            _tickables.Tick(deltaTime);
        }

        public void Dispose()
        {
            if (IsDisposed)
            {
                return;
            }

            IsDisposed = true;
            for (int i = _owned.Count - 1; i >= 0; i--)
            {
                IDisposable item = _owned[i];
                try
                {
                    item.Dispose();
                }
                catch (Exception exception)
                {
                    Log.Error("Scope: " + item.GetType().Name + ".Dispose lanzó una excepción; se sigue con los demás. " + exception);
                }
            }

            _owned.Clear();
            _scheduler.CancelAll();
            _tickables.Clear();

            if (_domain.SubscriptionCount > 0)
            {
                Log.Warn("Scope: quedaron " + _domain.SubscriptionCount + " suscripciones vivas en el bus de dominio (¿un modelo o controller sin Own?).");
            }

            if (_cues.SubscriptionCount > 0)
            {
                Log.Warn("Scope: quedaron " + _cues.SubscriptionCount + " suscripciones vivas en el bus de cues (¿vistas sin desenlazar?).");
            }
        }

        internal void Own(IDisposable disposable)
        {
            if (disposable == null)
            {
                throw new ArgumentNullException(nameof(disposable));
            }

            if (IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Scope), "No se puede entregar nada a un ámbito ya cerrado.");
            }

            _owned.Add(disposable);
        }

        internal void AddTickable(ITickable tickable)
        {
            if (IsDisposed)
            {
                throw new ObjectDisposedException(nameof(Scope), "No se puede agregar un tickable a un ámbito ya cerrado.");
            }

            _tickables.Add(tickable);
        }

        internal bool TryMarkInstalled(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("La clave no puede estar vacía.", nameof(key));
            }

            return _marked.Add(key);
        }

        internal void RecordInstalled(string key)
        {
            _installedKeys.Add(key);
        }
    }
}
