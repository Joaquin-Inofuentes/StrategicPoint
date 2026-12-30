using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Morteros emplazados. E: base(placa|sacos|pozo|tarima|carril), tubo(corto|largo|grueso|campana), apoyo(bipode|horquilla|cuna|marco),
    // tubos(1|2|4), municion(pila|cajas|estante|ninguna), escudo.
    [FamiliaMil("morteros_fijos", "torretas")]
    public sealed class Familia_MorterosFijos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "placa"), tubo = f.Texto("tubo", "corto"), apoyo = f.Texto("apoyo", "bipode"), mun = f.Texto("municion", "pila");
            int tubos = f.Entero("tubos", 1);
            var chapa = Mat.Acento;
            float y0 = 0.1f;
            if (bas == "placa")
            {
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 8, new Vector2(0.62f, 0f), new Vector2(0.5f, 0.1f));
                c.Repetir(4, i => c.Caja(chapa, Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 0.11f, 0.33f), new Vector3(0.09f, 0.04f, 0.3f), 0.012f, new Vector3(0f, i * 90f, 0f)));
            }
            else if (bas == "sacos")
            {
                c.Cilindro(Mat.MaderaOscura, new Vector3(0f, 0.05f, 0f), 0.6f, 0.1f, Eje.Y, 10);
                for (int fila = 0; fila < 2; fila++)
                    for (int i = 0; i < 9; i++)
                    {
                        float g = i * 40f + fila * 20f;
                        var q = Quaternion.Euler(0f, g, 0f);
                        c.Revolucion(chapa, q * new Vector3(0f, 0.15f + fila * 0.25f, 1.15f), q * Vector3.right, 5, new Vector2(0.1f, -0.42f), new Vector2(0.18f, 0f), new Vector2(0.1f, 0.42f));
                    }
            }
            else if (bas == "pozo")
            {
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 10, new Vector2(1.45f, 0f), new Vector2(1.35f, 0.48f), new Vector2(1.05f, 0.48f), new Vector2(1.0f, 0.1f), new Vector2(0f, 0.1f));
                c.Repetir(5, i => { float g = i * 72f + 36f; c.Caja(chapa, Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0.52f, 1.17f), new Vector3(0.5f, 0.09f, 0.3f), 0.03f, new Vector3(0f, g, 0f)); });
            }
            else if (bas == "tarima")
            {
                y0 = 0.3f;
                c.Repetir(5, i => c.Caja(i % 2 == 0 ? Mat.Madera : Mat.MaderaOscura, new Vector3(-0.72f + i * 0.36f, 0.24f, 0f), new Vector3(0.34f, 0.1f, 1.8f), 0.02f));
                c.Simetrico(s => c.Caja(chapa, new Vector3(0f, 0.1f, s * 0.7f), new Vector3(2f, 0.2f, 0.2f), 0.03f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.32f, 0f), 0.35f, 0.08f, Eje.Y, 10);
            }
            else
            {
                y0 = 0.22f;
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), 1.15f, 0.1f, Eje.Y, 14);
                c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.45f, 0.14f, 0f), new Vector3(0.1f, 0.09f, 2.1f), 0.015f));
                c.Caja(chapa, new Vector3(0f, 0.22f, 0f), new Vector3(1.15f, 0.12f, 0.95f), 0.03f);
                c.Simetrico(s => c.Simetrico(z => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.45f, 0.18f, z * 0.52f), 0.1f, 0.1f, Eje.X, 8)));
                c.Simetrico(z => c.Caja(Mat.Amarillo, new Vector3(0f, 0.18f, z * 1.02f), new Vector3(1.1f, 0.16f, 0.1f), 0.03f));
            }
            float largo = tubo == "largo" ? 1.55f : tubo == "corto" ? 0.85f : tubo == "grueso" ? 0.95f : 1.1f;
            float r = tubo == "grueso" ? 0.19f : tubo == "largo" ? 0.085f : 0.11f;
            if (tubos == 4) r *= 0.82f;
            float elev = tubo == "grueso" ? 62f : 55f;
            var dir = new Vector3(0f, Mathf.Sin(elev * Mathf.Deg2Rad), Mathf.Cos(elev * Mathf.Deg2Rad));
            var culata = new Vector3(0f, y0 + r * 0.8f, -0.2f);
            var medio = culata + dir * (largo * 0.55f);
            float ancho = tubos == 1 ? 0f : tubos == 2 ? r * 2.7f : r * 2.6f;
            var (cab, cano) = c.Torreta(new Vector3(0f, y0, -0.2f), culata);
            c.En(cab, () =>
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y0 + 0.03f, -0.2f), 0.2f + ancho * 0.5f, 0.08f, Eje.Y, 10);
                float xa = ancho * (tubos == 4 ? 1.5f : tubos == 2 ? 0.5f : 0f) + r + 0.05f;
                if (apoyo == "bipode")
                {
                    c.Simetrico(s =>
                    {
                        var pie = new Vector3(s * (xa + 0.35f), y0, medio.z + 0.35f);
                        c.Barra(Mat.Metal, pie, medio + new Vector3(s * 0.03f, -r, 0f), 0.035f, 6);
                        c.Cilindro(Mat.MetalOscuro, pie, 0.08f, 0.05f, Eje.Y, 6);
                    });
                    c.Caja(chapa, medio, new Vector3(xa * 2f, 0.09f, 0.12f), 0.025f);
                }
                else if (apoyo == "horquilla")
                {
                    c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-0.45f, y0), new Vector2(medio.z + 0.3f, y0), new Vector2(medio.z + 0.08f, medio.y + 0.1f), new Vector2(medio.z - 0.12f, medio.y + 0.1f) }, 0.09f, s * (xa + 0.04f)));
                    c.Barra(Mat.MetalOscuro, medio + new Vector3(-xa - 0.14f, 0f, 0f), medio + new Vector3(xa + 0.14f, 0f, 0f), 0.05f, 8);
                }
                else if (apoyo == "cuna")
                {
                    c.Perfil(chapa, new[] { new Vector2(medio.z - 0.3f, y0), new Vector2(medio.z + 0.35f, y0), new Vector2(medio.z + 0.2f, medio.y - r), new Vector2(medio.z - 0.05f, medio.y - r * 0.5f) }, xa * 2f, 0f, 0.85f);
                    c.Barra(Mat.Metal, new Vector3(0f, y0 + 0.08f, 0f), medio + new Vector3(0f, -r, -0.1f), 0.06f, 8);
                }
                else
                {
                    float alto = medio.y + 0.25f;
                    c.Simetrico(s =>
                    {
                        float x = s * (xa + 0.12f);
                        c.Barra(chapa, new Vector3(x, y0, medio.z), new Vector3(x, alto, medio.z), 0.05f, 6);
                        c.Barra(Mat.Metal, new Vector3(x, y0, medio.z + 0.55f), new Vector3(x, alto - 0.05f, medio.z), 0.035f, 6);
                    });
                    c.Barra(chapa, new Vector3(-xa - 0.12f, alto, medio.z), new Vector3(xa + 0.12f, alto, medio.z), 0.05f, 6);
                    c.Barra(Mat.MetalOscuro, medio + new Vector3(-xa - 0.12f, 0f, 0f), medio + new Vector3(xa + 0.12f, 0f, 0f), 0.04f, 6);
                }
                c.Caja(Mat.MetalOscuro, medio + new Vector3(-xa - 0.12f, 0.12f, 0f), new Vector3(0.1f, 0.16f, 0.12f), 0.02f);
                c.Caja(Mat.Metal, medio + new Vector3(-xa - 0.12f, 0.15f, -0.065f), new Vector3(0.05f, 0.05f, 0.015f));
                if (f.Si("escudo"))
                    c.Simetrico(s => c.Caja(chapa, new Vector3(s * (xa + 0.42f), y0 + 0.45f, medio.z + 0.15f), new Vector3(0.55f, 0.75f, 0.06f), 0.02f, new Vector3(-12f, s * 20f, 0f)));
            });
            var boca = culata + dir * largo;
            c.En(cano, () =>
            {
                int nx = tubos == 1 ? 1 : 2, ny = tubos == 4 ? 2 : 1;
                for (int ix = 0; ix < nx; ix++)
                    for (int iy = 0; iy < ny; iy++)
                    {
                        var o = new Vector3((ix - (nx - 1) * 0.5f) * ancho * (tubos == 4 ? 1f : 1f), iy * r * 2.5f, 0f);
                        var a = culata + o;
                        if (tubo == "campana")
                            c.Revolucion(Mat.MetalOscuro, a, dir, 10, new Vector2(r * 0.7f, 0f), new Vector2(r * 1.15f, 0.2f), new Vector2(r * 0.9f, largo * 0.75f), new Vector2(r * 1.6f, largo), new Vector2(r * 1.2f, largo), new Vector2(0f, largo - 0.12f));
                        else
                        {
                            c.Revolucion(Mat.MetalOscuro, a, dir, 10, new Vector2(r * 0.6f, -0.07f), new Vector2(r, 0.08f), new Vector2(r, largo), new Vector2(r * 0.7f, largo), new Vector2(0f, largo - 0.1f));
                            c.Barra(Mat.Metal, a + dir * (largo - 0.14f), a + dir * (largo - 0.03f), r * 1.18f, 8);
                            c.Barra(chapa, a + dir * (largo * 0.2f), a + dir * (largo * 0.32f), r * 1.2f, 8);
                        }
                    }
            });
            c.Boca(boca);
            void Granada(Vector3 p, Vector3 d)
            {
                c.Revolucion(Mat.Metal, p, d, 6, new Vector2(0f, -0.17f), new Vector2(0.075f, -0.04f), new Vector2(0.075f, 0.07f), new Vector2(0f, 0.19f));
                c.Barra(Mat.Amarillo, p + d * 0.05f, p + d * 0.09f, 0.08f, 6);
            }
            float xm = bas == "pozo" ? -0.7f : -0.85f, ym = bas == "pozo" ? 0.1f : bas == "tarima" ? 0.29f : 0f;
            if (bas == "sacos") xm = -0.75f;
            if (mun == "pila")
            {
                for (int i = 0; i < 3; i++) Granada(new Vector3(xm, ym + 0.08f, -0.35f + i * 0.17f), Vector3.right);
                for (int i = 0; i < 2; i++) Granada(new Vector3(xm, ym + 0.22f, -0.27f + i * 0.17f), Vector3.right);
            }
            else if (mun == "cajas")
            {
                c.Caja(chapa, new Vector3(xm, ym + 0.15f, -0.3f), new Vector3(0.35f, 0.3f, 0.6f), 0.03f);
                c.Caja(chapa, new Vector3(xm, ym + 0.43f, -0.33f), new Vector3(0.33f, 0.24f, 0.55f), 0.03f, new Vector3(0f, 14f, 0f));
                c.Caja(Mat.Amarillo, new Vector3(xm, ym + 0.565f, -0.33f), new Vector3(0.22f, 0.03f, 0.1f), 0f, new Vector3(0f, 14f, 0f));
            }
            else if (mun == "estante")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(xm, ym + 0.32f, s * 0.35f - 0.1f), new Vector3(0.3f, 0.64f, 0.05f)));
                c.Caja(Mat.MetalOscuro, new Vector3(xm, ym + 0.22f, -0.1f), new Vector3(0.3f, 0.04f, 0.72f));
                c.Caja(Mat.MetalOscuro, new Vector3(xm, ym + 0.62f, -0.1f), new Vector3(0.3f, 0.04f, 0.72f));
                for (int i = 0; i < 3; i++) { Granada(new Vector3(xm, ym + 0.42f, -0.3f + i * 0.2f), Vector3.up); Granada(new Vector3(xm, ym + 0.81f, -0.3f + i * 0.2f), Vector3.up); }
            }
            var luz = new Vector3(0f, y0 + 0.08f, -0.42f - ancho * 0.5f);
            c.Cilindro(Mat.LuzRoja, luz, 0.04f, 0.04f, Eje.Y, 6);
            var on = c.NuevoGrupo("Cargado", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0.04f, 0f), 0.05f, 6, 3));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-0.8f, 0.8f), 0.08f, c.Rango(-0.8f, 0.8f)), new Vector3(0.22f, 0.1f, 0.14f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
        }
    }
}
