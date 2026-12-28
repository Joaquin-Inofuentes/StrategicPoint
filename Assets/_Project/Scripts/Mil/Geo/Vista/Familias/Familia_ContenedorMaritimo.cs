using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Contenedores ISO. E: pila (uno|largo|doble|voladizo|piramide|ele|puente|abierto|refugio|cruz)
    [FamiliaMil("contenedor_maritimo", "puerto")]
    public sealed class Familia_ContenedorMaritimo : IFamiliaGeo
    {
        const float A = 2.44f, H = 2.59f, C20 = 6.06f, C40 = 12.19f;

        // Tabla de canto vivo (12 triángulos) para piezas chicas o repetidas.
        static void Liston(ConstructorGeo c, string mat, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(mat, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string pila = f.S("pila", "uno");
            string m1 = c.Mat("m1", "pintura_azul"), m2 = c.Mat("m2", "oxido"), marco = c.Mat("m3", "acero_oscuro"), barra = c.Mat("m4", "metal_claro");

            // Contenedor con el largo en X, base centrada en pos. puertas: 0 cerradas, 1 abiertas; ventanas: refugio.
            void Cont(Vector3 pos, float largo, float rumbo, string chapa, int puertas = 0, bool refugio = false)
            {
                using (c.Grupo(pos, new Vector3(0f, rumbo, 0f)))
                {
                    float x = largo * 0.5f, z = A * 0.5f;
                    int ondas = largo > 8f ? 30 : 16;
                    void Pared(Vector3 centro, float an, int n, float giro)
                    {
                        using (c.Grupo(centro, new Vector3(0f, giro, 0f)))
                        {
                            if (lod > 0) { Liston(c, chapa, new Vector3(0f, H * 0.5f, 0f), new Vector3(an, H - 0.1f, 0.05f)); return; }
                            var g = new Vector3[2, n * 2 + 1];
                            for (int i = 0; i <= n * 2; i++)
                            {
                                float u = -an * 0.5f + an * i / (n * 2f), r = i % 4 < 2 ? 0.035f : -0.02f;
                                g[0, i] = new Vector3(u, 0.1f, r); g[1, i] = new Vector3(u, H - 0.08f, r);
                            }
                            c.Lamina(chapa, g);
                        }
                    }
                    if (refugio)
                    {
                        // Frente con dos troneras y una puerta: paño partido en franjas.
                        float zf = z - 0.05f;
                        Liston(c, chapa, new Vector3(0f, H * 0.82f, zf), new Vector3(largo - 0.1f, H * 0.3f, 0.07f));
                        Liston(c, chapa, new Vector3(-largo * 0.14f, H * 0.34f, zf), new Vector3(largo * 0.7f, H * 0.66f, 0.07f));
                        Liston(c, chapa, new Vector3(largo * 0.43f, H * 0.34f, zf), new Vector3(largo * 0.12f, H * 0.66f, 0.07f));
                        for (int s = 0; s < 2; s++)
                        {
                            float vx = -largo * 0.3f + s * largo * 0.3f;
                            Liston(c, marco, new Vector3(vx, H * 0.58f, zf + 0.04f), new Vector3(0.95f, 0.35f, 0.06f));
                            Liston(c, chapa, new Vector3(vx, H * 0.72f, zf + 0.3f), new Vector3(1.15f, 0.04f, 0.55f), new Vector3(18f, 0f, 0f));
                        }
                    }
                    else Pared(new Vector3(0f, 0f, z - 0.06f), largo - 0.12f, ondas, 0f);
                    Pared(new Vector3(0f, 0f, -z + 0.06f), largo - 0.12f, ondas, 180f);
                    Pared(new Vector3(-x + 0.06f, 0f, 0f), A - 0.12f, 6, -90f);
                    if (puertas == 0)
                    {
                        Liston(c, chapa, new Vector3(x - 0.08f, H * 0.5f, 0f), new Vector3(0.07f, H - 0.16f, A - 0.14f));
                        using (c.Detalle())
                            for (int i = 0; i < 4; i++)
                            {
                                float pz = -A * 0.33f + A * 0.22f * i;
                                c.Cilindro(barra, new Vector3(x - 0.02f, H * 0.5f, pz), 0.025f, H - 0.14f, default, 6);
                                Liston(c, barra, new Vector3(x, H * 0.42f, pz + (i % 2 == 0 ? 0.09f : -0.09f)), new Vector3(0.04f, 0.05f, 0.24f));
                            }
                    }
                    else
                    {
                        for (int s = -1; s <= 1; s += 2)
                            using (c.Grupo(new Vector3(x - 0.06f, 0f, s * (z - 0.06f)), new Vector3(0f, s * -65f, 0f)))
                            {
                                Liston(c, chapa, new Vector3(0f, H * 0.5f, -s * A * 0.23f), new Vector3(0.07f, H - 0.16f, A * 0.47f));
                                using (c.Detalle())
                                    for (int i = 1; i <= 2; i++) c.Cilindro(barra, new Vector3(0.06f, H * 0.5f, -s * A * 0.15f * i), 0.025f, H - 0.14f, default, 6);
                            }
                        for (int i = 0; i < 3; i++) c.Caja(m2, new Vector3(x - 0.9f - i * 0.15f, 0.55f + i * 0.0f, -0.65f + i * 0.65f), new Vector3(0.75f, 0.8f, 0.6f), 0.04f);
                    }
                    // Piso, techo, vigas y esquineros.
                    Liston(c, marco, new Vector3(0f, 0.08f, 0f), new Vector3(largo - 0.06f, 0.15f, A - 0.06f));
                    Liston(c, chapa, new Vector3(0f, H - 0.06f, 0f), new Vector3(largo - 0.08f, 0.07f, A - 0.08f));
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Liston(c, marco, new Vector3(0f, H - 0.06f, sz * (z - 0.05f)), new Vector3(largo, 0.11f, 0.1f));
                        Liston(c, marco, new Vector3(0f, 0.09f, sz * (z - 0.05f)), new Vector3(largo, 0.17f, 0.1f));
                        for (int sx = -1; sx <= 1; sx += 2)
                        {
                            Liston(c, marco, new Vector3(sx * (x - 0.07f), H * 0.5f, sz * (z - 0.07f)), new Vector3(0.14f, H, 0.14f));
                            using (c.Detalle())
                                for (int k = 0; k < 2; k++) Liston(c, marco, new Vector3(sx * (x - 0.08f), 0.06f + k * (H - 0.12f), sz * (z - 0.08f)), new Vector3(0.18f, 0.12f, 0.18f));
                        }
                    }
                    for (int sx = -1; sx <= 1; sx += 2) Liston(c, marco, new Vector3(sx * (x - 0.06f), H - 0.06f, 0f), new Vector3(0.1f, 0.11f, A));
                }
                // Colisión: hasta tres cajas por elemento.
                if (c.Colisiones.Count < 3)
                    using (c.Grupo(pos, new Vector3(0f, rumbo, 0f))) c.ColisionCaja(new Vector3(0f, H * 0.5f, 0f), new Vector3(largo, H, A));
            }

            if (pila == "uno") Cont(Vector3.zero, C20, 0f, m1);
            else if (pila == "largo") Cont(Vector3.zero, C40, 0f, m1);
            else if (pila == "doble") { Cont(Vector3.zero, C20, 0f, m1); Cont(Vector3.up * H, C20, 0f, m2); }
            else if (pila == "voladizo") { Cont(Vector3.zero, C20, 0f, m1); Cont(new Vector3(2.2f, H, 0f), C20, 0f, m2); }
            else if (pila == "piramide")
            {
                Cont(new Vector3(-C20 * 0.5f - 0.1f, 0f, 0f), C20, 0f, m1);
                Cont(new Vector3(C20 * 0.5f + 0.1f, 0f, 0f), C20, 0f, m2);
                Cont(new Vector3(0f, H, 0f), C20, 0f, m1);
            }
            else if (pila == "ele")
            {
                Cont(Vector3.zero, C40, 0f, m1);
                Cont(new Vector3(-C40 * 0.5f + A * 0.5f, 0f, A * 0.5f + C20 * 0.5f), C20, -90f, m2);
                Cont(new Vector3(-C40 * 0.5f + A * 0.5f, H, 1.4f), C20, -90f, m1);
            }
            else if (pila == "puente")
            {
                Cont(new Vector3(-2.8f, 0f, 0f), C20, 90f, m1);
                Cont(new Vector3(2.8f, 0f, 0f), C20, 90f, m1);
                Cont(new Vector3(0f, H, 0f), C40 * 0.66f, 0f, m2);
            }
            else if (pila == "abierto") Cont(Vector3.zero, C20, 0f, m1, 1);
            else if (pila == "refugio")
            {
                Cont(Vector3.zero, C20, 0f, m1, 0, true);
                string lona = c.Mat("m2", "lona");
                for (int i = 0; i < 9; i++)
                    for (int k = 0; k < 2; k++)
                        c.Bolsa(lona, new Vector3(-2.7f + i * 0.66f + k * 0.2f, H + 0.11f + k * 0.2f, 0.7f - k * 0.05f), new Vector3(0.68f, 0.22f, 0.4f));
                c.Cilindro(marco, new Vector3(-2f, H + 0.55f, -0.6f), 0.11f, 1.1f, default, 10);
            }
            else   // cruz: tres niveles trabados a 90°
            {
                Cont(Vector3.zero, C20, 0f, m1);
                Cont(new Vector3(0.8f, H, 0f), C20, 90f, m2);
                Cont(new Vector3(-0.4f, H * 2f, 0f), C20, 20f, m1);
            }
        }
    }
}
