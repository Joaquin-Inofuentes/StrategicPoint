using UnityEngine;

namespace SP.Ambiente
{
    public static class MallasDeAmbiente
    {
        // Superficie de revolucion con uv (vuelta, altura 0..1): radio = perfil(h).
        public static Mesh Embudo(float alto, System.Func<float, float> radio, int lados = 28, int anillos = 20)
        {
            var v = new Vector3[(lados + 1) * (anillos + 1)];
            var uv = new Vector2[v.Length];
            var n = new Vector3[v.Length];
            var t = new int[lados * anillos * 6];
            for (int a = 0; a <= anillos; a++)
                for (int l = 0; l <= lados; l++)
                {
                    int i = a * (lados + 1) + l;
                    float h = a / (float)anillos, ang = l / (float)lados * Mathf.PI * 2f, r = radio(h);
                    v[i] = new Vector3(Mathf.Cos(ang) * r, h * alto, Mathf.Sin(ang) * r);
                    n[i] = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                    uv[i] = new Vector2(l / (float)lados, h);
                }
            int k = 0;
            for (int a = 0; a < anillos; a++)
                for (int l = 0; l < lados; l++)
                {
                    int i = a * (lados + 1) + l, j = i + lados + 1;
                    t[k++] = i; t[k++] = j; t[k++] = i + 1; t[k++] = i + 1; t[k++] = j; t[k++] = j + 1;
                }
            var m = new Mesh { name = "amb_embudo", vertices = v, uv = uv, normals = n, triangles = t };
            m.RecalculateBounds();
            return m;
        }
    }
}
