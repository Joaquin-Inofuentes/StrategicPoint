using UnityEngine;

namespace SP.Vida.Fauna
{
    // Razas de perro. EJEMPLO de familia: Construir agrega piezas propias; Gesto define el clip propio de cada especie sobre la pose 'quieto'.
    [FamiliaVida("perros", FamiliasAnimales.Terrestres)]
    public sealed class FamiliaPerros : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco");
            float d = f.P(4) * f.Alto * 0.62f, w = f.P(6) * f.Alto, l = f.P(2) * f.Alto;
            switch (f.Id)
            {
                case "perros-02":   // manchas
                    for (int i = 0; i < 7; i++)
                        c.Elip(tronco, 1, new Vector3(w * 0.1f, w * 0.1f, w * 0.12f), new Vector3((i % 2 == 0 ? 1 : -1) * w * 0.44f, w * (0.05f + 0.12f * (i % 3)), l * (0.4f - i * 0.13f)));
                    break;
                case "perros-04":   // barrilito de rescate
                    c.Tubo(c.Hueso("cuello1"), 1, new Vector3(-d * 0.3f, -d * 0.75f, d * 0.2f), new Vector3(d * 0.3f, -d * 0.75f, d * 0.2f), d * 0.24f, d * 0.24f);
                    break;
                case "perros-07":   // pompones en las patas
                    for (int i = 0; i < 4; i++) { var h = c.Hueso("pata" + i + "_c"); c.Elip(h, 0, Vector3.one * f.Alto * 0.07f, new Vector3(0f, -f.Alto * 0.05f, 0f)); }
                    break;
                case "perros-08":   // antifaz
                    c.Elip(cabeza, 1, new Vector3(d * 0.36f, d * 0.22f, d * 0.2f), new Vector3(0f, -d * 0.12f, d * 0.55f));
                    break;
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == SP.Vida.Clips.Correr && (f.Id == "perros-05" || f.Id == "perros-08")) { p.Cabeceo *= 0.5f; p.Lomo *= 0.5f; p.Dy *= 0.6f; }
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "olfatear":   // trufa al piso, barriendo
                    p.Cuello += 62f; p.Cabeza += -12f + 7f * Marchas.Seno(t * 1.8f); p.CabezaGiro += 28f * Marchas.Seno(t / 1.6f); p.Cola += 55f; p.Giro += 9f * Marchas.Seno(t * 0.625f); p.Dz += 0.14f * Marchas.Seno(t * 0.625f + 0.25f); p.AlzarPie(1, 0f, 0.2f, 0.12f); break;
                case "girar_cola":   // cola como aspa y cadera que acompaña
                    p.Cola += 30f * Marchas.Seno(t * 1.1f); p.ColaGiro += 45f * Marchas.Seno(t * 1.1f + 0.25f); p.Giro += 8f * Marchas.Seno(t * 1.1f); p.CabezaGiro += 35f; p.Orejas += 20f * Marchas.Seno(t * 2.2f); break;
                case "escarbar":   // cabeza metida de costado en la madriguera, cuerpo que culebrea y cola latigando
                {
                    float a = Marchas.Seno(t * 1.25f), b = Marchas.Seno(t * 1.25f + 0.25f);
                    p.Cuello += 30f; p.CuelloGiro += 34f * a; p.CabezaAlabeo += 30f * b; p.Giro += 11f * a; p.Dx += 0.12f * b;
                    p.ColaGiro += 40f * Marchas.Seno(t * 1.25f + 0.5f); p.Cola += 45f; p.Orejas += 25f * b; break;
                }
                case "sacudirse":   // rolido rapido de todo el cuerpo
                {
                    float a = Marchas.Seno(t * 1.9f);
                    p.Alabeo += 11f * a; p.CabezaAlabeo += -26f * a; p.Orejas += 35f * a; p.ColaGiro += 30f * a; p.Cuello += 14f; break;
                }
                case "estirarse":   // pecho abajo, grupa arriba
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f);
                    p.Cabeceo += 24f * k; p.Dy += -0.22f * k; p.Cuello += -34f * k; p.Cabeza += -10f * k; p.Cola += 50f * k; p.Boca += 30f * k * k;
                    p.AlzarPie(0, 0f, 0f, 0.35f * k); p.AlzarPie(1, 0f, 0f, 0.35f * k); p.Apoyado[0] = p.Apoyado[1] = true; break;
                }
                case "roncar":   // echado, respira hondo
                    p.Dy += -0.34f + 0.03f * Marchas.Seno(t / 1.6f); p.Cuello += 38f; p.Cabeza += -16f; p.CabezaAlabeo += 12f; p.Boca += 14f + 12f * Marchas.Seno(t / 1.6f); p.Orejas += 25f; break;
                case "pararse_de_manos":   // erguido sobre las traseras, manoteando
                {
                    float a = Marchas.Seno(t * 1.5f);
                    p.Cabeceo += -52f; p.Dy += 0.3f; p.Dz += -0.2f; p.Cuello += 30f; p.Cabeza += 22f;
                    p.AlzarPie(0, 0f, 1.0f + 0.12f * a, -0.2f); p.AlzarPie(1, 0f, 1.0f - 0.12f * a, -0.2f); break;
                }
                case "aullar":   // hocico al cielo, cuerpo sentado
                {
                    float k = Mathf.Clamp01(1.2f * (0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f)) + 0.2f);
                    p.Cabeceo += -13f * k; p.Cuello += -45f * k; p.Cabeza += -38f * k; p.Boca += 26f * k; p.Cola += -30f; p.Orejas += 30f * k; break;
                }
            }
        }
    }
}
