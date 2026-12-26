// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Vuelve todas las vistas a su estado inicial. Lo publica el ámbito al reiniciar el loop; no lleva datos.</summary>
    public readonly struct ResetCue : ICue
    {
    }
}
