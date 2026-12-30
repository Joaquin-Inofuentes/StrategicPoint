using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Terminales de pie. E: base(columna|pedestal|gabinete|tripode|atril), pantalla(plana|doble|crt|triple|holograma|columna_alta),
    // teclado(bandeja|botonera|inclinado|ninguno), extra(antena|camara|impresora|visera|cables|parlantes), asiento(0|1).
    [FamiliaMil("terminales", "mecanismos")]
    public sealed class Familia_Terminales : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "columna"), pant = f.Texto("pantalla", "plana"), tecl = f.Texto("teclado", "bandeja"), extra = f.Texto("extra", "antena");
            float y = 1.0f;   // altura del plano de trabajo
            float ancho = 0.7f;

            if (bas == "columna")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.04f, 0f), 0.3f, 0.08f, Eje.Y, 14);
                c.Cono(Mat.Acento, new Vector3(0f, 0.5f, 0f), 0.14f, 0.09f, 0.86f, Eje.Y, 10);
                c.Caja(Mat.Acento, new Vector3(0f, y - 0.05f, 0f), new Vector3(0.6f, 0.12f, 0.34f), 0.035f);
                ancho = 0.6f;
            }
            else if (bas == "pedestal")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.05f, 0f), new Vector3(0.82f, 0.1f, 0.58f), 0.03f);
                c.Perfil(Mat.Acento, new[] { new Vector2(-0.2f, 0.09f), new Vector2(0.12f, 0.09f), new Vector2(0.04f, 0.5f), new Vector2(0.22f, 0.92f), new Vector2(0.22f, 1f), new Vector2(-0.22f, 1f) }, 0.5f, 0f, 0.92f);
                c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(s * 0.28f, 0.55f, -0.08f), new Vector3(0.06f, 0.94f, 0.14f), 0.02f));
                ancho = 0.62f;
            }
            else if (bas == "gabinete")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.04f, 0f), new Vector3(1f, 0.08f, 0.6f), 0.02f);
                c.Caja(Mat.Acento, new Vector3(0f, 0.53f, 0f), new Vector3(0.95f, 0.92f, 0.55f), 0.06f);
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(-0.22f, 0.28f + i * 0.09f, 0.28f), new Vector3(0.34f, 0.035f, 0.02f), 0.004f));
                c.Caja(Mat.MetalOscuro, new Vector3(0.22f, 0.45f, 0.278f), new Vector3(0.34f, 0.6f, 0.025f), 0.008f);
                c.Repetir(3, i => c.Cilindro(i == 0 ? Mat.LuzAmbar : Mat.Acero, new Vector3(0.14f + i * 0.08f, 0.66f, 0.3f), 0.025f, 0.03f, Eje.Z, 8));
                ancho = 0.95f;
            }
            else if (bas == "tripode")
            {
                for (int i = 0; i < 3; i++)
                {
                    float g = i * Mathf.PI * 2f / 3f + Mathf.PI / 6f;
                    var pie = new Vector3(Mathf.Cos(g) * 0.5f, 0.03f, Mathf.Sin(g) * 0.5f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.72f, 0f), pie, 0.032f, 6);
                    c.Cilindro(Mat.Goma, pie, 0.06f, 0.05f, Eje.Y, 8);
                }
                c.Cilindro(Mat.Acero, new Vector3(0f, 0.82f, 0f), 0.05f, 0.3f, Eje.Y, 8);
                c.Caja(Mat.Acento, new Vector3(0f, y - 0.04f, 0f), new Vector3(0.56f, 0.1f, 0.36f), 0.03f);
                ancho = 0.56f;
            }
            else   // atril: dos patas laterales en A
            {
                c.Simetrico(s =>
                {
                    float x = s * 0.42f;
                    c.Perfil(Mat.Acento, new[] { new Vector2(-0.36f, 0f), new Vector2(-0.22f, 0f), new Vector2(0f, 0.72f), new Vector2(0.22f, 0f), new Vector2(0.36f, 0f), new Vector2(0.12f, 1.02f), new Vector2(-0.12f, 1.02f) }, 0.07f, x);
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.04f, 0f), new Vector3(0.9f, 0.08f, 0.34f), 0.025f);
                c.Barra(Mat.Acero, new Vector3(-0.42f, 0.35f, 0f), new Vector3(0.42f, 0.35f, 0f), 0.025f, 6);
                ancho = 0.84f;
            }

            // ---- teclado
            if (tecl == "bandeja")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.02f, 0.3f), new Vector3(ancho, 0.05f, 0.3f), 0.015f);
                c.Caja(Mat.Negro, new Vector3(-0.04f, y + 0.02f, 0.31f), new Vector3(ancho * 0.66f, 0.035f, 0.2f), 0.01f);
                c.Repetir(3, j => c.Repetir(6, i => c.Caja(Mat.Acero, new Vector3(-0.04f + (i - 2.5f) * ancho * 0.1f, y + 0.042f, 0.25f + j * 0.06f), new Vector3(ancho * 0.07f, 0.018f, 0.04f))));
            }
            else if (tecl == "inclinado")
            {
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(0.1f, y - 0.08f), new Vector2(0.48f, y - 0.06f), new Vector2(0.48f, y - 0.01f), new Vector2(0.1f, y + 0.14f) }, ancho, 0f, 0.95f);
                c.Repetir(3, j => c.Repetir(5, i => c.Caja(j == 0 && i == 4 ? Mat.Rojo : Mat.Blanco, new Vector3((i - 2f) * ancho * 0.16f, y + 0.103f - j * 0.038f, 0.21f + j * 0.095f), new Vector3(ancho * 0.11f, 0.028f, 0.065f), 0f, new Vector3(21f, 0f, 0f))));
            }
            else if (tecl == "botonera")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y - 0.01f, 0.27f), new Vector3(ancho * 0.9f, 0.1f, 0.24f), 0.03f);
                c.Repetir(4, i => c.Cilindro(i == 0 ? Mat.Rojo : i == 1 ? Mat.Amarillo : Mat.Acero, new Vector3((i - 1.5f) * ancho * 0.19f, y + 0.06f, 0.27f), 0.05f, 0.05f, Eje.Y, 10));
                c.Barra(Mat.Acero, new Vector3(ancho * 0.36f, y, 0.34f), new Vector3(ancho * 0.36f, y + 0.2f, 0.4f), 0.018f, 6);
                c.Esfera(Mat.Rojo, new Vector3(ancho * 0.36f, y + 0.2f, 0.4f), 0.045f, 8, 4);
            }

            // ---- pantallas (todas sobre el plano de trabajo, hacia +Z)
            float alto = y + 0.62f;
            if (pant == "plana") { c.Barra(Mat.Acero, new Vector3(0f, y, -0.1f), new Vector3(0f, y + 0.2f, -0.1f), 0.045f, 8); Monitor(c, new Vector3(0f, y + 0.4f, -0.06f), 0.74f, 0.48f, 0f, -8f, "Pantalla"); }
            else if (pant == "doble")
            {
                c.Barra(Mat.Acero, new Vector3(0f, y, -0.14f), new Vector3(0f, y + 0.4f, -0.14f), 0.045f, 8);
                c.Barra(Mat.Acero, new Vector3(-0.3f, y + 0.36f, -0.12f), new Vector3(0.3f, y + 0.36f, -0.12f), 0.03f, 6);
                Monitor(c, new Vector3(-0.3f, y + 0.4f, -0.03f), 0.46f, 0.62f, 22f, 0f, "PantallaIzq");
                Monitor(c, new Vector3(0.3f, y + 0.4f, -0.03f), 0.46f, 0.62f, -22f, 0f, "PantallaDer");
                alto = y + 0.71f;
            }
            else if (pant == "triple")
            {
                c.Barra(Mat.Acero, new Vector3(0f, y, -0.18f), new Vector3(0f, y + 0.36f, -0.18f), 0.045f, 8);
                c.Barra(Mat.Acero, new Vector3(-0.55f, y + 0.34f, -0.1f), new Vector3(0f, y + 0.34f, -0.18f), 0.03f, 6);
                c.Barra(Mat.Acero, new Vector3(0.55f, y + 0.34f, -0.1f), new Vector3(0f, y + 0.34f, -0.18f), 0.03f, 6);
                Monitor(c, new Vector3(0f, y + 0.36f, -0.13f), 0.54f, 0.4f, 0f, 0f, "Pantalla");
                Monitor(c, new Vector3(-0.55f, y + 0.36f, -0.01f), 0.5f, 0.4f, 34f, 0f, "PantallaIzq");
                Monitor(c, new Vector3(0.55f, y + 0.36f, -0.01f), 0.5f, 0.4f, -34f, 0f, "PantallaDer");
                alto = y + 0.56f;
            }
            else if (pant == "crt")
            {
                c.Casco(Mat.Acento, 0f, (-0.42f, 0.34f, y + 0.08f, y + 0.36f, 0.15f), (-0.12f, 0.68f, y + 0.01f, y + 0.6f, 0.12f), (0.1f, 0.68f, y + 0.01f, y + 0.6f, 0.12f));
                c.Caja(Mat.Negro, new Vector3(0f, y + 0.32f, 0.11f), new Vector3(0.56f, 0.44f, 0.04f), 0.015f);
                Imagen(c, new Vector3(0f, y + 0.32f, 0.138f), 0.46f, 0.34f, Quaternion.Euler(0f, 0f, 0f), "Pantalla");
                alto = y + 0.6f;
            }
            else if (pant == "columna_alta")
            {
                c.Caja(Mat.Acento, new Vector3(0f, y + 0.55f, -0.12f), new Vector3(0.56f, 1.14f, 0.14f), 0.05f);
                Imagen(c, new Vector3(0f, y + 0.66f, -0.04f), 0.44f, 0.72f, Quaternion.Euler(0f, 0f, 0f), "Pantalla");
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y + 1.17f, -0.12f), new Vector3(0.66f, 0.1f, 0.2f), 0.03f);
                alto = y + 1.22f;
            }
            else   // holograma
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y + 0.05f, -0.02f), 0.24f, 0.1f, Eje.Y, 16);
                c.Anillo(Mat.LuzCian, new Vector3(0f, y + 0.11f, -0.02f), 0.18f, 0.035f, Eje.Y, 18, 4);
                var on = c.NuevoGrupo("Holograma", new Vector3(0f, y + 0.55f, -0.02f), Mov.Giro, Vector3.up, 0.25f);
                c.En(on, () =>
                {
                    c.Anillo(Mat.LuzCian, new Vector3(0f, y + 0.52f, -0.02f), 0.27f, 0.028f, Eje.Y, 18, 4);
                    c.Anillo(Mat.LuzCian, new Vector3(0f, y + 0.52f, -0.02f), 0.27f, 0.028f, Eje.X, 18, 4);
                    c.Anillo(Mat.LuzCian, new Vector3(0f, y + 0.52f, -0.02f), 0.27f, 0.028f, Eje.Z, 18, 4);
                    c.Esfera(Mat.Azul, new Vector3(0f, y + 0.52f, -0.02f), 0.14f, 10, 5);
                });
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.22f, y, -0.14f), new Vector3(s * 0.36f, y + 0.55f, -0.14f), 0.025f, 6));
                alto = y + 0.82f;
            }

            // ---- extra
            if (extra == "antena")
            {
                c.Barra(Mat.MetalOscuro, new Vector3(0.32f, y - 0.1f, -0.2f), new Vector3(0.32f, alto + 0.45f, -0.2f), 0.022f, 6);
                c.Repetir(3, i => c.Barra(Mat.Acero, new Vector3(0.19f, alto + 0.12f + i * 0.13f, -0.2f), new Vector3(0.45f, alto + 0.12f + i * 0.13f, -0.2f), 0.014f, 5));
                c.Esfera(Mat.Rojo, new Vector3(0.32f, alto + 0.47f, -0.2f), 0.04f, 8, 4);
            }
            else if (extra == "camara")
            {
                c.Barra(Mat.MetalOscuro, new Vector3(0f, y, -0.22f), new Vector3(0f, alto + 0.18f, -0.22f), 0.025f, 6);
                c.Caja(Mat.Blanco, new Vector3(0f, alto + 0.24f, -0.14f), new Vector3(0.2f, 0.15f, 0.26f), 0.04f);
                c.Cilindro(Mat.Negro, new Vector3(0f, alto + 0.24f, 0.02f), 0.055f, 0.08f, Eje.Z, 10);
                c.Anillo(Mat.Acero, new Vector3(0f, alto + 0.24f, 0.05f), 0.06f, 0.02f, Eje.Z, 10, 4);
            }
            else if (extra == "impresora")
            {
                float x = ancho * 0.5f + 0.2f;
                c.Barra(Mat.MetalOscuro, new Vector3(ancho * 0.35f, y - 0.14f, 0f), new Vector3(x, y - 0.14f, 0f), 0.035f, 6);
                c.Caja(Mat.Gris, new Vector3(x, y - 0.06f, 0.02f), new Vector3(0.3f, 0.24f, 0.34f), 0.05f);
                c.Caja(Mat.Negro, new Vector3(x, y - 0.04f, 0.195f), new Vector3(0.22f, 0.03f, 0.02f), 0.003f);
                c.Cable(Mat.Blanco, 0.02f, 5, new Vector3(x, y - 0.04f, 0.19f), new Vector3(x, y - 0.1f, 0.3f), new Vector3(x, y - 0.36f, 0.32f));
                c.Caja(Mat.Blanco, new Vector3(x, y - 0.32f, 0.315f), new Vector3(0.18f, 0.28f, 0.008f));
            }
            else if (extra == "visera")
            {
                float w = pant == "triple" ? 1.5f : 1.0f;
                c.Simetrico(s => c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-0.3f, y - 0.05f), new Vector2(0.12f, y - 0.05f), new Vector2(0.3f, alto + 0.16f), new Vector2(-0.3f, alto + 0.08f) }, 0.04f, s * w * 0.5f));
                c.Perfil(Mat.Acento, new[] { new Vector2(-0.3f, alto + 0.06f), new Vector2(0.34f, alto + 0.15f), new Vector2(0.34f, alto + 0.21f), new Vector2(-0.3f, alto + 0.14f) }, w + 0.08f);
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * ancho * 0.45f, y - 0.06f, -0.1f), new Vector3(s * w * 0.5f, y, -0.1f), 0.025f, 6));
            }
            else if (extra == "cables")
            {
                c.Caja(Mat.Oliva, new Vector3(-0.66f, 0.17f, -0.18f), new Vector3(0.34f, 0.34f, 0.42f), 0.05f);
                c.Caja(Mat.LuzAmbar, new Vector3(-0.66f, 0.26f, 0.04f), new Vector3(0.14f, 0.05f, 0.02f), 0.004f);
                c.Cable(Mat.Negro, 0.028f, 5, new Vector3(-0.66f, 0.34f, -0.18f), new Vector3(-0.56f, 0.6f, -0.25f), new Vector3(-0.22f, 0.45f, -0.3f), new Vector3(-0.14f, y - 0.05f, -0.16f));
                c.Cable(Mat.Amarillo, 0.022f, 5, new Vector3(-0.66f, 0.1f, -0.38f), new Vector3(-0.2f, 0.03f, -0.52f), new Vector3(0.3f, 0.03f, -0.42f), new Vector3(0.1f, y - 0.08f, -0.14f));
            }
            else if (extra == "parlantes")
            {
                c.Simetrico(s =>
                {
                    float x = s * (ancho * 0.5f + 0.17f);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.35f, y - 0.05f, -0.12f), new Vector3(x, y - 0.05f, -0.12f), 0.03f, 6);
                    c.Caja(Mat.MetalOscuro, new Vector3(x, y + 0.12f, -0.12f), new Vector3(0.22f, 0.38f, 0.18f), 0.05f);
                    c.Cilindro(Mat.Acero, new Vector3(x, y + 0.06f, -0.02f), 0.08f, 0.03f, Eje.Z, 10);
                    c.Cilindro(Mat.Negro, new Vector3(x, y + 0.22f, -0.02f), 0.045f, 0.03f, Eje.Z, 8);
                });
            }

            if (f.Si("asiento"))
            {
                float z = 0.82f;
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.03f, z), 0.24f, 0.06f, Eje.Y, 10);
                c.Cilindro(Mat.Acero, new Vector3(0f, 0.26f, z), 0.05f, 0.44f, Eje.Y, 8);
                c.Cilindro(Mat.Cuero, new Vector3(0f, 0.52f, z), 0.22f, 0.1f, Eje.Y, 12);
            }
        }

        // Monitor plano: marco + imagen (apagada en reposo, encendida al usarlo).
        static void Monitor(ConstructorDePieza c, Vector3 p, float w, float h, float giroY, float giroX, string nombre)
        {
            var g = new Vector3(giroX, giroY, 0f); var q = Quaternion.Euler(g);
            c.Caja(Mat.MetalOscuro, p, new Vector3(w, h, 0.07f), 0.022f, g);
            Imagen(c, p + q * new Vector3(0f, 0f, 0.04f), w - 0.09f, h - 0.09f, q, nombre);
        }

        static void Imagen(ConstructorDePieza c, Vector3 p, float w, float h, Quaternion q, string nombre)
        {
            var e = q * Vector3.forward;
            var giro = new Vector3(-Mathf.Asin(e.y) * Mathf.Rad2Deg, Mathf.Atan2(e.x, e.z) * Mathf.Rad2Deg, 0f);
            c.Caja(Mat.Vidrio, p, new Vector3(w, h, 0.012f), 0f, giro);
            var on = c.NuevoGrupo(nombre, p, Mov.Muestra);
            c.En(on, () =>
            {
                c.Caja(Mat.Negro, p + q * new Vector3(0f, 0f, 0.008f), new Vector3(w * 0.96f, h * 0.94f, 0.008f), 0f, giro);
                for (int i = 0; i < 4; i++)
                    c.Caja(Mat.LuzVerde, p + q * new Vector3(-w * (i % 2 == 0 ? 0.08f : 0.18f), h * (0.3f - i * 0.18f), 0.016f), new Vector3(w * (i % 2 == 0 ? 0.68f : 0.46f), h * 0.07f, 0.006f), 0f, giro);
            });
        }
    }
}
