// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Presupuesto de rendimiento, encendido contra la misma build con los efectos apagados (anexo F SP, 6.2): p95 del
    /// cuadro no más de 15 % peor <b>y</b> no más de 2,0 ms; p99 no más de 25 % peor; basura por cuadro atribuible a
    /// nosotros 0 bytes en régimen; memoria no más de 150 MB extra; carga no más de 2 s extra; integración apagada dentro
    /// del ruido (menos de 2 %). En el Editor los límites de tiempo valen el doble (anexo F SP, 4.4, <c>Bug880a</c>: "el
    /// Editor es indicativo") y basura y memoria son informativas.
    /// </summary>
    public sealed class PerformanceBudget
    {
        /// <summary>Tolerancia de basura por cuadro en el ejecutable (ruido de medición de la diferencia de medias).</summary>
        public const long BuildGcToleranceBytes = 128;

        /// <summary>Cuadros mínimos por corrida para que la comparación valga.</summary>
        public const int DefaultMinimumFrames = 300;

        private PerformanceBudget(float timeFactor, bool strictGcAndMemory, string name)
        {
            TimeFactor = timeFactor;
            StrictGcAndMemory = strictGcAndMemory;
            Name = name;
        }

        public string Name { get; }

        /// <summary>Multiplicador de los límites de tiempo (1 en el ejecutable, 2 en el Editor).</summary>
        public float TimeFactor { get; }

        /// <summary>false en el Editor: basura y memoria se informan pero no hacen fallar.</summary>
        public bool StrictGcAndMemory { get; }

        public float P95RelativeMax => 0.15f * TimeFactor;

        public float P95AbsoluteMaxMs => 2.0f * TimeFactor;

        public float P99RelativeMax => 0.25f * TimeFactor;

        public long OurGcBytesPerFrame => 0;

        public long GcToleranceBytes => BuildGcToleranceBytes;

        public float ExtraMemoryMb => 150f;

        public float ExtraLoadSeconds => 2f;

        /// <summary>Diferencia de p95 permitida entre la build de referencia y la misma con <c>-vfxoff</c>.</summary>
        public float OffNoiseRelative => 0.02f;

        public int MinimumFrames => DefaultMinimumFrames;

        /// <summary>El del ejecutable (el que decide el gate G3).</summary>
        public static PerformanceBudget ForBuild() => new PerformanceBudget(1f, true, "ejecutable");

        /// <summary>El del Editor (<c>Bug880a/b</c>): tiempos al doble; basura y memoria informativas.</summary>
        public static PerformanceBudget ForEditor() => new PerformanceBudget(2f, false, "editor");

        /// <summary>Delta de p95 permitido para una referencia de <paramref name="offP95Ms"/>: el menor de los dos límites.</summary>
        public float AllowedP95DeltaMs(float offP95Ms)
        {
            float relative = offP95Ms * P95RelativeMax;
            return relative < P95AbsoluteMaxMs ? relative : P95AbsoluteMaxMs;
        }
    }
}
