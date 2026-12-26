// VFXFinal · auditoría 25/12 (EC-01)
using System;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Core;
using global::SP.Operacion;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Bombardeo de apoyo de cada tramo: pide <c>BombardmentRequested</c> lejos del jugador (y junto a una torre que
    /// cae). Lo resuelve <c>BombardmentModel</c> del ámbito: sólo se ve y se oye, no daña nada del juego.
    /// </summary>
    internal sealed class SpDressingArtillery : IDisposable
    {
        private const float FirstDelay = 12f;
        private const float Interval = 60f;
        private const int SalvosPerSegment = 3;
        private const float Ahead = 22f;
        private const float Radius = 6f;
        private const int Shells = 5;
        private const float SalvoSeconds = 5f;

        private readonly SpBridgeContext _context;
        private SegmentMask _segment = SegmentMask.None;
        private float _next;
        private int _fired;
        private int _seed = 1;

        public SpDressingArtillery(SpBridgeContext context)
        {
            _context = context;
            TorreDestruible.Cayo += OnTowerFell;
        }

        public void Sample(float now, SegmentMask segment)
        {
            if (segment != _segment)
            {
                _segment = segment;
                _fired = 0;
                _next = now + FirstDelay;
            }

            if (segment == SegmentMask.None || _fired >= SalvosPerSegment || now < _next)
            {
                return;
            }

            Soldier player = SpPlayerLookup.Possessed();
            if (player == null)
            {
                return;
            }

            Camera camera = CamaraPrincipal.Actual;
            Vector3 forward = Vector3.ProjectOnPlane(camera != null ? camera.transform.forward : player.transform.forward, Vector3.up);
            forward = forward.sqrMagnitude > 1e-4f ? forward.normalized : Vector3.forward;
            Request(player.transform.position + forward * Ahead);
            _fired++;
            _next = now + Interval;
        }

        public void Dispose()
        {
            TorreDestruible.Cayo -= OnTowerFell;
        }

        private void OnTowerFell(TorreDestruible tower)
        {
            if (tower != null)
            {
                Request(tower.transform.position + new Vector3(8f, 0f, 8f));
            }
        }

        private void Request(Vector3 center)
        {
            _context.Commands.Publish(new BombardmentRequested(center, Radius, Shells, SalvoSeconds, _seed++));
        }
    }
}
