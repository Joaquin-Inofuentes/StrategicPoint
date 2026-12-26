// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Recetas de comandos que desbloquean cada uno de los doce logros pasando por los modelos reales de WP-11
    /// (<c>HitAttributionModel</c>, <c>StreakMirrorModel</c>, <c>ObjectiveMirrorModel</c>, <c>DestructibleMirrorModel</c>
    /// y <c>AchievementModel</c>). Son los mismos comandos que publica el puente del juego (WP-13); la prueba
    /// <c>Lg09_MedallaLogroTests.EveryRecipe_UnlocksItsAchievement_ThroughTheRealModels</c> las ata a esos modelos.
    /// <para>Cada receta usa ids de entidad propios a partir de <paramref name="serial"/> (no se pisan entre vueltas) y
    /// supone que el jugador ya se anunció con <see cref="AnnouncePlayer"/>.</para>
    /// </summary>
    public static class Lg09_AchievementRecipes
    {
        /// <summary>Id del jugador en la estación.</summary>
        public static readonly EntityId Player = new EntityId(1);

        /// <summary>Primer id de entidad de las recetas (lejos de los del MockWorld).</summary>
        public const int FirstEntityId = 5000;

        /// <summary>Ids que puede usar una receta.</summary>
        public const int IdsPerRecipe = 40;

        /// <summary>Anuncia el jugador (lo necesitan la atribución de bajas y los filtros de "es del jugador").</summary>
        public static void AnnouncePlayer(IDomainBus bus)
        {
            bus.Publish(new PlayerEntityChanged(EntityId.None, Player));
        }

        /// <summary>Vacía la máscara de logros del modelo (como "Reiniciar logros"): permite repetirlos en cada vuelta.</summary>
        public static void ResetUnlocked(IDomainBus bus)
        {
            bus.Publish(new AchievementProfileLoaded(0));
        }

        /// <summary>Publica los comandos que desbloquean <paramref name="id"/>.</summary>
        public static void Publish(IDomainBus bus, AchievementId id, int serial, Vector3 origin)
        {
            int baseId = FirstEntityId + (serial < 0 ? 0 : serial) * IdsPerRecipe;
            switch (id)
            {
                case AchievementId.PrimeraSangre:
                    Kill(bus, baseId, origin + new Vector3(0f, 0f, 6f), false, DamageKind.Bullet);
                    break;
                case AchievementId.Tirador:
                    for (int i = 0; i < 5; i++)
                    {
                        Kill(bus, baseId + i, origin + new Vector3(i - 2f, 0f, 8f), true, DamageKind.Bullet);
                    }

                    break;
                case AchievementId.Furia:
                    bus.Publish(new StreakObserved(Player, 5, true, 8f));
                    break;
                case AchievementId.DobleBaja:
                    bus.Publish(new MultiKillObserved(Player, 2, origin + new Vector3(0f, 0f, 6f)));
                    break;
                case AchievementId.TripleBaja:
                    bus.Publish(new MultiKillObserved(Player, 3, origin + new Vector3(0f, 0f, 6f)));
                    break;
                case AchievementId.Granadero:
                    Vector3 blast = origin + new Vector3(0f, 0f, 7f);
                    bus.Publish(new ExplosionObserved(ExplosionSource.HandGrenade, ExplosionKind.Grenade, blast, Vector3.up, 5f, 1f,
                        SurfaceKind.Dirt, Player, new EntityId(baseId + 30)));
                    Kill(bus, baseId, blast + new Vector3(1f, 0f, 0f), false, DamageKind.Explosion);
                    Kill(bus, baseId + 1, blast + new Vector3(-1f, 0f, 0.5f), false, DamageKind.Explosion);
                    break;
                case AchievementId.Demoledor:
                    for (int i = 0; i < 10; i++)
                    {
                        Vector3 p = origin + new Vector3(i - 4.5f, 0f, 9f);
                        bus.Publish(new DestructibleObserved(new EntityId(baseId + i), DestructibleChange.Collapsed, 1, 1, 0f,
                            SurfaceKind.Wood, p, Vector3.forward, DamageKind.Explosion, Player));
                    }

                    break;
                case AchievementId.Apagon:
                    SubObjective(bus, SubObjectiveKind.Generator, baseId, origin);
                    break;
                case AchievementId.Derribatorres:
                    for (int i = 0; i < 3; i++)
                    {
                        SubObjective(bus, SubObjectiveKind.Tower, baseId + i, origin + new Vector3(i * 3f, 0f, 0f));
                    }

                    break;
                case AchievementId.Cazatanques:
                    bus.Publish(new ExplosionObserved(ExplosionSource.Vehicle, ExplosionKind.Barrel, origin + new Vector3(0f, 0f, 10f),
                        Vector3.up, 6f, 1f, SurfaceKind.Metal, Player, new EntityId(baseId)));
                    break;
                case AchievementId.Medico:
                    for (int i = 0; i < 3; i++)
                    {
                        SubObjective(bus, SubObjectiveKind.Revive, baseId + i, origin + new Vector3(i, 0f, 2f));
                    }

                    break;
                case AchievementId.Veterano:
                    bus.Publish(new ObjectivePhaseObserved(MissionTrack.Operation, 9, 8, 21, 5, ObjectiveKind.Survive,
                        PhaseOutcome.InProgress, LevelTheme.City, false, origin, true, 0, 0, 0f));
                    bus.Publish(new ObjectivePhaseObserved(MissionTrack.Operation, 10, 9, 21, 5, ObjectiveKind.Survive,
                        PhaseOutcome.Victory, LevelTheme.City, false, origin, true, 0, 0, 0f));
                    break;
            }
        }

        private static void Kill(IDomainBus bus, int victim, Vector3 position, bool headshot, DamageKind cause)
        {
            var target = new EntityId(victim);
            Vector3 point = position + Vector3.up * (headshot ? 1.7f : 1.2f);
            if (headshot)
            {
                bus.Publish(new HitZoneResolved(Player, target, HitZone.Head, point, Vector3.forward, 10f));
            }

            bus.Publish(new DamageObserved(target, EntityKind.Enemy, Player, 100f, 1f, 0f, cause, point, Vector3.forward));
            bus.Publish(new DeathObserved(target, EntityKind.Enemy, Player, cause, headshot, position, Vector3.forward));
        }

        private static void SubObjective(IDomainBus bus, SubObjectiveKind kind, int subject, Vector3 position)
        {
            bus.Publish(new SubObjectiveObserved(kind, SubObjectiveStage.Completed, new EntityId(subject), Player, 0, position));
        }
    }
}
