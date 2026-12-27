using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Planta baja comercial (frente hacia +Z). E: vidrieras, toldo (recto|curvo|festoneado|marquesina|nada), persiana (abierta|media|cerrada),
    // cartel (frontal|colgante|corona|nada), arriba (cornisa|piso|parapeto|fronton|nada), puerta (izq|centro|der|retirada)
    [FamiliaMil("fachada_local", "urbano_modular")]
    public sealed class Familia_FachadaLocal : IFamiliaGeo
    {
        static void B(ConstructorGeo c, string m, float x, float y, float z, float w, float h, float d) =>
            c.Pieza(MallasMil.BiselRedondo(new Vector3(w, h, d), 0f, 0), m, new Vector3(x, y, z));

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string toldo = f.S("toldo", "recto"), persiana = f.S("persiana", "abierta"), cartel = f.S("cartel", "frontal"), arriba = f.S("arriba", "cornisa"), puerta = f.S("puerta", "centro");
            int vid = f.I("vidrieras", 2);
            float W = f.Ancho, H = f.F("hb", 3.6f), e = 0.36f, z0 = e * 0.5f, vuelo = f.F("vuelo", 1.2f);
            string muro = c.Mat("m1", "ladrillo"), moldura = c.Mat("m2", "hormigon"), color = c.Mat("m3", "pintura_verde"), vidrio = "vidrio";

            float pil = 0.34f, dintel = 0.95f, hueco = H - dintel;
            B(c, muro, 0f, H * 0.5f, -0.1f, W - 0.04f, H - 0.04f, 0.16f);
            B(c, muro, 0f, H - dintel * 0.5f, 0f, W, dintel, e);
            int tramos = vid + 1, ip = puerta == "izq" ? 0 : puerta == "der" ? vid : tramos / 2;
            float tw = (W - pil) / tramos;
            for (int i = 0; i <= tramos; i++) c.Caja(muro, new Vector3(-W * 0.5f + pil * 0.5f + i * tw, hueco * 0.5f, 0.015f), new Vector3(pil, hueco, e + 0.03f), 0.03f);
            using (c.Detalle())
                for (int i = 0; i <= tramos; i++) B(c, moldura, -W * 0.5f + pil * 0.5f + i * tw, 0.22f, 0.03f, pil + 0.08f, 0.44f, e + 0.1f);
            for (int i = 0; i < tramos; i++)
            {
                float x = -W * 0.5f + pil + i * tw + (tw - pil) * 0.5f, w = tw - pil + 0.04f;
                if (i == ip)
                {
                    B(c, color, x, hueco * 0.5f, 0f, w, hueco, 0.1f);
                    B(c, vidrio, x, hueco * 0.63f, 0.055f, w * 0.6f, hueco * 0.55f, 0.02f);
                    using (c.Detalle()) c.Cilindro(moldura, new Vector3(x + w * 0.3f, 1.05f, 0.09f), 0.03f, 0.4f, default, 8);
                    B(c, moldura, x, 0.06f, z0, w, 0.12f, 0.4f);
                }
                else
                {
                    B(c, color, x, 0.3f, 0.02f, w, 0.6f, 0.2f);
                    B(c, vidrio, x, 0.6f + (hueco - 0.6f) * 0.5f, 0f, w, hueco - 0.6f, 0.05f);
                    using (c.Detalle())
                    {
                        B(c, color, x, hueco - 0.45f, 0.035f, w, 0.07f, 0.05f);
                        B(c, color, x, (hueco + 0.6f) * 0.5f, 0.035f, 0.07f, hueco - 0.6f, 0.05f);
                        B(c, moldura, x, 0.62f, 0.09f, w + 0.02f, 0.07f, 0.2f);
                    }
                }
                if (persiana != "abierta")
                {
                    float abajo = persiana == "cerrada" ? 0.1f : hueco * 0.55f;
                    float zp = z0 - 0.02f;
                    B(c, moldura, x, (hueco + abajo) * 0.5f, zp, w, hueco - abajo, 0.05f);
                    int n = Mathf.RoundToInt((hueco - abajo) / 0.28f);
                    using (c.Detalle())
                        for (int k = 0; k < n; k++) c.Pieza(MallasMil.BiselRedondo(new Vector3(w, 0.05f, 0.05f), 0f, 0), moldura, new Vector3(x, abajo + 0.04f + k * 0.28f, zp + 0.035f), new Vector3(45f, 0f, 0f));
                    c.Cilindro(moldura, new Vector3(x, hueco - 0.02f, z0 + 0.04f), 0.14f, w + 0.1f, new Vector3(0f, 0f, 90f), 8);
                }
            }

            var lado = new Vector3(0f, -90f, 0f);   // contorno (z, y) extruido a lo ancho
            float yt = hueco + 0.28f, tw2 = W - 0.3f;
            if (toldo == "recto")
            {
                c.Extrusion(color, new Vector3(0f, yt, z0 - 0.04f), new[] { new Vector2(0f, 0f), new Vector2(vuelo, -0.55f), new Vector2(vuelo, -0.75f), new Vector2(vuelo - 0.06f, -0.6f), new Vector2(0f, -0.08f) }, tw2, lado, 0.01f);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2) c.Tubo(color, new[] { new Vector3(s * (tw2 * 0.5f - 0.1f), yt - 0.8f, z0), new Vector3(s * (tw2 * 0.5f - 0.1f), yt - 0.57f, z0 + vuelo - 0.1f) }, 0.025f, 6);
            }
            else if (toldo == "curvo")
            {
                var cont = new Vector2[10];
                for (int k = 0; k <= 8; k++) { float g = Mathf.PI * 0.5f * k / 8f; cont[k] = new Vector2(Mathf.Sin(g) * vuelo, (Mathf.Cos(g) - 1f) * 0.9f); }
                cont[9] = new Vector2(0f, -0.9f);
                float w = tw - pil * 0.3f;
                for (int i = 0; i < tramos; i++) c.Extrusion(color, new Vector3(-W * 0.5f + pil * 0.5f + (i + 0.5f) * tw, yt + 0.1f, z0 - 0.04f), cont, w, lado, 0.02f);
            }
            else if (toldo == "festoneado")
            {
                int n = Mathf.RoundToInt(tw2 / 0.5f); float fw = tw2 / n;
                for (int i = 0; i < n; i++)
                {
                    string m = i % 2 == 0 ? color : moldura;
                    float x = -tw2 * 0.5f + (i + 0.5f) * fw;
                    c.Extrusion(m, new Vector3(x, yt, z0 - 0.04f), new[] { new Vector2(0f, 0f), new Vector2(vuelo, -0.5f), new Vector2(vuelo, -0.58f), new Vector2(0f, -0.08f) }, fw, lado, 0f);
                    using (c.Detalle()) c.Extrusion(m, new Vector3(x, yt - 0.54f, z0 - 0.06f + vuelo), new[] { new Vector2(-fw * 0.5f, 0f), new Vector2(-fw * 0.35f, -0.22f), new Vector2(0f, -0.3f), new Vector2(fw * 0.35f, -0.22f), new Vector2(fw * 0.5f, 0f) }, 0.04f, default, 0f);
                }
            }
            else if (toldo == "marquesina")
            {
                c.Caja(moldura, new Vector3(0f, hueco + 0.12f, z0 + vuelo * 0.5f - 0.05f), new Vector3(W + 0.3f, 0.24f, vuelo), 0.08f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(color, new[] { new Vector3(s * (W * 0.5f - 0.2f), H - 0.1f, z0 - 0.02f), new Vector3(s * (W * 0.5f - 0.2f), hueco + 0.2f, z0 + vuelo - 0.15f) }, 0.03f, 6);
                    if (vuelo > 1.4f) c.Cilindro(color, new Vector3(s * (W * 0.5f - 0.1f), hueco * 0.5f, z0 + vuelo - 0.2f), 0.07f, hueco + 0.1f, default, 10);
                }
            }

            if (cartel == "frontal")
            {
                float y = H - 0.36f;
                c.Caja(color, new Vector3(0f, y, z0 + 0.05f), new Vector3(W * 0.7f, 0.56f, 0.12f), 0.03f);
                using (c.Detalle()) for (int i = 0; i < 7; i++) B(c, moldura, -W * 0.24f + i * W * 0.08f, y, z0 + 0.12f, W * 0.05f, i % 3 == 0 ? 0.34f : 0.24f, 0.03f);
            }
            else if (cartel == "colgante")
            {
                float x = W * 0.5f - 0.17f;
                c.Tubo(color, new[] { new Vector3(x, H - 0.1f, z0 - 0.02f), new Vector3(x, H - 0.1f, z0 + 1f) }, 0.035f, 6);
                B(c, color, x, H - 0.25f, z0 + 0.85f, 0.04f, 0.3f, 0.04f);
                c.Cilindro(color, new Vector3(x, H - 0.75f, z0 + 0.7f), 0.45f, 0.1f, new Vector3(0f, 0f, 90f), 18);
                using (c.Detalle()) c.Toro(moldura, new Vector3(x, H - 0.75f, z0 + 0.7f), 0.45f, 0.045f, new Vector3(0f, 0f, 90f), 18, 6);
            }
            else if (cartel == "corona")
            {
                for (int s = -1; s <= 1; s += 2) B(c, color, s * W * 0.25f, H + 0.4f, 0f, 0.1f, 0.85f, 0.1f);
                c.Caja(color, new Vector3(0f, H + 1.15f, 0f), new Vector3(W * 0.66f, 0.85f, 0.18f), 0.05f);
                using (c.Detalle()) for (int i = 0; i < 6; i++) B(c, moldura, -W * 0.22f + i * W * 0.088f, H + 1.15f, 0.1f, W * 0.055f, i % 2 == 0 ? 0.55f : 0.4f, 0.03f);
            }

            if (arriba == "cornisa")
                c.Caja(moldura, new Vector3(0f, H + 0.08f, 0.08f), new Vector3(W + 0.3f, 0.22f, e + 0.3f), 0.07f);
            else if (arriba == "parapeto")
            {
                B(c, muro, 0f, H + 0.35f, -0.02f, W, 0.72f, e * 0.8f);
                c.Caja(moldura, new Vector3(0f, H + 0.76f, -0.02f), new Vector3(W + 0.16f, 0.14f, e + 0.08f), 0.05f);
            }
            else if (arriba == "fronton")
            {
                c.Extrusion(muro, new Vector3(0f, H, -0.02f), new[] { new Vector2(-W * 0.5f, 0f), new Vector2(W * 0.5f, 0f), new Vector2(W * 0.5f, 0.3f), new Vector2(W * 0.2f, 1.4f), new Vector2(-W * 0.2f, 1.4f), new Vector2(-W * 0.5f, 0.3f) }, e * 0.8f, default, 0.03f);
                c.Caja(moldura, new Vector3(0f, H + 1.42f, -0.02f), new Vector3(W * 0.44f, 0.14f, e + 0.06f), 0.05f);
                c.Caja(moldura, new Vector3(0f, H, 0.03f), new Vector3(W + 0.14f, 0.16f, e + 0.14f), 0.05f);
            }
            else if (arriba == "piso")
            {
                B(c, muro, 0f, H + 1.5f, 0f, W, 3f, e);
                c.Caja(moldura, new Vector3(0f, H, 0.06f), new Vector3(W + 0.2f, 0.18f, e + 0.22f), 0.05f);
                c.Caja(moldura, new Vector3(0f, H + 3.05f, 0.06f), new Vector3(W + 0.24f, 0.2f, e + 0.24f), 0.06f);
                for (int i = 0; i < tramos; i++)
                {
                    float x = -W * 0.5f + pil * 0.5f + (i + 0.5f) * tw;
                    B(c, vidrio, x, H + 1.65f, z0 + 0.012f, 0.95f, 1.45f, 0.03f);
                    using (c.Detalle()) { B(c, moldura, x, H + 0.9f, z0 + 0.04f, 1.15f, 0.1f, 0.16f); B(c, moldura, x, H + 2.44f, z0 + 0.03f, 1.1f, 0.12f, 0.1f); }
                }
            }
            c.ColisionCaja(new Vector3(0f, H * 0.5f, 0f), new Vector3(W, H, e));
        }
    }
}
