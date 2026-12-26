// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain.Ports
{
    /// <summary>Qué hay en el suelo: material y altura. Lo usan, por ejemplo, BombardmentModel y GrenadeModel.</summary>
    public interface ISurfaceProbe
    {
        /// <summary>Material de la superficie en ese punto.</summary>
        SurfaceKind SurfaceAt(Vector3 point);

        /// <summary>Altura (Y de mundo) del suelo debajo de ese punto.</summary>
        float GroundHeightAt(Vector3 point);
    }
}
