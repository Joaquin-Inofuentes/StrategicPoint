using System.Collections.Generic;
using System.Linq;
using SP.Vida.Fauna;
using UnityEngine;

namespace SP.EditorTools
{
    // F4-G: piezas de un animal que no tocan al cuerpo (manchas, cuernos o colas flotando). A diferencia de GeometriaDeVehiculos, que
    // compara cajas, aca se compara la superficie: una mancha sobre un tronco redondo tiene la caja cruzada y aun asi flota.
    public static class PiezasDespegadas
    {
        sealed class Pieza
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<int> T = new List<int>();
            public Bounds Caja;
            public string Donde;
            public int Numero;
            public Transform Hueso;
        }

        // Devuelve las piezas (o grupos de piezas) separadas del grupo principal, con su distancia al mas cercano.
        public static List<string> Revisar(CuerpoAnimal c, float holgura)
        {
            var piezas = new List<Pieza>();
            foreach (var r in c.Renderers) Separar(r.GetComponent<MeshFilter>().sharedMesh, r.transform.localToWorldMatrix, r.name, piezas);
            var salida = new List<string>();
            foreach (var g in Agrupar(piezas, holgura).Skip(1))
            {
                var p = piezas[g.OrderByDescending(i => piezas[i].T.Count).First()];
                salida.Add($"{p.Donde} en {p.Caja.center.ToString("F2")} tam {p.Caja.size.ToString("F2")} ({g.Count})");
            }
            return salida;
        }

        // Calcula el corrimiento de cada pieza suelta (o grupo) hasta el cuerpo y lo guarda en Resources/.../ajustes.txt.
        //   unity_cola.sh ajus -nographics -executeMethod SP.EditorTools.PiezasDespegadas.Ajustar -quit
        public static void Ajustar()
        {
            const string ruta = "Assets/_Project/Resources/Vida/Animales/ajustes.txt";
            var vista = new VistaAnimales();
            var total = CuerpoAnimal.Ajustes; total.Clear();
            var mayor = new Dictionary<string, float>();
            foreach (var f in FabricaAnimales.Cargar().Todos)
                for (int pasada = 0; pasada < 5; pasada++)
                {
                    CuerpoAnimal.VaciarCache();
                    CuerpoAnimal.Registro = new List<(Transform, int, Mesh, Matrix4x4)>();
                    var padre = new GameObject("x");
                    var c = (CuerpoAnimal)vista.Armar(f, padre.transform);
                    c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
                    float h = Holgura(c);
                    var piezas = new List<Pieza>();
                    foreach (var (hueso, n, malla, local) in CuerpoAnimal.Registro)
                    {
                        var p = new Pieza { Donde = hueso.name, Numero = n, Hueso = hueso };
                        var m = hueso.localToWorldMatrix * local;
                        foreach (var v in malla.vertices) p.V.Add(m.MultiplyPoint3x4(v));
                        p.T.AddRange(malla.triangles);
                        if (p.V.Count == 0) continue;
                        p.Caja = new Bounds(p.V[0], Vector3.zero);
                        foreach (var v in p.V) p.Caja.Encapsulate(v);
                        piezas.Add(p);
                    }
                    CuerpoAnimal.Registro = null;
                    var grupos = Agrupar(piezas, h * 0.7f);   // mas exigente que la prueba
                    var cuerpo = grupos[0].SelectMany(i => new[] { piezas[i] }).ToList();
                    bool movio = false;
                    foreach (var g in grupos.Skip(1))
                    {
                        float mejor = float.MaxValue; Vector3 salto = default;
                        foreach (var i in g)
                            foreach (var b in cuerpo)
                            {
                                Acercar(piezas[i], b, 1f, ref mejor, ref salto);
                                Acercar(b, piezas[i], -1f, ref mejor, ref salto);
                            }
                        if (mejor == float.MaxValue) continue;
                        // un poco adentro: apenas rozar en un punto seguia viendose despegado
                        float hondo = g.Min(i => Mathf.Min(piezas[i].Caja.extents.x, Mathf.Min(piezas[i].Caja.extents.y, piezas[i].Caja.extents.z)));
                        var mundo = salto + salto.normalized * Mathf.Min(hondo, h * 2f);
                        foreach (var i in g)
                        {
                            var p = piezas[i];
                            var clave = CuerpoAnimal.ClaveDePieza(f.Id, p.Donde, p.Numero);
                            total.TryGetValue(clave, out var antes);
                            total[clave] = antes + p.Hueso.InverseTransformVector(mundo);
                        }
                        mayor[f.Id] = Mathf.Max(mayor.TryGetValue(f.Id, out var x) ? x : 0f, mundo.magnitude / Mathf.Max(c.Alto, c.Largo));
                        movio = true;
                    }
                    Object.DestroyImmediate(padre);
                    if (!movio) break;
                }
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var lineas = total.OrderBy(x => x.Key, System.StringComparer.Ordinal)
                .Select(x => x.Key + "|" + x.Value.x.ToString("0.#####", inv) + "|" + x.Value.y.ToString("0.#####", inv) + "|" + x.Value.z.ToString("0.#####", inv));
            System.IO.File.WriteAllText(ruta, "# id|hueso|pieza|x|y|z  (generado por PiezasDespegadas.Ajustar)\n" + string.Join("\n", lineas) + "\n");
            CuerpoAnimal.VaciarCache();
            Debug.Log($"[Ajustes] {total.Count} piezas en {mayor.Count} animales; los mayores: " + string.Join(", ", mayor.OrderByDescending(x => x.Value).Take(12).Select(x => x.Key + " " + (x.Value * 100f).ToString("0") + "%")));
        }

        public static float Holgura(CuerpoAnimal c) => Mathf.Max(0.002f, Mathf.Max(c.Alto, c.Largo) * 0.006f);

        static void Acercar(Pieza a, Pieza b, float signo, ref float mejor, ref Vector3 salto)
        {
            // distancia minima posible entre cajas: si ya es peor que lo hallado no hay que mirar los triangulos
            var d = Vector3.Max(Vector3.zero, Vector3.Max(a.Caja.min - b.Caja.max, b.Caja.min - a.Caja.max));
            if (d.sqrMagnitude >= mejor) return;
            foreach (var p in a.V)
                for (int j = 0; j < b.T.Count; j += 3)
                {
                    var q = MasCercano(p, b.V[b.T[j]], b.V[b.T[j + 1]], b.V[b.T[j + 2]]);
                    float s = (q - p).sqrMagnitude;
                    if (s < mejor) { mejor = s; salto = (q - p) * signo; }
                }
        }

        // Grupos de piezas que se tocan, el del cuerpo (mas triangulos) primero.
        static List<List<int>> Agrupar(List<Pieza> piezas, float holgura)
        {
            var grupo = Enumerable.Range(0, piezas.Count).ToArray();
            int Raiz(int i) { while (grupo[i] != i) i = grupo[i] = grupo[grupo[i]]; return i; }
            for (int i = 0; i < piezas.Count; i++)
            {
                var a = piezas[i].Caja; a.Expand(holgura * 2f);
                for (int j = i + 1; j < piezas.Count; j++)
                {
                    if (Raiz(i) == Raiz(j) || !a.Intersects(piezas[j].Caja)) continue;
                    if (Tocan(piezas[i], piezas[j], holgura)) grupo[Raiz(i)] = Raiz(j);
                }
            }
            return Enumerable.Range(0, piezas.Count).GroupBy(Raiz).Select(g => g.ToList()).OrderByDescending(g => g.Sum(i => piezas[i].T.Count)).ToList();
        }

        static void Separar(Mesh m, Matrix4x4 a, string donde, List<Pieza> salida)
        {
            var v = m.vertices; var idx = new int[v.Length];
            var sitio = new Dictionary<Vector3Int, int>(); var pos = new List<Vector3>();
            for (int i = 0; i < v.Length; i++)
            {
                var w = a.MultiplyPoint3x4(v[i]); var k = Vector3Int.RoundToInt(w * 5000f);
                if (!sitio.TryGetValue(k, out var n)) { sitio[k] = n = pos.Count; pos.Add(w); }
                idx[i] = n;
            }
            var padre = Enumerable.Range(0, pos.Count).ToArray();
            int Raiz(int i) { while (padre[i] != i) i = padre[i] = padre[padre[i]]; return i; }
            var t = m.triangles;
            for (int i = 0; i < t.Length; i += 3) { int x = idx[t[i]], y = idx[t[i + 1]], z = idx[t[i + 2]]; padre[Raiz(x)] = Raiz(y); padre[Raiz(y)] = Raiz(z); }
            foreach (var g in Enumerable.Range(0, t.Length / 3).GroupBy(f => Raiz(idx[t[3 * f]])))
            {
                var p = new Pieza { Donde = donde, Caja = new Bounds(pos[idx[t[3 * g.First()]]], Vector3.zero) };
                var local = new Dictionary<int, int>();
                foreach (var f in g)
                    for (int k = 0; k < 3; k++)
                    {
                        int n = idx[t[3 * f + k]];
                        if (!local.TryGetValue(n, out var q)) { local[n] = q = p.V.Count; p.V.Add(pos[n]); p.Caja.Encapsulate(pos[n]); }
                        p.T.Add(q);
                    }
                salida.Add(p);
            }
        }

        // Se tocan si una arista de una atraviesa un triangulo de la otra, si una queda adentro de la otra o si se arriman a menos de la holgura.
        static bool Tocan(Pieza a, Pieza b, float holgura) => Cruza(a, b) || Cruza(b, a) || Adentro(a, b) || Adentro(b, a) || Cerca(a, b, holgura) || Cerca(b, a, holgura);

        static bool Cruza(Pieza a, Pieza b)
        {
            var caja = b.Caja; caja.Expand(0.001f);
            for (int i = 0; i < a.T.Count; i += 3)
                for (int k = 0; k < 3; k++)
                {
                    Vector3 p = a.V[a.T[i + k]], q = a.V[a.T[i + (k + 1) % 3]];
                    var seg = new Bounds((p + q) * 0.5f, new Vector3(Mathf.Abs(p.x - q.x), Mathf.Abs(p.y - q.y), Mathf.Abs(p.z - q.z)));
                    if (!caja.Intersects(seg)) continue;
                    for (int j = 0; j < b.T.Count; j += 3)
                        if (Atraviesa(p, q - p, b.V[b.T[j]], b.V[b.T[j + 1]], b.V[b.T[j + 2]], out var s) && s <= 1f) return true;
                }
            return false;
        }

        static bool Atraviesa(Vector3 o, Vector3 d, Vector3 a, Vector3 b, Vector3 c, out float s)
        {
            s = 0f;
            Vector3 e1 = b - a, e2 = c - a, h = Vector3.Cross(d, e2);
            float det = Vector3.Dot(e1, h);
            if (Mathf.Abs(det) < 1e-12f) return false;
            float f = 1f / det; var t = o - a;
            float u = f * Vector3.Dot(t, h); if (u < 0f || u > 1f) return false;
            var q = Vector3.Cross(t, e1);
            float v = f * Vector3.Dot(d, q); if (v < 0f || u + v > 1f) return false;
            s = f * Vector3.Dot(e2, q);
            return s >= 0f;
        }

        // El primer vertice de 'a' dentro del solido 'b' (rayo en una direccion cualquiera: cantidad impar de cruces).
        static bool Adentro(Pieza a, Pieza b)
        {
            var p = a.V[0];
            if (!b.Caja.Contains(p)) return false;
            var d = new Vector3(0.5773f, 0.5812f, 0.5735f); int n = 0;
            for (int j = 0; j < b.T.Count; j += 3) if (Atraviesa(p, d, b.V[b.T[j]], b.V[b.T[j + 1]], b.V[b.T[j + 2]], out _)) n++;
            return n % 2 == 1;
        }

        static bool Cerca(Pieza a, Pieza b, float holgura)
        {
            var caja = b.Caja; caja.Expand(holgura * 2f);
            float h2 = holgura * holgura;
            foreach (var p in a.V)
            {
                if (!caja.Contains(p)) continue;
                for (int j = 0; j < b.T.Count; j += 3)
                    if ((p - MasCercano(p, b.V[b.T[j]], b.V[b.T[j + 1]], b.V[b.T[j + 2]])).sqrMagnitude <= h2) return true;
            }
            return false;
        }

        static Vector3 MasCercano(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b - a, ac = c - a, ap = p - a;
            float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
            if (d1 <= 0f && d2 <= 0f) return a;
            var bp = p - b; float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
            if (d3 >= 0f && d4 <= d3) return b;
            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));
            var cp = p - c; float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
            if (d6 >= 0f && d5 <= d6) return c;
            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));
            float va = d3 * d6 - d5 * d4;
            if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return b + (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6));
            float den = 1f / (va + vb + vc);
            return a + ab * (vb * den) + ac * (vc * den);
        }
    }
}
