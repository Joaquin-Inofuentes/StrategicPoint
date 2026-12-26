// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo de los destruibles del juego (anexo D SP, 5.1). Reemplaza a <c>DestructibleModel</c>: no calcula
    /// integridad. Etapas con el criterio de Fase 1: 0 = intacto, <c>StageCount - 1</c> = destruido. Reglas:
    /// <list type="bullet">
    /// <item><see cref="DestructibleChange.Hit"/> -> <see cref="DestructibleStageChanged"/> sólo si la etapa sube
    /// (nunca retrocede; un golpe repetido o atrasado no publica, salvo <c>PublishOnEveryHit</c>). La etapa se limita
    /// a 0..<c>StageCount - 2</c>: sólo el derrumbe o la demolición llegan a la última.</item>
    /// <item><see cref="DestructibleChange.Collapsed"/> o <see cref="DestructibleChange.Demolished"/> -> la última
    /// etapa (si no se había publicado) y <see cref="DestructibleDestroyed"/>, una sola vez. Después de eso, todo lo
    /// que llegue de ese objeto se descarta.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: olvida todo sin publicar.</item>
    /// </list>
    /// </summary>
    public sealed class DestructibleMirrorModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly DestructibleMirrorSettings _settings;
        private readonly Dictionary<EntityId, Entry> _entries = new Dictionary<EntityId, Entry>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public DestructibleMirrorModel(IDomainBus domain, DestructibleMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<DestructibleObserved>(OnDestructibleObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public DestructibleMirrorSettings Settings => _settings;

        /// <summary>Destruibles vistos desde el último reinicio.</summary>
        public int Count => _entries.Count;

        /// <summary>Etapa publicada del destruible; false si no se vio.</summary>
        public bool TryGetStage(EntityId id, out int stage, out bool destroyed)
        {
            if (_entries.TryGetValue(id, out Entry entry))
            {
                stage = entry.Stage;
                destroyed = entry.Destroyed;
                return true;
            }

            stage = 0;
            destroyed = false;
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
            _entries.Clear();
        }

        private void OnDestructibleObserved(in DestructibleObserved observed)
        {
            if (observed.Id.IsNone)
            {
                return;
            }

            if (!_entries.TryGetValue(observed.Id, out Entry entry))
            {
                entry = new Entry();
                _entries.Add(observed.Id, entry);
            }

            if (entry.Destroyed)
            {
                return;
            }

            int stageCount = Math.Max(1, Math.Max(observed.StageCount, entry.StageCount));
            entry.StageCount = stageCount;
            int last = stageCount - 1;
            float integrity = MirrorMath.Clamp01(observed.Integrity01, 1f);

            if (observed.Change == DestructibleChange.Hit)
            {
                int stage = Mathf.Clamp(observed.Stage, 0, Math.Max(0, last - 1));
                bool rises = stage > entry.Stage;
                if (!rises && !_settings.PublishOnEveryHit)
                {
                    return;
                }

                if (rises)
                {
                    entry.Stage = stage;
                }

                _domain.Publish(new DestructibleStageChanged(
                    observed.Id, entry.Stage, stageCount, integrity, observed.Material, observed.Point, observed.Direction,
                    observed.Cause));
                return;
            }

            entry.Destroyed = true;
            if (entry.Stage < last)
            {
                entry.Stage = last;
                _domain.Publish(new DestructibleStageChanged(
                    observed.Id, last, stageCount, 0f, observed.Material, observed.Point, observed.Direction, observed.Cause));
            }

            _domain.Publish(new DestructibleDestroyed(observed.Id, observed.Material, observed.Point, observed.Cause));
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (ResyncPolicy.IsHard(request.Reason))
            {
                _entries.Clear();
            }
        }

        private sealed class Entry
        {
            public int Stage;
            public int StageCount;
            public bool Destroyed;
        }
    }
}
