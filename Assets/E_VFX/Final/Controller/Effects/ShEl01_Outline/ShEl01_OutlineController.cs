// VFXFinal · A8 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>Ajustes de presentación de <see cref="ShEl01_OutlineController"/> (los serializa el instalador).</summary>
    [Serializable]
    public struct ShEl01_OutlineControllerSettings
    {
        /// <summary>Cambio mínimo del realce (0..1) para volver a publicar un estado igual en lo demás.</summary>
        public float MinBoostStep;

        /// <summary>Paso mínimo del contrato (anexo B, 6): 0,01.</summary>
        public static ShEl01_OutlineControllerSettings CreateDefault()
        {
            return new ShEl01_OutlineControllerSettings { MinBoostStep = 0.01f };
        }
    }

    /// <summary>
    /// SH-EL-01: traduce <see cref="OutlineStateChanged"/> (OutlineModel) en <see cref="OutlineStateCue"/>. No decide
    /// qué se dibuja (eso es del presupuesto de la vista); sólo evita repetir un cue idéntico para la misma entidad
    /// (mismo habilitado y categoría, realce con cambio menor a <see cref="ShEl01_OutlineControllerSettings.MinBoostStep"/>).
    /// </summary>
    public sealed class ShEl01_OutlineController : ControllerBase
    {
        private readonly ShEl01_OutlineControllerSettings _settings;
        private readonly Dictionary<EntityId, OutlineStateCue> _last = new Dictionary<EntityId, OutlineStateCue>();

        public ShEl01_OutlineController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, ShEl01_OutlineControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings;
            if (!(_settings.MinBoostStep >= 0f))
            {
                _settings.MinBoostStep = ShEl01_OutlineControllerSettings.CreateDefault().MinBoostStep;
            }

            On<OutlineStateChanged>(OnStateChanged);
        }

        /// <summary>Cues publicados desde que se creó (para tests).</summary>
        public int PublishedCount { get; private set; }

        private void OnStateChanged(in OutlineStateChanged fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            float boost = fact.Enabled ? Clamp01(fact.Boost01) : 0f;
            var cue = new OutlineStateCue(fact.Id, fact.Category, fact.Enabled, boost);
            if (_last.TryGetValue(fact.Id, out OutlineStateCue previous)
                && previous.Enabled == cue.Enabled
                && previous.Category == cue.Category
                && Math.Abs(previous.Boost01 - cue.Boost01) < _settings.MinBoostStep)
            {
                return;
            }

            _last[fact.Id] = cue;
            PublishedCount++;
            Cues.Publish(in cue);
        }

        protected override void OnDispose()
        {
            _last.Clear();
        }

        private static float Clamp01(float value)
        {
            if (!(value > 0f))
            {
                return 0f;
            }

            return value > 1f ? 1f : value;
        }
    }
}
