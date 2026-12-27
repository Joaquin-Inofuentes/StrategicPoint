using UnityEngine;

namespace SP.Core
{
    // Physics.ClosestPoint solo vale para caja, esfera, capsula y malla convexa: con otro collider avisa en el log y devuelve
    // el mismo punto (distancia 0). Para esos se usa la caja envolvente.
    public static class PuntoMasCercanoDeCollider
    {
        public static Vector3 PuntoMasCercano(this Collider c, Vector3 punto)
            => c is BoxCollider || c is SphereCollider || c is CapsuleCollider || (c is MeshCollider m && m.convex)
                ? c.ClosestPoint(punto) : c.bounds.ClosestPoint(punto);
    }
}
