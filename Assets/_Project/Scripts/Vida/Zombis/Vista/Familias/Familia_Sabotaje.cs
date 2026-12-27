using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Sabotaje: piel palida y trapos violeta. Cada uno carga a la vista lo que te arruina: tu municion, tu arma, el metal, el peso, el tiempo.
    public static class VistaSabotaje
    {
        static readonly Color Piel = new Color(0.72f, 0.72f, 0.66f), Ropa = new Color(0.2f, 0.14f, 0.23f);
        static readonly Color Oro = new Color(1f, 0.74f, 0.2f), Rojo = new Color(1f, 0.25f, 0.05f), Azul = new Color(0.45f, 0.62f, 1f);
        static readonly Color Violeta = new Color(0.66f, 0.3f, 0.85f), Cian = new Color(0.60f, 0.95f, 1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 57: return Desarmador(f, padre);
                case 58: return Magnetico(f, padre);
                case 59: return Pozo(f, padre);
                case 60: return Cronofago(f, padre);
                default: return Ladron(f, padre);
            }
        }

        static Material Cromo(CuerpoPlaga c) => c.Color_("cromo", new Color(0.75f, 0.76f, 0.8f), 0.85f);
        static Material Cobre(CuerpoPlaga c) => c.Color_("cobre", new Color(0.72f, 0.42f, 0.18f), 0.7f);
        static Material Hollin(CuerpoPlaga c) => c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
        static Material Lona(CuerpoPlaga c) => c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);

        // Ladron: chico y doblado bajo una bolsa de botin enorme, con la boca atada y balas asomando; antifaz y dedos de ganzua.
        static CuerpoPlaga Ladron(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.8f);
            c.Estilo = EstiloDeGolpe.Zarpazo; c.BrazosAlFrente = false;
            var lona = Lona(c); var cobre = Cobre(c); var hollin = Hollin(c);
            float g = c.Grosor, r = c.RadioCabeza, alto = c.Alto, saco = alto * 0.27f;
            var bolsa = c.Hueso(c.Pecho, "Bolsa", new Vector3(0f, c.LargoTorso * 0.5f, -g * 0.9f));
            var centro = new Vector3(0f, saco * 0.55f, -saco * 0.75f);
            c.Pieza(bolsa, CuerpoPlaga.Esfera(saco), lona, centro, null, new Vector3(1.05f, 1.15f, 0.95f));
            c.Pieza(bolsa, CuerpoPlaga.Esfera(saco * 0.6f), lona, centro + new Vector3(saco * 0.55f, -saco * 0.55f, 0f));
            var boca = centro + new Vector3(0f, saco * 1.15f, 0f);
            c.Pieza(bolsa, CuerpoPlaga.Cono(saco * 0.45f, saco * 0.16f, saco * 0.45f, 8), lona, boca);
            c.Pieza(bolsa, CuerpoPlaga.Aro(saco * 0.19f, saco * 0.1f), hollin, boca + new Vector3(0f, saco * 0.24f, 0f));
            c.Pieza(bolsa, CuerpoPlaga.Cono(saco * 0.16f, saco * 0.5f, saco * 0.4f, 8), lona, boca + new Vector3(0f, saco * 0.45f, 0f));
            for (int i = 0; i < 7; i++)
            {
                var rot = Quaternion.Euler(0f, i * 51f, 24f + 9f * (i % 3));
                var p = boca + new Vector3(0f, saco * 0.55f, 0f) + rot * new Vector3(0f, saco * 0.3f, 0f);
                c.Pieza(bolsa, CuerpoPlaga.Cono(g * 0.22f, g * 0.22f, saco * 0.4f, 6), cobre, p, rot.eulerAngles);
                c.Senal(bolsa, CuerpoPlaga.Cono(g * 0.22f, 0.004f, saco * 0.2f, 6), Oro, p + rot * new Vector3(0f, saco * 0.3f, 0f), rot.eulerAngles);
            }
            for (int i = 0; i < 9; i++)
            {
                var q = Quaternion.Euler(0f, i * 40f, 0f);
                c.Pieza(c.Cadera, CuerpoPlaga.Cono(g * 0.2f, g * 0.08f, g * 1.3f, 5), cobre, q * new Vector3(0f, -g * 0.2f, c.AnchoCadera * 0.75f), new Vector3(0f, i * 40f, 0f));
            }
            c.Pieza(c.Cabeza, CuerpoPlaga.Caja(r * 2.05f, r * 0.45f, r * 0.5f), hollin, new Vector3(0f, r * 0.95f, r * 0.62f));
            for (int lado = -1; lado <= 1; lado += 2)
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.3f, 0.005f, r * 1.7f, 5), c.Piel, new Vector3(lado * r * 1.35f, r * 1.25f, -r * 0.1f), new Vector3(-20f, 0f, -lado * 62f));
            foreach (var brazo in c.Brazos)
                for (int i = -1; i <= 1; i++)
                {
                    c.Pieza(brazo.Pie, CuerpoPlaga.Cono(g * 0.14f, g * 0.1f, alto * 0.1f, 5), c.Hueso_, new Vector3(i * g * 0.35f, -alto * 0.08f, 0f), new Vector3(0f, 0f, i * 12f));
                    c.Pieza(brazo.Pie, CuerpoPlaga.Cono(g * 0.1f, 0.003f, alto * 0.06f, 5), c.Hueso_, new Vector3(i * g * 0.5f, -alto * 0.14f, g * 0.35f), new Vector3(-75f, 0f, 0f));
                }
            c.Extras.Add((b, clip, t, m) =>
            {
                float bote = clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr ? Mathf.Sin(m * 9f) : 0f;
                bolsa.localScale = Vector3.one * (1f + 0.04f * bote);
                CuerpoPlaga.Girar(bolsa, 6f * bote, 0f, 5f * bote);
                if (clip == Vida.Clips.Atacar) bolsa.localScale = Vector3.one * (1f + 0.22f * Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe));
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Anda en puntas de pie sin moverse, mira de golpe por encima de cada hombro y se frota las manos.
                float paso = Mathf.Sin(t * 7.9f);
                for (int i = 0; i < 2; i++)
                {
                    float sube = Mathf.Max(0f, i == 0 ? paso : -paso), lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(c.Patas[i].Cadera, -48f * sube); CuerpoPlaga.Girar(c.Patas[i].Rodilla, 78f * sube);
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, -62f + 9f * Mathf.Sin(t * 15f + i * Mathf.PI), 0f, -lado * 16f);
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -68f - 24f * Mathf.Sin(t * 15f + i * Mathf.PI), 0f, -lado * 24f);
                }
                float mira = Mathf.Clamp(Mathf.Sin(t * 2.6f) * 3f, -1f, 1f);
                CuerpoPlaga.Girar(b.Cabeza, -18f, 72f * mira, 8f * mira);
                CuerpoPlaga.Girar(b.Columna, 0f, 14f * mira);
            };
            return c;
        }

        // Desarmador: alto y seco, un latigo de vertebras por mano derecha, una tenaza en la izquierda y fusiles robados cruzados a la espalda.
        static CuerpoPlaga Desarmador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.75f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false;
            var cromo = Cromo(c); var hollin = Hollin(c); var lona = Lona(c);
            float g = c.Grosor, alto = c.Alto, tramo = alto * 0.125f;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var rot = Quaternion.Euler(0f, 0f, -lado * 42f);
                var medio = new Vector3(0f, c.LargoTorso * 0.55f, -g * (1.35f + 0.3f * lado));
                float largo = alto * 0.68f;
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 0.45f, largo * 0.55f, g * 0.55f), hollin, medio, rot.eulerAngles);
                c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * 0.18f, g * 0.18f, largo * 0.38f, 6), cromo, medio + rot * new Vector3(0f, largo * 0.45f, 0f), rot.eulerAngles);
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 0.7f, largo * 0.2f, g * 0.45f), lona, medio + rot * new Vector3(0f, -largo * 0.35f, 0f), rot.eulerAngles);
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 1.1f, g * 0.45f, g * 0.45f), hollin, medio + rot * new Vector3(lado * g * 0.6f, -largo * 0.1f, 0f), rot.eulerAngles);
            }
            // Tenaza en la mano izquierda.
            var mano = c.Brazos[0].Pie;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                c.Pieza(mano, CuerpoPlaga.Caja(g * 0.3f, alto * 0.13f, g * 0.6f), cromo, new Vector3(lado * g * 0.75f, -alto * 0.08f, 0f), new Vector3(0f, 0f, lado * 26f));
                c.Pieza(mano, CuerpoPlaga.Cono(g * 0.28f, 0.004f, alto * 0.11f, 5), cromo, new Vector3(lado * g * 0.7f, -alto * 0.18f, 0f), new Vector3(0f, 0f, 180f + lado * 40f));
            }
            var latigo = new Transform[7];
            var anterior = c.Brazos[1].Pie;
            float[] reposo = { -22f, -24f, -24f, -18f, -10f, -10f, -14f };
            for (int i = 0; i < latigo.Length; i++)
            {
                var s = latigo[i] = c.Hueso(anterior, "Latigo" + i, i == 0 ? new Vector3(0f, -g * 0.5f, 0f) : new Vector3(0f, -tramo, 0f), new Vector3(reposo[i], 0f, 0f));
                float grueso = g * (0.34f - 0.032f * i);
                c.Pieza(s, CuerpoPlaga.Cono(grueso, grueso * 0.8f, tramo * 0.92f, 6), c.Hueso_, new Vector3(0f, -tramo * 0.5f, 0f));
                c.Pieza(s, CuerpoPlaga.Caja(grueso * 3.4f, grueso * 0.8f, grueso * 1.1f), c.Hueso_, new Vector3(0f, -tramo * 0.15f, 0f));
                anterior = s;
            }
            c.Senal(latigo[6], CuerpoPlaga.Esfera(g * 0.4f), Rojo, new Vector3(0f, -tramo, 0f));
            c.Senal(latigo[6], CuerpoPlaga.Cono(g * 0.3f, 0.004f, alto * 0.09f, 5), Rojo, new Vector3(0f, -tramo - alto * 0.05f, 0f), new Vector3(180f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip != Vida.Clips.Atacar) return;
                float carga = CuerpoPlaga.Suave(Mathf.Clamp01(t / b.Aviso)), golpe = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                float vuelta = CuerpoPlaga.Suave(Mathf.Clamp01((t - b.Aviso - CuerpoPlaga.SegundosDeGolpe) / CuerpoPlaga.SegundosDeRecuperacion));
                for (int i = 0; i < latigo.Length; i++)
                {
                    float atras = Mathf.Lerp(reposo[i], 24f, carga), recto = Mathf.Lerp(atras, -1f, golpe);
                    latigo[i].localRotation = Quaternion.Euler(Mathf.Lerp(recto, reposo[i], vuelta), 0f, 0f);
                    latigo[i].localScale = new Vector3(1f, 1f, 1f);
                }
                latigo[0].localScale = Vector3.one * (1f + 0.5f * golpe * (1f - vuelta));
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Revolea el latigo en circulos sobre la cabeza, chasquea la tenaza y marca el compas con un pie.
                float a = t * 5.2f;
                CuerpoPlaga.Girar(c.Brazos[1].Cadera, -142f + 34f * Mathf.Cos(a), 0f, 38f * Mathf.Sin(a));
                CuerpoPlaga.Girar(c.Brazos[1].Rodilla, -18f);
                for (int i = 0; i < latigo.Length; i++) CuerpoPlaga.Girar(latigo[i], 10f * Mathf.Sin(a - i * 0.7f), 0f, 14f * Mathf.Cos(a - i * 0.7f));
                CuerpoPlaga.Girar(b.Columna, 6f * Mathf.Cos(a), 0f, -9f * Mathf.Sin(a));
                CuerpoPlaga.Girar(b.Cabeza, -14f, 28f * Mathf.Sin(a - 1f));
                CuerpoPlaga.Girar(c.Brazos[0].Cadera, -48f);
                CuerpoPlaga.Girar(c.Brazos[0].Rodilla, -58f - 42f * Mathf.Abs(Mathf.Sin(t * 3.4f)));
                float pie = Mathf.Max(0f, Mathf.Sin(t * 1.7f));
                CuerpoPlaga.Girar(c.Patas[0].Cadera, -34f * pie); CuerpoPlaga.Girar(c.Patas[0].Rodilla, 22f * pie);
            };
            return c;
        }

        // Magnetico: un iman de herradura mas ancho que los hombros montado sobre la cabeza y chatarra girando alrededor.
        static CuerpoPlaga Magnetico(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.15f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            var cromo = Cromo(c); var hollin = Hollin(c); var cobre = Cobre(c);
            float g = c.Grosor, alto = c.Alto, radio = alto * 0.27f;
            var iman = c.Hueso(c.Pecho, "Iman", new Vector3(0f, c.LargoTorso * 0.55f + radio * 1.45f, -g * 1.1f));
            // La herradura: medio aro por tramos, con las puntas hacia arriba.
            for (int i = 0; i <= 8; i++)
            {
                float ang = 180f + i * 22.5f;
                var q = Quaternion.Euler(0f, 0f, ang);
                c.Pieza(iman, CuerpoPlaga.Caja(g * 1.25f, radio * 0.46f, g * 1.2f), hollin, q * new Vector3(radio, 0f, 0f), new Vector3(0f, 0f, ang));
            }
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var x = lado * radio;
                c.Pieza(iman, CuerpoPlaga.Caja(g * 1.25f, radio * 0.6f, g * 1.2f), hollin, new Vector3(x, radio * 0.3f, 0f));
                c.Pieza(iman, CuerpoPlaga.Caja(g * 1.35f, radio * 0.45f, g * 1.3f), cromo, new Vector3(x, radio * 0.8f, 0f));
                c.Senal(iman, CuerpoPlaga.Caja(g * 1.1f, g * 0.45f, g * 1.05f), Azul, new Vector3(x, radio * 1.1f, 0f));
                for (int i = 0; i < 3; i++)
                    c.Pieza(iman, CuerpoPlaga.Aro(g * 0.95f, g * 0.25f), cobre, new Vector3(x, radio * (0.05f + 0.18f * i), 0f));
            }
            c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 0.8f, radio * 0.75f, g * 0.8f), hollin, new Vector3(0f, c.LargoTorso * 0.55f, -g * 1.1f));
            var orbita = c.Hueso(c.Columna, "Orbita", new Vector3(0f, c.LargoTorso * 0.3f, 0f));
            for (int i = 0; i < 8; i++)
            {
                var q = Quaternion.Euler(0f, i * 45f, 0f);
                var p = q * new Vector3(0f, Mathf.Sin(i * 2.3f) * alto * 0.13f, alto * (0.36f + 0.03f * (i % 2)));
                var malla = i % 3 == 0 ? CuerpoPlaga.Aro(g * 0.55f, g * 0.25f) : i % 3 == 1 ? CuerpoPlaga.Caja(g * 0.9f, g * 0.35f, g * 0.6f) : CuerpoPlaga.Cono(g * 0.35f, g * 0.35f, g * 1.1f, 6);
                c.Pieza(orbita, malla, i % 2 == 0 ? cromo : cobre, p, new Vector3(i * 37f, i * 45f, i * 61f));
            }
            foreach (var brazo in c.Brazos)
                c.Pieza(brazo.Rodilla, CuerpoPlaga.Caja(g * 1.3f, c.LargoBrazo * 0.3f, g * 1.3f), cromo, new Vector3(0f, -c.LargoBrazo * 0.32f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) return;
                float fuerza = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                CuerpoPlaga.Girar(orbita, 0f, t * (50f + 190f * fuerza) + m * 20f);
                orbita.localScale = Vector3.one * (1f + 0.35f * fuerza);
                if (clip != Vida.Clips.Atacar || t < b.Aviso) return;
                // Mientras dura el campo: brazos abiertos en cruz y el iman vibrando.
                float k = Mathf.Clamp01((t - b.Aviso) / 0.3f);
                for (int i = 0; i < 2; i++) { float lado = i == 0 ? -1f : 1f; CuerpoPlaga.Girar(c.Brazos[i].Cadera, -20f * k, 0f, lado * 78f * k); }
                CuerpoPlaga.Girar(iman, 0f, 0f, 4f * Mathf.Sin(t * 33f) * k);
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Tira de lo que no se ve: un brazo arriba y el otro abajo, gira la cintura despacio y clava un pie al costado.
                float s = Mathf.Sin(t * 1.9f);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, -45f * lado * Mathf.Cos(t * 1.9f), 0f, lado * (85f + 55f * lado * s));
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -70f * Mathf.Max(0f, lado * s));
                }
                CuerpoPlaga.Girar(b.Columna, 0f, 34f * s);
                CuerpoPlaga.Girar(b.Cabeza, 22f * Mathf.Sin(t * 3.8f), -20f * s);
                float abre = Mathf.Max(0f, Mathf.Sin(t * 1.9f + 1.6f));
                CuerpoPlaga.Girar(c.Patas[1].Cadera, 0f, 0f, 32f * abre * abre);
                CuerpoPlaga.Girar(iman, 0f, 18f * s);
            };
            return c;
        }

        // Pozo de gravedad: bestia cuadrupeda que lleva sobre el lomo una esfera negra enorme, sostenida por cuatro cuernos, con dos aros.
        static CuerpoPlaga Pozo(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.1f);
            c.Estilo = EstiloDeGolpe.Canalizar;
            var hollin = Hollin(c); var cromo = Cromo(c);
            float g = c.Grosor, alto = c.Alto, lomo = c.Lomo, radio = alto * 0.27f;
            var nucleo = c.Hueso(c.Columna, "Nucleo", new Vector3(0f, alto * 0.62f, lomo * 0.35f));
            var esfera = KitDeEnemigo.Nodo(nucleo, "Esfera", Vector3.zero);
            c.Pieza(esfera, CuerpoPlaga.Esfera(radio), hollin, Vector3.zero);
            for (int i = 0; i < 6; i++)
            {
                var q = Quaternion.Euler(i * 60f, i * 47f, 0f);
                c.Senal(esfera, CuerpoPlaga.Esfera(radio * 0.14f), Violeta, q * new Vector3(0f, radio * 0.96f, 0f));
            }
            var aroA = c.Hueso(nucleo, "AroA", Vector3.zero, new Vector3(22f, 0f, 30f));
            var aroB = c.Hueso(nucleo, "AroB", Vector3.zero, new Vector3(-55f, 0f, -35f));
            c.Pieza(aroA, CuerpoPlaga.Aro(radio * 1.55f, radio * 0.14f), cromo, Vector3.zero);
            c.Senal(aroB, CuerpoPlaga.Aro(radio * 1.28f, radio * 0.08f), Violeta, Vector3.zero);
            for (int i = 0; i < 4; i++)
            {
                float lx = i % 2 == 0 ? -1f : 1f, lz = i < 2 ? 1f : -1f;
                var pie = new Vector3(lx * c.Ancho * 0.45f, g * 0.9f, lomo * 0.35f + lz * lomo * 0.28f);
                var codo = new Vector3(lx * radio * 1.35f, alto * 0.4f, lomo * 0.35f + lz * radio * 1.1f);
                var punta = new Vector3(lx * radio * 0.85f, alto * 0.62f, lomo * 0.35f + lz * radio * 0.75f);
                Cuerno(c, c.Columna, pie, codo, g * 0.5f, g * 0.32f);
                Cuerno(c, c.Columna, codo, punta, g * 0.32f, g * 0.05f);
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) { esfera.localScale = Vector3.one * (1f - 0.6f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte)); return; }
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                esfera.localPosition = Vector3.up * (Mathf.Sin(t * 2.1f) * alto * 0.03f + carga * alto * 0.12f);
                esfera.localScale = Vector3.one * (1f + 0.25f * carga);
                CuerpoPlaga.Girar(aroA, 0f, t * (60f + 300f * carga));
                CuerpoPlaga.Girar(aroB, 0f, -t * (95f + 300f * carga));
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Se hamaca para que la esfera no se le caiga: levanta una mano y la otra hacia afuera y revuelve la cabeza en circulos.
                float s = Mathf.Sin(t * 3.1f);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f, sube = Mathf.Max(0f, lado * s);
                    CuerpoPlaga.Girar(c.Patas[i].Cadera, -18f * sube, 0f, lado * 46f * sube); CuerpoPlaga.Girar(c.Patas[i].Rodilla, 62f * sube);
                }
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, 13f * s);
                CuerpoPlaga.Girar(b.Cuello, -22f * Mathf.Cos(t * 4.4f), 34f * Mathf.Sin(t * 4.4f));
                CuerpoPlaga.Girar(b.Cabeza, 0f, 0f, 30f * Mathf.Sin(t * 2.2f));
                CuerpoPlaga.Girar(nucleo, 0f, 0f, -18f * s);
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(c.Cola[i], -24f * Mathf.Abs(s), 0f);
            };
            return c;
        }

        static void Cuerno(CuerpoPlaga c, Transform hueso, Vector3 a, Vector3 b, float ra, float rb)
        {
            var d = b - a;
            c.Pieza(hueso, CuerpoPlaga.Cono(ra, rb, d.magnitude, 6), c.Hueso_, (a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, d).eulerAngles);
        }

        // Cronofago: gusano que lleva parada en el lomo una esfera de reloj con sus agujas y un reloj de arena en la punta de la cola.
        static CuerpoPlaga Cronofago(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Piel, Ropa);
            c.Estilo = EstiloDeGolpe.Rugir;
            var cromo = Cromo(c); var cobre = Cobre(c); var hollin = Hollin(c);
            float g = c.Grosor, r = c.RadioCabeza, alto = c.Alto, radio = alto * 0.45f;
            var dial = c.Hueso(c.Cuerpo[3], "Dial", new Vector3(0f, g * 0.45f + radio, -c.Paso_ * 0.5f));
            c.Pieza(dial, CuerpoPlaga.Aro(radio, radio * 0.14f), cobre, Vector3.zero, new Vector3(90f, 0f, 0f));
            c.Pieza(dial, CuerpoPlaga.Aro(radio * 0.66f, radio * 0.05f), cromo, Vector3.zero, new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 12; i++)
            {
                var q = Quaternion.Euler(0f, 0f, i * 30f);
                c.Pieza(dial, CuerpoPlaga.Caja(radio * 0.07f, radio * (i % 3 == 0 ? 0.3f : 0.18f), radio * 0.09f), cromo, q * new Vector3(0f, radio * 0.83f, 0f), new Vector3(0f, 0f, i * 30f));
                if (i % 3 == 0) c.Senal(dial, CuerpoPlaga.Esfera(radio * 0.08f), Cian, q * new Vector3(0f, radio * 1.12f, 0f));
            }
            var horas = c.Hueso(dial, "AgujaHoras", Vector3.zero, new Vector3(0f, 0f, -60f));
            var minutos = c.Hueso(dial, "AgujaMinutos", Vector3.zero, new Vector3(0f, 0f, 60f));
            c.Pieza(horas, CuerpoPlaga.Caja(radio * 0.11f, radio * 0.45f, radio * 0.06f), hollin, new Vector3(0f, radio * 0.2f, radio * 0.06f));
            c.Pieza(minutos, CuerpoPlaga.Caja(radio * 0.07f, radio * 0.72f, radio * 0.05f), hollin, new Vector3(0f, radio * 0.33f, -radio * 0.06f));
            c.Senal(dial, CuerpoPlaga.Esfera(radio * 0.13f), Cian, Vector3.zero);
            var arena = c.Hueso(c.Cuerpo[8], "RelojDeArena", new Vector3(0f, g * 1.15f, -c.Paso_));
            c.Pieza(arena, CuerpoPlaga.Cono(g * 0.65f, g * 0.08f, g * 0.95f, 8), cromo, new Vector3(0f, -g * 0.48f, 0f));
            c.Pieza(arena, CuerpoPlaga.Cono(g * 0.08f, g * 0.65f, g * 0.95f, 8), cromo, new Vector3(0f, g * 0.48f, 0f));
            for (int s = -1; s <= 1; s += 2) c.Pieza(arena, CuerpoPlaga.Cono(g * 0.85f, g * 0.85f, g * 0.18f, 8), cobre, new Vector3(0f, s * g * 1.02f, 0f));
            // Mandibulas de engranaje.
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var centro = new Vector3(lado * r * 1.05f, -r * 0.1f, r * 0.35f);
                c.Pieza(c.Cabeza, CuerpoPlaga.Aro(r * 0.6f, r * 0.24f), cobre, centro, new Vector3(0f, 0f, 90f));
                for (int i = 0; i < 8; i++)
                {
                    var q = Quaternion.Euler(i * 45f, 0f, 0f);
                    c.Pieza(c.Cabeza, CuerpoPlaga.Caja(r * 0.2f, r * 0.26f, r * 0.18f), cobre, centro + q * new Vector3(0f, r * 0.8f, 0f), new Vector3(i * 45f, 0f, 0f));
                }
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) return;
                float vel = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                // Durante el ataque las agujas se disparan; si no, avanzan a saltos.
                CuerpoPlaga.Girar(minutos, 0f, 0f, clip == Vida.Clips.Atacar ? -t * t * 420f * vel : -Mathf.Floor(t * 2f) * 30f);
                CuerpoPlaga.Girar(horas, 0f, 0f, clip == Vida.Clips.Atacar ? -t * 90f : -Mathf.Floor(t * 0.5f) * 30f);
                dial.localScale = Vector3.one * (1f + 0.18f * vel);
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Gira sobre el piso como una aguja de reloj, a saltos: todo el cuerpo corre en circulo y la cabeza marca cada hora.
                float hora = Mathf.Floor(t * 5f) * 30f * Mathf.Deg2Rad;
                c.Cadera.localPosition += new Vector3(Mathf.Cos(hora), 0f, Mathf.Sin(hora)) * (c.Paso_ * 2f);
                float tic = Mathf.Round(Mathf.Sin(t * 3.7f) * 2f) * 0.5f;
                CuerpoPlaga.Girar(c.Cuerpo[1], 0f, 0f, 16f * tic);
                CuerpoPlaga.Girar(c.Cabeza, 0f, 18f * tic, 40f * tic);
                CuerpoPlaga.Girar(c.Cuerpo[6], 0f, -30f * tic);
                CuerpoPlaga.Girar(arena, 0f, 0f, 180f * CuerpoPlaga.Suave(Mathf.Clamp01(Mathf.Repeat(t, 2.4f) - 1.4f)));
            };
            return c;
        }
    }
}
