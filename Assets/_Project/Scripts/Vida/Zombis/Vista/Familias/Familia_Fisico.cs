using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Fuerza bruta: cada tipo lleva a la vista el hueso, la piedra o el musculo con el que golpea.
    public static class VistaFisico
    {
        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 47: return Ariete(f, padre);
                case 48: return Lanzaescombros(f, padre);
                case 49: return Pisoton(f, padre);
                case 50: return LatigoOseo(f, padre);
                default: return Saltador(f, padre);
            }
        }

        // Los materiales se comparten con otras familias (hay un tope para toda la plaga).
        static Material Hormigon(CuerpoPlaga c) => c.Color_("humo", new Color(0.55f, 0.55f, 0.57f), 0.05f);
        static Material Hollin(CuerpoPlaga c) => c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
        static Material Hierro(CuerpoPlaga c) => c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);

        // Barra entre dos puntos del hueso, afinada hacia el segundo.
        static void Barra(CuerpoPlaga c, Transform hueso, Material m, Vector3 a, Vector3 b, float r0, float r1)
        {
            var d = b - a;
            c.Pieza(hueso, CuerpoPlaga.Cono(r0, r1, d.magnitude, 7), m, (a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, d.normalized).eulerAngles);
        }

        // 46: bajo el torso chico, dos zancas de langosta que suben por detras hasta sobre la cabeza y bajan a punta.
        static CuerpoPlaga Saltador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, new Color(0.45f, 0.55f, 0.28f), new Color(0.22f, 0.24f, 0.14f), 0.8f);
            c.Estilo = EstiloDeGolpe.Saltar; c.BrazosAlFrente = false;
            float h = c.Alto;
            var zancas = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var z = zancas[i] = c.Hueso(c.Cadera, "Zanca" + i, new Vector3(lado * h * 0.09f, 0f, -h * 0.03f));
                var codo = new Vector3(lado * h * 0.14f, h * 0.50f, -h * 0.30f);
                var punta = new Vector3(lado * h * 0.20f, -h * 0.34f, -h * 0.58f);
                Barra(c, z, c.Piel, Vector3.zero, codo, h * 0.065f, h * 0.035f);
                Barra(c, z, c.Hueso_, codo, punta, h * 0.035f, h * 0.008f);
                c.Pieza(z, CuerpoPlaga.Esfera(h * 0.05f), c.Hueso_, codo);
                for (int k = 1; k <= 3; k++)   // sierra de la pata
                {
                    var p = Vector3.Lerp(codo, punta, k * 0.24f);
                    Barra(c, z, c.Hueso_, p, p + new Vector3(0f, h * 0.02f, -h * 0.09f), h * 0.018f, 0.002f);
                }
                c.Senal(z, CuerpoPlaga.Esfera(h * 0.028f), new Color(0.55f, 1f, 0.1f), codo + new Vector3(lado * h * 0.04f, 0f, 0f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float giro = clip == Vida.Clips.Atacar ? 32f * Mathf.Clamp01(t / b.Aviso) - 80f * Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe)
                    : clip == Vida.Clips.Correr ? 9f * Mathf.Sin(t * 12f) : 4f * Mathf.Sin(t * 2.1f);
                if (clip == Vida.Clips.Morir) giro = -40f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(zancas[i], giro);
            });
            // Rebota en cuclillas: la cadera sube y baja de golpe, las rodillas se pliegan y los brazos van atras.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float u = Mathf.Abs(Mathf.Sin(t * 5.6f));
                b.Cadera.localPosition += Vector3.up * (b.Alto * (0.2f * u - 0.1f));
                for (int i = 0; i < 2; i++)
                {
                    CuerpoPlaga.Girar(bb.Patas[i].Cadera, -55f * (1f - u)); CuerpoPlaga.Girar(bb.Patas[i].Rodilla, 95f * (1f - u));
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, 65f - 105f * u); CuerpoPlaga.Girar(zancas[i], 30f * (1f - u) - 10f);
                }
                CuerpoPlaga.Girar(b.Cabeza, -22f * u);
            };
            return c;
        }

        // 47: toro de la plaga: un porton de hueso delante de la cara, cuernos enroscados y placas en la cruz.
        static CuerpoPlaga Ariete(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, new Color(0.62f, 0.44f, 0.38f), new Color(0.3f, 0.16f, 0.12f), 1.45f);
            c.Estilo = EstiloDeGolpe.Embestir;
            float h = c.Alto, rc = c.RadioCabeza;
            var frontal = c.Hueso(c.Cabeza, "Frontal", new Vector3(0f, rc * 0.2f, rc * 1.75f), new Vector3(-6f, 0f, 0f));
            c.Pieza(frontal, CuerpoPlaga.Caja(h * 0.50f, h * 0.66f, h * 0.09f), c.Hueso_, Vector3.zero);
            c.Pieza(frontal, CuerpoPlaga.Caja(h * 0.72f, h * 0.30f, h * 0.075f), c.Hueso_, new Vector3(0f, h * 0.18f, -h * 0.01f));
            c.Pieza(frontal, CuerpoPlaga.Caja(h * 0.09f, h * 0.64f, h * 0.08f), Hierro(c), new Vector3(0f, 0f, h * 0.035f));
            for (int i = -1; i <= 1; i += 2)
            {
                for (int k = 0; k < 3; k++)   // remaches en punta
                    Barra(c, frontal, Hollin(c), new Vector3(i * h * 0.17f, h * (0.2f - 0.2f * k), h * 0.04f), new Vector3(i * h * 0.19f, h * (0.2f - 0.2f * k), h * 0.14f), h * 0.028f, 0.003f);
                var a = new Vector3(i * h * 0.30f, h * 0.24f, -h * 0.04f);
                var pts = new[] { a, a + new Vector3(i * h * 0.22f, h * 0.14f, -h * 0.08f), a + new Vector3(i * h * 0.34f, h * 0.02f, -h * 0.14f), a + new Vector3(i * h * 0.31f, -h * 0.17f, -h * 0.06f), a + new Vector3(i * h * 0.25f, -h * 0.20f, h * 0.14f) };
                for (int k = 0; k < 4; k++) Barra(c, frontal, c.Hueso_, pts[k], pts[k + 1], h * (0.075f - 0.016f * k), h * (0.060f - 0.016f * k));
                c.Senal(frontal, CuerpoPlaga.Esfera(h * 0.035f), new Color(1f, 0.25f, 0.05f), new Vector3(i * h * 0.12f, h * 0.06f, h * 0.05f));
            }
            for (int k = 0; k < 4; k++)   // placas de la cruz
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(c.Ancho * (1.25f - 0.14f * k), h * 0.2f, h * 0.09f), c.Hueso_,
                    new Vector3(0f, c.Grosor * 1.35f - h * 0.025f * k, c.Lomo * 0.3f - h * 0.14f * k), new Vector3(-28f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip != Vida.Clips.Atacar) return;
                float carga = Mathf.Clamp01(t / b.Aviso);
                CuerpoPlaga.Girar(c.Cuello, 22f * carga);
                if (t <= b.Aviso) { CuerpoPlaga.Girar(c.Patas[1].Cadera, 35f * Mathf.Sin(t * 14f) * carga); return; }
                for (int i = 0; i < 4; i++) CuerpoPlaga.Girar(c.Patas[i].Cadera, 34f * Mathf.Sin(t * 17f + (i < 2 ? 0f : 2.4f) + i * 0.5f));
            });
            // Cocea el suelo como un toro: el cuerpo se echa atras, una mano rasca hacia atras y la testuz cabecea.
            c.ClipPropioFn = (b, t) =>
            {
                float u = Mathf.Repeat(t * 0.85f, 1f);
                float atras = Mathf.Sin(u * Mathf.PI), rasca = Mathf.Sin(u * Mathf.PI * 6f) * atras;
                b.Cadera.localPosition += new Vector3(b.Alto * 0.05f * Mathf.Sin(t * 2.2f), 0f, -b.Alto * 0.2f * atras);
                CuerpoPlaga.Girar(c.Patas[1].Cadera, -20f * atras + 42f * rasca); CuerpoPlaga.Girar(c.Patas[1].Rodilla, 50f * Mathf.Max(0f, rasca));
                CuerpoPlaga.Girar(c.Cuello, 26f * atras);
                CuerpoPlaga.Girar(c.Cabeza, 6f * rasca, 0f, 20f * Mathf.Sin(t * 8f) * atras);
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(c.Cola[i], -24f * atras, 30f * Mathf.Sin(t * 9f - i));
            };
            return c;
        }

        // 48: gigante con una losa rota a la espalda (con los hierros a la vista) y un cascote en el puno derecho.
        static CuerpoPlaga Lanzaescombros(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, new Color(0.38f, 0.37f, 0.36f), new Color(0.14f, 0.13f, 0.13f), 1.35f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false;
            float h = c.Alto, g = c.Grosor;
            var losa = KitDeEnemigo.Nodo(c.Pecho, "Losa", new Vector3(-h * 0.08f, c.LargoTorso * 0.34f, -g - h * 0.09f), new Vector3(8f, 0f, 24f));
            c.Pieza(losa, CuerpoPlaga.Caja(h * 0.52f, h * 0.36f, h * 0.11f), Hormigon(c), Vector3.zero);
            c.Pieza(losa, CuerpoPlaga.Caja(h * 0.24f, h * 0.17f, h * 0.10f), Hormigon(c), new Vector3(-h * 0.17f, h * 0.24f, 0f), new Vector3(0f, 0f, 14f));
            c.Pieza(losa, CuerpoPlaga.Caja(h * 0.13f, h * 0.11f, h * 0.09f), Hormigon(c), new Vector3(h * 0.21f, h * 0.21f, 0f), new Vector3(0f, 0f, -31f));
            for (int i = 0; i < 4; i++)
            {
                var a = new Vector3(h * (-0.24f + 0.13f * i), h * 0.15f, 0f);
                var m = a + new Vector3(h * (-0.05f + 0.02f * i), h * (0.16f + 0.05f * (i % 2)), 0f);
                Barra(c, losa, Hierro(c), a, m, h * 0.009f, h * 0.009f);
                Barra(c, losa, Hierro(c), m, m + new Vector3(h * 0.08f, h * 0.03f, -h * 0.02f), h * 0.009f, h * 0.007f);
            }
            var puno = c.Brazos[1].Pie;
            c.Pieza(c.Brazos[1].Rodilla, CuerpoPlaga.Caja(g * 1.3f, c.LargoBrazo * 0.4f, g * 1.3f), c.Piel, new Vector3(0f, -c.LargoBrazo * 0.3f, 0f));
            var cascote = KitDeEnemigo.Nodo(puno, "Cascote", new Vector3(0f, -h * 0.1f, h * 0.03f));
            c.Pieza(cascote, CuerpoPlaga.Caja(h * 0.19f, h * 0.16f, h * 0.17f), Hormigon(c), Vector3.zero, new Vector3(12f, 25f, 8f));
            c.Pieza(cascote, CuerpoPlaga.Caja(h * 0.13f, h * 0.13f, h * 0.14f), Hormigon(c), new Vector3(h * 0.05f, -h * 0.04f, h * 0.03f), new Vector3(40f, 0f, 30f));
            Barra(c, cascote, Hierro(c), Vector3.zero, new Vector3(h * 0.16f, -h * 0.04f, -h * 0.08f), h * 0.009f, h * 0.008f);
            for (int i = -1; i <= 1; i += 2)
                c.Senal(losa, CuerpoPlaga.Esfera(h * 0.022f), new Color(1f, 0.45f, 0.1f), new Vector3(i * h * 0.15f, 0f, -h * 0.06f));
            c.Extras.Add((b, clip, t, m) => { cascote.localScale = Vector3.one * (clip == Vida.Clips.Atacar && t > b.Aviso + 0.05f ? 0.05f : 1f); });
            // Arranca cascotes: se agacha girado a la derecha y despues los sopesa en alto.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float u = Mathf.Repeat(t / 3.1f, 1f);
                float baja = u < 0.45f ? Mathf.Sin(u / 0.45f * Mathf.PI) : 0f;
                float alza = u >= 0.45f ? Mathf.Sin((u - 0.45f) / 0.55f * Mathf.PI) : 0f;
                CuerpoPlaga.Girar(b.Columna, 40f * baja - 10f * alza, 42f * baja - 18f * alza, -8f * alza);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -35f * baja - 165f * alza); CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -45f * alza - 16f * alza * Mathf.Sin(t * 12f));
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, 0f, 0f, -55f * baja);
                CuerpoPlaga.Girar(b.Cabeza, 14f * baja - 28f * alza, -24f * baja);
            };
            return c;
        }

        // 49: toda la fuerza en una pierna derecha monstruosa, con aros de hueso y un pie como pilon.
        static CuerpoPlaga Pisoton(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, new Color(0.72f, 0.72f, 0.66f), new Color(0.34f, 0.36f, 0.42f), 1.25f);
            c.Estilo = EstiloDeGolpe.Pisoton; c.BrazosAlFrente = false;
            float h = c.Alto, muslo = c.LargoPierna * 0.5f, suela = c.AltoDePie;
            var p = c.Patas[1];
            c.Pieza(p.Cadera, CuerpoPlaga.Cono(h * 0.11f, h * 0.15f, muslo * 1.15f, 10), c.Piel, new Vector3(h * 0.05f, -muslo * 0.4f, 0f));
            c.Pieza(p.Rodilla, CuerpoPlaga.Cono(h * 0.19f, h * 0.11f, muslo * 0.95f, 12), c.Piel, new Vector3(h * 0.07f, -muslo * 0.5f, 0f));
            c.Pieza(p.Rodilla, CuerpoPlaga.Aro(h * 0.19f, h * 0.035f), c.Hueso_, new Vector3(h * 0.07f, -muslo * 0.82f, 0f));
            c.Pieza(p.Rodilla, CuerpoPlaga.Aro(h * 0.15f, h * 0.028f), c.Hueso_, new Vector3(h * 0.07f, -muslo * 0.35f, 0f));
            c.Pieza(p.Pie, CuerpoPlaga.Caja(h * 0.36f, h * 0.08f, h * 0.40f), Hollin(c), new Vector3(h * 0.09f, -suela + h * 0.04f, h * 0.06f));
            for (int i = -1; i <= 1; i++)
                Barra(c, p.Pie, c.Hueso_, new Vector3(h * (0.09f + 0.11f * i), -suela + h * 0.04f, h * 0.23f), new Vector3(h * (0.09f + 0.13f * i), -suela + h * 0.015f, h * 0.36f), h * 0.04f, 0.004f);
            for (int i = 0; i < 3; i++)
                Barra(c, p.Rodilla, c.Hueso_, new Vector3(h * 0.21f, -muslo * (0.2f + 0.25f * i), 0f), new Vector3(h * 0.34f, -muslo * (0.02f + 0.25f * i), 0f), h * 0.032f, 0.003f);
            c.Senal(p.Rodilla, CuerpoPlaga.Esfera(h * 0.05f), new Color(1f, 0.45f, 0.1f), new Vector3(h * 0.07f, -muslo * 0.55f, h * 0.15f));
            // Contrapeso: una joroba chica sobre el hombro izquierdo.
            c.Pieza(c.Pecho, CuerpoPlaga.Esfera(h * 0.12f), c.Piel, new Vector3(-c.AnchoHombros * 0.42f, c.LargoTorso * 0.48f, -c.Grosor * 0.5f));
            // Se sacude el pie pesado: lo arrastra hacia afuera, lo deja caer y tiembla; el torso compensa de lado.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float u = Mathf.Repeat(t / 1.9f, 1f);
                float sube = u < 0.7f ? CuerpoPlaga.Suave(u / 0.7f) : 1f - CuerpoPlaga.Suave(Mathf.Clamp01((u - 0.7f) / 0.12f));
                float golpe = u > 0.82f ? Mathf.Sin((u - 0.82f) * 90f) * (1f - u) * 5f : 0f;
                CuerpoPlaga.Girar(bb.Patas[1].Cadera, -12f * sube, 0f, 34f * sube); CuerpoPlaga.Girar(bb.Patas[1].Rodilla, 30f * sube);
                CuerpoPlaga.Girar(b.Columna, 6f * golpe, 0f, 20f * sube);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(bb.Brazos[i].Cadera, 0f, 0f, (i == 0 ? -1f : 1f) * (15f + 45f * sube));
                CuerpoPlaga.Girar(b.Cabeza, 18f * golpe, 30f * sube, -14f * sube);
            };
            return c;
        }

        // 50: flaco y erguido; del brazo derecho nace un latigo de vertebras que se arquea sobre la cabeza.
        static CuerpoPlaga LatigoOseo(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, new Color(0.55f, 0.42f, 0.52f), new Color(0.2f, 0.16f, 0.24f), 0.7f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false;
            float h = c.Alto, largo = h * 0.125f;
            const int N = 11;
            var latigo = new Transform[N];
            Transform ant = c.Brazos[1].Pie;
            for (int i = 0; i < N; i++)
            {
                latigo[i] = c.Hueso(ant, "Latigo" + i, i == 0 ? Vector3.zero : new Vector3(0f, -largo, 0f), new Vector3(i == 0 ? 150f : 15f, 0f, i == 0 ? 10f : -1.5f));
                float r = h * (0.030f - 0.0016f * i);
                c.Pieza(latigo[i], CuerpoPlaga.Cono(r * 0.55f, r, largo, 6), c.Hueso_, new Vector3(0f, -largo * 0.5f, 0f));
                c.Pieza(latigo[i], CuerpoPlaga.Caja(r * 4.2f, r * 0.8f, r * 1.2f), c.Hueso_, new Vector3(0f, -largo * 0.5f, 0f));
                ant = latigo[i];
            }
            c.Pieza(ant, CuerpoPlaga.Cono(h * 0.004f, h * 0.05f, h * 0.17f, 4), c.Hueso_, new Vector3(0f, -largo - h * 0.08f, 0f), null, new Vector3(1f, 1f, 0.35f));
            c.Senal(ant, CuerpoPlaga.Esfera(h * 0.022f), new Color(0.9f, 0.2f, 0.4f), new Vector3(0f, -largo, 0f));
            // Hombro hipertrofiado del que tira.
            c.Pieza(c.Pecho, CuerpoPlaga.Esfera(h * 0.075f), c.Piel, new Vector3(c.AnchoHombros * 0.55f, c.LargoTorso * 0.45f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Atacar)
                {
                    // Se enrosca hacia atras durante el aviso y chasquea recto hacia adelante.
                    float carga = Mathf.Clamp01(t / b.Aviso), golpe = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                    float vuelta = Mathf.Clamp01((t - b.Aviso - CuerpoPlaga.SegundosDeGolpe) / CuerpoPlaga.SegundosDeRecuperacion);
                    float recto = golpe * (1f - vuelta);
                    CuerpoPlaga.Girar(latigo[0], 30f * carga * (1f - golpe) - 150f * recto);
                    for (int i = 1; i < N; i++) CuerpoPlaga.Girar(latigo[i], 12f * carga * (1f - golpe) - 15f * recto);
                }
                else if (clip != Vida.Clips.Morir)
                    for (int i = 1; i < N; i++) CuerpoPlaga.Girar(latigo[i], 3f * Mathf.Sin(t * 2.6f - i * 0.6f), 0f, 3f * Mathf.Sin(t * 1.7f - i * 0.5f));
            });
            // Revolea el latigo: la mano dibuja circulos en alto y la cabeza la sigue; la otra va a la cadera.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 4.7f), k = Mathf.Cos(t * 4.7f);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -145f + 35f * s, 0f, 30f + 40f * k); CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -40f - 25f * k);
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, 15f, 0f, -35f); CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -85f);
                CuerpoPlaga.Girar(b.Columna, -6f + 5f * s, 14f * k, 7f * s);
                CuerpoPlaga.Girar(b.Cabeza, -12f - 8f * s, 25f * k);
                for (int i = 0; i < N; i++) CuerpoPlaga.Girar(latigo[i], i == 0 ? -40f : 7f * Mathf.Sin(t * 4.7f - i * 0.55f), 0f, 5f * Mathf.Cos(t * 4.7f - i * 0.55f));
            };
            return c;
        }
    }
}
