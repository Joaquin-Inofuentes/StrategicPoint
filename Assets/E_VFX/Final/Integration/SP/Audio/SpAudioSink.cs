// VFXFinal · WP-15 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues.Ports;
using global::SP.Presentation;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Audio
{
    /// <summary>
    /// <see cref="IAudioSink"/> de StrategicPoint (anexo E SP, 4.1). Los sonidos puntuales van por
    /// <c>AudioDirector.PlayClip</c>: valen los canales del juego (Sfx, Ui, Ambient), sus volúmenes y el maestro, su pool
    /// de voces, la nivelación de picos y el perfil espacial. No crea ningún <c>AudioMixer</c>.
    /// <para>
    /// El director no tiene bucles, así que cada bucle es un <c>AudioSource</c> propio (hijo de <c>VFXF_AudioLoops</c>)
    /// cuyo volumen es el del servicio por la ganancia del canal del juego. El puente llama a <see cref="RefreshGains"/>
    /// (una vez por segundo alcanza, o al cambiar los ajustes) para que bajar el volumen en Opciones también baje los
    /// bucles que ya suenan. Los bucles de ambiente son 2D; los demás, 3D con el perfil base del juego.
    /// </para>
    /// Se crea y se libera desde <c>Bootstrap/</c>; no es un singleton.
    /// </summary>
    public sealed class SpAudioSink : IAudioSink, IDisposable
    {
        private sealed class LoopVoice
        {
            public int Key;
            public AudioSource Source;
            public AudioChannel Channel;
            public float Volume01;
        }

        private readonly List<LoopVoice> _loops = new List<LoopVoice>();
        private GameObject _root;

        /// <summary>Bucles activos.</summary>
        public int LoopCount => _loops.Count;

        public bool PlayOneShot(AudioClip clip, Vector3 position, AudioChannel channel, AudioSpatial spatial,
            float volume01, float pitch, float priority01)
        {
            AudioDirector director = AudioDirector.Instance;
            if (director == null || clip == null)
            {
                return false;
            }

            return director.PlayClip(clip, position, volume01, priority01, SpAudioMapping.ToChannel(channel),
                SpAudioMapping.ToProfile(spatial), pitch);
        }

        public void SetLoop(int key, AudioClip clip, Vector3 position, AudioChannel channel, float volume01)
        {
            if (clip == null)
            {
                return;
            }

            LoopVoice voice = Find(key);
            if (voice == null)
            {
                AudioSource source = CreateSource(key);
                if (source == null)
                {
                    return;
                }

                voice = new LoopVoice { Key = key, Source = source };
                _loops.Add(voice);
            }

            AudioSource audio = voice.Source;
            voice.Channel = channel;
            voice.Volume01 = Mathf.Clamp01(volume01);
            bool ambient = channel == AudioChannel.Ambient;
            audio.transform.position = ambient ? Vector3.zero : position;
            audio.spatialBlend = ambient ? 0f : 1f;
            PerfilEspacial profile = PerfilEspacial.Base;
            audio.rolloffMode = profile.rolloff;
            audio.minDistance = profile.min;
            audio.maxDistance = profile.max;
            audio.volume = VolumeOf(voice);
            if (audio.clip != clip)
            {
                audio.clip = clip;
            }

            if (!audio.isPlaying)
            {
                audio.loop = true;
                audio.Play();
            }
        }

        public void StopLoop(int key)
        {
            for (int i = 0; i < _loops.Count; i++)
            {
                if (_loops[i].Key == key)
                {
                    Release(_loops[i]);
                    _loops.RemoveAt(i);
                    return;
                }
            }
        }

        public void StopAllLoops()
        {
            for (int i = 0; i < _loops.Count; i++)
            {
                Release(_loops[i]);
            }

            _loops.Clear();
        }

        /// <summary>Reaplica la ganancia del canal del juego a los bucles que suenan (cambio de volumen en Opciones).</summary>
        public void RefreshGains()
        {
            for (int i = 0; i < _loops.Count; i++)
            {
                LoopVoice voice = _loops[i];
                if (voice.Source != null)
                {
                    voice.Source.volume = VolumeOf(voice);
                }
            }
        }

        public void Dispose()
        {
            StopAllLoops();
            if (_root != null)
            {
                UnityEngine.Object.Destroy(_root);
                _root = null;
            }
        }

        private static float VolumeOf(LoopVoice voice)
        {
            return Mathf.Clamp01(voice.Volume01 * AudioDirector.GainFor(SpAudioMapping.ToChannel(voice.Channel)));
        }

        private LoopVoice Find(int key)
        {
            for (int i = 0; i < _loops.Count; i++)
            {
                if (_loops[i].Key == key)
                {
                    return _loops[i];
                }
            }

            return null;
        }

        private AudioSource CreateSource(int key)
        {
            if (_root == null)
            {
                _root = new GameObject("VFXF_AudioLoops");
            }

            var child = new GameObject("VFXF_Loop_" + key);
            child.transform.SetParent(_root.transform, false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            return source;
        }

        private static void Release(LoopVoice voice)
        {
            if (voice.Source == null)
            {
                return;
            }

            voice.Source.Stop();
            voice.Source.clip = null;
            UnityEngine.Object.Destroy(voice.Source.gameObject);
            voice.Source = null;
        }
    }
}
