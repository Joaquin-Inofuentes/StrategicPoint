using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Base de captura de bandera. E: tipo (escalonado|hexagonal|sacos|arco|columna|rampa|obelisco|tripode|braseros|fortin)
    [FamiliaMil("pedestal_bandera", "modo")]
    public sealed class Familia_PedestalBandera : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string bas = c.Mat("m1", "hormigon"), tela = c.Mat("m2", "pintura_roja"), mas = "acero_oscuro", det = "acero_oscuro";
            float yb = 0f;
            switch (f.S("tipo", "escalonado"))
            {
                case "escalonado":
                {
                    for (int i = 0; i < 3; i++) c.Cilindro(bas, new Vector3(0, 0.15f + i * 0.3f, 0), w * (0.5f - i * 0.12f), 0.3f, default, 24, 0.05f);
                    c.Toro("luz_ambar", new Vector3(0, 0.91f, 0), w * 0.2f, 0.04f, default, 24, 6);
                    yb = 0.9f; break;
                }
                case "hexagonal":
                {
                    c.Cilindro(bas, new Vector3(0, 0.2f, 0), w * 0.5f, 0.4f, default, 6, 0.08f);
                    for (int i = 0; i < 6; i++)
                    {
                        var p = G.Eje(Vector3.up, i * 60) * new Vector3(0, 0, w * 0.4f);
                        c.Cilindro(det, p + Vector3.up * 0.9f, 0.09f, 1.1f, default, 8);
                        c.Esfera("luz_ambar", p + Vector3.up * 1.5f, Vector3.one * 0.14f, default, 8);
                        if (i != 0) c.Tubo(det, new[] { p + Vector3.up * 1.2f, G.Eje(Vector3.up, (i + 1) * 60) * new Vector3(0, 1.2f, w * 0.4f) }, 0.03f, 5);
                    }
                    c.Cilindro(det, new Vector3(0, 0.55f, 0), w * 0.1f, 0.35f, default, 6);
                    yb = 0.7f; break;
                }
                case "sacos":
                {
                    c.Cilindro(bas, new Vector3(0, 0.12f, 0), w * 0.3f, 0.24f, default, 16);
                    for (int k = 0; k < 3; k++)
                        for (int i = 0; i < 12; i++)
                        {
                            if (i == 0 || (k == 2 && i % 2 == 0)) continue;
                            float a = i * 30 + k * 8;
                            c.Bolsa("arena", G.Eje(Vector3.up, a) * new Vector3(0, 0.16f + k * 0.28f, w * 0.4f), new Vector3(w * 0.22f, 0.34f, w * 0.14f), new Vector3(0, a, 0));
                        }
                    c.ColisionCaja(new Vector3(0, 0.45f, -w * 0.4f), new Vector3(w * 0.7f, 0.9f, w * 0.16f));
                    c.ColisionCaja(new Vector3(-w * 0.4f, 0.45f, 0), new Vector3(w * 0.16f, 0.9f, w * 0.6f));
                    c.ColisionCaja(new Vector3(w * 0.4f, 0.45f, 0), new Vector3(w * 0.16f, 0.9f, w * 0.6f));
                    yb = 0.24f; break;
                }
                case "arco":
                {
                    c.Caja(bas, new Vector3(0, 0.15f, 0), new Vector3(w, 0.3f, d), 0.06f);
                    for (int s = -1; s <= 1; s += 2) c.Caja(bas, new Vector3(s * w * 0.4f, 0.3f + h * 0.2f, 0), new Vector3(w * 0.14f, h * 0.4f, d * 0.5f), 0.06f);
                    c.Arco(bas, new Vector3(0, h * 0.4f + 0.28f, 0), w * 0.66f, h * 0.22f, w * 0.12f, d * 0.45f, default, 14);
                    c.Cilindro(det, new Vector3(0, 0.5f, 0), w * 0.09f, 0.45f, default, 8);
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * w * 0.4f, h * 0.3f, 0), new Vector3(w * 0.14f, h * 0.6f, d * 0.5f));
                    c.ColisionCaja(new Vector3(0, 0.15f, 0), new Vector3(w, 0.3f, d));
                    yb = 0.7f; break;
                }
                case "columna":
                {
                    c.Caja(bas, new Vector3(0, 0.15f, 0), new Vector3(w, 0.3f, w), 0.05f);
                    c.Revolucion(bas, new Vector3(0, 0.3f, 0), new[] { new Vector2(w * 0.38f, 0), new Vector2(w * 0.24f, 0.25f), new Vector2(w * 0.2f, h * 0.3f), new Vector2(w * 0.36f, h * 0.36f), new Vector2(w * 0.36f, h * 0.4f), new Vector2(0.01f, h * 0.4f) }, default, 20);
                    c.Toro(tela, new Vector3(0, h * 0.25f, 0), w * 0.215f, 0.07f, default, 20, 6);
                    yb = 0.3f + h * 0.4f; break;
                }
                case "rampa":
                {
                    c.Caja(bas, new Vector3(0, 0.45f, -d * 0.18f), new Vector3(w, 0.9f, d * 0.64f), 0.08f);
                    c.Extrusion(bas, new Vector3(0, 0, d * 0.14f), new[] { new Vector2(0, 0), new Vector2(d * 0.36f, 0), new Vector2(0, 0.9f) }, w * 0.45f, new Vector3(0, -90, 0));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja("pintura_amarilla", new Vector3(s * w * 0.47f, 1.1f, -d * 0.18f), new Vector3(w * 0.06f, 0.45f, d * 0.6f), 0.05f);
                        c.Caja(det, new Vector3(s * w * 0.3f, 1.05f, -d * 0.47f), new Vector3(w * 0.28f, 0.35f, d * 0.05f), 0.03f);
                    }
                    yb = 0.9f; break;
                }
                case "obelisco":
                {
                    c.Caja(bas, new Vector3(0, 0.2f, 0), new Vector3(w, 0.4f, d), 0.08f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float x = s * w * 0.34f;
                        c.Tronco(bas, new Vector3(x, 0.4f + h * 0.28f, 0), w * 0.14f, w * 0.08f, h * 0.56f, new Vector3(0, 45, 0), 4);
                        c.Tronco("luz_cian", new Vector3(x, 0.4f + h * 0.59f, 0), w * 0.08f, 0.01f, h * 0.07f, new Vector3(0, 45, 0), 4);
                    }
                    c.Cilindro(det, new Vector3(0, 0.5f, 0), w * 0.11f, 0.25f, default, 8);
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i < 2; i++) c.Toro("luz_cian", new Vector3(s * w * 0.34f, 0.4f + h * (0.16f + i * 0.2f), 0), w * (0.12f - i * 0.022f), 0.04f, default, 12, 6);
                    yb = 0.6f; break;
                }
                case "tripode":
                {
                    for (int i = 0; i < 3; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 120);
                        c.Cilindro(bas, q * new Vector3(0, 0.1f, w * 0.42f), w * 0.09f, 0.2f, default, 10);
                        c.Tubo(det, new[] { q * new Vector3(0, 0.12f, w * 0.42f), new Vector3(0, h * 0.34f, 0) }, 0.1f, 8);
                        c.Tubo(det, new[] { q * new Vector3(0, h * 0.17f, w * 0.22f), G.Eje(Vector3.up, (i + 1) * 120) * new Vector3(0, h * 0.17f, w * 0.22f) }, 0.04f, 6);
                    }
                    c.Cilindro(det, new Vector3(0, h * 0.34f, 0), 0.2f, 0.4f, default, 10);
                    yb = h * 0.34f; break;
                }
                case "braseros":
                {
                    c.Cilindro(bas, new Vector3(0, 0.15f, 0), w * 0.5f, 0.3f, default, 8, 0.06f);
                    c.Caja(bas, new Vector3(0, 0.55f, 0), new Vector3(w * 0.3f, 0.55f, w * 0.3f), 0.08f);
                    for (int i = 0; i < 4; i++)
                    {
                        var p = G.Eje(Vector3.up, 45 + i * 90) * new Vector3(0, 0, w * 0.4f);
                        c.Revolucion(det, p + Vector3.up * 0.3f, new[] { new Vector2(0.2f, 0), new Vector2(0.07f, 0.12f), new Vector2(0.07f, 0.9f), new Vector2(0.3f, 1.2f), new Vector2(0.24f, 1.2f), new Vector2(0.01f, 1.1f) }, default, 10);
                        c.Tronco("luz_ambar", p + Vector3.up * 1.65f, 0.17f, 0.01f, 0.5f, default, 7);
                    }
                    yb = 0.8f; break;
                }
                default: // fortin: muros en U
                {
                    c.Caja(bas, new Vector3(0, 0.1f, 0), new Vector3(w, 0.2f, d), 0.04f);
                    c.Caja(bas, new Vector3(0, h * 0.18f, -d * 0.43f), new Vector3(w, h * 0.36f, d * 0.14f), 0.06f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(bas, new Vector3(s * w * 0.44f, h * 0.13f, -d * 0.05f), new Vector3(w * 0.12f, h * 0.26f, d * 0.65f), 0.06f);
                        c.ColisionCaja(new Vector3(s * w * 0.44f, h * 0.13f, -d * 0.05f), new Vector3(w * 0.12f, h * 0.26f, d * 0.65f));
                    }
                    for (int i = -2; i <= 2; i++) c.Caja(bas, new Vector3(i * w * 0.22f, h * 0.4f, -d * 0.43f), new Vector3(w * 0.12f, h * 0.09f, d * 0.14f), 0.04f);
                    c.ColisionCaja(new Vector3(0, h * 0.2f, -d * 0.43f), new Vector3(w, h * 0.4f, d * 0.14f));
                    c.Cilindro(det, new Vector3(0, 0.4f, 0), w * 0.1f, 0.45f, default, 8);
                    yb = 0.6f; break;
                }
            }
            // mastil y bandera ondeante
            c.Tubo(mas, new[] { new Vector3(0, yb - 0.08f, 0), new Vector3(0, h, 0) }, 0.07f, 8, 0.05f);
            c.Esfera(mas, new Vector3(0, h, 0), Vector3.one * 0.11f, default, 8);
            float largo = Mathf.Min(w * 0.55f, h * 0.36f), alt = largo * 0.62f;
            var g = new Vector3[9, 3];
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 3; j++)
                {
                    float t = i / 8f;
                    g[i, j] = new Vector3(0.04f + t * largo, h - 0.12f - alt + j * alt * 0.5f - t * t * alt * 0.2f, Mathf.Sin(t * 7f) * t * 0.16f);
                }
            c.Lamina(tela, g);
            if (c.Colisiones.Count == 0) c.ColisionCaja(new Vector3(0, yb * 0.5f, 0), new Vector3(w * 0.7f, Mathf.Max(0.3f, yb), w * 0.7f));
        }
    }
}
