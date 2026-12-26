// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Relevo del observador de la compuerta (PED-W18-01). <c>ScopeBuilder</c> toma el <see cref="ICueGateObserver"/>
    /// del registro al armar el ámbito, antes de que un check pueda engancharse; este relevo queda registrado (sólo en el
    /// editor) y el check de WP-18 apunta <see cref="Target"/> a su <c>CueRecorder</c> por reflexión
    /// (<c>VfxEscena.ApuntarRelevo</c>). Sin destino no hace nada. No asigna memoria.
    /// </summary>
    public sealed class SpCueGateObserverRelay : ICueGateObserver, ICueReleaseObserver
    {
        /// <summary>Observador real (el registrador del check); null = no hace nada.</summary>
        public ICueGateObserver Target { get; set; }

        public void OnCuePassed(string effectCode, Type cueType)
        {
            ICueGateObserver target = Target;
            if (target != null)
            {
                target.OnCuePassed(effectCode, cueType);
            }
        }

        public void OnCueReleased(string effectCode, Type cueType)
        {
            (Target as ICueReleaseObserver)?.OnCueReleased(effectCode, cueType);
        }

        public void OnCueBlocked(string effectCode, Type cueType)
        {
            ICueGateObserver target = Target;
            if (target != null)
            {
                target.OnCueBlocked(effectCode, cueType);
            }
        }
    }
}
