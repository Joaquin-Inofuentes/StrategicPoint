using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lectores, teclados y escaneres. E: montaje(pedestal|muro|atril|poste|arco|mostrador|columna|consola|cuello), lector(tarjeta|teclado|mano|retina|arco|pistola|portero|llaves|autoservicio).
    [FamiliaMil("teclados_y_lectores", "mecanismos")]
    public sealed class Familia_TecladosYLectores : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            switch (f.Texto("lector", "tarjeta"))
            {
                case "teclado": Teclado(c); break;
                case "mano": Mano(c); break;
                case "retina": Retina(c); break;
                case "arco": Arco(c); break;
                case "pistola": Pistola(c); break;
                case "portero": Portero(c); break;
                case "llaves": Llaves(c); break;
                case "cuello": Cuello(c); break;
                default: Tarjeta(c); break;
            }
        }

        // Testigo: rojo siempre, verde encima al activarse.
        void Testigo(ConstructorDePieza c, Vector3 p, float r, string n = "Luz")
        {
            c.Esfera(Mat.LuzRoja, p, r, 8, 4);
            var g = c.NuevoGrupo(n, p, Mov.Muestra);
            c.En(g, () => c.Esfera(Mat.LuzVerde, p, r * 1.25f, 8, 4));
        }

        // Teclado de 3x4 sobre una placa vertical en z.
        void Teclas(ConstructorDePieza c, Vector3 centro, float paso, Vector3 giro = default)
        {
            var q = Quaternion.Euler(giro);
            for (int fila = 0; fila < 4; fila++)
                for (int col = 0; col < 3; col++)
                {
                    var m = fila == 3 && col == 0 ? Mat.Rojo : fila == 3 && col == 2 ? Mat.Verde : Mat.Blanco;
                    c.Caja(m, centro + q * V((col - 1) * paso, (1.5f - fila) * paso, 0.012f), V(paso * 0.7f, paso * 0.66f, paso * 0.45f), 0f, giro);
                }
        }

        void Tarjeta(ConstructorDePieza c)
        {
            c.Cilindro(Mat.MetalOscuro, V(0f, 0.03f, 0f), 0.24f, 0.06f, Eje.Y, 14);
            c.Cilindro(Mat.Acero, V(0f, 0.55f, 0f), 0.05f, 1.0f, Eje.Y, 10);
            c.Perfil(Mat.Acento, new[] { new Vector2(-0.1f, 1.0f), new Vector2(0.14f, 1.0f), new Vector2(0.14f, 1.2f), new Vector2(0.03f, 1.42f), new Vector2(-0.1f, 1.42f) }, 0.34f, 0f, 0.93f);
            c.Caja(Mat.Negro, V(0.04f, 1.11f, 0.145f), V(0.2f, 0.1f, 0.014f));
            c.Caja(Mat.Acero, V(0.04f, 1.11f, 0.165f), V(0.17f, 0.016f, 0.025f));
            c.Caja(Mat.LuzCian, V(0f, 1.315f, 0.092f), V(0.22f, 0.13f, 0.012f), 0f, V(-27f, 0f, 0f));
            Testigo(c, V(-0.11f, 1.11f, 0.15f), 0.026f);
            var t = c.NuevoGrupo("TarjetaG", V(0.04f, 1.11f, 0.2f), Mov.Desliza, Vector3.back, 0.09f);
            c.En(t, () => { c.Caja(Mat.Amarillo, V(0.04f, 1.11f, 0.26f), V(0.13f, 0.01f, 0.18f), 0.003f); c.Caja(Mat.Negro, V(0.04f, 1.117f, 0.3f), V(0.13f, 0.004f, 0.03f)); });
        }

        void Muro(ConstructorDePieza c, float an, float al, Mat m = Mat.Hormigon)
        {
            c.Caja(m, V(0f, al * 0.5f, -0.1f), V(an, al, 0.16f), 0.025f);
        }

        void Teclado(ConstructorDePieza c)
        {
            Muro(c, 0.8f, 1.7f);
            c.Caja(Mat.Acento, V(0f, 1.2f, 0.01f), V(0.4f, 0.62f, 0.08f), 0.02f);
            c.Caja(Mat.Negro, V(0f, 1.39f, 0.055f), V(0.3f, 0.13f, 0.012f));
            for (int i = 0; i < 4; i++) c.Caja(Mat.LuzAmbar, V(-0.09f + i * 0.06f, 1.39f, 0.065f), V(0.035f, 0.05f, 0.006f));
            Teclas(c, V(0f, 1.12f, 0.055f), 0.09f);
            c.Cuna(Mat.MetalOscuro, V(0f, 1.57f, 0.09f), V(0.48f, 0.09f, 0.2f));
            Testigo(c, V(0.14f, 1.49f, 0.06f), 0.022f);
            c.Cable(Mat.MetalOscuro, 0.022f, 6, V(0f, 0.9f, 0f), V(0f, 0.6f, 0f), V(0.3f, 0.45f, 0f), V(0.3f, 0.02f, 0f));
        }

        void Mano(ConstructorDePieza c)
        {
            c.Caja(Mat.MetalOscuro, V(0f, 0.04f, 0f), V(0.6f, 0.08f, 0.5f), 0.02f);
            c.Perfil(Mat.Acento, new[] { new Vector2(-0.18f, 0.08f), new Vector2(0.18f, 0.08f), new Vector2(0.1f, 0.85f), new Vector2(-0.14f, 0.85f) }, 0.34f, 0f, 0.9f);
            var giro = V(28f, 0f, 0f); var q = Quaternion.Euler(giro); var o = V(0f, 0.98f, 0f);
            c.Caja(Mat.Acento, o, V(0.66f, 0.13f, 0.56f), 0.04f, giro);
            c.Caja(Mat.Negro, o + q * V(0f, 0.07f, 0f), V(0.52f, 0.015f, 0.44f), 0f, giro);
            void Palma(Mat m, float alto)
            {
                c.Caja(m, o + q * V(0f, alto, 0.06f), V(0.17f, 0.012f, 0.15f), 0f, giro);
                for (int i = 0; i < 4; i++) c.Caja(m, o + q * V(-0.064f + i * 0.043f, alto, -0.08f - (i == 1 || i == 2 ? 0.02f : 0f)), V(0.03f, 0.012f, 0.13f), 0f, giro);
                c.Caja(m, o + q * V(0.12f, alto, 0.06f), V(0.11f, 0.012f, 0.038f), 0f, V(28f, 25f, 0f));
            }
            c.En(c.NuevoGrupo("ManoOff", o, Mov.Oculta), () => Palma(Mat.LuzCian, 0.082f));
            c.En(c.NuevoGrupo("ManoOn", o, Mov.Muestra), () => Palma(Mat.LuzVerde, 0.084f));
            c.Barra(Mat.Acero, V(0.3f, 0.98f, -0.2f), V(0.3f, 1.4f, -0.3f), 0.022f, 6);
            c.Caja(Mat.MetalOscuro, V(0.3f, 1.43f, -0.3f), V(0.14f, 0.09f, 0.08f), 0.02f);
            Testigo(c, V(0.3f, 1.43f, -0.25f), 0.025f);
        }

        void Retina(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.07f, 0f), V(0.55f, 0.14f, 0.55f), 0.035f);
            c.Caja(Mat.MetalOscuro, V(0f, 0.75f, -0.08f), V(0.14f, 1.3f, 0.14f), 0.03f);
            c.Caja(Mat.Acento, V(0f, 1.52f, -0.02f), V(0.44f, 0.3f, 0.32f), 0.09f);
            c.Simetrico(s => { c.Tubo(Mat.Negro, V(s * 0.1f, 1.53f, 0.19f), 0.078f, 0.05f, 0.12f, Eje.Z, 12); c.Cilindro(Mat.Vidrio, V(s * 0.1f, 1.53f, 0.15f), 0.05f, 0.02f, Eje.Z, 10); });
            c.Caja(Mat.Goma, V(0f, 1.34f, 0.17f), V(0.26f, 0.05f, 0.14f), 0.018f);
            var lente = c.NuevoGrupo("Haz", V(0f, 1.53f, 0.2f), Mov.Muestra);
            c.En(lente, () => c.Simetrico(s => c.Cilindro(Mat.LuzRoja, V(s * 0.1f, 1.53f, 0.17f), 0.035f, 0.02f, Eje.Z, 8)));
            c.Cilindro(Mat.MetalOscuro, V(0f, 1.73f, -0.04f), 0.05f, 0.1f, Eje.Y, 8);
            Testigo(c, V(0f, 1.81f, -0.04f), 0.05f);
            c.Caja(Mat.LuzCian, V(0f, 1.0f, 0f), V(0.09f, 0.22f, 0.02f));
        }

        void Arco(ConstructorDePieza c)
        {
            var alarma = c.NuevoGrupo("Alarma", V(0f, 1.1f, 0f), Mov.Muestra);
            c.Simetrico(s =>
            {
                c.Caja(Mat.Acento, V(s * 0.6f, 1.1f, 0f), V(0.18f, 2.2f, 0.46f), 0.05f);
                c.Caja(Mat.MetalOscuro, V(s * 0.6f, 0.04f, 0f), V(0.3f, 0.08f, 0.66f), 0.02f);
                for (int i = 0; i < 4; i++)
                {
                    float y = 0.45f + i * 0.45f;
                    c.Caja(Mat.Negro, V(s * 0.505f, y, 0f), V(0.012f, 0.3f, 0.3f));
                    c.En(alarma, () => c.Caja(Mat.LuzRoja, V(s * 0.495f, y, 0f), V(0.012f, 0.22f, 0.24f)));
                }
            });
            c.Caja(Mat.Acento, V(0f, 2.3f, 0f), V(1.4f, 0.24f, 0.5f), 0.07f);
            c.Caja(Mat.Negro, V(0f, 2.3f, 0.255f), V(0.6f, 0.13f, 0.012f));
            for (int i = -2; i <= 2; i++) c.Caja(Mat.LuzVerde, V(i * 0.1f, 2.3f, 0.265f), V(0.06f, 0.06f, 0.008f));
            Testigo(c, V(0f, 2.45f, 0.1f), 0.07f);
            c.Caja(Mat.Goma, V(0f, 0.015f, 0f), V(0.9f, 0.03f, 0.66f), 0.008f);
        }

        void Pistola(ConstructorDePieza c)
        {
            c.Caja(Mat.Madera, V(0f, 0.92f, 0f), V(1.2f, 0.08f, 0.6f), 0.02f);
            c.Caja(Mat.Acento, V(0f, 0.45f, -0.04f), V(1.1f, 0.86f, 0.46f), 0.03f);
            c.Caja(Mat.MetalOscuro, V(0f, 0.04f, 0f), V(1.14f, 0.08f, 0.52f), 0.015f);
            c.Cilindro(Mat.MetalOscuro, V(-0.3f, 0.98f, 0.08f), 0.11f, 0.05f, Eje.Y, 10);
            c.Barra(Mat.Metal, V(-0.3f, 0.98f, 0.08f), V(-0.3f, 1.15f, 0.04f), 0.025f, 6);
            var arma = c.NuevoGrupo("Escaner", V(-0.3f, 1.2f, 0.05f), Mov.Rota, Vector3.right, 25f);
            c.En(arma, () =>
            {
                c.Caja(Mat.Negro, V(-0.3f, 1.2f, 0.02f), V(0.09f, 0.22f, 0.09f), 0.03f, V(18f, 0f, 0f));
                c.Casco(Mat.Amarillo, -0.3f, (-0.06f, 0.12f, 1.27f, 1.39f, 0.3f), (0.1f, 0.14f, 1.27f, 1.42f, 0.25f), (0.22f, 0.17f, 1.25f, 1.42f, 0.2f));
                c.Caja(Mat.LuzRoja, V(-0.3f, 1.335f, 0.225f), V(0.13f, 0.1f, 0.012f));
            });
            var haz = c.NuevoGrupo("Haz", V(-0.3f, 1.3f, 0.25f), Mov.Muestra);
            c.En(haz, () => c.Caja(Mat.LuzRoja, V(-0.3f, 1.14f, 0.34f), V(0.16f, 0.008f, 0.26f), 0f, V(55f, 0f, 0f)));
            c.Cable(Mat.Negro, 0.012f, 5, V(-0.3f, 1.09f, -0.01f), V(-0.12f, 0.97f, -0.06f), V(0.08f, 0.97f, 0.02f), V(0.26f, 1.02f, -0.1f));
            c.Barra(Mat.Metal, V(0.34f, 0.96f, -0.14f), V(0.34f, 1.15f, -0.14f), 0.03f, 8);
            c.Caja(Mat.MetalOscuro, V(0.34f, 1.3f, -0.12f), V(0.42f, 0.3f, 0.05f), 0.015f, V(-12f, 0f, 0f));
            c.Caja(Mat.LuzCian, V(0.34f, 1.3f, -0.088f), V(0.36f, 0.24f, 0.008f), 0f, V(-12f, 0f, 0f));
            c.Caja(Mat.Blanco, V(0.2f, 0.99f, 0.15f), V(0.2f, 0.07f, 0.14f), 0.015f);
        }

        void Portero(ConstructorDePieza c)
        {
            c.Caja(Mat.Acento, V(0f, 0.72f, 0f), V(0.46f, 1.44f, 0.36f), 0.03f);
            for (int i = 0; i < 6; i++) c.Caja(Mat.MaderaOscura, V(0f, 0.2f + i * 0.21f, 0f), V(0.47f, 0.018f, 0.37f));
            c.Cuna(Mat.MetalOscuro, V(0f, 1.62f, 0.03f), V(0.66f, 0.14f, 0.56f));
            c.Caja(Mat.MetalOscuro, V(0f, 1.49f, 0f), V(0.5f, 0.12f, 0.4f), 0.02f);
            c.Caja(Mat.Acero, V(0f, 1.11f, 0.195f), V(0.26f, 0.5f, 0.03f), 0.01f);
            c.Cilindro(Mat.Negro, V(0f, 1.28f, 0.215f), 0.055f, 0.03f, Eje.Z, 12);
            c.Cupula(Mat.Vidrio, V(0f, 1.28f, 0.235f), 0.028f, 0.02f, 8, 2);
            for (int i = 0; i < 4; i++) c.Caja(Mat.Negro, V(0f, 1.18f - i * 0.035f, 0.212f), V(0.17f, 0.016f, 0.008f));
            var boton = c.NuevoGrupo("Boton", V(0f, 0.95f, 0.22f), Mov.Desliza, Vector3.back, 0.02f);
            c.En(boton, () => c.Cilindro(Mat.Laton, V(0f, 0.95f, 0.23f), 0.05f, 0.045f, Eje.Z, 12));
            Testigo(c, V(0f, 1.03f, 0.215f), 0.02f);
        }

        void Llaves(ConstructorDePieza c)
        {
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.6f, 0.4f, -0.05f), V(0.12f, 0.8f, 0.5f), 0.03f));
            c.Perfil(Mat.Acento, new[] { new Vector2(-0.35f, 0.72f), new Vector2(0.35f, 0.72f), new Vector2(0.35f, 0.86f), new Vector2(-0.12f, 1.02f), new Vector2(-0.35f, 1.02f) }, 1.5f, 0f, 0.97f);
            c.Caja(Mat.Acento, V(0f, 1.16f, -0.29f), V(1.1f, 0.3f, 0.12f), 0.03f);
            c.Caja(Mat.LuzAmbar, V(0f, 1.16f, -0.225f), V(0.5f, 0.14f, 0.012f));
            var giro = V(18.8f, 0f, 0f); var q = Quaternion.Euler(giro);
            c.Simetrico(s =>
            {
                var p = V(s * 0.52f, 0.95f, 0.1f);
                c.Cilindro(Mat.Acero, p, 0.085f, 0.05f, Eje.Y, 12);
                var llave = c.NuevoGrupo(s < 0 ? "LlaveI" : "LlaveD", p, Mov.Rota, Vector3.up, 90f);
                c.En(llave, () => { c.Cilindro(Mat.Laton, p + V(0f, 0.08f, 0f), 0.022f, 0.12f, Eje.Y, 8); c.Caja(Mat.Rojo, p + V(0f, 0.17f, 0f), V(0.14f, 0.08f, 0.03f), 0.012f); });
                Testigo(c, V(s * 0.3f, 1.18f, -0.22f), 0.035f, s < 0 ? "LuzI" : "LuzD");
            });
            for (int i = -2; i <= 2; i++) c.Caja(i == 0 ? Mat.Rojo : Mat.Blanco, V(i * 0.12f, 0.945f, 0.1f), V(0.07f, 0.04f, 0.09f), 0.01f, giro);
        }

        void Cuello(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.08f, 0f), V(0.7f, 0.16f, 1.1f), 0.05f);
            c.Simetrico(s => c.Cilindro(Mat.Amarillo, V(0f, 0.42f, s * 0.42f), 0.07f, 0.55f, Eje.Y, 10));
            c.Cable(Mat.MetalOscuro, 0.06f, 8, V(0f, 0.16f, 0f), V(0f, 1.15f, 0f), V(0f, 1.45f, 0.14f), V(0f, 1.45f, 0.42f));
            c.Caja(Mat.Acento, V(0f, 1.35f, 0.56f), V(0.38f, 0.5f, 0.2f), 0.07f);
            c.Caja(Mat.LuzCian, V(0f, 1.5f, 0.665f), V(0.26f, 0.09f, 0.012f));
            Teclas(c, V(0f, 1.3f, 0.66f), 0.062f);
            c.Caja(Mat.Negro, V(0f, 1.145f, 0.662f), V(0.2f, 0.022f, 0.012f));
            Testigo(c, V(0f, 1.63f, 0.56f), 0.04f);
        }
    }
}
