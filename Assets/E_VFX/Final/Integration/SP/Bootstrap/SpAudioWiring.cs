// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Audio;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Controller;
using DaVinci.VFXFinal.Integration.SP.Audio;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Cableado del sonido (PED-W15-01): <see cref="SpAudioSink"/> (se registra como <c>IAudioSink</c> antes de armar el
    /// ámbito), <see cref="AudioService"/> sobre los cues del ámbito con el banco del perfil <c>SpRoot</c> (una sola carga
    /// de recursos en todo <c>Bootstrap/</c>, I-13: el banco viaja como referencia del prefab, no con otra carga) y
    /// <see cref="GameSoundController"/> con <c>GameSoundSettings.CreateDefault()</c>. Sin banco no se crea nada.
    /// <see cref="RefreshGains"/> lo llama el anfitrión una vez por segundo.
    /// </summary>
    public sealed class SpAudioWiring : IDisposable
    {
        private readonly ISoundBank _bank;
        private AudioService _service;
        private GameSoundController _controller;

        private SpAudioWiring(ISoundBank bank)
        {
            _bank = bank;
            Sink = new SpAudioSink();
        }

        public SpAudioSink Sink { get; }

        public bool Started => _service != null;

        /// <summary>El cableado si el perfil trae un banco válido; si no, null (sin sonido nuestro).</summary>
        public static SpAudioWiring TryCreate(ScriptableObject bank)
        {
            return bank is ISoundBank soundBank ? new SpAudioWiring(soundBank) : null;
        }

        /// <summary>Arranca el servicio y el controller sobre el ámbito ya armado.</summary>
        public void Start(Scope scope)
        {
            if (scope == null || _service != null)
            {
                return;
            }

            _service = new AudioService(scope.Cues, _bank, Sink, scope.Clock, scope.Random, scope.Log);
            _controller = new GameSoundController(scope.Domain, scope.Cues, scope.Clock, scope.Log, GameSoundSettings.CreateDefault());
        }

        public void RefreshGains()
        {
            Sink.RefreshGains();
        }

        public void Dispose()
        {
            _controller?.Dispose();
            _service?.Dispose();
            Sink.Dispose();
            _controller = null;
            _service = null;
        }
    }
}
