// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra (loop de 12 s), en el corredor de pilares del diorama:
    /// <list type="bullet">
    /// <item>0 s: bosque con llovizna (lluvia 0,35, inmediato) y viento de 4 m/s.</item>
    /// <item>3,8 s: granada de fragmentación soltada a 0,196 m en el ancla "Explosion": estalla a 4,0 s (pico de polvo).</item>
    /// <item>6,0 s: pasa a ciudad con ceniza (0,6) en 2 s; el tema cambia a la mitad.</item>
    /// <item>10,0 s: vuelve al bosque con llovizna en 1,5 s.</item>
    /// </list>
    /// Sólo publica comandos de dominio. La granada necesita GrenadeModel en la estación (ver el builder).
    /// </summary>
    public sealed class Pp02_AtmosferaGuerraScenario : TimelineScenario
    {
        public const string ExplosionAnchor = "Explosion";
        public const float DropHeight = 0.196f;
        public const float RainIntensity = 0.35f;
        public const float AshIntensity = 0.6f;

        private Vector3 _explosion;

        protected override void Build()
        {
            _explosion = Context.Anchors.Position(ExplosionAnchor);
            At(0f, () =>
            {
                Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, RainIntensity, 0f));
                Context.Domain.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0.35f).normalized, 4f, 0.3f));
            });
            At(3.8f, Drop);
            At(6f, () => Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, AshIntensity, 2f)));
            At(10f, () => Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, RainIntensity, 1.5f)));
        }

        protected override void OnInteraction()
        {
            Drop();
        }

        private void Drop()
        {
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, _explosion + Vector3.up * DropHeight, Vector3.zero,
                GrenadeKind.Fragmentation, 3f));
        }
    }
}
