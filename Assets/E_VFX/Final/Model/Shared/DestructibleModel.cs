// VFXFinal · WP-13A · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>
    /// Ajustes de <see cref="DestructibleModel"/>. Para valores iniciales usar <see cref="CreateDefault"/>. Un campo
    /// numérico que llega en 0 (o negativo, o NaN) se reemplaza por su valor por defecto al construir el modelo; para
    /// "casi inmune" usar un multiplicador mínimo (por ejemplo 0,0001). El daño que sufre la integridad es
    /// <c>cantidad x multiplicador del tipo de daño x multiplicador del material / vida máxima</c>.
    /// </summary>
    [Serializable]
    public struct DestructibleSettings
    {
        /// <summary>Vida máxima por defecto.</summary>
        public const float DefaultMaxHealthValue = 100f;

        /// <summary>Cantidad de etapas por defecto.</summary>
        public const int DefaultStageCountValue = 4;

        [Tooltip("Vida máxima cuando DestructibleRegistered llega con vida máxima 0 o negativa.")]
        [Min(1f)]
        public float DefaultMaxHealth;

        [Tooltip("Cantidad de etapas cuando DestructibleRegistered llega con menos de 2. Con 4: 1,00 / 0,66 / 0,33 / 0 (reparto parejo).")]
        [Min(2)]
        public int DefaultStageCount;

        [Tooltip("Cuánta integridad (0..1) pierde un destruible que se quemó por completo (Burn01 = 1). 0 usa el valor por defecto.")]
        [Range(0f, 1f)]
        public float BurnIntegrityLoss;

        [Tooltip("Si está activo, publica DestructibleStageChanged en cada daño que baja la integridad, aunque la etapa no cambie (la etapa se mantiene). Si no, sólo al cambiar de etapa.")]
        public bool PublishOnEveryHit;

        [Tooltip("Multiplicador del daño por bala. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float BulletMultiplier;

        [Tooltip("Multiplicador del daño por explosión. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float ExplosionMultiplier;

        [Tooltip("Multiplicador del daño por fuego (DamageRequested de fuego). 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float FireMultiplier;

        [Tooltip("Multiplicador del daño cuerpo a cuerpo. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float MeleeMultiplier;

        [Tooltip("Multiplicador del daño por caída. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float FallMultiplier;

        [Tooltip("Multiplicador de daño sobre material tierra. Mayor que 1 = más frágil. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float DirtMultiplier;

        [Tooltip("Multiplicador de daño sobre material pasto. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float GrassMultiplier;

        [Tooltip("Multiplicador de daño sobre material madera. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float WoodMultiplier;

        [Tooltip("Multiplicador de daño sobre material hormigón. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float ConcreteMultiplier;

        [Tooltip("Multiplicador de daño sobre material metal. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float MetalMultiplier;

        [Tooltip("Multiplicador de daño sobre material vidrio. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float GlassMultiplier;

        [Tooltip("Multiplicador de daño sobre material carne. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float FleshMultiplier;

        [Tooltip("Multiplicador de daño sobre material agua. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float WaterMultiplier;

        [Tooltip("Multiplicador de daño sobre material nieve. 0 usa el valor por defecto (1).")]
        [Min(0f)]
        public float SnowMultiplier;

        /// <summary>Vida 100, 4 etapas, quemado total = -30 % de integridad, todos los multiplicadores en 1.</summary>
        public static DestructibleSettings CreateDefault()
        {
            return new DestructibleSettings
            {
                DefaultMaxHealth = DefaultMaxHealthValue,
                DefaultStageCount = DefaultStageCountValue,
                BurnIntegrityLoss = 0.3f,
                PublishOnEveryHit = false,
                BulletMultiplier = 1f,
                ExplosionMultiplier = 1f,
                FireMultiplier = 1f,
                MeleeMultiplier = 1f,
                FallMultiplier = 1f,
                DirtMultiplier = 1f,
                GrassMultiplier = 1f,
                WoodMultiplier = 1f,
                ConcreteMultiplier = 1f,
                MetalMultiplier = 1f,
                GlassMultiplier = 1f,
                FleshMultiplier = 1f,
                WaterMultiplier = 1f,
                SnowMultiplier = 1f,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public DestructibleSettings Resolved()
        {
            DestructibleSettings defaults = CreateDefault();
            DestructibleSettings result = this;
            if (!IsPositive(result.DefaultMaxHealth)) { result.DefaultMaxHealth = defaults.DefaultMaxHealth; }
            if (result.DefaultStageCount < 2) { result.DefaultStageCount = defaults.DefaultStageCount; }
            if (!IsPositive(result.BurnIntegrityLoss)) { result.BurnIntegrityLoss = defaults.BurnIntegrityLoss; }
            if (result.BurnIntegrityLoss > 1f) { result.BurnIntegrityLoss = 1f; }
            if (!IsPositive(result.BulletMultiplier)) { result.BulletMultiplier = defaults.BulletMultiplier; }
            if (!IsPositive(result.ExplosionMultiplier)) { result.ExplosionMultiplier = defaults.ExplosionMultiplier; }
            if (!IsPositive(result.FireMultiplier)) { result.FireMultiplier = defaults.FireMultiplier; }
            if (!IsPositive(result.MeleeMultiplier)) { result.MeleeMultiplier = defaults.MeleeMultiplier; }
            if (!IsPositive(result.FallMultiplier)) { result.FallMultiplier = defaults.FallMultiplier; }
            if (!IsPositive(result.DirtMultiplier)) { result.DirtMultiplier = defaults.DirtMultiplier; }
            if (!IsPositive(result.GrassMultiplier)) { result.GrassMultiplier = defaults.GrassMultiplier; }
            if (!IsPositive(result.WoodMultiplier)) { result.WoodMultiplier = defaults.WoodMultiplier; }
            if (!IsPositive(result.ConcreteMultiplier)) { result.ConcreteMultiplier = defaults.ConcreteMultiplier; }
            if (!IsPositive(result.MetalMultiplier)) { result.MetalMultiplier = defaults.MetalMultiplier; }
            if (!IsPositive(result.GlassMultiplier)) { result.GlassMultiplier = defaults.GlassMultiplier; }
            if (!IsPositive(result.FleshMultiplier)) { result.FleshMultiplier = defaults.FleshMultiplier; }
            if (!IsPositive(result.WaterMultiplier)) { result.WaterMultiplier = defaults.WaterMultiplier; }
            if (!IsPositive(result.SnowMultiplier)) { result.SnowMultiplier = defaults.SnowMultiplier; }
            return result;
        }

        /// <summary>Multiplicador de este tipo de daño (con los ajustes ya resueltos).</summary>
        public float MultiplierOf(DamageKind kind)
        {
            switch (kind)
            {
                case DamageKind.Bullet: return BulletMultiplier;
                case DamageKind.Explosion: return ExplosionMultiplier;
                case DamageKind.Fire: return FireMultiplier;
                case DamageKind.Melee: return MeleeMultiplier;
                case DamageKind.Fall: return FallMultiplier;
                default: return 1f;
            }
        }

        /// <summary>Multiplicador de este material (con los ajustes ya resueltos).</summary>
        public float MultiplierOf(SurfaceKind material)
        {
            switch (material)
            {
                case SurfaceKind.Dirt: return DirtMultiplier;
                case SurfaceKind.Grass: return GrassMultiplier;
                case SurfaceKind.Wood: return WoodMultiplier;
                case SurfaceKind.Concrete: return ConcreteMultiplier;
                case SurfaceKind.Metal: return MetalMultiplier;
                case SurfaceKind.Glass: return GlassMultiplier;
                case SurfaceKind.Flesh: return FleshMultiplier;
                case SurfaceKind.Water: return WaterMultiplier;
                case SurfaceKind.Snow: return SnowMultiplier;
                default: return 1f;
            }
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// Integridad y etapas de los destruibles registrados con <see cref="DestructibleRegistered"/>. Reglas (anexo B,
    /// sección 5):
    /// <list type="bullet">
    /// <item>La etapa es función de la integridad (1 = intacto, 0 = destruido) por umbrales parejos: con N etapas, la
    /// etapa k vale mientras la integridad queda por encima de (N-2-k)/(N-1) y hasta (N-1-k)/(N-1). Con 4 etapas:
    /// 1,00 / 0,66 / 0,33 / 0 (en realidad 2/3 y 1/3). La última etapa equivale a destruido.</item>
    /// <item>El daño de <see cref="DamageRequested"/> se multiplica por tipo de daño y por material.</item>
    /// <item>El fuego baja la integridad de dos maneras: por <see cref="DamageRequested"/> de fuego (con su
    /// multiplicador) y por <see cref="BurnProgressChanged"/> (pérdida = <c>BurnIntegrityLoss</c> x el mayor Burn01
    /// visto).</item>
    /// <item>La etapa nunca retrocede. Un daño que salta varias etapas publica un solo
    /// <see cref="DestructibleStageChanged"/> con la etapa final, con el punto, la dirección y la causa de ESE daño
    /// (un quemado: causa Fire, punto = posición del destruible, dirección = arriba). Registrar no publica nada.</item>
    /// <item>Al llegar a 0 publica <see cref="DestructibleDestroyed"/> (después del cambio de etapa) y desde entonces
    /// ignora todo sobre esa entidad. Los ids no registrados se ignoran.</item>
    /// <item>Registrar otra vez un id existente lo reinicia (intacto, etapa 0).</item>
    /// </list>
    /// </summary>
    public sealed class DestructibleModel : IDisposable
    {
        private const float StageEpsilon = 1e-4f;

        private readonly IDomainBus _domain;
        private readonly DestructibleSettings _settings;
        private readonly Dictionary<EntityId, Entry> _entries = new Dictionary<EntityId, Entry>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public DestructibleModel(IDomainBus domain, DestructibleSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<DestructibleRegistered>(OnRegistered));
            _subscriptions.Add(_domain.Subscribe<DamageRequested>(OnDamageRequested));
            _subscriptions.Add(_domain.Subscribe<BurnProgressChanged>(OnBurnProgressChanged));
        }

        /// <summary>Ajustes efectivos (con los ceros ya reemplazados por los valores por defecto).</summary>
        public DestructibleSettings Settings => _settings;

        /// <summary>Destruibles registrados (destruidos incluidos).</summary>
        public int Count => _entries.Count;

        public bool IsKnown(EntityId id)
        {
            return _entries.ContainsKey(id);
        }

        /// <summary>Integridad 0..1 (0 si el id no está registrado).</summary>
        public float Integrity01Of(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) ? entry.Integrity01(_settings) : 0f;
        }

        /// <summary>Etapa actual (0 si el id no está registrado).</summary>
        public int StageOf(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) ? entry.Stage : 0;
        }

        public bool IsDestroyed(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) && entry.Destroyed;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            _entries.Clear();
        }

        private void OnRegistered(in DestructibleRegistered command)
        {
            if (command.Id.IsNone)
            {
                return;
            }

            float maxHealth = command.MaxHealth > 0f && !float.IsInfinity(command.MaxHealth)
                ? command.MaxHealth
                : _settings.DefaultMaxHealth;
            int stageCount = command.StageCount >= 2 ? command.StageCount : _settings.DefaultStageCount;
            _entries[command.Id] = new Entry(command.Material, maxHealth, stageCount, command.Position);
        }

        private void OnDamageRequested(in DamageRequested request)
        {
            if (!_entries.TryGetValue(request.Target, out Entry entry) || entry.Destroyed)
            {
                return;
            }

            if (!(request.Amount > 0f) || float.IsInfinity(request.Amount))
            {
                return;
            }

            if (request.TargetPosition != Vector3.zero)
            {
                entry.Position = request.TargetPosition;
            }

            float amount = request.Amount * _settings.MultiplierOf(request.Kind) * _settings.MultiplierOf(entry.Material);
            entry.Health = Mathf.Max(0f, entry.Health - amount);
            Evaluate(request.Target, entry, request.Point, request.Direction, request.Kind);
        }

        private void OnBurnProgressChanged(in BurnProgressChanged fact)
        {
            if (!_entries.TryGetValue(fact.Id, out Entry entry) || entry.Destroyed)
            {
                return;
            }

            if (!(fact.Burn01 > entry.BurnMax))
            {
                return;   // el quemado sólo suma: lo que ya se contó no se vuelve a restar
            }

            entry.BurnMax = Mathf.Min(1f, fact.Burn01);
            Evaluate(fact.Id, entry, entry.Position, Vector3.up, DamageKind.Fire);
        }

        private void Evaluate(EntityId id, Entry entry, Vector3 point, Vector3 direction, DamageKind cause)
        {
            float integrity = entry.Integrity01(_settings);
            if (!(integrity < entry.LastIntegrity))
            {
                return;   // nada bajó (daño nulo o quemado sin efecto)
            }

            entry.LastIntegrity = integrity;
            int stage = StageFor(integrity, entry.StageCount);
            bool stageChanged = stage > entry.Stage;   // nunca retrocede
            bool destroyed = stage >= entry.StageCount - 1;
            if (stageChanged)
            {
                entry.Stage = stage;
            }

            if (!stageChanged && !_settings.PublishOnEveryHit)
            {
                return;
            }

            if (destroyed)
            {
                entry.Destroyed = true;
                integrity = 0f;
                entry.LastIntegrity = 0f;
            }

            _domain.Publish(new DestructibleStageChanged(
                id, entry.Stage, entry.StageCount, integrity, entry.Material, point, direction, cause));

            if (destroyed)
            {
                _domain.Publish(new DestructibleDestroyed(id, entry.Material, entry.Position, cause));
            }
        }

        /// <summary>Etapa para una integridad con N etapas (umbrales parejos); la última etapa = destruido.</summary>
        private static int StageFor(float integrity01, int stageCount)
        {
            int last = stageCount - 1;
            float clamped = Mathf.Clamp01(integrity01);
            int stage = Mathf.FloorToInt((1f - clamped) * last + StageEpsilon);
            return Mathf.Clamp(stage, 0, last);
        }

        private sealed class Entry
        {
            public readonly SurfaceKind Material;
            public readonly float MaxHealth;
            public readonly int StageCount;
            public float Health;
            public float BurnMax;
            public float LastIntegrity = 1f;
            public int Stage;
            public bool Destroyed;
            public Vector3 Position;

            public Entry(SurfaceKind material, float maxHealth, int stageCount, Vector3 position)
            {
                Material = material;
                MaxHealth = maxHealth;
                StageCount = stageCount;
                Health = maxHealth;
                Position = position;
            }

            public float Integrity01(DestructibleSettings settings)
            {
                return Mathf.Clamp01(Health / MaxHealth - settings.BurnIntegrityLoss * BurnMax);
            }
        }
    }
}
