// VFXFinal · WP-29 · contrato v2-SP
using DaVinci.VFXFinal.Settings.Performance;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>Corridas de prueba con los números que importan (el resto en valores sanos).</summary>
    internal static class PerfTestRuns
    {
        public static PerfRun Make(string segment, string mode, float p95, float p99, int frames = 1000, int particles = 0,
            double gcMean = 0d, double memoryMb = 1000d, double loadSeconds = 10d)
        {
            return new PerfRun
            {
                Segment = segment,
                Mode = mode,
                Source = PerfRun.SourceBuild,
                Frames = new FrameStats(frames, p95 * 0.8f, p95 * 0.75f, p95, p99, p99 * 1.5f),
                Seconds = 30d,
                GcBytesPerFrameMean = gcMean,
                GcBytesPerFrameMax = (long)gcMean * 4,
                GcCollections = 0,
                OurParticlesMax = particles,
                MemoryStartMb = memoryMb - 10d,
                MemoryEndMb = memoryMb,
                LoadSeconds = loadSeconds,
            };
        }

        public static PerfRun On(string segment, float p95, float p99, int particles = 1000) => Make(segment, PerfRun.ModeOn, p95, p99, particles: particles);

        public static PerfRun Off(string segment, float p95, float p99) => Make(segment, PerfRun.ModeOff, p95, p99);
    }
}
