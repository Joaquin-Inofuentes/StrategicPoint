using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Obstaculos. E: tipo(concertina|piramide|erizo|caballete|friso|postes|electrica|pinchos|estacas|cruceta), modulos(1..3),
    // poste(madera|hierro|angulo), hilos, cartel, luz, alambre.
    [FamiliaMil("alambradas", "desplegables")]
    public sealed class Familia_Alambradas : IFamiliaDePieza
    {
        // aro hueco de alambre hecho con tramos (c.Anillo sale con tapa maciza)
        static void Aro(ConstructorDePieza c, Mat m, Vector3 centro, Vector3 eje, float r, float g, int n)
        {
            var w = eje.normalized; var u = Vector3.Cross(w, Vector3.up).normalized; var v = Vector3.Cross(w, u);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, b = (i + 1) * Mathf.PI * 2f / n;
                Tira(c, m, centro + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * r, centro + (u * Mathf.Cos(b) + v * Mathf.Sin(b)) * r, g);
            }
        }

        // varilla cuadrada barata (12 triangulos) entre dos puntos
        static void Tira(ConstructorDePieza c, Mat m, Vector3 p, Vector3 q, float g)
        {
            var d = q - p; float l = d.magnitude; if (l < 1e-4f) return;
            c.Caja(m, (p + q) * 0.5f, new Vector3(g, g, l + g * 0.5f), 0f, new Vector3(-Mathf.Asin(d.y / l) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f));
        }

        static void Rollo(ConstructorDePieza c, float x0, float x1, float y, float z, float r, int vueltas)
        {
            for (int i = 0; i < vueltas; i++)
            {
                float x = x0 + (x1 - x0) * i / (vueltas - 1f);
                var eje = new Vector3(1f, i % 2 == 0 ? 0.22f : -0.22f, i % 2 == 0 ? 0.25f : -0.25f);
                Aro(c, Mat.Acero, new Vector3(x, y, z), eje, r, 0.024f, vueltas < 6 ? 6 : 8);
            }
            Tira(c, Mat.Metal, new Vector3(x0 - 0.08f, y + r * 0.9f, z), new Vector3(x1 + 0.08f, y + r * 0.9f, z), 0.022f);
        }

        // hilo de puas entre dos puntos
        static void Hilo(ConstructorDePieza c, Vector3 a, Vector3 b, int puas)
        {
            Tira(c, Mat.Acero, a, b, 0.018f);
            for (int i = 0; i < puas; i++)
            {
                var p = a + (b - a) * ((i + 0.5f) / puas);
                c.Caja(Mat.Acero, p, new Vector3(0.018f, 0.1f, 0.018f), 0f, new Vector3(30f, 0f, 45f));
            }
        }

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "concertina");
            int mod = f.Entero("modulos", 1), hilos = f.Entero("hilos", 3);
            float top = 0.9f, medio = 1.2f;

            if (tipo == "concertina")
            {
                Rollo(c, -1.3f, 1.3f, 0.46f, 0f, 0.46f, 10);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acento, new Vector3(s * 1.4f, 0f, 0f), new Vector3(s * 1.4f, 1.05f, 0f), 0.04f, 6);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 1.4f, 0.03f, 0f), new Vector3(0.14f, 0.06f, 0.5f), 0.015f);
                    Tira(c, Mat.Metal, new Vector3(s * 1.4f, 0.92f, 0f), new Vector3(s * 1.3f, 0.87f, 0f), 0.022f);
                });
                medio = 1.4f;
            }
            else if (tipo == "piramide")
            {
                Rollo(c, -1.05f, 1.05f, 0.4f, 0.42f, 0.4f, 5);
                Rollo(c, -1.05f, 1.05f, 0.4f, -0.42f, 0.4f, 5);
                Rollo(c, -1.05f, 1.05f, 1.05f, 0f, 0.4f, 5);
                c.Simetrico(s =>
                {
                    var cima = new Vector3(s * 1.2f, 1.45f, 0f);
                    c.Barra(Mat.Acento, new Vector3(s * 1.2f, 0f, 0.72f), cima, 0.035f, 6);
                    c.Barra(Mat.Acento, new Vector3(s * 1.2f, 0f, -0.72f), cima, 0.035f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 1.2f, 0.68f, 0.38f), new Vector3(s * 1.2f, 0.68f, -0.38f), 0.028f, 6);
                });
                top = 1.45f; medio = 1.2f;
            }
            else if (tipo == "erizo")
            {
                // tres vigas en angulo cruzadas
                for (int k = 0; k < mod; k++)
                {
                    float x = (k - (mod - 1) * 0.5f) * 1.25f, yaw = c.Rango(-25f, 25f), y = 0.5f;
                    var q = Quaternion.Euler(0f, yaw, 0f);
                    for (int i = 0; i < 3; i++)
                    {
                        float a = i * 120f + 30f;
                        var d = q * (Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0.6f, 0.8f));
                        var p0 = new Vector3(x, y, 0f) - d * 0.82f; var p1 = new Vector3(x, y, 0f) + d * 0.82f;
                        var e = p1 - p0; float l = e.magnitude;
                        var giro = new Vector3(-Mathf.Asin(e.y / l) * Mathf.Rad2Deg, Mathf.Atan2(e.x, e.z) * Mathf.Rad2Deg, 0f);
                        var lado = Quaternion.Euler(giro) * new Vector3(0.055f, 0f, 0f);
                        c.Caja(Mat.Acento, (p0 + p1) * 0.5f, new Vector3(0.035f, 0.15f, l), 0.008f, giro);
                        c.Caja(Mat.Acento, (p0 + p1) * 0.5f + lado, new Vector3(0.13f, 0.035f, l), 0.008f, giro);
                    }
                    c.Esfera(Mat.MetalOscuro, new Vector3(x, y, 0f), 0.12f, 8, 4);
                }
                if (f.Si("alambre") && mod > 1)
                {
                    float x = (mod - 1) * 0.625f;
                    Hilo(c, new Vector3(-x, 0.5f, 0f), new Vector3(x, 0.5f, 0f), mod * 4);
                    Hilo(c, new Vector3(-x, 0.8f, 0.05f), new Vector3(x, 0.8f, -0.05f), mod * 4);
                }
                top = 1.0f; medio = mod * 0.65f;
            }
            else if (tipo == "caballete")
            {
                c.Simetrico(s =>
                {
                    var cima = new Vector3(s * 1.05f, 0.9f, 0f);
                    c.Barra(Mat.MaderaOscura, new Vector3(s * 1.05f, 0f, 0.42f), cima + new Vector3(0f, 0.1f, -0.07f), 0.05f, 6);
                    c.Barra(Mat.MaderaOscura, new Vector3(s * 1.05f, 0f, -0.42f), cima + new Vector3(0f, 0.1f, 0.07f), 0.05f, 6);
                });
                c.Caja(Mat.Madera, new Vector3(0f, 0.9f, 0f), new Vector3(2.4f, 0.13f, 0.11f), 0.03f);
                c.Caja(Mat.Acento, new Vector3(0f, 0.55f, 0.19f), new Vector3(2.2f, 0.17f, 0.05f), 0.012f);
                c.Repetir(5, i => c.Caja(Mat.Blanco, new Vector3(-0.8f + i * 0.4f, 0.55f, 0.22f), new Vector3(0.14f, 0.171f, 0.012f), 0f, new Vector3(0f, 0f, -30f)));
                Hilo(c, new Vector3(-1.1f, 0.3f, 0.3f), new Vector3(1.1f, 0.3f, 0.3f), 8);
                Hilo(c, new Vector3(-1.1f, 1.02f, 0f), new Vector3(1.1f, 1.02f, 0f), 8);
            }
            else if (tipo == "friso")
            {
                // tronco horizontal atravesado por estacas afiladas
                c.Barra(Mat.Madera, new Vector3(-1.25f, 0.56f, 0f), new Vector3(1.25f, 0.56f, 0f), 0.13f, 9);
                c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 1.05f, 0.56f, 0f), 0.145f, 0.07f, Eje.X, 9));
                c.Repetir(6, i =>
                {
                    float x = -0.9f + i * 0.36f;
                    var q = Quaternion.Euler(i % 2 == 0 ? 45f : -45f, 0f, 0f);
                    var centro = new Vector3(x, 0.56f, 0f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var d = q * new Vector3(0f, s, 0f);
                        c.Barra(Mat.Acento, centro, centro + d * 0.6f, 0.04f, 6);
                        c.Revolucion(Mat.Acero, centro + d * 0.6f, d, 6, new Vector2(0.05f, 0f), new Vector2(0f, 0.19f));
                    }
                });
                top = 1.1f; medio = 1.25f;
            }
            else if (tipo == "postes" || tipo == "electrica")
            {
                bool el = tipo == "electrica";
                string poste = f.Texto("poste", "madera");
                int n = mod + 1; float paso = 1.2f, x0 = -(n - 1) * paso * 0.5f, alt = el ? 1.7f : 1.15f;
                for (int i = 0; i < n; i++)
                {
                    float x = x0 + i * paso;
                    if (poste == "madera")
                    {
                        c.Barra(Mat.Acento, new Vector3(x, 0f, 0f), new Vector3(x + c.Rango(-0.04f, 0.04f), alt, 0f), 0.075f, 7);
                        if (i == 0 || i == n - 1) c.Barra(Mat.Acento, new Vector3(x, alt * 0.75f, 0f), new Vector3(x + (i == 0 ? -0.5f : 0.5f), 0f, 0f), 0.05f, 6);
                    }
                    else
                    {
                        c.Caja(Mat.Acento, new Vector3(x, alt * 0.5f, 0f), new Vector3(0.09f, alt, 0.09f), 0.015f);
                        c.Caja(Mat.Hormigon, new Vector3(x, 0.06f, 0f), new Vector3(0.3f, 0.12f, 0.3f), 0.03f);
                        c.Barra(Mat.Acento, new Vector3(x, alt - 0.02f, 0f), new Vector3(x, alt + 0.22f, 0.24f), 0.03f, 6);
                    }
                    if (el) for (int k = 0; k < hilos; k++) c.Cilindro(Mat.Blanco, new Vector3(x, 0.35f + k * (alt - 0.45f) / Mathf.Max(1, hilos - 1), 0.08f), 0.045f, 0.09f, Eje.Z, 7);
                }
                for (int k = 0; k < hilos; k++)
                {
                    float y = 0.35f + k * (alt - 0.45f) / Mathf.Max(1, hilos - 1);
                    if (el) Tira(c, Mat.Acero, new Vector3(x0, y, 0.12f), new Vector3(-x0, y, 0.12f), 0.022f);
                    else Hilo(c, new Vector3(x0, y, 0.085f), new Vector3(-x0, y, 0.085f), mod * 5);
                }
                if (!el && f.Si("alambre"))
                    for (int i = 0; i < mod; i++)
                    {
                        float a = x0 + i * paso;
                        Hilo(c, new Vector3(a, 0.3f, 0.09f), new Vector3(a + paso, alt - 0.1f, 0.09f), 4);
                        Hilo(c, new Vector3(a, alt - 0.1f, 0.075f), new Vector3(a + paso, 0.3f, 0.075f), 4);
                    }
                if (el)
                {
                    float xg = -x0 + 0.34f;
                    c.Caja(Mat.MetalOscuro, new Vector3(xg, 0.3f, 0f), new Vector3(0.36f, 0.6f, 0.34f), 0.05f);
                    c.Caja(Mat.Amarillo, new Vector3(xg, 0.4f, 0.175f), new Vector3(0.22f, 0.2f, 0.015f), 0.004f);
                    c.Cable(Mat.Negro, 0.016f, 5, new Vector3(xg, 0.6f, 0f), new Vector3(xg - 0.1f, 0.85f, 0.1f), new Vector3(-x0, 1.0f, 0.12f));
                    var chispa = c.NuevoGrupo("Chispas", Vector3.zero, Mov.Muestra);
                    c.En(chispa, () => c.Repetir(4, i =>
                    {
                        var p = new Vector3(c.Rango(x0, -x0), 0.35f + (i % hilos) * (alt - 0.45f) / Mathf.Max(1, hilos - 1), 0.13f);
                        c.Esfera(Mat.LuzCian, p, 0.06f, 6, 3);
                    }));
                }
                top = alt; medio = -x0;
            }
            else if (tipo == "pinchos")
            {
                // tira de pinchos en acordeon
                int n = 9; float paso = 0.34f, x0 = -(n - 1) * paso * 0.5f;
                for (int i = 0; i < n; i++)
                {
                    float x = x0 + i * paso;
                    for (int s = -1; s <= 1; s += 2) Tira(c, Mat.Acento, new Vector3(x - 0.17f, 0.035f, s * 0.17f), new Vector3(x + 0.17f, 0.035f, -s * 0.17f), 0.055f);
                    for (int s = -1; s <= 1; s++)
                        c.Revolucion(Mat.Acero, new Vector3(x + s * 0.1f, 0.05f, -s * 0.1f), new Vector3(0f, 1f, s * 0.3f), 5, new Vector2(0.035f, 0f), new Vector2(0f, 0.17f));
                }
                c.Simetrico(s => c.Caja(Mat.Amarillo, new Vector3(s * 1.6f, 0.07f, 0f), new Vector3(0.14f, 0.14f, 0.5f), 0.04f));
                c.Cable(Mat.Negro, 0.02f, 5, new Vector3(1.65f, 0.08f, 0.2f), new Vector3(1.8f, 0.03f, 0.5f), new Vector3(2.0f, 0.03f, 0.45f));
                top = 0.25f; medio = 1.6f;
            }
            else // estacas: empalizada inclinada hacia el frente
            {
                c.Barra(Mat.MaderaOscura, new Vector3(-1.3f, 0.1f, 0f), new Vector3(1.3f, 0.1f, 0f), 0.1f, 8);
                for (int fila = 0; fila < 2; fila++)
                    for (int i = 0; i < 7 - fila; i++)
                    {
                        float x = -1.14f + i * 0.38f + fila * 0.19f;
                        var a = new Vector3(x, 0.06f, fila * -0.18f);
                        var d = new Vector3(c.Rango(-0.1f, 0.1f), fila == 0 ? 0.62f : 0.9f, fila == 0 ? 0.78f : 0.45f).normalized;
                        var b = a + d * (fila == 0 ? 0.95f : 1.0f);
                        c.Barra(Mat.Acento, a, b, 0.06f, 7);
                        c.Revolucion(Mat.Arena, b, d, 7, new Vector2(0.06f, 0f), new Vector2(0f, 0.24f));
                    }
                c.Barra(Mat.Cuero, new Vector3(-1.2f, 0.42f, 0.28f), new Vector3(1.2f, 0.42f, 0.28f), 0.04f, 6);
                top = 1.0f; medio = 1.3f;
            }

            if (f.Si("cartel"))
            {
                var p = new Vector3(medio * 0.45f, Mathf.Max(0.45f, top * 0.72f), tipo == "concertina" || tipo == "piramide" ? 0.86f : 0.16f);
                c.Caja(Mat.Amarillo, p, new Vector3(0.42f, 0.34f, 0.025f), 0.006f);
                c.Frente(Mat.Negro, new[] { p2(p, -0.11f, -0.09f), p2(p, 0.11f, -0.09f), p2(p, 0f, 0.11f) }, 0.012f, p.z + 0.018f);
                if (p.z > 0.5f) c.Barra(Mat.MetalOscuro, new Vector3(p.x, 0f, p.z - 0.03f), new Vector3(p.x, p.y, p.z - 0.03f), 0.025f, 6);
                else c.Barra(Mat.MetalOscuro, p + new Vector3(0f, 0.1f, -0.01f), new Vector3(p.x, p.y + 0.1f, 0.05f), 0.02f, 5);
            }
            if (f.Si("luz"))
            {
                var p = new Vector3(-medio, top + 0.1f, 0f);
                c.Barra(Mat.MetalOscuro, new Vector3(-medio, 0f, 0f), p, 0.028f, 6);
                c.Cilindro(Mat.MetalOscuro, p, 0.08f, 0.05f, Eje.Y, 8);
                c.Cupula(Mat.LuzRoja, p + new Vector3(0f, 0.025f, 0f), 0.065f, 0.1f, 8, 3);
                var g = c.NuevoGrupo("Baliza", p, Mov.Muestra);
                c.En(g, () => c.Esfera(Mat.LuzAmbar, p + new Vector3(0f, 0.1f, 0f), 0.1f, 8, 4));
            }
            var roto = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(roto, () => c.Repetir(3, i => Tira(c, Mat.Metal, new Vector3((i - 1) * 0.6f, 0.03f, 0.5f), new Vector3((i - 1) * 0.6f + c.Rango(0.2f, 0.5f), 0.03f, c.Rango(0.6f, 0.9f)), 0.025f)));
        }

        static Vector2 p2(Vector3 p, float x, float y) => new Vector2(p.x + x, p.y + y);
    }
}
