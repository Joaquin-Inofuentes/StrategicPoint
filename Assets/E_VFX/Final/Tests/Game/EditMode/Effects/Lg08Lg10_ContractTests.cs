// VFXFinal · WP-24 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// Reglas del contrato v2-SP sobre los fuentes de LG-08 y LG-10 (se leen como texto: corren igual sin Unity). La más
    /// importante: nadie nuestro toca <c>Time.timeScale</c> (I-4); la cámara lenta de LG-08 es local del efecto y las de
    /// StrategicPoint llegan solas por el reloj del ámbito. También: vistas con el reloj del contexto, sin instanciar
    /// materiales, sin globales, sin búsquedas de escena, sin estáticos mutables; cabecera, UTF-8 sin BOM y LF; semillas
    /// coherentes con los constructores de grafos y con EffectRoster.
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg08Lg10_ContractTests
    {
        private const string Header = "// VFXFinal · WP-24 · contrato v2-SP";

        /// <summary>Carpetas de código de juego (no editor, no pruebas) de la rebanada.</summary>
        private static readonly string[] RuntimeFolders =
        {
            "Controller/Game", "View/Game", "Config/View/Effects", "Composition/Installers/Effects",
        };

        /// <summary>Todo lo que entrega WP-24 con código.</summary>
        private static readonly string[] AllFolders =
        {
            "Controller/Game", "View/Game", "Config/View/Effects", "Composition/Installers/Effects", "Editor/GraphBuilders/F2",
            "Tests/Game/EditMode/Effects", "Tests/Game/PlayMode/Effects",
        };

        [Test]
        public void NobodyOfOurs_ReadsOrWritesTimeScale()
        {
            var violations = new List<string>();
            foreach (string file in Files(RuntimeFolders))
            {
                string code = Code(file);
                if (code.IndexOf("timeScale", StringComparison.Ordinal) >= 0)
                {
                    violations.Add(Relative(file));
                }
            }

            Assert.That(violations, Is.Empty, "timeScale en código de LG-08/LG-10 (contrato I-4): " + string.Join(", ", violations));
        }

        [Test]
        public void Views_UseTheContextClock_NeverUnityTime()
        {
            var violations = new List<string>();
            foreach (string file in ViewFiles())
            {
                string code = Code(file);
                if (Regex.IsMatch(code, @"(?<![\w.])Time\.") || code.Contains("UnityEngine.Time"))
                {
                    violations.Add(Relative(file));
                }
            }

            Assert.That(violations, Is.Empty, "las vistas usan Context.Clock: " + string.Join(", ", violations));
        }

        [Test]
        public void Views_DoNotInstantiateMaterials_NorSetGlobals()
        {
            var violations = new List<string>();
            foreach (string file in ViewFiles())
            {
                string code = Code(file);
                Check(violations, file, code, @"\.material\b", ".material (instancia)");
                Check(violations, file, code, @"\.materials\b", ".materials (instancia)");
                Check(violations, file, code, @"new\s+Material\s*\(", "new Material(");
                Check(violations, file, code, @"\.sharedMaterial\s*=(?!=)", "sharedMaterial =");
            }

            foreach (string file in Files(RuntimeFolders))
            {
                string code = Code(file);
                Check(violations, file, code, @"Shader\.SetGlobal", "Shader.SetGlobal");
                Check(violations, file, code, @"\bFind(First|Any)?Objects?(Of|By)Type\b", "búsqueda de objetos");
                Check(violations, file, code, @"GameObject\.Find", "GameObject.Find");
                Check(violations, file, code, @"Resources\.Load", "Resources.Load");
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void NoMutableStatics_NoSingletons()
        {
            var violations = new List<string>();
            var field = new Regex(@"^\s*(public|private|internal|protected)?\s*static\s+(?!readonly\b|class\b|extern\b)[\w<>\[\],\.\s]+?\s+\w+\s*(=(?![=>])|;)",
                RegexOptions.Multiline);
            var singleton = new Regex(@"\bstatic\b[^;(\n]*\s(Instance|Current|Default)\s*(\{|=>|=|;)");
            foreach (string file in Files(RuntimeFolders))
            {
                string code = Code(file);
                foreach (Match match in field.Matches(code))
                {
                    violations.Add(Relative(file) + ": estático mutable: " + match.Value.Trim());
                }

                foreach (Match match in singleton.Matches(code))
                {
                    violations.Add(Relative(file) + ": singleton: " + match.Value.Trim());
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void EveryFile_HasTheHeader_Utf8WithoutBom_AndLf()
        {
            var violations = new List<string>();
            List<string> files = Files(AllFolders);
            Assert.That(files.Count, Is.GreaterThanOrEqualTo(20), "no encontró la rebanada");
            foreach (string file in files)
            {
                byte[] bytes = File.ReadAllBytes(file);
                if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                {
                    violations.Add(Relative(file) + ": BOM");
                }

                string text = new UTF8Encoding(false, true).GetString(bytes);
                if (text.IndexOf('\r') >= 0)
                {
                    violations.Add(Relative(file) + ": CR (debe ser LF)");
                }

                if (!text.StartsWith(Header, StringComparison.Ordinal))
                {
                    violations.Add(Relative(file) + ": falta la cabecera");
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void Views_AreCueViews_AndListenToTheCuesOfTheirSeed()
        {
            Assert.That(typeof(Lg08_MisionCumplidaView).IsSubclassOf(typeof(CueViewBehaviour)), Is.True);
            Assert.That(typeof(Lg10_VictoriaView).IsSubclassOf(typeof(CueViewBehaviour)), Is.True);
            ExpectListens("Seeds/LG-08_Lg08_MisionCumplida.effect.json", "View/Game/Lg08_MisionCumplida/Lg08_MisionCumplidaView.cs");
            ExpectListens("Seeds/LG-10_Lg10_Victoria.effect.json", "View/Game/Lg10_Victoria/Lg10_VictoriaView.cs");
        }

        [Test]
        public void Seeds_MatchTheRoster_AndListTheGraphsTheBuildersGenerate()
        {
            string lg08 = Lg08Lg10_Script.Source("Seeds/LG-08_Lg08_MisionCumplida.effect.json");
            string lg10 = Lg08Lg10_Script.Source("Seeds/LG-10_Lg10_Victoria.effect.json");
            ExpectRoster(lg08, 37, "LG-08");
            ExpectRoster(lg10, 39, "LG-10");

            Assert.That(Strings(lg08, "graphs"),
                Is.EquivalentTo(new[] { Lg08_MisionCumplidaGraphs.SweepGraphPath, Lg08_MisionCumplidaGraphs.RibbonGraphPath }));
            Assert.That(Strings(lg10, "graphs"), Is.EquivalentTo(new[]
            {
                Lg10_VictoriaGraphs.FlaresGraphPath, Lg10_VictoriaGraphs.StandardGraphPath, Lg10_VictoriaGraphs.ColorGraphPath,
            }));
            Assert.That(Strings(lg08, "composes"), Is.EquivalentTo(new[] { "EX-01" }), "la bengala verde es la vista de EX-01");
            Assert.That(Strings(lg08, "models"), Is.EquivalentTo(new[] { "Objective" }));
            Assert.That(Strings(lg10, "models"), Is.EquivalentTo(new[] { "Objective" }));
        }

        [Test]
        public void Builders_HaveTheRightCodes_AndRunAfterEx01()
        {
            Assert.That(new Lg08_MisionCumplidaGraphs().EffectCode, Is.EqualTo("LG-08"));
            Assert.That(new Lg10_VictoriaGraphs().EffectCode, Is.EqualTo("LG-10"));
            var lg08 = new Lg08_MisionCumplidaAssets();
            var lg10 = new Lg10_VictoriaAssets();
            Assert.That(lg08.EffectCode, Is.EqualTo("LG-08"));
            Assert.That(lg10.EffectCode, Is.EqualTo("LG-10"));
            Assert.That(lg08.Order, Is.GreaterThan(new Ex01_HumoBengalaAssets().Order), "la estación de LG-08 usa el prefab de vista de EX-01");
            Assert.That(Lg08_MisionCumplidaAssets.FlareViewPrefabPath, Is.EqualTo(Ex01_HumoBengalaAssets.ViewPrefabPath));
            Assert.That(Lg08_MisionCumplidaAssets.ScreenSortingOrder, Is.GreaterThan(0), "LG-10 dibuja su color en 0, debajo");
        }

        // ------------------------------------------------------------------ apoyo

        private static List<string> ViewFiles()
        {
            var files = new List<string>();
            foreach (string file in Files(new[] { "View/Game" }))
            {
                files.Add(file);
            }

            Assert.That(files.Count, Is.EqualTo(2), "dos vistas: LG-08 y LG-10");
            return files;
        }

        /// <summary>.cs de LG-08/LG-10 (empiezan con Lg08 o Lg10, también dentro de subcarpetas Lg08_*/Lg10_*).</summary>
        private static List<string> Files(string[] folders)
        {
            string root = Lg08Lg10_Script.Root();
            var files = new List<string>();
            foreach (string folder in folders)
            {
                string path = Path.Combine(root, folder);
                if (!Directory.Exists(path))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(path, "*.cs", SearchOption.AllDirectories))
                {
                    string relative = file.Substring(path.Length).Replace('\\', '/').TrimStart('/');
                    if (relative.StartsWith("Lg08", StringComparison.Ordinal) || relative.StartsWith("Lg10", StringComparison.Ordinal))
                    {
                        files.Add(file);
                    }
                }
            }

            files.Sort(StringComparer.Ordinal);
            return files;
        }

        private static string Relative(string file)
        {
            string root = Lg08Lg10_Script.Root();
            return file.StartsWith(root, StringComparison.Ordinal)
                ? file.Substring(root.Length).Replace('\\', '/').TrimStart('/')
                : file;
        }

        /// <summary>El fuente sin comentarios ni literales de texto (lo que el compilador ve como código).</summary>
        private static string Code(string file)
        {
            string text = File.ReadAllText(file);
            var builder = new StringBuilder(text.Length);
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                char next = i + 1 < text.Length ? text[i + 1] : '\0';
                if (c == '/' && next == '/')
                {
                    while (i < text.Length && text[i] != '\n')
                    {
                        i++;
                    }

                    continue;
                }

                if (c == '/' && next == '*')
                {
                    int end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = end < 0 ? text.Length : end + 2;
                    continue;
                }

                if (c == '"' || c == '\'')
                {
                    bool verbatim = c == '"' && i > 0 && text[i - 1] == '@';
                    builder.Append(c);
                    i++;
                    while (i < text.Length)
                    {
                        if (!verbatim && text[i] == '\\')
                        {
                            i += 2;
                            continue;
                        }

                        if (text[i] == c)
                        {
                            if (verbatim && i + 1 < text.Length && text[i + 1] == '"')
                            {
                                i += 2;
                                continue;
                            }

                            break;
                        }

                        i++;
                    }

                    builder.Append(c);
                    i++;
                    continue;
                }

                builder.Append(c);
                i++;
            }

            return builder.ToString();
        }

        private static void Check(List<string> violations, string file, string code, string pattern, string what)
        {
            if (Regex.IsMatch(code, pattern))
            {
                violations.Add(Relative(file) + ": " + what);
            }
        }

        private static void ExpectListens(string seedPath, string viewPath)
        {
            string seed = Lg08Lg10_Script.Source(seedPath);
            string view = Code(Path.Combine(Lg08Lg10_Script.Root(), viewPath));
            List<string> listens = Strings(seed, "listens");
            Assert.That(listens, Does.Contain("ResetCue"));
            foreach (string cue in listens)
            {
                if (cue == "ResetCue")
                {
                    Assert.That(view, Does.Contain("override void OnReset()"), viewPath + ": ResetCue llega por OnReset (base)");
                    continue;
                }

                Assert.That(view, Does.Contain("Listen<" + cue + ">"), viewPath + " no escucha " + cue);
            }
        }

        private static void ExpectRoster(string seed, int number, string code)
        {
            Assert.That(Regex.IsMatch(seed, "\"number\"\\s*:\\s*" + number + "\\b"), Is.True, code + ": número");
            Assert.That(EffectRoster.TryFindByNumber(number, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Code, Is.EqualTo(code));
            Assert.That(seed, Does.Contain("\"slug\": \"" + entry.Slug + "\""));
            Assert.That(seed, Does.Contain("\"control\": \"Event\""));
        }

        /// <summary>Lista de textos de una clave de la semilla (JSON simple de una línea por clave).</summary>
        private static List<string> Strings(string json, string key)
        {
            var list = new List<string>();
            Match match = Regex.Match(json, "\"" + key + "\"\\s*:\\s*\\[([^\\]]*)\\]");
            Assert.That(match.Success, Is.True, "falta " + key);
            foreach (Match item in Regex.Matches(match.Groups[1].Value, "\"([^\"]*)\""))
            {
                list.Add(item.Groups[1].Value);
            }

            return list;
        }
    }
}
