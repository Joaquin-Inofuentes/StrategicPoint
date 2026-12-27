using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Carpas de campaña. E: tipo (canadiense|muros|tunel|piramidal|domo|toldo|hospital|mando|red|vivac), largo (módulos), extra
    [FamiliaMil("carpa_militar", "rural")]
    public sealed class Familia_CarpaMilitar : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "canadiense"), extra = f.S("extra", "nada");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string tela = c.Mat("m1", "lona"), oscuro = c.Mat("m2", "madera_oscura"), palo = c.Mat("m3", "madera"), cuerda = c.Mat("m4", "arena");

            void Poste(float x, float z, float alto, float r = 0.045f) => c.Cilindro(palo, new Vector3(x, alto * 0.5f, z), r, alto, default, 8);
            void Viento(Vector3 de, Vector3 a)
            {
                using (c.Detalle())
                {
                    c.Tubo(cuerda, new[] { de, a }, 0.014f, 5);
                    c.Tronco(palo, a + Vector3.up * 0.08f, 0.02f, 0.045f, 0.22f, default, 6);
                }
            }
            // Prisma de lona con la sección dada (XY), a lo largo de Z.
            void Prisma(Vector2[] s, float largo, float z = 0f) => c.Extrusion(tela, new Vector3(0f, 0f, z), s, largo, default, 0.04f);
            Vector2[] Casa(float ancho, float muro, float alto) => muro > 0f
                ? new[] { new Vector2(-ancho * 0.5f, 0f), new Vector2(ancho * 0.5f, 0f), new Vector2(ancho * 0.5f, muro), new Vector2(0f, alto), new Vector2(-ancho * 0.5f, muro) }
                : new[] { new Vector2(-ancho * 0.5f, 0f), new Vector2(ancho * 0.5f, 0f), new Vector2(0f, alto) };
            void Puerta(float ancho, float alto, float z) =>
                c.Extrusion(oscuro, new Vector3(0f, 0f, z), new[] { new Vector2(-ancho * 0.5f, 0f), new Vector2(ancho * 0.5f, 0f), new Vector2(ancho * 0.12f, alto), new Vector2(-ancho * 0.12f, alto) }, 0.04f, default, 0.008f);
            void VientosCasa(float ancho, float muro, float largo, int n)
            {
                for (int i = 0; i < n; i++)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = -largo * 0.5f + largo * (i + 0.5f) / n;
                        Viento(new Vector3(s * ancho * 0.5f, Mathf.Max(muro, 0.12f), z), new Vector3(s * (ancho * 0.5f + 0.55f), 0f, z));
                    }
            }
            void Cumbrera(float alto, float largo)
            {
                c.Tubo(palo, new[] { new Vector3(0f, alto, -largo * 0.5f - 0.18f), new Vector3(0f, alto, largo * 0.5f + 0.18f) }, 0.045f, 8);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Poste(0f, s * (largo * 0.5f + 0.1f), alto + 0.14f);
                        Viento(new Vector3(0f, alto, s * (largo * 0.5f + 0.15f)), new Vector3(0f, 0f, s * (largo * 0.5f + 1f)));
                    }
            }

            if (tipo == "canadiense")
            {
                Prisma(Casa(w, 0f, h), d); Puerta(w * 0.5f, h * 0.72f, d * 0.5f + 0.02f); Cumbrera(h, d);
                VientosCasa(w, 0f, d, 3);
                if (extra == "alero")
                {
                    c.Caja(tela, new Vector3(0f, h * 0.82f, d * 0.5f + 0.65f), new Vector3(w * 0.75f, 0.04f, 1.3f), 0.012f, new Vector3(8f, 0f, 0f));
                    for (int s = -1; s <= 1; s += 2) { Poste(s * w * 0.34f, d * 0.5f + 1.22f, h * 0.75f); }
                }
            }
            else if (tipo == "muros")
            {
                float muro = h * 0.5f;
                Prisma(Casa(w, muro, h), d); Puerta(w * 0.36f, muro * 1.35f, d * 0.5f + 0.02f); Cumbrera(h, d);
                VientosCasa(w, muro, d, 3);
                for (int s = -1; s <= 1; s += 2)
                    using (c.Detalle())
                    {
                        c.Tubo(oscuro, new[] { new Vector3(s * (w * 0.5f + 0.02f), muro, -d * 0.5f), new Vector3(s * (w * 0.5f + 0.02f), muro, d * 0.5f) }, 0.035f, 6);
                        for (int i = 0; i < 3; i++) c.Caja(oscuro, new Vector3(s * (w * 0.5f + 0.012f), muro * 0.62f, -d * 0.3f + d * 0.3f * i), new Vector3(0.03f, muro * 0.34f, 0.42f), 0.008f);
                    }
                if (extra == "chimenea")
                {
                    c.Cilindro(c.Mat("m3", "madera") == palo ? oscuro : palo, new Vector3(w * 0.24f, h * 0.98f, -d * 0.25f), 0.09f, h * 0.65f, default, 10);
                    c.Cupula(oscuro, new Vector3(w * 0.24f, h * 1.32f, -d * 0.25f), 0.17f, 0.1f, default, 10);
                }
            }
            else if (tipo == "tunel")
            {
                var s = new Vector2[13];
                for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12f; s[i] = new Vector2(Mathf.Cos(a) * w * 0.5f, Mathf.Sin(a) * h); }
                Prisma(s, d);
                int costillas = f.I("modulos", 4);
                for (int k = 0; k <= costillas; k++)
                {
                    var p = new Vector3[13];
                    for (int i = 0; i <= 12; i++) p[i] = new Vector3(s[i].x * 1.02f, s[i].y * 1.02f, -d * 0.5f + d * k / costillas);
                    c.Tubo(palo, p, 0.05f, 6);
                }
                Puerta(w * 0.38f, h * 0.75f, d * 0.5f + 0.04f);
                if (extra == "porche")
                {
                    Prisma(Casa(w * 0.55f, h * 0.55f, h * 0.78f), 1.4f, d * 0.5f + 0.7f);
                    Puerta(w * 0.3f, h * 0.55f, d * 0.5f + 1.42f);
                }
                using (c.Detalle())
                    for (int i = 0; i < costillas; i++)
                        for (int l = -1; l <= 1; l += 2)
                            c.Caja(oscuro, new Vector3(l * w * 0.44f, h * 0.5f, -d * 0.5f + d * (i + 0.5f) / costillas), new Vector3(0.05f, 0.34f, 0.5f), 0.015f, new Vector3(0f, 0f, l * 32f));
            }
            else if (tipo == "piramidal")
            {
                int lados = f.I("modulos", 4);
                float muro = extra == "muro" ? h * 0.35f : 0.08f, giro = 180f / lados, r = w * 0.5f / Mathf.Cos(Mathf.PI / lados);
                c.Tronco(tela, new Vector3(0f, muro * 0.5f, 0f), r, r, muro, new Vector3(0f, giro, 0f), lados, 0f);
                c.Tronco(tela, new Vector3(0f, muro + (h - muro) * 0.5f, 0f), r * 1.05f, 0.14f, h - muro, new Vector3(0f, giro, 0f), lados, 0f);
                c.Cupula(oscuro, new Vector3(0f, h - 0.06f, 0f), 0.2f, 0.16f, default, 10);
                Poste(0f, 0f, h + 0.45f);
                Puerta(w * 0.3f, muro + (h - muro) * 0.25f, w * 0.5f + 0.02f);
                using (c.Detalle())
                    for (int i = 0; i < lados; i++)
                    {
                        var dir = G.Eje(Vector3.up, i * 360f / lados + giro) * Vector3.forward;
                        c.Tubo(oscuro, new[] { dir * r * 1.05f + Vector3.up * muro, Vector3.up * h }, 0.028f, 5);
                        Viento(dir * r * 1.02f + Vector3.up * muro, dir * (r + 0.7f));
                    }
            }
            else if (tipo == "domo")
            {
                float r = w * 0.5f;
                c.Cupula(tela, Vector3.zero, r, h, default, 20);
                for (int k = 0; k < 3; k++)
                {
                    var p = new Vector3[13]; var q = G.Euler(new Vector3(0f, k * 60f + 30f, 0f));
                    for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12f; p[i] = q * new Vector3(Mathf.Cos(a) * r * 1.02f, Mathf.Sin(a) * h * 1.02f, 0f); }
                    c.Tubo(oscuro, p, 0.03f, 6);
                }
                var tunel = new Vector2[9];
                for (int i = 0; i <= 8; i++) { float a = Mathf.PI * i / 8f; tunel[i] = new Vector2(Mathf.Cos(a) * r * 0.45f, Mathf.Sin(a) * h * 0.62f); }
                Prisma(tunel, r * 0.8f, r * 0.95f);
                Puerta(r * 0.55f, h * 0.45f, r * 1.36f);
                using (c.Detalle())
                    for (int i = 0; i < 6; i++) { var dir = G.Eje(Vector3.up, i * 60f + 30f) * Vector3.forward; Viento(dir * r * 0.75f + Vector3.up * h * 0.65f, dir * (r + 0.5f)); }
            }
            else if (tipo == "toldo")
            {
                int n = f.I("modulos", 2);
                for (int i = 0; i <= n; i++)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = -d * 0.5f + d * i / n;
                        Poste(s * w * 0.5f, z, h * 0.78f, 0.055f);
                        Viento(new Vector3(s * w * 0.5f, h * 0.76f, z), new Vector3(s * (w * 0.5f + 0.7f), 0f, z));
                    }
                c.Extrusion(tela, Vector3.zero, new[] { new Vector2(-w * 0.56f, h * 0.74f), new Vector2(0f, h - 0.05f), new Vector2(w * 0.56f, h * 0.74f), new Vector2(0f, h) }, d + 0.3f, default, 0.01f);
                c.Tubo(palo, new[] { new Vector3(0f, h - 0.04f, -d * 0.5f), new Vector3(0f, h - 0.04f, d * 0.5f) }, 0.045f, 8);
                for (int s = -1; s <= 1; s += 2) Poste(0f, s * d * 0.5f, h - 0.03f);
                if (extra == "cocina")
                {
                    c.Caja(palo, new Vector3(0f, 0.85f, 0f), new Vector3(w * 0.5f, 0.07f, d * 0.6f), 0.02f);
                    for (int i = 0; i < 4; i++) c.Caja(oscuro, new Vector3((i % 2 - 0.5f) * w * 0.42f, 0.42f, (i / 2 - 0.5f) * d * 0.52f), new Vector3(0.08f, 0.84f, 0.08f), 0.015f);
                    c.Cilindro(oscuro, new Vector3(0f, 1.08f, -d * 0.15f), 0.28f, 0.4f, default, 14);
                    c.Cilindro(oscuro, new Vector3(0.1f, 1f, d * 0.15f), 0.18f, 0.24f, default, 12);
                }
            }
            else if (tipo == "hospital")
            {
                float muro = h * 0.55f;
                Prisma(Casa(w, muro, h), d);
                c.Extrusion(tela, Vector3.zero, Casa(w * 0.92f, muro * 0.92f, h * 0.94f), d * 1.75f, new Vector3(0f, 90f, 0f), 0.04f);
                c.Extrusion(palo, new Vector3(0f, 0f, d * 0.5f + 0.02f), Casa(w * 0.34f, muro * 0.95f, muro * 1.15f), 0.05f, default, 0.01f);
                string blanco = cuerda, rojo = oscuro;
                float zc = d * 0.5f + 0.03f;
                c.Cilindro(blanco, new Vector3(0f, h * 0.76f, zc), h * 0.15f, 0.05f, new Vector3(90f, 0f, 0f), 16);
                c.Caja(rojo, new Vector3(0f, h * 0.76f, zc + 0.04f), new Vector3(h * 0.22f, h * 0.07f, 0.03f), 0.008f);
                c.Caja(rojo, new Vector3(0f, h * 0.76f, zc + 0.04f), new Vector3(h * 0.07f, h * 0.22f, 0.03f), 0.008f);
                VientosCasa(w, muro, d, 2);
            }
            else if (tipo == "mando")
            {
                float muro = h * 0.55f;
                Prisma(Casa(w, muro, h), d);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Extrusion(tela, new Vector3(s * w * 0.72f, 0f, -d * 0.1f), Casa(w * 0.48f, muro * 0.7f, muro), d * 0.6f, default, 0.04f);
                    Viento(new Vector3(s * w * 0.95f, muro * 0.7f, -d * 0.1f), new Vector3(s * (w * 0.95f + 0.6f), 0f, -d * 0.1f));
                }
                Puerta(w * 0.4f, muro * 1.25f, d * 0.5f + 0.02f);
                Poste(w * 0.3f, -d * 0.42f, h * 1.8f, 0.035f);
                c.Toro(palo, new Vector3(w * 0.3f, h * 1.65f, -d * 0.42f), 0.22f, 0.018f, default, 10, 5);
                c.Caja(oscuro, new Vector3(w * 0.3f + 0.3f, h * 1.74f, -d * 0.42f), new Vector3(0.55f, 0.32f, 0.025f), 0.006f);
                VientosCasa(w, muro, d, 2);
            }
            else if (tipo == "red")
            {
                // Red de enmascaramiento sobre mástiles, con caídas hasta el suelo.
                var g = new Vector3[7, 7];
                var az = c.Azar(3);
                for (int i = 0; i < 7; i++)
                    for (int j = 0; j < 7; j++)
                    {
                        bool borde = i == 0 || j == 0 || i == 6 || j == 6;
                        float y = borde ? 0.03f : (i % 2 == 1 && j % 2 == 1) ? h : h * 0.74f + az.Azar(-0.1f, 0.1f);
                        g[i, j] = new Vector3((i / 6f - 0.5f) * w, y, (j / 6f - 0.5f) * d);
                    }
                c.Lamina(tela, g);
                for (int i = 1; i < 7; i += 2)
                    for (int j = 1; j < 7; j += 4) Poste(g[i, j].x, g[i, j].z, h + 0.12f, 0.055f);
                using (c.Detalle())
                    for (int k = 0; k < 40; k++)
                    {
                        int i = 1 + az.Next(5), j = 1 + az.Next(5);
                        int di = az.Next(2);   // sobre una arista de la malla (una diagonal quedaría flotando)
                        var p = Vector3.Lerp(g[i, j], g[i + di, j + 1 - di], az.Azar(0f, 1f));
                        c.Bolsa(k % 3 != 0 ? c.Mat("m2", "hoja") : c.Mat("m3", "madera"), p + Vector3.up * 0.03f, new Vector3(0.6f, 0.11f, 0.38f), new Vector3(0f, az.Azar(0f, 180f), 0f));
                    }
            }
            else   // vivac: lona baja a un agua sobre dos palos, con bolsa de dormir
            {
                c.Caja(tela, new Vector3(0f, h * 0.55f, -d * 0.05f), new Vector3(w, 0.035f, Mathf.Sqrt(d * d + h * h * 0.81f)), 0.01f, new Vector3(-Mathf.Atan2(h * 0.9f, d) * Mathf.Rad2Deg, 0f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    Poste(s * w * 0.45f, d * 0.45f - 0.04f, h + 0.08f);
                    // el borde bajo de la lona va estaqueado al suelo
                    Viento(new Vector3(s * w * 0.47f, h * 0.11f, -d * 0.53f), new Vector3(s * w * 0.55f, 0f, -d * 0.53f - 0.2f));
                    Viento(new Vector3(s * w * 0.45f, h, d * 0.45f - 0.04f), new Vector3(s * w * 0.6f, 0f, d * 0.5f + 0.8f));
                    c.Bolsa(oscuro, new Vector3(s * w * 0.22f, 0.1f, 0.1f), new Vector3(d * 0.75f, 0.18f, 0.55f), new Vector3(0f, 90f, 0f));
                    c.Bolsa(cuerda, new Vector3(s * w * 0.22f, 0.18f, d * 0.34f), new Vector3(0.4f, 0.14f, 0.26f));
                }
                c.Tubo(palo, new[] { new Vector3(-w * 0.5f, h, d * 0.41f), new Vector3(w * 0.5f, h, d * 0.41f) }, 0.035f, 8);
                c.CajaRedonda(palo, new Vector3(0f, 0.2f, -d * 0.1f), new Vector3(0.3f, 0.4f, 0.24f), 0.08f);
            }

            if (tipo == "toldo" || tipo == "red") c.ColisionCaja(new Vector3(0f, h * 0.92f, 0f), new Vector3(w, h * 0.16f, d));
            else c.ColisionCaja(new Vector3(0f, h * 0.4f, 0f), new Vector3(w * 0.85f, h * 0.8f, d * 0.95f));
        }
    }
}
