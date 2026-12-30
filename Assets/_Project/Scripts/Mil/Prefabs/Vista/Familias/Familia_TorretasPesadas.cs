using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Torretas grandes sobre pedestal. E: pedestal(tambor|hexagono|cruz|piramide|gemelo), casco(cuna|cupula|bloque|abierta|facetado),
    // canos(1|2|3|4), pods(0|2), radar, faldones.
    [FamiliaMil("torretas_pesadas", "torretas")]
    public sealed class Familia_TorretasPesadas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string ped = f.Texto("pedestal", "tambor"), casco = f.Texto("casco", "cuna");
            int canos = f.Entero("canos", 1), pods = f.Entero("pods", 0);
            var chapa = Mat.Acento;
            float h = 1.05f;   // altura del anillo de giro
            if (ped == "tambor")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.12f, 0f), 1.15f, 0.24f, Eje.Y, 14);
                c.Cono(Mat.Gris, new Vector3(0f, 0.62f, 0f), 0.85f, 0.65f, 0.76f, Eje.Y, 12);
            }
            else if (ped == "hexagono")
            {
                h = 0.8f;
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 6, new Vector2(1.45f, 0f), new Vector2(1.45f, 0.3f), new Vector2(1.1f, 0.68f));
                c.Repetir(6, i => { var q = Quaternion.Euler(0f, i * 60f, 0f); c.Caja(Mat.MetalOscuro, q * new Vector3(0f, 0.36f, 1.15f), new Vector3(0.45f, 0.14f, 0.2f), 0.04f, new Vector3(0f, i * 60f, 0f)); });
            }
            else if (ped == "cruz")
            {
                h = 0.85f;
                c.Repetir(4, i =>
                {
                    var q = Quaternion.Euler(0f, 45f + i * 90f, 0f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.45f, 0f), q * new Vector3(0f, 0f, 1.5f) + new Vector3(0f, 0.16f, 0f), 0.13f, 6);
                    c.Cilindro(Mat.Metal, q * new Vector3(0f, 0f, 1.55f) + new Vector3(0f, 0.06f, 0f), 0.28f, 0.12f, Eje.Y, 8);
                });
                c.Cilindro(Mat.Gris, new Vector3(0f, 0.55f, 0f), 0.42f, 0.55f, Eje.Y, 10);
            }
            else if (ped == "piramide")
            {
                h = 1.35f;
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 5, new Vector2(1.6f, 0f), new Vector2(0.65f, 1.27f));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 1.0f, 0.05f, 0.7f), new Vector3(s * 0.4f, 1.2f, 0.3f), 0.07f, 6));
            }
            else
            {
                h = 1.5f;
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.12f, 0f), new Vector3(2.4f, 0.24f, 1.3f), 0.08f);
                c.Simetrico(s => c.Cilindro(Mat.Gris, new Vector3(s * 0.65f, 0.8f, 0f), 0.3f, 1.15f, Eje.Y, 10));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.34f, 0f), new Vector3(1.9f, 0.22f, 0.9f), 0.06f);
            }
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h, 0f), 0.72f, 0.14f, Eje.Y, 14);

            var (cab, cano) = c.Torreta(new Vector3(0f, h, 0f), new Vector3(0f, h + 0.45f, 0.7f));
            float techo = h + 0.75f, lado = 0.7f;
            c.En(cab, () =>
            {
                if (casco == "cuna")
                    c.Perfil(chapa, new[] { new Vector2(-1f, h + 0.07f), new Vector2(0.65f, h + 0.07f), new Vector2(1.0f, h + 0.3f), new Vector2(0.25f, h + 0.75f), new Vector2(-1f, h + 0.75f) }, 1.4f, 0f, 0.88f);
                else if (casco == "cupula")
                {
                    c.Cilindro(chapa, new Vector3(0f, h + 0.2f, 0f), 0.82f, 0.28f, Eje.Y, 14);
                    c.Cupula(chapa, new Vector3(0f, h + 0.34f, 0f), 0.8f, 0.6f, 14, 4);
                    techo = h + 0.94f; lado = 0.76f;
                }
                else if (casco == "bloque")
                {
                    c.Caja(chapa, new Vector3(0f, h + 0.5f, -0.1f), new Vector3(1.25f, 0.86f, 1.45f), 0.1f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h + 0.45f, 0.66f), new Vector3(0.7f, 0.5f, 0.16f), 0.05f);
                    techo = h + 0.93f; lado = 0.62f;
                }
                else if (casco == "abierta")
                {
                    c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-0.6f, h + 0.07f), new Vector2(0.5f, h + 0.07f), new Vector2(0.65f, h + 0.45f), new Vector2(0.1f, h + 0.85f), new Vector2(-0.35f, h + 0.6f) }, 0.12f, s * 0.55f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, h + 0.45f, 0.05f), new Vector3(0.7f, 0.42f, 0.85f), 0.07f);
                    c.Caja(Mat.Cuero, new Vector3(0f, h + 0.22f, -0.65f), new Vector3(0.45f, 0.12f, 0.4f), 0.04f);
                    c.Caja(Mat.Cuero, new Vector3(0f, h + 0.48f, -0.86f), new Vector3(0.45f, 0.42f, 0.1f), 0.03f);
                    techo = h + 0.66f; lado = 0.6f;
                }
                else
                {
                    c.Casco(chapa, 0f, (-0.95f, 0.9f, h + 0.1f, h + 0.65f, 0.25f), (-0.35f, 1.7f, h + 0.07f, h + 0.86f, 0.3f), (0.35f, 1.5f, h + 0.07f, h + 0.8f, 0.3f), (0.95f, 0.6f, h + 0.25f, h + 0.6f, 0.2f));
                    techo = h + 0.85f; lado = 0.8f;
                }
                // escotilla que se abre al activar
                float ze = casco == "abierta" ? 0.0f : -0.45f;
                var esc = c.NuevoGrupo("Escotilla", new Vector3(0f, techo, ze - 0.24f), Mov.Rota, Vector3.right, -70f, cab);
                c.En(esc, () => c.Cilindro(Mat.MetalOscuro, new Vector3(0f, techo + 0.02f, ze), 0.24f, 0.08f, Eje.Y, 10));
                if (pods == 2)
                    c.Simetrico(s =>
                    {
                        float x = s * (lado + 0.32f);
                        c.Barra(Mat.MetalOscuro, new Vector3(s * (lado - 0.15f), h + 0.55f, -0.2f), new Vector3(x, h + 0.55f, -0.2f), 0.09f, 6);
                        c.Caja(chapa, new Vector3(x, h + 0.55f, -0.2f), new Vector3(0.42f, 0.48f, 0.95f), 0.07f);
                        for (int i = 0; i < 4; i++) c.Cilindro(Mat.Negro, new Vector3(x + (i % 2 - 0.5f) * 0.18f, h + 0.55f + (i / 2 - 0.5f) * 0.2f, 0.285f), 0.07f, 0.03f, Eje.Z, 8);
                    });
                if (f.Si("radar"))
                {
                    c.Barra(Mat.Metal, new Vector3(0.3f, techo - 0.1f, -0.65f), new Vector3(0.3f, techo + 0.45f, -0.65f), 0.06f, 6);
                    c.Caja(Mat.Gris, new Vector3(0.3f, techo + 0.62f, -0.65f), new Vector3(0.85f, 0.4f, 0.1f), 0.035f, new Vector3(-12f, 0f, 0f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0.3f, techo + 0.62f, -0.585f), new Vector3(0.7f, 0.27f, 0.03f), 0f, new Vector3(-12f, 0f, 0f));
                }
                if (f.Si("faldones"))
                    c.Simetrico(s =>
                    {
                        c.Caja(chapa, new Vector3(s * 0.75f, h + 0.3f, 0.75f), new Vector3(0.62f, 0.75f, 0.09f), 0.03f, new Vector3(0f, s * 32f, 0f));
                        c.Caja(Mat.MetalOscuro, new Vector3(s * 0.75f, h + 0.55f, 0.82f), new Vector3(0.3f, 0.07f, 0.04f), 0f, new Vector3(0f, s * 32f, 0f));
                    });
            });
            float largo = canos == 1 ? 1.9f : canos == 2 ? 1.55f : 1.3f, y = h + 0.45f;
            c.En(cano, () =>
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y, 0.82f), new Vector3(canos == 1 ? 0.45f : 0.85f, 0.36f, 0.35f), 0.08f);
                void Uno(float x, float dy, float r)
                {
                    c.Cilindro(Mat.Metal, new Vector3(x, y + dy, 0.9f + largo * 0.5f), r, largo, Eje.Z, 8);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + dy, 0.9f + largo), r * 1.5f, 0.2f, Eje.Z, 8);
                }
                if (canos == 1) { Uno(0f, 0f, 0.13f); c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y, 1.45f), 0.18f, 0.55f, Eje.Z, 10); }
                else if (canos == 2) c.Simetrico(s => Uno(s * 0.24f, 0f, 0.085f));
                else if (canos == 3) { Uno(-0.27f, -0.06f, 0.065f); Uno(0.27f, -0.06f, 0.065f); Uno(0f, 0.14f, 0.09f); }
                else c.Simetrico(sx => c.Simetrico(sy => Uno(sx * 0.27f, sy * 0.13f, 0.055f)));
            });
            c.Boca(new Vector3(0f, y, 1f + largo));
            var luz = new Vector3(0f, h, 0.73f);
            c.Cilindro(Mat.LuzRoja, luz, 0.07f, 0.05f, Eje.Z, 8);
            var on = c.NuevoGrupo("Encendida", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.04f), 0.09f, 8, 4));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(5, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-1.4f, 1.4f), 0.1f, c.Rango(-1.4f, 1.4f)), new Vector3(0.35f, 0.16f, 0.25f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
            c.Colision(new Vector3(0f, h * 0.5f, 0f), new Vector3(2f, h, 2f));
            c.Colision(new Vector3(0f, h + 0.45f, 0f), new Vector3(1.6f, 0.9f, 1.8f));
        }
    }
}
