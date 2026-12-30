// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using global::SP.Actors;
using global::SP.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Une cada id de entidad con sus renderers para el outline (PED-W13-05), con las piezas de Fase 1 y sin puerto nuevo:
    /// al registrarse un objetivo (<c>OutlineTargetRegistered</c>, de <c>SpOutlineProbe</c> o
    /// <see cref="SpPickupOutlineProbe"/>) le pone un <c>EntityLink</c> con ese id a la raíz del actor y crea
    /// <c>VFXF_Outline_&lt;id&gt;</c> con un <c>OutlineTargetView</c> que lo apunta, enlazado con <c>ViewScope.BindSpawned</c>.
    /// El rig de SH-EL-01 recorre el registro de vistas cada cuadro y pinta las categorías (máscara de capa 8..13; el juego
    /// usa 0..7). Atraviesa paredes por el pase de máscara del render (estilo L4D2).
    /// <list type="bullet">
    /// <item>Soldados: id positivo → <c>ActorRegistry.FindById</c>. Objetos: <c>SpEntityIds.TryGetTransform</c>.</item>
    /// <item>Si la raíz ya tiene un <c>EntityLink</c> con otro id (un destruible con material de efecto que además es
    /// objetivo), no se pisa: se informa una vez (PED-W25-04, id por objeto).</item>
    /// <item>Filtro por tramo (anexo B SP, 2): una categoría que el perfil del tramo no muestra queda pendiente.</item>
    /// <item>Desregistro, muerte o destrucción del objeto: se destruye la vista (se desenlaza sola) y se saca el enlace.</item>
    /// </list>
    /// </summary>
    public sealed class SpOutlineLinker : ISpProbe, ISpSegmentAware, IDisposable
    {
        private readonly SpEntityIds _ids;
        private readonly ViewScope _views;
        private readonly SpSubscriptionBag _subscriptions = new SpSubscriptionBag();
        private readonly Dictionary<int, Entry> _entries = new Dictionary<int, Entry>(64);
        private readonly List<int> _scratch = new List<int>(64);
        private int _categories;
        private bool _warnedConflict;

        public SpOutlineLinker(IDomainBus domain, SpEntityIds ids, ViewScope views, int categories)
        {
            if (domain == null)
            {
                throw new ArgumentNullException(nameof(domain));
            }

            _ids = ids ?? throw new ArgumentNullException(nameof(ids));
            _views = views;
            _categories = categories;
            _subscriptions.Add(domain.Subscribe<OutlineTargetRegistered>(OnRegistered));
            _subscriptions.Add(domain.Subscribe<OutlineTargetUnregistered>(OnUnregistered));
        }

        /// <summary>Objetivos registrados (con o sin renderers enlazados).</summary>
        public int KnownCount => _entries.Count;

        /// <summary>Objetivos con su vista de outline enlazada.</summary>
        public int LinkedCount
        {
            get
            {
                int linked = 0;
                foreach (Entry entry in _entries.Values)
                {
                    linked += entry.View != null ? 1 : 0;
                }

                return linked;
            }
        }

        public void OnSegmentChanged(SegmentMask segment, in TramoProfile profile)
        {
            _categories = profile.OutlineCategories;
            Refresh();
        }

        /// <summary>Reintenta los pendientes y suelta lo que se destruyó (sonda lenta).</summary>
        public void Sample(float now)
        {
            Refresh();
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
            foreach (Entry entry in _entries.Values)
            {
                Unlink(entry);
            }

            _entries.Clear();
        }

        private void OnRegistered(in OutlineTargetRegistered command)
        {
            if (command.Id.IsNone)
            {
                return;
            }

            if (!_entries.TryGetValue(command.Id.Value, out Entry entry))
            {
                entry = new Entry(command.Id);
                _entries.Add(command.Id.Value, entry);
            }

            entry.Category = command.Category;
            Evaluate(entry);
        }

        private void OnUnregistered(in OutlineTargetUnregistered command)
        {
            if (_entries.TryGetValue(command.Id.Value, out Entry entry))
            {
                Unlink(entry);
                _entries.Remove(command.Id.Value);
            }
        }

        private void Refresh()
        {
            _scratch.Clear();
            foreach (KeyValuePair<int, Entry> pair in _entries)
            {
                _scratch.Add(pair.Key);
            }

            for (int i = 0; i < _scratch.Count; i++)
            {
                if (_entries.TryGetValue(_scratch[i], out Entry entry))
                {
                    Evaluate(entry);
                }
            }

            _scratch.Clear();
        }

        private void Evaluate(Entry entry)
        {
            bool wanted = OutlineCategoryMask.Allows(_categories, entry.Category);
            if (entry.View != null && (!wanted || entry.Target == null))
            {
                Unlink(entry);
            }

            if (wanted && entry.View == null)
            {
                Link(entry);
            }
        }

        private void Link(Entry entry)
        {
            if (_views == null || !_views.IsBound)
            {
                return;
            }

            Transform target = Resolve(entry.Id);
            if (target == null)
            {
                return;
            }

            EntityLink link = target.GetComponent<EntityLink>();
            if (link != null && link.HasId && link.Id != entry.Id)
            {
                WarnConflict(target);
                return;
            }

            if (link == null)
            {
                link = target.gameObject.AddComponent<EntityLink>();
                entry.AddedLink = true;
            }

            link.Assign(entry.Id);
            var holder = new GameObject("VFXF_Outline_" + entry.Id.Value);
            holder.transform.SetParent(_views.transform, false);
            OutlineTargetView view = holder.AddComponent<OutlineTargetView>();
            view.AddTarget(target.gameObject);
            _views.BindSpawned(holder);
            entry.View = view;
            entry.Target = target;
            entry.Link = link;
        }

        private void Unlink(Entry entry)
        {
            if (entry.View != null)
            {
                Object.Destroy(entry.View.gameObject);
            }

            ReleaseLink(entry.Link, entry.AddedLink);

            entry.View = null;
            entry.Link = null;
            entry.Target = null;
            entry.AddedLink = false;
        }

        /// <summary>Saca el enlace sólo si lo puso el outline: el ajeno (vista de degradación o quemado) sigue con su id.</summary>
        public static void ReleaseLink(EntityLink link, bool added)
        {
            if (link == null || !added)
            {
                return;
            }

            link.Clear();
            if (Application.isPlaying)
            {
                Object.Destroy(link);
            }
            else
            {
                Object.DestroyImmediate(link);
            }
        }

        private Transform Resolve(EntityId id)
        {
            if (id.Value > 0)
            {
                Soldier soldier = ActorRegistry.FindById(id.Value);
                return soldier != null ? soldier.transform : null;
            }

            return _ids.TryGetTransform(id, out Transform transform) ? transform : null;
        }

        private void WarnConflict(Transform target)
        {
            if (_warnedConflict)
            {
                return;
            }

            _warnedConflict = true;
            Debug.LogWarning("[VFXFinal] Outline: '" + target.name + "' ya tiene un EntityLink con otro id (material de efecto); "
                + "no se le pone outline (PED-W25-04).");
        }

        private sealed class Entry
        {
            public readonly EntityId Id;
            public OutlineCategory Category;
            public OutlineTargetView View;
            public Transform Target;
            public EntityLink Link;
            public bool AddedLink;

            public Entry(EntityId id)
            {
                Id = id;
            }
        }
    }
}
