// VFXFinal · WP-26 · contrato v2-SP
using DaVinci.VFXFinal.Game.UI;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>Aspecto del panel tomado del juego: los colores y sprites de <c>EstiloDeAjustes</c> y la fuente bélica.</summary>
    public static class SpPanelStyle
    {
        public static OptionsStyle Create()
        {
            var style = OptionsStyle.CreateDefault();
            style.Font = global::SP.Presentation.FuentesBelicas.Para(0);
            style.Rounded = global::SP.UI.EstiloDeAjustes.Redondeado();
            style.Circle = global::SP.UI.EstiloDeAjustes.Circulo();
            style.Card = global::SP.UI.EstiloDeAjustes.FondoTarjeta;
            style.Border = global::SP.UI.EstiloDeAjustes.Borde;
            style.Track = global::SP.UI.EstiloDeAjustes.Pista;
            style.Label = global::SP.UI.EstiloDeAjustes.Etiqueta;
            style.Gold = global::SP.UI.EstiloDeAjustes.Dorado;
            style.Muted = global::SP.UI.EstiloDeAjustes.Atenuado;
            style.ButtonBack = global::SP.UI.EstiloDeAjustes.FondoBoton;
            style.AccentSound = global::SP.UI.EstiloDeAjustes.AcentoSonido;
            style.AccentGeneral = global::SP.UI.EstiloDeAjustes.AcentoInterfaz;
            style.AccentEffect = global::SP.UI.EstiloDeAjustes.AcentoControl;
            style.Chip = global::SP.UI.EstiloDeAjustes.ChipFondo;
            return style;
        }
    }
}
