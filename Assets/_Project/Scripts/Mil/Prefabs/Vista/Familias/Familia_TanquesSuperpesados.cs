using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Superpesado multitorreta. E: esquema(frontales|proa_popa|escalonado|gemela|barbetas|linea|fortaleza|flancos|casamata), casco, torreta, secundaria, canon, ruedas, rodaje, faldon, extra, armas.
    [FamiliaMil("tanques_superpesados", "orugas")]
    public sealed class Familia_TanquesSuperpesados : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float largo = f.Num("largo", 10f), ancho = f.Num("ancho", 4.8f), r = f.Num("rueda", 0.52f);
            string casco = f.Texto("casco", "cuna"), torreta = f.Texto("torreta", "caja"), sec = f.Texto("secundaria", "redonda"), canon = f.Texto("canon", "freno"), esq = f.Texto("esquema", "frontales"), extra = f.Texto("extra", "nada"), armas = f.Texto("armas", "canon");
            float tw = ancho * 0.21f;
            float yTop = Orugas(c, lod, ancho * 0.5f - tw * 0.5f, tw, largo, r, f.Entero("ruedas", 6), f.Texto("rodaje", "intercaladas"));
            float yDeck = yTop + f.Num("alto_casco", 0.75f);
            Casco(c, casco, ancho, tw, largo, yTop, yDeck, r);
            Faldon(c, f.Texto("faldon", "placas"), ancho * 0.5f, largo, yTop, r);
            float h = largo * 0.5f, wt = ancho * 0.6f, lt = largo * 0.26f, ht = 0.95f, cal = 0.13f;
            float zt = -0.4f, yt = yDeck;
            // pedestal / superestructura de la torreta principal
            if (esq == "escalonado")
            {
                zt = -h * 0.34f; yt = yDeck + 0.8f;
                c.Caja(Mat.Acento, new Vector3(0f, yDeck + 0.4f, zt), new Vector3(ancho * 0.7f, 0.82f, largo * 0.32f), 0.18f);
            }
            else if (esq == "fortaleza")
            {
                zt = -0.2f; yt = yDeck + 0.75f;
                c.Perfil(Mat.Acento, new[] { new Vector2(-h * 0.6f, yDeck), new Vector2(h * 0.55f, yDeck), new Vector2(h * 0.35f, yDeck + 0.77f), new Vector2(-h * 0.5f, yDeck + 0.77f) }, ancho * 0.82f, 0f, 0.92f);
                for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 4; i++) c.Cilindro(Mat.Negro, new Vector3(s * ancho * 0.41f, yDeck + 0.4f, -h * 0.35f + i * h * 0.2f), 0.11f, 0.1f, Eje.X, 8);
            }
            else if (esq == "proa_popa") zt = h * 0.2f;
            else if (esq == "frontales") zt = -h * 0.22f;
            else if (esq == "barbetas") zt = -0.2f;
            float zm = torreta == "redonda" || torreta == "fundida" ? wt * 0.42f : torreta == "cuna" ? lt * 0.62f : torreta == "hex" ? lt * 0.46f : lt * 0.5f;
            var pie = new Vector3(0f, yt + ht * 0.55f, zt + zm);
            if (esq == "casamata")
            {
                zt = -h * 0.1f; yt = yDeck;
                c.Perfil(Mat.Acento, new[] { new Vector2(-h * 0.7f, yDeck), new Vector2(h * 0.5f, yDeck), new Vector2(h * 0.2f, yDeck + 1.15f), new Vector2(-h * 0.6f, yDeck + 1.2f) }, ancho * 0.9f, 0f, 0.9f);
                pie = new Vector3(0f, yDeck + 0.55f, h * 0.38f);
                c.Cupula(Mat.Metal, new Vector3(0f, pie.y - 0.45f, h * 0.35f), 0.62f, 0.95f, 12, 4);
            }
            var (piv, cano) = c.Torreta(new Vector3(0f, yt, esq == "casamata" ? h * 0.3f : zt), pie, false);
            if (esq != "casamata") c.En(piv, () => CuerpoTorreta(c, torreta, new Vector3(0f, yt, zt), wt, lt, ht));
            float boca = 0f;
            c.En(cano, () =>
            {
                if (esq == "gemela") { for (int s = -1; s <= 1; s += 2) boca = Canon(c, canon, pie + new Vector3(s * wt * 0.24f, 0f, 0f), largo * 0.38f, cal * 0.9f); }
                else boca = Canon(c, canon, pie, largo * (esq == "casamata" ? 0.34f : 0.4f), esq == "casamata" ? cal * 1.35f : cal);
            });
            c.Boca(new Vector3(0f, pie.y, boca));

            // torretas secundarias (fijas)
            void Menor(Vector3 p, float esc, float yaw)
            {
                float w = ancho * 0.3f * esc, l = largo * 0.14f * esc, a = 0.6f * esc;
                CuerpoTorreta(c, sec, p, w, l, a);
                var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                var o = p + new Vector3(0f, a * 0.55f, 0f) + d * (w * 0.35f);
                c.Barra(Mat.MetalOscuro, o, o + d * (1.6f * esc), 0.075f * esc, 8);
                c.Barra(Mat.Metal, o + d * (1.45f * esc), o + d * (1.75f * esc), 0.11f * esc, 8);
            }
            if (esq == "frontales") for (int s = -1; s <= 1; s += 2) Menor(new Vector3(s * ancho * 0.29f, yDeck - 0.03f, h * 0.36f), 1f, 0f);
            else if (esq == "proa_popa") Menor(new Vector3(0f, yDeck - 0.03f, -h * 0.55f), 1.35f, 180f);
            else if (esq == "escalonado") Menor(new Vector3(0f, yDeck - 0.03f, h * 0.22f), 1.5f, 0f);
            else if (esq == "gemela") Menor(new Vector3(0f, yt + ht + 0.02f, zt - lt * 0.15f), 0.75f, 0f);
            else if (esq == "barbetas")
                for (int s = -1; s <= 1; s += 2)
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var p = new Vector3(s * ancho * 0.5f, yDeck - 0.25f, k * h * 0.46f);
                        c.Cilindro(Mat.Acento, p, 0.55f, 0.55f, Eje.Y, 12);
                        c.Cupula(Mat.Acento, p + new Vector3(0f, 0.27f, 0f), 0.5f, 0.4f, 12, 3);
                        var o = p + new Vector3(s * 0.3f, 0.1f, 0f);
                        c.Barra(Mat.MetalOscuro, o, o + new Vector3(s * 0.45f, 0f, k * 0.9f), 0.08f, 8);
                    }
            else if (esq == "linea") { Menor(new Vector3(0f, yDeck - 0.03f, h * 0.55f), 1.15f, 0f); Menor(new Vector3(0f, yDeck - 0.03f, -h * 0.66f), 1.15f, 180f); }
            else if (esq == "fortaleza") for (int s = -1; s <= 1; s += 2) { Menor(new Vector3(s * ancho * 0.32f, yDeck, h * 0.58f), 0.85f, s * 20f); Menor(new Vector3(s * ancho * 0.32f, yDeck, -h * 0.68f), 0.85f, 180f - s * 20f); }
            else if (esq == "flancos")
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = new Vector3(s * (ancho * 0.5f + 0.18f), yTop + 0.06f, h * 0.02f);
                    c.Planta(Mat.Acento, new[] { new Vector2(p.x - s * 0.6f, -h * 0.34f), new Vector2(p.x + s * 0.5f, -h * 0.14f), new Vector2(p.x + s * 0.5f, h * 0.18f), new Vector2(p.x - s * 0.6f, h * 0.38f) }, 0.9f, yTop + 0.47f, 0.92f);
                    Menor(new Vector3(p.x - s * 0.02f, yTop + 0.9f, p.z), 0.95f, s * 35f);
                }
            else if (esq == "casamata") Menor(new Vector3(0f, yDeck + 1.18f, -h * 0.25f), 1.2f, 0f);

            float yMg = esq == "casamata" ? yDeck + 1.2f : yt + ht + 0.06f;
            Vector3 mg = esq == "casamata" ? new Vector3(ancho * 0.28f, yMg, -h * 0.45f) : new Vector3(wt * (esq == "gemela" ? 0.36f : 0.24f), yMg, zt - lt * 0.2f);
            if (armas == "ambas") Metralleta(c, mg, true);
            var asientos = new[] { new Vector3(-0.6f, yDeck, h * 0.6f), new Vector3(0.6f, yDeck, h * 0.6f), new Vector3(-0.6f, yt + ht, zt), new Vector3(0.6f, yt + ht, zt) };
            for (int i = 0; i < Mathf.Min(f.Entero("asientos", 4), asientos.Length); i++) c.Asiento(asientos[i]);

            if (extra == "chimeneas")
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = new Vector3(s * ancho * 0.34f, yDeck + 0.75f, -h * 0.86f);
                    c.Cono(Mat.MetalOscuro, p, 0.3f, 0.23f, 1.55f, Eje.Y, 10);
                    c.Anillo(Mat.Rojo, p + new Vector3(0f, 0.6f, 0f), 0.25f, 0.1f, Eje.Y, 10, 5);
                    c.Anillo(Mat.Metal, p + new Vector3(0f, 0.8f, 0f), 0.24f, 0.09f, Eje.Y, 10, 5);
                }
            else if (extra == "antenas")
            {
                Antena(c, new Vector3(-ancho * 0.4f, yDeck + 0.1f, -h * 0.9f), 3f); Antena(c, new Vector3(ancho * 0.4f, yDeck + 0.1f, -h * 0.9f), 3f);
                var a = new Vector3(-ancho * 0.4f, yDeck + 2.4f, -h * 0.9f - 0.36f);
                c.Barra(Mat.MetalOscuro, a, a + new Vector3(ancho * 0.8f, 0f, 0f), 0.04f, 5);
                c.Caja(Mat.Rojo, a + new Vector3(0.3f, 0.4f, 0f), new Vector3(0.6f, 0.35f, 0.04f));
            }
            else if (extra == "ariete")
            {
                c.Planta(Mat.MetalOscuro, new[] { new Vector2(-ancho * 0.55f, h * 0.92f), new Vector2(0f, h + 1.25f), new Vector2(ancho * 0.55f, h * 0.92f), new Vector2(ancho * 0.4f, h * 0.84f), new Vector2(0f, h + 0.7f), new Vector2(-ancho * 0.4f, h * 0.84f) }, 0.7f, 0.65f, 0.9f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Barra(Mat.Metal, new Vector3(s * ancho * 0.27f, yTop, h * 0.8f), new Vector3(s * ancho * 0.3f, 0.65f, h + 0.4f), 0.13f, 8);
                    for (int i = 0; i < 3; i++) c.Cono(Mat.Acero, new Vector3(s * ancho * (0.12f + i * 0.15f), 0.65f, h + 1.2f - i * 0.28f), 0.14f, 0f, 0.55f, Eje.Z, 6);
                }
            }
            else if (extra == "carga")
            {
                for (int i = 0; i < 3; i++) c.Caja(Mat.Madera, new Vector3((i - 1) * ancho * 0.28f, yDeck + 0.32f, -h - 0.3f), new Vector3(ancho * 0.25f, 0.65f, 0.7f), 0.06f);
                c.Cilindro(Mat.Tela, new Vector3(0f, yDeck + 0.9f, -h - 0.3f), 0.25f, ancho * 0.85f, Eje.X, 10);
            }
            else if (extra == "proyector")
            {
                var p = new Vector3(-ancho * 0.33f, yDeck + 1.35f, h * 0.1f);
                c.Barra(Mat.MetalOscuro, new Vector3(p.x, yDeck - 0.1f, p.z), p, 0.11f, 8);
                c.Cono(Mat.Acero, p + new Vector3(0f, 0.3f, 0f), 0.22f, 0.5f, 0.55f, Eje.Z, 12);
                c.Cilindro(Mat.LuzCian, p + new Vector3(0f, 0.3f, 0.29f), 0.44f, 0.05f, Eje.Z, 12);
            }
            c.Colision(new Vector3(0f, yDeck * 0.5f, 0f), new Vector3(ancho, yDeck, largo));
            c.Colision(new Vector3(0f, yt + ht * 0.5f, zt), new Vector3(wt, ht, lt));
        }

        // ------------------------------------------------ rodaje: ruedas internas + banda articulada a cada lado. Devuelve la altura superior de la oruga.
        static float Orugas(ConstructorDePieza c, int lod, float xc, float tw, float largo, float r, int n, string rodaje)
        {
            float t = Mathf.Max(0.07f, r * 0.2f);
            bool grandes = rodaje == "grandes";
            float ri = r * (grandes ? 0.66f : 0.72f);
            float yr = t + r, yTop = t + r * (grandes ? 2.05f : 2.25f) + t * 0.5f;
            float yi = yTop - t * 0.5f - ri;
            float zF = largo * 0.5f - ri - t, zB = -zF;
            float z1 = zF - ri - r * 0.85f, z0 = -z1;
            var pts = new Vector2[18];
            pts[0] = new Vector2(z0, t * 0.5f); pts[1] = new Vector2(z1, t * 0.5f);
            for (int i = 0; i < 8; i++)
            {
                float a = (-70f + i * 160f / 7f) * Mathf.PI / 180f, b = (90f + i * 160f / 7f) * Mathf.PI / 180f, rr = ri + t * 0.5f;
                pts[2 + i] = new Vector2(zF + Mathf.Cos(a) * rr, yi + Mathf.Sin(a) * rr);
                pts[10 + i] = new Vector2(zB + Mathf.Cos(b) * rr, yi + Mathf.Sin(b) * rr);
            }
            for (int lado = -1; lado <= 1; lado += 2)
            {
                float x = lado * xc; string id = lado < 0 ? "I" : "D";
                float resto = 0f, paso = Mathf.Max(0.2f, largo / 24f);
                for (int i = 0; i < pts.Length; i++)
                {
                    Vector2 a = pts[i], b = pts[(i + 1) % pts.Length], d = b - a;
                    float l = d.magnitude; if (l < 1e-4f) continue;
                    var u = d / l; var nn = new Vector2(-u.y, u.x) * (t * 0.5f);   // hacia adentro
                    c.Perfil(Mat.Goma, new[] { a - u * (t * 0.2f) - nn, b + u * (t * 0.2f) - nn, b + nn, a + nn }, tw, x);
                    if (lod > 0) continue;
                    float ang = -Mathf.Atan2(u.y, u.x) * 180f / Mathf.PI;
                    for (; resto < l; resto += paso)
                    {
                        var p = a + u * resto - nn;
                        c.Caja(Mat.MetalOscuro, new Vector3(x, p.y, p.x), new Vector3(tw * 1.06f, t * 0.55f, paso * 0.45f), 0f, new Vector3(ang, 0f, 0f));
                    }
                    resto -= l;
                }
                float ancho = tw * 0.82f;
                c.Rueda("Tensora_" + id, new Vector3(x, yi, zF), ri, ancho, Mat.MetalOscuro, Mat.Acento, 10);
                c.Rueda("Motriz_" + id, new Vector3(x, yi, zB), ri, ancho, Mat.MetalOscuro, Mat.Metal, 8);
                for (int i = 0; i < n; i++)
                {
                    float z = n == 1 ? 0f : z0 + (z1 - z0) * i / (n - 1);
                    float xx = rodaje == "intercaladas" ? x + lado * (i % 2 == 0 ? tw * 0.14f : -tw * 0.14f) : x;
                    c.Rueda("Rodillo_" + id + i, new Vector3(xx, yr, z), r, rodaje == "intercaladas" ? tw * 0.6f : ancho, Mat.Goma, Mat.Acento, 10);
                }
                if (rodaje == "chicas" || rodaje == "bogies")
                    for (int i = 0; i < 3; i++) c.Cilindro(Mat.Metal, new Vector3(x, yTop - t - r * 0.22f, (i - 1) * largo * 0.22f), r * 0.22f, ancho * 0.8f, Eje.X, 8);
                if (rodaje == "bogies")
                    for (int i = 0; i + 1 < n; i += 2)
                    {
                        float za = z0 + (z1 - z0) * i / (n - 1), zb = z0 + (z1 - z0) * (i + 1) / (n - 1);
                        c.Perfil(Mat.MetalOscuro, new[] { new Vector2(za, yr - r * 0.1f), new Vector2(zb, yr - r * 0.1f), new Vector2((za + zb) * 0.5f, yr + r * 0.9f) }, tw * 0.15f, x + lado * tw * 0.52f);
                    }
            }
            return yTop;
        }

        // ------------------------------------------------ faldones laterales
        static void Faldon(ConstructorDePieza c, string tipo, float xOut, float largo, float yTop, float r)
        {
            if (tipo == "no") return;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                float x = lado * (xOut + 0.04f);
                c.Caja(Mat.Acento, new Vector3(lado * (xOut - 0.2f), yTop + 0.06f, 0f), new Vector3(0.46f, 0.07f, largo * 0.98f), 0.02f);   // guardabarros
                if (tipo == "placas")
                    for (int i = 0; i < 5; i++) c.Caja(Mat.Acento, new Vector3(x, yTop - r * 0.45f, (i - 2) * largo * 0.172f), new Vector3(0.07f, r * 1.2f, largo * 0.165f), 0.025f);
                else if (tipo == "completo")
                    c.Perfil(Mat.Acento, new[] { new Vector2(-largo * 0.5f, yTop + 0.05f), new Vector2(-largo * 0.43f, yTop - r * 1.4f), new Vector2(largo * 0.38f, yTop - r * 1.4f), new Vector2(largo * 0.52f, yTop + 0.05f) }, 0.1f, x);
                else if (tipo == "ondas")
                    for (int i = 0; i < 4; i++)
                    {
                        float z = (i - 1.5f) * largo * 0.21f, m = largo * 0.105f;
                        c.Perfil(Mat.Acento, new[] { new Vector2(z - m, yTop + 0.05f), new Vector2(z - m * 0.55f, yTop - r), new Vector2(z + m * 0.55f, yTop - r), new Vector2(z + m, yTop + 0.05f) }, 0.08f, x);
                    }
                else if (tipo == "modulos")
                    for (int i = 0; i < 6; i++) c.Caja(i % 2 == 0 ? Mat.Acento : Mat.Metal, new Vector3(x + lado * 0.07f, yTop - r * 0.3f, largo * 0.36f - i * largo * 0.13f), new Vector3(0.22f, r * 0.95f, largo * 0.115f), 0.06f);
                else if (tipo == "rejilla")
                {
                    for (int i = 0; i < 3; i++) c.Caja(Mat.MetalOscuro, new Vector3(x + lado * 0.18f, yTop - r * 0.75f + i * r * 0.5f, -largo * 0.08f), new Vector3(0.05f, 0.05f, largo * 0.8f));
                    for (int i = 0; i < 9; i++) c.Caja(Mat.MetalOscuro, new Vector3(x + lado * 0.18f, yTop - r * 0.25f, -largo * 0.47f + i * largo * 0.0975f), new Vector3(0.05f, r * 1.15f, 0.05f));
                    for (int i = 0; i < 3; i++) c.Barra(Mat.MetalOscuro, new Vector3(lado * (xOut - 0.2f), yTop + r * 0.25f, (i - 1) * largo * 0.3f), new Vector3(x + lado * 0.18f, yTop + r * 0.25f, (i - 1) * largo * 0.3f), 0.035f, 6);
                }
            }
        }

        // ------------------------------------------------ casco: panza entre orugas + caja superior sobre ellas. Devuelve z del frente a media altura.
        static void Casco(ConstructorDePieza c, string tipo, float ancho, float tw, float largo, float yTop, float yDeck, float r)
        {
            float h = largo * 0.5f, yb = r * 0.75f, ym = (yTop + yDeck) * 0.5f, interior = ancho - tw * 2f - 0.08f;
            c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-h * 0.9f, yTop + 0.02f), new Vector2(-h * 0.75f, yb), new Vector2(h * 0.7f, yb), new Vector2(h * 0.92f, yTop + 0.02f) }, interior);
            float y0 = yTop + 0.02f;
            if (tipo == "cuna")
                c.Perfil(Mat.Acento, new[] { new Vector2(-h * 0.97f, y0), new Vector2(h * 0.8f, y0), new Vector2(h * 1.03f, y0 + 0.08f), new Vector2(h * 0.42f, yDeck), new Vector2(-h * 0.95f, yDeck), new Vector2(-h, ym) }, ancho * 0.98f, 0f, 0.95f);
            else if (tipo == "recto")
            {
                c.Perfil(Mat.Acento, new[] { new Vector2(-h, y0), new Vector2(h * 0.96f, y0), new Vector2(h * 0.96f, yDeck - 0.08f), new Vector2(h * 0.88f, yDeck), new Vector2(-h, yDeck) }, ancho * 0.96f, 0f, 0.97f);
                for (int i = -2; i <= 2; i++) c.Caja(Mat.Metal, new Vector3(i * ancho * 0.18f, ym, h * 0.96f + 0.015f), new Vector3(0.09f, (yDeck - yTop) * 0.7f, 0.05f), 0.015f);
            }
            else if (tipo == "escalonado")
            {
                c.Perfil(Mat.Acento, new[] { new Vector2(-h, y0), new Vector2(h, y0), new Vector2(h * 0.86f, ym), new Vector2(h * 0.55f, ym), new Vector2(h * 0.46f, yDeck), new Vector2(-h * 0.45f, yDeck), new Vector2(-h * 0.5f, yDeck + 0.16f), new Vector2(-h * 0.98f, yDeck + 0.16f) }, ancho * 0.98f, 0f, 0.96f);
            }
            else if (tipo == "pico")
            {
                float w = ancho * 0.49f, alto = yDeck - y0;
                c.Planta(Mat.Acento, new[] { new Vector2(-w, -h), new Vector2(w, -h), new Vector2(w, h * 0.55f), new Vector2(0f, h * 1.14f), new Vector2(-w, h * 0.55f) }, alto, y0 + alto * 0.5f, 0.92f);
                c.Barra(Mat.Metal, new Vector3(0f, ym, h * 1.12f), new Vector3(0f, yb, h * 0.82f), 0.07f, 6);
            }
            else   // bote
            {
                c.Perfil(Mat.Acento, new[] { new Vector2(-h, y0), new Vector2(h * 0.8f, y0 - r * 0.2f), new Vector2(h * 1.2f, yDeck - 0.06f), new Vector2(h * 1.02f, yDeck), new Vector2(-h, yDeck) }, ancho * 0.94f, 0f, 0.93f);
                c.Caja(Mat.Acento, new Vector3(0f, yDeck + 0.16f, h * 0.86f), new Vector3(ancho * 0.86f, 0.04f, 0.5f), 0.01f, new Vector3(-38f, 0f, 0f));
            }
            // faros, rejillas de motor, escapes
            for (int s = -1; s <= 1; s += 2)
            {
                c.Cilindro(Mat.LuzAmbar, new Vector3(s * ancho * 0.38f, yDeck + 0.07f, h * (tipo == "pico" ? 0.5f : tipo == "cuna" ? 0.46f : tipo == "escalonado" ? 0.4f : 0.82f)), 0.08f, 0.08f, Eje.Z, 8);
                c.Cilindro(Mat.MetalOscuro, new Vector3(s * ancho * 0.3f, ym, -h - 0.08f), 0.1f, 0.36f, Eje.Z, 8);
            }
            float yr = tipo == "escalonado" ? yDeck + 0.17f : yDeck + 0.015f;
            for (int i = 0; i < 4; i++) c.Caja(Mat.MetalOscuro, new Vector3(0f, yr, -h * 0.9f + i * 0.17f), new Vector3(ancho * 0.6f, 0.04f, 0.09f));
        }

        // ------------------------------------------------ cuerpo de torreta. p = centro de la base. Devuelve la z del mantelete (relativa a p).
        static float CuerpoTorreta(ConstructorDePieza c, string tipo, Vector3 p, float w, float l, float h)
        {
            float x = p.x, y = p.y, z = p.z;
            Vector2 V(float a, float b) => new Vector2(x + a * w, z + b * l);
            c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + 0.04f, z), Mathf.Min(w, l) * 0.42f, 0.1f, Eje.Y, 14);
            y += 0.07f;
            if (tipo == "redonda")
            {
                float rr = w * 0.5f;
                c.Revolucion(Mat.Acento, new Vector3(x, y, z), Eje.Y, 14, new Vector2(rr * 0.92f, 0f), new Vector2(rr, h * 0.25f), new Vector2(rr * 0.9f, h * 0.85f), new Vector2(rr * 0.7f, h));
                c.Caja(Mat.Acento, new Vector3(x, y + h * 0.45f, z - rr), new Vector3(w * 0.6f, h * 0.6f, l * 0.3f), 0.08f);
                c.Cilindro(Mat.Metal, new Vector3(x - w * 0.18f, y + h + 0.08f, z - l * 0.08f), w * 0.14f, 0.16f, Eje.Y, 10);
                return rr * 0.85f;
            }
            if (tipo == "fundida")
            {
                c.Cupula(Mat.Acento, new Vector3(x, y, z), w * 0.53f, h * 1.05f, 14, 5);
                c.Cilindro(Mat.Acento, new Vector3(x - w * 0.2f, y + h * 0.95f, z - l * 0.08f), w * 0.15f, 0.22f, Eje.Y, 10);
                c.Cupula(Mat.Metal, new Vector3(x - w * 0.2f, y + h * 0.95f + 0.11f, z - l * 0.08f), w * 0.13f, 0.12f, 10, 3);
                return w * 0.42f;
            }
            if (tipo == "angular")
            {
                c.Casco(Mat.Acento, x, (z - l * 0.62f, w * 0.75f, y + h * 0.25f, y + h * 0.9f, 0.15f), (z - l * 0.2f, w, y, y + h, 0.14f), (z + l * 0.2f, w * 0.96f, y, y + h, 0.16f), (z + l * 0.55f, w * 0.55f, y + h * 0.15f, y + h * 0.66f, 0.2f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(x - w * 0.22f, y + h + 0.06f, z - l * 0.1f), w * 0.12f, 0.12f, Eje.Y, 10);
                c.Caja(Mat.Vidrio, new Vector3(x + w * 0.22f, y + h + 0.08f, z + l * 0.08f), new Vector3(0.22f, 0.16f, 0.2f), 0.03f);
                return l * 0.5f;
            }
            if (tipo == "cuna")
            {
                c.Planta(Mat.Acento, new[] { V(-0.42f, -0.6f), V(0.42f, -0.6f), V(0.56f, 0.05f), V(0.14f, 0.72f), V(-0.14f, 0.72f), V(-0.56f, 0.05f) }, h, y + h * 0.5f, 0.86f);
                for (int s = -1; s <= 1; s += 2) c.Caja(Mat.Metal, new Vector3(x + s * w * 0.34f, y + h * 0.45f, z + l * 0.36f), new Vector3(0.12f, h * 0.7f, l * 0.55f), 0.04f, new Vector3(0f, -s * 32f, 0f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(x - w * 0.22f, y + h + 0.06f, z - l * 0.1f), w * 0.12f, 0.14f, Eje.Y, 10);
                return l * 0.62f;
            }
            if (tipo == "hex")
            {
                c.Planta(Mat.Acento, new[] { V(-0.28f, -0.55f), V(0.28f, -0.55f), V(0.55f, 0f), V(0.28f, 0.52f), V(-0.28f, 0.52f), V(-0.55f, 0f) }, h, y + h * 0.5f, 0.8f);
                c.Caja(Mat.Acento, new Vector3(x, y + h + 0.04f, z - l * 0.08f), new Vector3(w * 0.4f, 0.12f, l * 0.36f), 0.04f);
                c.Cilindro(Mat.Metal, new Vector3(x, y + h + 0.14f, z - l * 0.12f), w * 0.11f, 0.12f, Eje.Y, 8);
                return l * 0.46f;
            }
            if (tipo == "caja")
            {
                c.Caja(Mat.Acento, new Vector3(x, y + h * 0.5f, z), new Vector3(w * 0.92f, h, l), h * 0.14f);
                c.Caja(Mat.Acento, new Vector3(x, y + h * 0.6f, z - l * 0.62f), new Vector3(w * 0.8f, h * 0.62f, l * 0.3f), 0.06f);
                c.Caja(Mat.Metal, new Vector3(x + w * 0.24f, y + h + 0.1f, z), new Vector3(w * 0.24f, 0.2f, l * 0.22f), 0.04f);
                c.Cilindro(Mat.Metal, new Vector3(x - w * 0.24f, y + h + 0.1f, z - l * 0.1f), w * 0.14f, 0.2f, Eje.Y, 10);
                return l * 0.5f;
            }
            if (tipo == "oscilante")
            {
                c.Cilindro(Mat.Acento, new Vector3(x, y + h * 0.16f, z), w * 0.46f, h * 0.32f, Eje.Y, 14);
                c.Perfil(Mat.Acento, new[] { new Vector2(z - l * 0.85f, y + h * 0.55f), new Vector2(z - l * 0.3f, y + h * 0.34f), new Vector2(z + l * 0.3f, y + h * 0.4f), new Vector2(z + l * 0.62f, y + h * 0.66f), new Vector2(z + l * 0.3f, y + h * 0.98f), new Vector2(z - l * 0.82f, y + h * 1.1f) }, w * 0.68f, x, 0.85f);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(Mat.Metal, new Vector3(x + s * w * 0.38f, y + h * 0.55f, z), h * 0.2f, w * 0.1f, Eje.X, 10);
                return l * 0.55f;
            }
            if (tipo == "abierta")
            {
                c.Cilindro(Mat.Acento, new Vector3(x, y + h * 0.12f, z), w * 0.48f, h * 0.24f, Eje.Y, 12);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(Mat.Acento, new Vector3(x + s * w * 0.46f, y + h * 0.55f, z - l * 0.05f), new Vector3(0.09f, h * 0.8f, l * 0.85f), 0.03f, new Vector3(0f, 0f, s * 10f));
                    c.Caja(Mat.Acento, new Vector3(x + s * w * 0.3f, y + h * 0.55f, z + l * 0.42f), new Vector3(w * 0.34f, h * 0.8f, 0.09f), 0.03f, new Vector3(0f, s * 18f, 0f));
                }
                c.Caja(Mat.Acento, new Vector3(x, y + h * 0.45f, z - l * 0.48f), new Vector3(w * 0.92f, h * 0.6f, 0.09f), 0.03f);
                c.Caja(Mat.Cuero, new Vector3(x, y + h * 0.45f, z - l * 0.2f), new Vector3(0.4f, 0.4f, 0.14f), 0.05f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + h * 0.4f, z + l * 0.15f), 0.11f, h * 0.55f, Eje.Y, 8);
                return l * 0.4f;
            }
            // "baja": estacion no tripulada angosta con sensores altos
            c.Caja(Mat.Acento, new Vector3(x, y + h * 0.22f, z), new Vector3(w, h * 0.42f, l * 1.05f), h * 0.12f);
            c.Caja(Mat.Acento, new Vector3(x, y + h * 0.7f, z - l * 0.08f), new Vector3(w * 0.36f, h * 0.6f, l * 0.75f), 0.07f);
            c.Barra(Mat.MetalOscuro, new Vector3(x + w * 0.34f, y + h * 0.4f, z - l * 0.2f), new Vector3(x + w * 0.34f, y + h * 1.25f, z - l * 0.2f), 0.06f, 8);
            c.Caja(Mat.Vidrio, new Vector3(x + w * 0.34f, y + h * 1.38f, z - l * 0.2f), new Vector3(0.28f, 0.28f, 0.26f), 0.06f);
            return l * 0.5f;
        }

        // ------------------------------------------------ canon desde 'o' hacia +Z. Devuelve la z de la boca.
        static float Canon(ConstructorDePieza c, string tipo, Vector3 o, float largo, float cal)
        {
            float x = o.x, y = o.y, z = o.z, fin = z + largo;
            c.Caja(Mat.Metal, new Vector3(x, y, z + 0.06f), new Vector3(cal * 5.4f, cal * 4f, 0.28f), cal);
            if (tipo == "corto")
            {
                c.Tubo(Mat.MetalOscuro, new Vector3(x, y, z + largo * 0.5f), cal * 2f, cal * 1.3f, largo, Eje.Z, 12);
                c.Anillo(Mat.Metal, new Vector3(x, y, fin), cal * 1.9f, cal * 0.9f, Eje.Z, 12, 6);
                return fin;
            }
            if (tipo == "doble")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(Mat.MetalOscuro, new Vector3(x + s * cal * 1.7f, y, z + largo * 0.5f), cal * 0.9f, cal * 0.45f, largo, Eje.Z, 10);
                    c.Cilindro(Mat.Metal, new Vector3(x + s * cal * 1.7f, y, fin - cal), cal * 1.2f, cal * 2.4f, Eje.Z, 10);
                }
                return fin;
            }
            if (tipo == "rafaga")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(x, y, z + largo * 0.2f), new Vector3(cal * 3f, cal * 2.6f, largo * 0.35f), cal * 0.5f);
                c.Barra(Mat.MetalOscuro, new Vector3(x, y, z), new Vector3(x, y, fin), cal * 0.55f, 8);
                for (int i = 0; i < 5; i++) c.Cilindro(Mat.Metal, new Vector3(x, y, z + largo * (0.45f + i * 0.09f)), cal * 0.95f, cal * 0.5f, Eje.Z, 8);
                c.Cono(Mat.MetalOscuro, new Vector3(x, y, fin), cal * 0.7f, cal * 1.4f, cal * 2.5f, Eje.Z, 8);
                return fin + cal;
            }
            if (tipo == "lanzador")
            {
                c.Tubo(Mat.MetalOscuro, new Vector3(x, y, z + largo * 0.5f), cal * 1.3f, cal * 0.8f, largo, Eje.Z, 10);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(Mat.Acento, new Vector3(x + s * cal * 6f, y + cal * 1.5f, z - 0.05f), new Vector3(cal * 3.6f, cal * 5f, largo * 0.5f), cal);
                    c.Barra(Mat.MetalOscuro, new Vector3(x, y, z), new Vector3(x + s * cal * 5f, y + cal, z), cal * 0.6f, 6);
                    for (int i = 0; i < 4; i++) c.Cilindro(Mat.Rojo, new Vector3(x + s * cal * 6f + (i % 2 - 0.5f) * cal * 1.6f, y + cal * 1.5f + (i / 2 - 0.5f) * cal * 2.2f, z - 0.05f + largo * 0.26f), cal * 0.65f, 0.05f, Eje.Z, 8);
                }
                return fin;
            }
            float rad = tipo == "grueso" ? cal * 1.55f : cal;
            c.Revolucion(Mat.MetalOscuro, o, Eje.Z, 10, new Vector2(rad * 1.45f, 0f), new Vector2(rad * 1.45f, largo * 0.22f), new Vector2(rad, largo * 0.3f), new Vector2(rad * 0.82f, largo));
            if (tipo == "freno")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(x, y, fin), new Vector3(cal * 4.4f, cal * 2.2f, cal * 4f), cal * 0.5f);
                c.Caja(Mat.Negro, new Vector3(x, y, fin), new Vector3(cal * 4.55f, cal * 1.1f, cal * 1.1f));
            }
            else if (tipo == "evacuador") c.Revolucion(Mat.Acento, new Vector3(x, y, z + largo * 0.62f), Eje.Z, 10, new Vector2(cal, -largo * 0.09f), new Vector2(cal * 1.9f, -largo * 0.06f), new Vector2(cal * 1.9f, largo * 0.06f), new Vector2(cal, largo * 0.09f));
            else if (tipo == "grueso")
            {
                for (int i = 0; i < 3; i++) c.Cilindro(Mat.Acento, new Vector3(x, y, z + largo * (0.42f + i * 0.16f)), rad * 1.3f, largo * 0.09f, Eje.Z, 10);
                c.Cilindro(Mat.Metal, new Vector3(x, y, fin), rad * 1.15f, cal * 2f, Eje.Z, 10);
            }
            else c.Cilindro(Mat.Metal, new Vector3(x, y, fin - cal), cal * 1.15f, cal * 2f, Eje.Z, 10);
            return fin + cal * 2f;
        }

        // Ametralladora dibujada en los grupos actuales; o = apoyo (encima del soporte).
        static void Mg(ConstructorDePieza c, Grupo pivote, Grupo cano, Vector3 o)
        {
            c.En(pivote, () =>
            {
                c.Barra(Mat.MetalOscuro, o, o + new Vector3(0f, 0.22f, 0f), 0.05f, 8);
                c.Caja(Mat.MetalOscuro, o + new Vector3(0f, 0.28f, 0f), new Vector3(0.16f, 0.17f, 0.5f), 0.04f);
                c.Caja(Mat.Acento, o + new Vector3(-0.17f, 0.25f, 0f), new Vector3(0.17f, 0.2f, 0.26f), 0.03f);
                c.Caja(Mat.Acento, o + new Vector3(0f, 0.33f, 0.24f), new Vector3(0.52f, 0.34f, 0.05f), 0.015f);
            });
            c.En(cano, () =>
            {
                c.Barra(Mat.MetalOscuro, o + new Vector3(0f, 0.3f, 0.2f), o + new Vector3(0f, 0.3f, 1.05f), 0.04f, 8);
                c.Cilindro(Mat.Negro, o + new Vector3(0f, 0.3f, 1.05f), 0.06f, 0.14f, Eje.Z, 8);
            });
        }

        // Metralleta: si es la unica arma usa c.Torreta; si acompana al canon crea sus propios grupos.
        static void Metralleta(ConstructorDePieza c, Vector3 o, bool conCanon)
        {
            Grupo piv, cano;
            if (!conCanon) { (piv, cano) = c.Torreta(o, o + new Vector3(0f, 0.3f, 0.2f), true); c.Boca(o + new Vector3(0f, 0.3f, 1.15f)); }
            else
            {
                var mount = c.NuevoGrupo("MetralletaMount", o);
                piv = c.NuevoGrupo("MetralletaPivot", o, padre: mount);
                cano = c.NuevoGrupo("MetralletaBarrel", o + new Vector3(0f, 0.3f, 0.2f), Mov.Retroceso, Vector3.back, 0.08f, piv);
            }
            Mg(c, piv, cano, o);
        }

        static void Antena(ConstructorDePieza c, Vector3 p, float alto)
        {
            c.Cilindro(Mat.MetalOscuro, p, 0.08f, 0.18f, Eje.Y, 8);
            c.Barra(Mat.MetalOscuro, p, p + new Vector3(0f, alto, -alto * 0.15f), 0.028f, 5);
        }
    }
}
