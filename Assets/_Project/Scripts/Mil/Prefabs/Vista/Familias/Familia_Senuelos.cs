using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Senuelos. E: tipo(maniqui|sentado|silueta|tanque|camion|canon|cabeza|holograma|fantoche|espantajo), casco, fusil, mochila, variante.
    [FamiliaMil("senuelos", "desplegables")]
    public sealed class Familia_Senuelos : IFamiliaDePieza
    {
        static void Fusil(ConstructorDePieza c, Vector3 a, Vector3 b)
        {
            var d = (b - a).normalized;
            c.Barra(Mat.MaderaOscura, a, a + d * 0.3f, 0.045f, 6);
            c.Barra(Mat.MetalOscuro, a + d * 0.25f, a + d * 0.62f, 0.038f, 6);
            c.Barra(Mat.MetalOscuro, a + d * 0.55f, b, 0.02f, 6);
            c.Barra(Mat.MetalOscuro, a + d * 0.42f, a + d * 0.45f + new Vector3(0f, -0.15f, 0f), 0.026f, 5);
        }

        static void Cabeza(ConstructorDePieza c, Vector3 p, bool casco)
        {
            c.Esfera(Mat.Arena, p, 0.13f, 10, 6);
            c.Caja(Mat.Negro, p + new Vector3(0f, 0.01f, 0.122f), new Vector3(0.14f, 0.035f, 0.02f), 0f);
            if (!casco) return;
            c.Cupula(Mat.Acento, p + new Vector3(0f, 0.03f, 0f), 0.165f, 0.14f, 12, 3);
            c.Cilindro(Mat.Acento, p + new Vector3(0f, 0.035f, 0f), 0.182f, 0.03f, Eje.Y, 12);
        }

        static void Torso(ConstructorDePieza c, float yc, bool casco, bool mochila)
        {
            c.Casco(Mat.Acento, 0f, (-0.13f, 0.34f, yc - 0.3f, yc + 0.26f, 0.2f), (0f, 0.42f, yc - 0.3f, yc + 0.3f, 0.22f), (0.13f, 0.34f, yc - 0.28f, yc + 0.24f, 0.2f));
            c.Caja(Mat.Cuero, new Vector3(0f, yc - 0.27f, 0f), new Vector3(0.4f, 0.08f, 0.29f), 0.02f);
            c.Simetrico(s => c.Caja(Mat.Tela, new Vector3(s * 0.09f, yc - 0.08f, 0.15f), new Vector3(0.12f, 0.15f, 0.06f), 0.015f));
            c.Cilindro(Mat.Arena, new Vector3(0f, yc + 0.32f, 0f), 0.055f, 0.1f, Eje.Y, 8);
            Cabeza(c, new Vector3(0f, yc + 0.46f, 0.01f), casco);
            if (mochila)
            {
                c.Caja(Mat.Tela, new Vector3(0f, yc - 0.02f, -0.23f), new Vector3(0.34f, 0.4f, 0.2f), 0.06f);
                c.Cilindro(Mat.Cuero, new Vector3(0f, yc + 0.22f, -0.23f), 0.085f, 0.4f, Eje.X, 8);
            }
        }

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "maniqui");
            bool casco = f.Si("casco"), fusil = f.Si("fusil"), mochila = f.Si("mochila");

            if (tipo == "maniqui")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.025f, 0f), 0.34f, 0.05f, Eje.Y, 12);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Negro, new Vector3(s * 0.13f, 0.09f, 0.04f), new Vector3(0.14f, 0.12f, 0.27f), 0.04f);
                    c.Barra(Mat.Tela, new Vector3(s * 0.13f, 0.12f, 0f), new Vector3(s * 0.1f, 0.9f, 0f), 0.085f, 8);
                });
                Torso(c, 1.18f, casco, mochila);
                var hombroD = new Vector3(0.24f, 1.38f, 0f); var hombroI = new Vector3(-0.24f, 1.38f, 0f);
                if (fusil)
                {
                    c.Cable(Mat.Acento, 0.058f, 7, hombroD, new Vector3(0.31f, 1.1f, 0.02f), new Vector3(0.12f, 1.1f, 0.24f));
                    c.Cable(Mat.Acento, 0.058f, 7, hombroI, new Vector3(-0.3f, 1.15f, 0.12f), new Vector3(-0.09f, 1.22f, 0.3f));
                    Fusil(c, new Vector3(0.24f, 1.06f, 0.2f), new Vector3(-0.4f, 1.34f, 0.34f));
                }
                else
                {
                    var brazo = c.NuevoGrupo("Brazo", hombroD, Mov.Rota, Vector3.forward, 60f);
                    c.En(brazo, () => c.Cable(Mat.Acento, 0.058f, 7, hombroD, new Vector3(0.55f, 1.45f, 0f), new Vector3(0.62f, 1.75f, 0f)));
                    c.Cable(Mat.Acento, 0.058f, 7, hombroI, new Vector3(-0.34f, 1.08f, 0f), new Vector3(-0.36f, 0.82f, 0.05f));
                }
            }
            else if (tipo == "sentado")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.22f, -0.04f), new Vector3(0.6f, 0.44f, 0.44f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.24f, 0.22f, -0.04f), new Vector3(0.07f, 0.455f, 0.455f), 0.01f));
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Tela, 0.085f, 8, new Vector3(s * 0.11f, 0.52f, 0f), new Vector3(s * 0.19f, 0.56f, 0.46f), new Vector3(s * 0.21f, 0.1f, 0.54f));
                    c.Caja(Mat.Negro, new Vector3(s * 0.21f, 0.06f, 0.59f), new Vector3(0.14f, 0.12f, 0.27f), 0.04f);
                });
                Torso(c, 0.8f, casco, mochila);
                c.Simetrico(s => c.Cable(Mat.Acento, 0.056f, 7, new Vector3(s * 0.23f, 1f, 0f), new Vector3(s * 0.3f, 0.72f, 0.1f), new Vector3(s * 0.14f, 0.68f, 0.34f)));
                if (fusil) Fusil(c, new Vector3(0.42f, 0.66f, 0.3f), new Vector3(-0.48f, 0.74f, 0.4f));
            }
            else if (tipo == "silueta")
            {
                var zy = new[] { new Vector2(-0.22f, 0.12f), new Vector2(0.22f, 0.12f), new Vector2(0.2f, 0.72f), new Vector2(0.34f, 0.8f), new Vector2(0.32f, 1.34f), new Vector2(0.11f, 1.45f),
                    new Vector2(0.16f, 1.56f), new Vector2(0.15f, 1.7f), new Vector2(0.06f, 1.8f), new Vector2(-0.06f, 1.8f), new Vector2(-0.15f, 1.7f), new Vector2(-0.16f, 1.56f),
                    new Vector2(-0.11f, 1.45f), new Vector2(-0.32f, 1.34f), new Vector2(-0.34f, 0.8f), new Vector2(-0.2f, 0.72f) };
                var g = c.NuevoGrupo("Blanco", new Vector3(0f, 0.1f, 0f), Mov.Rota, Vector3.right, -80f);
                c.En(g, () =>
                {
                    c.Frente(Mat.Acento, zy, 0.05f, 0f);
                    c.Anillo(Mat.Blanco, new Vector3(0f, 1.08f, 0.022f), 0.2f, 0.022f, Eje.Z, 14, 4);
                    c.Cilindro(Mat.Negro, new Vector3(0f, 1.08f, 0.034f), 0.14f, 0.03f, Eje.Z, 14);
                    c.Cilindro(Mat.Rojo, new Vector3(0f, 1.08f, 0.046f), 0.06f, 0.026f, Eje.Z, 10);
                    if (fusil) Fusil(c, new Vector3(0.3f, 0.82f, 0.07f), new Vector3(-0.42f, 1.22f, 0.07f));
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.07f, 0f), new Vector3(0.6f, 0.14f, 0.18f), 0.03f);
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.34f, 0.035f, -0.06f), new Vector3(0.08f, 0.07f, 0.72f), 0.015f));
            }
            else if (tipo == "tanque")
            {
                c.Simetrico(s =>
                {
                    c.Perfil(Mat.Goma, new[] { new Vector2(-1.3f, 0.18f), new Vector2(-1.05f, 0f), new Vector2(1.05f, 0f), new Vector2(1.38f, 0.22f), new Vector2(1.2f, 0.46f), new Vector2(-1.22f, 0.46f) }, 0.44f, s * 0.68f, 0.82f);
                    for (int i = 0; i < 4; i++) c.Cilindro(Mat.Acento, new Vector3(s * 0.91f, 0.21f, -0.75f + i * 0.5f), 0.16f, 0.07f, Eje.X, 10);
                });
                c.Casco(Mat.Acento, 0f, (-1.25f, 1.1f, 0.4f, 0.76f, 0.3f), (-0.8f, 1.3f, 0.32f, 0.86f, 0.3f), (0.8f, 1.3f, 0.32f, 0.82f, 0.3f), (1.3f, 1.0f, 0.36f, 0.62f, 0.35f));
                c.Revolucion(Mat.Acento, new Vector3(0f, 0.8f, -0.2f), Eje.Y, 10, new Vector2(0.62f, 0f), new Vector2(0.68f, 0.18f), new Vector2(0.52f, 0.42f), new Vector2(0f, 0.52f));
                // cano inflable, caido cuando pierde presion
                var cano = c.NuevoGrupo("Cano", new Vector3(0f, 1.05f, 0.3f), Mov.Rota, Vector3.right, 22f);
                c.En(cano, () =>
                {
                    c.Revolucion(Mat.Acento, new Vector3(0f, 1.05f, 0.3f), new Vector3(0f, 0.04f, 1f), 10, new Vector2(0.15f, 0f), new Vector2(0.12f, 0.5f), new Vector2(0.135f, 0.55f), new Vector2(0.11f, 1.6f));
                    c.Cilindro(Mat.Negro, new Vector3(0f, 1.115f, 1.9f), 0.13f, 0.14f, Eje.Z, 10);
                });
                c.Cupula(Mat.Acento, new Vector3(-0.25f, 1.24f, -0.32f), 0.17f, 0.14f, 8, 3);
                c.Simetrico(s => c.Cable(Mat.Cuero, 0.012f, 5, new Vector3(s * 0.55f, 0.8f, 1.0f), new Vector3(s * 1.15f, 0.02f, 1.5f)));
            }
            else if (tipo == "camion")
            {
                c.Simetrico(s =>
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float z = i == 0 ? 0.95f : i == 1 ? -0.35f : -0.98f;
                        c.Revolucion(Mat.Goma, new Vector3(s * 0.62f, 0.32f, z), Eje.X, 10, new Vector2(0.14f, -0.13f), new Vector2(0.32f, -0.08f), new Vector2(0.32f, 0.08f), new Vector2(0.14f, 0.13f));
                        c.Cilindro(Mat.Gris, new Vector3(s * 0.75f, 0.32f, z), 0.12f, 0.04f, Eje.X, 8);
                    }
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.46f, 0f), new Vector3(1.0f, 0.2f, 2.6f), 0.08f);
                // cabina y capo en una sola silueta, apoyada en el chasis
                c.Perfil(Mat.Acento, new[] { new Vector2(0.55f, 0.52f), new Vector2(1.5f, 0.52f), new Vector2(1.66f, 0.66f), new Vector2(1.66f, 0.94f), new Vector2(1.4f, 1.06f), new Vector2(1.22f, 1.52f), new Vector2(1.06f, 1.62f), new Vector2(0.66f, 1.62f), new Vector2(0.55f, 1.48f) }, 1.24f, 0f, 0.9f);
                c.Caja(Mat.Negro, new Vector3(0f, 1.29f, 1.325f), new Vector3(0.94f, 0.36f, 0.04f), 0f, new Vector3(-21f, 0f, 0f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.6f, 1.66f), new Vector3(1.26f, 0.14f, 0.12f), 0.04f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Negro, new Vector3(s * 0.595f, 1.27f, 0.88f), new Vector3(0.04f, 0.32f, 0.42f), 0f);
                    c.Cilindro(Mat.Amarillo, new Vector3(s * 0.4f, 0.82f, 1.67f), 0.08f, 0.03f, Eje.Z, 8);
                });
                c.Frente(Mat.Tela, new[] { new Vector2(-0.68f, 0.58f), new Vector2(0.68f, 0.58f), new Vector2(0.68f, 1.3f), new Vector2(0.45f, 1.62f), new Vector2(-0.45f, 1.62f), new Vector2(-0.68f, 1.3f) }, 1.7f, -0.5f, 0.94f);
                for (int i = 0; i < 3; i++) c.Caja(Mat.Cuero, new Vector3(0f, 1.63f, -1.1f + i * 0.6f), new Vector3(0.92f, 0.03f, 0.09f), 0f);
            }
            else if (tipo == "canon")
            {
                c.Simetrico(s =>
                {
                    c.Revolucion(Mat.Goma, new Vector3(s * 0.7f, 0.42f, 0f), Eje.X, 12, new Vector2(0.2f, -0.14f), new Vector2(0.42f, -0.08f), new Vector2(0.42f, 0.08f), new Vector2(0.2f, 0.14f));
                    c.Cilindro(Mat.Acento, new Vector3(s * 0.84f, 0.42f, 0f), 0.16f, 0.05f, Eje.X, 10);
                    c.Barra(Mat.Acento, new Vector3(s * 0.18f, 0.42f, -0.1f), new Vector3(s * 0.75f, 0.11f, -1.5f), 0.11f, 8);
                });
                c.Barra(Mat.MetalOscuro, new Vector3(-0.7f, 0.42f, 0f), new Vector3(0.7f, 0.42f, 0f), 0.07f, 8);
                c.Frente(Mat.Acento, new[] { new Vector2(-0.56f, 0.34f), new Vector2(0.56f, 0.34f), new Vector2(0.56f, 1.0f), new Vector2(0.2f, 1.18f), new Vector2(-0.2f, 1.18f), new Vector2(-0.56f, 1.0f) }, 0.16f, 0.24f, 0.88f);
                var tubo = c.NuevoGrupo("Cano", new Vector3(0f, 0.7f, 0f), Mov.Rota, Vector3.right, 25f);
                c.En(tubo, () =>
                {
                    var d = new Vector3(0f, 0.42f, 1f).normalized;
                    var a = new Vector3(0f, 0.6f, -0.4f);
                    c.Revolucion(Mat.Acento, a, d, 10, new Vector2(0.21f, 0f), new Vector2(0.16f, 0.6f), new Vector2(0.14f, 2.0f), new Vector2(0.18f, 2.02f), new Vector2(0.18f, 2.2f));
                    c.Cilindro(Mat.Negro, a + d * 2.21f, 0.11f, 0.02f, Eje.Z, 8);
                });
                c.Cable(Mat.Negro, 0.035f, 6, new Vector3(0.18f, 0.3f, -0.4f), new Vector3(0.55f, 0.05f, -0.8f), new Vector3(1.0f, 0.1f, -0.7f));
                c.Caja(Mat.Amarillo, new Vector3(1.12f, 0.11f, -0.68f), new Vector3(0.3f, 0.22f, 0.22f), 0.06f);
            }
            else if (tipo == "cabeza")
            {
                // casco y cara sobre un palo que asoma detras de unos sacos
                for (int k = 0; k < 2; k++)
                    for (int i = 0; i < 3 - k; i++)
                        c.Caja(Mat.Tela, new Vector3(-0.42f + i * 0.42f + k * 0.21f, 0.11f + k * 0.2f, 0.16f), new Vector3(0.44f, 0.22f, 0.3f), 0.085f, new Vector3(0f, c.Rango(-7f, 7f), 0f));
                var g = c.NuevoGrupo("Palo", new Vector3(0f, 0.1f, -0.1f), Mov.Desliza, Vector3.up, 0.28f);
                c.En(g, () =>
                {
                    c.Barra(Mat.Madera, new Vector3(0f, 0f, -0.1f), new Vector3(0f, 0.68f, -0.1f), 0.04f, 7);
                    c.Barra(Mat.Madera, new Vector3(-0.24f, 0.46f, -0.1f), new Vector3(0.24f, 0.46f, -0.1f), 0.03f, 6);
                    c.Caja(Mat.Acento, new Vector3(0f, 0.46f, -0.1f), new Vector3(0.34f, 0.16f, 0.14f), 0.045f);
                    Cabeza(c, new Vector3(0f, 0.76f, -0.1f), casco);
                });
                if (fusil) Fusil(c, new Vector3(0.3f, 0.5f, -0.14f), new Vector3(0.36f, 0.62f, 0.66f));
            }
            else if (tipo == "holograma")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.08f, 0f), 0.42f, 0.16f, Eje.Y, 12);
                c.Anillo(Mat.Acento, new Vector3(0f, 0.16f, 0f), 0.34f, 0.07f, Eje.Y, 14, 5);
                c.Cupula(Mat.LuzCian, new Vector3(0f, 0.16f, 0f), 0.14f, 0.09f, 12, 3);
                c.Repetir(3, i =>
                {
                    var d = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 1f);
                    c.Cable(Mat.Acento, 0.035f, 6, d * 0.34f + new Vector3(0f, 0.14f, 0f), d * 0.52f + new Vector3(0f, 0.34f, 0f), d * 0.4f + new Vector3(0f, 0.55f, 0f));
                    c.Esfera(Mat.LuzCian, d * 0.4f + new Vector3(0f, 0.58f, 0f), 0.055f, 8, 4);
                });
                // figura proyectada: rodajas de luz con forma de soldado
                var fig = c.NuevoGrupo("Figura", new Vector3(0f, 0.3f, 0f), Mov.Giro, Vector3.up, 0.15f);
                c.En(fig, () =>
                {
                    float[] an = { 0.2f, 0.2f, 0.22f, 0.24f, 0.3f, 0.4f, 0.48f, 0.5f, 0.16f, 0.24f, 0.26f, 0.16f };
                    for (int i = 0; i < an.Length; i++) c.Caja(Mat.LuzCian, new Vector3(0f, 0.34f + i * 0.12f, 0f), new Vector3(an[i], 0.055f, an[i] < 0.3f && i > 7 ? an[i] : 0.18f), 0.02f);
                });
            }
            else if (tipo == "fantoche")
            {
                // muneco tubular de ventilador
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.18f, 0f), new Vector3(0.6f, 0.36f, 0.6f), 0.09f);
                c.Cilindro(Mat.Negro, new Vector3(0f, 0.18f, 0.305f), 0.14f, 0.02f, Eje.Z, 10);
                c.Repetir(3, i => c.Caja(Mat.Acero, new Vector3(0f, 0.18f, 0.32f), new Vector3(0.26f, 0.025f, 0.01f), 0f, new Vector3(0f, 0f, i * 60f)));
                var g = c.NuevoGrupo("Cuerpo2", new Vector3(0f, 0.36f, 0f), Mov.Rota, Vector3.forward, 25f);
                c.En(g, () =>
                {
                    c.Cable(Mat.Acento, 0.17f, 8, new Vector3(0f, 0.36f, 0f), new Vector3(-0.1f, 0.95f, 0f), new Vector3(0.1f, 1.55f, 0f), new Vector3(-0.02f, 2.0f, 0f));
                    c.Esfera(Mat.Acento, new Vector3(-0.03f, 2.14f, 0f), 0.23f, 10, 6);
                    c.Simetrico(s => c.Esfera(Mat.Blanco, new Vector3(-0.03f + s * 0.09f, 2.19f, 0.2f), 0.055f, 6, 3));
                    c.Caja(Mat.Negro, new Vector3(-0.03f, 2.06f, 0.215f), new Vector3(0.16f, 0.04f, 0.03f), 0f);
                    c.Cable(Mat.Acento, 0.075f, 6, new Vector3(0.05f, 1.55f, 0f), new Vector3(0.55f, 1.62f, 0f), new Vector3(0.75f, 2.05f, 0f));
                    c.Cable(Mat.Acento, 0.075f, 6, new Vector3(0.02f, 1.45f, 0f), new Vector3(-0.5f, 1.35f, 0f), new Vector3(-0.78f, 1.0f, 0f));
                    c.Repetir(3, i => c.Barra(Mat.Amarillo, new Vector3(-0.03f, 2.3f, 0f), new Vector3(-0.18f + i * 0.15f, 2.55f, 0f), 0.022f, 5));
                });
            }
            else // espantajo
            {
                c.Cono(Mat.MaderaOscura, new Vector3(0f, 0.06f, 0f), 0.24f, 0.14f, 0.12f, Eje.Y, 9);
                c.Barra(Mat.Madera, new Vector3(0f, 0f, 0f), new Vector3(0f, 1.55f, 0f), 0.05f, 7);
                c.Barra(Mat.Madera, new Vector3(-0.72f, 1.3f, 0f), new Vector3(0.72f, 1.3f, 0f), 0.038f, 7);
                c.Frente(Mat.Acento, new[] { new Vector2(-0.16f, 0.72f), new Vector2(-0.05f, 0.84f), new Vector2(0.06f, 0.68f), new Vector2(0.22f, 0.8f), new Vector2(0.2f, 1.22f), new Vector2(0.6f, 1.2f), new Vector2(0.6f, 1.4f),
                    new Vector2(-0.6f, 1.4f), new Vector2(-0.6f, 1.2f), new Vector2(-0.2f, 1.22f) }, 0.18f, 0f, 0.93f);
                c.Simetrico(s => c.Repetir(3, i => c.Barra(Mat.Amarillo, new Vector3(s * 0.57f, 1.29f, 0f), new Vector3(s * 0.77f, 1.18f + i * 0.09f, 0.02f), 0.016f, 5)));
                c.Esfera(Mat.Arena, new Vector3(0f, 1.57f, 0f), 0.16f, 10, 6);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.06f, 1.6f, 0.15f), new Vector3(0.045f, 0.045f, 0.02f), 0f));
                c.Cilindro(Mat.Cuero, new Vector3(0f, 1.69f, 0f), 0.28f, 0.035f, Eje.Y, 12);
                c.Cono(Mat.Cuero, new Vector3(0f, 1.82f, 0f), 0.16f, 0.11f, 0.23f, Eje.Y, 10);
            }

            if (f.Si("parlante"))
            {
                var p = new Vector3(0.62f, 0.55f, 0f);
                c.Barra(Mat.MetalOscuro, new Vector3(p.x, 0f, p.z), p, 0.03f, 6);
                c.Cilindro(Mat.MetalOscuro, new Vector3(p.x, 0.025f, 0f), 0.16f, 0.05f, Eje.Y, 8);
                c.Revolucion(Mat.Naranja, p, Vector3.forward, 10, new Vector2(0.05f, -0.08f), new Vector2(0.2f, 0.18f), new Vector2(0.17f, 0.18f), new Vector2(0f, 0.02f));
            }

            var senal = c.NuevoGrupo("Emisor", new Vector3(-0.45f, 0.1f, 0.2f), Mov.Muestra);
            c.En(senal, () => c.Esfera(Mat.LuzRoja, new Vector3(-0.45f, 0.12f, 0.2f), 0.06f, 8, 4));
        }
    }
}
