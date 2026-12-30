using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): envergadura, cuerda del ala, pata, cuello, pico, cola, cuerpo, grosor.
    // Huesos: tronco, cuello1..3, cabeza, mandibula, pata0/1_a/b, dedos0/1, ala0/1_1..3 (0 izquierda), cola.
    public sealed class Ave : EsqueletoAnimal
    {
        readonly Transform[] a = new Transform[2], b = new Transform[2], dedos = new Transform[2];
        readonly Transform[,] ala = new Transform[2, 3];
        readonly Vector3[] pie = new Vector3[2];
        Transform tronco, cabeza, mandibula, cola;
        readonly Transform[] cuello = new Transform[3];
        float H, l1, l2, yt, ang, g;
        bool murcielago;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto; murcielago = f.Familia == "murcielagos";
            float env = f.P(0) * H, cuerda = f.P(1) * H, pata = f.P(2) * H, cu = f.P(3) * H, pico = f.P(4) * H, rabo = f.P(5) * H, cl = f.P(6) * H;
            g = f.P(7) * H * 0.5f;
            yt = Mathf.Max(pata + g * 0.45f, g * 1.02f);
            float cadera = yt - g * 0.45f;   // las patas salen de la altura real de la cadera: no flotan
            l1 = cadera * 0.52f; l2 = cadera * 0.6f; c.U = Mathf.Max(cadera, H * 0.2f);
            float inc = f.Buscar("inclinacion").NSeguro(0, 15f);
            tronco = c.Hueso("tronco", c.Modelo, new Vector3(0f, yt, 0f));
            c.Elip(tronco, 0, new Vector3(g, g, cl * 0.5f), Vector3.zero, new Vector3(-inc, 0f, 0f));
            c.Elip(tronco, 1, new Vector3(g * 0.82f, g * 0.8f, cl * 0.36f), new Vector3(0f, -g * 0.25f, cl * 0.08f), new Vector3(-inc, 0f, 0f));

            ang = f.Buscar("cuelloang").NSeguro(0, 55f);
            var gr = f.Buscar("cuellogrueso").NSeguro(0, 1f);
            float cabezaR = Mathf.Max(g * 0.42f, H * 0.065f) * f.Buscar("craneo").NSeguro(0, 1f);
            float r0 = Mathf.Min(g * 0.6f, cabezaR * 1.05f) * gr, r1 = cabezaR * 0.55f * gr;
            Transform padre = tronco; var pos = new Vector3(0f, g * 0.45f, cl * 0.36f);
            float[] giro = { -ang - 12f, 0f, 24f };
            for (int i = 0; i < 3; i++)
            {
                cuello[i] = c.Hueso("cuello" + (i + 1), padre, pos, new Vector3(giro[i], 0f, 0f));
                c.Tubo(cuello[i], 0, Vector3.zero, new Vector3(0f, 0f, cu / 3f * 1.12f), Mathf.Lerp(r0, r1, i / 3f), Mathf.Lerp(r0, r1, (i + 1) / 3f));
                padre = cuello[i]; pos = new Vector3(0f, 0f, cu / 3f);
            }
            cabeza = c.Hueso("cabeza", padre, pos, new Vector3(ang - 12f, 0f, 0f));
            float d = cabezaR * 2f;
            c.Elip(cabeza, 0, new Vector3(cabezaR * 0.92f, cabezaR * 0.95f, cabezaR * 1.05f));
            var ojo = f.Buscar("ojos");
            for (int i = -1; i <= 1; i += 2)
            {
                if (ojo != null) { float k = ojo.N(0, 0.3f) * d; c.Elip(cabeza, 2, new Vector3(k, k, k * 0.4f), new Vector3(i * cabezaR * 0.5f, cabezaR * 0.15f, cabezaR * 0.85f)); }
                else c.Elip(cabeza, 2, Vector3.one * d * 0.08f, new Vector3(i * cabezaR * 0.8f, cabezaR * 0.2f, cabezaR * 0.55f));
            }
            var pk = f.Buscar("pico");
            string tipo = pk != null ? pk.S(0, "recto") : murcielago ? "no" : "recto";
            float ancho = d * pk.NSeguro(1, 0.2f);
            mandibula = c.Hueso("mandibula", cabeza, new Vector3(0f, -cabezaR * 0.3f, cabezaR * 0.7f));
            var raizPico = new Vector3(0f, -cabezaR * 0.05f, cabezaR * 0.8f);
            var punta = raizPico + new Vector3(0f, 0f, pico);
            switch (tipo)
            {
                case "gancho":
                    c.Tubo(cabeza, 1, raizPico, raizPico + new Vector3(0f, 0f, pico * 0.65f), ancho, ancho * 0.6f);
                    c.Tubo(cabeza, 1, raizPico + new Vector3(0f, 0f, pico * 0.65f), raizPico + new Vector3(0f, -ancho * 1.6f, pico), ancho * 0.6f, 0f);
                    c.Tubo(mandibula, 1, Vector3.zero, new Vector3(0f, -ancho * 0.1f, pico * 0.6f), ancho * 0.5f, ancho * 0.15f); break;
                case "plano":
                    c.Elip(cabeza, 1, new Vector3(ancho * 1.3f, ancho * 0.3f, pico * 0.58f), raizPico + new Vector3(0f, -ancho * 0.1f, pico * 0.5f));
                    c.Elip(mandibula, 1, new Vector3(ancho * 1.1f, ancho * 0.22f, pico * 0.48f), new Vector3(0f, -ancho * 0.1f, pico * 0.45f)); break;
                case "grueso":
                    c.Tubo(cabeza, 1, raizPico, punta + new Vector3(0f, -ancho * 0.5f, 0f), ancho * 1.5f, 0f);
                    c.Tubo(mandibula, 1, Vector3.zero, new Vector3(0f, ancho * 0.1f, pico * 0.75f), ancho, 0f); break;
                case "tucan":
                    c.Elip(cabeza, 1, new Vector3(ancho * 0.8f, ancho * 1.5f, pico * 0.55f), raizPico + new Vector3(0f, -ancho * 0.2f, pico * 0.48f));
                    c.Elip(cabeza, 2, new Vector3(ancho * 0.6f, ancho * 0.7f, pico * 0.14f), raizPico + new Vector3(0f, -ancho * 0.6f, pico * 0.95f));
                    c.Elip(mandibula, 1, new Vector3(ancho * 0.65f, ancho * 0.6f, pico * 0.45f), new Vector3(0f, -ancho * 0.6f, pico * 0.4f)); break;
                case "curvo":
                {
                    var p1 = raizPico + new Vector3(0f, 0f, pico * 0.55f); var p2 = raizPico + new Vector3(0f, -pico * 0.35f, pico * 0.95f);
                    c.Tubo(cabeza, 1, raizPico, p1, ancho * 0.7f, ancho * 0.45f); c.Tubo(cabeza, 1, p1, p2, ancho * 0.45f, 0f);
                    c.Tubo(mandibula, 1, Vector3.zero, new Vector3(0f, -ancho * 0.6f, pico * 0.6f), ancho * 0.4f, 0f); break;
                }
                case "espatula":
                    c.Tubo(cabeza, 1, raizPico, raizPico + new Vector3(0f, 0f, pico * 0.75f), ancho * 0.7f, ancho * 0.4f);
                    c.Elip(cabeza, 1, new Vector3(ancho * 1.5f, ancho * 0.25f, pico * 0.2f), raizPico + new Vector3(0f, 0f, pico * 0.85f));
                    c.Tubo(mandibula, 1, Vector3.zero, new Vector3(0f, 0f, pico * 0.7f), ancho * 0.5f, ancho * 0.3f); break;
                case "no":
                    c.Elip(cabeza, 1, new Vector3(cabezaR * 0.4f, cabezaR * 0.3f, cabezaR * 0.4f), new Vector3(0f, -cabezaR * 0.2f, cabezaR * 0.9f));
                    punta = new Vector3(0f, -cabezaR * 0.2f, cabezaR * 1.2f); break;
                default:
                    c.Tubo(cabeza, 1, raizPico, punta, ancho, 0f);
                    c.Tubo(mandibula, 1, Vector3.zero, new Vector3(0f, 0f, pico * 0.8f), ancho * 0.6f, 0f); break;
            }
            c.Punta(cabeza, punta);
            Adornos.Cabeza(c, f, cabeza, d);
            var mo = f.Buscar("moco"); if (mo != null) c.Elip(mandibula, 2, new Vector3(d * 0.1f, d * mo.N(0, 0.4f), d * 0.1f), new Vector3(0f, -d * mo.N(0, 0.4f), 0f));

            // patas
            float gp = Mathf.Max(H * 0.018f, g * 0.13f) * f.Buscar("patas").NSeguro(0, 1f);
            var pies = f.Buscar("pie");
            string tp = pies != null ? pies.S(0, "normal") : "normal";
            float dedo = Mathf.Max(H * 0.09f, g * 0.55f) * pies.NSeguro(1, 1f);
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                a[i] = c.Hueso("pata" + i + "_a", tronco, new Vector3(lado * g * 0.5f, -g * 0.45f, 0f));
                b[i] = c.Hueso("pata" + i + "_b", a[i], new Vector3(0f, -l1, 0f));
                dedos[i] = c.Hueso("dedos" + i, b[i], new Vector3(0f, -l2, 0f));
                c.Tubo(a[i], 0, Vector3.zero, new Vector3(0f, -l1, 0f), gp * 2.4f, gp);
                c.Tubo(b[i], 2, Vector3.zero, new Vector3(0f, -l2, 0f), gp, gp * 0.85f);
                if (tp == "palmeada")
                    c.Lamina(dedos[i], 1, gp, new Vector3(-gp, gp * 0.5f, 0f), new Vector3(gp, gp * 0.5f, 0f), new Vector3(dedo * 0.6f, gp * 0.5f, dedo), new Vector3(-dedo * 0.6f, gp * 0.5f, dedo));
                else
                {
                    for (int k = -1; k <= 1; k++) c.Tubo(dedos[i], 2, new Vector3(0f, gp * 0.7f, 0f), new Vector3(k * dedo * 0.45f, gp * 0.4f, dedo * (k == 0 ? 1f : 0.8f)), gp * 0.75f, gp * 0.25f);
                    c.Tubo(dedos[i], 2, new Vector3(0f, gp * 0.7f, 0f), new Vector3(0f, gp * 0.4f, -dedo * 0.6f), gp * 0.6f, gp * 0.2f);
                }
                c.Apoyo(dedos[i], Vector3.zero);
                pie[i] = new Vector3(lado * g * 0.55f, 0f, 0f);
            }

            // alas
            float seg = env * 0.5f / 3f;
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                Transform p0 = tronco; var q = new Vector3(s * g * 0.88f, g * 0.3f, cl * 0.14f);
                for (int k = 0; k < 3; k++)
                {
                    ala[i, k] = c.Hueso("ala" + i + "_" + (k + 1), p0, q);
                    float c0 = cuerda * (k == 0 ? 0.95f : k == 1 ? 1f : 0.8f), c1 = cuerda * (k == 0 ? 1f : k == 1 ? 0.8f : f.Buscar("puntaala").NSeguro(0, 0.25f));
                    if (murcielago)
                    {
                        c.Tubo(ala[i, k], 0, Vector3.zero, new Vector3(s * seg, 0f, 0f), g * 0.14f, g * 0.1f);
                        c.Lamina(ala[i, k], 1, H * 0.008f, new Vector3(0f, 0f, 0f), new Vector3(s * seg, 0f, 0f), new Vector3(s * seg, 0f, -c1), new Vector3(s * seg * 0.55f, 0f, -c0 * 0.6f), new Vector3(0f, 0f, -c0));
                    }
                    else
                        c.Lamina(ala[i, k], k == 2 ? 2 : 0, Mathf.Max(H * 0.008f, g * (0.18f - k * 0.05f)), new Vector3(0f, 0f, c0 * 0.35f), new Vector3(s * seg * 1.04f, 0f, c1 * 0.3f), new Vector3(s * seg * 1.04f, 0f, -c1 * 0.7f), new Vector3(0f, 0f, -c0 * 0.65f));
                    p0 = ala[i, k]; q = new Vector3(s * seg, 0f, 0f);
                }
                c.Punta(p0, q);
            }

            cola = c.Hueso("cola", tronco, new Vector3(0f, g * 0.15f, -cl * 0.42f), new Vector3(f.Buscar("colaang").NSeguro(0, -8f), 0f, 0f));
            var tc = f.Buscar("colatipo");
            string forma = tc != null ? tc.S(0, "abanico") : "abanico";
            float aw = g * tc.NSeguro(1, 0.9f);
            if (forma == "horquilla")
                for (int s = -1; s <= 1; s += 2) c.Lamina(cola, 2, H * 0.01f, new Vector3(s * g * 0.1f, 0f, 0f), new Vector3(s * g * 0.5f, 0f, 0f), new Vector3(s * aw, 0f, -rabo), new Vector3(s * aw * 0.6f, 0f, -rabo * 0.9f));
            else if (forma == "larga")
            {
                c.Lamina(cola, 2, H * 0.015f, new Vector3(-g * 0.4f, 0f, 0f), new Vector3(g * 0.4f, 0f, 0f), new Vector3(aw * 0.35f, 0f, -rabo), new Vector3(-aw * 0.35f, 0f, -rabo));
            }
            else if (forma == "rueda")
            {
                for (int k = -4; k <= 4; k++)
                {
                    float gg = k * 20f * Mathf.Deg2Rad; var tip = new Vector3(Mathf.Sin(gg) * rabo, Mathf.Cos(gg) * rabo, -g * 0.3f);
                    c.Lamina(cola, k % 2 == 0 ? 2 : 1, H * 0.01f, Vector3.zero, tip + new Vector3(Mathf.Cos(gg), -Mathf.Sin(gg), 0f) * aw * 0.2f, tip * 1.05f, tip - new Vector3(Mathf.Cos(gg), -Mathf.Sin(gg), 0f) * aw * 0.2f);
                }
            }
            else if (forma == "penacho")
                for (int k = -1; k <= 1; k++) c.Elip(cola, 2, new Vector3(aw * 0.45f, g * 0.45f, rabo * 0.55f), new Vector3(k * aw * 0.3f, -g * 0.1f, -rabo * 0.4f), new Vector3(-18f, k * 14f, 0f));
            else c.Lamina(cola, 2, H * 0.015f, new Vector3(-g * 0.4f, 0f, 0f), new Vector3(g * 0.4f, 0f, 0f), new Vector3(aw, 0f, -rabo), new Vector3(0f, 0f, -rabo * 1.12f), new Vector3(-aw, 0f, -rabo));
            c.Punta(cola, new Vector3(0f, 0f, -rabo));
        }

        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            switch (clip)
            {
                case Clips.Quieto:
                    p.Dy = 0.01f * Marchas.Seno(t / 2.6f); p.Cabeza = 8f * Marchas.Seno(t / 2.2f); p.CabezaGiro = 30f * Marchas.Seno(t / 4.4f);
                    p.Cuello = 20f * Marchas.Seno(t / 3.3f); p.Cola = 8f * Marchas.Seno(t / 1.9f);
                    break;
                case Clips.Caminar:
                    if (f.Marcha == "vuelo" || f.Marcha == "planeo") Andar(c, metros, false, f.Marcha == "planeo" ? false : true, p);
                    else Andar(c, metros, false, f.Marcha == "saltitos", p);
                    break;
                case Clips.Correr:
                    if (f.Marcha == "vuelo" || f.Marcha == "planeo" || f.Reaccion == "vuela") Volar(metros, p, f.Marcha == "planeo");
                    else Andar(c, metros, true, f.Marcha == "saltitos", p);
                    break;
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g2);
                    p.Cuello = -25f * prep + 40f * g2; p.Cabeza = -10f * prep + 15f * g2; p.Boca = 20f * prep + 30f * g2; p.Dz = -0.12f * prep + 0.2f * g2; p.Dy = -0.06f * prep;
                    p.AlaPliegue = 1f - Mathf.Max(prep, g2) * 0.8f; p.AlaSube = 40f * prep - 15f * g2; p.Cola = 15f * prep;
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Cabeza = -30f * k; p.Cuello = -20f * k; p.Alabeo = 10f * k; p.AlaPliegue = 1f - Mathf.Abs(k) * 0.6f; p.AlaSube = 35f * k; p.Cola = 30f * k; p.Boca = 25f * Mathf.Abs(k);
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Cuello = 45f * k; p.Cabeza = 25f * k; p.AlaPliegue = 1f - 0.55f * k; p.AlaSube = -10f * k; p.Boca = 20f * k; p.Cola = -20f * k;
                    break;
                }
                default:
                {
                    float o = Marchas.Seno(t / 1.5f);
                    if (f.Reaccion == "vuela") { Volar(t * f.VelCorre, p, f.Marcha == "planeo"); }
                    else if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { p.AlaPliegue = 0.25f; p.AlaSube = 35f + 10f * o; p.Boca = 30f; p.Cuello = 18f; p.Cabeza = -12f; p.Cola = 20f; }
                    else if (f.Reaccion == "congela") { p.Dy = -0.2f; p.Cuello = -18f + o; p.Cabeza = 8f; p.Cola = -10f; }
                    else if (f.Reaccion == "huye") { p.CabezaGiro = 75f * o; p.Cuello = -20f; p.AlaPliegue = 0.8f; p.Cola = 18f; }
                    else if (f.Reaccion == "sumerge") { p.Dy = -0.3f; p.Cuello = 30f + 6f * o; p.Cabeza = 20f; }
                    else { p.Cabeza = 12f * o; p.CabezaGiro = 30f * o; p.Cuello = 20f * o; p.Cola = 9f * o; }
                    break;
                }
            }
        }

        void Volar(float metros, Postura p, bool planeo)
        {
            float hz = planeo ? 0.6f : 2f, ciclo = Mathf.Max(0.05f, f.VelCorre / hz), fase = metros / ciclo;
            float o = Marchas.Seno(fase);
            p.AlaPliegue = 0f; p.AlaSube = planeo ? 8f + 7f * o : 32f * o; p.Dy = planeo ? 0.02f * o : -0.08f * o;
            p.Cabeceo = 8f; p.Cuello = ang * 0.75f; p.Cabeza = -ang * 0.6f; p.Cola = 5f * o; p.Patas = 1f;
            p.Apoyado[0] = p.Apoyado[1] = false;
        }

        void Andar(CuerpoAnimal c, float metros, bool corre, bool saltos, Postura p)
        {
            float pata = (l1 + l2) * 0.9f;
            Marchas.Ciclo(pata, corre ? f.VelCorre : f.VelPaso, corre ? 0.45f : 0.62f, corre ? 0.7f : 0.55f, out var ciclo, out var rec, out var apoyo);
            float fase = metros / ciclo;
            for (int i = 0; i < 2; i++)
            {
                bool planta = Marchas.Pie(fase + (saltos ? 0f : i * 0.5f), rec, apoyo, pata * (saltos ? 0.3f : 0.18f), out var z, out var y);
                p.Pie[i] = new Vector3(0f, y / c.U, z / c.U); p.Apoyado[i] = planta;
            }
            float ola = Marchas.Seno(fase);
            if (saltos) { p.Dy = 0.25f * Mathf.Max(0f, Marchas.Seno(fase - apoyo)) - 0.05f; p.Cabeceo = 6f * ola; p.Cola = 14f * ola; p.AlaPliegue = 0.9f; p.AlaSube = 6f * Mathf.Abs(ola); }
            else
            {
                p.Dy = -0.04f - 0.02f * Mathf.Abs(ola); p.Alabeo = 6f * ola; p.Cabeza = 7f * Marchas.Seno(fase * 2f); p.Cuello = -7f * Marchas.Seno(fase * 2f); p.Cola = 6f * ola;
                if (corre) { p.Cabeceo = 14f; p.AlaPliegue = 0.75f; p.AlaSube = 10f + 8f * ola; }
            }
        }

        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            float u = c.U;
            tronco.localPosition = new Vector3(p.Dx * u, yt + p.Dy * u, p.Dz * u);
            tronco.localRotation = Quaternion.Euler(p.Cabeceo, p.Giro, p.Alabeo);
            for (int i = 0; i < 3; i++) cuello[i].localRotation *= Quaternion.Euler(p.Cuello / 3f, p.CuelloGiro / 3f, 0f);
            cabeza.localRotation *= Quaternion.Euler(p.Cabeza, p.CabezaGiro, p.CabezaAlabeo);
            mandibula.localRotation = Quaternion.Euler(p.Boca, 0f, 0f);
            cola.localRotation *= Quaternion.Euler(p.Cola, p.ColaGiro + p.ColaOnda * Marchas.Seno(p.ColaFase), 0f);
            var raiz = c.Modelo; var rot = raiz.rotation; var cuerpo = tronco.rotation;
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                var suelo = raiz.TransformPoint(pie[i] + p.Pie[i] * u);
                if (p.Patas > 0.5f) suelo = tronco.TransformPoint(new Vector3(s * g * 0.45f, -g * 1.05f - l1 * 0.3f, -l2 * 0.6f));
                Marchas.Resolver(a[i], b[i], l1, l2, suelo, cuerpo * new Vector3(0f, -0.2f, -1f), cuerpo);
                dedos[i].rotation = rot * Quaternion.Euler(p.Patas * 45f, 0f, 0f);

                float sube = p.AlaSube + (i == 1 ? p.AlaDesfase : 0f);
                float pl = Mathf.Clamp01(p.AlaPliegue);
                for (int k = 0; k < 3; k++)
                {
                    float e = sube * (k + 1) * 0.55f * Mathf.Deg2Rad, at = p.AlaBarrido * (k + 1) * 0.5f * Mathf.Deg2Rad;
                    var abierta = new Vector3(s * Mathf.Cos(e) * Mathf.Cos(at), Mathf.Sin(e), -Mathf.Sin(at));
                    var cerrada = k == 0 ? new Vector3(s * 0.18f, -0.22f, -1f) : k == 1 ? new Vector3(s * 0.04f, 0.16f, 1f) : new Vector3(-s * 0.06f, -0.24f, -1f);
                    var dir = Vector3.Slerp(abierta, cerrada.normalized, pl);
                    var canto = Vector3.Slerp(Vector3.forward, Vector3.up, pl);
                    canto = (canto - Vector3.Dot(canto, dir) * dir).normalized;
                    ala[i, k].rotation = cuerpo * Quaternion.LookRotation(canto, Vector3.Cross(canto, s * dir));
                }
            }
        }
    }
}
