using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): largo de pata, abdomen, torax, antena, pinza, ala, pares de patas (3..5).
    // Huesos: torax, cabeza, mandibula, abdomen, antenaI/D, brazo0/1_a/b, dedo0/1, ala0/1, pata0..9_a/b (par*2+lado), aguijon1..5.
    public sealed class Artropodo : EsqueletoAnimal
    {
        Transform torax, cabeza, mandibula, abdomen;
        readonly Transform[] antena = new Transform[2], brazo = new Transform[2], ante = new Transform[2], dedo = new Transform[2], ala = new Transform[2], cola = new Transform[5];
        Transform[] a = new Transform[0], b = new Transform[0];
        Vector3[] pie = new Vector3[0];
        float H, pata, l1, l2, yb;
        int pares;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto;
            pata = f.P(0) * H; float ab = f.P(1) * H, to = f.P(2) * H, an = f.P(3) * H, pz = f.P(4) * H, al = f.P(5) * H;
            pares = Mathf.Clamp(Mathf.RoundToInt(f.P(6, 3)), 2, 5);
            l1 = pata * 0.48f; l2 = pata * 0.62f; c.U = pata; yb = pata * f.Buscar("altura").NSeguro(0, 0.42f);
            float aw = to * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f), ah = to * 0.38f * f.Buscar("alto").NSeguro(0, 1f);
            torax = c.Hueso("torax", c.Modelo, new Vector3(0f, yb, 0f));
            c.Elip(torax, 0, new Vector3(aw, ah, to * 0.55f));
            cabeza = c.Hueso("cabeza", torax, new Vector3(0f, ah * 0.15f, to * 0.5f));
            float hr = to * 0.3f * f.Buscar("craneo").NSeguro(0, 1f);
            c.Elip(cabeza, 0, new Vector3(hr, hr * 0.85f, hr * 0.9f), new Vector3(0f, 0f, hr * 0.6f));
            var ojos = f.Buscar("ojos"); float oj = hr * ojos.NSeguro(0, 0.26f);
            var tallo = ojos != null && ojos.S(1, "") == "tallo";
            for (int i = -1; i <= 1; i += 2)
            {
                var o = new Vector3(i * hr * 0.65f, tallo ? hr * 1.6f : hr * 0.35f, hr * 1.1f);
                if (tallo) c.Tubo(cabeza, 1, new Vector3(i * hr * 0.4f, 0f, hr), o, hr * 0.12f, hr * 0.1f);
                c.Elip(cabeza, 2, Vector3.one * oj, o);
            }
            mandibula = c.Hueso("mandibula", cabeza, new Vector3(0f, -hr * 0.4f, hr * 1.2f));
            var mand = f.Buscar("mandibulas");
            float lm = hr * mand.NSeguro(0, 0.7f);
            for (int i = -1; i <= 1; i += 2)
            {
                c.Tubo(mandibula, 2, new Vector3(i * hr * 0.35f, 0f, 0f), new Vector3(i * (hr * 0.45f + lm * 0.2f), 0f, lm * 0.6f), hr * 0.16f, hr * 0.1f);
                c.Tubo(mandibula, 2, new Vector3(i * (hr * 0.45f + lm * 0.2f), 0f, lm * 0.6f), new Vector3(i * hr * 0.05f, 0f, lm * 1.1f), hr * 0.1f, 0f);
            }
            var asta = f.Buscar("cuerno");
            if (asta != null)
            {
                float t = asta.N(0, 1f) * to;
                c.Tubo(cabeza, 2, new Vector3(0f, hr * 0.4f, hr), new Vector3(0f, hr * 0.4f + t * 0.6f, hr + t * 0.6f), hr * 0.3f, hr * 0.16f);
                c.Tubo(cabeza, 2, new Vector3(0f, hr * 0.4f + t * 0.6f, hr + t * 0.6f), new Vector3(0f, hr * 0.4f + t * 1.1f, hr + t * 0.55f), hr * 0.16f, 0f);
            }
            c.Punta(cabeza, new Vector3(0f, 0f, hr * 1.6f + lm));

            abdomen = c.Hueso("abdomen", torax, new Vector3(0f, 0f, -to * 0.45f), new Vector3(f.Buscar("abdomenang").NSeguro(0, 0f), 0f, 0f));
            if (ab > 0.001f)
            {
                float gordo = f.Buscar("abdomengordo").NSeguro(0, 1f);
                c.Elip(abdomen, 1, new Vector3(aw * 0.95f * gordo, ah * 0.95f * gordo, ab * 0.5f), new Vector3(0f, 0f, -ab * 0.45f));
                var rayas = f.Buscar("rayas");
                if (rayas != null) for (int i = 0; i < 2; i++) c.Elip(abdomen, 2, new Vector3(aw * gordo * (0.98f - i * 0.12f), ah * gordo * (0.98f - i * 0.12f), ab * 0.07f), new Vector3(0f, 0f, -ab * (0.35f + i * 0.28f)));
                c.Punta(abdomen, new Vector3(0f, 0f, -ab * 0.95f));
                if (f.Buscar("aguijon") != null) c.Tubo(abdomen, 2, new Vector3(0f, 0f, -ab * 0.92f), new Vector3(0f, -ah * 0.15f, -ab * 0.92f - ab * f.Buscar("aguijon").N(0, 0.3f)), ah * 0.14f, 0f);
                var luz = f.Buscar("luz"); if (luz != null) c.Elip(abdomen, 2, new Vector3(aw * 0.8f, ah * 0.7f, ab * 0.22f) * luz.N(0, 1f), new Vector3(0f, -ah * 0.3f, -ab * 0.75f));
            }
            var esc = f.Buscar("elitros");
            if (esc != null)
            {
                float k = esc.N(0, 1f);
                for (int i = -1; i <= 1; i += 2) c.Elip(torax, esc.S(1, "") == "motas" ? 0 : 1, new Vector3(aw * 0.62f * k, ah * 0.95f * k, (ab * 0.55f + to * 0.2f) * k), new Vector3(i * aw * 0.45f, ah * 0.42f, -to * 0.35f - ab * 0.25f));
                if (esc.S(1, "") == "motas") for (int i = 0; i < 6; i++) c.Elip(torax, 2, Vector3.one * aw * 0.16f, new Vector3((i % 2 == 0 ? -1 : 1) * aw * 0.55f, ah * 1.3f, -to * 0.2f - ab * 0.22f * (i / 2)));
            }
            var cap = f.Buscar("caparazon");
            if (cap != null) c.Elip(torax, 1, new Vector3(aw * 1.15f, ah * 0.9f, to * 0.6f) * cap.N(0, 1f), new Vector3(0f, ah * 0.5f, -to * 0.05f));
            var ag = f.Buscar("cola");
            if (ag != null)
            {
                float largo = ag.N(0, 1.5f) * to;
                Transform padre = abdomen; var pos = new Vector3(0f, ah * 0.2f, -ab * 0.85f);
                for (int i = 0; i < 5; i++)
                {
                    cola[i] = c.Hueso("aguijon" + (i + 1), padre, pos, new Vector3(i == 0 ? 25f : 33f, 0f, 0f));
                    c.Tubo(cola[i], 0, Vector3.zero, new Vector3(0f, 0f, -largo / 5f * 1.15f), ah * (0.42f - i * 0.045f), ah * (0.38f - i * 0.045f));
                    padre = cola[i]; pos = new Vector3(0f, 0f, -largo / 5f);
                }
                c.Tubo(padre, 2, pos, pos + new Vector3(0f, largo * 0.14f, -largo * 0.16f), ah * 0.22f, 0f);
                c.Punta(padre, pos + new Vector3(0f, largo * 0.14f, -largo * 0.16f));
            }
            var seg = f.Buscar("segmentos");
            if (seg != null) for (int i = 0; i < (int)seg.N(0, 3); i++) c.Elip(abdomen, i % 2 == 0 ? 0 : 1, new Vector3(aw * (1.1f - i * 0.14f), ah * 0.8f, ab * 0.17f), new Vector3(0f, 0f, -ab * (0.12f + i * 0.24f)));
            var abanico = f.Buscar("abanico");
            if (abanico != null) for (int i = -2; i <= 2; i++) c.Elip(abdomen, 0, new Vector3(aw * 0.3f, ah * 0.14f, ab * 0.22f) * abanico.N(0, 1f), new Vector3(i * aw * 0.35f, 0f, -ab * 0.95f), new Vector3(0f, -i * 20f, 0f));

            float ga = Mathf.Max(to * 0.07f, H * 0.012f) * f.Buscar("patas").NSeguro(0, 1f);
            a = new Transform[pares * 2]; b = new Transform[pares * 2]; pie = new Vector3[pares * 2];
            for (int i = 0; i < pares; i++)
                for (int l = 0; l < 2; l++)
                {
                    int k = i * 2 + l; float lado = l == 0 ? -1f : 1f;
                    float z = pares == 1 ? 0f : Mathf.Lerp(to * 0.35f, -to * 0.4f, (float)i / (pares - 1));
                    bool salta = f.Buscar("saltadora") != null && i == pares - 1;
                    float k1 = salta ? f.Buscar("saltadora").N(0, 1.6f) : 1f;
                    a[k] = c.Hueso("pata" + k + "_a", torax, new Vector3(lado * aw * 0.8f, -ah * 0.3f, z));
                    b[k] = c.Hueso("pata" + k + "_b", a[k], new Vector3(0f, -l1 * k1, 0f));
                    c.Tubo(a[k], 0, Vector3.zero, new Vector3(0f, -l1 * k1, 0f), ga * (salta ? 2f : 1.2f), ga * 0.8f);
                    c.Tubo(b[k], 2, Vector3.zero, new Vector3(0f, -l2 * k1, 0f), ga * 0.8f, ga * 0.3f);
                    c.Apoyo(b[k], new Vector3(0f, -l2 * k1, 0f));
                    float abre = pares == 1 ? 0f : Mathf.Lerp(1f, -1f, (float)i / (pares - 1));
                    pie[k] = new Vector3(lado * (aw * 0.8f + pata * 0.55f), 0f, z + abre * pata * 0.35f);
                }

            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                if (an > 0.001f)
                {
                    antena[i] = c.Hueso(i == 0 ? "antenaI" : "antenaD", cabeza, new Vector3(lado * hr * 0.35f, hr * 0.6f, hr * 1.1f));
                    var m = new Vector3(lado * an * 0.25f, an * 0.45f, an * 0.45f); var tip = m + new Vector3(lado * an * 0.2f, f.Buscar("antenacaida").NSeguro(0, 0.1f) * an, an * 0.45f);
                    c.Tubo(antena[i], 2, Vector3.zero, m, hr * 0.09f, hr * 0.07f); c.Tubo(antena[i], 2, m, tip, hr * 0.07f, hr * 0.04f);
                    var maza = f.Buscar("maza"); if (maza != null) c.Elip(antena[i], 2, Vector3.one * hr * maza.N(0, 0.3f), tip);
                    c.Punta(antena[i], tip);
                }
                if (pz > 0.001f)
                {
                    brazo[i] = c.Hueso("brazo" + i + "_a", torax, new Vector3(lado * aw * 0.75f, -ah * 0.1f, to * 0.4f));
                    ante[i] = c.Hueso("brazo" + i + "_b", brazo[i], new Vector3(lado * pz * 0.35f, 0f, pz * 0.3f));
                    float gg = ga * 1.7f;
                    c.Tubo(brazo[i], 0, Vector3.zero, new Vector3(lado * pz * 0.35f, 0f, pz * 0.3f), gg, gg);
                    var mantis = f.Buscar("mantis") != null;
                    float grande = f.Buscar("desigual") != null && i == 1 ? f.Buscar("desigual").N(0, 1.8f) : 1f;
                    c.Tubo(ante[i], 0, Vector3.zero, new Vector3(-lado * pz * 0.05f, mantis ? pz * 0.45f : 0f, pz * 0.35f), gg, gg * 1.1f);
                    var mano = new Vector3(-lado * pz * 0.05f, mantis ? pz * 0.45f : 0f, pz * 0.35f);
                    c.Elip(ante[i], 0, new Vector3(pz * 0.14f, pz * 0.09f, pz * 0.24f) * grande, mano + new Vector3(0f, 0f, pz * 0.14f));
                    c.Tubo(ante[i], 2, mano + new Vector3(lado * pz * 0.06f, 0f, pz * 0.25f), mano + new Vector3(0f, 0f, pz * 0.55f * grande), pz * 0.06f * grande, 0f);
                    dedo[i] = c.Hueso("dedo" + i, ante[i], mano + new Vector3(-lado * pz * 0.08f, 0f, pz * 0.22f));
                    c.Tubo(dedo[i], 2, Vector3.zero, new Vector3(lado * pz * 0.03f, 0f, pz * 0.32f * grande), pz * 0.055f * grande, 0f);
                    c.Punta(ante[i], mano + new Vector3(0f, 0f, pz * 0.55f * grande));
                }
                if (al > 0.001f)
                {
                    ala[i] = c.Hueso("ala" + i, torax, new Vector3(lado * aw * 0.35f, ah * 0.85f, to * 0.1f));
                    var forma = f.Buscar("alas");
                    float ancho = al * forma.NSeguro(0, 0.35f);
                    int col = forma != null ? (int)forma.N(1, 1) : 1;
                    c.Lamina(ala[i], col, H * 0.006f, Vector3.zero, new Vector3(lado * al * 0.6f, 0f, ancho * 0.6f), new Vector3(lado * al, 0f, ancho * 0.15f), new Vector3(lado * al * 0.85f, 0f, -ancho * 0.55f), new Vector3(lado * al * 0.3f, 0f, -ancho * 0.45f));
                    if (forma != null && forma.S(2, "") == "cuatro") c.Lamina(ala[i], 2, H * 0.006f, new Vector3(0f, -H * 0.008f, -to * 0.1f), new Vector3(lado * al * 0.65f, -H * 0.008f, -ancho * 0.5f), new Vector3(lado * al * 0.55f, -H * 0.008f, -ancho * 1.4f), new Vector3(lado * al * 0.15f, -H * 0.008f, -ancho * 1.1f));
                    c.Punta(ala[i], new Vector3(lado * al, 0f, 0f));
                }
            }
        }

        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            p.AlaPliegue = 1f;
            switch (clip)
            {
                case Clips.Quieto:
                    p.Dy = 0.012f * Marchas.Seno(t / 2f); p.Antena = 16f * Marchas.Seno(t / 1.8f); p.AntenaGiro = 12f * Marchas.Seno(t / 2.7f); p.CabezaGiro = 8f * Marchas.Seno(t / 3f); p.Cabeza = 6f * Marchas.Seno(t / 2.4f);
                    p.Pinza = 14f * Marchas.Seno(t / 1.5f); p.Boca = 6f * Marchas.Seno(t / 0.9f); p.Cola = 6f * Marchas.Seno(t / 2f);
                    break;
                case Clips.Caminar: Andar(c, metros, false, p); break;
                case Clips.Correr:
                    if (f.Marcha == "vuelo") { Volar(metros, p); break; }
                    Andar(c, metros, true, p); break;
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g);
                    p.Dz = -0.1f * prep + 0.16f * g; p.Dy = 0.06f * prep - 0.04f * g; p.Cabeceo = -10f * prep + 8f * g; p.Pinza = 40f * prep - 5f * g; p.PinzaAlza = 40f * prep - 10f * g; p.Boca = 30f * g; p.Cola = 20f * prep - 30f * g; p.Antena = -30f * prep;
                    p.AlzarPie(0, 0f, 0.3f * prep, 0.2f * g); p.AlzarPie(1, 0f, 0.3f * prep, 0.2f * g);
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Alabeo = 12f * k; p.Antena = 40f * k; p.Cabeza = -25f * k; p.Cola = 30f * k; p.Pinza = 40f * k; p.Cabeceo = -8f * k;
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Antena = -40f * k; p.Cabeza = 25f * k; p.Cola = -30f * k; p.Pinza = 25f * k; p.Patas = k;
                    break;
                }
                default:
                {
                    float o = Marchas.Seno(t / 1.2f);
                    if (f.Reaccion == "vuela") Volar(t * f.VelCorre, p);
                    else if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { p.PinzaAlza = 38f; p.Pinza = 25f + 10f * o; p.Cabeceo = -12f; p.Boca = 25f; p.Cola = 25f + 5f * o; p.AlzarPie(0, 0f, 0.35f, 0.1f); p.AlzarPie(1, 0f, 0.35f, 0.1f); }
                    else if (f.Reaccion == "congela") { p.Dy = -0.14f; p.Antena = -35f + o; p.Cabeza = 8f; p.Pinza = -10f; }
                    else if (f.Reaccion == "enrosca") { p.Cabeza = 55f; p.Lomo = 45f; p.Cola = 30f; p.Antena = -55f + o; p.Dy = -0.18f; }
                    else if (f.Reaccion == "sumerge") { p.Dy = -0.26f; p.Antena = 20f * o; p.Cabeza = -10f; }
                    else if (f.Reaccion == "huye") { p.Antena = 30f * o; p.Cabeceo = 8f; p.Dy = 0.05f * o; p.Boca = 10f; p.Cola = 15f; }
                    else { p.Antena = 25f * o; p.AntenaGiro = 20f * o; p.CabezaGiro = 15f * o; p.Pinza = 18f * o; }
                    break;
                }
            }
        }

        void Volar(float metros, Postura p)
        {
            float ciclo = Mathf.Max(0.02f, f.VelCorre / 3f), fase = metros / ciclo;
            p.AlaPliegue = 0f; p.AlaSube = 30f * Marchas.Seno(fase); p.Dy = 0.2f + 0.05f * Marchas.Seno(fase * 0.5f); p.Patas = 1f; p.Antena = 12f; p.Cabeceo = 6f;
            for (int i = 0; i < pares * 2; i++) p.Apoyado[i] = false;
        }

        void Andar(CuerpoAnimal c, float metros, bool corre, Postura p)
        {
            bool salta = f.Marcha == "salto";
            Marchas.Ciclo(pata, corre ? f.VelCorre : f.VelPaso, salta ? 0.4f : 0.62f, corre ? 0.6f : 0.45f, out var ciclo, out var rec, out var apoyo);
            rec = Mathf.Min(rec, pata * 0.5f); apoyo = rec / ciclo;
            float fase = metros / ciclo;
            for (int i = 0; i < pares; i++)
                for (int l = 0; l < 2; l++)
                {
                    int k = i * 2 + l;
                    float d = salta ? (i == pares - 1 ? 0f : 0.5f) : f.Marcha == "onda" ? (float)i / pares + l * 0.5f : ((i + l) % 2) * 0.5f;
                    bool planta = Marchas.Pie(fase + d, rec, apoyo, pata * 0.18f, out var z, out var y);
                    p.Pie[k] = f.Marcha == "lateral" ? new Vector3(z * 0.5f / c.U, y / c.U, z / c.U) : new Vector3(0f, y / c.U, z / c.U);
                    p.Apoyado[k] = planta;
                    if (f.Marcha == "lateral") p.Pie[k].x = 0f;
                }
            float ola = Marchas.Seno(fase);
            if (salta) { p.Dy = (corre ? 0.3f : 0.18f) * Mathf.Max(0f, Marchas.Seno(fase - apoyo)) - 0.04f; p.Cabeceo = -8f * ola; }
            else { p.Dy = -0.03f - 0.015f * Mathf.Abs(ola); p.Alabeo = 2.5f * ola; p.Giro = 3f * ola; }
            p.Antena = 14f * Marchas.Seno(fase * 0.7f); p.Pinza = 8f * ola; p.Cola = 5f * ola; p.Cabeza = 3f * ola;
        }

        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            float u = c.U;
            torax.localPosition = new Vector3(p.Dx * u, yb + p.Dy * u, p.Dz * u);
            torax.localRotation = Quaternion.Euler(p.Cabeceo, p.Giro, p.Alabeo);
            cabeza.localRotation = Quaternion.Euler(p.Cabeza + p.Cuello, p.CabezaGiro + p.CuelloGiro, p.CabezaAlabeo);
            mandibula.localRotation = Quaternion.Euler(p.Boca * 0.6f, 0f, 0f);
            abdomen.localRotation *= Quaternion.Euler(-p.Lomo, p.ColaGiro * 0.3f, 0f);
            if (cola[0] != null) for (int i = 0; i < 5; i++) cola[i].localRotation *= Quaternion.Euler(p.Cola * 0.3f, p.ColaGiro * 0.2f + p.ColaOnda * Marchas.Seno(p.ColaFase - i * 0.15f) * 0.4f, 0f);
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                if (antena[i] != null) antena[i].localRotation = Quaternion.Euler(-p.Antena - (i == 1 ? p.AlaDesfase * 0.3f : 0f), lado * p.AntenaGiro, 0f);
                if (brazo[i] != null)
                {
                    brazo[i].localRotation = Quaternion.Euler(-p.PinzaAlza, -lado * p.Pinza * 0.25f, 0f);
                    ante[i].localRotation = Quaternion.Euler(-p.PinzaAlza * 0.35f, -lado * p.Pinza * 0.2f, 0f);
                    dedo[i].localRotation = Quaternion.Euler(0f, -lado * Mathf.Max(-8f, p.Pinza), 0f);
                }
                if (ala[i] != null)
                {
                    float pl = p.AlaPliegue;
                    float sube = p.AlaSube + (i == 1 ? p.AlaDesfase : 0f);
                    ala[i].localRotation = Quaternion.Euler(0f, lado * (78f * pl + p.AlaBarrido), lado * (sube + 6f * pl));
                }
            }
            var rot = c.Modelo.rotation; var cuerpo = torax.rotation;
            for (int k = 0; k < a.Length; k++)
            {
                float lado = k % 2 == 0 ? -1f : 1f;
                var suelo = c.Modelo.TransformPoint(pie[k] + p.Pie[k] * u);
                if (p.Patas > 0f)
                {
                    var recogida = torax.TransformPoint(new Vector3(lado * pata * 0.28f, -yb * 0.5f, pie[k].z * 0.5f));
                    suelo = Vector3.Lerp(suelo, recogida, p.Patas);
                }
                float l1k = -b[k].localPosition.y, l2k = -c.Apoyos[k].localPosition.y;
                Marchas.Resolver(a[k], b[k], l1k, l2k, suelo, cuerpo * new Vector3(lado, 1.6f, 0f), cuerpo);
            }
        }
    }
}
