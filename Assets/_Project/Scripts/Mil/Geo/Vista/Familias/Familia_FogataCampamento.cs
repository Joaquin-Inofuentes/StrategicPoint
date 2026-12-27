using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Fogones de campamento. E: tipo (fogata|tripode|parrilla|asador|troncos|tambor|horno|mesa|lenera|cocina)
    [FamiliaMil("fogata_campamento", "rural")]
    public sealed class Familia_FogataCampamento : IFamiliaGeo
    {
        // Tabla de canto vivo (12 triángulos) para piezas chicas o repetidas.
        static void Liston(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "fogata");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string lena = c.Mat("m1", "corteza"), piedra = c.Mat("m2", "piedra"), hierro = c.Mat("m3", "acero_oscuro"), brasa = c.Mat("m4", "luz_ambar");

            void Tronco(Vector3 a, Vector3 b, float r, string mat = null) => c.Tubo(mat ?? lena, new[] { a, b }, r, 6, r * 0.85f);
            void Fuego(Vector3 p, float r, int llamas)
            {
                for (int i = 0; i < llamas; i++)
                {
                    var dir = G.Eje(Vector3.up, i * 137f) * Vector3.forward * (i == 0 ? 0f : r * 0.5f);
                    float alto = r * (i == 0 ? 2.1f : 1.2f);
                    c.Tronco(brasa, p + dir + Vector3.up * alto * 0.5f, r * 0.3f, 0.01f, alto, default, 5, 0f);
                }
            }
            void Anillo(float r, int n)
            {
                var az = c.Azar(2);
                for (int i = 0; i < n; i++)
                {
                    var p = G.Eje(Vector3.up, i * 360f / n) * Vector3.forward * r;
                    c.Roca(piedra, p + Vector3.up * 0.07f, new Vector3(0.13f, 0.11f, 0.12f) * az.Azar(0.85f, 1.2f), i, 0.2f, new Vector3(0f, i * 360f / n, 0f), 0.4f, 1);
                }
            }
            void Cruzados(float r, float alto, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    var p = G.Eje(Vector3.up, i * 360f / n + 20f) * Vector3.forward * r;
                    Tronco(p + Vector3.up * 0.05f, -p * 0.15f + Vector3.up * alto, 0.055f);
                }
            }
            void Olla(Vector3 p, float r)
            {
                c.Revolucion(hierro, p, new[] { new Vector2(r * 0.6f, 0f), new Vector2(r, r * 0.35f), new Vector2(r, r * 0.9f), new Vector2(r * 0.82f, r * 1.2f), new Vector2(r * 0.9f, r * 1.3f) }, default, 12);
                c.Toro(hierro, p + Vector3.up * r * 1.3f, r * 0.9f, 0.012f, new Vector3(90f, 0f, 0f), 12, 5, 360f);
            }

            if (tipo == "fogata")
            {
                Anillo(w * 0.42f, 9);
                Cruzados(w * 0.32f, h * 0.85f, 7);
                Fuego(Vector3.zero, h * 0.34f, 5);
            }
            else if (tipo == "tripode")
            {
                Anillo(w * 0.28f, 9); Cruzados(w * 0.2f, 0.22f, 5); Fuego(Vector3.zero, 0.14f, 4);
                for (int i = 0; i < 3; i++)
                {
                    var p = G.Eje(Vector3.up, i * 120f) * Vector3.forward * w * 0.46f;
                    Tronco(p, -p * 0.12f + Vector3.up * h, 0.03f, hierro);
                }
                c.Tubo(hierro, new[] { new Vector3(0f, h * 0.9f, 0f), new Vector3(0f, h * 0.55f, 0f) }, 0.012f, 5);
                Olla(new Vector3(0f, h * 0.55f - 0.26f, 0f), 0.2f);
            }
            else if (tipo == "parrilla")
            {
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) Liston(c, hierro, new Vector3(sx * w * 0.45f, h * 0.45f, sz * d * 0.42f), new Vector3(0.05f, h * 0.9f, 0.05f));
                for (int s = -1; s <= 1; s += 2) Liston(c, hierro, new Vector3(0f, h * 0.9f, s * d * 0.42f), new Vector3(w * 0.95f, 0.05f, 0.05f));
                for (int i = 0; i < 9; i++) c.Cilindro(hierro, new Vector3(-w * 0.45f + w * 0.112f * i, h * 0.91f, 0f), 0.012f, d * 0.86f, new Vector3(90f, 0f, 0f), 5, 0f);
                for (int i = 0; i < 4; i++) Tronco(new Vector3(-w * 0.35f, 0.07f, -d * 0.25f + d * 0.17f * i), new Vector3(w * 0.35f, 0.07f, -d * 0.2f + d * 0.13f * i), 0.06f);
                Fuego(new Vector3(-w * 0.18f, 0.1f, 0f), 0.12f, 3); Fuego(new Vector3(w * 0.2f, 0.1f, 0f), 0.1f, 3);
                for (int i = 0; i < 4; i++) c.Bolsa(lena, new Vector3(-w * 0.3f + w * 0.15f * i, h * 0.95f, (i % 2 - 0.5f) * d * 0.3f), new Vector3(0.14f, 0.07f, 0.28f));
            }
            else if (tipo == "asador")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * w * 0.45f;
                    Tronco(new Vector3(x, 0f, 0f), new Vector3(x, h * 0.82f, 0f), 0.055f);
                    for (int l = -1; l <= 1; l += 2) Tronco(new Vector3(x, h * 0.78f, 0f), new Vector3(x, h, l * 0.13f), 0.035f);
                }
                c.Cilindro(hierro, new Vector3(0f, h * 0.84f, 0f), 0.022f, w * 1.1f, new Vector3(0f, 0f, 90f), 8);
                c.Bolsa(c.Mat("m1", "corteza"), new Vector3(0f, h * 0.84f, 0f), new Vector3(w * 0.45f, 0.26f, 0.24f));
                for (int i = 0; i < 4; i++) c.Cilindro(hierro, new Vector3(-w * 0.15f + w * 0.1f * i, h * 0.84f, 0f), 0.135f, 0.018f, new Vector3(0f, 0f, 90f), 8, 0f);
                Anillo(w * 0.22f, 6); Cruzados(w * 0.17f, 0.2f, 6); Fuego(Vector3.zero, 0.16f, 5);
            }
            else if (tipo == "troncos")
            {
                Anillo(0.42f, 7); Cruzados(0.3f, 0.5f, 6); Fuego(Vector3.zero, 0.2f, 4);
                int n = f.I("bancos", 3);
                for (int i = 0; i < n; i++)
                {
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 360f / n, 0f)))
                    {
                        Tronco(new Vector3(-w * 0.27f, 0.3f, -d * 0.42f), new Vector3(w * 0.27f, 0.3f, -d * 0.42f), 0.17f);
                        for (int s = -1; s <= 1; s += 2) c.Caja(lena, new Vector3(s * w * 0.18f, 0.08f, -d * 0.42f), new Vector3(0.18f, 0.18f, 0.38f), 0.04f);
                    }
                }
            }
            else if (tipo == "tambor")
            {
                float r = w * 0.45f;
                c.Cilindro(c.Mat("m2", "oxido"), new Vector3(0f, h * 0.36f, 0f), r, h * 0.72f, default, 16);
                for (int i = 1; i <= 2; i++) c.Toro(hierro, new Vector3(0f, h * 0.24f * i, 0f), r, 0.022f, default, 14, 4);
                c.Toro(hierro, new Vector3(0f, h * 0.72f, 0f), r, 0.03f, default, 14, 4);
                for (int i = 0; i < 6; i++)
                {
                    var p = G.Eje(Vector3.up, i * 60f) * Vector3.forward * (r + 0.004f);
                    Liston(c, brasa, p + Vector3.up * h * 0.12f, new Vector3(0.09f, 0.07f, 0.02f), new Vector3(0f, i * 60f, 0f));
                }
                for (int i = 0; i < 4; i++) { var p = G.Eje(Vector3.up, i * 90f + 30f) * Vector3.forward * r * 0.55f; Tronco(p * 0.4f + Vector3.up * h * 0.55f, p * 1.2f + Vector3.up * h * 0.92f, 0.035f); }
                Fuego(new Vector3(0f, h * 0.7f, 0f), h * 0.16f, 5);
            }
            else if (tipo == "horno")
            {
                string barro = c.Mat("m2", "tierra");
                c.Caja(barro, new Vector3(0f, h * 0.2f, 0f), new Vector3(w, h * 0.4f, d), 0.08f);
                c.Cupula(barro, new Vector3(0f, h * 0.39f, 0f), Mathf.Min(w, d) * 0.46f, h * 0.45f, default, 18);
                c.Arco(hierro == barro ? piedra : barro, new Vector3(0f, h * 0.4f, d * 0.43f), w * 0.3f, h * 0.22f, 0.08f, 0.2f, default, 10);
                c.Caja(hierro, new Vector3(0f, h * 0.49f, d * 0.43f), new Vector3(w * 0.28f, h * 0.17f, 0.12f), 0.02f);
                Fuego(new Vector3(0f, h * 0.4f, d * 0.5f), 0.07f, 3);
                c.Cilindro(barro, new Vector3(0f, h * 0.85f, -d * 0.18f), w * 0.09f, h * 0.35f, default, 12);
                for (int i = 0; i < 3; i++) Tronco(new Vector3(-w * 0.3f, 0.06f, d * 0.56f + i * 0.11f), new Vector3(w * 0.25f, 0.06f, d * 0.56f + i * 0.11f), 0.055f);
            }
            else if (tipo == "mesa")
            {
                c.Caja(lena, new Vector3(0f, h - 0.035f, 0f), new Vector3(w, 0.07f, d * 0.45f), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(lena, new Vector3(0f, h * 0.55f, s * d * 0.4f), new Vector3(w, 0.06f, 0.26f), 0.018f);
                    for (int l = -1; l <= 1; l += 2)
                    {
                        float x = l * w * 0.38f;
                        Tronco(new Vector3(x, 0f, s * d * 0.34f), new Vector3(x, h - 0.05f, s * d * 0.1f), 0.045f);
                    }
                    Liston(c, hierro, new Vector3(s * w * 0.38f, h * 0.51f, 0f), new Vector3(0.08f, 0.06f, d * 0.95f));
                }
                Olla(new Vector3(-w * 0.2f, h, 0f), 0.13f);
                for (int i = 0; i < 3; i++) c.Cilindro(piedra, new Vector3(w * (0.08f + 0.13f * i), h + 0.06f, (i % 2 - 0.5f) * 0.18f), 0.055f, 0.12f, default, 10);
                c.Cilindro(brasa, new Vector3(0.02f, h + 0.1f, 0.04f), 0.05f, 0.2f, default, 8);
                using (c.Grupo(new Vector3(w * 0.86f, 0f, 0f), default)) { Anillo(0.27f, 5); Cruzados(0.22f, 0.4f, 3); Fuego(Vector3.zero, 0.2f, 3); }
            }
            else if (tipo == "lenera")
            {
                float r = 0.115f;
                int cols = Mathf.RoundToInt(w / (r * 2.05f)), filas = Mathf.RoundToInt(h / (r * 1.8f));
                var az = c.Azar(4);
                for (int j = 0; j < filas; j++)
                    for (int i = 0; i < cols - j % 2; i++)
                    {
                        var p = new Vector3(-w * 0.5f + r + i * r * 2.05f + (j % 2) * r, r + j * r * 1.75f, az.Azar(-0.04f, 0.04f));
                        c.Cilindro(lena, p, r * az.Azar(0.92f, 1.05f), d, new Vector3(90f, 0f, 0f), 7, 0f);
                    }
                for (int s = -1; s <= 1; s += 2)
                    for (int l = -1; l <= 1; l += 2) Tronco(new Vector3(s * (w * 0.5f + 0.04f), 0f, l * d * 0.3f), new Vector3(s * (w * 0.5f + 0.04f), h + 0.1f, l * d * 0.3f), 0.05f, hierro);
                Tronco(new Vector3(w * 0.65f, 0f, d * 0.4f), new Vector3(w * 0.65f, 0.42f, d * 0.4f), 0.2f);
                Liston(c, hierro, new Vector3(w * 0.65f, 0.48f, d * 0.4f), new Vector3(0.06f, 0.14f, 0.22f));
                Tronco(new Vector3(w * 0.65f, 0.5f, d * 0.4f), new Vector3(w * 0.88f, 0.85f, d * 0.4f), 0.022f);
                using (c.Grupo(new Vector3(-w * 0.85f, 0f, d * 0.4f), default)) { Anillo(0.27f, 5); Cruzados(0.22f, 0.4f, 3); Fuego(Vector3.zero, 0.2f, 3); }
            }
            else   // cocina: fogón en U de piedras con chapa, pava y olla
            {
                var az = c.Azar(5);
                for (int k = 0; k < 3; k++)
                    for (int i = 0; i < 5; i++)
                    {
                        float y = 0.1f + k * 0.17f;
                        Liston(c, piedra, new Vector3(-w * 0.4f + w * 0.2f * i, y, -d * 0.38f), new Vector3(w * 0.19f, 0.17f, 0.22f * az.Azar(0.9f, 1.1f)));
                        if (i < 3) for (int s = -1; s <= 1; s += 2) Liston(c, piedra, new Vector3(s * w * 0.42f, y, -d * 0.14f + d * 0.24f * i), new Vector3(0.2f * az.Azar(0.9f, 1.1f), 0.17f, d * 0.23f));
                    }
                Liston(c, hierro, new Vector3(0f, 0.55f, -d * 0.1f), new Vector3(w * 0.98f, 0.035f, d * 0.6f));
                c.Cilindro(hierro, new Vector3(-w * 0.4f, h * 0.6f, -d * 0.4f), 0.07f, h * 0.8f, default, 10);
                Olla(new Vector3(-w * 0.1f, 0.56f, -d * 0.1f), 0.19f); Olla(new Vector3(w * 0.25f, 0.56f, -d * 0.05f), 0.12f);
                Fuego(new Vector3(0f, 0.02f, -d * 0.05f), 0.16f, 4);
                for (int i = -1; i <= 1; i++) Tronco(new Vector3(i * 0.15f, 0.06f, d * 0.45f), new Vector3(i * 0.05f, 0.08f, -d * 0.1f), 0.055f);
            }

            c.ColisionCaja(new Vector3(0f, Mathf.Min(h, 1f) * 0.25f, 0f), new Vector3(w * 0.8f, Mathf.Min(h, 1f) * 0.5f, d * 0.8f));
        }
    }
}
