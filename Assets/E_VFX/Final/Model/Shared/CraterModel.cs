// VFXFinal · WP-13A · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>
    /// Ajustes de <see cref="CraterModel"/>. Para valores iniciales usar <see cref="CreateDefault"/>. Un campo que
    /// llega en 0 (o negativo, o NaN) se reemplaza por su valor por defecto al construir el modelo.
    /// </summary>
    [Serializable]
    public struct CraterSettings
    {
        public const int DefaultCapacity = 16;
        public const float DefaultMergeDistance = 1f;
        public const float DefaultMinPower = 0.2f;
        public const float DefaultRadiusScale = 1f;
        public const float DefaultMergeGrowth = 0.5f;
        public const float DefaultMaxRadius = 8f;

        /// <summary>Tope duro de la capacidad.</summary>
        public const int MaxCapacity = 256;

        [Tooltip("Cráteres vivos a la vez (anillo de capacidad fija). Al llenarse, el siguiente recicla al más viejo.")]
        [Min(1)]
        public int Capacity;

        [Tooltip("Distancia (m) por debajo de la cual una explosión nueva agranda el cráter vecino en lugar de crear otro.")]
        [Min(0.01f)]
        public float MergeDistance;

        [Tooltip("Potencia mínima (0..1) de una explosión para dejar cráter; las más débiles se ignoran.")]
        [Range(0f, 1f)]
        public float MinPower;

        [Tooltip("Radio del cráter = radio de la explosión por este factor. La vista aplica además su propio factor de dibujo (RadiusFactor del ViewConfig).")]
        [Min(0.01f)]
        public float RadiusScale;

        [Tooltip("Cuánto suma una explosión que se fusiona: radio nuevo = raíz(radio viejo al cuadrado + crecimiento x radio de la explosión al cuadrado).")]
        [Min(0.01f)]
        public float MergeGrowth;

        [Tooltip("Radio máximo (m) de un cráter, también después de fusionar.")]
        [Min(0.1f)]
        public float MaxRadius;

        /// <summary>Capacidad 16, fusión a 1 m, potencia mínima 0,2, escala 1, crecimiento 0,5, radio máximo 8 m.</summary>
        public static CraterSettings CreateDefault()
        {
            return new CraterSettings
            {
                Capacity = DefaultCapacity,
                MergeDistance = DefaultMergeDistance,
                MinPower = DefaultMinPower,
                RadiusScale = DefaultRadiusScale,
                MergeGrowth = DefaultMergeGrowth,
                MaxRadius = DefaultMaxRadius,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public CraterSettings Resolved()
        {
            CraterSettings result = this;
            if (result.Capacity < 1) { result.Capacity = DefaultCapacity; }
            if (result.Capacity > MaxCapacity) { result.Capacity = MaxCapacity; }
            if (!IsPositive(result.MergeDistance)) { result.MergeDistance = DefaultMergeDistance; }
            if (!IsPositive(result.MinPower)) { result.MinPower = DefaultMinPower; }
            if (!IsPositive(result.RadiusScale)) { result.RadiusScale = DefaultRadiusScale; }
            if (!IsPositive(result.MergeGrowth)) { result.MergeGrowth = DefaultMergeGrowth; }
            if (!IsPositive(result.MaxRadius)) { result.MaxRadius = DefaultMaxRadius; }
            return result;
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// Cráteres que dejan las explosiones. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Anillo de capacidad fija (16 por defecto): cuando está lleno, el cráter nuevo ocupa el lugar del más
    /// viejo (por orden de creación) y antes se publica <see cref="CraterRecycled"/> con el id del reciclado.</item>
    /// <item>Si la explosión cae a menos de <c>MergeDistance</c> de un cráter vivo, se agranda el más cercano en
    /// lugar de crear otro: se vuelve a publicar <see cref="CraterCreated"/> con el MISMO id y el radio nuevo
    /// (posición y normal se conservan; no cambia su antigüedad). Si el radio ya está en el tope, no se republica.</item>
    /// <item>Ignora las explosiones con potencia bajo <c>MinPower</c> y las de radio 0 o negativo.</item>
    /// <item>El radio del cráter es el de la explosión por <c>RadiusScale</c>, con tope <c>MaxRadius</c>. Los ids son
    /// 1, 2, 3... y no se reutilizan.</item>
    /// </list>
    /// Escucha <see cref="ExplosionOccurred"/>; publica <see cref="CraterCreated"/> y <see cref="CraterRecycled"/>.
    /// </summary>
    public sealed class CraterModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly CraterSettings _settings;
        private readonly Slot[] _slots;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private int _nextId = 1;
        private long _nextOrder;
        private bool _disposed;

        public CraterModel(IDomainBus domain, CraterSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();
            _slots = new Slot[_settings.Capacity];

            _subscriptions.Add(_domain.Subscribe<ExplosionOccurred>(OnExplosion));
        }

        /// <summary>Ajustes efectivos (con los ceros ya reemplazados por los valores por defecto).</summary>
        public CraterSettings Settings => _settings;

        /// <summary>Cráteres vivos.</summary>
        public int Count
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _slots.Length; i++)
                {
                    if (_slots[i].Used)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Radio de un cráter vivo; false si ese id no está vivo.</summary>
        public bool TryGetRadius(int craterId, out float radius)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].Used && _slots[i].Id == craterId)
                {
                    radius = _slots[i].Radius;
                    return true;
                }
            }

            radius = 0f;
            return false;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            Array.Clear(_slots, 0, _slots.Length);
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            if (!(fact.Power01 >= _settings.MinPower) || !(fact.Radius > 0f) || float.IsInfinity(fact.Radius))
            {
                return;
            }

            float radius = Mathf.Min(fact.Radius * _settings.RadiusScale, _settings.MaxRadius);
            int near = FindNearest(fact.Position);
            if (near >= 0)
            {
                Merge(near, radius);
                return;
            }

            int slot = FindFreeSlot();
            if (slot < 0)
            {
                slot = FindOldest();
                _domain.Publish(new CraterRecycled(_slots[slot].Id));
            }

            _slots[slot] = new Slot
            {
                Used = true,
                Id = _nextId++,
                Order = _nextOrder++,
                Position = fact.Position,
                Normal = fact.Normal,
                Radius = radius,
                Surface = fact.Surface,
            };
            Publish(_slots[slot]);
        }

        private void Merge(int index, float explosionRadius)
        {
            float old = _slots[index].Radius;
            float grown = Mathf.Sqrt(old * old + _settings.MergeGrowth * explosionRadius * explosionRadius);
            grown = Mathf.Min(grown, _settings.MaxRadius);
            if (!(grown > old))
            {
                return;   // ya está en el tope: no hay nada que mostrar
            }

            _slots[index].Radius = grown;
            Publish(_slots[index]);
        }

        private int FindNearest(Vector3 position)
        {
            int best = -1;
            float bestSqr = _settings.MergeDistance * _settings.MergeDistance;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].Used)
                {
                    continue;
                }

                float sqr = (_slots[i].Position - position).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = i;
                }
            }

            return best;
        }

        private int FindFreeSlot()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].Used)
                {
                    return i;
                }
            }

            return -1;
        }

        private int FindOldest()
        {
            int oldest = 0;
            for (int i = 1; i < _slots.Length; i++)
            {
                if (_slots[i].Order < _slots[oldest].Order)
                {
                    oldest = i;
                }
            }

            return oldest;
        }

        private void Publish(in Slot slot)
        {
            _domain.Publish(new CraterCreated(slot.Id, slot.Position, slot.Normal, slot.Radius, slot.Surface));
        }

        private struct Slot
        {
            public bool Used;
            public int Id;
            public long Order;
            public Vector3 Position;
            public Vector3 Normal;
            public float Radius;
            public SurfaceKind Surface;
        }
    }
}
