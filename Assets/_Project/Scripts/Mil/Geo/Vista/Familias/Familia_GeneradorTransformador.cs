using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Equipos eléctricos. E: tipo (potencia|poste|cabina|grupo|insonorizado|remolque|barras|seccionador|capacitores|reactor)
    [FamiliaMil("generador_transformador", "industrial")]
    public sealed class Familia_GeneradorTransformador : IFamiliaGeo
    {
        ConstructorGeo c;
        string pint, herraje, aislador, base_ = "hormigon";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Aislador de campanas apiladas, desde p hacia arriba (o inclinado con giro).
        void Aislador(Vector3 p, float alto, float r, int campanas, Vector3 giro = default)
        {
            var perfil = new Vector2[campanas * 3 + 2];
            float h = alto / campanas;
            perfil[0] = new Vector2(r * 0.55f, 0f);
            for (int i = 0; i < campanas; i++)
            {
                perfil[i * 3 + 1] = new Vector2(r * 0.5f, i * h + h * 0.15f);
                perfil[i * 3 + 2] = new Vector2(r, i * h + h * 0.4f);
                perfil[i * 3 + 3] = new Vector2(r * 0.45f, i * h + h * 0.85f);
            }
            perfil[perfil.Length - 1] = new Vector2(r * 0.35f, alto);
            c.Revolucion(aislador, p, perfil, giro, 9);
            using (c.Grupo(p, giro)) c.Cilindro(herraje, V(0f, alto + 0.05f, 0f), r * 0.4f, 0.14f, default, 8);
        }

        void Rueda(Vector3 p, float r)
        {
            c.Cilindro("goma", p, r, 0.3f, V(90f, 0f, 0f), 16, 0.07f);
            c.Cilindro(herraje, p, r * 0.45f, 0.34f, V(90f, 0f, 0f), 10);
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            pint = c.Mat("m1", "pintura_verde"); herraje = c.Mat("m2", "acero_oscuro"); aislador = c.Mat("m3", "yeso");
            string tipo = f.S("tipo", "potencia");
            if (tipo == "potencia")
            {
                c.Caja(base_, V(0f, 0.15f, 0f), V(4.4f, 0.3f, 3.4f), 0.06f);
                c.Caja(pint, V(0f, 1.65f, 0f), V(2.6f, 2.7f, 1.6f), 0.12f);
                c.Caja(herraje, V(0f, 3.05f, 0f), V(2.75f, 0.14f, 1.75f), 0.03f);
                foreach (float s in new[] { -1f, 1f })
                {
                    for (int i = 0; i < 8; i++) c.Caja(pint, V(-1.05f + i * 0.3f, 1.6f, s * 1.18f), V(0.08f, 2.1f, 0.55f), 0.02f);
                    foreach (float y in new[] { 0.7f, 2.5f }) c.Tubo(herraje, new[] { V(-1.1f, y, s * 1.05f), V(1.1f, y, s * 1.05f) }, 0.08f, 6);
                    foreach (float x in new[] { -0.9f, 0.9f }) c.Tubo(herraje, new[] { V(x, 2.5f, s * 0.75f), V(x, 2.5f, s * 1.05f) }, 0.08f, 6);
                }
                for (int i = -1; i <= 1; i++) Aislador(V(i * 0.8f, 3.1f, 0.35f), 1.3f, 0.2f, 6, V(16f, 0f, -i * 10f));
                c.Cilindro(pint, V(0f, 3.75f, -0.55f), 0.38f, 2.2f, V(0f, 0f, 90f), 14, 0.08f);
                foreach (float x in new[] { -0.7f, 0.7f }) c.Caja(herraje, V(x, 3.3f, -0.55f), V(0.12f, 0.45f, 0.4f), 0.02f);
                c.Caja(herraje, V(1.4f, 1.4f, 0f), V(0.25f, 1f, 0.8f), 0.04f);
                c.ColisionCaja(V(0f, 1.8f, 0f), V(2.8f, 3.6f, 3f));
            }
            else if (tipo == "poste")
            {
                foreach (float x in new[] { -1f, 1f })
                {
                    c.Tronco("madera_oscura", V(x, 4f, 0f), 0.19f, 0.13f, 8f, default, 10);
                    Aislador(V(x * 1.35f, 7.55f, 0f), 0.35f, 0.11f, 2);
                }
                c.Caja("madera_oscura", V(0f, 7.5f, 0f), V(3.1f, 0.16f, 0.2f), 0.03f);
                Aislador(V(0f, 7.55f, 0f), 0.35f, 0.11f, 2);
                c.Caja(herraje, V(0f, 4.2f, 0f), V(2.4f, 0.16f, 1f), 0.03f);
                foreach (float x in new[] { -0.55f, 0.55f })
                {
                    c.Cilindro(pint, V(x, 4.95f, 0f), 0.48f, 1.35f, default, 14, 0.08f);
                    c.Cilindro(herraje, V(x, 5.65f, 0f), 0.5f, 0.08f, default, 14);
                    Aislador(V(x - 0.18f, 5.68f, 0f), 0.4f, 0.09f, 3); Aislador(V(x + 0.18f, 5.68f, 0f), 0.4f, 0.09f, 3);
                    using (c.Detalle()) c.Tubo(herraje, new[] { V(x - 0.18f, 6.1f, 0f), V(x * 1.5f, 6.8f, 0.15f), V(x * 2.4f, 7.9f, 0f) }, 0.015f, 4);
                }
                foreach (float z in new[] { -0.35f, 0.35f }) c.Tubo(herraje, new[] { V(-1f, 3.3f, z * 0.4f), V(0f, 4.15f, z) }, 0.04f, 5);
                c.Caja(pint, V(1f, 1.5f, 0.28f), V(0.45f, 0.65f, 0.25f), 0.05f);
                c.ColisionCapsula(V(-1f, 4f, 0f), 0.2f, 8f); c.ColisionCapsula(V(1f, 4f, 0f), 0.2f, 8f); c.ColisionCaja(V(0f, 5f, 0f), V(2.2f, 1.6f, 1f));
            }
            else if (tipo == "cabina")
            {
                c.Caja(base_, V(0f, 0.14f, 0f), V(2.8f, 0.28f, 2.2f), 0.05f);
                c.Caja(pint, V(0f, 1f, 0f), V(2.2f, 1.45f, 1.5f), 0.08f);
                c.Extrusion(herraje, V(0f, 0f, 0f), new[] { new Vector2(-1.2f, 1.7f), new Vector2(1.2f, 1.7f), new Vector2(1.2f, 1.78f), new Vector2(0f, 1.96f), new Vector2(-1.2f, 1.78f) }, 1.65f);
                foreach (float x in new[] { -0.54f, 0.54f })
                {
                    c.Caja(pint, V(x, 1f, 0.77f), V(1f, 1.3f, 0.06f), 0.02f);
                    using (c.Detalle())
                    {
                        c.Caja(herraje, V(x * 0.25f, 1f, 0.82f), V(0.06f, 0.24f, 0.06f), 0.015f);
                        for (int i = 0; i < 4; i++) c.Caja(herraje, V(x, 0.5f + i * 0.1f, 0.81f), V(0.6f, 0.035f, 0.04f), 0.008f);
                        c.Extrusion("pintura_amarilla", V(x, 1.35f, 0.82f), new[] { new Vector2(-0.16f, -0.12f), new Vector2(0.16f, -0.12f), new Vector2(0f, 0.17f) }, 0.04f);
                    }
                }
                foreach (float s in new[] { -1f, 1f }) for (int i = 0; i < 6; i++) c.Caja(herraje, V(s * 1.16f, 1f, -0.55f + i * 0.22f), V(0.14f, 1.1f, 0.08f), 0.02f);
                c.ColisionCaja(V(0f, 1f, 0f), V(2.5f, 2f, 1.7f));
            }
            else if (tipo == "grupo")
            {
                foreach (float z in new[] { -0.65f, 0.65f }) c.Caja(herraje, V(0f, 0.15f, z), V(4.2f, 0.3f, 0.18f), 0.03f);
                c.Caja(herraje, V(0f, 0.32f, 0f), V(3.9f, 0.1f, 1.5f), 0.02f);
                c.Caja(pint, V(-1.75f, 1.15f, 0f), V(0.45f, 1.6f, 1.35f), 0.08f);
                c.Cilindro(herraje, V(-2f, 1.2f, 0f), 0.6f, 0.1f, V(0f, 0f, 90f), 18);
                c.Toro(pint, V(-2.06f, 1.2f, 0f), 0.6f, 0.05f, V(0f, 0f, 90f), 18, 5);
                c.Caja(pint, V(-0.55f, 0.9f, 0f), V(1.8f, 1.05f, 0.75f), 0.2f);
                for (int i = 0; i < 5; i++) c.Cilindro(herraje, V(-1.2f + i * 0.33f, 1.55f, 0f), 0.14f, 0.35f, default, 10);
                c.Tubo(herraje, new[] { V(-1.2f, 1.65f, 0.25f), V(0.2f, 1.65f, 0.25f), V(0.3f, 2.1f, 0.1f), V(0.3f, 2.9f, 0.1f) }, 0.11f, 8);
                c.Cilindro(pint, V(1f, 0.95f, 0f), 0.6f, 1.3f, V(0f, 0f, 90f), 18, 0.1f);
                using (c.Detalle()) for (int i = 0; i < 4; i++) c.Toro(herraje, V(0.6f + i * 0.25f, 0.95f, 0f), 0.61f, 0.03f, V(0f, 0f, 90f), 18, 4);
                c.Caja(pint, V(1.85f, 1.1f, 0.45f), V(0.4f, 1.5f, 0.55f), 0.06f);
                c.Caja("luz_ambar", V(2.06f, 1.6f, 0.45f), V(0.04f, 0.12f, 0.3f), 0.008f);
                c.ColisionCaja(V(0f, 1f, 0f), V(4.3f, 2f, 1.6f));
            }
            else if (tipo == "insonorizado")
            {
                c.Caja(herraje, V(0f, 0.2f, 0f), V(4f, 0.4f, 1.7f), 0.05f);
                c.Caja(pint, V(0f, 1.4f, 0f), V(3.8f, 2.05f, 1.6f), 0.22f);
                foreach (float s in new[] { -1f, 1f })
                {
                    for (int i = 0; i < 9; i++) using (c.Detalle()) c.Caja(herraje, V(-1f, 0.75f + i * 0.14f, s * 0.81f), V(1.2f, 0.05f, 0.05f), 0.01f);
                    foreach (float x in new[] { 0.15f, 1.05f }) c.Caja(pint, V(x, 1.35f, s * 0.81f), V(0.82f, 1.65f, 0.05f), 0.015f);
                    using (c.Detalle()) foreach (float x in new[] { 0.45f, 0.75f }) c.Caja(herraje, V(x, 1.35f, s * 0.85f), V(0.05f, 0.25f, 0.05f), 0.012f);
                }
                c.Cilindro(herraje, V(-0.9f, 2.65f, 0f), 0.24f, 1.3f, V(0f, 0f, 90f), 12, 0.05f);
                c.Tubo(herraje, new[] { V(-1.5f, 2.65f, 0f), V(-1.8f, 2.7f, 0f), V(-1.8f, 3.3f, 0f) }, 0.1f, 8);
                c.Tubo(herraje, new[] { V(-0.4f, 2.3f, 0f), V(-0.4f, 2.6f, 0f) }, 0.11f, 8);
                c.Cilindro(herraje, V(1.2f, 2.45f, 0f), 0.55f, 0.12f, default, 16);
                c.ColisionCaja(V(0f, 1.3f, 0f), V(4f, 2.6f, 1.7f));
            }
            else if (tipo == "remolque")
            {
                c.Caja(herraje, V(0f, 0.65f, 0f), V(2.5f, 0.16f, 1.3f), 0.03f);
                foreach (float s in new[] { -1f, 1f })
                {
                    Rueda(V(-0.2f, 0.42f, s * 0.82f), 0.42f);
                    c.Barrido(pint, new[] { new Vector2(-0.19f, -0.03f), new Vector2(0.19f, -0.03f), new Vector2(0.19f, 0.03f), new Vector2(-0.19f, 0.03f) },
                        new[] { V(-0.78f, 0.6f, s * 0.82f), V(-0.55f, 0.92f, s * 0.82f), V(0.15f, 0.92f, s * 0.82f), V(0.38f, 0.6f, s * 0.82f) });
                    c.Caja(herraje, V(-0.2f, 0.9f, s * 0.64f), V(0.15f, 0.08f, 0.2f), 0.01f);
                    c.Tubo(herraje, new[] { V(1.2f, 0.65f, s * 0.55f), V(2.3f, 0.65f, 0f) }, 0.06f, 6);
                }
                c.Toro(herraje, V(2.42f, 0.65f, 0f), 0.12f, 0.035f, default, 12, 5);
                c.Cilindro(herraje, V(1.9f, 0.34f, 0f), 0.05f, 0.68f, default, 8);
                c.Cilindro(herraje, V(1.9f, 0.04f, 0f), 0.16f, 0.08f, default, 10);
                c.Cilindro(herraje, V(-1.15f, 0.31f, 0f), 0.05f, 0.62f, default, 8);
                c.CajaRedonda(pint, V(0f, 1.3f, 0f), V(2.2f, 1.15f, 1.15f), 0.28f);
                c.Tubo(herraje, new[] { V(-0.7f, 1.8f, 0f), V(-0.7f, 2.3f, 0f), V(-1.05f, 2.35f, 0f) }, 0.08f, 8);
                c.Caja(herraje, V(-1.12f, 1.35f, 0f), V(0.06f, 0.7f, 0.8f), 0.02f);
                using (c.Detalle()) for (int i = 0; i < 6; i++) c.Caja(herraje, V(0.2f + i * 0.12f, 1.35f, 0.585f), V(0.05f, 0.65f, 0.04f), 0.008f);
                c.Caja("luz_ambar", V(-0.5f, 1.55f, 0.59f), V(0.22f, 0.12f, 0.03f), 0.008f);
                c.ColisionCaja(V(0f, 1f, 0f), V(2.6f, 2f, 1.9f));
            }
            else if (tipo == "barras")
            {
                foreach (float x in new[] { -3f, 3f })
                {
                    foreach (float z in new[] { -1.6f, 1.6f }) { c.Caja(base_, V(x, 0.2f, z), V(0.7f, 0.4f, 0.7f), 0.06f); c.Tubo(herraje, new[] { V(x, 0.3f, z), V(x, 5f, z) }, 0.12f, 8); }
                    c.Caja(herraje, V(x, 5f, 0f), V(0.24f, 0.24f, 3.8f), 0.03f);
                    using (c.Detalle()) { c.Tubo(herraje, new[] { V(x, 0.5f, -1.6f), V(x, 3f, 1.6f) }, 0.05f, 5); c.Tubo(herraje, new[] { V(x, 3f, 1.6f), V(x, 4.9f, -1.6f) }, 0.05f, 5); }
                    for (int i = -1; i <= 1; i++) Aislador(V(x, 5.12f, i * 1.3f), 0.9f, 0.18f, 5);
                }
                for (int i = -1; i <= 1; i++) c.Tubo(pint, new[] { V(-3.6f, 6.1f, i * 1.3f), V(3.6f, 6.1f, i * 1.3f) }, 0.07f, 8);
                foreach (float x in new[] { -1f, 0f, 1f }) { Aislador(V(x, 0.7f, x * 1.3f), 0.8f, 0.17f, 5); c.Caja(base_, V(x, 0.35f, x * 1.3f), V(0.5f, 0.7f, 0.5f), 0.06f); using (c.Detalle()) c.Tubo(herraje, new[] { V(x, 1.5f, x * 1.3f), V(x + 0.3f, 3.5f, x * 1.3f), V(x, 6.1f, x * 1.3f) }, 0.025f, 4); }
                c.ColisionCaja(V(-3f, 2.6f, 0f), V(0.7f, 5.2f, 3.9f)); c.ColisionCaja(V(3f, 2.6f, 0f), V(0.7f, 5.2f, 3.9f)); c.ColisionCaja(V(0f, 0.8f, 0f), V(2.5f, 1.6f, 3.1f));
            }
            else if (tipo == "seccionador")
            {
                c.Caja(base_, V(0f, 0.15f, 0f), V(3.6f, 0.3f, 1.4f), 0.05f);
                foreach (float x in new[] { -1.4f, 1.4f }) c.Caja(herraje, V(x, 1.35f, 0f), V(0.24f, 2.2f, 0.24f), 0.03f);
                c.Caja(pint, V(0f, 2.55f, 0f), V(3.4f, 0.24f, 0.5f), 0.04f);
                foreach (float x in new[] { -1.3f, 0f, 1.3f }) { c.Cilindro(herraje, V(x, 2.75f, 0f), 0.24f, 0.18f, default, 10); Aislador(V(x, 2.82f, 0f), 1.5f, 0.24f, 8); }
                c.Tubo(aislador, new[] { V(-1.3f, 4.45f, 0f), V(-0.05f, 4.45f, 0f) }, 0.07f, 8);
                c.Tubo(herraje, new[] { V(0f, 4.45f, 0f), V(1.05f, 5.5f, 0f) }, 0.07f, 8);
                c.Toro(herraje, V(1.3f, 4.6f, 0f), 0.16f, 0.03f, V(90f, 0f, 0f), 12, 5);
                c.Caja(pint, V(1.4f, 1.1f, 0.25f), V(0.45f, 0.6f, 0.3f), 0.05f);
                c.Tubo(herraje, new[] { V(1.4f, 1.4f, 0.2f), V(1.3f, 2.5f, 0.2f) }, 0.035f, 5);
                c.ColisionCaja(V(0f, 2.2f, 0f), V(3.6f, 4.4f, 1f));
            }
            else if (tipo == "capacitores")
            {
                foreach (float x in new[] { -1.8f, 1.8f })
                    foreach (float z in new[] { -0.5f, 0.5f }) { c.Caja(base_, V(x, 0.12f, z), V(0.4f, 0.24f, 0.4f), 0.04f); Aislador(V(x, 0.24f, z), 0.5f, 0.14f, 3); c.Caja(herraje, V(x, 2.55f, z), V(0.1f, 3.4f, 0.1f), 0.015f); }
                for (int n = 0; n < 3; n++)
                {
                    float y = 0.9f + n * 1.15f;
                    foreach (float z in new[] { -0.5f, 0.5f }) c.Caja(herraje, V(0f, y, z), V(3.8f, 0.12f, 0.14f), 0.02f);
                    for (int i = 0; i < 7; i++)
                    {
                        float x = -1.44f + i * 0.48f;
                        c.Caja(pint, V(x, y + 0.42f, 0f), V(0.34f, 0.72f, 1.16f), 0.05f);
                        using (c.Detalle()) foreach (float z in new[] { -0.3f, 0.3f }) c.Cilindro(aislador, V(x, y + 0.86f, z), 0.05f, 0.18f, default, 6, 0f);
                    }
                }
                foreach (float z in new[] { -0.3f, 0.3f }) c.Tubo(herraje, new[] { V(-1.6f, 4.15f, z), V(1.6f, 4.15f, z) }, 0.025f, 5);
                c.Tubo(herraje, new[] { V(1.44f, 4.15f, 0.3f), V(2.3f, 4f, 0.3f), V(2.3f, 0.1f, 0.3f) }, 0.035f, 5);
                c.ColisionCaja(V(0f, 2.2f, 0f), V(3.9f, 4.4f, 1.3f));
            }
            else // reactor: bobinas de núcleo de aire sobre aisladores
            {
                c.Cilindro(base_, V(0f, 0.12f, 0f), 1.6f, 0.24f, default, 20);
                for (int i = 0; i < 4; i++) { var d = G.Eje(Vector3.up, i * 90f + 45f) * Vector3.forward; Aislador(d * 1f + V(0f, 0.24f, 0f), 1f, 0.18f, 5); }
                c.Caja(herraje, V(0f, 1.33f, 0f), V(2.3f, 0.14f, 0.2f), 0.02f, V(0f, 45f, 0f));
                c.Caja(herraje, V(0f, 1.33f, 0f), V(2.3f, 0.14f, 0.2f), 0.02f, V(0f, -45f, 0f));
                c.Cilindro(pint, V(0f, 2.3f, 0f), 1.25f, 1.8f, default, 24, 0.1f);
                for (int i = 0; i < 5; i++) using (c.Detalle()) c.Toro(herraje, V(0f, 1.6f + i * 0.35f, 0f), 1.26f, 0.04f, default, 24, 4);
                foreach (float y in new[] { 1.45f, 3.25f }) for (int i = 0; i < 3; i++) c.Caja(herraje, V(0f, y, 0f), V(2.8f, 0.1f, 0.16f), 0.02f, V(0f, i * 60f, 0f));
                Aislador(V(0f, 3.25f, 0f), 0.6f, 0.2f, 3);
                c.Toro(herraje, V(0f, 3.9f, 0f), 0.55f, 0.06f, default, 18, 6);
                c.Caja(herraje, V(0f, 3.9f, 0f), V(1.1f, 0.06f, 0.08f), 0.01f);
                c.ColisionCapsula(V(0f, 2f, 0f), 1.35f, 4f);
            }
        }
    }
}
