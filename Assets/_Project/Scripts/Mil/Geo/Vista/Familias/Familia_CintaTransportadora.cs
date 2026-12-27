using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cintas y transporte de material. E: tipo (plana|inclinada|rodillos|curva|apiladora|galeria|cangilones|sinfin|tolva|escalon)
    [FamiliaMil("cinta_transportadora", "industrial")]
    public sealed class Familia_CintaTransportadora : IFamiliaGeo
    {
        ConstructorGeo c;
        string chasis, herraje, banda = "goma", carga;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2[] Rect(float x0, float x1, float y0, float y1) => new[] { new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1) };

        static Vector3 Lado(Vector3 a, Vector3 b) { var d = b - a; return V(d.z, 0f, -d.x).normalized; }

        // Cinta siguiendo un camino: banda, largueros, rodillos, tambores y patas hasta el piso.
        void Cinta(Vector3[] p, float ancho, bool patas = true, bool conBanda = true, float paso = 0.8f, float pasoPatas = 2.4f)
        {
            float w = ancho * 0.5f;
            if (conBanda)
            {
                c.Barrido(banda, Rect(-w, w, -0.03f, 0.03f), Subir(p, 0.12f));
                using (c.Detalle()) c.Barrido(banda, Rect(-w, w, -0.02f, 0.02f), Subir(p, -0.14f));
            }
            foreach (float s in new[] { -1f, 1f })
                c.Barrido(chasis, Rect(s * w + s * 0.02f - 0.05f, s * w + s * 0.02f + 0.05f, -0.12f, 0.1f), p);
            float acum = 0f, sig = 0.3f, sigPata = 0.35f, total = 0f;
            for (int i = 0; i + 1 < p.Length; i++) total += (p[i + 1] - p[i]).magnitude;
            for (int i = 0; i + 1 < p.Length; i++)
            {
                float largo = (p[i + 1] - p[i]).magnitude;
                var l = Lado(p[i], p[i + 1]);
                for (; sig <= acum + largo; sig += paso)
                {
                    var q = Vector3.Lerp(p[i], p[i + 1], (sig - acum) / largo);
                    using (c.Detalle()) c.Tubo(herraje, new[] { q - l * (w + 0.1f) + V(0f, 0.02f, 0f), q + l * (w + 0.1f) + V(0f, 0.02f, 0f) }, 0.07f, 7);
                }
                for (; patas && sigPata <= acum + largo; sigPata = sigPata >= total - 0.36f ? total + 1f : Mathf.Min(sigPata + pasoPatas, total - 0.35f))
                {
                    var q = Vector3.Lerp(p[i], p[i + 1], (sigPata - acum) / largo);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        var arriba = q + l * s * (w + 0.02f);
                        var pie = V(arriba.x + l.x * s * 0.15f, 0.04f, arriba.z + l.z * s * 0.15f);
                        c.Tubo(herraje, new[] { pie, arriba }, 0.055f, 6);
                        using (c.Detalle()) c.Caja(herraje, V(pie.x, 0.03f, pie.z), V(0.24f, 0.06f, 0.24f), 0.01f);
                    }
                    if (q.y > 0.8f) using (c.Detalle()) c.Tubo(herraje, new[] { V(q.x, q.y * 0.45f, q.z) - l * (w + 0.1f), V(q.x, q.y * 0.45f, q.z) + l * (w + 0.1f) }, 0.035f, 5);
                }
                acum += largo;
            }
            Tambor(p[0], Lado(p[0], p[1]), w);
            Tambor(p[p.Length - 1], Lado(p[p.Length - 2], p[p.Length - 1]), w);
        }

        static Vector3[] Subir(Vector3[] p, float dy) { var r = new Vector3[p.Length]; for (int i = 0; i < p.Length; i++) r[i] = p[i] + V(0f, dy, 0f); return r; }

        void Tambor(Vector3 p, Vector3 l, float w)
        {
            c.Tubo(herraje, new[] { p - l * (w + 0.08f), p + l * (w + 0.08f) }, 0.15f, 12);
        }

        // Tolva troncopiramidal abierta (boca arriba en y1).
        void Tolva(Vector3 p, float abajo, float arriba, float h, float borde = 0.35f)
        {
            float k = 1.4142f;
            c.Revolucion(chasis, p, new[] { new Vector2(abajo * k * 0.5f, 0f), new Vector2(arriba * k * 0.5f, h), new Vector2(arriba * k * 0.5f, h + borde), new Vector2(arriba * k * 0.5f - 0.14f, h + borde), new Vector2(arriba * k * 0.5f - 0.18f, h) }, V(0f, 45f, 0f), 4);
        }

        void Monton(Vector3 p, float r, float h, int clave)
        {
            var az = c.Azar(clave);
            c.Revolucion(carga, p, new[] { new Vector2(r, 0f), new Vector2(r * 0.72f, h * 0.35f), new Vector2(r * 0.34f, h * 0.76f), new Vector2(r * 0.08f, h) }, V(0f, az.Azar(0f, 90f), 0f), 13);
            using (c.Detalle())
                for (int i = 0; i < 5; i++)
                {
                    var d = G.Eje(Vector3.up, i * 72f + az.Azar(0f, 30f)) * Vector3.forward;
                    c.Roca(carga, p + d * r * az.Azar(0.75f, 0.95f) + V(0f, 0.12f, 0f), V(0.3f, 0.2f, 0.3f), clave + i, 0.3f, default, 0.4f, 1);
                }
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            chasis = c.Mat("m1", "pintura_verde"); herraje = c.Mat("m2", "acero_oscuro"); carga = c.Mat("m3", "arena");
            string tipo = f.S("tipo", "plana");
            if (tipo == "plana")
            {
                Cinta(new[] { V(-5f, 1f, 0f), V(5f, 1f, 0f) }, 1f);
                c.Caja(chasis, V(4.6f, 0.95f, 0.85f), V(0.6f, 0.45f, 0.4f), 0.08f);
                c.Cilindro(herraje, V(4.6f, 0.95f, 1.2f), 0.2f, 0.45f, V(90f, 0f, 0f), 12);
                using (c.Detalle()) for (int i = 0; i < 4; i++) c.Caja(carga, V(-3f + i * 2f, 1.36f, 0f), V(0.7f, 0.45f, 0.6f), 0.1f, V(0f, i * 17f - 20f, 0f));
                c.ColisionCaja(V(0f, 0.6f, 0f), V(10.3f, 1.2f, 1.3f));
            }
            else if (tipo == "inclinada")
            {
                Cinta(new[] { V(-4.5f, 0.8f, 0f), V(5f, 5.2f, 0f) }, 0.9f);
                Tolva(V(-3.8f, 1.3f, 0f), 0.6f, 2f, 1f);
                for (int i = 0; i < 4; i++) c.Tubo(herraje, new[] { V((i & 1) == 0 ? -4.6f : -3f, 0f, i < 2 ? -0.9f : 0.9f), V((i & 1) == 0 ? -4.4f : -3.2f, 2.1f, i < 2 ? -0.55f : 0.55f) }, 0.07f, 6);
                c.Caja(herraje, V(-3.8f, 1.35f, 0f), V(1.3f, 0.12f, 1.2f), 0.02f);
                Monton(V(6.6f, 0f, 0f), 1.9f, 2.1f, 3);
                c.ColisionCaja(V(-3.8f, 1.2f, 0f), V(2f, 2.4f, 2f)); c.ColisionCaja(V(0.5f, 3f, 0f), V(10.4f, 0.4f, 1.1f), V(0f, 0f, 24.8f)); c.ColisionCapsula(V(6.6f, 0.9f, 0f), 1.2f, 2.4f);
            }
            else if (tipo == "rodillos")
            {
                Cinta(new[] { V(-3.5f, 0.75f, 0f), V(3.5f, 0.75f, 0f) }, 1.2f, true, false, 0.3f, 2.1f);
                c.Caja(carga, V(-2f, 1.17f, 0f), V(0.9f, 0.7f, 0.8f), 0.05f);
                c.Caja(carga, V(-0.4f, 1.07f, 0.05f), V(0.7f, 0.5f, 0.7f), 0.05f, V(0f, 14f, 0f));
                c.Caja(carga, V(2.1f, 1.27f, -0.05f), V(1f, 0.9f, 0.85f), 0.05f, V(0f, -8f, 0f));
                c.Caja(carga, V(2.1f, 1.95f, -0.05f), V(0.6f, 0.5f, 0.6f), 0.05f, V(0f, 20f, 0f));
                foreach (float s in new[] { -1f, 1f }) using (c.Detalle()) c.Tubo(chasis, new[] { V(-3.4f, 0.75f, s * 0.68f), V(-3.4f, 1.1f, s * 0.7f), V(3.4f, 1.1f, s * 0.7f), V(3.4f, 0.75f, s * 0.68f) }, 0.035f, 6);
                c.ColisionCaja(V(0f, 0.5f, 0f), V(7.2f, 1f, 1.4f));
            }
            else if (tipo == "curva")
            {
                var p = new List<Vector3> { V(-4f, 1.2f, 3f) };
                for (int i = 0; i <= 8; i++) { float a = i * 90f / 8f * Mathf.Deg2Rad; p.Add(V(Mathf.Sin(a) * 4f - 1f, 1.2f, Mathf.Cos(a) * 4f - 1f)); }
                p.Add(V(3f, 1.2f, -4f));
                Cinta(p.ToArray(), 1f, true, true, 0.7f, 2.2f);
                using (c.Detalle())
                {
                    var baranda = new Vector3[p.Count];
                    for (int i = 0; i < p.Count; i++) { var l = Lado(p[Mathf.Max(0, i - 1)], p[Mathf.Min(p.Count - 1, i + 1)]); baranda[i] = p[i] - l * 0.62f + V(0f, 0.34f, 0f); }
                    c.Barrido(chasis, Rect(-0.03f, 0.03f, -0.25f, 0.12f), baranda);
                    for (int i = 1; i < p.Count; i += 3) c.Roca(carga, p[i] + V(0f, 0.35f, 0f), V(0.3f, 0.24f, 0.3f), i, 0.3f, default, 0.4f, 1);
                }
                c.ColisionCaja(V(-2.2f, 0.7f, 2.9f), V(4f, 1.4f, 1.3f), V(0f, 6f, 0f)); c.ColisionCaja(V(2f, 0.7f, 2f), V(1.3f, 1.4f, 3.6f), V(0f, -45f, 0f)); c.ColisionCaja(V(2.95f, 0.7f, -2.2f), V(1.3f, 1.4f, 3.8f));
            }
            else if (tipo == "apiladora")
            {
                Cinta(new[] { V(-4f, 1f, 0f), V(6f, 6f, 0f) }, 0.8f, false);
                c.Caja(chasis, V(-3.6f, 0.7f, 0f), V(2f, 0.35f, 1.6f), 0.08f);
                c.Cilindro(herraje, V(-4.2f, 0.35f, 0f), 0.45f, 0.7f, default, 14);
                foreach (float s in new[] { -1f, 1f })
                {
                    c.Cilindro("goma", V(2.2f, 0.6f, s * 2f), 0.6f, 0.4f, V(90f, 0f, 0f), 16, 0.1f);
                    c.Cilindro(herraje, V(2.2f, 0.6f, s * 2f), 0.25f, 0.46f, V(90f, 0f, 0f), 10);
                    c.Tubo(chasis, new[] { V(2.2f, 0.6f, s * 1.75f), V(2.2f, 4f, s * 0.45f) }, 0.12f, 8);
                    c.Tubo(chasis, new[] { V(-3f, 0.7f, s * 0.7f), V(2.2f, 0.6f, s * 1.8f) }, 0.09f, 6);
                    c.Tubo(herraje, new[] { V(-1f, 0.7f, s * 1.1f), V(2.2f, 4f, s * 0.45f) }, 0.06f, 5);
                }
                c.Tubo(chasis, new[] { V(2.2f, 0.6f, -2f), V(2.2f, 0.6f, 2f) }, 0.09f, 6);
                c.Tubo(chasis, new[] { V(2.2f, 3.95f, -0.45f), V(2.2f, 3.95f, 0.45f) }, 0.09f, 6);
                Monton(V(6.8f, 0f, 0f), 2.6f, 3.2f, 5);
                c.ColisionCaja(V(0f, 2f, 0f), V(8f, 4f, 3f)); c.ColisionCapsula(V(6.8f, 1.4f, 0f), 1.7f, 3.6f);
            }
            else if (tipo == "galeria")
            {
                var a = V(-8f, 2.2f, 0f); var b = V(8f, 8.2f, 0f);
                var ang = V(0f, 0f, Mathf.Atan2(6f, 16f) * Mathf.Rad2Deg);
                float largo = (b - a).magnitude;
                using (c.Grupo((a + b) * 0.5f, ang))
                {
                    c.Caja(chasis, V(0f, 0f, 0f), V(largo, 1.5f, 1.7f), 0.1f);
                    c.Extrusion(herraje, V(0f, 0f, 0f), new[] { new Vector2(-largo / 2, 0.7f), new Vector2(largo / 2, 0.7f), new Vector2(largo / 2, 1.02f), new Vector2(-largo / 2, 1.02f) }, 2f);
                    using (c.Detalle()) for (int i = -5; i <= 5; i++) { c.Caja("vidrio", V(i * 1.45f, 0.15f, 0f), V(0.7f, 0.45f, 1.76f), 0.03f); c.Caja(herraje, V(i * 1.45f + 0.72f, 0f, 0f), V(0.1f, 1.56f, 1.8f), 0.02f); }
                }
                foreach (float x in new[] { -5f, 0.5f, 6f })
                {
                    float y = 2.2f + (x + 8f) * 0.375f - 0.7f;
                    c.Caja(herraje, V(x, 0.15f, 0f), V(1.2f, 0.3f, 2.6f), 0.05f);
                    foreach (float s in new[] { -1f, 1f }) c.Tubo(herraje, new[] { V(x, 0.2f, s * 1.1f), V(x, y, s * 0.6f) }, 0.12f, 8);
                    using (c.Detalle()) c.Tubo(herraje, new[] { V(x, 0.3f, -1.1f), V(x, y - 0.1f, 0.6f) }, 0.05f, 5);
                }
                c.Caja(chasis, V(8.4f, 8.2f, 0f), V(1.8f, 2.4f, 2.2f), 0.14f);
                foreach (float s in new[] { -1f, 1f }) c.Caja(herraje, V(8.8f, 3.6f, s * 0.8f), V(0.25f, 7.2f, 0.25f), 0.03f);
                c.Caja(chasis, V(-8.3f, 1.2f, 0f), V(1.6f, 2.4f, 2f), 0.12f);
                c.ColisionCaja(V(0f, 5.2f, 0f), V(17f, 1.8f, 2f), ang); c.ColisionCaja(V(8.5f, 4.7f, 0f), V(1.8f, 9.4f, 2.2f)); c.ColisionCaja(V(-8.3f, 1.2f, 0f), V(1.6f, 2.4f, 2f));
            }
            else if (tipo == "cangilones")
            {
                c.Caja(herraje, V(0f, 0.15f, 0f), V(2.6f, 0.3f, 1.8f), 0.05f);
                c.Caja(chasis, V(0f, 0.95f, 0f), V(1.6f, 1.4f, 1.1f), 0.2f);
                Tolva(V(1.35f, 0.9f, 0f), 0.35f, 1.2f, 0.7f, 0.25f);
                foreach (float x in new[] { -0.4f, 0.4f }) c.Caja(chasis, V(x, 5.8f, 0f), V(0.55f, 8.4f, 0.65f), 0.05f);
                for (int i = 0; i < 5; i++) using (c.Detalle()) c.Caja(herraje, V(0f, 2.2f + i * 1.8f, 0f), V(1.55f, 0.14f, 0.82f), 0.02f);
                c.Cilindro(chasis, V(0f, 10.3f, 0f), 0.9f, 0.85f, V(90f, 0f, 0f), 18, 0.12f);
                c.Caja(chasis, V(0f, 9.9f, 0f), V(1.8f, 0.8f, 0.85f), 0.1f);
                c.Cilindro(herraje, V(0f, 10.3f, 0.65f), 0.28f, 0.55f, V(90f, 0f, 0f), 12);
                c.Tubo(herraje, new[] { V(-0.7f, 9.9f, 0f), V(-3.2f, 7f, 0f), V(-3.2f, 5.2f, 0f) }, 0.28f, 10);
                c.Tubo(herraje, new[] { V(-0.4f, 6f, 0f), V(-3.2f, 6f, 0f) }, 0.05f, 5);
                using (c.Detalle())
                {
                    c.Toro(herraje, V(0f, 8.7f, 0f), 1.15f, 0.04f, default, 16, 4);
                    c.Caja(herraje, V(0f, 8.1f, 0f), V(2.3f, 0.08f, 1.9f), 0.01f);
                    foreach (float s in new[] { -0.18f, 0.18f }) c.Tubo(herraje, new[] { V(s, 0.3f, -0.62f), V(s, 8.6f, -0.62f) }, 0.025f, 4);
                    for (int i = 1; i < 24; i++) c.Tubo(herraje, new[] { V(-0.18f, 0.35f * i, -0.62f), V(0.18f, 0.35f * i, -0.62f) }, 0.018f, 4);
                    c.Caja(herraje, V(0f, 4f, -0.45f), V(0.5f, 0.1f, 0.4f), 0.01f); c.Caja(herraje, V(0f, 8.1f, -0.7f), V(0.5f, 0.1f, 0.4f), 0.01f);
                }
                c.ColisionCaja(V(0f, 5.5f, 0f), V(1.8f, 11f, 1.2f));
            }
            else if (tipo == "sinfin")
            {
                var a = V(-3f, 1f, 0f); var b = V(3f, 4f, 0f); var d = (b - a).normalized;
                c.Tubo(chasis, new[] { a, b }, 0.38f, 16);
                for (int i = 0; i <= 5; i++) using (c.Detalle()) c.Tubo(herraje, new[] { Vector3.Lerp(a, b, i / 5f) - d * 0.06f, Vector3.Lerp(a, b, i / 5f) + d * 0.06f }, 0.46f, 14);
                c.Tubo(herraje, new[] { b, b + d * 0.8f }, 0.27f, 12);
                c.Tubo(chasis, new[] { b - d * 0.2f, V(3.2f, 2.8f, 0f) }, 0.2f, 10);
                Tolva(V(-2.6f, 1.4f, 0f), 0.4f, 1.6f, 0.9f);
                foreach (float x in new[] { -2.4f, 1.6f })
                {
                    float y = 1f + (x + 3f) * 0.5f;
                    foreach (float s in new[] { -1f, 1f }) c.Tubo(herraje, new[] { V(x, 0f, s * 0.8f), V(x, y - 0.25f, s * 0.2f) }, 0.08f, 6);
                    c.Caja(herraje, V(x, y - 0.3f, 0f), V(0.3f, 0.25f, 0.7f), 0.04f);
                }
                c.Caja(herraje, V(-0.4f, 0.04f, 0f), V(4.4f, 0.08f, 0.2f), 0.01f);
                c.ColisionCaja(V(0f, 2.5f, 0f), V(6.8f, 0.9f, 0.9f), V(0f, 0f, 26.6f)); c.ColisionCaja(V(-2.6f, 1.2f, 0f), V(1.6f, 2.4f, 1.6f));
            }
            else if (tipo == "tolva")
            {
                foreach (float x in new[] { -1.6f, 1.6f })
                    foreach (float z in new[] { -1.6f, 1.6f }) { c.Caja(herraje, V(x, 2.2f, z), V(0.24f, 4.4f, 0.24f), 0.03f); c.Caja(herraje, V(x, 0.08f, z), V(0.6f, 0.16f, 0.6f), 0.02f); }
                foreach (float s in new[] { -1.6f, 1.6f })
                {
                    c.Caja(herraje, V(0f, 4.3f, s), V(3.4f, 0.22f, 0.2f), 0.02f);
                    c.Caja(herraje, V(s, 4.3f, 0f), V(0.2f, 0.22f, 3.4f), 0.02f);
                    using (c.Detalle()) { c.Tubo(herraje, new[] { V(s, 0.2f, -1.6f), V(s, 4.2f, 1.6f) }, 0.05f, 4); c.Tubo(herraje, new[] { V(s, 0.2f, 1.6f), V(s, 4.2f, -1.6f) }, 0.05f, 4); }
                }
                Tolva(V(0f, 2.2f, 0f), 0.6f, 3.6f, 2.5f, 1.3f);
                c.Caja(chasis, V(0f, 1.95f, 0f), V(0.75f, 0.6f, 0.75f), 0.08f);
                Cinta(new[] { V(-1f, 1.2f, 0f), V(5.5f, 1.2f, 0f) }, 0.9f, true, true, 0.7f, 2.8f);
                c.Roca(carga, V(0f, 5.5f, 0f), V(1.5f, 0.8f, 1.5f), 2, 0.25f, default, 0.4f, 2);
                using (c.Detalle()) c.Roca(carga, V(2f, 1.5f, 0f), V(0.7f, 0.25f, 0.35f), 7, 0.2f, default, 0.4f, 1);
                c.ColisionCaja(V(0f, 3f, 0f), V(3.6f, 6f, 3.6f)); c.ColisionCaja(V(3.6f, 0.7f, 0f), V(3.6f, 1.4f, 1.2f));
            }
            else // escalon: tramo bajo, subida y tramo alto
            {
                Cinta(new[] { V(-7f, 0.8f, 0f), V(-3.5f, 0.8f, 0f), V(2f, 3.8f, 0f), V(7f, 3.8f, 0f) }, 1f, true, true, 0.8f, 2.2f);
                c.Caja(chasis, V(7.4f, 3.7f, 0f), V(1f, 1.2f, 1.4f), 0.16f);
                c.Tubo(herraje, new[] { V(7.6f, 3.3f, 0f), V(8.3f, 1.6f, 0f) }, 0.25f, 8);
                c.Caja(chasis, V(8.4f, 0.65f, 0f), V(1.8f, 1.3f, 1.8f), 0.08f);
                using (c.Detalle()) c.Tubo(herraje, new[] { V(8.3f, 1.7f, 0f), V(8.4f, 1.2f, 0f) }, 0.28f, 8);
                Tolva(V(-6.3f, 1.3f, 0f), 0.5f, 1.4f, 0.6f, 0.25f);
                foreach (float s in new[] { -0.45f, 0.45f }) c.Caja(herraje, V(-6.3f, 1.2f, s), V(0.2f, 0.5f, 0.1f), 0.02f);
                c.ColisionCaja(V(-5f, 0.6f, 0f), V(4f, 1.2f, 1.3f)); c.ColisionCaja(V(-0.7f, 2.3f, 0f), V(6.2f, 0.4f, 1.2f), V(0f, 0f, 28.6f)); c.ColisionCaja(V(5f, 2f, 0f), V(6f, 4f, 1.3f));
            }
        }
    }
}
