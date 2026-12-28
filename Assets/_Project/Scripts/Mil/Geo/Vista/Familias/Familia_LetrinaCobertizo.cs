using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Casillas rurales. E: tipo (letrina|herramientas|gallinero|garita|lenera|establo|doble|perrera|ducha|palomar)
    [FamiliaMil("letrina_cobertizo", "rural")]
    public sealed class Familia_LetrinaCobertizo : IFamiliaGeo
    {
        // Tabla de canto vivo (12 triángulos) para piezas chicas o repetidas.
        static void Liston(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "letrina");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string pared = c.Mat("m1", "madera"), marco = c.Mat("m2", "madera_oscura"), techo = c.Mat("m3", "oxido"), hierro = c.Mat("m4", "acero_oscuro");

            // Paredes como paño con perfil lateral inclinado (frente en +Z más alto que el fondo).
            void Caseta(float x, float y, float z, float an, float fo, float adelante, float atras, bool tablas = true)
            {
                c.Extrusion(pared, new Vector3(x, y, z),
                    new[] { new Vector2(-fo * 0.5f, 0f), new Vector2(fo * 0.5f, 0f), new Vector2(fo * 0.5f, atras), new Vector2(-fo * 0.5f, adelante) }, an, new Vector3(0f, 90f, 0f), 0.02f);
                if (!tablas) return;
                using (c.Detalle())
                {
                    int n = Mathf.Max(2, Mathf.RoundToInt(an / 0.3f));
                    for (int i = 0; i <= n; i++)
                    {
                        float px = x - an * 0.5f + an * i / n;
                        Liston(c, marco, new Vector3(px, y + adelante * 0.5f, z + fo * 0.5f), new Vector3(0.035f, adelante, 0.035f));
                        Liston(c, marco, new Vector3(px, y + atras * 0.5f, z - fo * 0.5f), new Vector3(0.035f, atras, 0.035f));
                    }
                }
            }
            void Puerta(float x, float y, float z, float an, float al)
            {
                Liston(c, marco, new Vector3(x, y + al * 0.5f, z + 0.035f), new Vector3(an, al, 0.05f));
                using (c.Detalle())
                {
                    Liston(c, pared, new Vector3(x, y + al * 0.5f, z + 0.07f), new Vector3(an * 1.1f, 0.07f, 0.025f), new Vector3(0f, 0f, Mathf.Atan2(al * 0.7f, an) * Mathf.Rad2Deg));
                    c.Esfera(hierro, new Vector3(x + an * 0.35f, y + al * 0.48f, z + 0.09f), Vector3.one * 0.035f, default, 8);
                }
            }
            void UnAgua(float x, float z, float an, float fo, float adelante, float atras)
            {
                float ang = Mathf.Atan2(adelante - atras, fo) * Mathf.Rad2Deg, largo = Mathf.Sqrt(fo * fo + (adelante - atras) * (adelante - atras)) + 0.4f;
                var centro = new Vector3(x, (adelante + atras) * 0.5f + 0.04f, z);
                using (c.Grupo(centro, new Vector3(-ang, 0f, 0f)))
                {
                    Liston(c, techo, Vector3.zero, new Vector3(an + 0.35f, 0.07f, largo));
                    using (c.Detalle())
                        for (int i = 0; i < 6; i++) c.Cilindro(techo, new Vector3(-an * 0.5f + an * i / 5f, 0.04f, 0f), 0.028f, largo, new Vector3(90f, 0f, 0f), 6);
                }
            }
            void DosAguas(float y, float an, float fo, float alto)
            {
                c.Extrusion(pared, new Vector3(0f, y, 0f), new[] { new Vector2(-an * 0.5f, 0f), new Vector2(an * 0.5f, 0f), new Vector2(0f, alto) }, fo, default, 0.015f);
                float ang = Mathf.Atan2(alto, an * 0.5f) * Mathf.Rad2Deg, largo = Mathf.Sqrt(an * an * 0.25f + alto * alto) + 0.22f;
                for (int s = -1; s <= 1; s += 2)
                    using (c.Grupo(new Vector3(s * (an * 0.25f + 0.07f), y + alto * 0.5f + 0.02f, 0f), new Vector3(0f, 0f, -s * ang)))
                    {
                        Liston(c, techo, Vector3.zero, new Vector3(largo, 0.07f, fo + 0.3f));
                        using (c.Detalle())
                            for (int i = 0; i < 5; i++) c.Cilindro(techo, new Vector3(0f, 0.04f, -fo * 0.5f + fo * i / 4f), 0.026f, largo, new Vector3(0f, 0f, 90f), 6);
                    }
                c.Cilindro(marco, new Vector3(0f, y + alto + 0.08f, 0f), 0.06f, fo + 0.34f, new Vector3(90f, 0f, 0f), 8);
            }
            void Poste(float x, float z, float al, float g = 0.11f) => Liston(c, marco, new Vector3(x, al * 0.5f, z), new Vector3(g, al, g));

            if (tipo == "letrina")
            {
                Caseta(0f, 0f, 0f, w, d, h, h * 0.86f);
                Puerta(0f, 0.08f, d * 0.5f, w * 0.62f, h * 0.76f);
                UnAgua(0f, 0f, w, d, h, h * 0.86f);
                c.Cilindro(hierro, new Vector3(-w * 0.28f, h * 1.02f, -d * 0.3f), 0.06f, h * 0.3f, default, 10);
                c.Cupula(hierro, new Vector3(-w * 0.28f, h * 1.17f, -d * 0.3f), 0.11f, 0.07f, default, 10);
                c.Toro(c.Mat("m4", "acero_oscuro"), new Vector3(0f, h * 0.85f, d * 0.5f + 0.07f), 0.09f, 0.018f, new Vector3(90f, 0f, 0f), 14, 5);
                c.Caja(marco, new Vector3(0f, 0.06f, d * 0.5f + 0.2f), new Vector3(w * 0.8f, 0.12f, 0.4f), 0.025f);
            }
            else if (tipo == "herramientas")
            {
                float muro = h * 0.68f;
                Caseta(0f, 0f, 0f, w, d, muro, muro, false);
                DosAguas(muro, w, d, h - muro);
                Puerta(-w * 0.18f, 0f, d * 0.5f, w * 0.34f, muro * 0.92f);
                Liston(c, marco, new Vector3(w * 0.26f, muro * 0.6f, d * 0.5f), new Vector3(w * 0.26f, muro * 0.34f, 0.07f));
                Liston(c, hierro, new Vector3(w * 0.26f, muro * 0.6f, d * 0.5f + 0.035f), new Vector3(w * 0.2f, muro * 0.26f, 0.02f));
                for (int i = 0; i < 3; i++)
                {
                    float z = -d * 0.25f + d * 0.22f * i;
                    c.Tubo(marco, new[] { new Vector3(w * 0.5f + 0.3f, 0f, z), new Vector3(w * 0.5f + 0.02f, muro * 0.82f, z) }, 0.025f, 6);
                    Liston(c, techo, new Vector3(w * 0.5f + 0.3f, 0.09f, z), new Vector3(0.05f, 0.18f, 0.22f));
                }
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) Liston(c, marco, new Vector3(sx * w * 0.5f, muro * 0.5f, sz * d * 0.5f), new Vector3(0.1f, muro, 0.1f));
            }
            else if (tipo == "gallinero")
            {
                float piso = h * 0.3f, muro = h * 0.4f;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) Poste(sx * w * 0.44f, sz * d * 0.42f, piso + 0.05f);
                Liston(c, marco, new Vector3(0f, piso, 0f), new Vector3(w * 1.06f, 0.1f, d * 1.06f));
                Caseta(0f, piso, 0f, w, d, muro, muro);
                DosAguas(piso + muro, w, d, h - piso - muro);
                Liston(c, hierro, new Vector3(0f, piso + muro * 0.32f, d * 0.5f + 0.02f), new Vector3(0.36f, muro * 0.6f, 0.05f));
                float largo = piso * 2.4f, ang = Mathf.Asin(piso / largo) * Mathf.Rad2Deg;
                using (c.Grupo(new Vector3(0f, piso * 0.5f, d * 0.5f + largo * 0.46f), new Vector3(ang, 0f, 0f)))
                {
                    Liston(c, pared, Vector3.zero, new Vector3(0.4f, 0.05f, largo));
                    for (int i = 0; i < 6; i++) Liston(c, marco, new Vector3(0f, 0.035f, -largo * 0.4f + largo * 0.16f * i), new Vector3(0.4f, 0.025f, 0.04f));
                }
                for (int i = 0; i < 6; i++) Poste(w * 0.5f + 0.2f + i * 0.28f, d * 0.5f, 0.75f, 0.06f);
                for (int k = 1; k <= 2; k++) Liston(c, marco, new Vector3(w * 0.5f + 0.82f, 0.3f * k, d * 0.5f), new Vector3(1.55f, 0.04f, 0.03f));
                Poste(w * 0.5f + 0.02f, d * 0.5f, 0.75f, 0.06f);
            }
            else if (tipo == "garita")
            {
                float r = w * 0.5f;
                c.Cilindro(c.Mat("m4", "acero_oscuro"), new Vector3(0f, 0.08f, 0f), r * 1.2f, 0.16f, default, 8);
                c.Cilindro(pared, new Vector3(0f, h * 0.24f, 0f), r, h * 0.42f, default, 8);
                for (int i = 0; i < 8; i++)
                {
                    var p = G.Eje(Vector3.up, i * 45f + 22.5f) * Vector3.forward * r * 0.95f;
                    Liston(c, marco, p + Vector3.up * h * 0.57f, new Vector3(0.09f, h * 0.28f, 0.09f));
                }
                c.Toro(marco, new Vector3(0f, h * 0.45f, 0f), r, 0.05f, default, 16, 6);
                c.Cilindro(marco, new Vector3(0f, h * 0.73f, 0f), r * 1.02f, h * 0.06f, default, 8);
                c.Tronco(techo, new Vector3(0f, h * 0.87f, 0f), r * 1.4f, 0.06f, h * 0.23f, default, 8);
                c.Esfera(hierro, new Vector3(0f, h * 0.995f, 0f), Vector3.one * 0.08f, default, 8);
                Puerta(0f, 0.14f, r * 0.9f, r * 0.7f, h * 0.38f);
            }
            else if (tipo == "lenera")
            {
                int n = f.I("n", 3);
                for (int i = 0; i <= n; i++) { float x = -w * 0.5f + w * i / n; Poste(x, d * 0.45f, h); Poste(x, -d * 0.45f, h * 0.76f); }
                UnAgua(0f, 0f, w, d, h, h * 0.76f);
                for (int k = 0; k < 3; k++) Liston(c, pared, new Vector3(0f, h * (0.18f + 0.22f * k), -d * 0.49f), new Vector3(w, h * 0.17f, 0.05f));
                var az = c.Azar(2);
                const float r = 0.14f;
                int cols = Mathf.FloorToInt((w - 0.3f) / (r * 2.05f));
                for (int j = 0; j < 4; j++)
                    for (int i = 0; i < cols - j; i++)
                        c.Cilindro(c.Mat("m2", "madera_oscura"), new Vector3(-w * 0.5f + 0.3f + i * r * 2.05f + j * r, r + j * r * 1.75f, az.Azar(-0.05f, 0.05f)), r, d * 0.6f, new Vector3(90f, 0f, 0f), 8);
            }
            else if (tipo == "establo")
            {
                int n = f.I("n", 3);
                Caseta(0f, 0f, -d * 0.45f, w, d * 0.1f, h, h * 0.97f);
                for (int i = 0; i <= n; i++)
                {
                    float x = -w * 0.5f + w * i / n;
                    Poste(x, d * 0.46f, h, 0.16f);
                    Liston(c, pared, new Vector3(x, h * 0.3f, -d * 0.1f), new Vector3(0.09f, h * 0.55f, d * 0.65f));
                    Poste(x, d * 0.22f, h * 0.62f, 0.1f);
                }
                UnAgua(0f, 0f, w, d, h * 1.18f, h * 0.99f);
                Liston(c, marco, new Vector3(0f, h * 1.08f, d * 0.46f), new Vector3(w, h * 0.17f, 0.1f));
                for (int i = 0; i < n; i++)
                    c.Bolsa(c.Mat("m4", "hoja_seca"), new Vector3(-w * 0.5f + w * (i + 0.5f) / n, 0.22f, -d * 0.2f), new Vector3(w / n * 0.65f, 0.45f, 0.7f), new Vector3(0f, i * 13f, 0f));
            }
            else if (tipo == "doble")
            {
                Caseta(0f, 0f, 0f, w, d, h * 0.86f, h);
                for (int s = -1; s <= 1; s += 2)
                {
                    Puerta(s * w * 0.24f, 0.2f, d * 0.5f, w * 0.34f, h * 0.62f);
                    Liston(c, c.Mat("m4", "acero_oscuro"), new Vector3(s * w * 0.24f, h * 0.76f, d * 0.5f + 0.03f), new Vector3(0.26f, 0.12f, 0.04f));
                }
                UnAgua(0f, 0f, w, d, h * 0.86f, h);
                c.Caja(marco, new Vector3(0f, 0.1f, d * 0.5f + 0.35f), new Vector3(w * 1.05f, 0.2f, 0.7f), 0.03f);
                for (int s = -1; s <= 1; s++) Liston(c, pared, new Vector3(s * w * 0.5f, h * 0.45f, d * 0.5f + 0.45f), new Vector3(0.07f, h * 0.7f, 0.9f));
            }
            else if (tipo == "perrera")
            {
                float muro = h * 0.6f;
                Liston(c, marco, new Vector3(0f, 0.05f, 0f), new Vector3(w * 1.1f, 0.1f, d * 1.1f));
                Caseta(0f, 0.08f, 0f, w, d, muro, muro);
                DosAguas(muro + 0.08f, w, d, h - muro);
                c.Extrusion(hierro, new Vector3(0f, 0.1f, d * 0.5f + 0.03f), new[] { new Vector2(-w * 0.2f, 0f), new Vector2(w * 0.2f, 0f), new Vector2(w * 0.2f, muro * 0.55f), new Vector2(w * 0.1f, muro * 0.8f), new Vector2(-w * 0.1f, muro * 0.8f), new Vector2(-w * 0.2f, muro * 0.55f) }, 0.04f);
                c.Cilindro(c.Mat("m4", "acero_oscuro"), new Vector3(w * 0.45f, 0.06f, d * 0.75f), 0.14f, 0.12f, default, 12);
                Poste(-w * 0.6f, d * 0.7f, 0.5f, 0.07f);
                c.Tubo(hierro, new[] { new Vector3(-w * 0.6f, 0.45f, d * 0.7f), new Vector3(-w * 0.4f, 0.03f, d * 0.75f), new Vector3(-w * 0.05f, 0.03f, d * 0.65f), new Vector3(0f, 0.15f, d * 0.5f) }, 0.018f, 5);
            }
            else if (tipo == "ducha")
            {
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) Poste(sx * w * 0.47f, sz * d * 0.47f, h * 0.76f);
                Liston(c, marco, new Vector3(0f, 0.08f, 0f), new Vector3(w, 0.16f, d));
                string lona = c.Mat("m1", "lona");
                for (int s = -1; s <= 1; s += 2) Liston(c, lona, new Vector3(s * w * 0.47f, h * 0.4f, 0f), new Vector3(0.05f, h * 0.55f, d * 0.92f));
                Liston(c, lona, new Vector3(0f, h * 0.4f, -d * 0.47f), new Vector3(w * 0.92f, h * 0.55f, 0.05f));
                Liston(c, lona, new Vector3(-w * 0.22f, h * 0.4f, d * 0.47f), new Vector3(w * 0.46f, h * 0.55f, 0.05f));
                Liston(c, marco, new Vector3(0f, h * 0.75f, 0f), new Vector3(w * 1.08f, 0.09f, d * 1.08f));
                c.Cilindro(c.Mat("m3", "oxido"), new Vector3(0f, h * 0.89f, 0f), h * 0.11f, w * 0.95f, new Vector3(0f, 0f, 90f), 14);
                c.Tubo(hierro, new[] { new Vector3(w * 0.3f, h * 0.85f, 0f), new Vector3(w * 0.3f, h * 0.66f, 0f), new Vector3(0f, h * 0.66f, 0f) }, 0.025f, 6);
                c.Tronco(hierro, new Vector3(0f, h * 0.635f, 0f), 0.09f, 0.03f, 0.07f, default, 10);
                for (int s = -1; s <= 1; s += 2) c.Toro(hierro, new Vector3(s * w * 0.3f, h * 0.89f, 0f), h * 0.112f, 0.02f, new Vector3(0f, 0f, 90f), 14, 5);
                c.Cilindro(hierro, new Vector3(0f, h * 1.0f, 0f), 0.09f, 0.06f, default, 10);
                c.Cilindro(c.Mat("m4", "acero_oscuro"), new Vector3(w * 0.22f, 0.3f, -d * 0.15f), 0.17f, 0.3f, default, 12);
            }
            else   // palomar: caja elevada sobre un mástil
            {
                float piso = h * 0.55f, muro = h * 0.25f;
                c.Cilindro(marco, new Vector3(0f, piso * 0.5f, 0f), 0.11f, piso, default, 10);
                for (int i = 0; i < 4; i++)
                {
                    var p = G.Eje(Vector3.up, i * 90f) * Vector3.forward;
                    c.Tubo(marco, new[] { p * 0.6f, p * 0.08f + Vector3.up * piso * 0.45f }, 0.045f, 6);
                }
                Liston(c, marco, new Vector3(0f, piso, 0.1f), new Vector3(w * 1.15f, 0.09f, d * 1.35f));
                Caseta(0f, piso, 0f, w, d, muro, muro, false);
                DosAguas(piso + muro, w, d, h - piso - muro);
                for (int j = 0; j < 2; j++)
                    for (int i = 0; i < 3; i++)
                        c.Cilindro(hierro, new Vector3((i - 1) * w * 0.28f, piso + muro * (0.3f + 0.42f * j), d * 0.5f), 0.085f, 0.05f, new Vector3(90f, 0f, 0f), 12);
                c.ColisionCapsula(new Vector3(0f, piso * 0.5f, 0f), 0.15f, piso);
                c.ColisionCaja(new Vector3(0f, (piso + h) * 0.5f, 0f), new Vector3(w, h - piso, d));
            }
        }
    }
}
