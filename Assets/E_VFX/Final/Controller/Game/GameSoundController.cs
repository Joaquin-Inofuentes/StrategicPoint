// VFXFinal · WP-15 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller
{
    /// <summary>Un bucle de ambiente que acompaña a un tramo del nivel.</summary>
    [Serializable]
    public struct SegmentAmbience
    {
        [Tooltip("Tramo en el que suena.")]
        public LevelTheme Theme;

        [Tooltip("Bucle (WindLoop, AshWind, RainLoop...).")]
        public SoundId Sound;

        [Tooltip("Volumen (0..1).")]
        [Range(0f, 1f)]
        public float Volume01;

        public SegmentAmbience(LevelTheme theme, SoundId sound, float volume01)
        {
            Theme = theme;
            Sound = sound;
            Volume01 = volume01;
        }
    }

    /// <summary>
    /// Ajustes de <see cref="GameSoundController"/>. Para valores iniciales usar <see cref="CreateDefault"/>
    /// (un struct en cero no pone ningún ambiente).
    /// </summary>
    [Serializable]
    public struct GameSoundSettings
    {
        [Tooltip("Ambiente por tramo. Un tramo puede tener varios bucles.")]
        public SegmentAmbience[] Ambience;

        public GameSoundSettings(SegmentAmbience[] ambience)
        {
            Ambience = ambience;
        }

        /// <summary>Viento en bosque y ruta, ceniza en la ciudad (valores de diseño, a confirmar en el juego).</summary>
        public static GameSoundSettings CreateDefault()
        {
            return new GameSoundSettings(new[]
            {
                new SegmentAmbience(LevelTheme.Forest, SoundId.WindLoop, 0.8f),
                new SegmentAmbience(LevelTheme.Road, SoundId.WindLoop, 0.7f),
                new SegmentAmbience(LevelTheme.City, SoundId.AshWind, 0.8f),
            });
        }
    }

    /// <summary>
    /// Sonidos sin efecto dueño (contrato v2-SP, 5): el sonido propio de un efecto lo publica su controller, así que acá
    /// sólo queda el ambiente del tramo. Al cambiar el tramo (<see cref="LevelSegmentChanged"/>) corta los bucles que ya
    /// no corresponden y arranca los del tramo nuevo, como <see cref="SoundLoopCue"/> con clave
    /// <see cref="AmbienceKeyBase"/> + el SoundId (una por sonido: no se duplican al cambiar entre tramos que comparten
    /// viento). El volumen final lo da el banco (regla del sonido) por el de la cue.
    /// </summary>
    public sealed class GameSoundController : ControllerBase
    {
        /// <summary>Base de las claves de bucle de ambiente (el SoundId se suma): fuera del rango de los EntityId de objetos.</summary>
        public const int AmbienceKeyBase = 0x56464100;

        private readonly SegmentAmbience[] _ambience;
        private readonly List<SegmentAmbience> _active = new List<SegmentAmbience>();

        public GameSoundController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, GameSoundSettings settings)
            : base(domain, cues, clock, log)
        {
            _ambience = settings.Ambience ?? new SegmentAmbience[0];
            On<LevelSegmentChanged>(OnSegmentChanged);
        }

        /// <summary>Clave del bucle de ambiente de un sonido.</summary>
        public static int KeyOf(SoundId sound)
        {
            return AmbienceKeyBase + (int)sound;
        }

        private void OnSegmentChanged(in LevelSegmentChanged fact)
        {
            // Cortar lo que ya no está en el tramo nuevo.
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (!Wanted(fact.Current, _active[i].Sound))
                {
                    Publish(_active[i].Sound, false, 0f);
                    _active.RemoveAt(i);
                }
            }

            // Arrancar o actualizar lo del tramo nuevo.
            for (int i = 0; i < _ambience.Length; i++)
            {
                SegmentAmbience wanted = _ambience[i];
                if (wanted.Theme != fact.Current || wanted.Sound == SoundId.None)
                {
                    continue;
                }

                int at = IndexActive(wanted.Sound);
                if (at >= 0 && Mathf.Abs(_active[at].Volume01 - wanted.Volume01) < 0.01f)
                {
                    continue;
                }

                Publish(wanted.Sound, true, wanted.Volume01);
                if (at >= 0)
                {
                    _active[at] = wanted;
                }
                else
                {
                    _active.Add(wanted);
                }
            }
        }

        private bool Wanted(LevelTheme theme, SoundId sound)
        {
            for (int i = 0; i < _ambience.Length; i++)
            {
                if (_ambience[i].Theme == theme && _ambience[i].Sound == sound)
                {
                    return true;
                }
            }

            return false;
        }

        private int IndexActive(SoundId sound)
        {
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i].Sound == sound)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Publish(SoundId sound, bool on, float volume01)
        {
            var cue = new SoundLoopCue(sound, KeyOf(sound), Vector3.zero, on, volume01);
            Cues.Publish(in cue);
        }

        protected override void OnDispose()
        {
            for (int i = 0; i < _active.Count; i++)
            {
                Publish(_active[i].Sound, false, 0f);
            }

            _active.Clear();
        }
    }
}
