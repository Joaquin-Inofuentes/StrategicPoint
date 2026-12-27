using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Casamata de hormigón. E: planta (rect|hex|oct|redonda|trapecio|cuna), techo, extra
    [FamiliaMil("bunker_hormigon", "fortificacion")]
    public sealed class Familia_BunkerHormigon : IFamiliaGeo
    {
        const string H = "hormigon", O = "hormigon_oscuro", M = "acero_oscuro";

        static Vector2[] Planta(string p, float w, float d)
        {
            float a = w * 0.5f, b = d * 0.5f;
            if (p == "hex") return new[] { new Vector2(-a, 0f), new Vector2(-a * 0.5f, b), new Vector2(a * 0.5f, b), new Vector2(a, 0f), new Vector2(a * 0.5f, -b), new Vector2(-a * 0.5f, -b) };
            if (p == "trapecio") return new[] { new Vector2(-a, -b), new Vector2(-a * 0.48f, b), new Vector2(a * 0.48f, b), new Vector2(a, -b) };
            if (p == "cuna") return new[] { new Vector2(-a, -b), new Vector2(-a, b * 0.2f), new Vector2(0f, b), new Vector2(a, b * 0.2f), new Vector2(a, -b) };
            if (p == "oct" || p == "redonda")
            {
                int n = p == "oct" ? 8 : 16;
                var r = new Vector2[n];
                for (int i = 0; i < n; i++)
                {
                    float g = (i + 0.5f) * Mathf.PI * 2f / n;
                    r[i] = new Vector2(-Mathf.Cos(g) * a, Mathf.Sin(g) * b);
                }
                return r;
            }
            return new[] { new Vector2(-a, -b), new Vector2(-a, b), new Vector2(a, b), new Vector2(a, -b) };
        }

        static Vector3[] Anillo(Vector2[] p, float y, float k)
        {
            var r = new Vector3[p.Length];
            for (int i = 0; i < p.Length; i++) r[i] = new Vector3(p[i].x * k, y, p[i].y * k);
            return r;
        }

        static void Prisma(ConstructorGeo c, string mat, Vector2[] p, float y0, float y1, float k0, float k1)
        {
            float b = Mathf.Min(0.06f, (y1 - y0) * 0.3f);
            c.Loft(mat, new[] { Anillo(p, y0, k0), Anillo(p, y1 - b, k1), Anillo(p, y1, k1 * 0.97f) });
        }

        // Cuerpo con tronera corrida: basamento en talud, pilares, dintel y núcleo oscuro.
        static void Cuerpo(ConstructorGeo c, Vector2[] p, float y0, float alto)
        {
            float t0 = y0 + alto * 0.55f, t1 = y0 + alto * 0.76f;
            Prisma(c, H, p, y0, t0, 1.1f, 1f);
            Prisma(c, H, p, t1, y0 + alto, 1f, 0.97f);
            c.Loft(M, new[] { Anillo(p, t0 - 0.05f, 0.8f), Anillo(p, t1 + 0.05f, 0.8f) });
            for (int i = 0; i < p.Length; i++)
            {
                if (p.Length > 8 && i % 2 == 1) continue;
                Vector2 a = p[i], q = p[(i + 1) % p.Length], e = q - a;
                c.Caja(H, new Vector3(a.x * 0.93f, (t0 + t1) * 0.5f, a.y * 0.93f), new Vector3(0.38f, t1 - t0 + 0.04f, 0.38f), 0.04f, new Vector3(0f, -Mathf.Atan2(e.y, e.x) * Mathf.Rad2Deg, 0f));
                if (e.magnitude > 2.6f)
                    c.Caja(H, new Vector3((a.x + q.x) * 0.47f, (t0 + t1) * 0.5f, (a.y + q.y) * 0.47f), new Vector3(0.45f, t1 - t0 + 0.04f, 0.3f), 0.04f, new Vector3(0f, -Mathf.Atan2(e.y, e.x) * Mathf.Rad2Deg, 0f));
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string planta = f.S("planta", "rect"), techo = f.S("techo", "losa"), extra = f.S("extra", "nada");
            float w = f.F("w", 4f), d = f.F("d", 3f), h = f.F("h", 1.8f);
            var p = Planta(planta, w, d);
            var azar = c.Azar(1);
            Cuerpo(c, p, 0f, h);
            float cima = h;

            if (techo == "losa") { Prisma(c, O, p, h, h + 0.32f, 1.14f, 1.12f); cima = h + 0.32f; }
            else if (techo == "doble")
            {
                Prisma(c, O, p, h, h + 0.22f, 1.2f, 1.2f);
                for (int i = 0; i < p.Length; i++) c.Cilindro(H, new Vector3(p[i].x * 0.85f, h + 0.34f, p[i].y * 0.85f), 0.14f, 0.3f, default, 8);
                Prisma(c, O, p, h + 0.44f, h + 0.7f, 1.12f, 1.05f); cima = h + 0.7f;
            }
            else if (techo == "cupula")
            {
                Prisma(c, O, p, h, h + 0.2f, 1.08f, 1.05f);
                c.Cupula(H, new Vector3(0f, h + 0.18f, 0f), Mathf.Min(w, d) * 0.47f, Mathf.Min(w, d) * 0.3f, default, 20);
                cima = h + 0.18f + Mathf.Min(w, d) * 0.3f;
            }
            else if (techo == "inclinado")
            {
                var bajo = Anillo(p, h, 1.1f); var alto = Anillo(p, h + 0.15f, 1.1f);
                for (int i = 0; i < alto.Length; i++) alto[i].y = h + 0.15f + 0.9f * Mathf.InverseLerp(d * 0.55f, -d * 0.55f, alto[i].z);
                c.Loft(O, new[] { bajo, alto }); cima = h + 1.05f;
            }
            else if (techo == "tierra")
            {
                Prisma(c, O, p, h, h + 0.15f, 1.1f, 1.1f);
                c.Roca("musgo", new Vector3(0f, h + 0.3f, -d * 0.05f), new Vector3(w * 0.56f, 0.75f, d * 0.56f), 3, 0.18f, default, 0.7f, 2);
                using (c.Detalle())
                    for (int i = 0; i < 7; i++) c.Roca("musgo", new Vector3(azar.Azar(-0.33f, 0.33f) * w, h + 0.82f, azar.Azar(-0.28f, 0.22f) * d), new Vector3(0.38f, 0.22f, 0.34f), 10 + i, 0.3f, default, 0.8f, 1);
                cima = h + 1f;
            }
            else if (techo == "torre")
            {
                Prisma(c, O, p, h, h + 0.25f, 1.1f, 1.1f);
                using (c.Grupo(new Vector3(-w * 0.14f, h + 0.25f, -d * 0.08f))) Cuerpo(c, Planta("oct", d * 0.65f, d * 0.65f), 0f, 1.15f);
                using (c.Grupo(new Vector3(-w * 0.14f, 0f, -d * 0.08f))) Prisma(c, O, Planta("oct", d * 0.65f, d * 0.65f), h + 1.4f, h + 1.62f, 1.18f, 1.1f);
                cima = h + 0.25f;
            }
            else if (techo == "parapeto")
            {
                Prisma(c, O, p, h, h + 0.16f, 1.07f, 1.07f);
                for (int i = 0; i < p.Length; i++)
                {
                    Vector2 a = p[i] * 0.98f, q = p[(i + 1) % p.Length] * 0.98f, e = q - a;
                    int n = Mathf.Max(1, Mathf.RoundToInt(e.magnitude / 1.1f));
                    for (int k = 0; k < n; k++)
                    {
                        var m = a + e * ((k + 0.5f) / n);
                        c.Caja(H, new Vector3(m.x, h + 0.38f, m.y), new Vector3(e.magnitude / n * 0.68f, 0.46f, 0.26f), 0.04f, new Vector3(0f, -Mathf.Atan2(e.y, e.x) * Mathf.Rad2Deg, 0f));
                    }
                }
                cima = h + 0.16f;
            }

            // Arma asomando por la tronera
            c.Cilindro(M, new Vector3(0f, h * 0.65f, d * 0.5f), 0.05f, d * 0.3f, new Vector3(90f, 0f, 0f), 8);

            if (extra == "periscopio")
            {
                c.Tubo(M, new[] { new Vector3(w * 0.22f, cima - 0.1f, 0f), new Vector3(w * 0.22f, cima + 0.75f, 0f), new Vector3(w * 0.22f, cima + 0.85f, 0.22f) }, 0.07f, 8);
                c.Cilindro(M, new Vector3(-w * 0.22f, cima + 0.12f, -d * 0.15f), 0.38f, 0.26f, default, 14);
            }
            else if (extra == "antena")
            {
                c.Tubo(M, new[] { new Vector3(-w * 0.25f, cima - 0.1f, -d * 0.2f), new Vector3(-w * 0.25f, cima + 2.2f, -d * 0.2f) }, 0.04f, 6);
                for (int i = 0; i < 3; i++) c.Caja(M, new Vector3(-w * 0.25f, cima + 1.3f + i * 0.4f, -d * 0.2f), new Vector3(0.8f - i * 0.2f, 0.04f, 0.04f), 0.005f);
                for (int i = -4; i <= 4; i++) c.Bolsa("lona", new Vector3(i * w * 0.095f, 0.13f + (i & 1) * 0.02f, d * 0.55f + 0.2f), new Vector3(w * 0.1f, 0.3f, 0.4f));
                for (int i = -3; i <= 3; i++) c.Bolsa("lona", new Vector3(i * w * 0.095f, 0.37f, d * 0.55f + 0.2f), new Vector3(w * 0.1f, 0.26f, 0.36f));
            }
            else if (extra == "corredor")
            {
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(H, new Vector3(s * 0.7f, 0f, -d * 0.5f - 0.95f), new[] { new Vector2(-1.1f, 0f), new Vector2(1.1f, 0f), new Vector2(1.1f, h * 0.9f), new Vector2(-1.1f, h * 0.35f) }, 0.28f, new Vector3(0f, -90f, 0f));
                c.Caja(O, new Vector3(0f, h * 0.9f, -d * 0.5f - 0.2f), new Vector3(1.8f, 0.24f, 0.9f));
                c.Caja(M, new Vector3(0f, h * 0.38f, -d * 0.5f - 0.02f), new Vector3(0.95f, h * 0.76f, 0.1f), 0.02f);
            }
            else if (extra == "alas")
            {
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(H, new Vector3(s * (w * 0.5f + 0.9f), 0f, d * 0.45f), new[] { new Vector2(-1.2f, 0f), new Vector2(1.2f, 0f), new Vector2(1.2f, s > 0 ? 0.45f : h * 0.95f), new Vector2(-1.2f, s > 0 ? h * 0.95f : 0.45f) }, 0.35f, new Vector3(0f, -s * 32f, 0f));
                if (planta == "cuna")
                {
                    // frente en punta: una visera pegada a cada cara
                    float ex = w * 0.5f, ez = d * 0.4f, largo = Mathf.Sqrt(ex * ex + ez * ez), ang = Mathf.Atan2(ez, ex) * Mathf.Rad2Deg;
                    for (int s = -1; s <= 1; s += 2)
                        c.Caja(O, new Vector3(s * (ex * 0.5f + ez / largo * 0.12f), h * 0.83f, d * 0.3f + ex / largo * 0.12f), new Vector3(largo * 0.9f, 0.14f, 0.6f), 0.03f, new Vector3(18f, s * ang, 0f));
                }
                else c.Caja(O, new Vector3(0f, h * 0.83f, d * 0.5f + 0.12f), new Vector3(w * 0.8f, 0.14f, 0.6f), 0.03f, new Vector3(18f, 0f, 0f));
                c.Cilindro(M, new Vector3(0f, h * 0.65f, d * 0.5f + 0.65f), 0.09f, 1.4f, new Vector3(90f, 0f, 0f), 10);
                c.Cilindro(M, new Vector3(0f, h * 0.65f, d * 0.5f + 1.4f), 0.13f, 0.25f, new Vector3(90f, 0f, 0f), 10);
            }
            else if (extra == "escalera")
            {
                c.Escalera(O, new Vector3(w * 0.5f + 0.5f, 0f, -0.3f), 0.9f, h, d * 0.9f, 7, new Vector3(0f, 0f, 0f));
                c.Tubo(M, new[] { new Vector3(w * 0.5f + 0.92f, 0.9f, -0.3f - d * 0.45f), new Vector3(w * 0.5f + 0.92f, h + 0.9f, -0.3f + d * 0.45f) }, 0.03f, 6);
                for (int i = 0; i < 3; i++) { float t = i * 0.5f; c.Tubo(M, new[] { new Vector3(w * 0.5f + 0.92f, Mathf.Max(0f, h * t - 0.05f), -0.3f - d * 0.45f + d * 0.9f * t), new Vector3(w * 0.5f + 0.92f, h * t + 0.9f, -0.3f - d * 0.45f + d * 0.9f * t) }, 0.03f, 6); }
            }
            else if (extra == "chimenea")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(M, new Vector3(s * w * 0.27f, cima + 0.2f, -d * 0.18f), 0.12f, 0.8f, default, 10);
                    c.Cupula(M, new Vector3(s * w * 0.27f, cima + 0.62f, -d * 0.18f), 0.22f, 0.14f, default, 10);
                }
            }
            else if (extra == "escotilla")
            {
                c.Toro(M, new Vector3(0f, cima, 0f), 0.55f, 0.08f, default, 18, 6);
                c.Cilindro(M, new Vector3(0f, cima + 0.55f, -0.55f), 0.55f, 0.09f, new Vector3(70f, 0f, 0f), 18);
                c.Tubo(M, new[] { new Vector3(0f, cima, 0f), new Vector3(0f, cima + 0.4f, 0.05f) }, 0.07f, 8);
                c.Cilindro(M, new Vector3(0f, cima + 0.42f, 0.45f), 0.05f, 1f, new Vector3(90f, 0f, 0f), 8);
            }
            c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(w * (planta == "rect" ? 1.04f : 0.85f), h, d));
            if (cima > h) c.ColisionCaja(new Vector3(0f, (h + cima) * 0.5f, 0f), new Vector3(w * 0.8f, cima - h, d * 0.8f));
        }
    }
}
