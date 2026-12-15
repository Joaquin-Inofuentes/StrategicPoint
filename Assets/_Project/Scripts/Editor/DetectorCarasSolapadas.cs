using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // Bug #45 (2026-12-14): detector de caras coplanares que se solapan (z-fighting) en las escenas abiertas.
    // Cubos y quads primitivos: cada cara es un rectangulo orientado; dos caras de renderers distintos con la misma normal, a menos de Tol de distancia
    // y con area de interseccion > AreaMin parpadean entre si. Los meshes combinados no se analizan (se cuentan aparte).
    public static class DetectorCarasSolapadas
    {
        public const float Tol = 0.004f, AreaMin = 0.01f;

        public struct Cara
        {
            public Renderer r; public Vector3 n; public float d; public Vector3[] v; public int cual;
        }

        public class Par { public Cara a, b; public float area; }

        static readonly Vector3[] Normales = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };

        public static List<Cara> Caras(Scene[] escenas, out int combinados, out int analizados)
        {
            combinados = 0; analizados = 0;
            var lista = new List<Cara>();
            foreach (var sc in escenas)
            {
                if (!sc.isLoaded) continue;
                foreach (var root in sc.GetRootGameObjects())
                    foreach (var mf in root.GetComponentsInChildren<MeshFilter>(false))
                    {
                        var mr = mf.GetComponent<MeshRenderer>();
                        if (mr == null || !mr.enabled || mf.sharedMesh == null) continue;
                        string mn = mf.sharedMesh.name;
                        if (mn.StartsWith("Combined")) { combinados++; continue; }
                        var t = mf.transform;
                        if (mn == "Cube")
                        {
                            analizados++;
                            for (int i = 0; i < 6; i++)
                            {
                                var nl = Normales[i];
                                var u = i < 2 ? Vector3.up : (i < 4 ? Vector3.forward : Vector3.right);
                                var w = Vector3.Cross(nl, u);
                                var c = nl * 0.5f;
                                var p0 = t.TransformPoint(c + u * 0.5f + w * 0.5f);
                                var p1 = t.TransformPoint(c + u * 0.5f - w * 0.5f);
                                var p2 = t.TransformPoint(c - u * 0.5f - w * 0.5f);
                                var p3 = t.TransformPoint(c - u * 0.5f + w * 0.5f);
                                var n = Vector3.Cross(p1 - p0, p3 - p0);
                                if (n.sqrMagnitude < 1e-12f) continue;
                                n.Normalize();
                                if (Vector3.Dot(n, t.TransformDirection(nl)) < 0f) n = -n;
                                lista.Add(new Cara { r = mr, n = n, d = Vector3.Dot(n, p0), v = new[] { p0, p1, p2, p3 }, cual = i });
                            }
                        }
                        else if (mn == "Cylinder")
                        {
                            // tapas circulares (discos: helipuertos, plazas, rotondas): poligono de 24 lados en la cara superior (y=+1) e inferior (y=-1) del cilindro primitivo
                            analizados++;
                            for (int cara = 0; cara < 2; cara++)
                            {
                                float yl = cara == 0 ? 1f : -1f;
                                var v = new Vector3[24];
                                for (int i = 0; i < 24; i++)
                                {
                                    float ang = (cara == 0 ? i : 23 - i) * Mathf.PI * 2f / 24f;
                                    v[i] = t.TransformPoint(new Vector3(Mathf.Cos(ang) * 0.5f, yl, Mathf.Sin(ang) * 0.5f));
                                }
                                var n = Vector3.Cross(v[1] - v[0], v[2] - v[0]);
                                if (n.sqrMagnitude < 1e-12f) continue;
                                n.Normalize();
                                var vis = t.TransformDirection(cara == 0 ? Vector3.up : Vector3.down);
                                if (Vector3.Dot(n, vis) < 0f) { System.Array.Reverse(v); n = -n; }
                                lista.Add(new Cara { r = mr, n = n, d = Vector3.Dot(n, v[0]), v = v, cual = 7 });
                            }
                        }
                        else if (mn == "Quad" || mn == "Plane")
                        {
                            analizados++;
                            float h = mn == "Quad" ? 0.5f : 5f;
                            var nl = mn == "Quad" ? Vector3.back : Vector3.up;   // el Quad de Unity mira a -Z local... su cara visible es +Z mundial invertida
                            if (mn == "Quad") nl = Vector3.back;
                            Vector3 a1 = mn == "Quad" ? Vector3.right : Vector3.right, a2 = mn == "Quad" ? Vector3.up : Vector3.forward;
                            var p0 = t.TransformPoint(a1 * h + a2 * h);
                            var p1 = t.TransformPoint(a1 * h - a2 * h);
                            var p2 = t.TransformPoint(-a1 * h - a2 * h);
                            var p3 = t.TransformPoint(-a1 * h + a2 * h);
                            var n = Vector3.Cross(p1 - p0, p3 - p0);
                            if (n.sqrMagnitude < 1e-12f) continue;
                            n.Normalize();
                            var vis = t.TransformDirection(mn == "Quad" ? Vector3.back : Vector3.up);
                            if (Vector3.Dot(n, vis) < 0f) n = -n;
                            lista.Add(new Cara { r = mr, n = n, d = Vector3.Dot(n, p0), v = new[] { p0, p1, p2, p3 }, cual = 6 });
                        }
                    }
            }
            return lista;
        }

        static long Clave(Cara c, float dq)
        {
            long nx = Mathf.RoundToInt(c.n.x * 200f), ny = Mathf.RoundToInt(c.n.y * 200f), nz = Mathf.RoundToInt(c.n.z * 200f);
            long dd = Mathf.RoundToInt(dq / 0.02f);
            return (((nx + 300) * 701 + (ny + 300)) * 701 + (nz + 300)) * 100003L + dd;
        }

        public static List<Par> Pares(List<Cara> caras)
        {
            var grupos = new Dictionary<long, List<int>>();
            for (int i = 0; i < caras.Count; i++)
            {
                // se registra en dos celdas contiguas de d para no perder pares en el borde de la celda
                long k0 = Clave(caras[i], caras[i].d), k1 = Clave(caras[i], caras[i].d + 0.01f);
                if (!grupos.TryGetValue(k0, out var l)) grupos[k0] = l = new List<int>();
                l.Add(i);
                if (k1 != k0) { if (!grupos.TryGetValue(k1, out var l2)) grupos[k1] = l2 = new List<int>(); l2.Add(i); }
            }
            var vistos = new HashSet<long>();
            var res = new List<Par>();
            foreach (var kv in grupos)
            {
                var l = kv.Value;
                for (int a = 0; a < l.Count; a++)
                    for (int b = a + 1; b < l.Count; b++)
                    {
                        var A = caras[l[a]]; var B = caras[l[b]];
                        if (A.r == B.r) continue;
                        if (A.n.y < -0.9f && A.v[0].y < 0.06f) continue;   // base apoyada en el suelo: nunca se ve
                        if (Mathf.Abs(A.d - B.d) > Tol) continue;
                        if (Vector3.Dot(A.n, B.n) < 0.9995f) continue;
                        long id = (long)Mathf.Min(l[a], l[b]) * 10000019L + Mathf.Max(l[a], l[b]);
                        if (!vistos.Add(id)) continue;
                        float ar = AreaInterseccion(A, B);
                        if (ar > AreaMin) res.Add(new Par { a = A, b = B, area = ar });
                    }
            }
            return res;
        }

        // Interseccion de dos poligonos convexos proyectados al plano (Sutherland-Hodgman).
        static float AreaInterseccion(Cara A, Cara B)
        {
            var n = A.n; Vector3 e1 = Vector3.Cross(n, Mathf.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right).normalized; var e2 = Vector3.Cross(n, e1);
            var pa = new List<Vector2>(); foreach (var p in A.v) pa.Add(new Vector2(Vector3.Dot(p, e1), Vector3.Dot(p, e2)));
            var pb = new List<Vector2>(); foreach (var p in B.v) pb.Add(new Vector2(Vector3.Dot(p, e1), Vector3.Dot(p, e2)));
            if (Area(pa) < 0f) pa.Reverse(); if (Area(pb) < 0f) pb.Reverse();
            var salida = pa;
            for (int i = 0; i < pb.Count && salida.Count > 0; i++)
            {
                var ent = salida; salida = new List<Vector2>();
                var c1 = pb[i]; var c2 = pb[(i + 1) % pb.Count];
                for (int j = 0; j < ent.Count; j++)
                {
                    var s = ent[j]; var e = ent[(j + 1) % ent.Count];
                    bool sd = Dentro(s, c1, c2), ed = Dentro(e, c1, c2);
                    if (ed) { if (!sd) salida.Add(Cruce(s, e, c1, c2)); salida.Add(e); }
                    else if (sd) salida.Add(Cruce(s, e, c1, c2));
                }
            }
            return salida.Count < 3 ? 0f : Mathf.Abs(Area(salida));
        }
        static float Area(List<Vector2> p) { float a = 0; for (int i = 0; i < p.Count; i++) { var q = p[(i + 1) % p.Count]; a += p[i].x * q.y - q.x * p[i].y; } return a * 0.5f; }
        static bool Dentro(Vector2 p, Vector2 a, Vector2 b) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x) >= 0f;
        static Vector2 Cruce(Vector2 s, Vector2 e, Vector2 a, Vector2 b)
        {
            var d1 = e - s; var d2 = b - a; float den = d1.x * d2.y - d1.y * d2.x; if (Mathf.Abs(den) < 1e-9f) return s;
            float t = ((a.x - s.x) * d2.y - (a.y - s.y) * d2.x) / den; return s + d1 * t;
        }

        static string Ruta(Transform t) { var s = t.name; var p = t.parent; int k = 0; while (p != null && k++ < 4) { s = p.name + "/" + s; p = p.parent; } return s; }


        public const float Empuje = 0.012f;

        [MenuItem("Strategic Point/Operacion/Bug 45 - Corregir caras solapadas (z-fighting)")]
        public static void CorregirMenu() { Debug.Log(Corregir(false)); }

        // Corrige cada par empujando HACIA AFUERA (a lo largo de la normal) el renderer de la cara mas chica, Empuje metros. Itera hasta que no queden pares.
        // Si el objeto es fino o tiene hijos se traslada entero; si no, se estira solo esa cara (el contrario queda donde estaba).
        public static string Corregir(bool guardar)
        {
            var escenas = new List<Scene>();
            for (int i = 0; i < SceneManager.sceneCount; i++) escenas.Add(SceneManager.GetSceneAt(i));
            string antes = null; int movidos = 0; var tocadas = new HashSet<Scene>();
            for (int it = 0; it < 6; it++)
            {
                var caras = Caras(escenas.ToArray(), out int c, out int an);
                var pares = Pares(caras);
                if (it == 0) antes = pares.Count.ToString();
                if (pares.Count == 0) break;
                var yaEmpujado = new HashSet<Renderer>();
                foreach (var p in pares)
                {
                    float aA = Area(p.a), aB = Area(p.b);
                    var menor = aA < aB - 1e-4f ? p.a : (aB < aA - 1e-4f ? p.b : (string.CompareOrdinal(Ruta(p.a.r.transform), Ruta(p.b.r.transform)) > 0 ? p.a : p.b));
                    var otro = menor.r == p.a.r ? p.b : p.a;
                    if (yaEmpujado.Contains(menor.r)) continue;
                    // si el que empuja ya tiene otro par en esta tanda con la cara contraria, se resuelve en la siguiente iteracion
                    yaEmpujado.Add(menor.r);
                    var t = menor.r.transform;
                    Undo.RecordObject(t, "Bug45");
                    var n = menor.n;
                    // distancia que falta para quedar Empuje por encima de la cara con la que choca
                    float falta = (otro.d - menor.d) + Empuje;
                    if (falta < Empuje) falta = Empuje;
                    var ls = t.lossyScale; float sAxis = EscalaSobre(t, n);
                    if (t.childCount > 0 || sAxis < 0.25f || menor.cual >= 6)
                    {
                        t.position += n * falta;
                    }
                    else
                    {
                        // estirar solo esa cara: la escala local crece falta/sAxis (relativo) y el centro se corre falta/2
                        int eje = menor.cual / 2;   // 0 x, 1 y, 2 z
                        var loc = t.localScale; float k = 1f + falta / sAxis; loc[eje] *= k; t.localScale = loc;
                        t.position += n * (falta * 0.5f);
                    }
                    movidos++; tocadas.Add(menor.r.gameObject.scene);
                }
            }
            var fin = Pares(Caras(escenas.ToArray(), out int c2, out int a2));
            if (guardar) foreach (var sc in tocadas) { EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); }
            return "pares antes=" + antes + " objetos corregidos=" + movidos + " pares despues=" + fin.Count + " escenas tocadas=" + tocadas.Count;
        }

        static float Area(Cara c) { if (c.v.Length == 4) return Vector3.Cross(c.v[1] - c.v[0], c.v[3] - c.v[0]).magnitude; float a = 0; for (int i = 1; i + 1 < c.v.Length; i++) a += Vector3.Cross(c.v[i] - c.v[0], c.v[i + 1] - c.v[0]).magnitude * 0.5f; return a; }
        static float EscalaSobre(Transform t, Vector3 nMundo)
        {
            var l = t.InverseTransformDirection(nMundo); int ax = 0; float m = Mathf.Abs(l.x);
            if (Mathf.Abs(l.y) > m) { ax = 1; m = Mathf.Abs(l.y); } if (Mathf.Abs(l.z) > m) ax = 2;
            var ax3 = Vector3.zero; ax3[ax] = 1f; return Mathf.Abs(t.TransformVector(ax3).magnitude);
        }

        // Informe: devuelve resumen; escribe detalle en rutaSalida.
        public static string Informe(string rutaSalida)
        {
            var escenas = new List<Scene>();
            for (int i = 0; i < SceneManager.sceneCount; i++) escenas.Add(SceneManager.GetSceneAt(i));
            var caras = Caras(escenas.ToArray(), out int comb, out int an);
            var pares = Pares(caras);
            pares.Sort((x, y) => y.area.CompareTo(x.area));
            var sb = new StringBuilder();
            sb.AppendLine("caras=" + caras.Count + " cubos/quads analizados=" + an + " meshes combinados omitidos=" + comb + " pares solapados=" + pares.Count);
            foreach (var p in pares)
            {
                var c = (p.a.v[0] + p.a.v[2]) * 0.5f;
                sb.AppendLine(p.area.ToString("0.000") + " m2 @" + c.ToString("0.0") + " | " + p.a.r.gameObject.scene.name + ":" + Ruta(p.a.r.transform) + " (" + (p.a.r.sharedMaterial != null ? p.a.r.sharedMaterial.name : "-") + ") <> " + Ruta(p.b.r.transform) + " (" + (p.b.r.sharedMaterial != null ? p.b.r.sharedMaterial.name : "-") + ") d=" + Mathf.Abs(p.a.d - p.b.d).ToString("0.0000"));
            }
            if (!string.IsNullOrEmpty(rutaSalida)) System.IO.File.WriteAllText(rutaSalida, sb.ToString());
            return sb.ToString().Split('\n')[0];
        }
    }
}
