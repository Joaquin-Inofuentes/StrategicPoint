using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Postes, carteles y faroles que caen. E: tipo(farol|doble|flechas|alto|valla|tendido|semaforo|peligro|altavoces), brazos, placas.
    // Todo lo que esta sobre el corte se vuelca al romperse (grupo Rota); quedan el tocon astillado y los vidrios (Dano).
    [FamiliaMil("postes_y_carteles", "destructibles")]
    public sealed class Familia_PostesYCarteles : IFamiliaDePieza
    {
        ConstructorDePieza c; Grupo cae, roto; Mat p;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con; p = Mat.Acento;
            string tipo = f.Texto("tipo", "farol");
            int brazos = f.Entero("brazos", 1), placas = f.Entero("placas", 2);
            cae = c.NuevoGrupo("Caida", new Vector3(0f, 0.25f, 0.1f), Mov.Rota, Vector3.right,
                // angulo segun altura y bulto de la cabeza, para que la punta quede apoyada
                tipo == "tendido" || tipo == "doble" ? 92f : tipo == "altavoces" ? 83f : tipo == "flechas" ? 86.5f : tipo == "semaforo" ? 89f : tipo == "peligro" || tipo == "valla" ? 88f : 90.5f);
            roto = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);

            if (tipo == "farol")
            {
                c.Revolucion(p, Vector3.zero, Eje.Y, 8, new Vector2(0.26f, 0f), new Vector2(0.2f, 0.12f), new Vector2(0.14f, 0.18f), new Vector2(0.11f, 0.42f));
                c.En(cae, () =>
                {
                    c.Revolucion(p, Vector3.zero, Eje.Y, 8, new Vector2(0.09f, 0.4f), new Vector2(0.055f, 2.55f), new Vector2(0.1f, 2.64f), new Vector2(0.05f, 2.72f));
                    c.Anillo(p, new Vector3(0f, 1.2f, 0f), 0.08f, 0.07f, Eje.Y, 8, 4);
                    c.Barra(p, new Vector3(-0.34f, 2.4f, 0f), new Vector3(0.34f, 2.4f, 0f), 0.025f, 6);
                    Linterna(new Vector3(0f, 2.74f, 0f));
                });
                Astillas(0.11f, 0.42f);
            }
            else if (tipo == "doble")
            {
                Zocalo(0.5f, 0.3f);
                c.En(cae, () =>
                {
                    c.Revolucion(p, Vector3.zero, Eje.Y, 8, new Vector2(0.13f, 0.28f), new Vector2(0.075f, 4.1f));
                    for (int i = 0; i < brazos; i++)
                    {
                        var q = Quaternion.Euler(0f, 90f + i * 360f / brazos, 0f);
                        c.Cable(p, 0.045f, 6, new Vector3(0f, 3.85f, 0f), q * new Vector3(0f, 0f, 0.4f) + new Vector3(0f, 4.35f, 0f), q * new Vector3(0f, 0f, 1.0f) + new Vector3(0f, 4.4f, 0f));
                        var h = q * new Vector3(0f, 0f, 1.15f) + new Vector3(0f, 4.38f, 0f);
                        c.Caja(Mat.MetalOscuro, h, new Vector3(0.26f, 0.13f, 0.52f), 0.05f, new Vector3(0f, 90f + i * 360f / brazos, 0f));
                        c.Caja(Mat.LuzAmbar, h + new Vector3(0f, -0.075f, 0f), new Vector3(0.18f, 0.035f, 0.38f), 0f, new Vector3(0f, 90f + i * 360f / brazos, 0f));
                    }
                    c.Cupula(Mat.MetalOscuro, new Vector3(0f, 4.1f, 0f), 0.09f, 0.14f, 8, 3);
                });
                Astillas(0.13f, 0.32f);
            }
            else if (tipo == "flechas")
            {
                Zocalo(0.42f, 0.14f);
                c.En(cae, () =>
                {
                    c.Caja(Mat.Madera, new Vector3(0f, 1.25f, 0f), new Vector3(0.13f, 2.3f, 0.13f), 0.025f);
                    c.Cono(Mat.MaderaOscura, new Vector3(0f, 2.49f, 0f), 0.11f, 0f, 0.18f, Eje.Y, 6);
                    for (int i = 0; i < placas; i++)
                    {
                        float s = i % 2 == 0 ? 1f : -1f, y = 2.18f - i * 0.34f, g = i * 14f - 16f;
                        var q = Quaternion.Euler(0f, g, 0f);
                        c.En(cae, () =>
                        {
                            Flecha(y, s, g, i % 2 == 0 ? p : Mat.Blanco);
                            c.Caja(i % 2 == 0 ? Mat.Blanco : p, q * new Vector3(s * 0.34f, 0f, 0.095f) + new Vector3(0f, y, 0f), new Vector3(0.5f, 0.055f, 0.015f), 0f, new Vector3(0f, g, 0f));
                        });
                    }
                });
                for (int i = 0; i < 6; i++) { float g = i * 1.047f; c.Esfera(Mat.Gris, new Vector3(Mathf.Cos(g) * 0.28f, 0.12f, Mathf.Sin(g) * 0.28f), 0.12f, 6, 3); }
                Astillas(0.08f, 0.28f);
            }
            else if (tipo == "alto")
            {
                Zocalo(0.4f, 0.12f);
                c.En(cae, () =>
                {
                    c.Cilindro(Mat.Acero, new Vector3(0f, 1.1f, 0f), 0.05f, 2.1f, Eje.Y, 8);
                    var o = new Vector2[8];
                    for (int i = 0; i < 8; i++) { float g = (i + 0.5f) * Mathf.PI / 4f; o[i] = new Vector2(Mathf.Cos(g), Mathf.Sin(g)); }
                    Vector2[] Octo(float r) { var v = new Vector2[8]; for (int i = 0; i < 8; i++) v[i] = o[i] * r + new Vector2(0f, 2.35f); return v; }
                    c.Frente(Mat.Blanco, Octo(0.52f), 0.045f, 0.06f);
                    c.Frente(p, Octo(0.45f), 0.03f, 0.09f);
                    c.Caja(Mat.Blanco, new Vector3(0f, 2.35f, 0.11f), new Vector3(0.55f, 0.13f, 0.015f));
                    if (placas > 1)
                    {
                        c.Caja(Mat.Blanco, new Vector3(0f, 1.62f, 0.07f), new Vector3(0.62f, 0.34f, 0.04f), 0.012f);
                        c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.62f, 0.095f), new Vector3(0.4f, 0.07f, 0.012f));
                    }
                });
                Astillas(0.06f, 0.2f);
            }
            else if (tipo == "valla")
            {
                c.Simetrico(s => c.Caja(Mat.Hormigon, new Vector3(s * 1.15f, 0.12f, 0f), new Vector3(0.5f, 0.24f, 0.7f), 0.05f));
                c.En(cae, () =>
                {
                    c.Simetrico(s =>
                    {
                        c.Caja(Mat.MetalOscuro, new Vector3(s * 1.15f, 1.25f, -0.05f), new Vector3(0.14f, 2.1f, 0.14f), 0.02f);
                        c.Barra(Mat.MetalOscuro, new Vector3(s * 1.15f, 0.3f, -0.55f), new Vector3(s * 1.15f, 1.9f, -0.1f), 0.04f, 6);
                        c.Barra(Mat.MetalOscuro, new Vector3(s * 0.9f, 3.55f, 0.04f), new Vector3(s * 0.9f, 3.75f, 0.4f), 0.025f, 5);
                        c.Caja(Mat.LuzAmbar, new Vector3(s * 0.9f, 3.76f, 0.43f), new Vector3(0.3f, 0.09f, 0.14f), 0.02f);
                    });
                    c.Barra(Mat.MetalOscuro, new Vector3(-1.15f, 0.55f, -0.05f), new Vector3(1.15f, 2.0f, -0.05f), 0.03f, 5);
                    c.Caja(Mat.Blanco, new Vector3(0f, 2.75f, 0f), new Vector3(3.5f, 1.55f, 0.1f), 0.02f);
                    c.Caja(p, new Vector3(0f, 2.75f, 0.06f), new Vector3(3.3f, 1.35f, 0.03f));
                    c.Frente(Mat.Amarillo, new[] { new Vector2(-1.5f, 2.2f), new Vector2(-0.9f, 3.25f), new Vector2(-0.5f, 2.7f), new Vector2(-0.2f, 3.0f), new Vector2(0.35f, 2.2f) }, 0.02f, 0.085f);
                    for (int i = 0; i < 3; i++) c.Caja(Mat.Blanco, new Vector3(0.95f - i * 0.08f, 3.1f - i * 0.34f, 0.085f), new Vector3(1.0f - i * 0.2f, 0.17f, 0.02f));
                });
                Astillas(0.1f, 0.3f, 1.15f);
            }
            else if (tipo == "tendido")
            {
                c.Cilindro(Mat.MaderaOscura, new Vector3(0f, 0.3f, 0f), 0.17f, 0.6f, Eje.Y, 8);
                c.En(cae, () =>
                {
                    c.Cono(Mat.Madera, new Vector3(0f, 2.8f, 0f), 0.15f, 0.1f, 4.5f, Eje.Y, 8);
                    for (int k = 0; k < placas; k++)
                    {
                        float y = 4.85f - k * 0.55f, an = 1.9f - k * 0.4f;
                        c.Caja(Mat.Madera, new Vector3(0f, y, 0.1f), new Vector3(an, 0.12f, 0.12f), 0.02f);
                        c.Simetrico(s =>
                        {
                            c.Cono(p, new Vector3(s * (an * 0.5f - 0.08f), y + 0.14f, 0.1f), 0.07f, 0.04f, 0.16f, Eje.Y, 6);
                            c.Cono(p, new Vector3(s * (an * 0.5f - 0.4f), y + 0.14f, 0.1f), 0.07f, 0.04f, 0.16f, Eje.Y, 6);
                            c.Cable(Mat.MetalOscuro, 0.012f, 5, new Vector3(s * (an * 0.5f - 0.08f), y + 0.22f, 0.1f), new Vector3(s * (an * 0.5f), y - 0.1f, -0.6f), new Vector3(s * (an * 0.5f + 0.05f), y - 0.25f, -1.2f));
                        });
                        c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * an * 0.3f, y, 0.1f), new Vector3(0f, y - 0.35f, 0.1f), 0.022f, 5));
                    }
                });
                Astillas(0.16f, 0.6f);
            }
            else if (tipo == "semaforo")
            {
                Zocalo(0.55f, 0.26f);
                c.En(cae, () =>
                {
                    c.Cilindro(p, new Vector3(0f, 1.95f, 0f), 0.1f, 3.5f, Eje.Y, 8);
                    for (int i = 0; i < brazos; i++)
                    {
                        float s = i == 0 ? 1f : -1f;
                        c.Barra(p, new Vector3(0f, 3.65f, 0f), new Vector3(s * 1.9f, 3.85f, 0f), 0.06f, 8);
                        c.Barra(p, new Vector3(0f, 3.0f, 0f), new Vector3(s * 0.8f, 3.73f, 0f), 0.03f, 6);
                        Luces(new Vector3(s * 1.75f, 3.45f, 0f));
                    }
                    Luces(new Vector3(0f, 2.55f, 0.22f));
                    c.Esfera(p, new Vector3(0f, 3.72f, 0f), 0.13f, 8, 4);
                });
                Astillas(0.11f, 0.3f);
            }
            else if (tipo == "peligro")
            {
                c.Simetrico(s => c.Caja(Mat.Goma, new Vector3(s * 0.55f, 0.06f, 0f), new Vector3(0.3f, 0.12f, 0.55f), 0.04f));
                c.En(cae, () =>
                {
                    c.Simetrico(s => c.Caja(Mat.Gris, new Vector3(s * 0.55f, 0.65f, 0f), new Vector3(0.08f, 1.15f, 0.08f), 0.015f));
                    c.Caja(Mat.Blanco, new Vector3(0f, 0.6f, 0.06f), new Vector3(1.45f, 0.28f, 0.05f), 0.012f);
                    for (int i = 0; i < 5; i++) c.Caja(Mat.Rojo, new Vector3(-0.54f + i * 0.27f, 0.6f, 0.09f), new Vector3(0.11f, 0.3f, 0.015f), 0f, new Vector3(0f, 0f, -35f));
                    c.Frente(Mat.Rojo, new[] { new Vector2(-0.6f, 0.98f), new Vector2(0.6f, 0.98f), new Vector2(0f, 2.0f) }, 0.05f, 0.05f);
                    c.Frente(p, new[] { new Vector2(-0.42f, 1.08f), new Vector2(0.42f, 1.08f), new Vector2(0f, 1.8f) }, 0.02f, 0.085f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.4f, 0.1f), new Vector3(0.08f, 0.3f, 0.015f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.18f, 0.1f), new Vector3(0.08f, 0.08f, 0.015f));
                    c.Simetrico(s => c.Cupula(Mat.LuzAmbar, new Vector3(s * 0.55f, 1.22f, 0f), 0.09f, 0.12f, 8, 3));
                });
                Astillas(0.06f, 0.18f, 0.55f);
            }
            else // altavoces
            {
                Zocalo(0.6f, 0.2f);
                c.En(cae, () =>
                {
                    c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.2f, 0.18f, 0f), new Vector3(s * 0.07f, 3.5f, 0f), 0.04f, 6));
                    for (int i = 0; i < 4; i++)
                    {
                        float y = 0.45f + i * 0.75f, w = 0.2f - y * 0.038f, w2 = 0.2f - (y + 0.75f) * 0.038f;
                        c.Barra(Mat.Acero, new Vector3(-w, y, 0f), new Vector3(w2, y + 0.75f, 0f), 0.018f, 5);
                        c.Barra(Mat.Acero, new Vector3(-w, y, 0f), new Vector3(w, y, 0f), 0.018f, 5);
                    }
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 3.55f, 0f), new Vector3(0.3f, 0.22f, 0.3f), 0.04f);
                    for (int i = 0; i < brazos; i++)
                    {
                        var d = Quaternion.Euler(0f, i * 360f / brazos, 0f) * Vector3.forward;
                        var o = new Vector3(0f, 3.55f - (i % 2) * 0.35f, 0f);
                        c.Barra(Mat.MetalOscuro, o, o + d * 0.3f, 0.06f, 6);
                        c.Revolucion(p, o + d * 0.25f, d, 10, new Vector2(0.08f, 0f), new Vector2(0.14f, 0.28f), new Vector2(0.31f, 0.5f), new Vector2(0.24f, 0.5f), new Vector2(0f, 0.32f));
                    }
                    c.Barra(Mat.Acero, new Vector3(0f, 3.6f, 0f), new Vector3(0f, 4.2f, 0f), 0.022f, 5);
                    c.Esfera(Mat.LuzRoja, new Vector3(0f, 4.22f, 0f), 0.07f, 7, 4);
                });
                Astillas(0.2f, 0.24f);
            }
        }

        void Zocalo(float lado, float alto) => c.Caja(Mat.Hormigon, new Vector3(0f, alto * 0.5f, 0f), new Vector3(lado, alto, lado), 0.05f);

        // Puntas del corte y escombros al pie.
        void Astillas(float r, float y, float separa = 0f)
        {
            c.En(roto, () =>
            {
                for (int s = separa > 0f ? -1 : 1; s <= 1; s += 2)
                    for (int i = 0; i < 4; i++)
                    {
                        var d = Quaternion.Euler(0f, i * 90f + 30f, 0f) * new Vector3(0f, 0f, r * 0.8f);
                        c.Revolucion(Mat.Negro, new Vector3(s * separa, y - 0.04f, 0f) + d, new Vector3(d.x, r * 2f, d.z), 5, new Vector2(r * 0.45f, 0f), new Vector2(0f, 0.12f + (i % 2) * 0.12f));
                    }
                for (int i = 0; i < 7; i++)
                    c.Caja(i % 2 == 0 ? p : Mat.Negro, new Vector3(c.Rango(-0.6f, 0.6f), 0.04f, c.Rango(0.35f, 0.95f)), new Vector3(c.Rango(0.07f, 0.2f), 0.06f, c.Rango(0.05f, 0.11f)), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f));
            });
        }

        void Linterna(Vector3 b)
        {
            c.Revolucion(Mat.MetalOscuro, b, Eje.Y, 6, new Vector2(0.09f, 0f), new Vector2(0.15f, 0.07f));
            c.Revolucion(Mat.LuzAmbar, b, Eje.Y, 6, new Vector2(0.14f, 0.07f), new Vector2(0.23f, 0.45f));
            c.Revolucion(Mat.MetalOscuro, b, Eje.Y, 6, new Vector2(0.3f, 0.45f), new Vector2(0.09f, 0.62f), new Vector2(0.035f, 0.66f), new Vector2(0f, 0.8f));
            for (int i = 0; i < 6; i++)
            {
                var q = Quaternion.Euler(0f, i * 60f, 0f);
                c.Barra(Mat.MetalOscuro, b + q * new Vector3(0.14f, 0.07f, 0f), b + q * new Vector3(0.235f, 0.46f, 0f), 0.014f, 5);
            }
        }

        void Flecha(float y, float s, float giro, Mat m)
        {
            // contorno en el plano local de la placa, rotado alrededor del poste
            var q = Quaternion.Euler(0f, giro, 0f);
            var pts = new[] { new Vector2(-0.12f, -0.14f), new Vector2(0.68f, -0.14f), new Vector2(0.92f, 0f), new Vector2(0.68f, 0.14f), new Vector2(-0.12f, 0.14f) };
            var malla = c.Actual.De(m);
            Vector3 P(int i, float z) => q * new Vector3(s * pts[i].x, pts[i].y, z) + new Vector3(0f, y, 0f);
            var frente = q * Vector3.forward;
            for (int i = 1; i + 1 < pts.Length; i++) { malla.Tri(P(0, 0.085f), P(i, 0.085f), P(i + 1, 0.085f), frente); malla.Tri(P(0, 0.035f), P(i, 0.035f), P(i + 1, 0.035f), -frente); }
            var medio = q * new Vector3(s * 0.4f, 0f, 0.06f) + new Vector3(0f, y, 0f);
            for (int i = 0; i < pts.Length; i++) { int j = (i + 1) % pts.Length; malla.Cara(medio, P(i, 0.035f), P(j, 0.035f), P(j, 0.085f), P(i, 0.085f)); }
        }

        void Luces(Vector3 m)
        {
            c.Caja(Mat.MetalOscuro, m, new Vector3(0.28f, 0.74f, 0.2f), 0.05f);
            c.Barra(Mat.MetalOscuro, m + new Vector3(0f, 0.35f, 0f), m + new Vector3(0f, 0.5f, 0f), 0.04f, 6);
            var colores = new[] { Mat.LuzRoja, Mat.LuzAmbar, Mat.LuzVerde };
            for (int i = 0; i < 3; i++)
            {
                var q = m + new Vector3(0f, 0.22f - i * 0.22f, 0.11f);
                c.Cilindro(colores[i], q, 0.078f, 0.03f, Eje.Z, 8);
                c.Caja(Mat.MetalOscuro, q + new Vector3(0f, 0.095f, 0.045f), new Vector3(0.2f, 0.025f, 0.11f));
            }
        }
    }
}
