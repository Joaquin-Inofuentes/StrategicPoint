using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Camiones de carga. E: cabina(chata|morro|redonda|blindada|doble), caja(lona|abierta|contenedor|plataforma|estacas|furgon|frigo|troncos|tubos),
    // ejes(2|3|4), toro, escape, techo(nada|deflector|portaequipaje|auxilio), armas(ninguna|metralleta).
    [FamiliaMil("camiones_carga", "ruedas")]
    public sealed class Familia_CamionesCarga : IFamiliaDePieza
    {

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float z, float y) => new Vector2(z, y);
        const float R = 0.56f;

        static void Rueda(ConstructorDePieza c, string n, Vector3 p, float w)
        {
            c.Rueda(n, p, R, w, Mat.Goma, Mat.Acero, 12);
            c.En(c.Plano.Buscar(n), () =>
            {
                c.Repetir(10, i => { float a = i * 36f, g = a * Mathf.Deg2Rad; c.Caja(Mat.Goma, p + V(0, Mathf.Cos(g) * R, Mathf.Sin(g) * R), V(w * 0.95f, 0.06f, 0.11f), 0f, V(a, 0, 0)); });
                float s = Mathf.Sign(p.x);
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f; c.Cilindro(Mat.MetalOscuro, p + V(s * w * 0.37f, Mathf.Cos(g) * R * 0.38f, Mathf.Sin(g) * R * 0.38f), 0.035f, 0.05f, Eje.X, 6); });
            });
        }

        // Chasis, ruedas y cabina. Devuelve la z de la cara trasera de la cabina y la altura del techo.
        static (float zCab, float yTecho) Camion(ConstructorDePieza c, Mat chapa, string cabina, int ejes, float zF, float zCola, bool toro, bool escape)
        {
            const float y = 0.92f;
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.45f, y, (zF + zCola) * 0.5f - 0.05f), V(0.16f, 0.24f, zF - zCola - 0.2f), 0.03f));
            float zd = zF - 0.95f, zt = zCola + 0.85f;
            float[] zs = ejes == 4 ? new[] { zd, zd - 1.3f, zt + 1.3f, zt } : ejes == 3 ? new[] { zd, zt + 1.3f, zt } : new[] { zd, zt };
            for (int e = 0; e < zs.Length; e++)
            {
                float z = zs[e];
                c.Barra(Mat.MetalOscuro, V(-0.95f, R, z), V(0.95f, R, z), 0.09f);
                c.Esfera(Mat.MetalOscuro, V(0, R, z), 0.2f, 10, 5);
                c.Simetrico(s =>
                {
                    Rueda(c, "Rueda_" + e + (s < 0 ? "I" : "D"), V(s * 1.05f, R, z), 0.42f);
                    c.Caja(Mat.MetalOscuro, V(s * 0.45f, (R + y) * 0.5f, z), V(0.12f, y - R, 0.5f), 0.02f);
                });
            }
            void Guardabarros(float z, Mat m) => c.Simetrico(s => c.Perfil(m, new[] { P(z - R - 0.2f, R + 0.2f), P(z - R * 0.6f, R * 2f + 0.14f), P(z + R * 0.6f, R * 2f + 0.14f), P(z + R + 0.2f, R + 0.2f), P(z + R + 0.08f, R + 0.2f), P(z + R * 0.5f, R * 2f + 0.04f), P(z - R * 0.5f, R * 2f + 0.04f), P(z - R - 0.08f, R + 0.2f) }, 0.48f, s * 1.06f));
            float zCab, yTecho;
            float yc = y + 0.12f;
            void Faros(float z, float alt, float x)
            {
                c.Simetrico(s => { c.Cilindro(Mat.MetalOscuro, V(s * x, alt, z), 0.13f, 0.08f, Eje.Z, 12); c.Cilindro(Mat.LuzAmbar, V(s * x, alt, z + 0.05f), 0.095f, 0.03f, Eje.Z, 12); });
            }
            void Parrilla(float z, float alt, float an) => c.Repetir(5, i => c.Caja(Mat.Negro, V(0, alt - 0.2f + i * 0.1f, z), V(an, 0.045f, 0.04f), 0.01f));
            void Espejos(float z, float alt, float x) => c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * x, alt, z), V(s * (x + 0.24f), alt + 0.08f, z + 0.1f), 0.025f, 6); c.Caja(Mat.MetalOscuro, V(s * (x + 0.26f), alt + 0.08f, z + 0.11f), V(0.07f, 0.38f, 0.16f), 0.025f); });
            float zPar = zF + 0.06f;
            if (cabina == "chata")
            {
                zCab = zF - 1.75f; yTecho = yc + 1.85f;
                c.Perfil(chapa, new[] { P(zCab, yc), P(zF, yc), P(zF, yc + 0.95f), P(zF - 0.22f, yTecho - 0.1f), P(zF - 0.4f, yTecho), P(zCab, yTecho) }, 2.35f, 0, 0.95f);
                c.Caja(Mat.Vidrio, V(0, yc + 1.34f, zF - 0.1f), V(2.0f, 0.68f, 0.05f), 0.01f, V(-16, 0, 0));
                c.Caja(chapa, V(0, yc + 1.34f, zF - 0.075f), V(0.08f, 0.72f, 0.05f), 0.01f, V(-16, 0, 0));
                c.Simetrico(s => { c.Caja(Mat.Vidrio, V(s * 1.18f, yc + 1.34f, zF - 0.85f), V(0.03f, 0.6f, 0.9f), 0.008f); c.Caja(Mat.MetalOscuro, V(s * 1.19f, yc + 0.8f, zF - 1.0f), V(0.03f, 0.06f, 0.2f)); });
                Parrilla(zF + 0.02f, yc + 0.48f, 1.3f); Faros(zF + 0.02f, yc + 0.2f, 0.88f);
                Espejos(zF - 0.25f, yc + 1.2f, 1.15f);
                Guardabarros(zd, Mat.MetalOscuro);
            }
            else if (cabina == "morro" || cabina == "doble")
            {
                float largoCab = cabina == "doble" ? 2.2f : 1.25f;
                float zm = zF - 1.35f; zCab = zm - largoCab; yTecho = yc + 1.7f;
                c.Casco(chapa, 0, (zm, 1.65f, yc, yc + 0.95f, 0.12f), (zF - 0.1f, 1.4f, yc, yc + 0.8f, 0.18f), (zF, 1.3f, yc + 0.05f, yc + 0.7f, 0.2f));
                c.Perfil(chapa, new[] { P(zCab, yc - 0.05f), P(zm + 0.02f, yc - 0.05f), P(zm + 0.02f, yc + 1.0f), P(zm - 0.25f, yTecho), P(zCab, yTecho) }, 2.3f, 0, 0.95f);
                c.Caja(Mat.Vidrio, V(0, yc + 1.34f, zm - 0.09f), V(1.95f, 0.56f, 0.05f), 0.01f, V(-21, 0, 0));
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, V(s * 1.155f, yc + 1.27f, zm - 0.65f), V(0.03f, 0.5f, 0.6f), 0.008f);
                    if (cabina == "doble") c.Caja(Mat.Vidrio, V(s * 1.155f, yc + 1.27f, zm - 1.55f), V(0.03f, 0.5f, 0.7f), 0.008f);
                    c.Caja(Mat.MetalOscuro, V(s * 1.05f, yc - 0.2f, zm - 0.65f), V(0.34f, 0.08f, 0.9f), 0.02f);
                });
                Parrilla(zF + 0.02f, yc + 0.38f, 0.85f); Faros(zF + 0.02f, yc + 0.45f, 0.56f);
                Espejos(zm - 0.1f, yc + 1.1f, 1.13f);
                Guardabarros(zd, chapa);
            }
            else if (cabina == "redonda")
            {
                float zm = zF - 1.4f; zCab = zm - 1.2f; yTecho = yc + 1.75f;
                c.Casco(chapa, 0, (zm, 1.3f, yc, yc + 0.98f, 0.3f), (zF - 0.45f, 1.0f, yc, yc + 0.85f, 0.35f), (zF - 0.08f, 0.82f, yc - 0.05f, yc + 0.7f, 0.35f));
                c.Perfil(chapa, new[] { P(zCab, yc), P(zm, yc), P(zm, yc + 1.05f), P(zm - 0.12f, yc + 1.5f), P(zm - 0.4f, yTecho), P(zCab + 0.3f, yTecho), P(zCab, yc + 1.45f) }, 2.1f, 0, 0.88f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, V(s * 0.46f, yc + 1.33f, zm - 0.05f), V(0.78f, 0.42f, 0.05f), 0.015f, V(-15, 0, 0));
                    c.Caja(Mat.Vidrio, V(s * 1.055f, yc + 1.25f, zm - 0.6f), V(0.03f, 0.45f, 0.6f), 0.008f);
                    // guardabarros independientes y estribos
                    c.Cilindro(chapa, V(s * 0.88f, yc + 0.34f, zF - 0.33f), 0.2f, 0.3f, Eje.Z, 12);
                    c.Cilindro(Mat.LuzAmbar, V(s * 0.88f, yc + 0.34f, zF - 0.16f), 0.14f, 0.05f, Eje.Z, 12);
                    c.Caja(Mat.MetalOscuro, V(s * 1.05f, R + 0.22f, zm - 0.5f), V(0.45f, 0.08f, 1.0f), 0.025f);
                });
                c.Repetir(6, i => c.Caja(Mat.Acero, V(-0.25f + i * 0.1f, yc + 0.33f, zF - 0.06f), V(0.04f, 0.62f, 0.05f), 0.01f));
                Espejos(zm - 0.1f, yc + 1.1f, 1.04f);
                Guardabarros(zd, chapa);
            }
            else // blindada
            {
                float zm = zF - 1.25f; zCab = zm - 1.45f; yTecho = yc + 1.7f;
                c.Casco(chapa, 0, (zm, 2.3f, yc - 0.15f, yc + 0.95f, 0.18f), (zF, 1.7f, yc + 0.05f, yc + 0.55f, 0.25f));
                c.Casco(chapa, 0, (zCab, 2.4f, yc - 0.15f, yTecho, 0.2f), (zm - 0.45f, 2.4f, yc - 0.15f, yTecho, 0.2f), (zm + 0.02f, 2.3f, yc - 0.15f, yc + 0.95f, 0.18f));
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, V(s * 0.45f, yc + 1.34f, zm - 0.19f), V(0.62f, 0.26f, 0.06f), 0.012f, V(-31, 0, 0));
                    c.Caja(Mat.Vidrio, V(s * 1.205f, yc + 1.12f, zm - 0.85f), V(0.03f, 0.26f, 0.45f), 0.008f);
                    c.Caja(Mat.MetalOscuro, V(s * 1.21f, yc + 0.5f, zm - 0.85f), V(0.05f, 0.65f, 0.75f), 0.015f);
                });
                Parrilla(zF + 0.02f, yc + 0.3f, 0.9f); Faros(zF + 0.02f, yc + 0.3f, 0.65f);
                Guardabarros(zd, Mat.MetalOscuro);
            }
            if (ejes == 4) Guardabarros(zd - 1.3f, Mat.MetalOscuro);
            c.Caja(Mat.MetalOscuro, V(0, y - 0.12f, zPar), V(2.4f, 0.24f, 0.2f), 0.05f);
            if (toro)
            {
                c.Cable(Mat.Acero, 0.06f, 8, V(-0.95f, y - 0.1f, zPar + 0.14f), V(-0.8f, yc + 0.85f, zPar + 0.2f), V(0.8f, yc + 0.85f, zPar + 0.2f), V(0.95f, y - 0.1f, zPar + 0.14f));
                c.Repetir(4, i => c.Barra(Mat.Acero, V(-0.54f + i * 0.36f, y - 0.1f, zPar + 0.14f), V(-0.54f + i * 0.36f, yc + 0.85f, zPar + 0.2f), 0.04f));
            }
            if (escape)
            {
                c.Barra(Mat.MetalOscuro, V(1.0f, y, zCab - 0.14f), V(1.0f, yTecho + 0.35f, zCab - 0.14f), 0.085f, 10);
                c.Cilindro(Mat.Acero, V(1.0f, yTecho - 0.3f, zCab - 0.14f), 0.12f, 0.7f, Eje.Y, 10);
            }
            else c.Cilindro(Mat.Metal, V(0.85f, y - 0.15f, zCab - 0.1f), 0.28f, 0.75f, Eje.Z, 14);
            c.Caja(Mat.MetalOscuro, V(0, y - 0.05f, zCola + 0.05f), V(2.2f, 0.16f, 0.12f), 0.03f);
            c.Simetrico(s => { c.Caja(Mat.LuzRoja, V(s * 0.85f, y - 0.05f, zCola - 0.02f), V(0.2f, 0.11f, 0.04f), 0.012f); c.Caja(Mat.Goma, V(s * 1.05f, R + 0.08f, zt - R - 0.14f), V(0.42f, 0.55f, 0.03f)); });
            c.Asiento(V(-0.55f, yc + 0.75f, zCab + 0.55f)); c.Asiento(V(0.55f, yc + 0.75f, zCab + 0.55f));
            return (zCab, yTecho);
        }

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var chapa = Mat.Acento;
            string cabina = f.Texto("cabina", "morro"), caja = f.Texto("caja", "lona"), extra = f.Texto("techo", "nada"), arma = f.Texto("armas", "ninguna");
            int ejes = f.Entero("ejes", 2);
            float largo = f.Num("largo", 6.4f), zF = largo * 0.5f, zCola = -zF;
            var (zCab, yT) = Camion(c, chapa, cabina, ejes, zF, zCola, f.Si("toro"), f.Si("escape"));

            float z0 = zCola + 0.05f, z1 = zCab - 0.28f, zm = (z0 + z1) * 0.5f, L = z1 - z0;
            float yp = 1.34f;
            c.Caja(Mat.MetalOscuro, V(0, yp - 0.2f, zm), V(1.3f, 0.14f, L), 0.03f);
            void Piso(Mat m) => c.Caja(m, V(0, yp - 0.07f, zm), V(2.45f, 0.14f, L), 0.035f);
            void Barandas(float alto, Mat m)
            {
                c.Simetrico(s =>
                {
                    c.Caja(m, V(s * 1.2f, yp + alto * 0.5f, zm), V(0.08f, alto, L), 0.025f);
                    c.Repetir(4, i => c.Caja(Mat.MetalOscuro, V(s * 1.25f, yp + alto * 0.5f, z0 + 0.12f + i * (L - 0.24f) / 3f), V(0.04f, alto + 0.04f, 0.1f), 0.012f));
                });
                c.Caja(m, V(0, yp + alto * 0.5f, z0 + 0.04f), V(2.34f, alto, 0.08f), 0.025f);
                c.Caja(m, V(0, yp + alto * 0.6f, z1 - 0.04f), V(2.34f, alto * 1.2f, 0.08f), 0.025f);
            }
            if (caja == "lona")
            {
                Piso(chapa); Barandas(0.55f, chapa);
                c.Simetrico(s => c.Caja(Mat.Madera, V(s * 0.95f, yp + 0.42f, zm), V(0.4f, 0.08f, L - 0.2f), 0.02f));
                int n = 4;
                c.Repetir(n, i =>
                {
                    float a = z0 + i * L / n, b = a + L / n, m = (a + b) * 0.5f;
                    c.Casco(Mat.Tela, 0, (a, 2.36f, yp + 0.55f, yp + 1.62f, 0.26f), (m, 2.42f, yp + 0.55f, yp + 1.74f, 0.28f), (b, 2.36f, yp + 0.55f, yp + 1.62f, 0.26f));
                });
                c.Repetir(n + 1, i => c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 1.21f, yp, z0 + 0.05f + i * (L - 0.1f) / n), V(s * 1.21f, yp + 0.9f, z0 + 0.05f + i * (L - 0.1f) / n), 0.03f, 6)));
            }
            else if (caja == "abierta")
            {
                Piso(chapa); Barandas(0.7f, chapa);
                c.Repetir(6, i =>
                {
                    float z = z0 + 0.55f + (i / 2) * (L - 1.1f) / 2f, x = i % 2 == 0 ? -0.56f : 0.56f, t = c.Rango(0.75f, 0.95f);
                    c.Caja(Mat.Madera, V(x, yp + t * 0.5f, z), V(t, t, t), 0.04f, V(0, c.Rango(-10f, 10f), 0));
                    c.Caja(Mat.MaderaOscura, V(x, yp + t * 0.5f, z), V(t * 1.03f, t * 0.12f, t * 1.03f), 0.01f);
                });
                c.Cilindro(Mat.Oliva, V(0, yp + 1.05f, zm), 0.28f, 0.8f, Eje.Y, 12);
            }
            else if (caja == "contenedor")
            {
                Piso(Mat.MetalOscuro);
                float h = 1.85f;
                c.Caja(chapa, V(0, yp + h * 0.5f, zm), V(2.42f, h, L - 0.08f), 0.05f);
                c.Simetrico(s => c.Repetir(10, i => c.Caja(chapa, V(s * 1.23f, yp + h * 0.5f, z0 + 0.3f + i * (L - 0.6f) / 9f), V(0.05f, h - 0.2f, 0.14f), 0.015f)));
                c.Simetrico(s => c.Repetir(2, i => c.Barra(Mat.Acero, V(s * (0.25f + i * 0.55f), yp + 0.1f, z0 + 0.02f), V(s * (0.25f + i * 0.55f), yp + h - 0.1f, z0 + 0.02f), 0.035f, 6)));
                c.Caja(Mat.Blanco, V(0, yp + h + 0.012f, zm), V(0.9f, 0.03f, 1.2f), 0.008f);
            }
            else if (caja == "plataforma")
            {
                Piso(Mat.Madera);
                c.Caja(chapa, V(0, yp + 0.4f, z1 - 0.07f), V(2.45f, 0.8f, 0.14f), 0.04f);
                // carrete de cable y cajas amarradas
                float zc = z0 + 1.0f;
                c.Simetrico(s => c.Cilindro(Mat.Madera, V(s * 0.55f, yp + 0.8f, zc), 0.8f, 0.12f, Eje.X, 16));
                c.Cilindro(Mat.Negro, V(0, yp + 0.8f, zc), 0.55f, 1.0f, Eje.X, 16);
                c.Simetrico(s => c.Cuna(Mat.MetalOscuro, V(0, yp + 0.1f, zc + s * 0.72f), V(1.3f, 0.2f, 0.25f), V(0, s > 0 ? 0 : 180, 0)));
                c.Caja(Mat.Oliva, V(0, yp + 0.35f, z1 - 0.8f), V(1.8f, 0.7f, 0.9f), 0.08f);
                c.Simetrico(s => c.Caja(Mat.Amarillo, V(s * 0.5f, yp + 0.36f, z1 - 0.8f), V(0.1f, 0.73f, 0.93f), 0.01f));
            }
            else if (caja == "estacas")
            {
                Piso(Mat.Madera);
                c.Simetrico(s =>
                {
                    c.Repetir(7, i => c.Caja(chapa, V(s * 1.18f, yp + 0.6f, z0 + 0.07f + i * (L - 0.14f) / 6f), V(0.09f, 1.2f, 0.09f), 0.02f));
                    c.Repetir(3, i => c.Caja(Mat.Madera, V(s * 1.18f, yp + 0.3f + i * 0.38f, zm), V(0.06f, 0.17f, L), 0.015f));
                });
                c.Repetir(3, i => c.Caja(Mat.Madera, V(0, yp + 0.3f + i * 0.38f, z0 + 0.06f), V(2.3f, 0.17f, 0.06f), 0.015f));
                c.Repetir(5, i => c.Caja(Mat.Tela, V((i % 2 == 0 ? -0.4f : 0.4f), yp + 0.25f + (i / 4) * 0.4f, z0 + 0.6f + (i % 4) * (L - 1.2f) / 3f), V(0.95f, 0.5f, 0.75f), 0.2f, V(0, c.Rango(-15f, 15f), 0)));
            }
            else if (caja == "furgon" || caja == "frigo")
            {
                Piso(Mat.MetalOscuro);
                float h = 2.1f;
                c.Casco(caja == "frigo" ? Mat.Blanco : chapa, 0, (z0, 2.45f, yp, yp + h, 0.07f), (z1, 2.45f, yp, yp + h, 0.07f));
                c.Simetrico(s => c.Caja(caja == "frigo" ? chapa : Mat.MetalOscuro, V(s * 1.23f, yp + h * 0.4f, zm), V(0.03f, 0.3f, L - 0.1f), 0.008f));
                c.Caja(Mat.MetalOscuro, V(0, yp + h * 0.5f, z0 - 0.01f), V(0.04f, h - 0.3f, 0.03f));
                c.Simetrico(s => c.Caja(Mat.Acero, V(s * 0.18f, yp + h * 0.45f, z0 - 0.03f), V(0.22f, 0.05f, 0.04f), 0.01f));
                if (caja == "frigo")
                {
                    c.Caja(Mat.Gris, V(0, yp + h - 0.1f, z1 + 0.16f), V(1.7f, 0.75f, 0.45f), 0.14f);
                    c.Simetrico(s => { c.Anillo(Mat.MetalOscuro, V(s * 0.4f, yp + h + 0.28f, z1 + 0.16f), 0.18f, 0.05f, Eje.Y, 14, 6); c.Caja(Mat.Negro, V(s * 0.4f, yp + h - 0.1f, z1 + 0.39f), V(0.55f, 0.35f, 0.03f)); });
                }
            }
            else if (caja == "troncos")
            {
                c.Repetir(3, i =>
                {
                    float z = z0 + 0.35f + i * (L - 0.7f) / 2f;
                    c.Caja(chapa, V(0, yp - 0.05f, z), V(2.5f, 0.18f, 0.22f), 0.03f);
                    c.Simetrico(s => c.Caja(chapa, V(s * 1.18f, yp + 0.6f, z), V(0.12f, 1.3f, 0.14f), 0.03f));
                });
                float r = 0.27f;
                void Tronco(float x, float yy) { float d = c.Rango(-0.2f, 0.2f); c.Cilindro(Mat.MaderaOscura, V(x, yy, zm + d * 0.3f), r, L + 0.2f, Eje.Z, 10); c.Simetrico(s => c.Cilindro(Mat.Madera, V(x, yy, zm + d * 0.3f + s * (L + 0.2f) * 0.5f), r * 0.82f, 0.03f, Eje.Z, 10)); }
                c.Repetir(4, i => Tronco(-0.81f + i * 0.54f, yp + 0.3f));
                c.Repetir(3, i => Tronco(-0.54f + i * 0.54f, yp + 0.75f));
                c.Repetir(2, i => Tronco(-0.27f + i * 0.54f, yp + 1.2f));
            }
            else // tubos
            {
                Piso(Mat.MetalOscuro);
                float r = 0.36f;
                void Cano(float x, float yy) => c.Tubo(Mat.Gris, V(x, yy, zm), r, r - 0.07f, L + 0.3f, Eje.Z, 14);
                c.Repetir(3, i => Cano(-0.75f + i * 0.75f, yp + r + 0.05f));
                c.Repetir(2, i => Cano(-0.375f + i * 0.75f, yp + r + 0.7f));
                c.Repetir(2, i => c.Caja(chapa, V(0, yp + 0.06f, z0 + 0.5f + i * (L - 1f)), V(2.45f, 0.14f, 0.25f), 0.03f));
                c.Simetrico(s => c.Repetir(2, i => c.Caja(chapa, V(s * 1.17f, yp + 0.45f, z0 + 0.5f + i * (L - 1f)), V(0.12f, 0.9f, 0.14f), 0.03f)));
                c.Caja(chapa, V(0, yp + 0.55f, z1 + 0.12f), V(2.4f, 1.1f, 0.12f), 0.04f);
            }

            float zTecho = zCab + 0.6f;
            if (extra == "deflector") c.Cuna(chapa, V(0, yT + 0.3f, zTecho), V(2.1f, 0.62f, 1.0f));
            else if (extra == "portaequipaje")
            {
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * 0.95f, yT + 0.2f, zCab + 0.1f), V(s * 0.95f, yT + 0.2f, zCab + 1.15f), 0.03f); c.Barra(Mat.MetalOscuro, V(s * 0.95f, yT - 0.05f, zCab + 0.6f), V(s * 0.95f, yT + 0.2f, zCab + 0.6f), 0.035f); });
                c.Repetir(4, i => c.Barra(Mat.MetalOscuro, V(-0.95f, yT + 0.2f, zCab + 0.1f + i * 0.35f), V(0.95f, yT + 0.2f, zCab + 0.1f + i * 0.35f), 0.025f, 6));
                c.Cilindro(Mat.Oliva, V(0, yT + 0.38f, zCab + 0.35f), 0.17f, 1.6f, Eje.X, 10);
                c.Caja(Mat.Tela, V(-0.35f, yT + 0.38f, zCab + 0.85f), V(0.8f, 0.34f, 0.45f), 0.12f);
            }
            else if (extra == "auxilio")
            {
                c.Cilindro(Mat.Goma, V(0, yT + 0.16f, zTecho), R * 0.95f, 0.34f, Eje.Y, 16);
                c.Cilindro(Mat.Acero, V(0, yT + 0.2f, zTecho), R * 0.5f, 0.3f, Eje.Y, 14);
            }
            if (arma == "metralleta")
            {
                float y = yT + 0.55f, z = zCab + 0.6f;
                c.Tubo(Mat.MetalOscuro, V(0, yT + 0.08f, z), 0.48f, 0.38f, 0.18f, Eje.Y, 16);
                c.Barra(Mat.MetalOscuro, V(0, yT, z), V(0, y, z), 0.07f);
                var (piv, cano) = c.Torreta(V(0, y, z), V(0, y + 0.1f, z + 0.25f), true);
                c.En(piv, () =>
                {
                    c.Caja(Mat.MetalOscuro, V(0, y + 0.1f, z), V(0.16f, 0.2f, 0.55f), 0.035f);
                    c.Simetrico(s => c.Caja(Mat.Oliva, V(s * 0.3f, y + 0.08f, z + 0.3f), V(0.4f, 0.5f, 0.05f), 0.015f, V(0, s * 15, 0)));
                });
                c.En(cano, () => { c.Tubo(Mat.MetalOscuro, V(0, y + 0.11f, z + 0.75f), 0.055f, 0.03f, 1.0f, Eje.Z, 10); c.Cilindro(Mat.Negro, V(0, y + 0.11f, z + 1.25f), 0.08f, 0.14f, Eje.Z, 10); });
                c.Boca(V(0, y + 0.11f, z + 1.35f));
                c.Asiento(V(0, yT - 0.2f, z - 0.2f));
            }
            c.Colision(V(0, 1.35f, zm), V(2.5f, 1.5f, L + 0.2f));
            c.Colision(V(0, 1.7f, (zCab + zF) * 0.5f), V(2.4f, 2.0f, zF - zCab));
        }
    }
}
