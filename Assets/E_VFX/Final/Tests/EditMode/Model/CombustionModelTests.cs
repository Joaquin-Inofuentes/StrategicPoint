// VFXFinal · WP-13B · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// CombustionModel: quemado y calor, umbral de publicación, encendido por entidad, zona y área, contagio por
    /// distancia, viento y combustible (EX-02), tope de nodos, daño por fuego y determinismo.
    /// </summary>
    [Category("Model")]
    public sealed class CombustionModelTests
    {
        private ModelTestRig _rig;
        private SphereWorldFake _world;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig(1);
            _world = new SphereWorldFake();
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private CombustionModel NewModel(CombustionSettings settings)
        {
            return _rig.Own(new CombustionModel(_rig.Bus, _rig.Clock, _rig.Random, _world, settings));
        }

        private static CombustionSettings NoSpread()
        {
            CombustionSettings settings = CombustionSettings.CreateDefault();
            settings.SpreadRadius = 0.01f;
            return settings;
        }

        private EntityId Register(int id, Vector3 position, float fuel = 1f, float threshold = 0f, float radius = 0.5f)
        {
            var entity = new EntityId(id);
            _rig.Bus.Publish(new FlammableRegistered(entity, position, radius, fuel, threshold));
            return entity;
        }

        private void Ignite(EntityId id, float intensity = 1f)
        {
            _rig.Bus.Publish(new IgniteRequested(id, Vector3.zero, 0f, intensity));
        }

        // ------------------------------------------------------------------ quemado y calor

        [Test]
        public void Burn_ProgressesAtBurnRateOverFuel()
        {
            CombustionSettings settings = NoSpread();
            settings.BurnRate = 0.5f;
            CombustionModel model = NewModel(settings);
            EntityId node = Register(1, Vector3.zero, fuel: 2f);
            Ignite(node);

            _rig.Run(2f);
            Assert.That(model.Burn01Of(node), Is.EqualTo(0.5f).Within(0.03f), "0,5/s con combustible 2 = 0,25/s");

            _rig.Run(2.1f);
            Assert.That(model.Burn01Of(node), Is.EqualTo(1f));
        }

        [Test]
        public void Heat_RisesOnIgnition_AndDecaysInCoolSeconds()
        {
            CombustionSettings settings = NoSpread();
            settings.BurnRate = 1f;
            settings.HeatRiseSeconds = 0.5f;
            settings.CoolSeconds = 2f;
            CombustionModel model = NewModel(settings);
            EntityId node = Register(1, Vector3.zero);
            Ignite(node);

            _rig.Run(0.25f);
            Assert.That(model.Heat01Of(node), Is.EqualTo(0.5f).Within(0.11f), "sube en HeatRiseSeconds");
            _rig.Run(0.5f);
            Assert.That(model.Heat01Of(node), Is.EqualTo(1f));

            _rig.RunTo(1.0f + 1f);   // consumido a 1 s; un segundo de enfriado
            Assert.That(model.IsBurning(node), Is.False);
            Assert.That(model.Heat01Of(node), Is.EqualTo(0.5f).Within(0.05f), "baja en CoolSeconds");

            _rig.Run(1.2f);
            Assert.That(model.Heat01Of(node), Is.EqualTo(0f));
        }

        [Test]
        public void Progress_PublishedWithThresholdOf002_AndEndpoints()
        {
            NewModel(NoSpread());
            FactRecorder<BurnProgressChanged> progress = _rig.Record<BurnProgressChanged>();
            EntityId node = Register(1, Vector3.zero);
            Ignite(node);

            _rig.Run(12f, 1f / 120f);

            Assert.That(progress.Count, Is.GreaterThan(20));
            Assert.That(progress.Count, Is.LessThan(200), "no publica cada paso");
            for (int i = 1; i < progress.Count; i++)
            {
                BurnProgressChanged now = progress.Items[i];
                BurnProgressChanged before = progress.Items[i - 1];
                bool endpoint = now.Burn01 == 1f || now.Heat01 == 0f || now.Heat01 == 1f;
                float change = Mathf.Max(Mathf.Abs(now.Burn01 - before.Burn01), Mathf.Abs(now.Heat01 - before.Heat01));
                Assert.That(endpoint || change >= 0.02f - 1e-5f, Is.True, "cambio de " + change + " en la publicación " + i);
            }

            Assert.That(progress.Last.Burn01, Is.EqualTo(1f));
            Assert.That(progress.Last.Heat01, Is.EqualTo(0f), "el último progreso deja el calor en 0");
        }

        [Test]
        public void BurnedOut_PublishedOnce_AtFullBurn()
        {
            NewModel(NoSpread());
            FactRecorder<BurnedOut> burnedOut = _rig.Record<BurnedOut>();
            FactRecorder<BurnProgressChanged> progress = _rig.Record<BurnProgressChanged>();
            EntityId node = Register(1, Vector3.zero);
            Ignite(node);

            _rig.Run(15f);
            Ignite(node);
            _rig.Run(2f);

            Assert.That(burnedOut.Count, Is.EqualTo(1));
            Assert.That(burnedOut.First.Id, Is.EqualTo(node));
            int index = progress.Items.FindIndex(p => p.Burn01 == 1f);
            Assert.That(index, Is.GreaterThanOrEqualTo(0));
            Assert.That(progress.Times[index], Is.EqualTo(burnedOut.Times[0]), "el progreso 1 sale en el mismo paso que BurnedOut");
        }

        [Test]
        public void ShOp03Loop_BurnsOutAround75_AndCoolsByTheEnd()
        {
            // SH-OP-03 (10 s): 0,5 registra dos inflamables; 1,0 encendido; el frente avanza 6 s; 7,5 se apaga.
            CombustionModel model = NewModel(CombustionSettings.CreateDefault());
            FactRecorder<BurnedOut> burnedOut = _rig.Record<BurnedOut>();
            FactRecorder<IgnitionStarted> ignitions = _rig.Record<IgnitionStarted>();
            var panel = new EntityId(1);
            var corner = new Vector3(-0.9f, 0.1f, 0f);
            _rig.At(0.5f, () =>
            {
                Register(1, Vector3.zero, radius: 1f);
                Register(2, new Vector3(30f, 0f, 0f), radius: 0.5f);
            });
            _rig.At(1.0f, () => _rig.Bus.Publish(new IgniteRequested(panel, corner, 0f, 1f)));

            _rig.RunTo(10f);

            Assert.That(ignitions.Count, Is.EqualTo(1));
            Assert.That(ignitions.First.Point, Is.EqualTo(corner), "el punto de encendido por entidad es el del pedido");
            Assert.That(burnedOut.Count, Is.EqualTo(1));
            Assert.That(burnedOut.Times[0], Is.InRange(7.0f, 8.0f));
            Assert.That(model.Heat01Of(panel), Is.EqualTo(0f));
        }

        // ------------------------------------------------------------------ encendido

        [Test]
        public void Ignite_ByEntity_RespectsThreshold()
        {
            CombustionModel model = NewModel(NoSpread());
            FactRecorder<IgnitionStarted> ignitions = _rig.Record<IgnitionStarted>();
            EntityId node = Register(1, Vector3.zero, threshold: 0.6f);

            Ignite(node, 0.5f);
            Assert.That(ignitions.Count, Is.EqualTo(0), "intensidad bajo el umbral");

            Ignite(node, 0.6f);
            Assert.That(ignitions.Count, Is.EqualTo(1));
            Assert.That(model.IsBurning(node), Is.True);

            Ignite(node, 1f);
            Assert.That(ignitions.Count, Is.EqualTo(1), "no se enciende dos veces");
        }

        [Test]
        public void Ignite_UnknownEntity_DoesNothing()
        {
            NewModel(NoSpread());
            FactRecorder<IgnitionStarted> ignitions = _rig.Record<IgnitionStarted>();

            Ignite(new EntityId(99));

            Assert.That(ignitions.Count, Is.EqualTo(0));
        }

        [Test]
        public void Ignite_ByZone_OnlyInsideRadius()
        {
            CombustionModel model = NewModel(NoSpread());
            EntityId inside = Register(1, new Vector3(1f, 0f, 0f), radius: 0.2f);
            EntityId touching = Register(2, new Vector3(2.4f, 0f, 0f), radius: 0.5f);
            EntityId outside = Register(3, new Vector3(4f, 0f, 0f), radius: 0.5f);

            _rig.Bus.Publish(new IgniteRequested(EntityId.None, Vector3.zero, 2f, 1f));

            Assert.That(model.IsBurning(inside), Is.True);
            Assert.That(model.IsBurning(touching), Is.True, "la zona toca el borde del nodo");
            Assert.That(model.IsBurning(outside), Is.False);
        }

        [Test]
        public void FireArea_IgnitesFlammablesInside()
        {
            CombustionModel model = NewModel(NoSpread());
            EntityId inside = Register(1, new Vector3(0.5f, 0f, 0.5f), threshold: 0.9f);
            EntityId outside = Register(2, new Vector3(6f, 0f, 0f));

            _rig.Bus.Publish(new FireAreaStarted(1, Vector3.zero, 1.5f, 3f));

            Assert.That(model.IsBurning(inside), Is.True, "el área enciende aunque el umbral sea alto");
            Assert.That(model.IsBurning(outside), Is.False);
            Assert.That(model.ActiveAreaCount, Is.EqualTo(1));

            _rig.Run(3.1f);
            Assert.That(model.ActiveAreaCount, Is.EqualTo(0), "el área dura DurationSeconds");
        }

        [Test]
        public void FireArea_IgnitesNodesRegisteredWhileActive()
        {
            CombustionModel model = NewModel(NoSpread());
            _rig.Bus.Publish(new FireAreaStarted(1, Vector3.zero, 2f, 4f));
            _rig.Run(0.2f);
            EntityId late = Register(1, new Vector3(1f, 0f, 0f));

            _rig.Run(0.6f);

            Assert.That(model.IsBurning(late), Is.True);
        }

        // ------------------------------------------------------------------ daño por fuego

        [Test]
        public void FireDamage_ToEntitiesInsideArea_InIntervals()
        {
            NewModel(NoSpread());
            FactRecorder<DamageRequested> damage = _rig.Record<DamageRequested>();
            EntityId soldier = _world.Add(10, EntityKind.Soldier, new Vector3(0.5f, 0f, 0f), 0.4f);
            _world.Add(11, EntityKind.Soldier, new Vector3(8f, 0f, 0f), 0.4f);

            _rig.Bus.Publish(new FireAreaStarted(1, Vector3.zero, 2f, 3f));
            _rig.Run(5f);

            Assert.That(damage.Count, Is.InRange(5, 6), "cada 0,5 s durante los 3 s del área");
            for (int i = 0; i < damage.Count; i++)
            {
                Assert.That(damage.Items[i].Target, Is.EqualTo(soldier));
                Assert.That(damage.Items[i].Kind, Is.EqualTo(DamageKind.Fire));
                Assert.That(damage.Items[i].Amount, Is.EqualTo(5f).Within(1e-4f), "10 por segundo x 0,5 s");
            }

            for (int i = 1; i < damage.Count; i++)
            {
                Assert.That(damage.Times[i] - damage.Times[i - 1], Is.EqualTo(0.5f).Within(0.02f));
            }

            Assert.That(damage.Times[damage.Count - 1], Is.LessThanOrEqualTo(3.05f), "termina con el área");
        }

        [Test]
        public void FireDamage_NextToBurningNode_NotToFlammablesThemselves()
        {
            NewModel(NoSpread());
            FactRecorder<DamageRequested> damage = _rig.Record<DamageRequested>();
            EntityId crate = Register(1, Vector3.zero, radius: 0.5f);
            _world.Add(1, EntityKind.Flammable, Vector3.zero, 0.5f);
            EntityId soldier = _world.Add(10, EntityKind.Soldier, new Vector3(1.2f, 0f, 0f), 0.3f);
            _world.Add(11, EntityKind.Soldier, new Vector3(5f, 0f, 0f), 0.3f);

            Ignite(crate);
            _rig.Run(3f);

            Assert.That(damage.Count, Is.GreaterThanOrEqualTo(4));
            for (int i = 0; i < damage.Count; i++)
            {
                Assert.That(damage.Items[i].Target, Is.EqualTo(soldier), "sólo la entidad junto al fuego, nunca el cajón");
                Assert.That(damage.Items[i].Kind, Is.EqualTo(DamageKind.Fire));
                Assert.That(damage.Items[i].Direction.x, Is.GreaterThan(0.9f), "la dirección va del fuego a la entidad");
            }
        }

        [Test]
        public void FireDamage_OncePerEntityPerInterval()
        {
            NewModel(NoSpread());
            FactRecorder<DamageRequested> damage = _rig.Record<DamageRequested>();
            Register(1, new Vector3(0.6f, 0f, 0f));
            _world.Add(10, EntityKind.Soldier, Vector3.zero, 0.3f);

            _rig.Bus.Publish(new FireAreaStarted(1, Vector3.zero, 2f, 2f));
            _rig.Bus.Publish(new FireAreaStarted(2, Vector3.zero, 1f, 2f));
            _rig.Run(1.01f);

            Assert.That(damage.Count, Is.EqualTo(2), "dos áreas y un nodo ardiendo: una sola vez por intervalo");
        }

        [Test]
        public void ContractConstructor_WithoutSpatialQuery_HasNoEntityDamage()
        {
            _rig.Own(new CombustionModel(_rig.Bus, _rig.Clock, _rig.Random, NoSpread()));
            FactRecorder<DamageRequested> damage = _rig.Record<DamageRequested>();
            _world.Add(10, EntityKind.Soldier, Vector3.zero, 0.3f);
            FactRecorder<IgnitionStarted> ignitions = _rig.Record<IgnitionStarted>();
            Register(1, Vector3.zero);

            _rig.Bus.Publish(new FireAreaStarted(1, Vector3.zero, 2f, 2f));
            _rig.Run(2f);

            Assert.That(ignitions.Count, Is.EqualTo(1));
            Assert.That(damage.Count, Is.EqualTo(0));
        }

        // ------------------------------------------------------------------ contagio (EX-02)

        private static readonly int[] Seeds = { 1, 2, 3, 4, 5, 6, 7, 8 };

        /// <summary>Grilla 9 x 5 cada 2 m con el origen en el centro; devuelve (sotavento, barlovento) a los 10 s.</summary>
        private static void SpreadOnGrid(int seed, Vector3 windDirection, float windSpeed, out int downwind, out int upwind,
            List<FireSpread> spreads = null)
        {
            using var rig = new ModelTestRig(seed);
            var model = rig.Own(new CombustionModel(rig.Bus, rig.Clock, rig.Random, new SphereWorldFake(),
                CombustionSettings.CreateDefault()));
            FactRecorder<FireSpread> recorder = rig.Record<FireSpread>();
            var ids = new List<EntityId>();
            var xs = new List<float>();
            int next = 1;
            for (int ix = -4; ix <= 4; ix++)
            {
                for (int iz = -2; iz <= 2; iz++)
                {
                    var id = new EntityId(next++);
                    rig.Bus.Publish(new FlammableRegistered(id, new Vector3(ix * 2f, 0f, iz * 2f), 0.5f, 1f, 0.2f));
                    ids.Add(id);
                    xs.Add(ix * 2f);
                }
            }

            rig.At(0.5f, () => rig.Bus.Publish(new WindChanged(windDirection, windSpeed, 0f)));
            rig.At(1.0f, () => rig.Bus.Publish(new IgniteRequested(new EntityId(23), Vector3.zero, 0f, 1f)));   // (0, 0)
            rig.RunTo(10f);

            downwind = 0;
            upwind = 0;
            for (int i = 0; i < ids.Count; i++)
            {
                if (!model.HasIgnited(ids[i]))
                {
                    continue;
                }

                if (xs[i] > 0.1f)
                {
                    downwind++;
                }
                else if (xs[i] < -0.1f)
                {
                    upwind++;
                }
            }

            spreads?.AddRange(recorder.Items);
        }

        [Test]
        public void Spread_FavorsDownwind()
        {
            foreach (int seed in Seeds)
            {
                SpreadOnGrid(seed, new Vector3(1f, 0f, 0f), 3f, out int downwind, out int upwind);
                Assert.That(downwind, Is.GreaterThanOrEqualTo(3 * Mathf.Max(1, upwind)),
                    "semilla " + seed + ": sotavento " + downwind + ", barlovento " + upwind);
            }
        }

        [Test]
        public void Spread_IsotropicWithoutWind()
        {
            foreach (int seed in Seeds)
            {
                SpreadOnGrid(seed, new Vector3(1f, 0f, 0f), 0f, out int right, out int left);
                Assert.That(right, Is.GreaterThan(0), "semilla " + seed + ": el fuego avanza");
                float ratio = right / (float)Mathf.Max(1, left);
                Assert.That(ratio, Is.InRange(0.5f, 2f), "semilla " + seed + ": derecha " + right + ", izquierda " + left);
            }
        }

        [Test]
        public void Spread_RespectsRadius()
        {
            CombustionModel model = NewModel(CombustionSettings.CreateDefault());
            FactRecorder<FireSpread> spreads = _rig.Record<FireSpread>();
            EntityId source = Register(1, Vector3.zero);
            EntityId near = Register(2, new Vector3(-3.4f, 0f, 0f));
            EntityId far = Register(3, new Vector3(0f, 0f, 3.6f));   // a 4,95 m de "near"
            _rig.Bus.Publish(new WindChanged(new Vector3(-1f, 0f, 1f), 10f, 0f));   // a favor de los dos
            Ignite(source);

            _rig.Run(30f);

            Assert.That(model.HasIgnited(far), Is.False, "a 3,6 m (radio 3,5) nunca se enciende, ni con viento a favor");
            for (int i = 0; i < spreads.Count; i++)
            {
                float distance = (spreads.Items[i].ToPosition - spreads.Items[i].FromPosition).magnitude;
                Assert.That(distance, Is.LessThanOrEqualTo(3.5f));
            }

            Assert.That(model.HasIgnited(near), Is.True, "a 3,4 m sí");
        }

        [Test]
        public void Spread_PublishesFireSpreadAndIgnition()
        {
            NewModel(CombustionSettings.CreateDefault());
            FactRecorder<FireSpread> spreads = _rig.Record<FireSpread>();
            FactRecorder<IgnitionStarted> ignitions = _rig.Record<IgnitionStarted>();
            EntityId a = Register(1, Vector3.zero);
            EntityId b = Register(2, new Vector3(1f, 0f, 0f));
            Ignite(a);

            _rig.Run(10f);

            Assert.That(spreads.Count, Is.EqualTo(1));
            Assert.That(spreads.First.From, Is.EqualTo(a));
            Assert.That(spreads.First.To, Is.EqualTo(b));
            Assert.That(spreads.First.ToPosition, Is.EqualTo(new Vector3(1f, 0f, 0f)));
            Assert.That(ignitions.Count, Is.EqualTo(2));
            Assert.That(ignitions.Items[1].Point.x, Is.EqualTo(0.5f).Within(1e-4f), "se enciende del lado que mira al origen");
        }

        [Test]
        public void Spread_FasterWithMoreFuel()
        {
            float lean = MeanSpreadDelay(0.5f);
            float rich = MeanSpreadDelay(3f);

            Assert.That(rich, Is.LessThan(lean), "el vecino con más combustible se prende antes");
        }

        private static float MeanSpreadDelay(float targetFuel)
        {
            float total = 0f;
            for (int seed = 1; seed <= 20; seed++)
            {
                using var rig = new ModelTestRig(seed);
                rig.Own(new CombustionModel(rig.Bus, rig.Clock, rig.Random, new SphereWorldFake(), CombustionSettings.CreateDefault()));
                FactRecorder<FireSpread> spreads = rig.Record<FireSpread>();
                rig.Bus.Publish(new FlammableRegistered(new EntityId(1), Vector3.zero, 0.5f, 1f, 0f));
                rig.Bus.Publish(new FlammableRegistered(new EntityId(2), new Vector3(2f, 0f, 0f), 0.5f, targetFuel, 0f));
                rig.Bus.Publish(new IgniteRequested(new EntityId(1), Vector3.zero, 0f, 1f));
                rig.Run(8f);
                total += spreads.Count > 0 ? spreads.Times[0] : 8f;
            }

            return total / 20f;
        }

        [Test]
        public void Spread_DeterministicBySeed()
        {
            var a = new List<FireSpread>();
            var b = new List<FireSpread>();
            var c = new List<FireSpread>();
            SpreadOnGrid(42, new Vector3(1f, 0f, 0f), 3f, out _, out _, a);
            SpreadOnGrid(42, new Vector3(1f, 0f, 0f), 3f, out _, out _, b);
            SpreadOnGrid(43, new Vector3(1f, 0f, 0f), 3f, out _, out _, c);

            Assert.That(a.Count, Is.GreaterThan(5));
            Assert.That(b.Count, Is.EqualTo(a.Count));
            for (int i = 0; i < a.Count; i++)
            {
                Assert.That(b[i].From, Is.EqualTo(a[i].From));
                Assert.That(b[i].To, Is.EqualTo(a[i].To));
            }

            bool differs = c.Count != a.Count;
            for (int i = 0; !differs && i < a.Count; i++)
            {
                differs = c[i].To != a[i].To || c[i].From != a[i].From;
            }

            Assert.That(differs, Is.True, "otra semilla, otro incendio");
        }

        [Test]
        public void Spread_IndependentOfFrameRate()
        {
            List<EntityId> at30 = IgnitionOrder(1f / 30f);
            List<EntityId> at144 = IgnitionOrder(1f / 144f);

            Assert.That(at144, Is.EqualTo(at30), "paso fijo: el mismo incendio a 30 y a 144 cuadros por segundo");
        }

        private static List<EntityId> IgnitionOrder(float deltaTime)
        {
            using var rig = new ModelTestRig(5);
            rig.Own(new CombustionModel(rig.Bus, rig.Clock, rig.Random, new SphereWorldFake(), CombustionSettings.CreateDefault()));
            FactRecorder<IgnitionStarted> ignitions = rig.Record<IgnitionStarted>();
            for (int i = 0; i < 10; i++)
            {
                rig.Bus.Publish(new FlammableRegistered(new EntityId(i + 1), new Vector3(i * 2f, 0f, 0f), 0.5f, 1f, 0f));
            }

            rig.Bus.Publish(new IgniteRequested(new EntityId(1), Vector3.zero, 0f, 1f));
            rig.Run(12f, deltaTime);
            var order = new List<EntityId>();
            for (int i = 0; i < ignitions.Count; i++)
            {
                order.Add(ignitions.Items[i].Id);
            }

            return order;
        }

        [Test]
        public void Ex02Station_WindModelDrivesSpreadDownwind_WithinBudget()
        {
            // EX-02 (20 s): arena doble 24 x 12 con 30 nodos; viento hacia +X a 3 m/s (por WindModel); 1,0 enciende un
            // nodo del borde de barlovento; el fuego avanza a favor del viento sin pasar el tope de 12.
            using var rig = new ModelTestRig(2026);
            rig.Own(new WindModel(rig.Bus, rig.Clock, rig.Random, WindSettings.CreateDefault()));
            var model = rig.Own(new CombustionModel(rig.Bus, rig.Clock, rig.Random, new SphereWorldFake(),
                CombustionSettings.CreateDefault()));
            FactRecorder<FireSpread> spreads = rig.Record<FireSpread>();
            var ids = new List<EntityId>();
            int next = 1;
            for (int ix = 0; ix < 10; ix++)
            {
                for (int iz = 0; iz < 3; iz++)
                {
                    var id = new EntityId(next++);
                    float jitter = ((ix * 7 + iz * 3) % 5) * 0.15f;
                    rig.Bus.Publish(new FlammableRegistered(id, new Vector3(-10.5f + ix * 2.4f, 0f, -3f + iz * 3f + jitter), 0.6f, 1f, 0.2f));
                    ids.Add(id);
                }
            }

            rig.At(0.5f, () => rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 3f, 0.2f)));
            rig.At(1.0f, () => rig.Bus.Publish(new IgniteRequested(ids[1], new Vector3(-10.5f, 0f, 0f), 0f, 1f)));

            int peak = 0;
            float maxX = -100f;
            while (rig.Clock.Time < 10f)
            {
                rig.Step(1f / 60f);
                peak = Mathf.Max(peak, model.BurningCount);
            }

            int ignited = 0;
            for (int i = 0; i < ids.Count; i++)
            {
                if (model.HasIgnited(ids[i]))
                {
                    ignited++;
                }
            }

            for (int i = 0; i < spreads.Count; i++)
            {
                maxX = Mathf.Max(maxX, spreads.Items[i].ToPosition.x);
            }

            Assert.That(peak, Is.LessThanOrEqualTo(12), "nunca más de 12 nodos ardiendo");
            Assert.That(ignited, Is.GreaterThanOrEqualTo(10), "a los 10 s el fuego avanzó");
            Assert.That(maxX, Is.GreaterThan(0f), "pasó la mitad de la arena a favor del viento");
        }

        // ------------------------------------------------------------------ tope

        [Test]
        public void Budget_MaxBurningNodes()
        {
            CombustionSettings settings = CombustionSettings.CreateDefault();
            settings.MaxBurning = 12;
            settings.BurnRate = 1f;
            CombustionModel model = NewModel(settings);
            FactRecorder<IgnitionStarted> ignitions = _rig.Record<IgnitionStarted>();
            for (int i = 0; i < 30; i++)
            {
                Register(i + 1, new Vector3(i % 6, 0f, i / 6));
            }

            _rig.Bus.Publish(new IgniteRequested(EntityId.None, new Vector3(2.5f, 0f, 2f), 10f, 1f));
            Assert.That(model.BurningCount, Is.EqualTo(12));

            int peak = 0;
            for (int i = 0; i < 60 * 10; i++)
            {
                _rig.Step(1f / 60f);
                peak = Mathf.Max(peak, model.BurningCount);
                Assert.That(model.BurningCount, Is.LessThanOrEqualTo(12));
            }

            Assert.That(peak, Is.EqualTo(12));
            Assert.That(ignitions.Count, Is.EqualTo(30), "los pedidos por encima del tope esperan turno y terminan encendiéndose");
        }

        [Test]
        public void Budget_SpreadStopsWhileFull()
        {
            CombustionSettings settings = CombustionSettings.CreateDefault();
            settings.MaxBurning = 1;
            CombustionModel model = NewModel(settings);
            FactRecorder<FireSpread> spreads = _rig.Record<FireSpread>();
            EntityId a = Register(1, Vector3.zero);
            Register(2, new Vector3(0.5f, 0f, 0f));
            Ignite(a);

            _rig.Run(5f);

            Assert.That(model.IsBurning(a), Is.True);
            Assert.That(spreads.Count, Is.EqualTo(0), "con el tope lleno no contagia");
        }

        // ------------------------------------------------------------------ varios

        [Test]
        public void EntityDespawned_RemovesNode()
        {
            CombustionModel model = NewModel(NoSpread());
            FactRecorder<BurnProgressChanged> progress = _rig.Record<BurnProgressChanged>();
            FactRecorder<BurnedOut> burnedOut = _rig.Record<BurnedOut>();
            EntityId node = Register(1, Vector3.zero);
            Ignite(node);
            _rig.Run(1f);
            int before = progress.Count;

            _rig.Bus.Publish(new EntityDespawned(node));
            _rig.Run(10f);

            Assert.That(model.BurningCount, Is.EqualTo(0));
            Assert.That(progress.Count, Is.EqualTo(before));
            Assert.That(burnedOut.Count, Is.EqualTo(0));
            Assert.That(model.NodeCount, Is.EqualTo(0));
        }

        [Test]
        public void Ec02_SurfacesInsideBurn_FarOnesStayIntact()
        {
            // EC-02: área de fuego de 7 s desde 2,1 s; cajones dentro se encienden; lo que está más allá del radio de
            // contagio queda en 0.
            CombustionModel model = NewModel(CombustionSettings.CreateDefault());
            EntityId inside = Register(1, new Vector3(1f, 0f, 0f));
            EntityId far = Register(2, new Vector3(9f, 0f, 0f));
            _rig.At(2.1f, () => _rig.Bus.Publish(new FireAreaStarted(1, Vector3.zero, 2.5f, 7f)));

            _rig.RunTo(14f);

            Assert.That(model.Burn01Of(inside), Is.GreaterThanOrEqualTo(0.6f));
            Assert.That(model.Burn01Of(far), Is.EqualTo(0f));
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            CombustionModel model = NewModel(default);

            CombustionSettings expected = CombustionSettings.CreateDefault();
            Assert.That(model.Settings.BurnRate, Is.EqualTo(expected.BurnRate));
            Assert.That(model.Settings.ProgressThreshold, Is.EqualTo(0.02f));
            Assert.That(model.Settings.MaxBurning, Is.EqualTo(expected.MaxBurning));
            Assert.That(model.Settings.SpreadRadius, Is.EqualTo(expected.SpreadRadius));
            Assert.That(model.Settings.StepSeconds, Is.EqualTo(expected.StepSeconds));
        }

        [Test]
        public void ZeroFuel_UsesDefaultFuel()
        {
            CombustionModel model = NewModel(NoSpread());
            EntityId node = Register(1, Vector3.zero, fuel: 0f);
            Ignite(node);

            _rig.Run(1f);

            Assert.That(model.Burn01Of(node), Is.EqualTo(0.154f).Within(0.01f));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            CombustionModel model = NewModel(NoSpread());
            int before = _rig.Bus.SubscriptionCount;

            model.Dispose();
            model.Dispose();

            Assert.That(_rig.Bus.SubscriptionCount, Is.EqualTo(before - 5));
        }
    }
}
