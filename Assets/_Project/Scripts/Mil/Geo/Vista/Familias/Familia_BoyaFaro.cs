using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Faros, boyas y balizas. E: tipo (torre|cuadrado|casa|esqueleto|conica|esferica|campana|espeque|cardinal|espigon), franjas, luz (ambar|roja|cian)
    [FamiliaMil("boya_faro", "puerto")]
    public sealed class Familia_BoyaFaro : IFamiliaGeo
    {
        ConstructorGeo c;
        string cuerpo, franja, luz;
        const string Hierro = "acero_oscuro";
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Linterna: balcón, baranda, vidrio/luz y cúpula. Devuelve la altura final.
        void Linterna(float y, float r)
        {
            c.Cilindro(Hierro, V(0f, y + 0.1f, 0f), r * 1.55f, 0.2f, default, 18);
            using (c.Detalle())
            {
                c.Toro(Hierro, V(0f, y + 0.9f, 0f), r * 1.45f, 0.035f, default, 18, 4);
                for (int i = 0; i < 8; i++)
                {
                    var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward * r * 1.45f;
                    c.Tubo(Hierro, new[] { d + V(0f, y + 0.15f, 0f), d + V(0f, y + 0.9f, 0f) }, 0.028f, 4);
                    var e = G.Eje(Vector3.up, i * 45f + 22f) * Vector3.forward * r * 0.84f;
                    c.Tubo(Hierro, new[] { e + V(0f, y + 0.2f, 0f), e + V(0f, y + 0.2f + r * 1.4f, 0f) }, 0.04f, 4);
                }
            }
            c.Cilindro(luz, V(0f, y + 0.2f + r * 0.7f, 0f), r * 0.8f, r * 1.4f, default, 14);
            c.Cupula(franja, V(0f, y + 0.2f + r * 1.4f, 0f), r * 1.1f, r * 0.8f, default, 18);
            c.Tubo(Hierro, new[] { V(0f, y + 0.2f + r * 2.1f, 0f), V(0f, y + 0.2f + r * 3f, 0f) }, 0.05f, 6);
        }

        void Fuste(float y0, float h, float r0, float r1, int franjas, int lados, float giro = 0f)
        {
            int n = franjas * 2 + 1;
            for (int i = 0; i < n; i++)
            {
                float a = i / (float)n, b = (i + 1f) / n;
                c.Tronco(i % 2 == 0 ? cuerpo : franja, V(0f, y0 + h * (a + b) * 0.5f, 0f), Mathf.Lerp(r0, r1, a), Mathf.Lerp(r0, r1, b), h / n + 0.01f, V(0f, giro, 0f), lados, 0f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cc, int lod)
        {
            c = cc;
            string tipo = f.S("tipo", "torre");
            int franjas = f.I("franjas", 1);
            float W = f.Ancho, H = f.Alto;
            cuerpo = c.Mat("m1", "pintura_blanca"); franja = c.Mat("m2", "pintura_roja"); luz = c.Mat("m3", "luz_ambar");

            if (tipo == "torre")
            {
                float r = W * 0.5f, hl = r * 0.55f * 3f + 0.2f;
                c.Cilindro(Hierro, V(0f, 0.4f, 0f), r * 1.2f, 0.8f, default, 22);
                Fuste(0.8f, H - 0.8f - hl, r, r * 0.6f, franjas, 22);
                Linterna(H - hl - 0.05f, r * 0.55f);
                using (c.Detalle())
                {
                    c.Caja(Hierro, V(0f, 1.7f, r * 0.94f), V(0.9f, 1.9f, 0.3f), 0.08f);
                    for (int i = 1; i <= 3; i++) c.Caja(Hierro, V(0f, 0.8f + (H - hl) * i * 0.23f, Mathf.Lerp(r, r * 0.6f, i * 0.23f) - 0.05f), V(0.35f, 0.6f, 0.16f), 0.04f);
                }
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), r, H);
            }
            else if (tipo == "cuadrado")
            {
                float r = W * 0.5f * 1.41f, hl = r * 0.35f * 3f + 0.2f;
                c.Caja(Hierro, V(0f, 0.35f, 0f), V(W * 1.25f, 0.7f, W * 1.25f), 0.12f);
                Fuste(0.7f, H - 0.7f - hl, r, r * 0.72f, franjas, 4, 45f);
                c.Caja(cuerpo, V(0f, H - hl - 0.15f, 0f), V(W * 0.92f, 0.3f, W * 0.92f), 0.08f);
                Linterna(H - hl - 0.05f, r * 0.35f);
                c.Arco(franja, V(0f, 2.12f, W * 0.47f), 0.85f, 0.45f, 0.18f, 0.25f, default, 10);   // dintel sobre la puerta
                c.Caja(Hierro, V(0f, 1.4f, W * 0.47f), V(0.85f, 1.5f, 0.14f), 0.03f);
                c.ColisionCaja(V(0f, H * 0.5f, 0f), V(W, H, W));
            }
            else if (tipo == "casa")
            {
                float largo = f.Fondo, r = W * 0.19f, zt = -largo * 0.5f + r * 1.2f, hc = H * 0.27f, hl = r * 0.75f * 3f + 0.2f;
                c.Caja(cuerpo, V(0f, hc * 0.5f, r), V(W, hc, largo - r * 2f), 0.08f);
                c.Extrusion(franja, V(0f, 0f, r), new[] { new Vector2(-W * 0.56f, hc), new Vector2(W * 0.56f, hc), new Vector2(0f, hc + W * 0.3f) }, largo - r * 2f + 0.4f);
                using (c.Grupo(V(0f, 0f, zt)))
                {
                    Fuste(0f, H - hl, r * 1.25f, r * 0.9f, franjas, 8);
                    Linterna(H - hl - 0.05f, r * 0.75f);
                }
                using (c.Detalle())
                {
                    c.Caja(Hierro, V(0f, 1.1f, largo * 0.5f), V(1f, 2f, 0.14f), 0.04f);
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i < 2; i++) c.Caja(luz, V(s * W * 0.5f, hc * 0.55f, r + (i - 0.5f) * largo * 0.3f), V(0.08f, 0.8f, 0.7f), 0.02f);
                    c.Caja(Hierro, V(W * 0.2f, hc + W * 0.25f, largo * 0.3f), V(0.5f, 1.1f, 0.5f), 0.05f);
                }
                c.ColisionCaja(V(0f, hc * 0.6f, r), V(W, hc * 1.2f, largo - r * 2f));
                c.ColisionCapsula(V(0f, H * 0.5f, zt), r * 1.25f, H);
            }
            else if (tipo == "esqueleto")
            {
                float a = W * 0.5f, b = W * 0.22f, r = W * 0.16f, hl = r * 3f + 0.2f, ht = H - hl;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        c.Tubo(cuerpo, new[] { V(sx * a, 0f, sz * a), V(sx * b, ht, sz * b) }, 0.13f, 8);
                        c.Caja(Hierro, V(sx * a, 0.2f, sz * a), V(0.6f, 0.4f, 0.6f), 0.08f);
                    }
                for (int k = 0; k < 3; k++)
                {
                    float t0 = k / 3f, t1 = (k + 1) / 3f, w0 = Mathf.Lerp(a, b, t0), w1 = Mathf.Lerp(a, b, t1);
                    for (int i = 0; i < 4; i++)
                        using (c.Grupo(default, V(0f, i * 90f, 0f)))
                        {
                            c.Tubo(franja, new[] { V(-w1, ht * t1, w1), V(w1, ht * t1, w1) }, 0.07f, 6);
                            using (c.Detalle()) c.Tubo(cuerpo, new[] { V(-w0, ht * t0, w0), V(w1, ht * t1, w1) }, 0.045f, 5);
                        }
                }
                c.Cilindro(Hierro, V(0f, ht * 0.5f, 0f), 0.16f, ht, default, 10);
                Linterna(ht - 0.05f, r);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), W * 0.3f, H);
            }
            else if (tipo == "conica")
            {
                float r = W * 0.5f;
                c.Revolucion(Hierro, default, new[] { new Vector2(r * 0.4f, 0f), new Vector2(r * 0.9f, H * 0.1f), new Vector2(r, H * 0.2f), new Vector2(r * 0.92f, H * 0.3f) }, default, 20);
                c.Tronco(franja, V(0f, H * 0.53f, 0f), r * 0.85f, r * 0.2f, H * 0.48f, default, 20);
                c.Toro(cuerpo, V(0f, H * 0.3f, 0f), r * 0.93f, r * 0.08f, default, 22, 6);
                c.Toro(cuerpo, V(0f, H * 0.53f, 0f), r * 0.52f, r * 0.05f, default, 20, 5);
                c.Cilindro(Hierro, V(0f, H * 0.82f, 0f), r * 0.08f, H * 0.14f, default, 8);
                c.Cilindro(luz, V(0f, H * 0.93f, 0f), r * 0.17f, H * 0.09f, default, 12);
                c.Cupula(Hierro, V(0f, H * 0.97f, 0f), r * 0.2f, H * 0.04f, default, 12);
            }
            else if (tipo == "esferica")
            {
                float r = W * 0.5f;
                c.Esfera(franja, V(0f, r * 0.92f, 0f), Vector3.one * r, default, 20);
                c.Toro(cuerpo, V(0f, r * 0.92f, 0f), r, r * 0.09f, default, 24, 6);
                c.Cilindro(Hierro, V(0f, (r * 1.85f + H) * 0.5f, 0f), r * 0.07f, H - r * 1.85f, default, 8);
                c.Toro(Hierro, V(0f, r * 1.9f, 0f), r * 0.22f, r * 0.05f, default, 12, 5);
                for (int s = -1; s <= 1; s += 2) c.Caja(cuerpo, V(s * r * 0.17f, H - r * 0.22f, 0f), V(r * 0.6f, r * 0.12f, r * 0.12f), 0.02f, V(0f, 0f, s * 45f));
                for (int s = -1; s <= 1; s += 2) c.Caja(cuerpo, V(s * r * 0.17f, H - r * 0.55f, 0f), V(r * 0.6f, r * 0.12f, r * 0.12f), 0.02f, V(0f, 0f, -s * 45f));
                c.ColisionEsfera(V(0f, r * 0.92f, 0f), r);
            }
            else if (tipo == "campana")
            {
                float r = W * 0.5f, yb = H * 0.22f;
                c.Revolucion(franja, default, new[] { new Vector2(r * 0.6f, 0f), new Vector2(r, yb * 0.35f), new Vector2(r, yb * 0.8f), new Vector2(r * 0.8f, yb) }, default, 20);
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f + 45f) * Vector3.forward;
                    c.Tubo(cuerpo, new[] { d * r * 0.72f + V(0f, yb - 0.02f, 0f), d * r * 0.25f + V(0f, H * 0.82f, 0f) }, 0.055f, 6);
                }
                c.Toro(cuerpo, V(0f, H * 0.45f, 0f), r * 0.55f, 0.04f, default, 18, 5);
                c.Toro(cuerpo, V(0f, H * 0.66f, 0f), r * 0.39f, 0.04f, default, 18, 5);
                c.Cilindro(Hierro, V(0f, H * 0.82f, 0f), r * 0.32f, 0.08f, default, 14);
                c.Revolucion(Hierro, V(0f, H * 0.45f, 0f), new[] { new Vector2(r * 0.3f, 0f), new Vector2(r * 0.2f, H * 0.06f), new Vector2(r * 0.16f, H * 0.14f), new Vector2(r * 0.05f, H * 0.18f) }, default, 14);
                c.Tubo(Hierro, new[] { V(0f, H * 0.62f, 0f), V(0f, H * 0.82f, 0f) }, 0.035f, 6);
                c.Tubo(Hierro, new[] { V(-r * 0.4f, H * 0.66f, 0f), V(r * 0.4f, H * 0.66f, 0f) }, 0.025f, 5);
                c.Cilindro(luz, V(0f, H * 0.9f, 0f), r * 0.18f, H * 0.12f, default, 12);
                c.Cupula(cuerpo, V(0f, H * 0.955f, 0f), r * 0.21f, H * 0.045f, default, 12);
            }
            else if (tipo == "espeque")
            {
                // boya de castillete: flotador en disco y mástil largo con lastre
                float r = W * 0.5f;
                c.Cilindro(Hierro, V(0f, 0.25f, 0f), r * 0.4f, 0.5f, default, 14);
                c.Cilindro(franja, V(0f, H * 0.17f, 0f), r, H * 0.1f, default, 20, 0.12f);
                c.Tubo(Hierro, new[] { V(0f, 0.4f, 0f), V(0f, H * 0.14f, 0f) }, r * 0.18f, 10);
                Fuste(H * 0.21f, H * 0.64f, r * 0.24f, r * 0.2f, franjas, 14);
                c.Tronco(franja, V(0f, H * 0.89f, 0f), r * 0.45f, r * 0.3f, H * 0.08f, default, 4);
                c.Cilindro(luz, V(0f, H * 0.95f, 0f), r * 0.18f, H * 0.05f, default, 10);
                c.Cupula(Hierro, V(0f, H * 0.972f, 0f), r * 0.2f, H * 0.028f, default, 10);
            }
            else if (tipo == "cardinal")
            {
                // baliza sobre roca: poste con dos conos de tope
                float r = W * 0.5f;
                c.Roca("piedra_oscura", V(0f, H * 0.07f, 0f), V(r, H * 0.14f, r * 0.85f), 3, 0.3f, default, 0.5f, 2);
                c.Cilindro(Hierro, V(0f, H * 0.16f, 0f), r * 0.32f, H * 0.1f, default, 12);
                Fuste(H * 0.18f, H * 0.52f, 0.17f, 0.14f, franjas, 10);
                c.Tubo(Hierro, new[] { V(0f, H * 0.68f, 0f), V(0f, H * 0.98f, 0f) }, 0.055f, 8);
                for (int i = 0; i < 2; i++) c.Tronco(franja, V(0f, H * (0.79f + i * 0.15f), 0f), r * 0.42f, 0.02f, H * 0.12f, default, 16);
                c.Cilindro(luz, V(0f, H * 0.71f, 0f), 0.16f, 0.22f, default, 10);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), 0.3f, H);
                c.ColisionCaja(V(0f, H * 0.08f, 0f), V(W, H * 0.16f, W * 0.85f));
            }
            else
            {
                // farolillo de espigón: pedestal de hormigón, columna curva y farol colgante
                float r = W * 0.5f;
                c.Caja(Hierro, V(0f, H * 0.04f, 0f), V(W, H * 0.08f, W), 0.06f);
                c.Tronco(cuerpo, V(0f, H * 0.19f, 0f), r * 0.6f, r * 0.45f, H * 0.23f, default, 8);
                c.Cilindro(franja, V(0f, H * 0.32f, 0f), r * 0.55f, H * 0.04f, default, 8);
                c.Tubo(cuerpo, new[] { V(0f, H * 0.3f, 0f), V(0f, H * 0.8f, 0f), V(0f, H * 0.93f, 0.08f), V(0f, H * 0.98f, 0.3f), V(0f, H * 0.95f, 0.55f), V(0f, H * 0.9f, 0.62f) }, 0.08f, 10, 0.05f);
                c.Tubo(Hierro, new[] { V(0f, H * 0.75f, 0f), V(0f, H * 0.95f, 0.45f) }, 0.03f, 6);
                c.Tronco(Hierro, V(0f, H * 0.87f, 0.62f), 0.25f, 0.08f, 0.18f, default, 12);
                c.Cilindro(luz, V(0f, H * 0.87f - 0.22f, 0.62f), 0.14f, 0.3f, default, 10);
                c.Cilindro(Hierro, V(0f, H * 0.87f - 0.4f, 0.62f), 0.17f, 0.07f, default, 10);
                // salvavidas colgado de un gancho, por delante de la columna
                c.Tubo(Hierro, new[] { V(0f, H * 0.55f + 0.32f, 0f), V(0f, H * 0.55f + 0.32f, 0.2f) }, 0.035f, 6);
                c.Toro(franja, V(0f, H * 0.55f, 0.16f), 0.3f, 0.07f, V(90f, 0f, 0f), 16, 8);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), r * 0.5f, H);
            }
        }
    }
}
