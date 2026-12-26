// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Cursada.Controller
{
    /// <summary>
    /// Origen de los <see cref="CursadaPostCue"/> en la partida: el jugador recibe daño, pulso de Dither (el uso que le
    /// daba la cursada con <c>DitheMod.TriggerEffect</c>); el jugador cae o se pierde la misión, Pixelado sostenido
    /// hasta que arranca la próxima misión. Para que las dos pasadas aparezcan también en una partida sin derrota:
    /// objetivo cumplido o golpe fuerte dan un pulso corto de Pixelado y ganar la partida un Dither largo.
    /// </summary>
    public sealed class CursadaPostDirector : ITickable, IDisposable
    {
        private readonly ICueBus _cues;
        private readonly CursadaPassSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private float _pulseLeft;
        private float _cooldownLeft;
        private bool _pulseOn;
        private float _pixelLeft;
        private bool _pixelPulse;
        private bool _defeated;
        private bool _disposed;

        public CursadaPostDirector(IDomainBus domain, ICueBus cues, CursadaPassSettings settings)
        {
            if (domain == null)
            {
                throw new ArgumentNullException(nameof(domain));
            }

            _cues = cues ?? throw new ArgumentNullException(nameof(cues));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _subscriptions.Add(domain.Subscribe<DamageApplied>(OnDamage));
            _subscriptions.Add(domain.Subscribe<EntityDied>(OnDied));
            _subscriptions.Add(domain.Subscribe<MissionFailed>(OnFailed));
            _subscriptions.Add(domain.Subscribe<MissionStarted>(OnStarted));
            _subscriptions.Add(domain.Subscribe<ObjectiveCompleted>(OnObjective));
            _subscriptions.Add(domain.Subscribe<GameWon>(OnWon));
        }

        /// <summary>true mientras el pulso de dither está sostenido.</summary>
        public bool PulseActive => _pulseOn;

        public void Tick(float deltaTime)
        {
            if (_disposed)
            {
                return;
            }

            if (float.IsNaN(deltaTime) || deltaTime < 0f)
            {
                deltaTime = 0f;
            }

            _cooldownLeft -= deltaTime;

            if (_pixelPulse)
            {
                _pixelLeft -= deltaTime;
                if (_pixelLeft <= 0f)
                {
                    _pixelPulse = false;
                    _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, false, 0f));
                }
            }

            if (!_pulseOn)
            {
                return;
            }

            _pulseLeft -= deltaTime;
            if (_pulseLeft <= 0f)
            {
                _pulseOn = false;
                _cues.Publish(new CursadaPostCue(CursadaPass.Dither, false, 0f));
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
        }

        private void OnDamage(in DamageApplied fact)
        {
            if (fact.TargetKind != EntityKind.Player)
            {
                return;
            }

            float lost = CursadaPassMapping.Clamp01(fact.Health01Before - fact.Health01After);
            if (_cooldownLeft <= 0f)
            {
                _cooldownLeft = _settings.DamagePulseCooldown;
                float amount = Math.Min(_settings.DamagePulseMax, CursadaPassMapping.Clamp01(_settings.DamagePulseBase + lost * 2f));
                _pulseOn = true;
                _pulseLeft = _settings.DamagePulseSeconds;
                _cues.Publish(new CursadaPostCue(CursadaPass.Dither, true, amount));
            }

            if (lost >= _settings.HeavyDamage01)
            {
                PulsePixel();
            }
        }

        private void OnObjective(in ObjectiveCompleted fact)
        {
            PulsePixel();
        }

        private void OnWon(in GameWon fact)
        {
            _pulseOn = true;
            _pulseLeft = _settings.WinDitherSeconds;
            _cues.Publish(new CursadaPostCue(CursadaPass.Dither, true, _settings.WinDitherAmount));
        }

        private void PulsePixel()
        {
            if (_defeated || !_settings.EventPixelPulses)
            {
                return;   // el pixelado sostenido de la derrota manda
            }

            _pixelPulse = true;
            _pixelLeft = _settings.PixelPulseSeconds;
            _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, true, _settings.PulsePixelAmount));
        }

        private void Defeat()
        {
            _defeated = true;
            _pixelPulse = false;
            _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, true, _settings.DefeatPixelAmount));
        }

        private void OnDied(in EntityDied fact)
        {
            if (fact.Kind == EntityKind.Player)
            {
                Defeat();
            }
        }

        private void OnFailed(in MissionFailed fact)
        {
            Defeat();
        }

        private void OnStarted(in MissionStarted fact)
        {
            _pulseOn = false;
            _pixelPulse = false;
            _cooldownLeft = 0f;
            _defeated = false;
            _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, false, 0f));
            _cues.Publish(new CursadaPostCue(CursadaPass.Dither, false, 0f));
        }
    }
}
