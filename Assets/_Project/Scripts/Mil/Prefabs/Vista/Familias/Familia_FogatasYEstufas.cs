using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fogatas, estufas y parrillas. E: tipo(fogata|pira|tambor|salamandra|parrilla|asador|tripode|hornillo|kettle|horno), encima(nada|pava|olla), lenera, pantalla, banco.
    [FamiliaMil("fogatas_y_estufas", "desplegables")]
    public sealed class Familia_FogatasYEstufas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "fogata"), encima = f.Texto("encima", "nada");
            var chapa = Mat.Acento;
            bool encender = f.Texto("accion", "encender").StartsWith("encender");
            var movFuego = encender ? Mov.Muestra : Mov.Oculta;
            int nf = 0;
            void Fuego(Vector3 b, float r, float alto)
            {
                var g = c.NuevoGrupo("Fuego" + nf++, b, movFuego);
                c.En(g, () =>
                {
                    c.Cono(Mat.Naranja, b + Vector3.up * alto * 0.5f, r, 0f, alto, Eje.Y, 7);
                    c.Repetir(3, i =>
                    {
                        float a = i * Mathf.PI * 2f / 3f + 0.4f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                        c.Cono(i == 0 ? Mat.Rojo : Mat.LuzAmbar, b + d * r * 0.65f + Vector3.up * alto * 0.34f, r * 0.55f, 0f, alto * 0.68f, Eje.Y, 6);
                    });
                });
            }
            void Recipiente(Vector3 p)   // base del recipiente
            {
                if (encima == "pava")
                {
                    c.Revolucion(Mat.Acero, p, Eje.Y, 10, new Vector2(0.11f, 0f), new Vector2(0.13f, 0.07f), new Vector2(0.08f, 0.15f), new Vector2(0.03f, 0.17f), new Vector2(0.035f, 0.2f), new Vector2(0f, 0.21f));
                    c.Barra(Mat.Acero, p + new Vector3(0.1f, 0.05f, 0f), p + new Vector3(0.22f, 0.17f, 0f), 0.022f, 6);
                    c.Cable(Mat.Negro, 0.012f, 5, p + new Vector3(-0.09f, 0.11f, 0f), p + new Vector3(-0.07f, 0.27f, 0f), p + new Vector3(0.07f, 0.27f, 0f), p + new Vector3(0.09f, 0.11f, 0f));
                }
                else if (encima == "olla")
                {
                    c.Revolucion(Mat.MetalOscuro, p, Eje.Y, 12, new Vector2(0.11f, 0f), new Vector2(0.17f, 0.06f), new Vector2(0.16f, 0.2f), new Vector2(0.175f, 0.22f), new Vector2(0.14f, 0.22f), new Vector2(0.14f, 0.18f), new Vector2(0f, 0.18f));
                    c.Cilindro(Mat.Laton, p + Vector3.up * 0.19f, 0.135f, 0.01f, Eje.Y, 12);
                    c.Barra(Mat.Madera, p + new Vector3(0.02f, 0.18f, 0f), p + new Vector3(0.24f, 0.36f, 0.05f), 0.018f, 5);
                }
            }
            void Piedras(float r, int n)
            {
                c.Repetir(n, i =>
                {
                    float a = i * Mathf.PI * 2f / n; var p = new Vector3(Mathf.Cos(a) * r, 0.07f, Mathf.Sin(a) * r);
                    c.Caja(i % 2 == 0 ? Mat.Hormigon : Mat.Gris, p, new Vector3(c.Rango(0.14f, 0.2f), c.Rango(0.11f, 0.17f), c.Rango(0.14f, 0.2f)), 0.05f, new Vector3(0f, -a * Mathf.Rad2Deg, c.Rango(-8f, 8f)));
                });
            }

            if (tipo == "fogata")
            {
                Piedras(0.52f, 11);
                c.Cilindro(Mat.Negro, new Vector3(0f, 0.015f, 0f), 0.45f, 0.03f, Eje.Y, 14);
                c.Repetir(5, i => { float a = i * Mathf.PI * 2f / 5f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); c.Barra(i % 2 == 0 ? Mat.Madera : Mat.MaderaOscura, d * 0.4f + Vector3.up * 0.06f, d * -0.04f + Vector3.up * 0.24f, 0.055f, 7); });
                Fuego(new Vector3(0f, 0.1f, 0f), 0.2f, 0.65f);
                if (encima != "nada")
                {
                    c.Simetrico(s => { c.Barra(Mat.MaderaOscura, new Vector3(s * 0.66f, 0f, 0f), new Vector3(s * 0.66f, 0.95f, 0f), 0.04f, 7); c.Barra(Mat.MaderaOscura, new Vector3(s * 0.66f, 0.9f, 0f), new Vector3(s * 0.75f, 1.06f, 0f), 0.028f, 6); });
                    c.Barra(Mat.Metal, new Vector3(-0.73f, 0.93f, 0f), new Vector3(0.73f, 0.93f, 0f), 0.025f, 7);
                    var p = new Vector3(0f, 0.56f, 0f); Recipiente(p);
                    c.Barra(Mat.MetalOscuro, p + Vector3.up * 0.2f, new Vector3(0f, 0.93f, 0f), 0.012f, 5);
                }
            }
            else if (tipo == "pira")
            {
                c.Cilindro(Mat.Negro, new Vector3(0f, 0.01f, 0f), 0.62f, 0.02f, Eje.Y, 14);
                for (int k = 0; k < 4; k++)
                {
                    float y = 0.07f + k * 0.13f, w = 0.45f - k * 0.05f;
                    var m = k % 2 == 0 ? Mat.Madera : Mat.MaderaOscura;
                    c.Simetrico(s => c.Cilindro(m, k % 2 == 0 ? new Vector3(s * w * 0.75f, y, 0f) : new Vector3(0f, y, s * w * 0.75f), 0.07f, w * 2.3f, k % 2 == 0 ? Eje.Z : Eje.X, 8));
                }
                Fuego(new Vector3(0f, 0.15f, 0f), 0.3f, 1.2f);
            }
            else if (tipo == "tambor")
            {
                c.Revolucion(chapa, Vector3.zero, Eje.Y, 14, new Vector2(0.28f, 0f), new Vector2(0.3f, 0.02f), new Vector2(0.3f, 0.9f), new Vector2(0.27f, 0.9f), new Vector2(0.27f, 0.72f), new Vector2(0f, 0.72f));
                c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.06f + i * 0.39f, 0f), 0.305f, 0.04f, Eje.Y, 16, 5));
                c.Repetir(5, i => c.Caja(Mat.LuzAmbar, Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 0.24f, 0.298f), new Vector3(0.07f, 0.1f, 0.015f), 0f, new Vector3(0f, i * 72f, 0f)));
                c.Barra(Mat.MaderaOscura, new Vector3(-0.1f, 0.72f, -0.05f), new Vector3(-0.28f, 1.1f, -0.1f), 0.035f, 6);
                c.Barra(Mat.Madera, new Vector3(0.1f, 0.72f, 0.02f), new Vector3(0.24f, 1.05f, 0.14f), 0.035f, 6);
                Fuego(new Vector3(0f, 0.72f, 0f), 0.22f, 0.62f);
            }
            else if (tipo == "salamandra")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(sx * 0.27f, 0f, sz * 0.25f), new Vector3(sx * 0.17f, 0.22f, sz * 0.15f), 0.035f, 6)));
                c.Revolucion(chapa, Vector3.zero, Eje.Y, 12, new Vector2(0.21f, 0.17f), new Vector2(0.31f, 0.32f), new Vector2(0.31f, 0.56f), new Vector2(0.22f, 0.72f), new Vector2(0.28f, 0.74f), new Vector2(0.28f, 0.8f), new Vector2(0f, 0.8f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.43f, 0.29f), new Vector3(0.26f, 0.25f, 0.06f), 0.02f);
                var g = c.NuevoGrupo("Brasa", new Vector3(0f, 0.43f, 0.33f), movFuego);
                c.En(g, () => c.Repetir(3, i => c.Caja(Mat.LuzAmbar, new Vector3(0f, 0.37f + i * 0.06f, 0.325f), new Vector3(0.19f, 0.03f, 0.012f))));
                c.Cable(Mat.MetalOscuro, 0.07f, 9, new Vector3(0f, 0.75f, -0.14f), new Vector3(0f, 1.6f, -0.14f), new Vector3(0f, 1.75f, -0.3f));
                c.Anillo(Mat.Metal, new Vector3(0f, 1.2f, -0.14f), 0.072f, 0.03f, Eje.Y, 10, 4);
                Recipiente(new Vector3(0.02f, 0.8f, 0.09f));
            }
            else if (tipo == "parrilla")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(sx * 0.48f, 0f, sz * 0.24f), new Vector3(sx * 0.48f, 0.66f, sz * 0.24f), 0.03f, 6)));
                c.Caja(chapa, new Vector3(0f, 0.68f, 0f), new Vector3(1.1f, 0.06f, 0.6f), 0.015f);
                c.Simetrico(s => { c.Caja(chapa, new Vector3(0f, 0.78f, s * 0.29f), new Vector3(1.1f, 0.18f, 0.035f), 0.008f); c.Caja(chapa, new Vector3(s * 0.54f, 0.78f, 0f), new Vector3(0.035f, 0.18f, 0.56f), 0.008f); });
                var g = c.NuevoGrupo("Brasa", new Vector3(0f, 0.72f, 0f), movFuego);
                c.En(g, () => c.Repetir(8, i => c.Caja(i % 3 == 0 ? Mat.Rojo : Mat.LuzAmbar, new Vector3(-0.39f + (i % 4) * 0.26f, 0.74f, i < 4 ? -0.12f : 0.12f), new Vector3(0.18f, 0.07f, 0.18f), 0.02f)));
                c.Repetir(9, i => c.Barra(Mat.Acero, new Vector3(-0.48f + i * 0.12f, 0.87f, -0.29f), new Vector3(-0.48f + i * 0.12f, 0.87f, 0.29f), 0.012f, 5));
                c.Repetir(3, i => c.Cilindro(Mat.Cuero, new Vector3(-0.22f + i * 0.2f, 0.905f, 0f), 0.035f, 0.3f, Eje.Z, 7));
                c.Caja(Mat.Madera, new Vector3(0.7f, 0.72f, 0f), new Vector3(0.26f, 0.04f, 0.5f), 0.01f);
                c.Caja(Mat.Madera, new Vector3(0f, 0.22f, 0f), new Vector3(0.96f, 0.04f, 0.46f), 0.01f);
                Recipiente(new Vector3(0.34f, 0.88f, 0f));
            }
            else if (tipo == "asador")
            {
                Piedras(0.36f, 8);
                c.Simetrico(s => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.75f, 0f, sz * 0.22f), new Vector3(s * 0.7f, 0.82f, 0f), 0.028f, 6)));
                c.Barra(Mat.Acero, new Vector3(-0.85f, 0.79f, 0f), new Vector3(0.85f, 0.79f, 0f), 0.022f, 7);
                var asado = c.NuevoGrupo("Asado", new Vector3(0f, 0.79f, 0f), Mov.Rota, Vector3.right, 180f);
                c.En(asado, () =>
                {
                    c.Revolucion(Mat.Cuero, new Vector3(0f, 0.79f, 0f), Eje.X, 9, new Vector2(0f, -0.3f), new Vector2(0.11f, -0.23f), new Vector2(0.16f, 0f), new Vector2(0.11f, 0.23f), new Vector2(0f, 0.3f));
                    c.Simetrico(s => c.Barra(Mat.Cuero, new Vector3(s * 0.18f, 0.72f, 0f), new Vector3(s * 0.3f, 0.6f, 0.08f), 0.032f, 6));
                    c.Cable(Mat.Negro, 0.02f, 6, new Vector3(0.85f, 0.79f, 0f), new Vector3(0.93f, 0.79f, 0f), new Vector3(0.93f, 0.62f, 0f), new Vector3(1.03f, 0.62f, 0f));
                });
                c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(-0.22f, 0.05f, s * 0.12f), new Vector3(0.22f, 0.08f, -s * 0.12f), 0.045f, 6));
                Fuego(new Vector3(0f, 0.05f, 0f), 0.2f, 0.45f);
            }
            else if (tipo == "tripode")
            {
                var cima = new Vector3(0f, 1.45f, 0f);
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f + Mathf.PI / 2f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); c.Barra(Mat.MetalOscuro, d * 0.66f, cima - d * 0.05f + Vector3.up * 0.1f, 0.028f, 7); });
                c.Esfera(Mat.Metal, cima, 0.06f, 8, 4);
                var p = new Vector3(0f, 0.55f, 0f);
                c.Barra(Mat.Metal, cima, p + Vector3.up * 0.42f, 0.012f, 5);
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f; c.Barra(Mat.Metal, p + Vector3.up * 0.42f, p + new Vector3(Mathf.Cos(a) * 0.16f, 0.2f, Mathf.Sin(a) * 0.16f), 0.01f, 5); });
                Recipiente(p);
                Piedras(0.34f, 8);
                c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(-0.22f, 0.05f, s * 0.14f), new Vector3(0.22f, 0.09f, -s * 0.14f), 0.045f, 6));
                Fuego(new Vector3(0f, 0.05f, 0f), 0.17f, 0.42f);
            }
            else if (tipo == "hornillo")
            {
                c.Cilindro(chapa, new Vector3(0f, 0.11f, 0f), 0.13f, 0.18f, Eje.Y, 12);
                c.Cilindro(Mat.Laton, new Vector3(0f, 0.23f, 0f), 0.05f, 0.08f, Eje.Y, 8);
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.28f, 0f), 0.08f, 0.035f, Eje.Y, 12, 5);
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); c.Cable(Mat.Metal, 0.014f, 5, d * 0.21f, d * 0.19f + Vector3.up * 0.33f, d * 0.05f + Vector3.up * 0.33f); });
                c.Barra(Mat.Rojo, new Vector3(0.12f, 0.12f, 0f), new Vector3(0.23f, 0.12f, 0f), 0.025f, 7);
                Fuego(new Vector3(0f, 0.27f, 0f), 0.06f, 0.075f);
                Recipiente(new Vector3(0f, 0.345f, 0f));
            }
            else if (tipo == "kettle")
            {
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f + 0.5f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); c.Barra(Mat.Metal, d * 0.42f, d * 0.22f + Vector3.up * 0.62f, 0.028f, 6); });
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.24f, 0f), 0.25f, 0.03f, Eje.Y, 14, 5);
                c.Revolucion(chapa, Vector3.zero, Eje.Y, 14, new Vector2(0f, 0.55f), new Vector2(0.28f, 0.6f), new Vector2(0.4f, 0.74f), new Vector2(0.42f, 0.84f), new Vector2(0.38f, 0.84f), new Vector2(0.36f, 0.77f), new Vector2(0f, 0.75f));
                var g = c.NuevoGrupo("Brasa", new Vector3(0f, 0.78f, 0f), movFuego);
                c.En(g, () => c.Cilindro(Mat.LuzAmbar, new Vector3(0f, 0.775f, 0f), 0.33f, 0.04f, Eje.Y, 14));
                var tapa = c.NuevoGrupo("Tapa", new Vector3(0f, 0.85f, -0.42f), Mov.Rota, Vector3.right, -100f);
                c.En(tapa, () =>
                {
                    c.Revolucion(chapa, Vector3.zero, Eje.Y, 14, new Vector2(0.42f, 0.855f), new Vector2(0.39f, 0.98f), new Vector2(0.26f, 1.09f), new Vector2(0f, 1.14f));
                    c.Cable(Mat.MaderaOscura, 0.028f, 6, new Vector3(-0.11f, 1.12f, 0f), new Vector3(-0.09f, 1.21f, 0f), new Vector3(0.09f, 1.21f, 0f), new Vector3(0.11f, 1.12f, 0f));
                });
            }
            else // horno de barro
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.34f, 0f), new Vector3(1.2f, 0.68f, 1.15f), 0.06f);
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.3f, 0.58f), new Vector3(0.62f, 0.42f, 0.03f), 0.006f);
                c.Repetir(3, i => c.Cilindro(Mat.Madera, new Vector3(-0.18f + i * 0.18f, 0.17f, 0.62f), 0.08f, 0.1f, Eje.Z, 8));
                c.Caja(Mat.Gris, new Vector3(0f, 0.72f, 0.04f), new Vector3(1.3f, 0.09f, 1.3f), 0.025f);
                c.Cupula(chapa, new Vector3(0f, 0.76f, -0.05f), 0.56f, 0.6f, 14, 5);
                c.Frente(Mat.Cuero, new[] { new Vector2(-0.28f, 0.76f), new Vector2(0.28f, 0.76f), new Vector2(0.28f, 1f), new Vector2(0.16f, 1.13f), new Vector2(-0.16f, 1.13f), new Vector2(-0.28f, 1f) }, 0.28f, 0.45f);
                c.Frente(Mat.Negro, new[] { new Vector2(-0.19f, 0.78f), new Vector2(0.19f, 0.78f), new Vector2(0.19f, 0.95f), new Vector2(0.1f, 1.05f), new Vector2(-0.1f, 1.05f), new Vector2(-0.19f, 0.95f) }, 0.02f, 0.6f);
                c.Cilindro(Mat.Cuero, new Vector3(0f, 1.42f, -0.28f), 0.1f, 0.42f, Eje.Y, 10);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.65f, -0.28f), 0.13f, 0.05f, Eje.Y, 10);
                Fuego(new Vector3(0f, 0.78f, 0.64f), 0.09f, 0.22f);
            }

            if (f.Si("lenera"))
            {
                float x = -(f.Num("lejos", 0.85f));
                for (int fila = 0; fila < 3; fila++)
                    for (int i = 0; i < 4 - fila; i++)
                    {
                        var p = new Vector3(x - 0.2f + i * 0.13f + fila * 0.065f, 0.065f + fila * 0.11f, 0f);
                        c.Cilindro(Mat.Madera, p, 0.063f, 0.55f, Eje.Z, 8);
                        c.Cilindro(Mat.Arena, p + Vector3.forward * 0.278f, 0.045f, 0.008f, Eje.Z, 8);
                    }
            }
            if (f.Si("pantalla"))
            {
                // biombo cortaviento plegado en tres hojas: las hojas se tocan en los postes (bisagras)
                const float R = 0.74f;
                Vector3 Poste(int i) { float a = (-75f + i * 50f) * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a) * R, 0.33f, -Mathf.Cos(a) * R); }
                c.Repetir(3, i =>
                {
                    Vector3 p = Poste(i), q = Poste(i + 1); float a = -50f + i * 50f;
                    c.Caja(Mat.Metal, (p + q) * 0.5f, new Vector3((q - p).magnitude, 0.56f, 0.035f), 0.008f, new Vector3(0f, -a, 0f));
                    c.Caja(Mat.MetalOscuro, (p + q) * 0.5f + Vector3.up * 0.29f, new Vector3((q - p).magnitude, 0.035f, 0.055f), 0.008f, new Vector3(0f, -a, 0f));
                });
                c.Repetir(4, i => c.Cilindro(Mat.MetalOscuro, Poste(i), 0.03f, 0.66f, Eje.Y, 6));
            }
            if (f.Si("banco"))
            {
                float x = f.Num("lejos", 0.85f) + 0.1f;
                c.Cilindro(Mat.MaderaOscura, new Vector3(x, 0.24f, 0f), 0.13f, 1.1f, Eje.Z, 9);
                c.Simetrico(s => c.Cilindro(Mat.Madera, new Vector3(x, 0.07f, s * 0.36f), 0.075f, 0.34f, Eje.X, 7));
                c.Simetrico(s => c.Cilindro(Mat.Arena, new Vector3(x, 0.24f, s * 0.553f), 0.095f, 0.008f, Eje.Z, 9));
            }
        }
    }
}
