// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Operacion;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Anillo de subida de la Operación → bengala verde (<c>SignalFlareRequested</c>; anexo D SP, 4, fila
    /// <c>SpObjectiveAdapter</c>: <c>ObjetivoDelAnillo(...)</c>; 2 Hz). <c>OperacionDirector.ObjetivoDelAnillo</c>
    /// (<c>Operacion/OperacionDirector.cs:526</c>, sólo lectura: tanque para abordar, plaza para resistir o helicóptero
    /// para extraer) es el árbitro único del anillo; cuando su objetivo cambia a uno nuevo, se pide una bengala ahí por
    /// <c>FlareSeconds</c>. Además (EX-01) pide una al cambiar de fase en el ancla de zona del objetivo.
    /// </summary>
    public sealed class SpRingObjectiveProbe : ISpProbe
    {
        private const float SameSpotSqr = 100f;

        private readonly SpBridgeContext _context;
        private Transform _last;
        private int _lastPhase = -1;
        private Vector3 _lastFlare = new Vector3(float.MaxValue, 0f, 0f);

        public SpRingObjectiveProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Sample(float now)
        {
            OperacionDirector director = OperacionDirector.Instancia;
            if (director == null || _context.Commands.IsMuted)
            {
                return;
            }

            // Una bengala por cada objetivo en curso (anclas de zona: 0 cuartel .. 5 helipuerto, igual que la fase).
            int phase = (int)director.Fase;
            Transform[] anchors = director.anclasDeZona;
            if (phase != _lastPhase && anchors != null && phase >= 0 && phase < anchors.Length && anchors[phase] != null)
            {
                _lastPhase = phase;
                Flare(anchors[phase].position);
            }

            director.ObjetivoDelAnillo(out Transform target, out _, out _);
            if (target != null && !ReferenceEquals(target, _last) && (target.position - _lastFlare).sqrMagnitude > SameSpotSqr)
            {
                Flare(target.position);
            }

            _last = target;
        }

        private void Flare(Vector3 position)
        {
            _lastFlare = position;
            _context.Commands.Publish(new SignalFlareRequested(position, SignalColor.Green, _context.Settings.FlareSeconds));
        }
    }
}
