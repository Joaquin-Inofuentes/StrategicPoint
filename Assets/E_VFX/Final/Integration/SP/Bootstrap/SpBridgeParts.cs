// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Integration.SP.Adapters;
using DaVinci.VFXFinal.Integration.SP.Probes;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Los adaptadores y las sondas de un ámbito (anexo D SP, 4), creados juntos y soltados juntos (I-8: cada
    /// suscripción tiene dueño). Orden del <c>LateUpdate</c> (PED-W12-01): balística (correlador → <c>BulletHit</c>),
    /// combate, destruibles (avisan barriles y cargas al deduplicador) y explosiones (deduplicador →
    /// <c>ExplosionObserved</c>), siempre último. Las sondas corren desde el <c>Update</c> del anfitrión, cada una con su
    /// frecuencia (<see cref="SpBridgeSettings"/>); el jugador, la fase y las granadas, cada cuadro. Con la degradación
    /// automática de WP-29 (PED-W29-02), una sonda más de cada cuadro, y el outline toma su cupo.
    /// </summary>
    public sealed class SpBridgeParts : IDisposable
    {
        private readonly List<IDisposable> _owned = new List<IDisposable>(24);
        private readonly List<SpProbeSlot> _probes = new List<SpProbeSlot>(12);
        private readonly List<ISpFrameFlush> _flushes = new List<ISpFrameFlush>(4);
        private readonly List<ISpWorldListener> _listeners = new List<ISpWorldListener>(2);
        private bool _disposed;

        /// <param name="performance">La degradación automática (PED-W29-02); null en los modos de los checks o sin compuerta.</param>
        public SpBridgeParts(SpBridgeContext context, SettingsService settings, SpPerformanceGovernor performance = null)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            SpBridgeSettings s = context.Settings;
            var vehicles = Own(new SpVehicleAdapter(context.Ids));
            _flushes.Add(Own(new SpBallisticsAdapter(context, vehicles)));
            _flushes.Add(Own(new SpCombatAdapter(context.Commands)));
            _flushes.Add(Own(new SpDestructibleAdapter(context)));
            _flushes.Add(Own(new SpExplosionAdapter(context)));

            Player = Own(new SpPlayerAdapter(context.Commands));
            Phase = new SpPhaseProbe(context);
            Probe(Player, 0f);
            Probe(Phase, 0f);
            Probe(Own(new SpGrenadeAdapter(context)), 0f);
            Probe(new SpStreakProbe(context), s.StreakPeriod);
            Probe(new SpFireProbe(context), s.FirePeriod);
            Probe(new SpAreaFireProbe(context), s.FirePeriod);
            Probe(new SpAmmoPickupProbe(context), s.PickupPeriod);
            Probe(Own(new SpOutlineProbe(context, settings, performance)), s.OutlinePeriod);
            Probe(new SpRingObjectiveProbe(context), s.RingPeriod);
            var instances = Own(new SpInstanceHooks(context));
            Probe(instances, s.InstanceScanPeriod);
            _listeners.Add(instances);
            Performance = performance;
            if (performance != null)
            {
                Probe(performance, 0f);   // PED-W29-02: necesita cada cuadro
            }

            Own(new SpGlassAdapter(context));
            Own(new SpObjectiveAdapter(context));
            Own(new SpPickupAdapter(context));
            Own(new SpHighlightAdapter(context));
            Own(new SpSaveAdapter(context, Phase, _listeners));
            if (settings != null)
            {
                Own(new SpSettingsAdapter(settings));
            }
        }

        /// <summary>Quién maneja el jugador (lo publica cada cuadro si cambia).</summary>
        public SpPlayerAdapter Player { get; }

        /// <summary>Fase de la misión (la resincroniza <c>SpSaveAdapter</c>).</summary>
        public SpPhaseProbe Phase { get; }

        /// <summary>La degradación automática de WP-29 (PED-W29-02); null en los modos de los checks o sin compuerta.</summary>
        public SpPerformanceGovernor Performance { get; }

        public int ProbeCount => _probes.Count;

        public int OwnedCount => _owned.Count;

        /// <summary>
        /// Suma una parte de una extensión (PED-W25-02): como sonda con su período si es <see cref="ISpProbe"/>, al vaciado
        /// por cuadro si es <see cref="ISpFrameFlush"/>, al aviso de sector si es <see cref="ISpWorldListener"/>, y se suelta
        /// al final (en orden inverso) si es <see cref="IDisposable"/>.
        /// </summary>
        public void Add(object part, float period)
        {
            if (part == null || _disposed)
            {
                return;
            }

            if (part is ISpProbe probe)
            {
                Probe(probe, period);
            }

            if (part is ISpFrameFlush flush)
            {
                _flushes.Add(flush);
            }

            if (part is ISpWorldListener listener)
            {
                _listeners.Add(listener);
            }

            if (part is IDisposable disposable)
            {
                _owned.Add(disposable);
            }
        }

        /// <summary>Corre las sondas que tocan (desde el <c>Update</c> del anfitrión).</summary>
        public void Sample(float now)
        {
            for (int i = 0; i < _probes.Count; i++)
            {
                SpProbeSlot slot = _probes[i];
                if (!slot.IsDue(now))
                {
                    continue;
                }

                slot.Ran(now);
                try
                {
                    slot.Probe.Sample(now);
                }
                catch (Exception exception)
                {
                    slot.Fault();
                    Debug.LogWarning("[VFXFinal] La sonda " + slot.Probe.GetType().Name + " falló y queda apagada: " + exception);
                }
            }
        }

        /// <summary>Resuelve lo juntado en el cuadro, en el orden fijo (desde el <c>LateUpdate</c> del anfitrión).</summary>
        public void Flush(float now)
        {
            for (int i = 0; i < _flushes.Count; i++)
            {
                try
                {
                    _flushes[i].Flush(now);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[VFXFinal] " + _flushes[i].GetType().Name + " falló al resolver el cuadro: " + exception.Message);
                }
            }
        }

        /// <summary>Cambió el mundo (sector cargado): vuelven a buscar instancias.</summary>
        public void NotifyWorldChanged()
        {
            for (int i = 0; i < _listeners.Count; i++)
            {
                _listeners[i].OnWorldChanged();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            for (int i = _owned.Count - 1; i >= 0; i--)
            {
                try
                {
                    _owned[i].Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[VFXFinal] Al soltar " + _owned[i].GetType().Name + ": " + exception.Message);
                }
            }

            _owned.Clear();
            _probes.Clear();
            _flushes.Clear();
            _listeners.Clear();
        }

        private T Own<T>(T part) where T : IDisposable
        {
            _owned.Add(part);
            return part;
        }

        private void Probe(ISpProbe probe, float period)
        {
            _probes.Add(new SpProbeSlot(probe, period));
        }
    }
}
