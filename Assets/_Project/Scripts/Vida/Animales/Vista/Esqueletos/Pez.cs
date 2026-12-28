using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): largo, alto del cuerpo, ancho, aleta caudal, pectorales, dorsal.
    // Huesos: tronco, cabeza, mandibula, v1..v6 (hacia atras), caudal, dorsal, aleta0/1 (pectorales, 0 izquierda), patas traseras de foca: trasera0/1.
    // Marcha "nado": ondula de costado. "ondula": de arriba a abajo (cetaceos, cola horizontal). "paso": focas (se arrastran). Adornos "raya": alas.
    public sealed class Pez : EsqueletoAnimal
    {
        readonly Transform[] v = new Transform[6], aleta = new Transform[2], trasera = new Transform[2];
        Transform tronco, cabeza, mandibula, caudal, dorsal;
        float H, L, alto, ancho, yc;
        bool vertical, raya, foca;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto;
            L = f.P(0) * H; alto = f.P(1) * H; ancho = f.P(2) * H; float cau = f.P(3) * H, pec = f.P(4) * H, dor = f.P(5) * H;
            vertical = f.Marcha == "ondula" || f.Buscar("horizontal") != null; raya = f.Buscar("raya") != null; foca = f.Marcha == "paso";
            c.U = L * 0.4f; yc = alto * 0.5f + H * 0.02f + (f.Buscar("panza") != null ? alto * 0.14f : 0f);
            tronco = c.Hueso("tronco", c.Modelo, new Vector3(0f, yc, 0f));
            float frente = f.Buscar("cabezon").NSeguro(0, 1f);
            float lh = L * 0.24f * f.Buscar("cabezalarga").NSeguro(0, 1f);
            c.Elip(tronco, 0, new Vector3(ancho * 0.5f, alto * 0.5f, L * 0.22f), new Vector3(0f, 0f, L * 0.05f));
            cabeza = c.Hueso("cabeza", tronco, new Vector3(0f, 0f, L * 0.17f));
            c.Elip(cabeza, 0, new Vector3(ancho * 0.44f * frente, alto * 0.43f * frente, lh * 0.68f), new Vector3(0f, 0f, lh * 0.38f));
            float morro = lh * 0.95f;
            for (int i = -1; i <= 1; i += 2) c.Elip(cabeza, 2, Vector3.one * Mathf.Max(alto * 0.06f, H * 0.012f) * f.Buscar("ojos").NSeguro(0, 1f), new Vector3(i * ancho * 0.4f * frente, alto * 0.1f, lh * 0.55f));
            mandibula = c.Hueso("mandibula", cabeza, new Vector3(0f, -alto * 0.34f, lh * 0.34f));
            float boca = f.Buscar("bocaza").NSeguro(0, 0f);
            c.Elip(mandibula, 1, new Vector3(ancho * (0.26f + 0.2f * boca), alto * (0.07f + 0.12f * boca), lh * 0.45f), new Vector3(0f, 0f, lh * (0.3f + 0.15f * boca)));
            var dientes = f.Buscar("dientes");
            if (dientes != null)
            {
                float t = dientes.N(0, 0.12f) * alto;
                for (int i = -2; i <= 2; i++) c.Tubo(mandibula, 2, new Vector3(i * ancho * 0.09f, 0f, lh * 0.55f), new Vector3(i * ancho * 0.11f, t, lh * 0.6f), t * 0.18f, 0f);
            }
            c.Punta(cabeza, new Vector3(0f, 0f, morro));

            var mart = f.Buscar("martillo");
            if (mart != null) { float t = mart.N(0, 1f) * ancho; c.Elip(cabeza, 0, new Vector3(t, alto * 0.11f, lh * 0.22f), new Vector3(0f, 0f, lh * 0.75f)); for (int i = -1; i <= 1; i += 2) c.Elip(cabeza, 2, Vector3.one * alto * 0.07f, new Vector3(i * t, 0f, lh * 0.75f)); }
            var esp = f.Buscar("espada");
            if (esp != null) { float t = esp.N(0, 0.35f) * L; c.Tubo(cabeza, 2, new Vector3(0f, alto * 0.05f, lh * 0.85f), new Vector3(0f, alto * 0.05f, lh * 0.85f + t), alto * 0.07f, 0f); c.Punta(cabeza, new Vector3(0f, alto * 0.05f, lh * 0.85f + t)); }
            var sie = f.Buscar("sierra");
            if (sie != null)
            {
                float t = sie.N(0, 0.3f) * L; c.Caja(cabeza, 0, new Vector3(ancho * 0.22f, alto * 0.06f, t), new Vector3(0f, 0f, lh * 0.9f + t * 0.5f));
                for (int i = 0; i < 6; i++) for (int s = -1; s <= 1; s += 2) c.Tubo(cabeza, 2, new Vector3(s * ancho * 0.11f, 0f, lh + t * i / 6.5f), new Vector3(s * ancho * 0.3f, 0f, lh + t * i / 6.5f), alto * 0.035f, 0f);
            }
            var lint = f.Buscar("linterna");
            if (lint != null)
            {
                float t = lint.N(0, 0.6f) * alto;
                var h = c.Hueso("linterna", cabeza, new Vector3(0f, alto * 0.35f, lh * 0.5f));
                c.Tubo(h, 1, Vector3.zero, new Vector3(0f, t, t * 0.3f), alto * 0.035f, alto * 0.025f);
                c.Tubo(h, 1, new Vector3(0f, t, t * 0.3f), new Vector3(0f, t * 0.8f, t * 1.1f), alto * 0.025f, alto * 0.02f);
                c.Elip(h, 2, Vector3.one * alto * 0.11f, new Vector3(0f, t * 0.8f, t * 1.1f)); c.Punta(h, new Vector3(0f, t * 0.8f, t * 1.1f));
            }
            var mel = f.Buscar("melon"); if (mel != null) c.Elip(cabeza, 0, Vector3.one * alto * 0.3f * mel.N(0, 1f), new Vector3(0f, alto * 0.15f, lh * 0.65f));
            var pico = f.Buscar("hocico"); if (pico != null) c.Tubo(cabeza, 1, new Vector3(0f, -alto * 0.05f, lh * 0.8f), new Vector3(0f, -alto * 0.08f, lh * 0.95f + pico.N(0, 0.1f) * L), alto * 0.1f, alto * 0.04f);
            var big = f.Buscar("bigotes");
            if (big != null) { float t = big.N(0, 0.4f) * alto; for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 2; k++) c.Tubo(cabeza, 2, new Vector3(s * ancho * 0.2f, -alto * 0.1f - k * alto * 0.08f, morro * 0.85f), new Vector3(s * (ancho * 0.2f + t), -alto * 0.18f - k * alto * 0.15f, morro * 0.8f), alto * 0.012f, 0f); }
            var colm = f.Buscar("colmillos");
            if (colm != null) { float t = colm.N(0, 0.6f) * alto; for (int s = -1; s <= 1; s += 2) c.Tubo(cabeza, 2, new Vector3(s * ancho * 0.14f, -alto * 0.18f, morro * 0.8f), new Vector3(s * ancho * 0.16f, -alto * 0.18f - t, morro * 0.9f), alto * 0.05f, 0f); }
            var cuerno = f.Buscar("cuerno");
            if (cuerno != null) c.Tubo(cabeza, 2, new Vector3(0f, 0f, morro * 0.9f), new Vector3(0f, alto * 0.1f, morro * 0.9f + cuerno.N(0, 0.4f) * L), alto * 0.06f, 0f);
            var trompa = f.Buscar("trompa"); if (trompa != null) c.Elip(cabeza, 1, new Vector3(ancho * 0.22f, alto * 0.18f, alto * 0.3f) * trompa.N(0, 1f), new Vector3(0f, -alto * 0.08f, morro));

            // columna hacia atras
            float cola = L * 0.56f, seg = cola / 6f;
            Transform padre = tronco; var pos = new Vector3(0f, 0f, -L * 0.1f);
            float fin = f.Buscar("pedunculo").NSeguro(0, 0.14f);
            var mor = f.Buscar("morena");
            for (int i = 0; i < 6; i++)
            {
                v[i] = c.Hueso("v" + (i + 1), padre, pos);
                float k0 = Mathf.Lerp(1f, fin, Mathf.Pow(i / 6f, mor != null ? 2.5f : 1.2f)), k1 = Mathf.Lerp(1f, fin, Mathf.Pow((i + 1) / 6f, mor != null ? 2.5f : 1.2f));
                c.Pieza(v[i], 0, Formas.Tronco(seg * 0.2f, -seg * 1.08f, new Vector2(ancho * 0.49f * k0, alto * 0.49f * k0), new Vector2(ancho * 0.49f * k1, alto * 0.49f * k1), c.Lados + 1));
                padre = v[i]; pos = new Vector3(0f, 0f, -seg);
            }
            var franjas = f.Buscar("franjas");
            if (franjas != null) for (int i = 0; i < 4; i += 2) { float k = Mathf.Lerp(1f, fin, Mathf.Pow((i + 0.5f) / 6f, 1.2f)); c.Elip(v[i], 2, new Vector3(ancho * 0.52f * k, alto * 0.52f * k, seg * 0.35f), new Vector3(0f, 0f, -seg * 0.5f)); }

            caudal = c.Hueso("caudal", v[5], new Vector3(0f, 0f, -seg));
            var tc = f.Buscar("cola");
            string forma = tc != null ? tc.S(0, "horquilla") : "horquilla";
            float lc = cau * tc.NSeguro(1, 0.8f);
            Vector3 E(float lado, float atras) => vertical ? new Vector3(lado, 0f, -atras) : new Vector3(0f, lado, -atras);
            if (forma == "redonda") c.Lamina(caudal, 1, H * 0.012f, E(alto * 0.06f, 0f), E(cau * 0.4f, lc * 0.5f), E(cau * 0.3f, lc), E(0f, lc * 1.15f), E(-cau * 0.3f, lc), E(-cau * 0.4f, lc * 0.5f), E(-alto * 0.06f, 0f));
            else if (forma == "asimetrica") { c.Lamina(caudal, 1, H * 0.012f, E(0f, -lc * 0.1f), E(cau * 0.85f, lc * 1.2f), E(0f, lc * 0.45f)); c.Lamina(caudal, 1, H * 0.012f, E(0f, -lc * 0.1f), E(0f, lc * 0.45f), E(-cau * 0.35f, lc * 0.7f)); }
            else if (forma == "latigo") c.Tubo(caudal, 0, Vector3.zero, new Vector3(0f, 0f, -cau * 2f), alto * 0.08f, 0f);
            else if (forma != "no") for (int s = -1; s <= 1; s += 2) c.Lamina(caudal, 1, H * 0.012f, E(0f, -lc * 0.05f), E(s * cau * 0.55f, lc), E(s * cau * 0.18f, lc * 0.75f), E(0f, lc * 0.4f));
            c.Punta(caudal, new Vector3(0f, 0f, -lc));

            dorsal = c.Hueso("dorsal", tronco, new Vector3(0f, alto * 0.45f, 0f));
            var td = f.Buscar("dorsal");
            string fd = td != null ? td.S(0, "triangular") : "triangular";
            float ld = L * 0.22f * td.NSeguro(1, 1f);
            if (dor > 0.001f)
            {
                if (fd == "espinas") for (int i = 0; i < 6; i++) c.Tubo(dorsal, 1, new Vector3(0f, -alto * 0.05f, ld * 0.8f - i * ld * 0.35f), new Vector3(0f, dor, ld * 0.55f - i * ld * 0.4f), alto * 0.035f, 0f);
                else if (fd == "larga") c.Lamina(dorsal, 1, H * 0.012f, new Vector3(0f, -alto * 0.08f, ld), new Vector3(0f, dor, ld * 0.6f), new Vector3(0f, dor * 0.8f, -ld * 1.4f), new Vector3(0f, -alto * 0.2f, -ld * 1.6f));
                else c.Lamina(dorsal, 1, H * 0.012f, new Vector3(0f, -alto * 0.06f, ld * 0.6f), new Vector3(0f, dor, -ld * 0.35f), new Vector3(0f, -alto * 0.08f, -ld * 0.55f));
                c.Punta(dorsal, new Vector3(0f, dor, -ld * 0.3f));
            }
            var anal = f.Buscar("anal"); if (anal != null) c.Lamina(v[1], 1, H * 0.012f, new Vector3(0f, -alto * 0.3f, 0f), new Vector3(0f, -alto * 0.45f - anal.N(0, 0.4f) * alto, -seg * 1.6f), new Vector3(0f, -alto * 0.2f, -seg * 2f));

            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                aleta[i] = c.Hueso("aleta" + i, tronco, new Vector3(s * ancho * 0.42f, -alto * 0.2f, L * 0.1f));
                if (raya)
                {
                    float ry = f.Buscar("raya").N(0, 1f);
                    c.Lamina(aleta[i], 0, Mathf.Max(alto * 0.2f, H * 0.02f), new Vector3(-s * ancho * 0.1f, alto * 0.2f, L * 0.22f), new Vector3(s * pec, alto * 0.2f, -L * 0.04f * ry), new Vector3(s * pec * 0.35f, alto * 0.2f, -L * 0.2f * ry), new Vector3(-s * ancho * 0.1f, alto * 0.2f, -L * 0.24f));
                    c.Punta(aleta[i], new Vector3(s * pec, alto * 0.2f, 0f));
                }
                else
                {
                    c.Lamina(aleta[i], 1, H * 0.014f, new Vector3(0f, 0f, L * 0.05f), new Vector3(s * pec, -pec * 0.35f, -L * 0.08f), new Vector3(s * pec * 0.55f, -pec * 0.25f, -L * 0.12f), new Vector3(0f, 0f, -L * 0.05f));
                    c.Punta(aleta[i], new Vector3(s * pec, -pec * 0.35f, -L * 0.08f));
                }
            }
            if (foca)
            {
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    trasera[i] = c.Hueso("trasera" + i, v[5], new Vector3(s * ancho * 0.05f, -alto * 0.05f, -seg * 0.6f));
                    c.Lamina(trasera[i], 1, H * 0.03f, new Vector3(0f, 0f, 0f), new Vector3(s * cau * 0.5f, 0f, -cau * 0.7f), new Vector3(s * cau * 0.05f, 0f, -cau * 0.85f));
                }
            }
            var panza = f.Buscar("panza"); if (panza != null) { float k = panza.N(0, 1.2f); c.Elip(tronco, 1, new Vector3(ancho * 0.52f * k, alto * 0.5f * k, L * 0.2f), new Vector3(0f, -alto * 0.08f, L * 0.03f)); }
            else c.Elip(tronco, 1, new Vector3(ancho * 0.44f, alto * 0.32f, L * 0.2f), new Vector3(0f, -alto * 0.22f, L * 0.05f));
            var puas = f.Buscar("puas");
            if (puas != null)
            {
                float t = puas.N(0, 0.3f) * alto;
                for (int i = 0; i < 20; i++)
                {
                    float g = i * 2.39996f, y = 1f - 2f * (i + 0.5f) / 20f, r = Mathf.Sqrt(1f - y * y);
                    var dirp = new Vector3(Mathf.Cos(g) * r, y, Mathf.Sin(g) * r);
                    var p0 = Vector3.Scale(dirp, new Vector3(ancho * 0.45f, alto * 0.45f, L * 0.2f));
                    c.Tubo(tronco, 2, p0, p0 + dirp * t, alto * 0.04f, 0f);
                }
            }
        }

        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            for (int i = 0; i < Postura.MaxPies; i++) p.Apoyado[i] = false;
            switch (clip)
            {
                case Clips.Quieto:
                    p.Onda = 5f; p.OndaFase = t / 2.4f; p.Aleta = 14f; p.AletaFase = t / 1.6f; p.Dy = 0.015f * Marchas.Seno(t / 3f); p.Cabeza = 3f * Marchas.Seno(t / 4f); p.Boca = 4f + 4f * Marchas.Seno(t / 1.2f);
                    break;
                case Clips.Caminar: Nadar(metros, false, p); break;
                case Clips.Correr: Nadar(metros, true, p); break;
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g);
                    p.Dz = -0.18f * prep + 0.28f * g; p.Boca = 15f * prep + 42f * g; p.Onda = 10f * prep + 6f * g; p.OndaFase = t * 1.2f; p.Cabeza = -10f * prep + 8f * g; p.Aleta = 30f * prep; p.AletaFase = 0.25f;
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Onda = 22f * k; p.OndaFase = 0.25f; p.Alabeo = 16f * k; p.Aleta = 40f * k; p.AletaFase = 0.25f; p.Boca = 30f * Mathf.Abs(k);
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Onda = 7f * k; p.OndaFase = 0.25f; p.Boca = 30f * k; p.Aleta = -30f * k; p.AletaFase = 0.25f; p.Cabeza = 6f * k;
                    break;
                }
                default:
                {
                    float o = Marchas.Seno(t / 1.5f);
                    if (f.Reaccion == "sumerge") { p.Cabeceo = 28f; p.Dy = -0.12f; p.Onda = 8f; p.OndaFase = t; }
                    else if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { p.Boca = 30f + 8f * o; p.Cabeza = -8f; p.Aleta = -28f; p.AletaFase = 0.25f; p.Onda = 9f; p.OndaFase = t * 1.3f; }
                    else if (f.Reaccion == "congela") { p.Aleta = -35f; p.AletaFase = 0.25f; p.Onda = 10f; p.OndaFase = 0.25f; p.Boca = 2f + o; }
                    else if (f.Reaccion == "enrosca") { p.Enroscar = 0.7f; p.Onda = 3f; p.OndaFase = t; }
                    else if (f.Reaccion == "huye") { p.Onda = 16f; p.OndaFase = t * 1.6f; p.Aleta = -20f; p.AletaFase = 0.25f; }
                    else { p.Onda = 6f; p.OndaFase = t / 2f; p.Aleta = 25f; p.AletaFase = t; p.CabezaGiro = 7f * o; }
                    break;
                }
            }
        }

        void Nadar(float metros, bool corre, Postura p)
        {
            float vel = corre ? f.VelCorre : f.VelPaso, ciclo = Mathf.Max(L * (corre ? 0.9f : 0.7f), vel / 1.7f), fase = metros / ciclo;
            p.Onda = (corre ? 15f : 9f); p.OndaFase = fase; p.Aleta = corre ? 10f : 22f; p.AletaFase = fase; p.Giro = 3f * Marchas.Seno(fase); p.Cabeza = 2f * Marchas.Seno(fase);
            if (foca) { p.Dy = 0.06f * Mathf.Max(0f, Marchas.Seno(fase)); p.Cabeceo = -6f * Marchas.Seno(fase + 0.2f); p.Aleta = 35f; p.Onda = corre ? 13f : 8f; }
        }

        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            float u = c.U;
            tronco.localPosition = new Vector3(p.Dx * u, yc + p.Dy * u, p.Dz * u);
            tronco.localRotation = Quaternion.Euler(p.Cabeceo, p.Giro, p.Alabeo);
            cabeza.localRotation = Quaternion.Euler(p.Cabeza + p.Cuello, p.CabezaGiro + p.CuelloGiro, p.CabezaAlabeo);
            mandibula.localRotation = Quaternion.Euler(p.Boca, 0f, 0f);
            float onda = p.Onda * f.Buscar("flexible").NSeguro(0, 1f);
            for (int i = 0; i < 6; i++)
            {
                float a = onda * (0.3f + i * 0.17f) * Marchas.Seno(p.OndaFase - i * 0.13f);
                if (vertical || foca) v[i].localRotation = Quaternion.Euler(a + p.OndaVertical * Marchas.Seno(p.OndaFase - i * 0.13f) - p.Erguir * 6f, p.Enroscar * 30f, 0f);
                else v[i].localRotation = Quaternion.Euler(p.OndaVertical * Marchas.Seno(p.OndaFase - i * 0.13f) - p.Erguir * 6f, a + p.Enroscar * 30f, 0f);
            }
            float ac = onda * 1.2f * Marchas.Seno(p.OndaFase - 0.85f) + p.ColaGiro;
            caudal.localRotation = vertical ? Quaternion.Euler(ac + p.Cola, 0f, 0f) : Quaternion.Euler(p.Cola, ac, 0f);
            dorsal.localRotation = Quaternion.Euler(-p.Orejas, 0f, 0f);
            float al = p.Aleta * Marchas.Seno(p.AletaFase);
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                aleta[i].localRotation = Quaternion.Euler(0f, s * p.AlaBarrido, s * (al + p.AlaSube + (i == 1 ? p.AlaDesfase : 0f)));
                if (foca) trasera[i].localRotation = Quaternion.Euler(al * 0.4f, s * (8f + p.Patas), 0f);
            }
        }
    }
}
