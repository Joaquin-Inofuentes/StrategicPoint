// VFXFinal · WP-P4 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Rendering;
using DaVinci.VFXFinal.Rendering;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// WP-P4 · toque declarado T-3 (anexo D, 8): el legado de StrategicPoint no cambia salvo lo declarado.
    /// <list type="bullet">
    /// <item>sobre una COPIA de cada asset de URP, el parche cambia exactamente una línea del YAML (la entrada nueva al
    /// final de <c>m_RendererDataList</c>), sin reserializar nada más;</item>
    /// <item>los assets REALES, quitando esa línea, son byte a byte los de la huella del legado de la ola 0; los renderers
    /// base y los <c>.meta</c> no cambian;</item>
    /// <item>ninguna fuente de <c>Assets/E_VFX/Final</c> tiene un índice de renderer fijo, y las cámaras guardadas en escenas y
    /// prefabs usan el índice resuelto por nombre.</item>
    /// </list>
    /// La huella se lee de <c>VFX_HUELLA_LEGADO</c> o de <see cref="DefaultBaselinePath"/>; si no está, esas pruebas dan
    /// Inconclusive (no fallan en otra PC).
    /// </summary>
    public sealed class UrpLegacyTouchTests
    {
        public const string BaselineEnvironmentVariable = "VFX_HUELLA_LEGADO";
        public const string DefaultBaselinePath = @"D:\Temp\vfx\baseline_sp\huella_legado.sha256";

        private const string TempFolder = "Assets/E_VFX/Final/Data/Rendering/_TestsP4";
        private const string TempRenderer = TempFolder + "/VFXFinal_Renderer_P4Test.asset";
        private const string FinalRoot = "Assets/E_VFX/Final";

        private static readonly Regex FixedIndexComparison =
            new Regex(@"\brendererindex\s*(?:!=|==|=>|<=|>=|=|<|>)\s*[1-9]\d*\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex SetRendererLiteral = new Regex(@"\bSetRenderer\s*\(\s*[1-9]\d*\s*\)", RegexOptions.CultureInvariant);

        private static readonly Regex SetRendererNonZero = new Regex(@"\bSetRenderer\s*\(\s*(?!0\s*\))", RegexOptions.CultureInvariant);

        private static readonly Regex SerializedRendererIndex = new Regex(@"^\s*m_RendererIndex:\s*(-?\d+)\s*$", RegexOptions.Multiline | RegexOptions.CultureInvariant);

        private ListLog _log;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            DeleteTemp();
        }

        [TearDown]
        public void TearDown()
        {
            DeleteTemp();
        }

        // ------------------------------------------------------------------ sobre copias

        [Test]
        public void Patch_OnCopy_ChangesExactlyOneYamlLine()
        {
            ProjectRenderingProfile profile = ProfileOrInconclusive();
            RendererDataBuilder.Build(_log, TempRenderer, TempFolder + "/SinMateriales");
            string guid = AssetDatabase.AssetPathToGUID(TempRenderer);
            string expectedLine = EntryLine(guid);

            for (int t = 0; t < profile.Targets.Count; t++)
            {
                UrpRendererTarget target = profile.Targets[t];
                string copy = TempFolder + "/Copia_" + t + "_" + Path.GetFileName(target.AssetPath);
                Assert.IsTrue(AssetDatabase.CopyAsset(target.AssetPath, copy), "copia de " + target.AssetPath);
                RemoveRenderersNamed(copy, ProjectRenderingProfile.EffectsRendererName);
                string[] before = Lines(copy);

                UrpAssetPatcher.Apply(_log, copy, TempRenderer);
                string[] after = Lines(copy);

                AssertSingleInsertedLine(target.AssetPath, before, after, expectedLine);
            }

            Assert.AreEqual(0, _log.Errors.Count);
        }

        [Test]
        public void Patch_OnCopy_SecondRunWritesNothing()
        {
            ProjectRenderingProfile profile = ProfileOrInconclusive();
            RendererDataBuilder.Build(_log, TempRenderer, TempFolder + "/SinMateriales");
            string copy = TempFolder + "/Copia_idem_" + Path.GetFileName(profile.Targets[0].AssetPath);
            Assert.IsTrue(AssetDatabase.CopyAsset(profile.Targets[0].AssetPath, copy));
            RemoveRenderersNamed(copy, ProjectRenderingProfile.EffectsRendererName);

            UrpAssetPatcher.Apply(_log, copy, TempRenderer);
            byte[] once = File.ReadAllBytes(copy);
            DateTime written = File.GetLastWriteTimeUtc(copy);
            UrpAssetPatcher.Apply(_log, copy, TempRenderer);

            CollectionAssert.AreEqual(once, File.ReadAllBytes(copy), "la segunda corrida no cambia el archivo");
            Assert.AreEqual(written, File.GetLastWriteTimeUtc(copy), "la segunda corrida ni siquiera lo reescribe");
        }

        // ------------------------------------------------------------------ assets reales contra la huella de la ola 0

        [Test]
        public void RealUrpAssets_DifferFromLegacyBaselineOnlyByTheEffectsRendererLine()
        {
            ProjectRenderingProfile profile = StrategicPointOrInconclusive();
            Dictionary<string, string> baseline = BaselineOrInconclusive();
            string guid = AssetDatabase.AssetPathToGUID(RendererDataBuilder.AssetPath);
            string line = string.IsNullOrEmpty(guid) ? null : EntryLine(guid);

            foreach (UrpRendererTarget target in profile.Targets)
            {
                byte[] bytes = File.ReadAllBytes(Absolute(target.AssetPath));
                string text = Encoding.UTF8.GetString(bytes);
                int occurrences = line == null ? 0 : Count(text, line + "\n");
                Assert.LessOrEqual(occurrences, 1, target.AssetPath + ": la entrada del renderer de efectos está repetida");
                string withoutTouch = occurrences == 1 ? text.Replace(line + "\n", string.Empty) : text;

                Assert.IsTrue(baseline.TryGetValue(target.AssetPath, out string expected), target.AssetPath + " no figura en la huella");
                Assert.AreEqual(expected, Sha256(Encoding.UTF8.GetBytes(withoutTouch)),
                    target.AssetPath + ": además de la entrada declarada cambió otra cosa (comparar contra la huella de la ola 0)");
            }
        }

        [Test]
        public void RealBaseRenderersAndMetas_AreUntouched()
        {
            ProjectRenderingProfile profile = StrategicPointOrInconclusive();
            Dictionary<string, string> baseline = BaselineOrInconclusive();
            var paths = new List<string>();
            foreach (UrpRendererTarget target in profile.Targets)
            {
                paths.Add(target.AssetPath + ".meta");
                var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(target.AssetPath);
                ScriptableRendererData baseRenderer = UrpAssetPatcher.RendererAt(target.AssetPath, 0);
                Assert.IsNotNull(urp, target.AssetPath);
                Assert.IsNotNull(baseRenderer, target.AssetPath + ": renderer base");
                string basePath = AssetDatabase.GetAssetPath(baseRenderer);
                paths.Add(basePath);
                paths.Add(basePath + ".meta");
            }

            var changed = new List<string>();
            foreach (string path in paths)
            {
                Assert.IsTrue(baseline.TryGetValue(path, out string expected), path + " no figura en la huella");
                if (expected != Sha256(File.ReadAllBytes(Absolute(path))))
                {
                    changed.Add(path);
                }
            }

            Assert.IsEmpty(changed, "archivos del legado que el parche no debía tocar y cambiaron: " + string.Join(", ", changed));
        }

        [Test]
        public void RealUrpAssets_ResolveTheEffectsRendererToTheSameIndex()
        {
            // Una cámara guarda UN número (m_RendererIndex). Si PC y Mobile lo tuvieran en posiciones distintas, el número
            // guardado sería correcto en una calidad y equivocado en la otra.
            ProjectRenderingProfile profile = ProfileOrInconclusive();
            var indices = new List<int>();
            foreach (UrpRendererTarget target in profile.Targets)
            {
                var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(target.AssetPath);
                indices.Add(RendererIndexResolver.Find(urp, ProjectRenderingProfile.EffectsRendererName).IndexOr(-1));
            }

            if (indices.TrueForAll(i => i < 0))
            {
                Assert.Inconclusive("Todavía no corrió GenerateAll (UrpAssetPatcher.Apply).");
            }

            for (int i = 0; i < indices.Count; i++)
            {
                Assert.GreaterOrEqual(indices[i], 0, profile.Targets[i].AssetPath + ": falta el renderer de efectos");
                Assert.AreEqual(indices[0], indices[i], profile.Targets[i].AssetPath + ": índice distinto del de " + profile.Targets[0].AssetPath);
            }
        }

        // ------------------------------------------------------------------ sin índices fijos

        [Test]
        public void Sources_HaveNoFixedRendererIndex()
        {
            var violations = new List<string>();
            string self = nameof(UrpLegacyTouchTests) + ".cs";
            foreach (string file in Directory.GetFiles(Absolute(FinalRoot), "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(file) == self)
                {
                    continue;
                }

                string code = StripLineComments(File.ReadAllText(file));
                string relative = Relative(file);
                foreach (Match match in FixedIndexComparison.Matches(code))
                {
                    violations.Add(relative + ": '" + match.Value + "' (índice fijo; usar RendererIndexResolver)");
                }

                foreach (Match match in SetRendererLiteral.Matches(code))
                {
                    violations.Add(relative + ": '" + match.Value + "' (índice fijo; usar RendererIndexResolver)");
                }

                // G1/P6: ShowcaseRendererIndex (P5) envuelve a RendererIndexResolver; StationBuilder lo usa (aviso 1 de P3).
                bool resolves = code.Contains("RendererIndexResolver") || code.Contains("UrpAssetPatcher.RendererIndex")
                    || code.Contains("ShowcaseRendererIndex.Resolve");
                if (!resolves && SetRendererNonZero.IsMatch(code))
                {
                    violations.Add(relative + ": SetRenderer(...) con un índice que no sale de RendererIndexResolver "
                        + "(sólo se admite el literal 0, el renderer por defecto)");
                }
            }

            Assert.IsEmpty(violations, "Índices de renderer fijos:\n" + string.Join("\n", violations));
        }

        [Test]
        public void SavedCameras_UseTheResolvedEffectsRendererIndex()
        {
            int resolved = RendererIndexResolver.ResolveEffectsRenderer();
            if (resolved < 0)
            {
                Assert.Inconclusive("El asset de URP activo todavía no tiene el renderer de efectos (correr GenerateAll).");
            }

            var violations = new List<string>();
            foreach (string pattern in new[] { "*.unity", "*.prefab" })
            {
                foreach (string file in Directory.GetFiles(Absolute(FinalRoot), pattern, SearchOption.AllDirectories))
                {
                    foreach (Match match in SerializedRendererIndex.Matches(File.ReadAllText(file)))
                    {
                        int value = int.Parse(match.Groups[1].Value);
                        if (value != -1 && value != 0 && value != resolved)
                        {
                            violations.Add(Relative(file) + ": m_RendererIndex " + value + " (el renderer de efectos está en el " + resolved + ")");
                        }
                    }
                }
            }

            Assert.IsEmpty(violations, "Cámaras guardadas con un índice de renderer viejo (regenerar con GenerateAll):\n"
                + string.Join("\n", violations));
        }

        // ------------------------------------------------------------------ ayudas

        private static ProjectRenderingProfile ProfileOrInconclusive()
        {
            ProjectRenderingProfile profile = UrpAssetPatcher.DetectProfile();
            if (profile == null)
            {
                Assert.Inconclusive("No están los assets de URP de ningún ProjectRenderingProfile en este proyecto.");
            }

            return profile;
        }

        private static ProjectRenderingProfile StrategicPointOrInconclusive()
        {
            ProjectRenderingProfile profile = ProfileOrInconclusive();
            if (!ReferenceEquals(profile, ProjectRenderingProfile.StrategicPoint))
            {
                Assert.Inconclusive("La huella del legado sólo existe para la copia de StrategicPoint (perfil " + profile.Name + ").");
            }

            return profile;
        }

        private static Dictionary<string, string> BaselineOrInconclusive()
        {
            string path = Environment.GetEnvironmentVariable(BaselineEnvironmentVariable);
            if (string.IsNullOrEmpty(path))
            {
                path = DefaultBaselinePath;
            }

            if (!File.Exists(path))
            {
                Assert.Inconclusive("No se encontró la huella del legado en " + path + " (variable " + BaselineEnvironmentVariable + ").");
            }

            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                int space = line.IndexOf(' ');
                if (line.Length == 0 || line[0] == '#' || space <= 0)
                {
                    continue;
                }

                result[line.Substring(space).Trim().Replace('\\', '/')] = line.Substring(0, space).ToLowerInvariant();
            }

            return result;
        }

        /// <summary>Línea YAML de una entrada de <c>m_RendererDataList</c> que apunta al asset principal <paramref name="guid"/>.</summary>
        private static string EntryLine(string guid)
        {
            return "  - {fileID: 11400000, guid: " + guid + ", type: 2}";
        }

        private static void AssertSingleInsertedLine(string what, string[] before, string[] after, string expectedLine)
        {
            Assert.AreEqual(before.Length + 1, after.Length, what + ": tiene que aparecer exactamente una línea\n" + Diff(before, after));
            int k = 0;
            while (k < before.Length && before[k] == after[k])
            {
                k++;
            }

            Assert.AreEqual(expectedLine, after[k], what + ": la línea nueva no es la entrada del renderer\n" + Diff(before, after));
            for (int i = k; i < before.Length; i++)
            {
                Assert.AreEqual(before[i], after[i + 1], what + ": cambió la línea " + (i + 1) + " además de la entrada nueva\n" + Diff(before, after));
            }

            string previous = k > 0 ? after[k - 1] : string.Empty;
            Assert.IsTrue(previous.StartsWith("  - {fileID:", StringComparison.Ordinal) || previous.Trim() == UrpAssetPatcher.RendererListProperty + ":",
                what + ": la entrada nueva no quedó al final de " + UrpAssetPatcher.RendererListProperty + " (antes: '" + previous + "')");
            string next = k + 1 < after.Length ? after[k + 1] : string.Empty;
            Assert.IsFalse(next.StartsWith("  - {fileID:", StringComparison.Ordinal),
                what + ": la entrada nueva no es la última de la lista (sigue '" + next + "')");
        }

        private static string Diff(string[] before, string[] after)
        {
            var text = new StringBuilder();
            int limit = Math.Max(before.Length, after.Length);
            int shown = 0;
            for (int i = 0; i < limit && shown < 20; i++)
            {
                string a = i < before.Length ? before[i] : "<fin>";
                string b = i < after.Length ? after[i] : "<fin>";
                if (a != b)
                {
                    text.Append("  línea ").Append(i + 1).Append(": '").Append(a).Append("' -> '").Append(b).Append("'\n");
                    shown++;
                }
            }

            return text.ToString();
        }

        private static void RemoveRenderersNamed(string urpPath, string rendererName)
        {
            var serialized = new SerializedObject(AssetDatabase.LoadMainAssetAtPath(urpPath));
            SerializedProperty list = serialized.FindProperty(UrpAssetPatcher.RendererListProperty);
            bool changed = false;
            for (int i = list.arraySize - 1; i >= 0; i--)
            {
                UnityEngine.Object entry = list.GetArrayElementAtIndex(i).objectReferenceValue;
                if (entry != null && entry.name == rendererName)
                {
                    list.GetArrayElementAtIndex(i).objectReferenceValue = null;
                    list.DeleteArrayElementAtIndex(i);
                    changed = true;
                }
            }

            if (changed)
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
            }
        }

        private static string[] Lines(string assetPath)
        {
            return File.ReadAllText(Absolute(assetPath)).Replace("\r\n", "\n").Split('\n');
        }

        private static int Count(string text, string value)
        {
            int count = 0;
            int at = text.IndexOf(value, StringComparison.Ordinal);
            while (at >= 0)
            {
                count++;
                at = text.IndexOf(value, at + value.Length, StringComparison.Ordinal);
            }

            return count;
        }

        private static string StripLineComments(string code)
        {
            var text = new StringBuilder(code.Length);
            foreach (string line in code.Replace("\r\n", "\n").Split('\n'))
            {
                int comment = line.IndexOf("//", StringComparison.Ordinal);
                text.Append(comment >= 0 ? line.Substring(0, comment) : line).Append('\n');
            }

            return text.ToString();
        }

        private static string Sha256(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(bytes);
                var text = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    text.Append(b.ToString("x2"));
                }

                return text.ToString();
            }
        }

        private static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;

        private static string Absolute(string assetPath)
        {
            return Path.Combine(ProjectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
        }

        private static string Relative(string absolute)
        {
            return absolute.Substring(ProjectRoot.Length + 1).Replace('\\', '/');
        }

        private static void DeleteTemp()
        {
            if (AssetDatabase.IsValidFolder(TempFolder))
            {
                AssetDatabase.DeleteAsset(TempFolder);
            }
        }
    }
}
