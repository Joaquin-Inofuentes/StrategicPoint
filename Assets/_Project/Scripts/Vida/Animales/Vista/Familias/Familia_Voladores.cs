using UnityEngine;

namespace SP.Vida.Fauna
{
    // Insectos voladores. El esqueleto pone torax, cabeza, patas, antenas y el hueso de cada ala; aqui van el abdomen propio de cada especie,
    // las alas con su forma, ojos, trompas y colas, y el gesto de cada una.
    [FamiliaVida("voladores", FamiliasAnimales.Blandos)]
    public sealed class FamiliaVoladores : FamiliaAnimal
    {
        const string Abeja = "voladores-01", Avispa = "voladores-02", Libelula = "voladores-03", Monarca = "voladores-04",
            Mosca = "voladores-05", Mosquito = "voladores-06", Esfinge = "voladores-07", Efimera = "voladores-08";

        // Las mismas medidas que usa el esqueleto Artropodo.
        struct Medidas
        {
            public float H, Pata, Ab, To, Al, Aw, Ah, Hr;
            public Medidas(FichaAnimal f)
            {
                H = f.Alto; Pata = f.P(0) * H; Ab = f.P(1) * H; To = f.P(2) * H; Al = f.P(5) * H;
                Aw = To * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f); Ah = To * 0.38f * f.Buscar("alto").NSeguro(0, 1f);
                Hr = To * 0.3f * f.Buscar("craneo").NSeguro(0, 1f);
            }
        }

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var m = new Medidas(f);
            var torax = c.Hueso("torax"); var cabeza = c.Hueso("cabeza"); var abdomen = c.Hueso("abdomen");
            float H = m.H;
            switch (f.Id)
            {
                case Abeja:
                {
                    var r = new Vector3(H * 0.36f, H * 0.34f, m.Ab * 0.52f);
                    var centro = new Vector3(0f, -H * 0.04f, -m.Ab * 0.5f);
                    c.Elip(abdomen, 0, r, centro);
                    for (int i = 0; i < 3; i++) Aro(c, abdomen, 2, r, centro, -0.15f - i * 0.32f, H * 0.055f);
                    c.Tubo(abdomen, 2, centro + new Vector3(0f, 0f, -r.z * 0.92f), centro + new Vector3(0f, -H * 0.04f, -r.z * 1.3f), H * 0.045f, 0f);
                    c.Elip(torax, 0, new Vector3(m.Aw * 1.15f, m.Ah * 1.15f, m.To * 0.42f));   // pelusa
                    for (int k = 4; k < 6; k++) Bolita(c, c.Hueso("pata" + k + "_b"), 0, Vector3.one * H * 0.1f, new Vector3(0f, -m.Pata * 0.22f, 0f));   // polen
                    for (int i = 0; i < 2; i++)
                        Ala(c, i, 1, H, m.Al, 0f, new Vector2(0f, 0.04f), new Vector2(0.6f, 0.17f), new Vector2(1f, 0.02f), new Vector2(0.9f, -0.2f), new Vector2(0.4f, -0.22f));
                    break;
                }
                case Avispa:
                {
                    c.Tubo(abdomen, 2, Vector3.zero, new Vector3(0f, -H * 0.03f, -m.Ab * 0.3f), H * 0.05f, H * 0.05f);   // cintura
                    var r = new Vector3(H * 0.3f, H * 0.3f, m.Ab * 0.34f);
                    var centro = new Vector3(0f, -H * 0.06f, -m.Ab * 0.6f);
                    c.Elip(abdomen, 0, r, centro);
                    for (int i = 0; i < 3; i++) Aro(c, abdomen, 2, r, centro, 0.3f - i * 0.45f, H * 0.05f);
                    var fin = centro + new Vector3(0f, -H * 0.05f, -r.z * 0.8f);
                    c.Tubo(abdomen, 0, fin, fin + new Vector3(0f, -H * 0.1f, -m.Ab * 0.22f), H * 0.16f, H * 0.04f);
                    c.Tubo(abdomen, 2, fin + new Vector3(0f, -H * 0.1f, -m.Ab * 0.22f), fin + new Vector3(0f, -H * 0.2f, -m.Ab * 0.42f), H * 0.04f, 0f);
                    for (int i = 0; i < 2; i++)
                        Ala(c, i, 1, H, m.Al, 0f, new Vector2(0f, 0.03f), new Vector2(0.7f, 0.11f), new Vector2(1f, 0f), new Vector2(0.85f, -0.13f), new Vector2(0.3f, -0.11f));
                    break;
                }
                case Libelula:
                {
                    var p = new Vector3(0f, 0f, 0f);
                    for (int i = 0; i < 5; i++)
                    {
                        var q = new Vector3(0f, 0f, -m.Ab * 0.2f * (i + 1));
                        c.Tubo(abdomen, i % 2 == 0 ? 0 : 2, p, q, H * (0.17f - i * 0.018f), H * (0.14f - i * 0.018f));
                        p = q;
                    }
                    for (int s = -1; s <= 1; s += 2) c.Tubo(abdomen, 2, p, p + new Vector3(s * H * 0.12f, 0f, -H * 0.25f), H * 0.04f, 0f);
                    for (int s = -1; s <= 1; s += 2) Bolita(c, cabeza, 0, Vector3.one * m.Hr * 0.85f, new Vector3(s * m.Hr * 0.75f, m.Hr * 0.4f, m.Hr * 0.8f));
                    for (int i = 0; i < 2; i++)
                    {
                        Ala(c, i, 1, H, m.Al, 0.0f, new Vector2(0f, 0.05f), new Vector2(0.75f, 0.12f), new Vector2(1f, 0.05f), new Vector2(0.85f, -0.04f), new Vector2(0.1f, -0.02f));
                        Ala(c, i, 1, H, m.Al, -0.012f, new Vector2(0f, -0.1f), new Vector2(0.7f, -0.12f), new Vector2(0.95f, -0.2f), new Vector2(0.75f, -0.3f), new Vector2(0.1f, -0.24f));
                    }
                    break;
                }
                case Monarca:
                {
                    c.Elip(abdomen, 0, new Vector3(H * 0.13f, H * 0.13f, m.Ab * 0.5f), new Vector3(0f, 0f, -m.Ab * 0.45f));
                    for (int i = 0; i < 2; i++)
                    {
                        // delanteras: borde negro debajo, naranja encima, motas blancas en la punta
                        Ala(c, i, 0, H, m.Al, 0f, new Vector2(0f, 0.1f), new Vector2(0.5f, 0.55f), new Vector2(1f, 0.62f), new Vector2(1.02f, 0.35f), new Vector2(0.6f, -0.06f), new Vector2(0f, -0.04f));
                        Ala(c, i, 1, H, m.Al, 0.012f, new Vector2(0.05f, 0.08f), new Vector2(0.48f, 0.45f), new Vector2(0.82f, 0.5f), new Vector2(0.84f, 0.33f), new Vector2(0.55f, 0.02f), new Vector2(0.05f, 0f));
                        Ala(c, i, 0, H, m.Al, -0.008f, new Vector2(0f, -0.02f), new Vector2(0.6f, -0.04f), new Vector2(0.75f, -0.32f), new Vector2(0.55f, -0.58f), new Vector2(0.22f, -0.56f), new Vector2(0f, -0.2f));
                        Ala(c, i, 1, H, m.Al, 0.006f, new Vector2(0.05f, -0.06f), new Vector2(0.54f, -0.09f), new Vector2(0.63f, -0.3f), new Vector2(0.48f, -0.47f), new Vector2(0.24f, -0.46f), new Vector2(0.05f, -0.2f));
                        float s = i == 0 ? -1f : 1f; var ala = c.Hueso("ala" + i);
                        for (int k = 0; k < 3; k++) Bolita(c, ala, 2, new Vector3(m.Al * 0.035f, H * 0.012f, m.Al * 0.035f), new Vector3(s * m.Al * (0.82f + k * 0.07f), H * 0.012f, m.Al * (0.55f - k * 0.08f)));
                    }
                    break;
                }
                case Mosca:
                {
                    c.Elip(abdomen, 0, new Vector3(H * 0.42f, H * 0.34f, m.Ab * 0.55f), new Vector3(0f, -H * 0.02f, -m.Ab * 0.4f));
                    for (int s = -1; s <= 1; s += 2) Bolita(c, cabeza, 2, new Vector3(m.Hr * 0.55f, m.Hr * 0.75f, m.Hr * 0.65f), new Vector3(s * m.Hr * 0.68f, m.Hr * 0.3f, m.Hr * 0.95f));
                    c.Tubo(cabeza, 0, new Vector3(0f, -m.Hr * 0.4f, m.Hr), new Vector3(0f, -m.Hr * 1.7f, m.Hr * 1.3f), m.Hr * 0.18f, m.Hr * 0.3f);
                    for (int k = 0; k < 6; k++)   // tarsos oscuros (tapan el color de detalle)
                        c.Tubo(c.Hueso("pata" + k + "_b"), 0, Vector3.zero, new Vector3(0f, -m.Pata * 0.6f, 0f), H * 0.075f, H * 0.03f);
                    for (int i = 0; i < 2; i++)
                        Ala(c, i, 1, H, m.Al, 0f, new Vector2(0f, 0.05f), new Vector2(0.65f, 0.22f), new Vector2(1f, -0.05f), new Vector2(0.8f, -0.36f), new Vector2(0.25f, -0.28f));
                    break;
                }
                case Mosquito:
                {
                    c.Tubo(abdomen, 0, Vector3.zero, new Vector3(0f, H * 0.12f, -m.Ab * 0.55f), H * 0.08f, H * 0.14f);
                    c.Tubo(abdomen, 0, new Vector3(0f, H * 0.12f, -m.Ab * 0.55f), new Vector3(0f, H * 0.28f, -m.Ab), H * 0.14f, 0f);
                    for (int i = 0; i < 2; i++) Bolita(c, abdomen, 2, new Vector3(H * 0.14f, H * 0.14f, H * 0.04f), new Vector3(0f, H * (0.08f + i * 0.09f), -m.Ab * (0.4f + i * 0.3f)));
                    c.Tubo(cabeza, 0, new Vector3(0f, -m.Hr * 0.3f, m.Hr), new Vector3(0f, -H * 0.5f, m.Hr + H * 0.75f), H * 0.04f, H * 0.012f);   // probóscide
                    for (int k = 0; k < 6; k++)
                        c.Tubo(c.Hueso("pata" + k + "_b"), 0, new Vector3(0f, -m.Pata * 0.2f, 0f), new Vector3(0f, -m.Pata * 0.42f, 0f), H * 0.035f, H * 0.03f);
                    for (int i = 0; i < 2; i++)
                        Ala(c, i, 1, H, m.Al, 0f, new Vector2(0f, 0.02f), new Vector2(0.7f, 0.09f), new Vector2(1f, 0f), new Vector2(0.85f, -0.1f), new Vector2(0.3f, -0.07f));
                    break;
                }
                case Esfinge:
                {
                    var medio = new Vector3(0f, -H * 0.04f, -m.Ab * 0.4f);
                    c.Tubo(abdomen, 0, Vector3.zero, medio, H * 0.36f, H * 0.34f);
                    c.Tubo(abdomen, 0, medio, new Vector3(0f, -H * 0.1f, -m.Ab), H * 0.34f, 0f);
                    c.Tubo(abdomen, 1, new Vector3(0f, H * 0.3f, 0f), new Vector3(0f, H * 0.02f, -m.Ab * 0.82f), H * 0.07f, H * 0.03f);   // lineas rosas
                    for (int s = -1; s <= 1; s += 2) c.Tubo(abdomen, 1, new Vector3(s * H * 0.33f, 0f, -H * 0.05f), new Vector3(s * H * 0.1f, -H * 0.07f, -m.Ab * 0.82f), H * 0.08f, H * 0.03f);
                    var trompa = c.Hueso("espiritrompa", cabeza, new Vector3(0f, -m.Hr * 0.7f, m.Hr * 1.2f));
                    var p = Vector3.zero;
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * 1.25f, l = H * (0.22f - i * 0.028f);
                        var q = p + new Vector3(0f, -Mathf.Cos(a) * l, Mathf.Sin(a) * l);
                        c.Tubo(trompa, 2, p, q, H * 0.03f, H * 0.025f); p = q;
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Lamina(c.Hueso(i == 0 ? "antenaI" : "antenaD"), 2, H * 0.02f, Vector3.zero, new Vector3(s * H * 0.28f, H * 0.36f, H * 0.33f), new Vector3(s * H * 0.3f, H * 0.4f, H * 0.6f), new Vector3(s * H * 0.14f, H * 0.3f, H * 0.3f));
                        Ala(c, i, 0, H, m.Al, 0f, new Vector2(0f, 0.12f), new Vector2(0.6f, 0.28f), new Vector2(1.05f, 0.2f), new Vector2(0.65f, -0.12f), new Vector2(0f, -0.16f));
                        Ala(c, i, 1, H, m.Al, 0.012f, new Vector2(0.05f, 0.04f), new Vector2(0.95f, 0.18f), new Vector2(0.75f, 0.06f), new Vector2(0.05f, -0.07f));
                        Ala(c, i, 1, H, m.Al, -0.012f, new Vector2(0f, -0.14f), new Vector2(0.55f, -0.2f), new Vector2(0.35f, -0.4f), new Vector2(0.05f, -0.34f));
                    }
                    break;
                }
                case Efimera:
                {
                    var a = new Vector3(0f, H * 0.06f, -m.Ab * 0.45f); var b = new Vector3(0f, H * 0.3f, -m.Ab * 0.88f);
                    c.Tubo(abdomen, 0, Vector3.zero, a, H * 0.13f, H * 0.11f);
                    c.Tubo(abdomen, 0, a, b, H * 0.11f, H * 0.06f);
                    for (int s = -1; s <= 1; s++)   // tres colas
                    {
                        var medio = b + new Vector3(s * H * 0.3f, H * 0.35f, -H * 0.6f);
                        var fin = medio + new Vector3(s * H * 0.3f, H * 0.2f, -H * 0.75f);
                        c.Tubo(abdomen, 2, b, medio, H * 0.028f, H * 0.02f);
                        c.Tubo(abdomen, 2, medio, fin, H * 0.02f, H * 0.008f);
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        Ala(c, i, 1, H, m.Al, 0f, new Vector2(0f, 0.12f), new Vector2(0.65f, 0.26f), new Vector2(1f, 0.1f), new Vector2(0.8f, -0.24f), new Vector2(0.1f, -0.2f));
                        Ala(c, i, 1, H, m.Al, -0.012f, new Vector2(0f, -0.2f), new Vector2(0.4f, -0.27f), new Vector2(0.42f, -0.42f), new Vector2(0.15f, -0.44f));
                    }
                    break;
                }
            }
        }

        // Ala propia sobre el hueso del esqueleto: puntos (hacia afuera, hacia adelante) en fraccion del largo del ala; alto = desfase vertical /H.
        static void Ala(CuerpoAnimal c, int i, int color, float H, float al, float alto, params Vector2[] p)
        {
            float s = i == 0 ? -1f : 1f;
            var v = new Vector3[p.Length];
            for (int k = 0; k < p.Length; k++) v[k] = new Vector3(s * p[k].x * al, alto * H, p[k].y * al);
            c.Lamina(c.Hueso("ala" + i), color, H * 0.008f, v);
        }

        // Franja que rodea un abdomen elipsoidal a la altura 'z' (-1..1 de su largo).
        static void Aro(CuerpoAnimal c, Transform h, int color, Vector3 r, Vector3 centro, float z, float ancho)
        {
            float k = Mathf.Sqrt(Mathf.Max(0.1f, 1f - z * z)) * 1.06f;
            var p = centro + new Vector3(0f, 0f, z * r.z);
            c.Pieza(h, color, Formas.Tubo(new Vector3(0f, 0f, -ancho), new Vector3(0f, 0f, ancho), r.x * k, r.x * k, 7), p);
        }

        static void Bolita(CuerpoAnimal c, Transform h, int color, Vector3 radios, Vector3 pos) => c.Pieza(h, color, Formas.Elipsoide(radios, 5, 2), pos);

        // ------------------------------------------------------------- animacion
        static float Seno(float ciclos) => Marchas.Seno(ciclos);
        static float Pulso(float ciclos) { float s = Mathf.Max(0f, Seno(ciclos)); return s * s; }

        // Como lleva las alas cada especie cuando no vuela (si ya estan batiendo, no se tocan).
        static void AlasEnReposo(FichaAnimal f, Postura p)
        {
            if (p.AlaPliegue < 0.5f) return;
            switch (f.Id)
            {
                case Abeja: p.AlaPliegue = 0.8f; p.AlaSube = 12f; break;
                case Avispa: p.AlaPliegue = 0.68f; p.AlaSube = 18f; break;
                case Libelula: p.AlaPliegue = 0f; p.AlaSube = 4f; break;
                case Monarca: p.AlaPliegue = 0f; p.AlaSube = 10f; break;
                case Mosca: p.AlaPliegue = 0.6f; break;
                case Mosquito: p.AlaPliegue = 1.08f; break;
                case Esfinge: p.AlaPliegue = 0.42f; p.AlaSube = -4f; break;
                case Efimera: p.AlaPliegue = 0.35f; p.AlaSube = 72f; break;
            }
        }

        // Lleva la punta de la pata k a un punto dado en el espacio del modelo (fraccion del largo de pata).
        static void PieA(Postura p, FichaAnimal f, Medidas m, int k, float x, float y, float z, float peso = 1f)
        {
            float s = k % 2 == 0 ? -1f : 1f, a = (k / 2) / 2f;
            float zc = Mathf.Lerp(m.To * 0.35f, -m.To * 0.4f, a);
            var reposo = new Vector3(s * (m.Aw * 0.8f + m.Pata * 0.55f), 0f, zc + Mathf.Lerp(1f, -1f, a) * m.Pata * 0.35f) / m.Pata;
            var d = (new Vector3(s * x, y, z) - reposo) * peso;
            p.AlzarPie(k, d.x, d.y, d.z);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            AlasEnReposo(f, p);
            bool pica = f.Id == Abeja || f.Id == Avispa;
            if (clip == SP.Vida.Clips.Atacar)
            {
                Marchas.Ataque(t, out var prep, out var golpe);
                if (pica) { p.Girar("abdomen", 10f * prep - 45f * golpe); p.AlaSube += 30f * prep; }
                else p.Girar("abdomen", 14f * prep - 10f * golpe);
                if (f.Id == Mosquito) p.Cabeza += 20f * golpe;
            }
            else if (clip == SP.Vida.Clips.Quieto)
            {
                p.Girar("abdomen", 3f * Seno(t * 1.25f));
                if (f.Id == Monarca) p.AlaSube += 14f * Seno(t * 0.625f);
            }
            else if (clip == CuerpoAnimal.Reaccion && (f.Reaccion == "ataca" || f.Reaccion == "embiste")) { p.Girar("abdomen", -30f); p.AlaSube += 25f + 10f * Seno(t * 1.875f); p.AlaPliegue = 0.3f; }
            else if (clip == SP.Vida.Clips.Caminar && f.Id == Monarca) p.AlaSube += 20f * Seno(metros / (m0(f) * 0.6f));
        }

        static float m0(FichaAnimal f) => Mathf.Max(0.02f, f.P(0) * f.Alto);

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            var m = new Medidas(f);
            AlasEnReposo(f, p);
            switch (clip)
            {
                case "danza_del_meneo":   // avanza meneando la cola de lado a lado y zumbando las alas
                {
                    float menea = Seno(t * 1.875f), paso = Seno(t * 0.3125f);
                    p.Giro += 20f * menea; p.Alabeo += 8f * Seno(t * 1.875f + 0.25f);
                    p.Dz += 0.22f * paso; p.Dx += 0.08f * Seno(t * 0.625f);
                    p.Girar("abdomen", 8f, 24f * menea);
                    p.AlaPliegue = 0.45f; p.AlaSube = 14f + 16f * Seno(t * 1.875f);
                    p.Antena += 18f * Seno(t * 0.9375f);
                    break;
                }
                case "raspar_madera_para_nido":   // cabeza gacha raspando con las mandibulas mientras retrocede a tirones
                {
                    float muerde = Seno(t * 1.875f), tira = Pulso(t * 0.9375f);
                    p.Cabeceo += 16f; p.Cabeza += 20f + 12f * tira; p.Boca += 24f * muerde;
                    p.Dz += -0.22f * Seno(t * 0.3125f + 0.25f) - 0.07f * tira;
                    p.Girar("abdomen", 14f + 12f * Seno(t * 0.9375f));
                    p.Girar("antenaI", 28f + 18f * muerde); p.Girar("antenaD", 28f - 18f * muerde);
                    break;
                }
                case "limpiarse_los_ojos":   // ladea la cabezota y se pasa las patas delanteras por los ojos, primero una y despues otra
                {
                    float turno = Seno(t * 0.625f), frota = Seno(t * 1.25f);
                    p.CabezaAlabeo += 32f * turno; p.Cabeza += 8f * frota;
                    for (int i = 0; i < 2; i++)
                    {
                        float peso = 0.55f + (i == 0 ? -0.45f : 0.45f) * turno;
                        PieA(p, f, m, i, 0.95f, 0.9f + 0.1f * frota, 0.75f + 0.04f * frota, peso);
                    }
                    p.Girar("abdomen", -7f * Seno(t * 0.625f + 0.25f));
                    break;
                }
                case "abrir_alas_al_sol":   // posada: abre y cierra las alas muy despacio, alza el abdomen y mece las antenas
                {
                    float abre = Seno(t * 0.625f);
                    p.AlaPliegue = 0.05f; p.AlaSube = 40f + 38f * abre;
                    p.Cabeceo += -12f + 4f * abre; p.Dy += 0.08f * abre;
                    p.Girar("abdomen", -18f * abre);
                    p.Antena += 18f * Seno(t * 0.3125f); p.AntenaGiro += 30f * Seno(t * 0.625f + 0.25f);
                    break;
                }
                case "frotarse_las_patas_delanteras":   // junta las manos delante de la cara y las frota a destiempo
                {
                    float r = Seno(t * 1.875f);
                    p.Cabeceo += -9f; p.Cabeza += 14f + 8f * Seno(t * 0.625f); p.CabezaGiro += 16f * Seno(t * 0.9375f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        PieA(p, f, m, i, 0.14f, 0.45f + 0.12f * s * r, 1.15f + 0.14f * s * r);
                    }
                    p.Girar("abdomen", 5f * Seno(t * 1.25f));
                    break;
                }
                case "clavar_la_probóscide":   // baja la trompa, empuja dos veces y alza las patas traseras en balanceo
                {
                    float hunde = Pulso(t * 0.625f), bombea = Seno(t * 1.5625f);
                    p.Cabeceo += 8f + 18f * hunde; p.Cabeza += 14f * hunde; p.Dy += -0.12f * hunde; p.Dz += 0.14f * hunde;
                    p.Girar("abdomen", 16f * hunde + 7f * bombea);
                    for (int i = 0; i < 2; i++) PieA(p, f, m, 4 + i, 0.5f, 0.55f + 0.2f * Seno(t * 0.9375f + i * 0.5f), -0.75f);
                    p.Girar("antenaI", 14f * bombea, -16f); p.Girar("antenaD", -14f * bombea, 16f);
                    break;
                }
                case "calentar_alas_temblando":   // alas en alto tiritando, el cuerpo vibra, bombea el abdomen y desenrolla la trompa
                {
                    float tiembla = Seno(t * 2.1875f), bombea = Seno(t * 0.9375f);
                    p.AlaPliegue = 0.3f; p.AlaSube = 28f + 16f * tiembla;
                    p.Dy += 0.04f * Seno(t * 2.1875f) + 0.1f * Seno(t * 0.3125f); p.Alabeo += 4f * tiembla; p.Cabeceo += -7f;
                    p.Girar("abdomen", -12f * bombea);
                    p.Girar("espiritrompa", -35f - 30f * Seno(t * 0.625f - 0.25f));
                    p.Antena += -20f + 8f * tiembla; p.AntenaGiro += 14f * bombea;
                    break;
                }
                case "rebotar_en_vuelo_nupcial":   // sube aleteando y se deja caer en picado suave, con las patas delanteras en alto
                {
                    float sube = Seno(t * 0.9375f), ala = Seno(t * 1.875f);
                    p.Dy += 0.55f + 0.42f * sube; p.Cabeceo += -20f * Seno(t * 0.9375f + 0.25f);
                    p.AlaPliegue = 0.15f; p.AlaSube = 35f + 30f * ala * Mathf.Max(0f, Seno(t * 0.9375f + 0.25f));
                    p.Girar("abdomen", 16f * Seno(t * 0.9375f - 0.2f));
                    for (int i = 0; i < 2; i++) PieA(p, f, m, i, 0.85f, 1.05f + 0.22f * sube, 0.85f);
                    p.Patas = 0f;
                    for (int k = 2; k < 6; k++) p.AlzarPie(k, 0f, 0.5f + 0.4f * sube, -0.1f);
                    break;
                }
            }
        }
    }
}
