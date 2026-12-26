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
    /// <summary>Ajustes del controller del vidrio roto (SH-TR-02). Valores iniciales con <see cref="CreateDefault"/>.</summary>
    [Serializable]
    public struct ShTr02_VidrioRotoControllerSettings
    {
        [Tooltip("Cuánto sube la fractura con cada bala que pega en el vidrio sin cambiar su integridad (BulletImpactResolved).")]
        [Range(0f, 0.5f)]
        public float BulletCrackStep;

        [Tooltip("Tope de la fractura que pueden dejar sólo las balas (sin que el modelo diga que se rompió).")]
        [Range(0f, 1f)]
        public float BulletCrackMax;

        [Tooltip("Cambio mínimo de fractura para volver a publicar el cue (regla 0,01 del anexo B).")]
        [Range(0f, 0.2f)]
        public float MinChange;

        public static ShTr02_VidrioRotoControllerSettings CreateDefault()
        {
            return new ShTr02_VidrioRotoControllerSettings
            {
                BulletCrackStep = 0.08f,
                BulletCrackMax = 0.9f,
                MinChange = 0.01f,
            };
        }

        /// <summary>Copia con los valores fuera de rango (0, negativos, NaN) reemplazados por los de por defecto.</summary>
        public ShTr02_VidrioRotoControllerSettings Resolved()
        {
            ShTr02_VidrioRotoControllerSettings defaults = CreateDefault();
            ShTr02_VidrioRotoControllerSettings result = this;
            if (!(result.BulletCrackStep > 0f)) { result.BulletCrackStep = defaults.BulletCrackStep; }
            if (!(result.BulletCrackMax > 0f) || result.BulletCrackMax > 1f) { result.BulletCrackMax = defaults.BulletCrackMax; }
            if (!(result.MinChange > 0f)) { result.MinChange = defaults.MinChange; }
            return result;
        }
    }

    /// <summary>
    /// SH-TR-02: traduce el daño de un vidrio en <see cref="GlassCrackCue"/>.
    /// <list type="bullet">
    /// <item><see cref="DestructibleStageChanged"/> con material Glass: fractura = 1 - integridad; en la última etapa
    /// (destruido) el cue lleva <c>Shatter = true</c> y fractura 1.</item>
    /// <item><see cref="BulletImpactResolved"/> sobre vidrio: sube la fractura un poco (sin estallar), para que una bala que
    /// no baja etapa igual se vea.</item>
    /// <item>La fractura nunca baja; no republica cambios menores a <c>MinChange</c>; después de estallar ignora todo de ese
    /// vidrio.</item>
    /// </list>
    /// Estado de presentación: la última fractura enviada por vidrio (no es estado de juego).
    /// </summary>
    public sealed class ShTr02_VidrioRotoController : ControllerBase
    {
        private readonly ShTr02_VidrioRotoControllerSettings _settings;
        private readonly Dictionary<EntityId, float> _lastCrack = new Dictionary<EntityId, float>();
        private readonly HashSet<EntityId> _shattered = new HashSet<EntityId>();

        public ShTr02_VidrioRotoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            ShTr02_VidrioRotoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<DestructibleStageChanged>(OnStageChanged);
            On<BulletImpactResolved>(OnBulletImpact);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShTr02_VidrioRotoControllerSettings Settings => _settings;

        /// <summary>Última fractura publicada para ese vidrio (0 si nunca se publicó).</summary>
        public float LastCrackOf(EntityId id)
        {
            return _lastCrack.TryGetValue(id, out float value) ? value : 0f;
        }

        private void OnStageChanged(in DestructibleStageChanged fact)
        {
            if (fact.Material != SurfaceKind.Glass || fact.Id.IsNone || _shattered.Contains(fact.Id))
            {
                return;
            }

            bool shatter = fact.StageCount > 1 && fact.Stage >= fact.StageCount - 1;
            float crack = shatter ? 1f : Mathf.Clamp01(1f - fact.Integrity01);
            Emit(fact.Id, fact.Point, crack, shatter, fact.Direction);
        }

        private void OnBulletImpact(in BulletImpactResolved fact)
        {
            if (fact.Surface != SurfaceKind.Glass || fact.Target.IsNone || _shattered.Contains(fact.Target))
            {
                return;
            }

            float last = LastCrackOf(fact.Target);
            if (last >= _settings.BulletCrackMax)
            {
                return;
            }

            float crack = Mathf.Min(_settings.BulletCrackMax, last + _settings.BulletCrackStep);
            Emit(fact.Target, fact.Point, crack, false, fact.Direction);
        }

        private void Emit(EntityId id, Vector3 point, float crack, bool shatter, Vector3 direction)
        {
            float last = LastCrackOf(id);
            crack = Mathf.Max(crack, last);   // la fractura nunca retrocede
            if (!shatter && crack - last < _settings.MinChange)
            {
                return;
            }

            _lastCrack[id] = crack;
            if (shatter)
            {
                _shattered.Add(id);
            }

            Vector3 dir = direction.sqrMagnitude > 1e-8f ? direction.normalized : Vector3.forward;
            Cues.Publish(new GlassCrackCue(id, point, crack, shatter, dir));
        }
    }
}
