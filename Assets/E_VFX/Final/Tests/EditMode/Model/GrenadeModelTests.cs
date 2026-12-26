// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// GrenadeModel: parábola analítica con gravedad, estallido al tocar el piso o al agotarse la mecha, rebotes
    /// opcionales y área de fuego de FireSeconds (EC-02).
    /// </summary>
    [Category("Model")]
    public sealed class GrenadeModelTests
    {
        private ModelTestRig _rig;
        private FlatGroundFake _ground;
        private FactRecorder<GrenadeFlightStarted> _flights;
        private FactRecorder<GrenadeBounced> _bounces;
        private FactRecorder<ExplosionOccurred> _explosions;
        private FactRecorder<FireAreaStarted> _areaStarts;
        private FactRecorder<FireAreaEnded> _areaEnds;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig();
            _ground = new FlatGroundFake(0f, SurfaceKind.Dirt);
            _flights = _rig.Record<GrenadeFlightStarted>();
            _bounces = _rig.Record<GrenadeBounced>();
            _explosions = _rig.Record<ExplosionOccurred>();
            _areaStarts = _rig.Record<FireAreaStarted>();
            _areaEnds = _rig.Record<FireAreaEnded>();
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private GrenadeModel NewModel(GrenadeSettings settings)
        {
            return _rig.Own(new GrenadeModel(_rig.Bus, _rig.Clock, _rig.Scheduler, _ground, settings));
        }

        private void Throw(Vector3 origin, Vector3 velocity, GrenadeKind kind, float fuse)
        {
            _rig.Bus.Publish(new GrenadeThrown(new EntityId(1), origin, velocity, kind, fuse));
        }

        /// <summary>Tiempo de contacto analítico con el piso y = h de una parábola que sale de y0 con vy.</summary>
        private static float ContactTime(float y0, float vy, float h, float g)
        {
            return (vy + Mathf.Sqrt(vy * vy + 2f * g * (y0 - h))) / g;
        }

        [Test]
        public void Thrown_PublishesFlightStarted()
        {
            NewModel(GrenadeSettings.CreateDefault());

            Throw(new Vector3(0f, 1.5f, 0f), new Vector3(4f, 4f, 0f), GrenadeKind.Incendiary, 1.6f);

            Assert.That(_flights.Count, Is.EqualTo(1));
            GrenadeFlightStarted f = _flights.First;
            Assert.That(f.GrenadeId, Is.GreaterThan(0));
            Assert.That(f.Origin, Is.EqualTo(new Vector3(0f, 1.5f, 0f)));
            Assert.That(f.Velocity, Is.EqualTo(new Vector3(4f, 4f, 0f)));
            Assert.That(f.FuseSeconds, Is.EqualTo(1.6f));
            Assert.That(f.Kind, Is.EqualTo(GrenadeKind.Incendiary));
        }

        [Test]
        public void Parabola_ExplodesAtAnalyticGroundContact()
        {
            NewModel(GrenadeSettings.CreateDefault());
            var origin = new Vector3(0f, 1.5f, 0f);
            var velocity = new Vector3(5f, 3f, 1f);
            Throw(origin, velocity, GrenadeKind.Fragmentation, 10f);

            _rig.Run(3f);

            float t = ContactTime(1.5f, 3f, 0f, 9.81f);
            Assert.That(_explosions.Count, Is.EqualTo(1));
            Vector3 p = _explosions.First.Position;
            Assert.That(p.x, Is.EqualTo(5f * t).Within(1e-3f));
            Assert.That(p.z, Is.EqualTo(1f * t).Within(1e-3f));
            Assert.That(p.y, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(_explosions.Times[0], Is.EqualTo(t).Within(1f / 60f + 1e-4f), "estalla en el cuadro del contacto");
        }

        [Test]
        public void Parabola_SameResultAtAnyFrameRate()
        {
            Vector3 slow = BurstPoint(1f / 20f);
            Vector3 fast = BurstPoint(1f / 144f);

            Assert.That((slow - fast).magnitude, Is.LessThan(1e-3f), "analítica: no depende del paso");
        }

        private static Vector3 BurstPoint(float deltaTime)
        {
            using var rig = new ModelTestRig();
            rig.Own(new GrenadeModel(rig.Bus, rig.Clock, rig.Scheduler, new FlatGroundFake(), GrenadeSettings.CreateDefault()));
            FactRecorder<ExplosionOccurred> explosions = rig.Record<ExplosionOccurred>();
            rig.Bus.Publish(new GrenadeThrown(EntityId.None, new Vector3(0f, 2f, 0f), new Vector3(6f, 5f, -2f), GrenadeKind.Fragmentation, 9f));
            rig.Run(4f, deltaTime);
            return explosions.First.Position;
        }

        [Test]
        public void Fuse_ExplodesMidAirAtFusePosition()
        {
            GrenadeModel model = NewModel(GrenadeSettings.CreateDefault());
            var origin = new Vector3(0f, 1f, 0f);
            var velocity = new Vector3(3f, 8f, 0f);
            Throw(origin, velocity, GrenadeKind.Fragmentation, 0.5f);

            _rig.Run(1f);

            Assert.That(_explosions.Count, Is.EqualTo(1));
            Vector3 expected = model.PositionAt(origin, velocity, 0.5f);
            Assert.That((_explosions.First.Position - expected).magnitude, Is.LessThan(1e-3f));
            Assert.That(_explosions.First.Position.y, Is.GreaterThan(1f), "en el aire");
            Assert.That(_explosions.Times[0], Is.EqualTo(0.5f).Within(1f / 60f + 1e-4f));
        }

        [Test]
        public void Ground_HeightComesFromProbe()
        {
            _ground.Height = 0.3f;
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 1.5f, 0f), new Vector3(2f, 2f, 0f), GrenadeKind.Fragmentation, 10f);

            _rig.Run(3f);

            float t = ContactTime(1.5f, 2f, 0.3f, 9.81f);
            Assert.That(_explosions.First.Position.y, Is.EqualTo(0.3f).Within(1e-4f));
            Assert.That(_explosions.First.Position.x, Is.EqualTo(2f * t).Within(1e-3f));
            Assert.That(_ground.HeightCalls, Is.GreaterThan(0));
        }

        [Test]
        public void Ground_StepHeightIsHonored()
        {
            _ground.HeightFunction = p => p.x > 2f ? 1f : 0f;   // escalón de 1 m a partir de x = 2
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 1.5f, 0f), new Vector3(3f, 2f, 0f), GrenadeKind.Fragmentation, 10f);

            _rig.Run(3f);

            Assert.That(_explosions.First.Position.y, Is.EqualTo(1f).Within(1e-4f), "estalla sobre el escalón");
            Assert.That(_explosions.First.Position.x, Is.GreaterThan(2f));
        }

        [Test]
        public void Explosion_KindRadiusPowerAndSurface()
        {
            _ground.Surface = SurfaceKind.Wood;
            NewModel(GrenadeSettings.CreateDefault());

            Throw(new Vector3(0f, 1f, 0f), new Vector3(1f, 1f, 0f), GrenadeKind.Incendiary, 5f);
            Throw(new Vector3(10f, 1f, 0f), new Vector3(1f, 1f, 0f), GrenadeKind.Fragmentation, 5f);
            _rig.Run(2f);

            Assert.That(_explosions.Count, Is.EqualTo(2));
            ExplosionOccurred incendiary = _explosions.Items[0].Kind == ExplosionKind.Incendiary ? _explosions.Items[0] : _explosions.Items[1];
            ExplosionOccurred frag = _explosions.Items[0].Kind == ExplosionKind.Grenade ? _explosions.Items[0] : _explosions.Items[1];
            Assert.That(incendiary.Kind, Is.EqualTo(ExplosionKind.Incendiary));
            Assert.That(incendiary.Radius, Is.EqualTo(2.5f));
            Assert.That(incendiary.Power01, Is.EqualTo(0.5f));
            Assert.That(frag.Kind, Is.EqualTo(ExplosionKind.Grenade));
            Assert.That(frag.Radius, Is.EqualTo(4f));
            Assert.That(incendiary.Surface, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(incendiary.Normal, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Incendiary_FireAreaLastsFireSeconds()
        {
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 0f, 0f), GrenadeKind.Incendiary, 5f);

            _rig.Run(10f);

            Assert.That(_areaStarts.Count, Is.EqualTo(1));
            Assert.That(_areaEnds.Count, Is.EqualTo(1));
            Assert.That(_areaStarts.First.Radius, Is.EqualTo(2.5f));
            Assert.That(_areaStarts.First.DurationSeconds, Is.EqualTo(7f));
            Assert.That(_areaEnds.First.AreaId, Is.EqualTo(_areaStarts.First.AreaId));
            Assert.That(_areaEnds.Times[0] - _areaStarts.Times[0], Is.EqualTo(7f).Within(1f / 60f + 1e-4f));
            Assert.That(_areaStarts.First.Position, Is.EqualTo(_explosions.First.Position));
        }

        [Test]
        public void Incendiary_MidAirBurst_PutsFireOnTheGround()
        {
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 3f, 0f), new Vector3(0f, 1f, 0f), GrenadeKind.Incendiary, 0.2f);

            _rig.Run(1f);

            Assert.That(_explosions.First.Position.y, Is.GreaterThan(2f));
            Assert.That(_areaStarts.First.Position.y, Is.EqualTo(0f), "el área de fuego queda en el suelo");
        }

        [Test]
        public void Fragmentation_HasNoFireArea()
        {
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 1f, 0f), new Vector3(1f, 1f, 0f), GrenadeKind.Fragmentation, 5f);

            _rig.Run(10f);

            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_areaStarts.Count, Is.EqualTo(0));
            Assert.That(_areaEnds.Count, Is.EqualTo(0));
        }

        [Test]
        public void Bounce_OptionalBouncesBeforeBursting()
        {
            GrenadeSettings settings = GrenadeSettings.CreateDefault();
            settings.MaxBounces = 1;
            settings.Restitution = 0.5f;
            settings.Friction = 0.8f;
            NewModel(settings);
            Throw(new Vector3(0f, 1.5f, 0f), new Vector3(4f, 3f, 0f), GrenadeKind.Fragmentation, 10f);

            _rig.Run(4f);

            float t1 = ContactTime(1.5f, 3f, 0f, 9.81f);
            float vy = 3f - 9.81f * t1;
            float vyAfter = -vy * 0.5f;
            float t2 = 2f * vyAfter / 9.81f;
            Assert.That(_bounces.Count, Is.EqualTo(1));
            Assert.That(_bounces.First.Point.x, Is.EqualTo(4f * t1).Within(1e-3f));
            Assert.That(_bounces.First.Point.y, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(_bounces.First.Normal, Is.EqualTo(Vector3.up));
            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_explosions.First.Position.x, Is.EqualTo(4f * t1 + 4f * 0.8f * t2).Within(0.01f), "segundo contacto");
        }

        [Test]
        public void Bounce_NoneByDefault()
        {
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 1.5f, 0f), new Vector3(4f, 3f, 0f), GrenadeKind.Fragmentation, 10f);

            _rig.Run(4f);

            Assert.That(_bounces.Count, Is.EqualTo(0));
            Assert.That(_explosions.Count, Is.EqualTo(1));
        }

        [Test]
        public void Ec02Timeline_BurstAt21_FireEndsAt91()
        {
            // EC-02: 0,5 lanzamiento (mecha 1,6 s); 2,1 estallido y área de fuego de 7 s; 9,1 fin del área.
            NewModel(GrenadeSettings.CreateDefault());
            _rig.At(0.5f, () => Throw(new Vector3(-4f, 1.5f, 0f), new Vector3(3f, 7f, 0f), GrenadeKind.Incendiary, 1.6f));

            _rig.RunTo(14f);

            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_explosions.Times[0], Is.EqualTo(2.1f).Within(1f / 60f + 1e-3f));
            Assert.That(_areaStarts.Times[0], Is.EqualTo(2.1f).Within(1f / 60f + 1e-3f));
            Assert.That(_areaEnds.Times[0], Is.EqualTo(9.1f).Within(1f / 30f + 1e-3f));
        }

        [Test]
        public void MaxFlight_CapsEndlessFlights()
        {
            _ground.Height = -1000f;
            NewModel(GrenadeSettings.CreateDefault());
            Throw(Vector3.zero, new Vector3(1f, 0f, 0f), GrenadeKind.Fragmentation, 100f);

            _rig.Run(11f);

            Assert.That(_explosions.Count, Is.EqualTo(1));
            Assert.That(_explosions.Times[0], Is.EqualTo(10f).Within(1f / 60f + 1e-4f));
        }

        [Test]
        public void ZeroFuse_UsesDefaultFuse()
        {
            NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 200f, 0f), Vector3.zero, GrenadeKind.Fragmentation, 0f);

            _rig.Run(4f);

            Assert.That(_flights.First.FuseSeconds, Is.EqualTo(3f));
            Assert.That(_explosions.Times[0], Is.EqualTo(3f).Within(1f / 60f + 1e-4f));
        }

        [Test]
        public void Grenades_HaveDistinctIds()
        {
            GrenadeModel model = NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 1f, 0f), new Vector3(1f, 1f, 0f), GrenadeKind.Fragmentation, 5f);
            Throw(new Vector3(0f, 1f, 0f), new Vector3(1f, 1f, 0f), GrenadeKind.Fragmentation, 5f);

            Assert.That(model.FlyingCount, Is.EqualTo(2));
            Assert.That(_flights.Items[0].GrenadeId, Is.Not.EqualTo(_flights.Items[1].GrenadeId));

            _rig.Run(2f);
            Assert.That(model.FlyingCount, Is.EqualTo(0));
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            GrenadeModel model = NewModel(default);

            GrenadeSettings expected = GrenadeSettings.CreateDefault();
            Assert.That(model.Settings.Gravity, Is.EqualTo(expected.Gravity));
            Assert.That(model.Settings.FireSeconds, Is.EqualTo(expected.FireSeconds));
            Assert.That(model.Settings.MaxBounces, Is.EqualTo(0));
            Assert.That(model.Settings.DefaultFuseSeconds, Is.EqualTo(expected.DefaultFuseSeconds));
        }

        [Test]
        public void Dispose_CancelsFlightsAndFireEnd()
        {
            GrenadeModel model = NewModel(GrenadeSettings.CreateDefault());
            Throw(new Vector3(0f, 0.2f, 0f), new Vector3(1f, 0f, 0f), GrenadeKind.Incendiary, 5f);
            _rig.Run(1f);
            Throw(new Vector3(0f, 1f, 0f), new Vector3(1f, 5f, 0f), GrenadeKind.Fragmentation, 5f);

            model.Dispose();
            model.Dispose();
            _rig.Run(10f);

            Assert.That(_explosions.Count, Is.EqualTo(1), "la segunda no estalla");
            Assert.That(_areaEnds.Count, Is.EqualTo(0), "el fin agendado se cancela");
        }
    }
}
