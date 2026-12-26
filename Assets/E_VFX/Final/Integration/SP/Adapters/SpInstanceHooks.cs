// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Operacion;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Descubre las instancias con eventos propios y les pone gancho (anexo D SP, 4; regla I-8: cada gancho se suelta).
    /// Sin <c>FindObjectOfType</c>: sólo lo que el juego publica.
    /// <list type="bullet">
    /// <item><c>OperacionDirector.Instancia</c> (<c>Operacion/OperacionDirector.cs:57</c>): <c>cargaPorton</c> (<c>:68</c>),
    /// <c>puestos[i].carga</c> (<c>:72</c>; campo en <c>:28</c>), <c>computadora</c> (<c>:80</c>), <c>Halcon</c>
    /// (<c>OperacionDirector.Final.cs:27</c>), <c>HeliDeLaAzotea</c> (<c>OperacionDirector.Mansion.cs:39</c>), <c>Jefe</c>
    /// (<c>OperacionDirector.Jefe.cs:52</c>).</item>
    /// <item><c>CargaExplosiva.Armadas</c> (<c>Operacion/CargaExplosiva.cs:64</c>), <c>HelicopteroEnemigo.Instancia</c>
    /// (<c>Operacion/HelicopteroEnemigo.cs:53</c>), <c>TanqueJefe.Instancia</c> (<c>Operacion/TanqueJefe.cs:83</c>).</item>
    /// </list>
    /// Revisa una vez por segundo (los helicópteros y el jefe aparecen en plena fase) y cuando cambia el mundo (sector
    /// cargado, partida restaurada). Poda lo destruido.
    /// </summary>
    public sealed class SpInstanceHooks : ISpProbe, ISpWorldListener, IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly SpChargeHooks _charges;
        private readonly List<ISpInstanceHook> _hooks = new List<ISpInstanceHook>(6);

        public SpInstanceHooks(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _charges = new SpChargeHooks(context);
        }

        /// <summary>Ganchos puestos ahora (cargas + terminales + helicópteros + tanques).</summary>
        public int HookCount => _charges.ChargeCount + _charges.TerminalCount + _hooks.Count;

        public void Sample(float now)
        {
            Scan();
        }

        public void OnWorldChanged()
        {
            Scan();
        }

        public void Dispose()
        {
            _charges.Dispose();
            for (int i = 0; i < _hooks.Count; i++)
            {
                _hooks[i].Dispose();
            }

            _hooks.Clear();
        }

        private void Scan()
        {
            _charges.Prune(false);
            Prune();
            OperacionDirector director = OperacionDirector.Instancia;
            if (director != null)
            {
                ScanDirector(director);
            }

            IReadOnlyList<CargaExplosiva> armed = CargaExplosiva.Armadas;
            for (int i = 0; i < armed.Count; i++)
            {
                _charges.Attach(armed[i]);
            }

            AttachAircraft(HelicopteroEnemigo.Instancia);
            AttachTank(TanqueJefe.Instancia);
        }

        private void ScanDirector(OperacionDirector director)
        {
            _charges.Attach(director.cargaPorton);
            _charges.Attach(director.computadora);
            PuestoDeVoladura[] posts = director.puestos ?? Array.Empty<PuestoDeVoladura>();
            for (int i = 0; i < posts.Length; i++)
            {
                _charges.Attach(posts[i]?.carga);
            }

            AttachAircraft(director.Halcon);
            AttachAircraft(director.HeliDeLaAzotea);
            AttachTank(director.Jefe);
        }

        private void AttachAircraft(HelicopteroEnemigo aircraft)
        {
            if (aircraft != null && !IsHooked(aircraft))
            {
                _hooks.Add(new SpAircraftHook(_context, aircraft));
            }
        }

        private void AttachTank(TanqueJefe tank)
        {
            if (tank != null && !IsHooked(tank))
            {
                _hooks.Add(new SpBossTankHook(_context, tank));
            }
        }

        private bool IsHooked(UnityEngine.Object target)
        {
            for (int i = 0; i < _hooks.Count; i++)
            {
                if (ReferenceEquals(_hooks[i].Target, target))
                {
                    return true;
                }
            }

            return false;
        }

        private void Prune()
        {
            for (int i = _hooks.Count - 1; i >= 0; i--)
            {
                if (_hooks[i].Target == null)
                {
                    _hooks[i].Dispose();
                    _hooks.RemoveAt(i);
                }
            }
        }
    }
}
