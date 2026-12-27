using UnityEngine;

namespace SP.Historia
{
    // Pintor minimo por codigo para retratos y fondos: formas planas sobre un arreglo de pixeles (coordenadas con y hacia arriba).
    public sealed class Lienzo
    {
        public readonly int Ancho, Alto;
        public readonly Color32[] Px;
        public Lienzo(int ancho, int alto) { Ancho = ancho; Alto = alto; Px = new Color32[ancho * alto]; }

        public static Color32 C(int rgb, byte a = 255) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, a);

        void Punto(int x, int y, Color32 c)
        {
            if (x < 0 || y < 0 || x >= Ancho || y >= Alto) return;
            int i = y * Ancho + x;
            if (c.a == 255) { Px[i] = c; return; }
            var f = Px[i];
            float a = c.a / 255f;
            Px[i] = new Color32((byte)(f.r + (c.r - f.r) * a), (byte)(f.g + (c.g - f.g) * a), (byte)(f.b + (c.b - f.b) * a), (byte)Mathf.Max(f.a, c.a));
        }

        public void Degrade(Color32 abajo, Color32 arriba)
        {
            for (int y = 0; y < Alto; y++)
            {
                Color32 c = Color32.Lerp(abajo, arriba, y / (Alto - 1f));
                for (int x = 0; x < Ancho; x++) Px[y * Ancho + x] = c;
            }
        }

        public void Rect(float x, float y, float w, float h, Color32 c)
        {
            for (int j = Mathf.RoundToInt(y); j < Mathf.RoundToInt(y + h); j++)
                for (int i = Mathf.RoundToInt(x); i < Mathf.RoundToInt(x + w); i++) Punto(i, j, c);
        }

        public void Elipse(float cx, float cy, float rx, float ry, Color32 c)
        {
            for (int j = Mathf.FloorToInt(cy - ry); j <= cy + ry; j++)
                for (int i = Mathf.FloorToInt(cx - rx); i <= cx + rx; i++)
                {
                    float dx = (i + 0.5f - cx) / rx, dy = (j + 0.5f - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) Punto(i, j, c);
                }
        }

        // Poligono relleno (par-impar). Puntos como x0,y0,x1,y1...
        public void Poli(Color32 c, params float[] p)
        {
            int n = p.Length / 2;
            float minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < n; i++) { minY = Mathf.Min(minY, p[i * 2 + 1]); maxY = Mathf.Max(maxY, p[i * 2 + 1]); }
            var xs = new System.Collections.Generic.List<float>();
            for (int y = Mathf.FloorToInt(minY); y <= maxY; y++)
            {
                float yc = y + 0.5f;
                xs.Clear();
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float yi = p[i * 2 + 1], yj = p[j * 2 + 1];
                    if ((yi <= yc && yj > yc) || (yj <= yc && yi > yc))
                        xs.Add(p[i * 2] + (yc - yi) / (yj - yi) * (p[j * 2] - p[i * 2]));
                }
                xs.Sort();
                for (int k = 0; k + 1 < xs.Count; k += 2)
                    for (int x = Mathf.RoundToInt(xs[k]); x < Mathf.RoundToInt(xs[k + 1]); x++) Punto(x, y, c);
            }
        }

        public void Trazo(float x0, float y0, float x1, float y1, float grosor, Color32 c)
        {
            var d = new Vector2(x1 - x0, y1 - y0);
            var n = new Vector2(-d.y, d.x).normalized * grosor * 0.5f;
            Poli(c, x0 + n.x, y0 + n.y, x1 + n.x, y1 + n.y, x1 - n.x, y1 - n.y, x0 - n.x, y0 - n.y);
        }

        // Textura final; 'reducir' promedia bloques para suavizar los bordes.
        public Texture2D Textura(int reducir = 1)
        {
            int w = Ancho / reducir, h = Alto / reducir;
            var salida = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int r = 0, g = 0, b = 0, a = 0;
                    for (int j = 0; j < reducir; j++)
                        for (int i = 0; i < reducir; i++)
                        {
                            var p = Px[(y * reducir + j) * Ancho + x * reducir + i];
                            r += p.r; g += p.g; b += p.b; a += p.a;
                        }
                    int n = reducir * reducir;
                    salida[y * w + x] = new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), (byte)(a / n));
                }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels32(salida);
            t.Apply(false, false);
            return t;
        }
    }
}
