using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Pilas de escombro con varillas. E: tipo (cono|cordon|manto|contra_muro|losas|ladrillos|canos|vigas|doble|crater)
    [FamiliaMil("pila_escombros", "ruinas")]
    public sealed class Familia_PilaEscombros : IFamiliaGeo
    {
        ConstructorGeo c;
        System.Random r;
        string horm, oscuro, lad;
        const string Hierro = "oxido";

        public void Armar(FichaGeo f, ConstructorGeo con, int lod)
        {
            c = con; r = c.Azar(5);
            horm = c.Mat("m1", "hormigon"); oscuro = c.Mat("m2", "hormigon_oscuro"); lad = c.Mat("m3", "ladrillo");
            string tipo = f.S("tipo", "cono");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;

            if (tipo == "cono")
            {
                Monton(Vector3.zero, a, h * 0.62f, z, 28, 8, a * 0.2f);
                Monton(new Vector3(a * 0.05f, h * 0.36f, 0f), a * 0.5f, h * 0.5f, z * 0.5f, 12, 4, a * 0.16f);
                c.ColisionCaja(new Vector3(0f, h * 0.3f, 0f), new Vector3(a * 1.3f, h * 0.6f, z * 1.3f));
            }
            else if (tipo == "cordon")
            {
                for (int i = -2; i <= 2; i++)
                    Monton(new Vector3(i * a * 0.38f, 0f, Mathf.Sin(i * 1.3f) * z * 0.2f), a * 0.27f, h * (1f - 0.14f * Mathf.Abs(i + 0.6f)), z * 0.8f, 6, 2, z * 0.3f);
                c.ColisionCaja(new Vector3(0f, h * 0.3f, 0f), new Vector3(a * 1.8f, h * 0.6f, z * 1.2f));
            }
            else if (tipo == "manto")
            {
                Monton(Vector3.zero, a * 0.8f, h * 0.45f, z * 0.8f, 18, 3, a * 0.14f);
                for (int i = 0; i < 26; i++)
                {
                    var q = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float k = r.Azar(0.65f, 1f), s = a * r.Azar(0.05f, 0.12f);
                    Trozo(new Vector3(q.x * a * k, s * 0.2f, q.z * z * k), s, i);
                }
                c.ColisionCaja(new Vector3(0f, h * 0.25f, 0f), new Vector3(a * 1.2f, h * 0.5f, z * 1.2f));
            }
            else if (tipo == "contra_muro")
            {
                float zm = -z * 0.75f;
                for (int i = 0; i < 6; i++)
                {
                    float alto = h * (i == 0 ? 1.5f : i == 1 ? 1.75f : i == 2 ? 1.2f : i == 3 ? 1.35f : i == 4 ? 0.8f : 0.55f);
                    c.Caja(lad, new Vector3(-a + (i + 0.5f) * a / 3f, alto * 0.5f, zm), new Vector3(a / 3f * 1.02f, alto, 0.4f), 0.03f);
                }
                // viga vencida: apoya arriba en el muro y abajo en el monton
                var arriba = new Vector3(-a * 0.6f, h * 1.2f, zm + 0.2f);
                var abajo = new Vector3(a * 0.05f, h * 0.35f, -z * 0.05f);
                var eje = (arriba - abajo).normalized;
                c.Caja(horm, (arriba + abajo) * 0.5f, new Vector3(0.22f, 0.2f, (arriba - abajo).magnitude), 0.03f, new Vector3(-Mathf.Asin(eje.y) * Mathf.Rad2Deg, Mathf.Atan2(eje.x, eje.z) * Mathf.Rad2Deg, 0f));
                Monton(new Vector3(-a * 0.2f, 0f, -z * 0.2f), a * 0.8f, h * 0.7f, z * 0.6f, 24, 5, a * 0.16f);
                c.ColisionCaja(new Vector3(0f, h * 0.7f, zm), new Vector3(a * 2f, h * 1.4f, 0.45f));
                c.ColisionCaja(new Vector3(-a * 0.2f, h * 0.25f, -z * 0.2f), new Vector3(a * 1.2f, h * 0.5f, z * 0.8f));
            }
            else if (tipo == "losas")
            {
                Monton(Vector3.zero, a * 0.75f, h * 0.45f, z * 0.8f, 12, 3, a * 0.13f);
                Placa(new Vector3(-a * 0.35f, h * 0.45f, 0f), new Vector3(a * 1.15f, 0.22f, z * 1.3f), new Vector3(4f, 10f, 30f));
                Placa(new Vector3(a * 0.42f, h * 0.56f, -z * 0.1f), new Vector3(a * 0.95f, 0.2f, z * 1.1f), new Vector3(-6f, -18f, -30f));
                Placa(new Vector3(a * 0.05f, h * 0.45f, z * 0.45f), new Vector3(a * 0.8f, 0.18f, z * 0.7f), new Vector3(32f, 25f, 5f));
                c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(a * 1.5f, h * 0.7f, z * 1.4f));
            }
            else if (tipo == "ladrillos")
            {
                c.Roca(lad, new Vector3(0f, h * 0.2f, 0f), new Vector3(a * 0.75f, h * 0.45f, z * 0.75f), 2, 0.3f, default, 0.5f, 2);
                for (int i = 0; i < 34; i++)
                {
                    var q = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float k = Mathf.Sqrt((i + 0.5f) / 34f);
                    var p = new Vector3(q.x * a * k, 0.05f + (k < 0.75f ? h * 0.18f + h * 0.46f * Mathf.Sqrt(1f - k * k / 0.5625f) : 0f), q.z * z * k);
                    c.Caja(i % 7 == 0 ? horm : lad, p, new Vector3(0.34f, 0.12f, 0.17f), 0.012f, new Vector3(r.Azar(-25f, 25f), r.Azar(0f, 180f), r.Azar(-25f, 25f)));
                }
                // pila ordenada de ladrillos que quedo en pie
                for (int k = 0; k < 4; k++)
                    for (int i = 0; i < 3 - k / 2; i++)
                        c.Caja(lad, new Vector3(a * 0.6f + i * 0.36f, 0.065f + k * 0.125f, z * 0.6f), new Vector3(0.34f, 0.13f, 0.34f), 0.012f);
                Varillas(Vector3.up * h * 0.55f, a * 0.3f, z * 0.3f, 4, h * 0.6f);
                c.ColisionCaja(new Vector3(0f, h * 0.3f, 0f), new Vector3(a * 1.3f, h * 0.6f, z * 1.3f));
            }
            else if (tipo == "canos")
            {
                Monton(Vector3.zero, a * 0.85f, h * 0.55f, z * 0.85f, 18, 4, a * 0.15f);
                for (int i = 0; i < 4; i++)
                {
                    float rad = i < 2 ? h * 0.17f : h * 0.08f;
                    var centro = new Vector3((i - 1.5f) * a * 0.34f, h * (i < 2 ? 0.62f : 0.52f), r.Azar(-0.2f, 0.2f) * z);
                    using (c.Grupo(centro, new Vector3(0f, r.Azar(-40f, 40f), r.Azar(-22f, 22f))))
                    {
                        float l = z * 1.1f;
                        c.Revolucion(i < 2 ? oscuro : Hierro, Vector3.zero, new[] { new Vector2(rad * 0.75f, -l), new Vector2(rad, -l), new Vector2(rad, l), new Vector2(rad * 0.75f, l), new Vector2(rad * 0.75f, -l) }, new Vector3(90f, 0f, 0f), 12);
                    }
                }
                c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(a * 1.5f, h * 0.7f, z * 1.5f));
            }
            else if (tipo == "vigas")
            {
                Monton(Vector3.zero, a * 0.65f, h * 0.3f, z * 0.65f, 14, 3, a * 0.12f);
                for (int i = 0; i < 8; i++)
                {
                    var q = G.Eje(Vector3.up, i * 47f) * Vector3.forward;
                    var pie = new Vector3(q.x * a * 0.8f, 0.1f, q.z * z * 0.8f);
                    var punta = new Vector3(-q.x * a * r.Azar(0.1f, 0.5f), h * r.Azar(0.45f, 1f), -q.z * z * r.Azar(0.1f, 0.5f));
                    var perfil = new[] { new Vector2(-0.09f, -0.1f), new Vector2(0.09f, -0.1f), new Vector2(0.09f, -0.06f), new Vector2(0.02f, -0.06f), new Vector2(0.02f, 0.06f), new Vector2(0.09f, 0.06f), new Vector2(0.09f, 0.1f), new Vector2(-0.09f, 0.1f), new Vector2(-0.09f, 0.06f), new Vector2(-0.02f, 0.06f), new Vector2(-0.02f, -0.06f), new Vector2(-0.09f, -0.06f) };
                    c.Barrido(Hierro, perfil, new[] { pie, punta });
                }
                c.ColisionCaja(new Vector3(0f, h * 0.3f, 0f), new Vector3(a * 1.2f, h * 0.6f, z * 1.2f));
            }
            else if (tipo == "doble")
            {
                Monton(new Vector3(-a * 0.55f, 0f, -z * 0.1f), a * 0.45f, h, z * 0.85f, 20, 6, a * 0.11f);
                Monton(new Vector3(a * 0.58f, 0f, z * 0.15f), a * 0.4f, h * 0.65f, z * 0.7f, 16, 4, a * 0.1f);
                Placa(new Vector3(0f, h * 0.22f, 0f), new Vector3(a * 0.45f, 0.14f, z * 0.6f), new Vector3(0f, 20f, 16f));
                c.ColisionCaja(new Vector3(-a * 0.55f, h * 0.3f, -z * 0.1f), new Vector3(a * 0.6f, h * 0.6f, z));
                c.ColisionCaja(new Vector3(a * 0.58f, h * 0.2f, z * 0.15f), new Vector3(a * 0.5f, h * 0.4f, z * 0.9f));
            }
            else // crater: anillo de escombro alrededor de un hueco
            {
                for (int i = 0; i < 10; i++)
                {
                    var q = G.Eje(Vector3.up, i * 36f) * Vector3.forward;
                    float alto = h * (0.6f + 0.4f * Mathf.Sin(i * 1.9f));
                    Monton(new Vector3(q.x * a * 0.72f, 0f, q.z * z * 0.72f), a * 0.27f, alto, z * 0.27f, 3, i % 3 == 0 ? 2 : 0, a * 0.12f);
                }
                c.Cilindro(oscuro, new Vector3(0f, 0.03f, 0f), a * 0.6f, 0.06f, default, 18);
                for (int i = -1; i <= 1; i += 2) c.ColisionCaja(new Vector3(i * a * 0.72f, h * 0.25f, 0f), new Vector3(a * 0.4f, h * 0.5f, z));
            }
        }

        void Trozo(Vector3 p, float s, int i)
        {
            using (c.Detalle())
                c.Caja(i % 3 == 0 ? lad : i % 3 == 1 ? horm : oscuro, p, new Vector3(s * 1.5f, s * 0.6f, s), s * 0.08f, new Vector3(r.Azar(-32f, 32f), r.Azar(0f, 180f), r.Azar(-32f, 32f)));
        }

        // monticulo: nucleo de roca, trozos sobre la superficie y varillas
        void Monton(Vector3 centro, float rx, float alto, float rz, int trozos, int varillas, float tam)
        {
            float ry = alto / 1.5f;
            c.Roca(oscuro, centro + Vector3.up * ry * 0.5f, new Vector3(rx, ry, rz), 3 + Mathf.RoundToInt(centro.x * 7f), 0.4f, default, 0.5f, rx > 1f ? 2 : 1, 2.4f);
            float giro = r.Azar(0f, 360f);
            for (int i = 0; i < trozos; i++)
            {
                var q = G.Eje(Vector3.up, giro + i * 137.5f) * Vector3.forward;
                float k = Mathf.Sqrt((i + 0.5f) / trozos) * 0.95f, s = tam * r.Azar(0.55f, 1.15f);
                Trozo(centro + new Vector3(q.x * rx * k, ry * 0.5f + ry * Mathf.Sqrt(1f - k * k) * 0.85f, q.z * rz * k), s, i);
            }
            Varillas(centro + Vector3.up * alto * 0.7f, rx * 0.55f, rz * 0.55f, varillas, Mathf.Max(0.5f, alto * 0.5f));
        }

        void Placa(Vector3 pos, Vector3 tam, Vector3 giro)
        {
            using (c.Grupo(pos, giro))
            {
                float x = tam.x * 0.5f, z = tam.z * 0.5f;
                c.Extrusion(horm, Vector3.zero, new[] { new Vector2(-x, -z), new Vector2(x * 0.7f, -z), new Vector2(x, -z * 0.4f), new Vector2(x * 0.6f, 0f), new Vector2(x * 0.95f, z * 0.5f), new Vector2(x * 0.5f, z), new Vector2(-x * 0.8f, z), new Vector2(-x, z * 0.3f) }, tam.y, new Vector3(90f, 0f, 0f));
                using (c.Detalle())
                    for (int i = -1; i <= 1; i++)
                        c.Tubo(Hierro, new[] { new Vector3(x * 0.5f, 0f, i * z * 0.6f), new Vector3(x + 0.3f, 0f, i * z * 0.65f), new Vector3(x + 0.45f, -0.25f, i * z * 0.75f) }, 0.022f, 4);
            }
        }

        void Varillas(Vector3 centro, float rx, float rz, int n, float largo)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    var p = centro + new Vector3(r.Azar(-rx, rx), -largo * 0.4f, r.Azar(-rz, rz));
                    var m = p + new Vector3(r.Azar(-0.3f, 0.3f), largo * r.Azar(0.6f, 1f), r.Azar(-0.3f, 0.3f));
                    c.Tubo(Hierro, new[] { p, m, m + new Vector3(r.Azar(-0.5f, 0.5f), r.Azar(-0.1f, 0.3f), r.Azar(-0.4f, 0.4f)) }, 0.025f, 5);
                }
        }
    }
}
