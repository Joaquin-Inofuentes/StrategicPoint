// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Combat;
using global::SP.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Granadas de mano → <c>GrenadeObserved</c> y el aviso de su explosión (anexo D SP, 4). Mira cada cuadro las granadas
    /// vivas (<c>Granada.Activas</c>, <c>Combat/Granada.cs:27</c>; la recién lanzada entra en <c>Lanzar</c>, <c>:134</c>, y
    /// mientras está <c>Sujeta</c>, <c>:116</c>, todavía no vuela). La velocidad del juego es privada (<c>:37</c>): sale de
    /// dos posiciones seguidas, así que la primera muestra (<c>Thrown</c>, con el origen y la velocidad) sale un cuadro
    /// después del lanzamiento; las siguientes son muestras <c>Thrown</c> de las que <c>GrenadeMirrorModel</c> deduce los
    /// rebotes (W11). Cuando una deja de estar: <c>Gone</c>. <c>GrenadeExplodedEvent</c> (<c>Core/Events.cs:72</c>,
    /// publicado en <c>Granada.cs:287</c> antes de destruirla) se informa al deduplicador como granada de mano, con autor
    /// y con la granada como emisor. <c>GrenadeThrownEvent</c> no se escucha: la lista de vivas ya lo dice.
    /// </summary>
    public sealed class SpGrenadeAdapter : ISpProbe, IDisposable
    {
        private struct Track
        {
            public Granada Grenade;
            public EntityId Id;
            public int Owner;
            public Vector3 Position;
            public float Time;
            public float Born;
        }

        private const float MatchDistance = 1.5f;

        private readonly SpBridgeContext _context;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private readonly List<Track> _tracks = new List<Track>(8);

        public SpGrenadeAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _subs.Add(EventBus.Instance.Subscribe<GrenadeExplodedEvent>(OnGrenadeExploded));
        }

        /// <summary>Granadas que se siguen ahora.</summary>
        public int TrackedCount => _tracks.Count;

        public void Sample(float now)
        {
            List<Granada> live = Granada.Activas;
            if (live.Count == 0 && _tracks.Count == 0)
            {
                return;
            }

            for (int i = 0; i < live.Count; i++)
            {
                Granada grenade = live[i];
                if (grenade != null && !grenade.Sujeta)
                {
                    Observe(grenade, now);
                }
            }

            for (int i = _tracks.Count - 1; i >= 0; i--)
            {
                Track track = _tracks[i];
                if (!IsAlive(track.Grenade))
                {
                    Publish(track, GrenadeStage.Gone, Vector3.zero);
                    _context.Ids.Release(track.Grenade);
                    _tracks.RemoveAt(i);
                }
            }
        }

        public void Dispose()
        {
            _subs.Dispose();
            _tracks.Clear();
        }

        private void Observe(Granada grenade, float now)
        {
            int index = IndexOf(grenade);
            Vector3 position = grenade.transform.position;
            if (index < 0)
            {
                _tracks.Add(new Track
                {
                    Grenade = grenade, Id = _context.Ids.For(grenade), Owner = grenade.DuenoId, Position = position, Time = now,
                    Born = now,
                });
                return;
            }

            Track track = _tracks[index];
            float dt = now - track.Time;
            if (dt > 1e-4f)
            {
                Vector3 velocity = (position - track.Position) / dt;
                track.Position = position;
                track.Time = now;
                Publish(track, GrenadeStage.Thrown, velocity);
            }

            _tracks[index] = track;
        }

        private void Publish(in Track track, GrenadeStage stage, Vector3 velocity)
        {
            float fuse = Mathf.Max(0f, Granada.Fusible - (track.Time - track.Born));
            _context.Commands.Publish(new GrenadeObserved(track.Id, SpEntityIds.ForSoldier(track.Owner), stage,
                GrenadeKind.Fragmentation, track.Position, velocity, Vector3.zero, fuse));
        }

        private void OnGrenadeExploded(GrenadeExplodedEvent evt)
        {
            EntityId emitter = EntityId.None;
            float best = MatchDistance * MatchDistance;
            for (int i = 0; i < _tracks.Count; i++)
            {
                float sqr = (_tracks[i].Position - evt.Position).sqrMagnitude;
                if (sqr < best && _tracks[i].Owner == evt.OwnerId)
                {
                    best = sqr;
                    emitter = _tracks[i].Id;
                }
            }

            var report = new ExplosionReport(ExplosionSource.HandGrenade, ExplosionKind.Grenade, evt.Position, Vector3.up,
                Granada.RadioDeExplosion, 1f, _context.Surfaces.Ground, false, SpEntityIds.ForSoldier(evt.OwnerId), emitter,
                _context.Now);
            _context.Explosions.Report(in report);
        }

        private int IndexOf(Granada grenade)
        {
            for (int i = 0; i < _tracks.Count; i++)
            {
                if (ReferenceEquals(_tracks[i].Grenade, grenade))
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool IsAlive(Granada grenade)
        {
            return grenade != null && Granada.Activas.Contains(grenade);
        }
    }
}
