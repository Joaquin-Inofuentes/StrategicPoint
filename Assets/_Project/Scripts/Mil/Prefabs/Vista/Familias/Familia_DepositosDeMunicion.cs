using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Pilas de municion que estallan. E: tipo(piramide|cajones|cohetes|tambores|parapeto|estiba|lona|refugio|carretilla), filas, cartel.
    // La municion desaparece al estallar (Oculta); quedan la base, el quemado y proyectiles desparramados (Dano).
    [FamiliaMil("depositos_de_municion", "destructibles")]
    public sealed class Familia_DepositosDeMunicion : IFamiliaDePieza
    {
        ConstructorDePieza c; Grupo entero, roto; Mat p;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con; p = Mat.Acento;
            entero = c.NuevoGrupo("Carga", Vector3.zero, Mov.Oculta);
            roto = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            string tipo = f.Texto("tipo", "cajones");
            int filas = f.Entero("filas", 3);
            float radio = 1.2f, frente = 0.9f;

            if (tipo == "piramide")
            {
                for (int s = -1; s <= 1; s += 2) c.Caja(Mat.Madera, new Vector3(0f, 0.06f, s * 0.35f), new Vector3(filas * 0.3f + 0.3f, 0.12f, 0.14f), 0.02f);
                c.Simetrico(s => c.Cuna(Mat.MaderaOscura, new Vector3(s * (filas * 0.15f + 0.06f), 0.2f, 0f), new Vector3(0.86f, 0.18f, 0.13f), new Vector3(0f, s * 90f, 0f)));
                c.En(entero, () =>
                {
                    for (int n = 0; n < filas; n++)
                        for (int i = 0; i < filas - n; i++)
                            Obus(new Vector3((i - (filas - n - 1) * 0.5f) * 0.29f, 0.26f + n * 0.25f, -0.5f), Vector3.forward, 0.14f, 1.05f);
                });
                radio = 1.0f;
            }
            else if (tipo == "cajones")
            {
                Tarima(1.9f, 1.2f);
                c.En(entero, () =>
                {
                    for (int n = 0; n < filas; n++)
                        for (int i = 0; i < filas - n; i++)
                            Cajon(new Vector3((i - (filas - n - 1) * 0.5f) * 0.6f + c.Rango(-0.02f, 0.02f), 0.14f + n * 0.37f, 0f), new Vector3(0.56f, 0.36f, 0.8f), c.Rango(-4f, 4f), n % 2 == 0 ? p : Mat.Madera);
                });
            }
            else if (tipo == "cohetes")
            {
                c.Simetrico(s =>
                {
                    c.Simetrico(k => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.75f, 0.85f, k * 0.32f), new Vector3(0.09f, 1.7f, 0.09f), 0.015f));
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.75f, 0.04f, 0f), new Vector3(0.18f, 0.08f, 0.95f), 0.02f);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.75f, 1.66f, 0f), new Vector3(0.07f, 0.07f, 0.64f));
                });
                for (int n = 0; n < filas; n++)
                {
                    float y = 0.3f + n * 0.48f;
                    c.Simetrico(s => c.Caja(Mat.Amarillo, new Vector3(s * 0.75f, y, 0f), new Vector3(0.1f, 0.07f, 0.7f), 0.012f));
                    c.En(entero, () =>
                    {
                        for (int k = -1; k <= 1; k += 2)
                        {
                            var o = new Vector3(-1.1f, y + 0.14f, k * 0.17f);
                            c.Revolucion(p, o, Vector3.right, 6, new Vector2(0.06f, 0f), new Vector2(0.11f, 0.12f), new Vector2(0.11f, 1.75f), new Vector2(0.07f, 2.1f), new Vector2(0f, 2.3f));
                            c.Cilindro(Mat.Rojo, o + new Vector3(1.7f, 0f, 0f), 0.115f, 0.1f, Eje.X, 7);
                            c.Caja(Mat.Acero, o + new Vector3(0.2f, 0f, 0f), new Vector3(0.22f, 0.34f, 0.02f));
                            c.Caja(Mat.Acero, o + new Vector3(0.2f, 0f, 0f), new Vector3(0.22f, 0.02f, 0.34f));
                        }
                    });
                }
                radio = 1.3f;
            }
            else if (tipo == "tambores")
            {
                Tarima(1.6f, 1.6f);
                c.En(entero, () =>
                {
                    var pos = new[] { new Vector3(-0.36f, 0.14f, -0.36f), new Vector3(0.36f, 0.14f, -0.36f), new Vector3(-0.36f, 0.14f, 0.36f), new Vector3(0f, 1.0f, -0.18f) };
                    foreach (var q in pos)
                    {
                        c.Revolucion(p, q, Eje.Y, 8, new Vector2(0.31f, 0f), new Vector2(0.33f, 0.43f), new Vector2(0.31f, 0.86f));
                        for (int k = 0; k < 2; k++) c.Cilindro(Mat.MetalOscuro, q + new Vector3(0f, 0.22f + k * 0.42f, 0f), 0.35f, 0.05f, Eje.Y, 8);
                        c.Cilindro(Mat.Amarillo, q + new Vector3(0f, 0.43f, 0f), 0.336f, 0.14f, Eje.Y, 8);
                    }
                    Cajon(new Vector3(0.4f, 0.14f, 0.4f), new Vector3(0.55f, 0.35f, 0.55f), 12f, Mat.Madera);
                    Obus(new Vector3(0.3f, 0.6f, 0.4f), Vector3.up, 0.09f, 0.45f);
                    Obus(new Vector3(0.52f, 0.6f, 0.36f), Vector3.up, 0.09f, 0.45f);
                });
            }
            else if (tipo == "parapeto")
            {
                for (int n = 0; n < 2; n++)
                    for (int i = 0; i < 7; i++)
                    {
                        float g = 75f + i * 35f + n * 14f;
                        if (n == 1 && i == 6) continue;
                        var q = Quaternion.Euler(0f, g, 0f);
                        c.Caja(Mat.Arena, q * new Vector3(0f, 0f, 1.15f) + new Vector3(0f, 0.14f + n * 0.27f, 0f), new Vector3(0.68f, 0.28f, 0.34f), 0.11f, new Vector3(0f, g, 0f));
                    }
                c.En(entero, () =>
                {
                    Cajon(new Vector3(-0.3f, 0f, -0.15f), new Vector3(0.6f, 0.42f, 0.5f), 8f, p);
                    Cajon(new Vector3(0.34f, 0f, -0.1f), new Vector3(0.6f, 0.42f, 0.5f), -10f, p);
                    Cajon(new Vector3(0f, 0.42f, -0.13f), new Vector3(0.6f, 0.42f, 0.5f), 3f, p);
                    for (int i = 0; i < 3; i++) Obus(new Vector3(-0.28f + i * 0.28f, 0f, 0.45f), Vector3.up, 0.09f, 0.62f);
                });
                radio = 1.4f; frente = 1.45f;
            }
            else if (tipo == "estiba")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.05f, 0f), new Vector3(1.5f, 0.1f, 0.9f), 0.02f);
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(s * 0.72f, 0.26f, 0f), new Vector3(0.07f, 0.34f, 0.9f), 0.015f));
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(0f, 0.24f, s * 0.42f), new Vector3(1.5f, 0.3f, 0.06f), 0.015f));
                // tapa abierta apoyada atras
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.55f, -0.64f), new Vector3(1.5f, 0.92f, 0.07f), 0.015f, new Vector3(-22f, 0f, 0f));
                c.Caja(Mat.Amarillo, new Vector3(0f, 0.62f, -0.62f), new Vector3(0.6f, 0.16f, 0.04f), 0f, new Vector3(-22f, 0f, 0f));
                c.En(entero, () =>
                {
                    for (int k = 0; k < 2; k++)
                        for (int i = 0; i < 5; i++) Obus(new Vector3(-0.54f + i * 0.27f, 0.1f, -0.18f + k * 0.36f), Vector3.up, 0.115f, 0.95f, 6);
                });
                radio = 1.0f;
            }
            else if (tipo == "lona")
            {
                Tarima(2.0f, 1.3f);
                c.En(entero, () =>
                {
                    c.Casco(p, 0f, (-0.66f, 1.6f, 0.3f, 0.86f, 0.3f), (-0.35f, 1.84f, 0.26f, 1.2f, 0.28f), (0.1f, 1.8f, 0.26f, 1.02f, 0.26f), (0.45f, 1.86f, 0.3f, 1.14f, 0.28f), (0.66f, 1.56f, 0.34f, 0.78f, 0.3f));
                    for (int s = -1; s <= 1; s += 2)
                        c.Cable(Mat.Cuero, 0.022f, 5, new Vector3(-0.98f, 0.1f, s * 0.35f), new Vector3(-0.93f, 0.75f, s * 0.35f), new Vector3(-0.5f, 1.2f, s * 0.33f), new Vector3(0.5f, 1.2f, s * 0.33f), new Vector3(0.93f, 0.75f, s * 0.35f), new Vector3(0.98f, 0.1f, s * 0.35f));
                    for (int i = 0; i < 4; i++) Cajon(new Vector3(-0.66f + i * 0.44f, 0.12f, 0.53f), new Vector3(0.4f, 0.26f, 0.34f), 0f, Mat.Madera);
                });
            }
            else if (tipo == "refugio")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), new Vector3(2.6f, 0.1f, 1.8f), 0.02f);
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.95f, -0.8f), new Vector3(2.5f, 1.7f, 0.2f), 0.04f);
                c.Simetrico(s => c.Caja(Mat.Hormigon, new Vector3(s * 1.16f, 0.85f, -0.25f), new Vector3(0.2f, 1.5f, 1.2f), 0.04f));
                for (int i = 0; i < 9; i++)
                    c.Caja(i % 2 == 0 ? Mat.Gris : Mat.MetalOscuro, new Vector3(-1.2f + i * 0.3f, 1.84f, -0.05f), new Vector3(0.3f, 0.07f, 1.9f), 0f, new Vector3(9f, 0f, 0f));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 1.18f, 0.1f, 0.75f), new Vector3(s * 1.18f, 1.7f, 0.75f), 0.045f, 6));
                c.En(entero, () =>
                {
                    for (int n = 0; n < filas; n++)
                        for (int i = 0; i < 3; i++) Cajon(new Vector3(-0.64f + i * 0.64f, 0.1f + n * 0.36f, -0.4f), new Vector3(0.6f, 0.35f, 0.55f), c.Rango(-3f, 3f), p);
                    for (int i = 0; i < 5; i++) Obus(new Vector3(-0.6f + i * 0.3f, 0.1f, 0.3f), Vector3.up, 0.1f, 0.6f);
                });
                radio = 1.5f; frente = 1.15f;
            }
            else // carretilla con bombas
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.42f, 0f), new Vector3(1.0f, 0.1f, 1.7f), 0.02f);
                c.Simetrico(s => c.Simetrico(k =>
                {
                    c.Cilindro(Mat.Goma, new Vector3(s * 0.56f, 0.24f, k * 0.56f), 0.24f, 0.14f, Eje.X, 12);
                    c.Cilindro(Mat.Amarillo, new Vector3(s * 0.64f, 0.24f, k * 0.56f), 0.09f, 0.05f, Eje.X, 8);
                }));
                c.Cable(Mat.Amarillo, 0.035f, 6, new Vector3(0f, 0.4f, 0.85f), new Vector3(0f, 0.55f, 1.3f), new Vector3(0f, 0.8f, 1.5f));
                c.Barra(Mat.Amarillo, new Vector3(-0.22f, 0.8f, 1.5f), new Vector3(0.22f, 0.8f, 1.5f), 0.035f, 6);
                for (int k = -1; k <= 1; k++) c.Caja(Mat.Madera, new Vector3(0f, 0.51f, k * 0.5f), new Vector3(0.96f, 0.1f, 0.16f), 0.02f);
                c.En(entero, () =>
                {
                    Bomba(new Vector3(-0.24f, 0.77f, 0f)); Bomba(new Vector3(0.24f, 0.77f, 0f)); Bomba(new Vector3(0f, 1.17f, 0f));
                });
                radio = 1.1f; frente = 1.2f;
            }

            if (f.Si("cartel"))
            {
                var b = new Vector3(tipo == "parapeto" ? 1.45f : 1.2f, 0f, 0.55f);
                c.Barra(Mat.MetalOscuro, b, b + new Vector3(0f, 1.25f, 0f), 0.03f, 6);
                c.Caja(Mat.Rojo, b + new Vector3(0f, 1.35f, 0f), new Vector3(0.48f, 0.48f, 0.04f), 0f, new Vector3(0f, 0f, 45f));
                c.Caja(Mat.Amarillo, b + new Vector3(0f, 1.4f, 0.025f), new Vector3(0.07f, 0.22f, 0.02f));
                c.Caja(Mat.Amarillo, b + new Vector3(0f, 1.23f, 0.025f), new Vector3(0.07f, 0.07f, 0.02f));
            }

            c.En(roto, () =>
            {
                var humo = new Vector2[9];
                for (int i = 0; i < 9; i++) { float g = i * Mathf.PI * 2f / 9f, r = radio * (i % 2 == 0 ? 0.95f : 0.55f) * c.Rango(0.85f, 1.15f); humo[i] = new Vector2(Mathf.Cos(g) * r, Mathf.Sin(g) * r * 0.5f + frente * 0.6f); }
                c.Planta(Mat.MetalOscuro, humo, 0.012f, 0.01f);
                for (int i = 0; i < 4; i++)
                {
                    float g = c.Rango(-70f, 250f);
                    var q = new Vector3(c.Rango(-radio, radio), 0.09f, c.Rango(frente, frente + 0.5f));
                    Obus(q, Quaternion.Euler(0f, g, 0f) * Vector3.forward, 0.075f, 0.42f, 5);
                    c.Caja(Mat.MaderaOscura, new Vector3(c.Rango(-radio, radio), 0.05f, c.Rango(frente - 0.1f, frente + 0.6f)), new Vector3(c.Rango(0.3f, 0.55f), 0.045f, 0.09f), 0f, new Vector3(0f, g * 2f, c.Rango(-8f, 8f)));
                }
            });
        }

        void Obus(Vector3 baseP, Vector3 dir, float r, float largo, int lados = 7)
        {
            c.Revolucion(Mat.Laton, baseP, dir, lados, new Vector2(r * 0.95f, 0f), new Vector2(r * 0.95f, largo * 0.34f), new Vector2(r * 0.88f, largo * 0.36f));
            c.Revolucion(p, baseP, dir, lados, new Vector2(r * 0.88f, largo * 0.36f), new Vector2(r * 0.88f, largo * 0.68f), new Vector2(r * 0.5f, largo * 0.9f), new Vector2(0f, largo));
        }

        void Cajon(Vector3 b, Vector3 t, float giro, Mat mat)
        {
            var q = Quaternion.Euler(0f, giro, 0f); var e = new Vector3(0f, giro, 0f); var m = b + new Vector3(0f, t.y * 0.5f, 0f);
            c.Caja(mat, m, t, 0.025f, e);
            for (int s = -1; s <= 1; s += 2) c.Caja(Mat.MetalOscuro, m + q * new Vector3(s * t.x * 0.3f, 0f, 0f), new Vector3(0.05f, t.y + 0.012f, t.z + 0.012f), 0f, e);
            c.Caja(Mat.Amarillo, m + q * new Vector3(0f, 0f, t.z * 0.5f + 0.006f), new Vector3(t.x * 0.34f, t.y * 0.3f, 0.01f), 0f, e);
        }

        void Bomba(Vector3 m)
        {
            c.Revolucion(p, m, Eje.Z, 10, new Vector2(0.08f, -0.72f), new Vector2(0.23f, -0.3f), new Vector2(0.23f, 0.35f), new Vector2(0.13f, 0.65f), new Vector2(0f, 0.76f));
            c.Cilindro(Mat.Amarillo, m + new Vector3(0f, 0f, 0.28f), 0.236f, 0.09f, Eje.Z, 10);
            c.Caja(Mat.MetalOscuro, m + new Vector3(0f, 0f, -0.66f), new Vector3(0.44f, 0.025f, 0.22f), 0f, new Vector3(0f, 0f, 45f));
            c.Caja(Mat.MetalOscuro, m + new Vector3(0f, 0f, -0.66f), new Vector3(0.44f, 0.025f, 0.22f), 0f, new Vector3(0f, 0f, -45f));
        }

        void Tarima(float an, float fondo)
        {
            for (int i = -1; i <= 1; i++) c.Caja(Mat.MaderaOscura, new Vector3(i * (an * 0.5f - 0.08f), 0.045f, 0f), new Vector3(0.14f, 0.09f, fondo), 0.015f);
            for (int i = 0; i < 4; i++) c.Caja(Mat.Madera, new Vector3(0f, 0.115f, -fondo * 0.5f + 0.09f + i * (fondo - 0.18f) / 3f), new Vector3(an, 0.05f, 0.17f), 0.01f);
        }
    }
}
