using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cajones y pallets rompibles. E: forma(cajon|pila|pallet_sacos|pallets|largo|abierto|jaula|carton|ropero), refuerzo(cruz|esquinas|listones|zuncho), contenido.
    [FamiliaMil("cajones_fragiles", "destructibles")]
    public sealed class Familia_CajonesFragiles : IFamiliaDePieza
    {
        ConstructorDePieza c;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            string forma = f.Texto("forma", "cajon"), ref_ = f.Texto("refuerzo", "cruz"), contenido = f.Texto("contenido", "ninguno");
            var sano = c.NuevoGrupo("Intacto", Vector3.zero, Mov.Oculta);
            float w = 0.5f, yr = 0f;
            var madera = Mat.Acento;
            if (forma == "cajon")
            {
                c.En(sano, () => Cajon(new Vector3(0f, 0.45f, 0f), new Vector3(0.9f, 0.9f, 0.9f), 0f, ref_, madera));
            }
            else if (forma == "pila")
            {
                c.En(sano, () =>
                {
                    Cajon(new Vector3(-0.42f, 0.38f, 0f), new Vector3(0.76f, 0.76f, 0.76f), 4f, ref_, madera);
                    Cajon(new Vector3(0.42f, 0.33f, 0.05f), new Vector3(0.66f, 0.66f, 0.66f), -8f, ref_, madera);
                    Cajon(new Vector3(-0.2f, 1.04f, 0f), new Vector3(0.55f, 0.55f, 0.55f), 24f, ref_, madera);
                });
                w = 0.85f;
            }
            else if (forma == "pallet_sacos")
            {
                Pallet(0f, 1.3f, 1f); yr = 0.15f;
                c.En(sano, () =>
                {
                    for (int piso = 0; piso < 3; piso++)
                        for (int i = 0; i < 3 - piso; i++)
                            c.Simetrico(z => Saco(new Vector3((i - (2 - piso) * 0.5f) * 0.42f, 0.27f + piso * 0.22f, z * 0.22f), c.Rango(-6f, 6f)));
                    c.Simetrico(s => c.Barra(Mat.Negro, new Vector3(s * 0.2f, 0.15f, 0.5f), new Vector3(s * 0.2f, 0.8f, 0.3f), 0.015f, 5));
                });
                w = 0.7f;
            }
            else if (forma == "pallets")
            {
                Pallet(0f, 1.2f, 1f); yr = 0.15f;
                c.En(sano, () => { for (int i = 1; i < 6; i++) { float g = c.Rango(-9f, 9f); PalletGirado(i * 0.15f, 1.2f, 1f, i == 5 ? 26f : g); } });
                c.En(sano, () =>
                {
                    var q = Quaternion.Euler(-16f, 0f, 0f);
                    var o = new Vector3(0f, 0.56f, 0.66f);
                    foreach (var x in new[] { -0.5f, 0f, 0.5f }) c.Caja(Mat.MaderaOscura, o + q * new Vector3(x, 0f, -0.06f), new Vector3(0.14f, 1.12f, 0.08f), 0f, new Vector3(-16f, 0f, 0f));
                    for (int i = 0; i < 5; i++) c.Caja(madera, o + q * new Vector3(0f, -0.47f + i * 0.235f, 0f), new Vector3(1.2f, 0.15f, 0.045f), 0f, new Vector3(-16f, 0f, 0f));
                });
                w = 0.7f;
            }
            else if (forma == "largo")
            {
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.6f, 0.06f, 0f), new Vector3(0.14f, 0.12f, 0.66f), 0.02f));
                c.En(sano, () =>
                {
                    Cajon(new Vector3(0f, 0.34f, 0f), new Vector3(1.8f, 0.44f, 0.55f), 0f, ref_, madera);
                    Cajon(new Vector3(0.12f, 0.73f, 0f), new Vector3(1.5f, 0.34f, 0.46f), 7f, ref_, madera);
                    foreach (var x in new[] { -0.25f, 0.25f }) c.Caja(Mat.Rojo, new Vector3(x + 0.12f, 0.91f, 0f), new Vector3(0.09f, 0.02f, 0.4f), 0f, new Vector3(0f, 7f, 0f));
                });
                w = 0.8f; yr = 0.12f;
            }
            else if (forma == "abierto")
            {
                c.En(sano, () =>
                {
                    c.Caja(madera, new Vector3(0f, 0.04f, 0f), new Vector3(1.1f, 0.08f, 0.8f), 0.02f);
                    c.Simetrico(s => c.Caja(madera, new Vector3(0f, 0.3f, s * 0.37f), new Vector3(1.1f, 0.5f, 0.06f), 0.015f));
                    c.Simetrico(s => c.Caja(madera, new Vector3(s * 0.52f, 0.3f, 0f), new Vector3(0.06f, 0.5f, 0.72f), 0.015f));
                    c.Simetrico(x => c.Simetrico(z => c.Caja(Mat.MaderaOscura, new Vector3(x * 0.53f, 0.29f, z * 0.38f), new Vector3(0.09f, 0.58f, 0.09f), 0.015f)));
                    c.Caja(Mat.Arena, new Vector3(0f, 0.4f, 0f), new Vector3(0.98f, 0.08f, 0.68f), 0.02f);
                    for (int i = 0; i < 8; i++)
                    {
                        var p = new Vector3(-0.36f + (i % 4) * 0.24f, 0.4f, i < 4 ? -0.17f : 0.17f);
                        c.Revolucion(Mat.Verde, p, Vector3.up, 8, new Vector2(0.075f, 0f), new Vector2(0.075f, 0.24f), new Vector2(0.028f, 0.32f), new Vector2(0.028f, 0.42f));
                    }
                    c.Caja(madera, new Vector3(0.72f, 0.4f, 0f), new Vector3(0.05f, 0.9f, 0.8f), 0.012f, new Vector3(0f, 0f, 24f));
                });
                w = 0.65f;
            }
            else if (forma == "jaula")
            {
                c.En(sano, () =>
                {
                    c.Simetrico(x => c.Simetrico(z => c.Caja(Mat.MaderaOscura, new Vector3(x * 0.56f, 0.45f, z * 0.4f), new Vector3(0.09f, 0.9f, 0.09f), 0.012f)));
                    foreach (var y in new[] { 0.08f, 0.36f, 0.64f, 0.86f })
                    {
                        c.Simetrico(s => c.Caja(madera, new Vector3(0f, y, s * 0.455f), new Vector3(1.24f, 0.11f, 0.03f)));
                        c.Simetrico(s => c.Caja(madera, new Vector3(s * 0.615f, y, 0f), new Vector3(0.03f, 0.11f, 0.88f)));
                    }
                    c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.06f, 0f), new Vector3(1.1f, 0.06f, 0.8f));
                    for (int i = 0; i < 11; i++)
                        c.Esfera(i % 4 == 0 ? Mat.Amarillo : Mat.Naranja, new Vector3(-0.39f + (i % 4) * 0.26f + (i / 4 % 2) * 0.05f, 0.82f + (i % 3) * 0.04f, -0.25f + (i / 4) * 0.25f), 0.13f, 7, 4);
                });
                w = 0.65f;
            }
            else if (forma == "carton")
            {
                c.En(sano, () =>
                {
                    Carton(new Vector3(-0.3f, 0.25f, 0f), new Vector3(0.62f, 0.5f, 0.55f), 6f, madera);
                    Carton(new Vector3(0.36f, 0.19f, 0.08f), new Vector3(0.5f, 0.38f, 0.5f), -18f, madera);
                    Carton(new Vector3(-0.26f, 0.7f, 0f), new Vector3(0.5f, 0.4f, 0.45f), -10f, madera);
                    Carton(new Vector3(0.38f, 0.53f, 0.06f), new Vector3(0.36f, 0.3f, 0.36f), 15f, madera);
                    Carton(new Vector3(-0.3f, 1.06f, 0f), new Vector3(0.32f, 0.3f, 0.32f), 30f, madera);
                    Carton(new Vector3(0.12f, 0.14f, 0.52f), new Vector3(0.34f, 0.28f, 0.3f), 40f, madera);
                });
                w = 0.6f;
            }
            else // ropero: cajon alto de transporte, con flechas, apoyado en tacos
            {
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.34f, 0.06f, 0f), new Vector3(0.14f, 0.12f, 0.8f), 0.02f));
                c.En(sano, () =>
                {
                    Cajon(new Vector3(0f, 1.02f, 0f), new Vector3(0.95f, 1.8f, 0.65f), 0f, ref_, madera);
                    c.Simetrico(s => c.Frente(Mat.Rojo, new[] { new Vector2(s * 0.2f - 0.11f, 1.52f), new Vector2(s * 0.2f, 1.68f), new Vector2(s * 0.2f + 0.11f, 1.52f), new Vector2(s * 0.2f + 0.035f, 1.52f), new Vector2(s * 0.2f + 0.035f, 1.38f), new Vector2(s * 0.2f - 0.035f, 1.38f), new Vector2(s * 0.2f - 0.035f, 1.52f) }, 0.02f, 0.385f));
                });
                w = 0.55f; yr = 0.12f;
            }
            Restos(w, yr, forma == "carton", contenido);
        }

        // Cajon de tablas; refuerzo define los listones visibles.
        void Cajon(Vector3 o, Vector3 t, float giro, string refuerzo, Mat m)
        {
            var q = Quaternion.Euler(0f, giro, 0f); var h = t * 0.5f;
            float g = Mathf.Min(0.09f, Mathf.Min(t.x, t.y) * 0.14f);
            var e = new Vector3(0f, giro, 0f);
            c.Caja(m, o, t - new Vector3(0.04f, 0.04f, 0.04f), 0.012f, e);
            void L(Vector3 p, Vector3 tam, float z = 0f) => c.Caja(Mat.MaderaOscura, o + q * p, tam, 0f, new Vector3(0f, giro, z));
            // marco: 4 parantes y 4 travesanos por tapa
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    L(new Vector3(sx * (h.x - g * 0.5f), 0f, sz * (h.z - g * 0.5f)), new Vector3(g, t.y, g));
            for (int sy = -1; sy <= 1; sy += 2)
                for (int s = -1; s <= 1; s += 2)
                {
                    L(new Vector3(0f, sy * (h.y - g * 0.5f), s * (h.z - g * 0.5f)), new Vector3(t.x - 2f * g, g, g));
                    L(new Vector3(s * (h.x - g * 0.5f), sy * (h.y - g * 0.5f), 0f), new Vector3(g, g, t.z - 2f * g));
                }
            if (refuerzo == "cruz")
            {
                float a = Mathf.Atan2(t.y - 2f * g, t.x - 2f * g) * Mathf.Rad2Deg, l = Mathf.Sqrt((t.x - 2f * g) * (t.x - 2f * g) + (t.y - 2f * g) * (t.y - 2f * g));
                for (int s = -1; s <= 1; s += 2) { L(new Vector3(0f, 0f, s * (h.z - 0.008f)), new Vector3(l, g * 0.8f, 0.012f), a); L(new Vector3(0f, 0f, s * (h.z - 0.012f)), new Vector3(l, g * 0.8f, 0.012f), -a); }
            }
            else if (refuerzo == "listones")
            {
                for (int i = -1; i <= 1; i++) for (int s = -1; s <= 1; s += 2) L(new Vector3(i * t.x * 0.22f, 0f, s * (h.z - 0.008f)), new Vector3(g * 0.7f, t.y - 2f * g, 0.018f));
            }
            else if (refuerzo == "zuncho")
            {
                for (int s = -1; s <= 1; s += 2) c.Caja(Mat.MetalOscuro, o + q * new Vector3(s * t.x * 0.28f, 0f, 0f), new Vector3(g * 0.7f, t.y + 0.012f, t.z + 0.012f), 0f, e);
            }
            else // esquinas de chapa
            {
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sy = -1; sy <= 1; sy += 2)
                        for (int sz = -1; sz <= 1; sz += 2)
                            c.Caja(Mat.Metal, o + q * new Vector3(sx * (h.x - g * 0.6f), sy * (h.y - g * 0.6f), sz * (h.z - g * 0.6f)), Vector3.one * (g * 1.35f), 0f, e);
            }
        }

        void Carton(Vector3 o, Vector3 t, float giro, Mat m)
        {
            var e = new Vector3(0f, giro, 0f); var q = Quaternion.Euler(0f, giro, 0f);
            c.Caja(m, o, t, 0.02f, e);
            c.Caja(Mat.Cuero, o + Vector3.up * (t.y * 0.5f), new Vector3(t.x * 0.16f, 0.012f, t.z + 0.006f), 0f, e);
            c.Caja(Mat.Blanco, o + q * new Vector3(t.x * 0.2f, 0f, t.z * 0.5f), new Vector3(t.x * 0.3f, t.y * 0.25f, 0.012f), 0f, e);
        }

        void Saco(Vector3 p, float giro)
        {
            c.Caja(Mat.Acento, p, new Vector3(0.4f, 0.22f, 0.42f), 0.085f, new Vector3(0f, giro, 0f));
        }

        void Pallet(float y, float ax, float az) => PalletGirado(y, ax, az, 0f);

        void PalletGirado(float y, float ax, float az, float giro)
        {
            var q = Quaternion.Euler(0f, giro, 0f); var e = new Vector3(0f, giro, 0f);
            foreach (var x in new[] { -ax * 0.42f, 0f, ax * 0.42f }) c.Caja(Mat.MaderaOscura, q * new Vector3(x, 0f, 0f) + Vector3.up * (y + 0.05f), new Vector3(0.13f, 0.1f, az), 0f, e);
            for (int i = 0; i < 5; i++) c.Caja(Mat.Madera, q * new Vector3(0f, 0f, az * (-0.41f + i * 0.205f)) + Vector3.up * (y + 0.125f), new Vector3(ax, 0.05f, az * 0.16f), 0f, e);
        }

        // Base astillada (oculta dentro de la pieza intacta) y restos esparcidos.
        void Restos(float w, float y0, bool carton, string contenido)
        {
            var tabla = carton ? Mat.Acento : Mat.MaderaOscura;
            if (y0 == 0f) c.Caja(tabla, new Vector3(0f, 0.015f, 0f), new Vector3(w * 0.9f, 0.025f, 0.3f));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () =>
            {
                for (int i = 0; i < 12; i++)
                {
                    float g = i * Mathf.PI / 6f + c.Rango(-0.2f, 0.2f), k = w * c.Rango(0.7f, 1.6f);
                    c.Caja(i % 3 == 0 ? Mat.Madera : tabla, new Vector3(Mathf.Sin(g) * k, 0.03f + (i % 3) * 0.02f, Mathf.Cos(g) * k), new Vector3(c.Rango(0.3f, 0.55f), 0.035f, c.Rango(0.07f, 0.13f)), 0f, new Vector3(c.Rango(-5f, 5f), c.Rango(0f, 180f), c.Rango(-8f, 8f)));
                }
                for (int i = 0; i < 6; i++)
                {
                    float g = i * Mathf.PI / 3f + 0.4f;
                    var b = new Vector3(Mathf.Sin(g) * w * 0.55f, y0, Mathf.Cos(g) * w * 0.4f);
                    // astillas cortas y volcadas hacia afuera (no estacas paradas)
                    var punta = b + new Vector3(Mathf.Sin(g) * c.Rango(0.18f, 0.3f), c.Rango(0.1f, 0.26f), Mathf.Cos(g) * c.Rango(0.18f, 0.3f));
                    c.Revolucion(tabla, b, punta - b, 5, new Vector2(0.055f, 0f), new Vector2(0.04f, (punta - b).magnitude * 0.6f), new Vector2(0f, (punta - b).magnitude));
                }
                if (contenido == "ninguno") return;
                for (int i = 0; i < 7; i++)
                {
                    float g = i * 2.4f, k = 0.12f + i * 0.06f;
                    var p = new Vector3(Mathf.Sin(g) * k, y0 + 0.07f, Mathf.Cos(g) * k);
                    if (contenido == "municion") { c.Caja(Mat.Oliva, p, new Vector3(0.2f, 0.13f, 0.11f), 0.015f, new Vector3(0f, i * 37f, 0f)); }
                    else if (contenido == "medicina") { c.Caja(Mat.Blanco, p, new Vector3(0.18f, 0.12f, 0.14f), 0.02f, new Vector3(0f, i * 41f, 0f)); c.Caja(Mat.Rojo, p + Vector3.up * 0.065f, new Vector3(0.1f, 0.012f, 0.035f)); }
                    else if (contenido == "botellas") c.Barra(Mat.Verde, p, p + Quaternion.Euler(0f, i * 53f, 0f) * new Vector3(0.24f, 0f, 0f), 0.05f, 7);
                    else if (contenido == "fruta") c.Esfera(Mat.Naranja, p, 0.09f, 7, 4);
                    else c.Cupula(Mat.Arena, new Vector3(p.x, y0, p.z), 0.2f, 0.1f, 7, 2);
                }
            });
        }
    }
}
