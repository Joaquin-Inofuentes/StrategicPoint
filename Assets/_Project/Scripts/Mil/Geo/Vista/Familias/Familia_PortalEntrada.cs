using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Portal de entrada con escalones. El frente es +Z, el paño de fachada queda en z=0.
    // E: remate (fronton|losa|arco|portico|alero|escalonado|concha|balcon|stoop|porton), esc (escalones)
    [FamiliaMil("portal_entrada", "urbano_modular")]
    public sealed class Familia_PortalEntrada : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string remate = f.S("remate", "fronton"), muro = c.Mat("m1", "ladrillo"), claro = c.Mat("m2", "piedra"), puerta = c.Mat("m3", "madera_oscura");
            // Los remates con un material extra (luz, chapa, vidrio) usan el de la puerta para la herrería.
            string hierro = remate == "fronton" || remate == "arco" || remate == "portico" || remate == "concha" || remate == "porton" ? "acero_oscuro" : puerta;
            int esc = f.I("esc", 3);
            float an = f.Ancho, al = f.Alto, fo = f.Fondo;
            float paso = 0.17f, piso = esc * paso;

            float luz = remate == "porton" ? an * 0.6f : remate == "portico" ? an * 0.3f : Mathf.Min(1.4f, an * 0.45f);
            float hp = remate == "stoop" ? 2.3f : Mathf.Min(2.6f, (al - piso) * 0.68f);
            float anMuro = remate == "portico" ? an * 0.86f : remate == "stoop" ? an * 0.75f : remate == "porton" ? an * 0.9f : an * 0.82f;
            float xm = remate == "stoop" ? an * 0.12f : 0f;
            float altoMuro = remate == "portico" ? al * 0.7f : remate == "balcon" ? al - 0.05f : remate == "arco" ? piso + hp + luz * 0.5f + 0.4f : piso + hp + 0.45f;

            // Paño con hueco: dos jambas y dintel; puerta hundida.
            float lado = (anMuro - luz) * 0.5f;
            for (int s = -1; s <= 1; s += 2) c.Caja(muro, new Vector3(xm + s * (luz + lado) * 0.5f, altoMuro * 0.5f, -0.15f), new Vector3(lado, altoMuro, 0.3f), 0.025f);
            c.Caja(muro, new Vector3(xm, (piso + hp + altoMuro) * 0.5f, -0.15f), new Vector3(luz + 0.04f, altoMuro - piso - hp, 0.3f), 0.02f);
            c.Caja(claro, new Vector3(xm, piso * 0.5f, -0.15f), new Vector3(luz + 0.04f, piso, 0.3f), 0.01f);
            c.Caja(puerta, new Vector3(xm, piso + hp * 0.5f, -0.24f), new Vector3(luz + 0.04f, hp + 0.02f, 0.08f), 0.01f);
            using (c.Detalle())
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(claro, new Vector3(xm + s * (luz * 0.5f + 0.07f), piso + hp * 0.5f, 0.02f), new Vector3(0.16f, hp, 0.1f), 0.02f);
                    for (int i = 0; i < 2; i++) c.Caja(puerta, new Vector3(xm + s * luz * 0.24f, piso + hp * (0.27f + i * 0.42f), -0.19f), new Vector3(luz * 0.34f, hp * 0.32f, 0.04f), 0.015f);
                    c.Esfera(hierro, new Vector3(xm + s * 0.09f, piso + hp * 0.48f, -0.16f), Vector3.one * 0.04f, default, 8);
                }
                c.Caja(claro, new Vector3(xm, piso + hp + 0.08f, 0.03f), new Vector3(luz + 0.34f, 0.16f, 0.12f), 0.02f);
                c.Caja(claro, new Vector3(xm, altoMuro + 0.05f, -0.13f), new Vector3(anMuro + 0.14f, 0.12f, 0.42f), 0.02f);
            }

            void Escalones(float x, float ancho, float fondoBase, float huella)
            {
                for (int i = 0; i < esc; i++)
                {
                    float d = fondoBase + (esc - 1 - i) * huella;
                    c.Caja(claro, new Vector3(x, (i + 0.5f) * paso, d * 0.5f - 0.02f), new Vector3(ancho - i * 0.06f, paso, d), 0.02f);
                }
            }
            void Columna(float x, float z, float y0, float h, float r)
            {
                c.Caja(claro, new Vector3(x, y0 + 0.08f, z), new Vector3(r * 2.7f, 0.16f, r * 2.7f), 0.02f);
                c.Tronco(claro, new Vector3(x, y0 + h * 0.5f, z), r, r * 0.82f, h - 0.2f, default, 12);
                c.Caja(claro, new Vector3(x, y0 + h - 0.08f, z), new Vector3(r * 2.8f, 0.16f, r * 2.8f), 0.02f);
            }
            void Baranda(Vector3 a, Vector3 b)
            {
                c.Tubo(hierro, new[] { a + Vector3.up * 0.9f, b + Vector3.up * 0.9f }, 0.03f, 6);
                using (c.Detalle())
                    for (int i = 0; i <= 3; i++) { var p = Vector3.Lerp(a, b, i / 3f); c.Tubo(hierro, new[] { p, p + Vector3.up * 0.9f }, 0.018f, 5); }
            }
            float y = piso + hp + 0.2f;
            if (remate == "fronton")
            {
                Escalones(0f, an * 0.8f, fo * 0.6f, 0.3f);
                for (int s = -1; s <= 1; s += 2) Columna(s * (luz * 0.5f + 0.35f), fo * 0.42f, piso, y - piso, 0.14f);
                float w = luz + 1.1f;
                c.Caja(claro, new Vector3(0f, y + 0.12f, fo * 0.25f), new Vector3(w, 0.26f, fo * 0.55f), 0.02f);
                c.Extrusion(claro, new Vector3(0f, y + 0.23f, fo * 0.25f), new[] { new Vector2(-w * 0.53f, 0f), new Vector2(w * 0.53f, 0f), new Vector2(0f, al - y - 0.25f) }, fo * 0.55f);
                c.Cilindro(muro, new Vector3(0f, y + 0.23f + (al - y - 0.25f) * 0.35f, fo * 0.53f), 0.13f, 0.05f, new Vector3(90f, 0f, 0f), 12);
            }
            else if (remate == "losa")
            {
                Escalones(0f, luz + 0.9f, fo * 0.45f, 0.3f);
                c.Caja(claro, new Vector3(0f, y + 0.1f, fo * 0.42f), new Vector3(an, 0.16f, fo * 0.9f), 0.04f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Extrusion(muro, new Vector3(s * (luz * 0.5f + 0.3f), y + 0.04f, 0f), new[] { new Vector2(0f, 0f), new Vector2(0f, -0.6f), new Vector2(0.15f, -0.45f), new Vector2(0.55f, 0f) }, 0.12f, new Vector3(0f, -90f, 0f));
                    c.Caja("luz_ambar", new Vector3(s * (luz * 0.5f + 0.38f), piso + hp * 0.7f, 0.06f), new Vector3(0.14f, 0.24f, 0.12f), 0.04f);
                }
            }
            else if (remate == "arco")
            {
                Escalones(0f, an * 0.62f, fo * 0.5f, 0.32f);
                float ya = piso + hp;
                c.Extrusion(puerta, new Vector3(0f, ya, -0.01f), SemiDisco(luz * 0.5f, 10), 0.04f, default, 0f);
                c.Arco(claro, new Vector3(0f, ya, 0.07f), luz, luz * 0.5f, 0.26f, 0.22f, default, 14);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(claro, new Vector3(s * (luz * 0.5f + 0.16f), ya * 0.5f, fo * 0.12f), new Vector3(0.34f, ya, fo * 0.28f), 0.04f);
                    c.Caja(muro, new Vector3(s * anMuro * 0.46f, altoMuro * 0.5f, 0.1f), new Vector3(0.3f, altoMuro, 0.25f), 0.03f);
                    c.Esfera(claro, new Vector3(s * anMuro * 0.46f, altoMuro + 0.14f, 0.08f), Vector3.one * 0.17f, default, 10);
                }
                c.Caja(claro, new Vector3(0f, ya + luz * 0.5f + 0.18f, 0.2f), new Vector3(0.2f, 0.34f, 0.12f), 0.03f);
            }
            else if (remate == "portico")
            {
                Escalones(0f, an, fo * 0.72f, 0.3f);
                float yc = al * 0.7f, zc = fo * 0.58f;
                for (int i = 0; i < 4; i++) Columna((i - 1.5f) * an * 0.25f, zc, piso, yc - piso, 0.19f);
                c.Caja(claro, new Vector3(0f, yc + 0.18f, zc * 0.5f), new Vector3(an * 0.92f, 0.38f, zc + 0.5f), 0.03f);
                c.Extrusion(claro, new Vector3(0f, yc + 0.35f, zc * 0.5f), new[] { new Vector2(-an * 0.48f, 0f), new Vector2(an * 0.48f, 0f), new Vector2(0f, al - yc - 0.36f) }, zc + 0.5f);
            }
            else if (remate == "alero")
            {
                Escalones(0f, an * 0.85f, fo * 0.8f, 0.3f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(puerta, new Vector3(s * an * 0.42f, piso + (y - piso) * 0.5f - 0.1f, fo * 0.68f), new Vector3(0.12f, y - piso - 0.2f, 0.12f), 0.02f);
                    c.Tubo(puerta, new[] { new Vector3(s * an * 0.42f, y - 0.75f, fo * 0.68f), new Vector3(s * an * 0.27f, y - 0.25f, fo * 0.68f) }, 0.04f, 6);
                }
                float rise = al - y;
                c.Caja(puerta, new Vector3(0f, y - 0.24f, fo * 0.68f), new Vector3(an * 0.96f, 0.14f, 0.14f), 0.02f);
                c.Extrusion("oxido", new Vector3(0f, 0f, 0f), new[] { new Vector2(-0.02f, y + rise - 0.1f), new Vector2(-0.02f, y + rise), new Vector2(fo * 0.95f, y - 0.1f), new Vector2(fo * 0.95f, y - 0.22f) }, an, new Vector3(0f, -90f, 0f), 0.01f);
                using (c.Detalle())
                    for (int i = 0; i < 8; i++) c.Tubo("oxido", new[] { new Vector3((i - 3.5f) * an / 8f, y + rise + 0.01f, 0f), new Vector3((i - 3.5f) * an / 8f, y - 0.08f, fo * 0.95f) }, 0.025f, 5);
            }
            else if (remate == "escalonado")
            {
                Escalones(0f, an * 0.7f, fo * 0.5f, 0.3f);
                float h = al - altoMuro;
                for (int i = 0; i < 3; i++) c.Caja(muro, new Vector3(0f, altoMuro + h * (i + 0.5f) / 3f, -0.15f), new Vector3(anMuro * (0.75f - i * 0.22f), h / 3f + 0.02f, 0.3f), 0.03f);
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < 3; i++)
                    {
                        float h2 = altoMuro * (1f - i * 0.2f);
                        c.Caja(claro, new Vector3(s * (luz * 0.5f + 0.24f + i * 0.2f), h2 * 0.5f, 0.2f - i * 0.07f), new Vector3(0.16f, h2, 0.3f - i * 0.07f), 0.03f);
                    }
                c.Caja("luz_ambar", new Vector3(0f, piso + hp + 0.28f, 0.03f), new Vector3(luz * 0.7f, 0.16f, 0.08f), 0.02f);
            }
            else if (remate == "concha")
            {
                for (int i = 0; i < esc; i++)
                {
                    float r = an * 0.5f * (1f - i * 0.6f / esc);
                    c.Revolucion(claro, new Vector3(0f, i * paso, 0f), new[] { new Vector2(r - 0.03f, 0f), new Vector2(r, 0.03f), new Vector2(r, paso - 0.02f), new Vector2(r - 0.03f, paso), new Vector2(0f, paso) }, new Vector3(0f, -90f, 0f), 18, 180f);
                }
                float rr = luz * 0.5f + 0.45f;
                using (c.Grupo(new Vector3(0f, y, 0f), default, new Vector3(1f, 1f, fo * 0.55f / rr)))
                {
                    // Casquete macizo (media cúpula cerrada por abajo); los nervios solo marcan las gallonadas.
                    c.Revolucion(claro, Vector3.zero, new[] { new Vector2(0f, 0f), new Vector2(rr, 0f), new Vector2(rr * 0.82f, (al - y) * 0.55f), new Vector2(rr * 0.45f, (al - y) * 0.88f), new Vector2(0f, al - y) }, new Vector3(0f, -90f, 0f), 18, 180f);
                    for (int i = 0; i < 7; i++)
                    {
                        float a = -78f + i * 26f;
                        var d = G.Eje(Vector3.up, a) * Vector3.forward;
                        c.Tubo(claro, new[] { d * rr + Vector3.up * 0.02f, d * rr * 0.82f + Vector3.up * (al - y) * 0.55f, d * rr * 0.45f + Vector3.up * (al - y) * 0.88f, Vector3.up * (al - y) }, 0.09f, 8, 0.05f);
                    }
                }
                c.Caja(claro, new Vector3(0f, y, 0.2f), new Vector3(rr * 2.2f, 0.12f, 0.4f), 0.03f);
                c.Caja(muro, new Vector3(0f, (y + al) * 0.5f, -0.1f), new Vector3(rr * 1.5f, al - y, 0.2f), 0.05f);
            }
            else if (remate == "balcon")
            {
                Escalones(0f, an * 0.7f, fo * 0.55f, 0.3f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Columna(s * (luz * 0.5f + 0.4f), fo * 0.55f, piso, y - piso, 0.13f);
                    Baranda(new Vector3(s * an * 0.45f, y + 0.3f, 0f), new Vector3(s * an * 0.45f, y + 0.3f, fo * 0.72f));
                }
                c.Caja(claro, new Vector3(0f, y + 0.15f, fo * 0.35f), new Vector3(an * 0.96f, 0.3f, fo * 0.8f), 0.04f);
                Baranda(new Vector3(-an * 0.45f, y + 0.3f, fo * 0.72f), new Vector3(an * 0.45f, y + 0.3f, fo * 0.72f));
                using (c.Detalle())
                {
                    float hv = al - y - 0.7f;
                    c.Caja("vidrio", new Vector3(0f, y + 0.3f + hv * 0.5f, 0.0f), new Vector3(luz, hv, 0.04f), 0.01f);
                    c.Caja(claro, new Vector3(0f, y + 0.36f + hv, 0.04f), new Vector3(luz + 0.3f, 0.14f, 0.12f), 0.02f);
                    c.Caja(claro, new Vector3(0f, y + 0.3f + hv * 0.5f, 0.04f), new Vector3(0.07f, hv, 0.06f), 0.01f);
                }
            }
            else if (remate == "stoop")
            {
                // Escalera frontal alta con muretes, típica de casa de ciudad.
                float largo = esc * 0.28f;
                c.Caja(claro, new Vector3(xm, piso * 0.5f, 0.45f), new Vector3(luz + 0.7f, piso, 0.95f), 0.02f);
                c.Escalera(claro, new Vector3(xm, 0f, 0.9f + largo * 1.5f), luz + 0.3f, piso, largo, esc, new Vector3(0f, 180f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = xm + s * (luz * 0.5f + 0.25f);
                    Baranda(new Vector3(x, piso, 0.1f), new Vector3(x, piso, 0.9f));
                    Baranda(new Vector3(x, piso, 0.9f), new Vector3(x, 0.05f, 0.9f + largo));
                    c.Caja(muro, new Vector3(x, 0.35f, 0.9f + largo), new Vector3(0.28f, 0.7f, 0.28f), 0.04f);
                }
                c.Caja("vidrio", new Vector3(xm - luz * 0.5f - 0.52f, piso + 1.3f, 0.02f), new Vector3(0.6f, 1.2f, 0.06f), 0.01f);
                c.Caja(claro, new Vector3(xm - luz * 0.5f - 0.52f, piso + 0.65f, 0.08f), new Vector3(0.74f, 0.1f, 0.2f), 0.02f);
                c.Caja(claro, new Vector3(xm, piso + hp + 0.5f, 0.3f), new Vector3(luz + 0.8f, 0.14f, 0.7f), 0.03f);
            }
            else // porton de garaje o cochera: arco rebajado, pilares altos y rampa
            {
                c.Extrusion(claro, Vector3.zero, new[] { new Vector2(0f, 0f), new Vector2(fo * 0.8f, 0f), new Vector2(0f, Mathf.Max(piso, 0.12f)) }, luz, new Vector3(0f, -90f, 0f), 0.01f);
                c.Arco(claro, new Vector3(0f, piso + hp - 0.35f, 0.1f), luz, 0.35f, 0.3f, 0.3f, default, 12);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(muro, new Vector3(s * (an * 0.5f - 0.28f), al * 0.46f, 0.12f), new Vector3(0.56f, al * 0.92f, 0.6f), 0.04f);
                    c.Caja(claro, new Vector3(s * (an * 0.5f - 0.28f), al * 0.92f + 0.07f, 0.12f), new Vector3(0.72f, 0.14f, 0.76f), 0.04f);
                    c.Esfera(claro, new Vector3(s * (an * 0.5f - 0.28f), al * 0.92f + 0.34f, 0.12f), Vector3.one * 0.23f, default, 10);
                }
                using (c.Detalle())
                    for (int i = 1; i < 8; i++) c.Caja(hierro, new Vector3(0f, piso + hp * i / 8f, -0.19f), new Vector3(luz, 0.05f, 0.04f), 0.008f);
            }
            float zm = -0.15f;
            c.ColisionCaja(new Vector3(xm, altoMuro * 0.5f, zm), new Vector3(anMuro, altoMuro, 0.3f));
            float prof = remate == "stoop" ? 0.95f : remate == "portico" ? fo * 0.72f : fo * 0.6f;
            c.ColisionCaja(new Vector3(xm, piso * 0.5f, prof * 0.5f), new Vector3(remate == "stoop" ? luz + 0.7f : an * 0.7f, Mathf.Max(0.05f, piso), prof));
        }

        static Vector2[] SemiDisco(float r, int n)
        {
            var p = new Vector2[n + 1];
            for (int i = 0; i <= n; i++) { float a = Mathf.PI * i / n; p[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r); }
            return p;
        }
    }
}
