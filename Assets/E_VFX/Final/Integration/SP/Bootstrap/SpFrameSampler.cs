// VFXFinal · WP-29 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Settings.Performance;
using Unity.Profiling;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Mide una ventana cuadro a cuadro y la devuelve como <see cref="PerfRun"/>: tiempo de cuadro (sin escala), basura del
    /// cuadro, hilo principal, draw calls y SetPass (con <c>ProfilerRecorder</c>; en un ejecutable de release algunos
    /// contadores de render no existen y quedan en −1), memoria total al empezar y al terminar, colecciones de GC, y lo
    /// nuestro vivo (<see cref="SpVfxCounters"/>, cada <see cref="UsagePeriodSeconds"/>). Lo usan el arnés del ejecutable
    /// (<see cref="SpMetricsRoute"/>) y el check <c>Bug880a/b</c> del Editor. Muestrear no asigna memoria: los arreglos se
    /// crean en el constructor.
    /// </summary>
    public sealed class SpFrameSampler : IDisposable
    {
        /// <summary>Cada cuánto se cuenta lo nuestro (segundos reales).</summary>
        public const float UsagePeriodSeconds = 0.5f;

        private readonly float[] _frames;
        private readonly float[] _scratch;
        private readonly SpVfxCounters _counters;
        private ProfilerRecorder _gc;
        private ProfilerRecorder _main;
        private ProfilerRecorder _draw;
        private ProfilerRecorder _setPass;
        private int _count;
        private double _seconds;
        private double _gcSum;
        private long _gcMax;
        private int _gcN;
        private double _mainSum;
        private int _mainN;
        private double _drawSum;
        private double _drawMax;
        private int _drawN;
        private double _setPassSum;
        private int _setPassN;
        private int _collections0;
        private double _memoryStartMb;
        private QuotaUsage _peak;
        private double _particleSum;
        private int _usageN;
        private float _nextUsage;
        private bool _running;

        /// <param name="maxSeconds">Ventana más larga prevista (dimensiona el arreglo para hasta 1000 cps).</param>
        public SpFrameSampler(float maxSeconds, SpVfxCounters counters)
        {
            int capacity = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(1f, maxSeconds) * 1000f) + 64, 1024, 600064);
            _frames = new float[capacity];
            _scratch = new float[capacity];
            _counters = counters ?? new SpVfxCounters();
        }

        public SpVfxCounters Counters => _counters;

        public bool IsRunning => _running;

        /// <summary>Cuadros medidos en la ventana en curso.</summary>
        public int FrameCount => _count;

        /// <summary>Segundos medidos en la ventana en curso (suma de cuadros).</summary>
        public double Seconds => _seconds;

        /// <summary>Uso máximo de lo nuestro en la ventana en curso.</summary>
        public QuotaUsage Peak => _peak;

        /// <summary>Empieza una ventana (descarta la anterior).</summary>
        public void Begin(float now)
        {
            StopRecorders();
            _count = 0;
            _seconds = 0d;
            _gcSum = 0d;
            _gcMax = 0;
            _gcN = 0;
            _mainSum = 0d;
            _mainN = 0;
            _drawSum = 0d;
            _drawMax = 0d;
            _drawN = 0;
            _setPassSum = 0d;
            _setPassN = 0;
            _peak = default;
            _particleSum = 0d;
            _usageN = 0;
            _nextUsage = now;
            _collections0 = GC.CollectionCount(0);
            _memoryStartMb = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576d;
            _gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            _main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
            _draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            _setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            _running = true;
        }

        /// <summary>Un cuadro: <paramref name="unscaledDeltaSeconds"/> es <c>Time.unscaledDeltaTime</c>.</summary>
        public void Frame(float unscaledDeltaSeconds, float now)
        {
            if (!_running)
            {
                return;
            }

            float ms = unscaledDeltaSeconds * 1000f;
            if (_count < _frames.Length && ms > 0f && !float.IsNaN(ms) && !float.IsInfinity(ms))
            {
                _frames[_count++] = ms;
                _seconds += unscaledDeltaSeconds;
            }

            if (_gc.Valid)
            {
                long b = _gc.LastValue;
                _gcSum += b;
                _gcN++;
                if (b > _gcMax)
                {
                    _gcMax = b;
                }
            }

            if (_main.Valid)
            {
                _mainSum += _main.LastValue * 1e-6d;
                _mainN++;
            }

            if (_draw.Valid)
            {
                long d = _draw.LastValue;
                _drawSum += d;
                _drawN++;
                if (d > _drawMax)
                {
                    _drawMax = d;
                }
            }

            if (_setPass.Valid)
            {
                _setPassSum += _setPass.LastValue;
                _setPassN++;
            }

            if (now >= _nextUsage)
            {
                _nextUsage = now + UsagePeriodSeconds;
                QuotaUsage usage = _counters.Count(now);
                _peak = _peak.Max(usage);
                _particleSum += usage.Particles;
                _usageN++;
            }
        }

        /// <summary>Cierra la ventana y devuelve la corrida (con tramo, modo y origen).</summary>
        public PerfRun End(string segment, string mode, string source, int repetition)
        {
            _running = false;
            FrameStats stats = FrameStatsCalculator.Compute(_frames, _count, _scratch);
            var run = new PerfRun
            {
                Segment = segment ?? string.Empty,
                Mode = mode ?? PerfRun.ModeOn,
                Source = source ?? PerfRun.SourceBuild,
                Repetition = repetition,
                Frames = stats,
                Seconds = _seconds,
                GcBytesPerFrameMean = _gcN > 0 ? _gcSum / _gcN : -1d,
                GcBytesPerFrameMax = _gcN > 0 ? _gcMax : -1,
                GcCollections = GC.CollectionCount(0) - _collections0,
                MainThreadMsMean = _mainN > 0 ? _mainSum / _mainN : -1d,
                DrawCallsMean = _drawN > 0 ? _drawSum / _drawN : -1d,
                DrawCallsMax = _drawN > 0 ? _drawMax : -1d,
                SetPassMean = _setPassN > 0 ? _setPassSum / _setPassN : -1d,
                OurParticlesMax = _peak.Particles,
                OurParticlesMean = _usageN > 0 ? _particleSum / _usageN : 0d,
                OurDecalsMax = _peak.Decals,
                OurOutlineMax = _peak.OutlineTargets,
                OurGraphsMax = _peak.ActiveGraphs,
                MemoryStartMb = _memoryStartMb,
                MemoryEndMb = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576d,
                ManagedHeapMb = GC.GetTotalMemory(false) / 1048576d,
                Quality = QualitySettings.names != null && QualitySettings.GetQualityLevel() < QualitySettings.names.Length
                    ? QualitySettings.names[QualitySettings.GetQualityLevel()]
                    : QualitySettings.GetQualityLevel().ToString(System.Globalization.CultureInfo.InvariantCulture),
                ScreenWidth = Screen.width,
                ScreenHeight = Screen.height,
            };
            StopRecorders();
            return run;
        }

        /// <summary>Los cuadros de la última ventana (para el CSV de cuadros).</summary>
        public string FramesCsv() => PerfReportFormat.FramesCsv(_frames, _count);

        public void Dispose()
        {
            _running = false;
            StopRecorders();
        }

        private void StopRecorders()
        {
            Stop(ref _gc);
            Stop(ref _main);
            Stop(ref _draw);
            Stop(ref _setPass);
        }

        private static void Stop(ref ProfilerRecorder recorder)
        {
            if (recorder.Valid)
            {
                recorder.Dispose();
            }

            recorder = default;
        }
    }
}
