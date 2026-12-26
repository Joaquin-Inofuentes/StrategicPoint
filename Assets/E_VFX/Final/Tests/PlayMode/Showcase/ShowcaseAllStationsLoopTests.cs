// VFXFinal · INT-4 · contrato v1 · WP-27: 39 estaciones
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// INT-4 · DoD 2 (plan 18): en "ver todos" las 39 estaciones completan al menos una vuelta; cada vuelta medida dura
    /// <see cref="StationRoot.LoopSeconds"/> (± 0,1 s) y ese valor es el declarado en la definición del catálogo y en el
    /// seed (± 0,1 s); ningún error ni excepción en la consola durante toda la vuelta; al final la panorámica de la cámara
    /// principal no tiene píxeles magenta. Mismo estilo que <see cref="ShowcaseSmokeTests"/>: AutoStep apagado y pasos
    /// manuales de 1/60 s (un cuadro real por paso, para que las vistas corran su Update como en el juego). Deja
    /// <c>vuelta_todos.json</c> y <c>vuelta_todos_panoramica.png</c> en <c>-vfxOut</c> (o en la carpeta de capturas).
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class ShowcaseAllStationsLoopTests
    {
        private const string ScenePath = "Assets/E_VFX/Final/Scenes/VFX_Showcase.unity";
        private const string SeedFolder = "Assets/E_VFX/Final/Seeds";
        private const int ExpectedStations = LogroShowcase.TotalStations;
        private const float LoopTolerance = 0.1f;
        private const float StepSeconds = 1f / 60f;
        private const float ExtraSeconds = 2f;

        /// <summary>Cada cuántos pasos se dibuja la panorámica chica (los VFX Graph sólo simulan si una cámara los procesa).</summary>
        private const int RenderEvery = 6;

        private const int TickWidth = 480;
        private const int TickHeight = 270;

        private ShowcaseDirector _director;

        [UnitySetUp]
        public IEnumerator LoadShowcase()
        {
#if UNITY_EDITOR
            Assert.That(File.Exists(ScenePath), Is.True, "Falta " + ScenePath + ": correr GenerateAll antes de los tests.");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("ShowcaseAllStationsLoopTests carga la escena con EditorSceneManager: sólo corre en el editor.");
#endif
            yield return null;
            yield return null;
#if UNITY_6000_0_OR_NEWER
            _director = UnityEngine.Object.FindAnyObjectByType<ShowcaseDirector>(); // G1/P6 (A2): FindObjectOfType/FindFirstObjectByType son obsoletos en 6000.6; hay un solo director
#else
            _director = UnityEngine.Object.FindObjectOfType<ShowcaseDirector>();
#endif
            Assert.That(_director, Is.Not.Null, "La escena no tiene ShowcaseDirector.");
        }

        [UnityTest]
        [Timeout(900000)]
        public IEnumerator Showcase_AllStationsLoop()
        {
            _director.AutoStep = false;
            _director.Paused = false;
            yield return null;
            _director.SetMode(ShowcaseMode.All);
            Assert.That(_director.Mode, Is.EqualTo(ShowcaseMode.All));

            IReadOnlyList<StationRoot> stations = _director.Stations;
            Assert.That(stations.Count, Is.EqualTo(ExpectedStations));

            var report = new LoopReport
            {
                generatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                stepSeconds = StepSeconds,
                tolerance = LoopTolerance,
            };
            var problems = new List<string>();
            var errors = new List<string>();
            Application.LogCallback onLog = (condition, stack, type) =>
            {
                if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                {
                    errors.Add(type + ": " + condition);
                }
            };

            Application.logMessageReceived += onLog;
            try
            {
                // 1 · Duración declarada: definición del catálogo y seed.
                float maxLoop = 0f;
                for (int i = 0; i < stations.Count; i++)
                {
                    StationRoot station = stations[i];
                    EffectDefinition definition = station.Definition;
                    var entry = new LoopEntry { code = station.EffectCode ?? string.Empty, loopSeconds = station.LoopSeconds, measuredSeconds = -1f };
                    report.stations.Add(entry);
                    maxLoop = Mathf.Max(maxLoop, station.LoopSeconds);
                    if (definition == null)
                    {
                        problems.Add(entry.code + ": la estación no tiene definición del catálogo");
                        continue;
                    }

                    entry.definitionSeconds = definition.LoopSeconds;
                    entry.seedSeconds = SeedLoopSeconds(definition);
                    if (Mathf.Abs(station.LoopSeconds - definition.LoopSeconds) > LoopTolerance)
                    {
                        problems.Add(entry.code + ": LoopSeconds " + station.LoopSeconds + " y la definición dice " + definition.LoopSeconds);
                    }

                    if (entry.seedSeconds <= 0f)
                    {
                        problems.Add(entry.code + ": no se pudo leer loopSeconds del seed " + SeedPath(definition));
                    }
                    else if (Mathf.Abs(station.LoopSeconds - entry.seedSeconds) > LoopTolerance)
                    {
                        problems.Add(entry.code + ": LoopSeconds " + station.LoopSeconds + " y el seed dice " + entry.seedSeconds);
                    }
                }

                // 2 · Todas desde 0 y pasos de 1/60 s hasta que cada una completa su vuelta.
                var startLoops = new int[stations.Count];
                for (int i = 0; i < stations.Count; i++)
                {
                    stations[i].RestartLoop();
                    startLoops[i] = stations[i].LoopCount;
                }

                int maxSteps = Mathf.CeilToInt((maxLoop + ExtraSeconds) / StepSeconds);
                int pending = stations.Count;
                int step = 0;
                while (pending > 0 && step < maxSteps)
                {
                    _director.Step(StepSeconds);
                    step++;
                    float elapsed = step * StepSeconds;
                    for (int i = 0; i < stations.Count; i++)
                    {
                        LoopEntry entry = report.stations[i];
                        if (stations[i].Activity == StationActivity.Dormant)
                        {
                            entry.dormantSteps++;
                        }
                        else if (stations[i].Activity == StationActivity.Reduced)
                        {
                            entry.reducedSteps++;
                        }

                        if (entry.measuredSeconds < 0f && stations[i].LoopCount > startLoops[i])
                        {
                            entry.measuredSeconds = elapsed;
                            pending--;
                        }
                    }

                    if (step % RenderEvery == 0)
                    {
                        TickPanorama(_director);
                    }

                    yield return null;
                }

                report.steps = step;
                report.simulatedSeconds = step * StepSeconds;

                // 3 · Panorámica final de la cámara principal: nada de magenta.
                TickPanorama(_director);
                yield return null;
                Texture2D panorama = ShowcaseCaptureTests.RenderPanorama(_director);
                try
                {
                    report.panoramaMagenta = CaptureImageMetrics.MagentaFraction(panorama);
                    report.panoramaUniform = CaptureImageMetrics.IsUniform(panorama);
                    string output = ShowcaseRun.OutputDirectory(ShowcaseCaptureTests.DefaultOutput);
                    Directory.CreateDirectory(output);
                    File.WriteAllBytes(Path.Combine(output, "vuelta_todos_panoramica.png"), panorama.EncodeToPNG());
                    report.output = output;
                }
                finally
                {
                    UnityEngine.Object.Destroy(panorama);
                }

                for (int i = 0; i < stations.Count; i++)
                {
                    LoopEntry entry = report.stations[i];
                    if (entry.measuredSeconds < 0f)
                    {
                        problems.Add(entry.code + ": no completó la vuelta en " + report.simulatedSeconds.ToString("0.00") + " s (LoopSeconds "
                            + entry.loopSeconds + ", pasos dormida " + entry.dormantSteps + ")");
                    }
                    else if (Mathf.Abs(entry.measuredSeconds - entry.loopSeconds) > LoopTolerance)
                    {
                        problems.Add(entry.code + ": la vuelta midió " + entry.measuredSeconds.ToString("0.000") + " s y LoopSeconds es " + entry.loopSeconds);
                    }

                    if (entry.dormantSteps > 0)
                    {
                        problems.Add(entry.code + ": quedó dormida " + entry.dormantSteps + " pasos en \"ver todos\"");
                    }

                    entry.pass = entry.measuredSeconds >= 0f && Mathf.Abs(entry.measuredSeconds - entry.loopSeconds) <= LoopTolerance
                        && entry.dormantSteps == 0;
                }

                if (report.panoramaMagenta > 0f)
                {
                    problems.Add("la panorámica tiene " + (report.panoramaMagenta * 100f).ToString("0.000") + " % de píxeles magenta");
                }

                if (report.panoramaUniform)
                {
                    problems.Add("la panorámica es uniforme (negra o plana)");
                }
            }
            finally
            {
                Application.logMessageReceived -= onLog;
                report.errors.AddRange(errors);
                report.errorsLogged = errors.Count;
                report.problems.AddRange(problems);
                report.pass = problems.Count == 0 && errors.Count == 0;
                string folder = string.IsNullOrEmpty(report.output) ? ShowcaseRun.OutputDirectory(ShowcaseCaptureTests.DefaultOutput) : report.output;
                ShowcaseCaptureTests.WriteJson(Path.Combine(folder, "vuelta_todos.json"), JsonUtility.ToJson(report, true));
            }

            Assert.That(errors, Is.Empty, "Errores en la consola durante la vuelta:\n" + string.Join("\n", errors));
            Assert.That(problems, Is.Empty, "La vuelta completa no cumple:\n" + string.Join("\n", problems));
            LogAssert.NoUnexpectedReceived();
        }

        // ------------------------------------------------------------------ ayudas

        private static string SeedPath(EffectDefinition definition)
        {
            string name = definition.Code + "_" + definition.Slug + ".effect.json";
            // WP-27: la semilla de un logro vive en Seeds/Logros/ hasta que su rebanada está completa y después en Seeds/.
            return File.Exists(SeedFolder + "/" + name) ? SeedFolder + "/" + name : SeedFolder + "/Logros/" + name;
        }

        /// <summary>loopSeconds del seed JSON de la definición (0 si no está o no se puede leer).</summary>
        private static float SeedLoopSeconds(EffectDefinition definition)
        {
            string path = SeedPath(definition);
            if (!File.Exists(path))
            {
                return 0f;
            }

            try
            {
                SeedLoop seed = JsonUtility.FromJson<SeedLoop>(File.ReadAllText(path));
                return seed != null ? seed.loopSeconds : 0f;
            }
            catch (ArgumentException)
            {
                return 0f;
            }
        }

        /// <summary>
        /// Dibuja la panorámica a un RenderTexture chico sin leerlo: en batch ninguna cámara dibuja sola y los VFX Graph
        /// sólo simulan cuando una cámara los procesa (lección L12). Deja la cámara como estaba.
        /// </summary>
        private static void TickPanorama(ShowcaseDirector director)
        {
            Camera camera = director.MainCamera;
            if (camera == null)
            {
                return;
            }

            ShowcaseCaptureTests.PanoramaPose(director, out Vector3 eye, out Vector3 target, out float farClip);
            Transform transform = camera.transform;
            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;
            float previousFar = camera.farClipPlane;
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture texture = RenderTexture.GetTemporary(TickWidth, TickHeight, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                transform.position = eye;
                transform.rotation = Quaternion.LookRotation(target - eye, Vector3.up);
                camera.farClipPlane = Mathf.Max(previousFar, farClip);
                camera.targetTexture = texture;
                camera.Render();
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.ReleaseTemporary(texture);
                transform.position = position;
                transform.rotation = rotation;
                camera.farClipPlane = previousFar;
            }
        }

        // ------------------------------------------------------------------ registros JSON

        [Serializable]
        private sealed class SeedLoop
        {
            public string code = string.Empty;
            public float loopSeconds = 0f;   // lo llena JsonUtility
        }

        [Serializable]
        private sealed class LoopEntry
        {
            public string code = string.Empty;
            public float loopSeconds;
            public float definitionSeconds;
            public float seedSeconds;
            public float measuredSeconds;
            public int reducedSteps;
            public int dormantSteps;
            public bool pass;
        }

        [Serializable]
        private sealed class LoopReport
        {
            public int schema = 1;
            public string generatedUtc = string.Empty;
            public string output = string.Empty;
            public float stepSeconds;
            public float tolerance;
            public int steps;
            public float simulatedSeconds;
            public float panoramaMagenta;
            public bool panoramaUniform;
            public int errorsLogged;
            public bool pass;
            public List<LoopEntry> stations = new List<LoopEntry>();
            public List<string> errors = new List<string>();
            public List<string> problems = new List<string>();
        }
    }
}
