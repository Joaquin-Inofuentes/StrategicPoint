using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Pedestales y balizas de punto de control.
    // E: base(redonda|hexagonal|cuadrada|escalonada|cruz), mastil(columna|obelisco|tripode|arco|consola|garras|ninguno),
    //    cabeza(orbe|cristal|antena|disco|farol|holograma|sirena), borde(nada|bolardos|barandas|sacos|aletas).
    [FamiliaMil("puntos_de_control", "objetivos")]
    public sealed class Familia_PuntosDeControl : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "redonda"), mastil = f.Texto("mastil", "columna"), cabeza = f.Texto("cabeza", "orbe"), borde = f.Texto("borde", "nada");
            float r = f.Num("ancho", 2.4f) * 0.5f, h = f.Num("alto", 2f);
            float y0 = 0.22f;
            if (bas == "redonda")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.08f, 0f), r, 0.16f, Eje.Y, 20);
                Aro(c, Mat.Acento, new Vector3(0f, 0.17f, 0f), r * 0.78f, 0.1f, Eje.Y, 20, 4);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.19f, 0f), r * 0.4f, 0.08f, Eje.Y, 14);
            }
            else if (bas == "hexagonal")
            {
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 6, new Vector2(r, 0f), new Vector2(r * 0.9f, 0.24f));
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.26f, 0f), r * 0.62f, 0.05f, Eje.Y, 6);
                y0 = 0.28f;
            }
            else if (bas == "cuadrada")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.1f, 0f), new Vector3(r * 2f, 0.2f, r * 2f), 0.04f);
                c.Simetrico(s => c.Caja(Mat.Amarillo, new Vector3(s * (r - 0.14f), 0.205f, 0f), new Vector3(0.16f, 0.02f, r * 1.8f)));
                c.Caja(Mat.Acento, new Vector3(0f, 0.22f, 0f), new Vector3(r, 0.05f, r), 0.01f);
                y0 = 0.24f;
            }
            else if (bas == "escalonada")
            {
                for (int i = 0; i < 3; i++) c.Cilindro(i == 1 ? Mat.Hormigon : Mat.Hormigon, new Vector3(0f, 0.09f + i * 0.18f, 0f), r * (1f - i * 0.24f), 0.18f, Eje.Y, 12);
                Aro(c, Mat.Acento, new Vector3(0f, 0.55f, 0f), r * 0.4f, 0.1f, Eje.Y, 12, 4);
                y0 = 0.54f;
            }
            else
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.08f, 0f), new Vector3(r * 2f, 0.14f, r * 0.55f), 0.03f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.09f, 0f), new Vector3(r * 0.55f, 0.14f, r * 2f), 0.03f);
                c.Simetrico(s => { c.Caja(Mat.Acento, new Vector3(s * r * 0.82f, 0.17f, 0f), new Vector3(0.22f, 0.05f, 0.3f), 0.01f); c.Caja(Mat.Acento, new Vector3(0f, 0.17f, s * r * 0.82f), new Vector3(0.3f, 0.05f, 0.22f), 0.01f); });
                c.Cilindro(Mat.Metal, new Vector3(0f, 0.19f, 0f), r * 0.3f, 0.12f, Eje.Y, 8);
                y0 = 0.24f;
            }
            var top = new Vector3(0f, y0 + h, 0f);
            if (mastil == "columna")
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, y0 + h * 0.5f, 0f), 0.12f, h, Eje.Y, 10);
                for (int i = 0; i < 2; i++) c.Cilindro(Mat.Acento, new Vector3(0f, y0 + h * (0.25f + i * 0.45f), 0f), 0.18f, 0.12f, Eje.Y, 10);
            }
            else if (mastil == "obelisco")
            {
                c.Revolucion(Mat.Hormigon, new Vector3(0f, y0, 0f), Eje.Y, 4, new Vector2(0.45f, 0f), new Vector2(0.2f, h * 0.95f), new Vector2(0.28f, h));
                c.Simetrico(s => { c.Caja(Mat.LuzCian, new Vector3(0f, y0 + h * 0.45f, s * 0.24f), new Vector3(0.08f, h * 0.6f, 0.05f), 0.01f, new Vector3(-s * 4f, 0f, 0f)); });
            }
            else if (mastil == "tripode")
            {
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, i * 120f + 30f, 0f) * Vector3.forward;
                    c.Barra(Mat.Metal, d * r * 0.62f + Vector3.up * y0, top, 0.055f);
                    c.Cilindro(Mat.Acento, d * r * 0.62f + Vector3.up * (y0 + 0.05f), 0.13f, 0.1f, Eje.Y, 8);
                }
                c.Cilindro(Mat.MetalOscuro, top, 0.16f, 0.16f, Eje.Y, 10);
            }
            else if (mastil == "arco")
            {
                float w = r * 0.72f;
                c.Simetrico(s => { c.Caja(Mat.Metal, new Vector3(s * w, y0 + h * 0.4f, 0f), new Vector3(0.18f, h * 0.8f, 0.28f), 0.04f); c.Barra(Mat.Metal, new Vector3(s * w, y0 + h * 0.78f, 0f), new Vector3(s * w * 0.45f, y0 + h, 0f), 0.09f); });
                c.Caja(Mat.Acento, top, new Vector3(w, 0.2f, 0.28f), 0.05f);
                top += Vector3.up * 0.1f;
            }
            else if (mastil == "consola")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.45f, 0f), new Vector3(0.6f, 0.9f, 0.4f), 0.06f);
                c.Perfil(Mat.Acento, new[] { new Vector2(-0.28f, y0 + 0.88f), new Vector2(0.36f, y0 + 0.88f), new Vector2(0.36f, y0 + 1f), new Vector2(-0.28f, y0 + 1.2f) }, 0.78f, 0f, 0.93f);
                c.Caja(Mat.LuzCian, new Vector3(0f, y0 + 1.12f, 0.05f), new Vector3(0.54f, 0.02f, 0.4f), 0f, new Vector3(17f, 0f, 0f));
                c.Cilindro(Mat.Metal, new Vector3(0f, y0 + h * 0.5f, -0.24f), 0.05f, h, Eje.Y, 8);
                top = new Vector3(0f, y0 + h, -0.24f);
            }
            else if (mastil == "garras")
            {
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward;
                    c.Cable(Mat.Metal, 0.07f, 6, d * 0.32f + Vector3.up * y0, d * 0.7f + Vector3.up * (y0 + h * 0.45f), d * 0.55f + Vector3.up * (y0 + h * 0.85f), d * 0.22f + Vector3.up * (y0 + h * 1.05f));
                }
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y0 + h * 0.35f, 0f), 0.14f, h * 0.7f, Eje.Y, 8);
                top = new Vector3(0f, y0 + h * 0.75f, 0f);
            }
            else top = new Vector3(0f, y0, 0f);
            Cabeza(c, cabeza, top, r, h);
            if (borde == "bolardos")
                for (int i = 0; i < 4; i++)
                {
                    var p = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward * r * 1.05f;
                    c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.3f, 0.09f, 0.6f, Eje.Y, 8);
                    c.Cupula(Mat.LuzAmbar, p + Vector3.up * 0.6f, 0.09f, 0.1f, 8, 2);
                }
            else if (borde == "barandas")
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Amarillo, new Vector3(s * r * 0.92f, 0.85f, -r * 0.6f), new Vector3(s * r * 0.92f, 0.85f, r * 0.6f), 0.04f, 6);
                    c.Simetrico(t => c.Barra(Mat.Amarillo, new Vector3(s * r * 0.92f, 0.1f, t * r * 0.6f), new Vector3(s * r * 0.92f, 0.85f, t * r * 0.6f), 0.04f, 6));
                });
            else if (borde == "sacos")
                for (int i = 0; i < 7; i++)
                {
                    float a = 60f + i * 40f;
                    var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                    for (int k = 0; k < 2; k++)
                        if (k == 0 || (i > 1 && i < 5)) c.Caja(Mat.Arena, d * r * 1.08f + Vector3.up * (0.14f + k * 0.25f), new Vector3(0.48f, 0.27f, 0.3f), 0.1f, new Vector3(0f, a, 0f));
                }
            else if (borde == "aletas")
                for (int i = 0; i < 4; i++)
                {
                    var q = Quaternion.Euler(0f, i * 90f, 0f);
                    var p = q * Vector3.forward * r * 0.95f;
                    c.Caja(Mat.Metal, p + Vector3.up * 0.42f, new Vector3(0.55f, 0.85f, 0.1f), 0.03f, new Vector3(16f, i * 90f, 0f));
                    c.Caja(Mat.Acento, p + q * new Vector3(0f, 0.55f, 0.07f), new Vector3(0.35f, 0.18f, 0.04f), 0.01f, new Vector3(16f, i * 90f, 0f));
                }
            var luz = c.NuevoGrupo("LuzCaptura", new Vector3(0f, y0, 0f), Mov.Muestra);
            c.En(luz, () => Aro(c, Mat.LuzVerde, new Vector3(0f, y0 + 0.04f, 0f), r * 0.55f, 0.07f, Eje.Y, 16, 4));
        }

        static void Cabeza(ConstructorDePieza c, string cabeza, Vector3 t, float r, float h)
        {
            if (cabeza == "orbe")
            {
                var g = c.NuevoGrupo("Orbe", t + Vector3.up * 0.42f, Mov.Giro, Vector3.up, 0.2f);
                c.En(g, () => { c.Esfera(Mat.LuzCian, t + Vector3.up * 0.42f, 0.28f, 12, 7); Aro(c, Mat.Laton, t + Vector3.up * 0.42f, 0.4f, 0.06f, Eje.X, 16, 4); });
                c.Cono(Mat.MetalOscuro, t + Vector3.up * 0.07f, 0.1f, 0.22f, 0.16f);
            }
            else if (cabeza == "cristal")
            {
                var g = c.NuevoGrupo("Cristal", t + Vector3.up * 0.65f, Mov.Giro, Vector3.up, 0.15f);
                c.En(g, () => c.Revolucion(Mat.Acento, t + Vector3.up * 0.2f, Eje.Y, 6, new Vector2(0f, 0f), new Vector2(0.34f, 0.42f), new Vector2(0.28f, 0.75f), new Vector2(0f, 1.15f)));
                Aro(c, Mat.Laton, t + Vector3.up * 0.08f, 0.2f, 0.09f, Eje.Y, 10, 4);
            }
            else if (cabeza == "antena")
            {
                c.Barra(Mat.Acero, t, t + Vector3.up * 1.3f, 0.035f, 6);
                for (int i = 0; i < 3; i++)
                {
                    float w = 0.5f - i * 0.12f, y = 0.4f + i * 0.35f;
                    c.Barra(Mat.Acero, t + new Vector3(-w, y, 0f), t + new Vector3(w, y, 0f), 0.028f, 6);
                    c.Simetrico(s => c.Esfera(Mat.Rojo, t + new Vector3(s * w, y, 0f), 0.05f, 6, 4));
                }
                c.Esfera(Mat.LuzRoja, t + Vector3.up * 1.34f, 0.08f, 8, 4);
            }
            else if (cabeza == "disco")
            {
                var g = c.NuevoGrupo("Disco", t + Vector3.up * 0.3f, Mov.Giro, Vector3.up, 0.3f);
                c.Cilindro(Mat.MetalOscuro, t + Vector3.up * 0.12f, 0.08f, 0.26f, Eje.Y, 8);
                c.En(g, () =>
                {
                    c.Revolucion(Mat.Acento, t + Vector3.up * 0.25f, Eje.Y, 16, new Vector2(0.1f, 0f), new Vector2(0.75f, 0.1f), new Vector2(0.7f, 0.18f), new Vector2(0.25f, 0.28f), new Vector2(0f, 0.3f));
                    for (int i = 0; i < 4; i++) c.Esfera(Mat.LuzAmbar, t + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * 0.72f + Vector3.up * 0.38f, 0.07f, 6, 4);
                });
            }
            else if (cabeza == "farol")
            {
                c.Cilindro(Mat.MetalOscuro, t + Vector3.up * 0.05f, 0.3f, 0.1f, Eje.Y, 8);
                c.Cilindro(Mat.LuzAmbar, t + Vector3.up * 0.36f, 0.2f, 0.52f, Eje.Y, 8);
                for (int i = 0; i < 4; i++) { var d = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * 0.24f; c.Barra(Mat.MetalOscuro, t + d + Vector3.up * 0.08f, t + d + Vector3.up * 0.64f, 0.03f, 6); }
                c.Revolucion(Mat.Acento, t + Vector3.up * 0.62f, Eje.Y, 8, new Vector2(0.38f, 0f), new Vector2(0.14f, 0.2f), new Vector2(0f, 0.36f));
            }
            else if (cabeza == "holograma")
            {
                float y = t.y + 0.3f;
                c.Cilindro(Mat.MetalOscuro, t + Vector3.up * 0.07f, 0.34f, 0.14f, Eje.Y, 14);
                Aro(c, Mat.LuzCian, t + Vector3.up * 0.15f, 0.26f, 0.05f, Eje.Y, 14, 4);
                var g = c.NuevoGrupo("Holo", new Vector3(0f, y + 0.6f, 0f), Mov.Giro, Vector3.up, 0.25f);
                c.En(g, () =>
                {
                    c.Frente(Mat.LuzCian, new[] { new Vector2(0f, y), new Vector2(0.55f, y + 0.65f), new Vector2(0.22f, y + 0.65f), new Vector2(0.22f, y + 1.2f), new Vector2(-0.22f, y + 1.2f), new Vector2(-0.22f, y + 0.65f), new Vector2(-0.55f, y + 0.65f) }, 0.05f, t.z);
                    Aro(c, Mat.LuzCian, new Vector3(0f, y + 0.65f, t.z), 0.7f, 0.04f, Eje.Y, 18, 3);
                });
            }
            else
            {
                c.Caja(Mat.MetalOscuro, t + Vector3.up * 0.1f, new Vector3(0.5f, 0.2f, 0.4f), 0.05f);
                c.Cupula(Mat.LuzRoja, t + Vector3.up * 0.2f, 0.18f, 0.28f, 10, 3);
                c.Simetrico(s => c.Revolucion(Mat.Acento, t + new Vector3(s * 0.24f, 0.1f, 0f), new Vector3(s, 0f, 0f), 10, new Vector2(0.07f, 0f), new Vector2(0.11f, 0.2f), new Vector2(0.3f, 0.42f), new Vector2(0.24f, 0.42f)));
            }
        }

        // Aro hueco por sectores (el Anillo compartido tapa el hueco).
        static void Aro(ConstructorDePieza c, Mat m, Vector3 o, float radio, float grosor, Eje eje = Eje.Y, int lados = 16, int seccion = 4)
        {
            float re = radio + grosor * 0.5f, ri = radio - grosor * 0.5f, paso = Mathf.PI * 2f / lados;
            float u = eje == Eje.X ? o.z : o.x, v = eje == Eje.Y ? o.z : o.y;
            for (int i = 0; i < lados; i++)
            {
                float a = i * paso, b = a + paso;
                var q = new[] { new Vector2(u + Mathf.Cos(a) * ri, v + Mathf.Sin(a) * ri), new Vector2(u + Mathf.Cos(a) * re, v + Mathf.Sin(a) * re), new Vector2(u + Mathf.Cos(b) * re, v + Mathf.Sin(b) * re), new Vector2(u + Mathf.Cos(b) * ri, v + Mathf.Sin(b) * ri) };
                if (eje == Eje.Y) c.Planta(m, q, grosor, o.y);
                else if (eje == Eje.Z) c.Frente(m, q, grosor, o.z);
                else c.Perfil(m, q, grosor, o.x);
            }
        }
    }
}
