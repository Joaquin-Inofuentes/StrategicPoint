// VFXFinal · WP-13 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Una sonda con su frecuencia en el bucle único del puente (I-7): período 0 = cada cuadro. El tiempo es el del
    /// ámbito (se congela en pausa). Si la sonda lanza, queda apagada (se avisa una vez) y el resto sigue.
    /// </summary>
    public sealed class SpProbeSlot
    {
        public SpProbeSlot(ISpProbe probe, float periodSeconds)
        {
            Probe = probe ?? throw new ArgumentNullException(nameof(probe));
            Period = Math.Max(0f, periodSeconds);
            Next = float.NegativeInfinity;
        }

        public ISpProbe Probe { get; }

        /// <summary>Segundos entre muestras (0 = cada cuadro).</summary>
        public float Period { get; }

        /// <summary>Próxima muestra (tiempo del ámbito).</summary>
        public float Next { get; private set; }

        /// <summary>true si lanzó una excepción y quedó apagada.</summary>
        public bool Faulted { get; private set; }

        public bool IsDue(float now) => !Faulted && (Period <= 0f || now >= Next);

        public void Ran(float now)
        {
            Next = now + Period;
        }

        public void Fault()
        {
            Faulted = true;
        }
    }
}
