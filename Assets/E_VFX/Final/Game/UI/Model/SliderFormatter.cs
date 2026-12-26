// VFXFinal · WP-26 · contrato v2-SP
using System.Globalization;
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Escribe el valor de un deslizador. Cultura invariable: el panel se ve igual en cualquier Windows.</summary>
    public static class SliderFormatter
    {
        public static string Format(SliderFormat format, float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return "-";
            }

            CultureInfo c = CultureInfo.InvariantCulture;
            switch (format)
            {
                case SliderFormat.Percent:
                    return Mathf.RoundToInt(value * 100f).ToString(c) + " %";
                case SliderFormat.Meters:
                    return Mathf.RoundToInt(value).ToString(c) + " m";
                case SliderFormat.Count:
                    return Mathf.RoundToInt(value).ToString(c);
                default:
                    return value.ToString("0.0", c);
            }
        }
    }
}
