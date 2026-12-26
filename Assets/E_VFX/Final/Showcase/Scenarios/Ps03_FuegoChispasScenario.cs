// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de PS-03 (loop de 8 s, ficha 18). Sólo publica comandos de dominio:
    /// <list type="bullet">
    /// <item>0,0 viento calmo.</item>
    /// <item>0,3 una incendiaria cae 5 cm sobre el ancla "Fuego": el GrenadeModel la hace estallar al tocar el piso
    /// (~0,4 s) y abre el área de fuego (radio 1,2 m y 6 s con los ajustes de la estación) -> FireAreaStarted.</item>
    /// <item>3,0 ráfaga de viento hacia +X: las llamas se inclinan y el humo se va de costado.</item>
    /// <item>~6,4 el GrenadeModel cierra el área (FireAreaEnded): emisión 0, el humo persiste hasta el reinicio.</item>
    /// </list>
    /// </summary>
    public sealed class Ps03_FuegoChispasScenario : TimelineScenario
    {
        public const string FireAnchor = "Fuego";
        public const float CalmSeconds = 0f;
        public const float ThrowSeconds = 0.3f;
        public const float GustSeconds = 3f;
        public const float DropHeight = 0.05f;
        public const float FuseSeconds = 3f;

        public static readonly Vector3 CalmDirection = new Vector3(1f, 0f, 0.2f);
        public const float CalmSpeed = 0.8f;
        public static readonly Vector3 GustDirection = new Vector3(1f, 0f, 0.3f);
        public const float GustSpeed = 6f;
        public const float GustGustiness = 0.6f;

        protected override void Build()
        {
            At(CalmSeconds, Calm);
            At(ThrowSeconds, Throw);
            At(GustSeconds, Gust);
        }

        private Vector3 FirePoint()
        {
            IStationAnchors anchors = Context.Anchors;
            if (anchors == null)
            {
                return Vector3.zero;
            }

            return anchors.Has(FireAnchor) ? anchors.Position(FireAnchor) : anchors.Center;
        }

        private void Calm()
        {
            Context.Domain.Publish(new WindChangeRequested(CalmDirection, CalmSpeed, 0.1f));
        }

        private void Throw()
        {
            Vector3 origin = FirePoint() + new Vector3(0f, DropHeight, 0f);
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, origin, Vector3.zero, GrenadeKind.Incendiary, FuseSeconds));
        }

        private void Gust()
        {
            Context.Domain.Publish(new WindChangeRequested(GustDirection, GustSpeed, GustGustiness));
        }
    }
}
