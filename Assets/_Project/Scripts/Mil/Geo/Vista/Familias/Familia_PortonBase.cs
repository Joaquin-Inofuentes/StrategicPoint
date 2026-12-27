using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Accesos de base. E: tipo (levadizo|garita|corredizo|batiente|portico|peaje|bolardos|chapa|torniquete|troncos|frisia)
    [FamiliaMil("porton_base", "fortificacion")]
    public sealed class Familia_PortonBase : IFamiliaGeo
    {
        const string M = "acero_oscuro", H = "hormigon";
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Pluma levadiza: pivote en x, brazo hacia +X, franjas rojas y blancas.
        static void Pluma(ConstructorGeo c, float x, float largo, float angulo)
        {
            c.Caja(M, V(x, 0.55f, 0f), V(0.38f, 1.1f, 0.4f), 0.04f);
            using (c.Grupo(V(x, 1.05f, 0.25f), V(0f, 0f, angulo)))
            {
                for (int i = 0; i < 6; i++) c.Caja(i % 2 == 0 ? "pintura_roja" : "pintura_blanca", V(largo * (i + 0.5f) / 6f, 0f, 0f), V(largo / 6f, 0.13f, 0.09f), 0.012f);
                c.Caja(M, V(-0.45f, 0f, 0f), V(0.55f, 0.3f, 0.2f), 0.04f);
                c.Caja(M, V(-0.1f, 0f, 0f), V(0.35f, 0.1f, 0.08f), 0.01f);
                c.Cilindro(M, Vector3.zero, 0.14f, 0.2f, V(90f, 0f, 0f), 12);
            }
        }

        // Hoja enrejada entre x = 0 y x = ancho.
        static void Reja(ConstructorGeo c, string mat, float ancho, float y0, float alto, int barrotes)
        {
            c.Tubo(mat, new[] { V(0f, y0, 0f), V(ancho, y0, 0f) }, 0.05f, 8);
            c.Tubo(mat, new[] { V(0f, y0 + alto, 0f), V(ancho, y0 + alto, 0f) }, 0.05f, 8);
            for (int s = 0; s <= 1; s++) c.Tubo(mat, new[] { V(ancho * s, y0, 0f), V(ancho * s, y0 + alto, 0f) }, 0.055f, 8);
            for (int i = 1; i < barrotes; i++) c.Tubo(mat, new[] { V(ancho * i / barrotes, y0, 0f), V(ancho * i / barrotes, y0 + alto, 0f) }, 0.022f, 5);
            c.Tubo(mat, new[] { V(0f, y0, 0f), V(ancho, y0 + alto, 0f) }, 0.035f, 6);
        }

        static void Pilar(ConstructorGeo c, float x, float alto, float lado, bool farol)
        {
            c.Caja(H, V(x, alto * 0.5f, 0f), V(lado, alto, lado), 0.05f);
            c.Caja("hormigon_oscuro", V(x, alto + 0.07f, 0f), V(lado * 1.25f, 0.16f, lado * 1.25f), 0.04f);
            if (farol) c.Cupula("luz_ambar", V(x, alto + 0.14f, 0f), lado * 0.28f, lado * 0.35f, default, 10);
            c.ColisionCaja(V(x, alto * 0.5f, 0f), V(lado, alto, lado));
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "levadizo");
            float luz = f.F("luz", 4f), alto = f.F("h", 2.4f);
            float a = luz * 0.5f;
            switch (tipo)
            {
                case "levadizo":
                    Pluma(c, -a, luz, 0f);
                    c.Tubo(M, new[] { V(a, 0f, 0.25f), V(a, 0.98f, 0.25f) }, 0.06f, 8);
                    c.Caja(M, V(a, 1.0f, 0.25f), V(0.24f, 0.07f, 0.2f), 0.02f);
                    c.Caja(H, V(-a, 0.07f, 0f), V(0.8f, 0.14f, 0.8f), 0.03f);
                    c.Caja(H, V(a, 0.07f, 0.25f), V(0.4f, 0.14f, 0.4f), 0.03f);
                    c.ColisionCaja(V(0f, 0.6f, 0.2f), V(luz + 0.5f, 1.2f, 0.4f));
                    break;
                case "garita":
                    Pluma(c, -a, luz, 52f);
                    {
                        float x = -a - 1.5f;
                        c.Caja("pintura_blanca", V(x, 0.55f, 0f), V(1.7f, 1.1f, 1.7f), 0.05f);
                        c.Caja("vidrio", V(x, 1.55f, 0f), V(1.6f, 0.9f, 1.6f), 0.01f);
                        for (int sx = -1; sx <= 1; sx += 2)
                            for (int sz = -1; sz <= 1; sz += 2) c.Caja("pintura_blanca", V(x + sx * 0.79f, 1.55f, sz * 0.79f), V(0.13f, 0.95f, 0.13f), 0.015f);
                        c.Caja(M, V(x, 2.1f, 0f), V(2.2f, 0.22f, 2.2f), 0.05f);
                        c.ColisionCaja(V(x, 1.1f, 0f), V(1.7f, 2.2f, 1.7f));
                        c.ColisionCaja(V(-a, 0.6f, 0f), V(0.4f, 1.2f, 0.4f));
                    }
                    break;
                case "corredizo":
                    c.Caja(M, V(a * 0.5f, 0.04f, 0f), V(luz * 1.7f, 0.08f, 0.16f), 0.015f);
                    Pilar(c, -a - 0.2f, alto + 0.3f, 0.36f, false);
                    Pilar(c, a + 0.2f, alto + 0.3f, 0.36f, false);
                    using (c.Grupo(V(-a * 0.35f, 0f, 0.3f)))
                    {
                        Reja(c, M, luz, 0.22f, alto - 0.2f, 14);
                        for (int i = 0; i < 2; i++) c.Cilindro(M, V(0.4f + i * (luz - 0.8f), 0.14f, -0.02f), 0.12f, 0.1f, V(90f, 0f, 0f), 12);
                        c.Caja("pintura_amarilla", V(luz * 0.5f, alto * 0.55f, 0.06f), V(1f, 0.45f, 0.03f), 0.01f);
                    }
                    c.Caja(M, V(a + 0.2f, alto * 0.8f, 0.2f), V(0.14f, 0.14f, 0.4f), 0.02f);
                    break;
                case "batiente":
                    Pilar(c, -a - 0.3f, alto + 0.35f, 0.62f, true);
                    Pilar(c, a + 0.3f, alto + 0.35f, 0.62f, true);
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(V(s * a, 0f, 0f), V(0f, s < 0 ? -38f : 218f, 0f)))
                        {
                            Reja(c, M, a - 0.05f, 0.18f, alto - 0.25f, 9);
                            using (c.Detalle())
                                for (int i = 1; i < 9; i++) c.Tronco(M, V((a - 0.05f) * i / 9f, alto + 0.02f, 0f), 0.045f, 0.004f, 0.18f, default, 6);
                        }
                    break;
                case "portico":
                    Pilar(c, -a - 0.3f, 3.6f, 0.6f, false);
                    Pilar(c, a + 0.3f, 3.6f, 0.6f, false);
                    for (int k = 0; k < 2; k++) c.Tubo(M, new[] { V(-a - 0.3f, 3.65f + k * 0.55f, 0f), V(a + 0.3f, 3.65f + k * 0.55f, 0f) }, 0.07f, 8);
                    for (int i = 0; i <= 8; i++)
                    {
                        float x = -a - 0.3f + (luz + 0.6f) * i / 8f;
                        c.Tubo(M, new[] { V(x, 3.65f, 0f), V(x, 4.2f, 0f) }, 0.035f, 5);
                        if (i < 8) c.Tubo(M, new[] { V(x, 3.65f, 0f), V(x + (luz + 0.6f) / 8f, 4.2f, 0f) }, 0.03f, 4);
                    }
                    c.Caja("hormigon_oscuro", V(0f, 3.92f, 0.11f), V(luz * 0.6f, 0.75f, 0.08f), 0.025f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(M, V(s * luz * 0.3f, 3.45f, 0f), V(0.22f, 0.34f, 0.2f), 0.03f);
                        c.Cilindro("luz_ambar", V(s * luz * 0.3f, 3.45f, 0.11f), 0.07f, 0.03f, V(90f, 0f, 0f), 10);
                    }
                    break;
                case "peaje":
                    for (int i = -1; i <= 1; i++) c.CajaRedonda(H, V(i * a, 0.14f, 0f), V(0.6f, 0.28f, 2.6f), 0.1f);
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = -1; k <= 1; k += 2) c.Cilindro(M, V(s * a, 1.6f, k * 0.9f), 0.08f, 2.9f, default, 10);
                    c.Caja("pintura_verde", V(0f, 3.15f, 0f), V(luz + 1.2f, 0.34f, 3f), 0.08f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        using (c.Grupo(Vector3.zero))
                        {
                            c.Caja(M, V(s * 0.12f, 0.8f, 0.5f), V(0.22f, 1.05f, 0.24f), 0.03f);
                            for (int i = 0; i < 4; i++) c.Caja(i % 2 == 0 ? "pintura_roja" : M, V(s * (0.2f + (a - 0.55f) * (i + 0.5f) / 4f), 1.2f, 0.66f), V((a - 0.55f) / 4f, 0.11f, 0.08f), 0.01f);
                        }
                        c.ColisionCaja(V(s * a, 1.5f, 0f), V(0.6f, 3f, 2.4f));
                    }
                    break;
                case "bolardos":
                    for (int i = 0; i < 6; i++)
                    {
                        float x = -a + luz * i / 5f;
                        c.Cilindro(M, V(x, 0.02f, 0f), 0.24f, 0.05f, default, 14);
                        c.Cilindro("pintura_amarilla", V(x, 0.45f, 0f), 0.15f, 0.85f, default, 14, 0.04f);
                        c.Toro(M, V(x, 0.68f, 0f), 0.155f, 0.022f, default, 14, 5);
                        c.Cupula(M, V(x, 0.87f, 0f), 0.14f, 0.07f, default, 12);
                    }
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(V(s * a * 0.6f, 0.45f, 0f), V(a * 0.8f, 0.9f, 0.3f));
                    break;
                case "chapa":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float x = s * (a + 0.65f);
                        c.Caja(H, V(x, alto * 0.65f, 0f), V(1.3f, alto * 1.3f, 1.3f), 0.08f);
                        for (int i = -1; i <= 1; i += 2)
                            for (int k = -1; k <= 1; k += 2) c.Caja(H, V(x + i * 0.45f, alto * 1.3f + 0.17f, k * 0.45f), V(0.4f, 0.38f, 0.4f), 0.04f);
                        c.ColisionCaja(V(x, alto * 0.65f, 0f), V(1.3f, alto * 1.3f, 1.3f));
                        c.Caja("pintura_verde", V(s * a * 0.5f, alto * 0.5f, 0f), V(a - 0.03f, alto, 0.14f), 0.02f);
                        for (int i = 0; i < 6; i++) c.Caja("pintura_verde", V(s * (a * (i + 0.5f) / 6f), alto * 0.5f, 0.1f), V(a / 13f, alto * 0.94f, 0.08f), 0.015f);
                        c.Caja(M, V(s * a * 0.5f, alto * 0.72f, 0.16f), V(a - 0.1f, 0.12f, 0.06f), 0.01f);
                    }
                    c.ColisionCaja(V(0f, alto * 0.5f, 0f), V(luz, alto, 0.25f));
                    break;
                case "torniquete":
                    for (int k = -1; k <= 1; k += 2)
                    {
                        float x = k * 0.85f;
                        c.Cilindro(M, V(x, 1.15f, 0f), 0.07f, 2.3f, default, 10);
                        for (int i = 0; i < 9; i++)
                            for (int j = 0; j < 3; j++)
                            {
                                var d = G.Eje(Vector3.up, j * 120f + k * 30f) * Vector3.forward;
                                c.Tubo(M, new[] { V(x, 0.2f + i * 0.23f, 0f), V(x, 0.2f + i * 0.23f, 0f) + d * 0.68f }, 0.022f, 4);
                            }
                        c.ColisionCapsula(V(x, 1.15f, 0f), 0.5f, 2.3f);
                    }
                    for (int s = -1; s <= 1; s++) c.Caja("pintura_amarilla", V(s * 1.7f, 1.2f, 0f), V(0.14f, 2.4f, 1.6f), 0.03f);
                    c.Caja("pintura_amarilla", V(0f, 2.45f, 0f), V(3.6f, 0.14f, 1.7f), 0.03f);
                    break;
                case "troncos":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Cilindro("madera_oscura", V(s * (a + 0.2f), 2f, 0f), 0.22f, 4f, default, 12);
                        for (int i = 0; i < 4; i++)
                        {
                            float h = 2.5f - (i % 2) * 0.25f;
                            c.Cilindro("madera", V(s * (a + 0.55f + i * 0.3f), h * 0.5f, 0f), 0.15f, h, default, 9);
                            c.Tronco("madera", V(s * (a + 0.55f + i * 0.3f), h + 0.13f, 0f), 0.15f, 0.01f, 0.28f, default, 9);
                        }
                        c.ColisionCaja(V(s * (a + 0.75f), 1.3f, 0f), V(1.4f, 2.6f, 0.4f));
                    }
                    c.Cilindro("madera", V(0f, 3.75f, 0f), 0.17f, luz + 1f, V(0f, 0f, 90f), 10);
                    c.Caja("madera_oscura", V(0f, 3.2f, 0f), V(1.7f, 0.55f, 0.1f), 0.03f);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(M, new[] { V(s * 0.65f, 3.7f, 0f), V(s * 0.65f, 3.4f, 0f) }, 0.025f, 5);
                    using (c.Grupo(V(-a, 0f, 0f), V(0f, -65f, 0f)))
                    {
                        for (int i = 0; i < 9; i++) c.Cilindro("madera", V(0.15f + i * (a - 0.2f) / 9f, 1.15f, 0f), 0.08f, 1.9f, default, 8);
                        for (int k = 0; k < 2; k++) c.Caja("madera_oscura", V(a * 0.48f, 0.6f + k * 1.1f, 0.08f), V(a - 0.05f, 0.14f, 0.07f), 0.01f);
                    }
                    break;
                default:   // frisia: caballos de frisia con concertina
                    for (int k = -1; k <= 1; k += 2)
                        using (c.Grupo(V(k * a * 0.52f, 0f, k * 0.45f), V(0f, k * 10f, 0f)))
                        {
                            float l = a * 0.9f;
                            c.Cilindro("madera", V(0f, 0.6f, 0f), 0.09f, l, V(0f, 0f, 90f), 10);
                            for (int i = 0; i < 4; i++)
                            {
                                float x = -l * 0.45f + i * l * 0.3f;
                                for (int s = -1; s <= 1; s += 2) c.Tubo(M, new[] { V(x, 0.02f, -0.55f * s), V(x, 1.18f, 0.55f * s) }, 0.04f, 6);
                            }
                            for (int i = 0; i < 6; i++) c.Toro("metal_claro", V(-l * 0.42f + i * l * 0.168f, 0.6f, 0f), 0.4f, 0.022f, V(0f, i % 2 == 0 ? 12f : -12f, 90f), 14, 3);
                            c.ColisionCaja(V(0f, 0.6f, 0f), V(l, 1.2f, 1f));
                        }
                    break;
            }
        }
    }
}
