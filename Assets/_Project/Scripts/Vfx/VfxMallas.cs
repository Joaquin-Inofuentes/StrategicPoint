using System.Collections.Generic;
using UnityEngine;

namespace SP.Vfx
{
    // Mallas de radio 1 compartidas. Van con un material sin luz: no hay normales que se puedan anular.
    public static class VfxMallas
    {
        static readonly Dictionary<(Forma, int), Mesh> hechas = new Dictionary<(Forma, int), Mesh>();

        // Las 16 mallas posibles (cuatro formas y doce angulos de cono) se arman al arrancar: crearlas la primera vez que
        // se piden era basura en mitad del combate.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Precalentar()
        {
            foreach (Forma f in System.Enum.GetValues(typeof(Forma)))
                if (f != Forma.Sector) De(f);
            for (int a = 15; a <= 180; a += 15) De(Forma.Sector, a);
        }

        public static Mesh De(Forma forma, float angulo = 60f)
        {
            int a = forma == Forma.Sector ? Mathf.Clamp(Mathf.RoundToInt(angulo / 15f) * 15, 15, 180) : 0;
            if (hechas.TryGetValue((forma, a), out var m) && m != null) return m;
            var v = new List<Vector3>();
            var c = new List<Color>();
            var t = new List<int>();
            const int lados = 40;
            switch (forma)
            {
                case Forma.Anillo: Banda(v, c, t, lados, 0f, Mathf.PI * 2f, 0.78f, 0.9f, 1f, 0f, 1f); Banda(v, c, t, lados, 0f, Mathf.PI * 2f, 0.9f, 1f, 1f, 1f, 0.6f); break;
                case Forma.Disco: Banda(v, c, t, lados, 0f, Mathf.PI * 2f, 0f, 0.92f, 1f, 0.35f, 0.5f); Banda(v, c, t, lados, 0f, Mathf.PI * 2f, 0.92f, 1f, 1f, 1f, 1f); break;
                case Forma.Sector:
                {
                    float mitad = a * 0.5f * Mathf.Deg2Rad, centro = Mathf.PI * 0.5f;
                    Banda(v, c, t, 20, centro - mitad, centro + mitad, 0f, 0.93f, 1f, 0.3f, 0.55f);
                    Banda(v, c, t, 20, centro - mitad, centro + mitad, 0.93f, 1f, 1f, 1f, 1f);
                    break;
                }
                case Forma.Linea:
                    // ancho 1 (de -0.5 a 0.5), largo 1 hacia adelante; la escala pone las medidas.
                    Cuadro(v, c, t, -0.5f, 0.5f, 0.45f, 0.45f);
                    Cuadro(v, c, t, -0.5f, -0.42f, 1f, 1f);
                    Cuadro(v, c, t, 0.42f, 0.5f, 1f, 1f);
                    break;
                case Forma.Cupula:
                {
                    const int pisos = 6, gajos = 20;
                    for (int p = 0; p <= pisos; p++)
                        for (int g = 0; g <= gajos; g++)
                        {
                            float fi = p / (float)pisos * Mathf.PI * 0.5f, te = g / (float)gajos * Mathf.PI * 2f;
                            v.Add(new Vector3(Mathf.Cos(fi) * Mathf.Cos(te), Mathf.Sin(fi), Mathf.Cos(fi) * Mathf.Sin(te)));
                            c.Add(new Color(1f, 1f, 1f, p == 0 ? 0.9f : 0.1f + 0.25f * (1f - p / (float)pisos) + (g % 4 == 0 ? 0.25f : 0f)));
                        }
                    for (int p = 0; p < pisos; p++)
                        for (int g = 0; g < gajos; g++)
                        {
                            int i = p * (gajos + 1) + g, j = i + gajos + 1;
                            t.Add(i); t.Add(j); t.Add(i + 1); t.Add(i + 1); t.Add(j); t.Add(j + 1);
                        }
                    break;
                }
            }
            // Doble cara con vertices propios.
            int n = v.Count, nt = t.Count;
            for (int i = 0; i < n; i++) { v.Add(v[i]); c.Add(c[i]); }
            for (int i = 0; i < nt; i += 3) { t.Add(t[i] + n); t.Add(t[i + 2] + n); t.Add(t[i + 1] + n); }
            m = new Mesh { name = "SP_Vfx_" + forma, hideFlags = HideFlags.HideAndDontSave };
            m.SetVertices(v);
            m.SetColors(c);
            m.SetUVs(0, new Vector2[v.Count]);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            hechas[(forma, a)] = m;
            return m;
        }

        static void Banda(List<Vector3> v, List<Color> c, List<int> t, int lados, float desde, float hasta, float r0, float r1, float blanco, float alfa0, float alfa1)
        {
            int b = v.Count;
            for (int i = 0; i <= lados; i++)
            {
                float a = Mathf.Lerp(desde, hasta, i / (float)lados);
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                v.Add(d * r0); c.Add(new Color(blanco, blanco, blanco, alfa0));
                v.Add(d * r1); c.Add(new Color(blanco, blanco, blanco, alfa1));
            }
            for (int i = 0; i < lados; i++)
            {
                int k = b + i * 2;
                t.Add(k); t.Add(k + 2); t.Add(k + 1); t.Add(k + 1); t.Add(k + 2); t.Add(k + 3);
            }
        }

        static void Cuadro(List<Vector3> v, List<Color> c, List<int> t, float x0, float x1, float a0, float a1)
        {
            int b = v.Count;
            v.Add(new Vector3(x0, 0f, 0f)); v.Add(new Vector3(x0, 0f, 1f)); v.Add(new Vector3(x1, 0f, 1f)); v.Add(new Vector3(x1, 0f, 0f));
            c.Add(new Color(1f, 1f, 1f, a0)); c.Add(new Color(1f, 1f, 1f, a0)); c.Add(new Color(1f, 1f, 1f, a1)); c.Add(new Color(1f, 1f, 1f, a1));
            t.Add(b); t.Add(b + 1); t.Add(b + 2); t.Add(b); t.Add(b + 2); t.Add(b + 3);
        }
    }
}
