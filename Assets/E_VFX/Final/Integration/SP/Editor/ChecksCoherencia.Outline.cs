using System.Collections.Generic;
using DaVinci.VFXFinal.Integration.SP.Effects;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.View;
using SP.EditorTools;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Coherencia
{
    // PED-W25-04: la torre es objetivo (TorreDestruible) y obstaculo con material de efecto (ObstacleMarker): un solo id.
    public static class CoherenciaOutline
    {
        [Coherencia("COH-AVI-03")]
        public static List<string> Avi03_UnIdPorObjeto()
        {
            var f = new List<string>();
            var a = new GameObject("TorreCoh");
            var b = new GameObject("OtraCoh");
            try
            {
                var ids = new SpEntityIds();
                Component objetivo = a.AddComponent<BoxCollider>(), obstaculo = a.AddComponent<SphereCollider>();
                var id = ids.For(obstaculo);
                if (ids.For(objetivo) != id) f.Add("dos componentes del mismo objeto reciben ids distintos (sin outline en la torre)");
                if (ids.For(b.transform) == id) f.Add("dos objetos distintos comparten id");

                // El outline no le quita el enlace a la vista que lo puso.
                var link = a.AddComponent<EntityLink>();
                link.Assign(id);
                SpOutlineLinker.ReleaseLink(link, false);
                if (link == null || link.Id != id) f.Add("al soltar el outline se borro un enlace ajeno");
                SpOutlineLinker.ReleaseLink(link, true);
                if (a.GetComponent<EntityLink>() != null) f.Add("el enlace propio del outline no se saco");
            }
            finally
            {
                Object.DestroyImmediate(a);
                Object.DestroyImmediate(b);
            }
            return f;
        }
    }
}
