// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain.Ports
{
    /// <summary>
    /// Dónde está una entidad. En el juego lo implementa <c>Integration/SP/Ports/SpWorldPorts</c> (con
    /// <c>ActorRegistry.FindById</c>); en el showcase, <c>MockWorld</c>.
    /// </summary>
    public interface IEntityLocator
    {
        /// <summary>Posición (los pies) de la entidad. false si ya no existe.</summary>
        bool TryGetPosition(EntityId id, out Vector3 position);

        /// <summary>Punto al que apuntar para la zona pedida (cabeza o pecho). false si ya no existe.</summary>
        bool TryGetAimPoint(EntityId id, HitZone zone, out Vector3 point);
    }
}
