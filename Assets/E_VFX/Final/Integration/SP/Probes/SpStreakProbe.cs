// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Presentation;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Racha y furia del jugador → <c>StreakObserved</c> y <c>MultiKillObserved</c> (anexo D SP, 4; 10 Hz). Lee
    /// <c>RachaDeBajas.Instancia</c> (<c>Presentation/RachaDeBajas.cs:21</c>, creado solo en <c>AfterSceneLoad</c>,
    /// <c>:54</c>): <c>Racha</c> (<c>:28</c>), <c>FuriaActiva</c> (<c>:29</c>), <c>FuriaRestante</c> (<c>:30</c>) y
    /// <c>Multikill</c> (<c>:27</c>). Publica sólo cuando cambia la racha, la furia o el segundo entero de furia que
    /// queda; una baja múltiple cuando <c>Multikill</c> sube y es 2 o más (<c>StreakMirrorModel</c> de W11 la deduplica).
    /// </summary>
    public sealed class SpStreakProbe : ISpProbe
    {
        private readonly SpBridgeContext _context;
        private int _streak;
        private bool _fury;
        private int _furySecond;
        private int _multiKill;
        private int _gameStreak;
        private float _gameStreakTime;

        public SpStreakProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Sample(float now)
        {
            RachaDeBajas streak = RachaDeBajas.Instancia;
            if (streak == null || _context.Commands.IsMuted)
            {
                return;
            }

            Soldier player = SpPlayerLookup.Possessed();
            EntityId playerId = SpEntityIds.ForSoldier(player);
            int level = streak.Racha;
            bool fury = streak.FuriaActiva;
            // El juego sólo pone la racha en 0 al morir o cambiar de soldado: pasada su ventana entre bajas ya no sigue viva
            // y el aura no tiene que quedar pegada a la pantalla (durante la furia se mantiene).
            if (level != _gameStreak)
            {
                _gameStreak = level;
                _gameStreakTime = now;
            }
            else if (!fury && now - _gameStreakTime > RachaDeBajas.EntreBajasDeFuria)
            {
                level = 0;
            }
            int furySecond = Mathf.CeilToInt(streak.FuriaRestante);
            if (level != _streak || fury != _fury || furySecond != _furySecond)
            {
                _streak = level;
                _fury = fury;
                _furySecond = furySecond;
                _context.Commands.Publish(new StreakObserved(playerId, level, fury, streak.FuriaRestante));
            }

            int multiKill = streak.Multikill;
            if (multiKill > _multiKill && multiKill >= 2 && player != null)
            {
                _context.Commands.Publish(new MultiKillObserved(playerId, multiKill, player.transform.position));
            }

            _multiKill = multiKill;
        }
    }
}
