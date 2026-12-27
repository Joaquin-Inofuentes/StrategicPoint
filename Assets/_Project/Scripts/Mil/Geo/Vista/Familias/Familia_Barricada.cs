using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Barricada improvisada a lo largo de X. E: tipo (neumaticos|muebles|bloques|erizos|chapas|barriles|palets|troncos|escombro|alambre)
    [FamiliaMil("barricada", "ruinas")]
    public sealed class Familia_Barricada : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "neumaticos");
            float L = f.Ancho, H = f.Alto, D = f.Fondo;
            var r = c.Azar(4);
            if (tipo == "neumaticos")
            {
                int columnas = Mathf.RoundToInt(L / 0.8f), pisos = Mathf.RoundToInt(H / 0.27f);
                for (int i = 0; i < columnas; i++)
                {
                    int n = pisos - (i % 3 == 1 ? 1 : 0) - (i == columnas - 1 ? 2 : 0);
                    for (int k = 0; k < n; k++)
                        c.Toro("goma", new Vector3((i + 0.5f) * L / columnas - L * 0.5f + r.Azar(-0.04f, 0.04f), 0.14f + k * 0.26f, r.Azar(-0.05f, 0.05f)), 0.27f, 0.14f, default, 12, 6);
                }
                c.Caja("madera", new Vector3(-L * 0.15f, pisos * 0.26f + 0.02f, 0f), new Vector3(L * 0.55f, 0.07f, 0.22f), 0.015f, new Vector3(0f, 6f, -5f));
                for (int i = 0; i < 2; i++) c.Toro("goma", new Vector3((i - 0.5f) * L * 0.6f, 0.38f, 0.47f), 0.27f, 0.13f, new Vector3(68f, 0f, 0f), 12, 6);
            }
            else if (tipo == "muebles")
            {
                // ropero caído, mesa patas arriba, sillas y colchón
                c.Caja("madera_oscura", new Vector3(-L * 0.24f, 0.4f, 0f), new Vector3(L * 0.42f, 0.8f, 0.6f), 0.04f);
                c.Caja("madera", new Vector3(-L * 0.24f, 0.4f, 0.31f), new Vector3(L * 0.36f, 0.6f, 0.03f), 0.008f);
                c.Caja("madera", new Vector3(L * 0.2f, 0.06f, 0f), new Vector3(L * 0.4f, 0.1f, 0.8f), 0.025f);
                for (int i = 0; i < 4; i++) c.Tubo("madera_oscura", new[] { new Vector3(L * 0.2f + (i % 2 == 0 ? -1 : 1) * L * 0.17f, 0.08f, i < 2 ? -0.32f : 0.32f), new Vector3(L * 0.2f + (i % 2 == 0 ? -1 : 1) * L * 0.19f, 0.9f, i < 2 ? -0.36f : 0.36f) }, 0.045f, 8);
                for (int k = 0; k < 3; k++)
                    using (c.Grupo(new Vector3(-L * 0.35f + k * L * 0.27f, k == 2 ? 0.66f : 0.98f, 0f), new Vector3(r.Azar(-25f, 25f), r.Azar(0f, 180f), k == 1 ? 155f : r.Azar(-20f, 20f))))
                    {
                        c.Caja("madera", Vector3.zero, new Vector3(0.45f, 0.06f, 0.45f), 0.015f);
                        for (int i = 0; i < 4; i++) c.Tubo("madera_oscura", new[] { new Vector3(i % 2 == 0 ? -0.19f : 0.19f, 0f, i < 2 ? -0.19f : 0.19f), new Vector3(i % 2 == 0 ? -0.21f : 0.21f, -0.45f, i < 2 ? -0.21f : 0.21f) }, 0.025f, 6);
                        c.Caja("madera", new Vector3(0f, 0.28f, -0.2f), new Vector3(0.45f, 0.52f, 0.05f), 0.015f);
                    }
                c.CajaRedonda("lona", new Vector3(L * 0.08f, 0.5f, 0.45f), new Vector3(L * 0.36f, 0.9f, 0.18f), 0.09f, new Vector3(-16f, 0f, 7f));
            }
            else if (tipo == "bloques")
            {
                var perfil = new[] { new Vector2(-D * 0.5f, 0f), new Vector2(D * 0.5f, 0f), new Vector2(D * 0.5f, H * 0.18f), new Vector2(D * 0.18f, H * 0.4f), new Vector2(D * 0.13f, H), new Vector2(-D * 0.13f, H), new Vector2(-D * 0.18f, H * 0.4f), new Vector2(-D * 0.5f, H * 0.18f) };
                for (int i = 0; i < 4; i++)
                {
                    float x = (i - 1.5f) * L * 0.25f;
                    var p = new Vector3(x, 0f, i == 2 ? D * 0.35f : 0f);
                    using (c.Grupo(p, new Vector3(0f, i == 2 ? 24f : r.Azar(-4f, 4f), 0f)))
                    {
                        c.Extrusion("hormigon", Vector3.zero, perfil, L * 0.235f, new Vector3(0f, 90f, 0f), 0.04f);
                        using (c.Detalle())
                        {
                            c.Caja("pintura_amarilla", new Vector3(0f, H * 0.72f, 0f), new Vector3(L * 0.2f, H * 0.1f, D * 0.32f), 0.01f);
                            c.Toro("oxido", new Vector3(0f, H, 0f), 0.09f, 0.018f, new Vector3(90f, 0f, 0f), 10, 5, 180f);
                        }
                    }
                }
            }
            else if (tipo == "erizos")
            {
                float l = H * 0.8f;
                for (int i = 0; i < 3; i++)
                    using (c.Grupo(new Vector3((i - 1) * L * 0.34f, H * 0.45f, i == 1 ? D * 0.2f : -D * 0.1f), new Vector3(0f, i * 37f, 0f)))
                    {
                        var ejes = new[] { new Vector3(1f, 0.8f, 0f), new Vector3(-0.5f, 0.8f, 0.87f), new Vector3(-0.5f, 0.8f, -0.87f) };
                        foreach (var e in ejes)
                        {
                            var d = e.normalized * l * 0.9f;
                            c.Barrido("oxido", new[] { new Vector2(-0.08f, -0.08f), new Vector2(0.08f, -0.08f), new Vector2(0.08f, -0.045f), new Vector2(0.02f, -0.045f), new Vector2(0.02f, 0.08f), new Vector2(-0.02f, 0.08f), new Vector2(-0.02f, -0.045f), new Vector2(-0.08f, -0.045f) }, new[] { -d, d });
                        }
                        c.Esfera("acero_oscuro", Vector3.zero, Vector3.one * 0.13f, default, 10);
                        using (c.Detalle())
                            foreach (var e in ejes)
                                for (int s = -1; s <= 1; s += 2)
                                    c.Tubo("acero_oscuro", new[] { e.normalized * (s * l * 0.5f), e.normalized * (s * l * 0.62f) }, 0.1f, 8);
                    }
            }
            else if (tipo == "chapas")
            {
                int n = 4;
                for (int i = 0; i < n; i++)
                {
                    float x0 = -L * 0.5f + i * L / n, w = L / n * 1.08f, alto = H * r.Azar(0.75f, 1f);
                    var g = new Vector3[2, 13];
                    for (int j = 0; j < 13; j++) { float x = x0 + w * j / 12f, z = (j % 2) * 0.07f + (i % 2) * 0.05f; g[0, j] = new Vector3(x, 0f, z); g[1, j] = new Vector3(x, alto, z); }
                    c.Lamina(i % 2 == 0 ? "oxido" : "pintura_azul", g, default, default, 0.02f);
                    c.Tubo("madera", new[] { new Vector3(x0 + w * 0.5f, 0f, -D * 0.6f), new Vector3(x0 + w * 0.5f, alto * 0.7f, 0f) }, 0.06f, 8);
                }
                for (int i = 0; i <= n; i++) c.Cilindro("madera", new Vector3(-L * 0.5f + i * L / n, H * 0.5f, -0.04f), 0.07f, H, default, 8);
                c.Caja("madera_oscura", new Vector3(0f, H * 0.6f, 0.15f), new Vector3(L, 0.14f, 0.06f), 0.02f, new Vector3(0f, 0f, 4f));
            }
            else if (tipo == "barriles")
            {
                void Barril(Vector3 p, Vector3 giro, string m)
                {
                    using (c.Grupo(p, giro))
                    {
                        c.Cilindro(m, Vector3.zero, 0.3f, 0.9f, default, 14, 0.03f);
                        using (c.Detalle()) for (int s = -1; s <= 1; s += 2) c.Toro("acero_oscuro", new Vector3(0f, s * 0.2f, 0f), 0.3f, 0.022f, default, 14, 5);
                    }
                }
                int n = Mathf.RoundToInt(L / 0.66f);
                for (int i = 0; i < n; i++) Barril(new Vector3((i + 0.5f) * L / n - L * 0.5f, 0.45f, r.Azar(-0.06f, 0.06f)), default, i % 2 == 0 ? "pintura_roja" : "oxido");
                for (int i = 0; i < n - 2; i += 2) Barril(new Vector3((i + 1f) * L / n - L * 0.5f, 1.35f, 0f), default, "pintura_verde");
                Barril(new Vector3(L * 0.2f, 0.3f, 0.75f), new Vector3(0f, 18f, 90f), "oxido");
            }
            else if (tipo == "palets")
            {
                void Palet(Vector3 p, Vector3 giro)
                {
                    using (c.Grupo(p, giro))
                    {
                        for (int i = 0; i < 4; i++) c.Caja("madera", new Vector3(0f, -0.39f + i * 0.26f, 0.06f), new Vector3(1.2f, 0.11f, 0.025f), 0.006f);
                        for (int i = -1; i <= 1; i++) c.Caja("madera_oscura", new Vector3(i * 0.54f, 0f, 0f), new Vector3(0.1f, 0.91f, 0.1f), 0.012f);
                        using (c.Detalle()) for (int i = -1; i <= 1; i++) c.Caja("madera", new Vector3(0f, i * 0.4f, -0.06f), new Vector3(1.2f, 0.11f, 0.025f), 0.006f);
                    }
                }
                int n = Mathf.RoundToInt(L / 1.2f);
                for (int i = 0; i < n; i++)
                {
                    float x = (i + 0.5f) * 1.2f - n * 0.6f;
                    Palet(new Vector3(x, 0.455f, 0f), new Vector3(0f, r.Azar(-6f, 6f), 0f));
                    if (i < n - 1) Palet(new Vector3(x + 0.6f, 1.36f, -0.02f), new Vector3(0f, r.Azar(-6f, 6f), r.Azar(-5f, 5f)));
                }
                for (int i = -1; i <= 1; i += 2) c.Bolsa("lona", new Vector3(i * L * 0.25f, 0.13f, 0.28f), new Vector3(0.8f, 0.26f, 0.4f));
            }
            else if (tipo == "troncos")
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * L * 0.4f;
                    for (int s = -1; s <= 1; s += 2) c.Tubo("madera_oscura", new[] { new Vector3(x, 0f, s * D * 0.5f), new Vector3(x, H, -s * D * 0.28f) }, 0.09f, 8, 0.03f);
                }
                c.Cilindro("corteza", new Vector3(0f, H * 0.55f, 0f), 0.2f, L, new Vector3(0f, 0f, 90f), 12);
                c.Cilindro("corteza", new Vector3(0.1f, 0.18f, D * 0.36f), 0.18f, L * 0.85f, new Vector3(0f, 3f, 90f), 12);
                using (c.Detalle())
                    for (int i = -1; i <= 1; i += 2) c.Cilindro("madera", new Vector3(i * (L * 0.5f + 0.01f), H * 0.55f, 0f), 0.15f, 0.03f, new Vector3(0f, 0f, 90f), 12);
            }
            else if (tipo == "escombro")
            {
                c.Roca("piedra_oscura", new Vector3(0f, H * 0.12f, 0f), new Vector3(L * 0.5f, H * 0.5f, D * 0.5f), 1, 0.3f, default, 0.35f, 2);
                for (int i = 0; i < 6; i++)
                    c.Caja(i % 2 == 0 ? "hormigon" : "ladrillo", new Vector3((i - 2.5f) * L * 0.14f, H * r.Azar(0.38f, 0.55f), r.Azar(-0.3f, 0.3f)), new Vector3(r.Azar(0.5f, 0.9f), r.Azar(0.14f, 0.3f), r.Azar(0.4f, 0.7f)), 0.04f, new Vector3(r.Azar(-25f, 25f), r.Azar(0f, 180f), r.Azar(-35f, 35f)));
                for (int i = 0; i < 5; i++)
                {
                    float x = (i - 2) * L * 0.17f;
                    c.Tubo("oxido", new[] { new Vector3(x, H * 0.25f, 0f), new Vector3(x + r.Azar(-0.3f, 0.3f), H * 0.75f, r.Azar(-0.2f, 0.2f)), new Vector3(x + r.Azar(-0.6f, 0.6f), H * r.Azar(0.85f, 1.15f), r.Azar(-0.4f, 0.4f)) }, 0.025f, 5);
                }
            }
            else   // alambre de concertina sobre caballetes
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = (i / 3f - 0.5f) * L;
                    for (int s = -1; s <= 1; s += 2) c.Tubo("madera", new[] { new Vector3(x, 0f, s * D * 0.45f), new Vector3(x, H, -s * D * 0.3f) }, 0.045f, 6);
                }
                int vueltas = Mathf.RoundToInt(L / 0.35f), pasos = vueltas * 10;
                var p = new Vector3[pasos + 1];
                for (int i = 0; i <= pasos; i++)
                {
                    float g = i * Mathf.PI * 2f / 10f;
                    p[i] = new Vector3((i / (float)pasos - 0.5f) * L + Mathf.Sin(g) * 0.1f, H * 0.42f + Mathf.Cos(g) * H * 0.4f, Mathf.Sin(g) * D * 0.42f);
                }
                c.Tubo("acero", p, 0.014f, 3);
                c.Tubo("acero_oscuro", new[] { new Vector3(-L * 0.5f, H * 0.62f, 0f), new Vector3(L * 0.5f, H * 0.62f, 0f) }, 0.03f, 6);
            }
            c.ColisionCaja(new Vector3(0f, H * 0.45f, 0f), new Vector3(L, H * 0.9f, D * 0.7f));
        }
    }
}
