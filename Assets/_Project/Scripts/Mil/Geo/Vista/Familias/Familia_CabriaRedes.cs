using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Pescadería. E: tipo (secadero|nasas|cajas_nasa|pescado|mesa|cabria|carretel|monton|ahumadero|cajones)
    [FamiliaMil("cabria_redes", "puerto")]
    public sealed class Familia_CabriaRedes : IFamiliaGeo
    {
        ConstructorGeo c;
        const string Red = "lona", Hilo = "arena", Palo = "madera";   // Hilo: la malla se ve sobre fondo oscuro
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Red de hilos entre cuatro esquinas, con comba.
        void Malla(Vector3 a, Vector3 b, Vector3 cc, Vector3 d, int nu, int nv, Vector3 comba, float r = 0.014f)
        {
            Vector3 P(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, cc, u), v) + comba * Mathf.Sin(u * Mathf.PI) * Mathf.Sin(v * Mathf.PI * 0.8f + 0.2f);
            for (int i = 0; i <= nu; i++)
            {
                var p = new Vector3[5];
                for (int k = 0; k < 5; k++) p[k] = P(i / (float)nu, k / 4f);
                c.Tubo(Hilo, p, r, 4);
            }
            for (int j = 0; j <= nv; j++)
            {
                var p = new Vector3[5];
                for (int k = 0; k < 5; k++) p[k] = P(k / 4f, j / (float)nv);
                c.Tubo(Hilo, p, r, 4);
            }
        }

        // Nasa de medio cilindro acostada a lo largo de Z.
        void Nasa(Vector3 pos, float r, float largo, float yaw)
        {
            using (c.Grupo(pos, V(0f, yaw, 0f)))
            {
                c.Caja(Palo, V(0f, 0.035f, 0f), V(r * 2.1f, 0.07f, largo), 0.015f);
                for (int i = -1; i <= 1; i++)
                {
                    var aro = new Vector3[9];
                    for (int k = 0; k < 9; k++) { float g = k / 8f * Mathf.PI; aro[k] = V(Mathf.Cos(g) * r, 0.06f + Mathf.Sin(g) * r, i * largo * 0.47f); }
                    c.Tubo(Palo, aro, 0.028f, 6);
                }
                for (int k = 1; k < 6; k++)
                {
                    float g = k / 6f * Mathf.PI;
                    c.Tubo(Red, new[] { V(Mathf.Cos(g) * r, 0.06f + Mathf.Sin(g) * r, -largo * 0.48f), V(Mathf.Cos(g) * r, 0.06f + Mathf.Sin(g) * r, largo * 0.48f) }, 0.018f, 4);
                }
                using (c.Detalle()) c.Toro(Red, V(0f, 0.06f + r * 0.42f, largo * 0.48f), r * 0.3f, 0.03f, V(90f, 0f, 0f), 12, 5);
            }
        }

        void Pez(Vector3 p, float largo)
        {
            c.Esfera("metal_claro", p, V(largo * 0.14f, largo * 0.4f, largo * 0.07f), default, 8);
            c.Extrusion("metal_claro", p + V(0f, largo * 0.42f, 0f), new[] { new Vector2(0f, -largo * 0.08f), new Vector2(largo * 0.15f, largo * 0.12f), new Vector2(-largo * 0.15f, largo * 0.12f) }, largo * 0.04f, default, 0f);
        }

        void Cajon(Vector3 p, float w, float h, float d, float yaw, string mat)
        {
            using (c.Grupo(p, V(0f, yaw, 0f)))
            {
                c.Caja(mat, V(0f, 0.025f, 0f), V(w, 0.05f, d), 0.01f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(mat, V(s * (w * 0.5f - 0.025f), h * 0.5f, 0f), V(0.05f, h, d), 0.012f);
                    c.Caja(mat, V(0f, h * 0.5f, s * (d * 0.5f - 0.025f)), V(w, h, 0.05f), 0.012f);
                }
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cc, int lod)
        {
            c = cc;
            string tipo = f.S("tipo", "secadero");
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            string m = c.Mat("m1", "madera_oscura");
            var azar = c.Azar(1);

            if (tipo == "secadero")
            {
                for (int i = -1; i <= 1; i++)
                {
                    c.Tubo(m, new[] { V(i * W * 0.47f, 0f, 0f), V(i * W * 0.47f, H, 0f) }, 0.08f, 8, 0.055f);
                    c.Cilindro("piedra", V(i * W * 0.47f, 0.08f, 0f), 0.2f, 0.16f, default, 10);
                }
                c.Tubo(m, new[] { V(-W * 0.5f, H - 0.1f, 0f), V(W * 0.5f, H - 0.1f, 0f) }, 0.055f, 8);
                for (int s = -1; s <= 1; s += 2) Malla(V(s * W * 0.02f, H - 0.12f, 0f), V(s * W * 0.45f, H - 0.12f, 0f), V(s * W * 0.45f, H * 0.14f, D * 0.45f), V(s * W * 0.02f, H * 0.14f, D * 0.45f), 6, 6, V(0f, -H * 0.1f, D * 0.1f));
                using (c.Detalle()) for (int i = 0; i < 9; i++) c.Esfera("corteza", V((i - 4) * W * 0.11f, H - 0.14f, 0.06f), Vector3.one * 0.09f, default, 8);
            }
            else if (tipo == "nasas")
            {
                float r = W * 0.17f;
                for (int i = -1; i <= 1; i++) Nasa(V(i * r * 2.15f, 0f, 0f), r, D, azar.Azar(-5f, 5f));
                for (int i = 0; i < 2; i++) Nasa(V((i - 0.5f) * r * 2.15f, r + 0.07f, 0f), r, D, azar.Azar(-8f, 8f));
                Nasa(V(0f, r * 2f + 0.14f, 0f), r, D, 6f);
                using (c.Detalle()) c.Tubo(Red, new[] { V(W * 0.2f, r * 2f, D * 0.3f), V(W * 0.45f, r, D * 0.55f), V(W * 0.55f, 0.04f, D * 0.6f) }, 0.025f, 6);
            }
            else if (tipo == "cajas_nasa")
            {
                // jaulas prismáticas apiladas en columnas escalonadas
                float w = W / 2.1f, h = H / 3f;
                for (int col = 0; col < 2; col++)
                    for (int k = 0; k < 3 - col; k++)
                        using (c.Grupo(V((col - 0.5f) * w * 1.05f, k * h, 0f), V(0f, azar.Azar(-6f, 6f), 0f)))
                        {
                            for (int s = -1; s <= 1; s += 2)
                                for (int t = -1; t <= 1; t += 2) c.Caja(Palo, V(s * w * 0.46f, h * 0.5f, t * D * 0.46f), V(0.07f, h, 0.07f), 0.012f);
                            for (int y = 0; y < 2; y++)
                            {
                                float yy = 0.035f + y * (h - 0.07f);
                                for (int t = -1; t <= 1; t += 2)
                                {
                                    c.Tubo(Palo, new[] { V(-w * 0.49f, yy, t * D * 0.46f), V(w * 0.49f, yy, t * D * 0.46f) }, 0.045f, 6);
                                    c.Tubo(Palo, new[] { V(t * w * 0.46f, yy, -D * 0.49f), V(t * w * 0.46f, yy, D * 0.49f) }, 0.045f, 6);
                                }
                            }
                            for (int i = -2; i <= 2; i++) c.Tubo(Red, new[] { V(i * w * 0.15f, 0.04f, D * 0.46f), V(i * w * 0.15f, h - 0.04f, D * 0.46f), V(i * w * 0.15f, h - 0.04f, -D * 0.46f) }, 0.015f, 4);
                        }
            }
            else if (tipo == "pescado")
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) c.Tubo(m, new[] { V(s * W * 0.47f, 0f, t * D * 0.5f), V(s * W * 0.47f, H, -t * D * 0.06f) }, 0.055f, 8);
                for (int k = 0; k < 3; k++)
                {
                    float y = H * (0.94f - k * 0.27f), z = k == 0 ? 0f : (k == 1 ? 1f : -1f) * D * 0.14f;
                    c.Tubo(m, new[] { V(-W * 0.5f, y, z), V(W * 0.5f, y, z) }, 0.035f, 7);
                    if (z != 0f) for (int s = -1; s <= 1; s += 2) c.Tubo(m, new[] { V(s * W * 0.47f, y, -D * 0.25f), V(s * W * 0.47f, y, D * 0.25f) }, 0.035f, 6);
                    for (int i = 0; i < 6; i++) Pez(V((i - 2.5f) * W * 0.15f, y - 0.22f, z), azar.Azar(0.3f, 0.42f));
                }
            }
            else if (tipo == "mesa")
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) c.Caja(m, V(s * W * 0.43f, H * 0.2f, t * D * 0.38f), V(0.11f, H * 0.4f, 0.11f), 0.02f);
                float y = H * 0.4f;
                c.Caja(Palo, V(0f, y + 0.04f, 0f), V(W, 0.09f, D), 0.02f);
                c.Caja(m, V(0f, y + 0.16f, -D * 0.47f), V(W, 0.18f, 0.06f), 0.015f);
                for (int i = 0; i < 4; i++) using (c.Grupo(V(-W * 0.3f + i * W * 0.14f, y + 0.12f, 0.02f), V(90f, azar.Azar(-20f, 20f), 0f))) Pez(Vector3.zero, 0.38f);
                Cajon(V(W * 0.33f, y + 0.08f, 0f), W * 0.22f, 0.18f, D * 0.6f, 0f, m);
                for (int s = -1; s <= 1; s += 2) c.Tubo(m, new[] { V(s * W * 0.47f, 0f, -D * 0.45f), V(s * W * 0.47f, H, -D * 0.45f) }, 0.05f, 8);
                c.Caja("lona", V(0f, H - 0.02f, -D * 0.2f), V(W * 1.1f, 0.05f, D * 0.9f), 0.015f, V(10f, 0f, 0f));
                c.ColisionCaja(V(0f, y * 0.5f, 0f), V(W, y + 0.1f, D));
            }
            else if (tipo == "cabria")
            {
                // trípode con polea y red colgando (salabre grande)
                Vector3 cima = V(0f, H, 0f);
                for (int i = 0; i < 3; i++)
                {
                    var d = G.Eje(Vector3.up, i * 120f + 180f) * Vector3.forward;
                    c.Tubo(m, new[] { d * W * 0.5f, cima + d * -0.12f + V(0f, 0.15f, 0f) }, 0.09f, 8, 0.065f);
                }
                c.Toro("acero_oscuro", cima, 0.16f, 0.06f, V(0f, 0f, 90f), 12, 6);
                c.Toro(m, cima + V(0f, -0.14f, 0f), 0.17f, 0.04f, default, 12, 5);
                c.Tubo(Hilo, new[] { cima + V(0f, -0.1f, 0.14f), V(0f, H * 0.58f, 0.1f) }, 0.03f, 6);
                float r = W * 0.22f, y = H * 0.4f;
                c.Toro("acero_oscuro", V(0f, y, 0.1f), r, 0.035f, default, 18, 6);
                for (int i = 0; i < 6; i++)
                {
                    var d = G.Eje(Vector3.up, i * 60f) * Vector3.forward * r;
                    var o = V(0f, 0f, 0.1f);
                    c.Tubo(Hilo, new[] { V(0f, H * 0.59f, 0.1f), d + o + V(0f, y, 0f), d * 0.8f + o + V(0f, y * 0.6f, 0f), o + V(0f, y * 0.3f, 0f) }, 0.018f, 4);
                }
                c.Toro(Hilo, V(0f, y * 0.6f, 0.1f), r * 0.8f, 0.018f, default, 14, 4);
                c.Esfera("metal_claro", V(0f, y * 0.55f, 0.1f), V(r * 0.65f, r * 0.45f, r * 0.65f), default, 10);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), W * 0.2f, H);
            }
            else if (tipo == "carretel")
            {
                // tambor de red sobre caballetes
                float r = H * 0.4f, y = H - r - 0.04f;
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(m, V(s * W * 0.34f, y, 0f), r, 0.09f, V(0f, 0f, 90f), 22);
                    for (int t = -1; t <= 1; t += 2) c.Tubo("acero_oscuro", new[] { V(s * W * 0.46f, 0.04f, t * r * 0.9f), V(s * W * 0.46f, y, 0f) }, 0.07f, 8);
                    c.Caja("acero_oscuro", V(s * W * 0.46f, 0.06f, 0f), V(0.18f, 0.12f, r * 2.1f), 0.03f);
                }
                c.Cilindro("acero_oscuro", V(0f, y, 0f), 0.09f, W, V(0f, 0f, 90f), 10);
                c.Cilindro(Red, V(0f, y, 0f), r * 0.68f, W * 0.62f, V(0f, 0f, 90f), 20);
                using (c.Detalle()) for (int i = -4; i <= 4; i++) c.Toro(Red, V(i * W * 0.067f, y, 0f), r * 0.69f, 0.045f, V(0f, 0f, 90f + (i % 2) * 6f), 18, 5);
                Malla(V(-W * 0.28f, y, r * 0.71f), V(W * 0.28f, y, r * 0.71f), V(W * 0.34f, 0.03f, r * 1.7f), V(-W * 0.34f, 0.03f, r * 1.7f), 6, 4, V(0f, 0f, 0.1f), 0.018f);
            }
            else if (tipo == "monton")
            {
                // red amontonada con boyas de corcho
                c.Roca(Red, V(0f, H * 0.3f, 0f), V(W * 0.45f, H * 0.62f, D * 0.45f), 2, 0.35f, default, 0.5f, 2);
                c.Roca(Red, V(W * 0.27f, H * 0.18f, D * 0.2f), V(W * 0.24f, H * 0.36f, D * 0.26f), 7, 0.4f, default, 0.5f, 1);
                for (int k = 0; k < 4; k++)
                {
                    var p = new Vector3[9];
                    for (int i = 0; i < 9; i++)
                    {
                        float t = i / 8f * 2f - 1f;
                        p[i] = V(t * W * 0.52f, 0.05f + (1f - t * t) * H * (0.86f - k * 0.04f), (k - 1.5f) * D * 0.17f * (1f + 0.4f * (1f - t * t)) + Mathf.Sin(t * 5f + k) * 0.08f);
                    }
                    c.Tubo("corteza", p, 0.03f, 6);
                    for (int i = 1; i < 8; i += 2) c.Esfera(k % 2 == 0 ? "pintura_roja" : "madera", p[i], V(0.11f, 0.09f, 0.11f), default, 8);
                }
            }
            else if (tipo == "ahumadero")
            {
                string chapa = c.Mat("m2", "madera");
                c.Caja("piedra", V(0f, 0.12f, 0f), V(W + 0.2f, 0.24f, D + 0.2f), 0.05f);
                float h = H * 0.66f;
                c.Caja(chapa, V(0f, h * 0.5f + 0.2f, 0f), V(W, h, D), 0.05f);
                c.Extrusion(m, default, new[] { new Vector2(-W * 0.6f, h + 0.18f), new Vector2(W * 0.6f, h + 0.18f), new Vector2(0f, H - 0.25f) }, D + 0.3f);
                c.Caja(m, V(0f, h * 0.42f + 0.2f, D * 0.5f), V(W * 0.42f, h * 0.8f, 0.09f), 0.02f);
                for (int i = -3; i <= 3; i++) c.Caja(m, V(i * W * 0.14f, h * 0.5f + 0.2f, -D * 0.5f), V(0.06f, h, 0.07f), 0.012f);
                for (int s = -1; s <= 1; s += 2)
                    for (int i = -2; i <= 2; i++) c.Caja(m, V(s * W * 0.5f, h * 0.5f + 0.2f, i * D * 0.2f), V(0.07f, h, 0.06f), 0.012f);
                c.Cilindro("acero_oscuro", V(W * 0.22f, H - 0.25f, -D * 0.2f), 0.13f, 0.8f, default, 10);
                c.Cupula("acero_oscuro", V(W * 0.22f, H + 0.12f, -D * 0.2f), 0.22f, 0.13f, default, 10);
                c.Tubo("acero_oscuro", new[] { V(-W * 0.55f, h, D * 0.6f), V(W * 0.55f, h, D * 0.6f) }, 0.025f, 6);
                for (int s = -1; s <= 1; s += 2) c.Tubo("acero_oscuro", new[] { V(s * W * 0.45f, h, D * 0.45f), V(s * W * 0.45f, h, D * 0.62f) }, 0.025f, 5);
            }
            else
            {
                // cajones de pescado apilados y una balanza romana
                float w = W * 0.3f, h = H * 0.13f;
                for (int col = 0; col < 2; col++)
                    for (int k = 0; k < 3 - col; k++)
                        Cajon(V(-W * 0.34f + col * w * 1.08f, k * h, 0f), w, h, D * 0.7f, azar.Azar(-7f, 7f), k % 2 == 0 ? Palo : m);
                for (int i = 0; i < 4; i++) using (c.Grupo(V(-W * 0.34f + (i - 1.5f) * w * 0.18f, h * 2.82f, 0f), V(90f, i * 9f - 12f, 0f))) Pez(Vector3.zero, D * 0.55f);
                float x = W * 0.36f;
                c.Cilindro("acero_oscuro", V(x, 0.06f, 0f), D * 0.3f, 0.12f, default, 14);
                c.Tubo("acero_oscuro", new[] { V(x, 0.1f, 0f), V(x, H, 0f) }, 0.045f, 8);
                c.Tubo("acero_oscuro", new[] { V(x - W * 0.2f, H - 0.04f, 0f), V(x + W * 0.14f, H - 0.04f, 0f) }, 0.028f, 7);
                c.Cilindro("acero_oscuro", V(x + W * 0.12f, H - 0.18f, 0f), 0.07f, 0.24f, default, 10);
                float px = x - W * 0.18f;
                for (int i = 0; i < 3; i++)
                {
                    var d = G.Eje(Vector3.up, i * 120f) * Vector3.forward * 0.18f;
                    c.Tubo("acero_oscuro", new[] { V(px, H - 0.04f, 0f), V(px, H * 0.62f, 0f) + d }, 0.012f, 4);
                }
                c.Cupula("metal_claro", V(px, H * 0.62f, 0f), 0.24f, -0.1f, default, 14);
            }
        }
    }
}
