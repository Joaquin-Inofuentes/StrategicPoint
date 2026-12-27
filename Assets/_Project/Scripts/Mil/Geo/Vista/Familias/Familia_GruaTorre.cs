using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Grúas de obra. E: tipo (martillo|plana|abatible|automontante|camion|oruga|derrick|portuaria|columna|trepadora)
    [FamiliaMil("grua_torre", "industrial")]
    public sealed class Familia_GruaTorre : IFamiliaGeo
    {
        ConstructorGeo c;
        string pint, herraje, peso, vidrio = "vidrio";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Viga reticulada de sección rectangular entre a y b (medio ancho w, afinable en la punta).
        void Celosia(Vector3 a, Vector3 b, float w, int n, float radio = 0.07f, float afinar = 1f)
        {
            var dir = (b - a).normalized;
            var u = Vector3.Cross(dir, Mathf.Abs(dir.z) > 0.9f ? Vector3.up : Vector3.forward).normalized;
            var v = Vector3.Cross(dir, u).normalized;
            var q = new[] { u + v, -u + v, -u - v, u - v };
            for (int i = 0; i < 4; i++) c.Tubo(pint, new[] { a + q[i] * w, b + q[i] * w * afinar }, radio, 4);
            using (c.Detalle())
                for (int i = 0; i < 4; i++)
                {
                    var z = new Vector3[n + 1];
                    for (int k = 0; k <= n; k++) { float t = k / (float)n; z[k] = Vector3.Lerp(a, b, t) + q[(i + k % 2) % 4] * w * Mathf.Lerp(1f, afinar, t); }
                    c.Tubo(pint, z, radio * 0.55f, 4);
                }
            c.Caja(pint, a, Abs(u) * w * 2f + Abs(v) * w * 2f + Abs(dir) * 0.14f, 0.02f);
            c.Caja(pint, b, Abs(u) * w * 2f * afinar + Abs(v) * w * 2f * afinar + Abs(dir) * 0.14f, 0.02f);
        }
        static Vector3 Abs(Vector3 p) => new Vector3(Mathf.Abs(p.x), Mathf.Abs(p.y), Mathf.Abs(p.z));
        void Cable(Vector3 a, Vector3 b, float r = 0.035f) => c.Tubo(herraje, new[] { a, b }, r, 4);

        void Gancho(Vector3 punta, float bajada)
        {
            var g = punta + V(0f, -bajada, 0f);
            Cable(punta, g);
            c.Caja(pint, g, V(0.4f, 0.5f, 0.3f), 0.08f);
            c.Toro(herraje, g + V(0f, -0.42f, 0f), 0.2f, 0.06f, V(90f, 0f, 0f), 12, 5, 290f);
        }

        void Cabina(Vector3 p)
        {
            c.Caja(pint, p, V(1.3f, 1.45f, 1.1f), 0.14f);
            c.Caja(vidrio, p + V(0.06f, 0.18f, 0f), V(1.26f, 0.75f, 1.14f), 0.08f);
        }

        void Zapata(float lado) { c.Caja(peso, V(0f, 0.3f, 0f), V(lado, 0.6f, lado), 0.08f); c.Caja(herraje, V(0f, 0.7f, 0f), V(lado * 0.55f, 0.2f, lado * 0.55f), 0.03f); }

        void Contrapeso(Vector3 p, int n, Vector3 tam)
        {
            for (int i = 0; i < n; i++) c.Caja(peso, p + V(i * (tam.x + 0.06f), 0f, 0f), tam, 0.07f);
        }

        void Rueda(Vector3 p, float r)
        {
            c.Cilindro("goma", p, r, 0.45f, V(90f, 0f, 0f), 14, 0.08f);
            using (c.Detalle()) c.Cilindro(herraje, p, r * 0.45f, 0.5f, V(90f, 0f, 0f), 10);
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            pint = c.Mat("m1", "pintura_amarilla"); herraje = c.Mat("m2", "acero_oscuro"); peso = c.Mat("m3", "hormigon");
            string tipo = f.S("tipo", "martillo");
            if (tipo == "martillo")
            {
                Zapata(4f);
                Celosia(V(0f, 0.7f, 0f), V(0f, 19f, 0f), 0.7f, 14);
                c.Cilindro(herraje, V(0f, 19.2f, 0f), 0.95f, 0.45f, default, 16);
                Celosia(V(0.6f, 19.9f, 0f), V(19f, 19.9f, 0f), 0.45f, 16, 0.06f, 0.7f);
                Celosia(V(-0.6f, 19.9f, 0f), V(-7f, 19.9f, 0f), 0.5f, 5);
                Celosia(V(0f, 19.4f, 0f), V(0f, 23.5f, 0f), 0.6f, 3, 0.07f, 0.15f);
                Cable(V(0f, 23.5f, 0f), V(13f, 20.3f, 0f)); Cable(V(0f, 23.5f, 0f), V(-6.6f, 20.3f, 0f));
                Contrapeso(V(-6.8f, 19.1f, 0f), 3, V(0.55f, 1.6f, 1.4f));
                Cabina(V(1.35f, 18.6f, 0f));
                c.Caja(herraje, V(12f, 19.3f, 0f), V(0.8f, 0.25f, 1f), 0.04f);
                Gancho(V(12f, 19.3f, 0f), 8f);
                c.ColisionCaja(V(0f, 10f, 0f), V(1.6f, 20f, 1.6f)); c.ColisionCaja(V(0f, 0.4f, 0f), V(4f, 0.8f, 4f));
            }
            else if (tipo == "plana")
            {
                Zapata(3.4f);
                Celosia(V(0f, 0.7f, 0f), V(0f, 13f, 0f), 0.65f, 9);
                c.Caja(herraje, V(0f, 13.25f, 0f), V(1.8f, 0.5f, 1.8f), 0.1f);
                Celosia(V(0f, 14.1f, 0f), V(22f, 14.1f, 0f), 0.6f, 18, 0.07f, 0.55f);
                Celosia(V(0f, 14.1f, 0f), V(-8f, 14.1f, 0f), 0.6f, 6);
                Contrapeso(V(-7.8f, 13.3f, 0f), 4, V(0.5f, 1.1f, 1.6f));
                Cabina(V(1.4f, 12.6f, 0f));
                c.Caja(herraje, V(17f, 13.55f, 0f), V(0.8f, 0.25f, 1f), 0.04f);
                Gancho(V(17f, 13.5f, 0f), 6f);
                c.ColisionCaja(V(0f, 7f, 0f), V(1.5f, 14f, 1.5f)); c.ColisionCaja(V(0f, 0.4f, 0f), V(3.4f, 0.8f, 3.4f));
            }
            else if (tipo == "abatible")
            {
                Zapata(4f);
                Celosia(V(0f, 0.7f, 0f), V(0f, 14f, 0f), 0.75f, 9);
                c.Cilindro(herraje, V(0f, 14.2f, 0f), 1f, 0.45f, default, 16);
                c.Caja(pint, V(-1.6f, 14.8f, 0f), V(5f, 0.6f, 2f), 0.1f);
                c.Caja(pint, V(-2.3f, 15.8f, 0f), V(2.4f, 1.5f, 1.8f), 0.18f);
                Contrapeso(V(-4.5f, 15.8f, 0f), 2, V(0.6f, 1.8f, 2f));
                var pie = V(0.8f, 15.2f, 0f); var punta = V(11f, 31f, 0f);
                Celosia(pie, punta, 0.45f, 16, 0.07f, 0.6f);
                var alto = V(-2.4f, 20.5f, 0f);
                Celosia(V(-0.4f, 15f, 0f), alto, 0.2f, 4, 0.06f);
                Cable(alto, punta); Cable(alto, V(-4.2f, 16.5f, 0f));
                Cabina(V(1.2f, 14.1f, 1.2f));
                Gancho(punta, 14f);
                c.ColisionCaja(V(0f, 7.5f, 0f), V(1.7f, 15f, 1.7f)); c.ColisionCaja(V(-1.8f, 15.5f, 0f), V(6f, 2.4f, 2f));
            }
            else if (tipo == "automontante")
            {
                c.Caja(pint, V(0f, 0.75f, 0f), V(3.6f, 0.45f, 2.2f), 0.08f);
                for (int i = 0; i < 4; i++)
                {
                    var d = V((i & 1) == 0 ? -1f : 1f, 0f, i < 2 ? -1f : 1f);
                    c.Tubo(pint, new[] { V(d.x * 1.5f, 0.75f, d.z), V(d.x * 2.7f, 0.65f, d.z * 2.2f) }, 0.13f, 6);
                    c.Cilindro(herraje, V(d.x * 2.7f, 0.35f, d.z * 2.2f), 0.09f, 0.7f, default, 8);
                    c.Cilindro(herraje, V(d.x * 2.7f, 0.06f, d.z * 2.2f), 0.35f, 0.12f, default, 12);
                }
                c.Cilindro(herraje, V(0f, 1.1f, 0f), 1f, 0.3f, default, 16);
                Contrapeso(V(-2.2f, 1.7f, 0f), 2, V(0.55f, 1.2f, 2f));
                c.Caja(pint, V(-0.6f, 1.7f, 0f), V(1.6f, 1f, 1.5f), 0.14f);
                Celosia(V(0.3f, 1.2f, 0f), V(0.3f, 12f, 0f), 0.38f, 9, 0.06f);
                Celosia(V(0.3f, 12f, 0f), V(13.5f, 12f, 0f), 0.28f, 12, 0.05f, 0.7f);
                var mastil = V(-1.9f, 13.6f, 0f);
                Cable(V(0.3f, 12.2f, 0f), mastil, 0.09f); Cable(mastil, V(9f, 12.3f, 0f)); Cable(mastil, V(-2f, 2.3f, 0f), 0.05f);
                Gancho(V(11f, 11.7f, 0f), 5.5f);
                c.ColisionCaja(V(-0.4f, 1.3f, 0f), V(4.4f, 2.6f, 2.4f)); c.ColisionCaja(V(0.3f, 7f, 0f), V(0.9f, 10f, 0.9f));
            }
            else if (tipo == "camion")
            {
                c.Caja(herraje, V(0f, 1.05f, 0f), V(9f, 0.4f, 1.9f), 0.08f);
                for (int i = 0; i < 4; i++) for (int s = -1; s <= 1; s += 2) Rueda(V(new[] { -3.5f, -2.1f, 1.7f, 3.4f }[i], 0.62f, s * 1.15f), 0.62f);
                c.Caja(pint, V(3.8f, 2.05f, 0f), V(1.9f, 1.7f, 2.4f), 0.3f);
                c.Caja(vidrio, V(4.15f, 2.35f, 0f), V(1.26f, 0.7f, 2.44f), 0.12f);
                for (int i = -1; i <= 1; i += 2) for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(herraje, V(i * 3f - 0.4f, 0.95f, s * 1.6f), V(0.3f, 0.25f, 1.5f), 0.04f);
                    c.Cilindro(herraje, V(i * 3f - 0.4f, 0.5f, s * 2.3f), 0.1f, 1f, default, 8);
                    c.Cilindro(pint, V(i * 3f - 0.4f, 0.07f, s * 2.3f), 0.4f, 0.14f, default, 12);
                }
                c.Cilindro(herraje, V(-1.6f, 1.45f, 0f), 1f, 0.45f, default, 16);
                c.Caja(pint, V(-2.6f, 2.2f, 0f), V(2.4f, 1.1f, 2.2f), 0.25f);
                Cabina(V(-1f, 2.4f, 1.15f));
                var a = V(-3f, 2.9f, 0f); var dir = V(0.82f, 0.57f, 0f).normalized;
                var giro = V(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
                c.Caja(pint, a + dir * 3.5f, V(7f, 0.75f, 0.7f), 0.12f, giro);
                c.Caja(pint, a + dir * 8.4f, V(4f, 0.58f, 0.54f), 0.1f, giro);
                c.Caja(pint, a + dir * 11.6f, V(3f, 0.42f, 0.4f), 0.08f, giro);
                Cable(V(-1f, 1.6f, 0f), a + dir * 3.8f, 0.16f);
                Gancho(a + dir * 13f, 6f);
                c.ColisionCaja(V(0f, 1.6f, 0f), V(9.6f, 3f, 2.6f));
            }
            else if (tipo == "oruga")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.CajaRedonda(herraje, V(0f, 0.6f, s * 1.7f), V(6.4f, 1.2f, 0.9f), 0.55f);
                    for (int i = -2; i <= 2; i++) c.Cilindro(peso, V(i * 1.3f, 0.6f, s * 2.12f), 0.38f, 0.12f, V(90f, 0f, 0f), 12);
                }
                c.Caja(herraje, V(0f, 0.95f, 0f), V(3f, 0.5f, 2.6f), 0.08f);
                c.Caja(pint, V(-0.9f, 2.05f, 0f), V(5f, 1.7f, 2.8f), 0.35f);
                Contrapeso(V(-4.3f, 2.1f, 0f), 2, V(0.6f, 1.8f, 3f));
                Cabina(V(2f, 2f, 1.1f));
                var pie = V(1.7f, 2.4f, -0.2f); var punta = V(10f, 22f, -0.2f);
                Celosia(pie, punta, 0.55f, 18, 0.08f, 0.45f);
                var mast = V(-2.6f, 8f, 0f);
                Cable(V(-1.4f, 2.8f, 0.9f), mast, 0.11f); Cable(V(-1.4f, 2.8f, -0.9f), mast, 0.11f);
                Cable(mast, punta); Cable(mast, V(-4f, 2.9f, 0f));
                Gancho(punta, 13f);
                c.ColisionCaja(V(-0.5f, 1.5f, 0f), V(7.4f, 3f, 4.4f));
            }
            else if (tipo == "derrick")
            {
                c.Cilindro(peso, V(0f, 0.25f, 0f), 1.2f, 0.5f, default, 16);
                Celosia(V(0f, 0.5f, 0f), V(0f, 12f, 0f), 0.35f, 9, 0.06f);
                for (int s = -1; s <= 1; s += 2)
                {
                    var p = V(-7f, 0.35f, s * 6f);
                    c.Tubo(pint, new[] { p, V(0f, 11.8f, 0f) }, 0.16f, 6);
                    c.Tubo(pint, new[] { p, V(0f, 0.55f, 0f) }, 0.2f, 6);
                    Contrapeso(p + V(-0.4f, 0f, 0f), 2, V(0.5f, 0.7f, 1.1f));
                }
                var punta = V(10.5f, 8.5f, 0f);
                Celosia(V(0.5f, 1f, 0f), punta, 0.28f, 12, 0.05f, 0.6f);
                Cable(V(0f, 12f, 0f), punta);
                c.Cilindro(herraje, V(-1f, 0.7f, 0f), 0.4f, 1.1f, V(90f, 0f, 0f), 12);
                c.Caja(herraje, V(-1f, 0.2f, 0f), V(0.9f, 0.4f, 1.2f), 0.05f);
                c.Toro(herraje, V(0f, 0.55f, 0f), 0.9f, 0.12f, default, 16, 5);
                Gancho(punta, 5f);
                c.ColisionCaja(V(0f, 6f, 0f), V(1f, 12f, 1f));
            }
            else if (tipo == "portuaria")
            {
                // Pórtico de cuatro patas sobre rieles con grúa giratoria encima.
                for (int i = 0; i < 4; i++)
                {
                    float x = (i & 1) == 0 ? -1f : 1f, z = i < 2 ? -1f : 1f;
                    c.Tubo(pint, new[] { V(x * 3.6f, 0.7f, z * 3f), V(x * 2f, 6.5f, z * 1.8f) }, 0.3f, 8);
                    c.Caja(herraje, V(x * 3.6f, 0.5f, z * 3f), V(1.5f, 0.5f, 0.6f), 0.1f);
                    for (int k = -1; k <= 1; k += 2) c.Cilindro(herraje, V(x * 3.6f + k * 0.45f, 0.28f, z * 3f), 0.28f, 0.3f, V(90f, 0f, 0f), 10);
                }
                c.Caja(pint, V(0f, 6.8f, 0f), V(4.8f, 0.8f, 4.4f), 0.15f);
                c.Cilindro(herraje, V(0f, 7.7f, 0f), 1.5f, 1f, default, 18);
                c.Caja(pint, V(-0.8f, 9.7f, 0f), V(4.6f, 3f, 3f), 0.4f);
                Contrapeso(V(-3.7f, 9f, 0f), 1, V(1.2f, 1.6f, 3.1f));
                Cabina(V(1.9f, 9.3f, 1f));
                var punta = V(13f, 17f, -0.4f); var cima = V(-0.8f, 16f, -0.4f);
                Celosia(V(1.6f, 10.4f, -0.4f), punta, 0.5f, 12, 0.09f, 0.5f);
                Celosia(V(-0.8f, 11.1f, -0.4f), cima, 0.5f, 4, 0.09f, 0.3f);
                Cable(cima, punta, 0.06f); Cable(cima, V(-3f, 11f, -0.4f), 0.06f);
                Gancho(punta, 7f);
                c.ColisionCaja(V(0f, 9f, 0f), V(5f, 5f, 4.4f)); c.ColisionCaja(V(-3f, 3f, 0f), V(1.6f, 6f, 6f)); c.ColisionCaja(V(3f, 3f, 0f), V(1.6f, 6f, 6f));
            }
            else if (tipo == "columna")
            {
                c.Caja(peso, V(0f, 0.2f, 0f), V(1.8f, 0.4f, 1.8f), 0.07f);
                c.Cilindro(pint, V(0f, 2.9f, 0f), 0.35f, 5.2f, default, 14);
                for (int i = 0; i < 4; i++) { var d = G.Eje(Vector3.up, i * 90f + 45f) * Vector3.forward; c.Tubo(pint, new[] { d * 0.8f + V(0f, 0.4f, 0f), d * 0.3f + V(0f, 1.3f, 0f) }, 0.08f, 6); }
                c.Cilindro(herraje, V(0f, 5.5f, 0f), 0.46f, 0.5f, default, 14);
                c.Caja(pint, V(3f, 5.6f, 0f), V(6.2f, 0.12f, 0.45f), 0.02f);
                c.Caja(pint, V(3f, 5.9f, 0f), V(6.2f, 0.55f, 0.12f), 0.02f);
                c.Caja(pint, V(3f, 6.2f, 0f), V(6.2f, 0.12f, 0.45f), 0.02f);
                c.Cilindro(pint, V(0f, 6.4f, 0f), 0.2f, 1.4f, default, 10);
                Cable(V(0f, 7.05f, 0f), V(4.8f, 6.25f, 0f), 0.05f);
                c.Caja(herraje, V(4.2f, 5.35f, 0f), V(0.6f, 0.4f, 0.55f), 0.08f);
                Gancho(V(4.2f, 5.2f, 0f), 2.4f);
                using (c.Detalle()) { c.Tubo(herraje, new[] { V(4.5f, 5.3f, 0.3f), V(4.6f, 2f, 0.4f) }, 0.02f, 4); c.Caja(peso, V(4.6f, 1.85f, 0.4f), V(0.18f, 0.35f, 0.12f), 0.03f); }
                c.ColisionCapsula(V(0f, 3f, 0f), 0.45f, 6f);
            }
            else // trepadora: sobre un núcleo de hormigón en construcción
            {
                for (int i = 0; i < 6; i++)
                {
                    c.Caja(peso, V(-3f, 1.45f + i * 2.9f, 0f), V(4.2f, 2.88f, 4.2f), 0.08f);
                    using (c.Detalle()) c.Caja(herraje, V(-3f, 1.3f + i * 2.9f, 2.1f), V(1.1f, 1.8f, 0.1f), 0.02f);
                }
                for (int i = 0; i < 4; i++) using (c.Detalle()) c.Tubo(herraje, new[] { V(-4.6f + i * 1.05f, 17f, 1.7f), V(-4.6f + i * 1.05f, 18.6f, 1.7f) }, 0.04f, 4);
                c.Caja(pint, V(-3f, 14.6f, 0f), V(4.9f, 0.25f, 4.9f), 0.04f);
                Celosia(V(-2f, 17.4f, -0.5f), V(-2f, 24f, -0.5f), 0.6f, 5);
                c.Cilindro(herraje, V(-2f, 24.2f, -0.5f), 0.85f, 0.4f, default, 16);
                Celosia(V(-2f, 24.8f, -0.5f), V(10f, 24.8f, -0.5f), 0.4f, 11, 0.06f, 0.7f);
                Celosia(V(-2f, 24.8f, -0.5f), V(-8f, 24.8f, -0.5f), 0.4f, 5);
                Celosia(V(-2f, 24.4f, -0.5f), V(-2f, 27.5f, -0.5f), 0.45f, 3, 0.06f, 0.15f);
                Cable(V(-2f, 27.5f, -0.5f), V(6f, 25.2f, -0.5f)); Cable(V(-2f, 27.5f, -0.5f), V(-7.5f, 25.2f, -0.5f));
                Contrapeso(V(-7.8f, 24f, -0.5f), 3, V(0.5f, 1.4f, 1.2f));
                Cabina(V(-0.8f, 23.6f, -0.5f));
                Gancho(V(8f, 24.4f, -0.5f), 12f);
                c.ColisionCaja(V(-3f, 8.7f, 0f), V(4.2f, 17.4f, 4.2f));
            }
        }
    }
}
