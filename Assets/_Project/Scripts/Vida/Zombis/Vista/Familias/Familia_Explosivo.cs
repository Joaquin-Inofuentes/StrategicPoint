using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    public static class VistaExplosivo
    {
        static readonly Color Piel = new Color(0.62f, 0.44f, 0.38f), Ropa = new Color(0.3f, 0.16f, 0.12f), Carga = new Color(1f, 0.25f, 0.05f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 12: return Lanzabubones(f, padre);
                case 13: return Minador(f, padre);
                case 14: return Racimo(f, padre);
                case 15: return Detonador(f, padre);
                default:
                {
                    // Kamikaze: panza hinchada llena de gas, cargas atadas al pecho y la cabeza chica.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.9f);
                    c.Estilo = EstiloDeGolpe.Estallar; c.BrazosAlFrente = false;
                    var panza = c.Senal(c.Columna, CuerpoPlaga.Esfera(c.AnchoHombros * 0.68f), Carga, new Vector3(0f, c.LargoTorso * 0.3f, c.Grosor * 1.3f));
                    var lata = c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);
                    for (int i = -1; i <= 1; i++)
                    {
                        c.Pieza(c.Pecho, CuerpoPlaga.Cono(c.Grosor * 0.45f, c.Grosor * 0.45f, c.LargoTorso * 0.5f, 8), lata, new Vector3(i * c.Grosor * 1.2f, c.LargoTorso * 0.35f, c.Grosor * 1.25f));
                        c.Senal(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 0.2f), Carga, new Vector3(i * c.Grosor * 1.2f, c.LargoTorso * 0.66f, c.Grosor * 1.25f));
                    }
                    c.ClipPropioFn = (b, t) => { float g = Mathf.Sin(t * 7f); panza.transform.localScale = Vector3.one * (1f + 0.12f * g); CuerpoPlaga.Girar(b.Columna, -10f, 0f, 9f * Mathf.Sin(t * 3.5f)); var bb = (CuerpoPlagaBipedo)b; for (int i = 0; i < 2; i++) { CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -45f + 10f * g); CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -95f); } };
                    return c;
                }
            }
        }

        static readonly Color Bubon = new Color(0.78f, 0.55f, 0.22f);

        // Gota hinchada que nace en el origen y crece hacia +Y.
        static Mesh Gota(float r, float alto) => MallaProcedural.Revolucion(10, new Vector2(0f, 0f), new Vector2(r * 0.55f, alto * 0.14f), new Vector2(r, alto * 0.48f),
            new Vector2(r * 0.82f, alto * 0.76f), new Vector2(r * 0.35f, alto * 0.95f), new Vector2(0f, alto));

        // 12: una vejiga enorme en la mano derecha y una torre de bubones sobre el hombro izquierdo.
        static CuerpoPlaga Lanzabubones(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.8f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false;
            var bubon = c.Color_("bubon", Bubon, 0.65f);
            float r = c.Alto * 0.14f;
            var vejiga = c.Hueso(c.Brazos[1].Pie, "Vejiga", new Vector3(r * 0.3f, -r * 0.8f, 0f));
            var globo = KitDeEnemigo.Nodo(vejiga, "Globo", Vector3.zero);
            c.Pieza(globo, CuerpoPlaga.Esfera(r), bubon, Vector3.zero);
            c.Senal(globo, CuerpoPlaga.Aro(r * 1.02f, r * 0.14f), Carga, Vector3.zero, new Vector3(0f, 0f, 20f));
            c.Senal(globo, CuerpoPlaga.Aro(r * 1.02f, r * 0.14f), Carga, Vector3.zero, new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 5; i++)
            {
                var d = Quaternion.Euler(35f * (i % 3) - 20f, i * 72f, 0f) * Vector3.forward;
                c.Pieza(globo, CuerpoPlaga.Esfera(r * 0.28f), bubon, d * r * 0.95f);
            }
            c.Pieza(globo, CuerpoPlaga.Cono(r * 0.12f, r * 0.07f, r * 0.6f), c.Oscuro, new Vector3(0f, r * 1.15f, 0f), new Vector3(0f, 0f, -20f));
            c.Senal(globo, CuerpoPlaga.Esfera(r * 0.14f), Carga, new Vector3(r * 0.14f, r * 1.45f, 0f));

            var torre = c.Hueso(c.Pecho, "Torre", new Vector3(-c.AnchoHombros * 0.55f, c.LargoTorso * 0.45f, -c.Grosor * 0.6f));
            Vector3 p = Vector3.zero; float radio = c.Alto * 0.115f;
            for (int i = 0; i < 4; i++)
            {
                c.Pieza(torre, CuerpoPlaga.Esfera(radio), i % 2 == 0 ? bubon : c.Piel, p);
                c.Senal(torre, CuerpoPlaga.Esfera(radio * 0.3f), Carga, p + new Vector3(-radio * 0.75f, radio * 0.35f, radio * 0.45f));
                p += new Vector3(-radio * 0.45f, radio * 1.3f, -radio * 0.1f);
                radio *= 0.82f;
            }
            var lata = c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);
            c.Pieza(c.Pecho, CuerpoPlaga.Caja(c.Grosor * 0.6f, c.LargoTorso * 1.1f, c.Grosor * 0.3f), lata, new Vector3(0f, 0f, c.Grosor), new Vector3(0f, 0f, 38f));
            for (int i = -1; i <= 1; i++) c.Pieza(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 0.55f), bubon, new Vector3(i * c.Grosor * 0.9f, -i * c.Grosor * 1.1f, c.Grosor * 1.25f));

            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip != Vida.Clips.Atacar) return;
                float carga = Mathf.Clamp01(t / b.Aviso);
                float suelta = t - b.Aviso - CuerpoPlaga.SegundosDeGolpe * 0.5f;
                vejiga.localScale = Vector3.one * (suelta < 0f ? 1f + 0.3f * carga : Mathf.Lerp(0.05f, 1f, Mathf.Clamp01((suelta - 0.2f) / 0.4f)));
            });
            // Malabarea la vejiga: la revolea hacia arriba, la sigue con la cabeza y la ataja.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float fase = t * Mathf.PI * 2.5f, vuelo = Mathf.Max(0f, Mathf.Sin(fase)), mano = Mathf.Cos(fase);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -48f - 22f * mano);
                CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -62f + 30f * mano);
                globo.localPosition += new Vector3(0f, vuelo * b.Alto * 0.3f, vuelo * b.Alto * 0.05f);
                CuerpoPlaga.Girar(vejiga, vuelo * 220f, 0f, 0f);
                CuerpoPlaga.Girar(b.Cabeza, -34f * vuelo, 22f * vuelo);
                CuerpoPlaga.Girar(b.Columna, -8f * vuelo, 16f * Mathf.Sin(fase * 0.5f));
                CuerpoPlaga.Girar(torre, 0f, 0f, 9f * Mathf.Sin(fase - 1f));
            };
            return c;
        }

        // 13: cuadrupedo con un nido de quistes en el lomo y unas de pala adelante.
        static CuerpoPlaga Minador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.15f);
            c.Estilo = EstiloDeGolpe.Pisoton;
            var bubon = c.Color_("bubon", Bubon, 0.65f);
            float h = c.Alto;
            var nido = c.Hueso(c.Columna, "Nido", new Vector3(0f, c.Grosor * 0.9f, c.Lomo * 0.28f));
            c.Pieza(nido, MallaProcedural.Cupula(h * 0.34f, 12, 3), c.Piel, Vector3.zero, null, new Vector3(1.15f, 0.85f, 1.35f));
            var quistes = new Transform[7];
            for (int i = 0; i < quistes.Length; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad, lejos = i == 6 ? 0f : h * 0.3f;
                var p = new Vector3(Mathf.Sin(a) * lejos, i == 6 ? h * 0.36f : h * (0.17f + 0.05f * (i % 2)), Mathf.Cos(a) * lejos * 1.3f);
                float r = h * (i == 6 ? 0.17f : 0.115f + 0.02f * (i % 3));
                quistes[i] = KitDeEnemigo.Nodo(nido, "Quiste", p);
                c.Pieza(quistes[i], CuerpoPlaga.Esfera(r), bubon, Vector3.zero);
                c.Senal(quistes[i], CuerpoPlaga.Esfera(r * 0.34f), Carga, p.normalized * r * 0.82f);
                c.Pieza(quistes[i], CuerpoPlaga.Cono(r * 0.22f, 0.005f, r * 1.3f, 5), c.Hueso_, new Vector3(-p.x * 0.1f, r * 1.25f, 0f), new Vector3(p.z / h * 70f, 0f, -p.x / h * 70f));
            }
            for (int i = 0; i < 2; i++)
                for (int u = -1; u <= 1; u++)
                    c.Pieza(c.Patas[i].Pie, CuerpoPlaga.Cono(h * 0.028f, 0.004f, h * 0.18f, 5), c.Hueso_, new Vector3(u * h * 0.055f, -c.AltoDePie * 0.5f, c.Grosor * 1.1f), new Vector3(90f, u * 16f, 0f));

            c.Extras.Add((b, clip, t, m) =>
            {
                float ritmo = clip == Vida.Clips.Atacar ? 18f : 3f, cuanto = clip == Vida.Clips.Atacar ? 0.2f : 0.06f;
                for (int i = 0; i < quistes.Length; i++) quistes[i].localScale = Vector3.one * (1f + cuanto * Mathf.Sin(t * ritmo + i * 2.1f));
                if (clip == Vida.Clips.Atacar) CuerpoPlaga.Girar(nido, 30f * Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe));
                else if (clip == Vida.Clips.Correr || clip == Vida.Clips.Caminar) CuerpoPlaga.Girar(nido, 0f, 0f, 6f * Mathf.Sin(m * 5f));
            });
            // Escarba el nido: patas delanteras alternadas y rapidas, hocico al piso y cola en alto.
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCuadrupedo)b;
                for (int i = 0; i < 2; i++)
                {
                    float k = Mathf.Sin(t * 10f + i * Mathf.PI);
                    CuerpoPlaga.Girar(q.Patas[i].Cadera, -24f - 30f * k);
                    CuerpoPlaga.Girar(q.Patas[i].Rodilla, 30f + 34f * Mathf.Max(0f, k));
                }
                CuerpoPlaga.Girar(b.Columna, 11f, 9f * Mathf.Sin(t * 2.6f));
                CuerpoPlaga.Girar(b.Cuello, 30f);
                CuerpoPlaga.Girar(b.Cabeza, 12f * Mathf.Sin(t * 20f), 26f * Mathf.Sin(t * 2.6f));
                CuerpoPlaga.Girar(q.Cola[0], 38f, 30f * Mathf.Sin(t * 5f));
                CuerpoPlaga.Girar(nido, 0f, 0f, 8f * Mathf.Sin(t * 10f));
            };
            return c;
        }

        // 14: tres submuniciones gordas con aletas, una sobre cada hombro y otra arriba de la cabeza.
        static CuerpoPlaga Racimo(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.3f);
            c.Estilo = EstiloDeGolpe.Estallar; c.BrazosAlFrente = false;
            var bubon = c.Color_("bubon", Bubon, 0.65f);
            var lata = c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);
            float h = c.Alto, r = h * 0.14f, largo = h * 0.36f;
            var vainas = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                int lado = i - 1;
                var pos = new Vector3(lado * c.AnchoHombros * 0.5f, c.LargoTorso * (lado == 0 ? 0.5f : 0.38f), -c.Grosor * (lado == 0 ? 1.1f : 0.3f));
                var v = vainas[i] = c.Hueso(c.Pecho, "Vaina" + i, pos, new Vector3(lado == 0 ? -12f : 0f, 0f, -lado * 68f));
                float tallo = lado == 0 ? h * 0.24f : h * 0.07f;
                c.Pieza(v, CuerpoPlaga.Cono(c.Grosor * 0.45f, c.Grosor * 0.3f, tallo), c.Piel, new Vector3(0f, tallo * 0.5f, 0f));
                c.Pieza(v, Gota(r, largo), bubon, new Vector3(0f, tallo, 0f));
                c.Senal(v, CuerpoPlaga.Aro(r * 1.01f, h * 0.025f), Carga, new Vector3(0f, tallo + largo * 0.48f, 0f));
                c.Senal(v, CuerpoPlaga.Esfera(r * 0.2f), Carga, new Vector3(0f, tallo + largo * 1.02f, 0f));
                for (int a = 0; a < 4; a++)
                {
                    var q = Quaternion.Euler(0f, a * 90f + 45f, 0f);
                    c.Pieza(v, MallaProcedural.Cuna(new Vector3(h * 0.02f, largo * 0.4f, r * 0.9f)), lata, q * new Vector3(0f, tallo + largo * 0.9f, r * 0.7f), new Vector3(0f, a * 90f + 45f, 0f));
                }
            }
            c.Pieza(c.Columna, CuerpoPlaga.Aro(c.AnchoCadera * 0.85f, h * 0.05f), lata, new Vector3(0f, c.LargoTorso * 0.08f, 0f));

            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Morir)   // las vainas se desprenden: quedan los munones
                    for (int i = 0; i < 3; i++) vainas[i].localScale = Vector3.one * Mathf.Lerp(1f, 0.15f, Mathf.Clamp01(t / 0.25f));
                else if (clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr)
                    for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(vainas[i], 9f * Mathf.Sin(m * 6f + i * 2f), 0f, 7f * Mathf.Sin(m * 4f + i));
            });
            // Se sacude como un perro mojado para acomodar las vainas.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 8.5f), l = Mathf.Sin(t * 4.25f);
                b.Cadera.localPosition += Vector3.right * (l * b.Alto * 0.05f);
                CuerpoPlaga.Girar(b.Columna, 8f, 34f * l, 12f * s);
                CuerpoPlaga.Girar(b.Cabeza, 0f, -30f * l, -30f * s);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -18f * s * lado, 0f, lado * (38f + 24f * l * lado));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -35f - 20f * s);
                }
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(vainas[i], 14f * Mathf.Sin(t * 8.5f - i * 1.7f - 1f), 0f, 12f * Mathf.Sin(t * 4.25f - i - 1f));
            };
            return c;
        }

        // 15: antena-mastil altisima en la espalda, caja detonadora con palanca en T y estacas en la cintura.
        static CuerpoPlaga Detonador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.65f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            var lata = c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);
            float h = c.Alto, palo = h * 0.56f;
            var mastil = c.Hueso(c.Pecho, "Mastil", new Vector3(0f, c.LargoTorso * 0.2f, -c.Grosor * 1.4f), new Vector3(-7f, 0f, 0f));
            c.Pieza(c.Pecho, CuerpoPlaga.Caja(c.Grosor * 2.4f, c.LargoTorso * 0.45f, c.Grosor * 1.1f), lata, new Vector3(0f, c.LargoTorso * 0.2f, -c.Grosor * 1.4f));
            c.Pieza(mastil, CuerpoPlaga.Cono(h * 0.02f, h * 0.012f, palo, 6), c.Oscuro, new Vector3(0f, palo * 0.5f, 0f));
            for (int i = 0; i < 3; i++)
            {
                float y = palo * (0.62f + 0.17f * i), ancho = h * (0.42f - 0.11f * i);
                c.Pieza(mastil, CuerpoPlaga.Caja(ancho, h * 0.022f, h * 0.022f), c.Oscuro, new Vector3(0f, y, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Pieza(mastil, CuerpoPlaga.Caja(h * 0.02f, h * 0.085f, h * 0.02f), lata, new Vector3(s * ancho * 0.5f, y + h * 0.03f, 0f));
                    c.Senal(mastil, CuerpoPlaga.Esfera(h * 0.022f), Carga, new Vector3(s * ancho * 0.5f, y + h * 0.085f, 0f));
                }
            }
            c.Senal(mastil, CuerpoPlaga.Esfera(h * 0.045f), Carga, new Vector3(0f, palo * 1.04f, 0f));

            var caja = new Vector3(0f, c.LargoTorso * 0.05f, c.Grosor * 2.6f);
            c.Pieza(c.Columna, CuerpoPlaga.Caja(h * 0.17f, h * 0.11f, h * 0.12f), c.Color_("bubon", Bubon, 0.65f), caja);
            c.Senal(c.Columna, CuerpoPlaga.Esfera(h * 0.022f), Carga, caja + new Vector3(h * 0.055f, h * 0.02f, h * 0.065f));
            var palanca = c.Hueso(c.Columna, "Palanca", caja + new Vector3(0f, h * 0.055f, 0f));
            c.Pieza(palanca, CuerpoPlaga.Cono(h * 0.012f, h * 0.012f, h * 0.11f), c.Hueso_, new Vector3(0f, h * 0.055f, 0f));
            c.Pieza(palanca, CuerpoPlaga.Caja(h * 0.17f, h * 0.03f, h * 0.03f), c.Oscuro, new Vector3(0f, h * 0.115f, 0f));
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * c.Grosor * 1.5f;
                c.Pieza(c.Cadera, CuerpoPlaga.Cono(h * 0.02f, 0.004f, h * 0.24f, 5), c.Hueso_, new Vector3(x * 1.3f, -h * 0.04f, -c.Grosor * 1.4f), new Vector3(158f, 0f, x / h * 260f));
            }

            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Atacar)
                {
                    float golpe = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                    palanca.localScale = new Vector3(1f, 1f + 0.6f * Mathf.Clamp01(t / b.Aviso) - 1.3f * golpe, 1f);
                    CuerpoPlaga.Girar(mastil, 0f, t * 260f, 0f);
                }
                else if (clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr) CuerpoPlaga.Girar(mastil, 4f * Mathf.Sin(m * 7f), 0f, 5f * Mathf.Sin(m * 3.5f));
            });
            // Zapatea impaciente, bombea la palanca y ladea la cabeza escuchando la antena.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float pie = Mathf.Max(0f, Mathf.Sin(t * 7.8f)), bombeo = Mathf.Sin(t * 3.1f);
                CuerpoPlaga.Girar(bb.Patas[1].Cadera, -34f * pie);
                CuerpoPlaga.Girar(bb.Patas[1].Rodilla, 52f * pie);
                for (int i = 0; i < 2; i++)
                {
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -26f - 18f * bombeo, 0f, (i == 0 ? 1f : -1f) * 8f);
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -66f + 30f * bombeo);
                }
                palanca.localScale = new Vector3(1f, 1f - 0.45f * Mathf.Max(0f, -bombeo), 1f);
                CuerpoPlaga.Girar(b.Cuello, 0f, 0f, 30f * Mathf.Sin(t * 1.7f));
                CuerpoPlaga.Girar(b.Cabeza, 6f * pie, 35f * Mathf.Sin(t * 1.7f + 1.3f));
                CuerpoPlaga.Girar(mastil, 0f, 0f, 9f * Mathf.Sin(t * 1.7f - 0.8f));
            };
            return c;
        }
    }
}
