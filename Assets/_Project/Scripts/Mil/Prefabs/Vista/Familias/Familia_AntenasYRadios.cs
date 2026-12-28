using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Radios, antenas y radares activables. E: tipo(mochila|mesa|mastil|parabolica|radar_barra|yagi|torre|maletin|radomo), y accesorios.
    [FamiliaMil("antenas_y_radios", "mecanismos")]
    public sealed class Familia_AntenasYRadios : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            switch (f.Texto("tipo", "mochila"))
            {
                case "mesa": Mesa(c); break;
                case "mastil": Mastil(c); break;
                case "parabolica": Parabolica(c); break;
                case "radar_barra": RadarBarra(c); break;
                case "yagi": Yagi(c); break;
                case "torre": Torre(c); break;
                case "maletin": Maletin(c); break;
                case "radomo": Radomo(c); break;
                default: Mochila(c); break;
            }
        }

        void Luz(ConstructorDePieza c, Vector3 p, float r, string nombre)
        {
            c.Esfera(Mat.LuzRoja, p, r, 8, 4);
            var g = c.NuevoGrupo(nombre, p, Mov.Muestra);
            c.En(g, () => c.Esfera(Mat.LuzVerde, p, r * 1.2f, 8, 4));
        }

        void Perilla(ConstructorDePieza c, Vector3 p, float r)
        {
            c.Cilindro(Mat.Negro, p, r, 0.035f, Eje.Z, 8);
            c.Caja(Mat.Blanco, p + V(0f, r * 0.5f, 0.02f), V(0.008f, r * 0.8f, 0.006f));
        }

        void Mochila(ConstructorDePieza c)
        {
            c.Caja(Mat.MaderaOscura, V(0f, 0.03f, 0f), V(0.62f, 0.06f, 0.42f), 0.01f);
            c.Caja(Mat.Acento, V(0f, 0.34f, 0f), V(0.46f, 0.55f, 0.24f), 0.05f);
            c.Caja(Mat.MetalOscuro, V(0f, 0.44f, 0.125f), V(0.38f, 0.26f, 0.02f), 0.006f);
            c.Caja(Mat.LuzAmbar, V(-0.08f, 0.5f, 0.14f), V(0.14f, 0.07f, 0.008f));
            Perilla(c, V(0.1f, 0.5f, 0.15f), 0.04f);
            Perilla(c, V(-0.1f, 0.38f, 0.15f), 0.03f);
            Perilla(c, V(0f, 0.38f, 0.15f), 0.03f);
            Luz(c, V(0.12f, 0.38f, 0.14f), 0.022f, "Luz");
            c.Simetrico(s => c.Caja(Mat.Cuero, V(s * 0.14f, 0.34f, 0f), V(0.05f, 0.58f, 0.26f), 0.01f));
            c.Caja(Mat.Tela, V(0f, 0.18f, 0.14f), V(0.36f, 0.18f, 0.07f), 0.025f);
            // antena larga y telefono
            c.Cilindro(Mat.MetalOscuro, V(-0.16f, 0.66f, -0.04f), 0.035f, 0.1f, Eje.Y, 8);
            var ant = c.NuevoGrupo("Antena", V(-0.16f, 0.7f, -0.04f), Mov.Desliza, Vector3.up, 0.5f);
            c.En(ant, () => { c.Barra(Mat.Acero, V(-0.16f, 0.15f, -0.04f), V(-0.2f, 1.45f, -0.06f), 0.012f, 5); c.Esfera(Mat.Rojo, V(-0.2f, 1.46f, -0.06f), 0.025f, 6, 4); });
            c.Caja(Mat.MetalOscuro, V(0.3f, 0.45f, 0.04f), V(0.07f, 0.26f, 0.07f), 0.025f);
            c.Simetrico(s => c.Cilindro(Mat.Negro, V(0.31f, 0.45f + s * 0.11f, 0.09f), 0.048f, 0.05f, Eje.Z, 8));
            c.Cable(Mat.Negro, 0.012f, 5, V(0.3f, 0.32f, 0.04f), V(0.33f, 0.13f, 0.14f), V(0.24f, 0.1f, 0.17f), V(0.18f, 0.25f, 0.13f));
        }

        void Mesa(ConstructorDePieza c)
        {
            c.Caja(Mat.Madera, V(0f, 0.76f, 0f), V(1.4f, 0.07f, 0.7f), 0.015f);
            c.Simetrico(s => c.Simetrico(t => c.Caja(Mat.MaderaOscura, V(s * 0.62f, 0.37f, t * 0.28f), V(0.08f, 0.73f, 0.08f), 0.012f)));
            c.Caja(Mat.Acento, V(-0.32f, 1.0f, -0.08f), V(0.56f, 0.4f, 0.34f), 0.04f);
            c.Caja(Mat.Acento, V(0.24f, 0.93f, -0.08f), V(0.44f, 0.26f, 0.34f), 0.04f);
            c.Caja(Mat.Negro, V(-0.42f, 1.05f, 0.095f), V(0.26f, 0.2f, 0.012f));
            for (int i = 0; i < 4; i++) c.Caja(Mat.Acero, V(-0.42f, 0.98f + i * 0.047f, 0.105f), V(0.23f, 0.016f, 0.008f));
            c.Caja(Mat.LuzAmbar, V(-0.16f, 1.1f, 0.095f), V(0.17f, 0.09f, 0.012f));
            Perilla(c, V(-0.21f, 0.94f, 0.11f), 0.045f); Perilla(c, V(-0.11f, 0.94f, 0.11f), 0.03f);
            for (int i = 0; i < 3; i++) Perilla(c, V(0.12f + i * 0.12f, 0.89f, 0.11f), 0.035f);
            c.Caja(Mat.Blanco, V(0.19f, 0.99f, 0.093f), V(0.2f, 0.07f, 0.01f));
            Luz(c, V(0.39f, 0.99f, 0.1f), 0.025f, "Luz");
            // microfono de pie
            c.Cilindro(Mat.MetalOscuro, V(0.42f, 0.81f, 0.22f), 0.08f, 0.03f, Eje.Y, 10);
            c.Barra(Mat.Metal, V(0.42f, 0.8f, 0.22f), V(0.42f, 1.0f, 0.24f), 0.015f, 6);
            c.Cilindro(Mat.Acero, V(0.42f, 1.03f, 0.25f), 0.045f, 0.09f, Eje.Z, 8);
            // auriculares
            c.Simetrico(s => c.Cilindro(Mat.Negro, V(-0.15f + s * 0.09f, 0.83f, 0.24f), 0.06f, 0.07f, Eje.Y, 8));
            c.Cable(Mat.Cuero, 0.016f, 5, V(-0.24f, 0.86f, 0.24f), V(-0.2f, 0.95f, 0.22f), V(-0.1f, 0.95f, 0.22f), V(-0.06f, 0.86f, 0.24f));
            c.Barra(Mat.Acero, V(-0.52f, 1.2f, -0.18f), V(-0.62f, 1.85f, -0.22f), 0.012f, 5);
        }

        void Mastil(ConstructorDePieza c)
        {
            c.Repetir(3, i => { float g = i * 2.0944f; var d = V(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.MetalOscuro, d * 0.7f + V(0f, 0.02f, 0f), V(0f, 0.9f, 0f), 0.035f, 6); c.Cilindro(Mat.MetalOscuro, d * 0.7f + V(0f, 0.02f, 0f), 0.08f, 0.04f, Eje.Y, 8); c.Barra(Mat.Gris, d * 1.4f + V(0f, 0.02f, 0f), V(0f, 2.1f, 0f), 0.008f, 5); });
            c.Cilindro(Mat.Gris, V(0f, 1.3f, 0f), 0.07f, 1.7f, Eje.Y, 10);
            c.Cilindro(Mat.MetalOscuro, V(0f, 2.1f, 0f), 0.1f, 0.1f, Eje.Y, 10);
            c.Caja(Mat.Acento, V(0f, 1.05f, 0.16f), V(0.36f, 0.3f, 0.18f), 0.03f);
            Perilla(c, V(-0.08f, 1.03f, 0.27f), 0.045f);
            Luz(c, V(0.09f, 1.1f, 0.26f), 0.028f, "Luz");
            var tele = c.NuevoGrupo("Telescopio", V(0f, 2.1f, 0f), Mov.Desliza, Vector3.up, 0.8f);
            c.En(tele, () =>
            {
                c.Cilindro(Mat.Acero, V(0f, 2.075f, 0f), 0.045f, 1.95f, Eje.Y, 8);
                c.Cilindro(Mat.MetalOscuro, V(0f, 3.1f, 0f), 0.08f, 0.12f, Eje.Y, 10);
                c.Repetir(4, i => { float g = i * 1.5708f; var d = V(Mathf.Cos(g), 0f, Mathf.Sin(g)); c.Barra(Mat.Acero, V(0f, 3.1f, 0f), d * 0.45f + V(0f, 3.0f, 0f), 0.014f, 5); c.Barra(Mat.Rojo, d * 0.45f + V(0f, 2.8f, 0f), d * 0.45f + V(0f, 3.25f, 0f), 0.022f, 6); });
                c.Barra(Mat.Acero, V(0f, 3.1f, 0f), V(0f, 3.7f, 0f), 0.015f, 5);
            });
        }

        void Plato(ConstructorDePieza c, Vector3 centro, Vector3 dir, float r)
        {
            c.Revolucion(Mat.Blanco, centro, dir, 16, new Vector2(0f, -0.04f), new Vector2(r * 0.55f, 0.02f), new Vector2(r, r * 0.32f), new Vector2(r * 0.95f, r * 0.34f), new Vector2(r * 0.52f, 0.07f), new Vector2(0f, 0.03f));
        }

        void Parabolica(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.1f, 0f), V(1.1f, 0.2f, 1.1f), 0.05f);
            c.Cono(Mat.Acento, V(0f, 0.65f, 0f), 0.3f, 0.17f, 0.9f, Eje.Y, 10);
            c.Simetrico(s => c.Caja(Mat.Acento, V(s * 0.24f, 1.35f, 0f), V(0.1f, 0.62f, 0.2f), 0.03f));
            c.Caja(Mat.Acento, V(0f, 1.1f, 0f), V(0.56f, 0.14f, 0.3f), 0.03f);
            var eje = V(0f, 1.55f, 0f);
            var plato = c.NuevoGrupo("Plato", eje, Mov.Rota, Vector3.right, -35f);
            c.En(plato, () =>
            {
                c.Cilindro(Mat.MetalOscuro, eje, 0.07f, 0.62f, Eje.X, 8);
                var dir = V(0f, 0.25f, 1f).normalized;
                var o = eje + dir * 0.18f;
                c.Barra(Mat.MetalOscuro, eje, o, 0.12f, 8);
                Plato(c, o, dir, 0.95f);
                var foco = o + dir * 0.75f;
                var lado = V(1f, 0f, 0f); var arriba = V(0f, 1f, -0.25f).normalized;
                c.Barra(Mat.Metal, o + dir * 0.28f + lado * 0.85f, foco, 0.018f, 5);
                c.Barra(Mat.Metal, o + dir * 0.28f - lado * 0.85f, foco, 0.018f, 5);
                c.Barra(Mat.Metal, o + dir * 0.28f + arriba * 0.85f, foco, 0.018f, 5);
                c.Cilindro(Mat.Rojo, foco, 0.08f, 0.14f, Eje.Z, 8);
            });
            Luz(c, V(0.3f, 0.25f, 0.45f), 0.05f, "Luz");
        }

        void RadarBarra(ConstructorDePieza c)
        {
            c.Caja(Mat.Acento, V(0f, 0.85f, 0f), V(1.5f, 1.0f, 2.1f), 0.1f);
            c.Simetrico(s => c.Rueda(s < 0 ? "RuedaI" : "RuedaD", V(s * 0.86f, 0.36f, -0.3f), 0.36f, 0.22f, Mat.Goma, Mat.Metal, 10));
            c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.6f, 0.45f, 1.0f), V(0f, 0.45f, 1.9f), 0.05f, 6));
            c.Barra(Mat.MetalOscuro, V(0f, 0f, 1.7f), V(0f, 0.45f, 1.7f), 0.05f, 6);
            c.Caja(Mat.Negro, V(0.755f, 0.95f, 0.3f), V(0.02f, 0.55f, 0.6f));
            c.Caja(Mat.LuzCian, V(0.77f, 1.02f, 0.3f), V(0.01f, 0.26f, 0.4f));
            c.Cilindro(Mat.MetalOscuro, V(0f, 1.6f, 0f), 0.16f, 0.5f, Eje.Y, 10);
            var barra = c.NuevoGrupo("Barrido", V(0f, 1.95f, 0f), Mov.Giro, Vector3.up, 0.6f);
            c.En(barra, () =>
            {
                c.Cilindro(Mat.Gris, V(0f, 1.9f, 0f), 0.2f, 0.14f, Eje.Y, 10);
                for (int i = -4; i <= 4; i++)
                {
                    float x = i * 0.3f, z = i * i * 0.022f;
                    c.Caja(Mat.Naranja, V(x, 2.25f, z), V(0.31f, 0.55f - Mathf.Abs(i) * 0.04f, 0.07f), 0.01f, V(0f, -i * 8f, 0f));
                }
                c.Barra(Mat.MetalOscuro, V(0f, 1.95f, 0f), V(0f, 2.25f, 0f), 0.08f, 8);
                c.Barra(Mat.Metal, V(0f, 2.0f, 0f), V(0f, 2.2f, 0.65f), 0.03f, 6);
                c.Caja(Mat.MetalOscuro, V(0f, 2.22f, 0.68f), V(0.2f, 0.12f, 0.14f), 0.02f);
            });
            Luz(c, V(-0.55f, 1.42f, 0.8f), 0.07f, "Luz");
        }

        void Yagi(ConstructorDePieza c)
        {
            c.Cilindro(Mat.Hormigon, V(0f, 0.09f, 0f), 0.36f, 0.18f, Eje.Y, 10);
            c.Cilindro(Mat.Madera, V(0f, 1.4f, 0f), 0.085f, 2.6f, Eje.Y, 8);
            c.Caja(Mat.Acento, V(0f, 1.15f, 0.15f), V(0.34f, 0.44f, 0.16f), 0.03f);
            c.Caja(Mat.Negro, V(-0.04f, 1.22f, 0.24f), V(0.16f, 0.1f, 0.01f));
            Perilla(c, V(0.1f, 1.04f, 0.24f), 0.035f);
            Luz(c, V(-0.08f, 1.04f, 0.25f), 0.03f, "Luz");
            var cab = c.NuevoGrupo("Cabezal", V(0f, 2.7f, 0f), Mov.Rota, Vector3.up, 110f);
            c.En(cab, () =>
            {
                c.Cilindro(Mat.MetalOscuro, V(0f, 2.72f, 0f), 0.11f, 0.14f, Eje.Y, 8);
                c.Barra(Mat.Acero, V(0f, 2.82f, -0.6f), V(0f, 2.82f, 1.2f), 0.035f, 6);
                for (int i = 0; i < 6; i++)
                {
                    float l = 0.7f - i * 0.075f;
                    c.Barra(i == 0 ? Mat.Rojo : Mat.Acero, V(-l, 2.82f, -0.55f + i * 0.34f), V(l, 2.82f, -0.55f + i * 0.34f), 0.022f, 5);
                }
            });
            c.Cable(Mat.Negro, 0.016f, 5, V(0f, 2.75f, -0.1f), V(0f, 2.3f, -0.2f), V(0f, 1.4f, -0.1f), V(0f, 1.2f, 0.08f));
        }

        void Torre(ConstructorDePieza c)
        {
            float alto = 4.2f;
            Vector3 P(int i, float t) { float g = i * 2.0944f + 1.0472f; float r = Mathf.Lerp(0.7f, 0.2f, t); return V(Mathf.Sin(g) * r, alto * t, Mathf.Cos(g) * r); }
            for (int i = 0; i < 3; i++)
            {
                c.Barra(Mat.Acento, P(i, 0f), P(i, 1f), 0.045f, 5);
                for (int k = 0; k < 4; k++)
                {
                    c.Barra(Mat.Gris, P(i, k / 4f), P((i + 1) % 3, (k + 1) / 4f), 0.018f, 5);
                    c.Barra(Mat.Gris, P(i, (k + 1) / 4f), P((i + 1) % 3, (k + 1) / 4f), 0.018f, 5);
                }
            }
            c.Caja(Mat.MetalOscuro, V(0f, alto, 0f), V(0.55f, 0.06f, 0.55f), 0.01f);
            c.Barra(Mat.Acero, V(0f, alto, 0f), V(0f, alto + 1.0f, 0f), 0.025f, 6);
            c.Simetrico(s => c.Caja(Mat.Blanco, V(s * 0.38f, alto - 0.2f, 0.05f), V(0.14f, 0.7f, 0.1f), 0.03f, V(0f, s * 35f, 0f)));
            c.Simetrico(s => c.Barra(Mat.Metal, V(0f, alto - 0.2f, 0f), V(s * 0.36f, alto - 0.2f, 0.04f), 0.02f, 5));
            c.Cilindro(Mat.Blanco, V(0f, alto * 0.72f, 0.42f), 0.24f, 0.16f, Eje.Z, 10);
            c.Barra(Mat.Metal, V(0f, alto * 0.72f, 0f), V(0f, alto * 0.72f, 0.4f), 0.03f, 5);
            c.Caja(Mat.Gris, V(0f, 0.45f, 0.62f), V(0.5f, 0.66f, 0.3f), 0.04f);
            c.Caja(Mat.Hormigon, V(0f, 0.06f, 0.62f), V(0.6f, 0.12f, 0.4f), 0.02f);
            Luz(c, V(0f, alto + 1.05f, 0f), 0.07f, "Baliza");
            Luz(c, V(0.12f, 0.64f, 0.79f), 0.035f, "Luz");
        }

        void Maletin(ConstructorDePieza c)
        {
            c.Caja(Mat.MetalOscuro, V(0f, 0.45f, 0f), V(0.9f, 0.05f, 0.6f), 0.012f);
            c.Simetrico(s => { c.Barra(Mat.Metal, V(s * 0.4f, 0f, 0.26f), V(-s * 0.4f, 0.43f, 0.26f), 0.022f, 6); c.Barra(Mat.Metal, V(s * 0.4f, 0f, -0.26f), V(-s * 0.4f, 0.43f, -0.26f), 0.022f, 6); });
            c.Caja(Mat.Acento, V(0f, 0.55f, 0f), V(0.74f, 0.16f, 0.48f), 0.03f);
            c.Caja(Mat.Negro, V(-0.1f, 0.638f, 0.04f), V(0.42f, 0.01f, 0.28f));
            for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++) c.Caja(Mat.Acero, V(-0.25f + i * 0.1f, 0.652f, -0.04f + k * 0.085f), V(0.07f, 0.02f, 0.055f));
            c.Caja(Mat.MetalOscuro, V(0.24f, 0.66f, 0.02f), V(0.09f, 0.05f, 0.3f), 0.018f);
            Luz(c, V(0.33f, 0.65f, 0.18f), 0.022f, "Luz");
            var bis = V(0f, 0.63f, -0.23f);
            var tapa = c.NuevoGrupo("Tapa", bis, Mov.Rota, Vector3.right, -75f);
            c.En(tapa, () => { c.Caja(Mat.Acento, bis + V(0f, 0.035f, 0.23f), V(0.74f, 0.07f, 0.46f), 0.02f); c.Caja(Mat.Metal, bis + V(0f, 0.075f, 0.23f), V(0.5f, 0.012f, 0.3f)); });
            // panel satelital desplegado aparte
            var panel = V(0.82f, 0.45f, -0.1f);
            c.Caja(Mat.Gris, panel, V(0.56f, 0.62f, 0.05f), 0.012f, V(-28f, -15f, 0f));
            var q = Quaternion.Euler(-28f, -15f, 0f);
            for (int i = -1; i <= 1; i++) for (int k = -1; k <= 1; k++) c.Caja(Mat.Azul, panel + q * V(i * 0.17f, k * 0.19f, 0.032f), V(0.15f, 0.17f, 0.012f), 0f, V(-28f, -15f, 0f));
            c.Barra(Mat.Metal, panel, V(0.82f, 0f, -0.38f), 0.022f, 6);
            c.Barra(Mat.Metal, panel + q * V(0f, -0.28f, 0f), V(0.78f, 0f, 0.12f), 0.022f, 6);
            c.Cable(Mat.Negro, 0.014f, 5, V(0.37f, 0.52f, -0.1f), V(0.52f, 0.05f, -0.1f), V(0.78f, 0.3f, -0.16f));
        }

        void Radomo(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.75f, 0f), V(2.2f, 1.5f, 2.2f), 0.1f);
            c.Cilindro(Mat.MetalOscuro, V(0f, 1.6f, 0f), 0.92f, 0.22f, Eje.Y, 14);
            c.Esfera(Mat.Blanco, V(0f, 2.55f, 0f), 1.12f, 14, 8);
            c.Anillo(Mat.Gris, V(0f, 2.55f, 0f), 1.12f, 0.035f, Eje.Y, 14, 3);
            c.Barra(Mat.Acero, V(0f, 3.6f, 0f), V(0f, 4.1f, 0f), 0.025f, 5);
            c.Caja(Mat.MetalOscuro, V(-0.35f, 0.62f, 1.11f), V(0.62f, 1.2f, 0.04f));
            var puerta = c.NuevoGrupo("Puerta", V(-0.62f, 0.62f, 1.14f), Mov.Rota, Vector3.up, -95f);
            c.En(puerta, () => { c.Caja(Mat.Acento, V(-0.35f, 0.62f, 1.145f), V(0.54f, 1.12f, 0.04f), 0.01f); c.Caja(Mat.Acero, V(-0.16f, 0.62f, 1.18f), V(0.05f, 0.16f, 0.04f), 0.01f); });
            c.Caja(Mat.Acento, V(0.55f, 0.95f, 1.12f), V(0.5f, 0.36f, 0.08f), 0.02f);
            c.Caja(Mat.LuzCian, V(0.48f, 0.98f, 1.165f), V(0.24f, 0.18f, 0.01f));
            Luz(c, V(0.7f, 0.95f, 1.17f), 0.04f, "Luz");
            Luz(c, V(0f, 4.12f, 0f), 0.07f, "Baliza");
        }
    }
}
