using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Matemática y datos de malla puros (sin llamadas nativas del motor): corren igual en el banco sin Editor.
    public static class G
    {
        public static Quaternion Eje(Vector3 eje, float grados)
        {
            double a = grados * Math.PI / 360.0; var n = eje.normalized; float s = (float)Math.Sin(a);
            return new Quaternion(n.x * s, n.y * s, n.z * s, (float)Math.Cos(a));
        }

        // Mismo orden que Quaternion.Euler: primero Z, después X, después Y.
        public static Quaternion Euler(Vector3 g) => Eje(Vector3.up, g.y) * Eje(Vector3.right, g.x) * Eje(Vector3.forward, g.z);

        // Giro que lleva 'desde' hasta 'hasta'.
        public static Quaternion Hacia(Vector3 desde, Vector3 hasta)
        {
            desde.Normalize(); hasta.Normalize();
            float d = Vector3.Dot(desde, hasta);
            if (d > 0.99999f) return new Quaternion(0f, 0f, 0f, 1f);
            var eje = Vector3.Cross(desde, hasta);
            if (d < -0.99999f) { eje = Vector3.Cross(Vector3.right, desde); if (eje.sqrMagnitude < 1e-6f) eje = Vector3.Cross(Vector3.up, desde); return Eje(eje, 180f); }
            return Eje(eje, (float)(Math.Acos(d) * 180.0 / Math.PI));
        }

        public static Matrix4x4 Matriz(Vector3 pos, Quaternion q, Vector3 e)
        {
            Vector3 x = q * new Vector3(e.x, 0f, 0f), y = q * new Vector3(0f, e.y, 0f), z = q * new Vector3(0f, 0f, e.z);
            return new Matrix4x4(new Vector4(x.x, x.y, x.z, 0f), new Vector4(y.x, y.y, y.z, 0f), new Vector4(z.x, z.y, z.z, 0f), new Vector4(pos.x, pos.y, pos.z, 1f));
        }

        public static float Determinante(in Matrix4x4 m) =>
            m.m00 * (m.m11 * m.m22 - m.m12 * m.m21) - m.m01 * (m.m10 * m.m22 - m.m12 * m.m20) + m.m02 * (m.m10 * m.m21 - m.m11 * m.m20);

        static float Hash(int x, int y, int z, int s)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + z * 1274126177 + s * 1103515245;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0x7fffffff) / (float)int.MaxValue;
            }
        }

        // Ruido de valor 3D en [-1, 1], determinista por semilla.
        public static float Ruido(Vector3 p, int semilla)
        {
            int x = (int)Math.Floor(p.x), y = (int)Math.Floor(p.y), z = (int)Math.Floor(p.z);
            float fx = p.x - x, fy = p.y - y, fz = p.z - z;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy); fz = fz * fz * (3f - 2f * fz);
            float a = Mathf.Lerp(Hash(x, y, z, semilla), Hash(x + 1, y, z, semilla), fx), b = Mathf.Lerp(Hash(x, y + 1, z, semilla), Hash(x + 1, y + 1, z, semilla), fx);
            float c = Mathf.Lerp(Hash(x, y, z + 1, semilla), Hash(x + 1, y, z + 1, semilla), fx), d = Mathf.Lerp(Hash(x, y + 1, z + 1, semilla), Hash(x + 1, y + 1, z + 1, semilla), fx);
            return Mathf.Lerp(Mathf.Lerp(a, b, fy), Mathf.Lerp(c, d, fy), fz) * 2f - 1f;
        }

        public static float Azar(this System.Random r, float min, float max) => min + (float)r.NextDouble() * (max - min);
    }

    // Triángulos sueltos de una pieza antes de suavizar. Convención de Unity: la normal es Cross(b-a, c-a).
    public sealed class Forma
    {
        public readonly List<Vector3> V = new List<Vector3>(128);
        public readonly List<int> T = new List<int>(256);
        public bool Curva;          // tiene rasgo curvo o biselado
        public bool DosCaras;       // lámina: no se reorienta por volumen

        public int P(Vector3 p) { V.Add(p); return V.Count - 1; }
        public void Tri(int a, int b, int c) { T.Add(a); T.Add(b); T.Add(c); }
        public void Cuad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }
        public int Triangulos => T.Count / 3;

        public float Volumen()
        {
            double v = 0;
            var o = V.Count > 0 ? V[0] : Vector3.zero;
            for (int i = 0; i < T.Count; i += 3) v += Vector3.Dot(V[T[i]] - o, Vector3.Cross(V[T[i + 1]] - o, V[T[i + 2]] - o));
            return (float)(v / 6.0);
        }

        public void Invertir() { for (int i = 0; i < T.Count; i += 3) { int x = T[i + 1]; T[i + 1] = T[i + 2]; T[i + 2] = x; } }

        // Orienta las caras hacia afuera en sólidos cerrados.
        public Forma Orientar() { if (!DosCaras && Volumen() < 0f) Invertir(); return this; }

        public Forma Sumar(Forma o)
        {
            int b = V.Count; V.AddRange(o.V);
            foreach (var i in o.T) T.Add(b + i);
            Curva |= o.Curva;
            return this;
        }
    }

    // Malla terminada de un material: vértices divididos por ángulo, normales suaves, UV por caja.
    public sealed class Submalla
    {
        public readonly string Material;
        public readonly List<Vector3> V = new List<Vector3>();
        public readonly List<Vector3> N = new List<Vector3>();
        public readonly List<Vector2> UV = new List<Vector2>();
        public readonly List<int> T = new List<int>();
        public Submalla(string material) { Material = material; }

        // Buffers reutilizados: armar un elemento no genera basura por pieza.
        static readonly Dictionary<long, int> puntos = new Dictionary<long, int>(1024);
        static Vector3[] cara = new Vector3[512];
        static float[] area = new float[512];
        static int[] punto = new int[1024], inicio = new int[1025], deCara = new int[2048], ultimo = new int[1024], previo = new int[2048];

        static void Crecer<T>(ref T[] a, int n) { if (a.Length < n) a = new T[Math.Max(n, a.Length * 2)]; }

        // Suaviza por ángulo (aristas duras sobre 'angulo') y agrega la forma, ya en coordenadas finales.
        public void Agregar(Forma f, float angulo = 40f)
        {
            float coseno = (float)Math.Cos(angulo * Math.PI / 180.0);
            var fv = f.V; var ft = f.T;
            int nv = fv.Count, nt = ft.Count / 3;
            Crecer(ref cara, nt); Crecer(ref area, nt); Crecer(ref punto, nv);
            puntos.Clear();
            for (int i = 0; i < nv; i++)
            {
                var p = fv[i];
                long k = ((long)(p.x * 2000f + 500000.5f) << 42) ^ ((long)(p.y * 2000f + 500000.5f) << 21) ^ (long)(p.z * 2000f + 500000.5f);
                if (!puntos.TryGetValue(k, out var id)) puntos[k] = id = puntos.Count;
                punto[i] = id;
            }
            int np = puntos.Count;
            Crecer(ref inicio, np + 1); Crecer(ref deCara, nt * 3); Crecer(ref ultimo, np); Crecer(ref previo, nt * 3);
            Array.Clear(inicio, 0, np + 1);
            for (int t = 0; t < nt; t++)
            {
                Vector3 a = fv[ft[t * 3]], b = fv[ft[t * 3 + 1]], c = fv[ft[t * 3 + 2]];
                float ux = b.x - a.x, uy = b.y - a.y, uz = b.z - a.z, vx = c.x - a.x, vy = c.y - a.y, vz = c.z - a.z;
                float nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx;
                float m = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                if (!(m > 1e-8f)) { area[t] = 0f; continue; }   // degenerada: no se emite
                cara[t] = new Vector3(nx / m, ny / m, nz / m); area[t] = m;
                inicio[punto[ft[t * 3]]]++; inicio[punto[ft[t * 3 + 1]]]++; inicio[punto[ft[t * 3 + 2]]]++;
            }
            for (int i = 1; i <= np; i++) inicio[i] += inicio[i - 1];   // fin de cada punto; al repartir queda el comienzo
            for (int t = 0; t < nt; t++)
            {
                if (area[t] == 0f) continue;
                for (int k = 0; k < 3; k++) deCara[--inicio[punto[ft[t * 3 + k]]]] = t;
            }
            for (int i = 0; i < np; i++) ultimo[i] = -1;
            int primero = V.Count;
            for (int t = 0; t < nt; t++)
            {
                if (area[t] == 0f) continue;
                var mia = cara[t];
                for (int k = 0; k < 3; k++)
                {
                    int p = punto[ft[t * 3 + k]];
                    float sx = 0f, sy = 0f, sz = 0f;
                    for (int j = inicio[p], fin = inicio[p + 1]; j < fin; j++)
                    {
                        int o = deCara[j];
                        var c = cara[o];
                        if (c.x * mia.x + c.y * mia.y + c.z * mia.z >= coseno) { sx += c.x * area[o]; sy += c.y * area[o]; sz += c.z * area[o]; }
                    }
                    float m = (float)Math.Sqrt(sx * sx + sy * sy + sz * sz);
                    var n = m > 1e-9f ? new Vector3(sx / m, sy / m, sz / m) : mia;
                    int idx = ultimo[p];
                    while (idx >= 0)
                    {
                        var q = N[idx];
                        if (q.x * n.x + q.y * n.y + q.z * n.z > 0.9999f) break;
                        idx = previo[idx - primero];
                    }
                    if (idx < 0)
                    {
                        idx = V.Count;
                        var pos = fv[ft[t * 3 + k]];
                        V.Add(pos); N.Add(n);
                        float ax = Math.Abs(n.x), ay = Math.Abs(n.y), az = Math.Abs(n.z);
                        UV.Add(ay >= ax && ay >= az ? new Vector2(pos.x, pos.z) : ax >= az ? new Vector2(pos.z, pos.y) : new Vector2(pos.x, pos.y));
                        Crecer(ref previo, idx - primero + 1);
                        previo[idx - primero] = ultimo[p]; ultimo[p] = idx;
                    }
                    T.Add(idx);
                }
            }
        }
    }
}
