// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Resuelve el orden entre <c>EnvironmentHitEvent</c> y el collider, y separa las balas de los ecos de explosión.
    /// <para>
    /// El juego publica el evento <b>antes</b> de guardar <c>UltimoColliderDelMundo</c> y de sumar
    /// <c>SerieDeImpactosDelMundo</c> (<c>Projectile.cs:604</c> y <c>:611</c>), así que leerlos en el evento da el impacto
    /// anterior. Además cada explosión publica un <c>EnvironmentHitEvent(Ground)</c> desde <c>EfectosDeExplosion</c>
    /// (<c>:1085</c>), a veces cuadros más tarde si los efectos se difieren (<c>:1044</c>), y las balas que bajan de la
    /// altura del suelo publican Ground sin collider (<c>:422</c>).
    /// </para>
    /// <para>
    /// El adaptador llama a <see cref="Observe"/> en cada evento, con la foto de los estáticos de ese instante, y a
    /// <see cref="Flush"/> en LateUpdate. La foto del evento siguiente (o la de LateUpdate) describe al anterior:
    /// si la serie avanzó, fue una bala contra ese collider (superficie por prefab, SurfaceClassifier); si no avanzó
    /// y es Ground, es una explosión cuando subió el contador de explosiones inmediatas o queda un efecto diferido sin
    /// eco; si coincide con una explosión conocida (ExplosionDeduper) es su eco y se descarta; si no hay ninguna
    /// señal de explosión es una bala contra el plano del suelo (superficie por tramo). Las explosiones de proyectil,
    /// que no tienen evento propio, se informan al deduplicador, que las une con la granada o el vehículo si los hubo.
    /// </para>
    /// Orden en LateUpdate: primero este Flush, después <see cref="ExplosionDeduper.Flush"/>. Sin escena; el reloj y la
    /// foto llegan como argumentos. No asigna memoria mientras no supere la capacidad.
    /// </summary>
    public sealed class EnvironmentHitCorrelator
    {
        private const int MaxDeferredCredits = 64;

        private readonly SurfaceClassifier _classifier;
        private readonly ExplosionDeduper _deduper;
        private readonly List<PendingEnvironmentHit> _pending;
        private bool _hasBaseline;
        private int _lastDeferred;
        private int _lastDropped;

        public EnvironmentHitCorrelator(SurfaceClassifier classifier, ExplosionDeduper deduper)
        {
            _classifier = classifier ?? throw new ArgumentNullException(nameof(classifier));
            _deduper = deduper ?? throw new ArgumentNullException(nameof(deduper));
            _pending = new List<PendingEnvironmentHit>(Math.Max(8, deduper.Settings.Capacity));
        }

        /// <summary>Eventos esperando su foto.</summary>
        public int PendingCount => _pending.Count;

        /// <summary>Efectos de explosión diferidos por el juego cuyo eco todavía no llegó.</summary>
        public int DeferredCredits { get; private set; }

        public int ImpactsTotal { get; private set; }
        public int EchoesSuppressedTotal { get; private set; }
        public int InferredExplosionsTotal { get; private set; }

        /// <summary>
        /// Un <c>EnvironmentHitEvent</c> recién recibido, con la foto de los estáticos tomada en ese mismo instante.
        /// </summary>
        public void Observe(in EnvironmentHit hit, in WorldImpactSnapshot snapshotNow)
        {
            EnsureBaseline(snapshotNow);
            int last = _pending.Count - 1;
            if (last >= 0 && !_pending[last].HasAfter)
            {
                _pending[last] = _pending[last].WithAfter(snapshotNow);
            }

            _pending.Add(new PendingEnvironmentHit(hit, snapshotNow, default, false));
        }

        /// <summary>
        /// Resuelve todo lo pendiente con la foto de LateUpdate. Agrega las balas a <paramref name="impacts"/> (en orden
        /// de llegada) e informa las explosiones de proyectil al deduplicador. Devuelve cuántos impactos agregó.
        /// </summary>
        public int Flush(in WorldImpactSnapshot snapshotNow, LevelTheme theme, bool hasTheme, List<ResolvedImpact> impacts)
        {
            if (impacts == null)
            {
                throw new ArgumentNullException(nameof(impacts));
            }

            EnsureBaseline(snapshotNow);
            int added = 0;
            for (int i = 0; i < _pending.Count; i++)
            {
                PendingEnvironmentHit item = _pending[i];
                WorldImpactSnapshot after = item.HasAfter ? item.After : snapshotNow;
                if (Resolve(item.Hit, item.Arrival, after, theme, hasTheme, out ResolvedImpact impact))
                {
                    impacts.Add(impact);
                    added++;
                }
            }

            _pending.Clear();
            UpdateDeferredCredits(snapshotNow);
            ImpactsTotal += added;
            return added;
        }

        /// <summary>Olvida todo (cambio de escena, partida restaurada, contadores del juego reiniciados).</summary>
        public void Reset()
        {
            _pending.Clear();
            DeferredCredits = 0;
            _hasBaseline = false;
        }

        private bool Resolve(
            in EnvironmentHit hit, in WorldImpactSnapshot arrival, in WorldImpactSnapshot after, LevelTheme theme,
            bool hasTheme, out ResolvedImpact impact)
        {
            if (hit.Class == EnvironmentHitClass.Vehicle)
            {
                var vehicle = new SurfaceQuery(null, null, false, false, EnvironmentHitClass.Vehicle, theme, hasTheme);
                impact = Make(hit, _classifier.Classify(vehicle), ImpactOrigin.BulletOnVehicle);
                return true;
            }

            if (after.ImpactSerial != arrival.ImpactSerial)
            {
                var onCollider = new SurfaceQuery(after.ColliderName, after.RootName, after.HasObstacleMarker,
                    after.MarkerIsExplosive, hit.Class, theme, hasTheme);
                impact = Make(hit, _classifier.Classify(onCollider), ImpactOrigin.BulletOnCollider);
                return true;
            }

            if (hit.Class == EnvironmentHitClass.Obstacle)
            {
                var cover = new SurfaceQuery(null, null, true, false, EnvironmentHitClass.Obstacle, theme, hasTheme);
                impact = Make(hit, _classifier.Classify(cover), ImpactOrigin.BulletOnUnknownObstacle);
                return true;
            }

            bool immediate = after.ImmediateExplosions != arrival.ImmediateExplosions;
            bool deferred = false;
            if (!immediate && DeferredCredits > 0)
            {
                DeferredCredits--;
                deferred = true;
            }

            // Con una explosión inmediata sólo vale una conocida de este cuadro; si no, también una reciente (eco tardío).
            if (_deduper.IsEcho(hit.Point, hit.Time, !immediate))
            {
                EchoesSuppressedTotal++;
                impact = default;
                return false;
            }

            if (immediate || deferred)
            {
                var report = new ExplosionReport(
                    ExplosionSource.Projectile, ExplosionKind.Shell, hit.Point, Vector3.up,
                    _deduper.Settings.InferredRadius, _deduper.Settings.InferredPower01,
                    hasTheme ? _classifier.GroundFor(theme) : _classifier.Settings.DefaultKind, hasTheme, hit.Shooter,
                    EntityId.None, hit.Time);
                _deduper.Report(report);
                InferredExplosionsTotal++;
                impact = default;
                return false;
            }

            var plane = new SurfaceQuery(null, null, false, false, EnvironmentHitClass.Ground, theme, hasTheme);
            impact = Make(hit, _classifier.Classify(plane), ImpactOrigin.BulletOnGroundPlane);
            return true;
        }

        private static ResolvedImpact Make(in EnvironmentHit hit, in SurfaceResult surface, ImpactOrigin origin)
        {
            return new ResolvedImpact(hit.Shooter, hit.Point, surface.Kind, surface.Source, hit.Class, origin);
        }

        private void EnsureBaseline(in WorldImpactSnapshot snapshot)
        {
            if (_hasBaseline)
            {
                return;
            }

            _hasBaseline = true;
            _lastDeferred = snapshot.DeferredExplosions;
            _lastDropped = snapshot.DroppedExplosions;
        }

        private void UpdateDeferredCredits(in WorldImpactSnapshot snapshot)
        {
            if (snapshot.DeferredExplosions < _lastDeferred || snapshot.DroppedExplosions < _lastDropped)
            {
                // El juego reinició sus contadores (SubsystemRegistration): se vuelve a medir desde acá.
                DeferredCredits = 0;
            }
            else
            {
                int delta = (snapshot.DeferredExplosions - _lastDeferred) - (snapshot.DroppedExplosions - _lastDropped);
                DeferredCredits = Mathf.Clamp(DeferredCredits + delta, 0, MaxDeferredCredits);
            }

            _lastDeferred = snapshot.DeferredExplosions;
            _lastDropped = snapshot.DroppedExplosions;
        }
    }
}
