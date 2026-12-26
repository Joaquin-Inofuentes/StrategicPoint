// VFXFinal · WP-15 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Audio
{
    /// <summary>
    /// Regla de un <see cref="SoundId"/> en el banco (anexo E SP, 4.1): qué clips tiene (variantes), cómo suena y qué
    /// límites respeta. Es dato puro: la serializa <see cref="SoundBankAsset"/> y la arma <see cref="SoundBankPlan"/>.
    /// </summary>
    [Serializable]
    public sealed class SoundRule
    {
        [Tooltip("Sonido que resuelve esta regla.")]
        public SoundId Id;

        [Tooltip("Apagada por datos: el cue no suena y no se usa el respaldo (el juego ya tiene su sonido nativo).")]
        public bool Enabled = true;

        [Tooltip("Variantes. Se elige una al azar sin repetir la anterior. Vacío: se usa el respaldo.")]
        public AudioClip[] Clips = new AudioClip[0];

        [Tooltip("Duración de cada variante en segundos (misma cantidad que Clips). Opcional: sin dato se lee del clip.")]
        public float[] Lengths = new float[0];

        [Tooltip("Volumen base (0..1); se multiplica por el del cue.")]
        [Range(0f, 1f)]
        public float Volume = 1f;

        [Tooltip("Tono base (1 = normal); se multiplica por el del cue.")]
        [Min(0.01f)]
        public float Pitch = 1f;

        [Tooltip("Variación aleatoria de tono, +- esta fracción.")]
        [Range(0f, 0.5f)]
        public float PitchVariation;

        [Tooltip("Segundos mínimos entre dos disparos de este sonido (0 = sin enfriamiento).")]
        [Min(0f)]
        public float Cooldown;

        [Tooltip("Voces de este sonido que pueden sonar a la vez (0 = sin límite propio).")]
        [Min(0)]
        public int MaxSimultaneous = 4;

        [Tooltip("Canal del juego por el que sale.")]
        public AudioChannel Channel = AudioChannel.Sfx;

        [Tooltip("Perfil espacial.")]
        public AudioSpatial Spatial = AudioSpatial.Default3D;

        [Tooltip("1 = no se le puede robar la voz.")]
        [Range(0f, 1f)]
        public float Priority01 = 0.5f;

        [Tooltip("Es un bucle (se pide con SoundLoopCue).")]
        public bool Loop;

        [Tooltip("Si no tiene clips propios, suena el de este otro sonido (None = nada).")]
        public SoundId FallbackId;

        [Tooltip("Multiplicador de tono cuando suena el respaldo (para bajar de tono un clip prestado).")]
        [Min(0.01f)]
        public float FallbackPitch = 1f;

        [Tooltip("Multiplicador de volumen cuando suena el respaldo.")]
        [Range(0f, 1f)]
        public float FallbackVolume = 1f;

        [Tooltip("Nota de diseño (de dónde sale el sonido, qué falta).")]
        public string Note;

        /// <summary>Cantidad de variantes propias.</summary>
        public int ClipCount => Clips == null ? 0 : Clips.Length;

        /// <summary>Duración de la variante <paramref name="index"/> en segundos (0 si no se sabe).</summary>
        public float LengthOf(int index)
        {
            if (Lengths != null && index >= 0 && index < Lengths.Length && Lengths[index] > 0f)
            {
                return Lengths[index];
            }

            if (Clips != null && index >= 0 && index < Clips.Length)
            {
                AudioClip clip = Clips[index];
                if (!ReferenceEquals(clip, null) && clip != null)
                {
                    return clip.length;
                }
            }

            return 0f;
        }
    }
}
