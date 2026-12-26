// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Una corrida de medición: un tramo, con los efectos encendidos o apagados, en el ejecutable o en el Editor. Lo que
    /// no se pudo medir queda en −1 (por ejemplo los contadores de render que un ejecutable de release no expone). Lo llenan
    /// <c>SpFrameSampler</c> (juego) y <see cref="PerfReportFormat.TryParseCsvRow"/> (consolidación).
    /// </summary>
    public sealed class PerfRun
    {
        public const string ModeOn = "encendido";
        public const string ModeOff = "apagado";
        public const string SourceBuild = "ejecutable";
        public const string SourceEditor = "editor";

        /// <summary>"Cuarteles", "Ruta" o "Ciudad".</summary>
        public string Segment { get; set; } = string.Empty;

        /// <summary><see cref="ModeOn"/> o <see cref="ModeOff"/>.</summary>
        public string Mode { get; set; } = ModeOn;

        /// <summary><see cref="SourceBuild"/> o <see cref="SourceEditor"/>.</summary>
        public string Source { get; set; } = SourceBuild;

        public int Repetition { get; set; } = 1;

        public FrameStats Frames { get; set; }

        public double Seconds { get; set; }

        public double GcBytesPerFrameMean { get; set; } = -1d;

        public long GcBytesPerFrameMax { get; set; } = -1;

        public int GcCollections { get; set; } = -1;

        public double MainThreadMsMean { get; set; } = -1d;

        public double DrawCallsMean { get; set; } = -1d;

        public double DrawCallsMax { get; set; } = -1d;

        public double SetPassMean { get; set; } = -1d;

        public int OurParticlesMax { get; set; }

        public double OurParticlesMean { get; set; }

        public int OurDecalsMax { get; set; }

        public int OurOutlineMax { get; set; }

        public int OurGraphsMax { get; set; }

        public double MemoryStartMb { get; set; } = -1d;

        public double MemoryEndMb { get; set; } = -1d;

        public double ManagedHeapMb { get; set; } = -1d;

        public double LoadSeconds { get; set; } = -1d;

        public int DegradationLevelMax { get; set; }

        public int Explosions { get; set; }

        public int Shots { get; set; }

        public string Quality { get; set; } = string.Empty;

        public int ScreenWidth { get; set; }

        public int ScreenHeight { get; set; }

        public string Notes { get; set; } = string.Empty;

        public bool IsOn => Mode == ModeOn;

        /// <summary>Uso máximo de lo nuestro durante la corrida.</summary>
        public QuotaUsage PeakUsage => new QuotaUsage(OurParticlesMax, OurDecalsMax, OurOutlineMax, OurGraphsMax);
    }
}
