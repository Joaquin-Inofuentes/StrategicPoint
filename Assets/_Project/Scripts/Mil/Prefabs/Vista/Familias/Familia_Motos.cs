using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Motos. E: tipo(cross|chopper|carenada|scooter|militar|turismo), sidecar(ninguno|torpedo|caja),
    // equipaje(ninguno|alforjas|baul|rejilla|cajon_reparto), parabrisas, escape(alto|bajo|doble), armas, antena.
    [FamiliaMil("motos", "ruedas")]
    public sealed class Familia_Motos : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float z, float y) => new Vector2(z, y);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "militar"), sidecar = f.Texto("sidecar", "ninguno"), equipaje = f.Texto("equipaje", "ninguno");
            string escape = f.Texto("escape", "bajo"), arma = f.Texto("armas", "ninguna");
            var chapa = Mat.Acento;
            bool scooter = tipo == "scooter", cross = tipo == "cross", chopper = tipo == "chopper", pista = tipo == "carenada";
            float rt = scooter ? 0.24f : 0.34f, rd = scooter ? 0.24f : chopper ? 0.38f : 0.34f;
            float wt = chopper ? 0.22f : pista ? 0.19f : 0.13f, wd = chopper ? 0.1f : 0.12f;
            float zt = chopper ? -0.78f : scooter ? -0.6f : -0.7f, zd = chopper ? 1.12f : scooter ? 0.66f : 0.74f;
            float yAsiento = chopper ? 0.66f : cross ? 0.95f : scooter ? 0.72f : 0.8f;
            float yDir = chopper ? 0.98f : cross ? 1.08f : 0.98f, zDir = chopper ? 0.5f : scooter ? 0.48f : 0.42f;

            Rueda(c, "RuedaDel", V(0, rd, zd), rd, wd, cross);
            Rueda(c, "RuedaTras", V(0, rt, zt), rt, wt, cross);

            // horquilla, manillar, basculante
            var dir = V(0, yDir, zDir);
            c.Simetrico(s =>
            {
                c.Barra(Mat.Acero, V(s * (wd * 0.5f + 0.05f), rd, zd), dir + V(s * 0.09f, 0, 0), 0.035f);
                c.Barra(Mat.MetalOscuro, V(s * (wt * 0.5f + 0.04f), rt, zt), V(s * 0.09f, rt + 0.12f, -0.12f), 0.04f);
                c.Barra(Mat.Rojo, V(s * (wt * 0.5f + 0.05f), rt + 0.03f, zt + 0.04f), V(s * 0.12f, yAsiento - 0.08f, zt + 0.28f), 0.035f);
            });
            c.Barra(Mat.MetalOscuro, dir + V(-0.13f, 0, 0), dir + V(0.13f, 0, 0), 0.045f);
            float yMan = chopper ? yDir + 0.3f : pista ? yDir - 0.02f : yDir + 0.14f, zMan = zDir - (chopper ? 0.2f : 0.08f);
            c.Simetrico(s =>
            {
                c.Cable(Mat.Metal, 0.022f, 8, dir + V(s * 0.06f, 0, 0), V(s * 0.14f, yMan, zMan), V(s * 0.38f, yMan, zMan - 0.06f));
                c.Barra(Mat.Goma, V(s * 0.27f, yMan, zMan - 0.038f), V(s * 0.41f, yMan, zMan - 0.066f), 0.033f);
                c.Cable(Mat.Metal, 0.01f, 6, V(s * 0.24f, yMan, zMan - 0.03f), V(s * 0.3f, yMan + 0.14f, zMan - 0.02f));
                c.Caja(Mat.MetalOscuro, V(s * 0.31f, yMan + 0.15f, zMan - 0.02f), V(0.09f, 0.06f, 0.03f), 0.012f);
            });
            // guardabarros
            float alza = cross ? 0.14f : 0.04f;
            Aleta(c, chapa, zd, rd + (cross ? alza : 0), rd, cross ? 0.16f : wd + 0.05f, 55f, 135f);
            Aleta(c, chapa, zt, rt, rt, wt + 0.06f, 30f, cross || pista ? 100f : 140f);

            // motor y cuadro
            float ym = scooter ? 0.34f : 0.4f;
            if (!scooter)
            {
                c.Caja(Mat.MetalOscuro, V(0, ym, 0.02f), V(0.26f, 0.24f, 0.46f), 0.07f);
                c.Simetrico(s => c.Cilindro(Mat.Acero, V(s * 0.14f, ym - 0.02f, -0.04f), 0.11f, 0.05f, Eje.X, 12));
                bool enV = chopper || tipo == "militar";   // dos cilindros en V, o uno solo inclinado
                c.Repetir(enV ? 2 : 1, i =>
                {
                    float z = !enV ? 0.08f : i == 0 ? -0.1f : 0.14f;
                    float giro = !enV ? 18f : i == 0 ? -28f : 28f;
                    var q = Quaternion.Euler(giro, 0, 0);
                    var b = V(0, ym + 0.08f, z);
                    c.Repetir(4, k => c.Caja(Mat.Metal, b + q * V(0, 0.05f + k * 0.05f, 0), V(0.2f, 0.028f, 0.17f), 0.008f, V(giro, 0, 0)));
                    c.Barra(Mat.MetalOscuro, b, b + q * V(0, 0.24f, 0), 0.06f);
                });
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MetalOscuro, V(s * 0.08f, yDir - 0.08f, zDir), V(s * 0.09f, ym - 0.1f, 0.26f), 0.028f);
                    c.Barra(Mat.MetalOscuro, V(s * 0.09f, ym - 0.1f, 0.26f), V(s * 0.09f, rt + 0.1f, -0.18f), 0.028f);
                    c.Barra(Mat.MetalOscuro, V(s * 0.09f, rt + 0.1f, -0.18f), V(s * 0.08f, yAsiento - 0.08f, zt + 0.1f), 0.028f);
                    c.Barra(Mat.MetalOscuro, V(s * 0.08f, yDir - 0.08f, zDir), V(s * 0.08f, yAsiento - 0.08f, -0.1f), 0.028f);
                });
                c.Barra(Mat.Metal, V(-0.24f, ym - 0.12f, 0.2f), V(0.24f, ym - 0.12f, 0.2f), 0.025f);
            }

            // carroceria segun tipo
            if (tipo == "militar" || tipo == "turismo")
            {
                c.Casco(chapa, 0, (-0.06f, 0.24f, yAsiento - 0.08f, yAsiento + 0.08f, 0.3f), (0.18f, 0.34f, yAsiento - 0.08f, yAsiento + 0.18f, 0.3f), (0.42f, 0.22f, yAsiento - 0.02f, yAsiento + 0.14f, 0.3f));
                c.Caja(Mat.Cuero, V(0, yAsiento + 0.01f, -0.3f), V(0.24f, 0.1f, 0.54f), 0.04f);
                c.Cilindro(Mat.Laton, V(0, yAsiento + 0.19f, 0.2f), 0.045f, 0.04f, Eje.Y, 10);
                if (tipo == "turismo") c.Casco(chapa, 0, (0.28f, 0.34f, 0.5f, yAsiento + 0.1f, 0.3f), (0.55f, 0.46f, 0.55f, yDir + 0.02f, 0.3f), (0.68f, 0.3f, 0.75f, yDir - 0.04f, 0.3f));
            }
            else if (cross)
            {
                c.Perfil(chapa, new[] { P(-0.02f, 0.68f), P(0.3f, 0.66f), P(0.52f, 0.86f), P(0.36f, 1.04f), P(0.06f, yAsiento) }, 0.26f, 0, 0.82f);
                c.Perfil(Mat.Cuero, new[] { P(-0.62f, yAsiento - 0.03f), P(0.1f, yAsiento - 0.03f), P(0.06f, yAsiento + 0.05f), P(-0.62f, yAsiento + 0.05f) }, 0.19f, 0, 0.85f);
                c.Perfil(chapa, new[] { P(-0.98f, yAsiento + 0.08f), P(-0.62f, yAsiento + 0.02f), P(-0.15f, 0.72f), P(-0.6f, 0.7f) }, 0.22f, 0, 0.85f);
                c.Perfil(Mat.Blanco, new[] { P(zDir + 0.05f, yDir - 0.16f), P(zDir + 0.19f, yDir - 0.14f), P(zDir + 0.14f, yDir + 0.12f), P(zDir + 0.02f, yDir + 0.12f) }, 0.22f, 0, 0.8f);
            }
            else if (chopper)
            {
                c.Revolucion(chapa, V(0, 0.82f, 0.16f), V(0, 0.18f, 1f), 12, P(0.02f, -0.34f), P(0.12f, -0.16f), P(0.17f, 0.08f), P(0.13f, 0.26f), P(0.03f, 0.34f));
                c.Perfil(Mat.Cuero, new[] { P(-0.54f, 0.72f), P(-0.4f, 0.6f), P(-0.08f, 0.62f), P(-0.08f, 0.7f), P(-0.34f, 0.67f), P(-0.46f, 0.8f) }, 0.28f, 0, 0.85f);
                c.Cable(Mat.Acero, 0.022f, 8, V(-0.11f, 0.64f, -0.5f), V(-0.09f, 1.3f, -0.68f), V(0.09f, 1.3f, -0.68f), V(0.11f, 0.64f, -0.5f));
                c.Cilindro(Mat.Acero, V(0, yDir - 0.1f, zDir + 0.14f), 0.11f, 0.13f, Eje.Z, 12);
                c.Cilindro(Mat.LuzAmbar, V(0, yDir - 0.1f, zDir + 0.215f), 0.085f, 0.02f, Eje.Z, 12);
            }
            else if (pista)
            {
                c.Casco(chapa, 0, (-0.14f, 0.24f, 0.72f, 0.88f, 0.3f), (0.14f, 0.36f, 0.5f, 1.04f, 0.3f), (0.42f, 0.46f, 0.3f, 1.08f, 0.28f), (0.72f, 0.38f, 0.45f, 1.0f, 0.3f), (0.98f, 0.14f, 0.7f, 0.86f, 0.3f));
                c.Casco(chapa, 0, (-0.98f, 0.1f, 0.94f, 1.03f, 0.3f), (-0.6f, 0.24f, 0.76f, 0.98f, 0.3f), (-0.32f, 0.24f, 0.72f, 0.82f, 0.3f));
                c.Caja(Mat.Cuero, V(0, 0.84f, -0.28f), V(0.2f, 0.07f, 0.34f), 0.025f);
                c.Cuna(Mat.Vidrio, V(0, 1.1f, 0.62f), V(0.3f, 0.2f, 0.34f));
                c.Simetrico(s => { c.Caja(Mat.LuzAmbar, V(s * 0.06f, 0.82f, 0.985f), V(0.06f, 0.05f, 0.03f), 0.01f); c.Caja(Mat.Blanco, V(s * 0.228f, 0.66f, 0.42f), V(0.012f, 0.1f, 0.36f), 0, V(-20, 0, 0)); });
            }
            else // scooter
            {
                c.Caja(Mat.MetalOscuro, V(0, 0.28f, 0.06f), V(0.36f, 0.07f, 0.6f), 0.025f);
                c.Casco(chapa, 0, (-0.84f, 0.24f, 0.46f, 0.66f, 0.35f), (-0.62f, 0.44f, 0.36f, 0.74f, 0.35f), (-0.2f, 0.4f, 0.24f, 0.7f, 0.25f), (-0.12f, 0.3f, 0.24f, 0.4f, 0.2f));
                c.Perfil(chapa, new[] { P(0.3f, 0.25f), P(0.45f, 0.25f), P(0.6f, 0.72f), P(0.52f, 0.96f), P(0.42f, 0.9f), P(0.46f, 0.7f) }, 0.44f, 0, 0.88f);
                c.Caja(chapa, dir + V(0, 0.07f, 0.02f), V(0.26f, 0.16f, 0.18f), 0.06f);
                c.Cilindro(Mat.LuzAmbar, dir + V(0, 0.07f, 0.12f), 0.065f, 0.03f, Eje.Z, 12);
                c.Caja(Mat.Cuero, V(0, 0.78f, -0.42f), V(0.26f, 0.1f, 0.62f), 0.045f);
            }
            if (!chopper && !scooter && !pista)
            {
                var far = V(0, yDir - 0.04f, zDir + 0.16f);
                if (!cross && tipo != "turismo") { c.Cilindro(chapa, far, 0.11f, 0.13f, Eje.Z, 12); c.Cilindro(Mat.LuzAmbar, far + V(0, 0, 0.075f), 0.085f, 0.02f, Eje.Z, 12); }
                else c.Caja(Mat.LuzAmbar, far + V(0, 0, 0.04f), V(0.13f, 0.1f, 0.03f), 0.012f);
            }
            float yCola = scooter ? 0.6f : cross ? yAsiento + 0.02f : pista ? 0.95f : yAsiento - 0.06f;
            c.Caja(Mat.LuzRoja, V(0, yCola, scooter ? -0.855f : pista ? -0.99f : zt - rt * 0.75f), V(0.09f, 0.06f, 0.05f), 0.012f);

            // escape
            float yEsc = escape == "alto" ? 0.74f : 0.3f;
            void Escape(float s)
            {
                c.Cable(Mat.Acero, 0.035f, 8, V(s * 0.08f, ym + 0.1f, 0.2f), V(s * 0.19f, ym - 0.1f, 0.26f), V(s * 0.2f, ym - 0.1f, -0.12f), V(s * (wt * 0.5f + 0.1f), yEsc, -0.4f));
                c.Barra(chopper ? Mat.Acero : Mat.Metal, V(s * (wt * 0.5f + 0.1f), yEsc, -0.4f), V(s * (wt * 0.5f + 0.11f), yEsc + 0.05f, zt - 0.3f), 0.065f, 10);
                c.Cilindro(Mat.Negro, V(s * (wt * 0.5f + 0.11f), yEsc + 0.05f, zt - 0.31f), 0.04f, 0.04f, Eje.Z, 8);
            }
            Escape(1f); if (escape == "doble") Escape(-1f);

            if (f.Si("parabrisas"))
            {
                c.Caja(Mat.Vidrio, V(0, yDir + 0.28f, zDir + 0.14f), V(0.44f, 0.46f, 0.025f), 0.01f, V(-20, 0, 0));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, dir + V(s * 0.1f, 0, 0), V(s * 0.19f, yDir + 0.3f, zDir + 0.13f), 0.018f, 6));
            }
            if (equipaje == "alforjas")
                c.Simetrico(s =>
                {
                    float x = s * (wt * 0.5f + 0.2f);
                    c.Caja(Mat.Cuero, V(x, 0.58f, zt + 0.02f), V(0.19f, 0.3f, 0.46f), 0.07f);
                    c.Caja(Mat.MaderaOscura, V(x, 0.72f, zt + 0.02f), V(0.21f, 0.07f, 0.48f), 0.025f);
                    c.Barra(Mat.MetalOscuro, V(s * 0.06f, 0.73f, zt + 0.1f), V(x, 0.73f, zt + 0.1f), 0.022f);
                });
            else if (equipaje == "baul")
            {
                float y = yAsiento + 0.21f, z = zt - 0.14f;
                c.Caja(chapa, V(0, y, z), V(0.42f, 0.3f, 0.36f), 0.1f);
                c.Caja(Mat.MetalOscuro, V(0, y, z), V(0.44f, 0.03f, 0.38f), 0.008f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.09f, rt + 0.2f, zt + 0.1f), V(s * 0.12f, y - 0.14f, z), 0.025f));
            }
            else if (equipaje == "rejilla")
            {
                float y = yAsiento - 0.01f;
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * 0.13f, y, -0.55f), V(s * 0.13f, y, zt - 0.34f), 0.018f); c.Barra(Mat.MetalOscuro, V(s * 0.1f, rt + 0.1f, zt + 0.15f), V(s * 0.13f, y, zt - 0.2f), 0.018f); });
                c.Repetir(4, i => c.Barra(Mat.MetalOscuro, V(-0.13f, y, -0.56f - i * 0.16f), V(0.13f, y, -0.56f - i * 0.16f), 0.014f, 6));
                c.Caja(Mat.Oliva, V(0, y + 0.13f, zt - 0.05f), V(0.3f, 0.22f, 0.22f), 0.04f);
                c.Cilindro(Mat.Tela, V(0, y + 0.29f, zt - 0.05f), 0.09f, 0.46f, Eje.X, 10);
            }
            else if (equipaje == "cajon_reparto")
            {
                float y = yAsiento + 0.34f, z = zt - 0.12f;
                c.Caja(Mat.Blanco, V(0, y, z), V(0.56f, 0.55f, 0.5f), 0.04f);
                c.Caja(Mat.Rojo, V(0, y + 0.29f, z), V(0.6f, 0.05f, 0.54f), 0.015f);
                c.Simetrico(s => c.Caja(Mat.Amarillo, V(s * 0.285f, y - 0.05f, z), V(0.012f, 0.14f, 0.46f)));
                c.Barra(Mat.MetalOscuro, V(0, rt + 0.3f, zt + 0.1f), V(0, y - 0.25f, z), 0.04f);
            }
            if (f.Si("antena"))
            {
                c.Barra(Mat.Metal, V(-0.15f, yAsiento - 0.1f, zt - 0.05f), V(-0.2f, yAsiento + 1.2f, zt - 0.3f), 0.012f, 6);
                c.Caja(Mat.Oliva, V(-0.16f, yAsiento - 0.02f, zt - 0.08f), V(0.12f, 0.2f, 0.2f), 0.03f);
            }
            c.Asiento(V(0, yAsiento + 0.08f, -0.28f));

            float xs = 0.82f;
            if (sidecar != "ninguno")
            {
                float rs = rt * 0.95f, xr = xs + 0.42f;
                Rueda(c, "RuedaSide", V(xr, rs, -0.45f), rs, 0.13f, cross);
                c.Barra(Mat.MetalOscuro, V(0.05f, 0.32f, 0.2f), V(xs, 0.34f, 0.2f), 0.035f);
                c.Barra(Mat.MetalOscuro, V(0.05f, rt, -0.45f), V(xr, rs, -0.45f), 0.035f);
                c.Barra(Mat.MetalOscuro, V(0.08f, yAsiento - 0.1f, -0.15f), V(xs - 0.2f, 0.5f, -0.2f), 0.028f);
                Aleta(c, chapa, -0.45f, rs, rs, 0.2f, 35f, 145f, xr);
                if (sidecar == "torpedo")
                {
                    c.Casco(chapa, xs, (-0.72f, 0.28f, 0.42f, 0.66f, 0.35f), (-0.4f, 0.56f, 0.24f, 0.72f, 0.3f), (-0.1f, 0.58f, 0.22f, 0.66f, 0.3f));
                    c.Casco(chapa, xs, (0.3f, 0.56f, 0.24f, 0.7f, 0.3f), (0.7f, 0.4f, 0.32f, 0.62f, 0.35f), (0.95f, 0.1f, 0.42f, 0.5f, 0.3f));
                    c.Casco(chapa, xs, (-0.1f, 0.58f, 0.22f, 0.42f, 0.3f), (0.3f, 0.56f, 0.24f, 0.42f, 0.3f));
                    c.Simetrico(s => c.Caja(chapa, V(xs + s * 0.24f, 0.52f, 0.1f), V(0.08f, 0.24f, 0.44f), 0.025f));
                    c.Caja(Mat.Cuero, V(xs, 0.6f, -0.13f), V(0.4f, 0.34f, 0.08f), 0.03f, V(-10, 0, 0));
                }
                else
                {
                    c.Caja(Mat.MetalOscuro, V(xs, 0.34f, -0.08f), V(0.6f, 0.08f, 1.2f), 0.025f);
                    c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.Madera, V(xs + s * 0.29f, 0.43f + i * 0.11f, -0.08f), V(0.045f, 0.09f, 1.18f), 0.012f)));
                    c.Repetir(2, k => c.Repetir(3, i => c.Caja(Mat.Madera, V(xs, 0.43f + i * 0.11f, -0.66f + k * 1.16f), V(0.58f, 0.09f, 0.045f), 0.012f)));
                    c.Caja(Mat.Oliva, V(xs, 0.55f, -0.35f), V(0.42f, 0.34f, 0.4f), 0.05f);
                    c.Cilindro(Mat.Tela, V(xs, 0.52f, 0.2f), 0.15f, 0.44f, Eje.X, 10);
                }
                c.Asiento(V(xs, 0.55f, 0));
            }
            if (arma == "metralleta")
            {
                bool enSide = sidecar != "ninguno";
                float x = enSide ? xs : 0f, y = enSide ? 0.98f : yMan + 0.02f, z = enSide ? 0.45f : zDir + 0.12f;
                c.Barra(Mat.MetalOscuro, V(x, enSide ? 0.66f : yDir - 0.1f, enSide ? z : zDir), V(x, y, z), 0.035f);
                var (piv, cano) = c.Torreta(V(x, y, z), V(x, y + 0.07f, z + 0.15f), true);
                c.En(piv, () =>
                {
                    c.Caja(Mat.MetalOscuro, V(x, y + 0.07f, z), V(0.11f, 0.13f, 0.36f), 0.025f);
                    c.Caja(Mat.Oliva, V(x - 0.11f, y + 0.04f, z), V(0.1f, 0.14f, 0.18f), 0.02f);
                    if (enSide) c.Simetrico(s => c.Caja(Mat.Oliva, V(x + s * 0.15f, y + 0.08f, z + 0.14f), V(0.2f, 0.3f, 0.025f), 0.008f));
                });
                c.En(cano, () => { c.Tubo(Mat.MetalOscuro, V(x, y + 0.08f, z + 0.5f), 0.035f, 0.018f, 0.66f, Eje.Z, 10); c.Cilindro(Mat.Negro, V(x, y + 0.08f, z + 0.84f), 0.05f, 0.1f, Eje.Z, 10); });
                c.Boca(V(x, y + 0.08f, z + 0.9f));
            }
            float ancho = sidecar != "ninguno" ? 1.6f : 0.7f;
            c.Colision(V(sidecar != "ninguno" ? 0.55f : 0, 0.6f, (zt + zd) * 0.5f), V(ancho, 0.9f, zd - zt + rd * 2f));
        }

        static void Aleta(ConstructorDePieza c, Mat m, float z, float y, float r, float ancho, float a0, float a1, float x = 0)
        {
            var p = new Vector2[10];
            for (int i = 0; i < 5; i++)
            {
                float a = (a0 + (a1 - a0) * i / 4f) * Mathf.Deg2Rad;
                p[i] = P(z + Mathf.Cos(a) * (r + 0.03f), y + Mathf.Sin(a) * (r + 0.03f));
                p[9 - i] = P(z + Mathf.Cos(a) * (r + 0.075f), y + Mathf.Sin(a) * (r + 0.075f));
            }
            c.Perfil(m, p, ancho, x);
        }

        // Rueda de rayos propia (se ve a traves), con tacos opcionales.
        static void Rueda(ConstructorDePieza c, string n, Vector3 p, float r, float w, bool tacos)
        {
            var g = c.NuevoGrupo(n, p, Mov.Rueda, Vector3.right);
            c.En(g, () =>
            {
                // aro por segmentos biselados: cubierta y llanta abiertas para que se vean los rayos
                float grueso = r * 0.23f;
                c.Repetir(18, i =>
                {
                    float a = i * 20f, q = a * Mathf.Deg2Rad;
                    var radial = new Vector3(0, Mathf.Cos(q), Mathf.Sin(q));
                    c.Caja(Mat.Goma, p + radial * (r - grueso * 0.5f), new Vector3(w, grueso, r * 0.375f), Mathf.Min(w, grueso) * 0.3f, new Vector3(a, 0, 0));
                    c.Caja(Mat.Acero, p + radial * (r - grueso - 0.015f), new Vector3(w * 0.5f, 0.035f, (r - grueso) * 0.37f), 0f, new Vector3(a, 0, 0));
                });
                c.Cilindro(Mat.Metal, p, r * 0.24f, w * 0.8f, Eje.X, 10);
                c.Cilindro(Mat.Acero, p, r * 0.07f, w + 0.15f, Eje.X, 8);
                c.Repetir(8, i => { float a = i * Mathf.PI / 4f; c.Barra(Mat.Acero, p, p + new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)) * (r - grueso), 0.014f, 6); });
                if (tacos) c.Repetir(14, i => { float a = i * 360f / 14f, q = a * Mathf.Deg2Rad; c.Caja(Mat.Goma, p + new Vector3(0, Mathf.Cos(q) * r, Mathf.Sin(q) * r), new Vector3(w * 1.05f, 0.05f, 0.06f), 0, new Vector3(a, 0, 0)); });
            });
        }
    }
}
