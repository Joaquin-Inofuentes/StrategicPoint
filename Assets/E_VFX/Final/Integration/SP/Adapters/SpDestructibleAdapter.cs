// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Logic;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Player;
using global::SP.Presentation;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Obstáculos destruibles → <c>DestructibleObserved</c> (anexo D SP, 4). Avisos estáticos del juego:
    /// <c>ObstacleMarker.Golpeado</c> (<c>Presentation/ObstacleMarker.cs:145</c>; sale en <c>:163</c>, <b>antes</b> de
    /// restar la vida), <c>ObstacleMarker.Derrumbado</c> (<c>:146</c>, en <c>Collapse</c>, <c>:226</c>) y
    /// <c>Demolicion.Demolido</c> (<c>Player/Demolicion.cs:130</c>, en <c>:145</c>, después de <c>Demoler</c>). Se juntan
    /// por objeto y se resuelven en <c>LateUpdate</c>, cuando la vida ya es la final: etapa con
    /// <see cref="DamageStageMapper"/>, material por prefab (PED-W12-01). Golpe sin cambio de etapa: no se publica.
    /// Derrumbe con golpe en el mismo cuadro = <c>Collapsed</c>; sin golpe (<c>Demoler</c>: carga, atropello, contagio) =
    /// <c>Demolished</c>. Causa: explosión si el juego estaba repartiendo daño de explosión
    /// (<c>Projectile.DanoDeExplosionEnCurso</c>, <c>Combat/Projectile.cs:884</c>) o hubo <c>ExplodeAt</c> en el cuadro.
    /// También informa al deduplicador el estallido de un barril y la carga de demolición, y le pasa a la sonda de
    /// fuego los barriles golpeados y la vegetación caída por explosión.
    /// </summary>
    public sealed class SpDestructibleAdapter : ISpFrameFlush, IDisposable
    {
        private struct Pending
        {
            public ObstacleMarker Marker;
            public bool Hit;
            public bool Collapsed;
            public bool Explosion;
            public EntityId Instigator;
        }

        private const float BarrelRadius = 5f;

        private readonly SpBridgeContext _context;
        private readonly List<Pending> _pending = new List<Pending>(16);
        private int _lastExplosionCounter;

        public SpDestructibleAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _lastExplosionCounter = SpSurfaceLookup.ExplosionCounter();
            ObstacleMarker.Golpeado += OnStruck;
            ObstacleMarker.Derrumbado += OnCollapsed;
            Demolicion.Demolido += OnDemolished;
        }

        /// <summary>Objetos con avisos del cuadro sin resolver.</summary>
        public int PendingCount => _pending.Count;

        public void Flush(float now)
        {
            int counter = SpSurfaceLookup.ExplosionCounter();
            bool blastThisFrame = counter != _lastExplosionCounter;
            _lastExplosionCounter = counter;
            for (int i = 0; i < _pending.Count; i++)
            {
                Publish(_pending[i], blastThisFrame);
            }

            _pending.Clear();
        }

        public void Dispose()
        {
            ObstacleMarker.Golpeado -= OnStruck;
            ObstacleMarker.Derrumbado -= OnCollapsed;
            Demolicion.Demolido -= OnDemolished;
            _pending.Clear();
        }

        private void OnStruck(ObstacleMarker marker, int amount)
        {
            Mark(marker, true, false, false, EntityId.None);
            _context.Fire.WatchBarrel(marker, _context.Now);
            if (Projectile.DanoDeExplosionEnCurso)
            {
                NoteVisualFire(marker);   // G4, PED-G3-14: la explosión prende a la vista vegetación y barriles
            }
        }

        private void OnCollapsed(ObstacleMarker marker)
        {
            Mark(marker, false, true, false, EntityId.None);
            if (_context.Fire.IsBarrelBlast(marker))
            {
                Report(ExplosionSource.Structure, ExplosionKind.Barrel, marker.transform.position, BarrelRadius, EntityId.None,
                    _context.Ids.For(marker));
            }

            if (Projectile.DanoDeExplosionEnCurso)
            {
                NoteVisualFire(marker);
            }
        }

        private void NoteVisualFire(ObstacleMarker marker)
        {
            _context.Fire.NoteVegetation(marker);
            _context.Fire.WatchVisualBarrel(marker, _context.Now);
        }

        private void OnDemolished(ObstacleMarker marker, Soldier who)
        {
            EntityId instigator = SpEntityIds.ForSoldier(who);
            Mark(marker, false, true, true, instigator);
            Report(ExplosionSource.Charge, ExplosionKind.Shell, CenterOf(marker), Demolicion.RadioDeLaCarga, instigator,
                _context.Ids.For(marker));
        }

        /// <summary>Junta un aviso con los anteriores del mismo objeto en el cuadro.</summary>
        private void Mark(ObstacleMarker marker, bool hit, bool collapsed, bool explosion, EntityId instigator)
        {
            int index = Touch(marker);
            Pending pending = _pending[index];
            pending.Hit |= hit;
            pending.Collapsed |= collapsed;
            pending.Explosion |= explosion || Projectile.DanoDeExplosionEnCurso;
            pending.Instigator = instigator.IsNone ? pending.Instigator : instigator;
            _pending[index] = pending;
        }

        private int Touch(ObstacleMarker marker)
        {
            for (int i = 0; i < _pending.Count; i++)
            {
                if (ReferenceEquals(_pending[i].Marker, marker))
                {
                    return i;
                }
            }

            _pending.Add(new Pending { Marker = marker });
            return _pending.Count - 1;
        }

        private void Publish(in Pending pending, bool blastThisFrame)
        {
            ObstacleMarker marker = pending.Marker;
            if (marker == null || (!pending.Collapsed && !marker.EsDestruible))
            {
                return;
            }

            EntityId id = _context.Ids.For(marker);
            DamageStage stage = _context.Stages.Update(id, marker.CurrentHealth, marker.MaxHealth, pending.Collapsed, pending.Hit);
            if (!pending.Collapsed && !stage.Changed)
            {
                return;
            }

            DestructibleChange change = DestructibleChangeRule.Resolve(pending.Collapsed, pending.Hit);
            bool explosion = pending.Explosion || blastThisFrame;
            Vector3 point = SpSurfaceLookup.LastWorldHitOn(marker, CenterOf(marker));
            Vector3 direction = DestructibleChangeRule.Direction(point, CenterOf(marker), explosion);
            _context.Commands.Publish(new DestructibleObserved(id, change, stage.Stage, stage.StageCount, stage.Integrity01,
                _context.Surfaces.ClassifyMarker(marker), point, direction, DestructibleChangeRule.Cause(explosion),
                pending.Instigator));
            if (pending.Collapsed)
            {
                _context.Stages.Release(id);
            }
        }

        private void Report(ExplosionSource source, ExplosionKind kind, Vector3 position, float radius, EntityId instigator,
            EntityId emitter)
        {
            var report = new ExplosionReport(source, kind, position, Vector3.up, radius, 1f, _context.Surfaces.Ground, false,
                instigator, emitter, _context.Now);
            _context.Explosions.Report(in report);
        }

        private static Vector3 CenterOf(ObstacleMarker marker) => marker.transform.position;
    }
}
