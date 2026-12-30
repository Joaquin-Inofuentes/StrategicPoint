using System.Collections.Generic;
using SP.Bestiario;
using UnityEngine;

namespace SP.EditorTools
{
    // D4 (PLAN §5.2): mascara de frente y de perfil de cada tipo, 64x64 sobre una ventana fija de 4x4 m (metros reales, sacada de las
    // mallas). Lectura estricta: dos tipos se confunden si CUALQUIERA de las dos vistas se superpone mas de 0,80 (interseccion sobre union) y la
    // altura difiere menos de 1,3x.
    public static class SiluetasEnMascara
    {
        public const int Lado = 64;
        public const float Ventana = 4f, BajoElPiso = 0.25f, Superposicion = 0.80f, Tamano = 1.3f;

        public sealed class Mascara
        {
            public readonly bool[] Frente = new bool[Lado * Lado], Perfil = new bool[Lado * Lado];
            public float Alto;
        }

        public static Mascara De(FichaDeEnemigo f, Transform padre)
        {
            var c = CuerpoDeBestiario.Armar(f, padre);
            c.Caminar(0f, 0f, 0.1f, 0f);
            var m = new Mascara();
            float min = float.MaxValue, max = float.MinValue;
            var a = new Vector3[3];
            foreach (var filtro in c.Raiz.GetComponentsInChildren<MeshFilter>())
            {
                var malla = filtro.sharedMesh;
                var v = malla.vertices; var t = malla.triangles;
                var matriz = padre.worldToLocalMatrix * filtro.transform.localToWorldMatrix;
                for (int i = 0; i < t.Length; i += 3)
                {
                    for (int k = 0; k < 3; k++) { a[k] = matriz.MultiplyPoint3x4(v[t[i + k]]); min = Mathf.Min(min, a[k].y); max = Mathf.Max(max, a[k].y); }
                    Rasterizar(m.Frente, P(a[0].x, a[0].y), P(a[1].x, a[1].y), P(a[2].x, a[2].y));
                    Rasterizar(m.Perfil, P(a[0].z, a[0].y), P(a[1].z, a[1].y), P(a[2].z, a[2].y));
                }
            }
            m.Alto = max - min;
            Object.DestroyImmediate(c.Raiz.gameObject);
            return m;
        }

        static Vector2 P(float u, float y) => new Vector2((u / Ventana + 0.5f) * Lado, (y + BajoElPiso) / Ventana * Lado);

        static float Lado2(Vector2 a, Vector2 b, float x, float y) => (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x);

        static void Rasterizar(bool[] m, Vector2 a, Vector2 b, Vector2 c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x))), x1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x)));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y))), y1 = Mathf.Min(Lado - 1, Mathf.FloorToInt(Mathf.Max(a.y, b.y, c.y)));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float d0 = Lado2(a, b, px, py), d1 = Lado2(b, c, px, py), d2 = Lado2(c, a, px, py);
                    if ((d0 >= 0 && d1 >= 0 && d2 >= 0) || (d0 <= 0 && d1 <= 0 && d2 <= 0)) m[y * Lado + x] = true;
                }
        }

        static float Comun(bool[] a, bool[] b)
        {
            int i = 0, u = 0;
            for (int k = 0; k < a.Length; k++) { if (a[k] && b[k]) i++; if (a[k] || b[k]) u++; }
            return u == 0 ? 1f : (float)i / u;
        }

        public static bool SeConfunden(Mascara a, Mascara b) =>
            Mathf.Max(a.Alto, b.Alto) / Mathf.Max(0.01f, Mathf.Min(a.Alto, b.Alto)) < Tamano
            && (Comun(a.Frente, b.Frente) > Superposicion || Comun(a.Perfil, b.Perfil) > Superposicion);

        // 14 familias de 8; cada tipo, frente (blanco) y perfil (celeste).
        public static void Hoja(List<Mascara> mascaras, string ruta)
        {
            const int Ancho = Lado * 2 + 8, Alto = Lado + 8;
            int filas = (mascaras.Count + 7) / 8;
            var hoja = new Texture2D(Ancho * 8, Alto * filas, TextureFormat.RGB24, false);
            var fondo = new Color32[hoja.width * hoja.height];
            for (int i = 0; i < fondo.Length; i++) fondo[i] = new Color32(24, 28, 38, 255);
            hoja.SetPixels32(fondo);
            for (int i = 0; i < mascaras.Count; i++)
            {
                int x0 = i % 8 * Ancho + 2, y0 = (filas - 1 - i / 8) * Alto + 4;
                for (int p = 0; p < Lado * Lado; p++)
                {
                    if (mascaras[i].Frente[p]) hoja.SetPixel(x0 + p % Lado, y0 + p / Lado, Color.white);
                    if (mascaras[i].Perfil[p]) hoja.SetPixel(x0 + Lado + 2 + p % Lado, y0 + p / Lado, new Color(0.45f, 0.8f, 1f));
                }
            }
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ruta));
            System.IO.File.WriteAllBytes(ruta, hoja.EncodeToPNG());
            Object.DestroyImmediate(hoja);
        }

        public static List<Mascara> Todas()
        {
            var padre = new GameObject("siluetas").transform;
            var lista = new List<Mascara>();
            foreach (var f in CatalogoDeEnemigos.Todos) lista.Add(De(f, padre));
            Object.DestroyImmediate(padre.gameObject);
            return lista;
        }
    }
}
