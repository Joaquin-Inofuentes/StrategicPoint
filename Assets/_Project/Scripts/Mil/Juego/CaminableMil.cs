using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Mil.Juego
{
    // Distancia exacta, vista desde arriba, entre la huella de un objeto y lo caminable (los triangulos del NavMesh), sin
    // depender de la altura como NavMesh.SamplePosition.
    public sealed class CaminableMil
    {
        const float Celda = 8f;
        readonly Vector2[] v;
        readonly int[] t;
        readonly Dictionary<(int, int), List<int>> celdas = new Dictionary<(int, int), List<int>>();

        public CaminableMil(NavMeshTriangulation malla)
        {
            v = new Vector2[malla.vertices.Length];
            for (int i = 0; i < v.Length; i++) v[i] = new Vector2(malla.vertices[i].x, malla.vertices[i].z);
            t = malla.indices;
            for (int i = 0; i < t.Length; i += 3)
            {
                var min = Vector2.Min(v[t[i]], Vector2.Min(v[t[i + 1]], v[t[i + 2]]));
                var max = Vector2.Max(v[t[i]], Vector2.Max(v[t[i + 1]], v[t[i + 2]]));
                for (int x = C(min.x); x <= C(max.x); x++)
                    for (int z = C(min.y); z <= C(max.y); z++)
                    {
                        if (!celdas.TryGetValue((x, z), out var l)) celdas[(x, z)] = l = new List<int>();
                        l.Add(i);
                    }
            }
        }

        static int C(float a) => Mathf.FloorToInt(a / Celda);

        // Hay NavMesh a menos de 'margen' del rectangulo (min, max) en el plano XZ?
        public bool Cerca(Vector2 min, Vector2 max, float margen)
        {
            for (int x = C(min.x - margen); x <= C(max.x + margen); x++)
                for (int z = C(min.y - margen); z <= C(max.y + margen); z++)
                    if (celdas.TryGetValue((x, z), out var l))
                        foreach (var i in l)
                            if (Distancia(min, max, v[t[i]], v[t[i + 1]], v[t[i + 2]]) < margen) return true;
            return false;
        }

        public static float Distancia(Vector2 min, Vector2 max, Vector2 a, Vector2 b, Vector2 c)
        {
            // El rectangulo entero adentro del triangulo, o un vertice del triangulo adentro del rectangulo.
            if (Adentro(min, a, b, c) || (a.x >= min.x && a.x <= max.x && a.y >= min.y && a.y <= max.y)) return 0f;
            var p = new Vector2(max.x, min.y);
            var q = new Vector2(min.x, max.y);
            float d = float.MaxValue;
            void Lado(Vector2 r0, Vector2 r1)
            {
                d = Mathf.Min(d, Segmentos(r0, r1, a, b), Segmentos(r0, r1, b, c), Segmentos(r0, r1, c, a));
            }
            Lado(min, p); Lado(p, max); Lado(max, q); Lado(q, min);
            return d;
        }

        static float Cruz(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        static bool Adentro(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float u = Cruz(b - a, p - a), w = Cruz(c - b, p - b), z = Cruz(a - c, p - c);
            return (u >= 0f && w >= 0f && z >= 0f) || (u <= 0f && w <= 0f && z <= 0f);
        }

        static float APunto(Vector2 p, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            float k = ab.sqrMagnitude < 1e-8f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return (p - (a + ab * k)).magnitude;
        }

        static float Segmentos(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            if (Cruz(b - a, c - a) * Cruz(b - a, d - a) < 0f && Cruz(d - c, a - c) * Cruz(d - c, b - c) < 0f) return 0f;
            return Mathf.Min(APunto(a, c, d), APunto(b, c, d), Mathf.Min(APunto(c, a, b), APunto(d, a, b)));
        }
    }
}
