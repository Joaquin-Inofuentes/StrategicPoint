// VFXFinal · WP-15 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Audio;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// Anexo E SP, 4.4, punto 1: todo clip del proyecto figura en <c>Audio/LICENCIAS.md</c> y en <c>licencias.json</c>
    /// con licencia aceptada, y todo lo que el plan del banco referencia existe. Lee archivos: la raíz es
    /// <c>VFXFINAL_AUDIO_ROOT</c> (carpeta Audio), si no <c>VFXFINAL_ASSETS_ROOT</c>/E_VFX/Final/Audio, si no
    /// <c>Application.dataPath</c>/E_VFX/Final/Audio. Sin ninguna, queda inconclusa.
    /// </summary>
    [Category("AudioLicenses")]
    public sealed class AudioLicenseTests
    {
        private const long TotalLimitBytes = 25L * 1024L * 1024L;
        private static readonly string[] ClipExtensions = { ".wav", ".ogg", ".flac", ".mp3" };
        private static readonly Regex Sha256 = new Regex("^[0-9a-f]{64}$", RegexOptions.Compiled);

        // ------------------------------------------------------------------ raíz

        private static string AudioRoot()
        {
            string direct = Environment.GetEnvironmentVariable("VFXFINAL_AUDIO_ROOT");
            if (!string.IsNullOrEmpty(direct) && Directory.Exists(direct))
            {
                return direct;
            }

            string assets = Environment.GetEnvironmentVariable("VFXFINAL_ASSETS_ROOT");
            if (!string.IsNullOrEmpty(assets))
            {
                string candidate = Path.Combine(assets, "E_VFX/Final/Audio");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }

            try
            {
                string fromUnity = Path.Combine(UnityDataPath(), "E_VFX/Final/Audio");
                if (Directory.Exists(fromUnity))
                {
                    return fromUnity;
                }
            }
            catch (Exception)
            {
                // fuera de Unity Application.dataPath no existe
            }

            Assert.Inconclusive("No hay carpeta Audio: definir VFXFINAL_AUDIO_ROOT o VFXFINAL_ASSETS_ROOT.");
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }

        private static string Licencias(string root)
        {
            string path = Path.Combine(root, "LICENCIAS.md");
            Assert.That(File.Exists(path), Is.True, "Falta " + path);
            return File.ReadAllText(path);
        }

        private sealed class Row
        {
            public string File;
            public string License;
            public string Sha256;
            public string Page;
        }

        /// <summary>Filas de la tabla de LICENCIAS.md: columnas Archivo, Cue, Título, Autor, Página, URL, Licencia, Fecha, Bytes, SHA-256...</summary>
        private static List<Row> ParseTable(string markdown)
        {
            var rows = new List<Row>();
            foreach (string raw in markdown.Split('\n'))
            {
                string line = raw.Trim();
                if (!line.StartsWith("| Audio/", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] cells = line.Trim('|').Split('|');
                if (cells.Length < 10)
                {
                    rows.Add(new Row { File = cells[0].Trim().Substring("Audio/".Length) });
                    continue;
                }

                rows.Add(new Row
                {
                    File = cells[0].Trim().Substring("Audio/".Length),
                    Page = cells[4].Trim(),
                    License = cells[6].Trim(),
                    Sha256 = cells[9].Trim().Trim('`'),
                });
            }

            return rows;
        }

        private static List<string> ClipFiles(string root)
        {
            var files = new List<string>();
            foreach (string path in Directory.GetFiles(root))
            {
                string extension = Path.GetExtension(path).ToLowerInvariant();
                if (Array.IndexOf(ClipExtensions, extension) >= 0)
                {
                    files.Add(Path.GetFileName(path));
                }
            }

            return files;
        }

        private static bool IsOurs(string file)
        {
            return file.StartsWith("VFXF_", StringComparison.Ordinal);
        }

        // ------------------------------------------------------------------ pruebas

        private static List<string> FilesWithoutRow(string root)
        {
            var rows = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Row row in ParseTable(Licencias(root)))
            {
                rows.Add(row.File);
            }

            var missing = new List<string>();
            foreach (string file in ClipFiles(root))
            {
                if (IsOurs(file) && !rows.Contains(file))
                {
                    missing.Add(file);
                }
            }

            return missing;
        }

        [Test]
        public void EveryDownloadedClip_HasARowInLicencias()
        {
            List<string> missing = FilesWithoutRow(AudioRoot());

            Assert.That(missing, Is.Empty, "Clips sin fila en LICENCIAS.md: " + string.Join(", ", missing));
        }

        [Test]
        public void EveryRow_HasItsFile_ALicenceFromTheAcceptedList_AndASource()
        {
            string root = AudioRoot();
            var problems = new List<string>();
            foreach (Row row in ParseTable(Licencias(root)))
            {
                if (!File.Exists(Path.Combine(root, row.File)))
                {
                    problems.Add(row.File + ": la fila no tiene archivo");
                }

                if (row.License == null || !(row.License.StartsWith("CC0", StringComparison.Ordinal)
                    || row.License.StartsWith("CC BY 4.0", StringComparison.Ordinal)))
                {
                    problems.Add(row.File + ": licencia no aceptada (" + row.License + ")");
                }

                if (string.IsNullOrEmpty(row.Page) || !row.Page.StartsWith("http", StringComparison.Ordinal))
                {
                    problems.Add(row.File + ": sin página de origen");
                }

                if (row.Sha256 == null || !Sha256.IsMatch(row.Sha256))
                {
                    problems.Add(row.File + ": SHA-256 del original inválido");
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void LicenciasJson_ListsEveryClip_AndTheHashOfTheDeliveredFileMatches()
        {
            string root = AudioRoot();
            string path = Path.Combine(root, "licencias.json");
            Assert.That(File.Exists(path), Is.True, "Falta licencias.json");
            string json = File.ReadAllText(path);

            var hashes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match obj in Regex.Matches(json, "\\{[^{}]*\\}"))
            {
                Match name = Regex.Match(obj.Value, "\"out\"\\s*:\\s*\"([^\"]+)\"");
                Match hash = Regex.Match(obj.Value, "\"out_sha256\"\\s*:\\s*\"([0-9a-f]{64})\"");
                if (name.Success)
                {
                    hashes[name.Groups[1].Value] = hash.Success ? hash.Groups[1].Value : null;
                }
            }

            var problems = new List<string>();
            foreach (string file in ClipFiles(root))
            {
                if (!IsOurs(file))
                {
                    continue;
                }

                if (!hashes.TryGetValue(file, out string expected))
                {
                    problems.Add(file + ": no figura en licencias.json");
                    continue;
                }

                if (expected == null)
                {
                    problems.Add(file + ": licencias.json no trae el SHA-256 del archivo entregado");
                    continue;
                }

                if (!string.Equals(HashOf(Path.Combine(root, file)), expected, StringComparison.Ordinal))
                {
                    problems.Add(file + ": el archivo cambió después de registrar su licencia");
                }
            }

            foreach (string listed in hashes.Keys)
            {
                if (!File.Exists(Path.Combine(root, listed)))
                {
                    problems.Add(listed + ": figura en licencias.json pero no existe");
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void TotalSize_IsUnder25MB()
        {
            string root = AudioRoot();
            long total = 0;
            foreach (string file in ClipFiles(root))
            {
                if (IsOurs(file))
                {
                    total += new FileInfo(Path.Combine(root, file)).Length;
                }
            }

            Assert.That(total, Is.LessThan(TotalLimitBytes), "Audio descargado: " + total + " bytes");
        }

        [Test]
        public void EveryClipOfThePlan_Exists()
        {
            string root = AudioRoot();
            var files = new HashSet<string>(ClipFiles(root), StringComparer.OrdinalIgnoreCase);
            var missing = new List<string>();
            foreach (string name in SoundBankPlan.AllClipNames())
            {
                bool found = false;
                foreach (string extension in ClipExtensions)
                {
                    if (files.Contains(name + extension))
                    {
                        found = true;
                    }
                }

                if (!found)
                {
                    missing.Add(name);
                }
            }

            Assert.That(missing, Is.Empty, "El plan del banco apunta a clips que no existen: " + string.Join(", ", missing));
        }

        [Test]
        public void EveryDownloadedClip_IsAccountedForByThePlan()
        {
            string root = AudioRoot();
            HashSet<string> planned = SoundBankPlan.AllClipNames();
            var orphans = new List<string>();
            foreach (string file in ClipFiles(root))
            {
                if (IsOurs(file) && !planned.Contains(Path.GetFileNameWithoutExtension(file)))
                {
                    orphans.Add(file);
                }
            }

            Assert.That(orphans, Is.Empty, "Clips que ni un SoundId ni la lista de extras usan: " + string.Join(", ", orphans));
        }

        [Test]
        public void EveryActiveSoundId_ResolvesToAClipThatExists()
        {
            string root = AudioRoot();
            var files = new HashSet<string>(ClipFiles(root), StringComparer.OrdinalIgnoreCase);
            Func<string, bool> exists = name => files.Contains(name + ".wav") || files.Contains(name + ".ogg");
            var byId = new Dictionary<DaVinci.VFXFinal.Core.SoundId, PlannedSound>();
            foreach (PlannedSound planned in SoundBankPlan.All)
            {
                byId[planned.Id] = planned;
            }

            var problems = new List<string>();
            foreach (PlannedSound planned in SoundBankPlan.All)
            {
                PlannedSound source = planned;
                int hops = 0;
                while (source.Clips.Length == 0 && hops++ < 3 && byId.TryGetValue(source.FallbackId, out PlannedSound next))
                {
                    source = next;
                }

                if (source.Clips.Length == 0)
                {
                    problems.Add(planned.Id + ": sin clip ni respaldo");
                    continue;
                }

                foreach (string clip in source.Clips)
                {
                    if (!exists(clip))
                    {
                        problems.Add(planned.Id + ": falta el archivo de " + clip);
                    }
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void TheCheck_FailsForAClipWithoutARow()
        {
            // Control de la prueba: un archivo extra en una copia de la carpeta tiene que aparecer como sin fila.
            string root = AudioRoot();
            string scratch = Path.Combine(Path.GetTempPath(), "vfxf_audio_license_control_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(scratch);
            try
            {
                File.Copy(Path.Combine(root, "LICENCIAS.md"), Path.Combine(scratch, "LICENCIAS.md"));
                File.WriteAllBytes(Path.Combine(scratch, "VFXF_Intruso.wav"), new byte[] { 1, 2, 3 });

                Assert.That(FilesWithoutRow(scratch), Is.EqualTo(new[] { "VFXF_Intruso.wav" }),
                    "la comprobación tiene que marcar el clip sin fila");
            }
            finally
            {
                Directory.Delete(scratch, true);
            }
        }

        private static string HashOf(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(stream);
                var builder = new System.Text.StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
