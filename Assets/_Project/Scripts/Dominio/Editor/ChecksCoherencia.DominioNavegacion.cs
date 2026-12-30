using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Dominio;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // COH-DOM-OBST (A01, punto 10): vehiculos y torretas de Dominio recortan el NavMesh mientras estan quietos.
        [Coherencia("COH-DOM-OBST")]
        public static List<string> DomObst_VehiculosYTorretasEstorban()
        {
            var fallas = new List<string>();
            var go = new GameObject("coh_dom_vehiculo");
            var caja = go.AddComponent<BoxCollider>();
            caja.center = new Vector3(0f, 1f, 0f);
            caja.size = new Vector3(2.6f, 2f, 4.8f);
            var o = TiendaDeUnidades.Estorbar(go);
            if (o == null) fallas.Add("sin obstaculo");
            else if (!o.carving || !o.carveOnlyStationary || o.shape != NavMeshObstacleShape.Box || o.size != caja.size || o.center != caja.center)
                fallas.Add($"obstaculo mal puesto: carving={o.carving} soloQuieto={o.carveOnlyStationary} tamano={o.size}");
            if (TiendaDeUnidades.Estorbar(go) != o) fallas.Add("llamarlo dos veces agrega otro obstaculo");
            Object.DestroyImmediate(go);
            return fallas;
        }
    }
}
