// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Cómo llega un efecto al juego: <c>Direct</c> = un adaptador o sonda publica el comando y el modelo espejo el
    /// hecho que el controller escucha; <c>Partial</c> = falta una pieza (fuente, objetivo o variante de material) y el
    /// motivo queda escrito en la fila (anexo B SP, 4: 21 directos y 8 parciales).
    /// </summary>
    public enum GameHook
    {
        Direct = 0,
        Partial = 1,
    }
}
