using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Bombas y compresores. E: tipo(centrifuga|tanque_h|tanque_v|manual|balancin|motobomba|pozo|remolque|bateria), base(patin|ruedas|hormigon|patas), salida(codo|manguera|brida|ninguna), manometros(0..3), extra.
    [FamiliaMil("bombas_y_compresores", "mecanismos")]
    public sealed class Familia_BombasYCompresores : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "centrifuga");
            int man = f.Entero("manometros", 1);
            switch (tipo)
            {
                case "tanque_h": TanqueH(f, c, man); break;
                case "tanque_v": TanqueV(f, c, man); break;
                case "manual": Manual(f, c); break;
                case "balancin": Balancin(f, c); break;
                case "motobomba": Motobomba(f, c, man); break;
                case "pozo": Pozo(f, c, man); break;
                case "remolque": Remolque(f, c, man); break;
                case "bateria": Bateria(f, c, man); break;
                default: Centrifuga(f, c, man); break;
            }
        }

        void Manometro(ConstructorDePieza c, Vector3 p, float r = 0.08f)
        {
            c.Barra(Mat.Laton, p + V(0f, -r - 0.09f, 0f), p, 0.018f, 6);
            c.Cilindro(Mat.MetalOscuro, p, r, 0.05f, Eje.Z, 10);
            c.Cilindro(Mat.Blanco, p + V(0f, 0f, 0.028f), r * 0.75f, 0.008f, Eje.Z, 10);
            c.Caja(Mat.Rojo, p + V(r * 0.2f, r * 0.2f, 0.036f), V(0.012f, r * 0.8f, 0.005f), 0f, V(0f, 0f, -45f));
        }

        void Motor(ConstructorDePieza c, Vector3 p, float r, float largo, Mat m, int aletas = 5, int lados = 12)
        {
            c.Cilindro(m, p, r, largo, Eje.Z, lados);
            for (int i = 0; i < aletas; i++) c.Cilindro(Mat.MetalOscuro, p + V(0f, 0f, -largo * 0.32f + i * largo * 0.6f / (aletas - 1)), r * 1.12f, largo * 0.045f, Eje.Z, lados);
            c.Caja(Mat.MetalOscuro, p + V(0f, r + 0.05f, 0f), V(r * 0.9f, 0.1f, largo * 0.35f), 0.02f);
            c.Caja(Mat.MetalOscuro, p + V(0f, -r, 0f), V(r * 1.5f, r * 0.5f, largo * 0.6f), 0.02f);
        }

        void Patin(ConstructorDePieza c, float an, float largo)
        {
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * an * 0.45f, 0.05f, 0f), V(0.1f, 0.1f, largo), 0.02f));
            for (int i = -1; i <= 1; i++) c.Caja(Mat.MetalOscuro, V(0f, 0.08f, i * largo * 0.4f), V(an, 0.05f, 0.09f), 0.01f);
        }

        void Centrifuga(FichaDePieza f, ConstructorDePieza c, int man)
        {
            Patin(c, 0.7f, 1.4f);
            float y = 0.45f;
            Piloto(c, V(0f, y + 0.35f, -0.3f));
            Motor(c, V(0f, y, -0.3f), 0.23f, 0.6f, Mat.Acento);
            c.Cilindro(Mat.Gris, V(0f, y, -0.66f), 0.25f, 0.14f, Eje.Z, 12);
            var eje = c.NuevoGrupo("Acople", V(0f, y, 0.08f), Mov.Giro, Vector3.forward, 6f);
            c.En(eje, () => { c.Cilindro(Mat.Amarillo, V(0f, y, 0.08f), 0.1f, 0.14f, Eje.Z, 8); c.Caja(Mat.Negro, V(0f, y, 0.08f), V(0.23f, 0.04f, 0.08f)); });
            // caracol y bocas
            c.Cilindro(Mat.Acento, V(0f, y + 0.02f, 0.3f), 0.34f, 0.22f, Eje.Z, 16);
            c.Cilindro(Mat.Gris, V(0f, y, 0.44f), 0.2f, 0.06f, Eje.Z, 14);
            c.Cilindro(Mat.Gris, V(0f, y, 0.6f), 0.11f, 0.3f, Eje.Z, 12);
            c.Tubo(Mat.MetalOscuro, V(0f, y, 0.77f), 0.18f, 0.09f, 0.07f, Eje.Z, 12);
            c.Barra(Mat.Gris, V(0.24f, y + 0.15f, 0.3f), V(0.24f, y + 0.62f, 0.3f), 0.1f, 12);
            c.Cilindro(Mat.MetalOscuro, V(0.24f, y + 0.64f, 0.3f), 0.17f, 0.07f, Eje.Y, 12);
            c.Caja(Mat.MetalOscuro, V(0f, 0.14f, 0.3f), V(0.3f, 0.12f, 0.2f), 0.02f);
            if (man > 0) Manometro(c, V(-0.18f, y + 0.55f, 0.32f), 0.09f);
            Volante(c, V(0.24f, y + 0.47f, 0.46f), 0.12f);
            c.Barra(Mat.Metal, V(0.24f, y + 0.47f, 0.3f), V(0.24f, y + 0.47f, 0.46f), 0.025f, 6);
        }

        // piloto de marcha: se enciende al activar (el giro y la llave casi no se notan quietos)
        void Piloto(ConstructorDePieza c, Vector3 p)
        {
            c.Cilindro(Mat.MetalOscuro, p, 0.055f, 0.04f, Eje.Y, 8);
            var l = c.NuevoGrupo("Piloto", p, Mov.Muestra);
            c.En(l, () => c.Cupula(Mat.LuzVerde, p + V(0f, 0.02f, 0f), 0.05f, 0.07f, 8, 3));
        }

        void Volante(ConstructorDePieza c, Vector3 p, float r)
        {
            var v = c.NuevoGrupo("Llave", p, Mov.Rota, Vector3.forward, 270f);
            c.En(v, () => { c.Anillo(Mat.Rojo, p, r, 0.035f, Eje.Z, 12, 5); c.Caja(Mat.Rojo, p, V(r * 2f, 0.025f, 0.02f)); c.Caja(Mat.Rojo, p, V(0.025f, r * 2f, 0.02f)); });
        }

        void TanqueH(FichaDePieza f, ConstructorDePieza c, int man)
        {
            float y = 0.45f, r = 0.28f;
            Piloto(c, V(0f, y + r + 0.48f, -0.28f));
            c.Revolucion(Mat.Acento, V(0f, y, 0f), Eje.Z, 14, new Vector2(0f, -0.82f), new Vector2(r * 0.7f, -0.78f), new Vector2(r, -0.65f), new Vector2(r, 0.65f), new Vector2(r * 0.7f, 0.78f), new Vector2(0f, 0.82f));
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.17f, 0.12f, -0.5f), V(0.07f, 0.24f, 0.1f), 0.015f));
            c.Simetrico(s => c.Cilindro(Mat.Goma, V(s * 0.24f, 0.12f, 0.5f), 0.12f, 0.08f, Eje.X, 9));
            c.Simetrico(s => c.Barra(Mat.Metal, V(s * 0.2f, 0.12f, 0.5f), V(s * 0.12f, 0.25f, 0.5f), 0.025f, 6));
            c.Cable(Mat.Metal, 0.028f, 5, V(-0.2f, y, -0.75f), V(-0.2f, 0.95f, -1.02f), V(0.2f, 0.95f, -1.02f), V(0.2f, y, -0.75f));
            c.Caja(Mat.MetalOscuro, V(0f, y + r + 0.02f, 0f), V(0.4f, 0.05f, 1.05f), 0.01f);
            Motor(c, V(0f, y + r + 0.22f, -0.28f), 0.14f, 0.36f, Mat.Gris, 3, 10);
            // cabezal de pistones en V
            c.Caja(Mat.MetalOscuro, V(0f, y + r + 0.14f, 0.3f), V(0.22f, 0.2f, 0.24f), 0.04f);
            c.Simetrico(s =>
            {
                for (int i = 0; i < 3; i++) c.Caja(Mat.Acero, V(s * (0.07f + i * 0.045f), y + r + 0.28f + i * 0.07f, 0.3f), V(0.16f, 0.025f, 0.2f), 0f, V(0f, 0f, -s * 32f));
                c.Barra(Mat.MetalOscuro, V(s * 0.05f, y + r + 0.22f, 0.3f), V(s * 0.19f, y + r + 0.45f, 0.3f), 0.055f, 8);
            });
            var pol = c.NuevoGrupo("Polea", V(0.24f, y + r + 0.18f, 0.3f), Mov.Giro, Vector3.right, 4f);
            c.En(pol, () => { var p = V(0.24f, y + r + 0.18f, 0.3f); c.Anillo(Mat.Amarillo, p, 0.17f, 0.045f, Eje.X, 12, 4); c.Caja(Mat.Amarillo, p, V(0.02f, 0.34f, 0.035f)); c.Caja(Mat.Amarillo, p, V(0.02f, 0.035f, 0.34f)); });
            c.Cable(Mat.Laton, 0.022f, 6, V(0f, y + r + 0.5f, 0.3f), V(-0.2f, y + r + 0.45f, 0.55f), V(-0.2f, y + 0.1f, 0.68f));
            if (man > 0) Manometro(c, V(-0.14f, y + r + 0.16f, 0.62f));
            if (man > 1) Manometro(c, V(0.14f, y + r + 0.16f, 0.62f), 0.065f);
        }

        void TanqueV(FichaDePieza f, ConstructorDePieza c, int man)
        {
            float r = 0.36f;
            Piloto(c, V(-0.16f, 2.1f, 0f));
            c.Revolucion(Mat.Acento, V(0f, 0f, 0f), Eje.Y, 14, new Vector2(0f, 0.2f), new Vector2(r * 0.75f, 0.24f), new Vector2(r, 0.38f), new Vector2(r, 1.42f), new Vector2(r * 0.75f, 1.56f), new Vector2(0f, 1.62f));
            c.Repetir(3, i => { float g = i * 2.0944f + 0.5f; var d = V(Mathf.Cos(g), 0f, Mathf.Sin(g)); c.Barra(Mat.MetalOscuro, d * 0.34f + V(0f, 0.02f, 0f), d * 0.24f + V(0f, 0.45f, 0f), 0.04f, 6); });
            c.Anillo(Mat.MetalOscuro, V(0f, 0.5f, 0f), r, 0.04f, Eje.Y, 14, 3);
            c.Anillo(Mat.MetalOscuro, V(0f, 1.3f, 0f), r, 0.04f, Eje.Y, 14, 3);
            c.Caja(Mat.MetalOscuro, V(0f, 1.67f, 0f), V(0.6f, 0.07f, 0.4f), 0.02f);
            Motor(c, V(-0.16f, 1.86f, 0f), 0.12f, 0.34f, Mat.Gris, 3, 10);
            c.Cilindro(Mat.MetalOscuro, V(0.17f, 1.82f, 0f), 0.11f, 0.24f, Eje.Y, 10);
            for (int i = 0; i < 4; i++) c.Cilindro(Mat.Acero, V(0.17f, 1.95f + i * 0.05f, 0f), 0.14f, 0.022f, Eje.Y, 10);
            var v = c.NuevoGrupo("Ventilador", V(0.17f, 1.85f, 0.2f), Mov.Giro, Vector3.forward, 5f);
            c.En(v, () => c.Repetir(4, i => c.Caja(Mat.Amarillo, V(0.17f, 1.85f, 0.2f) + Quaternion.Euler(0f, 0f, i * 90f) * V(0f, 0.1f, 0f), V(0.07f, 0.18f, 0.015f), 0f, V(0f, 0f, i * 90f))));
            c.Cable(Mat.Laton, 0.025f, 5, V(0.17f, 2.12f, 0f), V(0.46f, 2.05f, 0f), V(0.46f, 0.7f, 0f), V(0.34f, 0.6f, 0f));
            if (man > 0) Manometro(c, V(-0.1f, 1.05f, r + 0.03f), 0.1f);
            if (man > 1) Manometro(c, V(0.14f, 0.92f, r + 0.02f), 0.07f);
            c.Cable(Mat.Negro, 0.03f, 5, V(0f, 0.55f, r), V(0.05f, 0.4f, 0.55f), V(0.22f, 0.04f, 0.6f), V(0.45f, 0.04f, 0.4f));
            c.Caja(Mat.Rojo, V(0f, 0.6f, r + 0.02f), V(0.12f, 0.1f, 0.06f), 0.02f);
        }

        void Manual(FichaDePieza f, ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.07f, 0.1f), V(0.9f, 0.14f, 1.1f), 0.03f);
            c.Revolucion(Mat.Acento, V(0f, 0f, -0.15f), Eje.Y, 12, new Vector2(0.18f, 0.14f), new Vector2(0.18f, 0.2f), new Vector2(0.09f, 0.26f), new Vector2(0.09f, 0.68f), new Vector2(0.14f, 0.72f), new Vector2(0.14f, 1.14f), new Vector2(0.17f, 1.16f), new Vector2(0.17f, 1.22f), new Vector2(0f, 1.27f));
            c.Cable(Mat.Acento, 0.06f, 8, V(0f, 0.95f, -0.05f), V(0f, 1.0f, 0.22f), V(0f, 0.86f, 0.34f));
            c.Caja(Mat.MetalOscuro, V(0f, 1.28f, -0.18f), V(0.08f, 0.14f, 0.1f), 0.02f);
            var piv = V(0f, 1.34f, -0.2f);
            var man = c.NuevoGrupo("Manija", piv, Mov.Rota, Vector3.right, 38f);
            c.En(man, () =>
            {
                c.Barra(Mat.MetalOscuro, V(0f, 1.3f, -0.05f), V(0f, 1.62f, -0.72f), 0.03f, 8);
                c.Barra(Mat.Madera, V(0f, 1.6f, -0.68f), V(0f, 1.72f, -0.93f), 0.045f, 8);
                c.Barra(Mat.Metal, V(0f, 1.3f, -0.05f), V(0f, 1.18f, -0.1f), 0.022f, 6);
            });
            // balde bajo el pico
            c.Revolucion(Mat.Acero, V(0f, 0f, 0.36f), Eje.Y, 12, new Vector2(0f, 0.15f), new Vector2(0.15f, 0.15f), new Vector2(0.21f, 0.48f), new Vector2(0.19f, 0.48f), new Vector2(0.14f, 0.19f), new Vector2(0f, 0.19f));
            c.Anillo(Mat.MetalOscuro, V(0f, 0.47f, 0.36f), 0.21f, 0.025f, Eje.Y, 14, 4);
            var agua = c.NuevoGrupo("Agua", V(0f, 0.86f, 0.34f), Mov.Muestra);
            c.En(agua, () => { c.Cono(Mat.Vidrio, V(0f, 0.65f, 0.36f), 0.06f, 0.035f, 0.42f, Eje.Y, 8); c.Cilindro(Mat.Vidrio, V(0f, 0.42f, 0.36f), 0.18f, 0.02f, Eje.Y, 12); });
        }

        void Balancin(FichaDePieza f, ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.08f, 0f), V(1.1f, 0.16f, 3.2f), 0.04f);
            float yp = 1.75f;
            c.Simetrico(s => { c.Barra(Mat.Acento, V(s * 0.4f, 0.16f, 0.45f), V(s * 0.1f, yp, 0f), 0.06f, 6); c.Barra(Mat.Acento, V(s * 0.4f, 0.16f, -0.45f), V(s * 0.1f, yp, 0f), 0.06f, 6); });
            c.Cilindro(Mat.MetalOscuro, V(0f, yp, 0f), 0.08f, 0.36f, Eje.X, 10);
            var viga = c.NuevoGrupo("Viga", V(0f, yp, 0f), Mov.Rota, Vector3.right, 14f);
            c.En(viga, () =>
            {
                c.Caja(Mat.Acento, V(0f, yp + 0.14f, 0.05f), V(0.16f, 0.2f, 2.2f), 0.03f);
                c.Perfil(Mat.Acento, new[] { new Vector2(1.05f, yp - 0.3f), new Vector2(1.25f, yp - 0.22f), new Vector2(1.42f, yp + 0.05f), new Vector2(1.42f, yp + 0.3f), new Vector2(1.25f, yp + 0.52f), new Vector2(1.0f, yp + 0.3f), new Vector2(1.05f, yp + 0.05f) }, 0.2f, 0f, 0.93f);
                c.Cilindro(Mat.MetalOscuro, V(0f, yp + 0.14f, -1.05f), 0.14f, 0.3f, Eje.X, 10);
                c.Cable(Mat.Acero, 0.018f, 5, V(0f, yp + 0.1f, 1.43f), V(0f, 0.75f, 1.43f));
            });
            c.Cilindro(Mat.MetalOscuro, V(0f, 0.34f, 1.43f), 0.14f, 0.36f, Eje.Y, 10);
            c.Cilindro(Mat.Gris, V(0f, 0.66f, 1.43f), 0.05f, 0.3f, Eje.Y, 8);
            c.Cable(Mat.Gris, 0.06f, 8, V(0f, 0.35f, 1.43f), V(0.5f, 0.35f, 1.43f), V(0.5f, 0.2f, 1.0f));
            c.Caja(Mat.Gris, V(0f, 0.42f, -0.95f), V(0.55f, 0.52f, 0.55f), 0.08f);
            c.Simetrico(s =>
            {
                var p = V(s * 0.34f, 0.6f, -0.9f);
                var g = c.NuevoGrupo(s < 0 ? "ContrapesoI" : "ContrapesoD", p, Mov.Giro, Vector3.right, 0.4f);
                c.En(g, () => { c.Cilindro(Mat.MetalOscuro, p, 0.12f, 0.08f, Eje.X, 10); c.Caja(Mat.Amarillo, p + V(0f, -0.18f, 0f), V(0.08f, 0.45f, 0.24f), 0.05f); });
                c.Barra(Mat.Metal, V(s * 0.36f, 0.25f, -0.9f), V(s * 0.12f, yp + 0.1f, -0.95f), 0.028f, 6);
            });
        }

        void Motobomba(FichaDePieza f, ConstructorDePieza c, int man)
        {
            c.Simetrico(s => c.Cable(Mat.Amarillo, 0.03f, 6, V(s * 0.3f, 0.05f, -0.45f), V(s * 0.3f, 0.05f, 0.4f), V(s * 0.3f, 0.72f, 0.4f), V(s * 0.3f, 0.72f, -0.45f), V(s * 0.3f, 0.05f, -0.45f)));
            for (int i = -1; i <= 1; i += 2) { c.Barra(Mat.Amarillo, V(-0.3f, 0.72f, i * 0.42f), V(0.3f, 0.72f, i * 0.42f), 0.03f, 6); c.Barra(Mat.Amarillo, V(-0.3f, 0.07f, i * 0.3f), V(0.3f, 0.07f, i * 0.3f), 0.03f, 6); }
            c.Caja(Mat.MetalOscuro, V(0f, 0.25f, -0.15f), V(0.36f, 0.3f, 0.4f), 0.07f);
            c.Caja(Mat.Acento, V(0f, 0.54f, -0.18f), V(0.46f, 0.2f, 0.45f), 0.08f);
            c.Cilindro(Mat.Negro, V(0f, 0.66f, -0.25f), 0.06f, 0.06f, Eje.Y, 10);
            c.Cilindro(Mat.Gris, V(0f, 0.3f, 0.2f), 0.18f, 0.2f, Eje.Z, 12);
            c.Cilindro(Mat.Negro, V(0.22f, 0.3f, -0.15f), 0.09f, 0.1f, Eje.X, 10);
            c.Barra(Mat.MetalOscuro, V(0f, 0.34f, 0.2f), V(0f, 0.58f, 0.2f), 0.06f, 8);
            c.Cable(Mat.Negro, 0.065f, 8, V(0f, 0.28f, 0.3f), V(0f, 0.22f, 0.6f), V(-0.22f, 0.07f, 0.82f), V(-0.62f, 0.07f, 0.78f));
            c.Cable(Mat.Rojo, 0.05f, 8, V(0f, 0.58f, 0.2f), V(0.25f, 0.62f, 0.3f), V(0.48f, 0.05f, 0.4f), V(0.62f, 0.05f, 0.1f));
            c.Cilindro(Mat.Metal, V(-0.68f, 0.09f, 0.78f), 0.09f, 0.16f, Eje.X, 10);
            if (man > 0) Manometro(c, V(0.16f, 0.62f, 0.14f), 0.065f);
            Piloto(c, V(-0.14f, 0.65f, -0.1f));
        }

        void Pozo(FichaDePieza f, ConstructorDePieza c, int man)
        {
            c.Tubo(Mat.Hormigon, V(0f, 0.25f, 0f), 0.72f, 0.54f, 0.5f, Eje.Y, 16);
            c.Cilindro(Mat.Negro, V(0f, 0.03f, 0f), 0.54f, 0.06f, Eje.Y, 16);
            c.Cilindro(Mat.Vidrio, V(0f, 0.2f, 0f), 0.53f, 0.02f, Eje.Y, 16);
            c.Repetir(3, i => { float g = i * 2.0944f - 0.5236f; var d = V(Mathf.Cos(g), 0f, Mathf.Sin(g)); c.Barra(Mat.MetalOscuro, d * 0.85f + V(0f, 0.03f, 0f), V(0f, 2.1f, 0f), 0.045f, 6); });
            c.Cilindro(Mat.Acero, V(0f, 1.82f, 0f), 0.13f, 0.06f, Eje.Z, 12);
            c.Barra(Mat.Negro, V(0.12f, 1.82f, 0f), V(0.12f, 0.75f, 0f), 0.012f, 5);
            var bomba = c.NuevoGrupo("Bomba", V(0.12f, 0.6f, 0f), Mov.Desliza, Vector3.down, 0.4f);
            c.En(bomba, () =>
            {
                c.Cilindro(Mat.Acento, V(0.12f, 0.62f, 0f), 0.14f, 0.34f, Eje.Y, 12);
                c.Cilindro(Mat.Acero, V(0.12f, 0.42f, 0f), 0.15f, 0.08f, Eje.Y, 12);
                c.Cupula(Mat.MetalOscuro, V(0.12f, 0.78f, 0f), 0.14f, 0.1f, 10, 3);
                c.Barra(Mat.Negro, V(0.12f, 0.85f, 0f), V(0.12f, 1.3f, 0f), 0.012f, 5);
            });
            c.Cable(Mat.Azul, 0.05f, 8, V(-0.15f, 0.2f, 0f), V(-0.15f, 0.9f, 0f), V(-0.8f, 0.9f, 0.1f), V(-0.95f, 0.05f, 0.3f));
            c.Caja(Mat.Gris, V(0.9f, 0.6f, 0.2f), V(0.28f, 0.38f, 0.18f), 0.03f);
            c.Barra(Mat.MetalOscuro, V(0.9f, 0f, 0.2f), V(0.9f, 0.45f, 0.2f), 0.035f, 6);
            c.Caja(Mat.LuzVerde, V(0.9f, 0.7f, 0.3f), V(0.06f, 0.05f, 0.02f));
            if (man > 0) Manometro(c, V(-0.55f, 1.1f, 0.08f));
        }

        void Remolque(FichaDePieza f, ConstructorDePieza c, int man)
        {
            c.Caja(Mat.MetalOscuro, V(0f, 0.42f, 0f), V(1.0f, 0.1f, 1.7f), 0.02f);
            c.Casco(Mat.Acento, 0f, (-0.85f, 0.95f, 0.47f, 1.15f, 0.2f), (-0.65f, 1.1f, 0.47f, 1.35f, 0.18f), (0.65f, 1.1f, 0.47f, 1.35f, 0.18f), (0.85f, 0.95f, 0.47f, 1.15f, 0.2f));
            c.Simetrico(s => c.Rueda(s < 0 ? "RuedaI" : "RuedaD", V(s * 0.66f, 0.3f, -0.15f), 0.3f, 0.18f, Mat.Goma, Mat.Acero, 12));
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 0.66f, 0.66f, -0.15f), V(0.24f, 0.05f, 0.7f), 0.01f));
            c.Simetrico(s => c.Barra(Mat.MetalOscuro, V(s * 0.35f, 0.42f, 0.8f), V(0f, 0.42f, 1.5f), 0.04f, 6));
            c.Anillo(Mat.Metal, V(0f, 0.42f, 1.58f), 0.08f, 0.04f, Eje.Y, 10, 5);
            c.Barra(Mat.Metal, V(0f, 0f, 1.3f), V(0f, 0.42f, 1.3f), 0.035f, 6);
            c.Cilindro(Mat.MetalOscuro, V(0.25f, 1.42f, -0.4f), 0.07f, 0.22f, Eje.Y, 10);
            c.Cilindro(Mat.Negro, V(0.25f, 1.54f, -0.4f), 0.1f, 0.04f, Eje.Y, 10);
            for (int i = 0; i < 5; i++) c.Caja(Mat.Negro, V(0.565f, 0.65f + i * 0.12f, -0.35f), V(0.02f, 0.05f, 0.45f));
            var tapa = c.NuevoGrupo("Puerta", V(-0.57f, 1.2f, 0f), Mov.Rota, Vector3.forward, -100f);
            c.En(tapa, () => { c.Caja(Mat.Acento, V(-0.575f, 0.88f, 0f), V(0.04f, 0.62f, 0.9f), 0.015f); c.Caja(Mat.Negro, V(-0.605f, 0.68f, 0f), V(0.02f, 0.05f, 0.16f)); });
            c.Caja(Mat.MetalOscuro, V(-0.545f, 0.85f, 0f), V(0.02f, 0.55f, 0.8f));
            c.Caja(Mat.Gris, V(0f, 0.9f, 0.87f), V(0.6f, 0.4f, 0.04f), 0.01f);
            if (man > 0) Manometro(c, V(-0.14f, 0.98f, 0.9f), 0.09f);
            if (man > 1) Manometro(c, V(0.14f, 0.98f, 0.9f), 0.09f);
            c.Cable(Mat.Amarillo, 0.035f, 6, V(0.15f, 0.72f, 0.9f), V(0.3f, 0.5f, 1.1f), V(0.6f, 0.05f, 1.0f), V(0.85f, 0.05f, 0.6f));
        }

        void Bateria(FichaDePieza f, ConstructorDePieza c, int man)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.08f, 0f), V(1.9f, 0.16f, 0.9f), 0.03f);
            c.Barra(Mat.Gris, V(-0.95f, 0.34f, 0.25f), V(0.95f, 0.34f, 0.25f), 0.1f, 10);
            c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, V(s * 0.95f, 0.34f, 0.25f), 0.16f, 0.07f, Eje.X, 10));
            c.Barra(Mat.Azul, V(-0.8f, 1.35f, 0.25f), V(0.8f, 1.35f, 0.25f), 0.07f, 10);
            for (int i = -1; i <= 1; i++)
            {
                float x = i * 0.55f;
                c.Cilindro(Mat.MetalOscuro, V(x, 0.24f, -0.12f), 0.19f, 0.16f, Eje.Y, 10);
                c.Cilindro(Mat.Acero, V(x, 0.55f, -0.12f), 0.12f, 0.5f, Eje.Y, 10);
                c.Cilindro(Mat.Acento, V(x, 0.98f, -0.12f), 0.16f, 0.36f, Eje.Y, 10);
                c.Cupula(Mat.MetalOscuro, V(x, 1.16f, -0.12f), 0.16f, 0.09f, 10, 2);
                c.Barra(Mat.Gris, V(x, 0.34f, -0.1f), V(x, 0.34f, 0.25f), 0.06f, 8);
                c.Barra(Mat.Azul, V(x, 0.7f, -0.05f), V(x, 0.7f, 0.25f), 0.045f, 6);
                c.Barra(Mat.Azul, V(x, 0.7f, 0.25f), V(x, 1.35f, 0.25f), 0.045f, 6);
                c.Caja(Mat.Rojo, V(x, 1.0f, 0.33f), V(0.2f, 0.035f, 0.035f));
                var l = c.NuevoGrupo("Luz" + (i + 1), V(x, 1.29f, -0.12f), Mov.Muestra);
                c.En(l, () => c.Esfera(Mat.LuzVerde, V(x, 1.28f, -0.12f), 0.045f, 8, 4));
            }
            if (man > 0) Manometro(c, V(-0.78f, 1.58f, 0.25f), 0.09f);
            if (man > 1) Manometro(c, V(0.78f, 1.58f, 0.25f), 0.09f);
        }
    }
}
