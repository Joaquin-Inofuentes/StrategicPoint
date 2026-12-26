// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Qué hace un modelo del juego con <c>WorldResyncRequested</c>. <see cref="ResyncReason.SaveRestored"/> y
    /// <see cref="ResyncReason.PhaseJump"/> cambian el mundo de golpe: los espejos olvidan lo que llevaban y los
    /// contadores de logros se reinician. <see cref="ResyncReason.SectorLoaded"/> pasa en plena partida (la Operación
    /// carga sectores aditivos al cambiar de tramo): no se olvida nada, porque se perdería el cierre del tramo.
    /// </summary>
    public static class ResyncPolicy
    {
        /// <summary>true si el modelo tiene que olvidar su estado.</summary>
        public static bool IsHard(ResyncReason reason)
        {
            return reason == ResyncReason.SaveRestored || reason == ResyncReason.PhaseJump;
        }
    }
}
