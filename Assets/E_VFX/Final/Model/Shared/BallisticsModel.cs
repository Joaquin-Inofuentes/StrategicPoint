// VFXFinal · WP-13B · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Cómo se resuelven los disparos.</summary>
    public enum BallisticsMode
    {
        /// <summary>Showcase: cada ShotFired se resuelve con un raycast del puerto y aplica daño.</summary>
        Hitscan = 0,

        /// <summary>Fase 2: los impactos llegan por BulletHit y el daño lo aplica el juego legacy.</summary>
        ExternalHits = 1,
    }

    /// <summary>Ajustes de <see cref="BallisticsModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct BallisticsSettings
    {
        [Tooltip("Hitscan (showcase, resuelve y daña) o ExternalHits (Fase 2, los impactos vienen de afuera y no daña).")]
        public BallisticsMode Mode;

        [Tooltip("Cada cuántos disparos sale una trazadora (1 = todos; el primero siempre lleva).")]
        public int TracerEvery;

        [Tooltip("Alcance máximo del raycast y largo de la trazadora cuando no toca nada (m).")]
        public float MaxDistance;

        [Tooltip("Velocidad de la trazadora (m/s) cuando el disparo trae velocidad 0.")]
        public float DefaultTracerSpeed;

        [Tooltip("Daño de un disparo que trae daño 0 (sólo Hitscan).")]
        public float DefaultDamage;

        public static BallisticsSettings CreateDefault()
        {
            return new BallisticsSettings
            {
                Mode = BallisticsMode.Hitscan,
                TracerEvery = 1,
                MaxDistance = 200f,
                DefaultTracerSpeed = 300f,
                DefaultDamage = 20f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public BallisticsSettings WithDefaults()
        {
            BallisticsSettings d = CreateDefault();
            BallisticsSettings s = this;
            if (s.TracerEvery <= 0) s.TracerEvery = d.TracerEvery;
            if (!(s.MaxDistance > 0f)) s.MaxDistance = d.MaxDistance;
            if (!(s.DefaultTracerSpeed > 0f)) s.DefaultTracerSpeed = d.DefaultTracerSpeed;
            if (!(s.DefaultDamage > 0f)) s.DefaultDamage = d.DefaultDamage;
            return s;
        }
    }

    /// <summary>
    /// Disparos. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Hitscan: <see cref="ShotFired"/> se resuelve con <see cref="ISpatialQuery.Raycast"/> (dirección
    /// normalizada, alcance <c>MaxDistance</c>). Si toca: <see cref="BulletImpactResolved"/> y, si tocó una entidad,
    /// <see cref="DamageRequested"/> (tipo Bullet, instigador = tirador). <see cref="BulletHit"/> se ignora (no hay
    /// doble impacto).</item>
    /// <item>ExternalHits: <see cref="BulletHit"/> -> <see cref="BulletImpactResolved"/> sin daño; ShotFired sólo da
    /// la trazadora (fin = lo que toque el raycast, o el alcance).</item>
    /// <item>Trazadora (<see cref="TracerSpawned"/>) en el disparo 1, 1 + N, 1 + 2N... con N = <c>TracerEvery</c>,
    /// en los dos modos; sale antes que el impacto.</item>
    /// <item>Un disparo con dirección nula se descarta.</item>
    /// </list>
    /// </summary>
    public sealed class BallisticsModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly ISpatialQuery _spatial;
        private readonly BallisticsSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private int _shots;
        private bool _disposed;

        public BallisticsModel(IDomainBus domain, ISpatialQuery spatial, BallisticsSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _spatial = spatial ?? throw new ArgumentNullException(nameof(spatial));
            _settings = settings.WithDefaults();
            _subscriptions.Add(_domain.Subscribe<ShotFired>(OnShotFired));
            _subscriptions.Add(_domain.Subscribe<BulletHit>(OnBulletHit));
        }

        public BallisticsSettings Settings => _settings;

        /// <summary>Disparos procesados (los de dirección nula no cuentan).</summary>
        public int ShotCount => _shots;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
        }

        private void OnShotFired(in ShotFired shot)
        {
            if (shot.Direction.sqrMagnitude < 1e-10f)
            {
                return;
            }

            Vector3 direction = shot.Direction.normalized;
            bool tracer = _shots % _settings.TracerEvery == 0;
            _shots++;

            RayHit hit = _spatial.Raycast(shot.Origin, direction, _settings.MaxDistance);
            if (tracer)
            {
                Vector3 end = hit.HasHit ? hit.Point : shot.Origin + direction * _settings.MaxDistance;
                float speed = shot.Speed > 0f ? shot.Speed : _settings.DefaultTracerSpeed;
                _domain.Publish(new TracerSpawned(shot.Origin, end, speed));
            }

            if (_settings.Mode != BallisticsMode.Hitscan || !hit.HasHit)
            {
                return;
            }

            _domain.Publish(new BulletImpactResolved(hit.Point, hit.Normal, hit.Surface, hit.Target, direction));
            if (!hit.Target.IsNone)
            {
                float damage = shot.Damage > 0f ? shot.Damage : _settings.DefaultDamage;
                _domain.Publish(new DamageRequested(hit.Target, damage, DamageKind.Bullet, hit.Point, direction, hit.Point,
                    shot.Shooter));
            }
        }

        private void OnBulletHit(in BulletHit hit)
        {
            if (_settings.Mode != BallisticsMode.ExternalHits)
            {
                return;
            }

            _domain.Publish(new BulletImpactResolved(hit.Point, hit.Normal, hit.Surface, hit.Target, hit.Direction));
        }
    }
}
