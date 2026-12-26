// VFXFinal · G2a (Integrador) · contrato v2-SP: puerto aditivo aprobado por el coordinador (pedido 2 de WP-14)
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Escala del temblor de pantalla elegida por el jugador (accesibilidad, 0 a 1). La implementa el servicio de ajustes
    /// (assembly Settings, WP-14) y la lee el controller que consume <c>CameraShakeCue</c>, que la multiplica sobre la
    /// amplitud de cada temblor (0 = sin temblor). Se consulta en cada temblor: no debe asignar memoria.
    /// </summary>
    public interface IScreenShakeScale
    {
        /// <summary>Escala del temblor, de 0 (apagado) a 1 (el de diseño).</summary>
        float ShakeScale { get; }
    }
}