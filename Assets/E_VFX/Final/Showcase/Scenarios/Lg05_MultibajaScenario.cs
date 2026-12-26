// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de LG-05 (loop de 10 s, arena interactiva): tres maniquíes enemigos y una granada del jugador. A los
    /// 0,8 s la granada los voltea con 0,1 s de diferencia; el escenario hace de sonda de la racha del juego y publica
    /// <c>MultiKillObserved</c> con 2 y después con 3 (como sube el conteo de <c>RachaDeBajas</c> dentro de su ventana):
    /// StreakMirrorModel → <c>MultiKill</c> 2 y 3 → controller → dos estelas, después la tercera, y "TRIPLE BAJA". A los 5 s,
    /// una doble baja de dos disparos. E o clic: otra granada contra tres maniquíes nuevos.
    /// </summary>
    public sealed class Lg05_MultibajaScenario : TimelineScenario
    {
        public const string ShooterAnchor = "Tirador";

        /// <summary>Anclas de los pies de los tres maniquíes.</summary>
        public static readonly string[] TargetAnchors = { "Maniqui0", "Maniqui1", "Maniqui2" };

        public const float GrenadeSeconds = 0.8f;
        public const float KillSpacingSeconds = 0.1f;
        public const float ProbeDelaySeconds = 0.15f;
        public const float DoubleKillSeconds = 5f;
        public const float LethalDamage = 500f;
        public const float EnemyHealth = 100f;

        private readonly EntityId[] _wave = new EntityId[3];
        private EntityId _player;

        protected override void Build()
        {
            _player = Context.World.AddEntity(EntityKind.Player, ShooterAnchor, 0.3f);
            Context.Domain.Publish(new PlayerEntityChanged(EntityId.None, _player));
            SpawnWave();

            for (int i = 0; i < 3; i++)
            {
                int index = i;
                At(GrenadeSeconds + KillSpacingSeconds * i, () => Kill(_wave[index], DamageKind.Explosion));
            }

            At(GrenadeSeconds + KillSpacingSeconds + ProbeDelaySeconds, () => Observe(2));
            At(GrenadeSeconds + KillSpacingSeconds * 2f + ProbeDelaySeconds, () => Observe(3));

            At(DoubleKillSeconds - 0.5f, SpawnWave);
            At(DoubleKillSeconds, () => Kill(_wave[0], DamageKind.Bullet));
            At(DoubleKillSeconds + 0.35f, () => Kill(_wave[2], DamageKind.Bullet));
            At(DoubleKillSeconds + 0.35f + ProbeDelaySeconds, () => Observe(2));
        }

        protected override void OnInteraction()
        {
            SpawnWave();
            for (int i = 0; i < 3; i++)
            {
                Kill(_wave[i], DamageKind.Explosion);
            }

            Observe(2);
            Observe(3);
        }

        private void SpawnWave()
        {
            for (int i = 0; i < 3; i++)
            {
                string anchor = TargetAnchors[i];
                _wave[i] = Context.World.AddEntity(EntityKind.Enemy, anchor, 0.35f);
                Context.Domain.Publish(new EntitySpawned(_wave[i], EntityKind.Enemy, EnemyHealth, Context.Anchors.Position(anchor)));
            }
        }

        private void Kill(EntityId target, DamageKind kind)
        {
            Vector3 feet = Context.World.PositionOf(target);
            Vector3 point = feet + Vector3.up * 1.1f;
            Vector3 direction = point - Context.World.PositionOf(_player);
            direction = direction.sqrMagnitude > 1e-8f ? direction.normalized : Context.Anchors.Forward;
            Context.Domain.Publish(new DamageRequested(target, LethalDamage, kind, point, direction, feet, _player));
        }

        private void Observe(int count)
        {
            Vector3 center = Context.Anchors.Position(TargetAnchors[1]);
            Context.Domain.Publish(new MultiKillObserved(_player, count, center));
        }
    }
}
