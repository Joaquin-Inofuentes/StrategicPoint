using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Tramo de vía (a lo largo de Z). E: tipo (recta|curva|doble|cambio|paragolpes|cruce|puente|paso|rota|zorra), largo, grados
    [FamiliaMil("via_ferrea", "vial")]
    public sealed class Familia_ViaFerrea : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "recta");
            float largo = f.F("largo", 8f), grados = f.F("grados", 45f);
            string balasto = c.Mat("m1", "piedra_oscura"), durm = c.Mat("m2", "madera_oscura"), riel = c.Mat("m3", "acero"), extra = c.Mat("m4", "oxido");
            const float tr = 0.72f;
            float baseY = tipo == "puente" ? 2.2f : 0f, yd = baseY + 0.27f;
            var azar = c.Azar(3);

            void Bx(string mat, Vector3 pos, Vector3 tam, Vector3 giro = default) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos, giro);
            Vector3 Dir(Vector3[] p, int i) => (p[Mathf.Min(p.Length - 1, i + 1)] - p[Mathf.Max(0, i - 1)]).normalized;
            Vector3[] Paralela(Vector3[] p, float d, float y)
            {
                var r = new Vector3[p.Length];
                for (int i = 0; i < p.Length; i++) { var t = Dir(p, i); r[i] = p[i] + new Vector3(t.z, 0f, -t.x) * d + Vector3.up * y; }
                return r;
            }
            void Balasto(Vector3[] p, float ancho, float alto) => c.Barrido(balasto, new[] { new Vector2(-ancho * 0.5f, 0f), new Vector2(ancho * 0.5f, 0f), new Vector2(ancho * 0.36f, alto), new Vector2(-ancho * 0.36f, alto) }, p);
            void Riel(Vector3[] p) => c.Barrido(riel, new[] { new Vector2(-0.075f, 0f), new Vector2(0.075f, 0f), new Vector2(0.02f, 0.035f), new Vector2(0.045f, 0.1f), new Vector2(0.045f, 0.15f), new Vector2(-0.045f, 0.15f), new Vector2(-0.045f, 0.1f), new Vector2(-0.02f, 0.035f) }, p);
            // Punto y dirección a una fracción t del camino.
            void En(Vector3[] p, float t, out Vector3 q, out Vector3 d)
            {
                float u = Mathf.Clamp01(t) * (p.Length - 1); int i = Mathf.Min(p.Length - 2, (int)u);
                q = Vector3.Lerp(p[i], p[i + 1], u - i); d = (p[i + 1] - p[i]).normalized;
            }
            float Largo(Vector3[] p) { float l = 0f; for (int i = 1; i < p.Length; i++) l += (p[i] - p[i - 1]).magnitude; return l; }
            float Rumbo(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            void Durmientes(Vector3[] p, float ancho, float paso = 0.66f, bool liso = false)
            {
                int n = Mathf.Max(2, Mathf.RoundToInt(Largo(p) / paso));
                for (int i = 0; i < n; i++)
                {
                    En(p, (i + 0.5f) / n, out var q, out var d);
                    var giro = new Vector3(0f, Rumbo(d) + azar.Azar(-1.5f, 1.5f), 0f);
                    if (liso) Bx(durm, q + Vector3.up * (yd - 0.072f), new Vector3(ancho, 0.13f, 0.24f), giro);
                    else c.Caja(durm, q + Vector3.up * (yd - 0.07f), new Vector3(ancho, 0.13f, 0.24f), 0.012f, giro);
                }
            }
            void Via(Vector3[] p, bool balasta = true)
            {
                if (balasta) Balasto(Paralela(p, 0f, baseY), 3.3f, 0.22f);
                Durmientes(p, 2.4f);
                Riel(Paralela(p, -tr, yd - 0.01f)); Riel(Paralela(p, tr, yd - 0.01f));
            }
            Vector3[] Recta(float x, float z0, float z1) => new[] { new Vector3(x, 0f, z0), new Vector3(x, 0f, z1) };

            float h = largo * 0.5f;
            if (tipo == "curva")
            {
                float ar = grados * Mathf.Deg2Rad, radio = largo / ar;
                var p = new Vector3[11];
                for (int i = 0; i <= 10; i++) { float a = ar * i / 10f; p[i] = new Vector3(radio * (1f - Mathf.Cos(a)) - radio * (1f - Mathf.Cos(ar)) * 0.5f, 0f, radio * Mathf.Sin(a) - radio * Mathf.Sin(ar) * 0.5f); }
                Via(p);
                for (int i = 1; i <= 2; i++)
                {
                    En(p, i / 3f, out var q, out var d);
                    var o = q + new Vector3(d.z, 0f, -d.x) * -1.8f;
                    Bx(extra, o + Vector3.up * 0.45f, new Vector3(0.12f, 0.9f, 0.12f));
                    Bx(extra, o + Vector3.up * 0.95f, new Vector3(0.34f, 0.28f, 0.06f), new Vector3(0f, Rumbo(d), 0f));
                }
            }
            else if (tipo == "doble")
            {
                float sep = 2f;
                Via(Recta(-sep, -h, h)); Via(Recta(sep, -h, h));
                for (int i = 0; i < 3; i++)
                {
                    float z = -h + largo * (i + 0.5f) / 3f;
                    c.Caja("hormigon", new Vector3(0f, 0.18f, z), new Vector3(0.5f, 0.36f, 0.35f), 0.05f);
                    c.Cilindro(riel, new Vector3(0f, 0.42f, z), 0.09f, 0.14f, default, 10);
                }
            }
            else if (tipo == "cambio")
            {
                Via(Recta(0f, -h, h));
                var p = new Vector3[9];
                for (int i = 0; i <= 8; i++) { float t = i / 8f; p[i] = new Vector3(3.4f * t * t, 0f, Mathf.Lerp(-h * 0.7f, h, t)); }
                Balasto(Paralela(p, 0f, 0.001f), 3f, 0.215f);
                Durmientes(p, 2.3f, 0.75f, true);
                Riel(Paralela(p, -tr, yd - 0.012f)); Riel(Paralela(p, tr, yd - 0.012f));
                var m = new Vector3(-1.9f, 0f, -h * 0.55f);
                c.Caja(balasto, m + Vector3.up * 0.12f, new Vector3(0.7f, 0.24f, 0.9f), 0.04f);
                c.Tubo(extra, new[] { m + Vector3.up * 0.2f, m + new Vector3(0f, 1.15f, -0.35f) }, 0.04f, 6);
                c.Esfera(extra, m + new Vector3(0f, 1.15f, -0.35f), Vector3.one * 0.13f, default, 10);
                c.Tubo(extra, new[] { m + Vector3.up * 0.3f, new Vector3(-tr, 0.3f, m.z) }, 0.03f, 5);
            }
            else if (tipo == "paragolpes")
            {
                Via(Recta(0f, -h, h));
                float z = h - 1.4f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * tr;
                    c.Tubo(extra, new[] { new Vector3(x, yd, z - 1.3f), new Vector3(x, yd + 0.85f, z), new Vector3(x, yd, z + 0.4f) }, 0.08f, 6);
                    c.Tubo(extra, new[] { new Vector3(x, yd, z), new Vector3(x, yd + 0.9f, z) }, 0.08f, 6);
                    c.Cilindro(riel, new Vector3(x, yd + 0.8f, z - 0.24f), 0.2f, 0.3f, new Vector3(90f, 0f, 0f), 12);
                }
                c.Caja(extra, new Vector3(0f, yd + 0.8f, z), new Vector3(2.4f, 0.34f, 0.22f), 0.04f);
                c.Roca(balasto, new Vector3(0f, 0.3f, h - 0.45f), new Vector3(1.25f, 0.5f, 0.55f), 5, 0.2f, default, 0.4f, 1);
            }
            else if (tipo == "cruce")
            {
                Via(Recta(0f, -h, h));
                float ang = grados * Mathf.Deg2Rad;
                var d = new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang));
                var p = new[] { -d * h, d * h };
                Balasto(Paralela(p, 0f, 0.002f), 3.1f, 0.214f);
                foreach (float t in new[] { 0.08f, 0.2f, 0.32f, 0.68f, 0.8f, 0.92f })
                { En(p, t, out var q, out _); c.Caja(durm, q + Vector3.up * (yd - 0.075f), new Vector3(2.4f, 0.13f, 0.26f), 0.012f, new Vector3(0f, grados, 0f)); }
                Riel(Paralela(p, -tr, yd - 0.008f)); Riel(Paralela(p, tr, yd - 0.008f));
                Bx(extra, new Vector3(0f, yd - 0.02f, 0f), new Vector3(2.1f, 0.05f, 2.1f), new Vector3(0f, grados * 0.5f, 0f));
            }
            else if (tipo == "puente")
            {
                Via(Recta(0f, -h, h), false);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(extra, new Vector3(s * 0.95f, baseY - 0.12f, 0f), new Vector3(0.22f, 0.65f, largo), 0.02f);
                    int n = Mathf.RoundToInt(largo / 1.4f);
                    for (int i = 0; i <= n; i++)
                    {
                        float z = -h + 0.1f + (largo - 0.2f) * i / n;
                        Bx(riel, new Vector3(s * 1.3f, yd + 0.45f, z), new Vector3(0.06f, 1f, 0.06f));
                        Bx(extra, new Vector3(s * 1.1f, baseY + 0.16f, z), new Vector3(0.5f, 0.1f, 0.12f));
                    }
                    c.Tubo(riel, new[] { new Vector3(s * 1.3f, yd + 0.92f, -h), new Vector3(s * 1.3f, yd + 0.92f, h) }, 0.035f, 5);
                    foreach (float z in new[] { -h + 0.5f, 0f, h - 0.5f })
                        c.Tronco("piedra", new Vector3(s * 0.75f, (baseY - 0.35f) * 0.5f, z), 0.45f, 0.32f, baseY - 0.35f, default, 8);
                }
                foreach (float z in new[] { -h + 0.5f, 0f, h - 0.5f }) c.Caja("piedra", new Vector3(0f, baseY - 0.55f, z), new Vector3(2.5f, 0.24f, 0.8f), 0.04f);
                c.ColisionCaja(new Vector3(0f, baseY + 0.1f, 0f), new Vector3(2.7f, 0.5f, largo));
            }
            else if (tipo == "paso")
            {
                Via(Recta(0f, -h, h));
                float w = 3.6f;
                foreach (float x in new[] { -0.33f, 0.33f }) c.Caja(durm, new Vector3(x, yd + 0.07f, 0f), new Vector3(0.58f, 0.13f, w), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Extrusion(balasto, new Vector3(s * 2.1f, 0f, 0f), s > 0
                        ? new[] { new Vector2(-1.25f, 0f), new Vector2(1.9f, 0f), new Vector2(-0.6f, yd + 0.13f), new Vector2(-1.25f, yd + 0.13f) }
                        : new[] { new Vector2(-1.9f, 0f), new Vector2(1.25f, 0f), new Vector2(1.25f, yd + 0.13f), new Vector2(0.6f, yd + 0.13f) }, w, default, 0.015f);
                    var o = new Vector3(s * 2.6f, 0f, s * 2.3f);
                    c.Cilindro(extra, o + Vector3.up * 1.2f, 0.07f, 2.4f, default, 8);
                    for (int k = -1; k <= 1; k += 2) Bx(extra, o + new Vector3(0f, 2.25f, 0f), new Vector3(0.9f, 0.14f, 0.06f), new Vector3(0f, 0f, k * 35f));
                }
                c.ColisionCaja(new Vector3(0f, yd * 0.5f, 0f), new Vector3(7f, yd + 0.14f, w));
                c.ColisionCaja(new Vector3(2.6f, 1.2f, 2.3f), new Vector3(0.2f, 2.4f, 0.2f));
                c.ColisionCaja(new Vector3(-2.6f, 1.2f, -2.3f), new Vector3(0.2f, 2.4f, 0.2f));
            }
            else if (tipo == "rota")
            {
                Via(Recta(0f, -h, -1.4f)); Via(Recta(0f, 1.6f, h));
                for (int s = -1; s <= 1; s += 2)
                {
                    Riel(new[] { new Vector3(s * tr, yd - 0.01f, -1.45f), new Vector3(s * tr + s * 0.2f, yd + 0.25f, -0.6f), new Vector3(s * tr + s * 0.75f, yd + (s > 0 ? 1.3f : 0.6f), 0.1f) });
                    Riel(new[] { new Vector3(s * tr, yd - 0.01f, 1.65f), new Vector3(s * tr * 1.2f, yd + 0.05f, 0.9f), new Vector3(s * tr + 0.4f, 0.12f, 0.2f) });
                }
                c.Toro("tierra", new Vector3(0f, 0.06f, 0.1f), 1.5f, 0.28f, default, 14, 6);
                c.Cilindro("tierra", new Vector3(0f, 0.04f, 0.1f), 1.5f, 0.08f, default, 14);
                for (int i = 0; i < 5; i++)
                    c.Caja(durm, new Vector3(azar.Azar(-1.6f, 1.6f), 0.2f, azar.Azar(-1f, 1.2f)), new Vector3(azar.Azar(0.8f, 1.6f), 0.13f, 0.24f), 0.012f, new Vector3(azar.Azar(-10f, 10f), azar.Azar(0f, 180f), azar.Azar(-12f, 12f)));
                for (int i = 0; i < 4; i++)
                    c.Roca(balasto, new Vector3(azar.Azar(-2f, 2f), 0.15f, azar.Azar(-1.2f, 1.4f)), Vector3.one * azar.Azar(0.18f, 0.35f), i, 0.3f, default, 0.5f, 0);
                c.ColisionCaja(new Vector3(0f, 0.2f, 0f), new Vector3(3.3f, 0.45f, largo));
            }
            else if (tipo == "zorra")
            {
                Via(Recta(0f, -h, h));
                float y = yd + 0.14f;
                for (int s = -1; s <= 1; s += 2)
                    for (int k = -1; k <= 1; k += 2)
                        c.Cilindro(extra, new Vector3(s * tr, y + 0.25f, k * 0.75f), 0.25f, 0.12f, new Vector3(0f, 0f, 90f), 14);
                for (int k = -1; k <= 1; k += 2) c.Tubo(riel, new[] { new Vector3(-tr, y + 0.25f, k * 0.75f), new Vector3(tr, y + 0.25f, k * 0.75f) }, 0.045f, 6);
                c.Caja(durm, new Vector3(0f, y + 0.55f, 0f), new Vector3(1.8f, 0.14f, 2.3f), 0.03f);
                c.Caja(extra, new Vector3(0f, y + 0.4f, 0f), new Vector3(1.3f, 0.2f, 1.9f), 0.03f);
                c.Extrusion(extra, new Vector3(0f, y + 1f, 0f), new[] { new Vector2(-0.3f, -0.4f), new Vector2(0.3f, -0.4f), new Vector2(0.09f, 0.45f), new Vector2(-0.09f, 0.45f) }, 0.3f);
                c.Tubo(riel, new[] { new Vector3(0f, y + 1.2f, -0.85f), new Vector3(0f, y + 1.55f, 0.85f) }, 0.05f, 6);
                for (int k = -1; k <= 1; k += 2) c.Cilindro(durm, new Vector3(0f, y + 1.375f + k * 0.175f, k * 0.85f), 0.045f, 0.9f, new Vector3(0f, 0f, 90f), 8);
                c.ColisionCaja(new Vector3(0f, yd * 0.5f, 0f), new Vector3(3.3f, yd, largo));
                c.ColisionCaja(new Vector3(0f, y + 0.6f, 0f), new Vector3(1.8f, 1.1f, 2.3f));
            }
            else Via(Recta(0f, -h, h));

            if (c.Colisiones.Count == 0)
            {
                if (tipo == "paragolpes") { c.ColisionCaja(new Vector3(0f, 0.15f, 0f), new Vector3(3.3f, 0.3f, largo)); c.ColisionCaja(new Vector3(0f, 0.9f, h - 0.9f), new Vector3(2.4f, 1.3f, 1.6f)); }
                else if (tipo == "doble") c.ColisionCaja(new Vector3(0f, 0.15f, 0f), new Vector3(7.3f, 0.3f, largo));
                else if (tipo == "cambio") c.ColisionCaja(new Vector3(1.2f, 0.15f, 0f), new Vector3(6f, 0.3f, largo));
                else if (tipo == "curva") c.ColisionCaja(new Vector3(0f, 0.15f, 0f), new Vector3(largo * grados / 200f + 3f, 0.3f, largo * 0.95f));
                else if (tipo == "cruce") { c.ColisionCaja(new Vector3(0f, 0.15f, 0f), new Vector3(3.3f, 0.3f, largo)); c.ColisionCaja(new Vector3(0f, 0.15f, 0f), new Vector3(3.1f, 0.3f, largo), new Vector3(0f, grados, 0f)); }
                else c.ColisionCaja(new Vector3(0f, 0.15f, 0f), new Vector3(3.3f, 0.3f, largo));
            }
        }
    }
}
