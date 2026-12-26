// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Une los avisos de una misma explosión para que salga <b>un</b> <c>ExplosionObserved</c>. El juego cuenta una
    /// explosión por varios lados (S01, 6.4): la granada llama a <c>Projectile.ExplodeAt</c>, que publica
    /// <c>EnvironmentHitEvent(Ground)</c>, y después publica <c>GrenadeExplodedEvent</c> a 0,15 m; una carga vuela y
    /// la torre cae; un vehículo se destruye y explota. Los avisos del cuadro se juntan y salen en <see cref="Flush"/>
    /// (lo llama el bucle del puente en LateUpdate, mismo cuadro): manda el aviso de mejor rango
    /// (<see cref="ExplosionSourceRank"/>), el radio y la fuerza son el máximo, y quien la causó y qué explotó se
    /// completan con el primero que los sepa. Un aviso tardío de una explosión ya publicada se descarta. Sin escena;
    /// el reloj llega como argumento. No asigna memoria mientras no supere la capacidad.
    /// </summary>
    public sealed class ExplosionDeduper
    {
        private readonly ExplosionDedupSettings _settings;
        private readonly List<ExplosionReport> _pending;
        private readonly List<ExplosionReport> _recent;

        public ExplosionDeduper(ExplosionDedupSettings settings)
        {
            _settings = settings;
            int capacity = Math.Max(4, settings.Capacity);
            _pending = new List<ExplosionReport>(capacity);
            _recent = new List<ExplosionReport>(capacity);
        }

        public ExplosionDedupSettings Settings => _settings;

        /// <summary>Explosiones esperando el próximo Flush.</summary>
        public int PendingCount => _pending.Count;

        /// <summary>Explosiones publicadas que todavía se recuerdan (para ecos y avisos tardíos).</summary>
        public int RecentCount => _recent.Count;

        public int PublishedTotal { get; private set; }
        public int MergedTotal { get; private set; }
        public int LateTotal { get; private set; }

        /// <summary>Recibe un aviso.</summary>
        public ExplosionReportOutcome Report(in ExplosionReport report)
        {
            for (int i = 0; i < _pending.Count; i++)
            {
                if (SameExplosion(_pending[i], report))
                {
                    _pending[i] = Merge(_pending[i], report);
                    MergedTotal++;
                    return ExplosionReportOutcome.Merged;
                }
            }

            for (int i = 0; i < _recent.Count; i++)
            {
                if (SameExplosion(_recent[i], report))
                {
                    LateTotal++;
                    return ExplosionReportOutcome.Late;
                }
            }

            _pending.Add(report);
            return ExplosionReportOutcome.Added;
        }

        /// <summary>
        /// true si <paramref name="point"/> es el centro de una explosión de este cuadro o de una publicada hace menos
        /// de la ventana de eco (<paramref name="longWindow"/> = true) o de unión (false).
        /// </summary>
        public bool IsEcho(Vector3 point, float now, bool longWindow)
        {
            float maxSqr = _settings.EchoDistance * _settings.EchoDistance;
            for (int i = 0; i < _pending.Count; i++)
            {
                if ((_pending[i].Position - point).sqrMagnitude <= maxSqr)
                {
                    return true;
                }
            }

            float window = longWindow ? _settings.EchoWindow : _settings.MergeWindow;
            for (int i = 0; i < _recent.Count; i++)
            {
                if (Mathf.Abs(now - _recent[i].Time) <= window && (_recent[i].Position - point).sqrMagnitude <= maxSqr)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Saca las explosiones del cuadro como comandos (en orden de llegada) y olvida las publicadas que ya no pueden
        /// tener eco. Devuelve cuántas agregó a <paramref name="output"/>.
        /// </summary>
        public int Flush(float now, List<ExplosionObserved> output)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            Prune(now);
            int count = _pending.Count;
            for (int i = 0; i < count; i++)
            {
                output.Add(_pending[i].ToCommand());
                _recent.Add(_pending[i]);
            }

            _pending.Clear();
            PublishedTotal += count;
            return count;
        }

        /// <summary>Olvida todo (cambio de escena, partida restaurada).</summary>
        public void Reset()
        {
            _pending.Clear();
            _recent.Clear();
        }

        private void Prune(float now)
        {
            float keep = Mathf.Max(_settings.EchoWindow, _settings.MergeWindow);
            for (int i = _recent.Count - 1; i >= 0; i--)
            {
                if (now - _recent[i].Time > keep)
                {
                    _recent.RemoveAt(i);
                }
            }
        }

        private bool SameExplosion(in ExplosionReport a, in ExplosionReport b)
        {
            if (Mathf.Abs(a.Time - b.Time) > _settings.MergeWindow)
            {
                return false;
            }

            if (!a.Emitter.IsNone && a.Emitter.Equals(b.Emitter))
            {
                return true;
            }

            float max = _settings.MergeDistance;
            return (a.Position - b.Position).sqrMagnitude <= max * max;
        }

        private static ExplosionReport Merge(in ExplosionReport kept, in ExplosionReport incoming)
        {
            bool incomingWins = ExplosionSourceRank.Of(incoming.Source) > ExplosionSourceRank.Of(kept.Source);
            ExplosionReport best = incomingWins ? incoming : kept;
            ExplosionReport other = incomingWins ? kept : incoming;
            bool surfaceFromBest = best.HasSurface || !other.HasSurface;
            SurfaceKind surface = surfaceFromBest ? best.Surface : other.Surface;
            EntityId instigator = best.Instigator.IsNone ? other.Instigator : best.Instigator;
            EntityId emitter = best.Emitter.IsNone ? other.Emitter : best.Emitter;
            return new ExplosionReport(
                best.Source, best.Kind, best.Position, best.Normal, Mathf.Max(best.Radius, other.Radius),
                Mathf.Max(best.Power01, other.Power01), surface, best.HasSurface || other.HasSurface, instigator, emitter,
                Mathf.Min(best.Time, other.Time));
        }
    }
}
