using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Vida;
using SP.Vida.Gente;

namespace SP.EditorTools
{
    // Medidas en edicion de cada civil: silueta, movimiento, triangulos, animacion. Los umbrales son los del plan (§3 y §4).
    public static class AnalisisCivil
    {
        public const int Lado = 64, Muestras = 16;
        public const float IoU = 0.80f, DifProporcion = 0.15f, Correlacion = 0.85f, PeriodoDeMuestra = 4f;

        public sealed class Huella
        {
            public FichaCivil Ficha;
            public bool[][] Vistas = new bool[6][];   // frente, perfil, planta en quieto; las mismas a media zancada
            public float[] Movimiento;
            public float Varianza;
            public int Triangulos, Materiales;
        }

        public static CuerpoCivil Armar(FichaCivil f, Transform padre) => (CuerpoCivil)new VistaCiviles().Armar(f, padre);

        static IEnumerable<MeshFilter> Mallas(CuerpoCivil c)
        {
            foreach (var m in c.Raiz.GetComponentsInChildren<MeshFilter>(false)) yield return m;   // solo lo activo (sin puesto ni telefono)
        }

        public static List<Vector3[]> Triangulos(CuerpoCivil c)
        {
            var salida = new List<Vector3[]>();
            var inv = c.Raiz.worldToLocalMatrix;
            foreach (var mf in Mallas(c))
            {
                var v = mf.sharedMesh.vertices; var t = mf.sharedMesh.triangles; var m = inv * mf.transform.localToWorldMatrix;
                for (int i = 0; i < t.Length; i += 3) salida.Add(new[] { m.MultiplyPoint3x4(v[t[i]]), m.MultiplyPoint3x4(v[t[i + 1]]), m.MultiplyPoint3x4(v[t[i + 2]]) });
            }
            return salida;
        }

        static void Silueta(List<Vector3[]> tris, bool[][] salida, int desde)
        {
            Vector3 min = Vector3.one * 1e9f, max = -min;
            foreach (var t in tris) foreach (var p in t) { min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
            var tam = max - min; var centro = (max + min) * 0.5f;
            float escala = (Lado - 1) / Mathf.Max(tam.x, tam.y, tam.z);
            for (int vista = 0; vista < 3; vista++)
            {
                var m = salida[desde + vista] = new bool[Lado * Lado];
                foreach (var t in tris)
                {
                    Vector2 P(Vector3 p)
                    {
                        float u = vista == 1 ? p.z - centro.z : p.x - centro.x;
                        float w = vista == 2 ? (p.z - centro.z) * escala + Lado * 0.5f : (p.y - min.y) * escala;
                        return new Vector2(u * escala + Lado * 0.5f, w);
                    }
                    Rasterizar(m, P(t[0]), P(t[1]), P(t[2]));
                }
            }
        }

        static float L(Vector2 a, Vector2 b, float x, float y) => (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x);
        static void Rasterizar(bool[] m, Vector2 a, Vector2 b, Vector2 c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x))), x1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x)));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y))), y1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.y, b.y, c.y)));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f, d0 = L(a, b, px, py), d1 = L(b, c, px, py), d2 = L(c, a, px, py);
                    if ((d0 >= 0 && d1 >= 0 && d2 >= 0) || (d0 <= 0 && d1 <= 0 && d2 <= 0)) m[y * Lado + x] = true;
                }
        }

        public static float Comun(bool[] a, bool[] b)
        {
            int i = 0, u = 0;
            for (int k = 0; k < a.Length; k++) { if (a[k] && b[k]) i++; if (a[k] || b[k]) u++; }
            return u == 0 ? 1f : (float)i / u;
        }

        static Vector3[] Puntas(CuerpoCivil c)
        {
            var r = c.Raiz;
            return new[]
            {
                r.InverseTransformPoint(c.Apoyos[0].position), r.InverseTransformPoint(c.Apoyos[1].position),
                r.InverseTransformPoint(c.Nodo(Hueso.Cabeza).TransformPoint(new Vector3(0f, c.HCabeza, 0f))),
                r.InverseTransformPoint(c.Nodo(Hueso.ManoI).TransformPoint(new Vector3(0f, -c.LMano * 0.5f, 0f))),
                r.InverseTransformPoint(c.Nodo(Hueso.ManoD).TransformPoint(new Vector3(0f, -c.LMano * 0.5f, 0f)))
            };
        }

        public static float[] Movimiento(CuerpoCivil c, out float varianza)
        {
            var s = new float[Muestras * 15];
            for (int i = 0; i < Muestras; i++)
            {
                c.Posar(c.Ficha.ClipPropio, i * PeriodoDeMuestra / Muestras, 0f);
                var p = Puntas(c);
                for (int k = 0; k < 5; k++) for (int e = 0; e < 3; e++) s[i * 15 + k * 3 + e] = p[k][e] / c.H;
            }
            varianza = 0f;
            for (int j = 0; j < 15; j++)
            {
                float media = 0f; for (int i = 0; i < Muestras; i++) media += s[i * 15 + j]; media /= Muestras;
                for (int i = 0; i < Muestras; i++) { s[i * 15 + j] -= media; varianza += s[i * 15 + j] * s[i * 15 + j]; }
            }
            varianza /= Muestras;
            return s;
        }

        public static float Corr(float[] a, float[] b)
        {
            double ab = 0, aa = 0, bb = 0;
            for (int i = 0; i < a.Length; i++) { ab += a[i] * b[i]; aa += a[i] * a[i]; bb += b[i] * b[i]; }
            return aa < 1e-9 || bb < 1e-9 ? 1f : (float)(ab / System.Math.Sqrt(aa * bb));
        }

        public static Huella Medir(FichaCivil f, Transform padre)
        {
            var h = new Huella { Ficha = f };
            var c = Armar(f, padre);
            var tris = Triangulos(c);
            h.Triangulos = tris.Count;
            h.Materiales = c.Raiz.GetComponentsInChildren<MeshRenderer>(true).Select(r => r.sharedMaterial).Distinct().Count();
            Silueta(tris, h.Vistas, 0);
            c.Posar(Clips.Caminar, 0f, c.Zancada(Clips.Caminar) * 0.5f);
            Silueta(Triangulos(c), h.Vistas, 3);
            h.Movimiento = Movimiento(c, out h.Varianza);
            Object.DestroyImmediate(c.Raiz.gameObject);
            return h;
        }

        public static int DifierenProporciones(FichaCivil a, FichaCivil b)
        {
            int n = 0;
            for (int i = 0; i < FichaCivil.NumProporciones; i++)
            {
                float x = a.Proporciones[i], y = b.Proporciones[i];
                if (Mathf.Abs(x - y) / Mathf.Max(Mathf.Max(x, y), i == 7 ? 0.1f : 0.001f) >= DifProporcion) n++;
            }
            return n;
        }

        // Motivo por el que 'b' es una variante de 'a'; null si son distintos.
        public static string Conflicto(Huella a, Huella b)
        {
            var fa = a.Ficha; var fb = b.Ficha;
            if (fa.Familia == fb.Familia)
            {
                var x = fa.Firma.Split('+'); var y = fb.Firma.Split('+');
                int dif = 0; for (int i = 0; i < x.Length; i++) if (x[i] != y[i]) dif++;
                if (dif < 2) return "F: firma casi igual";
                int p = DifierenProporciones(fa, fb);
                if (p < 2) return "P: solo " + p + " proporciones difieren 15%";
            }
            else if (fa.Firma == fb.Firma) return "F: firma repetida";
            if (fa.Rutina == fb.Rutina) return "F: rutina repetida";
            for (int pose = 0; pose < 6; pose += 3)
            {
                float f = Comun(a.Vistas[pose], b.Vistas[pose]), s = Comun(a.Vistas[pose + 1], b.Vistas[pose + 1]), t = Comun(a.Vistas[pose + 2], b.Vistas[pose + 2]);
                int n = (f > IoU ? 1 : 0) + (s > IoU ? 1 : 0) + (t > IoU ? 1 : 0);
                if (n >= 2) return $"S: silueta {(pose == 0 ? "quieto" : "zancada")} frente {f:F2} perfil {s:F2} planta {t:F2}";
            }
            float c = Corr(a.Movimiento, b.Movimiento);
            if (c >= Correlacion) return $"A: rutina correlacionada {c:F2}";
            return null;
        }

        public static Dictionary<string, Huella> MedirTodas(IEnumerable<FichaCivil> fichas)
        {
            var padre = new GameObject("analisis").transform;
            var d = new Dictionary<string, Huella>();
            foreach (var f in fichas) d[f.Id] = Medir(f, padre);
            Object.DestroyImmediate(padre.gameObject);
            return d;
        }

        // En orden de codigo: el segundo de un par confundido es la variante. Devuelve id -> motivo.
        public static Dictionary<string, string> Variantes(IReadOnlyList<FichaCivil> fichas, Dictionary<string, Huella> huellas)
        {
            var v = new Dictionary<string, string>(); var aceptados = new List<FichaCivil>();
            foreach (var f in fichas)
            {
                var h = huellas[f.Id]; string motivo = null;
                if (h.Varianza < 1e-4f) motivo = "A: la rutina casi no se mueve";
                foreach (var a in aceptados)
                {
                    if (motivo != null) break;
                    var m = Conflicto(huellas[a.Id], h);
                    if (m != null) motivo = m + " con " + a.Id;
                }
                if (motivo == null) aceptados.Add(f); else v[f.Id] = motivo;
            }
            return v;
        }

        // ---------------- reglas de animacion (§3). Devuelve las fallas.
        public static List<string> Animacion(FichaCivil f, Transform padre)
        {
            var mal = new List<string>();
            var c = Armar(f, padre);
            var huesos = c.Huesos;
            var q0 = new Quaternion[huesos.Count]; var prev = new Quaternion[huesos.Count];
            foreach (var clip in c.Clips)
            {
                bool loco = clip == Clips.Caminar || clip == Clips.Correr || clip == CuerpoCivil.Agachado;
                float vel = clip == Clips.Correr ? f.VelocidadCorrer : clip == CuerpoCivil.Agachado ? f.VelocidadCaminar * 0.8f : loco ? f.VelocidadCaminar : 0f;
                float dur = c.Duracion(clip) > 0f ? c.Duracion(clip) : 4f;
                bool acostado = clip == CuerpoCivil.Tirado || clip == Clips.Morir;
                int cuadros = Mathf.CeilToInt(dur * 30f);
                var movidos = new HashSet<int>();
                float peorSalto = 0f, pisoMin = 1f, flota = 0f, desliz = 0f; int apoyos = 0; bool infinito = false; string hueso = "";
                Vector3 ai = default, ad = default;
                for (int i = 0; i <= cuadros; i++)
                {
                    float t = i / 30f;
                    c.Posar(clip, t, vel * t);
                    for (int h = 0; h < huesos.Count; h++)
                    {
                        var q = huesos[h].localRotation;
                        if (float.IsNaN(q.x + q.w + huesos[h].localPosition.sqrMagnitude)) infinito = true;
                        if (i == 0) q0[h] = q;
                        else
                        {
                            if (Quaternion.Angle(q0[h], q) >= 5f) movidos.Add(h);
                            float s = Quaternion.Angle(prev[h], q);
                            if (s > peorSalto) { peorSalto = s; hueso = huesos[h].name + " en t=" + t.ToString("F2"); }
                        }
                        prev[h] = q;
                    }
                    var pi = c.Raiz.InverseTransformPoint(c.Apoyos[0].position); var pd = c.Raiz.InverseTransformPoint(c.Apoyos[1].position);
                    if (!acostado)
                    {
                        pisoMin = Mathf.Min(pisoMin, pi.y, pd.y);
                        float fa = loco ? c.Fase(clip, vel * t) : 0f, ap = c.Apoyo(clip);
                        if (!loco || fa < ap || Mathf.Repeat(fa + 0.5f, 1f) < ap) flota = Mathf.Max(flota, Mathf.Min(pi.y, pd.y));
                        if (loco && i > 0)
                        {
                            float z = c.Zancada(clip), m0 = vel * (i - 1) / 30f, m1 = vel * t;
                            for (int k = 0; k < 2; k++)
                            {
                                float f0 = Mathf.Repeat(c.Fase(clip, m0) + 0.5f * k, 1f), f1 = Mathf.Repeat(c.Fase(clip, m1) + 0.5f * k, 1f);
                                if (f0 < c.Apoyo(clip) && f1 < c.Apoyo(clip) && f1 > f0)
                                {
                                    float mundo0 = (k == 0 ? ai : ad).z + m0, mundo1 = (k == 0 ? pi : pd).z + m1;
                                    desliz += Mathf.Abs(mundo1 - mundo0) / z; apoyos++;
                                }
                            }
                        }
                    }
                    ai = pi; ad = pd;
                }
                string pre = f.Id + " " + clip + ": ";
                if (infinito) mal.Add(pre + "pose no finita");
                if (movidos.Count < 3) mal.Add(pre + "solo " + movidos.Count + " huesos se mueven 5 grados");
                if (peorSalto > 20f) mal.Add(pre + "salto de " + peorSalto.ToString("F0") + " grados (" + hueso + ")");
                if (!acostado && pisoMin < -0.03f) mal.Add(pre + "un pie baja " + (pisoMin * 100f).ToString("F1") + " cm");
                if (!acostado && flota > 0.03f) mal.Add(pre + "los dos pies flotan " + (flota * 100f).ToString("F1") + " cm");
                if (apoyos > 0 && desliz / apoyos * (cuadros / 2f) > 0.10f * cuadros / 2f) mal.Add(pre + "desliza " + (desliz / apoyos * 100f).ToString("F1") + "% por cuadro");
                if (clip == Clips.Morir)
                {
                    c.Posar(clip, dur, 0f);
                    float cabeza = c.Raiz.InverseTransformPoint(c.Nodo(Hueso.Cabeza).position).y;
                    var a = c.Nodo(Hueso.Cabeza).position; c.Posar(clip, dur + 0.5f, 0f);
                    if (cabeza > 0.3f * c.H) mal.Add(pre + "termina con la cabeza a " + cabeza.ToString("F2") + " m");
                    if ((c.Nodo(Hueso.Cabeza).position - a).magnitude > 0.01f) mal.Add(pre + "no queda quieto");
                    float min = 0f; string cual = "";
                    foreach (var r in c.Raiz.GetComponentsInChildren<MeshRenderer>(false))
                        if (r.bounds.min.y < min) { min = r.bounds.min.y; cual = r.transform.parent.name; }
                    if (min < -0.25f) mal.Add(pre + "se hunde " + (-min * 100f).ToString("F0") + " cm (" + cual + ")");
                }
            }
            Object.DestroyImmediate(c.Raiz.gameObject);
            return mal;
        }
    }
}
