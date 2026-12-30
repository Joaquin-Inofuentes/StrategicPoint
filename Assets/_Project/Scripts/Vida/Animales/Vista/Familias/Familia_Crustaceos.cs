using UnityEngine;

namespace SP.Vida.Fauna
{
    // Crustaceos. El esqueleto pone cefalotorax, cabeza, abdomen, patas, antenas y pinzas; aqui van mazas,
    // abanicos de cola (laminas), espinas, las placas de la cochinilla y la caracola del ermitaño.
    [FamiliaVida("crustaceos", FamiliasAnimales.Blandos)]
    public sealed class FamiliaCrustaceos : FamiliaAnimal
    {
        const string Violinista = "crustaceos-01", Bogavante = "crustaceos-02", Langosta = "crustaceos-03", Mantis = "crustaceos-04",
            Cochinilla = "crustaceos-05", Ermitanio = "crustaceos-06", Japones = "crustaceos-07";

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            float H = f.Alto, pata = f.P(0) * H, ab = f.P(1) * H, to = f.P(2) * H, an = f.P(3) * H, pz = f.P(4) * H;
            float aw = to * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f), ah = to * 0.38f * f.Buscar("alto").NSeguro(0, 1f);
            float hr = to * 0.3f;
            var torax = c.Hueso("torax"); var cabeza = c.Hueso("cabeza"); var abdomen = c.Hueso("abdomen");
            var mano = new Vector3(0f, 0f, pz * 0.35f);
            switch (f.Id)
            {
                case Violinista:
                {
                    // caparazon trapezoidal y la pinza gigante, alta y aplanada
                    c.Lamina(torax, 0, ah * 0.5f, new Vector3(-aw * 1.35f, ah * 0.8f, to * 0.5f), new Vector3(aw * 1.35f, ah * 0.8f, to * 0.5f),
                        new Vector3(aw * 0.7f, ah * 0.8f, -to * 0.55f), new Vector3(-aw * 0.7f, ah * 0.8f, -to * 0.55f));
                    var b = c.Hueso("brazo1_b");
                    c.Elip(b, 1, new Vector3(pz * 0.16f, pz * 0.34f, pz * 0.42f), mano + new Vector3(0f, pz * 0.12f, pz * 0.45f));
                    c.Tubo(b, 1, mano + new Vector3(0f, pz * 0.3f, pz * 0.65f), mano + new Vector3(0f, pz * 0.12f, pz * 1.35f), pz * 0.14f, 0f);
                    c.Tubo(b, 1, mano + new Vector3(0f, -pz * 0.08f, pz * 0.65f), mano + new Vector3(0f, -pz * 0.05f, pz * 1.3f), pz * 0.1f, 0f);
                    break;
                }
                case Bogavante:
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float k = i == 1 ? 1.25f : 1f;
                        c.Elip(c.Hueso("brazo" + i + "_b"), 0, new Vector3(pz * 0.24f, pz * 0.13f, pz * 0.36f) * k, mano + new Vector3(0f, 0f, pz * 0.28f));
                    }
                    Abanico(c, abdomen, 1, ab, aw * 1.9f, ah);
                    c.Tubo(cabeza, 0, new Vector3(0f, hr * 0.6f, hr), new Vector3(0f, hr * 1.1f, hr * 3.4f), hr * 0.35f, 0f);
                    break;
                }
                case Langosta:
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var a = c.Hueso(i == 0 ? "antenaI" : "antenaD");
                        var m = new Vector3(s * an * 0.25f, an * 0.45f, an * 0.45f);
                        var tip = m + new Vector3(s * an * 0.2f, -an * 0.05f, an * 0.45f);
                        c.Tubo(a, 0, Vector3.zero, m, H * 0.11f, H * 0.075f);
                        c.Tubo(a, 1, m, tip, H * 0.075f, H * 0.025f);
                        // cuernos sobre los ojos y puas del lomo
                        c.Tubo(cabeza, 1, new Vector3(s * hr * 0.6f, hr * 0.6f, hr), new Vector3(s * hr * 1.3f, hr * 2.6f, hr * 2f), hr * 0.3f, 0f);
                        c.Tubo(torax, 1, new Vector3(s * aw * 0.55f, ah * 0.6f, 0f), new Vector3(s * aw * 0.85f, ah * 1.9f, to * 0.3f), H * 0.08f, 0f);
                    }
                    Abanico(c, abdomen, 0, ab, aw * 1.6f, ah);
                    break;
                }
                case Mantis:
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var b = c.Hueso("brazo" + i + "_b");
                        c.Elip(b, 2, Vector3.one * pz * 0.18f, new Vector3(-s * pz * 0.05f, pz * 0.45f, pz * 0.4f));
                        // escamas de las antenas, como paletas
                        c.Lamina(cabeza, 1, H * 0.03f, new Vector3(s * hr * 0.5f, 0f, hr), new Vector3(s * hr * 3.2f, hr * 0.3f, hr * 2.2f), new Vector3(s * hr * 3f, hr * 0.3f, hr * 3.6f), new Vector3(s * hr * 1.6f, 0f, hr * 3f));
                    }
                    Abanico(c, abdomen, 2, ab, aw * 2.6f, ah);
                    break;
                }
                case Cochinilla:
                {
                    // placas solapadas; las tres de atras tienen hueso propio para cerrarse en bolita
                    c.Elip(torax, 0, new Vector3(aw * 1.15f, ah * 1.15f, to * 0.42f), new Vector3(0f, ah * 0.2f, to * 0.1f));
                    Transform padre = abdomen; var pos = Vector3.zero;
                    for (int i = 0; i < 3; i++)
                    {
                        var h = c.Hueso("placa" + (i + 1), padre, pos);
                        float k = 1.2f - i * 0.17f;
                        c.Elip(h, i == 1 ? 1 : 0, new Vector3(aw * k, ah * k, ab * 0.24f), new Vector3(0f, ah * 0.2f, -ab * 0.17f));
                        padre = h; pos = new Vector3(0f, 0f, -ab * 0.3f);
                    }
                    break;
                }
                case Ermitanio:
                {
                    var h = c.Hueso("caracola", abdomen, new Vector3(0f, ah * 0.5f, -ab * 0.5f));
                    var p0 = new Vector3(0f, H * 0.22f, -H * 0.1f);
                    c.Elip(h, 1, new Vector3(H * 0.48f, H * 0.5f, H * 0.55f), p0);
                    var p1 = p0 + new Vector3(H * 0.06f, H * 0.42f, -H * 0.26f);
                    c.Elip(h, 2, new Vector3(H * 0.34f, H * 0.33f, H * 0.35f), p1);
                    var p2 = p1 + new Vector3(H * 0.07f, H * 0.28f, -H * 0.18f);
                    c.Elip(h, 1, new Vector3(H * 0.22f, H * 0.21f, H * 0.22f), p2);
                    c.Tubo(h, 2, p2, p2 + new Vector3(H * 0.08f, H * 0.36f, -H * 0.25f), H * 0.14f, 0f);
                    c.Punta(h, p2 + new Vector3(H * 0.08f, H * 0.36f, -H * 0.25f));
                    break;
                }
                case Japones:
                {
                    // caparazon en pera con rostro bifido y puas; nudos en las rodillas
                    c.Tubo(torax, 0, new Vector3(0f, ah * 0.4f, -to * 0.2f), new Vector3(0f, ah * 0.5f, to * 0.9f), aw * 0.95f, aw * 0.2f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(cabeza, 0, new Vector3(s * hr * 0.3f, hr * 0.5f, hr), new Vector3(s * hr * 1.1f, hr * 1.4f, hr * 4f), hr * 0.3f, 0f);
                        c.Tubo(torax, 2, new Vector3(s * aw * 0.5f, ah * 0.7f, -to * 0.2f), new Vector3(s * aw * 1.1f, ah * 2.2f, -to * 0.5f), to * 0.09f, 0f);
                    }
                    for (int k = 0; k < 8; k++) c.Pieza(c.Hueso("pata" + k + "_b"), 1, Formas.Elipsoide(Vector3.one * pata * 0.032f, 5, 2));
                    break;
                }
            }
        }

        static void Abanico(CuerpoAnimal c, Transform abdomen, int color, float ab, float ancho, float ah)
        {
            var h = c.Hueso("abanico", abdomen, new Vector3(0f, 0f, -ab * 0.85f));
            c.Lamina(h, color, ah * 0.2f, new Vector3(-ancho * 0.25f, 0f, 0f), new Vector3(ancho * 0.25f, 0f, 0f), new Vector3(ancho, 0f, -ab * 0.3f),
                new Vector3(ancho * 0.45f, 0f, -ab * 0.45f), new Vector3(-ancho * 0.45f, 0f, -ab * 0.45f), new Vector3(-ancho, 0f, -ab * 0.3f));
            c.Punta(h, new Vector3(0f, 0f, -ab * 0.45f));
        }

        // ------------------------------------------------------------- animacion
        static float Seno(float ciclos) => Marchas.Seno(ciclos);
        static float Suave(float ciclos) => 0.5f - 0.5f * Mathf.Cos(ciclos * Mathf.PI * 2f);

        static void Brazo(Postura p, int i, float alza, float abre, float codo = 0f)
        {
            float s = i == 0 ? -1f : 1f;
            p.Girar(Nombres.De("brazo", i, "_a"), -alza, s * abre);
            p.Girar(Nombres.De("brazo", i, "_b"), -codo);
        }

        static void Bolita(Postura p, float k)
        {
            for (int i = 1; i <= 3; i++) p.Girar(Nombres.De("placa", i), -34f * k);
            p.Girar("abdomen", -18f * k);
            p.Cabeza += 45f * k; p.Antena += -50f * k;
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (f.Id == Cochinilla)
            {
                if (clip == CuerpoAnimal.Reaccion) Bolita(p, 0.85f + 0.05f * Seno(t));
                else if (clip == SP.Vida.Clips.Dano) Bolita(p, 0.5f * Mathf.Abs(Marchas.Sacudida(t)));
            }
            if ((f.Id == Bogavante || f.Id == Langosta || f.Id == Mantis) && clip == SP.Vida.Clips.Atacar)
            {
                Marchas.Ataque(t, out var prep, out var golpe);
                p.Girar("abanico", 25f * prep - 20f * golpe);
            }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "agitar_pinza_gigante":   // la pinza grande sube, saluda hacia afuera y baja; el cuerpo se empina con ella
                {
                    float k = Suave(t * 0.9375f), afuera = Seno(t * 0.9375f);
                    Brazo(p, 1, 62f * k, 26f * afuera, 24f * k);
                    Brazo(p, 0, 8f * Seno(t * 1.875f), 0f);
                    p.Dy += 0.14f * k; p.Alabeo += -10f * k; p.Cabeceo += -6f * k;
                    break;
                }
                case "coletear_abanico":   // bate la cola bajo el cuerpo y despliega el abanico, con las pinzas en guardia
                {
                    float v = Seno(t * 1.25f);
                    p.Girar("abdomen", -6f + 20f * v);
                    p.Girar("abanico", -12f + 28f * Seno(t * 1.25f - 0.2f));
                    p.Dz += -0.14f * Suave(t * 1.25f); p.Cabeceo += -9f;
                    p.PinzaAlza += 24f; p.Pinza += 22f * Seno(t * 0.625f);
                    p.Antena += 18f * Seno(t * 0.625f + 0.25f);
                    break;
                }
                case "chirriar_antenas":   // frota la base de las antenas: una sube mientras la otra baja, y el cuerpo vibra de lado
                {
                    float a = Seno(t * 1.5625f), b = Seno(t * 0.625f);
                    p.Girar("antenaI", 24f * a, -22f * b);
                    p.Girar("antenaD", -24f * a, 22f * b + 8f * a);
                    p.Giro += 8f * b; p.Alabeo += 3f * a; p.Cabeza += -8f + 6f * a;
                    p.Girar("abdomen", 8f * Seno(t * 0.9375f)); p.Girar("abanico", 16f * Seno(t * 0.9375f + 0.3f));
                    for (int i = 0; i < 2; i++) p.AlzarPie(i, 0f, 0.14f * Suave(t * 0.9375f + i * 0.5f), 0.1f);
                    break;
                }
                case "golpear_con_maza":   // arma las mazas, las dispara hacia adelante una tras otra y gira la cabeza mirando
                {
                    p.Cabeceo += -14f; p.CabezaGiro += 24f * Seno(t * 0.625f); p.CabezaAlabeo += 16f * Seno(t * 0.9375f);
                    for (int i = 0; i < 2; i++)
                    {
                        float golpe = Mathf.Max(0f, Seno(t * 0.9375f + i * 0.5f)); golpe *= golpe * golpe;
                        Brazo(p, i, -14f + 36f * golpe, 8f, -35f + 80f * golpe);
                        p.Desplazar(Nombres.De("brazo", i, "_a"), 0f, 0f, 0.3f * golpe);
                    }
                    p.Dz += 0.14f * Suave(t * 1.875f);
                    p.Girar("abanico", 18f * Seno(t * 0.625f)); p.Girar("abdomen", 7f * Seno(t * 0.625f + 0.3f));
                    break;
                }
                case "enroscarse_en_bolita":   // se cierra en bola, se empina y vuelve a estirarse
                {
                    float k = Suave(t * 0.3125f); k = k * k * (3f - 2f * k);
                    Bolita(p, k);
                    p.Dy += 0.12f * k; p.Cabeceo += 12f * k;
                    break;
                }
                case "asomarse_de_la_caracola":   // se retrae tapando la entrada con las pinzas, asoma despacio y tantea
                {
                    float k = Suave(t * 0.3125f + 0.5f), tantea = Seno(t * 1.25f) * (1f - k);
                    p.Dz += -0.3f * k; p.Dy += -0.16f * k; p.Cabeceo += -12f * k;
                    p.Cabeza += 30f * k; p.Antena += -45f * k + 26f * tantea; p.AntenaGiro += 22f * tantea;
                    Brazo(p, 0, -6f * k, -24f * k); Brazo(p, 1, 8f * k + 6f * tantea, -30f * k, 10f * tantea);
                    p.Girar("caracola", -14f * k, 0f, 7f * Seno(t * 0.625f));
                    break;
                }
                case "llevar_bocados_a_la_boca":   // se mece sobre los zancos y alterna las pinzas hasta la boca
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float k = Suave(t * 0.625f + i * 0.5f), s = i == 0 ? -1f : 1f;
                        Brazo(p, i, -6f + 20f * k, -34f * k, 52f * k);
                        p.Girar(Nombres.De("dedo", i), 0f, -s * 18f * Seno(t * 1.25f + i * 0.5f));
                    }
                    p.Boca += 16f + 16f * Seno(t * 1.5625f); p.Cabeza += 8f * Seno(t * 0.625f);
                    p.Dx += 0.05f * Seno(t * 0.3125f); p.Dy += 0.025f * Seno(t * 0.625f); p.Alabeo += 4f * Seno(t * 0.3125f);
                    break;
                }
            }
        }
    }
}
