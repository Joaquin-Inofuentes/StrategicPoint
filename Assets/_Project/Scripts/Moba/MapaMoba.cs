using System.Collections.Generic;
using UnityEngine;

namespace SP.Moba
{
    // Playa de cargas de 150 m, simetrica: base Aurora abajo a la izquierda, base Ceniza arriba a la derecha, dos carriles (norte y sur)
    // y una via de tren en la otra diagonal que parte el mapa. La simulacion trabaja en 2D (x, y) y la vista lo pone en el plano XZ.
    public static class MapaMoba
    {
        public const float Lado = 150f, AnchoDeCarril = 11f;
        public const int Carriles = 2, NivelesDeTorre = 2;
        public static readonly string[] NombresDeCarril = { "norte", "sur" };
        public static readonly Vector2[] Bases = { new Vector2(14, 14), new Vector2(136, 136) };

        static readonly Vector2[][] rutas =
        {
            new[] { new Vector2(14, 14), new Vector2(14, 126), new Vector2(24, 136), new Vector2(136, 136) },
            new[] { new Vector2(14, 14), new Vector2(126, 14), new Vector2(136, 24), new Vector2(136, 136) },
        };
        // Distancia desde la base propia de la torre exterior y la interior.
        static readonly float[] torres = { 80f, 32f };
        public const float MedioAnchoDeVia = 2.6f;
        public static float LargoDeVia => Lado * 1.41421356f;

        public struct Circulo { public Vector2 Centro; public float Radio; }
        public static readonly Circulo[] Muros = LejosDeLaVia(Cuadruplicar(new[] { (29f, 50f, 4.5f), (29f, 84f, 6f), (46f, 79f, 5f), (53f, 67f, 3f), (35f, 118f, 6f), (61f, 92f, 5f), (24f, 36f, 3f) }));
        public static readonly Vector2[] Campamentos = { new Vector2(39, 66), new Vector2(66, 39), new Vector2(111, 84), new Vector2(84, 111) };
        // Los muelles donde cada bando descarga el convoy, que sale del centro.
        public static readonly Vector2[] Muelles = { new Vector2(62, 62), new Vector2(88, 88) };

        static Circulo[] LejosDeLaVia(Circulo[] todos) => System.Array.FindAll(todos, c => DistanciaAVia(c.Centro) > c.Radio + 4f);

        public static float DistanciaAVia(Vector2 p) => Mathf.Abs(p.x + p.y - Lado) * 0.70710678f;
        public static float EnLaVia(Vector2 p) => (p.x - p.y + Lado) * 0.70710678f;             // metros desde la punta (0, Lado)
        public static Vector2 PuntoDeVia(float s) => new Vector2(0f, Lado) + new Vector2(0.70710678f, -0.70710678f) * s;
        public static Vector2 FueraDeLaVia(Vector2 p) => new Vector2(0.70710678f, 0.70710678f) * (p.x + p.y < Lado ? -1f : 1f);

        // Donde un carril cruza las vias.
        public static Vector2 Cruce(int carril)
        {
            float a = 0f, b = Largo(carril);
            for (int i = 0; i < 24; i++)
            {
                float m = (a + b) * 0.5f;
                var p = PuntoDeCarril(carril, Bando.Aurora, m);
                if (p.x + p.y < Lado) a = m; else b = m;
            }
            return PuntoDeCarril(carril, Bando.Aurora, a);
        }

        static Circulo[] Cuadruplicar((float x, float y, float r)[] cuarto)
        {
            var l = new List<Circulo>();
            foreach (var (x, y, r) in cuarto)
                foreach (var p in new[] { new Vector2(x, y), new Vector2(y, x), new Vector2(Lado - x, Lado - y), new Vector2(Lado - y, Lado - x) })
                    if (!l.Exists(c => (c.Centro - p).sqrMagnitude < 1f)) l.Add(new Circulo { Centro = p, Radio = r });
            return l.ToArray();
        }

        // Camino del carril visto por un bando (de su base a la del otro).
        public static Vector2[] Ruta(int carril, Bando bando) => bando == Bando.Ceniza ? alReves[carril] : rutas[carril];   // no modificar
        static readonly Vector2[][] alReves = System.Array.ConvertAll(rutas, r => { var i = (Vector2[])r.Clone(); System.Array.Reverse(i); return i; });

        public static float Largo(int carril)
        {
            float l = 0f;
            for (int i = 1; i < rutas[carril].Length; i++) l += Vector2.Distance(rutas[carril][i - 1], rutas[carril][i]);
            return l;
        }

        public static Vector2 PuntoDeCarril(int carril, Bando bando, float distancia)
        {
            var r = Ruta(carril, bando);
            for (int i = 1; i < r.Length; i++)
            {
                float d = Vector2.Distance(r[i - 1], r[i]);
                if (distancia <= d) return Vector2.Lerp(r[i - 1], r[i], Mathf.Max(0f, distancia) / d);
                distancia -= d;
            }
            return r[r.Length - 1];
        }

        // Cuanto avanzo un punto por el carril (distancia del punto mas cercano de la ruta, medida desde la base del bando).
        public static float Avance(int carril, Bando bando, Vector2 p)
        {
            var r = Ruta(carril, bando);
            float acumulado = 0f, mejor = 0f, cerca = float.MaxValue;
            for (int i = 1; i < r.Length; i++)
            {
                Vector2 ab = r[i] - r[i - 1];
                float t = Mathf.Clamp01(Vector2.Dot(p - r[i - 1], ab) / ab.sqrMagnitude);
                float d = (r[i - 1] + ab * t - p).sqrMagnitude;
                if (d < cerca) { cerca = d; mejor = acumulado + ab.magnitude * t; }
                acumulado += ab.magnitude;
            }
            return mejor;
        }

        public static Vector2 PosicionDeTorre(int carril, int nivel, Bando bando)
        {
            float d = torres[nivel];
            Vector2 p = PuntoDeCarril(carril, bando, d), dir = (PuntoDeCarril(carril, bando, d + 1f) - p).normalized;
            // Espejado respecto de la diagonal del rio: visto en su sentido de marcha, cada bando corre la torre al lado contrario.
            return p + new Vector2(-dir.y, dir.x) * (bando == Bando.Aurora ? 3f : -3f) * (carril == 1 ? -1f : 1f);
        }

        // ------------------------------------------------------------ caminos
        const float Celda = 2f;
        const int N = 75;
        static bool[] libre;

        static void ArmarRejilla()
        {
            libre = new bool[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++) libre[y * N + x] = Libre(new Vector2((x + 0.5f) * Celda, (y + 0.5f) * Celda), 0.8f);
        }

        public static bool Libre(Vector2 p, float margen = 0f)
        {
            if (p.x < 3f || p.y < 3f || p.x > Lado - 3f || p.y > Lado - 3f) return false;
            foreach (var m in Muros) if ((p - m.Centro).sqrMagnitude < (m.Radio + margen) * (m.Radio + margen)) return false;
            return true;
        }

        // Empuja un punto fuera de los muros y dentro del mapa.
        public static Vector2 Sacar(Vector2 p, float radio)
        {
            foreach (var m in Muros)
            {
                Vector2 d = p - m.Centro;
                float minimo = m.Radio + radio, l = d.magnitude;
                if (l < minimo) p = m.Centro + (l < 0.01f ? Vector2.right : d / l) * minimo;
            }
            return new Vector2(Mathf.Clamp(p.x, 3f, Lado - 3f), Mathf.Clamp(p.y, 3f, Lado - 3f));
        }

        public static bool LineaLibre(Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float l2 = ab.sqrMagnitude;
            foreach (var m in Muros)
            {
                float t = l2 < 0.001f ? 0f : Mathf.Clamp01(Vector2.Dot(m.Centro - a, ab) / l2);
                if ((a + ab * t - m.Centro).sqrMagnitude < (m.Radio + 0.6f) * (m.Radio + 0.6f)) return false;
            }
            return true;
        }

        static int Indice(Vector2 p) => Mathf.Clamp((int)(p.y / Celda), 0, N - 1) * N + Mathf.Clamp((int)(p.x / Celda), 0, N - 1);
        static Vector2 Centro(int i) => new Vector2((i % N + 0.5f) * Celda, (i / N + 0.5f) * Celda);

        // A* sobre la rejilla; devuelve puntos ya suavizados (sin el origen).
        public static List<Vector2> Camino(Vector2 desde, Vector2 hasta) => Camino(desde, hasta, new List<Vector2>());

        // sub06: arreglos de trabajo reusados (cada ruta pedia ~0,3 MB) y la lista del heroe se vuelve a llenar.
        // El monticulo ordena igual que el SortedSet de antes (costo y, a igualdad, indice).
        // Uno por hilo: las pruebas juegan varias partidas a la vez.
        sealed class Trabajo
        {
            public readonly float[] Costo = new float[N * N];
            public readonly int[] Padre = new int[N * N];
            public readonly bool[] Cerrado = new bool[N * N];
            public readonly SP.Core.NodeMinHeap Abiertos = new SP.Core.NodeMinHeap();
            public readonly List<Vector2> Celdas = new List<Vector2>(128);
        }
        [System.ThreadStatic] static Trabajo trabajo;

        public static List<Vector2> Camino(Vector2 desde, Vector2 hasta, List<Vector2> salida)
        {
            salida.Clear();
            hasta = Sacar(hasta, 1f);
            if (LineaLibre(desde, hasta)) { salida.Add(hasta); return salida; }
            if (libre == null) ArmarRejilla();
            int a = Indice(desde), b = Indice(hasta);
            var t = trabajo ?? (trabajo = new Trabajo());
            var costo = t.Costo; var padre = t.Padre; var cerrado = t.Cerrado; var abiertos = t.Abiertos; var celdas = t.Celdas;
            System.Array.Clear(cerrado, 0, cerrado.Length);
            for (int i = 0; i < costo.Length; i++) { costo[i] = float.MaxValue; padre[i] = -1; }
            abiertos.Clear();
            costo[a] = 0f; abiertos.Push(a, 0f);
            while (abiertos.Count > 0)
            {
                int u = abiertos.Pop();
                if (u == b) break;
                if (cerrado[u]) continue;
                cerrado[u] = true;
                int ux = u % N, uy = u / N;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int x = ux + dx, y = uy + dy;
                        if ((dx == 0 && dy == 0) || x < 0 || y < 0 || x >= N || y >= N) continue;
                        int v = y * N + x;
                        if (cerrado[v] || (!libre[v] && v != b)) continue;
                        float c = costo[u] + (dx != 0 && dy != 0 ? 1.414f : 1f);
                        if (c >= costo[v]) continue;
                        costo[v] = c; padre[v] = u;
                        float hx = Mathf.Abs(x - b % N), hy = Mathf.Abs(y - b / N);
                        abiertos.Push(v, c + Mathf.Max(hx, hy) + 0.414f * Mathf.Min(hx, hy));
                    }
            }
            if (padre[b] < 0) { salida.Add(hasta); return salida; }
            celdas.Clear(); celdas.Add(hasta);
            for (int i = padre[b]; i >= 0 && i != a; i = padre[i]) celdas.Add(Centro(i));
            celdas.Reverse();
            Vector2 p = desde;
            for (int i = 0; i < celdas.Count; i++)
                if (i == celdas.Count - 1 || !LineaLibre(p, celdas[i + 1])) { salida.Add(celdas[i]); p = celdas[i]; }
            return salida;
        }
    }
}
