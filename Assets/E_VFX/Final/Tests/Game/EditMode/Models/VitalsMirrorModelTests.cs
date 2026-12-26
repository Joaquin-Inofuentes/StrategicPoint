// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>VitalsMirrorModel: camino feliz, duplicados, orden invertido, reanimación, reinicio y saneado.</summary>
    [Category("GameModels")]
    public sealed class VitalsMirrorModelTests
    {
        private ModelRig _rig;
        private VitalsMirrorModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new VitalsMirrorModel(_rig.Bus, _rig.Scheduler, _rig.Clock, VitalsMirrorSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        // ---------------------------------------------------------------- camino feliz

        [Test]
        public void Damage_IsPublishedAsDamageApplied_WithTheGameValues()
        {
            _rig.Damage(5, 1f, 0.7f, attacker: 1, amount: 30f);

            DamageApplied applied = _rig.Facts.Last<DamageApplied>();
            Assert.That(applied.Target, Is.EqualTo(new EntityId(5)));
            Assert.That(applied.TargetKind, Is.EqualTo(EntityKind.Enemy));
            Assert.That(applied.Amount, Is.EqualTo(30f));
            Assert.That(applied.Health01Before, Is.EqualTo(1f));
            Assert.That(applied.Health01After, Is.EqualTo(0.7f).Within(1e-6f));
            Assert.That(applied.Kind, Is.EqualTo(DamageKind.Bullet));
            Assert.That(_model.Count, Is.EqualTo(1), "una entidad desconocida se registra al vuelo");
        }

        [Test]
        public void NonLethalDamage_OnASoldier_GoesHitAndBackToAlive()
        {
            _rig.Damage(5, 1f, 0.6f);
            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DamageApplied", "SoldierStateChanged" }));
            Assert.That(_rig.Facts.Last<SoldierStateChanged>().State, Is.EqualTo(SoldierState.Hit));
            Assert.That(_rig.Facts.Last<SoldierStateChanged>().StateSeconds, Is.EqualTo(VitalsMirrorSettings.DefaultHitSeconds));

            _rig.Run(0.3f);

            Assert.That(_rig.Facts.Last<SoldierStateChanged>().State, Is.EqualTo(SoldierState.Alive));
            Assert.That(_rig.Facts.Count<EntityDied>(), Is.EqualTo(0));
        }

        [Test]
        public void LethalDamage_DoesNotKill_TheModelWaitsForTheGame()
        {
            _rig.Damage(5, 0.3f, 0f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DamageApplied" }));
            Assert.That(_model.IsDead(new EntityId(5)), Is.False);
        }

        [Test]
        public void Death_AfterItsLethalDamage_PublishesEntityDied_AndTheWholeDeathChain()
        {
            _rig.Damage(5, 0.3f, 0f, attacker: 1);
            _rig.Death(5, killer: 1);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DamageApplied", "EntityDied", "SoldierStateChanged" }));
            Assert.That(_rig.Facts.Last<SoldierStateChanged>().State, Is.EqualTo(SoldierState.Falling));
            Assert.That(_model.IsDead(new EntityId(5)), Is.True);

            _rig.Run(8f, 0.1f);

            var states = _rig.Facts.Of<SoldierStateChanged>().ConvertAll(s => s.State);
            Assert.That(states, Is.EqualTo(new[]
            {
                SoldierState.Falling, SoldierState.Dead, SoldierState.Dissolving, SoldierState.Gone,
            }));
            Assert.That(_model.TryGetState(new EntityId(5), out SoldierState state), Is.True);
            Assert.That(state, Is.EqualTo(SoldierState.Gone));
        }

        [Test]
        public void NonSoldiers_DieWithoutSoldierStates()
        {
            _rig.Damage(-7, 1f, 0.5f, kind: EntityKind.Destructible);
            _rig.Death(-7, kind: EntityKind.Destructible, cause: DamageKind.Explosion);
            _rig.Run(1f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DamageApplied", "EntityDied" }));
            Assert.That(_rig.Facts.Last<EntityDied>().Cause, Is.EqualTo(DamageKind.Explosion));
        }

        // ---------------------------------------------------------------- duplicados

        [Test]
        public void DuplicateDeath_IsPublishedOnce()
        {
            _rig.Death(5, killer: 1);
            _rig.Death(5, killer: 1);
            _rig.Death(5, killer: 2);

            Assert.That(_rig.Facts.Count<EntityDied>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<SoldierStateChanged>(), Is.EqualTo(1));
        }

        [Test]
        public void LethalDamageOnADeadEntity_OutsideTheWindow_IsDropped()
        {
            _rig.Death(5);
            _rig.Run(1f);
            _rig.Facts.Clear();

            _rig.Damage(5, 0.4f, 0f);

            Assert.That(_rig.Facts.Count<DamageApplied>(), Is.EqualTo(0));
            Assert.That(_model.IsDead(new EntityId(5)), Is.True);
        }

        // ---------------------------------------------------------------- orden invertido

        [Test]
        public void InvertedOrder_LateLethalDamage_IsReportedOnce_WithoutASecondDeath()
        {
            _rig.Death(5, killer: 1);
            _rig.Damage(5, 0.3f, 0f, attacker: 1);
            _rig.Damage(5, 0.3f, 0f, attacker: 1);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "EntityDied", "SoldierStateChanged", "DamageApplied" }));
            Assert.That(_model.IsDead(new EntityId(5)), Is.True);
            _rig.Run(1f);
            Assert.That(_rig.Facts.Last<SoldierStateChanged>().State, Is.EqualTo(SoldierState.Dead), "la cadena sigue intacta");
        }

        // ---------------------------------------------------------------- reanimación

        [Test]
        public void DamageThatLeavesHealthOnADeadSoldier_RevivesIt_AndItCanDieAgain()
        {
            _rig.Death(5);
            _rig.Run(1f);
            _rig.Facts.Clear();

            _rig.Damage(5, 0.5f, 0.4f);

            Assert.That(_model.IsDead(new EntityId(5)), Is.False);
            var states = _rig.Facts.Of<SoldierStateChanged>().ConvertAll(s => s.State);
            Assert.That(states, Is.EqualTo(new[] { SoldierState.Alive, SoldierState.Hit }));
            _rig.Run(10f, 0.25f);
            Assert.That(_rig.Facts.Last<SoldierStateChanged>().State, Is.EqualTo(SoldierState.Alive),
                "la cadena de muerte anterior se canceló");

            _rig.Death(5);
            Assert.That(_rig.Facts.Count<EntityDied>(), Is.EqualTo(1));
        }

        [Test]
        public void ReviveSubObjective_RevivesTheSubject()
        {
            _rig.Death(5, kind: EntityKind.Ally);
            _rig.SubObjective(SubObjectiveKind.Revive, 5, SubObjectiveStage.Started);
            Assert.That(_model.IsDead(new EntityId(5)), Is.True, "empezar a reanimar no alcanza");

            _rig.SubObjective(SubObjectiveKind.Revive, 5);

            Assert.That(_model.IsDead(new EntityId(5)), Is.False);
            Assert.That(_rig.Facts.Last<SoldierStateChanged>().State, Is.EqualTo(SoldierState.Alive));
        }

        // ---------------------------------------------------------------- reinicio

        [Test]
        public void HardResync_ForgetsEverything_CancelsChains_AndAllowsANewDeath()
        {
            _rig.Death(5);
            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Facts.Clear();

            _rig.Run(10f, 0.25f);
            Assert.That(_rig.Facts.Count<SoldierStateChanged>(), Is.EqualTo(0), "la cadena pendiente se canceló sin publicar");
            Assert.That(_model.Count, Is.EqualTo(0));

            _rig.Death(5);
            Assert.That(_rig.Facts.Count<EntityDied>(), Is.EqualTo(1));
        }

        [Test]
        public void PhaseJump_IsAlsoAHardResync()
        {
            _rig.Death(5);
            _rig.Resync(ResyncReason.PhaseJump);

            Assert.That(_model.Count, Is.EqualTo(0));
        }

        [Test]
        public void SectorLoaded_ForgetsNothing()
        {
            _rig.Death(5);
            _rig.Resync(ResyncReason.SectorLoaded);
            _rig.Death(5);

            Assert.That(_rig.Facts.Count<EntityDied>(), Is.EqualTo(1));
            Assert.That(_model.IsDead(new EntityId(5)), Is.True);
        }

        [Test]
        public void Dispose_Unsubscribes_AndCancelsPendingStates()
        {
            _rig.Death(5);
            _model.Dispose();
            _rig.Facts.Clear();

            _rig.Run(10f, 0.25f);
            _rig.Death(6);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- saneado y ajustes

        [Test]
        public void InvalidInput_IsIgnored_OrSanitized()
        {
            _rig.Damage(0, 1f, 0.5f);                               // sin blanco
            _rig.Damage(5, 1f, 0.5f, amount: 0f);                   // sin daño
            _rig.Damage(5, 1f, 0.5f, amount: float.NaN);            // daño NaN
            _rig.Death(0);                                          // sin identidad
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Damage(5, float.NaN, 2f, amount: 10f);             // vida NaN y "después" mayor que 1

            DamageApplied applied = _rig.Facts.Last<DamageApplied>();
            Assert.That(applied.Health01Before, Is.EqualTo(1f));
            Assert.That(applied.Health01After, Is.EqualTo(1f), "nunca sube por encima de la vida previa");
        }

        [Test]
        public void SkipSoldierStates_PublishesOnlyDamageAndDeath()
        {
            _model.Dispose();
            VitalsMirrorSettings settings = VitalsMirrorSettings.CreateDefault();
            settings.SkipSoldierStates = true;
            _model = new VitalsMirrorModel(_rig.Bus, _rig.Scheduler, _rig.Clock, settings);

            _rig.Damage(5, 1f, 0.5f);
            _rig.Death(5);
            _rig.Run(10f, 0.25f);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "DamageApplied", "EntityDied" }));
        }

        [Test]
        public void Settings_ZeroOrNaN_FallBackToDefaults()
        {
            VitalsMirrorSettings resolved = new VitalsMirrorSettings { FallSeconds = float.NaN, HitSeconds = -1f }.Resolved();

            Assert.That(resolved.HitSeconds, Is.EqualTo(VitalsMirrorSettings.DefaultHitSeconds));
            Assert.That(resolved.FallSeconds, Is.EqualTo(VitalsMirrorSettings.DefaultFallSeconds));
            Assert.That(resolved.BleedSeconds, Is.EqualTo(VitalsMirrorSettings.DefaultBleedSeconds));
            Assert.That(resolved.DissolveSeconds, Is.EqualTo(VitalsMirrorSettings.DefaultDissolveSeconds));
            Assert.That(resolved.LateDamageSeconds, Is.EqualTo(VitalsMirrorSettings.DefaultLateDamageSeconds));
        }
    }
}
