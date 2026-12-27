using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Refugios de transporte. E: tipo
    [FamiliaMil("parada_colectivo", "mobiliario")]
    public sealed class Familia_ParadaColectivo : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "plano");
            string techo = c.Mat("m1", "pintura_azul"), hierro = "acero_oscuro";
            float a = f.Ancho, h = f.Alto, z = f.Fondo;

            void Poste(float x, float zz, float alto, float r = 0.05f) => c.Cilindro(hierro, new Vector3(x, alto * 0.5f, zz), r, alto, default, 8);
            void Banco(float x, float zz, float largo)
            {
                c.Caja("madera", new Vector3(x, 0.48f, zz), new Vector3(largo, 0.07f, 0.36f), 0.015f);
                for (int s = -1; s <= 1; s += 2) c.Tubo(hierro, new[] { new Vector3(x + s * largo * 0.38f, 0f, zz), new Vector3(x + s * largo * 0.38f, 0.47f, zz) }, 0.04f, 6);
            }
            void Cartel(float x, float zz, float alto)
            {
                Poste(x, zz, alto, 0.035f);
                c.Cilindro(techo, new Vector3(x, alto, zz), 0.24f, 0.06f, new Vector3(90f, 0f, 0f), 12);
                using (c.Detalle()) c.Caja(hierro, new Vector3(x, alto - 0.5f, zz), new Vector3(0.34f, 0.44f, 0.04f), 0.008f);
            }
            void Paño(Vector3 p, Vector3 tam)
            {
                c.Caja("vidrio", p, tam, 0.006f);
                bool enX = tam.x > tam.z;
                c.Caja(hierro, p + Vector3.up * tam.y * 0.5f, new Vector3(enX ? tam.x : 0.05f, 0.05f, enX ? 0.05f : tam.z), 0.008f);
            }

            if (tipo == "plano")
            {
                for (int s = -1; s <= 1; s += 2) { Poste(s * a * 0.46f, -z * 0.42f, h); Poste(s * a * 0.15f, -z * 0.42f, h); }
                c.Caja(techo, new Vector3(0f, h, 0f), new Vector3(a, 0.12f, z), 0.03f, new Vector3(-4f, 0f, 0f));
                Paño(new Vector3(0f, h * 0.55f, -z * 0.42f), new Vector3(a * 0.92f, h * 0.65f, 0.02f));
                Banco(0f, -z * 0.18f, a * 0.65f);
            }
            else if (tipo == "curvo")
            {
                var perfil = new Vector2[18];
                for (int i = 0; i < 9; i++)
                {
                    float t = i / 8f * Mathf.PI;
                    perfil[i] = new Vector2(Mathf.Cos(t) * z * 0.55f, Mathf.Sin(t) * h * 0.18f);
                    perfil[17 - i] = new Vector2(Mathf.Cos(t) * z * 0.5f, Mathf.Sin(t) * h * 0.18f - 0.07f);
                }
                c.Extrusion(techo, new Vector3(0f, h * 0.82f, 0f), perfil, a, new Vector3(0f, 90f, 0f), 0.01f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Poste(s * a * 0.46f, -z * 0.45f, h * 0.83f); Poste(s * a * 0.46f, z * 0.3f, h * 0.9f);
                    c.Tubo(hierro, new[] { new Vector3(s * a * 0.46f, h * 0.82f, -z * 0.47f), new Vector3(s * a * 0.46f, h * 0.82f, z * 0.45f) }, 0.04f, 6);
                    c.Caja("vidrio", new Vector3(s * a * 0.46f, h * 0.45f, -z * 0.08f), new Vector3(0.02f, h * 0.6f, z * 0.72f), 0.006f);
                }
                Paño(new Vector3(0f, h * 0.45f, -z * 0.45f), new Vector3(a * 0.9f, h * 0.6f, 0.02f));
                Banco(0f, -z * 0.2f, a * 0.6f);
            }
            else if (tipo == "poste")
            {
                c.Cilindro(hierro, new Vector3(0f, 0.06f, 0f), 0.2f, 0.12f, default, 12);
                Poste(0f, 0f, h, 0.045f);
                c.Cilindro("pintura_blanca", new Vector3(0f, h, 0f), a * 0.5f, 0.07f, new Vector3(90f, 0f, 0f), 18);
                c.Toro(hierro, new Vector3(0f, h, 0f), a * 0.5f, 0.025f, new Vector3(90f, 0f, 0f), 20, 6);
                c.Caja(techo, new Vector3(0f, h * 0.68f, 0.03f), new Vector3(a * 0.75f, h * 0.2f, 0.07f), 0.015f);
                c.Caja("pintura_blanca", new Vector3(0f, h * 0.68f, 0.07f), new Vector3(a * 0.6f, h * 0.15f, 0.02f), 0.004f);
                using (c.Detalle()) c.Caja(hierro, new Vector3(0f, h * 0.38f, 0.07f), new Vector3(0.16f, 0.22f, 0.12f), 0.02f);
            }
            else if (tipo == "voladizo")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(hierro, new Vector3(s * a * 0.3f, h * 0.5f, -z * 0.4f), new Vector3(0.12f, h, 0.16f), 0.02f);
                    c.Tubo(hierro, new[] { new Vector3(s * a * 0.3f, h * 0.72f, -z * 0.4f), new Vector3(s * a * 0.3f, h * 0.98f, z * 0.25f) }, 0.035f, 6);
                    c.Caja(hierro, new Vector3(s * a * 0.3f, 0.05f, -z * 0.4f), new Vector3(0.36f, 0.1f, 0.4f));
                }
                c.Caja(techo, new Vector3(0f, h + 0.06f, z * 0.02f), new Vector3(a, 0.09f, z * 1.02f), 0.025f, new Vector3(-9f, 0f, 0f));
                Banco(0f, -z * 0.22f, a * 0.55f);
                using (c.Detalle()) c.Caja("madera", new Vector3(0f, h * 0.6f, -z * 0.4f), new Vector3(a * 0.62f, h * 0.3f, 0.04f), 0.008f);
            }
            else if (tipo == "publicidad")
            {
                for (int i = 0; i < 4; i++) Poste(-a * 0.48f + i * a * 0.28f, -z * 0.42f, h);
                Poste(-a * 0.48f, z * 0.38f, h);
                c.Caja(techo, new Vector3(-a * 0.04f, h + 0.08f, 0f), new Vector3(a * 0.96f, 0.22f, z), 0.04f);
                Paño(new Vector3(-a * 0.06f, h * 0.52f, -z * 0.42f), new Vector3(a * 0.84f, h * 0.65f, 0.02f));
                c.Caja(hierro, new Vector3(a * 0.42f, h * 0.52f, 0f), new Vector3(0.16f, h * 0.86f, z * 0.85f), 0.025f);
                c.Caja("luz_ambar", new Vector3(a * 0.42f, h * 0.52f, 0f), new Vector3(0.19f, h * 0.68f, z * 0.68f), 0.01f);
                for (int s = -1; s <= 1; s += 2) Poste(a * 0.42f, s * z * 0.3f, h * 0.1f);
                for (int i = 0; i < 2; i++)
                {
                    float x = i == 0 ? -a * 0.3f : a * 0.1f;
                    c.Caja(hierro, new Vector3(x, 0.48f, -z * 0.18f), new Vector3(a * 0.26f, 0.07f, 0.36f), 0.015f);
                    c.Tubo(hierro, new[] { new Vector3(x, 0f, -z * 0.18f), new Vector3(x, 0.47f, -z * 0.18f) }, 0.05f, 6);
                }
            }
            else if (tipo == "garita")
            {
                string muro = c.Mat("m2", "hormigon");
                c.Caja(muro, new Vector3(0f, 0.06f, 0f), new Vector3(a, 0.12f, z), 0.02f);
                c.Caja(muro, new Vector3(0f, h * 0.4f, -z * 0.43f), new Vector3(a * 0.94f, h * 0.8f, 0.18f), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(muro, new Vector3(s * a * 0.45f, h * 0.4f, -z * 0.29f), new Vector3(0.18f, h * 0.8f, z * 0.3f), 0.02f);
                    c.Caja(muro, new Vector3(s * a * 0.45f, h * 0.4f, z * 0.33f), new Vector3(0.2f, h * 0.8f, 0.2f), 0.02f);
                    c.Caja(muro, new Vector3(s * a * 0.45f, h * 0.76f, 0f), new Vector3(0.18f, h * 0.1f, z * 0.8f), 0.015f);
                }
                c.Extrusion(techo, new Vector3(0f, h * 0.79f, 0f), new[] { new Vector2(-z * 0.6f, 0f), new Vector2(z * 0.6f, 0f), new Vector2(0f, h * 0.24f) }, a * 1.06f, new Vector3(0f, 90f, 0f), 0.03f);
                Banco(0f, -z * 0.22f, a * 0.65f);
            }
            else if (tipo == "dosaguas")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int t = -1; t <= 1; t += 2)
                    {
                        c.Caja("madera_oscura", new Vector3(s * a * 0.42f, h * 0.36f, t * z * 0.3f), new Vector3(0.14f, h * 0.72f, 0.14f), 0.02f);
                        c.Caja(techo, new Vector3(0f, h * 0.83f, t * z * 0.27f), new Vector3(a, 0.08f, z * 0.66f), 0.015f, new Vector3(t * 30f, 0f, 0f));
                    }
                    c.Tubo("madera_oscura", new[] { new Vector3(s * a * 0.42f, h * 0.7f, -z * 0.3f), new Vector3(s * a * 0.42f, h * 0.96f, 0f), new Vector3(s * a * 0.42f, h * 0.7f, z * 0.3f) }, 0.05f, 6);
                }
                c.Caja("madera_oscura", new Vector3(0f, h * 0.96f, 0f), new Vector3(a * 1.02f, 0.11f, 0.11f), 0.02f);
                for (int i = 0; i < 2; i++) c.Caja("madera", new Vector3(0f, h * (0.34f + 0.16f * i), -z * 0.3f), new Vector3(a * 0.86f, h * 0.11f, 0.05f), 0.01f);
                Banco(0f, -z * 0.14f, a * 0.62f);
            }
            else if (tipo == "mariposa")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Poste(s * a * 0.22f, 0f, h * 0.8f, 0.09f);
                    c.Caja(techo, new Vector3(0f, h * 0.89f, s * z * 0.25f), new Vector3(a, 0.08f, z * 0.54f), 0.02f, new Vector3(-s * 22f, 0f, 0f));
                    c.Tubo(hierro, new[] { new Vector3(s * a * 0.22f, h * 0.55f, -z * 0.3f), new Vector3(s * a * 0.22f, h * 0.78f, 0f), new Vector3(s * a * 0.22f, h * 0.55f, z * 0.3f) }, 0.03f, 6);
                    c.Tubo(hierro, new[] { new Vector3(s * a * 0.22f, h * 0.55f, -z * 0.3f), new Vector3(s * a * 0.22f, h * 0.92f, -z * 0.35f) }, 0.025f, 6);
                    c.Tubo(hierro, new[] { new Vector3(s * a * 0.22f, h * 0.55f, z * 0.3f), new Vector3(s * a * 0.22f, h * 0.92f, z * 0.35f) }, 0.025f, 6);
                    Banco(0f, s * 0.3f, a * 0.6f);
                }
                c.Caja(hierro, new Vector3(0f, h * 0.79f, 0f), new Vector3(a * 0.94f, 0.1f, 0.18f));
            }
            else if (tipo == "anden")
            {
                float y = 0.34f;
                c.Caja("hormigon", new Vector3(-a * 0.08f, y * 0.5f, 0f), new Vector3(a * 0.84f, y, z), 0.03f);
                c.Extrusion("hormigon", default, new[] { new Vector2(a * 0.33f, 0f), new Vector2(a * 0.5f, 0f), new Vector2(a * 0.33f, y) }, z, default, 0.01f);
                c.Caja("pintura_amarilla", new Vector3(-a * 0.08f, y, z * 0.45f), new Vector3(a * 0.83f, 0.04f, 0.14f), 0.008f);
                for (int i = 0; i < 6; i++)
                {
                    float x = -a * 0.48f + i * a * 0.16f;
                    c.Tubo(hierro, new[] { new Vector3(x, y, -z * 0.45f), new Vector3(x, y + 1.0f, -z * 0.45f) }, 0.03f, 6);
                }
                for (int i = 1; i <= 2; i++) c.Tubo("pintura_amarilla", new[] { new Vector3(-a * 0.48f, y + 0.5f * i, -z * 0.45f), new Vector3(a * 0.32f, y + 0.5f * i, -z * 0.45f) }, 0.035f, 6);
                for (int s = -1; s <= 1; s += 2) Poste(-a * 0.2f + s * a * 0.18f, -z * 0.25f, h);
                c.Caja(techo, new Vector3(-a * 0.2f, h, 0f), new Vector3(a * 0.5f, 0.1f, z * 0.9f), 0.025f);
                Cartel(a * 0.26f, 0f, h * 0.9f);
                c.ColisionCaja(new Vector3(-a * 0.08f, y * 0.5f, 0f), new Vector3(a * 0.84f, y, z));
            }
            else // tunel: bóveda hasta el suelo
            {
                float r = z * 0.5f;
                int n = 5;
                for (int i = 0; i < n; i++)
                {
                    float x = -a * 0.5f + 0.06f + i * (a - 0.12f) / (n - 1);
                    using (c.Grupo(new Vector3(x, 0f, 0f))) c.Arco(hierro, default, z - 0.16f, h - 0.1f, 0.08f, 0.1f, new Vector3(0f, 90f, 0f), 10);
                }
                var g = new Vector3[2, 7];
                for (int k = 0; k < 7; k++)
                {
                    float t = Mathf.Lerp(20f, 125f, k / 6f) * Mathf.Deg2Rad;
                    for (int i = 0; i < 2; i++) g[i, k] = new Vector3((i - 0.5f) * a, Mathf.Sin(t) * (h - 0.01f), -Mathf.Cos(t) * (r - 0.01f));
                }
                c.Lamina(techo, g);
                Banco(0f, -r * 0.45f, a * 0.7f);
                c.Caja("hormigon", new Vector3(0f, 0.03f, 0f), new Vector3(a, 0.06f, z), 0.01f);
            }
            if (tipo == "plano" || tipo == "voladizo" || tipo == "curvo") Cartel(a * 0.58f, z * 0.2f, h * (tipo == "curvo" ? 0.95f : 0.85f));
        }
    }
}
