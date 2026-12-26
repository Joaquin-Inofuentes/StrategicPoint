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
    /// Ajustes de <see cref="OutlineModel"/>. Para valores iniciales usar <see cref="CreateDefault"/>. Un campo que
    /// llega en 0 (o negativo, o NaN) se reemplaza por su valor por defecto al construir el modelo.
    /// </summary>
    [Serializable]
    public struct OutlineSettings
    {
        public const int DefaultMaxTargets = 64;
        public const float DefaultHighlightBoost01 = 1f;

        [Tooltip("Tope de objetivos registrados al mismo tiempo; los registros de más se ignoran. (El presupuesto de dibujo por cuadro lo aplica la vista, no este modelo.)")]
        [Min(1)]
        public int MaxTargets;

        [Tooltip("Realce (0..1) que se publica cuando se pide encender el realce. Por defecto 1: el realce es 0 o 1.")]
        [Range(0f, 1f)]
        public float HighlightBoost01;

        /// <summary>Hasta 64 objetivos; realce encendido = 1.</summary>
        public static OutlineSettings CreateDefault()
        {
            return new OutlineSettings
            {
                MaxTargets = DefaultMaxTargets,
                HighlightBoost01 = DefaultHighlightBoost01,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public OutlineSettings Resolved()
        {
            OutlineSettings result = this;
            if (result.MaxTargets < 1) { result.MaxTargets = DefaultMaxTargets; }
            if (!(result.HighlightBoost01 > 0f)) { result.HighlightBoost01 = DefaultHighlightBoost01; }
            if (result.HighlightBoost01 > 1f) { result.HighlightBoost01 = 1f; }
            return result;
        }
    }

    /// <summary>
    /// Registro de los objetivos con contorno. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item><see cref="OutlineTargetRegistered"/> da de alta (categoría y prioridad) y publica
    /// <see cref="OutlineStateChanged"/> habilitado y sin realce; la categoría None no se registra; volver a
    /// registrar un id actualiza categoría y prioridad y conserva el realce.</item>
    /// <item><see cref="OutlineHighlightRequested"/> enciende o apaga el realce (0 o <c>HighlightBoost01</c>, por
    /// defecto 1); sólo publica si el valor cambió, y se ignora sobre un objetivo desconocido o deshabilitado.</item>
    /// <item>Al morir la entidad (<see cref="EntityDied"/>) su contorno se deshabilita (habilitado = false, sin
    /// realce) y ya no admite realce. La baja (<see cref="OutlineTargetUnregistered"/>) también publica el estado
    /// deshabilitado y libera el lugar.</item>
    /// </list>
    /// </summary>
    public sealed class OutlineModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly OutlineSettings _settings;
        private readonly Dictionary<EntityId, Entry> _entries = new Dictionary<EntityId, Entry>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public OutlineModel(IDomainBus domain, OutlineSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<OutlineTargetRegistered>(OnRegistered));
            _subscriptions.Add(_domain.Subscribe<OutlineTargetUnregistered>(OnUnregistered));
            _subscriptions.Add(_domain.Subscribe<OutlineHighlightRequested>(OnHighlightRequested));
            _subscriptions.Add(_domain.Subscribe<EntityDied>(OnDied));
        }

        /// <summary>Ajustes efectivos (con los ceros ya reemplazados por los valores por defecto).</summary>
        public OutlineSettings Settings => _settings;

        /// <summary>Objetivos registrados (habilitados o no).</summary>
        public int Count => _entries.Count;

        public bool IsRegistered(EntityId id)
        {
            return _entries.ContainsKey(id);
        }

        /// <summary>true si el objetivo está registrado y habilitado.</summary>
        public bool IsEnabled(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) && entry.Enabled;
        }

        /// <summary>Realce actual (0 si el objetivo no está registrado).</summary>
        public float BoostOf(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) ? entry.Boost01 : 0f;
        }

        /// <summary>Prioridad con la que se registró (0 si el objetivo no está registrado).</summary>
        public int PriorityOf(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) ? entry.Priority : 0;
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

        private void OnRegistered(in OutlineTargetRegistered command)
        {
            if (command.Id.IsNone || command.Category == OutlineCategory.None)
            {
                return;
            }

            if (_entries.TryGetValue(command.Id, out Entry existing))
            {
                existing.Category = command.Category;
                existing.Priority = command.Priority;
                Publish(command.Id, existing);
                return;
            }

            if (_entries.Count >= _settings.MaxTargets)
            {
                return;
            }

            var entry = new Entry(command.Category, command.Priority);
            _entries.Add(command.Id, entry);
            Publish(command.Id, entry);
        }

        private void OnUnregistered(in OutlineTargetUnregistered command)
        {
            if (!_entries.TryGetValue(command.Id, out Entry entry))
            {
                return;
            }

            _entries.Remove(command.Id);
            entry.Enabled = false;
            entry.Boost01 = 0f;
            Publish(command.Id, entry);
        }

        private void OnHighlightRequested(in OutlineHighlightRequested command)
        {
            if (!_entries.TryGetValue(command.Id, out Entry entry) || !entry.Enabled)
            {
                return;
            }

            float boost = command.On ? _settings.HighlightBoost01 : 0f;
            if (boost == entry.Boost01)
            {
                return;
            }

            entry.Boost01 = boost;
            Publish(command.Id, entry);
        }

        private void OnDied(in EntityDied fact)
        {
            if (!_entries.TryGetValue(fact.Id, out Entry entry) || !entry.Enabled)
            {
                return;
            }

            entry.Enabled = false;
            entry.Boost01 = 0f;
            Publish(fact.Id, entry);
        }

        private void Publish(EntityId id, Entry entry)
        {
            _domain.Publish(new OutlineStateChanged(id, entry.Category, entry.Enabled, entry.Boost01));
        }

        private sealed class Entry
        {
            public OutlineCategory Category;
            public int Priority;
            public bool Enabled = true;
            public float Boost01;

            public Entry(OutlineCategory category, int priority)
            {
                Category = category;
                Priority = priority;
            }
        }
    }
}
