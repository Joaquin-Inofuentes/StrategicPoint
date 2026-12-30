using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Escudos balisticos para golpear. E: forma(plano|curvo|redondo|torre|cometa|hexagono|tronera|brazal|ariete),
    // visor(ventana|ranura|doble|mirilla|ninguno), frente(franja|luces|umbo|cresta|placas|cuchillas|bobinas|cabeza|nada), borde(marco|pinchos), ruedas.
    [FamiliaMil("escudos_de_asalto", "arrojadizas")]
    public sealed class Familia_EscudosDeAsalto : IFamiliaDePieza
    {
        const float Grosor = 0.035f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float w = f.Num("ancho", 0.55f), h = f.Num("alto", 0.9f);
            string forma = f.Texto("forma", "plano"), visor = f.Texto("visor", "ventana"), frente = f.Texto("frente", "nada"), borde = f.Texto("borde", "marco");
            float curva = forma == "curvo" || forma == "torre" ? (forma == "curvo" ? 0.14f : 0.08f) : 0f;
            float Z(float x) { float t = 2f * x / w; return -curva * t * t; }   // cara media segun x
            float a = w * 0.5f;
            Vector2[] contorno = null;
            if (curva > 0f)
            {
                const int n = 8;
                var p = new Vector2[(n + 1) * 2];
                for (int i = 0; i <= n; i++) { float x = -a + w * i / n; p[i] = new Vector2(x, Z(x) - Grosor * 0.5f); p[p.Length - 1 - i] = new Vector2(x, Z(x) + Grosor * 0.5f); }
                c.Planta(Mat.Acento, p, h, h * 0.5f, 0.97f);
                for (int i = 0; i < n; i++)
                {
                    float x0 = -a + w * i / n, x1 = x0 + w / n;
                    c.Barra(Mat.MetalOscuro, new Vector3(x0, h, Z(x0)), new Vector3(x1, h, Z(x1)), 0.022f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(x0, 0f, Z(x0)), new Vector3(x1, 0f, Z(x1)), 0.022f, 6);
                }
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * a, 0f, Z(a)), new Vector3(s * a, h, Z(a)), 0.022f, 8));
                if (forma == "torre")
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h + 0.04f, 0.0f), new Vector3(w * 0.5f, 0.07f, 0.06f), 0.015f);
                    c.Cilindro(Mat.LuzAmbar, new Vector3(0f, h + 0.11f, 0.0f), 0.04f, 0.07f, Eje.Y, 10);
                }
            }
            else
            {
                if (forma == "redondo")
                {
                    var p = new Vector2[20];
                    for (int i = 0; i < 20; i++) { float g = i * Mathf.PI / 10f; p[i] = new Vector2(Mathf.Cos(g) * a, h * 0.5f + Mathf.Sin(g) * h * 0.5f); }
                    contorno = p;
                }
                else if (forma == "cometa") contorno = new[] { new Vector2(0f, 0f), new Vector2(a * 0.75f, h * 0.38f), new Vector2(a, h * 0.82f), new Vector2(a * 0.6f, h), new Vector2(0f, h * 0.95f), new Vector2(-a * 0.6f, h), new Vector2(-a, h * 0.82f), new Vector2(-a * 0.75f, h * 0.38f) };
                else if (forma == "hexagono") contorno = new[] { new Vector2(-a * 0.55f, 0f), new Vector2(a * 0.55f, 0f), new Vector2(a, h * 0.5f), new Vector2(a * 0.55f, h), new Vector2(-a * 0.55f, h), new Vector2(-a, h * 0.5f) };
                else if (forma == "tronera") contorno = new[] { new Vector2(-a, 0f), new Vector2(a, 0f), new Vector2(a, h * 0.62f), new Vector2(a * 0.25f, h * 0.62f), new Vector2(a * 0.25f, h), new Vector2(-a * 0.8f, h), new Vector2(-a, h * 0.9f) };
                else if (forma == "brazal") contorno = new[] { new Vector2(-a * 0.45f, 0f), new Vector2(a * 0.45f, 0f), new Vector2(a, h * 0.7f), new Vector2(a * 0.7f, h), new Vector2(-a * 0.7f, h), new Vector2(-a, h * 0.7f) };
                else if (forma == "ariete") contorno = new[] { new Vector2(-a * 0.65f, 0f), new Vector2(a * 0.65f, 0f), new Vector2(a, h * 0.8f), new Vector2(a, h), new Vector2(-a, h), new Vector2(-a, h * 0.8f) };
                else contorno = new[] { new Vector2(-a * 0.85f, 0f), new Vector2(a * 0.85f, 0f), new Vector2(a, h * 0.08f), new Vector2(a, h * 0.92f), new Vector2(a * 0.85f, h), new Vector2(-a * 0.85f, h), new Vector2(-a, h * 0.92f), new Vector2(-a, h * 0.08f) };
                c.Frente(Mat.Acento, contorno, Grosor, 0f, 0.95f);
                for (int i = 0; i < contorno.Length; i++)
                {
                    var p = contorno[i]; var q = contorno[(i + 1) % contorno.Length];
                    c.Barra(Mat.MetalOscuro, new Vector3(p.x, p.y, 0f), new Vector3(q.x, q.y, 0f), 0.020f, 6);
                    c.Esfera(Mat.Metal, new Vector3(p.x, p.y, 0f), 0.028f, 6, 3);
                    if (borde == "pinchos")
                    {
                        var m = (p + q) * 0.5f; var d = m - new Vector2(0f, h * 0.5f); var dir = new Vector3(d.x, d.y, 0f).normalized;
                        c.Revolucion(Mat.Acero, new Vector3(m.x, m.y, 0f), dir, 6, new Vector2(0.032f, 0f), new Vector2(0f, 0.11f));
                    }
                }
            }
            float zf = Grosor * 0.5f;
            // visor
            float vy = h * (forma == "tronera" ? 0.82f : 0.76f), vx = forma == "tronera" ? -a * 0.3f : 0f;
            void Ventana(float x, float y, float aw, float ah, Mat vidrio)
            {
                c.Caja(Mat.MetalOscuro, new Vector3(x, y, Z(x) + zf + 0.004f), new Vector3(aw + 0.04f, ah + 0.04f, 0.024f), 0.008f);
                c.Caja(vidrio, new Vector3(x, y, Z(x) + zf + 0.016f), new Vector3(aw, ah, 0.012f), 0.003f);
                c.Simetrico(s => c.Cilindro(Mat.Metal, new Vector3(x + s * aw * 0.5f, y - ah * 0.5f - 0.01f, Z(x) + zf + 0.018f), 0.008f, 0.012f, Eje.Z, 6));
            }
            if (visor == "ventana") Ventana(vx, vy, w * 0.5f, h * 0.12f, Mat.Vidrio);
            else if (visor == "ranura") Ventana(vx, vy, w * 0.62f, 0.035f, Mat.Negro);
            else if (visor == "doble") { Ventana(vx, h * 0.83f, w * 0.55f, h * 0.085f, Mat.Vidrio); Ventana(vx, h * 0.66f, w * 0.3f, h * 0.07f, Mat.Vidrio); }
            else if (visor == "mirilla") c.Simetrico(s => Ventana(vx + s * w * 0.14f, vy, w * 0.13f, 0.045f, Mat.Negro));
            // frente
            if (frente == "franja")
            {
                c.Caja(Mat.Blanco, new Vector3(0f, h * 0.5f, zf + 0.004f), new Vector3(w * 0.8f, h * 0.11f, 0.012f), 0.003f);
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3((i - 2) * w * 0.14f, h * 0.5f, zf + 0.012f), new Vector3(w * 0.055f, h * 0.085f, 0.008f)));
                c.Repetir(6, i => c.Cilindro(Mat.Metal, new Vector3((i % 2 == 0 ? -1f : 1f) * a * 0.82f, h * (0.15f + 0.3f * (i / 2)), zf + 0.006f), 0.016f, 0.02f, Eje.Z, 8));
            }
            else if (frente == "luces")
            {
                c.Simetrico(s =>
                {
                    float x = s * w * 0.3f;
                    c.Cilindro(Mat.MetalOscuro, new Vector3(x, h * 0.9f, Z(x) + zf + 0.025f), 0.055f, 0.06f, Eje.Z, 14);
                    c.Cilindro(Mat.LuzCian, new Vector3(x, h * 0.9f, Z(x) + zf + 0.06f), 0.04f, 0.015f, Eje.Z, 14);
                });
                c.Caja(Mat.Blanco, new Vector3(0f, h * 0.45f, zf + 0.008f), new Vector3(w * 0.36f, h * 0.08f, 0.02f), 0.006f);
            }
            else if (frente == "umbo")
            {
                c.Revolucion(Mat.Metal, new Vector3(0f, h * 0.5f, zf), Eje.Z, 16, new Vector2(w * 0.24f, 0f), new Vector2(w * 0.21f, 0.04f), new Vector2(w * 0.12f, 0.085f), new Vector2(0f, 0.11f));
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, h * 0.5f, zf + 0.005f), w * 0.37f, 0.035f, Eje.Z, 20);
                c.Repetir(8, i => { float g = i * Mathf.PI / 4f; c.Esfera(Mat.Laton, new Vector3(Mathf.Cos(g) * w * 0.3f, h * 0.5f + Mathf.Sin(g) * h * 0.3f, zf + 0.006f), 0.022f, 8, 4); });
            }
            else if (frente == "cresta")
            {
                c.Perfil(Mat.Metal, new[] { new Vector2(zf, h * 0.08f), new Vector2(zf + 0.10f, h * 0.55f), new Vector2(zf, h * 0.9f) }, 0.04f, 0f, 0.7f);
                c.Simetrico(s => c.Barra(Mat.Laton, new Vector3(0f, h * 0.55f, zf + 0.012f), new Vector3(s * a * 0.8f, h * 0.8f, zf + 0.008f), 0.02f, 8));
            }
            else if (frente == "placas")
            {
                c.Repetir(4, i => c.Caja(i % 2 == 0 ? Mat.Gris : Mat.Metal, new Vector3(0f, h * (0.12f + i * 0.155f), zf + 0.022f), new Vector3(w * (0.55f + 0.07f * i), h * 0.12f, 0.035f), 0.012f, new Vector3(14f, 0f, 0f)));
                c.Repetir(8, i => c.Cilindro(Mat.Laton, new Vector3((i % 2 == 0 ? -1f : 1f) * w * 0.22f, h * (0.12f + (i / 2) * 0.155f), zf + 0.045f), 0.014f, 0.02f, Eje.Z, 6));
            }
            else if (frente == "cuchillas")
            {
                c.Simetrico(s =>
                {
                    c.Perfil(Mat.Acero, new[] { new Vector2(-0.01f, h * 0.55f), new Vector2(0.02f, h * 0.62f), new Vector2(0.015f, h * 1.05f), new Vector2(0f, h * 1.45f), new Vector2(-0.012f, h * 1.05f) }, 0.022f, s * w * 0.3f, 0.6f);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * w * 0.3f, h * 0.6f, zf), new Vector3(0.06f, 0.14f, 0.04f), 0.01f);
                });
            }
            else if (frente == "bobinas")
            {
                c.Repetir(3, i =>
                {
                    float y = h * (0.18f + 0.17f * i);
                    c.Barra(Mat.Laton, new Vector3(-a * 0.7f, y, zf + 0.055f), new Vector3(a * 0.7f, y, zf + 0.055f), 0.014f, 8);
                    c.Simetrico(s => { c.Cilindro(Mat.Blanco, new Vector3(s * a * 0.7f, y, zf + 0.03f), 0.026f, 0.06f, Eje.Z, 10); c.Esfera(Mat.LuzCian, new Vector3(s * a * 0.7f, y, zf + 0.065f), 0.032f, 8, 4); });
                });
                c.Caja(Mat.Amarillo, new Vector3(0f, h * 0.95f, zf + 0.02f), new Vector3(w * 0.55f, 0.07f, 0.05f), 0.014f);
            }
            else if (frente == "cabeza")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h * 0.45f, zf + 0.09f), 0.09f, 0.19f, Eje.Z, 14);
                c.Cilindro(Mat.Metal, new Vector3(0f, h * 0.45f, zf + 0.19f), 0.115f, 0.06f, Eje.Z, 14);
                c.Revolucion(Mat.Acero, new Vector3(0f, h * 0.45f, zf + 0.22f), Eje.Z, 8, new Vector2(0.085f, 0f), new Vector2(0f, 0.11f));
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * a * 0.6f, h * 0.2f, zf), new Vector3(0f, h * 0.45f, zf + 0.13f), 0.018f, 8));
            }
            if (forma == "tronera")
            {
                // apoyo forrado en la escotadura, refuerzos en X y gancho de cargadores
                c.Barra(Mat.Goma, new Vector3(a * 0.25f, h * 0.63f, 0f), new Vector3(a, h * 0.63f, 0f), 0.038f, 10);
                c.Simetrico(s => c.Barra(Mat.Gris, new Vector3(-a * 0.82f, h * (0.34f - s * 0.26f), zf), new Vector3(a * 0.82f, h * (0.34f + s * 0.26f), zf), 0.018f, 6));
                c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3((i - 1) * w * 0.2f, h * 0.34f, zf + 0.035f), new Vector3(w * 0.15f, h * 0.17f, 0.055f), 0.012f));
                c.Repetir(3, i => c.Caja(Mat.Laton, new Vector3((i - 1) * w * 0.2f, h * 0.41f, zf + 0.066f), new Vector3(w * 0.10f, 0.022f, 0.012f), 0.003f));
            }
            // asas traseras y correa
            float zt = Z(0f) - Grosor * 0.5f;
            float hy = h * 0.52f, dx = Mathf.Min(0.11f, a * 0.45f);
            c.Cable(Mat.Goma, 0.018f, 8, new Vector3(dx, hy + 0.09f, zt), new Vector3(dx, hy + 0.07f, zt - 0.08f), new Vector3(dx, hy - 0.07f, zt - 0.08f), new Vector3(dx, hy - 0.09f, zt));
            c.Cable(Mat.Cuero, 0.022f, 6, new Vector3(-dx - 0.05f, hy, zt), new Vector3(-dx, hy, zt - 0.07f), new Vector3(-0.01f, hy, zt - 0.07f), new Vector3(0.03f, hy, zt));
            c.Caja(Mat.Tela, new Vector3(-dx * 0.6f, hy, zt - 0.015f), new Vector3(0.16f, 0.13f, 0.03f), 0.01f);
            if (f.Si("ruedas"))
            {
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, new Vector3(s * a * 0.75f, 0.12f, Z(a * 0.75f)), new Vector3(s * a * 0.8f, -0.02f, -0.16f), 0.018f);
                    c.Rueda(s < 0 ? "RuedaIzq" : "RuedaDer", new Vector3(s * a * 0.8f, -0.02f, -0.16f), 0.08f, 0.05f);
                });
                c.Barra(Mat.Metal, new Vector3(-a * 0.8f, -0.02f, -0.16f), new Vector3(a * 0.8f, -0.02f, -0.16f), 0.012f);
                c.Barra(Mat.Metal, new Vector3(0f, h * 0.55f, zt), new Vector3(0f, -0.02f, -0.16f), 0.014f);
            }
        }
    }
}
