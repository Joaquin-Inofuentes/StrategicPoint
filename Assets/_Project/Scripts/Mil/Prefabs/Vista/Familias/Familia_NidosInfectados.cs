using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Nidos del modo zombis. E: tipo(racimo|capullo|colmena|vaina|tentaculos|membrana|costillar|fauces|patas), huevos, brazos, espinas.
    // Al romperse: la carne viva desaparece (Oculta) y quedan cascaras abiertas y baba (Dano). La vaina ademas abre los petalos.
    [FamiliaMil("nidos_infectados", "destructibles")]
    public sealed class Familia_NidosInfectados : IFamiliaDePieza
    {
        ConstructorDePieza c; Grupo vivo, roto; Mat p;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con; p = Mat.Acento;
            vivo = c.NuevoGrupo("Vivo", Vector3.zero, Mov.Oculta);
            roto = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            string tipo = f.Texto("tipo", "racimo");
            int huevos = f.Entero("huevos", 5), brazos = f.Entero("brazos", 5);
            float radio = 1f;

            if (tipo == "racimo")
            {
                Charco(Mat.MaderaOscura, 0.95f, 0.07f, 13);
                c.En(vivo, () =>
                {
                    Huevo(new Vector3(0f, 0.05f, 0f), Vector3.up, 0.3f, 0.82f);
                    for (int i = 0; i < huevos - 1; i++)
                    {
                        float g = i * 360f / (huevos - 1) + 20f; var d = Dir(g);
                        float r = c.Rango(0.17f, 0.23f);
                        Huevo(d * 0.5f + new Vector3(0f, 0.05f, 0f), (Vector3.up + d * 0.35f).normalized, r, r * c.Rango(2.2f, 2.8f));
                    }
                });
                for (int i = 0; i < 5; i++) { var d = Dir(i * 72f + 40f); Tentaculo(Mat.Cuero, d * 0.4f + new Vector3(0f, 0.08f, 0f), d * 0.85f + new Vector3(0f, 0.12f, 0f), d * 1.15f + new Vector3(0f, 0.02f, 0f), 0.08f); }
            }
            else if (tipo == "capullo")
            {
                Charco(Mat.MaderaOscura, 0.7f, 0.06f, 11);
                Tentaculo(Mat.MaderaOscura, new Vector3(-0.8f, 0f, 0f), new Vector3(-0.95f, 1.7f, 0f), new Vector3(-0.55f, 2.45f, 0f), 0.2f);
                Tentaculo(Mat.MaderaOscura, new Vector3(-0.56f, 2.43f, 0f), new Vector3(-0.15f, 2.72f, 0f), new Vector3(0.25f, 2.45f, 0f), 0.09f);
                c.Barra(Mat.MaderaOscura, new Vector3(-0.88f, 1.5f, 0f), new Vector3(-1.3f, 2.05f, 0.1f), 0.05f, 5);
                c.En(vivo, () =>
                {
                    var b = new Vector3(0.25f, 0.55f, 0f);
                    c.Barra(Mat.Blanco, new Vector3(0.25f, 2.46f, 0f), b + new Vector3(0f, 1.6f, 0f), 0.035f, 6);
                    c.Revolucion(p, b, Eje.Y, 11, new Vector2(0f, 0f), new Vector2(0.18f, 0.18f), new Vector2(0.34f, 0.6f), new Vector2(0.27f, 0.95f), new Vector2(0.36f, 1.25f), new Vector2(0.22f, 1.52f), new Vector2(0f, 1.68f));
                    for (int i = 0; i < 4; i++)
                        c.Revolucion(Mat.Arena, b + new Vector3(0f, 0.38f + i * 0.3f, 0f), new Vector3(i % 2 == 0 ? 0.28f : -0.3f, 1f, 0.12f), 10, new Vector2(i == 2 ? 0.3f : 0.31f, -0.03f), new Vector2(0.37f, 0f), new Vector2(0.31f, 0.03f));
                    for (int i = 0; i < 3; i++) c.Esfera(Mat.LuzAmbar, b + Quaternion.Euler(0f, i * 115f - 40f, 0f) * new Vector3(0f, 0.55f + i * 0.3f, 0.3f), 0.075f, 7, 4);
                });
                c.En(roto, () => { c.Barra(Mat.Blanco, new Vector3(0.25f, 2.46f, 0f), new Vector3(0.25f, 2.15f, 0f), 0.035f, 6); c.Revolucion(p, new Vector3(0.25f, 2.0f, 0f), Eje.Y, 8, new Vector2(0.26f, -0.4f), new Vector2(0.2f, 0f), new Vector2(0f, 0.22f)); Cascara(new Vector3(0.3f, 0f, 0.15f), 0.34f, 0.35f); });
                radio = 0.8f;
            }
            else if (tipo == "colmena")
            {
                Charco(Mat.MaderaOscura, 1.15f, 0.08f, 14);
                Chimenea(new Vector3(0f, 0.04f, 0f), Vector3.up, 0.72f, 1.75f);
                Chimenea(new Vector3(0.62f, 0.04f, 0.15f), new Vector3(0.28f, 1f, 0.05f).normalized, 0.34f, 1.05f);
                Chimenea(new Vector3(-0.55f, 0.04f, -0.25f), new Vector3(-0.2f, 1f, -0.12f).normalized, 0.3f, 1.3f);
                c.En(vivo, () =>
                {
                    for (int i = 0; i < huevos; i++)
                    {
                        float g = i * 360f / huevos + 15f, y = 0.3f + (i % 3) * 0.33f, r = 0.64f - y * 0.22f;
                        var q = Dir(g) * r + new Vector3(0f, y, 0f);
                        c.Esfera(Mat.LuzVerde, q, 0.11f, 6, 3);
                        c.Revolucion(Mat.Cuero, q, Dir(g) + new Vector3(0f, 0.3f, 0f), 6, new Vector2(0.17f, -0.05f), new Vector2(0.13f, 0.08f), new Vector2(0.1f, 0.04f));
                    }
                });
                radio = 1.2f;
            }
            else if (tipo == "vaina")
            {
                Charco(Mat.MaderaOscura, 0.85f, 0.07f, 12);
                c.Revolucion(Mat.Cuero, Vector3.zero, Eje.Y, 10, new Vector2(0.45f, 0f), new Vector2(0.28f, 0.2f), new Vector2(0.42f, 0.42f), new Vector2(0.36f, 0.52f));
                c.En(vivo, () =>
                {
                    c.Cupula(Mat.LuzAmbar, new Vector3(0f, 0.5f, 0f), 0.3f, 0.55f, 9, 4);
                    for (int i = 0; i < 4; i++) { var d = Dir(i * 90f); Tentaculo(Mat.Amarillo, new Vector3(0f, 0.7f, 0f) + d * 0.1f, new Vector3(0f, 1.35f, 0f) + d * 0.12f, new Vector3(0f, 1.55f, 0f) + d * 0.38f, 0.04f); c.Esfera(Mat.LuzAmbar, new Vector3(0f, 1.55f, 0f) + d * 0.38f, 0.065f, 7, 4); }
                });
                for (int i = 0; i < brazos; i++)
                {
                    float g = i * 360f / brazos; var d = Dir(g);
                    var bisagra = d * 0.36f + new Vector3(0f, 0.46f, 0f);
                    var petalo = c.NuevoGrupo("Petalo" + i, bisagra, Mov.Rota, Vector3.Cross(Vector3.up, d), 55f);
                    var lado = Vector3.Cross(Vector3.up, d);
                    c.En(petalo, () =>
                    {
                        var medio = d * 0.62f + new Vector3(0f, 0.95f, 0f); var punta = d * 0.36f + new Vector3(0f, 1.45f, 0f);
                        Hoja(p, bisagra, medio, punta, lado, 0.3f);
                        c.Barra(Mat.Cuero, bisagra, medio + d * 0.03f, 0.035f, 5);
                        c.Barra(Mat.Cuero, medio + d * 0.03f, punta + d * 0.02f, 0.025f, 5);
                        c.Cono(Mat.Blanco, punta + new Vector3(0f, 0.06f, 0f), 0.04f, 0f, 0.16f, Eje.Y, 5);
                    });
                }
            }
            else if (tipo == "tentaculos")
            {
                Charco(Mat.MaderaOscura, 1.1f, 0.07f, 13);
                c.En(vivo, () =>
                {
                    c.Cupula(p, new Vector3(0f, 0.04f, 0f), 0.55f, 0.62f, 12, 4);
                    c.Revolucion(Mat.Cuero, new Vector3(0f, 0.6f, 0f), Eje.Y, 10, new Vector2(0.26f, -0.06f), new Vector2(0.21f, 0.14f), new Vector2(0.14f, 0.1f));
                    c.Esfera(Mat.LuzRoja, new Vector3(0f, 0.64f, 0f), 0.13f, 8, 4);
                    for (int i = 0; i < 7; i++) { var d = Dir(i * 360f / 7f); c.Cono(Mat.Blanco, new Vector3(0f, 0.77f, 0f) + d * 0.18f, 0.035f, 0f, 0.14f, Eje.Y, 5); }
                    for (int i = 0; i < brazos; i++)
                    {
                        float g = i * 360f / brazos + 25f; var d = Dir(g); var l = Dir(g + 90f);
                        float h = i % 2 == 0 ? 1.5f : 1.0f;
                        var a = d * 0.45f + new Vector3(0f, 0.15f, 0f); var m = d * 1.0f + new Vector3(0f, h * 0.75f, 0f); var e = d * 0.8f + l * 0.2f + new Vector3(0f, h * 1.15f, 0f);
                        Tentaculo(p, a, m, e, 0.14f, 3);
                        Tentaculo(p, e, e + new Vector3(0f, 0.22f, 0f) - d * 0.12f, e - d * 0.32f + l * 0.08f, 0.05f, 2, 5);
                    }
                });
                c.En(roto, () => { for (int i = 0; i < brazos; i += 2) { var d = Dir(i * 360f / brazos + 25f); Tentaculo(p, d * 0.3f + new Vector3(0f, 0.08f, 0f), d * 0.7f + new Vector3(0f, 0.25f, 0f), d * 1.2f + Dir(i * 70f) * 0.2f + new Vector3(0f, 0.05f, 0f), 0.11f, 3); } });
                radio = 1.2f;
            }
            else if (tipo == "membrana")
            {
                Charco(Mat.MaderaOscura, 1.3f, 0.07f, 14);
                c.Simetrico(s =>
                {
                    Tentaculo(Mat.Arena, new Vector3(s * 1.35f, 0f, 0f), new Vector3(s * 1.6f, 1.7f, 0f), new Vector3(s * 0.75f, 2.45f, 0f), 0.17f);
                    for (int i = 0; i < 3; i++) c.Revolucion(Mat.Blanco, new Vector3(s * (1.47f - i * 0.03f), 0.55f + i * 0.5f, 0f), new Vector3(s, 0.25f, 0f), 6, new Vector2(0.07f, 0f), new Vector2(0f, 0.34f));
                });
                c.En(vivo, () =>
                {
                    c.Frente(p, new[] { new Vector2(-1.3f, 0.25f), new Vector2(-0.75f, 0.6f), new Vector2(-0.3f, 0.2f), new Vector2(0.35f, 0.55f), new Vector2(1.3f, 0.2f), new Vector2(1.3f, 1.6f), new Vector2(0.85f, 2.25f), new Vector2(0.3f, 1.85f), new Vector2(-0.35f, 2.15f), new Vector2(-0.9f, 2.2f), new Vector2(-1.35f, 1.6f) }, 0.07f);
                    c.Esfera(Mat.Cuero, new Vector3(0.1f, 1.2f, 0.03f), 0.45f, 11, 6);
                    c.Esfera(Mat.LuzAmbar, new Vector3(0.1f, 1.2f, 0.4f), 0.17f, 8, 4);
                    foreach (var v in new[] { new Vector3(-1.2f, 0.4f, 0f), new Vector3(-1.1f, 2.0f, 0f), new Vector3(1.15f, 2.0f, 0f), new Vector3(1.2f, 0.4f, 0f), new Vector3(0f, 2.05f, 0f) })
                        Tentaculo(Mat.Cuero, new Vector3(0.1f, 1.2f, 0.06f), (new Vector3(0.1f, 1.2f, 0.06f) + v) * 0.5f + new Vector3(0f, 0f, 0.14f), v, 0.07f);
                });
                c.En(roto, () => c.Simetrico(s => c.Frente(p, new[] { new Vector2(s * 1.35f, 0.3f), new Vector2(s * 0.95f, 0.8f), new Vector2(s * 1.2f, 1.0f), new Vector2(s * 0.8f, 1.5f), new Vector2(s * 1.4f, 1.65f) }, 0.07f)));
                radio = 1.3f;
            }
            else if (tipo == "costillar")
            {
                Charco(Mat.MaderaOscura, 1.1f, 0.06f, 12);
                c.Cable(Mat.Blanco, 0.11f, 5, new Vector3(0f, 0.12f, -1.15f), new Vector3(0f, 1.0f, -0.75f), new Vector3(0f, 1.22f, 0f), new Vector3(0f, 1.05f, 0.7f));
                for (int i = 0; i < 4; i++)
                {
                    float z = -0.65f + i * 0.45f, y = i == 0 || i == 3 ? 1.02f : 1.18f;
                    c.Simetrico(s => { Tentaculo(Mat.Blanco, new Vector3(0f, y, z), new Vector3(s * 0.75f, y + 0.12f, z), new Vector3(s * 0.8f, 0.55f, z), 0.07f, 3, 5); Tentaculo(Mat.Blanco, new Vector3(s * 0.8f, 0.56f, z), new Vector3(s * 0.8f, 0.2f, z), new Vector3(s * 0.55f, 0.03f, z + 0.05f), 0.045f, 2, 5); });
                }
                // calavera
                c.Caja(Mat.Blanco, new Vector3(0f, 0.98f, 0.98f), new Vector3(0.44f, 0.34f, 0.46f), 0.12f, new Vector3(20f, 0f, 0f));
                c.Caja(Mat.Blanco, new Vector3(0f, 0.74f, 1.16f), new Vector3(0.26f, 0.12f, 0.34f), 0.03f, new Vector3(36f, 0f, 0f));
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.12f, 1.0f, 1.19f), new Vector3(0.11f, 0.1f, 0.06f), 0.02f, new Vector3(20f, 0f, 0f)));
                c.En(vivo, () =>
                {
                    for (int i = 0; i < huevos; i++)
                        Huevo(new Vector3((i % 2 == 0 ? -0.24f : 0.24f) + c.Rango(-0.06f, 0.06f), 0.03f, -0.55f + i * 1.1f / Mathf.Max(1, huevos - 1)), Vector3.up, 0.21f, c.Rango(0.45f, 0.62f));
                });
                c.En(roto, () => { for (int i = 0; i < 3; i++) Cascara(new Vector3(i % 2 == 0 ? -0.2f : 0.22f, 0.03f, -0.45f + i * 0.45f), 0.2f, 0.2f); });
            }
            else if (tipo == "fauces")
            {
                c.Revolucion(Mat.Cuero, Vector3.zero, Eje.Y, 14, new Vector2(1.15f, 0f), new Vector2(0.92f, 0.32f), new Vector2(0.72f, 0.42f), new Vector2(0.56f, 0.3f), new Vector2(0.42f, 0.06f));
                c.Cilindro(Mat.MaderaOscura, new Vector3(0f, 0.04f, 0f), 0.46f, 0.08f, Eje.Y, 12);
                c.En(vivo, () =>
                {
                    for (int i = 0; i < 11; i++)
                    {
                        float g = i * 360f / 11f; var d = Dir(g);
                        float h = i % 2 == 0 ? 0.75f : 0.45f;
                        c.Revolucion(Mat.Blanco, d * 0.68f + new Vector3(0f, 0.36f, 0f), (-d * 0.55f + Vector3.up).normalized, 5, new Vector2(0.1f, 0f), new Vector2(0.06f, h * 0.55f), new Vector2(0f, h));
                    }
                    c.Cupula(p, new Vector3(0f, 0.08f, 0f), 0.42f, 0.2f, 10, 3);
                    Tentaculo(p, new Vector3(0f, 0.2f, 0f), new Vector3(0.05f, 0.95f, 0.05f), new Vector3(0.6f, 1.05f, 0.45f), 0.13f);
                    c.Esfera(Mat.LuzRoja, new Vector3(0.6f, 1.05f, 0.45f), 0.12f, 8, 4);
                });
                for (int i = 0; i < 5; i++) { var d = Dir(i * 72f + 10f); c.Esfera(p, d * 0.98f + new Vector3(0f, 0.17f, 0f), 0.15f, 8, 4); }
                c.En(roto, () => { for (int i = 0; i < 6; i++) { var d = Dir(i * 60f + 30f); c.Revolucion(Mat.Blanco, d * 1.25f + new Vector3(0f, 0.05f, 0f), Dir(i * 137f), 5, new Vector2(0.06f, 0f), new Vector2(0f, 0.34f)); } });
                radio = 1.3f;
            }
            else // patas: saco sobre patas
            {
                Charco(Mat.MaderaOscura, 0.8f, 0.05f, 10);
                var centro = new Vector3(0f, 1.25f, 0f);
                for (int i = 0; i < brazos; i++)
                {
                    float g = i * 360f / brazos + 30f; var d = Dir(g);
                    var rodilla = d * 1.0f + new Vector3(0f, 1.85f, 0f); var pie = d * 1.4f;
                    c.Barra(Mat.Cuero, centro + d * 0.35f, rodilla, 0.085f, 6);
                    c.Esfera(Mat.Cuero, rodilla, 0.11f, 7, 4);
                    c.Revolucion(Mat.Cuero, rodilla, (pie - rodilla).normalized, 6, new Vector2(0.085f, 0f), new Vector2(0.02f, (pie - rodilla).magnitude));
                }
                c.En(vivo, () =>
                {
                    c.Revolucion(p, centro, Eje.Y, 12, new Vector2(0f, -0.72f), new Vector2(0.38f, -0.52f), new Vector2(0.55f, -0.1f), new Vector2(0.42f, 0.32f), new Vector2(0f, 0.55f));
                    for (int i = 0; i < huevos; i++)
                    {
                        float g = i * 360f / huevos, y = i % 2 == 0 ? -0.3f : 0.05f;
                        c.Esfera(Mat.LuzVerde, centro + Dir(g) * (i % 2 == 0 ? 0.48f : 0.51f) + new Vector3(0f, y, 0f), 0.12f, 7, 4);
                    }
                });
                c.En(roto, () => Cascara(new Vector3(0f, 0.03f, 0f), 0.5f, 0.4f));
                radio = 1.1f;
            }

            if (f.Si("espinas"))
                for (int i = 0; i < 9; i++)
                {
                    var d = Dir(i * 40f + 12f);
                    float r = radio * c.Rango(0.76f, 0.88f);
                    c.Revolucion(Mat.Blanco, d * r, (d * 0.45f + Vector3.up).normalized, 5, new Vector2(0.075f, 0f), new Vector2(0f, c.Rango(0.35f, 0.65f)));
                }

            c.En(roto, () =>
            {
                Charco(Mat.Verde, radio * 1.25f, 0.015f, 11);
                for (int i = 0; i < 5; i++) c.Cupula(Mat.LuzVerde, new Vector3(c.Rango(-radio, radio), 0.01f, c.Rango(radio * 0.6f, radio * 1.1f)), c.Rango(0.05f, 0.1f), 0.06f, 7, 3);
            });
        }

        static Vector3 Dir(float grados) => Quaternion.Euler(0f, grados, 0f) * Vector3.forward;

        void Charco(Mat m, float radio, float alto, int puntas)
        {
            var v = new Vector2[puntas];
            for (int i = 0; i < puntas; i++) { float g = i * Mathf.PI * 2f / puntas, r = radio * (i % 2 == 0 ? 1f : 0.72f) * c.Rango(0.85f, 1.12f); v[i] = new Vector2(Mathf.Cos(g) * r, Mathf.Sin(g) * r); }
            c.Planta(m, v, alto, alto * 0.5f, 0.94f);
        }

        // Curva de 3 puntos (Bezier) afinada hacia la punta.
        void Tentaculo(Mat m, Vector3 a, Vector3 b, Vector3 d, float r, int n = 4, int lados = 6)
        { var antes = a;
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)n;
                var q = a * ((1f - t) * (1f - t)) + b * (2f * t * (1f - t)) + d * (t * t);
                var v = q - antes; float largo = v.magnitude;
                float r0 = r * (1f - 0.6f * (i - 1) / n), r1 = r * (1f - 0.6f * i / n);
                c.Revolucion(m, antes, v / largo, lados, new Vector2(r0, -r0 * 0.15f), new Vector2(r1, largo + r1 * 0.15f));
                antes = q;
            }
        }

        void Huevo(Vector3 b, Vector3 eje, float r, float alto)
        {
            c.Revolucion(p, b, eje, 8, new Vector2(r * 0.65f, 0f), new Vector2(r, alto * 0.33f), new Vector2(r * 0.8f, alto * 0.68f), new Vector2(r * 0.42f, alto * 0.9f));
            c.Revolucion(Mat.LuzVerde, b, eje, 8, new Vector2(r * 0.42f, alto * 0.89f), new Vector2(r * 0.26f, alto * 0.97f), new Vector2(0f, alto));
        }

        // Cascara abierta con borde en picos.
        void Cascara(Vector3 b, float r, float alto)
        {
            c.Revolucion(p, b, Eje.Y, 8, new Vector2(r * 0.6f, 0f), new Vector2(r, alto * 0.6f));
            for (int i = 0; i < 5; i++) { var d = Dir(i * 72f); c.Cono(Mat.Arena, b + d * (r * 0.9f) + new Vector3(0f, alto * 0.75f, 0f), r * 0.25f, 0f, alto * 0.6f, Eje.Y, 5); }
            c.Cilindro(Mat.LuzVerde, b + new Vector3(0f, alto * 0.62f, 0f), r * 0.7f, 0.02f, Eje.Y, 8);
        }

        // Petalo: dos triangulos anchos con grosor visual (ambas caras).
        void Hoja(Mat mat, Vector3 a, Vector3 medio, Vector3 punta, Vector3 lado, float ancho)
        {
            var m = c.Actual.De(mat);
            Vector3 i0 = a - lado * (ancho * 0.55f), d0 = a + lado * (ancho * 0.55f), i1 = medio - lado * ancho, d1 = medio + lado * ancho;
            var n = Vector3.Cross(lado, medio - a); var n2 = Vector3.Cross(lado, punta - medio);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tri(i0, d0, d1, n * s); m.Tri(i0, d1, i1, n * s);
                m.Tri(i1, d1, punta, n2 * s);
            }
        }

        void Chimenea(Vector3 b, Vector3 eje, float r, float alto)
        {
            c.Revolucion(p, b, eje, 10, new Vector2(r, 0f), new Vector2(r * 0.66f, alto * 0.28f), new Vector2(r * 0.72f, alto * 0.45f), new Vector2(r * 0.42f, alto * 0.72f),
                new Vector2(r * 0.46f, alto), new Vector2(r * 0.28f, alto), new Vector2(r * 0.2f, alto * 0.86f));
            c.En(vivo, () => c.Revolucion(Mat.LuzVerde, b, eje, 8, new Vector2(r * 0.23f, alto * 0.88f), new Vector2(r * 0.18f, alto * 0.99f), new Vector2(0f, alto * 1.02f)));
        }
    }
}
