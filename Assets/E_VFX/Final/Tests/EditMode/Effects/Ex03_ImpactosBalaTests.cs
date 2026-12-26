// VFXFinal · A6 · contrato v1
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode.Effects
{
    /// <summary>
    /// EX-03 Impactos de bala sin Unity: perfiles por superficie, controller (carne afuera, normal segura), cálculo del
    /// plan (cajas de velocidades alrededor de la normal, cantidades con tope, fin antes de 2 s), anillo de 64 agujeros,
    /// opacidad del agujero y la cadena del escenario con BallisticsModel en Hitscan contra un mundo de esferas igual al
    /// MockWorld. Los que leen los grafos generados se ignoran fuera del Editor. Ola 5 (REV-B §26): el agua es una columna
    /// de gotas que el final del arnés agarra en el aire, la batea queda a la izquierda de la ficha y los agujeros se leen
    /// desde la cámara de la estación.
    /// </summary>
    [TestFixture]
    [Category("Ex03_ImpactosBala")]
    public sealed class Ex03_ImpactosBalaTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<ImpactCue> _received;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received = new List<ImpactCue>();
            _cues.Subscribe<ImpactCue>((in ImpactCue cue) => _received.Add(cue));
        }

        // ---------------------------------------------------------------- perfiles (ficha 26)

        [Test]
        public void Profiles_CoverAllSurfaceKinds()
        {
            Ex03_ImpactProfile[] table = Ex03_ImpactProfile.DefaultTable();
            Array kinds = Enum.GetValues(typeof(SurfaceKind));

            Assert.That(table.Length, Is.EqualTo(kinds.Length));
            foreach (SurfaceKind kind in kinds)
            {
                Ex03_ImpactProfile p = table[(int)kind];
                Assert.That(p.Surface, Is.EqualTo(kind), "la tabla va en el orden del enum");
                if (kind == SurfaceKind.Flesh)
                {
                    Assert.That(p.IsEmpty, Is.True, "Flesh: nada acá (lo hace PS-04)");
                    continue;
                }

                Assert.That(p.IsEmpty, Is.False, kind + " tiene que responder");
                Assert.That(p.CloudCount + p.FragmentCount, Is.GreaterThan(0), kind + " sin partículas");
                Assert.That(MaxChannel(p.CloudColor), Is.LessThanOrEqualTo(1.2f), "sin bloom: <= 1,2");
                Assert.That(MaxChannel(p.FragmentColor), Is.LessThanOrEqualTo(1.2f));
                if (p.LeavesHole)
                {
                    Assert.That(p.HoleSize, Is.InRange(0.1f, 0.3f), kind + ": agujero de 10-30 cm (LECCIONES L3)");
                }
            }
        }

        [Test]
        public void Profiles_MatchTheCard()
        {
            Ex03_ImpactProfile wood = Ex03_ImpactProfile.DefaultFor(SurfaceKind.Wood);
            Ex03_ImpactProfile concrete = Ex03_ImpactProfile.DefaultFor(SurfaceKind.Concrete);
            Ex03_ImpactProfile metal = Ex03_ImpactProfile.DefaultFor(SurfaceKind.Metal);
            Ex03_ImpactProfile water = Ex03_ImpactProfile.DefaultFor(SurfaceKind.Water);

            Assert.That(wood.Sparks01, Is.EqualTo(0f), "madera sin chispas");
            Assert.That(wood.FragmentScale.y, Is.GreaterThan(1f), "astillas largas");
            Assert.That(wood.CloudCount, Is.LessThan(concrete.CloudCount), "poco polvo en la madera");
            Assert.That(concrete.Cracks01, Is.EqualTo(1f), "concreto con grietas");
            Assert.That(concrete.Sparks01, Is.InRange(0.01f, 0.3f), "pocas chispas");
            Assert.That(metal.Sparks01, Is.EqualTo(1f), "muchas chispas");
            Assert.That(metal.CloudCount, Is.LessThanOrEqualTo(4), "casi sin nube");
            Assert.That(water.LeavesHole, Is.False, "el agua no deja agujero");
            Assert.That(water.SpreadDegrees, Is.LessThan(30f), "columna de gotas");
        }

        // ---------------------------------------------------------------- controller

        [Test]
        public void Controller_SkipsFlesh()
        {
            using var controller = NewController();

            _domain.Publish(new BulletImpactResolved(Vector3.zero, Vector3.up, SurfaceKind.Flesh, new EntityId(3), Vector3.forward));
            _domain.Publish(new BulletImpactResolved(Vector3.one, Vector3.up, SurfaceKind.Wood, EntityId.None, Vector3.forward));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Surface, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(controller.SkippedCount, Is.EqualTo(1));
            Assert.That(controller.PublishedCount, Is.EqualTo(1));
        }

        [Test]
        public void Controller_CopiesPointAndNormalizesNormal()
        {
            using var controller = NewController();
            var point = new Vector3(-2f, 1f, 0.3f);

            _domain.Publish(new BulletImpactResolved(point, new Vector3(0f, 0f, -4f), SurfaceKind.Concrete, EntityId.None, Vector3.forward));
            _domain.Publish(new BulletImpactResolved(point, Vector3.zero, SurfaceKind.Metal, EntityId.None, new Vector3(0f, 0f, 2f)));
            _domain.Publish(new BulletImpactResolved(point, Vector3.zero, SurfaceKind.Dirt, EntityId.None, Vector3.zero));

            Assert.That(_received[0].Point, Is.EqualTo(point));
            Assert.That(_received[0].Normal, Is.EqualTo(new Vector3(0f, 0f, -1f)));
            Assert.That(_received[1].Normal, Is.EqualTo(new Vector3(0f, 0f, -1f)), "normal nula -> opuesta a la bala");
            Assert.That(_received[2].Normal, Is.EqualTo(Vector3.up), "sin normal ni dirección -> arriba");
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscription()
        {
            int before = _domain.SubscriptionCount;
            var controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 1));

            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- plan del emisor

        [Test]
        public void Plan_VelocitiesLeaveAlongTheNormal()
        {
            var normal = new Vector3(0f, 0f, -1f);
            Ex03_BurstPlan plan = Plan(SurfaceKind.Concrete, normal);

            Vector3 mid = (plan.FragmentVelocityMin + plan.FragmentVelocityMax) * 0.5f;
            Assert.That(mid.z, Is.LessThan(0f), "los fragmentos salen hacia la cámara");
            Assert.That(Mathf.Abs(mid.x), Is.LessThan(1e-4f));
            Assert.That(Mathf.Abs(mid.y), Is.LessThan(1e-4f));
            Assert.That(plan.FragmentVelocityMax.z, Is.LessThan(0f), "ningún fragmento entra en la pared");
            Assert.That(plan.FragmentVelocityMax.x, Is.EqualTo(-plan.FragmentVelocityMin.x).Within(1e-4f), "cono simétrico");
            Assert.That(plan.GravityVector, Is.EqualTo(new Vector3(0f, -9.81f, 0f)), "la gravedad no rota con la normal");
            Assert.That(plan.Normal, Is.EqualTo(normal));
        }

        [Test]
        public void Plan_WaterGoesUpInANarrowColumn()
        {
            Ex03_BurstPlan plan = Plan(SurfaceKind.Water, Vector3.up);

            Assert.That(plan.FragmentVelocityMin.y, Is.GreaterThan(0f));
            float lateral = plan.FragmentVelocityMax.x - plan.FragmentVelocityMin.x;
            float along = (plan.FragmentVelocityMax.y + plan.FragmentVelocityMin.y) * 0.5f;
            Assert.That(lateral, Is.LessThan(along), "más alta que ancha");
        }

        [Test]
        public void Plan_SparksOnlyWhereTheCardSays()
        {
            Assert.That(Plan(SurfaceKind.Metal, Vector3.back).SparkCount, Is.EqualTo(60), "aceptación (b): metal con chispas");
            Assert.That(Plan(SurfaceKind.Wood, Vector3.back).SparkCount, Is.EqualTo(0), "aceptación (b): madera sin chispas");
            Assert.That(Plan(SurfaceKind.Concrete, Vector3.back).SparkCount, Is.InRange(1, 15));
        }

        [Test]
        public void Plan_CountsFitTheGraph()
        {
            var greedy = Ex03_ImpactProfile.DefaultFor(SurfaceKind.Concrete);
            greedy.CloudCount = 500;
            greedy.FragmentCount = 999;
            greedy.Sparks01 = 7f;
            Ex03_ImpactosBalaMath.Tuning tuning = Ex03_ImpactosBalaMath.Tuning.CreateDefault();
            tuning.SparkCountMax = 1000;

            Ex03_BurstPlan plan = Ex03_ImpactosBalaMath.Compute(Vector3.up, in greedy, in tuning);

            Assert.That(plan.CloudCount, Is.EqualTo(Ex03_ImpactosBalaMath.CloudCapacity));
            Assert.That(plan.FragmentCount, Is.EqualTo(Ex03_ImpactosBalaMath.FragmentCapacity));
            Assert.That(plan.SparkCount, Is.EqualTo(Ex03_ImpactosBalaMath.SparkCapacity));
            foreach (SurfaceKind kind in Enum.GetValues(typeof(SurfaceKind)))
            {
                Ex03_ImpactProfile p = Ex03_ImpactProfile.DefaultFor(kind);
                Assert.That(p.CloudCount, Is.LessThanOrEqualTo(Ex03_ImpactosBalaMath.CloudCapacity), kind.ToString());
                Assert.That(p.FragmentCount, Is.LessThanOrEqualTo(Ex03_ImpactosBalaMath.FragmentCapacity), kind.ToString());
            }
        }

        [Test]
        public void Plan_FinishesBeforeTwoSeconds()
        {
            // Aceptación (e): a los 2 s no queda ninguna partícula (vidas del grafo: nube 1,1; fragmentos 0,9; chispas 0,45).
            foreach (SurfaceKind kind in Enum.GetValues(typeof(SurfaceKind)))
            {
                Ex03_BurstPlan plan = Plan(kind, Vector3.up);
                Assert.That(plan.FinishSeconds, Is.LessThan(2f), kind.ToString());
                if (kind == SurfaceKind.Flesh)
                {
                    Assert.That(plan.HasParticles, Is.False);
                }
            }
        }

        [Test]
        public void Timeline_AgesGrowAndSaturate()
        {
            Ex03_BurstPlan plan = Plan(SurfaceKind.Dirt, Vector3.back);
            Ex03_Timeline start = Ex03_ImpactosBalaMath.Evaluate(in plan, 0f);
            Ex03_Timeline mid = Ex03_ImpactosBalaMath.Evaluate(in plan, 0.3f);
            Ex03_Timeline end = Ex03_ImpactosBalaMath.Evaluate(in plan, 5f);

            Assert.That(start.CloudAge, Is.EqualTo(0f));
            Assert.That(start.CloudScale, Is.EqualTo(1f));
            Assert.That(mid.SparkAge, Is.GreaterThan(mid.CloudAge), "las chispas se apagan antes que la nube");
            Assert.That(mid.CloudScale, Is.GreaterThan(1f), "la nube crece");
            Assert.That(end.CloudAge, Is.EqualTo(1f));
            Assert.That(end.CloudScale, Is.EqualTo(2.4f).Within(1e-4f));
            Assert.That(Ex03_ImpactosBalaMath.Evaluate(in plan, -1f).FragmentAge, Is.EqualTo(0f));
        }

        [Test]
        public void VelocityBox_InvalidNormal_GoesUp()
        {
            Ex03_ImpactosBalaMath.VelocityBox(new Vector3(float.NaN, 0f, 0f), 1f, 3f, 0f, out Vector3 min, out Vector3 max);

            Assert.That(min.y, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(max.y, Is.EqualTo(3f).Within(1e-4f));
            Assert.That(max.x, Is.EqualTo(0f).Within(1e-4f), "apertura 0: sin dispersión lateral");
        }

        // ---------------------------------------------------------------- agujeros

        [Test]
        public void Holes_RingBufferOf64()
        {
            // Aceptación (d): tras 100 impactos quedan 64 agujeros, los más recientes.
            var ring = new Ex03_HoleRing(64);
            var owner = new int[64];
            for (int impact = 0; impact < 100; impact++)
            {
                bool full = ring.IsFull;
                int oldest = ring.OldestSlot;
                int slot = ring.Push();
                if (full)
                {
                    Assert.That(slot, Is.EqualTo(oldest), "con el anillo lleno se pisa el más viejo");
                    Assert.That(owner[slot], Is.EqualTo(impact - 64));
                }

                owner[slot] = impact;
            }

            Assert.That(ring.Count, Is.EqualTo(64));
            Assert.That(ring.Pushed, Is.EqualTo(100));
            var alive = new HashSet<int>(owner);
            Assert.That(alive.Count, Is.EqualTo(64));
            for (int impact = 36; impact < 100; impact++)
            {
                Assert.That(alive.Contains(impact), Is.True, "el impacto " + impact + " tiene que seguir");
            }

            ring.Clear();
            Assert.That(ring.Count, Is.EqualTo(0));
            Assert.That(ring.Push(), Is.EqualTo(0));
        }

        [TestCase(0f, 1f)]
        [TestCase(19.9f, 1f)]
        [TestCase(20.75f, 0.5f)]
        [TestCase(21.5f, 0f)]
        [TestCase(40f, 0f)]
        public void HoleAlpha_StaysTwentySecondsThenFades(float age, float expected)
        {
            Assert.That(Ex03_ImpactosBalaMath.HoleAlpha(age, 20f, 1.5f), Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void Hash_IsDeterministicAndSpread()
        {
            var a = new Vector3(-2.2f, 1.17f, 0.3f);
            Assert.That(Ex03_ImpactosBalaMath.Hash01(a, 1), Is.EqualTo(Ex03_ImpactosBalaMath.Hash01(a, 1)));
            Assert.That(Ex03_ImpactosBalaMath.Hash01(a, 1), Is.Not.EqualTo(Ex03_ImpactosBalaMath.Hash01(a, 2)));
            float sum = 0f;
            for (int i = 0; i < 200; i++)
            {
                float h = Ex03_ImpactosBalaMath.Hash01(new Vector3(i * 0.07f, 1f, 0.3f), 2);
                Assert.That(h, Is.InRange(0f, 1f));
                sum += h;
            }

            Assert.That(sum / 200f, Is.InRange(0.35f, 0.65f), "repartido");
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            var scenario = new Ex03_ImpactosBalaScenario();
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(26), Anchors(), new SphereWorld(), 6f));

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.EqualTo(Ex03_ImpactosBalaScenario.ShotTime(4, 2)).Within(1e-4f));
            Assert.That(scenario.LastCueSeconds, Is.EqualTo(4.5f + 2 * Ex03_ImpactosBalaScenario.WaterShotSpacing).Within(1e-4f), "el último tiro es al agua");
        }

        [Test]
        public void Scenario_FinalCatchesTheWaterColumn()
        {
            // Ola 5 (REV-B §26): el final del arnés (vuelta de 6 s - 0,2) caía cuando las gotas del último tiro (4,8 s) ya
            // habían bajado. Ahora el último tiro al agua sale entre 0,15 y 0,6 s antes: con vida de 0,9 s las gotas siguen
            // en el aire. Los paneles y la chapa mantienen sus tres tiros seguidos (0,15 s), como en la ficha.
            const float Final = 6f - 0.2f;
            float last = Ex03_ImpactosBalaScenario.ShotTime(4, Ex03_ImpactosBalaScenario.ShotsPerTarget - 1);
            Assert.That(Final - last, Is.InRange(0.15f, 0.6f));
            Assert.That(Final - last, Is.LessThan(Ex03_ImpactosBalaMath.Tuning.CreateDefault().FragmentSeconds), "gotas vivas en el final");
            for (int t = 0; t < 4; t++)
            {
                Assert.That(Ex03_ImpactosBalaScenario.Spacing(t), Is.EqualTo(Ex03_ImpactosBalaScenario.ShotSpacing), Ex03_ImpactosBalaScenario.Targets[t]);
                Assert.That(Ex03_ImpactosBalaScenario.ShotTime(t, 2), Is.LessThan(Ex03_ImpactosBalaScenario.TargetStarts[t + 1]), "los blancos no se pisan");
            }
        }

        [Test]
        public void Water_IsAColumnOfDropsNotABall()
        {
            // Ola 5 (REV-B §26: "una bola blanca"): 12 bocanadas claras al 55 % que la nube agrandaba x3,2. Ahora casi todo
            // son gotas estiradas a lo largo de la velocidad y el rocío es tenue.
            Ex03_ImpactProfile water = Ex03_ImpactProfile.DefaultFor(SurfaceKind.Water);
            Ex03_BurstPlan plan = Plan(SurfaceKind.Water, Vector3.up);

            Assert.That(water.FragmentScale.y / water.FragmentScale.x, Is.GreaterThanOrEqualTo(4f), "gotas estiradas, no bolitas");
            Assert.That(water.CloudCount, Is.LessThanOrEqualTo(6), "rocío: pocas bocanadas");
            Assert.That(water.CloudColor.a, Is.LessThanOrEqualTo(0.35f), "rocío tenue");
            Assert.That(water.FragmentCount, Is.GreaterThanOrEqualTo(4 * water.CloudCount), "casi todo son gotas");
            float g = -plan.GravityVector.y;
            float vMax = plan.FragmentVelocityMax.y;
            Assert.That(vMax * vMax / (2f * g), Is.GreaterThanOrEqualTo(0.8f), "la columna sube por lo menos 0,8 m");
            const float AtFinal = 0.3f;   // 5,8 s del final - 5,5 s del último tiro
            float top = vMax * AtFinal - 0.5f * g * AtFinal * AtFinal;
            Assert.That(top, Is.GreaterThan(0.8f), "en el final la gota más rápida va a más de 0,8 m del agua");
        }

        [Test]
        public void Station_WaterColumnStaysLeftOfTheFicha()
        {
            // Ola 5 (REV-B §26): la batea estaba en x = 2, detrás de la ficha (a 28° de la mirada) y la salpicadura se perdía
            // detrás del cartel. Visto desde el ancla de cámara, el impacto más a la derecha (más 15 cm de deriva de las
            // gotas) tiene que quedar 2° a la izquierda del borde izquierdo de la placa (INT-5: EX-03 no tiene fila en
            // ubicacion_fichas.json, usa la ubicación estándar de 4,5 m y 28°; si se le agrega una, revisar este test).
            // Y la madera tiene que entrar entera en el cuadro de 16:9.
            var camera = new Vector2(Ex03_ImpactosBalaAssets.CameraX, Ex03_ImpactosBalaAssets.CameraZ);
            Vector2 plate = FichaLayout.PlateOffsetXZ(0f, 1f, FichaPlacement.Standard);
            float bearing = FichaLayout.BearingDegrees * Mathf.Deg2Rad;
            var plateRight = new Vector2(Mathf.Cos(bearing), -Mathf.Sin(bearing));
            Vector2 plateLeft = plate - plateRight * (FichaLayout.PlateWidth * 0.5f);
            float plateAngle = Mathf.Atan2(plateLeft.x, plateLeft.y) * Mathf.Rad2Deg;

            float column = float.NegativeInfinity;
            foreach (Vector2 o in Ex03_ImpactosBalaScenario.Offsets)
            {
                Vector2 drop = new Vector2(Ex03_ImpactosBalaAssets.TargetX[4] + o.x + 0.15f, o.y) - camera;
                column = Mathf.Max(column, Mathf.Atan2(drop.x, drop.y) * Mathf.Rad2Deg);
            }

            Assert.That(column, Is.LessThan(plateAngle - 2f),
                "columna hasta " + column.ToString("0.0") + "°, borde de la ficha en " + plateAngle.ToString("0.0") + "°");

            float halfHorizontal = Mathf.Atan(Mathf.Tan(25f * Mathf.Deg2Rad) * 16f / 9f) * Mathf.Rad2Deg;
            Vector2 woodLeft = new Vector2(Ex03_ImpactosBalaAssets.TargetX[0] - 0.4f, Ex03_ImpactosBalaAssets.FaceZ) - camera;
            Assert.That(Mathf.Atan2(woodLeft.x, woodLeft.y) * Mathf.Rad2Deg, Is.GreaterThan(-(halfHorizontal - 3f)), "la madera entra en el cuadro");
        }

        [Test]
        public void Holes_ReadFromTheStationCamera()
        {
            // Ola 5: desde la cámara de la estación (FOV vertical 50°, captura de 1080 px: f = 1158 px; distancia en planta
            // hasta cada blanco, 5,1 a 5,9 m) el núcleo de cada agujero mide 10 px o más y el borde astillado 22 px o más.
            float focal = 540f / Mathf.Tan(25f * Mathf.Deg2Rad);
            for (int t = 0; t < Ex03_ImpactosBalaScenario.Surfaces.Length; t++)
            {
                SurfaceKind kind = Ex03_ImpactosBalaScenario.Surfaces[t];
                Ex03_ImpactProfile p = Ex03_ImpactProfile.DefaultFor(kind);
                if (!p.LeavesHole)
                {
                    continue;
                }

                float distance = new Vector2(Ex03_ImpactosBalaAssets.TargetX[t] - Ex03_ImpactosBalaAssets.CameraX,
                    Ex03_ImpactosBalaAssets.FaceZ - Ex03_ImpactosBalaAssets.CameraZ).magnitude;
                float core = 2f * Ex03_ImpactosBalaAssets.HoleCoreRadius * p.HoleSize * focal / distance;
                float rim = 2f * Ex03_ImpactosBalaAssets.HoleRimRadius * p.HoleSize * focal / distance;
                Assert.That(core, Is.GreaterThanOrEqualTo(10f), kind + ": núcleo de " + core.ToString("0.0") + " px");
                Assert.That(rim, Is.GreaterThanOrEqualTo(22f), kind + ": borde de " + rim.ToString("0.0") + " px");
            }
        }

        [Test]
        public void Chain_FiveTargetsThreeShotsEach()
        {
            using var rig = new ModelTestRig(26);
            var cues = new CueBus(rig.Log);
            var received = new List<ImpactCue>();
            var times = new List<float>();
            cues.Subscribe<ImpactCue>((in ImpactCue cue) =>
            {
                received.Add(cue);
                times.Add(rig.Clock.Time);
            });

            var world = new SphereWorld();
            FakeAnchors anchors = Anchors();
            world.Anchors = anchors;
            rig.Own(new BallisticsModel(rig.Bus, world, BallisticsSettings.CreateDefault()));
            rig.Own(new Ex03_ImpactosBalaController(rig.Bus, cues, rig.Clock, rig.Log));

            var scenario = new Ex03_ImpactosBalaScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, anchors, world, 6f));
            const float dt = 1f / 60f;
            while (rig.Clock.Time < 6f - 1e-4f)
            {
                rig.Step(dt);
                scenario.Tick(rig.Clock.Time, dt);
            }

            Assert.That(world.EntityCount, Is.EqualTo(15), "tres esferas por blanco");
            Assert.That(received.Count, Is.EqualTo(15));
            for (int t = 0; t < 5; t++)
            {
                for (int s = 0; s < 3; s++)
                {
                    int i = t * 3 + s;
                    Assert.That(received[i].Surface, Is.EqualTo(Ex03_ImpactosBalaScenario.Surfaces[t]), "tiro " + i);
                    Assert.That(times[i], Is.EqualTo(Ex03_ImpactosBalaScenario.ShotTime(t, s)).Within(0.02f));
                    Vector3 expected = scenario.ImpactPoint(t, s);
                    Assert.That((received[i].Point - expected).magnitude, Is.LessThan(1e-3f), "aceptación (c): el impacto cae en la cara");
                    Vector3 normal = Ex03_ImpactosBalaScenario.IsHorizontal(t) ? Vector3.up : new Vector3(0f, 0f, -1f);
                    Assert.That(Vector3.Dot(received[i].Normal, normal), Is.GreaterThan(0.9999f), "alineado a la normal de la cara");
                }
            }

            Assert.That(rig.Log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- grafos (sólo en Unity)

        [Test]
        [Category("Unity")]
        public void Graph_HasThreeSystemsInGroups()
        {
            RequireUnity();
            UnityChecks.HasThreeSystems();
        }

        [Test]
        [Category("Unity")]
        public void Graph_OutputsUseOwnShaderGraphsWithoutSubgraphs()
        {
            RequireUnity();
            UnityChecks.OutputsWithoutSubgraphs();
        }

        [Test]
        [Category("Unity")]
        public void HoleShader_HasPolarCoordinatesAndDistance()
        {
            RequireUnity();
            UnityChecks.HoleShader();
        }

        // ---------------------------------------------------------------- ayudas

        private const float Floor = 0.3f;

        private Ex03_ImpactosBalaController NewController()
        {
            return new Ex03_ImpactosBalaController(_domain, _cues, _clock, _log);
        }

        private static Ex03_BurstPlan Plan(SurfaceKind surface, Vector3 normal)
        {
            Ex03_ImpactProfile profile = Ex03_ImpactProfile.DefaultFor(surface);
            Ex03_ImpactosBalaMath.Tuning tuning = Ex03_ImpactosBalaMath.Tuning.CreateDefault();
            return Ex03_ImpactosBalaMath.Compute(normal, in profile, in tuning);
        }

        private static float MaxChannel(Color c)
        {
            return Mathf.Max(c.r, Mathf.Max(c.g, c.b));
        }

        private static FakeAnchors Anchors()
        {
            var anchors = new FakeAnchors();
            float[] x = { -2f, -1f, 0f, 1f, 2f };
            for (int t = 0; t < 5; t++)
            {
                Vector3 p = Ex03_ImpactosBalaScenario.IsHorizontal(t) ? new Vector3(x[t], Floor + 0.12f, 0f) : new Vector3(x[t], Floor + 0.7f, 0.3f);
                anchors.Set(Ex03_ImpactosBalaScenario.Targets[t], p);
            }

            return anchors;
        }

        private static void RequireUnity()
        {
            try
            {
                UnityChecks.Probe();
            }
            catch (Exception)
            {
                Assert.Ignore("Necesita el Editor de Unity: lee los grafos generados.");
            }
        }

        private static class UnityChecks
        {
            private const string VfxPath = "Assets/E_VFX/Final/VFXGraphs/EX-03_ImpactosBala.vfx";
            private const string HolePath = "Assets/E_VFX/Final/Shaders/EX-03_Agujero.shadergraph";
            private const string ParticlePath = "Assets/E_VFX/Final/Shaders/EX-03_Particula.shadergraph";
            private const string SparkPath = "Assets/E_VFX/Final/Shaders/EX-03_Chispa.shadergraph";

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void Probe()
            {
                if (string.IsNullOrEmpty(Application.dataPath))
                {
                    throw new InvalidOperationException("sin dataPath");
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void HasThreeSystems()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.Systems, Is.EqualTo(3));
                Assert.That(report.Groups, Is.EqualTo(3));
                Assert.That(report.StickyNotes, Is.EqualTo(3));
                CollectionAssert.Contains(report.Events, Ex03_ImpactosBalaView.ImpactEvent);
                CollectionAssert.Contains(report.ExposedProperties, Ex03_ImpactosBalaView.CloudColorProperty);
                CollectionAssert.Contains(report.ExposedProperties, Ex03_ImpactosBalaView.SparkCountProperty);
                Assert.That(report.NamingViolations, Is.Empty);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void OutputsWithoutSubgraphs()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                string all = string.Join(";", report.OutputsShaderGraphs);
                StringAssert.Contains("EX-03_Particula.shadergraph", all);
                StringAssert.Contains("EX-03_Chispa.shadergraph", all);
                StringAssert.DoesNotContain("VFX_", all, "los VFX_* compartidos traen subgraphs y la ficha pide subgraphs No");
                foreach (string path in new[] { ParticlePath, SparkPath, HolePath })
                {
                    SgReport sg = Sg.Inspect(path);
                    Assert.That(sg.Errors, Is.EqualTo(0), path + ": " + string.Join(" | ", sg.ErrorMessages));
                    CollectionAssert.DoesNotContain(sg.NodeTypes, "SubGraphNode", path);
                    Assert.That(sg.NamingViolations, Is.Empty, path);
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void HoleShader()
            {
                SgReport report = Sg.Inspect(HolePath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                CollectionAssert.Contains(report.NodeTypes, "PolarCoordinatesNode");
                CollectionAssert.Contains(report.NodeTypes, "SineNode");
                CollectionAssert.Contains(report.NodeTypes, "DistanceNode");
                Assert.That(report.NonCursadaNodesWithoutNote, Is.Empty);
            }
        }

        /// <summary>Mundo de esferas con el mismo raycast que el MockWorld (sin suelo: los tiros son horizontales o al agua).</summary>
        private sealed class SphereWorld : IMockWorld, ISpatialQuery
        {
            private readonly List<(EntityId Id, string Anchor, Vector3 Position, float Radius, SurfaceKind Surface)> _entities =
                new List<(EntityId, string, Vector3, float, SurfaceKind)>();
            private readonly Dictionary<string, SurfaceKind> _zones = new Dictionary<string, SurfaceKind>(StringComparer.Ordinal);
            private int _next;

            public FakeAnchors Anchors { get; set; }

            public int EntityCount => _entities.Count;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                var id = new EntityId(++_next);
                SurfaceKind surface = _zones.TryGetValue(anchorName, out SurfaceKind s) ? s : SurfaceKind.Wood;
                Vector3 position = Anchors != null ? Anchors.Position(anchorName) : Vector3.zero;
                _entities.Add((id, anchorName, position, radius, surface));
                return id;
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
                _zones[anchorName] = surface;
            }

            public Vector3 PositionOf(EntityId id)
            {
                foreach (var e in _entities)
                {
                    if (e.Id == id)
                    {
                        return e.Position;
                    }
                }

                return Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
                for (int i = 0; i < _entities.Count; i++)
                {
                    if (_entities[i].Id == id)
                    {
                        var e = _entities[i];
                        _entities[i] = (e.Id, e.Anchor, worldPosition, e.Radius, e.Surface);
                    }
                }
            }

            public void Clear()
            {
                _entities.Clear();
                _zones.Clear();
                _next = 0;
            }

            public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
            {
                return 0;
            }

            public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
            {
                Vector3 dir = direction.normalized;
                float best = float.PositiveInfinity;
                int bestIndex = -1;
                for (int i = 0; i < _entities.Count; i++)
                {
                    var e = _entities[i];
                    Vector3 oc = origin - e.Position;
                    float b = Vector3.Dot(oc, dir);
                    float c = Vector3.Dot(oc, oc) - e.Radius * e.Radius;
                    float disc = b * b - c;
                    if (disc < 0f)
                    {
                        continue;
                    }

                    float t = -b - Mathf.Sqrt(disc);
                    if (t >= 0f && t <= maxDistance && t < best)
                    {
                        best = t;
                        bestIndex = i;
                    }
                }

                if (bestIndex < 0)
                {
                    return default;
                }

                var hit = _entities[bestIndex];
                Vector3 point = origin + dir * best;
                return new RayHit(true, point, (point - hit.Position).normalized, hit.Surface, hit.Id, best);
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _positions = new Dictionary<string, Vector3>(StringComparer.Ordinal);

            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => new Vector3(0f, 0f, 1f);

            public void Set(string name, Vector3 position)
            {
                _positions[name] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _positions.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _positions.ContainsKey(anchorName);
            }
        }
    }
}
