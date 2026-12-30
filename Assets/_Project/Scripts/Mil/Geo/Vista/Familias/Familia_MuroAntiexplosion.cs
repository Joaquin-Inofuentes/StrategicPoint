using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Protección antiexplosión. E: tipo (t|tfila|tele|concertina|gavion|gavion2|inclinado|escudo|alero|jaula|arco)
    [FamiliaMil("muro_antiexplosion", "fortificacion")]
    public sealed class Familia_MuroAntiexplosion : IFamiliaGeo
    {
        const string M = "acero_oscuro", H = "hormigon", O = "hormigon_oscuro";
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Muro T prefabricado: perfil en (z, y), ancho sobre X.
        static void Te(ConstructorGeo c, Vector3 pos, float ancho, float alto, float giro = 0f)
        {
            float b = alto * 0.2f;
            using (c.Grupo(pos, V(0f, giro, 0f)))
            {
                c.Extrusion(H, Vector3.zero, new[] { new Vector2(-b - 0.15f, 0f), new Vector2(b + 0.15f, 0f), new Vector2(b + 0.15f, 0.22f), new Vector2(0.17f, 0.55f), new Vector2(0.12f, alto), new Vector2(-0.12f, alto), new Vector2(-0.17f, 0.55f), new Vector2(-b - 0.15f, 0.22f) }, ancho, V(0f, 90f, 0f), 0.025f);
                using (c.Detalle())
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Toro(M, V(s * ancho * 0.25f, alto, 0f), 0.09f, 0.022f, V(90f, 0f, 0f), 8, 4);
                        c.Cilindro(O, V(s * ancho * 0.25f, alto * 0.62f, 0.135f), 0.07f, 0.05f, V(90f, 0f, 0f), 8);
                    }
                }
            }
        }

        static void Concertina(ConstructorGeo c, float largo, float y, float radio, int vueltas, int lod)
        {
            if (lod > 0) { for (int i = 0; i <= 6; i++) c.Toro(M, V(-largo * 0.5f + largo * i / 6f, y, 0f), radio, 0.015f, V(0f, 0f, 90f), 10, 3); return; }
            var p = new Vector3[vueltas * 8 + 1];
            for (int i = 0; i < p.Length; i++)
            {
                float a = i * Mathf.PI / 4f;
                p[i] = V(-largo * 0.5f + largo * i / (p.Length - 1) + Mathf.Sin(a) * 0.06f, y + Mathf.Cos(a) * radio, Mathf.Sin(a) * radio);
            }
            c.Tubo(M, p, 0.015f, 3);
        }

        // Celda de gavión: saco de geotextil con alambre y relleno de tierra.
        static void Celda(ConstructorGeo c, Vector3 pos, float l, float h)
        {
            c.Caja("arena", pos + V(0f, h * 0.5f, 0f), V(l * 0.94f, h, l * 0.94f), 0.09f);
            using (c.Detalle())
            {
                for (int i = -1; i <= 1; i += 1)
                    for (int s = -1; s <= 1; s += 2) c.Tubo(M, new[] { pos + V(i * l * 0.45f, 0f, s * l * 0.48f), pos + V(i * l * 0.45f, h + 0.03f, s * l * 0.48f) }, 0.015f, 3);
                for (int s = -1; s <= 1; s += 2) c.Tubo(M, new[] { pos + V(-l * 0.47f, h - 0.04f, s * l * 0.48f), pos + V(l * 0.47f, h - 0.04f, s * l * 0.48f) }, 0.015f, 3);
                c.Esfera("tierra", pos + V(0f, h, 0f), V(l * 0.38f, 0.13f, l * 0.38f), default, 8);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "t");
            float ancho = f.F("panel", 1.5f), alto = f.F("h", 3.6f);
            int n = f.I("n", 3);
            var azar = c.Azar(1);
            switch (tipo)
            {
                case "t":
                    Te(c, Vector3.zero, ancho, alto);
                    break;
                case "tfila":
                    for (int i = 0; i < n; i++) Te(c, V((i - (n - 1) * 0.5f) * (ancho + 0.04f), 0f, 0f), ancho, alto);
                    break;
                case "tele":
                    for (int i = 0; i < 2; i++)
                    {
                        Te(c, V(1.1f + i * (ancho + 0.04f), 0f, 0f), ancho, alto);
                        Te(c, V(0f, 0f, -1.1f - i * (ancho + 0.04f)), ancho, alto, 90f);
                    }
                    c.Caja(O, V(0f, (alto + 0.3f) * 0.5f, 0f), V(0.7f, alto + 0.3f, 0.7f), 0.08f);
                    c.ColisionCaja(V(1.9f, alto * 0.5f, 0f), V(3.1f, alto, 0.5f));
                    c.ColisionCaja(V(0f, alto * 0.5f, -1.9f), V(0.5f, alto, 3.1f));
                    break;
                case "concertina":
                    for (int i = 0; i < n; i++) Te(c, V((i - (n - 1) * 0.5f) * (ancho + 0.04f), 0f, 0f), ancho, alto);
                    {
                        float t = n * (ancho + 0.04f);
                        for (int i = 0; i <= n; i++) c.Tubo(M, new[] { V(-t * 0.5f + i * t / n, alto - 0.3f, 0f), V(-t * 0.5f + i * t / n, alto + 0.45f, 0f) }, 0.035f, 6);
                        Concertina(c, t, alto + 0.33f, 0.33f, n * 5, lod);
                    }
                    break;
                case "gavion":
                    for (int i = 0; i < n; i++) Celda(c, V((i - (n - 1) * 0.5f) * 1.06f, 0f, 0f), 1.06f, alto);
                    break;
                case "gavion2":
                    for (int i = 0; i < n; i++)
                        for (int k = 0; k < 2; k++) Celda(c, V((i - (n - 1) * 0.5f) * 1.06f, 0f, (k - 0.5f) * 1.06f), 1.06f, alto);
                    for (int i = 0; i < n - 1; i++) Celda(c, V((i - (n - 2) * 0.5f) * 1.06f, alto - 0.02f, 0f), 1.06f, alto);
                    break;
                case "inclinado":
                    for (int i = 0; i < n; i++)
                    {
                        float x = (i - (n - 1) * 0.5f) * 1.5f;
                        c.Caja("pintura_verde", V(x, alto * 0.47f, 0f), V(1.45f, alto, 0.12f), 0.03f, V(-22f, 0f, 0f));
                        float zt = -Mathf.Sin(22f * Mathf.Deg2Rad) * alto * 0.35f;
                        c.Tubo(M, new[] { V(x, alto * 0.82f, zt), V(x, 0.05f, -alto * 0.62f) }, 0.07f, 8);
                        c.Caja(M, V(x, 0.05f, -alto * 0.25f), V(0.16f, 0.1f, alto * 0.85f), 0.02f);
                        using (c.Detalle())
                            for (int k = -1; k <= 1; k++) c.Caja(M, V(x, alto * 0.47f + k * alto * 0.3f * 0.93f, -k * alto * 0.3f * 0.37f + 0.075f), V(1.3f, 0.1f, 0.05f), 0.01f, V(-22f, 0f, 0f));
                    }
                    break;
                case "escudo":
                    c.Extrusion("pintura_verde", Vector3.zero, new[] { new Vector2(-1.1f, 0.35f), new Vector2(1.1f, 0.35f), new Vector2(1.1f, 1.45f), new Vector2(0.8f, 2.05f), new Vector2(-0.8f, 2.05f), new Vector2(-1.1f, 1.45f) }, 0.12f);
                    c.Caja(M, V(0f, 1.62f, 0.07f), V(0.95f, 0.36f, 0.05f), 0.01f);
                    c.Caja("vidrio", V(0f, 1.62f, 0.095f), V(0.82f, 0.25f, 0.03f), 0.005f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(M, V(s * 0.85f, 0.3f, -0.2f), V(0.14f, 0.14f, 1.3f), 0.02f);
                        c.Tubo(M, new[] { V(s * 0.85f, 0.3f, -0.75f), V(s * 0.85f, 1.3f, -0.04f) }, 0.04f, 6);
                        for (int k = -1; k <= 1; k += 2)
                        {
                            c.Toro("goma", V(s * 0.97f, 0.22f, -0.2f + k * 0.55f), 0.15f, 0.07f, V(0f, 0f, 90f), 12, 6);
                            c.Cilindro(M, V(s * 0.93f, 0.22f, -0.2f + k * 0.55f), 0.1f, 0.14f, V(0f, 0f, 90f), 8);
                        }
                    }
                    break;
                case "alero":
                    for (int i = 0; i < n; i++)
                    {
                        float x = (i - (n - 1) * 0.5f) * (ancho + 0.05f);
                        c.Extrusion(H, V(x, 0f, 0f), new[] { new Vector2(-0.8f, 0f), new Vector2(0.55f, 0f), new Vector2(0.55f, 0.25f), new Vector2(0.15f, 0.55f), new Vector2(0.15f, alto * 0.72f), new Vector2(1.25f, alto - 0.18f), new Vector2(1.15f, alto), new Vector2(-0.18f, alto * 0.76f), new Vector2(-0.18f, 0.55f), new Vector2(-0.8f, 0.25f) }, ancho, V(0f, -90f, 0f));
                        using (c.Detalle())
                            for (int s = -1; s <= 1; s += 2) c.Cilindro(O, V(x + s * ancho * 0.25f, alto * 0.5f, 0.19f), 0.08f, 0.06f, V(90f, 0f, 0f), 8);
                    }
                    break;
                case "jaula":
                    {
                        float t = n * 1.6f;
                        for (int i = 0; i <= n; i++)
                        {
                            float x = -t * 0.5f + i * 1.6f;
                            c.Caja(M, V(x, alto * 0.5f, 0f), V(0.12f, alto, 0.12f), 0.02f);
                            c.Caja(M, V(x, alto * 0.5f, 0.45f), V(0.08f, alto, 0.08f), 0.015f);
                            c.Caja(H, V(x, 0.12f, 0.15f), V(0.45f, 0.24f, 1.1f), 0.06f);
                            for (int k = 0; k < 2; k++) c.Tubo(M, new[] { V(x, 0.5f + k * (alto - 0.7f), 0f), V(x, 0.5f + k * (alto - 0.7f), 0.45f) }, 0.03f, 5);
                        }
                        c.Caja("oxido", V(0f, alto * 0.5f + 0.15f, -0.02f), V(t, alto - 0.3f, 0.07f), 0.015f);
                        for (int i = 0; i < 12; i++) c.Caja(M, V(0f, 0.4f + i * (alto - 0.45f) / 11f, 0.45f), V(t + 0.1f, 0.05f, 0.03f), 0.005f);
                    }
                    break;
                default:   // arco de paneles: posición semicircular de muros T
                    {
                        float radio = 2.8f, paso = Mathf.Rad2Deg * (ancho + 0.08f) / radio;
                        for (int i = 0; i < n; i++)
                        {
                            float a = (i - (n - 1) * 0.5f) * paso;
                            var p = V(Mathf.Sin(a * Mathf.Deg2Rad) * radio, 0f, Mathf.Cos(a * Mathf.Deg2Rad) * radio - radio * 0.5f);
                            Te(c, p, ancho, alto, a);
                            if (i == 0 || i == n / 2 || i == n - 1) c.ColisionCaja(p + V(0f, alto * 0.5f, 0f), V(ancho, alto, 0.4f), V(0f, a, 0f));
                        }
                    }
                    break;
            }
        }
    }
}
