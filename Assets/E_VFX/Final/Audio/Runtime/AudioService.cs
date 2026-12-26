// VFXFinal · WP-15 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Cues.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Audio
{
    /// <summary>
    /// Servicio de sonido (anexo E SP, 4.1): decide <b>qué</b> suena; <see cref="IAudioSink"/> decide por dónde.
    /// Escucha <see cref="SoundCue"/> y <see cref="SoundLoopCue"/> del bus del ámbito.
    /// <list type="bullet">
    /// <item>Una voz por disparo: una variante elegida al azar (sin repetir la anterior) por cue.</item>
    /// <item>Enfriamiento por sonido, máximo simultáneo por sonido y máximo total (<see cref="ISoundBank.MaxTotalVoices"/>).
    /// El que no entra se descarta y se cuenta.</item>
    /// <item>Bucles por clave: <c>On</c> arranca o actualiza, <c>Off</c> corta. Hay un tope de bucles; <see cref="ResetCue"/> y
    /// <see cref="Dispose"/> los cortan todos.</item>
    /// <item>Un sonido apagado en el banco (el juego ya tiene el suyo) no suena ni usa respaldo. Uno sin clips usa el de
    /// <see cref="SoundRule.FallbackId"/>, con su tono y volumen.</item>
    /// </list>
    /// No usa <c>UnityEngine.Time</c> ni <c>Random</c>: reloj y azar del ámbito. Después del arranque, jugar un sonido no
    /// asigna memoria.
    /// </summary>
    public sealed class AudioService : IDisposable
    {
        private const int MaxFallbackDepth = 3;
        private const float DefaultLength = 0.25f;
        private const float MinPitch = 0.25f;
        private const float MaxPitch = 4f;

        private static readonly int IdTableSize = ComputeIdTableSize();

        private readonly ISoundBank _bank;
        private readonly IAudioSink _sink;
        private readonly IClock _clock;
        private readonly IRandom _random;
        private readonly ILog _log;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();

        private readonly float[] _lastPlayed = new float[IdTableSize];
        private readonly int[] _lastVariant = new int[IdTableSize];
        private readonly float[] _voiceEnd;
        private readonly SoundId[] _voiceId;
        private readonly List<int> _loopKeys = new List<int>();
        private int _voiceCount;
        private bool _disposed;

        public AudioService(ICueBus cues, ISoundBank bank, IAudioSink sink, IClock clock, IRandom random, ILog log)
        {
            if (cues == null)
            {
                throw new ArgumentNullException(nameof(cues));
            }

            _bank = bank ?? throw new ArgumentNullException(nameof(bank));
            _sink = sink ?? throw new ArgumentNullException(nameof(sink));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _log = log ?? throw new ArgumentNullException(nameof(log));

            int capacity = Mathf.Clamp(bank.MaxTotalVoices, 1, 64);
            _voiceEnd = new float[capacity];
            _voiceId = new SoundId[capacity];
            for (int i = 0; i < IdTableSize; i++)
            {
                _lastPlayed[i] = float.NegativeInfinity;
                _lastVariant[i] = -1;
            }

            _subscriptions.Add(cues.Subscribe<SoundCue>(OnSound));
            _subscriptions.Add(cues.Subscribe<SoundLoopCue>(OnLoop));
            _subscriptions.Add(cues.Subscribe<ResetCue>(OnReset));
        }

        // ------------------------------------------------------------------ contadores (para pruebas y checks)

        /// <summary>Sonidos puntuales que el sumidero aceptó.</summary>
        public int PlayedCount { get; private set; }

        /// <summary>Descartados por enfriamiento.</summary>
        public int DroppedByCooldown { get; private set; }

        /// <summary>Descartados por máximo simultáneo del sonido o máximo total.</summary>
        public int DroppedByVoices { get; private set; }

        /// <summary>Descartados porque su regla está apagada (el juego ya lo tiene).</summary>
        public int DroppedDisabled { get; private set; }

        /// <summary>Descartados porque no hay regla, o no hay clip ni respaldo.</summary>
        public int DroppedNoClip { get; private set; }

        /// <summary>Descartados por volumen cero.</summary>
        public int DroppedSilent { get; private set; }

        /// <summary>Que el sumidero no pudo reproducir (sin voces libres, canal en cero, sin director).</summary>
        public int SinkRefusedCount { get; private set; }

        /// <summary>Bucles pedidos que no entraron por el tope.</summary>
        public int DroppedLoops { get; private set; }

        /// <summary>Máximo de voces propias a la vez desde el arranque.</summary>
        public int PeakVoices { get; private set; }

        /// <summary>Voces propias sonando ahora (según la duración conocida de cada clip).</summary>
        public int ActiveVoices
        {
            get
            {
                Prune(_clock.Time);
                return _voiceCount;
            }
        }

        /// <summary>Bucles propios activos.</summary>
        public int ActiveLoops => _loopKeys.Count;

        /// <summary>
        /// Resuelve de dónde saldría el clip de un sonido, sin reproducir: la regla que aporta los clips y los
        /// multiplicadores del respaldo. false si el sonido no existe, está apagado o no tiene clips ni respaldo.
        /// </summary>
        public bool TryResolve(SoundId id, out SoundRule source, out float pitchMultiplier, out float volumeMultiplier)
        {
            source = null;
            pitchMultiplier = 1f;
            volumeMultiplier = 1f;
            if (!_bank.TryGet(id, out SoundRule rule) || rule == null || !rule.Enabled)
            {
                return false;
            }

            return ResolveSource(rule, out source, out pitchMultiplier, out volumeMultiplier);
        }

        /// <summary>Índice de la última variante que sonó de ese sonido (-1 si ninguna). Para pruebas y checks.</summary>
        public int LastVariantOf(SoundId id)
        {
            int index = IndexOf(id);
            return index >= 0 ? _lastVariant[index] : -1;
        }

        // ------------------------------------------------------------------ puntuales

        private void OnSound(in SoundCue cue)
        {
            if (_disposed || cue.Id == SoundId.None)
            {
                return;
            }

            if (!_bank.TryGet(cue.Id, out SoundRule rule) || rule == null)
            {
                DroppedNoClip++;
                return;
            }

            if (!rule.Enabled)
            {
                DroppedDisabled++;
                return;
            }

            if (!ResolveSource(rule, out SoundRule source, out float pitchMultiplier, out float volumeMultiplier))
            {
                DroppedNoClip++;
                return;
            }

            float volume = Mathf.Clamp01(rule.Volume * volumeMultiplier * Mathf.Clamp01(cue.Volume01));
            if (volume <= 0f)
            {
                DroppedSilent++;
                return;
            }

            float now = _clock.Time;
            int index = IndexOf(cue.Id);
            if (rule.Cooldown > 0f && index >= 0 && now - _lastPlayed[index] < rule.Cooldown)
            {
                DroppedByCooldown++;
                return;
            }

            Prune(now);
            if (_voiceCount >= _voiceEnd.Length || (rule.MaxSimultaneous > 0 && CountVoices(cue.Id) >= rule.MaxSimultaneous))
            {
                DroppedByVoices++;
                return;
            }

            int variant = PickVariant(source);
            float pitch = (rule.Pitch > 0f ? rule.Pitch : 1f) * pitchMultiplier * (cue.Pitch > 0f ? cue.Pitch : 1f);
            if (rule.PitchVariation > 0f)
            {
                pitch *= 1f + _random.Range(-rule.PitchVariation, rule.PitchVariation);
            }

            pitch = Mathf.Clamp(pitch, MinPitch, MaxPitch);

            bool played = _sink.PlayOneShot(source.Clips[variant], cue.Position, rule.Channel, rule.Spatial, volume, pitch,
                rule.Priority01);
            if (!played)
            {
                SinkRefusedCount++;
                return;
            }

            float length = source.LengthOf(variant);
            _voiceEnd[_voiceCount] = now + (length > 0f ? length : DefaultLength) / pitch;
            _voiceId[_voiceCount] = cue.Id;
            _voiceCount++;
            if (_voiceCount > PeakVoices)
            {
                PeakVoices = _voiceCount;
            }

            if (index >= 0)
            {
                _lastPlayed[index] = now;
            }

            PlayedCount++;
        }

        // ------------------------------------------------------------------ bucles

        private void OnLoop(in SoundLoopCue cue)
        {
            if (_disposed)
            {
                return;
            }

            if (!cue.On)
            {
                _sink.StopLoop(cue.Key);
                _loopKeys.Remove(cue.Key);
                return;
            }

            if (!_bank.TryGet(cue.Id, out SoundRule rule) || rule == null)
            {
                DroppedNoClip++;
                return;
            }

            if (!rule.Enabled)
            {
                DroppedDisabled++;
                return;
            }

            if (!ResolveSource(rule, out SoundRule source, out _, out float volumeMultiplier))
            {
                DroppedNoClip++;
                return;
            }

            float volume = Mathf.Clamp01(rule.Volume * volumeMultiplier * Mathf.Clamp01(cue.Volume01));
            bool known = _loopKeys.Contains(cue.Key);
            if (volume <= 0f)
            {
                if (known)
                {
                    _sink.StopLoop(cue.Key);
                    _loopKeys.Remove(cue.Key);
                }

                DroppedSilent++;
                return;
            }

            if (!known && _loopKeys.Count >= _bank.MaxLoops)
            {
                DroppedLoops++;
                return;
            }

            int variant = (int)((uint)cue.Key % (uint)source.ClipCount);
            _sink.SetLoop(cue.Key, source.Clips[variant], cue.Position, rule.Channel, volume);
            if (!known)
            {
                _loopKeys.Add(cue.Key);
            }
        }

        private void OnReset(in ResetCue cue)
        {
            if (_disposed)
            {
                return;
            }

            _sink.StopAllLoops();
            _loopKeys.Clear();
            _voiceCount = 0;
        }

        // ------------------------------------------------------------------ ayudas

        private bool ResolveSource(SoundRule rule, out SoundRule source, out float pitchMultiplier, out float volumeMultiplier)
        {
            pitchMultiplier = 1f;
            volumeMultiplier = 1f;
            SoundRule current = rule;
            for (int depth = 0; depth < MaxFallbackDepth; depth++)
            {
                if (current.ClipCount > 0)
                {
                    source = current;
                    return true;
                }

                if (current.FallbackId == SoundId.None || !_bank.TryGet(current.FallbackId, out SoundRule next) || next == null)
                {
                    break;
                }

                pitchMultiplier *= current.FallbackPitch > 0f ? current.FallbackPitch : 1f;
                volumeMultiplier *= Mathf.Clamp01(current.FallbackVolume);
                current = next;
            }

            source = null;
            return false;
        }

        private int PickVariant(SoundRule source)
        {
            int count = source.ClipCount;
            int index = IndexOf(source.Id);
            if (count <= 1)
            {
                if (index >= 0)
                {
                    _lastVariant[index] = 0;
                }

                return 0;
            }

            int pick = _random.Range(0, count);
            if (index >= 0)
            {
                if (pick == _lastVariant[index])
                {
                    pick = (pick + 1) % count;
                }

                _lastVariant[index] = pick;
            }

            return pick;
        }

        private void Prune(float now)
        {
            int kept = 0;
            for (int i = 0; i < _voiceCount; i++)
            {
                if (_voiceEnd[i] > now)
                {
                    _voiceEnd[kept] = _voiceEnd[i];
                    _voiceId[kept] = _voiceId[i];
                    kept++;
                }
            }

            _voiceCount = kept;
        }

        private int CountVoices(SoundId id)
        {
            int count = 0;
            for (int i = 0; i < _voiceCount; i++)
            {
                if (_voiceId[i] == id)
                {
                    count++;
                }
            }

            return count;
        }

        private static int IndexOf(SoundId id)
        {
            int value = (int)id;
            return value >= 0 && value < IdTableSize ? value : -1;
        }

        private static int ComputeIdTableSize()
        {
            int max = 0;
            foreach (int value in Enum.GetValues(typeof(SoundId)))
            {
                if (value > max)
                {
                    max = value;
                }
            }

            return max + 1;
        }

        /// <summary>Se da de baja de los buses y corta todos los bucles. Idempotente.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            _sink.StopAllLoops();
            _loopKeys.Clear();
            _voiceCount = 0;
            _log.Info("AudioService: liberado (" + PlayedCount + " sonidos, " + DroppedByCooldown + " por enfriamiento, "
                + DroppedByVoices + " por voces).");
        }
    }
}
