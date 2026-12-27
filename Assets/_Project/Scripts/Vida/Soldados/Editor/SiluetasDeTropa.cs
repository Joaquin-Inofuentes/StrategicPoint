using System.Collections.Generic;
using UnityEngine;
using SP.Vida;
using SP.Vida.Tropa;

namespace SP.EditorTools
{
    // Mascaras 64x64 de frente, perfil y planta, normalizadas a la dimension mayor de la vista (la escala no cuenta),
    // en quieto y a media zancada; y trayectorias de puntas del clip propio.
    public static class SiluetasDeTropa
    {
        public const int Lado = 64, Muestras = 16;
        public const float Superposicion = 0.80f, Correlacion = 0.85f;

        public sealed class Medida
        {
            public FichaDeSoldado Ficha;
            public bool[][] Vistas = new bool[6][];   // quieto f,p,planta; zancada f,p,planta
            public float[] Trayectoria;
            public int Triangulos, Materiales;
        }

        public static Medida Medir(FichaDeSoldado f)
        {
            var cuerpo = BancoDeTropaEdicion.Cuerpo(f, Vector3.zero, out var go);
            var m = new Medida { Ficha = f };
            cuerpo.Posar(Clips.Quieto, 0.2f, 0f);
            var tris = Triangulos(go, m);
            for (int v = 0; v < 3; v++) m.Vistas[v] = Mascara(tris, v);
            cuerpo.Posar(Clips.Caminar, 0.4f, 0.55f);
            tris = Triangulos(go, null);
            for (int v = 0; v < 3; v++) m.Vistas[3 + v] = Mascara(tris, v);
            m.Trayectoria = Trayectoria(cuerpo);
            Object.DestroyImmediate(go);
            return m;
        }

        static List<Vector3> Triangulos(GameObject go, Medida cuenta)
        {
            var salida = new List<Vector3>(12000);
            var materiales = new HashSet<Material>();
            foreach (var r in go.GetComponentsInChildren<Renderer>(false))
            {
                if (!r.enabled || r is ParticleSystemRenderer) continue;
                if (r.name.StartsWith("Loc") || r.GetComponent<TextMesh>() != null) continue;
                Mesh malla = null; var matriz = r.transform.localToWorldMatrix; bool horneada = false;
                if (r is SkinnedMeshRenderer smr)
                {
                    malla = new Mesh(); smr.BakeMesh(malla, true); horneada = true;
                    matriz = smr.transform.localToWorldMatrix;
                }
                else { var mf = r.GetComponent<MeshFilter>(); if (mf != null) malla = mf.sharedMesh; }
                if (malla == null) continue;
                var v = malla.vertices; var t = malla.triangles;
                for (int i = 0; i < t.Length; i++) salida.Add(matriz.MultiplyPoint3x4(v[t[i]]));
                if (cuenta != null && r.sharedMaterial != null) materiales.Add(r.sharedMaterial);
                if (horneada) Object.DestroyImmediate(malla);
            }
            if (cuenta != null) { cuenta.Triangulos = salida.Count / 3; cuenta.Materiales = materiales.Count; }
            return salida;
        }

        static bool[] Mascara(List<Vector3> tris, int vista)
        {
            var p = new Vector2[tris.Count];
            var min = new Vector2(float.MaxValue, float.MaxValue); var max = -min;
            for (int i = 0; i < p.Length; i++)
            {
                var q = tris[i];
                p[i] = vista == 0 ? new Vector2(q.x, q.y) : vista == 1 ? new Vector2(q.z, q.y) : new Vector2(q.x, q.z);
                min = Vector2.Min(min, p[i]); max = Vector2.Max(max, p[i]);
            }
            var m = new bool[Lado * Lado];
            float mayor = Mathf.Max(max.x - min.x, max.y - min.y);
            if (mayor <= 0f) return m;
            var centro = (min + max) * 0.5f;
            for (int i = 0; i < p.Length; i++) p[i] = (p[i] - centro) / mayor * (Lado - 1) + Vector2.one * (Lado * 0.5f);
            for (int i = 0; i + 2 < p.Length; i += 3) Rasterizar(m, p[i], p[i + 1], p[i + 2]);
            return m;
        }

        static float Borde(Vector2 a, Vector2 b, float x, float y) => (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x);

        static void Rasterizar(bool[] m, Vector2 a, Vector2 b, Vector2 c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x))), x1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x)));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y))), y1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.y, b.y, c.y)));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float d0 = Borde(a, b, px, py), d1 = Borde(b, c, px, py), d2 = Borde(c, a, px, py);
                    if ((d0 >= 0 && d1 >= 0 && d2 >= 0) || (d0 <= 0 && d1 <= 0 && d2 <= 0)) m[y * Lado + x] = true;
                }
        }

        public static float Iou(bool[] a, bool[] b)
        {
            int i = 0, u = 0;
            for (int k = 0; k < a.Length; k++) { if (a[k] && b[k]) i++; if (a[k] || b[k]) u++; }
            return u == 0 ? 1f : (float)i / u;
        }

        // Cuantas vistas se confunden (cada vista promedia quieto y media zancada).
        public static int VistasConfundidas(Medida a, Medida b)
        {
            int n = 0;
            for (int v = 0; v < 3; v++)
                if ((Iou(a.Vistas[v], b.Vistas[v]) + Iou(a.Vistas[3 + v], b.Vistas[3 + v])) * 0.5f > Superposicion) n++;
            return n;
        }

        public static bool SiluetaConfundida(Medida a, Medida b) => VistasConfundidas(a, b) >= 2;

        // Posiciones (relativas a la cadera de referencia, / alto) de pies, cabeza y manos en 16 muestras del clip propio.
        static float[] Trayectoria(CuerpoDeTropa c)
        {
            var puntas = new[] { c.Rig.PieD, c.Rig.PieI, c.Rig.Cabeza, c.Rig.ManoD, c.Rig.ManoI };
            var salida = new float[Muestras * puntas.Length * 3];
            float dur = c.Duracion(c.Ficha.ClipPropio); if (dur <= 0f) dur = 2f;
            for (int s = 0; s < Muestras; s++)
            {
                c.Posar(c.Ficha.ClipPropio, dur * s / Muestras, 0f);
                for (int i = 0; i < puntas.Length; i++)
                {
                    var p = c.Raiz.InverseTransformPoint(puntas[i].position) / c.Alto;
                    int k = (s * puntas.Length + i) * 3;
                    salida[k] = p.x; salida[k + 1] = p.y; salida[k + 2] = p.z;
                }
            }
            return salida;
        }

        // Correlacion del MOVIMIENTO: a cada componente de cada punta se le quita su media, para que la pose base no cuente.
        public static float Correlar(float[] a, float[] b)
        {
            int series = a.Length / Muestras;
            double ab = 0, aa = 0, bb = 0;
            for (int s = 0; s < series; s++)
            {
                double ma = 0, mb = 0;
                for (int t = 0; t < Muestras; t++) { ma += a[t * series + s]; mb += b[t * series + s]; }
                ma /= Muestras; mb /= Muestras;
                for (int t = 0; t < Muestras; t++)
                {
                    double x = a[t * series + s] - ma, y = b[t * series + s] - mb;
                    ab += x * y; aa += x * x; bb += y * y;
                }
            }
            return aa < 1e-9 || bb < 1e-9 ? 1f : (float)(ab / System.Math.Sqrt(aa * bb));
        }

        // ---------------------------------------------------------------- distincion completa
        public static int ComponentesDistintas(FichaDeSoldado a, FichaDeSoldado b)
        {
            int n = 0;
            for (int i = 0; i < FichaDeSoldado.CantidadDeProporciones; i++)
            {
                float x = a.Proporciones[i], y = b.Proporciones[i];
                if (Mathf.Abs(x - y) >= 0.15f * Mathf.Min(x, y) - 1e-5f) n++;
            }
            return n;
        }

        public static int CasillasDistintas(FichaDeSoldado a, FichaDeSoldado b)
        {
            int n = 0;
            for (int i = 0; i < 5; i++) if (a.Casillas[i] != b.Casillas[i]) n++;
            return n;
        }

        // Motivo por el que 'b' es solo una variante de 'a' (null = son dos tipos).
        public static string Variante(Medida a, Medida b)
        {
            bool familia = a.Ficha.Familia == b.Ficha.Familia;
            if (a.Ficha.Firma == b.Ficha.Firma) return "F: misma firma";
            if (familia && CasillasDistintas(a.Ficha, b.Ficha) < 2) return "F: la firma difiere en menos de 2 casillas";
            if (SiluetaConfundida(a, b)) return $"S: silueta confundida ({VistasConfundidas(a, b)}/3 vistas)";
            if (familia && ComponentesDistintas(a.Ficha, b.Ficha) < 2) return "P: menos de 2 proporciones difieren 15%";
            float r = Correlar(a.Trayectoria, b.Trayectoria);
            if (r >= Correlacion) return $"A: clip propio con correlacion {r:0.00}";
            return null;
        }
    }
}
