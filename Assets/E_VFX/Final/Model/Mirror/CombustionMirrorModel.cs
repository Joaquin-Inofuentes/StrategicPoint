// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo del fuego del juego (anexo D SP, 5.1). Reemplaza a <c>CombustionModel</c> (y a la parte de fuego de área
    /// de <c>GrenadeModel</c>): no propaga ni quema. Reglas:
    /// <list type="bullet">
    /// <item>Objeto (<c>Radius</c> = 0): encendido -> <see cref="IgnitionStarted"/> una vez; ardiendo ->
    /// <see cref="BurnProgressChanged"/> cuando quemado o calor cambian al menos <c>ProgressStep01</c> (o el quemado
    /// llega a 1); apagado -> <see cref="BurnedOut"/> una vez.</item>
    /// <item>Un "ardiendo" de un objeto que no se vio encender publica primero el encendido (orden invertido o
    /// muestra perdida). Después de apagarse, sólo un nuevo "encendido" lo vuelve a prender: las muestras atrasadas de
    /// "ardiendo" se descartan, igual que un apagado de algo que nunca ardió.</item>
    /// <item>Área (<c>Radius</c> &gt; 0): <see cref="FireAreaStarted"/> (id del área = valor de la identidad) y
    /// <see cref="FireAreaEnded"/>, una vez cada uno, con las mismas reglas de orden.</item>
    /// <item><see cref="FireSpreadObserved"/> -> <see cref="FireSpread"/> una vez por par (desde, hacia); se descarta
    /// el contagio a sí mismo o con identidades vacías.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: olvida todo sin publicar.</item>
    /// </list>
    /// </summary>
    public sealed class CombustionMirrorModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly CombustionMirrorSettings _settings;
        private readonly Dictionary<EntityId, Fire> _fires = new Dictionary<EntityId, Fire>();
        private readonly HashSet<long> _spreads = new HashSet<long>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public CombustionMirrorModel(IDomainBus domain, CombustionMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<IgnitionObserved>(OnIgnitionObserved));
            _subscriptions.Add(_domain.Subscribe<FireSpreadObserved>(OnFireSpreadObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public CombustionMirrorSettings Settings => _settings;

        /// <summary>true si el objeto o el área está ardiendo según lo publicado.</summary>
        public bool IsBurning(EntityId id)
        {
            return _fires.TryGetValue(id, out Fire fire) && fire.State == FireState.Burning;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            Forget();
        }

        private void OnIgnitionObserved(in IgnitionObserved observed)
        {
            if (observed.Id.IsNone || !MirrorMath.IsFinite(observed.Point))
            {
                return;
            }

            if (!_fires.TryGetValue(observed.Id, out Fire fire))
            {
                fire = new Fire(observed.Radius > 0f && !float.IsInfinity(observed.Radius));
                _fires.Add(observed.Id, fire);
            }

            if (fire.IsArea)
            {
                OnArea(observed, fire);
            }
            else
            {
                OnObject(observed, fire);
            }
        }

        private void OnObject(in IgnitionObserved observed, Fire fire)
        {
            float burn = MirrorMath.Clamp01(observed.Burn01, fire.Burn);
            float heat = MirrorMath.Clamp01(observed.Heat01, fire.Heat);
            switch (observed.State)
            {
                case IgnitionState.Ignited:
                    if (fire.State == FireState.Burning)
                    {
                        Progress(observed.Id, fire, burn, heat);
                        return;
                    }

                    Ignite(observed.Id, fire, observed.Point, burn, heat);
                    return;

                case IgnitionState.Burning:
                    if (fire.State == FireState.Out)
                    {
                        return;   // muestra atrasada de algo que ya se apagó
                    }

                    if (fire.State == FireState.None)
                    {
                        Ignite(observed.Id, fire, observed.Point, burn, heat);
                        _domain.Publish(new BurnProgressChanged(observed.Id, burn, heat));
                        return;
                    }

                    Progress(observed.Id, fire, burn, heat);
                    return;

                case IgnitionState.BurnedOut:
                    if (fire.State != FireState.Burning)
                    {
                        return;
                    }

                    fire.State = FireState.Out;
                    _domain.Publish(new BurnedOut(observed.Id));
                    return;
            }
        }

        private void Ignite(EntityId id, Fire fire, Vector3 point, float burn, float heat)
        {
            fire.State = FireState.Burning;
            fire.Burn = burn;
            fire.Heat = heat;
            fire.Point = point;
            _domain.Publish(new IgnitionStarted(id, point));
        }

        private void Progress(EntityId id, Fire fire, float burn, float heat)
        {
            bool step = Mathf.Abs(burn - fire.Burn) >= _settings.ProgressStep01
                || Mathf.Abs(heat - fire.Heat) >= _settings.ProgressStep01;
            bool reachedFull = burn >= 1f && fire.Burn < 1f;
            if (!step && !reachedFull)
            {
                return;
            }

            fire.Burn = burn;
            fire.Heat = heat;
            _domain.Publish(new BurnProgressChanged(id, burn, heat));
        }

        private void OnArea(in IgnitionObserved observed, Fire fire)
        {
            switch (observed.State)
            {
                case IgnitionState.Ignited:
                case IgnitionState.Burning:
                    if (fire.State == FireState.Burning)
                    {
                        return;
                    }

                    if (fire.State == FireState.Out && observed.State == IgnitionState.Burning)
                    {
                        return;   // muestra atrasada de un área que ya terminó
                    }

                    fire.State = FireState.Burning;
                    fire.Point = observed.Point;
                    float radius = MirrorMath.PositiveOr(observed.Radius, 1f);
                    float seconds = MirrorMath.PositiveOr(observed.DurationSeconds, _settings.DefaultAreaSeconds);
                    _domain.Publish(new FireAreaStarted(observed.Id.Value, observed.Point, radius, seconds));
                    return;

                case IgnitionState.BurnedOut:
                    if (fire.State != FireState.Burning)
                    {
                        return;
                    }

                    fire.State = FireState.Out;
                    _domain.Publish(new FireAreaEnded(observed.Id.Value, fire.Point));
                    return;
            }
        }

        private void OnFireSpreadObserved(in FireSpreadObserved observed)
        {
            if (observed.From.IsNone || observed.To.IsNone || observed.From == observed.To)
            {
                return;
            }

            long key = ((long)observed.From.Value << 32) | (uint)observed.To.Value;
            if (!_spreads.Add(key))
            {
                return;
            }

            _domain.Publish(new FireSpread(observed.From, observed.To, observed.FromPosition, observed.ToPosition));
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (ResyncPolicy.IsHard(request.Reason))
            {
                Forget();
            }
        }

        private void Forget()
        {
            _fires.Clear();
            _spreads.Clear();
        }

        private enum FireState
        {
            None = 0,
            Burning = 1,
            Out = 2,
        }

        private sealed class Fire
        {
            public readonly bool IsArea;
            public FireState State;
            public float Burn;
            public float Heat;
            public Vector3 Point;

            public Fire(bool isArea)
            {
                IsArea = isArea;
            }
        }
    }
}
