using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Muros y cercos urbanos. Corre sobre X. E: tipo (albardilla|reja|escalonado|concertina|porton|ondulado|ele|calado|derruido|contrafuertes)
    [FamiliaMil("muro_medianera", "urbano_modular")]
    public sealed class Familia_MuroMedianera : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "albardilla"), muro = c.Mat("m1", "ladrillo"), piedra = c.Mat("m2", "piedra"), hierro = c.Mat("m3", "acero_oscuro");
            float an = f.Ancho, al = f.Alto, fo = f.Fondo, x = an * 0.5f;

            void Pano(float cx, float largo, float alto, float grosor, float cz = 0f) =>
                c.Caja(muro, new Vector3(cx, alto * 0.5f, cz), new Vector3(largo, alto, grosor), 0.015f);
            void Pilar(float px, float alto, float a, float pz = 0f, bool bola = false)
            {
                c.Caja(muro, new Vector3(px, alto * 0.5f, pz), new Vector3(a, alto, a), 0.025f);
                c.Caja(piedra, new Vector3(px, alto + 0.06f, pz), new Vector3(a + 0.14f, 0.14f, a + 0.14f), 0.035f);
                if (bola) c.Esfera(piedra, new Vector3(px, alto + 0.29f, pz), Vector3.one * a * 0.38f, default, 10);
            }
            void Barrote(float px, float y0, float y1, float pz = 0f)
            {
                c.Tubo(hierro, new[] { new Vector3(px, y0, pz), new Vector3(px, y1, pz) }, 0.022f, 5);
                using (c.Detalle()) c.Tronco(hierro, new Vector3(px, y1 + 0.07f, pz), 0.04f, 0.002f, 0.15f, default, 6, 0f);
            }
            void Riel(float a, float b, float y, float pz = 0f) => c.Tubo(hierro, new[] { new Vector3(a, y, pz), new Vector3(b, y, pz) }, 0.028f, 6);
            // Hiladas salientes para que el paño no se vea liso.
            void Junta(float cx, float largo, float y, float grosor) { using (c.Detalle()) c.Caja(muro, new Vector3(cx, y, 0f), new Vector3(largo, 0.08f, grosor + 0.04f), 0.01f); }

            if (tipo == "albardilla")
            {
                Pano(0f, an - 0.4f, al - 0.3f, 0.24f);
                c.Caja(piedra, new Vector3(0f, al - 0.25f, 0f), new Vector3(an - 0.3f, 0.12f, 0.36f), 0.04f);
                Junta(0f, an - 0.4f, 0.45f, 0.24f);
                for (int i = 0; i <= 2; i++) Pilar(-x + 0.25f + i * (an - 0.5f) / 2f, al - 0.1f, 0.42f);
            }
            else if (tipo == "reja")
            {
                Pano(0f, an - 0.3f, 0.6f, 0.3f);
                c.Caja(piedra, new Vector3(0f, 0.64f, 0f), new Vector3(an - 0.25f, 0.1f, 0.4f), 0.03f);
                for (int i = 0; i <= 3; i++) Pilar(-x + 0.22f + i * (an - 0.44f) / 3f, al - 0.3f, 0.4f, 0f, true);
                Riel(-x + 0.3f, x - 0.3f, 0.82f); Riel(-x + 0.3f, x - 0.3f, al - 0.5f);
                int n = Mathf.RoundToInt(an / 0.2f);
                for (int i = 1; i < n; i++) Barrote(-x + i * an / n, 0.62f, al - 0.3f);
            }
            else if (tipo == "escalonado")
            {
                const int n = 4;
                float w = an / n;
                for (int i = 0; i < n; i++)
                {
                    float h = al * (0.45f + 0.55f * i / (n - 1)) - 0.12f;
                    Pano(-x + w * (i + 0.5f), w + 0.02f, h, fo);
                    c.Caja(piedra, new Vector3(-x + w * (i + 0.5f), h + 0.05f, 0f), new Vector3(w + 0.1f, 0.14f, fo + 0.12f), 0.04f);
                }
                Pilar(-x - 0.1f, al * 0.5f, 0.45f); Pilar(x + 0.1f, al, 0.45f);
            }
            else if (tipo == "concertina")
            {
                Pano(0f, an, al - 0.7f, fo * 0.45f);
                for (int i = 0; i <= 4; i++)
                {
                    float px = -x + 0.1f + i * (an - 0.2f) / 4f;
                    c.Caja(piedra, new Vector3(px, (al - 0.7f) * 0.5f, 0f), new Vector3(0.2f, al - 0.7f, fo * 0.6f), 0.02f);
                    c.Tubo(hierro, new[] { new Vector3(px, al - 0.75f, 0f), new Vector3(px, al - 0.05f, 0f) }, 0.035f, 6);
                }
                int vueltas = Mathf.RoundToInt(an / 0.34f), pasos = vueltas * 9;
                var p = new Vector3[pasos + 1];
                for (int i = 0; i <= pasos; i++)
                {
                    float a = i * Mathf.PI * 2f / 9f;
                    p[i] = new Vector3(-x + an * i / pasos + Mathf.Sin(a) * 0.08f, al - 0.4f + Mathf.Cos(a) * 0.3f, Mathf.Sin(a) * 0.3f);
                }
                c.Tubo(hierro, p, 0.014f, 3);
                Riel(-x + 0.1f, x - 0.1f, al - 0.1f);
            }
            else if (tipo == "porton")
            {
                float luz = an * 0.4f, lado = (an - luz) * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    Pano(s * (x - lado * 0.5f), lado, al * 0.68f, 0.26f);
                    c.Caja(piedra, new Vector3(s * (x - lado * 0.5f), al * 0.68f + 0.05f, 0f), new Vector3(lado, 0.12f, 0.36f), 0.03f);
                    Pilar(s * (luz * 0.5f + 0.25f), al - 0.45f, 0.5f, 0f, true);
                    Pilar(s * (x - 0.18f), al * 0.72f, 0.36f);
                    for (int i = 0; i < 6; i++)
                    {
                        float px = s * (0.07f + i * (luz * 0.5f - 0.1f) / 6f), tope = al * 0.95f - i * al * 0.05f;
                        Barrote(px, 0.08f, tope);
                    }
                    c.Tubo(hierro, new[] { new Vector3(s * 0.04f, al * 0.92f, 0f), new Vector3(s * luz * 0.5f, al * 0.68f, 0f) }, 0.03f, 6);
                    Riel(s * 0.04f, s * luz * 0.5f, 0.25f);
                    Riel(s * 0.04f, s * luz * 0.5f, al * 0.5f);
                }
            }
            else if (tipo == "ondulado")
            {
                const int n = 24;
                var p = new Vector2[n + 3];
                p[0] = new Vector2(-x, 0f); p[1] = new Vector2(x, 0f);
                var cresta = new Vector3[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    float t = 1f - i / (float)n, y = al - 0.7f + 0.6f * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f));
                    p[i + 2] = new Vector2(-x + an * t, y);
                    cresta[i] = new Vector3(-x + an * t, y + 0.04f, 0f);
                }
                c.Extrusion(muro, Vector3.zero, p, fo, default, 0.015f);
                c.Tubo(piedra, cresta, fo * 0.62f, 8);
                for (int i = 0; i <= 3; i++) Pilar(-x + an * i / 3f, al - 0.55f, fo + 0.14f);
            }
            else if (tipo == "ele")
            {
                float h = al - 0.12f;
                Pano(0f, an, h, 0.26f, -fo * 0.5f);
                c.Caja(muro, new Vector3(-x, h * 0.5f, 0f), new Vector3(0.26f, h, fo), 0.015f);
                c.Caja(piedra, new Vector3(0f, h + 0.04f, -fo * 0.5f), new Vector3(an + 0.1f, 0.1f, 0.36f), 0.03f);
                c.Caja(piedra, new Vector3(-x, h + 0.04f, 0f), new Vector3(0.36f, 0.1f, fo + 0.1f), 0.03f);
                Pilar(-x, al + 0.12f, 0.46f, -fo * 0.5f); Pilar(x, al + 0.12f, 0.4f, -fo * 0.5f); Pilar(-x, al + 0.12f, 0.4f, fo * 0.5f);
                c.ColisionCaja(new Vector3(0f, al * 0.5f, -fo * 0.5f), new Vector3(an, al, 0.3f));
                c.ColisionCaja(new Vector3(-x, al * 0.5f, 0f), new Vector3(0.3f, al, fo));
            }
            else if (tipo == "calado")
            {
                Pano(0f, an, 0.5f, 0.24f);
                c.Caja(piedra, new Vector3(0f, al - 0.08f, 0f), new Vector3(an + 0.1f, 0.16f, 0.32f), 0.04f);
                int nx = Mathf.RoundToInt(an / 0.5f);
                float w = an / nx, h = (al - 0.66f) / 3f;
                for (int j = 0; j < 3; j++)
                    for (int i = 0; i < nx; i++)
                        c.Toro(piedra, new Vector3(-x + w * (i + 0.5f), 0.5f + h * (j + 0.5f), 0f), Mathf.Min(w, h) * 0.5f - 0.035f, 0.055f, new Vector3(90f, 0f, 0f), 10, 4);
                for (int i = 0; i <= 3; i++) Pilar(-x + an * i / 3f, al, 0.3f);
                for (int j = 1; j < 3; j++) Riel(-x, x, 0.5f + h * j);
            }
            else if (tipo == "derruido")
            {
                var r = c.Azar(5);
                const int n = 16;
                var p = new Vector2[n + 3];
                p[0] = new Vector2(-x, 0f); p[1] = new Vector2(x, 0f);
                for (int i = 0; i <= n; i++)
                {
                    float t = 1f - i / (float)n;
                    float h = t < 0.3f ? al * r.Azar(0.85f, 1f) : t < 0.65f ? al * r.Azar(0.2f, 0.42f) : al * r.Azar(0.45f, 0.75f);
                    p[i + 2] = new Vector2(-x + an * t, h);
                }
                c.Extrusion(muro, Vector3.zero, p, 0.3f, default, 0.01f);
                Junta(-x + an * 0.5f, an - 0.1f, 0.35f, 0.3f);
                for (int i = 0; i < 9; i++)
                {
                    float s = r.Azar(0.15f, 0.34f);
                    c.Roca(i % 3 == 0 ? piedra : muro, new Vector3(r.Azar(-x * 0.5f, x * 0.5f), s * 0.35f, (i % 2 == 0 ? 1f : -1f) * r.Azar(0.15f, fo * 0.4f)), new Vector3(s, s * 0.6f, s * 0.8f), i, 0.3f, default, 0.5f, 1);
                }
                c.Tubo(hierro, new[] { new Vector3(an * 0.02f, al * 0.15f, 0f), new Vector3(an * 0.04f, al * 0.55f, 0.02f), new Vector3(an * 0.1f, al * 0.65f, 0.2f) }, 0.018f, 5);
                c.ColisionCaja(new Vector3(0f, al * 0.25f, 0f), new Vector3(an, al * 0.5f, 0.35f));
            }
            else // contrafuertes: muro alto con copete de tejas
            {
                float h = al - 0.3f;
                Pano(0f, an, h, 0.36f);
                for (int i = 0; i <= 3; i++)
                {
                    float px = -x + 0.25f + i * (an - 0.5f) / 3f;
                    for (int s = -1; s <= 1; s += 2)
                        c.Extrusion(piedra, new Vector3(px, 0f, 0f), new[] { new Vector2(s * 0.14f, 0f), new Vector2(s * fo * 0.5f, 0f), new Vector2(s * fo * 0.5f, h * 0.2f), new Vector2(s * 0.14f, h * 0.82f) }, 0.4f, new Vector3(0f, -90f, 0f), 0.03f);
                }
                for (int i = -1; i <= 1; i += 2) c.Caja(hierro, new Vector3(0f, h + 0.1f, i * 0.15f), new Vector3(an + 0.2f, 0.08f, 0.42f), 0.015f, new Vector3(i * 28f, 0f, 0f));
                c.Tubo(hierro, new[] { new Vector3(-x - 0.1f, h + 0.22f, 0f), new Vector3(x + 0.1f, h + 0.22f, 0f) }, 0.08f, 8);
                c.Caja(piedra, new Vector3(0f, h, 0f), new Vector3(an + 0.05f, 0.1f, 0.44f), 0.02f);
                Junta(0f, an, h * 0.55f, 0.36f);
            }
        }
    }
}
