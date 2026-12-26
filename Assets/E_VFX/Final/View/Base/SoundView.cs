// VFXFinal · WP-14 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// <see cref="SoundCue"/> -> un <see cref="AudioSource"/> de un pool propio (tamaño <see cref="SoundTable.MaxVoices"/>)
    /// en la posición del cue, con el clip, volumen y tono de la <see cref="SoundTable"/> multiplicados por los del cue.
    /// <list type="bullet">
    /// <item>Sin tabla, sin fila para ese Id o sin clip: no hace nada (ni avisa por cue).</item>
    /// <item>Las voces son hijos "Voz" de esta vista, creados la primera vez que hacen falta. Con todas sonando, se
    /// reusa la que arrancó primero.</item>
    /// <item>La variación de tono sale de <c>Context.Random</c> (determinista por semilla).</item>
    /// <item><see cref="OnReset"/> y <see cref="OnUnbind"/> cortan todo lo que suena.</item>
    /// </list>
    /// </summary>
    public sealed class SoundView : CueViewBehaviour
    {
        [Tooltip("Tabla de sonidos. Sin asignar: la vista no suena.")]
        [SerializeField]
        private SoundTable table;

        private readonly List<Voice> _voices = new List<Voice>();

        /// <summary>Sonidos que llegó a reproducir desde el último enlace (para tests).</summary>
        public int PlayedCount { get; private set; }

        /// <summary>Voces creadas.</summary>
        public int VoiceCount => _voices.Count;

        /// <summary>Asigna la tabla (para builders y tests).</summary>
        public void SetTable(SoundTable value)
        {
            table = value;
        }

        protected override void OnBind()
        {
            PlayedCount = 0;
            Listen<SoundCue>(OnSound);
        }

        protected override void OnReset()
        {
            StopAll();
        }

        protected override void OnUnbind()
        {
            StopAll();
        }

        private void OnSound(in SoundCue cue)
        {
            if (table == null || cue.Id == SoundId.None || !table.TryGet(cue.Id, out SoundEntry entry) || entry.Clip == null)
            {
                return;
            }

            AudioSource source = NextVoice(out int index);
            if (source == null)
            {
                return;
            }

            float pitch = (entry.Pitch > 0f ? entry.Pitch : 1f) * (cue.Pitch > 0f ? cue.Pitch : 1f);
            if (entry.PitchVariation > 0f && Context.Random != null)
            {
                pitch *= 1f + Context.Random.Range(-entry.PitchVariation, entry.PitchVariation);
            }

            Transform voiceTransform = source.transform;
            voiceTransform.position = cue.Position;
            source.clip = entry.Clip;
            source.volume = Mathf.Clamp01(entry.Volume * Mathf.Clamp01(cue.Volume01));
            source.pitch = pitch;
            source.spatialBlend = Mathf.Clamp01(entry.SpatialBlend);
            source.minDistance = entry.MinDistance > 0f ? entry.MinDistance : 1f;
            source.maxDistance = entry.MaxDistance > source.minDistance ? entry.MaxDistance : source.minDistance + 1f;
            source.loop = false;
            source.Play();
            _voices[index] = new Voice(source, Context.Clock.Time);
            PlayedCount++;
        }

        private AudioSource NextVoice(out int index)
        {
            index = -1;
            float oldest = float.MaxValue;
            for (int i = 0; i < _voices.Count; i++)
            {
                Voice voice = _voices[i];
                if (voice.Source == null)
                {
                    _voices[i] = new Voice(CreateSource(), 0f);
                    index = i;
                    return _voices[i].Source;
                }

                if (!voice.Source.isPlaying)
                {
                    index = i;
                    return voice.Source;
                }

                if (voice.StartedAt < oldest)
                {
                    oldest = voice.StartedAt;
                    index = i;
                }
            }

            if (_voices.Count < table.MaxVoices)
            {
                _voices.Add(new Voice(CreateSource(), 0f));
                index = _voices.Count - 1;
                return _voices[index].Source;
            }

            if (index < 0)
            {
                return null;
            }

            AudioSource stolen = _voices[index].Source;
            stolen.Stop();
            return stolen;
        }

        private AudioSource CreateSource()
        {
            var voice = new GameObject("Voz");
            voice.transform.SetParent(transform, false);
            AudioSource source = voice.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            return source;
        }

        private void StopAll()
        {
            for (int i = 0; i < _voices.Count; i++)
            {
                AudioSource source = _voices[i].Source;
                if (source != null)
                {
                    source.Stop();
                    source.clip = null;
                }
            }
        }

        private readonly struct Voice
        {
            public readonly AudioSource Source;
            public readonly float StartedAt;

            public Voice(AudioSource source, float startedAt)
            {
                Source = source;
                StartedAt = startedAt;
            }
        }
    }
}
