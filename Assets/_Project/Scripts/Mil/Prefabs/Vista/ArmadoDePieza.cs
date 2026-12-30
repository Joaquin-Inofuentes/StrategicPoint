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
        static readonly Dictionary<long, int> primera = new Dictionary<long, int>(8192);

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
        // Listas de trabajo reusadas (la malla copia los datos): armar una pieza no pide memoria nueva por cada grupo.
        static readonly List<Vector3> v = new List<Vector3>(4096);
        static readonly List<Vector2> uv = new List<Vector2>(4096);
        static readonly List<int> tris = new List<int>(8192);

        static Mesh Malla(Grupo g, string paleta, string nombre)
        {
            v.Clear(); uv.Clear(); tris.Clear();
            foreach (var kv in g.PorMaterial)
            {
                int inicio = v.Count; var celda = Materiales.Uv(Materiales.Resolver((Mat)kv.Key, paleta));
                foreach (var p in kv.Value.V) { v.Add(p - g.Pivote); uv.Add(celda); }
                foreach (var t in kv.Value.T) tris.Add(inicio + t);
            }
            int n = v.Count; var caras = new Vector3[tris.Count / 3];
            // caras que comparten posicion: lista enlazada en arreglos (sin crear una lista por punto)
            primera.Clear();
            var punto = new int[n]; var sigue = new int[n]; var cara = new int[n];
            for (int i = 0; i < n; i++) cara[i] = -1;
            for (int i = 0; i < caras.Length; i++)
            {
                int a = tris[3 * i], b = tris[3 * i + 1], c = tris[3 * i + 2];
                caras[i] = Vector3.Cross(v[b] - v[a], v[c] - v[a]).normalized;
                cara[a] = cara[b] = cara[c] = i;
            }
            for (int x = 0; x < n; x++)
            {
                var p = v[x];
                long clave = ((long)(Mathf.RoundToInt(p.x * 10000f) & 0x1FFFFF) << 42) | ((long)(Mathf.RoundToInt(p.y * 10000f) & 0x1FFFFF) << 21) | (long)(Mathf.RoundToInt(p.z * 10000f) & 0x1FFFFF);
                if (!primera.TryGetValue(clave, out int h)) { primera[clave] = x; punto[x] = x; sigue[x] = -1; }
                else { punto[x] = h; sigue[x] = sigue[h]; sigue[h] = x; }
            }
            var normales = new Vector3[n];
            for (int x = 0; x < n; x++)
            {
                if (cara[x] < 0) { normales[x] = Vector3.up; continue; }
                var propia = caras[cara[x]]; var suma = Vector3.zero;
                for (int y = punto[x]; y >= 0; y = sigue[y])
                    if (cara[y] >= 0 && Vector3.Dot(propia, caras[cara[y]]) > 0.766f) suma += caras[cara[y]];
                normales[x] = suma.sqrMagnitude > 1e-6f ? suma.normalized : propia.sqrMagnitude > 0.5f ? propia : Vector3.up;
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
            if (conColision && !ColisionMovil(f, h.Plano, nodos, raiz))
                for (int i = 0; i < h.Plano.Colisiones.Count; i++)
                {
                    var c = h.Plano.Colisiones[i];
                    var t = Nodo(raiz, "Colision" + i, c.Centro);
                    t.gameObject.AddComponent<BoxCollider>().size = c.Tam;
                }
            return h.Plano;
        }

        // Estructuras con hojas o plataformas moviles: la caja viaja con la parte que se mueve y el vano queda libre al abrir.
        // Una caja para la mayor parte movil y hasta dos para lo fijo a los costados.
        static bool ColisionMovil(FichaDePieza f, PlanoDePieza p, Dictionary<Grupo, Transform> nodos, Transform raiz)
        {
            bool estructura = false; foreach (var e in f.Etiquetas) if (e == "estructura") estructura = true;
            if (!estructura || f.Clase != ClaseDePieza.Interactuable) return false;
            var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue); var max = -min;
            Grupo mayor = null; float volumen = 0f; var mMin = Vector3.zero; var mMax = Vector3.zero;
            foreach (var g in p.Grupos)
            {
                if (g.Movimiento != Mov.Desliza && g.Movimiento != Mov.Rota) continue;
                var a = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue); var b = -a;
                foreach (var m in g.PorMaterial.Values) foreach (var v in m.V) { a = Vector3.Min(a, v); b = Vector3.Max(b, v); }
                if (a.x > b.x) continue;
                min = Vector3.Min(min, a); max = Vector3.Max(max, b);
                var t = b - a; float vol = Mathf.Max(0.05f, t.x) * Mathf.Max(0.05f, t.y) * Mathf.Max(0.05f, t.z);
                if (vol > volumen) { volumen = vol; mayor = g; mMin = a; mMax = b; }
            }
            if (mayor == null) return false;
            Caja(nodos[mayor], (mMin + mMax) * 0.5f - mayor.Pivote, mMax - mMin, 0);
            p.Limites(out var sMin, out var sMax);
            var d = sMax - sMin; int n = 1;
            if (min.x - sMin.x > 0.08f) Caja(raiz, new Vector3((sMin.x + min.x) * 0.5f, (sMin.y + sMax.y) * 0.5f, (sMin.z + sMax.z) * 0.5f), new Vector3(min.x - sMin.x, d.y, d.z), n++);
            if (sMax.x - max.x > 0.08f) Caja(raiz, new Vector3((sMax.x + max.x) * 0.5f, (sMin.y + sMax.y) * 0.5f, (sMin.z + sMax.z) * 0.5f), new Vector3(sMax.x - max.x, d.y, d.z), n);
            return true;
        }

        static void Caja(Transform padre, Vector3 centro, Vector3 tam, int i) =>
            Nodo(padre, "Colision" + i, centro).gameObject.AddComponent<BoxCollider>().size = Vector3.Max(tam, Vector3.one * 0.05f);

        public static Transform Nodo(Transform padre, string nombre, Vector3 pos)
        {
            var t = new GameObject(nombre) { hideFlags = HideFlags.DontSave }.transform;
            t.SetParent(padre, false); t.localPosition = pos;
            return t;
        }
    }
}
