// VFXFinal · A2 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de <see cref="ShOp04_SangreEscurridaController"/>. Para valores iniciales usar <see cref="CreateDefault"/>
    /// (un struct en cero no es una configuración válida: los ceros se reemplazan por los valores por defecto).
    /// </summary>
    [Serializable]
    public struct ShOp04_SangreEscurridaControllerSettings
    {
        public const float DefaultRayDistance = 4f;
        public const float DefaultReferenceDamage = 50f;
        public const float DefaultMinAmount01 = 0.35f;
        public const float DefaultSurfaceAmountScale = 0.85f;
        public const float DefaultSkipDistance = 0.02f;

        [Tooltip("Largo (m) del rayo que busca, detrás de la víctima, una superficie donde salpica la sangre.")]
        [Min(0.1f)]
        public float RayDistance;

        [Tooltip("Daño que equivale a cantidad 1 en el BloodDripCue.")]
        [Min(1f)]
        public float ReferenceDamage;

        [Tooltip("Cantidad mínima (0..1) de un golpe que sangra: un roce igual deja una mancha visible.")]
        [Range(0f, 1f)]
        public float MinAmount01;

        [Tooltip("Multiplicador de la cantidad para la superficie de atrás (llega menos sangre que a la herida).")]
        [Range(0f, 1f)]
        public float SurfaceAmountScale;

        [Tooltip("Cuánto (m) se adelanta el rayo al salir de la víctima para no volver a tocarla.")]
        [Min(0.001f)]
        public float SkipDistance;

        /// <summary>Rayo de 4 m, daño de referencia 50, cantidad mínima 0,35, superficie al 85 %, salto de 2 cm.</summary>
        public static ShOp04_SangreEscurridaControllerSettings CreateDefault()
        {
            return new ShOp04_SangreEscurridaControllerSettings
            {
                RayDistance = DefaultRayDistance,
                ReferenceDamage = DefaultReferenceDamage,
                MinAmount01 = DefaultMinAmount01,
                SurfaceAmountScale = DefaultSurfaceAmountScale,
                SkipDistance = DefaultSkipDistance,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public ShOp04_SangreEscurridaControllerSettings Resolved()
        {
            ShOp04_SangreEscurridaControllerSettings result = this;
            if (!(result.RayDistance > 0f) || float.IsInfinity(result.RayDistance)) { result.RayDistance = DefaultRayDistance; }
            if (!(result.ReferenceDamage > 0f) || float.IsInfinity(result.ReferenceDamage)) { result.ReferenceDamage = DefaultReferenceDamage; }
            if (!(result.MinAmount01 > 0f)) { result.MinAmount01 = DefaultMinAmount01; }
            if (!(result.SurfaceAmountScale > 0f)) { result.SurfaceAmountScale = DefaultSurfaceAmountScale; }
            if (!(result.SkipDistance > 0f)) { result.SkipDistance = DefaultSkipDistance; }
            result.MinAmount01 = Mathf.Clamp01(result.MinAmount01);
            result.SurfaceAmountScale = Mathf.Clamp01(result.SurfaceAmountScale);
            return result;
        }
    }

    /// <summary>
    /// SH-OP-04, sangre escurrida (ficha 4). Traduce <see cref="DamageApplied"/> de bala o explosión sobre un cuerpo
    /// (Player, Soldier, Enemy o Ally) en <see cref="BloodDripCue"/>:
    /// <list type="bullet">
    /// <item>uno para la víctima, en el punto del golpe, con la normal mirando al tirador;</item>
    /// <item>y, si un rayo desde el punto en la dirección del golpe (<c>RayDistance</c>) toca otra entidad detrás,
    /// otro para esa superficie (la pared que queda manchada). El rayo saltea a la propia víctima.</item>
    /// </list>
    /// Cantidad = clamp(daño / ReferenceDamage, MinAmount01, 1). No guarda estado de juego.
    /// </summary>
    public sealed class ShOp04_SangreEscurridaController : ControllerBase
    {
        /// <summary>Veces que el rayo puede saltear a la víctima (entrar y salir de su esfera).</summary>
        public const int MaxSkips = 3;

        private readonly ISpatialQuery _spatial;
        private readonly ShOp04_SangreEscurridaControllerSettings _settings;

        /// <param name="spatial">Puerto de consultas espaciales; null = sólo la víctima sangra (sin superficie de atrás).</param>
        public ShOp04_SangreEscurridaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            ISpatialQuery spatial, ShOp04_SangreEscurridaControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _spatial = spatial;
            _settings = settings.Resolved();
            On<DamageApplied>(OnDamageApplied);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShOp04_SangreEscurridaControllerSettings Settings => _settings;

        /// <summary>true si el tipo de entidad sangra.</summary>
        public static bool Bleeds(EntityKind kind)
        {
            return kind == EntityKind.Player || kind == EntityKind.Soldier || kind == EntityKind.Enemy || kind == EntityKind.Ally;
        }

        /// <summary>true si el tipo de daño hace sangrar (bala o explosión, ficha 4).</summary>
        public static bool Causes(DamageKind kind)
        {
            return kind == DamageKind.Bullet || kind == DamageKind.Explosion;
        }

        /// <summary>Cantidad 0..1 del cue para un daño efectivo.</summary>
        public float AmountFor(float damage)
        {
            return Mathf.Clamp(damage / _settings.ReferenceDamage, _settings.MinAmount01, 1f);
        }

        private void OnDamageApplied(in DamageApplied fact)
        {
            if (fact.Target.IsNone || !Bleeds(fact.TargetKind) || !Causes(fact.Kind) || !(fact.Amount > 0f))
            {
                return;
            }

            float amount = AmountFor(fact.Amount);
            Vector3 direction = fact.Direction;
            bool hasDirection = direction.sqrMagnitude > 1e-8f;
            Vector3 dir = hasDirection ? direction.normalized : Vector3.zero;
            Vector3 woundNormal = hasDirection ? -dir : Vector3.up;

            Cues.Publish(new BloodDripCue(fact.Target, fact.Point, woundNormal, amount));

            if (!hasDirection || _spatial == null)
            {
                return;
            }

            RayHit behind = FindBehind(fact.Point, dir, fact.Target);
            if (behind.HasHit && !behind.Target.IsNone && behind.Target != fact.Target)
            {
                Cues.Publish(new BloodDripCue(behind.Target, behind.Point, behind.Normal, amount * _settings.SurfaceAmountScale));
            }
        }

        /// <summary>Primer contacto detrás de la víctima (saltea la esfera de la propia víctima); default si no hay.</summary>
        private RayHit FindBehind(Vector3 origin, Vector3 dir, EntityId victim)
        {
            float remaining = _settings.RayDistance;
            Vector3 from = origin;
            for (int i = 0; i <= MaxSkips && remaining > 0f; i++)
            {
                RayHit hit = _spatial.Raycast(from, dir, remaining);
                if (!hit.HasHit)
                {
                    return default;
                }

                if (hit.Target != victim || victim.IsNone)
                {
                    return hit;
                }

                float advance = hit.Distance + _settings.SkipDistance;
                from = hit.Point + dir * _settings.SkipDistance;
                remaining -= advance;
            }

            return default;
        }
    }
}
