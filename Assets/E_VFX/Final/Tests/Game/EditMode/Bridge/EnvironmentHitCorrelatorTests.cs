// VFXFinal · WP-12 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// EnvironmentHitCorrelator: el evento llega antes que el collider (Projectile.cs:604/611) y cada explosión publica
    /// un EnvironmentHitEvent(Ground) (Projectile.cs:1085). Las fotos reproducen el orden real del juego.
    /// </summary>
    [Category("Bridge")]
    public sealed class EnvironmentHitCorrelatorTests
    {
        private static readonly EntityId Shooter = new EntityId(42);
        private static readonly Vector3 P = new Vector3(3f, 0f, 7f);

        private SurfaceClassifier _classifier;
        private ExplosionDeduper _deduper;
        private EnvironmentHitCorrelator _correlator;
        private List<ResolvedImpact> _impacts;
        private List<ExplosionObserved> _explosions;

        [SetUp]
        public void SetUp()
        {
            _classifier = SurfaceClassifier.CreateStrategicPoint();
            _deduper = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            _correlator = new EnvironmentHitCorrelator(_classifier, _deduper);
            _impacts = new List<ResolvedImpact>();
            _explosions = new List<ExplosionObserved>();
        }

        private static WorldImpactSnapshot Snap(
            int serial, string collider = null, string root = null, bool marker = false, int immediate = 0, int deferred = 0,
            int dropped = 0, bool explosive = false)
        {
            return new WorldImpactSnapshot(serial, collider, root, marker, explosive, immediate, deferred, dropped);
        }

        private static EnvironmentHit Hit(EnvironmentHitClass c, Vector3 point, float time = 1f)
        {
            return new EnvironmentHit(Shooter, c, point, time);
        }

        /// <summary>LateUpdate del puente: primero el correlador, después el deduplicador.</summary>
        private void EndOfFrame(in WorldImpactSnapshot snapshot, float now, LevelTheme theme = LevelTheme.Forest)
        {
            _correlator.Flush(snapshot, theme, true, _impacts);
            _deduper.Flush(now, _explosions);
        }

        [Test]
        public void BulletOnObstacle_UsesTheColliderSetAfterTheEvent_NotTheStaleOne()
        {
            // En el evento, UltimoColliderDelMundo todavía es el del tiro anterior (una mata).
            _correlator.Observe(Hit(EnvironmentHitClass.Obstacle, P), Snap(5, "Mata", "P_Op_Mata_2"));
            EndOfFrame(Snap(6, "Cube", "P_Mod_Muro_Recto (3)", true), 1f);

            Assert.That(_impacts.Count, Is.EqualTo(1));
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(_impacts[0].SurfaceSource, Is.EqualTo(SurfaceSource.Rule));
            Assert.That(_impacts[0].Origin, Is.EqualTo(ImpactOrigin.BulletOnCollider));
            Assert.That(_impacts[0].Shooter, Is.EqualTo(Shooter));
            Assert.That(_impacts[0].Point, Is.EqualTo(P));
            Assert.That(_explosions.Count, Is.EqualTo(0));
        }

        [Test]
        public void TwoBulletsInOneFrame_EachGetsItsOwnCollider()
        {
            // Ráfaga: la foto del segundo evento describe al primero; la de LateUpdate, al segundo.
            _correlator.Observe(Hit(EnvironmentHitClass.Obstacle, P), Snap(5, "Old", "P_Op_Mata"));
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P + Vector3.right), Snap(6, "Cube", "P_Env_Caja_Madera", true));
            EndOfFrame(Snap(7, "Tile", "P_Op_Suelo_1_3"), 1f);

            Assert.That(_impacts.Count, Is.EqualTo(2));
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(_impacts[1].Surface, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(_impacts[1].Origin, Is.EqualTo(ImpactOrigin.BulletOnCollider));
        }

        [Test]
        public void ExplosiveBarrel_IsMetal()
        {
            _correlator.Observe(Hit(EnvironmentHitClass.Obstacle, P), Snap(1));
            EndOfFrame(Snap(2, "Cuerpo", "Cobertura_07", true, explosive: true), 1f);
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(_impacts[0].SurfaceSource, Is.EqualTo(SurfaceSource.Marker));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void HandGrenade_GroundEchoIsDropped_AndOneGrenadeExplosionGoesOut(bool grenadeEventFirst)
        {
            // Granada.cs:285-287: ExplodeAt (publica Ground y suma ExplosionesConEfectoInmediato) y GrenadeExplodedEvent.
            var grenade = new ExplosionReport(ExplosionSource.HandGrenade, ExplosionKind.Grenade, P + new Vector3(0f, -0.15f, 0f),
                Vector3.up, 6f, 1f, SurfaceKind.Dirt, false, Shooter, EntityId.None, 1f);
            if (grenadeEventFirst)
            {
                _deduper.Report(grenade);
            }

            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P), Snap(10, immediate: 3));
            if (!grenadeEventFirst)
            {
                _deduper.Report(grenade);
            }

            EndOfFrame(Snap(10, immediate: 4), 1f);

            Assert.That(_impacts.Count, Is.EqualTo(0), "el eco no es un impacto de bala");
            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_explosions[0].Source, Is.EqualTo(ExplosionSource.HandGrenade));
            Assert.That(_correlator.EchoesSuppressedTotal, Is.EqualTo(1));
            Assert.That(_correlator.InferredExplosionsTotal, Is.EqualTo(0));
        }

        [Test]
        public void TankShell_WithoutOwnEvent_BecomesAProjectileExplosion()
        {
            // Projectile.ExplodeAt del cañón: sólo el eco Ground y el contador de explosiones inmediatas.
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P), Snap(10, immediate: 3));
            EndOfFrame(Snap(10, immediate: 4), 1f, LevelTheme.Road);

            Assert.That(_impacts.Count, Is.EqualTo(0));
            Assert.That(_explosions.Count, Is.EqualTo(1));
            ExplosionObserved e = _explosions[0];
            Assert.That(e.Source, Is.EqualTo(ExplosionSource.Projectile));
            Assert.That(e.Kind, Is.EqualTo(ExplosionKind.Shell));
            Assert.That(e.Position, Is.EqualTo(P));
            Assert.That(e.Instigator, Is.EqualTo(Shooter));
            Assert.That(e.Surface, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(e.Radius, Is.EqualTo(ExplosionDedupSettings.Standard().InferredRadius));
        }

        [Test]
        public void BulletBelowGroundHeight_WithoutCollider_IsAGroundPlaneHit()
        {
            // Projectile.cs:422: Ground sin collider, sin serie y sin explosión.
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P), Snap(10, immediate: 3));
            EndOfFrame(Snap(10, immediate: 3), 1f, LevelTheme.City);

            Assert.That(_impacts.Count, Is.EqualTo(1));
            Assert.That(_impacts[0].Origin, Is.EqualTo(ImpactOrigin.BulletOnGroundPlane));
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(_impacts[0].SurfaceSource, Is.EqualTo(SurfaceSource.Theme));
            Assert.That(_explosions.Count, Is.EqualTo(0));
        }

        [Test]
        public void DeferredEffects_EchoFramesLater_IsMatchedToThePublishedGrenade()
        {
            // Cuadro 1: la granada explota pero el efecto se difiere (ExplosionesDiferidas 0 -> 1); el evento sale ya.
            _correlator.Flush(Snap(0), LevelTheme.Forest, true, _impacts);   // línea de base
            _deduper.Report(new ExplosionReport(ExplosionSource.HandGrenade, ExplosionKind.Grenade, P, Vector3.up, 6f, 1f,
                SurfaceKind.Dirt, false, Shooter, EntityId.None, 1f));
            EndOfFrame(Snap(0, deferred: 1), 1f);
            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_correlator.DeferredCredits, Is.EqualTo(1));

            // Cuadro 3: BombearEfectosDeExplosion publica el Ground, sin tocar ningún contador.
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P, 1.05f), Snap(0, deferred: 1));
            EndOfFrame(Snap(0, deferred: 1), 1.05f);

            Assert.That(_impacts.Count, Is.EqualTo(0));
            Assert.That(_explosions.Count, Is.EqualTo(1), "el eco tardío no es otra explosión");
            Assert.That(_correlator.DeferredCredits, Is.EqualTo(0));
            Assert.That(_correlator.EchoesSuppressedTotal, Is.EqualTo(1));
        }

        [Test]
        public void DeferredProjectileExplosion_WithoutEvent_IsInferredFromItsCredit()
        {
            _correlator.Flush(Snap(0), LevelTheme.Forest, true, _impacts);
            EndOfFrame(Snap(0, deferred: 1), 1f);   // un cohete explotó, efecto diferido
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P, 1.04f), Snap(0, deferred: 1));
            EndOfFrame(Snap(0, deferred: 1), 1.04f);

            Assert.That(_impacts.Count, Is.EqualTo(0));
            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_explosions[0].Source, Is.EqualTo(ExplosionSource.Projectile));
        }

        [Test]
        public void DroppedDeferredEffects_LeaveNoCredit()
        {
            _correlator.Flush(Snap(0), LevelTheme.Forest, true, _impacts);
            EndOfFrame(Snap(0, deferred: 2, dropped: 2), 1f);   // la cola se llenó: esos efectos nunca salen
            Assert.That(_correlator.DeferredCredits, Is.EqualTo(0));
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P, 1.1f), Snap(0, deferred: 2, dropped: 2));
            EndOfFrame(Snap(0, deferred: 2, dropped: 2), 1.1f);
            Assert.That(_impacts.Count, Is.EqualTo(1));
            Assert.That(_impacts[0].Origin, Is.EqualTo(ImpactOrigin.BulletOnGroundPlane));
        }

        [Test]
        public void ImmediateExplosion_NearAnOldOne_IsANewExplosion()
        {
            // Dos cañonazos al mismo blanco con medio segundo de diferencia: el segundo no es eco del primero.
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P, 1f), Snap(0, immediate: 0));
            EndOfFrame(Snap(0, immediate: 1), 1f);
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, P, 1.5f), Snap(0, immediate: 1));
            EndOfFrame(Snap(0, immediate: 2), 1.5f);
            Assert.That(_explosions.Count, Is.EqualTo(2));
        }

        [Test]
        public void VehicleHit_IsMetal_WithoutWaitingForTheCollider()
        {
            _correlator.Observe(Hit(EnvironmentHitClass.Vehicle, P), Snap(3));
            EndOfFrame(Snap(3), 1f);
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(_impacts[0].Origin, Is.EqualTo(ImpactOrigin.BulletOnVehicle));
        }

        [Test]
        public void ObstacleWithoutSerialChange_FallsBackToCover()
        {
            _correlator.Observe(Hit(EnvironmentHitClass.Obstacle, P), Snap(3, "X", "P_Op_Mata"));
            EndOfFrame(Snap(3, "X", "P_Op_Mata"), 1f);
            Assert.That(_impacts[0].Origin, Is.EqualTo(ImpactOrigin.BulletOnUnknownObstacle));
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Concrete));
        }

        [Test]
        public void MixedFrame_BulletGrenadeAndShell_KeepTheirOwnMeaning()
        {
            var grenadeAt = new Vector3(20f, 0f, 0f);
            var shellAt = new Vector3(-20f, 0f, 0f);
            _correlator.Observe(Hit(EnvironmentHitClass.Obstacle, P), Snap(1, immediate: 0));
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, grenadeAt), Snap(2, "Cube", "P_Esc_Saco_C2", true, immediate: 0));
            _deduper.Report(new ExplosionReport(ExplosionSource.HandGrenade, ExplosionKind.Grenade, grenadeAt, Vector3.up, 6f, 1f,
                SurfaceKind.Dirt, false, Shooter, EntityId.None, 1f));
            _correlator.Observe(Hit(EnvironmentHitClass.Ground, shellAt), Snap(2, "Cube", "P_Esc_Saco_C2", true, immediate: 1));
            EndOfFrame(Snap(2, "Cube", "P_Esc_Saco_C2", true, immediate: 2), 1f);

            Assert.That(_impacts.Count, Is.EqualTo(1));
            Assert.That(_impacts[0].Surface, Is.EqualTo(SurfaceKind.Dirt));   // sacos
            Assert.That(_explosions.Count, Is.EqualTo(2));
            Assert.That(_explosions[0].Source, Is.EqualTo(ExplosionSource.HandGrenade));
            Assert.That(_explosions[1].Source, Is.EqualTo(ExplosionSource.Projectile));
            Assert.That(_explosions[1].Position, Is.EqualTo(shellAt));
        }

        [Test]
        public void GameCountersReset_DoesNotInventCredits()
        {
            _correlator.Flush(Snap(0, deferred: 5), LevelTheme.Forest, true, _impacts);
            EndOfFrame(Snap(0, deferred: 0), 1f);   // SubsystemRegistration del juego los puso en 0
            Assert.That(_correlator.DeferredCredits, Is.EqualTo(0));
            EndOfFrame(Snap(0, deferred: 1), 1.1f);
            Assert.That(_correlator.DeferredCredits, Is.EqualTo(1));
        }

        [Test]
        public void Reset_DropsPendingHits_AndCredits()
        {
            _correlator.Flush(Snap(0), LevelTheme.Forest, true, _impacts);
            EndOfFrame(Snap(0, deferred: 1), 1f);
            _correlator.Observe(Hit(EnvironmentHitClass.Obstacle, P), Snap(0));
            _correlator.Reset();
            Assert.That(_correlator.PendingCount, Is.EqualTo(0));
            Assert.That(_correlator.DeferredCredits, Is.EqualTo(0));
            EndOfFrame(Snap(9), 2f);
            Assert.That(_impacts.Count, Is.EqualTo(0));
            Assert.That(() => _correlator.Flush(Snap(9), LevelTheme.Forest, true, null), Throws.ArgumentNullException);
        }

        [Test]
        public void ResolvedImpact_BuildsTheFase1BulletHit()
        {
            var impact = new ResolvedImpact(Shooter, P, SurfaceKind.Wood, SurfaceSource.Rule, EnvironmentHitClass.Obstacle,
                ImpactOrigin.BulletOnCollider);
            BulletHit hit = impact.ToBulletHit(Vector3.back, new EntityId(-4), Vector3.forward, 25f);
            Assert.That(hit.Point, Is.EqualTo(P));
            Assert.That(hit.Normal, Is.EqualTo(Vector3.back));
            Assert.That(hit.Surface, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(hit.Target, Is.EqualTo(new EntityId(-4)));
            Assert.That(hit.Direction, Is.EqualTo(Vector3.forward));
            Assert.That(hit.Damage, Is.EqualTo(25f));
        }
    }
}
