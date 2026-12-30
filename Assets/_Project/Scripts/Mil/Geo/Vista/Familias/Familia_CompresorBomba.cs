using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Bombas, compresores y calderas. E: tipo (centrifuga|pistones|cald_vert|cald_horiz|multietapa|gabinete|vertical|doble|intercambiador|volante)
    [FamiliaMil("compresor_bomba", "industrial")]
    public sealed class Familia_CompresorBomba : IFamiliaGeo
    {
        ConstructorGeo c;
        string pint, hierro, detalle;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static readonly Vector3 EjeX = new Vector3(0f, 0f, 90f), EjeZ = new Vector3(90f, 0f, 0f);

        void Bancada(float x, float an, float fo)
        {
            c.Caja("hormigon", V(x, 0.1f, 0f), V(an, 0.2f, fo), 0.04f);
            using (c.Detalle())
                for (int s = -1; s <= 1; s += 2) c.Caja(hierro, V(x, 0.24f, s * fo * 0.32f), V(an * 0.92f, 0.1f, 0.12f), 0.015f);
        }

        // Motor eléctrico aleteado, eje en X.
        void Motor(Vector3 p, float r, float largo)
        {
            c.Cilindro(pint, p, r, largo, EjeX, 16);
            c.Cilindro(hierro, p + V(-largo * 0.58f, 0f, 0f), r * 0.9f, largo * 0.18f, EjeX, 14);
            c.Caja(hierro, p + V(0f, r + 0.05f, 0f), V(largo * 0.3f, 0.16f, r * 0.8f), 0.03f);
            c.Caja(hierro, p + V(0f, -r, 0f), V(largo * 0.7f, p.y > 0f ? r * 0.55f : 0.1f, r * 1.5f), 0.02f);
            using (c.Detalle())
                for (int i = 0; i < 5; i++) c.Toro(pint, p + V(-largo * 0.34f + largo * 0.17f * i, 0f, 0f), r, 0.022f, EjeX, 14, 4);
        }

        void Brida(Vector3 p, float r, Vector3 giro)
        {
            c.Cilindro(detalle, p, r * 1.55f, 0.08f, giro, 10);
        }

        // Voluta de bomba centrífuga con aspiración al frente (+X) e impulsión hacia arriba.
        void Voluta(Vector3 p, float r, float sube)
        {
            c.Cilindro(pint, p, r, r * 0.8f, EjeX, 18);
            c.Toro(pint, p, r * 0.82f, r * 0.3f, EjeX, 18, 6);
            c.Cilindro(pint, p + V(r * 0.7f, 0f, 0f), r * 0.35f, r * 0.7f, EjeX, 12);
            Brida(p + V(r * 1.05f, 0f, 0f), r * 0.35f, EjeX);
            c.Tubo(pint, new[] { p + V(0f, 0f, r * 0.75f), p + V(0f, sube * 0.6f, r * 0.85f), p + V(0f, sube, r * 0.7f) }, r * 0.28f, 10);
            Brida(p + V(0f, sube, r * 0.7f), r * 0.28f, default);
            c.Caja(hierro, V(p.x, p.y * 0.5f + 0.08f, p.z), V(r * 0.7f, p.y - 0.16f, r * 1.3f), 0.03f);
        }

        void Volante(Vector3 p, float r, int rayos)
        {
            c.Toro(detalle, p, r, r * 0.11f, EjeZ, 20, 6);
            c.Cilindro(hierro, p, r * 0.16f, 0.22f, EjeZ, 10);
            using (c.Detalle())
                for (int i = 0; i < rayos; i++)
                {
                    var d = G.Eje(Vector3.forward, i * 360f / rayos) * Vector3.up;
                    c.Tubo(detalle, new[] { p, p + d * r }, r * 0.05f, 6);
                }
        }

        void Manometro(Vector3 p)
        {
            using (c.Detalle())
            {
                c.Tubo(hierro, new[] { p, p + V(0f, 0.22f, 0f) }, 0.025f, 6);
                c.Cilindro(detalle, p + V(0f, 0.3f, 0f), 0.1f, 0.06f, EjeZ, 12);
                c.Cilindro(hierro, p + V(0f, 0.3f, 0.035f), 0.075f, 0.02f, EjeZ, 12, 0f);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            string tipo = f.S("tipo", "centrifuga");
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            pint = c.Mat("m1", "pintura_verde"); hierro = c.Mat("m2", "acero_oscuro"); detalle = c.Mat("m3", "oxido");

            if (tipo == "centrifuga")
            {
                Bancada(0f, W, D);
                float y = H * 0.42f;
                Motor(V(-W * 0.22f, y, 0f), H * 0.22f, W * 0.34f);
                c.Cilindro(detalle, V(W * 0.04f, y, 0f), H * 0.08f, W * 0.2f, EjeX, 10);
                using (c.Detalle()) c.CajaRedonda(detalle, V(W * 0.04f, y, 0f), V(W * 0.12f, H * 0.26f, H * 0.26f), 0.06f);
                Voluta(V(W * 0.24f, y, 0f), H * 0.28f, H * 0.55f);
            }
            else if (tipo == "pistones")
            {
                float r = D * 0.36f, yt = r + 0.28f;
                for (int s = -1; s <= 1; s += 2) c.Caja(hierro, V(s * W * 0.3f, 0.2f, 0f), V(0.18f, 0.4f, r * 1.8f), 0.03f);
                c.Cilindro(pint, V(0f, yt, 0f), r, W * 0.76f, EjeX, 18);
                for (int s = -1; s <= 1; s += 2) c.Esfera(pint, V(s * W * 0.38f, yt, 0f), V(r * 0.55f, r, r), default, 14);
                float yp = yt + r + 0.05f;
                c.Caja(hierro, V(0f, yp, 0f), V(W * 0.68f, 0.08f, r * 1.3f), 0.02f);
                Motor(V(-W * 0.18f, yp + 0.28f, 0f), 0.22f, W * 0.2f);
                c.Caja(hierro, V(W * 0.16f, yp + 0.2f, 0f), V(W * 0.2f, 0.34f, 0.4f), 0.07f);
                for (int s = -1; s <= 1; s += 2)
                {
                    var g = V(0f, 0f, s * 28f); var d = G.Euler(g) * Vector3.up;
                    var b = V(W * 0.16f - s * 0.1f, yp + 0.3f, 0f);
                    c.Cilindro(hierro, b + d * 0.24f, 0.13f, 0.4f, g, 10);
                    using (c.Detalle()) for (int i = 0; i < 4; i++) c.Cilindro(detalle, b + d * (0.16f + i * 0.08f), 0.18f, 0.025f, g, 10, 0f);
                }
                Volante(V(W * 0.16f, yp + 0.22f, r * 0.55f), H - yp - 0.3f, 5);
                c.Tubo(detalle, new[] { V(W * 0.2f, yp + 0.55f, -0.1f), V(W * 0.34f, yp + 0.55f, -0.1f), V(W * 0.34f, yt + r * 0.8f, -0.1f) }, 0.04f, 8);
                Manometro(V(-W * 0.36f, yt + r * 0.6f, r * 0.3f));
            }
            else if (tipo == "cald_vert")
            {
                float r = W * 0.4f, hc = H * 0.62f;
                c.Cilindro("hormigon", V(0f, 0.12f, 0f), r * 1.2f, 0.24f, default, 18);
                c.Cilindro(pint, V(0f, 0.2f + hc * 0.5f, 0f), r, hc, default, 20);
                c.Cupula(pint, V(0f, 0.18f + hc, 0f), r, H * 0.12f, default, 20);
                c.Cilindro(hierro, V(0f, H * 0.87f, 0f), r * 0.22f, H * 0.26f, default, 12);
                c.Tronco(hierro, V(0f, H * 0.98f, 0f), r * 0.36f, r * 0.12f, H * 0.04f, default, 12);
                for (int i = 0; i < 3; i++) c.Toro(detalle, V(0f, 0.35f + hc * i * 0.45f, 0f), r + 0.01f, 0.035f, default, 20, 5);
                c.Caja(hierro, V(0f, 0.65f, r - 0.02f), V(r * 0.9f, 0.6f, 0.14f), 0.05f);
                using (c.Detalle())
                {
                    c.Caja(detalle, V(0f, 0.6f, r + 0.06f), V(r * 0.5f, 0.12f, 0.03f), 0.005f);
                    c.Tubo(detalle, new[] { V(r * 0.9f, hc * 0.85f, 0f), V(r + 0.3f, hc * 0.85f, 0f), V(r + 0.3f, 0f, 0f) }, 0.08f, 8);
                }
                Manometro(V(-r * 0.4f, hc * 0.72f, r + 0.02f));
                c.ColisionCapsula(V(0f, H * 0.4f, 0f), r, H * 0.8f);
            }
            else if (tipo == "cald_horiz")
            {
                float r = D * 0.45f, y = r + 0.5f, l = W * 0.82f;
                c.Caja("hormigon", V(0f, 0.12f, 0f), V(W, 0.24f, D), 0.05f);
                for (int s = -1; s <= 1; s += 2) c.Caja("hormigon", V(s * l * 0.3f, 0.45f, 0f), V(0.45f, 0.5f, r * 1.7f), 0.04f);
                c.Cilindro(pint, V(0f, y, 0f), r, l, EjeX, 22);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(hierro, V(s * (l * 0.5f + 0.06f), y, 0f), r * 0.9f, 0.16f, EjeX, 20);
                for (int i = 0; i < 4; i++) c.Toro(detalle, V(-l * 0.4f + l * 0.267f * i, y, 0f), r + 0.01f, 0.04f, EjeX, 22, 5);
                c.Cilindro(pint, V(0f, y + r + 0.1f, 0f), r * 0.32f, 0.6f, default, 14);
                c.Cupula(pint, V(0f, y + r + 0.38f, 0f), r * 0.32f, r * 0.2f, default, 14);
                c.Tronco(hierro, V(-l * 0.36f, (y + H) * 0.5f, 0f), r * 0.24f, r * 0.2f, H - y, default, 12);
                c.Caja(hierro, V(l * 0.5f + 0.16f, y - r * 0.3f, 0f), V(0.1f, r * 0.7f, r * 0.9f), 0.04f);
                using (c.Detalle())
                {
                    for (int s = -1; s <= 1; s += 2) c.Tubo(hierro, new[] { V(l * 0.2f + s * 0.22f, 0.2f, r + 0.15f), V(l * 0.2f + s * 0.22f, y + r * 0.6f, r + 0.15f), V(l * 0.2f + s * 0.22f, y + r, r * 0.3f) }, 0.025f, 6);
                    for (int i = 1; i < 8; i++) c.Tubo(hierro, new[] { V(l * 0.2f - 0.22f, 0.2f + i * (y + r * 0.6f - 0.2f) / 8f, r + 0.15f), V(l * 0.2f + 0.22f, 0.2f + i * (y + r * 0.6f - 0.2f) / 8f, r + 0.15f) }, 0.018f, 5);
                }
                Manometro(V(l * 0.3f, y + r - 0.03f, 0f));
                c.ColisionCaja(V(0f, y * 0.5f + r * 0.5f, 0f), V(W, y + r, D));
            }
            else if (tipo == "multietapa")
            {
                Bancada(0f, W, D);
                float y = H * 0.45f, r = H * 0.3f;
                Motor(V(-W * 0.3f, y, 0f), r, W * 0.24f);
                c.Cilindro(hierro, V(-W * 0.12f, y, 0f), r * 0.28f, W * 0.14f, EjeX, 10);
                for (int i = 0; i < 6; i++)
                {
                    float x = -W * 0.03f + i * W * 0.07f;
                    c.Cilindro(i % 5 == 0 ? hierro : pint, V(x, y, 0f), i % 5 == 0 ? r * 1.15f : r, W * 0.062f, EjeX, 16);
                }
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = -1; k <= 1; k += 2) c.Tubo(detalle, new[] { V(-W * 0.06f, y + k * r * 0.8f, s * r * 0.8f), V(W * 0.36f, y + k * r * 0.8f, s * r * 0.8f) }, 0.025f, 6);
                for (int i = 0; i < 2; i++)
                {
                    float x = i == 0 ? -W * 0.02f : W * 0.32f, alto = H * (i == 0 ? 0.92f : 1f);
                    c.Tubo(pint, new[] { V(x, y + r * 0.7f, 0f), V(x, alto, 0f) }, r * 0.35f, 10);
                    Brida(V(x, alto, 0f), r * 0.35f, default);
                    c.Caja(hierro, V(x, (y - r) * 0.5f + 0.15f, 0f), V(W * 0.07f, y - r - 0.1f, r * 2f), 0.02f);
                }
            }
            else if (tipo == "gabinete")
            {
                c.Caja(hierro, V(0f, 0.08f, 0f), V(W + 0.1f, 0.16f, D + 0.1f), 0.03f);
                c.CajaRedonda(pint, V(0f, H * 0.42f + 0.1f, 0f), V(W, H * 0.82f, D), 0.08f);
                float tope = H * 0.83f + 0.1f;
                using (c.Detalle())
                {
                    for (int i = 0; i < 6; i++) c.Caja(hierro, V(-W * 0.24f, H * (0.18f + i * 0.09f), D * 0.5f), V(W * 0.36f, H * 0.035f, 0.06f), 0.008f, V(25f, 0f, 0f));
                    c.Caja(hierro, V(W * 0.24f, H * 0.56f, D * 0.5f + 0.01f), V(W * 0.24f, H * 0.3f, 0.06f), 0.02f);
                    c.Caja("luz_cian", V(W * 0.24f, H * 0.63f, D * 0.5f + 0.05f), V(W * 0.14f, H * 0.08f, 0.02f), 0.004f);
                }
                c.Cilindro(hierro, V(-W * 0.22f, tope + H * 0.04f, 0f), D * 0.3f, H * 0.1f, default, 18);
                c.Toro(detalle, V(-W * 0.22f, tope + H * 0.09f, 0f), D * 0.24f, 0.04f, default, 18, 5);
                c.Tubo(detalle, new[] { V(W * 0.2f, tope - 0.1f, 0f), V(W * 0.2f, H, 0f), V(W * 0.5f + 0.25f, H, 0f), V(W * 0.5f + 0.25f, 0f, 0f) }, 0.09f, 10);
            }
            else if (tipo == "vertical")
            {
                float r = W * 0.3f;
                c.Cilindro("hormigon", V(0f, 0.12f, 0f), W * 0.5f, 0.24f, default, 16);
                c.Cilindro(pint, V(0f, H * 0.18f, 0f), r, H * 0.2f, default, 18);
                c.Toro(pint, V(0f, H * 0.18f, 0f), r * 0.9f, r * 0.28f, default, 18, 6);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(pint, V(s * r * 1.3f, H * 0.18f, 0f), r * 0.4f, r * 1.2f, EjeX, 12);
                    Brida(V(s * r * 1.9f, H * 0.18f, 0f), r * 0.4f, EjeX);
                }
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f + 45f) * Vector3.forward;
                    c.Tubo(hierro, new[] { d * r * 0.75f + Vector3.up * H * 0.26f, d * r * 0.6f + Vector3.up * H * 0.45f }, r * 0.12f, 6);
                }
                c.Cilindro(detalle, V(0f, H * 0.36f, 0f), r * 0.2f, H * 0.2f, default, 8);
                c.Cilindro(hierro, V(0f, H * 0.46f, 0f), r * 0.85f, H * 0.05f, default, 16);
                c.Cilindro(pint, V(0f, H * 0.66f, 0f), r * 0.75f, H * 0.36f, default, 16);
                using (c.Detalle()) for (int i = 0; i < 5; i++) c.Toro(pint, V(0f, H * (0.54f + i * 0.06f), 0f), r * 0.75f, 0.025f, default, 16, 4);
                c.Cupula(hierro, V(0f, H * 0.83f, 0f), r * 0.8f, H * 0.17f, default, 16);
                c.ColisionCapsula(V(0f, H * 0.5f, 0f), r, H);
            }
            else if (tipo == "doble")
            {
                Bancada(0f, W, D);
                float y = H * 0.32f, r = H * 0.2f;
                for (int i = -1; i <= 1; i += 2)
                    using (c.Grupo(V(i * W * 0.24f, 0f, -D * 0.08f), V(0f, -90f, 0f)))
                    {
                        Motor(V(-D * 0.2f, y, 0f), r, D * 0.3f);
                        c.Cilindro(detalle, V(D * 0.02f, y, 0f), r * 0.35f, D * 0.18f, EjeX, 8);
                        c.Cilindro(pint, V(D * 0.16f, y, 0f), r * 1.2f, r, EjeX, 16);
                        c.Caja(hierro, V(D * 0.16f, y * 0.5f, 0f), V(r, y - 0.2f, r * 1.6f), 0.03f);
                    }
                float zp = -D * 0.08f + D * 0.16f;
                for (int i = -1; i <= 1; i += 2)
                {
                    c.Tubo(detalle, new[] { V(i * W * 0.24f, y, zp), V(i * W * 0.24f, H * 0.85f, zp) }, 0.1f, 10);
                    Brida(V(i * W * 0.24f, H * 0.62f, zp), 0.1f, default);
                    using (c.Detalle()) c.Toro(hierro, V(i * W * 0.24f, H * 0.62f, zp + 0.3f), 0.16f, 0.025f, EjeZ, 12, 5);
                    using (c.Detalle()) c.Tubo(hierro, new[] { V(i * W * 0.24f, H * 0.62f, zp), V(i * W * 0.24f, H * 0.62f, zp + 0.3f) }, 0.025f, 6);
                }
                c.Tubo(detalle, new[] { V(-W * 0.52f, H * 0.85f, zp), V(W * 0.52f, H * 0.85f, zp) }, 0.16f, 12);
                for (int i = -1; i <= 1; i += 2) Brida(V(i * W * 0.52f, H * 0.85f, zp), 0.16f, EjeX);
                Manometro(V(0f, H * 0.85f + 0.12f, zp));
            }
            else if (tipo == "intercambiador")
            {
                float r = H * 0.28f, y = H - r - 0.3f;
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja("hormigon", V(s * W * 0.27f, (y - r * 0.6f) * 0.5f, 0f), V(0.35f, y - r * 0.6f, D * 0.85f), 0.05f);
                    c.Toro(hierro, V(s * W * 0.27f, y, 0f), r, 0.05f, EjeX, 18, 5);
                }
                c.Cilindro(pint, V(0f, y, 0f), r, W * 0.74f, EjeX, 20);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(hierro, V(s * W * 0.38f, y, 0f), r * 1.18f, 0.12f, EjeX, 18);
                    c.Esfera(detalle, V(s * W * 0.42f, y, 0f), V(W * 0.08f, r, r), default, 16);
                    c.Tubo(pint, new[] { V(s * W * 0.18f, y + r * 0.8f, 0f), V(s * W * 0.18f, H, 0f) }, r * 0.2f, 10);
                    Brida(V(s * W * 0.18f, H, 0f), r * 0.2f, default);
                }
                c.Tubo(detalle, new[] { V(W * 0.02f, y - r * 0.8f, 0f), V(W * 0.02f, 0.2f, 0f), V(W * 0.02f, 0.2f, D * 0.6f) }, r * 0.2f, 10);
                Manometro(V(0f, y + r - 0.03f, 0f));
            }
            else // volante: bomba antigua de pistón horizontal con gran volante
            {
                c.Caja("hormigon", V(0f, 0.2f, 0f), V(W, 0.4f, D), 0.06f);
                float r = (H - 0.3f) * 0.5f, y = H - r - 0.05f;
                Volante(V(-W * 0.22f, y, D * 0.22f), r, 8);
                for (int s = -1; s <= 1; s += 2) c.Caja(hierro, V(-W * 0.22f, y * 0.5f + 0.2f, D * 0.22f + s * 0.2f), V(0.3f, y - 0.3f, 0.12f), 0.03f);
                c.Cilindro(hierro, V(-W * 0.22f, y, D * 0.18f), 0.07f, 0.7f, EjeZ, 8);
                c.Cilindro(pint, V(W * 0.26f, y, -D * 0.1f), H * 0.17f, W * 0.32f, EjeX, 18);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(detalle, V(W * 0.26f + s * W * 0.16f, y, -D * 0.1f), H * 0.2f, 0.09f, EjeX, 16);
                c.Caja(hierro, V(W * 0.26f, y * 0.5f + 0.15f, -D * 0.1f), V(W * 0.2f, y - 0.4f, D * 0.3f), 0.05f);
                c.Tubo(hierro, new[] { V(-W * 0.22f + r * 0.45f, y, -D * 0.1f), V(W * 0.12f, y, -D * 0.1f) }, 0.045f, 8);
                c.Tubo(hierro, new[] { V(-W * 0.22f, y, D * 0.06f), V(-W * 0.22f + r * 0.45f, y, -D * 0.1f) }, 0.07f, 8);
                c.Tubo(detalle, new[] { V(W * 0.34f, y, -D * 0.1f), V(W * 0.34f, H * 0.95f, -D * 0.1f), V(W * 0.52f, H * 0.95f, -D * 0.1f), V(W * 0.52f, 0f, -D * 0.1f) }, 0.08f, 10);
                Manometro(V(W * 0.2f, y + H * 0.15f, -D * 0.1f));
            }
        }
    }
}
