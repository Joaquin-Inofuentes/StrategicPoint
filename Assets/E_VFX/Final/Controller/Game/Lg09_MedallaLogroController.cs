// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>Ajustes de <see cref="Lg09_MedallaLogroController"/>. Para valores iniciales usar <see cref="CreateDefault"/>.</summary>
    [Serializable]
    public struct Lg09_MedallaLogroControllerSettings
    {
        /// <summary>2,2 s en pantalla (vista) + 0,2 s de respiro.</summary>
        public const float DefaultSlotSeconds = 2.4f;

        /// <summary>Los doce logros caben en la cola: ninguno se pierde aunque salgan todos juntos.</summary>
        public const int DefaultMaxQueue = 12;

        public const float DefaultVolume01 = 0.9f;
        public const float DefaultBronzePitch = 0.94f;
        public const float DefaultSilverPitch = 1f;
        public const float DefaultGoldPitch = 1.08f;

        [Tooltip("Segundos entre una medalla y la siguiente (deben cubrir el tiempo en pantalla de la vista).")]
        [Min(0.1f)]
        public float SlotSeconds;

        [Tooltip("Medallas que pueden esperar turno; con la cola llena, la nueva se descarta (con aviso en el registro).")]
        [Min(1)]
        public int MaxQueue;

        [Tooltip("Publica el sonido MedalUnlock cuando la medalla sale (pasa por la misma compuerta).")]
        public bool PlaySound;

        [Range(0f, 1f)]
        public float Volume01;

        [Min(0.1f)] public float BronzePitch;
        [Min(0.1f)] public float SilverPitch;
        [Min(0.1f)] public float GoldPitch;

        public static Lg09_MedallaLogroControllerSettings CreateDefault()
        {
            return new Lg09_MedallaLogroControllerSettings
            {
                SlotSeconds = DefaultSlotSeconds,
                MaxQueue = DefaultMaxQueue,
                PlaySound = true,
                Volume01 = DefaultVolume01,
                BronzePitch = DefaultBronzePitch,
                SilverPitch = DefaultSilverPitch,
                GoldPitch = DefaultGoldPitch,
            };
        }

        /// <summary>Copia con los valores no válidos reemplazados por los de defecto.</summary>
        public Lg09_MedallaLogroControllerSettings Resolved()
        {
            Lg09_MedallaLogroControllerSettings r = this;
            if (!(r.SlotSeconds >= 0.1f) || float.IsInfinity(r.SlotSeconds))
            {
                r.SlotSeconds = DefaultSlotSeconds;
            }

            if (r.MaxQueue < 1)
            {
                r.MaxQueue = DefaultMaxQueue;
            }

            if (!(r.Volume01 >= 0f) || r.Volume01 > 1f)
            {
                r.Volume01 = DefaultVolume01;
            }

            r.BronzePitch = ValidPitch(r.BronzePitch, DefaultBronzePitch);
            r.SilverPitch = ValidPitch(r.SilverPitch, DefaultSilverPitch);
            r.GoldPitch = ValidPitch(r.GoldPitch, DefaultGoldPitch);
            return r;
        }

        /// <summary>Tono del sonido para ese nivel.</summary>
        public float PitchFor(MedalTier tier)
        {
            switch (tier)
            {
                case MedalTier.Gold: return GoldPitch;
                case MedalTier.Silver: return SilverPitch;
                default: return BronzePitch;
            }
        }

        private static float ValidPitch(float value, float fallback)
        {
            return value >= 0.1f && !float.IsInfinity(value) ? value : fallback;
        }
    }

    /// <summary>
    /// LG-09 (n° 38): traduce <see cref="AchievementUnlocked"/> (dueño: <c>AchievementModel</c>, WP-11; cada logro una
    /// sola vez por perfil) en <see cref="MedalToastCue"/> y en el sonido <see cref="SoundId.MedalUnlock"/>. Las medallas
    /// esperan turno: si llega un logro mientras otra está en pantalla (<c>SlotSeconds</c> desde la última), entra en
    /// <see cref="Lg09_MedalQueue"/> y sale en el <see cref="Tick"/> en que se libera el lugar; así dos logros seguidos
    /// no se pisan y el sonido suena cuando la medalla aparece. El tiempo sale del reloj del ámbito. Sólo guarda estado de
    /// presentación (la cola y el momento en que se libera el lugar).
    /// </summary>
    public sealed class Lg09_MedallaLogroController : ControllerBase, ITickable
    {
        private readonly Lg09_MedallaLogroControllerSettings _settings;
        private readonly Lg09_MedalQueue _queue;
        private float _freeAt = float.NegativeInfinity;

        public Lg09_MedallaLogroController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Lg09_MedallaLogroControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            _queue = new Lg09_MedalQueue(_settings.MaxQueue);
            On<AchievementUnlocked>(OnUnlocked);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Lg09_MedallaLogroControllerSettings Settings => _settings;

        /// <summary>Medallas esperando turno.</summary>
        public int Pending => _queue.Count;

        /// <summary>Medallas mostradas (cues publicados).</summary>
        public int ShownCount { get; private set; }

        /// <summary>Logros descartados por cola llena.</summary>
        public int DroppedCount { get; private set; }

        /// <summary>Segundo del reloj desde el que la próxima medalla puede salir.</summary>
        public float FreeAt => _freeAt;

        public void Tick(float deltaTime)
        {
            if (_queue.Count > 0 && Clock.Time >= _freeAt && _queue.TryDequeue(out AchievementId id, out MedalTier tier))
            {
                Show(id, tier);
            }
        }

        private void OnUnlocked(in AchievementUnlocked fact)
        {
            int index = (int)fact.Id;
            if (index < 0 || index >= 12)
            {
                Log.Warn("LG-09: logro desconocido " + index + "; no se muestra.");
                return;
            }

            if (_queue.Count == 0 && Clock.Time >= _freeAt)
            {
                Show(fact.Id, fact.Tier);
                return;
            }

            if (_queue.Contains(fact.Id))
            {
                return;
            }

            if (!_queue.TryEnqueue(fact.Id, fact.Tier))
            {
                DroppedCount++;
                Log.Warn("LG-09: cola de medallas llena (" + _queue.Capacity + "); se descarta " + fact.Id + ".");
            }
        }

        private void Show(AchievementId id, MedalTier tier)
        {
            Cues.Publish(new MedalToastCue(id, tier));
            ShownCount++;
            _freeAt = Clock.Time + _settings.SlotSeconds;
            if (_settings.PlaySound && _settings.Volume01 > 0f)
            {
                Cues.Publish(new SoundCue(SoundId.MedalUnlock, Vector3.zero, _settings.Volume01, _settings.PitchFor(tier)));
            }
        }
    }
}
