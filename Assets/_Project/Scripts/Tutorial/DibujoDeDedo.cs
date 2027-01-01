using UnityEngine;

namespace SP.Tutorial
{
    // La ficha "ARRASTRA": un dedo con una flecha a cada lado, dibujado por codigo (en tactil reemplaza al dibujo del mouse).
    public static class DibujoDeDedo
    {
        static Texture2D textura;

        static float Tramo(Vector2 p, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            return (p - a - ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude)).magnitude;
        }

        public static Texture2D Textura()
        {
            if (textura != null) return textura;
            const int w = 96, h = 56;
            textura = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Dedo", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var dedo = new Color(1f, 0.86f, 0.22f); var flecha = new Color(0.8f, 0.86f, 0.95f);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    // el dedo: el indice estirado y la palma
                    float d = Mathf.Min(Tramo(p, new Vector2(46f, 24f), new Vector2(46f, 46f)) - 7f, Tramo(p, new Vector2(46f, 12f), new Vector2(56f, 14f)) - 11f);
                    float f = Mathf.Min(Tramo(p, new Vector2(6f, 38f), new Vector2(28f, 38f)), Tramo(p, new Vector2(64f, 38f), new Vector2(90f, 38f)));
                    f = Mathf.Min(f, Mathf.Min(Tramo(p, new Vector2(6f, 38f), new Vector2(15f, 47f)), Tramo(p, new Vector2(6f, 38f), new Vector2(15f, 29f))));
                    f = Mathf.Min(f, Mathf.Min(Tramo(p, new Vector2(90f, 38f), new Vector2(81f, 47f)), Tramo(p, new Vector2(90f, 38f), new Vector2(81f, 29f)))) - 2.5f;
                    var c = d < 0.5f ? dedo : flecha;
                    c.a = Mathf.Clamp01(0.5f - Mathf.Min(d, f));
                    textura.SetPixel(x, y, c);
                }
            textura.Apply();
            return textura;
        }
    }
}
