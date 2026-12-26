// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Model.Mirror;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>Perfiles de tramo (anexo B SP, 2): clima igual al modelo de WP-11 y lo propio de cada tramo.</summary>
    [Category("WP25")]
    public sealed class TramoProfilesTests
    {
        [Test]
        public void WeatherAndWind_MatchTheSegmentModelDefaults()
        {
            LevelSegmentSettings defaults = LevelSegmentSettings.CreateDefault();
            AssertSame(TramoProfiles.Bosque, defaults.Forest);
            AssertSame(TramoProfiles.Ruta, defaults.Road);
            AssertSame(TramoProfiles.Ciudad, defaults.City);
            Assert.That(TramoProfiles.Bosque.BlendSeconds, Is.EqualTo(defaults.BlendSeconds));
        }

        [Test]
        public void Ruta_HasNoRainFogFoliageWindNorSpreadingFire()
        {
            TramoProfile ruta = TramoProfiles.Ruta;
            Assert.That(ruta.Precipitation, Is.EqualTo(PrecipitationKind.None));
            Assert.That(ruta.Fog, Is.False);
            Assert.That(ruta.FoliageWind, Is.False);
            Assert.That(ruta.FireSpread, Is.False);
            Assert.That(ruta.ParticleBudget01, Is.EqualTo(0.6f).Within(1e-6f));
            Assert.That(OutlineCategoryMask.Allows(ruta.OutlineCategories, OutlineCategory.Enemy), Is.True, "vehículos enemigos");
            Assert.That(OutlineCategoryMask.Allows(ruta.OutlineCategories, OutlineCategory.Objective), Is.False);
        }

        [Test]
        public void FoliageWind_OnlyInBosque()
        {
            Assert.That(TramoProfiles.Bosque.FoliageWind, Is.True);
            Assert.That(TramoProfiles.Ciudad.FoliageWind, Is.False);
            Assert.That(TramoProfiles.Aldea.FoliageWind, Is.False);
            Assert.That(TramoProfiles.Tutorial.FoliageWind, Is.False);
            Assert.That(TramoProfiles.Bosque.FireSpread, Is.True);
            Assert.That(TramoProfiles.Ciudad.Precipitation, Is.EqualTo(PrecipitationKind.Ash));
        }

        [Test]
        public void SixProfiles_ByName_AndBySegment()
        {
            Assert.That(TramoProfiles.All.Count, Is.EqualTo(6));
            foreach (string name in new[] { "Bosque", "Ruta", "Ciudad", "Aldea", "Tutorial", "Showcase" })
            {
                Assert.That(TramoProfiles.TryFind(name, out TramoProfile profile), Is.True, name);
                Assert.That(profile.Name, Is.EqualTo(name));
            }

            Assert.That(TramoProfiles.ForSegment(SegmentMask.Ruta).Name, Is.EqualTo("Ruta"));
            Assert.That(TramoProfiles.ForSegment(SegmentMask.None).Name, Is.EqualTo("Bosque"));
            Assert.That(TramoProfiles.ForScene(SceneKind.Gameplay).Name, Is.EqualTo("Aldea"));
            Assert.That(SegmentMasks.FromTheme(LevelTheme.Road), Is.EqualTo(SegmentMask.Ruta));
            Assert.That(SegmentMasks.FromSectorScene("SC_Operacion_Cuarteles"), Is.EqualTo(SegmentMask.Bosque));
        }

        private static void AssertSame(in TramoProfile profile, SegmentProfile model)
        {
            Assert.That(profile.Precipitation, Is.EqualTo(model.Precipitation), profile.Name);
            Assert.That(profile.Precipitation01, Is.EqualTo(model.Intensity01).Within(1e-6f), profile.Name);
            Assert.That(profile.WindSpeed, Is.EqualTo(model.WindSpeed).Within(1e-6f), profile.Name);
            Assert.That(profile.Gustiness01, Is.EqualTo(model.Gustiness01).Within(1e-6f), profile.Name);
            Assert.That(Vector3.Distance(profile.WindDirection, model.WindDirection), Is.LessThan(1e-5f), profile.Name);
        }
    }
}
