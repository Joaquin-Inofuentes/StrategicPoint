using UnityEngine;

namespace SP.Vida.Plaga
{
    // Veneno e infeccion: carnes violaceas y amoratadas. Cada tipo lleva a la vista, en grande, con que envenena.
    public static class VistaVeneno
    {
        static readonly Color Piel = new Color(0.47f, 0.42f, 0.5f), Ropa = new Color(0.2f, 0.14f, 0.23f), Toxina = new Color(0.78f, 0.22f, 0.95f);
        static readonly Color Hongo = new Color(0.72f, 0.46f, 0.14f), Espora = new Color(1f, 0.74f, 0.2f);
        static readonly Color Huevo = new Color(0.82f, 0.72f, 0.66f), Larva = new Color(0.95f, 0.5f, 0.55f), Isotopo = new Color(0.72f, 1f, 0.16f), Plomo = new Color(0.24f, 0.26f, 0.28f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 26: return Mordedor(f, padre);
                case 27: return Esporas(f, padre);
                case 28: return Dardero(f, padre);
                case 29: return Parasitador(f, padre);
                default: return Radiactivo(f, padre);
            }
        }

        // Gira de modo que el +Y de una malla apunte hacia 'dir'.
        static Vector3 Hacia(Vector3 dir) => Quaternion.FromToRotation(Vector3.up, dir.normalized).eulerAngles;

        // 26: hiena de mandibulas enormes, bolsas de veneno al cuello y cola de aguijon curvada sobre el lomo.
        static CuerpoPlaga Mordedor(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.05f);
            c.Estilo = EstiloDeGolpe.Zarpazo;
            float r = c.RadioCabeza, g = c.Grosor;
            // Hocico y quijada sobredimensionados, con colmillos que se cruzan.
            c.Pieza(c.Cabeza, CuerpoPlaga.Caja(r * 1.9f, r * 0.75f, r * 1.8f), c.Ropa, new Vector3(0f, r * 0.45f, r * 1.25f), new Vector3(8f, 0f, 0f));
            c.Pieza(c.Mandibula, CuerpoPlaga.Caja(r * 2.1f, r * 0.55f, r * 2.3f), c.Piel, new Vector3(0f, -r * 0.55f, r * 0.9f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.2f, 0.004f, r * 1.4f, 5), c.Hueso_, new Vector3(lado * r * 0.75f, -r * 0.5f, r * 1.9f), new Vector3(175f, 0f, lado * 6f));
                c.Pieza(c.Mandibula, CuerpoPlaga.Cono(r * 0.17f, 0.004f, r * 1.1f, 5), c.Hueso_, new Vector3(lado * r * 0.6f, r * 0.15f, r * 1.9f), new Vector3(-8f, 0f, -lado * 8f));
                c.Pieza(c.Mandibula, CuerpoPlaga.Cono(r * 0.11f, 0.004f, r * 0.6f, 4), c.Hueso_, new Vector3(lado * r * 0.85f, -r * 0.1f, r * 1.1f));
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.35f, 0.004f, r * 1.5f, 4), c.Ropa, new Vector3(lado * r * 0.75f, r * 1.1f, -r * 0.1f), new Vector3(-25f, 0f, -lado * 28f));
                c.Senal(c.Cuello, CuerpoPlaga.Esfera(g * 1.25f), Toxina, new Vector3(lado * g * 1.35f, g * 0.2f, g * 1.1f));
            }
            for (int i = 0; i < 6; i++)
                c.Pieza(i < 3 ? c.Pecho : c.Columna, CuerpoPlaga.Cono(g * 0.35f, 0.005f, g * (2.4f - 0.18f * i), 4), c.Hueso_,
                    new Vector3(0f, g * 1.7f, c.Lomo * (i < 3 ? 0.3f - 0.13f * i : 0.5f - 0.15f * (i - 3))), new Vector3(-32f, 0f, 0f));
            // La cola sube y se vuelca hacia adelante (pose de reposo).
            float tramo = f.Proporciones[5] * f.Alto / 3f;
            float[] curva = { 58f, 52f, 55f };
            for (int i = 0; i < 3; i++)
            {
                c.Cola[i].localRotation = Quaternion.Euler(curva[i], 0f, 0f);
                for (int k = 0; k < 2; k++)
                    c.Pieza(c.Cola[i], CuerpoPlaga.Esfera(g * (0.75f - 0.09f * i)), k == 0 ? c.Piel : c.Ropa, new Vector3(0f, 0f, -tramo * (0.2f + 0.5f * k)));
            }
            var bulbo = c.Senal(c.Cola[2], CuerpoPlaga.Esfera(g * 1.15f), Toxina, new Vector3(0f, 0f, -tramo * 1.15f));
            c.Pieza(c.Cola[2], CuerpoPlaga.Cono(g * 0.55f, 0.004f, g * 2.6f, 5), c.Hueso_, new Vector3(0f, -g * 0.7f, -tramo * 1.15f - g * 1.6f), Hacia(new Vector3(0f, -0.45f, -1f)));
            c.Extras.Add((b, clip, t, m) => bulbo.transform.localScale = Vector3.one * (clip == Vida.Clips.Morir ? 1f : 1f + 0.18f * Mathf.Sin(t * 4f)));
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCuadrupedo)b;
                float husmeo = Mathf.Sin(t * 2.6f), raspa = Mathf.Sin(t * 9f);
                CuerpoPlaga.Girar(q.Cuello, 34f, 30f * husmeo);
                CuerpoPlaga.Girar(q.Cabeza, 8f + 6f * Mathf.Sin(t * 13f), 22f * husmeo, -14f * husmeo);
                CuerpoPlaga.Girar(q.Mandibula, 10f + 14f * Mathf.Abs(Mathf.Sin(t * 11f)));
                CuerpoPlaga.Girar(q.Patas[1].Cadera, -34f - 24f * raspa);
                CuerpoPlaga.Girar(q.Patas[1].Rodilla, 46f + 18f * Mathf.Cos(t * 9f));
                q.Cadera.localPosition += Vector3.forward * (0.05f * Mathf.Sin(t * 1.3f));
                CuerpoPlaga.Girar(q.Cola[2], 14f * Mathf.Sin(t * 5.2f));
            };
            return c;
        }

        // 27: bajo y doblado bajo un sombrero de hongo mas ancho que los hombros, con bejines en los brazos.
        static CuerpoPlaga Esporas(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.1f);
            c.Estilo = EstiloDeGolpe.Estallar; c.BrazosAlFrente = false;
            float R = c.Alto * 0.33f, g = c.Grosor;
            var carne = c.Color_("hongo", Hongo, 0.2f);
            var sombrero = c.Hueso(c.Pecho, "Sombrero", new Vector3(0f, c.LargoTorso * 0.45f + c.Alto * 0.19f, -g * 0.9f), new Vector3(-24f, 0f, 0f));
            c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * 1.25f, g * 0.75f, c.Alto * 0.27f, 8), c.Hueso_, new Vector3(0f, c.LargoTorso * 0.45f + c.Alto * 0.07f, -g * 1.35f), new Vector3(12f, 0f, 0f));
            c.Pieza(sombrero, SP.Enemigos.MallaProcedural.Cupula(R, 16, 4), carne, Vector3.zero, null, new Vector3(1f, 0.72f, 1f));
            c.Pieza(sombrero, CuerpoPlaga.Cono(R * 0.55f, R * 1.02f, R * 0.16f, 16), c.Oscuro, new Vector3(0f, -R * 0.08f, 0f));
            for (int i = 0; i < 12; i++)
            {
                var q = Quaternion.Euler(0f, i * 30f, 0f);
                c.Pieza(sombrero, CuerpoPlaga.Caja(0.025f, R * 0.2f, R * 0.5f), c.Hueso_, q * new Vector3(0f, -R * 0.17f, R * 0.66f), new Vector3(0f, i * 30f, 0f));
                c.Senal(sombrero, CuerpoPlaga.Esfera(g * 0.2f), Espora, q * new Vector3(0f, -R * 0.14f, R * 0.95f));
            }
            for (int i = 0; i < 7; i++)
            {
                float a = i * 2.39996f, k = Mathf.Sqrt((i + 0.4f) / 7f) * 0.8f;
                var p = new Vector3(Mathf.Cos(a) * k * R, Mathf.Sqrt(1f - k * k) * R * 0.72f, Mathf.Sin(a) * k * R);
                c.Senal(sombrero, CuerpoPlaga.Esfera(g * (0.55f - 0.04f * i)), Espora, p);
            }
            var bejines = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f;
                var hueso = i < 2 ? c.Brazos[i].Cadera : c.Brazos[i - 2].Rodilla;
                bejines[i] = c.Senal(hueso, CuerpoPlaga.Esfera(g * (i < 2 ? 1.05f : 0.7f)), Espora, new Vector3(lado * g * 0.45f, -c.LargoBrazo * (i < 2 ? 0.1f : 0.3f), -g * 0.3f)).transform;
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                for (int i = 0; i < bejines.Length; i++)
                    bejines[i].localScale = Vector3.one * (clip == Vida.Clips.Atacar ? 1f + 0.6f * Mathf.Clamp01(t / b.Aviso) : clip == Vida.Clips.Morir ? 1f : 1f + 0.14f * Mathf.Sin(t * 3f + i * 1.7f));
            });
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip != Vida.Clips.Morir) return;
                float k = Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte);
                CuerpoPlaga.Girar(sombrero, 70f * k);
                sombrero.localScale = Vector3.one * (1f - 0.4f * k);
            });
            // Se sacude el sombrero a rafagas, como un perro mojado.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float rafaga = Mathf.Clamp01(Mathf.Sin(t * 2.6f) * 1.8f), s = Mathf.Sin(t * 17f) * rafaga;
                CuerpoPlaga.Girar(b.Columna, 8f * rafaga, 26f * s);
                CuerpoPlaga.Girar(b.Cabeza, 0f, -20f * s, 16f * s);
                CuerpoPlaga.Girar(sombrero, 0f, 34f * s, 9f * s);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -30f * rafaga, 0f, (i == 0 ? -1f : 1f) * (14f + 22f * s * (i == 0 ? 1f : -1f)));
            };
            return c;
        }

        // 28: flaco y largo, con un abanico de puas como puercoespin y un antebrazo hecho cana de disparo.
        static CuerpoPlaga Dardero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.7f);
            c.Estilo = EstiloDeGolpe.Embestir; c.BrazosAlFrente = false;
            float g = c.Grosor;
            var abanico = c.Hueso(c.Pecho, "Abanico", new Vector3(0f, c.LargoTorso * 0.25f, -g * 1.3f));
            for (int fila = 0; fila < 2; fila++)
                for (int i = 0; i < 9 - fila; i++)
                {
                    float ang = (i - (8 - fila) * 0.5f) * 27f * Mathf.Deg2Rad;
                    var dir = new Vector3(Mathf.Sin(ang), Mathf.Cos(ang), -0.3f - 0.55f * fila).normalized;
                    float largo = c.Alto * (0.4f - 0.11f * fila);
                    c.Pieza(abanico, CuerpoPlaga.Cono(g * 0.34f, 0.006f, largo, 5), c.Hueso_, dir * (largo * 0.55f), Hacia(dir));
                    c.Senal(abanico, CuerpoPlaga.Cono(g * 0.2f, 0.004f, largo * 0.22f, 5), Toxina, dir * (largo * 1.02f), Hacia(dir));
                }
            c.Pieza(abanico, CuerpoPlaga.Esfera(g * 1.7f), c.Piel, Vector3.zero, null, new Vector3(1.2f, 1f, 0.7f));
            c.Pieza(c.Brazos[1].Rodilla, CuerpoPlaga.Cono(g * 0.8f, g * 0.55f, c.LargoBrazo * 0.62f, 8), c.Hueso_, new Vector3(0f, -c.LargoBrazo * 0.34f, 0f));
            c.Senal(c.Brazos[1].Rodilla, CuerpoPlaga.Aro(g * 0.62f, g * 0.28f), Toxina, new Vector3(0f, -c.LargoBrazo * 0.66f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Atacar) abanico.localScale = Vector3.one * (1f + 0.25f * Mathf.Clamp01(t / b.Aviso) - 0.3f * Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe));
                else if (clip == Vida.Clips.Morir) abanico.localScale = Vector3.one * (1f - 0.5f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte));
                else CuerpoPlaga.Girar(abanico, 3f * Mathf.Sin(t * 3f), 0f, 2f * Mathf.Sin(t * 2.1f));
            });
            // Se arranca una pua de la espalda por encima del hombro y la mira.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float k = Mathf.Repeat(t / 1.5f, 1f);
                float sube = k < 0.45f ? CuerpoPlaga.Suave(k / 0.45f) : k < 0.6f ? 1f : 1f - CuerpoPlaga.Suave((k - 0.6f) / 0.4f);
                float tiron = k > 0.45f && k < 0.6f ? Mathf.Sin((k - 0.45f) / 0.15f * Mathf.PI) : 0f;
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -165f * sube + 25f * tiron, 0f, -18f);
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -115f * sube);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -20f, 0f, 30f);
                CuerpoPlaga.Girar(b.Columna, 16f * tiron, -22f * sube);
                CuerpoPlaga.Girar(b.Cabeza, 18f * (1f - sube), -45f * sube + 20f, 12f * tiron);
                CuerpoPlaga.Girar(abanico, -12f * tiron);
            };
            return c;
        }

        // 29: nidada enorme colgada de un solo costado, larvas que se retuercen encima y un ovopositor que arrastra.
        static CuerpoPlaga Parasitador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.85f);
            c.Estilo = EstiloDeGolpe.Barrido; c.BrazosAlFrente = false; c.Renguera = 0.5f;
            float g = c.Grosor, R = c.Alto * 0.17f;
            var cascara = c.Color_("huevo", Huevo, 0.75f);
            var gusano = c.Color_("larva", Larva, 0.6f);
            var nido = c.Hueso(c.Pecho, "Nido", new Vector3(-c.AnchoHombros * 0.55f - R * 0.55f, c.LargoTorso * 0.55f, -g * 0.8f));
            c.Pieza(nido, CuerpoPlaga.Esfera(R), c.Piel, Vector3.zero, null, new Vector3(1f, 1.25f, 1f));
            var huevos = new Transform[9];
            for (int i = 0; i < huevos.Length; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / huevos.Length, a = i * 2.39996f, k = Mathf.Sqrt(1f - y * y);
                var p = new Vector3(Mathf.Cos(a) * k * R, y * R * 1.25f, Mathf.Sin(a) * k * R);
                huevos[i] = (i % 3 == 0 ? c.Senal(nido, CuerpoPlaga.Esfera(R * 0.4f), Toxina, p) : c.Pieza(nido, CuerpoPlaga.Esfera(R * 0.46f), cascara, p)).transform;
            }
            for (int i = 0; i < 3; i++)   // chimenea de la nidada, por encima de la cabeza
                c.Pieza(nido, CuerpoPlaga.Esfera(R * (0.5f - 0.1f * i)), i == 1 ? cascara : c.Piel, new Vector3(-R * 0.2f * i, R * (1.45f + 0.62f * i), 0f));
            var larvas = new Transform[5];
            for (int i = 0; i < larvas.Length; i++)
            {
                var dir = Quaternion.Euler(-35f + 30f * (i % 3), 180f + i * 62f, 0f) * Vector3.forward;
                larvas[i] = c.Hueso(nido, "Larva" + i, dir * R * 1.05f, Hacia(dir));
                for (int k = 0; k < 3; k++)
                    c.Pieza(larvas[i], CuerpoPlaga.Esfera(g * (0.42f - 0.09f * k)), gusano, new Vector3(0f, g * (0.3f + 0.6f * k), 0f));
            }
            var tubo = new Transform[4];
            Transform ant = c.Cadera;
            for (int i = 0; i < tubo.Length; i++)
            {
                float largo = c.Alto * 0.13f;
                tubo[i] = c.Hueso(ant, "Tubo" + i, i == 0 ? new Vector3(0f, 0f, -g * 0.8f) : new Vector3(0f, -largo, 0f), new Vector3(i == 0 ? 55f : -4f + 12f * i, 0f, 0f));
                c.Pieza(tubo[i], CuerpoPlaga.Cono(g * (0.5f - 0.09f * i), g * (0.62f - 0.09f * i), largo, 7), i % 2 == 0 ? c.Piel : gusano, new Vector3(0f, -largo * 0.5f, 0f));
                ant = tubo[i];
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float vivo = clip == Vida.Clips.Morir ? 1f - Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 1f;
                for (int i = 0; i < larvas.Length; i++) CuerpoPlaga.Girar(larvas[i], 28f * Mathf.Sin(t * 7f + i * 2f) * vivo, 0f, 28f * Mathf.Cos(t * 5.3f + i) * vivo);
                for (int i = 0; i < tubo.Length; i++) CuerpoPlaga.Girar(tubo[i], 0f, 0f, 12f * Mathf.Sin(t * 2.2f - i * 0.9f) * vivo);
                float hinchazon = clip == Vida.Clips.Atacar ? 0.4f * Mathf.Clamp01(t / b.Aviso) * (1f - Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe)) : 0f;
                nido.localScale = Vector3.one * (1f + hinchazon + 0.04f * Mathf.Sin(t * 3f) * vivo - 0.4f * (1f - vivo));
                for (int i = 0; i < huevos.Length; i++) huevos[i].localScale = Vector3.one * (1f + 0.15f * Mathf.Max(0f, Mathf.Sin(t * 4f - i)) * vivo);
            });
            // Se rasca sin parar: una mano en la nidada y otra en la panza, con tirones de cabeza.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float a = Mathf.Sin(t * 14f), z = Mathf.Cos(t * 11f), tic = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 4.3f)), 6f);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -100f + 10f * a, 0f, -48f + 16f * a);
                CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -85f + 25f * z);
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -35f, 0f, 20f + 8f * z);
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -95f + 30f * a);
                CuerpoPlaga.Girar(b.Cabeza, 10f * tic, -28f * tic, 40f * tic);
                CuerpoPlaga.Girar(b.Pecho, 0f, 9f * Mathf.Sin(t * 1.7f), -10f * tic);
            };
            return c;
        }

        // 30: nucleo abierto en el pecho, barras de combustible en la espalda y un anillo de plomo que orbita.
        static CuerpoPlaga Radiactivo(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.05f);
            c.Estilo = EstiloDeGolpe.Rugir; c.BrazosAlFrente = false;
            float g = c.Grosor, R = c.Alto * 0.36f;
            var plomo = c.Color_("plomo", Plomo, 0.55f);
            var nucleo = c.Senal(c.Pecho, CuerpoPlaga.Esfera(g * 1.05f), Isotopo, new Vector3(0f, c.LargoTorso * 0.2f, g * 1.0f)).transform;
            c.Pieza(c.Pecho, CuerpoPlaga.Aro(g * 1.25f, g * 0.35f), plomo, new Vector3(0f, c.LargoTorso * 0.2f, g * 1.15f), new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * g * 1.35f, giro = -(i - 1.5f) * 13f, alto = c.Alto * (i == 1 || i == 2 ? 0.34f : 0.26f);
                var dir = Quaternion.Euler(-28f, 0f, giro) * Vector3.up;
                var base_ = new Vector3(x, c.LargoTorso * 0.3f, -g * 1.2f);
                c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * 0.42f, g * 0.42f, alto, 8), plomo, base_ + dir * (alto * 0.5f), Hacia(dir));
                c.Senal(c.Pecho, CuerpoPlaga.Cono(g * 0.5f, g * 0.3f, alto * 0.22f, 8), Isotopo, base_ + dir * (alto * 1.08f), Hacia(dir));
            }
            var orbita = c.Hueso(c.Columna, "Orbita", new Vector3(0f, c.LargoTorso * 0.2f, 0f), new Vector3(16f, 0f, 14f));
            c.Pieza(orbita, SP.Enemigos.MallaProcedural.Anillo(R, g * 0.65f, 28), plomo, Vector3.zero);
            for (int i = 0; i < 3; i++)
            {
                var q = Quaternion.Euler(0f, i * 120f, 0f);
                c.Senal(orbita, CuerpoPlaga.Esfera(g * 1.0f), Isotopo, q * new Vector3(0f, 0f, R));
                for (int k = -1; k <= 1; k += 2)
                    c.Pieza(orbita, CuerpoPlaga.Cono(g * 0.3f, 0.004f, g * 1.7f, 4), c.Hueso_, Quaternion.Euler(0f, i * 120f + 60f + k * 11f, 0f) * new Vector3(0f, 0f, R + g), Hacia(Quaternion.Euler(0f, i * 120f + 60f + k * 11f, 0f) * Vector3.forward));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float muerte = clip == Vida.Clips.Morir ? Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 0f;
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                CuerpoPlaga.Girar(orbita, 0f, t * 75f + 260f * carga * carga, 0f);
                orbita.localScale = Vector3.one * (1f - 0.7f * muerte + 0.18f * carga);
                nucleo.localScale = Vector3.one * (1f + 0.5f * carga + 0.08f * Mathf.Sin(t * 8f) * (1f - muerte));
            });
            // Se balancea en circulos con los brazos abiertos, como si el nucleo tirara de el.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 2f), co = Mathf.Cos(t * 2f);
                CuerpoPlaga.Girar(b.Columna, 13f * co, 0f, 13f * s);
                CuerpoPlaga.Girar(b.Cabeza, -24f - 10f * s, 0f, -18f * co);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -25f * Mathf.Sin(t * 2f + i * Mathf.PI), 0f, lado * (72f + 14f * Mathf.Cos(t * 2f + i * Mathf.PI)));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -20f - 18f * co);
                }
            };
            return c;
        }
    }
}
