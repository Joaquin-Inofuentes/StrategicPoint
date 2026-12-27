using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Núcleos e inhibidores. E: tipo (cristal|giroscopio|templo|santuario|portal|zigurat|capsula|racimo|generador|obeliscos)
    [FamiliaMil("nucleo_moba", "modo")]
    public sealed class Familia_NucleoMoba : IFamiliaGeo
    {
        const string Osc = "acero_oscuro", Luz = "luz_cian", Os = "piedra_oscura", Met = "metal_claro";

        static void Cristal(ConstructorGeo c, Vector3 basePos, float r, float alto, Vector3 giro = default, string m = Luz)
        {
            using (c.Grupo(basePos, giro))
                c.Revolucion(m, Vector3.zero, new[] { new Vector2(0f, 0f), new Vector2(r * 0.7f, alto * 0.12f), new Vector2(r, alto * 0.62f), new Vector2(0f, alto) }, default, 6);
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cristal"), m = c.Mat("m1", "piedra");
            float w = f.Ancho, h = f.Alto, R = w * 0.5f;
            switch (tipo)
            {
                case "cristal":
                    c.Cilindro(m, new Vector3(0f, 0.25f, 0f), R, 0.5f, default, 20, 0.1f);
                    c.Cilindro(Os, new Vector3(0f, 0.7f, 0f), R * 0.72f, 0.45f, default, 20, 0.08f);
                    c.Cilindro(m, new Vector3(0f, 1.1f, 0f), R * 0.45f, 0.4f, default, 12, 0.07f);
                    c.Toro(Luz, new Vector3(0f, 0.94f, 0f), R * 0.58f, 0.05f, default, 28, 6);
                    Cristal(c, new Vector3(0f, 1.3f, 0f), 1.05f, h - 1.3f);
                    for (int i = 0; i < 4; i++)
                    {
                        var p = G.Eje(Vector3.up, i * 90f + 45f) * new Vector3(0f, 0f, R * 0.82f);
                        c.Tronco(m, p + Vector3.up * 1.4f, 0.35f, 0.18f, 1.9f, default, 6);
                        Cristal(c, p + Vector3.up * 2.3f, 0.22f, 0.8f);
                    }
                    break;
                case "giroscopio":
                    c.Cilindro(Os, new Vector3(0f, 0.3f, 0f), R * 0.75f, 0.6f, default, 10, 0.12f);
                    c.Tronco(m, new Vector3(0f, 1.0f, 0f), 1.1f, 0.5f, 0.9f, default, 10);
                    c.Toro(m, new Vector3(0f, 3.6f, 0f), 2.25f, 0.14f, new Vector3(90f, 0f, 0f), 32, 8);
                    c.Toro(Met, new Vector3(0f, 3.6f, 0f), 1.95f, 0.11f, new Vector3(90f, 70f, 0f), 30, 8);
                    c.Toro(m, new Vector3(0f, 3.6f, 0f), 1.65f, 0.1f, new Vector3(25f, 0f, 15f), 28, 8);
                    c.Esfera(Luz, new Vector3(0f, 3.6f, 0f), Vector3.one, default, 18);
                    c.Cilindro(m, new Vector3(0f, 3.6f, 0f), 0.09f, 4.5f, default, 8);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(Os, new[] { new Vector3(s * 0.8f, 0.8f, 0f), new Vector3(s * 2.0f, 1.8f, 0f), new Vector3(s * 2.3f, 3.6f, 0f) }, 0.2f, 8, 0.12f);
                    break;
                case "templo":
                    c.Cilindro(Os, new Vector3(0f, 0.2f, 0f), R, 0.4f, default, 24, 0.08f);
                    for (int i = 0; i < 8; i++)
                    {
                        var p = G.Eje(Vector3.up, i * 45f + 22.5f) * new Vector3(0f, 0f, R - 0.55f);
                        c.Cilindro(m, p + Vector3.up * 1.9f, 0.28f, 3.0f, default, 10, 0.03f);
                        c.Caja(m, p + Vector3.up * 3.5f, new Vector3(0.7f, 0.25f, 0.7f), 0.05f, new Vector3(0f, i * 45f + 22.5f, 0f));
                    }
                    c.Toro(m, new Vector3(0f, 3.85f, 0f), R - 0.55f, 0.3f, default, 32, 8);
                    c.Cilindro(m, new Vector3(0f, 0.7f, 0f), 1.0f, 0.6f, default, 8, 0.08f);
                    Cristal(c, new Vector3(0f, 1.0f, 0f), 0.75f, 2.9f);
                    c.Toro(Luz, new Vector3(0f, 0.42f, 0f), 1.8f, 0.05f, default, 28, 5);
                    break;
                case "santuario":
                    c.Cilindro(m, new Vector3(0f, 0.25f, 0f), R, 0.5f, default, 8, 0.1f);
                    c.Cilindro(m, new Vector3(0f, 1.6f, 0f), R * 0.72f, 2.3f, default, 8, 0.1f);
                    c.Toro("piedra", new Vector3(0f, 2.75f, 0f), R * 0.74f, 0.2f, default, 8, 6);
                    c.Cupula(Os, new Vector3(0f, 2.75f, 0f), R * 0.72f, 1.9f, default, 20);
                    for (int i = 0; i < 6; i++) c.Toro("piedra", new Vector3(0f, 2.8f, 0f), R * 0.7f, 0.09f, new Vector3(-90f, i * 60f, 0f), 16, 6, 90f);
                    Cristal(c, new Vector3(0f, 4.55f, 0f), 0.4f, 1.0f);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                        {
                            c.Caja(Luz, new Vector3(0f, 1.45f, R * 0.665f), new Vector3(0.7f, 1.3f, 0.08f), 0.02f);
                            c.Arco("piedra", new Vector3(0f, 2.1f, R * 0.68f), 0.8f, 0.4f, 0.18f, 0.2f);
                            for (int s = -1; s <= 1; s += 2) c.Caja("piedra", new Vector3(s * 0.5f, 1.3f, R * 0.68f), new Vector3(0.2f, 1.65f, 0.2f), 0.04f);
                        }
                    break;
                case "portal":
                {
                    float cy = 3.9f, r = 2.75f;
                    c.Caja(m, new Vector3(0f, 0.25f, 0f), new Vector3(w, 0.5f, 2.4f), 0.1f);
                    c.Caja("piedra", new Vector3(0f, 0.7f, 0f), new Vector3(w * 0.65f, 0.45f, 1.6f), 0.08f);
                    c.Toro(m, new Vector3(0f, cy, 0f), r, 0.38f, new Vector3(90f, 0f, 0f), 36, 8);
                    c.Toro(Luz, new Vector3(0f, cy, 0f), r - 0.45f, 0.07f, new Vector3(90f, 0f, 0f), 36, 6);
                    for (int i = 0; i < 7; i++)
                    {
                        var q = G.Eje(Vector3.forward, -90f + i * 30f);
                        c.Caja("piedra", new Vector3(0f, cy, 0f) + q * new Vector3(0f, r, 0f), new Vector3(0.55f, 0.9f, 1.0f), 0.08f, new Vector3(0f, 0f, -90f + i * 30f));
                    }
                    Cristal(c, new Vector3(0f, cy - 1.1f, 0f), 0.6f, 2.2f);
                    for (int i = 0; i < 4; i++) c.Tubo(Osc, new[] { new Vector3(0f, cy, 0f), G.Eje(Vector3.forward, 45f + i * 90f) * new Vector3(0f, r, 0f) + Vector3.up * cy }, 0.04f, 6);
                    for (int s = -1; s <= 1; s += 2) c.Extrusion(m, new Vector3(s * 2.5f, 0.4f, 0f), new[] { new Vector2(-0.8f, 0f), new Vector2(0.8f, 0f), new Vector2(0.25f, 2.8f), new Vector2(-0.25f, 2.8f) }, 1.0f, default, 0.08f);
                    for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * 2.6f, 2f, 0f), new Vector3(1.6f, 4f, 2f));
                    break;
                }
                case "zigurat":
                    for (int i = 0; i < 4; i++) c.Caja(i % 2 == 0 ? m : Os, new Vector3(0f, 0.45f + i * 0.9f, 0f), new Vector3(w - i * 1.7f, 0.9f, w - i * 1.7f), 0.1f);
                    c.Escalera(m, new Vector3(0f, 0f, R - 1.4f), 1.8f, 3.6f, 2.8f, 12, new Vector3(0f, 180f, 0f));
                    for (int s = -1; s <= 1; s += 2)
                        for (int t = -1; t <= 1; t += 2) c.Tronco(Os, new Vector3(s * 1.2f, 4.0f, t * 1.2f), 0.2f, 0.08f, 0.8f, default, 6);
                    Cristal(c, new Vector3(0f, 3.6f, 0f), 0.7f, h - 3.6f);
                    c.Toro(Luz, new Vector3(0f, 3.65f, 0f), 0.95f, 0.06f, default, 20, 6);
                    break;
                case "capsula":
                    c.Cilindro(Os, new Vector3(0f, 0.4f, 0f), R * 0.8f, 0.8f, default, 16, 0.12f);
                    c.Cilindro(m, new Vector3(0f, 1.2f, 0f), 1.25f, 0.9f, default, 16, 0.08f);
                    c.Cilindro(Luz, new Vector3(0f, 3.9f, 0f), 0.75f, 4.6f, default, 14, 0.05f);
                    for (int i = 0; i < 4; i++) c.Toro(m, new Vector3(0f, 2.2f + i * 1.25f, 0f), 0.95f, 0.12f, default, 24, 8);
                    c.Cilindro(m, new Vector3(0f, 6.4f, 0f), 1.2f, 0.6f, default, 16, 0.1f);
                    c.Cupula(m, new Vector3(0f, 6.65f, 0f), 1.1f, 0.8f, default, 16);
                    c.Cilindro(Osc, new Vector3(0f, 7.7f, 0f), 0.06f, 0.6f, default, 6);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f + 45f, 0f)))
                        {
                            c.Extrusion(m, Vector3.zero, new[] { new Vector2(1.1f, 0.5f), new Vector2(2.3f, 0.5f), new Vector2(1.9f, 2.2f), new Vector2(1.3f, 3.6f), new Vector2(0.95f, 3.4f), new Vector2(1.1f, 2.0f) }, 0.4f, new Vector3(0f, -90f, 0f), 0.06f);
                            c.Tubo(Osc, new[] { new Vector3(0f, 1.0f, 1.9f), new Vector3(0f, 6.4f, 1.15f) }, 0.08f, 6);
                        }
                    break;
                case "racimo":
                    c.Roca(m, new Vector3(0f, 0.55f, 0f), new Vector3(3.0f, 1.1f, 2.5f), 1, 0.25f);
                    c.Roca(m, new Vector3(-1.9f, 0.5f, 1.0f), new Vector3(1.0f, 0.8f, 1.0f), 2, 0.3f, default, 0.5f, 1);
                    Cristal(c, new Vector3(0f, 0.9f, 0f), 0.75f, 3.6f, new Vector3(0f, 0f, -5f));
                    Cristal(c, new Vector3(-0.9f, 0.9f, 0.3f), 0.45f, 2.5f, new Vector3(10f, 0f, 32f));
                    Cristal(c, new Vector3(1.0f, 0.9f, 0.1f), 0.55f, 2.9f, new Vector3(0f, 0f, -38f));
                    Cristal(c, new Vector3(0.3f, 0.9f, -0.9f), 0.4f, 2.1f, new Vector3(-35f, 0f, -8f));
                    Cristal(c, new Vector3(0.5f, 0.9f, 1.0f), 0.3f, 1.6f, new Vector3(38f, 0f, -18f));
                    Cristal(c, new Vector3(-1.9f, 0.9f, 1.0f), 0.25f, 1.1f, new Vector3(0f, 0f, 20f));
                    break;
                case "generador":
                    c.Cilindro(m, new Vector3(0f, 0.3f, 0f), 2.2f, 0.6f, default, 20, 0.1f);
                    c.Cupula(Met, new Vector3(0f, 0.55f, 0f), 1.8f, 1.5f, default, 20);
                    c.Toro(Luz, new Vector3(0f, 0.9f, 0f), 1.74f, 0.09f, default, 30, 6);
                    c.Cilindro(m, new Vector3(0f, 2.15f, 0f), 0.45f, 0.45f, default, 12, 0.08f);
                    c.Esfera(Luz, new Vector3(0f, 2.55f, 0f), Vector3.one * 0.35f, default, 14);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                        {
                            c.Caja(m, new Vector3(0f, 0.3f, R - 0.6f), new Vector3(1.1f, 0.6f, 1.2f), 0.15f);
                            c.Tronco(Osc, new Vector3(0f, 1.25f, R - 0.6f), 0.3f, 0.15f, 1.4f, default, 8);
                            c.Esfera(Luz, new Vector3(0f, 2.05f, R - 0.6f), Vector3.one * 0.2f, default, 8);
                            c.Tubo(Osc, new[] { new Vector3(0f, 0.55f, R - 1.0f), new Vector3(0f, 0.2f, 2.4f), new Vector3(0f, 0.5f, 1.9f) }, 0.16f, 8);
                        }
                    break;
                default: // dos obeliscos, puente y orbe suspendido por tensores
                    c.Caja(Os, new Vector3(0f, 0.25f, 0f), new Vector3(w, 0.5f, 2.6f), 0.1f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tronco(m, new Vector3(s * 2.6f, 3.7f, 0f), 1.0f, 0.55f, 6.4f, new Vector3(0f, 45f, 0f), 4, 0.08f);
                        c.Tronco(Os, new Vector3(s * 2.6f, 7.15f, 0f), 0.6f, 0.02f, 0.7f, new Vector3(0f, 45f, 0f), 4);
                        c.Caja(Luz, new Vector3(s * 2.6f, 3.2f, 0.62f), new Vector3(0.16f, 2.8f, 0.08f), 0.01f, new Vector3(-2.8f, 0f, 0f));
                        c.Tubo(Osc, new[] { new Vector3(s * 2.45f, 4.0f, 0f), new Vector3(s * 0.8f, 4.0f, 0f) }, 0.08f, 8);
                        c.ColisionCaja(new Vector3(s * 2.6f, 3.7f, 0f), new Vector3(1.4f, 7.4f, 1.4f));
                    }
                    c.Caja(m, new Vector3(0f, 6.1f, 0f), new Vector3(5.0f, 0.45f, 0.6f), 0.08f);
                    c.Esfera(Luz, new Vector3(0f, 4.0f, 0f), Vector3.one * 0.85f, default, 18);
                    c.Toro(Osc, new Vector3(0f, 4.0f, 0f), 1.0f, 0.09f, new Vector3(90f, 0f, 0f), 26, 6);
                    c.Cilindro(Osc, new Vector3(0f, 5.45f, 0f), 0.08f, 1.0f, default, 8);
                    c.Cilindro(m, new Vector3(0f, 0.75f, 0f), 0.9f, 0.6f, default, 10, 0.08f);
                    Cristal(c, new Vector3(0f, 1.0f, 0f), 0.4f, 1.5f);
                    break;
            }
            if (tipo != "portal" && tipo != "obeliscos")
            {
                float alto = tipo == "templo" ? 0.4f : tipo == "zigurat" ? 2.7f : h;
                if (tipo == "templo" || tipo == "zigurat") c.ColisionCaja(new Vector3(0f, alto * 0.5f, 0f), new Vector3(w * 0.8f, alto, w * 0.8f));
                else c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), tipo == "generador" ? 2.2f : R * 0.7f, Mathf.Max(alto, R * 1.4f));
            }
        }
    }
}
