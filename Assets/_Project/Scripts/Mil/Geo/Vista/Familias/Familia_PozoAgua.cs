using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Pozos y abrevaderos. E: tipo (techo|arco|abrevadero|tronco|australiano|ciguenal|tapa|fuente|torno|bebedero|aljibe)
    [FamiliaMil("pozo_agua", "rural")]
    public sealed class Familia_PozoAgua : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "techo");
            const string pie = "piedra", agua = "agua";
            // Cada tipo usa como máximo 4 materiales: los que sobran se funden entre sí.
            string mad = "madera", madO = "madera_oscura", ac = "acero_oscuro", ox = "oxido";
            if (tipo == "techo") { mad = madO; ac = ox; }
            if (tipo == "tronco") madO = mad;
            if (tipo == "ciguenal") { mad = madO; ac = madO; }
            if (tipo == "torno") mad = madO;
            if (tipo == "aljibe") ox = ac;

            // Brocal hueco con agua adentro.
            void Brocal(string mat, float r, float h, int lados = 14, bool borde = true)
            {
                c.Revolucion(mat, Vector3.zero, new[] { new Vector2(r, 0f), new Vector2(r, h), new Vector2(r - 0.2f, h), new Vector2(r - 0.2f, 0.05f) }, default, lados);
                c.Cilindro(agua, new Vector3(0f, h * 0.55f, 0f), r - 0.17f, 0.06f, default, lados);
                if (borde) using (c.Detalle()) c.Toro(mat, new Vector3(0f, h, 0f), r - 0.1f, 0.09f, default, lados, 5);
            }
            void Balde(Vector3 p, string mat)
            {
                c.Revolucion(mat, p, new[] { new Vector2(0.001f, 0f), new Vector2(0.11f, 0f), new Vector2(0.14f, 0.25f), new Vector2(0.11f, 0.25f), new Vector2(0.09f, 0.04f), new Vector2(0.001f, 0.04f) }, default, 10);
                using (c.Detalle()) c.Toro(ac, p + Vector3.up * 0.25f, 0.13f, 0.01f, new Vector3(90f, 0f, 0f), 10, 3, 180f);
            }
            void Bloque(string mat, float x, float y, float z, float w, float h, float d, float b = 0.02f) => c.Caja(mat, new Vector3(x, y, z), new Vector3(w, h, d), b);
            // Batea hueca: fondo, cuatro paredes y agua.
            void Batea(string mat, Vector3 o, float w, float h, float d, float g)
            {
                Bloque(mat, o.x, o.y + g * 0.5f, o.z, w, g, d);
                foreach (int s in new[] { -1, 1 })
                {
                    Bloque(mat, o.x, o.y + h * 0.5f, o.z + s * (d - g) * 0.5f, w, h, g);
                    Bloque(mat, o.x + s * (w - g) * 0.5f, o.y + h * 0.5f, o.z, g, h, d - g);
                }
                Bloque(agua, o.x, o.y + h * 0.75f, o.z, w - g * 1.6f, 0.03f, d - g * 1.6f, 0.004f);
            }

            switch (tipo)
            {
                case "techo":
                    Brocal(pie, 0.9f, 0.85f);
                    foreach (int s in new[] { -1, 1 })
                    {
                        Bloque(madO, s * 0.82f, 1.4f, 0f, 0.13f, 1.8f, 0.13f);
                        c.Caja(ox, new Vector3(0f, 2.5f, s * 0.4f), new Vector3(2.1f, 0.07f, 0.95f), 0.012f, new Vector3(s * 32f, 0f, 0f));
                    }
                    Bloque(madO, 0f, 2.28f, 0f, 1.95f, 0.1f, 0.12f);
                    c.Cilindro(mad, new Vector3(0f, 1.75f, 0f), 0.1f, 1.62f, new Vector3(0f, 0f, 90f), 8);
                    using (c.Detalle()) c.Tubo(ac, new[] { new Vector3(0f, 1.7f, 0.1f), new Vector3(0f, 1.25f, 0.1f) }, 0.012f, 4);
                    Balde(new Vector3(0f, 1.02f, 0.1f), madO);
                    c.ColisionCapsula(new Vector3(0f, 0.6f, 0f), 0.9f, 1.8f);
                    break;
                case "arco":
                    Brocal(pie, 1f, 0.75f);
                    c.Tubo(ac, new[] { new Vector3(-0.9f, 0.7f, 0f), new Vector3(-0.85f, 1.7f, 0f), new Vector3(-0.5f, 2.2f, 0f), new Vector3(0f, 2.38f, 0f), new Vector3(0.5f, 2.2f, 0f), new Vector3(0.85f, 1.7f, 0f), new Vector3(0.9f, 0.7f, 0f) }, 0.045f, 8);
                    c.Toro(ox, new Vector3(0f, 2.17f, 0f), 0.15f, 0.035f, new Vector3(90f, 0f, 0f), 12, 5);
                    using (c.Detalle()) { c.Tubo(ac, new[] { new Vector3(0f, 2.36f, 0f), new Vector3(0f, 2.17f, 0f) }, 0.02f, 4); c.Tubo(ac, new[] { new Vector3(0.15f, 2.17f, 0f), new Vector3(0.15f, 1.15f, 0f) }, 0.012f, 4); }
                    Balde(new Vector3(0.15f, 0.9f, 0f), ox);
                    c.ColisionCapsula(new Vector3(0f, 0.5f, 0f), 1f, 1.6f);
                    break;
                case "abrevadero":
                    Batea(mad, new Vector3(0f, 0.35f, 0f), 2.6f, 0.45f, 0.75f, 0.09f);
                    foreach (int s in new[] { -1, 1 })
                        foreach (int t in new[] { -1, 1 }) c.Caja(madO, new Vector3(s * 1f, 0.22f, t * 0.27f), new Vector3(0.12f, 0.48f, 0.12f), 0.015f, new Vector3(-t * 9f, 0f, 0f));
                    using (c.Detalle()) foreach (float x in new[] { -0.8f, 0.8f }) Bloque(ac, x, 0.57f, 0f, 0.06f, 0.47f, 0.78f, 0.008f);
                    break;
                case "tronco":
                    {
                        // Medio tronco ahuecado.
                        var arco = new Vector2[18];
                        for (int i = 0; i <= 8; i++)
                        {
                            float g = (180f + i * 22.5f) * Mathf.Deg2Rad;
                            arco[i] = new Vector2(Mathf.Cos(g) * 0.45f, Mathf.Sin(g) * 0.45f);
                            arco[17 - i] = new Vector2(Mathf.Cos(g) * 0.32f, Mathf.Sin(g) * 0.3f);
                        }
                        using (c.Grupo(new Vector3(0f, 0.68f, 0f), new Vector3(0f, 90f, 0f)))
                        {
                            c.Extrusion("corteza", Vector3.zero, arco, 2.4f, default, 0.02f);
                            foreach (int s in new[] { -1, 1 }) c.Extrusion(mad, new Vector3(0f, 0f, s * 1.18f), new[] { new Vector2(-0.4f, 0f), new Vector2(-0.3f, -0.28f), new Vector2(0f, -0.42f), new Vector2(0.3f, -0.28f), new Vector2(0.4f, 0f) }, 0.12f, default, 0.02f);
                            Bloque(agua, 0f, -0.1f, 0f, 0.62f, 0.03f, 2.3f, 0.004f);
                        }
                        c.Tubo(ox, new[] { new Vector3(-1.35f, 0f, 0f), new Vector3(-1.35f, 0.95f, 0f), new Vector3(-1.22f, 1.04f, 0f), new Vector3(-1f, 0.95f, 0f) }, 0.04f, 8);
                        foreach (float x in new[] { -0.8f, 0.8f }) c.Cilindro(madO, new Vector3(x, 0.14f, 0f), 0.14f, 0.95f, new Vector3(90f, 0f, 0f), 9);
                    }
                    break;
                case "australiano":
                    Brocal("acero", 1.8f, 0.8f, 20, false);
                    using (c.Detalle()) foreach (float y in new[] { 0.2f, 0.45f, 0.78f }) c.Toro(ox, new Vector3(0f, y, 0f), 1.81f, 0.03f, default, 20, 4);
                    c.Tubo(ox, new[] { new Vector3(2.1f, 0f, 0f), new Vector3(2.1f, 1.15f, 0f), new Vector3(1.9f, 1.3f, 0f), new Vector3(1.45f, 1.15f, 0f) }, 0.06f, 8);
                    c.ColisionCapsula(new Vector3(0f, 0.4f, 0f), 1.8f, 0.8f);
                    break;
                case "ciguenal":
                    Brocal(pie, 0.75f, 0.6f, 12);
                    c.Tronco(madO, new Vector3(-1.9f, 1.3f, 0f), 0.16f, 0.12f, 2.6f, default, 8);
                    foreach (int s in new[] { -1, 1 }) Bloque(madO, -1.9f, 2.7f, s * 0.12f, 0.14f, 0.4f, 0.07f);
                    c.Tubo(mad, new[] { new Vector3(-3.3f, 1.7f, 0f), new Vector3(0f, 3.9f, 0f) }, 0.09f, 8, 0.05f);
                    c.Roca(pie, new Vector3(-3.3f, 1.65f, 0f), new Vector3(0.3f, 0.26f, 0.26f), 3, 0.2f, default, 1f, 1);
                    c.Tubo(mad, new[] { new Vector3(0f, 3.9f, 0f), new Vector3(0f, 1.05f, 0f) }, 0.025f, 5);
                    Balde(new Vector3(0f, 0.8f, 0f), madO);
                    c.ColisionCapsula(new Vector3(0f, 0.4f, 0f), 0.75f, 0.8f);
                    c.ColisionCapsula(new Vector3(-1.9f, 1.4f, 0f), 0.16f, 2.8f);
                    break;
                case "tapa":
                    Bloque(pie, 0f, 0.3f, 0f, 1.5f, 0.6f, 1.5f, 0.07f);
                    for (int i = 0; i < 5; i++) Bloque(mad, -0.6f + i * 0.3f, 0.65f, 0f, 0.28f, 0.1f, 1.55f);
                    using (c.Detalle()) foreach (float z in new[] { -0.45f, 0.45f }) Bloque(ac, 0f, 0.71f, z, 1.5f, 0.025f, 0.09f, 0.005f);
                    c.Revolucion(ac, new Vector3(-0.3f, 0.7f, 0f), new[] { new Vector2(0.14f, 0f), new Vector2(0.08f, 0.1f), new Vector2(0.08f, 0.6f), new Vector2(0.12f, 0.65f), new Vector2(0.12f, 0.88f), new Vector2(0f, 0.98f) }, default, 10);
                    c.Tubo(ac, new[] { new Vector3(-0.25f, 1.45f, 0f), new Vector3(0.2f, 1.45f, 0f), new Vector3(0.3f, 1.3f, 0f) }, 0.045f, 8);
                    c.Tubo(ox, new[] { new Vector3(-0.35f, 1.58f, 0f), new Vector3(-0.65f, 1.85f, 0f), new Vector3(-1.05f, 1.55f, 0f) }, 0.035f, 7);
                    Balde(new Vector3(0.3f, 0.7f, 0f), ox);
                    break;
                case "fuente":
                    Bloque(pie, 0f, 0.95f, -0.5f, 2.2f, 1.9f, 0.3f, 0.05f);
                    c.Extrusion(pie, new Vector3(0f, 1.86f, -0.5f), new[] { new Vector2(-1.1f, 0f), new Vector2(1.1f, 0f), new Vector2(0.7f, 0.3f), new Vector2(0.3f, 0.48f), new Vector2(-0.3f, 0.48f), new Vector2(-0.7f, 0.3f) }, 0.3f, default, 0.02f);
                    Batea("piedra_oscura", new Vector3(0f, 0f, 0.05f), 2.2f, 0.6f, 0.85f, 0.14f);
                    c.Tubo(ox, new[] { new Vector3(0f, 1.3f, -0.36f), new Vector3(0f, 1.3f, -0.08f), new Vector3(0f, 1.18f, 0f) }, 0.045f, 8);
                    using (c.Detalle())
                    {
                        c.Toro(ox, new Vector3(0f, 1.3f, -0.34f), 0.13f, 0.03f, new Vector3(90f, 0f, 0f), 12, 5);
                        c.Tubo(agua, new[] { new Vector3(0f, 1.18f, 0f), new Vector3(0f, 0.85f, 0.04f), new Vector3(0f, 0.45f, 0.05f) }, 0.022f, 5);
                    }
                    break;
                case "torno":
                    Bloque("ladrillo", 0f, 0.4f, 0.6f, 1.45f, 0.8f, 0.25f);
                    Bloque("ladrillo", 0f, 0.4f, -0.6f, 1.45f, 0.8f, 0.25f);
                    foreach (int s in new[] { -1, 1 })
                    {
                        Bloque("ladrillo", s * 0.6f, 0.4f, 0f, 0.25f, 0.8f, 0.95f);
                        Bloque(madO, s * 0.6f, 1.45f, 0f, 0.12f, 1.35f, 0.12f);
                    }
                    Bloque(agua, 0f, 0.4f, 0f, 1f, 0.05f, 1f, 0.004f);
                    c.Caja(madO, new Vector3(0f, 2.2f, 0f), new Vector3(1.8f, 0.08f, 1.7f), 0.015f, new Vector3(12f, 0f, 0f));
                    c.Cilindro(mad, new Vector3(0f, 1.35f, 0f), 0.13f, 1.2f, new Vector3(0f, 0f, 90f), 9);
                    c.Tubo(ac, new[] { new Vector3(0.55f, 1.35f, 0f), new Vector3(0.88f, 1.35f, 0f), new Vector3(0.88f, 1.05f, 0f), new Vector3(1.08f, 1.05f, 0f) }, 0.03f, 6);
                    break;
                case "bebedero":
                    Brocal(ox, 0.75f, 0.55f, 14);
                    c.Cilindro("acero", new Vector3(-1.2f, 0.6f, 0f), 0.36f, 1.2f, default, 12);
                    using (c.Detalle()) foreach (float y in new[] { 0.3f, 0.9f }) c.Toro(ac, new Vector3(-1.2f, y, 0f), 0.37f, 0.025f, default, 12, 4);
                    c.Tubo(ac, new[] { new Vector3(-1.2f, 1.15f, 0f), new Vector3(-1.2f, 1.35f, 0f), new Vector3(-0.55f, 1.3f, 0f), new Vector3(-0.45f, 0.9f, 0f) }, 0.035f, 7);
                    c.ColisionCapsula(new Vector3(0f, 0.3f, 0f), 0.75f, 0.6f);
                    c.ColisionCapsula(new Vector3(-1.2f, 0.6f, 0f), 0.36f, 1.2f);
                    break;
                case "aljibe":
                    c.Cilindro(pie, new Vector3(0f, 0.12f, 0f), 1.5f, 0.24f, default, 8);
                    c.Cilindro(pie, new Vector3(0f, 0.34f, 0f), 1.15f, 0.22f, default, 8);
                    c.Revolucion("yeso", new Vector3(0f, 0.43f, 0f), new[] { new Vector2(0.75f, 0f), new Vector2(0.68f, 0.12f), new Vector2(0.68f, 0.75f), new Vector2(0.8f, 0.85f), new Vector2(0.8f, 0.95f), new Vector2(0.52f, 0.95f), new Vector2(0.52f, 0.1f) }, default, 14);
                    Bloque(agua, 0f, 0.9f, 0f, 0.74f, 0.05f, 0.74f, 0.004f);
                    foreach (int s in new[] { -1, 1 })
                    {
                        c.Tubo(ac, new[] { new Vector3(s * 0.7f, 1.35f, 0f), new Vector3(s * 0.7f, 2.45f, 0f), new Vector3(s * 0.45f, 2.85f, 0f), new Vector3(0f, 3f, 0f) }, 0.04f, 7);
                        using (c.Detalle()) c.Toro(ac, new Vector3(s * 0.5f, 2.45f, 0f), 0.19f, 0.02f, new Vector3(90f, 0f, 0f), 12, 4);
                    }
                    c.Esfera(ac, new Vector3(0f, 3.08f, 0f), Vector3.one * 0.1f, default, 8);
                    c.Toro(ox, new Vector3(0f, 2.78f, 0f), 0.14f, 0.03f, new Vector3(90f, 0f, 0f), 12, 5);
                    using (c.Detalle()) c.Tubo(ac, new[] { new Vector3(0f, 3f, 0f), new Vector3(0f, 2.78f, 0f) }, 0.02f, 4);
                    c.ColisionCapsula(new Vector3(0f, 0.75f, 0f), 0.9f, 1.8f);
                    break;
            }
        }
    }
}
