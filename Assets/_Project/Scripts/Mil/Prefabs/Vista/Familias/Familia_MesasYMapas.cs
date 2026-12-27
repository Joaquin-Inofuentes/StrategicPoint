using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Mesas de mando, pizarras y mapas. E: tipo(mando|pizarra|cartelera|holo|caballete|plegable|cajones|maqueta|escritorio|pantalla), lampara, radio, sillas, papeles.
    [FamiliaMil("mesas_y_mapas", "desplegables")]
    public sealed class Familia_MesasYMapas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "mando");
            var color = Mat.Acento;
            var marcas = c.NuevoGrupo("Plan", new Vector3(0f, 1f, 0f), Mov.Muestra);
            float alturaMesa = 0.9f, mx = 0.8f;

            // hoja de mapa apoyada en un plano horizontal
            void MapaPlano(float y, float an, float fo)
            {
                c.Caja(Mat.Arena, new Vector3(0f, y, 0f), new Vector3(an, 0.012f, fo));
                c.Planta(Mat.Verde, new[] { new Vector2(-an * 0.42f, -fo * 0.3f), new Vector2(-an * 0.15f, -fo * 0.4f), new Vector2(-an * 0.05f, -fo * 0.05f), new Vector2(-an * 0.3f, fo * 0.2f) }, 0.008f, y + 0.01f);
                c.Planta(Mat.Verde, new[] { new Vector2(an * 0.12f, fo * 0.05f), new Vector2(an * 0.4f, fo * 0.1f), new Vector2(an * 0.35f, fo * 0.42f), new Vector2(an * 0.15f, fo * 0.35f) }, 0.008f, y + 0.01f);
                c.Planta(Mat.Azul, new[] { new Vector2(an * 0.02f, -fo * 0.48f), new Vector2(an * 0.1f, -fo * 0.48f), new Vector2(an * 0.04f, 0f), new Vector2(an * 0.14f, fo * 0.48f), new Vector2(an * 0.06f, fo * 0.48f), new Vector2(-an * 0.04f, 0f) }, 0.008f, y + 0.011f);
            }
            void Ficha(float x, float y, float z, Mat m) { c.Cilindro(m, new Vector3(x, y + 0.012f, z), 0.04f, 0.024f, Eje.Y, 8); c.Cono(m, new Vector3(x, y + 0.075f, z), 0.028f, 0.004f, 0.1f, Eje.Y, 8); }
            void Flechas(float y)
            {
                c.En(marcas, () =>
                {
                    c.Barra(Mat.Rojo, new Vector3(-0.45f, y + 0.03f, -0.2f), new Vector3(0.1f, y + 0.03f, 0.05f), 0.018f, 5);
                    c.Planta(Mat.Rojo, new[] { new Vector2(0.07f, -0.04f), new Vector2(0.25f, 0.12f), new Vector2(0.02f, 0.13f) }, 0.015f, y + 0.03f);
                });
            }
            // mapa vertical mirando a +Z
            void MapaMuro(Vector3 p, float an, float al, Mat fondo)
            {
                c.Caja(fondo, p, new Vector3(an, al, 0.02f));
                c.Frente(Mat.Verde, new[] { new Vector2(p.x - an * 0.4f, p.y - al * 0.3f), new Vector2(p.x - an * 0.1f, p.y - al * 0.35f), new Vector2(p.x - an * 0.02f, p.y + al * 0.05f), new Vector2(p.x - an * 0.32f, p.y + al * 0.3f) }, 0.01f, p.z + 0.014f);
                c.Frente(Mat.Azul, new[] { new Vector2(p.x + an * 0.04f, p.y - al * 0.45f), new Vector2(p.x + an * 0.13f, p.y - al * 0.45f), new Vector2(p.x + an * 0.06f, p.y), new Vector2(p.x + an * 0.2f, p.y + al * 0.45f), new Vector2(p.x + an * 0.11f, p.y + al * 0.45f), new Vector2(p.x - an * 0.03f, p.y) }, 0.01f, p.z + 0.015f);
                c.En(marcas, () =>
                {
                    // ruta a trazos terminada en una cruz sobre el objetivo
                    c.Repetir(4, i => { float u = i / 4.5f; c.Barra(Mat.Rojo, p + new Vector3(-an * 0.34f + an * 0.64f * u, -al * 0.24f + al * 0.46f * u * u, 0.03f), p + new Vector3(-an * 0.34f + an * 0.64f * (u + 0.13f), -al * 0.24f + al * 0.46f * (u + 0.13f) * (u + 0.13f), 0.03f), 0.014f, 5); });
                    var x = p + new Vector3(an * 0.3f, al * 0.2f, 0.035f);
                    c.Simetrico(s => c.Barra(Mat.Rojo, x + new Vector3(-0.07f, -s * 0.07f, 0f), x + new Vector3(0.07f, s * 0.07f, 0f), 0.022f, 5));
                });
                c.Repetir(3, i => c.Cilindro(i == 1 ? Mat.Amarillo : Mat.Rojo, p + new Vector3(-an * 0.22f + i * an * 0.24f, al * (i == 1 ? -0.18f : 0.22f), 0.03f), 0.03f, 0.03f, Eje.Z, 8));
            }
            void Patas(float an, float fo, float y, float r, Mat m) => c.Simetrico(sx => c.Simetrico(sz => c.Barra(m, new Vector3(sx * an * 0.5f, 0f, sz * fo * 0.5f), new Vector3(sx * an * 0.5f, y, sz * fo * 0.5f), r, 8)));

            if (tipo == "mando")
            {
                c.Caja(color, new Vector3(0f, 0.86f, 0f), new Vector3(1.7f, 0.09f, 1.1f), 0.025f);
                Patas(1.5f, 0.9f, 0.84f, 0.055f, Mat.MetalOscuro);
                c.Simetrico(s => c.Caja(color, new Vector3(s * 0.75f, 0.45f, 0f), new Vector3(0.06f, 0.3f, 0.9f), 0.012f));
                MapaPlano(0.913f, 1.4f, 0.85f);
                Ficha(-0.4f, 0.92f, 0.1f, Mat.Azul); Ficha(0.35f, 0.92f, -0.15f, Mat.Rojo); Ficha(0.45f, 0.92f, 0.22f, Mat.Rojo);
                Flechas(0.92f); alturaMesa = 0.905f; mx = 0.85f;
            }
            else if (tipo == "pizarra")
            {
                c.Caja(color, new Vector3(0f, 1.35f, 0f), new Vector3(1.6f, 1f, 0.06f), 0.015f);
                c.Caja(Mat.Blanco, new Vector3(0f, 1.35f, 0.028f), new Vector3(1.46f, 0.86f, 0.02f));
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, new Vector3(s * 0.84f, 0.1f, 0f), new Vector3(s * 0.84f, 1.5f, 0f), 0.03f, 8);
                    c.Barra(Mat.Metal, new Vector3(s * 0.84f, 0.12f, -0.35f), new Vector3(s * 0.84f, 0.12f, 0.35f), 0.03f, 8);
                    c.Simetrico(sz => c.Cilindro(Mat.Goma, new Vector3(s * 0.84f, 0.06f, sz * 0.33f), 0.06f, 0.05f, Eje.X, 10));
                });
                c.Caja(Mat.Acero, new Vector3(0f, 0.84f, 0.07f), new Vector3(1.3f, 0.04f, 0.1f), 0.008f);
                c.Repetir(3, i => c.Cilindro(i == 0 ? Mat.Rojo : i == 1 ? Mat.Azul : Mat.Negro, new Vector3(-0.3f + i * 0.18f, 0.88f, 0.08f), 0.018f, 0.13f, Eje.X, 6));
                c.Repetir(3, i => c.Barra(Mat.Negro, new Vector3(-0.6f, 1.62f - i * 0.14f, 0.042f), new Vector3(-0.15f - i * 0.08f, 1.62f - i * 0.14f, 0.042f), 0.012f, 5));
                c.Anillo(Mat.Azul, new Vector3(0.3f, 1.3f, 0.042f), 0.16f, 0.025f, Eje.Z, 14, 4);
                c.Simetrico(s => c.Barra(Mat.Rojo, new Vector3(-0.45f - 0.1f, 1.13f - s * 0.1f, 0.042f), new Vector3(-0.35f, 1.13f + s * 0.1f, 0.042f), 0.015f, 5));
                c.En(marcas, () => { c.Barra(Mat.Rojo, new Vector3(-0.4f, 1.15f, 0.05f), new Vector3(0.28f, 1.3f, 0.05f), 0.02f, 5); });
                mx = 0.9f;
            }
            else if (tipo == "cartelera")
            {
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.98f, 1.1f, -0.03f), new Vector3(0.12f, 2.2f, 0.12f), 0.02f));
                c.Caja(color, new Vector3(0f, 1.35f, -0.03f), new Vector3(1.86f, 1.15f, 0.07f), 0.015f);
                MapaMuro(new Vector3(0f, 1.35f, 0.015f), 1.6f, 0.95f, Mat.Arena);
                c.Cuna(Mat.MaderaOscura, new Vector3(0f, 2.24f, 0.08f), new Vector3(2.3f, 0.16f, 0.55f));
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 2.14f, -0.03f), new Vector3(2.1f, 0.06f, 0.12f), 0.01f);
                mx = 1.05f;
            }
            else if (tipo == "holo")
            {
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 8, new Vector2(0.55f, 0f), new Vector2(0.55f, 0.08f), new Vector2(0.26f, 0.2f), new Vector2(0.24f, 0.62f), new Vector2(0.72f, 0.8f), new Vector2(0f, 0.8f));
                c.Revolucion(color, Vector3.zero, Eje.Y, 8, new Vector2(0.62f, 0.8f), new Vector2(0.82f, 0.8f), new Vector2(0.82f, 0.9f), new Vector2(0.66f, 0.94f), new Vector2(0.62f, 0.8f));
                c.Cilindro(Mat.LuzCian, new Vector3(0f, 0.82f, 0f), 0.6f, 0.04f, Eje.Y, 16);
                var holo = c.NuevoGrupo("Holograma", new Vector3(0f, 1.1f, 0f), Mov.Giro, Vector3.up, 0.1f);
                c.En(holo, () =>
                {
                    c.Cono(Mat.LuzCian, new Vector3(-0.2f, 1.02f, 0.05f), 0.22f, 0.01f, 0.36f, Eje.Y, 6);
                    c.Cono(Mat.LuzCian, new Vector3(0.16f, 0.95f, -0.18f), 0.17f, 0.01f, 0.22f, Eje.Y, 5);
                    c.Caja(Mat.LuzCian, new Vector3(0.22f, 0.96f, 0.2f), new Vector3(0.12f, 0.24f, 0.12f));
                    c.Anillo(Mat.LuzCian, new Vector3(0f, 1.3f, 0f), 0.45f, 0.018f, Eje.Y, 20, 4);
                });
                c.En(marcas, () => { c.Esfera(Mat.LuzRoja, new Vector3(0.3f, 1.3f, 0.25f), 0.07f, 8, 4); c.Barra(Mat.LuzRoja, new Vector3(0.3f, 0.85f, 0.25f), new Vector3(0.3f, 1.3f, 0.25f), 0.012f, 5); });
                mx = 0.85f; alturaMesa = 0.93f;
            }
            else if (tipo == "caballete")
            {
                c.Simetrico(s => c.Barra(Mat.Madera, new Vector3(s * 0.55f, 0f, 0.28f), new Vector3(s * 0.2f, 1.85f, -0.02f), 0.035f, 7));
                c.Barra(Mat.Madera, new Vector3(0f, 0f, -0.6f), new Vector3(0f, 1.8f, -0.05f), 0.035f, 7);
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.78f, 0.2f), new Vector3(1.05f, 0.06f, 0.12f), 0.012f);
                var p = new Vector3(0f, 1.24f, 0.16f);
                c.Caja(color, p + new Vector3(0f, 0f, -0.03f), new Vector3(1.04f, 0.86f, 0.035f), 0.008f);
                MapaMuro(p, 0.94f, 0.76f, Mat.Arena);
                mx = 0.6f;
            }
            else if (tipo == "plegable")
            {
                c.Caja(color, new Vector3(0f, 0.76f, 0f), new Vector3(1.2f, 0.05f, 0.75f), 0.012f);
                c.Simetrico(s => c.Simetrico(k => c.Barra(Mat.Metal, new Vector3(s * 0.5f, 0f, k * 0.32f), new Vector3(s * 0.5f, 0.74f, -k * 0.32f), 0.025f, 8)));
                c.Barra(Mat.Metal, new Vector3(-0.5f, 0.37f, 0f), new Vector3(0.5f, 0.37f, 0f), 0.022f, 8);
                c.Caja(Mat.Blanco, new Vector3(-0.2f, 0.791f, 0.05f), new Vector3(0.45f, 0.012f, 0.35f), 0f, new Vector3(0f, 12f, 0f));
                c.Caja(Mat.Arena, new Vector3(0.22f, 0.797f, -0.05f), new Vector3(0.4f, 0.012f, 0.5f), 0f, new Vector3(0f, -18f, 0f));
                c.Barra(Mat.Rojo, new Vector3(0.1f, 0.81f, -0.15f), new Vector3(0.32f, 0.81f, 0.08f), 0.012f, 5);
                Flechas(0.8f); alturaMesa = 0.785f; mx = 0.6f;
            }
            else if (tipo == "cajones")
            {
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * 0.55f, 0.36f, 0f);
                    c.Caja(Mat.Oliva, p, new Vector3(0.45f, 0.72f, 0.7f), 0.035f);
                    c.Simetrico(k => c.Caja(Mat.MetalOscuro, p + new Vector3(0f, k * 0.2f, 0f), new Vector3(0.47f, 0.05f, 0.72f), 0.006f));
                });
                c.Repetir(4, i => c.Caja(color, new Vector3(0f, 0.76f, -0.33f + i * 0.22f), new Vector3(1.75f + (i % 2) * 0.08f, 0.07f, 0.205f), 0.012f));
                MapaPlano(0.802f, 1.0f, 0.65f);
                Ficha(-0.2f, 0.81f, 0.1f, Mat.Azul); Ficha(0.25f, 0.81f, -0.1f, Mat.Rojo);
                c.Cilindro(Mat.Acero, new Vector3(0.68f, 0.86f, 0.18f), 0.05f, 0.12f, Eje.Y, 10);
                Flechas(0.81f); alturaMesa = 0.795f; mx = 0.87f;
            }
            else if (tipo == "maqueta")
            {
                Patas(1.5f, 1.5f, 0.6f, 0.07f, Mat.MaderaOscura);
                c.Caja(color, new Vector3(0f, 0.64f, 0f), new Vector3(1.7f, 0.08f, 1.7f), 0.015f);
                c.Simetrico(s => { c.Caja(color, new Vector3(0f, 0.75f, s * 0.82f), new Vector3(1.7f, 0.16f, 0.07f), 0.015f); c.Caja(color, new Vector3(s * 0.82f, 0.75f, 0f), new Vector3(0.07f, 0.16f, 1.57f), 0.015f); });
                c.Caja(Mat.Arena, new Vector3(0f, 0.7f, 0f), new Vector3(1.58f, 0.05f, 1.58f));
                c.Cono(Mat.Verde, new Vector3(-0.35f, 0.89f, -0.3f), 0.38f, 0.02f, 0.34f, Eje.Y, 9);
                c.Cono(Mat.Verde, new Vector3(-0.05f, 0.82f, -0.45f), 0.24f, 0.02f, 0.2f, Eje.Y, 8);
                c.Cono(Mat.Gris, new Vector3(0.42f, 0.83f, 0.3f), 0.28f, 0.03f, 0.22f, Eje.Y, 7);
                c.Caja(Mat.Azul, new Vector3(0.15f, 0.728f, 0f), new Vector3(0.12f, 0.01f, 1.55f), 0f, new Vector3(0f, -10f, 0f));
                c.Caja(Mat.Madera, new Vector3(0.15f, 0.745f, 0.05f), new Vector3(0.24f, 0.025f, 0.1f));
                c.Repetir(3, i => c.Caja(Mat.Blanco, new Vector3(-0.5f + i * 0.16f, 0.765f, 0.4f + (i % 2) * 0.12f), new Vector3(0.11f, 0.08f, 0.09f), 0.01f));
                Ficha(-0.3f, 0.72f, 0.1f, Mat.Azul); Ficha(0.5f, 0.72f, -0.3f, Mat.Rojo);
                Flechas(0.78f); alturaMesa = 0.725f; mx = 0.9f;
            }
            else if (tipo == "escritorio")
            {
                c.Caja(color, new Vector3(0f, 0.76f, 0f), new Vector3(1.5f, 0.07f, 0.75f), 0.02f);
                c.Caja(color, new Vector3(0.5f, 0.365f, 0f), new Vector3(0.44f, 0.73f, 0.68f), 0.025f);
                c.Repetir(3, i => { c.Caja(Mat.MaderaOscura, new Vector3(0.5f, 0.15f + i * 0.22f, 0.345f), new Vector3(0.36f, 0.18f, 0.02f), 0.005f); c.Caja(Mat.Laton, new Vector3(0.5f, 0.15f + i * 0.22f, 0.37f), new Vector3(0.14f, 0.03f, 0.03f), 0.006f); });
                c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(-0.68f, 0f, s * 0.3f), new Vector3(-0.68f, 0.74f, s * 0.3f), 0.04f, 8));
                c.Caja(color, new Vector3(-0.1f, 0.5f, -0.33f), new Vector3(0.8f, 0.4f, 0.03f), 0.006f);
                c.Caja(Mat.Blanco, new Vector3(-0.15f, 0.801f, 0.1f), new Vector3(0.3f, 0.012f, 0.4f), 0f, new Vector3(0f, 8f, 0f));
                c.Caja(Mat.MetalOscuro, new Vector3(0.42f, 0.83f, -0.05f), new Vector3(0.3f, 0.08f, 0.24f), 0.025f);
                c.Repetir(3, i => c.Caja(Mat.Negro, new Vector3(0.42f, 0.88f + 0.001f * i, 0.04f - i * 0.06f), new Vector3(0.24f, 0.02f, 0.035f)));
                c.Caja(Mat.Blanco, new Vector3(0.42f, 0.95f, -0.12f), new Vector3(0.2f, 0.16f, 0.012f));
                c.En(marcas, () => c.Caja(Mat.Rojo, new Vector3(-0.15f, 0.815f, 0.1f), new Vector3(0.18f, 0.01f, 0.1f)));
                alturaMesa = 0.795f; mx = 0.75f;
            }
            else // pantalla de informe sobre tripode
            {
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f - Mathf.PI / 2f; c.Barra(Mat.MetalOscuro, new Vector3(Mathf.Cos(a) * 0.55f, 0f, Mathf.Sin(a) * 0.55f), new Vector3(0f, 0.6f, 0f), 0.03f, 7); });
                c.Barra(Mat.Metal, new Vector3(0f, 0.55f, 0f), new Vector3(0f, 1.3f, 0f), 0.04f, 10);
                c.Caja(color, new Vector3(0f, 1.6f, 0.02f), new Vector3(1.5f, 0.92f, 0.11f), 0.035f);
                c.Caja(Mat.Negro, new Vector3(0f, 1.62f, 0.073f), new Vector3(1.34f, 0.74f, 0.012f));
                c.Repetir(4, i => c.Caja(Mat.LuzCian, new Vector3(-0.5f + i * 0.09f, 1.36f + (0.08f + i * 0.04f), 0.083f), new Vector3(0.06f, 0.16f + i * 0.08f, 0.006f)));
                c.Anillo(Mat.LuzCian, new Vector3(0.28f, 1.64f, 0.083f), 0.22f, 0.02f, Eje.Z, 18, 4);
                c.Anillo(Mat.LuzCian, new Vector3(0.28f, 1.64f, 0.083f), 0.1f, 0.016f, Eje.Z, 12, 4);
                c.En(marcas, () => c.Esfera(Mat.LuzRoja, new Vector3(0.37f, 1.73f, 0.09f), 0.045f, 8, 4));
                c.Cilindro(Mat.LuzVerde, new Vector3(0.64f, 1.19f, 0.085f), 0.022f, 0.02f, Eje.Z, 8);
                mx = 0.75f;
            }

            if (f.Si("lampara"))
            {
                var b = new Vector3(-mx + 0.14f, alturaMesa, -0.25f);
                c.Cilindro(Mat.MetalOscuro, b + Vector3.up * 0.02f, 0.09f, 0.04f, Eje.Y, 10);
                c.Cable(Mat.MetalOscuro, 0.018f, 6, b, b + new Vector3(-0.03f, 0.4f, 0f), b + new Vector3(0.17f, 0.55f, 0.06f));
                c.Cono(Mat.Rojo, b + new Vector3(0.2f, 0.52f, 0.07f), 0.12f, 0.04f, 0.13f, Eje.Y, 10);
                c.Cupula(Mat.LuzAmbar, b + new Vector3(0.2f, 0.43f, 0.07f), 0.055f, 0.03f, 8, 2);
            }
            if (f.Si("radio"))
            {
                var p = new Vector3(mx + 0.3f, 0.2f, -0.1f);
                c.Caja(Mat.Oliva, p, new Vector3(0.42f, 0.4f, 0.28f), 0.045f);
                c.Cilindro(Mat.Negro, p + new Vector3(-0.08f, 0.04f, 0.145f), 0.09f, 0.02f, Eje.Z, 12);
                c.Repetir(2, i => c.Cilindro(Mat.Laton, p + new Vector3(0.11f, 0.09f - i * 0.13f, 0.15f), 0.035f, 0.035f, Eje.Z, 8));
                c.Barra(Mat.Metal, p + new Vector3(0.15f, 0.2f, 0f), p + new Vector3(0.25f, 1.35f, 0f), 0.014f, 5);
            }
            int sillas = f.Entero("sillas", 0);
            for (int i = 0; i < sillas; i++)
            {
                var p = new Vector3(-0.45f + i * 0.9f, 0f, 0.95f);
                c.Cilindro(Mat.Tela, p + Vector3.up * 0.46f, 0.2f, 0.07f, Eje.Y, 10);
                c.Repetir(3, k => { float a = k * Mathf.PI * 2f / 3f; c.Barra(Mat.MetalOscuro, p + new Vector3(Mathf.Cos(a) * 0.2f, 0f, Mathf.Sin(a) * 0.2f), p + Vector3.up * 0.44f, 0.022f, 6); });
            }
            if (f.Si("papeles"))
            {
                c.Caja(Mat.Madera, new Vector3(-mx - 0.28f, 0.14f, 0.15f), new Vector3(0.36f, 0.28f, 0.42f), 0.025f);
                c.Repetir(4, i => { var p = new Vector3(-mx - 0.4f + i * 0.08f, 0.42f, 0.15f); c.Cilindro(Mat.Blanco, p, 0.033f, 0.45f, Eje.Y, 8); c.Cilindro(Mat.Rojo, p + Vector3.up * 0.18f, 0.037f, 0.04f, Eje.Y, 8); });
            }
        }
    }
}
