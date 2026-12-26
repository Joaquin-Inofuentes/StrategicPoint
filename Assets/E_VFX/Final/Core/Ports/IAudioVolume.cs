// VFXFinal · G2a (Integrador) · contrato v2-SP: puerto aditivo aprobado por el coordinador (pedido 1 de WP-14)
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Volumen general de los sonidos propios (0 a 1). Lo implementa el servicio de ajustes (assembly Settings, WP-14)
    /// y lo lee el servicio de sonido (assembly Audio, WP-15), que no ve Settings: se multiplica sobre el volumen de cada
    /// voz y de cada bucle. No pasa por la tabla de escaladores porque la compuerta sólo la consulta con intensidad
    /// distinta de 1. Se consulta al reproducir: no debe asignar memoria.
    /// </summary>
    public interface IAudioVolume
    {
        /// <summary>Volumen general de lo nuestro, de 0 (mudo) a 1 (el de diseño).</summary>
        float MasterVolume { get; }
    }
}