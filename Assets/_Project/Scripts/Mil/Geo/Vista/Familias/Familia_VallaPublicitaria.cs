using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Publicidad urbana. E: tipo (doble_poste|monoposte|morris|prisma|mupi|caballete|uve|rasante|totem|portico), focos, extra
    [FamiliaMil("valla_publicitaria", "mobiliario")]
    public sealed class Familia_VallaPublicitaria : IFamiliaGeo
    {
        // Caja sin bisel (12 triángulos) para piezas delgadas.
        static void Chato(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        string fierro, papel, tinta;

        // Paño con marco y arte de afiche, centrado en p, mirando a +Z (girar con un Grupo).
        void Pano(ConstructorGeo c, Vector3 p, float w, float h, int arte)
        {
            Chato(c, fierro, p, new Vector3(w + 0.12f, h + 0.12f, 0.08f));
            Chato(c, papel, p + new Vector3(0f, 0f, 0.045f), new Vector3(w, h, 0.02f));
            using (c.Detalle())
            {
                float z = p.z + 0.06f;
                if (arte % 3 == 0)
                {
                    c.Cilindro(tinta, new Vector3(p.x - w * 0.22f, p.y + h * 0.06f, z), Mathf.Min(w, h) * 0.27f, 0.012f, new Vector3(90f, 0f, 0f), 12, 0f);
                    for (int i = 0; i < 3; i++) Chato(c, i == 0 ? tinta : fierro, new Vector3(p.x + w * 0.2f, p.y + h * (0.22f - 0.2f * i), z), new Vector3(w * (0.42f - 0.06f * i), h * 0.1f, 0.012f));
                }
                else if (arte % 3 == 1)
                {
                    c.Extrusion(tinta, new Vector3(p.x, p.y, z), new[] { new Vector2(-w * 0.46f, -h * 0.44f), new Vector2(w * 0.1f, -h * 0.44f), new Vector2(-w * 0.12f, h * 0.2f) }, 0.012f, default, 0f);
                    Chato(c, tinta, new Vector3(p.x + w * 0.1f, p.y + h * 0.3f, z), new Vector3(w * 0.66f, h * 0.14f, 0.012f));
                    Chato(c, fierro, new Vector3(p.x + w * 0.22f, p.y - h * 0.22f, z), new Vector3(w * 0.36f, h * 0.08f, 0.012f));
                }
                else
                {
                    Chato(c, tinta, new Vector3(p.x, p.y + h * 0.28f, z), new Vector3(w * 0.84f, h * 0.24f, 0.012f));
                    for (int i = -1; i <= 1; i++) c.Cilindro(i == 0 ? fierro : tinta, new Vector3(p.x + i * w * 0.28f, p.y - h * 0.12f, z), Mathf.Min(w * 0.11f, h * 0.18f), 0.012f, new Vector3(90f, 0f, 0f), 8, 0f);
                    Chato(c, fierro, new Vector3(p.x, p.y - h * 0.37f, z), new Vector3(w * 0.7f, h * 0.07f, 0.012f));
                }
            }
        }

        void Focos(ConstructorGeo c, float y, float w, int n, float z)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    float x = -w * 0.5f + w * (i + 0.5f) / n;
                    c.Tubo(fierro, new[] { new Vector3(x, y, z), new Vector3(x, y + 0.25f, z + 0.25f), new Vector3(x, y + 0.2f, z + 0.55f) }, 0.025f, 4);
                    Chato(c, fierro, new Vector3(x, y + 0.18f, z + 0.58f), new Vector3(0.28f, 0.1f, 0.18f), new Vector3(30f, 0f, 0f));
                    Chato(c, "luz_ambar", new Vector3(x, y + 0.13f, z + 0.56f), new Vector3(0.22f, 0.02f, 0.13f), new Vector3(30f, 0f, 0f));
                }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "doble_poste");
            int focos = f.I("focos", 0), arte = f.I("arte", 0);
            fierro = c.Mat("m1", "acero_oscuro"); papel = c.Mat("m2", "pintura_blanca"); tinta = c.Mat("m3", "pintura_roja");
            float w = f.Ancho, alto = f.Alto, fondo = f.Fondo;
            string piso = focos > 0 || tipo == "totem" || tipo == "mupi" || tipo == "rasante" ? fierro : "hormigon";   // máx. 4 materiales

            if (tipo == "doble_poste")
            {
                float h = alto * 0.55f, y = alto - h * 0.5f - 0.06f;
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(fierro, new Vector3(s * w * 0.3f, (alto - h * 0.5f) * 0.5f, -0.12f), 0.11f, alto - h * 0.5f, default, 12);
                    c.Caja(piso, new Vector3(s * w * 0.3f, 0.1f, -0.12f), new Vector3(0.5f, 0.2f, 0.5f), 0.04f);
                }
                Pano(c, new Vector3(0f, y, 0f), w - 0.12f, h, arte);
                Chato(c, fierro, new Vector3(0f, alto - h - 0.25f, 0.18f), new Vector3(w, 0.06f, 0.5f));
                using (c.Detalle())
                {
                    for (int s = -1; s <= 1; s += 2) Chato(c, fierro, new Vector3(s * w * 0.3f, alto - h - 0.25f, 0f), new Vector3(0.08f, 0.08f, 0.4f));
                    c.Tubo(fierro, new[] { new Vector3(-w * 0.3f, 0.2f, -0.12f), new Vector3(w * 0.3f, alto - h - 0.2f, -0.12f) }, 0.035f, 6);
                }
                Focos(c, alto - 0.1f, w, focos, 0f);
                c.ColisionCaja(new Vector3(0f, y, 0f), new Vector3(w, h, 0.2f));
            }
            else if (tipo == "monoposte")
            {
                float h = alto * 0.3f, y = alto - h * 0.5f - 0.1f;
                c.Cilindro(piso, new Vector3(0f, 0.2f, 0f), 0.75f, 0.4f, default, 16);
                c.Tronco(fierro, new Vector3(0f, (alto - h) * 0.5f, 0f), 0.42f, 0.32f, alto - h, default, 16);
                Chato(c, fierro, new Vector3(0f, alto - h - 0.15f, 0f), new Vector3(w * 0.8f, 0.3f, 0.5f));
                for (int s = 0; s < 2; s++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, s * 180f, 0f))) Pano(c, new Vector3(0f, y, 0.3f), w - 0.12f, h, arte + s);
                Chato(c, fierro, new Vector3(0f, y, 0f), new Vector3(w * 0.7f, h * 0.7f, 0.5f));
                using (c.Detalle())
                {
                    Chato(c, fierro, new Vector3(0f, alto - h - 0.25f, 0.6f), new Vector3(w, 0.06f, 0.55f));
                    for (int i = -2; i <= 2; i++) c.Tubo(fierro, new[] { new Vector3(i * w * 0.19f, alto - h - 0.22f, 0.85f), new Vector3(i * w * 0.19f, alto - h + 0.4f, 0.85f) }, 0.03f, 5);
                    c.Tubo(fierro, new[] { new Vector3(-w * 0.38f, alto - h + 0.4f, 0.85f), new Vector3(w * 0.38f, alto - h + 0.4f, 0.85f) }, 0.035f, 6);
                }
                Focos(c, alto - 0.15f, w, focos, 0.3f);
                c.ColisionCapsula(new Vector3(0f, (alto - h) * 0.5f, 0f), 0.42f, alto - h);
                c.ColisionCaja(new Vector3(0f, y, 0f), new Vector3(w, h, 0.7f));
            }
            else if (tipo == "morris")
            {
                float r = w * 0.4f, h = alto * 0.68f;
                c.Revolucion("hormigon", Vector3.zero, new[] { new Vector2(r * 1.2f, 0f), new Vector2(r * 1.2f, 0.2f), new Vector2(r * 1.05f, 0.34f), new Vector2(0f, 0.34f) }, default, 16);
                c.Cilindro(papel, new Vector3(0f, 0.32f + h * 0.5f, 0f), r, h, default, 16, 0f);
                c.Revolucion(fierro, new Vector3(0f, 0.3f + h, 0f), new[] { new Vector2(r, 0f), new Vector2(r * 1.25f, 0.12f), new Vector2(r * 1.25f, 0.24f), new Vector2(r * 0.95f, 0.3f), new Vector2(r * 0.8f, (alto - h) * 0.5f), new Vector2(r * 0.3f, (alto - h) * 0.72f), new Vector2(0.06f, (alto - h) * 0.78f), new Vector2(0.09f, alto - h - 0.38f), new Vector2(0f, alto - h - 0.3f) }, default, 14);
                using (c.Detalle())
                {
                    for (int i = 0; i < 6; i++)
                        using (c.Grupo(Vector3.zero, new Vector3(0f, i * 60f, 0f)))
                            Chato(c, i % 2 == 0 ? tinta : fierro, new Vector3(0f, 0.32f + h * (0.62f - 0.16f * (i % 3)), r), new Vector3(r * 0.7f, h * 0.28f, 0.03f));
                    c.Toro(fierro, new Vector3(0f, 0.36f, 0f), r, 0.04f, default, 16, 4);
                }
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), r, alto);
            }
            else if (tipo == "prisma")
            {
                float r = w * 0.55f, h = alto * 0.6f, y = alto - h * 0.5f - 0.2f;
                c.Cilindro(fierro, new Vector3(0f, (alto - h) * 0.5f, 0f), 0.14f, alto - h, default, 12);
                c.Cilindro("hormigon", new Vector3(0f, 0.09f, 0f), 0.55f, 0.18f, default, 16);
                c.Cilindro(fierro, new Vector3(0f, y, 0f), r * 0.5f, h, default, 3, 0f);
                for (int i = 0; i < 3; i++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 120f, 0f))) Pano(c, new Vector3(0f, y, r * 0.5f), r * 1.55f, h - 0.12f, arte + i);
                c.Cilindro(fierro, new Vector3(0f, alto - 0.14f, 0f), r, 0.12f, default, 14, 0f);
                c.Cupula(fierro, new Vector3(0f, alto - 0.1f, 0f), r * 0.5f, 0.25f, default, 10);
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), r * 0.8f, alto);
            }
            else if (tipo == "mupi")
            {
                float h = alto - 0.45f, y = 0.4f + h * 0.5f;
                c.Caja(piso, new Vector3(0f, 0.05f, 0f), new Vector3(w * 0.8f, 0.1f, fondo), 0.02f);
                Chato(c, fierro, new Vector3(0f, 0.25f, 0f), new Vector3(w * 0.4f, 0.36f, 0.14f));
                c.CajaRedonda(fierro, new Vector3(0f, y, 0f), new Vector3(w, h + 0.1f, 0.18f), 0.07f);
                for (int s = 0; s < 2; s++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, s * 180f, 0f))) Pano(c, new Vector3(0f, y, 0.055f), w - 0.24f, h - 0.16f, arte + s);
                using (c.Detalle()) Chato(c, "luz_ambar", new Vector3(0f, alto + 0.005f, 0f), new Vector3(w * 0.7f, 0.03f, 0.08f));
            }
            else if (tipo == "caballete")
            {
                float largo = alto / Mathf.Cos(18f * Mathf.Deg2Rad);
                for (int s = 0; s < 2; s++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, s * 180f, 0f)))
                    using (c.Grupo(new Vector3(0f, 0f, fondo * 0.5f), new Vector3(-18f, 0f, 0f)))
                    {
                        Pano(c, new Vector3(0f, largo * 0.56f, 0f), w - 0.14f, largo * 0.72f, arte + s);
                        for (int l = -1; l <= 1; l += 2) Chato(c, fierro, new Vector3(l * w * 0.46f, largo * 0.5f, 0f), new Vector3(0.06f, largo, 0.06f));
                    }
                c.Cilindro(fierro, new Vector3(0f, alto - 0.04f, 0f), 0.045f, w, new Vector3(0f, 0f, 90f), 10);
                using (c.Detalle())
                    for (int l = -1; l <= 1; l += 2) c.Tubo(fierro, new[] { new Vector3(l * w * 0.46f, alto * 0.3f, -fondo * 0.34f), new Vector3(l * w * 0.46f, alto * 0.3f, fondo * 0.34f) }, 0.012f, 6);
            }
            else if (tipo == "uve")
            {
                float h = alto * 0.5f, y = alto - h * 0.5f - 0.1f, ang = 28f;
                float lado = w / Mathf.Cos(ang * Mathf.Deg2Rad) * 0.5f;
                c.Cilindro(piso, new Vector3(0f, 0.15f, 0f), 0.6f, 0.3f, default, 14);
                c.Cilindro(fierro, new Vector3(0f, (alto - h * 0.3f) * 0.5f, 0f), 0.24f, alto - h * 0.3f, default, 14);
                for (int s = -1; s <= 1; s += 2)
                    using (c.Grupo(new Vector3(s * w * 0.25f, 0f, 0f), new Vector3(0f, s * ang, 0f)))
                    {
                        Pano(c, new Vector3(0f, y, 0f), lado - 0.1f, h, arte + s + 1);
                        c.Tubo(fierro, new[] { new Vector3(-s * lado * 0.45f, y, -0.05f), new Vector3(s * lado * 0.4f, y, -0.05f) }, 0.08f, 8);
                    }
                Chato(c, fierro, new Vector3(0f, y, -fondo * 0.12f), new Vector3(0.6f, 0.2f, fondo * 0.55f));
                Focos(c, alto - 0.2f, w * 0.7f, focos, 0.1f);
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), 0.3f, alto);
                c.ColisionCaja(new Vector3(0f, y, 0f), new Vector3(w, h, 0.5f));
            }
            else if (tipo == "rasante")
            {
                int n = f.I("panos", 3); float cada = w / n, h = alto - 0.5f;
                for (int i = 0; i < n; i++) Pano(c, new Vector3(-w * 0.5f + cada * (i + 0.5f), 0.4f + h * 0.5f, 0f), cada - 0.2f, h - 0.1f, arte + i);
                for (int i = 0; i <= n; i++)
                {
                    float x = -w * 0.5f + cada * i;
                    Chato(c, "madera_oscura", new Vector3(x, alto * 0.5f, -0.09f), new Vector3(0.14f, alto, 0.12f));
                    c.Tubo("madera_oscura", new[] { new Vector3(x, alto * 0.72f, -0.12f), new Vector3(x, 0.05f, -fondo + 0.15f) }, 0.055f, 5);
                    c.Caja(piso, new Vector3(x, 0.08f, -fondo + 0.15f), new Vector3(0.3f, 0.16f, 0.3f), 0f);
                }
                Chato(c, "madera_oscura", new Vector3(0f, 0.4f, -0.05f), new Vector3(w, 0.1f, 0.1f));
                c.ColisionCaja(new Vector3(0f, alto * 0.5f, -0.05f), new Vector3(w, alto, 0.2f));
            }
            else if (tipo == "totem")
            {
                c.Caja(piso, new Vector3(0f, 0.15f, 0f), new Vector3(w * 1.25f, 0.3f, fondo), 0.05f);
                c.Extrusion(fierro, new Vector3(0f, 0f, 0f), new[] { new Vector2(-w * 0.4f, 0.25f), new Vector2(w * 0.4f, 0.25f), new Vector2(w * 0.5f, alto * 0.86f), new Vector2(w * 0.3f, alto), new Vector2(-w * 0.5f, alto * 0.94f) }, fondo * 0.5f, default, 0.03f);
                using (c.Detalle())
                    for (int i = 0; i < 5; i++)
                        Chato(c, i == 0 ? tinta : papel, new Vector3(0f, alto * (0.78f - 0.13f * i), fondo * 0.26f), new Vector3(w * (i == 0 ? 0.7f : 0.6f), alto * (i == 0 ? 0.13f : 0.075f), 0.025f));
                c.Cilindro("luz_ambar", new Vector3(0f, alto * 0.91f, fondo * 0.26f), w * 0.14f, 0.02f, new Vector3(90f, 0f, 0f), 14);
            }
            else // portico sobre calzada
            {
                float h = alto * 0.32f, yb = alto - h - 0.2f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.2f);
                    c.Caja("hormigon", new Vector3(x, 0.2f, 0f), new Vector3(0.6f, 0.4f, 0.8f), 0.05f);
                    c.Cilindro(fierro, new Vector3(x, alto * 0.5f, 0f), 0.16f, alto - 0.1f, default, 12);
                    c.ColisionCaja(new Vector3(x, alto * 0.5f, 0f), new Vector3(0.45f, alto, 0.6f));
                }
                for (int k = 0; k < 2; k++) Chato(c, fierro, new Vector3(0f, yb + k * (h + 0.05f)), new Vector3(w - 0.2f, 0.16f, 0.16f));
                using (c.Detalle())
                    for (int i = 0; i < 8; i++)
                    {
                        float x0 = -w * 0.5f + 0.2f + (w - 0.4f) * i / 8f, x1 = x0 + (w - 0.4f) / 8f;
                        c.Tubo(fierro, new[] { new Vector3(x0, i % 2 == 0 ? yb : yb + h, -0.05f), new Vector3(x1, i % 2 == 0 ? yb + h : yb, -0.05f) }, 0.035f, 4);
                    }
                Pano(c, new Vector3(-w * 0.18f, yb + h * 0.5f, 0.12f), w * 0.4f, h * 0.95f, arte);
                Pano(c, new Vector3(w * 0.24f, yb + h * 0.5f, 0.12f), w * 0.3f, h * 0.95f, arte + 1);
                c.ColisionCaja(new Vector3(0f, yb + h * 0.5f, 0f), new Vector3(w, h + 0.2f, 0.3f));
            }
        }
    }
}
