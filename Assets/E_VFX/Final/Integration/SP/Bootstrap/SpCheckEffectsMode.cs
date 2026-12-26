// VFXFinal · WP-13 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>Qué pide un check de WP-18 para los efectos (PED-W18-03).</summary>
    public enum SpCheckEffectsMode
    {
        /// <summary>Sin pedido: rigen los ajustes del jugador.</summary>
        Player = 0,

        /// <summary>"todos": los 39 encendidos con intensidad 1 (checks <c>a</c>).</summary>
        All = 1,

        /// <summary>"ninguno": los 39 apagados (checks <c>b</c>, miden que la compuerta bloquee todo).</summary>
        None = 2,
    }
}
