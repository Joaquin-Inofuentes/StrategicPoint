// VFXFinal · A4 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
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
    /// PS-02 sin Unity: controller (salto de etapa → cantidad, última etapa sin duplicar, destrucción → ráfaga grande,
    /// caliente por explosión/fuego), perfiles por familia (todas las superficies resueltas), cuentas de la vista y escenario
    /// dentro del loop con la cadena completa del DestructibleModel. Ola 5 (REV-B §17): polvo con color por material y vida
    /// de 2 a 4 s, edad de VFX_Humo sostenida, color en lineal y un héroe con tres nubes vivas.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ps02_Escombros")]
    public sealed class Ps02_EscombrosTests
    {
        /// <summary>captureAtSeconds del seed de PS-02 (ola 5: antes 4,3 s, con la nube del concreto ya muerta).</summary>
        private const float HeroSeconds = 3.4f;

        /// <summary>Final del arnés de captura: vuelta de 6 s menos 0,2.</summary>
        private const float FinalSeconds = 5.8f;

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<DebrisBurstCue> _received;
        private ISubscription _subscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received = new List<DebrisBurstCue>();
            _subscription = _cues.Subscribe<DebrisBurstCue>(OnCue);
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
        }

        [Test]
        public void Controller_AmountFromStageDelta()
        {
            Assert.That(Ps02_EscombrosController.AmountForStageDelta(1, 4, 0.45f, 0.15f), Is.EqualTo(0.45f).Within(1e-5f));
            Assert.That(Ps02_EscombrosController.AmountForStageDelta(2, 4, 0.45f, 0.15f),
                Is.EqualTo(0.45f + (1f / 3f) * 0.55f).Within(1e-5f));
            Assert.That(Ps02_EscombrosController.AmountForStageDelta(4, 4, 0.45f, 0.15f), Is.EqualTo(1f), "nunca pasa de 1");
            Assert.That(Ps02_EscombrosController.AmountForStageDelta(0, 4, 0.45f, 0.15f), Is.EqualTo(0.15f), "golpe sin salto");
        }

        [Test]
        public void Controller_StageJump_PublishesBurstAgainstHitAndUp()
        {
            using var controller = NewController();
            var wall = new EntityId(3);

            _domain.Publish(Stage(wall, 1, 4, SurfaceKind.Concrete, new Vector3(0f, 0f, 1f), DamageKind.Bullet));

            Assert.That(_received.Count, Is.EqualTo(1));
            DebrisBurstCue cue = _received[0];
            Assert.That(cue.Material, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(cue.Amount01, Is.EqualTo(controller.Settings.StageMinAmount).Within(1e-5f));
            Assert.That(cue.Hot, Is.False);
            Assert.That(cue.Direction.magnitude, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(cue.Direction.z, Is.LessThan(0f), "sale contra el golpe");
            Assert.That(cue.Direction.y, Is.GreaterThan(0f), "y hacia arriba");
        }

        [Test]
        public void Controller_LastStage_IsLeftToDestroyed_NoDuplicate()
        {
            using var controller = NewController();
            var wall = new EntityId(5);

            _domain.Publish(Stage(wall, 3, 4, SurfaceKind.Wood, Vector3.forward, DamageKind.Explosion));
            Assert.That(_received, Is.Empty, "la última etapa no emite aparte");

            _domain.Publish(new DestructibleDestroyed(wall, SurfaceKind.Wood, new Vector3(1f, 2f, 3f), DamageKind.Explosion));
            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Amount01, Is.EqualTo(1f));
            Assert.That(_received[0].Hot, Is.True, "explosión → caliente");
            Assert.That(_received[0].Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(_received[0].Direction, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Controller_HotOnlyForExplosionAndFire()
        {
            Assert.That(Ps02_EscombrosController.IsHot(DamageKind.Explosion), Is.True);
            Assert.That(Ps02_EscombrosController.IsHot(DamageKind.Fire), Is.True);
            Assert.That(Ps02_EscombrosController.IsHot(DamageKind.Bullet), Is.False);
            Assert.That(Ps02_EscombrosController.IsHot(DamageKind.Melee), Is.False);
        }

        [Test]
        public void Controller_DirectionWithoutHit_IsUp()
        {
            Assert.That(Ps02_EscombrosController.DebrisDirection(Vector3.zero, 0.9f), Is.EqualTo(Vector3.up));
            Assert.That(Ps02_EscombrosController.DebrisDirection(Vector3.down, 0f), Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Settings_ResolveZeroesToDefaults_KeepsZeroHit()
        {
            Ps02_EscombrosControllerSettings defaults = Ps02_EscombrosControllerSettings.CreateDefault();
            Ps02_EscombrosControllerSettings resolved = default(Ps02_EscombrosControllerSettings).Resolved();

            Assert.That(resolved.StageMinAmount, Is.EqualTo(defaults.StageMinAmount));
            Assert.That(resolved.DestroyedAmount, Is.EqualTo(defaults.DestroyedAmount));
            Assert.That(resolved.HitAmount, Is.EqualTo(0f), "HitAmount 0 es válido (no emitir en golpes sin salto)");
        }

        [Test]
        public void Profiles_CoverAllSurfaceKinds()
        {
            // Los perfiles por defecto son los que toma un config nuevo (Profiles = CreateDefaultProfiles()).
            Ps02_DebrisProfile[] profiles = Ps02_EscombrosViewConfig.CreateDefaultProfiles();
            foreach (SurfaceKind kind in (SurfaceKind[])Enum.GetValues(typeof(SurfaceKind)))
            {
                if (Ps02_EscombrosViewConfig.TryFamilyOf(kind, out SurfaceKind family))
                {
                    Assert.That(Ps02_EscombrosViewConfig.FindProfile(profiles, family), Is.Not.Null, kind + " → " + family + " sin perfil");
                }
                else
                {
                    Assert.That(kind, Is.EqualTo(SurfaceKind.Flesh).Or.EqualTo(SurfaceKind.Water), kind + " no emite");
                }
            }

            SurfaceKind[] families = Ps02_EscombrosViewConfig.Families();
            Assert.That(families.Length, Is.EqualTo(5));
            for (int i = 0; i < families.Length; i++)
            {
                Assert.That(Ps02_EscombrosViewConfig.FindProfile(profiles, families[i]), Is.Not.Null);
            }

            Assert.That(profiles.Length, Is.EqualTo(families.Length), "un perfil por familia, sin repetidos");
        }

        [Test]
        public void Profiles_ConcreteDustier_MetalSparks()
        {
            Ps02_DebrisProfile[] profiles = Ps02_EscombrosViewConfig.CreateDefaultProfiles();
            Ps02_DebrisProfile concrete = Find(profiles, SurfaceKind.Concrete);
            Ps02_DebrisProfile wood = Find(profiles, SurfaceKind.Wood);
            Ps02_DebrisProfile metal = Find(profiles, SurfaceKind.Metal);

            Assert.That(concrete.Dust * concrete.DustColor.a, Is.GreaterThan(2f * wood.Dust * wood.DustColor.a), "concreto: mucho más polvo");
            Assert.That(metal.Sparks, Is.GreaterThan(0));
            Assert.That(concrete.Sparks + wood.Sparks, Is.EqualTo(0));
            foreach (Ps02_DebrisProfile p in profiles)
            {
                Assert.That(p.MaxSpeed, Is.GreaterThanOrEqualTo(p.MinSpeed), p.Family.ToString());
            }
        }

        [Test]
        public void Profiles_DustHasMaterialColorAndLivesTwoToFourSeconds()
        {
            // Ola 5 (REV-B §17): "el polvo no se ve (gris sobre gris, o ya murió)".
            Ps02_DebrisProfile[] profiles = Ps02_EscombrosViewConfig.CreateDefaultProfiles();
            foreach (Ps02_DebrisProfile p in profiles)
            {
                Assert.That(p.DustLifeMin, Is.GreaterThanOrEqualTo(2f), p.Family + ": vida mínima del polvo");
                Assert.That(p.DustLifeMax, Is.LessThanOrEqualTo(4f), p.Family + ": vida máxima del polvo");
                Assert.That(p.DustLifeMax, Is.GreaterThan(p.DustLifeMin), p.Family + ": vida al azar");
                Assert.That(p.Dust, Is.GreaterThan(0), p.Family + ": todos sueltan algo de polvo");
                Assert.That(p.DustColor.a, Is.InRange(0.2f, 1f), p.Family + ": densidad");
                Assert.That(Mathf.Max(p.DustColor.r, Mathf.Max(p.DustColor.g, p.DustColor.b)), Is.LessThanOrEqualTo(1f), "sin HDR en el polvo");
            }

            Ps02_DebrisProfile concrete = Find(profiles, SurfaceKind.Concrete);
            Ps02_DebrisProfile wood = Find(profiles, SurfaceKind.Wood);
            Ps02_DebrisProfile dirt = Find(profiles, SurfaceKind.Dirt);
            Ps02_DebrisProfile metal = Find(profiles, SurfaceKind.Metal);
            Ps02_DebrisProfile glass = Find(profiles, SurfaceKind.Glass);

            Assert.That(Luminance(concrete.DustColor), Is.GreaterThanOrEqualTo(0.7f), "concreto: gris claro");
            Assert.That(Mathf.Abs(concrete.DustColor.r - concrete.DustColor.b), Is.LessThanOrEqualTo(0.08f), "concreto: casi neutro");
            Assert.That(dirt.DustColor.r - dirt.DustColor.b, Is.GreaterThanOrEqualTo(0.2f), "tierra: marrón");
            Assert.That(Luminance(dirt.DustColor), Is.LessThan(0.5f), "tierra: oscura (se distingue del muro gris)");
            Assert.That(wood.DustColor.r > wood.DustColor.g && wood.DustColor.g > wood.DustColor.b, Is.True, "madera: beige");
            Assert.That(Luminance(metal.DustColor), Is.LessThan(0.3f), "metal: humo oscuro");
            Assert.That(Luminance(glass.DustColor), Is.GreaterThan(0.85f), "vidrio: blancuzco");
            Assert.That(concrete.Dust * concrete.DustColor.a, Is.GreaterThanOrEqualTo(15f), "concreto: nube densa");
            Assert.That(dirt.Dust * dirt.DustColor.a, Is.GreaterThanOrEqualTo(15f), "tierra: nube densa");
            Assert.That(concrete.DustLifeMax, Is.GreaterThan(wood.DustLifeMax), "la nube del concreto dura más que la de la madera");
        }

        [Test]
        public void Profiles_DebrisStaysInFrame()
        {
            // Ola 5 (REV-B §17): las esquirlas de vidrio salían por arriba del cuadro y un trozo de concreto caía delante de
            // la tarima. Altura máxima sobre el bloque (salen casi hacia arriba): v² / 2g <= 2,4 m. El bloque está a 1,1 m y
            // el borde de arriba del cuadro de la cámara estándar pasa a ~4,5 m sobre los pedestales y a ~3,7 m dos metros
            // más cerca de la cámara (antes, a 8 m/s, subían 3,3 m).
            Ps02_DebrisProfile[] profiles = Ps02_EscombrosViewConfig.CreateDefaultProfiles();
            foreach (SurfaceKind family in new[] { SurfaceKind.Concrete, SurfaceKind.Glass })
            {
                Ps02_DebrisProfile p = Find(profiles, family);
                Assert.That(p.MaxSpeed * p.MaxSpeed / (2f * p.Gravity), Is.LessThanOrEqualTo(2.4f), family + ": no sale del cuadro");
            }

            Assert.That(Find(profiles, SurfaceKind.Concrete).DirectionFocus, Is.GreaterThanOrEqualTo(0.65f), "concreto: más hacia arriba que hacia la cámara");
        }

        [Test]
        public void ViewMath_DustAgeHoldsThenErodes()
        {
            // VFX_Humo corta la partícula con Smoothstep(edad, edad + 0,2) y la aclara hacia gris con la edad: la edad que se
            // le pasa queda baja (<= 0,15) hasta el 70 % de la vida y sube a 0,85 al final.
            const float Hold = Ps02_EscombrosViewConfig.DefaultDustHoldFraction;
            const float Low = Ps02_EscombrosViewConfig.DefaultDustHoldAge;
            const float High = Ps02_EscombrosViewConfig.DefaultDustEndAge;
            Assert.That(Ps02_EscombrosMath.DustShaderAge(0f, Hold, Low, High), Is.EqualTo(0f));
            Assert.That(Ps02_EscombrosMath.DustShaderAge(Hold, Hold, Low, High), Is.EqualTo(Low).Within(1e-5f));
            Assert.That(Ps02_EscombrosMath.DustShaderAge(1f, Hold, Low, High), Is.EqualTo(High).Within(1e-5f));
            Assert.That(Ps02_EscombrosMath.DustShaderAge(2f, Hold, Low, High), Is.EqualTo(High).Within(1e-5f));
            Assert.That(Low, Is.LessThanOrEqualTo(0.2f), "sostenida: poca erosión");
            Assert.That(High, Is.GreaterThanOrEqualTo(0.7f), "al final se deshace");
            float previous = -1f;
            for (int i = 0; i <= 20; i++)
            {
                float age = Ps02_EscombrosMath.DustShaderAge(i / 20f, Hold, Low, High);
                Assert.That(age, Is.GreaterThanOrEqualTo(previous), "nunca rejuvenece");
                previous = age;
            }
        }

        [Test]
        public void ViewMath_ToLinear()
        {
            // Las propiedades Color del VFX se fijan como Vector4 y se leen lineales (L27): el polvo va convertido.
            Color linear = Ps02_EscombrosMath.ToLinear(new Color(0.5f, 1f, 0f, 0.6f));
            Assert.That(linear.r, Is.EqualTo(0.214f).Within(0.002f));
            Assert.That(linear.g, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(linear.b, Is.EqualTo(0f));
            Assert.That(linear.a, Is.EqualTo(0.6f), "el alfa (densidad) no se convierte");
            Assert.That(Ps02_EscombrosMath.ToLinear(new Color(0.02f, 0.02f, 0.02f, 1f)).r, Is.EqualTo(0.02f / 12.92f).Within(1e-6f), "tramo lineal");
        }

        [Test]
        public void Scenario_HeroCatchesThreeLiveDustClouds()
        {
            // Ola 5 (REV-B §17: "un héroe capturado con la nube viva"): en el héroe están vivas y todavía densas las nubes de
            // concreto, madera y tierra (tres colores); en el final, las de tierra, metal y vidrio siguen en el aire.
            Ps02_DebrisProfile[] profiles = Ps02_EscombrosViewConfig.CreateDefaultProfiles();
            SurfaceKind[] families = Ps02_EscombrosViewConfig.Families();
            Assert.That(Ps02_EscombrosScenario.BreakSeconds.Length, Is.EqualTo(families.Length));
            for (int i = 0; i < 3; i++)
            {
                Ps02_DebrisProfile p = Find(profiles, families[i]);
                float elapsed = HeroSeconds - Ps02_EscombrosScenario.BreakSeconds[i];
                Assert.That(elapsed, Is.GreaterThan(0f), families[i] + ": ya estalló");
                Assert.That(elapsed, Is.LessThan(p.DustLifeMin), families[i] + ": ninguna partícula de polvo murió todavía");
                float age = Ps02_EscombrosMath.DustShaderAge(Ps02_EscombrosMath.Age(elapsed, p.DustLifeMax),
                    Ps02_EscombrosViewConfig.DefaultDustHoldFraction, Ps02_EscombrosViewConfig.DefaultDustHoldAge,
                    Ps02_EscombrosViewConfig.DefaultDustEndAge);
                Assert.That(age, Is.LessThanOrEqualTo(0.25f), families[i] + ": la nube sigue densa en el héroe (edad " + age.ToString("0.00") + ")");
            }

            Assert.That(HeroSeconds, Is.LessThan(Ps02_EscombrosScenario.BreakSeconds[3]), "el metal todavía no estalló: el héroe es del polvo");
            for (int i = 2; i < families.Length; i++)
            {
                Ps02_DebrisProfile p = Find(profiles, families[i]);
                float elapsed = FinalSeconds - Ps02_EscombrosScenario.BreakSeconds[i];
                Assert.That(elapsed, Is.InRange(0f, p.DustLifeMin), families[i] + ": polvo vivo en el final");
            }
        }

        [Test]
        public void View_RoutesByMaterial()
        {
            Assert.That(Ps02_EscombrosViewConfig.TryFamilyOf(SurfaceKind.Grass, out SurfaceKind grass), Is.True);
            Assert.That(grass, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(Ps02_EscombrosViewConfig.TryFamilyOf(SurfaceKind.Snow, out SurfaceKind snow), Is.True);
            Assert.That(snow, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(Ps02_EscombrosViewConfig.TryFamilyOf(SurfaceKind.Metal, out SurfaceKind metal), Is.True);
            Assert.That(metal, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(Ps02_EscombrosViewConfig.TryFamilyOf(SurfaceKind.Flesh, out _), Is.False);
            Assert.That(Ps02_EscombrosViewConfig.TryFamilyOf(SurfaceKind.Water, out _), Is.False);
        }

        [Test]
        public void ViewMath_CountsAgesAndHeat()
        {
            Assert.That(Ps02_EscombrosMath.AmountFactor(0f, 0.35f), Is.EqualTo(0.35f).Within(1e-6f));
            Assert.That(Ps02_EscombrosMath.AmountFactor(1f, 0.35f), Is.EqualTo(1f));
            Assert.That(Ps02_EscombrosMath.Count(20, 0.5f), Is.EqualTo(10));
            Assert.That(Ps02_EscombrosMath.Count(20, -1f), Is.EqualTo(0));
            Assert.That(Ps02_EscombrosMath.Age(0.45f, 0.9f), Is.EqualTo(0.5f).Within(1e-6f));
            Assert.That(Ps02_EscombrosMath.Age(5f, 0.9f), Is.EqualTo(1f));
            Assert.That(Ps02_EscombrosMath.Age(0f, 0f), Is.EqualTo(1f));
            Assert.That(Ps02_EscombrosMath.Heat(0f, 2.5f, 1.6f), Is.EqualTo(1f));
            Assert.That(Ps02_EscombrosMath.Heat(2.5f, 2.5f, 1.6f), Is.EqualTo(0f));
            Assert.That(Ps02_EscombrosMath.Heat(1f, 2.5f, 1.6f), Is.LessThan(1f - 1f / 2.5f), "se enfría más rápido que lineal");
        }

        [Test]
        public void Scenario_FitsInLoop_AndBreaksEveryBlockOnce()
        {
            using var model = new DestructibleModel(_domain, DestructibleSettings.CreateDefault());
            using var controller = NewController();
            var scenario = new Ps02_EscombrosScenario();
            var world = new FakeWorld();
            var anchors = new FakeAnchors();
            string[] keys =
            {
                Ps02_EscombrosScenario.ConcreteKey, Ps02_EscombrosScenario.WoodKey, Ps02_EscombrosScenario.DirtKey,
                Ps02_EscombrosScenario.MetalKey, Ps02_EscombrosScenario.GlassKey,
            };
            for (int i = 0; i < keys.Length; i++)
            {
                anchors.Set(keys[i], new Vector3((i - 2) * 1.1f, 1.1f, 0.3f));
            }

            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), anchors, world, 6f));
            for (int step = 1; step <= 60; step++)
            {
                _clock.Advance(0.1f);
                scenario.Tick(step * 0.1f, 0.1f);
            }

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(6f));
            Assert.That(world.Added, Is.EquivalentTo(keys));
            Assert.That(_received.Count, Is.EqualTo(5), "una ráfaga grande por bloque");
            var materials = new List<SurfaceKind>();
            for (int i = 0; i < _received.Count; i++)
            {
                materials.Add(_received[i].Material);
                Assert.That(_received[i].Amount01, Is.EqualTo(1f));
            }

            Assert.That(materials, Is.EqualTo(new[] { SurfaceKind.Concrete, SurfaceKind.Wood, SurfaceKind.Dirt, SurfaceKind.Metal, SurfaceKind.Glass }));
            Assert.That(_received[3].Hot, Is.True, "el metal cae por explosión: caliente, con chispas");
            Assert.That(_received[0].Hot, Is.False);
            Assert.That(_received[1].Position, Is.EqualTo(anchors.Position(Ps02_EscombrosScenario.WoodKey)));
        }

        // ------------------------------------------------------------------ apoyo

        private Ps02_EscombrosController NewController()
        {
            return new Ps02_EscombrosController(_domain, _cues, _clock, _log, Ps02_EscombrosControllerSettings.CreateDefault());
        }

        private static DestructibleStageChanged Stage(EntityId id, int stage, int count, SurfaceKind material, Vector3 direction, DamageKind cause)
        {
            float integrity = 1f - stage / (float)Mathf.Max(1, count - 1);
            return new DestructibleStageChanged(id, stage, count, integrity, material, Vector3.one, direction, cause);
        }

        private static Ps02_DebrisProfile Find(Ps02_DebrisProfile[] profiles, SurfaceKind family)
        {
            for (int i = 0; i < profiles.Length; i++)
            {
                if (profiles[i].Family == family)
                {
                    return profiles[i];
                }
            }

            Assert.Fail("sin perfil " + family);
            return null;
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }

        private void OnCue(in DebrisBurstCue cue)
        {
            _received.Add(cue);
        }

        /// <summary>Mundo mínimo: ids crecientes por clave, posiciones en memoria.</summary>
        private sealed class FakeWorld : IMockWorld
        {
            private readonly Dictionary<EntityId, Vector3> _positions = new Dictionary<EntityId, Vector3>();
            private int _next;

            public List<string> Added { get; } = new List<string>();

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                Added.Add(anchorName);
                var id = new EntityId(++_next);
                _positions[id] = Vector3.zero;
                return id;
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return _positions.TryGetValue(id, out Vector3 p) ? p : Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
                _positions[id] = worldPosition;
            }

            public void Clear()
            {
                _positions.Clear();
                Added.Clear();
            }
        }

        /// <summary>Anclas en memoria.</summary>
        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _anchors = new Dictionary<string, Vector3>(StringComparer.Ordinal);

            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public void Set(string anchorName, Vector3 position)
            {
                _anchors[anchorName] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _anchors.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _anchors.ContainsKey(anchorName);
            }
        }
    }
}
