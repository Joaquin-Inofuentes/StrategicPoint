using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Vidrios rompibles. E: tipo(pedestal|mostrador|oficina|biombo|ventanal|tubo|rodante|armario|taquilla), paneles, contenido(copa|joyas|cristal|botellas), tapa, zocalo.
    // Los panos se ocultan al romperse; quedan los marcos, puntas de vidrio (Dano) y esquirlas en el piso.
    [FamiliaMil("vitrinas_y_mamparas", "destructibles")]
    public sealed class Familia_VitrinasYMamparas : IFamiliaDePieza
    {
        ConstructorDePieza c; Grupo entero, roto;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            entero = c.NuevoGrupo("Vidrios", Vector3.zero, Mov.Oculta);
            roto = c.NuevoGrupo("Esquirlas", Vector3.zero, Mov.Dano);
            string tipo = f.Texto("tipo", "oficina"), contenido = f.Texto("contenido", "ninguno");
            int n = f.Entero("paneles", 3);
            var p = Mat.Acento;

            if (tipo == "pedestal")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.05f, 0f), new Vector3(0.82f, 0.1f, 0.82f), 0.02f);
                c.Caja(p, new Vector3(0f, 0.48f, 0f), new Vector3(0.66f, 0.78f, 0.66f), 0.05f);
                c.Caja(Mat.Laton, new Vector3(0f, 0.91f, 0f), new Vector3(0.8f, 0.09f, 0.8f), 0.02f);
                for (int i = 0; i < 4; i++)
                {
                    var q = Quaternion.Euler(0f, i * 90f, 0f);
                    Pano(q * new Vector3(0f, 1.3f, 0.34f), 0.66f, 0.68f, i * 90f, null, 0f, true);
                    c.Barra(Mat.Laton, q * new Vector3(0.35f, 0.95f, 0.35f), q * new Vector3(0.35f, 1.66f, 0.35f), 0.022f, 6);
                }
                c.Caja(Mat.Laton, new Vector3(0f, 1.68f, 0f), new Vector3(0.78f, 0.07f, 0.78f), 0.02f);
                Contenido(contenido, new Vector3(0f, 0.95f, 0f));
                Esquirlas(Vector3.zero, 0.5f, 0.8f, 10);
                c.Colision(new Vector3(0f, 0.86f, 0f), new Vector3(0.8f, 1.72f, 0.8f));
            }
            else if (tipo == "mostrador")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.05f, 0f), new Vector3(2.0f, 0.1f, 0.7f), 0.02f);
                c.Caja(p, new Vector3(0f, 0.38f, 0f), new Vector3(2.1f, 0.58f, 0.78f), 0.04f);
                c.Caja(Mat.Laton, new Vector3(0f, 0.7f, 0f), new Vector3(2.16f, 0.07f, 0.84f), 0.015f);
                for (int i = 0; i < 4; i++)
                {
                    float x = -1.02f + i * 0.68f;
                    c.Cable(Mat.Laton, 0.018f, 5, new Vector3(x, 0.72f, 0.38f), new Vector3(x, 0.9f, 0.36f), new Vector3(x, 1.12f, -0.14f), new Vector3(x, 1.12f, -0.38f), new Vector3(x, 0.72f, -0.38f));
                }
                c.En(entero, () =>
                {
                    // tapa calada: marco de vidrio y destellos, las joyas quedan a la vista
                    c.Caja(Mat.Vidrio, new Vector3(0f, 1.11f, -0.26f), new Vector3(2.04f, 0.022f, 0.23f));
                    c.Caja(Mat.Vidrio, new Vector3(0f, 0.905f, 0.35f), new Vector3(2.04f, 0.022f, 0.05f), 0f, new Vector3(22f, 0f, 0f));
                    for (int i = 0; i < 3; i++)
                    {
                        float x = -0.9f + i * 0.68f;
                        Punta(new Vector3(x, 1.11f, -0.15f), new Vector3(x + 0.16f, 1.11f, -0.15f), new Vector3(x + 0.46f, 0.91f, 0.34f));
                    }
                });
                c.En(roto, () => c.Repetir(6, i => Punta(new Vector3(-0.92f + i * 0.36f, 0.9f, 0.37f), new Vector3(-0.8f + i * 0.36f, 0.9f, 0.37f), new Vector3(-0.9f + i * 0.36f, 1.06f + (i % 2) * 0.08f, 0.2f))));
                Contenido(contenido, new Vector3(0f, 0.735f, 0f));
                Esquirlas(new Vector3(0f, 0f, 0.55f), 1.0f, 0.3f, 12);
            }
            else if (tipo == "oficina")
            {
                float w = 0.9f, x0 = -(n - 1) * w * 0.5f;
                for (int i = 0; i <= n; i++)
                {
                    float x = x0 + (i - 0.5f) * w;
                    c.Caja(Mat.Acero, new Vector3(x, 0.86f, 0f), new Vector3(0.07f, 1.64f, 0.08f), 0.015f);
                    c.Caja(Mat.MetalOscuro, new Vector3(x, 0.035f, 0f), new Vector3(0.11f, 0.07f, 0.56f), 0.02f);
                }
                for (int i = 0; i < n; i++)
                {
                    float x = x0 + i * w;
                    c.Caja(p, new Vector3(x, 0.52f, 0f), new Vector3(w - 0.07f, 0.68f, 0.055f), 0.015f);
                    c.Caja(Mat.Acero, new Vector3(x, 1.65f, 0f), new Vector3(w - 0.07f, 0.06f, 0.07f), 0.012f);
                    Pano(new Vector3(x, 1.24f, 0f), w - 0.07f, 0.76f, 0f, null, 0f);
                }
                Esquirlas(new Vector3(0f, 0f, 0.28f), n * w * 0.5f, 0.25f, 12);
            }
            else if (tipo == "biombo")
            {
                var x = -(n - 1) * 0.285f; var z = 0f;
                for (int i = 0; i < n; i++)
                {
                    float g = i % 2 == 0 ? 27f : -27f;
                    var centro = new Vector3(x, 0.98f, 0f);
                    Pano(centro, 0.64f, 1.56f, g, Mat.Madera, 0f);
                    var q = Quaternion.Euler(0f, g, 0f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(Mat.MaderaOscura, centro + q * new Vector3(s * 0.33f, -0.03f, z), new Vector3(0.075f, 1.72f, 0.075f), 0.015f, new Vector3(0f, g, 0f));
                        c.Cupula(Mat.Laton, new Vector3(x, 1.81f, 0f) + q * new Vector3(s * 0.33f, 0f, 0f), 0.055f, 0.08f, 8, 3);
                    }
                    c.Caja(p, centro + q * new Vector3(0f, -0.58f, 0f), new Vector3(0.6f, 0.4f, 0.05f), 0.01f, new Vector3(0f, g, 0f));
                    x += 0.57f;
                }
                Esquirlas(new Vector3(0f, 0f, 0.4f), n * 0.27f, 0.25f, 10);
            }
            else if (tipo == "ventanal")
            {
                float an = n * 1.0f + 0.5f;
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.36f, 0f), new Vector3(an, 0.72f, 0.28f), 0.025f);
                c.Caja(Mat.Hormigon, new Vector3(0f, 2.28f, 0f), new Vector3(an, 0.34f, 0.3f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.Hormigon, new Vector3(s * (an * 0.5f - 0.125f), 1.42f, 0f), new Vector3(0.25f, 1.42f, 0.28f), 0.02f));
                c.Caja(p, new Vector3(0f, 0.75f, 0.05f), new Vector3(an - 0.36f, 0.08f, 0.34f), 0.015f);
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 1.0f;
                    Pano(new Vector3(x, 1.45f, 0f), 0.94f, 1.3f, 0f, p, 0f);
                    c.En(entero, () => c.Caja(p, new Vector3(x, 1.72f, 0f), new Vector3(0.96f, 0.05f, 0.05f)));
                }
                for (int i = 1; i < n; i++) c.Caja(p, new Vector3((i - n * 0.5f) * 1.0f, 1.45f, 0f), new Vector3(0.09f, 1.36f, 0.12f), 0.015f);
                Esquirlas(new Vector3(0f, 0f, 0.45f), an * 0.4f, 0.25f, 14);
            }
            else if (tipo == "tubo")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.1f, 0f), 0.68f, 0.2f, Eje.Y, 8);
                c.Cilindro(p, new Vector3(0f, 0.3f, 0f), 0.56f, 0.22f, Eje.Y, 8);
                for (int i = 0; i < 8; i++)
                {
                    var q = Quaternion.Euler(0f, i * 45f, 0f);
                    Pano(q * new Vector3(0f, 1.11f, 0.45f), 0.36f, 1.4f, i * 45f, null, 0f, true);
                    if (i % 2 == 0) c.Barra(Mat.Acero, q * Quaternion.Euler(0f, 22.5f, 0f) * new Vector3(0f, 0.4f, 0.49f), q * Quaternion.Euler(0f, 22.5f, 0f) * new Vector3(0f, 1.85f, 0.49f), 0.028f, 6);
                }
                c.Cilindro(p, new Vector3(0f, 1.9f, 0f), 0.56f, 0.18f, Eje.Y, 8);
                c.Cupula(Mat.MetalOscuro, new Vector3(0f, 1.99f, 0f), 0.5f, 0.24f, 8, 3);
                c.Cilindro(Mat.LuzCian, new Vector3(0f, 2.24f, 0f), 0.1f, 0.08f, Eje.Y, 8);
                c.Cable(Mat.MetalOscuro, 0.05f, 6, new Vector3(0f, 2.1f, -0.4f), new Vector3(0f, 1.9f, -0.82f), new Vector3(0f, 0.15f, -0.8f));
                Contenido(contenido, new Vector3(0f, 0.41f, 0f));
                Esquirlas(Vector3.zero, 0.8f, 1.0f, 12);
            }
            else if (tipo == "rodante")
            {
                for (int i = -1; i <= 1; i++)
                {
                    float g = i * 28f, x = i * 0.66f, z = i == 0 ? 0f : -0.16f;
                    var q = Quaternion.Euler(0f, g, 0f);
                    var centro = new Vector3(x, 1.25f, z);
                    Pano(centro, 0.6f, 0.95f, g, Mat.MetalOscuro, 0f);
                    c.Caja(p, new Vector3(x, 0.55f, z), new Vector3(0.66f, 0.5f, 0.09f), 0.025f, new Vector3(0f, g, 0f));
                    c.Caja(Mat.Amarillo, new Vector3(x, 0.55f, z) + q * new Vector3(0f, 0f, 0.05f), new Vector3(0.5f, 0.09f, 0.015f), 0f, new Vector3(0f, g, 0f));
                    for (int s = -1; s <= 1; s += 2) c.Caja(Mat.MetalOscuro, centro + q * new Vector3(s * 0.31f, -0.02f, 0f), new Vector3(0.06f, 1.04f, 0.08f), 0.012f, new Vector3(0f, g, 0f));
                }
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.6f, 0.24f, -0.3f), new Vector3(0.08f, 0.08f, 0.75f), 0.015f);
                    c.Cilindro(Mat.Goma, new Vector3(s * 0.6f, 0.13f, 0.02f), 0.13f, 0.1f, Eje.X, 10);
                    c.Cilindro(Mat.Goma, new Vector3(s * 0.6f, 0.13f, -0.62f), 0.13f, 0.1f, Eje.X, 10);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 0.6f, 0.26f, -0.62f), new Vector3(s * 0.6f, 1.2f, -0.2f), 0.03f, 6);
                });
                c.Barra(Mat.MetalOscuro, new Vector3(-0.6f, 0.9f, -0.33f), new Vector3(0.6f, 0.9f, -0.33f), 0.03f, 6);
                Esquirlas(new Vector3(0f, 0f, 0.35f), 0.9f, 0.25f, 10);
            }
            else if (tipo == "armario")
            {
                c.Caja(p, new Vector3(0f, 0.3f, 0f), new Vector3(1.2f, 0.5f, 0.52f), 0.03f);
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.5f, 0.04f, 0f), new Vector3(0.14f, 0.08f, 0.5f), 0.02f));
                c.Caja(p, new Vector3(0f, 1.27f, -0.23f), new Vector3(1.2f, 1.45f, 0.06f), 0.01f);
                c.Simetrico(s => c.Caja(p, new Vector3(s * 0.575f, 1.27f, 0f), new Vector3(0.06f, 1.45f, 0.52f), 0.012f));
                c.Perfil(Mat.MaderaOscura, new[] { new Vector2(-0.3f, 1.98f), new Vector2(0.3f, 1.98f), new Vector2(0.34f, 2.1f), new Vector2(-0.3f, 2.1f) }, 1.34f);
                for (int e = 0; e < 3; e++)
                {
                    float y = 0.58f + e * 0.47f;
                    c.Caja(Mat.MaderaOscura, new Vector3(0f, y, -0.02f), new Vector3(1.1f, 0.04f, 0.4f));
                    Contenido(contenido, new Vector3(0f, y + 0.02f, -0.04f));
                }
                c.Simetrico(s =>
                {
                    Pano(new Vector3(s * 0.28f, 1.27f, 0.24f), 0.5f, 1.36f, 0f, Mat.MaderaOscura, 0f, true);
                    c.En(entero, () => c.Caja(Mat.Laton, new Vector3(s * 0.07f, 1.2f, 0.28f), new Vector3(0.035f, 0.14f, 0.035f), 0.008f));
                });
                Esquirlas(new Vector3(0f, 0f, 0.55f), 0.6f, 0.3f, 10);
            }
            else // taquilla en L
            {
                c.Planta(p, new[] { new Vector2(-1.0f, 0.55f), new Vector2(1.0f, 0.55f), new Vector2(1.0f, -0.75f), new Vector2(0.55f, -0.75f), new Vector2(0.55f, 0.1f), new Vector2(-1.0f, 0.1f) }, 1.0f, 0.5f, 0.98f);
                c.Planta(Mat.MaderaOscura, new[] { new Vector2(-1.06f, 0.64f), new Vector2(1.08f, 0.64f), new Vector2(1.08f, -0.8f), new Vector2(0.5f, -0.8f), new Vector2(0.5f, 0.04f), new Vector2(-1.06f, 0.04f) }, 0.08f, 1.04f);
                Pano(new Vector3(-0.5f, 1.55f, 0.35f), 0.9f, 0.9f, 0f, Mat.Acero, 0f);
                Pano(new Vector3(0.45f, 1.55f, 0.35f), 0.9f, 0.9f, 0f, Mat.Acero, 0f);
                Pano(new Vector3(0.9f, 1.55f, -0.2f), 1.02f, 0.9f, 90f, Mat.Acero, 0f);
                c.En(entero, () => { c.Cilindro(Mat.MetalOscuro, new Vector3(-0.5f, 1.45f, 0.37f), 0.11f, 0.03f, Eje.Z, 10); c.Caja(Mat.MetalOscuro, new Vector3(-0.5f, 1.14f, 0.37f), new Vector3(0.36f, 0.09f, 0.03f)); });
                foreach (var v in new[] { new Vector3(-0.98f, 0f, 0.35f), new Vector3(-0.02f, 0f, 0.35f), new Vector3(0.92f, 0f, 0.35f), new Vector3(0.9f, 0f, -0.73f) })
                    c.Caja(Mat.Acero, new Vector3(v.x, 1.56f, v.z), new Vector3(0.07f, 0.98f, 0.07f), 0.012f);
                c.Planta(Mat.MetalOscuro, new[] { new Vector2(-1.1f, 0.6f), new Vector2(1.14f, 0.6f), new Vector2(1.14f, -0.84f), new Vector2(0.64f, -0.84f), new Vector2(0.64f, 0.14f), new Vector2(-1.1f, 0.14f) }, 0.12f, 2.08f, 0.97f);
                c.Caja(Mat.Amarillo, new Vector3(0f, 2.24f, 0.55f), new Vector3(1.0f, 0.2f, 0.05f), 0.01f);
                Esquirlas(new Vector3(0f, 0f, 0.85f), 0.9f, 0.25f, 12);
            }
        }

        // Pano de vidrio con reflejos y puntas en las esquinas. marco != null agrega travesanos arriba y abajo.
        void Pano(Vector3 centro, float an, float al, float giro, Mat? marco, float hundido, bool calado = false)
        {
            var q = Quaternion.Euler(0f, giro, 0f); var e = new Vector3(0f, giro, 0f);
            Vector3 P(float x, float y, float z) => centro + q * new Vector3(x, y, z);
            if (marco.HasValue)
                for (int s = -1; s <= 1; s += 2) c.Caja(marco.Value, P(0f, s * al * 0.5f, 0f), new Vector3(an + 0.04f, 0.07f, 0.07f), 0.012f, e);
            c.En(entero, () =>
            {
                if (calado)
                {
                    // Sin relleno para que se vea lo de adentro (el material no es transparente): cantos de vidrio y un destello en la esquina.
                    for (int k = -1; k <= 1; k += 2)
                    {
                        c.Caja(Mat.Vidrio, P(k * (an * 0.5f - 0.02f), 0f, 0f), new Vector3(0.04f, al, 0.018f), 0f, e);
                        c.Caja(Mat.Vidrio, P(0f, k * (al * 0.5f - 0.02f), 0f), new Vector3(an - 0.08f, 0.04f, 0.018f), 0f, e);
                    }
                    Punta(P(-an * 0.5f, al * 0.1f, 0f), P(-an * 0.5f, al * 0.23f, 0f), P(an * 0.02f, al * 0.5f, 0f));
                    Punta(P(-an * 0.5f, al * 0.23f, 0f), P(an * 0.02f, al * 0.5f, 0f), P(-an * 0.13f, al * 0.5f, 0f));
                    return;
                }
                c.Caja(Mat.Vidrio, P(0f, 0f, -hundido * 0.3f), new Vector3(an, al, 0.018f), 0f, e);
                float largo = Mathf.Min(an, al) * 0.5f;
                c.Caja(Mat.Blanco, P(-an * 0.16f, al * 0.16f, 0.012f), new Vector3(0.035f, largo, 0.006f), 0f, new Vector3(0f, giro, -40f));
                c.Caja(Mat.Blanco, P(-an * 0.02f, al * 0.1f, 0.012f), new Vector3(0.018f, largo * 0.6f, 0.006f), 0f, new Vector3(0f, giro, -40f));
            });
            c.En(roto, () =>
            {
                float w = an * 0.5f, h = al * 0.5f;
                for (int k = -1; k <= 1; k += 2)
                {
                    Punta(P(-w, -h, k * 0.03f), P(-w * 0.1f, -h, k * 0.03f), P(-w * 0.75f, -h * 0.4f, k * 0.03f));
                    Punta(P(w, -h, k * 0.03f), P(w, -h * 0.1f, k * 0.03f), P(w * 0.3f, -h * 0.72f, k * 0.03f));
                    Punta(P(w * 0.2f, h, k * 0.03f), P(w, h, k * 0.03f), P(w * 0.72f, h * 0.5f, k * 0.03f));
                }
            });
        }

        // Triangulo visible de ambos lados.
        void Punta(Vector3 a, Vector3 b, Vector3 d)
        {
            var n = Vector3.Cross(b - a, d - a);
            var m = c.Actual.De(Mat.Vidrio);
            m.Tri(a, b, d, n); m.Tri(a, b, d, -n);
        }

        void Esquirlas(Vector3 centro, float rx, float rz, int n)
        {
            c.En(roto, () =>
            {
                for (int i = 0; i < n; i++)
                {
                    var p = centro + new Vector3(c.Rango(-rx, rx), 0.012f, c.Rango(-rz, rz));
                    float g = c.Rango(0f, 360f), r = c.Rango(0.07f, 0.17f);
                    Punta(p + Quaternion.Euler(0f, g, 0f) * new Vector3(r, 0f, 0f), p + Quaternion.Euler(0f, g + 130f, 0f) * new Vector3(r * 0.6f, 0f, 0f), p + new Vector3(0f, 0.05f, 0f) + Quaternion.Euler(0f, g + 240f, 0f) * new Vector3(r * 0.5f, 0f, 0f));
                }
            });
        }

        void Contenido(string tipo, Vector3 p)
        {
            if (tipo == "copa")
                c.Revolucion(Mat.Amarillo, p, Eje.Y, 10, new Vector2(0.17f, 0f), new Vector2(0.15f, 0.05f), new Vector2(0.035f, 0.1f), new Vector2(0.035f, 0.22f), new Vector2(0.15f, 0.3f), new Vector2(0.19f, 0.5f));
            else if (tipo == "joyas")
                for (int i = 0; i < 5; i++)
                {
                    var q = p + new Vector3(-0.72f + i * 0.36f, 0f, 0.02f);
                    c.Caja(Mat.Rojo, q + new Vector3(0f, 0.03f, 0f), new Vector3(0.24f, 0.06f, 0.26f), 0.015f);
                    c.Revolucion(i % 2 == 0 ? Mat.Amarillo : Mat.LuzCian, q + new Vector3(0f, 0.06f, 0f), Eje.Y, 6, new Vector2(0.03f, 0f), new Vector2(0.09f, 0.07f), new Vector2(0f, 0.15f));
                }
            else if (tipo == "cristal")
            {
                c.Revolucion(Mat.LuzCian, p, Eje.Y, 6, new Vector2(0.08f, 0.08f), new Vector2(0.21f, 0.55f), new Vector2(0f, 1.15f));
                c.Simetrico(s => c.Revolucion(Mat.LuzCian, p + new Vector3(s * 0.18f, 0f, 0f), new Vector3(s * 0.4f, 1f, 0f), 5, new Vector2(0.09f, 0f), new Vector2(0.09f, 0.3f), new Vector2(0f, 0.55f)));
            }
            else if (tipo == "botellas")
                for (int i = 0; i < 4; i++)
                {
                    var q = p + new Vector3(-0.39f + i * 0.26f, 0f, 0f);
                    c.Revolucion(i % 2 == 0 ? Mat.Verde : Mat.Naranja, q, Eje.Y, 6, new Vector2(0.075f, 0f), new Vector2(0.075f, 0.18f), new Vector2(0.025f, 0.25f), new Vector2(0.025f, 0.33f));
                }
        }
    }
}
