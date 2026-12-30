using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Canones antiaereos multiples. E: montaje(cruz|pedestal|remolque|plataforma|tripode), canos(2|4|6|8), disposicion(fila|cuadro|laterales),
    // radar(ninguno|plato|panel|barra), escudo, asiento.
    [FamiliaMil("antiaereos", "torretas")]
    public sealed class Familia_Antiaereos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string mont = f.Texto("montaje", "cruz"), disp = f.Texto("disposicion", "fila"), radar = f.Texto("radar", "ninguno");
            int canos = f.Entero("canos", 2);
            var chapa = Mat.Acento;
            float h = 0.8f;
            if (mont == "cruz")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 1.45f, 0.2f, 0f), new Vector3(0f, 0.3f, 0f), 0.11f, 6));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.3f, -1.6f), new Vector3(0f, 0.3f, 1.3f), 0.11f, 6);
                foreach (var p in new[] { new Vector3(1.45f, 0f, 0f), new Vector3(-1.45f, 0f, 0f), new Vector3(0f, 0f, -1.6f), new Vector3(0f, 0f, 1.3f) })
                {
                    c.Cilindro(Mat.Metal, p + new Vector3(0f, 0.05f, 0f), 0.24f, 0.1f, Eje.Y, 8);
                    c.Barra(Mat.Metal, p + new Vector3(0f, 0.08f, 0f), p + new Vector3(0f, 0.25f, 0f), 0.05f, 6);
                }
                c.Cilindro(chapa, new Vector3(0f, 0.55f, 0f), 0.4f, 0.45f, Eje.Y, 10);
            }
            else if (mont == "pedestal")
            {
                h = 1.2f;
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 8, new Vector2(1.2f, 0f), new Vector2(1.1f, 0.3f), new Vector2(0.6f, 0.4f), new Vector2(0.5f, 1.1f));
                c.Repetir(4, i => c.Caja(chapa, Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 0.72f, 0.54f), new Vector3(0.22f, 0.65f, 0.08f), 0.02f, new Vector3(-6f, i * 90f, 0f)));
            }
            else if (mont == "remolque")
            {
                h = 0.95f;
                c.Caja(chapa, new Vector3(0f, 0.6f, 0f), new Vector3(1.3f, 0.3f, 2.2f), 0.07f);
                c.Simetrico(s => c.Simetrico(z =>
                {
                    c.Cilindro(Mat.Goma, new Vector3(s * 0.8f, 0.38f, z * 0.72f), 0.38f, 0.24f, Eje.X, 10);
                    c.Cilindro(Mat.Metal, new Vector3(s * 0.8f, 0.38f, z * 0.72f), 0.18f, 0.3f, Eje.X, 8);
                }));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.55f, 1.1f), new Vector3(0f, 0.3f, 2.1f), 0.08f, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.2f, 0.3f, 2.1f), new Vector3(0.2f, 0.3f, 2.1f), 0.05f, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.3f, 1.9f), new Vector3(0f, 0.03f, 1.9f), 0.05f, 6);
            }
            else if (mont == "plataforma")
            {
                h = 1.35f;
                c.Caja(chapa, new Vector3(0f, 0.85f, 0f), new Vector3(2.6f, 0.14f, 2.6f), 0.04f);
                c.Simetrico(s => c.Simetrico(z =>
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 1.25f, 0f, z * 1.25f), new Vector3(s * 1.0f, 0.82f, z * 1.0f), 0.09f, 6);
                    c.Barra(Mat.Metal, new Vector3(s * 1.25f, 0.9f, z * 1.25f), new Vector3(s * 1.25f, 1.35f, z * 1.25f), 0.035f, 5);
                }));
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * 1.25f, 1.35f, -1.25f), new Vector3(s * 1.25f, 1.35f, 1.25f), 0.035f, 5));
                c.Barra(Mat.Metal, new Vector3(-1.25f, 1.35f, -1.25f), new Vector3(1.25f, 1.35f, -1.25f), 0.035f, 5);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.12f, 0f), 0.45f, 0.42f, Eje.Y, 10);
            }
            else
            {
                h = 1.25f;
                c.Repetir(3, i =>
                {
                    var p = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 1.35f);
                    c.Barra(chapa, p + new Vector3(0f, 0.08f, 0f), new Vector3(0f, 0.95f, 0f), 0.1f, 6);
                    c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.05f, 0f), 0.2f, 0.1f, Eje.Y, 8);
                    c.Barra(Mat.Metal, p * 0.55f + new Vector3(0f, 0.47f, 0f), new Vector3(0f, 0.3f, 0f), 0.04f, 5);
                });
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.05f, 0f), 0.2f, 0.45f, Eje.Y, 8);
            }
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h, 0f), 0.55f, 0.12f, Eje.Y, 12);
            float yg = h + 0.65f;
            var (cab, cano) = c.Torreta(new Vector3(0f, h, 0f), new Vector3(0f, yg, 0.3f));
            // posiciones de los canos
            var pos = new Vector2[canos];
            for (int i = 0; i < canos; i++)
            {
                if (disp == "fila") pos[i] = new Vector2((i - (canos - 1) * 0.5f) * (canos > 4 ? 0.18f : 0.26f), 0f);
                else if (disp == "cuadro") { int col = canos / 2; pos[i] = new Vector2((i % col - (col - 1) * 0.5f) * 0.2f, (i / col) * 0.22f - 0.11f); }
                else
                {
                    int porLado = canos / 2, lado = i < porLado ? -1 : 1, k = i % porLado;
                    pos[i] = new Vector2(lado * (0.68f + (porLado > 2 ? (k % 2) * 0.17f : 0f)), porLado > 2 ? (k / 2) * 0.22f - 0.11f : porLado == 2 ? k * 0.22f - 0.11f : 0f);
                }
            }
            c.En(cab, () =>
            {
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-0.45f, h + 0.05f), new Vector2(0.4f, h + 0.05f), new Vector2(0.18f, yg + 0.12f), new Vector2(-0.18f, yg + 0.12f) }, 0.1f, s * 0.36f));
                c.Barra(Mat.MetalOscuro, new Vector3(-0.55f, yg, 0f), new Vector3(0.55f, yg, 0f), 0.07f, 8);
                if (disp == "laterales")
                {
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.72f, yg, 0f), new Vector3(0.38f, 0.44f, 0.72f), 0.07f));
                    c.Caja(chapa, new Vector3(0f, yg + 0.02f, -0.1f), new Vector3(0.45f, 0.35f, 0.4f), 0.07f);
                }
                else
                {
                    float an = disp == "fila" ? (canos > 4 ? 0.18f : 0.26f) * canos + 0.12f : 0.1f * canos + 0.24f;
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, yg, 0.05f), new Vector3(an, disp == "cuadro" ? 0.48f : 0.28f, 0.66f), 0.06f);
                    c.Simetrico(s => c.Caja(chapa, new Vector3(s * (an * 0.5f + 0.13f), yg - 0.05f, -0.05f), new Vector3(0.24f, 0.34f, 0.42f), 0.05f));
                }
                if (f.Si("escudo"))
                    c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(0.5f, h + 0.1f), new Vector2(0.58f, h + 0.1f), new Vector2(0.45f, yg + 0.55f), new Vector2(0.37f, yg + 0.55f) }, 0.55f, s * (disp == "laterales" ? 0.34f : 0.92f)));
                if (f.Si("asiento"))
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, h + 0.1f, -0.2f), new Vector3(0f, h + 0.2f, -0.9f), 0.05f, 6);
                    c.Caja(Mat.Cuero, new Vector3(0f, h + 0.24f, -0.9f), new Vector3(0.42f, 0.1f, 0.36f), 0.04f);
                    c.Caja(Mat.Cuero, new Vector3(0f, h + 0.5f, -1.1f), new Vector3(0.42f, 0.42f, 0.1f), 0.04f, new Vector3(-10f, 0f, 0f));
                    c.Anillo(Mat.Metal, new Vector3(0f, yg + 0.1f, -0.55f), 0.13f, 0.04f, Eje.Z, 8, 4);
                    c.Barra(Mat.Metal, new Vector3(0f, yg + 0.1f, -0.55f), new Vector3(0f, yg, -0.2f), 0.025f, 5);
                }
                var br = new Vector3(-0.5f, yg + 0.75f, -0.3f);
                if (radar != "ninguno") c.Barra(Mat.Metal, new Vector3(-0.36f, yg, -0.1f), br, 0.045f, 6);
                if (radar == "plato")
                {
                    c.Revolucion(Mat.Metal, br, new Vector3(0f, 0.3f, 1f), 12, new Vector2(0.03f, -0.08f), new Vector2(0.38f, 0.07f), new Vector2(0.33f, 0.09f), new Vector2(0f, -0.02f));
                    c.Barra(Mat.MetalOscuro, br, br + new Vector3(0f, 0.08f, 0.28f), 0.025f, 5);
                }
                else if (radar == "panel")
                {
                    c.Caja(Mat.Metal, br + new Vector3(0f, 0.12f, 0f), new Vector3(0.62f, 0.55f, 0.1f), 0.03f, new Vector3(-20f, 0f, 0f));
                    c.Repetir(4, i => c.Caja(Mat.MetalOscuro, br + new Vector3(0f, -0.06f + i * 0.12f, 0.085f - i * 0.043f), new Vector3(0.52f, 0.04f, 0.03f), 0f, new Vector3(-20f, 0f, 0f)));
                }
                else if (radar == "barra")
                {
                    c.Caja(Mat.Metal, br + new Vector3(0.1f, 0.06f, 0f), new Vector3(1.1f, 0.14f, 0.18f), 0.05f);
                    c.Simetrico(s => c.Cilindro(Mat.Metal, br + new Vector3(0.1f + s * 0.45f, 0.06f, 0.1f), 0.05f, 0.03f, Eje.Z, 6));
                }
            });
            float largo = canos >= 6 ? 1.3f : canos == 4 ? 1.6f : 2.1f, r = canos >= 6 ? 0.035f : canos == 4 ? 0.045f : 0.07f;
            c.En(cano, () =>
            {
                foreach (var p in pos)
                {
                    c.Cilindro(Mat.Metal, new Vector3(p.x, yg + p.y, 0.35f + largo * 0.5f), r, largo, Eje.Z, 6);
                    c.Cono(Mat.MetalOscuro, new Vector3(p.x, yg + p.y, 0.35f + largo), r * 1.15f, r * 1.8f, 0.16f, Eje.Z, 6);
                }
            });
            c.Boca(new Vector3(0f, yg, 0.45f + largo));
            var luz = new Vector3(0f, h, 0.56f);
            c.Cilindro(Mat.LuzRoja, luz, 0.05f, 0.04f, Eje.Z, 6);
            var on = c.NuevoGrupo("Encendido", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.03f), 0.065f, 6, 3));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-1.3f, 1.3f), 0.08f, c.Rango(-1.3f, 1.3f)), new Vector3(0.3f, 0.14f, 0.2f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
        }
    }
}
