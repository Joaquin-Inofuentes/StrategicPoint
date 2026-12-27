using System.Runtime.CompilerServices;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Agarre y control: carnes amoratadas. Cada tipo lleva en grande con que sujeta.
    public static class VistaAgarre
    {
        static readonly Color Piel = new Color(0.55f, 0.42f, 0.52f), Ropa = new Color(0.2f, 0.16f, 0.24f), Carne = new Color(0.9f, 0.2f, 0.4f);
        static readonly Color Resina = new Color(0.72f, 0.46f, 0.14f), Ambar = new Color(1f, 0.74f, 0.2f), Trance = new Color(0.78f, 0.22f, 0.95f);

        // Lo que la pose necesita saber de la partida (abrazo, brazos sueltos, canal). En cero = cuerpo normal.
        public sealed class PoseViva { public float Valor; }
        static readonly ConditionalWeakTable<CuerpoPlaga, PoseViva> vivas = new ConditionalWeakTable<CuerpoPlaga, PoseViva>();
        public static PoseViva Viva(CuerpoPlaga c) => vivas.GetValue(c, _ => new PoseViva());

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 32: return Constrictor(f, padre);
                case 33: return Resinero(f, padre);
                case 34: return Desmembrado(f, padre);
                case 35: return Hipnotico(f, padre);
                default: return Ahorcador(f, padre);
            }
        }

        // Gira de modo que el +Y de una malla apunte hacia 'dir'.
        static Vector3 Hacia(Vector3 dir) => Quaternion.FromToRotation(Vector3.up, dir.normalized).eulerAngles;

        // Tramo conico entre dos puntos del mismo hueso.
        static void Tramo(CuerpoPlaga c, Transform hueso, Vector3 a, Vector3 b, float ra, float rb, Material mat)
        {
            var d = b - a;
            c.Pieza(hueso, CuerpoPlaga.Cono(ra, rb, d.magnitude, 6), mat, (a + b) * 0.5f, Hacia(d));
        }

        // Lengua: cuello larguisimo y la lengua enroscada que cuelga hasta la cintura.
        static CuerpoPlaga Ahorcador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.75f);
            c.Estilo = EstiloDeGolpe.Escupir; c.BrazosAlFrente = false;
            var lengua = new Transform[6];
            Transform ant = c.Cabeza;
            for (int i = 0; i < lengua.Length; i++)
            {
                lengua[i] = c.Hueso(ant, "Lengua" + i, i == 0 ? new Vector3(0f, c.RadioCabeza * 0.2f, c.RadioCabeza * 0.9f) : new Vector3(0f, -c.Alto * 0.075f, 0f));
                c.Senal(lengua[i], CuerpoPlaga.Cono(0.05f - i * 0.004f, 0.055f - i * 0.004f, c.Alto * 0.08f), Carne, new Vector3(0f, -c.Alto * 0.037f, 0f));
                ant = lengua[i];
            }
            c.Extras.Add((b, clip, t, m) => { for (int i = 0; i < lengua.Length; i++) CuerpoPlaga.Girar(lengua[i], clip == Vida.Clips.Atacar ? (i == 0 ? -80f * Mathf.Clamp01(t / b.Aviso) : 0f) : Mathf.Sin(t * 2.5f - i * 0.8f) * 14f, 0f, Mathf.Sin(t * 1.9f - i) * 9f); });
            c.ClipPropioFn = (b, t) => { CuerpoPlaga.Girar(b.Cuello, 20f * Mathf.Sin(t * 1.4f), 0f, 28f * Mathf.Sin(t * 1.1f)); for (int i = 0; i < lengua.Length; i++) CuerpoPlaga.Girar(lengua[i], -28f - 25f * Mathf.Sin(t * 5f - i)); };
            return c;
        }

        // Constrictor: serpiente erguida como un hombre, con el costillar abierto en garfios que se cierran sobre la presa.
        // Donde queda la presa abrazada, medido desde los apoyos hacia adelante.
        public static float LargoDelAbrazo(FichaZombi f) => f.Proporciones[0] * f.Alto * 0.4f;

        static CuerpoPlaga Constrictor(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Piel, Ropa);
            c.Estilo = EstiloDeGolpe.Embestir;
            float g = c.Grosor, r = c.RadioCabeza;
            const int N = CuerpoPlagaCadena.Eslabones;
            var costillas = new Transform[10];
            for (int i = 0; i < 5; i++)
            {
                float k = 1f - 0.09f * Mathf.Abs(i - 1);
                for (int l = 0; l < 2; l++)
                {
                    float lado = l == 0 ? -1f : 1f;
                    var h = costillas[i * 2 + l] = c.Hueso(c.Cuerpo[i + 1], "Costilla" + (i * 2 + l), new Vector3(lado * g * 0.35f, 0f, -c.Paso_ * 0.5f));
                    Vector3 codo = new Vector3(lado * g * 1.45f * k, g * 0.45f * k, g * 0.1f), punta = new Vector3(lado * g * 1.6f * k, g * 0.35f * k, g * 1.45f * k);
                    Tramo(c, h, Vector3.zero, codo, g * 0.17f, g * 0.13f, c.Hueso_);
                    Tramo(c, h, codo, punta, g * 0.13f, g * 0.02f, c.Hueso_);
                    c.Senal(h, CuerpoPlaga.Esfera(g * 0.13f), Carne, codo);
                }
            }
            // Capucha ancha detras de la cabeza, quijada con colmillos y gaznate encendido.
            for (int l = -1; l <= 1; l += 2)
            {
                c.Pieza(c.Cuello, CuerpoPlaga.Esfera(r * 1.25f), c.Ropa, new Vector3(l * r * 1.15f, r * 0.2f, -r * 0.5f), new Vector3(0f, l * 25f, -l * 20f), new Vector3(1f, 1.25f, 0.28f));
                c.Senal(c.Cuello, CuerpoPlaga.Esfera(r * 0.3f), Carne, new Vector3(l * r * 1.45f, r * 0.45f, -r * 0.2f));
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.17f, 0.004f, r * 1.2f, 5), c.Hueso_, new Vector3(l * r * 0.5f, -r * 0.55f, r * 0.85f), new Vector3(170f, 0f, l * 8f));
                c.Pieza(c.Mandibula, CuerpoPlaga.Cono(r * 0.14f, 0.004f, r * 0.8f, 5), c.Hueso_, new Vector3(l * r * 0.55f, r * 0.1f, r * 1.1f), new Vector3(-10f, 0f, -l * 10f));
            }
            c.Senal(c.Mandibula, CuerpoPlaga.Esfera(r * 0.55f), Carne, new Vector3(0f, -r * 0.35f, r * 0.2f));
            // Latigo de la cola: tres garfios.
            for (int i = -1; i <= 1; i++)
                c.Pieza(c.Cuerpo[N - 1], CuerpoPlaga.Cono(g * 0.18f, 0.004f, g * 1.6f, 5), c.Hueso_, new Vector3(i * g * 0.3f, g * 0.55f, -c.Paso_), new Vector3(-55f, 0f, -i * 30f));

            var pose = Viva(c);
            float paso = c.Paso_, piso = c.Grosor * 0.5f, centro = LargoDelAbrazo(f);
            var sube = new float[N];
            var giro = new float[N];
            float[] erguido = { 52f, 74f, 64f, 26f, 0f, 0f, 0f, 0f, 0f };
            c.Extras.Add((b, clip, t, m) =>
            {
                for (int i = 0; i < N; i++)
                {
                    var adelante = Quaternion.Inverse(b.Raiz.rotation) * (c.Cuerpo[i].rotation * Vector3.forward);
                    giro[i] = Mathf.Atan2(adelante.x, adelante.z) * Mathf.Rad2Deg;
                    sube[i] = erguido[i];
                }
                float cabeza = 0f, mira = 0f, boca = 0f, cierra = 0f;
                if (clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr)
                {
                    float baja = clip == Vida.Clips.Correr ? 0.55f : 0.85f;
                    for (int i = 0; i < 4; i++) sube[i] *= baja;
                }
                else if (clip == Vida.Clips.Atacar)
                {
                    float carga = CuerpoPlaga.Suave(Mathf.Clamp01(t / b.Aviso)), golpe = CuerpoPlaga.Suave(Mathf.Clamp01((t - b.Aviso) / 0.3f));
                    sube[0] = erguido[0] + 14f * carga - 58f * golpe; sube[1] = erguido[1] + 10f * carga - 52f * golpe; sube[2] = erguido[2] + 8f * carga - 30f * golpe;
                    cierra = -0.8f * carga * (1f - golpe) + golpe * (1f - Mathf.Clamp01((t - b.Aviso - 0.3f) / 0.4f));
                    boca = 45f * carga; cabeza = -20f * carga * (1f - golpe);
                }
                else if (clip == f.ClipPropio)
                {
                    // Toma las medidas: se estira entero hacia arriba dibujando un circulo, da dos cabeceos y se cierra sobre el aire.
                    float fase = Mathf.Repeat(t / 2.4f, 1f);
                    float alto = fase < 0.7f ? CuerpoPlaga.Suave(fase / 0.7f) : 1f - CuerpoPlaga.Suave((fase - 0.7f) / 0.3f);
                    float a = t * 7.3f, cabecea = Mathf.Abs(Mathf.Sin(t * 5.9f));
                    sube[0] = 15f + 70f * alto - 45f * cabecea * alto; sube[1] = 30f + 55f * alto - 25f * cabecea * alto; sube[2] = 30f + 45f * alto; sube[3] = 8f + 30f * alto;
                    for (int i = 0; i < 4; i++) giro[i] += 60f * Mathf.Sin(a - i * 0.9f) * (1f - i * 0.2f);
                    mira = -45f * Mathf.Cos(a); cabeza = 25f * cabecea * alto; boca = 35f * (1f - alto); cierra = fase > 0.7f ? Mathf.Sin((fase - 0.7f) / 0.3f * Mathf.PI) : -0.4f * alto;
                }
                else if (clip == Vida.Clips.Morir)
                {
                    float k = 1f - CuerpoPlaga.Suave(Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte));
                    for (int i = 0; i < N; i++) sube[i] *= k;
                    cierra = 0.6f * (1f - k);
                }

                float abrazo = clip == Vida.Clips.Morir ? 0f : CuerpoPlaga.Suave(Mathf.Clamp01(pose.Valor));
                var lugar = c.Cadera.localPosition;
                if (abrazo > 0f)
                {
                    // Helice alrededor de la presa: la cola en el piso, la cabeza a la altura de la cara.
                    float aprieta = Mathf.Abs(Mathf.Sin(t * 4f));
                    float radio = 0.66f - 0.09f * aprieta, alza = 18f;
                    float delta = 2f * Mathf.Asin(Mathf.Clamp(paso * Mathf.Cos(alza * Mathf.Deg2Rad) / (2f * radio), -1f, 1f)) * Mathf.Rad2Deg;
                    for (int i = 0; i < N; i++)
                    {
                        float phi = 90f - delta * i;
                        float meta = phi + delta * 0.5f - 90f;
                        sube[i] = Mathf.Lerp(sube[i], i < N - 1 ? alza : 0f, abrazo);
                        giro[i] += Mathf.DeltaAngle(giro[i], meta) * abrazo;
                    }
                    lugar.x = Mathf.Lerp(lugar.x, radio, abrazo); lugar.z = Mathf.Lerp(lugar.z, centro, abrazo);
                    cierra = Mathf.Lerp(cierra, 0.55f + 0.45f * aprieta, abrazo); mira = Mathf.Lerp(mira, 75f, abrazo); cabeza = 20f * aprieta * abrazo; boca = Mathf.Lerp(boca, 30f, abrazo);
                }
                float y = piso;
                for (int i = 0; i < N - 1; i++) y += paso * Mathf.Sin(sube[i] * Mathf.Deg2Rad);
                lugar.y = y - (clip == Vida.Clips.Morir ? piso * 0.3f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 0f);
                c.Cadera.localPosition = lugar;
                for (int i = 0; i < N; i++) c.Cuerpo[i].rotation = b.Raiz.rotation * Quaternion.Euler(-sube[i], giro[i], 0f);
                CuerpoPlaga.Girar(c.Cabeza, sube[0] * 0.85f + cabeza, mira);
                CuerpoPlaga.Girar(c.Mandibula, boca);
                for (int i = 0; i < costillas.Length; i++)
                {
                    float lado = i % 2 == 0 ? -1f : 1f, respira = clip == Vida.Clips.Morir ? 0f : 6f * Mathf.Sin(t * 2.4f - i / 2);
                    CuerpoPlaga.Girar(costillas[i], 0f, -lado * (38f * cierra + respira));
                }
            });
            return c;
        }

        // Resinero: punos de ambar que casi arrastra, cortinas de resina bajo los brazos y un tocon sangrante clavado en el lomo.
        static CuerpoPlaga Resinero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.25f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false;
            var resina = c.Color_("hongo", Resina, 0.2f);
            float g = c.Grosor, alto = c.Alto, r = c.RadioCabeza;
            var punos = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                var brazo = c.Brazos[i];
                float tam = g * (i == 1 ? 1.75f : 1.35f);
                punos[i] = c.Hueso(brazo.Pie, i == 0 ? "PunoI" : "PunoD", new Vector3(0f, -tam * 0.45f, 0f));
                c.Pieza(punos[i], CuerpoPlaga.Esfera(tam), resina, Vector3.zero, null, new Vector3(1f, 0.85f, 1.1f));
                for (int k = 0; k < 6; k++)
                {
                    var q = Quaternion.Euler(0f, k * 60f, 0f);
                    c.Senal(punos[i], CuerpoPlaga.Esfera(tam * 0.3f), Ambar, q * new Vector3(0f, tam * (k % 2 == 0 ? 0.35f : -0.2f), tam * 0.85f));
                }
                c.Pieza(brazo.Rodilla, CuerpoPlaga.Cono(g * 0.95f, g * 0.55f, c.LargoBrazo * 0.45f, 8), resina, new Vector3(0f, -c.LargoBrazo * 0.27f, 0f));
                for (int k = 0; k < 3; k++)
                    c.Pieza(k < 2 ? brazo.Rodilla : brazo.Cadera, CuerpoPlaga.Cono(0.006f, g * 0.3f, alto * (0.17f - 0.03f * k), 5), resina,
                        new Vector3(0f, -c.LargoBrazo * (k < 2 ? 0.1f + 0.2f * k : 0.3f) - alto * 0.07f, -g * 0.35f));
            }
            var base_ = new Vector3(0f, c.LargoTorso * 0.2f, -g * 1.5f);
            var eje = new Vector3(-0.35f, 1f, -0.3f).normalized;
            float largo = alto * 0.5f;
            var tocon = c.Hueso(c.Pecho, "Tocon", base_);
            Tramo(c, tocon, Vector3.zero, eje * largo, g * 1.25f, g * 0.95f, c.Ropa);
            c.Pieza(tocon, CuerpoPlaga.Aro(g * 1.05f, g * 0.3f), c.Oscuro, eje * (largo * 0.55f), Hacia(eje));
            c.Pieza(tocon, CuerpoPlaga.Aro(g * 0.95f, g * 0.3f), c.Hueso_, eje * largo, Hacia(eje));
            var copa = c.Senal(tocon, CuerpoPlaga.Esfera(g * 0.9f), Ambar, eje * (largo + g * 0.15f)).transform;
            for (int k = 0; k < 3; k++)
                Tramo(c, tocon, eje * (largo * (0.45f + 0.2f * k)), eje * (largo * (0.45f + 0.2f * k)) + new Vector3((k - 1) * g * 3f, g * 1.6f, -g * 0.6f), g * 0.3f, g * 0.05f, c.Ropa);
            for (int k = 0; k < 4; k++)
            {
                var sale = Quaternion.AngleAxis(k * 90f + 30f, eje) * Vector3.forward * (g * 0.95f);
                c.Pieza(tocon, CuerpoPlaga.Cono(g * 0.08f, g * 0.38f, alto * (0.2f - 0.025f * k), 6), resina, eje * (largo * (0.82f - 0.06f * k)) + sale, Hacia(eje));
            }
            c.Pieza(c.Cuello, CuerpoPlaga.Cono(0.006f, r * 0.55f, r * 2.2f, 6), resina, new Vector3(0f, -r * 0.35f, r * 0.95f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float crece = clip == Vida.Clips.Atacar ? 0.55f * Mathf.Clamp01(t / b.Aviso) * (1f - Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe)) : 0f;
                punos[1].localScale = Vector3.one * (1f + crece);
                copa.localScale = Vector3.one * (clip == Vida.Clips.Morir ? 0.7f : 1f + 0.18f * Mathf.Sin(t * 2.1f));
            });
            // Se despega del piso: arranca un pie con esfuerzo, lo apoya, arranca el otro, y junta los punos pegados delante.
            c.ClipPropioFn = (b, t) =>
            {
                float fase = Mathf.Repeat(t / 2.4f, 1f) * 2f;
                int pie = fase < 1f ? 0 : 1;
                float k = fase - pie;
                float tira = k < 0.7f ? CuerpoPlaga.Suave(k / 0.7f) : 1f - CuerpoPlaga.Suave((k - 0.7f) / 0.3f);
                float lado = pie == 0 ? -1f : 1f;
                CuerpoPlaga.Girar(c.Patas[pie].Cadera, -70f * tira); CuerpoPlaga.Girar(c.Patas[pie].Rodilla, 105f * tira);
                CuerpoPlaga.Girar(b.Columna, -18f * tira, 0f, lado * 20f * tira);
                CuerpoPlaga.Girar(b.Cabeza, -20f * tira, -lado * 25f * tira);
                float estira = Mathf.Sin(t * 2.6f);
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, -45f - 15f * estira, 0f, -s * (24f * Mathf.Max(0f, estira)) + s * 32f * Mathf.Max(0f, -estira));
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -40f - 25f * estira);
                }
            };
            return c;
        }

        // Desmembrado: brazos desmontables con manazas, hombros en carne viva y dos brazos de repuesto a la espalda.
        static CuerpoPlaga Desmembrado(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.75f);
            c.Estilo = EstiloDeGolpe.Zarpazo; c.BrazosAlFrente = false;
            float g = c.Grosor, alto = c.Alto, r = c.RadioCabeza;
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var brazo = c.Brazos[i];
                c.Senal(c.Pecho, CuerpoPlaga.Esfera(g * 0.8f), Carne, new Vector3(lado * c.AnchoHombros * 0.5f, c.LargoTorso * 0.42f, 0f));
                for (int k = -1; k <= 1; k++)
                    c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * 0.22f, 0.005f, g * 2f, 5), c.Hueso_, new Vector3(lado * (c.AnchoHombros * 0.5f + g * 0.3f), c.LargoTorso * 0.42f + g * 1.1f, k * g * 0.7f), new Vector3(k * 30f, 0f, -lado * 35f));
                c.Pieza(brazo.Pie, CuerpoPlaga.Caja(g * 1.9f, g * 1.5f, g * 0.8f), c.Piel, new Vector3(0f, -g * 0.8f, 0f));
                for (int k = 0; k < 4; k++)
                    c.Pieza(brazo.Pie, CuerpoPlaga.Cono(g * 0.04f, g * 0.24f, g * 2.1f, 5), c.Hueso_, new Vector3((k - 1.5f) * g * 0.6f, -g * 2.3f, 0f), new Vector3(0f, 0f, (k - 1.5f) * 11f));
                // Repuesto: un brazo entero cruzado a la espalda, con la mano asomando sobre la cabeza.
                Vector3 hombro = new Vector3(lado * g * 0.8f, c.LargoTorso * 0.1f, -g * 1.3f), codo = hombro + new Vector3(lado * alto * 0.2f, alto * 0.25f, -g), mano = codo + new Vector3(-lado * alto * 0.03f, alto * 0.24f, g * 0.6f);
                Tramo(c, c.Pecho, hombro, codo, g * 0.55f, g * 0.4f, c.Piel);
                Tramo(c, c.Pecho, codo, mano, g * 0.4f, g * 0.3f, c.Ropa);
                c.Senal(c.Pecho, CuerpoPlaga.Esfera(g * 0.6f), Carne, hombro);
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 1.3f, g * 1.1f, g * 0.6f), c.Piel, mano + new Vector3(0f, g * 0.45f, 0f));
                for (int k = -1; k <= 1; k++)
                    c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * 0.2f, 0.005f, g * 1.5f, 5), c.Hueso_, mano + new Vector3(k * g * 0.55f, g * 1.6f, 0f), new Vector3(0f, 0f, -k * 18f));
            }
            c.Pieza(c.Columna, CuerpoPlaga.Aro(g * 1.3f, g * 0.3f), c.Hueso_, new Vector3(0f, c.LargoTorso * 0.3f, -g * 0.2f), new Vector3(0f, 0f, 35f));
            var pose = Viva(c);
            c.Extras.Add((b, clip, t, m) =>
            {
                int sueltos = Mathf.RoundToInt(pose.Valor);
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                for (int i = 0; i < 2; i++)
                {
                    if ((sueltos & (1 << i)) != 0) c.Brazos[i].Cadera.localScale = Vector3.zero;
                    else if (carga > 0f && t < b.Aviso) CuerpoPlaga.Girar(c.Brazos[i].Cadera, 0f, 25f * Mathf.Sin(t * 40f) * carga, (i == 0 ? -1f : 1f) * 45f * carga);
                }
            });
            // Se le afloja el brazo izquierdo: da vueltas enteras como una honda mientras el derecho se sujeta la cabeza.
            c.ClipPropioFn = (b, t) =>
            {
                float vuelta = t * 150f;
                CuerpoPlaga.Girar(c.Brazos[0].Cadera, -vuelta, 0f, -28f);
                CuerpoPlaga.Girar(c.Brazos[0].Rodilla, -30f * Mathf.Abs(Mathf.Sin(t * 5.4f)));
                CuerpoPlaga.Girar(c.Brazos[1].Cadera, -150f, 0f, -20f); CuerpoPlaga.Girar(c.Brazos[1].Rodilla, -95f);
                float mareo = vuelta * Mathf.Deg2Rad;
                CuerpoPlaga.Girar(b.Cabeza, 10f, 0f, 32f * Mathf.Sin(mareo));
                CuerpoPlaga.Girar(b.Columna, 12f * Mathf.Cos(mareo), 24f * Mathf.Sin(mareo));
                CuerpoPlaga.Girar(c.Patas[1].Cadera, -22f * Mathf.Max(0f, Mathf.Sin(mareo)), 0f, 14f * Mathf.Max(0f, Mathf.Sin(mareo)));
            };
            return c;
        }

        // Hipnotico: sacerdote de capucha de cobra, faldon hasta el piso, tercer ojo y un pendulo colgando de la mano.
        static CuerpoPlaga Hipnotico(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.7f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            float g = c.Grosor, alto = c.Alto, r = c.RadioCabeza;
            float cadera = c.Cadera.localPosition.y, falda = cadera - alto * 0.07f;
            c.Pieza(c.Cadera, CuerpoPlaga.Cono(alto * 0.19f, g * 1.15f, falda, 14), c.Ropa, new Vector3(0f, -falda * 0.5f, 0f));
            c.Pieza(c.Cadera, CuerpoPlaga.Aro(alto * 0.19f, g * 0.35f), c.Oscuro, new Vector3(0f, -falda, 0f));
            var capuchas = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var h = capuchas[i] = c.Hueso(c.Cuello, i == 0 ? "CapuchaI" : "CapuchaD", new Vector3(0f, r * 0.4f, -r * 0.5f));
                c.Pieza(h, CuerpoPlaga.Esfera(r * 1.7f), c.Piel, new Vector3(lado * r * 1.7f, r * 0.7f, 0f), new Vector3(0f, 0f, -lado * 24f), new Vector3(1f, 1.55f, 0.2f));
                c.Pieza(h, CuerpoPlaga.Aro(r * 0.85f, r * 0.22f), c.Oscuro, new Vector3(lado * r * 1.9f, r * 1.05f, r * 0.36f), new Vector3(90f, 0f, 0f));
                c.Senal(h, CuerpoPlaga.Aro(r * 0.5f, r * 0.2f), Trance, new Vector3(lado * r * 1.9f, r * 1.05f, r * 0.4f), new Vector3(90f, 0f, 0f));
                c.Senal(h, CuerpoPlaga.Esfera(r * 0.2f), Trance, new Vector3(lado * r * 1.9f, r * 1.05f, r * 0.4f));
            }
            var ojo = c.Senal(c.Cabeza, CuerpoPlaga.Esfera(r * 0.55f), Trance, new Vector3(0f, r * 2.3f, r * 0.2f)).transform;
            c.Pieza(c.Cabeza, CuerpoPlaga.Aro(r * 0.75f, r * 0.2f), c.Hueso_, new Vector3(0f, r * 2.3f, r * 0.2f), new Vector3(90f, 0f, 0f));
            for (int i = -2; i <= 2; i++)
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.16f, 0.004f, r * (1.4f - 0.25f * Mathf.Abs(i)), 5), c.Hueso_, new Vector3(i * r * 0.55f, r * (3.3f - 0.22f * Mathf.Abs(i)), r * 0.1f), new Vector3(0f, 0f, -i * 24f));
            var pendulo = c.Hueso(c.Brazos[1].Pie, "Pendulo", new Vector3(0f, -g * 0.6f, 0f));
            float hilo = alto * 0.2f;
            c.Pieza(pendulo, CuerpoPlaga.Cono(g * 0.08f, g * 0.08f, hilo, 5), c.Oscuro, new Vector3(0f, -hilo * 0.5f, 0f));
            c.Pieza(pendulo, CuerpoPlaga.Aro(g * 1.1f, g * 0.3f), c.Hueso_, new Vector3(0f, -hilo - g, 0f), new Vector3(90f, 0f, 0f));
            c.Senal(pendulo, CuerpoPlaga.Esfera(g * 0.65f), Trance, new Vector3(0f, -hilo - g, 0f));
            var pose = Viva(c);
            c.Extras.Add((b, clip, t, m) =>
            {
                float canal = clip == Vida.Clips.Morir ? 0f : Mathf.Max(Mathf.Clamp01(pose.Valor), clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f);
                float cae = clip == Vida.Clips.Morir ? Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 0f;
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    capuchas[i].localScale = Vector3.one * (1f + 0.3f * canal - 0.45f * cae);
                    CuerpoPlaga.Girar(capuchas[i], 0f, lado * (8f * Mathf.Sin(t * 1.7f) - 20f * canal));
                }
                ojo.localScale = Vector3.one * (1f + canal * (0.5f + 0.2f * Mathf.Sin(t * 12f)));
                CuerpoPlaga.Girar(pendulo, 0f, 0f, clip == Vida.Clips.Morir ? 0f : 34f * Mathf.Sin(t * 3.2f));
                if (pose.Valor > 0f && clip != Vida.Clips.Morir)
                {
                    // Sostiene la mirada: brazos tendidos hacia la presa, oscilando.
                    for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(c.Brazos[i].Cadera, -82f * canal, 0f, (i == 0 ? -1f : 1f) * (16f + 10f * Mathf.Sin(t * 3.2f)) * canal);
                    CuerpoPlaga.Girar(b.Columna, 0f, 0f, 7f * Mathf.Sin(t * 3.2f) * canal);
                }
            });
            // Danza de cobra: el torso dibuja un ocho, la cabeza se queda clavada al frente y las manos describen circulos encontrados.
            c.ClipPropioFn = (b, t) =>
            {
                float a = t * 2.62f, s = Mathf.Sin(a), o = Mathf.Sin(a * 2f);
                CuerpoPlaga.Girar(b.Columna, 16f * o, 0f, 24f * s);
                CuerpoPlaga.Girar(b.Cabeza, -14f * o, 18f * Mathf.Cos(a), -24f * s);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f, q = a * 2f + i * Mathf.PI;
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, -70f + 38f * Mathf.Sin(q), 0f, lado * (38f + 34f * Mathf.Cos(q)));
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -55f - 30f * Mathf.Cos(q));
                }
            };
            return c;
        }
    }
}
