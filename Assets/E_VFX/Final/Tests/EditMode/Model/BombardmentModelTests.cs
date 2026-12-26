// VFXFinal · WP-13B · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// BombardmentModel: bengala al inicio, puntos deterministas por semilla dentro del disco, aviso con
    /// WhistleLeadSeconds de anticipación, superficie y altura del puerto (EC-01).
    /// </summary>
    [Category("Model")]
    public sealed class BombardmentModelTests
    {
        private ModelTestRig _rig;
        private FlatGroundFake _ground;
        private FactRecorder<SignalFlareRequested> _flares;
        private FactRecorder<ShellIncoming> _incoming;
        private FactRecorder<ExplosionOccurred> _explosions;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig();
            _ground = new FlatGroundFake(0.3f, SurfaceKind.Concrete);
            _flares = _rig.Record<SignalFlareRequested>();
            _incoming = _rig.Record<ShellIncoming>();
            _explosions = _rig.Record<ExplosionOccurred>();
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private BombardmentModel NewModel(BombardmentSettings settings)
        {
            return _rig.Own(new BombardmentModel(_rig.Bus, _rig.Scheduler, _ground, settings));
        }

        private void Request(Vector3 center, float radius, int shells, float duration, int seed)
        {
            _rig.Bus.Publish(new BombardmentRequested(center, radius, shells, duration, seed));
        }

        [Test]
        public void Ec01Timeline_FlareFirst_WhistlesFrom15_ImpactsBetween25And85()
        {
            // EC-01 (14 s): 0,5 pedido (radio 4, 5 proyectiles, 6 s, semilla fija); bengala desde 0,5; silbidos desde
            // 1,5; impactos entre 2,5 y 8,5.
            NewModel(BombardmentSettings.CreateDefault());
            _rig.At(0.5f, () => Request(new Vector3(0f, 0f, 2f), 4f, 5, 6f, 1234));

            _rig.RunTo(14f);

            Assert.That(_flares.Count, Is.EqualTo(1));
            Assert.That(_flares.Times[0], Is.EqualTo(0.5f).Within(0.02f));
            Assert.That(_incoming.Count, Is.EqualTo(5));
            Assert.That(_explosions.Count, Is.EqualTo(5));
            Assert.That(_incoming.Times[0], Is.EqualTo(1.5f).Within(0.02f));
            Assert.That(_explosions.Times[0], Is.EqualTo(2.5f).Within(0.02f));
            Assert.That(_explosions.Times[4], Is.EqualTo(8.5f).Within(0.02f));
            Assert.That(_flares.First.DurationSeconds, Is.GreaterThanOrEqualTo(8.0f), "la bengala dura hasta después del último impacto");
        }

        [Test]
        public void Sequence_FlarePrecedesEverything_AndEachShellWarnsWithLead()
        {
            NewModel(BombardmentSettings.CreateDefault());
            var order = new List<string>();
            using ISubscription a = _rig.Bus.Subscribe<SignalFlareRequested>((in SignalFlareRequested m) => order.Add("flare"));
            using ISubscription b = _rig.Bus.Subscribe<ShellIncoming>((in ShellIncoming m) => order.Add("in" + m.ShellIndex));
            using ISubscription c = _rig.Bus.Subscribe<ExplosionOccurred>((in ExplosionOccurred m) => order.Add("ex"));
            Request(Vector3.zero, 4f, 3, 2f, 9);

            _rig.Run(8f);

            Assert.That(order[0], Is.EqualTo("flare"));
            for (int i = 0; i < _explosions.Count; i++)
            {
                float lead = _explosions.Times[i] - _incoming.Times[i];
                Assert.That(lead, Is.EqualTo(1f).Within(0.02f), "WhistleLeadSeconds antes del impacto");
                Assert.That(_incoming.Items[i].SecondsToImpact, Is.EqualTo(1f).Within(1e-4f));
                Assert.That(_incoming.Items[i].ImpactPoint, Is.EqualTo(_explosions.Items[i].Position), "avisa el punto donde cae");
            }
        }

        [Test]
        public void Points_InsideDisk()
        {
            NewModel(BombardmentSettings.CreateDefault());
            var center = new Vector3(5f, 0f, -3f);
            Request(center, 4f, 40, 4f, 77);

            _rig.Run(10f);

            Assert.That(_explosions.Count, Is.EqualTo(40));
            for (int i = 0; i < _explosions.Count; i++)
            {
                Vector3 p = _explosions.Items[i].Position;
                float distance = new Vector2(p.x - center.x, p.z - center.z).magnitude;
                Assert.That(distance, Is.LessThanOrEqualTo(4f + 1e-4f));
            }
        }

        [Test]
        public void Points_DeterministicBySeed()
        {
            List<Vector3> a = ImpactsWithSeed(1234);
            List<Vector3> b = ImpactsWithSeed(1234);
            List<Vector3> c = ImpactsWithSeed(1235);

            Assert.That(b, Is.EqualTo(a), "misma semilla, mismas posiciones");
            Assert.That(c, Is.Not.EqualTo(a));
        }

        [Test]
        public void Points_IndependentOfScopeRandom()
        {
            var expected = new List<Vector3>();
            BombardmentModel.ImpactPoints(Vector3.zero, 4f, 5, 1234, expected);
            _rig.Random.Value01();
            _rig.Random.Value01();
            NewModel(BombardmentSettings.CreateDefault());
            Request(Vector3.zero, 4f, 5, 6f, 1234);

            _rig.Run(10f);

            for (int i = 0; i < 5; i++)
            {
                Assert.That(_explosions.Items[i].Position.x, Is.EqualTo(expected[i].x).Within(1e-5f));
                Assert.That(_explosions.Items[i].Position.z, Is.EqualTo(expected[i].z).Within(1e-5f));
            }
        }

        private static List<Vector3> ImpactsWithSeed(int seed)
        {
            using var rig = new ModelTestRig(seed + 100);
            rig.Own(new BombardmentModel(rig.Bus, rig.Scheduler, new FlatGroundFake(), BombardmentSettings.CreateDefault()));
            FactRecorder<ExplosionOccurred> explosions = rig.Record<ExplosionOccurred>();
            rig.Bus.Publish(new BombardmentRequested(Vector3.zero, 4f, 5, 6f, seed));
            rig.Run(10f);
            var points = new List<Vector3>();
            for (int i = 0; i < explosions.Count; i++)
            {
                points.Add(explosions.Items[i].Position);
            }

            return points;
        }

        [Test]
        public void Explosion_UsesSurfaceAndGroundFromProbe()
        {
            NewModel(BombardmentSettings.CreateDefault());
            Request(new Vector3(0f, 5f, 0f), 3f, 2, 1f, 3);

            _rig.Run(5f);

            for (int i = 0; i < _explosions.Count; i++)
            {
                ExplosionOccurred e = _explosions.Items[i];
                Assert.That(e.Kind, Is.EqualTo(ExplosionKind.Shell));
                Assert.That(e.Surface, Is.EqualTo(SurfaceKind.Concrete), "la superficie sale del puerto");
                Assert.That(e.Position.y, Is.EqualTo(0.3f), "a la altura del suelo, no del centro pedido");
                Assert.That(e.Normal, Is.EqualTo(Vector3.up));
                Assert.That(e.Radius, Is.EqualTo(2.5f));
                Assert.That(e.Power01, Is.EqualTo(1f));
            }

            Assert.That(_flares.First.Position.y, Is.EqualTo(0.3f));
            Assert.That(_ground.SurfaceCalls, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void Explosion_SamplesGroundAtImpactTime()
        {
            NewModel(BombardmentSettings.CreateDefault());
            Request(Vector3.zero, 3f, 1, 0f, 3);
            _rig.Run(1.5f);
            _ground.Surface = SurfaceKind.Metal;

            _rig.Run(2f);

            Assert.That(_explosions.First.Surface, Is.EqualTo(SurfaceKind.Metal));
        }

        [Test]
        public void ShellIndex_IsUniqueAcrossOverlappingRequests()
        {
            NewModel(BombardmentSettings.CreateDefault());
            Request(Vector3.zero, 3f, 3, 2f, 1);
            _rig.Run(0.5f);
            Request(new Vector3(10f, 0f, 0f), 3f, 3, 2f, 2);

            _rig.Run(8f);

            var seen = new HashSet<int>();
            for (int i = 0; i < _incoming.Count; i++)
            {
                Assert.That(seen.Add(_incoming.Items[i].ShellIndex), Is.True);
            }

            Assert.That(seen.Count, Is.EqualTo(6));
        }

        [Test]
        public void Request_ZeroValuesUseDefaults()
        {
            NewModel(BombardmentSettings.CreateDefault());

            Request(Vector3.zero, 0f, 0, 0f, 5);
            _rig.Run(5f);

            Assert.That(_explosions.Count, Is.EqualTo(5), "DefaultShells");
            for (int i = 0; i < _explosions.Count; i++)
            {
                Assert.That(new Vector2(_explosions.Items[i].Position.x, _explosions.Items[i].Position.z).magnitude,
                    Is.LessThanOrEqualTo(4f + 1e-4f), "DefaultRadius");
            }
        }

        [Test]
        public void ShortDelay_WarnsImmediatelyWithRemainingTime()
        {
            BombardmentSettings settings = BombardmentSettings.CreateDefault();
            settings.FirstImpactDelaySeconds = 0.4f;
            settings.WhistleLeadSeconds = 1f;
            NewModel(settings);

            Request(Vector3.zero, 2f, 1, 0f, 1);
            _rig.Run(2f);

            Assert.That(_incoming.Count, Is.EqualTo(1));
            Assert.That(_incoming.First.SecondsToImpact, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(_incoming.Times[0], Is.LessThan(_explosions.Times[0]));
        }

        [Test]
        public void Dispose_CancelsPendingShells()
        {
            BombardmentModel model = NewModel(BombardmentSettings.CreateDefault());
            Request(Vector3.zero, 4f, 5, 6f, 1);
            _rig.Run(3f);
            int done = _explosions.Count;

            model.Dispose();
            model.Dispose();
            _rig.Run(10f);

            Assert.That(done, Is.EqualTo(1));
            Assert.That(_explosions.Count, Is.EqualTo(done), "lo agendado se cancela");
            Assert.That(model.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            BombardmentModel model = NewModel(default);

            BombardmentSettings expected = BombardmentSettings.CreateDefault();
            Assert.That(model.Settings.WhistleLeadSeconds, Is.EqualTo(expected.WhistleLeadSeconds));
            Assert.That(model.Settings.FirstImpactDelaySeconds, Is.EqualTo(expected.FirstImpactDelaySeconds));
            Assert.That(model.Settings.ShellRadius, Is.EqualTo(expected.ShellRadius));
            Assert.That(model.Settings.DefaultShells, Is.EqualTo(expected.DefaultShells));
        }
    }
}
