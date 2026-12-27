using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Puentes y rampas moviles (estructura). E: tipo(levadizo|basculante|rampa|muelle|pontones|elevador|giratorio|pasarela|colgante), y accesorios.
    [FamiliaMil("puentes_y_rampas", "mecanismos")]
    public sealed class Familia_PuentesYRampas : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            switch (f.Texto("tipo", "levadizo"))
            {
                case "basculante": Basculante(c); break;
                case "rampa": Rampa(c); break;
                case "muelle": Muelle(c); break;
                case "pontones": Pontones(c); break;
                case "elevador": Elevador(c); break;
                case "giratorio": Giratorio(c); break;
                case "pasarela": Pasarela(c); break;
                case "colgante": Colgante(c); break;
                default: Levadizo(c); break;
            }
        }

        // Tablero de tablones transversales entre z0 y z1 (cara superior en y).
        void Tablones(ConstructorDePieza c, Mat m, float an, float y, float z0, float z1, int n, float x = 0f)
        {
            float paso = (z1 - z0) / n;
            for (int i = 0; i < n; i++) c.Caja(m, V(x, y - 0.07f + (i % 2) * 0.008f, z0 + (i + 0.5f) * paso), V(an, 0.12f, paso * 0.9f), 0.015f);
        }

        void Baranda(ConstructorDePieza c, Mat m, float x, float y, float z0, float z1, int postes, float alto = 0.9f)
        {
            for (int i = 0; i < postes; i++) c.Caja(m, V(x, y + alto * 0.5f, Mathf.Lerp(z0, z1, i / (float)(postes - 1))), V(0.09f, alto, 0.09f), 0.015f);
            c.Barra(m, V(x, y + alto, z0), V(x, y + alto, z1), 0.05f, 6);
            c.Barra(m, V(x, y + alto * 0.55f, z0), V(x, y + alto * 0.55f, z1), 0.03f, 6);
        }

        void Levadizo(ConstructorDePieza c)
        {
            // porton de piedra atras
            c.Simetrico(s =>
            {
                c.Caja(Mat.Hormigon, V(s * 2.1f, 2.5f, -0.6f), V(1.2f, 5f, 1.2f), 0.1f);
                c.Caja(Mat.Gris, V(s * 2.1f, 5.1f, -0.6f), V(1.45f, 0.25f, 1.45f), 0.05f);
                for (int i = -1; i <= 1; i += 2) for (int k = -1; k <= 1; k += 2) c.Caja(Mat.Hormigon, V(s * 2.1f + i * 0.5f, 5.45f, -0.6f + k * 0.5f), V(0.35f, 0.45f, 0.35f), 0.04f);
                c.Caja(Mat.Negro, V(s * 2.1f, 3.4f, 0.01f), V(0.18f, 0.8f, 0.04f));
                c.Caja(Mat.Gris, V(s * 2.1f, 0.3f, -0.55f), V(1.4f, 0.6f, 1.4f), 0.08f);
            });
            c.Caja(Mat.Hormigon, V(0f, 4.4f, -0.6f), V(3.0f, 1.0f, 0.9f), 0.08f);
            c.Caja(Mat.Acento, V(0f, 4.4f, -0.13f), V(1.0f, 0.6f, 0.08f), 0.03f);
            c.Caja(Mat.Hormigon, V(0f, 0.15f, 4.7f), V(3.2f, 0.3f, 0.7f), 0.05f);
            var bis = V(0f, 0.3f, 0f);
            var tab = c.NuevoGrupo("Tablero", bis, Mov.Rota, Vector3.right, -75f);
            c.En(tab, () =>
            {
                Tablones(c, Mat.Madera, 2.8f, 0.42f, 0.05f, 4.5f, 13);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, V(s * 1.42f, 0.34f, 2.28f), V(0.16f, 0.24f, 4.5f), 0.03f));
                c.Simetrico(s => c.Anillo(Mat.Metal, V(s * 1.42f, 0.55f, 4.25f), 0.12f, 0.05f, Eje.X, 10, 4));
                c.Cilindro(Mat.Metal, bis, 0.1f, 3.1f, Eje.X, 10);
            });
            var cad = c.NuevoGrupo("Cadenas", V(0f, 4.4f, 0f), Mov.Oculta);
            c.En(cad, () => c.Simetrico(s =>
            {
                var a = V(s * 1.42f, 4.2f, 0.02f); var b = V(s * 1.42f, 0.55f, 4.25f);
                for (int i = 0; i < 18; i++) c.Anillo(Mat.MetalOscuro, Vector3.Lerp(a, b, (i + 0.5f) / 18f), 0.12f, 0.045f, i % 2 == 0 ? Eje.X : Eje.Z, 8, 3);
                c.Barra(Mat.MetalOscuro, a, b, 0.025f, 4);
            }));
        }

        void Basculante(ConstructorDePieza c)
        {
            c.Simetrico(s =>
            {
                c.Caja(Mat.Hormigon, V(0f, 0.8f, s * 5f), V(3.6f, 1.6f, 1.8f), 0.12f);
                c.Caja(Mat.Gris, V(0f, 1.63f, s * 5.35f), V(3.4f, 0.1f, 1.1f), 0.02f);
                var bis = V(0f, 1.6f, s * 4.2f);
                var hoja = c.NuevoGrupo(s < 0 ? "HojaSur" : "HojaNorte", bis, Mov.Rota, Vector3.right, s * 65f);
                c.En(hoja, () =>
                {
                    c.Caja(Mat.MetalOscuro, V(0f, 1.62f, s * 2.12f), V(3.0f, 0.14f, 4.16f), 0.03f);
                    c.Simetrico(t =>
                    {
                        c.Perfil(Mat.Acento, new[] { new Vector2(s * 4.4f, 1.6f), new Vector2(s * 4.4f, 0.85f), new Vector2(s * 3.4f, 0.95f), new Vector2(s * 0.05f, 1.4f), new Vector2(s * 0.05f, 1.6f) }, 0.18f, t * 1.3f);
                        Baranda(c, Mat.Acento, t * 1.45f, 1.68f, s * 0.15f, s * 4.1f, 6, 0.8f);
                    });
                    for (int i = 0; i < 5; i++) c.Caja(Mat.Amarillo, V(-1.2f + i * 0.6f, 1.71f, s * 0.3f), V(0.3f, 0.03f, 0.3f));
                    c.Cilindro(Mat.Metal, bis, 0.16f, 3.3f, Eje.X, 10);
                });
            });
            // cabina de control
            c.Caja(Mat.Hormigon, V(2.4f, 0.8f, 5f), V(1.2f, 1.6f, 1.3f), 0.08f);
            c.Caja(Mat.Blanco, V(2.4f, 2.2f, 5f), V(1.0f, 1.2f, 1.1f), 0.06f);
            c.Caja(Mat.Vidrio, V(2.4f, 2.4f, 4.43f), V(0.75f, 0.5f, 0.04f));
            c.Caja(Mat.Vidrio, V(1.88f, 2.4f, 5f), V(0.04f, 0.5f, 0.8f));
            c.Caja(Mat.Rojo, V(2.4f, 2.92f, 5f), V(1.3f, 0.2f, 1.4f), 0.07f);
        }

        void Rampa(ConstructorDePieza c)
        {
            c.Caja(Mat.MetalOscuro, V(0f, 0.08f, 0f), V(2.9f, 0.16f, 4.4f), 0.04f);
            var bis = V(0f, 0.3f, -2.1f);
            c.Simetrico(s => c.Caja(Mat.Gris, V(s * 1.2f, 0.25f, -2.1f), V(0.35f, 0.3f, 0.4f), 0.06f));
            var tab = c.NuevoGrupo("Rampa", bis, Mov.Rota, Vector3.right, -28f);
            c.En(tab, () =>
            {
                c.Caja(Mat.Acero, V(0f, 0.38f, 0.05f), V(2.6f, 0.16f, 4.3f), 0.04f);
                for (int i = 0; i < 11; i++) c.Caja(Mat.Metal, V(0f, 0.475f, -1.7f + i * 0.36f), V(2.3f, 0.04f, 0.08f), 0.01f);
                c.Simetrico(s => { c.Caja(Mat.Acento, V(s * 1.38f, 0.45f, 0.05f), V(0.18f, 0.34f, 4.35f), 0.05f); for (int i = 0; i < 6; i++) c.Caja(Mat.Negro, V(s * 1.475f, 0.45f, -1.7f + i * 0.72f), V(0.012f, 0.24f, 0.22f)); });
                c.Cuna(Mat.Amarillo, V(0f, 0.4f, 2.4f), V(2.6f, 0.14f, 0.45f));
                c.Cilindro(Mat.Metal, bis, 0.11f, 3.0f, Eje.X, 10);
            });
            c.Simetrico(s =>
            {
                c.Cilindro(Mat.Gris, V(s * 0.85f, 0.22f, 1.2f), 0.17f, 0.14f, Eje.Y, 10);
                // vastagos extendidos: aparecen junto con la rampa levantada
                var p = c.NuevoGrupo(s < 0 ? "PistonI" : "PistonD", V(s * 0.85f, 0.2f, 1.2f), Mov.Muestra);
                c.En(p, () => { c.Cilindro(Mat.Gris, V(s * 0.85f, 0.65f, 1.2f), 0.13f, 0.8f, Eje.Y, 8); c.Cilindro(Mat.Blanco, V(s * 0.85f, 1.45f, 1.2f), 0.09f, 0.9f, Eje.Y, 8); });
            });
            c.Caja(Mat.Acento, V(1.8f, 0.55f, -1.4f), V(0.4f, 0.9f, 0.5f), 0.08f);
            c.Caja(Mat.LuzAmbar, V(1.8f, 1.06f, -1.4f), V(0.14f, 0.12f, 0.14f), 0.03f);
            c.Cable(Mat.Negro, 0.04f, 6, V(1.6f, 0.3f, -1.4f), V(1.45f, 0.18f, -0.6f), V(0.9f, 0.18f, 1.0f));
        }

        void Muelle(ConstructorDePieza c)
        {
            float z0 = -3.5f, z1 = 3.5f, y1 = 1.5f;
            Vector3 P(float x, float t) => V(x, Mathf.Lerp(0.1f, y1, t), Mathf.Lerp(z0, z1, t));
            float ang = -Mathf.Atan2(y1 - 0.1f, z1 - z0) * Mathf.Rad2Deg;
            float largo = Mathf.Sqrt((z1 - z0) * (z1 - z0) + (y1 - 0.1f) * (y1 - 0.1f));
            c.Caja(Mat.MetalOscuro, P(0f, 0.5f), V(2.1f, 0.1f, largo), 0.02f, V(ang, 0f, 0f));
            for (int i = 0; i < 16; i++) c.Caja(Mat.Acero, P(0f, (i + 0.5f) / 16f) + V(0f, 0.07f, 0f), V(2.0f, 0.05f, 0.12f), 0f, V(ang, 0f, 0f));
            c.Simetrico(s =>
            {
                c.Barra(Mat.Acento, P(s * 1.14f, 0f), P(s * 1.14f, 1f), 0.11f, 6);
                for (int i = 0; i <= 5; i++) c.Barra(Mat.Acento, P(s * 1.14f, i / 5f), P(s * 1.14f, i / 5f) + V(0f, 1f, 0f), 0.04f, 6);
                c.Barra(Mat.Acento, P(s * 1.14f, 0f) + V(0f, 1f, 0f), P(s * 1.14f, 1f) + V(0f, 1f, 0f), 0.055f, 6);
                c.Rueda(s < 0 ? "RuedaI" : "RuedaD", V(s * 1.38f, 0.42f, 1.0f), 0.42f, 0.28f, Mat.Goma, Mat.Amarillo, 12);
                c.Barra(Mat.MetalOscuro, V(s * 0.9f, 0f, 3.1f), P(s * 0.9f, 0.93f), 0.08f, 6);
                c.Caja(Mat.MetalOscuro, V(s * 0.9f, 0.04f, 3.1f), V(0.35f, 0.08f, 0.35f), 0.02f);
                c.Barra(Mat.MetalOscuro, V(s * 0.9f, 0.3f, 3.1f), P(s * 0.9f, 0.6f), 0.045f, 6);
            });
            c.Barra(Mat.Metal, V(-1.3f, 0.42f, 1.0f), V(1.3f, 0.42f, 1.0f), 0.07f, 8);
            var labio = V(0f, y1 + 0.04f, z1);
            var g = c.NuevoGrupo("Labio", labio, Mov.Rota, Vector3.right, 85f);
            c.En(g, () => { c.Caja(Mat.Amarillo, labio + V(0f, 0f, 0.32f), V(2.0f, 0.08f, 0.62f), 0.02f); c.Cilindro(Mat.Metal, labio, 0.07f, 2.2f, Eje.X, 8); });
        }

        void Pontones(ConstructorDePieza c)
        {
            for (int i = 0; i < 4; i++)
            {
                float z = -4.2f + i * 2.8f;
                c.Casco(Mat.Acento, 0f, (z - 0.8f, 3.6f, 0.2f, 0.65f, 0.3f), (z - 0.5f, 4.4f, 0f, 0.65f, 0.3f), (z + 0.5f, 4.4f, 0f, 0.65f, 0.3f), (z + 0.8f, 3.6f, 0.2f, 0.65f, 0.3f));
                c.Simetrico(s => { c.Cilindro(Mat.MetalOscuro, V(s * 1.95f, 0.72f, z - 0.3f), 0.07f, 0.2f, Eje.Y, 8); c.Cilindro(Mat.MetalOscuro, V(s * 1.95f, 0.72f, z + 0.3f), 0.07f, 0.2f, Eje.Y, 8); });
            }
            Tablones(c, Mat.Madera, 2.6f, 0.9f, -5.3f, 5.3f, 28);
            c.Simetrico(s => c.Caja(Mat.MaderaOscura, V(s * 0.8f, 0.71f, 0f), V(0.2f, 0.12f, 10.6f), 0.02f));
            c.Simetrico(s => Baranda(c, Mat.MetalOscuro, s * 1.25f, 0.9f, -5.2f, 5.2f, 7, 0.75f));
            var r = c.NuevoGrupo("Acceso", V(0f, 0.85f, 5.3f), Mov.Rota, Vector3.right, -40f);
            c.En(r, () => { c.Caja(Mat.Acero, V(0f, 0.8f, 6.0f), V(2.5f, 0.1f, 1.45f), 0.02f, V(6f, 0f, 0f)); for (int i = 0; i < 4; i++) c.Caja(Mat.Amarillo, V(0f, 0.865f - i * 0.033f, 5.55f + i * 0.3f), V(2.4f, 0.04f, 0.07f)); });
        }

        void Elevador(ConstructorDePieza c)
        {
            c.Simetrico(t =>
            {
                float z = t * 4.3f;
                c.Caja(Mat.Hormigon, V(0f, 0.6f, t * 5.2f), V(3.4f, 1.2f, 1.8f), 0.1f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Hormigon, V(s * 1.85f, 0.4f, z), V(0.7f, 0.8f, 0.9f), 0.08f);
                    c.Simetrico(u => c.Barra(Mat.Acento, V(s * 1.85f + u * 0.22f, 0.8f, z), V(s * 1.85f + u * 0.22f, 7f, z), 0.08f, 4));
                    for (int i = 0; i < 6; i++) c.Barra(Mat.Acento, V(s * 1.85f - 0.22f, 0.8f + i, z), V(s * 1.85f + 0.22f, 1.8f + i, z), 0.035f, 4);
                    c.Cilindro(Mat.MetalOscuro, V(s * 1.85f, 7.2f, z), 0.3f, 0.2f, Eje.X, 10);
                    c.Barra(Mat.Negro, V(s * 1.55f, 7.2f, z), V(s * 1.55f, 1.4f, z), 0.025f, 4);
                });
                c.Caja(Mat.Acento, V(0f, 7.0f, z), V(4.2f, 0.25f, 0.25f), 0.04f);
            });
            var tab = c.NuevoGrupo("Tramo", V(0f, 1.2f, 0f), Mov.Desliza, Vector3.up, 4.2f);
            c.En(tab, () =>
            {
                c.Caja(Mat.MetalOscuro, V(0f, 1.1f, 0f), V(2.9f, 0.2f, 8.4f), 0.04f);
                c.Caja(Mat.Gris, V(0f, 1.23f, 0f), V(2.5f, 0.08f, 8.4f), 0.01f);
                for (int i = 0; i < 6; i++) c.Caja(Mat.Amarillo, V(0f, 1.28f, -3.5f + i * 1.4f), V(0.12f, 0.02f, 0.7f));
                c.Simetrico(s => Baranda(c, Mat.Rojo, s * 1.38f, 1.2f, -4.0f, 4.0f, 7, 0.7f));
            });
        }

        void Giratorio(ConstructorDePieza c)
        {
            c.Cilindro(Mat.Hormigon, V(0f, 0.7f, 0f), 1.5f, 1.4f, Eje.Y, 16);
            c.Cilindro(Mat.Gris, V(0f, 1.45f, 0f), 1.2f, 0.14f, Eje.Y, 16);
            c.Simetrico(t => { c.Caja(Mat.Hormigon, V(0f, 0.95f, t * 6.4f), V(3.2f, 1.9f, 1.2f), 0.1f); });
            var g = c.NuevoGrupo("Tramo", V(0f, 1.6f, 0f), Mov.Rota, Vector3.up, 90f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.MetalOscuro, V(0f, 1.6f, 0f), 1.0f, 0.18f, Eje.Y, 14);
                c.Caja(Mat.Madera, V(0f, 1.82f, 0f), V(2.6f, 0.16f, 11.5f), 0.04f);
                for (int i = 0; i < 17; i++) c.Caja(Mat.MaderaOscura, V(0f, 1.91f, -5.4f + i * 0.675f), V(2.3f, 0.025f, 0.06f));
                c.Simetrico(s =>
                {
                    float x = s * 1.4f;
                    var nudos = new[] { V(x, 1.85f, -5.6f), V(x, 2.9f, -3.6f), V(x, 3.4f, -1.2f), V(x, 3.4f, 1.2f), V(x, 2.9f, 3.6f), V(x, 1.85f, 5.6f) };
                    for (int i = 0; i + 1 < nudos.Length; i++) c.Barra(Mat.Acento, nudos[i], nudos[i + 1], 0.11f, 6);
                    c.Barra(Mat.Acento, V(x, 1.85f, -5.7f), V(x, 1.85f, 5.7f), 0.12f, 6);
                    for (int i = 1; i < 5; i++) { c.Barra(Mat.Acento, nudos[i], V(x, 1.85f, nudos[i].z), 0.06f, 4); if (i < 4) c.Barra(Mat.Acento, nudos[i], V(x, 1.85f, nudos[i + 1].z), 0.05f, 4); }
                });
                c.Barra(Mat.Acento, V(-1.4f, 3.4f, -1.2f), V(1.4f, 3.4f, -1.2f), 0.07f, 6);
                c.Barra(Mat.Acento, V(-1.4f, 3.4f, 1.2f), V(1.4f, 3.4f, 1.2f), 0.07f, 6);
                c.Esfera(Mat.LuzAmbar, V(0f, 3.55f, 1.2f), 0.12f, 8, 4);
            });
        }

        void Pasarela(ConstructorDePieza c)
        {
            float h = 2.6f;
            c.Simetrico(s => c.Simetrico(t => c.Caja(Mat.Acento, V(s * 0.9f, h * 0.5f, -1.5f + t * 0.9f), V(0.16f, h, 0.16f), 0.03f)));
            c.Simetrico(s => { c.Barra(Mat.Acento, V(s * 0.9f, 0.1f, -2.4f), V(s * 0.9f, h - 0.2f, -0.6f), 0.04f, 4); c.Barra(Mat.Acento, V(s * 0.9f, 0.1f, -0.6f), V(s * 0.9f, h - 0.2f, -2.4f), 0.04f, 4); });
            c.Caja(Mat.MetalOscuro, V(0f, h, -1.5f), V(2.1f, 0.18f, 2.1f), 0.03f);
            c.Simetrico(s => Baranda(c, Mat.Amarillo, s * 0.98f, h + 0.09f, -2.45f, -0.55f, 3));
            // escalera trasera
            for (int i = 0; i < 11; i++) c.Caja(Mat.Acero, V(0f, h - (i + 1) * 0.23f, -2.65f - i * 0.25f), V(1.1f, 0.06f, 0.3f), 0.01f);
            c.Simetrico(s => { c.Barra(Mat.Acento, V(s * 0.6f, h, -2.5f), V(s * 0.6f, 0.05f, -5.3f), 0.07f, 6); c.Barra(Mat.Amarillo, V(s * 0.6f, h + 1f, -2.45f), V(s * 0.6f, 1f, -5.2f), 0.04f, 6); c.Barra(Mat.Amarillo, V(s * 0.6f, h, -2.5f), V(s * 0.6f, h + 1f, -2.45f), 0.04f, 6); c.Barra(Mat.Amarillo, V(s * 0.6f, 0.05f, -5.2f), V(s * 0.6f, 1f, -5.2f), 0.04f, 6); });
            c.Simetrico(s => c.Caja(Mat.Gris, V(s * 0.7f, h - 0.15f, -0.2f), V(0.12f, 0.12f, 0.9f), 0.02f));
            // Guardada sobre la plataforma; al accionarla sale hacia adelante sin despegarse del borde.
            var ext = c.NuevoGrupo("Extension", V(0f, h, -0.45f), Mov.Desliza, Vector3.forward, 1.9f);
            c.En(ext, () =>
            {
                c.Caja(Mat.Acero, V(0f, h + 0.15f, -0.95f), V(1.4f, 0.1f, 3.1f), 0.02f);
                for (int i = 0; i < 8; i++) c.Caja(Mat.Metal, V(0f, h + 0.21f, -2.3f + i * 0.38f), V(1.25f, 0.025f, 0.08f));
                c.Simetrico(s => Baranda(c, Mat.Rojo, s * 0.66f, h + 0.2f, -2.4f, 0.55f, 4, 0.85f));
                c.Cilindro(Mat.Goma, V(0f, h + 0.1f, 0.66f), 0.1f, 1.5f, Eje.X, 8);
            });
        }

        void Colgante(ConstructorDePieza c)
        {
            float L = 4.6f;
            c.Simetrico(t =>
            {
                c.Caja(Mat.Hormigon, V(0f, 0.6f, t * (L + 0.8f)), V(2.6f, 1.2f, 1.6f), 0.15f);
                c.Simetrico(s =>
                {
                    c.Cilindro(Mat.MaderaOscura, V(s * 0.95f, 2.0f, t * L), 0.16f, 2.0f, Eje.Y, 8);
                    c.Cono(Mat.Acento, V(s * 0.95f, 3.12f, t * L), 0.2f, 0.02f, 0.25f, Eje.Y, 8);
                    c.Barra(Mat.Cuero, V(s * 0.95f, 2.8f, t * L), V(s * 0.95f, 1.2f, t * (L + 1.4f)), 0.035f, 5);
                });
                // Cortado: cada mitad cae desde su pilar y el resto queda tendido en el fondo (nada bajo el piso).
                var caida = c.NuevoGrupo(t < 0 ? "CaidaSur" : "CaidaNorte", V(0f, 1.2f, t * L), Mov.Muestra);
                c.En(caida, () =>
                {
                    for (int i = 0; i < 11; i++)
                    {
                        var m = i % 3 == 1 ? Mat.MaderaOscura : Mat.Madera;
                        if (i < 3) c.Caja(m, V(0f, 0.98f - i * 0.38f, t * (L - 0.07f - i * 0.05f)), V(1.8f, 0.33f, 0.08f), 0.012f);
                        else c.Caja(m, V(c.Rango(-0.12f, 0.12f), 0.05f + (i % 2) * 0.012f, t * (L - 0.45f - (i - 3) * 0.4f)), V(1.8f, 0.08f, 0.33f), 0.012f, V(0f, c.Rango(-12f, 12f), 0f));
                    }
                    c.Simetrico(s => c.Cable(Mat.Cuero, 0.03f, 5, V(s * 0.8f, 1.2f, t * L), V(s * 0.8f, 0.06f, t * (L - 0.25f)), V(s * 0.85f, 0.05f, t * (L - 1.9f)), V(s * 0.7f, 0.05f, t * 0.4f)));
                });
                var mitad = c.NuevoGrupo(t < 0 ? "MitadSur" : "MitadNorte", V(0f, 1.2f, t * L), Mov.Oculta);
                c.En(mitad, () =>
                {
                    float Y(float z) => 0.55f + 0.65f * (z / L) * (z / L);
                    for (int i = 0; i < 11; i++)
                    {
                        float z = t * (0.21f + i * 0.42f);
                        c.Caja(i % 3 == 1 ? Mat.MaderaOscura : Mat.Madera, V(c.Rango(-0.04f, 0.04f), Y(z), z), V(1.8f, 0.08f, 0.33f), 0.012f, V(0f, c.Rango(-4f, 4f), 0f));
                    }
                    c.Simetrico(s =>
                    {
                        for (int k = 0; k < 4; k++)
                        {
                            float a = t * L * k / 4f, b = t * L * (k + 1) / 4f;
                            c.Barra(Mat.Cuero, V(s * 0.95f, Y(a) + 0.8f, a), V(s * 0.95f, Y(b) + 0.8f + (k == 3 ? 0.4f : 0f), b), 0.035f, 5);
                            c.Barra(Mat.Cuero, V(s * 0.8f, Y(a) - 0.02f, a), V(s * 0.8f, Y(b) - 0.02f, b), 0.03f, 5);
                            c.Barra(Mat.Tela, V(s * 0.8f, Y(a), a), V(s * 0.95f, Y(a) + 0.8f, a), 0.018f, 4);
                        }
                    });
                });
            });
        }
    }
}
