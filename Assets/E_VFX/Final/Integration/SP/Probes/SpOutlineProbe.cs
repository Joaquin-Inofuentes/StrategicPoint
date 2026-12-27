// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Logic;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.Settings;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Contornos por actor → <c>OutlineTargetRegistered</c> / <c>OutlineTargetUnregistered</c> (anexo D SP, 4; 2 Hz), con
    /// cupo y prioridad de <see cref="OutlineTargetTracker"/>. Candidatos: soldados vivos de
    /// <c>ActorRegistry.All</c> (<c>Core/ActorRegistry.cs:63</c>; <c>Team</c>, <c>Actors/Soldier.cs:49</c>) — enemigo o
    /// aliado, nunca el soldado que maneja el jugador — y los objetivos de <see cref="SpOutlineObjectives"/>. Cupo y radio:
    /// los del servicio de ajustes (<c>OutlineBudget</c>, <c>OutlineMaxDistance</c>, WP-14) si está; si no, los del
    /// puente. Las armas y la munición del piso no tienen registro en el juego (sólo se hallarían con
    /// <c>FindObjectsOfType</c>, prohibido): quedan fuera (pedido anotado). Con la degradación automática de WP-29, el
    /// cupo es el menor entre ese y el del escalón actual (PED-W29-02).
    /// </summary>
    public sealed class SpOutlineProbe : ISpProbe, IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly SettingsService _settings;
        private readonly OutlineTargetTracker _tracker;
        private readonly SpOutlineObjectives _objectives;
        private readonly List<OutlineTargetChange> _changes = new List<OutlineTargetChange>(32);
        private readonly SpPerformanceGovernor _performance;
        private readonly List<Renderer> _body = new List<Renderer>(32);
        private Soldier _excluded;

        public SpOutlineProbe(SpBridgeContext context, SettingsService settings, SpPerformanceGovernor performance = null)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _settings = settings;
            _performance = performance;
            _tracker = new OutlineTargetTracker(context.Settings.OutlineQuota, context.Settings.OutlineRadius);
            _objectives = new SpOutlineObjectives(context.Ids);
        }

        public int RegisteredCount => _tracker.RegisteredCount;

        public void Sample(float now)
        {
            Soldier player = SpPlayerLookup.Possessed();
            if (player == null || _context.Commands.IsMuted)
            {
                return;
            }

            int quota = _settings != null ? _settings.OutlineBudget : _context.Settings.OutlineQuota;
            if (_performance != null)
            {
                quota = Math.Min(quota, _performance.EffectiveQuotas.OutlineTargets);   // PED-W29-02: cupo del escalón actual
            }

            Exclude(player);
            _tracker.Quota = quota;
            _tracker.Radius = _settings != null ? _settings.OutlineMaxDistance : _context.Settings.OutlineRadius;
            _tracker.Begin();
            IReadOnlyList<Soldier> all = ActorRegistry.All;
            for (int i = 0; i < all.Count; i++)
            {
                Soldier soldier = all[i];
                if (soldier != null && soldier != player && soldier.Health != null && soldier.Health.IsAlive)
                {
                    // Los seis enemigos especiales llevan el contorno de elite (violeta, mas grueso).
                    OutlineCategory category = soldier.Team != TeamId.Enemy ? OutlineCategory.Ally
                        : soldier.TryGetComponent(out global::SP.Enemigos.EnemigoDeCampo _) ? OutlineCategory.EnemyElite : OutlineCategory.Enemy;
                    _tracker.Add(new OutlineCandidate(SpEntityIds.ForSoldier(soldier), category, soldier.transform.position));
                }
            }

            _objectives.AddTo(_tracker);
            _changes.Clear();
            _tracker.Resolve(player.transform.position, _changes);
            Publish();
        }

        /// <summary>
        /// Olvida lo registrado sin publicar: se desarma el ámbito entero (el <c>OutlineModel</c> muere con él y las
        /// vistas reciben <c>ResetCue</c>), y el bus puede estar ya cerrado.
        /// </summary>
        public void Dispose()
        {
            Exclude(null);
            _tracker.Clear(_changes);
            _changes.Clear();
        }

        /// <summary>El cuerpo (y el arma) del soldado manejado no recibe el relleno de lo oculto de otros objetivos.</summary>
        private void Exclude(Soldier player)
        {
            if (player != _excluded)
            {
                for (int i = 0; i < _body.Count; i++)
                {
                    if (_body[i] != null)
                    {
                        _body[i].renderingLayerMask &= ~OutlineCameraSettings.ExcludedLayerMask;
                    }
                }

                _excluded = player;
            }

            _body.Clear();
            if (player != null)
            {
                player.GetComponentsInChildren(true, _body);
                for (int i = 0; i < _body.Count; i++)
                {
                    _body[i].renderingLayerMask |= OutlineCameraSettings.ExcludedLayerMask;
                }
            }
        }

        private void Publish()
        {
            for (int i = 0; i < _changes.Count; i++)
            {
                OutlineTargetChange change = _changes[i];
                if (change.Register)
                {
                    _context.Commands.Publish(new OutlineTargetRegistered(change.Id, change.Category, change.Priority));
                }
                else
                {
                    _context.Commands.Publish(new OutlineTargetUnregistered(change.Id));
                }
            }

            _changes.Clear();
        }
    }
}
