using UnityEngine;

namespace SP.Presentation
{
    // Generadores sinteticos y deterministas de los SfxKind de la Fase Coherencia (7.I). ESQUELETO: cada lote devuelve un
    // tono corto provisorio (sin recorte ni componente continua) para que nada quede mudo. P2.17 (A), P3.15 (B),
    // P4.11 (C) y P5.10 (D, hecho) reemplazan su metodo de lote.
    public static class SfxSinteticoDeCampo
    {
        const int SR = 44100;

        public static AudioClip Generar(SfxKind kind)
        {
            if (kind <= SfxKind.ChispasDeRoce) return LoteA(kind);
            if (kind <= SfxKind.BengalaSilbido) return LoteB(kind);
            if (kind <= SfxKind.AlarmaIndustrial) return LoteC(kind);
            if (kind <= SfxKind.VictoriaDominio) return LoteD(kind);
            return AvisosDeEnemigo(kind);
        }

        static AudioClip AvisosDeEnemigo(SfxKind kind)
        {
            if (kind == SfxKind.MorteroCarga)
            {
                // Carga metalica: la granada baja por el tubo y golpea el fondo.
                var b = BufferA(0.7f);
                RafagaA(b, 0f, 0.3f, 900f, 3800f, 0.3f, 0.05f, 6f, 5101);
                ParcialA(b, 0f, 0.25f, 430f, 10f, 0.2f);
                RafagaA(b, 0.34f, 0.05f, 300f, 4000f, 0.9f, 0.0005f, 90f, 5102);
                ParcialA(b, 0.34f, 0.35f, 318f, 11f, 0.6f);
                ParcialA(b, 0.34f, 0.3f, 871f, 14f, 0.25f);
                return CerrarGolpeA(b, "MorteroCarga", 0.7f);
            }
            if (kind == SfxKind.MulaServo)
            {
                // Servo de la torreta: dos tramos de motor que suben de vuelta.
                var b = BufferA(0.6f);
                BarridoA(b, 0f, 0.22f, 320f, 720f, 2f, 0.6f);
                BarridoA(b, 0f, 0.22f, 960f, 2160f, 2f, 0.18f);
                BarridoA(b, 0.28f, 0.28f, 480f, 1100f, 2f, 0.6f);
                BarridoA(b, 0.28f, 0.28f, 1440f, 3300f, 2f, 0.18f);
                RafagaA(b, 0f, 0.56f, 1500f, 5000f, 0.08f, 0.02f, 1f, 5201);
                return CerrarGolpeA(b, "MulaServo", 0.6f);
            }
            var c = BufferA(0.8f);
            var rng = new System.Random(5301);
            for (int i = 0; i < 9; i++) RafagaA(c, i * 0.035f + Azar(rng, 0f, 0.012f), 0.01f, 2500f, 9000f, Azar(rng, 0.5f, 0.9f), 0.0002f, 400f, 5310 + i);
            RafagaA(c, 0.33f, 0.45f, 2800f, 8500f, 0.4f, 0.12f, 2f, 5302);
            return CerrarGolpeA(c, "FogoneroChispa", 0.65f);
        }

        // ================================================================
        // SECCION A (P2.17): vehiculos y combate. Los lazos (orugas y rotor) cierran sin costura para AudioSource 3D en loop.
        // ================================================================
        const float PicoA = 0.9f;

        static AudioClip LoteA(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.OrugaBarro: return OrugaEnBarro();
                case SfxKind.OrugaAsfalto: return OrugaEnAsfalto();
                case SfxKind.Chapoteo: return Chapoteo();
                case SfxKind.CasquilloSuelo: return CasquilloSuelo();
                case SfxKind.EscapeDiesel: return EscapeDiesel();
                case SfxKind.CanonCola: return CanonCola();
                case SfxKind.CrujidoDeCarcasa: return CrujidoDeCarcasa();
                case SfxKind.MunicionEstalla: return MunicionEstalla();
                case SfxKind.RotorCercano: return RotorCercano();
                case SfxKind.ChispasDeRoce: return ChispasDeRoce();
                default: return Provisorio(kind, 180f);
            }
        }

        // Motor grave + chupon humedo de cada eslabon que se despega del barro + borboteos.
        static AudioClip OrugaEnBarro()
        {
            var b = BufferA(2f);
            var rng = new System.Random(2101);
            // Frecuencias y modulaciones con ciclos enteros en los 2 s: el lazo cierra.
            SumarMotorA(b, 42f, 0.30f, 5f);
            SumarRuidoEnLazoA(b, 30f, 380f, 0.9f, 2102);
            for (int i = 0; i < 22; i++)
            {
                float t = i * (2f / 22f) + Azar(rng, -0.02f, 0.02f);
                RafagaA(b, t, Azar(rng, 0.07f, 0.12f), 90f, Azar(rng, 550f, 1100f), Azar(rng, 0.7f, 1.2f), 0.022f, 24f, 2110 + i);
                BarridoA(b, t + 0.015f, 0.07f, Azar(rng, 150f, 220f), Azar(rng, 60f, 90f), 30f, 0.35f);
            }
            for (int i = 0; i < 30; i++)
            {
                float f = Azar(rng, 250f, 700f);
                BarridoA(b, Azar(rng, 0f, 2f), 0.03f, f, f * 1.8f, 70f, Azar(rng, 0.08f, 0.22f));
            }
            return CerrarLazoA(b, "OrugaBarro");
        }

        // Motor + clac seco y metalico de los eslabones sobre piso duro + siseo de polvo.
        static AudioClip OrugaEnAsfalto()
        {
            var b = BufferA(2f);
            var rng = new System.Random(2201);
            SumarMotorA(b, 46f, 0.28f, 7f);
            SumarRuidoEnLazoA(b, 1500f, 6000f, 0.12f, 2202);
            for (int i = 0; i < 32; i++)
            {
                float t = i * (2f / 32f) + Azar(rng, -0.006f, 0.006f);
                float g = Azar(rng, 0.6f, 1f);
                RafagaA(b, t, 0.025f, 1800f, 7000f, 0.9f * g, 0.0005f, 190f, 2210 + i);
                ParcialA(b, t, 0.07f, Azar(rng, 850f, 1000f), 70f, 0.25f * g);
                ParcialA(b, t, 0.05f, Azar(rng, 2200f, 2600f), 100f, 0.16f * g);
                BarridoA(b, t, 0.05f, 140f, 80f, 55f, 0.35f * g);
            }
            // Chirrido de pasadores, dos veces por vuelta del lazo.
            ParcialA(b, 0.40f, 0.20f, 3100f, 14f, 0.05f);
            ParcialA(b, 1.45f, 0.16f, 2750f, 16f, 0.045f);
            return CerrarLazoA(b, "OrugaAsfalto");
        }

        static AudioClip Chapoteo()
        {
            var b = BufferA(0.7f);
            var rng = new System.Random(2301);
            BarridoA(b, 0f, 0.12f, 180f, 70f, 28f, 0.6f);
            RafagaA(b, 0f, 0.35f, 400f, 4200f, 1.0f, 0.012f, 11f, 2302);
            RafagaA(b, 0.05f, 0.55f, 1800f, 7500f, 0.4f, 0.06f, 8f, 2303);
            // Gotas que vuelven a caer.
            for (int i = 0; i < 16; i++)
            {
                float f = Azar(rng, 700f, 2200f);
                BarridoA(b, Azar(rng, 0.12f, 0.6f), 0.025f, f, f * 1.6f, 90f, Azar(rng, 0.05f, 0.2f));
            }
            return CerrarGolpeA(b, "Chapoteo", 0.75f);
        }

        // Tres rebotes de una vaina de bronce, cada vez mas suaves y mas juntos.
        static AudioClip CasquilloSuelo()
        {
            var b = BufferA(0.45f);
            float[] cuando = { 0f, 0.13f, 0.215f, 0.265f };
            float[] fuerza = { 1f, 0.55f, 0.3f, 0.15f };
            for (int i = 0; i < cuando.Length; i++)
            {
                float g = fuerza[i], afin = 1f + 0.025f * i;
                RafagaA(b, cuando[i], 0.008f, 2500f, 9000f, 0.35f * g, 0.0003f, 500f, 2401 + i);
                ParcialA(b, cuando[i], 0.16f, 3150f * afin, 34f, 0.5f * g);
                ParcialA(b, cuando[i], 0.12f, 4720f * afin, 46f, 0.3f * g);
                ParcialA(b, cuando[i], 0.09f, 7080f * afin, 60f, 0.18f * g);
            }
            return CerrarGolpeA(b, "CasquilloSuelo", 0.55f);
        }

        // Acelerada: soplido grave del caño con las explosiones del motor subiendo de vueltas.
        static AudioClip EscapeDiesel()
        {
            var b = BufferA(1.2f);
            var rng = new System.Random(2501);
            float t = 0f;
            int i = 0;
            while (t < 1.1f)
            {
                float k = t / 1.1f;
                float g = Mathf.Sin(Mathf.PI * Mathf.Min(1f, k * 0.85f + 0.1f));
                BarridoA(b, t, 0.08f, 95f, 45f, 38f, 0.8f * g * Azar(rng, 0.8f, 1f));
                RafagaA(b, t, 0.05f, 100f, 900f, 0.55f * g, 0.002f, 60f, 2510 + i);
                t += 1f / Mathf.Lerp(14f, 30f, Mathf.Sin(Mathf.PI * k * 0.75f));
                i++;
            }
            RafagaA(b, 0.05f, 1.1f, 200f, 2200f, 0.22f, 0.3f, 2.5f, 2502);
            return CerrarGolpeA(b, "EscapeDiesel", 0.8f);
        }

        // Cola del cañonazo: trueno grave que rueda y ecos cada vez mas apagados. Sin el golpe (ya lo da CannonBody/CannonCrack).
        static AudioClip CanonCola()
        {
            var b = BufferA(2.6f);
            RafagaA(b, 0f, 2.6f, 25f, 260f, 1.0f, 0.03f, 1.7f, 2601);
            BarridoA(b, 0f, 1.4f, 62f, 30f, 2.8f, 0.55f);
            float[] ecos = { 0.28f, 0.55f, 0.94f, 1.45f };
            for (int i = 0; i < ecos.Length; i++)
                RafagaA(b, ecos[i], 0.6f, 60f, 1400f - 280f * i, 0.6f - 0.11f * i, 0.025f, 7f, 2602 + i);
            return CerrarGolpeA(b, "CanonCola", 0.85f);
        }

        // Chapa que se asienta: quejidos graves que se deslizan, golpecitos de metal enfriandose y algo de brasa.
        static AudioClip CrujidoDeCarcasa()
        {
            var b = BufferA(1.8f);
            var rng = new System.Random(2701);
            float[] cuando = { 0.02f, 0.55f, 1.05f };
            for (int i = 0; i < cuando.Length; i++)
            {
                float f = Azar(rng, 110f, 190f), dur = Azar(rng, 0.35f, 0.55f);
                QuejidoA(b, cuando[i], dur, f, f * Azar(rng, 0.62f, 0.8f), Azar(rng, 23f, 41f), 0.55f);
                ParcialA(b, cuando[i], 0.4f, f * 4.3f, 9f, 0.12f);
                RafagaA(b, cuando[i] + dur * 0.8f, 0.03f, 600f, 3500f, 0.6f, 0.0005f, 150f, 2710 + i);
            }
            for (int i = 0; i < 14; i++)
            {
                float t = Azar(rng, 0f, 1.7f), g = Azar(rng, 0.08f, 0.35f);
                ParcialA(b, t, 0.05f, Azar(rng, 1400f, 4200f), 90f, g);
                RafagaA(b, t, 0.006f, 2000f, 8000f, g, 0.0003f, 600f, 2720 + i);
            }
            return CerrarGolpeA(b, "CrujidoDeCarcasa", 0.7f);
        }

        // Municion que se cocina: estallidos secundarios irregulares y alguna trazadora que se escapa silbando.
        static AudioClip MunicionEstalla()
        {
            var b = BufferA(1.6f);
            var rng = new System.Random(2801);
            float[] cuando = { 0f, 0.14f, 0.21f, 0.47f, 0.62f, 0.69f, 0.98f, 1.22f };
            for (int i = 0; i < cuando.Length; i++)
            {
                float g = i == 0 ? 1f : Azar(rng, 0.4f, 0.95f);
                RafagaA(b, cuando[i], 0.04f, 700f, 8000f, 0.9f * g, 0.0004f, 120f, 2810 + i);
                RafagaA(b, cuando[i], 0.3f, 40f, 700f, 0.8f * g, 0.004f, 14f, 2830 + i);
                BarridoA(b, cuando[i], 0.18f, Azar(rng, 110f, 170f), 45f, 20f, 0.7f * g);
            }
            BarridoA(b, 0.22f, 0.45f, 2400f, 1100f, 7f, 0.09f);
            BarridoA(b, 0.99f, 0.4f, 1900f, 900f, 8f, 0.07f);
            return CerrarGolpeA(b, "MunicionEstalla", PicoA);
        }

        // Rotor encima: golpe de pala a 11 Hz (22 en el lazo), turbina aguda y el viento del lavado latiendo con las palas.
        static AudioClip RotorCercano()
        {
            var b = BufferA(2f);
            var viento = BufferA(2f);
            SumarRuidoEnLazoA(viento, 200f, 2600f, 0.45f, 2901);
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR;
                float pala = 0.5f + 0.5f * Mathf.Cos(2f * Mathf.PI * 11f * t);
                b[i] += viento[i] * (0.3f + 0.7f * pala * pala);
                b[i] += 0.05f * Mathf.Sin(2f * Mathf.PI * 980f * t) + 0.03f * Mathf.Sin(2f * Mathf.PI * 1470f * t);
                b[i] += 0.18f * Mathf.Sin(2f * Mathf.PI * 33f * t) + 0.08f * Mathf.Sin(2f * Mathf.PI * 66f * t);
            }
            for (int i = 0; i < 22; i++)
            {
                float t = i / 11f;
                float g = i % 2 == 0 ? 1f : 0.85f;
                BarridoA(b, t, 0.07f, 120f, 48f, 40f, 0.9f * g);
                RafagaA(b, t, 0.035f, 100f, 900f, 0.7f * g, 0.003f, 90f, 2910 + i);
            }
            return CerrarLazoA(b, "RotorCercano");
        }

        // Metal raspando: rasgueo agudo irregular + chillido que baja + chispazos.
        static AudioClip ChispasDeRoce()
        {
            var b = BufferA(0.65f);
            var rng = new System.Random(3001);
            var raspado = BufferA(0.65f);
            RafagaA(raspado, 0f, 0.55f, 2200f, 7500f, 0.8f, 0.03f, 3f, 3002);
            float amp = 1f, meta = 1f;
            for (int i = 0; i < raspado.Length; i++)
            {
                if (i % 300 == 0) meta = Azar(rng, 0.15f, 1f);
                amp += (meta - amp) * 0.02f;
                b[i] += raspado[i] * amp;
            }
            QuejidoA(b, 0.02f, 0.5f, 2900f, 2100f, 53f, 0.16f);
            for (int i = 0; i < 28; i++)
                RafagaA(b, Azar(rng, 0f, 0.6f), 0.005f, 3000f, 10000f, Azar(rng, 0.2f, 0.7f), 0.0002f, 700f, 3010 + i);
            return CerrarGolpeA(b, "ChispasDeRoce", 0.65f);
        }

        // ---------------- utilidades de la seccion A ----------------
        static float[] BufferA(float segundos) => new float[(int)(segundos * SR)];

        static float Azar(System.Random rng, float a, float b) => a + (b - a) * (float)rng.NextDouble();

        // Los eventos que pasan el final dan la vuelta en los lazos; en los golpes se cortan (envolver = false).
        static void SumarA(float[] b, int i, float v, bool envolver)
        {
            if (envolver) { i %= b.Length; if (i < 0) i += b.Length; }
            if (i >= 0 && i < b.Length) b[i] += v;
        }

        // Los lazos de A y B duran 2 s y las camas de C, 6 s; ningun golpe dura eso.
        static bool EsLazoA(float[] b) => b.Length == 2 * SR || b.Length == (int)(SegundosDeCama * SR);

        // Ruido de banda [desde, hasta] Hz con ataque lineal y caida exponencial.
        static void RafagaA(float[] b, float ini, float dur, float desde, float hasta, float ganancia, float ataque, float caida, int semilla)
        {
            var rng = new System.Random(semilla);
            int i0 = (int)(ini * SR), n = (int)(dur * SR);
            float a1 = 1f - Mathf.Exp(-2f * Mathf.PI * hasta / SR), a2 = 1f - Mathf.Exp(-2f * Mathf.PI * desde / SR);
            float x = 0f, y = 0f;
            var tramo = new float[n];
            float pico = 0.0001f;
            for (int i = 0; i < n; i++)
            {
                x += a1 * ((float)(rng.NextDouble() * 2.0 - 1.0) - x);
                y += a2 * (x - y);
                tramo[i] = x - y;
                pico = Mathf.Max(pico, Mathf.Abs(tramo[i]));
            }
            bool envolver = EsLazoA(b);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR;
                float env = Mathf.Min(1f, t / Mathf.Max(0.0001f, ataque)) * Mathf.Exp(-caida * t) * Mathf.Min(1f, (n - i) / (0.004f * SR));
                SumarA(b, i0 + i, tramo[i] / pico * env * ganancia, envolver);
            }
        }

        // Seno con barrido de frecuencia (golpes graves, gotas, silbidos).
        static void BarridoA(float[] b, float ini, float dur, float f0, float f1, float caida, float ganancia)
        {
            int i0 = (int)(ini * SR), n = (int)(dur * SR);
            double fase = 0;
            bool envolver = EsLazoA(b);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR;
                fase += 2.0 * System.Math.PI * Mathf.Lerp(f0, f1, (float)i / n) / SR;
                float env = Mathf.Min(1f, t / 0.001f) * Mathf.Exp(-caida * t) * Mathf.Min(1f, (n - i) / (0.004f * SR));
                SumarA(b, i0 + i, (float)System.Math.Sin(fase) * env * ganancia, envolver);
            }
        }

        static void ParcialA(float[] b, float ini, float dur, float f, float caida, float ganancia) => BarridoA(b, ini, dur, f, f, caida, ganancia);

        // Metal que cede o raspa: sierra suave con vibrato aspero.
        static void QuejidoA(float[] b, float ini, float dur, float f0, float f1, float aspereza, float ganancia)
        {
            int i0 = (int)(ini * SR), n = (int)(dur * SR);
            double fase = 0;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR, k = (float)i / n;
                fase += 2.0 * System.Math.PI * Mathf.Lerp(f0, f1, k) * (1f + 0.03f * Mathf.Sin(2f * Mathf.PI * aspereza * t)) / SR;
                float v = (float)(System.Math.Sin(fase) + 0.5 * System.Math.Sin(2 * fase) + 0.33 * System.Math.Sin(3 * fase));
                float am = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * aspereza * 0.5f * t);
                SumarA(b, i0 + i, v * am * Mathf.Sin(Mathf.PI * k) * ganancia * 0.6f, false);
            }
        }

        // Motor diesel de fondo; f y pulso enteros para que el lazo de 2 s cierre.
        static void SumarMotorA(float[] b, float f, float ganancia, float pulso)
        {
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR;
                float am = 1f + 0.15f * Mathf.Sin(2f * Mathf.PI * pulso * t);
                b[i] += ganancia * am * (Mathf.Sin(2f * Mathf.PI * f * t) + 0.55f * Mathf.Sin(4f * Mathf.PI * f * t) + 0.22f * Mathf.Sin(6f * Mathf.PI * f * t));
            }
        }

        // Ruido de banda continuo, fundido de potencia constante entre la cola y la cabeza.
        static void SumarRuidoEnLazoA(float[] b, float desde, float hasta, float ganancia, int semilla)
        {
            var rng = new System.Random(semilla);
            int n = b.Length, f = SR / 5;
            float a1 = 1f - Mathf.Exp(-2f * Mathf.PI * hasta / SR), a2 = 1f - Mathf.Exp(-2f * Mathf.PI * desde / SR);
            float x = 0f, y = 0f, pico = 0.0001f;
            var largo = new float[n + f];
            for (int i = 0; i < largo.Length; i++)
            {
                x += a1 * ((float)(rng.NextDouble() * 2.0 - 1.0) - x);
                y += a2 * (x - y);
                largo[i] = x - y;
                pico = Mathf.Max(pico, Mathf.Abs(largo[i]));
            }
            for (int i = 0; i < n; i++)
            {
                float v = largo[i];
                if (i < f)
                {
                    float k = (float)i / f * Mathf.PI * 0.5f;
                    v = largo[n + i] * Mathf.Cos(k) + largo[i] * Mathf.Sin(k);
                }
                b[i] += v / pico * ganancia;
            }
        }

        // Lazo: quitar la media no rompe la costura, y empezar por el cruce por cero mas quieto tampoco (es circular):
        // asi la primera y la ultima muestra quedan cerca de cero y no hay clic al arrancar ni al cortar el AudioSource.
        static AudioClip CerrarLazoA(float[] b, string nombre)
        {
            double suma = 0;
            for (int i = 0; i < b.Length; i++) suma += b[i];
            float media = (float)(suma / b.Length);
            for (int i = 0; i < b.Length; i++) b[i] -= media;
            int corte = 0;
            float menor = float.MaxValue;
            for (int i = 0; i < b.Length; i++)
            {
                float v = Mathf.Abs(b[i]) + Mathf.Abs(b[(i + b.Length - 1) % b.Length]);
                if (v < menor) { menor = v; corte = i; }
            }
            var girado = new float[b.Length];
            System.Array.Copy(b, corte, girado, 0, b.Length - corte);
            System.Array.Copy(b, 0, girado, b.Length - corte, corte);
            return NormalizarA(girado, nombre, PicoA);
        }

        // Golpe suelto: arranca y termina en cero y queda sin componente continua.
        static AudioClip CerrarGolpeA(float[] b, string nombre, float pico)
        {
            int n = b.Length;
            var w = new float[n];
            double suma = 0, pesos = 0;
            for (int i = 0; i < n; i++)
            {
                w[i] = Mathf.Min(1f, Mathf.Min(i / (0.0005f * SR), (n - 1 - i) / (0.02f * SR)));
                b[i] *= w[i];
                suma += b[i];
                pesos += w[i];
            }
            float media = (float)(suma / pesos);
            for (int i = 0; i < n; i++) b[i] -= media * w[i];
            return NormalizarA(b, nombre, pico);
        }

        static AudioClip NormalizarA(float[] b, string nombre, float pico)
        {
            float max = 0.0001f;
            for (int i = 0; i < b.Length; i++) max = Mathf.Max(max, Mathf.Abs(b[i]));
            float g = pico / max;
            for (int i = 0; i < b.Length; i++) b[i] *= g;
            var clip = AudioClip.Create(nombre, b.Length, 1, SR, false);
            clip.SetData(b, 0);
            return clip;
        }
        // ======================== FIN SECCION A ========================

        // ================================================================
        // SECCION B (P3.15): enemigos nuevos, mortero, lanzallamas, rebotes, trueno, sirena y bengala.
        // Lazos de 2 s (AudioSource en loop): DronZumbido, LanzallamasChorro y MulaMotor. El resto son golpes sueltos
        // (ninguno dura 2 s: las utilidades de la seccion A toman como lazo todo buffer de 2 s).
        // ================================================================
        static AudioClip LoteB(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.DronZumbido: return DronZumbido();
                case SfxKind.DronPitido: return DronPitido();
                case SfxKind.LanzallamasChorro: return LanzallamasChorro();
                case SfxKind.MorteroSalida: return MorteroSalida();
                case SfxKind.MorteroSilbido: return MorteroSilbido();
                case SfxKind.MulaMotor: return MulaMotor();
                case SfxKind.MinaArmada: return MinaArmada();
                case SfxKind.MinaPitido: return MinaPitido();
                case SfxKind.RadioOficial: return RadioOficial();
                case SfxKind.ReboteDeBala: return ReboteDeBala();
                case SfxKind.Trueno: return Trueno();
                case SfxKind.SirenaDeBase: return SirenaDeBase();
                case SfxKind.BengalaSilbido: return BengalaSilbido();
                default: return Provisorio(kind, 320f);
            }
        }

        // Cuatro rotores desafinados (batido) con el aleteo de las palas; frecuencias multiplo de 0,5 Hz para cerrar el lazo.
        static AudioClip DronZumbido()
        {
            var b = BufferA(2f);
            float[] f = { 188f, 196.5f, 203f, 211.5f };
            SumarRuidoEnLazoA(b, 1200f, 5200f, 0.18f, 4101);
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR, am = 0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * 14f * t), v = 0f;
                for (int r = 0; r < f.Length; r++)
                {
                    float w = 2f * Mathf.PI * f[r] * t;
                    v += Mathf.Sin(w) + 0.6f * Mathf.Sin(2f * w) + 0.4f * Mathf.Sin(3f * w) + 0.25f * Mathf.Sin(5f * w);
                }
                b[i] += 0.12f * am * v;
            }
            return CerrarLazoA(b, "DronZumbido");
        }

        static AudioClip DronPitido()
        {
            var b = BufferA(0.35f);
            for (int i = 0; i < 2; i++)
            {
                TonoB(b, i * 0.16f, 0.09f, 2650f, 0.6f);
                TonoB(b, i * 0.16f, 0.09f, 5300f, 0.14f);
            }
            return CerrarGolpeA(b, "DronPitido", 0.6f);
        }

        // Soplido a presion, rugido grave que late y chisporroteo del combustible.
        static AudioClip LanzallamasChorro()
        {
            var b = BufferA(2f);
            var rng = new System.Random(4301);
            SumarRuidoEnLazoA(b, 35f, 260f, 0.9f, 4302);
            SumarRuidoEnLazoA(b, 500f, 2600f, 0.45f, 4303);
            for (int i = 0; i < b.Length; i++) b[i] *= 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * 8.5f * i / SR);
            for (int i = 0; i < 46; i++)
                RafagaA(b, Azar(rng, 0f, 2f), 0.012f, 1500f, 7000f, Azar(rng, 0.15f, 0.55f), 0.0003f, 320f, 4310 + i);
            return CerrarLazoA(b, "LanzallamasChorro");
        }

        // "Tumf" hueco del tubo: golpe grave, soplido y resonancia metalica.
        static AudioClip MorteroSalida()
        {
            var b = BufferA(0.9f);
            BarridoA(b, 0f, 0.35f, 135f, 42f, 11f, 1.0f);
            RafagaA(b, 0f, 0.12f, 150f, 2200f, 0.8f, 0.001f, 38f, 4401);
            RafagaA(b, 0.02f, 0.8f, 60f, 650f, 0.45f, 0.01f, 6f, 4402);
            ParcialA(b, 0.005f, 0.6f, 212f, 9f, 0.35f);
            ParcialA(b, 0.005f, 0.4f, 587f, 13f, 0.14f);
            return CerrarGolpeA(b, "MorteroSalida", PicoA);
        }

        // Aviso de caida: silbido que baja de tono y crece hasta cortarse.
        static AudioClip MorteroSilbido()
        {
            var b = BufferA(1.6f);
            var aire = BufferA(1.6f);
            RafagaA(aire, 0f, 1.6f, 1200f, 4000f, 0.25f, 0.4f, 0f, 4501);
            double fase = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float k = (float)i / b.Length, t = (float)i / SR;
                fase += 2.0 * System.Math.PI * Mathf.Lerp(2100f, 620f, k * k) * (1f + 0.012f * Mathf.Sin(2f * Mathf.PI * 9f * t)) / SR;
                float env = 0.15f + 0.85f * k * k;
                b[i] = env * (float)(System.Math.Sin(fase) + 0.18 * System.Math.Sin(2 * fase)) * 0.7f + aire[i] * env;
            }
            return CerrarGolpeA(b, "MorteroSilbido", 0.7f);
        }

        // Robot de orugas: diesel chico, zumbido electrico del mando y eslabones livianos.
        static AudioClip MulaMotor()
        {
            var b = BufferA(2f);
            var rng = new System.Random(4601);
            SumarMotorA(b, 58f, 0.3f, 9f);
            SumarRuidoEnLazoA(b, 200f, 1500f, 0.16f, 4602);
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR, am = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * 3f * t);
                b[i] += am * (0.07f * Mathf.Sin(2f * Mathf.PI * 440f * t) + 0.04f * Mathf.Sin(2f * Mathf.PI * 880f * t));
            }
            for (int i = 0; i < 24; i++)
            {
                float t = i / 12f + Azar(rng, -0.008f, 0.008f);
                RafagaA(b, t, 0.018f, 1200f, 5000f, Azar(rng, 0.25f, 0.45f), 0.0005f, 220f, 4610 + i);
                ParcialA(b, t, 0.04f, Azar(rng, 1300f, 1500f), 110f, 0.12f);
            }
            return CerrarLazoA(b, "MulaMotor");
        }

        // Dos clics del seguro y un tono que sube: la mina queda activa.
        static AudioClip MinaArmada()
        {
            var b = BufferA(0.55f);
            RafagaA(b, 0f, 0.02f, 1500f, 8000f, 0.7f, 0.0003f, 250f, 4701);
            ParcialA(b, 0f, 0.06f, 1150f, 70f, 0.3f);
            RafagaA(b, 0.11f, 0.03f, 700f, 5000f, 0.9f, 0.0003f, 160f, 4702);
            ParcialA(b, 0.11f, 0.09f, 620f, 45f, 0.4f);
            BarridoA(b, 0.22f, 0.3f, 700f, 1900f, 4f, 0.35f);
            return CerrarGolpeA(b, "MinaArmada", 0.65f);
        }

        static AudioClip MinaPitido()
        {
            var b = BufferA(0.18f);
            TonoB(b, 0.005f, 0.12f, 1850f, 0.6f);
            TonoB(b, 0.005f, 0.12f, 3700f, 0.12f);
            return CerrarGolpeA(b, "MinaPitido", 0.55f);
        }

        // Estatica de apertura, silabas ininteligibles por la banda angosta de la radio y pitido de cierre.
        static AudioClip RadioOficial()
        {
            var b = BufferA(1.5f);
            var rng = new System.Random(4901);
            RafagaA(b, 0f, 0.09f, 900f, 3500f, 0.6f, 0.002f, 14f, 4902);
            RafagaA(b, 0f, 1.45f, 600f, 3000f, 0.07f, 0.01f, 0f, 4903);
            float t = 0.12f;
            while (t < 1.15f)
            {
                float dur = Azar(rng, 0.07f, 0.14f), f0 = Azar(rng, 105f, 165f), formante = Azar(rng, 500f, 1900f);
                int i0 = (int)(t * SR), n = (int)(dur * SR);
                double fase = 0;
                for (int i = 0; i < n; i++)
                {
                    fase += 2.0 * System.Math.PI * f0 / SR;
                    float v = 0f;
                    for (int a = 3; a <= 16; a++)
                    {
                        float d = (a * f0 - formante) / 350f;
                        v += (float)System.Math.Sin(a * fase) * (0.12f + Mathf.Exp(-d * d));
                    }
                    SumarA(b, i0 + i, Mathf.Clamp(v * 0.35f, -0.6f, 0.6f) * Mathf.Sin(Mathf.PI * i / n), false);
                }
                t += dur + Azar(rng, 0.015f, 0.07f);
            }
            RafagaA(b, 1.2f, 0.07f, 900f, 3500f, 0.45f, 0.002f, 20f, 4904);
            TonoB(b, 1.3f, 0.1f, 1250f, 0.3f);
            return CerrarGolpeA(b, "RadioOficial", 0.7f);
        }

        // Chasquido contra metal o piedra y el silbido del proyectil deformado que se aleja.
        static AudioClip ReboteDeBala()
        {
            var b = BufferA(0.6f);
            RafagaA(b, 0f, 0.02f, 1800f, 9000f, 0.9f, 0.0002f, 260f, 5001);
            ParcialA(b, 0f, 0.1f, 2350f, 45f, 0.3f);
            double fase = 0;
            int i0 = (int)(0.008f * SR), n = (int)(0.55f * SR);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR, k = (float)i / n;
                fase += 2.0 * System.Math.PI * Mathf.Lerp(3900f, 1100f, Mathf.Sqrt(k)) * (1f + 0.05f * Mathf.Sin(2f * Mathf.PI * 31f * t)) / SR;
                SumarA(b, i0 + i, (float)System.Math.Sin(fase) * Mathf.Exp(-5f * t) * Mathf.Min(1f, t / 0.004f) * 0.45f, false);
            }
            return CerrarGolpeA(b, "ReboteDeBala", 0.7f);
        }

        // Latigazo del rayo y trueno que rueda en oleadas.
        static AudioClip Trueno()
        {
            var b = BufferA(3.8f);
            var rng = new System.Random(5101);
            RafagaA(b, 0f, 0.25f, 500f, 7000f, 0.7f, 0.001f, 18f, 5102);
            RafagaA(b, 0.07f, 0.3f, 300f, 4000f, 0.55f, 0.001f, 15f, 5103);
            RafagaA(b, 0.05f, 3.7f, 22f, 190f, 0.9f, 0.08f, 0.9f, 5104);
            BarridoA(b, 0.1f, 2f, 55f, 28f, 1.6f, 0.4f);
            for (int i = 0; i < 6; i++)
                RafagaA(b, 0.35f + i * 0.45f + Azar(rng, -0.1f, 0.1f), 0.8f, 30f, 520f - 55f * i, 0.7f - 0.08f * i, 0.12f, 4.5f, 5110 + i);
            return CerrarGolpeA(b, "Trueno", PicoA);
        }

        // Sirena mecanica: dos subidas y bajadas completas, con el soplido del rotor.
        static AudioClip SirenaDeBase()
        {
            var b = BufferA(4f);
            double fase = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR;
                float giro = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * t / 2f);
                fase += 2.0 * System.Math.PI * Mathf.Lerp(320f, 720f, giro) / SR;
                float v = (float)(System.Math.Sin(fase) + 0.45 * System.Math.Sin(2 * fase) + 0.3 * System.Math.Sin(3 * fase) + 0.12 * System.Math.Sin(5 * fase));
                b[i] = v * (0.25f + 0.25f * giro) * Mathf.Min(1f, Mathf.Min(t / 0.15f, (4f - t) / 0.5f));
            }
            RafagaA(b, 0f, 4f, 300f, 1600f, 0.05f, 0.2f, 0f, 5201);
            return CerrarGolpeA(b, "SirenaDeBase", 0.8f);
        }

        // Estampido chico, subida silbante y chisporroteo del magnesio.
        static AudioClip BengalaSilbido()
        {
            var b = BufferA(1.4f);
            var rng = new System.Random(5301);
            BarridoA(b, 0f, 0.12f, 190f, 70f, 30f, 0.7f);
            RafagaA(b, 0f, 0.08f, 500f, 4000f, 0.6f, 0.0005f, 55f, 5302);
            RafagaA(b, 0.03f, 1.3f, 2000f, 6500f, 0.35f, 0.15f, 1.6f, 5303);
            BarridoA(b, 0.04f, 1.1f, 850f, 2300f, 1.5f, 0.28f);
            for (int i = 0; i < 24; i++)
                RafagaA(b, Azar(rng, 0.2f, 1.35f), 0.006f, 2500f, 9000f, Azar(rng, 0.1f, 0.35f), 0.0002f, 600f, 5310 + i);
            return CerrarGolpeA(b, "BengalaSilbido", 0.7f);
        }

        // Pitido electronico de nivel parejo, con rampas de 3 ms para que no haga clic.
        static void TonoB(float[] b, float ini, float dur, float f, float ganancia)
        {
            int i0 = (int)(ini * SR), n = (int)(dur * SR);
            for (int i = 0; i < n; i++)
            {
                float rampa = Mathf.Min(1f, Mathf.Min(i, n - i) / (0.003f * SR));
                SumarA(b, i0 + i, Mathf.Sin(2f * Mathf.PI * f * i / SR) * rampa * ganancia, false);
            }
        }
        // ======================== FIN SECCION B ========================

        // ================================================================
        // SECCION C (P4.11): camas de ambiente por bioma (lazos de 6 s), vapor, voladura del puente y alarma industrial.
        // ================================================================
        public const float SegundosDeCama = 6f;

        static AudioClip LoteC(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.AmbienteBosqueLluvia: return BosqueConLluvia();
                case SfxKind.AmbienteIndustria: return Industria();
                case SfxKind.AmbienteValleViento: return ValleConViento();
                case SfxKind.VaporFuga: return VaporQueEscapa();
                case SfxKind.VoladuraPuente: return VoladuraDelPuente();
                case SfxKind.AlarmaIndustrial: return Alarma();
                default: return Provisorio(kind, 120f);
            }
        }

        // Lluvia pareja, gotones en las hojas y un trueno muy lejano.
        static AudioClip BosqueConLluvia()
        {
            var b = BufferA(SegundosDeCama);
            var rng = new System.Random(5101);
            SumarRuidoEnLazoA(b, 900f, 6500f, 0.35f, 5102);
            SumarRuidoEnLazoA(b, 120f, 700f, 0.2f, 5103);
            for (int i = 0; i < 220; i++)
            {
                float t = Azar(rng, 0f, SegundosDeCama), f = Azar(rng, 900f, 3200f);
                BarridoA(b, t, 0.018f, f, f * 0.6f, 160f, Azar(rng, 0.03f, 0.16f));
            }
            RafagaA(b, 2.6f, 2.4f, 25f, 130f, 0.3f, 0.5f, 1.4f, 5104);
            return CerrarLazoA(b, "AmbienteBosqueLluvia");
        }

        // Zumbido de transformadores, maquinaria que golpea acompasada y soplidos de valvula.
        static AudioClip Industria()
        {
            var b = BufferA(SegundosDeCama);
            var rng = new System.Random(5201);
            SumarRuidoEnLazoA(b, 40f, 320f, 0.3f, 5202);
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR;   // frecuencias con ciclos enteros en 6 s
                float am = 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * 0.5f * t);
                b[i] += am * (0.14f * Mathf.Sin(2f * Mathf.PI * 50f * t) + 0.09f * Mathf.Sin(2f * Mathf.PI * 100f * t) + 0.04f * Mathf.Sin(2f * Mathf.PI * 150f * t));
            }
            for (int i = 0; i < 8; i++)
            {
                float t = i * 0.75f;
                BarridoA(b, t, 0.2f, 110f, 55f, 16f, i % 2 == 0 ? 0.3f : 0.18f);
                ParcialA(b, t + 0.01f, 0.5f, Azar(rng, 380f, 420f), 9f, 0.05f);
            }
            RafagaA(b, 1.9f, 0.9f, 1800f, 6000f, 0.14f, 0.15f, 3f, 5203);
            RafagaA(b, 4.4f, 0.6f, 2200f, 7000f, 0.1f, 0.1f, 4f, 5204);
            ParcialA(b, 3.2f, 1.2f, 1240f, 3.5f, 0.03f);
            return CerrarLazoA(b, "AmbienteIndustria");
        }

        // Viento en rafagas lentas, silbido entre rocas y artilleria lejana.
        static AudioClip ValleConViento()
        {
            var b = BufferA(SegundosDeCama);
            var viento = BufferA(SegundosDeCama);
            SumarRuidoEnLazoA(viento, 120f, 900f, 0.6f, 5301);
            var silbido = BufferA(SegundosDeCama);
            SumarRuidoEnLazoA(silbido, 700f, 1100f, 0.18f, 5302);
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR;
                float rafaga = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * t / SegundosDeCama);
                float alta = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 2f * t / SegundosDeCama + 1.7f);
                b[i] += viento[i] * rafaga + silbido[i] * alta * alta;
            }
            float[] cuando = { 1.1f, 1.45f, 4.2f };
            for (int i = 0; i < cuando.Length; i++)
            {
                RafagaA(b, cuando[i], 0.9f, 25f, 120f, 0.35f, 0.02f, 4f, 5310 + i);
                BarridoA(b, cuando[i], 0.5f, 55f, 32f, 7f, 0.2f);
            }
            return CerrarLazoA(b, "AmbienteValleViento");
        }

        static AudioClip VaporQueEscapa()
        {
            var b = BufferA(1.5f);
            RafagaA(b, 0f, 1.5f, 2200f, 8500f, 0.8f, 0.04f, 1.6f, 5401);
            RafagaA(b, 0f, 0.6f, 500f, 2500f, 0.45f, 0.01f, 5f, 5402);
            ParcialA(b, 0.02f, 1.2f, 2900f, 2.5f, 0.05f);
            return CerrarGolpeA(b, "VaporFuga", 0.6f);
        }

        // Tres cargas seguidas, hormigon que se parte, hierro que cede y escombros al agua.
        static AudioClip VoladuraDelPuente()
        {
            var b = BufferA(4.5f);
            var rng = new System.Random(5501);
            float[] cargas = { 0f, 0.28f, 0.66f };
            for (int i = 0; i < cargas.Length; i++)
            {
                RafagaA(b, cargas[i], 0.06f, 500f, 7000f, 0.9f, 0.0005f, 70f, 5510 + i);
                RafagaA(b, cargas[i], 1.4f, 30f, 500f, 1f, 0.006f, 3.5f, 5520 + i);
                BarridoA(b, cargas[i], 0.8f, 90f, 28f, 5f, 0.9f);
            }
            QuejidoA(b, 1.0f, 1.4f, 190f, 70f, 17f, 0.4f);
            QuejidoA(b, 1.7f, 1.1f, 320f, 110f, 29f, 0.25f);
            for (int i = 0; i < 40; i++)
                RafagaA(b, Azar(rng, 0.9f, 3.4f), 0.07f, 200f, 2600f, Azar(rng, 0.15f, 0.5f), 0.001f, 45f, 5530 + i);
            RafagaA(b, 2.3f, 2f, 300f, 3500f, 0.45f, 0.2f, 2.2f, 5590);
            return CerrarGolpeA(b, "VoladuraPuente", PicoA);
        }

        // Bocina de planta: dos tonos asperos que alternan.
        static AudioClip Alarma()
        {
            var b = BufferA(2.4f);
            for (int i = 0; i < 4; i++)
            {
                float t = i * 0.6f, f = i % 2 == 0 ? 620f : 466f;
                TonoB(b, t, 0.52f, f, 0.45f);
                TonoB(b, t, 0.52f, f * 2.01f, 0.2f);
                TonoB(b, t, 0.52f, f * 3.02f, 0.11f);
            }
            return CerrarGolpeA(b, "AlarmaIndustrial", 0.7f);
        }
        // ======================== FIN SECCION C ========================

        // ================================================================
        // SECCION D (P5.10): avisos de Dominio. Ninguno dura 2 s (las utilidades de la seccion A toman eso como lazo).
        // ================================================================
        static AudioClip LoteD(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.BanderaCapturada: return BanderaCapturada();
                case SfxKind.BanderaPerdida: return BanderaPerdida();
                case SfxKind.CompraHecha: return CompraHecha();
                case SfxKind.CompraRechazada: return CompraRechazada();
                case SfxKind.IngresoDeCreditos: return IngresoDeCreditos();
                case SfxKind.RefuerzoLlegando: return RefuerzoLlegando();
                case SfxKind.VictoriaDominio: return VictoriaDominio();
                default: return Provisorio(kind, 520f);
            }
        }

        // Nota de corneta: fundamental y tres armonicos.
        static void CornetaD(float[] b, float ini, float dur, float f, float ganancia)
        {
            int i0 = (int)(ini * SR), n = (int)(dur * SR);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SR, w = 2f * Mathf.PI * f * t;
                float env = Mathf.Min(1f, t / 0.012f) * Mathf.Min(1f, (n - i) / (0.05f * SR)) * (1f - 0.35f * i / n);
                float v = Mathf.Sin(w) + 0.5f * Mathf.Sin(2f * w) + 0.3f * Mathf.Sin(3f * w) + 0.15f * Mathf.Sin(4f * w);
                SumarA(b, i0 + i, v * env * ganancia * 0.5f, false);
            }
        }

        // Tres notas que suben y el pano de la bandera que flamea.
        static AudioClip BanderaCapturada()
        {
            var b = BufferA(0.95f);
            CornetaD(b, 0f, 0.16f, 392f, 0.6f);
            CornetaD(b, 0.15f, 0.16f, 523.25f, 0.65f);
            CornetaD(b, 0.3f, 0.55f, 659.25f, 0.7f);
            RafagaA(b, 0.3f, 0.4f, 200f, 1600f, 0.15f, 0.05f, 6f, 6001);
            return CerrarGolpeA(b, "BanderaCapturada", 0.75f);
        }

        // Dos notas que caen y un golpe sordo.
        static AudioClip BanderaPerdida()
        {
            var b = BufferA(1.1f);
            CornetaD(b, 0f, 0.3f, 349.23f, 0.65f);
            CornetaD(b, 0.3f, 0.7f, 246.94f, 0.7f);
            BarridoA(b, 0.3f, 0.5f, 110f, 45f, 8f, 0.5f);
            return CerrarGolpeA(b, "BanderaPerdida", 0.75f);
        }

        // Sello de caja y campanilla.
        static AudioClip CompraHecha()
        {
            var b = BufferA(0.5f);
            RafagaA(b, 0f, 0.03f, 800f, 6000f, 0.6f, 0.0004f, 130f, 6101);
            BarridoA(b, 0f, 0.07f, 190f, 90f, 40f, 0.5f);
            ParcialA(b, 0.07f, 0.4f, 1318.5f, 10f, 0.4f);
            ParcialA(b, 0.14f, 0.34f, 1760f, 11f, 0.35f);
            return CerrarGolpeA(b, "CompraHecha", 0.6f);
        }

        // Dos zumbidos graves.
        static AudioClip CompraRechazada()
        {
            var b = BufferA(0.36f);
            for (int i = 0; i < 2; i++)
            {
                TonoB(b, i * 0.17f, 0.13f, 155f, 0.6f);
                TonoB(b, i * 0.17f, 0.13f, 465f, 0.2f);
                TonoB(b, i * 0.17f, 0.13f, 775f, 0.1f);
            }
            return CerrarGolpeA(b, "CompraRechazada", 0.6f);
        }

        // Dos monedas cortas: suena cada 5 s, tiene que ser discreto.
        static AudioClip IngresoDeCreditos()
        {
            var b = BufferA(0.28f);
            ParcialA(b, 0f, 0.14f, 2093f, 28f, 0.5f);
            ParcialA(b, 0.07f, 0.2f, 2637f, 24f, 0.5f);
            ParcialA(b, 0.07f, 0.1f, 5274f, 50f, 0.12f);
            return CerrarGolpeA(b, "IngresoDeCreditos", 0.4f);
        }

        // Avion que pasa (ruido grave que crece y se va) y apertura del paracaidas.
        static AudioClip RefuerzoLlegando()
        {
            var b = BufferA(1.8f);
            var motor = BufferA(1.8f);
            RafagaA(motor, 0f, 1.8f, 60f, 500f, 0.9f, 0.01f, 0f, 6201);
            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SR, k = (float)i / b.Length;
                float env = Mathf.Sin(Mathf.PI * k);
                b[i] = env * (motor[i] * 0.6f + 0.3f * Mathf.Sin(2f * Mathf.PI * 92f * t) + 0.2f * Mathf.Sin(2f * Mathf.PI * 138f * t));
            }
            RafagaA(b, 0.95f, 0.25f, 300f, 2800f, 0.6f, 0.01f, 16f, 6202);
            return CerrarGolpeA(b, "RefuerzoLlegando", 0.7f);
        }

        // Fanfarria corta con redoble.
        static AudioClip VictoriaDominio()
        {
            var b = BufferA(2.4f);
            float[] cuando = { 0f, 0.2f, 0.4f, 0.6f, 0.95f, 1.15f };
            float[] nota = { 392f, 523.25f, 659.25f, 783.99f, 659.25f, 783.99f };
            for (int i = 0; i < cuando.Length; i++) CornetaD(b, cuando[i], i == cuando.Length - 1 ? 1.2f : 0.3f, nota[i], 0.6f);
            CornetaD(b, 1.15f, 1.2f, 523.25f, 0.4f);
            CornetaD(b, 1.15f, 1.2f, 261.63f, 0.4f);
            for (int i = 0; i < 18; i++) RafagaA(b, i * 0.062f, 0.05f, 150f, 3500f, 0.12f + 0.012f * i, 0.001f, 60f, 6301 + i);
            BarridoA(b, 1.15f, 0.6f, 130f, 55f, 6f, 0.5f);
            return CerrarGolpeA(b, "VictoriaDominio", 0.85f);
        }
        // ======================== FIN SECCION D ========================

        static AudioClip Provisorio(SfxKind kind, float baseHz)
        {
            int n = SR / 5;
            float hz = baseHz + 7f * ((int)kind - (int)SfxKind.OrugaBarro);
            var datos = new float[n];
            for (int i = 0; i < n; i++)
            {
                float k = (float)i / n;
                datos[i] = Mathf.Sin(2f * Mathf.PI * hz * i / SR) * Mathf.Sin(Mathf.PI * k) * 0.25f;
            }
            var clip = AudioClip.Create(kind.ToString(), n, 1, SR, false);
            clip.SetData(datos, 0);
            return clip;
        }
    }
}
