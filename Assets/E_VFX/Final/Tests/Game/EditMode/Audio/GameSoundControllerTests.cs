// VFXFinal · WP-15 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Controller;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Ambiente por tramo (<see cref="GameSoundController"/>): arranca, cambia y corta bucles por clave.</summary>
    [Category("Audio")]
    public sealed class GameSoundControllerTests
    {
        private DomainBus _domain;
        private CueBus _cues;
        private List<SoundLoopCue> _loops;
        private GameSoundController _controller;

        [SetUp]
        public void SetUp()
        {
            _domain = new DomainBus(new ListLog());
            _cues = new CueBus(new ListLog());
            _loops = new List<SoundLoopCue>();
            _cues.Subscribe((in SoundLoopCue cue) => _loops.Add(cue));
            _controller = new GameSoundController(_domain, _cues, new ManualClock(), new ListLog(), GameSoundSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        private void Segment(LevelTheme from, LevelTheme to)
        {
            var fact = new LevelSegmentChanged(from, to, 1, false);
            _domain.Publish(in fact);
        }

        [Test]
        public void FirstSegment_StartsItsAmbience()
        {
            Segment(LevelTheme.Forest, LevelTheme.Forest);

            Assert.That(_loops.Count, Is.EqualTo(1));
            Assert.That(_loops[0].Id, Is.EqualTo(SoundId.WindLoop));
            Assert.That(_loops[0].On, Is.True);
            Assert.That(_loops[0].Key, Is.EqualTo(GameSoundController.KeyOf(SoundId.WindLoop)));
        }

        [Test]
        public void ForestToRoad_KeepsTheSameWindWithoutRestartingIt_ButUpdatesVolume()
        {
            Segment(LevelTheme.Forest, LevelTheme.Forest);
            _loops.Clear();

            Segment(LevelTheme.Forest, LevelTheme.Road);

            Assert.That(_loops.Count, Is.EqualTo(1), "mismo bucle, otro volumen: una actualización, ningún corte");
            Assert.That(_loops[0].On, Is.True);
            Assert.That(_loops[0].Volume01, Is.EqualTo(0.7f).Within(1e-5f));
        }

        [Test]
        public void RoadToCity_StopsWindAndStartsAsh()
        {
            Segment(LevelTheme.Forest, LevelTheme.Road);
            _loops.Clear();

            Segment(LevelTheme.Road, LevelTheme.City);

            Assert.That(_loops.Count, Is.EqualTo(2));
            Assert.That(_loops[0].Id, Is.EqualTo(SoundId.WindLoop));
            Assert.That(_loops[0].On, Is.False);
            Assert.That(_loops[1].Id, Is.EqualTo(SoundId.AshWind));
            Assert.That(_loops[1].On, Is.True);
        }

        [Test]
        public void SameSegmentTwice_PublishesNothingNew()
        {
            Segment(LevelTheme.Forest, LevelTheme.City);
            _loops.Clear();

            Segment(LevelTheme.City, LevelTheme.City);

            Assert.That(_loops, Is.Empty);
        }

        [Test]
        public void Dispose_StopsWhatIsPlaying()
        {
            Segment(LevelTheme.Forest, LevelTheme.City);
            _loops.Clear();

            _controller.Dispose();

            Assert.That(_loops.Count, Is.EqualTo(1));
            Assert.That(_loops[0].On, Is.False);
            Assert.That(_loops[0].Id, Is.EqualTo(SoundId.AshWind));
        }

        [Test]
        public void EmptySettings_PlayNothing()
        {
            _controller.Dispose();
            _controller = new GameSoundController(_domain, _cues, new ManualClock(), new ListLog(), default(GameSoundSettings));
            _loops.Clear();

            Segment(LevelTheme.Forest, LevelTheme.City);

            Assert.That(_loops, Is.Empty);
        }
    }
}
