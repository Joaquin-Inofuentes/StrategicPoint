// VFXFinal · WP-15 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Audio
{
    /// <summary>
    /// Una fila del plan del banco: un <see cref="SoundId"/> con los nombres de sus clips (sin extensión, por
    /// ejemplo <c>VFXF_RifleShot</c>) y sus reglas. Dato puro, sin tipos de motor: se verifica sin Unity.
    /// </summary>
    public sealed class PlannedSound
    {
        public PlannedSound(SoundId id, params string[] clips)
        {
            Id = id;
            Clips = clips ?? new string[0];
        }

        public SoundId Id { get; }

        /// <summary>Nombres de las variantes (archivo sin extensión).</summary>
        public string[] Clips { get; }

        public float Volume { get; set; } = 1f;

        public float Pitch { get; set; } = 1f;

        public float PitchVariation { get; set; }

        public float Cooldown { get; set; }

        public int MaxSimultaneous { get; set; } = 4;

        public AudioChannel Channel { get; set; } = AudioChannel.Sfx;

        public AudioSpatial Spatial { get; set; } = AudioSpatial.Default3D;

        public float Priority01 { get; set; } = 0.5f;

        public bool Loop { get; set; }

        /// <summary>Suena en StrategicPoint (false: el juego ya tiene el suyo, o falta decidir; ver <see cref="Note"/>).</summary>
        public bool GameEnabled { get; set; } = true;

        public SoundId FallbackId { get; set; }

        public float FallbackPitch { get; set; } = 1f;

        public float FallbackVolume { get; set; } = 1f;

        public string Note { get; set; }

        /// <summary>Copia la fila a una regla; <paramref name="clips"/> y <paramref name="lengths"/> ya vienen resueltos.</summary>
        public SoundRule ToRule(SoundBankProfile profile, UnityEngine.AudioClip[] clips, float[] lengths)
        {
            return new SoundRule
            {
                Id = Id,
                Enabled = profile == SoundBankProfile.Showcase || GameEnabled,
                Clips = clips ?? new UnityEngine.AudioClip[0],
                Lengths = lengths ?? new float[0],
                Volume = Volume,
                Pitch = Pitch,
                PitchVariation = PitchVariation,
                Cooldown = Cooldown,
                MaxSimultaneous = MaxSimultaneous,
                Channel = Channel,
                Spatial = Spatial,
                Priority01 = Priority01,
                Loop = Loop,
                FallbackId = FallbackId,
                FallbackPitch = FallbackPitch,
                FallbackVolume = FallbackVolume,
                Note = Note,
            };
        }
    }
}
