// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// PS-03 · Fuego y chispas: controller (hechos -> FireFxCue, ritmo de actualización), escenario (dentro del loop y
    /// cadena completa con los modelos reales), regla de robo del emisor más débil y parpadeo de la luz. Sin Unity.
    /// </summary>
    [TestFixture]
    [Category("Ps03_FuegoChispas")]
    public sealed class Ps03_FuegoChispasTests
    {
        private const float Loop = 8f;

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_AreaStartAndEnd_PublishOnAndOff()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new FireAreaStarted(3, new Vector3(1f, 0.3f, 2f), 1.2f, 6f));

            Assert.That(rig.Fires.Count, Is.EqualTo(1));
            FireFxCue on = rig.Fires[0];
            Assert.That(on.Active, Is.True);
            Assert.That(on.FireId, Is.EqualTo(Ps03_FuegoChispasController.AreaFireId(3)));
            Assert.That(on.FireId, Is.LessThan(0), "las áreas usan ids negativos");
            Assert.That(on.Radius, Is.EqualTo(1.2f));
            Assert.That(on.Intensity01, Is.EqualTo(1f));
            Assert.That(on.Position, Is.EqualTo(new Vector3(1f, 0.3f, 2f)));

            rig.Domain.Publish(new FireAreaEnded(3, new Vector3(1f, 0.3f, 2f)));
            Assert.That(rig.Fires.Count, Is.EqualTo(2));
            Assert.That(rig.Fires[1].Active, Is.False);
            Assert.That(rig.Fires[1].FireId, Is.EqualTo(on.FireId));
            Assert.That(rig.Controller.ActiveFireCount, Is.EqualTo(0));
        }

        [Test]
        public void Controller_Ignition_UsesFlammableRadiusAndInitialIntensity()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new IgnitionStarted(new EntityId(7), new Vector3(0f, 1f, 0f)));

            Assert.That(rig.Fires.Count, Is.EqualTo(1));
            Assert.That(rig.Fires[0].FireId, Is.EqualTo(7));
            Assert.That(rig.Fires[0].Radius, Is.EqualTo(rig.Settings.FlammableRadius));
            Assert.That(rig.Fires[0].Intensity01, Is.EqualTo(rig.Settings.IgnitionIntensity01));
            Assert.That(rig.Fires[0].Active, Is.True);
        }

        [Test]
        public void Controller_BurnProgress_IsThrottledAndFlushedInTick()
        {
            using var rig = new ControllerRig();
            var id = new EntityId(4);
            rig.Domain.Publish(new IgnitionStarted(id, Vector3.zero));
            rig.Step(0.2f);
            rig.Domain.Publish(new BurnProgressChanged(id, 0.1f, 1f));
            Assert.That(rig.Fires.Count, Is.EqualTo(2), "pasó el intervalo: se publica en el acto");
            Assert.That(rig.Fires[1].Intensity01, Is.EqualTo(1f).Within(1e-5f));

            rig.Step(0.03f);
            rig.Domain.Publish(new BurnProgressChanged(id, 0.12f, 0.5f));
            Assert.That(rig.Fires.Count, Is.EqualTo(2), "dentro de los 0,1 s queda pendiente");

            rig.Step(0.03f);
            Assert.That(rig.Fires.Count, Is.EqualTo(2));
            rig.Step(0.05f);
            Assert.That(rig.Fires.Count, Is.EqualTo(3), "Tick publica lo pendiente al vencer el intervalo");
            float expected = Mathf.Lerp(rig.Settings.MinHeatIntensity01, 1f, 0.5f);
            Assert.That(rig.Fires[2].Intensity01, Is.EqualTo(expected).Within(1e-5f));
        }

        [Test]
        public void Controller_BurnProgress_IgnoresTinyChangesAndUnknownFires()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new BurnProgressChanged(new EntityId(99), 0.5f, 0.5f));
            Assert.That(rig.Fires.Count, Is.EqualTo(0), "un nodo sin fuego no publica");

            var id = new EntityId(5);
            rig.Domain.Publish(new IgnitionStarted(id, Vector3.zero));
            rig.Step(0.5f);
            float sameIntensity = rig.Settings.IgnitionIntensity01;
            float heat = (sameIntensity - rig.Settings.MinHeatIntensity01) / (1f - rig.Settings.MinHeatIntensity01);
            rig.Domain.Publish(new BurnProgressChanged(id, 0.2f, heat + 0.001f));
            Assert.That(rig.Fires.Count, Is.EqualTo(1), "cambio menor a MinChange: no se republica");
        }

        [Test]
        public void Controller_BurnedOut_TurnsOffOnce()
        {
            using var rig = new ControllerRig();
            var id = new EntityId(8);
            rig.Domain.Publish(new IgnitionStarted(id, new Vector3(2f, 0f, 0f)));
            rig.Domain.Publish(new BurnedOut(id));
            rig.Domain.Publish(new BurnedOut(id));
            Assert.That(rig.Fires.Count, Is.EqualTo(2));
            Assert.That(rig.Fires[1].Active, Is.False);
            Assert.That(rig.Fires[1].Position, Is.EqualTo(new Vector3(2f, 0f, 0f)), "apaga en la posición donde se encendió");
        }

        [Test]
        public void Controller_Dispose_ReleasesDomainSubscriptions()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var controller = new Ps03_FuegoChispasController(domain, cues, new ManualClock(), log, Ps03_FuegoChispasControllerSettings.CreateDefault());
            Assert.That(domain.SubscriptionCount, Is.EqualTo(5));
            controller.Dispose();
            controller.Dispose();
            Assert.That(domain.SubscriptionCount, Is.EqualTo(0));
            Assert.That(log.Errors, Is.Empty);
        }

        [Test]
        public void Settings_Resolved_ReplacesInvalidValues()
        {
            Ps03_FuegoChispasControllerSettings resolved = default(Ps03_FuegoChispasControllerSettings).Resolved();
            Ps03_FuegoChispasControllerSettings defaults = Ps03_FuegoChispasControllerSettings.CreateDefault();
            Assert.That(resolved.AreaIntensity01, Is.EqualTo(defaults.AreaIntensity01));
            Assert.That(resolved.FlammableRadius, Is.EqualTo(defaults.FlammableRadius));
            Assert.That(resolved.UpdateIntervalSeconds, Is.EqualTo(defaults.UpdateIntervalSeconds));
            Assert.That(resolved.MinChange, Is.EqualTo(defaults.MinChange));
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var station = new StationRig(Loop);
            var scenario = new Ps03_FuegoChispasScenario();
            scenario.Begin(station.Context);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(Loop));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(3));
        }

        [Test]
        public void Scenario_WithRealModels_LightsAreaAndTurnsItOff()
        {
            using var station = new StationRig(Loop);
            var scenario = new Ps03_FuegoChispasScenario();
            scenario.Begin(station.Context);
            station.Run(scenario, Loop - 0.05f);

            List<FireFxCue> fires = station.Fires;
            Assert.That(fires.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(fires[0].Active, Is.True);
            Assert.That(station.FireTimes[0], Is.InRange(0.3f, 0.55f), "el área se enciende poco después de 0,3 s (estallido al tocar el piso)");
            Assert.That(fires[0].Radius, Is.EqualTo(1.2f).Within(1e-4f));
            Assert.That(fires[0].Position.y, Is.EqualTo(StationRig.Floor).Within(1e-3f));

            int off = fires.FindIndex(f => !f.Active);
            Assert.That(off, Is.GreaterThan(0), "el área se apaga dentro del loop");
            Assert.That(station.FireTimes[off], Is.InRange(6.2f, 6.7f));
            Assert.That(fires[off].FireId, Is.EqualTo(fires[0].FireId));
            Assert.That(station.WindCues, Is.GreaterThanOrEqualTo(2), "viento calmo y ráfaga");
            Assert.That(station.Log.Errors, Is.Empty);
        }

        // ------------------------------------------------------------------ vista: reglas puras

        [Test]
        public void Selection_WeakestPrefersExtinguished()
        {
            var scores = new List<float>
            {
                FireEmitterSelection.Score(true, 0.6f),
                FireEmitterSelection.Score(false, 0.9f),
                FireEmitterSelection.Score(true, 0.2f),
            };
            Assert.That(FireEmitterSelection.Weakest(scores), Is.EqualTo(1));
            Assert.That(FireEmitterSelection.ShouldSteal(scores[1], 0.05f), Is.True, "uno apagado siempre cede el lugar");
            scores.RemoveAt(1);
            Assert.That(FireEmitterSelection.Weakest(scores), Is.EqualTo(1));
            Assert.That(FireEmitterSelection.ShouldSteal(0.2f, 0.2f), Is.False, "a igual intensidad no se roba");
            Assert.That(FireEmitterSelection.Weakest(new List<float>()), Is.EqualTo(-1));
        }

        [Test]
        public void Selection_TwentyFires_KeepTwelveStrongest()
        {
            // La misma regla que aplica Ps03_FuegoChispasView con el pool lleno (ficha 18, aceptación f).
            const int max = 12;
            var kept = new List<float>();
            var random = new XorShiftRandom(18);
            var all = new List<float>();
            for (int i = 0; i < 20; i++)
            {
                float incoming = random.Range(0.05f, 1f);
                all.Add(incoming);
                if (kept.Count < max)
                {
                    kept.Add(incoming);
                    continue;
                }

                int weakest = FireEmitterSelection.Weakest(kept);
                if (FireEmitterSelection.ShouldSteal(kept[weakest], incoming))
                {
                    kept[weakest] = incoming;
                }
            }

            Assert.That(kept.Count, Is.EqualTo(max));
            all.Sort();
            all.Reverse();
            kept.Sort();
            kept.Reverse();
            for (int i = 0; i < max; i++)
            {
                Assert.That(kept[i], Is.EqualTo(all[i]), "quedan los 12 más intensos");
            }
        }

        [Test]
        public void Flicker_StaysInRange_AndVariesTenToFortyPercent()
        {
            const float amplitude = 0.3f;
            const float frequency = 7f;
            float min = float.MaxValue;
            float max = float.MinValue;
            for (int i = 0; i <= 600; i++)
            {
                float t = i / 600f;
                float f = Ps03_FuegoChispasViewConfig.FlickerAt(t, 12.3f, amplitude, frequency);
                Assert.That(f, Is.InRange(1f - amplitude - 1e-5f, 1f + 1e-5f));
                min = Mathf.Min(min, f);
                max = Mathf.Max(max, f);
            }

            float variation = (max - min) / max;
            Assert.That(variation, Is.InRange(0.1f, 0.4f), "aceptación (d): la luz varía entre 10 y 40 % en 1 s");
        }

        // ------------------------------------------------------------------ apoyo

        private sealed class ControllerRig : System.IDisposable
        {
            private readonly ISubscription _subscription;

            public ControllerRig()
            {
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                Clock = new ManualClock();
                Settings = Ps03_FuegoChispasControllerSettings.CreateDefault();
                Controller = new Ps03_FuegoChispasController(Domain, Cues, Clock, Log, Settings);
                _subscription = Cues.Subscribe<FireFxCue>(OnFire);
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public ManualClock Clock { get; }
            public Ps03_FuegoChispasControllerSettings Settings { get; }
            public Ps03_FuegoChispasController Controller { get; }
            public List<FireFxCue> Fires { get; } = new List<FireFxCue>();

            public void Step(float dt)
            {
                Clock.Advance(dt);
                Controller.Tick(dt);
            }

            public void Dispose()
            {
                _subscription.Dispose();
                Controller.Dispose();
            }

            private void OnFire(in FireFxCue cue)
            {
                Fires.Add(cue);
            }
        }

        /// <summary>Estación sin Unity: buses, reloj, planificador, modelos reales (viento, combustión, granada) y el controller.</summary>
        private sealed class StationRig : System.IDisposable
        {
            public const float Floor = 0.3f;

            private readonly List<ITickable> _tickables = new List<ITickable>();
            private readonly List<System.IDisposable> _owned = new List<System.IDisposable>();
            private readonly Scheduler _scheduler;
            private readonly ManualClock _clock;
            private readonly float _loop;

            public StationRig(float loop)
            {
                _loop = loop;
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                _clock = new ManualClock();
                _scheduler = new Scheduler(_clock, Log);
                var random = new XorShiftRandom(1018);
                var ground = new FlatGround(Floor);

                GrenadeSettings grenade = GrenadeSettings.CreateDefault();
                grenade.FireRadius = 1.2f;
                grenade.FireSeconds = 6f;
                Own(new WindModel(Domain, _clock, random, WindSettings.CreateDefault()));
                Own(new CombustionModel(Domain, _clock, random, CombustionSettings.CreateDefault()));
                Own(new GrenadeModel(Domain, _clock, _scheduler, ground, grenade));
                Own(new DaVinci.VFXFinal.Controller.WindCueController(Domain, Cues, _clock, Log,
                    DaVinci.VFXFinal.Controller.WindCueControllerSettings.CreateDefault()));
                Own(new Ps03_FuegoChispasController(Domain, Cues, _clock, Log, Ps03_FuegoChispasControllerSettings.CreateDefault()));
                _owned.Add(Cues.Subscribe<FireFxCue>(OnFire));
                _owned.Add(Cues.Subscribe<WindCue>(OnWind));

                var anchors = new FakeAnchors(new Vector3(0f, Floor, 0f));
                anchors.Add(Ps03_FuegoChispasScenario.FireAnchor, new Vector3(0f, Floor, 0.3f));
                Context = new ScenarioContext(Domain, _clock, _scheduler, random, anchors, new FakeWorld(), loop);
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public IScenarioContext Context { get; }
            public List<FireFxCue> Fires { get; } = new List<FireFxCue>();
            public List<float> FireTimes { get; } = new List<float>();
            public int WindCues { get; private set; }

            public void Run(IShowcaseScenario scenario, float until, float dt = 1f / 30f)
            {
                scenario.Tick(0f, 0f);
                while (_clock.Time < until - 1e-5f)
                {
                    float step = Mathf.Min(dt, until - _clock.Time);
                    _clock.Advance(step);
                    _scheduler.Tick(step);
                    for (int i = 0; i < _tickables.Count; i++)
                    {
                        _tickables[i].Tick(step);
                    }

                    scenario.Tick(_clock.Time, step);
                }
            }

            public void Dispose()
            {
                for (int i = _owned.Count - 1; i >= 0; i--)
                {
                    _owned[i].Dispose();
                }

                _owned.Clear();
                _tickables.Clear();
            }

            private void Own(System.IDisposable disposable)
            {
                _owned.Add(disposable);
                if (disposable is ITickable tickable)
                {
                    _tickables.Add(tickable);
                }
            }

            private void OnFire(in FireFxCue cue)
            {
                Fires.Add(cue);
                FireTimes.Add(_clock.Time);
            }

            private void OnWind(in WindCue cue)
            {
                WindCues++;
            }
        }

        private sealed class FlatGround : ISurfaceProbe
        {
            private readonly float _height;

            public FlatGround(float height)
            {
                _height = height;
            }

            public SurfaceKind SurfaceAt(Vector3 point)
            {
                return SurfaceKind.Concrete;
            }

            public float GroundHeightAt(Vector3 point)
            {
                return _height;
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _points = new Dictionary<string, Vector3>();

            public FakeAnchors(Vector3 center)
            {
                Center = center;
            }

            public Vector3 Center { get; }

            public Vector3 Forward => new Vector3(0f, 0f, 1f);

            public void Add(string name, Vector3 position)
            {
                _points[name] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _points.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _points.ContainsKey(anchorName);
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            private int _next = 1;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                return new EntityId(_next++);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
                _next = 1;
            }
        }
    }
}
