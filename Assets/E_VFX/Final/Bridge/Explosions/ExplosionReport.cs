// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Un aviso de explosión de uno de los lados por donde el juego la cuenta (GrenadeExplodedEvent,
    /// VehicleDestroyedEvent, CargaExplosiva.AlExplotar, TorreDestruible.Cayo, GeneradorDelCuartel.Cayo, o el eco
    /// EnvironmentHitEvent(Ground) de Projectile.ExplodeAt). ExplosionDeduper los une.
    /// </summary>
    public readonly struct ExplosionReport
    {
        public readonly ExplosionSource Source;
        public readonly ExplosionKind Kind;
        public readonly Vector3 Position;
        public readonly Vector3 Normal;
        public readonly float Radius;
        public readonly float Power01;
        public readonly SurfaceKind Surface;

        /// <summary>false si la superficie es un valor de relleno (el aviso no la sabía).</summary>
        public readonly bool HasSurface;

        public readonly EntityId Instigator;
        public readonly EntityId Emitter;

        /// <summary>Segundos del reloj del ámbito al recibir el aviso.</summary>
        public readonly float Time;

        public ExplosionReport(
            ExplosionSource source, ExplosionKind kind, Vector3 position, Vector3 normal, float radius, float power01,
            SurfaceKind surface, bool hasSurface, EntityId instigator, EntityId emitter, float time)
        {
            Source = source;
            Kind = kind;
            Position = position;
            Normal = normal;
            Radius = radius;
            Power01 = power01;
            Surface = surface;
            HasSurface = hasSurface;
            Instigator = instigator;
            Emitter = emitter;
            Time = time;
        }

        /// <summary>El comando del contrato.</summary>
        public ExplosionObserved ToCommand()
        {
            return new ExplosionObserved(Source, Kind, Position, Normal, Radius, Power01, Surface, Instigator, Emitter);
        }
    }
}
