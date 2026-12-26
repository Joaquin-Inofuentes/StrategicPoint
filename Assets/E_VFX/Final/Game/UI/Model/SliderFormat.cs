// VFXFinal · WP-26 · contrato v2-SP
namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Cómo se escribe el valor de un deslizador.</summary>
    public enum SliderFormat
    {
        /// <summary>1 = "100 %".</summary>
        Percent = 0,

        /// <summary>Metros: "60 m".</summary>
        Meters = 1,

        /// <summary>Entero: "120".</summary>
        Count = 2,

        /// <summary>Un decimal: "2.5".</summary>
        Decimal = 3,
    }
}
