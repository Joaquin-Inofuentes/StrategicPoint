// VFXFinal · WP-14 · contrato v2-SP
using System.Text;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Formato del archivo: ida y vuelta, lectura tolerante y rechazo de lo que no es JSON.</summary>
    [Category("Settings")]
    public sealed class SettingsJsonTests
    {
        private static SettingsData Customized()
        {
            SettingsData d = SettingsDefaults.Create();
            d.integrationEnabled = false;
            d.quality = QualityProfile.Medium;
            d.renderScale = 0.85f;
            d.masterVolume = 0.35f;
            d.unlockedMask = 0b101001;
            d.effects[4].enabled = false;
            d.effects[4].intensity = 0.2f;
            d.effects[38].intensity = 1.5f;
            d.outline.enabled = false;
            d.outline.width = 3.25f;
            d.outline.throughWalls = false;
            d.outline.maxDistance = 0f;
            d.outline.palette = OutlinePalette.BlueYellowSafe;
            d.outline.categories[4].useCustomColor = true;
            d.outline.categories[4].color = new Color(0.1f, 0.2f, 0.3f, 0.4f);
            d.outline.categories[1].visible = false;
            d.performance.particleBudget = 0.6f;
            d.performance.maxDecals = 77;
            d.performance.precipitationDensity = 0.1f;
            d.performance.outlineBudget = 3;
            d.accessibility.reduceFlashes = true;
            d.accessibility.shakeScale = 0.25f;
            return d;
        }

        [Test]
        public void RoundTrip_PreservesEverything()
        {
            SettingsData original = Customized();

            string text = SettingsJson.Write(original);
            bool ok = SettingsJson.TryRead(text, out SettingsData back, out int ignored, out string error);

            Assert.That(ok, Is.True, error);
            Assert.That(ignored, Is.EqualTo(0));
            Assert.That(SettingsJson.Write(back), Is.EqualTo(text), "escribir lo leído da el mismo texto");
            Assert.That(back.quality, Is.EqualTo(QualityProfile.Medium));
            Assert.That(back.effects[4].enabled, Is.False);
            Assert.That(back.effects[4].intensity, Is.EqualTo(0.2f));
            Assert.That(back.effects[38].intensity, Is.EqualTo(1.5f));
            Assert.That(back.outline.categories[4].color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f, 0.4f)));
            Assert.That(back.outline.categories[4].category, Is.EqualTo(OutlineCategory.Enemy));
            Assert.That(back.unlockedMask, Is.EqualTo(0b101001));
            Assert.That(back.accessibility.reduceFlashes, Is.True);
            Assert.That(back.performance.maxDecals, Is.EqualTo(77));
            Assert.That(SettingsValidator.Sanitize(back), Is.EqualTo(0));
        }

        [Test]
        public void Write_IsInvariantCultureText_WithEnumNames()
        {
            string text = SettingsJson.Write(Customized());

            Assert.That(text, Does.Contain("\"quality\": \"Medium\""));
            Assert.That(text, Does.Contain("\"palette\": \"BlueYellowSafe\""));
            Assert.That(text, Does.Contain("\"width\": 3.25"));
            Assert.That(text, Does.Not.Contain("3,25"));
            Assert.That(text, Does.Contain("\"code\": \"SH-OP-01\""));
        }

        [Test]
        public void Write_NeverEmitsNaNOrInfinity()
        {
            SettingsData d = SettingsDefaults.Create();
            d.renderScale = float.NaN;
            d.effects[0].intensity = float.PositiveInfinity;

            string text = SettingsJson.Write(d);

            Assert.That(text, Does.Not.Contain("NaN"));
            Assert.That(text, Does.Not.Contain("Infinity"));
            Assert.That(SettingsJson.TryRead(text, out _, out _, out _), Is.True);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("{")]
        [TestCase("{\"version\": 1")]
        [TestCase("{\"version\": 1,}")]
        [TestCase("{\"version\": NaN}")]
        [TestCase("[]")]
        [TestCase("null")]
        [TestCase("42")]
        [TestCase("\"texto\"")]
        [TestCase("{} basura")]
        [TestCase("{'version': 1}")]
        [TestCase("{\"a\": 01x}")]
        [TestCase("{\"a\": \"sin cerrar}")]
        [TestCase("{\"a\": \"\\q\"}")]
        [TestCase("\0\0\0\0\u0001\u0002 binario")]
        public void TryRead_RejectsWhatIsNotAJsonObject(string text)
        {
            Assert.That(SettingsJson.TryRead(text, out SettingsData data, out _, out string error), Is.False);
            Assert.That(data, Is.Null);
            Assert.That(error, Is.Not.Empty);
        }

        [Test]
        public void TryRead_TruncatedRealFile_Fails()
        {
            string text = SettingsJson.Write(Customized());
            for (int cut = 1; cut < text.Length - 3; cut += 97)
            {
                Assert.That(SettingsJson.TryRead(text.Substring(0, cut), out _, out _, out _), Is.False, "corte en " + cut);
            }
        }

        [Test]
        public void TryRead_DeepNesting_FailsWithoutOverflow()
        {
            string bomb = new string('[', 5000) + new string(']', 5000);
            Assert.That(SettingsJson.TryRead(bomb, out _, out _, out _), Is.False);
            string objBomb = new StringBuilder().Insert(0, "{\"a\":", 3000).Append("1").Append('}', 3000).ToString();
            Assert.That(SettingsJson.TryRead(objBomb, out _, out _, out _), Is.False);
        }

        [Test]
        public void TryRead_WrongTypesAndUnknownEnums_AreIgnoredAndCounted()
        {
            const string text = @"{
  ""version"": 1,
  ""quality"": ""Ultra"",
  ""renderScale"": ""grande"",
  ""masterVolume"": 0.5,
  ""integrationEnabled"": 1,
  ""outline"": { ""palette"": 3, ""width"": 4 },
  ""accessibility"": ""no"",
  ""effects"": [ { ""code"": ""SH-OP-01"", ""enabled"": ""si"", ""intensity"": 0.4 }, 7, { ""enabled"": true } ]
}";

            Assert.That(SettingsJson.TryRead(text, out SettingsData d, out int ignored, out _), Is.True);

            Assert.That(ignored, Is.EqualTo(8));
            Assert.That(d.quality, Is.EqualTo(QualityProfile.Auto));
            Assert.That(d.renderScale, Is.EqualTo(1f));
            Assert.That(d.masterVolume, Is.EqualTo(0.5f));
            Assert.That(d.integrationEnabled, Is.True);
            Assert.That(d.outline.width, Is.EqualTo(4f));
            Assert.That(d.effects.Count, Is.EqualTo(1));
            Assert.That(d.effects[0].intensity, Is.EqualTo(0.4f));
            Assert.That(d.effects[0].enabled, Is.True);
        }

        [Test]
        public void TryRead_MissingVersion_IsZero_AndNegativeOrFractionalVersionsAreHandled()
        {
            SettingsJson.TryRead("{}", out SettingsData none, out _, out _);
            Assert.That(none.version, Is.EqualTo(0));

            SettingsJson.TryRead("{\"version\": -5}", out SettingsData neg, out int ignoredNeg, out _);
            Assert.That(neg.version, Is.EqualTo(0));
            Assert.That(ignoredNeg, Is.EqualTo(1));

            SettingsJson.TryRead("{\"version\": 2.9}", out SettingsData frac, out _, out _);
            Assert.That(frac.version, Is.EqualTo(2));
        }

        [Test]
        public void TryRead_AcceptsBomAndEscapes()
        {
            string text = "\uFEFF{\"version\": 1, \"effects\": [ { \"code\": \"SH-\\u004fP-01\", \"intensity\": 1e-1 } ] }";

            Assert.That(SettingsJson.TryRead(text, out SettingsData d, out _, out string error), Is.True, error);
            Assert.That(d.effects[0].code, Is.EqualTo("SH-OP-01"));
            Assert.That(d.effects[0].intensity, Is.EqualTo(0.1f).Within(1e-6f));
        }

        [Test]
        public void TryRead_OutlineColorWithWrongShape_IsIgnored()
        {
            const string text = "{\"outline\":{\"categories\":[{\"category\":\"Enemy\",\"color\":[1,2,3]},{\"category\":\"Nope\"}]}}";

            Assert.That(SettingsJson.TryRead(text, out SettingsData d, out int ignored, out _), Is.True);
            Assert.That(ignored, Is.EqualTo(2));
            Assert.That(d.outline.categories.Count, Is.EqualTo(1));
        }
    }
}
