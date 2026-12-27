using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): largo de brazo, grosor, nucleo, cantidad de brazos (5..10).
    // Huesos: nucleo, manto, br<j>_<k> (5 eslabones), faldon<j> (medusas). Adornos: medusa, estrella, calamar, erizo (puas), concha, ojos, tentaculos, velo.
    public sealed class Radial : EsqueletoAnimal
    {
        public const int K = 5;
        Transform nucleo, manto;
        Transform[,] br = new Transform[0, 0];
        Transform[] faldon = new Transform[0];
        float[] rumbo = new float[0];
        float H, largo, grosor, nr, yc, seg, finR;
        int n;
        bool medusa, estrella, calamar;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto; largo = f.P(0) * H; grosor = f.P(1) * H; nr = f.P(2) * H * 0.5f; n = Mathf.Clamp(Mathf.RoundToInt(f.P(3, 8)), 0, 16);
            medusa = f.Buscar("medusa") != null; estrella = f.Buscar("estrella") != null; calamar = f.Buscar("calamar") != null;
            seg = largo / K; c.U = Mathf.Max(nr, largo * 0.3f);
            yc = medusa ? largo * 0.85f + nr * 0.2f : estrella ? Mathf.Max(grosor * 0.5f, nr * 0.35f) : Mathf.Max(nr * 0.9f, largo * f.Buscar("altura").NSeguro(0, 0.22f));
            nucleo = c.Hueso("nucleo", c.Modelo, new Vector3(0f, yc, 0f));
            manto = c.Hueso("manto", nucleo, Vector3.zero);
            float ojo = nr * f.Buscar("ojos").NSeguro(0, 0.24f);
            if (medusa)
            {
                float alto = nr * f.Buscar("medusa").N(0, 0.8f);
                c.Elip(manto, 0, new Vector3(nr, alto, nr), new Vector3(0f, alto * 0.25f, 0f));
                c.Elip(manto, 2, new Vector3(nr * 0.4f, alto * 0.45f, nr * 0.4f), new Vector3(0f, alto * 0.75f, 0f));
                faldon = new Transform[8];
                for (int i = 0; i < 8; i++)
                {
                    float g = i * 45f;
                    var h = faldon[i] = c.Hueso("faldon" + i, nucleo, new Vector3(Mathf.Sin(g * Mathf.Deg2Rad) * nr * 0.85f, 0f, Mathf.Cos(g * Mathf.Deg2Rad) * nr * 0.85f), new Vector3(0f, g, 0f));
                    float b = nr * f.Buscar("velo").NSeguro(0, 0.4f);
                    c.Lamina(h, 1, nr * 0.07f, new Vector3(-nr * 0.4f, alto * 0.15f, 0f), new Vector3(nr * 0.4f, alto * 0.15f, 0f), new Vector3(nr * 0.3f, -b, nr * 0.18f), new Vector3(-nr * 0.3f, -b, nr * 0.18f));
                }
                var brazos = f.Buscar("orales");
                if (brazos != null) for (int i = 0; i < 4; i++) { float g = (i * 90f + 45f) * Mathf.Deg2Rad; var p0 = new Vector3(Mathf.Sin(g) * nr * 0.2f, 0f, Mathf.Cos(g) * nr * 0.2f); c.Tubo(nucleo, 2, p0, p0 + new Vector3(Mathf.Sin(g) * nr * 0.25f, -brazos.N(0, 0.4f) * largo, Mathf.Cos(g) * nr * 0.25f), nr * 0.14f, nr * 0.04f); }
            }
            else if (estrella)
            {
                c.Elip(manto, 0, new Vector3(nr, Mathf.Max(grosor * 0.45f, nr * 0.35f), nr));
                c.Elip(manto, 1, Vector3.one * nr * 0.28f, new Vector3(0f, nr * 0.3f, 0f));
            }
            else if (calamar)
            {
                float lm = nr * f.Buscar("calamar").N(0, 3f);
                c.Tubo(manto, 0, new Vector3(0f, 0f, nr * 0.4f), new Vector3(0f, nr * 0.3f, -lm), nr, nr * 0.25f);
                float al = nr * f.Buscar("aletas").NSeguro(0, 1.2f);
                for (int s = -1; s <= 1; s += 2) c.Lamina(manto, 1, nr * 0.1f, new Vector3(s * nr * 0.2f, nr * 0.3f, -lm * 0.55f), new Vector3(s * (nr * 0.3f + al), nr * 0.3f, -lm * 0.85f), new Vector3(s * nr * 0.1f, nr * 0.3f, -lm * 1.08f));
                c.Elip(manto, 0, new Vector3(nr * 0.85f, nr * 0.85f, nr * 0.8f), new Vector3(0f, 0f, nr * 0.5f));
                for (int s = -1; s <= 1; s += 2) c.Elip(manto, 2, Vector3.one * ojo, new Vector3(s * nr * 0.8f, nr * 0.15f, nr * 0.55f));
                c.Punta(manto, new Vector3(0f, nr * 0.3f, -lm));
            }
            else
            {
                float alto = nr * f.Buscar("manto").NSeguro(0, 1.3f);
                c.Elip(manto, 0, new Vector3(nr * 0.85f, alto, nr), new Vector3(0f, alto * 0.55f, -nr * 0.4f), new Vector3(-20f, 0f, 0f));
                c.Elip(nucleo, 0, new Vector3(nr * 0.8f, nr * 0.55f, nr * 0.8f));
                for (int s = -1; s <= 1; s += 2) { c.Elip(nucleo, 0, Vector3.one * ojo * 1.5f, new Vector3(s * nr * 0.55f, nr * 0.35f, nr * 0.5f)); c.Elip(nucleo, 2, Vector3.one * ojo, new Vector3(s * nr * 0.68f, nr * 0.45f, nr * 0.66f)); }
                var concha = f.Buscar("concha");
                if (concha != null)
                {
                    float t = nr * concha.N(0, 1.8f);
                    c.Elip(manto, 1, new Vector3(t * 0.6f, t, t), new Vector3(0f, t * 0.7f, -nr * 0.6f));
                    c.Elip(manto, 2, new Vector3(t * 0.65f, t * 0.55f, t * 0.55f), new Vector3(0f, t * 0.7f, -nr * 0.6f));
                }
                var al = f.Buscar("aletas"); if (al != null) for (int s = -1; s <= 1; s += 2) c.Elip(manto, 1, new Vector3(nr * al.N(0, 0.6f), nr * 0.08f, nr * 0.4f), new Vector3(s * nr, alto * 0.8f, -nr * 0.5f));
                c.Punta(manto, new Vector3(0f, alto * 1.5f, -nr));
            }
            var puas = f.Buscar("erizo");
            if (puas != null)
            {
                float t = puas.N(0, 1f) * nr; int q = (int)puas.N(1, 30);
                for (int i = 0; i < q; i++)
                {
                    float g = i * 2.39996f, y = 1f - (i + 0.5f) / q, rr = Mathf.Sqrt(1f - y * y);
                    var dir = new Vector3(Mathf.Cos(g) * rr, y, Mathf.Sin(g) * rr);
                    c.Tubo(manto, i % 2 == 0 ? 1 : 2, dir * nr * 0.75f, dir * (nr * 0.75f + t), nr * 0.08f, 0f);
                }
            }
            br = new Transform[n, K]; rumbo = new float[n];
            finR = f.Buscar("punta").NSeguro(0, 0.3f);
            for (int j = 0; j < n; j++)
            {
                rumbo[j] = calamar ? (j - (n - 1) * 0.5f) * (110f / Mathf.Max(1, n - 1)) : (j + 0.5f) * 360f / n + (estrella ? -180f / n : 0f);
                float g = rumbo[j] * Mathf.Deg2Rad;
                Transform padre = nucleo; var pos = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)) * nr * 0.65f;
                if (calamar) pos = new Vector3(Mathf.Sin(g) * nr * 0.5f, -nr * 0.15f, nr * 1.05f);
                for (int k = 0; k < K; k++)
                {
                    br[j, k] = c.Hueso("br" + j + "_" + k, padre, pos);
                    float r0 = grosor * 0.5f * Mathf.Lerp(1f, finR, (float)k / K), r1 = grosor * 0.5f * Mathf.Lerp(1f, finR, (k + 1f) / K);
                    c.Tubo(br[j, k], k % 2 == 1 && f.Buscar("anillos") != null ? 2 : 0, new Vector3(0f, 0f, seg * 0.08f), new Vector3(0f, 0f, -seg * 1.06f), r0, r1);
                    padre = br[j, k]; pos = new Vector3(0f, 0f, -seg);
                }
                if (!medusa && !calamar) c.Apoyo(padre, new Vector3(0f, -grosor * 0.5f * finR, -seg * 0.9f)); else c.Punta(padre, new Vector3(0f, 0f, -seg));
                var club = f.Buscar("mazas"); if (club != null && (j == 0 || j == n - 1)) c.Elip(padre, 1, new Vector3(grosor * 0.6f, grosor * 0.3f, seg * 0.5f) * club.N(0, 1f), new Vector3(0f, 0f, -seg * 1.1f));
            }
        }

        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            for (int i = 0; i < Postura.MaxPies; i++) p.Apoyado[i] = !medusa && !calamar;
            switch (clip)
            {
                case Clips.Quieto:
                    p.RadFase = t / 3.5f; p.RadOnda = medusa ? 16f : estrella ? 9f : 16f; p.Curvar = 8f * Marchas.Seno(t / 4f); p.Abrir = 5f * Marchas.Seno(t / 2.2f); p.Cabeza = 6f * Marchas.Seno(t / 3f); p.Dy = 0.03f * Marchas.Seno(t / 2.2f) * (medusa || calamar ? 2f : 0.3f);
                    break;
                case Clips.Caminar: case Clips.Correr:
                {
                    bool corre = clip == Clips.Correr;
                    float ciclo = Mathf.Max(largo * 0.6f, (corre ? f.VelCorre : f.VelPaso) / 1.4f), fase = metros / ciclo;
                    p.RadFase = fase; p.RadOnda = corre ? 26f : 18f; p.Abrir = (corre ? 24f : 12f) * Marchas.Seno(fase); p.Cabeceo = corre ? 8f : 3f; p.Dy = 0.08f * Marchas.Seno(fase + 0.25f); p.Cabeza = 5f * Marchas.Seno(fase);
                    for (int i = 0; i < Postura.MaxPies; i++) p.Apoyado[i] = false;
                    break;
                }
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g);
                    p.Curvar = -45f * prep + 30f * g; p.Abrir = 35f * prep - 20f * g; p.Dz = -0.15f * prep + 0.35f * g; p.Dy = 0.15f * prep; p.Cabeza = -14f * prep + 18f * g; p.RadFase = t; p.RadOnda = 10f;
                    for (int i = 0; i < Postura.MaxPies; i++) p.Apoyado[i] = false;
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Curvar = 40f * k; p.Abrir = -35f * k; p.Cabeza = -25f * k; p.Alabeo = 10f * k; p.RadOnda = 20f * k; p.RadFase = 0.25f;
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Curvar = 30f * k; p.Cabeza = 30f * k; p.Dy = -(yc / c.U) * (medusa || calamar ? 0.75f : 0.4f) * k; p.Abrir = 25f * k;
                    break;
                }
                default:
                {
                    float o = Marchas.Seno(t / 1.4f);
                    if (f.Reaccion == "enrosca") { p.Curvar = 75f + 3f * o; p.Abrir = -25f; }
                    else if (f.Reaccion == "congela") { p.Curvar = -12f; p.Abrir = 20f + o; p.Dy = -0.18f; }
                    else if (f.Reaccion == "huye") { p.Curvar = 20f; p.Abrir = -30f + 20f * o; p.RadFase = t; p.RadOnda = 22f; p.Cabeceo = 15f; }
                    else if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { p.Curvar = -50f; p.Abrir = 25f + 8f * o; p.Cabeza = -12f; }
                    else if (f.Reaccion == "sumerge") { p.Dy = -0.4f; p.Curvar = 20f; p.RadFase = t; p.RadOnda = 14f; }
                    else { p.RadFase = t / 2f; p.RadOnda = 24f; p.Curvar = 15f * o; p.Cabeza = 10f * o; }
                    break;
                }
            }
        }

        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            float u = c.U;
            nucleo.localPosition = new Vector3(p.Dx * u, Mathf.Max(grosor * 0.5f, yc + p.Dy * u), p.Dz * u);
            nucleo.localRotation = Quaternion.Euler(p.Cabeceo, p.Giro, p.Alabeo);
            manto.localRotation = Quaternion.Euler(p.Cabeza, p.CabezaGiro, p.CabezaAlabeo);
            var rot = c.Modelo.rotation;
            for (int i = 0; i < faldon.Length; i++) faldon[i].localRotation *= Quaternion.Euler(-p.Abrir * 1.2f - p.RadOnda * 0.7f * Marchas.Seno(p.RadFase), 0f, 0f);
            for (int j = 0; j < br.GetLength(0); j++)
            {
                float g = (rumbo[j] + p.ColaGiro) * Mathf.Deg2Rad;
                for (int k = 0; k < K; k++)
                {
                    float onda = p.RadOnda * Marchas.Seno(p.RadFase - k * 0.17f + j * 0.37f);
                    float yaw = g, baja;
                    if (medusa) baja = 82f - p.Abrir * (1f - k * 0.1f) + onda * (j % 2 == 0 ? 0.5f : -0.5f) - p.Curvar * k / K;
                    else if (calamar) { yaw = g * 0.25f + onda * 0.6f * Mathf.Deg2Rad; baja = 6f + Mathf.Abs(rumbo[j]) * 0.05f + onda * 0.4f + p.Curvar * (k + 1) / K * 0.8f; }
                    else
                    {
                        // apoyados: baja hasta el piso y sigue a ras
                        var junta = c.Modelo.InverseTransformPoint(br[j, k].position);
                        float quiero = estrella ? grosor * 0.5f : Mathf.Max(grosor * 0.5f * Mathf.Lerp(1f, finR, (k + 1f) / K), junta.y - seg * 0.75f);
                        baja = Mathf.Asin(Mathf.Clamp((junta.y - quiero) / seg, -1f, 1f)) * Mathf.Rad2Deg + p.Curvar * k / K * 1.2f;
                        float piso = grosor * 0.5f * Mathf.Lerp(1f, finR, (k + 1f) / K);
                        baja = Mathf.Min(baja, Mathf.Asin(Mathf.Clamp((junta.y - piso) / seg, -1f, 1f)) * Mathf.Rad2Deg);
                        yaw = g + onda * (k + 1f) / K * Mathf.Deg2Rad + p.Abrir * Mathf.Deg2Rad * (j % 2 == 0 ? 0.6f : -0.6f) * (k + 1f) / K;
                    }
                    float e = -baja * Mathf.Deg2Rad;
                    var dir = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(yaw) * Mathf.Cos(e));
                    Marchas.Eslabon(br[j, k], rot * dir, rot * new Vector3(-Mathf.Sin(g) * 0.01f, 1f, -Mathf.Cos(g) * 0.01f));
                }
            }
        }
    }
}
