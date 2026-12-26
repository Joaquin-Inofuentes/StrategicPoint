// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// EX-04 · Carril de tiro: desde el ancla "Boca" (el arma, a la izquierda y adelante) hacia la placa del ancla
    /// "Placa" (a la derecha, al fondo). Tres ráfagas de 5 disparos, uno cada 0,08 s, a 32 m/s (cámara lenta: a
    /// velocidad real una trazadora cruzaría el carril en un cuadro). BallisticsModel en modo Hitscan con
    /// <c>TracerEvery = 1</c> resuelve cada <see cref="ShotFired"/> contra la placa (una entidad del MockWorld) y publica
    /// la trazadora. Las ráfagas arrancan a 0,3, 1,4 y 2,5 s: a 1,6 s (captura) hay tres trazos en vuelo a la vez.
    /// </summary>
    public sealed class Ex04_TrazadorasScenario : TimelineScenario
    {
        /// <summary>Ancla del arma (origen de los disparos).</summary>
        public const string MuzzleAnchor = "Boca";

        /// <summary>Ancla (y clave de entidad) de la placa del fondo del carril.</summary>
        public const string PlateAnchor = "Placa";

        /// <summary>Radio de la esfera que representa la placa en el MockWorld (m).</summary>
        public const float PlateRadius = 0.6f;

        /// <summary>Velocidad de las balas (m/s): cámara lenta para que el trazo se vea.</summary>
        public const float ShotSpeed = 32f;

        /// <summary>Separación entre disparos de una ráfaga (s).</summary>
        public const float ShotInterval = 0.08f;

        public const int ShotsPerBurst = 5;

        /// <summary>Dispersión del punto apuntado sobre la placa (m, en X e Y).</summary>
        public const float AimJitterMeters = 0.08f;

        /// <summary>Comienzo de cada ráfaga (s).</summary>
        public static readonly float[] BurstStarts = { 0.3f, 1.4f, 2.5f };

        private Vector3 _muzzle;
        private Vector3 _target;

        protected override void Build()
        {
            EntityId plate = Context.World.AddEntity(EntityKind.Prop, PlateAnchor, PlateRadius);
            Context.World.SetSurfaceAt(PlateAnchor, SurfaceKind.Metal);
            _muzzle = Context.Anchors.Position(MuzzleAnchor);
            _target = Context.World.PositionOf(plate);

            for (int b = 0; b < BurstStarts.Length; b++)
            {
                for (int i = 0; i < ShotsPerBurst; i++)
                {
                    At(BurstStarts[b] + i * ShotInterval, Shoot);
                }
            }
        }

        /// <summary>E o clic: una ráfaga más (la estación no es interactiva, pero la acción principal se repite igual).</summary>
        protected override void OnInteraction()
        {
            for (int i = 0; i < ShotsPerBurst; i++)
            {
                Context.Scheduler.After(i * ShotInterval, Shoot);
            }
        }

        private void Shoot()
        {
            var aim = new Vector3(
                _target.x + Context.Random.Range(-AimJitterMeters, AimJitterMeters),
                _target.y + Context.Random.Range(-AimJitterMeters, AimJitterMeters),
                _target.z);
            Vector3 direction = aim - _muzzle;
            if (direction.sqrMagnitude < 1e-6f)
            {
                return;
            }

            Context.Domain.Publish(new ShotFired(EntityId.None, _muzzle, direction.normalized, ShotSpeed, 0f));
        }
    }
}
