using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Fardos y parvas. E: tipo (fardo|piramide|muro|rollo|rollos|parva|domo|gavillas|cobertizo|fila|parado)
    [FamiliaMil("fardo_heno", "rural")]
    public sealed class Familia_FardoHeno : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "fardo");
            const string heno = "hoja_seca", paja = "arena", hilo = "madera_oscura";
            var r = c.Azar(1);

            void Fardo(Vector3 p, float giro, bool ataduras = true)
            {
                using (c.Grupo(p, new Vector3(0f, giro, 0f)))
                {
                    c.Caja(heno, new Vector3(0f, 0.24f, 0f), new Vector3(1.05f, 0.47f, 0.52f), 0.07f);
                    if (ataduras)
                        using (c.Detalle())
                            foreach (float x in new[] { -0.27f, 0.27f }) c.Caja(hilo, new Vector3(x, 0.24f, 0f), new Vector3(0.035f, 0.49f, 0.54f), 0.005f);
                }
            }
            // Rollo acostado: eje Z, apoyado en p.
            void Rollo(Vector3 p, float rad, float ancho)
            {
                var m = p + Vector3.up * rad;
                c.Cilindro(heno, m, rad, ancho, new Vector3(90f, 0f, 0f), 16, rad * 0.12f);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                    {
                        foreach (float k in new[] { 0.35f, 0.66f }) c.Toro(paja, m + new Vector3(0f, 0f, s * ancho * 0.5f), rad * k, 0.022f, new Vector3(90f, 0f, 0f), 12, 4);
                        c.Toro(hilo, m + new Vector3(0f, 0f, s * ancho * 0.22f), rad, 0.015f, new Vector3(90f, 0f, 0f), 16, 4);
                    }
            }
            void Mechon(Vector3 p, float giro, float largo)
            {
                using (c.Detalle()) c.Hoja(paja, p, largo, 0.09f, 0.12f, new Vector3(r.Azar(-35f, -5f), giro, 0f), 3);
            }

            switch (tipo)
            {
                case "fardo":
                    Fardo(Vector3.zero, 0f);
                    for (int i = 0; i < 14; i++) Mechon(new Vector3(r.Azar(-0.55f, 0.55f), 0.03f, r.Azar(-0.3f, 0.3f)), r.Azar(0f, 360f), r.Azar(0.18f, 0.35f));
                    break;
                case "piramide":
                    for (int h = 0; h < 3; h++)
                        for (int i = 0; i < 3 - h; i++) Fardo(new Vector3((i - (2 - h) * 0.5f) * 1.08f, h * 0.46f, 0f), r.Azar(-4f, 4f));
                    break;
                case "muro":
                    for (int h = 0; h < 4; h++)
                    {
                        if (h % 2 == 0) for (int i = 0; i < 2; i++) for (int k = -1; k <= 1; k += 2) Fardo(new Vector3((i - 0.5f) * 1.07f, h * 0.46f, k * 0.265f), r.Azar(-2f, 2f), k > 0);
                        else for (int i = 0; i < 4; i++) Fardo(new Vector3((i - 1.5f) * 0.535f, h * 0.46f, 0f), 90f + r.Azar(-2f, 2f), i % 2 == 0);
                    }
                    break;
                case "rollo":
                    Rollo(Vector3.zero, 0.75f, 1.2f);
                    for (int i = 0; i < 10; i++) Mechon(new Vector3(r.Azar(-0.6f, 0.6f), 0.02f, r.Azar(-0.6f, 0.6f)), r.Azar(0f, 360f), r.Azar(0.2f, 0.4f));
                    break;
                case "rollos":
                    for (int i = -1; i <= 1; i++) Rollo(new Vector3(i * 1.22f, 0f, 0f), 0.6f, 1.2f);
                    foreach (float x in new[] { -0.61f, 0.61f }) Rollo(new Vector3(x, 1.04f, 0f), 0.6f, 1.2f);
                    break;
                case "parado":
                    foreach (var p in new[] { new Vector3(-0.65f, 0f, -0.2f), new Vector3(0.65f, 0f, -0.2f), new Vector3(0f, 0f, 0.85f) })
                    {
                        c.Cilindro(heno, p + Vector3.up * 0.55f, 0.62f, 1.1f, default, 16, 0.1f);
                        using (c.Detalle())
                        {
                            foreach (float k in new[] { 0.2f, 0.42f }) c.Toro(paja, p + Vector3.up * 1.1f, k, 0.022f, default, 12, 4);
                            c.Toro(hilo, p + Vector3.up * 0.75f, 0.62f, 0.015f, default, 16, 4);
                        }
                    }
                    break;
                case "fila":
                    for (int i = 0; i < 4; i++) Rollo(new Vector3(r.Azar(-0.08f, 0.08f), 0f, (i - 1.5f) * 1.45f), 0.65f, 1.2f);
                    break;
                case "parva":
                    {
                        float R = f.Ancho * 0.5f, H = f.Alto - 0.5f;
                        c.Revolucion(heno, Vector3.zero, new[] { new Vector2(R * 0.82f, 0f), new Vector2(R, H * 0.22f), new Vector2(R * 0.86f, H * 0.45f), new Vector2(R * 0.5f, H * 0.72f), new Vector2(R * 0.16f, H * 0.95f), new Vector2(0f, H) }, default, 16);
                        c.Cilindro(hilo, new Vector3(0f, H + 0.2f, 0f), 0.06f, 0.6f, default, 6);
                        for (int i = 0; i < 44; i++)
                        {
                            float a = i * 137.5f, k = (i % 4) / 4f;
                            float y = H * (0.2f + k * 0.65f), rr = k < 0.3f ? R * 0.9f : k < 0.55f ? R * 0.72f : R * 0.38f;
                            Mechon(G.Eje(Vector3.up, a) * Vector3.forward * rr + Vector3.up * y, a, 0.45f);
                        }
                        c.ColisionCapsula(new Vector3(0f, H * 0.5f, 0f), R * 0.8f, H + 0.4f);
                    }
                    break;
                case "domo":
                    {
                        // Almiar alargado, redondeado, cubierto con lona atada.
                        float L = f.Ancho, W = f.Fondo * 0.5f, H = f.Alto;
                        Vector2[] P(float k, float alt) => new[] { new Vector2(-W * k, 0f), new Vector2(W * k, 0f), new Vector2(W * 1.05f * k, H * 0.45f * alt), new Vector2(W * 0.55f * k, H * 0.9f * alt), new Vector2(0f, H * alt), new Vector2(-W * 0.55f * k, H * 0.9f * alt), new Vector2(-W * 1.05f * k, H * 0.45f * alt) };
                        float[] xs = { -0.5f, -0.4f, -0.15f, 0.15f, 0.4f, 0.5f }, ks = { 0.6f, 0.92f, 1f, 1f, 0.92f, 0.6f };
                        var an = new Vector3[xs.Length][];
                        for (int i = 0; i < xs.Length; i++)
                        {
                            var p = P(ks[i], ks[i] * ks[i] * 0.35f + 0.65f);
                            an[i] = new Vector3[p.Length];
                            for (int j = 0; j < p.Length; j++) an[i][j] = new Vector3(xs[i] * L, p[j].y, -p[j].x);
                        }
                        c.Loft(heno, an);
                        using (c.Detalle())
                            foreach (float x in new[] { -0.25f, 0f, 0.25f })
                            {
                                var p = P(1.015f, 1.015f);
                                c.Tubo(hilo, new[] { new Vector3(x * L, 0f, p[1].x), new Vector3(x * L, p[2].y, p[2].x), new Vector3(x * L, p[3].y, p[3].x), new Vector3(x * L, p[4].y, 0f), new Vector3(x * L, p[5].y, p[5].x), new Vector3(x * L, p[6].y, p[6].x), new Vector3(x * L, 0f, p[0].x) }, 0.03f, 5);
                            }
                        for (int i = 0; i < 24; i++) Mechon(new Vector3(r.Azar(-0.45f, 0.45f) * L, r.Azar(0.05f, 0.4f), (i % 2 == 0 ? 1f : -1f) * W * 0.95f), i % 2 == 0 ? 0f : 180f, 0.4f);
                    }
                    break;
                case "gavillas":
                    // Haces de tallos atados a la cintura: pie abierto, cintura fina y penacho de espigas.
                    foreach (var p in new[] { new Vector3(-0.8f, 0f, 0f), new Vector3(0.05f, 0f, 0.3f), new Vector3(0.85f, 0f, -0.2f) })
                    {
                        var cuello = p + Vector3.up * 0.72f;
                        c.Tronco(heno, p + Vector3.up * 0.36f, 0.24f, 0.1f, 0.72f, default, 10);
                        for (int i = 0; i < 16; i++)
                        {
                            var d = G.Eje(Vector3.up, i * 22.5f + r.Azar(-6f, 6f)) * Vector3.forward;
                            float abre = i % 2 == 0 ? r.Azar(0.26f, 0.34f) : r.Azar(0.08f, 0.18f);
                            var punta = cuello + d * abre + Vector3.up * (i % 2 == 0 ? r.Azar(0.34f, 0.46f) : r.Azar(0.5f, 0.62f));
                            c.Tubo(heno, new[] { p + d * 0.29f, cuello + d * 0.08f, punta }, 0.018f, 4, 0.009f);
                            var eje = punta - cuello;
                            c.Tubo(paja, new[] { punta - eje * 0.04f, punta + eje * 0.14f, punta + eje * 0.3f }, 0.03f, 5, 0.008f);
                        }
                        using (c.Detalle()) c.Toro(hilo, cuello, 0.11f, 0.03f, default, 12, 5);
                    }
                    break;
                case "cobertizo":
                    {
                        float a = f.Ancho * 0.5f - 0.2f, b = f.Fondo * 0.5f - 0.2f, H = f.Alto - 0.55f;
                        foreach (int sx in new[] { -1, 1 })
                            foreach (int sz in new[] { -1, 1 })
                                c.Caja("madera", new Vector3(sx * a, H * 0.5f, sz * b), new Vector3(0.14f, H, 0.14f), 0.02f);
                        foreach (int sz in new[] { -1, 1 }) c.Caja("madera", new Vector3(0f, H, sz * b), new Vector3(a * 2f + 0.3f, 0.12f, 0.12f), 0.02f);
                        foreach (int s in new[] { -1, 1 })
                            c.Caja("oxido", new Vector3(0f, H + 0.3f, s * b * 0.55f), new Vector3(a * 2f + 0.5f, 0.06f, b * 1.3f), 0.012f, new Vector3(s * 22f, 0f, 0f));
                        for (int h = 0; h < 3; h++)
                            for (int i = 0; i < (h == 2 ? 2 : 3); i++) Fardo(new Vector3((i - (h == 2 ? 0.8f : 1f)) * 1.08f, h * 0.46f, -0.15f), r.Azar(-4f, 4f), h > 0);
                    }
                    break;
            }
        }
    }
}
