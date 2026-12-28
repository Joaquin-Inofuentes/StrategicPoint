using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Fuego: piel chamuscada y brasa. Cada tipo lleva a la vista de donde sale el fuego.
    public static class VistaFuego
    {
        static readonly Color Piel = new Color(0.34f, 0.19f, 0.15f), Ropa = new Color(0.2f, 0.12f, 0.08f);
        static readonly Color Naranja = new Color(1f, 0.38f, 0.03f), Amarillo = new Color(1f, 0.82f, 0.18f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 17: return Antorcha(f, padre);
                case 18: return Brasero(f, padre);
                case 19: return Zanjero(f, padre);
                case 20: return Magmatico(f, padre);
                default: return Lanzallamas(f, padre);
            }
        }

        // Llama viva: nace en su base, crece hacia su +Y y late; al morir se apaga.
        static Transform Llama(CuerpoPlaga c, Transform hueso, Vector3 pos, float radio, float alto, Vector3? rot = null)
        {
            var n = KitDeEnemigo.Nodo(hueso, "Llama", pos, rot);
            c.Senal(n, CuerpoPlaga.Cono(radio, radio * 0.06f, alto, 6), Naranja, new Vector3(0f, alto * 0.5f, 0f));
            c.Senal(n, CuerpoPlaga.Cono(radio * 0.55f, radio * 0.04f, alto * 0.65f, 5), Amarillo, new Vector3(radio * 0.5f, alto * 0.3f, radio * 0.45f));
            c.ColorDeSenal = Naranja;
            float fase = pos.x * 17f + pos.y * 11f + pos.z * 7f;
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) { n.localScale = Vector3.one * Mathf.Max(0.05f, 1f - t / CuerpoPlaga.SegundosDeMuerte); return; }
                float g = Mathf.Sin(t * 11f + fase);
                n.localScale = new Vector3(1f - 0.1f * g, 1f + 0.22f * g, 1f - 0.1f * g);
                CuerpoPlaga.Girar(n, 6f * Mathf.Sin(t * 7f + fase), 0f, 8f * Mathf.Sin(t * 5.3f + fase));
            });
            return n;
        }

        // 16: dos tanques con cupula en la espalda, manguera y una lanza larga sostenida con las dos manos.
        static CuerpoPlaga Lanzallamas(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.15f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            var hierro = c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);
            float r = c.Grosor * 1.05f, alto = c.LargoTorso * 1.25f;
            for (int i = -1; i <= 1; i += 2)
            {
                var p = new Vector3(i * r * 1.05f, c.LargoTorso * 0.3f, -c.Grosor - r);
                c.Pieza(c.Pecho, CuerpoPlaga.Cono(r, r, alto, 10), hierro, p);
                c.Pieza(c.Pecho, CuerpoPlaga.Esfera(r), hierro, p + Vector3.up * (alto * 0.5f));
                c.Pieza(c.Pecho, CuerpoPlaga.Aro(r * 1.05f, 0.04f), c.Oscuro, p + Vector3.up * (alto * 0.2f));
                c.Senal(c.Pecho, CuerpoPlaga.Esfera(r * 0.28f), Amarillo, p + Vector3.up * (alto * 0.5f + r));
            }
            c.Pieza(c.Pecho, CuerpoPlaga.Caja(0.06f, 0.06f, c.Grosor * 3.2f), c.Oscuro, new Vector3(c.AnchoHombros * 0.42f, -c.LargoTorso * 0.2f, -c.Grosor * 0.3f));
            var lanza = KitDeEnemigo.Nodo(c.Columna, "Lanza", new Vector3(c.Grosor * 0.6f, c.LargoTorso * 0.34f, c.Grosor * 2.2f), new Vector3(-12f, 0f, 0f));
            float largo = c.Alto * 0.72f;
            c.Pieza(lanza, CuerpoPlaga.Caja(0.11f, 0.11f, largo), hierro, new Vector3(0f, 0f, largo * 0.28f));
            c.Pieza(lanza, CuerpoPlaga.Caja(0.17f, 0.2f, 0.26f), c.Oscuro, new Vector3(0f, -0.04f, 0f));
            c.Pieza(lanza, CuerpoPlaga.Cono(0.06f, 0.14f, 0.24f, 10), c.Oscuro, new Vector3(0f, 0f, largo * 0.78f + 0.1f), new Vector3(90f, 0f, 0f));
            Llama(c, lanza, new Vector3(0f, -0.02f, largo * 0.78f + 0.2f), 0.06f, 0.24f, new Vector3(50f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) return;
                float v = 7f * Mathf.Sin(t * 2f);   // el peso de la lanza: nunca queda dura
                c.Brazos[0].Pose(-48f + v, -52f); CuerpoPlaga.Girar(c.Brazos[0].Cadera, 0f, 0f, 22f);
                c.Brazos[1].Pose(-12f - v, -78f);
            });
            // Purga la boquilla: barre de lado a lado con todo el torso, la cabeza acompanando.
            c.ClipPropioFn = (b, t) => { float g = Mathf.Sin(t * 1.9f); CuerpoPlaga.Girar(b.Columna, 0f, 34f * g); CuerpoPlaga.Girar(b.Pecho, 0f, 16f * g, -5f * g); CuerpoPlaga.Girar(b.Cabeza, 8f * Mathf.Abs(g), -20f * g); };
            return c;
        }

        // 17: flaco y largo, con una llamarada mas alta que la cabeza y fuego en los brazos.
        static CuerpoPlaga Antorcha(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.7f);
            c.Estilo = EstiloDeGolpe.Embestir; c.BrazosAlFrente = false;
            float rc = c.RadioCabeza;
            Llama(c, c.Cabeza, new Vector3(0f, rc * 1.2f, 0f), rc * 1.5f, c.Alto * 0.42f);
            Llama(c, c.Cabeza, new Vector3(rc * 0.9f, rc * 0.8f, -rc * 0.4f), rc * 0.8f, c.Alto * 0.24f, new Vector3(-20f, 0f, -32f));
            Llama(c, c.Cabeza, new Vector3(-rc * 0.9f, rc * 0.8f, -rc * 0.4f), rc * 0.8f, c.Alto * 0.2f, new Vector3(-20f, 0f, 36f));
            Llama(c, c.Pecho, new Vector3(0f, c.LargoTorso * 0.25f, -c.Grosor * 1.2f), c.Grosor * 1.4f, c.Alto * 0.34f, new Vector3(-38f, 0f, 0f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                Llama(c, c.Brazos[i].Rodilla, new Vector3(lado * 0.04f, -c.LargoBrazo * 0.4f, 0f), c.Grosor * 1.2f, c.Alto * 0.22f, new Vector3(0f, 0f, -lado * 62f));
                Llama(c, c.Brazos[i].Cadera, new Vector3(lado * 0.03f, 0f, 0f), c.Grosor, c.Alto * 0.18f, new Vector3(-15f, 0f, -lado * 25f));
                c.Senal(c.Columna, CuerpoPlaga.Caja(0.03f, c.LargoTorso * 0.4f, 0.02f), Naranja, new Vector3(lado * c.Grosor * 0.4f, c.LargoTorso * 0.3f, c.Grosor * 0.8f), new Vector3(0f, 0f, lado * 18f));
            }
            c.ColorDeSenal = Naranja;
            c.Extras.Add((b, clip, t, m) => { if (clip != Vida.Clips.Morir) for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(c.Brazos[i].Cadera, 0f, 0f, (i == 0 ? -1f : 1f) * 30f); });
            // Se retuerce: los brazos aletean hacia los costados a destiempo y la cabeza se sacude, rapido e irregular.
            c.ClipPropioFn = (b, t) =>
            {
                CuerpoPlaga.Girar(c.Brazos[0].Cadera, -35f * Mathf.Sin(t * 6.3f), 0f, -55f - 50f * Mathf.Sin(t * 8.7f));
                CuerpoPlaga.Girar(c.Brazos[1].Cadera, -35f * Mathf.Sin(t * 7.9f + 2f), 0f, 55f + 50f * Mathf.Sin(t * 5.1f + 1f));
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -50f - 40f * Mathf.Sin(t * 10f + i * 3f));
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, 16f * Mathf.Sin(t * 4.4f));
                CuerpoPlaga.Girar(b.Cabeza, 14f * Mathf.Sin(t * 9.4f), 0f, 26f * Mathf.Sin(t * 6.9f));
            };
            return c;
        }

        // 18: bajo, ancho y doblado bajo un brasero enorme que sostiene sobre la cabeza.
        static CuerpoPlaga Brasero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.45f);
            c.Estilo = EstiloDeGolpe.Rugir; c.BrazosAlFrente = false;
            var hierro = c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);
            float boca = c.Alto * 0.45f, hondo = c.Alto * 0.17f;
            var plato = KitDeEnemigo.Nodo(c.Pecho, "Brasero", new Vector3(0f, c.LargoTorso * 0.5f + c.Alto * 0.25f, c.Alto * 0.02f), new Vector3(-f.Proporciones[7] * 40f, 0f, 0f));
            c.Pieza(plato, CuerpoPlaga.Cono(boca * 0.5f, boca, hondo, 14), hierro, Vector3.zero);
            c.Pieza(plato, CuerpoPlaga.Aro(boca, 0.07f), c.Oscuro, new Vector3(0f, hondo * 0.5f, 0f));
            for (int i = 0; i < 7; i++)
            {
                float a = i * 2.39996f, k = boca * 0.72f * Mathf.Sqrt((i + 0.4f) / 7f);
                var p = new Vector3(Mathf.Cos(a) * k, hondo * 0.5f, Mathf.Sin(a) * k);
                c.Senal(plato, CuerpoPlaga.Esfera(boca * 0.17f), i % 2 == 0 ? Naranja : Amarillo, p);
                if (i % 2 == 0) Llama(c, plato, p, boca * 0.14f, c.Alto * (0.2f - 0.015f * i));
            }
            for (int i = -1; i <= 1; i += 2)
            {
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(0.07f, c.Alto * 0.3f, 0.07f), c.Oscuro, new Vector3(i * c.AnchoHombros * 0.46f, c.LargoTorso * 0.5f + c.Alto * 0.11f, 0f), new Vector3(-12f, 0f, -i * 6f));
                for (int k = 0; k < 4; k++)   // cadenas colgando del borde
                    c.Pieza(plato, CuerpoPlaga.Esfera(0.045f), c.Oscuro, new Vector3(i * boca * 0.95f, -0.08f * k, 0f));
            }
            c.ColorDeSenal = Naranja;
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir) return;
                for (int i = 0; i < 2; i++) { c.Brazos[i].Pose(-150f + 7f * Mathf.Sin(t * 2f + i), -35f); CuerpoPlaga.Girar(c.Brazos[i].Cadera, 0f, 0f, (i == 0 ? -1f : 1f) * 22f); }
                if (clip == Vida.Clips.Atacar) plato.localScale = Vector3.one * (1f + 0.18f * Mathf.Clamp01(t / b.Aviso));
            });
            // Aviva las brasas pisando fuerte, un pie y despues el otro.
            c.ClipPropioFn = (b, t) =>
            {
                float g = Mathf.Sin(t * 4.2f);
                for (int i = 0; i < 2; i++) { float k = Mathf.Max(0f, i == 0 ? g : -g); CuerpoPlaga.Girar(c.Patas[i].Cadera, -55f * k); CuerpoPlaga.Girar(c.Patas[i].Rodilla, 80f * k); CuerpoPlaga.Girar(c.Patas[i].Pie, -25f * k); }
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, 11f * g);
            };
            return c;
        }

        // 19: muy encorvado, brazos largos, pala ancha de mango larguisimo hasta el piso y bidon atravesado en la espalda.
        static CuerpoPlaga Zanjero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.95f);
            c.Estilo = EstiloDeGolpe.Pisoton; c.BrazosAlFrente = false;
            var hierro = c.Color_("fz_hierro", new Color(0.42f, 0.2f, 0.12f), 0.55f);
            float r = c.Grosor * 1.5f, ancho = c.Alto * 0.72f;
            var bidon = new Vector3(0f, c.LargoTorso * 0.4f, -c.Grosor - r);
            c.Pieza(c.Pecho, CuerpoPlaga.Cono(r, r, ancho, 10), hierro, bidon, new Vector3(0f, 0f, 90f));
            for (int i = -1; i <= 1; i += 2)
            {
                c.Pieza(c.Pecho, CuerpoPlaga.Cono(r * 1.12f, r * 1.12f, 0.06f, 10), c.Oscuro, bidon + Vector3.right * (i * ancho * 0.3f), new Vector3(0f, 0f, 90f));
                c.Senal(c.Pecho, CuerpoPlaga.Esfera(r * 0.45f), Naranja, bidon + Vector3.right * (i * ancho * 0.52f));
            }
            var mango = KitDeEnemigo.Nodo(c.Brazos[1].Pie, "Pala", new Vector3(-c.Grosor * 0.8f, -c.Grosor * 0.4f, 0f), new Vector3(10f, -8f, 0f));
            float largo = c.Alto * 0.72f;
            c.Pieza(mango, CuerpoPlaga.Caja(0.07f, 0.07f, largo * 1.4f), c.Oscuro, new Vector3(0f, 0f, largo * 0.25f));
            c.Pieza(mango, CuerpoPlaga.Caja(c.Alto * 0.34f, 0.05f, c.Alto * 0.2f), hierro, new Vector3(0f, 0f, largo));
            c.Senal(mango, CuerpoPlaga.Caja(c.Alto * 0.34f, 0.07f, 0.06f), Amarillo, new Vector3(0f, 0f, largo + c.Alto * 0.1f));
            c.Pieza(mango, CuerpoPlaga.Caja(0.24f, 0.06f, 0.06f), hierro, new Vector3(0f, 0f, -largo * 0.45f));
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(c.RadioCabeza * 2.1f, c.RadioCabeza * 0.7f, c.RadioCabeza * 0.8f, 10), c.Oscuro, new Vector3(0f, c.RadioCabeza * 1.6f, 0f));
            c.ColorDeSenal = Naranja;
            // Palea: hunde la pala adelante y revolea la tierra por encima del hombro (inclinacion y giro a contratiempo).
            c.ClipPropioFn = (b, t) =>
            {
                float g = Mathf.Sin(t * 2.7f), h = Mathf.Cos(t * 2.7f);
                CuerpoPlaga.Girar(b.Columna, 12f * g, 42f * h); CuerpoPlaga.Girar(b.Pecho, 8f * g, 14f * h);
                CuerpoPlaga.Girar(c.Brazos[1].Cadera, -30f - 45f * h); CuerpoPlaga.Girar(c.Brazos[1].Rodilla, -30f + 30f * g);
                CuerpoPlaga.Girar(c.Brazos[0].Cadera, -55f - 20f * g, 0f, 30f + 20f * h);
                CuerpoPlaga.Girar(b.Cabeza, -10f * g, -25f * h);
            };
            return c;
        }

        // 20: bestia de roca con un crater humeante en el lomo, puas y grietas encendidas.
        static CuerpoPlaga Magmatico(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.4f);
            c.Estilo = EstiloDeGolpe.Escupir;
            float boca = c.Alto * 0.2f, alto = c.Alto * 0.48f;
            var crater = new Vector3(0f, c.Grosor + alto * 0.4f, c.Lomo * 0.28f);
            c.Pieza(c.Columna, CuerpoPlaga.Cono(c.Alto * 0.42f, boca, alto, 10), c.Oscuro, crater);
            c.Senal(c.Columna, CuerpoPlaga.Aro(boca, 0.09f), Naranja, crater + Vector3.up * (alto * 0.5f));
            c.Senal(c.Columna, CuerpoPlaga.Esfera(boca * 0.75f), Amarillo, crater + Vector3.up * (alto * 0.34f));
            Llama(c, c.Columna, crater + Vector3.up * (alto * 0.5f), boca * 0.5f, c.Alto * 0.3f);
            for (int i = 0; i < 4; i++)   // coladas que bajan del crater
            {
                var q = Quaternion.Euler(0f, 45f + i * 90f, 0f);
                c.Senal(c.Columna, CuerpoPlaga.Caja(0.07f, alto * 0.95f, 0.05f), Naranja, crater + q * new Vector3(0f, 0f, c.Alto * 0.3f), new Vector3(-24f, 45f + i * 90f, 0f));
            }
            for (int i = -1; i <= 1; i += 2)
            {
                c.Pieza(c.Pecho, CuerpoPlaga.Cono(c.Grosor * 1.1f, c.Grosor * 0.2f, c.Alto * 0.32f, 5), c.Oscuro, new Vector3(i * c.Ancho * 0.6f, c.Grosor * 1.2f, c.Lomo * 0.2f), new Vector3(0f, 0f, -i * 45f));
                c.Pieza(c.Cadera, CuerpoPlaga.Cono(c.Grosor * 0.9f, c.Grosor * 0.15f, c.Alto * 0.3f, 5), c.Oscuro, new Vector3(i * c.Ancho * 0.45f, c.Grosor * 1.2f, -c.Grosor), new Vector3(-35f, 0f, -i * 35f));
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(c.RadioCabeza * 0.4f, 0.02f, c.RadioCabeza * 2.2f, 5), c.Hueso_, new Vector3(i * c.RadioCabeza * 0.95f, c.RadioCabeza * 0.9f, c.RadioCabeza * 0.3f), new Vector3(40f, 0f, -i * 55f));
            }
            c.Senal(c.Mandibula, CuerpoPlaga.Esfera(c.RadioCabeza * 0.5f), Naranja, new Vector3(0f, 0f, c.RadioCabeza * 0.7f));
            c.ColorDeSenal = Naranja;
            // Escarba como un toro: la mano izquierda raspa el piso hacia atras con la cabeza gacha y meneandose.
            c.ClipPropioFn = (b, t) =>
            {
                float fase = Mathf.Repeat(t * 1.3f, 1f);
                float z = fase < 0.6f ? Mathf.Lerp(-1f, 1f, fase / 0.6f) : Mathf.Lerp(1f, -1f, (fase - 0.6f) / 0.4f);
                float sube = fase < 0.6f ? 0f : Mathf.Sin((fase - 0.6f) / 0.4f * Mathf.PI);
                CuerpoPlaga.Girar(c.Patas[0].Cadera, 30f * z - 20f * sube); CuerpoPlaga.Girar(c.Patas[0].Rodilla, -55f * sube);
                CuerpoPlaga.Girar(b.Cuello, 26f, 14f * Mathf.Sin(t * 8.2f));
                CuerpoPlaga.Girar(b.Cabeza, 10f, 18f * Mathf.Sin(t * 8.2f), 12f * Mathf.Sin(t * 4.1f));
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(c.Cola[i], -18f, 30f * Mathf.Sin(t * 3f - i));
            };
            return c;
        }
    }
}
