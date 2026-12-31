using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // F4-G: revisa la malla armada de un vehiculo: piezas sueltas en el aire (no tocan, ni a traves de otras, al cuerpo principal)
    // y solidos cerrados con las caras para adentro.
    public static class GeometriaDeVehiculos
    {
        public const float Holgura = 0.035f;

        struct Pieza { public Bounds Caja; public float Volumen; public int Tris; public bool Cerrada; public string Donde; }

        public static IEnumerable<(string id, string ruta)> Tanques()
        {
            yield return ("juego-tanque", "Assets/_Project/Prefabs/ArteMundo/P_Veh_Tanque.prefab");
            yield return ("juego-blindado", "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab");
            foreach (var fam in LaminaDeModelos.FamiliasDeTanques)
                foreach (var linea in File.ReadAllLines("Assets/_Project/Resources/Mil/Prefabs/fichas/" + fam + ".txt"))
                    if (linea.StartsWith(fam + "-")) yield return (linea.Split('|')[0], "Assets/_Project/Resources/Mil/Prefabs/p/" + linea.Split('|')[0] + ".prefab");
        }

        public static void Revisar(GameObject go, List<string> sueltas, List<string> invertidas)
        {
            var piezas = new List<Pieza>();
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            {
                var r = mf.GetComponent<MeshRenderer>();
                if (r == null || !r.enabled || mf.sharedMesh == null) continue;
                Separar(mf.sharedMesh, mf.transform.localToWorldMatrix, mf.name, piezas);
            }
            if (piezas.Count == 0) { sueltas.Add("sin mallas"); return; }
            // Grupos de piezas que se tocan; el mayor (por triangulos) es el vehiculo.
            var grupo = Enumerable.Range(0, piezas.Count).ToArray();
            int Raiz(int i) { while (grupo[i] != i) i = grupo[i] = grupo[grupo[i]]; return i; }
            for (int i = 0; i < piezas.Count; i++)
            {
                var a = piezas[i].Caja; a.Expand(Holgura);
                for (int j = i + 1; j < piezas.Count; j++)
                    if (a.Intersects(piezas[j].Caja)) grupo[Raiz(i)] = Raiz(j);
            }
            var porGrupo = Enumerable.Range(0, piezas.Count).GroupBy(Raiz).OrderByDescending(g => g.Sum(i => piezas[i].Tris)).ToList();
            foreach (var g in porGrupo.Skip(1))
            {
                var p = piezas[g.First()];
                sueltas.Add($"{p.Donde} en {p.Caja.center.ToString("F2")} tam {p.Caja.size.ToString("F2")}");
            }
            foreach (var p in piezas)
                if (p.Cerrada && p.Volumen < -1e-5f) invertidas.Add($"{p.Donde} en {p.Caja.center.ToString("F2")} ({p.Volumen:0.0000} m3)");
        }

        // Componentes conexas de la malla (vertices soldados por posicion).
        static void Separar(Mesh m, Matrix4x4 a, string donde, List<Pieza> salida)
        {
            var v = m.vertices; var idx = new int[v.Length];
            var sitio = new Dictionary<Vector3Int, int>();
            var pos = new List<Vector3>();
            for (int i = 0; i < v.Length; i++)
            {
                var w = a.MultiplyPoint3x4(v[i]);
                var k = Vector3Int.RoundToInt(w * 2000f);
                if (!sitio.TryGetValue(k, out var n)) { sitio[k] = n = pos.Count; pos.Add(w); }
                idx[i] = n;
            }
            var padre = Enumerable.Range(0, pos.Count).ToArray();
            int Raiz(int i) { while (padre[i] != i) i = padre[i] = padre[padre[i]]; return i; }
            var t = m.triangles;
            for (int i = 0; i < t.Length; i += 3) { int x = idx[t[i]], y = idx[t[i + 1]], z = idx[t[i + 2]]; padre[Raiz(x)] = Raiz(y); padre[Raiz(y)] = Raiz(z); }
            float signo = a.determinant < 0f ? -1f : 1f;
            foreach (var g in Enumerable.Range(0, t.Length / 3).GroupBy(f => Raiz(idx[t[3 * f]])))
            {
                var caja = new Bounds(pos[idx[t[3 * g.First()]]], Vector3.zero);
                var aristas = new Dictionary<(int, int), int>();
                float vol = 0f; int tris = 0; Vector3 o = caja.center;
                foreach (var f in g)
                {
                    int x = idx[t[3 * f]], y = idx[t[3 * f + 1]], z = idx[t[3 * f + 2]];
                    caja.Encapsulate(pos[x]); caja.Encapsulate(pos[y]); caja.Encapsulate(pos[z]);
                    vol += signo * Vector3.Dot(pos[x] - o, Vector3.Cross(pos[y] - o, pos[z] - o)) / 6f;
                    tris++;
                    foreach (var (p, q) in new[] { (x, y), (y, z), (z, x) })
                    {
                        if (p == q) continue;
                        var k = p < q ? (p, q) : (q, p);
                        aristas.TryGetValue(k, out var s); aristas[k] = s + (p < q ? 1 : -1);
                    }
                }
                salida.Add(new Pieza { Caja = caja, Volumen = vol, Tris = tris, Cerrada = aristas.Values.All(s => s == 0), Donde = donde });
            }
        }

        public static GameObject Instanciar(string ruta)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            return p == null ? null : Object.Instantiate(p, Vector3.zero, Quaternion.identity);
        }

        // -executeMethod SP.EditorTools.GeometriaDeVehiculos.Informe -quit
        public static void Informe()
        {
            foreach (var (id, ruta) in Tanques())
            {
                var go = Instanciar(ruta);
                if (go == null) { Debug.Log("[Geo] falta " + ruta); continue; }
                var s = new List<string>(); var inv = new List<string>();
                Revisar(go, s, inv);
                Debug.Log($"[Geo] {id} sueltas={s.Count} invertidas={inv.Count} {string.Join(" ; ", s.Take(4))} | {string.Join(" ; ", inv.Take(4))}");
                Object.DestroyImmediate(go);
            }
        }
    }
}
