// VFXFinal · WP-11 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Game;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// AchievementModel: cada uno de los doce logros con su regla y umbral, una sola vez, perfil cargado, archivo de
    /// logros, reinicio de contadores y casos límite de Granadero, Cazatanques y Veterano.
    /// </summary>
    [Category("GameModels")]
    public sealed class AchievementModelTests
    {
        private const int Me = 1;

        private ModelRig _rig;
        private AchievementModel _model;
        private int _victim = 100;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new AchievementModel(_rig.Bus, _rig.Clock, null, AchievementSettings.CreateDefault());
            _rig.Player(Me);
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        // ---------------------------------------------------------------- disparadores

        private void Kill(HitZone zone = HitZone.Body, DamageKind cause = DamageKind.Bullet, Vector3 position = default,
            int killer = Me)
        {
            _rig.Publish(new KillConfirmed(new EntityId(killer), new EntityId(_victim++), EntityKind.Enemy, zone, cause, position,
                0, 10f));
        }

        private void Destroyed()
        {
            _rig.Publish(new DestructibleDestroyed(new EntityId(-_victim++), SurfaceKind.Wood, Vector3.zero, DamageKind.Explosion));
        }

        private void Sub(SubObjectiveKind kind, int instigator = Me)
        {
            _rig.Publish(new SubObjectiveCompleted(kind, new EntityId(-_victim++), new EntityId(instigator), 0, Vector3.zero));
        }

        private void Won()
        {
            _rig.Publish(new GameWon(0, 100f, Vector3.zero, true));
        }

        private List<AchievementId> Unlocked => _rig.Facts.Of<AchievementUnlocked>().ConvertAll(a => a.Id);

        /// <summary>Dispara los doce logros con lo mínimo que pide cada regla.</summary>
        private void TriggerAllTwelve()
        {
            Kill();                                                           // Primera sangre
            for (int i = 0; i < 5; i++)
            {
                Kill(HitZone.Head);                                           // Tirador
            }

            _rig.Publish(new StreakChanged(new EntityId(Me), 4, 4, true, 8f)); // Furia
            _rig.Publish(new MultiKill(new EntityId(Me), 2, Vector3.zero));   // Doble
            _rig.Publish(new MultiKill(new EntityId(Me), 3, Vector3.zero));   // Triple
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero, 5f, Me); // Granadero
            Kill(cause: DamageKind.Explosion, position: new Vector3(1f, 0f, 0f));
            Kill(cause: DamageKind.Explosion, position: new Vector3(-2f, 0f, 1f));
            for (int i = 0; i < 10; i++)
            {
                Destroyed();                                                  // Demoledor
            }

            Sub(SubObjectiveKind.Generator);                                  // Apagón
            for (int i = 0; i < 3; i++)
            {
                Sub(SubObjectiveKind.Tower);                                  // Derribatorres
                Sub(SubObjectiveKind.Revive);                                 // Médico
            }

            _rig.Explosion(ExplosionSource.Vehicle, new Vector3(30f, 0f, 0f), 6f, Me); // Cazatanques
            _rig.Phase(6, 5, 3, -1, LevelTheme.City, PhaseOutcome.Victory);
            Won();                                                            // Veterano
        }

        // ---------------------------------------------------------------- los doce, una vez

        [Test]
        public void AllTwelve_UnlockOnce_EvenWhenEverythingHappensTwice()
        {
            TriggerAllTwelve();
            _rig.Advance(5f);
            TriggerAllTwelve();

            Assert.That(Unlocked.Count, Is.EqualTo(12));
            Assert.That(new HashSet<AchievementId>(Unlocked).Count, Is.EqualTo(12));
            Assert.That(_model.UnlockedMask, Is.EqualTo(AchievementModel.AllMask));
        }

        [Test]
        public void Tiers_FollowTheTable()
        {
            TriggerAllTwelve();

            foreach (AchievementUnlocked unlocked in _rig.Facts.Of<AchievementUnlocked>())
            {
                Assert.That(unlocked.Tier, Is.EqualTo(AchievementModel.TierOf(unlocked.Id)));
            }

            Assert.That(AchievementModel.TierOf(AchievementId.PrimeraSangre), Is.EqualTo(MedalTier.Bronze));
            Assert.That(AchievementModel.TierOf(AchievementId.Tirador), Is.EqualTo(MedalTier.Silver));
            Assert.That(AchievementModel.TierOf(AchievementId.Furia), Is.EqualTo(MedalTier.Bronze));
            Assert.That(AchievementModel.TierOf(AchievementId.DobleBaja), Is.EqualTo(MedalTier.Bronze));
            Assert.That(AchievementModel.TierOf(AchievementId.TripleBaja), Is.EqualTo(MedalTier.Gold));
            Assert.That(AchievementModel.TierOf(AchievementId.Granadero), Is.EqualTo(MedalTier.Silver));
            Assert.That(AchievementModel.TierOf(AchievementId.Demoledor), Is.EqualTo(MedalTier.Bronze));
            Assert.That(AchievementModel.TierOf(AchievementId.Apagon), Is.EqualTo(MedalTier.Silver));
            Assert.That(AchievementModel.TierOf(AchievementId.Derribatorres), Is.EqualTo(MedalTier.Silver));
            Assert.That(AchievementModel.TierOf(AchievementId.Cazatanques), Is.EqualTo(MedalTier.Gold));
            Assert.That(AchievementModel.TierOf(AchievementId.Medico), Is.EqualTo(MedalTier.Silver));
            Assert.That(AchievementModel.TierOf(AchievementId.Veterano), Is.EqualTo(MedalTier.Gold));
        }

        // ---------------------------------------------------------------- reglas y umbrales

        [Test]
        public void PrimeraSangre_WithTheFirstKill()
        {
            Kill();
            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.PrimeraSangre }));
        }

        [Test]
        public void Tirador_NeedsFiveHeadshotKills()
        {
            for (int i = 0; i < 4; i++)
            {
                Kill(HitZone.Head);
            }

            Assert.That(_model.IsUnlocked(AchievementId.Tirador), Is.False);
            Kill(HitZone.Body);
            Assert.That(_model.IsUnlocked(AchievementId.Tirador), Is.False, "las del cuerpo no cuentan");
            Kill(HitZone.Head);
            Assert.That(_model.IsUnlocked(AchievementId.Tirador), Is.True);
        }

        [Test]
        public void Furia_OnlyWithFuryActive()
        {
            _rig.Publish(new StreakChanged(new EntityId(Me), 6, 6, false, 0f));
            Assert.That(Unlocked, Is.Empty);
            _rig.Publish(new StreakChanged(new EntityId(Me), 6, 6, true, 8f));
            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.Furia }));
        }

        [Test]
        public void DobleAndTripleBaja_AndATripleAloneGivesBoth()
        {
            _rig.Publish(new MultiKill(new EntityId(Me), 3, Vector3.zero));

            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.DobleBaja, AchievementId.TripleBaja }));
        }

        [Test]
        public void Granadero_TwoKillsWithOneGrenade_ExplosionFirst()
        {
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero, 4f, Me);
            Kill(cause: DamageKind.Explosion, position: new Vector3(2f, 0f, 0f));
            Assert.That(_model.IsUnlocked(AchievementId.Granadero), Is.False);
            _rig.Advance(0.3f);
            Kill(cause: DamageKind.Explosion, position: new Vector3(0f, 0f, 4.5f));   // radio 4 + margen 1

            Assert.That(_model.IsUnlocked(AchievementId.Granadero), Is.True);
        }

        [Test]
        public void Granadero_KillsBeforeTheExplosionNotice_AlsoCount()
        {
            Kill(cause: DamageKind.Explosion, position: new Vector3(1f, 0f, 0f));
            Kill(cause: DamageKind.Explosion, position: new Vector3(-1f, 0f, 0f));
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero, 4f, Me);

            Assert.That(_model.IsUnlocked(AchievementId.Granadero), Is.True);
        }

        [Test]
        public void Granadero_DoesNotCount_OutsideRadiusOrWindow_OrOtherSources_OrBullets()
        {
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero, 3f, Me);
            Kill(cause: DamageKind.Explosion, position: new Vector3(1f, 0f, 0f));
            Kill(cause: DamageKind.Explosion, position: new Vector3(10f, 0f, 0f));   // fuera del radio
            _rig.Advance(1f);
            Kill(cause: DamageKind.Explosion, position: new Vector3(1f, 0f, 0f));    // fuera de la ventana
            _rig.Explosion(ExplosionSource.Projectile, new Vector3(50f, 0f, 0f), 5f, Me);
            Kill(cause: DamageKind.Explosion, position: new Vector3(50f, 0f, 0f));
            Kill(cause: DamageKind.Explosion, position: new Vector3(51f, 0f, 0f));   // un cohete no es una granada
            _rig.Explosion(ExplosionSource.HandGrenade, new Vector3(80f, 0f, 0f), 5f, Me);
            Kill(cause: DamageKind.Bullet, position: new Vector3(80f, 0f, 0f));
            Kill(cause: DamageKind.Bullet, position: new Vector3(81f, 0f, 0f));       // a balazos

            Assert.That(_model.IsUnlocked(AchievementId.Granadero), Is.False);
        }

        [Test]
        public void Granadero_AnotherSoldiersGrenade_DoesNotCount()
        {
            _rig.Explosion(ExplosionSource.HandGrenade, Vector3.zero, 5f, instigator: 9);
            Kill(cause: DamageKind.Explosion, position: Vector3.zero);
            Kill(cause: DamageKind.Explosion, position: Vector3.one);

            Assert.That(_model.IsUnlocked(AchievementId.Granadero), Is.False);
        }

        [Test]
        public void Demoledor_NeedsTenDestroyed()
        {
            for (int i = 0; i < 9; i++)
            {
                Destroyed();
            }

            Assert.That(_model.IsUnlocked(AchievementId.Demoledor), Is.False);
            Destroyed();
            Assert.That(_model.IsUnlocked(AchievementId.Demoledor), Is.True);
        }

        [Test]
        public void Apagon_Derribatorres_Medico()
        {
            Sub(SubObjectiveKind.Generator);
            Sub(SubObjectiveKind.Tower);
            Sub(SubObjectiveKind.Tower);
            Sub(SubObjectiveKind.Revive);
            Sub(SubObjectiveKind.Revive, instigator: 9);   // lo reanimó otro: no cuenta
            Sub(SubObjectiveKind.Revive, instigator: 0);   // sin autor: cuenta
            Sub(SubObjectiveKind.Terminal);                // no es logro
            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.Apagon }));

            Sub(SubObjectiveKind.Tower);
            Sub(SubObjectiveKind.Revive);
            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.Apagon, AchievementId.Derribatorres, AchievementId.Medico }));
        }

        [Test]
        public void Cazatanques_PlayerOrUnknownInstigator_ButNotAnotherSoldier()
        {
            _rig.Explosion(ExplosionSource.Vehicle, Vector3.zero, 5f, instigator: 9);
            Assert.That(_model.IsUnlocked(AchievementId.Cazatanques), Is.False);
            _rig.Explosion(ExplosionSource.Vehicle, Vector3.one, 5f, instigator: 0);
            Assert.That(_model.IsUnlocked(AchievementId.Cazatanques), Is.True);
        }

        [Test]
        public void RequireKnownInstigator_RejectsUnknownAuthors()
        {
            _model.Dispose();
            AchievementSettings settings = AchievementSettings.CreateDefault();
            settings.RequireKnownInstigator = true;
            _model = new AchievementModel(_rig.Bus, _rig.Clock, null, settings);
            _rig.Player(Me);

            _rig.Explosion(ExplosionSource.Vehicle, Vector3.zero, 5f, instigator: 0);
            Assert.That(_model.IsUnlocked(AchievementId.Cazatanques), Is.False);
            _rig.Explosion(ExplosionSource.Vehicle, Vector3.one, 5f, instigator: Me);
            Assert.That(_model.IsUnlocked(AchievementId.Cazatanques), Is.True);
        }

        [Test]
        public void Veterano_OnlyForTheOperation_UnlessAnyTrack()
        {
            _rig.Phase(4, 3, 11, -1, LevelTheme.City, PhaseOutcome.Victory, track: MissionTrack.Village);
            Won();
            Assert.That(_model.IsUnlocked(AchievementId.Veterano), Is.False);

            _rig.Phase(6, 5, 3, -1, LevelTheme.City, PhaseOutcome.Victory);
            Won();
            Assert.That(_model.IsUnlocked(AchievementId.Veterano), Is.True);
        }

        [Test]
        public void OthersKills_DoNotCount()
        {
            Kill(killer: 9);
            _rig.Publish(new MultiKill(new EntityId(9), 3, Vector3.zero));
            _rig.Publish(new StreakChanged(new EntityId(9), 3, 3, true, 5f));

            Assert.That(Unlocked, Is.Empty);
        }

        // ---------------------------------------------------------------- perfil y archivo

        [Test]
        public void ProfileLoaded_PreventsAnnouncingWhatWasAlreadyUnlocked_AndAReloadOfZeroAllowsItAgain()
        {
            _rig.Publish(new AchievementProfileLoaded((1 << (int)AchievementId.PrimeraSangre) | (1 << 20)));
            Assert.That(_model.UnlockedMask, Is.EqualTo(1 << (int)AchievementId.PrimeraSangre), "bits fuera de rango se descartan");
            Kill();
            Assert.That(Unlocked, Is.Empty);

            _rig.Publish(new AchievementProfileLoaded(0));   // "Reiniciar logros"
            Kill();
            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.PrimeraSangre }));
        }

        [Test]
        public void Store_SavesEachUnlock_AndWhatItAlreadyHadIsNotAnnounced()
        {
            _model.Dispose();
            var store = new FakeAchievementStore(1 << (int)AchievementId.Furia);
            _model = new AchievementModel(_rig.Bus, _rig.Clock, store, AchievementSettings.CreateDefault());
            _rig.Player(Me);

            Kill();
            _rig.Publish(new StreakChanged(new EntityId(Me), 3, 3, true, 5f));   // el archivo ya la tenía (perfil sin cargar)
            _rig.Publish(new StreakChanged(new EntityId(Me), 4, 4, true, 5f));

            Assert.That(Unlocked, Is.EqualTo(new[] { AchievementId.PrimeraSangre }));
            Assert.That(store.Marked, Is.EqualTo(new[] { AchievementId.PrimeraSangre, AchievementId.Furia }),
                "cada logro se consulta al archivo una sola vez");
        }

        // ---------------------------------------------------------------- reinicio

        [Test]
        public void HardResync_ResetsCounters_ButKeepsUnlocks()
        {
            for (int i = 0; i < 4; i++)
            {
                Kill(HitZone.Head);
            }

            _rig.Resync(ResyncReason.SaveRestored);
            Kill(HitZone.Head);
            Assert.That(_model.IsUnlocked(AchievementId.Tirador), Is.False, "el contador volvió a 0");
            Assert.That(_model.IsUnlocked(AchievementId.PrimeraSangre), Is.True, "lo desbloqueado queda");

            for (int i = 0; i < 4; i++)
            {
                Kill(HitZone.Head);
            }

            Assert.That(_model.IsUnlocked(AchievementId.Tirador), Is.True);
        }

        [Test]
        public void SectorLoaded_DoesNotResetCounters()
        {
            Sub(SubObjectiveKind.Tower);
            Sub(SubObjectiveKind.Tower);
            _rig.Resync(ResyncReason.SectorLoaded);
            Sub(SubObjectiveKind.Tower);

            Assert.That(_model.IsUnlocked(AchievementId.Derribatorres), Is.True);
        }

        [Test]
        public void Settings_InvalidThresholds_FallBackToTheTable()
        {
            AchievementSettings resolved = new AchievementSettings { DobleBajaCount = 1, GranaderoWindowSeconds = float.NaN }.Resolved();

            Assert.That(resolved.TiradorHeadshots, Is.EqualTo(5));
            Assert.That(resolved.DobleBajaCount, Is.EqualTo(2));
            Assert.That(resolved.TripleBajaCount, Is.EqualTo(3));
            Assert.That(resolved.GranaderoKills, Is.EqualTo(2));
            Assert.That(resolved.GranaderoWindowSeconds, Is.EqualTo(0.5f));
            Assert.That(resolved.DemoledorCount, Is.EqualTo(10));
            Assert.That(resolved.DerribatorresCount, Is.EqualTo(3));
            Assert.That(resolved.MedicoRevives, Is.EqualTo(3));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            TriggerAllTwelve();

            Assert.That(Unlocked, Is.Empty);
        }
    }
}
