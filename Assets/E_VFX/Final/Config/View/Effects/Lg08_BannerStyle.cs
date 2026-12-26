// VFXFinal · WP-24 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Estilo de una clase de cartel de LG-08 (inicio, cumplida, fallida): colores de la banda y de la cinta, título,
    /// tiempo de lectura y si lleva cámara lenta. Los colores son de pantalla (sin HDR, componentes hasta 1: sin bloom).
    /// Para valores iniciales usar <see cref="ForStart"/>, <see cref="ForComplete"/> o <see cref="ForFailed"/>.
    /// </summary>
    [Serializable]
    public struct Lg08_BannerStyle
    {
        [Tooltip("Título de la cinta.")]
        public string Title;

        [Tooltip("Color de la banda que cruza la pantalla.")]
        public Color BandColor;

        [Tooltip("Color del centro de la banda (más claro).")]
        public Color CoreColor;

        [Tooltip("Ancho de la banda en unidades de pantalla (1 = el alto de la pantalla).")]
        [Range(0.05f, 0.6f)]
        public float BandWidth;

        [Tooltip("Color de la tela de la cinta.")]
        public Color RibbonColor;

        [Tooltip("Color de los ribetes de arriba y abajo de la cinta.")]
        public Color TrimColor;

        [Tooltip("Color del texto.")]
        public Color TextColor;

        [Tooltip("Segundos (del efecto) que la cinta queda quieta para leerla.")]
        [Range(0.5f, 10f)]
        public float HoldSeconds;

        [Tooltip("Con cámara lenta local del efecto (sólo misión cumplida por defecto).")]
        public bool SlowMotion;

        [Tooltip("Mostrar el resumen (tiempo, bajas, tiros a la cabeza, puntaje). Si no, sólo el nombre de la misión.")]
        public bool ShowSummary;

        public Lg08_BannerStyle(string title, Color bandColor, Color coreColor, float bandWidth, Color ribbonColor, Color trimColor,
            Color textColor, float holdSeconds, bool slowMotion, bool showSummary)
        {
            Title = title;
            BandColor = bandColor;
            CoreColor = coreColor;
            BandWidth = bandWidth;
            RibbonColor = ribbonColor;
            TrimColor = trimColor;
            TextColor = textColor;
            HoldSeconds = holdSeconds;
            SlowMotion = slowMotion;
            ShowSummary = showSummary;
        }

        /// <summary>Cartel de inicio: banda fina verde oliva, cinta oscura, sin cámara lenta, sólo el nombre.</summary>
        public static Lg08_BannerStyle ForStart()
        {
            return new Lg08_BannerStyle("NUEVA MISIÓN", new Color(0.55f, 0.66f, 0.42f, 1f), new Color(0.86f, 0.92f, 0.78f, 1f), 0.12f,
                new Color(0.16f, 0.2f, 0.14f, 0.92f), new Color(0.55f, 0.66f, 0.42f, 1f), new Color(0.92f, 0.95f, 0.88f, 1f), 2.2f, false, false);
        }

        /// <summary>Misión cumplida: banda dorada ancha, cinta dorada con ribete claro, cámara lenta y resumen.</summary>
        public static Lg08_BannerStyle ForComplete()
        {
            return new Lg08_BannerStyle("MISIÓN CUMPLIDA", new Color(1f, 0.74f, 0.2f, 1f), new Color(1f, 0.95f, 0.72f, 1f), 0.24f,
                new Color(0.78f, 0.56f, 0.12f, 0.95f), new Color(1f, 0.9f, 0.55f, 1f), new Color(0.13f, 0.09f, 0.02f, 1f), 3.6f, true, true);
        }

        /// <summary>Misión fallida: banda roja, cinta bordó, sin cámara lenta, sólo el nombre.</summary>
        public static Lg08_BannerStyle ForFailed()
        {
            return new Lg08_BannerStyle("MISIÓN FALLIDA", new Color(0.86f, 0.14f, 0.1f, 1f), new Color(1f, 0.55f, 0.45f, 1f), 0.2f,
                new Color(0.42f, 0.06f, 0.05f, 0.95f), new Color(0.86f, 0.25f, 0.2f, 1f), new Color(1f, 0.9f, 0.86f, 1f), 3f, false, false);
        }
    }
}
