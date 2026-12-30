using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Furgones, ambulancias y buses. E: carroceria(furgon|caja|microbus|bus|doble|articulado|caudales), morro(chato|capot|semi),
    // techo(liso|alto|rejilla|balizas|aire|altavoces), ventanas(cabina|cuadros|corridas|troneras), extra(ninguno|escalera|cruz|ariete|toldo|franja), ejes(2|3), armas
    [FamiliaMil("furgones_y_buses", "ruedas")]
    public sealed class Familia_FurgonesYBuses : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("carroceria", "furgon"), morro = f.Texto("morro", "semi"), techo = f.Texto("techo", "liso"), vent = f.Texto("ventanas", "cabina"), extra = f.Texto("extra", "ninguno");
            float L = f.Num("largo", 5f), ancho = f.Num("ancho", 2.1f), alto = f.Num("alto", 1.9f), r = f.Num("rueda", 0.44f);
            var chapa = Mat.Acento;
            float yB = r * 0.85f, yC = yB + 0.85f;
            if (tipo == "doble") alto = 3.1f;
            float yT = yB + alto, zF = L * 0.5f, z0 = -L * 0.5f;
            float hx = ancho * 0.5f;
            float lm = morro == "capot" ? 1.25f : morro == "semi" ? 0.7f : 0f;
            float zP = zF - lm; // pie del parabrisas
            float incl = morro == "chato" ? 0.18f : 0.5f;
            bool separada = tipo == "caja" || tipo == "caudales";
            float zCab = separada ? zP - 1.45f : z0;
            float yCab = separada ? Mathf.Min(yT, yB + 1.75f) : yT;
            float aCab = tipo == "caja" ? ancho * 0.92f : ancho;

            // cuerpo / cabina
            c.Perfil(chapa, new[] { new Vector2(zCab, yB), new Vector2(zP, yB), new Vector2(zP, yC), new Vector2(zP - incl, yCab - 0.1f), new Vector2(zP - incl - 0.22f, yCab), new Vector2(zCab + 0.12f, yCab), new Vector2(zCab, yCab - 0.12f) }, aCab, 0f, 0.95f);
            if (morro == "capot")
                c.Casco(chapa, 0f, (zP - 0.02f, aCab * 0.86f, yB, yC + 0.02f, 0.15f), (zF - 0.1f, aCab * 0.72f, yB, yC - 0.14f, 0.22f), (zF, aCab * 0.66f, yB + 0.08f, yC - 0.2f, 0.25f));
            else if (morro == "semi")
                c.Perfil(chapa, new[] { new Vector2(zP - 0.02f, yB), new Vector2(zF, yB), new Vector2(zF, yC - 0.32f), new Vector2(zF - 0.2f, yC - 0.14f), new Vector2(zP - 0.02f, yC + 0.03f) }, aCab, 0f, 0.93f);
            float ang = Mathf.Atan2(incl, yCab - 0.1f - yC) * Mathf.Rad2Deg, hP = yCab - 0.1f - yC;
            float zPm = zP - incl * 0.5f, yPm = yC + hP * 0.5f;
            if (tipo != "caudales")
                c.Caja(Mat.Vidrio, new Vector3(0f, yPm, zPm + 0.015f), new Vector3(aCab * 0.82f, Mathf.Min(hP * 0.85f, 1.15f), 0.025f), 0f, new Vector3(-ang, 0f, 0f));
            else
                c.Simetrico(s => c.Caja(Mat.Vidrio, new Vector3(s * aCab * 0.2f, yPm + hP * 0.15f, zPm - incl * 0.15f + 0.02f), new Vector3(aCab * 0.3f, hP * 0.32f, 0.025f), 0f, new Vector3(-ang, 0f, 0f)));
            // ventanilla de cabina, puerta, espejos
            c.Simetrico(s =>
            {
                float x = s * (aCab * 0.5f + 0.002f);
                float yv0 = yC + (tipo == "caudales" ? 0.3f : 0.08f), yv1 = Mathf.Min(yCab - 0.2f, yC + 0.75f);
                c.Caja(Mat.Vidrio, new Vector3(x, (yv0 + yv1) * 0.5f, zP - incl - 0.45f), new Vector3(0.014f, yv1 - yv0, 0.66f));
                c.Caja(Mat.MetalOscuro, new Vector3(x, (yB + yC) * 0.5f, zP - incl - 0.9f), new Vector3(0.012f, yC - yB - 0.06f, 0.025f));
                c.Caja(Mat.MetalOscuro, new Vector3(x, yC - 0.1f, zP - incl - 0.72f), new Vector3(0.04f, 0.05f, 0.14f), 0.012f);
                c.Barra(Mat.MetalOscuro, new Vector3(x, yC + 0.15f, zP - 0.15f), new Vector3(x + s * 0.2f, yC + 0.35f, zP - 0.05f), 0.022f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(x + s * 0.22f, yC + 0.45f, zP - 0.05f), new Vector3(0.08f, 0.3f, 0.14f), 0.03f);
            });
            c.Asiento(new Vector3(-ancho * 0.24f, yC, zP - incl - 0.45f)); c.Asiento(new Vector3(ancho * 0.24f, yC, zP - incl - 0.45f));

            // modulo trasero
            if (tipo == "caja")
            {
                c.Caja(Mat.Blanco, new Vector3(0f, (yB + 0.12f + yT) * 0.5f, (z0 + zCab - 0.05f) * 0.5f), new Vector3(ancho * 1.08f, yT - yB - 0.12f, zCab - 0.05f - z0), 0.1f);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * ancho * 0.542f, yC + 0.05f, (z0 + zCab) * 0.5f), new Vector3(0.012f, 0.24f, zCab - z0 - 0.25f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, (yB + yT) * 0.5f, z0 - 0.006f), new Vector3(0.025f, yT - yB - 0.35f, 0.012f));
            }
            else if (tipo == "caudales")
            {
                c.Casco(chapa, 0f, (z0, ancho * 1.02f, yB, yT - 0.05f, 0.16f), (zCab - 0.04f, ancho * 1.02f, yB, yT - 0.05f, 0.16f));
                c.Simetrico(s => c.Repetir(6, i => c.Esfera(Mat.Acero, new Vector3(s * ancho * 0.51f, yC + 0.45f, z0 + 0.3f + i * (zCab - z0 - 0.6f) / 5f), 0.035f, 6, 3)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, (yB + yT) * 0.5f, z0 - 0.02f), new Vector3(ancho * 0.6f, (yT - yB) * 0.7f, 0.06f), 0.02f);
            }
            float zv1 = zP - incl - 0.95f, zv0 = z0 + 0.3f;
            if (tipo != "caja")
            {
                float[] pisos = tipo == "doble" ? new[] { yC + 0.08f, yB + 2.05f } : new[] { yC + 0.08f };
                foreach (var y in pisos)
                {
                    float h = tipo == "doble" ? 0.66f : Mathf.Min(0.75f, yT - y - 0.22f);
                    float zfin = y > yC + 0.5f ? zP - incl - 0.2f : zv1;
                    float az = (separada ? ancho * 0.51f : hx) + 0.004f;
                    c.Simetrico(s =>
                    {
                        if (vent == "cuadros")
                        {
                            int n = Mathf.Max(2, (int)((zfin - zv0) / 0.82f));
                            float p = (zfin - zv0) / n;
                            c.Repetir(n, i => c.Caja(Mat.Vidrio, new Vector3(s * az, y + h * 0.5f, zv0 + p * (i + 0.5f)), new Vector3(0.016f, h, p - 0.16f)));
                        }
                        else if (vent == "corridas")
                        {
                            c.Caja(Mat.Vidrio, new Vector3(s * az, y + h * 0.5f, (zv0 + zfin) * 0.5f), new Vector3(0.016f, h, zfin - zv0));
                            int n = Mathf.Max(1, (int)((zfin - zv0) / 1.3f));
                            c.Repetir(n, i => c.Caja(Mat.Negro, new Vector3(s * (az + 0.006f), y + h * 0.5f, zv0 + (zfin - zv0) * (i + 1f) / (n + 1f)), new Vector3(0.016f, h, 0.05f)));
                        }
                        else if (vent == "troneras")
                            c.Repetir(3, i => { float z = z0 + 0.45f + i * ((separada ? zCab : zfin) - z0 - 0.9f) / 2f; c.Caja(Mat.Vidrio, new Vector3(s * (az + 0.01f), y + 0.12f, z), new Vector3(0.025f, 0.2f, 0.36f)); c.Cilindro(Mat.Negro, new Vector3(s * (az + 0.015f), y - 0.18f, z), 0.07f, 0.05f, Eje.X, 8); });
                    });
                }
                if (vent != "cabina" && !separada)
                    c.Caja(Mat.Vidrio, new Vector3(0f, yT - 0.55f, z0 - 0.004f), new Vector3(ancho * 0.7f, 0.5f, 0.016f));
                if (tipo == "doble") c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * (hx + 0.008f), yB + 1.75f, (z0 + zP - incl) * 0.5f), new Vector3(0.02f, 0.2f, L - lm - incl - 0.15f)));
                if (tipo == "bus" || tipo == "doble" || tipo == "articulado")
                {
                    c.Caja(Mat.Negro, new Vector3(hx + 0.012f, yB + 0.8f, zv1 - 0.45f), new Vector3(0.02f, 1.5f, 0.8f));
                    c.Caja(Mat.Vidrio, new Vector3(hx + 0.02f, yB + 0.92f, zv1 - 0.45f), new Vector3(0.02f, 1.1f, 0.66f));
                    c.Caja(Mat.LuzAmbar, new Vector3(0f, yT - 0.16f, zP - incl - 0.02f), new Vector3(ancho * 0.55f, 0.18f, 0.12f), 0.03f);
                }
            }

            // frente y cola
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yB + 0.08f, zF + 0.04f), new Vector3(ancho * 1.02f, 0.2f, 0.14f), 0.05f);
            c.Caja(Mat.MetalOscuro, new Vector3(0f, yB + 0.06f, z0 - 0.04f), new Vector3(ancho * 1.02f, 0.18f, 0.14f), 0.05f);
            c.Caja(Mat.Negro, new Vector3(0f, yB + 0.33f, zF + 0.008f), new Vector3(ancho * 0.36f, 0.22f, 0.03f), 0.008f);
            c.Simetrico(s =>
            {
                float x = s * ancho * (morro == "capot" ? 0.25f : 0.35f);
                c.Cilindro(Mat.LuzAmbar, new Vector3(x, yB + 0.33f, zF + 0.015f), 0.1f, 0.04f, Eje.Z, 12);
                c.Caja(Mat.LuzRoja, new Vector3(s * ancho * 0.39f, yB + 0.4f, z0 - 0.008f), new Vector3(0.14f, 0.24f, 0.03f), 0.01f);
            });

            // articulado: fuelle y segundo coche
            float zRear = z0;
            if (tipo == "articulado")
            {
                c.Repetir(5, i => c.Caja(i % 2 == 0 ? Mat.Goma : Mat.Negro, new Vector3(0f, (yB + yT) * 0.5f, z0 - 0.1f - i * 0.14f), new Vector3(ancho * (i % 2 == 0 ? 0.98f : 0.86f), (yT - yB) * (i % 2 == 0 ? 0.95f : 0.85f), 0.14f), 0.04f));
                float a = z0 - 0.75f, b = a - 3.4f; zRear = b;
                c.Caja(chapa, new Vector3(0f, (yB + yT) * 0.5f, (a + b) * 0.5f), new Vector3(ancho, yT - yB, a - b), 0.14f);
                c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.Vidrio, new Vector3(s * (hx + 0.004f), yC + 0.45f, b + 0.6f + i * 1.05f), new Vector3(0.016f, 0.72f, 0.86f))));
                c.Caja(Mat.Vidrio, new Vector3(0f, yT - 0.55f, b - 0.004f), new Vector3(ancho * 0.7f, 0.5f, 0.016f));
                c.Simetrico(s => c.Caja(Mat.LuzRoja, new Vector3(s * ancho * 0.39f, yB + 0.4f, b - 0.008f), new Vector3(0.14f, 0.24f, 0.03f), 0.01f));
            }

            // ruedas
            int ejes = f.Entero("ejes", 2);
            float zd = morro == "capot" ? zF - 0.6f : zP - 0.75f - (morro == "chato" ? 0.1f : 0f);
            float[] zs = tipo == "articulado" ? new[] { zd, z0 + 0.7f, zRear + 0.9f } : ejes == 3 ? new[] { zd, z0 + 1.55f, z0 + 0.55f } : new[] { zd, z0 + 0.95f };
            for (int e = 0; e < zs.Length; e++)
            {
                float z = zs[e];
                c.Simetrico(s =>
                {
                    c.Rueda("Rueda_" + e + (s < 0 ? "I" : "D"), new Vector3(s * (hx - 0.08f), r, z), r, 0.3f, Mat.Goma, Mat.Acero);
                    float a = r + 0.08f;
                    c.Perfil(Mat.Negro, new[] { new Vector2(z - a, yB - 0.01f), new Vector2(z - a * 0.7f, r + a * 0.72f), new Vector2(z - a * 0.28f, r + a), new Vector2(z + a * 0.28f, r + a), new Vector2(z + a * 0.7f, r + a * 0.72f), new Vector2(z + a, yB - 0.01f) }, 0.04f, s * (hx + 0.0f));
                });
            }

            // techo
            float tz0 = z0 + 0.35f, tz1 = separada ? zCab - 0.35f : zP - incl - 0.55f, tzm = (tz0 + tz1) * 0.5f, tl = tz1 - tz0;
            if (techo == "alto")
                c.Casco(tipo == "caja" ? Mat.Blanco : chapa, 0f, (z0 + 0.04f, ancho * 0.94f, yT - 0.08f, yT + 0.42f, 0.25f), (tz1, ancho * 0.94f, yT - 0.08f, yT + 0.42f, 0.25f), (tz1 + 0.45f, ancho * 0.8f, yT - 0.08f, yT + 0.06f, 0.2f));
            else if (techo == "rejilla")
            {
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.42f, yT + 0.18f, tz0), new Vector3(s * ancho * 0.42f, yT + 0.18f, tz1), 0.035f, 6); c.Repetir(3, i => c.Barra(Mat.MetalOscuro, new Vector3(s * ancho * 0.42f, yT - 0.05f, tz0 + tl * i * 0.5f), new Vector3(s * ancho * 0.42f, yT + 0.18f, tz0 + tl * i * 0.5f), 0.03f, 6)); });
                c.Caja(Mat.Cuero, new Vector3(-0.25f, yT + 0.33f, tzm + tl * 0.2f), new Vector3(0.8f, 0.34f, 0.7f), 0.09f);
                c.Caja(Mat.Tela, new Vector3(0.3f, yT + 0.3f, tzm - tl * 0.22f), new Vector3(0.7f, 0.28f, 1.0f), 0.1f);
                c.Cilindro(Mat.Goma, new Vector3(0.15f, yT + 0.3f, tzm + tl * 0.1f - 0.15f), r * 0.8f, 0.24f, Eje.Y, 12);
            }
            else if (techo == "balizas")
            {
                float zb = (separada ? zP - incl - 0.45f : zP - incl - 0.5f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yCab + 0.05f, zb), new Vector3(aCab * 0.7f, 0.09f, 0.3f), 0.03f);
                c.Simetrico(s => c.Caja(s < 0 ? Mat.LuzRoja : Mat.LuzCian, new Vector3(s * aCab * 0.23f, yCab + 0.16f, zb), new Vector3(aCab * 0.2f, 0.16f, 0.24f), 0.06f));
            }
            else if (techo == "aire")
            {
                c.Caja(Mat.Blanco, new Vector3(0f, yT + 0.14f, tzm - tl * 0.2f), new Vector3(ancho * 0.72f, 0.3f, tl * 0.36f), 0.1f);
                c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.33f, yT + 0.31f, tzm - tl * 0.2f), 0.24f, 0.05f, Eje.Y, 12));
                c.Caja(Mat.Gris, new Vector3(0f, yT + 0.07f, tzm + tl * 0.28f), new Vector3(ancho * 0.45f, 0.16f, 0.6f), 0.05f);
            }
            else if (techo == "altavoces")
            {
                c.Barra(Mat.Metal, new Vector3(0f, yT - 0.05f, tzm), new Vector3(0f, yT + 0.55f, tzm), 0.06f);
                c.Simetrico(s => { c.Cono(Mat.Gris, new Vector3(0f, yT + 0.55f, tzm + s * 0.3f), s < 0 ? 0.33f : 0.08f, s < 0 ? 0.08f : 0.33f, 0.45f, Eje.Z, 12); });
                c.Barra(Mat.Metal, new Vector3(-0.6f, yT, tz0), new Vector3(-0.6f, yT + 1.3f, tz0 - 0.1f), 0.02f, 6);
            }
            if (extra == "escalera")
            {
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(0.45f + s * 0.18f, yB + 0.15f, zRear - 0.12f), new Vector3(0.45f + s * 0.18f, yT + 0.2f, zRear - 0.12f), 0.03f, 6));
                c.Repetir(6, i => c.Barra(Mat.Acero, new Vector3(0.27f, yB + 0.35f + i * (yT - yB - 0.3f) / 6f, zRear - 0.12f), new Vector3(0.63f, yB + 0.35f + i * (yT - yB - 0.3f) / 6f, zRear - 0.12f), 0.022f, 6));
            }
            else if (extra == "cruz")
            {
                float z = (z0 + zCab) * 0.5f, x = ancho * 0.555f, y = yC + 0.6f;
                c.Simetrico(s => { c.Caja(Mat.Rojo, new Vector3(s * x, y, z), new Vector3(0.02f, 0.62f, 0.2f)); c.Caja(Mat.Rojo, new Vector3(s * x, y, z), new Vector3(0.024f, 0.2f, 0.62f)); });
                c.Caja(Mat.Rojo, new Vector3(0f, yT + 0.012f, z), new Vector3(0.62f, 0.02f, 0.2f)); c.Caja(Mat.Rojo, new Vector3(0f, yT + 0.016f, z), new Vector3(0.2f, 0.02f, 0.62f));
            }
            else if (extra == "ariete")
            {
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(zF, yB - 0.2f), new Vector2(zF + 0.65f, yB + 0.1f), new Vector2(zF, yC) }, ancho * 1.12f, 0f, 0.9f);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (hx + 0.05f), yC + 0.0f, (z0 + zP) * 0.5f), new Vector3(0.1f, 0.14f, zP - z0), 0.03f));
            }
            else if (extra == "toldo")
            {
                float z = z0 + 1.6f, y = yT - 0.15f;
                c.Caja(Mat.Rojo, new Vector3(-hx - 0.55f, y - 0.12f, z), new Vector3(1.15f, 0.07f, 2.2f), 0.02f, new Vector3(0f, 0f, 13f));
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(-hx - 1.05f, y - 0.24f, z + s * 1.0f), new Vector3(-hx, yB + 0.6f, z + s * 1.0f), 0.025f, 6));
                c.Caja(Mat.Madera, new Vector3(-hx - 0.1f, yC + 0.02f, z), new Vector3(0.28f, 0.07f, 1.9f), 0.02f);
                c.Caja(Mat.Negro, new Vector3(-hx - 0.006f, yC + 0.45f, z), new Vector3(0.012f, 0.7f, 1.8f));
            }
            else if (extra == "franja")
                c.Simetrico(s => { c.Caja(Mat.Negro, new Vector3(s * (hx + 0.008f), yC - 0.18f, (z0 + zP) * 0.5f), new Vector3(0.014f, 0.09f, zP - z0 - 0.3f)); c.Caja(Mat.Negro, new Vector3(s * (hx + 0.008f), yC - 0.36f, (z0 + zP) * 0.5f), new Vector3(0.014f, 0.09f, zP - z0 - 0.3f)); });

            string arma = f.Texto("armas", "ninguna");
            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float za = z0 + 1.3f, yTa = yT + (techo == "alto" ? 0.42f : 0f), yt = yTa + 0.18f;
                c.Tubo(Mat.MetalOscuro, new Vector3(0f, yTa + 0.04f, za), 0.55f, 0.36f, 0.14f, Eje.Y, 14);
                var (pivote, cano) = c.Torreta(new Vector3(0f, yt, za), new Vector3(0f, yt + 0.2f, za + 0.3f), !canon);
                c.En(pivote, () =>
                {
                    c.Cupula(Mat.MetalOscuro, new Vector3(0f, yTa, za), 0.34f, 0.22f, 12, 3);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, yt + 0.2f, za), new Vector3(0.22f, 0.22f, 0.6f), 0.05f);
                    c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.34f, yt + 0.22f, za + 0.3f), new Vector3(0.36f, 0.46f, 0.06f), 0.02f, new Vector3(0f, s * 20f, 0f)));
                });
                c.En(cano, () =>
                {
                    float largo = canon ? 1.6f : 1.0f;
                    c.Tubo(Mat.Negro, new Vector3(0f, yt + 0.2f, za + 0.3f + largo * 0.5f), canon ? 0.1f : 0.045f, canon ? 0.06f : 0.022f, largo, Eje.Z, 10);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yt + 0.2f, za + 0.3f + largo), canon ? 0.14f : 0.065f, 0.14f, Eje.Z, 10);
                });
                c.Boca(new Vector3(0f, yt + 0.2f, za + 0.4f + (canon ? 1.6f : 1.0f)));
                c.Asiento(new Vector3(0f, yT - 0.5f, za));
            }
            // tantos puntos de asiento como declara la ficha
            int plazas = f.Entero("asientos", 1);
            while (c.Plano.Asientos.Count < plazas) { var a = c.Plano.Asientos[c.Plano.Asientos.Count % 2 == 0 && c.Plano.Asientos.Count > 1 ? c.Plano.Asientos.Count - 2 : c.Plano.Asientos.Count - 1]; c.Asiento(a + new Vector3(0f, 0f, -0.8f)); }
            while (c.Plano.Asientos.Count > plazas) c.Plano.Asientos.RemoveAt(c.Plano.Asientos.Count - 1);
            c.Colision(new Vector3(0f, (yB + yT) * 0.5f, (zRear + zF) * 0.5f), new Vector3(ancho + 0.1f, yT - yB, zF - zRear));
            c.Colision(new Vector3(0f, r, (zRear + zF) * 0.5f), new Vector3(ancho, r * 2f, zF - zRear - 0.6f));
        }
    }
}
