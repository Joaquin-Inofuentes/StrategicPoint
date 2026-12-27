using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanzallamas con sus tanques. E: tanques(doble|triple|unico|esfera|bajo|tambor|lateral), lanza(recta|doble|curva|ancha|abanico),
    // escudo(0|1), culata(0|1), armazon(mochila|carro), manometro.
    [FamiliaMil("lanzallamas", "pesadas")]
    public sealed class Familia_Lanzallamas : IFamiliaDePieza
    {
        const float Y = 0.27f;   // eje de la lanza
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var metal = Mat.MetalOscuro; var tanque = Mat.Acento;
            string tanques = f.Texto("tanques", "doble"), lanza = f.Texto("lanza", "recta");

            // cuerpo de la lanza con empunadura
            c.Caja(metal, new Vector3(0f, Y, 0.02f), new Vector3(0.065f, 0.085f, 0.24f), 0.016f);
            c.Perfil(Mat.Goma, new[] { new Vector2(-0.075f, Y - 0.035f), new Vector2(-0.020f, Y - 0.035f), new Vector2(-0.052f, Y - 0.155f), new Vector2(-0.11f, Y - 0.145f) }, 0.044f, 0f, 0.82f);
            c.Cable(metal, 0.006f, 6, new Vector3(0f, Y - 0.04f, 0.045f), new Vector3(0f, Y - 0.09f, 0.035f), new Vector3(0f, Y - 0.085f, -0.045f));

            float fin = lanza == "curva" ? 0.60f : lanza == "ancha" ? 0.46f : 0.66f;
            var boca = new Vector3(0f, Y, fin);
            if (lanza == "recta")
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, Y, 0.38f), 0.023f, 0.50f, Eje.Z, 12);
                c.Repetir(5, i => c.Cilindro(metal, new Vector3(0f, Y, 0.42f + i * 0.035f), 0.036f, 0.014f, Eje.Z, 12));
                Boquilla(c, 0f, Y, fin, 0.040f);
            }
            else if (lanza == "doble")
            {
                c.Simetrico(s => { c.Cilindro(Mat.Metal, new Vector3(s * 0.036f, Y, 0.38f), 0.019f, 0.50f, Eje.Z, 10); Boquilla(c, s * 0.036f, Y, fin, 0.032f); });
                c.Repetir(3, i => c.Caja(metal, new Vector3(0f, Y, 0.20f + i * 0.17f), new Vector3(0.12f, 0.055f, 0.03f), 0.008f));
            }
            else if (lanza == "curva")
            {
                c.Cable(Mat.Metal, 0.023f, 10, new Vector3(0f, Y, 0.12f), new Vector3(0f, Y, 0.34f), new Vector3(0f, Y + 0.02f, 0.45f), new Vector3(0f, Y + 0.10f, 0.56f));
                c.Revolucion(metal, new Vector3(0f, Y + 0.10f, 0.56f), new Vector3(0f, 0.6f, 0.8f), 12, new Vector2(0.028f, 0f), new Vector2(0.050f, 0.04f), new Vector2(0.050f, 0.09f), new Vector2(0.030f, 0.09f));
                c.Cono(Mat.LuzAmbar, new Vector3(0f, Y + 0.166f, 0.648f), 0.022f, 0f, 0.05f, Eje.Z, 8);
                boca = new Vector3(0f, Y + 0.17f, 0.66f);
            }
            else if (lanza == "ancha")
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, Y, 0.21f), 0.040f, 0.16f, Eje.Z, 12);
                c.Revolucion(metal, new Vector3(0f, Y, 0.28f), Eje.Z, 14, new Vector2(0.045f, 0f), new Vector2(0.06f, 0.05f), new Vector2(0.11f, 0.18f), new Vector2(0.092f, 0.18f), new Vector2(0.03f, 0.05f));
                c.Repetir(14, i =>
                {
                    float a = i * Mathf.PI * 2f / 14f, b = (i + 1) * Mathf.PI * 2f / 14f;
                    c.Barra(Mat.Laton, new Vector3(Mathf.Cos(a) * 0.10f, Y + Mathf.Sin(a) * 0.10f, 0.462f), new Vector3(Mathf.Cos(b) * 0.10f, Y + Mathf.Sin(b) * 0.10f, 0.462f), 0.012f, 6);
                });
                c.Cilindro(Mat.LuzAmbar, new Vector3(0f, Y, 0.34f), 0.03f, 0.02f, Eje.Z, 10);
            }
            else // abanico: tobera plana y ancha
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, Y, 0.34f), 0.025f, 0.42f, Eje.Z, 12);
                c.Planta(metal, new[] { new Vector2(-0.03f, 0.50f), new Vector2(0.03f, 0.50f), new Vector2(0.14f, 0.66f), new Vector2(-0.14f, 0.66f) }, 0.05f, Y, 0.9f);
                c.Caja(Mat.LuzAmbar, new Vector3(0f, Y, 0.662f), new Vector3(0.24f, 0.016f, 0.008f));
            }
            c.Boca(boca);
            c.Barra(Mat.Goma, new Vector3(0f, Y - 0.03f, 0.19f), new Vector3(0f, Y - 0.15f, 0.20f), 0.022f, 10);
            if (f.Si("escudo"))
            {
                c.Frente(tanque, new[] { new Vector2(-0.16f, Y - 0.10f), new Vector2(0.16f, Y - 0.10f), new Vector2(0.17f, Y + 0.08f), new Vector2(0.09f, Y + 0.17f), new Vector2(-0.09f, Y + 0.17f), new Vector2(-0.17f, Y + 0.08f) }, 0.022f, 0.22f, 0.92f);
                c.Caja(Mat.Negro, new Vector3(0f, Y + 0.10f, 0.232f), new Vector3(0.11f, 0.028f, 0.008f));
            }
            if (f.Si("culata"))
            {
                c.Barra(metal, new Vector3(0f, Y + 0.025f, -0.09f), new Vector3(0f, Y + 0.025f, -0.34f), 0.014f, 8);
                c.Barra(metal, new Vector3(0f, Y - 0.02f, -0.10f), new Vector3(0f, Y - 0.11f, -0.34f), 0.012f, 8);
                c.Caja(Mat.Goma, new Vector3(0f, Y - 0.045f, -0.355f), new Vector3(0.055f, 0.19f, 0.03f), 0.01f);
            }

            // tanques
            Vector3 toma = new Vector3(0f, Y - 0.03f, -0.10f);
            if (tanques == "bajo")
            {
                Tanque(c, tanque, new Vector3(0f, Y - 0.115f, 0.30f), 0.062f, 0.26f, Eje.Z);
                c.Caja(metal, new Vector3(0f, Y - 0.05f, 0.21f), new Vector3(0.03f, 0.08f, 0.03f), 0.006f);
                c.Cable(Mat.Goma, 0.012f, 8, new Vector3(0f, Y - 0.115f, 0.13f), new Vector3(0f, Y - 0.09f, 0.08f), new Vector3(0f, Y - 0.02f, 0.06f));
            }
            else if (tanques == "tambor")
            {
                c.Cilindro(tanque, new Vector3(0f, Y - 0.13f, 0.07f), 0.11f, 0.11f, Eje.X, 18);
                c.Simetrico(s => c.Cilindro(metal, new Vector3(s * 0.058f, Y - 0.13f, 0.07f), 0.05f, 0.014f, Eje.X, 12));
                c.Anillo(Mat.Amarillo, new Vector3(0f, Y - 0.13f, 0.07f), 0.11f, 0.012f, Eje.X, 18, 6);
                c.Caja(metal, new Vector3(0f, Y - 0.04f, 0.07f), new Vector3(0.05f, 0.03f, 0.08f), 0.006f);
                c.Simetrico(s => c.Cilindro(Mat.Laton, new Vector3(s * 0.07f, Y - 0.13f, 0.07f), 0.022f, 0.014f, Eje.X, 8));
            }
            else if (tanques == "lateral")
            {
                Tanque(c, tanque, new Vector3(-0.105f, Y - 0.02f, 0.0f), 0.058f, 0.34f, Eje.Z);
                Tanque(c, tanque, new Vector3(0.105f, Y - 0.02f, 0.0f), 0.058f, 0.34f, Eje.Z);
                c.Caja(metal, new Vector3(0f, Y - 0.02f, 0.06f), new Vector3(0.16f, 0.03f, 0.04f), 0.008f);
                c.Caja(metal, new Vector3(0f, Y - 0.02f, -0.08f), new Vector3(0.16f, 0.03f, 0.04f), 0.008f);
            }
            else
            {
                const float zt = -0.55f;
                float baseY = 0.03f;
                c.Caja(metal, new Vector3(0f, baseY, zt), new Vector3(0.34f, 0.04f, 0.19f), 0.012f);
                if (tanques == "doble")
                {
                    c.Simetrico(s => Tanque(c, tanque, new Vector3(s * 0.095f, baseY + 0.25f, zt), 0.085f, 0.40f, Eje.Y));
                    Tanque(c, Mat.Rojo, new Vector3(0f, baseY + 0.20f, zt + 0.08f), 0.035f, 0.22f, Eje.Y);
                    c.Caja(metal, new Vector3(0f, baseY + 0.33f, zt), new Vector3(0.08f, 0.05f, 0.05f), 0.01f);
                    toma = new Vector3(0.095f, baseY + 0.47f, zt);
                }
                else if (tanques == "triple")
                {
                    c.Simetrico(s => Tanque(c, tanque, new Vector3(s * 0.15f, baseY + 0.22f, zt), 0.068f, 0.34f, Eje.Y));
                    Tanque(c, tanque, new Vector3(0f, baseY + 0.33f, zt), 0.078f, 0.56f, Eje.Y);
                    c.Caja(metal, new Vector3(0f, baseY + 0.22f, zt), new Vector3(0.34f, 0.04f, 0.07f), 0.01f);
                    toma = new Vector3(0f, baseY + 0.64f, zt);
                }
                else if (tanques == "unico")
                {
                    Tanque(c, tanque, new Vector3(0f, baseY + 0.32f, zt), 0.13f, 0.52f, Eje.Y);
                    c.Anillo(Mat.Amarillo, new Vector3(0f, baseY + 0.32f, zt), 0.132f, 0.025f, Eje.Y, 16, 6);
                    toma = new Vector3(0f, baseY + 0.61f, zt);
                }
                else // esfera
                {
                    var o = new Vector3(0f, baseY + 0.34f, zt);
                    c.Esfera(tanque, o, 0.19f, 16, 10);
                    c.Anillo(metal, o, 0.192f, 0.028f, Eje.Y, 18, 6);
                    c.Cilindro(metal, new Vector3(0f, baseY + 0.08f, zt), 0.07f, 0.12f, Eje.Y, 10);
                    c.Cilindro(Mat.Laton, new Vector3(0f, baseY + 0.55f, zt), 0.035f, 0.06f, Eje.Y, 8);
                    toma = new Vector3(0f, baseY + 0.57f, zt);
                }
                if (f.Texto("armazon") == "carro")
                {
                    c.Simetrico(s => c.Rueda(s < 0f ? "RuedaI" : "RuedaD", new Vector3(s * 0.25f, 0.085f, zt - 0.02f), 0.11f, 0.055f));
                    c.Barra(metal, new Vector3(-0.25f, 0.085f, zt - 0.02f), new Vector3(0.25f, 0.085f, zt - 0.02f), 0.015f, 8);
                    c.Cable(Mat.Acero, 0.016f, 8, new Vector3(-0.14f, baseY, zt - 0.09f), new Vector3(-0.14f, baseY + 0.72f, zt - 0.17f), new Vector3(0.14f, baseY + 0.72f, zt - 0.17f), new Vector3(0.14f, baseY, zt - 0.09f));
                }
                else
                {
                    c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.11f, baseY, zt - 0.09f), new Vector3(s * 0.11f, baseY + 0.45f, zt - 0.09f), 0.014f, 8));
                    c.Barra(Mat.Acero, new Vector3(-0.11f, baseY + 0.45f, zt - 0.09f), new Vector3(0.11f, baseY + 0.45f, zt - 0.09f), 0.014f, 8);
                    c.Simetrico(s => c.Cable(Mat.Cuero, 0.014f, 6, new Vector3(s * 0.11f, baseY + 0.45f, zt - 0.09f), new Vector3(s * 0.13f, baseY + 0.35f, zt - 0.20f), new Vector3(s * 0.11f, baseY + 0.02f, zt - 0.10f)));
                }
                // manguera hasta la lanza
                c.Cable(Mat.Goma, 0.018f, 8, toma, toma + new Vector3(0f, 0.07f, 0.06f), new Vector3(0.10f, Y + 0.10f, -0.30f), new Vector3(0.06f, Y - 0.10f, -0.16f), new Vector3(0f, Y - 0.04f, -0.04f));
            }
            if (f.Si("manometro"))
            {
                c.Cilindro(Mat.Laton, new Vector3(0f, Y + 0.085f, -0.04f), 0.048f, 0.035f, Eje.Z, 14);
                c.Cilindro(Mat.Blanco, new Vector3(0f, Y + 0.085f, -0.060f), 0.037f, 0.006f, Eje.Z, 14);
                c.Caja(Mat.Rojo, new Vector3(0.008f, Y + 0.094f, -0.065f), new Vector3(0.006f, 0.032f, 0.003f), 0f, new Vector3(0f, 0f, -40f));
            }
        }

        static void Boquilla(ConstructorDePieza c, float x, float y, float fin, float r)
        {
            c.Tubo(Mat.MetalOscuro, new Vector3(x, y, fin - 0.04f), r, r * 0.6f, 0.08f, Eje.Z, 10);
            c.Barra(Mat.Laton, new Vector3(x, y - r, fin - 0.05f), new Vector3(x, y - r - 0.022f, fin + 0.02f), 0.007f, 6);
            c.Cono(Mat.LuzAmbar, new Vector3(x, y - r - 0.022f, fin + 0.04f), 0.014f, 0f, 0.045f, Eje.Z, 8);
        }

        // cilindro con fondos abombados y valvula
        static void Tanque(ConstructorDePieza c, Mat m, Vector3 o, float r, float largo, Eje eje)
        {
            float h = largo * 0.5f;
            c.Revolucion(m, o, eje, 14, new Vector2(0f, -h - r * 0.35f), new Vector2(r * 0.7f, -h - r * 0.2f), new Vector2(r, -h + r * 0.1f), new Vector2(r, h - r * 0.1f), new Vector2(r * 0.7f, h + r * 0.2f), new Vector2(0f, h + r * 0.35f));
            var d = eje == Eje.Y ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f);
            c.Cilindro(Mat.Laton, o + d * (h + r * 0.42f), r * 0.25f, r * 0.4f, eje, 8);
            c.Cilindro(Mat.MetalOscuro, o + d * (h * 0.45f), r * 1.07f, largo * 0.08f, eje, 14);
            c.Cilindro(Mat.MetalOscuro, o - d * (h * 0.45f), r * 1.07f, largo * 0.08f, eje, 14);
        }
    }
}
