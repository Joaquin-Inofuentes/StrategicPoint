// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Explosión que ocurrió en el juego, una sola vez aunque el juego la avise por varios lados (el puente la
    /// deduplica y descarta el EnvironmentHitEvent(Ground) que cada explosión publica). ExplosionMirrorModel la
    /// publica como ExplosionOccurred. Comando del contrato v2-SP: lo publica sólo el puente (SpGrenadeAdapter,
    /// SpExplosionAdapter).
    /// </summary>
    public readonly struct ExplosionObserved : IDomainCommand
    {
        /// <summary>Qué la produjo (el hecho v1 no lo lleva; lo leen los logros).</summary>
        public readonly ExplosionSource Source;

        /// <summary>Tipo de explosión de Fase 1 que mejor la representa.</summary>
        public readonly ExplosionKind Kind;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Normal de la superficie (Vector3.up si fue en el aire).</summary>
        public readonly Vector3 Normal;

        /// <summary>Radio de daño, en metros.</summary>
        public readonly float Radius;

        /// <summary>Fuerza relativa (0..1).</summary>
        public readonly float Power01;

        /// <summary>Superficie del suelo en el centro.</summary>
        public readonly SurfaceKind Surface;

        /// <summary>Quién la causó (el que lanzó o disparó; EntityId.None si no se sabe).</summary>
        public readonly EntityId Instigator;

        /// <summary>Qué explotó (el vehículo o la carga; EntityId.None para granadas y proyectiles).</summary>
        public readonly EntityId Emitter;

        public ExplosionObserved(
            ExplosionSource source, ExplosionKind kind, Vector3 position, Vector3 normal, float radius, float power01,
            SurfaceKind surface, EntityId instigator, EntityId emitter)
        {
            Source = source;
            Kind = kind;
            Position = position;
            Normal = normal;
            Radius = radius;
            Power01 = power01;
            Surface = surface;
            Instigator = instigator;
            Emitter = emitter;
        }
    }
}
