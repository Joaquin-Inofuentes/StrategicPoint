// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues.Ports;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// <c>SpPortsProvider : IPortSource</c> del anexo D SP, 3, paso 4: registra, por la interfaz exacta (contrato v2-SP,
    /// 4), lo que el ámbito del juego pide:
    /// <list type="bullet">
    /// <item><see cref="SpWorldPorts"/>: <c>ISpatialQuery</c>, <c>ISurfaceProbe</c>, <c>IViewerProbe</c>, <c>IEntityLocator</c>.</item>
    /// <item>El <c>SettingsService</c> de WP-14 como <c>IEffectTuning</c>, <c>ICueScalers</c> e <c>IAchievementStore</c>
    /// (PED de WP-14, 4), y como <c>IAudioVolume</c> e <c>IScreenShakeScale</c> (puertos aditivos de G2a, ya en la
    /// copia). Con un check de WP-18 en modo "todos" o "ninguno", <c>IEffectTuning</c> es
    /// <see cref="SpFixedEffectTuning"/> aunque no haya servicio (PED-W18-03), y no se registra <c>IAchievementStore</c>:
    /// los logros arrancan de cero en cada corrida y no se escriben en el archivo del jugador.</item>
    /// <item>En el editor, el relevo <see cref="SpCueGateObserverRelay"/> como <c>ICueGateObserver</c> (PED-W18-01).</item>
    /// <item>El sumidero de sonido del juego como <c>IAudioSink</c> (PED-W15-01), si está.</item>
    /// <item>Los proveedores extra que un check agregó con <c>SpBridgeBootstrap.AddPortSource</c>.</item>
    /// </list>
    /// Un tipo repetido se descarta con aviso (<see cref="SpPortRegistryGuard"/>), no tira el armado. Sólo datos y
    /// registro: no tiene bucle.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpPortsProvider : PortsProviderBehaviour
    {
        private SpWorldPorts _world;
        private SettingsService _settings;
        private IAudioSink _audio;
        private IReadOnlyList<IPortSource> _extras = Array.Empty<IPortSource>();
        private readonly SpCueGateObserverRelay _relay = new SpCueGateObserverRelay();
        private SpPortRegistryGuard _lastGuard;

        /// <summary>El <c>IEffectTuning</c> que se registra (null = sin compuerta, como en Fase 1).</summary>
        public IEffectTuning EffectTuning { get; private set; }

        /// <summary>Modo de los checks con el que se armó.</summary>
        public SpCheckEffectsMode EffectsMode { get; private set; }

        /// <summary>El relevo de la compuerta (en el editor queda registrado como <c>ICueGateObserver</c>).</summary>
        public SpCueGateObserverRelay GateRelay => _relay;

        /// <summary>Puertos descartados por repetidos en el último registro.</summary>
        public IReadOnlyList<string> SkippedPorts => _lastGuard != null ? _lastGuard.Skipped : (IReadOnlyList<string>)Array.Empty<string>();

        /// <summary>Lo que se va a registrar en el próximo armado del ámbito.</summary>
        public void Configure(SpWorldPorts world, SettingsService settings, SpCheckEffectsMode mode, IAudioSink audio,
            IReadOnlyList<IPortSource> extras)
        {
            _world = world;
            _settings = settings;
            _audio = audio;
            _extras = extras ?? Array.Empty<IPortSource>();
            EffectsMode = mode;
            EffectTuning = TuningFor(mode, settings);
        }

        /// <summary>El ajuste por efecto según el modo: fijo en los checks, el del jugador si no. Puro (pruebas).</summary>
        public static IEffectTuning TuningFor(SpCheckEffectsMode mode, IEffectTuning player)
        {
            if (mode == SpCheckEffectsMode.All)
            {
                return new SpFixedEffectTuning(true);
            }

            return mode == SpCheckEffectsMode.None ? new SpFixedEffectTuning(false) : player;
        }

        /// <summary>Reemplaza el ajuste que se va a registrar (la capa de tramo de WP-25 lo envuelve; PED-W25-02).</summary>
        public void ReplaceTuning(IEffectTuning tuning)
        {
            EffectTuning = tuning;
        }

        public override void Register(IPortRegistry registry)
        {
            var guard = new SpPortRegistryGuard(registry);
            _lastGuard = guard;
            if (_world != null)
            {
                guard.Register<ISpatialQuery>(_world);
                guard.Register<ISurfaceProbe>(_world);
                guard.Register<IViewerProbe>(_world);
                guard.Register<IEntityLocator>(_world);
            }

            if (EffectTuning != null)
            {
                guard.Register<IEffectTuning>(EffectTuning);
            }

            if (_settings != null)
            {
                guard.Register<ICueScalers>(_settings);
                guard.Register<IAudioVolume>(_settings);
                guard.Register<IScreenShakeScale>(_settings);
                if (EffectsMode == SpCheckEffectsMode.Player)
                {
                    guard.Register<IAchievementStore>(_settings);
                }
            }

#if UNITY_EDITOR
            guard.Register<ICueGateObserver>(_relay);
#endif
            if (_audio != null)
            {
                guard.Register<IAudioSink>(_audio);
            }

            for (int i = 0; i < _extras.Count; i++)
            {
                RegisterExtra(_extras[i], guard);
            }
        }

        private static void RegisterExtra(IPortSource source, SpPortRegistryGuard guard)
        {
            if (source == null)
            {
                return;
            }

            try
            {
                source.Register(guard);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[VFXFinal] Un proveedor de puertos extra (" + source.GetType().Name + ") falló al registrar: "
                    + exception.Message);
            }
        }
    }
}
