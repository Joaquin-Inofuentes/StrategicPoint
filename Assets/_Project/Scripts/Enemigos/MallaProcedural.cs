using System.Collections.Generic;
using UnityEngine;

namespace SP.Enemigos
{
    // Mallas low-poly de caras planas armadas por codigo, en metros y centradas en el origen. Compartidas: el mismo pedido devuelve la misma malla.
    public static class MallaProcedural
    {
        static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { cache.Clear(); atajos.Clear(); }

        public static int EnCache => cache.Count;

        // sub06: pedir una malla ya hecha armaba sus puntos y su clave de texto. Primero se mira por los numeros.
        static readonly Dictionary<(int, float, float, float, int, int), Mesh> atajos = new Dictionary<(int, float, float, float, int, int), Mesh>();

        sealed class Armado
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<int> t = new List<int>();

            // Poligono convexo; se orienta solo para mirar hacia afuera de 'dentro'.
            public void Cara(Vector3 dentro, params Vector3[] p)
            {
                var centro = Vector3.zero; foreach (var q in p) centro += q; centro /= p.Length;
                var n = Vector3.zero;
                for (int i = 0; i < p.Length; i++) n += Vector3.Cross(p[i] - centro, p[(i + 1) % p.Length] - centro);
                if (n.sqrMagnitude < 1e-12f) return;   // degenerada (punta de un cono o polo)
                bool invertir = Vector3.Dot(n, centro - dentro) < 0f;
                int b = v.Count; v.AddRange(p);
                for (int i = 1; i < p.Length - 1; i++) { t.Add(b); t.Add(b + (invertir ? i + 1 : i)); t.Add(b + (invertir ? i : i + 1)); }
            }

            public Mesh Cerrar(string nombre)
            {
                var m = new Mesh { name = nombre };
                m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            }
        }

        static string F(float x) => x.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        static string F(Vector3 x) => F(x.x) + "," + F(x.y) + "," + F(x.z);

        // Caja de 'tam' con las aristas achaflanadas 'bisel' metros (0 = caja recta).
        public static Mesh Caja(Vector3 tam, float bisel = 0f)
        {
            bisel = Mathf.Clamp(bisel, 0f, Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z)) * 0.45f);
            var atajo = (0, tam.x, tam.y, tam.z, (int)(bisel * 100000f), 0);
            if (atajos.TryGetValue(atajo, out var lista) && lista != null) return lista;
            return atajos[atajo] = ArmarCaja(tam, bisel);
        }

        static Mesh ArmarCaja(Vector3 tam, float bisel)
        {
            string clave = "caja:" + F(tam) + ":" + F(bisel);
            if (cache.TryGetValue(clave, out var hecha) && hecha != null) return hecha;
            var a = new Armado(); var h = tam * 0.5f;
            // vertice de la esquina (sx,sy,sz) sobre la cara del eje 'eje'
            Vector3 P(int sx, int sy, int sz, int eje)
            {
                var q = new Vector3(sx * (h.x - bisel), sy * (h.y - bisel), sz * (h.z - bisel));
                q[eje] = (eje == 0 ? sx : eje == 1 ? sy : sz) * h[eje];
                return q;
            }
            for (int s = -1; s <= 1; s += 2)
            {
                a.Cara(Vector3.zero, P(s, -1, -1, 0), P(s, 1, -1, 0), P(s, 1, 1, 0), P(s, -1, 1, 0));
                a.Cara(Vector3.zero, P(-1, s, -1, 1), P(1, s, -1, 1), P(1, s, 1, 1), P(-1, s, 1, 1));
                a.Cara(Vector3.zero, P(-1, -1, s, 2), P(1, -1, s, 2), P(1, 1, s, 2), P(-1, 1, s, 2));
            }
            if (bisel > 0f)
                for (int i = -1; i <= 1; i += 2)
                for (int j = -1; j <= 1; j += 2)
                {
                    a.Cara(Vector3.zero, P(-1, i, j, 1), P(1, i, j, 1), P(1, i, j, 2), P(-1, i, j, 2));   // aristas a lo largo de X
                    a.Cara(Vector3.zero, P(i, -1, j, 0), P(i, 1, j, 0), P(i, 1, j, 2), P(i, -1, j, 2));   // de Y
                    a.Cara(Vector3.zero, P(i, j, -1, 0), P(i, j, 1, 0), P(i, j, 1, 1), P(i, j, -1, 1));   // de Z
                    for (int k = -1; k <= 1; k += 2) a.Cara(Vector3.zero, P(i, j, k, 0), P(i, j, k, 1), P(i, j, k, 2));   // esquinas
                }
            return cache[clave] = a.Cerrar(clave);
        }

        // Solido de revolucion sobre Y: perfil = puntos (radio, altura) de abajo hacia arriba. Las puntas con radio > 0 se tapan.
        public static Mesh Revolucion(int lados, params Vector2[] perfil)
        {
            lados = Mathf.Max(3, lados);
            var sb = new System.Text.StringBuilder("rev:").Append(lados);
            foreach (var p in perfil) sb.Append(';').Append(F(p.x)).Append(',').Append(F(p.y));
            string clave = sb.ToString();
            if (cache.TryGetValue(clave, out var hecha) && hecha != null) return hecha;
            var a = new Armado();
            Vector3 P(Vector2 p, int i) { float g = i * Mathf.PI * 2f / lados; return new Vector3(Mathf.Sin(g) * p.x, p.y, Mathf.Cos(g) * p.x); }
            for (int k = 0; k + 1 < perfil.Length; k++)
            {
                var dentro = new Vector3(0f, (perfil[k].y + perfil[k + 1].y) * 0.5f, 0f);
                for (int i = 0; i < lados; i++)
                {
                    if (perfil[k].x <= 0f) a.Cara(dentro, P(perfil[k], i), P(perfil[k + 1], i + 1), P(perfil[k + 1], i));
                    else if (perfil[k + 1].x <= 0f) a.Cara(dentro, P(perfil[k], i), P(perfil[k], i + 1), P(perfil[k + 1], i));
                    else a.Cara(dentro, P(perfil[k], i), P(perfil[k], i + 1), P(perfil[k + 1], i + 1), P(perfil[k + 1], i));
                }
            }
            Tapa(perfil[0], 1f); Tapa(perfil[perfil.Length - 1], -1f);
            void Tapa(Vector2 p, float haciaDentro)
            {
                if (p.x <= 0f) return;
                var c = new Vector3[lados]; for (int i = 0; i < lados; i++) c[i] = P(p, i);
                a.Cara(new Vector3(0f, p.y + haciaDentro, 0f), c);
            }
            return cache[clave] = a.Cerrar(clave);
        }

        public static Mesh Cilindro(float radio, float alto, int lados = 10) => TroncoDeCono(radio, radio, alto, lados);

        public static Mesh TroncoDeCono(float radioBase, float radioTope, float alto, int lados = 10)
        {
            var atajo = (1, radioBase, radioTope, alto, lados, 0);
            if (atajos.TryGetValue(atajo, out var m) && m != null) return m;
            return atajos[atajo] = Revolucion(lados, new Vector2(radioBase, -alto * 0.5f), new Vector2(radioTope, alto * 0.5f));
        }

        public static Mesh Cupula(float radio, int lados = 10, int anillos = 3)
        {
            var p = new Vector2[anillos + 1];
            for (int i = 0; i <= anillos; i++) { float g = i * Mathf.PI * 0.5f / anillos; p[i] = new Vector2(i == anillos ? 0f : Mathf.Cos(g) * radio, Mathf.Sin(g) * radio); }
            return Revolucion(lados, p);
        }

        // alto = largo total, incluidas las dos medias esferas.
        public static Mesh Capsula(float radio, float alto, int lados = 10, int anillos = 2)
        {
            var atajo = (2, radio, alto, 0f, lados, anillos);
            if (atajos.TryGetValue(atajo, out var hecha) && hecha != null) return hecha;
            return atajos[atajo] = ArmarCapsula(radio, alto, lados, anillos);
        }

        static Mesh ArmarCapsula(float radio, float alto, int lados, int anillos)
        {
            float medio = Mathf.Max(0f, alto * 0.5f - radio);
            var p = new Vector2[(anillos + 1) * 2];
            for (int i = 0; i <= anillos; i++)
            {
                float g = i * Mathf.PI * 0.5f / anillos;
                float r = i == 0 ? 0f : Mathf.Sin(g) * radio, y = medio + Mathf.Cos(g) * radio;
                p[i] = new Vector2(r, -y);
                p[p.Length - 1 - i] = new Vector2(r, y);
            }
            return Revolucion(lados, p);
        }

        // Aro en el plano XZ (antenas, bocas, protectores de rotor).
        public static Mesh Anillo(float radio, float grosor, int lados = 14)
        {
            string clave = "anillo:" + F(radio) + ":" + F(grosor) + ":" + lados;
            if (cache.TryGetValue(clave, out var hecha) && hecha != null) return hecha;
            var a = new Armado(); float g = grosor * 0.5f;
            Vector3 D(int i) { float x = i * Mathf.PI * 2f / lados; return new Vector3(Mathf.Sin(x), 0f, Mathf.Cos(x)); }
            for (int i = 0; i < lados; i++)
            {
                Vector3 d0 = D(i), d1 = D(i + 1), dentro = (d0 + d1) * 0.5f * radio, y = Vector3.up * g;
                Vector3 e0 = d0 * (radio + g), e1 = d1 * (radio + g), c0 = d0 * (radio - g), c1 = d1 * (radio - g);
                a.Cara(dentro, e0 - y, e1 - y, e1 + y, e0 + y);
                a.Cara(dentro, c0 - y, c1 - y, c1 + y, c0 + y);
                a.Cara(dentro, c0 + y, c1 + y, e1 + y, e0 + y);
                a.Cara(dentro, c0 - y, c1 - y, e1 - y, e0 - y);
            }
            return cache[clave] = a.Cerrar(clave);
        }

        // Cuna: caja cuya cara de arriba baja hacia +Z (blindajes frontales, viseras).
        public static Mesh Cuna(Vector3 tam)
        {
            string clave = "cuna:" + F(tam);
            if (cache.TryGetValue(clave, out var hecha) && hecha != null) return hecha;
            var a = new Armado(); var h = tam * 0.5f;
            Vector3 ai = new Vector3(-h.x, -h.y, -h.z), ad = new Vector3(h.x, -h.y, -h.z), fi = new Vector3(-h.x, -h.y, h.z), fd = new Vector3(h.x, -h.y, h.z);
            Vector3 ti = new Vector3(-h.x, h.y, -h.z), td = new Vector3(h.x, h.y, -h.z);
            var dentro = new Vector3(0f, -h.y * 0.5f, -h.z * 0.5f);
            a.Cara(dentro, ai, ad, fd, fi);
            a.Cara(dentro, ai, ad, td, ti);
            a.Cara(dentro, ti, td, fd, fi);
            a.Cara(dentro, ai, fi, ti);
            a.Cara(dentro, ad, fd, td);
            return cache[clave] = a.Cerrar(clave);
        }
    }
}
