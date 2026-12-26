// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Probes;
using global::SP.Core;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Partida restaurada: <c>PartidaGuardada.Restaurada</c> (<c>Core/PartidaGuardada.cs:57</c>, en <c>:269</c>, ya con
    /// <c>Restaurando</c> en falso, <c>:266</c>). En este orden (PED-W11-02): <c>WorldResyncRequested(SaveRestored)</c>
    /// (aunque el puente estuviera callado), olvido de la memoria del mundo (deduplicador, correlador, fuego), resync del
    /// rastreador de fase (la próxima fase sale con <c>IsJumpBack</c> y <c>PreviousPhase</c> real) y aviso a quienes
    /// buscan instancias. La carga de un sector no pasa por acá (es <c>SectorLoaded</c>, desde <c>Bootstrap/</c>).
    /// </summary>
    public sealed class SpSaveAdapter : IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly SpPhaseProbe _phase;
        private readonly IReadOnlyList<ISpWorldListener> _listeners;

        public SpSaveAdapter(SpBridgeContext context, SpPhaseProbe phase, IReadOnlyList<ISpWorldListener> listeners)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _phase = phase ?? throw new ArgumentNullException(nameof(phase));
            _listeners = listeners ?? Array.Empty<ISpWorldListener>();
            PartidaGuardada.Restaurada += OnRestored;
        }

        /// <summary>Restauraciones vistas desde que se armó el puente.</summary>
        public int RestoredCount { get; private set; }

        public void Dispose()
        {
            PartidaGuardada.Restaurada -= OnRestored;
        }

        private void OnRestored(PartidaGuardadaDatos data)
        {
            RestoredCount++;
            _context.Commands.PublishAlways(new WorldResyncRequested(ResyncReason.SaveRestored));
            _context.ResetWorldMemory();
            _phase.RequestResync();
            for (int i = 0; i < _listeners.Count; i++)
            {
                _listeners[i].OnWorldChanged();
            }
        }
    }
}
