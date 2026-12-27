using UnityEngine;

namespace SP.Vida.Plaga
{
    // Sentidos: cada tipo lleva enorme el organo con el que te quita un sentido. Todos los colores ya existen en el catalogo.
    public static class VistaSentidos
    {
        static readonly Color Piel = new Color(0.72f, 0.72f, 0.66f), Ropa = new Color(0.34f, 0.36f, 0.42f), Destello = new Color(1f, 0.98f, 0.75f);
        static readonly Color Morado = new Color(0.47f, 0.42f, 0.5f), Ciruela = new Color(0.2f, 0.14f, 0.23f), Violeta = new Color(0.78f, 0.22f, 0.95f);
        static readonly Color Azulado = new Color(0.52f, 0.62f, 0.70f), Noche = new Color(0.11f, 0.15f, 0.27f), Chispa = new Color(0.45f, 0.62f, 1f);
        static readonly Color Ambar = new Color(1f, 0.82f, 0.18f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 36: return Aullador(f, padre);
                case 37: return Sonico(f, padre);
                case 39: return Calamar(f, padre);
                case 40: return Bebedor(f, padre);
                default: return Cegador(f, padre);
            }
        }

        static Material Cromo(CuerpoPlaga c) => c.Color_("cromo", new Color(0.75f, 0.76f, 0.8f), 0.85f);
        static Material Hollin(CuerpoPlaga c) => c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);

        // Cegador: cabeza tapada por un gran plato reflector con un foco en el medio.
        static CuerpoPlaga Cegador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa);
            c.Estilo = EstiloDeGolpe.Rugir;
            var cromo = Cromo(c);
            var plato = c.Hueso(c.Cabeza, "Plato", new Vector3(0f, c.RadioCabeza * 0.9f, c.RadioCabeza * 0.6f), new Vector3(90f, 0f, 0f));
            c.Pieza(plato, CuerpoPlaga.Cono(c.RadioCabeza * 0.7f, c.RadioCabeza * 2.6f, c.RadioCabeza * 0.9f, 12), cromo, new Vector3(0f, c.RadioCabeza * 0.45f, 0f));
            c.Senal(plato, CuerpoPlaga.Esfera(c.RadioCabeza * 0.8f), Destello, new Vector3(0f, c.RadioCabeza * 1.0f, 0f));
            for (int i = 0; i < 8; i++)
            {
                var q = Quaternion.Euler(0f, i * 45f, 0f);
                c.Pieza(plato, CuerpoPlaga.Caja(0.05f, 0.05f, c.RadioCabeza * 1.2f), c.Oscuro, q * new Vector3(0f, c.RadioCabeza * 0.95f, c.RadioCabeza * 3f), new Vector3(0f, i * 45f, 0f));
            }
            c.Extras.Add((b, clip, t, m) => { if (clip == Vida.Clips.Atacar) plato.localScale = Vector3.one * (1f + 0.35f * Mathf.Clamp01(t / b.Aviso)); });
            c.ClipPropioFn = (b, t) => { CuerpoPlaga.Girar(b.Cabeza, 0f, 50f * Mathf.Sin(t * 1.2f)); CuerpoPlaga.Girar(plato, 0f, t * 140f); var bb = (CuerpoPlagaBipedo)b; CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -130f, 0f, -20f); CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -60f); };
            return c;
        }

        // Aullador: sabueso de patas delanteras largas, gorguera de puas alrededor de una boca enorme y un buche que se infla.
        static CuerpoPlaga Aullador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 0.85f);
            c.Estilo = EstiloDeGolpe.Rugir;
            float r = c.RadioCabeza, g = c.Grosor, alto = c.Alto;
            var gorguera = c.Hueso(c.Cabeza, "Gorguera", new Vector3(0f, r * 0.1f, -r * 0.4f));
            for (int i = 0; i < 13; i++)
            {
                float a = -150f + i * 25f, largo = r * (i % 2 == 0 ? 3.4f : 2.6f);
                var rot = Quaternion.Euler(0f, 0f, -a);
                c.Pieza(gorguera, CuerpoPlaga.Cono(r * 0.55f, 0.006f, largo, 4), i % 2 == 0 ? c.Ropa : c.Piel, rot * new Vector3(0f, r * 0.6f + largo * 0.5f, 0f), rot.eulerAngles, new Vector3(1f, 1f, 0.2f));
                if (i % 2 == 0) c.Senal(gorguera, CuerpoPlaga.Esfera(r * 0.17f), Destello, rot * new Vector3(0f, r * 0.55f + largo, 0f));
            }
            // Hocico y quijada abiertos como una bocina, con colmillos.
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.8f, r * 0.45f, r * 2f, 6), c.Piel, new Vector3(0f, r * 0.45f, r * 2.1f), new Vector3(78f, 0f, 0f));
            c.Pieza(c.Mandibula, CuerpoPlaga.Caja(r * 1.3f, r * 0.3f, r * 2.2f), c.Piel, new Vector3(0f, -r * 0.45f, r * 1.3f), new Vector3(12f, 0f, 0f));
            for (int lado = -1; lado <= 1; lado += 2)
                for (int i = 0; i < 3; i++)
                {
                    c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.15f, 0.004f, r * 0.7f, 5), c.Hueso_, new Vector3(lado * r * 0.45f, -r * 0.1f, r * (1.4f + 0.55f * i)), new Vector3(180f, 0f, 0f));
                    c.Pieza(c.Mandibula, CuerpoPlaga.Cono(r * 0.13f, 0.004f, r * 0.55f, 5), c.Hueso_, new Vector3(lado * r * 0.45f, -r * 0.15f, r * (1.2f + 0.55f * i)));
                }
            var buche = c.Hueso(c.Cuello, "Buche", new Vector3(0f, -g * 0.4f, alto * 0.16f));
            c.Pieza(buche, CuerpoPlaga.Esfera(g * 1.25f), c.Color_(ColorUtility.ToHtmlStringRGB(Morado), Morado), Vector3.zero);
            c.Senal(buche, CuerpoPlaga.Aro(g * 1.27f, g * 0.2f), Destello, Vector3.zero, new Vector3(30f, 0f, 0f));
            for (int i = 0; i < 4; i++)
                c.Pieza(i < 2 ? c.Columna : c.Pecho, CuerpoPlaga.Cono(g * 0.45f, 0.006f, alto * 0.13f, 4), c.Oscuro, new Vector3(0f, g * 1.5f, c.Lomo * (i < 2 ? 0.08f + 0.28f * i : 0.04f + 0.2f * (i - 2))), new Vector3(-25f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                // Al morir la gorguera se pliega para no hundirse en el piso al volcarse.
                if (clip == Vida.Clips.Morir) gorguera.localScale = Vector3.one * Mathf.Lerp(1f, 0.45f, t / CuerpoPlaga.SegundosDeMuerte);
                if (clip != Vida.Clips.Atacar) return;
                float carga = Mathf.Clamp01(t / b.Aviso), suelta = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                buche.localScale = Vector3.one * (1f + 0.8f * carga * (1f - suelta));
                gorguera.localScale = Vector3.one * (1f + 0.3f * carga);
                CuerpoPlaga.Girar(gorguera, 0f, 0f, Mathf.Sin(t * 40f) * 6f * suelta);
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Se empina sobre las patas traseras, apunta el hocico al cielo, aulla temblando y manotea el aire.
                float sube = CuerpoPlaga.Suave(Mathf.Clamp01(Mathf.Sin(t * 1.9f) * 1.6f + 0.2f));
                float tiembla = Mathf.Sin(t * 26f) * sube;
                CuerpoPlaga.Girar(b.Columna, -30f * sube);
                CuerpoPlaga.Girar(b.Cabeza, -42f * sube + 3f * tiembla, 6f * tiembla);
                CuerpoPlaga.Girar(c.Mandibula, 48f * sube + 4f * tiembla);
                for (int i = 0; i < 2; i++)
                {
                    float patea = Mathf.Sin(t * 7f + i * Mathf.PI);
                    CuerpoPlaga.Girar(c.Patas[i].Cadera, (-22f + 20f * patea) * sube);
                    CuerpoPlaga.Girar(c.Patas[i].Rodilla, (55f + 30f * patea) * sube);
                }
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(c.Cola[i], 14f * sube, 8f * tiembla);
                buche.localScale = Vector3.one * (1f + 0.55f * sube);
            };
            return c;
        }

        // Sonico: petiso y ancho, con un diapason gigante en la espalda y un parche de tambor en la panza.
        static CuerpoPlaga Sonico(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Azulado, Ropa, 1.4f);
            c.Estilo = EstiloDeGolpe.Pisoton; c.BrazosAlFrente = false;
            var cromo = Cromo(c);
            float g = c.Grosor, alto = c.Alto, r = c.RadioCabeza;
            var horquilla = c.Hueso(c.Pecho, "Diapason", new Vector3(0f, c.LargoTorso * 0.2f, -g * 1.25f), new Vector3(-8f, 0f, 0f));
            float tallo = alto * 0.3f, diente = alto * 0.52f, medio = alto * 0.24f;
            c.Pieza(horquilla, CuerpoPlaga.Caja(g * 0.55f, tallo, g * 0.55f), cromo, new Vector3(0f, tallo * 0.5f, 0f));
            c.Pieza(horquilla, CuerpoPlaga.Caja(medio * 2f + g * 0.7f, g * 0.7f, g * 0.6f), cromo, new Vector3(0f, tallo, 0f));
            var dientes = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var d = dientes[i] = c.Hueso(horquilla, i == 0 ? "DienteI" : "DienteD", new Vector3(lado * medio, tallo, 0f));
                c.Pieza(d, CuerpoPlaga.Caja(g * 0.65f, diente, g * 0.55f), cromo, new Vector3(0f, diente * 0.5f, 0f));
                c.Senal(d, CuerpoPlaga.Caja(g * 0.95f, g * 0.95f, g * 0.85f), Chispa, new Vector3(0f, diente + g * 0.3f, 0f));
            }
            var parche = c.Hueso(c.Columna, "Parche", new Vector3(0f, c.LargoTorso * 0.28f, g * 1.05f));
            c.Pieza(parche, CuerpoPlaga.Cono(g * 1.7f, g * 1.7f, g * 0.6f, 12), c.Ropa, Vector3.zero, new Vector3(90f, 0f, 0f));
            c.Pieza(parche, CuerpoPlaga.Cono(g * 1.45f, g * 1.45f, g * 0.1f, 12), c.Hueso_, new Vector3(0f, 0f, g * 0.33f), new Vector3(90f, 0f, 0f));
            c.Pieza(parche, CuerpoPlaga.Aro(g * 1.7f, g * 0.25f), cromo, new Vector3(0f, 0f, g * 0.32f), new Vector3(90f, 0f, 0f));
            c.Senal(parche, CuerpoPlaga.Esfera(g * 0.4f), Chispa, new Vector3(0f, 0f, g * 0.3f), null, new Vector3(1f, 1f, 0.4f));
            // Orejas de bocina a los lados de la cabeza.
            for (int lado = -1; lado <= 1; lado += 2)
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.25f, r * 0.9f, r * 1.3f, 8), cromo, new Vector3(lado * r * 1.5f, r * 0.8f, 0f), new Vector3(0f, 0f, -lado * 90f));
            foreach (var brazo in c.Brazos)
                c.Pieza(brazo.Pie, CuerpoPlaga.Esfera(g * 0.9f), c.Ropa, new Vector3(0f, -g * 0.6f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float vibra = clip == Vida.Clips.Atacar ? 3f + 7f * Mathf.Clamp01(t / b.Aviso) : clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr ? 1.5f : 0f;
                if (clip == Vida.Clips.Atacar) parche.localScale = Vector3.one * (1f + 0.25f * Mathf.Abs(Mathf.Sin(t * 18f)));
                if (clip == Vida.Clips.Morir) CuerpoPlaga.Girar(horquilla, 18f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte));   // al caer de espaldas no se entierra
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(dientes[i], 0f, 0f, (i == 0 ? 1f : -1f) * vibra * Mathf.Sin(t * 45f));
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Toma envion con el puno derecho en alto, golpea el diapason y queda zumbando: el torso gira en circulos cada vez mas chicos.
                float ciclo = Mathf.Repeat(t / 2.2f, 1f);
                float alza = ciclo < 0.3f ? CuerpoPlaga.Suave(ciclo / 0.3f) : Mathf.Max(0f, 1f - (ciclo - 0.3f) * 12f);
                float eco = ciclo < 0.38f ? 0f : (1f - ciclo) / 0.62f;
                float giro = (ciclo - 0.38f) * 38f;
                CuerpoPlaga.Girar(c.Brazos[1].Cadera, -165f * alza, 0f, 35f * alza);
                CuerpoPlaga.Girar(c.Brazos[1].Rodilla, -95f * alza);
                CuerpoPlaga.Girar(c.Brazos[0].Cadera, -45f * eco, 0f, -70f * eco);
                CuerpoPlaga.Girar(b.Columna, 13f * eco * Mathf.Cos(giro), 20f * alza, 16f * eco * Mathf.Sin(giro));
                CuerpoPlaga.Girar(b.Cabeza, 22f * eco * Mathf.Sin(giro), -25f * alza, -24f * eco * Mathf.Cos(giro));
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(dientes[i], 0f, 0f, (i == 0 ? 1f : -1f) * 11f * eco * Mathf.Sin(t * 45f));
            };
            return c;
        }

        // Calamar de tinta: repta con un manto puntiagudo enorme, dos ojazos, saco de tinta y tentaculos abiertos en abanico.
        static CuerpoPlaga Calamar(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Morado, Ciruela);
            float g = c.Grosor, r = c.RadioCabeza, alto = c.Alto;
            var manto = c.Hueso(c.Cuerpo[1], "Manto", new Vector3(0f, g * 0.25f, -c.Paso_ * 0.5f), new Vector3(-32f, 0f, 0f));
            float largo = alto * 0.95f;
            c.Pieza(manto, CuerpoPlaga.Cono(g * 0.85f, g * 0.6f, largo * 0.55f, 9), c.Piel, new Vector3(0f, largo * 0.27f, 0f));
            c.Pieza(manto, CuerpoPlaga.Cono(g * 0.6f, 0.01f, largo * 0.45f, 9), c.Piel, new Vector3(0f, largo * 0.77f, 0f));
            for (int lado = -1; lado <= 1; lado += 2)
                c.Pieza(manto, CuerpoPlaga.Cono(largo * 0.22f, 0.008f, largo * 0.42f, 4), c.Ropa, new Vector3(lado * largo * 0.25f, largo * 0.74f, 0f), new Vector3(0f, 0f, -lado * 90f), new Vector3(1f, 1f, 0.16f));
            var saco = c.Senal(manto, CuerpoPlaga.Esfera(g * 0.4f), Violeta, new Vector3(0f, largo * 0.32f, g * 0.55f));
            for (int i = 0; i < 4; i++)
                c.Senal(manto, CuerpoPlaga.Esfera(g * (0.13f - 0.015f * i)), Violeta, new Vector3((i % 2 == 0 ? -1f : 1f) * g * 0.25f, largo * (0.5f + 0.11f * i), g * (0.55f - 0.11f * i)));
            for (int lado = -1; lado <= 1; lado += 2)
            {
                c.Pieza(c.Cabeza, CuerpoPlaga.Esfera(r * 0.62f), c.Hueso_, new Vector3(lado * r * 0.85f, r * 0.45f, r * 0.3f));
                c.Pieza(c.Cabeza, CuerpoPlaga.Caja(r * 0.3f, r * 0.75f, r * 0.2f), c.Oscuro, new Vector3(lado * r * 0.95f, r * 0.45f, r * 0.9f));
            }
            // Sifon: la boca que escupe la tinta.
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.22f, r * 0.36f, r * 0.8f, 8), Hollin(c), new Vector3(0f, -r * 0.1f, r * 1.1f), new Vector3(90f, 0f, 0f));
            var raices = new Transform[6]; var puntas = new Transform[6];
            float[] abre = { -118f, -72f, -30f, 30f, 72f, 118f };
            float tramo = alto * 0.34f, baja = Mathf.Asin(Mathf.Clamp(g * 0.45f / tramo, 0f, 0.8f)) * Mathf.Rad2Deg;
            for (int i = 0; i < 6; i++)
            {
                var a = raices[i] = c.Hueso(c.Cuello, "Tentaculo" + i, new Vector3(Mathf.Sin(abre[i] * Mathf.Deg2Rad) * r * 0.7f, g * 0.5f - r * 0.5f, r + Mathf.Cos(abre[i] * Mathf.Deg2Rad) * r * 0.5f), new Vector3(baja, abre[i], 0f));
                c.Pieza(a, CuerpoPlaga.Cono(g * 0.2f, g * 0.13f, tramo, 6), c.Piel, new Vector3(0f, 0f, tramo * 0.5f), new Vector3(90f, 0f, 0f));
                var p = puntas[i] = c.Hueso(a, "Punta" + i, new Vector3(0f, 0f, tramo), new Vector3(-baja - 6f, (abre[i] < 0f ? 1f : -1f) * 22f, 0f));
                c.Pieza(p, CuerpoPlaga.Cono(g * 0.13f, 0.008f, tramo, 6), c.Ropa, new Vector3(0f, 0f, tramo * 0.5f), new Vector3(90f, 0f, 0f));
                c.Pieza(p, CuerpoPlaga.Esfera(g * 0.14f), c.Piel, new Vector3(0f, 0f, tramo * 0.85f), null, new Vector3(1.3f, 0.6f, 1.6f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                bool vivo = clip != Vida.Clips.Morir;
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                if (clip == Vida.Clips.Atacar)
                {
                    float suelta = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                    manto.localScale = Vector3.one * (1f + 0.3f * carga * (1f - suelta) - 0.15f * suelta);
                    saco.transform.localScale = Vector3.one * (1f + 0.9f * carga * (1f - suelta));
                }
                float fase = clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr ? m * 5f : t * 2f;
                for (int i = 0; i < 6; i++)
                {
                    float onda = vivo ? Mathf.Sin(fase + i * 1.7f) : 0f;
                    CuerpoPlaga.Girar(raices[i], -5f * Mathf.Abs(onda) - 16f * carga * (i % 2), 9f * onda);
                    CuerpoPlaga.Girar(puntas[i], -12f * Mathf.Max(0f, onda) - 30f * carga, 14f * onda);
                }
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Nada en seco a chorros: se encoge hacia atras y sale disparado hacia adelante, levantando los tentaculos en corona.
                float ciclo = Mathf.Repeat(t / 1.4f, 1f);
                float junta = ciclo < 0.65f ? CuerpoPlaga.Suave(ciclo / 0.65f) : 1f - CuerpoPlaga.Suave((ciclo - 0.65f) / 0.35f);
                float chorro = ciclo < 0.65f ? 0f : Mathf.Sin((ciclo - 0.65f) / 0.35f * Mathf.PI);
                c.Cadera.localPosition += new Vector3(0f, c.Paso_ * 1.5f * junta, -c.Paso_ * 2.2f * junta + c.Paso_ * 3f * chorro);
                CuerpoPlaga.Girar(c.Cuerpo[0], -22f * junta); CuerpoPlaga.Girar(c.Cuerpo[2], 22f * junta);
                CuerpoPlaga.Girar(c.Cabeza, -24f * junta + 20f * chorro);
                CuerpoPlaga.Girar(manto, -20f * junta);   // el manto queda hacia atras aunque el cuello se levante
                manto.localScale = new Vector3(1f + 0.25f * junta - 0.2f * chorro, 1f - 0.15f * junta + 0.25f * chorro, 1f + 0.25f * junta - 0.2f * chorro);
                for (int i = 0; i < 6; i++) { CuerpoPlaga.Girar(raices[i], -34f * junta, (i < 3 ? -18f : 18f) * junta); CuerpoPlaga.Girar(puntas[i], -30f * junta + 30f * chorro); }
            };
            return c;
        }

        // Bebedor de luz: altisimo y flaco, con alas de polilla enormes, antenas, trompa y el farol que se trago en la panza.
        static CuerpoPlaga Bebedor(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Morado, Noche, 0.65f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            var hollin = Hollin(c);
            float g = c.Grosor, alto = c.Alto, r = c.RadioCabeza;
            var alas = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var ala = alas[i] = c.Hueso(c.Pecho, i == 0 ? "AlaI" : "AlaD", new Vector3(lado * g * 0.6f, c.LargoTorso * 0.3f, -g * 1.1f), new Vector3(0f, lado * 14f, 0f));
                Membrana(ala, lado, 52f, alto * 0.62f, alto * 0.2f, c.Ropa);
                Membrana(ala, lado, 118f, alto * 0.44f, alto * 0.17f, hollin);
                c.Senal(ala, CuerpoPlaga.Aro(alto * 0.055f, alto * 0.018f), Ambar, new Vector3(lado * alto * 0.34f, alto * 0.265f, g * 0.45f), new Vector3(90f, 0f, 0f));
                void Membrana(Transform hueso, float s, float desdeArriba, float largo, float ancho, Material mat)
                {
                    var rot = Quaternion.Euler(0f, 0f, -s * desdeArriba);
                    c.Pieza(hueso, CuerpoPlaga.Cono(0.02f, ancho, largo * 0.72f, 6), mat, rot * new Vector3(0f, largo * 0.36f, 0f), rot.eulerAngles, new Vector3(1f, 1f, 0.07f));
                    c.Pieza(hueso, CuerpoPlaga.Cono(ancho, ancho * 0.35f, largo * 0.28f, 6), mat, rot * new Vector3(0f, largo * 0.86f, 0f), rot.eulerAngles, new Vector3(1f, 1f, 0.07f));
                    c.Pieza(hueso, CuerpoPlaga.Caja(g * 0.18f, largo, g * 0.18f), c.Oscuro, rot * new Vector3(0f, largo * 0.5f, 0f), rot.eulerAngles);
                }
                // Antenas plumosas.
                var rotA = Quaternion.Euler(-12f, 0f, -lado * 28f);
                var pie = new Vector3(lado * r * 0.4f, r * 1.4f, r * 0.2f);
                float antena = alto * 0.17f;
                c.Pieza(c.Cabeza, CuerpoPlaga.Caja(0.018f, antena, 0.018f), c.Oscuro, pie + rotA * new Vector3(0f, antena * 0.5f, 0f), rotA.eulerAngles);
                for (int k = 1; k <= 4; k++)
                    c.Pieza(c.Cabeza, CuerpoPlaga.Caja(alto * (0.075f - 0.012f * k), 0.015f, 0.015f), c.Oscuro, pie + rotA * new Vector3(0f, antena * 0.24f * k, 0f), rotA.eulerAngles);
            }
            // Trompa que cuelga y se enrosca.
            var trompa = c.Hueso(c.Cabeza, "Trompa", new Vector3(0f, r * 0.45f, r * 0.9f));
            float tubo = alto * 0.11f;
            c.Pieza(trompa, CuerpoPlaga.Cono(r * 0.28f, r * 0.2f, tubo, 6), hollin, new Vector3(0f, -tubo * 0.35f, tubo * 0.35f), new Vector3(135f, 0f, 0f));
            var enrosque = c.Hueso(trompa, "Enrosque", new Vector3(0f, -tubo * 0.7f, tubo * 0.7f));
            c.Pieza(enrosque, CuerpoPlaga.Cono(r * 0.2f, r * 0.14f, tubo, 6), hollin, new Vector3(0f, -tubo * 0.5f, 0f));
            c.Pieza(enrosque, CuerpoPlaga.Aro(r * 0.45f, r * 0.18f), hollin, new Vector3(0f, -tubo, -r * 0.4f), new Vector3(0f, 0f, 90f));
            var farol = c.Senal(c.Columna, CuerpoPlaga.Esfera(g * 1.1f), Ambar, new Vector3(0f, c.LargoTorso * 0.22f, g * 0.75f));
            for (int i = 0; i < 3; i++)
                c.Pieza(c.Columna, CuerpoPlaga.Aro(g * 1.13f, g * 0.14f), c.Oscuro, new Vector3(0f, c.LargoTorso * 0.22f, g * 0.75f), new Vector3(90f, i * 60f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float abre = 0f;
                if (clip == Vida.Clips.Atacar)
                {
                    float carga = Mathf.Clamp01(t / b.Aviso);
                    abre = 18f * carga + 14f * Mathf.Sin(t * 16f) * carga;
                    farol.transform.localScale = Vector3.one * (1f + 0.5f * carga);
                }
                else if (clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr) abre = 16f * Mathf.Sin(m * 4f);
                else if (clip == Vida.Clips.Morir) abre = -24f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte);   // quedan plegadas sobre el piso
                else abre = 6f * Mathf.Sin(t * 1.7f);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(alas[i], 0f, (i == 0 ? -1f : 1f) * abre);
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Sorbe: se dobla hasta casi tocar una luz del piso con las manos juntas y despues traga echando la cabeza atras.
                float ciclo = Mathf.Repeat(t / 2.6f, 1f);
                float dobla = ciclo < 0.55f ? CuerpoPlaga.Suave(Mathf.Clamp01(ciclo / 0.4f)) : 1f - CuerpoPlaga.Suave(Mathf.Clamp01((ciclo - 0.55f) / 0.15f));
                float traga = ciclo < 0.6f ? 0f : Mathf.Sin((ciclo - 0.6f) / 0.4f * Mathf.PI);
                CuerpoPlaga.Girar(b.Columna, 42f * dobla - 16f * traga); CuerpoPlaga.Girar(b.Pecho, 30f * dobla);
                CuerpoPlaga.Girar(b.Cabeza, 12f * dobla - 55f * traga, 0f, 9f * Mathf.Sin(t * 23f) * traga);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, -75f * dobla + 25f * traga, 0f, -lado * 20f * dobla + lado * 55f * traga);
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -40f * dobla - 70f * traga, 0f, -lado * 25f * dobla);
                    CuerpoPlaga.Girar(alas[i], 0f, lado * (45f * traga - 28f * dobla));
                }
                CuerpoPlaga.Girar(trompa, -35f * dobla + 40f * traga); CuerpoPlaga.Girar(enrosque, -60f * dobla);
                farol.transform.localScale = Vector3.one * (1f + 0.6f * traga);
            };
            return c;
        }
    }
}
