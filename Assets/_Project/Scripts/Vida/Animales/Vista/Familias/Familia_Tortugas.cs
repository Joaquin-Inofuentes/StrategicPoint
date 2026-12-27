using UnityEngine;

namespace SP.Vida.Fauna
{
    // Tortugas: el caparazon base (adorno) mas la pieza que distingue a cada especie (aletas, quillas, lengua, trompa, visera).
    [FamiliaVida("tortugas", FamiliasAnimales.Reptiles)]
    public sealed class FamiliaTortugas : FamiliaAnimal
    {
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var tronco = c.Hueso("tronco"); var cabeza = c.Hueso("cabeza"); var pecho = c.Hueso("pecho");
            float H = f.Alto, L = f.P(2) * H, W = f.P(6) * H, cab = f.P(4) * H, d = cab * 0.62f;
            float ry = W * 0.55f * f.Buscar("cuerpo").NSeguro(0, 1f);
            float alto = f.Buscar("caparazon").NSeguro(0, 1f) * ry * 1.25f, medio = f.Buscar("caparazon").NSeguro(1, 1f) * L * 0.72f;
            float cima = ry * 0.35f + alto;
            switch (f.Id)
            {
                case "tortugas-01":   // cupula de montura: visera delantera levantada
                    c.Lamina(tronco, 2, W * 0.06f, new Vector3(-W * 0.42f, ry * 0.6f, medio * 0.75f), new Vector3(-W * 0.22f, cima * 0.95f, medio * 0.95f),
                        new Vector3(W * 0.22f, cima * 0.95f, medio * 0.95f), new Vector3(W * 0.42f, ry * 0.6f, medio * 0.75f));
                    c.Elip(tronco, 2, new Vector3(W * 0.42f, alto * 0.5f, medio * 0.55f), new Vector3(0f, ry * 0.35f + alto * 0.62f, -medio * 0.12f));
                    break;
                case "tortugas-02":   // aletas: las delanteras largas, las traseras cortas
                    for (int i = 0; i < 4; i++)
                    {
                        bool del = i < 2; float s = i % 2 == 0 ? -1f : 1f, a = del ? W * 0.95f : W * 0.45f;
                        var h = c.Hueso((del ? "aleta" : "remo") + (s < 0 ? "I" : "D"), tronco,
                            new Vector3(s * W * 0.5f, 0f, del ? L * 0.35f : -L * 0.38f), new Vector3(0f, del ? 0f : s * 35f, -s * 8f));
                        c.Lamina(h, 0, H * 0.06f, new Vector3(0f, 0f, a * 0.22f), new Vector3(s * a * 0.6f, 0f, a * 0.18f),
                            new Vector3(s * a * 1.15f, 0f, -a * 0.55f), new Vector3(s * a * 0.55f, 0f, -a * 0.3f), new Vector3(0f, 0f, -a * 0.2f));
                    }
                    break;
                case "tortugas-03":   // tres quillas de conos, cabeza triangular chata, flecos y esnorquel
                    for (int i = 0; i < 9; i++)
                    {
                        int fila = i % 3 - 1; float z = medio * (0.55f - 0.5f * (i / 3));
                        var p = new Vector3(fila * W * 0.34f, fila == 0 ? cima * 0.85f : cima * 0.65f, z);
                        c.Tubo(tronco, 2, p, p + new Vector3(fila * W * 0.04f, ry * 0.8f, -L * 0.05f), W * 0.11f, 0f);
                    }
                    c.Lamina(cabeza, 0, d * 0.22f, new Vector3(-d * 1.05f, -d * 0.1f, -d * 0.05f), new Vector3(0f, -d * 0.1f, d * 1.0f),
                        new Vector3(d * 1.05f, -d * 0.1f, -d * 0.05f), new Vector3(0f, -d * 0.1f, -d * 0.35f));
                    c.Tubo(cabeza, 0, new Vector3(0f, -d * 0.08f, d * 0.7f), new Vector3(0f, -d * 0.05f, d * 1.75f), d * 0.11f, d * 0.07f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var cuello = c.Hueso("cuello2");
                        for (int i = 0; i < 3; i++)
                        {
                            float z = f.P(3) * H * 0.16f * i;
                            c.Lamina(cuello, 1, H * 0.03f, new Vector3(s * d * 0.25f, 0f, z), new Vector3(s * d * 0.85f, -d * 0.15f, z + d * 0.1f), new Vector3(s * d * 0.25f, 0f, z + d * 0.3f));
                        }
                    }
                    break;
                case "tortugas-04":   // lomo de sierra, pico ganchudo, cresta en la cola y lengua de lombriz
                    for (int i = 0; i < 12; i++)
                    {
                        int fila = i % 3 - 1; float z = medio * (0.7f - 0.45f * (i / 3));
                        var p = new Vector3(fila * W * 0.38f, fila == 0 ? cima * 0.82f : cima * 0.6f, z);
                        c.Tubo(tronco, 2, p, p + new Vector3(fila * W * 0.1f, ry * 0.75f, -L * 0.1f), W * 0.12f, 0f);
                    }
                    c.Elip(cabeza, 0, new Vector3(d * 0.68f, d * 0.42f, d * 0.6f), new Vector3(0f, d * 0.02f, d * 0.15f));
                    c.Tubo(cabeza, 2, new Vector3(0f, d * 0.02f, d * 0.75f), new Vector3(0f, -d * 0.55f, d * 1.05f), d * 0.17f, 0f);
                    for (int i = 1; i <= 4; i++)
                    {
                        var h = c.Hueso("cola" + i); float len = f.P(5) * H / 4f, t = H * 0.2f * (1f - i * 0.14f);
                        c.Lamina(h, 2, H * 0.03f, new Vector3(0f, 0f, 0f), new Vector3(0f, t, -len * 0.6f), new Vector3(0f, 0f, -len));
                    }
                    var lengua = c.Hueso("lengua", c.Hueso("mandibula"), new Vector3(0f, d * 0.04f, d * 0.35f));
                    c.Tubo(lengua, 1, Vector3.zero, new Vector3(0f, d * 0.22f, d * 0.12f), d * 0.07f, d * 0.05f);
                    break;
                case "tortugas-05":   // faldon blando que ondea y trompa larga
                    var faldon = c.Hueso("faldon", tronco, new Vector3(0f, ry * 0.15f, -medio * 0.55f));
                    c.Elip(faldon, 2, new Vector3(W * 0.6f, H * 0.05f, medio * 0.6f), Vector3.zero);
                    var trompa = c.Hueso("trompita", cabeza, new Vector3(0f, -d * 0.1f, d * 0.8f));
                    c.Tubo(trompa, 0, Vector3.zero, new Vector3(0f, d * 0.1f, d * 1.1f), d * 0.14f, d * 0.08f);
                    break;
                case "tortugas-06":   // bisagra delantera del plastron y quilla de la cupula
                    var tapa = c.Hueso("bisagra", tronco, new Vector3(0f, -ry * 0.55f, medio * 0.55f));
                    c.Lamina(tapa, 1, H * 0.04f, new Vector3(-W * 0.4f, 0f, 0f), new Vector3(-W * 0.25f, 0f, medio * 0.45f), new Vector3(W * 0.25f, 0f, medio * 0.45f), new Vector3(W * 0.4f, 0f, 0f));
                    c.Lamina(tronco, 1, W * 0.07f, new Vector3(0f, cima * 0.8f, medio * 0.55f), new Vector3(0f, cima * 1.08f, 0f), new Vector3(0f, cima * 0.8f, -medio * 0.55f));
                    break;
            }
        }

        // 0..1..0 suave de periodo 'seg'.
        static float Vaiven(float t, float seg) => 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / seg);

        static void Aletas(Postura p, float sube, float barre)
        {
            p.Girar("aletaI", 0f, -barre, -sube); p.Girar("aletaD", 0f, barre, sube);
            p.Girar("remoI", 0f, -barre * 0.4f, sube * 0.4f); p.Girar("remoD", 0f, barre * 0.4f, -sube * 0.4f);
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (f.Id == "tortugas-02" && (clip == Clips.Caminar || clip == Clips.Correr))
                Aletas(p, 14f * Marchas.Seno(metros / (f.Alto * 2.5f)), 18f * Marchas.Seno(metros / (f.Alto * 2.5f) + 0.25f));
        }

        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            switch (clip)
            {
                case "estirar_cuello_a_pinzones":   // se empina y estira el cuello al cielo para que la limpien
                {
                    float k = Vaiven(t, 3.2f);
                    p.Cuello += -48f * k; p.Cabeza += -26f * k; p.Dy += 0.12f * k; p.Cabeceo += -7f * k;
                    p.CabezaAlabeo += 16f * k * Marchas.Seno(t * 0.625f); p.Cola += -15f * k; break;
                }
                case "aletear_bajo_el_agua":   // flota y rema con las dos aletas a la vez
                {
                    float a = Marchas.Seno(t * 0.625f), b = Marchas.Seno(t * 0.625f + 0.25f);
                    Aletas(p, 24f * a, 24f * b);
                    p.Dy += 0.8f + 0.12f * b; p.Cabeceo += 8f * b; p.Cabeza += -10f * a;
                    for (int i = 0; i < 4; i++) p.AlzarPie(i, 0f, 0.8f + 0.08f * a, -0.15f);
                    break;
                }
                case "succionar_presa":   // inmovil, y de golpe abre el buche y lanza el cuello
                {
                    float k = Vaiven(t, 1.6f); k = k * k * k;
                    p.Boca += 42f * k; p.Cabeza += -18f * k; p.Cuello += 12f * k; p.CuelloGiro += 34f * Marchas.Seno(t * 0.3125f);
                    p.CabezaGiro += -22f * Marchas.Seno(t * 0.3125f); p.Dz += 0.18f * k; break;
                }
                case "senuelo_de_lengua":   // boca abierta, quieta; solo se retuerce la lombriz
                    p.Boca += 44f; p.Cabeza += -14f; p.Cuello += -6f;
                    p.Girar("lengua", 28f * Marchas.Seno(t * 1.875f), 0f, 34f * Marchas.Seno(t * 1.25f));
                    p.ColaGiro += 16f * Marchas.Seno(t * 0.625f); p.CabezaGiro += 7f * Marchas.Seno(t * 0.3125f); break;
                case "zarandear_para_enterrarse":   // vaiven de lado a lado, remando arena sobre el lomo, con la trompa afuera
                {
                    float a = Marchas.Seno(t * 1.25f), b = Marchas.Seno(t * 1.25f + 0.25f);
                    p.Alabeo += 8f * a; p.Giro += 14f * b; p.CabezaGiro += -20f * b; p.Cuello += -22f; p.Cabeza += -14f;
                    p.Girar("trompita", -18f * Marchas.Seno(t * 0.625f));
                    p.Girar("faldon", 10f * Marchas.Seno(t * 1.875f), 0f, -9f * a);
                    for (int i = 0; i < 4; i++) p.Pie[i] += new Vector3(0f, 0f, (i == 0 || i == 3 ? 0.18f : -0.18f) * a);
                    break;
                }
                case "cerrar_caparazon":   // mete cabeza, patas y cola y levanta la bisagra
                {
                    float k = Vaiven(t, 3.2f); k = k * k * (3f - 2f * k);
                    float atras = (f.P(3) + f.P(4) * 0.35f) * f.Alto * k;
                    p.Cuello += 30f * k; p.Cabeza += -30f * k; p.Cola += -40f * k; p.Dy += -0.22f * k;
                    p.Girar("bisagra", -48f * k);
                    p.Desplazar("cuello2", 0f, 0f, -atras / Mathf.Max(0.001f, (f.P(0) + f.P(1)) * 0.5f * f.Alto) * 0.55f);
                    p.Desplazar("cabeza", 0f, 0f, -atras / Mathf.Max(0.001f, (f.P(0) + f.P(1)) * 0.5f * f.Alto) * 0.4f);
                    for (int i = 0; i < 4; i++) { p.Pie[i] += new Vector3((i % 2 == 0 ? 0.2f : -0.2f) * k, 0f, (i < 2 ? -0.22f : 0.22f) * k); }
                    break;
                }
            }
        }
    }
}
