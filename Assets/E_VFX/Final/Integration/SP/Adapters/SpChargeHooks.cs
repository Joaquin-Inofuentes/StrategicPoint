// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Operacion;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Eventos <b>de instancia</b> con el objeto como argumento (un manejador sirve a todas las instancias):
    /// <list type="bullet">
    /// <item><c>CargaExplosiva.AlPlantar</c> (<c>Operacion/CargaExplosiva.cs:74</c>, en <c>:316</c>) → carga iniciada,
    /// con autor <c>Plantador</c> (<c>:53</c>).</item>
    /// <item><c>CargaExplosiva.AlExplotar</c> (<c>:75</c>, en <c>:438</c>, después de <c>ExplodeAt</c> en <c>:409</c>) →
    /// carga completada y aviso de explosión de carga al deduplicador (centro <c>+1,5 m</c> como en <c>:402</c> y radio
    /// <c>RadioDeExplosion</c>, <c>:29</c>): gana al eco de su <c>ExplodeAt</c>.</item>
    /// <item><c>OperacionTerminal.Completado</c> (<c>Operacion/OperacionTerminal.cs:42</c>, en <c>:364</c>) → terminal.</item>
    /// </list>
    /// Regla I-8: cada <c>+=</c> tiene su <c>-=</c> (al podar un objeto destruido y al desarmar).
    /// </summary>
    public sealed class SpChargeHooks : IDisposable
    {
        private const float ChargeHeight = 1.5f;

        private readonly SpBridgeContext _context;
        private readonly List<CargaExplosiva> _charges = new List<CargaExplosiva>(8);
        private readonly List<OperacionTerminal> _terminals = new List<OperacionTerminal>(2);

        public SpChargeHooks(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public int ChargeCount => _charges.Count;

        public int TerminalCount => _terminals.Count;

        public void Attach(CargaExplosiva charge)
        {
            if (charge != null && !_charges.Contains(charge))
            {
                _charges.Add(charge);
                charge.AlPlantar += OnPlanted;
                charge.AlExplotar += OnExploded;
            }
        }

        public void Attach(OperacionTerminal terminal)
        {
            if (terminal != null && !_terminals.Contains(terminal))
            {
                _terminals.Add(terminal);
                terminal.Completado += OnTerminalDone;
            }
        }

        /// <summary>Suelta lo destruido (o todo, al desarmar).</summary>
        public void Prune(bool all)
        {
            for (int i = _charges.Count - 1; i >= 0; i--)
            {
                CargaExplosiva charge = _charges[i];
                if (all || charge == null)
                {
                    charge.AlPlantar -= OnPlanted;
                    charge.AlExplotar -= OnExploded;
                    _charges.RemoveAt(i);
                }
            }

            for (int i = _terminals.Count - 1; i >= 0; i--)
            {
                OperacionTerminal terminal = _terminals[i];
                if (all || terminal == null)
                {
                    terminal.Completado -= OnTerminalDone;
                    _terminals.RemoveAt(i);
                }
            }
        }

        public void Dispose()
        {
            Prune(true);
        }

        private void OnPlanted(CargaExplosiva charge)
        {
            SpObjectiveAdapter.Publish(_context, SubObjectiveKind.Charge, SubObjectiveStage.Started, _context.Ids.For(charge),
                SpEntityIds.ForSoldier(charge.Plantador), charge.transform.position);
        }

        private void OnExploded(CargaExplosiva charge)
        {
            EntityId id = _context.Ids.For(charge);
            EntityId planter = SpEntityIds.ForSoldier(charge.Plantador);
            Vector3 center = charge.transform.position + Vector3.up * ChargeHeight;
            var report = new ExplosionReport(ExplosionSource.Charge, ExplosionKind.Shell, center, Vector3.up,
                CargaExplosiva.RadioDeExplosion, 1f, _context.Surfaces.Ground, false, planter, id, _context.Now);
            _context.Explosions.Report(in report);
            SpObjectiveAdapter.Publish(_context, SubObjectiveKind.Charge, SubObjectiveStage.Completed, id, planter, center);
        }

        private void OnTerminalDone(OperacionTerminal terminal)
        {
            SpObjectiveAdapter.Publish(_context, SubObjectiveKind.Terminal, SubObjectiveStage.Completed, _context.Ids.For(terminal),
                EntityId.None, terminal.transform.position);
        }
    }
}
