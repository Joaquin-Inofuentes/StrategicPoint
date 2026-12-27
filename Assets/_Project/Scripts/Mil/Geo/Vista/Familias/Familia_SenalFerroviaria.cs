using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Señalización y agua ferroviaria. E: tipo (semaforo|portico|brazo|enano|barrera|barrera_doble|tanque_madera|tanque_torre|grua_agua|cruz)
    [FamiliaMil("senal_ferroviaria", "vial")]
    public sealed class Familia_SenalFerroviaria : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "semaforo");
            string hormi = c.Mat("m1", "hormigon"), met = c.Mat("m2", "acero_oscuro"), pint = c.Mat("m3", "pintura_blanca"), luz = c.Mat("m4", "luz_roja");
            float alto = f.Alto;

            void Bx(string mat, Vector3 pos, Vector3 tam, Vector3 giro = default) => c.Pieza(MallasMil.BiselRedondo(tam, 0f, 0), mat, pos, giro);
            // Cabezal de luces mirando a +Z, con viseras; 'encendida' marca la lámpara prendida.
            void Cabezal(Vector3 p, int n, int encendida)
            {
                float hh = n * 0.34f + 0.12f;
                c.CajaRedonda(met, p, new Vector3(0.46f, hh, 0.3f), 0.1f);
                for (int i = 0; i < n; i++)
                {
                    var q = p + new Vector3(0f, hh * 0.5f - 0.23f - i * 0.34f, 0.15f);
                    c.Cilindro(i == encendida ? luz : pint, q, 0.11f, 0.05f, new Vector3(90f, 0f, 0f), 10);
                    using (c.Detalle()) c.Toro(met, q + new Vector3(0f, 0f, 0.08f), 0.13f, 0.025f, new Vector3(90f, 0f, 0f), 12, 4, 200f);
                }
            }
            void EscaleraGato(Vector3 pie, float h)
            {
                using (c.Detalle())
                {
                    for (int s = -1; s <= 1; s += 2) c.Tubo(met, new[] { pie + new Vector3(s * 0.19f, 0f, 0f), pie + new Vector3(s * 0.19f, h, 0f) }, 0.022f, 5);
                    int n = Mathf.RoundToInt(h / 0.35f);
                    for (int i = 1; i < n; i++) Bx(met, pie + new Vector3(0f, i * h / n, 0f), new Vector3(0.38f, 0.025f, 0.025f));
                }
            }
            void Base(Vector3 p, float lado) => c.Caja(tipo == "brazo" || tipo == "barrera" || tipo == "barrera_doble" || tipo == "cruz" || tipo == "grua_agua" ? met : hormi, p + Vector3.up * 0.15f, new Vector3(lado, 0.3f, lado), 0.05f);

            if (tipo == "semaforo")
            {
                Base(Vector3.zero, 0.8f);
                c.Tronco(pint, new Vector3(0f, alto * 0.5f, 0f), 0.13f, 0.09f, alto - 0.1f, default, 12);
                Cabezal(new Vector3(0f, alto - 0.7f, 0.14f), 3, 0);
                EscaleraGato(new Vector3(0f, 0.25f, -0.3f), alto - 1.4f);
                Bx(met, new Vector3(0f, alto - 1.4f, -0.22f), new Vector3(0.6f, 0.06f, 0.4f));
                c.Cupula(met, new Vector3(0f, alto - 0.06f, 0f), 0.11f, 0.12f, default, 10);
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), 0.25f, alto);
            }
            else if (tipo == "portico")
            {
                float luzp = f.Ancho - 0.9f, x = luzp * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    Base(new Vector3(s * x, 0f, 0f), 0.9f);
                    for (int k = -1; k <= 1; k += 2) c.Tubo(met, new[] { new Vector3(s * x + k * 0.28f, 0.2f, 0f), new Vector3(s * x + k * 0.14f, alto, 0f) }, 0.07f, 8);
                    for (int i = 1; i < 6; i++)
                    {
                        float y = i * alto / 6f;
                        c.Tubo(met, new[] { new Vector3(s * x - 0.26f, y, 0f), new Vector3(s * x + 0.26f - 0.04f * i, y + alto / 8f, 0f) }, 0.03f, 4);
                    }
                    c.ColisionCaja(new Vector3(s * x, alto * 0.5f, 0f), new Vector3(0.7f, alto, 0.5f));
                }
                foreach (float y in new[] { alto - 0.06f, alto - 0.66f }) c.Tubo(met, new[] { new Vector3(-x, y, 0f), new Vector3(x, y, 0f) }, 0.07f, 8);
                int n = Mathf.RoundToInt(luzp / 0.9f);
                for (int i = 0; i < n; i++)
                    c.Tubo(met, new[] { new Vector3(-x + i * luzp / n, alto - (i % 2 == 0 ? 0.66f : 0.06f), 0f), new Vector3(-x + (i + 1) * luzp / n, alto - (i % 2 == 0 ? 0.06f : 0.66f), 0f) }, 0.035f, 4);
                Cabezal(new Vector3(-x * 0.45f, alto - 1f, 0.12f), 2, 0);
                Cabezal(new Vector3(x * 0.45f, alto - 1f, 0.12f), 2, 1);
                c.ColisionCaja(new Vector3(0f, alto - 0.5f, 0f), new Vector3(luzp, 1f, 0.3f));
            }
            else if (tipo == "brazo")
            {
                Base(Vector3.zero, 1f);
                c.Tronco(pint, new Vector3(0f, alto * 0.5f, 0f), 0.16f, 0.09f, alto - 0.2f, default, 10);
                c.Revolucion(met, new Vector3(0f, alto - 0.15f, 0f), new[] { new Vector2(0.12f, 0f), new Vector2(0.04f, 0.15f), new Vector2(0.09f, 0.28f), new Vector2(0f, 0.45f) }, default, 8);
                float y = alto - 0.6f;
                using (c.Grupo(new Vector3(0f, y, 0.16f), new Vector3(0f, 0f, f.F("angulo", 35f))))
                {
                    c.Extrusion("pintura_roja", new Vector3(0f, 0f, 0f), new[] { new Vector2(-0.35f, -0.14f), new Vector2(1.8f, -0.19f), new Vector2(1.55f, 0f), new Vector2(1.8f, 0.19f), new Vector2(-0.35f, 0.14f) }, 0.07f);
                    Bx(pint, new Vector3(1.15f, 0f, 0f), new Vector3(0.18f, 0.34f, 0.085f));
                    c.Toro(met, new Vector3(-0.48f, 0f, 0f), 0.15f, 0.04f, new Vector3(90f, 0f, 0f), 12, 6);
                    c.Cilindro(luz, new Vector3(-0.48f, 0f, 0f), 0.12f, 0.04f, new Vector3(90f, 0f, 0f), 10);
                }
                c.Cilindro(met, new Vector3(0f, y, 0.14f), 0.07f, 0.22f, new Vector3(90f, 0f, 0f), 8);
                c.Tubo(met, new[] { new Vector3(-0.2f, y - 0.2f, 0.15f), new Vector3(-0.2f, 1f, 0.2f) }, 0.015f, 4);
                c.Cilindro(met, new Vector3(-0.3f, 0.9f, 0.2f), 0.24f, 0.12f, new Vector3(90f, 0f, 0f), 12);
                c.Tubo(met, new[] { new Vector3(-0.35f, 0.9f, 0.2f), new Vector3(0f, 0.95f, 0.05f) }, 0.035f, 5);
                EscaleraGato(new Vector3(0f, 0.25f, -0.32f), y);
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), 0.3f, alto);
            }
            else if (tipo == "enano")
            {
                c.Caja(hormi, new Vector3(0f, 0.12f, 0f), new Vector3(0.9f, 0.24f, 0.8f), 0.06f);
                c.Cilindro(met, new Vector3(0f, 0.4f, 0f), 0.1f, 0.36f, default, 10);
                c.Extrusion(met, new Vector3(0f, 0.82f, 0f), new[] { new Vector2(-0.34f, -0.3f), new Vector2(0.34f, -0.3f), new Vector2(0.34f, 0.08f), new Vector2(0.22f, 0.27f), new Vector2(0f, 0.34f), new Vector2(-0.22f, 0.27f), new Vector2(-0.34f, 0.08f) }, 0.34f);
                for (int i = 0; i < 2; i++)
                {
                    var q = new Vector3(i == 0 ? -0.15f : 0.15f, 0.8f + i * 0.12f, 0.18f);
                    c.Cilindro(i == 0 ? luz : pint, q, 0.085f, 0.05f, new Vector3(90f, 0f, 0f), 12);
                    c.Toro(pint, q, 0.11f, 0.018f, new Vector3(90f, 0f, 0f), 12, 4);
                }
                c.Tubo(met, new[] { new Vector3(0.3f, 0.2f, -0.2f), new Vector3(0.55f, 0.06f, -0.3f), new Vector3(0.75f, 0.03f, 0f) }, 0.035f, 6);
            }
            else if (tipo == "barrera" || tipo == "barrera_doble")
            {
                bool doble = tipo == "barrera_doble";
                float l = f.F("largo", 5f), ang = f.F("angulo", 0f);
                for (int s = -1; s <= (doble ? 1 : -1); s += 2)
                {
                    float x = doble ? s * (l + 0.4f) : -l * 0.5f;
                    Base(new Vector3(x, 0f, 0f), 0.75f);
                    c.Caja(pint, new Vector3(x, 0.8f, 0f), new Vector3(0.42f, 1.1f, 0.42f), 0.07f);
                    float dir = -s;
                    using (c.Grupo(new Vector3(x, 1.1f, 0.3f), new Vector3(0f, 0f, ang * dir)))
                    {
                        int n = Mathf.RoundToInt(l / 0.6f);
                        for (int i = 0; i < n; i++)
                            c.Caja(i % 2 == 0 ? "pintura_roja" : pint, new Vector3(dir * (i + 0.5f) * l / n, 0f, 0f), new Vector3(l / n, 0.15f - 0.04f * i / n, 0.09f), 0.008f);
                        c.Caja(met, new Vector3(-dir * 0.45f, 0f, 0f), new Vector3(0.55f, 0.34f, 0.2f), 0.05f);
                        Bx(met, new Vector3(-dir * 0.1f, 0f, 0f), new Vector3(0.45f, 0.1f, 0.08f));
                        c.Cilindro(luz, new Vector3(dir * l * 0.85f, 0.12f, 0f), 0.07f, 0.12f, default, 8);
                    }
                    c.Cilindro(met, new Vector3(x, 1.1f, 0.22f), 0.11f, 0.24f, new Vector3(90f, 0f, 0f), 10);
                    c.Cilindro(met, new Vector3(x, 1.55f, 0f), 0.05f, 0.45f, default, 8);
                    c.Esfera(luz, new Vector3(x, 1.85f, 0f), Vector3.one * 0.13f, default, 10);
                    c.ColisionCaja(new Vector3(x, 0.95f, 0f), new Vector3(0.6f, 1.9f, 0.6f));
                }
                if (ang < 30f) c.ColisionCaja(new Vector3(0f, 1.1f, 0.3f), new Vector3(doble ? 2f * l : l, 0.2f, 0.12f));
            }
            else if (tipo == "tanque_madera")
            {
                float r = 1.7f, yb = alto - 3.4f;
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, 45f + i * 90f) * Vector3.forward;
                    var d2 = G.Eje(Vector3.up, 135f + i * 90f) * Vector3.forward;
                    Base(d * 2f, 0.6f);
                    c.Tubo("madera_oscura", new[] { d * 2f + Vector3.up * 0.2f, d * 1.3f + Vector3.up * yb }, 0.14f, 6);
                    c.Tubo("madera_oscura", new[] { d * 1.9f + Vector3.up * 0.6f, d2 * 1.45f + Vector3.up * (yb * 0.8f) }, 0.05f, 4);
                    c.Tubo("madera_oscura", new[] { d2 * 1.9f + Vector3.up * 0.6f, d * 1.45f + Vector3.up * (yb * 0.8f) }, 0.05f, 4);
                }
                c.Cilindro("madera_oscura", new Vector3(0f, yb + 0.1f, 0f), r + 0.15f, 0.22f, default, 16);
                c.Cilindro("madera", new Vector3(0f, yb + 1.4f, 0f), r, 2.4f, default, 18, 0.04f);
                using (c.Detalle()) foreach (float y in new[] { 0.45f, 1.25f, 2.3f }) c.Toro(met, new Vector3(0f, yb + y, 0f), r + 0.01f, 0.04f, default, 20, 4);
                c.Tronco(met, new Vector3(0f, yb + 3f, 0f), r + 0.18f, 0.1f, 0.8f, default, 18);
                c.Tubo(met, new[] { new Vector3(0f, yb + 0.1f, 0f), new Vector3(0f, yb - 0.6f, 0.6f), new Vector3(0f, yb - 0.7f, 2.4f), new Vector3(0f, yb - 1.3f, 2.8f) }, 0.14f, 8);
                c.Tubo(met, new[] { new Vector3(0f, yb + 0.8f, r), new Vector3(0f, yb - 0.7f, 2.4f) }, 0.02f, 4);
                EscaleraGato(new Vector3(0f, 0f, -1.95f), yb + 2.2f);
                c.ColisionCaja(new Vector3(0f, yb + 1.6f, 0f), new Vector3(3.6f, 3.4f, 3.6f));
                c.ColisionCaja(new Vector3(0f, yb * 0.5f, 0f), new Vector3(2.4f, yb, 2.4f));
            }
            else if (tipo == "tanque_torre")
            {
                float lado = 3f, h = alto - 3.1f;
                c.Caja(hormi, new Vector3(0f, 0.25f, 0f), new Vector3(lado + 0.4f, 0.5f, lado + 0.4f), 0.08f);
                c.Tronco("ladrillo", new Vector3(0f, 0.4f + h * 0.5f, 0f), lado * 0.66f, lado * 0.56f, h, new Vector3(0f, 22.5f, 0f), 8, 0.05f);
                c.Cilindro(hormi, new Vector3(0f, h + 0.5f, 0f), 2.2f, 0.3f, default, 8);
                c.Cilindro(met, new Vector3(0f, h + 1.65f, 0f), 2.35f, 2.1f, default, 16, 0.12f);
                c.Cupula(met, new Vector3(0f, h + 2.68f, 0f), 2.25f, 0.5f, default, 16);
                using (c.Detalle())
                {
                    foreach (float y in new[] { 1.05f, 2.2f }) c.Toro(pint, new Vector3(0f, h + y, 0f), 2.36f, 0.04f, default, 18, 4);
                    for (int i = 1; i <= 2; i++)
                    {
                        float y = h * i / 3f + 0.2f, r = Mathf.Lerp(lado * 0.66f, lado * 0.56f, i / 3f) * 0.924f;
                        Bx(hormi, new Vector3(0f, y, r - 0.05f), new Vector3(0.75f, 1.05f, 0.16f));
                        Bx(met, new Vector3(0f, y, r + 0.01f), new Vector3(0.55f, 0.85f, 0.08f));
                    }
                }
                Bx("ladrillo", new Vector3(0f, 1.45f, lado * 0.6f), new Vector3(1.2f, 2.1f, 0.25f));
                Bx(met, new Vector3(0f, 1.4f, lado * 0.6f + 0.13f), new Vector3(0.9f, 1.9f, 0.06f));
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), 2f, alto);
            }
            else if (tipo == "grua_agua")
            {
                Base(Vector3.zero, 1.1f);
                c.Revolucion(met, new Vector3(0f, 0.28f, 0f), new[] { new Vector2(0.42f, 0f), new Vector2(0.42f, 0.15f), new Vector2(0.26f, 0.35f), new Vector2(0.2f, 1.2f), new Vector2(0.17f, alto - 1.1f), new Vector2(0.24f, alto - 0.95f), new Vector2(0.2f, alto - 0.7f) }, default, 14);
                c.Tubo(met, new[] { new Vector3(0f, alto - 0.75f, 0f), new Vector3(0.15f, alto - 0.25f, 0f), new Vector3(0.7f, alto - 0.1f, 0f), new Vector3(2.3f, alto - 0.2f, 0f), new Vector3(2.55f, alto - 0.45f, 0f) }, 0.15f, 10);
                c.Tubo("lona", new[] { new Vector3(2.55f, alto - 0.4f, 0f), new Vector3(2.6f, alto - 1.3f, 0f), new Vector3(2.5f, alto - 1.9f, 0.1f) }, 0.17f, 10);
                c.Tubo(pint, new[] { new Vector3(0f, alto - 0.2f, 0f), new Vector3(0f, alto + 0.25f, 0f), new Vector3(2f, alto - 0.12f, 0f) }, 0.025f, 4);
                c.Tubo(pint, new[] { new Vector3(0f, alto - 1.4f, 0f), new Vector3(0f, alto - 0.2f, 0f) }, 0.05f, 6);
                c.Toro("pintura_roja", new Vector3(0f, 1.25f, 0.45f), 0.26f, 0.035f, new Vector3(90f, 0f, 0f), 14, 6);
                c.Tubo(met, new[] { new Vector3(0f, 1.25f, 0.1f), new Vector3(0f, 1.25f, 0.46f) }, 0.035f, 6);
                Bx("pintura_roja", new Vector3(0f, 1.25f, 0.45f), new Vector3(0.52f, 0.035f, 0.035f));
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), 0.42f, alto);
            }
            else   // cruz de San Andrés
            {
                Base(Vector3.zero, 0.7f);
                c.Cilindro(met, new Vector3(0f, alto * 0.5f, 0f), 0.08f, alto - 0.1f, default, 10);
                float y = alto - 0.55f;
                for (int k = -1; k <= 1; k += 2)
                {
                    c.Caja(pint, new Vector3(0f, y, 0.1f + k * 0.015f), new Vector3(1.6f, 0.22f, 0.05f), 0.012f, new Vector3(0f, 0f, k * 30f));
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(new Vector3(0f, y, 0.1f + k * 0.018f), new Vector3(0f, 0f, k * 30f))) Bx("pintura_roja", new Vector3(s * 0.68f, 0f, 0f), new Vector3(0.28f, 0.235f, 0.06f));
                }
                Bx(met, new Vector3(0f, y - 0.85f, 0.1f), new Vector3(0.95f, 0.09f, 0.09f));
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(met, new Vector3(s * 0.38f, y - 0.85f, 0.14f), 0.2f, 0.1f, new Vector3(90f, 0f, 0f), 14);
                    c.Cilindro(luz, new Vector3(s * 0.38f, y - 0.85f, 0.2f), 0.13f, 0.04f, new Vector3(90f, 0f, 0f), 12);
                }
                c.Cupula(met, new Vector3(0f, alto - 0.06f, 0f), 0.1f, 0.1f, default, 10);
                c.ColisionCapsula(new Vector3(0f, alto * 0.5f, 0f), 0.2f, alto);
            }
        }
    }
}
