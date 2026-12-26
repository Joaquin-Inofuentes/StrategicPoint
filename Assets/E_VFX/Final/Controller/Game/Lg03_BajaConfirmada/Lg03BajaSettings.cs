// VFXFinal · WP-21 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Ajustes del controller de la baja confirmada (LG-03, efecto 32). Los serializa el instalador; para valores
    /// iniciales usar <see cref="CreateDefault"/> (un struct en cero se corrige con <see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct Lg03BajaSettings
    {
        [Tooltip("Si la baja trae puntos (ScoreModel o AwardPoints instalados), mostrar los puntos; si no, la distancia en metros.")]
        public bool PreferPoints;

        [Tooltip("Tope del número mostrado: el puntaje se dibuja con tres dígitos de siete segmentos (0..999).")]
        [Range(1, 999)]
        public int MaxValue;

        [Tooltip("Publicar el sonido KillConfirm junto con el cue (el sonido de un efecto lo publica su controller).")]
        public bool PlaySound;

        [Tooltip("Volumen del sonido KillConfirm (0..1); la intensidad del efecto lo escala en la compuerta.")]
        [Range(0f, 1f)]
        public float Volume01;

        [Tooltip("Tono del sonido en una baja normal.")]
        [Range(0.5f, 2f)]
        public float Pitch;

        [Tooltip("Tono del sonido en una baja con tiro a la cabeza (un poco más agudo).")]
        [Range(0.5f, 2f)]
        public float HeadshotPitch;

        public static Lg03BajaSettings CreateDefault()
        {
            return new Lg03BajaSettings
            {
                PreferPoints = true,
                MaxValue = 999,
                PlaySound = true,
                Volume01 = 0.9f,
                Pitch = 1f,
                HeadshotPitch = 1.12f,
            };
        }

        /// <summary>Copia con los valores inválidos (0, negativos, NaN) reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Lg03BajaSettings Resolved()
        {
            Lg03BajaSettings d = CreateDefault();
            Lg03BajaSettings s = this;
            if (s.MaxValue <= 0 || s.MaxValue > 999) s.MaxValue = d.MaxValue;
            if (!(s.Volume01 >= 0f)) s.Volume01 = d.Volume01;
            if (!(s.Pitch > 0f)) s.Pitch = d.Pitch;
            if (!(s.HeadshotPitch > 0f)) s.HeadshotPitch = d.HeadshotPitch;
            s.Volume01 = s.Volume01 > 1f ? 1f : s.Volume01;
            return s;
        }
    }
}
