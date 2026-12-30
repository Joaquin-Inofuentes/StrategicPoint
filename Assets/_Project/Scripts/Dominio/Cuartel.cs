using UnityEngine;
using SP.Combat;

namespace SP.Dominio
{
    // DOMINIO (7.H): base de un bando. Puntos donde aparecen los reclutas y los vehiculos comprados.
    public class Cuartel : MonoBehaviour
    {
        public TeamId bando;
        public Transform[] entregas;            // M_Entrega_<bando>_<n>: infanteria
        public Transform[] entregasVehiculo;

        int proxima, proximaDeVehiculo;

        public Vector3 SiguienteEntrega() => Siguiente(entregas, ref proxima);
        public Vector3 SiguienteEntregaDeVehiculo() => Siguiente(entregasVehiculo, ref proximaDeVehiculo);

        // Mirando al centro del mapa.
        public Quaternion Frente => Quaternion.Euler(0f, bando == TeamId.Player ? 0f : 180f, 0f);

        Vector3 Siguiente(Transform[] puntos, ref int indice)
        {
            if (puntos == null || puntos.Length == 0) return transform.position;
            var t = puntos[indice % puntos.Length];
            indice++;
            return t != null ? t.position : transform.position;
        }
    }
}
