using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Blindados de casco cerrado. E: casco(cuna|mrap|anfibio|furgon|explorador), ejes(2|3|4), torre(ninguna|baja|grande|remota|abierta), armas,
    // jaula, faldones, pala, snorkel, humo, antenas, equipo(ninguno|radar|sanitario|fardos|ariete|morteros).
    [FamiliaMil("blindados_ruedas", "ruedas")]
    public sealed class Familia_BlindadosRuedas : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float z, float y) => new Vector2(z, y);
        const float R = 0.58f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var chapa = Mat.Acento;
            string casco = f.Texto("casco", "cuna"), torre = f.Texto("torre", "baja"), arma = f.Texto("armas", "ninguna"), equipo = f.Texto("equipo", "ninguno");
            int ejes = f.Entero("ejes", 3);
            float L = ejes == 2 ? 4.8f : ejes == 3 ? 6.2f : 7.6f, zF = L * 0.5f, zC = -zF;
            float yT, anchoT = 2.0f;   // altura y ancho del techo
            float zTorre = ejes == 4 ? 0.6f : 0f;
            // ruedas
            float[] zs = ejes == 2 ? new[] { zF - 1.05f, zC + 1.0f } : ejes == 3 ? new[] { zF - 1.05f, -0.45f, zC + 0.9f } : new[] { zF - 1.05f, zF - 2.45f, zC + 2.3f, zC + 0.9f };
            for (int e = 0; e < zs.Length; e++)
            {
                c.Barra(Mat.MetalOscuro, V(-1.1f, R, zs[e]), V(1.1f, R, zs[e]), 0.11f);
                c.Simetrico(s => Rueda(c, "Rueda_" + e + (s < 0 ? "I" : "D"), V(s * 1.22f, R, zs[e])));
            }
            c.Caja(Mat.MetalOscuro, V(0, R + 0.08f, 0), V(1.55f, 0.45f, L - 1.0f), 0.12f);

            float yB = 0.72f;
            if (casco == "cuna")
            {
                yT = 2.05f;
                c.Casco(chapa, 0, (zC, 2.0f, yB + 0.1f, yT - 0.08f, 0.18f), (zC + 0.4f, 2.15f, yB, yT, 0.22f), (zF - 1.8f, 2.15f, yB, yT, 0.22f), (zF - 0.6f, 2.1f, yB, 1.55f, 0.25f), (zF + 0.15f, 1.5f, 1.0f, 1.2f, 0.25f));
                c.Simetrico(s => c.Caja(Mat.Vidrio, V(s * 0.4f, 1.83f, zF - 1.37f), V(0.5f, 0.07f, 0.2f), 0.02f, V(22.5f, 0, 0)));
            }
            else if (casco == "mrap")
            {
                yT = 2.55f;
                float zCap = zF - 1.55f;
                c.Casco(chapa, 0, (zC, 2.25f, 0.95f, yT, 0.14f), (zCap - 0.5f, 2.25f, 0.95f, yT, 0.14f), (zCap, 2.2f, 0.95f, 1.75f, 0.14f));
                c.Casco(chapa, 0, (zCap - 0.05f, 1.55f, 1.0f, 1.75f, 0.18f), (zF, 1.4f, 1.05f, 1.55f, 0.22f));
                c.Casco(Mat.MetalOscuro, 0, (zC + 0.3f, 1.7f, 0.55f, 1.05f, 0.42f), (zCap, 1.7f, 0.55f, 1.05f, 0.42f));
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, V(s * 0.48f, 2.14f, zCap - 0.22f), V(0.78f, 0.52f, 0.06f), 0.015f, V(-32, 0, 0));
                    c.Repetir(ejes, i => c.Caja(Mat.Vidrio, V(s * 1.125f, 2.03f, zCap - 1.0f - i * 0.9f), V(0.04f, 0.4f, 0.55f), 0.012f));
                    c.Caja(Mat.MetalOscuro, V(s * 1.12f, 0.75f, zCap - 1.0f), V(0.3f, 0.1f, 0.8f), 0.03f);
                });
                c.Repetir(5, i => c.Caja(Mat.Negro, V(0, 1.15f + i * 0.09f, zF + 0.01f), V(0.8f, 0.045f, 0.04f), 0.01f));
                zTorre -= 0.4f;
            }
            else if (casco == "anfibio")
            {
                yT = 1.9f; anchoT = 2.2f;
                c.Casco(chapa, 0, (zC, 2.15f, 0.8f, yT - 0.05f, 0.14f), (zC + 0.3f, 2.35f, 0.74f, yT, 0.18f), (zF - 1.4f, 2.35f, 0.74f, yT, 0.18f), (zF - 0.1f, 2.0f, 0.95f, 1.5f, 0.22f), (zF + 0.55f, 1.0f, 1.3f, 1.42f, 0.2f));
                c.Caja(Mat.MetalOscuro, V(0, 1.63f, zF - 0.55f), V(1.8f, 0.05f, 0.9f), 0.015f, V(18, 0, 0));
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, V(s * 0.45f, yT - 0.01f, zF - 1.55f), V(0.45f, 0.07f, 0.16f), 0.02f);
                    c.Tubo(Mat.MetalOscuro, V(s * 0.55f, 1.1f, zC - 0.12f), 0.3f, 0.22f, 0.3f, Eje.Z, 14);
                    var h = c.NuevoGrupo(s < 0 ? "HeliceI" : "HeliceD", V(s * 0.55f, 1.1f, zC - 0.14f), Mov.Giro, Vector3.forward, 6f);
                    c.En(h, () => { c.Caja(Mat.Laton, V(s * 0.55f, 1.1f, zC - 0.28f), V(0.54f, 0.09f, 0.03f), 0.01f); c.Caja(Mat.Laton, V(s * 0.55f, 1.1f, zC - 0.28f), V(0.09f, 0.54f, 0.03f), 0.01f); });
                });
            }
            else if (casco == "furgon")
            {
                yT = 2.7f; anchoT = 2.25f;
                c.Casco(chapa, 0, (zC, 2.35f, yB + 0.2f, yT, 0.08f), (zF - 0.75f, 2.35f, yB + 0.2f, yT, 0.08f), (zF - 0.35f, 2.3f, yB + 0.2f, 1.95f, 0.1f), (zF + 0.05f, 2.15f, yB + 0.25f, 1.5f, 0.12f));
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, V(s * 0.5f, 2.3f, zF - 0.54f), V(0.82f, 0.38f, 0.06f), 0.015f, V(-28, 0, 0));
                    c.Caja(Mat.Vidrio, V(s * 1.18f, 2.2f, zF - 1.35f), V(0.04f, 0.36f, 0.6f), 0.012f);
                    c.Caja(Mat.MetalOscuro, V(s * 1.18f, 1.7f, zF - 1.35f), V(0.04f, 0.06f, 0.25f));
                    c.Repetir(ejes, i => c.Caja(Mat.MetalOscuro, V(s * 1.185f, 2.05f, zF - 2.55f - i * 0.95f), V(0.04f, 0.16f, 0.4f), 0.012f));
                });
                c.Caja(Mat.MetalOscuro, V(0, 1.2f, zF + 0.06f), V(1.4f, 0.3f, 0.05f), 0.015f);
            }
            else // explorador: bajo y facetado
            {
                yT = 1.75f; anchoT = 1.5f;
                c.Casco(chapa, 0, (zC, 1.6f, 0.95f, 1.5f, 0.3f), (zC + 1.1f, 2.15f, 0.7f, yT, 0.35f), (0.4f, 2.15f, 0.7f, yT, 0.35f), (zF - 0.8f, 2.0f, 0.75f, 1.35f, 0.32f), (zF + 0.45f, 0.7f, 1.0f, 1.12f, 0.3f));
                c.Simetrico(s => c.Caja(Mat.Vidrio, V(s * 0.3f, 1.59f, 0.8f), V(0.38f, 0.06f, 0.26f), 0.02f, V(18, 0, 0)));
            }
            // frente y cola comunes
            float zn = casco == "anfibio" ? zF + 0.1f : casco == "explorador" ? zF + 0.05f : casco == "cuna" ? zF - 0.05f : zF;
            c.Simetrico(s =>
            {
                c.Cilindro(Mat.MetalOscuro, V(s * 0.62f, 1.3f, zn), 0.13f, 0.16f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, V(s * 0.62f, 1.3f, zn + 0.09f), 0.09f, 0.03f, Eje.Z, 10);
                c.Caja(Mat.LuzRoja, V(s * 0.75f, 1.35f, zC - 0.02f), V(0.2f, 0.1f, 0.05f), 0.015f);
                // guardabarros
                foreach (var z in zs)
                    c.Perfil(Mat.MetalOscuro, new[] { P(z - R - 0.14f, R + 0.3f), P(z - R * 0.6f, R * 2f + 0.14f), P(z + R * 0.6f, R * 2f + 0.14f), P(z + R + 0.14f, R + 0.3f), P(z + R + 0.04f, R + 0.3f), P(z + R * 0.5f, R * 2f + 0.05f), P(z - R * 0.5f, R * 2f + 0.05f), P(z - R - 0.04f, R + 0.3f) }, 0.46f, s * 1.24f);
            });
            c.Caja(Mat.MetalOscuro, V(0, 1.2f, zC - 0.03f), V(0.9f, casco == "explorador" ? 0.4f : 0.75f, 0.07f), 0.02f);
            c.Barra(Mat.Acero, V(0.3f, 1.15f, zC - 0.09f), V(0.3f, 1.35f, zC - 0.09f), 0.03f, 6);
            c.Cilindro(Mat.MetalOscuro, V(-0.5f * anchoT, yT - 0.25f, zC + 0.8f), 0.14f, 0.8f, Eje.Z, 10);

            // torre y armamento
            float yg = yT;
            if (torre == "baja" || torre == "grande")
            {
                bool g = torre == "grande";
                float h = g ? 0.62f : 0.42f;
                c.Cilindro(Mat.MetalOscuro, V(0, yT + 0.05f, zTorre), g ? 0.85f : 0.66f, 0.12f, Eje.Y, 16);
                var (piv, cano) = c.Torreta(V(0, yT + 0.1f, zTorre), V(0, yT + 0.1f + h * 0.55f, zTorre + (g ? 0.9f : 0.55f)), arma == "metralleta");
                float yc = yT + 0.1f + h * 0.55f, z0 = zTorre + (g ? 0.9f : 0.55f);
                c.En(piv, () =>
                {
                    if (g)
                    {
                        c.Casco(chapa, 0, (zTorre - 1.15f, 1.2f, yc - 0.18f, yT + 0.1f + h, 0.2f), (zTorre - 0.3f, 1.65f, yT + 0.1f, yT + 0.1f + h, 0.22f), (zTorre + 0.4f, 1.55f, yT + 0.1f, yT + 0.1f + h, 0.22f), (z0 + 0.15f, 0.8f, yT + 0.2f, yc + 0.18f, 0.2f));
                        c.Cilindro(Mat.MetalOscuro, V(-0.35f, yT + h + 0.18f, zTorre - 0.3f), 0.27f, 0.18f, Eje.Y, 12);
                        c.Caja(Mat.Vidrio, V(0.4f, yT + h + 0.2f, zTorre), V(0.25f, 0.22f, 0.25f), 0.05f);
                    }
                    else
                    {
                        c.Revolucion(chapa, V(0, yT + 0.1f, zTorre), Eje.Y, 10, P(0.68f, 0f), P(0.6f, h * 0.7f), P(0.34f, h));
                        c.Caja(chapa, V(0, yc, zTorre + 0.5f), V(0.4f, 0.28f, 0.3f), 0.07f);
                        c.Cilindro(Mat.MetalOscuro, V(0, yT + 0.1f + h, zTorre - 0.1f), 0.22f, 0.09f, Eje.Y, 10);
                    }
                });
                if (arma != "ninguna")
                {
                    float largo = arma == "metralleta" ? 1.1f : g ? 2.5f : 1.7f;
                    float r = arma == "metralleta" ? 0.05f : g ? 0.115f : 0.075f;
                    c.En(cano, () =>
                    {
                        c.Tubo(Mat.MetalOscuro, V(0, yc, z0 + largo * 0.5f), r, r * 0.6f, largo, Eje.Z, 10);
                        c.Cilindro(Mat.Negro, V(0, yc, z0 + largo), r * 1.45f, 0.2f, Eje.Z, 10);
                        if (g) c.Cilindro(Mat.MetalOscuro, V(0, yc, z0 + largo * 0.55f), r * 1.35f, 0.35f, Eje.Z, 10);
                    });
                    c.Boca(V(0, yc, z0 + largo + 0.12f));
                }
                if (arma == "ambas")
                {
                    var p = V(0.36f, yT + 0.1f + h + 0.3f, zTorre - 0.15f);
                    var mount = c.NuevoGrupo("MetralletaMount", p);
                    var piv2 = c.NuevoGrupo("MetralletaPivot", p, padre: mount);
                    var cano2 = c.NuevoGrupo("MetralletaBarrel", p + V(0, 0.05f, 0.2f), Mov.Retroceso, Vector3.back, 0.08f, piv2);
                    c.En(piv2, () => { c.Barra(Mat.MetalOscuro, V(p.x, yT + 0.1f + h * 0.7f, p.z), p, 0.05f); c.Caja(Mat.MetalOscuro, p + V(0, 0.05f, 0), V(0.13f, 0.16f, 0.4f), 0.03f); c.Caja(Mat.Oliva, p + V(0.14f, 0.02f, 0), V(0.13f, 0.17f, 0.22f), 0.025f); });
                    c.En(cano2, () => c.Tubo(Mat.MetalOscuro, p + V(0, 0.07f, 0.6f), 0.04f, 0.02f, 0.8f, Eje.Z, 10));
                }
                yg = yT + h;
            }
            else if (torre == "remota" || torre == "abierta")
            {
                bool ab = torre == "abierta";
                float y = yT + (ab ? 0.55f : 0.5f);
                if (ab)
                {
                    c.Tubo(Mat.MetalOscuro, V(0, yT + 0.07f, zTorre), 0.62f, 0.5f, 0.16f, Eje.Y, 14);
                    c.Barra(Mat.MetalOscuro, V(0, yT, zTorre + 0.4f), V(0, y, zTorre + 0.4f), 0.07f);
                }
                else { c.Cilindro(Mat.MetalOscuro, V(0, yT + 0.08f, zTorre), 0.38f, 0.16f, Eje.Y, 12); c.Barra(Mat.MetalOscuro, V(0, yT, zTorre), V(0, y, zTorre), 0.14f); }
                float zg = ab ? zTorre + 0.4f : zTorre;
                var (piv, cano) = c.Torreta(V(0, y, zg), V(0, y + 0.12f, zg + 0.3f), arma != "canon");
                c.En(piv, () =>
                {
                    c.Caja(Mat.MetalOscuro, V(0, y + 0.12f, zg), V(0.2f, 0.24f, 0.6f), 0.045f);
                    c.Caja(Mat.Oliva, V(-0.25f, y + 0.1f, zg), V(0.24f, 0.28f, 0.35f), 0.04f);
                    if (ab) c.Simetrico(s => { c.Caja(chapa, V(s * 0.42f, y + 0.1f, zg + 0.15f), V(0.55f, 0.6f, 0.06f), 0.015f, V(0, s * 20, 0)); c.Caja(chapa, V(s * 0.68f, y + 0.02f, zg - 0.3f), V(0.06f, 0.45f, 0.65f), 0.015f); });
                    else { c.Caja(chapa, V(0.27f, y + 0.18f, zg), V(0.28f, 0.34f, 0.4f), 0.07f); c.Cilindro(Mat.Vidrio, V(0.27f, y + 0.2f, zg + 0.21f), 0.1f, 0.04f, Eje.Z, 10); }
                });
                if (arma != "ninguna")
                {
                    c.En(cano, () => { c.Tubo(Mat.MetalOscuro, V(0, y + 0.14f, zg + 0.9f), 0.055f, 0.03f, 1.25f, Eje.Z, 10); c.Cilindro(Mat.Negro, V(0, y + 0.14f, zg + 1.52f), 0.085f, 0.16f, Eje.Z, 10); });
                    c.Boca(V(0, y + 0.14f, zg + 1.62f));
                }
                yg = y + 0.3f;
            }
            else
            {
                c.Simetrico(s => { c.Cilindro(Mat.MetalOscuro, V(s * 0.45f, yT + 0.04f, zTorre + 0.3f), 0.32f, 0.09f, Eje.Y, 14); c.Caja(Mat.Acero, V(s * 0.45f, yT + 0.11f, zTorre + 0.3f), V(0.2f, 0.05f, 0.08f), 0.012f); });
                c.Caja(chapa, V(0, yT + 0.08f, zTorre - 1.0f), V(1.1f, 0.18f, 1.0f), 0.06f);
            }

            // accesorios
            float zMed = zC + 1.2f;
            if (f.Si("jaula"))
                c.Simetrico(s =>
                {
                    float x = s * 1.56f, a = zC + 0.2f, b = zF - 1.6f;
                    c.Repetir(4, i => c.Caja(Mat.MetalOscuro, V(x, 1.4f + i * 0.2f, (a + b) * 0.5f), V(0.04f, 0.045f, b - a)));
                    c.Repetir(6, i => { float z = a + i * (b - a) / 5f; c.Caja(Mat.MetalOscuro, V(x, 1.7f, z), V(0.06f, 0.76f, 0.06f), 0.01f); c.Barra(Mat.MetalOscuro, V(x, 1.6f, z), V(s * 0.9f, 1.5f, z), 0.025f, 6); });
                });
            if (f.Si("faldones"))
                c.Simetrico(s =>
                {
                    c.Repetir(ejes + 1, i => c.Caja(chapa, V(s * 1.5f, 1.22f, zC + (i + 0.5f) * (L - 0.5f) / (ejes + 1)), V(0.07f, 0.72f, (L - 0.5f) / (ejes + 1) - 0.06f), 0.025f));
                    c.Caja(Mat.MetalOscuro, V(s * 1.28f, 1.52f, -0.25f), V(0.45f, 0.08f, L - 0.6f), 0.02f);
                });
            if (f.Si("pala"))
            {
                float z = zF + 0.55f;
                c.Perfil(Mat.MetalOscuro, new[] { P(z, 0.3f), P(z + 0.18f, 0.3f), P(z + 0.02f, 0.65f), P(z + 0.15f, 1.05f), P(z + 0.03f, 1.05f), P(z - 0.14f, 0.65f) }, 2.9f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.6f, 0.95f, zF - 0.5f), V(s * 0.8f, 0.6f, z - 0.05f), 0.09f));
            }
            if (f.Si("snorkel"))
            {
                float x = anchoT * 0.5f + 0.06f, z = zF - 1.9f;
                c.Cable(Mat.Negro, 0.11f, 8, V(x - 0.15f, 1.5f, z + 0.3f), V(x + 0.02f, 1.7f, z), V(x - 0.05f, yT + 0.65f, z));
                c.Caja(Mat.Negro, V(x - 0.05f, yT + 0.72f, z + 0.08f), V(0.3f, 0.24f, 0.36f), 0.07f);
            }
            if (f.Si("humo"))
                c.Simetrico(s => c.Repetir(4, i => c.Barra(Mat.MetalOscuro, V(s * (0.5f + i * 0.13f), yT - 0.02f, zTorre + 1.0f), V(s * (0.58f + i * 0.17f), yT + 0.3f, zTorre + 1.18f), 0.065f, 8)));
            if (f.Si("antenas"))
                c.Simetrico(s => { c.Cilindro(Mat.MetalOscuro, V(s * anchoT * 0.38f, yT + 0.06f, zC + 0.5f), 0.1f, 0.16f, Eje.Y, 8); c.Barra(Mat.Metal, V(s * anchoT * 0.38f, yT, zC + 0.5f), V(s * anchoT * 0.45f, yT + 1.7f, zC + 0.1f), 0.022f, 6); });

            if (equipo == "radar")
            {
                var p = V(0, yT + 1.55f, zMed);
                c.Barra(Mat.MetalOscuro, V(0, yT - 0.05f, zMed), p, 0.11f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.6f, yT - 0.05f, zMed - 0.4f), V(0, yT + 0.9f, zMed), 0.05f));
                var g = c.NuevoGrupo("Radar", p, Mov.Giro, Vector3.up, 0.4f);
                c.En(g, () => { c.Revolucion(Mat.Blanco, p, V(0, 0.25f, 1f).normalized, 16, P(0.05f, -0.15f), P(0.55f, -0.02f), P(0.85f, 0.18f)); c.Barra(Mat.Acero, p, p + V(0, 0.15f, 0.55f), 0.035f); c.Caja(Mat.LuzRoja, p + V(0, 0.16f, 0.58f), V(0.12f, 0.12f, 0.1f), 0.03f); });
            }
            else if (equipo == "sanitario")
            {
                c.Simetrico(s =>
                {
                    float x = s * 1.195f, z = zMed + 0.3f;
                    c.Caja(Mat.Blanco, V(x, 1.75f, z), V(0.03f, 0.9f, 0.9f), 0.008f);
                    c.Caja(Mat.Rojo, V(x + s * 0.02f, 1.75f, z), V(0.02f, 0.7f, 0.22f)); c.Caja(Mat.Rojo, V(x + s * 0.02f, 1.75f, z), V(0.02f, 0.22f, 0.7f));
                });
                c.Caja(Mat.Blanco, V(0, yT + 0.03f, zMed), V(1.4f, 0.05f, 1.4f), 0.012f);
                c.Caja(Mat.Rojo, V(0, yT + 0.065f, zMed), V(1.1f, 0.03f, 0.34f)); c.Caja(Mat.Rojo, V(0, yT + 0.065f, zMed), V(0.34f, 0.03f, 1.1f));
                c.Simetrico(s => c.Cilindro(Mat.LuzRoja, V(s * 0.6f, yT + 0.1f, zF - 1.1f), 0.12f, 0.2f, Eje.Y, 10));
            }
            else if (equipo == "fardos")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.9f, yT + 0.18f, zC + 0.15f), V(s * 0.9f, yT + 0.18f, zC + 2.0f), 0.035f));
                c.Simetrico(s => c.Repetir(3, i => c.Barra(Mat.MetalOscuro, V(s * 0.9f, yT - 0.15f, zC + 0.25f + i * 0.85f), V(s * 0.9f, yT + 0.18f, zC + 0.25f + i * 0.85f), 0.03f, 6)));
                c.Cilindro(Mat.Tela, V(0, yT + 0.3f, zC + 0.45f), 0.3f, 1.9f, Eje.X, 12);
                c.Caja(Mat.Madera, V(-0.45f, yT + 0.28f, zC + 1.15f), V(0.7f, 0.5f, 0.6f), 0.04f);
                c.Caja(Mat.Oliva, V(0.45f, yT + 0.22f, zC + 1.3f), V(0.75f, 0.38f, 0.9f), 0.1f);
                c.Cilindro(Mat.Goma, V(0, 1.55f, zC - 0.2f), R * 0.9f, 0.3f, Eje.Z, 14);
            }
            else if (equipo == "ariete")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.7f, 1.0f, zF - 0.4f), V(s * 0.95f, 1.0f, zF + 0.65f), 0.1f));
                c.Caja(Mat.Amarillo, V(0, 1.0f, zF + 0.7f), V(2.4f, 0.4f, 0.22f), 0.07f);
                c.Repetir(5, i => c.Cono(Mat.MetalOscuro, V(-0.9f + i * 0.45f, 1.0f, zF + 0.98f), 0.14f, 0.01f, 0.36f, Eje.Z, 8));
            }
            else if (equipo == "morteros")
            {
                c.Caja(Mat.MetalOscuro, V(0, yT + 0.1f, zMed), V(1.5f, 0.2f, 1.2f), 0.05f);
                var d = V(0, 0.8f, 0.6f);
                c.Repetir(6, i =>
                {
                    var a = V(-0.45f + (i % 3) * 0.45f, yT + 0.15f, zMed - 0.3f + (i / 3) * 0.45f);
                    c.Barra(Mat.Oliva, a, a + d * 1.0f, 0.17f, 10);
                    c.Barra(Mat.Negro, a + d * 0.99f, a + d * 1.03f, 0.12f, 10);
                });
            }
            c.Asiento(V(-0.5f, 1.5f, zF - 1.7f)); c.Asiento(V(0.5f, 1.5f, zF - 1.7f)); c.Asiento(V(-0.5f, 1.5f, zC + 1.2f)); c.Asiento(V(0.5f, 1.5f, zC + 1.2f));
            c.Colision(V(0, (yT + 0.6f) * 0.5f, 0), V(2.8f, yT - 0.6f, L + 0.2f));
            if (torre != "ninguna") c.Colision(V(0, yT + 0.35f, zTorre), V(1.5f, 0.7f, 1.6f));
        }

        static void Rueda(ConstructorDePieza c, string n, Vector3 p)
        {
            c.Rueda(n, p, R, 0.44f, Mat.Goma, Mat.Metal, 12);
            c.En(c.Plano.Buscar(n), () =>
            {
                c.Repetir(10, i => { float a = i * 36f, g = a * Mathf.Deg2Rad; c.Caja(Mat.Goma, p + V(0, Mathf.Cos(g) * R, Mathf.Sin(g) * R), V(0.42f, 0.07f, 0.13f), 0f, V(a, 0, 0)); });
                float s = Mathf.Sign(p.x);
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f; c.Cilindro(Mat.MetalOscuro, p + V(s * 0.165f, Mathf.Cos(g) * R * 0.38f, Mathf.Sin(g) * R * 0.38f), 0.035f, 0.05f, Eje.X, 6); });
            });
        }
    }
}
