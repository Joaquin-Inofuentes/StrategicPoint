using UnityEngine;

namespace SP.Vida.Fauna
{
    // Insectos saltadores y caminadores. El esqueleto pone torax, cabeza, abdomen, antenas, alas y patas;
    // aqui van ovipositor, cercos, protorax de mantis, hoja cortada, escudo, pinzas de tijereta y trompa de pulga.
    [FamiliaVida("saltadores", FamiliasAnimales.Blandos)]
    public sealed class FamiliaSaltadores : FamiliaAnimal
    {
        const string Saltamontes = "saltadores-01", Grillo = "saltadores-02", Mantis = "saltadores-03", Hormiga = "saltadores-04",
            Palo = "saltadores-05", Cucaracha = "saltadores-06", Tijereta = "saltadores-07", Pulga = "saltadores-08";

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            // las mismas medidas que usa el esqueleto Artropodo
            float H = f.Alto, ab = f.P(1) * H, to = f.P(2) * H;
            float aw = to * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f), ah = to * 0.38f * f.Buscar("alto").NSeguro(0, 1f);
            float hr = to * 0.3f * f.Buscar("craneo").NSeguro(0, 1f);
            var torax = c.Hueso("torax"); var cabeza = c.Hueso("cabeza"); var abdomen = c.Hueso("abdomen");
            switch (f.Id)
            {
                case Saltamontes:
                {
                    // ovipositor en sable
                    var h = c.Hueso("cola", abdomen, new Vector3(0f, -ah * 0.2f, -ab * 0.9f));
                    var medio = new Vector3(0f, H * 0.08f, -H * 0.55f);
                    c.Tubo(h, 2, Vector3.zero, medio, H * 0.09f, H * 0.06f);
                    c.Tubo(h, 2, medio, new Vector3(0f, H * 0.38f, -H * 1.05f), H * 0.06f, 0f);
                    c.Lamina(torax, 1, H * 0.04f, new Vector3(0f, ah * 0.8f, to * 0.45f), new Vector3(0f, ah * 1.5f, -to * 0.1f), new Vector3(0f, ah * 0.8f, -to * 0.65f));
                    break;
                }
                case Grillo:
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso("cerco" + i, abdomen, new Vector3(s * aw * 0.4f, 0f, -ab * 0.85f));
                        c.Tubo(h, 2, Vector3.zero, new Vector3(s * H * 0.5f, H * 0.2f, -H * 1.1f), H * 0.07f, 0f);
                        c.Punta(h, new Vector3(s * H * 0.5f, H * 0.2f, -H * 1.1f));
                    }
                    break;
                }
                case Mantis:
                {
                    // protorax largo y erguido: la cabeza y los brazos suben con el
                    var alto = new Vector3(0f, H * 0.68f, H * 0.6f);
                    c.Tubo(torax, 0, new Vector3(0f, 0f, to * 0.2f), alto, H * 0.11f, H * 0.075f);
                    cabeza.localPosition = alto + new Vector3(0f, H * 0.04f, 0f);
                    c.Lamina(cabeza, 0, H * 0.04f, new Vector3(-hr * 1.5f, hr * 0.7f, hr * 0.7f), new Vector3(hr * 1.5f, hr * 0.7f, hr * 0.7f), new Vector3(0f, -hr * 1.3f, hr * 1.1f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        c.Hueso("brazo" + i + "_a").localPosition = new Vector3(s * H * 0.13f, H * 0.4f, H * 0.45f);
                    }
                    c.Elip(abdomen, 0, new Vector3(aw * 1.4f, ah * 0.8f, ab * 0.38f), new Vector3(0f, 0f, -ab * 0.6f));
                    break;
                }
                case Hormiga:
                {
                    // cintura fina (peciolo) y gaster separado
                    var junta = new Vector3(0f, H * 0.1f, -H * 0.3f);
                    c.Tubo(abdomen, 0, -junta, Vector3.zero, H * 0.06f, H * 0.06f);
                    c.Elip(abdomen, 0, Vector3.one * H * 0.11f, -junta * 0.45f);
                    abdomen.localPosition += junta;
                    // la hoja cortada, en alto entre las mandibulas y volcada sobre el lomo
                    var h = c.Hueso("hoja", c.Hueso("mandibula"), new Vector3(0f, H * 0.05f, H * 0.1f));
                    c.Tubo(h, 2, Vector3.zero, new Vector3(0f, H * 0.6f, -H * 0.15f), H * 0.045f, H * 0.035f);
                    c.Lamina(h, 2, H * 0.05f, new Vector3(0f, H * 0.5f, -H * 0.12f), new Vector3(H * 0.6f, H * 1.0f, -H * 0.35f), new Vector3(H * 0.45f, H * 1.6f, -H * 0.75f),
                        new Vector3(0f, H * 1.85f, -H * 1.0f), new Vector3(-H * 0.55f, H * 1.35f, -H * 0.65f), new Vector3(-H * 0.5f, H * 0.8f, -H * 0.25f));
                    c.Punta(h, new Vector3(0f, H * 1.85f, -H * 1.0f));
                    for (int s = -1; s <= 1; s += 2) c.Tubo(torax, 1, new Vector3(s * aw * 0.5f, ah * 0.6f, -to * 0.2f), new Vector3(s * aw * 1.1f, ah * 1.8f, -to * 0.4f), H * 0.05f, 0f);
                    break;
                }
                case Palo:
                {
                    // nudos de ramita
                    for (int i = 0; i < 4; i++)
                    {
                        float s = i % 2 == 0 ? -1f : 1f, z = -ab * (0.18f + i * 0.21f);
                        c.Tubo(abdomen, i % 2 == 0 ? 2 : 1, new Vector3(0f, 0f, z), new Vector3(s * H * 0.22f, H * 0.2f, z - H * 0.18f), H * 0.05f, 0f);
                    }
                    break;
                }
                case Cucaracha:
                {
                    // escudo (pronoto) que tapa la cabeza y alas chatas sobre el abdomen
                    c.Elip(torax, 1, new Vector3(aw * 1.05f, ah * 0.6f, to * 0.55f), new Vector3(0f, ah * 0.75f, to * 0.35f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso("tegmina" + i, torax, new Vector3(s * aw * 0.2f, ah * (1.05f + i * 0.08f), -to * 0.1f));
                        c.Lamina(h, 2, H * 0.03f, new Vector3(-s * aw * 0.3f, 0f, 0f), new Vector3(s * aw * 0.75f, -ah * 0.1f, -to * 0.2f), new Vector3(s * aw * 0.7f, -ah * 0.2f, -ab * 0.8f),
                            new Vector3(s * aw * 0.1f, 0f, -ab * 1.15f), new Vector3(-s * aw * 0.25f, 0f, -ab * 0.6f));
                        var cerco = c.Hueso("cerco" + i, abdomen, new Vector3(s * aw * 0.4f, 0f, -ab * 0.88f));
                        c.Tubo(cerco, 1, Vector3.zero, new Vector3(s * H * 0.35f, 0f, -H * 0.4f), H * 0.07f, 0f);
                    }
                    break;
                }
                case Tijereta:
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var h = c.Hueso("tenaza" + i, abdomen, new Vector3(s * aw * 0.55f, 0f, -ab * 0.9f));
                        var a = new Vector3(s * H * 0.42f, H * 0.1f, -H * 0.45f);
                        var b = new Vector3(s * H * 0.34f, H * 0.2f, -H * 0.95f);
                        var d = new Vector3(-s * H * 0.08f, H * 0.22f, -H * 1.2f);
                        c.Tubo(h, 1, Vector3.zero, a, H * 0.11f, H * 0.09f);
                        c.Tubo(h, 1, a, b, H * 0.09f, H * 0.065f);
                        c.Tubo(h, 1, b, d, H * 0.065f, 0f);
                        c.Punta(h, d);
                    }
                    // elitros cortos
                    for (int s = -1; s <= 1; s += 2) c.Elip(torax, 1, new Vector3(aw * 0.55f, ah * 0.5f, to * 0.45f), new Vector3(s * aw * 0.45f, ah * 0.75f, -to * 0.3f));
                    break;
                }
                case Pulga:
                {
                    // lomo alto, trompa que pica y peine de cerdas
                    c.Elip(abdomen, 0, new Vector3(aw * 0.95f, ah * 1.15f, ab * 0.55f), new Vector3(0f, ah * 0.25f, -ab * 0.4f));
                    var h = c.Hueso("trompa", cabeza, new Vector3(0f, -hr * 0.5f, hr * 1.1f));
                    c.Tubo(h, 2, Vector3.zero, new Vector3(0f, -H * 0.3f, H * 0.14f), H * 0.055f, 0f);
                    for (int i = 0; i < 4; i++)
                    {
                        var raiz = new Vector3(0f, ah * 1.2f, -ab * (0.15f + i * 0.2f));
                        c.Tubo(abdomen, 1, raiz, raiz + new Vector3(0f, H * 0.2f, -H * 0.2f), H * 0.04f, 0f);
                    }
                    break;
                }
            }
        }

        // ------------------------------------------------------------- animacion
        static float Seno(float ciclos) => Marchas.Seno(ciclos);
        static float Pulso(float ciclos) { float s = Mathf.Max(0f, Seno(ciclos)); return s * s; }

        // Piezas propias en los clips comunes.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            float onda = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr ? Seno(metros / Mathf.Max(0.02f, f.VelCorre)) : Seno(t / 1.6f);
            float abre = 0f;
            if (clip == SP.Vida.Clips.Atacar) { Marchas.Ataque(t, out var prep, out var golpe); abre = 25f * prep - 12f * golpe; }
            else if (clip == SP.Vida.Clips.Dano) abre = 30f * Marchas.Sacudida(t);
            else if (clip == CuerpoAnimal.Reaccion && f.Reaccion == "ataca") abre = 20f;
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                p.Girar(Nombres.De("cerco", i), -abre * 0.3f, s * (5f * onda + abre * 0.4f));
                p.Girar(Nombres.De("tenaza", i), 0f, -s * (6f * onda + abre));
                p.Girar(Nombres.De("tegmina", i), 0f, s * (2f * onda + abre * 0.3f));
            }
            p.Girar("cola", 5f * onda + abre * 0.4f);
            p.Girar("hoja", 4f * onda, 0f, 6f * onda);
            p.Girar("trompa", 8f * onda - abre);
            // las patas traseras largas quedan muy plegadas: con menos rebote no dan tirones al correr
            if (clip == SP.Vida.Clips.Correr && (f.Id == Saltamontes || f.Id == Grillo)) p.Dy *= 0.4f;
            if (f.Id == Tijereta && (clip == SP.Vida.Clips.Atacar || clip == CuerpoAnimal.Reaccion))
                p.Girar("abdomen", clip == CuerpoAnimal.Reaccion ? 28f : Mathf.Abs(abre));
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "estridular_con_tegminas":   // alza las alas delanteras y las frota rapido; las antenas tantean despacio
                {
                    float frote = Seno(t * 1.875f);
                    p.Cabeceo += -9f; p.Dy += 0.04f * Seno(t * 0.9375f);
                    p.Antena = 14f + 16f * Seno(t * 0.625f); p.AntenaGiro = 24f * Seno(t * 0.3125f);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        p.Girar(Nombres.De("ala", i), 0f, s * 16f * frote, s * (38f + 6f * frote));
                    }
                    p.Girar("abdomen", 6f * Seno(t * 1.875f + 0.25f));
                    p.Girar("cola", 10f * frote);
                    break;
                }
                case "excavar_madriguera":   // cabeza baja, las patas delanteras escarban turnandose y las traseras patean la tierra
                {
                    p.Cabeceo += 16f; p.Cabeza += 14f + 10f * Seno(t * 1.25f); p.Dy += -0.06f;
                    p.Giro += 10f * Seno(t * 0.625f);
                    for (int i = 0; i < 2; i++)
                    {
                        float fase = t * 1.25f + i * 0.5f;
                        p.AlzarPie(i, 0f, 0.3f * Pulso(fase), 0.28f * Seno(fase + 0.25f));
                        p.AlzarPie(4 + i, 0f, 0.35f * Pulso(t * 0.625f + i * 0.5f), -0.3f * Pulso(t * 0.625f + i * 0.5f));
                        p.Girar(Nombres.De("cerco", i), 12f * Seno(t * 1.25f), (i == 0 ? -1f : 1f) * 10f * Seno(t * 0.625f));
                    }
                    break;
                }
                case "balanceo_y_zarpazo":   // se mece de lado como una hoja y de golpe dispara los brazos
                {
                    float mecer = Seno(t * 0.625f), zarpa = Pulso(t * 0.3125f); zarpa *= zarpa;
                    p.Dx += 0.22f * mecer; p.Alabeo += 9f * mecer;
                    p.CabezaGiro = 30f * Seno(t * 0.9375f); p.CabezaAlabeo = -10f * mecer;
                    p.PinzaAlza = 42f * zarpa - 6f; p.Pinza = 8f * Seno(t * 1.25f) + 28f * zarpa;
                    for (int i = 0; i < 2; i++)
                    {
                        p.Girar(Nombres.De("brazo", i, "_b"), -28f * zarpa);
                        p.Girar(Nombres.De("ala", i), 0f, 0f, (i == 0 ? -1f : 1f) * 18f * zarpa);
                    }
                    p.Girar("abdomen", -8f * mecer);
                    break;
                }
                case "cortar_y_alzar_hoja":   // muerde con las mandibulas, baja la cabeza y levanta la hoja; marca el paso con las delanteras
                {
                    float alza = Seno(t * 0.625f);
                    p.Cabeza += 24f * alza; p.Cabeceo += 6f * alza; p.Dz += 0.1f * alza;
                    p.Boca = 28f * Seno(t * 1.875f);
                    p.Antena = 20f * Seno(t * 1.25f); p.AntenaGiro = 14f;
                    p.Girar("hoja", -18f * alza, 0f, 14f * Seno(t * 0.9375f));
                    p.Girar("abdomen", -18f * Pulso(t * 1.25f));
                    for (int i = 0; i < 2; i++) p.AlzarPie(i, 0f, 0.16f * Pulso(t * 0.9375f + i * 0.5f), 0.1f * Seno(t * 0.9375f + i * 0.5f));
                    break;
                }
                case "fingir_rama_seca":   // estira las patas delanteras con las antenas juntas y tiembla como rama al viento
                {
                    float viento = Seno(t * 0.3125f), temblor = Seno(t * 0.9375f);
                    p.Cabeceo += -12f + 6f * viento; p.Dz += 0.09f * temblor; p.Dy += 0.05f * Seno(t * 0.625f);
                    p.Alabeo += 5f * Seno(t * 0.625f + 0.3f);
                    p.Antena = -18f; p.AntenaGiro = -20f;
                    p.Girar("abdomen", 9f + 8f * temblor, 7f * viento);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        p.AlzarPie(i, -s * 0.3f, 0.5f + 0.07f * Seno(t * 0.625f + i * 0.2f), 0.45f);
                    }
                    break;
                }
                case "acicalar_antena":   // ladea la cabeza y con una pata delantera peina primero una antena y despues la otra
                {
                    float turno = Seno(t * 0.3125f);
                    float izq = Mathf.Clamp01(0.5f + 2f * turno), der = 1f - izq;
                    p.CabezaAlabeo = 20f * turno; p.CabezaGiro = -22f * turno; p.Cabeza += 14f;
                    p.Alabeo += 6f * turno; p.Boca = 20f * Seno(t * 1.875f);
                    float tiron = Seno(t * 1.25f);
                    p.AlzarPie(0, 0.28f * izq, (0.4f + 0.12f * tiron) * izq, (0.25f + 0.18f * tiron) * izq);
                    p.AlzarPie(1, -0.28f * der, (0.4f + 0.12f * tiron) * der, (0.25f + 0.18f * tiron) * der);
                    p.Girar("antenaI", (30f + 10f * tiron) * izq, 24f * izq);
                    p.Girar("antenaD", (30f + 10f * tiron) * der, -24f * der);
                    for (int i = 0; i < 2; i++) p.Girar(Nombres.De("cerco", i), 9f * Seno(t * 0.9375f + i * 0.5f));
                    break;
                }
                case "abrir_pinzas_caudales":   // arquea el abdomen sobre el lomo y abre y cierra las pinzas
                {
                    float sube = 0.5f - 0.5f * Mathf.Cos(t * 0.625f * Mathf.PI * 2f), chasca = Seno(t * 1.5625f);
                    p.Cabeceo += 7f * sube; p.Giro += 14f * Seno(t * 0.3125f);
                    p.Girar("abdomen", 16f + 28f * sube, 9f * Seno(t * 0.9375f));
                    p.Antena = 10f * Seno(t * 0.9375f); p.AntenaGiro = 20f * sube;
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        p.Girar(Nombres.De("tenaza", i), 10f * sube, -s * (10f + 18f * chasca));
                    }
                    break;
                }
                case "cargar_resorte_de_salto":   // se agacha despacio, tiembla y se dispara hacia arriba recogiendo las patas
                {
                    float fase = Mathf.Repeat(t * 0.625f, 1f);
                    float carga = fase < 0.6f ? Mathf.SmoothStep(0f, 1f, fase / 0.6f) : Mathf.SmoothStep(1f, 0f, (fase - 0.6f) / 0.12f);
                    float salto = fase > 0.62f ? Mathf.Sin((fase - 0.62f) / 0.38f * Mathf.PI) : 0f;
                    p.Dy += -0.18f * carga + 0.75f * salto; p.Cabeceo += 14f * carga - 20f * salto; p.Dz += -0.08f * carga + 0.12f * salto;
                    p.Cabeza += 12f * carga;
                    p.Girar("trompa", -30f * carga);
                    p.Girar("abdomen", 12f * carga - 16f * salto);
                    for (int i = 0; i < 6; i++) if (salto > 0f) p.AlzarPie(i, 0f, 0.6f * salto, (i >= 4 ? -0.3f : 0f) * salto);
                    break;
                }
            }
        }
    }
}
