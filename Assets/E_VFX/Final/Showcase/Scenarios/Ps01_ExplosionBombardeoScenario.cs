// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de PS-01 (loop de 8 s, tarima de tierra con una vara de 3 m). Al empezar pide un bombardeo de un solo
    /// proyectil sobre el ancla "Impacto": con la copia del BombardmentModel de la estación (primer impacto a 0,8 s)
    /// explota a los 0,8 s sobre tierra con potencia 1. A los 4,15 s suelta una granada de fragmentación 0,6 m sobre el
    /// parche de concreto (ancla "Granada", 1,5 m a la derecha): toca el piso y explota a los 4,5 s con potencia 0,5.
    /// Ola 5 (REV-B §16): a los 0,1 s pide el mismo viento que EC-01 (3 m/s hacia la derecha y un poco al fondo): la
    /// columna de humo se inclina y en el final (7,8 s) se ve la de la granada, que sigue humeando hasta 7,7 s.
    /// Sólo publica comandos de dominio; los modelos publican ExplosionOccurred y el controller el cue.
    /// </summary>
    public sealed class Ps01_ExplosionBombardeoScenario : TimelineScenario
    {
        public const string ImpactAnchor = "Impacto";
        public const string GrenadeAnchor = "Granada";

        /// <summary>Cuándo se pide el viento (lo atiende el WindModel de la estación; tarda ~1,5 s en llegar a su velocidad).</summary>
        public const float WindAt = 0.1f;

        /// <summary>Dirección local del viento (x a la derecha, z al fondo), la misma de EC-01.</summary>
        public static readonly Vector3 WindLocalDirection = new Vector3(1f, 0f, 0.3f);

        /// <summary>Velocidad pedida (m/s; WindCue = velocidad / 10, el humo de PS-01 corre a ~1,3 m/s) y ráfagas.</summary>
        public const float WindSpeed = 3f;

        public const float WindGustiness = 0.3f;

        /// <summary>Segundos hasta el impacto del proyectil (lo fija la copia del BombardmentModel de la estación).</summary>
        public const float ShellImpactSeconds = 0.8f;

        public const float GrenadeExplosionSeconds = 4.5f;

        /// <summary>Altura (m) desde la que cae la granada.</summary>
        public const float GrenadeDropHeight = 0.6f;

        /// <summary>Gravedad del GrenadeModel por defecto.</summary>
        public const float GrenadeGravity = 9.81f;

        /// <summary>Cuándo se suelta la granada: la caída de 0,6 m dura sqrt(2h/g) = 0,35 s.</summary>
        public static float GrenadeDropSeconds => GrenadeExplosionSeconds - Mathf.Sqrt(2f * GrenadeDropHeight / GrenadeGravity);

        /// <summary>Radio del pedido: casi cero para que el proyectil caiga en el ancla (0 tomaría el radio por defecto).</summary>
        public const float BombardmentRadius = 0.01f;

        public const int BombardmentSeed = 16;

        protected override void Build()
        {
            Context.World.SetSurfaceAt(GrenadeAnchor, SurfaceKind.Concrete);
            Context.Domain.Publish(new BombardmentRequested(Context.Anchors.Position(ImpactAnchor), BombardmentRadius, 1, 0f, BombardmentSeed));
            At(WindAt, RequestWind);
            At(GrenadeDropSeconds, DropGrenade);
        }

        private void RequestWind()
        {
            Vector3 forward = Context.Anchors.Forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;
            Vector3 direction = right * WindLocalDirection.x + Vector3.up * WindLocalDirection.y + forward * WindLocalDirection.z;
            Context.Domain.Publish(new WindChangeRequested(direction, WindSpeed, WindGustiness));
        }

        protected override void OnInteraction()
        {
            // Sin interacción en la ficha; E pide otro proyectil en el mismo punto (útil para mirar de cerca).
            Context.Domain.Publish(new BombardmentRequested(Context.Anchors.Position(ImpactAnchor), BombardmentRadius, 1, 0f,
                BombardmentSeed + Context.Random.Range(1, 1000)));
        }

        private void DropGrenade()
        {
            Vector3 origin = Context.Anchors.Position(GrenadeAnchor) + new Vector3(0f, GrenadeDropHeight, 0f);
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, origin, Vector3.zero, GrenadeKind.Fragmentation, 5f));
        }
    }
}
