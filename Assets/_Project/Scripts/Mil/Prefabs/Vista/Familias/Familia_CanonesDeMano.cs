using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Morteros de mano y canones portatiles. E: canos(1|2|3|7), boca(campana|anillos|recta|fauces|freno),
    // montura(culata|cureña|placa|horquilla|hombro|bipode), alza(0..30|45..60 grados), escudo, mecha, carga(bala|recamara).
    [FamiliaMil("canones_de_mano", "pesadas")]
    public sealed class Familia_CanonesDeMano : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var metal = Mat.Acento; var hierro = Mat.MetalOscuro; var madera = Mat.Madera;
            string montura = f.Texto("montura", "culata"), boca = f.Texto("boca", "recta");
            int canos = f.Entero("canos", 1);
            float largo = f.Num("largo", 0.5f), alza = f.Num("alza", 0f);
            float r = f.Num("calibre", 0.06f);

            float y = montura == "placa" ? 0.10f : montura == "curena" ? 0.30f : montura == "horquilla" ? 0.55f : montura == "bipode" ? 0.16f : 0.22f;
            var dir = new Vector3(0f, Mathf.Sin(alza * Mathf.Deg2Rad), Mathf.Cos(alza * Mathf.Deg2Rad));
            var sube = new Vector3(0f, dir.z, -dir.y);
            var culata = new Vector3(0f, y, montura == "placa" || montura == "bipode" ? -0.12f : -0.10f);
            Vector3 En(float t, float x = 0f, float h = 0f) => culata + dir * t + sube * h + new Vector3(x, 0f, 0f);

            // canos
            var g = c.NuevoGrupo("Cano", En(0f), Mov.Retroceso, -dir, 0.08f);
            float semi = r;
            c.En(g, () =>
            {
                if (canos == 1) UnCano(c, metal, En(0f), dir, largo, r, boca);
                else if (canos == 2)
                {
                    semi = r * 2.1f;
                    c.Simetrico(s => UnCano(c, metal, En(0f, s * r * 1.15f), dir, largo, r, boca));
                }
                else if (canos == 3)
                {
                    semi = r * 2f;
                    for (int i = 0; i < 3; i++)
                    {
                        float a = Mathf.PI / 2f + i * Mathf.PI * 2f / 3f;
                        UnCano(c, metal, En(0f, Mathf.Cos(a) * r * 1.2f, Mathf.Sin(a) * r * 1.2f), dir, largo, r, boca);
                    }
                }
                else
                {
                    semi = r * 2.6f;
                    UnCano(c, metal, En(0f), dir, largo * 1.05f, r * 0.82f, boca);
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * Mathf.PI / 3f;
                        UnCano(c, metal, En(0f, Mathf.Cos(a) * r * 1.75f, Mathf.Sin(a) * r * 1.75f), dir, largo, r * 0.82f, boca);
                    }
                }
                if (canos > 1)
                {
                    c.Revolucion(hierro, En(largo * 0.25f), dir, 12, new Vector2(semi * 1.04f, 0f), new Vector2(semi * 1.04f, 0.045f));
                    c.Revolucion(hierro, En(largo * 0.70f), dir, 12, new Vector2(semi * 1.04f, 0f), new Vector2(semi * 1.04f, 0.035f));
                }
                if (f.Texto("carga") == "recamara")
                {
                    c.Revolucion(hierro, En(0f), dir, 10, new Vector2(semi * 1.45f, 0.02f), new Vector2(semi * 1.45f, 0.17f));
                    c.Barra(Mat.Laton, En(0.095f, 0f, semi * 1.3f), En(0.095f, 0f, semi * 1.45f + 0.09f), 0.016f, 8);
                    c.Esfera(Mat.Rojo, En(0.095f, 0f, semi * 1.45f + 0.10f), 0.028f, 8, 5);
                }
                if (f.Si("mecha"))
                {
                    c.Cable(Mat.Tela, 0.008f, 6, En(0.06f, 0f, semi), En(0.03f, 0f, semi + 0.07f), En(-0.02f, 0.03f, semi + 0.085f), En(-0.04f, 0.04f, semi + 0.13f));
                    c.Esfera(Mat.LuzAmbar, En(-0.04f, 0.04f, semi + 0.14f), 0.022f, 8, 5);
                }
            });
            c.Boca(En(largo * (canos == 7 ? 1.05f : 1f)));
            float zBoca = En(largo).z;

            if (montura == "culata")
            {
                // cuna de madera bajo el cano + culata curva
                var cz = culata.z;
                c.Caja(madera, En(largo * 0.28f, 0f, -semi - 0.012f), new Vector3(r * 1.7f, 0.05f, largo * 0.55f), 0.018f, new Vector3(-alza, 0f, 0f));
                c.Perfil(madera, new[] { new Vector2(cz + 0.08f, y - semi), new Vector2(cz + 0.02f, y + semi * 0.5f), new Vector2(cz - 0.12f, y - 0.01f), new Vector2(cz - 0.36f, y - 0.05f), new Vector2(cz - 0.36f, y - 0.20f), new Vector2(cz - 0.26f, y - 0.19f), new Vector2(cz - 0.08f, y - semi - 0.05f), new Vector2(cz + 0.08f, y - semi - 0.04f) }, 0.07f, 0f, 0.84f);
                c.Caja(Mat.Laton, new Vector3(0f, y - 0.125f, cz - 0.368f), new Vector3(0.076f, 0.165f, 0.022f), 0.006f);
                Gatillo(c, cz + 0.02f, y - semi - 0.03f);
                c.Caja(madera, En(largo * 0.45f, 0f, -semi - 0.08f), new Vector3(0.045f, 0.11f, 0.05f), 0.016f);
            }
            else if (montura == "curena")
            {
                var eje = En(largo * 0.30f);
                float rr = 0.19f;
                float ancho = semi + 0.06f;
                c.Simetrico(s =>
                {
                    c.Perfil(madera, new[] { new Vector2(eje.z + 0.14f, rr - 0.04f), new Vector2(eje.z + 0.10f, y + 0.02f), new Vector2(eje.z - 0.06f, y + 0.02f), new Vector2(eje.z - 0.48f, 0.07f), new Vector2(eje.z - 0.48f, 0.01f), new Vector2(eje.z - 0.36f, 0.01f), new Vector2(eje.z - 0.02f, rr - 0.06f) }, 0.035f, s * (semi + 0.022f), 0.86f);
                    float x = s * (ancho + 0.03f);
                    var rueda = c.NuevoGrupo(s < 0f ? "RuedaI" : "RuedaD", new Vector3(x, rr, eje.z), Mov.Rueda, Vector3.right);
                    c.En(rueda, () =>
                    {
                        Aro(c, hierro, new Vector3(x, rr, eje.z), rr - 0.022f, 0.022f, 16);
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * Mathf.PI / 4f;
                            var d = new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * (rr - 0.025f);
                            c.Barra(madera, new Vector3(x, rr, eje.z) - d, new Vector3(x, rr, eje.z) + d, 0.015f, 6);
                        }
                        c.Cilindro(Mat.Laton, new Vector3(x, rr, eje.z), 0.038f, 0.06f, Eje.X, 10);
                    });
                });
                c.Barra(hierro, new Vector3(-ancho - 0.03f, rr, eje.z), new Vector3(ancho + 0.03f, rr, eje.z), 0.018f, 8);
                c.Barra(hierro, new Vector3(-semi - 0.02f, 0.05f, eje.z - 0.44f), new Vector3(semi + 0.02f, 0.05f, eje.z - 0.44f), 0.022f, 8);
            }
            else if (montura == "placa")
            {
                var pie = En(0f);
                c.Esfera(hierro, pie, r * 1.15f, 10, 6);
                c.Planta(hierro, new[] { new Vector2(-0.14f, pie.z - 0.14f), new Vector2(0.14f, pie.z - 0.14f), new Vector2(0.18f, pie.z + 0.02f), new Vector2(0.10f, pie.z + 0.11f), new Vector2(-0.10f, pie.z + 0.11f), new Vector2(-0.18f, pie.z + 0.02f) }, 0.035f, 0.018f, 0.86f);
                c.Barra(hierro, new Vector3(0f, 0.02f, pie.z), pie, r * 0.6f, 8);
                var m = En(largo * 0.45f);
                c.Revolucion(Mat.Cuero, m, dir, 12, new Vector2(r * 1.2f, -0.07f), new Vector2(r * 1.2f, 0.07f));
                // asa lateral y nivel
                c.Cable(hierro, 0.012f, 6, En(largo * 0.45f - 0.07f, r * 1.1f), En(largo * 0.45f - 0.07f, r + 0.07f), En(largo * 0.45f + 0.07f, r + 0.07f), En(largo * 0.45f + 0.07f, r * 1.1f));
                c.Caja(Mat.Laton, En(0.08f, -r - 0.025f), new Vector3(0.04f, 0.06f, 0.06f), 0.008f, new Vector3(-alza, 0f, 0f));
            }
            else if (montura == "horquilla")
            {
                var m = En(largo * 0.35f);
                float ancho = semi + 0.03f;
                c.Simetrico(s => c.Barra(hierro, new Vector3(s * ancho, m.y, m.z), new Vector3(s * ancho * 0.7f, m.y - semi - 0.10f, m.z), 0.018f, 8));
                c.Caja(hierro, new Vector3(0f, m.y - semi - 0.11f, m.z), new Vector3(ancho * 1.8f, 0.035f, 0.05f), 0.01f);
                c.Cilindro(hierro, m, 0.022f, ancho * 2f + 0.06f, Eje.X, 8);
                var cabeza = new Vector3(0f, m.y - semi - 0.12f, m.z);
                c.Barra(Mat.Acero, cabeza, new Vector3(0f, 0.03f, m.z), 0.026f, 10);
                c.Simetrico(s => c.Barra(hierro, new Vector3(0f, 0.14f, m.z), new Vector3(s * 0.22f, 0.015f, m.z + 0.12f), 0.016f, 6));
                c.Barra(hierro, new Vector3(0f, 0.14f, m.z), new Vector3(0f, 0.015f, m.z - 0.26f), 0.016f, 6);
                c.Cable(madera, 0.022f, 8, En(0.02f, 0f, -semi * 0.5f), En(-0.13f, 0f, -semi - 0.02f), En(-0.17f, 0f, -semi - 0.13f));
            }
            else if (montura == "hombro")
            {
                float yb = y - semi;
                c.Caja(hierro, new Vector3(0f, yb - 0.01f, 0.02f), new Vector3(0.07f, 0.05f, 0.24f), 0.012f);
                Gatillo(c, 0f, yb - 0.025f);
                c.Barra(madera, new Vector3(0f, yb - 0.02f, 0.13f), new Vector3(0f, yb - 0.15f, 0.15f), 0.027f, 10);
                c.Caja(Mat.Cuero, new Vector3(0f, yb - 0.035f, -0.16f), new Vector3(0.13f, 0.05f, 0.16f), 0.02f);
                c.Cable(hierro, 0.014f, 8, En(largo * 0.35f, 0f, semi), En(largo * 0.35f, 0f, semi + 0.09f), En(largo * 0.62f, 0f, semi + 0.09f), En(largo * 0.62f, 0f, semi));
            }
            else // bipode
            {
                var pie = En(0f);
                c.Caja(madera, new Vector3(0f, 0.035f, pie.z - 0.02f), new Vector3(0.16f, 0.07f, 0.18f), 0.022f);
                c.Barra(hierro, new Vector3(0f, 0.06f, pie.z), pie, r * 0.7f, 10);
                var m = En(largo * 0.68f);
                c.Revolucion(hierro, m, dir, 12, new Vector2(r * 1.2f, -0.025f), new Vector2(r * 1.2f, 0.025f));
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * 0.22f, 0.012f, m.z + 0.06f);
                    c.Barra(Mat.Acero, m, p, 0.015f, 8);
                    c.Caja(hierro, p, new Vector3(0.06f, 0.024f, 0.07f), 0.007f);
                });
                c.Barra(Mat.Laton, new Vector3(-0.12f, m.y * 0.5f, m.z + 0.03f), new Vector3(0.12f, m.y * 0.5f, m.z + 0.03f), 0.009f, 6);
                c.Cilindro(Mat.Laton, new Vector3(0.13f, m.y * 0.5f, m.z + 0.03f), 0.028f, 0.025f, Eje.X, 8);
            }

            if (f.Si("escudo"))
            {
                var m = En(largo * 0.55f);
                float h = semi + 0.012f;
                // dos hojas a los lados y una arriba: el cano pasa por el hueco
                c.Simetrico(s => c.Frente(Mat.Gris, new[] { new Vector2(s * h, m.y - 0.20f), new Vector2(s * (h + 0.17f), m.y - 0.17f), new Vector2(s * (h + 0.17f), m.y + 0.12f), new Vector2(s * (h + 0.10f), m.y + 0.21f), new Vector2(s * h, m.y + 0.21f) }, 0.022f, m.z, 0.92f));
                c.Caja(Mat.Gris, new Vector3(0f, m.y + h + 0.07f, m.z), new Vector3(h * 2f + 0.01f, 0.07f, 0.022f), 0.004f);
                c.Simetrico(s => c.Simetrico(t => c.Cilindro(hierro, new Vector3(s * (h + 0.12f), m.y + t * 0.10f, m.z + 0.014f), 0.014f, 0.01f, Eje.Z, 6)));
            }
        }

        static void Gatillo(ConstructorDePieza c, float z, float y)
        {
            c.Perfil(Mat.Negro, new[] { new Vector2(z - 0.045f, y), new Vector2(z + 0.005f, y), new Vector2(z - 0.025f, y - 0.12f), new Vector2(z - 0.08f, y - 0.11f) }, 0.042f, 0f, 0.82f);
            c.Cable(Mat.MetalOscuro, 0.006f, 6, new Vector3(0f, y - 0.01f, z + 0.06f), new Vector3(0f, y - 0.06f, z + 0.045f), new Vector3(0f, y - 0.05f, z - 0.02f));
        }

        // aro hueco en el plano YZ (para ruedas)
        static void Aro(ConstructorDePieza c, Mat m, Vector3 o, float radio, float grosor, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, b = (i + 1) * Mathf.PI * 2f / n;
                c.Barra(m, o + new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * radio, o + new Vector3(0f, Mathf.Sin(b), Mathf.Cos(b)) * radio, grosor, 6);
            }
        }

        static void UnCano(ConstructorDePieza c, Mat m, Vector3 o, Vector3 d, float l, float r, string boca)
        {
            // recamara abombada y cuerpo
            c.Revolucion(m, o, d, 14, new Vector2(0f, -r * 0.55f), new Vector2(r * 0.85f, -r * 0.3f), new Vector2(r * 1.22f, 0.02f), new Vector2(r * 1.22f, l * 0.22f), new Vector2(r, l * 0.27f), new Vector2(r * 0.95f, l));
            var fin = o + d * l;
            c.Revolucion(Mat.Negro, fin, d, 10, new Vector2(r * 0.66f, -0.02f), new Vector2(r * 0.66f, 0.004f));
            if (boca == "campana")
            {
                c.Revolucion(m, fin, d, 14, new Vector2(r * 0.95f, -0.14f), new Vector2(r * 1.75f, 0.03f), new Vector2(r * 1.55f, 0.03f), new Vector2(r * 0.7f, -0.02f));
                c.Revolucion(Mat.Negro, fin, d, 10, new Vector2(r * 0.95f, -0.05f), new Vector2(r * 1.05f, -0.012f));
            }
            else if (boca == "anillos")
            {
                for (int i = 0; i < 4; i++)
                {
                    float t = i == 3 ? l - 0.02f : l * (0.36f + i * 0.19f);
                    c.Revolucion(Mat.Laton, o + d * t, d, 14, new Vector2(r * 1.22f, -0.02f), new Vector2(r * 1.22f, 0.02f));
                }
            }
            else if (boca == "fauces")
            {
                c.Revolucion(Mat.Laton, fin, d, 10, new Vector2(r, -0.12f), new Vector2(r * 1.55f, -0.07f), new Vector2(r * 1.35f, 0.03f), new Vector2(r * 0.75f, 0.01f));
                var lado = Vector3.right; var arriba = new Vector3(0f, d.z, -d.y);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI / 3f;
                    var rad = lado * Mathf.Cos(a) + arriba * Mathf.Sin(a);
                    c.Revolucion(Mat.Blanco, fin + rad * r * 1.05f, d + rad * 0.3f, 6, new Vector2(r * 0.22f, 0f), new Vector2(0f, 0.09f));
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Revolucion(Mat.Laton, fin - d * 0.07f + (arriba + lado * s * 0.8f) * r * 1.1f, arriba + lado * s * 0.5f - d * 0.6f, 6, new Vector2(r * 0.35f, 0f), new Vector2(0f, 0.14f));
                    c.Esfera(Mat.LuzRoja, fin - d * 0.045f + (arriba * 0.8f + lado * s) * r * 1.15f, r * 0.2f, 6, 4);
                }
            }
            else if (boca == "freno")
            {
                c.Revolucion(Mat.MetalOscuro, fin, d, 8, new Vector2(r * 1.45f, -0.04f), new Vector2(r * 1.45f, 0.07f), new Vector2(r * 0.8f, 0.07f));
                c.Revolucion(Mat.Negro, fin + d * 0.072f, d, 10, new Vector2(r * 0.6f, -0.003f), new Vector2(r * 0.6f, 0.003f));
            }
            else
                c.Revolucion(Mat.MetalOscuro, fin, d, 14, new Vector2(r * 1.12f, -0.05f), new Vector2(r * 1.12f, -0.002f));
        }
    }
}
