using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Baterias fijas de misiles o cohetes. E: base(cruz|hexagono|bunker|riel|sacos), lanzador(celdas|misiles|tubos|racimo|vertical),
    // filas(1|2|3), columnas(1|2|3|4), radar(ninguno|plato|panel), blindaje.
    [FamiliaMil("lanzadores_fijos", "torretas")]
    public sealed class Familia_LanzadoresFijos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "cruz"), lan = f.Texto("lanzador", "celdas"), radar = f.Texto("radar", "ninguno");
            int filas = f.Entero("filas", 2), cols = f.Entero("columnas", 2);
            var chapa = Mat.Acento;
            float h = 0.8f;
            if (bas == "cruz")
            {
                c.Simetrico(s => c.Simetrico(z =>
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.45f, 0f), new Vector3(s * 1.3f, 0.2f, z * 1.3f), 0.12f, 6);
                    c.Cilindro(Mat.Metal, new Vector3(s * 1.3f, 0.07f, z * 1.3f), 0.25f, 0.14f, Eje.Y, 8);
                }));
                c.Cilindro(chapa, new Vector3(0f, 0.55f, 0f), 0.5f, 0.45f, Eje.Y, 10);
            }
            else if (bas == "hexagono")
            {
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 6, new Vector2(1.5f, 0f), new Vector2(1.4f, 0.35f), new Vector2(0.85f, 0.55f), new Vector2(0.75f, 0.75f));
                c.Repetir(6, i => c.Caja(chapa, Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0f, 0.3f, 1.25f), new Vector3(0.6f, 0.16f, 0.08f), 0.02f, new Vector3(0f, i * 60f, 0f)));
            }
            else if (bas == "bunker")
            {
                h = 1.25f;
                c.Casco(Mat.Hormigon, 0f, (-1.3f, 2.6f, 0f, 1.15f, 0.2f), (0.5f, 2.6f, 0f, 1.15f, 0.2f), (1.4f, 2.2f, 0f, 0.55f, 0.2f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.5f, -1.32f), new Vector3(0.75f, 0.85f, 0.08f), 0.02f);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 1.31f, 0.6f, -0.3f), new Vector3(0.07f, 0.35f, 1.2f), 0.02f));
            }
            else if (bas == "riel")
            {
                h = 0.75f;
                c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.8f, 0.14f, 0f), new Vector3(0.14f, 0.12f, 3.4f), 0.02f));
                c.Repetir(6, i => c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.04f, -1.45f + i * 0.58f), new Vector3(2.1f, 0.08f, 0.26f), 0.015f));
                c.Caja(chapa, new Vector3(0f, 0.5f, 0f), new Vector3(1.75f, 0.3f, 1.7f), 0.06f);
                c.Simetrico(s => c.Simetrico(z => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.8f, 0.36f, z * 0.65f), 0.18f, 0.2f, Eje.X, 10)));
            }
            else
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.4f, 0f), 0.45f, 0.8f, Eje.Y, 8);
                for (int fila = 0; fila < 2; fila++)
                    for (int i = 0; i < 9; i++)
                    {
                        var q = Quaternion.Euler(0f, i * 40f + fila * 20f, 0f);
                        c.Revolucion(Mat.Arena, q * new Vector3(0f, 0.17f + fila * 0.27f, 1.35f), q * Vector3.right, 5, new Vector2(0.12f, -0.5f), new Vector2(0.21f, 0f), new Vector2(0.12f, 0.5f));
                    }
            }
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.02f, 0f), 0.6f, 0.14f, Eje.Y, 12);

            bool vertical = lan == "vertical";
            float paso = lan == "misiles" ? 0.55f : lan == "racimo" ? 0.3f : 0.46f;
            float an = cols * paso, al = filas * paso, largo = lan == "tubos" ? 2.1f : lan == "racimo" ? 1.2f : 1.6f;
            float yc = h + 0.45f + al * 0.5f;
            float elev = vertical ? 90f : 22f;
            var q0 = Quaternion.Euler(-elev, 0f, 0f);
            var centro = new Vector3(0f, vertical ? h + 0.95f : yc, 0f);
            var (cab, cano) = c.Torreta(new Vector3(0f, h, 0f), centro);
            c.En(cab, () =>
            {
                float x = an * 0.5f + 0.18f;
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-0.55f, h + 0.08f), new Vector2(0.55f, h + 0.08f), new Vector2(0.18f, centro.y + 0.15f), new Vector2(-0.18f, centro.y + 0.15f) }, 0.12f, s * x));
                c.Barra(Mat.Metal, new Vector3(-x - 0.1f, centro.y, 0f), new Vector3(x + 0.1f, centro.y, 0f), 0.07f, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, h + 0.14f, 0f), new Vector3(x * 2f, 0.14f, 0.7f), 0.03f);
                if (f.Si("blindaje"))
                    c.Simetrico(s => c.Caja(chapa, new Vector3(s * (x + 0.3f), h + 0.55f, 0.55f), new Vector3(0.5f, 0.95f, 0.09f), 0.03f, new Vector3(-10f, s * 22f, 0f)));
                if (radar == "plato")
                {
                    var p = new Vector3(x + 0.45f, centro.y + 0.75f, -0.35f);
                    c.Barra(Mat.Metal, new Vector3(x, h + 0.2f, -0.35f), p, 0.06f, 6);
                    c.Revolucion(Mat.Metal, p, new Vector3(0f, 0.3f, 1f), 12, new Vector2(0.03f, -0.09f), new Vector2(0.45f, 0.09f), new Vector2(0.39f, 0.11f), new Vector2(0f, -0.02f));
                    c.Barra(Mat.MetalOscuro, p, p + new Vector3(0f, 0.1f, 0.34f), 0.03f, 5);
                }
                else if (radar == "panel")
                {
                    var p = new Vector3(-x - 0.45f, centro.y + 0.65f, -0.35f);
                    c.Barra(Mat.Metal, new Vector3(-x, h + 0.2f, -0.35f), p, 0.07f, 6);
                    c.Caja(chapa, p, new Vector3(0.75f, 0.85f, 0.14f), 0.05f, new Vector3(-15f, 0f, 0f));
                    c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.02f, 0.08f), new Vector3(0.6f, 0.68f, 0.04f), 0f, new Vector3(-15f, 0f, 0f));
                }
            });
            c.En(cano, () =>
            {
                var giro = new Vector3(-elev, 0f, 0f);
                Vector3 P(float x, float y, float z) => centro + q0 * new Vector3(x, y, z);
                var dir = q0 * Vector3.forward;
                if (lan == "celdas" || vertical)
                {
                    c.Caja(chapa, centro, new Vector3(an + 0.1f, al + 0.1f, largo), 0.06f, giro);
                    c.Simetrico(z => c.Caja(Mat.MetalOscuro, P(0f, 0f, z * largo * 0.32f), new Vector3(an + 0.16f, al + 0.16f, 0.1f), 0.02f, giro));
                }
                else if (lan == "racimo") c.Caja(Mat.MetalOscuro, P(0f, 0f, -largo * 0.3f), new Vector3(an, al, 0.16f), 0.03f, giro);
                else c.Caja(Mat.MetalOscuro, P(0f, -al * 0.5f - 0.02f, 0f), new Vector3(an, 0.1f, largo * 0.7f), 0.02f, giro);
                for (int i = 0; i < cols; i++)
                    for (int j = 0; j < filas; j++)
                    {
                        float x = (i - (cols - 1) * 0.5f) * paso, y = (j - (filas - 1) * 0.5f) * paso;
                        if (lan == "celdas" || vertical)
                        {
                            c.Revolucion(Mat.Negro, P(x, y, largo * 0.5f + 0.01f), dir, 8, new Vector2(0.17f, 0f), new Vector2(0.17f, 0.02f));
                            c.Revolucion(Mat.Rojo, P(x, y, largo * 0.5f + 0.02f), dir, 8, new Vector2(0.11f, 0f), new Vector2(0f, vertical ? 0.24f : 0.12f));
                        }
                        else if (lan == "tubos")
                        {
                            c.Revolucion(chapa, P(x, y, 0f), dir, 8, new Vector2(0.2f, -largo * 0.5f), new Vector2(0.2f, largo * 0.5f), new Vector2(0.15f, largo * 0.5f), new Vector2(0f, largo * 0.42f));
                            c.Revolucion(Mat.MetalOscuro, P(x, y, largo * 0.42f), dir, 8, new Vector2(0.225f, 0f), new Vector2(0.225f, 0.14f));
                        }
                        else if (lan == "racimo")
                        {
                            c.Revolucion(Mat.Metal, P(x, y, 0f), dir, 6, new Vector2(0.11f, -largo * 0.5f), new Vector2(0.11f, largo * 0.5f), new Vector2(0f, largo * 0.45f));
                            c.Revolucion(Mat.Rojo, P(x, y, largo * 0.5f - 0.02f), dir, 6, new Vector2(0.08f, 0f), new Vector2(0f, 0.2f));
                        }
                        else
                        {
                            c.Revolucion(Mat.Blanco, P(x, y, 0.1f), dir, 8, new Vector2(0.11f, -1.0f), new Vector2(0.14f, -0.85f), new Vector2(0.14f, 0.6f), new Vector2(0f, 1.05f));
                            c.Revolucion(Mat.Rojo, P(x, y, 0.45f), dir, 8, new Vector2(0.147f, 0f), new Vector2(0.147f, 0.14f));
                            c.Caja(chapa, P(x, y, -0.7f), new Vector3(0.5f, 0.035f, 0.28f), 0f, giro);
                            c.Caja(chapa, P(x, y, -0.7f), new Vector3(0.035f, 0.5f, 0.28f), 0f, giro);
                        }
                    }
                if (lan == "racimo") c.Repetir(2, k => c.Caja(chapa, P(0f, 0f, -0.15f + k * 0.45f), new Vector3(an + 0.08f, al + 0.08f, 0.1f), 0.02f, giro));
            });
            c.Boca(centro + q0 * new Vector3(0f, 0f, largo * 0.5f + 0.3f));
            var luz = new Vector3(0f, h + 0.02f, 0.61f);
            c.Cilindro(Mat.LuzRoja, luz, 0.06f, 0.05f, Eje.Z, 6);
            var on = c.NuevoGrupo("Armado", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.03f), 0.08f, 6, 3));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-1.4f, 1.4f), 0.1f, c.Rango(-1.4f, 1.4f)), new Vector3(0.35f, 0.16f, 0.22f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
        }
    }
}
