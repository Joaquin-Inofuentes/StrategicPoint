// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Presentation;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Barriles encendidos → <c>IgnitionObserved</c> de objeto (radio 0; anexo D SP, 4; 5 Hz). Sigue sólo los barriles
    /// golpeados que le pasa el adaptador de destruibles (<see cref="SpFireWatch"/>): encendido
    /// (<c>ObstacleMarker.EstaEncendido</c>, <c>Presentation/ObstacleMarker.cs:32</c>) → <c>Ignited</c> una vez, después
    /// <c>Burning</c> con lo quemado según la mecha; apagado o derrumbado → <c>BurnedOut</c> y se olvida.
    /// <c>CombustionMirrorModel</c> (W11) filtra repeticiones y orden. La mecha del juego es privada
    /// (<c>demoraExplosion</c>, <c>:29</c>, 2,5 s por defecto y en <c>ConfigurarExplosivo</c>, <c>:70</c>).
    /// </summary>
    public sealed class SpFireProbe : ISpProbe
    {
        /// <summary>Mecha por defecto de un barril del juego (s).</summary>
        public const float BarrelFuseSeconds = 2.5f;

        /// <summary>Cuánto arde a la vista un barril sin explosivo (s).</summary>
        public const float VisualBurnSeconds = 8f;

        private readonly SpBridgeContext _context;

        public SpFireProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Sample(float now)
        {
            SpFireWatch watch = _context.Fire;
            if (watch.BarrelCount == 0 || _context.Commands.IsMuted)
            {
                return;
            }

            for (int i = watch.BarrelCount - 1; i >= 0; i--)
            {
                if (!Step(watch.BarrelAt(i), now))
                {
                    watch.ForgetBarrelAt(i);
                }
            }
        }

        /// <summary>Publica el estado de un barril; false si terminó (se olvida).</summary>
        private bool Step(SpFireBarrel barrel, float now)
        {
            ObstacleMarker marker = barrel.Marker;
            float seconds = barrel.Visual ? VisualBurnSeconds : BarrelFuseSeconds;
            bool burning = barrel.Visual
                ? marker != null && now - barrel.Since < seconds
                : marker != null && marker.EstaEncendido && !marker.IsCollapsed;
            if (!burning)
            {
                if (barrel.Announced)
                {
                    Publish(barrel, IgnitionState.BurnedOut, 1f, Vector3.zero);
                }

                return false;
            }

            Vector3 point = marker.transform.position;
            float burn01 = Mathf.Clamp01((now - barrel.Since) / seconds);
            Publish(barrel, barrel.Announced ? IgnitionState.Burning : IgnitionState.Ignited, burn01, point);
            barrel.Announced = true;
            return true;
        }

        private void Publish(SpFireBarrel barrel, IgnitionState state, float burn01, Vector3 point)
        {
            _context.Commands.Publish(new IgnitionObserved(_context.Ids.For(barrel.Marker), state, point, 0f, burn01, 1f,
                barrel.Visual ? VisualBurnSeconds : BarrelFuseSeconds));
        }
    }
}
