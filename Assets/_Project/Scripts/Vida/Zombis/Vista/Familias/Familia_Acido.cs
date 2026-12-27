using UnityEngine;

namespace SP.Vida.Plaga
{
    // Acido: verdes enfermos. Cada tipo lleva a la vista de donde sale el acido.
    public static class VistaAcido
    {
        static readonly Color Piel = new Color(0.45f, 0.55f, 0.28f), Ropa = new Color(0.22f, 0.24f, 0.14f), Acido = new Color(0.55f, 1f, 0.1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 2: return Vomitador(f, padre);
                case 3: return SangreViva(f, padre);
                case 4: return Mortero(f, padre);
                case 5: return Babosa(f, padre);
                default:
                {
                    // Escupidor: buche enorme colgando bajo la mandibula y joroba de saco.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa);
                    c.Estilo = EstiloDeGolpe.Escupir;
                    var saco = c.Senal(c.Cuello, CuerpoPlaga.Esfera(c.RadioCabeza * 1.25f), Acido, new Vector3(0f, -c.RadioCabeza * 0.4f, c.RadioCabeza * 1.0f));
                    c.Pieza(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 2.1f), c.Piel, new Vector3(0f, c.LargoTorso * 0.3f, -c.Grosor * 1.6f));
                    for (int i = 0; i < 3; i++)
                        c.Senal(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 0.5f), Acido, new Vector3((i - 1) * c.Grosor * 1.4f, c.LargoTorso * (0.5f - 0.08f * (i % 2)), -c.Grosor * 2.9f));
                    c.ClipPropioFn = (b, t) => { float g = Mathf.Max(0f, Mathf.Sin(t * 3f)); CuerpoPlaga.Girar(b.Cabeza, -25f * g); CuerpoPlaga.Girar(b.Pecho, 10f * g); saco.transform.localScale = Vector3.one * (1f + 0.45f * Mathf.Sin(t * 6f) * Mathf.Sin(t * 6f)); };
                    return c;
                }
            }
        }

        // Cuanto dura el chorro del Vomitador (lo usa tambien su ataque).
        public const float SegundosDeChorro = 2.2f;

        // 2: bajo y ancho, panza de bolsa que se agarra con las manos y la boca abierta en embudo.
        static CuerpoPlaga Vomitador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.3f);
            c.Estilo = EstiloDeGolpe.Escupir; c.BrazosAlFrente = false;
            float r = c.RadioCabeza;
            var labio = c.Oscuro;
            var morro = c.Hueso(c.Cabeza, "Embudo", new Vector3(0f, r * 0.35f, r * 0.55f));
            c.Pieza(morro, CuerpoPlaga.Cono(r * 0.55f, r * 1.5f, r * 1.9f, 10), c.Piel, new Vector3(0f, 0f, r * 0.95f), new Vector3(90f, 0f, 0f));
            c.Pieza(morro, CuerpoPlaga.Aro(r * 1.48f, r * 0.3f), labio, new Vector3(0f, 0f, r * 1.9f), new Vector3(90f, 0f, 0f));
            var garganta = c.Senal(morro, CuerpoPlaga.Esfera(r * 0.95f), Acido, new Vector3(0f, 0f, r * 1.55f), null, new Vector3(1f, 1f, 0.5f));
            for (int i = 0; i < 5; i++)
            {
                float a = (i - 2) * 0.55f;
                c.Pieza(morro, CuerpoPlaga.Cono(r * 0.14f, 0.01f, r * 0.6f, 5), c.Hueso_, new Vector3(Mathf.Sin(a) * r * 1.3f, -Mathf.Cos(a) * r * 1.3f, r * 2f));
            }
            var panza = c.Hueso(c.Columna, "Panza", new Vector3(0f, c.LargoTorso * 0.12f, c.Grosor * 0.9f));
            float rp = c.AnchoCadera * 0.72f;
            c.Pieza(panza, CuerpoPlaga.Esfera(rp), c.Piel, new Vector3(0f, -rp * 0.15f, rp * 0.45f), null, new Vector3(1.15f, 1f, 1f));
            for (int i = 0; i < 4; i++)
                c.Senal(panza, CuerpoPlaga.Esfera(rp * (0.2f + 0.05f * (i % 2))), Acido, new Vector3((i - 1.5f) * rp * 0.5f, -rp * (0.05f + 0.35f * (i % 2)), rp * (1.28f - 0.08f * Mathf.Abs(i - 1.5f))));
            // Baba que cuelga del embudo.
            var baba = c.Hueso(morro, "Baba", new Vector3(0f, -r * 1.4f, r * 1.8f));
            c.Senal(baba, CuerpoPlaga.Cono(0.015f, r * 0.2f, r * 1.4f, 5), Acido, new Vector3(0f, -r * 0.7f, 0f));

            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip != Vida.Clips.Atacar) { CuerpoPlaga.Girar(baba, Mathf.Sin(t * 4f) * 16f, 0f, Mathf.Sin(t * 3.1f) * 12f); return; }
                float carga = Mathf.Clamp01(t / b.Aviso);
                // La base vuelve sola a la pose en 0,67 s: aca se sostiene la arcada mientras dura el chorro.
                float golpe = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                float base_ = golpe * (1f - CuerpoPlaga.Suave(Mathf.Clamp01((t - b.Aviso - CuerpoPlaga.SegundosDeGolpe) / CuerpoPlaga.SegundosDeRecuperacion)));
                float sosten = golpe * (1f - Mathf.Clamp01((t - b.Aviso - SegundosDeChorro) / 0.3f));
                float extra = sosten - base_, temblor = Mathf.Sin(t * 34f) * sosten;
                CuerpoPlaga.Girar(b.Columna, 19f * extra); CuerpoPlaga.Girar(b.Pecho, 13f * extra + temblor * 3f);
                CuerpoPlaga.Girar(b.Cabeza, 22f * extra + temblor * 4f, temblor * 3f);
                morro.localScale = Vector3.one * (1f + 0.35f * sosten + 0.1f * temblor);
                panza.localScale = Vector3.one * (1f + 0.3f * carga * (1f - golpe) - 0.25f * Mathf.Clamp01((t - b.Aviso) / SegundosDeChorro) * sosten);
                garganta.transform.localScale = new Vector3(1f, 1f, 0.5f) * (1f + 0.3f * sosten * Mathf.Abs(temblor));
            });
            // Arcadas: se dobla de a poco agarrandose la panza, tiene tres espasmos y sacude la cabeza de lado a lado.
            c.ClipPropioFn = (b, t) =>
            {
                float u = Mathf.Repeat(t / 2.4f, 1f);
                float dobla = u < 0.6f ? CuerpoPlaga.Suave(u / 0.6f) : 1f - CuerpoPlaga.Suave((u - 0.6f) / 0.4f);
                float espasmo = u > 0.3f && u < 0.75f ? Mathf.Abs(Mathf.Sin((u - 0.3f) / 0.45f * Mathf.PI * 3f)) : 0f;
                CuerpoPlaga.Girar(b.Columna, 24f * dobla, 14f * Mathf.Sin(u * Mathf.PI * 2f), 0f);
                CuerpoPlaga.Girar(b.Pecho, 10f * dobla + 14f * espasmo);
                CuerpoPlaga.Girar(b.Cuello, -18f * espasmo);
                CuerpoPlaga.Girar(b.Cabeza, 10f * dobla, 45f * Mathf.Sin(u * Mathf.PI * 4f) * (1f - espasmo), 12f * espasmo);
                var bb = (CuerpoPlagaBipedo)b;
                for (int i = 0; i < 2; i++) { float lado = i == 0 ? -1f : 1f; CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -30f - 8f * espasmo, 0f, -lado * 6f); CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -70f + 20f * espasmo); }
                panza.localScale = Vector3.one * (1f + 0.22f * espasmo);
            };
            return c;
        }

        // 3: flaco y largo, con ampollas de sangre a presion (una enorme en un hombro) y arterias que salen de la espalda y vuelven.
        static CuerpoPlaga SangreViva(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.65f);
            c.Estilo = EstiloDeGolpe.Estallar; c.BrazosAlFrente = false;
            var sangre = new Color(0.85f, 0.05f, 0.22f);
            var vena = c.Color_("vena", new Color(0.4f, 0.02f, 0.1f), 0.75f);
            float a = c.Alto, hombro = c.AnchoHombros * 0.5f;
            var ampollas = new Transform[4];
            Transform Ampolla(int i, Transform hueso, Vector3 pos, float radio)
            {
                var n = c.Hueso(hueso, "Ampolla" + i, pos);
                c.Senal(n, CuerpoPlaga.Esfera(radio), sangre, Vector3.zero);
                for (int k = 0; k < 5; k++)
                {
                    float g = k * 1.2566f;
                    c.Pieza(n, CuerpoPlaga.Esfera(radio * 0.3f), vena, new Vector3(Mathf.Cos(g) * radio * 0.85f, Mathf.Sin(g) * radio * 0.85f, (k % 2 == 0 ? 0.45f : -0.45f) * radio));
                }
                return ampollas[i] = n;
            }
            Ampolla(0, c.Pecho, new Vector3(-hombro - a * 0.07f, c.LargoTorso * 0.55f, 0f), a * 0.15f);
            Ampolla(1, c.Brazos[1].Rodilla, new Vector3(a * 0.02f, -c.LargoBrazo * 0.33f, 0f), a * 0.085f);
            Ampolla(2, c.Pecho, new Vector3(a * 0.03f, c.LargoTorso * 0.2f, c.Grosor * 1.5f), a * 0.06f);
            Ampolla(3, c.Patas[0].Cadera, new Vector3(-a * 0.05f, -c.LargoPierna * 0.2f, 0f), a * 0.06f);
            var arco = c.Hueso(c.Pecho, "Arteria0", new Vector3(a * 0.04f, c.LargoTorso * 0.55f, -c.Grosor * 1.2f));
            c.Pieza(arco, CuerpoPlaga.Aro(a * 0.19f, a * 0.035f), vena, new Vector3(0f, a * 0.1f, 0f), new Vector3(90f, 0f, 0f));
            var arco2 = c.Hueso(c.Pecho, "Arteria1", new Vector3(hombro, c.LargoTorso * 0.4f, -c.Grosor));
            c.Pieza(arco2, CuerpoPlaga.Aro(a * 0.14f, a * 0.03f), vena, new Vector3(a * 0.04f, 0f, -a * 0.09f), new Vector3(0f, 0f, 90f));

            // Latido: las bolsas se inflan con cada golpe de sangre, tambien durante la carga.
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) return;
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                float reventon = clip == Vida.Clips.Atacar ? Mathf.Clamp01((t - b.Aviso) / 0.12f) : 0f;
                for (int i = 0; i < ampollas.Length; i++)
                {
                    float late = Latido(t * (1f + 2.2f * carga) - i * 0.09f);
                    ampollas[i].localScale = Vector3.one * ((1f + 0.18f * late + 0.55f * carga) * (1f - 0.65f * reventon));
                }
                arco.localScale = arco2.localScale = Vector3.one * (1f + 0.1f * Latido(t * (1f + 2.2f * carga)));
            });
            // Latir: cada latido lo sacude de costado; se rasca el cuello con una mano y la otra le salta hacia afuera.
            c.ClipPropioFn = (b, t) =>
            {
                float late = Latido(t), rasca = Mathf.Sin(t * 15f);
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, -13f * late);
                CuerpoPlaga.Girar(b.Pecho, -8f * late, 20f * late, 0f);
                CuerpoPlaga.Girar(b.Cabeza, 6f * rasca, -35f, 30f * late);
                var bb = (CuerpoPlagaBipedo)b;
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -20f, 0f, -75f * late);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -55f, 0f, -38f); CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -110f + 14f * rasca);
            };
            return c;
        }

        // Latido doble (lub-dub), periodo 1,2 s.
        static float Latido(float t)
        {
            float u = Mathf.Repeat(t / 1.2f, 1f);
            float P(float centro, float ancho) { float d = (u - centro) / ancho; return Mathf.Exp(-d * d); }
            return P(0.18f, 0.07f) + 0.7f * P(0.42f, 0.07f);
        }

        // 4: cuadrupedo rechoncho que carga un canon de carne apuntando al cielo, con sacos de municion en las ancas.
        static CuerpoPlaga Mortero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.15f);
            c.Estilo = EstiloDeGolpe.Pisoton;
            float a = c.Alto;
            var cuero = c.Color_("mortero", new Color(0.34f, 0.3f, 0.16f), 0.45f);
            var canon = c.Hueso(c.Columna, "Canon", new Vector3(0f, c.Grosor * 0.9f, c.Lomo * 0.25f), new Vector3(28f, 0f, 0f));
            var tubo = new GameObject("Tubo").transform; tubo.SetParent(canon, false);
            c.Pieza(tubo, CuerpoPlaga.Cono(a * 0.2f, a * 0.155f, a * 0.8f, 12), cuero, new Vector3(0f, a * 0.4f, 0f));
            for (int i = 0; i < 3; i++) c.Pieza(tubo, CuerpoPlaga.Aro(a * (0.195f - i * 0.012f), a * 0.045f), c.Hueso_, new Vector3(0f, a * (0.15f + 0.22f * i), 0f));
            c.Pieza(tubo, CuerpoPlaga.Aro(a * 0.19f, a * 0.08f), c.Oscuro, new Vector3(0f, a * 0.81f, 0f));
            var carga = c.Senal(tubo, CuerpoPlaga.Esfera(a * 0.13f), Acido, new Vector3(0f, a * 0.8f, 0f));
            var sacos = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                sacos[i] = c.Hueso(c.Cadera, "Saco" + i, new Vector3(lado * c.Ancho * 0.55f, c.Grosor * 0.9f, -a * 0.03f));
                c.Senal(sacos[i], CuerpoPlaga.Esfera(a * 0.13f), Acido, Vector3.zero);
                c.Pieza(c.Columna, CuerpoPlaga.Cono(a * 0.04f, a * 0.03f, c.Lomo * 0.6f), cuero, new Vector3(lado * c.Ancho * 0.36f, c.Grosor * 1.25f, c.Lomo * 0.02f), new Vector3(75f, lado * -18f, 0f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Atacar)
                {
                    float k = Mathf.Clamp01(t / b.Aviso), tiro = Mathf.Clamp01((t - b.Aviso) / 0.08f), vuelve = Mathf.Clamp01((t - b.Aviso - 0.08f) / 0.55f);
                    float retroceso = tiro * (1f - CuerpoPlaga.Suave(vuelve));
                    CuerpoPlaga.Girar(canon, -18f * k * (1f - tiro));
                    tubo.localPosition = new Vector3(0f, -a * 0.22f * retroceso, 0f);
                    tubo.localScale = new Vector3(1f + 0.25f * retroceso, 1f - 0.12f * retroceso, 1f + 0.25f * retroceso);
                    carga.transform.localScale = Vector3.one * (tiro > 0f ? 0.3f + 0.7f * vuelve : 1f + 0.5f * k);
                    for (int i = 0; i < 2; i++) sacos[i].localScale = Vector3.one * (1f - 0.35f * k * (1f - vuelve));
                }
                else if (clip != Vida.Clips.Morir)
                    for (int i = 0; i < 2; i++) sacos[i].localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(t * 3f + i * 3.14f));
            });
            // Cebar: patalea alternando las manos para afirmarse, baja la cabeza y bombea bilis de los sacos al canon.
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCuadrupedo)b;
                float u = Mathf.Sin(t * 5.2f);
                for (int i = 0; i < 2; i++)
                {
                    float sube = Mathf.Max(0f, i == 0 ? u : -u);
                    CuerpoPlaga.Girar(q.Patas[i].Cadera, -48f * sube); CuerpoPlaga.Girar(q.Patas[i].Rodilla, 70f * sube);
                }
                float bombea = 0.5f - 0.5f * Mathf.Cos(t * 2.6f);
                CuerpoPlaga.Girar(q.Cuello, 26f * bombea);
                CuerpoPlaga.Girar(q.Cabeza, 14f * bombea, 0f, 16f * u);
                CuerpoPlaga.Girar(canon, -22f * bombea, 0f, 7f * u);
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(q.Cola[i], 24f * bombea);
                for (int i = 0; i < 2; i++) sacos[i].localScale = Vector3.one * (1.25f - 0.45f * bombea);
                carga.transform.localScale = Vector3.one * (0.7f + 0.6f * bombea);
            };
            return c;
        }

        // 5: babosa con faldon, cuernos con ojos y una joroba de baba acida.
        static CuerpoPlaga Babosa(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Piel, Ropa);
            c.Estilo = EstiloDeGolpe.Embestir;
            float g = c.Grosor, r = c.RadioCabeza;
            var faldon = c.Color_("faldon", new Color(0.62f, 0.7f, 0.3f), 0.8f);
            for (int i = 0; i < CuerpoPlagaCadena.Eslabones; i++)
                c.Pieza(c.Cuerpo[i], CuerpoPlaga.Esfera(g * 0.72f * (1f - 0.055f * i)), faldon, new Vector3(0f, -g * 0.36f, -c.Paso_ * 0.5f), null, new Vector3(1f, 0.18f, 0.75f));
            var joroba = c.Hueso(c.Cuerpo[3], "Joroba", new Vector3(0f, g * 0.55f, -c.Paso_ * 0.5f));
            c.Senal(joroba, CuerpoPlaga.Esfera(g * 0.62f), Acido, Vector3.zero, null, new Vector3(0.9f, 1.1f, 1.15f));
            c.Pieza(joroba, CuerpoPlaga.Aro(g * 0.56f, g * 0.14f), c.Ropa, new Vector3(0f, g * 0.08f, 0f), new Vector3(20f, 0f, 0f));
            c.Pieza(joroba, CuerpoPlaga.Aro(g * 0.4f, g * 0.12f), c.Ropa, new Vector3(0f, g * 0.45f, -g * 0.05f), new Vector3(32f, 0f, 0f));
            var cuernos = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                cuernos[i] = c.Hueso(c.Cabeza, "Cuerno" + i, new Vector3(lado * r * 0.45f, r * 0.6f, r * 0.2f), new Vector3(18f, 0f, -lado * 26f));
                c.Pieza(cuernos[i], CuerpoPlaga.Cono(r * 0.2f, r * 0.09f, r * 2.2f), c.Piel, new Vector3(0f, r * 1.1f, 0f));
                c.Senal(cuernos[i], CuerpoPlaga.Esfera(r * 0.34f), new Color(0.9f, 0.85f, 0.35f), new Vector3(0f, r * 2.3f, 0f));
                c.Pieza(cuernos[i], CuerpoPlaga.Esfera(r * 0.14f), c.Oscuro, new Vector3(0f, r * 2.35f, r * 0.29f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) { float k = Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte); joroba.localScale = new Vector3(1f + 0.4f * k, 1f - 0.6f * k, 1f + 0.4f * k); for (int i = 0; i < 2; i++) cuernos[i].localScale = new Vector3(1f, 1f - 0.7f * k, 1f); return; }
                float aprieta = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                float onda = clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr ? m * 5f : t * 2.4f;
                joroba.localScale = new Vector3(1f + 0.07f * Mathf.Sin(onda) + 0.3f * aprieta, 1f + 0.1f * Mathf.Sin(onda + 1.6f) + 0.45f * aprieta, 1f - 0.07f * Mathf.Sin(onda));
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(cuernos[i], Mathf.Sin(onda * 0.8f + i * 2.3f) * 14f + 55f * aprieta, 0f, Mathf.Sin(onda * 0.6f + i) * 9f);
            });
            // Ojear: se yergue despacio a mirar, los cuernos se estiran y se encogen de a uno y la cabeza barre de lado a lado.
            c.ClipPropioFn = (b, t) =>
            {
                var s = (CuerpoPlagaCadena)b;
                float alza = 0.5f - 0.5f * Mathf.Cos(t * 2.6f);
                s.Cadera.localPosition += Vector3.up * (s.Paso_ * 1.8f * alza);
                CuerpoPlaga.Girar(s.Cuerpo[0], -38f * alza); CuerpoPlaga.Girar(s.Cuerpo[2], 38f * alza);
                CuerpoPlaga.Girar(s.Cabeza, 22f * alza, 50f * Mathf.Sin(t * 1.9f), 0f);
                for (int i = 0; i < 2; i++)
                {
                    float e = Mathf.Sin(t * 4.2f + i * Mathf.PI);
                    cuernos[i].localScale = new Vector3(1f, 0.8f + 0.45f * e, 1f);
                    CuerpoPlaga.Girar(cuernos[i], 30f * e);
                }
            };
            return c;
        }
    }
}
