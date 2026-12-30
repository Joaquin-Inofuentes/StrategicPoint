using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Fauna
{
    // VISTA: mallas de caras planas (cacheadas) y la paleta de 32 materiales compartidos de la sesion.
    public static class Formas
    {
        static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => cache.Clear();

        sealed class Armado
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<int> t = new List<int>();
            public void Cara(Vector3 dentro, params Vector3[] p)
            {
                var centro = Vector3.zero; foreach (var q in p) centro += q; centro /= p.Length;
                var n = Vector3.zero;
                for (int i = 0; i < p.Length; i++) n += Vector3.Cross(p[i] - centro, p[(i + 1) % p.Length] - centro);
                if (n.sqrMagnitude < 1e-16f) return;
                bool invertir = Vector3.Dot(n, centro - dentro) < 0f;
                int b = v.Count; v.AddRange(p);
                for (int i = 1; i < p.Length - 1; i++)
                {
                    if (Vector3.Cross(p[i] - p[0], p[i + 1] - p[0]).sqrMagnitude < 1e-16f) continue;
                    t.Add(b); t.Add(b + (invertir ? i + 1 : i)); t.Add(b + (invertir ? i : i + 1));
                }
            }
            public Mesh Cerrar(string nombre)
            {
                var m = new Mesh { name = nombre };
                m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            }
        }

        static string K(float x) => x.ToString("0.####", CultureInfo.InvariantCulture);
        static string K(Vector3 p) => K(p.x) + "," + K(p.y) + "," + K(p.z);

        // Elipsoide de radios r, centrado en el origen. lados 4..10, anillos 2..5.
        public static Mesh Elipsoide(Vector3 r, int lados = 7, int anillos = 4)
        {
            string clave = "e" + K(r) + ":" + lados + ":" + anillos;
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var a = new Armado();
            Vector3 P(int i, int j)
            {
                float lat = -Mathf.PI / 2f + Mathf.PI * j / anillos, lon = Mathf.PI * 2f * i / lados;
                float c = j == 0 || j == anillos ? 0f : Mathf.Cos(lat);
                return new Vector3(Mathf.Sin(lon) * c * r.x, Mathf.Sin(lat) * r.y, Mathf.Cos(lon) * c * r.z);
            }
            for (int j = 0; j < anillos; j++)
                for (int i = 0; i < lados; i++)
                {
                    if (j == 0) a.Cara(Vector3.zero, P(i, 0), P(i + 1, 1), P(i, 1));
                    else if (j == anillos - 1) a.Cara(Vector3.zero, P(i, j), P(i + 1, j), P(i, j + 1));
                    else a.Cara(Vector3.zero, P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1));
                }
            return cache[clave] = a.Cerrar(clave);
        }

        // Tronco de cono entre dos puntos (radios r0 en 'desde' y r1 en 'hasta'; 0 = punta).
        public static Mesh Tubo(Vector3 desde, Vector3 hasta, float r0, float r1, int lados = 6)
        {
            string clave = "t" + K(desde) + ":" + K(hasta) + ":" + K(r0) + ":" + K(r1) + ":" + lados;
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var a = new Armado();
            var eje = hasta - desde; if (eje.sqrMagnitude < 1e-10f) eje = Vector3.up * 0.001f;
            var d = eje.normalized;
            var u = Vector3.Cross(d, Mathf.Abs(d.y) < 0.95f ? Vector3.up : Vector3.right).normalized;
            var w = Vector3.Cross(d, u);
            Vector3 P(Vector3 c, float r, int i) { float g = Mathf.PI * 2f * i / lados; return c + (u * Mathf.Cos(g) + w * Mathf.Sin(g)) * r; }
            var medio = (desde + hasta) * 0.5f;
            for (int i = 0; i < lados; i++)
            {
                if (r1 <= 0f) a.Cara(medio, P(desde, r0, i), P(desde, r0, i + 1), hasta);
                else if (r0 <= 0f) a.Cara(medio, desde, P(hasta, r1, i + 1), P(hasta, r1, i));
                else a.Cara(medio, P(desde, r0, i), P(desde, r0, i + 1), P(hasta, r1, i + 1), P(hasta, r1, i));
            }
            var tapa = new Vector3[lados];
            if (r0 > 0f) { for (int i = 0; i < lados; i++) tapa[i] = P(desde, r0, i); a.Cara(medio, tapa); }
            if (r1 > 0f) { for (int i = 0; i < lados; i++) tapa[i] = P(hasta, r1, i); a.Cara(medio, tapa); }
            return cache[clave] = a.Cerrar(clave);
        }

        // Lamina (aletas, orejas, alas, placas): poligono convexo extruido 'grosor' a lo largo de su normal.
        public static Mesh Lamina(float grosor, params Vector3[] p)
        {
            var sb = new StringBuilder("l").Append(K(grosor));
            foreach (var q in p) sb.Append(':').Append(K(q));
            string clave = sb.ToString();
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var n = Vector3.zero; var centro = Vector3.zero;
            foreach (var q in p) centro += q; centro /= p.Length;
            for (int i = 0; i < p.Length; i++) n += Vector3.Cross(p[i] - centro, p[(i + 1) % p.Length] - centro);
            n = n.sqrMagnitude < 1e-14f ? Vector3.up : n.normalized;
            var o = n * (grosor * 0.5f);
            var arriba = new Vector3[p.Length]; var abajo = new Vector3[p.Length];
            for (int i = 0; i < p.Length; i++) { arriba[i] = p[i] + o; abajo[i] = p[i] - o; }
            var a = new Armado();
            a.Cara(centro, arriba); a.Cara(centro, abajo);
            for (int i = 0; i < p.Length; i++) { int j = (i + 1) % p.Length; a.Cara(centro, abajo[i], abajo[j], arriba[j], arriba[i]); }
            return cache[clave] = a.Cerrar(clave);
        }

        // Tramo de cuerpo de seccion ovalada a lo largo de Z (de z0 a z1), liso entre vertebras: tres aros, el del medio apenas mas lleno.
        public static Mesh Tronco(float z0, float z1, Vector2 r0, Vector2 r1, int lados = 8)
        {
            string clave = "o" + K(z0) + ":" + K(z1) + ":" + K(r0.x) + "," + K(r0.y) + ":" + K(r1.x) + "," + K(r1.y) + ":" + lados;
            if (cache.TryGetValue(clave, out var m) && m != null) return m;
            var a = new Armado();
            float zm = (z0 + z1) * 0.5f; var rm = (r0 + r1) * 0.52f;
            Vector3 P(float z, Vector2 r, int i) { float g = Mathf.PI * 2f * (i + 0.5f) / lados; return new Vector3(Mathf.Sin(g) * r.x, Mathf.Cos(g) * r.y, z); }
            var dentro = new Vector3(0f, 0f, zm);
            for (int i = 0; i < lados; i++)
            {
                a.Cara(dentro, P(z0, r0, i), P(z0, r0, i + 1), P(zm, rm, i + 1), P(zm, rm, i));
                a.Cara(dentro, P(zm, rm, i), P(zm, rm, i + 1), P(z1, r1, i + 1), P(z1, r1, i));
            }
            var tapa = new Vector3[lados];
            for (int i = 0; i < lados; i++) tapa[i] = P(z0, r0, i); a.Cara(dentro, tapa);
            for (int i = 0; i < lados; i++) tapa[i] = P(z1, r1, i); a.Cara(dentro, tapa);
            return cache[clave] = a.Cerrar(clave);
        }

        public static Mesh Caja(Vector3 tam) => MallaProcedural.Caja(tam, 0f);

        // --------------------------------------------------------------- paleta (32)
        static readonly Dictionary<string, Color32> paleta = new Dictionary<string, Color32>
        {
            {"negro", new Color32(25,24,26,255)}, {"blanco", new Color32(235,235,228,255)}, {"crema", new Color32(228,208,165,255)}, {"gris", new Color32(130,132,136,255)},
            {"carbon", new Color32(62,64,70,255)}, {"pardo", new Color32(122,92,62,255)}, {"pardoclaro", new Color32(170,136,92,255)}, {"marron", new Color32(94,60,38,255)},
            {"canela", new Color32(188,124,66,255)}, {"rojizo", new Color32(150,70,42,255)}, {"naranja", new Color32(232,122,30,255)}, {"amarillo", new Color32(240,206,52,255)},
            {"oro", new Color32(200,154,44,255)}, {"rosa", new Color32(232,146,160,255)}, {"rojo", new Color32(200,40,38,255)}, {"verde", new Color32(72,148,62,255)},
            {"bosque", new Color32(42,88,48,255)}, {"oliva", new Color32(122,124,56,255)}, {"azul", new Color32(46,104,190,255)}, {"marino", new Color32(32,52,100,255)},
            {"celeste", new Color32(126,190,230,255)}, {"turquesa", new Color32(36,168,160,255)}, {"violeta", new Color32(124,72,160,255)}, {"arena", new Color32(206,176,122,255)},
            {"chocolate", new Color32(62,42,30,255)}, {"plata", new Color32(180,190,200,255)}, {"hueso", new Color32(222,214,190,255)}, {"salmon", new Color32(232,132,104,255)},
            {"lima", new Color32(154,204,48,255)}, {"bordo", new Color32(116,30,48,255)}, {"pizarra", new Color32(92,110,128,255)}, {"mostaza", new Color32(176,140,40,255)},
        };
        public static bool EsColor(string nombre) => paleta.ContainsKey(nombre);
        public static Color ColorDe(string nombre) => paleta.TryGetValue(nombre, out var c) ? (Color)c : Color.magenta;
        public static Material Material(string nombre) =>
            KitDeEnemigo.Material("fauna_" + (paleta.ContainsKey(nombre) ? nombre : "gris"), ColorDe(paleta.ContainsKey(nombre) ? nombre : "gris"), 0.12f);
    }
}
