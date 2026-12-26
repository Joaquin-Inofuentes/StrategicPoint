// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de SH-OP-02 (10 s): el terreno arranca seco; a 1,5 s se pide lluvia de bosque (el suelo se moja y
    /// aparecen charcos con ondas) y a 6,0 s ceniza de ciudad (la lluvia se corta, la ceniza cubre lo plano). Sólo
    /// publica comandos de dominio (el clima es del ámbito: no hay entidades).
    /// </summary>
    public sealed class ShOp02_TerrenoBosqueScenario : TimelineScenario
    {
        public const float RainAt = 1.5f;
        public const float AshAt = 6.0f;
        public const float BlendSeconds = 2f;
        public const float RainIntensity = 1f;
        public const float AshIntensity = 0.8f;

        protected override void Build()
        {
            At(RainAt, () => Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, RainIntensity, BlendSeconds)));
            At(AshAt, () => Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, AshIntensity, BlendSeconds)));
        }
    }
}
