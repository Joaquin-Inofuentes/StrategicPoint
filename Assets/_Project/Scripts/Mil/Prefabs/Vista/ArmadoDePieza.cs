using System.Collections.Generic;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Convierte un plano en GameObjects. Mallas y planos en cache por (id, lod): 200 ciclos no crean mallas nuevas.
    public static class ArmadoDePieza
    {
        sealed class Hecho { public PlanoDePieza Plano; public readonly Dictionary<Grupo, Mesh> Mallas = new Dictionary<Grupo, Mesh>(); }
        static readonly Dictionary<string, Hecho> cache = new Dictionary<string, Hecho>();
        public static int EnCache => cache.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Vaciar()
        {
            foreach (var h in cache.Values)
                foreach (var m in h.Mallas.Values) if (m != null) SP.Ambiente.KitDeAmbiente.Borrar(m);
            cache.Clear();
        }

        static Hecho Obtener(FichaDePieza f, int lod)
        {
            string clave = f.Id + "#" + lod;
            if (cache.TryGetValue(clave, out var h) && Vivas(h)) return h;
            var plano = RegistroDeFamilias.Planear(f, lod);
            if (plano == null) return null;
            h = new Hecho { Plano = plano };
            foreach (var g in plano.Grupos)
            {
                if (g.PorMaterial.Count > 0) h.Mallas[g] = Malla(g, f.Paleta, f.Id + "/" + g.Nombre);
            }
            return cache[clave] = h;
        }

        static bool Vivas(Hecho h)
        {
            foreach (var m in h.Mallas.Values) if (m == null) return false;
            return true;
        }

        // Todos los colores del grupo en una malla (UV = celda de la paleta). Normales suavizadas por angulo (40 grados); vertices relativos al pivote.
        static Mesh Malla(Grupo g, string paleta, string nombre)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
            foreach (var kv in g.PorMaterial)
            {
                int inicio = v.Count; var celda = Materiales.Uv(Materiales.Resolver((Mat)kv.Key, paleta));
                foreach (var p in kv.Value.V) { v.Add(p - g.Pivote); uv.Add(celda); }
                foreach (var t in kv.Value.T) tris.Add(inicio + t);
            }
            int n = v.Count; var caras = new Vector3[tris.Count / 3];
            var porPunto = new Dictionary<Vector3Int, List<int>>();
            for (int i = 0; i < caras.Length; i++)
            {
                int a = tris[3 * i], b = tris[3 * i + 1], c = tris[3 * i + 2];
                caras[i] = Vector3.Cross(v[b] - v[a], v[c] - v[a]).normalized;
                for (int k = 0; k < 3; k++)
                {
                    var p = Vector3Int.RoundToInt(v[tris[3 * i + k]] * 10000f);
                    if (!porPunto.TryGetValue(p, out var l)) porPunto[p] = l = new List<int>();
                    l.Add(i);
                }
            }
            var normales = new Vector3[n];
            for (int i = 0; i < caras.Length; i++)
                for (int k = 0; k < 3; k++)
                {
                    int x = tris[3 * i + k];
                    var suma = Vector3.zero;
                    foreach (var j in porPunto[Vector3Int.RoundToInt(v[x] * 10000f)])
                        if (Vector3.Dot(caras[i], caras[j]) > 0.766f) suma += caras[j];
                    normales[x] = suma.sqrMagnitude > 1e-6f ? suma.normalized : caras[i].sqrMagnitude > 0.5f ? caras[i] : Vector3.up;
                }
            var m = new Mesh { name = nombre, hideFlags = HideFlags.DontSave };
            if (n > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(v); m.SetUVs(0, uv); m.normals = normales; m.SetTriangles(tris, 0); m.RecalculateBounds();
            return m;
        }

        // Crea bajo 'raiz' los grupos (jerarquia), renderers y colisiones. Devuelve el plano usado (null = sin familia).
        public static PlanoDePieza Armar(FichaDePieza f, Transform raiz, int lod, Dictionary<Grupo, Transform> nodos, bool conColision = true)
        {
            var h = Obtener(f, lod);
            if (h == null) return null;
            foreach (var g in h.Plano.Grupos)
            {
                var padre = g.Padre != null && nodos.TryGetValue(g.Padre, out var tp) ? tp : raiz;
                var pivotePadre = g.Padre != null ? g.Padre.Pivote : Vector3.zero;
                var t = Nodo(padre, g.Nombre, g.Pivote - pivotePadre);
                nodos[g] = t;
                if (h.Mallas.TryGetValue(g, out var malla))
                {
                    t.gameObject.AddComponent<MeshFilter>().sharedMesh = malla;
                    t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Materiales.Paleta;
                }
                if (g.OcultoEnReposo) t.gameObject.SetActive(false);
            }
            if (conColision)
                for (int i = 0; i < h.Plano.Colisiones.Count; i++)
                {
                    var c = h.Plano.Colisiones[i];
                    var t = Nodo(raiz, "Colision" + i, c.Centro);
                    t.gameObject.AddComponent<BoxCollider>().size = c.Tam;
                }
            return h.Plano;
        }

        public static Transform Nodo(Transform padre, string nombre, Vector3 pos)
        {
            var t = new GameObject(nombre) { hideFlags = HideFlags.DontSave }.transform;
            t.SetParent(padre, false); t.localPosition = pos;
            return t;
        }
    }
}
