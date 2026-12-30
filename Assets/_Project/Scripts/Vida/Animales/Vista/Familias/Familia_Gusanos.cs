using UnityEngine;

namespace SP.Vida.Fauna
{
    // Miriapodos, gusanos y moluscos (esqueleto Cadena): cada especie tiene sus piezas (concha, quetas, ventosas,
    // filamentos...), una postura de reposo y un gesto propio.
    [FamiliaVida("gusanos", FamiliasAnimales.Blandos)]
    public sealed class FamiliaGusanos : FamiliaAnimal
    {
        const int N = Cadena.N;
        const float Ciclo = 1f / 3.2f;

        static float Radio(FichaAnimal f, int i) => f.P(1) * f.Alto * 0.5f * Mathf.Lerp(1f, f.P(2), Mathf.Pow((float)i / N, 1.4f));
        static float Tramo(FichaAnimal f) => f.P(0) * f.Alto / N;
        static float Unidad(FichaAnimal f) => Mathf.Max(Tramo(f) * 2f, f.Alto * 0.3f);

        // ------------------------------------------------------------ piezas
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza");
            float hr = f.P(3) * f.Alto * 0.5f, seg = Tramo(f), r0 = Radio(f, 0);
            var s = new Transform[N];
            for (int i = 0; i < N; i++) s[i] = c.Hueso("s" + (i + 1));

            // hocico que tapa la lengua bifida del esqueleto (es de serpiente)
            void Hocico(float ancho) => c.Elip(cabeza, 0, new Vector3(hr * ancho, hr * 0.34f, hr * 0.7f), new Vector3(0f, -hr * 0.12f, hr * 1.9f));
            // antena o tentaculo propio, con hueso para animarlo
            void Antena(string nombre, Vector3 desde, Vector3 punta, float grueso, int color, float bola)
            {
                var h = c.Hueso(nombre, cabeza, desde);
                c.Tubo(h, color, Vector3.zero, punta, grueso, grueso * 0.6f);
                if (bola > 0f) c.Elip(h, 2, Vector3.one * bola, punta);
                c.Punta(h, punta);
            }

            switch (f.Id)
            {
                case "gusanos-01":   // placas anchas y chatas, antenas largas hacia afuera y ultimo par de patas como cola
                    Hocico(0.45f);
                    for (int i = 0; i < N; i++)
                        c.Elip(s[i], 0, new Vector3(Radio(f, i) * 1.5f, Radio(f, i) * 0.4f, seg * 0.55f), new Vector3(0f, Radio(f, i) * 0.75f, -seg * 0.5f));
                    for (int l = -1; l <= 1; l += 2)
                    {
                        Antena(l < 0 ? "antenaI" : "antenaD", new Vector3(l * hr * 0.4f, hr * 0.3f, hr * 1.5f), new Vector3(l * hr * 3.2f, hr * 0.9f, hr * 2.6f), hr * 0.14f, 1, 0f);
                        var h = c.Hueso(l < 0 ? "colaI" : "colaD", s[N - 1], new Vector3(l * Radio(f, N) * 0.6f, 0f, -seg * 0.8f));
                        var codo = new Vector3(l * r0 * 2.2f, r0 * 0.5f, -r0 * 2.8f);
                        var fin = codo + new Vector3(l * r0 * 0.6f, -r0 * 0.9f, -r0 * 3f);
                        c.Tubo(h, 1, Vector3.zero, codo, r0 * 0.3f, r0 * 0.22f);
                        c.Tubo(h, 1, codo, fin, r0 * 0.22f, 0f);
                        c.Punta(h, fin);
                    }
                    break;
                case "gusanos-02":   // segundo par de patas por anillo, collar y antenas cortas acodadas
                    Hocico(0.6f);
                    c.Elip(s[0], 2, new Vector3(r0 * 1.12f, r0 * 1.15f, seg * 0.5f), new Vector3(0f, r0 * 0.05f, -seg * 0.2f));
                    for (int i = 0; i < N; i++)
                        for (int l = -1; l <= 1; l += 2)
                        {
                            float r = Radio(f, i);
                            c.Tubo(s[i], 1, new Vector3(l * r * 0.7f, -r * 0.5f, -seg * 0.95f), new Vector3(l * r * 1.15f, -r, -seg * 0.95f), r * 0.14f, 0f);
                        }
                    for (int l = -1; l <= 1; l += 2)
                        Antena(l < 0 ? "antenaI" : "antenaD", new Vector3(l * hr * 0.55f, hr * 0.2f, hr * 1.4f), new Vector3(l * hr * 0.9f, -hr * 0.5f, hr * 1.2f), hr * 0.16f, 1, hr * 0.2f);
                    break;
                case "gusanos-03":   // sin ojos ni lengua visibles, hocico en punta y silla (clitelo)
                    c.Tubo(cabeza, 0, new Vector3(0f, -hr * 0.05f, hr * 1.2f), new Vector3(0f, -hr * 0.15f, hr * 2.9f), hr * 0.72f, 0f);
                    for (int l = -1; l <= 1; l += 2)
                        c.Elip(cabeza, 0, Vector3.one * hr * 0.25f, new Vector3(l * hr * 0.6f, hr * 0.28f, hr * 1.25f));
                    for (int i = 2; i <= 3; i++)
                        c.Tubo(s[i], 1, new Vector3(0f, 0f, 0f), new Vector3(0f, Radio(f, i + 1) - Radio(f, i), -seg), Radio(f, i) * 1.65f, Radio(f, i + 1) * 1.65f);
                    for (int i = 4; i < N; i += 2)
                        c.Tubo(s[i], 2, new Vector3(0f, 0f, -seg * 0.4f), new Vector3(0f, 0f, -seg * 0.6f), Radio(f, i) * 1.08f, Radio(f, i) * 1.08f);
                    break;
                case "gusanos-04":   // concha conica en espiral y cuatro tentaculos
                {
                    Hocico(0.55f);
                    float t = r0 * 2.3f;
                    var h = c.Hueso("concha", s[4], new Vector3(0f, Radio(f, 4) * 0.6f, -seg * 0.3f));
                    var p = new Vector3(0f, t * 0.8f, 0f);
                    var dir = new Vector3(0f, 0.62f, -0.78f);
                    float tam = t;
                    for (int i = 0; i < 5; i++)
                    {
                        c.Elip(h, i % 2 == 0 ? 2 : 1, new Vector3(tam * 0.82f, tam, tam), p, new Vector3(35f, 0f, 0f));
                        p += dir * tam * 0.9f; tam *= 0.7f;
                    }
                    c.Tubo(h, 2, p - dir * tam * 0.5f, p + dir * tam * 2f, tam * 0.9f, 0f);
                    c.Punta(h, p + dir * tam * 2f);
                    for (int l = -1; l <= 1; l += 2)
                    {
                        Antena(l < 0 ? "antenaI" : "antenaD", new Vector3(l * hr * 0.45f, hr * 0.55f, hr * 1.1f), new Vector3(l * hr * 0.9f, hr * 2.6f, hr * 0.9f), hr * 0.2f, 0, hr * 0.26f);
                        Antena(l < 0 ? "palpoI" : "palpoD", new Vector3(l * hr * 0.45f, -hr * 0.15f, hr * 1.7f), new Vector3(l * hr * 0.6f, -hr * 0.3f, hr * 1.1f), hr * 0.13f, 0, 0f);
                    }
                    break;
                }
                case "gusanos-05":   // manto, quilla, falda del pie, manchas y tentaculos en V
                    Hocico(0.55f);
                    c.Elip(s[1], 0, new Vector3(r0 * 1.2f, r0 * 1.15f, seg * 2.1f), new Vector3(0f, r0 * 0.45f, -seg * 0.4f));
                    for (int i = 5; i < N; i++)
                    {
                        float r = Radio(f, i), r1 = Radio(f, i + 1);
                        c.Lamina(s[i], 0, r * 0.25f, new Vector3(0f, r * 0.7f, 0f), new Vector3(0f, r * 1.55f, -seg * 0.5f), new Vector3(0f, r1 * 0.7f + r1 - r, -seg));
                    }
                    for (int i = 0; i < N; i++)
                    {
                        float r = Radio(f, i), l = i % 2 == 0 ? 1f : -1f;
                        c.Lamina(s[i], 1, r * 0.18f, new Vector3(-r * 1.35f, -r * 0.88f, 0f), new Vector3(r * 1.35f, -r * 0.88f, 0f), new Vector3(Radio(f, i + 1) * 1.35f, -r * 0.88f, -seg), new Vector3(-Radio(f, i + 1) * 1.35f, -r * 0.88f, -seg));
                        if (i > 3) c.Elip(s[i], 2, new Vector3(r * 0.34f, r * 0.2f, seg * 0.3f), new Vector3(l * r * 0.55f, r * 0.76f, -seg * 0.4f));
                    }
                    for (int l = -1; l <= 1; l += 2)
                    {
                        c.Elip(s[1], 2, new Vector3(r0 * 0.3f, r0 * 0.18f, seg * 0.45f), new Vector3(l * r0 * 0.6f, r0 * 1.42f, -seg * (l < 0 ? 0f : 0.9f)));
                        Antena(l < 0 ? "antenaI" : "antenaD", new Vector3(l * hr * 0.4f, hr * 0.5f, hr * 1.2f), new Vector3(l * hr * 1.7f, hr * 2.2f, hr * 1.6f), hr * 0.22f, 0, hr * 0.25f);
                        Antena(l < 0 ? "palpoI" : "palpoD", new Vector3(l * hr * 0.45f, -hr * 0.2f, hr * 1.7f), new Vector3(l * hr * 0.9f, -hr * 0.4f, hr * 1.1f), hr * 0.13f, 0, 0f);
                    }
                    break;
                case "gusanos-06":   // franjas blancas, falsas patas y filamentos negros en las dos puntas
                    Hocico(0.45f);
                    c.Elip(cabeza, 1, new Vector3(hr * 0.9f, hr * 0.75f, hr * 0.2f), new Vector3(0f, 0f, hr * 0.7f));
                    for (int i = 0; i < N; i++)
                    {
                        float r = Radio(f, i);
                        c.Tubo(s[i], 1, new Vector3(0f, 0f, -seg * 0.85f), new Vector3(0f, 0f, -seg * 1.02f), r * 1.07f, r * 1.07f);
                        if (i < 3 || (i > 5 && i < 10) || i == N - 1)
                            for (int l = -1; l <= 1; l += 2)
                                c.Tubo(s[i], 2, new Vector3(l * r * 0.45f, -r * 0.55f, -seg * 0.5f), new Vector3(l * r * 0.8f, -r, -seg * 0.5f), r * 0.3f, r * 0.15f);
                    }
                    for (int l = -1; l <= 1; l += 2)
                    {
                        Antena(l < 0 ? "antenaI" : "antenaD", new Vector3(l * hr * 0.4f, hr * 0.5f, hr * 1.1f), new Vector3(l * hr * 1.4f, hr * 2.7f, hr * 2.4f), hr * 0.15f, 2, 0f);
                        var h = c.Hueso(l < 0 ? "colaI" : "colaD", s[10], new Vector3(l * r0 * 0.4f, Radio(f, 10) * 0.8f, -seg * 0.5f));
                        var fin = new Vector3(l * r0 * 0.6f, r0 * 1.6f, -r0 * 1.4f);
                        c.Tubo(h, 2, Vector3.zero, fin, r0 * 0.14f, r0 * 0.06f);
                        c.Punta(h, fin);
                    }
                    break;
                case "gusanos-07":   // penachos de cerdas a los lados y branquias rojas sobre el lomo
                    Hocico(0.5f);
                    c.Lamina(cabeza, 2, hr * 0.2f, new Vector3(-hr * 0.4f, hr * 0.6f, hr * 0.2f), new Vector3(0f, hr * 1.5f, -hr * 0.2f), new Vector3(hr * 0.4f, hr * 0.6f, hr * 0.2f));
                    for (int i = 0; i < N; i++)
                    {
                        float r = Radio(f, i);
                        for (int l = -1; l <= 1; l += 2)
                        {
                            var h = c.Hueso("queta" + i + "_" + (l < 0 ? 0 : 1), s[i], new Vector3(l * r * 0.8f, 0f, -seg * 0.5f));
                            for (int k = -1; k <= 1; k++)
                                c.Tubo(h, 1, Vector3.zero, new Vector3(l * r * (1.7f - Mathf.Abs(k) * 0.3f), r * (0.55f + k * 0.55f), -seg * 0.3f * (1 + k)), r * 0.22f, 0f);
                            if (i % 2 == 0) c.Elip(s[i], 2, new Vector3(r * 0.25f, r * 0.35f, seg * 0.25f), new Vector3(l * r * 0.55f, r * 0.85f, -seg * 0.5f));
                            if (i % 3 == 0) c.Punta(h, new Vector3(l * r * 1.7f, r * 0.55f, -seg * 0.3f));
                        }
                    }
                    break;
                case "gusanos-08":   // bordes chatos, ventosa oral chica y gran ventosa trasera
                {
                    c.Elip(cabeza, 1, new Vector3(hr * 1.15f, hr * 0.45f, hr * 0.8f), new Vector3(0f, -hr * 0.2f, hr * 1.8f));
                    for (int i = 0; i < N; i++)
                    {
                        float r = Radio(f, i), r1 = Radio(f, i + 1), dr = r1 - r;
                        c.Lamina(s[i], 0, r * 0.45f, new Vector3(-r * 1.7f, -r * 0.35f, 0f), new Vector3(r * 1.7f, -r * 0.35f, 0f), new Vector3(r1 * 1.7f, dr - r1 * 0.35f, -seg), new Vector3(-r1 * 1.7f, dr - r1 * 0.35f, -seg));
                    }
                    float rf = Radio(f, N);
                    var v = c.Hueso("ventosa", s[N - 1], new Vector3(0f, Radio(f, N) - Radio(f, N - 1), -seg));
                    c.Tubo(v, 2, new Vector3(0f, -rf, -rf * 1.2f), new Vector3(0f, -rf * 0.55f, -rf * 1.2f), rf * 2.4f, rf * 2f);
                    c.Elip(v, 1, new Vector3(rf * 1.1f, rf * 0.3f, rf * 1.1f), new Vector3(0f, -rf * 0.5f, -rf * 1.2f));
                    c.Punta(v, new Vector3(0f, -rf * 0.6f, -rf * 3.4f));
                    break;
                }
            }
        }

        // ------------------------------------------------------------ posturas
        static bool Molusco(FichaAnimal f) => f.Id == "gusanos-04" || f.Id == "gusanos-05";

        static void Reposo(FichaAnimal f, Postura p)
        {
            switch (f.Id)
            {
                case "gusanos-01": p.Onda = 20f; p.Erguir = 0.04f; break;
                case "gusanos-02": p.Onda = 7f; p.Erguir = 0f; break;
                case "gusanos-03": p.Onda = 48f; p.Erguir = 0f; break;
                case "gusanos-04": p.Onda = 0f; p.Erguir = 0.04f; p.CabezaGiro *= 0.4f; break;
                case "gusanos-05": p.Onda = 10f; p.Erguir = 0.02f; p.CabezaGiro *= 0.4f; break;
                case "gusanos-06": p.Onda = 0f; p.Erguir = 0.1f; p.CabezaGiro *= 0.4f; break;
                case "gusanos-07": p.Onda = 30f; p.Erguir = 0f; break;
                case "gusanos-08": p.Onda = 12f; p.Erguir = 0.03f; break;
            }
        }

        static readonly string[] Antenas = { "antenaI", "antenaD" };

        static void Encoger(Postura p, float k)
        {
            foreach (var n in Antenas) p.Girar(n, 75f * k);
            p.Girar("palpoI", 0f, 35f * k); p.Girar("palpoD", 0f, -35f * k);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == Clips.Morir) return;
            if (clip == Clips.Caminar || clip == Clips.Correr)
            {
                float fase = p.OndaFase;
                if (f.Id == "gusanos-04" || f.Id == "gusanos-05")
                {
                    // se desliza sobre el pie: casi recto, estirando y tanteando con los tentaculos
                    p.Onda = 9f; p.Erguir = 0.04f;
                    p.Girar("antenaI", 14f * Marchas.Seno(fase * 2f)); p.Girar("antenaD", -14f * Marchas.Seno(fase * 2f));
                    p.Girar("concha", 7f * Marchas.Seno(fase * 2f));
                }
                else if (f.Id == "gusanos-06") { p.Onda = 7f; p.OndaVertical = 0.55f; }
                else if (f.Id == "gusanos-02") p.Onda = 10f;
                return;
            }
            if (clip == CuerpoAnimal.Reaccion)
            {
                if (Molusco(f))   // se encoge: tentaculos adentro y cuerpo recogido
                {
                    Reposo(f, p);
                    float k = 0.75f + 0.25f * Marchas.Seno(t / 1.6f);
                    Encoger(p, k);
                    p.Dz += -0.35f * k; p.Cabeza += 14f * k; p.Girar("concha", -18f * k);
                }
                else if (f.Id == "gusanos-06") { Reposo(f, p); p.Cabeza += 30f; p.Girar("antenaI", 25f * Marchas.Seno(t * 1.5f)); p.Girar("antenaD", -25f * Marchas.Seno(t * 1.5f)); }
                return;
            }
            if (clip == Clips.Quieto) Reposo(f, p);
        }

        // ------------------------------------------------------------ gestos propios
        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            Reposo(f, p);
            float seg = Tramo(f), u = Unidad(f);
            float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * Ciclo);
            switch (clip)
            {
                case "alzar_forcipulas":   // levanta el tercio delantero, abre las forcipulas y agita antenas y patas
                {
                    float g = 48f * k, a = Marchas.Seno(t * 4f * Ciclo);
                    p.Erguir = 0.05f;
                    p.Girar("s1", -g); p.Girar("s4", g * 0.5f); p.Girar("s5", g * 0.5f);
                    p.Desplazar("cabeza", 0f, seg * (3f * Mathf.Sin(g * Mathf.Deg2Rad) + Mathf.Sin(g * 0.5f * Mathf.Deg2Rad)) / u, 0f);
                    p.Cabeza += -20f * k; p.Boca += 35f * k * Mathf.Abs(a);
                    p.Girar("antenaI", 15f * a, 28f * Marchas.Seno(t * 3f * Ciclo)); p.Girar("antenaD", -15f * a, -28f * Marchas.Seno(t * 3f * Ciclo + 0.3f));
                    for (int i = 0; i < 3; i++)
                        for (int l = 0; l < 2; l++) p.Girar(Nombres.De("pie", i, "_", l), 0f, 30f * k * Marchas.Seno(t * 4f * Ciclo + i * 0.25f + l * 0.5f));
                    break;
                }
                case "enroscarse_en_espiral":   // se enrolla entero con la cabeza adentro y se vuelve a estirar
                    p.Enroscar = 0.95f * k; p.Cabeza += 25f * k; p.CabezaGiro += 25f * k;
                    p.Girar("antenaI", 45f * k); p.Girar("antenaD", 45f * k);
                    break;
                case "estirar_peristaltico":   // una onda de estirar y encoger recorre el cuerpo; la cabeza tantea en alto
                {
                    for (int i = 6; i <= N; i++)   // los tramos de adelante van levantados: la onda corre por los de atras
                    {
                        float o = Marchas.Seno(t * 3f * Ciclo - i / 6f);
                        p.Desplazar(Nombres.De("s", i), 0f, 0f, -seg * 0.4f * o / u);
                        p.Girar(Nombres.De("s", i), 0f, 14f * Marchas.Seno(t * 3f * Ciclo - i / 6f + 0.25f) * (i % 4 < 2 ? 1f : -1f));
                    }
                    p.Erguir = 0.05f + 0.22f * k; p.Cabeza += -22f * k; p.CabezaGiro += 30f * Marchas.Seno(t * 2f * Ciclo);
                    p.Apoyado[0] = p.Apoyado[1] = false;   // el cuerpo se levanta del piso al estirarse
                    break;
                }
                case "asomar_tentaculos":   // se guarda, y despues saca los ojos de a uno mientras la concha se hamaca
                {
                    float a = Mathf.Max(0f, Marchas.Seno(t * Ciclo)), b = Mathf.Max(0f, -Marchas.Seno(t * Ciclo));
                    p.Girar("antenaI", 85f * a, 0f, -20f * b); p.Girar("antenaD", 85f * b, 0f, 20f * a);
                    p.Girar("palpoI", 0f, 30f * a); p.Girar("palpoD", 0f, -30f * b);
                    p.Girar("concha", 0f, 0f, 17f * Marchas.Seno(t * Ciclo));
                    p.Erguir = 0.05f + 0.45f * k; p.Cabeza += -16f * k; p.Dz += -0.3f * (1f - k);
                    break;
                }
                case "husmear_con_tentaculos":   // barre el suelo con la cabeza baja, los tentaculos se abren y cierran alternados
                {
                    float a = Marchas.Seno(t * Ciclo), b = Marchas.Seno(t * 3f * Ciclo);
                    p.CabezaGiro += 40f * a; p.Girar("s1", 0f, 14f * a); p.Girar("s2", 0f, -10f * a); p.Girar("s3", 0f, -8f * a);
                    p.Girar("antenaI", 30f * b, 25f * b, 0f); p.Girar("antenaD", -30f * b, 25f * b, 0f);
                    p.Girar("palpoI", 25f * Marchas.Seno(t * 4f * Ciclo)); p.Girar("palpoD", -25f * Marchas.Seno(t * 4f * Ciclo));
                    for (int i = 9; i <= N; i++) p.Girar(Nombres.De("s", i), 0f, 12f * Marchas.Seno(t * Ciclo + 0.25f));
                    break;
                }
                case "sacudir_filamentos":   // alza la parte delantera y sacude la cabeza de arriba abajo para espantar
                {
                    float a = Marchas.Seno(t * 4f * Ciclo);
                    p.Erguir = 0.05f + 0.55f * k;
                    p.Cabeza += 28f * a * k; p.Girar("s1", -10f * a * k); p.Girar("s2", 10f * a * k);
                    p.Girar("antenaI", -30f * a, 0f, 18f * a); p.Girar("antenaD", -30f * a, 0f, -18f * a);
                    p.Girar("colaI", 28f * Marchas.Seno(t * 3f * Ciclo), 0f, 15f * a); p.Girar("colaD", 28f * Marchas.Seno(t * 3f * Ciclo), 0f, -15f * a);
                    break;
                }
                case "erizar_quetas":   // los penachos se levantan en una ola de adelante hacia atras
                {
                    for (int i = 0; i < N; i++)
                    {
                        float o = 0.5f + 0.5f * Marchas.Seno(t * 2f * Ciclo - i / 8f);
                        p.Girar(Nombres.De("queta", i, "_0"), 0f, -18f * o, -55f * o); p.Girar(Nombres.De("queta", i, "_1"), 0f, 18f * o, 55f * o);
                    }
                    p.OndaFase += Marchas.Seno(t * Ciclo) * 0.15f; p.Cabeza += -18f * k;
                    break;
                }
                case "buscar_huesped":   // anclada por la ventosa, levanta medio cuerpo y lo gira buscando calor
                {
                    float g = 24f + 26f * k, a = Marchas.Seno(t * 2f * Ciclo);
                    // de s7 hacia adelante sube; la cabeza se corre lo que sube la cadena
                    p.Erguir = 0.05f;
                    p.Girar("s1", -g, 30f * a); p.Girar("s7", g);
                    p.Desplazar("cabeza", 0f, seg * 6f * Mathf.Sin(g * Mathf.Deg2Rad) / u, 0f);
                    p.CabezaGiro += 30f * Marchas.Seno(t * 2f * Ciclo + 0.2f); p.Cabeza += 24f * Marchas.Seno(t * 2f * Ciclo + 0.25f); p.Boca += 30f * k;
                    p.Apoyado[0] = p.Apoyado[1] = false;
                    break;
                }
            }
        }
    }
}
