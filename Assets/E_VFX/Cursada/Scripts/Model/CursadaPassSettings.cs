// VFXFinal · WP-28 · efectos de cursada (U-03)
namespace DaVinci.VFXFinal.Cursada.Model
{
    /// <summary>
    /// Ajustes de las dos pasadas de pantalla completa de la cursada (Pixelado y Dither). Los extremos salen de los
    /// materiales originales de la cursada (<c>Post_pixel.mat</c>: _pixels 1024; <c>Post_DitherEffect.mat</c>:
    /// _ColorResolucion 30, _DhiterSpread 0,01) y de los rangos de los grafos (_ColorResolucion 30..300).
    /// </summary>
    public sealed class CursadaPassSettings
    {
        /// <summary>Celdas por eje del pixelado con intensidad 0 (casi sin efecto).</summary>
        public float PixelsOff = 1024f;

        /// <summary>Celdas por eje del pixelado con intensidad 1.</summary>
        public float PixelsFull = 140f;

        /// <summary>Niveles de color del dither con intensidad 0.</summary>
        public float DitherResolutionOff = 300f;

        /// <summary>Niveles de color del dither con intensidad 1 (el valor del material de la cursada).</summary>
        public float DitherResolutionFull = 7f;

        /// <summary>Dispersión del dither con intensidad 1 (el valor del material de la cursada).</summary>
        public float DitherSpreadFull = 0.08f;

        /// <summary>Velocidad con que la intensidad mostrada alcanza a la pedida, en unidades por segundo (0 = salta).</summary>
        public float SmoothSpeed = 3f;

        /// <summary>Intensidad base del pulso de dither al recibir daño el jugador (se suma lo perdido de vida).</summary>
        public float DamagePulseBase = 0.35f;

        /// <summary>Segundos que sostiene el pulso de dither antes de apagarlo.</summary>
        public float DamagePulseSeconds = 1.3f;

        /// <summary>Intensidad del pixelado cuando cae el jugador o se pierde la misión.</summary>
        public float DefeatPixelAmount = 0.85f;

        /// <summary>Vida perdida de un golpe (0..1) a partir de la cual además hay un pulso de pixelado.</summary>
        public float HeavyDamage01 = 0.25f;

        /// <summary>Intensidad del pixelado de golpe fuerte y de objetivo cumplido.</summary>
        public float PulsePixelAmount = 1f;

        /// <summary>Segundos del pulso de pixelado.</summary>
        public float PixelPulseSeconds = 1.1f;

        /// <summary>Intensidad y segundos del dither al ganar la partida (la toma final).</summary>
        public float WinDitherAmount = 0.7f;
        public float WinDitherSeconds = 2.5f;

        /// <summary>Tope del pulso de dither por daño.</summary>
        public float DamagePulseMax = 1f;

        /// <summary>Segundos mínimos entre dos pulsos por daño (0 = sin espera). Bajo fuego sostenido la imagen queda limpia.</summary>
        public float DamagePulseCooldown;

        /// <summary>Pulso de pixelado por golpe fuerte y por objetivo cumplido (la derrota pixela siempre).</summary>
        public bool EventPixelPulses = true;

        public static CursadaPassSettings CreateDefault()
        {
            return new CursadaPassSettings();
        }
    }
}
