// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// Banco de pruebas de los modelos del juego: bus de dominio real, reloj manual, planificador y registro; ayudas
    /// para publicar los comandos del puente con valores razonables. Sin escena.
    /// </summary>
    public sealed class ModelRig : IDisposable
    {
        public readonly ListLog Log = new ListLog();
        public readonly DomainBus Bus;
        public readonly ManualClock Clock = new ManualClock();
        public readonly Scheduler Scheduler;
        public readonly FactLog Facts;

        public ModelRig()
        {
            Bus = new DomainBus(Log);
            Scheduler = new Scheduler(Clock, Log);
            Facts = FactLog.ForGameModels(Bus);
        }

        /// <summary>Avanza el reloj y el planificador (como el ámbito: primero el reloj).</summary>
        public void Advance(float seconds)
        {
            Clock.Advance(seconds);
            Scheduler.Tick(seconds);
        }

        /// <summary>Avanza en pasos de <paramref name="step"/> hasta sumar <paramref name="seconds"/>.</summary>
        public void Run(float seconds, float step = 0.05f)
        {
            float done = 0f;
            while (done + 1e-5f < seconds)
            {
                float delta = Mathf.Min(step, seconds - done);
                Advance(delta);
                done += delta;
            }
        }

        public void Publish<T>(in T message) where T : struct, IDomainMessage
        {
            Bus.Publish(message);
        }

        /// <summary>Falla si el bus registró errores.</summary>
        public void AssertNoErrors()
        {
            Assert.That(Log.Errors.Count, Is.EqualTo(0), "errores en el registro: " + string.Join(" | ", Log.Errors));
        }

        public void Dispose()
        {
            Facts.Dispose();
        }

        // ---------------------------------------------------------------- comandos del puente

        public static EntityId Id(int value)
        {
            return new EntityId(value);
        }

        public void Player(int current, int previous = 0)
        {
            Publish(new PlayerEntityChanged(Id(previous), Id(current)));
        }

        public void Damage(int target, float before, float after, int attacker = 0, EntityKind kind = EntityKind.Enemy,
            DamageKind cause = DamageKind.Bullet, float amount = -1f)
        {
            float lost = amount >= 0f || float.IsNaN(amount) ? amount : Mathf.Max(0.01f, (before - after) * 100f);
            Publish(new DamageObserved(Id(target), kind, Id(attacker), lost, before, after, cause,
                new Vector3(target, 1f, 0f), Vector3.forward));
        }

        public void Death(int id, int killer = 0, EntityKind kind = EntityKind.Enemy, DamageKind cause = DamageKind.Bullet,
            bool headshot = false)
        {
            Publish(new DeathObserved(Id(id), kind, Id(killer), cause, headshot, new Vector3(id, 0f, 0f), Vector3.forward));
        }

        public void Zone(int shooter, int target, HitZone zone, float distance = 12f)
        {
            Publish(new HitZoneResolved(Id(shooter), Id(target), zone, new Vector3(target, 1.7f, 0f), Vector3.forward, distance));
        }

        public void Explosion(ExplosionSource source, Vector3 position, float radius = 5f, int instigator = 0,
            ExplosionKind kind = ExplosionKind.Grenade, float power01 = 1f)
        {
            Publish(new ExplosionObserved(source, kind, position, Vector3.up, radius, power01, SurfaceKind.Dirt, Id(instigator),
                EntityId.None));
        }

        public void Grenade(int id, GrenadeStage stage, Vector3 position, int owner = 1, float fuse = 3f)
        {
            Publish(new GrenadeObserved(Id(id), Id(owner), stage, GrenadeKind.Fragmentation, position, new Vector3(0f, 2f, 5f),
                stage == GrenadeStage.Bounced ? Vector3.up : Vector3.zero, fuse));
        }

        public void Destructible(int id, DestructibleChange change, int stage, int stageCount = 4, float integrity = 0.5f,
            int instigator = 0)
        {
            Publish(new DestructibleObserved(Id(id), change, stage, stageCount, integrity, SurfaceKind.Concrete,
                new Vector3(id, 0f, 0f), Vector3.forward, DamageKind.Bullet, Id(instigator)));
        }

        public void Ignition(int id, IgnitionState state, float burn = 0f, float heat = 0.5f, float radius = 0f,
            float duration = 0f)
        {
            Publish(new IgnitionObserved(Id(id), state, new Vector3(id, 0f, 0f), radius, burn, heat, duration));
        }

        public void Streak(int player, int level, bool fury = false, float furySeconds = 0f)
        {
            Publish(new StreakObserved(Id(player), level, fury, furySeconds));
        }

        public void MultiKillSeen(int player, int count)
        {
            Publish(new MultiKillObserved(Id(player), count, new Vector3(count, 0f, 0f)));
        }

        public void Phase(int phase, int previous, int mission, int objective, LevelTheme segment,
            PhaseOutcome outcome = PhaseOutcome.InProgress, bool jumpBack = false, int kills = 0, int headshots = 0,
            float seconds = 0f, MissionTrack track = MissionTrack.Operation, ObjectiveKind kind = ObjectiveKind.Destroy)
        {
            Publish(new ObjectivePhaseObserved(track, phase, previous, mission, objective, kind, outcome, segment, jumpBack,
                new Vector3(phase, 0f, phase), true, kills, headshots, seconds));
        }

        public void SubObjective(SubObjectiveKind kind, int subject, SubObjectiveStage stage = SubObjectiveStage.Completed,
            int instigator = 0, int objective = 0)
        {
            Publish(new SubObjectiveObserved(kind, stage, Id(subject), Id(instigator), objective, new Vector3(subject, 0f, 0f)));
        }

        public void Pickup(int collector, PickupKind kind, int amount, Vector3 position)
        {
            Publish(new PickupCollected(Id(collector), kind, amount, position));
        }

        public void Resync(ResyncReason reason)
        {
            Publish(new WorldResyncRequested(reason));
        }
    }
}
