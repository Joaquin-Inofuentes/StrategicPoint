// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Lo que el adaptador sabe del objeto tocado, ya leído del juego: nombres (no materiales), si tiene
    /// ObstacleMarker y si ese marcador es explosivo, la clase del impacto y el tramo del nivel.
    /// </summary>
    public readonly struct SurfaceQuery
    {
        /// <summary>Nombre del objeto del collider tocado (puede ser una pieza hija: "Vidrio", "Techo"). Puede ser null.</summary>
        public readonly string ColliderName;

        /// <summary>Nombre de la raíz de la instancia de prefab (<c>P_Mod_Muro_Recto (12)</c>). Puede ser null.</summary>
        public readonly string RootName;

        /// <summary>true si el objeto (o un padre) tiene ObstacleMarker.</summary>
        public readonly bool HasObstacleMarker;

        /// <summary>ObstacleMarker.EsExplosivo (el barril).</summary>
        public readonly bool MarkerIsExplosive;

        /// <summary>Clase del impacto que informó el juego.</summary>
        public readonly EnvironmentHitClass HitClass;

        /// <summary>Tramo del nivel (decide el suelo sin nombre). Sólo vale si <see cref="HasTheme"/>.</summary>
        public readonly LevelTheme Theme;

        public readonly bool HasTheme;

        public SurfaceQuery(
            string colliderName, string rootName, bool hasObstacleMarker, bool markerIsExplosive,
            EnvironmentHitClass hitClass, LevelTheme theme, bool hasTheme)
        {
            ColliderName = colliderName;
            RootName = rootName;
            HasObstacleMarker = hasObstacleMarker;
            MarkerIsExplosive = markerIsExplosive;
            HitClass = hitClass;
            Theme = theme;
            HasTheme = hasTheme;
        }

        /// <summary>Consulta sólo por nombre de raíz o de prefab (sin collider, marcador ni tramo).</summary>
        public static SurfaceQuery ForPrefab(string rootName)
        {
            return new SurfaceQuery(null, rootName, false, false, EnvironmentHitClass.Unknown, LevelTheme.Forest, false);
        }
    }
}
