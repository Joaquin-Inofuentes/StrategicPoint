using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Pickups y tecnicas. E: frente(capot|chato|antiguo), cabina(simple|extendida|doble|abierta), caja(abierta|lona|capota|plataforma|estacas),
    // ejes(2|3), suspension(normal|alta), defensa(ninguna|toro|ariete), barra(0|1), techo(liso|faros|portaequipaje), armas(ninguna|metralleta|canon), carga(ninguna|bidones|cajas|rueda|moto)
    [FamiliaMil("camionetas", "ruedas")]
    public sealed class Familia_Camionetas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float ancho = f.Num("ancho", 1.9f), r = f.Num("rueda", 0.42f);
            bool alta = f.Texto("suspension", "normal") == "alta";
            if (alta) r *= 1.18f;
            string frente = f.Texto("frente", "capot"), cabina = f.Texto("cabina", "simple"), caja = f.Texto("caja", "abierta");
            var chapa = Mat.Acento;
            float yB = r + (alta ? 0.18f : 0.03f), yC = yB + 0.6f, yT = yC + 0.68f;
            float zF = 0.75f;
            float lc = frente == "chato" ? 0.22f : frente == "antiguo" ? 1.25f : 1.15f;
            float lcab = cabina == "doble" ? 2.15f : cabina == "extendida" ? 1.65f : 1.2f;
            float lbed = f.Num("largo_caja", 1.8f);
            float zB = zF - lcab, z0 = zB - 0.07f, z1 = z0 - lbed, zN = zF + lc;
            float zRd = frente == "chato" ? zF - 0.38f : zN - 0.52f;
            float zRt = z0 - lbed * 0.56f;
            int ejes = f.Entero("ejes", 2);

            // chasis
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.42f, yB - 0.08f, (z1 + zN) * 0.5f), new Vector3(0.14f, 0.18f, zN - z1 - 0.1f), 0.03f));

            // nariz
            if (frente == "capot")
                c.Casco(chapa, 0f, (zF, ancho * 0.96f, yB, yC + 0.02f, 0.08f), (zF + lc * 0.75f, ancho * 0.92f, yB, yC - 0.06f, 0.12f), (zN, ancho * 0.86f, yB + 0.06f, yC - 0.14f, 0.18f));
            else if (frente == "antiguo")
            {
                c.Casco(chapa, 0f, (zF, ancho * 0.62f, yB, yC + 0.04f, 0.25f), (zN - 0.12f, ancho * 0.48f, yB, yC - 0.06f, 0.3f), (zN, ancho * 0.42f, yB + 0.05f, yC - 0.1f, 0.3f));
                c.Simetrico(s =>
                {
                    c.Cilindro(chapa, new Vector3(s * ancho * 0.36f, yC - 0.18f, zN - 0.18f), 0.14f, 0.22f, Eje.Z, 12);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.36f, yC - 0.3f, zN - 0.2f), new Vector3(s * ancho * 0.2f, yB + 0.1f, zN - 0.2f), 0.04f);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * (ancho * 0.5f - 0.1f), yB - 0.02f, zF - 0.3f), new Vector3(0.34f, 0.07f, 0.9f), 0.02f);
                });
            }
            else
                c.Casco(chapa, 0f, (zF, ancho, yB, yC + 0.02f, 0.06f), (zN, ancho * 0.94f, yB, yC - 0.1f, 0.14f));
            float yFar = frente == "antiguo" ? yC - 0.18f : yB + 0.3f;
            float xFar = ancho * (frente == "antiguo" ? 0.36f : 0.33f), zFar = frente == "antiguo" ? zN - 0.06f : zN + 0.01f;
            c.Simetrico(s => { c.Cilindro(Mat.LuzAmbar, new Vector3(s * xFar, yFar, zFar), 0.09f, 0.04f, Eje.Z, 12); c.Anillo(Mat.Acero, new Vector3(s * xFar, yFar, zFar + 0.02f), 0.1f, 0.03f, Eje.Z, 12, 6); });
            c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(0f, yB + 0.14f + i * 0.085f, zN + 0.005f), new Vector3(ancho * (frente == "antiguo" ? 0.3f : 0.4f), 0.045f, 0.035f), 0.01f));
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yB + 0.02f, zN + 0.07f), new Vector3(ancho, 0.17f, 0.14f), 0.045f);

            // cabina
            c.Caja(chapa, new Vector3(0f, (yB + yC) * 0.5f, (zB + zF) * 0.5f), new Vector3(ancho, yC - yB, lcab), 0.06f);
            float incl = frente == "antiguo" ? 0.14f : frente == "chato" ? 0.22f : 0.38f;
            if (cabina != "abierta")
            {
                c.Perfil(chapa, new[] { new Vector2(zB, yC - 0.02f), new Vector2(zF, yC - 0.02f), new Vector2(zF - incl, yT), new Vector2(zB + 0.05f, yT) }, ancho * 0.96f, 0f, 0.96f);
                float zv0 = zB + 0.14f, zv1 = zF - incl - 0.04f;
                if (cabina == "doble" || cabina == "extendida")
                {
                    float zm = cabina == "doble" ? zF - 1.15f : zF - 1.1f;
                    c.Perfil(Mat.Vidrio, new[] { new Vector2(zm + 0.05f, yC + 0.09f), new Vector2(zF - 0.14f, yC + 0.09f), new Vector2(zv1, yT - 0.1f), new Vector2(zm + 0.05f, yT - 0.1f) }, ancho * 0.97f);
                    c.Perfil(Mat.Vidrio, new[] { new Vector2(zv0, yC + (cabina == "doble" ? 0.09f : 0.22f)), new Vector2(zm - 0.06f, yC + (cabina == "doble" ? 0.09f : 0.22f)), new Vector2(zm - 0.06f, yT - 0.1f), new Vector2(zv0, yT - 0.1f) }, ancho * 0.97f);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.501f, (yB + yC) * 0.5f, zm), new Vector3(0.012f, yC - yB - 0.1f, 0.025f)));
                }
                else
                    c.Perfil(Mat.Vidrio, new[] { new Vector2(zv0, yC + 0.09f), new Vector2(zF - 0.14f, yC + 0.09f), new Vector2(zv1, yT - 0.1f), new Vector2(zv0, yT - 0.1f) }, ancho * 0.97f);
                float ang = Mathf.Atan2(incl, yT - yC) * Mathf.Rad2Deg;
                c.Caja(Mat.Vidrio, new Vector3(0f, (yC + yT) * 0.5f, zF - incl * 0.5f + 0.012f), new Vector3(ancho * 0.82f, (yT - yC) * 0.82f, 0.025f), 0f, new Vector3(-ang, 0f, 0f));
                c.Caja(Mat.Vidrio, new Vector3(0f, yC + 0.36f, zB + 0.012f), new Vector3(ancho * 0.7f, 0.36f, 0.025f));
            }
            else
            {
                c.Simetrico(s => c.Barra(chapa, new Vector3(s * ancho * 0.44f, yC, zF - 0.05f), new Vector3(s * ancho * 0.42f, yC + 0.55f, zF - 0.25f), 0.04f));
                c.Barra(chapa, new Vector3(-ancho * 0.42f, yC + 0.55f, zF - 0.25f), new Vector3(ancho * 0.42f, yC + 0.55f, zF - 0.25f), 0.04f);
                c.Caja(Mat.Vidrio, new Vector3(0f, yC + 0.28f, zF - 0.15f), new Vector3(ancho * 0.8f, 0.5f, 0.02f), 0f, new Vector3(-20f, 0f, 0f));
                c.Simetrico(s => c.Caja(Mat.Cuero, new Vector3(s * ancho * 0.23f, yC + 0.18f, zB + 0.18f), new Vector3(0.45f, 0.5f, 0.14f), 0.05f));
                c.Anillo(Mat.Goma, new Vector3(-ancho * 0.23f, yC + 0.15f, zF - 0.35f), 0.17f, 0.04f, Eje.Z, 14, 6);
            }
            c.Simetrico(s =>
            {
                c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.501f, (yB + yC) * 0.5f, zF - 0.06f), new Vector3(0.012f, yC - yB - 0.1f, 0.025f));
                c.Caja(Mat.Acero, new Vector3(s * ancho * 0.51f, yC - 0.14f, zF - 0.85f), new Vector3(0.03f, 0.05f, 0.14f), 0.012f);
                c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.48f, yC + 0.05f, zF - 0.1f), new Vector3(s * ancho * 0.6f, yC + 0.14f, zF - 0.14f), 0.02f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(s * ancho * 0.62f, yC + 0.2f, zF - 0.14f), new Vector3(0.08f, 0.22f, 0.12f), 0.03f);
            });
            c.Asiento(new Vector3(-ancho * 0.23f, yC - 0.05f, zF - 0.6f)); c.Asiento(new Vector3(ancho * 0.23f, yC - 0.05f, zF - 0.6f));

            // caja de carga
            float zm2 = (z0 + z1) * 0.5f, yP = yB + 0.14f;
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yP - 0.05f, zm2), new Vector3(ancho * 0.96f, 0.1f, lbed), 0.02f);
            if (caja == "plataforma")
            {
                c.Caja(Mat.Madera, new Vector3(0f, yC - 0.22f, zm2), new Vector3(ancho * 1.14f, 0.1f, lbed + 0.1f), 0.03f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, (yP + yC - 0.22f) * 0.5f, zm2), new Vector3(ancho * 0.6f, yC - 0.22f - yP, lbed * 0.8f), 0.02f);
                c.Simetrico(s => c.Barra(chapa, new Vector3(s * ancho * 0.5f, yC - 0.2f, z0 - 0.05f), new Vector3(s * ancho * 0.5f, yC + 0.35f, z0 - 0.05f), 0.04f));
                c.Barra(chapa, new Vector3(-ancho * 0.5f, yC + 0.35f, z0 - 0.05f), new Vector3(ancho * 0.5f, yC + 0.35f, z0 - 0.05f), 0.04f);
                yP = yC - 0.17f;
            }
            else
            {
                float alto = caja == "estacas" ? 0.2f : yC - yP;
                c.Simetrico(s => { c.Caja(chapa, new Vector3(s * (ancho * 0.5f - 0.05f), yP + alto * 0.5f, zm2), new Vector3(0.1f, alto, lbed), 0.03f); c.Caja(Mat.MetalOscuro, new Vector3(s * (ancho * 0.5f - 0.05f), yP + alto + 0.02f, zm2), new Vector3(0.12f, 0.05f, lbed), 0.015f); });
                c.Caja(chapa, new Vector3(0f, yP + alto * 0.5f, z1 + 0.04f), new Vector3(ancho - 0.18f, alto, 0.08f), 0.025f);
                c.Caja(chapa, new Vector3(0f, yP + alto * 0.5f, z0 - 0.04f), new Vector3(ancho - 0.18f, alto, 0.08f), 0.025f);
            }
            if (caja == "estacas")
                c.Simetrico(s =>
                {
                    c.Repetir(4, i => c.Caja(Mat.MaderaOscura, new Vector3(s * (ancho * 0.5f - 0.05f), yP + 0.55f, z1 + 0.06f + i * (lbed - 0.12f) / 3f), new Vector3(0.09f, 0.82f, 0.09f), 0.02f));
                    c.Repetir(3, i => c.Caja(Mat.Madera, new Vector3(s * (ancho * 0.5f - 0.02f), yP + 0.34f + i * 0.27f, zm2), new Vector3(0.05f, 0.16f, lbed), 0.012f));
                });
            else if (caja == "lona")
            {
                float ya = yT + 0.3f;
                c.Casco(Mat.Tela, 0f, (z1 + 0.02f, ancho * 0.98f, yC, ya, 0.3f), (z0 - 0.02f, ancho * 0.98f, yC, ya, 0.3f));
                c.Repetir(3, i => c.Casco(Mat.MaderaOscura, 0f, (z1 + 0.14f + i * (lbed - 0.3f) / 2f, ancho, yC, ya + 0.015f, 0.3f), (z1 + 0.19f + i * (lbed - 0.3f) / 2f, ancho, yC, ya + 0.015f, 0.3f)));
            }
            else if (caja == "capota")
            {
                c.Perfil(chapa, new[] { new Vector2(z1, yC), new Vector2(z0, yC), new Vector2(z0, yT + 0.08f), new Vector2(z1 + 0.25f, yT + 0.08f), new Vector2(z1 + 0.04f, yT - 0.18f) }, ancho * 0.95f, 0f, 0.97f);
                c.Perfil(Mat.Vidrio, new[] { new Vector2(z1 + 0.2f, yC + 0.12f), new Vector2(z0 - 0.14f, yC + 0.12f), new Vector2(z0 - 0.14f, yT - 0.14f), new Vector2(z1 + 0.28f, yT - 0.14f) }, ancho * 0.96f);
            }
            c.Simetrico(s => c.Caja(Mat.LuzRoja, new Vector3(s * ancho * 0.41f, yB + 0.26f, z1 - 0.005f), new Vector3(0.1f, 0.17f, 0.03f), 0.01f));
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yB, z1 - 0.08f), new Vector3(ancho * 0.92f, 0.13f, 0.14f), 0.04f);

            // ruedas y guardabarros
            float[] zs = ejes == 3 ? new[] { zRd, zRt + r * 1.05f, zRt - r * 1.05f } : new[] { zRd, zRt };
            for (int e = 0; e < zs.Length; e++)
            {
                float z = zs[e];
                c.Simetrico(s =>
                {
                    c.Rueda("Rueda_" + e + (s < 0 ? "I" : "D"), new Vector3(s * (ancho * 0.5f - 0.02f), r, z), r, alta ? 0.38f : 0.3f, Mat.Goma, Mat.Acero);
                    var gm = frente == "antiguo" ? chapa : Mat.MetalOscuro;
                    float a = r + 0.07f, b = r + 0.17f;
                    c.Perfil(gm, new[]
                    {
                        new Vector2(z - b, r + 0.02f), new Vector2(z - b * 0.7f, r + b * 0.75f), new Vector2(z - b * 0.3f, r + b), new Vector2(z + b * 0.3f, r + b), new Vector2(z + b * 0.7f, r + b * 0.75f), new Vector2(z + b, r + 0.02f),
                        new Vector2(z + a, r + 0.02f), new Vector2(z + a * 0.65f, r + a * 0.75f), new Vector2(z + a * 0.25f, r + a * 0.96f), new Vector2(z - a * 0.25f, r + a * 0.96f), new Vector2(z - a * 0.65f, r + a * 0.75f), new Vector2(z - a, r + 0.02f)
                    }, frente == "antiguo" ? 0.4f : 0.2f, s * (ancho * 0.5f + (frente == "antiguo" ? 0f : 0.07f)));
                });
            }

            // defensas, techo
            string defensa = f.Texto("defensa", "ninguna");
            if (defensa == "toro")
            {
                c.Simetrico(s => c.Cable(Mat.Acero, 0.045f, 8, new Vector3(s * 0.34f, yB, zN + 0.16f), new Vector3(s * 0.34f, yC + 0.02f, zN + 0.2f), new Vector3(s * 0.12f, yC + 0.1f, zN + 0.14f)));
                c.Barra(Mat.Acero, new Vector3(-ancho * 0.46f, yB + 0.3f, zN + 0.18f), new Vector3(ancho * 0.46f, yB + 0.3f, zN + 0.18f), 0.04f);
            }
            else if (defensa == "ariete")
            {
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(zN + 0.05f, yB - 0.24f), new Vector2(zN + 0.55f, yB), new Vector2(zN + 0.1f, yB + 0.45f) }, ancho * 1.08f, 0f, 0.92f);
                c.Repetir(5, i => c.Cono(Mat.Acero, new Vector3((i - 2) * ancho * 0.22f, yB, zN + 0.62f), 0.07f, 0.004f, 0.25f, Eje.Z, 8));
            }
            if (f.Si("barra"))
            {
                float zr = z0 - 0.18f, yr = yT + 0.14f;
                c.Cable(Mat.MetalOscuro, 0.055f, 8, new Vector3(-ancho * 0.45f, yP, zr), new Vector3(-ancho * 0.4f, yr, zr), new Vector3(ancho * 0.4f, yr, zr), new Vector3(ancho * 0.45f, yP, zr));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.4f, yr, zr), new Vector3(s * ancho * 0.44f, yC, zr - 0.6f), 0.045f));
            }
            string techo = f.Texto("techo", "liso");
            if (techo == "faros")
            {
                float zt = zF - incl - 0.12f;
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yT + 0.05f, zt), new Vector3(ancho * 0.85f, 0.08f, 0.1f), 0.02f);
                c.Repetir(4, i => { c.Cilindro(Mat.MetalOscuro, new Vector3((i - 1.5f) * ancho * 0.21f, yT + 0.18f, zt), 0.13f, 0.14f, Eje.Z, 10); c.Cilindro(Mat.LuzAmbar, new Vector3((i - 1.5f) * ancho * 0.21f, yT + 0.18f, zt + 0.075f), 0.1f, 0.02f, Eje.Z, 10); });
            }
            else if (techo == "portaequipaje")
            {
                float za = zB + 0.12f, zb2 = zF - incl - 0.06f, yr = yT + 0.17f;
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.44f, yr, za), new Vector3(s * ancho * 0.44f, yr, zb2), 0.03f, 6); c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.44f, yT, za), new Vector3(s * ancho * 0.44f, yr, za), 0.03f, 6); c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.44f, yT, zb2), new Vector3(s * ancho * 0.44f, yr, zb2), 0.03f, 6); });
                c.Caja(Mat.Tela, new Vector3(0f, yT + 0.2f, (za + zb2) * 0.5f), new Vector3(ancho * 0.7f, 0.28f, (zb2 - za) * 0.8f), 0.1f);
                c.Cilindro(Mat.Goma, new Vector3(0f, yT + 0.45f, (za + zb2) * 0.5f), r * 0.75f, 0.2f, Eje.Y, 12);
            }

            // carga
            string carga = f.Texto("carga", "ninguna");
            if (carga == "bidones") c.Repetir(4, i => { float x = (i % 2 == 0 ? -1f : 1f) * ancho * 0.24f, z = zm2 + (i < 2 ? 0.36f : -0.36f); c.Cilindro(i == 0 ? Mat.Rojo : Mat.Azul, new Vector3(x, yP + 0.4f, z), 0.27f, 0.8f, Eje.Y, 12); c.Anillo(Mat.MetalOscuro, new Vector3(x, yP + 0.55f, z), 0.275f, 0.05f, Eje.Y, 12, 4); });
            else if (carga == "cajas")
            {
                c.Repetir(4, i => c.Caja(Mat.Madera, new Vector3((i % 2 == 0 ? -1f : 1f) * ancho * 0.22f, yP + 0.25f, zm2 + (i < 2 ? 0.34f : -0.34f)), new Vector3(0.6f, 0.5f, 0.6f), 0.04f, new Vector3(0f, c.Rango(-9f, 9f), 0f)));
                c.Caja(Mat.Arena, new Vector3(0.05f, yP + 0.72f, zm2), new Vector3(0.65f, 0.42f, 0.7f), 0.08f, new Vector3(0f, c.Rango(-15f, 15f), 0f));
            }
            else if (carga == "rueda") { c.Tubo(Mat.Goma, new Vector3(0f, yP + r + 0.04f, z0 - 0.3f), r, r * 0.55f, 0.28f, Eje.Z, 14); c.Cilindro(Mat.Acero, new Vector3(0f, yP + r + 0.04f, z0 - 0.3f), r * 0.55f, 0.18f, Eje.Z, 12); }
            else if (carga == "moto")
            {
                c.Simetrico(s => { c.Tubo(Mat.Goma, new Vector3(0f, yP + 0.33f, zm2 + s * 0.55f), 0.33f, 0.2f, 0.14f, Eje.X, 12); c.Cilindro(Mat.Acero, new Vector3(0f, yP + 0.33f, zm2 + s * 0.55f), 0.08f, 0.2f, Eje.X, 8); });
                c.Perfil(Mat.Rojo, new[] { new Vector2(zm2 - 0.5f, yP + 0.55f), new Vector2(zm2 - 0.1f, yP + 0.35f), new Vector2(zm2 + 0.3f, yP + 0.4f), new Vector2(zm2 + 0.4f, yP + 0.85f), new Vector2(zm2, yP + 0.8f) }, 0.24f);
                c.Barra(Mat.Acero, new Vector3(0f, yP + 0.33f, zm2 + 0.55f), new Vector3(0f, yP + 1.05f, zm2 + 0.3f), 0.04f);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.3f, yP + 1.05f, zm2 + 0.3f), new Vector3(0.3f, yP + 1.05f, zm2 + 0.3f), 0.025f);
            }

            // arma
            string arma = f.Texto("armas", "ninguna");
            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float za = zm2 + 0.15f, yt = canon ? Mathf.Max(yT + 0.22f, yP + 1.0f) : yT + 0.18f;
                c.Cono(Mat.MetalOscuro, new Vector3(0f, yP + 0.08f, za), 0.32f, 0.16f, 0.16f, Eje.Y, 12);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, yP, za), new Vector3(0f, yt, za), 0.08f);
                var (pivote, cano) = c.Torreta(new Vector3(0f, yt, za), new Vector3(0f, yt + 0.14f, za + 0.25f), !canon);
                float largo = canon ? 2.1f : 1.0f;
                c.En(pivote, () =>
                {
                    c.Caja(Mat.Oliva, new Vector3(0f, yt + 0.13f, za), new Vector3(canon ? 0.3f : 0.2f, canon ? 0.26f : 0.2f, canon ? 0.6f : 0.55f), 0.05f);
                    if (canon) c.Simetrico(s => c.Perfil(Mat.Oliva, new[] { new Vector2(za + 0.2f, yt - 0.02f), new Vector2(za + 0.34f, yt - 0.02f), new Vector2(za + 0.26f, yt + 0.5f), new Vector2(za + 0.14f, yt + 0.5f) }, 0.34f, s * 0.34f));
                    else
                    {
                        c.Caja(Mat.MetalOscuro, new Vector3(0f, yt + 0.25f, za + 0.3f), new Vector3(0.6f, 0.44f, 0.05f), 0.02f);
                        c.Caja(Mat.Verde, new Vector3(0.2f, yt + 0.1f, za), new Vector3(0.18f, 0.2f, 0.28f), 0.03f);
                        c.Simetrico(s => c.Barra(Mat.Negro, new Vector3(s * 0.07f, yt + 0.13f, za - 0.25f), new Vector3(s * 0.11f, yt + 0.06f, za - 0.45f), 0.025f, 6));
                    }
                });
                c.En(cano, () =>
                {
                    float y = yt + 0.14f, z = za + 0.25f;
                    c.Tubo(Mat.MetalOscuro, new Vector3(0f, y, z + largo * 0.5f - (canon ? 0.7f : 0f)), canon ? 0.11f : 0.04f, canon ? 0.075f : 0.02f, largo, Eje.Z, 12);
                    if (canon) { c.Cono(Mat.MetalOscuro, new Vector3(0f, y, z - 0.82f), 0.19f, 0.11f, 0.24f, Eje.Z, 12); c.Cilindro(Mat.Negro, new Vector3(0f, y, z + 0.45f), 0.14f, 0.12f, Eje.Z, 12); }
                    else c.Cilindro(Mat.Negro, new Vector3(0f, y, z + largo), 0.06f, 0.12f, Eje.Z, 10);
                });
                c.Boca(new Vector3(0f, yt + 0.14f, za + 0.25f + largo - (canon ? 0.65f : -0.08f)));
                c.Asiento(new Vector3(0f, yP + 0.1f, za - 0.55f));
            }
            // tantos puntos de asiento como declara la ficha
            int plazas = f.Entero("asientos", 1);
            while (c.Plano.Asientos.Count < plazas) { var a = c.Plano.Asientos[c.Plano.Asientos.Count % 2 == 0 && c.Plano.Asientos.Count > 1 ? c.Plano.Asientos.Count - 2 : c.Plano.Asientos.Count - 1]; c.Asiento(a + new Vector3(0f, 0f, -0.8f)); }
            while (c.Plano.Asientos.Count > plazas) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            c.Colision(new Vector3(0f, (yB + yC) * 0.5f, (z1 + zN) * 0.5f), new Vector3(ancho + 0.2f, yC - yB + 0.2f, zN - z1 + 0.2f));
            c.Colision(new Vector3(0f, (yC + yT) * 0.5f, (zB + zF) * 0.5f - 0.1f), new Vector3(ancho, yT - yC, lcab - 0.2f));
        }
    }
}
