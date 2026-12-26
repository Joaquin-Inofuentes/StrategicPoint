// VFXFinal · WP-13B · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Ajustes de <see cref="ExplosionModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct ExplosionSettings
    {
        [Tooltip("Daño en el centro de un proyectil de bombardeo con potencia 1.")]
        public float ShellDamage;

        [Tooltip("Daño en el centro de una granada de fragmentación con potencia 1.")]
        public float GrenadeDamage;

        [Tooltip("Daño en el centro de una granada incendiaria con potencia 1 (el resto lo hace el fuego).")]
        public float IncendiaryDamage;

        [Tooltip("Daño en el centro de un barril con potencia 1.")]
        public float BarrelDamage;

        [Tooltip("Exponente de la caída: daño = máximo · potencia · (1 - d/R)^Falloff (1 = lineal).")]
        public float FalloffPower;

        [Tooltip("Daño mínimo que se llega a pedir; por debajo, se descarta.")]
        public float MinDamage;

        [Tooltip("Radio del daño como múltiplo del radio de la explosión.")]
        public float DamageRadiusFactor;

        [Tooltip("Radio del encendido por zona de las incendiarias como múltiplo del radio de la explosión.")]
        public float IgniteRadiusFactor;

        [Tooltip("Intensidad del encendido de las incendiarias (se compara con el umbral de cada inflamable).")]
        [Range(0f, 1f)]
        public float IncendiaryIgniteIntensity01;

        public static ExplosionSettings CreateDefault()
        {
            return new ExplosionSettings
            {
                ShellDamage = 100f,
                GrenadeDamage = 60f,
                IncendiaryDamage = 25f,
                BarrelDamage = 80f,
                FalloffPower = 1f,
                MinDamage = 0.5f,
                DamageRadiusFactor = 1f,
                IgniteRadiusFactor = 1f,
                IncendiaryIgniteIntensity01 = 1f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public ExplosionSettings WithDefaults()
        {
            ExplosionSettings d = CreateDefault();
            ExplosionSettings s = this;
            if (!(s.ShellDamage > 0f)) s.ShellDamage = d.ShellDamage;
            if (!(s.GrenadeDamage > 0f)) s.GrenadeDamage = d.GrenadeDamage;
            if (!(s.IncendiaryDamage > 0f)) s.IncendiaryDamage = d.IncendiaryDamage;
            if (!(s.BarrelDamage > 0f)) s.BarrelDamage = d.BarrelDamage;
            if (!(s.FalloffPower > 0f)) s.FalloffPower = d.FalloffPower;
            if (!(s.MinDamage > 0f)) s.MinDamage = d.MinDamage;
            if (!(s.DamageRadiusFactor > 0f)) s.DamageRadiusFactor = d.DamageRadiusFactor;
            if (!(s.IgniteRadiusFactor > 0f)) s.IgniteRadiusFactor = d.IgniteRadiusFactor;
            if (!(s.IncendiaryIgniteIntensity01 > 0f)) s.IncendiaryIgniteIntensity01 = d.IncendiaryIgniteIntensity01;
            s.IncendiaryIgniteIntensity01 = Mathf.Clamp01(s.IncendiaryIgniteIntensity01);
            return s;
        }

        /// <summary>Daño máximo (en el centro, potencia 1) de un tipo de explosión.</summary>
        public float DamageOf(ExplosionKind kind)
        {
            switch (kind)
            {
                case ExplosionKind.Grenade: return GrenadeDamage;
                case ExplosionKind.Incendiary: return IncendiaryDamage;
                case ExplosionKind.Barrel: return BarrelDamage;
                default: return ShellDamage;
            }
        }
    }

    /// <summary>
    /// Efecto de las explosiones sobre el mundo. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Por cada <see cref="ExplosionOccurred"/>, consulta <see cref="ISpatialQuery.OverlapSphere"/> con el radio
    /// de la explosión y pide <see cref="DamageRequested"/> (tipo Explosion) a cada entidad:
    /// <c>daño = DamageOf(tipo) · potencia · (1 - d/R)^FalloffPower</c>, con dirección desde el centro hacia la
    /// entidad. Descarta los daños menores a <c>MinDamage</c>.</item>
    /// <item>Las incendiarias, además, piden <see cref="IgniteRequested"/> por zona (Target None, Point = centro,
    /// Radius = radio · IgniteRadiusFactor).</item>
    /// </list>
    /// </summary>
    public sealed class ExplosionModel : IDisposable
    {
        private const int HitBufferSize = 64;

        private readonly IDomainBus _domain;
        private readonly ISpatialQuery _spatial;
        private readonly ExplosionSettings _settings;
        private readonly ISubscription _subscription;
        private readonly SpatialHit[] _hits = new SpatialHit[HitBufferSize];
        private bool _disposed;

        public ExplosionModel(IDomainBus domain, ISpatialQuery spatial, ExplosionSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _spatial = spatial ?? throw new ArgumentNullException(nameof(spatial));
            _settings = settings.WithDefaults();
            _subscription = _domain.Subscribe<ExplosionOccurred>(OnExplosion);
        }

        public ExplosionSettings Settings => _settings;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscription.Dispose();
        }

        private void OnExplosion(in ExplosionOccurred explosion)
        {
            float radius = explosion.Radius * _settings.DamageRadiusFactor;
            float power = Mathf.Clamp01(explosion.Power01);
            if (radius > 0f && power > 0f)
            {
                float maximum = _settings.DamageOf(explosion.Kind) * power;
                int found = _spatial.OverlapSphere(explosion.Position, radius, _hits);
                for (int i = 0; i < found; i++)
                {
                    SpatialHit hit = _hits[i];
                    if (hit.Id.IsNone)
                    {
                        continue;
                    }

                    // La distancia la informa el puerto (distancia al centro de la consulta).
                    float distance = hit.Distance > 0f ? hit.Distance : 0f;
                    float falloff = Mathf.Pow(Mathf.Clamp01(1f - distance / radius), _settings.FalloffPower);
                    float amount = maximum * falloff;
                    if (amount < _settings.MinDamage)
                    {
                        continue;
                    }

                    Vector3 offset = hit.Position - explosion.Position;
                    Vector3 direction = offset.sqrMagnitude > 1e-8f ? offset.normalized : Vector3.up;
                    _domain.Publish(new DamageRequested(hit.Id, amount, DamageKind.Explosion, hit.Position, direction,
                        hit.Position, EntityId.None));
                }
            }

            if (explosion.Kind == ExplosionKind.Incendiary)
            {
                _domain.Publish(new IgniteRequested(EntityId.None, explosion.Position,
                    explosion.Radius * _settings.IgniteRadiusFactor, _settings.IncendiaryIgniteIntensity01));
            }
        }
    }
}
