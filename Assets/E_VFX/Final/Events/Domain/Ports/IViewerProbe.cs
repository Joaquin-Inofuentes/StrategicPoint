// VFXFinal · WP-11 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain.Ports
{
    /// <summary>Dónde está y hacia dónde mira el observador (la cámara del jugador o la de la estación).</summary>
    public interface IViewerProbe
    {
        /// <summary>Posición de mundo.</summary>
        Vector3 Position { get; }

        /// <summary>Dirección de la mirada (mundo, normalizada).</summary>
        Vector3 Forward { get; }
    }
}
