using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Casa o local de 1-2 pisos. E: tipo (casa|balcon|local|ele|cuatro|porche|retiro|angosta|recova|boveda)
    [FamiliaMil("edificio_bajo", "urbano_modular")]
    public sealed class Familia_EdificioBajo : IFamiliaGeo
    {
        string pared, techo, marco;

        // Tabla sin bisel (12 triángulos) para piezas chicas repetidas.
        static void Lisa(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "casa");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            pared = c.Mat("m1", "yeso"); techo = c.Mat("m2", "oxido"); marco = c.Mat("m3", "madera_oscura");

            if (tipo == "casa")
            {
                float hm = h * 0.65f;
                Cuerpo(c, 0f, 0f, 0f, w, hm, d, 1, true);
                DosAguas(c, w, hm, d, h - hm);
                c.Caja(techo, new Vector3(w * 0.28f, h - 0.4f, -d * 0.2f), new Vector3(0.5f, 1.1f, 0.5f), 0.04f);
                Col(c, 0f, w, h, d);
            }
            else if (tipo == "balcon")
            {
                float hm = h - 0.5f;
                Cuerpo(c, 0f, 0f, 0f, w, hm, d, 2, true);
                Parapeto(c, 0f, hm, 0f, w, d);
                float y = hm * 0.5f;
                c.Caja(techo, new Vector3(0f, y, d * 0.5f + 0.55f), new Vector3(w * 0.85f, 0.16f, 1.15f), 0.03f);
                c.Caja(marco, new Vector3(0f, y + 1f, d * 0.5f + 1.07f), new Vector3(w * 0.85f, 0.08f, 0.08f), 0.02f);
                for (int i = 0; i <= 8; i++) c.Cilindro(marco, new Vector3(-w * 0.41f + i * w * 0.1025f, y + 0.52f, d * 0.5f + 1.07f), 0.03f, 0.96f, default, 6);
                c.Cilindro(techo, new Vector3(-w * 0.25f, h + 0.03f, -d * 0.2f), 0.55f, 1.1f, default, 14);
                Col(c, 0f, w, h, d);
            }
            else if (tipo == "local")
            {
                float hm = h - 0.9f;
                Cuerpo(c, 0f, 0f, 0f, w, hm, d, 0, false);
                Parapeto(c, 0f, hm, 0f, w, d);
                Vidriera(c, 0f, d * 0.5f, w * 0.86f);
                var g = new Vector3[2, 9];
                for (int i = 0; i < 9; i++) { float x = -w * 0.46f + i * w * 0.115f, o = i % 2 * 0.06f; g[0, i] = new Vector3(x, 2.75f + o, d * 0.5f); g[1, i] = new Vector3(x, 2.25f + o, d * 0.5f + 1.3f); }
                c.Lamina(techo, g);
                for (int s = -1; s <= 1; s += 2) c.Tubo(marco, new[] { new Vector3(s * w * 0.45f, 0f, d * 0.5f + 1.28f), new Vector3(s * w * 0.45f, 2.3f, d * 0.5f + 1.28f) }, 0.05f, 8);
                c.Caja(marco, new Vector3(0f, hm + 0.55f, d * 0.5f), new Vector3(w * 0.7f, 1.1f, 0.22f), 0.04f);
                c.Caja(techo, new Vector3(0f, hm + 0.55f, d * 0.5f + 0.12f), new Vector3(w * 0.56f, 0.55f, 0.05f), 0.01f);
                Col(c, 0f, w, hm, d);
            }
            else if (tipo == "ele")
            {
                float hm = h - 0.45f, wa = w * 0.45f;
                Cuerpo(c, 0f, 0f, -d * 0.25f, w, hm, d * 0.5f, 1, true);
                Cuerpo(c, -(w - wa) * 0.5f, 0f, d * 0.25f, wa, hm, d * 0.5f, 1, false);
                Parapeto(c, 0f, hm, -d * 0.25f, w, d * 0.5f);
                Parapeto(c, -(w - wa) * 0.5f, hm, d * 0.25f, wa, d * 0.5f);
                c.ColisionCaja(new Vector3(0f, hm * 0.5f, -d * 0.25f), new Vector3(w, hm, d * 0.5f));
                c.ColisionCaja(new Vector3(-(w - wa) * 0.5f, hm * 0.5f, d * 0.25f), new Vector3(wa, hm, d * 0.5f));
            }
            else if (tipo == "cuatro")
            {
                float hm = h * 0.7f;
                Cuerpo(c, 0f, 0f, 0f, w, hm, d, 2, true);
                c.Caja(marco, new Vector3(0f, hm * 0.5f, 0f), new Vector3(w + 0.2f, 0.18f, d + 0.2f), 0.04f);
                using (c.Grupo(new Vector3(0f, hm, 0f), default, new Vector3((w + 0.7f) / 1.414f, 1f, (d + 0.7f) / 1.414f)))
                    c.Tronco(techo, new Vector3(0f, (h - hm) * 0.5f, 0f), 1f, 0.12f, h - hm, new Vector3(0f, 45f, 0f), 4);
                Col(c, 0f, w, h, d);
            }
            else if (tipo == "porche")
            {
                float hm = h * 0.7f, dc = d * 0.65f, zc = -(d - dc) * 0.5f;
                using (c.Grupo(new Vector3(0f, 0f, zc), default))
                {
                    Cuerpo(c, 0f, 0f, 0f, w, hm, dc, 1, true);
                    DosAguas(c, w, hm, dc, h - hm);
                }
                float zf = d * 0.5f - 0.15f;
                c.Caja(marco, new Vector3(0f, 0.12f, d * 0.5f - (d - dc) * 0.5f), new Vector3(w, 0.24f, d - dc), 0.03f);
                for (int i = 0; i < 4; i++) c.Cilindro(marco, new Vector3((-0.46f + i * 0.3067f) * w, hm * 0.45f, zf), 0.1f, hm * 0.9f, default, 10);
                c.Caja(techo, new Vector3(0f, hm * 0.9f, d * 0.5f - (d - dc) * 0.5f - 0.05f), new Vector3(w + 0.3f, 0.14f, d - dc + 0.35f), 0.03f, new Vector3(7f, 0f, 0f));
                Col(c, zc, w, h, dc);
            }
            else if (tipo == "retiro")
            {
                float h1 = h * 0.52f, w2 = w * 0.55f, d2 = d * 0.65f;
                Cuerpo(c, 0f, 0f, 0f, w, h1, d, 0, false);
                Vidriera(c, w * 0.08f, d * 0.5f, w * 0.7f);
                Parapeto(c, 0f, h1, 0f, w, d);
                Cuerpo(c, (w - w2) * 0.5f - 0.1f, h1, -(d - d2) * 0.5f + 0.1f, w2, h - h1 - 0.45f, d2, 1, false);
                Parapeto(c, (w - w2) * 0.5f - 0.1f, h - 0.45f, -(d - d2) * 0.5f + 0.1f, w2, d2);
                c.Tubo(marco, new[] { new Vector3(-w * 0.3f, h1, 0f), new Vector3(-w * 0.3f, h + 0.9f, 0f) }, 0.05f, 6);
                c.Cilindro(techo, new Vector3(-w * 0.3f, h + 0.7f, 0f), 0.4f, 0.08f, new Vector3(70f, 0f, 0f), 14);
                c.ColisionCaja(new Vector3(0f, h1 * 0.5f, 0f), new Vector3(w, h1, d));
                c.ColisionCaja(new Vector3((w - w2) * 0.5f, (h + h1) * 0.5f, -(d - d2) * 0.5f), new Vector3(w2, h - h1, d2));
            }
            else if (tipo == "angosta")
            {
                float hm = h * 0.82f, sube = h - hm;
                Cuerpo(c, 0f, 0f, 0f, w, hm, d, 2, true);
                c.Extrusion(pared, new Vector3(0f, hm, 0f), new[] { new Vector2(-d * 0.5f, 0f), new Vector2(d * 0.5f, 0f), new Vector2(-d * 0.5f, sube) }, w, new Vector3(0f, -90f, 0f), 0.02f);
                float ang = Mathf.Atan2(sube, d) * Mathf.Rad2Deg;
                c.Caja(techo, new Vector3(0f, hm + sube * 0.5f + 0.08f, 0f), new Vector3(w + 0.4f, 0.12f, Mathf.Sqrt(d * d + sube * sube) + 0.6f), 0.03f, new Vector3(ang, 0f, 0f));
                c.Escalera(marco, new Vector3(w * 0.5f + 0.5f, 0f, 0f), 1f, hm * 0.5f, d * 0.8f, 9);
                c.Caja(marco, new Vector3(w * 0.5f + 0.5f, hm * 0.5f - 0.05f, d * 0.4f + 0.3f), new Vector3(1f, 0.12f, 0.7f), 0.02f);
                c.Cilindro(marco, new Vector3(w * 0.5f + 0.9f, hm * 0.25f, d * 0.4f + 0.5f), 0.06f, hm * 0.5f, default, 8);
                Col(c, 0f, w, h, d);
            }
            else if (tipo == "recova")
            {
                float hm = h - 0.5f, dc = d * 0.68f, zc = -(d - dc) * 0.5f, zf = d * 0.5f - 0.2f;
                Cuerpo(c, 0f, 0f, zc, w, hm, dc, 0, false);
                for (int i = -1; i <= 1; i++) Vidriera(c, i * w * 0.31f, zc + dc * 0.5f, w * 0.22f);
                c.Caja(pared, new Vector3(0f, hm - 0.35f, zf), new Vector3(w, 0.7f, 0.4f), 0.04f);
                c.Caja(techo, new Vector3(0f, hm + 0.04f, d * 0.5f - (d - dc) * 0.5f), new Vector3(w, 0.14f, d - dc), 0.03f);
                float paso = w / 4f;
                for (int i = 0; i <= 4; i++) c.Caja(pared, new Vector3(Mathf.Clamp(-w * 0.5f + i * paso, -w * 0.5f + 0.2f, w * 0.5f - 0.2f), (hm - 0.6f) * 0.5f, zf), new Vector3(0.4f, hm - 0.6f, 0.4f), 0.05f);
                for (int i = 0; i < 4; i++) c.Arco(marco, new Vector3(-w * 0.5f + (i + 0.5f) * paso, hm - 1.55f, zf), paso - 0.4f, 0.75f, 0.14f, 0.3f, default, 10);
                Parapeto(c, 0f, hm, zc, w, dc);
                Col(c, zc, w, h, dc);
            }
            else
            {
                float hm = h * 0.62f, fl = h - hm;
                Cuerpo(c, 0f, 0f, 0f, w, hm, d, 1, true);
                var pts = new Vector2[13];
                for (int i = 0; i < 13; i++) { float a = Mathf.PI * i / 12f; pts[i] = new Vector2(-Mathf.Cos(a) * w * 0.5f, Mathf.Sin(a) * fl); }
                c.Extrusion(techo, new Vector3(0f, hm, 0f), pts, d + 0.3f, default, 0.03f);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(marco, new Vector3(0f, hm + fl * 0.45f, s * (d * 0.5f + 0.16f)), fl * 0.25f, 0.08f, new Vector3(90f, 0f, 0f), 16);
                c.Cilindro(pared, new Vector3(w * 0.3f, hm + fl * 0.8f, 0f), 0.22f, fl * 1.1f, default, 10);
                Col(c, 0f, w, h, d);
            }
        }

        static void Col(ConstructorGeo c, float z, float w, float h, float d) => c.ColisionCaja(new Vector3(0f, h * 0.5f, z), new Vector3(w, h, d));

        void Cuerpo(ConstructorGeo c, float x, float y, float z, float w, float h, float d, int pisos, bool puerta)
        {
            c.Caja(pared, new Vector3(x, y + h * 0.5f, z), new Vector3(w, h, d), 0.05f);
            Lisa(c, marco, new Vector3(x, y + 0.14f, z), new Vector3(w + 0.1f, 0.28f, d + 0.1f));
            float ph = pisos > 0 ? h / pisos : h;
            for (int p = 0; p < pisos; p++)
            {
                float yv = y + p * ph + Mathf.Min(ph * 0.55f, 1.55f);
                int n = Mathf.Max(1, Mathf.FloorToInt(w / 2.7f));
                for (int i = 0; i < n; i++)
                {
                    float xv = x - w * 0.5f + (i + 0.5f) * w / n;
                    if (p == 0 && puerta && i == n / 2)
                    {
                        Lisa(c, marco, new Vector3(xv, y + 1.1f, z + d * 0.5f), new Vector3(1f, 2.2f, 0.14f));
                        Lisa(c, techo, new Vector3(xv, y + 2.3f, z + d * 0.5f + 0.15f), new Vector3(1.3f, 0.1f, 0.45f));
                    }
                    else Ventana(c, new Vector3(xv, yv, z + d * 0.5f), 0f);
                    Ventana(c, new Vector3(xv, yv, z - d * 0.5f), 180f);
                }
                Ventana(c, new Vector3(x + w * 0.5f, yv, z), 90f);
                Ventana(c, new Vector3(x - w * 0.5f, yv, z), -90f);
            }
        }

        void Ventana(ConstructorGeo c, Vector3 p, float rumbo)
        {
            using (c.Grupo(p, new Vector3(0f, rumbo, 0f)))
            {
                Lisa(c, marco, Vector3.zero, new Vector3(0.95f, 1.1f, 0.1f));
                using (c.Detalle())
                {
                    Lisa(c, "vidrio", new Vector3(0f, 0f, 0.05f), new Vector3(0.78f, 0.93f, 0.03f));
                    Lisa(c, marco, new Vector3(0f, 0f, 0.07f), new Vector3(0.06f, 0.93f, 0.03f));
                    Lisa(c, pared, new Vector3(0f, -0.6f, 0.07f), new Vector3(1.1f, 0.1f, 0.18f));
                }
            }
        }

        void Vidriera(ConstructorGeo c, float x, float z, float ancho)
        {
            c.Caja(marco, new Vector3(x, 1.2f, z), new Vector3(ancho, 2.4f, 0.12f), 0.02f);
            int n = Mathf.Max(2, Mathf.RoundToInt(ancho / 1.2f));
            for (int i = 0; i < n; i++) Lisa(c, "vidrio", new Vector3(x - ancho * 0.5f + (i + 0.5f) * ancho / n, 1.35f, z + 0.07f), new Vector3(ancho / n - 0.1f, 1.8f, 0.03f));
        }

        void Parapeto(ConstructorGeo c, float x, float y, float z, float w, float d)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                c.Caja(pared, new Vector3(x, y + 0.22f, z + s * (d * 0.5f - 0.1f)), new Vector3(w, 0.45f, 0.2f), 0.03f);
                c.Caja(pared, new Vector3(x + s * (w * 0.5f - 0.1f), y + 0.22f, z), new Vector3(0.2f, 0.45f, d - 0.4f), 0.03f);
            }
        }

        void DosAguas(ConstructorGeo c, float w, float y, float d, float sube)
        {
            c.Extrusion(pared, new Vector3(0f, y, 0f), new[] { new Vector2(-d * 0.5f, 0f), new Vector2(d * 0.5f, 0f), new Vector2(0f, sube) }, w, new Vector3(0f, 90f, 0f), 0.02f);
            float ang = Mathf.Atan2(sube, d * 0.5f) * Mathf.Rad2Deg, l = Mathf.Sqrt(d * d * 0.25f + sube * sube) + 0.35f;
            for (int s = -1; s <= 1; s += 2)
                c.Caja(techo, new Vector3(0f, y + sube * 0.5f + 0.04f, s * (d * 0.25f + 0.1f)), new Vector3(w + 0.4f, 0.12f, l), 0.03f, new Vector3(s * ang, 0f, 0f));
            c.Cilindro(techo, new Vector3(0f, y + sube + 0.09f, 0f), 0.09f, w + 0.4f, new Vector3(0f, 0f, 90f), 8);
        }
    }
}
