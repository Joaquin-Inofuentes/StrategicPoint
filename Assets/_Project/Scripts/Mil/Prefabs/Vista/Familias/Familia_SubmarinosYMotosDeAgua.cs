using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Motos de agua y minisubmarinos. E: tipo(moto|de_pie|burbuja|cigarro|torpedo|manta|gemelo), asientos, extra(ninguno|respaldo|estabilizadores|brazos|periscopio|torpedos|aleron), armas.
    [FamiliaMil("submarinos_y_motos_de_agua", "agua")]
    public sealed class Familia_SubmarinosYMotosDeAgua : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "moto"), extra = f.Texto("extra", "ninguno"), arma = f.Texto("armas", "ninguna");
            if (tipo == "moto" || tipo == "de_pie") Moto(f, c, tipo == "de_pie", extra, arma);
            else if (tipo == "burbuja") Burbuja(c, extra);
            else if (tipo == "cigarro") Cigarro(c, extra, arma);
            else if (tipo == "torpedo") Montado(c);
            else if (tipo == "manta") Manta(c, extra, arma);
            else Gemelo(c, extra);
        }

        // ------------------------------------------------ motos de agua
        void Moto(FichaDePieza f, ConstructorDePieza c, bool dePie, string extra, string arma)
        {
            float l = f.Num("largo", 3f), a = f.Num("ancho", 1.1f);
            var chapa = Mat.Acento;
            float z0 = -l * 0.5f;
            c.Casco(Mat.MetalOscuro, 0f, (z0, a * 0.82f, 0.08f, 0.32f, 0.2f), (l * 0.12f, a * 0.85f, 0f, 0.32f, 0.35f), (l * 0.36f, a * 0.55f, 0.08f, 0.34f, 0.35f), (l * 0.48f, a * 0.06f, 0.3f, 0.4f, 0.3f));
            c.Casco(chapa, 0f, (z0, a * 0.95f, 0.3f, 0.48f, 0.15f), (l * 0.12f, a, 0.3f, 0.52f, 0.2f), (l * 0.36f, a * 0.7f, 0.32f, 0.55f, 0.25f), (l * 0.52f, a * 0.06f, 0.38f, 0.48f, 0.25f));
            c.Casco(Mat.Blanco, 0f, (z0 - 0.02f, a * 1.01f, 0.29f, 0.35f, 0f), (l * 0.12f, a * 1.05f, 0.29f, 0.35f, 0f), (l * 0.36f, a * 0.75f, 0.32f, 0.38f, 0f), (l * 0.515f, a * 0.09f, 0.39f, 0.43f, 0f));
            // bordes de pisaderas
            c.Simetrico(s =>
            {
                c.Casco(chapa, s * a * 0.4f, (z0, a * 0.14f, 0.45f, 0.62f, 0.3f), (l * 0.05f, a * 0.15f, 0.45f, 0.66f, 0.3f), (l * 0.24f, a * 0.08f, 0.45f, 0.55f, 0.3f));
                c.Caja(Mat.Goma, new Vector3(s * a * 0.24f, dePie ? 0.53f : 0.51f, -l * 0.18f), new Vector3(a * 0.18f, 0.035f, l * 0.48f), 0.01f);
            });
            Aro(c, Mat.Metal, new Vector3(0f, 0.24f, z0 - 0.12f), 0.15f, 0.1f, 0.3f, 16);
            var h = new Vector3(0f, 0.24f, z0 - 0.14f);
            var g = c.NuevoGrupo("Impulsor", h, Mov.Giro, Vector3.forward, 8f);
            c.En(g, () => { c.Cilindro(Mat.MetalOscuro, h, 0.04f, 0.2f, Eje.Z, 8); for (int k = 0; k < 3; k++) c.Caja(Mat.MetalOscuro, h + Quaternion.Euler(0f, 0f, k * 120f) * Vector3.right * 0.05f, new Vector3(0.1f, 0.05f, 0.02f), 0f, new Vector3(0f, 0f, k * 120f)); });

            // estrias antideslizantes
            c.Simetrico(s => c.Repetir(5, i => c.Caja(Mat.MetalOscuro, new Vector3(s * a * 0.24f, dePie ? 0.555f : 0.535f, -l * 0.36f + i * l * 0.09f), new Vector3(a * 0.17f, 0.025f, 0.05f), 0.008f)));
            // asa de popa y faro
            c.Cable(Mat.Metal, 0.028f, 10, new Vector3(-a * 0.3f, 0.45f, z0 + 0.06f), new Vector3(-a * 0.24f, 0.68f, z0 - 0.05f), new Vector3(a * 0.24f, 0.68f, z0 - 0.05f), new Vector3(a * 0.3f, 0.45f, z0 + 0.06f));
            c.Cilindro(Mat.Blanco, new Vector3(0f, 0.54f, l * 0.4f), 0.08f, 0.1f, Eje.Z, 10);

            Vector3 manillar;
            if (dePie)
            {
                var pie = new Vector3(0f, 0.55f, l * 0.22f);
                manillar = new Vector3(0f, 1.38f, -l * 0.02f);
                c.Caja(chapa, new Vector3(0f, 0.56f, l * 0.27f), new Vector3(a * 0.55f, 0.24f, l * 0.22f), 0.09f);
                c.Simetrico(s => c.Barra(chapa, pie + new Vector3(s * 0.13f, 0f, 0f), manillar + new Vector3(s * 0.08f, -0.08f, 0.05f), 0.075f, 10));
                c.Caja(Mat.MetalOscuro, manillar + new Vector3(0f, -0.05f, 0.03f), new Vector3(0.36f, 0.16f, 0.22f), 0.06f);
                // tapa del motor y correa de arranque
                c.Caja(chapa, new Vector3(0f, 0.56f, -l * 0.36f), new Vector3(a * 0.34f, 0.14f, l * 0.2f), 0.05f);
                c.Cable(Mat.Goma, 0.022f, 8, manillar + new Vector3(0.1f, -0.04f, 0f), new Vector3(0.22f, 0.95f, l * 0.03f), new Vector3(0.1f, 0.62f, l * 0.16f));
                c.Asiento(new Vector3(0f, 1.0f, -l * 0.25f));
            }
            else
            {
                int n = f.Entero("asientos", 1);
                float za = n > 2 ? -l * 0.44f : -l * 0.34f, zf = l * 0.05f;
                c.Casco(chapa, 0f, (za, a * 0.34f, 0.45f, 0.7f, 0.25f), (zf, a * 0.36f, 0.45f, 0.72f, 0.25f), (l * 0.18f, a * 0.3f, 0.45f, 0.62f, 0.25f));
                c.Casco(Mat.Goma, 0f, (za + 0.05f, a * 0.3f, 0.68f, 0.86f, 0.3f), (zf - 0.28f, a * 0.3f, 0.68f, 0.84f, 0.3f), (zf, a * 0.22f, 0.68f, 0.74f, 0.3f));
                c.Casco(chapa, 0f, (zf, a * 0.46f, 0.48f, 0.92f, 0.3f), (l * 0.2f, a * 0.6f, 0.45f, 0.86f, 0.35f), (l * 0.42f, a * 0.14f, 0.45f, 0.56f, 0.3f));
                manillar = new Vector3(0f, 1.14f, l * 0.03f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.82f, l * 0.08f), manillar, 0.08f, 10);
                c.Caja(Mat.Vidrio, new Vector3(0f, 1.0f, l * 0.15f), new Vector3(a * 0.34f, 0.2f, 0.04f), 0.012f, new Vector3(-35f, 0f, 0f));
                for (int i = 0; i < n; i++) c.Asiento(new Vector3(0f, 0.95f, -l * 0.1f - i * 0.5f));
            }
            c.Barra(Mat.Metal, manillar + new Vector3(-0.36f, 0f, 0f), manillar + new Vector3(0.36f, 0f, 0f), 0.035f, 10);
            c.Simetrico(s => { c.Cilindro(Mat.Goma, manillar + new Vector3(s * 0.36f, 0f, 0f), 0.055f, 0.18f, Eje.X, 10); c.Esfera(Mat.Metal, manillar + new Vector3(s * 0.22f, 0.14f, 0.04f), 0.055f, 10, 5); c.Barra(Mat.Metal, manillar + new Vector3(s * 0.22f, 0f, 0f), manillar + new Vector3(s * 0.22f, 0.13f, 0.04f), 0.018f, 6); });

            if (extra == "respaldo")
            {
                c.Caja(Mat.Goma, new Vector3(0f, 1.13f, -l * 0.43f), new Vector3(a * 0.36f, 0.5f, 0.14f), 0.06f);
                c.Simetrico(s => c.Cable(Mat.Metal, 0.035f, 10, new Vector3(s * a * 0.3f, 0.5f, -l * 0.47f), new Vector3(s * a * 0.24f, 1.25f, -l * 0.46f), new Vector3(0f, 1.45f, -l * 0.46f)));
                c.Caja(Mat.Blanco, new Vector3(0f, 0.68f, z0 - 0.28f), new Vector3(a * 0.7f, 0.42f, 0.45f), 0.1f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.46f, z0 - 0.22f), new Vector3(a * 0.78f, 0.07f, 0.6f), 0.02f);
            }
            else if (extra == "estabilizadores")
            {
                c.Simetrico(s =>
                {
                    float x = s * a * 1.05f;
                    c.Revolucion(Mat.Blanco, new Vector3(x, 0.24f, -l * 0.1f), Eje.Z, 14, new Vector2(0.14f, -l * 0.36f), new Vector2(0.2f, -l * 0.25f), new Vector2(0.2f, l * 0.22f), new Vector2(0f, l * 0.4f));
                    c.Simetrico(t => c.Barra(Mat.Metal, new Vector3(s * a * 0.4f, 0.5f, -l * 0.1f + t * l * 0.2f), new Vector3(x, 0.38f, -l * 0.1f + t * l * 0.2f), 0.05f));
                });
            }
            if (arma == "metralleta")
            {
                var piv = new Vector3(0f, 1.18f, l * 0.26f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.5f, piv.z), piv, 0.07f, 10);
                Ametralladora(c, piv, false);
            }
            c.Colision(new Vector3(0f, 0.5f, 0f), new Vector3(extra == "estabilizadores" ? a * 2.5f : a, 1.0f, l));
        }

        // ------------------------------------------------ minisubmarino de burbuja
        static void Burbuja(ConstructorDePieza c, string extra)
        {
            var chapa = Mat.Acento;
            var centro = new Vector3(0f, 1.3f, 0.55f);
            c.Esfera(Mat.Vidrio, centro, 0.9f, 20, 12);
            Aro(c, Mat.MetalOscuro, centro + new Vector3(0f, 0f, -0.25f), 0.95f, 0.8f, 0.18f, 20);
            Aro(c, Mat.Metal, centro + new Vector3(0f, 0f, 0.62f), 0.7f, 0.62f, 0.08f, 20);
            c.Casco(chapa, 0f, (-1.9f, 0.45f, 0.95f, 1.55f, 0.3f), (-1.2f, 1.25f, 0.65f, 1.95f, 0.3f), (-0.1f, 1.45f, 0.55f, 2.0f, 0.3f), (0.25f, 1.1f, 0.6f, 1.85f, 0.3f));
            c.Caja(chapa, new Vector3(0f, 2.22f, -0.55f), new Vector3(0.6f, 0.35f, 0.9f), 0.14f);
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 2.45f, -0.55f), 0.26f, 0.14f, Eje.Y, 16);
            c.Simetrico(s =>
            {
                c.Revolucion(Mat.Blanco, new Vector3(s * 0.62f, 0.55f, -0.45f), Eje.Z, 14, new Vector2(0f, -0.95f), new Vector2(0.24f, -0.75f), new Vector2(0.24f, 0.65f), new Vector2(0f, 0.85f));
                c.Barra(Mat.MetalOscuro, new Vector3(s * 0.7f, 0.07f, -1.2f), new Vector3(s * 0.7f, 0.07f, 1.1f), 0.07f);
                c.Simetrico(t => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.7f, 0.07f, t * 0.65f - 0.1f), new Vector3(s * 0.55f, 0.7f, t * 0.45f - 0.3f), 0.055f));
                Propulsor(c, s < 0 ? "PropulsorI" : "PropulsorD", new Vector3(s * 1.05f, 1.3f, -1.0f), 0.34f);
                c.Barra(Mat.MetalOscuro, new Vector3(s * 0.55f, 1.3f, -0.9f), new Vector3(s * 0.75f, 1.3f, -0.95f), 0.08f);
                // focos
                c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.55f, 2.08f, 0.15f), 0.13f, 0.24f, Eje.Z, 14);
                c.Cilindro(Mat.Blanco, new Vector3(s * 0.55f, 2.08f, 0.29f), 0.1f, 0.05f, Eje.Z, 14);
                c.Barra(Mat.Metal, new Vector3(s * 0.45f, 1.85f, 0.05f), new Vector3(s * 0.55f, 2.05f, 0.12f), 0.05f);
            });
            Butaca(c, new Vector3(0f, 0.75f, 0.5f));
            c.Asiento(new Vector3(0f, 1.1f, 0.5f));
            if (extra == "brazos")
                c.Simetrico(s =>
                {
                    var h = new Vector3(s * 0.75f, 0.75f, 0.35f); var cod = new Vector3(s * 1.15f, 0.55f, 1.2f); var mu = new Vector3(s * 0.75f, 0.75f, 1.9f);
                    c.Barra(chapa, new Vector3(s * 0.5f, 0.8f, 0.1f), h, 0.1f);
                    c.Cable(Mat.Metal, 0.085f, 10, h, cod, mu);
                    c.Esfera(Mat.MetalOscuro, cod, 0.13f, 10, 6);
                    c.Simetrico(t => c.Cable(Mat.MetalOscuro, 0.035f, 6, mu, mu + new Vector3(t * 0.14f, 0f, 0.16f), mu + new Vector3(t * 0.05f, 0f, 0.36f)));
                });
            c.Colision(new Vector3(0f, 1.2f, -0.3f), new Vector3(2.4f, 2.4f, 3.4f));
        }

        // ------------------------------------------------ submarino clasico con vela
        static void Cigarro(ConstructorDePieza c, string extra, string arma)
        {
            var chapa = Mat.Acento; float y = 1.0f;
            c.Revolucion(chapa, new Vector3(0f, y, 0f), Eje.Z, 20, new Vector2(0.08f, -3.9f), new Vector2(0.42f, -3.0f), new Vector2(0.85f, -1.4f), new Vector2(0.92f, 0.4f), new Vector2(0.85f, 2.2f), new Vector2(0.55f, 3.1f), new Vector2(0f, 3.5f));
            c.Caja(Mat.MetalOscuro, new Vector3(0f, y + 0.9f, 0.1f), new Vector3(0.7f, 0.12f, 4.4f), 0.04f);
            c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.12f, 0f), new Vector3(0.5f, 0.24f, 3.2f), 0.06f);
            // vela
            c.Perfil(chapa, new[] { new Vector2(-0.85f, y + 0.85f), new Vector2(-0.6f, y + 2.0f), new Vector2(0.55f, y + 2.0f), new Vector2(1.05f, y + 0.85f) }, 0.6f, 0f, 0.85f);
            c.Caja(Mat.Vidrio, new Vector3(0f, y + 1.75f, 0.64f), new Vector3(0.4f, 0.18f, 0.06f), 0.015f, new Vector3(-22f, 0f, 0f));
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y + 2.02f, -0.05f), 0.24f, 0.08f, Eje.Y, 16);
            c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.62f, y + 1.45f, 0f), new Vector3(0.7f, 0.08f, 0.45f), 0.03f));
            if (extra == "periscopio")
            {
                c.Barra(Mat.Metal, new Vector3(0f, y + 1.95f, 0.2f), new Vector3(0f, y + 3.1f, 0.2f), 0.07f, 10);
                c.Caja(Mat.Metal, new Vector3(0f, y + 3.12f, 0.27f), new Vector3(0.18f, 0.2f, 0.3f), 0.05f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, y + 1.95f, -0.3f), new Vector3(0f, y + 2.7f, -0.3f), 0.05f, 8);
            }
            // timones en cruz y helice
            c.Caja(chapa, new Vector3(0f, y, -3.15f), new Vector3(2.1f, 0.08f, 0.55f), 0.025f);
            c.Perfil(chapa, new[] { new Vector2(-2.7f, y - 0.9f), new Vector2(-2.7f, y + 0.95f), new Vector2(-3.35f, y + 1.05f), new Vector2(-3.55f, y - 0.95f) }, 0.09f, 0f, 0.95f);
            var p = new Vector3(0f, y, -4.05f);
            var g = c.NuevoGrupo("Helice", p, Mov.Giro, Vector3.forward, 3f);
            c.En(g, () =>
            {
                c.Revolucion(Mat.Metal, p, Eje.Z, 12, new Vector2(0f, -0.25f), new Vector2(0.14f, 0f), new Vector2(0.1f, 0.2f));
                for (int k = 0; k < 5; k++) { float an = k * 72f + 18f; c.Caja(Mat.Metal, p + Quaternion.Euler(0f, 0f, an) * Vector3.right * 0.34f, new Vector3(0.5f, 0.22f, 0.04f), 0.012f, new Vector3(0f, 0f, an)); }
            });
            c.Simetrico(s => c.Repetir(3, i => Aro(c, Mat.MetalOscuro, new Vector3(0f, y, -0.9f + i * 1.3f + s * 0.05f), 0.95f, 0.85f, 0.04f, 20)));
            c.Asiento(new Vector3(0f, y + 1.3f, 0f)); c.Asiento(new Vector3(0f, y, 1.2f)); c.Asiento(new Vector3(0f, y, -1f));
            if (arma == "canon")
            {
                var piv = new Vector3(0f, y + 1.3f, 1.8f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y + 1.08f, 1.8f), 0.3f, 0.45f, Eje.Y, 14);
                var (pivote, cano) = c.Torreta(piv, piv + new Vector3(0f, 0.08f, 0.3f));
                c.En(pivote, () => c.Caja(chapa, piv + new Vector3(0f, 0.1f, 0f), new Vector3(0.55f, 0.34f, 0.7f), 0.09f));
                c.En(cano, () => { c.Barra(Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0.3f), piv + new Vector3(0f, 0.1f, 1.8f), 0.085f, 10); c.Cilindro(Mat.Goma, piv + new Vector3(0f, 0.1f, 1.8f), 0.12f, 0.16f, Eje.Z, 10); });
                c.Boca(piv + new Vector3(0f, 0.1f, 1.9f));
            }
            c.Colision(new Vector3(0f, y, -0.2f), new Vector3(1.9f, 1.9f, 7.4f));
        }

        // ------------------------------------------------ torpedo tripulado a horcajadas
        static void Montado(ConstructorDePieza c)
        {
            var chapa = Mat.Acento; float y = 0.62f;
            c.Revolucion(chapa, new Vector3(0f, y, 0f), Eje.Z, 18, new Vector2(0.14f, -2.3f), new Vector2(0.34f, -1.6f), new Vector2(0.36f, 1.3f), new Vector2(0.33f, 1.5f));
            c.Revolucion(Mat.Blanco, new Vector3(0f, y, 0f), Eje.Z, 18, new Vector2(0.34f, 1.5f), new Vector2(0.3f, 2.0f), new Vector2(0.17f, 2.35f), new Vector2(0f, 2.45f));
            Aro(c, Mat.MetalOscuro, new Vector3(0f, y, 1.5f), 0.39f, 0.3f, 0.1f, 18);
            c.Repetir(2, i =>
            {
                float z = 0.35f - i * 1.1f;
                c.Caja(Mat.Goma, new Vector3(0f, y + 0.37f, z), new Vector3(0.34f, 0.1f, 0.6f), 0.04f);
                c.Caja(Mat.Goma, new Vector3(0f, y + 0.6f, z - 0.28f), new Vector3(0.34f, 0.46f, 0.1f), 0.04f, new Vector3(-10f, 0f, 0f));
                c.Simetrico(s => c.Cable(Mat.Metal, 0.025f, 8, new Vector3(s * 0.2f, y + 0.3f, z + 0.25f), new Vector3(s * 0.3f, y + 0.55f, z + 0.3f), new Vector3(s * 0.1f, y + 0.55f, z + 0.34f)));
                c.Simetrico(s => c.Cilindro(Mat.Metal, new Vector3(s * 0.38f, y + 0.02f, z - 0.2f), 0.11f, 0.6f, Eje.Z, 12));
                c.Asiento(new Vector3(0f, y + 0.55f, z));
            });
            c.Caja(Mat.MetalOscuro, new Vector3(0f, y + 0.42f, 0.95f), new Vector3(0.45f, 0.28f, 0.32f), 0.09f);
            c.Caja(Mat.Vidrio, new Vector3(0f, y + 0.68f, 1.05f), new Vector3(0.42f, 0.3f, 0.04f), 0.012f, new Vector3(-30f, 0f, 0f));
            c.Simetrico(s =>
            {
                c.Barra(Mat.Metal, new Vector3(s * 0.55f, 0.06f, -1.1f), new Vector3(s * 0.55f, 0.06f, 1.1f), 0.06f);
                c.Simetrico(t => c.Barra(Mat.Metal, new Vector3(s * 0.55f, 0.06f, t * 0.8f), new Vector3(s * 0.25f, y - 0.2f, t * 0.8f), 0.045f));
                c.Caja(chapa, new Vector3(s * 0.55f, y, -1.65f), new Vector3(0.6f, 0.06f, 0.4f), 0.02f);
            });
            c.Caja(chapa, new Vector3(0f, y + 0.45f, -1.75f), new Vector3(0.07f, 0.65f, 0.4f), 0.022f);
            Propulsor(c, "Helice", new Vector3(0f, y, -2.45f), 0.36f);
            c.Colision(new Vector3(0f, 0.8f, 0f), new Vector3(1.2f, 1.6f, 5f));
        }

        // ------------------------------------------------ sumergible plano tipo manta
        static void Manta(ConstructorDePieza c, string extra, string arma)
        {
            var chapa = Mat.Acento; float y = 0.75f;
            c.Planta(chapa, new[] { new Vector2(0f, 2.1f), new Vector2(0.9f, 1.3f), new Vector2(2.9f, -0.5f), new Vector2(3.0f, -1.25f), new Vector2(1.5f, -1.0f), new Vector2(0.55f, -2.0f), new Vector2(-0.55f, -2.0f), new Vector2(-1.5f, -1.0f), new Vector2(-3.0f, -1.25f), new Vector2(-2.9f, -0.5f), new Vector2(-0.9f, 1.3f) }, 0.34f, y, 0.9f);
            c.Casco(chapa, 0f, (-2.4f, 0.3f, y - 0.1f, y + 0.18f, 0.3f), (-0.8f, 1.15f, y - 0.35f, y + 0.45f, 0.35f), (0.9f, 1.2f, y - 0.35f, y + 0.45f, 0.35f), (2.35f, 0.3f, y - 0.15f, y + 0.12f, 0.3f));
            c.Revolucion(Mat.Vidrio, new Vector3(0f, y + 0.4f, 0.6f), Eje.Y, 18, new Vector2(0.52f, 0f), new Vector2(0.47f, 0.24f), new Vector2(0.28f, 0.42f), new Vector2(0f, 0.48f));
            Aro(c, Mat.MetalOscuro, new Vector3(0f, y + 0.43f, 0.6f), 0.6f, 0.48f, 0.1f, 18, true);
            c.Simetrico(s =>
            {
                c.Perfil(chapa, new[] { new Vector2(-0.6f, y + 0.1f), new Vector2(-1.15f, y + 0.85f), new Vector2(-1.5f, y + 0.85f), new Vector2(-1.2f, y + 0.1f) }, 0.08f, s * 2.85f, 0.95f);
                Propulsor(c, s < 0 ? "PropulsorI" : "PropulsorD", new Vector3(s * 0.75f, y + 0.12f, -1.85f), 0.32f);
                c.Barra(Mat.Metal, new Vector3(s * 0.6f, 0.06f, -0.9f), new Vector3(s * 0.6f, 0.06f, 0.9f), 0.06f);
                c.Simetrico(t => c.Barra(Mat.Metal, new Vector3(s * 0.6f, 0.06f, t * 0.65f), new Vector3(s * 0.45f, y - 0.2f, t * 0.6f), 0.045f));
                c.Caja(Mat.MetalOscuro, new Vector3(s * 1.55f, y + 0.18f, 0.05f), new Vector3(0.12f, 0.05f, 1.1f), 0.015f, new Vector3(0f, -s * 42f, 0f));
                c.Esfera(Mat.Blanco, new Vector3(s * 2.92f, y, -0.8f), 0.11f, 10, 6);
                if (extra == "torpedos")
                {
                    c.Revolucion(Mat.MetalOscuro, new Vector3(s * 1.5f, y - 0.34f, 0f), Eje.Z, 14, new Vector2(0.1f, -0.95f), new Vector2(0.19f, -0.6f), new Vector2(0.19f, 0.6f), new Vector2(0f, 0.95f));
                    c.Caja(Mat.Metal, new Vector3(s * 1.5f, y - 0.17f, -0.1f), new Vector3(0.1f, 0.18f, 0.6f), 0.03f);
                }
            });
            c.Asiento(new Vector3(0f, y + 0.35f, 0.6f)); c.Asiento(new Vector3(0f, y + 0.25f, -0.4f));
            if (arma == "metralleta")
            {
                var piv = new Vector3(0f, y + 0.75f, -0.55f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y + 0.55f, -0.55f), 0.11f, 0.45f, Eje.Y, 12);
                Ametralladora(c, piv, true);
            }
            c.Colision(new Vector3(0f, y, -0.2f), new Vector3(6f, 0.9f, 4.4f));
        }

        // ------------------------------------------------ sumergible de dos cascos con esfera central
        static void Gemelo(ConstructorDePieza c, string extra)
        {
            var chapa = Mat.Acento; float y = 0.7f;
            c.Simetrico(s =>
            {
                c.Revolucion(chapa, new Vector3(s * 1.15f, y, 0f), Eje.Z, 18, new Vector2(0.22f, -2.1f), new Vector2(0.52f, -1.2f), new Vector2(0.55f, 1.1f), new Vector2(0.35f, 1.8f), new Vector2(0f, 2.05f));
                Aro(c, Mat.Blanco, new Vector3(s * 1.15f, y, 1.0f), 0.58f, 0.5f, 0.14f, 18);
                Aro(c, Mat.Blanco, new Vector3(s * 1.15f, y, -1.0f), 0.58f, 0.5f, 0.14f, 18);
                Propulsor(c, s < 0 ? "PropulsorI" : "PropulsorD", new Vector3(s * 1.15f, y, -2.3f), 0.45f);
                c.Caja(Mat.MetalOscuro, new Vector3(s * 1.15f, 0.08f, 0f), new Vector3(0.3f, 0.16f, 1.8f), 0.05f);
                c.Perfil(chapa, new[] { new Vector2(-1.0f, y + 0.4f), new Vector2(-1.55f, y + 1.35f), new Vector2(-1.95f, y + 1.35f), new Vector2(-1.7f, y + 0.3f) }, 0.09f, s * 1.15f, 0.95f);
            });
            c.Caja(chapa, new Vector3(0f, y, -0.75f), new Vector3(1.6f, 0.18f, 0.55f), 0.06f);
            c.Caja(chapa, new Vector3(0f, y, 0.85f), new Vector3(1.6f, 0.18f, 0.55f), 0.06f);
            var centro = new Vector3(0f, y + 0.35f, 0.15f);
            c.Esfera(Mat.Vidrio, centro, 0.78f, 20, 12);
            Aro(c, Mat.MetalOscuro, centro, 0.82f, 0.7f, 0.16f, 20, true);
            c.Cilindro(Mat.MetalOscuro, centro + new Vector3(0f, 0.82f, 0f), 0.3f, 0.2f, Eje.Y, 16);
            c.Barra(Mat.Metal, centro + new Vector3(0f, 0.85f, -0.1f), centro + new Vector3(0f, 1.55f, -0.25f), 0.035f, 8);
            Butaca(c, new Vector3(0f, y - 0.05f, 0.1f));
            c.Asiento(new Vector3(-0.25f, y + 0.2f, 0.15f)); c.Asiento(new Vector3(0.25f, y + 0.2f, 0.15f));
            if (extra == "torpedos")
                c.Simetrico(s =>
                {
                    float x = s * 1.78f;
                    c.Revolucion(Mat.MetalOscuro, new Vector3(x, y - 0.1f, 0.4f), Eje.Z, 12, new Vector2(0.1f, -0.9f), new Vector2(0.17f, -0.55f), new Vector2(0.17f, 0.6f), new Vector2(0f, 0.95f));
                    c.Caja(Mat.Metal, new Vector3(s * 1.66f, y - 0.1f, 0.3f), new Vector3(0.14f, 0.1f, 0.5f), 0.03f);
                });
            c.Colision(new Vector3(0f, y, -0.1f), new Vector3(3.6f, 1.4f, 4.6f));
        }

        // ------------------------------------------------ piezas comunes
        static void Propulsor(ConstructorDePieza c, string nombre, Vector3 p, float r)
        {
            Aro(c, Mat.MetalOscuro, p, r, r * 0.82f, 0.4f, 16);
            c.Barra(Mat.Metal, p + new Vector3(-r * 0.9f, 0f, 0.14f), p + new Vector3(r * 0.9f, 0f, 0.14f), 0.035f, 6);
            c.Barra(Mat.Metal, p + new Vector3(0f, -r * 0.9f, 0.14f), p + new Vector3(0f, r * 0.9f, 0.14f), 0.035f, 6);
            c.Barra(Mat.Metal, p + new Vector3(0f, 0f, 0.1f), p + new Vector3(0f, 0f, 0.42f), r * 0.2f, 8);
            var g = c.NuevoGrupo(nombre, p, Mov.Giro, Vector3.forward, 4f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.Metal, p, r * 0.18f, 0.2f, Eje.Z, 8);
                for (int k = 0; k < 4; k++) { float an = k * 90f + 45f; c.Caja(Mat.Metal, p + Quaternion.Euler(0f, 0f, an) * Vector3.right * (r * 0.45f), new Vector3(r * 0.7f, r * 0.32f, 0.035f), 0.01f, new Vector3(0f, 0f, an)); }
            });
        }

        // aro abierto de seccion rectangular alrededor de Z, o de Y si es plano (sin tapas)
        static void Aro(ConstructorDePieza c, Mat mat, Vector3 centro, float ext, float inte, float largo, int n, bool plano = false)
        {
            var m = c.Actual.De(mat); float h = largo * 0.5f;
            for (int i = 0; i < n; i++)
            {
                float g = i * Mathf.PI * 2f / n, g2 = (i + 1) * Mathf.PI * 2f / n;
                Vector3 d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f), e = new Vector3(Mathf.Cos(g2), Mathf.Sin(g2), 0f), medio = (d + e) * 0.5f, w = Vector3.forward;
                if (plano) { d = new Vector3(d.x, 0f, d.y); e = new Vector3(e.x, 0f, e.y); medio = (d + e) * 0.5f; w = Vector3.up; }
                Vector3 P(Vector3 r, float radio, float z) => centro + r * radio + w * z;
                void Q(Vector3 a, Vector3 b, Vector3 cc, Vector3 dd, Vector3 fuera) { m.Tri(a, b, cc, fuera); m.Tri(a, cc, dd, fuera); }
                Q(P(d, ext, -h), P(e, ext, -h), P(e, ext, h), P(d, ext, h), medio);
                Q(P(d, inte, -h), P(e, inte, -h), P(e, inte, h), P(d, inte, h), medio * -1f);
                Q(P(d, inte, h), P(e, inte, h), P(e, ext, h), P(d, ext, h), w);
                Q(P(d, inte, -h), P(e, inte, -h), P(e, ext, -h), P(d, ext, -h), w * -1f);
            }
        }

        static void Ametralladora(ConstructorDePieza c, Vector3 piv, bool conEscudo)
        {
            var (pivote, cano) = c.Torreta(piv, piv + new Vector3(0f, 0.08f, 0.28f), true);
            c.En(pivote, () =>
            {
                c.Caja(Mat.MetalOscuro, piv + new Vector3(0f, 0.08f, 0f), new Vector3(0.18f, 0.18f, 0.5f), 0.05f);
                c.Caja(Mat.Metal, piv + new Vector3(0.16f, 0.05f, 0f), new Vector3(0.14f, 0.18f, 0.22f), 0.03f);
                if (conEscudo) c.Caja(Mat.Acento, piv + new Vector3(0f, 0.12f, 0.27f), new Vector3(0.55f, 0.38f, 0.05f), 0.015f);
            });
            c.En(cano, () =>
            {
                c.Barra(Mat.MetalOscuro, piv + new Vector3(0f, 0.08f, 0.28f), piv + new Vector3(0f, 0.08f, 1.05f), 0.035f, 8);
                c.Cilindro(Mat.Goma, piv + new Vector3(0f, 0.08f, 1.05f), 0.055f, 0.14f, Eje.Z, 8);
            });
            c.Boca(piv + new Vector3(0f, 0.08f, 1.14f));
        }

                // butaca vacia (los tripulantes los pone el juego)
        static void Butaca(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.08f, 0f), new Vector3(0.38f, 0.14f, 0.38f), 0.05f);
            c.Caja(Mat.Goma, p + new Vector3(0f, 0.38f, -0.2f), new Vector3(0.4f, 0.5f, 0.11f), 0.04f, new Vector3(-10f, 0f, 0f));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.68f, -0.26f), new Vector3(0.22f, 0.16f, 0.1f), 0.04f);
        }

    }
}
