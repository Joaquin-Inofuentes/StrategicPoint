using UnityEngine;

namespace SP.Vida.Fauna
{
    // Medusas y equinodermos sobre el esqueleto Radial. Huesos propios: puas0..7 (erizo), seg0..4 y boca0..5 (pepino).
    // En los brazos, girar en +x los levanta; en +y los lleva hacia -x.
    [FamiliaVida("medusas", FamiliasAnimales.Mar)]
    public sealed class FamiliaMedusas : FamiliaAnimal
    {
        const int Sectores = 8, Anillos = 5, Bocas = 6;

        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var nucleo = c.Hueso("nucleo"); var manto = c.Hueso("manto");
            float H = f.Alto, largo = f.P(0) * H, grosor = f.P(1) * H, nr = f.P(2) * H * 0.5f, seg = largo / Radial.K;
            int n = Mathf.RoundToInt(f.P(3, 0));
            switch (f.Id)
            {
                case "medusas-01":   // aros de las gonadas y fleco fino en el borde de la campana
                {
                    float alto = nr * f.Buscar("medusa").N(0, 0.55f), b = nr * f.Buscar("velo").N(0, 0.25f);
                    for (int i = 0; i < 4; i++)
                    {
                        float g = i * 90f * Mathf.Deg2Rad;
                        c.Elip(manto, 2, new Vector3(nr * 0.2f, alto * 0.16f, nr * 0.2f), new Vector3(Mathf.Sin(g) * nr * 0.45f, alto * 1.14f, Mathf.Cos(g) * nr * 0.45f));
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        var h = c.Hueso("faldon" + i);
                        for (int s = -1; s <= 1; s++)
                            c.Tubo(h, 1, new Vector3(s * nr * 0.2f, -b * 0.8f, nr * 0.15f), new Vector3(s * nr * 0.24f, -b - nr * 0.3f, nr * 0.24f), nr * 0.03f, 0f);
                        c.Punta(h, new Vector3(0f, -b - nr * 0.3f, nr * 0.24f));
                    }
                    c.Punta(manto, new Vector3(0f, alto * 1.25f, 0f));
                    break;
                }

                case "medusas-02":   // campana cubica y dos hebras mas por esquina
                {
                    float alto = nr * f.Buscar("medusa").N(0, 1.3f);
                    c.Pieza(manto, 0, Formas.Tubo(Vector3.zero, new Vector3(0f, alto * 1.15f, 0f), nr * 1.38f, nr * 1.1f, 4), default, new Vector3(0f, 45f, 0f));
                    c.Elip(manto, 1, new Vector3(nr * 0.7f, alto * 0.25f, nr * 0.7f), new Vector3(0f, alto * 1.15f, 0f));
                    for (int j = 0; j < n; j++)
                        for (int k = 0; k < Radial.K; k++)
                            for (int s = -1; s <= 1; s += 2)
                            {
                                float x0 = s * nr * (0.1f + 0.17f * k), x1 = s * nr * (0.1f + 0.17f * (k + 1));
                                float r = grosor * 0.3f * (1f - 0.08f * k);
                                c.Tubo(c.Hueso("br" + j + "_" + k), 2, new Vector3(x0, 0f, 0f), new Vector3(x1, 0f, -seg * (s < 0 ? 0.92f : 1f)), r, r * 0.9f);
                            }
                    break;
                }

                case "medusas-03":   // dos tuberculos por eslabon sobre el lomo de cada brazo
                    for (int j = 0; j < n; j++)
                        for (int k = 0; k < Radial.K; k++)
                        {
                            float r = grosor * 0.5f * Mathf.Lerp(1f, 0.28f, (k + 0.5f) / Radial.K);
                            c.Tubo(c.Hueso("br" + j + "_" + k), 2, new Vector3(0f, r * 0.7f, -seg * 0.5f), new Vector3(0f, r * 1.45f, -seg * 0.5f), r * 0.3f, 0f);
                        }
                    break;

                case "medusas-04":   // caparazon y puas repartidas en sectores que se mueven por separado
                {
                    c.Elip(manto, 0, new Vector3(nr * 0.95f, grosor * 0.55f, nr * 0.95f));
                    const int puas = 72;
                    var h = new Transform[Sectores];
                    for (int s = 0; s < Sectores; s++) h[s] = c.Hueso("puas" + s, manto, Vector3.zero);
                    for (int i = 0; i < puas; i++)
                    {
                        float g = i * 2.39996f, y = 1f - (i + 0.5f) / puas, rr = Mathf.Sqrt(1f - y * y);
                        var dir = new Vector3(Mathf.Cos(g) * rr, y, Mathf.Sin(g) * rr);
                        int s = Mathf.FloorToInt(Mathf.Repeat(g / (Mathf.PI * 2f), 1f) * Sectores) % Sectores;
                        float fin = nr * 0.7f + H * (i % 3 == 0 ? 0.46f : 0.38f);
                        c.Tubo(h[s], i % 2 == 0 ? 1 : 2, dir * nr * 0.7f, dir * fin, nr * 0.07f, 0f);
                    }
                    for (int s = 0; s < Sectores; s++)
                    {
                        float g = (s + 0.5f) / Sectores * Mathf.PI * 2f;
                        c.Punta(h[s], new Vector3(Mathf.Cos(g) * 0.75f, 0.65f, Mathf.Sin(g) * 0.75f) * (nr * 0.7f + H * 0.4f));
                    }
                    break;
                }

                case "medusas-05":   // cuerpo en anillos, papilas y corona de tentaculos ramificados
                {
                    float r = grosor * 0.5f, paso = r * 1.45f;
                    Transform ultimo = null;
                    for (int i = 0; i < Anillos; i++)
                    {
                        var h = c.Hueso("seg" + i, nucleo, new Vector3(0f, 0f, (i - 2) * paso));
                        float k = i == 0 || i == Anillos - 1 ? 0.78f : i == 2 ? 1.02f : 0.95f;
                        c.Elip(h, 0, new Vector3(r * k, r * k, paso * 0.85f));
                        for (int a = -2; a <= 2; a++)
                        {
                            float g = a * 48f * Mathf.Deg2Rad;
                            var dir = new Vector3(Mathf.Sin(g), Mathf.Cos(g), 0f);
                            var z = new Vector3(0f, 0f, (a % 2 == 0 ? 0.25f : -0.25f) * paso);
                            c.Tubo(h, 1, dir * r * k * 0.8f + z, dir * r * k * 1.4f + z, r * 0.17f, 0f);
                        }
                        c.Punta(h, new Vector3(0f, r * k, 0f));
                        ultimo = h;
                    }
                    for (int i = 0; i < Bocas; i++)
                    {
                        float g = (i + 0.5f) * 360f / Bocas * Mathf.Deg2Rad;
                        var dir = new Vector3(Mathf.Sin(g), Mathf.Cos(g), 0f);
                        var h = c.Hueso("boca" + i, ultimo, dir * r * 0.35f + new Vector3(0f, 0f, paso * 0.7f));
                        var fin = dir * r * 0.55f + new Vector3(0f, 0f, r * 1.1f);
                        c.Tubo(h, 1, Vector3.zero, fin, r * 0.14f, r * 0.09f);
                        c.Elip(h, 2, new Vector3(r * 0.27f, r * 0.27f, r * 0.14f), fin);
                        c.Punta(h, fin);
                    }
                    break;
                }

                case "medusas-06":   // espinas a los costados de los brazos
                    for (int j = 0; j < n; j++)
                        for (int k = 0; k < 3; k++)
                        {
                            var h = c.Hueso("br" + j + "_" + k);
                            for (int s = -1; s <= 1; s += 2)
                                c.Tubo(h, 1, new Vector3(0f, 0f, -seg * 0.5f), new Vector3(s * grosor * 1.3f, 0f, -seg * 0.8f), grosor * 0.16f, 0f);
                        }
                    break;
            }
        }

        static float Pulso(float t, float periodo) => Mathf.SmoothStep(0f, 1f, 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / periodo));

        static void Soltar(Postura p) { for (int i = 0; i < Postura.MaxPies; i++) p.Apoyado[i] = false; }

        // La campana se cierra k (0..1): los ocho faldones entran juntos.
        static void Campana(Postura p, float grados)
        {
            for (int i = 0; i < 8; i++) p.Girar(Nombres.De("faldon", i), grados);
        }

        // Onda de puas que da la vuelta al erizo.
        static void Puas(Postura p, float ciclos, float grados, int vueltas)
        {
            for (int s = 0; s < Sectores; s++)
            {
                float g = (s + 0.5f) / Sectores, a = grados * Marchas.Seno(ciclos - g * vueltas);
                float x = Mathf.Cos(g * Mathf.PI * 2f), z = Mathf.Sin(g * Mathf.PI * 2f);
                p.Girar(Nombres.De("puas", s), -z * a * 0.5f, a * 0.7f, x * a * 0.5f);
            }
        }

        // Peristalsis: una joroba que corre de atras hacia adelante.
        static void Peristalsis(Postura p, float ciclos, float grados, float empuje)
        {
            for (int i = 0; i < Anillos; i++)
            {
                float fase = ciclos - i * 0.2f;
                p.Girar(Nombres.De("seg", i), grados * Marchas.Seno(fase));
                p.Desplazar(Nombres.De("seg", i), 0f, Mathf.Abs(empuje) * (0.5f + 0.5f * Marchas.Seno(fase + 0.25f)), empuje * Marchas.Seno(fase));
            }
        }

        // Los brazos de medusa cuelgan casi a plomo: si pasan la vertical la orientacion del eslabon salta media vuelta.
        static void SinPasarLaVertical(Postura p)
        {
            p.RadOnda *= 0.4f; p.Abrir = Mathf.Max(p.Abrir, -2f) + 10f; p.Curvar = Mathf.Max(p.Curvar, -12f);
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            if (f.Id == "medusas-02") SinPasarLaVertical(p);
            switch (clip)
            {
                case "bombear_campana":   // contrae la campana de golpe, sube y vuelve a caer abierta
                {
                    float k = Pulso(t, 1.6f);
                    Campana(p, -20f + 55f * k);
                    p.Dy += 0.45f * Pulso(t - 0.35f, 1.6f);
                    p.Cabeza += 9f * Marchas.Seno(t / 3.2f); p.CabezaAlabeo += 7f * Marchas.Seno(t / 3.2f + 0.25f);
                    break;
                }
                case "azotar_tentaculos":   // barre los cuatro manojos a los costados en latigazos y ladea el cubo
                {
                    for (int j = 0; j < 4; j++)
                    {
                        float s = j < 2 ? 1f : -1f;
                        for (int k = 0; k < Radial.K; k++)
                            p.Girar(Nombres.De("br", j, "_", k), 0f, 0f, (k == 0 ? 22f : 13f) * Marchas.Seno(t * 0.9375f - k * 0.14f + j * 0.25f) + (k == 0 ? s * 6f : 0f));
                    }
                    p.Alabeo += 14f * Marchas.Seno(t * 0.9375f + 0.25f); p.Dx += 0.3f * Marchas.Seno(t * 0.9375f); p.Giro += 25f * Marchas.Seno(t / 3.2f);
                    break;
                }
                case "alzar_punta_de_brazo":   // de a un brazo por vez levanta la punta, como olfateando
                {
                    float vuelta = Mathf.Repeat(t / 3.2f, 1f) * 5f;
                    for (int j = 0; j < 5; j++)
                    {
                        float d = Mathf.Repeat(vuelta - j + 2.5f, 5f) - 2.5f;
                        float k = Mathf.Abs(d) < 1f ? 0.5f + 0.5f * Mathf.Cos(d * Mathf.PI) : 0f;
                        p.Girar(Nombres.De("br", j, "_1"), 18f * k); p.Girar(Nombres.De("br", j, "_2"), 26f * k);
                        p.Girar(Nombres.De("br", j, "_3"), 30f * k); p.Girar(Nombres.De("br", j, "_4"), 28f * k);
                        if (k > 0.01f) p.Apoyado[j] = false;
                    }
                    p.CabezaGiro += 12f * Marchas.Seno(t / 3.2f);
                    break;
                }
                case "ondear_puas":
                    Puas(p, t * 1.25f, 24f, 2);
                    p.CabezaGiro += 10f * Marchas.Seno(t / 3.2f);
                    break;
                case "barrer_sedimento":   // los tentaculos barren el fondo y entran a la boca de a uno
                {
                    for (int i = 0; i < Bocas; i++)
                    {
                        float g = (i + 0.5f) * 360f / Bocas * Mathf.Deg2Rad, k = Marchas.Seno(t * 0.9375f + (i % 2) * 0.5f + i * 0.08f);
                        p.Girar(Nombres.De("boca", i), Mathf.Cos(g) * 38f * k, -Mathf.Sin(g) * 38f * k);
                    }
                    p.Girar("seg4", 16f + 14f * Marchas.Seno(t * 0.625f));
                    p.Girar("seg3", 9f * Marchas.Seno(t * 0.625f - 0.2f));
                    p.Girar("seg0", 0f, 15f * Marchas.Seno(t * 0.3125f));
                    break;
                }
                case "remar_con_dos_brazos":   // dos pares de brazos reman en espejo y el quinto apunta adelante
                {
                    Soltar(p);
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.625f + 0.25f);
                    for (int l = 0; l < 2; l++)
                    {
                        float s = l == 0 ? 1f : -1f;
                        string d = l == 0 ? "br1_" : "br4_", tr = l == 0 ? "br2_" : "br3_";
                        p.Girar(Nombres.Mas(d, "0"), 14f * Mathf.Max(0f, b), s * 34f * a);
                        p.Girar(Nombres.Mas(d, "2"), 0f, -s * 30f * b); p.Girar(Nombres.Mas(d, "3"), 0f, -s * 24f * b);
                        p.Girar(Nombres.Mas(tr, "0"), 0f, s * 16f * a); p.Girar(Nombres.Mas(tr, "2"), 0f, s * 20f * b);
                    }
                    for (int k = 1; k < Radial.K; k++) p.Girar(Nombres.De("br0_", k), 0f, 17f * Marchas.Seno(t * 1.25f - k * 0.2f));
                    p.Dz += 0.35f * b; p.Cabeceo += -5f * Mathf.Max(0f, b);
                    break;
                }
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            bool nada = clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr;
            float ritmo = clip == SP.Vida.Clips.Correr ? 1.25f : 0.625f;
            switch (f.Id)
            {
                case "medusas-01":
                    if (nada) Campana(p, -8f + 30f * Pulso(t, 1f / ritmo));
                    else if (clip == CuerpoAnimal.Reaccion) Campana(p, 12f * Marchas.Seno(t / 1.6f));
                    break;
                case "medusas-02":
                    SinPasarLaVertical(p);
                    break;
                case "medusas-04":
                    if (nada) Puas(p, t * ritmo * 1.6f, 16f, 1);
                    else if (clip == SP.Vida.Clips.Quieto) Puas(p, t * 0.3125f, 7f, 1);
                    else if (clip == SP.Vida.Clips.Atacar) { Marchas.Ataque(t, out var prep, out var golpe); Puas(p, 0.25f, -18f * prep + 24f * golpe, 4); p.Cabeceo = 0f; }
                    else if (clip == SP.Vida.Clips.Dano) Puas(p, t * 1.6f, 18f * Marchas.Sacudida(t), 3);
                    else if (clip == CuerpoAnimal.Reaccion) Puas(p, t * 0.625f, 10f, 4);
                    break;
                case "medusas-05":
                    if (nada) Peristalsis(p, t * ritmo, 12f, 0.18f);
                    else if (clip == SP.Vida.Clips.Atacar)
                    {
                        Marchas.Ataque(t, out var prep, out var golpe);
                        p.Girar("seg4", -28f * prep + 22f * golpe); p.Girar("seg3", -16f * prep + 12f * golpe); p.Girar("seg0", 14f * prep);
                    }
                    else if (clip == CuerpoAnimal.Reaccion)   // se acorta y esconde la corona
                    {
                        for (int i = 0; i < Anillos; i++) p.Desplazar(Nombres.De("seg", i), 0f, 0f, (2 - i) * 0.3f);
                        for (int i = 0; i < Bocas; i++) p.Desplazar(Nombres.De("boca", i), 0f, 0f, -0.8f);
                        float k = 1f + 0.08f * Marchas.Seno(t / 1.6f);
                        p.Girar("seg0", -16f * k); p.Girar("seg1", -8f * k); p.Girar("seg3", 8f * k); p.Girar("seg4", 16f * k);
                    }
                    else if (clip != SP.Vida.Clips.Morir) Peristalsis(p, t * 0.625f, clip == SP.Vida.Clips.Dano ? 16f : 6f, 0.05f);
                    break;
            }
        }
    }
}
