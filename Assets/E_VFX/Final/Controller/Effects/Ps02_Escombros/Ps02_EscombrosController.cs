// VFXFinal · A4 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>Ajustes del controller de escombros (PS-02). Valores iniciales con <see cref="CreateDefault"/>.</summary>
    [Serializable]
    public struct Ps02_EscombrosControllerSettings
    {
        [Tooltip("Cantidad (0..1) de un salto de una sola etapa; más etapas juntas suman hasta 1.")]
        [Range(0f, 1f)]
        public float StageMinAmount;

        [Tooltip("Cantidad de un golpe que no cambia de etapa (sólo llega con PublishOnEveryHit). 0 = no emite.")]
        [Range(0f, 1f)]
        public float HitAmount;

        [Tooltip("Cantidad de la ráfaga grande al destruirse.")]
        [Range(0f, 1f)]
        public float DestroyedAmount;

        [Tooltip("Cuánto se inclina hacia arriba la dirección de los escombros (0 = rebotan contra el golpe; 1 o más = salen hacia arriba).")]
        [Min(0f)]
        public float UpBias;

        public static Ps02_EscombrosControllerSettings CreateDefault()
        {
            return new Ps02_EscombrosControllerSettings
            {
                StageMinAmount = 0.45f,
                HitAmount = 0.15f,
                DestroyedAmount = 1f,
                UpBias = 0.9f,
            };
        }

        /// <summary>Copia con los ceros (o NaN) de cantidades reemplazados por los valores por defecto; HitAmount 0 es válido.</summary>
        public Ps02_EscombrosControllerSettings Resolved()
        {
            Ps02_EscombrosControllerSettings defaults = CreateDefault();
            Ps02_EscombrosControllerSettings result = this;
            if (!(result.StageMinAmount > 0f)) { result.StageMinAmount = defaults.StageMinAmount; }
            if (!(result.DestroyedAmount > 0f)) { result.DestroyedAmount = defaults.DestroyedAmount; }
            if (!(result.HitAmount >= 0f)) { result.HitAmount = defaults.HitAmount; }
            if (!(result.UpBias >= 0f)) { result.UpBias = defaults.UpBias; }
            return result;
        }
    }

    /// <summary>
    /// PS-02: escombros por material.
    /// <list type="bullet">
    /// <item><see cref="DestructibleStageChanged"/> (salvo la última etapa) → <see cref="DebrisBurstCue"/> en el punto del golpe,
    /// con cantidad según el salto de etapa (un golpe sin salto, con <c>HitAmount</c>); caliente si la causa es explosión
    /// o fuego.</item>
    /// <item><see cref="DestructibleDestroyed"/> → ráfaga grande (<c>DestroyedAmount</c>) en la posición del destruible. La
    /// última etapa no emite aparte, para no duplicar la ráfaga.</item>
    /// <item>Dirección: contra el golpe e inclinada hacia arriba (<c>UpBias</c>).</item>
    /// </list>
    /// Estado de presentación: la última etapa vista por entidad.
    /// </summary>
    public sealed class Ps02_EscombrosController : ControllerBase
    {
        private readonly Ps02_EscombrosControllerSettings _settings;
        private readonly Dictionary<EntityId, int> _lastStage = new Dictionary<EntityId, int>();

        public Ps02_EscombrosController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Ps02_EscombrosControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<DestructibleStageChanged>(OnStageChanged);
            On<DestructibleDestroyed>(OnDestroyed);
        }

        public Ps02_EscombrosControllerSettings Settings => _settings;

        /// <summary>Cantidad para un salto de <paramref name="delta"/> etapas con <paramref name="stageCount"/> etapas en total.</summary>
        public static float AmountForStageDelta(int delta, int stageCount, float stageMinAmount, float hitAmount)
        {
            if (delta <= 0)
            {
                return Mathf.Clamp01(hitAmount);
            }

            int span = Mathf.Max(1, stageCount - 1);
            float extra = (delta - 1) / (float)span;
            return Mathf.Clamp01(stageMinAmount + extra * (1f - stageMinAmount));
        }

        /// <summary>Dirección de salida: contra el golpe, más arriba; arriba si no hay golpe.</summary>
        public static Vector3 DebrisDirection(Vector3 hitDirection, float upBias)
        {
            Vector3 against = hitDirection.sqrMagnitude > 1e-8f ? -hitDirection.normalized : Vector3.zero;
            Vector3 dir = against + Vector3.up * Mathf.Max(0f, upBias);
            return dir.sqrMagnitude > 1e-8f ? dir.normalized : Vector3.up;
        }

        public static bool IsHot(DamageKind cause)
        {
            return cause == DamageKind.Explosion || cause == DamageKind.Fire;
        }

        private void OnStageChanged(in DestructibleStageChanged fact)
        {
            int last = _lastStage.TryGetValue(fact.Id, out int seen) ? seen : 0;
            int delta = fact.Stage - last;
            if (fact.Stage > last)
            {
                _lastStage[fact.Id] = fact.Stage;
            }

            if (fact.StageCount > 1 && fact.Stage >= fact.StageCount - 1)
            {
                return;   // la ráfaga grande la da DestructibleDestroyed
            }

            float amount = AmountForStageDelta(delta, fact.StageCount, _settings.StageMinAmount, _settings.HitAmount);
            if (amount <= 0f)
            {
                return;
            }

            Cues.Publish(new DebrisBurstCue(fact.Point, DebrisDirection(fact.Direction, _settings.UpBias), fact.Material, amount, IsHot(fact.Cause)));
        }

        private void OnDestroyed(in DestructibleDestroyed fact)
        {
            _lastStage.Remove(fact.Id);
            Cues.Publish(new DebrisBurstCue(fact.Position, Vector3.up, fact.Material, Mathf.Clamp01(_settings.DestroyedAmount), IsHot(fact.Cause)));
        }
    }
}
