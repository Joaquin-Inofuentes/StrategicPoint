// VFXFinal · WP-27 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// WP-27: las filas 7 y 8 del showcase (estaciones de logro) y su registro por catálogo. Todo es puro o lee las semillas
    /// con expresiones regulares (sin JsonUtility): corre también en VfxTestRunner. Las semillas se buscan en
    /// <c>Seeds/</c> y en <c>Seeds/Logros/</c>: cuando una rebanada sube su semilla de una a otra, la prueba sigue valiendo.
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class LogroShowcaseTests
    {
        private const string RootOverrideVariable = "VFXFINAL_ARCH_ROOT";

        /// <summary>Tipo de cada estación de logro según el anexo D de Fase 2 (LG-01 a LG-10).</summary>
        private static readonly string[] AnnexKinds =
        {
            "Monitor", "Tarima", "Arena", "Monitor", "Arena",
            "Arena", "Arena", "Arena", "Tarima", "Arena",
        };

        private static readonly Regex NumberRegex = new Regex("\"number\"\\s*:\\s*(\\d+)", RegexOptions.Compiled);
        private static readonly Regex CodeRegex = new Regex("\"code\"\\s*:\\s*\"([^\"]+)\"", RegexOptions.Compiled);
        private static readonly Regex NameRegex = new Regex("\"name\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.Compiled);
        private static readonly Regex DescriptionRegex = new Regex("\"description\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.Compiled);
        private static readonly Regex LoopRegex = new Regex("\"loopSeconds\"\\s*:\\s*([0-9.]+)", RegexOptions.Compiled);
        private static readonly Regex CaptureRegex = new Regex("\"captureAtSeconds\"\\s*:\\s*([0-9.]+)", RegexOptions.Compiled);
        private static readonly Regex StationRegex = new Regex(
            "\"station\"\\s*:\\s*\\{\\s*\"row\"\\s*:\\s*(\\d+)\\s*,\\s*\"column\"\\s*:\\s*(\\d+)\\s*,\\s*\"kind\"\\s*:\\s*\"(\\w+)\"", RegexOptions.Compiled);

        // ------------------------------------------------------------------ listado y grilla

        [Test]
        public void Roster_HasThirtyNine_TenAreLogros()
        {
            Assert.That(EffectRoster.Count, Is.EqualTo(LogroShowcase.TotalStations));
            Assert.That(LogroShowcase.Entries().Count, Is.EqualTo(LogroShowcase.LogroStations));
            for (int i = 0; i < LogroShowcase.LogroStations; i++)
            {
                EffectRosterEntry entry = LogroShowcase.Entries()[i];
                Assert.That(entry.Number, Is.EqualTo(30 + i));
                Assert.That(entry.Code, Is.EqualTo("LG-" + (i + 1).ToString("00", CultureInfo.InvariantCulture)));
                Assert.That(LogroShowcase.IsLogroNumber(entry.Number), Is.True);
                Assert.That(LogroShowcase.IsLogroCode(entry.Code), Is.True);
            }

            Assert.That(LogroShowcase.IsLogroNumber(29), Is.False);
            Assert.That(LogroShowcase.IsLogroNumber(40), Is.False);
            Assert.That(LogroShowcase.IsLogroCode("EX-06"), Is.False);
            Assert.That(LogroShowcase.IsLogroCode(null), Is.False);
        }

        [Test]
        public void Grid_LG01To05AreRow7_LG06To10AreRow8_ColumnsZeroToFour()
        {
            for (int number = 30; number <= 39; number++)
            {
                Assert.That(LogroShowcase.ExpectedRow(number), Is.EqualTo(number <= 34 ? 7 : 8), "fila de " + number);
                Assert.That(LogroShowcase.ExpectedColumn(number), Is.EqualTo((number - 30) % 5), "columna de " + number);
            }

            Assert.That(LogroShowcase.RowCount, Is.EqualTo(9), "teclas 1 a 9");
            Assert.That(LogroShowcase.LastRow, Is.EqualTo(8));
        }

        [Test]
        public void RowLabels_NameEveryRowOfTheShowcase()
        {
            for (int row = 0; row < LogroShowcase.RowCount; row++)
            {
                Assert.That(LogroShowcase.RowLabel(row), Does.Not.StartWith("fila"), "la fila " + row + " tiene nombre");
            }
        }

        // ------------------------------------------------------------------ semillas de logro

        [Test]
        public void LogroSeeds_AreTenAndSitOnTheContractGrid()
        {
            List<Seed> seeds = ReadLogroSeeds();
            Assert.That(seeds.Count, Is.EqualTo(10), "LG-01 a LG-10 en Seeds/ o Seeds/Logros/");
            var violations = new List<string>();
            var cells = new HashSet<string>();
            for (int i = 0; i < seeds.Count; i++)
            {
                Seed seed = seeds[i];
                if (seed.Number != 30 + i)
                {
                    violations.Add(seed.Code + ": número " + seed.Number + " (se esperaba " + (30 + i) + ")");
                }

                if (!LogroStationRegistry.GridMatchesContract(seed.Number, seed.Row, seed.Column))
                {
                    violations.Add(seed.Code + ": fila " + seed.Row + ", columna " + seed.Column + " no es la del contrato");
                }

                if (seed.Kind != AnnexKinds[i])
                {
                    violations.Add(seed.Code + ": tipo " + seed.Kind + " (el anexo D dice " + AnnexKinds[i] + ")");
                }

                if (!cells.Add(seed.Row + "/" + seed.Column))
                {
                    violations.Add(seed.Code + ": comparte celda con otra estación");
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void LogroSeeds_FichaTextsFitThePlate()
        {
            var violations = new List<string>();
            foreach (Seed seed in ReadLogroSeeds())
            {
                if (seed.Name.Length == 0 || seed.Name.Length > FichaText.MaxNameLength)
                {
                    violations.Add(seed.Code + ": el nombre mide " + seed.Name.Length + " (máximo " + FichaText.MaxNameLength + ")");
                }

                int words = seed.Description.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
                if (words < 1 || words > FichaText.MaxDescriptionWords)
                {
                    violations.Add(seed.Code + ": la descripción tiene " + words + " palabras (máximo " + FichaText.MaxDescriptionWords + ")");
                }

                if (!(seed.LoopSeconds > 0f) || !(seed.CaptureAt > 0f) || seed.CaptureAt >= seed.LoopSeconds)
                {
                    violations.Add(seed.Code + ": loop " + seed.LoopSeconds + " s y captura en " + seed.CaptureAt + " s");
                }

                if (FichaLayout.FormatNumber(seed.Number) != "N° " + seed.Number.ToString(CultureInfo.InvariantCulture))
                {
                    violations.Add(seed.Code + ": el número de la ficha no se formatea");
                }

                if (!FichaLayout.FormatLoop(seed.LoopSeconds).StartsWith("Loop: ", StringComparison.Ordinal))
                {
                    violations.Add(seed.Code + ": el loop de la ficha no se formatea");
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void LogroSeeds_MatchTheRosterNamesAndNumbers()
        {
            foreach (Seed seed in ReadLogroSeeds())
            {
                Assert.That(EffectRoster.TryFind(seed.Code, out EffectRosterEntry entry), Is.True, seed.Code);
                Assert.That(seed.Number, Is.EqualTo(entry.Number), seed.Code);
                Assert.That(seed.Name, Is.EqualTo(entry.DisplayName), seed.Code);
            }
        }

        // ------------------------------------------------------------------ registro por catálogo (puro)

        [TestCase(false, false, false, LogroStationState.Pending)]
        [TestCase(false, true, true, LogroStationState.Pending)]
        [TestCase(true, true, true, LogroStationState.OwnScenario)]
        [TestCase(true, true, false, LogroStationState.OwnScenario)]
        [TestCase(true, false, true, LogroStationState.BackupScript)]
        [TestCase(true, false, false, LogroStationState.NoScenario)]
        public void Registry_ClassifiesWhatTheSliceBrought(bool prefab, bool ownScenario, bool backup, LogroStationState expected)
        {
            Assert.That(LogroStationRegistry.Classify(prefab, ownScenario, backup), Is.EqualTo(expected));
        }

        [Test]
        public void Registry_GridMatchesContract_RejectsAnythingElse()
        {
            Assert.That(LogroStationRegistry.GridMatchesContract(30, 7, 0), Is.True);
            Assert.That(LogroStationRegistry.GridMatchesContract(34, 7, 4), Is.True);
            Assert.That(LogroStationRegistry.GridMatchesContract(35, 8, 0), Is.True);
            Assert.That(LogroStationRegistry.GridMatchesContract(39, 8, 4), Is.True);
            Assert.That(LogroStationRegistry.GridMatchesContract(35, 7, 0), Is.False);
            Assert.That(LogroStationRegistry.GridMatchesContract(31, 7, 2), Is.False);
            Assert.That(LogroStationRegistry.GridMatchesContract(29, 6, 6), Is.False, "EX-06 no es de logro");
            Assert.That(LogroStationRegistry.GridMatchesContract(40, 9, 0), Is.False);
        }

        [Test]
        public void Registry_ReadsNoCatalog_AsEmpty()
        {
            Assert.That(LogroStationRegistry.LogroDefinitions(null), Is.Empty);
        }

        // ------------------------------------------------------------------ lectura de semillas

        private struct Seed
        {
            public string Code;
            public int Number;
            public string Name;
            public string Description;
            public float LoopSeconds;
            public float CaptureAt;
            public int Row;
            public int Column;
            public string Kind;
        }

        private static List<Seed> ReadLogroSeeds()
        {
            string seeds = Path.Combine(Root(), "Seeds");
            var files = new List<string>();
            foreach (string folder in new[] { seeds, Path.Combine(seeds, "Logros") })
            {
                if (Directory.Exists(folder))
                {
                    files.AddRange(Directory.GetFiles(folder, "LG-*.effect.json", SearchOption.TopDirectoryOnly));
                }
            }

            var result = new List<Seed>();
            foreach (string file in files)
            {
                string text = File.ReadAllText(file, Encoding.UTF8);
                Match station = StationRegex.Match(text);
                result.Add(new Seed
                {
                    Code = CodeRegex.Match(text).Groups[1].Value,
                    Number = int.Parse(NumberRegex.Match(text).Groups[1].Value, CultureInfo.InvariantCulture),
                    Name = NameRegex.Match(text).Groups[1].Value,
                    Description = DescriptionRegex.Match(text).Groups[1].Value,
                    LoopSeconds = float.Parse(LoopRegex.Match(text).Groups[1].Value, CultureInfo.InvariantCulture),
                    CaptureAt = float.Parse(CaptureRegex.Match(text).Groups[1].Value, CultureInfo.InvariantCulture),
                    Row = int.Parse(station.Groups[1].Value, CultureInfo.InvariantCulture),
                    Column = int.Parse(station.Groups[2].Value, CultureInfo.InvariantCulture),
                    Kind = station.Groups[3].Value,
                });
            }

            result.Sort((a, b) => a.Number.CompareTo(b.Number));
            return result;
        }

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
