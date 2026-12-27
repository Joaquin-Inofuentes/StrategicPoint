using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Molinos y bombas de agua. E: tipo (aerobomba|tanque|holandes|poste|torre|noria|manual|aerogenerador|balancin|ruina|gemelo)
    [FamiliaMil("molino", "rural")]
    public sealed class Familia_Molino : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "aerobomba");
            float H = f.Alto;
            // Cada tipo usa como máximo 4 materiales: los que sobran se funden entre sí.
            string ac = "acero", osc = "acero_oscuro", mad = "madera", madO = "madera_oscura", pie = "piedra", ox = "oxido";
            string vid = "vidrio", pie2 = "piedra_oscura";
            if (tipo == "tanque") { madO = mad; osc = ox; }
            if (tipo == "holandes") { mad = madO; vid = pie; }
            if (tipo == "poste") vid = pie;
            if (tipo == "torre") { mad = madO; pie2 = pie; }
            if (tipo == "noria") { mad = madO; vid = "agua"; }

            // Torre reticulada de 4 patas, de base 'ab' a tope 'at', centrada en o.
            void Torre(Vector3 o, float h, float ab, float at, string mat, float g, int pisos)
            {
                Vector3 E(int i, float t) { float a = Mathf.Lerp(ab, at, t); return o + new Vector3((i == 0 || i == 3 ? -a : a), t * h, (i < 2 ? -a : a)); }
                for (int i = 0; i < 4; i++) c.Tubo(mat, new[] { E(i, 0f), E(i, 1f) }, g, 5);
                for (int p = 0; p < pisos; p++)
                {
                    float t0 = p / (float)pisos, t1 = (p + 1) / (float)pisos;
                    using (c.Detalle())
                        for (int i = 0; i < 4; i++)
                        {
                            c.Tubo(mat, new[] { E(i, t1), E((i + 1) % 4, t1) }, g * 0.55f, 4);
                            c.Tubo(mat, new[] { E(i, t0), E((i + 1) % 4, t1) }, g * 0.45f, 3);
                        }
                }
            }
            // Rueda multipala mirando a +Z, con cola hacia atrás.
            void Rueda(Vector3 o, float rad, int palas, bool cola = true)
            {
                c.Cilindro(osc, o + new Vector3(0f, 0f, -0.15f), rad * 0.13f, 0.55f, new Vector3(90f, 0f, 0f), 10);
                c.Toro(osc, o + new Vector3(0f, 0f, 0.12f), rad * 0.95f, 0.03f, new Vector3(90f, 0f, 0f), 20, 4);
                c.Toro(osc, o + new Vector3(0f, 0f, 0.12f), rad * 0.45f, 0.025f, new Vector3(90f, 0f, 0f), 14, 4);
                for (int i = 0; i < palas; i++)
                    using (c.Grupo(o + new Vector3(0f, 0f, 0.12f), new Vector3(0f, 0f, i * 360f / palas)))
                    {
                        c.Caja(ac, new Vector3(0f, rad * 0.68f, 0f), new Vector3(rad * 3.6f / palas, rad * 0.66f, 0.025f), 0.006f, new Vector3(0f, 24f, 0f));
                        using (c.Detalle()) c.Tubo(osc, new[] { Vector3.zero, Vector3.up * rad * 0.96f }, 0.018f, 3);
                    }
                if (cola)
                {
                    c.Tubo(osc, new[] { o + new Vector3(0f, 0f, -0.3f), o + new Vector3(0f, 0f, -rad * 1.35f) }, 0.045f, 6);
                    c.Extrusion(ox, o + new Vector3(0f, 0f, -rad * 1.35f), new[] { new Vector2(-rad * 0.45f, -rad * 0.22f), new Vector2(rad * 0.35f, -rad * 0.38f), new Vector2(rad * 0.35f, rad * 0.38f), new Vector2(-rad * 0.45f, rad * 0.22f) }, 0.04f, new Vector3(0f, 90f, 0f), 0f);
                }
            }
            // Cuatro aspas de molino clásico, mirando a +Z.
            void Aspas(Vector3 o, float largo, float giro)
            {
                c.Cilindro(madO, o + new Vector3(0f, 0f, -0.25f), 0.18f, 0.8f, new Vector3(90f, 0f, 0f), 10);
                for (int i = 0; i < 4; i++)
                    using (c.Grupo(o + new Vector3(0f, 0f, 0.12f), new Vector3(0f, 0f, i * 90f + giro)))
                    {
                        c.Caja(madO, new Vector3(0f, largo * 0.5f, 0f), new Vector3(0.14f, largo, 0.1f), 0.015f);
                        c.Caja("lona", new Vector3(largo * 0.14f, largo * 0.62f, -0.03f), new Vector3(largo * 0.22f, largo * 0.7f, 0.025f), 0.005f);
                        using (c.Detalle())
                            for (int k = 0; k < 5; k++) c.Caja(mad, new Vector3(largo * 0.14f, largo * (0.3f + 0.16f * k), 0.01f), new Vector3(largo * 0.25f, 0.045f, 0.03f), 0.006f);
                    }
            }
            void Puerta(float z, float h, float ancho = 0.9f)
            {
                c.Caja(madO, new Vector3(0f, h * 0.5f, z), new Vector3(ancho, h, 0.16f), 0.02f);
                using (c.Detalle()) c.Caja(pie, new Vector3(0f, h + 0.08f, z), new Vector3(ancho + 0.3f, 0.16f, 0.24f), 0.02f);
            }

            switch (tipo)
            {
                case "aerobomba":
                    {
                        float rad = f.Ancho * 0.5f, ht = H - rad;
                        Torre(Vector3.zero, ht - 0.1f, rad * 0.75f, 0.18f, osc, 0.05f, 4);
                        c.Tubo(ox, new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, ht, 0f) }, 0.05f, 8);
                        c.Cilindro("hormigon", new Vector3(0f, 0.12f, 0f), 0.35f, 0.24f, default, 12);
                        Rueda(new Vector3(0f, ht, 0.35f), rad, 16);
                        c.Caja(osc, new Vector3(0f, ht - 0.08f, 0.1f), new Vector3(0.4f, 0.22f, 0.55f), 0.04f);
                        c.ColisionCaja(new Vector3(0f, ht * 0.5f, 0f), new Vector3(rad, ht, rad));
                    }
                    break;
                case "tanque":
                    {
                        const float ht = 5.2f;
                        Torre(new Vector3(-1.5f, 0f, 0f), ht, 0.9f, 0.16f, mad, 0.07f, 3);
                        Rueda(new Vector3(-1.5f, ht + 0.1f, 0.35f), 1.1f, 12);
                        c.Caja(madO, new Vector3(-1.5f, ht, 0.05f), new Vector3(0.35f, 0.25f, 0.55f), 0.04f);
                        c.Cilindro(ac, new Vector3(1.4f, 0.55f, 0f), 1.45f, 1.1f, default, 20, 0.05f);
                        c.Cilindro("agua", new Vector3(1.4f, 1.09f, 0f), 1.34f, 0.04f, default, 20);
                        using (c.Detalle()) { foreach (float y in new[] { 0.3f, 0.75f }) c.Toro(osc, new Vector3(1.4f, y, 0f), 1.46f, 0.035f, default, 20, 4); c.Toro(osc, new Vector3(1.4f, 1.1f, 0f), 1.42f, 0.06f, default, 20, 5); }
                        c.Tubo(ox, new[] { new Vector3(-1.5f, ht, 0f), new Vector3(-1.5f, 0.3f, 0f), new Vector3(-0.9f, 1.4f, 0f), new Vector3(0.3f, 1.3f, 0f) }, 0.07f, 8);
                        c.ColisionCaja(new Vector3(-1.5f, ht * 0.5f, 0f), new Vector3(1.4f, ht, 1.4f));
                        c.ColisionCapsula(new Vector3(1.4f, 0.55f, 0f), 1.45f, 1.1f);
                    }
                    break;
                case "holandes":
                    {
                        float hc = H * 0.62f;
                        c.Tronco("yeso", new Vector3(0f, hc * 0.5f, 0f), 2.4f, 1.55f, hc, default, 14);
                        c.Cilindro(pie, new Vector3(0f, 0.25f, 0f), 2.55f, 0.5f, default, 14);
                        c.Revolucion(madO, new Vector3(0f, hc - 0.05f, 0f), new[] { new Vector2(1.85f, 0f), new Vector2(1.75f, 0.5f), new Vector2(1.2f, 1.25f), new Vector2(0f, 1.9f) }, default, 14);
                        Puerta(2.3f, 1.8f);
                        using (c.Detalle())
                        {
                            foreach (float y in new[] { 0.45f, 0.72f }) c.Caja(vid, new Vector3(0f, hc * y, Mathf.Lerp(2.4f, 1.55f, y)), new Vector3(0.45f, 0.55f, 0.2f), 0.03f);
                            c.Toro(madO, new Vector3(0f, hc * 0.3f, 0f), Mathf.Lerp(2.4f, 1.55f, 0.3f) + 0.08f, 0.1f, default, 18, 5);
                        }
                        Aspas(new Vector3(0f, hc + 0.55f, 2.05f), H - hc - 0.55f, 45f);
                        c.ColisionCapsula(new Vector3(0f, H * 0.4f, 0f), 2.4f, H * 0.8f);
                    }
                    break;
                case "poste":
                    {
                        c.Cilindro(madO, new Vector3(0f, 1.4f, 0f), 0.32f, 2.8f, default, 10);
                        foreach (var d in new[] { new Vector3(1.8f, 0f, 0f), new Vector3(-1.8f, 0f, 0f), new Vector3(0f, 0f, 1.8f), new Vector3(0f, 0f, -1.8f) })
                        {
                            c.Tubo(madO, new[] { d + Vector3.up * 0.3f, new Vector3(0f, 2.1f, 0f) }, 0.12f, 6);
                            c.Caja(pie, d + Vector3.up * 0.18f, new Vector3(0.6f, 0.36f, 0.6f), 0.06f);
                        }
                        c.Caja(mad, new Vector3(0f, 4f, 0f), new Vector3(2.8f, 2.7f, 3.2f), 0.05f);
                        c.Extrusion(madO, new Vector3(0f, 5.3f, 0f), new[] { new Vector2(-1.65f, 0f), new Vector2(1.65f, 0f), new Vector2(0f, 1.4f) }, 3.5f, default, 0.04f);
                        c.Escalera(mad, new Vector3(0f, 0f, -3f), 0.8f, 2.7f, 1.5f, 9);
                        using (c.Detalle()) { c.Caja(madO, new Vector3(0f, 3.6f, -1.62f), new Vector3(0.8f, 1.6f, 0.08f), 0.02f); c.Caja(vid, new Vector3(1.41f, 4.2f, 0f), new Vector3(0.08f, 0.6f, 0.6f), 0.02f); }
                        Aspas(new Vector3(0f, 4.9f, 1.95f), 3.8f, 25f);
                        c.ColisionCaja(new Vector3(0f, 4.2f, 0f), new Vector3(2.8f, 3.1f, 3.2f));
                        c.ColisionCapsula(new Vector3(0f, 1.4f, 0f), 0.35f, 2.8f);
                    }
                    break;
                case "torre":
                    {
                        float hc = H * 0.72f;
                        c.Cilindro(pie, new Vector3(0f, hc * 0.5f, 0f), 2f, hc, default, 16, 0.08f);
                        c.Cilindro(pie2, new Vector3(0f, hc + 0.1f, 0f), 2.15f, 0.3f, default, 16);
                        c.Tronco(ox, new Vector3(0f, hc + 0.25f + (H - hc) * 0.3f, 0f), 2.05f, 0.1f, (H - hc) * 0.6f, default, 16);
                        Puerta(1.95f, 2f);
                        using (c.Detalle())
                            foreach (float a in new[] { 70f, 180f, 290f })
                                using (c.Grupo(Vector3.zero, new Vector3(0f, a, 0f))) c.Caja(madO, new Vector3(0f, hc * 0.68f, 1.97f), new Vector3(0.6f, 0.75f, 0.14f), 0.02f);
                        Aspas(new Vector3(0f, hc - 0.4f, 2.45f), hc * 0.66f, 12f);
                        c.ColisionCapsula(new Vector3(0f, H * 0.45f, 0f), 2f, H * 0.9f);
                    }
                    break;
                case "noria":
                    {
                        // Molino de agua: casa de piedra y rueda de paletas al costado.
                        c.Caja(pie, new Vector3(-1f, 1.6f, 0f), new Vector3(4f, 3.2f, 3.6f), 0.08f);
                        c.Extrusion(ox, new Vector3(-1f, 3.15f, 0f), new[] { new Vector2(-2.3f, 0f), new Vector2(2.3f, 0f), new Vector2(0f, 1.8f) }, 4f, default, 0.04f);
                        using (c.Grupo(new Vector3(0f, 0f, 0f), default)) Puerta(1.8f, 1.8f);
                        using (c.Detalle()) foreach (float x in new[] { -2.2f, -1f }) c.Caja(vid, new Vector3(x, 2.3f, 1.8f), new Vector3(0.5f, 0.6f, 0.08f), 0.02f);
                        var o = new Vector3(1.75f, 1.9f, 0f);
                        c.Cilindro(madO, o + new Vector3(-0.3f, 0f, 0f), 0.2f, 1.2f, new Vector3(0f, 0f, 90f), 10);
                        foreach (float x in new[] { -0.3f, 0.3f }) c.Toro(madO, o + new Vector3(x, 0f, 0f), 1.75f, 0.09f, new Vector3(0f, 0f, 90f), 20, 5);
                        for (int i = 0; i < 12; i++)
                            using (c.Grupo(o, new Vector3(i * 30f, 0f, 0f)))
                            {
                                c.Caja(mad, new Vector3(0f, 1.75f, 0f), new Vector3(0.75f, 0.45f, 0.06f), 0.012f);
                                using (c.Detalle()) c.Caja(madO, new Vector3(0f, 0.85f, 0f), new Vector3(0.09f, 1.75f, 0.09f), 0.012f);
                            }
                        c.Caja("agua", new Vector3(1.75f, 0.06f, 0f), new Vector3(1.3f, 0.12f, 4.6f), 0.02f);
                    }
                    break;
                case "manual":
                    {
                        c.Caja("hormigon", new Vector3(0f, 0.1f, 0f), new Vector3(1.4f, 0.2f, 1f), 0.04f);
                        c.Revolucion(osc, new Vector3(-0.25f, 0.2f, 0f), new[] { new Vector2(0.2f, 0f), new Vector2(0.11f, 0.12f), new Vector2(0.11f, 0.85f), new Vector2(0.16f, 0.9f), new Vector2(0.16f, 1.2f), new Vector2(0.09f, 1.3f), new Vector2(0f, 1.36f) }, default, 12);
                        c.Tubo(osc, new[] { new Vector3(-0.2f, 1.15f, 0f), new Vector3(0.15f, 1.15f, 0f), new Vector3(0.28f, 1.02f, 0f) }, 0.055f, 8);
                        c.Tubo(ox, new[] { new Vector3(-0.3f, 1.4f, 0f), new Vector3(-0.55f, 1.6f, 0f), new Vector3(-1f, 1.35f, 0f), new Vector3(-1.15f, 0.95f, 0f) }, 0.04f, 8);
                        c.Tubo(osc, new[] { new Vector3(-0.25f, 1.45f, 0f), new Vector3(-0.3f, 1.4f, 0f) }, 0.06f, 6);
                        c.Revolucion(ac, new Vector3(0.3f, 0.2f, 0f), new[] { new Vector2(0.001f, 0f), new Vector2(0.17f, 0f), new Vector2(0.22f, 0.36f), new Vector2(0.2f, 0.36f), new Vector2(0.16f, 0.06f), new Vector2(0.001f, 0.06f) }, default, 14);
                        using (c.Detalle()) c.Toro(osc, new Vector3(0.3f, 0.56f, 0f), 0.21f, 0.012f, new Vector3(90f, 0f, 0f), 14, 4, 180f);
                    }
                    break;
                case "aerogenerador":
                    {
                        float ht = H - 1.9f;
                        c.Tronco(ac, new Vector3(0f, ht * 0.5f, 0f), 0.2f, 0.1f, ht, default, 12);
                        c.Cilindro("hormigon", new Vector3(0f, 0.15f, 0f), 0.6f, 0.3f, default, 12);
                        c.CajaRedonda(ac, new Vector3(0f, ht, 0f), new Vector3(0.45f, 0.45f, 1.1f), 0.18f);
                        c.Esfera(osc, new Vector3(0f, ht, 0.62f), new Vector3(0.18f, 0.18f, 0.24f), default, 10);
                        for (int i = 0; i < 3; i++)
                            using (c.Grupo(new Vector3(0f, ht, 0.66f), new Vector3(0f, 0f, i * 120f)))
                                c.Extrusion(ac, Vector3.zero, new[] { new Vector2(-0.08f, 0.1f), new Vector2(0.14f, 0.1f), new Vector2(0.24f, 0.5f), new Vector2(0.05f, 1.9f), new Vector2(-0.04f, 1.9f) }, 0.04f, default, 0f);
                        c.Extrusion(ox, new Vector3(0f, ht + 0.2f, -0.75f), new[] { new Vector2(-0.35f, 0f), new Vector2(0.3f, 0f), new Vector2(-0.35f, 0.6f) }, 0.04f, new Vector3(0f, -90f, 0f), 0f);
                        using (c.Detalle())
                            for (int i = 0; i < 3; i++)
                            {
                                var d = G.Eje(Vector3.up, i * 120f) * Vector3.forward;
                                c.Tubo(osc, new[] { d * 1.6f, new Vector3(0f, ht * 0.65f, 0f) }, 0.015f, 4);
                                c.Caja("hormigon", d * 1.6f + Vector3.up * 0.1f, new Vector3(0.25f, 0.2f, 0.25f), 0.03f);
                            }
                        c.ColisionCapsula(new Vector3(0f, ht * 0.5f, 0f), 0.22f, ht);
                    }
                    break;
                case "balancin":
                    {
                        c.Caja("hormigon", new Vector3(0f, 0.15f, 0f), new Vector3(4.6f, 0.3f, 1.6f), 0.05f);
                        Torre(new Vector3(0.2f, 0.3f, 0f), 2f, 0.55f, 0.1f, osc, 0.07f, 1);
                        using (c.Grupo(new Vector3(0.2f, 2.4f, 0f), new Vector3(0f, 0f, 10f)))
                        {
                            c.Caja(ox, Vector3.zero, new Vector3(3.8f, 0.24f, 0.2f), 0.04f);
                            c.Extrusion(ox, new Vector3(1.9f, -0.1f, 0f), new[] { new Vector2(-0.15f, -0.55f), new Vector2(0.15f, -0.4f), new Vector2(0.28f, 0f), new Vector2(0.15f, 0.45f), new Vector2(-0.15f, 0.55f) }, 0.24f, default, 0.02f);
                        }
                        c.Tubo(osc, new[] { new Vector3(2.2f, 2.5f, 0f), new Vector3(2.2f, 0.3f, 0f) }, 0.035f, 6);
                        c.Cilindro(osc, new Vector3(2.2f, 0.55f, 0f), 0.18f, 0.55f, default, 10);
                        c.Caja("pintura_verde", new Vector3(-1.45f, 0.75f, 0f), new Vector3(1f, 0.9f, 0.9f), 0.1f);
                        foreach (int s in new[] { -1, 1 })
                        {
                            c.Cilindro(osc, new Vector3(-1.45f, 1f, s * 0.52f), 0.45f, 0.12f, new Vector3(90f, 0f, 0f), 14);
                            c.Tubo(osc, new[] { new Vector3(-1.45f, 1.25f, s * 0.55f), new Vector3(-1.65f, 2.05f, s * 0.12f) }, 0.05f, 6);
                        }
                    }
                    break;
                case "ruina":
                    {
                        var r = c.Azar(2);
                        const float R = 2.2f;
                        for (int i = 0; i < 12; i++)
                        {
                            float a = i * 30f, h = 1.6f + 3f * Mathf.Abs(Mathf.Sin((i + 2) * 0.42f)) + r.Azar(-0.3f, 0.3f);
                            if (i == 0) h = 0.3f;
                            using (c.Grupo(G.Eje(Vector3.up, a) * Vector3.forward * R, new Vector3(0f, a, 0f)))
                            {
                                c.Caja(pie, new Vector3(0f, h * 0.5f, 0f), new Vector3(1.22f, h, 0.45f), 0.08f);
                                using (c.Detalle()) c.Caja(pie, new Vector3(r.Azar(-0.25f, 0.25f), h + 0.02f, 0f), new Vector3(0.6f, 0.34f, 0.42f), 0.07f, new Vector3(0f, 0f, r.Azar(-28f, 28f)));
                            }
                        }
                        c.Tubo(madO, new[] { new Vector3(0.4f, 0.1f, 3.6f), new Vector3(-0.3f, 2.5f, 2.1f) }, 0.1f, 6);
                        c.Tubo(madO, new[] { new Vector3(-1.2f, 0.08f, 3.2f), new Vector3(1.4f, 0.12f, 3.7f) }, 0.09f, 6);
                        // Aspa caída contra el muro: lo que delata que la torre era un molino.
                        using (c.Grupo(new Vector3(-1.3f, 0.06f, 3.45f), new Vector3(-28f, 12f, -14f)))
                        {
                            c.Caja(madO, new Vector3(0f, 1.6f, 0f), new Vector3(0.14f, 3.2f, 0.1f), 0.015f);
                            c.Caja("lona", new Vector3(0.45f, 1.95f, -0.03f), new Vector3(0.7f, 2.2f, 0.03f), 0.005f);
                            for (int k = 0; k < 5; k++) c.Caja(madO, new Vector3(0.42f, 0.95f + 0.5f * k, 0.01f), new Vector3(0.82f, 0.07f, 0.05f), 0.008f);
                        }
                        using (c.Detalle()) for (int i = 0; i < 6; i++) c.Roca(pie, new Vector3(r.Azar(-1.8f, 1.8f), 0.15f, r.Azar(2.4f, 3.4f)), Vector3.one * r.Azar(0.18f, 0.35f), i, 0.3f, default, 0.5f, 1);
                        c.ColisionCaja(new Vector3(0f, 1.8f, -R), new Vector3(3.4f, 3.6f, 0.5f));
                        c.ColisionCaja(new Vector3(R, 1.8f, 0f), new Vector3(0.5f, 3.6f, 3.4f));
                        c.ColisionCaja(new Vector3(-R, 1.6f, 0f), new Vector3(0.5f, 3.2f, 3.4f));
                    }
                    break;
            }
        }
    }
}
