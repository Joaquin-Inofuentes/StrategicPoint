using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Camiones de trabajo. E: equipo(cisterna|esferas|grua|auxilio|volcador|hormigonera|escalera|tolva|cesta), cabina(chata|morro|redonda|blindada|doble),
    // ejes(2|3|4), toro, escape, baliza.
    [FamiliaMil("camiones_cisterna_y_grua", "ruedas")]
    public sealed class Familia_CamionesCisternaYGrua : IFamiliaDePieza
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
            string cabina = f.Texto("cabina", "morro"), equipo = f.Texto("equipo", "cisterna");
            int ejes = f.Entero("ejes", 2);
            float largo = f.Num("largo", 6.6f), zF = largo * 0.5f, zCola = -zF;
            var (zCab, yT) = Camion(c, chapa, cabina, ejes, zF, zCola, f.Si("toro"), f.Si("escape"));
            float z0 = zCola + 0.08f, z1 = zCab - 0.3f, zm = (z0 + z1) * 0.5f, L = z1 - z0, yp = 1.3f;
            c.Caja(Mat.MetalOscuro, V(0, yp - 0.16f, zm), V(1.4f, 0.18f, L), 0.04f);
            void Pasarelas() => c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 1.03f, yp - 0.08f, zm), V(0.4f, 0.1f, L), 0.025f));
            void Escalerilla(float x, float z, float a, float b)
            {
                c.Simetrico(s => c.Barra(Mat.Acero, V(x + s * 0.16f, a, z), V(x + s * 0.16f, b, z), 0.025f, 6));
                for (float y = a + 0.15f; y < b; y += 0.27f) c.Barra(Mat.Acero, V(x - 0.16f, y, z), V(x + 0.16f, y, z), 0.018f, 6);
            }
            if (equipo == "cisterna")
            {
                Pasarelas();
                float r = 0.95f, yc = yp + r + 0.02f;
                c.Revolucion(chapa, V(0, yc, zm), Eje.Z, 18, P(0.01f, -L * 0.5f), P(r * 0.75f, -L * 0.5f + 0.08f), P(r, -L * 0.5f + 0.3f), P(r, L * 0.5f - 0.3f), P(r * 0.75f, L * 0.5f - 0.08f), P(0.01f, L * 0.5f));
                c.Repetir(4, i => c.Cilindro(Mat.MetalOscuro, V(0, yc, z0 + 0.45f + i * (L - 0.9f) / 3f), r + 0.025f, 0.09f, Eje.Z, 18));
                c.Repetir(3, i => { float z = z0 + 0.8f + i * (L - 1.6f) / 2f; c.Cilindro(Mat.Acero, V(0, yc + r + 0.04f, z), 0.24f, 0.14f, Eje.Y, 12); });
                c.Caja(Mat.MetalOscuro, V(0.35f, yc + r - 0.02f, zm), V(0.3f, 0.06f, L - 0.8f), 0.015f);
                Escalerilla(0, z0 - 0.04f, yp - 0.3f, yc + r);
                c.Cable(Mat.Negro, 0.07f, 8, V(1.0f, yp + 0.1f, z0 + 0.3f), V(1.15f, yp + 0.15f, zm - 0.3f), V(1.0f, yp + 0.1f, zm + 0.6f));
            }
            else if (equipo == "esferas")
            {
                Pasarelas();
                int n = 3; float r = Mathf.Min(1.05f, L / (n * 2f));
                c.Repetir(n, i =>
                {
                    float z = z0 + L * (i + 0.5f) / n;
                    c.Esfera(chapa, V(0, yp + r + 0.2f, z), r, 16, 8);
                    c.Cilindro(Mat.Rojo, V(0, yp + r + 0.2f, z), r + 0.02f, 0.1f, Eje.Y, 16);
                    c.Cilindro(Mat.Acero, V(0, yp + r * 2f + 0.23f, z), 0.16f, 0.14f, Eje.Y, 10);
                    c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.MetalOscuro, V(s * 0.6f, yp - 0.1f, z + t * r * 0.55f), V(s * r * 0.65f, yp + r * 0.75f, z + t * r * 0.45f), 0.06f)));
                });
                c.Barra(Mat.Acero, V(0, yp + r * 2f + 0.28f, z0 + L / 6f), V(0, yp + r * 2f + 0.28f, z1 - L / 6f), 0.05f);
            }
            else if (equipo == "grua")
            {
                c.Caja(chapa, V(0, yp, zm), V(2.45f, 0.2f, L), 0.05f);
                float zt = z0 + 0.95f;
                c.Cilindro(Mat.MetalOscuro, V(0, yp + 0.2f, zt), 0.7f, 0.2f, Eje.Y, 18);
                c.Caja(chapa, V(0, yp + 0.62f, zt - 0.15f), V(1.6f, 0.65f, 1.3f), 0.14f);
                c.Caja(Mat.MetalOscuro, V(0, yp + 0.62f, zt - 0.95f), V(1.7f, 0.7f, 0.45f), 0.1f);
                c.Caja(chapa, V(-0.55f, yp + 1.3f, zt + 0.15f), V(0.7f, 0.8f, 0.9f), 0.12f);
                c.Caja(Mat.Vidrio, V(-0.55f, yp + 1.4f, zt + 0.62f), V(0.56f, 0.45f, 0.04f), 0.01f);
                var a = V(0.2f, yp + 1.05f, zt - 0.4f); var b = V(0.2f, yT + 1.0f, zF - 0.3f); var d = (b - a).normalized;
                var mid = Vector3.Lerp(a, b, 0.55f);
                c.Barra(Mat.Amarillo, a, mid, 0.2f, 6);
                c.Barra(Mat.Amarillo, mid - d * 0.1f, b, 0.14f, 6);
                c.Barra(Mat.Acero, V(0.2f, yp + 0.6f, zt + 0.35f), Vector3.Lerp(a, b, 0.35f), 0.08f);
                c.Cilindro(Mat.MetalOscuro, b, 0.14f, 0.34f, Eje.X, 10);
                c.Barra(Mat.Negro, b + V(0, 0, 0.12f), b + V(0, -1.0f, 0.12f), 0.02f, 6);
                c.Caja(Mat.Amarillo, b + V(0, -1.1f, 0.12f), V(0.18f, 0.24f, 0.18f), 0.05f);
                c.Anillo(Mat.Acero, b + V(0, -1.34f, 0.12f), 0.12f, 0.07f, Eje.X, 12, 6);
                // estabilizadores
                c.Simetrico(s => c.Simetrico(t =>
                {
                    float z = zm + t * (L * 0.5f - 0.2f);
                    c.Caja(Mat.MetalOscuro, V(s * 1.25f, yp - 0.15f, z), V(0.7f, 0.18f, 0.2f), 0.03f);
                    c.Barra(Mat.Acero, V(s * 1.55f, yp - 0.1f, z), V(s * 1.55f, 0.1f, z), 0.08f);
                    c.Cilindro(Mat.Amarillo, V(s * 1.55f, 0.06f, z), 0.24f, 0.1f, Eje.Y, 12);
                }));
            }
            else if (equipo == "auxilio")
            {
                c.Caja(chapa, V(0, yp, zm), V(2.45f, 0.22f, L), 0.05f);
                c.Simetrico(s =>
                {
                    c.Caja(chapa, V(s * 0.95f, yp + 0.42f, zm + 0.3f), V(0.52f, 0.65f, L - 0.7f), 0.08f);
                    c.Repetir(3, i => c.Caja(Mat.MetalOscuro, V(s * 1.215f, yp + 0.42f, z0 + 0.95f + i * (L - 1.2f) / 3f), V(0.02f, 0.48f, (L - 1.4f) / 3f), 0.006f));
                    var pie = V(s * 0.6f, yp + 0.1f, zm);
                    var punta = V(s * 0.16f, yp + 2.0f, z0 - 0.45f);
                    c.Barra(Mat.Amarillo, pie, punta, 0.11f, 8);
                    c.Barra(Mat.Acero, V(s * 0.6f, yp + 0.1f, z0 + 0.25f), Vector3.Lerp(pie, punta, 0.65f), 0.065f);
                    c.Barra(Mat.Amarillo, V(s * 0.45f, yp, z0), V(s * 0.45f, 0.45f, z0 - 0.75f), 0.09f);
                });
                c.Barra(Mat.MetalOscuro, V(-0.25f, yp + 2.0f, z0 - 0.45f), V(0.25f, yp + 2.0f, z0 - 0.45f), 0.11f);
                c.Cilindro(Mat.Acero, V(0, yp + 0.4f, zm + 0.45f), 0.24f, 0.8f, Eje.X, 14);
                c.Cable(Mat.Negro, 0.025f, 6, V(0, yp + 0.6f, zm + 0.4f), V(0, yp + 2.1f, z0 - 0.45f), V(0, yp + 0.5f, z0 - 0.55f));
                c.Anillo(Mat.Rojo, V(0, yp + 0.34f, z0 - 0.55f), 0.16f, 0.08f, Eje.X, 12, 6);
                c.Barra(Mat.MetalOscuro, V(-1.0f, 0.45f, z0 - 0.75f), V(1.0f, 0.45f, z0 - 0.75f), 0.09f);
            }
            else if (equipo == "volcador")
            {
                c.Simetrico(s => c.Barra(Mat.Acero, V(s * 0.3f, yp - 0.1f, zm + 0.5f), V(s * 0.3f, yp + 0.55f, zm + 0.2f), 0.09f));
                var giro = Quaternion.Euler(-17f, 0, 0); var eje = V(0, yp + 0.08f, z0 + 0.3f);
                Vector3 Q(float x, float y, float z) => eje + giro * V(x, y, z - z0 - 0.3f);
                var ang = V(-17, 0, 0);
                c.Caja(chapa, Q(0, 0.06f, zm), V(2.3f, 0.14f, L), 0.03f, ang);
                c.Simetrico(s =>
                {
                    c.Caja(chapa, Q(s * 1.17f, 0.55f, zm), V(0.12f, 1.0f, L), 0.03f, ang);
                    c.Caja(Mat.MetalOscuro, Q(s * 1.19f, 1.08f, zm), V(0.18f, 0.12f, L + 0.04f), 0.025f, ang);
                    c.Repetir(4, i => c.Caja(Mat.MetalOscuro, Q(s * 1.25f, 0.52f, z0 + 0.35f + i * (L - 0.7f) / 3f), V(0.06f, 0.95f, 0.14f), 0.015f, ang));
                });
                c.Caja(chapa, Q(0, 0.7f, z1 - 0.06f), V(2.4f, 1.35f, 0.12f), 0.03f, ang);
                c.Caja(chapa, Q(0, 1.4f, z1 + 0.2f), V(2.3f, 0.1f, 0.6f), 0.03f, ang);
                c.Repetir(9, i => c.Esfera(Mat.Arena, Q((i % 3 - 1) * 0.62f, 0.35f + c.Rango(0f, 0.2f), z0 + 0.6f + (i / 3) * (L - 1.3f) / 2f), c.Rango(0.45f, 0.6f), 8, 4));
                Escalerilla(0.9f, z0 - 0.02f, 0.5f, yp);
            }
            else if (equipo == "hormigonera")
            {
                Pasarelas();
                var eje = V(0, 0.32f, -1f).normalized; var centro = V(0, yp + 1.2f, zm);
                float h = L * 0.5f + 0.1f;
                var tambor = c.NuevoGrupo("Tambor", centro, Mov.Giro, eje, 0.2f);
                c.En(tambor, () =>
                {
                    c.Revolucion(chapa, centro, eje, 16, P(0.35f, -h), P(0.95f, -h * 0.5f), P(1.1f, -h * 0.1f), P(0.85f, h * 0.5f), P(0.45f, h * 0.92f), P(0.5f, h));
                    var u = Vector3.Cross(eje, Vector3.up).normalized; var w = Vector3.Cross(eje, u);
                    c.Repetir(18, i => { float g = i * 1.0f; float t = -h * 0.6f + i * h * 0.07f; float rr = 1.09f - Mathf.Abs(t + h * 0.1f) / h * 0.55f;
                        c.Esfera(Mat.Blanco, centro + eje * t + (u * Mathf.Cos(g * 0.7f) + w * Mathf.Sin(g * 0.7f)) * rr, 0.13f, 6, 3); });
                });
                c.Caja(Mat.MetalOscuro, V(0, yp + 0.45f, z1 - 0.3f), V(1.1f, 1.1f, 0.35f), 0.1f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.65f, yp - 0.1f, z0 + 0.6f), V(s * 0.8f, yp + 1.2f, z0 + 0.5f), 0.09f));
                var boca = centro + eje * h;
                c.Cono(Mat.MetalOscuro, boca + V(0, 0.42f, -0.05f), 0.18f, 0.45f, 0.45f, Eje.Y, 10);
                c.Barra(Mat.Acero, boca + V(0, -0.45f, 0), V(0, yp - 0.1f, z0 - 0.7f), 0.16f, 6);
                c.Barra(Mat.MetalOscuro, V(0, yp - 0.1f, z0 + 0.2f), boca + V(0, -0.45f, 0), 0.07f);
                c.Cilindro(Mat.Blanco, V(-0.85f, yp + 0.45f, z0 + 0.4f), 0.3f, 0.75f, Eje.Y, 12);
            }
            else if (equipo == "escalera")
            {
                c.Caja(chapa, V(0, yp + 0.45f, zm), V(2.45f, 0.9f, L), 0.09f);
                c.Simetrico(s =>
                {
                    c.Repetir(3, i => c.Caja(Mat.Acero, V(s * 1.235f, yp + 0.45f, z0 + 0.6f + i * (L - 1.2f) / 2f), V(0.02f, 0.65f, (L - 0.6f) / 3f - 0.1f), 0.006f));
                    c.Caja(Mat.Blanco, V(s * 1.245f, yp + 0.82f, zm), V(0.02f, 0.1f, L - 0.1f));
                });
                float zg = z0 + 0.8f, yg = yp + 1.25f;
                c.Cilindro(Mat.MetalOscuro, V(0, yp + 1.0f, zg), 0.6f, 0.22f, Eje.Y, 16);
                c.Caja(Mat.MetalOscuro, V(0, yg, zg), V(0.75f, 0.45f, 0.65f), 0.08f);
                var a = V(0, yg + 0.25f, zg - 0.3f); var b = V(0, yT + 0.9f, zF + 0.3f);
                c.Simetrico(s => { c.Barra(Mat.Acero, a + V(s * 0.42f, 0, 0), b + V(s * 0.3f, 0, 0), 0.06f, 6); c.Barra(Mat.Acero, a + V(s * 0.42f, 0.38f, 0), b + V(s * 0.3f, 0.3f, 0), 0.035f, 6);
                    c.Repetir(9, i => { var p = Vector3.Lerp(a, b, i / 8f); float x = Mathf.Lerp(0.42f, 0.3f, i / 8f); c.Barra(Mat.Acero, p + V(s * x, 0, 0), p + V(s * x, Mathf.Lerp(0.38f, 0.3f, i / 8f), 0), 0.025f, 6); }); });
                c.Repetir(16, i => { var p = Vector3.Lerp(a, b, (i + 0.5f) / 16f); float x = Mathf.Lerp(0.42f, 0.3f, (i + 0.5f) / 16f); c.Barra(Mat.Acero, p + V(-x, 0, 0), p + V(x, 0, 0), 0.028f, 6); });
                c.Cilindro(Mat.Rojo, V(0.8f, yp + 1.05f, zm + 0.4f), 0.3f, 0.3f, Eje.X, 14);
                c.Cable(Mat.Negro, 0.06f, 8, V(0.8f, yp + 1.0f, zm + 0.7f), V(1.3f, yp + 0.95f, zm + 0.9f), V(1.3f, yp + 0.3f, zm + 1.0f));
            }
            else if (equipo == "tolva")
            {
                Pasarelas();
                c.Repetir(2, i =>
                {
                    float z = z0 + L * (i * 2 + 1) / 4f, l = L * 0.5f - 0.06f;
                    c.Casco(chapa, 0, (z - l * 0.5f, 2.3f, yp + 1.35f, yp + 2.0f, 0.2f), (z + l * 0.5f, 2.3f, yp + 1.35f, yp + 2.0f, 0.12f));
                    c.Casco(chapa, 0, (z - 0.2f, 0.4f, yp + 0.1f, yp + 0.4f, 0f), (z + 0.2f, 0.4f, yp + 0.1f, yp + 0.4f, 0f));
                    c.Perfil(Mat.Metal, new[] { P(z - 0.22f, yp + 0.25f), P(z + 0.22f, yp + 0.25f), P(z + l * 0.5f, yp + 1.36f), P(z - l * 0.5f, yp + 1.36f) }, 2.0f, 0, 0.8f);
                    c.Cilindro(Mat.MetalOscuro, V(0, yp + 0.05f, z), 0.2f, 0.18f, Eje.Y, 10);
                    c.Caja(Mat.Acero, V(0, yp + 2.05f, z), V(1.2f, 0.1f, l * 0.6f), 0.03f);
                    c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.MetalOscuro, V(s * 1.08f, yp - 0.1f, z + t * l * 0.45f), V(s * 1.08f, yp + 1.45f, z + t * l * 0.45f), 0.06f)));
                });
                Escalerilla(0, z0 - 0.04f, yp - 0.2f, yp + 2.0f);
            }
            else // cesta elevadora
            {
                c.Caja(chapa, V(0, yp + 0.3f, zm), V(2.45f, 0.6f, L), 0.09f);
                c.Cilindro(Mat.MetalOscuro, V(0, yp + 0.75f, zm - 0.4f), 0.45f, 0.35f, Eje.Y, 14);
                var a = V(0, yp + 1.0f, zm - 0.4f); var codo = V(0, yp + 2.2f, z1 - 0.1f); var fin = V(0, yp + 3.7f, z0 + 0.1f);
                c.Barra(chapa, a, codo, 0.17f, 6); c.Barra(chapa, codo, fin, 0.13f, 6);
                c.Cilindro(Mat.MetalOscuro, codo, 0.22f, 0.45f, Eje.X, 10);
                c.Barra(Mat.Acero, V(0, yp + 0.8f, zm + 0.2f), Vector3.Lerp(a, codo, 0.6f), 0.07f);
                var k = fin + V(0, -0.05f, -0.45f);
                c.Caja(Mat.Amarillo, k, V(1.1f, 0.12f, 0.8f), 0.03f);
                c.Simetrico(s => c.Simetrico(t => c.Barra(Mat.Amarillo, k + V(s * 0.5f, 0, t * 0.36f), k + V(s * 0.5f, 0.85f, t * 0.36f), 0.035f, 6)));
                c.Simetrico(s => { c.Barra(Mat.Amarillo, k + V(s * 0.5f, 0.85f, -0.36f), k + V(s * 0.5f, 0.85f, 0.36f), 0.035f, 6); c.Barra(Mat.Amarillo, k + V(-0.5f, 0.85f, s * 0.36f), k + V(0.5f, 0.85f, s * 0.36f), 0.035f, 6); });
                c.Barra(chapa, fin, k, 0.09f);
                c.Simetrico(s => c.Simetrico(t => { float z = zm + t * (L * 0.5f - 0.15f); c.Barra(Mat.Acero, V(s * 1.15f, yp, z), V(s * 1.35f, 0.08f, z), 0.07f); c.Cilindro(Mat.MetalOscuro, V(s * 1.35f, 0.05f, z), 0.2f, 0.08f, Eje.Y, 10); }));
            }
            if (f.Si("baliza"))
            {
                c.Caja(Mat.MetalOscuro, V(0, yT + 0.05f, zCab + 0.55f), V(1.3f, 0.1f, 0.3f), 0.03f);
                c.Simetrico(s => c.Cilindro(Mat.LuzAmbar, V(s * 0.45f, yT + 0.18f, zCab + 0.55f), 0.13f, 0.18f, Eje.Y, 10));
            }
            c.Colision(V(0, 1.6f, zm), V(2.5f, 1.9f, L + 0.2f));
            c.Colision(V(0, 1.7f, (zCab + zF) * 0.5f), V(2.4f, 2.0f, zF - zCab));
        }
    }
}
