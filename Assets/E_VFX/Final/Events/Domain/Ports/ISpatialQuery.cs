// VFXFinal · WP-11 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain.Ports
{
    /// <summary>
    /// Consultas espaciales que el Model necesita del mundo. Fase 1: lo implementa <c>MockWorld</c> (Showcase);
    /// Fase 2: <c>LegacyWorldPorts</c> (IntegrationLegacy, sobre <c>Physics</c>).
    /// </summary>
    public interface ISpatialQuery
    {
        /// <summary>
        /// Escribe en <paramref name="buffer"/> las entidades dentro de la esfera y devuelve cuántas escribió
        /// (como máximo <c>buffer.Length</c>). No asigna memoria.
        /// </summary>
        int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer);

        /// <summary>Primer contacto del rayo; <c>default</c> (HasHit false) si no toca nada antes de <paramref name="maxDistance"/>.</summary>
        RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance);
    }
}
