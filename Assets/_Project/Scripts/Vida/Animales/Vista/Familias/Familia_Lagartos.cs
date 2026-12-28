using UnityEngine;

namespace SP.Vida.Fauna
{
    // Lagartos: piezas propias (lengua, gorguera, casco, ojos, crestas) y el gesto de cada especie.
    [FamiliaVida("lagartos", FamiliasAnimales.Reptiles)]
    public sealed class FamiliaLagartos : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza"); var tronco = c.Hueso("tronco"); var cuello1 = c.Hueso("cuello1");
            float H = f.Alto, d = f.P(4) * H * 0.62f, l = f.P(2) * H, w = f.P(6) * H;
            float ry = w * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            switch (f.Id)
            {
                case "lagartos-01":   // papada colgante y escudo redondo de la mejilla
                {
                    var p = c.Hueso("papada", cabeza, new Vector3(0f, -d * 0.35f, d * 0.2f));
                    c.Lamina(p, 1, d * 0.06f, new Vector3(0f, 0f, d * 0.6f), new Vector3(0f, -d * 1.2f, d * 0.2f), new Vector3(0f, -d * 1.1f, -d * 0.3f), new Vector3(0f, 0f, -d * 0.6f));
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 1, new Vector3(d * 0.06f, d * 0.17f, d * 0.17f), new Vector3(s * d * 0.45f, -d * 0.2f, 0f));
                    break;
                }
                case "lagartos-02":   // lengua amarilla bifida
                    Lengua(c, cabeza, 2, d, d * 1.1f, d * 0.07f, true);
                    break;
                case "lagartos-03":   // casco, torretas de los ojos y quilla del lomo
                {
                    c.Lamina(cabeza, 0, d * 0.14f, new Vector3(0f, d * 0.2f, d * 0.55f), new Vector3(0f, d * 1.25f, -d * 0.3f), new Vector3(0f, d * 0.9f, -d * 0.55f), new Vector3(0f, d * 0.1f, -d * 0.4f));
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        var o = c.Hueso(i == 0 ? "ojoI" : "ojoD", cabeza, new Vector3(s * d * 0.42f, d * 0.1f, d * 0.22f));
                        c.Elip(o, 1, Vector3.one * d * 0.26f, new Vector3(s * d * 0.08f, 0f, 0f));
                        c.Elip(o, 2, Vector3.one * d * 0.09f, new Vector3(s * d * 0.34f, 0f, d * 0.04f));
                    }
                    c.Lamina(tronco, 1, w * 0.08f, new Vector3(0f, ry * 0.7f, l * 0.55f), new Vector3(0f, ry * 1.55f, l * 0.1f), new Vector3(0f, ry * 1.4f, -l * 0.25f), new Vector3(0f, ry * 0.6f, -l * 0.55f));
                    break;
                }
                case "lagartos-04":   // ojos saltones, manchas y lengua
                    for (int s = -1; s <= 1; s += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.17f, new Vector3(s * d * 0.34f, d * 0.24f, d * 0.4f));
                    for (int i = 0; i < 6; i++) c.Caja(tronco, 2, new Vector3(w * 0.16f, w * 0.1f, w * 0.2f), new Vector3((i % 2 == 0 ? 1 : -1) * w * 0.2f, ry * 0.95f, l * (0.35f - i * 0.14f)));
                    for (int i = 2; i <= 3; i++) c.Caja(c.Hueso("cola" + i), 2, new Vector3(H * 0.3f, H * 0.3f, H * 0.07f), new Vector3(0f, 0f, -f.P(5) * H * 0.12f));
                    Lengua(c, cabeza, 1, d, d * 0.45f, d * 0.1f, false);
                    break;
                case "lagartos-05":   // gorguera: dos medias lunas con bisagra detras de la mandibula
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f, r = d * 2.1f;
                        var g = c.Hueso(i == 0 ? "gorgueraI" : "gorgueraD", cabeza, new Vector3(0f, -d * 0.1f, -d * 0.15f), new Vector3(0f, s * 22f, 0f));
                        c.Lamina(g, 1, d * 0.05f, new Vector3(0f, r * 0.75f, 0f), new Vector3(s * r * 0.65f, r * 0.65f, 0f), new Vector3(s * r, 0f, 0f), new Vector3(s * r * 0.65f, -r * 0.6f, 0f), new Vector3(0f, -r * 0.7f, 0f));
                        c.Tubo(g, 2, Vector3.zero, new Vector3(s * r * 0.62f, r * 0.55f, 0f), d * 0.06f, d * 0.02f);
                        c.Tubo(g, 2, Vector3.zero, new Vector3(s * r * 0.85f, -r * 0.1f, 0f), d * 0.06f, d * 0.02f);
                    }
                    break;
                case "lagartos-06":   // joroba falsa en la nuca y cuernos sobre los ojos
                    c.Caja(cuello1, 1, new Vector3(d * 0.8f, d * 0.9f, d * 0.7f), new Vector3(0f, d * 0.75f, 0f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(cabeza, 2, new Vector3(s * d * 0.25f, d * 0.3f, d * 0.2f), new Vector3(s * d * 0.6f, d * 1.15f, 0f), d * 0.14f, 0f);
                        c.Tubo(cuello1, 2, new Vector3(s * d * 0.3f, d * 1f, 0f), new Vector3(s * d * 0.7f, d * 1.55f, -d * 0.1f), d * 0.13f, 0f);
                    }
                    break;
                case "lagartos-07":   // cresta de la cabeza, vela del lomo y vela de la cola
                {
                    var k = c.Hueso("cresta", cabeza, new Vector3(0f, d * 0.35f, -d * 0.1f));
                    c.Lamina(k, 0, d * 0.09f, new Vector3(0f, 0f, d * 0.5f), new Vector3(0f, d * 1.05f, -d * 0.35f), new Vector3(0f, d * 0.75f, -d * 0.8f), new Vector3(0f, -d * 0.1f, -d * 0.3f));
                    c.Lamina(tronco, 1, w * 0.07f, new Vector3(0f, ry * 0.7f, l * 0.45f), new Vector3(0f, ry + H * 0.42f, l * 0.15f), new Vector3(0f, ry + H * 0.38f, -l * 0.25f), new Vector3(0f, ry * 0.7f, -l * 0.5f));
                    float seg = f.P(5) * H / 4f;
                    for (int i = 1; i <= 2; i++)
                        c.Lamina(c.Hueso("cola" + i), 1, w * 0.05f, new Vector3(0f, 0f, 0f), new Vector3(0f, H * (0.34f - 0.1f * i), -seg * 0.35f), new Vector3(0f, H * (0.3f - 0.1f * i), -seg * 0.8f), new Vector3(0f, 0f, -seg));
                    break;
                }
                case "lagartos-08":   // lengua azul ancha y bandas del lomo
                    Lengua(c, cabeza, 2, d, d * 0.6f, d * 0.22f, true);
                    for (int i = 0; i < 4; i++) c.Elip(tronco, 1, new Vector3(w * 0.5f, ry * 0.99f, l * 0.045f), new Vector3(0f, ry * 0.08f, l * (0.27f - i * 0.18f)));
                    break;
            }
        }

        // Lengua asomada: hueso "lengua" delante de la boca; bifida = dos puntas.
        static void Lengua(CuerpoAnimal c, Transform cabeza, int color, float d, float largo, float ancho, bool puntas)
        {
            var h = c.Hueso("lengua", cabeza, new Vector3(0f, -d * 0.2f, d * 0.85f));
            var fin = new Vector3(0f, -d * 0.08f, largo);
            c.Tubo(h, color, Vector3.zero, fin, ancho, ancho * 0.8f);
            if (puntas)
                for (int s = -1; s <= 1; s += 2) c.Tubo(h, color, fin, fin + new Vector3(s * ancho * 1.4f, -d * 0.04f, largo * 0.35f), ancho * 0.7f, 0f);
            c.Punta(h, fin);
        }

        // El eslizon tiene el lomo muy largo y las patas minimas: serpentea menos para que no salten.
        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (f.Id == "lagartos-08" && (clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr)) p.Giro *= 0.4f;
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            float d = f.P(4) * f.Alto * 0.62f, U = (f.P(0) + f.P(1)) * 0.5f * f.Alto;
            switch (clip)
            {
                case "cabecear_con_papada":   // cabezazos rapidos con flexiones de brazos y la papada abriendose
                {
                    float a = Marchas.Seno(t * 1.25f);
                    p.Cabeza += 26f * a; p.Cuello += -24f + 10f * a; p.Cabeceo += -9f - 5f * a; p.Dy += 0.07f + 0.07f * a;
                    p.Girar("papada", -30f * Marchas.Seno(t * 1.25f + 0.25f)); p.Cola += 8f * a; break;
                }
                case "probar_aire_lengua_bifida":   // lengua que entra y sale mientras barre con la cabeza
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 1.875f);
                    p.CabezaGiro += 26f * a; p.CuelloGiro += 24f * Marchas.Seno(t * 0.625f + 0.15f); p.Cuello += 14f;
                    p.Girar("lengua", 16f * b);
                    p.Desplazar("lengua", 0f, 0f, -d * 0.6f * (0.5f - 0.5f * Marchas.Seno(t * 1.25f)) / U);
                    p.ColaGiro += 16f * Marchas.Seno(t * 0.625f + 0.5f); p.Giro += 5f * a; break;
                }
                case "girar_ojos_sueltos":   // cada ojo por su lado y el cuerpo que se mece como una hoja
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.9375f);
                    p.Girar("ojoI", 0f, 45f * a, 20f * b); p.Girar("ojoD", 35f * b, 40f * Marchas.Seno(t * 0.625f + 0.3f));
                    p.Dz += 0.12f * Marchas.Seno(t * 1.25f); p.Alabeo += 5f * Marchas.Seno(t * 1.25f + 0.25f); p.Cola += 16f * a;
                    p.AlzarPie(0, 0f, 0.3f * Mathf.Max(0f, a), 0.18f * Mathf.Max(0f, a)); break;
                }
                case "lamerse_el_ojo":   // ladea la cabeza, sube la lengua hasta el ojo y menea la cola
                {
                    float k = 0.5f - 0.5f * Marchas.Seno(t * 0.625f + 0.25f), a = Marchas.Seno(t * 1.25f);
                    p.CabezaAlabeo += 28f * k; p.Cabeza += -14f * k; p.Boca += 24f * k;
                    p.Girar("lengua", -75f * k, 22f * k + 18f * k * a);
                    p.ColaOnda += 22f; p.ColaFase = t * 0.9375f; p.Cola += 14f * k; p.Dy += 0.08f * k; break;
                }
                case "desplegar_gorguera":   // abre el collar, la boca y se empina
                {
                    float k = 0.5f - 0.5f * Marchas.Seno(t * 0.625f + 0.25f), a = Marchas.Seno(t * 1.875f);
                    p.Girar("gorgueraI", 0f, -44f * k); p.Girar("gorgueraD", 0f, 44f * k);
                    p.Boca += 40f * k; p.Cabeceo += -20f * k; p.Dy += 0.14f * k; p.Cuello += -12f * k; p.Cola += 30f * k;
                    p.CabezaAlabeo += 7f * a * k;
                    p.AlzarPie(0, 0f, 0.35f * k, 0.15f * k); break;
                }
                case "beber_por_la_piel":   // pisotea la arena humeda y se balancea
                {
                    float a = Marchas.Seno(t * 1.875f), m = Marchas.Seno(t * 0.9375f);
                    p.Dz += 0.1f * m; p.Dy += -0.05f + 0.03f * a; p.Alabeo += 7f * m; p.Cuello += 26f; p.Cabeza += 8f * a; p.Cola += 20f * a;
                    p.AlzarPie(0, 0f, 0.24f * Mathf.Max(0f, m), 0f); p.AlzarPie(3, 0f, 0.24f * Mathf.Max(0f, m), 0f);
                    p.AlzarPie(1, 0f, 0.24f * Mathf.Max(0f, -m), 0f); p.AlzarPie(2, 0f, 0.24f * Mathf.Max(0f, -m), 0f); break;
                }
                case "correr_sobre_el_agua":   // erguido sobre las patas traseras, chapoteando rapido
                {
                    float a = Marchas.Seno(t * 1.875f), b = Marchas.Seno(t * 1.875f + 0.25f);
                    p.Cabeceo += -30f; p.Dy += 0.28f; p.Cuello += 16f; p.Cabeza += 10f; p.Cola += -16f; p.ColaOnda += 14f; p.ColaFase = t * 1.875f;
                    p.Alabeo += 7f * a; 
                    p.AlzarPie(0, 0f, 0.45f + 0.1f * a, 0.1f * b); p.AlzarPie(1, 0f, 0.45f - 0.1f * a, -0.1f * b);
                    p.AlzarPie(2, 0f, 0.3f * Mathf.Max(0f, a), 0.3f * b); p.AlzarPie(3, 0f, 0.3f * Mathf.Max(0f, -a), -0.3f * b); break;
                }
                case "amenazar_lengua_azul":   // boca abierta, lengua afuera y cuerpo arqueado hacia un costado
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 3.2f), a = Marchas.Seno(t * 0.9375f);
                    p.Boca += 12f + 30f * k; p.Cuello += -16f - 8f * k; p.Cabeza += -12f * k; p.Giro += 6f * a; p.Onda = 1f;
                    p.CabezaGiro += -18f * a; p.ColaGiro += 30f * a;
                    p.Girar("lengua", 18f + 16f * k * Marchas.Seno(t * 1.875f));
                    p.Desplazar("lengua", 0f, 0f, d * 0.35f * k / U); break;
                }
            }
        }
    }
}
