using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Ductos y ventiladores. E: tipo (recto|codo|mural|seta|pie|te|cuello|caracol|barril|manguera)
    [FamiliaMil("ducto_ventilacion", "interiores")]
    public sealed class Familia_DuctoVentilacion : IFamiliaGeo
    {
        const string Osc = "acero_oscuro";

        // Rotor de aspas en el plano XY local, mirando a +Z.
        static void Aspas(ConstructorGeo c, string m, Vector3 p, float r, int n)
        {
            c.Cilindro(Osc, p, r * 0.22f, r * 0.25f, new Vector3(90f, 0f, 0f), 10);
            for (int i = 0; i < n; i++)
                using (c.Grupo(p, new Vector3(0f, 0f, i * 360f / n)))
                    c.Extrusion(m, Vector3.zero, new[] { new Vector2(-r * 0.1f, r * 0.15f), new Vector2(r * 0.12f, r * 0.15f), new Vector2(r * 0.34f, r * 0.8f), new Vector2(r * 0.14f, r * 0.94f), new Vector2(-r * 0.16f, r * 0.85f) }, 0.02f, new Vector3(0f, 18f, 0f), 0f);
        }

        // Giro que lleva el eje Y a la dirección t (sin eulerAngles, que es nativo).
        static Vector3 Acostar(Vector3 t)
        {
            t.Normalize();
            return new Vector3(Mathf.Acos(Mathf.Clamp(t.y, -1f, 1f)) * Mathf.Rad2Deg, Mathf.Atan2(t.x, t.z) * Mathf.Rad2Deg, 0f);
        }

        static void Rejilla(ConstructorGeo c, Vector3 p, float r)
        {
            using (c.Detalle())
            {
                for (int k = 1; k <= 3; k++) c.Toro(Osc, p, r * k / 3f, 0.012f, new Vector3(90f, 0f, 0f), 13, 4);
                for (int k = 0; k < 4; k++) Plana(c, Osc, p, new Vector3(r * 2f, 0.018f, 0.018f), new Vector3(0f, 0f, k * 45f));
            }
        }

        // Caja sin bisel (12 triángulos) para herrajes y piezas chicas.
        static void Plana(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recto"), m = c.Mat("m1", "metal_claro");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            switch (tipo)
            {
                case "recto":
                    c.Caja(m, new Vector3(0f, h - 0.3f, 0f), new Vector3(w, 0.55f, 0.55f), 0.025f);
                    for (int i = 0; i < 4; i++) Plana(c, Osc, new Vector3(-w * 0.5f + 0.02f + i * (w - 0.04f) / 3f, h - 0.3f, 0f), new Vector3(0.05f, 0.63f, 0.63f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Plana(c, Osc, new Vector3(s * w * 0.3f, (h - 0.55f) * 0.5f, 0f), new Vector3(0.08f, h - 0.55f, 0.08f));
                        Plana(c, Osc, new Vector3(s * w * 0.3f, 0.025f, 0f), new Vector3(0.35f, 0.05f, 0.5f));
                    }
                    using (c.Detalle())
                        for (int i = 0; i < 6; i++) Plana(c, Osc, new Vector3(-0.3f + i * 0.12f, h - 0.3f, 0.285f), new Vector3(0.05f, 0.34f, 0.02f));
                    break;
                case "codo":
                {
                    var p = new List<Vector3> { new Vector3(-0.55f, 0.05f, 0f), new Vector3(-0.55f, 0.9f, 0f) };
                    for (int i = 1; i <= 6; i++) { float a = i * 15f * Mathf.Deg2Rad; p.Add(new Vector3(0.15f - Mathf.Cos(a) * 0.7f, 0.9f + Mathf.Sin(a) * 0.7f, 0f)); }
                    p.Add(new Vector3(0.9f, 1.6f, 0f));
                    c.Tubo(m, p.ToArray(), 0.3f, 14);
                    foreach (var i in new[] { 1, 4, 7 }) c.Toro(Osc, p[i], 0.31f, 0.04f, i == 1 ? default : i == 4 ? new Vector3(0f, 0f, -45f) : new Vector3(0f, 0f, 90f), 13, 4);
                    c.Toro(Osc, p[8], 0.31f, 0.05f, new Vector3(0f, 0f, 90f), 13, 4);
                    c.Cilindro(Osc, new Vector3(-0.55f, 0.04f, 0f), 0.42f, 0.08f, default, 16);
                    break;
                }
                case "mural":
                {
                    float cy = h - w * 0.5f, r = w * 0.4f;
                    Plana(c, Osc, new Vector3(-0.45f, (h - w) * 0.5f, 0f), new Vector3(0.1f, h - w + 0.05f, d * 0.6f));
                    Plana(c, Osc, new Vector3(0.45f, (h - w) * 0.5f, 0f), new Vector3(0.1f, h - w + 0.05f, d * 0.6f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Plana(c, m, new Vector3(s * (w * 0.5f - 0.07f), cy, 0f), new Vector3(0.14f, w, d * 0.7f));
                        Plana(c, m, new Vector3(0f, cy + s * (w * 0.5f - 0.07f), 0f), new Vector3(w - 0.2f, 0.14f, d * 0.7f));
                    }
                    c.Toro(m, new Vector3(0f, cy, 0f), r + 0.06f, 0.07f, new Vector3(90f, 0f, 0f), 18, 6);
                    Aspas(c, "metal_claro", new Vector3(0f, cy, 0f), r, 5);
                    Rejilla(c, new Vector3(0f, cy, 0.15f), r + 0.05f);
                    break;
                }
                case "seta":
                    c.Caja(Osc, new Vector3(0f, 0.08f, 0f), new Vector3(1.2f, 0.16f, 1.2f), 0.03f);
                    c.Cilindro(m, new Vector3(0f, 0.5f, 0f), 0.4f, 0.7f, default, 18, 0.03f);
                    for (int i = 0; i < 8; i++) Plana(c, Osc, G.Eje(Vector3.up, i * 45f) * new Vector3(0f, 0.92f, 0.34f), new Vector3(0.05f, 0.2f, 0.05f), new Vector3(0f, i * 45f, 0f));
                    c.Revolucion(m, new Vector3(0f, 0.98f, 0f), new[] { new Vector2(0f, 0f), new Vector2(0.78f, 0f), new Vector2(0.8f, 0.08f), new Vector2(0.45f, 0.3f), new Vector2(0.12f, 0.4f), new Vector2(0f, 0.42f) }, default, 20);
                    c.Toro(Osc, new Vector3(0f, 0.3f, 0f), 0.41f, 0.035f, default, 15, 4);
                    break;
                case "pie":
                {
                    float cy = h - 0.4f;
                    c.Revolucion(Osc, Vector3.zero, new[] { new Vector2(0f, 0f), new Vector2(0.3f, 0f), new Vector2(0.28f, 0.05f), new Vector2(0.06f, 0.12f), new Vector2(0f, 0.12f) }, default, 16);
                    c.Cilindro(m, new Vector3(0f, cy * 0.5f, -0.1f), 0.035f, cy, default, 10);
                    c.Esfera(m, new Vector3(0f, cy, -0.1f), new Vector3(0.14f, 0.14f, 0.18f), default, 12);
                    c.Toro(m, new Vector3(0f, cy, 0.04f), 0.39f, 0.025f, new Vector3(90f, 0f, 0f), 16, 4);
                    c.Toro(m, new Vector3(0f, cy, 0.16f), 0.34f, 0.018f, new Vector3(90f, 0f, 0f), 16, 4);
                    Aspas(c, "metal_claro", new Vector3(0f, cy, 0.06f), 0.36f, 3);
                    Rejilla(c, new Vector3(0f, cy, 0.17f), 0.34f);
                    Rejilla(c, new Vector3(0f, cy, -0.03f), 0.39f);
                    break;
                }
                case "te":
                    c.Cilindro(m, new Vector3(0f, h - 0.3f, 0f), 0.28f, w, new Vector3(0f, 0f, 90f), 16, 0.02f);
                    c.Cilindro(m, new Vector3(0f, (h - 0.3f) * 0.5f, 0f), 0.24f, h - 0.3f, default, 16, 0.02f);
                    c.Esfera(m, new Vector3(0f, h - 0.3f, 0f), new Vector3(0.33f, 0.31f, 0.31f), default, 16);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Toro(Osc, new Vector3(s * (w * 0.5f - 0.04f), h - 0.3f, 0f), 0.29f, 0.05f, new Vector3(0f, 0f, 90f), 13, 4);
                        c.Toro(Osc, new Vector3(s * w * 0.25f, h - 0.3f, 0f), 0.29f, 0.025f, new Vector3(0f, 0f, 90f), 13, 4);
                    }
                    c.Toro(Osc, new Vector3(0f, 0.9f, 0f), 0.25f, 0.035f, default, 13, 4);
                    c.Cilindro(Osc, new Vector3(0f, 0.04f, 0f), 0.36f, 0.08f, default, 16);
                    break;
                case "cuello":
                {
                    c.Cilindro("hormigon", new Vector3(0f, 0.15f, -0.3f), 0.4f, 0.3f, default, 16, 0.05f);
                    var p = new List<Vector3> { new Vector3(0f, 0.2f, -0.3f), new Vector3(0f, 2.2f, -0.3f) };
                    for (int i = 1; i <= 6; i++) { float a = i * 30f * Mathf.Deg2Rad; p.Add(new Vector3(0f, 2.2f + Mathf.Sin(a) * 0.4f, 0.1f - Mathf.Cos(a) * 0.4f)); }
                    p.Add(new Vector3(0f, 1.9f, 0.5f));
                    c.Tubo(m, p.ToArray(), 0.22f, 14);
                    c.Tronco(m, new Vector3(0f, 1.76f, 0.5f), 0.38f, 0.22f, 0.3f, default, 16);
                    c.Toro(Osc, new Vector3(0f, 1.62f, 0.5f), 0.37f, 0.04f, default, 13, 4);
                    for (int i = 0; i < 3; i++) c.Toro(Osc, new Vector3(0f, 0.5f + i * 0.65f, -0.3f), 0.23f, 0.03f, default, 12, 4);
                    break;
                }
                case "caracol":
                {
                    var pr = new List<Vector2>();
                    for (int i = 0; i <= 18; i++) { float a = (90f - i * 15f) * Mathf.Deg2Rad, r = 0.38f + i * 0.017f; pr.Add(new Vector2(Mathf.Cos(a) * r, 0.75f + Mathf.Sin(a) * r)); }
                    // Boca de salida hacia la izquierda, arriba.
                    pr.Add(new Vector2(-0.8f, 0.75f)); pr.Add(new Vector2(-0.8f, 1.3f)); pr.Add(new Vector2(-0.45f, 1.3f));
                    pr.RemoveAt(0); pr.Insert(0, new Vector2(-0.2f, 1.12f));
                    c.Extrusion(m, Vector3.zero, pr.ToArray(), 0.42f, default, 0.04f);
                    Plana(c, Osc, new Vector3(-0.8f, 1.02f, 0f), new Vector3(0.07f, 0.64f, 0.52f));
                    c.Caja(Osc, new Vector3(0f, 0.06f, 0f), new Vector3(1.5f, 0.12f, 0.8f), 0.025f);
                    c.Caja(Osc, new Vector3(0f, 0.25f, -0.05f), new Vector3(0.5f, 0.35f, 0.35f), 0.04f);
                    c.Toro(Osc, new Vector3(0.02f, 0.75f, 0.23f), 0.24f, 0.04f, new Vector3(90f, 0f, 0f), 13, 4);
                    Rejilla(c, new Vector3(0.02f, 0.75f, 0.23f), 0.22f);
                    c.Cilindro("acero", new Vector3(0.02f, 0.75f, -0.38f), 0.2f, 0.4f, new Vector3(90f, 0f, 0f), 14, 0.04f);
                    break;
                }
                case "barril":
                {
                    float cy = 0.82f, r = 0.62f;
                    c.Revolucion(m, new Vector3(0f, cy, -d * 0.5f), new[] { new Vector2(r + 0.06f, 0f), new Vector2(r, 0.15f), new Vector2(r, d - 0.15f), new Vector2(r + 0.06f, d), new Vector2(r - 0.06f, d), new Vector2(r - 0.06f, 0f), new Vector2(r + 0.06f, 0f) }, new Vector3(90f, 0f, 0f), 22);
                    Aspas(c, "metal_claro", new Vector3(0f, cy, d * 0.3f), r - 0.07f, 7);
                    Rejilla(c, new Vector3(0f, cy, d * 0.5f - 0.02f), r - 0.04f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Extrusion(Osc, new Vector3(0f, 0f, s * d * 0.3f), new[] { new Vector2(-0.6f, 0f), new Vector2(0.6f, 0f), new Vector2(0.38f, 0.36f), new Vector2(0f, 0.22f), new Vector2(-0.38f, 0.36f) }, 0.14f, default, 0.02f);
                        c.Toro(Osc, new Vector3(0f, cy, s * d * 0.3f), r + 0.02f, 0.04f, new Vector3(90f, 0f, 0f), 16, 4);
                    }
                    break;
                }
                default: // manguera corrugada en S desde un soplador portátil
                {
                    var p = new List<Vector3>();
                    for (int i = 0; i <= 24; i++)
                    {
                        float t = i / 24f;
                        p.Add(new Vector3(-0.65f + t * 1.75f, 0.45f - Mathf.Min(1f, t * 3f) * 0.27f, Mathf.Sin(t * Mathf.PI * 2.2f) * 0.65f));
                    }
                    c.Tubo(m, p.ToArray(), 0.17f, 8);
                    for (int i = 1; i <= 24; i += 4) c.Toro(Osc, p[i], 0.17f, 0.025f, Acostar(p[Mathf.Min(24, i + 1)] - p[i - 1]), 10, 3);
                    c.Cilindro(Osc, new Vector3(-0.9f, 0.45f, 0f), 0.32f, 0.5f, new Vector3(0f, 0f, 90f), 18, 0.05f);
                    Rejilla(c, new Vector3(-0.9f, 0.45f, 0.34f), 0.2f);
                    c.Caja(Osc, new Vector3(-0.9f, 0.08f, 0f), new Vector3(0.55f, 0.16f, 0.6f), 0.03f);
                    c.Toro(Osc, new Vector3(-0.9f, 0.76f, 0f), 0.16f, 0.025f, new Vector3(90f, 0f, 0f), 10, 4, 180f);
                    break;
                }
            }
        }
    }
}
