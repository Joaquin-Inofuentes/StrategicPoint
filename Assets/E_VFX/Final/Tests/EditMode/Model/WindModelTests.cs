// VFXFinal · WP-13B · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>WindModel: mezcla suave, ráfaga por paseo aleatorio suavizado, a lo sumo 4 publicaciones por segundo.</summary>
    [Category("Model")]
    public sealed class WindModelTests
    {
        private ModelTestRig _rig;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig(7);
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private WindModel NewModel(WindSettings settings)
        {
            return _rig.Own(new WindModel(_rig.Bus, _rig.Clock, _rig.Random, settings));
        }

        [Test]
        public void Blend_ApproachesRequestSmoothly_AndMonotonically()
        {
            WindModel model = NewModel(WindSettings.CreateDefault());
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 10f, 0f));

            float previous = -1f;
            float atQuarter = 0f;
            for (int i = 0; i < 600; i++)
            {
                _rig.Step(1f / 60f);
                Assert.That(model.Speed, Is.GreaterThanOrEqualTo(previous - 1e-5f), "la velocidad no retrocede sin ráfaga");
                previous = model.Speed;
                if (i == 14)
                {
                    atQuarter = model.Speed;
                }
            }

            Assert.That(atQuarter, Is.GreaterThan(0.5f).And.LessThan(5f), "a 0,25 s todavía está mezclando (sin saltos)");
            Assert.That(model.Speed, Is.EqualTo(10f).Within(0.05f), "a los 10 s llegó al pedido");
        }

        [Test]
        public void Blend_RotatesDirectionWithoutJumps()
        {
            WindModel model = NewModel(WindSettings.CreateDefault());
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 3f, 0f));
            _rig.Run(8f);
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(0f, 0f, 1f), 3f, 0f));

            Vector3 previous = model.Direction;
            for (int i = 0; i < 600; i++)
            {
                _rig.Step(1f / 60f);
                Assert.That(Vector3.Dot(previous, model.Direction), Is.GreaterThan(0.99f), "ningún cuadro gira más de ~8 grados");
                Assert.That(model.Direction.magnitude, Is.EqualTo(1f).Within(1e-4f));
                previous = model.Direction;
            }

            Assert.That(Vector3.Dot(model.Direction, new Vector3(0f, 0f, 1f)), Is.GreaterThan(0.999f));
        }

        [Test]
        public void Publish_AtMostFourTimesPerSecond()
        {
            NewModel(WindSettings.CreateDefault());
            FactRecorder<WindChanged> wind = _rig.Record<WindChanged>();
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 1f), 8f, 1f));

            _rig.Run(10f, 1f / 120f);

            Assert.That(wind.Count, Is.GreaterThan(10), "con ráfagas publica seguido");
            Assert.That(wind.Count, Is.LessThanOrEqualTo(41));
            for (int i = 1; i < wind.Times.Count; i++)
            {
                Assert.That(wind.Times[i] - wind.Times[i - 1], Is.GreaterThanOrEqualTo(0.25f - 1e-3f),
                    "dos publicaciones separadas por menos de 0,25 s");
            }
        }

        [Test]
        public void Publish_StopsWhenSteady()
        {
            NewModel(WindSettings.CreateDefault());
            FactRecorder<WindChanged> wind = _rig.Record<WindChanged>();
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 3f, 0f));
            _rig.Run(20f);
            int settled = wind.Count;

            _rig.Run(5f);

            Assert.That(settled, Is.GreaterThanOrEqualTo(1));
            Assert.That(wind.Count, Is.EqualTo(settled), "sin ráfaga y ya mezclado no vuelve a publicar");
            Assert.That(wind.Last.Speed, Is.EqualTo(3f).Within(0.02f));
            Assert.That(wind.Last.Gust01, Is.EqualTo(0f));
        }

        [Test]
        public void Gust_IsBoundedSmoothRandomWalk_ScaledByGustiness()
        {
            WindModel model = NewModel(WindSettings.CreateDefault());
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 5f, 1f));
            _rig.Run(5f);

            float min = 1f;
            float max = 0f;
            float previous = model.Gust01;
            for (int i = 0; i < 1200; i++)
            {
                _rig.Step(1f / 60f);
                float gust = model.Gust01;
                Assert.That(gust, Is.InRange(0f, 1f));
                Assert.That(Mathf.Abs(gust - previous), Is.LessThan(0.05f), "suavizada: sin saltos entre cuadros");
                previous = gust;
                min = Mathf.Min(min, gust);
                max = Mathf.Max(max, gust);
            }

            Assert.That(max - min, Is.GreaterThan(0.1f), "la ráfaga varía (paseo aleatorio)");
            Assert.That(model.Speed, Is.GreaterThanOrEqualTo(5f * 0.99f), "la ráfaga sólo suma velocidad");
        }

        [Test]
        public void Gust_ZeroGustinessGivesZeroGust()
        {
            WindModel model = NewModel(WindSettings.CreateDefault());
            _rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 5f, 0f));
            _rig.Run(3f);

            Assert.That(model.Gust01, Is.EqualTo(0f));
        }

        [Test]
        public void DeterministicBySeed()
        {
            List<WindChanged> a = RunGusty(11);
            List<WindChanged> b = RunGusty(11);
            List<WindChanged> c = RunGusty(12);

            Assert.That(a.Count, Is.EqualTo(b.Count));
            for (int i = 0; i < a.Count; i++)
            {
                Assert.That(a[i].Speed, Is.EqualTo(b[i].Speed));
                Assert.That(a[i].Gust01, Is.EqualTo(b[i].Gust01));
            }

            bool differs = a.Count != c.Count;
            for (int i = 0; !differs && i < a.Count; i++)
            {
                differs = a[i].Gust01 != c[i].Gust01;
            }

            Assert.That(differs, Is.True, "otra semilla da otras ráfagas");
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            WindModel model = NewModel(default);

            WindSettings expected = WindSettings.CreateDefault();
            Assert.That(model.Settings.BlendSeconds, Is.EqualTo(expected.BlendSeconds));
            Assert.That(model.Settings.MaxPublishesPerSecond, Is.EqualTo(4f));
            Assert.That(model.Settings.GustSmoothSeconds, Is.EqualTo(expected.GustSmoothSeconds));
            Assert.That(model.Direction, Is.EqualTo(new Vector3(1f, 0f, 0f)));
        }

        [Test]
        public void MaxPublishes_IsCappedAtFour()
        {
            WindSettings settings = WindSettings.CreateDefault();
            settings.MaxPublishesPerSecond = 30f;

            WindModel model = NewModel(settings);

            Assert.That(model.Settings.MaxPublishesPerSecond, Is.EqualTo(4f));
        }

        [Test]
        public void FirstTick_PublishesInitialState()
        {
            NewModel(WindSettings.CreateDefault());
            FactRecorder<WindChanged> wind = _rig.Record<WindChanged>();

            _rig.Step(1f / 60f);

            Assert.That(wind.Count, Is.EqualTo(1));
            Assert.That(wind.First.Speed, Is.EqualTo(0f));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            WindModel model = NewModel(WindSettings.CreateDefault());
            int before = _rig.Bus.SubscriptionCount;

            model.Dispose();
            model.Dispose();

            Assert.That(_rig.Bus.SubscriptionCount, Is.EqualTo(before - 1));
        }

        private static List<WindChanged> RunGusty(int seed)
        {
            using var rig = new ModelTestRig(seed);
            rig.Own(new WindModel(rig.Bus, rig.Clock, rig.Random, WindSettings.CreateDefault()));
            FactRecorder<WindChanged> wind = rig.Record<WindChanged>();
            rig.Bus.Publish(new WindChangeRequested(new Vector3(1f, 0f, 0f), 6f, 1f));
            rig.Run(6f);
            return new List<WindChanged>(wind.Items);
        }
    }
}
