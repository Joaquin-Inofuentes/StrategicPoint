// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Game;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// HitAttributionModel detrás de VitalsMirrorModel (la cadena real del juego, anexo E SP, 1): zona antes del daño,
    /// golpes y bajas del jugador, duplicados, orden invertido, reanimación, puntos y reinicio.
    /// </summary>
    [Category("GameModels")]
    public sealed class HitAttributionModelTests
    {
        private const int Me = 1;
        private const int Foe = 50;

        private ModelRig _rig;
        private VitalsMirrorModel _vitals;
        private HitAttributionModel _model;
        private FakeEntityLocator _locator;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _locator = new FakeEntityLocator();
            _vitals = new VitalsMirrorModel(_rig.Bus, _rig.Scheduler, _rig.Clock, VitalsMirrorSettings.CreateDefault());
            _model = new HitAttributionModel(_rig.Bus, _rig.Clock, _locator, HitAttributionSettings.CreateDefault());
            _rig.Player(Me);
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _vitals.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        // ---------------------------------------------------------------- golpes

        [Test]
        public void HeadshotBeforeDamage_ConfirmsAHeadHit_FromThePlayer()
        {
            _rig.Zone(Me, Foe, HitZone.Head, 23f);
            _rig.Damage(Foe, 1f, 0.2f, attacker: Me);

            HitConfirmed hit = _rig.Facts.Last<HitConfirmed>();
            Assert.That(hit.Shooter, Is.EqualTo(new EntityId(Me)));
            Assert.That(hit.Target, Is.EqualTo(new EntityId(Foe)));
            Assert.That(hit.Zone, Is.EqualTo(HitZone.Head));
            Assert.That(hit.Lethal, Is.False);
            Assert.That(hit.Distance, Is.EqualTo(23f));
            Assert.That(hit.Amount, Is.EqualTo(80f).Within(1e-3f));
        }

        [Test]
        public void WithoutZone_ItIsABodyHit_AndTheDistanceComesFromTheLocator()
        {
            _locator.Set(Me, new Vector3(Foe, 1f, 30f));
            _rig.Damage(Foe, 1f, 0.7f, attacker: Me);

            HitConfirmed hit = _rig.Facts.Last<HitConfirmed>();
            Assert.That(hit.Zone, Is.EqualTo(HitZone.Body));
            Assert.That(hit.Distance, Is.EqualTo(30f).Within(1e-3f));
        }

        [Test]
        public void AStaleZone_DoesNotApply_AndNonBulletDamageIsNeverAHeadshot()
        {
            _rig.Zone(Me, Foe, HitZone.Head);
            _rig.Advance(1f);
            _rig.Damage(Foe, 1f, 0.8f, attacker: Me);
            Assert.That(_rig.Facts.Last<HitConfirmed>().Zone, Is.EqualTo(HitZone.Body));

            _rig.Zone(Me, Foe, HitZone.Head);
            _rig.Damage(Foe, 0.8f, 0.5f, attacker: Me, cause: DamageKind.Explosion);
            Assert.That(_rig.Facts.Last<HitConfirmed>().Zone, Is.EqualTo(HitZone.Body));
        }

        [Test]
        public void OthersHits_SelfDamage_AlliesAndProps_AreNotConfirmed()
        {
            _rig.Damage(Foe, 1f, 0.5f, attacker: 7);                                // otro soldado
            _rig.Damage(Me, 1f, 0.5f, attacker: Foe, kind: EntityKind.Player);      // a mí
            _rig.Damage(60, 1f, 0.5f, attacker: Me, kind: EntityKind.Ally);         // fuego amigo
            _rig.Damage(-3, 1f, 0.5f, attacker: Me, kind: EntityKind.Destructible); // un objeto
            _rig.Damage(61, 1f, 0.5f, attacker: 0);                                 // sin atacante

            Assert.That(_rig.Facts.Count<HitConfirmed>(), Is.EqualTo(0));
        }

        [Test]
        public void WithoutAKnownPlayer_NothingIsConfirmed()
        {
            _rig.Player(0, Me);
            _rig.Damage(Foe, 1f, 0.5f, attacker: Me);
            _rig.Death(Foe, killer: Me);

            Assert.That(_rig.Facts.Count<HitConfirmed>() + _rig.Facts.Count<KillConfirmed>(), Is.EqualTo(0));
        }

        [Test]
        public void ChangingSoldier_CountsTheNewOneOnly()
        {
            _rig.Player(2, Me);
            _rig.Damage(Foe, 1f, 0.5f, attacker: Me);
            _rig.Damage(Foe, 0.5f, 0.3f, attacker: 2);

            Assert.That(_rig.Facts.Count<HitConfirmed>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Last<HitConfirmed>().Shooter, Is.EqualTo(new EntityId(2)));
        }

        // ---------------------------------------------------------------- bajas

        [Test]
        public void HappyPath_LethalHeadshot_ThenDeath_ConfirmsTheKillAsHead()
        {
            _rig.Zone(Me, Foe, HitZone.Head, 41f);
            _rig.Damage(Foe, 0.3f, 0f, attacker: Me);
            _rig.Death(Foe, killer: Me, headshot: true);

            Assert.That(_rig.Facts.Last<HitConfirmed>().Lethal, Is.True);
            KillConfirmed kill = _rig.Facts.Last<KillConfirmed>();
            Assert.That(kill.Killer, Is.EqualTo(new EntityId(Me)));
            Assert.That(kill.Victim, Is.EqualTo(new EntityId(Foe)));
            Assert.That(kill.VictimKind, Is.EqualTo(EntityKind.Enemy));
            Assert.That(kill.Zone, Is.EqualTo(HitZone.Head));
            Assert.That(kill.Distance, Is.EqualTo(41f));
            Assert.That(kill.Points, Is.EqualTo(0), "sin AwardPoints, LG-03 muestra metros");
            Assert.That(kill.Position, Is.EqualTo(new Vector3(Foe, 0f, 0f)));
        }

        [Test]
        public void DeathWithoutKiller_IsAttributedToTheLastHit_WithinTheWindow()
        {
            _rig.Damage(Foe, 1f, 0.1f, attacker: Me, cause: DamageKind.Fire);
            _rig.Advance(3f);
            _rig.Death(Foe, killer: 0, cause: DamageKind.Fire);

            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(1));
        }

        [Test]
        public void DeathLongAfterTheLastHit_WithoutKiller_IsNotAttributed()
        {
            _rig.Damage(Foe, 1f, 0.1f, attacker: Me);
            _rig.Advance(10f);
            _rig.Death(Foe, killer: 0);

            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(0));
        }

        [Test]
        public void SomeoneElsesKill_IsNotConfirmed_EvenIfIHitFirst()
        {
            _rig.Damage(Foe, 1f, 0.5f, attacker: Me);
            _rig.Death(Foe, killer: 9);

            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(0));
        }

        [Test]
        public void DuplicateDeath_ConfirmsOneKill()
        {
            _rig.Death(Foe, killer: Me);
            _rig.Death(Foe, killer: Me);
            // aunque el espejo filtre, el modelo también protege (p. ej. otro espejo en el showcase)
            _rig.Publish(new EntityDied(new EntityId(Foe), EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.forward));

            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(1));
        }

        [Test]
        public void InvertedOrder_DeathBeforeItsDamage_StillOneKill_AndALethalHitMarker()
        {
            _rig.Death(Foe, killer: Me);
            _rig.Damage(Foe, 0.3f, 0f, attacker: Me);

            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Count<HitConfirmed>(), Is.EqualTo(1));
            Assert.That(_rig.Facts.Last<HitConfirmed>().Lethal, Is.True);
        }

        [Test]
        public void ARevivedEnemy_CanBeKilledAgain()
        {
            _rig.Death(Foe, killer: Me);
            _rig.Advance(2f);
            _rig.Damage(Foe, 0.6f, 0.4f, attacker: Me);   // le quedaba vida: reanimado
            _rig.Death(Foe, killer: Me);

            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(2));
        }

        [Test]
        public void AwardPoints_UsesKindZoneAndDistance()
        {
            _model.Dispose();
            HitAttributionSettings settings = HitAttributionSettings.CreateDefault();
            settings.AwardPoints = true;
            _model = new HitAttributionModel(_rig.Bus, _rig.Clock, _locator, settings);
            _rig.Player(Me);

            _rig.Zone(Me, Foe, HitZone.Head, 50f);
            _rig.Damage(Foe, 0.3f, 0f, attacker: Me);
            _rig.Death(Foe, killer: Me, headshot: true);
            _rig.Damage(51, 0.3f, 0f, attacker: Me);
            _rig.Death(51, killer: Me);

            var points = _rig.Facts.Of<KillConfirmed>().ConvertAll(k => k.Points);
            Assert.That(points, Is.EqualTo(new[] { 100 + 50 + 25, 100 }));
        }

        [Test]
        public void ShowcasePath_DamageRequestedGivesTheAttacker()
        {
            _rig.Publish(new DamageRequested(new EntityId(Foe), 10f, DamageKind.Bullet, Vector3.zero, Vector3.forward,
                Vector3.zero, new EntityId(Me)));
            _rig.Publish(new DamageApplied(new EntityId(Foe), EntityKind.Enemy, 10f, 1f, 0.9f, DamageKind.Bullet, Vector3.zero,
                Vector3.forward));

            Assert.That(_rig.Facts.Count<HitConfirmed>(), Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- reinicio

        [Test]
        public void HardResync_ForgetsKillsAndPendingZones_ButKeepsThePlayer()
        {
            _rig.Zone(Me, Foe, HitZone.Head);
            _rig.Death(51, killer: Me);
            _rig.Resync(ResyncReason.SaveRestored);

            _rig.Damage(Foe, 1f, 0.5f, attacker: Me);
            Assert.That(_rig.Facts.Last<HitConfirmed>().Zone, Is.EqualTo(HitZone.Body), "la zona pendiente se olvidó");
            Assert.That(_model.Player, Is.EqualTo(new EntityId(Me)));

            _rig.Death(51, killer: Me);
            Assert.That(_rig.Facts.Count<KillConfirmed>(), Is.EqualTo(2));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Damage(Foe, 1f, 0.5f, attacker: Me);
            _rig.Death(Foe, killer: Me);

            Assert.That(_rig.Facts.Count<HitConfirmed>() + _rig.Facts.Count<KillConfirmed>(), Is.EqualTo(0));
        }
    }
}
