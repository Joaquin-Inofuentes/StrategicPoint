using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Torretas de energia (ficcion). E: base(disco|tripode|pilar|garras|reactor), emisor(bobina|orbe|rieles|prisma|aros|horquilla),
    // condensadores(0|2|3|4), flotante(ninguno|aro|esquirlas), aletas(0|1).
    [FamiliaMil("torretas_energia", "torretas")]
    public sealed class Familia_TorretasEnergia : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string bas = f.Texto("base", "disco"), emisor = f.Texto("emisor", "bobina"), flot = f.Texto("flotante", "ninguno");
            int cond = f.Entero("condensadores", 0);
            var chapa = Mat.Acento;
            float h = 0.9f;
            if (bas == "disco")
            {
                h = 0.6f;
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 14, new Vector2(1f, 0f), new Vector2(1f, 0.16f), new Vector2(0.75f, 0.28f));
                c.Cilindro(Mat.LuzCian, new Vector3(0f, 0.31f, 0f), 0.62f, 0.06f, Eje.Y, 14);
                c.Cono(chapa, new Vector3(0f, 0.47f, 0f), 0.55f, 0.35f, 0.28f, Eje.Y, 12);
            }
            else if (bas == "tripode")
            {
                h = 1.0f;
                c.Repetir(3, i =>
                {
                    var p = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 1f);
                    c.Cable(chapa, 0.08f, 6, p * 1.0f + new Vector3(0f, 0.06f, 0f), p * 0.75f + new Vector3(0f, 0.75f, 0f), new Vector3(0f, 0.85f, 0f));
                    c.Cilindro(Mat.MetalOscuro, p * 1.0f + new Vector3(0f, 0.05f, 0f), 0.16f, 0.1f, Eje.Y, 8);
                });
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.85f, 0f), 0.22f, 0.25f, Eje.Y, 10);
            }
            else if (bas == "pilar")
            {
                h = 1.8f;
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 8, new Vector2(0.75f, 0f), new Vector2(0.7f, 0.2f), new Vector2(0.3f, 0.45f), new Vector2(0.25f, 1.7f));
                for (int i = 0; i < 3; i++) c.Cilindro(i % 2 == 0 ? chapa : Mat.LuzCian, new Vector3(0f, 0.75f + i * 0.35f, 0f), 0.42f - i * 0.03f, i % 2 == 0 ? 0.18f : 0.09f, Eje.Y, 10);
            }
            else if (bas == "garras")
            {
                h = 0.85f;
                c.Repetir(4, i =>
                {
                    float g = i * 90f + 45f;
                    var q = Quaternion.Euler(0f, g, 0f);
                    c.Caja(chapa, q * new Vector3(0f, 0.45f, 0.6f), new Vector3(0.24f, 0.18f, 0.95f), 0.06f, new Vector3(32f, g, 0f));
                    c.Caja(Mat.MetalOscuro, q * new Vector3(0f, 0.12f, 1.05f), new Vector3(0.3f, 0.24f, 0.34f), 0.07f, new Vector3(0f, g, 0f));
                });
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.68f, 0f), 0.4f, 0.28f, Eje.Y, 8);
            }
            else
            {
                h = 1.1f;
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.1f, 0f), 0.95f, 0.2f, Eje.Y, 6);
                c.Cilindro(Mat.LuzCian, new Vector3(0f, 0.55f, 0f), 0.38f, 0.75f, Eje.Y, 8);
                c.Repetir(6, i => { float g = i * 60f; c.Caja(chapa, Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0.57f, 0.47f), new Vector3(0.15f, 0.82f, 0.13f), 0.035f, new Vector3(0f, g, 0f)); });
                c.Cilindro(chapa, new Vector3(0f, 1.0f, 0f), 0.6f, 0.14f, Eje.Y, 6);
            }
            for (int i = 0; i < cond; i++)
            {
                float g = cond == 2 ? 90f + i * 180f : cond == 3 ? 60f + i * 120f : 45f + i * 90f;
                var d = Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0f, bas == "reactor" || bas == "disco" ? 1.1f : 0.85f);
                c.Cilindro(Mat.Metal, d + new Vector3(0f, 0.32f, 0f), 0.17f, 0.64f, Eje.Y, 8);
                c.Cupula(Mat.LuzCian, d + new Vector3(0f, 0.64f, 0f), 0.14f, 0.16f, 8, 3);
                c.Cable(Mat.Negro, 0.04f, 5, d + new Vector3(0f, 0.55f, 0f), d * 0.55f + new Vector3(0f, 0.75f, 0f), new Vector3(0f, bas == "disco" ? 0.45f : 0.65f, 0f));
            }
            c.Cilindro(Mat.Metal, new Vector3(0f, h, 0f), 0.34f, 0.12f, Eje.Y, 12);

            float yg = h + 0.55f;
            var (cab, cano) = c.Torreta(new Vector3(0f, h, 0f), new Vector3(0f, yg, 0.25f));
            var boca = new Vector3(0f, yg, 1.1f);
            if (emisor == "bobina")
            {
                boca = new Vector3(0f, h + 1.45f, 0.1f);
                c.En(cab, () => c.Cilindro(chapa, new Vector3(0f, h + 0.18f, 0f), 0.3f, 0.26f, Eje.Y, 10));
                c.En(cano, () =>
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.75f, 0f), 0.09f, 1.0f, Eje.Y, 8);
                    for (int i = 0; i < 5; i++) c.Cilindro(Mat.Laton, new Vector3(0f, h + 0.42f + i * 0.15f, 0f), 0.27f - i * 0.028f, 0.075f, Eje.Y, 10);
                    c.Cilindro(chapa, new Vector3(0f, h + 1.22f, 0f), 0.4f, 0.1f, Eje.Y, 12);
                    c.Esfera(Mat.LuzCian, new Vector3(0f, h + 1.43f, 0f), 0.2f, 10, 6);
                });
            }
            else if (emisor == "orbe")
            {
                boca = new Vector3(0f, yg, 0.5f);
                c.En(cab, () =>
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.1f, 0f), 0.28f, 0.12f, Eje.Y, 10);
                    c.Repetir(3, i =>
                    {
                        var q = Quaternion.Euler(0f, i * 120f + 60f, 0f);
                        c.Cable(chapa, 0.07f, 6, q * new Vector3(0f, h + 0.1f, 0.25f), q * new Vector3(0f, yg - 0.05f, 0.58f), q * new Vector3(0f, yg + 0.45f, 0.33f));
                    });
                });
                c.En(cano, () => { c.Esfera(Mat.LuzCian, new Vector3(0f, yg + 0.05f, 0f), 0.34f, 12, 8); c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.2f, 0f), 0.09f, 0.18f, Eje.Y, 8); });
            }
            else if (emisor == "rieles")
            {
                boca = new Vector3(0f, yg, 1.55f);
                c.En(cab, () =>
                {
                    c.Casco(chapa, 0f, (-0.65f, 0.4f, yg - 0.2f, yg + 0.18f, 0.25f), (-0.2f, 0.66f, yg - 0.3f, yg + 0.3f, 0.3f), (0.35f, 0.5f, yg - 0.24f, yg + 0.22f, 0.3f));
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.14f, 0f), 0.18f, 0.24f, Eje.Y, 8);
                });
                c.En(cano, () =>
                {
                    c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(0f, yg + s * 0.13f, 0.92f), new Vector3(0.2f, 0.09f, 1.3f), 0.025f));
                    c.Caja(Mat.LuzCian, new Vector3(0f, yg, 0.85f), new Vector3(0.06f, 0.08f, 1.15f));
                    c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, yg, 0.5f + i * 0.4f), new Vector3(0.32f, 0.44f, 0.09f), 0.03f));
                });
            }
            else if (emisor == "prisma")
            {
                boca = new Vector3(0f, yg, 1.0f);
                c.En(cab, () =>
                {
                    c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.45f, yg - 0.12f, 0f), new Vector3(0.14f, 0.75f, 0.34f), 0.05f));
                    c.Caja(chapa, new Vector3(0f, h + 0.13f, 0f), new Vector3(0.95f, 0.16f, 0.42f), 0.05f);
                });
                c.En(cano, () =>
                {
                    c.Revolucion(Mat.LuzCian, new Vector3(0f, yg, 0.1f), Eje.Z, 4, new Vector2(0f, -0.55f), new Vector2(0.33f, -0.1f), new Vector2(0f, 0.9f));
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yg, 0f), 0.08f, 0.82f, Eje.X, 8);
                });
            }
            else if (emisor == "aros")
            {
                boca = new Vector3(0f, yg, 1.35f);
                c.En(cab, () =>
                {
                    c.Cilindro(chapa, new Vector3(0f, yg, -0.2f), 0.33f, 0.6f, Eje.Z, 10);
                    c.Cupula(Mat.MetalOscuro, new Vector3(0f, yg + 0.28f, -0.25f), 0.17f, 0.18f, 8, 3);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.15f, -0.1f), 0.14f, 0.3f, Eje.Y, 8);
                });
                c.En(cano, () =>
                {
                    c.Cilindro(Mat.Metal, new Vector3(0f, yg, 0.7f), 0.08f, 1.2f, Eje.Z, 8);
                    for (int i = 0; i < 3; i++) c.Tubo(i == 1 ? chapa : Mat.MetalOscuro, new Vector3(0f, yg, 0.4f + i * 0.33f), 0.33f - i * 0.06f, 0.14f, 0.09f, Eje.Z, 10);
                    c.Esfera(Mat.LuzCian, new Vector3(0f, yg, 1.34f), 0.13f, 8, 5);
                });
            }
            else
            {
                boca = new Vector3(0f, yg, 1.2f);
                c.En(cab, () =>
                {
                    c.Caja(chapa, new Vector3(0f, yg - 0.05f, -0.15f), new Vector3(0.9f, 0.45f, 0.55f), 0.12f);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h + 0.18f, -0.1f), 0.17f, 0.3f, Eje.Y, 8);
                });
                c.En(cano, () =>
                {
                    c.Simetrico(s =>
                    {
                        c.Cable(Mat.Metal, 0.075f, 6, new Vector3(s * 0.34f, yg, 0.1f), new Vector3(s * 0.5f, yg, 0.65f), new Vector3(s * 0.22f, yg, 1.25f));
                        c.Esfera(Mat.LuzCian, new Vector3(s * 0.22f, yg, 1.25f), 0.11f, 8, 4);
                    });
                    c.Barra(Mat.LuzCian, new Vector3(-0.2f, yg, 1.25f), new Vector3(0.2f, yg + 0.06f, 1.27f), 0.02f, 5);
                    c.Cilindro(Mat.LuzCian, new Vector3(0f, yg - 0.02f, 0.2f), 0.13f, 0.18f, Eje.Z, 8);
                });
            }
            c.Boca(boca);
            if (f.Si("aletas"))
                c.En(cab, () => c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-0.95f, yg - 0.05f), new Vector2(-0.25f, yg - 0.18f), new Vector2(-0.15f, yg + 0.15f), new Vector2(-0.85f, yg + 0.75f) }, 0.07f, s * 0.42f)));
            if (flot == "aro")
            {
                var centro = new Vector3(0f, yg, 0f);
                var g = c.NuevoGrupo("Halo", centro, Mov.Giro, Vector3.up, 0.5f);
                c.En(g, () =>
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * 45f;
                        c.Caja(i % 2 == 0 ? chapa : Mat.LuzCian, centro + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 0.95f), new Vector3(0.55f, 0.1f, 0.12f), 0.03f, new Vector3(0f, a, 0f));
                    }
                });
            }
            else if (flot == "esquirlas")
            {
                var centro = new Vector3(0f, yg + 0.5f, 0f);
                var g = c.NuevoGrupo("Esquirlas", centro, Mov.Giro, Vector3.up, 0.35f);
                c.En(g, () =>
                {
                    for (int i = 0; i < 4; i++)
                    {
                        var p = centro + Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, (i % 2) * 0.3f, 0.85f);
                        c.Revolucion(Mat.LuzCian, p, Eje.Y, 4, new Vector2(0f, -0.3f), new Vector2(0.13f, 0f), new Vector2(0f, 0.3f));
                    }
                });
            }
            var luz = new Vector3(0f, h, 0.35f);
            c.Cilindro(Mat.MetalOscuro, luz, 0.05f, 0.04f, Eje.Z, 6);
            var on = c.NuevoGrupo("Cargada", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.03f), 0.07f, 6, 3));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-1f, 1f), 0.08f, c.Rango(-1f, 1f)), new Vector3(0.24f, 0.12f, 0.16f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
        }
    }
}
