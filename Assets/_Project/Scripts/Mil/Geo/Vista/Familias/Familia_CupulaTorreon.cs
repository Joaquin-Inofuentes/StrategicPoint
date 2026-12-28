using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Remates urbanos: cúpulas, torres reloj, campanarios. E: tipo (cupula|reloj|campanario|torreon|cebolla|templete|espadana|aguja|observatorio|mansarda)
    [FamiliaMil("cupula_torreon", "urbano_modular")]
    public sealed class Familia_CupulaTorreon : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cupula"), muro = c.Mat("m1", "yeso"), piedra = c.Mat("m2", "piedra"), techo = c.Mat("m3", "pintura_verde");
            float an = f.Ancho, al = f.Alto, r = an * 0.5f;
            // Cuarto material: hierro, salvo donde ya lo ocupan la luz, el bronce o el vidrio.
            string hierro = tipo == "reloj" ? "luz_ambar" : tipo == "campanario" || tipo == "espadana" ? "oxido" : tipo == "mansarda" || tipo == "cupula" ? "vidrio" : "acero_oscuro";

            // Prisma de base cuadrada con cornisa.
            void Cuerpo(float y, float lado, float alto)
            {
                c.Caja(muro, new Vector3(0f, y + alto * 0.5f, 0f), new Vector3(lado, alto, lado), 0.05f);
                c.Caja(piedra, new Vector3(0f, y + alto, 0f), new Vector3(lado + 0.25f, 0.18f, lado + 0.25f), 0.05f);
            }
            // Vanos oscuros en las cuatro caras.
            void Vanos(float y, float lado, float ancho, float alto)
            {
                for (int i = 0; i < 4; i++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                    using (c.Detalle())
                    {
                        c.Caja(tipo == "reloj" ? techo : hierro, new Vector3(0f, y, lado * 0.5f), new Vector3(ancho, alto, 0.06f), 0.01f);
                        c.Arco(piedra, new Vector3(0f, y + alto * 0.5f, lado * 0.5f + 0.02f), ancho, ancho * 0.5f, 0.1f, 0.1f, default, 8);
                    }
            }
            void Pincho(float y, float h)
            {
                c.Tubo(tipo == "reloj" ? techo : hierro, new[] { new Vector3(0f, y - 0.1f, 0f), new Vector3(0f, y + h, 0f) }, 0.035f, 6);
                using (c.Detalle()) c.Esfera(tipo == "reloj" ? techo : hierro, new Vector3(0f, y + h * 0.4f, 0f), Vector3.one * 0.1f, default, 8);
            }
            Vector2[] Domo(float radio, float alto)
            {
                var p = new Vector2[9];
                for (int i = 0; i < 9; i++) { float a = Mathf.PI * 0.5f * i / 8f; p[i] = new Vector2(i == 8 ? 0f : Mathf.Cos(a) * radio, Mathf.Sin(a) * alto); }
                return p;
            }

            if (tipo == "cupula")
            {
                float h = al * 0.34f;
                c.Cilindro(piedra, new Vector3(0f, 0.2f, 0f), r, 0.4f, default, 8);
                c.Cilindro(muro, new Vector3(0f, 0.4f + h * 0.5f, 0f), r * 0.86f, h, default, 8);
                for (int i = 0; i < 8; i++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 45f + 22.5f, 0f)))
                    using (c.Detalle()) c.Caja("vidrio", new Vector3(0f, 0.4f + h * 0.5f, r * 0.795f), new Vector3(r * 0.25f, h * 0.65f, 0.05f), 0.01f);
                c.Cilindro(piedra, new Vector3(0f, 0.45f + h, 0f), r * 0.95f, 0.2f, default, 16);
                float yd = 0.55f + h, hd = al * 0.38f;
                c.Revolucion(techo, new Vector3(0f, yd, 0f), Domo(r * 0.88f, hd), default, 20);
                for (int i = 0; i < 8; i++)
                {
                    var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward;
                    var p = new Vector3[7];
                    for (int k = 0; k < 7; k++) { float a = Mathf.PI * 0.47f * k / 6f; p[k] = d * Mathf.Cos(a) * r * 0.89f + Vector3.up * (yd + Mathf.Sin(a) * hd); }
                    using (c.Detalle()) c.Tubo(piedra, p, 0.05f, 5);
                }
                c.Cilindro(muro, new Vector3(0f, yd + hd + 0.25f, 0f), r * 0.2f, 0.6f, default, 8);
                c.Cupula(techo, new Vector3(0f, yd + hd + 0.53f, 0f), r * 0.26f, r * 0.28f, default, 10);
                Pincho(yd + hd + 0.53f + r * 0.28f, al * 0.08f);
            }
            else if (tipo == "reloj")
            {
                float h1 = al * 0.42f, h2 = al * 0.24f;
                Cuerpo(0f, an, h1);
                Cuerpo(h1, an * 0.88f, h2);
                Vanos(h1 * 0.55f, an, an * 0.28f, h1 * 0.3f);
                float yc = h1 + h2 * 0.5f, z = an * 0.44f;
                for (int i = 0; i < 4; i++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                    {
                        c.Cilindro(piedra, new Vector3(0f, yc, z), an * 0.3f, 0.12f, new Vector3(90f, 0f, 0f), 16);
                        c.Cilindro("luz_ambar", new Vector3(0f, yc, z + 0.05f), an * 0.24f, 0.05f, new Vector3(90f, 0f, 0f), 16);
                        using (c.Detalle())
                        {
                            c.Caja(techo, new Vector3(0f, yc + an * 0.09f, z + 0.09f), new Vector3(0.05f, an * 0.2f, 0.03f), 0.005f);
                            c.Caja(techo, new Vector3(an * 0.06f, yc, z + 0.09f), new Vector3(an * 0.14f, 0.06f, 0.03f), 0.005f);
                        }
                    }
                float yt = h1 + h2;
                c.Tronco(techo, new Vector3(0f, yt + (al - yt) * 0.4f, 0f), an * 0.68f, 0.02f, (al - yt) * 0.8f, new Vector3(0f, 45f, 0f), 4);
                Pincho(yt + (al - yt) * 0.78f, (al - yt) * 0.22f);
            }
            else if (tipo == "campanario")
            {
                float h1 = al * 0.36f, hv = al * 0.26f, x = r - 0.18f;
                Cuerpo(0f, an, h1);
                Vanos(h1 * 0.55f, an, an * 0.2f, h1 * 0.25f);
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) c.Caja(muro, new Vector3(s * x, h1 + hv * 0.5f, t * x), new Vector3(0.36f, hv, 0.36f), 0.04f);
                for (int i = 0; i < 4; i++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 90f, 0f)))
                        c.Arco(piedra, new Vector3(0f, h1 + hv * 0.62f, x), an - 0.72f, hv * 0.3f, 0.12f, 0.36f, default, 10);
                Cuerpo(h1 + hv, an, al * 0.07f);
                float yb = h1 + hv * 0.28f;
                c.Revolucion("oxido", new Vector3(0f, yb, 0f), new[] { new Vector2(an * 0.2f, 0f), new Vector2(an * 0.16f, 0.12f), new Vector2(an * 0.11f, hv * 0.35f), new Vector2(an * 0.07f, hv * 0.45f), new Vector2(0f, hv * 0.48f) }, default, 14);
                c.Caja("oxido", new Vector3(0f, yb + hv * 0.52f, 0f), new Vector3(an - 0.3f, 0.12f, 0.14f), 0.02f);
                float yt = h1 + hv + al * 0.07f;
                c.Tronco(techo, new Vector3(0f, yt + (al - yt) * 0.45f, 0f), r * 1.05f, 0.03f, (al - yt) * 0.9f, default, 8);
                Pincho(yt + (al - yt) * 0.86f, (al - yt) * 0.2f);
            }
            else if (tipo == "torreon")
            {
                float h = al - 0.9f;
                c.Tronco(muro, new Vector3(0f, h * 0.5f, 0f), r * 0.88f, r * 0.76f, h, default, 16);
                c.Toro(piedra, new Vector3(0f, 0.3f, 0f), r * 0.87f, 0.14f, default, 18, 6);
                c.Tronco(piedra, new Vector3(0f, h - 0.15f, 0f), r * 0.76f, r, 0.4f, default, 16);
                c.Cilindro(muro, new Vector3(0f, h + 0.3f, 0f), r, 0.55f, default, 16);
                for (int i = 0; i < 8; i++)
                {
                    var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward;
                    c.Caja(muro, d * (r - 0.14f) + Vector3.up * (h + 0.72f), new Vector3(r * 0.42f, 0.4f, 0.28f), 0.04f, new Vector3(0f, i * 45f, 0f));
                    using (c.Detalle()) if (i % 2 == 0) c.Caja(hierro, d * r * 0.8f + Vector3.up * h * 0.62f, new Vector3(0.14f, 0.6f, 0.16f), 0.02f, new Vector3(0f, i * 45f, 0f));
                }
                c.Tubo(hierro, new[] { new Vector3(0f, h + 0.5f, 0f), new Vector3(0f, h + 2.2f, 0f) }, 0.04f, 6);
                c.Caja(techo, new Vector3(0.38f, h + 1.95f, 0f), new Vector3(0.75f, 0.45f, 0.04f), 0.008f);
                c.ColisionCapsula(new Vector3(0f, (h + 0.9f) * 0.5f, 0f), r * 0.9f, h + 0.9f);
            }
            else if (tipo == "cebolla")
            {
                float h = al * 0.42f;
                c.Cilindro(muro, new Vector3(0f, h * 0.5f, 0f), r * 0.62f, h, default, 12);
                c.Cilindro(piedra, new Vector3(0f, h, 0f), r * 0.75f, 0.22f, default, 16);
                Vanos(h * 0.55f, r * 1.2f, r * 0.3f, h * 0.3f);
                float hb = al * 0.46f;
                c.Revolucion(techo, new Vector3(0f, h + 0.08f, 0f), new[] { new Vector2(r * 0.6f, 0f), new Vector2(r * 0.9f, hb * 0.13f), new Vector2(r, hb * 0.29f), new Vector2(r * 0.92f, hb * 0.45f), new Vector2(r * 0.66f, hb * 0.6f), new Vector2(r * 0.34f, hb * 0.73f), new Vector2(r * 0.13f, hb * 0.86f), new Vector2(0f, hb) }, default, 20);
                Pincho(h + hb, al - h - hb);
                c.ColisionCapsula(new Vector3(0f, al * 0.45f, 0f), r * 0.8f, al * 0.9f);
            }
            else if (tipo == "templete")
            {
                c.Cilindro(piedra, new Vector3(0f, 0.15f, 0f), r, 0.3f, default, 20);
                c.Cilindro(piedra, new Vector3(0f, 0.38f, 0f), r * 0.9f, 0.18f, default, 20);
                float h = al * 0.52f;
                for (int i = 0; i < 8; i++)
                {
                    var d = G.Eje(Vector3.up, i * 45f + 22.5f) * Vector3.forward;
                    c.Tronco(muro, d * r * 0.74f + Vector3.up * (0.45f + h * 0.5f), 0.14f, 0.11f, h, default, 10);
                }
                float yc = 0.45f + h;
                c.Toro(piedra, new Vector3(0f, yc + 0.14f, 0f), r * 0.76f, 0.19f, default, 20, 6);
                c.Revolucion(techo, new Vector3(0f, yc + 0.28f, 0f), Domo(r * 0.82f, al - yc - 0.7f), default, 20);
                Pincho(al - 0.45f, 0.45f);
                c.ColisionCaja(new Vector3(0f, 0.24f, 0f), new Vector3(an * 0.9f, 0.48f, an * 0.9f));
                c.ColisionCaja(new Vector3(0f, (yc + al) * 0.5f, 0f), new Vector3(an * 0.9f, al - yc, an * 0.9f));
            }
            else if (tipo == "espadana")
            {
                float h1 = al * 0.3f, h2 = al * 0.48f, g = f.Fondo;
                c.Caja(muro, new Vector3(0f, h1 * 0.5f, 0f), new Vector3(an, h1, g), 0.04f);
                c.Caja(piedra, new Vector3(0f, h1, 0f), new Vector3(an + 0.2f, 0.16f, g + 0.2f), 0.04f);
                float luz = an * 0.28f;
                for (int i = -1; i <= 1; i++) c.Caja(muro, new Vector3(i * (luz + 0.36f), h1 + h2 * 0.5f, 0f), new Vector3(0.38f, h2, g * 0.85f), 0.04f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (luz * 0.5f + 0.18f);
                    c.Arco(piedra, new Vector3(x, h1 + h2 * 0.65f, 0f), luz - 0.02f, luz * 0.5f, 0.14f, g * 0.9f, default, 10);
                    c.Revolucion("oxido", new Vector3(x, h1 + h2 * 0.36f, 0f), new[] { new Vector2(luz * 0.36f, 0f), new Vector2(luz * 0.27f, 0.12f), new Vector2(luz * 0.18f, 0.45f), new Vector2(0f, 0.55f) }, default, 12);
                    c.Tubo("oxido", new[] { new Vector3(x, h1 + h2 * 0.36f + 0.5f, 0f), new Vector3(x, h1 + h2 * 0.65f + 0.1f, 0f) }, 0.04f, 6);
                    c.Caja("oxido", new Vector3(x, h1 + h2 * 0.65f, 0f), new Vector3(luz + 0.05f, 0.09f, 0.12f), 0.02f);
                }
                float yt = h1 + h2;
                c.Caja(piedra, new Vector3(0f, yt + 0.06f, 0f), new Vector3(an * 0.92f, 0.16f, g + 0.1f), 0.04f);
                c.Extrusion(muro, new Vector3(0f, yt + 0.12f, 0f), new[] { new Vector2(-an * 0.42f, 0f), new Vector2(an * 0.42f, 0f), new Vector2(an * 0.12f, (al - yt) * 0.6f), new Vector2(0f, al - yt - 0.12f), new Vector2(-an * 0.12f, (al - yt) * 0.6f) }, g * 0.7f);
                c.Caja(hierro, new Vector3(0f, al + 0.25f, 0f), new Vector3(0.08f, 0.6f, 0.08f), 0.01f);
                c.Caja(hierro, new Vector3(0f, al + 0.34f, 0f), new Vector3(0.34f, 0.08f, 0.08f), 0.01f);
                c.ColisionCaja(new Vector3(0f, al * 0.5f, 0f), new Vector3(an, al, g));
            }
            else if (tipo == "aguja")
            {
                float h = al * 0.34f;
                Cuerpo(0f, an * 0.8f, h);
                Vanos(h * 0.55f, an * 0.8f, an * 0.22f, h * 0.4f);
                c.Tronco(techo, new Vector3(0f, h + (al - h) * 0.5f, 0f), an * 0.42f, 0.02f, al - h, default, 8);
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2)
                    {
                        var p = new Vector3(s * an * 0.4f, h, t * an * 0.4f);
                        c.Caja(piedra, p + Vector3.up * 0.55f, new Vector3(0.34f, 1.1f, 0.34f), 0.04f);
                        c.Tronco(techo, p + Vector3.up * 1.7f, 0.24f, 0.01f, 1.2f, new Vector3(0f, 45f, 0f), 4);
                    }
                Pincho(al - 0.15f, al * 0.08f);
            }
            else if (tipo == "observatorio")
            {
                float h = al - r * 0.98f;
                c.Cilindro(muro, new Vector3(0f, h * 0.5f, 0f), r * 0.92f, h, default, 20);
                c.Cilindro(piedra, new Vector3(0f, h, 0f), r, 0.22f, default, 22);
                c.Cupula(techo, new Vector3(0f, h + 0.08f, 0f), r * 0.93f, r * 0.9f, default, 22);
                // Ranura con el telescopio asomando.
                var p = new Vector3[8];
                for (int k = 0; k < 8; k++) { float a = Mathf.PI * 0.5f * k / 7f; p[k] = new Vector3(0f, h + 0.08f + Mathf.Sin(a) * r * 0.91f, Mathf.Cos(a) * r * 0.94f); }
                c.Barrido(hierro, new[] { new Vector2(-r * 0.14f, -0.04f), new Vector2(r * 0.14f, -0.04f), new Vector2(r * 0.14f, 0.05f), new Vector2(-r * 0.14f, 0.05f) }, p);
                c.Tubo(piedra, new[] { new Vector3(0f, h + r * 0.35f, r * 0.5f), new Vector3(0f, h + r * 0.95f, r * 1.3f) }, r * 0.11f, 12);
                c.Caja(hierro, new Vector3(0f, 0.95f, r * 0.9f), new Vector3(0.9f, 1.9f, 0.12f), 0.02f);
                for (int i = 0; i < 6; i++)
                    using (c.Grupo(Vector3.zero, new Vector3(0f, i * 60f + 30f, 0f)))
                    using (c.Detalle()) c.Caja(piedra, new Vector3(0f, h * 0.5f, r * 0.91f), new Vector3(0.18f, h, 0.1f), 0.02f);
                c.ColisionCapsula(new Vector3(0f, al * 0.5f, 0f), r * 0.95f, al);
            }
            else // mansarda francesa sobre ático, planta rectangular
            {
                float fo = f.Fondo, h = al * 0.26f, hm = al * 0.52f;
                c.Caja(muro, new Vector3(0f, h * 0.5f, 0f), new Vector3(an, h, fo), 0.04f);
                c.Caja(piedra, new Vector3(0f, h, 0f), new Vector3(an + 0.3f, 0.2f, fo + 0.3f), 0.05f);
                Vector3[] Anillo(float y, float a, float b) => new[] { new Vector3(-a, y, -b), new Vector3(a, y, -b), new Vector3(a, y, b), new Vector3(-a, y, b) };
                c.Loft(techo, new[] { Anillo(h + 0.05f, r, fo * 0.5f), Anillo(h + hm * 0.55f, r * 0.9f, fo * 0.42f), Anillo(h + hm, r * 0.7f, fo * 0.27f) });
                c.Caja(piedra, new Vector3(0f, h + hm + 0.05f, 0f), new Vector3(an * 0.73f, 0.14f, fo * 0.58f), 0.04f);
                for (int i = -1; i <= 1; i++)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var p = new Vector3(i * an * 0.28f, h + 0.1f, s * (fo * 0.5f - 0.2f));
                        c.Caja(muro, p + new Vector3(0f, hm * 0.22f, 0f), new Vector3(an * 0.15f, hm * 0.44f, 0.45f), 0.03f);
                        using (c.Detalle()) c.Caja("vidrio", p + new Vector3(0f, hm * 0.22f, s * 0.23f), new Vector3(an * 0.09f, hm * 0.3f, 0.05f), 0.01f);
                        c.Extrusion(piedra, p + new Vector3(0f, hm * 0.44f, 0f), new[] { new Vector2(-an * 0.1f, 0f), new Vector2(an * 0.1f, 0f), new Vector2(0f, hm * 0.18f) }, 0.55f);
                    }
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(muro, new Vector3(s * an * 0.3f, h + hm + (al - h - hm) * 0.5f, 0f), new Vector3(0.45f, al - h - hm, 0.35f), 0.03f);
                    c.Caja(piedra, new Vector3(s * an * 0.3f, al, 0f), new Vector3(0.58f, 0.1f, 0.48f), 0.02f);
                }
            }
        }
    }
}
