// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Catálogo v2 (contrato v2-SP): los diez efectos de logro (LG-01 a LG-10, números 30 a 39), la lista de 39 que usan
    /// los ajustes (<see cref="EffectRoster"/>) y <c>Seeds/Shared/uso_en_juego.json</c>. Las semillas de logro esperan en
    /// <c>Seeds/Logros/</c> hasta que su rebanada está completa (ola 3); entonces suben a <c>Seeds/</c> y
    /// EveryEffect_HasFullSlice les pide la rebanada de logro (<see cref="LogroSliceFolders"/>).
    /// </summary>
    public sealed partial class ArchitectureTests
    {
        private const string LogrosFolder = "Seeds/Logros";

        /// <summary>Carpetas de una rebanada de logro (anexo H SP, ola 3): en cada una, algo que empiece con "Lg0x".</summary>
        private static readonly string[] LogroSliceFolders =
        {
            "Controller/Game", "View/Game", "Config/View/Effects", "Editor/GraphBuilders/F2", "Tests/Game/EditMode/Effects",
            "Tests/Game/PlayMode/Effects",
        };

        [Test]
        public void EffectRoster_MatchesSeeds()
        {
            // La lista de 39 (Core) tiene que decir lo mismo que las semillas: número, código, slug, nombre y, en las de
            // esquema 2, la clase de control y el aviso al apagar.
            var violations = new List<string>();
            var seen = new HashSet<int>();
            foreach (Dictionary<string, object> seed in ReadSeeds(AllSeedFiles(), violations))
            {
                long number = seed.TryGetValue("number", out object n) && n is long value ? value : -1;
                string code = Text(seed, "code");
                if (!EffectRoster.TryFindByNumber((int)number, out EffectRosterEntry entry))
                {
                    violations.Add(code + ": el número " + number + " no está en EffectRoster");
                    continue;
                }

                seen.Add(entry.Number);
                Expect(violations, code, "code", entry.Code, code);
                Expect(violations, code, "slug", entry.Slug, Text(seed, "slug"));
                Expect(violations, code, "name", entry.DisplayName, Text(seed, "name"));
                if (seed.TryGetValue("tuning", out object t) && t is Dictionary<string, object> tuning)
                {
                    Expect(violations, code, "tuning.control", entry.Control.ToString(), Text(tuning, "control"));
                    bool warn = tuning.TryGetValue("warnWhenDisabled", out object w) && w is bool flag && flag;
                    Expect(violations, code, "tuning.warnWhenDisabled", entry.WarnWhenDisabled ? "true" : "false", warn ? "true" : "false");
                }
            }

            if (seen.Count == EffectRoster.Count - 10 || seen.Count == EffectRoster.Count)
            {
                for (int i = 0; i < EffectRoster.Count; i++)
                {
                    EffectRosterEntry entry = EffectRoster.At(i);
                    if (!seen.Contains(entry.Number) && (seen.Count == EffectRoster.Count || !entry.IsLogro))
                    {
                        violations.Add(entry.Code + ": está en EffectRoster y no tiene semilla");
                    }
                }
            }
            else
            {
                violations.Add("hay " + seen.Count + " semillas con número de EffectRoster (se esperan 29 o 39)");
            }

            AssertNoViolations("EffectRoster no coincide con las semillas", violations);
        }

        [Test]
        public void LogroSeeds_AreTheTen()
        {
            var violations = new List<string>();
            var logros = new List<Dictionary<string, object>>();
            foreach (Dictionary<string, object> seed in ReadSeeds(AllSeedFiles(), violations))
            {
                if (IsLogroCode(Text(seed, "code")))
                {
                    logros.Add(seed);
                }
            }

            if (logros.Count == 0)
            {
                Assert.Inconclusive("Todavía no hay semillas de logro (Seeds/Logros/ o Seeds/LG-*).");
            }

            var codes = new HashSet<string>(StringComparer.Ordinal);
            foreach (Dictionary<string, object> seed in logros)
            {
                string code = Text(seed, "code");
                codes.Add(code);
                int index = int.TryParse(code.Substring(3), out int parsed) ? parsed : -1;
                long number = seed.TryGetValue("number", out object n) && n is long value ? value : -1;
                long schema = seed.TryGetValue("schema", out object s) && s is long version ? version : -1;
                if (index < 1 || index > 10)
                {
                    violations.Add(code + ": código fuera de LG-01..LG-10");
                    continue;
                }

                Expect(violations, code, "schema", "2", schema.ToString());
                Expect(violations, code, "number", (29 + index).ToString(), number.ToString());
                Expect(violations, code, "category", "Logro", Text(seed, "category"));
                if (!Text(seed, "slug").StartsWith("Lg" + index.ToString("00") + "_", StringComparison.Ordinal))
                {
                    violations.Add(code + ": el slug debe empezar con Lg" + index.ToString("00") + "_");
                }

                if (seed.TryGetValue("station", out object st) && st is Dictionary<string, object> station)
                {
                    long row = station.TryGetValue("row", out object r) && r is long rv ? rv : -1;
                    long column = station.TryGetValue("column", out object c) && c is long cv ? cv : -1;
                    Expect(violations, code, "station.row", (index <= 5 ? 7 : 8).ToString(), row.ToString());
                    Expect(violations, code, "station.column", ((index - 1) % 5).ToString(), column.ToString());
                }
                else
                {
                    violations.Add(code + ": falta station");
                }

                if (!(seed.TryGetValue("game", out object g) && g is Dictionary<string, object> game
                    && game.TryGetValue("levels", out object l) && l is List<object> levels && levels.Count > 0))
                {
                    violations.Add(code + ": falta game.levels (en qué escenas del juego corre)");
                }
            }

            if (codes.Count != 10)
            {
                violations.Add("hay " + codes.Count + " semillas de logro distintas; deben ser 10");
            }

            AssertNoViolations("Semillas de logro", violations);
        }

        [Test]
        public void UsoEnJuego_IsCompleteAndConsistent()
        {
            string data = Path.Combine(RootOrFail(), "Seeds/Shared/uso_en_juego.json");
            string schemaPath = Path.Combine(RootOrFail(), "Seeds/Shared/uso_en_juego.schema.json");
            if (!File.Exists(data))
            {
                Assert.Inconclusive("Todavía no existe Seeds/Shared/uso_en_juego.json.");
            }

            var violations = new List<string>();
            object document = MiniJson.Parse(File.ReadAllText(data));
            if (File.Exists(schemaPath))
            {
                var validator = new SchemaValidator(MiniJson.Parse(File.ReadAllText(schemaPath)));
                foreach (string error in validator.Validate(document))
                {
                    violations.Add("esquema: " + error);
                }
            }
            else
            {
                violations.Add("falta Seeds/Shared/uso_en_juego.schema.json");
            }

            var root = document as Dictionary<string, object>;
            var segments = new HashSet<string>(StringComparer.Ordinal);
            if (root != null && root.TryGetValue("segments", out object sg) && sg is List<object> segmentList)
            {
                foreach (object segment in segmentList)
                {
                    segments.Add(segment as string ?? string.Empty);
                }
            }

            var numbers = new HashSet<long>();
            if (root != null && root.TryGetValue("effects", out object e) && e is List<object> effects)
            {
                foreach (object item in effects)
                {
                    var effect = item as Dictionary<string, object>;
                    if (effect == null)
                    {
                        continue;
                    }

                    long number = effect.TryGetValue("number", out object n) && n is long value ? value : -1;
                    string code = Text(effect, "code");
                    numbers.Add(number);
                    if (!EffectRoster.TryFindByNumber((int)number, out EffectRosterEntry entry) || entry.Code != code)
                    {
                        violations.Add(code + ": número " + number + " y código no coinciden con EffectRoster");
                    }

                    List<string> where = Strings(effect, "segments");
                    List<string> required = Strings(effect, "requiredIn");
                    foreach (string segment in where)
                    {
                        if (!segments.Contains(segment))
                        {
                            violations.Add(code + ": tramo desconocido " + segment);
                        }
                    }

                    foreach (string segment in required)
                    {
                        if (!where.Contains(segment))
                        {
                            violations.Add(code + ": se exige en " + segment + " pero no aparece en ese tramo");
                        }
                    }

                    long minFires = effect.TryGetValue("minFires", out object m) && m is long fires ? fires : -1;
                    if ((required.Count > 0) != (minFires >= 1))
                    {
                        violations.Add(code + ": requiredIn y minFires no concuerdan (exigido = al menos 1 disparo)");
                    }
                }
            }

            if (numbers.Count != EffectRoster.Count)
            {
                violations.Add("hay " + numbers.Count + " efectos distintos; deben ser " + EffectRoster.Count);
            }

            AssertNoViolations("uso_en_juego.json", violations);
        }

        // ================================================================== ayudas del catálogo v2

        private static bool IsLogroCode(string code)
        {
            return code != null && code.StartsWith("LG-", StringComparison.Ordinal);
        }

        /// <summary>Semillas de logro que todavía esperan su rebanada (Seeds/Logros/*.effect.json).</summary>
        private static string[] LogroSeedFiles()
        {
            string folder = Path.Combine(RootOrFail(), LogrosFolder);
            if (!Directory.Exists(folder))
            {
                return new string[0];
            }

            string[] files = Directory.GetFiles(folder, "*.effect.json", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.Ordinal);
            return files;
        }

        private static List<string> AllSeedFiles()
        {
            var files = new List<string>(SeedFiles());
            files.AddRange(LogroSeedFiles());
            return files;
        }

        private static int CountLogroFiles(string[] files)
        {
            int count = 0;
            foreach (string file in files)
            {
                if (Path.GetFileName(file).StartsWith("LG-", StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Lo que le falta a la rebanada de un logro ya subido a Seeds/ (anexo H SP, ola 3).</summary>
        private static List<string> MissingLogroSliceFiles(string code, string slug)
        {
            var missing = new List<string>();
            string prefix = slug.Length >= 4 ? slug.Substring(0, 4) : slug;
            foreach (string folder in LogroSliceFolders)
            {
                bool found = false;
                string path = Path.Combine(Root, folder);
                if (Directory.Exists(path))
                {
                    foreach (string file in CsFiles(path))
                    {
                        string relative = Relative(file).Substring(folder.Length + 1);
                        found |= relative.StartsWith(prefix, StringComparison.Ordinal);
                    }
                }

                if (!found)
                {
                    missing.Add(code + " (" + slug + "): falta " + folder + "/" + prefix + "*");
                }
            }

            string doc = "Docs/Effects/" + code + ".md";
            if (!File.Exists(Path.Combine(Root, doc)))
            {
                missing.Add(code + " (" + slug + "): falta " + doc);
            }

            return missing;
        }

        private static List<Dictionary<string, object>> ReadSeeds(List<string> files, List<string> violations)
        {
            var seeds = new List<Dictionary<string, object>>();
            foreach (string file in files)
            {
                try
                {
                    if (MiniJson.Parse(File.ReadAllText(file)) is Dictionary<string, object> seed)
                    {
                        seeds.Add(seed);
                    }
                }
                catch (FormatException exception)
                {
                    violations.Add(Relative(file) + ": JSON inválido: " + exception.Message);
                }
            }

            return seeds;
        }

        private static string Text(Dictionary<string, object> map, string key)
        {
            return map != null && map.TryGetValue(key, out object value) && value is string text ? text : string.Empty;
        }

        private static List<string> Strings(Dictionary<string, object> map, string key)
        {
            var list = new List<string>();
            if (map.TryGetValue(key, out object value) && value is List<object> items)
            {
                foreach (object item in items)
                {
                    if (item is string text)
                    {
                        list.Add(text);
                    }
                }
            }

            return list;
        }

        private static void Expect(List<string> violations, string code, string field, string expected, string actual)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
            {
                violations.Add(code + ": " + field + " es '" + actual + "', se esperaba '" + expected + "'");
            }
        }
    }
}
