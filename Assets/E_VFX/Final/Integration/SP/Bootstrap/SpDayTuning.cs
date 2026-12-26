using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP
{
    // Perfil de dia (SC_DominioBruma): sin la gradacion nocturna PP-02 y con contornos mas finos.
    internal sealed class SpDayTuning : IEffectTuning
    {
        const float Contorno = 0.6f;
        readonly IEffectTuning inner;

        public SpDayTuning(IEffectTuning inner) => this.inner = inner;

        public bool IsEnabled(string effectCode) => effectCode != "PP-02" && (inner == null || inner.IsEnabled(effectCode));

        public float Intensity(string effectCode) =>
            (inner != null ? inner.Intensity(effectCode) : 1f) * (effectCode == "SH-EL-01" ? Contorno : 1f);
    }
}
