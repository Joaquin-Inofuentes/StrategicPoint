// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Traduce los perfiles de Bosque, Ruta y Ciudad a los <c>LevelSegmentSettings</c> de WP-11 (clima y viento por tema,
    /// mezcla). Con los perfiles por defecto da exactamente <c>LevelSegmentSettings.CreateDefault()</c>.
    /// </summary>
    public static class SpLevelSegmentSettingsFactory
    {
        public static LevelSegmentSettings Create(in TramoProfile bosque, in TramoProfile ruta, in TramoProfile ciudad)
        {
            LevelSegmentSettings settings = LevelSegmentSettings.CreateDefault();
            settings.Forest = ToSegment(in bosque);
            settings.Road = ToSegment(in ruta);
            settings.City = ToSegment(in ciudad);
            settings.BlendSeconds = bosque.BlendSeconds > 0f ? bosque.BlendSeconds : LevelSegmentSettings.DefaultBlendSecondsValue;
            return settings.Resolved();
        }

        public static SegmentProfile ToSegment(in TramoProfile profile)
        {
            return new SegmentProfile(profile.Precipitation, profile.Precipitation01, profile.WindDirection, profile.WindSpeed,
                profile.Gustiness01);
        }
    }
}
