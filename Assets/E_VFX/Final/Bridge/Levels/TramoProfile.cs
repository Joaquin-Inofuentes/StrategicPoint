// VFXFinal · WP-25 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Perfil de efectos de un tramo (anexo B SP, 2; anexo E SP, 3.1 capa 2), como datos puros. El asset
    /// <c>LevelEffectProfile_*</c> (Integration/SP) se arma con estos valores y alimenta el <c>LevelSegmentModel</c> de
    /// WP-11 (clima y viento) y el filtro de outline por tramo.
    /// </summary>
    public readonly struct TramoProfile
    {
        /// <summary>Nombre del perfil ("Bosque", "Ruta", "Ciudad", "Aldea", "Tutorial", "Showcase").</summary>
        public readonly string Name;

        /// <summary>Tramo (None para Aldea, Tutorial y Showcase).</summary>
        public readonly SegmentMask Segment;

        public readonly LevelTheme Theme;

        /// <summary>Precipitación del tramo (EX-06).</summary>
        public readonly PrecipitationKind Precipitation;

        public readonly float Precipitation01;

        /// <summary>Viento global (humo, ceniza, bengalas).</summary>
        public readonly Vector3 WindDirection;

        public readonly float WindSpeed;

        public readonly float Gustiness01;

        /// <summary>Viento en el follaje (SH-TR-01): sólo donde hay árboles que se pueden cambiar (Cuarteles).</summary>
        public readonly bool FoliageWind;

        /// <summary>Niebla y humo de pantalla (PP-02).</summary>
        public readonly bool Fog;

        /// <summary>Fuego que se propaga (EX-02).</summary>
        public readonly bool FireSpread;

        /// <summary>Categorías de outline del tramo (<see cref="OutlineCategoryMask"/>).</summary>
        public readonly int OutlineCategories;

        /// <summary>Distancia máxima del outline en metros.</summary>
        public readonly float OutlineMaxDistance;

        /// <summary>Presupuesto de partículas del tramo (1 = 100 %).</summary>
        public readonly float ParticleBudget01;

        /// <summary>Duración de la mezcla al cambiar de tramo.</summary>
        public readonly float BlendSeconds;

        public TramoProfile(string name, SegmentMask segment, LevelTheme theme, PrecipitationKind precipitation,
            float precipitation01, Vector3 windDirection, float windSpeed, float gustiness01, bool foliageWind, bool fog,
            bool fireSpread, int outlineCategories, float outlineMaxDistance, float particleBudget01, float blendSeconds)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Segment = segment;
            Theme = theme;
            Precipitation = precipitation;
            Precipitation01 = precipitation01;
            WindDirection = windDirection;
            WindSpeed = windSpeed;
            Gustiness01 = gustiness01;
            FoliageWind = foliageWind;
            Fog = fog;
            FireSpread = fireSpread;
            OutlineCategories = outlineCategories;
            OutlineMaxDistance = outlineMaxDistance;
            ParticleBudget01 = particleBudget01;
            BlendSeconds = blendSeconds;
        }
    }
}
