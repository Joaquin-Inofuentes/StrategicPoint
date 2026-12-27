using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Escaleras truncadas y entrepisos. E: tipo (recta|ele|caracol|entrepiso|losas|emergencia|doble|muro|pasarela|zanca)
    [FamiliaMil("escalera_rota", "ruinas")]
    public sealed class Familia_EscaleraRota : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recta");
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            var r = c.Azar(8);

            // Hierros retorcidos que asoman de una rotura, en dirección dir.
            void Hierros(Vector3 p, float ancho, Vector3 dir, int n)
            {
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                    {
                        var q = p + new Vector3((i / (float)(n - 1) - 0.5f) * ancho, 0f, 0f);
                        c.Tubo("oxido", new[] { q - dir * 0.15f, q + dir * 0.22f, q + dir * r.Azar(0.35f, 0.6f) + new Vector3(r.Azar(-0.12f, 0.12f), r.Azar(-0.3f, 0.12f), 0f) }, 0.018f, 5);
                    }
            }
            void Cascotes(float rx, float rz, Vector3 o, int n)
            {
                using (c.Detalle())
                    for (int i = 0; i < n; i++)
                    {
                        float t = r.Azar(0.12f, 0.3f);
                        c.Roca("hormigon_oscuro", o + new Vector3(r.Azar(-rx, rx), t * 0.3f, r.Azar(-rz, rz)), new Vector3(t * 1.4f, t * 0.65f, t), i, 0.35f, new Vector3(0f, r.Azar(0f, 180f), 0f), 0.5f, 1);
                    }
            }
            void Losa(Vector3 p, Vector3 tam, Vector3 giro = default) => c.Caja("hormigon", p, tam, 0.04f, giro);
            void Columna(float x, float z, float alto) => c.Caja("hormigon_oscuro", new Vector3(x, alto * 0.5f, z), new Vector3(0.3f, alto, 0.3f), 0.04f);

            if (tipo == "recta")
            {
                c.Escalera("hormigon", new Vector3(0f, 0f, 0f), W, H, D, Mathf.RoundToInt(H / 0.2f));
                Hierros(new Vector3(0f, H - 0.12f, D * 0.5f), W * 0.8f, Vector3.forward, 6);
                for (int i = 0; i < 4; i++) c.Tubo("acero_oscuro", new[] { new Vector3(-W * 0.47f, H * (i + 0.5f) / 4.5f, -D * 0.5f + D * (i + 0.5f) / 4.5f), new Vector3(-W * 0.47f, H * (i + 0.5f) / 4.5f + 0.95f, -D * 0.5f + D * (i + 0.5f) / 4.5f) }, 0.025f, 6);
                c.Tubo("acero_oscuro", new[] { new Vector3(-W * 0.47f, 1.0f, -D * 0.45f), new Vector3(-W * 0.47f, H * 0.78f + 0.9f, D * 0.28f), new Vector3(-W * 0.75f, H * 0.8f + 0.5f, D * 0.45f) }, 0.035f, 7);
                Cascotes(W * 0.6f, 0.6f, new Vector3(0f, 0f, D * 0.6f), 7);
            }
            else if (tipo == "ele")
            {
                float h1 = H * 0.5f;
                c.Escalera("hormigon", new Vector3(-W * 0.3f, 0f, -D * 0.2f), W * 0.4f, h1, D * 0.6f, 8);
                Losa(new Vector3(-W * 0.3f, h1 - 0.1f, D * 0.3f), new Vector3(W * 0.4f, 0.2f, D * 0.4f));
                Columna(-W * 0.45f, D * 0.45f, h1 - 0.1f); Columna(-W * 0.15f, D * 0.45f, h1 - 0.1f);
                using (c.Grupo(new Vector3(W * 0.14f, h1 - 0.2f, D * 0.3f), new Vector3(0f, 90f, 0f)))
                    c.Escalera("hormigon", Vector3.zero, D * 0.4f, H * 0.5f + 0.2f, W * 0.48f, 8);
                Hierros(new Vector3(W * 0.37f, H - 0.1f, D * 0.3f), 0.1f, Vector3.right, 3);
                Cascotes(W * 0.2f, D * 0.3f, new Vector3(W * 0.25f, 0f, -D * 0.1f), 6);
            }
            else if (tipo == "caracol")
            {
                int n = Mathf.RoundToInt(H / 0.22f);
                float R = W * 0.5f;
                c.Cilindro("oxido", new Vector3(0f, (H + 0.9f) * 0.5f, 0f), 0.11f, H + 0.9f, default, 12);
                var baranda = new Vector3[n];
                for (int i = 0; i < n; i++)
                {
                    float g = i * 24f;
                    var d = G.Eje(Vector3.up, g) * Vector3.forward;
                    float y = (i + 1) * H / n;
                    bool roto = i == n / 2 + 1;
                    if (!roto) c.Caja("acero_oscuro", d * (R * 0.52f) + Vector3.up * y, new Vector3(R * 0.4f, 0.06f, R * 0.95f), 0.012f, new Vector3(0f, g, 0f));
                    if (!roto) using (c.Detalle()) c.Tubo("oxido", new[] { d * R * 0.96f + Vector3.up * y, d * R * 0.96f + Vector3.up * (y + 0.85f) }, 0.018f, 5);
                    baranda[i] = d * R * 0.96f + Vector3.up * (y + 0.85f);
                }
                c.Tubo("oxido", baranda, 0.03f, 6);
                c.Cilindro("hormigon", new Vector3(0f, 0.06f, 0f), R * 0.6f, 0.12f, default, 16);
                Cascotes(R, R, Vector3.zero, 4);
            }
            else if (tipo == "entrepiso")
            {
                for (int i = 0; i < 6; i++) Columna((i % 3 - 1) * W * 0.45f, (i / 3 - 0.5f) * D * 0.85f, i == 5 ? H * 0.55f : H);
                var contorno = new[] { new Vector2(-W * 0.5f, -D * 0.5f), new Vector2(W * 0.5f, -D * 0.5f), new Vector2(W * 0.48f, -D * 0.1f), new Vector2(W * 0.2f, 0f), new Vector2(W * 0.28f, D * 0.22f), new Vector2(W * 0.05f, D * 0.5f), new Vector2(-W * 0.5f, D * 0.5f) };
                c.Extrusion("hormigon", new Vector3(0f, H, 0f), contorno, 0.22f, new Vector3(90f, 0f, 0f), 0.03f);
                c.Escalera("hormigon", new Vector3(W * 0.3f, 0f, D * 0.75f), W * 0.22f, H * 0.66f, D * 0.5f, 10, new Vector3(0f, 180f, 0f));
                Hierros(new Vector3(W * 0.3f, H * 0.66f - 0.1f, 0f), W * 0.18f, Vector3.back, 4);
                Hierros(new Vector3(0f, H, D * 0.1f), W * 0.3f, Vector3.forward, 5);
                using (c.Detalle()) for (int i = 0; i < 4; i++) c.Tubo("oxido", new[] { new Vector3(-W * 0.48f + i * W * 0.2f, H, -D * 0.47f), new Vector3(-W * 0.48f + i * W * 0.2f, H + 0.9f, -D * 0.47f) }, 0.03f, 6);
                c.Tubo("oxido", new[] { new Vector3(-W * 0.48f, H + 0.9f, -D * 0.47f), new Vector3(W * 0.12f, H + 0.9f, -D * 0.47f) }, 0.035f, 6);
                Cascotes(W * 0.25f, D * 0.4f, new Vector3(W * 0.25f, 0f, D * 0.2f), 8);
                for (int i = 0; i < 3; i++) c.ColisionCaja(new Vector3((i - 1) * W * 0.45f, H * 0.5f, -D * 0.425f), new Vector3(0.3f, H, 0.3f));
            }
            else if (tipo == "losas")
            {
                Columna(-W * 0.45f, -D * 0.35f, H); Columna(-W * 0.45f, D * 0.35f, H);
                float[] niveles = { H * 0.5f, H * 0.95f };
                for (int k = 0; k < 2; k++)
                {
                    float largo = k == 0 ? W * 0.55f : W * 0.3f;
                    Losa(new Vector3(-W * 0.48f + largo * 0.5f, niveles[k], 0f), new Vector3(largo, 0.22f, D));
                    Hierros(new Vector3(-W * 0.48f + largo, niveles[k], 0f), 0.05f, Vector3.right, 2);
                }
                // tramo de escalera que sube hasta la primera losa
                float x0 = W * 0.07f, dx = W * 0.43f, dy = niveles[0];
                c.Escalera("hormigon", new Vector3(x0 + dx, 0f, D * 0.35f), D * 0.7f, dy + 0.11f, dx, 12, new Vector3(0f, -90f, 0f));
                Cascotes(W * 0.3f, D * 0.5f, new Vector3(0f, 0f, 0f), 9);
                c.ColisionCaja(new Vector3(-W * 0.45f, H * 0.5f, 0f), new Vector3(0.3f, H, D));
                c.ColisionCaja(new Vector3(x0 + dx * 0.5f, dy * 0.3f, 0f), new Vector3(dx, dy * 0.6f, D * 0.9f));
            }
            else if (tipo == "emergencia")
            {
                float h = H / 3f;
                for (int i = 0; i < 4; i++) c.Caja("acero_oscuro", new Vector3((i % 2 - 0.5f) * W, H * 0.5f, (i / 2 - 0.5f) * D * 0.4f), new Vector3(0.1f, i == 1 ? H * 0.7f : H, 0.1f), 0.015f, default);
                for (int k = 1; k <= 3; k++)
                {
                    float y = k * h;
                    c.Caja("oxido", new Vector3(k == 3 ? -W * 0.25f : 0f, y, 0f), new Vector3(k == 3 ? W * 0.55f : W * 1.05f, 0.07f, D * 0.45f), 0.012f);
                    c.Tubo("acero_oscuro", new[] { new Vector3(-W * 0.5f, y + 0.9f, D * 0.22f), new Vector3(k == 3 ? 0f : W * 0.5f, y + 0.9f, D * 0.22f) }, 0.025f, 6);
                    using (c.Detalle()) for (int j = 0; j < 4; j++) c.Tubo("acero_oscuro", new[] { new Vector3(-W * 0.5f + j * W * (k == 3 ? 0.16f : 0.33f), y, D * 0.22f), new Vector3(-W * 0.5f + j * W * (k == 3 ? 0.16f : 0.33f), y + 0.9f, D * 0.22f) }, 0.016f, 5);
                }
                for (int k = 0; k < 2; k++)
                {
                    float s = k == 0 ? 1f : -1f;
                    var a = new Vector3(-s * W * 0.42f, k * h + 0.04f, D * 0.36f); var b = new Vector3(s * W * 0.4f, (k + 1) * h, D * 0.36f);
                    for (int z = -1; z <= 1; z += 2) c.Tubo("acero_oscuro", new[] { a + new Vector3(0f, 0f, z * D * 0.13f), b + new Vector3(0f, 0f, z * D * 0.13f) }, 0.04f, 6);
                    for (int i = 0; i <= 9; i++) c.Caja("oxido", Vector3.Lerp(a, b, i / 9f), new Vector3(0.24f, 0.035f, D * 0.28f), 0.008f);
                }
            }
            else if (tipo == "doble")
            {
                c.Escalera("hormigon", new Vector3(-W * 0.3f, 0f, 0f), W * 0.36f, H, D, 12);
                c.Escalera("hormigon", new Vector3(W * 0.3f, 0f, D * 0.74f), W * 0.36f, H * 0.6f, D * 0.6f, 7, new Vector3(0f, 180f, 0f));
                c.Caja("ladrillo", new Vector3(0f, H * 0.35f, 0f), new Vector3(W * 0.14f, H * 0.7f, D * 0.8f), 0.04f);
                c.Caja("ladrillo", new Vector3(0f, H * 0.82f, D * 0.2f), new Vector3(W * 0.14f, H * 0.28f, D * 0.3f), 0.04f);
                Hierros(new Vector3(-W * 0.3f, H - 0.12f, D * 0.5f), W * 0.28f, Vector3.forward, 5);
                Hierros(new Vector3(W * 0.3f, H * 0.6f - 0.12f, D * 0.14f - D * 0.3f), W * 0.28f, Vector3.back, 5);
                Cascotes(W * 0.4f, 0.5f, new Vector3(0f, 0f, D * 0.55f), 7);
            }
            else if (tipo == "muro")
            {
                var muro = new[] { new Vector2(-W * 0.5f, 0f), new Vector2(W * 0.5f, 0f), new Vector2(W * 0.5f, H * 0.45f), new Vector2(W * 0.3f, H * 0.52f), new Vector2(W * 0.22f, H * 0.8f), new Vector2(0f, H * 0.7f), new Vector2(-W * 0.14f, H), new Vector2(-W * 0.5f, H * 0.93f) };
                c.Extrusion("ladrillo", new Vector3(0f, 0f, -D * 0.4f), muro, 0.35f, default, 0.04f);
                // peldaños en voladizo, faltan algunos
                int n = 11;
                for (int i = 0; i < n; i++)
                {
                    if (i == 6 || i == 8) continue;
                    var p = new Vector3(-W * 0.42f + i * W * 0.075f, 0.12f + i * H * 0.055f, -D * 0.4f + D * 0.4f);
                    Losa(p, new Vector3(W * 0.085f, 0.13f, D * 0.72f));
                }
                Losa(new Vector3(-W * 0.3f, H * 0.78f, -D * 0.15f), new Vector3(W * 0.4f, 0.2f, D * 0.55f));
                Hierros(new Vector3(-W * 0.1f, H * 0.78f, -D * 0.1f), 0.05f, Vector3.right, 3);
                Cascotes(W * 0.3f, D * 0.3f, new Vector3(W * 0.2f, 0f, D * 0.1f), 7);
                c.ColisionCaja(new Vector3(0f, H * 0.4f, -D * 0.4f), new Vector3(W, H * 0.8f, 0.35f));
            }
            else if (tipo == "pasarela")
            {
                for (int i = 0; i < 2; i++)
                    for (int s = -1; s <= 1; s += 2) c.Tubo("acero_oscuro", new[] { new Vector3(-W * 0.45f + i * W * 0.35f, 0f, s * D * 0.5f), new Vector3(-W * 0.45f + i * W * 0.35f, H, s * D * 0.42f) }, 0.08f, 8);
                void Tramo(float largo)
                {
                    c.Caja("oxido", new Vector3(largo * 0.5f, 0f, 0f), new Vector3(largo, 0.09f, D), 0.015f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo("oxido", new[] { new Vector3(0f, 1f, s * D * 0.46f), new Vector3(largo, 1f, s * D * 0.46f) }, 0.03f, 6);
                        using (c.Detalle()) for (int j = 0; j <= 4; j++) c.Tubo("acero_oscuro", new[] { new Vector3(j * largo / 4f, 0f, s * D * 0.46f), new Vector3(j * largo / 4f, 1f, s * D * 0.46f) }, 0.022f, 5);
                    }
                }
                using (c.Grupo(new Vector3(-W * 0.5f, H, 0f))) Tramo(W * 0.52f);
                float dx = W * 0.46f, dy = H - 0.1f;
                var alto0 = new Vector3(W * 0.02f, H, 0f); var bajo = alto0 + new Vector3(dx, -dy, 0f);
                for (int i = 1; i <= 12; i++) c.Caja("oxido", Vector3.Lerp(alto0, bajo, i / 12.5f), new Vector3(dx / 13f, 0.07f, D * 0.92f), 0.012f);
                for (int s = -1; s <= 1; s += 2)
                {
                    var z = new Vector3(0f, 0f, s * D * 0.48f);
                    c.Tubo("acero_oscuro", new[] { alto0 + z, bajo + z }, 0.07f, 6);
                    c.Tubo("oxido", new[] { alto0 + z + Vector3.up, bajo + z + Vector3.up }, 0.03f, 6);
                    using (c.Detalle())
                        for (int j = 0; j <= 4; j++) { var q = Vector3.Lerp(alto0, bajo, j / 4f) + z; c.Tubo("acero_oscuro", new[] { q, q + Vector3.up }, 0.022f, 5); }
                }
                Cascotes(W * 0.2f, D * 0.5f, new Vector3(-W * 0.3f, 0f, D * 0.5f), 7);
                c.ColisionCaja(new Vector3(-W * 0.28f, H * 0.5f, 0f), new Vector3(W * 0.4f, H, D));
            }
            else   // zanca: escalera metálica que termina colgando, con descanso y escalera de mano
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * W * 0.45f;
                    c.Tubo("acero_oscuro", new[] { new Vector3(x, 0f, -D * 0.5f), new Vector3(x, H * 0.6f, D * 0.05f), new Vector3(x * 1.1f, H * 0.66f, D * 0.25f), new Vector3(x * 1.3f, H * 0.45f, D * 0.42f) }, 0.07f, 8);
                    c.Tubo("oxido", new[] { new Vector3(x, 0f, D * 0.05f), new Vector3(x, H * 0.6f, D * 0.05f), new Vector3(x, H, D * 0.02f) }, 0.06f, 8);
                }
                for (int i = 1; i <= 10; i++) c.Caja("oxido", new Vector3(0f, H * 0.6f * i / 10.5f, -D * 0.5f + D * 0.55f * i / 10.5f), new Vector3(W * 0.92f, 0.05f, 0.27f), 0.012f);
                for (int i = 1; i <= 4; i++) c.Tubo("oxido", new[] { new Vector3(-W * 0.45f, H * (0.6f + 0.1f * i), D * 0.05f - 0.008f * i * D), new Vector3(W * 0.45f, H * (0.6f + 0.1f * i), D * 0.05f - 0.008f * i * D) }, 0.035f, 6);
                c.Caja("hormigon_oscuro", new Vector3(0f, 0.05f, -D * 0.4f), new Vector3(W * 1.2f, 0.1f, D * 0.25f), 0.025f);
                Cascotes(W * 0.6f, D * 0.2f, new Vector3(0f, 0f, D * 0.35f), 6);
            }
        }
    }
}
