// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Perfil de efectos de un tramo (anexo B SP, 2; anexo E SP, 3.1 capa 2), como asset editable:
    /// <c>Data/Game/Profiles/LevelEffectProfile_{Bosque,Ruta,Ciudad,Aldea,Tutorial,Showcase}.asset</c>. Clima y viento van
    /// al <c>LevelSegmentModel</c> de WP-11 (que publica <c>WeatherChangeRequested</c>/<c>WindChangeRequested</c> con la mezcla
    /// de 4 s); las categorías de outline, al <c>SpOutlineLinker</c>. Los valores por defecto son los de
    /// <see cref="TramoProfiles"/> (los mismos del modelo de WP-11 para clima y viento).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Juego/Perfil de tramo", fileName = "LevelEffectProfile_")]
    public sealed class LevelEffectProfile : ScriptableObject
    {
        [Tooltip("Bosque, Ruta, Ciudad, Aldea, Tutorial o Showcase.")]
        public string ProfileName = "Bosque";

        public SegmentMask Segment = SegmentMask.Bosque;

        public LevelTheme Theme = LevelTheme.Forest;

        [Header("Clima (EX-06) y viento")]
        public PrecipitationKind Precipitation = PrecipitationKind.Rain;

        [Range(0f, 1f)] public float Precipitation01 = 0.35f;

        public Vector3 WindDirection = new Vector3(0.8f, 0f, 0.6f);

        [Min(0f)] public float WindSpeed = 5f;

        [Range(0f, 1f)] public float Gustiness01 = 0.6f;

        [Header("Efectos del tramo")]
        [Tooltip("Viento en el follaje (SH-TR-01). Sólo Cuarteles: en Ruta los árboles son TreeInstance.")]
        public bool FoliageWind = true;

        [Tooltip("Niebla y humo de pantalla (PP-02). Apagado en Ruta (polvo nativo).")]
        public bool Fog = true;

        [Tooltip("Fuego que se propaga (EX-02).")]
        public bool FireSpread = true;

        [Header("Outline (SH-EL-01)")]
        [Tooltip("Bits de OutlineCategory (1 << valor).")]
        public int OutlineCategories = OutlineCategoryMask.All;

        [Min(0f)] public float OutlineMaxDistance = 60f;

        [Header("Presupuesto")]
        [Range(0f, 1f)] public float ParticleBudget01 = 1f;

        [Min(0f)] public float BlendSeconds = 4f;

        /// <summary>Los valores como dato puro.</summary>
        public TramoProfile ToProfile()
        {
            return new TramoProfile(string.IsNullOrEmpty(ProfileName) ? name : ProfileName, Segment, Theme, Precipitation,
                Precipitation01, WindDirection, WindSpeed, Gustiness01, FoliageWind, Fog, FireSpread, OutlineCategories,
                OutlineMaxDistance, ParticleBudget01, BlendSeconds);
        }

        /// <summary>Copia los valores de un perfil puro (herramienta del editor).</summary>
        public void CopyFrom(in TramoProfile profile)
        {
            ProfileName = profile.Name;
            Segment = profile.Segment;
            Theme = profile.Theme;
            Precipitation = profile.Precipitation;
            Precipitation01 = profile.Precipitation01;
            WindDirection = profile.WindDirection;
            WindSpeed = profile.WindSpeed;
            Gustiness01 = profile.Gustiness01;
            FoliageWind = profile.FoliageWind;
            Fog = profile.Fog;
            FireSpread = profile.FireSpread;
            OutlineCategories = profile.OutlineCategories;
            OutlineMaxDistance = profile.OutlineMaxDistance;
            ParticleBudget01 = profile.ParticleBudget01;
            BlendSeconds = profile.BlendSeconds;
        }
    }
}
