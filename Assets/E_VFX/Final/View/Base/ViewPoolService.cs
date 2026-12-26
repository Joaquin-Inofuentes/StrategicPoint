// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Pool de vistas de un ámbito (plan, 4.5; anexo B, 7.1). Reglas:
    /// <list type="bullet">
    /// <item>La clave es el prefab. Los ajustes son los de la primera llamada con ese prefab (si después llegan otros,
    /// se avisa una vez y se ignoran).</item>
    /// <item>Las instancias cuelgan de <c>root</c> (un hijo del <see cref="ViewScope"/>) y se enlazan con
    /// <see cref="ViewScope.BindSpawned"/> al crearse: escuchan cues y <c>ResetCue</c> aunque estén libres.</item>
    /// <item>Se crean dentro de un contenedor inactivo, así que su <c>Awake</c> corre recién al primer alquiler. Las
    /// vistas se preparan en <c>OnBind</c>, no en <c>Awake</c>.</item>
    /// <item><see cref="Prewarm{T}"/> se reparte: cada <see cref="Tick"/> crea como máximo <see cref="PrewarmPerTick"/>
    /// instancias en total. <see cref="FlushPrewarm"/> crea todo lo pendiente ya.</item>
    /// <item>Tope (<c>Max</c>) lleno: <see cref="OverflowPolicy.RecycleOldest"/> devuelve el alquiler más viejo y lo
    /// reusa; <see cref="OverflowPolicy.DropNew"/> devuelve null; <see cref="OverflowPolicy.Grow"/> crea una más.
    /// <c>Max</c> &lt;= 0 es un error de configuración: se avisa y se usa <c>max(Prewarm, 1)</c>.</item>
    /// <item><see cref="Tick"/> devuelve las alquiladas con <see cref="IPooledView.IsFinished"/> y fuerza el fin
    /// (Finishing y devolución) de las que superan <c>MaxLifetimeSeconds</c> según el reloj del ámbito.</item>
    /// <item>Una excepción de <c>OnRent</c>, <c>IsFinished</c> u <c>OnReturn</c> se registra y no corta al resto
    /// (si <c>IsFinished</c> lanza, la instancia se devuelve).</item>
    /// </list>
    /// </summary>
    public sealed class ViewPoolService : IViewPools, IDisposable
    {
        /// <summary>Valor por defecto de <see cref="PrewarmPerTick"/>.</summary>
        public const int DefaultPrewarmPerTick = 4;

        private readonly Transform _root;
        private readonly ViewScope _scope;
        private readonly IClock _clock;
        private readonly ILog _log;
        private readonly Dictionary<Component, Pool> _pools = new Dictionary<Component, Pool>();
        private readonly List<Pool> _poolOrder = new List<Pool>();
        private readonly Dictionary<IPooledView, Entry> _entries = new Dictionary<IPooledView, Entry>();
        private Transform _incubator;
        private int _rentedCount;
        private int _created;
        private bool _disposed;
        private bool _unknownReturnReported;

        /// <param name="root">Padre de las instancias (en el showcase, el hijo "Pool" del ViewScope).</param>
        /// <param name="scope">Ámbito que enlaza cada instancia nueva (<see cref="ViewScope.BindSpawned"/>).</param>
        /// <param name="clock">Reloj del ámbito (para <c>MaxLifetimeSeconds</c>).</param>
        /// <param name="log">Registro del ámbito.</param>
        public ViewPoolService(Transform root, ViewScope scope, IClock clock, ILog log)
        {
            _root = root != null ? root : throw new ArgumentNullException(nameof(root));
            _scope = scope != null ? scope : throw new ArgumentNullException(nameof(scope));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        /// <summary>Instancias que puede crear cada <see cref="Tick"/> para cumplir los prewarm pendientes (mínimo 1).</summary>
        public int PrewarmPerTick { get; set; } = DefaultPrewarmPerTick;

        public int RentedCount => _rentedCount;

        /// <summary>Alquiladas de pools sin vida máxima: las únicas que el pool no devuelve solo (checks, G4).</summary>
        public int PersistentRentedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _poolOrder.Count; i++)
                {
                    if (_poolOrder[i].Settings.MaxLifetimeSeconds <= 0f)
                    {
                        count += _poolOrder[i].Rented.Count;
                    }
                }

                return count;
            }
        }

        /// <summary>Suscripciones que tienen las instancias de los pools (crecen al crear instancias; checks, G4).</summary>
        public int InstanceSubscriptionCount
        {
            get
            {
                int count = 0;
                var views = new List<CueViewBehaviour>(4);
                foreach (Entry entry in _entries.Values)
                {
                    if (entry.GameObject == null)
                    {
                        continue;
                    }

                    entry.GameObject.GetComponentsInChildren(true, views);
                    for (int i = 0; i < views.Count; i++)
                    {
                        count += views[i].SubscriptionCount;
                    }
                }

                return count;
            }
        }

        /// <summary>Instancias vivas de todos los pools (libres más alquiladas).</summary>
        public int InstanceCount => _entries.Count;

        /// <summary>Instancias que faltan crear para cumplir los prewarm pedidos.</summary>
        public int PendingPrewarm
        {
            get
            {
                int pending = 0;
                for (int i = 0; i < _poolOrder.Count; i++)
                {
                    pending += _poolOrder[i].PendingPrewarm;
                }

                return pending;
            }
        }

        /// <summary>Cantidad de pools (prefabs distintos).</summary>
        public int PoolCount => _poolOrder.Count;

        /// <summary>true después de <see cref="Dispose"/>.</summary>
        public bool IsDisposed => _disposed;

        public void Prewarm<T>(T prefab, in PoolSettings settings) where T : Component, IPooledView
        {
            EnsureUsable();
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }

            Pool pool = GetOrCreatePool(prefab, in settings);
            int target = settings.Prewarm;
            if (target > pool.EffectiveMax && pool.Settings.Overflow != OverflowPolicy.Grow)
            {
                _log.Warn("ViewPoolService: Prewarm " + target + " de '" + prefab.name + "' supera el tope " + pool.EffectiveMax + "; se recorta.");
                target = pool.EffectiveMax;
            }

            if (target > pool.PrewarmTarget)
            {
                pool.PrewarmTarget = target;
            }
        }

        public T Rent<T>(T prefab, Vector3 position, Quaternion rotation, in PoolSettings settings) where T : Component, IPooledView
        {
            EnsureUsable();
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }

            Pool pool = GetOrCreatePool(prefab, in settings);
            Entry entry = TakeFree(pool);
            if (entry == null)
            {
                if (pool.All.Count < pool.EffectiveMax)
                {
                    entry = Create(pool);
                }
                else
                {
                    switch (pool.Settings.Overflow)
                    {
                        case OverflowPolicy.RecycleOldest:
                            if (pool.Rented.Count > 0)
                            {
                                ReturnEntry(pool.Rented[0]);
                                entry = TakeFree(pool);
                            }

                            break;
                        case OverflowPolicy.DropNew:
                            return null;
                        case OverflowPolicy.Grow:
                            entry = Create(pool);
                            break;
                    }

                    if (entry == null)
                    {
                        entry = Create(pool);   // tope lleno de instancias destruidas: se repone
                    }
                }
            }

            if (entry == null)
            {
                return null;
            }

            Transform transform = entry.Component.transform;
            if (transform.parent != _root)
            {
                transform.SetParent(_root, false);
            }

            transform.SetPositionAndRotation(position, rotation);
            entry.GameObject.SetActive(true);
            entry.State = PoolState.Rented;
            entry.RentedAt = _clock.Time;
            pool.Rented.Add(entry);
            _rentedCount++;

            try
            {
                entry.View.OnRent();
            }
            catch (Exception exception)
            {
                _log.Error("ViewPoolService: OnRent de '" + pool.Prefab.name + "' lanzó una excepción. " + exception);
            }

            return (T)entry.Component;
        }

        public void Return(IPooledView view)
        {
            if (view == null || _disposed)
            {
                return;
            }

            if (!_entries.TryGetValue(view, out Entry entry))
            {
                if (!_unknownReturnReported)
                {
                    _unknownReturnReported = true;
                    _log.Warn("ViewPoolService: se devolvió una vista que no es de este pool (" + view.GetType().Name + "); se ignora.");
                }

                return;
            }

            ReturnEntry(entry);
        }

        public void ReturnAll()
        {
            for (int p = 0; p < _poolOrder.Count; p++)
            {
                List<Entry> rented = _poolOrder[p].Rented;
                while (rented.Count > 0)
                {
                    ReturnEntry(rented[rented.Count - 1]);
                }
            }
        }

        /// <summary>
        /// Devuelve las terminadas, fuerza el fin de las vencidas y avanza los prewarm pendientes. Lo llama el ámbito
        /// una vez por cuadro, después de avanzar el reloj.
        /// </summary>
        public void Tick()
        {
            if (_disposed)
            {
                return;
            }

            float now = _clock.Time;
            for (int p = 0; p < _poolOrder.Count; p++)
            {
                Pool pool = _poolOrder[p];
                float maxLifetime = pool.Settings.MaxLifetimeSeconds;
                List<Entry> rented = pool.Rented;
                for (int i = rented.Count - 1; i >= 0; i--)
                {
                    if (i >= rented.Count)
                    {
                        continue;   // un OnReturn devolvió otras
                    }

                    Entry entry = rented[i];
                    bool finished;
                    if (entry.GameObject == null)
                    {
                        finished = true;
                    }
                    else
                    {
                        try
                        {
                            finished = entry.View.IsFinished;
                        }
                        catch (Exception exception)
                        {
                            _log.Error("ViewPoolService: IsFinished de '" + pool.Prefab.name + "' lanzó una excepción; se devuelve. " + exception);
                            finished = true;
                        }
                    }

                    if (!finished && maxLifetime > 0f && now - entry.RentedAt >= maxLifetime)
                    {
                        finished = true;   // MaxLifetime fuerza Finishing
                    }

                    if (finished)
                    {
                        ReturnEntry(entry);
                    }
                }
            }

            AdvancePrewarm(PrewarmPerTick > 0 ? PrewarmPerTick : 1);
        }

        /// <summary>Crea ya todo el prewarm pendiente (tests, o un ámbito que prefiere pagar todo al inicio).</summary>
        public void FlushPrewarm()
        {
            EnsureUsable();
            AdvancePrewarm(int.MaxValue);
        }

        /// <summary>Estado de una instancia de este pool; false si no es de acá.</summary>
        public bool TryGetState(IPooledView view, out PoolState state)
        {
            if (view != null && _entries.TryGetValue(view, out Entry entry))
            {
                state = entry.State;
                return true;
            }

            state = PoolState.Prewarmed;
            return false;
        }

        /// <summary>Instancias vivas del pool de ese prefab (0 si no hay pool).</summary>
        public int InstanceCountOf(Component prefab)
        {
            return prefab != null && _pools.TryGetValue(prefab, out Pool pool) ? pool.All.Count : 0;
        }

        /// <summary>Instancias alquiladas del pool de ese prefab.</summary>
        public int RentedCountOf(Component prefab)
        {
            return prefab != null && _pools.TryGetValue(prefab, out Pool pool) ? pool.Rented.Count : 0;
        }

        /// <summary>Devuelve todo y destruye todas las instancias (diferido en Play: <c>Destroy</c>). Idempotente.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            ReturnAll();
            _disposed = true;
            for (int p = 0; p < _poolOrder.Count; p++)
            {
                List<Entry> all = _poolOrder[p].All;
                for (int i = 0; i < all.Count; i++)
                {
                    DestroyObject(all[i].GameObject);
                }
            }

            if (_incubator != null)
            {
                DestroyObject(_incubator.gameObject);
            }

            _incubator = null;
            _entries.Clear();
            _pools.Clear();
            _poolOrder.Clear();
            _rentedCount = 0;
        }

        private Pool GetOrCreatePool(Component prefab, in PoolSettings settings)
        {
            if (_pools.TryGetValue(prefab, out Pool pool))
            {
                if (!pool.SettingsMismatchReported && !SameSettings(in pool.Settings, in settings))
                {
                    pool.SettingsMismatchReported = true;
                    _log.Warn("ViewPoolService: '" + prefab.name + "' se pidió con otros ajustes; se mantienen los primeros.");
                }

                return pool;
            }

            int effectiveMax = settings.Max;
            if (effectiveMax <= 0)
            {
                effectiveMax = settings.Prewarm > 0 ? settings.Prewarm : 1;
                _log.Warn("ViewPoolService: '" + prefab.name + "' sin Max (" + settings.Max + "); se usa " + effectiveMax + ".");
            }

            pool = new Pool(prefab, settings, effectiveMax);
            _pools.Add(prefab, pool);
            _poolOrder.Add(pool);
            return pool;
        }

        private Entry TakeFree(Pool pool)
        {
            while (pool.Free.Count > 0)
            {
                Entry entry = pool.Free.Pop();
                if (entry.GameObject != null)
                {
                    return entry;
                }

                Forget(entry);   // la destruyeron desde afuera
            }

            return null;
        }

        private Entry Create(Pool pool)
        {
            Transform incubator = Incubator();
            Component instance = Object.Instantiate(pool.Prefab, incubator, false);
            _created++;
            GameObject gameObject = instance.gameObject;
            gameObject.name = pool.Prefab.name + " #" + _created;
            gameObject.SetActive(false);
            gameObject.transform.SetParent(_root, false);

            var entry = new Entry(pool, instance, (IPooledView)instance, gameObject);
            pool.All.Add(entry);
            _entries.Add(entry.View, entry);

            try
            {
                _scope.BindSpawned(gameObject);
            }
            catch (Exception exception)
            {
                _log.Error("ViewPoolService: no se pudo enlazar '" + gameObject.name + "'. " + exception);
            }

            return entry;
        }

        private void ReturnEntry(Entry entry)
        {
            if (entry.State == PoolState.Prewarmed)
            {
                return;
            }

            Pool pool = entry.Pool;
            entry.State = PoolState.Finishing;
            pool.Rented.Remove(entry);
            _rentedCount--;

            if (entry.GameObject == null)
            {
                Forget(entry);
                return;
            }

            try
            {
                entry.View.OnReturn();
            }
            catch (Exception exception)
            {
                _log.Error("ViewPoolService: OnReturn de '" + pool.Prefab.name + "' lanzó una excepción. " + exception);
            }

            if (entry.GameObject == null)
            {
                Forget(entry);
                return;
            }

            entry.GameObject.SetActive(false);
            Transform transform = entry.GameObject.transform;
            if (transform.parent != _root)
            {
                transform.SetParent(_root, false);
            }

            entry.State = PoolState.Prewarmed;
            pool.Free.Push(entry);
        }

        private void AdvancePrewarm(int budget)
        {
            for (int p = 0; p < _poolOrder.Count && budget > 0; p++)
            {
                Pool pool = _poolOrder[p];
                while (budget > 0 && pool.PendingPrewarm > 0)
                {
                    pool.Free.Push(Create(pool));
                    budget--;
                }
            }
        }

        private void Forget(Entry entry)
        {
            entry.Pool.All.Remove(entry);
            entry.Pool.Rented.Remove(entry);
            _entries.Remove(entry.View);
        }

        private Transform Incubator()
        {
            if (_incubator == null)
            {
                var holder = new GameObject("Incubadora");
                holder.SetActive(false);
                holder.transform.SetParent(_root, false);
                _incubator = holder.transform;
            }

            return _incubator;
        }

        private void EnsureUsable()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ViewPoolService));
            }
        }

        private static bool SameSettings(in PoolSettings a, in PoolSettings b)
        {
            return a.Prewarm == b.Prewarm && a.Max == b.Max && a.Overflow == b.Overflow && a.MaxLifetimeSeconds == b.MaxLifetimeSeconds;
        }

        private static void DestroyObject(GameObject gameObject)
        {
            if (gameObject == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(gameObject);
            }
            else
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        private sealed class Pool
        {
            public readonly Component Prefab;
            public readonly PoolSettings Settings;
            public readonly int EffectiveMax;
            public readonly List<Entry> All = new List<Entry>();
            public readonly Stack<Entry> Free = new Stack<Entry>();
            public readonly List<Entry> Rented = new List<Entry>();   // en orden de alquiler: [0] es el más viejo
            public int PrewarmTarget;
            public bool SettingsMismatchReported;

            public Pool(Component prefab, PoolSettings settings, int effectiveMax)
            {
                Prefab = prefab;
                Settings = settings;
                EffectiveMax = effectiveMax;
            }

            public int PendingPrewarm => PrewarmTarget > All.Count ? PrewarmTarget - All.Count : 0;
        }

        private sealed class Entry
        {
            public readonly Pool Pool;
            public readonly Component Component;
            public readonly IPooledView View;
            public readonly GameObject GameObject;
            public PoolState State;
            public float RentedAt;

            public Entry(Pool pool, Component component, IPooledView view, GameObject gameObject)
            {
                Pool = pool;
                Component = component;
                View = view;
                GameObject = gameObject;
                State = PoolState.Prewarmed;
            }
        }
    }
}
