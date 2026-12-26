// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Settings;
using global::SP.UI;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Calidad gráfica del juego → nivel automático del servicio de ajustes (WP-14, PEDIDOS de W14 punto 3): al armar y
    /// en cada <c>AjustesDeJuego.GraficosCambiaron</c> (<c>UI/AjustesDeJuego.Graficos.cs:18</c>; sale en <c>:50</c>,
    /// <c>:92</c> y <c>:102</c>) lee <c>CalidadActual</c> (<c>:37</c>: 0 baja, 1 media, 2 alta) y llama a
    /// <c>SettingsService.SetAutomaticLevel</c>. Si el jugador eligió un perfil fijo en nuestro panel, el servicio lo
    /// respeta. No escribe nada del juego: la escala de render y el MSAA siguen siendo de <c>AjustesDeJuego</c> (I-4).
    /// <c>Loc.Cambio</c> no se escucha acá: el idioma lo resuelve <c>UI/SpTextProvider</c> (WP-26).
    /// </summary>
    public sealed class SpSettingsAdapter : IDisposable
    {
        private readonly SettingsService _settings;

        public SpSettingsAdapter(SettingsService settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            AjustesDeJuego.GraficosCambiaron += OnGraphicsChanged;
            OnGraphicsChanged();
        }

        public void Dispose()
        {
            AjustesDeJuego.GraficosCambiaron -= OnGraphicsChanged;
        }

        /// <summary>Calidad del juego (0..2) → nivel del servicio (Baja, Media, Alta).</summary>
        public static QualityProfile LevelFor(int gameQuality)
        {
            if (gameQuality <= 0)
            {
                return QualityProfile.Low;
            }

            return gameQuality == 1 ? QualityProfile.Medium : QualityProfile.High;
        }

        private void OnGraphicsChanged()
        {
            _settings.SetAutomaticLevel(LevelFor(AjustesDeJuego.CalidadActual));
        }
    }
}
