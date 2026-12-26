// VFXFinal · WP-15 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Audio;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Sumidero falso: anota todo lo que le piden. Los clips son null (no hay motor): importa cuántos y con qué datos.</summary>
    internal sealed class FakeAudioSink : IAudioSink
    {
        internal struct Shot
        {
            public AudioClip Clip;
            public Vector3 Position;
            public AudioChannel Channel;
            public AudioSpatial Spatial;
            public float Volume;
            public float Pitch;
            public float Priority;
        }

        internal struct Loop
        {
            public int Key;
            public Vector3 Position;
            public AudioChannel Channel;
            public float Volume;
        }

        public readonly List<Shot> Shots = new List<Shot>();
        public readonly List<Loop> LoopCalls = new List<Loop>();
        public readonly HashSet<int> LiveLoops = new HashSet<int>();
        public int StopLoopCalls;
        public int StopAllCalls;
        public bool Accept = true;

        public bool PlayOneShot(AudioClip clip, Vector3 position, AudioChannel channel, AudioSpatial spatial, float volume01,
            float pitch, float priority01)
        {
            if (!Accept)
            {
                return false;
            }

            Shots.Add(new Shot
            {
                Clip = clip, Position = position, Channel = channel, Spatial = spatial, Volume = volume01, Pitch = pitch,
                Priority = priority01,
            });
            return true;
        }

        public void SetLoop(int key, AudioClip clip, Vector3 position, AudioChannel channel, float volume01)
        {
            LoopCalls.Add(new Loop { Key = key, Position = position, Channel = channel, Volume = volume01 });
            LiveLoops.Add(key);
        }

        public void StopLoop(int key)
        {
            StopLoopCalls++;
            LiveLoops.Remove(key);
        }

        public void StopAllLoops()
        {
            StopAllCalls++;
            LiveLoops.Clear();
        }
    }

    /// <summary>Banco en memoria con reglas armadas a mano o a partir del plan (clips null, nada de motor).</summary>
    internal sealed class FakeSoundBank : ISoundBank
    {
        private readonly Dictionary<SoundId, SoundRule> _rules = new Dictionary<SoundId, SoundRule>();

        public int MaxTotalVoices { get; set; } = 12;

        public int MaxLoops { get; set; } = 8;

        public FakeSoundBank Add(SoundRule rule)
        {
            _rules[rule.Id] = rule;
            return this;
        }

        public bool TryGet(SoundId id, out SoundRule rule)
        {
            return _rules.TryGetValue(id, out rule);
        }

        /// <summary>Regla con <paramref name="variants"/> clips (null) de <paramref name="length"/> segundos cada uno.</summary>
        public static SoundRule Rule(SoundId id, int variants, float length = 1f)
        {
            var lengths = new float[variants];
            for (int i = 0; i < variants; i++)
            {
                lengths[i] = length;
            }

            return new SoundRule { Id = id, Clips = new AudioClip[variants], Lengths = lengths, MaxSimultaneous = 0 };
        }

        /// <summary>Banco de un perfil del plan, con clips null y la duración de <paramref name="length"/> en todos.</summary>
        public static FakeSoundBank FromPlan(SoundBankProfile profile, float length = 1f)
        {
            var bank = new FakeSoundBank();
            SoundRule[] rules = SoundBankPlan.CreateRules(profile, null, null);
            for (int i = 0; i < rules.Length; i++)
            {
                if (rules[i].Clips.Length > 0)
                {
                    rules[i].Clips = new AudioClip[rules[i].Clips.Length];
                    rules[i].Lengths = new float[rules[i].Clips.Length];
                    for (int c = 0; c < rules[i].Lengths.Length; c++)
                    {
                        rules[i].Lengths[c] = length;
                    }
                }

                bank.Add(rules[i]);
            }

            return bank;
        }
    }
}
