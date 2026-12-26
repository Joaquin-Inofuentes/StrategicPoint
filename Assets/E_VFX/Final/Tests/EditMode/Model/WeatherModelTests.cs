// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>WeatherModel: mezcla en BlendSeconds; la humedad integra la lluvia y se seca sola.</summary>
    [Category("Model")]
    public sealed class WeatherModelTests
    {
        private ModelTestRig _rig;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig();
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
        }

        private WeatherModel NewModel(WeatherSettings settings)
        {
            return _rig.Own(new WeatherModel(_rig.Bus, _rig.Clock, settings));
        }

        [Test]
        public void Blend_SameKind_IsLinearOverBlendSeconds()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 0.4f, 0f));
            _rig.Step(1f / 60f);
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 2f));

            _rig.Run(1f);
            Assert.That(model.Intensity01, Is.EqualTo(0.7f).Within(0.02f), "a mitad de la mezcla, a mitad de camino");

            _rig.Run(1f);
            Assert.That(model.Intensity01, Is.EqualTo(1f), "al cumplirse BlendSeconds llega exacto");
            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.Rain));
        }

        [Test]
        public void Blend_ZeroSeconds_IsImmediate()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());

            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, 0.8f, 0f));

            Assert.That(model.Theme, Is.EqualTo(LevelTheme.City));
            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.Ash));
            Assert.That(model.Intensity01, Is.EqualTo(0.8f));
        }

        [Test]
        public void Blend_KindChange_FadesOutThenIn_SwitchingAtMidpoint()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            FactRecorder<WeatherChanged> weather = _rig.Record<WeatherChanged>();
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 0f));
            _rig.Step(1f / 60f);
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, 0.8f, 2f));

            _rig.Run(0.5f);
            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.Rain));
            Assert.That(model.Theme, Is.EqualTo(LevelTheme.Forest));
            Assert.That(model.Intensity01, Is.EqualTo(0.5f).Within(0.03f));

            _rig.Run(1f);
            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.Ash));
            Assert.That(model.Theme, Is.EqualTo(LevelTheme.City));
            Assert.That(model.Intensity01, Is.EqualTo(0.4f).Within(0.03f));

            _rig.Run(1f);
            Assert.That(model.Intensity01, Is.EqualTo(0.8f));

            for (int i = 1; i < weather.Count; i++)
            {
                if (weather.Items[i].Kind != weather.Items[i - 1].Kind)
                {
                    Assert.That(weather.Items[i].Intensity01, Is.LessThan(0.05f), "el tipo cambia con la intensidad cerca de 0");
                }
            }
        }

        [Test]
        public void Blend_FromNone_RisesDirectlyWithNewKind()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 2f));

            _rig.Run(0.5f);

            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.Rain));
            Assert.That(model.Intensity01, Is.EqualTo(0.25f).Within(0.02f));
        }

        [Test]
        public void Wetness_IntegratesRain()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 0f));

            float previous = 0f;
            for (int i = 0; i < 60; i++)
            {
                _rig.Step(1f / 60f);
                Assert.That(model.Wetness01, Is.GreaterThan(previous));
                previous = model.Wetness01;
            }

            Assert.That(model.Wetness01, Is.EqualTo(0.35f).Within(0.01f), "1 s de lluvia 1 moja WetRatePerSecond");

            _rig.Run(5f);
            Assert.That(model.Wetness01, Is.EqualTo(1f), "se satura en 1");
        }

        [Test]
        public void Wetness_DriesByItself()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 0f));
            _rig.Run(4f);
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.None, 0f, 0f));

            _rig.Run(5f);
            Assert.That(model.Wetness01, Is.EqualTo(0.6f).Within(0.02f), "se seca a DryRatePerSecond");

            _rig.Run(10f);
            Assert.That(model.Wetness01, Is.EqualTo(0f));
        }

        [Test]
        public void Wetness_AshDoesNotWet()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, 1f, 0f));

            _rig.Run(5f);

            Assert.That(model.Wetness01, Is.EqualTo(0f));
        }

        [Test]
        public void Publish_OnFirstTick_AndOnlyOnChange()
        {
            NewModel(WeatherSettings.CreateDefault());
            FactRecorder<WeatherChanged> weather = _rig.Record<WeatherChanged>();

            _rig.Run(3f);

            Assert.That(weather.Count, Is.EqualTo(1), "en seco y quieto sólo publica el estado inicial");
            Assert.That(weather.First.Kind, Is.EqualTo(PrecipitationKind.None));
            Assert.That(weather.First.Theme, Is.EqualTo(LevelTheme.Forest));
        }

        [Test]
        public void Publish_ChangesOfAtLeastEpsilon_AndExactFinalValue()
        {
            NewModel(WeatherSettings.CreateDefault());
            FactRecorder<WeatherChanged> weather = _rig.Record<WeatherChanged>();
            _rig.Step(1f / 60f);
            _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, 0.8f, 2f));

            _rig.Run(3f);

            Assert.That(weather.Last.Intensity01, Is.EqualTo(0.8f));
            Assert.That(weather.Count, Is.LessThanOrEqualTo(2 + 80 + 1), "no publica cada cuadro");
            for (int i = 1; i < weather.Count - 1; i++)
            {
                WeatherChanged now = weather.Items[i];
                WeatherChanged before = weather.Items[i - 1];
                if (now.Theme != before.Theme || now.Kind != before.Kind)
                {
                    continue;   // los cambios discretos se publican siempre
                }

                float delta = System.Math.Abs(now.Intensity01 - before.Intensity01);
                Assert.That(delta, Is.GreaterThanOrEqualTo(0.01f - 1e-5f));
            }
        }

        [Test]
        public void ShOp02Loop_WetBeforeAsh_AshAtTheEnd()
        {
            // Estación SH-OP-02 (10 s): 1,5 lluvia (Forest, Rain, 1, 2 s); 6,0 ceniza (City, Ash, 0,8, 2 s).
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            _rig.At(1.5f, () => _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, 1f, 2f)));
            _rig.At(6.0f, () => _rig.Bus.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, 0.8f, 2f)));

            _rig.RunTo(1.4f);
            Assert.That(model.Wetness01, Is.EqualTo(0f), "0 seco");

            _rig.RunTo(6f);
            Assert.That(model.Wetness01, Is.GreaterThanOrEqualTo(0.9f), "humedad casi plena antes de la ceniza");

            _rig.RunTo(9.9f);
            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.Ash));
            Assert.That(model.Theme, Is.EqualTo(LevelTheme.City));
            Assert.That(model.Intensity01, Is.EqualTo(0.8f));
            Assert.That(model.Wetness01, Is.LessThan(0.9f), "con ceniza se va secando");
        }

        [Test]
        public void ZeroSettings_UseDefaults()
        {
            WeatherModel model = NewModel(default);

            WeatherSettings expected = WeatherSettings.CreateDefault();
            Assert.That(model.Settings.WetRatePerSecond, Is.EqualTo(expected.WetRatePerSecond));
            Assert.That(model.Settings.DryRatePerSecond, Is.EqualTo(expected.DryRatePerSecond));
            Assert.That(model.Settings.ChangeEpsilon, Is.EqualTo(expected.ChangeEpsilon));
            Assert.That(model.Kind, Is.EqualTo(PrecipitationKind.None));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            WeatherModel model = NewModel(WeatherSettings.CreateDefault());
            int before = _rig.Bus.SubscriptionCount;

            model.Dispose();
            model.Dispose();

            Assert.That(_rig.Bus.SubscriptionCount, Is.EqualTo(before - 1));
        }
    }
}
