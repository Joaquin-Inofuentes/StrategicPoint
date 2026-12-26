// VFXFinal · WP-13 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Una sonda: lee estado público del juego y publica comandos cuando algo cambió. No tiene bucle propio (I-7):
    /// <see cref="SpBridgeHost"/> la llama desde su <c>Update</c> con el período de <see cref="SpBridgeSettings"/>.
    /// Muestrear no asigna memoria.
    /// </summary>
    public interface ISpProbe
    {
        /// <param name="now">Segundos del reloj del ámbito (se congela en pausa).</param>
        void Sample(float now);
    }
}
