using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): largo, grosor, afinado de la cola (0..1 radio final/radio), cabeza.
    // Huesos: cabeza, s1..s12 (hacia atras). Adornos: capucha, cascabel, patas:pares:largo, concha:tam, antenas:largo, anillos, babosa, pinzas.
    public sealed class Cadena : EsqueletoAnimal
    {
        public const int N = 12;
        readonly Transform[] s = new Transform[N];
        readonly float[] r = new float[N + 1];
        Transform cabeza;
        Transform[] patas = new Transform[0];
        float L, seg, H;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto; L = f.P(0) * H; float grosor = f.P(1) * H, fin = f.P(2), cab = f.P(3) * H;
            seg = L / N; c.U = Mathf.Max(seg * 2f, H * 0.3f);
            for (int i = 0; i <= N; i++) r[i] = grosor * 0.5f * Mathf.Lerp(1f, fin, Mathf.Pow((float)i / N, 1.4f));
            cabeza = c.Hueso("cabeza", c.Modelo, new Vector3(0f, r[0], L * 0.5f));
            float hr = cab * 0.5f;
            c.Elip(cabeza, 0, new Vector3(hr * 0.85f, Mathf.Min(hr * 0.7f, r[0] * 1.15f), hr * 1.15f), new Vector3(0f, 0f, hr * 0.8f));
            for (int i = -1; i <= 1; i += 2) c.Elip(cabeza, 2, Vector3.one * hr * 0.17f, new Vector3(i * hr * 0.6f, hr * 0.28f, hr * 1.25f));
            if (f.Familia == "serpientes") c.Lamina(cabeza, 2, hr * 0.06f, new Vector3(-hr * 0.06f, -hr * 0.15f, hr * 1.8f), new Vector3(hr * 0.06f, -hr * 0.15f, hr * 1.8f), new Vector3(hr * 0.2f, -hr * 0.15f, hr * 2.4f), new Vector3(0f, -hr * 0.15f, hr * 2.15f), new Vector3(-hr * 0.2f, -hr * 0.15f, hr * 2.4f));
            c.Punta(cabeza, new Vector3(0f, 0f, hr * 1.9f));
            var boca = c.Hueso("mandibula", cabeza, new Vector3(0f, -hr * 0.3f, hr * 0.5f));
            c.Elip(boca, 1, new Vector3(hr * 0.55f, Mathf.Min(hr * 0.22f, r[0] * 0.4f), hr * 0.85f), new Vector3(0f, 0f, hr * 0.55f));
            var cap = f.Buscar("capucha");
            var ant = f.Buscar("antenas");
            if (ant != null)
                for (int i = -1; i <= 1; i += 2)
                {
                    var h = c.Hueso(i < 0 ? "antenaI" : "antenaD", cabeza, new Vector3(i * hr * 0.4f, hr * 0.5f, hr));
                    var tip = new Vector3(i * ant.N(0, 1f) * hr * 0.5f, ant.N(0, 1f) * hr * 1.6f, ant.N(0, 1f) * hr * 0.6f);
                    c.Tubo(h, 1, Vector3.zero, tip, hr * 0.12f, hr * 0.08f); c.Elip(h, 2, Vector3.one * hr * 0.14f, tip); c.Punta(h, tip);
                }
            var mand = f.Buscar("pinzas");
            if (mand != null) for (int i = -1; i <= 1; i += 2) c.Tubo(cabeza, 2, new Vector3(i * hr * 0.6f, -hr * 0.2f, hr * 1.4f), new Vector3(i * hr * 0.15f, -hr * 0.3f, hr * (1.6f + mand.N(0, 1f))), hr * 0.18f, 0f);

            Transform padre = cabeza; var pos = Vector3.zero;
            var anillos = f.Buscar("anillos");
            for (int i = 0; i < N; i++)
            {
                s[i] = c.Hueso("s" + (i + 1), padre, pos);
                int col = anillos != null && i % (int)anillos.N(0, 2) == 0 ? 2 : 0;
                c.Tubo(s[i], col, new Vector3(0f, 0f, seg * 0.08f), new Vector3(0f, r[i + 1] - r[i], -seg * 1.08f), r[i], r[i + 1]);
                if (col == 0) c.Elip(s[i], 1, new Vector3(r[i] * 0.75f, r[i] * 0.45f, seg * 0.6f), new Vector3(0f, -r[i] * 0.55f, -seg * 0.5f));
                padre = s[i]; pos = new Vector3(0f, r[i + 1] - r[i], -seg);
                if (i == 1 || i == 4 || i == 7 || i == 10) c.Apoyo(s[i], new Vector3(0f, -r[i] + (r[i + 1] - r[i]) * 0.5f, -seg * 0.5f));
            }
            c.Punta(s[N - 1], pos);
            if (cap != null)
            {
                float t = cap.N(0, 2.5f) * r[0];
                c.Lamina(s[0], 0, r[0] * 0.5f, new Vector3(-r[0], 0f, seg * 0.4f), new Vector3(-t, r[0] * 0.2f, -seg * 0.3f), new Vector3(-t * 0.7f, 0f, -seg * 1.3f), new Vector3(t * 0.7f, 0f, -seg * 1.3f), new Vector3(t, r[0] * 0.2f, -seg * 0.3f), new Vector3(r[0], 0f, seg * 0.4f));
            }
            var cas = f.Buscar("cascabel");
            if (cas != null) for (int i = 0; i < 3; i++) c.Elip(s[N - 1], 2, Vector3.one * (r[N] + r[0] * 0.35f - i * r[0] * 0.07f) * cas.N(0, 1f), pos + new Vector3(0f, r[0] * 0.1f, -i * r[0] * 0.45f));
            var con = f.Buscar("concha");
            if (con != null)
            {
                float t = con.N(0, 2.5f) * r[0];
                var h = c.Hueso("concha", s[4], new Vector3(0f, r[4] * 0.8f, -seg * 0.5f));
                if (con.S(1, "espiral") == "cono") { c.Tubo(h, 2, Vector3.zero, new Vector3(0f, t * 1.4f, -t * 1.2f), t * 0.8f, 0f); }
                else
                {
                    c.Elip(h, 2, new Vector3(t * 0.6f, t, t), new Vector3(0f, t * 0.8f, 0f));
                    for (int i = -1; i <= 1; i += 2) { c.Elip(h, 1, new Vector3(t * 0.12f, t * 0.55f, t * 0.55f), new Vector3(i * t * 0.55f, t * 0.8f, 0f)); c.Elip(h, 2, new Vector3(t * 0.1f, t * 0.25f, t * 0.25f), new Vector3(i * t * 0.65f, t * 0.75f, t * 0.05f)); }
                }
                c.Punta(h, new Vector3(0f, t * 1.8f, 0f));
            }
            var pt = f.Buscar("patas");
            if (pt != null)
            {
                int pares = Mathf.Clamp((int)pt.N(0, 10), 3, N - 1); float largo = pt.N(1, 1.6f) * r[0];
                patas = new Transform[pares * 2];
                for (int i = 0; i < pares; i++)
                    for (int l = 0; l < 2; l++)
                    {
                        int si = i * (N - 1) / pares; float lado = l == 0 ? -1f : 1f;
                        var h = patas[i * 2 + l] = c.Hueso("pie" + i + "_" + l, s[si], new Vector3(lado * r[si] * 0.8f, 0f, -seg * 0.5f));
                        c.Tubo(h, 1, Vector3.zero, new Vector3(lado * largo * 0.7f, -r[si] * 0.2f, 0f), r[0] * 0.18f, r[0] * 0.14f);
                        c.Tubo(h, 1, new Vector3(lado * largo * 0.7f, -r[si] * 0.2f, 0f), new Vector3(lado * largo, -r[si], 0f), r[0] * 0.14f, 0f);
                    }
            }
            var cl = f.Buscar("pelos");
            if (cl != null)
                for (int i = 0; i < N; i++) for (int k = -2; k <= 2; k++)
                { float g = k * 34f * Mathf.Deg2Rad; var p0 = new Vector3(Mathf.Sin(g) * r[i], Mathf.Cos(g) * r[i], -seg * 0.5f); c.Tubo(s[i], 2, p0, p0 * 1f + new Vector3(Mathf.Sin(g), Mathf.Cos(g), 0f) * cl.N(0, 0.7f) * r[0], r[0] * 0.08f, 0f); }
        }

        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            float quieta = 26f;
            switch (clip)
            {
                case Clips.Quieto:
                    p.Onda = quieta; p.OndaFase = 0.08f * Marchas.Seno(t / 4f); p.Cabeza = 8f * Marchas.Seno(t / 2.2f); p.CabezaGiro = 22f * Marchas.Seno(t / 3.3f);
                    p.Erguir = 0.14f + 0.08f * Marchas.Seno(t / 2.8f);
                    break;
                case Clips.Caminar: case Clips.Correr:
                {
                    bool corre = clip == Clips.Correr;
                    float ciclo = Mathf.Max(L * 0.55f, (corre ? f.VelCorre : f.VelPaso) / (f.Marcha == "acordeon" ? 0.9f : 1.3f));
                    p.OndaFase = metros / ciclo; p.Cabeza = 3f * Marchas.Seno(p.OndaFase * 2f);
                    if (f.Marcha == "acordeon") { p.OndaVertical = corre ? 1f : 0.7f; p.Onda = 6f; }
                    else p.Onda = corre ? 46f : 34f;
                    p.Patas = 1f;
                    break;
                }
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g);
                    p.Erguir = 0.14f + 0.8f * prep + 0.45f * g; p.Onda = quieta + 16f * prep - 14f * g; p.Cabeza = -15f * prep + 25f * g; p.Boca = 45f * g; p.Dz = -0.3f * prep + 0.9f * g;
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Onda = quieta + 25f * k; p.OndaFase = 0.25f * k; p.Cabeza = -35f * k; p.CabezaGiro = 30f * k; p.Erguir = 0.14f + 0.35f * Mathf.Abs(k);
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Onda = Mathf.Lerp(quieta, 12f, k); p.OndaFase = 0.25f * k; p.Erguir = 0.14f * (1f - k); p.CabezaGiro = 35f * k;
                    break;
                }
                default:
                {
                    float o = Marchas.Seno(t / 1.3f);
                    if (f.Reaccion == "enrosca") { p.Enroscar = 0.95f; p.CabezaGiro = 6f * o; }
                    else if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { p.Erguir = 0.85f + 0.05f * o; p.Onda = 34f; p.Cabeza = 8f; p.CabezaGiro = 15f * o; }
                    else if (f.Reaccion == "congela") { p.Onda = 8f; p.Cabeza = -4f + o; p.Erguir = 0.04f; }
                    else if (f.Reaccion == "sumerge") { p.Onda = 40f; p.OndaFase = t; }
                    else { p.Onda = 34f; p.OndaFase = t * 1.1f; p.CabezaGiro = 30f * o; p.Erguir = 0.3f; }
                    break;
                }
            }
        }

        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            var raiz = c.Modelo; var rot = raiz.rotation;
            c.Hueso("mandibula").localRotation = Quaternion.Euler(p.Boca, 0f, 0f);
            float esc = raiz.lossyScale.y;
            // alturas de las articulaciones: el frente se levanta con Erguir; el acordeon hace lomos hacia arriba
            float alzado = p.Erguir * L * 0.24f;
            float Alto(int i)
            {
                float y = r[i];
                const int frente = 5;
                if (i < frente) y += alzado * (1f - (float)i / frente) * (1f - (float)i / frente * 0.2f);
                if (p.OndaVertical > 0f && i > 0 && i < N) y += p.OndaVertical * seg * 0.85f * Mathf.Max(0f, Marchas.Seno(p.OndaFase - i / 6f));
                return y + Mathf.Max(0f, p.Dy) * c.U * Mathf.Min(1f, i / 3f);
            }
            float Rumbo(int i)
            {
                float g = p.Onda * Marchas.Seno(p.OndaFase - (float)i / N * 1.4f) * Mathf.Clamp01(0.35f + i / 5f);
                if (p.Enroscar > 0f) g = Mathf.Lerp(g, i * 46f - 80f, p.Enroscar);
                return g + p.Giro * Mathf.Sin(i);
            }
            cabeza.localPosition = new Vector3(p.Dx * c.U, Alto(0), L * 0.5f * (1f - p.Enroscar * 0.7f) + p.Dz * c.U * 0.4f);
            cabeza.localRotation = Quaternion.Euler(p.Cabeza, p.CabezaGiro, p.CabezaAlabeo);
            for (int i = 0; i < N; i++)
            {
                float dy = Mathf.Clamp(Alto(i + 1) - r[i + 1] - (Alto(i) - r[i]), -seg * 0.85f, seg * 0.85f);
                float h = Mathf.Sqrt(Mathf.Max(0f, 1f - dy * dy / (seg * seg)));
                float g = Rumbo(i) * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Sin(g) * h, dy / seg, -Mathf.Cos(g) * h);
                Marchas.Eslabon(s[i], rot * dir, rot * Vector3.up);
            }
            if (patas.Length > 0)
                for (int i = 0; i < patas.Length; i++)
                {
                    float lado = i % 2 == 0 ? -1f : 1f, fase = p.OndaFase * 2f - (i / 2) * 0.17f + (i % 2) * 0.5f;
                    float o = p.Patas > 0.5f ? 28f : p.Patas * 40f;
                    patas[i].localRotation = Quaternion.Euler(0f, o * Marchas.Seno(fase), lado * (p.Patas > 0.5f ? Mathf.Max(0f, Marchas.Seno(fase + 0.25f)) * 14f : 0f));
                }
            for (int i = 0; i < c.Apoyos.Count; i++)
            {
                int si = 1 + i * 3;
                p.Apoyado[i] = p.Apoyado[i] && p.OndaVertical <= 0f && p.Enroscar < 0.1f && (si >= 5 || p.Erguir < 0.05f);
            }
        }
    }
}
