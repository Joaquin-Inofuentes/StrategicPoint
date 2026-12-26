// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Decide la superficie de un impacto o de un destruible <b>por prefab, ObstacleMarker y nombre de raíz</b>, nunca
    /// por material (S01, N-3: <c>MAT_Trimsheet</c> lo comparten árboles y muros). Orden:
    /// 1) marcador explosivo -> metal (el barril);
    /// 2) nombre del collider y nombre de la raíz contra la tabla: gana la palabra de nivel más alto; si empatan los
    ///    dos nombres, el del collider (es la pieza que se tocó);
    /// 3) vehículo -> metal; 4) cobertura con marcador sin nombre conocido -> respaldo de cobertura;
    /// 5) suelo -> según el tramo; 6) valor por defecto.
    /// Recuerda el resultado por nombre (los nombres se repiten), así que consultar un nombre ya visto no asigna
    /// memoria. No es seguro entre hilos (lo usa el único bucle del puente).
    /// </summary>
    public sealed class SurfaceClassifier
    {
        private readonly SurfaceRuleTable _table;
        private readonly SurfaceClassifierSettings _settings;
        private readonly Dictionary<string, SurfaceResult> _cache;
        private readonly List<string> _tokens = new List<string>(16);

        public SurfaceClassifier(SurfaceRuleTable table, SurfaceClassifierSettings settings)
        {
            _table = table ?? throw new ArgumentNullException(nameof(table));
            _settings = settings;
            _cache = new Dictionary<string, SurfaceResult>(Math.Max(16, settings.CacheCapacity), StringComparer.Ordinal);
        }

        /// <summary>Con la tabla y los valores de StrategicPoint.</summary>
        public static SurfaceClassifier CreateStrategicPoint()
        {
            return new SurfaceClassifier(SurfaceRuleTable.CreateStrategicPoint(), SurfaceClassifierSettings.Standard());
        }

        public SurfaceClassifierSettings Settings => _settings;

        /// <summary>Nombres distintos que hay en la caché.</summary>
        public int CachedNames => _cache.Count;

        /// <summary>Clasifica un impacto o un destruible.</summary>
        public SurfaceResult Classify(in SurfaceQuery query)
        {
            if (query.MarkerIsExplosive)
            {
                return new SurfaceResult(SurfaceKind.Metal, SurfaceSource.Marker, SurfaceRuleTier.Object, null);
            }

            SurfaceResult byCollider = ClassifyName(query.ColliderName);
            SurfaceResult byRoot = ClassifyName(query.RootName);
            if (byCollider.IsRule && (!byRoot.IsRule || byCollider.Tier >= byRoot.Tier))
            {
                return byCollider;
            }

            if (byRoot.IsRule)
            {
                return byRoot;
            }

            if (query.HitClass == EnvironmentHitClass.Vehicle)
            {
                return new SurfaceResult(SurfaceKind.Metal, SurfaceSource.HitClass, SurfaceRuleTier.Object, null);
            }

            if (query.HasObstacleMarker || query.HitClass == EnvironmentHitClass.Obstacle)
            {
                return new SurfaceResult(_settings.CoverFallback, SurfaceSource.Marker, SurfaceRuleTier.Structure, null);
            }

            if (query.HasTheme && query.HitClass != EnvironmentHitClass.Obstacle)
            {
                return new SurfaceResult(GroundFor(query.Theme), SurfaceSource.Theme, SurfaceRuleTier.Place, null);
            }

            return new SurfaceResult(_settings.DefaultKind, SurfaceSource.Default, SurfaceRuleTier.Place, null);
        }

        /// <summary>Superficie del suelo sin nombre en un tramo.</summary>
        public SurfaceKind GroundFor(LevelTheme theme)
        {
            switch (theme)
            {
                case LevelTheme.City:
                    return _settings.CityGround;
                case LevelTheme.Road:
                    return _settings.RoadGround;
                default:
                    return _settings.ForestGround;
            }
        }

        /// <summary>Clasifica sólo un nombre. Source = Rule si alguna palabra está en la tabla; si no, Default.</summary>
        public SurfaceResult ClassifyName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return new SurfaceResult(_settings.DefaultKind, SurfaceSource.Default, SurfaceRuleTier.Place, null);
            }

            if (_cache.TryGetValue(name, out SurfaceResult cached))
            {
                return cached;
            }

            SurfaceResult result = ClassifyTokens(name);
            if (_cache.Count >= Math.Max(16, _settings.CacheCapacity))
            {
                _cache.Clear();
            }

            _cache[name] = result;
            return result;
        }

        private SurfaceResult ClassifyTokens(string name)
        {
            _tokens.Clear();
            NameTokenizer.Tokenize(name, _tokens);
            bool found = false;
            SurfaceRule best = default;
            for (int i = 0; i < _tokens.Count; i++)
            {
                if (!_table.TryGet(_tokens[i], out SurfaceRule rule))
                {
                    continue;
                }

                // Gana el nivel más alto; si empatan, la última palabra (lo más particular del nombre).
                if (!found || rule.Tier >= best.Tier)
                {
                    best = rule;
                    found = true;
                }
            }

            return found
                ? new SurfaceResult(best.Kind, SurfaceSource.Rule, best.Tier, best.Token)
                : new SurfaceResult(_settings.DefaultKind, SurfaceSource.Default, SurfaceRuleTier.Place, null);
        }
    }
}
