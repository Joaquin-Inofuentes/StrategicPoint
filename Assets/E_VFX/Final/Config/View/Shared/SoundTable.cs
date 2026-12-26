// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Un sonido de la tabla. Para valores iniciales usar <see cref="Create"/> (un struct en cero no suena).</summary>
    [Serializable]
    public struct SoundEntry
    {
        [Tooltip("Sonido que resuelve esta fila.")]
        public SoundId Id;

        [Tooltip("Clip. Sin clip, el sonido no hace nada.")]
        public AudioClip Clip;

        [Tooltip("Volumen base (0..1); se multiplica por el del SoundCue.")]
        [Range(0f, 1f)]
        public float Volume;

        [Tooltip("Tono base (1 = normal); se multiplica por el del SoundCue.")]
        [Min(0.01f)]
        public float Pitch;

        [Tooltip("Variación aleatoria de tono, +- esta fracción (0 = siempre igual).")]
        [Range(0f, 0.5f)]
        public float PitchVariation;

        [Tooltip("0 = 2D (se oye igual en todos lados), 1 = 3D (se atenúa con la distancia).")]
        [Range(0f, 1f)]
        public float SpatialBlend;

        [Tooltip("Distancia (m) hasta la que se oye a volumen pleno.")]
        [Min(0.01f)]
        public float MinDistance;

        [Tooltip("Distancia (m) a partir de la cual ya no se atenúa más.")]
        [Min(0.01f)]
        public float MaxDistance;

        public SoundEntry(SoundId id, AudioClip clip, float volume, float pitch, float pitchVariation, float spatialBlend, float minDistance, float maxDistance)
        {
            Id = id;
            Clip = clip;
            Volume = volume;
            Pitch = pitch;
            PitchVariation = pitchVariation;
            SpatialBlend = spatialBlend;
            MinDistance = minDistance;
            MaxDistance = maxDistance;
        }

        /// <summary>Volumen 1, tono 1, sin variación, 3D, de 2 a 60 m.</summary>
        public static SoundEntry Create(SoundId id, AudioClip clip)
        {
            return new SoundEntry(id, clip, 1f, 1f, 0f, 1f, 2f, 60f);
        }
    }

    /// <summary>
    /// Tabla <see cref="SoundId"/> -> clip, volumen y tono, que usa <c>SoundView</c>. La genera el builder de audio
    /// (WP-16c) en <c>Data/</c>. <see cref="MaxVoices"/> es el tamaño del pool de <c>AudioSource</c> de la vista.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Config/Tabla de sonidos", fileName = "SoundTable")]
    public sealed class SoundTable : ScriptableObject
    {
        /// <summary>Valor por defecto de <see cref="MaxVoices"/>.</summary>
        public const int DefaultMaxVoices = 8;

        [Tooltip("Una fila por sonido. Si un Id se repite, vale la primera fila.")]
        [SerializeField]
        private SoundEntry[] entries = Array.Empty<SoundEntry>();

        [Tooltip("Sonidos simultáneos como máximo (tamaño del pool de AudioSource). Lleno: se reusa el más viejo.")]
        [Min(1)]
        [SerializeField]
        private int maxVoices = DefaultMaxVoices;

        /// <summary>Filas de la tabla.</summary>
        public IReadOnlyList<SoundEntry> Entries => entries ?? Array.Empty<SoundEntry>();

        /// <summary>Voces simultáneas (mínimo 1).</summary>
        public int MaxVoices => maxVoices > 0 ? maxVoices : 1;

        /// <summary>Busca la fila de ese sonido. No asigna memoria.</summary>
        public bool TryGet(SoundId id, out SoundEntry entry)
        {
            if (entries != null)
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    if (entries[i].Id == id)
                    {
                        entry = entries[i];
                        return true;
                    }
                }
            }

            entry = default;
            return false;
        }

        /// <summary>Reemplaza las filas (para builders de editor y tests).</summary>
        public void SetEntries(SoundEntry[] newEntries)
        {
            entries = newEntries ?? Array.Empty<SoundEntry>();
        }

        /// <summary>Cambia la cantidad de voces (para builders de editor y tests).</summary>
        public void SetMaxVoices(int voices)
        {
            maxVoices = voices > 0 ? voices : 1;
        }
    }
}
