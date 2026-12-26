// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>LevelSegmentModel: tramos, perfiles de clima, repetidos, saltos, reinicio.</summary>
    [Category("GameModels")]
    public sealed class LevelSegmentModelTests
    {
        private ModelRig _rig;
        private LevelSegmentModel _model;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelRig();
            _model = new LevelSegmentModel(_rig.Bus, _rig.Clock, LevelSegmentSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            _rig.AssertNoErrors();
            _rig.Dispose();
        }

        [Test]
        public void FirstPhase_PublishesTheSegmentWithItselfAsPrevious_AndTheForestWeather()
        {
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest, jumpBack: true);

            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "LevelSegmentChanged", "WeatherChangeRequested", "WindChangeRequested" }));
            LevelSegmentChanged changed = _rig.Facts.Last<LevelSegmentChanged>();
            Assert.That(changed.Previous, Is.EqualTo(LevelTheme.Forest));
            Assert.That(changed.Current, Is.EqualTo(LevelTheme.Forest));
            Assert.That(changed.MissionId, Is.EqualTo(1));
            Assert.That(changed.IsJumpBack, Is.True, "el puente marca la primera fase de la escena");
            WeatherChangeRequested weather = _rig.Facts.Last<WeatherChangeRequested>();
            Assert.That(weather.Theme, Is.EqualTo(LevelTheme.Forest));
            Assert.That(weather.Kind, Is.EqualTo(PrecipitationKind.Rain));
            Assert.That(weather.BlendSeconds, Is.EqualTo(4f));
            Assert.That(_rig.Facts.Last<WindChangeRequested>().Speed, Is.GreaterThan(0f));
        }

        [Test]
        public void HappyPath_ForestRoadCity_WithTheTableProfiles()
        {
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(1, 0, 1, 1, LevelTheme.Forest);
            _rig.Phase(3, 1, 2, 3, LevelTheme.Road);
            _rig.Phase(4, 3, 3, 4, LevelTheme.City);
            _rig.Phase(6, 4, 3, -1, LevelTheme.City, PhaseOutcome.Victory);

            var segments = _rig.Facts.Of<LevelSegmentChanged>().ConvertAll(s => s.Current);
            Assert.That(segments, Is.EqualTo(new[] { LevelTheme.Forest, LevelTheme.Road, LevelTheme.City }));
            Assert.That(_rig.Facts.Of<LevelSegmentChanged>()[1].Previous, Is.EqualTo(LevelTheme.Forest));
            var weathers = _rig.Facts.Of<WeatherChangeRequested>().ConvertAll(w => w.Kind);
            Assert.That(weathers, Is.EqualTo(new[] { PrecipitationKind.Rain, PrecipitationKind.None, PrecipitationKind.Ash }));
            Assert.That(_rig.Facts.Of<WindChangeRequested>()[1].Speed, Is.EqualTo(0f), "Ruta: viento apagado");
            Assert.That(_model.Segment, Is.EqualTo(LevelTheme.City));
        }

        [Test]
        public void RepeatedPhase_OrSameSegment_PublishesNothing()
        {
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest);
            _rig.Facts.Clear();
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest);
            _rig.Phase(1, 0, 1, 1, LevelTheme.Forest);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }

        [Test]
        public void JumpBack_IsCarriedToTheFact()
        {
            _rig.Phase(4, -1, 3, 4, LevelTheme.City);
            _rig.Phase(1, 4, 1, 1, LevelTheme.Forest, jumpBack: true);

            Assert.That(_rig.Facts.Last<LevelSegmentChanged>().IsJumpBack, Is.True);
            Assert.That(_rig.Facts.Last<LevelSegmentChanged>().Previous, Is.EqualTo(LevelTheme.City));
        }

        [Test]
        public void HardResync_ReassertsWeather_EvenWithoutAChange_AndMarksTheNextChangeAsJumpBack()
        {
            _rig.Phase(1, -1, 1, 1, LevelTheme.Forest);
            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Facts.Clear();

            _rig.Phase(1, -1, 1, 1, LevelTheme.Forest);
            Assert.That(_rig.Facts.Names, Is.EqualTo(new[] { "WeatherChangeRequested", "WindChangeRequested" }));

            _rig.Resync(ResyncReason.PhaseJump);
            _rig.Facts.Clear();
            _rig.Phase(4, 1, 3, 4, LevelTheme.City);
            Assert.That(_rig.Facts.Last<LevelSegmentChanged>().IsJumpBack, Is.True);
        }

        [Test]
        public void SectorLoaded_ChangesNothing_AndTheAdoptWindowExpires()
        {
            _rig.Phase(1, -1, 1, 1, LevelTheme.Forest);
            _rig.Resync(ResyncReason.SectorLoaded);
            _rig.Facts.Clear();
            _rig.Phase(2, 1, 1, 2, LevelTheme.Forest);
            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));

            _rig.Resync(ResyncReason.SaveRestored);
            _rig.Run(3f, 0.5f);
            _rig.Phase(3, 2, 2, 3, LevelTheme.Road);
            Assert.That(_rig.Facts.Last<LevelSegmentChanged>().IsJumpBack, Is.False);
        }

        [Test]
        public void Settings_AreSanitized()
        {
            LevelSegmentSettings settings = LevelSegmentSettings.CreateDefault();
            settings.BlendSeconds = float.NaN;
            settings.City = new SegmentProfile(PrecipitationKind.Ash, 3f, Vector3.zero, -2f, float.NaN);
            LevelSegmentSettings resolved = settings.Resolved();

            Assert.That(resolved.BlendSeconds, Is.EqualTo(LevelSegmentSettings.DefaultBlendSecondsValue));
            Assert.That(resolved.City.Intensity01, Is.EqualTo(1f));
            Assert.That(resolved.City.WindSpeed, Is.EqualTo(0f));
            Assert.That(resolved.City.Gustiness01, Is.EqualTo(0f));
            Assert.That(resolved.City.WindDirection, Is.EqualTo(Vector3.right));
            Assert.That(resolved.ProfileOf(LevelTheme.Road).Precipitation, Is.EqualTo(PrecipitationKind.None));
        }

        [Test]
        public void Dispose_Unsubscribes()
        {
            _model.Dispose();
            _rig.Phase(0, -1, 1, 0, LevelTheme.Forest);

            Assert.That(_rig.Facts.Messages.Count, Is.EqualTo(0));
        }
    }
}
