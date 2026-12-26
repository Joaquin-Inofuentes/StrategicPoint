// VFXFinal · auditoría 25/12 (SH-TR-02)
using System.Collections.Generic;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Registro de los paños de vidrio propios del ámbito: los anota <c>SpLevelDressing</c> y los consultan los
    /// adaptadores de balística y de vidrios para dirigir el impacto a la entidad del paño. Sólo presentación.
    /// </summary>
    public sealed class SpGlassPanes
    {
        /// <summary>Balazos que hacen estallar un paño.</summary>
        public const int HitsToShatter = 4;

        private const float HitMargin = 0.3f;

        private sealed class Pane
        {
            public EntityId Id;
            public Collider Collider;
            public Vector3 Center;
            public Vector3 Normal;
            public int Hits;
            public bool Broken;
        }

        private readonly List<Pane> _panes = new List<Pane>(16);

        public int Count => _panes.Count;

        public void Add(EntityId id, Collider collider, Vector3 center, Vector3 normal)
        {
            _panes.Add(new Pane { Id = id, Collider = collider, Center = center, Normal = normal });
        }

        /// <summary>El paño entero tocado por un impacto; <paramref name="shatter"/> si este balazo lo rompe.</summary>
        public bool TryHit(Vector3 point, out EntityId id, out bool shatter)
        {
            for (int i = 0; i < _panes.Count; i++)
            {
                Pane pane = _panes[i];
                if (pane.Broken || pane.Collider == null || pane.Collider.bounds.SqrDistance(point) > HitMargin * HitMargin)
                {
                    continue;
                }

                id = pane.Id;
                shatter = ++pane.Hits >= HitsToShatter;
                if (shatter)
                {
                    Break(pane);
                }

                return true;
            }

            id = EntityId.None;
            shatter = false;
            return false;
        }

        /// <summary>El paño entero más cercano dentro de <paramref name="reach"/>; lo da por roto.</summary>
        public bool TryNearest(Vector3 point, float reach, out EntityId id, out Vector3 center, out Vector3 normal)
        {
            Pane best = null;
            float bestSqr = reach * reach;
            for (int i = 0; i < _panes.Count; i++)
            {
                Pane pane = _panes[i];
                float sqr = (pane.Center - point).sqrMagnitude;
                if (!pane.Broken && pane.Collider != null && sqr <= bestSqr)
                {
                    best = pane;
                    bestSqr = sqr;
                }
            }

            if (best == null)
            {
                id = EntityId.None;
                center = normal = Vector3.zero;
                return false;
            }

            Break(best);
            id = best.Id;
            center = best.Center;
            normal = best.Normal;
            return true;
        }

        /// <summary>Partida restaurada o salto de fase: los paños vuelven enteros.</summary>
        public void ResetHits()
        {
            for (int i = 0; i < _panes.Count; i++)
            {
                _panes[i].Hits = 0;
                _panes[i].Broken = false;
                if (_panes[i].Collider != null)
                {
                    _panes[i].Collider.enabled = true;
                }
            }
        }

        public void Clear() => _panes.Clear();

        private static void Break(Pane pane)
        {
            pane.Broken = true;
            pane.Collider.enabled = false;
        }
    }
}
