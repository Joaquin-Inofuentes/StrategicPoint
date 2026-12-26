// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Pasa la vida de un <c>ObstacleMarker</c> (<c>CurrentHealth</c>, <c>MaxHealth</c>, <c>IsCollapsed</c>) a la etapa de
    /// daño que lleva <c>DestructibleObserved</c>, y recuerda la última etapa de cada objeto para saber si cambió.
    /// Con N etapas: derrumbado = N - 1; si no, la integridad se reparte en las N - 1 primeras. Sin escena.
    /// </summary>
    public sealed class DamageStageMapper
    {
        /// <summary>Integridad que se informa en la marca del primer golpe (SH-OP-01).</summary>
        public const float FirstHitIntegrity = 0.66f;

        private readonly int _stageCount;
        private readonly HashSet<EntityId> _marked = new HashSet<EntityId>();
        private readonly Dictionary<EntityId, int> _last = new Dictionary<EntityId, int>();

        public DamageStageMapper(int stageCount = 3)
        {
            if (stageCount < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(stageCount), "Hacen falta al menos 2 etapas (entero y derrumbado).");
            }

            _stageCount = stageCount;
        }

        public int StageCount => _stageCount;

        /// <summary>Objetos que se recuerdan.</summary>
        public int TrackedCount => _last.Count;

        /// <summary>Etapa sin recordar nada (Changed = false).</summary>
        public DamageStage Map(int currentHealth, int maxHealth, bool collapsed)
        {
            float integrity = maxHealth > 0 ? Mathf.Clamp01((float)currentHealth / maxHealth) : (collapsed ? 0f : 1f);
            if (collapsed)
            {
                return new DamageStage(_stageCount - 1, _stageCount, 0f, true, false);
            }

            int stage = Mathf.Clamp(Mathf.FloorToInt((1f - integrity) * (_stageCount - 1)), 0, _stageCount - 2);
            return new DamageStage(stage, _stageCount, integrity, false, false);
        }

        /// <summary>Etapa de un objeto, con Changed = true si es distinta de la última (o la primera, si no es 0).</summary>
        public DamageStage Update(EntityId id, int currentHealth, int maxHealth, bool collapsed, bool struck = false)
        {
            DamageStage stage = Map(currentHealth, maxHealth, collapsed);
            bool changed = _last.TryGetValue(id, out int previous) ? previous != stage.Stage : stage.Stage != 0;
            _last[id] = stage.Stage;
            // El primer balazo ya deja marca: sin esto recién se ve tras perder un tercio de la vida.
            if (struck && !collapsed && stage.Stage == 0 && _stageCount > 2 && _marked.Add(id))
            {
                return new DamageStage(1, stage.StageCount, Mathf.Min(stage.Integrity01, FirstHitIntegrity), false, true);
            }

            return new DamageStage(stage.Stage, stage.StageCount, stage.Integrity01, stage.Collapsed, changed);
        }

        /// <summary>Olvida un objeto (se destruyó).</summary>
        public void Release(EntityId id)
        {
            _last.Remove(id);
            _marked.Remove(id);
        }

        public void Clear()
        {
            _last.Clear();
            _marked.Clear();
        }
    }
}
