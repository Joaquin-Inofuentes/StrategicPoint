using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Torre de vigilancia. E: soporte (patas|celosia|columna|poste|contenedor|tripode|torre|andamio|sacos|abierta), garita, techo, acceso
    [FamiliaMil("torre_vigilancia", "fortificacion")]
    public sealed class Familia_TorreVigilancia : IFamiliaGeo
    {
        const string M = "acero_oscuro";
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string soporte = f.S("soporte", "patas"), garita = f.S("garita", "abierta"), techo = f.S("techo", "aguas"), acceso = f.S("acceso", "escalera");
            float h = f.F("h", 5f), b = f.F("base", 1.4f), g = f.F("cab", 1.3f);   // alto del piso, semiancho abajo, semiancho de garita
            string est = c.Mat("m1", "madera"), pared = c.Mat("m2", "madera"), tapa = c.Mat("m3", "oxido");
            float ga = g * 0.8f;   // semiancho de los apoyos arriba

            if (soporte == "patas" || soporte == "celosia" || soporte == "tripode" || soporte == "andamio")
            {
                int n = soporte == "tripode" ? 3 : 4;
                if (soporte == "andamio") ga = b;
                Vector3 P(int i, float y)
                {
                    float a = (i * 360f / n + (n == 4 ? 45f : 0f)) * Mathf.Deg2Rad, r = Mathf.Lerp(b, ga, y / h) * (n == 4 ? 1.414f : 1.35f);
                    return V(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r);
                }
                float grosor = soporte == "patas" ? 0.11f : 0.065f;
                for (int i = 0; i < n; i++) c.Tubo(est, new[] { P(i, 0f), P(i, h) }, grosor, soporte == "patas" ? 6 : 8);
                int tramos = soporte == "patas" ? 2 : Mathf.Max(2, Mathf.RoundToInt(h / 1.8f));
                for (int k = 0; k < tramos; k++)
                {
                    float y0 = h * k / tramos, y1 = h * (k + 1) / tramos;
                    for (int i = 0; i < n; i++)
                    {
                        c.Tubo(est, new[] { P(i, y0 + 0.15f), P((i + 1) % n, y1 - 0.1f) }, grosor * 0.45f, 4);
                        if (soporte != "patas") c.Tubo(est, new[] { P((i + 1) % n, y0 + 0.15f), P(i, y1 - 0.1f) }, grosor * 0.45f, 4);
                        c.Tubo(est, new[] { P(i, y1), P((i + 1) % n, y1) }, grosor * 0.55f, 4);
                    }
                    if (soporte == "andamio" && k < tramos - 1) c.Caja("madera", V(0f, y1 + 0.05f, 0f), V(b * 2f + 0.2f, 0.08f, b * 2f + 0.2f), 0.01f);
                }
                for (int i = 0; i < n; i++) c.ColisionCapsula(Vector3.Lerp(P(i, 0f), P(i, h), 0.5f), 0.25f, i < 3 ? h : 0.5f);
            }
            else if (soporte == "columna")
            {
                c.Tronco("hormigon", V(0f, h * 0.5f, 0f), b, b * 0.72f, h, default, 16);
                c.Cilindro("hormigon_oscuro", V(0f, 0.2f, 0f), b * 1.2f, 0.4f, default, 16);
                c.Tronco("hormigon_oscuro", V(0f, h - 0.25f, 0f), b * 0.72f, g * 1.15f, 0.5f, default, 16);
                c.Caja(M, V(0f, 1.1f, b * 0.93f), V(0.8f, 1.8f, 0.12f), 0.02f);
            }
            else if (soporte == "poste")
            {
                c.Cilindro(est, V(0f, h * 0.5f, 0f), 0.2f, h, default, 12);
                c.Cilindro("hormigon", V(0f, 0.15f, 0f), 0.6f, 0.3f, default, 12);
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f) * Vector3.forward;
                    c.Tubo(est, new[] { d * 0.15f + V(0f, h - 1.1f, 0f), d * g * 0.85f + V(0f, h - 0.02f, 0f) }, 0.06f, 6);
                }
            }
            else if (soporte == "torre")
            {
                c.Loft("hormigon", new[] { Cuadro(b, 0f), Cuadro(b * 0.95f, 0.2f), Cuadro(b * 0.66f, h - 0.2f), Cuadro(b * 0.66f, h) });
                c.Caja(M, V(0f, 1.05f, b * 0.95f), V(0.8f, 1.9f, 0.14f), 0.02f);
                for (int i = 1; i <= 2; i++) c.Caja(M, V(0f, h * (0.3f + i * 0.2f), Mathf.Lerp(b * 0.95f, b * 0.66f, 0.3f + i * 0.2f)), V(0.3f, 0.7f, 0.08f), 0.01f);
                c.Loft("hormigon_oscuro", new[] { Cuadro(b * 0.66f, h - 0.6f), Cuadro(g * 1.05f, h) });
            }
            else if (soporte == "contenedor")
            {
                float ch = h * 0.5f;
                for (int k = 0; k < 2; k++)
                {
                    float x = k * 0.35f;
                    c.Caja(est, V(x, ch * (k + 0.5f), 0f), V(b * 2f, ch - 0.03f, g * 2f), 0.04f);
                    using (c.Detalle())
                    {
                        for (int i = 0; i < 7; i++) c.Caja(est, V(x - b * 0.84f + i * b * 0.28f, ch * (k + 0.5f), g), V(0.1f, ch * 0.86f, 0.07f), 0.01f);
                        c.Caja(M, V(x, ch * (k + 1) - 0.06f, 0f), V(b * 2f + 0.06f, 0.12f, g * 2f + 0.06f), 0.02f);
                    }
                }
            }
            else if (soporte == "sacos")
            {
                c.Caja("tierra", V(0f, h * 0.5f, 0f), V(b * 1.9f, h, b * 1.9f), 0.3f);
                for (int k = 0; k < 3; k++)
                    for (int i = 0; i < 4; i++)
                    {
                        float t = (i - 1.5f) * b * 0.5f;
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Bolsa("lona", V(t, 0.15f + k * h * 0.31f, s * b * 0.96f), V(b * 0.52f, h * 0.34f, 0.34f));
                            if (lod < 2 && (i > 0 && i < 3)) c.Bolsa("lona", V(s * b * 0.96f, 0.15f + k * h * 0.31f, t), V(b * 0.52f, h * 0.34f, 0.34f), V(0f, 90f, 0f));
                        }
                    }
                c.ColisionCaja(V(0f, h * 0.5f, 0f), V(b * 2f, h, b * 2f));
            }

            // Piso y garita
            bool redonda = garita == "redonda" || garita == "nido";
            float piso = h + 0.1f, alt = 2.05f, muro = 1.05f;
            if (redonda) c.Cilindro(est, V(0f, h + 0.05f, 0f), g * 1.1f, 0.14f, default, 18);
            else c.Caja(est, V(soporte == "contenedor" ? 0.35f : 0f, h + 0.05f, 0f), soporte == "contenedor" ? V(b * 2f + 0.1f, 0.12f, g * 2f + 0.1f) : V(g * 2.15f, 0.14f, g * 2.15f), 0.02f);
            using (c.Grupo(V(soporte == "contenedor" ? 0.35f : 0f, piso, 0f)))
            {
                float gx = soporte == "contenedor" ? b : g, gz = g;
                if (garita == "abierta" || garita == "sacos")
                {
                    if (garita == "abierta")
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Caja(pared, V(0f, muro * 0.5f, s * gz), V(gx * 2f, muro, 0.09f), 0.015f);
                            c.Caja(pared, V(s * gx, muro * 0.5f, 0f), V(0.09f, muro, gz * 2f - 0.09f), 0.015f);
                        }
                    else
                        for (int k = 0; k < 3; k++)
                            for (int i = 0; i < 2; i++)
                                for (int s = -1; s <= 1; s += 2)
                                {
                                    float t = (i - 0.5f) * g * 0.95f;
                                    c.Bolsa("lona", V(t, 0.14f + k * 0.25f, s * g * 0.93f), V(g * 1f, 0.27f, 0.34f));
                                    c.Bolsa("lona", V(s * g * 0.93f, 0.14f + k * 0.25f, t), V(g * 1f, 0.27f, 0.34f), V(0f, 90f, 0f));
                                }
                }
                else if (garita == "cerrada")
                {
                    c.Caja(pared, V(0f, 0.45f, 0f), V(gx * 2f, 0.9f, gz * 2f), 0.03f);
                    c.Caja("vidrio", V(0f, 1.3f, 0f), V(gx * 1.9f, 0.82f, gz * 1.9f), 0.01f);
                    for (int sx = -1; sx <= 1; sx++)
                        for (int sz = -1; sz <= 1; sz++)
                            if (sx != 0 || sz != 0) c.Caja(pared, V(sx * (gx - 0.05f), 1.33f, sz * (gz - 0.05f)), V(0.12f, 0.9f, 0.12f), 0.01f);
                    c.Caja(pared, V(0f, 1.86f, 0f), V(gx * 2f, 0.3f, gz * 2f), 0.03f);
                }
                else if (garita == "redonda")
                {
                    c.Cilindro(pared, V(0f, 0.5f, 0f), g, 1f, default, 18);
                    c.Cilindro("vidrio", V(0f, 1.35f, 0f), g * 0.9f, 0.75f, default, 18);
                    for (int i = 0; i < 8; i++) c.Caja(pared, G.Eje(Vector3.up, i * 45f) * V(0f, 1.35f, g * 0.93f), V(0.12f, 0.8f, 0.1f), 0.01f, V(0f, i * 45f, 0f));
                    c.Cilindro(pared, V(0f, 1.87f, 0f), g, 0.34f, default, 18);
                }
                else   // nido o baranda: solo plataforma con caño perimetral
                {
                    int n = redonda ? 8 : 4;
                    for (int i = 0; i < n; i++)
                    {
                        var p = G.Eje(Vector3.up, i * 360f / n + 45f) * V(0f, 0f, g * (redonda ? 1.02f : 1.4f));
                        var q = G.Eje(Vector3.up, (i + 1) * 360f / n + 45f) * V(0f, 0f, g * (redonda ? 1.02f : 1.4f));
                        c.Tubo(M, new[] { p, p + V(0f, muro, 0f) }, 0.035f, 6);
                        c.Tubo(M, new[] { p + V(0f, muro, 0f), q + V(0f, muro, 0f) }, 0.035f, 6);
                        c.Tubo(M, new[] { p + V(0f, muro * 0.5f, 0f), q + V(0f, muro * 0.5f, 0f) }, 0.025f, 5);
                        if (garita == "nido") c.Caja(pared, (p + q) * 0.5f + V(0f, 0.45f, 0f), V((q - p).magnitude, 0.75f, 0.06f), 0.01f, V(0f, i * 360f / n + 90f, 0f));
                    }
                    c.Cilindro(M, V(0f, 0.55f, 0f), 0.07f, 1.1f, default, 8);
                    c.Caja(M, V(0f, 1.15f, 0.1f), V(0.18f, 0.2f, 0.6f), 0.03f);
                    c.Cilindro(M, V(0f, 1.17f, 0.7f), 0.04f, 0.8f, V(90f, 0f, 0f), 8);
                }

                if (techo != "nada")
                {
                    float techoY = alt;
                    if (garita != "cerrada" && garita != "redonda")
                        for (int sx = -1; sx <= 1; sx += 2)
                            for (int sz = -1; sz <= 1; sz += 2) c.Tubo(M, new[] { V(sx * gx * (redonda ? 0.66f : 0.92f), 0f, sz * gz * (redonda ? 0.66f : 0.92f)), V(sx * gx * (redonda ? 0.66f : 0.92f), techoY + 0.05f, sz * gz * (redonda ? 0.66f : 0.92f)) }, 0.05f, 6);
                    else techoY = 2.02f;
                    if (techo == "plano") c.Caja(tapa, V(0f, techoY + 0.08f, 0f), V(gx * 2.4f, 0.14f, gz * 2.4f), 0.03f);
                    else if (techo == "inclinado") c.Caja(tapa, V(0f, techoY + 0.2f, 0f), V(gx * 2.3f, 0.08f, gz * 2.55f), 0.015f, V(-13f, 0f, 0f));
                    else if (techo == "aguas")
                    {
                        float a = gx * 1.25f;
                        c.Extrusion(tapa, V(0f, techoY, 0f), new[] { new Vector2(-a, 0f), new Vector2(a, 0f), new Vector2(0f, a * 0.55f) }, gz * 2.4f);
                    }
                    else if (techo == "piramide") c.Loft(tapa, new[] { Cuadro(gx * 1.3f, techoY), Cuadro(gx * 1.3f, techoY + 0.08f), Cuadro(0.05f, techoY + 0.9f) });
                    else if (techo == "cono") c.Tronco(tapa, V(0f, techoY + 0.45f, 0f), g * 1.3f, 0.03f, 0.95f, default, 18);
                    else if (techo == "domo") c.Cupula(tapa, V(0f, techoY, 0f), g * 1.12f, g * 0.75f, default, 16);
                }
                if (f.S("extra", "") == "reflector")
                {
                    c.Tubo(M, new[] { V(gx, 0f, gz), V(gx + 0.1f, 1.35f, gz + 0.1f) }, 0.045f, 6);
                    c.Cilindro(M, V(gx + 0.12f, 1.45f, gz + 0.2f), 0.24f, 0.3f, V(105f, 0f, 0f), 12);
                    c.Cilindro("luz_ambar", V(gx + 0.12f, 1.405f, gz + 0.36f), 0.18f, 0.05f, V(105f, 0f, 0f), 12);
                }
                if (f.S("extra", "") == "antena")
                {
                    c.Tubo(M, new[] { V(-gx * 0.5f, alt, 0f), V(-gx * 0.5f, alt + 2.4f, 0f) }, 0.035f, 6);
                    c.Cupula(M, V(-gx * 0.5f, alt + 1.3f, 0f), 0.4f, 0.14f, V(90f, 0f, 0f), 12);
                }
            }

            // Acceso
            float zf = (soporte == "contenedor" ? g : Mathf.Max(b, g)) + 0.15f;
            if (acceso == "escalera")
            {
                Vector3 pie = V(0f, 0f, soporte == "columna" || soporte == "poste" || soporte == "torre" ? Mathf.Max(b, g) * 1.2f : zf), cima = V(0f, h + 0.9f, g * 1.12f);
                if (soporte == "columna") cima.z = g * 1.18f;
                if (soporte == "sacos") pie.z = b + 0.6f;
                for (int s = -1; s <= 1; s += 2) c.Tubo(M, new[] { pie + V(s * 0.28f, 0f, 0f), cima + V(s * 0.28f, 0f, 0f) }, 0.035f, 6);
                int n = Mathf.RoundToInt(h / 0.34f);
                for (int i = 1; i <= n; i++) { var p = Vector3.Lerp(pie, cima, i * (h / (h + 0.9f)) / n); c.Tubo(M, new[] { p + V(-0.28f, 0f, 0f), p + V(0.28f, 0f, 0f) }, 0.022f, 4); }
            }
            else if (acceso == "rampa")
            {
                float largo = h * 1.1f, borde = soporte == "contenedor" ? b + 0.35f : g * 1.05f;
                float x = soporte == "contenedor" ? b + 0.95f : Mathf.Max(b, g) + 0.5f;
                c.Escalera(M, V(x, 0f, largo * 1.5f), 0.85f   /* girada: el corrimiento de la escalera no gira */, h + 0.1f, largo, 12, V(0f, 180f, 0f));
                float x0 = x < 0f ? x - 0.42f : borde - 0.1f, x1 = x < 0f ? borde + 0.1f : x + 0.42f;
                c.Caja(M, V((x0 + x1) * 0.5f, h + 0.05f, 0f), V(x1 - x0, 0.1f, 1f), 0.01f);
            }
            else if (acceso == "zigzag")
            {
                int tramos = 3;
                for (int k = 0; k < tramos; k++)
                {
                    float y0 = h * k / tramos, y1 = h * (k + 1) / tramos, s = k % 2 == 0 ? 1f : -1f;
                    c.Tubo("madera", new[] { V(-s * b * 0.9f, y0 + 0.05f, b + 0.35f), V(s * b * 0.9f, y1 + 0.05f, b + 0.35f) }, 0.07f, 6);
                    for (int i = 1; i <= 5; i++) { float t = i / 5.5f; c.Caja("madera", V(Mathf.Lerp(-s, s, t) * b * 0.9f, Mathf.Lerp(y0, y1, t) + 0.1f, b + 0.35f), V(0.3f, 0.06f, 0.6f), 0.01f); }
                    c.Caja("madera", V(s * b * 0.95f, y1 + 0.05f, b + 0.25f), V(0.55f, 0.08f, 0.8f), 0.01f);
                }
            }

            if (c.Colisiones.Count == 0) c.ColisionCaja(V(0f, h * 0.5f, 0f), V(b * 1.8f, h, soporte == "contenedor" ? g * 2f : b * 1.8f));
            // Garita como volumen (reemplaza la última pata cuando hay patas).
            if (c.Colisiones.Count >= 3) c.Colisiones.RemoveRange(2, c.Colisiones.Count - 2);
            c.ColisionCaja(V(0f, h + 1.1f, 0f), V(g * 2f, 2.2f, g * 2f));
        }

        static Vector3[] Cuadro(float a, float y) => new[] { V(-a, y, -a), V(-a, y, a), V(a, y, a), V(a, y, -a) };
    }
}
