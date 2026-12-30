using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Arpones, lanzaredes y lanzaganchos. E: lanzador(neumatico|gomas|arco|campana|cuadro|tubo|pivote|pistola),
    // proyectil(arpon|tridente|doble|red|gancho|ancla), carrete(0|abajo|lateral), culata(0|1), mira(0|1), tanque.
    [FamiliaMil("lanzaredes_y_arpones", "pesadas")]
    public sealed class Familia_LanzaredesYArpones : IFamiliaDePieza
    {
        const float Y = 0.20f;
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var cuerpo = Mat.Acento; var metal = Mat.MetalOscuro;
            string lanzador = f.Texto("lanzador", "neumatico"), proy = f.Texto("proyectil", "arpon"), carrete = f.Texto("carrete", "0");
            float boca = 0.5f; // z de salida del proyectil
            float yProy = Y;
            float bajo = Y - 0.05f; // cara inferior del cuerpo
            float zg = 0f;

            if (lanzador == "neumatico")
            {
                c.Cilindro(cuerpo, new Vector3(0f, Y, 0.16f), 0.042f, 0.70f, Eje.Z, 14);
                c.Repetir(2, i => c.Cilindro(metal, new Vector3(0f, Y, i == 0 ? -0.19f : 0.51f), 0.050f, 0.04f, Eje.Z, 14));
                c.Cilindro(Mat.Acero, new Vector3(0f, Y - 0.095f, 0.17f), 0.052f, 0.30f, Eje.Z, 14);
                c.Simetrico(s => c.Esfera(Mat.Acero, new Vector3(0f, Y - 0.095f, 0.17f + s * 0.15f), 0.052f, 12, 6));
                c.Caja(metal, new Vector3(0f, Y - 0.05f, 0.17f), new Vector3(0.03f, 0.05f, 0.18f), 0.006f);
                c.Cilindro(Mat.Laton, new Vector3(0.055f, Y - 0.095f, 0.22f), 0.026f, 0.022f, Eje.X, 12);
                boca = 0.53f;
            }
            else if (lanzador == "gomas")
            {
                c.Caja(cuerpo, new Vector3(0f, Y - 0.012f, 0.30f), new Vector3(0.045f, 0.06f, 1.0f), 0.015f);
                c.Caja(metal, new Vector3(0f, Y + 0.022f, 0.30f), new Vector3(0.018f, 0.012f, 0.98f), 0.002f);
                c.Caja(metal, new Vector3(0f, Y, 0.76f), new Vector3(0.12f, 0.055f, 0.06f), 0.012f);
                c.Simetrico(s => c.Cable(Mat.Rojo, 0.013f, 6, new Vector3(s * 0.05f, Y, 0.76f), new Vector3(s * 0.055f, Y + 0.015f, 0.42f), new Vector3(0f, Y + 0.035f, 0.14f)));
                boca = 0.80f; yProy = Y + 0.038f; bajo = Y - 0.042f;
            }
            else if (lanzador == "arco")
            {
                c.Caja(cuerpo, new Vector3(0f, Y - 0.01f, 0.15f), new Vector3(0.07f, 0.08f, 0.60f), 0.018f);
                c.Caja(metal, new Vector3(0f, Y - 0.01f, 0.45f), new Vector3(0.11f, 0.09f, 0.08f), 0.018f);
                c.Simetrico(s =>
                {
                    c.Cable(metal, 0.022f, 8, new Vector3(s * 0.05f, Y - 0.01f, 0.45f), new Vector3(s * 0.22f, Y - 0.01f, 0.41f), new Vector3(s * 0.36f, Y - 0.01f, 0.29f));
                    c.Cilindro(Mat.Acero, new Vector3(s * 0.36f, Y - 0.01f, 0.29f), 0.038f, 0.022f, Eje.Y, 10);
                    c.Barra(Mat.Tela, new Vector3(s * 0.36f, Y - 0.01f, 0.265f), new Vector3(0f, Y + 0.035f, -0.04f), 0.006f, 5);
                });
                boca = 0.50f; yProy = Y + 0.048f; bajo = Y - 0.05f;
            }
            else if (lanzador == "campana")
            {
                c.Cilindro(cuerpo, new Vector3(0f, Y, 0.0f), 0.062f, 0.30f, Eje.Z, 14);
                c.Revolucion(cuerpo, new Vector3(0f, Y, 0.14f), Eje.Z, 14, new Vector2(0.062f, 0f), new Vector2(0.08f, 0.08f), new Vector2(0.17f, 0.28f), new Vector2(0.148f, 0.28f), new Vector2(0.05f, 0.08f));
                c.Cilindro(Mat.Tela, new Vector3(0f, Y, 0.33f), 0.095f, 0.03f, Eje.Z, 14);
                c.Repetir(6, i =>
                {
                    float a = i * Mathf.PI / 3f;
                    var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                    c.Barra(Mat.Tela, new Vector3(0f, Y, 0.35f), new Vector3(0f, Y, 0.36f) + d * 0.13f, 0.006f, 5);
                    c.Esfera(Mat.Laton, new Vector3(0f, Y, 0.40f) + d * 0.16f, 0.030f, 8, 5);
                });
                boca = 0.43f; bajo = Y - 0.062f;
            }
            else if (lanzador == "cuadro")
            {
                c.Caja(cuerpo, new Vector3(0f, Y + 0.01f, 0.03f), new Vector3(0.17f, 0.15f, 0.34f), 0.035f);
                c.Simetrico(s => c.Simetrico(t =>
                {
                    var a = new Vector3(s * 0.05f, Y + 0.01f + t * 0.045f, 0.18f);
                    var b = new Vector3(s * 0.15f, Y + 0.01f + t * 0.12f, 0.38f);
                    c.Barra(metal, a, b, 0.034f, 10);
                    c.Barra(Mat.Negro, b, b + (b - a) * 0.02f, 0.025f, 8);
                    c.Esfera(Mat.Laton, b + (b - a) * 0.13f, 0.028f, 8, 5);
                }));
                c.Caja(Mat.Amarillo, new Vector3(0f, Y + 0.01f, 0.04f), new Vector3(0.18f, 0.16f, 0.045f), 0.035f);
                boca = 0.40f; bajo = Y - 0.065f;
            }
            else if (lanzador == "tubo")
            {
                c.Tubo(cuerpo, new Vector3(0f, Y + 0.02f, -0.02f), 0.10f, 0.082f, 0.80f, Eje.Z, 16);
                c.Repetir(3, i => c.Tubo(metal, new Vector3(0f, Y + 0.02f, -0.40f + i * 0.38f), 0.115f, 0.095f, 0.05f, Eje.Z, 16));
                c.Cilindro(Mat.Tela, new Vector3(0f, Y + 0.02f, 0.36f), 0.082f, 0.04f, Eje.Z, 12);
                c.Repetir(4, i =>
                {
                    float a = Mathf.PI / 4f + i * Mathf.PI / 2f;
                    var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                    c.Esfera(Mat.Laton, new Vector3(0f, Y + 0.02f, 0.40f) + d * 0.075f, 0.036f, 8, 5);
                });
                boca = 0.43f; yProy = Y + 0.02f; bajo = Y - 0.085f;
            }
            else if (lanzador == "pivote")
            {
                zg = -0.22f;
                c.Revolucion(cuerpo, new Vector3(0f, Y, 0f), Eje.Z, 16, new Vector2(0.06f, -0.22f), new Vector2(0.10f, -0.16f), new Vector2(0.10f, 0.10f), new Vector2(0.065f, 0.16f), new Vector2(0.065f, 0.46f), new Vector2(0.08f, 0.47f), new Vector2(0.08f, 0.52f));
                c.Cilindro(metal, new Vector3(0f, Y, 0f), 0.03f, 0.30f, Eje.X, 10);
                c.Simetrico(s => c.Barra(metal, new Vector3(s * 0.135f, Y, 0f), new Vector3(s * 0.11f, Y - 0.17f, 0f), 0.022f, 8));
                c.Caja(metal, new Vector3(0f, Y - 0.17f, 0f), new Vector3(0.26f, 0.045f, 0.08f), 0.014f);
                c.Cilindro(Mat.Acero, new Vector3(0f, Y - 0.38f, 0f), 0.040f, 0.40f, Eje.Y, 12);
                c.Cilindro(metal, new Vector3(0f, Y - 0.59f, 0f), 0.17f, 0.04f, Eje.Y, 14);
                c.Cable(Mat.Madera, 0.022f, 8, new Vector3(0f, Y, -0.20f), new Vector3(0f, Y - 0.02f, -0.34f), new Vector3(0f, Y - 0.13f, -0.38f));
                boca = 0.52f; bajo = Y - 0.09f;
            }
            else if (lanzador == "pistola")
            {
                c.Caja(cuerpo, new Vector3(0f, Y, 0.02f), new Vector3(0.085f, 0.11f, 0.22f), 0.028f);
                c.Tubo(metal, new Vector3(0f, Y, 0.18f), 0.045f, 0.028f, 0.12f, Eje.Z, 14);
                boca = 0.24f; bajo = Y - 0.055f;
            }

            // proyectil
            var p = c.NuevoGrupo("Proyectil", new Vector3(0f, yProy, boca), Mov.Oculta);
            c.En(p, () =>
            {
                if (proy == "arpon") Astil(c, 0f, yProy, boca, 0.26f, true);
                else if (proy == "doble") c.Simetrico(s => Astil(c, s * 0.028f, yProy, boca, 0.20f + s * 0.02f, true));
                else if (proy == "tridente")
                {
                    Astil(c, 0f, yProy, boca, 0.14f, false);
                    float z = boca + 0.14f;
                    c.Barra(Mat.Acero, new Vector3(-0.08f, yProy, z), new Vector3(0.08f, yProy, z), 0.011f, 8);
                    for (int i = -1; i <= 1; i++)
                    {
                        c.Barra(Mat.Acero, new Vector3(i * 0.075f, yProy, z), new Vector3(i * 0.075f, yProy, z + 0.13f), 0.010f, 8);
                        c.Cono(Mat.Acero, new Vector3(i * 0.075f, yProy, z + 0.165f), 0.026f, 0f, 0.075f, Eje.Z, 6);
                    }
                }
                else if (proy == "gancho")
                {
                    Astil(c, 0f, yProy, boca, 0.12f, false);
                    var o = new Vector3(0f, yProy, boca + 0.13f);
                    for (int i = 0; i < 3; i++)
                    {
                        float a = Mathf.PI / 2f + i * Mathf.PI * 2f / 3f;
                        var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                        c.Cable(Mat.Acero, 0.015f, 6, o, o + d * 0.08f + new Vector3(0f, 0f, 0.035f), o + d * 0.14f, o + d * 0.14f + new Vector3(0f, 0f, -0.08f));
                    }
                    c.Esfera(metal, o, 0.032f, 8, 5);
                }
                else if (proy == "ancla")
                {
                    Astil(c, 0f, yProy, boca, 0.20f, false);
                    var o = new Vector3(0f, yProy, boca + 0.21f);
                    c.Simetrico(s =>
                    {
                        c.Cable(Mat.Acero, 0.022f, 8, o, o + new Vector3(s * 0.09f, 0f, -0.01f), o + new Vector3(s * 0.16f, 0f, -0.09f));
                        c.Revolucion(Mat.Acero, o + new Vector3(s * 0.16f, 0f, -0.09f), new Vector3(s * 0.5f, 0f, -0.85f), 6, new Vector2(0.045f, -0.01f), new Vector2(0f, 0.09f));
                    });
                    c.Cono(Mat.Rojo, o + new Vector3(0f, 0f, 0.05f), 0.045f, 0f, 0.11f, Eje.Z, 8);
                }
            });
            float punta = proy == "red" ? boca : proy == "arpon" ? boca + 0.33f : proy == "doble" ? boca + 0.29f : proy == "tridente" ? boca + 0.34f : proy == "gancho" ? boca + 0.17f : boca + 0.31f;
            c.Boca(new Vector3(0f, yProy, punta));

            // empunadura y gatillo
            if (lanzador != "pivote")
            {
                c.Perfil(Mat.Goma, new[] { new Vector2(zg - 0.055f, bajo + 0.01f), new Vector2(zg + 0.005f, bajo + 0.01f), new Vector2(zg - 0.03f, bajo - 0.12f), new Vector2(zg - 0.09f, bajo - 0.11f) }, 0.044f, 0f, 0.82f);
                c.Cable(metal, 0.006f, 6, new Vector3(0f, bajo, zg + 0.065f), new Vector3(0f, bajo - 0.05f, zg + 0.05f), new Vector3(0f, bajo - 0.045f, zg - 0.02f));
            }
            if (lanzador == "tubo") c.Barra(Mat.Goma, new Vector3(0f, bajo, 0.22f), new Vector3(0f, bajo - 0.12f, 0.23f), 0.024f, 10);
            if (f.Si("culata"))
            {
                float z = lanzador == "tubo" ? -0.28f : lanzador == "gomas" ? -0.19f : lanzador == "neumatico" ? -0.20f : lanzador == "arco" ? -0.14f : lanzador == "cuadro" ? -0.13f : -0.14f;
                if (lanzador == "tubo") c.Caja(cuerpo, new Vector3(0f, bajo - 0.035f, z), new Vector3(0.11f, 0.07f, 0.16f), 0.025f);
                else
                {
                    c.Perfil(lanzador == "arco" || lanzador == "gomas" ? Mat.Madera : metal, new[] { new Vector2(z + 0.02f, Y + 0.02f), new Vector2(z - 0.24f, Y - 0.01f), new Vector2(z - 0.24f, Y - 0.14f), new Vector2(z - 0.17f, Y - 0.14f), new Vector2(z + 0.02f, Y - 0.045f) }, 0.05f, 0f, 0.84f);
                    c.Caja(Mat.Goma, new Vector3(0f, Y - 0.07f, z - 0.25f), new Vector3(0.056f, 0.15f, 0.025f), 0.008f);
                }
            }
            if (carrete == "abajo")
            {
                float z = lanzador == "gomas" ? 0.22f : lanzador == "pistola" ? 0.09f : 0.16f;
                float y = bajo - 0.075f;
                c.Caja(metal, new Vector3(0f, bajo - 0.02f, z), new Vector3(0.022f, 0.07f, 0.035f), 0.005f);
                c.Cilindro(Mat.Tela, new Vector3(0f, y, z), 0.045f, 0.05f, Eje.X, 12);
                c.Simetrico(s => c.Cilindro(Mat.Acero, new Vector3(s * 0.031f, y, z), 0.068f, 0.012f, Eje.X, 14));
                c.Cable(Mat.Tela, 0.005f, 5, new Vector3(0f, y + 0.02f, z + 0.043f), new Vector3(0f, bajo - 0.005f, boca - 0.08f), new Vector3(0f, yProy, boca));
            }
            else if (carrete == "lateral")
            {
                float x = lanzador == "tubo" ? -0.19f : -0.115f;
                c.Barra(metal, new Vector3(0f, Y, 0f), new Vector3(x, Y, 0f), 0.02f, 8);
                c.Cilindro(Mat.Tela, new Vector3(x, Y, 0f), 0.085f, 0.06f, Eje.X, 14);
                c.Simetrico(s => c.Cilindro(Mat.Amarillo, new Vector3(x + s * 0.038f, Y, 0f), 0.12f, 0.016f, Eje.X, 16));
                c.Cable(Mat.Acero, 0.010f, 5, new Vector3(x - 0.04f, Y, 0f), new Vector3(x - 0.07f, Y, 0f), new Vector3(x - 0.07f, Y + 0.07f, 0f), new Vector3(x - 0.11f, Y + 0.07f, 0f));
                c.Cable(Mat.Tela, 0.005f, 5, new Vector3(x, Y + 0.08f, 0.02f), new Vector3(x * 0.4f, yProy + 0.02f, boca - 0.1f), new Vector3(0f, yProy, boca));
            }
            if (f.Si("mira"))
            {
                float y = lanzador == "tubo" ? Y + 0.13f : lanzador == "pivote" ? Y + 0.11f : lanzador == "cuadro" ? Y + 0.085f : Y + 0.05f;
                float z = lanzador == "gomas" ? 0.0f : -0.02f;
                c.Caja(metal, new Vector3(0f, y + 0.012f, z), new Vector3(0.024f, 0.04f, 0.05f), 0.005f);
                c.Tubo(Mat.Negro, new Vector3(0f, y + 0.058f, z), 0.034f, 0.026f, 0.17f, Eje.Z, 12);
                c.Cilindro(Mat.LuzCian, new Vector3(0f, y + 0.058f, z + 0.075f), 0.027f, 0.006f, Eje.Z, 10);
            }
        }

        // astil desde la boca hacia delante; con punta barbada si 'punta'
        static void Astil(ConstructorDePieza c, float x, float y, float boca, float fuera, bool punta)
        {
            c.Barra(Mat.Acero, new Vector3(x, y, boca - 0.30f), new Vector3(x, y, boca + fuera), 0.011f, 8);
            if (!punta) return;
            float z = boca + fuera;
            c.Cono(Mat.Acero, new Vector3(x, y, z + 0.045f), 0.030f, 0f, 0.09f, Eje.Z, 6);
            c.Barra(Mat.Acero, new Vector3(x, y, z + 0.03f), new Vector3(x + 0.04f, y + 0.012f, z - 0.045f), 0.007f, 5);
            c.Barra(Mat.Acero, new Vector3(x, y, z + 0.03f), new Vector3(x - 0.04f, y - 0.012f, z - 0.045f), 0.007f, 5);
        }
    }
}
