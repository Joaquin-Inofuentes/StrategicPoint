using UnityEngine;
using SP.Presentation;

namespace SP.Combat
{
    // Base de las partes de Projectile. El estado sigue en campos de la fachada (es lo que resetea el reciclado);
    // aca se lo expone con los mismos nombres de siempre.
    internal abstract class ProjectileContexto
    {
        private protected readonly Projectile m;

        private protected ProjectileContexto(Projectile m) { this.m = m; }

        private protected float lifetime => m.Lifetime;
        private protected float hitRadius => m.HitRadius;
        private protected float groundImpactHeight => m.GroundImpactHeight;

        private protected ref int damage => ref m.damage;
        private protected ref int ownerId => ref m.ownerId;
        private protected ref TeamId ownerTeam => ref m.ownerTeam;
        private protected ref float age => ref m.age;
        private protected ref bool active => ref m.active;
        private protected ref ProjectilePool pool => ref m.pool;
        private protected ref Renderer cachedRenderer => ref m.cachedRenderer;
        private protected ref bool ownMaterialReady => ref m.ownMaterialReady;
        private protected ref System.Func<SP.Actors.Soldier, bool> predicadoObjetivo => ref m.predicadoObjetivo;
        private protected ref System.Func<SP.Actors.Soldier, bool> predicadoSupresion => ref m.predicadoSupresion;
        private protected ref float explosionRadius => ref m.explosionRadius;
        private protected ref float gravity => ref m.gravity;
        private protected ref Vector3 velocity => ref m.velocity;
        private protected ref float effectiveSpeed => ref m.effectiveSpeed;
        private protected ref SP.Vehicles.Vehicle ignoreVehicle => ref m.ignoreVehicle;
        private protected ref float multiplicadorVsVehiculo => ref m.multiplicadorVsVehiculo;
        private protected ref bool mataLivianos => ref m.mataLivianos;
        private protected ref bool whizzPlayed => ref m.whizzPlayed;
        private protected ref float vidaExtra => ref m.vidaExtra;
        private protected ref bool esDeVehiculoEnemigo => ref m.esDeVehiculoEnemigo;
        private protected ref Transform halo => ref m.halo;
        private protected ref SpriteRenderer haloSr => ref m.haloSr;
        private protected ref bool ocultaPorCamara => ref m.ocultaPorCamara;
        private protected ref Vector3 escalaBase => ref m.escalaBase;
        private protected ref Vector3 origenDeVuelo => ref m.origenDeVuelo;
        private protected ref Collider pendienteCol => ref m.pendienteCol;
        private protected ref Vector3 pendientePunto => ref m.pendientePunto;
        private protected ref Vector3 pendienteNormal => ref m.pendienteNormal;
        private protected ref float proximaSupresion => ref m.proximaSupresion;
        private protected ref SP.Vehicles.Vehicle impactoDirecto => ref m.impactoDirecto;
        private protected ref bool ultimoImpactoFueCabeza => ref m.ultimoImpactoFueCabeza;

        private protected EstiloDeTrazadora Estilo { get => m.Estilo; set => m.Estilo = value; }
        private protected WeaponKind Arma { get => m.Arma; set => m.Arma = value; }

        private protected Transform transform => m.transform;
        private protected string name => m.name;
        private protected T GetComponent<T>() => m.GetComponent<T>();

        private protected void Expire() => m.Expire();
        private protected void Explode(Vector3 point) => m.Explode(point);
    }
}
