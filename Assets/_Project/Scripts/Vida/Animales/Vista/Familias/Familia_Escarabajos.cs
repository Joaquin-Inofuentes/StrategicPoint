using UnityEngine;

namespace SP.Vida.Fauna
{
    // Escarabajos. El esqueleto pone torax, cabeza, abdomen, seis patas, antenas y alas; aqui van elitros moviles,
    // cuernos, tenazas, la bola del pelotero y el cuello del gorgojo.
    [FamiliaVida("escarabajos", FamiliasAnimales.Blandos)]
    public sealed class FamiliaEscarabajos : FamiliaAnimal
    {
        const string Hercules = "escarabajos-01", Ciervo = "escarabajos-02", Pelotero = "escarabajos-03", Mariquita = "escarabajos-04",
            Luciernaga = "escarabajos-05", Jirafa = "escarabajos-06", Rosalia = "escarabajos-07";

        // Las mismas medidas que usa el esqueleto Artropodo.
        struct Medidas
        {
            public float H, Pata, Ab, To, An, Aw, Ah, Hr;
            public Medidas(FichaAnimal f)
            {
                H = f.Alto; Pata = f.P(0) * H; Ab = f.P(1) * H; To = f.P(2) * H; An = f.P(3) * H;
                Aw = To * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f); Ah = To * 0.38f * f.Buscar("alto").NSeguro(0, 1f);
                Hr = To * 0.3f * f.Buscar("craneo").NSeguro(0, 1f);
            }
            public float RadioBola => H * 1.15f;
            public Vector3 CentroBola => new Vector3(0f, RadioBola, -(To * 0.45f + Ab + RadioBola * 0.85f));
        }

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var m = new Medidas(f);
            var torax = c.Hueso("torax"); var cabeza = c.Hueso("cabeza");
            switch (f.Id)
            {
                case Hercules:
                {
                    Elitros(c, m, 1, 0.7f, 1.15f, m.Ab + m.To * 0.2f);
                    // cuerno del protorax: largo, hacia adelante y con la punta caida
                    var a = new Vector3(0f, m.Ah * 0.7f, m.To * 0.15f);
                    var b = new Vector3(0f, m.Ah + m.To * 0.75f, m.To * 1.35f);
                    var d = new Vector3(0f, m.Ah + m.To * 0.4f, m.To * 2.3f);
                    c.Tubo(torax, 0, a, b, m.To * 0.24f, m.To * 0.13f);
                    c.Tubo(torax, 0, b, d, m.To * 0.13f, 0f);
                    c.Tubo(torax, 2, Vector3.Lerp(a, b, 0.65f), Vector3.Lerp(a, b, 0.65f) + new Vector3(0f, -m.To * 0.35f, m.To * 0.05f), m.To * 0.08f, 0f);
                    // cuerno de la cabeza: sube a encontrarse con el otro
                    var e = new Vector3(0f, -m.Hr * 0.2f, m.To * 0.9f);
                    var g = new Vector3(0f, m.To * 0.35f, m.To * 1.55f);
                    c.Tubo(cabeza, 0, new Vector3(0f, 0f, m.Hr), e, m.To * 0.15f, m.To * 0.11f);
                    c.Tubo(cabeza, 0, e, g, m.To * 0.11f, 0f);
                    c.Punta(cabeza, g);
                    break;
                }
                case Ciervo:
                {
                    Elitros(c, m, 1, 0.66f, 0.95f, m.Ab + m.To * 0.15f);
                    float l = m.H * 1.9f, r = m.H * 0.13f;
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var q = c.Hueso("tenaza" + i, cabeza, new Vector3(s * m.Hr * 0.7f, 0f, m.Hr * 1.2f));
                        var a = new Vector3(s * l * 0.38f, l * 0.08f, l * 0.4f);
                        var b = new Vector3(s * l * 0.36f, l * 0.14f, l * 0.78f);
                        var d = new Vector3(s * l * 0.02f, l * 0.08f, l);
                        c.Tubo(q, 2, Vector3.zero, a, r, r * 0.85f);
                        c.Tubo(q, 2, a, b, r * 0.85f, r * 0.65f);
                        c.Tubo(q, 2, b, d, r * 0.65f, 0f);
                        c.Tubo(q, 2, a, a + new Vector3(-s * l * 0.28f, 0f, l * 0.1f), r * 0.55f, 0f);
                        c.Tubo(q, 2, b, b + new Vector3(s * l * 0.02f, l * 0.02f, l * 0.25f), r * 0.45f, 0f);
                        c.Punta(q, d);
                    }
                    break;
                }
                case Pelotero:
                {
                    Elitros(c, m, 1, 0.66f, 1.1f, m.Ab + m.To * 0.1f);
                    // clipeo dentado, como una pala
                    for (int i = -2; i <= 2; i++)
                    {
                        var raiz = new Vector3(i * m.Hr * 0.4f, -m.Hr * 0.2f, m.Hr * 1.2f);
                        c.Tubo(cabeza, 2, raiz, raiz + new Vector3(i * m.Hr * 0.25f, 0f, m.Hr * (1.1f - Mathf.Abs(i) * 0.15f)), m.Hr * 0.22f, 0f);
                    }
                    var bola = c.Hueso("bola", c.Modelo, m.CentroBola);
                    c.Pieza(bola, 2, Formas.Elipsoide(Vector3.one * m.RadioBola, 8, 5));
                    for (int i = 0; i < 5; i++)   // pajitas, para que se vea rodar
                    {
                        float a = i * 1.26f;
                        var dir = new Vector3(0.35f * (i % 2 == 0 ? 1f : -1f), Mathf.Sin(a), Mathf.Cos(a)).normalized;
                        c.Tubo(bola, 1, dir * m.RadioBola * 0.85f, dir * m.RadioBola * 1.12f, m.H * 0.07f, 0f);
                    }
                    break;
                }
                case Mariquita:
                {
                    float largo = m.Ab + m.To * 0.35f;
                    Elitros(c, m, 1, 0.82f, 2.3f, largo);
                    float rx = m.Aw * 0.82f, ry = m.Ah * 2.3f, rz = largo * 0.55f;
                    var centro = new Vector3(m.Aw * 0.25f, -m.Ah * 0.1f, -largo * 0.48f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso(i == 0 ? "elitroI" : "elitroD");
                        // tres puntos por elitro, pegados a la cupula
                        foreach (var dir in new[] { new Vector3(0.25f, 0.85f, 0.45f), new Vector3(0.8f, 0.55f, 0f), new Vector3(0.3f, 0.8f, -0.5f) })
                        {
                            var n = dir.normalized;
                            var q = new Vector3(s * (centro.x + n.x * rx), centro.y + n.y * ry, centro.z + n.z * rz);
                            c.Pieza(h, 0, Formas.Elipsoide(Vector3.one * m.H * 0.16f, 5, 2), q);
                        }
                    }
                    c.Pieza(torax, 0, Formas.Elipsoide(Vector3.one * m.H * 0.17f, 5, 2), new Vector3(0f, m.Ah * 1.9f, -m.To * 0.15f));   // el septimo
                    for (int s = -1; s <= 1; s += 2)   // manchas claras del pronoto
                        c.Pieza(torax, 2, Formas.Elipsoide(Vector3.one * m.H * 0.13f, 5, 2), new Vector3(s * m.Aw * 0.6f, m.Ah * 0.6f, m.To * 0.38f));
                    break;
                }
                case Luciernaga:
                {
                    Elitros(c, m, 0, 0.55f, 0.8f, m.Ab * 0.72f);
                    // pronoto en escudo que tapa la cabeza
                    c.Lamina(torax, 1, m.H * 0.05f, new Vector3(-m.Aw * 1.5f, m.Ah * 0.8f, m.To * 0.1f), new Vector3(-m.Aw * 0.9f, m.Ah * 1.1f, m.To * 1.1f),
                        new Vector3(m.Aw * 0.9f, m.Ah * 1.1f, m.To * 1.1f), new Vector3(m.Aw * 1.5f, m.Ah * 0.8f, m.To * 0.1f));
                    break;
                }
                case Jirafa:
                {
                    Elitros(c, m, 1, 0.75f, 1.7f, m.Ab + m.To * 0.15f);
                    float seg = m.H * 1.15f, r = m.H * 0.14f;
                    var c1 = c.Hueso("cuello1", torax, new Vector3(0f, m.Ah * 0.3f, m.To * 0.45f));
                    var fin1 = new Vector3(0f, seg * 0.85f, seg * 0.55f);
                    var c2 = c.Hueso("cuello2", c1, fin1);
                    var fin2 = new Vector3(0f, seg * 0.6f, seg * 0.8f);
                    c.Tubo(c1, 0, Vector3.zero, fin1, r * 1.3f, r);
                    c.Tubo(c2, 0, Vector3.zero, fin2, r, r * 0.8f);
                    cabeza.SetParent(c2, false);
                    cabeza.localPosition = fin2;
                    break;
                }
                case Rosalia:
                {
                    Elitros(c, m, 1, 0.62f, 1.0f, m.Ab + m.To * 0.2f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso(i == 0 ? "elitroI" : "elitroD");
                        // manchas negras de los elitros
                        for (int k = 0; k < 2; k++)
                            c.Pieza(h, 2, Formas.Elipsoide(new Vector3(m.Aw * 0.3f, m.H * 0.05f, m.Ab * 0.11f), 5, 2), new Vector3(s * m.Aw * 0.35f, m.Ah * 0.8f, -m.Ab * (0.35f + k * 0.4f)));
                        // mechones a lo largo de la antena
                        var antena = c.Hueso(i == 0 ? "antenaI" : "antenaD");
                        var medio = new Vector3(s * m.An * 0.25f, m.An * 0.45f, m.An * 0.45f);
                        c.Pieza(antena, 2, Formas.Elipsoide(Vector3.one * m.H * 0.13f, 5, 2), medio * 0.55f);
                        c.Pieza(antena, 2, Formas.Elipsoide(Vector3.one * m.H * 0.16f, 5, 2), medio);
                        c.Pieza(antena, 2, Formas.Elipsoide(Vector3.one * m.H * 0.11f, 5, 2), medio + new Vector3(s * m.An * 0.1f, -m.An * 0.12f, m.An * 0.23f));
                    }
                    break;
                }
            }
        }

        // Dos elitros con la bisagra adelante, para poder abrirlos.
        static void Elitros(CuerpoAnimal c, Medidas m, int color, float ancho, float alto, float largo)
        {
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                var h = c.Hueso(i == 0 ? "elitroI" : "elitroD", c.Hueso("torax"), new Vector3(s * m.Aw * 0.15f, m.Ah * 0.6f, 0f));
                c.Elip(h, color, new Vector3(m.Aw * ancho, m.Ah * alto, largo * 0.55f), new Vector3(s * m.Aw * 0.25f, -m.Ah * 0.1f, -largo * 0.48f));
            }
        }

        // ------------------------------------------------------------- animacion
        static float Seno(float ciclos) => Marchas.Seno(ciclos);
        static float Pulso(float ciclos) { float s = Mathf.Max(0f, Seno(ciclos)); return s * s; }

        // abre: guiñada hacia afuera; sube: levanta la punta.
        static void AbrirElitros(Postura p, float abre, float sube)
        {
            p.Girar("elitroI", sube, abre, sube * 0.4f);
            p.Girar("elitroD", sube, -abre, -sube * 0.4f);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (p.AlaPliegue < 0.5f) AbrirElitros(p, 42f, 28f);   // en vuelo los elitros van abiertos
            else if (clip == SP.Vida.Clips.Dano) { float k = Marchas.Sacudida(t); AbrirElitros(p, 16f * k, 10f * k); }
            if (f.Id == Ciervo)
            {
                float abre = p.Pinza * 0.35f + p.Boca * 0.5f;
                p.Girar("tenaza0", 0f, -abre); p.Girar("tenaza1", 0f, abre);
            }
            if (f.Id == Jirafa) { p.Girar("cuello1", p.Cabeza * 0.4f); p.Girar("cuello2", p.Cabeza * 0.4f, p.CabezaGiro * 0.5f); }
            if (f.Id == Pelotero && (clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr))
            {
                var m = new Medidas(f);
                p.Girar("bola", metros / m.RadioBola * Mathf.Rad2Deg);
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            var m = new Medidas(f);
            switch (clip)
            {
                case "levantar_rival_con_cuerno":   // se agacha metiendo el cuerno por debajo y lo alza de golpe
                {
                    float carga = Pulso(t * 0.625f), alza = Pulso(t * 0.625f - 0.3f);
                    p.Cabeceo += 13f * carga - 24f * alza; p.Cabeza += 10f * carga - 18f * alza;
                    p.Dz += 0.14f * carga - 0.04f * alza; p.Dy += -0.07f * carga + 0.1f * alza;
                    p.Girar("elitroI", -6f * alza); p.Girar("elitroD", -6f * alza);
                    p.Antena += 20f * Seno(t * 1.25f);
                    break;
                }
                case "trabar_tenazas_en_duelo":   // abre las tenazas, las cierra y forcejea torciendo al rival
                {
                    float a = Seno(t * 0.9375f), tuerce = Seno(t * 0.625f);
                    p.Girar("tenaza0", 0f, -20f * a); p.Girar("tenaza1", 0f, 20f * a);
                    p.Cabeceo += -14f; p.Giro += 16f * tuerce; p.Alabeo += 9f * Seno(t * 0.625f + 0.25f);
                    p.Cabeza += -6f - 8f * Pulso(t * 0.9375f + 0.5f); p.CabezaAlabeo += 14f * tuerce;
                    break;
                }
                case "rodar_bola_de_estiercol":   // cabeza abajo, empuja la bola hacia atras con las patas traseras
                {
                    float paso = Seno(t * 1.25f);
                    p.Cabeceo += 24f; p.Cabeza += 8f + 6f * Seno(t * 1.25f); p.Dy += 0.05f + 0.025f * paso;
                    p.Dz += -0.06f + 0.05f * paso;
                    p.Girar("bola", -112.5f * t);
                    p.Desplazar("bola", 0f, 0f, -0.05f + 0.05f * paso);
                    var centro = m.CentroBola;
                    float z = Mathf.Lerp(m.To * 0.35f, -m.To * 0.4f, 1f) - m.Pata * 0.35f;
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f, r = Seno(t * 1.25f + i * 0.5f);
                        var reposo = new Vector3(s * (m.Aw * 0.8f + m.Pata * 0.55f), 0f, z);
                        var meta = centro + new Vector3(s * m.RadioBola * 0.75f, m.RadioBola * (0.1f + 0.25f * r), m.RadioBola * 0.7f);
                        var d = (meta - reposo) / m.Pata;
                        p.AlzarPie(4 + i, d.x, d.y, d.z);
                        p.AlzarPie(i, 0f, 0.07f * Pulso(t * 0.625f + i * 0.5f), -0.06f * r);
                    }
                    break;
                }
                case "abrir_elitros_y_alas":   // abre la cupula, despliega las alas, bate dos veces y vuelve a guardar
                {
                    float abre = Mathf.SmoothStep(0f, 1f, Seno(t * 0.3125f) * 1.6f + 0.3f);
                    AbrirElitros(p, 48f * abre, 34f * abre);
                    p.AlaPliegue = 1f - abre; p.AlaSube += 24f * abre * Seno(t * 1.875f);
                    p.Cabeceo += -9f * abre; p.Dy += 0.12f * abre; p.Cabeza += 7f * Seno(t * 0.625f);
                    break;
                }
                case "trazar_destello_en_j":   // baja, sube en J con el farol adelantado y las alas entreabiertas
                {
                    float sube = Pulso(t * 0.625f), baja = Pulso(t * 0.625f + 0.3f);
                    p.Dy += -0.08f * baja + 0.2f * sube; p.Dz += 0.1f * Seno(t * 0.625f - 0.25f);
                    p.Cabeceo += -30f * sube + 8f * baja;
                    p.Girar("abdomen", -10f - 30f * sube + 16f * baja);
                    AbrirElitros(p, 34f, 24f + 8f * sube);
                    p.AlaPliegue = 0.15f; p.AlaSube += 22f * Seno(t * 1.875f) - 8f;
                    p.AntenaGiro += 18f * Seno(t * 0.9375f);
                    break;
                }
                case "cabecear_cuello_de_jirafa":   // saludo del macho: el cuello largo sube y baja, la cabeza compensa
                {
                    float v = Seno(t * 0.9375f), lado = Seno(t * 0.3125f);
                    p.Girar("cuello1", 20f * v, 9f * lado);
                    p.Girar("cuello2", 17f * Seno(t * 0.9375f - 0.18f), 12f * lado);
                    p.Cabeza += -22f * Seno(t * 0.9375f - 0.3f);
                    p.Cabeceo += 5f * v; p.Dz += 0.05f * Seno(t * 0.9375f + 0.25f);
                    p.Girar("elitroI", 5f * Pulso(t * 1.875f)); p.Girar("elitroD", 5f * Pulso(t * 1.875f));
                    break;
                }
                case "explorar_con_antenas_largas":   // las antenas barren por separado, una alta mientras la otra tantea
                {
                    p.Girar("antenaI", 26f * Seno(t * 0.625f), -30f * Seno(t * 0.3125f) - 14f);
                    p.Girar("antenaD", 26f * Seno(t * 0.625f + 0.5f), 30f * Seno(t * 0.9375f) + 14f);
                    p.CabezaGiro += 17f * Seno(t * 0.625f + 0.25f); p.CabezaAlabeo += 9f * Seno(t * 0.9375f);
                    p.Dx += 0.07f * Seno(t * 0.3125f);
                    p.AlzarPie(0, 0f, 0.3f * Pulso(t * 0.625f), 0.12f * Pulso(t * 0.625f));
                    p.AlzarPie(1, 0f, 0.3f * Pulso(t * 0.625f + 0.5f), 0.12f * Pulso(t * 0.625f + 0.5f));
                    break;
                }
            }
        }
    }
}
