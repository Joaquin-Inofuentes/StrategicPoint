// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Presentation;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Contagio vegetal → fuego de área y sus contagios (anexo D SP, 4; 5 Hz). Cuando <c>ObstacleMarker.ContagiosVegetales</c>
    /// (<c>Presentation/ObstacleMarker.cs:274</c>) sube, toma la vegetación que el adaptador de destruibles vio caer en plena
    /// explosión (<see cref="SpFireWatch"/>): la primera es el foco (<c>IgnitionObserved</c> de área, radio
    /// <c>RadioDeContagioVegetal</c>, <c>:273</c>, durante <c>AreaFireSeconds</c>) y cada otra un
    /// <c>FireSpreadObserved</c> desde el foco (hasta <see cref="MaxSpreads"/>). Al vencer, <c>BurnedOut</c>. El juego no
    /// quema de verdad (los árboles caen en trozos): es la lectura visual del contagio que pide el contrato.
    /// </summary>
    public sealed class SpAreaFireProbe : ISpProbe
    {
        public const int MaxSpreads = 6;

        /// <summary>Fuegos de área a la vez (G4, PED-G3-14).</summary>
        public const int MaxAreas = 4;

        /// <summary>Plantas vecinas que se prenden de verdad después del arco de chispas (EX-02), de a una.</summary>
        public const int MaxCaught = 3;

        /// <summary>Lo que tarda en prender la primera vecina y cada una de las siguientes (s).</summary>
        public const float CatchSeconds = 1.6f;
        public const float NextCatchSeconds = 1.1f;

        /// <summary>Alcance del contagio visual de los prefabs de la Operación (m).</summary>
        public const float VisualSpreadRadius = 8f;

        private readonly Collider[] _near = new Collider[64];
        private readonly List<ObstacleMarker> _spreadTargets = new List<ObstacleMarker>(MaxSpreads);

        private struct Area
        {
            public EntityId Id;
            public Vector3 Position;
            public float EndsAt;
        }

        private readonly SpBridgeContext _context;
        private struct Catching
        {
            public EntityId Id;
            public Vector3 Position;
            public float At;
        }

        private readonly List<Area> _areas = new List<Area>(4);
        private readonly List<Catching> _catching = new List<Catching>(MaxCaught);
        private int _lastContagion;

        public SpAreaFireProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _lastContagion = ObstacleMarker.ContagiosVegetales;
        }

        public int ActiveAreas => _areas.Count;

        public void Sample(float now)
        {
            int contagion = ObstacleMarker.ContagiosVegetales;
            bool spread = contagion != _lastContagion;
            _lastContagion = contagion;
            if (_context.Commands.IsMuted)
            {
                _context.Fire.ClearVegetation();
                _catching.Clear();
                return;
            }

            SpFireWatch watch = _context.Fire;
            for (int i = 0; i < watch.VegetationCount && _areas.Count < MaxAreas; i++)
            {
                ObstacleMarker focus = watch.VegetationAt(i);
                // Del terreno: sólo si el juego contagió. Prefabs de la Operación: el contagio es sólo visual.
                bool visual = !SpVisualFuel.IsTerrainPlant(focus);
                if ((visual || spread) && !watch.HasBurned(focus))
                {
                    StartArea(focus, visual, now);
                }
            }

            _context.Fire.ClearVegetation();
            CatchDue(now);
            for (int i = _areas.Count - 1; i >= 0; i--)
            {
                if (now >= _areas[i].EndsAt)
                {
                    Publish(_areas[i], IgnitionState.BurnedOut);
                    _areas.RemoveAt(i);
                }
            }
        }

        private void StartArea(ObstacleMarker focus, bool visual, float now)
        {
            SpFireWatch watch = _context.Fire;
            watch.MarkBurned(focus);
            var area = new Area
            {
                Id = _context.Ids.For(focus), Position = focus.transform.position, EndsAt = now + _context.Settings.AreaFireSeconds,
            };
            _areas.Add(area);
            Publish(area, IgnitionState.Ignited);

            _spreadTargets.Clear();
            for (int i = 0; i < watch.VegetationCount && _spreadTargets.Count < MaxSpreads; i++)
            {
                ObstacleMarker other = watch.VegetationAt(i);
                if (other != null && !watch.MarkBurned(other))
                {
                    _spreadTargets.Add(other);
                }
            }

            if (visual)
            {
                SpVisualFuel.CollectNeighbours(_context.Fire, area.Position, VisualSpreadRadius, _near, _spreadTargets,
                    MaxSpreads, now);
            }

            Vector3 origin = area.Position;
            _spreadTargets.Sort((a, b) => (a.transform.position - origin).sqrMagnitude
                .CompareTo((b.transform.position - origin).sqrMagnitude));   // prende primero la más cercana

            for (int i = 0; i < _spreadTargets.Count; i++)
            {
                ObstacleMarker other = _spreadTargets[i];
                _context.Commands.Publish(new FireSpreadObserved(area.Id, _context.Ids.For(other), area.Position,
                    other.transform.position));
                if (i < MaxCaught && _catching.Count < MaxCaught)
                {
                    _catching.Add(new Catching
                    {
                        Id = _context.Ids.For(other), Position = other.transform.position, At = now + CatchSeconds + i * NextCatchSeconds,
                    });
                }
            }

            _spreadTargets.Clear();
        }

        /// <summary>El arco llegó: la vecina arde como el foco (sin contagiar a otras).</summary>
        private void CatchDue(float now)
        {
            for (int i = _catching.Count - 1; i >= 0; i--)
            {
                Catching next = _catching[i];
                if (now < next.At)
                {
                    continue;
                }

                _catching.RemoveAt(i);
                var area = new Area { Id = next.Id, Position = next.Position, EndsAt = now + _context.Settings.AreaFireSeconds };
                _areas.Add(area);
                Publish(area, IgnitionState.Ignited);
            }
        }

        private void Publish(in Area area, IgnitionState state)
        {
            _context.Commands.Publish(new IgnitionObserved(area.Id, state, area.Position, ObstacleMarker.RadioDeContagioVegetal,
                0f, 1f, _context.Settings.AreaFireSeconds));
        }
    }
}
