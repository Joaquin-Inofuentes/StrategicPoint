// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Convivencia con los efectos nativos de StrategicPoint (anexo B SP, 3): <c>Suma</c> = no hay nada parecido (100 %);
    /// <c>Complementa</c> = hay un nativo y el nuestro agrega una capa con intensidad reducida; <c>Cede</c> = el nativo ya lo
    /// hace (apagado en el juego, encendido en el showcase y en el perfil "Cine").
    /// </summary>
    public enum CoexistenceMode
    {
        Suma = 0,
        Complementa = 1,
        Cede = 2,
    }
}
