// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>SegmentMapper: escenas de sector y guiones.</summary>
    [Category("Bridge")]
    public sealed class SegmentMapperTests
    {
        [TestCase("SC_Operacion_Cuarteles", LevelTheme.Forest)]
        [TestCase("SC_Operacion_Ruta", LevelTheme.Road)]
        [TestCase("SC_Operacion_Ciudad", LevelTheme.City)]
        [TestCase("SC_Gameplay", LevelTheme.City)]
        [TestCase("SC_Tutorial", LevelTheme.Forest)]
        [TestCase("SC_Nivel3", LevelTheme.Forest)]
        [TestCase("SC_Nivel4", LevelTheme.City)]
        [TestCase("SC_Nivel5", LevelTheme.Forest)]
        [TestCase("SC_Dominio", LevelTheme.Road)]
        public void SectorScenes_MapToTheirSegment(string scene, LevelTheme expected)
        {
            Assert.That(SegmentMapper.TryFromScene(scene, out LevelTheme theme), Is.True);
            Assert.That(theme, Is.EqualTo(expected));
        }

        [TestCase("SC_MainMenu")]
        [TestCase("SC_Loading")]
        [TestCase("")]
        [TestCase(null)]
        public void OtherScenes_HaveNoSegment(string scene)
        {
            Assert.That(SegmentMapper.TryFromScene(scene, out _), Is.False);
        }

        [Test]
        public void PlayableScenes_MapToTheirTrack_SectorsDoNot()
        {
            Assert.That(SegmentMapper.TryTrackForScene("SC_Operacion", out MissionTrack op), Is.True);
            Assert.That(op, Is.EqualTo(MissionTrack.Operation));
            Assert.That(SegmentMapper.TryTrackForScene("SC_Gameplay", out MissionTrack village), Is.True);
            Assert.That(village, Is.EqualTo(MissionTrack.Village));
            Assert.That(SegmentMapper.TryTrackForScene("SC_Tutorial", out MissionTrack tutorial), Is.True);
            Assert.That(tutorial, Is.EqualTo(MissionTrack.Tutorial));
            Assert.That(SegmentMapper.TryTrackForScene("SC_Operacion_Ruta", out _), Is.False);
            Assert.That(SegmentMapper.TryTrackForScene(null, out _), Is.False);
        }

        [TestCase("SC_Nivel3")]
        [TestCase("SC_Nivel4")]
        [TestCase("SC_Nivel5")]
        [TestCase("SC_Dominio")]
        public void CampaignScenes_MapToTheCampaignTrack(string scene)
        {
            Assert.That(SegmentMapper.TryTrackForScene(scene, out MissionTrack track), Is.True);
            Assert.That(track, Is.EqualTo(MissionTrack.Campaign));
        }

        [Test]
        public void OperationPhases_FollowAnnexB()
        {
            Assert.That(SegmentMapper.FromOperationPhase(0), Is.EqualTo(LevelTheme.Forest));
            Assert.That(SegmentMapper.FromOperationPhase(2), Is.EqualTo(LevelTheme.Forest));
            Assert.That(SegmentMapper.FromOperationPhase(3), Is.EqualTo(LevelTheme.Road));
            Assert.That(SegmentMapper.FromOperationPhase(4), Is.EqualTo(LevelTheme.City));
            Assert.That(SegmentMapper.FromOperationPhase(5), Is.EqualTo(LevelTheme.City));

            PhaseMap map = PhaseMap.Operation();
            for (int raw = 0; raw <= 5; raw++)
            {
                Assert.That(map.Resolve(raw).Segment, Is.EqualTo(SegmentMapper.FromOperationPhase(raw)), "fase " + raw);
            }
        }
    }
}
