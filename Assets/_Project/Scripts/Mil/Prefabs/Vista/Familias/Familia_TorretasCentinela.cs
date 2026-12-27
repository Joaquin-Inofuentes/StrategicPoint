using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Torretas automaticas livianas. E: patas(tripode|cuadripode|mastil|cajon|carrito), cabeza(caja|domo|tambor|cuna|esqueleto),
    // canos(1|2|3|6), municion(caja|tambor|cinta|mochila), sensor(lente|radar|antena|foco|periscopio), escudo.
    [FamiliaMil("torretas_centinela", "torretas")]
    public sealed class Familia_TorretasCentinela : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string patas = f.Texto("patas", "tripode"), cabeza = f.Texto("cabeza", "caja"), mun = f.Texto("municion", "caja"), sensor = f.Texto("sensor", "lente");
            int canos = f.Entero("canos", 1);
            var cuerpo = Mat.Acento;
            float h = patas == "mastil" ? 1.3f : patas == "cajon" ? 0.72f : patas == "carrito" ? 0.66f : 0.82f;
            var hub = new Vector3(0f, h - 0.2f, 0f);
            if (patas == "tripode" || patas == "cuadripode")
            {
                int n = patas == "tripode" ? 3 : 4;
                for (int i = 0; i < n; i++)
                {
                    var q = Quaternion.Euler(0f, i * 360f / n + (n == 3 ? 0f : 45f), 0f);
                    var rodilla = q * new Vector3(0f, 0f, 0.3f) + new Vector3(0f, h * 0.55f, 0f);
                    var pie = q * new Vector3(0f, 0f, n == 3 ? 0.62f : 0.55f) + new Vector3(0f, 0.04f, 0f);
                    c.Barra(Mat.MetalOscuro, hub, rodilla, 0.045f, 6);
                    c.Barra(Mat.Metal, rodilla, pie, 0.03f, 6);
                    c.Cilindro(Mat.MetalOscuro, pie, 0.085f, 0.06f, Eje.Y, 8);
                }
            }
            else if (patas == "mastil")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.05f, 0f), new Vector3(0.75f, 0.1f, 0.75f), 0.03f);
                c.Cono(Mat.Metal, new Vector3(0f, (h - 0.2f) * 0.5f + 0.05f, 0f), 0.12f, 0.07f, h - 0.25f, Eje.Y, 8);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.3f, 0.08f, 0f), new Vector3(0f, 0.5f, 0f), 0.028f, 6));
            }
            else if (patas == "cajon")
            {
                c.Caja(cuerpo, new Vector3(0f, 0.22f, 0f), new Vector3(0.72f, 0.4f, 0.62f), 0.05f);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.22f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.66f), 0.02f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.48f, 0f), 0.16f, 0.14f, Eje.Y, 10);
            }
            else
            {
                c.Caja(cuerpo, new Vector3(0f, 0.3f, 0f), new Vector3(0.46f, 0.18f, 0.7f), 0.05f);
                c.Simetrico(s => c.Rueda("Rueda_" + (s < 0 ? "I" : "D"), new Vector3(s * 0.33f, 0.2f, 0.08f), 0.2f, 0.12f, Mat.Goma, Mat.Metal, 10));
                c.Barra(Mat.Metal, new Vector3(0f, 0.3f, -0.3f), new Vector3(0f, 0.05f, -0.78f), 0.04f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.04f, -0.8f), new Vector3(0.3f, 0.08f, 0.1f), 0.02f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.45f, 0f), 0.09f, 0.14f, Eje.Y, 8);
            }
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h - 0.17f, 0f), 0.13f, 0.1f, Eje.Y, 10);

            var piv = new Vector3(0f, h, 0f);
            var (cab, cano) = c.Torreta(piv, new Vector3(0f, h + 0.03f, 0.22f), true);
            float techo = h + 0.19f, lado = 0.19f;
            c.En(cab, () =>
            {
                c.Caja(Mat.Metal, new Vector3(0f, h - 0.09f, 0f), new Vector3(0.22f, 0.1f, 0.2f), 0.02f);
                if (cabeza == "caja")
                    c.Caja(cuerpo, new Vector3(0f, h + 0.05f, 0f), new Vector3(0.34f, 0.28f, 0.46f), 0.05f);
                else if (cabeza == "domo")
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h - 0.02f, 0f), 0.26f, 0.08f, Eje.Y, 12);
                    c.Cupula(cuerpo, new Vector3(0f, h + 0.02f, 0f), 0.25f, 0.27f, 12, 4);
                    techo = h + 0.28f; lado = 0.23f;
                }
                else if (cabeza == "tambor")
                {
                    c.Cilindro(cuerpo, new Vector3(0f, h + 0.06f, 0f), 0.19f, 0.34f, Eje.X, 10);
                    c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.19f, h + 0.06f, 0f), 0.13f, 0.05f, Eje.X, 10));
                    techo = h + 0.24f; lado = 0.2f;
                }
                else if (cabeza == "cuna")
                {
                    c.Perfil(cuerpo, new[] { new Vector2(-0.3f, h - 0.08f), new Vector2(0.22f, h - 0.08f), new Vector2(0.34f, h + 0.04f), new Vector2(-0.05f, h + 0.24f), new Vector2(-0.3f, h + 0.22f) }, 0.36f, 0f, 0.9f);
                    techo = h + 0.22f;
                }
                else
                {
                    c.Simetrico(s => c.Perfil(cuerpo, new[] { new Vector2(-0.26f, h - 0.06f), new Vector2(0.16f, h - 0.06f), new Vector2(0.24f, h + 0.08f), new Vector2(-0.08f, h + 0.18f), new Vector2(-0.26f, h + 0.1f) }, 0.04f, s * 0.14f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h + 0.02f, -0.05f), new Vector3(0.24f, 0.12f, 0.34f), 0.025f);
                    techo = h + 0.14f; lado = 0.16f;
                }
                if (mun == "caja")
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(-lado - 0.1f, h, -0.04f), new Vector3(0.18f, 0.25f, 0.28f), 0.025f);
                    c.Caja(Mat.Metal, new Vector3(-lado - 0.02f, h + 0.11f, 0.06f), new Vector3(0.14f, 0.04f, 0.07f));
                }
                else if (mun == "tambor")
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(lado + 0.08f, h - 0.02f, 0f), 0.19f, 0.14f, Eje.X, 12);
                    c.Cilindro(Mat.Metal, new Vector3(lado + 0.16f, h - 0.02f, 0f), 0.07f, 0.04f, Eje.X, 8);
                }
                else if (mun == "cinta")
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(lado + 0.14f, h - 0.3f, -0.05f), new Vector3(0.2f, 0.16f, 0.24f), 0.02f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, h - 0.08f, -0.05f), new Vector3(lado + 0.14f, h - 0.3f, -0.05f), 0.02f, 6);
                    c.Cable(Mat.Metal, 0.03f, 6, new Vector3(lado + 0.14f, h - 0.22f, -0.02f), new Vector3(lado + 0.19f, h - 0.04f, 0.02f), new Vector3(lado - 0.04f, h + 0.05f, 0.04f));
                }
                else
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h + 0.03f, -0.37f), new Vector3(0.4f, 0.36f, 0.2f), 0.05f);
                    c.Repetir(3, i => c.Caja(Mat.Metal, new Vector3(-0.11f + i * 0.11f, h + 0.22f, -0.37f), new Vector3(0.06f, 0.05f, 0.14f), 0.012f));
                }
                if (sensor == "lente")
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, techo + 0.06f, 0.02f), new Vector3(0.14f, 0.13f, 0.2f), 0.025f);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, techo + 0.06f, 0.14f), 0.055f, 0.06f, Eje.Z, 8);
                    c.Cilindro(Mat.LuzRoja, new Vector3(0f, techo + 0.06f, 0.175f), 0.035f, 0.02f, Eje.Z, 8);
                }
                else if (sensor == "radar")
                {
                    c.Barra(Mat.Metal, new Vector3(0f, techo - 0.03f, -0.1f), new Vector3(0f, techo + 0.18f, -0.1f), 0.022f, 6);
                    c.Revolucion(Mat.Metal, new Vector3(0f, techo + 0.3f, -0.1f), Eje.Z, 12, new Vector2(0.02f, -0.06f), new Vector2(0.17f, 0.03f), new Vector2(0.15f, 0.04f), new Vector2(0f, -0.03f));
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, techo + 0.3f, -0.1f), new Vector3(0f, techo + 0.3f, 0.04f), 0.014f, 5);
                }
                else if (sensor == "antena")
                {
                    c.Simetrico(s =>
                    {
                        c.Barra(Mat.Metal, new Vector3(s * 0.1f, techo - 0.04f, -0.14f), new Vector3(s * 0.2f, techo + 0.4f, -0.2f), 0.014f, 5);
                        c.Esfera(Mat.LuzAmbar, new Vector3(s * 0.2f, techo + 0.4f, -0.2f), 0.03f, 6, 3);
                    });
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, techo + 0.01f, -0.1f), new Vector3(0.18f, 0.06f, 0.14f), 0.015f);
                }
                else if (sensor == "foco")
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, techo - 0.04f, 0f), new Vector3(0f, techo + 0.1f, 0f), 0.035f, 6);
                    c.Cono(Mat.MetalOscuro, new Vector3(0f, techo + 0.17f, 0.02f), 0.07f, 0.14f, 0.18f, Eje.Z, 10);
                    c.Cilindro(Mat.LuzAmbar, new Vector3(0f, techo + 0.17f, 0.115f), 0.115f, 0.02f, Eje.Z, 10);
                }
                else
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(0.08f, techo - 0.04f, -0.08f), new Vector3(0.08f, techo + 0.3f, -0.08f), 0.035f, 6);
                    c.Caja(cuerpo, new Vector3(0.08f, techo + 0.33f, -0.05f), new Vector3(0.13f, 0.11f, 0.17f), 0.025f);
                    c.Caja(Mat.LuzCian, new Vector3(0.08f, techo + 0.33f, 0.04f), new Vector3(0.09f, 0.06f, 0.02f));
                }
                if (f.Si("escudo"))
                {
                    c.Simetrico(s => c.Caja(cuerpo, new Vector3(s * 0.23f, h + 0.03f, 0.27f), new Vector3(0.3f, 0.48f, 0.04f), 0.012f, new Vector3(0f, s * 18f, 0f)));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h - 0.12f, 0.24f), new Vector3(0.22f, 0.07f, 0.04f));
                }
            });
            float largo = canos == 1 ? 0.62f : canos == 6 ? 0.56f : 0.5f;
            var boca = new Vector3(0f, h + 0.03f, 0.2f + largo);
            c.En(cano, () =>
            {
                float y = h + 0.03f, zc = 0.2f + largo * 0.5f;
                void Uno(float x, float dy, float r) => c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + dy, zc), r, largo, Eje.Z, 8);
                if (canos == 1)
                {
                    Uno(0f, 0f, 0.035f);
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, 0.32f), 0.058f, 0.22f, Eje.Z, 8);
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, 0.2f + largo), 0.052f, 0.09f, Eje.Z, 8);
                }
                else if (canos == 2)
                    c.Simetrico(s => { Uno(s * 0.08f, 0f, 0.032f); c.Cilindro(Mat.Metal, new Vector3(s * 0.08f, y, 0.2f + largo), 0.048f, 0.07f, Eje.Z, 8); });
                else if (canos == 3)
                {
                    Uno(0f, 0.08f, 0.03f); Uno(-0.08f, -0.05f, 0.03f); Uno(0.08f, -0.05f, 0.03f);
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, 0.2f + largo * 0.82f), 0.12f, 0.05f, Eje.Z, 3 + 3);
                }
                else
                {
                    for (int i = 0; i < 6; i++) { float g = i * Mathf.PI / 3f; Uno(Mathf.Cos(g) * 0.08f, Mathf.Sin(g) * 0.08f, 0.022f); }
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, 0.26f), 0.12f, 0.12f, Eje.Z, 10);
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, 0.16f + largo), 0.115f, 0.05f, Eje.Z, 10);
                }
            });
            c.Boca(boca);
            // testigo de encendido y restos
            var luz = new Vector3(0f, h - 0.17f, 0.14f);
            c.Cilindro(Mat.LuzRoja, luz, 0.025f, 0.02f, Eje.Z, 6);
            var on = c.NuevoGrupo("Encendida", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.015f), 0.035f, 6, 3));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-0.6f, 0.6f), 0.04f, c.Rango(-0.6f, 0.6f)), new Vector3(0.16f, 0.07f, 0.1f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
        }
    }
}
