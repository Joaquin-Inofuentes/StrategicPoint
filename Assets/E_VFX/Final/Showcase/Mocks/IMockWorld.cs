// VFXFinal · WP-18 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Mundo simulado de una estación (Fase 1). Lo implementa <see cref="MockWorld"/>, que además es los tres puertos
    /// del dominio (ISpatialQuery, ISurfaceProbe, IViewerProbe). Todas las posiciones son de mundo, salvo la altura
    /// de <see cref="SetGround"/>, que es local a la estación.
    /// </summary>
    public interface IMockWorld
    {
        /// <summary>
        /// Da de alta una entidad (una esfera de radio <paramref name="radius"/>) en la posición del ancla de ese
        /// nombre o, si no hay ancla, del EntityLink con esa Key. Asigna el Id a todo EntityLink de la estación con
        /// Key == <paramref name="anchorName"/>.
        /// </summary>
        EntityId AddEntity(EntityKind kind, string anchorName, float radius);

        /// <summary>Material y altura del suelo; la altura en espacio local de la estación.</summary>
        void SetGround(SurfaceKind surface, float height);

        /// <summary>Material de la superficie alrededor de un ancla (y de las entidades dadas de alta en ella).</summary>
        void SetSurfaceAt(string anchorName, SurfaceKind surface);

        /// <summary>Posición de mundo de la entidad (Vector3.zero si no existe).</summary>
        Vector3 PositionOf(EntityId id);

        /// <summary>Mueve la entidad (posición de mundo).</summary>
        void SetPosition(EntityId id, Vector3 worldPosition);

        /// <summary>Borra entidades y superficies, vuelve el suelo al de la estación y limpia los Id de los EntityLink.</summary>
        void Clear();
    }
}
