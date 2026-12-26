// VFXFinal · INT-5 · ola 5 · WP-27: banda de la categoría Logro
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// INT-5 (ola 5): contraste de la banda de la ficha (REV-B, hallazgo 2) y ajuste por estación de su ubicación
    /// (REV-A/REV-B: fichas que tapaban utilería o salían cortadas). Los de contraste y ubicación son puros (corren también
    /// en VfxTestRunner); los de la tabla usan JsonUtility y corren sólo en Unity.
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class FichaLayoutTests
    {
        private const string RootOverrideVariable = "VFXFINAL_ARCH_ROOT";

        // ------------------------------------------------------------------ contraste de la banda

        [Test]
        public void EveryCategoryBand_TextReachesFourAndAHalfToOne()
        {
            var violations = new List<string>();
            foreach (EffectCategory category in (EffectCategory[])Enum.GetValues(typeof(EffectCategory)))
            {
                Color band = FichaLayout.CategoryColor(category);
                float contrast = FichaLayout.BandContrast(FichaLayout.TextOn(band), band);
                if (contrast < FichaLayout.MinBandContrast)
                {
                    violations.Add(category + ": " + contrast.ToString("0.00") + ":1");
                }
            }

            Assert.That(violations, Is.Empty, "bandas con menos de 4,5:1");
        }

        [Test]
        public void LightBands_UseBlackText_DarkBandsUseWhite()
        {
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.ShaderTransparente)), Is.EqualTo(FichaLayout.DarkTextColor), "celeste");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.PostProceso)), Is.EqualTo(FichaLayout.DarkTextColor), "ámbar");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.Particulas)), Is.EqualTo(FichaLayout.DarkTextColor), "naranja");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.ShaderOpaco)), Is.EqualTo(FichaLayout.TextColor), "acero");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.ShaderEleccion)), Is.EqualTo(FichaLayout.TextColor), "violeta");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.Complejo)), Is.EqualTo(FichaLayout.TextColor), "rojo");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.Extra)), Is.EqualTo(FichaLayout.TextColor), "oliva");
            Assert.That(FichaLayout.TextOn(FichaLayout.CategoryColor(EffectCategory.Logro)), Is.EqualTo(FichaLayout.TextColor), "turquesa");
            Assert.That(FichaLayout.DarkTextColor, Is.EqualTo(new Color(0f, 0f, 0f, 1f)), "negro puro (TMP no pasa el color a lineal)");
        }

        [Test]
        public void LogroBand_HasItsOwnColor_DistinctFromEveryOtherCategory()
        {
            Color logro = FichaLayout.CategoryColor(EffectCategory.Logro);
            foreach (EffectCategory category in (EffectCategory[])Enum.GetValues(typeof(EffectCategory)))
            {
                if (category == EffectCategory.Logro)
                {
                    continue;
                }

                Color other = FichaLayout.CategoryColor(category);
                float distance = Mathf.Abs(logro.r - other.r) + Mathf.Abs(logro.g - other.g) + Mathf.Abs(logro.b - other.b);
                Assert.That(distance, Is.GreaterThan(0.3f), "la banda de Logro se confunde con " + category);
            }

            Assert.That(logro, Is.Not.EqualTo(new Color(0.5f, 0.5f, 0.5f, 1f)), "ya no cae en el gris por defecto");
        }

        [Test]
        public void BandContrast_ReproducesWhatTheReviewMeasured()
        {
            // REV-B midió 3,0:1 (gris 0,08 que se veía (79, 79, 85) sobre el naranja de PS) y 3,35:1 (blanco sobre el oliva viejo).
            float oldPs = FichaLayout.BandContrast(new Color(0.08f, 0.08f, 0.09f, 1f), new Color(0.95f, 0.49f, 0.15f, 1f));
            float oldEx = FichaLayout.BandContrast(FichaLayout.TextColor, new Color(0.50f, 0.56f, 0.22f, 1f));
            Assert.That(oldPs, Is.EqualTo(3.0f).Within(0.15f));
            Assert.That(oldEx, Is.EqualTo(3.35f).Within(0.15f));
            Assert.That(FichaLayout.SrgbToLinear(0f), Is.EqualTo(0f));
            Assert.That(FichaLayout.SrgbToLinear(1f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(FichaLayout.SrgbToLinear(0.5f), Is.EqualTo(0.214f).Within(0.001f));
        }

        // ------------------------------------------------------------------ ubicación

        [Test]
        public void StandardPlacement_IsThePlanOne()
        {
            FichaPlacement standard = FichaPlacement.Standard;
            Assert.That(standard.Distance, Is.EqualTo(FichaLayout.DistanceFromCamera));
            Assert.That(standard.BearingDegrees, Is.EqualTo(FichaLayout.BearingDegrees));
            Assert.That(standard.Lift, Is.EqualTo(0f));
            Assert.That(standard.IsStandard, Is.True);
            Assert.That(FichaLayout.PlateCenterHeightFor(standard), Is.EqualTo(FichaLayout.PlateCenterHeight));
            Assert.That(FichaLayout.PlateCenterHeightFor(new FichaPlacement(4.5f, 28f, 0.6f)), Is.EqualTo(2.0f).Within(1e-5f));
        }

        [Test]
        public void Placement_IsClampedToTheLimits()
        {
            FichaPlacement wild = new FichaPlacement(20f, 80f, -3f).Clamped();
            Assert.That(wild.Distance, Is.EqualTo(FichaLayout.MaxDistanceFromCamera));
            Assert.That(wild.BearingDegrees, Is.EqualTo(FichaLayout.MaxBearingDegrees));
            Assert.That(wild.Lift, Is.EqualTo(FichaLayout.MinLift));
            Assert.That(new FichaPlacement(0f, 28f, 0f).Clamped().Distance, Is.EqualTo(FichaLayout.DistanceFromCamera), "distancia 0 = la de siempre");
            Assert.That(new FichaPlacement(1f, -90f, 9f).Clamped().Lift, Is.EqualTo(FichaLayout.MaxLift));
        }

        [Test]
        public void PlateOffset_TurnsToTheRightOfTheGaze()
        {
            Vector2 ahead = FichaLayout.PlateOffsetXZ(0f, 1f, new FichaPlacement(5f, 0f, 0f));
            Assert.That(ahead.x, Is.EqualTo(0f).Within(1e-5f));
            Assert.That(ahead.y, Is.EqualTo(5f).Within(1e-5f));
            Vector2 right = FichaLayout.PlateOffsetXZ(0f, 2f, new FichaPlacement(4f, 90f, 0f).Clamped());
            Assert.That(right.x, Is.GreaterThan(0f), "ángulo positivo = a la derecha (+x mirando a +z)");
            Vector2 standard = FichaLayout.PlateOffsetXZ(0f, 1f, FichaPlacement.Standard);
            Assert.That(standard.magnitude, Is.EqualTo(FichaLayout.DistanceFromCamera).Within(1e-4f));
            Assert.That(Mathf.Atan2(standard.x, standard.y) * Mathf.Rad2Deg, Is.EqualTo(FichaLayout.BearingDegrees).Within(1e-3f));
        }

        // ------------------------------------------------------------------ tabla

        [Test]
        public void Table_ReadsRows_ClampsAndReportsProblems()
        {
            const string json = "{ \"schema\": 1, \"fichas\": ["
                + "{ \"code\": \"PS-02\", \"distance\": 5.3, \"bearing\": 30, \"lift\": 0 },"
                + "{ \"code\": \"EX-03\", \"lift\": 0.6 },"
                + "{ \"code\": \"EC-01\", \"distance\": 30, \"bearing\": 30, \"lift\": 1 },"
                + "{ \"code\": \"PS-02\", \"distance\": 9 },"
                + "{ \"distance\": 4 } ] }";
            FichaPlacementTable table = FichaPlacementTable.Parse(json);

            Assert.That(table.Rows.Count, Is.EqualTo(3));
            Assert.That(table.For("PS-02").Distance, Is.EqualTo(5.3f).Within(1e-5f));
            Assert.That(table.For("PS-02").BearingDegrees, Is.EqualTo(30f).Within(1e-5f));
            Assert.That(table.For("EX-03").Distance, Is.EqualTo(FichaLayout.DistanceFromCamera), "lo que falta queda como siempre");
            Assert.That(table.For("EX-03").BearingDegrees, Is.EqualTo(FichaLayout.BearingDegrees));
            Assert.That(table.For("EX-03").Lift, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(table.For("EC-01").Distance, Is.EqualTo(FichaLayout.MaxDistanceFromCamera), "acotada");
            Assert.That(table.For("SH-OP-01").IsStandard, Is.True, "sin fila: la de siempre");
            Assert.That(table.Problems.Count, Is.EqualTo(3), string.Join("\n", table.Problems));   // acotada, repetida, sin código
            Assert.That(FichaPlacementTable.Parse("no es json").Problems.Count, Is.GreaterThan(0));
            Assert.That(FichaPlacementTable.Parse("{ \"schema\": 2, \"fichas\": [] }").Problems.Count, Is.EqualTo(1));
        }

        [Test]
        public void ProjectTable_IsCleanAndNamesRealStations()
        {
            string root = Root();
            string path = Path.Combine(root, "Seeds/Shared/ubicacion_fichas.json");
            Assert.That(File.Exists(path), Is.True, "falta Seeds/Shared/ubicacion_fichas.json");
            FichaPlacementTable table = FichaPlacementTable.Parse(File.ReadAllText(path, Encoding.UTF8));
            Assert.That(table.Problems, Is.Empty, "la tabla del proyecto no debe acotar ni repetir filas");
            Assert.That(table.Rows.Count, Is.GreaterThan(0));

            var codes = new HashSet<string>(StringComparer.Ordinal);
            foreach (string seed in Directory.GetFiles(Path.Combine(root, "Seeds"), "*.effect.json", SearchOption.TopDirectoryOnly))
            {
                string name = Path.GetFileName(seed);
                int underscore = name.IndexOf('_');
                if (underscore > 0)
                {
                    codes.Add(name.Substring(0, underscore));
                }
            }

            foreach (string code in table.Rows.Keys)
            {
                Assert.That(codes.Contains(code), Is.True, code + " no es el código de ningún seed");
            }
        }

        /// <summary>Assets/E_VFX/Final (o la carpeta de <c>VFXFINAL_ARCH_ROOT</c> fuera de Unity, como ArchitectureTests).</summary>
        private static string Root()
        {
            string overrideRoot = Environment.GetEnvironmentVariable(RootOverrideVariable);
            return string.IsNullOrEmpty(overrideRoot) ? Path.Combine(UnityDataPath(), "E_VFX/Final") : overrideRoot;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }
    }
}
