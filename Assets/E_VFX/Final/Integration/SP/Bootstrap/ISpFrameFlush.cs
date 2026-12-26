// VFXFinal · WP-13 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Algo que junta avisos del juego durante el cuadro y los publica al final (en <c>LateUpdate</c> de
    /// <see cref="SpBridgeHost"/>, mismo cuadro). Hace falta cuando el juego publica antes de terminar de cambiar su
    /// estado (por ejemplo <c>ObstacleMarker.Golpeado</c> antes de restar la vida, o <c>MeleeAttackEvent</c> después del
    /// daño que causó).
    /// </summary>
    public interface ISpFrameFlush
    {
        /// <param name="now">Segundos del reloj del ámbito.</param>
        void Flush(float now);
    }
}
