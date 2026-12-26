// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Las cuentas de ImageProbe sobre arreglos de píxeles (sin Unity: corren también en VfxTestRunner) y CueSpy.
    /// Las versiones sobre Texture2D sólo leen los píxeles y llaman a éstas.
    /// </summary>
    [Category("Pure")]
    public sealed class ImageProbeTests
    {
        private static readonly Color32 Black = new Color32(0, 0, 0, 255);
        private static readonly Color32 White = new Color32(255, 255, 255, 255);
        private static readonly Color32 Magenta = new Color32(255, 0, 255, 255);

        private static Color32[] Filled(int count, Color32 color)
        {
            var pixels = new Color32[count];
            for (int i = 0; i < count; i++)
            {
                pixels[i] = color;
            }

            return pixels;
        }

        [Test]
        public void ChangedFraction_CountsPixelsAboveThreshold()
        {
            Color32[] a = Filled(16, Black);
            Color32[] b = Filled(16, Black);
            b[0] = White;
            b[1] = new Color32(11, 0, 0, 255);   // 11/255 = 0,043 > 0,04
            b[2] = new Color32(10, 0, 0, 255);   // 10/255 = 0,039: no cuenta

            float changed = ImageProbe.ChangedFraction(a, b, 4, 4, new RectInt(0, 0, 4, 4), 0.04f);

            Assert.That(changed, Is.EqualTo(2f / 16f).Within(1e-6f));
        }

        [Test]
        public void ChangedFraction_RespectsAndClipsTheRegion()
        {
            Color32[] a = Filled(16, Black);
            Color32[] b = Filled(16, Black);
            b[3 * 4 + 3] = White;   // (3, 3)

            Assert.That(ImageProbe.ChangedFraction(a, b, 4, 4, new RectInt(0, 0, 2, 2), 0.04f), Is.EqualTo(0f));
            Assert.That(ImageProbe.ChangedFraction(a, b, 4, 4, new RectInt(2, 2, 10, 10), 0.04f), Is.EqualTo(0.25f).Within(1e-6f), "recorta a 2x2");
            Assert.That(ImageProbe.ChangedFraction(a, b, 4, 4, new RectInt(10, 10, 2, 2), 0.04f), Is.EqualTo(0f), "región fuera: 0");
        }

        [Test]
        public void MeanLuminance_UsesRec709Weights()
        {
            Color32[] pixels = { new Color32(255, 0, 0, 255), new Color32(0, 255, 0, 255), new Color32(0, 0, 255, 255), White };

            Assert.That(ImageProbe.MeanLuminance(pixels, 4, 1, new RectInt(0, 0, 1, 1)), Is.EqualTo(0.2126f).Within(1e-4f));
            Assert.That(ImageProbe.MeanLuminance(pixels, 4, 1, new RectInt(1, 0, 1, 1)), Is.EqualTo(0.7152f).Within(1e-4f));
            Assert.That(ImageProbe.MeanLuminance(pixels, 4, 1, new RectInt(0, 0, 4, 1)), Is.EqualTo(0.5f).Within(1e-4f));
        }

        [Test]
        public void FractionWhere_AndCentroid()
        {
            Color32[] pixels = Filled(16, Black);
            pixels[1 * 4 + 1] = White;   // (1, 1)
            pixels[1 * 4 + 3] = White;   // (3, 1)

            Assert.That(ImageProbe.FractionWhere(pixels, 4, 4, new RectInt(0, 0, 4, 4), c => c.r > 0.5f), Is.EqualTo(2f / 16f).Within(1e-6f));
            Assert.That(ImageProbe.Centroid(pixels, 4, 4, c => c.r > 0.5f), Is.EqualTo(new Vector2(2f, 1f)));
            Assert.That(ImageProbe.Centroid(pixels, 4, 4, c => c.g > 2f), Is.EqualTo(new Vector2(-1f, -1f)));
        }

        [Test]
        public void IsUniform_DetectsFlatImages()
        {
            Color32[] flat = Filled(64, new Color32(30, 30, 30, 255));
            Color32[] noisy = Filled(64, new Color32(30, 30, 30, 255));
            noisy[5] = White;

            Assert.That(ImageProbe.IsUniform(flat, 0.01f), Is.True);
            Assert.That(ImageProbe.IsUniform(noisy, 0.01f), Is.False);
        }

        [Test]
        public void MagentaFraction_CountsBrokenShaderPixels()
        {
            Color32[] pixels = Filled(8, Black);
            pixels[0] = Magenta;
            pixels[1] = Magenta;

            Assert.That(ImageProbe.MagentaFraction(pixels), Is.EqualTo(0.25f).Within(1e-6f));
        }

        [Test]
        public void WrongSize_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => ImageProbe.MeanLuminance(new Color32[3], 2, 2, new RectInt(0, 0, 2, 2)));
        }

        [Test]
        public void CueSpy_RecordsTypesInOrder_AndStopsAfterDispose()
        {
            var log = new ListLog();
            var bus = new CueBus(log);
            var spy = new CueSpy(bus);

            var wind = new WindCue(Vector3.right, 1f, 0f);
            var reset = new ResetCue();
            bus.Publish(in wind);
            bus.Publish(in reset);
            bus.Publish(in wind);

            Assert.That(spy.Published, Is.EqualTo(new[] { typeof(WindCue), typeof(ResetCue), typeof(WindCue) }));
            Assert.That(spy.Count<WindCue>(), Is.EqualTo(2));
            Assert.That(spy.Count<SoundCue>(), Is.EqualTo(0));

            spy.Clear();
            spy.Dispose();
            bus.Publish(in wind);
            Assert.That(spy.Published.Count, Is.EqualTo(0));
        }
    }
}
