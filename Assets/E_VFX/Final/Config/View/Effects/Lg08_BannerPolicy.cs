// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Qué hace LG-08 cuando llega un cartel con otro a la vista. En el juego, el fin de un tramo publica en el mismo cuadro
    /// <c>MissionCompleted</c> de la misión que termina y <c>MissionStarted</c> de la siguiente (WP-11): si el inicio pisara
    /// al festejo, "misión cumplida" no se vería nunca. Regla: cumplida y fallida interrumpen lo que haya (y reemplazan a
    /// otra cumplida o fallida); un inicio con algo a la vista espera en la cola (uno solo: el último) y sale al terminar.
    /// </summary>
    public static class Lg08_BannerPolicy
    {
        /// <summary>true si <paramref name="incoming"/> tiene que mostrarse ya, aunque haya un cartel a la vista.</summary>
        public static bool Interrupts(BannerKind showing, BannerKind incoming)
        {
            return incoming != BannerKind.MissionStart;
        }

        /// <summary>true si un cartel que llega con otro a la vista se guarda para después (en vez de descartarse).</summary>
        public static bool Queues(BannerKind showing, BannerKind incoming)
        {
            return !Interrupts(showing, incoming);
        }
    }
}
