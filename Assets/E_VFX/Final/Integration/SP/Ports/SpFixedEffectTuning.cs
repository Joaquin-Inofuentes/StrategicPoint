// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Ajustes por efecto fijos para los checks de WP-18 (PED-W18-03): "todos" = los 39 encendidos con intensidad 1
    /// (los checks <c>a</c>), "ninguno" = los 39 apagados (los checks <c>b</c>, miden que la compuerta bloquee todo).
    /// Existe aunque no haya servicio de ajustes (WP-14), para que la compuerta exista y reporte. No asigna memoria.
    /// </summary>
    public sealed class SpFixedEffectTuning : IEffectTuning
    {
        private readonly bool _enabled;

        public SpFixedEffectTuning(bool enabled)
        {
            _enabled = enabled;
        }

        /// <summary>true = todos encendidos.</summary>
        public bool AllEnabled => _enabled;

        public bool IsEnabled(string effectCode) => _enabled;

        public float Intensity(string effectCode) => _enabled ? 1f : 0f;
    }
}
