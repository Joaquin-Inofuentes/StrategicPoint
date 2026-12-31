using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): pata delantera, pata trasera, lomo, cuello, cabeza, cola, ancho, separacion (0 erguido .. 1 reptante).
    // Huesos: tronco, pecho, cadera, cuello1, cuello2, cabeza, mandibula, orejaI/D, cola1..4, pata0..3_a/b/c (0 DI, 1 DD, 2 TI, 3 TD).
    public sealed class Cuadrupedo : EsqueletoAnimal
    {
        readonly Transform[] a = new Transform[4], b = new Transform[4], meta = new Transform[4];
        readonly float[] l1 = new float[4], l2 = new float[4], l3 = new float[4];
        readonly Vector3[] pie = new Vector3[4];
        Transform tronco, pecho, cadera, cuello1, cuello2, cabeza, mandibula;
        readonly Transform[] cola = new Transform[4];
        float H, hf, hr, L, W, ry, s, yTronco, ang;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto;
            hf = f.P(0) * H; hr = f.P(1) * H; L = f.P(2) * H; float cuello = f.P(3) * H, cab = f.P(4) * H, rabo = f.P(5) * H; W = f.P(6) * H; s = f.P(7);
            ry = W * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            float yf = hf * (1f - 0.55f * s), yr = hr * (1f - 0.55f * s);
            c.U = (hf + hr) * 0.5f;
            yTronco = (yf + yr) * 0.5f + ry * 0.35f;
            tronco = c.Hueso("tronco", c.Modelo, new Vector3(0f, yTronco, 0f));
            pecho = c.Hueso("pecho", tronco, new Vector3(0f, (yf - yr) * 0.5f, L * 0.5f));
            cadera = c.Hueso("cadera", tronco, new Vector3(0f, (yr - yf) * 0.5f, -L * 0.5f));
            float fp = f.Buscar("pecho").NSeguro(0, 1f), fc = f.Buscar("grupa").NSeguro(0, 1f);
            c.Elip(pecho, 0, new Vector3(W * 0.52f * fp, ry * 1.02f * fp, L * 0.34f), new Vector3(0f, 0f, -L * 0.08f));
            c.Elip(cadera, 0, new Vector3(W * 0.48f * fc, ry * 0.95f * fc, L * 0.33f), new Vector3(0f, 0f, L * 0.08f));
            c.Tubo(tronco, 0, new Vector3(0f, (yr - yf) * 0.5f, -L * 0.42f), new Vector3(0f, (yf - yr) * 0.5f, L * 0.42f), W * 0.42f * fc, W * 0.45f * fp);
            c.Elip(tronco, 1, new Vector3(W * 0.36f, ry * 0.45f, L * 0.36f), new Vector3(0f, -ry * 0.55f, 0f));

            // cuello y cabeza
            ang = f.Buscar("cuelloang").NSeguro(0, 40f);
            var gr = f.Buscar("cuellogrueso").NSeguro(0, 1f);
            float r0 = Mathf.Min(ry * 0.72f, Mathf.Max(cab * 0.34f, ry * 0.4f)) * gr, r1 = Mathf.Min(r0, cab * 0.24f * gr);
            var baseCuello = new Vector3(0f, ry * 0.3f, L * 0.1f);
            cuello1 = c.Hueso("cuello1", pecho, baseCuello, new Vector3(-ang, 0f, 0f));
            cuello2 = c.Hueso("cuello2", cuello1, new Vector3(0f, 0f, cuello * 0.5f));
            c.Tubo(cuello1, 0, Vector3.zero, new Vector3(0f, 0f, cuello * 0.54f), r0, (r0 + r1) * 0.5f);
            c.Tubo(cuello2, 0, Vector3.zero, new Vector3(0f, 0f, cuello * 0.52f), (r0 + r1) * 0.5f, r1);
            cabeza = c.Hueso("cabeza", cuello2, new Vector3(0f, 0f, cuello * 0.5f), new Vector3(ang, 0f, 0f));
            var hoc = f.Buscar("hocico");
            float d = cab * 0.62f, largoH = cab * hoc.NSeguro(0, 0.45f), grosorH = d * hoc.NSeguro(1, 0.28f);
            c.Elip(cabeza, 0, new Vector3(d * 0.45f, d * 0.45f, d * 0.55f), new Vector3(0f, 0f, d * 0.2f));
            c.Tubo(cabeza, 1, new Vector3(0f, -d * 0.08f, d * 0.55f), new Vector3(0f, -d * 0.16f, d * 0.55f + largoH), grosorH, grosorH * 0.6f);
            c.Elip(cabeza, 2, Vector3.one * grosorH * 0.35f, new Vector3(0f, -d * 0.12f, d * 0.55f + largoH));
            for (int i = -1; i <= 1; i += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.08f, new Vector3(i * d * 0.3f, d * 0.12f, d * 0.58f));
            mandibula = c.Hueso("mandibula", cabeza, new Vector3(0f, -d * 0.22f, d * 0.3f));
            c.Tubo(mandibula, 1, Vector3.zero, new Vector3(0f, -d * 0.05f, d * 0.2f + largoH * 0.85f), grosorH * 0.6f, grosorH * 0.3f);
            c.Punta(cabeza, new Vector3(0f, -d * 0.1f, d * 0.55f + largoH));
            Adornos.Cabeza(c, f, cabeza, d);

            // cola
            var rb = f.Buscar("rabo");
            float caida = rb.NSeguro(0, -25f), g0 = H * 0.06f * rb.NSeguro(1, 1f), g1 = H * 0.06f * rb.NSeguro(2, 0.4f);
            Transform padre = cadera; var pos = new Vector3(0f, ry * 0.3f, -L * 0.22f);
            for (int i = 0; i < 4; i++)
            {
                cola[i] = c.Hueso("cola" + (i + 1), padre, pos, new Vector3(i == 0 ? caida : rb.NSeguro(3, 0f), 0f, 0f));
                float len = rabo / 4f;
                c.Tubo(cola[i], i == 3 && f.Buscar("puntacola") != null ? 2 : 0, Vector3.zero, new Vector3(0f, 0f, -len * 1.05f),
                    Mathf.Lerp(g0, g1, i / 4f), Mathf.Lerp(g0, g1, (i + 1) / 4f));
                padre = cola[i]; pos = new Vector3(0f, 0f, -len);
            }
            c.Punta(padre, pos);
            var pen = f.Buscar("penacho");
            if (pen != null) { float t = pen.N(0, 1f) * H * 0.08f; c.Elip(padre, 2, new Vector3(t, t, t * 1.8f), pos); }
            var ab = f.Buscar("abanico");
            if (ab != null) { float t = ab.N(0, 0.14f) * H; for (int i = 1; i < 4; i++) c.Elip(cola[i], 1, new Vector3(t * (0.6f + i * 0.15f), t * 0.7f, rabo * 0.14f), new Vector3(0f, 0f, -rabo * 0.12f)); }

            Cuerpo(c, cuello, r0);

            // patas
            float gp = f.Buscar("patas").NSeguro(0, 1f) * Mathf.Max(W * 0.17f, H * 0.035f);
            var tipoPie = f.Buscar("pie");
            string tp = tipoPie != null ? tipoPie.S(0, "pata") : "pata";
            float tamPie = tipoPie.NSeguro(1, 1f);
            for (int i = 0; i < 4; i++)
            {
                bool del = i < 2; float lado = i % 2 == 0 ? -1f : 1f;
                float h = del ? hf : hr, total = h * f.Buscar("patas").NSeguro(1, 1.18f);   // 2.o dato de "patas": largo de la pata sobre su altura (menos = mas derecha)
                l3[i] = total * 0.17f; l1[i] = (total - l3[i]) * 0.5f; l2[i] = (total - l3[i]) * 0.5f;
                var tronc = del ? pecho : cadera;
                var junta = new Vector3(lado * W * 0.36f, -ry * 0.35f, 0f);
                a[i] = c.Hueso("pata" + i + "_a", tronc, junta);
                b[i] = c.Hueso("pata" + i + "_b", a[i], new Vector3(0f, -l1[i], 0f));
                meta[i] = c.Hueso("pata" + i + "_c", b[i], new Vector3(0f, -l2[i], 0f));
                float muslo = gp * (del ? 1.15f : 1.35f);
                c.Tubo(a[i], 0, new Vector3(0f, muslo * 0.4f, 0f), new Vector3(0f, -l1[i], 0f), muslo, gp * 0.85f);
                c.Tubo(b[i], 0, Vector3.zero, new Vector3(0f, -l2[i], 0f), gp * 0.8f, gp * 0.55f);
                c.Tubo(meta[i], f.Buscar("medias") != null ? 2 : 0, Vector3.zero, new Vector3(0f, -l3[i] + gp * 0.3f, 0f), gp * 0.55f, gp * 0.5f);
                float pr = gp * 0.75f * tamPie;
                if (tp == "pezuna") c.Tubo(meta[i], 2, new Vector3(0f, -l3[i], 0f), new Vector3(0f, -l3[i] + pr * 1.1f, 0f), pr, pr * 0.75f);
                else if (tp == "garra")
                {
                    c.Elip(meta[i], 0, new Vector3(pr, pr * 0.6f, pr), new Vector3(0f, -l3[i] + pr * 0.6f, pr * 0.3f));
                    for (int k = -1; k <= 1; k++) c.Tubo(meta[i], 2, new Vector3(k * pr * 0.5f, -l3[i] + pr * 0.3f, pr), new Vector3(k * pr * 0.8f, -l3[i], pr * 2.1f), pr * 0.22f, 0f);
                }
                else if (tp == "palmeada") c.Lamina(meta[i], 1, pr * 0.3f, new Vector3(-pr * 0.6f, -l3[i] + pr * 0.15f, 0f), new Vector3(pr * 0.6f, -l3[i] + pr * 0.15f, 0f), new Vector3(pr * 1.8f, -l3[i] + pr * 0.15f, pr * 2.2f), new Vector3(-pr * 1.8f, -l3[i] + pr * 0.15f, pr * 2.2f));
                else c.Elip(meta[i], 1, new Vector3(pr, pr * 0.7f, pr * 1.3f), new Vector3(0f, -l3[i] + pr * 0.7f, pr * 0.45f));
                c.Apoyo(meta[i], new Vector3(0f, -l3[i], 0f));
                // punto de apoyo en reposo, en el espacio del modelo
                float hx = lado * (W * 0.36f + s * total * 0.55f);
                pie[i] = new Vector3(hx, 0f, del ? L * 0.5f + H * 0.01f : -L * 0.5f - H * 0.01f);
            }
        }

        void Cuerpo(CuerpoAnimal c, float cuello, float r0)
        {
            var j = f.Buscar("joroba");
            if (j != null)
            {
                float t = j.N(0, 0.5f) * W; int n = (int)j.N(1, 1);
                for (int i = 0; i < n; i++)
                    c.Elip(n == 1 ? pecho : tronco, 0, new Vector3(t * 0.55f, t * 0.8f, t * 0.75f),
                        n == 1 ? new Vector3(0f, ry * 0.85f, -L * 0.12f) : new Vector3(0f, ry * 0.9f, Mathf.Lerp(L * 0.28f, -L * 0.28f, (float)i / (n - 1))));
            }
            var cap = f.Buscar("caparazon");
            if (cap != null)
            {
                float alto = cap.N(0, 1f) * ry, largo = cap.N(1, 1f) * L;
                c.Elip(tronco, 2, new Vector3(W * 0.66f, alto * 1.25f, largo * 0.72f), new Vector3(0f, ry * 0.35f, 0f));
                c.Elip(tronco, 1, new Vector3(W * 0.7f, ry * 0.25f, largo * 0.76f), new Vector3(0f, ry * 0.05f, 0f));
            }
            var puas = f.Buscar("puas");
            if (puas != null)
            {
                float t = puas.N(0, 0.5f) * W; int n = (int)puas.N(1, 18);
                for (int i = 0; i < n; i++)
                {
                    float u = (i % 6) / 5f, v = (i / 6) / Mathf.Max(1f, (n - 1) / 6);
                    float g = Mathf.Lerp(-70f, 70f, u) * Mathf.Deg2Rad;
                    var p = new Vector3(Mathf.Sin(g) * W * 0.42f, Mathf.Cos(g) * ry * 0.85f, Mathf.Lerp(L * 0.3f, -L * 0.45f, v));
                    c.Tubo(tronco, i % 2 == 0 ? 2 : 1, p, p + new Vector3(Mathf.Sin(g) * t, Mathf.Cos(g) * t, -t * 0.7f), W * 0.06f, 0f);
                }
            }
            var pl = f.Buscar("placas");
            if (pl != null)
            {
                float t = pl.N(0, 0.35f) * ry; int n = (int)pl.N(1, 6);
                for (int i = 0; i < n; i++)
                {
                    float z = Mathf.Lerp(L * 0.35f, -L * 0.45f, (float)i / Mathf.Max(1, n - 1));
                    c.Lamina(tronco, 2, W * 0.05f, new Vector3(0f, ry * 0.7f, z + L * 0.07f), new Vector3(0f, ry + t, z), new Vector3(0f, ry * 0.7f, z - L * 0.07f));
                }
            }
            var crin = f.Buscar("crin");
            if (crin != null)
            {
                float t = crin.N(0, 0.7f) * r0 * 2f;
                c.Lamina(cuello1, 2, r0 * 0.3f, new Vector3(0, r0 * 0.6f, 0), new Vector3(0, r0 + t, 0), new Vector3(0, r0 * 0.8f + t, cuello * 0.55f), new Vector3(0, r0 * 0.5f, cuello * 0.55f));
                c.Lamina(cuello2, 2, r0 * 0.25f, new Vector3(0, r0 * 0.4f, 0), new Vector3(0, r0 * 0.8f + t, 0), new Vector3(0, r0 * 0.5f + t * 0.6f, cuello * 0.55f), new Vector3(0, r0 * 0.3f, cuello * 0.55f));
            }
            var mel = f.Buscar("melena");
            if (mel != null)
            {
                float t = mel.N(0, 1.6f) * r0;
                c.Elip(cuello2, 2, new Vector3(t, t * 1.1f, t * 0.75f), new Vector3(0f, -t * 0.1f, cuello * 0.3f));
                c.Elip(cuello1, 2, new Vector3(t * 0.9f, t * 1.15f, t * 0.8f), new Vector3(0f, -t * 0.2f, cuello * 0.3f));
            }
            var pz = f.Buscar("panza");
            if (pz != null) { float t = pz.N(0, 1.2f); c.Elip(tronco, 0, new Vector3(W * 0.5f * t, ry * 0.9f * t, L * 0.4f), new Vector3(0f, -ry * 0.2f, 0f)); }
            var pap = f.Buscar("papada");
            if (pap != null) { float t = pap.N(0, 1f) * r0; c.Lamina(cuello1, 1, r0 * 0.3f, new Vector3(0, -r0 * 0.7f, 0), new Vector3(0, -r0 - t, cuello * 0.3f), new Vector3(0, -r0 * 0.5f, cuello * 0.75f)); }
            var mb = f.Buscar("membrana");
            if (mb != null)
            {
                float t = mb.N(0, 1f) * W;
                for (int i = -1; i <= 1; i += 2)
                    c.Lamina(tronco, 1, H * 0.015f, new Vector3(i * W * 0.35f, -ry * 0.3f, L * 0.45f), new Vector3(i * (W * 0.4f + t), -ry * 0.5f, L * 0.4f), new Vector3(i * (W * 0.4f + t), -ry * 0.5f, -L * 0.4f), new Vector3(i * W * 0.35f, -ry * 0.3f, -L * 0.45f));
            }
        }

        // ------------------------------------------------------------------ poses
        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            switch (clip)
            {
                case Clips.Quieto:
                    p.Dy = f.Buscar("erguido").NSeguro(0, 0f) + 0.008f * Marchas.Seno(t / 2.8f);   // parado, los pesados estiran las patas
                    p.Cuello = 6f * Marchas.Seno(t / 4f); p.Cabeza = 5f * Marchas.Seno(t / 2.6f); p.CabezaGiro = 14f * Marchas.Seno(t / 5.2f);
                    p.Cola = 6f * Marchas.Seno(t / 3f); p.ColaOnda = 9f; p.ColaFase = t / 2.4f; p.Orejas = 10f * Marchas.Seno(t / 1.7f);
                    break;
                case Clips.Caminar:
                    Andar(c, metros, false, p); break;
                case Clips.Correr:
                    Andar(c, metros, true, p); break;
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g);
                    p.Dz = -0.14f * prep + 0.2f * g; p.Dy = -0.09f * prep; p.Cabeceo = -6f * prep + 9f * g;
                    p.Cuello = -20f * prep + 24f * g; p.Cabeza = -8f * prep + 12f * g; p.Boca = 12f * prep + 38f * g;
                    p.Cola = 28f * prep - 10f * g; p.Orejas = 35f * (prep + g);
                    p.AlzarPie(1, 0f, 0.22f * prep, 0.28f * g);
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Alabeo = 7f * k; p.Cabeza = -28f * k; p.Cuello = -14f * k; p.Cola = 35f * k; p.Boca = 30f * Mathf.Abs(k); p.Dz = -0.06f * Mathf.Abs(k);
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Cuello = 28f * k; p.Cabeza = 18f * k; p.Boca = 22f * k; p.Cola = -20f * k; p.Lomo = -5f * k; p.Orejas = 40f * k;
                    break;
                }
                default: Reaccionar(t, p); break;
            }
        }

        void Andar(CuerpoAnimal c, float metros, bool corre, Postura p)
        {
            string m = f.Marcha == "salto" ? "salto" : f.Marcha == "reptar" ? "reptar" : !corre ? "paso" : f.Marcha == "galope" || f.Marcha == "nudillos" ? "galope" : "trote";
            float apoyoBase, paso, alto;
            switch (m)
            {
                case "paso": apoyoBase = 0.65f; paso = 0.45f; alto = 0.1f; break;
                case "trote": apoyoBase = 0.5f; paso = 0.55f; alto = 0.13f; break;
                case "galope": apoyoBase = 0.38f; paso = 0.6f; alto = 0.16f; break;
                case "salto": apoyoBase = 0.45f; paso = corre ? 0.55f : 0.45f; alto = corre ? 0.2f : 0.15f; break;
                default: apoyoBase = 0.65f; paso = 0.45f; alto = 0.16f; break;
            }
            float pata = Mathf.Min(hf, hr) * (1f - 0.3f * s);
            Marchas.Ciclo(pata, corre ? f.VelCorre : f.VelPaso, apoyoBase, paso, out var ciclo, out var rec, out var apoyo);
            float fase = metros / ciclo;
            for (int i = 0; i < 4; i++)
            {
                float d;
                switch (m)
                {
                    case "paso": d = i == 0 ? 0.25f : i == 1 ? 0.75f : i == 2 ? 0f : 0.5f; break;
                    case "galope": d = i == 0 ? 0.55f : i == 1 ? 0.7f : i == 2 ? 0f : 0.14f; break;
                    case "salto": d = i < 2 ? 0.45f : 0f; break;
                    default: d = i == 0 || i == 3 ? 0f : 0.5f; break;
                }
                bool planta = Marchas.Pie(fase + d, rec, apoyo, pata * alto, out var z, out var y);
                p.Pie[i] = new Vector3(0f, y / c.U, z / c.U); p.Apoyado[i] = planta;
            }
            float ola = Marchas.Seno(fase);
            if (m == "galope") { p.Cabeceo = 5f * ola; p.Dy = 0.05f * Mathf.Abs(ola) - 0.05f; p.Lomo = 8f * ola; }
            else if (m == "salto") { float vuelo = Mathf.Max(0f, Marchas.Seno(fase - apoyo)); p.Dy = (corre ? 0.22f : 0.12f) * vuelo - 0.04f; p.Cabeceo = -7f * Marchas.Seno(fase + 0.1f); p.Lomo = 6f * ola; }
            else if (m == "reptar") { p.Giro = 7f * ola; p.Onda = 1f; p.Dy = -0.02f; }
            else { p.Dy = -0.035f - 0.02f * Mathf.Abs(ola) * (corre ? 1.6f : 1f); p.Alabeo = 2f * ola; }
            p.Cuello = (corre ? 14f : 4f) + 5f * Marchas.Seno(fase * 2f); p.Cabeza = -(corre ? 10f : 2f);
            p.ColaOnda = corre ? 6f : 12f; p.ColaFase = fase; p.Cola = corre ? 22f : 6f * Marchas.Seno(fase * 2f); p.Orejas = corre ? 30f : 8f * ola;
        }

        void Reaccionar(float t, Postura p)
        {
            float o = Marchas.Seno(t / 1.6f);
            switch (f.Reaccion)
            {
                case "huye": p.Cuello = -18f; p.CabezaGiro = 55f * o; p.Orejas = -15f; p.Dy = -0.04f; p.Cola = 40f; break;
                case "congela": p.Dy = -0.13f; p.Cuello = -26f + o; p.Cabeza = 10f; p.Orejas = -22f; p.Cola = 18f; break;
                case "embiste": p.Cuello = 32f; p.Cabeza = 12f; p.Cabeceo = 6f; p.AlzarPie(0, 0f, 0.12f + 0.1f * o, 0.12f * Marchas.Seno(t * 1.4f)); p.Cola = 30f + 10f * o; break;
                case "enrosca": p.Dy = -0.3f; p.Lomo = 26f; p.Cuello = 62f; p.Cabeza = 48f; p.Cola = -35f; p.ColaGiro = 45f + 3f * o; break;
                case "ataca": p.Dy = -0.11f; p.Cuello = 12f; p.Cabeza = -10f; p.Boca = 26f + 8f * o; p.Orejas = 45f; p.Cola = 25f; p.ColaOnda = 22f; p.ColaFase = t; break;
                case "sumerge": p.Dy = -0.3f - 0.02f * o; p.Cuello = -14f; p.Cabeza = -10f; p.Cola = -12f; break;
                default: p.Cabeza = 8f * o; p.CabezaGiro = 22f * Marchas.Seno(t / 3.1f); p.Cola = 10f * o; p.Cuello = 9f * o; break;
            }
        }

        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            float u = c.U;
            tronco.localPosition = new Vector3(p.Dx * u, yTronco + p.Dy * u, p.Dz * u);
            tronco.localRotation = Quaternion.Euler(p.Cabeceo, p.Giro, p.Alabeo);
            pecho.localRotation = Quaternion.Euler(p.Lomo * 0.6f, -p.Giro * p.Onda, 0f);
            cadera.localRotation = Quaternion.Euler(-p.Lomo * 0.6f, p.Giro * p.Onda * 0.5f, 0f);
            cuello1.localRotation *= Quaternion.Euler(p.Cuello * 0.6f, p.CuelloGiro * 0.5f, 0f);
            cuello2.localRotation *= Quaternion.Euler(p.Cuello * 0.4f, p.CuelloGiro * 0.5f, 0f);
            cabeza.localRotation *= Quaternion.Euler(p.Cabeza, p.CabezaGiro, p.CabezaAlabeo);
            mandibula.localRotation = Quaternion.Euler(p.Boca, 0f, 0f);
            for (int i = 0; i < 4; i++)
                cola[i].localRotation *= Quaternion.Euler(p.Cola * (i == 0 ? 0.6f : 0.14f), p.ColaGiro * 0.6f + p.ColaOnda * Marchas.Seno(p.ColaFase - i * 0.15f), 0f);
            var oi = c.Hueso("orejaI"); var od = c.Hueso("orejaD");
            if (oi != null) { oi.localRotation *= Quaternion.Euler(-p.Orejas, 0f, 0f); od.localRotation *= Quaternion.Euler(-p.Orejas, 0f, 0f); }

            var raiz = c.Modelo;
            var rot = raiz.rotation;
            for (int i = 0; i < 4; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f; bool del = i < 2;
                var suelo = raiz.TransformPoint(pie[i] + p.Pie[i] * u);
                // el tramo final: casi vertical, con el corvejon hacia atras
                var tobillo = suelo + rot * new Vector3(0f, l3[i] * 0.94f, del ? -l3[i] * 0.1f : -l3[i] * 0.34f) * raiz.lossyScale.y;
                var polo = rot * Vector3.Lerp(del ? Vector3.back : Vector3.forward, new Vector3(lado, 1.2f, del ? -0.4f : 0.4f), s).normalized;
                Marchas.Resolver(a[i], b[i], l1[i], l2[i], tobillo, polo, rot);
                Marchas.Apuntar(meta[i], suelo - meta[i].position, rot);
            }
        }
    }

    public static class AdornoExtensiones
    {
        public static float NSeguro(this Adorno a, int i, float porDefecto) => a == null ? porDefecto : a.N(i, porDefecto);
    }
}
