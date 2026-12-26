// VFXFinal · WP-15 · contrato v2-SP
namespace DaVinci.VFXFinal.Audio
{
    /// <summary>Qué banco se arma: en el juego quedan apagados los sonidos que ya tiene el juego (anexo E SP, 4.2).</summary>
    public enum SoundBankProfile
    {
        /// <summary>Todo encendido (showcase, video).</summary>
        Showcase = 0,

        /// <summary>StrategicPoint: apagados por datos los sonidos que repiten uno nativo.</summary>
        Game = 1,
    }
}
