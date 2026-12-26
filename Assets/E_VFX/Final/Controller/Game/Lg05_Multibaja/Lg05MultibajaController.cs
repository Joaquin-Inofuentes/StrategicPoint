// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Controller de la multibaja (LG-05, efecto 34). Por cada <see cref="MultiKill"/> publica un
    /// <see cref="KillTrailCue"/> por caído y un <see cref="MultiKillCue"/>, más el sonido MultiKill2 (doble) o
    /// MultiKill3 (triple o más).
    /// <list type="bullet">
    /// <item>El origen de cada estela es donde cayó cada enemigo: se recuerdan las últimas
    /// <see cref="KillMemoryCapacity"/> <see cref="KillConfirmed"/> (sólo las del jugador llegan acá) durante
    /// <see cref="Lg05MultibajaSettings.KillMemorySeconds"/>. Es estado de presentación, en un arreglo fijo: no reserva
    /// memoria por baja.</item>
    /// <item>"2 y después 3" (el juego sube el conteo dentro de la misma ventana): la segunda multibaja sólo suma la estela
    /// del caído nuevo; cada baja da una sola estela.</item>
    /// <item>Si se recuerdan menos bajas que el conteo (sondeo atrasado, bajas por fuera del modelo), las estelas que
    /// faltan salen de <see cref="MultiKill.Position"/>.</item>
    /// <item><see cref="WorldResyncRequested"/> (carga de partida, salto de fase, sector nuevo): se olvidan las bajas.</item>
    /// </list>
    /// </summary>
    public sealed class Lg05MultibajaController : ControllerBase
    {
        /// <summary>Bajas que se recuerdan a la vez (arreglo circular).</summary>
        public const int KillMemoryCapacity = 8;

        private readonly Lg05MultibajaSettings _settings;
        private readonly Vector3[] _killPositions = new Vector3[KillMemoryCapacity];
        private readonly float[] _killTimes = new float[KillMemoryCapacity];
        private readonly bool[] _killTrailed = new bool[KillMemoryCapacity];
        private int _killCount;
        private int _killHead;

        public Lg05MultibajaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Lg05MultibajaSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<KillConfirmed>(OnKillConfirmed);
            On<MultiKill>(OnMultiKill);
            On<WorldResyncRequested>(OnResync);
        }

        /// <summary>Ajustes efectivos (ya corregidos).</summary>
        public Lg05MultibajaSettings Settings => _settings;

        /// <summary>Estelas publicadas (diagnóstico y tests).</summary>
        public int TrailCount { get; private set; }

        /// <summary>Multibajas publicadas (diagnóstico y tests).</summary>
        public int MultiKillCount { get; private set; }

        /// <summary>Bajas recordadas ahora (incluye las vencidas que todavía no se pisaron).</summary>
        public int RememberedKills => _killCount;

        /// <summary>Sonido de una multibaja de <paramref name="count"/>.</summary>
        public static SoundId SoundFor(int count)
        {
            return count >= 3 ? SoundId.MultiKill3 : SoundId.MultiKill2;
        }

        private void OnKillConfirmed(in KillConfirmed fact)
        {
            _killPositions[_killHead] = fact.Position;
            _killTimes[_killHead] = Clock.Time;
            _killTrailed[_killHead] = false;
            _killHead = (_killHead + 1) % KillMemoryCapacity;
            if (_killCount < KillMemoryCapacity)
            {
                _killCount++;
            }
        }

        private void OnMultiKill(in MultiKill fact)
        {
            if (fact.Count < 2)
            {
                return;
            }

            float now = Clock.Time;
            int wanted = fact.Count < _settings.MaxTrails ? fact.Count : _settings.MaxTrails;

            // Bajas recientes que ya tienen estela (de una multibaja anterior de la misma ventana) cuentan como hechas.
            int alreadyTrailed = 0;
            for (int i = 0; i < _killCount; i++)
            {
                int slot = SlotFromOldest(i);
                if (_killTrailed[slot] && IsRecent(slot, now))
                {
                    alreadyTrailed++;
                }
            }

            int pending = wanted - alreadyTrailed;
            for (int i = 0; i < _killCount && pending > 0; i++)
            {
                int slot = SlotFromOldest(i);
                if (_killTrailed[slot] || !IsRecent(slot, now))
                {
                    continue;
                }

                _killTrailed[slot] = true;
                PublishTrail(_killPositions[slot]);
                pending--;
            }

            for (; pending > 0; pending--)
            {
                PublishTrail(fact.Position);
            }

            var cue = new MultiKillCue(fact.Count);
            MultiKillCount++;
            Cues.Publish(in cue);

            if (_settings.PlaySound && _settings.Volume01 > 0f)
            {
                var sound = new SoundCue(SoundFor(fact.Count), fact.Position, _settings.Volume01, 1f);
                Cues.Publish(in sound);
            }
        }

        private void OnResync(in WorldResyncRequested request)
        {
            _killCount = 0;
            _killHead = 0;
        }

        private void PublishTrail(Vector3 from)
        {
            var cue = new KillTrailCue(from);
            TrailCount++;
            Cues.Publish(in cue);
        }

        private bool IsRecent(int slot, float now)
        {
            float age = now - _killTimes[slot];
            return age >= 0f && age <= _settings.KillMemorySeconds;
        }

        /// <summary>Índice del arreglo de la i-ésima baja recordada, de la más vieja a la más nueva.</summary>
        private int SlotFromOldest(int i)
        {
            int oldest = (_killHead - _killCount + KillMemoryCapacity) % KillMemoryCapacity;
            return (oldest + i) % KillMemoryCapacity;
        }
    }
}
