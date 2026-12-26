// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Aspecto del panel: colores, fuente y sprites. Los valores de fábrica copian los de las pantallas de ajustes de
    /// StrategicPoint; en el juego, <c>SpPanelStyle</c> los reemplaza por los del propio juego.
    /// </summary>
    public sealed class OptionsStyle
    {
        public Font Font;

        /// <summary>Esquinas redondeadas (9-slice). null = rectángulo liso.</summary>
        public Sprite Rounded;

        /// <summary>Círculo. null = cuadrado.</summary>
        public Sprite Circle;

        public Color Backdrop = new Color(0f, 0f, 0f, 0.7f);
        public Color Card = new Color(0.055f, 0.07f, 0.105f, 1f);
        public Color Border = new Color(1f, 0.82f, 0.3f, 0.55f);
        public Color Track = new Color(0.13f, 0.16f, 0.23f, 1f);
        public Color Label = new Color(0.9f, 0.93f, 0.98f, 1f);
        public Color Gold = new Color(1f, 0.82f, 0.3f, 1f);
        public Color Muted = new Color(0.66f, 0.72f, 0.82f, 1f);
        public Color ButtonBack = new Color(0.15f, 0.21f, 0.31f, 1f);
        public Color ButtonActive = new Color(0.24f, 0.36f, 0.56f, 1f);
        public Color Danger = new Color(0.55f, 0.2f, 0.18f, 1f);
        public Color RowStripe = new Color(1f, 1f, 1f, 0.035f);
        public Color AccentEffect = new Color(0.78f, 0.45f, 0.95f, 1f);
        public Color AccentSound = new Color(0.25f, 0.76f, 0.96f, 1f);
        public Color AccentGeneral = new Color(0.36f, 0.86f, 0.52f, 1f);
        public Color ToggleOff = new Color(0.16f, 0.19f, 0.27f, 1f);
        public Color ToggleOn = new Color(0.22f, 0.62f, 0.38f, 1f);
        public Color Chip = new Color(0.03f, 0.04f, 0.07f, 0.9f);

        /// <summary>Fuente integrada de Unity (sirve en 2022 y en Unity 6). El juego pone la suya.</summary>
        public static OptionsStyle CreateDefault()
        {
            var style = new OptionsStyle();
#if UNITY_2022_2_OR_NEWER
            style.Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            style.Font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
            return style;
        }
    }
}
