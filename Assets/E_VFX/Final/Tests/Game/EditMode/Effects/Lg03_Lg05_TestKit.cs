// VFXFinal · WP-21 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>Ajustes por efecto de prueba para LG-03 y LG-05: apagados por código, intensidad común.</summary>
    internal sealed class Lg0305Tuning : IEffectTuning
    {
        public readonly HashSet<string> Disabled = new HashSet<string>(StringComparer.Ordinal);

        public float Level = 1f;

        public bool IsEnabled(string effectCode)
        {
            return !Disabled.Contains(effectCode);
        }

        public float Intensity(string effectCode)
        {
            return Level;
        }
    }

    /// <summary>Proveedor de puertos que sólo registra los ajustes por efecto.</summary>
    internal sealed class Lg0305Ports : IPortSource
    {
        private readonly IEffectTuning _tuning;

        public Lg0305Ports(IEffectTuning tuning)
        {
            _tuning = tuning;
        }

        public void Register(IPortRegistry registry)
        {
            registry.Register<IEffectTuning>(_tuning);
        }
    }

    /// <summary>
    /// Instalador por código de LG-03 o LG-05 (los de asset necesitan Unity para crearse): mismo código de efecto, misma
    /// clave y mismo controller que <c>Lg03_BajaConfirmadaInstaller</c> / <c>Lg05_MultibajaInstaller</c>.
    /// </summary>
    internal sealed class Lg0305CodeInstaller : IEffectInstaller
    {
        private readonly bool _multiKill;

        public Lg0305CodeInstaller(bool multiKill)
        {
            _multiKill = multiKill;
        }

        public string Key => _multiKill ? Lg05_MultibajaInstaller.InstallerKey : Lg03_BajaConfirmadaInstaller.InstallerKey;

        public int Order => 100;

        public string EffectCode => _multiKill ? Lg05_MultibajaInstaller.Code : Lg03_BajaConfirmadaInstaller.Code;

        public void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            if (_multiKill)
            {
                context.Own(new Lg05MultibajaController(context.Domain, context.Cues, context.Clock, context.Log, Lg05MultibajaSettings.CreateDefault()));
            }
            else
            {
                context.Own(new Lg03BajaController(context.Domain, context.Cues, context.Clock, context.Log, Lg03BajaSettings.CreateDefault()));
            }
        }
    }

    /// <summary>Cuenta y guarda los cues de LG-03 y LG-05 que pasan por un bus (sin reservar memoria por cue).</summary>
    internal sealed class Lg0305CueLog : IDisposable
    {
        public readonly List<KillConfirmCue> Kills = new List<KillConfirmCue>(16);
        public readonly List<KillTrailCue> Trails = new List<KillTrailCue>(16);
        public readonly List<MultiKillCue> MultiKills = new List<MultiKillCue>(16);
        public readonly List<SoundCue> Sounds = new List<SoundCue>(16);
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();

        public Lg0305CueLog(ICueBus cues)
        {
            _subscriptions.Add(cues.Subscribe<KillConfirmCue>(OnKill));
            _subscriptions.Add(cues.Subscribe<KillTrailCue>(OnTrail));
            _subscriptions.Add(cues.Subscribe<MultiKillCue>(OnMultiKill));
            _subscriptions.Add(cues.Subscribe<SoundCue>(OnSound));
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
        }

        private void OnKill(in KillConfirmCue cue)
        {
            Kills.Add(cue);
        }

        private void OnTrail(in KillTrailCue cue)
        {
            Trails.Add(cue);
        }

        private void OnMultiKill(in MultiKillCue cue)
        {
            MultiKills.Add(cue);
        }

        private void OnSound(in SoundCue cue)
        {
            Sounds.Add(cue);
        }
    }
}
