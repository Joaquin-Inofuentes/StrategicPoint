// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Bridge.Levels;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>
    /// En qué escenas se instala cada logro lo deciden sus dueños (WP-20..WP-24) en la semilla: <c>game.levels</c>.
    /// <c>ScenePlan</c> tiene que decir lo mismo. Busca la semilla en <c>Seeds/</c> y, si no está, en <c>Seeds/Logros/</c>
    /// (las copias de WP-10 que PED-W20-04 manda borrar).
    /// </summary>
    [Category("WP25")]
    public sealed class LogroSeedScenesTests
    {
        private static readonly string[] MainScenes = { ScenePlan.OperacionScene, ScenePlan.GameplayScene, ScenePlan.TutorialScene };

        [Test]
        public void LogroScenes_AreTheSeedLevels()
        {
            string root = LevelsTestFiles.Root();
            int checkedSeeds = 0;
            IReadOnlyList<LevelEffectRow> rows = LevelEffectTable.All;
            for (int i = 0; i < rows.Count; i++)
            {
                LevelEffectRow row = rows[i];
                if (!row.IsLogro)
                {
                    continue;
                }

                string seed = FindSeed(root, row.Code);
                if (seed == null)
                {
                    continue;
                }

                var game = LevelsTestFiles.Parse(seed)["game"] as Dictionary<string, object>;
                Assert.That(game, Is.Not.Null, row.Code + ": la semilla no tiene \"game\"");
                List<string> expected = LevelsTestFiles.Strings(game["levels"]);
                expected.Sort(StringComparer.Ordinal);
                Assert.That(Installed(row), Is.EqualTo(expected), row.Code + " (" + Path.GetFileName(seed) + ")");
                checkedSeeds++;
            }

            if (checkedSeeds == 0)
            {
                Assert.Inconclusive("No hay semillas de logro en Seeds/ ni en Seeds/Logros/.");
            }
        }

        private static List<string> Installed(LevelEffectRow row)
        {
            var scenes = new List<string>(3);
            foreach (string scene in MainScenes)
            {
                if (ScenePlan.Installs(ScenePlan.KindOf(scene), in row))
                {
                    scenes.Add(scene);
                }
            }

            scenes.Sort(StringComparer.Ordinal);
            return scenes;
        }

        private static string FindSeed(string root, string code)
        {
            foreach (string folder in new[] { "Seeds", "Seeds/Logros" })
            {
                string path = Path.Combine(root, folder);
                if (!Directory.Exists(path))
                {
                    continue;
                }

                string[] files = Directory.GetFiles(path, code + "_*.effect.json");
                if (files.Length > 0)
                {
                    return files[0];
                }
            }

            return null;
        }
    }
}
