// VFXFinal · WP-27 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.Tests.Game.EditMode.Models;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Showcase
{
    /// <summary>
    /// WP-27: el guion de respaldo de las estaciones de logro (<see cref="LogroGuionScenario"/>) contra el contrato y contra
    /// los modelos REALES de WP-11 (los doce instaladores del juego, <see cref="GameInstallers"/>): cada guion cabe en el
    /// loop declarado en el seed de su efecto, publica sólo comandos y los modelos devuelven los hechos que su efecto
    /// escucha (HitConfirmed, KillConfirmed, StreakChanged, MultiKill, ObjectiveActivated/Completed, ItemPickedUp,
    /// MissionCompleted/Failed, AchievementUnlocked, GameWon). Sin escena: corre también en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    [Category("GameModels")]
    public sealed class LogroGuionTests
    {
        private const string RootOverrideVariable = "VFXFINAL_ARCH_ROOT";
        private const float Step = 0.05f;

        private static readonly Regex LoopRegex = new Regex("\"loopSeconds\"\\s*:\\s*([0-9.]+)", RegexOptions.Compiled);

        private static readonly string[] Codes =
        {
            "LG-01", "LG-02", "LG-03", "LG-04", "LG-05", "LG-06", "LG-07", "LG-08", "LG-09", "LG-10",
        };

        [Test]
        public void Supports_TheTenCodes_AndNothingElse()
        {
            foreach (string code in Codes)
            {
                Assert.That(LogroGuionScenario.Supports(code), Is.True, code);
            }

            Assert.That(LogroGuionScenario.Supports("EX-06"), Is.False);
            Assert.That(LogroGuionScenario.Supports("LG-11"), Is.False);
            Assert.That(LogroGuionScenario.Supports(null), Is.False);
        }

        [TestCase("LG-01")]
        [TestCase("LG-02")]
        [TestCase("LG-03")]
        [TestCase("LG-04")]
        [TestCase("LG-05")]
        [TestCase("LG-06")]
        [TestCase("LG-07")]
        [TestCase("LG-08")]
        [TestCase("LG-09")]
        [TestCase("LG-10")]
        public void Script_FitsTheLoopOfItsSeed(string code)
        {
            float loop = LoopOf(code);
            var scenario = new LogroGuionScenario(code);
            scenario.Begin(NewContext(new RecordingBus(new DomainBus(new ListLog())), new FakeWorld(), loop, new ManualClock(), null));

            Assert.That(scenario.CueCount, Is.GreaterThan(1), code + " declara acciones");
            Assert.That(scenario.LastCueSeconds, Is.LessThan(loop - 0.5f), code + ": la última acción cae medio segundo antes del final del loop");
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [TestCase("LG-01")]
        [TestCase("LG-02")]
        [TestCase("LG-03")]
        [TestCase("LG-04")]
        [TestCase("LG-05")]
        [TestCase("LG-06")]
        [TestCase("LG-07")]
        [TestCase("LG-08")]
        [TestCase("LG-09")]
        [TestCase("LG-10")]
        public void Script_PublishesOnlyDomainCommands(string code)
        {
            using (var rig = new Rig(code))
            {
                rig.RunLoop();

                Assert.That(rig.Bus.Types, Is.Not.Empty, code + " publica algo");
                foreach (Type type in rig.Bus.Types)
                {
                    Assert.That(typeof(IDomainCommand).IsAssignableFrom(type), Is.True, code + " publicó " + type.Name + ", que no es un comando");
                }

                rig.AssertNoErrors();
            }
        }

        [TestCase("LG-01")]
        [TestCase("LG-02")]
        [TestCase("LG-03")]
        [TestCase("LG-04")]
        [TestCase("LG-05")]
        [TestCase("LG-06")]
        [TestCase("LG-07")]
        [TestCase("LG-08")]
        [TestCase("LG-09")]
        [TestCase("LG-10")]
        public void Interaction_RepeatsTheMainAction(string code)
        {
            using (var rig = new Rig(code))
            {
                int before = rig.Bus.Types.Count;
                rig.Scenario.TriggerInteraction();

                Assert.That(rig.Bus.Types.Count, Is.GreaterThan(before), code + ": E o clic publican algo");
            }
        }

        [Test]
        public void Script_StartsWithThePlayerEntity_ForAttribution()
        {
            using (var rig = new Rig("LG-03"))
            {
                rig.Tick(0.1f);

                Assert.That(rig.Bus.Types.Count, Is.GreaterThan(0));
                Assert.That(rig.Bus.Types[0], Is.EqualTo(typeof(PlayerEntityChanged)));
            }
        }

        // ------------------------------------------------------------------ contra los modelos reales

        [Test]
        public void LG01_BodyShots_ConfirmHitsThatAreNotLethal()
        {
            using (var rig = new Rig("LG-01"))
            {
                rig.RunLoop();

                List<HitConfirmed> hits = rig.Facts.Of<HitConfirmed>();
                Assert.That(hits.Count, Is.EqualTo(4), "un HitConfirmed por tiro");
                Assert.That(hits.TrueForAll(h => h.Zone == HitZone.Body && !h.Lethal), Is.True);
                Assert.That(rig.Facts.Count<KillConfirmed>(), Is.EqualTo(0));
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG02_Headshots_ConfirmHeadZoneHits()
        {
            using (var rig = new Rig("LG-02"))
            {
                rig.RunLoop();

                List<HitConfirmed> hits = rig.Facts.Of<HitConfirmed>();
                Assert.That(hits.Count, Is.EqualTo(3));
                Assert.That(hits.TrueForAll(h => h.Zone == HitZone.Head), Is.True);
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG03_ThreeKills_TheSecondOneInTheHead()
        {
            using (var rig = new Rig("LG-03"))
            {
                rig.RunLoop();

                List<KillConfirmed> kills = rig.Facts.Of<KillConfirmed>();
                Assert.That(kills.Count, Is.EqualTo(3));
                Assert.That(kills[0].Zone, Is.EqualTo(HitZone.Body));
                Assert.That(kills[1].Zone, Is.EqualTo(HitZone.Head));
                Assert.That(kills[2].Zone, Is.EqualTo(HitZone.Body));
                Assert.That(kills.TrueForAll(k => k.Distance > 0f), Is.True, "la distancia sale de la zona del golpe");
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG03_Interaction_KillsTheNextDummy()
        {
            using (var rig = new Rig("LG-03"))
            {
                rig.Tick(0.1f);
                rig.Scenario.TriggerInteraction();
                rig.Settle();

                Assert.That(rig.Facts.Count<KillConfirmed>(), Is.EqualTo(1));
                rig.Scenario.TriggerInteraction();
                rig.Settle();
                Assert.That(rig.Facts.Count<KillConfirmed>(), Is.EqualTo(2), "cada clic, un maniquí distinto");
            }
        }

        [Test]
        public void LG04_StreakClimbsEntersFuryAndEnds()
        {
            using (var rig = new Rig("LG-04"))
            {
                rig.RunLoop();

                List<StreakChanged> changes = rig.Facts.Of<StreakChanged>();
                Assert.That(changes.Count, Is.GreaterThanOrEqualTo(4), "niveles 1, 2, 3 y 4");
                Assert.That(changes.Exists(c => c.FuryActive), Is.True, "hay furia");
                Assert.That(rig.Facts.Count<StreakEnded>(), Is.GreaterThanOrEqualTo(1), "la racha se corta");
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG05_DoubleAndTripleKill_ThenAnotherDouble()
        {
            using (var rig = new Rig("LG-05"))
            {
                rig.RunLoop();

                List<MultiKill> multi = rig.Facts.Of<MultiKill>();
                Assert.That(multi.Count, Is.EqualTo(3), "doble, triple y otra doble");
                Assert.That(multi.ConvertAll(m => m.Count), Is.EqualTo(new[] { 2, 3, 2 }));
                Assert.That(rig.Facts.Count<KillConfirmed>(), Is.EqualTo(5));
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG06_ObjectivesActivateAndComplete()
        {
            using (var rig = new Rig("LG-06"))
            {
                rig.RunLoop();

                Assert.That(rig.Facts.Count<ObjectiveActivated>(), Is.EqualTo(3), "tres objetivos se activan");
                Assert.That(rig.Facts.Count<ObjectiveCompleted>(), Is.EqualTo(2), "dos se cumplen");
                Assert.That(rig.Facts.Of<ObjectiveCompleted>().TrueForAll(o => o.HasPosition), Is.True, "con posición para la baliza");
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG07_ThreePickups_OfDifferentKinds()
        {
            using (var rig = new Rig("LG-07"))
            {
                rig.RunLoop();

                List<ItemPickedUp> items = rig.Facts.Of<ItemPickedUp>();
                Assert.That(items.ConvertAll(i => i.Kind), Is.EqualTo(new[] { PickupKind.Weapon, PickupKind.Grenades, PickupKind.Medkit }));
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG08_ForestEnds_ThenTheRoadIsLost()
        {
            using (var rig = new Rig("LG-08"))
            {
                rig.RunLoop();

                Assert.That(rig.Facts.Count<MissionStarted>(), Is.GreaterThanOrEqualTo(2), "arranca el Bosque y arranca la Ruta");
                Assert.That(rig.Facts.Count<MissionCompleted>(), Is.EqualTo(1), "termina el Bosque");
                Assert.That(rig.Facts.Last<MissionCompleted>().MissionId, Is.EqualTo(LogroGuionScenario.MissionForest));
                Assert.That(rig.Facts.Count<MissionFailed>(), Is.EqualTo(1), "se pierde la Ruta (cartel rojo)");
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG09_UnlocksSeveralMedals_EachOnce()
        {
            using (var rig = new Rig("LG-09"))
            {
                rig.RunLoop();

                List<AchievementId> unlocked = rig.Facts.Of<AchievementUnlocked>().ConvertAll(a => a.Id);
                Assert.That(unlocked, Does.Contain(AchievementId.PrimeraSangre));
                Assert.That(unlocked, Does.Contain(AchievementId.DobleBaja));
                Assert.That(unlocked.Count, Is.GreaterThanOrEqualTo(3));
                Assert.That(new HashSet<AchievementId>(unlocked).Count, Is.EqualTo(unlocked.Count), "una vez cada una");
                rig.AssertNoErrors();
            }
        }

        [Test]
        public void LG10_TheExtractionEndsInVictory()
        {
            using (var rig = new Rig("LG-10"))
            {
                rig.RunLoop();

                Assert.That(rig.Facts.Count<GameWon>(), Is.EqualTo(1));
                rig.AssertNoErrors();
            }
        }

        [TestCase("LG-01")]
        [TestCase("LG-02")]
        [TestCase("LG-03")]
        [TestCase("LG-04")]
        [TestCase("LG-05")]
        [TestCase("LG-06")]
        [TestCase("LG-07")]
        [TestCase("LG-08")]
        [TestCase("LG-09")]
        [TestCase("LG-10")]
        public void EveryScript_ProducesAtLeastOneFactOfItsKind(string code)
        {
            using (var rig = new Rig(code))
            {
                rig.RunLoop();

                Assert.That(rig.Facts.Messages.Count, Is.GreaterThan(0), code + ": los modelos reales contestan con hechos");
                rig.AssertNoErrors();
            }
        }

        // ------------------------------------------------------------------ banco de pruebas

        private static IScenarioContext NewContext(IDomainBus bus, IMockWorld world, float loop, ManualClock clock, IScheduler scheduler)
        {
            var log = new ListLog();
            return new ScenarioContext(bus, clock, scheduler ?? new Scheduler(clock, log), new XorShiftRandom(5), new FakeAnchors(), world, loop);
        }

        private static float LoopOf(string code)
        {
            string seeds = Path.Combine(Root(), "Seeds");
            foreach (string folder in new[] { seeds, Path.Combine(seeds, "Logros") })
            {
                if (!Directory.Exists(folder))
                {
                    continue;
                }

                string[] files = Directory.GetFiles(folder, code + "_*.effect.json", SearchOption.TopDirectoryOnly);
                if (files.Length > 0)
                {
                    Match match = LoopRegex.Match(File.ReadAllText(files[0], Encoding.UTF8));
                    return float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                }
            }

            throw new FileNotFoundException("No está la semilla de " + code + " en Seeds/ ni en Seeds/Logros/.");
        }

        private static string Root()
        {
            string overrideRoot = Environment.GetEnvironmentVariable(RootOverrideVariable);
            return string.IsNullOrEmpty(overrideRoot) ? Path.Combine(UnityDataPath(), "E_VFX/Final") : overrideRoot;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }

        /// <summary>Ámbito real del juego (12 instaladores de WP-11), un guion y un registro de lo publicado.</summary>
        private sealed class Rig : IDisposable
        {
            private readonly ListLog _log = new ListLog();
            private readonly Scope _scope;
            private readonly float _loop;

            public Rig(string code)
            {
                _loop = LoopOf(code);
                var ports = new FakePortSource(r => r.Register<IAchievementStore>(new FakeAchievementStore()));
                _scope = ScopeBuilder.Build(GameInstallers.CreateDefaults(), ports, 27, _log);
                Facts = FactLog.ForGameModels(_scope.Domain);
                Bus = new RecordingBus(_scope.Domain);
                Scenario = new LogroGuionScenario(code);
                Scenario.Begin(NewContext(Bus, new FakeWorld(), _loop, _scope.Clock, _scope.Scheduler));
            }

            public FactLog Facts { get; }

            public RecordingBus Bus { get; }

            public LogroGuionScenario Scenario { get; }

            public void Tick(float seconds)
            {
                float done = 0f;
                float time = _scope.Clock.Time;
                while (done + 1e-5f < seconds)
                {
                    float delta = Mathf.Min(Step, seconds - done);
                    time += delta;
                    done += delta;
                    Scenario.Tick(time, delta);
                    _scope.Tick(delta);
                }
            }

            public void RunLoop()
            {
                Tick(_loop - _scope.Clock.Time);
                Settle();
            }

            public void Settle()
            {
                for (int i = 0; i < 40; i++)
                {
                    _scope.Tick(0.25f);
                }
            }

            public void AssertNoErrors()
            {
                Assert.That(_log.Errors, Is.Empty, string.Join(" | ", _log.Errors));
            }

            public void Dispose()
            {
                Scenario.End();
                Facts.Dispose();
                _scope.Dispose();
            }
        }

        /// <summary>Reenvía al bus del ámbito y anota el tipo de cada mensaje que publicó el guion.</summary>
        private sealed class RecordingBus : IDomainBus
        {
            private readonly IDomainBus _inner;

            public RecordingBus(IDomainBus inner)
            {
                _inner = inner;
            }

            public List<Type> Types { get; } = new List<Type>();

            public void Publish<T>(in T message) where T : struct, IDomainMessage
            {
                Types.Add(typeof(T));
                _inner.Publish(message);
            }

            public ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, IDomainMessage
            {
                return _inner.Subscribe(handler);
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            private readonly List<Vector3> _positions = new List<Vector3> { Vector3.zero };
            private int _next = 1;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                _positions.Add(new Vector3(0f, 0f, _next));
                return new EntityId(_next++);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id) => id.Value > 0 && id.Value < _positions.Count ? _positions[id.Value] : Vector3.zero;

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
                if (id.Value > 0 && id.Value < _positions.Count)
                {
                    _positions[id.Value] = worldPosition;
                }
            }

            public void Clear()
            {
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName) => new Vector3(0f, 0.3f, 3f);

            public bool Has(string anchorName) => true;
        }
    }
}
