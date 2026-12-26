// VFXFinal · A6 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes del controller de la salpicadura de sangre (PS-04). Lo serializa el instalador; para valores iniciales
    /// usar <see cref="CreateDefault"/> (un struct en cero no es una configuración válida: se corrige al construir).
    /// </summary>
    [Serializable]
    public struct Ps04_SalpicaduraSangreControllerSettings
    {
        [Tooltip("Daño que equivale a cantidad 1 en el cue: cantidad = saturate(daño / MaxDamage).")]
        [Min(0.01f)]
        public float MaxDamage;

        [Tooltip("Cantidad del cue para un impacto de bala en carne sin entidad (BulletImpactResolved con Flesh).")]
        [Range(0f, 1f)]
        public float FleshImpactAmount01;

        [Tooltip("Cantidad mínima de un cue de daño (un rasguño también salpica algo).")]
        [Range(0f, 1f)]
        public float MinAmount01;

        public static Ps04_SalpicaduraSangreControllerSettings CreateDefault()
        {
            return new Ps04_SalpicaduraSangreControllerSettings
            {
                MaxDamage = 60f,
                FleshImpactAmount01 = 0.5f,
                MinAmount01 = 0.1f,
            };
        }

        /// <summary>Copia con los valores inválidos (0, negativos, NaN) reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Ps04_SalpicaduraSangreControllerSettings Resolved()
        {
            Ps04_SalpicaduraSangreControllerSettings d = CreateDefault();
            Ps04_SalpicaduraSangreControllerSettings s = this;
            if (!(s.MaxDamage > 0f) || float.IsInfinity(s.MaxDamage)) s.MaxDamage = d.MaxDamage;
            if (!(s.FleshImpactAmount01 > 0f)) s.FleshImpactAmount01 = d.FleshImpactAmount01;
            if (!(s.MinAmount01 >= 0f)) s.MinAmount01 = d.MinAmount01;
            s.FleshImpactAmount01 = Mathf.Clamp01(s.FleshImpactAmount01);
            s.MinAmount01 = Mathf.Clamp01(s.MinAmount01);
            return s;
        }
    }

    /// <summary>
    /// Controller de la salpicadura de sangre (PS-04, efecto 19). Traduce hechos del dominio a <see cref="BloodSplatterCue"/>:
    /// <list type="bullet">
    /// <item><see cref="DamageApplied"/> sobre Player, Soldier o Enemy con daño de bala, explosión o golpe -> cue en el punto
    /// del golpe, con la dirección del golpe y cantidad = max(MinAmount01, saturate(daño / MaxDamage)).</item>
    /// <item><see cref="BulletImpactResolved"/> con superficie Flesh y sin entidad -> cue con <c>FleshImpactAmount01</c> (con
    /// entidad no: ese golpe ya llega como DamageApplied, no se duplica).</item>
    /// </list>
    /// Cada golpe es un evento discreto: se publica siempre (la regla de "cambio menor que 0,01" es para cues continuos).
    /// </summary>
    public sealed class Ps04_SalpicaduraSangreController : ControllerBase
    {
        private readonly Ps04_SalpicaduraSangreControllerSettings _settings;

        public Ps04_SalpicaduraSangreController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Ps04_SalpicaduraSangreControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<DamageApplied>(OnDamageApplied);
            On<BulletImpactResolved>(OnBulletImpact);
        }

        /// <summary>Ajustes efectivos (ya corregidos).</summary>
        public Ps04_SalpicaduraSangreControllerSettings Settings => _settings;

        /// <summary>Cuántos cues publicó (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>true para los tipos de entidad que sangran.</summary>
        public static bool Bleeds(EntityKind kind)
        {
            return kind == EntityKind.Player || kind == EntityKind.Soldier || kind == EntityKind.Enemy;
        }

        /// <summary>true para los tipos de daño que salpican (fuego y caída no).</summary>
        public static bool Splashes(DamageKind kind)
        {
            return kind == DamageKind.Bullet || kind == DamageKind.Explosion || kind == DamageKind.Melee;
        }

        /// <summary>Cantidad del cue para un daño efectivo.</summary>
        public static float AmountFor(float damage, in Ps04_SalpicaduraSangreControllerSettings settings)
        {
            float max = settings.MaxDamage > 0f ? settings.MaxDamage : 60f;
            float amount = damage / max;
            amount = amount > 0f ? (amount < 1f ? amount : 1f) : 0f;
            return amount > settings.MinAmount01 ? amount : settings.MinAmount01;
        }

        private void OnDamageApplied(in DamageApplied fact)
        {
            if (!Bleeds(fact.TargetKind) || !Splashes(fact.Kind) || !(fact.Amount > 0f))
            {
                return;
            }

            Publish(fact.Point, fact.Direction, AmountFor(fact.Amount, in _settings));
        }

        private void OnBulletImpact(in BulletImpactResolved fact)
        {
            if (fact.Surface != SurfaceKind.Flesh || !fact.Target.IsNone)
            {
                return;
            }

            Publish(fact.Point, fact.Direction, _settings.FleshImpactAmount01);
        }

        private void Publish(Vector3 point, Vector3 direction, float amount01)
        {
            var cue = new BloodSplatterCue(point, Normalized(direction), amount01);
            PublishedCount++;
            Cues.Publish(in cue);
        }

        private static Vector3 Normalized(Vector3 direction)
        {
            float sq = direction.sqrMagnitude;
            if (sq < 1e-10f || float.IsNaN(sq) || float.IsInfinity(sq))
            {
                return new Vector3(0f, 0f, 1f);
            }

            return direction / Mathf.Sqrt(sq);
        }
    }
}
