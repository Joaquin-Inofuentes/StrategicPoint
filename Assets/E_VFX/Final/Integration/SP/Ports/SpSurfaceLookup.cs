// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Superficie por prefab (S01, N-3; contrato v2-SP, 3) leída del juego para <see cref="SurfaceClassifier"/> (WP-12):
    /// nombre del collider, de su raíz y si tiene <c>ObstacleMarker</c> (y si es explosivo). Los nombres se leen una vez
    /// por collider o marcador y se guardan (leer <c>name</c> asigna un string en cada llamada). Lleva el tramo actual
    /// (Bosque, Ruta, Ciudad), que fija la superficie del plano del suelo. También arma la foto de los estáticos de
    /// <c>SP.Combat.Projectile</c> que necesita <see cref="EnvironmentHitCorrelator"/> (W12, PED-W12-01). Se vacía al
    /// desarmar el puente.
    /// </summary>
    public sealed class SpSurfaceLookup
    {
        private struct Names
        {
            public string Collider;
            public string Root;
            public bool HasMarker;
            public bool Explosive;
        }

        private readonly SurfaceClassifier _classifier;
        private readonly Dictionary<Collider, Names> _colliders = new Dictionary<Collider, Names>(256);
        private readonly Dictionary<Component, SurfaceKind> _markers = new Dictionary<Component, SurfaceKind>(256);
        private int _lastSerial = int.MinValue;
        private Names _lastNames;

        public SpSurfaceLookup(SurfaceClassifier classifier)
        {
            _classifier = classifier ?? throw new ArgumentNullException(nameof(classifier));
        }

        public SurfaceClassifier Classifier => _classifier;

        /// <summary>Tramo actual (lo fija la sonda de fase o la escena).</summary>
        public LevelTheme Theme { get; private set; }

        /// <summary>false hasta saber el tramo.</summary>
        public bool HasTheme { get; private set; }

        /// <summary>Superficie del suelo del tramo actual.</summary>
        public SurfaceKind Ground => HasTheme ? _classifier.GroundFor(Theme) : _classifier.Settings.DefaultKind;

        public void SetTheme(LevelTheme theme)
        {
            Theme = theme;
            HasTheme = true;
        }

        /// <summary>Superficie de un collider del juego.</summary>
        public SurfaceKind Classify(Collider collider, EnvironmentHitClass hitClass)
        {
            if (collider == null)
            {
                return Ground;
            }

            Names names = NamesOf(collider);
            var query = new SurfaceQuery(names.Collider, names.Root, names.HasMarker, names.Explosive, hitClass, Theme, HasTheme);
            return _classifier.Classify(in query).Kind;
        }

        /// <summary>Material de un obstáculo por su prefab (raíz), como pide PED-W12-01 para <c>DestructibleObserved</c>.</summary>
        public SurfaceKind ClassifyMarker(global::SP.Presentation.ObstacleMarker marker)
        {
            if (marker == null)
            {
                return Ground;
            }

            if (_markers.TryGetValue(marker, out SurfaceKind kind))
            {
                return kind;
            }

            var query = new SurfaceQuery(null, marker.transform.root.name, true, marker.EsExplosivo, EnvironmentHitClass.Obstacle,
                Theme, HasTheme);
            kind = _classifier.Classify(in query).Kind;
            _markers.Add(marker, kind);
            return kind;
        }

        /// <summary>
        /// Foto de los estáticos de <c>Projectile</c> (<c>Combat/Projectile.cs:453-455</c> y <c>:1063-1065</c>). Los
        /// nombres del collider se leen sólo si la serie avanzó (PED-W12-01).
        /// </summary>
        public WorldImpactSnapshot SnapshotOfGame()
        {
            int serial = global::SP.Combat.Projectile.SerieDeImpactosDelMundo;
            if (serial != _lastSerial)
            {
                _lastSerial = serial;
                _lastNames = NamesOf(global::SP.Combat.Projectile.UltimoColliderDelMundo);
            }

            return new WorldImpactSnapshot(serial, _lastNames.Collider, _lastNames.Root, _lastNames.HasMarker, _lastNames.Explosive,
                global::SP.Combat.Projectile.ExplosionesConEfectoInmediato, global::SP.Combat.Projectile.ExplosionesDiferidas,
                global::SP.Combat.Projectile.ExplosionesSinEfectoPorCola);
        }

        /// <summary>
        /// Punto de la última bala que pegó en el mundo (<c>Projectile.UltimoPuntoDelMundo</c>, <c>:455</c>) si su collider
        /// (<c>UltimoColliderDelMundo</c>, <c>:454</c>, fijado en <c>:611</c>) es de <paramref name="target"/>; si no,
        /// <paramref name="fallback"/>. Compara por jerarquía: sirve aunque el objeto ya esté apagado (derrumbado).
        /// </summary>
        public static Vector3 LastWorldHitOn(Component target, Vector3 fallback)
        {
            Collider last = global::SP.Combat.Projectile.UltimoColliderDelMundo;
            if (target != null && last != null && last.transform.IsChildOf(target.transform))
            {
                return global::SP.Combat.Projectile.UltimoPuntoDelMundo;
            }

            return fallback;
        }

        /// <summary>Suma de los contadores de explosión de <c>Projectile</c> (cambia en el cuadro de cada <c>ExplodeAt</c>).</summary>
        public static int ExplosionCounter()
        {
            return global::SP.Combat.Projectile.ExplosionesConEfectoInmediato + global::SP.Combat.Projectile.ExplosionesDiferidas
                + global::SP.Combat.Projectile.ExplosionesSinEfectoPorCola;
        }

        /// <summary>Olvida los nombres guardados (se desarma el puente o cambia la escena).</summary>
        public void Clear()
        {
            _colliders.Clear();
            _markers.Clear();
            _lastSerial = int.MinValue;
            _lastNames = default;
        }

        private Names NamesOf(Collider collider)
        {
            if (collider == null)
            {
                return default;
            }

            if (_colliders.TryGetValue(collider, out Names names))
            {
                return names;
            }

            var marker = collider.GetComponentInParent<global::SP.Presentation.ObstacleMarker>();
            names = new Names
            {
                Collider = collider.name,
                Root = collider.transform.root.name,
                HasMarker = marker != null,
                Explosive = marker != null && marker.EsExplosivo,
            };
            _colliders.Add(collider, names);
            return names;
        }
    }
}
