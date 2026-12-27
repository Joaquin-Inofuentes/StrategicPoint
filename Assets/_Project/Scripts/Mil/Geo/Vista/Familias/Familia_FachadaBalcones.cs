using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Fachada con balcones (frente hacia +Z). E: pisos, cols, tipo (individual|corrido|alternado|curvo|mirador|piramide|columna|loggia),
    // baranda (barrotes|maciza|vidrio|tubos), remate (cornisa|parapeto|pergola|techo|nada)
    [FamiliaMil("fachada_balcones", "urbano_modular")]
    public sealed class Familia_FachadaBalcones : IFamiliaGeo
    {
        static void B(ConstructorGeo c, string m, float x, float y, float z, float w, float h, float d) =>
            c.Pieza(MallasMil.BiselRedondo(new Vector3(w, h, d), 0f, 0), m, new Vector3(x, y, z));

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "individual"), baranda = f.S("baranda", "barrotes"), remate = f.S("remate", "cornisa");
            int pisos = f.I("pisos", 3), cols = f.I("cols", 2);
            float W = f.Ancho, hp = 3f, H = pisos * hp, e = 0.34f, bay = W / cols, prof = f.F("prof", 1f), z0 = e * 0.5f;
            string muro = c.Mat("m1", "yeso"), losa = c.Mat("m2", "hormigon"), hierro = c.Mat("m3", "acero_oscuro"), vidrio = "vidrio";

            B(c, muro, 0f, H * 0.5f, 0f, W, H, e);
            c.Caja(losa, new Vector3(0f, 0.2f, 0.02f), new Vector3(W + 0.08f, 0.4f, e + 0.1f), 0.04f);
            // Puertas-ventana (y vidrieras en planta baja).
            for (int p = 0; p < pisos; p++)
                for (int i = 0; i < cols; i++)
                {
                    float x = -W * 0.5f + (i + 0.5f) * bay, vw = Mathf.Min(1.5f, bay * 0.55f);
                    float yb = p * hp + (p == 0 ? 0.9f : 0.1f), h = p == 0 ? 1.5f : 2.3f;
                    B(c, vidrio, x, yb + h * 0.5f, z0 + 0.012f, vw, h, 0.03f);
                    using (c.Detalle()) B(c, losa, x, yb + h + 0.07f, z0 + 0.03f, vw + 0.24f, 0.14f, 0.1f);
                    using (c.Fino()) B(c, hierro, x, yb + h * 0.5f, z0 + 0.04f, 0.06f, h, 0.04f);
                }

            for (int p = 1; p < pisos; p++)
            {
                float y = p * hp;
                if (tipo == "corrido") Balcon(c, 0f, y, W - 0.1f, prof, baranda, losa, hierro, z0, muro);
                else if (tipo == "piramide")
                {
                    float k = 1f - (p - 1f) / Mathf.Max(1, pisos - 1);
                    Balcon(c, 0f, y, (W - 0.2f) * (0.3f + 0.7f * k), prof * (0.5f + 0.9f * k), baranda, losa, hierro, z0, muro);
                }
                else if (tipo == "columna")
                {
                    Balcon(c, W * 0.5f - bay * 0.5f, y, bay * 0.95f, prof, baranda, losa, hierro, z0, muro);
                }
                else
                    for (int i = 0; i < cols; i++)
                    {
                        float x = -W * 0.5f + (i + 0.5f) * bay;
                        if (tipo == "alternado" && (i + p) % 2 == 0) continue;
                        if (tipo == "curvo") Curvo(c, x, y, bay * 0.43f, prof, losa, hierro, z0);
                        else if (tipo == "mirador")
                        {
                            float w = bay * 0.66f;
                            var planta = new[] { new Vector2(-w * 0.5f, 0f), new Vector2(w * 0.5f, 0f), new Vector2(w * 0.28f, prof), new Vector2(-w * 0.28f, prof) };
                            var giro = new Vector3(90f, 0f, 0f);
                            c.Extrusion(muro, new Vector3(x, y + 0.45f, z0 - 0.02f), planta, 0.9f, giro, 0f);
                            c.Extrusion(vidrio, new Vector3(x, y + 1.6f, z0 - 0.02f), planta, 1.45f, giro, 0f);
                            c.Extrusion(losa, new Vector3(x, y + 2.42f, z0 - 0.02f), planta, 0.24f, giro, 0.04f);
                            using (c.Detalle())
                                for (int k = 2; k < 4; k++) B(c, hierro, x + planta[k].x, y + 1.6f, z0 - 0.02f + prof - 0.02f, 0.08f, 1.45f, 0.08f);
                        }
                        else if (tipo == "loggia")
                        {
                            float w = bay * 0.9f;
                            for (int s = -1; s <= 1; s += 2) B(c, muro, x + s * w * 0.5f, y + hp * 0.5f, z0 + prof * 0.5f - 0.02f, 0.18f, hp, prof);
                            Balcon(c, x, y, w, prof, baranda, losa, hierro, z0, muro);
                            if (p == pisos - 1) B(c, losa, x, H - 0.08f, z0 + prof * 0.5f - 0.02f, w + 0.3f, 0.18f, prof + 0.1f);
                        }
                        else Balcon(c, x, y, bay * 0.78f, prof, baranda, losa, hierro, z0, muro);
                    }
            }

            if (remate == "cornisa")
                c.Caja(losa, new Vector3(0f, H + 0.1f, 0.12f), new Vector3(W + 0.36f, 0.26f, e + 0.36f), 0.08f);
            else if (remate == "parapeto")
            {
                B(c, muro, 0f, H + 0.45f, 0f, W, 0.92f, e * 0.75f);
                c.Caja(losa, new Vector3(0f, H + 0.96f, 0f), new Vector3(W + 0.14f, 0.14f, e + 0.08f), 0.05f);
            }
            else if (remate == "pergola")
            {
                B(c, losa, 0f, H + 0.08f, 0f, W + 0.2f, 0.18f, e + 0.2f);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(hierro, new Vector3(s * (W * 0.5f - 0.15f), H + 1.2f, 0f), 0.08f, 2.2f, default, 8);
                B(c, hierro, 0f, H + 2.3f, 0f, W, 0.14f, 0.14f);
                for (int i = 0; i < 9; i++) c.Caja(hierro, new Vector3(-W * 0.5f + 0.2f + i * (W - 0.4f) / 8f, H + 2.42f, 0.35f), new Vector3(0.1f, 0.12f, 1.2f), 0.02f);
            }
            else if (remate == "techo")
            {
                c.Extrusion(c.Mat("m3", "oxido"), new Vector3(0f, H, 0f), new[] { new Vector2(-0.6f, 0f), new Vector2(0.75f, 0f), new Vector2(0.05f, 1.5f) }, W + 0.3f, new Vector3(0f, -90f, 0f), 0.05f);
                c.Cilindro(hierro, new Vector3(0f, H + 1.5f, -0.05f), 0.09f, W + 0.34f, new Vector3(0f, 0f, 90f), 10);
            }
            c.ColisionCaja(new Vector3(0f, H * 0.5f, 0f), new Vector3(W, H, e));
        }

        static void Balcon(ConstructorGeo c, float x, float y, float w, float prof, string baranda, string losa, string hierro, float z0, string muro)
        {
            float zf = z0 + prof - 0.07f;
            c.Pieza(MallasMil.BiselRedondo(new Vector3(w, 0.18f, prof + 0.04f), 0.025f, c.Lod == 0 ? 1 : 0), losa, new Vector3(x, y, z0 + prof * 0.5f - 0.02f));
            using (c.Detalle())
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(losa, new Vector3(x + s * (w * 0.5f - 0.2f), y - 0.07f, z0 - 0.02f), new[] { new Vector2(0f, 0f), new Vector2(0f, -0.45f), new Vector2(prof * 0.6f, 0f) }, 0.12f, new Vector3(0f, -90f, 0f), 0f);
            float ya = y + 0.08f;
            if (baranda == "maciza")
            {
                B(c, muro, x, ya + 0.45f, zf, w, 0.92f, 0.11f);
                for (int s = -1; s <= 1; s += 2) B(c, muro, x + s * (w * 0.5f - 0.055f), ya + 0.45f, z0 + (prof - 0.1f) * 0.5f - 0.01f, 0.11f, 0.92f, prof - 0.08f);
                c.Cilindro(losa, new Vector3(x, ya + 0.95f, zf), 0.075f, w + 0.04f, new Vector3(0f, 0f, 90f), 8);
                return;
            }
            var riel = new[] { new Vector3(x - w * 0.5f + 0.05f, ya + 1f, z0 - 0.05f), new Vector3(x - w * 0.5f + 0.05f, ya + 1f, zf), new Vector3(x + w * 0.5f - 0.05f, ya + 1f, zf), new Vector3(x + w * 0.5f - 0.05f, ya + 1f, z0 - 0.05f) };
            for (int k = 0; k < 3; k++) c.Tubo(hierro, new[] { riel[k], riel[k + 1] }, 0.04f, 6);
            for (int s = -1; s <= 1; s += 2) B(c, hierro, x + s * (w * 0.5f - 0.05f), ya + 0.5f, zf, 0.06f, 1.02f, 0.06f);
            if (baranda == "vidrio")
            {
                B(c, "vidrio", x, ya + 0.46f, zf, w - 0.14f, 0.82f, 0.04f);
                for (int s = -1; s <= 1; s += 2) B(c, "vidrio", x + s * (w * 0.5f - 0.05f), ya + 0.46f, z0 + prof * 0.5f - 0.06f, 0.04f, 0.82f, prof - 0.08f);
            }
            else if (baranda == "tubos")
                using (c.Detalle())
                {
                    for (int j = 1; j <= 3; j++)
                        for (int k = 0; k < 3; k++) c.Tubo(hierro, new[] { riel[k] - Vector3.up * j * 0.25f, riel[k + 1] - Vector3.up * j * 0.25f }, 0.022f, 4);
                }
            else
                using (c.Detalle())
                {
                    int n = Mathf.Clamp(Mathf.RoundToInt(w / 0.24f), 3, 24);
                    for (int i = 1; i < n; i++) B(c, hierro, x - w * 0.5f + i * w / n, ya + 0.5f, zf, 0.035f, 1f, 0.035f);
                }
        }

        static void Curvo(ConstructorGeo c, float x, float y, float r, float prof, string losa, string hierro, float z0)
        {
            var planta = new Vector2[11];
            var riel = new Vector3[11];
            for (int k = 0; k <= 10; k++)
            {
                float g = Mathf.PI * k / 10f;
                planta[k] = new Vector2(Mathf.Cos(g) * r, Mathf.Sin(g) * prof);
                riel[k] = new Vector3(x + Mathf.Cos(g) * (r - 0.06f), y + 1.06f, z0 - 0.02f + Mathf.Sin(g) * (prof - 0.07f));
            }
            c.Extrusion(losa, new Vector3(x, y, z0 - 0.02f), planta, 0.18f, new Vector3(90f, 0f, 0f), 0.03f);
            c.Tubo(hierro, riel, 0.045f, 6);
            using (c.Detalle())
                for (int k = 0; k <= 10; k++) c.Pieza(MallasMil.BiselRedondo(new Vector3(0.04f, 1f, 0.04f), 0f, 0), hierro, new Vector3(riel[k].x, y + 0.56f, riel[k].z));
        }
    }
}
