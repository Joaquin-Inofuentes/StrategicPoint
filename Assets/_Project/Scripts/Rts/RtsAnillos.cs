using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;

namespace SP.Rts
{
    // Los anillos de bando y de seleccion, con sus mallas compartidas.
    static class RtsAnillos
    {
        // Cada unidad nueva pedia sus mallas: los mismos tres o cuatro anillos y las dos piezas del obrero.
        static readonly Dictionary<(float, float), Mesh> anillos = new Dictionary<(float, float), Mesh>();

        public static Mesh Malla(float radio, float grosor)
        {
            if (!anillos.TryGetValue((radio, grosor), out var m) || m == null) anillos[(radio, grosor)] = m = MallaProcedural.Anillo(radio, grosor, 24);
            return m;
        }

        public static GameObject Crear(Transform padre, float radio, Color color, float grosor)
        {
            var go = new GameObject("Anillo");
            go.transform.SetParent(padre, false);
            go.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = Malla(radio, grosor);
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = KitDeEnemigo.Material("rts_anillo_" + ColorUtility.ToHtmlStringRGB(color), color, 0f, 0f, color);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }
    }
}
