using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Generadores de formas (datos puros). Todas centradas en el origen salvo que se diga otra cosa.
    public static class MallasMil
    {
        // Caja con aristas redondeadas. pasos: 0 = caja recta, 1 = chaflán suave, 2 = redondeo.
        public static Forma BiselRedondo(Vector3 tam, float bisel, int pasos)
        {
            var f = new Forma { Curva = pasos > 0 && bisel > 0f };
            var h = tam * 0.5f;
            bisel = Mathf.Clamp(bisel, 0f, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 0.95f);
            if (bisel <= 0f) pasos = 0;
            var inner = h - Vector3.one * bisel;
            float[] Muestras(float hh)
            {
                float i = hh - bisel;
                if (pasos <= 0) return new[] { -hh, hh };
                if (pasos == 1) return new[] { -hh, -i, i, hh };
                return new[] { -hh, -(i + bisel * 0.5f), -i, i, i + bisel * 0.5f, hh };
            }
            var m = new[] { Muestras(h.x), Muestras(h.y), Muestras(h.z) };
            Vector3 Redondear(Vector3 p)
            {
                if (pasos <= 0) return p;
                var q = new Vector3(Mathf.Clamp(p.x, -inner.x, inner.x), Mathf.Clamp(p.y, -inner.y, inner.y), Mathf.Clamp(p.z, -inner.z, inner.z));
                var d = p - q;
                return d.sqrMagnitude < 1e-12f ? p : q + d.normalized * bisel;
            }
            for (int eje = 0; eje < 3; eje++)
            {
                int u = (eje + 1) % 3, v = (eje + 2) % 3;
                for (int s = -1; s <= 1; s += 2)
                {
                    int nu = m[u].Length, nv = m[v].Length, b = f.V.Count;
                    for (int j = 0; j < nv; j++)
                        for (int i = 0; i < nu; i++)
                        {
                            var p = Vector3.zero; p[eje] = s * h[eje]; p[u] = m[u][i]; p[v] = m[v][j];
                            f.P(Redondear(p));
                        }
                    for (int j = 0; j + 1 < nv; j++)
                        for (int i = 0; i + 1 < nu; i++)
                        {
                            int a = b + j * nu + i, c = a + 1, d = a + nu + 1, e = a + nu;
                            if (s > 0) f.Cuad(a, c, d, e); else f.Cuad(a, e, d, c);
                        }
                }
            }
            return f;
        }

        // Sólido de revolución sobre Y. perfil = (radio, altura) de abajo hacia arriba; arco en grados (360 = completo).
        public static Forma Revolucion(Vector2[] perfil, int lados, float arco = 360f)
        {
            var f = new Forma { Curva = lados >= 6 };
            bool completo = arco >= 359.9f;
            lados = Math.Max(completo ? 3 : 1, lados);
            int cols = completo ? lados : lados + 1;
            var p = new List<Vector2>(perfil);
            if (p[0].x > 1e-4f) p.Insert(0, new Vector2(0f, p[0].y));
            if (p[p.Count - 1].x > 1e-4f) p.Add(new Vector2(0f, p[p.Count - 1].y));
            for (int k = 0; k < p.Count; k++)
                for (int i = 0; i < cols; i++)
                {
                    double g = i * arco * Math.PI / 180.0 / lados;
                    f.P(new Vector3((float)Math.Sin(g) * p[k].x, p[k].y, (float)Math.Cos(g) * p[k].x));
                }
            for (int k = 0; k + 1 < p.Count; k++)
                for (int i = 0; i < (completo ? lados : lados); i++)
                {
                    int i1 = completo ? (i + 1) % lados : i + 1;
                    int a = k * cols + i, b = k * cols + i1, c = (k + 1) * cols + i1, d = (k + 1) * cols + i;
                    f.Cuad(a, b, c, d);
                }
            if (!completo)   // tapas de los dos cortes
            {
                var contorno = new Vector2[p.Count];
                for (int k = 0; k < p.Count; k++) contorno[k] = p[k];
                var tris = Triangular(contorno);
                foreach (int col in new[] { 0, lados })
                    for (int t = 0; t < tris.Count; t += 3)
                    {
                        int a = tris[t] * cols + col, b = tris[t + 1] * cols + col, c = tris[t + 2] * cols + col;
                        if (col == 0) f.Tri(a, b, c); else f.Tri(a, c, b);
                    }
            }
            return f.Orientar();
        }

        // Toro en el plano XZ (arco < 360 lo deja abierto, con tapas).
        public static Forma Toro(float radio, float radioTubo, int lados, int ladosTubo, float arco = 360f)
        {
            var camino = new List<Vector3>();
            bool cerrado = arco >= 359.9f;
            int n = Math.Max(3, lados);
            for (int i = 0; i <= (cerrado ? n - 1 : n); i++)
            {
                double g = i * arco * Math.PI / 180.0 / n;
                camino.Add(new Vector3((float)Math.Sin(g) * radio, 0f, (float)Math.Cos(g) * radio));
            }
            return Barrido(Circulo(radioTubo, ladosTubo), camino, null, cerrado);
        }

        public static Vector2[] Circulo(float radio, int lados)
        {
            var c = new Vector2[Math.Max(3, lados)];
            for (int i = 0; i < c.Length; i++) { double g = i * Math.PI * 2 / c.Length; c[i] = new Vector2((float)Math.Cos(g) * radio, (float)Math.Sin(g) * radio); }
            return c;
        }

        // Barre un perfil cerrado (x = lateral, y = "arriba" del perfil) a lo largo de un camino. radios escala el perfil por punto.
        public static Forma Barrido(Vector2[] perfil, IReadOnlyList<Vector3> camino, float[] escalas = null, bool cerrado = false)
        {
            var f = new Forma { Curva = perfil.Length >= 6 || camino.Count >= 3 };
            int n = camino.Count, m = perfil.Length;
            if (n < 2) return f;
            var normal = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                var t = (cerrado ? camino[(i + 1) % n] - camino[(i - 1 + n) % n] : camino[Math.Min(n - 1, i + 1)] - camino[Math.Max(0, i - 1)]);
                if (t.sqrMagnitude < 1e-12f) t = Vector3.up;
                t.Normalize();
                if (i == 0) normal = Math.Abs(t.y) < 0.9f ? Vector3.up : Vector3.forward;
                normal -= t * Vector3.Dot(normal, t);                 // transporte paralelo
                if (normal.sqrMagnitude < 1e-8f) normal = Math.Abs(t.x) < 0.9f ? Vector3.right - t * t.x : Vector3.forward - t * t.z;
                normal.Normalize();
                var lado = Vector3.Cross(normal, t).normalized;
                float e = escalas != null ? escalas[Math.Min(i, escalas.Length - 1)] : 1f;
                for (int k = 0; k < m; k++) f.P(camino[i] + (lado * perfil[k].x + normal * perfil[k].y) * e);
            }
            for (int i = 0; i < (cerrado ? n : n - 1); i++)
            {
                int i1 = (i + 1) % n;
                for (int k = 0; k < m; k++)
                {
                    int k1 = (k + 1) % m;
                    f.Cuad(i * m + k, i * m + k1, i1 * m + k1, i1 * m + k);
                }
            }
            if (!cerrado)
            {
                var tris = Triangular(perfil);
                // La orientación de las tapas es opuesta entre sí y coherente con el costado.
                bool antihorario = Area(perfil) > 0f;
                for (int t = 0; t < tris.Count; t += 3)
                {
                    int a = tris[t], b = tris[t + 1], c = tris[t + 2];
                    if (antihorario) { f.Tri(a, c, b); f.Tri((n - 1) * m + a, (n - 1) * m + b, (n - 1) * m + c); }
                    else { f.Tri(a, b, c); f.Tri((n - 1) * m + a, (n - 1) * m + c, (n - 1) * m + b); }
                }
            }
            return f.Orientar();
        }

        // Une secciones con la misma cantidad de puntos (cada una un anillo cerrado) y tapa los extremos en abanico.
        public static Forma Loft(IReadOnlyList<Vector3[]> secciones, bool tapas = true)
        {
            var f = new Forma { Curva = secciones.Count >= 3 || secciones[0].Length >= 6 };
            int m = secciones[0].Length;
            foreach (var s in secciones) for (int k = 0; k < m; k++) f.P(s[k]);
            for (int i = 0; i + 1 < secciones.Count; i++)
                for (int k = 0; k < m; k++)
                {
                    int k1 = (k + 1) % m;
                    f.Cuad(i * m + k, i * m + k1, (i + 1) * m + k1, (i + 1) * m + k);
                }
            if (tapas)
            {
                var a = Vector3.zero; var b = Vector3.zero;
                for (int k = 0; k < m; k++) { a += secciones[0][k]; b += secciones[secciones.Count - 1][k]; }
                int ca = f.P(a / m), cb = f.P(b / m), u = (secciones.Count - 1) * m;
                for (int k = 0; k < m; k++) { int k1 = (k + 1) % m; f.Tri(ca, k1, k); f.Tri(cb, u + k, u + k1); }
            }
            return f.Orientar();
        }

        public static float Area(Vector2[] p)
        {
            float a = 0f;
            for (int i = 0; i < p.Length; i++) { var q = p[(i + 1) % p.Length]; a += p[i].x * q.y - q.x * p[i].y; }
            return a * 0.5f;
        }

        // Ear clipping de un polígono simple; devuelve índices en orden antihorario.
        public static List<int> Triangular(Vector2[] p)
        {
            var res = new List<int>();
            var idx = new List<int>();
            for (int i = 0; i < p.Length; i++) idx.Add(i);
            if (Area(p) < 0f) idx.Reverse();
            float Cruz(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            int guardia = p.Length * p.Length + 8;
            while (idx.Count > 3 && guardia-- > 0)
            {
                bool corto = false;
                for (int i = 0; i < idx.Count; i++)
                {
                    int ia = idx[(i + idx.Count - 1) % idx.Count], ib = idx[i], ic = idx[(i + 1) % idx.Count];
                    float z = Cruz(p[ia], p[ib], p[ic]);
                    if (z <= 1e-10f) { if (z > -1e-10f) { idx.RemoveAt(i); corto = true; break; } continue; }
                    bool dentro = false;
                    foreach (var j in idx)
                    {
                        if (j == ia || j == ib || j == ic) continue;
                        if (p[j] == p[ia] || p[j] == p[ib] || p[j] == p[ic]) continue;
                        if (Cruz(p[ia], p[ib], p[j]) >= 0f && Cruz(p[ib], p[ic], p[j]) >= 0f && Cruz(p[ic], p[ia], p[j]) >= 0f) { dentro = true; break; }
                    }
                    if (dentro) continue;
                    res.Add(ia); res.Add(ib); res.Add(ic); idx.RemoveAt(i); corto = true; break;
                }
                if (!corto) break;
            }
            if (idx.Count == 3) { res.Add(idx[0]); res.Add(idx[1]); res.Add(idx[2]); }
            return res;
        }

        // Contorno (plano XY) extruido en Z, con las aristas de las caras achaflanadas.
        public static Forma Extrusion(Vector2[] contorno, float fondo, float bisel)
        {
            var c = (Vector2[])contorno.Clone();
            if (Area(c) < 0f) Array.Reverse(c);
            int m = c.Length;
            float h = fondo * 0.5f;
            bisel = Mathf.Clamp(bisel, 0f, h * 0.9f);
            var dentro = c;
            if (bisel > 0f)
            {
                dentro = new Vector2[m];
                for (int i = 0; i < m; i++)
                {
                    Vector2 a = c[(i + m - 1) % m], b = c[i], d = c[(i + 1) % m];
                    Vector2 e1 = (b - a).normalized, e2 = (d - b).normalized;
                    Vector2 n1 = new Vector2(-e1.y, e1.x), n2 = new Vector2(-e2.y, e2.x);   // hacia adentro (antihorario)
                    var s = n1 + n2;
                    float k = Mathf.Max(0.35f, 1f + Vector2.Dot(n1, n2));
                    float largo = Mathf.Min((b - a).magnitude, (d - b).magnitude);
                    dentro[i] = b + s * (Mathf.Min(bisel, largo * 0.4f) / k);
                }
            }
            var f = new Forma { Curva = bisel > 0f || m >= 8 };
            void Anillo(Vector2[] p, float z) { foreach (var q in p) f.P(new Vector3(q.x, q.y, z)); }
            var capas = bisel > 0f ? 4 : 2;
            if (bisel > 0f) { Anillo(dentro, -h); Anillo(c, -h + bisel); Anillo(c, h - bisel); Anillo(dentro, h); }
            else { Anillo(c, -h); Anillo(c, h); }
            for (int l = 0; l + 1 < capas; l++)
                for (int k = 0; k < m; k++)
                {
                    int k1 = (k + 1) % m;
                    f.Cuad(l * m + k, l * m + k1, (l + 1) * m + k1, (l + 1) * m + k);
                }
            var tris = Triangular(dentro);
            for (int t = 0; t < tris.Count; t += 3)
            {
                f.Tri(tris[t], tris[t + 2], tris[t + 1]);
                int u = (capas - 1) * m;
                f.Tri(u + tris[t], u + tris[t + 1], u + tris[t + 2]);
            }
            return f.Orientar();
        }

        // Icosfera deformada con ruido. radios = semiejes. ruido = fracción del radio.
        public static Forma Roca(Vector3 radios, int semilla, float ruido, int subdiv, float frecuencia = 1.7f)
        {
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            var v = new List<Vector3> {
                new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0), new Vector3(0, -1, t), new Vector3(0, 1, t),
                new Vector3(0, -1, -t), new Vector3(0, 1, -t), new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1) };
            for (int i = 0; i < v.Count; i++) v[i] = v[i].normalized;
            var tris = new List<int> { 0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8, 3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1 };
            for (int s = 0; s < subdiv; s++)
            {
                var medios = new Dictionary<long, int>();
                var nuevos = new List<int>(tris.Count * 4);
                int Medio(int a, int b)
                {
                    long k = ((long)Math.Min(a, b) << 32) | (uint)Math.Max(a, b);
                    if (!medios.TryGetValue(k, out var i)) { i = v.Count; v.Add(((v[a] + v[b]) * 0.5f).normalized); medios[k] = i; }
                    return i;
                }
                for (int i = 0; i < tris.Count; i += 3)
                {
                    int a = tris[i], b = tris[i + 1], c = tris[i + 2], ab = Medio(a, b), bc = Medio(b, c), ca = Medio(c, a);
                    nuevos.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                tris = nuevos;
            }
            var f = new Forma { Curva = true };
            foreach (var p in v)
            {
                float r = 1f + ruido * (G.Ruido(p * frecuencia, semilla) + 0.45f * G.Ruido(p * (frecuencia * 2.3f), semilla + 7));
                f.P(Vector3.Scale(p * r, radios));
            }
            f.T.AddRange(tris);
            return f.Orientar();
        }

        // Superficie de doble cara a partir de una grilla [filas, columnas] (telas, hojas, chapas finas).
        public static Forma Lamina(Vector3[,] grilla, float grosor = 0.006f)
        {
            var f = new Forma { DosCaras = true, Curva = grilla.GetLength(0) > 2 || grilla.GetLength(1) > 2 };
            int nf = grilla.GetLength(0), nc = grilla.GetLength(1);
            var normales = new Vector3[nf, nc];
            for (int i = 0; i < nf; i++)
                for (int j = 0; j < nc; j++)
                {
                    var du = grilla[Math.Min(nf - 1, i + 1), j] - grilla[Math.Max(0, i - 1), j];
                    var dv = grilla[i, Math.Min(nc - 1, j + 1)] - grilla[i, Math.Max(0, j - 1)];
                    var n = Vector3.Cross(du, dv);
                    normales[i, j] = n.sqrMagnitude > 1e-12f ? n.normalized : Vector3.up;
                }
            for (int cara = 0; cara < 2; cara++)
            {
                int b = f.V.Count;
                for (int i = 0; i < nf; i++)
                    for (int j = 0; j < nc; j++) f.P(grilla[i, j] + normales[i, j] * (cara == 0 ? grosor * 0.5f : -grosor * 0.5f));
                for (int i = 0; i + 1 < nf; i++)
                    for (int j = 0; j + 1 < nc; j++)
                    {
                        int a = b + i * nc + j, d = a + 1, c = a + nc + 1, e = a + nc;
                        if (cara == 0) f.Cuad(a, e, c, d); else f.Cuad(a, d, c, e);
                    }
            }
            return f;
        }
    }
}
