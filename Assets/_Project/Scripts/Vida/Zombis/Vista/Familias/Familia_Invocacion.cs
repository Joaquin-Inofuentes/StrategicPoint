using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Invocacion: cada uno carga a la vista, en grande, de donde sale lo que manda: avispero, huevera, cruceta, cuchara y estandarte.
    // Los materiales son los que ya usan otras familias (hay un tope compartido).
    public static class VistaInvocacion
    {
        static readonly Color Cera = new Color(0.72f, 0.72f, 0.66f), Pizarra = new Color(0.34f, 0.36f, 0.42f);
        static readonly Color Cruda = new Color(0.62f, 0.44f, 0.38f), Cuero = new Color(0.3f, 0.16f, 0.12f);
        static readonly Color Lila = new Color(0.55f, 0.42f, 0.52f), Morado = new Color(0.2f, 0.16f, 0.24f);
        static readonly Color Verde = new Color(0.45f, 0.55f, 0.28f), Musgo = new Color(0.22f, 0.24f, 0.14f);
        static readonly Color Ambar = new Color(1f, 0.74f, 0.2f), Violeta = new Color(0.66f, 0.3f, 0.85f);
        static readonly Color Brasa = new Color(1f, 0.25f, 0.05f), Bilis = new Color(0.55f, 1f, 0.1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 41: return Enjambre(f, padre);
                case 42: return Nodriza(f, padre);
                case 43: return Titiritero(f, padre);
                case 44: return Lanzacadaveres(f, padre);
                default: return Marcador(f, padre);
            }
        }

        static Vector3 Hacia(Vector3 dir) => Quaternion.FromToRotation(Vector3.up, dir.normalized).eulerAngles;
        static float Muerte(string clip, float t) => clip == Vida.Clips.Morir ? Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 0f;

        // Una vara recta entre dos puntos del mismo hueso.
        static void Vara(CuerpoPlaga c, Transform hueso, Material mat, Vector3 a, Vector3 b, float r0, float r1)
        {
            var d = b - a;
            c.Pieza(hueso, CuerpoPlaga.Cono(r0, r1, d.magnitude, 6), mat, (a + b) * 0.5f, Hacia(d));
        }

        // 41: flaco y agachado bajo un avispero mas grande que el torso, que le sube por encima de la cabeza de un solo lado, con nube propia.
        static CuerpoPlaga Enjambre(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Cera, Pizarra, 0.85f);
            c.Estilo = EstiloDeGolpe.Rugir; c.BrazosAlFrente = false;
            float g = c.Grosor, h = c.Alto, R = h * 0.19f;
            var papel = c.Color_("mortero", new Color(0.34f, 0.3f, 0.16f), 0.45f);
            var cera = c.Color_("bubon", new Color(0.78f, 0.55f, 0.22f), 0.65f);
            var avispero = c.Hueso(c.Pecho, "Avispero", new Vector3(c.AnchoHombros * 0.55f, c.LargoTorso * 0.45f, -g * 1.2f), new Vector3(0f, 0f, -18f));
            float[] radios = { 0.45f, 0.8f, 1f, 0.95f, 0.72f, 0.42f };
            float paso = R * 0.46f;
            for (int i = 0; i < radios.Length; i++)
            {
                float y = -R * 0.5f + i * paso;
                c.Pieza(avispero, CuerpoPlaga.Cono(R * radios[i], R * radios[i] * 0.86f, paso, 10), i % 2 == 0 ? papel : cera, new Vector3(0f, y, 0f));
                for (int k = 0; k < 3; k++)
                {
                    var q = Quaternion.Euler(0f, k * 120f + i * 47f, 0f);
                    var p = q * new Vector3(0f, 0f, R * radios[i] * 0.95f) + Vector3.up * y;
                    if ((i + k) % 3 == 0) c.Senal(avispero, CuerpoPlaga.Cono(R * 0.17f, R * 0.17f, R * 0.14f, 6), Ambar, p, Hacia(q * Vector3.forward));
                    else c.Pieza(avispero, CuerpoPlaga.Cono(R * 0.18f, R * 0.14f, R * 0.14f, 6), c.Oscuro, p, Hacia(q * Vector3.forward));
                }
            }
            Vara(c, avispero, c.Hueso_, new Vector3(0f, paso * 5.5f - R * 0.5f, 0f), new Vector3(-R * 0.9f, paso * 7f, 0f), g * 0.22f, g * 0.05f);
            var bichos = new Transform[16];
            for (int i = 0; i < bichos.Length; i++)
            {
                bichos[i] = KitDeEnemigo.Nodo(c.Pecho, "Bicho" + i, Vector3.zero);
                c.Pieza(bichos[i], CuerpoPlaga.Caja(h * 0.025f, h * 0.022f, h * 0.042f), i % 3 == 0 ? cera : c.Oscuro, Vector3.zero);
                c.Pieza(bichos[i], CuerpoPlaga.Caja(h * 0.06f, h * 0.006f, h * 0.018f), c.Hueso_, new Vector3(0f, h * 0.014f, 0f));
            }
            var centro = new Vector3(c.AnchoHombros * 0.3f, c.LargoTorso * 0.9f, 0f);
            c.Extras.Add((b, clip, t, m) =>
            {
                float m_ = Muerte(clip, t), suelta = clip == Vida.Clips.Atacar ? Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe) : 0f;
                float junta = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                for (int i = 0; i < bichos.Length; i++)
                {
                    float a = t * (2.2f + 0.23f * (i % 5)) + i * 2.39996f, radio = h * (0.22f + 0.022f * (i % 7)) * (1f - 0.45f * junta + 0.9f * suelta);
                    var p = centro + new Vector3(Mathf.Cos(a) * radio, h * 0.14f * Mathf.Sin(a * 1.7f + i) + h * 0.012f * (i % 9), Mathf.Sin(a) * radio + h * 0.55f * suelta);
                    bichos[i].localPosition = Vector3.Lerp(p, new Vector3(centro.x, -c.LargoTorso, 0f), m_);
                    bichos[i].localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 25f * Mathf.Sin(t * 31f + i));
                }
                avispero.localScale = Vector3.one * (1f + 0.12f * junta * (1f - suelta) + 0.03f * Mathf.Sin(t * 9f) * (1f - m_));
            });
            // Se espanta los bichos: un brazo revolea en circulo sobre la cabeza, la otra mano se palmea la cadera y patea el piso.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float a = t * 7.5f, palmada = Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 5.1f)), 4f), pisa = Mathf.Max(0f, Mathf.Sin(t * 3.7f));
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -130f + 45f * Mathf.Sin(a), 0f, -40f - 45f * Mathf.Cos(a));
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -60f - 30f * Mathf.Sin(a + 1f));
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -25f * palmada, 0f, 55f - 70f * palmada);
                CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -40f - 50f * palmada);
                CuerpoPlaga.Girar(bb.Patas[0].Cadera, -55f * pisa);
                CuerpoPlaga.Girar(bb.Patas[0].Rodilla, 80f * pisa);
                CuerpoPlaga.Girar(b.Cabeza, 20f * Mathf.Sin(t * 5.1f), 35f * Mathf.Cos(a * 0.5f), 25f * Mathf.Sin(a * 0.5f));
                CuerpoPlaga.Girar(b.Columna, 10f * palmada, 14f * Mathf.Sin(a * 0.5f));
            };
            return c;
        }

        // 42: gusana reina: collar abierto en la cabeza y un monticulo de huevos mas alto que ella sobre la mitad trasera.
        static CuerpoPlaga Nodriza(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Cruda, Cuero);
            float g = c.Grosor, r = c.RadioCabeza;
            var cascara = c.Color_("huevo", new Color(0.82f, 0.72f, 0.66f), 0.75f);
            var carne = c.Color_("larva", new Color(0.95f, 0.5f, 0.55f), 0.6f);
            for (int i = 0; i < 7; i++)
            {
                float a = (-105f + 35f * i) * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Sin(a), Mathf.Cos(a), -0.25f).normalized;
                float largo = r * (i == 3 ? 2.4f : 1.8f);
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.32f, 0.004f, largo, 5), c.Hueso_, dir * (r + largo * 0.4f), Hacia(dir));
            }
            var huevos = new System.Collections.Generic.List<Transform>();
            for (int i = 3; i < 8; i++)
            {
                var e = c.Cuerpo[i];
                int pisos = i == 5 ? 4 : i == 4 || i == 6 ? 3 : 1;
                for (int k = 0; k < pisos; k++)
                {
                    float tam = g * (0.46f - 0.055f * k);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var p = new Vector3(s * g * (0.36f - 0.06f * k), g * (0.5f + 0.58f * k), -c.Paso_ * (s < 0 ? 0.25f : 0.75f));
                        bool vivo = (i + k + s) % 3 == 0;
                        huevos.Add((vivo ? c.Senal(e, CuerpoPlaga.Esfera(tam * 0.85f), Ambar, p) : c.Pieza(e, CuerpoPlaga.Esfera(tam), cascara, p, null, new Vector3(1f, 1.2f, 1f))).transform);
                    }
                }
            }
            // Patitas laterales que le abren la planta y la punta del ovopositor.
            for (int i = 1; i < 7; i += 2)
                for (int s = -1; s <= 1; s += 2)
                    Vara(c, c.Cuerpo[i], c.Hueso_, new Vector3(s * g * 0.3f, 0f, -c.Paso_ * 0.5f), new Vector3(s * g * 1.15f, -g * 0.42f, -c.Paso_ * 0.2f), g * 0.12f, g * 0.03f);
            var cola = c.Cuerpo[CuerpoPlagaCadena.Eslabones - 1];
            Vara(c, cola, carne, new Vector3(0f, 0f, -c.Paso_ * 0.5f), new Vector3(0f, g * 0.55f, -c.Paso_ * 2.6f), g * 0.28f, g * 0.06f);
            c.Extras.Add((b, clip, t, m) =>
            {
                float vivo = 1f - Muerte(clip, t), puja = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) * (1f - Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe)) : 0f;
                for (int i = 0; i < huevos.Count; i++) huevos[i].localScale = Vector3.Scale(huevos[i].localScale, Vector3.one * (1f + 0.3f * puja + 0.09f * Mathf.Sin(t * 4f - i * 0.7f) * vivo));
            });
            // Puja: una onda vertical le recorre el cuerpo de la cola a la cabeza y remata irguiendose.
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCadena)b;
                float anterior = 0f;
                for (int i = CuerpoPlagaCadena.Eslabones - 1; i >= 0; i--)
                {
                    float pitch = 17f * Mathf.Sin(t * 5.2f + i * 0.95f) * (i < 5 ? 1f : 0.5f);
                    CuerpoPlaga.Girar(q.Cuerpo[i], pitch - anterior);
                    anterior = pitch;
                }
                float alza = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 2.6f)), 2f);
                q.Cadera.localPosition += Vector3.up * (q.Paso_ * 1.1f * alza);
                CuerpoPlaga.Girar(q.Cabeza, -45f * alza + 12f * Mathf.Sin(t * 10f));
                CuerpoPlaga.Girar(q.Mandibula, 40f * alza);
            };
            return c;
        }

        // 43: altisimo y enjuto, con una cruceta enorme en un mastil sobre la cabeza de la que cuelgan hilos y dos munecos.
        static CuerpoPlaga Titiritero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Lila, Morado, 0.7f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            float g = c.Grosor, h = c.Alto, W = h * 0.4f;
            var palo = c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);
            var hilo = c.Color_("huevo", new Color(0.82f, 0.72f, 0.66f), 0.75f);
            Vara(c, c.Pecho, palo, new Vector3(0f, 0f, -g * 1.2f), new Vector3(0f, c.LargoTorso * 0.5f + h * 0.3f, -g * 1.6f), g * 0.3f, g * 0.25f);
            var cruz = c.Hueso(c.Pecho, "Cruceta", new Vector3(0f, c.LargoTorso * 0.5f + h * 0.3f, -g * 1.6f), new Vector3(0f, 0f, 9f));
            c.Pieza(cruz, CuerpoPlaga.Caja(W * 2f, g * 0.55f, g * 0.55f), palo, Vector3.zero);
            c.Pieza(cruz, CuerpoPlaga.Caja(g * 0.55f, g * 0.55f, h * 0.36f), palo, new Vector3(0f, 0f, h * 0.08f));
            var colgantes = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                bool muneco = i < 2; float lado = i % 2 == 0 ? -1f : 1f;
                var p = muneco ? new Vector3(lado * W * 0.95f, 0f, 0f) : new Vector3(lado * W * 0.45f, 0f, h * 0.2f);
                float largo = h * (muneco ? (lado < 0f ? 0.2f : 0.32f) : 0.3f);
                var k = colgantes[i] = KitDeEnemigo.Nodo(cruz, "Colgante" + i, p);
                c.Pieza(k, CuerpoPlaga.Caja(0.014f, largo, 0.014f), hilo, new Vector3(0f, -largo * 0.5f, 0f));
                if (!muneco) { c.Senal(k, CuerpoPlaga.Aro(g * 0.45f, g * 0.16f), Violeta, new Vector3(0f, -largo, 0f), new Vector3(90f, 0f, 0f)); continue; }
                c.Pieza(k, CuerpoPlaga.Esfera(g * 0.6f), c.Hueso_, new Vector3(0f, -largo - g * 0.5f, 0f));
                c.Pieza(k, CuerpoPlaga.Caja(g * 1.2f, g * 1.7f, g * 0.8f), c.Ropa, new Vector3(0f, -largo - g * 1.9f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Pieza(k, CuerpoPlaga.Caja(g * 0.35f, g * 1.6f, g * 0.35f), c.Piel, new Vector3(s * g * 0.95f, -largo - g * 1.8f, 0f), new Vector3(0f, 0f, s * 28f));
                    c.Pieza(k, CuerpoPlaga.Caja(g * 0.4f, g * 1.7f, g * 0.4f), c.Piel, new Vector3(s * g * 0.4f, -largo - g * 3.4f, 0f), new Vector3(0f, 0f, s * 8f));
                }
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float m_ = Muerte(clip, t), tiron = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                CuerpoPlaga.Girar(cruz, 16f * tiron * Mathf.Sin(t * 8f), 0f, 14f * tiron * Mathf.Sin(t * 6f) + 55f * m_);
                for (int i = 0; i < colgantes.Length; i++)
                    CuerpoPlaga.Girar(colgantes[i], 11f * Mathf.Sin(t * 2.3f + i * 2f) * (1f - m_), 0f, -9f + 13f * Mathf.Sin(t * 1.9f + i) * (1f - m_) - 40f * m_);
                if (clip != Vida.Clips.Atacar) return;
                // Mientras canaliza sostiene las manos adelante y sigue tirando.
                var bb = (CuerpoPlagaBipedo)b;
                float queda = CuerpoPlaga.Suave(Mathf.Clamp01((t - b.Aviso - CuerpoPlaga.SegundosDeGolpe) / CuerpoPlaga.SegundosDeRecuperacion));
                for (int i = 0; i < 2; i++)
                {
                    float tira = Mathf.Sin(t * 7f + i * Mathf.PI);
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, queda * (-85f + 22f * tira), 0f, queda * (i == 0 ? -20f : 20f));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, queda * (-40f - 25f * tira));
                }
            });
            // Maneja los hilos: manos al frente que van y vienen cruzadas, con un balanceo lento de cadera para atras y la cabeza ladeada.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 3.3f), lento = Mathf.Sin(t * 1.4f);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -75f + 28f * s * lado, 0f, lado * 30f - 42f * Mathf.Cos(t * 3.3f));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -55f - 35f * s * lado);
                }
                CuerpoPlaga.Girar(b.Columna, 0f, 30f * lento, 7f * lento);
                CuerpoPlaga.Girar(b.Cabeza, 12f, -25f * lento, 30f * s);
                CuerpoPlaga.Girar(bb.Patas[1].Cadera, 0f, 0f, 16f * Mathf.Max(0f, lento));
                CuerpoPlaga.Girar(cruz, 0f, 0f, -18f * s);
            };
            return c;
        }

        // 44: mole de hombros anchos con un brazo descomunal y una cuchara de catapulta a la espalda con una cria viva dentro.
        static CuerpoPlaga Lanzacadaveres(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Cruda, Cuero, 1.35f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false; c.Renguera = 0.3f;
            float g = c.Grosor, h = c.Alto;
            var palo = c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);
            var lata = c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);
            var cria = c.Color_("bofe", new Color(0.5f, 0.27f, 0.31f), 0.55f);
            var fin = new Vector3(-h * 0.05f, c.LargoTorso * 0.55f + h * 0.14f, -h * 0.38f);
            Vara(c, c.Pecho, palo, new Vector3(0f, 0f, -g * 1.1f), fin, g * 0.55f, g * 0.4f);
            var cuchara = c.Hueso(c.Pecho, "Cuchara", fin, new Vector3(-22f, 0f, 0f));
            c.Pieza(cuchara, MallaProcedural.Cupula(h * 0.17f, 12, 3), lata, new Vector3(0f, h * 0.05f, 0f), new Vector3(180f, 0f, 0f), new Vector3(1f, 0.75f, 1f));
            c.Pieza(cuchara, CuerpoPlaga.Aro(h * 0.17f, g * 0.35f), palo, new Vector3(0f, h * 0.05f, 0f));
            var bulto = KitDeEnemigo.Nodo(cuchara, "Cria", new Vector3(0f, h * 0.07f, 0f));
            c.Pieza(bulto, CuerpoPlaga.Esfera(g * 0.8f), cria, Vector3.zero);
            c.Pieza(bulto, CuerpoPlaga.Esfera(g * 0.55f), c.Piel, new Vector3(0f, g * 1.05f, g * 0.2f));
            var manitos = new Transform[2];
            for (int s = -1; s <= 1; s += 2)
            {
                c.Senal(bulto, CuerpoPlaga.Esfera(g * 0.13f), Brasa, new Vector3(s * g * 0.22f, g * 1.1f, g * 0.7f));
                var k = manitos[(s + 1) / 2] = KitDeEnemigo.Nodo(bulto, "Manito", new Vector3(s * g * 0.6f, g * 0.3f, 0f));
                Vara(c, k, c.Piel, Vector3.zero, new Vector3(s * g * 1.1f, g * 1.2f, 0f), g * 0.24f, g * 0.14f);
            }
            // El brazo derecho: antebrazo como un tronco y manaza.
            float largo = c.LargoBrazo * 0.5f;
            c.Pieza(c.Brazos[1].Cadera, CuerpoPlaga.Esfera(g * 1.5f), c.Piel, Vector3.zero);
            c.Pieza(c.Brazos[1].Rodilla, CuerpoPlaga.Cono(g * 1.5f, g * 0.8f, largo, 9), c.Piel, new Vector3(0f, -largo * 0.55f, 0f));
            c.Pieza(c.Brazos[1].Pie, CuerpoPlaga.Caja(g * 2.2f, g * 2f, g * 1.5f), c.Piel, new Vector3(0f, -g * 0.7f, 0f));
            for (int i = 0; i < 3; i++)
                c.Pieza(c.Brazos[1].Rodilla, CuerpoPlaga.Aro(g * (1.45f - 0.22f * i), g * 0.25f), lata, new Vector3(0f, -largo * (0.3f + 0.25f * i), 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float vivo = 1f - Muerte(clip, t);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(manitos[i], 25f * Mathf.Sin(t * 8f + i * 2f) * vivo, 0f, 30f * Mathf.Sin(t * 6f + i * 3f) * vivo);
                if (clip != Vida.Clips.Atacar) return;
                float carga = Mathf.Clamp01(t / b.Aviso), golpe = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                CuerpoPlaga.Girar(cuchara, -25f * carga * (1f - golpe) + 70f * golpe);
                if (golpe > 0.3f) bulto.localScale = Vector3.zero;   // ya salio volando
            });
            // Acomoda la carga: el brazo bueno busca hacia atras mientras mira por el hombro; la manaza pesa adelante y cambia de pie.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 2.3f), k = CuerpoPlaga.Suave(Mathf.Clamp01(s * 1.6f)), o = CuerpoPlaga.Suave(Mathf.Clamp01(-s * 1.6f));
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -185f * k, 0f, -15f - 30f * o);
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -100f * k);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -20f - 55f * o, 0f, 14f + 22f * k);
                CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -60f * o);
                CuerpoPlaga.Girar(b.Columna, -9f * k + 14f * o, -28f * k + 10f * o);
                CuerpoPlaga.Girar(b.Cabeza, -15f * k, -75f * k + 20f * o);
                CuerpoPlaga.Girar(bb.Patas[1].Cadera, -38f * o);
                CuerpoPlaga.Girar(bb.Patas[1].Rodilla, 50f * o);
                CuerpoPlaga.Girar(cuchara, 16f * k * Mathf.Sin(t * 12f));
            };
            return c;
        }

        // 45: petiso y cabezon con un estandarte en forma de diana muy por encima, pendon colgando de un lado y sacos de bilis.
        static CuerpoPlaga Marcador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Verde, Musgo, 0.95f);
            c.Estilo = EstiloDeGolpe.Escupir; c.BrazosAlFrente = false;
            float g = c.Grosor, h = c.Alto, R = h * 0.24f;
            var palo = c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);
            var trapo = c.Color_("vena", new Color(0.4f, 0.02f, 0.1f), 0.75f);
            var alto = new Vector3(-h * 0.14f, c.LargoTorso * 0.5f + h * 0.55f, -g * 1.5f);
            Vara(c, c.Pecho, palo, new Vector3(g * 0.6f, -c.LargoTorso * 0.2f, -g * 1.2f), alto, g * 0.28f, g * 0.2f);
            var diana = c.Hueso(c.Pecho, "Diana", alto);
            c.Pieza(diana, CuerpoPlaga.Aro(R, g * 0.55f), c.Hueso_, Vector3.zero, new Vector3(90f, 0f, 0f));
            c.Senal(diana, CuerpoPlaga.Aro(R * 0.55f, g * 0.4f), Bilis, Vector3.zero, new Vector3(90f, 0f, 0f));
            c.Senal(diana, CuerpoPlaga.Esfera(g * 0.6f), Bilis, Vector3.zero);
            for (int i = 0; i < 4; i++)
            {
                var q = Quaternion.Euler(0f, 0f, i * 90f);
                c.Pieza(diana, CuerpoPlaga.Cono(g * 0.4f, 0.004f, g * 2.4f, 4), c.Hueso_, q * new Vector3(0f, R + g, 0f), new Vector3(0f, 0f, i * 90f));
            }
            var pendon = KitDeEnemigo.Nodo(diana, "Pendon", new Vector3(-R, -g * 0.3f, 0f));
            c.Pieza(pendon, CuerpoPlaga.Caja(h * 0.17f, h * 0.3f, 0.02f), trapo, new Vector3(-h * 0.085f, -h * 0.15f, 0f));
            c.Pieza(pendon, CuerpoPlaga.Cono(h * 0.085f, 0.004f, h * 0.1f, 4), trapo, new Vector3(-h * 0.085f, -h * 0.35f, 0f), new Vector3(180f, 0f, 0f), new Vector3(1f, 1f, 0.2f));
            var sacos = new Transform[3];
            for (int i = 0; i < 3; i++)
                sacos[i] = c.Senal(c.Cadera, CuerpoPlaga.Esfera(g * (1.1f - 0.18f * i)), Bilis, new Vector3(c.AnchoCadera * (0.65f - 0.55f * i), -g * (0.2f + 0.3f * i), -g * (0.5f + 0.5f * (i % 2)))).transform;
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(c.RadioCabeza * 0.45f, c.RadioCabeza * 0.75f, c.RadioCabeza * 0.8f, 8), c.Oscuro, new Vector3(0f, c.RadioCabeza * 0.3f, c.RadioCabeza * 1.15f), new Vector3(90f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float m_ = Muerte(clip, t), carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) * (1f - Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe)) : 0f;
                CuerpoPlaga.Girar(diana, 0f, 9f * Mathf.Sin(t * 1.3f) * (1f - m_), 40f * m_);
                CuerpoPlaga.Girar(pendon, 14f * Mathf.Sin(t * 3.4f) * (1f - m_), 18f * Mathf.Sin(t * 2.1f) * (1f - m_), 0f);
                for (int i = 0; i < sacos.Length; i++) sacos[i].localScale = Vector3.one * (1f + 0.4f * carga + 0.1f * Mathf.Sin(t * 3.5f + i * 2f) * (1f - m_));
            });
            // Elige presa: estira el brazo y senala barriendo de lado a lado, deteniendose en cada punta, con golpecitos de talon.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float barre = Mathf.Clamp(Mathf.Sin(t * 1.9f) * 1.7f, -1f, 1f), golpecito = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 8.5f)), 3f);
                CuerpoPlaga.Girar(b.Columna, 6f, 42f * barre);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -95f + 8f * golpecito, 0f, 12f + 40f * barre);
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, 25f, 0f, -55f + 20f * barre);
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -105f);
                CuerpoPlaga.Girar(b.Cabeza, -12f + 24f * golpecito, 18f * barre, -20f * barre);
                CuerpoPlaga.Girar(bb.Patas[0].Cadera, -24f * golpecito);
                CuerpoPlaga.Girar(bb.Patas[0].Rodilla, 30f * golpecito);
            };
            return c;
        }
    }
}
