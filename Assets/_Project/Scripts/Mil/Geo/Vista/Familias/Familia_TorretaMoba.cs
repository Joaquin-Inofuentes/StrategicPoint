using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Torres defensivas de carril. E: tipo (almenas|obelisco|canon|tripode|bunker|tesla|garras|ballesta|mortero|misiles)
    [FamiliaMil("torreta_moba", "modo")]
    public sealed class Familia_TorretaMoba : IFamiliaGeo
    {
        const string Osc = "acero_oscuro", Luz = "luz_cian", Os = "piedra_oscura";

        static void Cristal(ConstructorGeo c, Vector3 p, float r, float alto, string m = Luz) =>
            c.Revolucion(m, p - Vector3.up * alto * 0.5f, new[] { new Vector2(0f, 0f), new Vector2(r, alto * 0.42f), new Vector2(r * 0.82f, alto * 0.65f), new Vector2(0f, alto) }, default, 6);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "almenas"), m = c.Mat("m1", "piedra");
            float w = f.Ancho, h = f.Alto;
            switch (tipo)
            {
                case "almenas":
                    c.Cilindro(Os, new Vector3(0f, 0.3f, 0f), 1.8f, 0.6f, default, 16, 0.1f);
                    c.Tronco(m, new Vector3(0f, 2.7f, 0f), 1.4f, 1.1f, 4.4f, default, 16);
                    c.Tronco(Os, new Vector3(0f, 5.1f, 0f), 1.15f, 1.6f, 0.5f, default, 16);
                    c.Cilindro(m, new Vector3(0f, 5.55f, 0f), 1.62f, 0.45f, default, 16, 0.06f);
                    for (int i = 0; i < 8; i++) c.Caja(m, G.Eje(Vector3.up, i * 45f) * new Vector3(0f, 6.05f, 1.42f), new Vector3(0.62f, 0.6f, 0.36f), 0.06f, new Vector3(0f, i * 45f, 0f));
                    c.Tronco(Os, new Vector3(0f, 6.1f, 0f), 0.6f, 0.3f, 0.7f, default, 8);
                    Cristal(c, new Vector3(0f, 6.95f, 0f), 0.45f, 1.3f);
                    for (int i = 0; i < 4; i++) c.Caja(Luz, G.Eje(Vector3.up, i * 90f) * new Vector3(0f, 3.6f, 1.2f), new Vector3(0.18f, 0.8f, 0.14f), 0.02f, new Vector3(-3.9f, i * 90f, 0f));
                    c.Arco(Os, new Vector3(0f, 1.55f, 1.33f), 0.8f, 0.4f, 0.2f, 0.25f);
                    c.Caja("madera_oscura", new Vector3(0f, 1.1f, 1.3f), new Vector3(0.82f, 1.1f, 0.14f), 0.03f);
                    break;
                case "obelisco":
                    for (int i = 0; i < 3; i++) c.Caja(m, new Vector3(0f, 0.18f + i * 0.34f, 0f), new Vector3(w - i * 0.45f, 0.36f, w - i * 0.45f), 0.06f);
                    c.Tronco(m, new Vector3(0f, 3.9f, 0f), 0.85f, 0.4f, 5.8f, new Vector3(0f, 45f, 0f), 4, 0.05f);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                        {
                            c.Tubo(Os, new[] { new Vector3(0f, 6.5f, 0.25f), new Vector3(0f, 7.2f, 0.75f), new Vector3(0f, 8.1f, 0.55f) }, 0.14f, 6, 0.04f);
                            using (c.Detalle()) c.Caja(Luz, new Vector3(0f, 3.4f, 0.47f), new Vector3(0.1f, 2.2f, 0.06f), 0.01f, new Vector3(-3.1f, 0f, 0f));
                        }
                    Cristal(c, new Vector3(0f, 7.75f, 0f), 0.48f, 2.3f);
                    break;
                case "canon":
                    c.Caja(Os, new Vector3(0f, 0.35f, 0f), new Vector3(3.4f, 0.7f, 3.4f), 0.12f);
                    c.Caja(m, new Vector3(0f, 2.1f, 0f), new Vector3(2.7f, 2.9f, 2.7f), 0.1f);
                    c.Caja(Os, new Vector3(0f, 3.7f, 0f), new Vector3(3.3f, 0.45f, 3.3f), 0.08f);
                    for (int s = -1; s <= 1; s += 2)
                        for (int t = -1; t <= 1; t += 2) c.Caja(m, new Vector3(s * 1.4f, 4.15f, t * 1.4f), new Vector3(0.55f, 0.55f, 0.55f), 0.08f);
                    c.Cilindro(Osc, new Vector3(0f, 4.1f, 0f), 0.95f, 0.4f, default, 16, 0.05f);
                    c.Esfera(Osc, new Vector3(0f, 4.6f, -0.1f), new Vector3(0.85f, 0.75f, 0.95f), default, 16);
                    c.Cilindro(Osc, new Vector3(0f, 4.65f, 1.6f), 0.34f, 2.4f, new Vector3(90f, 0f, 0f), 14, 0.04f);
                    c.Toro(m, new Vector3(0f, 4.65f, 2.75f), 0.38f, 0.11f, new Vector3(90f, 0f, 0f), 16, 8);
                    c.Toro(Luz, new Vector3(0f, 4.65f, 1.6f), 0.37f, 0.045f, new Vector3(90f, 0f, 0f), 16, 6);
                    for (int s = -1; s <= 1; s += 2) c.Caja(Luz, new Vector3(s * 0.55f, 2.6f, 1.36f), new Vector3(0.2f, 0.9f, 0.08f), 0.02f);
                    break;
                case "tripode":
                    for (int i = 0; i < 3; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 120f, 0f)))
                        {
                            c.Tubo(m, new[] { new Vector3(0f, 0.15f, 2.2f), new Vector3(0f, 2.6f, 1.3f), new Vector3(0f, 4.6f, 0.45f) }, 0.19f, 8, 0.14f);
                            c.Cilindro(Osc, new Vector3(0f, 0.12f, 2.2f), 0.42f, 0.24f, default, 12, 0.05f);
                            c.Tubo(Osc, new[] { new Vector3(0f, 2.4f, 1.35f), new Vector3(0f, 2.4f, 0f) }, 0.07f, 6);
                        }
                    c.Cilindro(Osc, new Vector3(0f, 3.1f, 0f), 0.16f, 3.2f, default, 10);
                    c.Cilindro(Osc, new Vector3(0f, 4.75f, 0f), 0.75f, 0.35f, default, 16, 0.05f);
                    c.Caja(m, new Vector3(0f, 5.45f, 0f), new Vector3(1.5f, 1.05f, 1.6f), 0.25f);
                    c.Esfera(Luz, new Vector3(0f, 5.5f, 0.82f), new Vector3(0.28f, 0.28f, 0.14f), default, 12);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(Osc, new Vector3(s * 0.95f, 5.4f, 0.1f), new Vector3(0.45f, 0.6f, 0.9f), 0.1f);
                        c.Cilindro(Osc, new Vector3(s * 0.95f, 5.4f, 1.15f), 0.11f, 1.3f, new Vector3(90f, 0f, 0f), 10);
                    }
                    c.Tubo(Osc, new[] { new Vector3(0.4f, 5.9f, -0.5f), new Vector3(0.4f, 6.5f, -0.6f) }, 0.04f, 6);
                    break;
                case "bunker":
                    c.Tronco(m, new Vector3(0f, 0.8f, 0f), 2.5f, 1.9f, 1.6f, default, 6, 0.12f);
                    c.Cilindro(Osc, new Vector3(0f, 1.68f, 0f), 1.5f, 0.22f, default, 16, 0.04f);
                    c.Cupula(m, new Vector3(0f, 1.75f, 0f), 1.35f, 1.0f, default, 18);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(Osc, new Vector3(s * 0.55f, 2.25f, 1.0f), new Vector3(0.55f, 0.5f, 0.7f), 0.1f);
                        c.Cilindro(Osc, new Vector3(s * 0.55f, 2.25f, 1.95f), 0.17f, 1.7f, new Vector3(90f, 0f, 0f), 12, 0.02f);
                        c.Toro(Osc, new Vector3(s * 0.55f, 2.25f, 2.75f), 0.19f, 0.06f, new Vector3(90f, 0f, 0f), 12, 6);
                        c.Caja(Os, new Vector3(s * 2.15f, 0.5f, 0f), new Vector3(0.5f, 1.0f, 1.3f), 0.12f);
                    }
                    c.Caja(Luz, new Vector3(0f, 0.9f, 2.02f), new Vector3(1.0f, 0.18f, 0.12f), 0.03f, new Vector3(-18f, 0f, 0f));
                    c.Cilindro(Luz, new Vector3(0f, 2.82f, -0.2f), 0.14f, 0.25f, default, 8);
                    break;
                case "tesla":
                    c.Cilindro(Os, new Vector3(0f, 0.25f, 0f), 1.5f, 0.5f, default, 8, 0.1f);
                    c.Tronco(m, new Vector3(0f, 1.2f, 0f), 1.0f, 0.5f, 1.4f, default, 8);
                    c.Cilindro(m, new Vector3(0f, 3.6f, 0f), 0.28f, 3.8f, default, 12);
                    for (int i = 0; i < 6; i++) c.Toro("oxido", new Vector3(0f, 2.3f + i * 0.55f, 0f), 0.85f - i * 0.08f, 0.1f, default, 22, 8);
                    for (int i = 0; i < 6; i++) c.Caja(m, new Vector3(0f, 2.3f + i * 0.55f, 0f), new Vector3(1.7f - i * 0.16f, 0.06f, 0.08f), 0.01f, new Vector3(0f, i * 60f, 0f));
                    c.Esfera(m, new Vector3(0f, 6.1f, 0f), Vector3.one * 0.75f, default, 18);
                    c.Toro(Luz, new Vector3(0f, 6.1f, 0f), 0.77f, 0.05f, default, 24, 6);
                    for (int i = 0; i < 3; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 120f, 0f)))
                            c.Tubo(Os, new[] { new Vector3(0f, 0.4f, 1.35f), new Vector3(0f, 1.6f, 1.3f), new Vector3(0f, 2.9f, 1.15f) }, 0.12f, 6, 0.05f);
                    break;
                case "garras":
                    c.Cilindro(m, new Vector3(0f, 0.3f, 0f), 1.8f, 0.6f, default, 12, 0.12f);
                    c.Tronco(m, new Vector3(0f, 1.55f, 0f), 1.0f, 0.55f, 1.9f, default, 8);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f + 45f, 0f)))
                        {
                            c.Tubo(m, new[] { new Vector3(0f, 0.4f, 1.3f), new Vector3(0f, 1.8f, 2.4f), new Vector3(0f, 3.8f, 2.6f), new Vector3(0f, 5.4f, 1.9f), new Vector3(0f, 6.4f, 0.7f) }, 0.34f, 8, 0.04f);
                            c.Caja("metal_claro", new Vector3(0f, 3.8f, 2.6f), new Vector3(0.7f, 0.3f, 0.7f), 0.08f);
                        }
                    c.Revolucion(Osc, new Vector3(0f, 2.45f, 0f), new[] { new Vector2(0f, 0f), new Vector2(0.55f, 0.05f), new Vector2(0.95f, 0.55f), new Vector2(0.75f, 0.55f), new Vector2(0f, 0.25f) }, default, 14);
                    c.Esfera(Luz, new Vector3(0f, 4.0f, 0f), Vector3.one * 0.9f, default, 16);
                    c.Cilindro(Osc, new Vector3(0f, 2.95f, 0f), 0.12f, 0.6f, default, 8);
                    break;
                case "ballesta":
                    for (int s = -1; s <= 1; s += 2)
                        for (int t = -1; t <= 1; t += 2)
                            c.Tubo(m, new[] { new Vector3(s * 1.5f, 0f, t * 1.5f), new Vector3(s * 1.05f, 3.6f, t * 1.05f) }, 0.17f, 8);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                        {
                            c.Tubo("madera_oscura", new[] { new Vector3(-1.4f, 0.6f, 1.4f), new Vector3(1.15f, 3.0f, 1.15f) }, 0.09f, 6);
                            c.Caja(m, new Vector3(0f, 4.08f, 1.45f), new Vector3(2.7f, 0.55f, 0.12f), 0.03f);
                        }
                    c.Caja("madera_oscura", new Vector3(0f, 3.75f, 0f), new Vector3(3.1f, 0.25f, 3.1f), 0.05f);
                    c.Cilindro(Osc, new Vector3(0f, 4.3f, 0f), 0.25f, 0.9f, default, 10);
                    c.Caja("madera_oscura", new Vector3(0f, 4.85f, 0.2f), new Vector3(0.45f, 0.35f, 2.9f), 0.06f);
                    c.Tubo(m, new[] { new Vector3(-2.2f, 4.9f, 0.7f), new Vector3(-1.3f, 4.95f, 1.35f), new Vector3(0f, 4.95f, 1.6f), new Vector3(1.3f, 4.95f, 1.35f), new Vector3(2.2f, 4.9f, 0.7f) }, 0.13f, 8);
                    c.Tubo(Osc, new[] { new Vector3(-2.2f, 4.9f, 0.7f), new Vector3(0f, 5.05f, -0.7f), new Vector3(2.2f, 4.9f, 0.7f) }, 0.025f, 5);
                    c.Cilindro(Osc, new Vector3(0f, 5.1f, 0.65f), 0.07f, 2.6f, new Vector3(90f, 0f, 0f), 8);
                    c.Tronco(Luz, new Vector3(0f, 5.1f, 2.15f), 0.2f, 0.01f, 0.55f, new Vector3(90f, 0f, 0f), 6);
                    break;
                case "mortero":
                    for (int i = 0; i < 4; i++) c.Caja(i % 2 == 0 ? m : Os, new Vector3(0f, 0.3f + i * 0.6f, 0f), new Vector3(w - i * 0.8f, 0.6f, w - i * 0.8f), 0.08f);
                    c.Cilindro(Osc, new Vector3(0f, 2.55f, 0f), 1.0f, 0.3f, default, 16, 0.04f);
                    for (int s = -1; s <= 1; s += 2) c.Extrusion(Osc, new Vector3(s * 0.75f, 2.6f, 0f), new[] { new Vector2(-0.7f, 0f), new Vector2(0.7f, 0f), new Vector2(0.2f, 1.0f), new Vector2(-0.2f, 1.0f) }, 0.22f, new Vector3(0f, -90f, 0f), 0.03f);
                    using (c.Grupo(new Vector3(0f, 3.4f, 0f), new Vector3(40f, 0f, 0f)))
                    {
                        c.Revolucion(Osc, new Vector3(0f, -0.7f, 0f), new[] { new Vector2(0f, 0f), new Vector2(0.55f, 0.1f), new Vector2(0.65f, 0.5f), new Vector2(0.48f, 1.7f), new Vector2(0.58f, 1.85f), new Vector2(0.36f, 1.85f), new Vector2(0.34f, 1.2f), new Vector2(0f, 1.2f) }, default, 16);
                        c.Toro(Luz, new Vector3(0f, 0.55f, 0f), 0.6f, 0.05f, default, 18, 6);
                    }
                    for (int s = -1; s <= 1; s += 2)
                        for (int t = -1; t <= 1; t += 2)
                        {
                            c.Cilindro(Os, new Vector3(s * 2.15f, 1.0f, t * 2.15f), 0.18f, 1.0f, default, 8);
                            c.Esfera(Luz, new Vector3(s * 2.15f, 1.65f, t * 2.15f), Vector3.one * 0.2f, default, 8);
                        }
                    break;
                default: // misiles: columna con dos lanzadores laterales y radar
                    c.Caja("hormigon", new Vector3(0f, 0.25f, 0f), new Vector3(2.2f, 0.5f, 2.2f), 0.1f);
                    c.Tronco(m, new Vector3(0f, 2.3f, 0f), 0.65f, 0.4f, 3.7f, default, 8);
                    c.Cilindro(Osc, new Vector3(0f, 4.3f, 0f), 0.22f, 3.0f, new Vector3(0f, 0f, 90f), 10);
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(new Vector3(s * 1.3f, 4.3f, 0f), new Vector3(-18f, 0f, 0f)))
                        {
                            c.Caja(m, Vector3.zero, new Vector3(1.0f, 1.3f, 1.8f), 0.08f);
                            for (int i = 0; i < 4; i++)
                            {
                                var p = new Vector3((i % 2 - 0.5f) * 0.45f, (i / 2 - 0.5f) * 0.6f, 0.92f);
                                c.Cilindro(Osc, p, 0.18f, 0.08f, new Vector3(90f, 0f, 0f), 10, 0f);
                                c.Tronco("luz_roja", p + Vector3.forward * 0.14f, 0.13f, 0.02f, 0.24f, new Vector3(90f, 0f, 0f), 8);
                            }
                        }
                    c.Cilindro(Osc, new Vector3(0f, 4.95f, 0f), 0.1f, 1.1f, default, 8);
                    c.Revolucion(m, new Vector3(0f, 5.5f, 0f), new[] { new Vector2(0f, 0f), new Vector2(0.4f, 0.1f), new Vector2(0.75f, 0.35f), new Vector2(0.65f, 0.36f), new Vector2(0f, 0.12f) }, new Vector3(55f, 0f, 0f), 14);
                    break;
            }
            float rc = tipo == "bunker" || tipo == "mortero" ? w * 0.4f : w * 0.3f;
            c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), rc, h);
        }
    }
}
