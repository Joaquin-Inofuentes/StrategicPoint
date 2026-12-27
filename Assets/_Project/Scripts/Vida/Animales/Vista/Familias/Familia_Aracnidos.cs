using UnityEngine;

namespace SP.Vida.Fauna
{
    // Aracnidos. El esqueleto pone prosoma, cabeza con queliceros, abdomen, patas y pinzas; aqui van palpos, colas, abanicos y latigos.
    // Los palpos propios se llaman brazo0/1_a/b (lado izquierdo/derecho) y la cola aguijon1..5, para que se midan como tales.
    [FamiliaVida("aracnidos", FamiliasAnimales.Blandos)]
    public sealed class FamiliaAracnidos : FamiliaAnimal
    {
        const string Tarantula = "aracnidos-01", Escorpion = "aracnidos-02", Opilion = "aracnidos-03", PavoReal = "aracnidos-04",
            Viuda = "aracnidos-05", Solifugo = "aracnidos-06", Amblipigio = "aracnidos-07";

        // Las mismas medidas que usa el esqueleto Artropodo.
        struct Medidas
        {
            public float H, Pata, Ab, To, Aw, Ah, Hr;
            public int Pares;
            public Medidas(FichaAnimal f)
            {
                H = f.Alto; Pata = f.P(0) * H; Ab = f.P(1) * H; To = f.P(2) * H; Pares = Mathf.RoundToInt(f.P(6, 4));
                Aw = To * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f); Ah = To * 0.38f * f.Buscar("alto").NSeguro(0, 1f);
                Hr = To * 0.3f * f.Buscar("craneo").NSeguro(0, 1f);
            }
        }

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var m = new Medidas(f);
            var torax = c.Hueso("torax"); var abdomen = c.Hueso("abdomen");
            float gordo = f.Buscar("abdomengordo").NSeguro(0, 1f);
            var centro = new Vector3(0f, 0f, -m.Ab * 0.45f);
            var radios = new Vector3(m.Aw * 0.95f * gordo, m.Ah * 0.95f * gordo, m.Ab * 0.5f);
            float ga = Mathf.Max(m.To * 0.07f, m.H * 0.012f) * f.Buscar("patas").NSeguro(0, 1f);
            for (int k = 0; k < m.Pares * 2; k++)   // coxas: unen cada pata al prosoma
            {
                float s = k % 2 == 0 ? -1f : 1f, z = Mathf.Lerp(m.To * 0.35f, -m.To * 0.4f, (float)(k / 2) / (m.Pares - 1));
                c.Tubo(torax, 0, new Vector3(s * m.Aw * 0.3f, -m.Ah * 0.2f, z * 0.6f), new Vector3(s * m.Aw * 0.84f, -m.Ah * 0.3f, z), ga * 1.5f, ga * 1.2f);
            }
            switch (f.Id)
            {
                case Tarantula:
                {
                    c.Elip(abdomen, 0, radios * 1.06f, centro);
                    // mechones de pelo urticante
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i * 2.4f, z = -m.Ab * (0.15f + 0.045f * i);
                        var dir = new Vector3(Mathf.Sin(a) * 0.8f, Mathf.Abs(Mathf.Cos(a)) + 0.3f, -0.45f).normalized;
                        var raiz = new Vector3(dir.x * radios.x * 0.85f, dir.y * radios.y * 0.85f, z);
                        c.Tubo(abdomen, i % 3 == 0 ? 2 : 1, raiz, raiz + dir * m.H * 0.2f, m.H * 0.025f, 0f);
                    }
                    for (int k = 0; k < m.Pares * 2; k++)   // rodillas naranjas
                        c.Elip(c.Hueso("pata" + k + "_b"), 2, Vector3.one * m.H * 0.085f);
                    Palpos(c, m, new Vector3(0.45f, 0.35f, 0.55f) * m.Pata * 0.6f, new Vector3(0.05f, -0.75f, 0.45f) * m.Pata * 0.6f, m.H * 0.085f, 0, 2);
                    break;
                }
                case Escorpion:
                {
                    for (int i = 0; i < 2; i++)   // manos macizas
                    {
                        float lado = i == 0 ? -1f : 1f, pz = f.P(4) * m.H;
                        var ante = c.Hueso("brazo" + i + "_b");
                        c.Elip(ante, 0, new Vector3(pz * 0.2f, pz * 0.11f, pz * 0.23f), new Vector3(-lado * pz * 0.02f, 0f, pz * 0.48f));
                    }
                    Cola(c, m, abdomen);
                    break;
                }
                case Opilion:
                {
                    var cabeza = c.Hueso("cabeza");
                    c.Elip(torax, 0, new Vector3(m.Aw * 1.15f, m.Ah * 1.25f, m.To * 0.6f), new Vector3(0f, 0f, -m.To * 0.3f));
                    c.Tubo(torax, 2, new Vector3(0f, m.Ah, m.To * 0.15f), new Vector3(0f, m.Ah + m.H * 0.13f, m.To * 0.2f), m.H * 0.05f, m.H * 0.035f);   // tuberculo ocular
                    for (int s = -1; s <= 1; s += 2) c.Elip(torax, 2, Vector3.one * m.H * 0.035f, new Vector3(s * m.H * 0.035f, m.Ah + m.H * 0.13f, m.To * 0.2f));
                    Palpos(c, m, new Vector3(0.25f, 0.1f, 0.6f) * m.H * 0.5f, new Vector3(-0.05f, -0.7f, 0.3f) * m.H * 0.5f, m.H * 0.02f, 1, 2);
                    break;
                }
                case PavoReal:
                {
                    // los cuatro ojos frontales, oscuros (tapan los del esqueleto)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Elip(c.Hueso("cabeza"), 0, Vector3.one * m.Hr * 0.6f, new Vector3(s * m.Hr * 0.65f, m.Hr * 0.35f, m.Hr * 1.14f));
                        c.Elip(c.Hueso("cabeza"), 0, Vector3.one * m.Hr * 0.3f, new Vector3(s * m.Hr * 0.28f, m.Hr * 0.3f, m.Hr * 1.4f));
                    }
                    // abanico: dos solapas plegadas sobre el abdomen, con franjas y ocelos
                    var h = c.Hueso("abanico", abdomen, new Vector3(0f, m.Ah * 0.86f, -m.Ab * 0.45f));
                    float a = m.H * 0.62f, l = m.Ab * 0.6f, g = m.H * 0.022f;
                    c.Lamina(h, 1, g, new Vector3(-a * 0.55f, 0f, l * 0.8f), new Vector3(a * 0.55f, 0f, l * 0.8f), new Vector3(a, 0f, 0f), new Vector3(a * 0.6f, 0f, -l), new Vector3(-a * 0.6f, 0f, -l), new Vector3(-a, 0f, 0f));
                    c.Lamina(h, 2, g, new Vector3(-a * 0.7f, g, l * 0.1f), new Vector3(a * 0.7f, g, l * 0.1f), new Vector3(a * 0.6f, g, -l * 0.25f), new Vector3(-a * 0.6f, g, -l * 0.25f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(h, 2, new Vector3(a * 0.18f, g, l * 0.22f), new Vector3(s * a * 0.3f, g, -l * 0.6f));
                    for (int k = 4; k < 6; k++)   // tercer par: penacho claro en la punta
                    {
                        var pata = c.Hueso("pata" + k + "_b");
                        c.Elip(pata, 1, new Vector3(m.H * 0.07f, m.H * 0.1f, m.H * 0.07f), new Vector3(0f, -m.Pata * 0.45f, 0f));
                    }
                    Palpos(c, m, new Vector3(0.15f, -0.05f, 0.4f) * m.H * 0.5f, new Vector3(0f, -0.55f, 0.15f) * m.H * 0.5f, m.H * 0.06f, 1, 2);
                    break;
                }
                case Viuda:
                {
                    var globo = radios * 1.07f;
                    c.Elip(abdomen, 0, globo, centro);
                    // reloj de arena bajo el vientre y franja roja en la caida de atras, que se ve desde arriba (pegados a las caras del abdomen)
                    for (int s = -1; s <= 1; s += 2)
                        c.Lamina(abdomen, 1, m.H * 0.02f, new Vector3(0f, -globo.y * 0.99f, centro.z), new Vector3(-globo.x * 0.4f, -globo.y * 0.8f, centro.z + s * globo.z * 0.45f), new Vector3(globo.x * 0.4f, -globo.y * 0.8f, centro.z + s * globo.z * 0.45f));
                    c.Lamina(abdomen, 1, m.H * 0.02f, new Vector3(-globo.x * 0.06f, globo.y * 0.95f, centro.z - globo.z * 0.08f), new Vector3(globo.x * 0.06f, globo.y * 0.95f, centro.z - globo.z * 0.08f),
                        new Vector3(globo.x * 0.17f, globo.y * 0.66f, centro.z - globo.z * 0.49f), new Vector3(-globo.x * 0.17f, globo.y * 0.66f, centro.z - globo.z * 0.49f));
                    Palpos(c, m, new Vector3(0.2f, 0.05f, 0.35f) * m.H * 0.6f, new Vector3(0f, -0.6f, 0.2f) * m.H * 0.6f, m.H * 0.035f, 0, 2);
                    break;
                }
                case Solifugo:
                {
                    var cabeza = c.Hueso("cabeza");
                    for (int i = 0; i < 2; i++)   // queliceros: dos tenazas gigantes, cada una con dedo movil
                    {
                        float s = i == 0 ? -1f : 1f, r = m.H * 0.17f;
                        var q = c.Hueso("quelicero" + i, cabeza, new Vector3(s * r * 0.75f, 0f, m.Hr * 1.2f));
                        c.Elip(q, 0, new Vector3(r * 0.75f, r * 1.05f, r * 1.5f), new Vector3(0f, 0f, r));
                        c.Tubo(q, 2, new Vector3(0f, r * 0.45f, r * 2f), new Vector3(0f, r * 0.1f, r * 3.4f), r * 0.35f, 0f);
                        var dedo = c.Hueso("unia" + i, q, new Vector3(0f, -r * 0.5f, r * 1.8f));
                        c.Tubo(dedo, 2, Vector3.zero, new Vector3(0f, r * 0.2f, r * 1.5f), r * 0.3f, 0f);
                    }
                    Palpos(c, m, new Vector3(0.5f, 0.3f, 0.6f) * m.Pata * 0.75f, new Vector3(0f, -0.25f, 0.8f) * m.Pata * 0.75f, m.H * 0.055f, 0, 2);
                    for (int i = 0; i < 2; i++) c.Elip(c.Hueso("brazo" + i + "_b"), 2, Vector3.one * m.H * 0.08f, new Vector3(0f, -0.25f, 0.8f) * m.Pata * 0.75f);
                    break;
                }
                case Amblipigio:
                {
                    // pedipalpos: brazos abiertos en rombo, espinosos hacia adentro
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var codo = new Vector3(s * m.H * 0.95f, m.H * 0.1f, m.H * 0.55f);
                        var punta = new Vector3(-s * m.H * 0.8f, -m.H * 0.12f, m.H * 0.6f);
                        var a = c.Hueso("brazo" + i + "_a", torax, new Vector3(s * m.Aw * 0.5f, 0f, m.To * 0.5f));
                        var b = c.Hueso("brazo" + i + "_b", a, codo);
                        c.Tubo(a, 0, Vector3.zero, codo, m.H * 0.13f, m.H * 0.11f);
                        c.Tubo(b, 0, Vector3.zero, punta, m.H * 0.11f, m.H * 0.05f);
                        for (int e = 0; e < 4; e++)
                        {
                            var raiz = punta * (0.25f + e * 0.2f);
                            c.Tubo(b, 2, raiz, raiz + new Vector3(-s * m.H * 0.05f, 0f, m.H * (0.34f - e * 0.04f)), m.H * 0.035f, 0f);
                        }
                        c.Punta(b, punta);
                        // latigos: el primer par de patas, tres tramos finisimos
                        var l1 = c.Hueso("latigo" + i + "_1", torax, new Vector3(s * m.Aw * 0.8f, m.Ah * 0.4f, m.To * 0.25f));
                        var d1 = new Vector3(s * m.H * 1.5f, m.H * 0.8f, m.H * 0.9f);
                        var d2 = new Vector3(s * m.H * 1.5f, -m.H * 0.45f, m.H * 0.4f);
                        var d3 = new Vector3(s * m.H * 0.9f, -m.H * 0.55f, -m.H * 0.6f);
                        var l2 = c.Hueso("latigo" + i + "_2", l1, d1);
                        var l3 = c.Hueso("latigo" + i + "_3", l2, d2);
                        c.Tubo(l1, 0, Vector3.zero, d1, m.H * 0.055f, m.H * 0.035f);
                        c.Tubo(l2, 2, Vector3.zero, d2, m.H * 0.035f, m.H * 0.022f);
                        c.Tubo(l3, 2, Vector3.zero, d3, m.H * 0.022f, m.H * 0.01f);
                        c.Punta(l3, d3);
                    }
                    break;
                }
            }
        }

        static void Palpos(CuerpoAnimal c, Medidas m, Vector3 codo, Vector3 punta, float r, int color, int colorPunta)
        {
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                var e = new Vector3(s * codo.x, codo.y, codo.z); var p = new Vector3(s * punta.x, punta.y, punta.z);
                var a = c.Hueso("brazo" + i + "_a", c.Hueso("torax"), new Vector3(s * m.Aw * 0.45f, -m.Ah * 0.2f, m.To * 0.5f));
                var b = c.Hueso("brazo" + i + "_b", a, e);
                c.Tubo(a, color, Vector3.zero, e, r, r * 0.9f);
                c.Tubo(b, colorPunta, Vector3.zero, p, r * 0.9f, r * 0.5f);
                c.Punta(b, p);
            }
        }

        // Metasoma: cinco segmentos que suben y se curvan hacia adelante, vesicula y aguijon hacia abajo.
        static void Cola(CuerpoAnimal c, Medidas m, Transform abdomen)
        {
            float seg = m.To * 0.44f, r = m.H * 0.13f;
            var padre = abdomen; var pos = new Vector3(0f, m.Ah * 0.3f, -m.Ab * 0.85f);
            for (int i = 0; i < 5; i++)
            {
                var h = c.Hueso("aguijon" + (i + 1), padre, pos, new Vector3(i == 0 ? 30f : 31f, 0f, 0f));
                var fin = new Vector3(0f, 0f, -seg * (1f + i * 0.05f));
                c.Tubo(h, i % 2 == 0 ? 0 : 1, Vector3.zero, fin, r * (1f - i * 0.07f), r * (0.82f - i * 0.07f));
                padre = h; pos = fin;
            }
            var vesicula = pos + new Vector3(0f, 0f, -r * 0.9f);
            c.Elip(padre, 2, new Vector3(r * 0.85f, r * 0.85f, r * 1.15f), vesicula);
            var punta = vesicula + new Vector3(0f, r * 1.5f, -r * 1.5f);
            c.Tubo(padre, 2, vesicula + new Vector3(0f, 0f, -r * 0.7f), punta, r * 0.4f, 0f);
            c.Punta(padre, punta);
        }

        // ------------------------------------------------------------- animacion
        static float Seno(float ciclos) => Marchas.Seno(ciclos);
        static float Pulso(float ciclos) { float s = Mathf.Max(0f, Seno(ciclos)); return s * s; }

        static void Palpo(Postura p, int i, float alza, float abre, float codo = 0f)
        {
            float s = i == 0 ? -1f : 1f;
            p.Girar("brazo" + i + "_a", -alza, s * abre);
            p.Girar("brazo" + i + "_b", -codo);
        }

        static void Metasoma(Postura p, float curva, float lado)
        {
            for (int i = 1; i <= 5; i++) p.Girar("aguijon" + i, curva, lado);
        }

        // Lleva el pie k a un punto dado desde su cadera: elevacion y azimut (0 = al costado, + adelante) en grados, y cuanto se estira la pata.
        // Con la pata estirada hacia afuera (y no encima de la rodilla) el giro de los segmentos no da tirones.
        static void PieEnAire(Postura p, FichaAnimal f, Medidas m, int k, float elevacion, float azimut, float estira)
        {
            float s = k % 2 == 0 ? -1f : 1f, a = (float)(k / 2) / (m.Pares - 1);
            float zc = Mathf.Lerp(m.To * 0.35f, -m.To * 0.4f, a);
            var cadera = new Vector3(s * m.Aw * 0.8f, m.Pata * f.Buscar("altura").NSeguro(0, 0.42f) - m.Ah * 0.3f, zc);
            var reposo = new Vector3(s * (m.Aw * 0.8f + m.Pata * 0.55f), 0f, zc + Mathf.Lerp(1f, -1f, a) * m.Pata * 0.35f);
            float e = elevacion * Mathf.Deg2Rad, z = azimut * Mathf.Deg2Rad, r = estira * m.Pata * 1.1f;
            var d = (cadera + new Vector3(s * Mathf.Cos(e) * Mathf.Cos(z), Mathf.Sin(e), Mathf.Cos(e) * Mathf.Sin(z)) * r - reposo) / m.Pata;
            p.AlzarPie(k, d.x, d.y, d.z);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            var m = new Medidas(f);
            float onda = 0f, alza = 0f, abre = 0f;
            bool marcha = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr;
            if (marcha) Correteo(f, m, clip == SP.Vida.Clips.Correr, metros, p);
            if (clip == SP.Vida.Clips.Quieto) onda = Seno(t / 1.6f);
            else if (marcha)
            {
                float vel = Mathf.Max(0.05f, clip == SP.Vida.Clips.Correr ? f.VelCorre : f.VelPaso);
                onda = Seno(metros / vel * Mathf.Min(1.2f, vel / (m.Pata * 1.6f)));
            }
            else if (clip == SP.Vida.Clips.Atacar)
            {
                Marchas.Ataque(t, out var prep, out var golpe);
                alza = 45f * prep - 12f * golpe; abre = 25f * prep - 15f * golpe;
                if (f.Id == Escorpion) Metasoma(p, 9f * golpe - 4f * prep, 0f);
            }
            else if (clip == SP.Vida.Clips.Dano) { alza = 30f * Marchas.Sacudida(t); abre = alza; }
            else if (clip == SP.Vida.Clips.Morir) { float k = Mathf.SmoothStep(0f, 1f, t / 0.9f); alza = -30f * k; abre = -25f * k; }
            else if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { onda = Seno(t / 1.2f); alza = 38f; abre = 15f; }
            else if (f.Reaccion == "congela") { onda = Seno(t / 1.2f); alza = -12f; abre = -12f; }
            else { onda = Seno(t / 0.9f); alza = 15f; }

            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                Palpo(p, i, alza + 8f * onda * s, abre + 5f * onda, -6f * onda * s);
                if (f.Id == Amblipigio) Latigo(p, i, (marcha ? 18f : 8f) * onda * s + abre * 0.6f, 7f * onda + alza * 0.4f, 6f * onda * s);
                if (f.Id == Solifugo) p.Girar("quelicero" + i, -alza * 0.35f + 5f * onda * s, s * abre * 0.4f);
            }
            if (clip != SP.Vida.Clips.Morir) p.Girar("abdomen", 4f * onda);
            if (f.Id == Escorpion) Metasoma(p, p.Cola * 0.25f, p.ColaGiro * 0.2f + 2f * onda);
            if (f.Id == PavoReal && clip == CuerpoAnimal.Reaccion) p.Girar("abdomen", 20f);
        }

        // Pasos mas cortos que los del esqueleto (mismo ciclo, sin patinar): con la rodilla por encima del cuerpo,
        // una zancada larga a esta velocidad retuerce la pata de un cuadro al siguiente.
        static void Correteo(FichaAnimal f, Medidas m, bool corre, float metros, Postura p)
        {
            bool salta = f.Marcha == "salto";
            Marchas.Ciclo(m.Pata, corre ? f.VelCorre : f.VelPaso, salta ? 0.4f : 0.62f, corre ? 0.6f : 0.45f, out var ciclo, out var rec, out _);
            rec = Mathf.Min(rec, m.Pata * (corre ? 0.13f : 0.35f));
            for (int k = 0; k < m.Pares * 2; k++)
            {
                int i = k / 2, l = k % 2;
                float d = salta ? (i == m.Pares - 1 ? 0f : 0.5f) : f.Marcha == "onda" ? (float)i / m.Pares + l * 0.5f : ((i + l) % 2) * 0.5f;
                p.Apoyado[k] = Marchas.Pie(metros / ciclo + d, rec, rec / ciclo, m.Pata * 0.1f, out var z, out var y);
                p.Pie[k] = new Vector3(0f, y / m.Pata, z / m.Pata);
            }
        }

        static void Latigo(Postura p, int i, float barre, float sube, float punta)
        {
            float s = i == 0 ? -1f : 1f;
            p.Girar("latigo" + i + "_1", 0f, -s * barre, s * sube);
            p.Girar("latigo" + i + "_2", 0f, -s * barre * 0.5f, s * punta);
            p.Girar("latigo" + i + "_3", 0f, -s * barre * 0.4f, s * punta);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            var m = new Medidas(f);
            switch (clip)
            {
                case "cepillar_pelos_urticantes":   // abdomen en alto; las patas traseras se turnan para frotarlo y soltar pelos
                {
                    p.Cabeceo += 9f; p.Dy += 0.03f * Seno(t * 1.25f);
                    p.Girar("abdomen", 24f + 5f * Seno(t * 1.25f), 9f * Seno(t * 0.625f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f, r = Seno(t * 1.25f + i * 0.5f);
                        PieEnAire(p, f, m, 6 + i, 22f + 12f * r, -68f - 9f * r, 0.72f + 0.06f * r);
                        Palpo(p, i, 6f * Seno(t * 0.625f + i * 0.5f), 4f);
                    }
                    break;
                }
                case "estocada_de_aguijon":   // abre las tenazas, se afirma y lanza el aguijon por encima de la cabeza, ladeando
                {
                    float golpe = Pulso(t * 0.9375f), amago = Seno(t * 0.9375f - 0.2f);
                    Metasoma(p, 9f * golpe - 2f * amago, 4f * Seno(t * 0.3125f));
                    p.Cabeceo += 7f * golpe; p.Dz += 0.12f * golpe; p.Dy += 0.05f * amago;
                    p.PinzaAlza += 14f + 8f * amago; p.Pinza += -22f * amago;
                    break;
                }
                case "tantear_con_patas_segundas":   // se hamaca sobre seis patas y explora con el segundo par
                {
                    p.Dy += 0.09f * Seno(t * 1.5625f); p.Alabeo += 4f * Seno(t * 0.625f);
                    for (int i = 0; i < 2; i++)
                    {
                        float a = Seno(t * 0.625f + i * 0.5f), b = Seno(t * 1.25f + i * 0.37f);
                        PieEnAire(p, f, m, 2 + i, 12f + 16f * a, 24f + 18f * b, 0.93f);
                        Palpo(p, i, 14f * b, 0f);
                    }
                    break;
                }
                case "danza_del_abanico":   // levanta y despliega el abanico, lo ladea y saluda con el tercer par
                {
                    float v = Seno(t * 1.25f), l = Seno(t * 0.625f);
                    p.Dx += 0.13f * l; p.Cabeceo += -8f;
                    p.Girar("abdomen", 48f, 6f * v, 17f * v);
                    p.Girar("abanico", 30f + 7f * Seno(t * 2.5f), 0f, 8f * v);
                    for (int i = 0; i < 2; i++)
                    {
                        float a = Seno(t * 0.9375f + i * 0.5f);
                        PieEnAire(p, f, m, 4 + i, 40f + 11f * a, 10f + 5f * a, 0.96f);
                        p.AlzarPie(i, 0f, 0.1f * Pulso(t * 1.25f + i * 0.5f), 0f);
                        Palpo(p, i, 18f * Seno(t * 1.875f + i * 0.5f), 0f);
                    }
                    break;
                }
                case "peinar_seda_sobre_presa":   // gira sobre la presa, moja el abdomen y le echa seda con las traseras
                {
                    float v = Seno(t * 1.5625f);
                    p.Giro += 20f * Seno(t * 0.3125f); p.Cabeceo += -13f; p.Dz += 0.1f * Seno(t * 0.625f);
                    p.Girar("abdomen", -16f + 12f * v);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f, r = Seno(t * 1.5625f + i * 0.5f);
                        PieEnAire(p, f, m, 6 + i, -8f + 12f * Seno(t * 1.5625f + i * 0.5f + 0.25f), -70f - 9f * r, 0.75f);
                        p.AlzarPie(i, -s * 0.12f, 0.05f + 0.07f * Pulso(t * 0.9375f + i * 0.5f), -0.08f);
                        Palpo(p, i, 10f * r, 0f);
                    }
                    break;
                }
                case "rechinar_queliceros":   // cabeza en alto, las dos tenazas muerden a destiempo y los palpos palpan
                {
                    p.Cabeceo += -12f; p.Cabeza += -8f + 7f * Seno(t * 0.625f); p.CabezaGiro += 14f * Seno(t * 0.9375f);
                    p.Girar("abdomen", 20f + 6f * Seno(t * 1.875f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f, a = Seno(t * 1.5625f + i * 0.5f);
                        p.Girar("quelicero" + i, 16f * a, s * 7f * a);
                        p.Girar("unia" + i, 22f - 22f * a);
                        Palpo(p, i, 32f + 14f * Seno(t * 0.9375f + i * 0.5f), 8f, 12f * a);
                        p.AlzarPie(i, 0f, 0.26f + 0.08f * Seno(t * 0.9375f + i * 0.5f), 0.12f);
                    }
                    break;
                }
                case "barrer_con_latigos":   // quieto y chato: un latigo barre lejos mientras el otro toca cerca
                {
                    p.Giro += 9f * Seno(t * 0.3125f); p.CabezaGiro += 10f * Seno(t * 0.625f);
                    for (int i = 0; i < 2; i++)
                    {
                        float fase = i * 0.5f;
                        Latigo(p, i, 30f * Seno(t * 0.625f + fase), 14f * Seno(t * 0.9375f + fase), 11f * Seno(t * 1.25f + i * 0.3f));
                        Palpo(p, i, 5f, 12f * Seno(t * 0.625f + 0.25f + fase));
                    }
                    break;
                }
            }
        }
    }
}
