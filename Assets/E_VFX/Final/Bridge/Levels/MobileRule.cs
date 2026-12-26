// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Qué hace un efecto con la calidad Mobile de StrategicPoint (<c>Mobile_RPAsset</c>: sin textura de profundidad ni
    /// opaca): <c>Same</c> = igual; <c>Reduced</c> = encendido con el factor de la fila (partículas, pasadas); <c>Off</c> =
    /// apagado porque su grafo lee la profundidad o el color de la escena (o usa calcomanías de URP).
    /// </summary>
    public enum MobileRule
    {
        Same = 0,
        Reduced = 1,
        Off = 2,
    }
}
