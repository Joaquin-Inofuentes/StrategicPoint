// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Rendimiento del showcase (gate Q8, anexo D C6): tiempo de cuadro medio y percentil 95 en "ver todos" durante 10 s
    /// y en "uno por uno" por estación durante 2 s. Escribe <c>perf.json</c> en <c>-vfxOut</c> (por defecto
    /// <c>D:\Temp\vfx\out\reports</c>). No falla por tiempo: sólo reporta (con los topes del gate al lado).
    /// </summary>
    [Category("Perf")]
    public sealed class PerfTests
    {
        public const string DefaultOutput = @"D:\Temp\vfx\out\reports";
        private const float AllSeconds = 10f;
        private const float SingleSeconds = 2f;
        private const float WarmupAllSeconds = 1f;
        private const float WarmupAll1080Seconds = 3f;   // INT-4: a 1080 el primer render de las 29 estaciones da un tirón (~1,3 s) que no es régimen
        private const float WarmupSingleSeconds = 0.5f;
        private const double GateSingleMs = 16.6;
        private const double GateAllMs = 33.3;

        [UnityTest]
        [Timeout(1200000)]
        public IEnumerator Showcase_FrameTimes()
        {
            string output = ShowcaseRun.OutputDirectory(DefaultOutput);
            var report = new PerfReport
            {
                generatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                device = SystemInfo.graphicsDeviceName,
                screen = Screen.width + "x" + Screen.height,
                quality = QualitySettings.names.Length > 0 ? QualitySettings.names[QualitySettings.GetQualityLevel()] : string.Empty,
                batchMode = Application.isBatchMode,
                gateSingleMs = GateSingleMs,
                gateAllMs = GateAllMs,
            };

            using (var run = new ShowcaseRun(0))   // tiempo real: sin captureFramerate
            {
                yield return run.LoadScene();
                ShowcaseDirector director = run.Director;
                Assert.That(director, Is.Not.Null, "La escena " + ShowcaseRun.ScenePath + " no tiene ShowcaseDirector.");

                director.SetMode(ShowcaseMode.All);
                var all = new List<double>();
                yield return Measure(run, director, WarmupAllSeconds, null);
                yield return Measure(run, director, AllSeconds, all);
                report.all = Summarize("Todos", string.Empty, all, GateAllMs);

                IReadOnlyList<StationRoot> stations = director.Stations;
                for (int i = 0; stations != null && i < stations.Count; i++)
                {
                    StationRoot station = stations[i];
                    director.SetMode(ShowcaseMode.Single);
                    director.Focus(i);
                    var frames = new List<double>();
                    yield return Measure(run, director, WarmupSingleSeconds, null);
                    yield return Measure(run, director, SingleSeconds, frames);
                    EffectDefinition definition = station.Definition;
                    report.stations.Add(Summarize(station.EffectCode, definition != null ? definition.Slug : string.Empty, frames, GateSingleMs));
                }

                report.allWithinGate = report.all.withinGate;
                report.stationsWithinGate = true;
                for (int i = 0; i < report.stations.Count; i++)
                {
                    report.stationsWithinGate &= report.stations[i].withinGate;
                }

                report.errorsLogged = run.Errors.Count;
            }

            string path = Path.Combine(output, "perf.json");
            ShowcaseCaptureTests.WriteJson(path, JsonUtility.ToJson(report, true));
            UnityEngine.Debug.Log("[VFXFinal] perf.json: " + path + " · todos " + report.all.meanMs.ToString("0.0") + " ms (p95 "
                + report.all.p95Ms.ToString("0.0") + ") · estaciones dentro del gate: " + report.stationsWithinGate);
        }

        /// <summary>
        /// INT-4 (DoD 11, gate Q8, sustituto del ejecutable mientras el build de player esté bloqueado por el script
        /// legado <c>Assets/E_MA/Parcial 2/MA_P2_Location_GetTexts.cs</c>): lo mismo que <see cref="Showcase_FrameTimes"/>
        /// pero en cada cuadro dibuja la cámara principal a un RenderTexture de 1920 x 1080 y lee 1 píxel (espera a la GPU).
        /// En batch el editor no dibuja nada por su cuenta: así el tiempo de cuadro incluye el render real a 1080p (con el
        /// Render Scale del asset, post-proceso de la cámara y los VFX simulando). Escribe <c>perf_1080.json</c> (mismo
        /// esquema). Es aproximado: editor y no ejecutable, sin present ni vsync. El calentamiento de "ver todos" es de 3 s
        /// (el primer render a 1080 de las 29 estaciones da un tirón de carga que no es régimen).
        /// </summary>
        [UnityTest]
        [Timeout(1200000)]
        public IEnumerator Showcase_FrameTimes1080()
        {
            string output = ShowcaseRun.OutputDirectory(DefaultOutput);
            var report = new PerfReport
            {
                generatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                device = SystemInfo.graphicsDeviceName,
                screen = Width1080 + "x" + Height1080 + " (RenderTexture, editor)",
                quality = QualitySettings.names.Length > 0 ? QualitySettings.names[QualitySettings.GetQualityLevel()] : string.Empty,
                batchMode = Application.isBatchMode,
                gateSingleMs = GateSingleMs,
                gateAllMs = GateAllMs,
            };

            var target = new RenderTexture(Width1080, Height1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "Perf1080" };
            target.Create();
            var reader = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            try
            {
                using (var run = new ShowcaseRun(0))   // tiempo real: sin captureFramerate
                {
                    yield return run.LoadScene();
                    ShowcaseDirector director = run.Director;
                    Assert.That(director, Is.Not.Null, "La escena " + ShowcaseRun.ScenePath + " no tiene ShowcaseDirector.");

                    director.SetMode(ShowcaseMode.All);
                    var all = new List<double>();
                    yield return Measure1080(run, director, WarmupAll1080Seconds, null, target, reader);
                    yield return Measure1080(run, director, AllSeconds, all, target, reader);
                    report.all = Summarize("Todos", string.Empty, all, GateAllMs);

                    IReadOnlyList<StationRoot> stations = director.Stations;
                    for (int i = 0; stations != null && i < stations.Count; i++)
                    {
                        StationRoot station = stations[i];
                        director.SetMode(ShowcaseMode.Single);
                        director.Focus(i);
                        if (director.Rig != null)
                        {
                            director.Rig.FocusOn(station, true);   // la cámara ya en la estación (sin el viaje del selector)
                        }

                        var frames = new List<double>();
                        yield return Measure1080(run, director, WarmupSingleSeconds, null, target, reader);
                        yield return Measure1080(run, director, SingleSeconds, frames, target, reader);
                        EffectDefinition definition = station.Definition;
                        report.stations.Add(Summarize(station.EffectCode, definition != null ? definition.Slug : string.Empty, frames, GateSingleMs));
                    }

                    report.allWithinGate = report.all.withinGate;
                    report.stationsWithinGate = true;
                    for (int i = 0; i < report.stations.Count; i++)
                    {
                        report.stationsWithinGate &= report.stations[i].withinGate;
                    }

                    report.errorsLogged = run.Errors.Count;
                }
            }
            finally
            {
                target.Release();
                UnityEngine.Object.Destroy(target);
                UnityEngine.Object.Destroy(reader);
            }

            string path = Path.Combine(output, "perf_1080.json");
            ShowcaseCaptureTests.WriteJson(path, JsonUtility.ToJson(report, true));
            UnityEngine.Debug.Log("[VFXFinal] perf_1080.json: " + path + " · todos " + report.all.meanMs.ToString("0.0") + " ms (p95 "
                + report.all.p95Ms.ToString("0.0") + ") · estaciones dentro del gate: " + report.stationsWithinGate);
        }

        private const int Width1080 = 1920;
        private const int Height1080 = 1080;

        /// <summary>Como <see cref="Measure"/>, pero cada cuadro dibuja la cámara principal a 1920 x 1080 y espera a la GPU.</summary>
        private static IEnumerator Measure1080(ShowcaseRun run, ShowcaseDirector director, float seconds, List<double> frames,
            RenderTexture target, Texture2D reader)
        {
            var total = Stopwatch.StartNew();
            var frame = Stopwatch.StartNew();
            while (total.Elapsed.TotalSeconds < seconds)
            {
                yield return null;
                run.StepIfManual(director);
                RenderMain(director.MainCamera, target, reader);
                frames?.Add(frame.Elapsed.TotalMilliseconds);
                frame.Restart();
            }
        }

        private static void RenderMain(Camera camera, RenderTexture target, Texture2D reader)
        {
            if (camera == null)
            {
                return;
            }

            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                reader.ReadPixels(new Rect(0f, 0f, 1f, 1f), 0, 0, false);
                reader.Apply(false, false);
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
            }
        }

        /// <summary>Junta el tiempo real de cada cuadro durante <paramref name="seconds"/> (si <paramref name="frames"/> es null, sólo espera).</summary>
        private static IEnumerator Measure(ShowcaseRun run, ShowcaseDirector director, float seconds, List<double> frames)
        {
            var total = Stopwatch.StartNew();
            var frame = Stopwatch.StartNew();
            while (total.Elapsed.TotalSeconds < seconds)
            {
                yield return null;
                frames?.Add(frame.Elapsed.TotalMilliseconds);
                frame.Restart();
                run.StepIfManual(director);
            }
        }

        private static PerfEntry Summarize(string code, string slug, List<double> frames, double gateMs)
        {
            var entry = new PerfEntry { code = code ?? string.Empty, slug = slug ?? string.Empty, frames = frames.Count, gateMs = gateMs };
            if (frames.Count == 0)
            {
                return entry;
            }

            var sorted = new List<double>(frames);
            sorted.Sort();
            double sum = 0;
            for (int i = 0; i < sorted.Count; i++)
            {
                sum += sorted[i];
            }

            entry.meanMs = sum / sorted.Count;
            entry.p95Ms = sorted[Math.Min(sorted.Count - 1, (int)Math.Ceiling(0.95 * sorted.Count) - 1)];
            entry.maxMs = sorted[sorted.Count - 1];
            entry.withinGate = entry.meanMs <= gateMs;
            entry.p95WithinGate = entry.p95Ms <= gateMs;
            return entry;
        }

        [Serializable]
        private sealed class PerfEntry
        {
            public string code = string.Empty;
            public string slug = string.Empty;
            public int frames;
            public double meanMs;
            public double p95Ms;
            public double maxMs;
            public double gateMs;
            public bool withinGate;      // medio <= tope del gate
            public bool p95WithinGate;   // percentil 95 <= tope (más estricto; informativo)
        }

        [Serializable]
        private sealed class PerfReport
        {
            public int schema = 1;
            public string generatedUtc = string.Empty;
            public string device = string.Empty;
            public string screen = string.Empty;
            public string quality = string.Empty;
            public bool batchMode;
            public double gateSingleMs;
            public double gateAllMs;
            public bool allWithinGate;
            public bool stationsWithinGate;
            public int errorsLogged;
            public PerfEntry all = new PerfEntry();
            public List<PerfEntry> stations = new List<PerfEntry>();
        }
    }
}
