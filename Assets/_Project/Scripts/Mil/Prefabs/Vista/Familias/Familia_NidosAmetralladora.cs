using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Nidos de ametralladora. E: defensa(sacos|placas|troncos|hormigon|chatarra), planta(arco|u|cuadro|anillo), techo(ninguno|lona|chapa|troncos),
    // arma(simple|doble|rotativa|pesada), escudo, extra(cajas|alambre|bandera|periscopio).
    [FamiliaMil("nidos_ametralladora", "torretas")]
    public sealed class Familia_NidosAmetralladora : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string defensa = f.Texto("defensa", "sacos"), planta = f.Texto("planta", "arco"), techo = f.Texto("techo", "ninguno"), arma = f.Texto("arma", "simple"), extra = f.Texto("extra", "cajas");
            var chapa = Mat.Acento;
            // tramos del muro: (centro, giro en grados, largo); el frente queda algo mas bajo (tronera)
            var tramos = new System.Collections.Generic.List<(Vector3 p, float g, float l)>();
            if (planta == "arco")
                for (int i = 0; i < 5; i++) { float g = -90f + i * 45f; tramos.Add((Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0f, 1.25f), g, 0.98f)); }
            else if (planta == "anillo")
                for (int i = 0; i < 7; i++) { float g = -135f + i * 45f; tramos.Add((Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0f, 1.25f), g, 0.98f)); }
            else if (planta == "u")
            {
                tramos.Add((new Vector3(0f, 0f, 1.1f), 0f, 1.9f));
                tramos.Add((new Vector3(-1.1f, 0f, 0.15f), -90f, 2.0f)); tramos.Add((new Vector3(1.1f, 0f, 0.15f), 90f, 2.0f));
            }
            else
            {
                tramos.Add((new Vector3(0f, 0f, 1.15f), 0f, 2.3f));
                tramos.Add((new Vector3(-1.15f, 0f, 0f), -90f, 2.3f)); tramos.Add((new Vector3(1.15f, 0f, 0f), 90f, 2.3f));
                tramos.Add((new Vector3(-0.8f, 0f, -1.15f), 180f, 0.7f)); tramos.Add((new Vector3(0.8f, 0f, -1.15f), 180f, 0.7f));
            }
            foreach (var t in tramos)
            {
                var q = Quaternion.Euler(0f, t.g, 0f); var giro = new Vector3(0f, t.g, 0f);
                if (defensa == "sacos")
                {
                    for (int fila = 0; fila < 2; fila++)
                    {
                        int n = Mathf.Max(1, (int)Mathf.Round(t.l / 0.6f));
                        float w = t.l / n;
                        var dir = q * Vector3.right;
                        for (int i = 0; i < n; i++)
                            c.Revolucion(fila == 1 ? Mat.Tela : chapa, t.p + q * new Vector3(-t.l * 0.5f + w * (i + 0.5f), 0.19f + fila * 0.34f, 0f), dir, 5,
                                new Vector2(0.13f, -w * 0.54f), new Vector2(0.22f, 0f), new Vector2(0.13f, w * 0.54f));
                    }
                }
                else if (defensa == "placas")
                {
                    c.Caja(chapa, t.p + q * new Vector3(0f, 0.45f, 0f), new Vector3(t.l * 0.92f, 0.9f, 0.1f), 0.025f, new Vector3(-10f, t.g, 0f));
                    c.Simetrico(s => c.Barra(Mat.MetalOscuro, t.p + q * new Vector3(s * t.l * 0.35f, 0.65f, -0.05f), t.p + q * new Vector3(s * t.l * 0.35f, 0.04f, -0.45f), 0.045f, 6));
                    c.Caja(Mat.MetalOscuro, t.p + q * new Vector3(0f, 0.55f, 0.07f), new Vector3(t.l * 0.7f, 0.1f, 0.03f), 0f, new Vector3(-10f, t.g, 0f));
                }
                else if (defensa == "troncos")
                {
                    for (int fila = 0; fila < 3; fila++)
                        c.Barra(fila == 1 ? Mat.MaderaOscura : Mat.Madera, t.p + q * new Vector3(-t.l * 0.54f, 0.14f + fila * 0.25f, 0f), t.p + q * new Vector3(t.l * 0.54f, 0.14f + fila * 0.25f, 0f), 0.14f, 6);
                    c.Barra(chapa, t.p + q * new Vector3(-t.l * 0.4f, 0f, 0.17f), t.p + q * new Vector3(-t.l * 0.4f, 0.95f, 0.17f), 0.08f, 6);
                }
                else if (defensa == "hormigon")
                {
                    c.Caja(Mat.Hormigon, t.p + q * new Vector3(0f, 0.36f, 0f), new Vector3(t.l * 1.02f, 0.72f, 0.42f), 0.1f, giro);
                    c.Caja(chapa, t.p + q * new Vector3(0f, 0.78f, 0f), new Vector3(t.l * 0.55f, 0.14f, 0.46f), 0.05f, giro);
                }
                else
                {
                    c.Caja(chapa, t.p + q * new Vector3(-t.l * 0.23f, 0.38f, 0f), new Vector3(t.l * 0.5f, 0.76f, 0.08f), 0.015f, new Vector3(0f, t.g, c.Rango(-7f, 7f)));
                    c.Caja(Mat.Gris, t.p + q * new Vector3(t.l * 0.22f, 0.3f, 0.06f), new Vector3(t.l * 0.45f, 0.6f, 0.07f), 0.015f, new Vector3(0f, t.g + 8f, c.Rango(-10f, 10f)));
                    c.Tubo(Mat.Goma, t.p + q * new Vector3(t.l * 0.15f, 0.12f, 0.2f), 0.26f, 0.13f, 0.2f, Eje.Y, 6);
                }
            }
            // trebol del arma
            float y = arma == "pesada" ? 1.0f : 1.08f, zm = 0.55f;
            c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(0f, y - 0.2f, zm), new Vector3(s * 0.38f, 0.02f, zm + 0.25f), 0.04f, 6));
            c.Barra(Mat.MetalOscuro, new Vector3(0f, y - 0.15f, zm), new Vector3(0f, 0.02f, zm - 0.55f), 0.04f, 6);
            var (cab, cano) = c.Torreta(new Vector3(0f, y - 0.12f, zm), new Vector3(0f, y, zm + 0.3f), true);
            float largo = arma == "pesada" ? 1.1f : 0.85f;
            c.En(cab, () =>
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y, zm), new Vector3(arma == "doble" ? 0.36f : arma == "pesada" ? 0.28f : 0.18f, arma == "pesada" ? 0.24f : 0.17f, 0.56f), 0.03f);
                c.Caja(chapa, new Vector3(-0.27f, y - 0.05f, zm), new Vector3(0.18f, 0.22f, 0.28f), 0.03f);
                c.Simetrico(s => c.Barra(Mat.Madera, new Vector3(s * 0.07f, y - 0.02f, zm - 0.26f), new Vector3(s * 0.1f, y - 0.08f, zm - 0.44f), 0.028f, 6));
                if (f.Si("escudo"))
                    c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.33f, y + 0.02f, zm + 0.34f), new Vector3(0.42f, 0.55f, 0.04f), 0.012f, new Vector3(0f, s * 14f, 0f)));
            });
            c.En(cano, () =>
            {
                void Uno(float x, float dy, float r) => c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + dy, zm + 0.28f + largo * 0.5f), r, largo, Eje.Z, 6);
                float zp = zm + 0.28f + largo;
                if (arma == "simple") { Uno(0f, 0f, 0.03f); c.Cilindro(Mat.Metal, new Vector3(0f, y, zm + 0.55f), 0.065f, 0.5f, Eje.Z, 8); }
                else if (arma == "doble") c.Simetrico(s => { Uno(s * 0.1f, 0f, 0.03f); c.Cilindro(Mat.Metal, new Vector3(s * 0.1f, y, zp), 0.05f, 0.1f, Eje.Z, 8); });
                else if (arma == "rotativa")
                {
                    for (int i = 0; i < 5; i++) { float g = i * Mathf.PI * 0.4f; Uno(Mathf.Cos(g) * 0.075f, Mathf.Sin(g) * 0.075f, 0.025f); }
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, zm + 0.36f), 0.12f, 0.14f, Eje.Z, 8);
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, zp - 0.08f), 0.115f, 0.06f, Eje.Z, 8);
                }
                else { Uno(0f, 0f, 0.055f); c.Cilindro(Mat.Metal, new Vector3(0f, y, zm + 0.5f), 0.095f, 0.38f, Eje.Z, 10); c.Cilindro(Mat.Metal, new Vector3(0f, y, zp), 0.095f, 0.16f, Eje.Z, 8); }
            });
            c.Boca(new Vector3(0f, y, zm + 0.34f + largo));
            if (techo != "ninguno")
            {
                c.Simetrico(s => c.Simetrico(sz => c.Barra(Mat.MaderaOscura, new Vector3(s * 1.2f, 0f, sz * 0.8f - 0.1f), new Vector3(s * 1.2f, sz > 0 ? 1.85f : 2.05f, sz * 0.8f - 0.1f), 0.06f, 6)));
                if (techo == "lona") c.Casco(Mat.Tela, 0f, (-1.15f, 2.75f, 1.98f, 2.12f, 0.2f), (-0.1f, 2.6f, 1.86f, 1.96f, 0.2f), (0.95f, 2.75f, 1.76f, 1.9f, 0.2f));
                else if (techo == "chapa")
                {
                    c.Caja(Mat.Gris, new Vector3(0f, 1.98f, -0.1f), new Vector3(2.7f, 0.06f, 2.1f), 0.02f, new Vector3(7f, 0f, 0f));
                    c.Repetir(7, i => c.Caja(Mat.Metal, new Vector3(-1.2f + i * 0.4f, 2.03f, -0.1f), new Vector3(0.09f, 0.06f, 2.12f), 0f, new Vector3(7f, 0f, 0f)));
                }
                else
                {
                    c.Repetir(6, i => c.Barra(Mat.Madera, new Vector3(-1.4f, 2.0f - i * 0.03f, -1.0f + i * 0.36f), new Vector3(1.4f, 2.0f - i * 0.03f, -1.0f + i * 0.36f), 0.17f, 6));
                    c.Repetir(3, i => c.Caja(chapa, new Vector3(-0.8f + i * 0.8f, 2.22f, -0.1f), new Vector3(0.7f, 0.2f, 0.9f), 0.08f));
                }
            }
            if (extra == "cajas")
            {
                c.Caja(Mat.Oliva, new Vector3(-0.65f, 0.16f, -0.15f), new Vector3(0.5f, 0.32f, 0.3f), 0.03f);
                c.Caja(Mat.Oliva, new Vector3(-0.62f, 0.44f, -0.15f), new Vector3(0.42f, 0.24f, 0.28f), 0.03f, new Vector3(0f, 18f, 0f));
                c.Caja(Mat.Amarillo, new Vector3(-0.65f, 0.16f, -0.31f), new Vector3(0.3f, 0.08f, 0.02f));
            }
            else if (extra == "alambre")
            {
                // concertina: helice de tramos rectos sobre estacas
                var ant = new Vector3(-1.35f, 0.54f, 1.85f);
                for (int i = 1; i <= 18; i++)
                {
                    float g = i * Mathf.PI * 2f / 3f;
                    var p = new Vector3(-1.35f + i * 0.15f, 0.29f + Mathf.Cos(g) * 0.25f, 1.85f + Mathf.Sin(g) * 0.25f);
                    c.Barra(Mat.Acero, ant, p, 0.018f, 5); ant = p;
                }
                c.Repetir(3, i => c.Barra(Mat.MetalOscuro, new Vector3(-1.2f + i * 1.2f, 0f, 1.85f), new Vector3(-1.2f + i * 1.2f, 0.62f, 1.85f), 0.03f, 5));
            }
            else if (extra == "bandera")
            {
                c.Barra(Mat.Metal, new Vector3(-1.05f, 0f, -0.7f), new Vector3(-1.05f, 2.6f, -0.7f), 0.035f, 6);
                c.Caja(Mat.Rojo, new Vector3(-0.67f, 2.38f, -0.7f), new Vector3(0.74f, 0.42f, 0.03f));
                c.Esfera(Mat.Amarillo, new Vector3(-1.05f, 2.63f, -0.7f), 0.06f, 8, 4);
            }
            else
            {
                c.Cable(Mat.MetalOscuro, 0.05f, 6, new Vector3(0.75f, 0f, -0.3f), new Vector3(0.75f, 1.65f, -0.3f), new Vector3(0.75f, 1.65f, -0.12f));
                c.Caja(Mat.Metal, new Vector3(0.75f, 1.65f, -0.07f), new Vector3(0.08f, 0.08f, 0.03f));
                c.Caja(Mat.Oliva, new Vector3(0.75f, 0.2f, -0.3f), new Vector3(0.36f, 0.4f, 0.36f), 0.04f);
            }
            var luz = new Vector3(0f, y + 0.13f, zm - 0.1f);
            c.Cilindro(Mat.MetalOscuro, luz, 0.03f, 0.05f, Eje.Y, 6);
            var on = c.NuevoGrupo("Ocupado", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0.04f, 0f), 0.04f, 6, 3));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(4, i => c.Caja(chapa, new Vector3(c.Rango(-1.2f, 1.2f), 0.08f, c.Rango(-0.4f, 1.6f)), new Vector3(0.35f, 0.14f, 0.25f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
            c.Colision(new Vector3(0f, 0.4f, 1.15f), new Vector3(2.4f, 0.8f, 0.45f));
            c.Colision(new Vector3(-1.15f, 0.4f, 0f), new Vector3(0.45f, 0.8f, 1.9f));
            c.Colision(new Vector3(1.15f, 0.4f, 0f), new Vector3(0.45f, 0.8f, 1.9f));
        }
    }
}
