using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cuatriciclos y trimotos. E: rodado(cuatro|trike_cola|trike_frente), cuerpo(deportivo|utilitario|anfibio), trasera(nada|rejilla|cajon|tanque|banco|cisterna),
    // techo(ninguno|arco|toldo), frente(nada|defensa|pala|parabrisas|cabrestante), remolque, armas.
    [FamiliaMil("cuatriciclos", "ruedas")]
    public sealed class Familia_Cuatriciclos : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float z, float y) => new Vector2(z, y);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string rodado = f.Texto("rodado", "cuatro"), cuerpo = f.Texto("cuerpo", "utilitario"), trasera = f.Texto("trasera", "rejilla");
            string techo = f.Texto("techo", "ninguno"), frente = f.Texto("frente", "defensa"), arma = f.Texto("armas", "ninguna");
            var chapa = Mat.Acento;
            float r = f.Num("rueda", 0.34f), w = cuerpo == "deportivo" ? 0.24f : 0.3f, x = f.Num("ancho", 1.25f) * 0.5f;
            float zd = 0.72f, zt = -0.68f;
            float yb = r + 0.06f;

            void Par(string n, float z, float rr)
            {
                c.Simetrico(s =>
                {
                    Rueda(c, n + (s < 0 ? "I" : "D"), V(s * x, rr, z), rr, w);
                    c.Barra(Mat.MetalOscuro, V(s * 0.16f, yb - 0.06f, z - 0.14f), V(s * (x - w * 0.4f), rr, z), 0.035f);
                    c.Barra(Mat.MetalOscuro, V(s * 0.16f, yb - 0.06f, z + 0.14f), V(s * (x - w * 0.4f), rr, z), 0.035f);
                    c.Barra(Mat.Amarillo, V(s * (x - w * 0.65f), rr, z), V(s * 0.2f, yb + 0.3f, z), 0.04f, 8);
                });
            }
            void Sola(string n, float z, float rr)
            {
                Rueda(c, n, V(0, rr, z), rr, w);
                c.Simetrico(s => c.Barra(Mat.Acero, V(s * (w * 0.5f + 0.05f), rr, z), V(s * 0.11f, yb + 0.36f, z + (z > 0 ? -0.2f : 0.3f)), 0.042f));
                c.Barra(Mat.MetalOscuro, V(-w * 0.5f - 0.07f, rr, z), V(w * 0.5f + 0.07f, rr, z), 0.035f);
            }
            void Aleta(float z, float cx, float ancho)
            {
                c.Perfil(chapa, new[] { P(z - r - 0.1f, r * 1.55f), P(z - r * 0.6f, r * 2.12f), P(z + r * 0.6f, r * 2.12f), P(z + r + 0.1f, r * 1.55f), P(z + r, r * 1.5f), P(z + r * 0.5f, r * 2.02f), P(z - r * 0.5f, r * 2.02f), P(z - r, r * 1.5f) }, ancho, cx);
            }
            if (rodado == "trike_frente") { Sola("RuedaDel", 0.82f, r); Aleta(0.82f, 0, w + 0.08f); }
            else { Par("RuedaD", zd, r); c.Simetrico(s => Aleta(zd, s * (x - 0.03f), w + 0.1f)); }
            if (rodado == "trike_cola") { Sola("RuedaTras", -0.78f, r * 1.12f); Aleta(-0.76f, 0, w + 0.1f); }
            else { Par("RuedaT", zt, r * 1.05f); c.Simetrico(s => Aleta(zt, s * (x - 0.03f), w + 0.1f)); }

            // chasis y motor
            c.Caja(Mat.MetalOscuro, V(0, yb - 0.02f, 0), V(0.34f, 0.14f, 1.45f), 0.04f);
            c.Caja(Mat.Metal, V(0, yb + 0.12f, 0.02f), V(0.4f, 0.26f, 0.44f), 0.08f);
            c.Repetir(4, i => c.Caja(Mat.Acero, V(0, yb + 0.06f + i * 0.055f, 0.03f), V(0.46f, 0.025f, 0.3f), 0.008f));
            c.Simetrico(s => c.Caja(Mat.Negro, V(s * 0.36f, yb - 0.04f, 0.02f), V(0.32f, 0.05f, 0.56f), 0.015f));
            c.Cable(Mat.Acero, 0.045f, 8, V(0.18f, yb + 0.08f, 0.1f), V(0.27f, yb + 0.02f, -0.25f), V(0.29f, yb + 0.26f, -0.95f));
            float yA = yb + 0.5f;
            if (cuerpo == "deportivo")
            {
                c.Casco(chapa, 0, (0.12f, 0.34f, yb + 0.22f, yA + 0.12f, 0.3f), (0.5f, 0.5f, yb + 0.14f, yA + 0.06f, 0.3f), (1.08f, 0.14f, yb + 0.12f, yb + 0.24f, 0.3f));
                c.Perfil(Mat.Cuero, new[] { P(-0.6f, yA - 0.04f), P(0.14f, yA - 0.08f), P(0.14f, yA + 0.02f), P(-0.3f, yA), P(-0.6f, yA + 0.08f) }, 0.28f, 0, 0.85f);
                c.Perfil(chapa, new[] { P(-1.08f, yA + 0.14f), P(-0.56f, yA + 0.08f), P(-0.2f, yb + 0.25f), P(-0.65f, yb + 0.3f) }, 0.36f, 0, 0.8f);
            }
            else if (cuerpo == "utilitario")
            {
                c.Casco(chapa, 0, (0.16f, 0.46f, yb + 0.22f, yA + 0.1f, 0.25f), (0.6f, 0.64f, yb + 0.2f, yA + 0.04f, 0.25f), (1.0f, 0.5f, yb + 0.15f, yb + 0.4f, 0.2f));
                c.Caja(Mat.Cuero, V(0, yA - 0.02f, -0.22f), V(0.34f, 0.13f, 0.72f), 0.055f);
                c.Casco(chapa, 0, (-0.98f, 0.5f, yb + 0.25f, yA - 0.04f, 0.2f), (-0.45f, 0.56f, yb + 0.2f, yA - 0.08f, 0.2f));
            }
            else // anfibio: casco de bote
            {
                c.Casco(chapa, 0, (-1.12f, 0.7f, yb + 0.04f, yA - 0.02f, 0.2f), (0.55f, 0.76f, yb - 0.02f, yA - 0.02f, 0.25f), (1.05f, 0.62f, yb + 0.12f, yA + 0.02f, 0.25f), (1.36f, 0.3f, yb + 0.3f, yA - 0.02f, 0.3f));
                c.Caja(Mat.Negro, V(0, yA - 0.01f, -0.25f), V(0.5f, 0.05f, 0.95f), 0.015f);
                c.Caja(Mat.Cuero, V(0, yA + 0.08f, -0.22f), V(0.32f, 0.14f, 0.68f), 0.055f);
                c.Casco(chapa, 0, (0.14f, 0.44f, yA - 0.05f, yA + 0.14f, 0.3f), (0.65f, 0.34f, yA - 0.05f, yA + 0.04f, 0.3f));
                c.Cilindro(Mat.Acero, V(0, yb + 0.16f, -1.16f), 0.12f, 0.14f, Eje.Z, 10);
            }
            c.Asiento(V(0, yA + 0.1f, -0.2f));
            // manillar, faros, luces
            var col = V(0, yA + 0.28f, 0.24f);
            c.Barra(Mat.MetalOscuro, V(0, yb + 0.3f, 0.45f), col, 0.045f);
            c.Barra(Mat.Metal, col + V(-0.36f, 0.02f, -0.06f), col + V(0.36f, 0.02f, -0.06f), 0.024f);
            c.Barra(Mat.Metal, col, col + V(0, 0.02f, -0.06f), 0.03f);
            c.Simetrico(s =>
            {
                c.Barra(Mat.Goma, col + V(s * 0.25f, 0.02f, -0.06f), col + V(s * 0.4f, 0.02f, -0.06f), 0.036f);
                c.Caja(Mat.LuzRoja, V(s * 0.17f, yA - 0.1f, cuerpo == "anfibio" ? -1.13f : -0.98f), V(0.09f, 0.07f, 0.04f), 0.012f);
            });
            c.Caja(Mat.MetalOscuro, col + V(0, 0.04f, 0.02f), V(0.2f, 0.12f, 0.1f), 0.035f);
            float zFaro = cuerpo == "utilitario" ? 1.0f : cuerpo == "deportivo" ? 0.95f : 1.22f;
            c.Simetrico(s => c.Caja(Mat.LuzAmbar, V(s * 0.09f, cuerpo == "anfibio" ? yA - 0.08f : yb + 0.33f, zFaro), V(0.11f, 0.08f, 0.07f), 0.02f));

            float zr = -0.82f, yr = Mathf.Max(yA + 0.04f, r * 2.12f + 0.08f);
            void Parrilla(float z, float an, float la)
            {
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * an, yr, z - la), V(s * an, yr, z + la), 0.025f); c.Barra(Mat.MetalOscuro, V(s * 0.18f, yb + 0.2f, z), V(s * an, yr, z), 0.028f); });
                c.Repetir(4, i => c.Barra(Mat.MetalOscuro, V(-an, yr, z - la + i * la * 0.66f), V(an, yr, z - la + i * la * 0.66f), 0.02f, 6));
            }
            if (trasera == "rejilla") Parrilla(zr, 0.36f, 0.3f);
            else if (trasera == "cajon")
            {
                Parrilla(zr, 0.36f, 0.3f);
                c.Caja(Mat.Madera, V(0, yr + 0.22f, zr - 0.04f), V(0.74f, 0.38f, 0.56f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.24f, yr + 0.23f, zr - 0.04f), V(0.05f, 0.4f, 0.58f), 0.01f));
                c.Caja(Mat.Tela, V(0, yr + 0.46f, zr - 0.04f), V(0.6f, 0.12f, 0.45f), 0.05f);
            }
            else if (trasera == "tanque")
            {
                Parrilla(zr, 0.36f, 0.3f);
                c.Simetrico(s => c.Repetir(2, i =>
                {
                    var q = V(s * 0.19f, yr + 0.24f, zr - 0.16f + i * 0.28f);
                    c.Caja(Mat.Rojo, q, V(0.3f, 0.44f, 0.2f), 0.06f);
                    c.Cilindro(Mat.Negro, q + V(0, 0.25f, 0), 0.045f, 0.07f, Eje.Y, 8);
                }));
            }
            else if (trasera == "banco")
            {
                c.Caja(Mat.Cuero, V(0, yr + 0.08f, -0.76f), V(0.42f, 0.14f, 0.44f), 0.05f);
                c.Caja(Mat.Cuero, V(0, yr + 0.45f, -1.02f), V(0.42f, 0.46f, 0.1f), 0.04f, V(-10, 0, 0));
                c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.03f, 8, V(s * 0.2f, yb + 0.25f, -0.7f), V(s * 0.27f, yr + 0.02f, -0.95f), V(s * 0.27f, yr + 0.34f, -0.95f), V(s * 0.27f, yr + 0.34f, -0.6f)));
                c.Asiento(V(0, yr + 0.18f, -0.76f));
            }
            else if (trasera == "cisterna")
            {
                Parrilla(zr, 0.36f, 0.3f);
                c.Revolucion(Mat.Blanco, V(0, yr + 0.29f, zr - 0.06f), Eje.Z, 14, P(0.12f, -0.42f), P(0.27f, -0.33f), P(0.27f, 0.33f), P(0.12f, 0.42f));
                c.Simetrico(s => c.Anillo(Mat.Rojo, V(0, yr + 0.29f, zr - 0.06f + s * 0.18f), 0.28f, 0.04f, Eje.Z, 14, 6));
                c.Cilindro(Mat.MetalOscuro, V(0, yr + 0.59f, zr - 0.06f), 0.08f, 0.08f, Eje.Y, 10);
                c.Cable(Mat.Negro, 0.035f, 8, V(0.1f, yr + 0.29f, zr - 0.47f), V(0.36f, yr + 0.15f, zr - 0.45f), V(0.4f, yr + 0.3f, zr - 0.1f));
            }
            if (f.Si("remolque"))
            {
                float z = -1.95f, rr = 0.24f;
                c.Simetrico(s => Rueda(c, "RuedaRem" + (s < 0 ? "I" : "D"), V(s * 0.55f, rr, z), rr, 0.18f));
                c.Barra(Mat.MetalOscuro, V(-0.55f, rr, z), V(0.55f, rr, z), 0.04f);
                c.Barra(Mat.MetalOscuro, V(0, yb, -0.7f), V(0, yb - 0.02f, z + 0.5f), 0.045f);
                c.Caja(Mat.MetalOscuro, V(0, yb - 0.02f, z), V(0.8f, 0.07f, 1.0f), 0.02f);
                c.Simetrico(s => c.Caja(chapa, V(s * 0.4f, yb + 0.17f, z), V(0.06f, 0.36f, 1.0f), 0.018f));
                c.Simetrico(s => c.Caja(chapa, V(0, yb + 0.17f, z + s * 0.5f), V(0.86f, 0.36f, 0.06f), 0.018f));
                c.Cilindro(Mat.Tela, V(0, yb + 0.22f, z), 0.2f, 0.72f, Eje.X, 10);
            }
            if (techo == "arco")
            {
                float y = yA + 0.95f;
                c.Cable(Mat.MetalOscuro, 0.05f, 8, V(-0.3f, yb + 0.2f, -0.52f), V(-0.34f, y, -0.6f), V(0.34f, y, -0.6f), V(0.3f, yb + 0.2f, -0.52f));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.34f, y, -0.6f), V(s * 0.22f, yr, -1.0f), 0.035f));
                c.Repetir(3, i => c.Cilindro(Mat.LuzAmbar, V(-0.2f + i * 0.2f, y + 0.08f, -0.58f), 0.065f, 0.08f, Eje.Z, 10));
            }
            else if (techo == "toldo")
            {
                float y = yA + 1.15f;
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MetalOscuro, V(s * 0.3f, yb + 0.3f, 0.5f), V(s * 0.38f, y, 0.3f), 0.03f);
                    c.Barra(Mat.MetalOscuro, V(s * 0.3f, yb + 0.3f, -0.65f), V(s * 0.38f, y, -0.7f), 0.03f);
                });
                c.Casco(Mat.Tela, 0, (-0.86f, 0.82f, y - 0.03f, y + 0.07f, 0.35f), (-0.2f, 0.9f, y - 0.01f, y + 0.13f, 0.35f), (0.48f, 0.82f, y - 0.03f, y + 0.07f, 0.35f));
            }
            float zf = rodado == "trike_frente" ? 1.2f : cuerpo == "anfibio" ? 1.36f : 1.1f;
            if (frente == "defensa")
            {
                c.Cable(Mat.MetalOscuro, 0.04f, 8, V(-0.34f, yb, 0.85f), V(-0.3f, yb + 0.34f, zf + 0.06f), V(0.3f, yb + 0.34f, zf + 0.06f), V(0.34f, yb, 0.85f));
                c.Barra(Mat.MetalOscuro, V(-0.31f, yb + 0.17f, zf - 0.03f), V(0.31f, yb + 0.17f, zf - 0.03f), 0.03f);
            }
            else if (frente == "pala")
            {
                c.Perfil(Mat.Amarillo, new[] { P(zf + 0.4f, 0.04f), P(zf + 0.48f, 0.04f), P(zf + 0.34f, 0.24f), P(zf + 0.42f, 0.46f), P(zf + 0.34f, 0.46f), P(zf + 0.26f, 0.24f) }, x * 2.4f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.17f, yb, 0.6f), V(s * 0.4f, 0.24f, zf + 0.32f), 0.045f));
            }
            else if (frente == "parabrisas")
            {
                c.Caja(Mat.Vidrio, V(0, yA + 0.56f, 0.5f), V(0.6f, 0.4f, 0.025f), 0.01f, V(-24, 0, 0));
                c.Simetrico(s => c.Barra(chapa, V(s * 0.22f, yA, 0.55f), V(s * 0.31f, yA + 0.56f, 0.5f), 0.028f));
            }
            else if (frente == "cabrestante")
            {
                float y = r * 2.12f + 0.06f;
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, V(s * 0.18f, yb, 0.9f), V(s * 0.3f, y, 1.12f), 0.03f); c.Cilindro(Mat.MetalOscuro, V(s * 0.19f, y, 1.12f), 0.11f, 0.05f, Eje.X, 10); });
                c.Cilindro(Mat.Acero, V(0, y, 1.12f), 0.07f, 0.34f, Eje.X, 10);
                c.Barra(Mat.Negro, V(0, y, 1.19f), V(0, yb, 1.32f), 0.015f, 6);
                c.Anillo(Mat.Rojo, V(0, yb - 0.05f, 1.32f), 0.055f, 0.03f, Eje.X, 10, 6);
            }
            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float y = canon ? yr + 0.28f : col.y + 0.2f, z = canon ? -0.78f : 0.45f;
                c.Barra(Mat.MetalOscuro, V(0, yb + 0.25f, canon ? z : 0.55f), V(0, y, z), 0.05f);
                var (piv, cano) = c.Torreta(V(0, y, z), V(0, y + 0.1f, z + 0.2f), !canon);
                c.En(piv, () =>
                {
                    if (canon) c.Simetrico(s => { c.Tubo(Mat.Oliva, V(s * 0.19f, y + 0.15f, z), 0.13f, 0.09f, 1.1f, Eje.Z, 12); c.Caja(Mat.MetalOscuro, V(s * 0.08f, y + 0.08f, z), V(0.16f, 0.1f, 0.3f), 0.025f); });
                    else { c.Caja(Mat.MetalOscuro, V(0, y + 0.1f, z), V(0.12f, 0.14f, 0.38f), 0.03f); c.Caja(Mat.Oliva, V(-0.12f, y + 0.07f, z), V(0.11f, 0.15f, 0.2f), 0.025f); }
                });
                c.En(cano, () =>
                {
                    if (canon) c.Simetrico(s => c.Revolucion(Mat.Rojo, V(s * 0.19f, y + 0.15f, z + 0.56f), Eje.Z, 10, P(0.08f, -0.1f), P(0.08f, 0.04f), P(0f, 0.2f)));
                    else { c.Tubo(Mat.MetalOscuro, V(0, y + 0.11f, z + 0.52f), 0.038f, 0.02f, 0.66f, Eje.Z, 10); c.Cilindro(Mat.Negro, V(0, y + 0.11f, z + 0.86f), 0.055f, 0.11f, Eje.Z, 10); }
                });
                c.Boca(V(canon ? 0.19f : 0, y + (canon ? 0.15f : 0.11f), z + 0.95f));
            }
            c.Colision(V(0, yb + 0.25f, 0.05f), V(x * 2f + w, 0.9f, 2.2f));
        }

        static void Rueda(ConstructorDePieza c, string n, Vector3 p, float r, float w)
        {
            c.Rueda(n, p, r, w, Mat.Goma, Mat.Acero, 14);
            c.En(c.Plano.Buscar(n), () => c.Repetir(11, i =>
            {
                float a = i * 360f / 11f, g = a * Mathf.Deg2Rad;
                c.Caja(Mat.Goma, p + new Vector3(0, Mathf.Cos(g) * r, Mathf.Sin(g) * r), new Vector3(w * 1.02f, r * 0.14f, r * 0.24f), 0f, new Vector3(a, 0, 0));
            }));
        }
    }
}
