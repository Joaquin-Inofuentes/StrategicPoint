using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Garrafas y tanques a presion. E: forma(garrafa|cilindros|bala|esfera|rack|carro|criogenico|remolque|torre), cantidad,
    // protector(collar|capuchon|jaula|ninguno), valvula(volante|manometro|doble), tuberia.
    [FamiliaMil("tanques_de_gas", "destructibles")]
    public sealed class Familia_TanquesDeGas : IFamiliaDePieza
    {
        ConstructorDePieza c;
        string protector, valvula;
        int ladosCil = 10;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            string forma = f.Texto("forma", "garrafa");
            protector = f.Texto("protector", "ninguno"); valvula = f.Texto("valvula", "volante");
            int n = f.Entero("cantidad", 1);
            var sano = c.NuevoGrupo("Intacto", Vector3.zero, Mov.Oculta);
            float yBase = 0f, anchoRestos = 0.3f;
            if (forma == "garrafa")
            {
                c.En(sano, () =>
                {
                    c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 12, new Vector2(0.2f, 0f), new Vector2(0.22f, 0.09f));
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 14, new Vector2(0.21f, 0.08f), new Vector2(0.29f, 0.18f), new Vector2(0.3f, 0.34f), new Vector2(0.28f, 0.48f), new Vector2(0.18f, 0.6f), new Vector2(0.07f, 0.64f));
                    Cabeza(new Vector3(0f, 0.63f, 0f), 1f);
                });
                anchoRestos = 0.26f;
            }
            else if (forma == "cilindros")
            {
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 0.36f;
                    c.En(sano, () => Cilindro(new Vector3(x, 0.06f, 0f), 0.15f, 1.3f - (i % 2) * 0.18f, i == 1 ? Mat.Blanco : Mat.Acento));
                }
                float a = n * 0.36f + 0.08f;
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.03f, 0f), new Vector3(a, 0.06f, 0.42f), 0.015f);
                if (n > 1)
                {
                    c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * a * 0.5f, 0.03f, -0.19f), new Vector3(s * a * 0.5f, 0.95f, -0.19f), 0.025f, 6));
                    c.En(sano, () => c.Cable(Mat.Negro, 0.014f, 6, new Vector3(-a * 0.5f, 0.85f, -0.19f), new Vector3(-a * 0.3f, 0.78f, 0.17f), new Vector3(a * 0.3f, 0.78f, 0.17f), new Vector3(a * 0.5f, 0.85f, -0.19f)));
                }
                anchoRestos = a * 0.4f;
            }
            else if (forma == "bala")
            {
                foreach (var z in new[] { -0.6f, 0.6f })
                    c.Frente(Mat.Hormigon, new[] { new Vector2(-0.55f, 0f), new Vector2(0.55f, 0f), new Vector2(0.5f, 0.55f), new Vector2(0.24f, 0.33f), new Vector2(0f, 0.28f), new Vector2(-0.24f, 0.33f), new Vector2(-0.5f, 0.55f) }, 0.22f, z, 0.95f);
                c.En(sano, () =>
                {
                    var o = new Vector3(0f, 0.78f, 0f);
                    c.Revolucion(Mat.Acento, o, Eje.Z, 14, new Vector2(0f, -1.2f), new Vector2(0.3f, -1.14f), new Vector2(0.48f, -0.96f), new Vector2(0.52f, -0.8f), new Vector2(0.52f, 0.8f), new Vector2(0.48f, 0.96f), new Vector2(0.3f, 1.14f), new Vector2(0f, 1.2f));
                    foreach (var z in new[] { -0.6f, 0.6f }) c.Revolucion(Mat.MetalOscuro, o, Eje.Z, 14, new Vector2(0.535f, z - 0.05f), new Vector2(0.535f, z + 0.05f));
                    Cabeza(new Vector3(0f, 1.3f, 0.2f), 1.3f);
                    c.Cilindro(Mat.Metal, new Vector3(0f, 1.33f, -0.4f), 0.17f, 0.1f, Eje.Y, 10);
                });
                anchoRestos = 0.45f;
            }
            else if (forma == "esfera")
            {
                c.En(sano, () =>
                {
                    c.Esfera(Mat.Acento, new Vector3(0f, 1.55f, 0f), 0.95f, 14, 9);
                    c.Revolucion(Mat.MetalOscuro, new Vector3(0f, 1.55f, 0f), Eje.Y, 14, new Vector2(0.965f, -0.06f), new Vector2(0.965f, 0.06f));
                    Cabeza(new Vector3(0f, 2.49f, 0f), 1.4f);
                });
                for (int i = 0; i < 4; i++)
                {
                    float g = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                    var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g));
                    var e = new Vector3(Mathf.Sin(g + Mathf.PI * 0.5f), 0f, Mathf.Cos(g + Mathf.PI * 0.5f));
                    c.Barra(Mat.Metal, d * 0.92f, d * 0.82f + Vector3.up * 1.35f, 0.07f, 7);
                    c.Cilindro(Mat.Hormigon, d * 0.92f + Vector3.up * 0.05f, 0.14f, 0.1f, Eje.Y, 8);
                    c.Barra(Mat.MetalOscuro, d * 0.9f + Vector3.up * 0.2f, e * 0.88f + Vector3.up * 0.95f, 0.022f, 5);
                }
                anchoRestos = 0.7f;
            }
            else if (forma == "rack")
            {
                ladosCil = 8;
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.06f, 0f), new Vector3(1.3f, 0.12f, 0.8f), 0.03f);
                c.En(sano, () =>
                {
                    for (int i = 0; i < n; i++)
                    {
                        int porFila = (n + 1) / 2;
                        float x = (i % porFila - (porFila - 1) * 0.5f) * 0.36f, z = i < porFila ? 0.17f : -0.17f;
                        Cilindro(new Vector3(x, 0.12f, z), 0.155f, 0.95f, Mat.Acento);
                    }
                    c.Simetrico(x => c.Simetrico(z => c.Barra(Mat.Amarillo, new Vector3(x * 0.61f, 0.1f, z * 0.37f), new Vector3(x * 0.61f, 1.42f, z * 0.37f), 0.028f, 6)));
                    c.Simetrico(z => c.Barra(Mat.Amarillo, new Vector3(-0.61f, 1.42f, z * 0.37f), new Vector3(0.61f, 1.42f, z * 0.37f), 0.028f, 6));
                    c.Simetrico(x => c.Barra(Mat.Amarillo, new Vector3(x * 0.61f, 1.42f, -0.37f), new Vector3(x * 0.61f, 1.42f, 0.37f), 0.028f, 6));
                    c.Simetrico(z => c.Barra(Mat.Amarillo, new Vector3(-0.61f, 0.62f, z * 0.37f), new Vector3(0.61f, 0.62f, z * 0.37f), 0.02f, 5));
                });
                anchoRestos = 0.45f; yBase = 0.12f;
            }
            else if (forma == "carro")
            {
                c.Simetrico(s => Rueda(new Vector3(s * 0.4f, 0.2f, -0.18f), 0.2f, 0.1f));
                c.Barra(Mat.MetalOscuro, new Vector3(-0.4f, 0.2f, -0.18f), new Vector3(0.4f, 0.2f, -0.18f), 0.025f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.08f, 0.08f), new Vector3(0.6f, 0.05f, 0.36f), 0.012f);
                c.Simetrico(s => c.Cable(Mat.Rojo, 0.025f, 6, new Vector3(s * 0.28f, 0.08f, -0.08f), new Vector3(s * 0.28f, 1.2f, -0.14f), new Vector3(s * 0.22f, 1.55f, -0.38f)));
                c.Barra(Mat.Goma, new Vector3(-0.24f, 1.55f, -0.38f), new Vector3(0.24f, 1.55f, -0.38f), 0.032f, 8);
                c.En(sano, () =>
                {
                    Cilindro(new Vector3(-0.14f, 0.1f, 0.06f), 0.13f, 1.25f, Mat.Acento);
                    Cilindro(new Vector3(0.14f, 0.1f, 0.06f), 0.13f, 1.05f, Mat.Rojo);
                    c.Cable(Mat.Negro, 0.016f, 5, new Vector3(-0.14f, 1.42f, 0.14f), new Vector3(-0.36f, 1.0f, 0.3f), new Vector3(-0.2f, 0.05f, 0.55f), new Vector3(0.4f, 0.05f, 0.35f));
                    c.Cable(Mat.Verde, 0.016f, 5, new Vector3(0.14f, 1.22f, 0.14f), new Vector3(0.38f, 0.8f, 0.28f), new Vector3(0.4f, 0.05f, 0.35f));
                    c.Barra(Mat.Laton, new Vector3(0.4f, 0.05f, 0.35f), new Vector3(0.55f, 0.05f, 0.62f), 0.035f, 7);
                });
                anchoRestos = 0.25f; yBase = 0.1f;
            }
            else if (forma == "criogenico")
            {
                for (int i = 0; i < 3; i++) { float g = i * Mathf.PI * 2f / 3f; c.Cilindro(Mat.Goma, new Vector3(Mathf.Sin(g) * 0.35f, 0.08f, Mathf.Cos(g) * 0.35f), 0.08f, 0.07f, Eje.X, 8); }
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 14, new Vector2(0.46f, 0.12f), new Vector2(0.46f, 0.22f));
                c.En(sano, () =>
                {
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 14, new Vector2(0.4f, 0.21f), new Vector2(0.43f, 0.3f), new Vector2(0.43f, 1.15f), new Vector2(0.34f, 1.32f), new Vector2(0.12f, 1.4f));
                    c.Revolucion(Mat.Azul, Vector3.zero, Eje.Y, 14, new Vector2(0.44f, 0.7f), new Vector2(0.44f, 0.92f));
                    for (int i = 0; i < 4; i++) { float g = i * Mathf.PI * 0.5f + 0.78f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Cable(Mat.Metal, 0.025f, 6, d * 0.36f + Vector3.up * 1.28f, d * 0.36f + Vector3.up * 1.62f, d * 0.2f + Vector3.up * 1.68f); }
                    for (int i = 0; i < 8; i++) { float g = i * Mathf.PI * 0.25f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); var g2 = (i + 1) * Mathf.PI * 0.25f; c.Barra(Mat.Metal, d * 0.21f + Vector3.up * 1.68f, new Vector3(Mathf.Sin(g2), 0f, Mathf.Cos(g2)) * 0.21f + Vector3.up * 1.68f, 0.025f, 5); }
                    Cabeza(new Vector3(0f, 1.38f, 0f), 1.1f);
                });
                anchoRestos = 0.36f; yBase = 0.2f;
            }
            else if (forma == "remolque")
            {
                c.Simetrico(s => Rueda(new Vector3(s * 0.62f, 0.34f, -0.45f), 0.34f, 0.2f));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.32f, 0.44f, -0.1f), new Vector3(0.1f, 0.1f, 2f), 0.02f));
                c.Barra(Mat.MetalOscuro, new Vector3(-0.62f, 0.34f, -0.45f), new Vector3(0.62f, 0.34f, -0.45f), 0.045f, 6);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.32f, 0.44f, 0.85f), new Vector3(0f, 0.44f, 1.55f), 0.045f, 6));
                c.Barra(Mat.Metal, new Vector3(0f, 0.44f, 1.45f), new Vector3(0f, 0f, 1.45f), 0.04f, 6);
                c.En(sano, () =>
                {
                    c.Revolucion(Mat.Acento, new Vector3(0f, 0.93f, -0.12f), Eje.Z, 14, new Vector2(0.22f, -1.05f), new Vector2(0.43f, -0.92f), new Vector2(0.46f, -0.72f), new Vector2(0.46f, 0.72f), new Vector2(0.43f, 0.92f), new Vector2(0.22f, 1.05f));
                    c.Revolucion(Mat.Rojo, new Vector3(0f, 0.93f, -0.12f), Eje.Z, 14, new Vector2(0.472f, -0.12f), new Vector2(0.472f, 0.12f));
                    Cabeza(new Vector3(0f, 1.36f, 0.4f), 1.1f);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.62f, 0.74f, -0.45f), new Vector3(0.24f, 0.05f, 0.8f), 0.015f));
                });
                anchoRestos = 0.35f; yBase = 0.45f;
            }
            else // torre vertical con patas
            {
                c.En(sano, () =>
                {
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 14, new Vector2(0.15f, 0.55f), new Vector2(0.48f, 0.72f), new Vector2(0.52f, 0.9f), new Vector2(0.52f, 2.3f), new Vector2(0.45f, 2.5f), new Vector2(0.15f, 2.65f));
                    foreach (var y in new[] { 1.1f, 2.1f }) c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 14, new Vector2(0.535f, y - 0.04f), new Vector2(0.535f, y + 0.04f));
                    Cabeza(new Vector3(0f, 2.63f, 0f), 1.3f);
                    c.Simetrico(s => c.Barra(Mat.Amarillo, new Vector3(s * 0.15f, 0.1f, 0.62f), new Vector3(s * 0.15f, 2.4f, 0.58f), 0.022f, 5));
                    for (int i = 0; i < 8; i++) c.Barra(Mat.Amarillo, new Vector3(-0.15f, 0.35f + i * 0.26f, 0.61f), new Vector3(0.15f, 0.35f + i * 0.26f, 0.61f), 0.018f, 5);
                });
                for (int i = 0; i < 3; i++)
                {
                    float g = i * Mathf.PI * 2f / 3f + Mathf.PI / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g));
                    c.Barra(Mat.MetalOscuro, d * 0.55f, d * 0.4f + Vector3.up * 0.9f, 0.06f, 7);
                    c.Cilindro(Mat.Hormigon, d * 0.55f + Vector3.up * 0.04f, 0.12f, 0.08f, Eje.Y, 8);
                }
                anchoRestos = 0.45f;
            }
            if (f.Si("tuberia"))
            {
                float x = forma == "bala" ? 0.8f : forma == "esfera" ? 1.2f : 0.75f, y = forma == "bala" ? 1.3f : forma == "esfera" ? 2.5f : 2.65f;
                c.En(sano, () => c.Cable(Mat.Metal, 0.05f, 7, new Vector3(0f, y, 0f), new Vector3(x, y, 0f), new Vector3(x, 0.4f, 0f)));
                c.Cable(Mat.Metal, 0.05f, 7, new Vector3(x, 0.45f, 0f), new Vector3(x, 0.14f, 0f), new Vector3(x, 0.14f, 0.55f));
                c.Cilindro(Mat.Rojo, new Vector3(x, 0.45f, 0f), 0.13f, 0.06f, Eje.Y, 10);
                c.Caja(Mat.Hormigon, new Vector3(x, 0.05f, 0.55f), new Vector3(0.24f, 0.1f, 0.2f), 0.025f);
            }
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            float w = anchoRestos;
            c.En(rotos, () =>
            {
                var pts = new Vector2[11];
                for (int i = 0; i < 11; i++) { float g = i * Mathf.PI * 2f / 11f, k = (w + 0.45f) * c.Rango(0.65f, 1.2f); pts[i] = new Vector2(Mathf.Cos(g) * k, Mathf.Sin(g) * k); }
                c.Planta(Mat.Negro, pts, 0.02f, 0.01f);
                for (int i = 0; i < 6; i++)
                {
                    float g = i * Mathf.PI / 3f + 0.3f;
                    var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g));
                    c.Cuna(Mat.Acento, d * (w * 0.8f) + Vector3.up * (yBase + 0.18f), new Vector3(w * 0.7f, c.Rango(0.25f, 0.45f), 0.035f), new Vector3(c.Rango(10f, 40f), g * Mathf.Rad2Deg, 0f));
                    float k = w + c.Rango(0.35f, 0.7f);
                    c.Caja(i % 2 == 0 ? Mat.Acento : Mat.MetalOscuro, d * k + Vector3.up * 0.06f, new Vector3(0.22f, 0.035f, 0.13f), 0f, new Vector3(c.Rango(-20f, 20f), c.Rango(0f, 180f), c.Rango(-15f, 15f)));
                }
                c.Revolucion(Mat.Naranja, Vector3.up * yBase, Eje.Y, 7, new Vector2(w * 0.45f, 0f), new Vector2(w * 0.55f, 0.2f), new Vector2(0f, 0.75f));
                c.Revolucion(Mat.LuzAmbar, new Vector3(0.12f, yBase, 0.1f), Eje.Y, 6, new Vector2(w * 0.25f, 0f), new Vector2(w * 0.3f, 0.12f), new Vector2(0f, 0.45f));
            });
        }

        // Cilindro alto de gas comprimido, base en 'p'.
        void Cilindro(Vector3 p, float r, float h, Mat m)
        {
            c.Revolucion(m, p, Eje.Y, ladosCil, new Vector2(r * 0.9f, 0f), new Vector2(r, 0.05f), new Vector2(r, h * 0.82f), new Vector2(r * 0.75f, h * 0.92f), new Vector2(r * 0.3f, h * 0.97f));
            Cabeza(p + Vector3.up * (h * 0.96f), r / 0.22f);
        }

        // Valvula con su protector, apoyada en 'p'.
        void Cabeza(Vector3 p, float e)
        {
            e = Mathf.Clamp(e, 0.6f, 1.4f);
            var u = Vector3.up;
            if (protector == "capuchon")
            {
                c.Revolucion(Mat.MetalOscuro, p, Eje.Y, 8, new Vector2(0.09f * e, -0.02f), new Vector2(0.09f * e, 0.13f * e), new Vector2(0.05f * e, 0.19f * e), new Vector2(0f, 0.2f * e));
                return;
            }
            c.Barra(Mat.Laton, p - u * 0.02f, p + u * (0.11f * e), 0.035f * e, 7);
            var t = p + u * (0.12f * e);
            if (valvula == "doble")
            {
                c.Barra(Mat.Laton, t - Vector3.right * (0.11f * e), t + Vector3.right * (0.11f * e), 0.025f * e, 6);
                c.Simetrico(s => c.Cilindro(Mat.Rojo, t + Vector3.right * (s * 0.12f * e), 0.05f * e, 0.03f * e, Eje.X, 8));
            }
            else
            {
                c.Cilindro(Mat.Rojo, t, 0.075f * e, 0.025f * e, Eje.Y, 8);
                if (valvula == "manometro")
                {
                    var m = p + new Vector3(0f, 0.07f * e, 0.1f * e);
                    c.Barra(Mat.Laton, p + u * (0.06f * e), m, 0.02f * e, 6);
                    c.Cilindro(Mat.MetalOscuro, m, 0.075f * e, 0.04f * e, Eje.Z, 10);
                    c.Cilindro(Mat.Blanco, m + Vector3.forward * (0.022f * e), 0.058f * e, 0.01f * e, Eje.Z, 10);
                }
            }
            if (protector == "collar")
            {
                c.Simetrico(s => c.Cable(Mat.Acento, 0.018f * e, 5, p + new Vector3(s * 0.12f * e, -0.04f, -0.04f), p + new Vector3(s * 0.15f * e, 0.2f * e, -0.03f), p + new Vector3(0f, 0.2f * e, -0.14f * e)));
            }
            else if (protector == "jaula")
            {
                for (int i = 0; i < 3; i++) { float g = i * Mathf.PI * 2f / 3f + 1f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)) * (0.14f * e); c.Cable(Mat.MetalOscuro, 0.015f * e, 5, p + d - u * 0.04f, p + d + u * (0.18f * e), p + u * (0.23f * e)); }
            }
        }

        void Rueda(Vector3 p, float r, float ancho)
        {
            c.Revolucion(Mat.Goma, p, Eje.X, 12, new Vector2(r * 0.6f, -ancho * 0.5f), new Vector2(r, -ancho * 0.3f), new Vector2(r, ancho * 0.3f), new Vector2(r * 0.6f, ancho * 0.5f));
            c.Cilindro(Mat.Metal, p, r * 0.45f, ancho * 1.08f, Eje.X, 8);
        }
    }
}
