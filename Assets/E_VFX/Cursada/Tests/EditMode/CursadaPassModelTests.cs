// VFXFinal · WP-28 · efectos de cursada (U-03)
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Model;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Cursada.Tests
{
    public sealed class CursadaPassModelTests
    {
        [Test]
        public void Mapping_Extremes_MatchCursadaMaterials()
        {
            CursadaPassSettings s = CursadaPassSettings.CreateDefault();
            Assert.AreEqual(1024f, CursadaPassMapping.PixelCount(0f, s));
            Assert.AreEqual(140f, CursadaPassMapping.PixelCount(1f, s));
            Assert.AreEqual(300f, CursadaPassMapping.DitherResolution(0f, s));
            Assert.AreEqual(7f, CursadaPassMapping.DitherResolution(1f, s));
            Assert.AreEqual(0f, CursadaPassMapping.DitherSpread(0f, s));
            Assert.AreEqual(0.08f, CursadaPassMapping.DitherSpread(1f, s), 1e-6f);
        }

        [Test]
        public void Mapping_ClampsAndTreatsNaNAsZero()
        {
            Assert.AreEqual(0f, CursadaPassMapping.Clamp01(float.NaN));
            Assert.AreEqual(0f, CursadaPassMapping.Clamp01(-3f));
            Assert.AreEqual(1f, CursadaPassMapping.Clamp01(7f));
            CursadaPassSettings s = CursadaPassSettings.CreateDefault();
            Assert.AreEqual(140f, CursadaPassMapping.PixelCount(9f, s));
        }

        [Test]
        public void Model_ReachesTargetWithLimitedSpeed()
        {
            var model = new CursadaPassModel(CursadaPassSettings.CreateDefault());
            model.Request(CursadaPass.Dither, true, 0.9f);
            Assert.IsTrue(model.Step(0.1f));
            Assert.AreEqual(0.3f, model.Shown(CursadaPass.Dither), 1e-4f);
            Assert.IsTrue(model.Visible(CursadaPass.Dither));
            Assert.AreEqual(0f, model.Shown(CursadaPass.Pixelate));
            model.Step(5f);
            Assert.AreEqual(0.9f, model.Shown(CursadaPass.Dither), 1e-6f);
            Assert.IsFalse(model.Step(0.1f), "Sin cambios no avisa.");
        }

        [Test]
        public void Model_OffGoesBackToZeroAndHides()
        {
            var model = new CursadaPassModel(CursadaPassSettings.CreateDefault());
            model.Request(CursadaPass.Pixelate, true, 1f);
            model.Step(10f);
            model.Request(CursadaPass.Pixelate, false, 1f);
            model.Step(10f);
            Assert.IsFalse(model.Visible(CursadaPass.Pixelate));
        }

        [Test]
        public void Model_BadDeltaIsIgnored()
        {
            var model = new CursadaPassModel(CursadaPassSettings.CreateDefault());
            model.Request(CursadaPass.Dither, true, 1f);
            Assert.IsFalse(model.Step(float.NaN));
            Assert.IsFalse(model.Step(-1f));
            Assert.AreEqual(0f, model.Shown(CursadaPass.Dither));
        }

        [Test]
        public void Model_ZeroSmoothSpeedJumps()
        {
            CursadaPassSettings s = CursadaPassSettings.CreateDefault();
            s.SmoothSpeed = 0f;
            var model = new CursadaPassModel(s);
            model.Request(CursadaPass.Pixelate, true, 0.5f);
            model.Step(0.001f);
            Assert.AreEqual(0.5f, model.Shown(CursadaPass.Pixelate));
        }
    }
}
